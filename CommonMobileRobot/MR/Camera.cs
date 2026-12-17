using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AML;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MobileRobot
{
    public partial class Camera : UserControl
    {
        private readonly CancellationTokenSource closing = new CancellationTokenSource();
        private readonly string frontIp;
        private readonly string rearIp;
        private readonly string saveDirectory;
        private readonly Action<string> writeLog;

        public Camera()
        {
            InitializeComponent();
        }

        public Camera(Action<string> log) : this()
        {
            writeLog = log ?? throw new ArgumentNullException(nameof(log));
            frontIp = XML.Read("Setting/Camera/FrontIP", "192.168.8.61").Trim();
            rearIp = XML.Read("Setting/Camera/RearIP", "192.168.8.62").Trim();
            string folder = XML.Read("Setting/Camera/SaveDirectory", "CameraCaptures").Trim();
            saveDirectory = string.IsNullOrEmpty(folder) ? null : (Path.IsPathRooted(folder) ? folder : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folder));
            frontTitle.Text = "前鏡頭  " + frontIp;
            rearTitle.Text = "後鏡頭  " + rearIp;
            Dock = DockStyle.Fill;
            captureButton.Enabled = true;
        }

        private async void CaptureButton_Click(object sender, EventArgs e)
        {
            captureButton.Enabled = false;
            ClearImage(frontImage);
            ClearImage(rearImage);
            frontStatus.Text = rearStatus.Text = "拍攝中...";
            try
            {
                await Task.WhenAll(CaptureOneAsync("Front", frontIp, frontPassword.Text, frontImage, frontStatus),
                                   CaptureOneAsync("Rear", rearIp, rearPassword.Text, rearImage, rearStatus));
            }
            finally
            {
                if (!IsDisposed && !closing.IsCancellationRequested) captureButton.Enabled = true;
            }
        }

        private async Task CaptureOneAsync(string direction, string ip, string password, PictureBox picture, Label status)
        {
            try
            {
                if (string.IsNullOrEmpty(password)) throw new InvalidOperationException("請輸入 Maintenance 密碼。");
                if (saveDirectory == null) throw new InvalidOperationException("請在 Setting.xml 設定照片儲存路徑。");
                using (var client = new SickCameraClient(ip))
                {
                    var result = await client.CaptureAsync(password, saveDirectory, direction, closing.Token);
                    if (closing.IsCancellationRequested || IsDisposed) { result.Image.Dispose(); return; }
                    Image previous = picture.Image;
                    picture.Image = result.Image;
                    if (previous != null) previous.Dispose();
                    status.Text = "已儲存：" + result.Path;
                    writeLog("Camera " + direction + " 已儲存：" + result.Path);
                }
            }
            catch (OperationCanceledException) when (closing.IsCancellationRequested) { }
            catch (OperationCanceledException)
            {
                if (IsDisposed || closing.IsCancellationRequested) return;
                status.Text = "拍照失敗：相機連線逾時。";
                writeLog("Camera " + direction + " 拍照失敗：相機連線逾時。");
            }
            catch (Exception ex)
            {
                if (IsDisposed || closing.IsCancellationRequested) return;
                status.Text = "拍照失敗：" + ex.Message;
                writeLog("Camera " + direction + " 拍照失敗：" + ex.Message);
            }
        }

        private static void ClearImage(PictureBox picture)
        {
            Image previous = picture.Image;
            picture.Image = null;
            if (previous != null) previous.Dispose();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                closing.Cancel();
                ClearImage(frontImage);
                ClearImage(rearImage);
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class CameraCaptureResult
    {
        public Image Image { get; set; }
        public string Path { get; set; }
    }

    internal sealed class SickCameraClient : IDisposable
    {
        private const int MaxImageBytes = 25 * 1024 * 1024;
        private readonly HttpClient http;

        public SickCameraClient(string ip)
        {
            System.Net.IPAddress address;
            if (!System.Net.IPAddress.TryParse(ip, out address)) throw new ArgumentException("相機 IP 格式不正確。", nameof(ip));
            http = new HttpClient(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false })
            {
                BaseAddress = new Uri("http://" + (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6 ? "[" + address + "]" : address.ToString()) + "/"),
                Timeout = TimeSpan.FromSeconds(15)
            };
        }

        internal SickCameraClient(HttpMessageHandler handler, Uri endpoint)
        {
            http = new HttpClient(handler) { BaseAddress = endpoint, Timeout = TimeSpan.FromSeconds(15) };
        }

        public async Task<CameraCaptureResult> CaptureAsync(string password, string directory, string direction, CancellationToken token)
        {
            JObject loginHeader = await CreateHeaderAsync("checkCredentials", password, token);
            await PostJsonAsync("api/checkCredentials", new JObject { ["header"] = loginHeader }, token);
            HashSet<string> before = new HashSet<string>((await GetEventsAsync(token)).Select(e => e.Name), StringComparer.Ordinal);
            JObject captureHeader = await CreateHeaderAsync("SnapshotTriggerSnapshot", password, token);
            await PostJsonAsync("api/SnapshotTriggerSnapshot", new JObject { ["header"] = captureHeader }, token);
            CameraEvent captured = null;
            for (int attempt = 0; attempt < 20; attempt++)
            {
                await Task.Delay(500, token);
                var added = (await GetEventsAsync(token)).Where(e => e.Type == 1 && !before.Contains(e.Name)).ToList();
                if (added.Count > 1) throw new InvalidOperationException("相簿出現多張新照片，無法確認本次拍攝結果。");
                if (added.Count == 1) { captured = added[0]; break; }
            }
            if (captured == null) throw new InvalidOperationException("等待新照片逾時；請確認 Snapshot 已啟用且檔名不重複。");
            if (string.IsNullOrWhiteSpace(captured.Name) || captured.Name.IndexOfAny(new[] { '/', '\\' }) >= 0 || captured.Name == "." || captured.Name == "..")
                throw new InvalidDataException("相機回傳無效的照片檔名。");
            byte[] bytes;
            JObject downloadHeader = await CreateHeaderAsync(captured.Name, password, token);
            using (var downloadTimeout = CancellationTokenSource.CreateLinkedTokenSource(token))
            using (var request = new HttpRequestMessage(HttpMethod.Post, "file/download/" + Uri.EscapeDataString(captured.Name)))
            {
                downloadTimeout.CancelAfter(TimeSpan.FromSeconds(15));
                request.Content = JsonContent(new JObject { ["header"] = downloadHeader });
                using (var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, downloadTimeout.Token))
                {
                    response.EnsureSuccessStatusCode();
                    if (response.Content.Headers.ContentLength > MaxImageBytes) throw new InvalidDataException("照片超過大小限制。");
                    using (var source = await response.Content.ReadAsStreamAsync())
                    using (var buffer = new MemoryStream())
                    {
                        byte[] chunk = new byte[81920];
                        int count;
                        while ((count = await source.ReadAsync(chunk, 0, chunk.Length, downloadTimeout.Token)) != 0)
                        {
                            if (buffer.Length + count > MaxImageBytes) throw new InvalidDataException("照片超過大小限制。");
                            buffer.Write(chunk, 0, count);
                        }
                        bytes = buffer.ToArray();
                    }
                }
            }
            using (var stream = new MemoryStream(bytes))
            using (var decoded = Image.FromStream(stream, true, true))
            {
                string extension;
                if (decoded.RawFormat.Guid == ImageFormat.Jpeg.Guid) extension = ".jpg";
                else if (decoded.RawFormat.Guid == ImageFormat.Bmp.Guid) extension = ".bmp";
                else throw new InvalidDataException("相機回傳的影像不是 JPEG 或 BMP。");
                var image = new Bitmap(decoded);
                try
                {
                    string path = await Task.Run(() =>
                    {
                        token.ThrowIfCancellationRequested();
                        Directory.CreateDirectory(directory);
                        string file = System.IO.Path.Combine(directory, direction + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + "_" + Guid.NewGuid().ToString("N") + extension);
                        using (var output = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                        {
                            try { output.Write(bytes, 0, bytes.Length); }
                            catch { output.Dispose(); File.Delete(file); throw; }
                        }
                        return file;
                    }, token);
                    return new CameraCaptureResult { Image = image, Path = path };
                }
                catch { image.Dispose(); throw; }
            }
        }

        private async Task<JObject> CreateHeaderAsync(string method, string password, CancellationToken token)
        {
            JObject reply = await PostJsonAsync("api/getChallenge", new JObject { ["data"] = new JObject { ["user"] = "Maintenance" } }, token);
            JObject challenge = reply["challenge"] as JObject;
            if (challenge == null) throw new InvalidDataException("相機未回傳驗證 challenge。");
            string nonce = RequiredString(challenge, "nonce");
            string realm = RequiredString(challenge, "realm");
            string opaque = RequiredString(challenge, "opaque");
            bool hasSalt = challenge["salt"] != null && challenge["salt"].Type != JTokenType.Null;
            byte[] prefix = Encoding.UTF8.GetBytes("Maintenance:" + realm + ":" + password + (hasSalt ? ":" : ""));
            byte[] salt = hasSalt ? challenge["salt"].ToObject<byte[]>() : new byte[0];
            string ha1 = Hash(prefix.Concat(salt).ToArray());
            return new JObject
            {
                ["nonce"] = nonce, ["opaque"] = opaque, ["realm"] = realm, ["user"] = "Maintenance",
                ["response"] = Hash(Encoding.UTF8.GetBytes(ha1 + ":" + nonce + ":" + Hash(Encoding.UTF8.GetBytes("POST:" + method))))
            };
        }

        private async Task<List<CameraEvent>> GetEventsAsync(CancellationToken token)
        {
            using (var response = await http.GetAsync("api/EventList", token))
            {
                response.EnsureSuccessStatusCode();
                JObject json = ParseResponse(await response.Content.ReadAsStringAsync(), "讀取相簿");
                JArray events = json["data"]?["EventList"] as JArray;
                if (events == null) throw new InvalidDataException("相機未回傳相簿清單。");
                return events.Select(e => new CameraEvent { Name = (string)e["EventName"], Type = (int?)e["EventType"] ?? -1 }).ToList();
            }
        }

        private async Task<JObject> PostJsonAsync(string path, JObject payload, CancellationToken token)
        {
            using (var content = JsonContent(payload))
            using (var response = await http.PostAsync(path, content, token))
            {
                response.EnsureSuccessStatusCode();
                string stage = path == "api/getChallenge" ? "取得驗證資訊" :
                    path == "api/checkCredentials" ? "Maintenance 登入驗證" :
                    path == "api/SnapshotTriggerSnapshot" ? "觸發拍照" : path;
                return ParseResponse(await response.Content.ReadAsStringAsync(), stage);
            }
        }

        private static StringContent JsonContent(JObject payload)
        {
            return new StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/octet-stream");
        }

        private static JObject ParseResponse(string value, string stage)
        {
            JObject json = JObject.Parse(value);
            int? status = (int?)json["header"]?["status"];
            if (!status.HasValue) throw new InvalidDataException(stage + "：相機回應缺少狀態。");
            if (status.Value != 0)
            {
                string hint = status.Value == 4 && stage == "Maintenance 登入驗證"
                    ? "；請確認 Maintenance 密碼及相機帳號狀態"
                    : string.Empty;
                throw new InvalidOperationException(stage + "：相機錯誤 " + status.Value + "：" + (string)json["header"]["message"] + hint);
            }
            return json;
        }

        private static string RequiredString(JObject value, string name)
        {
            string result = (string)value[name];
            if (string.IsNullOrEmpty(result)) throw new InvalidDataException("相機驗證資料缺少 " + name + "。");
            return result;
        }

        private static string Hash(byte[] value)
        {
            using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(value)).Replace("-", "").ToLowerInvariant();
        }

        public void Dispose() { http.Dispose(); }

        private sealed class CameraEvent
        {
            public string Name { get; set; }
            public int Type { get; set; }
        }
    }
}
