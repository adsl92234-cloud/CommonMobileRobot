using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AGVMap;
using MobileRobot;

namespace AML
{
    /// <summary>mr_station 站點編輯 (MRMP station_id → 地圖站點 / E84 / UR)</summary>
    public class StationEditControl : UserControl
    {
        private static readonly string[] Columns = { "station_id", "name", "type", "map_name", "e84_1_id", "e84_1_ch", "e84_2_id", "e84_2_ch", "e84_enable", "ur_stage", "enable", "update_time" };
        private static readonly string[] IntColumns = { "e84_1_ch", "e84_2_ch" };
        private static readonly string[] BoolColumns = { "e84_enable", "enable" };
        private static readonly string[] UrStages = Enum.GetNames(typeof(UR_Robot.RobotStageType))
            .Where(n => n != UR_Robot.RobotStageType.MR.ToString()).ToArray();

        private readonly DataGridView grid = new DataGridView();
        private readonly DataTable table = new DataTable();
        private readonly Label lblInfo = new Label();
        private readonly DataGridViewComboBoxColumn colType = NewCombo("type", MrStationType.All);
        private readonly DataGridViewComboBoxColumn colStage = NewCombo("ur_stage", UrStages);
        private bool dirty;

        /// <summary>寫入 Operation Log 的回呼 (由 UI 指定)</summary>
        public Action<string> OperationLogger;
        public bool HasUnsavedChanges { get { return dirty; } }
        public string LastError { get; private set; }

        /// <summary>取得目前地圖點位 (由 UI 指定)，地圖未載入回傳 null</summary>
        public Func<IEnumerable<MapPoint>> MapPointProvider;

        public StationEditControl()
        {
            Dock = DockStyle.Fill;
            Font = new Font("微軟正黑體", 11F);

            foreach (var columnName in Columns)
                table.Columns.Add(columnName, BoolColumns.Contains(columnName) ? typeof(bool) : typeof(string));
            colStage.Items.Insert(0, "");   // CHARGE_STATION 不使用 UR
            table.Columns["type"].DefaultValue = MrStationType.WorkStation;
            table.Columns["e84_enable"].DefaultValue = true;
            table.Columns["ur_stage"].DefaultValue = UR_Robot.RobotStageType.TOOL.ToString();
            table.Columns["enable"].DefaultValue = true;

            var lblHelp = new Label
            {
                Dock = DockStyle.Top,
                Height = 90,
                Padding = new Padding(6, 6, 6, 0),
                Text = "站點設定：station_id / map_name 為地圖站點 ID / 名稱 (map_name 留空則沿用 station_id)；name 為自訂名稱；"
                     + "type：WORK_STATION 取放站 (執行 UR，e84_enable 勾選時兩顆 E84 同時交握) / CHARGE_STATION 充電站 (不做 E84 / UR，這些欄位儲存時清空)；"
                     + "e84_1_id / e84_1_ch、e84_2_id / e84_2_ch 為站點兩顆 E84 (E84 #1 / #2) 的 RS232 ID / CH，須與 Setting 一致，兩者空白則沿用 Setting 目前值；"
                     + "ur_stage 為 UR 取放對象；enable 取消勾選即停用；update_time 由資料庫自動更新。「從地圖匯入」只新增尚未建立的站點，編輯完成後請按「儲存」。"
            };

            grid.Dock = DockStyle.Fill;
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.BackgroundColor = SystemColors.Control;

            foreach (var columnName in Columns)
            {
                if (columnName == "type") { grid.Columns.Add(colType); continue; }
                if (columnName == "ur_stage") { grid.Columns.Add(colStage); continue; }
                if (BoolColumns.Contains(columnName)) { grid.Columns.Add(new DataGridViewCheckBoxColumn { Name = columnName, DataPropertyName = columnName, HeaderText = columnName }); continue; }
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = columnName, DataPropertyName = columnName, HeaderText = columnName, ReadOnly = columnName == "update_time" });
            }
            grid.AutoGenerateColumns = false;
            grid.DataSource = table;
            grid.DataError += (s, e) =>
            {
                e.ThrowException = false;
                if (e.ColumnIndex >= 0 && e.ColumnIndex < grid.Columns.Count)
                {
                    string col = grid.Columns[e.ColumnIndex].Name;
                    if (IntColumns.Contains(col)) lblInfo.Text = col + " 必須為整數";
                }
            };
            table.ColumnChanged += (s, e) => dirty = true;
            table.RowDeleted += (s, e) => dirty = true;

