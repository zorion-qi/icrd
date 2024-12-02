namespace BISTel.eSPC.Custom.Page.Common
{
    partial class BTChartUC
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
            #region -- Modify
            MemoryReleaseAction();

            #endregion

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
            BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.ColorList colorList1 = new BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.ColorList();
            BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos.SeriesTypeInfo seriesTypeInfo1 = new BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos.SeriesTypeInfo();
            this.bcht_UnitedChart = new BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.BTeeChart(this.components);
            this.bapnl_Button = new BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel();
            this.menuChartMenu = new System.Windows.Forms.MenuStrip();
            this.menuChartMenuTitle = new System.Windows.Forms.ToolStripMenuItem();
            this.bcbxForceColorByParam = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.bbtnl_UnitedChart = new BISTel.PeakPerformance.Client.BISTelControl.BButtonList();
            this.bcpnl_ChartBase = new System.Windows.Forms.Panel();
            this.bapnl_Button.SuspendLayout();
            this.menuChartMenu.SuspendLayout();
            this.bcpnl_ChartBase.SuspendLayout();
            this.SuspendLayout();
            // 
            // bcht_UnitedChart
            // 
            this.bcht_UnitedChart.AutoScroll = true;
            this.bcht_UnitedChart.AxisDateTimeFormat = null;
            this.bcht_UnitedChart.AxisHoriGridLineCount = 10;
            this.bcht_UnitedChart.ClickAction = BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.BTeeChart.ChartClickAction.DEFAULT;
            this.bcht_UnitedChart.ClickActionCustom = null;
            this.bcht_UnitedChart.DefaultToolTipInfo = null;
            this.bcht_UnitedChart.DeltaValuePointLength = 2;
            this.bcht_UnitedChart.DivideChartType = BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.BTeeChart.DivideType.Height;
            this.bcht_UnitedChart.DivideHeightAtShowGroup = 2;
            this.bcht_UnitedChart.DivideWidthAtShowGroup = 1;
            this.bcht_UnitedChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcht_UnitedChart.HeaderText = "";
            this.bcht_UnitedChart.HighlightSeriesHandler = null;
            this.bcht_UnitedChart.HighlightSeriesTransparency = 80;
            this.bcht_UnitedChart.IsApplyAllCSG = true;
            this.bcht_UnitedChart.IsAutoValueFormatLeftAxis = false;
            this.bcht_UnitedChart.IsAutoValueFormatRightAxis = false;
            this.bcht_UnitedChart.IsCustomLegend = false;
            this.bcht_UnitedChart.IsDrawTooltipSeriesMouseHover = false;
            this.bcht_UnitedChart.IsExponentialFormatLeftAxis = false;
            this.bcht_UnitedChart.IsExponentialFormatRightAxis = false;
            this.bcht_UnitedChart.IsGradient = true;
            this.bcht_UnitedChart.IsHighlightSeries = false;
            this.bcht_UnitedChart.IsKeepToolTip = false;
            this.bcht_UnitedChart.IsMoveToolTip = true;
            this.bcht_UnitedChart.IsShapeSeriesEventDisable = false;
            this.bcht_UnitedChart.IsShowByGroup = false;
            this.bcht_UnitedChart.IsShowByGroupSetAxisBottom = false;
            this.bcht_UnitedChart.IsShowByGroupZoom = false;
            this.bcht_UnitedChart.IsUndoZoom = false;
            this.bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = false;
            this.bcht_UnitedChart.IsUseChartEditor = true;
            this.bcht_UnitedChart.IsVisibleLegendScrollBar = true;
            this.bcht_UnitedChart.IsVisibleShadow = true;
            this.bcht_UnitedChart.LegendPosition = Steema.TeeChart.LegendAlignments.Right;
            this.bcht_UnitedChart.LegendStyle = Steema.TeeChart.LegendStyles.Series;
            this.bcht_UnitedChart.LegendTextStyle = Steema.TeeChart.LegendTextStyles.LeftValue;
            this.bcht_UnitedChart.LegendVisible = true;
            this.bcht_UnitedChart.Location = new System.Drawing.Point(0, 30);
            this.bcht_UnitedChart.Name = "bcht_UnitedChart";
            this.bcht_UnitedChart.OffsetBottom = 20;
            this.bcht_UnitedChart.OffsetLeft = 20;
            this.bcht_UnitedChart.OffsetRight = 20;
            this.bcht_UnitedChart.OffsetTop = 20;
            this.bcht_UnitedChart.SeriesColor = colorList1;
            seriesTypeInfo1.LineWidth = 1;
            seriesTypeInfo1.PointerHeight = 2;
            seriesTypeInfo1.PointerStyle = null;
            seriesTypeInfo1.PointerWidth = 2;
            seriesTypeInfo1.StyleType = "Default";
            this.bcht_UnitedChart.SeriesTypeInformation = seriesTypeInfo1;
            this.bcht_UnitedChart.Size = new System.Drawing.Size(664, 415);
            this.bcht_UnitedChart.TabIndex = 4;
            this.bcht_UnitedChart.TreatNulls = Steema.TeeChart.Styles.TreatNullsStyle.DoNotPaint;
            this.bcht_UnitedChart.XAxisLabel = BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.BTeeChart.XAxisLabelType.VALUE;
            this.bcht_UnitedChart.ZoomDirection = Steema.TeeChart.ZoomDirections.Both;
            // 
            // bapnl_Button
            // 
            this.bapnl_Button.BackColor = System.Drawing.Color.White;
            this.bapnl_Button.BLabelAutoPadding = true;
            this.bapnl_Button.BssClass = "TitleArrPanel";
            this.bapnl_Button.Controls.Add(this.menuChartMenu);
            this.bapnl_Button.Controls.Add(this.bcbxForceColorByParam);
            this.bapnl_Button.Controls.Add(this.bbtnl_UnitedChart);
            this.bapnl_Button.Dock = System.Windows.Forms.DockStyle.Top;
            this.bapnl_Button.IsCondition = true;
            this.bapnl_Button.Key = "";
            this.bapnl_Button.Location = new System.Drawing.Point(0, 0);
            this.bapnl_Button.Name = "bapnl_Button";
            this.bapnl_Button.Padding_Bottom = 5;
            this.bapnl_Button.Padding_Left = 0;
            this.bapnl_Button.Padding_Right = 5;
            this.bapnl_Button.Padding_Top = 5;
            this.bapnl_Button.Size = new System.Drawing.Size(664, 30);
            this.bapnl_Button.Space = 5;
            this.bapnl_Button.TabIndex = 3;
            this.bapnl_Button.Title = "";
            // 
            // menuChartMenu
            // 
            this.menuChartMenu.BackColor = System.Drawing.Color.Transparent;
            this.menuChartMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuChartMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuChartMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuChartMenuTitle});
            this.menuChartMenu.Location = new System.Drawing.Point(0, 0);
            this.menuChartMenu.Name = "menuChartMenu";
            this.menuChartMenu.Size = new System.Drawing.Size(121, 30);
            this.menuChartMenu.TabIndex = 0;
            this.menuChartMenu.Visible = false;
            // 
            // menuChartMenuTitle
            // 
            this.menuChartMenuTitle.Image = global::BISTel.eFDC.Page.Properties.Resources.DropDownButton;
            this.menuChartMenuTitle.Name = "menuChartMenuTitle";
            this.menuChartMenuTitle.Size = new System.Drawing.Size(108, 20);
            this.menuChartMenuTitle.Text = " Additional Info";
            // 
            // bcbxForceColorByParam
            // 
            this.bcbxForceColorByParam.BssClass = "";
            this.bcbxForceColorByParam.IsMultiLanguage = true;
            this.bcbxForceColorByParam.Key = "";
            this.bcbxForceColorByParam.Location = new System.Drawing.Point(126, 3);
            this.bcbxForceColorByParam.Name = "bcbxForceColorByParam";
            this.bcbxForceColorByParam.Size = new System.Drawing.Size(153, 24);
            this.bcbxForceColorByParam.TabIndex = 1;
            this.bcbxForceColorByParam.Text = "Show Color by Parameter";
            this.bcbxForceColorByParam.UseVisualStyleBackColor = true;
            this.bcbxForceColorByParam.Visible = false;
            this.bcbxForceColorByParam.CheckedChanged += new System.EventHandler(this.bcbxForceColorByParamCheckedChanged);
            // 
            // bbtnl_UnitedChart
            // 
            this.bbtnl_UnitedChart.BackColor = System.Drawing.Color.White;
            this.bbtnl_UnitedChart.BssClass = "";
            this.bbtnl_UnitedChart.ButtonHorizontalSpacing = 1;
            this.bbtnl_UnitedChart.ButtonMouseOverStyle = System.Windows.Forms.ButtonState.Normal;
            this.bbtnl_UnitedChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bbtnl_UnitedChart.HorizontalMarginSpacing = 5;
            this.bbtnl_UnitedChart.IsCondition = false;
            this.bbtnl_UnitedChart.Location = new System.Drawing.Point(0, 0);
            this.bbtnl_UnitedChart.MarginSpace = 5;
            this.bbtnl_UnitedChart.Name = "bbtnl_UnitedChart";
            this.bbtnl_UnitedChart.Size = new System.Drawing.Size(664, 30);
            this.bbtnl_UnitedChart.TabIndex = 0;
            this.bbtnl_UnitedChart.ButtonClick += new BISTel.PeakPerformance.Client.BISTelControl.ButtonList.ImageDelegate(this.bbtnl_UnitedChart_ButtonClick);
            // 
            // bcpnl_ChartBase
            // 
            this.bcpnl_ChartBase.BackColor = System.Drawing.Color.White;
            this.bcpnl_ChartBase.Controls.Add(this.bcht_UnitedChart);
            this.bcpnl_ChartBase.Controls.Add(this.bapnl_Button);
            this.bcpnl_ChartBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcpnl_ChartBase.Location = new System.Drawing.Point(0, 0);
            this.bcpnl_ChartBase.Name = "bcpnl_ChartBase";
            this.bcpnl_ChartBase.Size = new System.Drawing.Size(664, 445);
            this.bcpnl_ChartBase.TabIndex = 5;
            // 
            // BTChartUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.bcpnl_ChartBase);
            this.Name = "BTChartUC";
            this.Size = new System.Drawing.Size(664, 445);
            this.bapnl_Button.ResumeLayout(false);
            this.bapnl_Button.PerformLayout();
            this.menuChartMenu.ResumeLayout(false);
            this.menuChartMenu.PerformLayout();
            this.bcpnl_ChartBase.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private BISTel.PeakPerformance.Client.BISTelControl.BButtonList bbtnl_UnitedChart;
        private BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel bapnl_Button;
        private BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.BTeeChart bcht_UnitedChart;
        private System.Windows.Forms.Panel bcpnl_ChartBase;
        private System.Windows.Forms.MenuStrip menuChartMenu;
        private System.Windows.Forms.ToolStripMenuItem menuChartMenuTitle;
        private PeakPerformance.Client.BISTelControl.BCheckBox bcbxForceColorByParam;
    }
}

