using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Xml;

using Steema.TeeChart.Styles;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles;

using BISTel.eFDC.Common;
using BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar;
using BISTel.eFDC.Page.Admin.DataRestriction.Data;
using BISTel.eFDC.Page.Common.MessageInterface;
using BISTel.eFDC.Page.Common.Popup;
using BISTel.eFDC.Page.View.Popup;
using BISTel.eFDC.Page.Common;
using TraceTrxDataParse = BISTel.eSPC.Custom.Page.Common.TraceTrxDataParse;
using BTChartUC = BISTel.eSPC.Custom.Page.Common.BTChartUC;

namespace BISTel.eSPC.Custom.Page.View
{
    public partial class LotHistoryViewUC : BasePageUCtrl
    {
        #region : Field

        private Page.Common.TraceTrxDataParse traceTrxDataParse;
        private Popup.AlarmFaultWarningListPopup _AlarmListPopup; //= new Popup.AlarmFaultWarningListPopup();

        private Initialization _initialization;

        private LinkedList _condition = new LinkedList();
        
        //kal : Phase2 Metrology Result Visualization
        private LinkedList _llstMetData = new LinkedList();
        private LinkedList _dsPopupCondition;

        private SortedList _slParamColumnIndex = new SortedList();
        private SortedList _slDrawBtnList = new SortedList();
        
        private Hashtable _htAlarmColorLine = new Hashtable();
        private Hashtable _htFaultColorLine = new Hashtable();
        private Hashtable _htWarningColorLine = new Hashtable();

        private DataSet _dsSearchLot;
        private DataSet _dsLotInfo;
        private DataSet _dsSingleParamData;
        private DataSet _dsMultiParamData;
        private DataSet _dsTwoParamData;
        private DataSet _dsAllHistory = new DataSet();
        private DataSet _dsTempFileData;

        //#MEMORY
        TraceTrxDataInfo _traceTrxDataInfo = new TraceTrxDataInfo();
        private bool _useTraceDataForMemroy;

        private bool _defaultTab;
               
        private DataSet _dsMetrology;

        private DateTime _dttFaultTime = DateTime.MinValue;
        private DateTime _dttStartTime = DateTime.MinValue;
        private DateTime _dttEndTime = DateTime.MinValue;


        private string _sFirstParam = "";
        private string _sSecondParam = "";
        private bool _bSpecExist = false;
        private bool _bTempData = false;
        private bool _bShowTraceDataButton = true;
        private bool _bShowMsg = false; //2010.02.18 by Zoe : Loading창 한번만 나오도록 추가

        private int _iSelectColIndex = 0;
        private int _iParamRawidColIndex = 0;
        private int _iSpecExistColIndex = 0;
        private int _iRightColIndex = 0;
        private int _iParamNameColIndex = 0;
        private int _iParamKeyColIndex = 0;
        private int _iParamAliasColIndex = 0;
        private int _iParamUnitColIndex = 0;
        private int _iEqpModuleIDColIndex = 0;

        private int _nTabIndex = 0;

        private double _dMinAxes = 0.0;
        private double _dMaxAxes = 0.0;
        private double _dAxesSize = 0.0;

        private ArrayList alEqpParamAlias = new ArrayList();
        private ArrayList alEqpParamAlias_Single = new ArrayList();
        private ArrayList alEqpParamAlias_TrendChart = new ArrayList();
        private ArrayList alSpecParamAlias = new ArrayList();
        private ArrayList alFaultParamAlias = new ArrayList();
        //[2011.09.27 - Dylan] List of warning parameters
        private ArrayList alWarningParamAlias = new ArrayList();

        public delegate void LoadPageHandler(string name, LinkedList pageInfo);
        public event LoadPageHandler LoadPage;

        public event CancelEventHandler Cancel;

        private TIBConfig _tibClientConfig = null;
        private TIBConfig _tibServerConfig = null;

        private ActiveMQConfig _amqClientConfig = null;
        private ActiveMQConfig _amqServerConfig = null;

        private RocketMQConfig _rmqClientConfig = null;
        private RocketMQConfig _rmqServerConfig = null;


        private string _MsgBusType = null;
        private int _iDefaultTimeout = 100000;

        private Control _parentControl;

        private bool _isMultiSeriesChanged = false;
        private ArrayList _multiSeriesList = new ArrayList();

        private bool _isSeriesChanged = false;
        private ArrayList _seriesList = new ArrayList();

        private SolidBrush foreColorBrush_bcboParam;
        private SolidBrush foreColorBrush_cboFirstParam;
        private SolidBrush foreColorBrush_cboSecondParam;

        private bool _isAlarmTracePopup = true;
        private DataSet _dsNoAlarmTraceSearchLot = null;

        private Dictionary<string, List<string>> _seriesPairListSingle = new Dictionary<string, List<string>>();
        private Dictionary<string, List<string>> _seriesPairListMulti = new Dictionary<string, List<string>>();

        private bool _isDrawTraceDataBySummary = false;
        private string _strKeyforSearch = "";

        private List<int> _selectedRows = new List<int>();

        #endregion

        #region : Property

        public LinkedList SearchCondition
        {
            get { return _condition; }
            set { _condition = value; }
        }

        public DataSet SelectedLotData
        {
            get { return _dsSearchLot; }
            set { _dsSearchLot = value; }
        }
        
        public DataSet LotInfo
        {
            get { return _dsLotInfo; }
            set { _dsLotInfo = value; }
        }

        public bool ShowTraceDataButton
        {
            get { return _bShowTraceDataButton; }
            set { _bShowTraceDataButton = value; }
        }

        public Control ParentControl
        {
            set { _parentControl = value; }
        }

        public bool IsAlarmTracePopup
        {
            get { return this._isAlarmTracePopup; }
            set { this._isAlarmTracePopup = value; }
        }

        public bool IsDrawTraceDataBySummary
        {
            get { return this._isDrawTraceDataBySummary; }
            set { this._isDrawTraceDataBySummary = value; }
        }

        public string StrKeyforSearch
        {
            get { return this._strKeyforSearch; }
            set { this._strKeyforSearch = value; }
        }

        public bool IsTempHistory { get; set; }

        private DataRestriction _dataRestrictionFilter = null;
        public DataRestriction DataRestrictionFilter
        {
            set { _dataRestrictionFilter = value; }
            get
            {
                if (_dataRestrictionFilter == null)
                {
                    _dataRestrictionFilter = DataRestriction.GetInstance();
                    _dataRestrictionFilter.LoadFilter(this.sessionData);
                }
                return _dataRestrictionFilter;
            }
        }

        #endregion

        #region : Initialization

        public LotHistoryViewUC()
        {
            InitializeComponent();
        }

        public void InitializePage()
        {
            InitializeVariable();
            InitializeBSpread();
            InitializeButtonList();
            InitializeChart();

            btctlChart.SelectedIndex = 0;
            _nTabIndex = 0;
        }

        public void InitializeVariable()
        {
            _initialization = new Initialization();
            _initialization.InitializePath();

            _iDefaultTimeout = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.Timeout;

            bcboParam.DrawMode = DrawMode.OwnerDrawFixed;
            bcboFirstParam.DrawMode = DrawMode.OwnerDrawFixed;
            bcboSecondParam.DrawMode = DrawMode.OwnerDrawFixed;

            bcboParam.SelectedIndexChanged += new EventHandler(bcboParam_SelectedIndexChanged);

            // Configuration.xml
            string sConfigData = BISTel.PeakPerformance.Client.CommonLibrary.Configuration.getInstance().CustomConfig("fdc_use_tracedataformemory");
            _useTraceDataForMemroy = sConfigData.ToLower() == "true" ? true : false;

            string sTabConfigData = BISTel.PeakPerformance.Client.CommonLibrary.Configuration.getInstance().CustomConfig("fdc_lothistory_trace_data_chart_default_tab_is_multi");
            _defaultTab = sTabConfigData.ToLower() == "true" ? true : false;
        }

        public void InitializeButtonList()
        {
            if (ShowTraceDataButton)
            {
                _initialization.InitializeButtonList(bbtnlDrawChart, ref bsprTraceParam, Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC, Definition.BUTTON_KEY_DRAW_CHART, sessionData, ApplicationName);
            }
            else
            {
                _initialization.InitializeButtonList(bbtnlDrawChart, ref bsprTraceParam, Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC, Definition.BUTTON_KEY_DRAW_CHART_POPUP, sessionData, ApplicationName);
            }

            FunctionName = Definition.FUNC_KEY_LOT_HISTORY;
            ApplyAuthory(bbtnlDrawChart);
        }

        public void InitializeBSpread()
        {
            _slParamColumnIndex = new SortedList();
            _slParamColumnIndex = _initialization.InitializeColumnHeader(ref bsprTraceParam, Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC, false, Definition.PAGE_KEY_TRACE_PARAMETER);
            bsprTraceParam.UseHeadColor = true;

            _initialization.SetCheckColumnHeader(bsprTraceParam, 0);

            //-------------------------------------------------------------------
            string sSelectColName = MultiLanguageHandler.getInstance().GetVariable(Definition.COL_HEADER_KEY_V_SELECT);
            _iSelectColIndex = (int)_slParamColumnIndex[sSelectColName];

            string sParamRawidColName = MultiLanguageHandler.getInstance().GetVariable(Definition.COL_HEADER_KEY_PARAM_RAWID);
            _iParamRawidColIndex = (int)_slParamColumnIndex[sParamRawidColName];

            string sParamKeyColName = MultiLanguageHandler.getInstance().GetVariable(Definition.COL_HEADER_KEY_PARAM_KEY);
            _iParamKeyColIndex = (int)_slParamColumnIndex[sParamKeyColName];

            string sParamAliasColName = MultiLanguageHandler.getInstance().GetVariable(Definition.COL_HEADER_KEY_PARAM_ALIAS);
            _iParamAliasColIndex = (int)_slParamColumnIndex[sParamAliasColName];

            string sParamUnitColName = MultiLanguageHandler.getInstance().GetVariable(Definition.COL_HEADER_KEY_UNIT);
            _iParamUnitColIndex = (int)_slParamColumnIndex[sParamUnitColName];

            string sSpecExistColName = MultiLanguageHandler.getInstance().GetVariable(Definition.COL_HEADER_KEY_SPEC);
            _iSpecExistColIndex = (int)_slParamColumnIndex[sSpecExistColName];

            string sParamNameColName = MultiLanguageHandler.getInstance().GetVariable(Definition.COL_HEADER_KEY_PARAMETER);
            _iParamNameColIndex = (int)_slParamColumnIndex[sParamNameColName];

            string sRightColName = MultiLanguageHandler.getInstance().GetVariable(Definition.COL_HEADER_KEY_RIGHT);
            _iRightColIndex = (int)_slParamColumnIndex[sRightColName];
        }

        public void InitializeChart()
        {
            //==========================
            // Single Chart
            //==========================
            uchartSingle.Pagekey = Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC;
            uchartSingle.Itemkey = Definition.CHART; //Definition.SINGLE_CHART;
            uchartSingle.ToolTipItemkey = Definition.CHART; //Definition.SINGLE_CHART;
            //P3-3556 - [eFDC] FaultAlarmReport=>Trace Data PopUp=>User Comment Button Error 2010.10.19 by ANDREW KO
            uchartSingle.PageInfo(sessionData.GetXml(), string.Empty, URL, Port, string.Empty, string.Empty, string.Empty, string.Empty);
            uchartSingle.Get_Chart().MergeInformation.ColumnStringForUniqueRow = Definition.BLOB_FIELD_NAME_TIME + "|" + Definition.BLOB_FIELD_NAME_LOTID + "|" + Definition.BLOB_FIELD_NAME_SUBSTRATEID + "|" + Definition.BLOB_FIELD_NAME_SLOT + "|" + Definition.BLOB_FIELD_NAME_RECIPE;

            // [FDC-2234] Modified by Dylan (2012.02.14)
            uchartSingle.Get_Chart().MergeInformation.FieldNameForTargetColumn = Definition.BLOB_FIELD_NAME_PARAM_ALIAS;
            uchartSingle.Get_Chart().MergeInformation.FieldNameForColumnValue = Definition.BLOB_FIELD_NAME_PARAM_VALUE;

            uchartSingle.ForceColorByParameterVisible = true;

            //==========================
            // Trend Chart
            //==========================
            uchartTrendChart.Pagekey = Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC;
            uchartTrendChart.Itemkey = Definition.CHART; //Definition.MULTI_CHART;
            uchartTrendChart.ToolTipItemkey = Definition.CHART; //Definition.MULTI_CHART;
            //P3-3556 - [eFDC] FaultAlarmReport=>Trace Data PopUp=>User Comment Button Error 2010.10.19 by ANDREW KO
            uchartTrendChart.PageInfo(sessionData.GetXml(), string.Empty, URL, Port, string.Empty, string.Empty, string.Empty, string.Empty);
            uchartTrendChart.Get_Chart().MergeInformation.ColumnStringForUniqueRow = Definition.BLOB_FIELD_NAME_TIME + "|" + Definition.BLOB_FIELD_NAME_LOTID + "|" + Definition.BLOB_FIELD_NAME_SUBSTRATEID + "|" + Definition.BLOB_FIELD_NAME_SLOT + "|" + Definition.BLOB_FIELD_NAME_RECIPE;
            // [FDC-2234] Modified by Dylan (2012.02.14)
            uchartTrendChart.Get_Chart().MergeInformation.FieldNameForTargetColumn = Definition.BLOB_FIELD_NAME_PARAM_ALIAS;
            uchartTrendChart.Get_Chart().MergeInformation.FieldNameForColumnValue = Definition.BLOB_FIELD_NAME_PARAM_VALUE;

            uchartTrendChart.ForceColorByParameterVisible = true;


            //==========================
            // Param to Param Chart
            //==========================
            uchartParamToParam.Pagekey = Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC;
            uchartParamToParam.Itemkey = Definition.PARAM_CHART;
            uchartParamToParam.ToolTipItemkey = Definition.PARAM_CHART;
            uchartParamToParam.UseAdditionalTool = false;
            //P3-3556 - [eFDC] FaultAlarmReport=>Trace Data PopUp=>User Comment Button Error 2010.10.19 by ANDREW KO
            uchartParamToParam.PageInfo(sessionData.GetXml(), "", URL, Port, string.Empty, string.Empty, string.Empty, string.Empty);
            uchartParamToParam.Get_Chart().IsCustomLegend = false;

            //==========================
            // Chart Events
            //==========================
            uchartSingle.ConfigurableTooltip += new MoreInformationEventHandler(uchartSingle_ConfigurableTooltip);
            uchartSingle.Get_Chart().Chart.ClickSeries += new Steema.TeeChart.TChart.SeriesEventHandler(SingleChart_ClickSeries);
            uchartSingle.GetCurrentSeriesList += new BTChartUC.GetCurrentSeriesListHandler(uchartSingle_GetCurrentSeriesList);
            uchartSingle.ClickChartMenuItem += new BTChartUC.ChartMenuEventHandler(ClickChartMenuItem);
            uchartSingle.GetSeriesInfo += new BTChartUC.GetSeriesInfoHandler(uchart_GetSeriesInfo);
            uchartSingle.GetXAxisAlignedSeries += new BTChartUC.GetXAxisAlignedSeriesEventHandler(uchart_GetXAxisAlignedSeries);

            uchartTrendChart.AfterClickButtonList += new BTChartUC.DataButtonClickEventHandler(uchartTrendChart_AfterClickButtonList);
            uchartTrendChart.GetChartDataSet += new BTChartUC.GetChartDataSetHandler(uchartTrendChart_GetChartDataSet);
            uchartTrendChart.Get_Chart().Chart.ClickSeries += new Steema.TeeChart.TChart.SeriesEventHandler(MultiChart_ClickSeries);
            uchartTrendChart.GetCurrentSeriesList += new BTChartUC.GetCurrentSeriesListHandler(uchartTrendChart_GetCurrentSeriesList);
            uchartTrendChart.ConfigurableTooltip += new MoreInformationEventHandler(uchartTrendChart_ConfigurableTooltip);
            uchartTrendChart.ClickChartMenuItem += new BTChartUC.ChartMenuEventHandler(ClickChartMenuItem);
            uchartTrendChart.GetSeriesInfo += new BTChartUC.GetSeriesInfoHandler(uchart_GetSeriesInfo);
            uchartTrendChart.GetXAxisAlignedSeries += new BTChartUC.GetXAxisAlignedSeriesEventHandler(uchartTrendChart_GetXAxisAlignedSeries);

            // Additional Info Menu
            uchartSingle.ShowChartMenu();
            uchartTrendChart.ShowChartMenu();

            if (DataRestrictionFilter.IsDataRestiction)
            {
                uchartSingle.RemoveChartMenuItemByKey(Definition.CHART_MENU_ALARM_LIST);
                uchartTrendChart.RemoveChartMenuItemByKey(Definition.CHART_MENU_ALARM_LIST);
            }

            // FDC-2518 - Button Authority 추가.
            this.uchartSingle.ApplyAuthory(this.ApplicationName, this.FunctionName, this.sessionData);
            this.uchartTrendChart.ApplyAuthory(this.ApplicationName, this.FunctionName, this.sessionData);
            this.uchartParamToParam.ApplyAuthory(this.ApplicationName, this.FunctionName, this.sessionData);
        }

        #endregion

        #region : Override

        public override void PageInit()
        {
            //condition type을 확인
            CommonCodeData codeData = new CommonCodeData();
            KeyOfPage = codeData.GetConditionType(GetType().ToString());

            InitializePage();
        }

        #endregion

        #region : Event Handler

        private void uchartSingle_ConfigurableTooltip(object sender, BISTel.PeakPerformance.Client.CommonLibrary.EventArguments.MoreInformationEventArgs mifea)
        {
            if (_parentControl != null && _parentControl is LotHistoryViewPUC)
            {
                LotHistoryViewPUC bc = (LotHistoryViewPUC)_parentControl;
                bc.CallInvokeMoreInformation(mifea);
            }
            else
            {
                InvokeMoreInformation(mifea);
            }
        }

        private void uchartTrendChart_ConfigurableTooltip(object sender, BISTel.PeakPerformance.Client.CommonLibrary.EventArguments.MoreInformationEventArgs mifea)
        {
            if (_parentControl != null && _parentControl is LotHistoryViewPUC)
            {
                LotHistoryViewPUC bc = (LotHistoryViewPUC)_parentControl;
                bc.CallInvokeMoreInformation(mifea);
            }
            else
            {
                InvokeMoreInformation(mifea);
            }
        }

        private void uchartTrendChart_GetCurrentSeriesList(ArrayList seriesList)
        {
            if (seriesList != null)
            {
                _isMultiSeriesChanged = true;
                _multiSeriesList = seriesList;
            }
            else
            {
                _isMultiSeriesChanged = false;
                _multiSeriesList.Clear();
            }
        }

        private void uchartSingle_GetCurrentSeriesList(ArrayList seriesList)
        {
            bcbViewSpec.Checked = false;

            if (seriesList != null)
            {
                _isSeriesChanged = true;
                _seriesList = seriesList;
            }
            else
            {
                _isSeriesChanged = false;
                _seriesList.Clear();
            }
        }

        private void SingleChart_ClickSeries(object sender, Series s, int valueIndex, MouseEventArgs e)
        {
            if (s.GetType() == typeof(Line) && s.Title.Contains("[EVENT"))
            {
                SeriesInfo info = uchartSingle.Get_Chart().GetSeriesInfo(s);
                DataTable seriesTable = info.SeriesData;
                DateTime time = (DateTime)seriesTable.Rows[0]["X"];
            }
        }

        private void MultiChart_ClickSeries(object sender, Series s, int valueIndex, MouseEventArgs e)
        {
            if (s.GetType() == typeof(Line) && s.Title.Contains("[EVENT"))
            {
                SeriesInfo info = uchartTrendChart.Get_Chart().GetSeriesInfo(s);
                DataTable seriesTable = info.SeriesData;
                DateTime time = (DateTime)seriesTable.Rows[0]["X"];
            }
        }

        private void uchartTrendChart_GetChartDataSet(DataSet ds)
        {
            // check 해제
            UncheckSpecSelect(_iSpecExistColIndex, -1);
            UncheckSpecSelect(_iRightColIndex, -1);
        }

        private void uchartTrendChart_AfterClickButtonList(string name)
        {
            if (name.ToUpper() == Definition.BUTTON_KEY_CHART_SERIES_GROUPING)
            {
                SortedList<string, string> paramUnitMap = new SortedList<string, string>();

                ArrayList alCheckedList = bsprTraceParam.GetCheckedList(0);
                foreach (int checkedIndex in alCheckedList)
                {
                    string key = bsprTraceParam.GetCellValue(checkedIndex, _iParamKeyColIndex).ToString();
                    if (!paramUnitMap.ContainsKey(key))
                    {
                        string value = bsprTraceParam.GetCellValue(checkedIndex, _iParamUnitColIndex).ToString();
                        paramUnitMap.Add(key, value);
                    }
                }

                uchartTrendChart.RefreshChartUnitMarkAxes(paramUnitMap);
            }
        }

        private void btctlChart_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (btctlChart.SelectedTab.Name.ToString().ToUpper() == Definition.CONDITION_KEY_SINGLE_TAB)
            {
                _dMinAxes = uchartSingle.Get_Chart().Chart.Axes.Left.Minimum;
                _dMaxAxes = uchartSingle.Get_Chart().Chart.Axes.Left.Maximum;
                _dAxesSize = _dMaxAxes - _dMinAxes;

                alEqpParamAlias = alEqpParamAlias_Single;
            }
            else if (btctlChart.SelectedTab.Name.ToString().ToUpper() == Definition.CONDITION_KEY_TRENDCHART_TAB)
            {
                _dMinAxes = uchartTrendChart.Get_Chart().Chart.Axes.Left.Minimum;
                _dMaxAxes = uchartTrendChart.Get_Chart().Chart.Axes.Left.Maximum;
                _dAxesSize = _dMaxAxes - _dMinAxes;

                alEqpParamAlias = alEqpParamAlias_TrendChart;
            }

            ClearSingleChartColorLine();
            ClearTrendChartColorLine();

            _htAlarmColorLine.Clear();
            _htFaultColorLine.Clear();
            _htWarningColorLine.Clear();

            _nTabIndex = btctlChart.SelectedIndex;
        }

        #region : Combo DrawItem

