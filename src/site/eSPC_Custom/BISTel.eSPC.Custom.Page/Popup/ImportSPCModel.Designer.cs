
namespace BISTel.eSPC.Custom.Page.Popup
{
    partial class ImportSPCModel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportSPCModel));
            BISTel.PeakPerformance.Client.BISTelControl.ColumnInfo columnInfo1 = new BISTel.PeakPerformance.Client.BISTelControl.ColumnInfo();
            FarPoint.Win.Spread.InputMap bSpreadData_InputMapWhenFocusedNormal;
            FarPoint.Win.Spread.InputMap bSpreadData_InputMapWhenAncestorOfFocusedNormal;
            this.bapButton = new BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.bbtnImport = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnCancel = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnEdit = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnValidate = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnOpen = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.labFootTips = new System.Windows.Forms.Label();
            this.bTitlePanel1 = new BISTel.PeakPerformance.Client.BISTelControl.BTitlePanel();
            this.pnlSpreadBase = new System.Windows.Forms.Panel();
            this.bSpreadData = new BISTel.PeakPerformance.Client.BISTelControl.BSpread();
            this.pnlCheckbox = new System.Windows.Forms.Panel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.checkBoxNew = new System.Windows.Forms.CheckBox();
            this.checkBoxModify = new System.Windows.Forms.CheckBox();
            this.checkBoxError = new System.Windows.Forms.CheckBox();
            this.checkBoxDuplicate = new System.Windows.Forms.CheckBox();
            this.bSpreadData_Sheet1 = new FarPoint.Win.Spread.SheetView();
            bSpreadData_InputMapWhenFocusedNormal = new FarPoint.Win.Spread.InputMap();
            bSpreadData_InputMapWhenAncestorOfFocusedNormal = new FarPoint.Win.Spread.InputMap();
            this.pnlContentsArea.SuspendLayout();
            this.bapButton.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.bTitlePanel1.SuspendLayout();
            this.pnlSpreadBase.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bSpreadData)).BeginInit();
            this.pnlCheckbox.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bSpreadData_Sheet1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlContentsArea
            // 
            this.pnlContentsArea.Controls.Add(this.bTitlePanel1);
            this.pnlContentsArea.Controls.Add(this.bapButton);
            this.pnlContentsArea.Size = new System.Drawing.Size(884, 601);
            // 
            // bapButton
            // 
            this.bapButton.BLabelAutoPadding = true;
            this.bapButton.BssClass = "";
            this.bapButton.Controls.Add(this.tableLayoutPanel1);
            this.bapButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bapButton.IsCondition = true;
            this.bapButton.Key = "";
            this.bapButton.Location = new System.Drawing.Point(3, 570);
            this.bapButton.Name = "bapButton";
            this.bapButton.Padding_Bottom = 5;
            this.bapButton.Padding_Left = 5;
            this.bapButton.Padding_Right = 5;
            this.bapButton.Padding_Top = 5;
            this.bapButton.Size = new System.Drawing.Size(878, 28);
            this.bapButton.Space = 5;
            this.bapButton.TabIndex = 0;
            this.bapButton.Title = "";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 7;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.bbtnImport, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.bbtnCancel, 6, 0);
            this.tableLayoutPanel1.Controls.Add(this.bbtnEdit, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.bbtnValidate, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.bbtnOpen, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.labFootTips, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(878, 28);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // bbtnImport
            // 
            this.bbtnImport.AutoButtonSize = false;
            this.bbtnImport.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnImport.BackgroundImage")));
            this.bbtnImport.BssClass = "ConditionButton";
            this.bbtnImport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bbtnImport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnImport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnImport.IsMultiLanguage = true;
            this.bbtnImport.Key = "";
            this.bbtnImport.Location = new System.Drawing.Point(658, 3);
            this.bbtnImport.Name = "bbtnImport";
            this.bbtnImport.Size = new System.Drawing.Size(103, 22);
            this.bbtnImport.TabIndex = 3;
            this.bbtnImport.Text = "Import";
            this.bbtnImport.ToolTipText = "";
            this.bbtnImport.UseVisualStyleBackColor = true;
            this.bbtnImport.Click += new System.EventHandler(this.bbtnImport_Click);
            // 
            // bbtnCancel
            // 
            this.bbtnCancel.AutoButtonSize = false;
            this.bbtnCancel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnCancel.BackgroundImage")));
            this.bbtnCancel.BssClass = "ConditionButton";
            this.bbtnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bbtnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnCancel.IsMultiLanguage = true;
            this.bbtnCancel.Key = "";
            this.bbtnCancel.Location = new System.Drawing.Point(767, 3);
            this.bbtnCancel.Name = "bbtnCancel";
            this.bbtnCancel.Size = new System.Drawing.Size(108, 22);
            this.bbtnCancel.TabIndex = 4;
            this.bbtnCancel.Text = "Cancel";
            this.bbtnCancel.ToolTipText = "";
            this.bbtnCancel.UseVisualStyleBackColor = true;
            this.bbtnCancel.Click += new System.EventHandler(this.bbtnCancel_Click);
            // 
            // bbtnEdit
            // 
            this.bbtnEdit.AutoButtonSize = false;
            this.bbtnEdit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnEdit.BackgroundImage")));
            this.bbtnEdit.BssClass = "ConditionButton";
            this.bbtnEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bbtnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnEdit.IsMultiLanguage = true;
            this.bbtnEdit.Key = "";
            this.bbtnEdit.Location = new System.Drawing.Point(549, 3);
            this.bbtnEdit.Name = "bbtnEdit";
            this.bbtnEdit.Size = new System.Drawing.Size(103, 22);
            this.bbtnEdit.TabIndex = 2;
            this.bbtnEdit.Text = "Edit";
            this.bbtnEdit.ToolTipText = "";
            this.bbtnEdit.UseVisualStyleBackColor = true;
            this.bbtnEdit.Click += new System.EventHandler(this.bbtnEdit_Click);
            // 
            // bbtnValidate
            // 
            this.bbtnValidate.AutoButtonSize = false;
            this.bbtnValidate.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnValidate.BackgroundImage")));
            this.bbtnValidate.BssClass = "ConditionButton";
            this.bbtnValidate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bbtnValidate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnValidate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnValidate.IsMultiLanguage = true;
            this.bbtnValidate.Key = "";
            this.bbtnValidate.Location = new System.Drawing.Point(440, 3);
            this.bbtnValidate.Name = "bbtnValidate";
            this.bbtnValidate.Size = new System.Drawing.Size(103, 22);
            this.bbtnValidate.TabIndex = 1;
            this.bbtnValidate.Text = "Validate";
            this.bbtnValidate.ToolTipText = "";
            this.bbtnValidate.UseVisualStyleBackColor = true;
            this.bbtnValidate.Click += new System.EventHandler(this.bbtnValidate_Click);
            // 
            // bbtnOpen
            // 
            this.bbtnOpen.AutoButtonSize = false;
            this.bbtnOpen.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnOpen.BackgroundImage")));
            this.bbtnOpen.BssClass = "ConditionButton";
            this.bbtnOpen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bbtnOpen.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnOpen.IsMultiLanguage = true;
            this.bbtnOpen.Key = "";
            this.bbtnOpen.Location = new System.Drawing.Point(331, 3);
            this.bbtnOpen.Name = "bbtnOpen";
            this.bbtnOpen.Size = new System.Drawing.Size(103, 22);
            this.bbtnOpen.TabIndex = 0;
            this.bbtnOpen.Text = "Open";
            this.bbtnOpen.ToolTipText = "";
            this.bbtnOpen.UseVisualStyleBackColor = true;
            this.bbtnOpen.Click += new System.EventHandler(this.bbtnOpen_Click);
            // 
            // labFootTips
            // 
            this.labFootTips.AutoSize = true;
            this.labFootTips.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labFootTips.ForeColor = System.Drawing.Color.Red;
            this.labFootTips.Location = new System.Drawing.Point(3, 12);
            this.labFootTips.Name = "labFootTips";
            this.labFootTips.Padding = new System.Windows.Forms.Padding(0, 0, 0, 3);
            this.labFootTips.Size = new System.Drawing.Size(213, 16);
            this.labFootTips.TabIndex = 5;
            this.labFootTips.Text = "请最多选择100条导入！";
            // 
            // bTitlePanel1
            // 
            this.bTitlePanel1.BssClass = "TitlePanel";
            this.bTitlePanel1.Controls.Add(this.pnlSpreadBase);
            this.bTitlePanel1.Controls.Add(this.pnlCheckbox);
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
            this.bTitlePanel1.Location = new System.Drawing.Point(3, 3);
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
            this.bTitlePanel1.Size = new System.Drawing.Size(878, 567);
            this.bTitlePanel1.TabIndex = 1;
            this.bTitlePanel1.Title = "Importing Data";
            this.bTitlePanel1.TitleColor = System.Drawing.Color.Black;
            this.bTitlePanel1.TitleFont = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.bTitlePanel1.TopPadding = 5;
            // 
            // pnlSpreadBase
            // 
            this.pnlSpreadBase.Controls.Add(this.bSpreadData);
            this.pnlSpreadBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSpreadBase.Location = new System.Drawing.Point(0, 54);
            this.pnlSpreadBase.Name = "pnlSpreadBase";
            this.pnlSpreadBase.Size = new System.Drawing.Size(878, 513);
            this.pnlSpreadBase.TabIndex = 6;
            // 
            // bSpreadData
            // 
            this.bSpreadData.AccessibleDescription = "";
            this.bSpreadData.AddFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bSpreadData.AddFontColor = System.Drawing.Color.Blue;
            this.bSpreadData.AddtionalCodeList = ((System.Collections.SortedList)(resources.GetObject("bSpreadData.AddtionalCodeList")));
            this.bSpreadData.AllowNewRow = true;
            this.bSpreadData.AutoGenerateColumns = false;
            this.bSpreadData.BssClass = "";
            this.bSpreadData.ClickPos = new System.Drawing.Point(0, 0);
            this.bSpreadData.ColFronzen = -1;
            columnInfo1.CheckBoxFields = ((System.Collections.Generic.List<int>)(resources.GetObject("columnInfo1.CheckBoxFields")));
            columnInfo1.ComboFields = ((System.Collections.Generic.List<int>)(resources.GetObject("columnInfo1.ComboFields")));
            columnInfo1.DefaultValue = ((System.Collections.Generic.Dictionary<int, string>)(resources.GetObject("columnInfo1.DefaultValue")));
            columnInfo1.KeyFields = ((System.Collections.ArrayList)(resources.GetObject("columnInfo1.KeyFields")));
            columnInfo1.MandatoryFields = ((System.Collections.ArrayList)(resources.GetObject("columnInfo1.MandatoryFields")));
            columnInfo1.SaveTableInfo = ((System.Collections.SortedList)(resources.GetObject("columnInfo1.SaveTableInfo")));
            columnInfo1.UniqueFields = ((System.Collections.ArrayList)(resources.GetObject("columnInfo1.UniqueFields")));
            this.bSpreadData.columnInformation = columnInfo1;
            this.bSpreadData.ComboEnable = true;
            this.bSpreadData.DataAutoHeadings = false;
            this.bSpreadData.DataSet = null;
            this.bSpreadData.DataSource_V2 = null;
            this.bSpreadData.DateToDateTimeFormat = false;
            this.bSpreadData.DefaultDeleteValue = true;
            this.bSpreadData.DeleteFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Strikeout, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bSpreadData.DeleteFontColor = System.Drawing.Color.Gray;
            this.bSpreadData.DisplayColumnHeader = false;
            this.bSpreadData.DisplayRowHeader = false;
            this.bSpreadData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bSpreadData.EditModeReplace = true;
            this.bSpreadData.FilterVisible = false;
            this.bSpreadData.Font = new System.Drawing.Font("宋体", 11F);
            this.bSpreadData.HeadHeight = -1F;
            this.bSpreadData.IsCellCopy = false;
            this.bSpreadData.IsEditComboListItem = false;
            this.bSpreadData.IsMultiLanguage = true;
            this.bSpreadData.IsReport = false;
            this.bSpreadData.Key = "";
            this.bSpreadData.Location = new System.Drawing.Point(0, 0);
            this.bSpreadData.ModifyFont = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, ((byte)(0)));
            this.bSpreadData.ModifyFontColor = System.Drawing.Color.Red;
            this.bSpreadData.Name = "bSpreadData";
            this.bSpreadData.RowFronzen = -1;
            this.bSpreadData.RowInsertType = BISTel.PeakPerformance.Client.BISTelControl.InsertType.Current;
            this.bSpreadData.SearchFilterKey = true;
            this.bSpreadData.Size = new System.Drawing.Size(878, 513);
            this.bSpreadData.Skin = FarPoint.Win.Spread.DefaultSpreadSkins.Default;
            this.bSpreadData.StyleID = null;
            this.bSpreadData.TabIndex = 0;
            this.bSpreadData.TabStripPolicy = FarPoint.Win.Spread.TabStripPolicy.Never;
            this.bSpreadData.UseCheckAll = false;
            this.bSpreadData.UseCommandIcon = false;
            this.bSpreadData.UseFilter = false;
            this.bSpreadData.UseGeneralContextMenu = true;
            this.bSpreadData.UseHeadColor = false;
            this.bSpreadData.UseMultiCheck = true;
            this.bSpreadData.UseOriginalEvent = false;
            this.bSpreadData.UseSpreadEdit = true;
            this.bSpreadData.UseStatusColor = false;
            this.bSpreadData.UseWidthMemory = true;
            this.bSpreadData.WhenDeleteUseModify = false;
            bSpreadData_InputMapWhenFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bSpreadData_InputMapWhenFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bSpreadData_InputMapWhenFocusedNormal.Parent = new FarPoint.Win.Spread.InputMap();
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Back, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ClearCell);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke('='), FarPoint.Win.Spread.SpreadActions.StartEditingFormula);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.C, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCopy);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.V, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardPasteAll);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.X, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCut);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Insert, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCopy);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Delete, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardCut);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Insert, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ClipboardPasteAll);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectRow);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Z, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.Undo);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Y, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.Redo);
            bSpreadData_InputMapWhenFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Delete, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.ClearSelectedCellsData);
            this.bSpreadData.SetInputMap(FarPoint.Win.Spread.InputMapMode.WhenFocused, FarPoint.Win.Spread.OperationMode.Normal, bSpreadData_InputMapWhenFocusedNormal);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent = new FarPoint.Win.Spread.InputMap();
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousRow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnVisual);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnVisual);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousRow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextRow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousColumnVisual);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextColumnVisual);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousRow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnVisual);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnVisual);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousRow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextRow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Left, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousColumnVisual);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Right, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextColumnVisual);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToPreviousPageOfRows);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextPageOfRows);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousPageOfColumns);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToNextPageOfColumns);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousPageOfRows);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextPageOfRows);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.PageUp, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToPreviousPageOfColumns);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Next, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToNextPageOfColumns);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToFirstColumn);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToLastColumn);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToFirstCell);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToLastCell);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToFirstColumn);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToLastColumn);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Home, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToFirstCell);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.End, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ExtendToLastCell);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectColumn);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Space, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.SelectSheet);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Escape, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.CancelEditing);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StopEditing);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Return, ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
                    | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.CSEStopEditing);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Tab, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextColumnWrap);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Tab, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.MoveToPreviousColumnWrap);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F2, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Oemplus, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.AutoSum);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.F3, System.Windows.Forms.Keys.None), FarPoint.Win.Spread.SpreadActions.DateTimeNow);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Down, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ComboShowList);
            bSpreadData_InputMapWhenAncestorOfFocusedNormal.Parent.Put(new FarPoint.Win.Spread.Keystroke(System.Windows.Forms.Keys.Up, ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.None)))), FarPoint.Win.Spread.SpreadActions.ComboShowList);
            this.bSpreadData.SetInputMap(FarPoint.Win.Spread.InputMapMode.WhenAncestorOfFocused, FarPoint.Win.Spread.OperationMode.Normal, bSpreadData_InputMapWhenAncestorOfFocusedNormal);
            // 
            // pnlCheckbox
            // 
            this.pnlCheckbox.Controls.Add(this.tableLayoutPanel2);
            this.pnlCheckbox.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCheckbox.Location = new System.Drawing.Point(0, 32);
            this.pnlCheckbox.Name = "pnlCheckbox";
            this.pnlCheckbox.Size = new System.Drawing.Size(878, 22);
            this.pnlCheckbox.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 8;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Controls.Add(this.checkBoxNew, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.checkBoxModify, 5, 0);
            this.tableLayoutPanel2.Controls.Add(this.checkBoxError, 6, 0);
            this.tableLayoutPanel2.Controls.Add(this.checkBoxDuplicate, 7, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(878, 22);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // checkBoxNew
            // 
            this.checkBoxNew.AutoSize = true;
            this.checkBoxNew.Checked = true;
            this.checkBoxNew.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxNew.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxNew.Location = new System.Drawing.Point(439, 3);
            this.checkBoxNew.Name = "checkBoxNew";
            this.checkBoxNew.Size = new System.Drawing.Size(103, 16);
            this.checkBoxNew.TabIndex = 0;
            this.checkBoxNew.Text = "New";
            this.checkBoxNew.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBoxNew.UseVisualStyleBackColor = true;
            this.checkBoxNew.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // checkBoxModify
            // 
            this.checkBoxModify.AutoSize = true;
            this.checkBoxModify.Checked = true;
            this.checkBoxModify.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxModify.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxModify.Location = new System.Drawing.Point(548, 3);
            this.checkBoxModify.Name = "checkBoxModify";
            this.checkBoxModify.Size = new System.Drawing.Size(103, 16);
            this.checkBoxModify.TabIndex = 1;
            this.checkBoxModify.Text = "Modify";
            this.checkBoxModify.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBoxModify.UseVisualStyleBackColor = true;
            this.checkBoxModify.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // checkBoxError
            // 
            this.checkBoxError.AutoSize = true;
            this.checkBoxError.Checked = true;
            this.checkBoxError.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxError.Location = new System.Drawing.Point(657, 3);
            this.checkBoxError.Name = "checkBoxError";
            this.checkBoxError.Size = new System.Drawing.Size(103, 16);
            this.checkBoxError.TabIndex = 2;
            this.checkBoxError.Text = "Error";
            this.checkBoxError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBoxError.UseVisualStyleBackColor = true;
            this.checkBoxError.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // checkBoxDuplicate
            // 
            this.checkBoxDuplicate.AutoSize = true;
            this.checkBoxDuplicate.Checked = true;
            this.checkBoxDuplicate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxDuplicate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBoxDuplicate.Location = new System.Drawing.Point(766, 3);
            this.checkBoxDuplicate.Name = "checkBoxDuplicate";
            this.checkBoxDuplicate.Size = new System.Drawing.Size(109, 16);
            this.checkBoxDuplicate.TabIndex = 3;
            this.checkBoxDuplicate.Text = "Duplicate";
            this.checkBoxDuplicate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBoxDuplicate.UseVisualStyleBackColor = true;
            this.checkBoxDuplicate.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // bSpreadData_Sheet1
            // 
            this.bSpreadData_Sheet1.Reset();
            this.bSpreadData_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.bSpreadData_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.bSpreadData_Sheet1.ActiveSkin = FarPoint.Win.Spread.DefaultSkins.Default;
            this.bSpreadData_Sheet1.AutoGenerateColumns = false;
            this.bSpreadData_Sheet1.ColumnFooter.Columns.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.ColumnFooter.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.ColumnFooter.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.ColumnFooter.DefaultStyle.Locked = false;
            this.bSpreadData_Sheet1.ColumnFooter.DefaultStyle.Parent = "ColumnHeaderDefaultEnhanced";
            this.bSpreadData_Sheet1.ColumnFooter.DefaultStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.ColumnFooter.Rows.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.ColumnFooterSheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.ColumnFooterSheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.ColumnFooterSheetCornerStyle.Locked = false;
            this.bSpreadData_Sheet1.ColumnFooterSheetCornerStyle.Parent = "CornerFooterDefaultEnhanced";
            this.bSpreadData_Sheet1.ColumnFooterSheetCornerStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.ColumnHeader.Columns.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.ColumnHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.ColumnHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.ColumnHeader.DefaultStyle.Locked = false;
            this.bSpreadData_Sheet1.ColumnHeader.DefaultStyle.Parent = "ColumnHeaderDefaultEnhanced";
            this.bSpreadData_Sheet1.ColumnHeader.DefaultStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.ColumnHeader.Rows.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.DataAutoHeadings = false;
            this.bSpreadData_Sheet1.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.DefaultStyle.Locked = false;
            this.bSpreadData_Sheet1.DefaultStyle.Parent = "DataAreaDefault";
            this.bSpreadData_Sheet1.DefaultStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.bSpreadData_Sheet1.FilterBar.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.FilterBar.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.FilterBar.DefaultStyle.Locked = false;
            this.bSpreadData_Sheet1.FilterBar.DefaultStyle.Parent = "FilterBarDefaultEnhanced";
            this.bSpreadData_Sheet1.FilterBar.DefaultStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.FilterBarHeaderStyle.BackColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.FilterBarHeaderStyle.ForeColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.FilterBarHeaderStyle.Locked = false;
            this.bSpreadData_Sheet1.FilterBarHeaderStyle.Parent = "RowHeaderDefaultEnhanced";
            this.bSpreadData_Sheet1.FilterBarHeaderStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.RowHeader.Columns.Default.Resizable = false;
            this.bSpreadData_Sheet1.RowHeader.Columns.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.RowHeader.Columns.Default.Width = -1F;
            this.bSpreadData_Sheet1.RowHeader.DefaultStyle.BackColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.RowHeader.DefaultStyle.ForeColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.RowHeader.DefaultStyle.Locked = false;
            this.bSpreadData_Sheet1.RowHeader.DefaultStyle.Parent = "RowHeaderDefaultEnhanced";
            this.bSpreadData_Sheet1.RowHeader.DefaultStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.RowHeader.Rows.Default.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.SheetCornerStyle.BackColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.SheetCornerStyle.ForeColor = System.Drawing.Color.Empty;
            this.bSpreadData_Sheet1.SheetCornerStyle.Locked = false;
            this.bSpreadData_Sheet1.SheetCornerStyle.Parent = "CornerDefaultEnhanced";
            this.bSpreadData_Sheet1.SheetCornerStyle.VerticalAlignment = FarPoint.Win.Spread.CellVerticalAlignment.Center;
            this.bSpreadData_Sheet1.SheetCornerStyle.VisualStyles = FarPoint.Win.VisualStyles.Auto;
            this.bSpreadData_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // ImportSPCModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(896, 634);
            this.ContentsAreaMinHeight = 595;
            this.ContentsAreaMinWidth = 878;
            this.Name = "ImportSPCModel";
            this.Resizable = true;
            this.Title = "ImportSPCModel";
            this.Shown += new System.EventHandler(this.Form_Shown);
            this.pnlContentsArea.ResumeLayout(false);
            this.bapButton.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.bTitlePanel1.ResumeLayout(false);
            this.bTitlePanel1.PerformLayout();
            this.pnlSpreadBase.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bSpreadData)).EndInit();
            this.pnlCheckbox.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bSpreadData_Sheet1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PeakPerformance.Client.BISTelControl.BArrangePanel bapButton;
        private PeakPerformance.Client.BISTelControl.BTitlePanel bTitlePanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private PeakPerformance.Client.BISTelControl.BButton bbtnOpen;
        private PeakPerformance.Client.BISTelControl.BButton bbtnValidate;
        private PeakPerformance.Client.BISTelControl.BButton bbtnEdit;
        private PeakPerformance.Client.BISTelControl.BButton bbtnImport;
        private PeakPerformance.Client.BISTelControl.BButton bbtnCancel;
        private System.Windows.Forms.Panel pnlCheckbox;
        private System.Windows.Forms.Panel pnlSpreadBase;
        private FarPoint.Win.Spread.SheetView bSpreadData_Sheet1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.CheckBox checkBoxNew;
        private System.Windows.Forms.CheckBox checkBoxModify;
        private System.Windows.Forms.CheckBox checkBoxError;
        private System.Windows.Forms.CheckBox checkBoxDuplicate;
        public PeakPerformance.Client.BISTelControl.BSpread bSpreadData;
        private System.Windows.Forms.Label labFootTips;
    }
}