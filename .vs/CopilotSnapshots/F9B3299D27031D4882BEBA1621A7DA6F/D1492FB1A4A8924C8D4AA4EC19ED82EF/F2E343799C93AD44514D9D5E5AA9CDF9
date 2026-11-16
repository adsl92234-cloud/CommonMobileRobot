using System.Drawing;
using System.Windows.Forms;

namespace AML
{
    public class JsonImportDialog : Form
    {
        private TextBox txtJson;
        private Button btnOK, btnCancel;
        private Label lblHint;

        public string JsonText => txtJson.Text;

        public JsonImportDialog()
        {
            this.Text = "匯入 JSON";
            this.Size = new Size(550, 450);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;

            lblHint = new Label
            {
                Text = "請貼上 JSON 內容：",
                Location = new Point(15, 10),
                AutoSize = true
            };

            txtJson = new TextBox
            {
                Location = new Point(15, 30),
                Size = new Size(500, 330),
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                Font = new Font("Consolas", 10F),
                WordWrap = false
            };

            btnOK = new Button
            {
                Text = "匯入",
                Location = new Point(330, 370),
                Size = new Size(90, 32),
                BackColor = Color.LightGreen,
                DialogResult = DialogResult.OK
            };

            btnCancel = new Button
            {
                Text = "取消",
                Location = new Point(425, 370),
                Size = new Size(90, 32),
                DialogResult = DialogResult.Cancel
            };

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
            this.Controls.AddRange(new Control[] { lblHint, txtJson, btnOK, btnCancel });
        }
    }
}