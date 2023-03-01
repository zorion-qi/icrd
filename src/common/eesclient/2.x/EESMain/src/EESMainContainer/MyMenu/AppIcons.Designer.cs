namespace EESMainContainer
{
    partial class AppIcons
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AppIcons));
            this.picAppIcon = new System.Windows.Forms.PictureBox();
            this.picRight = new System.Windows.Forms.PictureBox();
            this.pnlFill = new System.Windows.Forms.Panel();
            this.picSpaceRight = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picAppIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSpaceRight)).BeginInit();
            this.SuspendLayout();
            // 
            // picAppIcon
            // 
            this.picAppIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.picAppIcon.Image = ((System.Drawing.Image)(resources.GetObject("picAppIcon.Image")));
            this.picAppIcon.Location = new System.Drawing.Point(0, 0);
            this.picAppIcon.Name = "picAppIcon";
            this.picAppIcon.Size = new System.Drawing.Size(32, 26);
            this.picAppIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picAppIcon.TabIndex = 0;
            this.picAppIcon.TabStop = false;
            this.picAppIcon.MouseLeave += new System.EventHandler(this.picAppIcon_MouseLeave);
            this.picAppIcon.Click += new System.EventHandler(this.picAppIcon_Click);
            this.picAppIcon.MouseHover += new System.EventHandler(this.picAppIcon_MouseHover);
            // 
            // picRight
            // 
            this.picRight.BackColor = System.Drawing.Color.White;
            this.picRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.picRight.Location = new System.Drawing.Point(104, 0);
            this.picRight.Name = "picRight";
            this.picRight.Size = new System.Drawing.Size(4, 26);
            this.picRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picRight.TabIndex = 1;
            this.picRight.TabStop = false;
            // 
            // pnlFill
            // 
            this.pnlFill.BackColor = System.Drawing.Color.White;
            this.pnlFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFill.Location = new System.Drawing.Point(32, 0);
            this.pnlFill.Name = "pnlFill";
            this.pnlFill.Size = new System.Drawing.Size(72, 26);
            this.pnlFill.TabIndex = 2;
            // 
            // picSpaceRight
            // 
            this.picSpaceRight.BackColor = System.Drawing.Color.White;
            this.picSpaceRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.picSpaceRight.Location = new System.Drawing.Point(108, 0);
            this.picSpaceRight.Name = "picSpaceRight";
            this.picSpaceRight.Size = new System.Drawing.Size(3, 26);
            this.picSpaceRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picSpaceRight.TabIndex = 1;
            this.picSpaceRight.TabStop = false;
            // 
            // AppIcons
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlFill);
            this.Controls.Add(this.picRight);
            this.Controls.Add(this.picAppIcon);
            this.Controls.Add(this.picSpaceRight);
            this.Name = "AppIcons";
            this.Size = new System.Drawing.Size(111, 26);
            ((System.ComponentModel.ISupportInitialize)(this.picAppIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSpaceRight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picAppIcon;
        private System.Windows.Forms.PictureBox picRight;
        private System.Windows.Forms.Panel pnlFill;
        private System.Windows.Forms.PictureBox picSpaceRight;
    }
}
