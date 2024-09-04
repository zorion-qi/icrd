namespace BISTel.eSPC.Custom.Page.Common
{
    partial class DatePeriodPopup
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DatePeriodPopup));
            this.bapnlButton = new BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel();
            this.bbtnCancel = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnOK = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bLabel1 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bLabel2 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bdttTo = new BISTel.PeakPerformance.Client.BISTelControl.BDateTime();
            this.bdttFrom = new BISTel.PeakPerformance.Client.BISTelControl.BDateTime();
            this.bLabel3 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bLabel4 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btpnlDrift = new BISTel.PeakPerformance.Client.BISTelControl.BTitlePanel();
            this.pnlContentsArea.SuspendLayout();
            this.bapnlButton.SuspendLayout();
            this.panel1.SuspendLayout();
            this.btpnlDrift.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContentsArea
            // 
            this.pnlContentsArea.Controls.Add(this.btpnlDrift);
            this.pnlContentsArea.Controls.Add(this.bapnlButton);
            this.pnlContentsArea.Size = new System.Drawing.Size(332, 165);
            // 
            // bapnlButton
            // 
            this.bapnlButton.BLabelAutoPadding = true;
            this.bapnlButton.BssClass = "DataArrPanel";
            this.bapnlButton.Controls.Add(this.bbtnCancel);
            this.bapnlButton.Controls.Add(this.bbtnOK);
            this.bapnlButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bapnlButton.IsCondition = false;
            this.bapnlButton.Key = "";
            this.bapnlButton.Location = new System.Drawing.Point(3, 122);
            this.bapnlButton.Name = "bapnlButton";
            this.bapnlButton.Padding_Bottom = 5;
            this.bapnlButton.Padding_Left = 5;
            this.bapnlButton.Padding_Right = 5;
            this.bapnlButton.Padding_Top = 5;
            this.bapnlButton.Size = new System.Drawing.Size(326, 40);
            this.bapnlButton.Space = 5;
            this.bapnlButton.TabIndex = 4;
            this.bapnlButton.Title = "";
            // 
            // bbtnCancel
            // 
            this.bbtnCancel.AutoButtonSize = false;
            this.bbtnCancel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnCancel.BackgroundImage")));
            this.bbtnCancel.BssClass = "ConditionButton";
            this.bbtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bbtnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnCancel.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnCancel.IsMultiLanguage = true;
            this.bbtnCancel.Key = "FDC_POPUP_BUTTON_CANCEL";
            this.bbtnCancel.Location = new System.Drawing.Point(246, 8);
            this.bbtnCancel.Name = "bbtnCancel";
            this.bbtnCancel.Size = new System.Drawing.Size(72, 25);
            this.bbtnCancel.TabIndex = 20;
            this.bbtnCancel.Text = "Cancel";
            this.bbtnCancel.ToolTipText = "";
            this.bbtnCancel.UseVisualStyleBackColor = true;
            // 
            // bbtnOK
            // 
            this.bbtnOK.AutoButtonSize = false;
            this.bbtnOK.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnOK.BackgroundImage")));
            this.bbtnOK.BssClass = "ConditionButton";
            this.bbtnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bbtnOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnOK.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnOK.IsMultiLanguage = true;
            this.bbtnOK.Key = "FDC_POPUP_BUTTON_OK";
            this.bbtnOK.Location = new System.Drawing.Point(169, 8);
            this.bbtnOK.Name = "bbtnOK";
            this.bbtnOK.Size = new System.Drawing.Size(72, 25);
            this.bbtnOK.TabIndex = 19;
            this.bbtnOK.Text = "OK";
            this.bbtnOK.ToolTipText = "";
            this.bbtnOK.UseVisualStyleBackColor = true;
            // 
            // bLabel1
            // 
            this.bLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bLabel1.BssClass = "";
            this.bLabel1.CustomTextAlign = "";
            this.bLabel1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel1.ForeColor = System.Drawing.Color.Black;
            this.bLabel1.Image = global::BISTel.eSPC.Custom.Page.Properties.Resources.bullet_01;
            this.bLabel1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.bLabel1.IsMultiLanguage = true;
            this.bLabel1.Key = "";
            this.bLabel1.Location = new System.Drawing.Point(3, 9);
            this.bLabel1.Name = "bLabel1";
            this.bLabel1.Size = new System.Drawing.Size(10, 20);
            this.bLabel1.TabIndex = 21;
            // 
            // bLabel2
            // 
            this.bLabel2.BackColor = System.Drawing.Color.Transparent;
            this.bLabel2.BssClass = "";
            this.bLabel2.CustomTextAlign = "";
            this.bLabel2.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel2.ForeColor = System.Drawing.Color.Black;
            this.bLabel2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bLabel2.IsMultiLanguage = true;
            this.bLabel2.Key = "";
            this.bLabel2.Location = new System.Drawing.Point(18, 9);
            this.bLabel2.Name = "bLabel2";
            this.bLabel2.Size = new System.Drawing.Size(41, 20);
            this.bLabel2.TabIndex = 20;
            this.bLabel2.Text = "From";
            this.bLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.bdttTo);
            this.panel1.Controls.Add(this.bdttFrom);
            this.panel1.Controls.Add(this.bLabel3);
            this.panel1.Controls.Add(this.bLabel4);
            this.panel1.Controls.Add(this.bLabel2);
            this.panel1.Controls.Add(this.bLabel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 29);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(326, 90);
            this.panel1.TabIndex = 22;
            // 
            // bdttTo
            // 
            this.bdttTo.BaseDayTime = "00:00:00";
            this.bdttTo.Daily = null;
            this.bdttTo.EndDateTime = new System.DateTime(2010, 4, 19, 16, 23, 39, 0);
            this.bdttTo.Format = "Custom Custom";
            this.bdttTo.FormatDateTime = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.DateTimeFomat.LONG;
            this.bdttTo.FormatOfDate = null;
            this.bdttTo.FormatOfTime = "HH:mm:ss";
            this.bdttTo.FromTo = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.FromToType.FROM_ONLY;
            this.bdttTo.HeightOfNeed = 0;
            this.bdttTo.Hourly = null;
            this.bdttTo.IsForcedResizeOfParent = false;
            this.bdttTo.IsVisibleDateControl = true;
            this.bdttTo.IsVisibleperiodControl = false;
            this.bdttTo.Location = new System.Drawing.Point(65, 35);
            this.bdttTo.MaxDate = new System.DateTime(2110, 12, 31, 0, 0, 0, 0);
            this.bdttTo.MinDate = new System.DateTime(1910, 1, 1, 0, 0, 0, 0);
            this.bdttTo.Monthly = null;
            this.bdttTo.Name = "bdttTo";
            this.bdttTo.Order = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.OrderOfControl.Period_Date;
            this.bdttTo.Shiftly = null;
            this.bdttTo.Size = new System.Drawing.Size(199, 26);
            this.bdttTo.StartDateTime = new System.DateTime(2010, 4, 19, 16, 23, 39, 0);
            this.bdttTo.TabIndex = 26;
            this.bdttTo.Text = "bDateTime2";
            this.bdttTo.UserDefineAddTime = null;
            this.bdttTo.UserDefineIsSetStartTime = false;
            this.bdttTo.UserDefinePeriodCustom = false;
            this.bdttTo.UserDefinePeriodDay = 0;
            this.bdttTo.UserDefineStartTime = null;
            this.bdttTo.Value = new System.DateTime(2010, 4, 19, 16, 23, 39, 0);
            this.bdttTo.ValuePeriod = null;
            this.bdttTo.Weekly = null;
            this.bdttTo.WeeklySimbol = "W";
            this.bdttTo.WIDTH_DATE = 90;
            this.bdttTo.WIDTH_TIME = 80;
            // 
            // bdttFrom
            // 
            this.bdttFrom.BaseDayTime = "00:00:00";
            this.bdttFrom.Daily = null;
            this.bdttFrom.EndDateTime = new System.DateTime(2010, 4, 19, 16, 23, 39, 0);
            this.bdttFrom.Format = "Custom Custom";
            this.bdttFrom.FormatDateTime = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.DateTimeFomat.LONG;
            this.bdttFrom.FormatOfDate = null;
            this.bdttFrom.FormatOfTime = "HH:mm:ss";
            this.bdttFrom.FromTo = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.FromToType.FROM_ONLY;
            this.bdttFrom.HeightOfNeed = 0;
            this.bdttFrom.Hourly = null;
            this.bdttFrom.IsForcedResizeOfParent = false;
            this.bdttFrom.IsVisibleDateControl = true;
            this.bdttFrom.IsVisibleperiodControl = false;
            this.bdttFrom.Location = new System.Drawing.Point(65, 9);
            this.bdttFrom.MaxDate = new System.DateTime(2110, 12, 31, 0, 0, 0, 0);
            this.bdttFrom.MinDate = new System.DateTime(1910, 1, 1, 0, 0, 0, 0);
            this.bdttFrom.Monthly = null;
            this.bdttFrom.Name = "bdttFrom";
            this.bdttFrom.Order = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.OrderOfControl.Period_Date;
            this.bdttFrom.Shiftly = null;
            this.bdttFrom.Size = new System.Drawing.Size(199, 26);
            this.bdttFrom.StartDateTime = new System.DateTime(2010, 4, 19, 16, 23, 39, 0);
            this.bdttFrom.TabIndex = 25;
            this.bdttFrom.Text = "bDateTime1";
            this.bdttFrom.UserDefineAddTime = null;
            this.bdttFrom.UserDefineIsSetStartTime = false;
            this.bdttFrom.UserDefinePeriodCustom = false;
            this.bdttFrom.UserDefinePeriodDay = 0;
            this.bdttFrom.UserDefineStartTime = null;
            this.bdttFrom.Value = new System.DateTime(2010, 4, 19, 16, 23, 39, 0);
            this.bdttFrom.ValuePeriod = null;
            this.bdttFrom.Weekly = null;
            this.bdttFrom.WeeklySimbol = "W";
            this.bdttFrom.WIDTH_DATE = 90;
            this.bdttFrom.WIDTH_TIME = 80;
            // 
            // bLabel3
            // 
            this.bLabel3.BackColor = System.Drawing.Color.Transparent;
            this.bLabel3.BssClass = "";
            this.bLabel3.CustomTextAlign = "";
            this.bLabel3.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel3.ForeColor = System.Drawing.Color.Black;
            this.bLabel3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bLabel3.IsMultiLanguage = true;
            this.bLabel3.Key = "";
            this.bLabel3.Location = new System.Drawing.Point(18, 35);
            this.bLabel3.Name = "bLabel3";
            this.bLabel3.Size = new System.Drawing.Size(41, 20);
            this.bLabel3.TabIndex = 22;
            this.bLabel3.Text = "To";
            this.bLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bLabel4
            // 
            this.bLabel4.BackColor = System.Drawing.Color.Transparent;
            this.bLabel4.BssClass = "";
            this.bLabel4.CustomTextAlign = "";
            this.bLabel4.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel4.ForeColor = System.Drawing.Color.Black;
            this.bLabel4.Image = global::BISTel.eSPC.Custom.Page.Properties.Resources.bullet_01;
            this.bLabel4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.bLabel4.IsMultiLanguage = true;
            this.bLabel4.Key = "";
            this.bLabel4.Location = new System.Drawing.Point(3, 35);
            this.bLabel4.Name = "bLabel4";
            this.bLabel4.Size = new System.Drawing.Size(10, 20);
            this.bLabel4.TabIndex = 23;
            // 
            // btpnlDrift
            // 
            this.btpnlDrift.BssClass = "TitlePanel";
            this.btpnlDrift.Controls.Add(this.panel1);
            this.btpnlDrift.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btpnlDrift.ImageBottom = null;
            this.btpnlDrift.ImageBottomRight = null;
            this.btpnlDrift.ImageClose = null;
            this.btpnlDrift.ImageLeft = ((System.Drawing.Image)(resources.GetObject("btpnlDrift.ImageLeft")));
            this.btpnlDrift.ImageLeftBottom = null;
            this.btpnlDrift.ImageLeftFill = null;
            this.btpnlDrift.ImageMax = null;
            this.btpnlDrift.ImageMiddle = ((System.Drawing.Image)(resources.GetObject("btpnlDrift.ImageMiddle")));
            this.btpnlDrift.ImageMin = null;
            this.btpnlDrift.ImagePanelMax = null;
            this.btpnlDrift.ImagePanelMin = null;
            this.btpnlDrift.ImagePanelNormal = null;
            this.btpnlDrift.ImageRight = ((System.Drawing.Image)(resources.GetObject("btpnlDrift.ImageRight")));
            this.btpnlDrift.ImageRightFill = null;
            this.btpnlDrift.IsPopupMax = false;
            this.btpnlDrift.IsSelected = false;
            this.btpnlDrift.Key = "";
            this.btpnlDrift.Location = new System.Drawing.Point(3, 3);
            this.btpnlDrift.MaxControlName = "";
            this.btpnlDrift.MaxResizable = false;
            this.btpnlDrift.MaxVisibleStateForMaxNormal = false;
            this.btpnlDrift.Name = "btpnlDrift";
            this.btpnlDrift.Padding = new System.Windows.Forms.Padding(0, 29, 0, 0);
            this.btpnlDrift.PaddingTop = 4;
            this.btpnlDrift.PopMaxHeight = 0;
            this.btpnlDrift.PopMaxWidth = 0;
            this.btpnlDrift.RightPadding = 5;
            this.btpnlDrift.SelectedColor = System.Drawing.Color.Blue;
            this.btpnlDrift.ShowCloseButton = false;
            this.btpnlDrift.ShowMaxNormalButton = false;
            this.btpnlDrift.ShowMinButton = false;
            this.btpnlDrift.Size = new System.Drawing.Size(326, 119);
            this.btpnlDrift.TabIndex = 27;
            this.btpnlDrift.Title = "From ~ To";
            this.btpnlDrift.TitleColor = System.Drawing.Color.Black;
            this.btpnlDrift.TitleFont = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btpnlDrift.TopPadding = 5;
            // 
            // DatePeriodPopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(344, 198);
            this.Name = "DatePeriodPopup";
            this.Text = "ChangePeriodPopup";
            this.Title = "Select Period";
            this.pnlContentsArea.ResumeLayout(false);
            this.bapnlButton.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.btpnlDrift.ResumeLayout(false);
            this.btpnlDrift.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel bapnlButton;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnCancel;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnOK;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel1;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel2;
        private System.Windows.Forms.Panel panel1;
        private BISTel.PeakPerformance.Client.BISTelControl.BDateTime bdttFrom;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel3;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel4;
        private BISTel.PeakPerformance.Client.BISTelControl.BDateTime bdttTo;
        private BISTel.PeakPerformance.Client.BISTelControl.BTitlePanel btpnlDrift;
    }
}