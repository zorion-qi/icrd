namespace EESMainContainer
{
    partial class LogIn
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn));
            this.lblVersion = new System.Windows.Forms.Label();
            this.alphaFormTransformer1 = new EESMainContainer.AlphaFormTransformer();
            this.alphaFormMarker6 = new EESMainContainer.AlphaFormMarker();
            this.chkRemeberId = new System.Windows.Forms.CheckBox();
            this.alphaFormMarker3 = new EESMainContainer.AlphaFormMarker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.alphaFormMarker5 = new EESMainContainer.AlphaFormMarker();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.alphaFormMarker4 = new EESMainContainer.AlphaFormMarker();
            this.alphaFormMarker2 = new EESMainContainer.AlphaFormMarker();
            this.alphaFormMarker1 = new EESMainContainer.AlphaFormMarker();
            this.btxtUserID = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.btxtPassword = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.rpLogin = new EESMainContainer.RollPictureBox(this.components);
            this.rpCancel = new EESMainContainer.RollPictureBox(this.components);
            this.alphaFormTransformer1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rpLogin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpCancel)).BeginInit();
            this.SuspendLayout();
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.BackColor = System.Drawing.Color.Black;
            this.lblVersion.Font = new System.Drawing.Font("DotumChe", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblVersion.ForeColor = System.Drawing.Color.Gray;
            this.lblVersion.Location = new System.Drawing.Point(438, 406);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(71, 11);
            this.lblVersion.TabIndex = 15;
            this.lblVersion.Text = "1.5.00.0000";
            // 
            // alphaFormTransformer1
            // 
            this.alphaFormTransformer1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(235)))), ((int)(((byte)(222)))));   //Control
            this.alphaFormTransformer1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("alphaFormTransformer1.BackgroundImage")));
            this.alphaFormTransformer1.Controls.Add(this.alphaFormMarker6);
            this.alphaFormTransformer1.Controls.Add(this.chkRemeberId);
            this.alphaFormTransformer1.Controls.Add(this.alphaFormMarker3);
            this.alphaFormTransformer1.Controls.Add(this.panel1);
            this.alphaFormTransformer1.Controls.Add(this.alphaFormMarker4);
            this.alphaFormTransformer1.Controls.Add(this.alphaFormMarker2);
            this.alphaFormTransformer1.Controls.Add(this.alphaFormMarker1);
            this.alphaFormTransformer1.Controls.Add(this.btxtUserID);
            this.alphaFormTransformer1.Controls.Add(this.btxtPassword);
            this.alphaFormTransformer1.Controls.Add(this.rpLogin);
            this.alphaFormTransformer1.Controls.Add(this.rpCancel);
            this.alphaFormTransformer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alphaFormTransformer1.DragSleep = ((uint)(30u));
            this.alphaFormTransformer1.Location = new System.Drawing.Point(0, 0);
            this.alphaFormTransformer1.Name = "alphaFormTransformer1";
            this.alphaFormTransformer1.Size = new System.Drawing.Size(670, 439);
            this.alphaFormTransformer1.TabIndex = 0;
            // 
            // alphaFormMarker6
            // 
            this.alphaFormMarker6.FillBorder = ((uint)(4u));
            this.alphaFormMarker6.Location = new System.Drawing.Point(480, 230);
            this.alphaFormMarker6.Name = "alphaFormMarker6";
            this.alphaFormMarker6.Size = new System.Drawing.Size(17, 17);
            this.alphaFormMarker6.TabIndex = 16;
            // 
            // chkRemeberId
            // 
            this.chkRemeberId.AutoSize = true;
            this.chkRemeberId.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chkRemeberId.Location = new System.Drawing.Point(480, 233);
            this.chkRemeberId.Name = "chkRemeberId";
            this.chkRemeberId.Size = new System.Drawing.Size(15, 14);
            this.chkRemeberId.TabIndex = 1;
            this.chkRemeberId.UseVisualStyleBackColor = true;
            // 
            // alphaFormMarker3
            // 
            this.alphaFormMarker3.FillBorder = ((uint)(4u));
            this.alphaFormMarker3.Location = new System.Drawing.Point(512, 254);
            this.alphaFormMarker3.Name = "alphaFormMarker3";
            this.alphaFormMarker3.Size = new System.Drawing.Size(17, 17);
            this.alphaFormMarker3.TabIndex = 6;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.Controls.Add(this.alphaFormMarker5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblPhone);
            this.panel1.Location = new System.Drawing.Point(442, 312);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(73, 48);
            this.panel1.TabIndex = 12;
            // 
            // alphaFormMarker5
            // 
            this.alphaFormMarker5.FillBorder = ((uint)(4u));
            this.alphaFormMarker5.Location = new System.Drawing.Point(3, 0);
            this.alphaFormMarker5.Name = "alphaFormMarker5";
            this.alphaFormMarker5.Size = new System.Drawing.Size(17, 17);
            this.alphaFormMarker5.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(127)))), ((int)(((byte)(174)))));
            this.label1.Location = new System.Drawing.Point(26, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Developer";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(127)))), ((int)(((byte)(174)))));
            this.lblPhone.Location = new System.Drawing.Point(26, 16);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(29, 12);
            this.lblPhone.TabIndex = 0;
            this.lblPhone.Text = "7531";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPhone.Click += new System.EventHandler(this.lblPhone_Click);
            // 
            // alphaFormMarker4
            // 
            this.alphaFormMarker4.FillBorder = ((uint)(4u));
            this.alphaFormMarker4.Location = new System.Drawing.Point(562, 254);
            this.alphaFormMarker4.Name = "alphaFormMarker4";
            this.alphaFormMarker4.Size = new System.Drawing.Size(17, 17);
            this.alphaFormMarker4.TabIndex = 14;
            // 
            // alphaFormMarker2
            // 
            this.alphaFormMarker2.FillBorder = ((uint)(4u));
            this.alphaFormMarker2.Location = new System.Drawing.Point(513, 207);
            this.alphaFormMarker2.Name = "alphaFormMarker2";
            this.alphaFormMarker2.Size = new System.Drawing.Size(17, 17);
            this.alphaFormMarker2.TabIndex = 5;
            // 
            // alphaFormMarker1
            // 
            this.alphaFormMarker1.FillBorder = ((uint)(4u));
            this.alphaFormMarker1.Location = new System.Drawing.Point(512, 185);
            this.alphaFormMarker1.Name = "alphaFormMarker1";
            this.alphaFormMarker1.Size = new System.Drawing.Size(17, 17);
            this.alphaFormMarker1.TabIndex = 4;
            // 
            // btxtUserID
            // 
            this.btxtUserID.BssClass = "";
            this.btxtUserID.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtUserID.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtUserID.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtUserID.IsMultiLanguage = true;
            this.btxtUserID.Key = "";
            this.btxtUserID.Location = new System.Drawing.Point(480, 181);
            this.btxtUserID.Name = "btxtUserID";
            this.btxtUserID.Size = new System.Drawing.Size(117, 21);
            this.btxtUserID.TabIndex = 0;
            // 
            // btxtPassword
            // 
            this.btxtPassword.BssClass = "";
            this.btxtPassword.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtPassword.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtPassword.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtPassword.IsMultiLanguage = true;
            this.btxtPassword.Key = "";
            this.btxtPassword.Location = new System.Drawing.Point(480, 207);
            this.btxtPassword.Name = "btxtPassword";
            this.btxtPassword.Size = new System.Drawing.Size(117, 21);
            this.btxtPassword.TabIndex = 0;
            // 
            // rpLogin
            // 
            this.rpLogin.Image = ((System.Drawing.Image)(resources.GetObject("rpLogin.Image")));
            this.rpLogin.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpLogin.ImageRollOver")));
            this.rpLogin.Location = new System.Drawing.Point(476, 249);
            this.rpLogin.Name = "rpLogin";
            this.rpLogin.Order = 0;
            this.rpLogin.Size = new System.Drawing.Size(62, 36);
            this.rpLogin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.rpLogin.TabIndex = 8;
            this.rpLogin.TabStop = false;
            // 
            // rpCancel
            // 
            this.rpCancel.Image = ((System.Drawing.Image)(resources.GetObject("rpCancel.Image")));
            this.rpCancel.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpCancel.ImageRollOver")));
            this.rpCancel.Location = new System.Drawing.Point(538, 248);
            this.rpCancel.Name = "rpCancel";
            this.rpCancel.Order = 0;
            this.rpCancel.Size = new System.Drawing.Size(62, 36);
            this.rpCancel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.rpCancel.TabIndex = 9;
            this.rpCancel.TabStop = false;
            // 
            // LogIn
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(670, 439);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.alphaFormTransformer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LogIn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.LogIn_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.LogIn_Paint);
            this.alphaFormTransformer1.ResumeLayout(false);
            this.alphaFormTransformer1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rpLogin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpCancel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private AlphaFormTransformer alphaFormTransformer1;
        private BISTel.PeakPerformance.Client.BISTelControl.BTextBox btxtPassword;
        private BISTel.PeakPerformance.Client.BISTelControl.BTextBox btxtUserID;
        private AlphaFormMarker alphaFormMarker3;
        private AlphaFormMarker alphaFormMarker2;
        private AlphaFormMarker alphaFormMarker1;
        private RollPictureBox rpLogin;
        private RollPictureBox rpCancel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label label1;
        private AlphaFormMarker alphaFormMarker4;
        private AlphaFormMarker alphaFormMarker5;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.CheckBox chkRemeberId;
        private AlphaFormMarker alphaFormMarker6;
    }
}