namespace EESMainContainer.MyMenu
{
    partial class MyMenuSettingUC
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyMenuSettingUC));
            FarPoint.Win.Spread.TipAppearance tipAppearance1 = new FarPoint.Win.Spread.TipAppearance();
            FarPoint.Win.Spread.CellType.CheckBoxCellType checkBoxCellType1 = new FarPoint.Win.Spread.CellType.CheckBoxCellType();
            FarPoint.Win.Spread.CellType.TextCellType textCellType1 = new FarPoint.Win.Spread.CellType.TextCellType();
            FarPoint.Win.Spread.TipAppearance tipAppearance2 = new FarPoint.Win.Spread.TipAppearance();
            FarPoint.Win.Spread.CellType.ImageCellType imageCellType1 = new FarPoint.Win.Spread.CellType.ImageCellType();
            FarPoint.Win.Spread.TipAppearance tipAppearance3 = new FarPoint.Win.Spread.TipAppearance();
            FarPoint.Win.Spread.CellType.ImageCellType imageCellType2 = new FarPoint.Win.Spread.CellType.ImageCellType();
            FarPoint.Win.Spread.CellType.TextCellType textCellType2 = new FarPoint.Win.Spread.CellType.TextCellType();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.bcboMenuList = new BISTel.PeakPerformance.Client.BISTelControl.BComboBox();
            this.sprApplication = new FarPoint.Win.Spread.FpSpread();
            this.sprApplication_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.sprMenu = new FarPoint.Win.Spread.FpSpread();
            this.sprMenu_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.sprSelectedMenu = new FarPoint.Win.Spread.FpSpread();
            this.sprSelectedMenu_Sheet1 = new FarPoint.Win.Spread.SheetView();
            this.lvwIcon = new System.Windows.Forms.ListView();
            this.Image = new System.Windows.Forms.ColumnHeader();
            this.ImageName = new System.Windows.Forms.ColumnHeader();
            this.bLabel1 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bLabel2 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bLabel3 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.bbtnAPPDown = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnAPPUp = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnSelectedDown = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnSelectedUp = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnAdd = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnRemove = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bLabel4 = new BISTel.PeakPerformance.Client.BISTelControl.BLabel();
            this.pnlBack = new System.Windows.Forms.Panel();
            this.bImageTextButton1 = new BISTel.PeakPerformance.Client.BISTelControl.BImageTextButton();
            this.bImageTextButton2 = new BISTel.PeakPerformance.Client.BISTelControl.BImageTextButton();
            this.pnlSelectedMyMenu = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.sprApplication)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprApplication_Sheet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprMenu_Sheet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprSelectedMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprSelectedMenu_Sheet1)).BeginInit();
            this.pnlBack.SuspendLayout();
            this.pnlSelectedMyMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "sample_icon_07.gif");
            this.imageList1.Images.SetKeyName(1, "sample_icon_01.gif");
            this.imageList1.Images.SetKeyName(2, "sample_icon_02.gif");
            this.imageList1.Images.SetKeyName(3, "sample_icon_03.gif");
            this.imageList1.Images.SetKeyName(4, "sample_icon_04.gif");
            this.imageList1.Images.SetKeyName(5, "sample_icon_05.gif");
            // 
            // bcboMenuList
            // 
            this.bcboMenuList.BssClass = "";
            this.bcboMenuList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.bcboMenuList.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bcboMenuList.FormattingEnabled = true;
            this.bcboMenuList.IsMultiLanguage = true;
            this.bcboMenuList.Key = "";
            this.bcboMenuList.Location = new System.Drawing.Point(192, 27);
            this.bcboMenuList.Name = "bcboMenuList";
            this.bcboMenuList.Size = new System.Drawing.Size(275, 21);
            this.bcboMenuList.TabIndex = 1;
            this.bcboMenuList.SelectedIndexChanged += new System.EventHandler(this.bcboMenuList_SelectedIndexChanged);
            // 
            // sprApplication
            // 
            this.sprApplication.About = "3.0.2005.2005";
            this.sprApplication.AccessibleDescription = "sprApplication, Sheet1, Row 0, Column 0, ";
            this.sprApplication.BackColor = System.Drawing.Color.White;
            this.sprApplication.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sprApplication.ColumnSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.AsNeeded;
            this.sprApplication.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.sprApplication.Location = new System.Drawing.Point(16, 27);
            this.sprApplication.Name = "sprApplication";
            this.sprApplication.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.sprApplication.RowSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.AsNeeded;
            this.sprApplication.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.sprApplication_Sheet1});
            this.sprApplication.Size = new System.Drawing.Size(132, 225);
            this.sprApplication.TabIndex = 2;
            tipAppearance1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(231)))));   //Info
            tipAppearance1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            tipAppearance1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0))))); //InfoText
            this.sprApplication.TextTipAppearance = tipAppearance1;
            this.sprApplication.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.sprApplication.EnterCell += new FarPoint.Win.Spread.EnterCellEventHandler(this.sprApplication_EnterCell);
            this.sprApplication.CellClick += new FarPoint.Win.Spread.CellClickEventHandler(this.sprApplication_CellClick);
            // 
            // sprApplication_Sheet1
            // 
            this.sprApplication_Sheet1.Reset();
            this.sprApplication_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.sprApplication_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.sprApplication_Sheet1.ColumnCount = 2;
            this.sprApplication_Sheet1.RowCount = 10;
            this.sprApplication_Sheet1.Cells.Get(0, 1).Value = "MPA";
            this.sprApplication_Sheet1.Cells.Get(1, 1).Value = "RMS";
            this.sprApplication_Sheet1.Cells.Get(2, 1).Value = "PMM";
            this.sprApplication_Sheet1.Cells.Get(3, 1).Value = "ILS";
            this.sprApplication_Sheet1.ColumnHeader.Cells.Get(0, 0).Value = "USE";
            this.sprApplication_Sheet1.ColumnHeader.Cells.Get(0, 1).Value = "APPLICATIONS";
            this.sprApplication_Sheet1.ColumnHeader.Visible = false;
            this.sprApplication_Sheet1.Columns.Get(0).CellType = checkBoxCellType1;
            this.sprApplication_Sheet1.Columns.Get(0).HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
            this.sprApplication_Sheet1.Columns.Get(0).Label = "USE";
            this.sprApplication_Sheet1.Columns.Get(0).Width = 34F;
            this.sprApplication_Sheet1.Columns.Get(1).CellType = textCellType1;
            this.sprApplication_Sheet1.Columns.Get(1).Label = "APPLICATIONS";
            this.sprApplication_Sheet1.Columns.Get(1).Locked = true;
            this.sprApplication_Sheet1.Columns.Get(1).Width = 95F;
            this.sprApplication_Sheet1.GrayAreaBackColor = System.Drawing.Color.White;
            this.sprApplication_Sheet1.HorizontalGridLine = new FarPoint.Win.Spread.GridLine(FarPoint.Win.Spread.GridLineType.Flat, System.Drawing.Color.White);
            this.sprApplication_Sheet1.OperationMode = FarPoint.Win.Spread.OperationMode.RowMode;
            this.sprApplication_Sheet1.RowHeader.Columns.Default.Resizable = true;
            this.sprApplication_Sheet1.RowHeader.Visible = false;
            this.sprApplication_Sheet1.VerticalGridLine = new FarPoint.Win.Spread.GridLine(FarPoint.Win.Spread.GridLineType.Flat, System.Drawing.Color.White);
            this.sprApplication_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // sprMenu
            // 
            this.sprMenu.About = "3.0.2005.2005";
            this.sprMenu.AccessibleDescription = "sprMenu, Sheet1, Row 0, Column 0, ";
            this.sprMenu.BackColor = System.Drawing.Color.White;
            this.sprMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sprMenu.ColumnSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.AsNeeded;
            this.sprMenu.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.sprMenu.Location = new System.Drawing.Point(192, 54);
            this.sprMenu.Name = "sprMenu";
            this.sprMenu.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.sprMenu.RowSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.AsNeeded;
            this.sprMenu.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.sprMenu_Sheet1});
            this.sprMenu.Size = new System.Drawing.Size(275, 198);
            this.sprMenu.TabIndex = 2;
            tipAppearance2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(231)))));   //Info
            tipAppearance2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            tipAppearance2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));     //InfoText
            this.sprMenu.TextTipAppearance = tipAppearance2;
            this.sprMenu.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            // 
            // sprMenu_Sheet1
            // 
            this.sprMenu_Sheet1.Reset();
            this.sprMenu_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.sprMenu_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.sprMenu_Sheet1.ColumnCount = 3;
            this.sprMenu_Sheet1.RowCount = 10;
            this.sprMenu_Sheet1.ColumnHeader.Cells.Get(0, 0).ColumnSpan = 2;
            this.sprMenu_Sheet1.ColumnHeader.Cells.Get(0, 0).Value = "MENUS";
            this.sprMenu_Sheet1.ColumnHeader.Visible = false;
            imageCellType1.Style = FarPoint.Win.RenderStyle.Normal;
            imageCellType1.TransparencyColor = System.Drawing.Color.Empty;
            imageCellType1.TransparencyTolerance = 0;
            this.sprMenu_Sheet1.Columns.Get(0).CellType = imageCellType1;
            this.sprMenu_Sheet1.Columns.Get(0).Label = "MENUS";
            this.sprMenu_Sheet1.Columns.Get(0).Width = 30F;
            this.sprMenu_Sheet1.Columns.Get(1).Width = 240F;
            this.sprMenu_Sheet1.Columns.Get(2).Visible = false;
            this.sprMenu_Sheet1.GrayAreaBackColor = System.Drawing.Color.White;
            this.sprMenu_Sheet1.HorizontalGridLine = new FarPoint.Win.Spread.GridLine(FarPoint.Win.Spread.GridLineType.Flat, System.Drawing.Color.White);
            this.sprMenu_Sheet1.OperationMode = FarPoint.Win.Spread.OperationMode.ExtendedSelect;
            this.sprMenu_Sheet1.RowHeader.Columns.Default.Resizable = true;
            this.sprMenu_Sheet1.RowHeader.Visible = false;
            this.sprMenu_Sheet1.SelectionPolicy = FarPoint.Win.Spread.Model.SelectionPolicy.MultiRange;
            this.sprMenu_Sheet1.SelectionUnit = FarPoint.Win.Spread.Model.SelectionUnit.Row;
            this.sprMenu_Sheet1.VerticalGridLine = new FarPoint.Win.Spread.GridLine(FarPoint.Win.Spread.GridLineType.Flat, System.Drawing.Color.White);
            this.sprMenu_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // sprSelectedMenu
            // 
            this.sprSelectedMenu.About = "3.0.2005.2005";
            this.sprSelectedMenu.AccessibleDescription = "sprSelectedMenu, Sheet1, Row 0, Column 0, ";
            this.sprSelectedMenu.BackColor = System.Drawing.Color.White;
            this.sprSelectedMenu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sprSelectedMenu.ColumnSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.AsNeeded;
            this.sprSelectedMenu.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            this.sprSelectedMenu.Location = new System.Drawing.Point(3, 3);
            this.sprSelectedMenu.Name = "sprSelectedMenu";
            this.sprSelectedMenu.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.sprSelectedMenu.RowSplitBoxPolicy = FarPoint.Win.Spread.SplitBoxPolicy.AsNeeded;
            this.sprSelectedMenu.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] {
            this.sprSelectedMenu_Sheet1});
            this.sprSelectedMenu.Size = new System.Drawing.Size(267, 217);
            this.sprSelectedMenu.TabIndex = 2;
            tipAppearance3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(231)))));   //Info
            tipAppearance3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            tipAppearance3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));     //InfoText
            this.sprSelectedMenu.TextTipAppearance = tipAppearance3;
            this.sprSelectedMenu.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
            // 
            // sprSelectedMenu_Sheet1
            // 
            this.sprSelectedMenu_Sheet1.Reset();
            this.sprSelectedMenu_Sheet1.SheetName = "Sheet1";
            // Formulas and custom names must be loaded with R1C1 reference style
            this.sprSelectedMenu_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.R1C1;
            this.sprSelectedMenu_Sheet1.ColumnCount = 3;
            this.sprSelectedMenu_Sheet1.RowCount = 10;
            this.sprSelectedMenu_Sheet1.Cells.Get(0, 1).Value = "MPA";
            this.sprSelectedMenu_Sheet1.Cells.Get(1, 1).Value = "RMS";
            this.sprSelectedMenu_Sheet1.Cells.Get(2, 1).Value = "PMM";
            this.sprSelectedMenu_Sheet1.Cells.Get(3, 1).Value = "ILS";
            this.sprSelectedMenu_Sheet1.ColumnHeader.Cells.Get(0, 0).ColumnSpan = 2;
            this.sprSelectedMenu_Sheet1.ColumnHeader.Cells.Get(0, 0).Value = "SELECTED MENUS";
            this.sprSelectedMenu_Sheet1.ColumnHeader.Cells.Get(0, 1).Value = "APPLICATIONS";
            this.sprSelectedMenu_Sheet1.ColumnHeader.Visible = false;
            imageCellType2.Style = FarPoint.Win.RenderStyle.Normal;
            imageCellType2.TransparencyColor = System.Drawing.Color.Empty;
            imageCellType2.TransparencyTolerance = 0;
            this.sprSelectedMenu_Sheet1.Columns.Get(0).CellType = imageCellType2;
            this.sprSelectedMenu_Sheet1.Columns.Get(0).Label = "SELECTED MENUS";
            this.sprSelectedMenu_Sheet1.Columns.Get(0).Width = 30F;
            this.sprSelectedMenu_Sheet1.Columns.Get(1).CellType = textCellType2;
            this.sprSelectedMenu_Sheet1.Columns.Get(1).Label = "APPLICATIONS";
            this.sprSelectedMenu_Sheet1.Columns.Get(1).Width = 225F;
            this.sprSelectedMenu_Sheet1.Columns.Get(2).Visible = false;
            this.sprSelectedMenu_Sheet1.GrayAreaBackColor = System.Drawing.Color.White;
            this.sprSelectedMenu_Sheet1.HorizontalGridLine = new FarPoint.Win.Spread.GridLine(FarPoint.Win.Spread.GridLineType.Flat, System.Drawing.Color.White);
            this.sprSelectedMenu_Sheet1.OperationMode = FarPoint.Win.Spread.OperationMode.ExtendedSelect;
            this.sprSelectedMenu_Sheet1.RowHeader.Columns.Default.Resizable = true;
            this.sprSelectedMenu_Sheet1.RowHeader.Visible = false;
            this.sprSelectedMenu_Sheet1.SelectionPolicy = FarPoint.Win.Spread.Model.SelectionPolicy.MultiRange;
            this.sprSelectedMenu_Sheet1.SelectionUnit = FarPoint.Win.Spread.Model.SelectionUnit.Row;
            this.sprSelectedMenu_Sheet1.VerticalGridLine = new FarPoint.Win.Spread.GridLine(FarPoint.Win.Spread.GridLineType.Flat, System.Drawing.Color.White);
            this.sprSelectedMenu_Sheet1.ReferenceStyle = FarPoint.Win.Spread.Model.ReferenceStyle.A1;
            // 
            // lvwIcon
            // 
            this.lvwIcon.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Image,
            this.ImageName});
            this.lvwIcon.LargeImageList = this.imageList1;
            this.lvwIcon.Location = new System.Drawing.Point(16, 285);
            this.lvwIcon.MultiSelect = false;
            this.lvwIcon.Name = "lvwIcon";
            this.lvwIcon.Size = new System.Drawing.Size(761, 175);
            this.lvwIcon.SmallImageList = this.imageList1;
            this.lvwIcon.TabIndex = 4;
            this.lvwIcon.UseCompatibleStateImageBehavior = false;
            this.lvwIcon.DoubleClick += new System.EventHandler(this.lvwIcon_DoubleClick);
            // 
            // Image
            // 
            this.Image.Text = "IMAGE";
            this.Image.Width = 30;
            // 
            // ImageName
            // 
            this.ImageName.Text = "IMAGENAME";
            // 
            // bLabel1
            // 
            this.bLabel1.BssClass = "";
            this.bLabel1.CustomTextAlign = "";
            this.bLabel1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel1.Image = ((System.Drawing.Image)(resources.GetObject("bLabel1.Image")));
            this.bLabel1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bLabel1.IsMultiLanguage = true;
            this.bLabel1.Key = "";
            this.bLabel1.Location = new System.Drawing.Point(14, 0);
            this.bLabel1.Name = "bLabel1";
            this.bLabel1.Size = new System.Drawing.Size(100, 23);
            this.bLabel1.TabIndex = 5;
            this.bLabel1.Text = "   Application";
            this.bLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bLabel2
            // 
            this.bLabel2.BssClass = "";
            this.bLabel2.CustomTextAlign = "";
            this.bLabel2.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel2.Image = ((System.Drawing.Image)(resources.GetObject("bLabel2.Image")));
            this.bLabel2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bLabel2.IsMultiLanguage = true;
            this.bLabel2.Key = "";
            this.bLabel2.Location = new System.Drawing.Point(189, 0);
            this.bLabel2.Name = "bLabel2";
            this.bLabel2.Size = new System.Drawing.Size(100, 23);
            this.bLabel2.TabIndex = 5;
            this.bLabel2.Text = "   Menu";
            this.bLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bLabel3
            // 
            this.bLabel3.BssClass = "";
            this.bLabel3.CustomTextAlign = "";
            this.bLabel3.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel3.Image = ((System.Drawing.Image)(resources.GetObject("bLabel3.Image")));
            this.bLabel3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bLabel3.IsMultiLanguage = true;
            this.bLabel3.Key = "";
            this.bLabel3.Location = new System.Drawing.Point(499, 0);
            this.bLabel3.Name = "bLabel3";
            this.bLabel3.Size = new System.Drawing.Size(128, 23);
            this.bLabel3.TabIndex = 5;
            this.bLabel3.Text = "   Selected My Menu";
            this.bLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bbtnAPPDown
            // 
            this.bbtnAPPDown.AutoButtonSize = false;
            this.bbtnAPPDown.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnAPPDown.BackgroundImage")));
            this.bbtnAPPDown.BssClass = "";
            this.bbtnAPPDown.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnAPPDown.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnAPPDown.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnAPPDown.IsMultiLanguage = true;
            this.bbtnAPPDown.Key = "";
            this.bbtnAPPDown.Location = new System.Drawing.Point(154, 27);
            this.bbtnAPPDown.Name = "bbtnAPPDown";
            this.bbtnAPPDown.Size = new System.Drawing.Size(21, 20);
            this.bbtnAPPDown.TabIndex = 6;
            this.bbtnAPPDown.ToolTipText = "";
            this.bbtnAPPDown.UseVisualStyleBackColor = true;
            this.bbtnAPPDown.Click += new System.EventHandler(this.bbtnAPPDown_Click);
            // 
            // bbtnAPPUp
            // 
            this.bbtnAPPUp.AutoButtonSize = false;
            this.bbtnAPPUp.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnAPPUp.BackgroundImage")));
            this.bbtnAPPUp.BssClass = "";
            this.bbtnAPPUp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnAPPUp.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnAPPUp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnAPPUp.IsMultiLanguage = true;
            this.bbtnAPPUp.Key = "";
            this.bbtnAPPUp.Location = new System.Drawing.Point(154, 48);
            this.bbtnAPPUp.Name = "bbtnAPPUp";
            this.bbtnAPPUp.Size = new System.Drawing.Size(21, 20);
            this.bbtnAPPUp.TabIndex = 6;
            this.bbtnAPPUp.ToolTipText = "";
            this.bbtnAPPUp.UseVisualStyleBackColor = true;
            this.bbtnAPPUp.Click += new System.EventHandler(this.bbtnAPPUp_Click);
            // 
            // bbtnSelectedDown
            // 
            this.bbtnSelectedDown.AutoButtonSize = false;
            this.bbtnSelectedDown.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnSelectedDown.BackgroundImage")));
            this.bbtnSelectedDown.BssClass = "";
            this.bbtnSelectedDown.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnSelectedDown.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnSelectedDown.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnSelectedDown.IsMultiLanguage = true;
            this.bbtnSelectedDown.Key = "";
            this.bbtnSelectedDown.Location = new System.Drawing.Point(783, 27);
            this.bbtnSelectedDown.Name = "bbtnSelectedDown";
            this.bbtnSelectedDown.Size = new System.Drawing.Size(21, 20);
            this.bbtnSelectedDown.TabIndex = 6;
            this.bbtnSelectedDown.ToolTipText = "";
            this.bbtnSelectedDown.UseVisualStyleBackColor = true;
            this.bbtnSelectedDown.Click += new System.EventHandler(this.bbtnSelectedDown_Click);
            // 
            // bbtnSelectedUp
            // 
            this.bbtnSelectedUp.AutoButtonSize = false;
            this.bbtnSelectedUp.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnSelectedUp.BackgroundImage")));
            this.bbtnSelectedUp.BssClass = "";
            this.bbtnSelectedUp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnSelectedUp.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnSelectedUp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnSelectedUp.IsMultiLanguage = true;
            this.bbtnSelectedUp.Key = "";
            this.bbtnSelectedUp.Location = new System.Drawing.Point(783, 48);
            this.bbtnSelectedUp.Name = "bbtnSelectedUp";
            this.bbtnSelectedUp.Size = new System.Drawing.Size(21, 20);
            this.bbtnSelectedUp.TabIndex = 6;
            this.bbtnSelectedUp.ToolTipText = "";
            this.bbtnSelectedUp.UseVisualStyleBackColor = true;
            this.bbtnSelectedUp.Click += new System.EventHandler(this.bbtnSelectedUp_Click);
            // 
            // bbtnAdd
            // 
            this.bbtnAdd.AutoButtonSize = false;
            this.bbtnAdd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnAdd.BackgroundImage")));
            this.bbtnAdd.BssClass = "";
            this.bbtnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnAdd.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnAdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnAdd.IsMultiLanguage = true;
            this.bbtnAdd.Key = "";
            this.bbtnAdd.Location = new System.Drawing.Point(473, 110);
            this.bbtnAdd.Name = "bbtnAdd";
            this.bbtnAdd.Size = new System.Drawing.Size(21, 20);
            this.bbtnAdd.TabIndex = 6;
            this.bbtnAdd.ToolTipText = "";
            this.bbtnAdd.UseVisualStyleBackColor = true;
            this.bbtnAdd.Click += new System.EventHandler(this.bbtnAdd_Click);
            // 
            // bbtnRemove
            // 
            this.bbtnRemove.AutoButtonSize = false;
            this.bbtnRemove.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnRemove.BackgroundImage")));
            this.bbtnRemove.BssClass = "";
            this.bbtnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnRemove.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnRemove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnRemove.IsMultiLanguage = true;
            this.bbtnRemove.Key = "";
            this.bbtnRemove.Location = new System.Drawing.Point(473, 131);
            this.bbtnRemove.Name = "bbtnRemove";
            this.bbtnRemove.Size = new System.Drawing.Size(21, 20);
            this.bbtnRemove.TabIndex = 6;
            this.bbtnRemove.ToolTipText = "";
            this.bbtnRemove.UseVisualStyleBackColor = true;
            this.bbtnRemove.Click += new System.EventHandler(this.bbtnRemove_Click);
            // 
            // bLabel4
            // 
            this.bLabel4.BssClass = "";
            this.bLabel4.CustomTextAlign = "";
            this.bLabel4.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bLabel4.Image = ((System.Drawing.Image)(resources.GetObject("bLabel4.Image")));
            this.bLabel4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bLabel4.IsMultiLanguage = true;
            this.bLabel4.Key = "";
            this.bLabel4.Location = new System.Drawing.Point(14, 259);
            this.bLabel4.Name = "bLabel4";
            this.bLabel4.Size = new System.Drawing.Size(128, 23);
            this.bLabel4.TabIndex = 5;
            this.bLabel4.Text = "   Icon Sample View";
            this.bLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlBack
            // 
            this.pnlBack.Controls.Add(this.pnlSelectedMyMenu);
            this.pnlBack.Controls.Add(this.bImageTextButton2);
            this.pnlBack.Controls.Add(this.bImageTextButton1);
            this.pnlBack.Controls.Add(this.bLabel1);
            this.pnlBack.Controls.Add(this.bcboMenuList);
            this.pnlBack.Controls.Add(this.sprApplication);
            this.pnlBack.Controls.Add(this.bbtnSelectedUp);
            this.pnlBack.Controls.Add(this.bbtnSelectedDown);
            this.pnlBack.Controls.Add(this.sprMenu);
            this.pnlBack.Controls.Add(this.bbtnRemove);
            this.pnlBack.Controls.Add(this.lvwIcon);
            this.pnlBack.Controls.Add(this.bbtnAdd);
            this.pnlBack.Controls.Add(this.bLabel2);
            this.pnlBack.Controls.Add(this.bbtnAPPUp);
            this.pnlBack.Controls.Add(this.bLabel3);
            this.pnlBack.Controls.Add(this.bbtnAPPDown);
            this.pnlBack.Controls.Add(this.bLabel4);
            this.pnlBack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBack.Location = new System.Drawing.Point(0, 0);
            this.pnlBack.Name = "pnlBack";
            this.pnlBack.Size = new System.Drawing.Size(823, 498);
            this.pnlBack.TabIndex = 8;
            // 
            // bImageTextButton1
            // 
            this.bImageTextButton1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bImageTextButton1.BackgroundImage")));
            this.bImageTextButton1.BorderNormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(160)))), ((int)(((byte)(150)))));
            this.bImageTextButton1.BorderSelectColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(91)))), ((int)(((byte)(85)))));
            this.bImageTextButton1.BssClass = "";
            this.bImageTextButton1.Image = ((System.Drawing.Image)(resources.GetObject("bImageTextButton1.Image")));
            this.bImageTextButton1.IsMultiLanguage = true;
            this.bImageTextButton1.Key = "";
            this.bImageTextButton1.Location = new System.Drawing.Point(328, 466);
            this.bImageTextButton1.Name = "bImageTextButton1";
            this.bImageTextButton1.Size = new System.Drawing.Size(85, 25);
            this.bImageTextButton1.TabIndex = 8;
            this.bImageTextButton1.Text = "OK";
            this.bImageTextButton1.Click += new System.EventHandler(this.bbtnOk_Click);
            // 
            // bImageTextButton2
            // 
            this.bImageTextButton2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bImageTextButton2.BackgroundImage")));
            this.bImageTextButton2.BorderNormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(160)))), ((int)(((byte)(150)))));
            this.bImageTextButton2.BorderSelectColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(91)))), ((int)(((byte)(85)))));
            this.bImageTextButton2.BssClass = "";
            this.bImageTextButton2.Image = ((System.Drawing.Image)(resources.GetObject("bImageTextButton2.Image")));
            this.bImageTextButton2.IsMultiLanguage = true;
            this.bImageTextButton2.Key = "";
            this.bImageTextButton2.Location = new System.Drawing.Point(419, 466);
            this.bImageTextButton2.Name = "bImageTextButton2";
            this.bImageTextButton2.Size = new System.Drawing.Size(85, 25);
            this.bImageTextButton2.TabIndex = 9;
            this.bImageTextButton2.Text = "CANCEL";
            this.bImageTextButton2.Click += new System.EventHandler(this.bbtnCancel_Click);
            // 
            // pnlSelectedMyMenu
            // 
            this.pnlSelectedMyMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSelectedMyMenu.Controls.Add(this.sprSelectedMenu);
            this.pnlSelectedMyMenu.Location = new System.Drawing.Point(502, 27);
            this.pnlSelectedMyMenu.Name = "pnlSelectedMyMenu";
            this.pnlSelectedMyMenu.Size = new System.Drawing.Size(275, 225);
            this.pnlSelectedMyMenu.TabIndex = 10;
            // 
            // MyMenuSettingUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlBack);
            this.Name = "MyMenuSettingUC";
            this.Size = new System.Drawing.Size(823, 498);
            ((System.ComponentModel.ISupportInitialize)(this.sprApplication)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprApplication_Sheet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprMenu_Sheet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprSelectedMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sprSelectedMenu_Sheet1)).EndInit();
            this.pnlBack.ResumeLayout(false);
            this.pnlSelectedMyMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ImageList imageList1;
        private BISTel.PeakPerformance.Client.BISTelControl.BComboBox bcboMenuList;
        private FarPoint.Win.Spread.FpSpread sprMenu;
        private FarPoint.Win.Spread.FpSpread sprSelectedMenu;
        private FarPoint.Win.Spread.FpSpread sprApplication;
        private FarPoint.Win.Spread.SheetView sprApplication_Sheet1;
        private FarPoint.Win.Spread.SheetView sprMenu_Sheet1;
        private FarPoint.Win.Spread.SheetView sprSelectedMenu_Sheet1;
        private System.Windows.Forms.ListView lvwIcon;
        private System.Windows.Forms.ColumnHeader Image;
        private System.Windows.Forms.ColumnHeader ImageName;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel1;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel2;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel3;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnAPPDown;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnAPPUp;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnSelectedDown;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnSelectedUp;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnAdd;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnRemove;
        private BISTel.PeakPerformance.Client.BISTelControl.BLabel bLabel4;
        private System.Windows.Forms.Panel pnlBack;
        private BISTel.PeakPerformance.Client.BISTelControl.BImageTextButton bImageTextButton2;
        private BISTel.PeakPerformance.Client.BISTelControl.BImageTextButton bImageTextButton1;
        private System.Windows.Forms.Panel pnlSelectedMyMenu;

    }
}
