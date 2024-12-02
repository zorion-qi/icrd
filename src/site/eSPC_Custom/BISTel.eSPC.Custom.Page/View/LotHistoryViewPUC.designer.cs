namespace BISTel.eSPC.Custom.Page.View
{
    partial class LotHistoryViewPUC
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
            #region For Memory

            MemoryReleaseAction();

            #endregion

            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LotHistoryViewPUC));
            BISTel.PeakPerformance.Client.BISTelControl.ColumnInfo columnInfo1 = new BISTel.PeakPerformance.Client.BISTelControl.ColumnInfo();
            FarPoint.Win.Spread.TipAppearance tipAppearance1 = new FarPoint.Win.Spread.TipAppearance();
            FarPoint.Win.Spread.InputMap bsprValueHistory_InputMapWhenFocusedNormal;
            FarPoint.Win.Spread.InputMap bsprValueHistory_InputMapWhenAncestorOfFocusedNormal;
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.btctlMain = new BISTel.PeakPerformance.Client.BISTelControl.BTabControl();
            this.btctrlLotList = new System.Windows.Forms.TabPage();
            this.lotListControl = new BISTel.eFDC.Page.Common.LotListControlUC();
            this.bapnlLotList = new BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel();
            this.bbtnListLot = new BISTel.PeakPerformance.Client.BISTelControl.BButtonList();
            this.btctrlValueHistory = new System.Windows.Forms.TabPage();
            this.bsprValueHistory = new BISTel.PeakPerformance.Client.BISTelControl.BSpread();
            this.bsprValueHistory_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bcbOption = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.blblbullet01 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.blblParam = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bcboParamColumn = new BISTel.PeakPerformance.Client.BISTelControl.BComboBox();
            this.bbtnlValueHistory = new BISTel.PeakPerformance.Client.BISTelControl.BButtonList();
            this.btctrlTraceDataChart = new System.Windows.Forms.TabPage();
            this.lotHistoryViewUC = new LotHistoryViewUC();
            bsprValueHistory_InputMapWhenFocusedNormal = new FarPoint.Win.Spread.InputMap();
            bsprValueHistory_InputMapWhenFocusedNormal.Parent = new FarPoint.Win.Spread.InputMap();
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal = new FarPoint.Win.Spread.InputMap();
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent = new FarPoint.Win.Spread.InputMap();
            this.pnl_Base.SuspendLayout();
            this.btctlMain.SuspendLayout();
            this.btctrlLotList.SuspendLayout();
            this.bapnlLotList.SuspendLayout();
            this.btctrlValueHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsprValueHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsprValueHistory_Sheet1)).BeginInit();
            this.panel1.SuspendLayout();
            this.btctrlTraceDataChart.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.White;
            this.pnl_Base.Controls.Add(this.btctlMain);
            this.pnl_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Base.Location = new System.Drawing.Point(0, 0);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(987, 503);
            this.pnl_Base.TabIndex = 0;
            // 
            // btctlMain
            // 
            this.btctlMain.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(161)))), ((int)(((byte)(184)))));
            this.btctlMain.BssClass = "DataMainTab";
            this.btctlMain.CloseImage = ((System.Drawing.Image)(resources.GetObject("btctlMain.CloseImage")));
            this.btctlMain.CloseRollOverImage = ((System.Drawing.Image)(resources.GetObject("btctlMain.CloseRollOverImage")));
            this.btctlMain.Controls.Add(this.btctrlLotList);
            this.btctlMain.Controls.Add(this.btctrlValueHistory);
            this.btctlMain.Controls.Add(this.btctrlTraceDataChart);
            this.btctlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btctlMain.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.btctlMain.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btctlMain.FontSizeSet = "11";
            this.btctlMain.IsDrawBorder = true;
            this.btctlMain.IsFillBorder = false;
            this.btctlMain.IsReleaseAlignmentRestrict = false;
            this.btctlMain.IsSpace = true;
            this.btctlMain.Key = "";
            this.btctlMain.Location = new System.Drawing.Point(0, 0);
            this.btctlMain.Margin = new System.Windows.Forms.Padding(0);
            this.btctlMain.Name = "btctlMain";
            this.btctlMain.SelectedIndex = 0;
            this.btctlMain.Size = new System.Drawing.Size(987, 503);
            this.btctlMain.TabBackColor = System.Drawing.Color.White;
            this.btctlMain.TabBackImage = null;
            this.btctlMain.TabIndex = 3;
            this.btctlMain.TabPageClose = false;
            this.btctlMain.TabSelectFontColor = System.Drawing.Color.White;
            this.btctlMain.TabSelectLeftImage = ((System.Drawing.Image)(resources.GetObject("btctlMain.TabSelectLeftImage")));
            this.btctlMain.TabSelectMiddleImage = ((System.Drawing.Image)(resources.GetObject("btctlMain.TabSelectMiddleImage")));
            this.btctlMain.TabSelectRightImage = ((System.Drawing.Image)(resources.GetObject("btctlMain.TabSelectRightImage")));
            this.btctlMain.TabSelectRollOverFontColor = System.Drawing.Color.Black;
            this.btctlMain.TabUnSelectFontColor = System.Drawing.Color.Black;
            this.btctlMain.TabUnSelectLeftImage = ((System.Drawing.Image)(resources.GetObject("btctlMain.TabUnSelectLeftImage")));
            this.btctlMain.TabUnSelectMiddleImage = ((System.Drawing.Image)(resources.GetObject("btctlMain.TabUnSelectMiddleImage")));
            this.btctlMain.TabUnSelectRightImage = ((System.Drawing.Image)(resources.GetObject("btctlMain.TabUnSelectRightImage")));
            this.btctlMain.TabUnSelectRollOverFontColor = System.Drawing.Color.White;
            this.btctlMain.TextLeftPosition = 5;
            this.btctlMain.UseShadowFont = false;
            this.btctlMain.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.btctlMain_Selecting);
            // 
            // btctrlLotList
            // 
            this.btctrlLotList.BackColor = System.Drawing.Color.White;
            this.btctrlLotList.Controls.Add(this.lotListControl);
            this.btctrlLotList.Controls.Add(this.bapnlLotList);
            this.btctrlLotList.Location = new System.Drawing.Point(4, 26);
            this.btctrlLotList.Name = "btctrlLotList";
            this.btctrlLotList.Padding = new System.Windows.Forms.Padding(3);
            this.btctrlLotList.Size = new System.Drawing.Size(979, 473);
            this.btctrlLotList.TabIndex = 0;
            this.btctrlLotList.Text = "Lot List      ";
            // 
            // lotListControl
            // 
            this.lotListControl.ApplicationName = "";
            this.lotListControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.lotListControl.BackColorHtml = "#DCDCDC";
            this.lotListControl.BssClass = null;
            this.lotListControl.CHECK_POPUP_VALUE = false;
            this.lotListControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lotListControl.DonotCloseProgress = false;
            this.lotListControl.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lotListControl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lotListControl.ForeColorHtml = "#000000";
            this.lotListControl.FunctionName = "";
            this.lotListControl.IsPopup = false;
            this.lotListControl.IsShowButtonList = true;
            this.lotListControl.Location = new System.Drawing.Point(3, 31);
            this.lotListControl.Name = "lotListControl";
            this.lotListControl.sessionData = null;
            this.lotListControl.SetIdleCheckBoxStatus = true;
            this.lotListControl.Size = new System.Drawing.Size(973, 439);
            this.lotListControl.sKeyofPage = "";
            this.lotListControl.TabIndex = 0;
            this.lotListControl.Title = null;
            this.lotListControl.URL = "";
            this.lotListControl.UseSampling = false;
            // 
            // bapnlLotList
            // 
            this.bapnlLotList.BLabelAutoPadding = true;
            this.bapnlLotList.BssClass = "DataArrPanel";
            this.bapnlLotList.Controls.Add(this.bbtnListLot);
            this.bapnlLotList.Dock = System.Windows.Forms.DockStyle.Top;
            this.bapnlLotList.IsCondition = true;
            this.bapnlLotList.Key = "";
            this.bapnlLotList.Location = new System.Drawing.Point(3, 3);
            this.bapnlLotList.Name = "bapnlLotList";
            this.bapnlLotList.Padding_Bottom = 5;
            this.bapnlLotList.Padding_Left = 5;
            this.bapnlLotList.Padding_Right = 5;
            this.bapnlLotList.Padding_Top = 5;
            this.bapnlLotList.Size = new System.Drawing.Size(973, 28);
            this.bapnlLotList.Space = 5;
            this.bapnlLotList.TabIndex = 5;
            this.bapnlLotList.Title = "";
            // 
            // bbtnListLot
            // 
            this.bbtnListLot.BssClass = "";
            this.bbtnListLot.ButtonHorizontalSpacing = 1;
            this.bbtnListLot.ButtonMouseOverStyle = System.Windows.Forms.ButtonState.Normal;
            this.bbtnListLot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bbtnListLot.HorizontalMarginSpacing = 5;
            this.bbtnListLot.IsCondition = false;
            this.bbtnListLot.Location = new System.Drawing.Point(0, 0);
            this.bbtnListLot.MarginSpace = 5;
            this.bbtnListLot.Name = "bbtnListLot";
            this.bbtnListLot.Size = new System.Drawing.Size(973, 28);
            this.bbtnListLot.TabIndex = 4;
            this.bbtnListLot.ButtonClick += new BISTel.PeakPerformance.Client.BISTelControl.ButtonList.ImageDelegate(this.bbtnListLot_ButtonClick);
            // 
            // btctrlValueHistory
            // 
            this.btctrlValueHistory.BackColor = System.Drawing.Color.White;
            this.btctrlValueHistory.Controls.Add(this.bsprValueHistory);
            this.btctrlValueHistory.Controls.Add(this.panel1);
            this.btctrlValueHistory.Location = new System.Drawing.Point(4, 26);
            this.btctrlValueHistory.Name = "btctrlValueHistory";
            this.btctrlValueHistory.Size = new System.Drawing.Size(979, 473);
            this.btctrlValueHistory.TabIndex = 2;
            this.btctrlValueHistory.Text = "Value History      ";
            // 
            // bsprValueHistory
            // 
            this.bsprValueHistory.AccessibleDescription = "";
            this.bsprValueHistory.AddFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bsprValueHistory.AddFontColor = System.Drawing.Color.Blue;
            this.bsprValueHistory.AddtionalCodeList = ((System.Collections.SortedList)(resources.GetObject("bsprValueHistory.AddtionalCodeList")));
            this.bsprValueHistory.AllowNewRow = true;
            this.bsprValueHistory.AutoClipboard = false;
            this.bsprValueHistory.AutoGenerateColumns = false;
            this.bsprValueHistory.BssClass = "";
            this.bsprValueHistory.ClickPos = new System.Drawing.Point(0, 0);
            this.bsprValueHistory.ColFronzen = 0;
            columnInfo1.CheckBoxFields = ((System.Collections.Generic.List<int>)(resources.GetObject("columnInfo1.CheckBoxFields")));
            columnInfo1.ComboFields = ((System.Collections.Generic.List<int>)(resources.GetObject("columnInfo1.ComboFields")));
            columnInfo1.DefaultValue = ((System.Collections.Generic.Dictionary<int, string>)(resources.GetObject("columnInfo1.DefaultValue")));
            columnInfo1.KeyFields = ((System.Collections.ArrayList)(resources.GetObject("columnInfo1.KeyFields")));
            columnInfo1.MandatoryFields = ((System.Collections.ArrayList)(resources.GetObject("columnInfo1.MandatoryFields")));
            columnInfo1.SaveTableInfo = ((System.Collections.SortedList)(resources.GetObject("columnInfo1.SaveTableInfo")));
            columnInfo1.UniqueFields = ((System.Collections.ArrayList)(resources.GetObject("columnInfo1.UniqueFields")));
            this.bsprValueHistory.columnInformation = columnInfo1;
            this.bsprValueHistory.ComboEnable = true;
            this.bsprValueHistory.DataAutoHeadings = false;
            this.bsprValueHistory.DataSet = null;
            this.bsprValueHistory.DataSource_V2 = null;
            this.bsprValueHistory.DateToDateTimeFormat = false;
            this.bsprValueHistory.DefaultDeleteValue = true;
            this.bsprValueHistory.DeleteFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Strikeout, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bsprValueHistory.DeleteFontColor = System.Drawing.Color.Gray;
            this.bsprValueHistory.DisplayColumnHeader = true;
            this.bsprValueHistory.DisplayRowHeader = true;
            this.bsprValueHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bsprValueHistory.EditModeReplace = true;
            this.bsprValueHistory.FilterVisible = false;
            this.bsprValueHistory.HeadHeight = -1F;
            this.bsprValueHistory.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.bsprValueHistory.IsCellCopy = true;
            this.bsprValueHistory.IsEditComboListItem = false;
            this.bsprValueHistory.IsMultiLanguage = true;
            this.bsprValueHistory.IsReport = false;
            this.bsprValueHistory.Key = "";
            this.bsprValueHistory.Location = new System.Drawing.Point(0, 27);
            this.bsprValueHistory.ModifyFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bsprValueHistory.ModifyFontColor = System.Drawing.Color.Red;
            this.bsprValueHistory.Name = "bsprValueHistory";
            this.bsprValueHistory.RowFronzen = 0;
            this.bsprValueHistory.RowInsertType = BISTel.PeakPerformance.Client.BISTelControl.InsertType.Current;
            this.bsprValueHistory.ScrollBarTrackPolicy = FarPoint.Win.Spread.ScrollBarTrackPolicy.Both;
            this.bsprValueHistory.ScrollTipPolicy = FarPoint.Win.Spread.ScrollTipPolicy.Both;
            this.bsprValueHistory.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.bsprValueHistory_Sheet1});
            this.bsprValueHistory.Size = new System.Drawing.Size(979, 446);
            this.bsprValueHistory.Skin = FarPoint.Win.Spread.DefaultSpreadSkins.Default;
            this.bsprValueHistory.StyleID = null;
            this.bsprValueHistory.TabIndex = 0;
            this.bsprValueHistory.TabStripPolicy = FarPoint.Win.Spread.TabStripPolicy.Never;
            tipAppearance1.BackColor = System.Drawing.SystemColors.Info;
            tipAppearance1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            tipAppearance1.ForeColor = System.Drawing.SystemColors.InfoText;
            this.bsprValueHistory.TextTipAppearance = tipAppearance1;
            this.bsprValueHistory.UseAutoSort = false;
            this.bsprValueHistory.UseCheckAll = false;
            this.bsprValueHistory.UseCommandIcon = false;
            this.bsprValueHistory.UseFilter = false;
            this.bsprValueHistory.UseGeneralContextMenu = true;
            this.bsprValueHistory.UseHeadColor = false;
            this.bsprValueHistory.UseMultiCheck = true;
            this.bsprValueHistory.UseOriginalEvent = false;
            this.bsprValueHistory.UseSpreadEdit = true;
            this.bsprValueHistory.UseStatusColor = false;
            this.bsprValueHistory.UseWidthMemory = true;
            this.bsprValueHistory.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.bsprValueHistory.WhenDeleteUseModify = false;
            bsprValueHistory_InputMapWhenFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bsprValueHistory_InputMapWhenFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Back, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ClearCell);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke('='), FarPoint.Win.Spread.SpreadActions.StartEditingFormula);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.C, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCopy);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.V, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardPasteAll);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.X, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCut);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Insert, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCopy);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Delete, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCut);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Insert, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardPasteAll);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectRow);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Z, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.Undo);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Y, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.Redo);
            bsprValueHistory_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Delete, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ClearSelectedCellsData);
            this.bsprValueHistory.SetInputMap(FarPoint.Win.Spread.InputMapMode.WhenFocused, FarPoint.Win.Spread.OperationMode.Normal, bsprValueHistory_InputMapWhenFocusedNormal);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousRow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnVisual);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnVisual);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousRow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextRow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousColumnVisual);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextColumnVisual);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousRow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnVisual);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnVisual);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousRow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextRow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousColumnVisual);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextColumnVisual);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousPageOfRows);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextPageOfRows);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousPageOfColumns);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextPageOfColumns);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousPageOfRows);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextPageOfRows);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousPageOfColumns);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextPageOfColumns);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToFirstColumn);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToLastColumn);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToFirstCell);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToLastCell);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToFirstColumn);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToLastColumn);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToFirstCell);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToLastCell);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectColumn);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectSheet);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Escape, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.CancelEditing);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StopEditing);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.CSEStopEditing);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Tab, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnWrap);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Tab, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnWrap);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Oemplus, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.AutoSum);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F3, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.DateTimeNow);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ComboShowList);
            bsprValueHistory_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ComboShowList);
            this.bsprValueHistory.SetInputMap(FarPoint.Win.Spread.InputMapMode.WhenAncestorOfFocused, FarPoint.Win.Spread.OperationMode.Normal, bsprValueHistory_InputMapWhenAncestorOfFocusedNormal);
            // 
            // bsprValueHistory_Sheet1
            // 
            this.bsprValueHistory_Sheet1.Reset();
            this.bsprValueHistory_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.bsprValueHistory_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.bsprValueHistory_Sheet1.ActiveSkin = FarPoint.Win.Spread.DefaultSkins.Default;
            this.bsprValueHistory_Sheet1.AutoGenerateColumns = false;
            this.bsprValueHistory_Sheet1.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.DataAutoHeadings = false;
            this.bsprValueHistory_Sheet1.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.bsprValueHistory_Sheet1.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.RowHeader.Columns.Default.Resizable = false;
            this.bsprValueHistory_Sheet1.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.bsprValueHistory_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.bcbOption);
            this.panel1.Controls.Add(this.blblbullet01);
            this.panel1.Controls.Add(this.blblParam);
            this.panel1.Controls.Add(this.bcboParamColumn);
            this.panel1.Controls.Add(this.bbtnlValueHistory);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(979, 27);
            this.panel1.TabIndex = 2;
            // 
            // bcbOption
            // 
            this.bcbOption.BssClass = "";
            this.bcbOption.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bcbOption.IsMultiLanguage = true;
            this.bcbOption.Key = "";
            this.bcbOption.Location = new System.Drawing.Point(520, 2);
            this.bcbOption.Name = "bcbOption";
            this.bcbOption.Size = new System.Drawing.Size(164, 22);
            this.bcbOption.TabIndex = 11;
            this.bcbOption.Text = "Null -> Previous value";
            this.bcbOption.UseVisualStyleBackColor = true;
            this.bcbOption.Visible = false;
            this.bcbOption.CheckedChanged += new System.EventHandler(this.bcbOption_CheckedChanged);
            // 
            // blblbullet01
            // 
            this.blblbullet01.BackColor = System.Drawing.Color.Transparent;
            this.blblbullet01.BssClass = "";
            this.blblbullet01.CustomTextAlign = "";
            this.blblbullet01.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblbullet01.ForeColor = System.Drawing.Color.Black;
            this.blblbullet01.Image = global::BISTel.eFDC.Page.Properties.Resources.bullet_01;
            this.blblbullet01.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.blblbullet01.IsMultiLanguage = true;
            this.blblbullet01.Key = "";
            this.blblbullet01.Location = new System.Drawing.Point(3, 4);
            this.blblbullet01.Name = "blblbullet01";
            this.blblbullet01.Size = new System.Drawing.Size(12, 18);
            this.blblbullet01.TabIndex = 10;
            // 
            // blblParam
            // 
            this.blblParam.BackColor = System.Drawing.Color.Transparent;
            this.blblParam.BssClass = "";
            this.blblParam.CustomTextAlign = "";
            this.blblParam.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.blblParam.ForeColor = System.Drawing.Color.Black;
            this.blblParam.IsMultiLanguage = true;
            this.blblParam.Key = "";
            this.blblParam.Location = new System.Drawing.Point(21, 3);
            this.blblParam.Name = "blblParam";
            this.blblParam.Size = new System.Drawing.Size(66, 18);
            this.blblParam.TabIndex = 9;
            this.blblParam.Text = "Parameter";
            this.blblParam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bcboParamColumn
            // 
            this.bcboParamColumn.AutoDropDownWidth = true;
            this.bcboParamColumn.BssClass = "";
            this.bcboParamColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bcboParamColumn.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bcboParamColumn.FormattingEnabled = true;
            this.bcboParamColumn.IsMultiLanguage = true;
            this.bcboParamColumn.Key = "";
            this.bcboParamColumn.Location = new System.Drawing.Point(94, 4);
            this.bcboParamColumn.Name = "bcboParamColumn";
            this.bcboParamColumn.Size = new System.Drawing.Size(399, 21);
            this.bcboParamColumn.TabIndex = 2;
            // 
            // bbtnlValueHistory
            // 
            this.bbtnlValueHistory.BssClass = "";
            this.bbtnlValueHistory.ButtonHorizontalSpacing = 1;
            this.bbtnlValueHistory.ButtonMouseOverStyle = System.Windows.Forms.ButtonState.Normal;
            this.bbtnlValueHistory.Dock = System.Windows.Forms.DockStyle.Right;
            this.bbtnlValueHistory.HorizontalMarginSpacing = 5;
            this.bbtnlValueHistory.IsCondition = false;
            this.bbtnlValueHistory.Location = new System.Drawing.Point(880, 0);
            this.bbtnlValueHistory.MarginSpace = 5;
            this.bbtnlValueHistory.Name = "bbtnlValueHistory";
            this.bbtnlValueHistory.Size = new System.Drawing.Size(99, 27);
            this.bbtnlValueHistory.TabIndex = 1;
            // 
            // btctrlTraceDataChart
            // 
            this.btctrlTraceDataChart.BackColor = System.Drawing.Color.White;
            this.btctrlTraceDataChart.Controls.Add(this.lotHistoryViewUC);
            this.btctrlTraceDataChart.Location = new System.Drawing.Point(4, 26);
            this.btctrlTraceDataChart.Name = "btctrlTraceDataChart";
            this.btctrlTraceDataChart.Padding = new System.Windows.Forms.Padding(3);
            this.btctrlTraceDataChart.Size = new System.Drawing.Size(979, 473);
            this.btctrlTraceDataChart.TabIndex = 1;
            this.btctrlTraceDataChart.Text = "Trace Data Chart      ";
            // 
            // lotHistoryViewUC
            // 
            this.lotHistoryViewUC.ApplicationName = "";
            this.lotHistoryViewUC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.lotHistoryViewUC.BackColorHtml = "#DCDCDC";
            this.lotHistoryViewUC.BssClass = null;
            this.lotHistoryViewUC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lotHistoryViewUC.DonotCloseProgress = false;
            this.lotHistoryViewUC.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lotHistoryViewUC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lotHistoryViewUC.ForeColorHtml = "#000000";
            this.lotHistoryViewUC.FunctionName = "";
            this.lotHistoryViewUC.IsAlarmTracePopup = true;
            this.lotHistoryViewUC.IsDrawTraceDataBySummary = false;
            this.lotHistoryViewUC.IsTempHistory = false;
            this.lotHistoryViewUC.Location = new System.Drawing.Point(3, 3);
            this.lotHistoryViewUC.LotInfo = null;
            this.lotHistoryViewUC.Name = "lotHistoryViewUC";
            this.lotHistoryViewUC.SearchCondition = ((BISTel.PeakPerformance.Client.CommonLibrary.LinkedList)(resources.GetObject("lotHistoryViewUC.SearchCondition")));
            this.lotHistoryViewUC.SelectedLotData = null;
            this.lotHistoryViewUC.sessionData = null;
            this.lotHistoryViewUC.ShowTraceDataButton = true;
            this.lotHistoryViewUC.Size = new System.Drawing.Size(973, 467);
            this.lotHistoryViewUC.StrKeyforSearch = "";
            this.lotHistoryViewUC.TabIndex = 0;
            this.lotHistoryViewUC.Title = null;
            this.lotHistoryViewUC.URL = "";
            // 
            // LotHistoryViewPUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColorHtml = "#FFFFFF";
            this.Controls.Add(this.pnl_Base);
            this.Name = "LotHistoryViewPUC";
            this.Size = new System.Drawing.Size(987, 503);
            this.pnl_Base.ResumeLayout(false);
            this.btctlMain.ResumeLayout(false);
            this.btctrlLotList.ResumeLayout(false);
            this.bapnlLotList.ResumeLayout(false);
            this.btctrlValueHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bsprValueHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsprValueHistory_Sheet1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.btctrlTraceDataChart.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private BISTel.eFDC.Page.Common.LotListControlUC lotListControl;
        private BISTel.PeakPerformance.Client.BISTelControl.BButtonList bbtnListLot;
        private BISTel.PeakPerformance.Client.BISTelControl.BTabControl btctlMain;
        private System.Windows.Forms.TabPage btctrlLotList;
        private System.Windows.Forms.TabPage btctrlTraceDataChart;
        private BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel bapnlLotList;
        private LotHistoryViewUC lotHistoryViewUC;
        private System.Windows.Forms.TabPage btctrlValueHistory;
        private FarPoint.Win.Spread.SheetView bsprValueHistory_Sheet1;
        private BISTel.PeakPerformance.Client.BISTelControl.BSpread bsprValueHistory;
        private BISTel.PeakPerformance.Client.BISTelControl.BButtonList bbtnlValueHistory;
        private System.Windows.Forms.Panel panel1;
        private BISTel.PeakPerformance.Client.BISTelControl.BComboBox bcboParamColumn;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblbullet01;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblParam;
        private BISTel.PeakPerformance.Client.BISTelControl.BCheckBox bcbOption;
    }
}
