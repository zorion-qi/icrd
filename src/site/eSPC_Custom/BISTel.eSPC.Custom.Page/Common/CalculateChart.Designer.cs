
namespace BISTel.eSPC.Custom.Page.Common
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
            this.bDtEnd = new BISTel.PeakPerformance.Client.BISTelControl.BDateTime();
            this.bDtStart = new BISTel.PeakPerformance.Client.BISTelControl.BDateTime();
            this.bLabel9 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bLabel1 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblTitSearch = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bbtnSearch = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bTitlePanel1 = new BISTel.PeakPerformance.Client.BISTelControl.BTitlePanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.plChart = new System.Windows.Forms.Panel();
            this.bArrangePanel1 = new BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel();
            this.bButtonList1 = new BISTel.PeakPerformance.Client.BISTelControl.BButtonList();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bCheckBox1 = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bCheckBox2 = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bCheckBox3 = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bCheckBox4 = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bCheckBox5 = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bCheckBox6 = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bCheckBox7 = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.calculateChartBase1 = new BISTel.eSPC.Custom.Page.Common.CalculateChartBase();
            this.tableLayoutPanel1.SuspendLayout();
            this.bapSearch.SuspendLayout();
            this.bTitlePanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.plChart.SuspendLayout();
            this.bArrangePanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.bapSearch, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.bTitlePanel1, 0, 1);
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
            // 
            // bTitlePanel1
            // 
            this.bTitlePanel1.BssClass = "TitlePanel";
            this.bTitlePanel1.Controls.Add(this.tableLayoutPanel2);
            this.bTitlePanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bTitlePanel1.ImageBottom = null;
            this.bTitlePanel1.ImageBottomRight = null;
            this.bTitlePanel1.ImageClose = null;
            this.bTitlePanel1.ImageLeft = ((System.Drawing.Image)(resources.GetObject("bTitlePanel1.ImageLeft")));
            this.bTitlePanel1.ImageLeftBottom = null;
            this.bTitlePanel1.ImageLeftFill = null;
            this.bTitlePanel1.ImageMax = null;
            this.bTitlePanel1.ImageMiddle = ((System.Drawing.Image)(resources.GetObject("bTitlePanel1.ImageMiddle")));
            this.bTitlePanel1.ImageMin = null;
            this.bTitlePanel1.ImagePanelMax = null;
            this.bTitlePanel1.ImagePanelMin = null;
            this.bTitlePanel1.ImagePanelNormal = null;
            this.bTitlePanel1.ImageRight = ((System.Drawing.Image)(resources.GetObject("bTitlePanel1.ImageRight")));
            this.bTitlePanel1.ImageRightFill = null;
            this.bTitlePanel1.IsPopupMax = false;
            this.bTitlePanel1.IsSelected = false;
            this.bTitlePanel1.Key = "";
            this.bTitlePanel1.Location = new System.Drawing.Point(3, 41);
            this.bTitlePanel1.MaxControlName = "";
            this.bTitlePanel1.MaxResizable = false;
            this.bTitlePanel1.MaxVisibleStateForMaxNormal = false;
            this.bTitlePanel1.Name = "bTitlePanel1";
            this.bTitlePanel1.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.bTitlePanel1.PaddingTop = 4;
            this.bTitlePanel1.PopMaxHeight = 0;
            this.bTitlePanel1.PopMaxWidth = 0;
            this.bTitlePanel1.RightPadding = 5;
            this.bTitlePanel1.SelectedColor = System.Drawing.Color.Blue;
            this.bTitlePanel1.ShowCloseButton = false;
            this.bTitlePanel1.ShowMaxNormalButton = false;
            this.bTitlePanel1.ShowMinButton = false;
            this.bTitlePanel1.Size = new System.Drawing.Size(865, 459);
            this.bTitlePanel1.TabIndex = 9;
            this.bTitlePanel1.Title = "SPC Control Chart";
            this.bTitlePanel1.TitleColor = System.Drawing.Color.Black;
            this.bTitlePanel1.TitleFont = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.bTitlePanel1.TopPadding = 5;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.plChart, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 32);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(865, 427);
            this.tableLayoutPanel2.TabIndex = 6;
            // 
            // plChart
            // 
            this.plChart.Controls.Add(this.calculateChartBase1);
            this.plChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plChart.Location = new System.Drawing.Point(3, 35);
            this.plChart.Name = "plChart";
            this.plChart.Size = new System.Drawing.Size(859, 389);
            this.plChart.TabIndex = 0;
            // 
            // bArrangePanel1
            // 
            this.bArrangePanel1.BLabelAutoPadding = true;
            this.bArrangePanel1.BssClass = "";
            this.bArrangePanel1.Controls.Add(this.bButtonList1);
            this.bArrangePanel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.bArrangePanel1.IsCondition = true;
            this.bArrangePanel1.Key = "";
            this.bArrangePanel1.Location = new System.Drawing.Point(550, 0);
            this.bArrangePanel1.Name = "bArrangePanel1";
            this.bArrangePanel1.Padding_Bottom = 5;
            this.bArrangePanel1.Padding_Left = 5;
            this.bArrangePanel1.Padding_Right = 5;
            this.bArrangePanel1.Padding_Top = 5;
            this.bArrangePanel1.Size = new System.Drawing.Size(309, 26);
            this.bArrangePanel1.Space = 5;
            this.bArrangePanel1.TabIndex = 1;
            this.bArrangePanel1.Title = "";
            // 
            // bButtonList1
            // 
            this.bButtonList1.BssClass = "";
            this.bButtonList1.ButtonHorizontalSpacing = 1;
            this.bButtonList1.ButtonMouseOverStyle = System.Windows.Forms.ButtonState.Normal;
            this.bButtonList1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bButtonList1.HorizontalMarginSpacing = 5;
            this.bButtonList1.IsCondition = false;
            this.bButtonList1.Location = new System.Drawing.Point(0, 0);
            this.bButtonList1.MarginSpace = 5;
            this.bButtonList1.Name = "bButtonList1";
            this.bButtonList1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.bButtonList1.Size = new System.Drawing.Size(309, 26);
            this.bButtonList1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.bCheckBox7);
            this.panel1.Controls.Add(this.bCheckBox6);
            this.panel1.Controls.Add(this.bCheckBox5);
            this.panel1.Controls.Add(this.bCheckBox4);
            this.panel1.Controls.Add(this.bCheckBox3);
            this.panel1.Controls.Add(this.bArrangePanel1);
            this.panel1.Controls.Add(this.bCheckBox2);
            this.panel1.Controls.Add(this.bCheckBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(859, 26);
            this.panel1.TabIndex = 1;
            // 
            // bCheckBox1
            // 
            this.bCheckBox1.BssClass = "";
            this.bCheckBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckBox1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckBox1.IsMultiLanguage = true;
            this.bCheckBox1.Key = "";
            this.bCheckBox1.Location = new System.Drawing.Point(0, 0);
            this.bCheckBox1.Name = "bCheckBox1";
            this.bCheckBox1.Size = new System.Drawing.Size(54, 26);
            this.bCheckBox1.TabIndex = 2;
            this.bCheckBox1.Text = "Value";
            this.bCheckBox1.UseVisualStyleBackColor = true;
            // 
            // bCheckBox2
            // 
            this.bCheckBox2.BssClass = "";
            this.bCheckBox2.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckBox2.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckBox2.IsMultiLanguage = true;
            this.bCheckBox2.Key = "";
            this.bCheckBox2.Location = new System.Drawing.Point(54, 0);
            this.bCheckBox2.Name = "bCheckBox2";
            this.bCheckBox2.Size = new System.Drawing.Size(86, 26);
            this.bCheckBox2.TabIndex = 3;
            this.bCheckBox2.Text = "Control Limit";
            this.bCheckBox2.UseVisualStyleBackColor = true;
            // 
            // bCheckBox3
            // 
            this.bCheckBox3.BssClass = "";
            this.bCheckBox3.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckBox3.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckBox3.IsMultiLanguage = true;
            this.bCheckBox3.Key = "";
            this.bCheckBox3.Location = new System.Drawing.Point(140, 0);
            this.bCheckBox3.Name = "bCheckBox3";
            this.bCheckBox3.Size = new System.Drawing.Size(69, 26);
            this.bCheckBox3.TabIndex = 4;
            this.bCheckBox3.Text = "Min/Max";
            this.bCheckBox3.UseVisualStyleBackColor = true;
            // 
            // bCheckBox4
            // 
            this.bCheckBox4.BssClass = "";
            this.bCheckBox4.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckBox4.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckBox4.IsMultiLanguage = true;
            this.bCheckBox4.Key = "";
            this.bCheckBox4.Location = new System.Drawing.Point(209, 0);
            this.bCheckBox4.Name = "bCheckBox4";
            this.bCheckBox4.Size = new System.Drawing.Size(56, 26);
            this.bCheckBox4.TabIndex = 5;
            this.bCheckBox4.Text = "Point";
            this.bCheckBox4.UseVisualStyleBackColor = true;
            // 
            // bCheckBox5
            // 
            this.bCheckBox5.BssClass = "";
            this.bCheckBox5.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckBox5.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckBox5.IsMultiLanguage = true;
            this.bCheckBox5.Key = "";
            this.bCheckBox5.Location = new System.Drawing.Point(265, 0);
            this.bCheckBox5.Name = "bCheckBox5";
            this.bCheckBox5.Size = new System.Drawing.Size(50, 26);
            this.bCheckBox5.TabIndex = 6;
            this.bCheckBox5.Text = "Spec";
            this.bCheckBox5.UseVisualStyleBackColor = true;
            // 
            // bCheckBox6
            // 
            this.bCheckBox6.BssClass = "";
            this.bCheckBox6.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckBox6.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckBox6.IsMultiLanguage = true;
            this.bCheckBox6.Key = "";
            this.bCheckBox6.Location = new System.Drawing.Point(315, 0);
            this.bCheckBox6.Name = "bCheckBox6";
            this.bCheckBox6.Size = new System.Drawing.Size(108, 26);
            this.bCheckBox6.TabIndex = 7;
            this.bCheckBox6.Text = "Control Limit(Cal)";
            this.bCheckBox6.UseVisualStyleBackColor = true;
            // 
            // bCheckBox7
            // 
            this.bCheckBox7.BssClass = "";
            this.bCheckBox7.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckBox7.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckBox7.IsMultiLanguage = true;
            this.bCheckBox7.Key = "";
            this.bCheckBox7.Location = new System.Drawing.Point(423, 0);
            this.bCheckBox7.Name = "bCheckBox7";
            this.bCheckBox7.Size = new System.Drawing.Size(73, 26);
            this.bCheckBox7.TabIndex = 8;
            this.bCheckBox7.Text = "Spec(Cal)";
            this.bCheckBox7.UseVisualStyleBackColor = true;
            // 
            // calculateChartBase1
            // 
            this.calculateChartBase1.ApplicationName = "";
            this.calculateChartBase1.AxisDateTimeFormat = "yy-MM-dd";
            this.calculateChartBase1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.calculateChartBase1.BackColorHtml = "#DCDCDC";
            this.calculateChartBase1.BssClass = null;
            this.calculateChartBase1.ChartVariable = null;
            this.calculateChartBase1.DataManager = null;
            this.calculateChartBase1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.calculateChartBase1.DonotCloseProgress = false;
            this.calculateChartBase1.dtDataSource = null;
            this.calculateChartBase1.EndDateTime = new System.DateTime(2024, 10, 16, 16, 2, 22, 332);
            this.calculateChartBase1.FilterVisible = true;
            this.calculateChartBase1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.calculateChartBase1.ForeColorHtml = "#000000";
            this.calculateChartBase1.FunctionName = "";
            this.calculateChartBase1.GroupVisible = true;
            this.calculateChartBase1.IsVisibleLegendScrollBar = false;
            this.calculateChartBase1.IsVisibleShadow = false;
            this.calculateChartBase1.IsWaferColumn = false;
            this.calculateChartBase1.Itemkey = "";
            this.calculateChartBase1.iValueIndex = -1;
            this.calculateChartBase1.LegendPosition = Steema.TeeChart.LegendAlignments.Right;
            this.calculateChartBase1.ListOCAPRawId = ((System.Collections.Generic.List<string>)(resources.GetObject("calculateChartBase1.ListOCAPRawId")));
            this.calculateChartBase1.lklCondition = null;
            this.calculateChartBase1.llstChartSearchData = ((BISTel.PeakPerformance.Client.CommonLibrary.LinkedList)(resources.GetObject("calculateChartBase1.llstChartSearchData")));
            this.calculateChartBase1.LlstChartSeriesColor = null;
            this.calculateChartBase1.llstChartSeriesVisibleType = null;
            this.calculateChartBase1.llstSearchCondition = ((BISTel.PeakPerformance.Client.CommonLibrary.LinkedList)(resources.GetObject("calculateChartBase1.llstSearchCondition")));
            this.calculateChartBase1.Location = new System.Drawing.Point(0, 0);
            this.calculateChartBase1.lstRawColumn = ((System.Collections.Generic.List<string>)(resources.GetObject("calculateChartBase1.lstRawColumn")));
            this.calculateChartBase1.Name = "calculateChartBase1";
            this.calculateChartBase1.NAME = "bTitlePanel1";
            this.calculateChartBase1.Pagekey = "";
            this.calculateChartBase1.ParamTypeCD = "";
            this.calculateChartBase1.ParentControl = null;
            this.calculateChartBase1.PMStartEndTimeList = ((System.Collections.Generic.List<System.Collections.Generic.List<System.DateTime>>)(resources.GetObject("calculateChartBase1.PMStartEndTimeList")));
            this.calculateChartBase1.sessionData = null;
            this.calculateChartBase1.Size = new System.Drawing.Size(859, 389);
            this.calculateChartBase1.StartDateTime = new System.DateTime(2024, 10, 16, 16, 2, 22, 332);
            this.calculateChartBase1.TabIndex = 0;
            this.calculateChartBase1.Title = "Title";
            this.calculateChartBase1.ToolTipItemkey = "";
            this.calculateChartBase1.URL = "";
            this.calculateChartBase1.xLabel = "INDEX";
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
            this.bTitlePanel1.ResumeLayout(false);
            this.bTitlePanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.plChart.ResumeLayout(false);
            this.bArrangePanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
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
        private PeakPerformance.Client.BISTelControl.BTitlePanel bTitlePanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel plChart;
        private PeakPerformance.Client.BISTelControl.BArrangePanel bArrangePanel1;
        private PeakPerformance.Client.BISTelControl.BButtonList bButtonList1;
        private System.Windows.Forms.Panel panel1;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckBox7;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckBox6;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckBox5;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckBox4;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckBox3;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckBox2;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckBox1;
        private CalculateChartBase calculateChartBase1;
    }
}
