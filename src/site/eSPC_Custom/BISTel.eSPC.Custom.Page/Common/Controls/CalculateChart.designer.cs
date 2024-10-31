namespace BISTel.eSPC.Custom.Page.Common.Controls
{
    partial class CalculateChart
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CalculateChart));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.bapSearch = new BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel();
            this.bbtnSearch = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bDtEnd = new BISTel.PeakPerformance.Client.BISTelControl.BDateTime();
            this.bDtStart = new BISTel.PeakPerformance.Client.BISTelControl.BDateTime();
            this.bLabel9 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bLabel1 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblTitSearch = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.bapSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.bapSearch, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnlChart, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(871, 503);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // bapSearch
            // 
            this.bapSearch.BLabelAutoPadding = true;
            this.bapSearch.BssClass = "DataArrPanel";
            this.bapSearch.Controls.Add(this.bbtnSearch);
            this.bapSearch.Controls.Add(this.bDtEnd);
            this.bapSearch.Controls.Add(this.bDtStart);
            this.bapSearch.Controls.Add(this.bLabel9);
            this.bapSearch.Controls.Add(this.bLabel1);
            this.bapSearch.Controls.Add(this.blblTitSearch);
            this.bapSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.bapSearch.IsCondition = true;
            this.bapSearch.Key = "";
            this.bapSearch.Location = new System.Drawing.Point(3, 3);
            this.bapSearch.Name = "bapSearch";
            this.bapSearch.Padding_Bottom = 5;
            this.bapSearch.Padding_Left = 5;
            this.bapSearch.Padding_Right = 5;
            this.bapSearch.Padding_Top = 5;
            this.bapSearch.Size = new System.Drawing.Size(865, 32);
            this.bapSearch.Space = 5;
            this.bapSearch.TabIndex = 8;
            this.bapSearch.Title = "";
            // 
            // bbtnSearch
            // 
            this.bbtnSearch.AutoButtonSize = false;
            this.bbtnSearch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnSearch.BackgroundImage")));
            this.bbtnSearch.BssClass = "ConditionButton";
            this.bbtnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnSearch.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnSearch.IsMultiLanguage = true;
            this.bbtnSearch.Key = "";
            this.bbtnSearch.Location = new System.Drawing.Point(523, 4);
            this.bbtnSearch.Name = "bbtnSearch";
            this.bbtnSearch.Size = new System.Drawing.Size(86, 24);
            this.bbtnSearch.TabIndex = 23;
            this.bbtnSearch.Text = "Search";
            this.bbtnSearch.ToolTipText = "";
            this.bbtnSearch.UseVisualStyleBackColor = true;
            this.bbtnSearch.Click += new System.EventHandler(this.bbtnSearch_Click);
            // 
            // bDtEnd
            // 
            this.bDtEnd.BaseDayTime = "23:59:59";
            this.bDtEnd.Daily = null;
            this.bDtEnd.EndDateTime = new System.DateTime(2009, 8, 26, 0, 0, 0, 0);
            this.bDtEnd.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bDtEnd.Format = "Custom Custom";
            this.bDtEnd.FormatDateTime = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.DateTimeFomat.LONG;
            this.bDtEnd.FormatOfDate = null;
            this.bDtEnd.FormatOfTime = "HH:mm:ss";
            this.bDtEnd.FromTo = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.FromToType.TO_ONLY;
            this.bDtEnd.HeightOfNeed = 0;
            this.bDtEnd.Hourly = null;
            this.bDtEnd.IsForcedResizeOfParent = false;
            this.bDtEnd.IsVisibleDateControl = true;
            this.bDtEnd.IsVisibleperiodControl = false;
            this.bDtEnd.Location = new System.Drawing.Point(330, 3);
            this.bDtEnd.MaxDate = new System.DateTime(2112, 12, 31, 0, 0, 0, 0);
            this.bDtEnd.MinDate = new System.DateTime(1912, 1, 1, 0, 0, 0, 0);
            this.bDtEnd.Monthly = null;
            this.bDtEnd.Name = "bDtEnd";
            this.bDtEnd.Order = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.OrderOfControl.Period_Date;
            this.bDtEnd.Shiftly = null;
            this.bDtEnd.Size = new System.Drawing.Size(188, 26);
            this.bDtEnd.StartDateTime = new System.DateTime(2009, 8, 26, 0, 0, 0, 0);
            this.bDtEnd.TabIndex = 22;
            this.bDtEnd.Text = "bDateTime1";
            this.bDtEnd.UserDefineAddTime = null;
            this.bDtEnd.UserDefineIsSetStartTime = false;
            this.bDtEnd.UserDefinePeriodCustom = false;
            this.bDtEnd.UserDefinePeriodDay = 0;
            this.bDtEnd.UserDefineStartTime = null;
            this.bDtEnd.Value = new System.DateTime(2009, 8, 26, 0, 0, 0, 0);
            this.bDtEnd.ValuePeriod = null;
            this.bDtEnd.Weekly = null;
            this.bDtEnd.WeeklySimbol = "W";
            this.bDtEnd.WIDTH_DATE = 90;
            this.bDtEnd.WIDTH_TIME = 80;
            // 
            // bDtStart
            // 
            this.bDtStart.BaseDayTime = "00:00:00";
            this.bDtStart.Daily = null;
            this.bDtStart.EndDateTime = new System.DateTime(2009, 8, 26, 0, 0, 0, 0);
            this.bDtStart.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bDtStart.Format = "Custom Custom";
            this.bDtStart.FormatDateTime = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.DateTimeFomat.LONG;
            this.bDtStart.FormatOfDate = null;
            this.bDtStart.FormatOfTime = "HH:mm:ss";
            this.bDtStart.FromTo = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.FromToType.FROM_ONLY;
            this.bDtStart.HeightOfNeed = 0;
            this.bDtStart.Hourly = null;
            this.bDtStart.IsForcedResizeOfParent = false;
            this.bDtStart.IsVisibleDateControl = true;
            this.bDtStart.IsVisibleperiodControl = false;
            this.bDtStart.Location = new System.Drawing.Point(121, 3);
            this.bDtStart.MaxDate = new System.DateTime(2112, 12, 31, 0, 0, 0, 0);
            this.bDtStart.MinDate = new System.DateTime(1912, 1, 1, 0, 0, 0, 0);
            this.bDtStart.Monthly = null;
            this.bDtStart.Name = "bDtStart";
            this.bDtStart.Order = BISTel.PeakPerformance.Client.BISTelControl.BDateTime.OrderOfControl.Period_Date;
            this.bDtStart.Shiftly = null;
            this.bDtStart.Size = new System.Drawing.Size(180, 26);
            this.bDtStart.StartDateTime = new System.DateTime(2009, 8, 26, 0, 0, 0, 0);
            this.bDtStart.TabIndex = 22;
            this.bDtStart.Text = "bDateTime1";
            this.bDtStart.UserDefineAddTime = null;
            this.bDtStart.UserDefineIsSetStartTime = false;
            this.bDtStart.UserDefinePeriodCustom = false;
            this.bDtStart.UserDefinePeriodDay = 0;
            this.bDtStart.UserDefineStartTime = null;
            this.bDtStart.Value = new System.DateTime(2009, 8, 26, 0, 0, 0, 0);
            this.bDtStart.ValuePeriod = null;
            this.bDtStart.Weekly = null;
            this.bDtStart.WeeklySimbol = "W";
            this.bDtStart.WIDTH_DATE = 90;
            this.bDtStart.WIDTH_TIME = 80;
            // 
            // bLabel9
            // 
            this.bLabel9.BackColor = System.Drawing.Color.Transparent;
            this.bLabel9.BssClass = "";
            this.bLabel9.CustomTextAlign = "";
            this.bLabel9.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel9.ForeColor = System.Drawing.Color.Black;
            this.bLabel9.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.bLabel9.IsMultiLanguage = true;
            this.bLabel9.Key = "";
            this.bLabel9.Location = new System.Drawing.Point(5, 5);
            this.bLabel9.Name = "bLabel9";
            this.bLabel9.Size = new System.Drawing.Size(10, 22);
            this.bLabel9.TabIndex = 21;
            // 
            // bLabel1
            // 
            this.bLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bLabel1.BssClass = "";
            this.bLabel1.CustomTextAlign = "";
            this.bLabel1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel1.ForeColor = System.Drawing.Color.Black;
            this.bLabel1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bLabel1.IsMultiLanguage = true;
            this.bLabel1.Key = "";
            this.bLabel1.Location = new System.Drawing.Point(306, 5);
            this.bLabel1.Name = "bLabel1";
            this.bLabel1.Size = new System.Drawing.Size(19, 22);
            this.bLabel1.TabIndex = 20;
            this.bLabel1.Text = "~";
            this.bLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblTitSearch
            // 
            this.blblTitSearch.BackColor = System.Drawing.Color.Transparent;
            this.blblTitSearch.BssClass = "";
            this.blblTitSearch.CustomTextAlign = "";
            this.blblTitSearch.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblTitSearch.ForeColor = System.Drawing.Color.Black;
            this.blblTitSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.blblTitSearch.IsMultiLanguage = true;
            this.blblTitSearch.Key = "";
            this.blblTitSearch.Location = new System.Drawing.Point(20, 5);
            this.blblTitSearch.MinimumSize = new System.Drawing.Size(96, 0);
            this.blblTitSearch.Name = "blblTitSearch";
            this.blblTitSearch.Size = new System.Drawing.Size(96, 22);
            this.blblTitSearch.TabIndex = 20;
            this.blblTitSearch.Text = "Search Period :";
            this.blblTitSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlChart
            // 
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Location = new System.Drawing.Point(3, 41);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(865, 459);
            this.pnlChart.TabIndex = 9;
            // 
            // CalculateChart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CalculateChart";
            this.Size = new System.Drawing.Size(871, 503);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.bapSearch.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private PeakPerformance.Client.BISTelControl.BArrangePanel bapSearch;
        private PeakPerformance.Client.BISTelControl.BButton bbtnSearch;
        private PeakPerformance.Client.BISTelControl.BDateTime bDtEnd;
        private PeakPerformance.Client.BISTelControl.BDateTime bDtStart;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel9;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel1;
        private PeakPerformance.Client.BISTelControl.BLabel blblTitSearch;
        private System.Windows.Forms.Panel pnlChart;
    }
}
