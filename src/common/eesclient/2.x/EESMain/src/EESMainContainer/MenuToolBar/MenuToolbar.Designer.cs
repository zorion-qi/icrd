namespace EESMainContainer
{
    partial class MenuToolbar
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

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuToolbar));
            this.pnlMenuPanel_Top = new System.Windows.Forms.Panel();
            this.picAppFill = new System.Windows.Forms.PictureBox();
            this.picHide = new System.Windows.Forms.PictureBox();
            this.picApp = new System.Windows.Forms.PictureBox();
            this.pnlMenuPanel_Fill = new System.Windows.Forms.Panel();
            this.pnlFill_Menu = new System.Windows.Forms.Panel();
            this.picSlide = new System.Windows.Forms.PictureBox();
            this.picPinAuto = new System.Windows.Forms.PictureBox();
            this.picPinFix = new System.Windows.Forms.PictureBox();
            this.pnlMenuPanel = new System.Windows.Forms.Panel();
            this.pnlInformation = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.bLabel1 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bcboArea = new BISTel.PeakPerformance.Client.BISTelControl.BComboBox();
            this.picLogOut = new System.Windows.Forms.PictureBox();
            this.blblCall = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblName = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlSlide = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlMenuPanel_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAppFill)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHide)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picApp)).BeginInit();
            this.pnlMenuPanel_Fill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSlide)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPinAuto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPinFix)).BeginInit();
            this.pnlMenuPanel.SuspendLayout();
            this.pnlInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogOut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlSlide.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenuPanel_Top
            // 
            this.pnlMenuPanel_Top.Controls.Add(this.picAppFill);
            this.pnlMenuPanel_Top.Controls.Add(this.picHide);
            this.pnlMenuPanel_Top.Controls.Add(this.picApp);
            this.pnlMenuPanel_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuPanel_Top.Location = new System.Drawing.Point(0, 0);
            this.pnlMenuPanel_Top.Name = "pnlMenuPanel_Top";
            this.pnlMenuPanel_Top.Size = new System.Drawing.Size(246, 27);
            this.pnlMenuPanel_Top.TabIndex = 0;
            // 
            // picAppFill
            // 
            this.picAppFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picAppFill.Image = ((System.Drawing.Image)(resources.GetObject("picAppFill.Image")));
            this.picAppFill.Location = new System.Drawing.Point(106, 0);
            this.picAppFill.Name = "picAppFill";
            this.picAppFill.Size = new System.Drawing.Size(118, 27);
            this.picAppFill.TabIndex = 0;
            this.picAppFill.TabStop = false;
            this.picAppFill.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.picAppFill_MouseDoubleClick);
            // 
            // picHide
            // 
            this.picHide.Dock = System.Windows.Forms.DockStyle.Right;
            this.picHide.Image = ((System.Drawing.Image)(resources.GetObject("picHide.Image")));
            this.picHide.Location = new System.Drawing.Point(224, 0);
            this.picHide.Name = "picHide";
            this.picHide.Size = new System.Drawing.Size(22, 27);
            this.picHide.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picHide.TabIndex = 0;
            this.picHide.TabStop = false;
            this.picHide.Click += new System.EventHandler(this.picHide_Click);
            // 
            // picApp
            // 
            this.picApp.Dock = System.Windows.Forms.DockStyle.Left;
            this.picApp.Image = ((System.Drawing.Image)(resources.GetObject("picApp.Image")));
            this.picApp.Location = new System.Drawing.Point(0, 0);
            this.picApp.Name = "picApp";
            this.picApp.Size = new System.Drawing.Size(106, 27);
            this.picApp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picApp.TabIndex = 0;
            this.picApp.TabStop = false;
            this.picApp.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.picApp_MouseDoubleClick);
            // 
            // pnlMenuPanel_Fill
            // 
            this.pnlMenuPanel_Fill.AutoScroll = true;
            this.pnlMenuPanel_Fill.Controls.Add(this.pnlFill_Menu);
            this.pnlMenuPanel_Fill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenuPanel_Fill.Location = new System.Drawing.Point(0, 27);
            this.pnlMenuPanel_Fill.Name = "pnlMenuPanel_Fill";
            this.pnlMenuPanel_Fill.Size = new System.Drawing.Size(246, 400);
            this.pnlMenuPanel_Fill.TabIndex = 1;
            // 
            // pnlFill_Menu
            // 
            this.pnlFill_Menu.Location = new System.Drawing.Point(56, 8);
            this.pnlFill_Menu.Name = "pnlFill_Menu";
            this.pnlFill_Menu.Size = new System.Drawing.Size(184, 368);
            this.pnlFill_Menu.TabIndex = 0;
            // 
            // picSlide
            // 
            this.picSlide.BackColor = System.Drawing.Color.White;
            this.picSlide.Dock = System.Windows.Forms.DockStyle.Top;
            this.picSlide.Image = ((System.Drawing.Image)(resources.GetObject("picSlide.Image")));
            this.picSlide.Location = new System.Drawing.Point(0, 0);
            this.picSlide.Name = "picSlide";
            this.picSlide.Size = new System.Drawing.Size(24, 173);
            this.picSlide.TabIndex = 2;
            this.picSlide.TabStop = false;
            this.picSlide.Click += new System.EventHandler(this.picSlide_Click);
            this.picSlide.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.picSlide_MouseDoubleClick);
            this.picSlide.MouseHover += new System.EventHandler(this.picSlide_MouseHover);
            // 
            // picPinAuto
            // 
            this.picPinAuto.Image = ((System.Drawing.Image)(resources.GetObject("picPinAuto.Image")));
            this.picPinAuto.Location = new System.Drawing.Point(101, 35);
            this.picPinAuto.Name = "picPinAuto";
            this.picPinAuto.Size = new System.Drawing.Size(43, 39);
            this.picPinAuto.TabIndex = 1;
            this.picPinAuto.TabStop = false;
            this.picPinAuto.Visible = false;
            // 
            // picPinFix
            // 
            this.picPinFix.Image = ((System.Drawing.Image)(resources.GetObject("picPinFix.Image")));
            this.picPinFix.Location = new System.Drawing.Point(150, 24);
            this.picPinFix.Name = "picPinFix";
            this.picPinFix.Size = new System.Drawing.Size(100, 50);
            this.picPinFix.TabIndex = 2;
            this.picPinFix.TabStop = false;
            this.picPinFix.Visible = false;
            // 
            // pnlMenuPanel
            // 
            this.pnlMenuPanel.Controls.Add(this.pnlMenuPanel_Fill);
            this.pnlMenuPanel.Controls.Add(this.pnlInformation);
            this.pnlMenuPanel.Controls.Add(this.picPinAuto);
            this.pnlMenuPanel.Controls.Add(this.picPinFix);
            this.pnlMenuPanel.Controls.Add(this.pnlMenuPanel_Top);
            this.pnlMenuPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenuPanel.Location = new System.Drawing.Point(0, 2);
            this.pnlMenuPanel.Name = "pnlMenuPanel";
            this.pnlMenuPanel.Size = new System.Drawing.Size(246, 497);
            this.pnlMenuPanel.TabIndex = 3;
            // 
            // pnlInformation
            // 
            this.pnlInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(236)))), ((int)(((byte)(238)))));
            this.pnlInformation.Controls.Add(this.pictureBox4);
            this.pnlInformation.Controls.Add(this.pictureBox3);
            this.pnlInformation.Controls.Add(this.pictureBox2);
            this.pnlInformation.Controls.Add(this.bLabel1);
            this.pnlInformation.Controls.Add(this.bcboArea);
            this.pnlInformation.Controls.Add(this.picLogOut);
            this.pnlInformation.Controls.Add(this.blblCall);
            this.pnlInformation.Controls.Add(this.blblName);
            this.pnlInformation.Controls.Add(this.pictureBox1);
            this.pnlInformation.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlInformation.Location = new System.Drawing.Point(0, 427);
            this.pnlInformation.Name = "pnlInformation";
            this.pnlInformation.Size = new System.Drawing.Size(246, 70);
            this.pnlInformation.TabIndex = 6;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(12, 12);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(15, 15);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox4.TabIndex = 10;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(12, 50);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(14, 15);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox3.TabIndex = 9;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(12, 31);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(14, 15);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // bLabel1
            // 
            this.bLabel1.AutoSize = true;
            this.bLabel1.BssClass = "";
            this.bLabel1.CustomTextAlign = "";
            this.bLabel1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(124)))), ((int)(((byte)(157)))));
            this.bLabel1.IsMultiLanguage = true;
            this.bLabel1.Key = "";
            this.bLabel1.Location = new System.Drawing.Point(29, 13);
            this.bLabel1.Name = "bLabel1";
            this.bLabel1.Size = new System.Drawing.Size(34, 13);
            this.bLabel1.TabIndex = 7;
            this.bLabel1.Text = "AREA";
            this.bLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bcboArea
            // 
            this.bcboArea.BssClass = "";
            this.bcboArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bcboArea.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bcboArea.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(124)))), ((int)(((byte)(157)))));
            this.bcboArea.FormattingEnabled = true;
            this.bcboArea.IsMultiLanguage = true;
            this.bcboArea.Key = "";
            this.bcboArea.Location = new System.Drawing.Point(64, 8);
            this.bcboArea.Name = "bcboArea";
            this.bcboArea.Size = new System.Drawing.Size(97, 21);
            this.bcboArea.TabIndex = 5;
            this.bcboArea.SelectionChangeCommitted += new System.EventHandler(this.bcboArea_SelectionChangeCommitted);
            this.bcboArea.DropDown += new System.EventHandler(this.bcboArea_DropDown);
            // 
            // picLogOut
            // 
            this.picLogOut.Image = ((System.Drawing.Image)(resources.GetObject("picLogOut.Image")));
            this.picLogOut.Location = new System.Drawing.Point(30, 32);
            this.picLogOut.Name = "picLogOut";
            this.picLogOut.Size = new System.Drawing.Size(41, 14);
            this.picLogOut.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picLogOut.TabIndex = 4;
            this.picLogOut.TabStop = false;
            this.picLogOut.MouseLeave += new System.EventHandler(this.picLogOut_MouseLeave);
            this.picLogOut.Click += new System.EventHandler(this.picLogOut_Click);
            this.picLogOut.MouseHover += new System.EventHandler(this.picLogOut_MouseHover);
            // 
            // blblCall
            // 
            this.blblCall.AutoSize = true;
            this.blblCall.BssClass = "";
            this.blblCall.CustomTextAlign = "";
            this.blblCall.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblCall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(124)))), ((int)(((byte)(157)))));
            this.blblCall.IsMultiLanguage = true;
            this.blblCall.Key = "";
            this.blblCall.Location = new System.Drawing.Point(28, 52);
            this.blblCall.Name = "blblCall";
            this.blblCall.Size = new System.Drawing.Size(101, 13);
            this.blblCall.TabIndex = 3;
            this.blblCall.Text = "Developer 7531, 7532";
            this.blblCall.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblName
            // 
            this.blblName.AutoSize = true;
            this.blblName.BssClass = "";
            this.blblName.CustomTextAlign = "";
            this.blblName.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(124)))), ((int)(((byte)(157)))));
            this.blblName.IsMultiLanguage = true;
            this.blblName.Key = "";
            this.blblName.Location = new System.Drawing.Point(72, 33);
            this.blblName.Name = "blblName";
            this.blblName.Size = new System.Drawing.Size(43, 13);
            this.blblName.TabIndex = 3;
            this.blblName.Text = "BIS";
            this.blblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(246, 7);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pnlSlide
            // 
            this.pnlSlide.BackColor = System.Drawing.Color.White;
            this.pnlSlide.Controls.Add(this.picSlide);
            this.pnlSlide.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSlide.Location = new System.Drawing.Point(246, 0);
            this.pnlSlide.Name = "pnlSlide";
            this.pnlSlide.Size = new System.Drawing.Size(24, 499);
            this.pnlSlide.TabIndex = 4;
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pnlTop
            // 
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(246, 2);
            this.pnlTop.TabIndex = 5;
            // 
            // MenuToolbar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlMenuPanel);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlSlide);
            this.Name = "MenuToolbar";
            this.Size = new System.Drawing.Size(270, 499);
            this.pnlMenuPanel_Top.ResumeLayout(false);
            this.pnlMenuPanel_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAppFill)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHide)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picApp)).EndInit();
            this.pnlMenuPanel_Fill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSlide)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPinAuto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPinFix)).EndInit();
            this.pnlMenuPanel.ResumeLayout(false);
            this.pnlInformation.ResumeLayout(false);
            this.pnlInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogOut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlSlide.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMenuPanel_Top;
        private System.Windows.Forms.Panel pnlMenuPanel_Fill;
        private System.Windows.Forms.Panel pnlFill_Menu;
        private System.Windows.Forms.PictureBox picHide;
        private System.Windows.Forms.PictureBox picAppFill;
        private System.Windows.Forms.PictureBox picApp;
        private System.Windows.Forms.PictureBox picSlide;
        private System.Windows.Forms.PictureBox picPinAuto;
        private System.Windows.Forms.PictureBox picPinFix;
        private System.Windows.Forms.Panel pnlMenuPanel;
        private System.Windows.Forms.Panel pnlSlide;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlInformation;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblCall;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox picLogOut;
        private BISTel.PeakPerformance.Client.BISTelControl.BComboBox bcboArea;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel1;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;




    }
}