            var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(4) };
            panel.Controls.Add(MakeButton("新增", (s, e) => AddRow()));
            panel.Controls.Add(MakeButton("從地圖匯入", (s, e) => ImportFromMap()));
            panel.Controls.Add(MakeButton("儲存", (s, e) => Save()));
            panel.Controls.Add(MakeButton("刪除選取", (s, e) => DeleteSelected()));
            panel.Controls.Add(MakeButton("重新載入", (s, e) => Reload()));
            lblInfo.AutoSize = true;
            lblInfo.Margin = new Padding(12, 10, 0, 0);
            panel.Controls.Add(lblInfo);

            Controls.Add(grid);
            Controls.Add(panel);
            Controls.Add(lblHelp);
            VisibleChanged += (s, e) => { if (Visible && !DesignMode && !dirty) LoadData(); };
        }

        private static Button MakeButton(string text, EventHandler onClick)
        {
            var button = new Button { Text = text, Width = 120, Height = 32 };
            button.Click += onClick;
            return button;
        }

        private static DataGridViewComboBoxColumn NewCombo(string name, string[] items)
        {
            var column = new DataGridViewComboBoxColumn
            {
                Name = name,
                DataPropertyName = name,
                HeaderText = name,
                FlatStyle = FlatStyle.Flat,
                DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
            };
            column.Items.AddRange(items.Cast<object>().ToArray());
            return column;
        }

        /// <summary>DB 內的值不在下拉選單時補上，避免 DataGridView 顯示錯誤</summary>
        private static void EnsureComboItem(DataGridViewComboBoxColumn column, string value)
        {
            if (!column.Items.Contains(value)) column.Items.Add(value);
        }

        private static string NormalizeStage(string stage)
        {
            UR_Robot.RobotStageType parsed;
            return Enum.TryParse(stage, true, out parsed) && Enum.IsDefined(typeof(UR_Robot.RobotStageType), parsed) ? parsed.ToString() : stage;
        }

        private void Log(string msg)
        {
            if (OperationLogger != null) OperationLogger(msg);
        }

        private void AddRow()
        {
            grid.EndEdit();
            var newRow = table.NewRow();
            table.Rows.Add(newRow);
            int idx = grid.Rows.Count - 1;
            if (grid.AllowUserToAddRows) idx = Math.Max(0, idx - 1);
            grid.CurrentCell = grid.Rows[idx].Cells["station_id"];
            grid.BeginEdit(true);
        }

        /// <summary>將地圖上的 WORK_STATION / CHARGE_STATION 加入表格 (已存在的 station_id 不覆蓋)</summary>
        private void ImportFromMap()
        {
            ImportMapPoints();
        }

        /// <summary>載入資料庫站點並匯入地圖缺少的站點；回傳 -1 代表載入或地圖失敗</summary>
        public int PrepareMissingStations()
        {
            if (!LoadData()) return -1;
            return ImportMapPoints();
        }

        private int ImportMapPoints()
        {
            grid.EndEdit();
            var points = MapPointProvider == null ? null : MapPointProvider();
            if (points == null)
            {
                lblInfo.Text = "地圖尚未載入";
                return -1;
            }
            var ids = new HashSet<string>(table.Rows.Cast<DataRow>()
                .Where(row => row.RowState != DataRowState.Deleted)
                .Select(row => Str(row["station_id"]).Trim()), StringComparer.OrdinalIgnoreCase);
            int added = 0, skipped = 0;
            foreach (var point in points)
            {
                string type = MrStationType.FromMapType(point.StationTypeName);
                if (type == null || string.IsNullOrWhiteSpace(point.ID)) continue;
                if (!ids.Add(point.ID)) { skipped++; continue; }
                string mapName = string.IsNullOrWhiteSpace(point.Name) ? point.ID : point.Name;
                bool work = type == MrStationType.WorkStation;
                table.Rows.Add(point.ID, mapName, type, mapName, "", "", "", "", work, work ? UR_Robot.RobotStageType.TOOL.ToString() : "", true, "");
                added++;
            }
            if (added > 0) dirty = true;
            lblInfo.Text = "從地圖新增 " + added + " 筆，已存在略過 " + skipped + " 筆" + (added > 0 ? "，請確認後按「儲存」" : "");
            Log("Station import from map: added " + added + ", skipped " + skipped);
            return added;
        }

        private void Reload()
        {
            if (dirty && MessageBox.Show("尚有未儲存的變更，重新載入會捨棄，是否繼續？", "確認", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            LoadData();
            Log("Station reload");
        }

        private bool LoadData()
        {
            try
            {
                table.Clear();
                var dt = MrmpDb.GetStationList();
                if (dt == null) throw new InvalidOperationException("讀取 mr_station 失敗");
                foreach (DataRow row in dt.Rows)
                {
                    string type = MrStationType.Normalize(Str(row["type"]));
                    string stage = NormalizeStage(Str(row["ur_stage"]));
                    EnsureComboItem(colType, type);
                    if (stage != "") EnsureComboItem(colStage, stage);
                    table.Rows.Add(Str(row["station_id"]), Str(row["name"]), type, Str(row["map_name"]),
                        Str(row["e84_1_id"]), Str(row["e84_1_ch"]), Str(row["e84_2_id"]), Str(row["e84_2_ch"]), Convert.ToInt32(row["e84_enable"]) != 0, stage,
                        Convert.ToInt32(row["enable"]) != 0,
                        row["update_time"] == DBNull.Value ? "" : Convert.ToDateTime(row["update_time"]).ToString("yyyy-MM-dd HH:mm:ss"));
                }
                table.AcceptChanges();
                dirty = false;
                LastError = null;
                lblInfo.Text = "共 " + table.Rows.Count + " 筆";
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                lblInfo.Text = "載入失敗：" + ex.Message;
                return false;
            }
        }

        private static string Str(object value) { return value == null || value == DBNull.Value ? "" : value.ToString(); }
        private static bool IsBlankOrInt(object value) { int parsedValue; string text = Str(value).Trim(); return text == "" || int.TryParse(text, out parsedValue); }
        private static int? NInt(object value) { int parsedValue; return int.TryParse(Str(value).Trim(), out parsedValue) ? parsedValue : (int?)null; }

        private void Save()
        {
            grid.EndEdit();
            try
            {
                var ids = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in table.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;
                    string id = Str(row["station_id"]).Trim();
                    if (id == "")
                    {
                        MessageBox.Show("station_id 不可空白");
                        return;
                    }
                    if (!ids.Add(id))
                    {
                        MessageBox.Show("station_id 重複：" + id);
                        return;
                    }
                    string type = MrStationType.Normalize(Str(row["type"]));
                    if (!MrStationType.All.Contains(type))
                    {
                        MessageBox.Show(id + " 的 type 必須為 " + string.Join(" / ", MrStationType.All));
                        return;
                    }
                    UR_Robot.RobotStageType stage;
                    if (type == MrStationType.WorkStation)
                    {
                        if (!Enum.TryParse(Str(row["ur_stage"]), true, out stage) || stage == UR_Robot.RobotStageType.MR)
                        {
                            MessageBox.Show(id + " 的 ur_stage 必須為 " + string.Join(" / ", UrStages));
                            return;
                        }
                        if (!IsBlankOrInt(row["e84_1_ch"]) || !IsBlankOrInt(row["e84_2_ch"]))
                        {
                            MessageBox.Show(id + " 的 e84_1_ch / e84_2_ch 必須為整數");
                            return;
                        }
                        foreach (var unit in new[] { "1", "2" })
                        {
                            if ((Str(row["e84_" + unit + "_id"]).Trim() == "") != (NInt(row["e84_" + unit + "_ch"]) == null))
                            {
                                MessageBox.Show(id + " 的 e84_" + unit + "_id 與 e84_" + unit + "_ch 必須同時填寫或同時留空");
                                return;
                            }
                        }
                    }
                }
                foreach (DataRow row in table.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;
                    string id = Str(row["station_id"]).Trim();
                    string map = Str(row["map_name"]).Trim();
                    MrmpDb.UpsertStation(new MrStation
                    {
                        StationId = id,
                        Name = Str(row["name"]),
                        Type = MrStationType.Normalize(Str(row["type"])),
                        MapName = map == "" ? id : map,
                        E84Id1 = Str(row["e84_1_id"]).Trim(),
                        E84Ch1 = NInt(row["e84_1_ch"]),
                        E84Id2 = Str(row["e84_2_id"]).Trim(),
                        E84Ch2 = NInt(row["e84_2_ch"]),
                        E84Enable = row["e84_enable"] is bool && (bool)row["e84_enable"],
                        UrStage = NormalizeStage(Str(row["ur_stage"])),
                        Enable = !(row["enable"] is bool) || (bool)row["enable"]
                    });
                }
                LoadData();
                Log("Station saved");
                MessageBox.Show("已儲存");
            }
            catch (Exception ex) { MessageBox.Show("儲存失敗：" + ex.Message); }
        }

        private void DeleteSelected()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.IsNewRow) return;
            string id = Str(grid.CurrentRow.Cells["station_id"].Value).Trim();
            if (id == "")
            {
                grid.Rows.Remove(grid.CurrentRow);
                return;
            }
            if (MessageBox.Show("刪除站點 " + id + "？", "確認", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                MrmpDb.DeleteStation(id);
                LoadData();
                Log("Station deleted: " + id);
            }
            catch (Exception ex) { MessageBox.Show("刪除失敗：" + ex.Message); }
        }
    }
}
