namespace EESMainContainer
{
    partial class PopupForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PopupForm));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.picIcon = new System.Windows.Forms.PictureBox();
            this.pnlTop_Middle = new System.Windows.Forms.Panel();
            this.pnlTop_Middle_Right = new System.Windows.Forms.Panel();
            this.picTop_Left = new System.Windows.Forms.PictureBox();
            this.picTop_Right = new System.Windows.Forms.PictureBox();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.picBottom_Right = new System.Windows.Forms.PictureBox();
            this.picBottom_Midlle = new System.Windows.Forms.PictureBox();
            this.picBottom_Left = new System.Windows.Forms.PictureBox();
            this.picLeft = new System.Windows.Forms.PictureBox();
            this.picRight = new System.Windows.Forms.PictureBox();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.rpicMinimize = new EESMainContainer.RollPictureBox(this.components);
            this.rpicNormal = new EESMainContainer.RollPictureBox(this.components);
            this.rpicClose = new EESMainContainer.RollPictureBox(this.components);
            this.rpicMaximize = new EESMainContainer.RollPictureBox(this.components);
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.pnlTop_Middle.SuspendLayout();
            this.pnlTop_Middle_Right.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTop_Left)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop_Right)).BeginInit();
            this.pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBottom_Right)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBottom_Midlle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBottom_Left)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpicMinimize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpicNormal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpicClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpicMaximize)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.picIcon);
            this.pnlTop.Controls.Add(this.pnlTop_Middle);
            this.pnlTop.Controls.Add(this.picTop_Left);
            this.pnlTop.Controls.Add(this.picTop_Right);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(538, 38);
            this.pnlTop.TabIndex = 0;
            // 
            // picIcon
            // 
            this.picIcon.Image = ((System.Drawing.Image)(resources.GetObject("picIcon.Image")));
            this.picIcon.Location = new System.Drawing.Point(13, 15);
            this.picIcon.Name = "picIcon";
            this.picIcon.Size = new System.Drawing.Size(14, 13);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picIcon.TabIndex = 6;
            this.picIcon.TabStop = false;
            // 
            // pnlTop_Middle
            // 
            this.pnlTop_Middle.BackColor = System.Drawing.Color.Transparent;
            this.pnlTop_Middle.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlTop_Middle.BackgroundImage")));
            this.pnlTop_Middle.Controls.Add(this.pnlTop_Middle_Right);
            this.pnlTop_Middle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop_Middle.Location = new System.Drawing.Point(30, 0);
            this.pnlTop_Middle.Name = "pnlTop_Middle";
            this.pnlTop_Middle.Size = new System.Drawing.Size(485, 38);
            this.pnlTop_Middle.TabIndex = 1;
            this.pnlTop_Middle.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Middle_Paint);
            // 
            // pnlTop_Middle_Right
            // 
            this.pnlTop_Middle_Right.Controls.Add(this.rpicMinimize);
            this.pnlTop_Middle_Right.Controls.Add(this.rpicNormal);
            this.pnlTop_Middle_Right.Controls.Add(this.rpicClose);
            this.pnlTop_Middle_Right.Controls.Add(this.rpicMaximize);
            this.pnlTop_Middle_Right.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlTop_Middle_Right.Location = new System.Drawing.Point(393, 0);
            this.pnlTop_Middle_Right.Name = "pnlTop_Middle_Right";
            this.pnlTop_Middle_Right.Size = new System.Drawing.Size(92, 38);
            this.pnlTop_Middle_Right.TabIndex = 5;
            // 
            // picTop_Left
            // 
            this.picTop_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.picTop_Left.Image = ((System.Drawing.Image)(resources.GetObject("picTop_Left.Image")));
            this.picTop_Left.Location = new System.Drawing.Point(0, 0);
            this.picTop_Left.Name = "picTop_Left";
            this.picTop_Left.Size = new System.Drawing.Size(30, 38);
            this.picTop_Left.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picTop_Left.TabIndex = 0;
            this.picTop_Left.TabStop = false;
            // 
            // picTop_Right
            // 
            this.picTop_Right.Dock = System.Windows.Forms.DockStyle.Right;
            this.picTop_Right.Image = ((System.Drawing.Image)(resources.GetObject("picTop_Right.Image")));
            this.picTop_Right.Location = new System.Drawing.Point(515, 0);
            this.picTop_Right.Name = "picTop_Right";
            this.picTop_Right.Size = new System.Drawing.Size(23, 38);
            this.picTop_Right.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picTop_Right.TabIndex = 0;
            this.picTop_Right.TabStop = false;
            // 
            // pnlBottom
            // 
            this.pnlBottom.Controls.Add(this.picBottom_Right);
            this.pnlBottom.Controls.Add(this.picBottom_Midlle);
            this.pnlBottom.Controls.Add(this.picBottom_Left);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 555);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(538, 21);
            this.pnlBottom.TabIndex = 0;
            // 
            // picBottom_Right
            // 
            this.picBottom_Right.Dock = System.Windows.Forms.DockStyle.Right;
            this.picBottom_Right.Image = ((System.Drawing.Image)(resources.GetObject("picBottom_Right.Image")));
            this.picBottom_Right.Location = new System.Drawing.Point(515, 0);
            this.picBottom_Right.Name = "picBottom_Right";
            this.picBottom_Right.Size = new System.Drawing.Size(23, 21);
            this.picBottom_Right.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picBottom_Right.TabIndex = 0;
            this.picBottom_Right.TabStop = false;
            // 
            // picBottom_Midlle
            // 
            this.picBottom_Midlle.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picBottom_Midlle.BackgroundImage")));
            this.picBottom_Midlle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picBottom_Midlle.Location = new System.Drawing.Point(30, 0);
            this.picBottom_Midlle.Name = "picBottom_Midlle";
            this.picBottom_Midlle.Size = new System.Drawing.Size(508, 21);
            this.picBottom_Midlle.TabIndex = 0;
            this.picBottom_Midlle.TabStop = false;
            // 
            // picBottom_Left
            // 
            this.picBottom_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.picBottom_Left.Image = ((System.Drawing.Image)(resources.GetObject("picBottom_Left.Image")));
            this.picBottom_Left.Location = new System.Drawing.Point(0, 0);
            this.picBottom_Left.Name = "picBottom_Left";
            this.picBottom_Left.Size = new System.Drawing.Size(30, 21);
            this.picBottom_Left.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picBottom_Left.TabIndex = 0;
            this.picBottom_Left.TabStop = false;
            // 
            // picLeft
            // 
            this.picLeft.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picLeft.BackgroundImage")));
            this.picLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.picLeft.Location = new System.Drawing.Point(0, 38);
            this.picLeft.Name = "picLeft";
            this.picLeft.Size = new System.Drawing.Size(6, 517);
            this.picLeft.TabIndex = 1;
            this.picLeft.TabStop = false;
            // 
            // picRight
            // 
            this.picRight.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picRight.BackgroundImage")));
            this.picRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.picRight.Location = new System.Drawing.Point(532, 38);
            this.picRight.Name = "picRight";
            this.picRight.Size = new System.Drawing.Size(6, 517);
            this.picRight.TabIndex = 1;
            this.picRight.TabStop = false;
            // 
            // pnlMain
            // 
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(6, 38);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(526, 517);
            this.pnlMain.TabIndex = 2;
            // 
            // rpicMinimize
            // 
            this.rpicMinimize.Image = ((System.Drawing.Image)(resources.GetObject("rpicMinimize.Image")));
            this.rpicMinimize.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpicMinimize.ImageRollOver")));
            this.rpicMinimize.Location = new System.Drawing.Point(40, 14);
            this.rpicMinimize.Name = "rpicMinimize";
            this.rpicMinimize.Order = 0;
            this.rpicMinimize.Size = new System.Drawing.Size(16, 16);
            this.rpicMinimize.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.rpicMinimize.TabIndex = 1;
            this.rpicMinimize.TabStop = false;
            // 
            // rpicNormal
            // 
            this.rpicNormal.Image = ((System.Drawing.Image)(resources.GetObject("rpicNormal.Image")));
            this.rpicNormal.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpicNormal.ImageRollOver")));
            this.rpicNormal.Location = new System.Drawing.Point(57, 14);
            this.rpicNormal.Name = "rpicNormal";
            this.rpicNormal.Order = 0;
            this.rpicNormal.Size = new System.Drawing.Size(16, 16);
            this.rpicNormal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.rpicNormal.TabIndex = 3;
            this.rpicNormal.TabStop = false;
            // 
            // rpicClose
            // 
            this.rpicClose.Image = ((System.Drawing.Image)(resources.GetObject("rpicClose.Image")));
            this.rpicClose.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpicClose.ImageRollOver")));
            this.rpicClose.Location = new System.Drawing.Point(74, 14);
            this.rpicClose.Name = "rpicClose";
            this.rpicClose.Order = 0;
            this.rpicClose.Size = new System.Drawing.Size(16, 16);
            this.rpicClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.rpicClose.TabIndex = 2;
            this.rpicClose.TabStop = false;
            // 
            // rpicMaximize
            // 
            this.rpicMaximize.Image = ((System.Drawing.Image)(resources.GetObject("rpicMaximize.Image")));
            this.rpicMaximize.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpicMaximize.ImageRollOver")));
            this.rpicMaximize.Location = new System.Drawing.Point(57, 14);
            this.rpicMaximize.Name = "rpicMaximize";
            this.rpicMaximize.Order = 0;
            this.rpicMaximize.Size = new System.Drawing.Size(16, 16);
            this.rpicMaximize.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.rpicMaximize.TabIndex = 4;
            this.rpicMaximize.TabStop = false;
            this.rpicMaximize.Visible = false;
            // 
            // PopupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(538, 576);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.picRight);
            this.Controls.Add(this.picLeft);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PopupForm";
            this.Text = "PopupForm";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            this.pnlTop_Middle.ResumeLayout(false);
            this.pnlTop_Middle_Right.ResumeLayout(false);
            this.pnlTop_Middle_Right.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTop_Left)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTop_Right)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBottom_Right)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBottom_Midlle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBottom_Left)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpicMinimize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpicNormal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpicClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpicMaximize)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.PictureBox picLeft;
        private System.Windows.Forms.PictureBox picRight;
        private System.Windows.Forms.PictureBox picTop_Left;
        private System.Windows.Forms.PictureBox picTop_Right;
        private System.Windows.Forms.PictureBox picBottom_Right;
        private System.Windows.Forms.PictureBox picBottom_Midlle;
        private System.Windows.Forms.PictureBox picBottom_Left;
        private System.Windows.Forms.Panel pnlTop_Middle;
        private System.Windows.Forms.Panel pnlTop_Middle_Right;
        private RollPictureBox rpicMinimize;
        private RollPictureBox rpicNormal;
        private RollPictureBox rpicClose;
        private RollPictureBox rpicMaximize;
        private System.Windows.Forms.PictureBox picIcon;
        public System.Windows.Forms.Panel pnlMain;


    }
}