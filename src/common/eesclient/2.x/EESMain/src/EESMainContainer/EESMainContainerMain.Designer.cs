namespace EESMainContainer
{
    partial class EESMainContainerMain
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EESMainContainerMain));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlTop_Fill = new System.Windows.Forms.Panel();
            this.pnlAppAndMyMenuGap = new System.Windows.Forms.Panel();
            this.myMnuToolBar = new EESMainContainer.MyMenuToolBar();
            this.rpAlign = new EESMainContainer.RollPictureBoxAlignPanel(this.components);
            this.pnlTop_Fill_Right = new System.Windows.Forms.Panel();
            this.rpClose = new EESMainContainer.RollPictureBox(this.components);
            this.rpNormal = new EESMainContainer.RollPictureBox(this.components);
            this.rpMaxium = new EESMainContainer.RollPictureBox(this.components);
            this.rpMinimize = new EESMainContainer.RollPictureBox(this.components);
            this.pnlTop_Left = new System.Windows.Forms.Panel();
            this.picEES = new System.Windows.Forms.PictureBox();
            this.pnlFrame_Top = new System.Windows.Forms.Panel();
            this.picFrame_Top_Middle = new System.Windows.Forms.PictureBox();
            this.picFrame_Top_Right = new System.Windows.Forms.PictureBox();
            this.picFrame_Top_Left = new System.Windows.Forms.PictureBox();
            this.pnlFrame_Bottom = new System.Windows.Forms.Panel();
            this.picFrame_Bottom_Middle = new System.Windows.Forms.PictureBox();
            this.picFrame_Bottom_Right = new System.Windows.Forms.PictureBox();
            this.picFrame_Bottom_Left = new System.Windows.Forms.PictureBox();
            this.pnlFrame_Fill = new System.Windows.Forms.Panel();
            this.pnlPageAndCondition = new System.Windows.Forms.Panel();
            this.btabMain = new BISTel.PeakPerformance.Client.BISTelControl.BTabControl();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.splitTopCondition = new System.Windows.Forms.Splitter();
            this.bConditionPanel1 = new BISTel.PeakPerformance.Client.BISTelControl.BConditionPanel();
            this.splitLeftCondition = new System.Windows.Forms.Splitter();
            this.dynamicConditionbar1 = new EESMainContainer.DCBar.DynamicConditionbar();
            this.splitMenu = new System.Windows.Forms.Splitter();
            this.mnuToolBar = new EESMainContainer.MenuToolbar();
            this.pnlFrame_Right = new System.Windows.Forms.Panel();
            this.picFrame_Right_Bottom = new System.Windows.Forms.PictureBox();
            this.picFrame_Right_Middle = new System.Windows.Forms.PictureBox();
            this.picFrame_Right_Top = new System.Windows.Forms.PictureBox();
            this.pnlFrame_Left = new System.Windows.Forms.Panel();
            this.picFrame_Left_Bottom = new System.Windows.Forms.PictureBox();
            this.picFrame_Left_Middle = new System.Windows.Forms.PictureBox();
            this.picFrame_Left_Top = new System.Windows.Forms.PictureBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlTop.SuspendLayout();
            this.pnlTop_Fill.SuspendLayout();
            this.pnlTop_Fill_Right.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rpClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpNormal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpMaxium)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpMinimize)).BeginInit();
            this.pnlTop_Left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEES)).BeginInit();
            this.pnlFrame_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Top_Middle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Top_Right)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Top_Left)).BeginInit();
            this.pnlFrame_Bottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Bottom_Middle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Bottom_Right)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Bottom_Left)).BeginInit();
            this.pnlFrame_Fill.SuspendLayout();
            this.pnlPageAndCondition.SuspendLayout();
            this.pnlFrame_Right.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Right_Bottom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Right_Middle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Right_Top)).BeginInit();
            this.pnlFrame_Left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Left_Bottom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Left_Middle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Left_Top)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.pnlTop_Fill);
            this.pnlTop.Controls.Add(this.pnlTop_Left);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1039, 73);
            this.pnlTop.TabIndex = 1;
            // 
            // pnlTop_Fill
            // 
            this.pnlTop_Fill.BackColor = System.Drawing.Color.White;
            this.pnlTop_Fill.Controls.Add(this.pnlAppAndMyMenuGap);
            this.pnlTop_Fill.Controls.Add(this.myMnuToolBar);
            this.pnlTop_Fill.Controls.Add(this.rpAlign);
            this.pnlTop_Fill.Controls.Add(this.pnlTop_Fill_Right);
            this.pnlTop_Fill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop_Fill.Location = new System.Drawing.Point(168, 0);
            this.pnlTop_Fill.Name = "pnlTop_Fill";
            this.pnlTop_Fill.Size = new System.Drawing.Size(871, 73);
            this.pnlTop_Fill.TabIndex = 1;
            // 
            // pnlAppAndMyMenuGap
            // 
            this.pnlAppAndMyMenuGap.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAppAndMyMenuGap.Location = new System.Drawing.Point(0, 47);
            this.pnlAppAndMyMenuGap.Name = "pnlAppAndMyMenuGap";
            this.pnlAppAndMyMenuGap.Size = new System.Drawing.Size(769, 2);
            this.pnlAppAndMyMenuGap.TabIndex = 4;
            // 
            // myMnuToolBar
            // 
            this.myMnuToolBar.BackColor = System.Drawing.Color.White;
            this.myMnuToolBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.myMnuToolBar.Location = new System.Drawing.Point(0, 47);
            this.myMnuToolBar.Name = "myMnuToolBar";
            this.myMnuToolBar.Size = new System.Drawing.Size(769, 26);
            this.myMnuToolBar.TabIndex = 3;
            this.myMnuToolBar.ClickConfig += new EESMainContainer.AppIcons.ClickConfigDelegate(this.myMnuToolBar_ClickConfig);
            this.myMnuToolBar.ClickMenuImage += new EESMainContainer.AppIcons.ClickMenuImageDelegate(this.myMnuToolBar_ClickMenuImage);
            // 
            // rpAlign
            // 
            this.rpAlign.Align = System.Windows.Forms.HorizontalAlignment.Left;
            this.rpAlign.Dock = System.Windows.Forms.DockStyle.Top;
            this.rpAlign.Location = new System.Drawing.Point(0, 0);
            this.rpAlign.Name = "rpAlign";
            this.rpAlign.Size = new System.Drawing.Size(769, 47);
            this.rpAlign.Space = 50;
            this.rpAlign.TabIndex = 0;
            this.rpAlign.SizeChanged += new System.EventHandler(this.rpAlign_SizeChanged);
            // 
            // pnlTop_Fill_Right
            // 
            this.pnlTop_Fill_Right.Controls.Add(this.rpClose);
            this.pnlTop_Fill_Right.Controls.Add(this.rpNormal);
            this.pnlTop_Fill_Right.Controls.Add(this.rpMaxium);
            this.pnlTop_Fill_Right.Controls.Add(this.rpMinimize);
            this.pnlTop_Fill_Right.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlTop_Fill_Right.Location = new System.Drawing.Point(769, 0);
            this.pnlTop_Fill_Right.Name = "pnlTop_Fill_Right";
            this.pnlTop_Fill_Right.Size = new System.Drawing.Size(102, 73);
            this.pnlTop_Fill_Right.TabIndex = 2;
            // 
            // rpClose
            // 
            this.rpClose.Image = ((System.Drawing.Image)(resources.GetObject("rpClose.Image")));
            this.rpClose.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpClose.ImageRollOver")));
            this.rpClose.Location = new System.Drawing.Point(76, 0);
            this.rpClose.Name = "rpClose";
            this.rpClose.Order = 0;
            this.rpClose.Size = new System.Drawing.Size(22, 15);
            this.rpClose.TabIndex = 0;
            this.rpClose.TabStop = false;
            // 
            // rpNormal
            // 
            this.rpNormal.Image = ((System.Drawing.Image)(resources.GetObject("rpNormal.Image")));
            this.rpNormal.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpNormal.ImageRollOver")));
            this.rpNormal.Location = new System.Drawing.Point(53, 0);
            this.rpNormal.Name = "rpNormal";
            this.rpNormal.Order = 0;
            this.rpNormal.Size = new System.Drawing.Size(22, 15);
            this.rpNormal.TabIndex = 0;
            this.rpNormal.TabStop = false;
            // 
            // rpMaxium
            // 
            this.rpMaxium.Image = ((System.Drawing.Image)(resources.GetObject("rpMaxium.Image")));
            this.rpMaxium.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpMaxium.ImageRollOver")));
            this.rpMaxium.Location = new System.Drawing.Point(53, 0);
            this.rpMaxium.Name = "rpMaxium";
            this.rpMaxium.Order = 0;
            this.rpMaxium.Size = new System.Drawing.Size(22, 15);
            this.rpMaxium.TabIndex = 0;
            this.rpMaxium.TabStop = false;
            // 
            // rpMinimize
            // 
            this.rpMinimize.Image = ((System.Drawing.Image)(resources.GetObject("rpMinimize.Image")));
            this.rpMinimize.ImageRollOver = ((System.Drawing.Image)(resources.GetObject("rpMinimize.ImageRollOver")));
            this.rpMinimize.Location = new System.Drawing.Point(30, 0);
            this.rpMinimize.Name = "rpMinimize";
            this.rpMinimize.Order = 0;
            this.rpMinimize.Size = new System.Drawing.Size(22, 15);
            this.rpMinimize.TabIndex = 0;
            this.rpMinimize.TabStop = false;
            // 
            // pnlTop_Left
            // 
            this.pnlTop_Left.Controls.Add(this.picEES);
            this.pnlTop_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlTop_Left.Location = new System.Drawing.Point(0, 0);
            this.pnlTop_Left.Name = "pnlTop_Left";
            this.pnlTop_Left.Size = new System.Drawing.Size(168, 73);
            this.pnlTop_Left.TabIndex = 0;
            // 
            // picEES
            // 
            this.picEES.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picEES.Image = ((System.Drawing.Image)(resources.GetObject("picEES.Image")));
            this.picEES.Location = new System.Drawing.Point(0, 0);
            this.picEES.Name = "picEES";
            this.picEES.Size = new System.Drawing.Size(168, 73);
            this.picEES.TabIndex = 2;
            this.picEES.TabStop = false;
            this.picEES.MouseLeave += new System.EventHandler(this.picEES_MouseLeave);
            this.picEES.Click += new System.EventHandler(this.App_Click);
            this.picEES.MouseHover += new System.EventHandler(this.picEES_MouseHover);
            // 
            // pnlFrame_Top
            // 
            this.pnlFrame_Top.Controls.Add(this.picFrame_Top_Middle);
            this.pnlFrame_Top.Controls.Add(this.picFrame_Top_Right);
            this.pnlFrame_Top.Controls.Add(this.picFrame_Top_Left);
            this.pnlFrame_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFrame_Top.Location = new System.Drawing.Point(0, 0);
            this.pnlFrame_Top.Name = "pnlFrame_Top";
            this.pnlFrame_Top.Size = new System.Drawing.Size(1049, 9);
            this.pnlFrame_Top.TabIndex = 2;
            // 
            // picFrame_Top_Middle
            // 
            this.picFrame_Top_Middle.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picFrame_Top_Middle.BackgroundImage")));
            this.picFrame_Top_Middle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picFrame_Top_Middle.Location = new System.Drawing.Point(36, 0);
            this.picFrame_Top_Middle.Name = "picFrame_Top_Middle";
            this.picFrame_Top_Middle.Size = new System.Drawing.Size(987, 9);
            this.picFrame_Top_Middle.TabIndex = 2;
            this.picFrame_Top_Middle.TabStop = false;
            // 
            // picFrame_Top_Right
            // 
            this.picFrame_Top_Right.Dock = System.Windows.Forms.DockStyle.Right;
            this.picFrame_Top_Right.Image = ((System.Drawing.Image)(resources.GetObject("picFrame_Top_Right.Image")));
            this.picFrame_Top_Right.Location = new System.Drawing.Point(1023, 0);
            this.picFrame_Top_Right.Name = "picFrame_Top_Right";
            this.picFrame_Top_Right.Size = new System.Drawing.Size(26, 9);
            this.picFrame_Top_Right.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picFrame_Top_Right.TabIndex = 2;
            this.picFrame_Top_Right.TabStop = false;
            // 
            // picFrame_Top_Left
            // 
            this.picFrame_Top_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.picFrame_Top_Left.Image = ((System.Drawing.Image)(resources.GetObject("picFrame_Top_Left.Image")));
            this.picFrame_Top_Left.Location = new System.Drawing.Point(0, 0);
            this.picFrame_Top_Left.Name = "picFrame_Top_Left";
            this.picFrame_Top_Left.Size = new System.Drawing.Size(36, 9);
            this.picFrame_Top_Left.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picFrame_Top_Left.TabIndex = 0;
            this.picFrame_Top_Left.TabStop = false;
            // 
            // pnlFrame_Bottom
            // 
            this.pnlFrame_Bottom.Controls.Add(this.picFrame_Bottom_Middle);
            this.pnlFrame_Bottom.Controls.Add(this.picFrame_Bottom_Right);
            this.pnlFrame_Bottom.Controls.Add(this.picFrame_Bottom_Left);
            this.pnlFrame_Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFrame_Bottom.Location = new System.Drawing.Point(0, 553);
            this.pnlFrame_Bottom.Name = "pnlFrame_Bottom";
            this.pnlFrame_Bottom.Size = new System.Drawing.Size(1049, 5);
            this.pnlFrame_Bottom.TabIndex = 3;
            // 
            // picFrame_Bottom_Middle
            // 
            this.picFrame_Bottom_Middle.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picFrame_Bottom_Middle.BackgroundImage")));
            this.picFrame_Bottom_Middle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picFrame_Bottom_Middle.Location = new System.Drawing.Point(36, 0);
            this.picFrame_Bottom_Middle.Name = "picFrame_Bottom_Middle";
            this.picFrame_Bottom_Middle.Size = new System.Drawing.Size(987, 5);
            this.picFrame_Bottom_Middle.TabIndex = 2;
            this.picFrame_Bottom_Middle.TabStop = false;
            // 
            // picFrame_Bottom_Right
            // 
            this.picFrame_Bottom_Right.Dock = System.Windows.Forms.DockStyle.Right;
            this.picFrame_Bottom_Right.Image = ((System.Drawing.Image)(resources.GetObject("picFrame_Bottom_Right.Image")));
            this.picFrame_Bottom_Right.Location = new System.Drawing.Point(1023, 0);
            this.picFrame_Bottom_Right.Name = "picFrame_Bottom_Right";
            this.picFrame_Bottom_Right.Size = new System.Drawing.Size(26, 5);
            this.picFrame_Bottom_Right.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picFrame_Bottom_Right.TabIndex = 2;
            this.picFrame_Bottom_Right.TabStop = false;
            // 
            // picFrame_Bottom_Left
            // 
            this.picFrame_Bottom_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.picFrame_Bottom_Left.Image = ((System.Drawing.Image)(resources.GetObject("picFrame_Bottom_Left.Image")));
            this.picFrame_Bottom_Left.Location = new System.Drawing.Point(0, 0);
            this.picFrame_Bottom_Left.Name = "picFrame_Bottom_Left";
            this.picFrame_Bottom_Left.Size = new System.Drawing.Size(36, 5);
            this.picFrame_Bottom_Left.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picFrame_Bottom_Left.TabIndex = 0;
            this.picFrame_Bottom_Left.TabStop = false;
            // 
            // pnlFrame_Fill
            // 
            this.pnlFrame_Fill.Controls.Add(this.pnlPageAndCondition);
            this.pnlFrame_Fill.Controls.Add(this.splitMenu);
            this.pnlFrame_Fill.Controls.Add(this.mnuToolBar);
            this.pnlFrame_Fill.Controls.Add(this.pnlTop);
            this.pnlFrame_Fill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFrame_Fill.Location = new System.Drawing.Point(5, 9);
            this.pnlFrame_Fill.Name = "pnlFrame_Fill";
            this.pnlFrame_Fill.Size = new System.Drawing.Size(1039, 544);
            this.pnlFrame_Fill.TabIndex = 5;
            // 
            // pnlPageAndCondition
            // 
            this.pnlPageAndCondition.Controls.Add(this.btabMain);
            this.pnlPageAndCondition.Controls.Add(this.splitTopCondition);
            this.pnlPageAndCondition.Controls.Add(this.bConditionPanel1);
            this.pnlPageAndCondition.Controls.Add(this.splitLeftCondition);
            this.pnlPageAndCondition.Controls.Add(this.dynamicConditionbar1);
            this.pnlPageAndCondition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPageAndCondition.Location = new System.Drawing.Point(29, 73);
            this.pnlPageAndCondition.Name = "pnlPageAndCondition";
            this.pnlPageAndCondition.Size = new System.Drawing.Size(1010, 471);
            this.pnlPageAndCondition.TabIndex = 6;
            // 
            // btabMain
            // 
            this.btabMain.AllowDrop = true;
            this.btabMain.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(161)))), ((int)(((byte)(184)))));
            this.btabMain.BssClass = "";
            this.btabMain.CloseImage = null;
            this.btabMain.CloseRollOverImage = null;
            this.btabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btabMain.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.btabMain.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btabMain.FontSizeSet = "11";
            this.btabMain.ImageList = this.imageList1;
            this.btabMain.IsDrawBorder = true;
            this.btabMain.IsFillBorder = false;
            this.btabMain.IsSpace = true;
            this.btabMain.ItemSize = new System.Drawing.Size(95, 27);
            this.btabMain.Key = "";
            this.btabMain.Location = new System.Drawing.Point(228, 109);
            this.btabMain.Margin = new System.Windows.Forms.Padding(0);
            this.btabMain.Name = "btabMain";
            this.btabMain.Padding = new System.Drawing.Point(0, 0);
            this.btabMain.SelectedIndex = 0;
            this.btabMain.Size = new System.Drawing.Size(782, 362);
            this.btabMain.TabBackColor = System.Drawing.Color.White;
            this.btabMain.TabBackImage = null;
            this.btabMain.TabIndex = 3;
            this.btabMain.TabPageClose = false;
            this.btabMain.TabSelectFontColor = System.Drawing.Color.Black;
            this.btabMain.TabSelectLeftImage = ((System.Drawing.Image)(resources.GetObject("btabMain.TabSelectLeftImage")));
            this.btabMain.TabSelectMiddleImage = ((System.Drawing.Image)(resources.GetObject("btabMain.TabSelectMiddleImage")));
            this.btabMain.TabSelectRightImage = ((System.Drawing.Image)(resources.GetObject("btabMain.TabSelectRightImage")));
            this.btabMain.TabSelectRollOverFontColor = System.Drawing.Color.Black;
            this.btabMain.TabUnSelectFontColor = System.Drawing.Color.Black;
            this.btabMain.TabUnSelectLeftImage = ((System.Drawing.Image)(resources.GetObject("btabMain.TabUnSelectLeftImage")));
            this.btabMain.TabUnSelectMiddleImage = ((System.Drawing.Image)(resources.GetObject("btabMain.TabUnSelectMiddleImage")));
            this.btabMain.TabUnSelectRightImage = ((System.Drawing.Image)(resources.GetObject("btabMain.TabUnSelectRightImage")));
            this.btabMain.TabUnSelectRollOverFontColor = System.Drawing.Color.White;
            this.btabMain.TextLeftPosition = 5;
            this.btabMain.UseShadowFont = true;
            this.btabMain.MouseLeave += new System.EventHandler(this.btabMain_MouseLeave);
            this.btabMain.Selected += new System.Windows.Forms.TabControlEventHandler(this.btabMain_Selected);
            this.btabMain.MouseMove += new System.Windows.Forms.MouseEventHandler(this.btabMain_MouseMove);
            this.btabMain.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btabMain_MouseDown);
            this.btabMain.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btabMain_MouseUp);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth16Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(20, 18);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // splitTopCondition
            // 
            this.splitTopCondition.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitTopCondition.Location = new System.Drawing.Point(228, 104);
            this.splitTopCondition.Name = "splitTopCondition";
            this.splitTopCondition.Size = new System.Drawing.Size(782, 5);
            this.splitTopCondition.TabIndex = 7;
            this.splitTopCondition.TabStop = false;
            this.splitTopCondition.Visible = false;
            // 
            // bConditionPanel1
            // 
            this.bConditionPanel1.BottomImage = null;
            this.bConditionPanel1.BottomLeftImage = null;
            this.bConditionPanel1.BssClass = "ConditionPanel";
            this.bConditionPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.bConditionPanel1.DownImage = null;
            this.bConditionPanel1.Key = "";
            this.bConditionPanel1.LeftImage = null;
            this.bConditionPanel1.LeftTopImage = null;
            this.bConditionPanel1.Location = new System.Drawing.Point(228, 0);
            this.bConditionPanel1.Name = "bConditionPanel1";
            this.bConditionPanel1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.bConditionPanel1.RightBottomImage = null;
            this.bConditionPanel1.RightImage = null;
            this.bConditionPanel1.Size = new System.Drawing.Size(782, 104);
            this.bConditionPanel1.TabIndex = 6;
            this.bConditionPanel1.TopImage = null;
            this.bConditionPanel1.TopRightImage = null;
            this.bConditionPanel1.UpImage = null;
            this.bConditionPanel1.Visible = false;
            // 
            // splitLeftCondition
            // 
            this.splitLeftCondition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(223)))), ((int)(((byte)(245)))));
            this.splitLeftCondition.Location = new System.Drawing.Point(223, 0);
            this.splitLeftCondition.Name = "splitLeftCondition";
            this.splitLeftCondition.Size = new System.Drawing.Size(5, 471);
            this.splitLeftCondition.TabIndex = 5;
            this.splitLeftCondition.TabStop = false;
            this.splitLeftCondition.Visible = false;
            this.splitLeftCondition.DoubleClick += new System.EventHandler(this.splitLeftCondition_DoubleClick);
            // 
            // dynamicConditionbar1
            // 
            this.dynamicConditionbar1.AppName = "";
            this.dynamicConditionbar1.Dock = System.Windows.Forms.DockStyle.Left;
            this.dynamicConditionbar1.ExpandAll = false;
            this.dynamicConditionbar1.ImageApplication = null;
            this.dynamicConditionbar1.Location = new System.Drawing.Point(0, 0);
            this.dynamicConditionbar1.Name = "dynamicConditionbar1";
            this.dynamicConditionbar1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.dynamicConditionbar1.PixFix = true;
            this.dynamicConditionbar1.Size = new System.Drawing.Size(223, 471);
            this.dynamicConditionbar1.TabIndex = 4;
            this.dynamicConditionbar1.Visible = false;
            // 
            // splitMenu
            // 
            this.splitMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(223)))), ((int)(((byte)(245)))));
            this.splitMenu.Location = new System.Drawing.Point(24, 73);
            this.splitMenu.Name = "splitMenu";
            this.splitMenu.Size = new System.Drawing.Size(5, 471);
            this.splitMenu.TabIndex = 7;
            this.splitMenu.TabStop = false;
            // 
            // mnuToolBar
            // 
            this.mnuToolBar.AppName = "";
            this.mnuToolBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.mnuToolBar.ExpandAll = true;
            this.mnuToolBar.ImageApplication = null;
            this.mnuToolBar.Location = new System.Drawing.Point(0, 73);
            this.mnuToolBar.Name = "mnuToolBar";
            this.mnuToolBar.PixFix = false;
            this.mnuToolBar.Size = new System.Drawing.Size(24, 471);
            this.mnuToolBar.TabIndex = 2;
            this.mnuToolBar.MenuClick += new EESMainContainer.MenuToolbar.MenuClickDelegate(this.mnuToolBar_MenuClick);
            this.mnuToolBar.MenuDoubleClick += new EESMainContainer.MenuToolbar.MenuClickDelegate(this.mnuToolBar_MenuDoubleClick);
            this.mnuToolBar.LogOutClick += new EESMainContainer.MenuToolbar.LogOutClickDelegate(this.mnuToolBar_LogOutClick);
            // 
            // pnlFrame_Right
            // 
            this.pnlFrame_Right.Controls.Add(this.picFrame_Right_Bottom);
            this.pnlFrame_Right.Controls.Add(this.picFrame_Right_Middle);
            this.pnlFrame_Right.Controls.Add(this.picFrame_Right_Top);
            this.pnlFrame_Right.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlFrame_Right.Location = new System.Drawing.Point(1044, 9);
            this.pnlFrame_Right.Name = "pnlFrame_Right";
            this.pnlFrame_Right.Size = new System.Drawing.Size(5, 544);
            this.pnlFrame_Right.TabIndex = 4;
            // 
            // picFrame_Right_Bottom
            // 
            this.picFrame_Right_Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.picFrame_Right_Bottom.Image = ((System.Drawing.Image)(resources.GetObject("picFrame_Right_Bottom.Image")));
            this.picFrame_Right_Bottom.Location = new System.Drawing.Point(0, 523);
            this.picFrame_Right_Bottom.Name = "picFrame_Right_Bottom";
            this.picFrame_Right_Bottom.Size = new System.Drawing.Size(5, 21);
            this.picFrame_Right_Bottom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picFrame_Right_Bottom.TabIndex = 0;
            this.picFrame_Right_Bottom.TabStop = false;
            // 
            // picFrame_Right_Middle
            // 
            this.picFrame_Right_Middle.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picFrame_Right_Middle.BackgroundImage")));
            this.picFrame_Right_Middle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picFrame_Right_Middle.Location = new System.Drawing.Point(0, 24);
            this.picFrame_Right_Middle.Name = "picFrame_Right_Middle";
            this.picFrame_Right_Middle.Size = new System.Drawing.Size(5, 520);
            this.picFrame_Right_Middle.TabIndex = 0;
            this.picFrame_Right_Middle.TabStop = false;
            // 
            // picFrame_Right_Top
            // 
            this.picFrame_Right_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.picFrame_Right_Top.Image = ((System.Drawing.Image)(resources.GetObject("picFrame_Right_Top.Image")));
            this.picFrame_Right_Top.Location = new System.Drawing.Point(0, 0);
            this.picFrame_Right_Top.Name = "picFrame_Right_Top";
            this.picFrame_Right_Top.Size = new System.Drawing.Size(5, 24);
            this.picFrame_Right_Top.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picFrame_Right_Top.TabIndex = 0;
            this.picFrame_Right_Top.TabStop = false;
            // 
            // pnlFrame_Left
            // 
            this.pnlFrame_Left.Controls.Add(this.picFrame_Left_Bottom);
            this.pnlFrame_Left.Controls.Add(this.picFrame_Left_Middle);
            this.pnlFrame_Left.Controls.Add(this.picFrame_Left_Top);
            this.pnlFrame_Left.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFrame_Left.Location = new System.Drawing.Point(0, 9);
            this.pnlFrame_Left.Name = "pnlFrame_Left";
            this.pnlFrame_Left.Size = new System.Drawing.Size(5, 544);
            this.pnlFrame_Left.TabIndex = 4;
            // 
            // picFrame_Left_Bottom
            // 
            this.picFrame_Left_Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.picFrame_Left_Bottom.Image = ((System.Drawing.Image)(resources.GetObject("picFrame_Left_Bottom.Image")));
            this.picFrame_Left_Bottom.Location = new System.Drawing.Point(0, 523);
            this.picFrame_Left_Bottom.Name = "picFrame_Left_Bottom";
            this.picFrame_Left_Bottom.Size = new System.Drawing.Size(5, 21);
            this.picFrame_Left_Bottom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picFrame_Left_Bottom.TabIndex = 0;
            this.picFrame_Left_Bottom.TabStop = false;
            // 
            // picFrame_Left_Middle
            // 
            this.picFrame_Left_Middle.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picFrame_Left_Middle.BackgroundImage")));
            this.picFrame_Left_Middle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picFrame_Left_Middle.Location = new System.Drawing.Point(0, 24);
            this.picFrame_Left_Middle.Name = "picFrame_Left_Middle";
            this.picFrame_Left_Middle.Size = new System.Drawing.Size(5, 520);
            this.picFrame_Left_Middle.TabIndex = 0;
            this.picFrame_Left_Middle.TabStop = false;
            // 
            // picFrame_Left_Top
            // 
            this.picFrame_Left_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.picFrame_Left_Top.Image = ((System.Drawing.Image)(resources.GetObject("picFrame_Left_Top.Image")));
            this.picFrame_Left_Top.Location = new System.Drawing.Point(0, 0);
            this.picFrame_Left_Top.Name = "picFrame_Left_Top";
            this.picFrame_Left_Top.Size = new System.Drawing.Size(5, 24);
            this.picFrame_Left_Top.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picFrame_Left_Top.TabIndex = 0;
            this.picFrame_Left_Top.TabStop = false;
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // EESMainContainerMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1049, 558);
            this.Controls.Add(this.pnlFrame_Fill);
            this.Controls.Add(this.pnlFrame_Right);
            this.Controls.Add(this.pnlFrame_Left);
            this.Controls.Add(this.pnlFrame_Bottom);
            this.Controls.Add(this.pnlFrame_Top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "EESMainContainerMain";
            this.Load += new System.EventHandler(this.EESMainContainerMain_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.EESMainContainerMain_FormClosing);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop_Fill.ResumeLayout(false);
            this.pnlTop_Fill_Right.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.rpClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpNormal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpMaxium)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rpMinimize)).EndInit();
            this.pnlTop_Left.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picEES)).EndInit();
            this.pnlFrame_Top.ResumeLayout(false);
            this.pnlFrame_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Top_Middle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Top_Right)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Top_Left)).EndInit();
            this.pnlFrame_Bottom.ResumeLayout(false);
            this.pnlFrame_Bottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Bottom_Middle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Bottom_Right)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Bottom_Left)).EndInit();
            this.pnlFrame_Fill.ResumeLayout(false);
            this.pnlPageAndCondition.ResumeLayout(false);
            this.pnlFrame_Right.ResumeLayout(false);
            this.pnlFrame_Right.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Right_Bottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Right_Middle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Right_Top)).EndInit();
            this.pnlFrame_Left.ResumeLayout(false);
            this.pnlFrame_Left.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Left_Bottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Left_Middle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrame_Left_Top)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlTop_Fill;
        private System.Windows.Forms.Panel pnlTop_Left;
        private System.Windows.Forms.PictureBox picEES;
        private RollPictureBoxAlignPanel rpAlign;
        private System.Windows.Forms.Panel pnlTop_Fill_Right;
        private RollPictureBox rpMinimize;
        private RollPictureBox rpClose;
        private RollPictureBox rpMaxium;
        private RollPictureBox rpNormal;
        private System.Windows.Forms.Panel pnlFrame_Top;
        private System.Windows.Forms.PictureBox picFrame_Top_Middle;
        private System.Windows.Forms.PictureBox picFrame_Top_Left;
        private System.Windows.Forms.PictureBox picFrame_Top_Right;
        private System.Windows.Forms.Panel pnlFrame_Bottom;
        private System.Windows.Forms.PictureBox picFrame_Bottom_Right;
        private System.Windows.Forms.PictureBox picFrame_Bottom_Middle;
        private System.Windows.Forms.PictureBox picFrame_Bottom_Left;
        private System.Windows.Forms.Panel pnlFrame_Left;
        private System.Windows.Forms.Panel pnlFrame_Right;
        private System.Windows.Forms.Panel pnlFrame_Fill;
        private BISTel.PeakPerformance.Client.BISTelControl.BTabControl btabMain;
        private MyMenuToolBar myMnuToolBar;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.PictureBox picFrame_Right_Bottom;
        private System.Windows.Forms.PictureBox picFrame_Right_Middle;
        private System.Windows.Forms.PictureBox picFrame_Right_Top;
        private System.Windows.Forms.PictureBox picFrame_Left_Bottom;
        private System.Windows.Forms.PictureBox picFrame_Left_Middle;
        private System.Windows.Forms.PictureBox picFrame_Left_Top;
        private System.Windows.Forms.Panel pnlAppAndMyMenuGap;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Timer timer1;
        private EESMainContainer.DCBar.DynamicConditionbar dynamicConditionbar1;
        private System.Windows.Forms.Splitter splitMenu;
        private System.Windows.Forms.Panel pnlPageAndCondition;
        private System.Windows.Forms.Splitter splitLeftCondition;
        private MenuToolbar mnuToolBar;
        private BISTel.PeakPerformance.Client.BISTelControl.BConditionPanel bConditionPanel1;
        private System.Windows.Forms.Splitter splitTopCondition;

    }
}

