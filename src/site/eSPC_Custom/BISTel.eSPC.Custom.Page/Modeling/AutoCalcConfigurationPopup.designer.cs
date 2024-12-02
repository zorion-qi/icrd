namespace BISTel.eSPC.Custom.Page.Modeling
{
    partial class AutoCalcConfigurationPopup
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
            FarPoint.Win.Spread.InputMap bsprAutoCalc_InputMapWhenFocusedNormal;
            FarPoint.Win.Spread.InputMap bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutoCalcConfigurationPopup));
            this.pnlSPCBase = new System.Windows.Forms.Panel();
            this.gbSpecLimitAutoCalcSetting = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel10 = new System.Windows.Forms.Panel();
            this.btxtCalcCount = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.bchkSpecAutoCalcShift = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bchkSpecThresholdOffYN = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.btxtSpecThreshold = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.btxtSpecLimit = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.bLabel8 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bLabel10 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.bCheckSpecSkipComp = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bLabel13 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bComboSpecSided = new BISTel.PeakPerformance.Client.BISTelControl.BComboBox();
            this.bLabel11 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.bCheckSpecCalYn = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.panel7 = new System.Windows.Forms.Panel();
            this.bComboSpecOption = new BISTel.PeakPerformance.Client.BISTelControl.BComboBox();
            this.panel8 = new System.Windows.Forms.Panel();
            this.bLabel5 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.panel9 = new System.Windows.Forms.Panel();
            this.bLabel15 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.gbAutoCalcSetting = new System.Windows.Forms.GroupBox();
            this.bsprAutoCalc = new BISTel.PeakPerformance.Client.BISTelControl.BSpread();
            this.bsprAutoCalc_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.gbAutoCalcSelection = new System.Windows.Forms.GroupBox();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.bLine2 = new BISTel.PeakPerformance.Client.BISTelControl.BLine();
            this.pnlAutoCalcOptions = new System.Windows.Forms.Panel();
            this.tblAutoCalcOptionCount = new System.Windows.Forms.TableLayoutPanel();
            this.btxtStatAutoCalcCount = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.btxtStatSampleCount = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.btxtStatInitCount = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.btxtStatSamplePeriod = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.blblStatInitCount = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblStatAutoCalcCount = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblStatSampleCount = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblStatSamplePeriod = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bchkOOSFilter = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.blblRawSamplePeriod = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btxtRawSamplePeriod = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.btxtRawSampleCount = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.bLabel12 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblRawSampleCount = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblRawInitCount = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btxtRawInitCount = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.blblRawAutoCalcCount = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btxtRawAutoCalcCount = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.bLabel1 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.tbPanelOptionForType = new System.Windows.Forms.TableLayoutPanel();
            this.blblCalcCntDesc2 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bchkAutoCalcIQR = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bLabel3 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblAutoCalcPeriod = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bLabel4 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btxtAutoCalcPeriod = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.btxtAutoCalcCount = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.bLabel2 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblCalcCntDesc1 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblAutoCalcCnt = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bLabel7 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btxtMaxPeriod = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.blblMaxPeriod = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblDefaultPeriod = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblMinSamples = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btxtDefaultPeriod = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.bLabel6 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblMinSampleCnt = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btxtMinSamples = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.blblAutoInitialCalcCount = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btxtAutoInitialCalcCount = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.tbPanelLimitOption = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bchkAutoCalcShift = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bchkThresholdOffYN = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bLabel9 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bComboOption = new BISTel.PeakPerformance.Client.BISTelControl.BComboBox();
            this.btxtControlThreshold = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.btxtControlLimit = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.blblControlThreshold = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblControlLimit = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.bCheckSkipComp = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bCheckGlobal = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bLine1 = new BISTel.PeakPerformance.Client.BISTelControl.BLine();
            this.panel2 = new System.Windows.Forms.Panel();
            this.bCheckAutoApply = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bCheckAutoCal = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bLabel14 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bComboType = new BISTel.PeakPerformance.Client.BISTelControl.BComboBox();
            this.blblAutoCalcType = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.bapnlBottom = new BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel();
            this.bbtnOK = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnCancel = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            bsprAutoCalc_InputMapWhenFocusedNormal = new FarPoint.Win.Spread.InputMap();
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal = new FarPoint.Win.Spread.InputMap();
            this.pnlContentsArea.SuspendLayout();
            this.pnlSPCBase.SuspendLayout();
            this.gbSpecLimitAutoCalcSetting.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel10.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel9.SuspendLayout();
            this.gbAutoCalcSetting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsprAutoCalc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsprAutoCalc_Sheet1)).BeginInit();
            this.gbAutoCalcSelection.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlAutoCalcOptions.SuspendLayout();
            this.tblAutoCalcOptionCount.SuspendLayout();
            this.tbPanelOptionForType.SuspendLayout();
            this.tbPanelLimitOption.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.bapnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContentsArea
            // 
            this.pnlContentsArea.Controls.Add(this.tableLayoutPanel1);
            this.pnlContentsArea.Size = new System.Drawing.Size(806, 606);
            // 
            // pnlSPCBase
            // 
            this.pnlSPCBase.Controls.Add(this.gbSpecLimitAutoCalcSetting);
            this.pnlSPCBase.Controls.Add(this.gbAutoCalcSetting);
            this.pnlSPCBase.Controls.Add(this.gbAutoCalcSelection);
            this.pnlSPCBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSPCBase.Location = new System.Drawing.Point(2, 3);
            this.pnlSPCBase.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlSPCBase.Name = "pnlSPCBase";
            this.pnlSPCBase.Size = new System.Drawing.Size(796, 564);
            this.pnlSPCBase.TabIndex = 4;
            // 
            // gbSpecLimitAutoCalcSetting
            // 
            this.gbSpecLimitAutoCalcSetting.Controls.Add(this.tableLayoutPanel2);
            this.gbSpecLimitAutoCalcSetting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbSpecLimitAutoCalcSetting.Location = new System.Drawing.Point(0, 460);
            this.gbSpecLimitAutoCalcSetting.Name = "gbSpecLimitAutoCalcSetting";
            this.gbSpecLimitAutoCalcSetting.Size = new System.Drawing.Size(796, 104);
            this.gbSpecLimitAutoCalcSetting.TabIndex = 4;
            this.gbSpecLimitAutoCalcSetting.TabStop = false;
            this.gbSpecLimitAutoCalcSetting.Text = "Set Spec Limit Auto Calculation Option";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 188F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 71F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 131F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            this.tableLayoutPanel2.Controls.Add(this.panel10, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel4, 3, 2);
            this.tableLayoutPanel2.Controls.Add(this.btxtSpecThreshold, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.btxtSpecLimit, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.bLabel8, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.bLabel10, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.panel5, 3, 1);
            this.tableLayoutPanel2.Controls.Add(this.panel6, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel7, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.panel8, 2, 2);
            this.tableLayoutPanel2.Controls.Add(this.panel9, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 17);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(790, 75);
            this.tableLayoutPanel2.TabIndex = 4;
            // 
            // panel10
            // 
            this.panel10.Controls.Add(this.btxtCalcCount);
            this.panel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel10.Location = new System.Drawing.Point(259, 0);
            this.panel10.Margin = new System.Windows.Forms.Padding(0);
            this.panel10.Name = "panel10";
            this.panel10.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.panel10.Size = new System.Drawing.Size(131, 24);
            this.panel10.TabIndex = 34;
            // 
            // btxtCalcCount
            // 
            this.btxtCalcCount.BssClass = "";
            this.btxtCalcCount.Dock = System.Windows.Forms.DockStyle.Left;
            this.btxtCalcCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtCalcCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtCalcCount.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtCalcCount.IsMultiLanguage = true;
            this.btxtCalcCount.Key = "";
            this.btxtCalcCount.Location = new System.Drawing.Point(0, 3);
            this.btxtCalcCount.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btxtCalcCount.Name = "btxtCalcCount";
            this.btxtCalcCount.ReadOnly = true;
            this.btxtCalcCount.Size = new System.Drawing.Size(77, 21);
            this.btxtCalcCount.TabIndex = 18;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.bchkSpecAutoCalcShift);
            this.panel4.Controls.Add(this.bchkSpecThresholdOffYN);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(392, 50);
            this.panel4.Margin = new System.Windows.Forms.Padding(2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(396, 23);
            this.panel4.TabIndex = 28;
            // 
            // bchkSpecAutoCalcShift
            // 
            this.bchkSpecAutoCalcShift.BssClass = "";
            this.bchkSpecAutoCalcShift.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bchkSpecAutoCalcShift.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bchkSpecAutoCalcShift.IsMultiLanguage = true;
            this.bchkSpecAutoCalcShift.Key = "";
            this.bchkSpecAutoCalcShift.Location = new System.Drawing.Point(166, 0);
            this.bchkSpecAutoCalcShift.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bchkSpecAutoCalcShift.Name = "bchkSpecAutoCalcShift";
            this.bchkSpecAutoCalcShift.Size = new System.Drawing.Size(230, 23);
            this.bchkSpecAutoCalcShift.TabIndex = 16;
            this.bchkSpecAutoCalcShift.Text = "Auto calculation with shift compensation";
            this.bchkSpecAutoCalcShift.UseVisualStyleBackColor = true;
            // 
            // bchkSpecThresholdOffYN
            // 
            this.bchkSpecThresholdOffYN.BssClass = "";
            this.bchkSpecThresholdOffYN.Dock = System.Windows.Forms.DockStyle.Left;
            this.bchkSpecThresholdOffYN.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bchkSpecThresholdOffYN.IsMultiLanguage = true;
            this.bchkSpecThresholdOffYN.Key = "";
            this.bchkSpecThresholdOffYN.Location = new System.Drawing.Point(0, 0);
            this.bchkSpecThresholdOffYN.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bchkSpecThresholdOffYN.Name = "bchkSpecThresholdOffYN";
            this.bchkSpecThresholdOffYN.Size = new System.Drawing.Size(166, 23);
            this.bchkSpecThresholdOffYN.TabIndex = 20;
            this.bchkSpecThresholdOffYN.Text = "Threshold Function Off";
            this.bchkSpecThresholdOffYN.UseVisualStyleBackColor = true;
            // 
            // btxtSpecThreshold
            // 
            this.btxtSpecThreshold.BssClass = "";
            this.btxtSpecThreshold.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtSpecThreshold.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtSpecThreshold.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtSpecThreshold.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtSpecThreshold.IsMultiLanguage = true;
            this.btxtSpecThreshold.Key = "";
            this.btxtSpecThreshold.Location = new System.Drawing.Point(192, 51);
            this.btxtSpecThreshold.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btxtSpecThreshold.Name = "btxtSpecThreshold";
            this.btxtSpecThreshold.Size = new System.Drawing.Size(63, 21);
            this.btxtSpecThreshold.TabIndex = 18;
            // 
            // btxtSpecLimit
            // 
            this.btxtSpecLimit.BssClass = "";
            this.btxtSpecLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtSpecLimit.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtSpecLimit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtSpecLimit.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtSpecLimit.IsMultiLanguage = true;
            this.btxtSpecLimit.Key = "";
            this.btxtSpecLimit.Location = new System.Drawing.Point(192, 27);
            this.btxtSpecLimit.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btxtSpecLimit.Name = "btxtSpecLimit";
            this.btxtSpecLimit.Size = new System.Drawing.Size(63, 21);
            this.btxtSpecLimit.TabIndex = 17;
            this.btxtSpecLimit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.btxtControlLimit_KeyPress);
            // 
            // bLabel8
            // 
            this.bLabel8.BssClass = "";
            this.bLabel8.CustomTextAlign = "";
            this.bLabel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bLabel8.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel8.IsMultiLanguage = true;
            this.bLabel8.Key = "";
            this.bLabel8.Location = new System.Drawing.Point(4, 48);
            this.bLabel8.Margin = new System.Windows.Forms.Padding(4, 0, 2, 0);
            this.bLabel8.Name = "bLabel8";
            this.bLabel8.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.bLabel8.Size = new System.Drawing.Size(182, 27);
            this.bLabel8.TabIndex = 6;
            this.bLabel8.Text = "Spec Limit Threshold";
            this.bLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bLabel10
            // 
            this.bLabel10.BssClass = "";
            this.bLabel10.CustomTextAlign = "";
            this.bLabel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bLabel10.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel10.IsMultiLanguage = true;
            this.bLabel10.Key = "";
            this.bLabel10.Location = new System.Drawing.Point(4, 24);
            this.bLabel10.Margin = new System.Windows.Forms.Padding(4, 0, 2, 0);
            this.bLabel10.Name = "bLabel10";
            this.bLabel10.Padding = new System.Windows.Forms.Padding(2, 0, 1, 0);
            this.bLabel10.Size = new System.Drawing.Size(182, 24);
            this.bLabel10.TabIndex = 5;
            this.bLabel10.Text = "Spec Limit to use";
            this.bLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.bCheckSpecSkipComp);
            this.panel5.Controls.Add(this.bLabel13);
            this.panel5.Controls.Add(this.bComboSpecSided);
            this.panel5.Controls.Add(this.bLabel11);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Location = new System.Drawing.Point(392, 24);
            this.panel5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.panel5.Name = "panel5";
            this.panel5.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.panel5.Size = new System.Drawing.Size(396, 24);
            this.panel5.TabIndex = 29;
            // 
            // bCheckSpecSkipComp
            // 
            this.bCheckSpecSkipComp.BssClass = "";
            this.bCheckSpecSkipComp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bCheckSpecSkipComp.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckSpecSkipComp.IsMultiLanguage = true;
            this.bCheckSpecSkipComp.Key = "";
            this.bCheckSpecSkipComp.Location = new System.Drawing.Point(166, 3);
            this.bCheckSpecSkipComp.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bCheckSpecSkipComp.Name = "bCheckSpecSkipComp";
            this.bCheckSpecSkipComp.Size = new System.Drawing.Size(230, 21);
            this.bCheckSpecSkipComp.TabIndex = 29;
            this.bCheckSpecSkipComp.Text = "Skip comparison with previous Spec limit";
            this.bCheckSpecSkipComp.UseVisualStyleBackColor = true;
            // 
            // bLabel13
            // 
            this.bLabel13.BssClass = "";
            this.bLabel13.CustomTextAlign = "";
            this.bLabel13.Dock = System.Windows.Forms.DockStyle.Left;
            this.bLabel13.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel13.IsMultiLanguage = true;
            this.bLabel13.Key = "";
            this.bLabel13.Location = new System.Drawing.Point(116, 3);
            this.bLabel13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel13.Name = "bLabel13";
            this.bLabel13.Size = new System.Drawing.Size(50, 21);
            this.bLabel13.TabIndex = 32;
            this.bLabel13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bComboSpecSided
            // 
            this.bComboSpecSided.AutoDropDownWidth = true;
            this.bComboSpecSided.BssClass = "";
            this.bComboSpecSided.Dock = System.Windows.Forms.DockStyle.Left;
            this.bComboSpecSided.FormattingEnabled = true;
            this.bComboSpecSided.IsMultiLanguage = true;
            this.bComboSpecSided.Key = "";
            this.bComboSpecSided.Location = new System.Drawing.Point(40, 3);
            this.bComboSpecSided.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bComboSpecSided.Name = "bComboSpecSided";
            this.bComboSpecSided.Size = new System.Drawing.Size(76, 21);
            this.bComboSpecSided.TabIndex = 30;
            // 
            // bLabel11
            // 
            this.bLabel11.BssClass = "";
            this.bLabel11.CustomTextAlign = "";
            this.bLabel11.Dock = System.Windows.Forms.DockStyle.Left;
            this.bLabel11.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel11.IsMultiLanguage = true;
            this.bLabel11.Key = "";
            this.bLabel11.Location = new System.Drawing.Point(0, 3);
            this.bLabel11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel11.Name = "bLabel11";
            this.bLabel11.Size = new System.Drawing.Size(40, 21);
            this.bLabel11.TabIndex = 31;
            this.bLabel11.Text = "SIDED";
            this.bLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.bCheckSpecCalYn);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.Location = new System.Drawing.Point(0, 0);
            this.panel6.Margin = new System.Windows.Forms.Padding(0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(188, 24);
            this.panel6.TabIndex = 30;
            // 
            // bCheckSpecCalYn
            // 
            this.bCheckSpecCalYn.BssClass = "";
            this.bCheckSpecCalYn.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckSpecCalYn.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckSpecCalYn.IsMultiLanguage = true;
            this.bCheckSpecCalYn.Key = "";
            this.bCheckSpecCalYn.Location = new System.Drawing.Point(0, 0);
            this.bCheckSpecCalYn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bCheckSpecCalYn.Name = "bCheckSpecCalYn";
            this.bCheckSpecCalYn.Size = new System.Drawing.Size(120, 24);
            this.bCheckSpecCalYn.TabIndex = 23;
            this.bCheckSpecCalYn.Text = "Spec Calculation YN";
            this.bCheckSpecCalYn.UseVisualStyleBackColor = true;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.bComboSpecOption);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel7.Location = new System.Drawing.Point(259, 24);
            this.panel7.Margin = new System.Windows.Forms.Padding(0);
            this.panel7.Name = "panel7";
            this.panel7.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.panel7.Size = new System.Drawing.Size(131, 24);
            this.panel7.TabIndex = 31;
            // 
            // bComboSpecOption
            // 
            this.bComboSpecOption.AutoDropDownWidth = true;
            this.bComboSpecOption.BssClass = "";
            this.bComboSpecOption.Dock = System.Windows.Forms.DockStyle.Left;
            this.bComboSpecOption.FormattingEnabled = true;
            this.bComboSpecOption.IsMultiLanguage = true;
            this.bComboSpecOption.Key = "";
            this.bComboSpecOption.Location = new System.Drawing.Point(0, 3);
            this.bComboSpecOption.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bComboSpecOption.Name = "bComboSpecOption";
            this.bComboSpecOption.Size = new System.Drawing.Size(76, 21);
            this.bComboSpecOption.TabIndex = 25;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.bLabel5);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel8.Location = new System.Drawing.Point(259, 48);
            this.panel8.Margin = new System.Windows.Forms.Padding(0);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(131, 27);
            this.panel8.TabIndex = 32;
            // 
            // bLabel5
            // 
            this.bLabel5.BssClass = "";
            this.bLabel5.CustomTextAlign = "";
            this.bLabel5.Dock = System.Windows.Forms.DockStyle.Left;
            this.bLabel5.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel5.IsMultiLanguage = true;
            this.bLabel5.Key = "";
            this.bLabel5.Location = new System.Drawing.Point(0, 0);
            this.bLabel5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel5.Name = "bLabel5";
            this.bLabel5.Size = new System.Drawing.Size(80, 27);
            this.bLabel5.TabIndex = 26;
            this.bLabel5.Text = "% of spec limit";
            this.bLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel9
            // 
            this.panel9.Controls.Add(this.bLabel15);
            this.panel9.Location = new System.Drawing.Point(188, 0);
            this.panel9.Margin = new System.Windows.Forms.Padding(0);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(71, 24);
            this.panel9.TabIndex = 33;
            // 
            // bLabel15
            // 
            this.bLabel15.BssClass = "";
            this.bLabel15.CustomTextAlign = "";
            this.bLabel15.Dock = System.Windows.Forms.DockStyle.Left;
            this.bLabel15.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel15.IsMultiLanguage = true;
            this.bLabel15.Key = "";
            this.bLabel15.Location = new System.Drawing.Point(0, 0);
            this.bLabel15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel15.Name = "bLabel15";
            this.bLabel15.Size = new System.Drawing.Size(69, 24);
            this.bLabel15.TabIndex = 27;
            this.bLabel15.Text = "Calc Count";
            this.bLabel15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gbAutoCalcSetting
            // 
            this.gbAutoCalcSetting.Controls.Add(this.bsprAutoCalc);
            this.gbAutoCalcSetting.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbAutoCalcSetting.Location = new System.Drawing.Point(0, 254);
            this.gbAutoCalcSetting.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.gbAutoCalcSetting.Name = "gbAutoCalcSetting";
            this.gbAutoCalcSetting.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.gbAutoCalcSetting.Size = new System.Drawing.Size(796, 206);
            this.gbAutoCalcSetting.TabIndex = 3;
            this.gbAutoCalcSetting.TabStop = false;
            this.gbAutoCalcSetting.Text = "Set Auto Calculation Item";
            // 
            // bsprAutoCalc
            // 
            this.bsprAutoCalc.AccessibleDescription = "";
            this.bsprAutoCalc.AddFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bsprAutoCalc.AddFontColor = System.Drawing.Color.Blue;
            this.bsprAutoCalc.AddtionalCodeList = ((System.Collections.SortedList)(resources.GetObject("bsprAutoCalc.AddtionalCodeList")));
            this.bsprAutoCalc.AllowNewRow = true;
            this.bsprAutoCalc.AutoClipboard = false;
            this.bsprAutoCalc.AutoGenerateColumns = false;
            this.bsprAutoCalc.BssClass = "";
            this.bsprAutoCalc.ClickPos = new System.Drawing.Point(0, 0);
            this.bsprAutoCalc.ColFronzen = 0;
            this.bsprAutoCalc.columnInformation = null;
            this.bsprAutoCalc.ColumnSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.Never;
            this.bsprAutoCalc.ComboEnable = true;
            this.bsprAutoCalc.DataAutoHeadings = false;
            this.bsprAutoCalc.DataSet = null;
            this.bsprAutoCalc.DataSource_V2 = null;
            this.bsprAutoCalc.DateToDateTimeFormat = false;
            this.bsprAutoCalc.DefaultDeleteValue = true;
            this.bsprAutoCalc.DeleteFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Strikeout, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bsprAutoCalc.DeleteFontColor = System.Drawing.Color.Gray;
            this.bsprAutoCalc.DisplayColumnHeader = true;
            this.bsprAutoCalc.DisplayRowHeader = true;
            this.bsprAutoCalc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bsprAutoCalc.EditModeReplace = true;
            this.bsprAutoCalc.FilterVisible = false;
            this.bsprAutoCalc.HeadHeight = -1F;
            this.bsprAutoCalc.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.bsprAutoCalc.IsCellCopy = false;
            this.bsprAutoCalc.IsEditComboListItem = false;
            this.bsprAutoCalc.IsMultiLanguage = true;
            this.bsprAutoCalc.IsReport = false;
            this.bsprAutoCalc.Key = "";
            this.bsprAutoCalc.Location = new System.Drawing.Point(2, 17);
            this.bsprAutoCalc.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bsprAutoCalc.ModifyFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bsprAutoCalc.ModifyFontColor = System.Drawing.Color.Red;
            this.bsprAutoCalc.Name = "bsprAutoCalc";
            this.bsprAutoCalc.RowFronzen = 0;
            this.bsprAutoCalc.RowInsertType = BISTel.PeakPerformance.Client.BISTelControl.InsertType.Current;
            this.bsprAutoCalc.RowSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.Never;
            this.bsprAutoCalc.ScrollBarTrackPolicy = FarPoint.Win.Spread.ScrollBarTrackPolicy.Both;
            this.bsprAutoCalc.SearchFilterKey = true;
            this.bsprAutoCalc.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.bsprAutoCalc_Sheet1});
            this.bsprAutoCalc.Size = new System.Drawing.Size(792, 186);
            this.bsprAutoCalc.Skin = FarPoint.Win.Spread.DefaultSpreadSkins.Default;
            this.bsprAutoCalc.StyleID = null;
            this.bsprAutoCalc.TabIndex = 0;
            this.bsprAutoCalc.TabStripPolicy = FarPoint.Win.Spread.TabStripPolicy.Never;
            this.bsprAutoCalc.UseCheckAll = false;
            this.bsprAutoCalc.UseCommandIcon = false;
            this.bsprAutoCalc.UseFilter = false;
            this.bsprAutoCalc.UseGeneralContextMenu = true;
            this.bsprAutoCalc.UseHeadColor = false;
            this.bsprAutoCalc.UseMultiCheck = true;
            this.bsprAutoCalc.UseOriginalEvent = false;
            this.bsprAutoCalc.UseSpreadEdit = true;
            this.bsprAutoCalc.UseStatusColor = false;
            this.bsprAutoCalc.UseWidthMemory = true;
            this.bsprAutoCalc.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.bsprAutoCalc.WhenDeleteUseModify = false;
            this.bsprAutoCalc.EditModeOn += new System.EventHandler(this.bsprAutoCalc_EditModeOn);
            this.bsprAutoCalc.EditModeOff += new System.EventHandler(this.bsprAutoCalc_EditModeOff);
            bsprAutoCalc_InputMapWhenFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bsprAutoCalc_InputMapWhenFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent = new FarPoint.Win.Spread.InputMap();
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Back, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ClearCell);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke('='), FarPoint.Win.Spread.SpreadActions.StartEditingFormula);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.C, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCopy);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.V, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardPasteAll);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.X, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCut);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Insert, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCopy);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Delete, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCut);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Insert, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardPasteAll);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectRow);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Z, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.Undo);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Y, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.Redo);
            bsprAutoCalc_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Delete, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ClearSelectedCellsData);
            this.bsprAutoCalc.SetInputMap(FarPoint.Win.Spread.InputMapMode.WhenFocused, FarPoint.Win.Spread.OperationMode.Normal, bsprAutoCalc_InputMapWhenFocusedNormal);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent = new FarPoint.Win.Spread.InputMap();
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousRow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnVisual);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnVisual);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousRow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextRow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousColumnVisual);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextColumnVisual);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousRow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnVisual);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnVisual);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousRow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextRow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousColumnVisual);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextColumnVisual);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousPageOfRows);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextPageOfRows);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousPageOfColumns);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextPageOfColumns);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousPageOfRows);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextPageOfRows);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousPageOfColumns);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextPageOfColumns);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToFirstColumn);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToLastColumn);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToFirstCell);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToLastCell);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToFirstColumn);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToLastColumn);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToFirstCell);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToLastCell);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectColumn);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectSheet);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Escape, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.CancelEditing);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StopEditing);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.CSEStopEditing);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Tab, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnWrap);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Tab, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnWrap);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Oemplus, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.AutoSum);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F3, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.DateTimeNow);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ComboShowList);
            bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ComboShowList);
            this.bsprAutoCalc.SetInputMap(FarPoint.Win.Spread.InputMapMode.WhenAncestorOfFocused, FarPoint.Win.Spread.OperationMode.Normal, bsprAutoCalc_InputMapWhenAncestorOfFocusedNormal);
            // 
            // bsprAutoCalc_Sheet1
            // 
            this.bsprAutoCalc_Sheet1.Reset();
            this.bsprAutoCalc_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.bsprAutoCalc_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.bsprAutoCalc_Sheet1.ActiveSkin = FarPoint.Win.Spread.DefaultSkins.Default;
            this.bsprAutoCalc_Sheet1.AutoGenerateColumns = false;
            this.bsprAutoCalc_Sheet1.ColumnFooter.Columns.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.ColumnFooter.DefaultStyle.Locked = false;
            this.bsprAutoCalc_Sheet1.ColumnFooter.DefaultStyle.Parent = "ColumnHeaderDefaultEnhanced";
            this.bsprAutoCalc_Sheet1.ColumnFooter.DefaultStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.ColumnFooter.Rows.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.ColumnFooterSheetCornerStyle.Locked = false;
            this.bsprAutoCalc_Sheet1.ColumnFooterSheetCornerStyle.Parent = "CornerFooterDefaultEnhanced";
            this.bsprAutoCalc_Sheet1.ColumnFooterSheetCornerStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.ColumnHeader.Columns.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.ColumnHeader.DefaultStyle.Locked = false;
            this.bsprAutoCalc_Sheet1.ColumnHeader.DefaultStyle.Parent = "ColumnHeaderDefaultEnhanced";
            this.bsprAutoCalc_Sheet1.ColumnHeader.DefaultStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.ColumnHeader.Rows.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.DataAutoHeadings = false;
            this.bsprAutoCalc_Sheet1.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.DefaultStyle.Locked = false;
            this.bsprAutoCalc_Sheet1.DefaultStyle.Parent = "DataAreaDefault";
            this.bsprAutoCalc_Sheet1.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.bsprAutoCalc_Sheet1.FilterBar.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.FilterBar.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.FilterBar.DefaultStyle.Locked = false;
            this.bsprAutoCalc_Sheet1.FilterBar.DefaultStyle.Parent = "FilterBarDefaultEnhanced";
            this.bsprAutoCalc_Sheet1.FilterBar.DefaultStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.FilterBarHeaderStyle.Locked = false;
            this.bsprAutoCalc_Sheet1.FilterBarHeaderStyle.Parent = "RowHeaderDefaultEnhanced";
            this.bsprAutoCalc_Sheet1.FilterBarHeaderStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.RowHeader.Columns.Default.Resizable = false;
            this.bsprAutoCalc_Sheet1.RowHeader.Columns.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.RowHeader.DefaultStyle.Locked = false;
            this.bsprAutoCalc_Sheet1.RowHeader.DefaultStyle.Parent = "RowHeaderDefaultEnhanced";
            this.bsprAutoCalc_Sheet1.RowHeader.DefaultStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.RowHeader.Rows.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.SelectionPolicy = FarPoint.Win.Spread.Model.SelectionPolicy.MultiRange;
            this.bsprAutoCalc_Sheet1.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprAutoCalc_Sheet1.SheetCornerStyle.Locked = false;
            this.bsprAutoCalc_Sheet1.SheetCornerStyle.Parent = "CornerDefaultEnhanced";
            this.bsprAutoCalc_Sheet1.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.bsprAutoCalc_Sheet1.SheetCornerStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bsprAutoCalc_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // gbAutoCalcSelection
            // 
            this.gbAutoCalcSelection.Controls.Add(this.pnlMain);
            this.gbAutoCalcSelection.Controls.Add(this.bLine1);
            this.gbAutoCalcSelection.Controls.Add(this.panel2);
            this.gbAutoCalcSelection.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbAutoCalcSelection.Location = new System.Drawing.Point(0, 0);
            this.gbAutoCalcSelection.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.gbAutoCalcSelection.Name = "gbAutoCalcSelection";
            this.gbAutoCalcSelection.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.gbAutoCalcSelection.Size = new System.Drawing.Size(796, 254);
            this.gbAutoCalcSelection.TabIndex = 2;
            this.gbAutoCalcSelection.TabStop = false;
            this.gbAutoCalcSelection.Text = "Auto Calculation Option";
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.bLine2);
            this.pnlMain.Controls.Add(this.pnlAutoCalcOptions);
            this.pnlMain.Controls.Add(this.tbPanelLimitOption);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(2, 43);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(792, 208);
            this.pnlMain.TabIndex = 5;
            // 
            // bLine2
            // 
            this.bLine2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bLine2.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.bLine2.Location = new System.Drawing.Point(0, 157);
            this.bLine2.Margin = new System.Windows.Forms.Padding(2);
            this.bLine2.Name = "bLine2";
            this.bLine2.Size = new System.Drawing.Size(792, 2);
            this.bLine2.TabIndex = 2;
            this.bLine2.Text = "bLine2";
            // 
            // pnlAutoCalcOptions
            // 
            this.pnlAutoCalcOptions.Controls.Add(this.tblAutoCalcOptionCount);
            this.pnlAutoCalcOptions.Controls.Add(this.tbPanelOptionForType);
            this.pnlAutoCalcOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAutoCalcOptions.Location = new System.Drawing.Point(0, 0);
            this.pnlAutoCalcOptions.Margin = new System.Windows.Forms.Padding(2);
            this.pnlAutoCalcOptions.Name = "pnlAutoCalcOptions";
            this.pnlAutoCalcOptions.Size = new System.Drawing.Size(792, 159);
            this.pnlAutoCalcOptions.TabIndex = 4;
            // 
            // tblAutoCalcOptionCount
            // 
            this.tblAutoCalcOptionCount.ColumnCount = 5;
            this.tblAutoCalcOptionCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 202F));
            this.tblAutoCalcOptionCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tblAutoCalcOptionCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tblAutoCalcOptionCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tblAutoCalcOptionCount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblAutoCalcOptionCount.Controls.Add(this.btxtStatAutoCalcCount, 3, 2);
            this.tblAutoCalcOptionCount.Controls.Add(this.btxtStatSampleCount, 3, 1);
            this.tblAutoCalcOptionCount.Controls.Add(this.btxtStatInitCount, 3, 3);
            this.tblAutoCalcOptionCount.Controls.Add(this.btxtStatSamplePeriod, 3, 0);
            this.tblAutoCalcOptionCount.Controls.Add(this.blblStatInitCount, 2, 3);
            this.tblAutoCalcOptionCount.Controls.Add(this.blblStatAutoCalcCount, 2, 2);
            this.tblAutoCalcOptionCount.Controls.Add(this.blblStatSampleCount, 2, 1);
            this.tblAutoCalcOptionCount.Controls.Add(this.blblStatSamplePeriod, 2, 0);
            this.tblAutoCalcOptionCount.Controls.Add(this.bchkOOSFilter, 0, 4);
            this.tblAutoCalcOptionCount.Controls.Add(this.blblRawSamplePeriod, 0, 0);
            this.tblAutoCalcOptionCount.Controls.Add(this.btxtRawSamplePeriod, 1, 0);
            this.tblAutoCalcOptionCount.Controls.Add(this.btxtRawSampleCount, 1, 1);
            this.tblAutoCalcOptionCount.Controls.Add(this.bLabel12, 4, 2);
            this.tblAutoCalcOptionCount.Controls.Add(this.blblRawSampleCount, 0, 1);
            this.tblAutoCalcOptionCount.Controls.Add(this.blblRawInitCount, 0, 3);
            this.tblAutoCalcOptionCount.Controls.Add(this.btxtRawInitCount, 1, 3);
            this.tblAutoCalcOptionCount.Controls.Add(this.blblRawAutoCalcCount, 0, 2);
            this.tblAutoCalcOptionCount.Controls.Add(this.btxtRawAutoCalcCount, 1, 2);
            this.tblAutoCalcOptionCount.Controls.Add(this.bLabel1, 4, 1);
            this.tblAutoCalcOptionCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblAutoCalcOptionCount.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tblAutoCalcOptionCount.Location = new System.Drawing.Point(0, 0);
            this.tblAutoCalcOptionCount.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tblAutoCalcOptionCount.Name = "tblAutoCalcOptionCount";
            this.tblAutoCalcOptionCount.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tblAutoCalcOptionCount.RowCount = 5;
            this.tblAutoCalcOptionCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblAutoCalcOptionCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblAutoCalcOptionCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblAutoCalcOptionCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblAutoCalcOptionCount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblAutoCalcOptionCount.Size = new System.Drawing.Size(792, 159);
            this.tblAutoCalcOptionCount.TabIndex = 2;
            this.tblAutoCalcOptionCount.Visible = false;
            // 
            // btxtStatAutoCalcCount
            // 
            this.btxtStatAutoCalcCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btxtStatAutoCalcCount.BssClass = "";
            this.btxtStatAutoCalcCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtStatAutoCalcCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtStatAutoCalcCount.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtStatAutoCalcCount.IsMultiLanguage = true;
            this.btxtStatAutoCalcCount.Key = "";
            this.btxtStatAutoCalcCount.Location = new System.Drawing.Point(452, 67);
            this.btxtStatAutoCalcCount.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtStatAutoCalcCount.Name = "btxtStatAutoCalcCount";
            this.btxtStatAutoCalcCount.Size = new System.Drawing.Size(68, 21);
            this.btxtStatAutoCalcCount.TabIndex = 35;
            this.btxtStatAutoCalcCount.Validated += new System.EventHandler(this.btxtSpec_Validated);
            // 
            // btxtStatSampleCount
            // 
            this.btxtStatSampleCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btxtStatSampleCount.BssClass = "";
            this.btxtStatSampleCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtStatSampleCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtStatSampleCount.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtStatSampleCount.IsMultiLanguage = true;
            this.btxtStatSampleCount.Key = "";
            this.btxtStatSampleCount.Location = new System.Drawing.Point(452, 37);
            this.btxtStatSampleCount.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtStatSampleCount.Name = "btxtStatSampleCount";
            this.btxtStatSampleCount.Size = new System.Drawing.Size(68, 21);
            this.btxtStatSampleCount.TabIndex = 34;
            this.btxtStatSampleCount.Validated += new System.EventHandler(this.btxtSpec_Validated);
            // 
            // btxtStatInitCount
            // 
            this.btxtStatInitCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btxtStatInitCount.BssClass = "";
            this.btxtStatInitCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtStatInitCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtStatInitCount.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtStatInitCount.IsMultiLanguage = true;
            this.btxtStatInitCount.Key = "";
            this.btxtStatInitCount.Location = new System.Drawing.Point(452, 97);
            this.btxtStatInitCount.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtStatInitCount.Name = "btxtStatInitCount";
            this.btxtStatInitCount.ReadOnly = true;
            this.btxtStatInitCount.Size = new System.Drawing.Size(68, 21);
            this.btxtStatInitCount.TabIndex = 33;
            // 
            // btxtStatSamplePeriod
            // 
            this.btxtStatSamplePeriod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btxtStatSamplePeriod.BssClass = "";
            this.btxtStatSamplePeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtStatSamplePeriod.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtStatSamplePeriod.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtStatSamplePeriod.IsMultiLanguage = true;
            this.btxtStatSamplePeriod.Key = "";
            this.btxtStatSamplePeriod.Location = new System.Drawing.Point(452, 7);
            this.btxtStatSamplePeriod.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtStatSamplePeriod.Name = "btxtStatSamplePeriod";
            this.btxtStatSamplePeriod.Size = new System.Drawing.Size(68, 21);
            this.btxtStatSamplePeriod.TabIndex = 32;
            this.btxtStatSamplePeriod.Validated += new System.EventHandler(this.btxtSpec_Validated);
            // 
            // blblStatInitCount
            // 
            this.blblStatInitCount.BssClass = "";
            this.blblStatInitCount.CustomTextAlign = "";
            this.blblStatInitCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblStatInitCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblStatInitCount.IsMultiLanguage = true;
            this.blblStatInitCount.Key = "";
            this.blblStatInitCount.Location = new System.Drawing.Point(272, 93);
            this.blblStatInitCount.Margin = new System.Windows.Forms.Padding(0);
            this.blblStatInitCount.Name = "blblStatInitCount";
            this.blblStatInitCount.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblStatInitCount.Size = new System.Drawing.Size(180, 30);
            this.blblStatInitCount.TabIndex = 31;
            this.blblStatInitCount.Text = "Statistics Initial Calculation Count";
            this.blblStatInitCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblStatAutoCalcCount
            // 
            this.blblStatAutoCalcCount.BssClass = "";
            this.blblStatAutoCalcCount.CustomTextAlign = "";
            this.blblStatAutoCalcCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblStatAutoCalcCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblStatAutoCalcCount.IsMultiLanguage = true;
            this.blblStatAutoCalcCount.Key = "";
            this.blblStatAutoCalcCount.Location = new System.Drawing.Point(272, 63);
            this.blblStatAutoCalcCount.Margin = new System.Windows.Forms.Padding(0);
            this.blblStatAutoCalcCount.Name = "blblStatAutoCalcCount";
            this.blblStatAutoCalcCount.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblStatAutoCalcCount.Size = new System.Drawing.Size(180, 30);
            this.blblStatAutoCalcCount.TabIndex = 30;
            this.blblStatAutoCalcCount.Text = "Statistics Auto Calculation Count";
            this.blblStatAutoCalcCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblStatSampleCount
            // 
            this.blblStatSampleCount.BssClass = "";
            this.blblStatSampleCount.CustomTextAlign = "";
            this.blblStatSampleCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblStatSampleCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblStatSampleCount.IsMultiLanguage = true;
            this.blblStatSampleCount.Key = "";
            this.blblStatSampleCount.Location = new System.Drawing.Point(272, 33);
            this.blblStatSampleCount.Margin = new System.Windows.Forms.Padding(0);
            this.blblStatSampleCount.Name = "blblStatSampleCount";
            this.blblStatSampleCount.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblStatSampleCount.Size = new System.Drawing.Size(180, 30);
            this.blblStatSampleCount.TabIndex = 29;
            this.blblStatSampleCount.Text = "Statistics Sample Count";
            this.blblStatSampleCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblStatSamplePeriod
            // 
            this.blblStatSamplePeriod.BssClass = "";
            this.blblStatSamplePeriod.CustomTextAlign = "";
            this.blblStatSamplePeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblStatSamplePeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblStatSamplePeriod.IsMultiLanguage = true;
            this.blblStatSamplePeriod.Key = "";
            this.blblStatSamplePeriod.Location = new System.Drawing.Point(272, 3);
            this.blblStatSamplePeriod.Margin = new System.Windows.Forms.Padding(0);
            this.blblStatSamplePeriod.Name = "blblStatSamplePeriod";
            this.blblStatSamplePeriod.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblStatSamplePeriod.Size = new System.Drawing.Size(180, 30);
            this.blblStatSamplePeriod.TabIndex = 28;
            this.blblStatSamplePeriod.Text = "Statistics Sample Period";
            this.blblStatSamplePeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bchkOOSFilter
            // 
            this.bchkOOSFilter.BssClass = "";
            this.bchkOOSFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bchkOOSFilter.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bchkOOSFilter.IsMultiLanguage = true;
            this.bchkOOSFilter.Key = "";
            this.bchkOOSFilter.Location = new System.Drawing.Point(4, 126);
            this.bchkOOSFilter.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bchkOOSFilter.Name = "bchkOOSFilter";
            this.bchkOOSFilter.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.bchkOOSFilter.Size = new System.Drawing.Size(198, 27);
            this.bchkOOSFilter.TabIndex = 27;
            this.bchkOOSFilter.Text = "Auto calculation without OOS Filter";
            this.bchkOOSFilter.UseVisualStyleBackColor = true;
            // 
            // blblRawSamplePeriod
            // 
            this.blblRawSamplePeriod.BssClass = "";
            this.blblRawSamplePeriod.CustomTextAlign = "";
            this.blblRawSamplePeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblRawSamplePeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblRawSamplePeriod.IsMultiLanguage = true;
            this.blblRawSamplePeriod.Key = "";
            this.blblRawSamplePeriod.Location = new System.Drawing.Point(2, 3);
            this.blblRawSamplePeriod.Margin = new System.Windows.Forms.Padding(0);
            this.blblRawSamplePeriod.Name = "blblRawSamplePeriod";
            this.blblRawSamplePeriod.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblRawSamplePeriod.Size = new System.Drawing.Size(202, 30);
            this.blblRawSamplePeriod.TabIndex = 0;
            this.blblRawSamplePeriod.Text = "Raw Sample Period";
            this.blblRawSamplePeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btxtRawSamplePeriod
            // 
            this.btxtRawSamplePeriod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btxtRawSamplePeriod.BssClass = "";
            this.btxtRawSamplePeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtRawSamplePeriod.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtRawSamplePeriod.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtRawSamplePeriod.IsMultiLanguage = true;
            this.btxtRawSamplePeriod.Key = "";
            this.btxtRawSamplePeriod.Location = new System.Drawing.Point(204, 7);
            this.btxtRawSamplePeriod.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtRawSamplePeriod.Name = "btxtRawSamplePeriod";
            this.btxtRawSamplePeriod.Size = new System.Drawing.Size(68, 21);
            this.btxtRawSamplePeriod.TabIndex = 12;
            this.btxtRawSamplePeriod.Validated += new System.EventHandler(this.btxtSpec_Validated);
            // 
            // btxtRawSampleCount
            // 
            this.btxtRawSampleCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btxtRawSampleCount.BssClass = "";
            this.btxtRawSampleCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtRawSampleCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtRawSampleCount.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtRawSampleCount.IsMultiLanguage = true;
            this.btxtRawSampleCount.Key = "";
            this.btxtRawSampleCount.Location = new System.Drawing.Point(204, 37);
            this.btxtRawSampleCount.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtRawSampleCount.Name = "btxtRawSampleCount";
            this.btxtRawSampleCount.Size = new System.Drawing.Size(68, 21);
            this.btxtRawSampleCount.TabIndex = 13;
            this.btxtRawSampleCount.Validated += new System.EventHandler(this.btxtSpec_Validated);
            // 
            // bLabel12
            // 
            this.bLabel12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.bLabel12.BssClass = "";
            this.bLabel12.CustomTextAlign = "";
            this.bLabel12.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel12.IsMultiLanguage = true;
            this.bLabel12.Key = "";
            this.bLabel12.Location = new System.Drawing.Point(520, 66);
            this.bLabel12.Margin = new System.Windows.Forms.Padding(0);
            this.bLabel12.Name = "bLabel12";
            this.bLabel12.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.bLabel12.Size = new System.Drawing.Size(270, 24);
            this.bLabel12.TabIndex = 7;
            this.bLabel12.Text = "If the Count has no value, Auto Calculation will be repeated.";
            this.bLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblRawSampleCount
            // 
            this.blblRawSampleCount.BssClass = "";
            this.blblRawSampleCount.CustomTextAlign = "";
            this.blblRawSampleCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblRawSampleCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblRawSampleCount.IsMultiLanguage = true;
            this.blblRawSampleCount.Key = "";
            this.blblRawSampleCount.Location = new System.Drawing.Point(2, 33);
            this.blblRawSampleCount.Margin = new System.Windows.Forms.Padding(0);
            this.blblRawSampleCount.Name = "blblRawSampleCount";
            this.blblRawSampleCount.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblRawSampleCount.Size = new System.Drawing.Size(202, 30);
            this.blblRawSampleCount.TabIndex = 21;
            this.blblRawSampleCount.Text = "Raw Sample Count";
            this.blblRawSampleCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblRawInitCount
            // 
            this.blblRawInitCount.BssClass = "";
            this.blblRawInitCount.CustomTextAlign = "";
            this.blblRawInitCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblRawInitCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblRawInitCount.IsMultiLanguage = true;
            this.blblRawInitCount.Key = "";
            this.blblRawInitCount.Location = new System.Drawing.Point(2, 93);
            this.blblRawInitCount.Margin = new System.Windows.Forms.Padding(0);
            this.blblRawInitCount.Name = "blblRawInitCount";
            this.blblRawInitCount.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblRawInitCount.Size = new System.Drawing.Size(202, 30);
            this.blblRawInitCount.TabIndex = 1;
            this.blblRawInitCount.Text = "Raw Initial Calculation Count";
            this.blblRawInitCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btxtRawInitCount
            // 
            this.btxtRawInitCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btxtRawInitCount.BssClass = "";
            this.btxtRawInitCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtRawInitCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtRawInitCount.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtRawInitCount.IsMultiLanguage = true;
            this.btxtRawInitCount.Key = "";
            this.btxtRawInitCount.Location = new System.Drawing.Point(204, 97);
            this.btxtRawInitCount.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtRawInitCount.Name = "btxtRawInitCount";
            this.btxtRawInitCount.ReadOnly = true;
            this.btxtRawInitCount.Size = new System.Drawing.Size(68, 21);
            this.btxtRawInitCount.TabIndex = 13;
            // 
            // blblRawAutoCalcCount
            // 
            this.blblRawAutoCalcCount.BssClass = "";
            this.blblRawAutoCalcCount.CustomTextAlign = "";
            this.blblRawAutoCalcCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblRawAutoCalcCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblRawAutoCalcCount.IsMultiLanguage = true;
            this.blblRawAutoCalcCount.Key = "";
            this.blblRawAutoCalcCount.Location = new System.Drawing.Point(2, 63);
            this.blblRawAutoCalcCount.Margin = new System.Windows.Forms.Padding(0);
            this.blblRawAutoCalcCount.Name = "blblRawAutoCalcCount";
            this.blblRawAutoCalcCount.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblRawAutoCalcCount.Size = new System.Drawing.Size(202, 30);
            this.blblRawAutoCalcCount.TabIndex = 0;
            this.blblRawAutoCalcCount.Text = "Raw Auto Calculation Count";
            this.blblRawAutoCalcCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btxtRawAutoCalcCount
            // 
            this.btxtRawAutoCalcCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btxtRawAutoCalcCount.BssClass = "";
            this.btxtRawAutoCalcCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtRawAutoCalcCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtRawAutoCalcCount.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtRawAutoCalcCount.IsMultiLanguage = true;
            this.btxtRawAutoCalcCount.Key = "";
            this.btxtRawAutoCalcCount.Location = new System.Drawing.Point(204, 67);
            this.btxtRawAutoCalcCount.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtRawAutoCalcCount.Name = "btxtRawAutoCalcCount";
            this.btxtRawAutoCalcCount.Size = new System.Drawing.Size(68, 21);
            this.btxtRawAutoCalcCount.TabIndex = 22;
            this.btxtRawAutoCalcCount.Validated += new System.EventHandler(this.btxtSpec_Validated);
            // 
            // bLabel1
            // 
            this.bLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.bLabel1.BssClass = "";
            this.bLabel1.CustomTextAlign = "";
            this.bLabel1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel1.IsMultiLanguage = true;
            this.bLabel1.Key = "";
            this.bLabel1.Location = new System.Drawing.Point(522, 38);
            this.bLabel1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel1.Name = "bLabel1";
            this.bLabel1.Size = new System.Drawing.Size(266, 20);
            this.bLabel1.TabIndex = 36;
            this.bLabel1.Text = "The number of sample data can not exceed 30.";
            this.bLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbPanelOptionForType
            // 
            this.tbPanelOptionForType.ColumnCount = 4;
            this.tbPanelOptionForType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 188F));
            this.tbPanelOptionForType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tbPanelOptionForType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            this.tbPanelOptionForType.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tbPanelOptionForType.Controls.Add(this.blblCalcCntDesc2, 3, 4);
            this.tbPanelOptionForType.Controls.Add(this.bchkAutoCalcIQR, 3, 0);
            this.tbPanelOptionForType.Controls.Add(this.bLabel3, 2, 2);
            this.tbPanelOptionForType.Controls.Add(this.blblAutoCalcPeriod, 0, 0);
            this.tbPanelOptionForType.Controls.Add(this.bLabel4, 2, 0);
            this.tbPanelOptionForType.Controls.Add(this.btxtAutoCalcPeriod, 1, 0);
            this.tbPanelOptionForType.Controls.Add(this.btxtAutoCalcCount, 1, 1);
            this.tbPanelOptionForType.Controls.Add(this.bLabel2, 2, 1);
            this.tbPanelOptionForType.Controls.Add(this.blblCalcCntDesc1, 3, 1);
            this.tbPanelOptionForType.Controls.Add(this.blblAutoCalcCnt, 0, 1);
            this.tbPanelOptionForType.Controls.Add(this.bLabel7, 2, 5);
            this.tbPanelOptionForType.Controls.Add(this.btxtMaxPeriod, 1, 5);
            this.tbPanelOptionForType.Controls.Add(this.blblMaxPeriod, 0, 5);
            this.tbPanelOptionForType.Controls.Add(this.blblDefaultPeriod, 0, 4);
            this.tbPanelOptionForType.Controls.Add(this.blblMinSamples, 0, 3);
            this.tbPanelOptionForType.Controls.Add(this.btxtDefaultPeriod, 1, 4);
            this.tbPanelOptionForType.Controls.Add(this.bLabel6, 2, 4);
            this.tbPanelOptionForType.Controls.Add(this.blblMinSampleCnt, 2, 3);
            this.tbPanelOptionForType.Controls.Add(this.btxtMinSamples, 1, 3);
            this.tbPanelOptionForType.Controls.Add(this.blblAutoInitialCalcCount, 0, 2);
            this.tbPanelOptionForType.Controls.Add(this.btxtAutoInitialCalcCount, 1, 2);
            this.tbPanelOptionForType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbPanelOptionForType.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tbPanelOptionForType.Location = new System.Drawing.Point(0, 0);
            this.tbPanelOptionForType.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tbPanelOptionForType.Name = "tbPanelOptionForType";
            this.tbPanelOptionForType.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tbPanelOptionForType.RowCount = 6;
            this.tbPanelOptionForType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tbPanelOptionForType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tbPanelOptionForType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbPanelOptionForType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tbPanelOptionForType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tbPanelOptionForType.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbPanelOptionForType.Size = new System.Drawing.Size(792, 159);
            this.tbPanelOptionForType.TabIndex = 1;
            // 
            // blblCalcCntDesc2
            // 
            this.blblCalcCntDesc2.BssClass = "";
            this.blblCalcCntDesc2.CustomTextAlign = "";
            this.blblCalcCntDesc2.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblCalcCntDesc2.IsMultiLanguage = true;
            this.blblCalcCntDesc2.Key = "";
            this.blblCalcCntDesc2.Location = new System.Drawing.Point(392, 105);
            this.blblCalcCntDesc2.Margin = new System.Windows.Forms.Padding(0);
            this.blblCalcCntDesc2.Name = "blblCalcCntDesc2";
            this.blblCalcCntDesc2.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblCalcCntDesc2.Size = new System.Drawing.Size(338, 23);
            this.blblCalcCntDesc2.TabIndex = 28;
            this.blblCalcCntDesc2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bchkAutoCalcIQR
            // 
            this.bchkAutoCalcIQR.BssClass = "";
            this.bchkAutoCalcIQR.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bchkAutoCalcIQR.IsMultiLanguage = true;
            this.bchkAutoCalcIQR.Key = "";
            this.bchkAutoCalcIQR.Location = new System.Drawing.Point(394, 6);
            this.bchkAutoCalcIQR.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bchkAutoCalcIQR.Name = "bchkAutoCalcIQR";
            this.bchkAutoCalcIQR.Size = new System.Drawing.Size(334, 18);
            this.bchkAutoCalcIQR.TabIndex = 27;
            this.bchkAutoCalcIQR.Text = "Auto calculation without IQR Filter";
            this.bchkAutoCalcIQR.UseVisualStyleBackColor = true;
            // 
            // bLabel3
            // 
            this.bLabel3.BssClass = "";
            this.bLabel3.CustomTextAlign = "";
            this.bLabel3.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel3.IsMultiLanguage = true;
            this.bLabel3.Key = "";
            this.bLabel3.Location = new System.Drawing.Point(260, 55);
            this.bLabel3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel3.Name = "bLabel3";
            this.bLabel3.Size = new System.Drawing.Size(80, 21);
            this.bLabel3.TabIndex = 23;
            this.bLabel3.Text = "count";
            this.bLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblAutoCalcPeriod
            // 
            this.blblAutoCalcPeriod.BssClass = "";
            this.blblAutoCalcPeriod.CustomTextAlign = "";
            this.blblAutoCalcPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblAutoCalcPeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblAutoCalcPeriod.IsMultiLanguage = true;
            this.blblAutoCalcPeriod.Key = "";
            this.blblAutoCalcPeriod.Location = new System.Drawing.Point(2, 3);
            this.blblAutoCalcPeriod.Margin = new System.Windows.Forms.Padding(0);
            this.blblAutoCalcPeriod.Name = "blblAutoCalcPeriod";
            this.blblAutoCalcPeriod.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblAutoCalcPeriod.Size = new System.Drawing.Size(188, 26);
            this.blblAutoCalcPeriod.TabIndex = 0;
            this.blblAutoCalcPeriod.Text = "Auto Calculation Period";
            this.blblAutoCalcPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bLabel4
            // 
            this.bLabel4.BssClass = "";
            this.bLabel4.CustomTextAlign = "";
            this.bLabel4.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel4.IsMultiLanguage = true;
            this.bLabel4.Key = "";
            this.bLabel4.Location = new System.Drawing.Point(260, 3);
            this.bLabel4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel4.Name = "bLabel4";
            this.bLabel4.Size = new System.Drawing.Size(80, 21);
            this.bLabel4.TabIndex = 6;
            this.bLabel4.Text = "days";
            this.bLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btxtAutoCalcPeriod
            // 
            this.btxtAutoCalcPeriod.BssClass = "";
            this.btxtAutoCalcPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtAutoCalcPeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtAutoCalcPeriod.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtAutoCalcPeriod.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtAutoCalcPeriod.IsMultiLanguage = true;
            this.btxtAutoCalcPeriod.Key = "";
            this.btxtAutoCalcPeriod.Location = new System.Drawing.Point(190, 6);
            this.btxtAutoCalcPeriod.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtAutoCalcPeriod.Name = "btxtAutoCalcPeriod";
            this.btxtAutoCalcPeriod.Size = new System.Drawing.Size(68, 21);
            this.btxtAutoCalcPeriod.TabIndex = 12;
            // 
            // btxtAutoCalcCount
            // 
            this.btxtAutoCalcCount.BssClass = "";
            this.btxtAutoCalcCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtAutoCalcCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtAutoCalcCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtAutoCalcCount.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtAutoCalcCount.IsMultiLanguage = true;
            this.btxtAutoCalcCount.Key = "";
            this.btxtAutoCalcCount.Location = new System.Drawing.Point(190, 32);
            this.btxtAutoCalcCount.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtAutoCalcCount.Name = "btxtAutoCalcCount";
            this.btxtAutoCalcCount.Size = new System.Drawing.Size(68, 21);
            this.btxtAutoCalcCount.TabIndex = 13;
            this.btxtAutoCalcCount.Validated += new System.EventHandler(this.btxtSpec_Validated);
            // 
            // bLabel2
            // 
            this.bLabel2.BssClass = "";
            this.bLabel2.CustomTextAlign = "";
            this.bLabel2.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel2.IsMultiLanguage = true;
            this.bLabel2.Key = "";
            this.bLabel2.Location = new System.Drawing.Point(260, 29);
            this.bLabel2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel2.Name = "bLabel2";
            this.bLabel2.Size = new System.Drawing.Size(80, 21);
            this.bLabel2.TabIndex = 18;
            this.bLabel2.Text = "count";
            this.bLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblCalcCntDesc1
            // 
            this.blblCalcCntDesc1.BssClass = "";
            this.blblCalcCntDesc1.CustomTextAlign = "";
            this.blblCalcCntDesc1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblCalcCntDesc1.IsMultiLanguage = true;
            this.blblCalcCntDesc1.Key = "";
            this.blblCalcCntDesc1.Location = new System.Drawing.Point(392, 29);
            this.blblCalcCntDesc1.Margin = new System.Windows.Forms.Padding(0);
            this.blblCalcCntDesc1.Name = "blblCalcCntDesc1";
            this.blblCalcCntDesc1.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblCalcCntDesc1.Size = new System.Drawing.Size(338, 24);
            this.blblCalcCntDesc1.TabIndex = 7;
            this.blblCalcCntDesc1.Text = "If the Count has no value, Auto Calculation will be repeated.";
            this.blblCalcCntDesc1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblAutoCalcCnt
            // 
            this.blblAutoCalcCnt.BssClass = "";
            this.blblAutoCalcCnt.CustomTextAlign = "";
            this.blblAutoCalcCnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblAutoCalcCnt.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblAutoCalcCnt.IsMultiLanguage = true;
            this.blblAutoCalcCnt.Key = "";
            this.blblAutoCalcCnt.Location = new System.Drawing.Point(2, 29);
            this.blblAutoCalcCnt.Margin = new System.Windows.Forms.Padding(0);
            this.blblAutoCalcCnt.Name = "blblAutoCalcCnt";
            this.blblAutoCalcCnt.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblAutoCalcCnt.Size = new System.Drawing.Size(188, 26);
            this.blblAutoCalcCnt.TabIndex = 21;
            this.blblAutoCalcCnt.Text = "Auto Calculation Count";
            this.blblAutoCalcCnt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bLabel7
            // 
            this.bLabel7.BssClass = "";
            this.bLabel7.CustomTextAlign = "";
            this.bLabel7.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel7.IsMultiLanguage = true;
            this.bLabel7.Key = "";
            this.bLabel7.Location = new System.Drawing.Point(260, 128);
            this.bLabel7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel7.Name = "bLabel7";
            this.bLabel7.Size = new System.Drawing.Size(80, 21);
            this.bLabel7.TabIndex = 9;
            this.bLabel7.Text = "days";
            this.bLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btxtMaxPeriod
            // 
            this.btxtMaxPeriod.BssClass = "";
            this.btxtMaxPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtMaxPeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtMaxPeriod.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtMaxPeriod.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtMaxPeriod.IsMultiLanguage = true;
            this.btxtMaxPeriod.Key = "";
            this.btxtMaxPeriod.Location = new System.Drawing.Point(190, 131);
            this.btxtMaxPeriod.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtMaxPeriod.Name = "btxtMaxPeriod";
            this.btxtMaxPeriod.Size = new System.Drawing.Size(68, 21);
            this.btxtMaxPeriod.TabIndex = 15;
            // 
            // blblMaxPeriod
            // 
            this.blblMaxPeriod.BssClass = "";
            this.blblMaxPeriod.CustomTextAlign = "";
            this.blblMaxPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblMaxPeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblMaxPeriod.IsMultiLanguage = true;
            this.blblMaxPeriod.Key = "";
            this.blblMaxPeriod.Location = new System.Drawing.Point(2, 128);
            this.blblMaxPeriod.Margin = new System.Windows.Forms.Padding(0);
            this.blblMaxPeriod.Name = "blblMaxPeriod";
            this.blblMaxPeriod.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblMaxPeriod.Size = new System.Drawing.Size(188, 28);
            this.blblMaxPeriod.TabIndex = 3;
            this.blblMaxPeriod.Text = "Maximum period to use";
            this.blblMaxPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblDefaultPeriod
            // 
            this.blblDefaultPeriod.BssClass = "";
            this.blblDefaultPeriod.CustomTextAlign = "";
            this.blblDefaultPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblDefaultPeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblDefaultPeriod.IsMultiLanguage = true;
            this.blblDefaultPeriod.Key = "";
            this.blblDefaultPeriod.Location = new System.Drawing.Point(2, 105);
            this.blblDefaultPeriod.Margin = new System.Windows.Forms.Padding(0);
            this.blblDefaultPeriod.Name = "blblDefaultPeriod";
            this.blblDefaultPeriod.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblDefaultPeriod.Size = new System.Drawing.Size(188, 23);
            this.blblDefaultPeriod.TabIndex = 2;
            this.blblDefaultPeriod.Text = "Default Period";
            this.blblDefaultPeriod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblMinSamples
            // 
            this.blblMinSamples.BssClass = "";
            this.blblMinSamples.CustomTextAlign = "";
            this.blblMinSamples.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblMinSamples.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblMinSamples.IsMultiLanguage = true;
            this.blblMinSamples.Key = "";
            this.blblMinSamples.Location = new System.Drawing.Point(2, 79);
            this.blblMinSamples.Margin = new System.Windows.Forms.Padding(0);
            this.blblMinSamples.Name = "blblMinSamples";
            this.blblMinSamples.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblMinSamples.Size = new System.Drawing.Size(188, 26);
            this.blblMinSamples.TabIndex = 1;
            this.blblMinSamples.Text = "Minimum samples to use";
            this.blblMinSamples.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btxtDefaultPeriod
            // 
            this.btxtDefaultPeriod.BssClass = "";
            this.btxtDefaultPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtDefaultPeriod.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtDefaultPeriod.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtDefaultPeriod.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtDefaultPeriod.IsMultiLanguage = true;
            this.btxtDefaultPeriod.Key = "";
            this.btxtDefaultPeriod.Location = new System.Drawing.Point(190, 108);
            this.btxtDefaultPeriod.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtDefaultPeriod.Name = "btxtDefaultPeriod";
            this.btxtDefaultPeriod.Size = new System.Drawing.Size(68, 21);
            this.btxtDefaultPeriod.TabIndex = 14;
            // 
            // bLabel6
            // 
            this.bLabel6.BssClass = "";
            this.bLabel6.CustomTextAlign = "";
            this.bLabel6.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel6.IsMultiLanguage = true;
            this.bLabel6.Key = "";
            this.bLabel6.Location = new System.Drawing.Point(260, 105);
            this.bLabel6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel6.Name = "bLabel6";
            this.bLabel6.Size = new System.Drawing.Size(80, 21);
            this.bLabel6.TabIndex = 8;
            this.bLabel6.Text = "days";
            this.bLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblMinSampleCnt
            // 
            this.blblMinSampleCnt.BssClass = "";
            this.blblMinSampleCnt.CustomTextAlign = "";
            this.blblMinSampleCnt.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblMinSampleCnt.IsMultiLanguage = true;
            this.blblMinSampleCnt.Key = "";
            this.blblMinSampleCnt.Location = new System.Drawing.Point(260, 79);
            this.blblMinSampleCnt.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.blblMinSampleCnt.Name = "blblMinSampleCnt";
            this.blblMinSampleCnt.Size = new System.Drawing.Size(80, 21);
            this.blblMinSampleCnt.TabIndex = 7;
            this.blblMinSampleCnt.Text = "Substrates";
            this.blblMinSampleCnt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btxtMinSamples
            // 
            this.btxtMinSamples.BssClass = "";
            this.btxtMinSamples.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtMinSamples.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtMinSamples.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtMinSamples.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtMinSamples.IsMultiLanguage = true;
            this.btxtMinSamples.Key = "";
            this.btxtMinSamples.Location = new System.Drawing.Point(190, 82);
            this.btxtMinSamples.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtMinSamples.Name = "btxtMinSamples";
            this.btxtMinSamples.Size = new System.Drawing.Size(68, 21);
            this.btxtMinSamples.TabIndex = 13;
            // 
            // blblAutoInitialCalcCount
            // 
            this.blblAutoInitialCalcCount.BssClass = "";
            this.blblAutoInitialCalcCount.CustomTextAlign = "";
            this.blblAutoInitialCalcCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblAutoInitialCalcCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblAutoInitialCalcCount.IsMultiLanguage = true;
            this.blblAutoInitialCalcCount.Key = "";
            this.blblAutoInitialCalcCount.Location = new System.Drawing.Point(2, 55);
            this.blblAutoInitialCalcCount.Margin = new System.Windows.Forms.Padding(0);
            this.blblAutoInitialCalcCount.Name = "blblAutoInitialCalcCount";
            this.blblAutoInitialCalcCount.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblAutoInitialCalcCount.Size = new System.Drawing.Size(188, 24);
            this.blblAutoInitialCalcCount.TabIndex = 0;
            this.blblAutoInitialCalcCount.Text = "Initial Calculation Count";
            this.blblAutoInitialCalcCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btxtAutoInitialCalcCount
            // 
            this.btxtAutoInitialCalcCount.BssClass = "";
            this.btxtAutoInitialCalcCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtAutoInitialCalcCount.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtAutoInitialCalcCount.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtAutoInitialCalcCount.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtAutoInitialCalcCount.IsMultiLanguage = true;
            this.btxtAutoInitialCalcCount.Key = "";
            this.btxtAutoInitialCalcCount.Location = new System.Drawing.Point(190, 58);
            this.btxtAutoInitialCalcCount.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btxtAutoInitialCalcCount.Name = "btxtAutoInitialCalcCount";
            this.btxtAutoInitialCalcCount.ReadOnly = true;
            this.btxtAutoInitialCalcCount.Size = new System.Drawing.Size(68, 21);
            this.btxtAutoInitialCalcCount.TabIndex = 22;
            // 
            // tbPanelLimitOption
            // 
            this.tbPanelLimitOption.ColumnCount = 4;
            this.tbPanelLimitOption.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 188F));
            this.tbPanelLimitOption.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 71F));
            this.tbPanelLimitOption.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 131F));
            this.tbPanelLimitOption.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            this.tbPanelLimitOption.Controls.Add(this.panel1, 3, 1);
            this.tbPanelLimitOption.Controls.Add(this.bLabel9, 2, 1);
            this.tbPanelLimitOption.Controls.Add(this.bComboOption, 2, 0);
            this.tbPanelLimitOption.Controls.Add(this.btxtControlThreshold, 1, 1);
            this.tbPanelLimitOption.Controls.Add(this.btxtControlLimit, 1, 0);
            this.tbPanelLimitOption.Controls.Add(this.blblControlThreshold, 0, 1);
            this.tbPanelLimitOption.Controls.Add(this.blblControlLimit, 0, 0);
            this.tbPanelLimitOption.Controls.Add(this.panel3, 3, 0);
            this.tbPanelLimitOption.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tbPanelLimitOption.Location = new System.Drawing.Point(0, 159);
            this.tbPanelLimitOption.Margin = new System.Windows.Forms.Padding(2);
            this.tbPanelLimitOption.Name = "tbPanelLimitOption";
            this.tbPanelLimitOption.RowCount = 2;
            this.tbPanelLimitOption.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbPanelLimitOption.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tbPanelLimitOption.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tbPanelLimitOption.Size = new System.Drawing.Size(792, 49);
            this.tbPanelLimitOption.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.bchkAutoCalcShift);
            this.panel1.Controls.Add(this.bchkThresholdOffYN);
            this.panel1.Location = new System.Drawing.Point(392, 26);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(376, 19);
            this.panel1.TabIndex = 28;
            // 
            // bchkAutoCalcShift
            // 
            this.bchkAutoCalcShift.BssClass = "";
            this.bchkAutoCalcShift.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bchkAutoCalcShift.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bchkAutoCalcShift.IsMultiLanguage = true;
            this.bchkAutoCalcShift.Key = "";
            this.bchkAutoCalcShift.Location = new System.Drawing.Point(166, 0);
            this.bchkAutoCalcShift.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bchkAutoCalcShift.Name = "bchkAutoCalcShift";
            this.bchkAutoCalcShift.Size = new System.Drawing.Size(210, 19);
            this.bchkAutoCalcShift.TabIndex = 16;
            this.bchkAutoCalcShift.Text = "Auto calculation with shift compensation";
            this.bchkAutoCalcShift.UseVisualStyleBackColor = true;
            // 
            // bchkThresholdOffYN
            // 
            this.bchkThresholdOffYN.BssClass = "";
            this.bchkThresholdOffYN.Dock = System.Windows.Forms.DockStyle.Left;
            this.bchkThresholdOffYN.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bchkThresholdOffYN.IsMultiLanguage = true;
            this.bchkThresholdOffYN.Key = "";
            this.bchkThresholdOffYN.Location = new System.Drawing.Point(0, 0);
            this.bchkThresholdOffYN.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bchkThresholdOffYN.Name = "bchkThresholdOffYN";
            this.bchkThresholdOffYN.Size = new System.Drawing.Size(166, 19);
            this.bchkThresholdOffYN.TabIndex = 20;
            this.bchkThresholdOffYN.Text = "Threshold Function Off";
            this.bchkThresholdOffYN.UseVisualStyleBackColor = true;
            // 
            // bLabel9
            // 
            this.bLabel9.BssClass = "";
            this.bLabel9.CustomTextAlign = "";
            this.bLabel9.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel9.IsMultiLanguage = true;
            this.bLabel9.Key = "";
            this.bLabel9.Location = new System.Drawing.Point(261, 24);
            this.bLabel9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel9.Name = "bLabel9";
            this.bLabel9.Size = new System.Drawing.Size(80, 21);
            this.bLabel9.TabIndex = 26;
            this.bLabel9.Text = "% of spec limit";
            this.bLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bComboOption
            // 
            this.bComboOption.AutoDropDownWidth = true;
            this.bComboOption.BssClass = "";
            this.bComboOption.FormattingEnabled = true;
            this.bComboOption.IsMultiLanguage = true;
            this.bComboOption.Key = "";
            this.bComboOption.Location = new System.Drawing.Point(261, 3);
            this.bComboOption.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bComboOption.Name = "bComboOption";
            this.bComboOption.Size = new System.Drawing.Size(76, 21);
            this.bComboOption.TabIndex = 25;
            // 
            // btxtControlThreshold
            // 
            this.btxtControlThreshold.BssClass = "";
            this.btxtControlThreshold.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtControlThreshold.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtControlThreshold.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtControlThreshold.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtControlThreshold.IsMultiLanguage = true;
            this.btxtControlThreshold.Key = "";
            this.btxtControlThreshold.Location = new System.Drawing.Point(192, 27);
            this.btxtControlThreshold.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btxtControlThreshold.Name = "btxtControlThreshold";
            this.btxtControlThreshold.Size = new System.Drawing.Size(63, 21);
            this.btxtControlThreshold.TabIndex = 18;
            // 
            // btxtControlLimit
            // 
            this.btxtControlLimit.BssClass = "";
            this.btxtControlLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtControlLimit.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btxtControlLimit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtControlLimit.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtControlLimit.IsMultiLanguage = true;
            this.btxtControlLimit.Key = "";
            this.btxtControlLimit.Location = new System.Drawing.Point(192, 3);
            this.btxtControlLimit.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btxtControlLimit.Name = "btxtControlLimit";
            this.btxtControlLimit.Size = new System.Drawing.Size(63, 21);
            this.btxtControlLimit.TabIndex = 17;
            this.btxtControlLimit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.btxtControlLimit_KeyPress);
            // 
            // blblControlThreshold
            // 
            this.blblControlThreshold.BssClass = "";
            this.blblControlThreshold.CustomTextAlign = "";
            this.blblControlThreshold.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblControlThreshold.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblControlThreshold.IsMultiLanguage = true;
            this.blblControlThreshold.Key = "";
            this.blblControlThreshold.Location = new System.Drawing.Point(4, 24);
            this.blblControlThreshold.Margin = new System.Windows.Forms.Padding(4, 0, 2, 0);
            this.blblControlThreshold.Name = "blblControlThreshold";
            this.blblControlThreshold.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.blblControlThreshold.Size = new System.Drawing.Size(182, 27);
            this.blblControlThreshold.TabIndex = 6;
            this.blblControlThreshold.Text = "Control Limit Threshold";
            this.blblControlThreshold.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // blblControlLimit
            // 
            this.blblControlLimit.BssClass = "";
            this.blblControlLimit.CustomTextAlign = "";
            this.blblControlLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blblControlLimit.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblControlLimit.IsMultiLanguage = true;
            this.blblControlLimit.Key = "";
            this.blblControlLimit.Location = new System.Drawing.Point(4, 0);
            this.blblControlLimit.Margin = new System.Windows.Forms.Padding(4, 0, 2, 0);
            this.blblControlLimit.Name = "blblControlLimit";
            this.blblControlLimit.Padding = new System.Windows.Forms.Padding(2, 0, 1, 0);
            this.blblControlLimit.Size = new System.Drawing.Size(182, 24);
            this.blblControlLimit.TabIndex = 5;
            this.blblControlLimit.Text = "Control Limit to use";
            this.blblControlLimit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.bCheckSkipComp);
            this.panel3.Controls.Add(this.bCheckGlobal);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(392, 3);
            this.panel3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(398, 18);
            this.panel3.TabIndex = 29;
            // 
            // bCheckSkipComp
            // 
            this.bCheckSkipComp.BssClass = "";
            this.bCheckSkipComp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bCheckSkipComp.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckSkipComp.IsMultiLanguage = true;
            this.bCheckSkipComp.Key = "";
            this.bCheckSkipComp.Location = new System.Drawing.Point(166, 0);
            this.bCheckSkipComp.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bCheckSkipComp.Name = "bCheckSkipComp";
            this.bCheckSkipComp.Size = new System.Drawing.Size(232, 18);
            this.bCheckSkipComp.TabIndex = 29;
            this.bCheckSkipComp.Text = "Skip comparison with previous control limit";
            this.bCheckSkipComp.UseVisualStyleBackColor = true;
            // 
            // bCheckGlobal
            // 
            this.bCheckGlobal.BssClass = "";
            this.bCheckGlobal.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckGlobal.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckGlobal.IsMultiLanguage = true;
            this.bCheckGlobal.Key = "";
            this.bCheckGlobal.Location = new System.Drawing.Point(0, 0);
            this.bCheckGlobal.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bCheckGlobal.Name = "bCheckGlobal";
            this.bCheckGlobal.Size = new System.Drawing.Size(166, 18);
            this.bCheckGlobal.TabIndex = 28;
            this.bCheckGlobal.Text = "Use Global";
            this.bCheckGlobal.UseVisualStyleBackColor = true;
            this.bCheckGlobal.CheckedChanged += new System.EventHandler(this.bCheckGlobal_CheckedChanged);
            // 
            // bLine1
            // 
            this.bLine1.Dock = System.Windows.Forms.DockStyle.Top;
            this.bLine1.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.bLine1.Location = new System.Drawing.Point(2, 41);
            this.bLine1.Margin = new System.Windows.Forms.Padding(2);
            this.bLine1.Name = "bLine1";
            this.bLine1.Size = new System.Drawing.Size(792, 2);
            this.bLine1.TabIndex = 3;
            this.bLine1.Text = "bLine1";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.bCheckAutoApply);
            this.panel2.Controls.Add(this.bCheckAutoCal);
            this.panel2.Controls.Add(this.bLabel14);
            this.panel2.Controls.Add(this.bComboType);
            this.panel2.Controls.Add(this.blblAutoCalcType);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(2, 17);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(792, 24);
            this.panel2.TabIndex = 2;
            // 
            // bCheckAutoApply
            // 
            this.bCheckAutoApply.BssClass = "";
            this.bCheckAutoApply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bCheckAutoApply.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckAutoApply.IsMultiLanguage = true;
            this.bCheckAutoApply.Key = "";
            this.bCheckAutoApply.Location = new System.Drawing.Point(364, 0);
            this.bCheckAutoApply.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bCheckAutoApply.Name = "bCheckAutoApply";
            this.bCheckAutoApply.Size = new System.Drawing.Size(428, 24);
            this.bCheckAutoApply.TabIndex = 21;
            this.bCheckAutoApply.Text = "Auto Apply";
            this.bCheckAutoApply.UseVisualStyleBackColor = true;
            // 
            // bCheckAutoCal
            // 
            this.bCheckAutoCal.BssClass = "";
            this.bCheckAutoCal.Dock = System.Windows.Forms.DockStyle.Left;
            this.bCheckAutoCal.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bCheckAutoCal.IsMultiLanguage = true;
            this.bCheckAutoCal.Key = "";
            this.bCheckAutoCal.Location = new System.Drawing.Point(286, 0);
            this.bCheckAutoCal.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.bCheckAutoCal.Name = "bCheckAutoCal";
            this.bCheckAutoCal.Size = new System.Drawing.Size(78, 24);
            this.bCheckAutoCal.TabIndex = 22;
            this.bCheckAutoCal.Text = "Auto Calc";
            this.bCheckAutoCal.UseVisualStyleBackColor = true;
            // 
            // bLabel14
            // 
            this.bLabel14.BssClass = "";
            this.bLabel14.CustomTextAlign = "";
            this.bLabel14.Dock = System.Windows.Forms.DockStyle.Left;
            this.bLabel14.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel14.IsMultiLanguage = true;
            this.bLabel14.Key = "";
            this.bLabel14.Location = new System.Drawing.Point(276, 0);
            this.bLabel14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.bLabel14.Name = "bLabel14";
            this.bLabel14.Size = new System.Drawing.Size(10, 24);
            this.bLabel14.TabIndex = 33;
            this.bLabel14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bComboType
            // 
            this.bComboType.AutoDropDownWidth = true;
            this.bComboType.BssClass = "";
            this.bComboType.Dock = System.Windows.Forms.DockStyle.Left;
            this.bComboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bComboType.FormattingEnabled = true;
            this.bComboType.IsMultiLanguage = true;
            this.bComboType.Key = "";
            this.bComboType.Location = new System.Drawing.Point(172, 0);
            this.bComboType.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.bComboType.Name = "bComboType";
            this.bComboType.Size = new System.Drawing.Size(104, 21);
            this.bComboType.TabIndex = 2;
            this.bComboType.SelectedIndexChanged += new System.EventHandler(this.bComboType_SelectedIndexChanged);
            // 
            // blblAutoCalcType
            // 
            this.blblAutoCalcType.BssClass = "";
            this.blblAutoCalcType.CustomTextAlign = "";
            this.blblAutoCalcType.Dock = System.Windows.Forms.DockStyle.Left;
            this.blblAutoCalcType.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblAutoCalcType.IsMultiLanguage = true;
            this.blblAutoCalcType.Key = "";
            this.blblAutoCalcType.Location = new System.Drawing.Point(0, 0);
            this.blblAutoCalcType.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.blblAutoCalcType.Name = "blblAutoCalcType";
            this.blblAutoCalcType.Padding = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.blblAutoCalcType.Size = new System.Drawing.Size(172, 24);
            this.blblAutoCalcType.TabIndex = 1;
            this.blblAutoCalcType.Text = "Auto Calculation Type";
            this.blblAutoCalcType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.bapnlBottom, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.pnlSPCBase, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 600);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // bapnlBottom
            // 
            this.bapnlBottom.BLabelAutoPadding = true;
            this.bapnlBottom.BssClass = "DataArrPanel";
            this.bapnlBottom.Controls.Add(this.bbtnOK);
            this.bapnlBottom.Controls.Add(this.bbtnCancel);
            this.bapnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bapnlBottom.IsCondition = false;
            this.bapnlBottom.Key = "";
            this.bapnlBottom.Location = new System.Drawing.Point(3, 573);
            this.bapnlBottom.Name = "bapnlBottom";
            this.bapnlBottom.Padding_Bottom = 5;
            this.bapnlBottom.Padding_Left = 5;
            this.bapnlBottom.Padding_Right = 5;
            this.bapnlBottom.Padding_Top = 5;
            this.bapnlBottom.Size = new System.Drawing.Size(794, 24);
            this.bapnlBottom.Space = 5;
            this.bapnlBottom.TabIndex = 5;
            this.bapnlBottom.Title = "";
            // 
            // bbtnOK
            // 
            this.bbtnOK.AutoButtonSize = false;
            this.bbtnOK.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnOK.BackgroundImage")));
            this.bbtnOK.BssClass = "ConditionButton";
            this.bbtnOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnOK.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnOK.IsMultiLanguage = true;
            this.bbtnOK.Key = "SPC_BUTTON_SAVE";
            this.bbtnOK.Location = new System.Drawing.Point(621, 1);
            this.bbtnOK.Name = "bbtnOK";
            this.bbtnOK.Size = new System.Drawing.Size(80, 22);
            this.bbtnOK.TabIndex = 0;
            this.bbtnOK.TabStop = false;
            this.bbtnOK.Text = "SAVE";
            this.bbtnOK.ToolTipText = "";
            this.bbtnOK.UseVisualStyleBackColor = true;
            this.bbtnOK.Click += new System.EventHandler(this.bbtnOK_Click);
            // 
            // bbtnCancel
            // 
            this.bbtnCancel.AutoButtonSize = false;
            this.bbtnCancel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnCancel.BackgroundImage")));
            this.bbtnCancel.BssClass = "ConditionButton";
            this.bbtnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnCancel.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnCancel.IsMultiLanguage = true;
            this.bbtnCancel.Key = "SPC_BUTTON_CANCEL";
            this.bbtnCancel.Location = new System.Drawing.Point(706, 1);
            this.bbtnCancel.Name = "bbtnCancel";
            this.bbtnCancel.Size = new System.Drawing.Size(80, 22);
            this.bbtnCancel.TabIndex = 1;
            this.bbtnCancel.TabStop = false;
            this.bbtnCancel.Text = "CANCEL";
            this.bbtnCancel.ToolTipText = "";
            this.bbtnCancel.UseVisualStyleBackColor = true;
            this.bbtnCancel.Click += new System.EventHandler(this.bbtnCancel_Click);
            // 
            // AutoCalcConfigurationPopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(818, 639);
            this.ContentsAreaMinHeight = 600;
            this.ContentsAreaMinWidth = 800;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "AutoCalcConfigurationPopup";
            this.Title = "Auto Calculation Template";
            this.pnlContentsArea.ResumeLayout(false);
            this.pnlSPCBase.ResumeLayout(false);
            this.gbSpecLimitAutoCalcSetting.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.panel10.ResumeLayout(false);
            this.panel10.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            this.gbAutoCalcSetting.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bsprAutoCalc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsprAutoCalc_Sheet1)).EndInit();
            this.gbAutoCalcSelection.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlAutoCalcOptions.ResumeLayout(false);
            this.tblAutoCalcOptionCount.ResumeLayout(false);
            this.tblAutoCalcOptionCount.PerformLayout();
            this.tbPanelOptionForType.ResumeLayout(false);
            this.tbPanelOptionForType.PerformLayout();
            this.tbPanelLimitOption.ResumeLayout(false);
            this.tbPanelLimitOption.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.bapnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        //private System.Windows.Forms.PropertyGrid propGrid;        
        //private BISTel.eSPC.Page.Common.BTChartUC unitedChartUC;
        private System.Windows.Forms.Panel pnlSPCBase;
        private System.Windows.Forms.TableLayoutPanel tbPanelOptionForType;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblAutoCalcPeriod;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblMinSamples;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblDefaultPeriod;
        private System.Windows.Forms.GroupBox gbAutoCalcSelection;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel4;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblMinSampleCnt;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel6;
        private BISTel.PeakPerformance.Client.BISTelControl.BTextBox btxtAutoCalcPeriod;
        private BISTel.PeakPerformance.Client.BISTelControl.BTextBox btxtMinSamples;
        private BISTel.PeakPerformance.Client.BISTelControl.BTextBox btxtDefaultPeriod;
        private BISTel.PeakPerformance.Client.BISTelControl.BTextBox btxtAutoCalcCount;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblAutoInitialCalcCount;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel2;
        private System.Windows.Forms.GroupBox gbAutoCalcSetting;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblMaxPeriod;
        private BISTel.PeakPerformance.Client.BISTelControl.BTextBox btxtMaxPeriod;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel7;
                
        private PeakPerformance.Client.BISTelControl.BLabel blblAutoCalcCnt;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel3;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtAutoInitialCalcCount;
        private PeakPerformance.Client.BISTelControl.BSpread bsprAutoCalc;
        private FarPoint.Win.Spread.SheetView bsprAutoCalc_Sheet1;
        private PeakPerformance.Client.BISTelControl.BCheckBox bchkAutoCalcIQR;
        private PeakPerformance.Client.BISTelControl.BLabel blblCalcCntDesc1;
        private System.Windows.Forms.Panel panel2;
        private PeakPerformance.Client.BISTelControl.BLabel blblAutoCalcType;
        private PeakPerformance.Client.BISTelControl.BComboBox bComboType;
        private System.Windows.Forms.TableLayoutPanel tbPanelLimitOption;
        private System.Windows.Forms.Panel panel1;
        private PeakPerformance.Client.BISTelControl.BCheckBox bchkThresholdOffYN;
        private PeakPerformance.Client.BISTelControl.BCheckBox bchkAutoCalcShift;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel9;
        private PeakPerformance.Client.BISTelControl.BComboBox bComboOption;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtControlThreshold;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtControlLimit;
        private PeakPerformance.Client.BISTelControl.BLabel blblControlThreshold;
        private PeakPerformance.Client.BISTelControl.BLabel blblControlLimit;
        private System.Windows.Forms.Panel pnlMain;
        private PeakPerformance.Client.BISTelControl.BLine bLine1;
        private PeakPerformance.Client.BISTelControl.BLabel blblCalcCntDesc2;
        private System.Windows.Forms.Panel pnlAutoCalcOptions;
        private System.Windows.Forms.TableLayoutPanel tblAutoCalcOptionCount;
        private PeakPerformance.Client.BISTelControl.BCheckBox bchkOOSFilter;
        private PeakPerformance.Client.BISTelControl.BLabel blblRawSamplePeriod;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtRawSamplePeriod;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtRawSampleCount;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel12;
        private PeakPerformance.Client.BISTelControl.BLabel blblRawSampleCount;
        private PeakPerformance.Client.BISTelControl.BLabel blblRawInitCount;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtRawInitCount;
        private PeakPerformance.Client.BISTelControl.BLabel blblRawAutoCalcCount;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtRawAutoCalcCount;
        private PeakPerformance.Client.BISTelControl.BLabel blblStatInitCount;
        private PeakPerformance.Client.BISTelControl.BLabel blblStatAutoCalcCount;
        private PeakPerformance.Client.BISTelControl.BLabel blblStatSampleCount;
        private PeakPerformance.Client.BISTelControl.BLabel blblStatSamplePeriod;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtStatAutoCalcCount;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtStatSampleCount;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtStatInitCount;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtStatSamplePeriod;
        private PeakPerformance.Client.BISTelControl.BLine bLine2;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel1;
        private System.Windows.Forms.Panel panel3;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckSkipComp;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckGlobal;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private PeakPerformance.Client.BISTelControl.BArrangePanel bapnlBottom;
        private PeakPerformance.Client.BISTelControl.BButton bbtnOK;
        private PeakPerformance.Client.BISTelControl.BButton bbtnCancel;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckAutoApply;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckAutoCal;
        private System.Windows.Forms.GroupBox gbSpecLimitAutoCalcSetting;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel4;
        private PeakPerformance.Client.BISTelControl.BCheckBox bchkSpecAutoCalcShift;
        private PeakPerformance.Client.BISTelControl.BCheckBox bchkSpecThresholdOffYN;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel5;
        private PeakPerformance.Client.BISTelControl.BComboBox bComboSpecOption;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtSpecThreshold;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtSpecLimit;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel8;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel10;
        private System.Windows.Forms.Panel panel5;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckSpecSkipComp;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel13;
        private PeakPerformance.Client.BISTelControl.BComboBox bComboSpecSided;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel11;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel14;
        private System.Windows.Forms.Panel panel6;
        private PeakPerformance.Client.BISTelControl.BCheckBox bCheckSpecCalYn;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Panel panel9;
        private PeakPerformance.Client.BISTelControl.BLabel bLabel15;
        private PeakPerformance.Client.BISTelControl.BTextBox btxtCalcCount;
    }
}
