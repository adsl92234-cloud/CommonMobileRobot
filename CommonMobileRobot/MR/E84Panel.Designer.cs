namespace MobileRobot
{
    partial class E84Panel
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (commandForm != null)
                    commandForm.Dispose();
                if (components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tmrMonitor = new System.Windows.Forms.Timer(this.components);

            this.lblActiveTitle = new System.Windows.Forms.Label();
            this.lblValid = new System.Windows.Forms.Label();
            this.picValid = new System.Windows.Forms.PictureBox();
            this.lblCs0 = new System.Windows.Forms.Label();
            this.picCs0 = new System.Windows.Forms.PictureBox();
            this.lblCs1 = new System.Windows.Forms.Label();
            this.picCs1 = new System.Windows.Forms.PictureBox();
            this.lblTrReq = new System.Windows.Forms.Label();
            this.picTrReq = new System.Windows.Forms.PictureBox();
            this.lblBusy = new System.Windows.Forms.Label();
            this.picBusy = new System.Windows.Forms.PictureBox();
            this.lblCompt = new System.Windows.Forms.Label();
            this.picCompt = new System.Windows.Forms.PictureBox();
            this.lblSelect = new System.Windows.Forms.Label();
            this.picSelect = new System.Windows.Forms.PictureBox();
            this.lblCont = new System.Windows.Forms.Label();
            this.picCont = new System.Windows.Forms.PictureBox();

            this.lblDoorDescTitle = new System.Windows.Forms.Label();
            this.txtDoorDesc = new System.Windows.Forms.TextBox();
            this.btnCs1Start = new System.Windows.Forms.Button();

            this.lblPassiveTitle = new System.Windows.Forms.Label();
            this.lblLReq = new System.Windows.Forms.Label();
            this.picLReq = new System.Windows.Forms.PictureBox();
            this.lblUReq = new System.Windows.Forms.Label();
            this.picUReq = new System.Windows.Forms.PictureBox();
            this.lblReady = new System.Windows.Forms.Label();
            this.picReady = new System.Windows.Forms.PictureBox();
            this.lblHoAv = new System.Windows.Forms.Label();
            this.picHoAv = new System.Windows.Forms.PictureBox();
            this.lblEs = new System.Windows.Forms.Label();
            this.picEs = new System.Windows.Forms.PictureBox();
            this.lblGo = new System.Windows.Forms.Label();
            this.picGo = new System.Windows.Forms.PictureBox();

            this.lblStationTitle = new System.Windows.Forms.Label();
            this.lblValid2 = new System.Windows.Forms.Label();
            this.picValid2 = new System.Windows.Forms.PictureBox();
            this.lblStnBits = new System.Windows.Forms.Label();
            this.picStn1 = new System.Windows.Forms.PictureBox();
            this.picStn2 = new System.Windows.Forms.PictureBox();
            this.picStn3 = new System.Windows.Forms.PictureBox();
            this.picStn4 = new System.Windows.Forms.PictureBox();
            this.picStn5 = new System.Windows.Forms.PictureBox();
            this.picStn6 = new System.Windows.Forms.PictureBox();
            this.picStn7 = new System.Windows.Forms.PictureBox();
            this.lblStnValueTitle = new System.Windows.Forms.Label();
            this.txtStnValue = new System.Windows.Forms.TextBox();

            this.btnCommand = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblCurrentState = new System.Windows.Forms.Label();
            this.txtChannel1 = new System.Windows.Forms.TextBox();
            this.txtChannel2 = new System.Windows.Forms.TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.picValid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCs0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCs1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTrReq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBusy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCompt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSelect)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCont)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLReq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUReq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picReady)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHoAv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picValid2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn7)).BeginInit();
            this.SuspendLayout();

            // ===== tmrMonitor =====
            this.tmrMonitor.Interval = 300;
            this.tmrMonitor.Tick += new System.EventHandler(this.tmrMonitor_Tick);

            // ===== Active / DO column (left) =====
            this.lblActiveTitle.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Bold);
            this.lblActiveTitle.Location = new System.Drawing.Point(6, 2);
            this.lblActiveTitle.Name = "lblActiveTitle";
            this.lblActiveTitle.Size = new System.Drawing.Size(240, 18);
            this.lblActiveTitle.Text = "Active / DO (E84#1)";

            this.lblValid.Location = new System.Drawing.Point(6, 24);
            this.lblValid.Name = "lblValid";
            this.lblValid.Size = new System.Drawing.Size(70, 18);
            this.lblValid.Text = "VALID";
            this.picValid.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picValid.Location = new System.Drawing.Point(80, 23);
            this.picValid.Name = "picValid";
            this.picValid.Size = new System.Drawing.Size(20, 20);
            this.picValid.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picValid.TabStop = false;

            this.lblCs0.Location = new System.Drawing.Point(6, 46);
            this.lblCs0.Name = "lblCs0";
            this.lblCs0.Size = new System.Drawing.Size(70, 18);
            this.lblCs0.Text = "CS_0";
            this.picCs0.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picCs0.Location = new System.Drawing.Point(80, 45);
            this.picCs0.Name = "picCs0";
            this.picCs0.Size = new System.Drawing.Size(20, 20);
            this.picCs0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCs0.TabStop = false;

            this.lblCs1.Location = new System.Drawing.Point(6, 68);
            this.lblCs1.Name = "lblCs1";
            this.lblCs1.Size = new System.Drawing.Size(70, 18);
            this.lblCs1.Text = "CS_1";
            this.picCs1.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picCs1.Location = new System.Drawing.Point(80, 67);
            this.picCs1.Name = "picCs1";
            this.picCs1.Size = new System.Drawing.Size(20, 20);
            this.picCs1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCs1.TabStop = false;

            this.lblTrReq.Location = new System.Drawing.Point(6, 90);
            this.lblTrReq.Name = "lblTrReq";
            this.lblTrReq.Size = new System.Drawing.Size(70, 18);
            this.lblTrReq.Text = "TR_REQ";
            this.picTrReq.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picTrReq.Location = new System.Drawing.Point(80, 89);
            this.picTrReq.Name = "picTrReq";
            this.picTrReq.Size = new System.Drawing.Size(20, 20);
            this.picTrReq.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTrReq.TabStop = false;

            this.lblBusy.Location = new System.Drawing.Point(6, 112);
            this.lblBusy.Name = "lblBusy";
            this.lblBusy.Size = new System.Drawing.Size(70, 18);
            this.lblBusy.Text = "BUSY";
            this.picBusy.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picBusy.Location = new System.Drawing.Point(80, 111);
            this.picBusy.Name = "picBusy";
            this.picBusy.Size = new System.Drawing.Size(20, 20);
            this.picBusy.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBusy.TabStop = false;

            this.lblCompt.Location = new System.Drawing.Point(6, 134);
            this.lblCompt.Name = "lblCompt";
            this.lblCompt.Size = new System.Drawing.Size(70, 18);
            this.lblCompt.Text = "COMPT";
            this.picCompt.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picCompt.Location = new System.Drawing.Point(80, 133);
            this.picCompt.Name = "picCompt";
            this.picCompt.Size = new System.Drawing.Size(20, 20);
            this.picCompt.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCompt.TabStop = false;

            this.lblSelect.Location = new System.Drawing.Point(6, 156);
            this.lblSelect.Name = "lblSelect";
            this.lblSelect.Size = new System.Drawing.Size(70, 18);
            this.lblSelect.Text = "SELECT";
            this.picSelect.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picSelect.Location = new System.Drawing.Point(80, 155);
            this.picSelect.Name = "picSelect";
            this.picSelect.Size = new System.Drawing.Size(20, 20);
            this.picSelect.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSelect.TabStop = false;

            this.lblCont.Location = new System.Drawing.Point(6, 178);
            this.lblCont.Name = "lblCont";
            this.lblCont.Size = new System.Drawing.Size(70, 18);
            this.lblCont.Text = "CONT";
            this.picCont.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picCont.Location = new System.Drawing.Point(80, 177);
            this.picCont.Name = "picCont";
            this.picCont.Size = new System.Drawing.Size(20, 20);
            this.picCont.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCont.TabStop = false;

            // ===== CS_1 開門動作敘述 =====
            this.lblDoorDescTitle.Location = new System.Drawing.Point(6, 202);
            this.lblDoorDescTitle.Size = new System.Drawing.Size(230, 16);
            this.lblDoorDescTitle.Text = "CS_1 開門動作敘述 (啟動前必填)：";

            this.txtDoorDesc.Location = new System.Drawing.Point(6, 220);
            this.txtDoorDesc.Name = "txtDoorDesc";
            this.txtDoorDesc.Size = new System.Drawing.Size(230, 22);

            this.btnCs1Start.Location = new System.Drawing.Point(6, 246);
            this.btnCs1Start.Name = "btnCs1Start";
            this.btnCs1Start.Size = new System.Drawing.Size(230, 26);
            this.btnCs1Start.Text = "啟動 CS_1 (開 / 關門)";
            this.btnCs1Start.UseVisualStyleBackColor = true;
            this.btnCs1Start.Click += new System.EventHandler(this.btnCs1Start_Click);

            // ===== Passive / DI column (right) =====
            this.lblPassiveTitle.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Bold);
            this.lblPassiveTitle.Location = new System.Drawing.Point(256, 2);
            this.lblPassiveTitle.Name = "lblPassiveTitle";
            this.lblPassiveTitle.Size = new System.Drawing.Size(240, 18);
            this.lblPassiveTitle.Text = "Passive / DI (E84#1)";

            this.lblLReq.Location = new System.Drawing.Point(256, 24);
            this.lblLReq.Name = "lblLReq";
            this.lblLReq.Size = new System.Drawing.Size(70, 18);
            this.lblLReq.Text = "L_REQ";
            this.picLReq.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picLReq.Location = new System.Drawing.Point(330, 23);
            this.picLReq.Name = "picLReq";
            this.picLReq.Size = new System.Drawing.Size(20, 20);
            this.picLReq.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLReq.TabStop = false;

            this.lblUReq.Location = new System.Drawing.Point(256, 46);
            this.lblUReq.Name = "lblUReq";
            this.lblUReq.Size = new System.Drawing.Size(70, 18);
            this.lblUReq.Text = "U_REQ";
            this.picUReq.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picUReq.Location = new System.Drawing.Point(330, 45);
            this.picUReq.Name = "picUReq";
            this.picUReq.Size = new System.Drawing.Size(20, 20);
            this.picUReq.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUReq.TabStop = false;

            this.lblReady.Location = new System.Drawing.Point(256, 68);
            this.lblReady.Name = "lblReady";
            this.lblReady.Size = new System.Drawing.Size(70, 18);
            this.lblReady.Text = "READY";
            this.picReady.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picReady.Location = new System.Drawing.Point(330, 67);
            this.picReady.Name = "picReady";
            this.picReady.Size = new System.Drawing.Size(20, 20);
            this.picReady.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picReady.TabStop = false;

            this.lblHoAv.Location = new System.Drawing.Point(256, 90);
            this.lblHoAv.Name = "lblHoAv";
            this.lblHoAv.Size = new System.Drawing.Size(70, 18);
            this.lblHoAv.Text = "HO_AVBL";
            this.picHoAv.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picHoAv.Location = new System.Drawing.Point(330, 89);
            this.picHoAv.Name = "picHoAv";
            this.picHoAv.Size = new System.Drawing.Size(20, 20);
            this.picHoAv.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHoAv.TabStop = false;

            this.lblEs.Location = new System.Drawing.Point(256, 112);
            this.lblEs.Name = "lblEs";
            this.lblEs.Size = new System.Drawing.Size(70, 18);
            this.lblEs.Text = "ES";
            this.picEs.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picEs.Location = new System.Drawing.Point(330, 111);
            this.picEs.Name = "picEs";
            this.picEs.Size = new System.Drawing.Size(20, 20);
            this.picEs.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEs.TabStop = false;

            this.lblGo.Location = new System.Drawing.Point(256, 134);
            this.lblGo.Name = "lblGo";
            this.lblGo.Size = new System.Drawing.Size(70, 18);
            this.lblGo.Text = "GO";
            this.picGo.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picGo.Location = new System.Drawing.Point(330, 133);
            this.picGo.Name = "picGo";
            this.picGo.Size = new System.Drawing.Size(20, 20);
            this.picGo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGo.TabStop = false;

            // ===== E84 #2 儲位 (Station) =====
            this.lblStationTitle.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Bold);
            this.lblStationTitle.Location = new System.Drawing.Point(256, 158);
            this.lblStationTitle.Name = "lblStationTitle";
            this.lblStationTitle.Size = new System.Drawing.Size(240, 18);
            this.lblStationTitle.Text = "E84 #2 儲位 (Station)";

            this.lblValid2.Location = new System.Drawing.Point(256, 178);
            this.lblValid2.Name = "lblValid2";
            this.lblValid2.Size = new System.Drawing.Size(70, 18);
            this.lblValid2.Text = "VALID2";
            this.picValid2.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picValid2.Location = new System.Drawing.Point(330, 177);
            this.picValid2.Name = "picValid2";
            this.picValid2.Size = new System.Drawing.Size(20, 20);
            this.picValid2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picValid2.TabStop = false;

            this.lblStnBits.Location = new System.Drawing.Point(256, 202);
            this.lblStnBits.Size = new System.Drawing.Size(60, 18);
            this.lblStnBits.Text = "STN1~7:";

            this.picStn1.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picStn1.Location = new System.Drawing.Point(318, 202);
            this.picStn1.Name = "picStn1";
            this.picStn1.Size = new System.Drawing.Size(16, 16);
            this.picStn1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStn1.TabStop = false;
            this.picStn2.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picStn2.Location = new System.Drawing.Point(336, 202);
            this.picStn2.Name = "picStn2";
            this.picStn2.Size = new System.Drawing.Size(16, 16);
            this.picStn2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStn2.TabStop = false;
            this.picStn3.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picStn3.Location = new System.Drawing.Point(354, 202);
            this.picStn3.Name = "picStn3";
            this.picStn3.Size = new System.Drawing.Size(16, 16);
            this.picStn3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStn3.TabStop = false;
            this.picStn4.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picStn4.Location = new System.Drawing.Point(372, 202);
            this.picStn4.Name = "picStn4";
            this.picStn4.Size = new System.Drawing.Size(16, 16);
            this.picStn4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStn4.TabStop = false;
            this.picStn5.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picStn5.Location = new System.Drawing.Point(390, 202);
            this.picStn5.Name = "picStn5";
            this.picStn5.Size = new System.Drawing.Size(16, 16);
            this.picStn5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStn5.TabStop = false;
            this.picStn6.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picStn6.Location = new System.Drawing.Point(408, 202);
            this.picStn6.Name = "picStn6";
            this.picStn6.Size = new System.Drawing.Size(16, 16);
            this.picStn6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStn6.TabStop = false;
            this.picStn7.Image = global::CommonMobileRobot.Properties.Resources.E84_Green_Off;
            this.picStn7.Location = new System.Drawing.Point(426, 202);
            this.picStn7.Name = "picStn7";
            this.picStn7.Size = new System.Drawing.Size(16, 16);
            this.picStn7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStn7.TabStop = false;

            this.lblStnValueTitle.Location = new System.Drawing.Point(256, 226);
            this.lblStnValueTitle.Size = new System.Drawing.Size(90, 18);
            this.lblStnValueTitle.Text = "儲位 (十進位)：";

            this.txtStnValue.Location = new System.Drawing.Point(348, 224);
            this.txtStnValue.Name = "txtStnValue";
            this.txtStnValue.Size = new System.Drawing.Size(60, 22);
            this.txtStnValue.ReadOnly = true;
            this.txtStnValue.TabStop = false;
            this.txtStnValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtStnValue.Text = "-";

            this.lblCurrentState.BackColor = System.Drawing.Color.Gray;
            this.lblCurrentState.ForeColor = System.Drawing.Color.White;
            this.lblCurrentState.Location = new System.Drawing.Point(256, 250);
            this.lblCurrentState.Name = "lblCurrentState";
            this.lblCurrentState.Size = new System.Drawing.Size(240, 26);
            this.lblCurrentState.Text = "E84 #1 CurrentState: -";
            this.lblCurrentState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ===== Command =====
            this.btnCommand.Location = new System.Drawing.Point(6, 286);
            this.btnCommand.Name = "btnCommand";
            this.btnCommand.Size = new System.Drawing.Size(120, 28);
            this.btnCommand.Text = "Command";
            this.btnCommand.UseVisualStyleBackColor = true;
            this.btnCommand.Click += new System.EventHandler(this.btnCommand_Click);

            this.lblResult.Location = new System.Drawing.Point(132, 286);
            this.lblResult.Size = new System.Drawing.Size(378, 32);
            this.lblResult.Text = "";

            this.txtChannel1.Location = new System.Drawing.Point(6, 320);
            this.txtChannel1.Name = "txtChannel1";
            this.txtChannel1.ReadOnly = true;
            this.txtChannel1.Size = new System.Drawing.Size(500, 23);
            this.txtChannel1.TabStop = false;
            this.txtChannel1.Text = "E84 #1 尚未初始化";
            this.txtChannel2.Location = new System.Drawing.Point(6, 340);
            this.txtChannel2.Name = "txtChannel2";
            this.txtChannel2.ReadOnly = true;
            this.txtChannel2.Size = new System.Drawing.Size(500, 23);
            this.txtChannel2.TabStop = false;
            this.txtChannel2.Text = "E84 #2 尚未初始化";

            // ===== E84Panel =====
            this.Controls.Add(this.lblActiveTitle);
            this.Controls.Add(this.lblValid);
            this.Controls.Add(this.picValid);
            this.Controls.Add(this.lblCs0);
            this.Controls.Add(this.picCs0);
            this.Controls.Add(this.lblCs1);
            this.Controls.Add(this.picCs1);
            this.Controls.Add(this.lblTrReq);
            this.Controls.Add(this.picTrReq);
            this.Controls.Add(this.lblBusy);
            this.Controls.Add(this.picBusy);
            this.Controls.Add(this.lblCompt);
            this.Controls.Add(this.picCompt);
            this.Controls.Add(this.lblSelect);
            this.Controls.Add(this.picSelect);
            this.Controls.Add(this.lblCont);
            this.Controls.Add(this.picCont);
            this.Controls.Add(this.lblDoorDescTitle);
            this.Controls.Add(this.txtDoorDesc);
            this.Controls.Add(this.btnCs1Start);
            this.Controls.Add(this.lblPassiveTitle);
            this.Controls.Add(this.lblLReq);
            this.Controls.Add(this.picLReq);
            this.Controls.Add(this.lblUReq);
            this.Controls.Add(this.picUReq);
            this.Controls.Add(this.lblReady);
            this.Controls.Add(this.picReady);
            this.Controls.Add(this.lblHoAv);
            this.Controls.Add(this.picHoAv);
            this.Controls.Add(this.lblEs);
            this.Controls.Add(this.picEs);
            this.Controls.Add(this.lblGo);
            this.Controls.Add(this.picGo);
            this.Controls.Add(this.lblStationTitle);
            this.Controls.Add(this.lblValid2);
            this.Controls.Add(this.picValid2);
            this.Controls.Add(this.lblStnBits);
            this.Controls.Add(this.picStn1);
            this.Controls.Add(this.picStn2);
            this.Controls.Add(this.picStn3);
            this.Controls.Add(this.picStn4);
            this.Controls.Add(this.picStn5);
            this.Controls.Add(this.picStn6);
            this.Controls.Add(this.picStn7);
            this.Controls.Add(this.lblStnValueTitle);
            this.Controls.Add(this.txtStnValue);
            this.Controls.Add(this.lblCurrentState);
            this.Controls.Add(this.btnCommand);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtChannel1);
            this.Controls.Add(this.txtChannel2);
            this.Font = new System.Drawing.Font("微軟正黑體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Name = "E84Panel";
            this.Size = new System.Drawing.Size(510, 360);
            ((System.ComponentModel.ISupportInitialize)(this.picValid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCs0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCs1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTrReq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBusy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCompt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSelect)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCont)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLReq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUReq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picReady)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHoAv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picValid2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStn7)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer tmrMonitor;

        private System.Windows.Forms.Label lblCurrentState;
        private System.Windows.Forms.Label lblActiveTitle;
        private System.Windows.Forms.Label lblValid;
        private System.Windows.Forms.PictureBox picValid;
        private System.Windows.Forms.Label lblCs0;
        private System.Windows.Forms.PictureBox picCs0;
        private System.Windows.Forms.Label lblCs1;
        private System.Windows.Forms.PictureBox picCs1;
        private System.Windows.Forms.Label lblTrReq;
        private System.Windows.Forms.PictureBox picTrReq;
        private System.Windows.Forms.Label lblBusy;
        private System.Windows.Forms.PictureBox picBusy;
        private System.Windows.Forms.Label lblCompt;
        private System.Windows.Forms.PictureBox picCompt;
        private System.Windows.Forms.Label lblSelect;
        private System.Windows.Forms.PictureBox picSelect;
        private System.Windows.Forms.Label lblCont;
        private System.Windows.Forms.PictureBox picCont;

        private System.Windows.Forms.Label lblDoorDescTitle;
        private System.Windows.Forms.TextBox txtDoorDesc;
        private System.Windows.Forms.Button btnCs1Start;

        private System.Windows.Forms.Label lblPassiveTitle;
        private System.Windows.Forms.Label lblLReq;
        private System.Windows.Forms.PictureBox picLReq;
        private System.Windows.Forms.Label lblUReq;
        private System.Windows.Forms.PictureBox picUReq;
        private System.Windows.Forms.Label lblReady;
        private System.Windows.Forms.PictureBox picReady;
        private System.Windows.Forms.Label lblHoAv;
        private System.Windows.Forms.PictureBox picHoAv;
        private System.Windows.Forms.Label lblEs;
        private System.Windows.Forms.PictureBox picEs;
        private System.Windows.Forms.Label lblGo;
        private System.Windows.Forms.PictureBox picGo;

        private System.Windows.Forms.Label lblStationTitle;
        private System.Windows.Forms.Label lblValid2;
        private System.Windows.Forms.PictureBox picValid2;
        private System.Windows.Forms.Label lblStnBits;
        private System.Windows.Forms.PictureBox picStn1;
        private System.Windows.Forms.PictureBox picStn2;
        private System.Windows.Forms.PictureBox picStn3;
        private System.Windows.Forms.PictureBox picStn4;
        private System.Windows.Forms.PictureBox picStn5;
        private System.Windows.Forms.PictureBox picStn6;
        private System.Windows.Forms.PictureBox picStn7;
        private System.Windows.Forms.Label lblStnValueTitle;
        private System.Windows.Forms.TextBox txtStnValue;

        private System.Windows.Forms.Button btnCommand;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtChannel1;
        private System.Windows.Forms.TextBox txtChannel2;
    }
}
