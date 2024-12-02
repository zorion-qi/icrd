namespace BISTel.eSPC.Custom.Page.Common.Popup
{
    partial class LotSeriesGroupingPopup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LotSeriesGroupingPopup));
            BISTel.PeakPerformance.Client.BISTelControl.ColumnInfo columnInfo1 = new BISTel.PeakPerformance.Client.BISTelControl.ColumnInfo();
            FarPoint.Win.Spread.TipAppearance tipAppearance1 = new FarPoint.Win.Spread.TipAppearance();
            FarPoint.Win.Spread.InputMap bspr_SeriesGrouping_InputMapWhenFocusedNormal;
            FarPoint.Win.Spread.InputMap bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal;
            this.pnl_Button = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.blblbullet03 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bckbFitYN = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.blblColCount = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.btn_Draw = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.nudColCount = new System.Windows.Forms.NumericUpDown();
            this.bnt_Cancel = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.pnl_Spread = new System.Windows.Forms.Panel();
            this.bspr_SeriesGrouping = new BISTel.PeakPerformance.Client.BISTelControl.BSpread();
            this.bspr_SeriesGrouping1_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.pnl_Sort = new System.Windows.Forms.Panel();
            this.bckbAutoBottomAxis = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.cb_STEP_ID = new System.Windows.Forms.CheckBox();
            this.cb_Param_Name = new System.Windows.Forms.CheckBox();
            this.cb_SLOT_ID = new System.Windows.Forms.CheckBox();
            this.cb_LOT_ID = new System.Windows.Forms.CheckBox();
            this.cb_RECIPE_ID = new System.Windows.Forms.CheckBox();
            this.cb_MODULE_ID = new System.Windows.Forms.CheckBox();
            bspr_SeriesGrouping_InputMapWhenFocusedNormal = new FarPoint.Win.Spread.InputMap();
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent = new FarPoint.Win.Spread.InputMap();
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal = new FarPoint.Win.Spread.InputMap();
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent = new FarPoint.Win.Spread.InputMap();
            this.pnlContentsArea.SuspendLayout();
            this.pnl_Button.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudColCount)).BeginInit();
            this.pnl_Spread.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bspr_SeriesGrouping)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bspr_SeriesGrouping1_Sheet1)).BeginInit();
            this.pnl_Sort.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContentsArea
            // 
            this.pnlContentsArea.Controls.Add(this.pnl_Spread);
            this.pnlContentsArea.Controls.Add(this.pnl_Button);
            resources.ApplyResources(this.pnlContentsArea, "pnlContentsArea");
            // 
            // pnl_Button
            // 
            this.pnl_Button.Controls.Add(this.panel6);
            resources.ApplyResources(this.pnl_Button, "pnl_Button");
            this.pnl_Button.Name = "pnl_Button";
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.blblbullet03);
            this.panel6.Controls.Add(this.bckbFitYN);
            this.panel6.Controls.Add(this.blblColCount);
            this.panel6.Controls.Add(this.btn_Draw);
            this.panel6.Controls.Add(this.nudColCount);
            this.panel6.Controls.Add(this.bnt_Cancel);
            resources.ApplyResources(this.panel6, "panel6");
            this.panel6.Name = "panel6";
            // 
            // blblbullet03
            // 
            this.blblbullet03.BackColor = System.Drawing.Color.Transparent;
            this.blblbullet03.BssClass = "";
            this.blblbullet03.CustomTextAlign = "";
            resources.ApplyResources(this.blblbullet03, "blblbullet03");
            this.blblbullet03.ForeColor = System.Drawing.Color.Black;
            this.blblbullet03.IsMultiLanguage = true;
            this.blblbullet03.Key = "";
            this.blblbullet03.Name = "blblbullet03";
            // 
            // bckbFitYN
            // 
            this.bckbFitYN.BssClass = "";
            resources.ApplyResources(this.bckbFitYN, "bckbFitYN");
            this.bckbFitYN.IsMultiLanguage = true;
            this.bckbFitYN.Key = "";
            this.bckbFitYN.Name = "bckbFitYN";
            this.bckbFitYN.UseVisualStyleBackColor = true;
            // 
            // blblColCount
            // 
            this.blblColCount.BssClass = "";
            this.blblColCount.CustomTextAlign = "";
            this.blblColCount.IsMultiLanguage = true;
            this.blblColCount.Key = "";
            resources.ApplyResources(this.blblColCount, "blblColCount");
            this.blblColCount.Name = "blblColCount";
            // 
            // btn_Draw
            // 
            this.btn_Draw.AutoButtonSize = false;
            resources.ApplyResources(this.btn_Draw, "btn_Draw");
            this.btn_Draw.BssClass = "ConditionButton";
            this.btn_Draw.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.btn_Draw.IsMultiLanguage = true;
            this.btn_Draw.Key = "";
            this.btn_Draw.Name = "btn_Draw";
            this.btn_Draw.TabStop = false;
            this.btn_Draw.ToolTipText = "";
            this.btn_Draw.UseVisualStyleBackColor = true;
            this.btn_Draw.Click += new System.EventHandler(this.btn_Draw_Click);
            // 
            // nudColCount
            // 
            resources.ApplyResources(this.nudColCount, "nudColCount");
            this.nudColCount.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudColCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudColCount.Name = "nudColCount";
            this.nudColCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // bnt_Cancel
            // 
            this.bnt_Cancel.AutoButtonSize = false;
            resources.ApplyResources(this.bnt_Cancel, "bnt_Cancel");
            this.bnt_Cancel.BssClass = "ConditionButton";
            this.bnt_Cancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bnt_Cancel.IsMultiLanguage = false;
            this.bnt_Cancel.Key = "";
            this.bnt_Cancel.Name = "bnt_Cancel";
            this.bnt_Cancel.TabStop = false;
            this.bnt_Cancel.ToolTipText = "";
            this.bnt_Cancel.UseVisualStyleBackColor = true;
            this.bnt_Cancel.Click += new System.EventHandler(this.bnt_Cancel_Click);
            // 
            // pnl_Spread
            // 
            this.pnl_Spread.Controls.Add(this.bspr_SeriesGrouping);
            this.pnl_Spread.Controls.Add(this.pnl_Sort);
            resources.ApplyResources(this.pnl_Spread, "pnl_Spread");
            this.pnl_Spread.Name = "pnl_Spread";
            // 
            // bspr_SeriesGrouping
            // 
            resources.ApplyResources(this.bspr_SeriesGrouping, "bspr_SeriesGrouping");
            this.bspr_SeriesGrouping.AddFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bspr_SeriesGrouping.AddFontColor = System.Drawing.Color.Blue;
            this.bspr_SeriesGrouping.AddtionalCodeList = ((System.Collections.SortedList)(resources.GetObject("bspr_SeriesGrouping.AddtionalCodeList")));
            this.bspr_SeriesGrouping.AllowNewRow = true;
            this.bspr_SeriesGrouping.AutoClipboard = false;
            this.bspr_SeriesGrouping.AutoGenerateColumns = false;
            this.bspr_SeriesGrouping.BssClass = "";
            this.bspr_SeriesGrouping.ClickPos = new System.Drawing.Point(0, 0);
            this.bspr_SeriesGrouping.ColFronzen = 0;
            columnInfo1.CheckBoxFields = null;
            columnInfo1.ComboFields = null;
            columnInfo1.DefaultValue = null;
            columnInfo1.KeyFields = ((System.Collections.ArrayList)(resources.GetObject("columnInfo1.KeyFields")));
            columnInfo1.MandatoryFields = ((System.Collections.ArrayList)(resources.GetObject("columnInfo1.MandatoryFields")));
            columnInfo1.SaveTableInfo = null;
            columnInfo1.UniqueFields = ((System.Collections.ArrayList)(resources.GetObject("columnInfo1.UniqueFields")));
            this.bspr_SeriesGrouping.columnInformation = columnInfo1;
            this.bspr_SeriesGrouping.ColumnSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.Never;
            this.bspr_SeriesGrouping.ComboEnable = true;
            this.bspr_SeriesGrouping.DataAutoHeadings = false;
            this.bspr_SeriesGrouping.DataSet = null;
            this.bspr_SeriesGrouping.DataSource_V2 = null;
            this.bspr_SeriesGrouping.DateToDateTimeFormat = false;
            this.bspr_SeriesGrouping.DefaultDeleteValue = true;
            this.bspr_SeriesGrouping.DeleteFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Strikeout, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bspr_SeriesGrouping.DeleteFontColor = System.Drawing.Color.Gray;
            this.bspr_SeriesGrouping.DisplayColumnHeader = true;
            this.bspr_SeriesGrouping.DisplayRowHeader = true;
            this.bspr_SeriesGrouping.EditModeReplace = true;
            this.bspr_SeriesGrouping.FilterVisible = false;
            this.bspr_SeriesGrouping.HeadHeight = -1F;
            this.bspr_SeriesGrouping.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.bspr_SeriesGrouping.IsCellCopy = false;
            this.bspr_SeriesGrouping.IsEditComboListItem = false;
            this.bspr_SeriesGrouping.IsMultiLanguage = false;
            this.bspr_SeriesGrouping.IsReport = false;
            this.bspr_SeriesGrouping.Key = "";
            this.bspr_SeriesGrouping.ModifyFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bspr_SeriesGrouping.ModifyFontColor = System.Drawing.Color.Red;
            this.bspr_SeriesGrouping.Name = "bspr_SeriesGrouping";
            this.bspr_SeriesGrouping.RowFronzen = 0;
            this.bspr_SeriesGrouping.RowInsertType = BISTel.PeakPerformance.Client.BISTelControl.InsertType.Current;
            this.bspr_SeriesGrouping.RowSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.Never;
            this.bspr_SeriesGrouping.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.bspr_SeriesGrouping1_Sheet1});
            this.bspr_SeriesGrouping.Skin = FarPoint.Win.Spread.DefaultSpreadSkins.Default;
            this.bspr_SeriesGrouping.StyleID = null;
            tipAppearance1.BackColor = System.Drawing.SystemColors.Info;
            tipAppearance1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            tipAppearance1.ForeColor = System.Drawing.SystemColors.InfoText;
            this.bspr_SeriesGrouping.TextTipAppearance = tipAppearance1;
            this.bspr_SeriesGrouping.UseCheckAll = false;
            this.bspr_SeriesGrouping.UseCommandIcon = false;
            this.bspr_SeriesGrouping.UseFilter = false;
            this.bspr_SeriesGrouping.UseGeneralContextMenu = true;
            this.bspr_SeriesGrouping.UseHeadColor = false;
            this.bspr_SeriesGrouping.UseMultiCheck = true;
            this.bspr_SeriesGrouping.UseOriginalEvent = false;
            this.bspr_SeriesGrouping.UseSpreadEdit = true;
            this.bspr_SeriesGrouping.UseStatusColor = false;
            this.bspr_SeriesGrouping.UseWidthMemory = true;
            this.bspr_SeriesGrouping.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.bspr_SeriesGrouping.WhenDeleteUseModify = false;
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Back, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke('='), FarPoint.Win.Spread.SpreadActions.StartEditingFormula);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.C, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCopy);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.V, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardPasteAll);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.X, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCut);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Insert, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCopy);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Delete, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCut);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Insert, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardPasteAll);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F4, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ShowSubEditor);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectRow);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Z, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.Undo);
            bspr_SeriesGrouping_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Y, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.Redo);
            this.bspr_SeriesGrouping.SetInputMap(FarPoint.Win.Spread.InputMapMode.WhenFocused, FarPoint.Win.Spread.OperationMode.Normal, bspr_SeriesGrouping_InputMapWhenFocusedNormal);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousRow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnVisual);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnVisual);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousRow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextRow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousColumnVisual);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextColumnVisual);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousRow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnVisual);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnVisual);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousRow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextRow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousColumnVisual);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextColumnVisual);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousPageOfRows);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextPageOfRows);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousPageOfColumns);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextPageOfColumns);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousPageOfRows);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextPageOfRows);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousPageOfColumns);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextPageOfColumns);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToFirstColumn);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToLastColumn);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToFirstCell);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToLastCell);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToFirstColumn);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToLastColumn);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToFirstCell);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToLastCell);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectColumn);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectSheet);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Escape, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.CancelEditing);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StopEditing);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.CSEStopEditing);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Tab, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnWrap);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Tab, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnWrap);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ClearCell);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Oemplus, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.AutoSum);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F3, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.DateTimeNow);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F4, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ShowSubEditor);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ComboShowList);
            bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ComboShowList);
            this.bspr_SeriesGrouping.SetInputMap(FarPoint.Win.Spread.InputMapMode.WhenAncestorOfFocused, FarPoint.Win.Spread.OperationMode.Normal, bspr_SeriesGrouping_InputMapWhenAncestorOfFocusedNormal);
            // 
            // bspr_SeriesGrouping1_Sheet1
            // 
            this.bspr_SeriesGrouping1_Sheet1.Reset();
            this.bspr_SeriesGrouping1_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.bspr_SeriesGrouping1_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.bspr_SeriesGrouping1_Sheet1.ActiveSkin = FarPoint.Win.Spread.DefaultSkins.Default;
            this.bspr_SeriesGrouping1_Sheet1.AutoGenerateColumns = false;
            this.bspr_SeriesGrouping1_Sheet1.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.DataAutoHeadings = false;
            this.bspr_SeriesGrouping1_Sheet1.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.bspr_SeriesGrouping1_Sheet1.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.RowHeader.Columns.Default.Resizable = false;
            this.bspr_SeriesGrouping1_Sheet1.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.bspr_SeriesGrouping1_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // pnl_Sort
            // 
            this.pnl_Sort.Controls.Add(this.bckbAutoBottomAxis);
            this.pnl_Sort.Controls.Add(this.cb_STEP_ID);
            this.pnl_Sort.Controls.Add(this.cb_Param_Name);
            this.pnl_Sort.Controls.Add(this.cb_SLOT_ID);
            this.pnl_Sort.Controls.Add(this.cb_LOT_ID);
            this.pnl_Sort.Controls.Add(this.cb_RECIPE_ID);
            this.pnl_Sort.Controls.Add(this.cb_MODULE_ID);
            resources.ApplyResources(this.pnl_Sort, "pnl_Sort");
            this.pnl_Sort.Name = "pnl_Sort";
            // 
            // bckbAutoBottomAxis
            // 
            this.bckbAutoBottomAxis.BssClass = "";
            this.bckbAutoBottomAxis.Checked = true;
            this.bckbAutoBottomAxis.CheckState = System.Windows.Forms.CheckState.Checked;
            resources.ApplyResources(this.bckbAutoBottomAxis, "bckbAutoBottomAxis");
            this.bckbAutoBottomAxis.IsMultiLanguage = true;
            this.bckbAutoBottomAxis.Key = "";
            this.bckbAutoBottomAxis.Name = "bckbAutoBottomAxis";
            this.bckbAutoBottomAxis.UseVisualStyleBackColor = true;
            // 
            // cb_STEP_ID
            // 
            resources.ApplyResources(this.cb_STEP_ID, "cb_STEP_ID");
            this.cb_STEP_ID.Name = "cb_STEP_ID";
            this.cb_STEP_ID.UseVisualStyleBackColor = true;
            this.cb_STEP_ID.CheckedChanged += new System.EventHandler(this.cb_STEP_ID_CheckedChanged);
            // 
            // cb_Param_Name
            // 
            resources.ApplyResources(this.cb_Param_Name, "cb_Param_Name");
            this.cb_Param_Name.Name = "cb_Param_Name";
            this.cb_Param_Name.UseVisualStyleBackColor = true;
            this.cb_Param_Name.CheckedChanged += new System.EventHandler(this.cb_Param_Name_CheckedChanged);
            // 
            // cb_SLOT_ID
            // 
            resources.ApplyResources(this.cb_SLOT_ID, "cb_SLOT_ID");
            this.cb_SLOT_ID.Name = "cb_SLOT_ID";
            this.cb_SLOT_ID.UseVisualStyleBackColor = true;
            this.cb_SLOT_ID.CheckedChanged += new System.EventHandler(this.cb_SLOT_ID_CheckedChanged);
            // 
            // cb_LOT_ID
            // 
            resources.ApplyResources(this.cb_LOT_ID, "cb_LOT_ID");
            this.cb_LOT_ID.Name = "cb_LOT_ID";
            this.cb_LOT_ID.UseVisualStyleBackColor = true;
            this.cb_LOT_ID.CheckedChanged += new System.EventHandler(this.cb_LOT_ID_CheckedChanged);
            // 
            // cb_RECIPE_ID
            // 
            resources.ApplyResources(this.cb_RECIPE_ID, "cb_RECIPE_ID");
            this.cb_RECIPE_ID.Name = "cb_RECIPE_ID";
            this.cb_RECIPE_ID.UseVisualStyleBackColor = true;
            this.cb_RECIPE_ID.CheckedChanged += new System.EventHandler(this.cb_RECIPE_ID_CheckedChanged);
            // 
            // cb_MODULE_ID
            // 
            resources.ApplyResources(this.cb_MODULE_ID, "cb_MODULE_ID");
            this.cb_MODULE_ID.Name = "cb_MODULE_ID";
            this.cb_MODULE_ID.UseVisualStyleBackColor = true;
            this.cb_MODULE_ID.CheckedChanged += new System.EventHandler(this.cb_MODULE_ID_CheckedChanged);
            // 
            // SeriesGroupingPopup
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ContentsAreaMinHeight = 360;
            this.ContentsAreaMinWidth = 1000;
            this.Name = "SeriesGroupingPopup";
            this.Resizable = true;
            this.Title = "Series Grouping";
            this.pnlContentsArea.ResumeLayout(false);
            this.pnl_Button.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudColCount)).EndInit();
            this.pnl_Spread.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bspr_SeriesGrouping)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bspr_SeriesGrouping1_Sheet1)).EndInit();
            this.pnl_Sort.ResumeLayout(false);
            this.pnl_Sort.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Button;
        private System.Windows.Forms.Panel pnl_Spread;
        private BISTel.PeakPerformance.Client.BISTelControl.BSpread bspr_SeriesGrouping;
        private FarPoint.Win.Spread.SheetView bspr_SeriesGrouping1_Sheet1;
        private System.Windows.Forms.Panel pnl_Sort;
        private System.Windows.Forms.CheckBox cb_STEP_ID;
        private System.Windows.Forms.CheckBox cb_SLOT_ID;
        private System.Windows.Forms.CheckBox cb_LOT_ID;
        private System.Windows.Forms.CheckBox cb_RECIPE_ID;
        private System.Windows.Forms.CheckBox cb_MODULE_ID;
        private System.Windows.Forms.CheckBox cb_Param_Name;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton btn_Draw;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bnt_Cancel;
        private System.Windows.Forms.Panel panel6;
        private BISTel.PeakPerformance.Client.BISTelControl.BCheckBox bckbAutoBottomAxis;
        private System.Windows.Forms.NumericUpDown nudColCount;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel blblColCount;
        private PeakPerformance.Client.BISTelControl.BCheckBox bckbFitYN;
        private PeakPerformance.Client.BISTelControl.BLabel blblbullet03;
    }
}