        //Single Parameter combo box
        private void bcboParam_DrawItem(object sender, DrawItemEventArgs e)
        {
            // 2010.03.17 by Zoe : [P3-1349 - [eFDC] Lot History의 Trace Data Chart의 Combo Box 표시 형식 개선 
            if (e.Index < 0)
            {
                return;
            }

            Brush brush;

            if (foreColorBrush_bcboParam == null)
            {
                foreColorBrush_bcboParam = new SolidBrush(e.ForeColor);
            }
            else if (foreColorBrush_bcboParam.Color != e.ForeColor)
            {
                // The control's ForeColor has changed, so dispose of the cached brush and
                // create a new one.
                foreColorBrush_bcboParam.Dispose();
                foreColorBrush_bcboParam = new SolidBrush(e.ForeColor);
            }

            string str = bcboParam.GetItemText(bcboParam.Items[e.Index]);

            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                brush = SystemBrushes.HighlightText;
            }
            else if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
            {
                brush = SystemBrushes.HighlightText;
            }
            else // P3-1396  Single Para의 Bcombo 색변환 - 2010.6.15 by Andrew Ko
            {
                brush = Brushes.Black;
                if (alSpecParamAlias.Contains(str))
                {
                    brush = Brushes.Blue;
                    if (alFaultParamAlias.Contains(str))
                    {
                        brush = Brushes.Red;
                    }
                    //  [2011.09.27 - Dylan] coloring the warning parameters
                    else if (alWarningParamAlias.Contains(str))
                    {
                        brush = Brushes.DarkGoldenrod;
                    }
                }
                else if (alFaultParamAlias.Contains(str))
                {
                    brush = Brushes.Red;
                }
                //  [2011.09.27 - Dylan] coloring the warning parameters
                else if (alWarningParamAlias.Contains(str))
                {
                    brush = brush = Brushes.DarkGoldenrod;
                }
            }

