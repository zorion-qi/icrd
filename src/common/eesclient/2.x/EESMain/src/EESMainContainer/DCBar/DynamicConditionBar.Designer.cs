namespace EESMainContainer.DCBar
{
    partial class DynamicConditionbar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DynamicConditionbar));
            this.pnlMenuPanel_Top = new System.Windows.Forms.Panel();
            this.picAppFill = new System.Windows.Forms.PictureBox();
            this.picHide = new System.Windows.Forms.PictureBox();
            this.picApp = new System.Windows.Forms.PictureBox();
            this.pnlDCPanel_Fill = new System.Windows.Forms.Panel();
            this.pnlFill_DC = new System.Windows.Forms.Panel();
            this.picSlide = new System.Windows.Forms.PictureBox();
            this.picPinAuto = new System.Windows.Forms.PictureBox();
            this.picPinFix = new System.Windows.Forms.PictureBox();
            this.pnlMenuPanel = new System.Windows.Forms.Panel();
            this.pnlSlide = new System.Windows.Forms.Panel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlMenuPanel_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAppFill)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHide)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picApp)).BeginInit();
            this.pnlDCPanel_Fill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSlide)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPinAuto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPinFix)).BeginInit();
            this.pnlMenuPanel.SuspendLayout();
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
            this.picApp.Location = new System.Drawing.Point(0, 0);
            this.picApp.Name = "picApp";
            this.picApp.Size = new System.Drawing.Size(106, 27);
            this.picApp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picApp.TabIndex = 0;
            this.picApp.TabStop = false;
            this.picApp.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.picApp_MouseDoubleClick);
            // 
            // pnlDCPanel_Fill
            // 
            this.pnlDCPanel_Fill.AutoScroll = true;
            this.pnlDCPanel_Fill.Controls.Add(this.pnlFill_DC);
            this.pnlDCPanel_Fill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDCPanel_Fill.Location = new System.Drawing.Point(0, 27);
            this.pnlDCPanel_Fill.Name = "pnlDCPanel_Fill";
            this.pnlDCPanel_Fill.Size = new System.Drawing.Size(246, 469);
            this.pnlDCPanel_Fill.TabIndex = 1;
            // 
            // pnlFill_DC
            // 
            this.pnlFill_DC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFill_DC.Location = new System.Drawing.Point(0, 0);
            this.pnlFill_DC.Name = "pnlFill_DC";
            this.pnlFill_DC.Size = new System.Drawing.Size(246, 469);
            this.pnlFill_DC.TabIndex = 0;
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
            this.pnlMenuPanel.Controls.Add(this.pnlDCPanel_Fill);
            this.pnlMenuPanel.Controls.Add(this.picPinAuto);
            this.pnlMenuPanel.Controls.Add(this.picPinFix);
            this.pnlMenuPanel.Controls.Add(this.pnlMenuPanel_Top);
            this.pnlMenuPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenuPanel.Location = new System.Drawing.Point(0, 2);
            this.pnlMenuPanel.Name = "pnlMenuPanel";
            this.pnlMenuPanel.Size = new System.Drawing.Size(246, 496);
            this.pnlMenuPanel.TabIndex = 3;
            // 
            // pnlSlide
            // 
            this.pnlSlide.BackColor = System.Drawing.Color.White;
            this.pnlSlide.Controls.Add(this.picSlide);
            this.pnlSlide.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSlide.Location = new System.Drawing.Point(246, 0);
            this.pnlSlide.Name = "pnlSlide";
            this.pnlSlide.Size = new System.Drawing.Size(24, 498);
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
            // DynamicConditionbar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlMenuPanel);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlSlide);
            this.Name = "DynamicConditionbar";
            this.Padding = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.Size = new System.Drawing.Size(270, 499);
            this.Resize += new System.EventHandler(this.DynamicConditionbar_Resize);
            this.pnlMenuPanel_Top.ResumeLayout(false);
            this.pnlMenuPanel_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAppFill)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHide)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picApp)).EndInit();
            this.pnlDCPanel_Fill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSlide)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPinAuto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPinFix)).EndInit();
            this.pnlMenuPanel.ResumeLayout(false);
            this.pnlSlide.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMenuPanel_Top;
        private System.Windows.Forms.Panel pnlDCPanel_Fill;
        private System.Windows.Forms.Panel pnlFill_DC;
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




    }
}
