namespace EESMainContainer
{
    partial class MyMenuSetting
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
            this.myMenuSettingUC1 = new EESMainContainer.MyMenu.MyMenuSettingUC();
            this.pnlContentsArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContentsArea
            // 
            this.pnlContentsArea.Controls.Add(this.myMenuSettingUC1);
            this.pnlContentsArea.Size = new System.Drawing.Size(821, 534);
            // 
            // myMenuSettingUC1
            // 
            this.myMenuSettingUC1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.myMenuSettingUC1.BackColorHtml = "#DCDCDC";
            this.myMenuSettingUC1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.myMenuSettingUC1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.myMenuSettingUC1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.myMenuSettingUC1.ForeColorHtml = "#000000";
            this.myMenuSettingUC1.Location = new System.Drawing.Point(0, 0);
            this.myMenuSettingUC1.Name = "myMenuSettingUC1";
            this.myMenuSettingUC1.sessionData = null;
            this.myMenuSettingUC1.Size = new System.Drawing.Size(821, 534);
            this.myMenuSettingUC1.TabIndex = 0;
            this.myMenuSettingUC1.URL = "";
            // 
            // MyMenuSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(833, 567);
            this.ContentsAreaMinHeight = 534;
            this.ContentsAreaMinWidth = 821;
            this.Name = "MyMenuSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MyMenuSetting";
            this.Title = "My Menu Management";
            this.pnlContentsArea.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private EESMainContainer.MyMenu.MyMenuSettingUC myMenuSettingUC1;


    }
}