            e.DrawBackground();
            e.Graphics.DrawString(str, e.Font, brush, e.Bounds);
            e.DrawFocusRectangle();
        }

        //Param to Param (First Param) combo box
        private void cboFirstParam_DrawItem(object sender, DrawItemEventArgs e)
        {
            // 2010.03.17 by Zoe : [P3-1349 - [eFDC] Lot History의 Trace Data Chart의 Combo Box 표시 형식 개선 
            if (e.Index < 0)
            {
                return;
            }

            Brush brush;

            if (foreColorBrush_cboFirstParam == null)
            {
                foreColorBrush_cboFirstParam = new SolidBrush(e.ForeColor);
            }
            else if (foreColorBrush_cboFirstParam.Color != e.ForeColor)
            {
                // The control's ForeColor has changed, so dispose of the cached brush and
                // create a new one.
                foreColorBrush_cboFirstParam.Dispose();
                foreColorBrush_cboFirstParam = new SolidBrush(e.ForeColor);
            }

            string str = bcboParam.GetItemText(bcboParam.Items[e.Index]);

            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                brush = SystemBrushes.HighlightText;
            }
            else if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
            {
                brush = SystemBrushes.HighlightText;
            }
            else // P3-1396  Multi Para의 Bcombo 색변환 - 2010.6.15 by Andrew Ko
            {
                brush = Brushes.Black;
                if (alSpecParamAlias.Contains(str))
                {
                    brush = Brushes.Blue;
                    if (alFaultParamAlias.Contains(str))
                    {
                        brush = Brushes.Red;
                    }
                    //  [2011.09.27 - Dylan] coloring the warning parameters
                    else if (alWarningParamAlias.Contains(str))
                    {
                        brush = Brushes.DarkGoldenrod;
                    }
                }
                else if (alFaultParamAlias.Contains(str))
                {
                    brush = Brushes.Red;
                }
                //  [2011.09.27 - Dylan] coloring the warning parameters
                else if (alWarningParamAlias.Contains(str))
                {
                    brush = brush = Brushes.DarkGoldenrod;
                }
            }

            e.DrawBackground();
            e.Graphics.DrawString(str, e.Font, brush, e.Bounds);
            e.DrawFocusRectangle();
        }

        //Param to Param (Second Param) combo box
        private void cboSecondParam_DrawItem(object sender, DrawItemEventArgs e)
        {
            // 2010.03.17 by Zoe : [P3-1349 - [eFDC] Lot History의 Trace Data Chart의 Combo Box 표시 형식 개선 
            if (e.Index < 0)
            {
                return;
            }

            Brush brush;

            if (foreColorBrush_cboSecondParam == null)
            {
                foreColorBrush_cboSecondParam = new SolidBrush(e.ForeColor);
            }
            else if (foreColorBrush_cboSecondParam.Color != e.ForeColor)
            {
                // The control's ForeColor has changed, so dispose of the cached brush and
                // create a new one.
                foreColorBrush_cboSecondParam.Dispose();
                foreColorBrush_cboSecondParam = new SolidBrush(e.ForeColor);
            }

            string str = bcboParam.GetItemText(bcboParam.Items[e.Index]);

            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                brush = SystemBrushes.HighlightText;
            }
            else if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
            {
                brush = SystemBrushes.HighlightText;
            }
            else // P3-1396  Multi Para의 Bcombo 색변환 - 2010.6.15 by Andrew Ko
            {
                brush = Brushes.Black;
                if (alSpecParamAlias.Contains(str))
                {
                    brush = Brushes.Blue;
                    if (alFaultParamAlias.Contains(str))
                    {
                        brush = Brushes.Red;
                    }
                    //  [2011.09.27 - Dylan] coloring the warning parameters
                    else if (alWarningParamAlias.Contains(str))
                    {
                        brush = Brushes.DarkGoldenrod;
                    }
                }
                else if (alFaultParamAlias.Contains(str))
                {
                    brush = Brushes.Red;
                }
                //  [2011.09.27 - Dylan] coloring the warning parameters
                else if (alWarningParamAlias.Contains(str))
                {
                    brush = Brushes.DarkGoldenrod;
                }
            }

            e.DrawBackground();
            e.Graphics.DrawString(str, e.Font, brush, e.Bounds);
            e.DrawFocusRectangle();
        }

        #endregion

        #region : Single Param

        private void ccboSubstrate_TextChanged(object sender, EventArgs e)
        {
            if (ccboSubstrate.Text == string.Empty)
            {
                return;
            }

            ccboSlot.Text = string.Empty;
        }

        private void ccboSlot_TextChanged(object sender, EventArgs e)
        {
            if (ccboSlot.Text == string.Empty)
            {
                return;
            }

            ccboSubstrate.Text = string.Empty;
        }

        //   View SPEC check box가 check 되어 있으면 SPEC을 그린다.
        private void bcbViewSpec_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (bcbViewSpec.Checked)
                {
                    if (_dsSingleParamData == null)
                    {
                        MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(Definition.MSG_KEY_NO_DATA_TO_DRAW));
                        bcbViewSpec.Checked = false;
                        return;
                    }

                    _bSpecExist = true;

                    bool bShowMsg = false;
                    if (!_bShowMsg)
                    {
                        //MsgShow("LOADING DATA");
                        EESProgressBar.ShowProgress(this, "DRAWING SPEC", false);
                        _bShowMsg = true;
                        bShowMsg = true;
                    }

                    //Spec 삭제
                    string[] allSeriesName = GetAllSeriesName(uchartSingle, bcboParam.SelectedValue.ToString());

                    uchartSingle.ClearSeriesSpec();

                    if (_dsSingleParamData != null && allSeriesName != null && allSeriesName.Length > 0)
                    {
                        uchartSingle.DrawSeriesSpec(allSeriesName, false);
                    }

                    if (bShowMsg)
                    {
                        EESProgressBar.CloseProgress(this);
                        _bShowMsg = false;
                    }
                }
                else
                {
                    _bSpecExist = false;

                    if (_dsSingleParamData != null && _dsSingleParamData.Tables.Contains(bcboParam.SelectedValue.ToString()))
                    {
                        uchartSingle.ClearSeriesSpec();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private void bbtnSingleDrawChart_Click(object sender, EventArgs e)
        {
            DrawSingleChart(true);
        }

        private void bcboParam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bcboParam.DataSource != null)
            {
                bcbViewSpec.Checked = false;

                DrawSingleChart(false);

                bcboParam.Focus();
            }
        }

        #endregion

        #region : Trend Chart

        private void bbtnlDrawChart_ButtonClick(string name)
        {
            if (name.ToUpper() == Definition.BUTTON_KEY_DRAW_CHART)
            {
                if (bsprTraceParam.GetCheckedList(0).Count <= 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_PARAMETER));
                    return;
                }

                uchartTrendChart.Clear();

                _htAlarmColorLine.Clear();
                _htFaultColorLine.Clear();
                _htWarningColorLine.Clear();

                _isMultiSeriesChanged = false;
                _multiSeriesList.Clear();

                if (_dsMetrology != null)
                {
                    _dsMetrology.Dispose();
                    _dsMetrology = null;
                }

                DrawChartButtonClick();
            }
            else if (name == Definition.BUTTON_KEY_FDC_METROLOGY)
            {
                //kal : Phase2 Metrology Result Visualization

                List<BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos.SeriesInfo> lSeries = uchartTrendChart.Get_Chart().GetAllSeriesInfos();//.GetAllSeries();
                if (lSeries.Count > 0)
                {
                    MetrologyDataPopup metrologyDataPopup = new MetrologyDataPopup();
                    metrologyDataPopup.SetConditionData(_llstMetData);
                    metrologyDataPopup.ShowDialog();
                }
                else
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NOTHING_HISTORY_DATA));
                }

            }
            else if (name == Definition.BUTTOM_KEY_LINK_TRACE_DATA)
            {
                //Trace Data Page와 연계

                // Get Temp History 에서는 데이터가 없음
                if (IsTempHistory)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_ERROR_NO_TRACE_DATA_TEMP_HISTORY));
                    return;
                }

                //Param을 선택해야함
                if (bsprTraceParam.GetCheckedList(_iSelectColIndex).Count <= 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_PARAMETER));
                    return;
                }

                ArrayList alSelList = bsprTraceParam.GetCheckedList(_iSelectColIndex);
                ArrayList alParamList = new ArrayList();

                for (int i = 0; i < alSelList.Count; i++)
                {
                    string param = bsprTraceParam.ActiveSheet.GetValue((int)alSelList[i], _iParamAliasColIndex).ToString();
                    alParamList.Add(param);
                }

                // Copy Condition
                LinkedList makeCondition = new LinkedList();
                for (int i = 0; i < _condition.Count; i++)
                {
                    object key = _condition.GetKey(i);
                    object val = _condition[key];

                    if (val != null && val.GetType() == typeof(DataTable))
                    {
                        DataTable temp = ((DataTable)val).Copy();
                        makeCondition.Add(key, temp);
                    }
                    else
                    {
                        makeCondition.Add(key, val);
                    }
                }

                // 2010.03.18 by Zoe : [P3-1548] - Lot History에 TraceData로 넘길 때 Error 
                LinkedList pageInfo = new LinkedList();
                pageInfo.Add("MESSAGE_TYPE", "DATA_PREPROCESSING");

                string[] locationInfo = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ID].ToString().Split(':')[0].Split('/');
                // Site = 0, Fab = 1, Line = 2, Area = 3
                if (locationInfo.Length == 4)
                {
                    string site = locationInfo[0];
                    string fab = locationInfo[1];
                    string line = locationInfo[2];
                    string area = locationInfo[3];

                    // SITE
                    if (!makeCondition.Contains(Definition.CONDITION_SEARCH_KEY_SITE))
                    {
                        DataTable makeSite = new DataTable();
                        makeSite.Columns.Add(Definition.CONDITION_SEARCH_KEY_VALUEDATA, typeof(string));
                        makeSite.Columns.Add(Definition.CONDITION_SEARCH_KEY_DISPLAYDATA, typeof(string));
                        makeSite.Columns.Add(Definition.CONDITION_SEARCH_KEY_CHECKED, typeof(string));
                        makeSite.Columns.Add(Definition.CONDITION_KEY_SITE, typeof(string));

                        DataRow newRow = makeSite.NewRow();
                        newRow[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = site;
                        newRow[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = site;
                        newRow[Definition.CONDITION_SEARCH_KEY_CHECKED] = "F";
                        newRow[Definition.CONDITION_KEY_SITE] = site;
                        makeSite.Rows.Add(newRow);

                        makeCondition.Add(Definition.CONDITION_SEARCH_KEY_SITE, makeSite);
                    }
                    // FAB
                    if (!makeCondition.Contains(Definition.CONDITION_SEARCH_KEY_FAB))
                    {
                        DataTable makeFab = ((DataTable)makeCondition[Definition.CONDITION_SEARCH_KEY_SITE]).Copy();
                        makeFab.Columns[Definition.CONDITION_KEY_SITE].ColumnName = Definition.CONDITION_SEARCH_KEY_SITE;
                        makeFab.Columns.Add(Definition.CONDITION_KEY_FAB, typeof(string));

                        makeFab.Rows[0][Definition.CONDITION_SEARCH_KEY_VALUEDATA] = fab;
                        makeFab.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = fab;
                        makeFab.Rows[0][Definition.CONDITION_KEY_FAB] = fab;

                        makeCondition.Add(Definition.CONDITION_SEARCH_KEY_FAB, makeFab);
                    }
                    // LINE
                    if (!makeCondition.Contains(Definition.CONDITION_SEARCH_KEY_LINE))
                    {
                        DataTable makeLine = ((DataTable)makeCondition[Definition.CONDITION_SEARCH_KEY_FAB]).Copy();
                        makeLine.Columns[Definition.CONDITION_KEY_FAB].ColumnName = Definition.CONDITION_SEARCH_KEY_FAB;
                        makeLine.Columns.Add(Definition.CONDITION_KEY_LINE);

                        DataSet lineInfos = new DataSet();
                        using (LinkedList llstTemp = new LinkedList())
                        {
                            llstTemp.Add(Definition.CONDITION_KEY_SITE, site);
                            lineInfos = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetLine(llstTemp.GetSerialData());
                        }

                        DataRow[] selectedLineInfo = lineInfos.Tables[0].Select(Definition.CONDITION_KEY_LINE + " = '" + line + "'");
                        string lineRawId = selectedLineInfo[0][Definition.CONDITION_KEY_RAWID].ToString();

                        makeLine.Rows[0][Definition.CONDITION_SEARCH_KEY_VALUEDATA] = lineRawId;
                        makeLine.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = line;
                        makeLine.Rows[0][Definition.CONDITION_KEY_LINE] = line;

                        makeCondition.Add(Definition.CONDITION_SEARCH_KEY_LINE, makeLine);
                    }
                    // AREA
                    if (!makeCondition.Contains(Definition.CONDITION_SEARCH_KEY_AREA))
                    {
                        DataTable makeArea = ((DataTable)makeCondition[Definition.CONDITION_SEARCH_KEY_LINE]).Copy();
                        makeArea.Columns[Definition.CONDITION_KEY_LINE].ColumnName = Definition.CONDITION_SEARCH_KEY_LINE;
                        makeArea.Columns.Add(Definition.CONDITION_KEY_AREA);

                        DataSet AreaInfos = new DataSet();
                        using (LinkedList llstTemp = new LinkedList())
                        {
                            llstTemp.Add(Definition.CONDITION_KEY_LINE_RAWID, makeArea.Rows[0][Definition.CONDITION_SEARCH_KEY_VALUEDATA].ToString());
                            AreaInfos = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetArea(llstTemp.GetSerialData());
                        }

                        DataRow[] selectedAreaInfo = AreaInfos.Tables[0].Select(Definition.CONDITION_KEY_AREA + " = '" + area + "'");
                        string areaRawId = selectedAreaInfo[0][Definition.CONDITION_KEY_RAWID].ToString();

                        makeArea.Rows[0][Definition.CONDITION_SEARCH_KEY_VALUEDATA] = areaRawId;
                        makeArea.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = area;
                        makeArea.Rows[0][Definition.CONDITION_KEY_AREA] = area;

                        makeCondition.Add(Definition.CONDITION_SEARCH_KEY_AREA, makeArea);
                    }
                }

                pageInfo.Add("DATA_FILTER", DataRestrictionFilter);
                pageInfo.Add("CONDITION", makeCondition);
                pageInfo.Add("SELECT_LOT_LIST_DATASET", _dsSearchLot);
                pageInfo.Add(Definition.CONDITION_KEY_PARAM_ALIAS_LIST, alParamList);

                LoadPage(name, pageInfo);
            }
        }

        private void RightColClick(int Index)
        {
            string paramKey = bsprTraceParam.ActiveSheet.Cells[Index, _iParamKeyColIndex].Value.ToString();
            string[] allSeries = GetAllSeriesName(uchartTrendChart, paramKey);

            object rightValue = bsprTraceParam.GetCellValue(Index, _iRightColIndex);
            object specValue = bsprTraceParam.GetCellValue(Index, _iSpecExistColIndex);

            bool isWithSpecLine = (specValue != null && (specValue.Equals(true) || specValue.Equals("True")));

            if (rightValue != null && (rightValue.Equals(true) || rightValue.Equals("True")))
            {
                foreach (string seriesName in allSeries)
                {
                    uchartTrendChart.Axes_Right(seriesName, isWithSpecLine);
                }
            }
            else
            {
                foreach (string seriesName in allSeries)
                {
                    uchartTrendChart.Axes_Left(seriesName, isWithSpecLine);
                }
            }
        }

        private void SpecExistColClick(int Index)
        {
            string paramKey = bsprTraceParam.ActiveSheet.Cells[Index, _iParamKeyColIndex].Value.ToString();
            string[] allSeries = GetAllSeriesName(uchartTrendChart, paramKey);

            object rightValue = bsprTraceParam.GetCellValue(Index, _iRightColIndex);
            object specValue = bsprTraceParam.GetCellValue(Index, _iSpecExistColIndex);

            ArrayList selectedSeriesList = new ArrayList();
            selectedSeriesList.AddRange(allSeries);

            if (specValue != null && (specValue.Equals(true) || specValue.Equals("True")))
            {
                uchartTrendChart.ClearSeriesSpec(selectedSeriesList);
                uchartTrendChart.DrawSeriesSpec(allSeries, false);

                if (rightValue != null && (rightValue.Equals(true) || rightValue.Equals("True")))
                {
                    foreach (string seriesName in allSeries)
                    {
                        uchartTrendChart.Axes_Right(seriesName, true);
                    }
                }
            }
            else
            {
                uchartTrendChart.ClearSeriesSpec(selectedSeriesList);
            }
        }

        private void bsprTraceParam_ButtonClicked(object sender, FarPoint.Win.Spread.EditorNotifyEventArgs e)
        {
            if (e.Column != bsprTraceParam.ActiveSheet.ActiveColumn.Index) return;
            if (bsprTraceParam.GetCheckedList(_iSelectColIndex).Count <= 0) return;

            if (e.Column.Equals(_iRightColIndex))
            {
                if (_selectedRows.Contains(e.Row))
                {
                    foreach (int index in _selectedRows)
                    {
                        bsprTraceParam.SetCellValue(index, _iRightColIndex, bsprTraceParam.GetCellValue(e.Row, _iRightColIndex));
                        RightColClick(index);
                    }
                }
                else
                {
                    RightColClick(e.Row);
                }
            }
            else if (e.Column.Equals(_iSpecExistColIndex))
            {
                try
                {
                    EESProgressBar.ShowProgress(this, "DRAWING SPEC", false);

                    if (_selectedRows.Contains(e.Row))
                    {
                        foreach (int index in _selectedRows)
                        {
                            bsprTraceParam.SetCellValue(index, _iSpecExistColIndex, bsprTraceParam.GetCellValue(e.Row, _iSpecExistColIndex));
                            SpecExistColClick(index);
                        }
                    }
                    else
                    {
                        SpecExistColClick(e.Row);
                    }

                    this.MsgClose();
                }
                catch (Exception)
                {
                    MSGHandler.DisplayMessage(MSGType.Error, "Failed Draw Spec.");

                    this.MsgClose();
                    _selectedRows.Clear();
                }
            }
            else if(e.Column.Equals(_iSelectColIndex) && _selectedRows.Contains(e.Row))
            {
                _selectedRows.ForEach(index => bsprTraceParam.SetCellValue(index, _iSelectColIndex, bsprTraceParam.GetCellValue(e.Row, _iSelectColIndex)));
            }

            _selectedRows.Clear();
        }

        private void bsprTraceParam_MouseUp(object sender, MouseEventArgs e)
        {
            _selectedRows.Clear();
            foreach (var index in bsprTraceParam.GetSelectedRows().GetValueList())
            {
                if (!_selectedRows.Contains((int)index))
                {
                    _selectedRows.Add((int)index);
                }
            }
        }

        private void bsprTraceParam_CellClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e)
        {
            if (bsprTraceParam.ActiveSheet.RowCount > 0)
            {
                if (e.ColumnHeader)
                {
                    if (e.Column == 0)
                    {
                        bsprTraceParam.ActiveSheet.SortRows(0, false, false);
                        FarPoint.Win.Spread.CellType.ICellType ct = bsprTraceParam.ActiveSheet.ColumnHeader.Cells[e.Row, e.Column].CellType;
                        if (ct is FarPoint.Win.Spread.CellType.CheckBoxCellType)
                        {
                            _initialization.SetCheckColumnHeaderStatus(bsprTraceParam, 0);
                        }
                    }
                }
            }
        }

        private void bsprTraceParam_CellDoubleClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e)
        {
            if (bsprTraceParam.ActiveSheet.RowCount > 0)
            {
                if (!e.ColumnHeader)
                {
                    if (e.Column.Equals(_iParamNameColIndex))
                    {
                        for (int i = 0; i < bsprTraceParam.ActiveSheet.RowCount; i++)
                        {
                            if (e.Row.Equals(i))
                            {
                                bsprTraceParam.SetCellValue(i, 0, true);
                            }
                            else
                            {
                                if (Convert.ToBoolean(bsprTraceParam.GetCellValue(i, 0)) == true)
                                {
                                    bsprTraceParam.SetCellValue(i, 0, false);
                                }
                            }
                        }

                        bbtnlDrawChart_ButtonClick(Definition.BUTTON_KEY_DRAW_CHART);
                    }
                }
            }
        }

        #endregion

        #region : Param to Param

        private void cboFirstParam_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboStep.Text = string.Empty;
        }

        private void bbtnParamDrawChart_Click(object sender, EventArgs e)
        {
            uchartParamToParam.Clear();
            _dsTwoParamData = new DataSet();

            DataSet dsDrawChart = new DataSet();

            if (bcboFirstParam.SelectedValue == null || bcboSecondParam.SelectedValue == null)
            {
                return;
            }

            if (bcboFirstParam.SelectedValue.ToString() == bcboSecondParam.SelectedValue.ToString())
            {
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_SELECT_OTHER_PARAMETER));
                return;
            }

            DataSet dsChart = GetParamChartData();
            if (dsChart == null)
            {
                return;
            }

            string sStep = cboStep.Text;

            ArrayList arList = CommonUtility.ConvertStringToArray(sStep);
            string sStepList = CommonUtility.ConvertArrayIntoStringList(arList, "'", ",");

            if (sStep == Definition.VARIABLE_ALL || sStep.Contains(Definition.VARIABLE_ALL) || sStep == string.Empty)
            {
                dsDrawChart = dsChart;
            }
            else
            {
                for (int i = 0; i < dsChart.Tables.Count; i++)
                {
                    dsDrawChart.Merge(dsChart.Tables[i].Select(string.Format("{0} in ({1})", Definition.BLOB_FIELD_NAME_STEP, sStepList)));
                }
            }

            //Step별로 Series를 나눈다.
            DataSet dsStep = new DataSet();
            ArrayList alStep = new ArrayList();

            if (dsDrawChart.Tables.Count > 0)
            {
                for (int i = 0; i < dsDrawChart.Tables[0].Rows.Count; i++)
                {
                    string step = dsDrawChart.Tables[0].Rows[i]["step"].ToString();

                    if (!alStep.Contains(step) && step != string.Empty)
                    {
                        dsStep.Merge(dsDrawChart.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_STEP, step)));
                        dsStep.Tables[dsDrawChart.Tables[0].TableName].TableName = step;

                        alStep.Add(step);

                        if (_useTraceDataForMemroy)
                        {
                            if (_traceTrxDataInfo.ContainsKey(step))
                            {
                                _traceTrxDataInfo[step] = _traceTrxDataInfo[_sFirstParam];
                            }
                            else
                            {
                                _traceTrxDataInfo.Add(step, _traceTrxDataInfo[_sFirstParam]);
                            }
                        }
                    }
                }

                CommonUtility.SortDataSet(dsStep, "X", SortType.asc);

                if (alStep.Count == 0)
                {
                    dsStep = dsDrawChart;
                }

                uchartParamToParam.Get_Chart().Chart.Axes.Left.Labels.ValueFormat = "#,##0.###";
                uchartParamToParam.Get_Chart().Chart.Axes.Bottom.Labels.ValueFormat = "#,##0.###";

                DataTable dtParamBcbo = (DataTable)bcboFirstParam.DataSource;
                DataRow[] drFirst = dtParamBcbo.Select("param_alias = '" + bcboFirstParam.Text.Replace("'", "''") + "'");
                DataRow[] drSecond = dtParamBcbo.Select("param_alias = '" + bcboSecondParam.Text.Replace("'", "''") + "'");

                string unitFirst = drFirst[0][Definition.CONDITION_KEY_UNIT].ToString();
                string unitSecond = drSecond[0][Definition.CONDITION_KEY_UNIT].ToString();

                if (_useTraceDataForMemroy)
                {
                    uchartParamToParam.Get_Chart().PointCrossLine.IsDrawPointCrossLine = true;
                    uchartParamToParam.DrawUTChartForMemory(uchartParamToParam, typeof(Points), dsStep, _traceTrxDataInfo, "", "X", "Y", ChartForm.Expand);
                }
                else
                {
                    uchartParamToParam.Get_Chart().PointCrossLine.IsDrawPointCrossLine = true;
                    uchartParamToParam.DrawUTChart(uchartParamToParam, typeof(Points), dsStep, "", "X", "Y", ChartForm.Expand);
                }

                uchartParamToParam.Get_Chart().LegendVisible = false;

                if (unitFirst == null || unitFirst == "")
                {
                    uchartParamToParam.Get_Chart().Chart.Axes.Bottom.Title.Text = bcboFirstParam.Text;
                }
                else
                {
                    uchartParamToParam.Get_Chart().Chart.Axes.Bottom.Title.Text = bcboFirstParam.Text + " (" + unitFirst + ")";
                }

                if (unitSecond == null || unitSecond == "")
                {
                    uchartParamToParam.Get_Chart().Chart.Axes.Left.Title.Text = bcboSecondParam.Text;
                }
                else
                {
                    uchartParamToParam.Get_Chart().Chart.Axes.Left.Title.Text = bcboSecondParam.Text + " (" + unitSecond + ")";
                }
            }
            else
            {
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NO_SEARCH_DATA));
            }

        }

        #endregion

        #endregion

        #region : Public

        public void OnCancel(CancelEventArgs e)
        {
            CancelEventHandler handler = Cancel;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        public void GetHistoryData(ArrayList paramAlias)
        {
            if (paramAlias == null || paramAlias.Count <= 0)
            {
                return;
            }

            LinkedList llstData = new LinkedList();
            if (_dsSearchLot != null)
            {
                llstData.Add(Definition.CONDITION_KEY_DATASET, _dsSearchLot);
            }
            else if (_dsPopupCondition != null)
            {
                for (int i = 0; i < _dsPopupCondition.Count; i++)
                {
                    llstData.Add(_dsPopupCondition.GetKey(i), _dsPopupCondition.GetValue(i));
                }
            }

            if (llstData.Contains(Definition.CONDITION_KEY_PARAM_ALIAS_LIST))
            {
                llstData[Definition.CONDITION_KEY_PARAM_ALIAS_LIST] = paramAlias;
            }
            else
            {
                llstData.Add(Definition.CONDITION_KEY_PARAM_ALIAS_LIST, paramAlias);
            }

            #region for ws logging
            llstData.Add(Definition.CONDITION_PAGE_KEY, this.FunctionName);
            llstData.Add(Definition.CONDITION_ACTION, "Trace Data Chart");
            llstData.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
            llstData.Add(Definition.CONDITION_WEB_METHOD_NAME, "GetTraceTrxFileData");
            #endregion

            DataSet dsParamData = null;

            //#MEMORY
            TraceTrxDataInfo traceTrxDataInfo = null;
            traceTrxDataParse = new Common.TraceTrxDataParse(true, false, DataRestrictionFilter);

            if (_bTempData)
            {
                if (_useTraceDataForMemroy)
                {
                    dsParamData = traceTrxDataParse.GetTraceDataSetForMemory(llstData, _dsTempFileData);
                    traceTrxDataInfo = traceTrxDataParse.GetTraceDataSetInfo();
                    _traceTrxDataInfo.Merge(traceTrxDataInfo);
                }
                else
                {
                    dsParamData = traceTrxDataParse.GetTraceDataSet(llstData, _dsTempFileData);
                }
            }
            else
            {
                //#MEMORY
                if (_useTraceDataForMemroy)
                {
                    dsParamData = traceTrxDataParse.GetTraceDataSetForMemory(llstData);
                    traceTrxDataInfo = traceTrxDataParse.GetTraceDataSetInfo();
                    _traceTrxDataInfo.Merge(traceTrxDataInfo);
                }
                else
                {
                    dsParamData = traceTrxDataParse.GetTraceDataSet(llstData);
                }
            }

            if (dsParamData != null && dsParamData.Tables.Count > 0)
            {
                if (_dsAllHistory == null || _dsAllHistory.Tables.Count <= 0)
                {
                    _dsAllHistory = dsParamData;
                }
                else
                {
                    for (int i = 0; i < dsParamData.Tables.Count; i++)
                    {
                        if (!_dsAllHistory.Tables.Contains(dsParamData.Tables[i].TableName))
                        {
                            _dsAllHistory.Tables.Add(dsParamData.Tables[i].Copy());
                        }
                        else
                        {
                            continue;
                        }
                    }
                }
            }
        }

        public void SetAlarmFaultListData(Popup.AlarmFaultWarningListPopup alarmListPopup)
        {
            DataTable dtEqp = (DataTable)_condition[Definition.CONDITION_SEARCH_KEY_EQP];
            string sEqpAlias = dtEqp.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

            if (!_bTempData)
            {
                if (_dsSearchLot != null) // Lot History View가 Page로 뜬 경우 사용됨
                {
                    string sModuleID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ID].ToString();
                    string sLotID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_LOT_ID].ToString();

                    for (int i = 0; i < _dsSearchLot.Tables[0].Rows.Count; i++)
                    {
                        DateTime dtStartTime = (DateTime)_dsSearchLot.Tables[0].Rows[i][Definition.CONDITION_KEY_START_DTTS];
                        DateTime dtEndTime = (DateTime)_dsSearchLot.Tables[0].Rows[i][Definition.CONDITION_KEY_END_DTTS];

                        alarmListPopup.alarmFaultListUC.SetAlarmFaultList(sEqpAlias, sModuleID, alEqpParamAlias, sLotID, dtStartTime, dtEndTime);
                    }
                }
                else if (_dsPopupCondition != null) // Lot History 가 Popup으로 뜬 경우에 사용됨
                {
                    string sModuleID = _dsPopupCondition[Definition.CONDITION_KEY_MODULE_ID].ToString();
                    string sLotID = _dsPopupCondition[Definition.CONDITION_KEY_LOT_ID].ToString();

                    if (_dttStartTime > DateTime.MinValue)
                    {
                        alarmListPopup.alarmFaultListUC.SetAlarmFaultList(sEqpAlias, sModuleID, alEqpParamAlias, sLotID, _dttStartTime, _dttEndTime);
                    }
                }
            }
            else
            {
                string sModuleID = _dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ID].ToString();
                string sLotID = _dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_LOT_ID].ToString();

                for (int i = 0; i < _dsTempFileData.Tables[0].Rows.Count; i++)
                {
                    DateTime dtStartTime = (DateTime)_dsTempFileData.Tables[0].Rows[i][Definition.CONDITION_KEY_START_DTTS];
                    DateTime dtEndTime = (DateTime)_dsTempFileData.Tables[0].Rows[i][Definition.CONDITION_KEY_END_DTTS];

                    alarmListPopup.alarmFaultListUC.SetAlarmFaultList(sEqpAlias, sModuleID, alEqpParamAlias, sLotID, dtStartTime, dtEndTime);
                }
            }
        }

        public LinkedList MakeContextKeyCondtionList(DataSet dsSource, string[] sourceContextColumnNames, string[] targetContextColumnNames)
        {
            DataTable dtCondition = new DataTable();
            DataTable dtTemp = new DataTable();

            foreach (DataTable dtSumData in dsSource.Tables)
            {
                dtTemp = dtSumData.DefaultView.ToTable(true, sourceContextColumnNames);

                string filter = string.Empty;
                for (int i = 0; i < sourceContextColumnNames.Length; i++)
                {
                    if (i > 0)
                    {
                        filter += " OR ";
                    }
                    filter += string.Format("LEN(ISNULL({0}, '')) = 0", sourceContextColumnNames[i]);
                }

                DataRow[] drNull = dtTemp.Select(filter);
                if (drNull != null && drNull.Length > 0)
                {
                    for (int i = 0; i < drNull.Length; i++)
                    {
                        drNull[i].Delete();
                    }
                }
                dtTemp.AcceptChanges();

                DataColumn[] dcContextColumns = new DataColumn[sourceContextColumnNames.Length];
                for (int i = 0; i < sourceContextColumnNames.Length; i++)
                {
                    dcContextColumns[i] = dtTemp.Columns[sourceContextColumnNames[i]];
                    dcContextColumns[i].ColumnName = targetContextColumnNames[i];
                }

                dtTemp.Constraints.Add("KEY", dcContextColumns, true);
                dtCondition.Merge(dtTemp, false, MissingSchemaAction.AddWithKey);
            }

            dtTemp.Dispose();
            dtTemp = null;

            LinkedList lstConditionList = new LinkedList();
            for (int i = 0; i < dtCondition.Rows.Count; i++)
            {
                LinkedList lstConditionValue = new LinkedList();
                for (int j = 0; j < sourceContextColumnNames.Length; j++)
                {
                    lstConditionValue.Add(targetContextColumnNames[j], dtCondition.Rows[i][sourceContextColumnNames[j]]);
                }
                lstConditionList.Add(i, lstConditionValue);
            }

            dtCondition.Dispose();
            dtCondition = null;

            return lstConditionList;
        }

        public List<SeriesInfo> MakeMetrologyChartData(DataSet dsParamData, BTChartUC btChartUC, DataSet dsSelectedMetrology)
        {
            DataTable dtMET = dsSelectedMetrology.Tables[0];
            if (!dtMET.Columns.Contains(Definition.BLOB_FIELD_NAME_TIME_TEMP))
            {
                dtMET.Columns.Add(Definition.BLOB_FIELD_NAME_TIME_TEMP, typeof(DateTime));
            }

            List<string> llChartGroup = new List<string>();

            string sChartGroupKey = string.Empty;

            foreach (DataRow drMET in dtMET.Rows)
            {
                string refType = drMET["REFERENCE_TYPE_CD"].ToString();
                sChartGroupKey = string.Format("{0}^{1}", drMET["REFERENCE_TYPE_CD"], drMET["PARAM_ALIAS"]);
                if (!llChartGroup.Contains(sChartGroupKey))
                {
                    llChartGroup.Add(sChartGroupKey);
                }

                string expression = string.Format("{0}='{1}' AND {2} LIKE '*{3}*'", Definition.BLOB_FIELD_NAME_LOTID, drMET[Definition.BLOB_FIELD_NAME_LOTID], Definition.BLOB_FIELD_NAME_SUBSTRATEID, drMET[Definition.BLOB_FIELD_NAME_SUBSTRATEID]);

                DataRow[] dv = dsParamData.Tables[0].Select(expression, string.Format("{0} ASC", Definition.BLOB_FIELD_NAME_TIME));
                if (dv == null || dv.Length.Equals(0))
                {
                    continue;
                }

                DateTime dtProcTime = new DateTime();
                if (refType.Equals("PR"))
                {
                    dtProcTime = ((DateTime)dv[0][Definition.BLOB_FIELD_NAME_TIME]).AddSeconds(-1);
                }
                else if (refType.Equals("PT"))
                {
                    dtProcTime = ((DateTime)dv[dv.Length - 1][Definition.BLOB_FIELD_NAME_TIME]).AddSeconds(1);
                }

                if (DBNull.Value.Equals(drMET[Definition.BLOB_FIELD_NAME_TIME_TEMP]))
                {
                    drMET[Definition.BLOB_FIELD_NAME_TIME_TEMP] = dtProcTime;
                }
                else if (refType.Equals("PR"))
                {
                    if ((DateTime)drMET[Definition.BLOB_FIELD_NAME_TIME_TEMP] > dtProcTime)
                    {
                        drMET[Definition.BLOB_FIELD_NAME_TIME_TEMP] = dtProcTime;
                    }
                }
                else if (refType.Equals("PT"))
                {
                    if ((DateTime)drMET[Definition.BLOB_FIELD_NAME_TIME_TEMP] < dtProcTime)
                    {
                        drMET[Definition.BLOB_FIELD_NAME_TIME_TEMP] = dtProcTime;
                    }
                }

            }

            DataRow[] notExistMetContext = dtMET.Select(string.Format("{0} IS NULL", Definition.BLOB_FIELD_NAME_TIME_TEMP));
            if (notExistMetContext != null && notExistMetContext.Length > 0)
            {
                for (int r = 0; r < notExistMetContext.Length; r++)
                {
                    notExistMetContext[r].Delete();
                }
                dtMET.AcceptChanges();
            }

            //DataGrouping 
            List<SeriesInfo> silMET = new List<SeriesInfo>();
            foreach (string chartGroup in llChartGroup)
            {
                bool isMatrixType = false;
                string[] col = chartGroup.Split('^');

                DataRow[] drGroupMETs = dtMET.Select(string.Format("{0} = '{1}' AND {2} = '{3}' AND PARENT_RAWID IS NULL", "REFERENCE_TYPE_CD", col[0], "PARAM_ALIAS", col[1]));
                DataRow[] drGroupMETs2 = dtMET.Select(string.Format("{0} = '{1}' AND {2} = '{3}' AND PARENT_RAWID IS NOT NULL", "REFERENCE_TYPE_CD", col[0], "PARAM_ALIAS", col[1]));

                DataSet dsGroupMET = new DataSet();
                DataTable dtGroupMet = dtMET.Clone();
                dtGroupMet.Constraints.Clear();

                dsGroupMET.Tables.Add(dtGroupMet);

                if (drGroupMETs != null && drGroupMETs.Length > 0)
                {
                    for (int i = 0; i < drGroupMETs.Length; i++)
                    {
                        drGroupMETs[i]["VALUE"] = EESUtil.ConvertStringToNumber(drGroupMETs[i]["VALUE"].ToString()).ToString();
                    }

                    dsGroupMET.Merge(drGroupMETs);
                }

                if (drGroupMETs2 != null && drGroupMETs2.Length > 0)
                {
                    isMatrixType = true;

                    for (int i = 0; i < drGroupMETs2.Length; i++)
                    {
                        double[] values = (double[])CommonUtility.ConvertStringListIntoArray(drGroupMETs2[i]["VALUE"].ToString(), ';', typeof(double));

                        for (int r = 0; r < values.Length; r++)
                        {
                            drGroupMETs2[i]["VALUE"] = values[r];
                            dtGroupMet.ImportRow(drGroupMETs2[i]);
                        }

                        drGroupMETs2[i].RejectChanges();
                    }
                }

                if (!DSUtil.CheckRowCount(dsGroupMET))
                {
                    continue;
                }

                if (col[0].Equals("PR"))
                {
                    dsGroupMET.Tables[0].TableName = string.Format("{0}{1}", "[PreMetrology] ", col[1]);
                }
                else
                {
                    dsGroupMET.Tables[0].TableName = string.Format("{0}{1}", "[PostMetrology] ", col[1]);
                }

                CommonUtility.SortDataSet(dsGroupMET, Definition.BLOB_FIELD_NAME_TIME_TEMP, SortType.asc);

                //CHART Draw 
                SeriesInfo si = new SeriesInfo(typeof(ExtremeBFastPoints), dsGroupMET.Tables[0].TableName, dsGroupMET.Tables[0], Definition.BLOB_FIELD_NAME_TIME_TEMP, Definition.BLOB_FIELD_NAME_PARAM_VALUE);
                si.Group = "All";

                SeriesToolTip stt = new SeriesToolTip();
                if (isMatrixType)
                {
                    stt.Add(new SeriesToolTipOneRowInfo("[Matrix Metrology]", new string[] { "" }));
                }
                else
                {
                    stt.Add(new SeriesToolTipOneRowInfo("[Flat Metrology]", new string[] { "" }));
                }

                stt.Add(new SeriesToolTipOneRowInfo("Param Alias", new string[] { Definition.BLOB_FIELD_NAME_PARAM_ALIAS }));
                stt.Add(new SeriesToolTipOneRowInfo("Value", new string[] { "VALUE" }));
                stt.Add(new SeriesToolTipOneRowInfo("Measure Time", new string[] { Definition.BLOB_FIELD_NAME_TIME }));
                stt.Add(new SeriesToolTipOneRowInfo("Lot ID", new string[] { Definition.BLOB_FIELD_NAME_LOTID }));
                stt.Add(new SeriesToolTipOneRowInfo("Substrate ID", new string[] { Definition.BLOB_FIELD_NAME_SUBSTRATEID }));
                stt.Add(new SeriesToolTipOneRowInfo("Recipe ID", new string[] { Definition.BLOB_FIELD_NAME_RECIPE }));
                stt.Add(new SeriesToolTipOneRowInfo("Operation ID", new string[] { "OPERATION_ID" }));
                si.ToolTipInfo = stt;
                silMET.Add(si);

                if (isMatrixType)
                {
                    btChartUC.AddCustomContextMenuForSeries(si, "Show Detail Metrology");
                }
            }
            return silMET;
        }

        public void ResetChartPanel()
        {
            uchartSingle.Clear();
            uchartParamToParam.Clear();
            uchartParamToParam.Get_Chart().Chart.Axes.Bottom.Title.Caption = "";
            uchartParamToParam.Get_Chart().Chart.Axes.Left.Title.Caption = "";
            uchartTrendChart.Clear();

            #region ---- Memory previous
            //if (_dsSingleParamData != null)
            //{
            //    _dsSingleParamData.Dispose();
            //    _dsSingleParamData = null;
            //}
            //if (_dsMultiParamData != null)
            //{
            //    _dsMultiParamData.Dispose();
            //    _dsMultiParamData = null;
            //}
            //if (_dsTwoParamData != null)
            //{
            //    _dsTwoParamData.Dispose();
            //    _dsTwoParamData = null;
            //}
            //if (_dsMetrology != null)
            //{
            //    _dsMetrology.Dispose();
            //    _dsMetrology = null;
            //}
            //if (_dsAllHistory != null)
            //{
            //    _dsAllHistory.Dispose();
            //    _dsAllHistory = null;
            //}
            //if (_dsTempFileData != null)
            //{
            //    _dsTempFileData.Dispose();
            //    _dsTempFileData = null;
            //}
            #endregion
            MemoryTool.DataSetRelease(ref _dsSingleParamData);
            MemoryTool.DataSetRelease(ref _dsMultiParamData);
            MemoryTool.DataSetRelease(ref _dsTwoParamData);
            MemoryTool.DataSetRelease(ref _dsMetrology);
            MemoryTool.DataSetRelease(ref _dsAllHistory);
            MemoryTool.DataSetRelease(ref _dsTempFileData);

            //#MEMORY
            if (_traceTrxDataInfo != null)
            {
                _traceTrxDataInfo.Clear();
            }

            bcboFirstParam.DataSource = null;
            bcboFirstParam.Items.Clear();
            bcboSecondParam.DataSource = null;
            bcboSecondParam.Items.Clear();
            bcboParam.DataSource = null;
            bcboParam.Items.Clear();

            cboStep.Items.Clear();
            ccboMultiSlot.Items.Clear();
            ccboSlot.Items.Clear();
            ccboSubstrate.Items.Clear();

            cboStep.Text = string.Empty;
            ccboMultiSlot.Text = string.Empty;
            ccboSlot.Text = string.Empty;
            ccboSubstrate.Text = string.Empty;

            _htAlarmColorLine.Clear();
            _htFaultColorLine.Clear();
            _htWarningColorLine.Clear();

            bsprTraceParam.ClearData();

            _bTempData = false;
        }

        public void ApplyButtonAuthority(string Site, string Fab, string Line, string Area)
        {
            ApplyAuthory(bbtnlDrawChart, Site, Fab, Line, Area);

            // FDC-2518 - Button Authority 추가.
            this.uchartSingle.ApplyAuthory(this.ApplicationName, this.FunctionName, this.sessionData, Site, Fab, Line, Area);
            this.uchartTrendChart.ApplyAuthory(this.ApplicationName, this.FunctionName, this.sessionData, Site, Fab, Line, Area);
            this.uchartParamToParam.ApplyAuthory(this.ApplicationName, this.FunctionName, this.sessionData, Site, Fab, Line, Area);
        }

        /// <summary>
        /// Popup으로 뜰 때 Lot List 정보가 없고 LinkedList에 정보가 담겨온다.
        /// </summary>
        /// <param name="llst"></param>
        /// <returns></returns>
        public bool GetDataFromLotData(LinkedList llst)
        {
            try
            {
                ResetChartPanel();
                _dsPopupCondition = llst;

                LinkedList llstData = new LinkedList();

                string sEQPID = llst[Definition.CONDITION_KEY_EQP_ID].ToString();
                string sModuleID = llst[Definition.CONDITION_KEY_MODULE_ID].ToString();
                string sModuleAlias = llst[Definition.CONDITION_KEY_MODULE_ALIAS].ToString();
                string sLotID = llst[Definition.CONDITION_KEY_LOT_ID].ToString();
                string sRecipeID = llst[Definition.CONDITION_KEY_RECIPE_ID].ToString();

                var eqpIdIndex = sModuleID.IndexOf(sEQPID);
                var startIndex = eqpIdIndex + sEQPID.Length + 1;
                if (startIndex < sModuleID.Length)
                {
                    sModuleAlias = sModuleID.Substring(startIndex, sModuleID.Length - startIndex);
                }

                //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
                //string sParamKey = sEQPID + "^" + sModuleAlias + "^" + sLotID + "^" + sRecipeID + "^";
                string sParamKey = sLotID + "^" + sRecipeID + "^";

                GetHeaderInfo(llst, sParamKey);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return true;
        }

        /// <summary>
        /// Lot List에 정보가 담겨있다. _dsSearchLot이 null이 아닌경우.
        /// </summary>
        /// <returns></returns>
        public bool GetDataFromLotData()
        {
            bool bShowMsg = false;
            bool result = false;
            try
            {
                if (!_bShowMsg)
                {
                    EESProgressBar.ShowProgress(this, "LOADING DATA", true);
                    _bShowMsg = true;
                    bShowMsg = true;
                }

                btctlChart.SelectedIndex = 0;
                ResetChartPanel();
                
                string sEQPID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_EQP_ID].ToString();
                string sModuleID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ID].ToString();
                string sModuleAlias = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ALIAS].ToString();
                string sLotID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_LOT_ID].ToString();
                string sRecipeID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_RECIPE_ID].ToString();
                //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
                //string sParamKey = sEQPID + "^" + sModuleAlias + "^" + sLotID + "^" + sRecipeID + "^";
                string sParamKey = sRecipeID + "^";

                LinkedList llstData = new LinkedList();
                llstData.Add(Definition.CONDITION_KEY_DATASET, _dsSearchLot);

                llstData.Add(Definition.CONDITION_KEY_EQP_ID, sEQPID);
                llstData.Add(Definition.CONDITION_KEY_MODULE_ID, sModuleID);
                llstData.Add(Definition.CONDITION_KEY_MODULE_ALIAS, sModuleAlias);
                llstData.Add(Definition.CONDITION_KEY_LOT_ID, sLotID);
                llstData.Add(Definition.CONDITION_KEY_RECIPE_ID, sRecipeID);

                #region for ws logging
                llstData.Add(Definition.CONDITION_PAGE_KEY, this.FunctionName);
                llstData.Add(Definition.CONDITION_ACTION, "Trace Data Chart");
                llstData.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                llstData.Add(Definition.CONDITION_WEB_METHOD_NAME, "GetTraceTrxFileData");
                #endregion

                GetHeaderInfo(llstData, sParamKey);

                result = true;
            }
            catch (Exception ex)
            {
                ResetChartPanel();

                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    if (_bShowMsg || bShowMsg)
                    {
                        EESProgressBar.CloseProgress(this);
                        _bShowMsg = false;
                        bShowMsg = false;
                    }
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
            }
            finally
            {
                if (bShowMsg)
                {
                    EESProgressBar.CloseProgress(this);
                    _bShowMsg = false;
                }

                CommonUtility.FormActivate(this);
                bcboParam.Focus();
            }

            return result;
        }

        public DataSet MakeSortedFaultWarningParamList(LinkedList llstData, DataSet dsParam)
        {
            string _sfaultcount = string.Empty;
            int _ifaultcount = 0;

            alSpecParamAlias.Clear();
            alFaultParamAlias.Clear();
            alWarningParamAlias.Clear();

            if (_dsSearchLot != null)
            {
                
                _sfaultcount = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_TRACE_FAULT_COUNT].ToString();
                _ifaultcount = string.IsNullOrEmpty(_sfaultcount) ? 0 : int.Parse(_sfaultcount);
            }

            string sModuleID = llstData[Definition.CONDITION_KEY_MODULE_ID].ToString();
            string sLotID = llstData[Definition.CONDITION_KEY_LOT_ID].ToString();
            LinkedList llstLotData = new LinkedList();

            if (_ifaultcount > 0 || _dsSearchLot != null)
            {
                llstLotData.Add(Definition.CONDITION_KEY_MODULE_ID, sModuleID);
                llstLotData.Add(Definition.CONDITION_KEY_LOT_ID, sLotID);

                DateTime dtStartTime = (DateTime)_dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_START_DTTS];
                DateTime dtEndTime = (DateTime)_dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_END_DTTS];

                llstLotData.Add(Definition.CONDITION_KEY_START_DTTS, dtStartTime);
                llstLotData.Add(Definition.CONDITION_KEY_END_DTTS, dtEndTime);
            }
            else
            {
                DataSet dsFile = traceTrxDataParse.GetLotData(llstData);

                if (dsFile != null && dsFile.Tables.Count > 0)
                {
                    llstLotData.Add(Definition.CONDITION_KEY_MODULE_ID, sModuleID);
                    llstLotData.Add(Definition.CONDITION_KEY_LOT_ID, sLotID);

                    DateTime dtStartTime = (DateTime)dsFile.Tables[0].Rows[0][Definition.CONDITION_KEY_START_DTTS];
                    DateTime dtEndTime = (DateTime)dsFile.Tables[0].Rows[0][Definition.CONDITION_KEY_END_DTTS];

                    llstLotData.Add(Definition.CONDITION_KEY_START_DTTS, dtStartTime);
                    llstLotData.Add(Definition.CONDITION_KEY_END_DTTS, dtEndTime);

                    _dttStartTime = dtStartTime;
                    _dttEndTime = dtEndTime;
                }
            }

            //================================================================
            // [2011.09.27 - Dylan] : get 'Warning' Parameter Alias
            DataSet dsResultParam = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetFaultParamAlias", llstLotData.GetSerialData());

            if (dsResultParam != null && dsResultParam.Tables.Count > 0 && dsResultParam.Tables[0].Rows.Count > 0)
            {
                // Fault List (Primary)
                DataSet dsFaultParam = dsResultParam.Clone();
                DataRow[] drFault = dsResultParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.CONDITION_KEY_FAULT_TYPE_CD, "F"));

                if (drFault != null)
                {
                    dsFaultParam.Merge(drFault);
                }

                // Warning List (Secondary)
                DataSet dsWarningParam = dsResultParam.Clone();
                DataRow[] drWarning = dsResultParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.CONDITION_KEY_FAULT_TYPE_CD, "W"));

                if (drWarning != null)
                {
                    dsWarningParam.Merge(drWarning);
                }

                dsResultParam.Dispose();
                dsResultParam = null;

                if ((dsFaultParam != null && dsFaultParam.Tables[0].Rows.Count > 0)
                    || (dsWarningParam != null && dsWarningParam.Tables[0].Rows.Count > 0)) // [2011.09.27 - Dylan] : check the warning conditions
                {
                    for (int i = 0; i < dsFaultParam.Tables[0].Rows.Count; i++)
                    {
                        string sEqpParamAlias = dsFaultParam.Tables[0].Rows[i][Definition.CONDITION_KEY_EQP_PARAM_ALIAS].ToString();

                        if (!alFaultParamAlias.Contains(sEqpParamAlias))
                        {
                            alFaultParamAlias.Add(sEqpParamAlias);
                        }
                    }

                    dsFaultParam.Dispose();
                    dsFaultParam = null;

                    //================================================================
                    //  [2011.09.27 - Dylan]
                    //  Priority : Fault Parameter --> Warning Parameter
                    //  Both fault and warning, it just 'Fault'
                    for (int i = 0; i < dsWarningParam.Tables[0].Rows.Count; i++)
                    {
                        string sEqpParamAlias = dsWarningParam.Tables[0].Rows[i][Definition.CONDITION_KEY_EQP_PARAM_ALIAS].ToString();

                        if (!alFaultParamAlias.Contains(sEqpParamAlias)) // if parameter was contained 'Fault', no add to warning list.
                        {
                            alWarningParamAlias.Add(sEqpParamAlias);
                        }
                    }

                    dsWarningParam.Dispose();
                    dsWarningParam = null;
                    //================================================================

                    DataSet dsNew = dsParam.Clone();//bsprTraceParam.ActiveSheet.Clone();

                    //Fault and Alarm 페이지의 Popup에서는 선택된 Fault의 파라미터를 Default로 보여줌
                    if (llstData.Contains(Definition.CONDITION_KEY_PARAM_ALIAS))
                    {
                        string param_alias = llstData[Definition.CONDITION_KEY_PARAM_ALIAS].ToString();

                        DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias.Replace("'", "''")));

                        if (dr != null && dr.Length > 0)
                        {
                            dsNew.Merge(dr);
                        }
                    }

                    //Multi Parameter Spread에서 Interlock이 발생한 parameter를 맨 위에 표시한다.
                    for (int i = 0; i < alFaultParamAlias.Count; i++)
                    {
                        if (llstData.Contains(Definition.CONDITION_KEY_PARAM_ALIAS))
                        {
                            if (llstData[Definition.CONDITION_KEY_PARAM_ALIAS].ToString() != alFaultParamAlias[i].ToString())
                            {
                                string param_alias = alFaultParamAlias[i].ToString();

                                DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias.Replace("'", "''")));

                                if (dr != null && dr.Length > 0)
                                {
                                    dsNew.Merge(dr);
                                }
                            }
                        }
                        else
                        {
                            string param_alias = alFaultParamAlias[i].ToString();

                            DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias.Replace("'", "''")));

                            if (dr != null && dr.Length > 0)
                            {
                                dsNew.Merge(dr);
                            }
                        }
                    }

                    //================================================================
                    //  [2011.09.27 - Dylan]
                    //  warning list to the top of the all parameter list. (but, under the fault list)
                    for (int i = 0; i < alWarningParamAlias.Count; i++)
                    {
                        if (llstData.Contains(Definition.CONDITION_KEY_PARAM_ALIAS))
                        {
                            if (llstData[Definition.CONDITION_KEY_PARAM_ALIAS].ToString() != alWarningParamAlias[i].ToString())
                            {
                                string param_alias = alWarningParamAlias[i].ToString();

                                DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias.Replace("'", "''")));

                                if (dr != null && dr.Length > 0)
                                {
                                    dsNew.Merge(dr);
                                }
                            }
                        }
                        else
                        {
                            string param_alias = alWarningParamAlias[i].ToString();

                            DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias.Replace("'", "''")));

                            if (dr != null && dr.Length > 0)
                            {
                                dsNew.Merge(dr);
                            }
                        }
                    }
                    //================================================================

                    for (int i = 0; i < dsParam.Tables[0].Rows.Count; i++)
                    {
                        string param_alias = dsParam.Tables[0].Rows[i][Definition.CONDITION_KEY_PARAM_ALIAS].ToString();

                        if (!alFaultParamAlias.Contains(param_alias) && !alWarningParamAlias.Contains(param_alias)) // Dylan - Warning추가
                        {
                            DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias.Replace("'", "''")));

                            if (dr != null && dr.Length > 0)
                            {
                                dsNew.Merge(dr);
                            }
                        }
                    }

                    dsParam.Clear();
                    dsParam = dsNew;

                }
            }

            return dsParam;
        }

        public DataSet GetParamList(string sParamkey)
        {
            DataTable dtParam = _dsLotInfo.Tables[Definition.BLOB_FIELD_NAME_PARAM_INFO];

            DataSet dsParam = new DataSet();

            dtParam.Columns.Add(Definition.CONDITION_KEY_PARAM_KEY, typeof(string));

            
            if (dtParam != null && dtParam.Rows.Count > 0)
            {
                string sParamAlias = string.Empty;
                
                for (int i = 0; i < dtParam.Rows.Count; i++)
                {
                    sParamAlias = dtParam.Rows[i][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();

                    dtParam.Rows[i][Definition.CONDITION_KEY_PARAM_KEY] = sParamkey + sParamAlias;
                }

                //2016.03.09 dkshin FDC-4056 Lothistory-TraceDataChart: str  type 파라미터 제외.(chart draw 제외)
                //dsParam.Tables.Add(dtParam.Copy());
                string strFilter = "data_type_cd in('INT','FLT','LONG')";
                DataTable dtParamType = dtParam.Clone();
                DataTable dtParamTypeTemp = dtParam.Copy();
                DataRow[] drFilters = dtParamTypeTemp.Select(strFilter);

                foreach (DataRow drFilter in drFilters)
                    dtParamType.ImportRow(drFilter);

                dsParam.Tables.Add(dtParamType.Copy());
            }

            return dsParam;
        }

        public bool GetDataFromTempData(string sLine, string sEqpid, string sModuleid)
        {
            bool bShowMsg = false;

            try
            {
                if (!_bShowMsg)
                {
                    EESProgressBar.ShowProgress(this, "LOADING DATA", true);
                    _bShowMsg = true;
                    bShowMsg = true;
                }

                btctlChart.SelectedIndex = 0;
                ResetChartPanel();

                _bTempData = true;

                object result = BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTempFileData", sLine, sEqpid, sModuleid);
                string receiveData = (string)result;

                if (receiveData.StartsWith("ERROR:"))
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, receiveData.Substring(receiveData.IndexOf(":") + 1));
                    return false;
                }

                if (receiveData.Length > 0)
                {
                    string[] arRawID = receiveData.Split(',');

                    LinkedList condition = new LinkedList();
                    condition.Add(Definition.CONDITION_KEY_RAWID, arRawID);

                    result = BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTempFileData", condition.GetSerialData());

                    _dsTempFileData = (DataSet)result;

                    if (DSUtil.CheckRowCount(_dsTempFileData))
                    {
                        string sEQPID = _dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_EQP_ID].ToString();
                        string sModuleID = _dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ID].ToString();
                        string sModuleAlias = _dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ALIAS].ToString();
                        string sLotID = _dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_LOT_ID].ToString();
                        string sRecipeID = _dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_RECIPE_ID].ToString();

                        //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
                        //string sParamKey = sEQPID + "^" + sModuleAlias + "^" + sLotID + "^" + sRecipeID + "^";
                        string sParamKey = sLotID + "^" + sRecipeID + "^";

                        this.GetHeaderInfoForTemp(_dsTempFileData, sParamKey);

                        return true;
                    }
                }
                else
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NO_DATA));
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
            }
            finally
            {
                if (bShowMsg)
                {
                    EESProgressBar.CloseProgress(this);
                    _bShowMsg = false;
                }

                CommonUtility.FormActivate(this);
                bcboParam.Focus();
            }

            return false;
        }

        public string GetTempFileData(string sLine, string sEqpid, string sModuleid)
        {
            string receiveData = MessageInterfaceUtil.GetTempRawId(this.sessionData.UserId, sLine, sEqpid, sModuleid, "LotHistoryViewUC");

            return receiveData;
        }

        public DataSet MakeSortedFaultWarningParamListForTemp(DataSet dsTempFileData, DataSet dsParam)
        {

            ////****[P3-334] 
            ////Lot이나 Substract를 선택한 후 Draw Chart를 하면 Parameter Combo List에 Interlock이 발생된 Parameter를 다른 색깔로 표현하여 쉽게 찾을 수 있도록 요청 
            string _sfaultcount = string.Empty;
            int _ifaultcount = 0;

            alSpecParamAlias.Clear();
            alFaultParamAlias.Clear();
            alWarningParamAlias.Clear();

            _sfaultcount = dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_TRACE_FAULT_COUNT].ToString();
            _ifaultcount = int.Parse(_sfaultcount);

            LinkedList llstLotData = new LinkedList();

            if (_ifaultcount > 0)
            {
                string sModuleID = dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ID].ToString();
                string sLotID = dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_LOT_ID].ToString();

                llstLotData.Add(Definition.CONDITION_KEY_MODULE_ID, sModuleID);
                llstLotData.Add(Definition.CONDITION_KEY_LOT_ID, sLotID);

                DateTime dtStartTime = (DateTime)dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_START_DTTS];
                DateTime dtEndTime = (DateTime)dsTempFileData.Tables[0].Rows[0][Definition.CONDITION_KEY_END_DTTS];

                llstLotData.Add(Definition.CONDITION_KEY_START_DTTS, dtStartTime);
                llstLotData.Add(Definition.CONDITION_KEY_END_DTTS, dtEndTime);

                DataSet dsResultParam = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetFaultParamAlias", llstLotData.GetSerialData());

                if (dsResultParam != null && dsResultParam.Tables.Count > 0 && dsResultParam.Tables[0].Rows.Count > 0)
                {
                    // Fault List (Primary)
                    DataSet dsFaultParam = dsResultParam.Clone();
                    DataRow[] drFault = dsResultParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.CONDITION_KEY_FAULT_TYPE_CD, "F"));

                    if (drFault != null)
                    {
                        dsFaultParam.Merge(drFault);
                    }

                    // Warning List (Secondary)
                    DataSet dsWarningParam = dsResultParam.Clone();
                    DataRow[] drWarning = dsResultParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.CONDITION_KEY_FAULT_TYPE_CD, "W"));

                    if (drWarning != null)
                    {
                        dsWarningParam.Merge(drWarning);
                    }

                    dsResultParam.Dispose();
                    dsResultParam = null;

                    if ((dsFaultParam != null && dsFaultParam.Tables[0].Rows.Count > 0)
                        || (dsWarningParam != null && dsWarningParam.Tables[0].Rows.Count > 0)) // [2011.09.27 - Dylan] : check the warning conditions
                    {
                        if(dsFaultParam != null)
                        {
                            for (int i = 0; i < dsFaultParam.Tables[0].Rows.Count; i++)
                            {
                                string sEqpParamAlias = dsFaultParam.Tables[0].Rows[i][Definition.CONDITION_KEY_EQP_PARAM_ALIAS].ToString();

                                if (!alFaultParamAlias.Contains(sEqpParamAlias))
                                {
                                    alFaultParamAlias.Add(sEqpParamAlias);
                                }
                            }

                            dsFaultParam.Dispose();
                            dsFaultParam = null;
                        }

                        //================================================================
                        //  [2011.09.27 - Dylan]
                        //  Priority : Fault Parameter --> Warning Parameter
                        //  Both fault and warning, it just 'Fault'
                        for (int i = 0; i < dsWarningParam.Tables[0].Rows.Count; i++)
                        {
                            string sEqpParamAlias = dsWarningParam.Tables[0].Rows[i][Definition.CONDITION_KEY_EQP_PARAM_ALIAS].ToString();

                            if (!alFaultParamAlias.Contains(sEqpParamAlias)) // if parameter was contained 'Fault', no add to warning list.
                            {
                                alWarningParamAlias.Add(sEqpParamAlias);
                            }
                        }

                        dsWarningParam.Dispose();
                        dsWarningParam = null;
                        //================================================================

                        DataSet dsNew = dsParam.Clone();//bsprTraceParam.ActiveSheet.Clone();

                        // Multi Parameter Spread에서 Interlock이 발생한 parameter를 맨 위에 표시한다.
                        for (int i = 0; i < alFaultParamAlias.Count; i++)
                        {
                            string param_alias = alFaultParamAlias[i].ToString();

                            DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias.Replace("'", "''")));

                            if (dr != null && dr.Length > 0)
                            {
                                dsNew.Merge(dr);
                            }
                        }

                        for (int i = 0; i < alWarningParamAlias.Count; i++)
                        {
                            string param_alias = alWarningParamAlias[i].ToString();

                            DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias.Replace("'", "''")));

                            if (dr != null && dr.Length > 0)
                            {
                                dsNew.Merge(dr);
                            }
                        }

                        for (int i = 0; i < dsParam.Tables[0].Rows.Count; i++)
                        {
                            string param_alias = dsParam.Tables[0].Rows[i][Definition.CONDITION_KEY_PARAM_ALIAS].ToString();

                            if (!alFaultParamAlias.Contains(param_alias) && !alWarningParamAlias.Contains(param_alias))
                            {
                                DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias.Replace("'", "''")));

                                if (dr != null && dr.Length > 0)
                                {
                                    dsNew.Merge(dr);
                                }
                            }
                        }

                        dsParam.Clear();
                        dsParam = dsNew.Copy();
                    }
                }
            }

            return dsParam;
        }

        public DataSet GetParamChartData()
        {
            //Step ID List를 가져온다.
            string sParam1 = bcboFirstParam.SelectedValue.ToString();
            string sParam2 = bcboSecondParam.SelectedValue.ToString();

            if (sParam1 == sParam2)
            {
                return null;
            }

            //#01.Get Param Data Table
            ArrayList alParam = new ArrayList();

            if (!_dsAllHistory.Tables.Contains(sParam1))
            {
                DataTable dtFirst = (DataTable)bcboFirstParam.DataSource;
                DataRow[] dataFirst = dtFirst.Select(string.Format("param_key = ({0})", "'" + sParam1.Replace("'", "''") + "'"));

                if (dataFirst.Length > 0)
                {
                    string param_alias = ((DataRow)dataFirst[0])[Definition.CONDITION_KEY_PARAM_ALIAS].ToString();
                    alParam.Add(param_alias);
                }
            }
            if (!_dsAllHistory.Tables.Contains(sParam2))
            {
                DataTable dtSecond = (DataTable)bcboSecondParam.DataSource;
                DataRow[] dataSecond = dtSecond.Select(string.Format("param_key = ({0})", "'" + sParam2.Replace("'", "''") + "'"));

                if (dataSecond.Length > 0)
                {
                    string param_alias = ((DataRow)dataSecond[0])[Definition.CONDITION_KEY_PARAM_ALIAS].ToString();
                    alParam.Add(param_alias);
                }
            }

            // Get History DataSet
            GetHistoryData(alParam);
            //--

            //#02.Make ParamToParam Table
            DataSet dsData = new DataSet();

            ArrayList alstParam = new ArrayList();
            alstParam.Add(sParam1.Trim());
            alstParam.Add(sParam2.Trim());

            //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
            //_dsTwoParamData = GetParamHistoryData(alstParam);
            _dsTwoParamData = GetParamHistoryMergeDataSet(alstParam);

            if (!_dsTwoParamData.Tables.Contains(sParam1))
            {
                MSGHandler.DisplayMessage(MSGType.Error, String.Format(MultiLanguageHandler.getInstance().GetMessage(Definition.MSG_KEY_ERROR_NO_EXIST_PARAM), sParam1));
                return null;
            }
            if (!_dsTwoParamData.Tables.Contains(sParam2))
            {
                MSGHandler.DisplayMessage(MSGType.Error, String.Format(MultiLanguageHandler.getInstance().GetMessage(Definition.MSG_KEY_ERROR_NO_EXIST_PARAM), sParam2));
                return null;
            }

            DataTable dtParameter1 = _dsTwoParamData.Tables[sParam1].Copy();
            _sFirstParam = sParam1;

            dtParameter1.TableName = "Param to Param";
            if (dtParameter1.Columns.Contains("value"))
            {
                //# FDC-2231 Lot History의 Param To Param 좌표 값 불 일치
                //  X축을 VALUE로 Sorting하기 위해 Number Type의 Param에 대해 double type으로 converting
                DataTable dtParamBcbo = (DataTable)bcboFirstParam.DataSource;
                DataRow[] drFirst = dtParamBcbo.Select(Definition.CONDITION_KEY_PARAM_KEY + " = '" + bcboFirstParam.SelectedValue.ToString().Replace("'", "''") + "'");
                string sFirstDataTypeCD = drFirst[0][Definition.BLOB_FIELD_NAME_DATA_TYPE_CD].ToString();

                if (sFirstDataTypeCD.Equals(Definition.PARAM_DATA_TYPE_FLT) || sFirstDataTypeCD.Equals(Definition.PARAM_DATA_TYPE_INT) || sFirstDataTypeCD.Equals(Definition.PARAM_DATA_TYPE_LONG))
                {
                    try
                    {
                        dtParameter1.Columns.Add("X", typeof(double));

                        int iColX = dtParameter1.Columns.IndexOf("X");
                        int iColValue = dtParameter1.Columns.IndexOf("value");

                        foreach (DataRow dr in dtParameter1.Rows)
                        {
                            dr[iColX] = Convert.ToDouble(dr[iColValue]);
                        }

                        dtParameter1.Columns.RemoveAt(iColValue);
                    }
                    catch (Exception ex)
                    {
                        LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);

                        if (dtParameter1.Columns.Contains("X") && dtParameter1.Columns.Contains("value"))
                        {
                            dtParameter1.Columns.Remove("X");
                            dtParameter1.Columns["value"].ColumnName = "X";
                        }
                    }
                }
                else
                {
                    dtParameter1.Columns["value"].ColumnName = "X";
                }
            }

            RemoveColumnForParamChart(dtParameter1);

            DataTable dtParameter2 = _dsTwoParamData.Tables[sParam2].Copy();
            _sSecondParam = sParam2;

            dtParameter2.TableName = "Param to Param";
            if (dtParameter2.Columns.Contains("value"))
            {
                dtParameter2.Columns["value"].ColumnName = "Y";
            }

            RemoveColumnForParamChart(dtParameter2);

            dtParameter2.PrimaryKey = new DataColumn[] { dtParameter2.Columns["time"] };

            dsData.Tables.Add(dtParameter1);
            dsData.Merge(dtParameter2, false, MissingSchemaAction.AddWithKey);

            return dsData;
        }

        public DataSet GetSingleParamChartData(string sParamKey, string sParamAlias, string sSlotList, string sSubstrateList)
        {
            if (null != _dsSingleParamData)
            {
                _dsSingleParamData.Dispose();
            }

            //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
            //DataTable dtParam = GetParamHistoryData(sParamKey);
            _dsSingleParamData = GetParamHistoryDataSet(sParamKey);

            if (_dsSingleParamData == null)
            {
                // DataSet을 가져온다.
                ArrayList alParamList = new ArrayList();
                alParamList.Add(sParamAlias);

                // Get History DataSet
                GetHistoryData(alParamList);

                _dsSingleParamData = GetParamHistoryDataSet(sParamKey);
                if (_dsSingleParamData == null)
                {
                    return null;
                }
            }

            DataSet dsChart = new DataSet();

            if (sSlotList != string.Empty && sSubstrateList == string.Empty)
            {
                if (sSlotList == Definition.VARIABLE_ALL)
                {
                    dsChart = _dsSingleParamData;
                }
                else
                {
                    ArrayList alList = CommonUtility.ConvertStringToArray(sSlotList);
                    sSlotList = CommonUtility.ConvertArrayIntoStringList(alList, "'", ",");

                    foreach(DataTable dt in _dsSingleParamData.Tables)
                    {
                        DataSet dsTmp = new DataSet();
                        dsTmp.Merge(dt.Select(String.Format("{0} in ({1})", Definition.BLOB_FIELD_NAME_SLOT, sSlotList)));
                        if (dsTmp.Tables.Count > 0)
                        {
                            dsTmp.Tables[0].TableName = dt.TableName;
                            dsChart.Tables.Add(dsTmp.Tables[0].Copy());
                        }
                    }
                }
            }
            else if (sSlotList == string.Empty && sSubstrateList != string.Empty)
            {
                if (sSubstrateList == Definition.VARIABLE_ALL)
                {
                    dsChart = _dsSingleParamData;
                }
                else
                {
                    ArrayList alList = CommonUtility.ConvertStringToArray(sSubstrateList);
                    sSubstrateList = CommonUtility.ConvertArrayIntoStringList(alList, "'", ",");

                    foreach (DataTable dt in _dsSingleParamData.Tables)
                    {
                        DataSet dsTmp = new DataSet();
                        dsTmp.Merge(dt.Select(String.Format("{0} in ({1})", Definition.BLOB_FIELD_NAME_SUBSTRATEID, sSubstrateList)));
                        if (dsTmp.Tables.Count > 0)
                        {
                            dsTmp.Tables[0].TableName = dt.TableName;
                            dsChart.Tables.Add(dsTmp.Tables[0].Copy());
                        }
                    }
                }
            }
            else
            {
                dsChart = _dsSingleParamData;
            }

            return dsChart;
        }

        public DataSet GetMultiParamChartData(string sSlotList, Dictionary<string, string> dicSelectedParamList)
        {
            //History data를 가져온다.
            if (alEqpParamAlias == null)
            {
                alEqpParamAlias = new ArrayList();
            }
            else
            {
                alEqpParamAlias.Clear();
            }

            if (alEqpParamAlias_TrendChart == null)
            {
                alEqpParamAlias_TrendChart = new ArrayList();
            }
            else
            {
                alEqpParamAlias_TrendChart.Clear();
            }

            ArrayList alstParam = new ArrayList();
            ArrayList alParamAlias = new ArrayList();

            foreach (KeyValuePair<string, string> kv in dicSelectedParamList)
            {
                //kv.Key : ParamAlias
                //kv.Value : ParamKey

                //DataTable dtTemp = GetParamHistoryData(kv.Value);
                //if (dtTemp == null)
                //{
                //    alParamAlias.Add(kv.Key);
                //}
                DataSet dsTemp = GetParamHistoryDataSet(kv.Value);
                if (dsTemp == null)
                {
                    alParamAlias.Add(kv.Key);
                }

                alEqpParamAlias.Add(kv.Key);
                alEqpParamAlias_TrendChart.Add(kv.Key);
                alstParam.Add(kv.Value);
            }


            if (alParamAlias.Count > 0)
            {
                // Get History DataSet
                GetHistoryData(alParamAlias);
            }

            //현재 선택된 Param의 DataSet을 만든다.
            //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
            //_dsMultiParamData = GetParamHistoryData(alstParam);
            _dsMultiParamData = GetParamHistoryDataSet(alstParam);

            DataSet dsSlotData = new DataSet();

            if (sSlotList == Definition.VARIABLE_ALL || sSlotList == string.Empty)
            {
                dsSlotData = _dsMultiParamData;
            }
            else
            {
                ArrayList alList = CommonUtility.ConvertStringToArray(sSlotList);
                sSlotList = CommonUtility.ConvertArrayIntoStringList(alList, "'", ",");

                for (int i = 0; i < _dsMultiParamData.Tables.Count; i++)
                {
                    dsSlotData.Merge(_dsMultiParamData.Tables[i].Select(String.Format("{0} in ({1})", Definition.BLOB_FIELD_NAME_SLOT, sSlotList), "time asc"));
                }
            }

            return dsSlotData;
        }

        /// <summary>
        ///Fault  난 부분을 ColorBand로 그려준다.
        /// </summary>
        /// <param name="dt">Fault Time</param>
        public void DrawFaultLine(DateTime dt)
        {
            _dttFaultTime = dt;
            DateTime dtStart = dt.AddSeconds(-1);
            DateTime dtEnd = dt.AddSeconds(1);
            uchartSingle.AddColorLineOfVert(Steema.TeeChart.Utils.DateTime(dt), Color.Orange);
        }

        public void SetConfigurableTableData(DataSet ds, Dictionary<string, string> addedColumnList)
        {
            uchartSingle.SetConfigurableTableData(ds, addedColumnList);
            uchartTrendChart.SetConfigurableTableData(ds, addedColumnList);
            if(this._defaultTab)
            {
                btctlChart.SelectedIndex = 1;
            }
        }

        public void SetNoAlarmTraceSearchLot(LinkedList llstSearchLot)
        {
            if (this._dsNoAlarmTraceSearchLot != null)
            {
                this._dsNoAlarmTraceSearchLot.Clear();
                this._dsNoAlarmTraceSearchLot.Dispose();
            }

            this._dsNoAlarmTraceSearchLot = new DataSet();
            this._dsNoAlarmTraceSearchLot.Tables.Add(new DataTable("Metrology"));

            string[] rowValue = new string[llstSearchLot.Count];
            for (int i = 0; i < llstSearchLot.Count; i++)
            {
                string columnName = llstSearchLot.GetKey(i).ToString();
                rowValue[i] = llstSearchLot.GetValue(i).ToString();
                this._dsNoAlarmTraceSearchLot.Tables["Metrology"].Columns.Add(columnName);
            }
            this._dsNoAlarmTraceSearchLot.Tables["Metrology"].Rows.Add(rowValue);
        }

        #endregion

        #region : Private

        private void DrawSingleChart(bool bBtnClick)
        {
            if (_dsSingleParamData == null && bBtnClick)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(Definition.MSG_KEY_NO_DATA_TO_DRAW));
                return;
            }

            bool bShowMsg = false;

            try
            {
                // Draw Button Click
                uchartSingle.Clear();
                uchartSingle.isSetTmpData = true;//2016.01.15 dkshin chartTypeNmae add.
                _isSeriesChanged = false;
                _seriesList.Clear();

                if (_dsMetrology != null)
                {
                    _dsMetrology.Dispose();
                    _dsMetrology = null;
                }

                if (bcboParam.SelectedValue == null)
                {
                    return;
                }

                if (!_bShowMsg)
                {
                    EESProgressBar.ShowProgress(this, "LOADING DATA", true);
                    _bShowMsg = true;
                    bShowMsg = true;
                }

                string sParamKey = bcboParam.SelectedValue.ToString();
                string sSlotList = ccboSlot.Text;
                string sSubstrateList = ccboSubstrate.Text;

                alEqpParamAlias = new ArrayList();
                alEqpParamAlias_Single = new ArrayList();

                DataTable dtSingleParam = (DataTable)bcboParam.DataSource;
                DataRow[] dr = dtSingleParam.Select(string.Format("param_key = ({0})", "'" + sParamKey.Replace("'", "''") + "'"));

                string sParamAlias = ((DataRow)dr[0])[Definition.CONDITION_KEY_PARAM_ALIAS].ToString();
                string sParamType = ((DataRow)dr[0])[Definition.CONDITION_KEY_DATA_TYPE_CD].ToString();
                string unitMark = ((DataRow)dr[0])[Definition.CONDITION_KEY_UNIT].ToString();

                alEqpParamAlias.Add(sParamAlias);
                alEqpParamAlias_Single.Add(sParamAlias);

                DataSet dsChart = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetSingleParamChartData", sParamKey, sParamAlias, sSlotList, sSubstrateList);

                if (dsChart == null || dsChart.Tables.Count < 1)
                    return;

                uchartSingle.UNIT_MARK = unitMark;
                uchartSingle.Get_Chart().Chart.Axes.Left.Labels.ValueFormat = "#,##0.###";
                uchartSingle.ShowLoadingMsg = true;

                EESProgressBar.ShowProgress(this, "DRAWING CHART", false);

                //2016.01.15 dkshin chartTypeNmae add.
                const string NODE_PATH = "/Settings/page/PageConfig/Item";
                string chart_type_keep = _initialization.GetConfigurationValue(Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC, NODE_PATH, Definition.CONFIG_KEY_LOT_HISTORY_CHART_TYPE_KEEP);

                //#MEMORY
                if (_useTraceDataForMemroy)
                {
                    uchartSingle.Get_Chart().PointCrossLine.IsDrawPointCrossLine = true;
                    uchartSingle.DrawUTChartForMemory(uchartSingle, typeof(ExtremeBFastLine), dsChart, _traceTrxDataInfo, "", "Time", "Value", ChartForm.Expand);
                }
                else
                {
                    //2016.01.15 dkshin chartTypeNmae add.
                    uchartSingle.Get_Chart().PointCrossLine.IsDrawPointCrossLine = true;
                    //uchartSingle.DrawUTChart(uchartSingle, typeof(ExtremeBFastLine), dsChart, "", "Time", "Value", ChartForm.Expand);
                    if (chart_type_keep.Contains("Y"))
                    {
                        if (uchartSingle.chartTypeNumVal == 0)
                        {
                            uchartSingle.DrawUTChart(uchartSingle, typeof(ExtremeBFastLine), dsChart, "", "Time", "Value", ChartForm.Expand);
                        }
                        else if (uchartSingle.chartTypeNumVal == 1)
                        {
                            uchartSingle.DrawUTChart(uchartSingle, typeof(ExtremeBFastLine), dsChart, "", "Time", "Value", ChartForm.Lot_To_Lot);
                        }
                        else if (uchartSingle.chartTypeNumVal == 2)
                        {
                            uchartSingle.DrawUTChart(uchartSingle, typeof(ExtremeBFastLine), dsChart, "", "Time", "Value", ChartForm.Slot_To_Slot);
                        }
                        else if (uchartSingle.chartTypeNumVal == 3)
                        {
                            uchartSingle.DrawUTChart(uchartSingle, typeof(ExtremeBFastLine), dsChart, "", "Time", "Value", ChartForm.Step_To_Step);
                        }
                    }
                    else
                    {
                        uchartSingle.Get_Chart().PointCrossLine.IsDrawPointCrossLine = true;
                        uchartSingle.DrawUTChart(uchartSingle, typeof(ExtremeBFastLine), dsChart, "", "Time", "Value", ChartForm.Expand);
                    }
                }

                _dMinAxes = uchartSingle.Get_Chart().Chart.Axes.Left.Minimum;
                _dMaxAxes = uchartSingle.Get_Chart().Chart.Axes.Left.Maximum;
                _dAxesSize = _dMaxAxes - _dMinAxes;

                if (sParamType != Definition.PARAM_DATA_TYPE_STR && sParamType != Definition.PARAM_DATA_TYPE_BOO)
                {
                    if (bBtnClick)
                    {
                        bcbViewSpec_CheckedChanged(null, null);
                    }
                    else // 무조건 View spec check true
                    {
                        if (bcbViewSpec.Checked)
                        {
                            bcbViewSpec_CheckedChanged(null, null);
                        }
                        else
                        {
                            bcbViewSpec.Checked = true;
                        }
                    }
                }

                if (_dttFaultTime > DateTime.MinValue)
                {
                    uchartSingle.AddColorLineOfVert(Steema.TeeChart.Utils.DateTime(_dttFaultTime), Color.Orange);
                }

                if (IsDrawTraceDataBySummary)
                {
                    string[] keys = StrKeyforSearch.Split('^');
                    DataRow[] sumData = dsChart.Tables[0].Select("lotid = '"+keys[0]+"' AND " + 
                        "substrateid = '" + keys[1] + "' AND " + 
                        "recipe = '" + keys[2] + "' AND " + 
                        "step = '" + keys[3] + "'", "time asc");

                    uchartSingle.AddColorLineOfVert(Steema.TeeChart.Utils.DateTime((DateTime)sumData[0]["time"]), Color.Green);
                    uchartSingle.AddColorLineOfVert(Steema.TeeChart.Utils.DateTime((DateTime)sumData[sumData.Length - 1]["time"]), Color.Orange);
                }
            }
            catch (Exception ex)
            {
                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    if (_bShowMsg || bShowMsg)
                    {
                        EESProgressBar.CloseProgress(this);
                        _bShowMsg = false;
                        bShowMsg = false;
                    }
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message);

                    OnCancel(null);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
            }
            finally
            {
                if (bShowMsg)
                {
                    EESProgressBar.CloseProgress(this);
                    _bShowMsg = false;
                }

                CommonUtility.FormActivate(this);
            }
        }

        private void DrawChartButtonClick() //Multi Parameter Chart
        {
            bool bShowMsg = false;

            try
            {
                if (!_bShowMsg)
                {
                    EESProgressBar.ShowProgress(this, "LOADING DATA", true);
                    _bShowMsg = true;
                    bShowMsg = true;
                }

                string sSlotList = ccboMultiSlot.Text;
                string sUnitMark = string.Empty;

                //#01. Get Selected Param List
                ArrayList alCheckedList = bsprTraceParam.GetCheckedList(0);

                Dictionary<string, string> dicSelectedParamList = new Dictionary<string, string>();

                for (int i = 0; i < alCheckedList.Count; i++)
                {
                    int nIndex = Convert.ToInt32(alCheckedList[i]);

                    if (bsprTraceParam.GetCellValue(nIndex, 0) == null)
                    {
                        continue;
                    }

                    string check = bsprTraceParam.GetCellValue(nIndex, 0).ToString();
                    if (check.ToUpper() == ("true").ToUpper())
                    {
                        string sParamAlias = bsprTraceParam.GetCellValue(nIndex, _iParamAliasColIndex).ToString();
                        string sParamKey = bsprTraceParam.GetCellValue(nIndex, _iParamKeyColIndex).ToString();

                        if (!dicSelectedParamList.ContainsKey(sParamAlias))
                        {
                            dicSelectedParamList.Add(sParamAlias, sParamKey);
                        }

                        if (i > 0)
                        {
                            if (sUnitMark.Length > 0 && sUnitMark != bsprTraceParam.GetCellValue(nIndex, _iParamUnitColIndex).ToString())
                            {
                                sUnitMark = string.Empty;
                            }
                        }
                        else
                        {
                            sUnitMark = bsprTraceParam.GetCellValue(nIndex, _iParamUnitColIndex).ToString();
                        }
                    }
                }

                //#02. Get Selected Param Data 
                //DataSet dsSlotData = GetMultiParamChartData();
                DataSet dsSlotData = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetMultiParamChartData", sSlotList, dicSelectedParamList);

                dicSelectedParamList.Clear();
                dicSelectedParamList = null;

                //#03. Draw Chart
                uchartTrendChart.Get_Chart().Chart.Axes.Left.Labels.ValueFormat = "#,##0.###";
                uchartTrendChart.UNIT_MARK = sUnitMark;

                //#MEMORY
                if (_useTraceDataForMemroy)
                {
                    uchartTrendChart.Get_Chart().PointCrossLine.IsDrawPointCrossLine = true;
                    uchartTrendChart.DrawUTChartForMemory(uchartTrendChart, typeof(ExtremeBFastLine), dsSlotData, _traceTrxDataInfo, "", Definition.BLOB_FIELD_NAME_TIME, Definition.BLOB_FIELD_NAME_PARAM_VALUE, ChartForm.Expand);
                }
                else
                {
                    //2016.01.15 dkshin chartTypeNmae add.
                    const string NODE_PATH = "/Settings/page/PageConfig/Item";
                    string chart_type_keep = _initialization.GetConfigurationValue(Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC, NODE_PATH, Definition.CONFIG_KEY_LOT_HISTORY_CHART_TYPE_KEEP);

                    if (chart_type_keep.Contains("Y"))
                    {
                        uchartTrendChart.Get_Chart().PointCrossLine.IsDrawPointCrossLine = true;

                        if (uchartTrendChart.chartTypeNumVal == 0)
                        {
                            uchartTrendChart.DrawUTChart(uchartTrendChart, typeof(ExtremeBFastLine), dsSlotData, "", Definition.BLOB_FIELD_NAME_TIME, Definition.BLOB_FIELD_NAME_PARAM_VALUE, ChartForm.Expand);
                        }
                        else if (uchartTrendChart.chartTypeNumVal == 1)
                        {
                            uchartTrendChart.DrawUTChart(uchartTrendChart, typeof(ExtremeBFastLine), dsSlotData, "", Definition.BLOB_FIELD_NAME_TIME, Definition.BLOB_FIELD_NAME_PARAM_VALUE, ChartForm.Lot_To_Lot);
                        }
                        else if (uchartTrendChart.chartTypeNumVal == 2)
                        {
                            uchartTrendChart.DrawUTChart(uchartTrendChart, typeof(ExtremeBFastLine), dsSlotData, "", Definition.BLOB_FIELD_NAME_TIME, Definition.BLOB_FIELD_NAME_PARAM_VALUE, ChartForm.Slot_To_Slot);
                        }
                        else if (uchartTrendChart.chartTypeNumVal == 3)
                        {
                            uchartTrendChart.DrawUTChart(uchartTrendChart, typeof(ExtremeBFastLine), dsSlotData, "", Definition.BLOB_FIELD_NAME_TIME, Definition.BLOB_FIELD_NAME_PARAM_VALUE, ChartForm.Step_To_Step);
                        }
                    }
                    else
                    {
                        uchartTrendChart.Get_Chart().PointCrossLine.IsDrawPointCrossLine = true;
                        uchartTrendChart.DrawUTChart(uchartTrendChart, typeof(ExtremeBFastLine), dsSlotData, "", Definition.BLOB_FIELD_NAME_TIME, Definition.BLOB_FIELD_NAME_PARAM_VALUE, ChartForm.Expand);
                    }
                }

                _dMinAxes = uchartTrendChart.Get_Chart().Chart.Axes.Left.Minimum;
                _dMaxAxes = uchartTrendChart.Get_Chart().Chart.Axes.Left.Maximum;
                _dAxesSize = _dMaxAxes - _dMinAxes;

                for (int i = 0; i < bsprTraceParam.RowCount(); i++)
                {
                    string check = bsprTraceParam.GetCellText(i, 0);
                    string spec = bsprTraceParam.GetCellText(i, _iSpecExistColIndex);

                    if (check.ToUpper() == "TRUE")
                    {
                        string right = bsprTraceParam.GetCellText(i, _iRightColIndex);
                        if (right.ToUpper() == "TRUE")
                        {
                            uchartTrendChart.Axes_Right(bsprTraceParam.GetCellText(i, _iParamNameColIndex));
                            if (spec.ToUpper() == "TRUE")
                            {
                                int nCount = uchartTrendChart.GetChartSeriesCount();
                                for (int j = 0; j < nCount; j++)
                                {
                                    if (uchartTrendChart.GetChartSeries(j).GetType() == typeof(HighLow))
                                    {
                                        uchartTrendChart.GetChartSeries(j).VertAxis = VerticalAxis.Right;
                                    }
                                }

                            }
                        }
                        else
                        {
                            if (spec.ToUpper() == "TRUE")
                            {
                                uchartTrendChart.DrawSeriesSpec(bsprTraceParam.GetCellValue(i, _iParamKeyColIndex).ToString(), false);
                            }
                        }
                    }
                }

                if (_dttFaultTime > DateTime.MinValue)
                {
                    uchartTrendChart.AddColorLineOfVert(Steema.TeeChart.Utils.DateTime(_dttFaultTime), Color.Orange);
                }
            }
            catch (Exception ex)
            {
                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    if (_bShowMsg || bShowMsg)
                    {
                        EESProgressBar.CloseProgress(this);
                        _bShowMsg = false;
                        bShowMsg = false;
                    }
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
            }
            finally
            {
                if (bShowMsg)
                {
                    EESProgressBar.CloseProgress(this);
                    _bShowMsg = false;
                }
                CommonUtility.FormActivate(this);
            }
        }

        private void DeleteChartSpec(string tableName)
        {
            //Spec 삭제
            int nCount = uchartTrendChart.GetChartSeriesCount();
            if (nCount <= 0)
            {
                return;
            }

            for (int i = nCount - 1; i >= 0; i--)
            {
                if (uchartTrendChart.GetChartSeries(i).GetType() == typeof(HighLow))
                {
                    uchartTrendChart.Get_Chart().Chart.Series.Remove(uchartTrendChart.GetChartSeries(i));
                }
            }
        }

        private void RemoveColumnForParamChart(DataTable dt)
        {
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_ALIAS)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_ALIAS);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_DATA_TYPE_CD)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_DATA_TYPE_CD);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_UNIT)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_UNIT);

            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_TARGET);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_USL);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_UCL);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_LCL);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_LSL);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET_1)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_TARGET_1);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL_1)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_USL_1);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL_1)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_UCL_1);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL_1)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_LCL_1);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL_1)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_LSL_1);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT_1)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT_1);
            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS)) dt.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS);
        }

        private void GetHeaderInfo(LinkedList llstData, string sParamkey)
        {
            traceTrxDataParse = new Common.TraceTrxDataParse(true, false, DataRestrictionFilter);

            DataSet dsInfo = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(traceTrxDataParse, "GetContextInfo", llstData);
            _dsLotInfo = dsInfo;

            ////****[P3-334] 
            ////Lot이나 Substract를 선택한 후 Draw Chart를 하면 Parameter Combo List에 Interlock이 발생된 Parameter를 다른 색깔로 표현하여 쉽게 찾을 수 있도록 요청 
            DataSet dsParam = this.GetParamList(sParamkey);
            if (!DataRestrictionFilter.IsDataRestiction)
            {
                dsParam = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "MakeSortedFaultWarningParamList", llstData, dsParam);
            }

            this.SetSlotStepComboBoxData();

            bsprTraceParam.ClearData();
            bsprTraceParam.DataSet = dsParam;

            // Multi Parameter Spread에서 Interlock이 발생한 parameter를 빨간색으로 표시힌다.
            for (int i = 0; i < dsParam.Tables[0].Rows.Count; i++)
            {
                if (alFaultParamAlias.Contains(dsParam.Tables[0].Rows[i][Definition.CONDITION_KEY_PARAM_ALIAS].ToString()))
                {
                    bsprTraceParam.ActiveSheet.Cells[i, _iParamAliasColIndex].ForeColor = Color.Red;
                }
                //  [2011.09.27] Dylan : warning list color : yellow (DarkGoldenrod)
                else if (alWarningParamAlias.Contains(dsParam.Tables[0].Rows[i][Definition.CONDITION_KEY_PARAM_ALIAS].ToString()))
                {
                    bsprTraceParam.ActiveSheet.Cells[i, _iParamAliasColIndex].ForeColor = Color.DarkGoldenrod;
                }
            }

            this.SetParamComboBoxData(llstData, dsParam);

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        private void SetParamComboBoxData(LinkedList llstData, DataSet dsParam)
        {
            DataTable dtParam = dsParam.Tables[0];

            // # Param to Param combo setting
            DataTable dtCopy1 = dtParam.Copy();
            bcboFirstParam.DisplayMember = Definition.CONDITION_KEY_PARAM_ALIAS;
            bcboFirstParam.ValueMember = Definition.CONDITION_KEY_PARAM_KEY;
            bcboFirstParam.DataSource = dtCopy1;

            DataTable dtCopy2 = dtParam.Copy();
            bcboSecondParam.DisplayMember = Definition.CONDITION_KEY_PARAM_ALIAS;
            bcboSecondParam.ValueMember = Definition.CONDITION_KEY_PARAM_KEY;
            bcboSecondParam.DataSource = dtCopy2;

            //# single parameter
            DataTable dtSingleParam = dtParam.Copy();
            bcboParam.DisplayMember = Definition.CONDITION_KEY_PARAM_ALIAS;
            bcboParam.ValueMember = Definition.CONDITION_KEY_PARAM_KEY;

            // 선택된 Param이 있으면 해당 Param이 선택되어지도록 함
            if (llstData.Contains(Definition.CONDITION_KEY_PARAM_ALIAS))
            {
                string sParamAlias = llstData[Definition.CONDITION_KEY_PARAM_ALIAS].ToString();

                if (!dtSingleParam.Rows[0][Definition.CONDITION_KEY_PARAM_ALIAS].Equals(sParamAlias))
                {
                    bcboParam.SelectedIndexChanged -= new EventHandler(bcboParam_SelectedIndexChanged);

                    bcboParam.DataSource = dtSingleParam;

                    bcboParam.SelectedIndexChanged += new EventHandler(bcboParam_SelectedIndexChanged);

                    bcboParam.Text = sParamAlias;
                }
                else
                {
                    bcboParam.DataSource = dtSingleParam;
                }
            }
            else
            {
                bcboParam.DataSource = dtSingleParam;
            }
        }

        private void SetSlotStepComboBoxData()
        {
            DataTable dtSlot = _dsLotInfo.Tables[Definition.BLOB_FIELD_NAME_SUBSTRATE_INFO];
            DataTable dtStep = _dsLotInfo.Tables[Definition.BLOB_FIELD_NAME_STEP_INFO];

            ccboMultiSlot.Items.Add(Definition.VARIABLE_ALL);
            ccboSubstrate.Items.Add(Definition.VARIABLE_ALL);
            ccboSlot.Items.Add(Definition.VARIABLE_ALL);
            cboStep.Items.Add(Definition.VARIABLE_ALL);

            ccboMultiSlot.IsIncludeAll = true;
            ccboSubstrate.IsIncludeAll = true;
            ccboSlot.IsIncludeAll = true;
            cboStep.IsIncludeAll = true;

            // 2010.02.26 by Zoe : [P3-1346] - FDC Trace DAta Chart UI 기능 개선건 (중복제거)
            for (int i = 0; i < dtSlot.Rows.Count; i++)
            {
                string slot = dtSlot.Rows[i][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                string substrate = dtSlot.Rows[i][Definition.BLOB_FIELD_NAME_SUBSTRATEID].ToString();

                if (slot != string.Empty && !ccboSlot.Items.Contains(slot))
                {
                    if (!ccboMultiSlot.Items.Contains(slot))
                    {
                        ccboMultiSlot.Items.Add(slot);
                    }
                    if (!ccboSlot.Items.Contains(slot))
                    {
                        ccboSlot.Items.Add(slot);
                    }
                }
                if (substrate != string.Empty && !ccboSubstrate.Items.Contains(substrate))
                {
                    ccboSubstrate.Items.Add(substrate);
                }
            }

            for (int i = 0; i < dtStep.Rows.Count; i++)
            {
                string step = dtStep.Rows[i][Definition.BLOB_FIELD_NAME_STEP].ToString();
                if (step != string.Empty && !cboStep.Items.Contains(step))
                {
                    cboStep.Items.Add(step);
                }
            }
        }

        private void SetInterfaceConfig()
        {
            if (_MsgBusType == null)
            {
                CommonCodeData codeData = new CommonCodeData();

                _MsgBusType = codeData.GetMsgBusType();

                if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_TIB))
                {
                    //#TIB RECIVE CONIFG
                    _tibClientConfig = codeData.GetTIBConfig(Definition.TARGET_SEND_CLIENT_TIB);

                    //#TIB SEND CONIFG
                    _tibServerConfig = codeData.GetTIBConfig(Definition.TARGET_SEND_SERVER_TIB);
                }
                else if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_AMQ))
                {
                    //#ActiveMQ RECIVE CONIFG
                    _amqClientConfig = codeData.GetActiveMQConfig(Definition.TARGET_SEND_CLIENT_AMQ);

                    //#ActiveMQ SEND CONIFG
                    _amqServerConfig = codeData.GetActiveMQConfig(Definition.TARGET_SEND_SERVER_AMQ);
                }
                else if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_RMQ))
                {
                    //#ActiveMQ RECIVE CONIFG
                    _rmqClientConfig = codeData.GetRocketMQConfig(Definition.TARGET_SEND_CLIENT_RMQ);

                    //#ActiveMQ SEND CONIFG
                    _rmqServerConfig = codeData.GetRocketMQConfig(Definition.TARGET_SEND_SERVER_RMQ);
                }
            }
        }

        private void GetHeaderInfoForTemp(DataSet dsTempFileData, string sParamkey)
        {
            traceTrxDataParse = new Common.TraceTrxDataParse(true, false, DataRestrictionFilter);

            _dsLotInfo = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(traceTrxDataParse, "GetContextInfo", dsTempFileData);

            DataSet dsParam = this.GetParamList(sParamkey);

            this.SetSlotStepComboBoxData();

            if (!DataRestrictionFilter.IsDataRestiction)
            {
                dsParam = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "MakeSortedFaultWarningParamListForTemp", dsTempFileData, dsParam);
            }

            bsprTraceParam.ClearData();
            bsprTraceParam.DataSet = dsParam;

            for (int i = 0; i < dsParam.Tables[0].Rows.Count; i++)
            {
                if (alFaultParamAlias.Contains(dsParam.Tables[0].Rows[i][Definition.CONDITION_KEY_PARAM_ALIAS].ToString()))
                {
                    bsprTraceParam.ActiveSheet.Cells[i, _iParamAliasColIndex].ForeColor = Color.Red;
                }
                //  [2011.09.27] Dylan : warning list color : yellow (DarkGoldenrod)
                else if (alWarningParamAlias.Contains(dsParam.Tables[0].Rows[i][Definition.CONDITION_KEY_PARAM_ALIAS].ToString()))
                {
                    bsprTraceParam.ActiveSheet.Cells[i, _iParamAliasColIndex].ForeColor = Color.DarkGoldenrod;
                }
            }

            DataTable dtParam = dsParam.Tables[0];

            // Param combo setting
            DataTable dtCopy1 = dtParam.Copy();
            bcboFirstParam.DisplayMember = Definition.CONDITION_KEY_PARAM_ALIAS;
            bcboFirstParam.ValueMember = Definition.CONDITION_KEY_PARAM_KEY;
            bcboFirstParam.DataSource = dtCopy1;

            DataTable dtCopy2 = dtParam.Copy();
            bcboSecondParam.DisplayMember = Definition.CONDITION_KEY_PARAM_ALIAS;
            bcboSecondParam.ValueMember = Definition.CONDITION_KEY_PARAM_KEY;
            bcboSecondParam.DataSource = dtCopy2;

            // single parameter
            DataTable dtSingleParam = dtParam.Copy();
            bcboParam.DisplayMember = Definition.CONDITION_KEY_PARAM_ALIAS;
            bcboParam.ValueMember = Definition.CONDITION_KEY_PARAM_KEY;
            bcboParam.DataSource = dtSingleParam;
        }

        private DataTable GetParamHistoryData(string key)
        {
            DataTable dt = null;

            try
            {
                if (_dsAllHistory != null && _dsAllHistory.Tables.Count > 0)
                {
                    if (_dsAllHistory.Tables.Contains(key))
                    {
                        dt = _dsAllHistory.Tables[key].Copy();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dt;
        }

        private DataSet GetParamHistoryDataSet(string key)
        {
            DataSet ds = null;
            try
            {
                if (_dsAllHistory != null && _dsAllHistory.Tables.Count > 0)
                {
                    foreach(DataTable dt in _dsAllHistory.Tables)
                    {
                        if (dt.TableName.EndsWith(key)){
                            if (ds == null) ds = new DataSet();
                            ds.Tables.Add(dt.Copy());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

        private DataSet GetParamHistoryMergeDataSet(string key)
        {
            DataSet ds = null;
            try
            {
                if (_dsAllHistory != null && _dsAllHistory.Tables.Count > 0)
                {
                    foreach (DataTable dt in _dsAllHistory.Tables)
                    {
                        if (dt.TableName.EndsWith(key))
                        {
                            if (ds == null)
                            {
                                ds = new DataSet();
                                DataTable dtTemp = dt.Copy();
                                dtTemp.TableName = key;
                                ds.Tables.Add(dtTemp);
                            }
                            else
                            {
                                ds.Tables[key].Merge(dt);
                            }
                            //ds.Merge(dt.Select());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

        private DataSet GetParamHistoryData(ArrayList key)
        {
            DataSet ds = new DataSet();

            try
            {
                if (_dsAllHistory != null && _dsAllHistory.Tables.Count > 0)
                {
                    for (int i = 0; i < key.Count; i++)
                    {
                        string sKey = key[i].ToString();
                        if (_dsAllHistory.Tables.Contains(sKey))
                        {
                            DataTable dt = _dsAllHistory.Tables[sKey].Copy();
                            ds.Tables.Add(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

        private DataSet GetParamHistoryDataSet(ArrayList key)
        {
            DataSet ds = new DataSet();

            try
            {
                if (_dsAllHistory != null && _dsAllHistory.Tables.Count > 0)
                {
                    for (int i = 0; i < key.Count; i++)
                    {
                        string sKey = key[i].ToString();
                        DataSet dsTemp = GetParamHistoryDataSet(sKey);
                        if (dsTemp != null)
                        {
                            ds.Merge(dsTemp);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

        private DataSet GetParamHistoryMergeDataSet(ArrayList key)
        {
            DataSet ds = new DataSet();

            try
            {
                if (_dsAllHistory != null && _dsAllHistory.Tables.Count > 0)
                {
                    for (int i = 0; i < key.Count; i++)
                    {
                        string sKey = key[i].ToString();
                        DataSet dsTemp = GetParamHistoryMergeDataSet(sKey);
                        if (dsTemp != null)
                        {
                            ds.Merge(dsTemp);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

        private bool IsDuplicatedParameter(string rawid)
        {
            for (int i = 0; i < bsprTraceParam.RowCount(); i++)
            {
                string sRawID = bsprTraceParam.GetCellValue(i, _iParamRawidColIndex).ToString();
                if (sRawID == rawid)
                {
                    return true;
                }
            }
            return false;
        }

        private void UncheckParamSelect(int row)
        {
            if (row < 0)
            {
                for (int i = 0; i < bsprTraceParam.RowCount(); i++)
                {
                    bsprTraceParam.SetCellValue(i, 0, "0");
                    bsprTraceParam.SetCellValue(i, _iSpecExistColIndex, "0");
                }
            }
            else
            {
                bsprTraceParam.SetCellValue(row, 0, "0");
                bsprTraceParam.SetCellValue(row, _iSpecExistColIndex, "0");
            }
        }

        private void UncheckSpecSelect(int column, int row)
        {
            if (row < 0)
            {
                for (int i = 0; i < bsprTraceParam.RowCount(); i++)
                {
                    bsprTraceParam.SetCellValue(i, column, "0");
                }
            }
            else
            {
                bsprTraceParam.SetCellValue(row, column, "0");
            }
        }

        private void ClearTrendChartColorLine()
        {
            uchartTrendChart.ClearEventLine();
        }

        private void ClearSingleChartColorLine()
        {
            uchartSingle.ClearEventLine();
        }

        private void ClickChartMenuItem(object sender, EventArgs e, string menuItemKey)
        {          
            if (_dsSearchLot == null && _dsPopupCondition == null && _dsTempFileData == null)
            {
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NOTHING_HISTORY_DATA));
                return;
            }

            bool isSingleChart = true;
            if (btctlChart.SelectedTab.Name.ToString().ToUpper() == Definition.CONDITION_KEY_TRENDCHART_TAB)
            {
                isSingleChart = false;
            }

            if (menuItemKey.Equals(Definition.CHART_MENU_ALARM_LIST))
            {
                ClickChartMenu_AlarmList();
            }
            else if (menuItemKey.Equals(Definition.CHART_MENU_LOT_INFO))
            {
                ClickChartMenu_LotInfo();
            }
            else if (menuItemKey.Equals(Definition.CHART_MENU_EXTERNAL_EVENT))
            {
                ClickChartMenu_ExternalEvent(isSingleChart);
            }
            else if (menuItemKey.Equals(Definition.CHART_MENU_NORMAL_DISTRIBUTION))
            {
                ClickChartMenu_NormalDistribution(isSingleChart);
            }
            else if (menuItemKey.Equals(Definition.CHART_MENU_BOXPLOT))
            {
                ClickChartMenu_BoxPlot(isSingleChart);
            }
            else if (menuItemKey.Equals(Definition.CHART_MENU_METROLOGY_DATA))
            {
                ClickChartMenu_MetrologyData(isSingleChart);
            }
            else if (menuItemKey.Equals(Definition.CHART_MENU_FAIL_RATE))
            {
                ClickChartMenu_FailRate(isSingleChart);
            }
            else
            {
                //link external system
                ToolStripMenuItem menuItem = (ToolStripMenuItem)sender;

                if (menuItem.OwnerItem != null && menuItem.OwnerItem.Name.Equals(Definition.CHART_MENU_EXTERNAL_LINK))
                {
                    LinkExternalSystem(menuItemKey, isSingleChart);
                }
            }
        }

        private void ClickChartMenu_FailRate(bool isSingleChart)
        {
            try
            {
                DataSet dsParamData;

                if (isSingleChart)
                {
                    if (uchartSingle.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                    {
                        dsParamData = uchartSingle.StepData;
                    }
                    else if (uchartSingle.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                    {
                        dsParamData = uchartSingle.SlotData;
                    }
                    else if (uchartSingle.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_LOT_TO_LOT))
                    {
                        dsParamData = uchartSingle.LotData;
                    }
                    else
                    {
                        dsParamData = _dsSingleParamData;
                    }
                }
                else
                {
                    if (uchartTrendChart.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                    {
                        dsParamData = uchartTrendChart.StepData;
                    }
                    else if (uchartTrendChart.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                    {
                        dsParamData = uchartTrendChart.SlotData;
                    }
                    else if (uchartTrendChart.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_LOT_TO_LOT))
                    {
                        dsParamData = uchartTrendChart.LotData;
                    }
                    else
                    {
                        dsParamData = _dsMultiParamData;
                    }
                }

                DataTable dtFailRate = new DataTable();
                dtFailRate.Columns.Add("PARAMETER");
                dtFailRate.Columns.Add("OOC");
                dtFailRate.Columns.Add("OOS");

                DataRow[] drTemp = null;

                foreach (DataTable dtParam in dsParamData.Tables)
                {
                    DataRow drNew = dtFailRate.NewRow();
                    drNew["PARAMETER"] = dtParam.TableName;

                    drTemp = dtParam.Select(string.Format("{0} IS NOT NULL", Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS));

                    if (drTemp != null && drTemp.Length > 0)
                    {
                        int iTotal = drTemp.Length;
                        int iOOC = 0;
                        int iOOS = 0;

                        //OOC
                        drTemp = dtParam.Select(string.Format("{0} = 'W'", Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS));

                        if (drTemp != null && drTemp.Length > 0)
                        {
                            iOOC = drTemp.Length;
                        }

                        //OOS
                        drTemp = dtParam.Select(string.Format("{0} = 'F'", Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS));

                        if (drTemp != null && drTemp.Length > 0)
                        {
                            iOOS = drTemp.Length;
                        }

                        double iOOC_Rate = iOOC * 100.0 / iTotal;
                        double iOOS_Rate = iOOS * 100.0 / iTotal;

                        drNew["OOC"] = string.Format("{0} %", iOOC_Rate);
                        drNew["OOS"] = string.Format("{0} %", iOOS_Rate);
                    }
                    else
                    {
                        drNew["OOC"] = "0 %";
                        drNew["OOS"] = "0 %";
                    }

                    dtFailRate.Rows.Add(drNew);
                }


                FarPoint.Win.Spread.SheetView sv = new FarPoint.Win.Spread.SheetView();

                BISTel.PeakPerformance.Client.BISTelControl.BSpread bspread = new PeakPerformance.Client.BISTelControl.BSpread();

                BSpreadUtility bsprUtil = new BSpreadUtility();
                bsprUtil.ExcludeGeneralContextMenu = new string[] { "COLUMN_HIDE", "COLUMN_UNHIDE" };
                bspread.ContextMenuChanged += new EventHandler(bsprUtil.ContextMenuChanged_NoUseGeneralContext);

                bspread.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] { sv });
                bspread.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;
                bspread.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.AsNeeded;

                bspread.UseOriginalEvent = true;
                bspread.AutoGenerateColumns = true;

                bspread.DataSet = dtFailRate;

                bspread.ActiveSheet.Columns[0].Width = bspread.ActiveSheet.Columns[0].GetPreferredWidth();

                bspread.Dock = DockStyle.Fill;

                BasePopupFrm popup = new BasePopupFrm();
                popup.Title = "OOC/OOS Rate";
                popup.PnlContentsArea.Controls.Add(bspread);
                popup.URL = URL;
                popup.Width = 600;
                popup.Height = 200;
                popup.ContentsAreaMinWidth = 600;
                popup.ContentsAreaMinHeight = 180;
                popup.Resizable = true;
                popup.ShowDialog();
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private void ClickChartMenu_BoxPlot(bool isSingleChart)
        {
            DataSet dsParamData;

            dsParamData = isSingleChart
                ? _dsSingleParamData
                : _dsMultiParamData;

            BoxPlotChartPopup boxPlotPopup = new BoxPlotChartPopup(sessionData, URL);
            boxPlotPopup.DrawChart(dsParamData, Definition.BLOB_FIELD_NAME_PARAM_VALUE);
            boxPlotPopup.ShowDialog();
        }

        private void ClickChartMenu_NormalDistribution(bool isSingleChart)
        {
            DataSet dsParamData = null;

            if (isSingleChart)
            {
                if (uchartSingle.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                {
                    dsParamData = uchartSingle.StepData;
                }
                else if (uchartSingle.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                {
                    dsParamData = uchartSingle.SlotData;
                }
                else if (uchartSingle.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_LOT_TO_LOT))
                {
                    dsParamData = uchartSingle.LotData;
                }
                else
                {
                    dsParamData = _dsSingleParamData;
                }
            }
            else
            {
                if (uchartTrendChart.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                {
                    dsParamData = uchartTrendChart.StepData;
                }
                else if (uchartTrendChart.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                {
                    dsParamData = uchartTrendChart.SlotData;
                }
                else if (uchartTrendChart.ChartStatus.Equals(Definition.BUTTON_KEY_CHART_LOT_TO_LOT))
                {
                    dsParamData = uchartTrendChart.LotData;
                }
                else
                {
                    dsParamData = _dsMultiParamData;
                }
            }

            TraceVariationParentPopupTemp TraceVariationParent = new TraceVariationParentPopupTemp();
            TraceVariationParent.Show();

            for (int i = 0; i < dsParamData.Tables.Count; i++)
            {
                //#Spec이 존재하고 단일 Spec일 경우 Spec이 있는 Data만으로 처리하도록 수정
                bool useOnlyOneSpecData = false;
                dsParamData.Tables[i].DefaultView.RowFilter = string.Format("{0} IS NOT NULL AND {1} IS NOT NULL", Definition.BLOB_FIELD_NAME_PARAM_LSL, Definition.BLOB_FIELD_NAME_PARAM_USL);
                DataTable dtSpecData = dsParamData.Tables[i].DefaultView.ToTable(true, Definition.BLOB_FIELD_NAME_PARAM_LSL, Definition.BLOB_FIELD_NAME_PARAM_USL);
                dsParamData.Tables[i].DefaultView.RowFilter = string.Empty;

                if (dtSpecData.Rows.Count == 1)
                {
                    useOnlyOneSpecData = true;
                }

                DataTable dtNormalData;

                if (useOnlyOneSpecData)
                {
                    dtNormalData = dsParamData.Tables[i].Clone();

                    DataRow[] drNormalDatas = dsParamData.Tables[i].Select(string.Format("{0} IS NOT NULL AND {1} IS NOT NULL", Definition.BLOB_FIELD_NAME_PARAM_LSL, Definition.BLOB_FIELD_NAME_PARAM_USL));

                    foreach (DataRow drNormalData in drNormalDatas)
                    {
                        dtNormalData.ImportRow(drNormalData);
                    }
                }
                else
                {
                    dtNormalData = dsParamData.Tables[i];
                }
                //--

                double[] NormalData = CommonUtility.ConvertDataColumnIntoDoubleArrayExceptNaN(dtNormalData, Definition.BLOB_FIELD_NAME_PARAM_VALUE);
                if (NormalData.Length > 0)
                {
                    string title = dtNormalData.TableName;
                    TraceVariationChildPopupTemp NormalDistChart = new TraceVariationChildPopupTemp();

                    if (useOnlyOneSpecData)
                    {
                        double lowerSpecLimit = (double)dtNormalData.Rows[0][Definition.BLOB_FIELD_NAME_PARAM_LSL];
                        double upperSpecLimit = (double)dtNormalData.Rows[0][Definition.BLOB_FIELD_NAME_PARAM_USL];

                        NormalDistChart.DrawChart(NormalData, title, lowerSpecLimit, upperSpecLimit);
                    }
                    else
                    {
                        NormalDistChart.DrawChart(NormalData, title);
                    }

                    TraceVariationParent.AddChildForm(NormalDistChart);
                }
            }
        }

        private void ClickChartMenu_ExternalEvent(bool isSingleChart)
        {
            BTChartUC btchart = null;

            if (isSingleChart)
            {
                btchart = uchartSingle;
            }
            else
            {
                btchart = uchartTrendChart;
            }

            string[] eqpIDs = null;
            string[] moduleIDs = null;

            // [FDC-2310] Modified by Dylan (2012.02.23)
            //=======================================================
            if (!IsAlarmTracePopup)
            {
                eqpIDs = CommonUtility.ConvertDataColumnIntoArray(_dsNoAlarmTraceSearchLot.Tables[0], Definition.CONTEXT_TYPE_EQP_ID, true);
                moduleIDs = CommonUtility.ConvertDataColumnIntoArray(_dsNoAlarmTraceSearchLot.Tables[0], Definition.CONTEXT_TYPE_MODULE_ID, true);
            }
            else if (!_bTempData)
            {
                eqpIDs = CommonUtility.ConvertDataColumnIntoArray(_dsSearchLot.Tables[0], Definition.CONTEXT_TYPE_EQP_ID, true);
                moduleIDs = CommonUtility.ConvertDataColumnIntoArray(_dsSearchLot.Tables[0], Definition.CONTEXT_TYPE_MODULE_ID, true);
            }
            else
            {
                eqpIDs = CommonUtility.ConvertDataColumnIntoArray(_dsTempFileData.Tables[0], Definition.CONTEXT_TYPE_EQP_ID, true);
                moduleIDs = CommonUtility.ConvertDataColumnIntoArray(_dsTempFileData.Tables[0], Definition.CONTEXT_TYPE_MODULE_ID, true);
            }
            //=======================================================

            BISTel.eFDC.Page.Common.Popup.ExternalEventPopup externalEventPopup = new BISTel.eFDC.Page.Common.Popup.ExternalEventPopup(sessionData);
            externalEventPopup.URL = URL;
            externalEventPopup.SetDateTime(btchart.START_DATETIME, btchart.END_DATETIME);
            externalEventPopup.EQPModuleIDList = new ArrayList(moduleIDs);
            externalEventPopup.EQPIDList = new ArrayList(eqpIDs);
            externalEventPopup.InitializePage();

            if (externalEventPopup.ShowDialog() == DialogResult.OK)
            {
                btchart.ClearEventLine();

                DataSet ds_Event = externalEventPopup._dsSpread_Pu;

                if (ds_Event != null && DSUtil.CheckRowCount(ds_Event))
                {
                    foreach (DataTable dt in ds_Event.Tables)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            LinkedList llData = new LinkedList();
                            llData.Add(Definition.CONDITION_KEY_CATEGORY_TAG, dt.TableName);

                            foreach (DataColumn dcol in dt.Columns)
                            {
                                if (dcol.ColumnName.Equals("SELECT") || dcol.ColumnName.Equals("RAWID"))
                                {
                                    continue;
                                }

                                llData.Add(dcol.ColumnName, dt.Rows[i][dcol.ColumnName].ToString());
                            }

                            btchart.DrawEventline(llData, (DateTime)dt.Rows[i][Definition.CONDITION_KEY_EVENT_DTTS], Color.Orange, dt.Rows[i][Definition.CONDITION_KEY_EVENT_DTTS].ToString());
                        }
                    }
                }
            }
            else if (externalEventPopup.DialogResult == DialogResult.Abort)
            {
                btchart.ClearEventLine();
            }
        }

        private void ClickChartMenu_AlarmList()
        {
            try
            {
                if (_AlarmListPopup == null)
                {
                    EESProgressBar.ShowProgress(this, "LOADING DATA", false);

                    _AlarmListPopup = new Popup.AlarmFaultWarningListPopup();
                    _AlarmListPopup.URL = URL;
                    _AlarmListPopup.SessionData = sessionData;
                    _AlarmListPopup.alarmFaultListUC.SearchAllParamVisible = true;
                    _AlarmListPopup.InitializePopup();
                }

                _AlarmListPopup.alarmFaultListUC.ClearAlarmFaultList();

                EESProgressBar.ShowProgress(this, "LOADING DATA", true);

                BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "SetAlarmFaultListData", _AlarmListPopup);
                
                EESProgressBar.ShowProgress(this, "LOADING DATA", false);
                
                _AlarmListPopup.alarmFaultListUC.SelectAllValue();

                _AlarmListPopup.UchartSingle = uchartSingle;
                _AlarmListPopup.UchartTrendChart = uchartTrendChart;
                _AlarmListPopup.alEQPParamAlias = alEqpParamAlias;
                _AlarmListPopup.btctlChart_SelectedIndex = btctlChart.SelectedIndex;
                _AlarmListPopup.htAlarmColorLine = _htAlarmColorLine;
                _AlarmListPopup.htFaultColorLine = _htFaultColorLine;
                _AlarmListPopup.htWarningColorLine = _htWarningColorLine;
                _AlarmListPopup.dMinAxes = _dMinAxes;
                _AlarmListPopup.dMaxAxes = _dMaxAxes;
                _AlarmListPopup.dAxesSize = _dAxesSize;

                _AlarmListPopup.SetCheck(_htAlarmColorLine);
                _AlarmListPopup.SetCheck(_htFaultColorLine);
                _AlarmListPopup.SetCheck(_htWarningColorLine);

                EESProgressBar.CloseProgress(this);
                _AlarmListPopup.ShowDialog();
            }
            catch (Exception ex)
            {
                //Cancel or Timeout 발생에 대한 처리
                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
            }
            finally
            {
                if (_AlarmListPopup != null)
                {
                    _AlarmListPopup.ClearList();
                }

                EESProgressBar.CloseProgress(this);
                CommonUtility.FormActivate(this);
            }
        }

        private void ClickChartMenu_LotInfo()
        {
            try
            {
                LinkedList lstContextConditon = null;

                // [FDC-2318] by Dylan
                string[] sourceContextColumnName = new string[] { Definition.CONTEXT_TYPE_EQP_ID, Definition.CONTEXT_TYPE_LOT_ID, Definition.CONTEXT_TYPE_CONTEXT_KEY };
                string[] targetContextColumnName = new string[] { Definition.CONTEXT_TYPE_EQP_ID, Definition.CONTEXT_TYPE_LOT_ID, Definition.CONTEXT_TYPE_CONTEXT_KEY };

                if (!IsAlarmTracePopup)
                {
                    lstContextConditon = MakeContextKeyCondtionList(_dsNoAlarmTraceSearchLot, sourceContextColumnName, targetContextColumnName);
                }
                else if (!_bTempData)
                {
                    lstContextConditon = MakeContextKeyCondtionList(_dsSearchLot, sourceContextColumnName, targetContextColumnName);
                }
                else
                {
                    lstContextConditon = MakeContextKeyCondtionList(_dsTempFileData, sourceContextColumnName, targetContextColumnName);
                }

                if (lstContextConditon == null || lstContextConditon.Count.Equals(0))
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NOTHING_HISTORY_DATA));
                    return;
                }

                EESProgressBar.ShowProgress(this, "LOADING DATA", true);

                LinkedList llcondtion = new LinkedList();
                llcondtion.Add(Definition.CONDITION_KEY_DATA, lstContextConditon);

                using (LotAndSubstrateInfoPopup lotSubInfoPopup = new LotAndSubstrateInfoPopup())
                {
                    lotSubInfoPopup.URL = URL;
                    lotSubInfoPopup.Condition = llcondtion;
                    lotSubInfoPopup.InitializePopup();

                    EESProgressBar.CloseProgress(this);
                    lotSubInfoPopup.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
                CommonUtility.FormActivate(this);
            }
        }

        private void ClickChartMenu_MetrologyData(bool isSingleChart)
        {
            DataSet dsParamData = null;
            BTChartUC btChartUC = null;

            if (isSingleChart)
            {
                dsParamData = _dsSingleParamData;
                btChartUC = uchartSingle;
            }
            else
            {
                dsParamData = _dsMultiParamData;
                btChartUC = uchartTrendChart;
            }

            LinkedList lstContextConditon = null;

            // [FDC-2310] Modified by Dylan (2012.02.23)
            string[] sourceContextColumnName = new string[] { Definition.CONTEXT_TYPE_EQP_ID, Definition.CONTEXT_TYPE_LOT_ID, Definition.CONTEXT_TYPE_CONTEXT_KEY };
            string[] targetContextColumnName = new string[] { Definition.CONTEXT_TYPE_EQP_ID, Definition.CONTEXT_TYPE_LOT_ID, Definition.CONTEXT_TYPE_CONTEXT_KEY };

            if (!IsAlarmTracePopup)
            {
                lstContextConditon = MakeContextKeyCondtionList(_dsNoAlarmTraceSearchLot, sourceContextColumnName, targetContextColumnName);
            }
            else if (!_bTempData)
            {
                lstContextConditon = MakeContextKeyCondtionList(_dsSearchLot, sourceContextColumnName, targetContextColumnName);
            }
            else
            {
                lstContextConditon = MakeContextKeyCondtionList(_dsTempFileData, sourceContextColumnName, targetContextColumnName);
            }

            if (lstContextConditon == null || lstContextConditon.Count.Equals(0))
            {
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NOTHING_HISTORY_DATA));
                return;
            }

            string sConditionEqpModel = string.Empty;

            if (_condition != null && _condition.Contains(Definition.CONDITION_SEARCH_KEY_EQPMODEL))
            {
                DataTable dtEqpModel = (DataTable)_condition[Definition.CONDITION_SEARCH_KEY_EQPMODEL];
                if (dtEqpModel != null)
                {
                    sConditionEqpModel = dtEqpModel.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
                }
            }

            MetrologyDataViewPopup metrologyDataPopup = new MetrologyDataViewPopup();
            metrologyDataPopup.URL = URL;
            metrologyDataPopup.SessionData = sessionData;
            metrologyDataPopup.InitializePopup(sConditionEqpModel);

            LinkedList llcondtion = new LinkedList();
            llcondtion.Add(Definition.CONDITION_KEY_DATA, lstContextConditon);
            llcondtion.Add(Definition.CONDITION_KEY_START_DTTS, btChartUC.START_DATETIME);
            llcondtion.Add(Definition.CONDITION_KEY_END_DTTS, btChartUC.END_DATETIME);

            DataSet dsSelectedPoint = null;

            if (isSingleChart)
            {
                dsSelectedPoint = uchartSingle.GetSelectedPointData(false);
            }
            else
            {
                dsSelectedPoint = uchartTrendChart.GetSelectedPointData(false);
            }

            if (dsSelectedPoint != null && dsSelectedPoint.Tables.Count > 0)
            {
                string[] arSelectedPoint = CommonUtility.ConvertDataColumnIntoArray(dsSelectedPoint.Tables[0], Definition.BLOB_FIELD_NAME_SUBSTRATEID, true);

                llcondtion.Add(Definition.CONDITION_KEY_SUBSTRATE_ID_LIST, arSelectedPoint);
            }

            if (_dsMetrology == null)
            {
                metrologyDataPopup.DataBinding(llcondtion);
            }
            else
            {
                metrologyDataPopup.Condition = llcondtion;
                metrologyDataPopup.DataBinding(_dsMetrology);
            }

            DialogResult result = metrologyDataPopup.ShowDialog();

            if (!result.Equals(DialogResult.OK))
            {
                return;
            }

            _dsMetrology = metrologyDataPopup.GetMetrologyData();

            DataSet dsSelectedMetrology = metrologyDataPopup.GetSelectedMetrologyData();

            if (!DSUtil.CheckRowCount(dsSelectedMetrology))
            {
                return;
            }

            try
            {
                EESProgressBar.ShowProgress(this, "LOADING DATA", true);

                List<SeriesInfo> silMET = (List<SeriesInfo>)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "MakeMetrologyChartData", dsParamData, btChartUC, dsSelectedMetrology);

                if (silMET.Count > 0)
                {
                    EESProgressBar.ShowProgress(this, "DRAWING CHART", false);

                    //기존 MET Series Remove 
                    List<Series> lMETSeries = btChartUC.Get_Chart().GetAllSeries();
                    int count = lMETSeries.Count;

                    for (int i = count - 1; i >= 0; i--)
                    {
                        if (lMETSeries[i].Title.Contains("[PreMetrology]") || lMETSeries[i].Title.Contains("[PostMetrology]"))
                        {
                            btChartUC.Get_Chart().RemoveSeries(lMETSeries[i]);
                        }
                    }

                    btChartUC.DrawChart(silMET);

                    if (btChartUC.Get_Chart().IsShowByGroup)
                    {
                        btChartUC.Get_Chart().IsShowByGroup = true;
                    }

                    lMETSeries = btChartUC.Get_Chart().GetAllSeries();
                    bool isFindMETSeries = false;

                    foreach (Series series in lMETSeries)
                    {
                        if (series.Title.Contains("[PreMetrology]"))
                        {
                            ((CustomPoint)series).Pointer.Style = PointerStyles.RightTriangle;
                            ((CustomPoint)series).VertAxis = VerticalAxis.Right;
                            isFindMETSeries = true;
                        }
                        else if (series.Title.Contains("[PostMetrology]"))
                        {
                            ((CustomPoint)series).Pointer.Style = PointerStyles.LeftTriangle;
                            ((CustomPoint)series).VertAxis = VerticalAxis.Right;
                            isFindMETSeries = true;
                        }
                    }

                    if (isFindMETSeries)
                    {
                        btChartUC.Get_Chart().Chart.Axes.Right.Visible = true;
                        //btChart_TraceData.ResetAllAxis();
                        bool isAuto = btChartUC.Get_Chart().Chart.Axes.Right.Automatic;
                        btChartUC.Get_Chart().Chart.Axes.Right.Automatic = true;
                        btChartUC.Get_Chart().Chart.Axes.Right.AdjustMaxMin();
                        btChartUC.Get_Chart().Chart.Axes.Right.Automatic = isAuto;

                        isAuto = btChartUC.Get_Chart().Chart.Axes.Left.Automatic;
                        btChartUC.Get_Chart().Chart.Axes.Left.Automatic = true;
                        btChartUC.Get_Chart().Chart.Axes.Left.AdjustMaxMin();
                        btChartUC.Get_Chart().Chart.Axes.Left.Automatic = isAuto;
                    }
                    else
                    {
                        btChartUC.Get_Chart().Chart.Axes.Right.Visible = false;
                        //btChart_TraceData.ResetAllAxis();
                        bool isAuto = btChartUC.Get_Chart().Chart.Axes.Left.Automatic;
                        btChartUC.Get_Chart().Chart.Axes.Left.Automatic = true;
                        btChartUC.Get_Chart().Chart.Axes.Left.AdjustMaxMin();
                        btChartUC.Get_Chart().Chart.Axes.Left.Automatic = isAuto;
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
                }
                else if (ex.Message.Contains("Input string was not in a correct format"))
                {
                    EESProgressBar.CloseProgress(this);

                    string msg = "In case you tried to draw a METRIX type parameter\r\n";
                    msg += " - You should select the index parameter of the parameter in the parameter TREE\r\n";
                    msg += " - And you should NOT select the index parameter in the searched SPREAD";

                    MSGHandler.DisplayMessage(MSGType.Information, msg);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
            }
        }

        private void ShowMetrologyOfMatrixType(DataSet ds, Series s, int index, string MenuName)
        {
            DataRow drPoint = ds.Tables[0].Rows[index];
            DataRow[] drPointMetrologyDatas = null;

            if (MenuName.Equals("Show Detail Metrology"))
            {
                drPointMetrologyDatas = _dsMetrology.Tables["METROLOGY"].Select(
                string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND {6} = '{7}' AND {8} = '{9}' AND {10} = '{11}' AND {12} = '{13}' AND {14} = '{15}'",
                "EQP_ID", drPoint["EQP_ID"],
                "REFERENCE_TYPE_CD", drPoint["REFERENCE_TYPE_CD"],
                "LOTID", drPoint["LOTID"],
                "SUBSTRATEID", drPoint["SUBSTRATEID"],
                "CONTEXT_KEY", drPoint["CONTEXT_KEY"],
                "OPERATION_ID", drPoint["OPERATION_ID"],
                "PARAM_NAME", drPoint["PARAM_NAME"],
                "MET_DATA_PARAM_RAWID", drPoint["MET_DATA_PARAM_RAWID"]));
            }
            else if (MenuName.Equals("Show Detail Metrology (Lot)"))
            {
                drPointMetrologyDatas = _dsMetrology.Tables["METROLOGY"].Select(
                string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND {6} = '{7}' AND {8} = '{9}' AND {10} = '{11}'",
                "EQP_ID", drPoint["EQP_ID"],
                "REFERENCE_TYPE_CD", drPoint["REFERENCE_TYPE_CD"],
                "LOTID", drPoint["LOTID"],
                "CONTEXT_KEY", drPoint["CONTEXT_KEY"],
                "OPERATION_ID", drPoint["OPERATION_ID"],
                "PARAM_NAME", drPoint["PARAM_NAME"]));
            }
            else if (MenuName.Equals("Show Detail Metrology (Substrate)"))
            {
                drPointMetrologyDatas = _dsMetrology.Tables["METROLOGY"].Select(
                string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND {6} = '{7}' AND {8} = '{9}' AND {10} = '{11}' AND {12} = '{13}'",
                "EQP_ID", drPoint["EQP_ID"],
                "REFERENCE_TYPE_CD", drPoint["REFERENCE_TYPE_CD"],
                "LOTID", drPoint["LOTID"],
                "SUBSTRATEID", drPoint["SUBSTRATEID"],
                "CONTEXT_KEY", drPoint["CONTEXT_KEY"],
                "OPERATION_ID", drPoint["OPERATION_ID"],
                "PARAM_NAME", drPoint["PARAM_NAME"]));
            }

            DataSet dsPointMetrology = _dsMetrology.Clone();
            int relationCount = _dsMetrology.Tables["METROLOGY"].ChildRelations.Count;

            if(drPointMetrologyDatas != null)
            {
                foreach (DataRow drPointMetrolgoryData in drPointMetrologyDatas)
                {
                    dsPointMetrology.Tables["METROLOGY"].ImportRow(drPointMetrolgoryData);

                    for (int r = 0; r < relationCount; r++)
                    {
                        DataRow[] drChildRows = drPointMetrolgoryData.GetChildRows(_dsMetrology.Relations[r].RelationName);
                        foreach (DataRow drChildRow in drChildRows)
                        {
                            dsPointMetrology.Relations[r].ChildTable.ImportRow(drChildRow);
                        }
                    }
                }
            }

            MetrologyDataChartPopup metrologyChartPopup = new MetrologyDataChartPopup();
            //metrologyChartPopup.Text = "Metrolgy";
            metrologyChartPopup.URL = URL;
            metrologyChartPopup.SessionData = sessionData;
            metrologyChartPopup.InitializePopup();
            metrologyChartPopup.DataBinding(dsPointMetrology);
            metrologyChartPopup.Show(this);
        }

        private void uchart_GetSeriesInfo(DataSet ds, Series s, int index, string MenuName)
        {
            if (MenuName.Contains("Show Detail Metrology"))
            {
                ShowMetrologyOfMatrixType(ds, s, index, MenuName);
            }
        }

        private void uchartTrendChart_GetXAxisAlignedSeries(Dictionary<string, List<string>> seriesPairList)
        {
            _seriesPairListMulti.Clear();

            BSpreadUtility bsprUtil = new BSpreadUtility();
            ArrayList selectedIndex = bsprUtil.GetCheckedRowIndex(bsprTraceParam, _iSelectColIndex);

            foreach (int rowIndex in selectedIndex)
            {
                string selectedParameter = bsprTraceParam.ActiveSheet.Cells[rowIndex, _iParamKeyColIndex].Value.ToString();

                _seriesPairListMulti.Add(selectedParameter, new List<string>());
                List<string> seriesList = _seriesPairListMulti[selectedParameter];

                foreach (string paramSlotKey in seriesPairList.Keys)
                {
                    if (paramSlotKey.StartsWith(selectedParameter))
                    {
                        foreach (string seriesName in seriesPairList[paramSlotKey])
                        {
                            seriesList.Add(seriesName);
                        }
                    }
                }

                bsprTraceParam.ActiveSheet.Cells[rowIndex, _iSpecExistColIndex].Value = false;
            }
        }

        private void uchart_GetXAxisAlignedSeries(Dictionary<string, List<string>> seriesPairList)
        {
            _seriesPairListSingle.Clear();
            
            // Single Parameter Chart 는 하나의 Parameter 만 선택 가능, Slot 으로 나누어 지지 않는다.
            string selectedParameter = bcboParam.SelectedValue.ToString();

            _seriesPairListSingle.Add(selectedParameter, new List<string>());
            List<string> seriesList = _seriesPairListSingle[selectedParameter];
            
            foreach(string paramSlotKey in seriesPairList.Keys)
            {
                if(paramSlotKey.StartsWith(selectedParameter))
                {
                    foreach(string seriesName in seriesPairList[paramSlotKey])
                    {
                        seriesList.Add(seriesName);
                    }
                }
            }

            if (bcbViewSpec.Checked)
            {
                bcbViewSpec.Checked = false;
            }
        }

        private void LinkExternalSystem(string itemKey, bool isSingleChart)
        {
            DataSet dsSelectedPoint;

            dsSelectedPoint = isSingleChart
                ? uchartSingle.GetSelectedPointData(false)
                : uchartTrendChart.GetSelectedPointData(false);

            if (dsSelectedPoint == null || !DSUtil.CheckRowCount(dsSelectedPoint))
            {
                MSGHandler.DisplayMessage(MSGType.Information, "First, please select points on the chart");
                return;
            }

            Dictionary<string, string> tokenColMap = new Dictionary<string, string>();
            tokenColMap.Add(Definition.TOKEN_KEY_LOT_ID, Definition.BLOB_FIELD_NAME_LOTID);
            tokenColMap.Add(Definition.TOKEN_KEY_SUBSTRATE_ID, Definition.BLOB_FIELD_NAME_SUBSTRATEID);
            tokenColMap.Add(Definition.TOKEN_KEY_CASSETTE_SLOT, Definition.BLOB_FIELD_NAME_SLOT);
            tokenColMap.Add(Definition.TOKEN_KEY_RECIPE_ID, Definition.BLOB_FIELD_NAME_RECIPE);
            tokenColMap.Add(Definition.TOKEN_KEY_STEP_ID, Definition.BLOB_FIELD_NAME_STEP);
            tokenColMap.Add(Definition.TOKEN_KEY_PRODUCT_ID, Definition.BLOB_FIELD_NAME_PRODUCT);
            tokenColMap.Add(Definition.TOKEN_KEY_PARAM_ALIAS, Definition.BLOB_FIELD_NAME_PARAM_ALIAS);
            tokenColMap.Add(Definition.TOKEN_KEY_EQP_ID, Definition.BLOB_FIELD_NAME_EQP_ID);
            tokenColMap.Add(Definition.TOKEN_KEY_MODULE_ID, Definition.BLOB_FIELD_NAME_MODULE_ID);

            ExternalInterface externalInterface = new ExternalInterface();
            externalInterface.LinkExternalSystem(itemKey, dsSelectedPoint.Tables[0], tokenColMap, this);
        }

        private string[] GetAllSeriesName(BTChartUC targetChart, string seriesName)
        {
            if (targetChart == uchartSingle)
            {
                return uchartSingle_GetAllSeriesName(seriesName);
            }
            else if (targetChart == uchartTrendChart)
            {
                return uchartMulti_GetAllSeriesName(seriesName);
            }
            else // TODO : 아래에 추가될 차트를 정의
            {
                return null;
            }
        }

        private string[] uchartSingle_GetAllSeriesName(string seriesName)
        {
            if (!uchartSingle.IsXAxisAligned)
            {
                if (!_isSeriesChanged)
                {
                    ArrayList arr = new ArrayList();
                    for (int i = 0; i < _dsSingleParamData.Tables.Count; i++)
                    {
                        if (_dsSingleParamData.Tables[i].TableName.Contains(seriesName))
                            arr.Add(_dsSingleParamData.Tables[i].TableName);
                    }
                    if (arr.Count > 0)
                        return (string[])arr.ToArray(typeof(string));
                    else
                        return new string[] { seriesName };
                }
                else
                {
                    return (string[])_seriesList.ToArray(typeof(System.String));
                }
            }
            else
            {
                List<string> matchingSeriesList = new List<string>();

                if (_seriesPairListSingle != null && _seriesPairListSingle.Count > 0)
                {
                    if (_seriesPairListSingle.ContainsKey(seriesName))
                    {
                        matchingSeriesList = _seriesPairListSingle[seriesName];
                    }
                }

                return matchingSeriesList.ToArray();
            }
        }

        private string[] uchartMulti_GetAllSeriesName(string seriesName)
        {
            if (!uchartTrendChart.IsXAxisAligned)
            {
                if (!_isMultiSeriesChanged)
                {
                    return new string[] { seriesName };
                }
                else
                {
                    List<string> selectedSeriesList = new List<string>();
                    for (int i = 0; i < _multiSeriesList.Count; i++)
                    {
                        if (_multiSeriesList[i].ToString().StartsWith(seriesName))
                        {
                            selectedSeriesList.Add((string)_multiSeriesList[i]);
                        }
                    }
                    return selectedSeriesList.ToArray();
                }
            }
            else
            {
                List<string> matchingSeriesList = new List<string>();

                if (_seriesPairListMulti != null && _seriesPairListMulti.Count > 0)
                {
                    if (_seriesPairListMulti.ContainsKey(seriesName))
                    {
                        matchingSeriesList = _seriesPairListMulti[seriesName];
                    }
                }

                return matchingSeriesList.ToArray();
            }
        }

        #endregion

        #region : Not Used (Deleted)

        /**************************************************************************************
        // 2009.10.09.Sean. [enable multi selection in substrate mode]
         private void GetDataFromTempData()
         Parameter정보 및 Step, Slot 정보를 가져온다.
        private bool GetDataFromTempData()
        {
            try
            {
                string sLotListID = string.Empty;
                for (int i = 0; i < _dsSearchLot.Tables[0].Rows.Count; i++)
                {
                    string lotid = _dsSearchLot.Tables[0].Rows[i][Definition.CONDITION_KEY_LOT_ID].ToString();
                    if (sLotListID == string.Empty)
                        sLotListID = lotid;
                    if (lotid != sLotListID)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ERROR_SELECT_ONE_DATA), MultiLanguageHandler.getInstance().GetVariable(Definition.LABEL_KEY_LOT)));
                        return false;
                    }
                }

                MsgShow("LOADING DATA");

                ResetChartPanel();

                _dsAllHistory = null;

                //Combo 초기화
                //ccboMultiSlot.Items.Clear();
                //ccboSubstrate.Items.Clear();
                //ccboSlot.Items.Clear();
                //cboStep.Items.Clear();

                LinkedList lotList = new LinkedList();
                LinkedList llstData = new LinkedList();

                //Lot ID와 Start Time, End Time을 넘긴다.

                DataTable dtEqp = (DataTable)_condition[Definition.CONDITION_SEARCH_KEY_EQP];
                string sEqpRawid = DCUtil.GetValueData(dtEqp);

                string sEQPModuleID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ID].ToString();
                string sModuleName = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_NAME].ToString();
                string sLotID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_LOT_ID].ToString();
                string recipeID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_RECIPE_ID].ToString();


                llstData.Add(Definition.CONDITION_KEY_EQP_MODULE_ID, sEQPModuleID);
                llstData.Add(Definition.CONDITION_KEY_SPEC_EXIST, true);

                //if (bsprTraceParam.RowCount() > 0)
                //    bsprTraceParam.ActiveSheet.Rows.Remove(0, bsprTraceParam.RowCount());

                //llstData.Clear();
                llstData.Add(Definition.CONDITION_KEY_DATASET, _dsSearchLot);

                Page.Common.TraceTmpTrxDataParse traceTmpTrxDataParse = new BISTel.eFDC.Page.Common.TraceTmpTrxDataParse();
                DataSet dsInfo = traceTmpTrxDataParse.GetContextInfo(llstData);



                DataTable dtParam = dsInfo.Tables[Definition.BLOB_FIELD_NAME_PARAM_INFO];
                DataSet dsParam = new DataSet();

                dtParam.Columns.Add(Definition.CONDITION_KEY_PARAM_KEY, typeof(string));

                if (dtParam != null && dtParam.Rows.Count > 0)
                {
                    string sParam = "";
                    string sRawid = "";
                    string sParamName = "";
                    string sParamAlias = "";
                    string sParamType = "";

                    for (int i = 0; i < dtParam.Rows.Count; i++)
                    {
                        sParamAlias = dtParam.Rows[i][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                        sParamName = dtParam.Rows[i][Definition.BLOB_FIELD_NAME_PARAM_NAME].ToString();
                        sRawid = dtParam.Rows[i][Definition.BLOB_FIELD_NAME_PARAM_RAWID].ToString();
                        sParamType = dtParam.Rows[i][Definition.BLOB_FIELD_NAME_DATA_TYPE_CD].ToString();

                        //sParam = sModuleName + "^" + sLotID + "^" + recipeID + "^" + sParamName;
                        sParam = sModuleName + "^" + sLotID + "^" + recipeID + "^" + sParamAlias;

                        dtParam.Rows[i][Definition.CONDITION_KEY_PARAM_KEY] = sParam;
                    }

                    dsParam.Tables.Add(dtParam.Copy());
                }

                if (dsParam.Tables.Count > 0) bsprTraceParam.DataSet = dsParam;

                DataTable dtSlot = dsInfo.Tables[Definition.BLOB_FIELD_NAME_SUBSTRATE_INFO];
                DataTable dtStep = dsInfo.Tables[Definition.BLOB_FIELD_NAME_STEP_INFO];

                // Slot 만 추린다.
                ArrayList alSlotList = new ArrayList();
                ArrayList alSubstrateList = new ArrayList();
                LinkedList llstSlot = new LinkedList();
                ccboMultiSlot.Items.Add(Definition.VARIABLE_ALL);
                ccboSubstrate.Items.Add(Definition.VARIABLE_ALL);
                ccboSlot.Items.Add(Definition.VARIABLE_ALL);
                cboStep.Items.Add(Definition.VARIABLE_ALL);

                for (int i = 0; i < dtSlot.Rows.Count; i++)
                {
                    string slot = dtSlot.Rows[i][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                    string substrate = dtSlot.Rows[i][Definition.BLOB_FIELD_NAME_SUBSTRATEID].ToString();

                    if (slot != string.Empty)
                    {
                        ccboMultiSlot.Items.Add(slot);
                        ccboSlot.Items.Add(slot);
                    }
                    if (substrate != string.Empty)
                        ccboSubstrate.Items.Add(substrate);
                }

                for (int i = 0; i < dtStep.Rows.Count; i++)
                {
                    string step = dtStep.Rows[i][Definition.BLOB_FIELD_NAME_STEP].ToString();
                    if (step != string.Empty)
                        cboStep.Items.Add(step);
                }

                //****[P3-334] 
                //Lot이나 Substract를 선택한 후 Draw Chart를 하면 Parameter Combo List에 Interlock이 발생된 Parameter를 다른 색깔로 표현하여 쉽게 찾을 수 있도록 요청 
                string _sfaultcount = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_TRACE_FAULT_COUNT].ToString();
                int _ifaultcount = 0;
                alFaultParamAlias = new ArrayList();

                if (_sfaultcount != null)
                    _ifaultcount = int.Parse(_sfaultcount);

                if (_ifaultcount > 0)
                {
                    LinkedList llstLotData = new LinkedList();

                    llstLotData.Add(Definition.CONDITION_KEY_MODULE_ID, sEQPModuleID);
                    llstLotData.Add(Definition.CONDITION_KEY_LOT_ID, sLotID);
                    DateTime dtStartTime = (DateTime)_dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_START_DTTS];
                    DateTime dtEndTime = (DateTime)_dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_END_DTTS];
                    string sStartTime = dtStartTime.ToString("yyyy-MM-dd HH:mm:ss.ffffff");
                    string sEndTime = dtEndTime.ToString("yyyy-MM-dd HH:mm:ss.ffffff");
                    llstLotData.Add(Definition.CONDITION_KEY_START_DTTS, sStartTime);
                    llstLotData.Add(Definition.CONDITION_KEY_END_DTTS, sEndTime);

                    byte[] badata = llstLotData.GetSerialData();
                    DataSet dsFaultParam = _fdcWebService.GetFaultParamAlias(badata);

                    if (dsFaultParam != null && dsFaultParam.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dsFaultParam.Tables[0].Rows.Count; i++)
                        {
                            string sEqpParamAlias = dsFaultParam.Tables[0].Rows[i][Definition.CONDITION_KEY_EQP_PARAM_ALIAS].ToString();

                            if (!alFaultParamAlias.Contains(sEqpParamAlias))
                                alFaultParamAlias.Add(sEqpParamAlias);
                        }

                        DataSet dsNew = dsParam.Clone();//bsprTraceParam.ActiveSheet.Clone();

                        //Multi Parameter Spread에서 Interlock이 발생한 parameter를 맨 위에 표시한다.
                        for (int i = 0; i < alFaultParamAlias.Count; i++)
                        {
                            string param_alias = alFaultParamAlias[i].ToString();

                            DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias));

                            if (dr != null && dr.Length > 0)
                            {
                                dsNew.Merge(dr);
                            }
                        }

                        for (int i = 0; i < dsParam.Tables[0].Rows.Count; i++)
                        {
                            string param_alias = dsParam.Tables[0].Rows[i][Definition.CONDITION_KEY_PARAM_ALIAS].ToString();

                            if (!alFaultParamAlias.Contains(param_alias))
                            {
                                DataRow[] dr = dsParam.Tables[0].Select(string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_PARAM_ALIAS, param_alias));

                                if (dr != null && dr.Length > 0)
                                {
                                    dsNew.Merge(dr);
                                }
                            }
                        }

                        dsParam.Clear();
                        dsParam = dsNew.Copy();

                        bsprTraceParam.ClearData();
                        bsprTraceParam.DataSource = dsParam;

                        //Multi Parameter Spread에서 Interlock이 발생한 parameter를 빨간색으로 표시힌다.
                        for (int i = 0; i < dsParam.Tables[0].Rows.Count; i++)
                        {
                            if (alFaultParamAlias.Contains(dsParam.Tables[0].Rows[i][Definition.CONDITION_KEY_PARAM_ALIAS].ToString()))
                            {
                                bsprTraceParam.ActiveSheet.Cells[i, _iParamAliasColIndex].ForeColor = Color.Red;
                            }
                        }
                    }
                }

                dtParam = dsParam.Tables[0];

                // Param combo setting
                DataTable dtCopy1 = dtParam.Copy();
                bcboFirstParam.DisplayMember = Definition.CONDITION_KEY_PARAM_ALIAS;
                bcboFirstParam.ValueMember = Definition.CONDITION_KEY_PARAM_KEY;
                bcboFirstParam.DataSource = dtCopy1;

                DataTable dtCopy2 = dtParam.Copy();
                bcboSecondParam.DisplayMember = Definition.CONDITION_KEY_PARAM_ALIAS;
                bcboSecondParam.ValueMember = Definition.CONDITION_KEY_PARAM_KEY;
                bcboSecondParam.DataSource = dtCopy2;

                // single parameter
                DataTable dtSingleParam = dtParam.Copy();
                bcboParam.DisplayMember = Definition.CONDITION_KEY_PARAM_ALIAS;
                bcboParam.ValueMember = Definition.CONDITION_KEY_PARAM_KEY;
                bcboParam.DataSource = dtSingleParam;
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                MsgClose();
            }
            return true;
        }
         **************************************************************************************/

        /**************************************************************************************
        private DataSet GetParamChartData()
        {
            //Step ID List를 가져온다.
            string sParam1 = bcboFirstParam.SelectedValue.ToString();
            string sParam2 = bcboSecondParam.SelectedValue.ToString();

            if (sParam1 == sParam2) return null;

            ArrayList alstParam = new ArrayList();
            alstParam.Add(sParam1.Trim());
            alstParam.Add(sParam2.Trim());

            ArrayList alParamRawid = new ArrayList();
            if (GetParamHistoryData(sParam1) == null)
            {
                DataTable dtFirst = (DataTable)bcboFirstParam.DataSource;
                DataRow[] dataFirst = dtFirst.Select(string.Format("param_key = ({0})", "'" + sParam1 + "'"));

                if (dataFirst.Length > 0)
                {
                    string param_alias = ((DataRow)dataFirst[0])[Definition.CONDITION_KEY_PARAM_ALIAS].ToString();
                    alParamRawid.Add(param_alias);
                }
            }
            if (GetParamHistoryData(sParam2) == null)
            {
                DataTable dtSecond = (DataTable)bcboSecondParam.DataSource;
                DataRow[] dataSecond = dtSecond.Select(string.Format("param_key = ({0})", "'" + sParam2 + "'"));

                if (dataSecond.Length > 0)
                {
                    string param_alias = ((DataRow)dataSecond[0])[Definition.CONDITION_KEY_PARAM_ALIAS].ToString();
                    alParamRawid.Add(param_alias);
                }
            }

            GetHistoryData(alParamRawid);

            DataSet dsData = new DataSet();

            _dsTwoParamData = GetParamHistoryData(alstParam);

            if (!_dsTwoParamData.Tables.Contains(sParam1))
            {
                MSGHandler.DisplayMessage(MSGType.Error, String.Format(MultiLanguageHandler.getInstance().GetMessage(Definition.MSG_KEY_ERROR_NO_EXIST_PARAM), sParam1));
                return null;
            }
            if (!_dsTwoParamData.Tables.Contains(sParam2))
            {
                MSGHandler.DisplayMessage(MSGType.Error, String.Format(MultiLanguageHandler.getInstance().GetMessage(Definition.MSG_KEY_ERROR_NO_EXIST_PARAM), sParam1));
                return null;
            }

            DataTable dtParameter1 = _dsTwoParamData.Tables[sParam1].Copy();
            _sFirstParam = sParam1;
            dtParameter1.TableName = "TABLE00";
            dtParameter1.Columns.Add("index");
            for (int i = 0; i < dtParameter1.Rows.Count; i++)
            {
                dtParameter1.Rows[i]["index"] = i;
            }

            if (dtParameter1.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_VALUE_LIST))
            {
                dtParameter1.Columns[Definition.BLOB_FIELD_NAME_PARAM_VALUE_LIST].ColumnName = sParam1;
            }
            if (dtParameter1.Columns.Contains("value"))
            {
                dtParameter1.Columns.Add("X", typeof(double));

                for (int j = 0; j < dtParameter1.Rows.Count; j++)
                {
                    if (CommonUtility.IsDouble(dtParameter1.Rows[j]["value"].ToString()))
                        dtParameter1.Rows[j]["X"] = EESUtil.ConvertStringToNumber(dtParameter1.Rows[j]["value"].ToString());
                }
            }
            dtParameter1.PrimaryKey = new DataColumn[] { dtParameter1.Columns["index"] };

            DataTable dtParameter2 = _dsTwoParamData.Tables[sParam2].Copy();
            if (dtParameter2.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_NAME))
                dtParameter2.Columns[Definition.BLOB_FIELD_NAME_PARAM_NAME].ColumnName = "Y Parameter";

            if (dtParameter2.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_ALIAS))
                dtParameter2.Columns[Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ColumnName = "Y Param Alias";

            _sSecondParam = sParam2;
            dtParameter2.TableName = "TABLE00";
            dtParameter2.Columns.Add("index");
            for (int i = 0; i < dtParameter2.Rows.Count; i++)
            {
                dtParameter2.Rows[i]["index"] = i;
            }
            dtParameter2.PrimaryKey = new DataColumn[] { dtParameter2.Columns["index"] };

            // Param1과 Param2의 row수를 비교한다.
            if (dtParameter1.Rows.Count != dtParameter2.Rows.Count)
            {
                if (dtParameter1.Rows.Count < dtParameter2.Rows.Count)
                {
                    for (int i = dtParameter2.Rows.Count - 1; i >= dtParameter1.Rows.Count; i--)
                        dtParameter2.Rows.RemoveAt(i);
                }
            }

            int index1 = 0;
            while (index1 < dtParameter2.Columns.Count)
            {
                if (dtParameter2.Columns[index1].ColumnName == "index"
                    || dtParameter2.Columns[index1].ColumnName == "VALUE"
                    || dtParameter2.Columns[index1].ColumnName == Definition.BLOB_FIELD_NAME_PARAM_VALUE_LIST
                    || dtParameter2.Columns[index1].ColumnName == "Y Parameter"
                    || dtParameter2.Columns[index1].ColumnName == "Y Param Alias")
                    index1++;
                else
                    dtParameter2.Columns.Remove(dtParameter2.Columns[index1]);
            }

            if (dtParameter2.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_VALUE_LIST) == true)
            {
                dtParameter2.Columns[Definition.BLOB_FIELD_NAME_PARAM_VALUE_LIST].ColumnName = sParam2;
                if (!dtParameter2.Columns.Contains("Y"))
                    dtParameter2.Columns.Add("Y");

            }

            dsData.Tables.Add(dtParameter1);
            dsData.Merge(dtParameter2, false, MissingSchemaAction.AddWithKey);
            dsData.Tables[0].TableName = "Param to Param";

            for (int index2 = 0; index2 < dsData.Tables[0].Rows.Count; index2++)
            {
                string value1 = dsData.Tables[0].Rows[index2]["x"].ToString();//dsData.Tables[0].Rows[index2][sParam1].ToString().Split('@')[0];
                string value2 = dsData.Tables[0].Rows[index2]["VALUE"].ToString();//dsData.Tables[0].Rows[index2][sParam2].ToString().Split('@')[0];

                dsData.Tables[0].Rows[index2][sParam1] = value1;
                dsData.Tables[0].Rows[index2][sParam2] = value2;
                dsData.Tables[0].Rows[index2]["Y"] = value2;
            }

            dsData.Tables[0].Columns[Definition.BLOB_FIELD_NAME_PARAM_NAME].ColumnName = "X Parameter";
            dsData.Tables[0].Columns[Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ColumnName = "X Param Alias";

            return dsData;
        }
        **************************************************************************************/

        /**************************************************************************************
        private void GetHistoryData(ArrayList paramAlias, ArrayList EqpModuleID)
        {
            try
            {
                if (paramAlias == null || paramAlias.Count <= 0) return;

                LinkedList llstData = new LinkedList();
                llstData.Add(Definition.CONDITION_KEY_DATASET, _dsSearchLot);
                llstData.Add(Definition.CONDITION_KEY_PARAM_ALIAS_LIST, paramAlias);
                llstData.Add(Definition.CONDITION_KEY_EQP_MODULE_ID_LIST, EqpModuleID);

                DataSet dsParamData = null;
                //#MEMORY
                TraceTrxDataInfo traceTrxDataInfo = null;

                if (_bTempData)
                {
                    Page.Common.TraceTmpTrxDataParse traceTrxDataParse = new BISTel.eFDC.Page.Common.TraceTmpTrxDataParse();
                    dsParamData = traceTrxDataParse.GetTraceDataSet(llstData);
                }
                else
                {
                    //#MEMORY
                    //Page.Common.TraceTrxDataParse traceTrxDataParse = new BISTel.eFDC.Page.Common.TraceTrxDataParse();
                    //dsParamData = traceTrxDataParse.GetTraceDataSet(llstData);
                    Page.Common.TraceTrxDataParse traceTrxDataParse = new BISTel.eFDC.Page.Common.TraceTrxDataParse();
                    if (_useTraceDataForMemroy)
                    {
                        dsParamData = traceTrxDataParse.GetTraceDataSetForMemory(llstData);
                        traceTrxDataInfo = traceTrxDataParse.GetTraceDataSetInfo();

                        _traceTrxDataInfo.Merge(traceTrxDataInfo);
                    }
                    else
                        dsParamData = traceTrxDataParse.GetTraceDataSet(llstData);
                }

                if (dsParamData != null && dsParamData.Tables.Count > 0)
                {
                    if (_dsAllHistory == null || _dsAllHistory.Tables.Count <= 0)
                        _dsAllHistory = dsParamData;
                    else
                    {
                        for (int i = 0; i < dsParamData.Tables.Count; i++)
                        {
                            if (!_dsAllHistory.Tables.Contains(dsParamData.Tables[i].TableName))
                                _dsAllHistory.Tables.Add(dsParamData.Tables[i].Copy());
                            else
                                continue;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }
         **************************************************************************************/

        /**************************************************************************************
        private void cboSecondParam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (btctlChart.SelectedIndex != 2)
            {
                return;
            }
            if (bcboFirstParam.SelectedValue == null || bcboSecondParam.SelectedValue == null)
            {
                return;
            }

            GetParamChartData();
        }
         **************************************************************************************/

        #endregion
    }
}
