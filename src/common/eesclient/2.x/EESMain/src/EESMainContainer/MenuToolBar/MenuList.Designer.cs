namespace EESMainContainer
{
    partial class MenuList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuList));
            this.pnlSubMenu = new System.Windows.Forms.Panel();
            this.picImage = new System.Windows.Forms.PictureBox();
            this.picTemp = new System.Windows.Forms.PictureBox();
            this.pnlMenuName = new EESMainContainer.TextPanel();
            this.pnlSubMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTemp)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSubMenu
            // 
            this.pnlSubMenu.Controls.Add(this.picImage);
            this.pnlSubMenu.Controls.Add(this.picTemp);
            this.pnlSubMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSubMenu.Location = new System.Drawing.Point(0, 25);
            this.pnlSubMenu.Name = "pnlSubMenu";
            this.pnlSubMenu.Size = new System.Drawing.Size(219, 223);
            this.pnlSubMenu.TabIndex = 1;
            this.pnlSubMenu.MouseLeave += new System.EventHandler(this.pnlSubMenu_MouseLeave);
            this.pnlSubMenu.MouseHover += new System.EventHandler(this.pnlSubMenu_MouseHover);
            // 
            // picImage
            // 
            this.picImage.Image = ((System.Drawing.Image)(resources.GetObject("picImage.Image")));
            this.picImage.Location = new System.Drawing.Point(96, 71);
            this.picImage.Name = "picImage";
            this.picImage.Size = new System.Drawing.Size(30, 24);
            this.picImage.TabIndex = 1;
            this.picImage.TabStop = false;
            this.picImage.Visible = false;
            // 
            // picTemp
            // 
            this.picTemp.Image = ((System.Drawing.Image)(resources.GetObject("picTemp.Image")));
            this.picTemp.Location = new System.Drawing.Point(55, 145);
            this.picTemp.Name = "picTemp";
            this.picTemp.Size = new System.Drawing.Size(100, 24);
            this.picTemp.TabIndex = 0;
            this.picTemp.TabStop = false;
            this.picTemp.Visible = false;
            // 
            // pnlMenuName
            // 
            this.pnlMenuName.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnlMenuName.BackgroundImage")));
            this.pnlMenuName.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuName.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(129)));
            this.pnlMenuName.FontRollOver = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.pnlMenuName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(109)))), ((int)(((byte)(168)))));
            this.pnlMenuName.ForeColorRollOver = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(109)))), ((int)(((byte)(168)))));
            this.pnlMenuName.Image = null;
            this.pnlMenuName.ImageRollOver = null;
            this.pnlMenuName.LeftMargin = 24;
            this.pnlMenuName.Location = new System.Drawing.Point(0, 0);
            this.pnlMenuName.Name = "pnlMenuName";
            this.pnlMenuName.Size = new System.Drawing.Size(219, 25);
            this.pnlMenuName.TabIndex = 2;
            this.pnlMenuName.Click += new System.EventHandler(this.pnlMenuName_Click);
            // 
            // MenuList
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlSubMenu);
            this.Controls.Add(this.pnlMenuName);
            this.Name = "MenuList";
            this.Size = new System.Drawing.Size(219, 248);
            this.pnlSubMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTemp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSubMenu;
        private TextPanel pnlMenuName;
        private System.Windows.Forms.PictureBox picTemp;
        private System.Windows.Forms.PictureBox picImage;

    }
}
