using AML;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AML
{
    public class NodeEditDialog : Form
    {
        private Label lblKey, lblType, lblValue;
        private TextBox txtKey, txtValue;
        private ComboBox cmbType;
        private Button btnOK, btnCancel;
        private bool isArrayItem;

        public string NodeKey => txtKey.Text.Trim();
        public JsonValueType NodeValueType => (JsonValueType)cmbType.SelectedIndex;
        public string NodeValue => txtValue.Text.Trim();

        public NodeEditDialog(string title, string key = "", JsonValueType type = JsonValueType.String,
                              string value = "", bool isArrayItem = false)
        {
            this.isArrayItem = isArrayItem;
            this.Text = title;
            this.Size = new Size(400, 220);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblKey = new Label { Text = "Key:", Location = new Point(15, 20), AutoSize = true };
            txtKey = new TextBox { Location = new Point(100, 17), Size = new Size(260, 20), Text = key };
            if (isArrayItem) txtKey.Enabled = false;

            lblType = new Label { Text = "資料類型:", Location = new Point(15, 55), AutoSize = true };
            cmbType = new ComboBox
            {
                Location = new Point(100, 52),
                Size = new Size(150, 21),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbType.Items.AddRange(new object[] { "String", "Integer", "Float", "Boolean", "Object", "Array", "Null" });
            cmbType.SelectedIndex = (int)type;
            cmbType.SelectedIndexChanged += (s, e) => UpdateValueVisibility();

            lblValue = new Label { Text = "Value:", Location = new Point(15, 90), AutoSize = true };
            txtValue = new TextBox { Location = new Point(100, 87), Size = new Size(260, 20), Text = value };

            btnOK = new Button
            {
                Text = "確定",
                Location = new Point(190, 135),
                Size = new Size(80, 30),
                BackColor = Color.LightGreen,
                DialogResult = DialogResult.OK
            };
            btnOK.Click += BtnOK_Click;

            btnCancel = new Button
            {
                Text = "取消",
                Location = new Point(280, 135),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
            this.Controls.AddRange(new Control[] { lblKey, txtKey, lblType, cmbType, lblValue, txtValue, btnOK, btnCancel });

            UpdateValueVisibility();
        }

        private void UpdateValueVisibility()
        {
            var type = (JsonValueType)cmbType.SelectedIndex;
            bool needsValue = type != JsonValueType.Object && type != JsonValueType.Array && type != JsonValueType.Null;
            lblValue.Visible = needsValue;
            txtValue.Visible = needsValue;

            if (type == JsonValueType.Boolean)
            {
                txtValue.Text = "true";
            }
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (!isArrayItem && string.IsNullOrWhiteSpace(txtKey.Text))
            {
                MessageBox.Show("Key 不能為空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            var type = (JsonValueType)cmbType.SelectedIndex;

            // 驗證數值
            if (type == JsonValueType.Integer)
            {
                if (!long.TryParse(txtValue.Text, out _))
                {
                    MessageBox.Show("請輸入有效的整數！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                    return;
                }
            }
            else if (type == JsonValueType.Float)
            {
                if (!double.TryParse(txtValue.Text, out _))
                {
                    MessageBox.Show("請輸入有效的浮點數！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                    return;
                }
            }
            else if (type == JsonValueType.Boolean)
            {
                string v = txtValue.Text.Trim().ToLower();
                if (v != "true" && v != "false")
                {
                    MessageBox.Show("Boolean 值只能是 true 或 false！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                    return;
                }
            }
        }
    }
}