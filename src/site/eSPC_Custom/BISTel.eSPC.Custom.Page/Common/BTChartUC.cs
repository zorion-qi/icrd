using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using System.Collections;
using System.Xml;
using System.Net;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.eFDC.Common;

using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Design;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos.Additional;
using Steema.TeeChart;
using Steema.TeeChart.Styles;
using Steema.TeeChart.Tools;
using ColorList = BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.ColorList;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles;
using BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar;
using BISTel.eFDC.Page.Common;

namespace BISTel.eSPC.Custom.Page.Common
{
    public partial class BTChartUC : BasePageUCtrl
    {
        #region : Field

        private bool _bRegular;
        private bool _isSeriesAllCheck = true;
        //bool _bXAxis = true;

        private bool _isPointMarking;
        private bool _isPointSelected;

        private int _startPositionX;
        private int _startPositionY;
        private int _endPositionX;
        private int _endPositionY;

        private bool _isPressedCTRL;

        private bool _isAddCommentLineSelect;
        private bool _isOriginalData = true;

        //2016.01.15 dkshin chartTypeNmae add.
        private bool _isSetTmpData = true;

        public bool isSetTmpData
        {
            get { return _isSetTmpData; }
            set { _isSetTmpData = value; }
        }

        private string _parentPagekey = "";
        private string _parentItemkey = "";
        private string _parentAdditionalItemkey = "";
        private string _parentToolTipItemkey = "";
        private bool _isUseAdditionalTool = true;
        private bool _isUseAdditionalStepAddLine;
        private string _eqpid = "";

        private bool _isBackgroundClick;
        private string _currentSpecOrder = "";

        private bool _isRealTimeChart;
        private string _seriesNameTmp = "";
        private string _sXFieldNameTmp = "";
        private string _sYFieldNameTmp = "";
        private string _sChartStatus = "";

        /// <summary>
        /// Button Visible bool변수
        /// </summary>
        private bool _isStatusZoom;

        private bool _isStatusChangeXAxis;
        private bool _isStatusToolTipCommand;
        private bool _isStatusSnapShot;
        private bool _isStatusLegendVisible;
        private bool _isStatusSeriesAllCheck;
        private bool _isStatusSeriesShiftHori;
        private bool _isStatusSeriesShiftVert;
        private bool _isStatusSameStartPoint;
        private bool _isStatusExcelExport;
        private bool _isStatusDeleteBlank;
        private bool _isStatusPointMarking;
        private bool _isStatusVariation;
        private bool _isStatusRealTime;
        private bool _isStatusMultiToolTip;
        private bool _isStatusCopyChart;
        private bool _isStatusChangeLegendLocation;
        private bool _isStatusLotToLot;
        private bool _isStatusSlotToSlot;
        private bool _isStatusStepToStep;
        private bool _isStatusClearShift;
        private bool _isRealTime;
        private bool _isStatusSeriesGrouping;
        private bool _isStatusAdditionalTool;
        private bool _isStatusEventDisplay;
        private bool _isStatusXAxisAlign;
        private bool _isStatusNormalization;

        //bool _Is_Status_HistoryDataChart;
        private bool _isStatusRawData;

        private bool _isSlotToSlotButton;

        private double _interval = 1;
        private int _period = 300;
        private int _saveCount = 600;

        private bool _isSettlingColorLine;

        private bool _bShowLoadingMsg;
        private int _changeSeriesStyle = 1;
        private int _changeSeiiesStyleMath;
        private int _index;
        private bool _useTraceDataForMemroy;

        private string _unitMark = "";
        private string _slotColumn = "";
        private bool _useCustomLegend = true;

        private bool _isUCL;
        private bool _isUSL;
        private bool _isLCL;
        private bool _isLSL;

        public const string SControlLimit = "_rControlLimit_Spec";
        public const string SSpecLimit = "_rSpecLimit_Spec";
        public const string STargetLimit = "_rTargetLimit_Spec";

        public const string SUpperControlLimit = "_UpperControlLimit_Spec";
        public const string SLowerControlLimit = "_LowerControlLimit_Spec";
        public const string SUpperSpecLimit = "_UpperSpecLimit_Spec";
        public const string SLowerSpecLimit = "_LowerSpecLimit_Spec";

        private double SpecMax;
        private double SpecMin;

        // ?
        public double _gaugeInterval = 1.0;

        public int _gaugePeriod = 100;
        public int _gaugeSaveCount = 600;

        private int _xAxisMinOffset = 20;
        private int _xAxisMaxOffset = 20;

        public string filterType = Definition.FILTER_TYPE_DEFAULT;

        // --------------------------------------------------------------
        public DataTable dt_SeriesGroup = new DataTable();

        // ----- ?

        private Initialization _initialization;
        private SeriesToolTip _stt = new SeriesToolTip();
        private SortedList _slButtonList = new SortedList();

        private LinkedList _movePosition = new LinkedList();
        private Shape _shapeSeries;
        private CursorTool _cursorToolForAddCommentLine;

        private DataTable _dtConfigurableTable;
        private Dictionary<string, string> _lstConfigurableColumn = new Dictionary<string, string>();

        private BTChartUC _charttmp;
        private Type _typetmp;

        private DataSet _dsTotal = new DataSet();
        private DataSet _dsTmp = new DataSet();
        private DataSet _dsSpec = new DataSet();
        private DataSet _dsChangeXAxis = new DataSet();
        private DataSet _dsChartSeriesData = new DataSet();
        private DataSet _dsExport = new DataSet();

        private DataSet _dsSlot = new DataSet();
        private DataSet _dsLot = new DataSet();
        private DataSet _dsStep = new DataSet();

        private ArrayList _eqpModuleID = new ArrayList();
        private ArrayList _alEQPID = new ArrayList();

        private DateTime _dtChartStartDateTime;
        private DateTime _dtChartEndDateTime;

        // 2009.10.12.Sean. [user define date]
        private DateTime _dtConditionStartDateTime = DateTime.MinValue;

        private DateTime _dtConditionEndDateTime = DateTime.MinValue;

        private SpecOrderToSeriesList _specOrderToSeriesList = new SpecOrderToSeriesList();

        private Polar _defaultPolor;

        private PeakPerformance.Client.BaseUserCtrl.ControlUserDefine.ControlUserDefineMng _controluserDefineMng
            = new PeakPerformance.Client.BaseUserCtrl.ControlUserDefine.ControlUserDefineMng();

        private TraceTrxDataInfo _traceTrxDataInfo = new TraceTrxDataInfo();
        private ArrayList _stepTableNameList = new ArrayList();
        private SortedList _slColumnIndex = new SortedList();
        private Series _seriesTemp;
        private List<SeriesInfo> _listSeriesInfo = new List<SeriesInfo>();
        private string _legendLocation = Definition.Right;

        private Dictionary<string, string> _chartMenuList = new Dictionary<string, string>();
        private Dictionary<string, List<string>> _listCustomContextMenuForSeries = new Dictionary<string, List<string>>();

        //bool _IsRealTimeSpec = false;
        private SeriesInfo _siControl = new SeriesInfo();

        private SeriesInfo _siSpec = new SeriesInfo();
        //SeriesInfo si_Hard = new SeriesInfo();

        private SeriesInfo _siControlHigh = new SeriesInfo();
        private SeriesInfo _siControlLow = new SeriesInfo();

        private SeriesInfo _siSpecHigh = new SeriesInfo();
        private SeriesInfo _siSpecLow = new SeriesInfo();

        public enum SpecLimit
        {
            ControlLimit,
            SpecLimit,
            HardLimit
        }

        private ColorLine _cHighLine = new ColorLine();
        private ColorLine _cLowLine = new ColorLine();
        private ColorLine _sHighLine = new ColorLine();
        private ColorLine _sLowLine = new ColorLine();
        private ColorLine _hHighLine = new ColorLine();
        private ColorLine _hLowLine = new ColorLine();
        private Shape _cSpecShape = new Shape();
        private Shape _sSpecShape = new Shape();
        private Shape _hSpecShape = new Shape();
        private ColorLine _startSettlingLine = new ColorLine();
        private ColorLine _endSettlingLine = new ColorLine();

        private LinkedList _dUCLOFF = new LinkedList();
        private LinkedList _dUSLOFF = new LinkedList();
        private LinkedList _dLCLOFF = new LinkedList();
        private LinkedList _dLSLOFF = new LinkedList();

        private readonly List<string> _lstSeriesContextMenu = new List<string>();

        private Timer _timerRealTimeRefresh;

        private bool _isClickVariableButton = false;

        private bool _isAttachRSDContextOnTooltip = true;

        private bool _isBaseElapseCustomLabelAxis = false;

        private bool _isRealTimeCustomRangeMax = false;
        private bool _isRealTimeCustomRangeMin = false;
        private double _realTimeCustomRangeMax = 0;
        private double _realTimeCustomRangeMin = 0;

        private const string ADD_COMMENT = "Add Comment";
        private bool _toggleTooltipAddComment = false;

        public bool IsBaseElapseCustomLabelAxis
        {
            get { return _isBaseElapseCustomLabelAxis; }
            set { _isBaseElapseCustomLabelAxis = value; }
        }

        public bool IsRealTimeCustomRangeMax
        {
            get { return _isRealTimeCustomRangeMax; }
            set { _isRealTimeCustomRangeMax = value; }
        }

        public bool IsRealTimeCustomRangeMin
        {
            get { return _isRealTimeCustomRangeMin; }
            set { _isRealTimeCustomRangeMin = value; }
        }

        public double RealTimeCustomRangeMax
        {
            get { return _realTimeCustomRangeMax; }
            set { _realTimeCustomRangeMax = value; }
        }

        public double RealTimeCustomRangeMin
        {
            get { return _realTimeCustomRangeMin; }
            set { _realTimeCustomRangeMin = value; }
        }

        public string FilterType
        {
            get { return filterType; }
            set { filterType = value; }
        }

        private bool _isSubstrateBase = false;

        public bool isSubstrateBase
        {
            get { return _isSubstrateBase; }
            set { _isSubstrateBase = value; }
        }

        #region Event -- Add Remove Check

        //private MouseEventArgs _e;

        public delegate void ChartMenuEventHandler(object sender, EventArgs e, string menuItemKey);

        public event ChartMenuEventHandler ClickChartMenuItem;

        public delegate void GetChartDataSetHandler(DataSet ds);

        public event GetChartDataSetHandler GetChartDataSet;

        public delegate void GetSeriesInfoHandler(DataSet ds, Series s, int index, string menuName);

        public event GetSeriesInfoHandler GetSeriesInfo;

        public delegate void GetSeriesShiftEvent(object sender, Series s, double shiftHori, double shiftVert);

        public event GetSeriesShiftEvent GetSeriesShift;

        public delegate void GetSpecColorLineEvent(ColorLine cl, string sColorLineName, double endDragLine);

        public event GetSpecColorLineEvent GetSpecColorLine;

        public delegate void SelectedEndSeriesPointEvent(object sender, Series[] selectedSeries, List<int>[] selectedValueIndex);

        public event SelectedEndSeriesPointEvent SelectedEndSeriesPoint;

        //[Display PropertyPane for Chart Tooltip]
        public event MoreInformationEventHandler MoreInformation;

        public delegate void GetCurrentSeriesListHandler(ArrayList seriesList);

        public event GetCurrentSeriesListHandler GetCurrentSeriesList;

        public event MoreInformationEventHandler ConfigurableTooltip;

        public delegate void DataButtonClickEventHandler(string name);

        public event DataButtonClickEventHandler BeforeClickButtonList;

        public event DataButtonClickEventHandler AfterClickButtonList;

        public delegate string MakeParsingSpecSeriesName(string specSeriesName);

        public delegate void GetXAxisAlignedSeriesEventHandler(Dictionary<string, List<string>> seriesPairList);

        public event GetXAxisAlignedSeriesEventHandler GetXAxisAlignedSeries;

        #endregion Event -- Add Remove Check

        #region Property

        public bool IsClickVariableButton
        {
            get { return this._isClickVariableButton; }
            set { this._isClickVariableButton = value; }
        }

        public LinkedList lMovePosition
        {
            get
            {
                return _movePosition;
            }
            set
            {
                _movePosition = value;
            }
        }

        public bool IsXAxisAligned
        {
            get;
            private set;
        }

        public string ChartStatus
        {
            get
            {
                return _sChartStatus;
            }
        }

        public DataSet SlotData
        {
            get
            {
                return _dsSlot;
            }
        }

        public DataSet LotData
        {
            get
            {
                return _dsLot;
            }
        }

        public DataSet StepData
        {
            get
            {
                return _dsStep;
            }
        }

        public string Pagekey
        {
            get
            {
                return _parentPagekey;
            }
            set
            {
                _parentPagekey = value;
            }
        }

        public string Itemkey
        {
            get
            {
                return _parentItemkey;
            }
            set
            {
                _parentItemkey = value;
            }
        }

        public string AdditionalItemkey
        {
            get
            {
                return _parentAdditionalItemkey;
            }
            set
            {
                _parentAdditionalItemkey = value;
            }
        }

        public string ToolTipItemkey
        {
            get
            {
                return _parentToolTipItemkey;
            }
            set
            {
                _parentToolTipItemkey = value;
            }
        }

        public bool UseAdditionalTool
        {
            get
            {
                return _isUseAdditionalTool;
            }
            set
            {
                _isUseAdditionalTool = value;
            }
        }

        public bool UseAdditionalStepAddLine
        {
            get
            {
                return _isUseAdditionalStepAddLine;
            }
            set
            {
                _isUseAdditionalStepAddLine = value;
            }
        }

        public string EQPRawid
        {
            get
            {
                return _eqpid;
            }
            set
            {
                _eqpid = value;
            }
        }

        public ArrayList EQPModuleIDList
        {
            get
            {
                return _eqpModuleID;
            }
            set
            {
                _eqpModuleID = value;
            }
        }

        public ArrayList EQPIDList
        {
            get
            {
                return _alEQPID;
            }
            set
            {
                _alEQPID = value;
            }
        }

        public DateTime START_DATETIME
        {
            get { return Steema.TeeChart.Utils.DateTime(bcht_UnitedChart.Chart.Axes.Bottom.Minimum); }
            set { _dtChartStartDateTime = value; }
        }

        public DateTime END_DATETIME
        {
            get { return Steema.TeeChart.Utils.DateTime(bcht_UnitedChart.Chart.Axes.Bottom.Maximum); }
            set { _dtChartEndDateTime = value; }
        }

        public DateTime CONDITION_START_DATETIME
        {
            get { return _dtConditionStartDateTime; }
            set { _dtConditionStartDateTime = value; }
        }

        public DateTime CONDITION_END_DATETIME
        {
            get { return _dtConditionEndDateTime; }
            set { _dtConditionEndDateTime = value; }
        }

        public bool IsShowByGroupZoom
        {
            get { return bcht_UnitedChart.IsShowByGroupZoom; }
            set { bcht_UnitedChart.IsShowByGroupZoom = value; }
        }

        public bool UseCustomLegend
        {
            get { return _useCustomLegend; }
            set
            {
                bcht_UnitedChart.LegendVisible = !value;
                bcht_UnitedChart.IsCustomLegend = value;
                _useCustomLegend = value;
            }
        }

        public string UNIT_MARK
        {
            get { return _unitMark; }
            set { _unitMark = value; }
        }

        public bool ShowLoadingMsg
        {
            get
            {
                return _bShowLoadingMsg;
            }
            set
            {
                _bShowLoadingMsg = value;
            }
        }

        public string CURRENT_SPEC_ORDER
        {
            get { return _currentSpecOrder; }
            set { _currentSpecOrder = value; }
        }

        public bool IS_REALTIME_CHART
        {
            get { return _isRealTimeChart; }
            set { _isRealTimeChart = value; }
        }

        //added by enkim[2009.12.05] for summary spec modeling
        public bool IS_SETTLING_COLOR_LINE
        {
            set { _isSettlingColorLine = value; }
        }

        //added end

        public bool TOOLTIP_ATTACH_RSD_CONTEXT
        {
            set { _isAttachRSDContextOnTooltip = value; }
        }

        public DataSet TMP_DATASET
        {
            get
            {
                return _dsTmp;
            }
        }

        #endregion Property

        #endregion : Field

        #region -- For Memory

        internal void MemoryReleaseAction()
        {
            try
            {
                LinkRemove();

                if (_timerRealTimeRefresh != null)
                {
                    _timerRealTimeRefresh.Stop();
                    _timerRealTimeRefresh.Dispose();
                    _timerRealTimeRefresh = null;
                }

                #region UserClass or UserControl

                _controluserDefineMng = null; //.AddControl(bcht_UnitedChart);

                //if (chart_tmp != null)
                //{
                //    chart_tmp.Clear();
                //    chart_tmp.DisposeAction();
                //}
                _charttmp = null; // 주소 참조해서 쓰므로?

                if (_specOrderToSeriesList != null)
                {
                    for (int i = 0; i < _specOrderToSeriesList.Count; i++)
                        _specOrderToSeriesList[i] = null;

                    _specOrderToSeriesList.Clear();
                    _specOrderToSeriesList = null;
                }

                if (_traceTrxDataInfo != null)
                {
                    _traceTrxDataInfo.Dispose();
                    _traceTrxDataInfo = null;
                }

                if (_initialization != null)
                {
                    _initialization.Dispose();
                    _initialization = null;
                }

                if (_stt != null)
                {
                    _stt.Clear();
                    _stt = null;
                }

                #endregion UserClass or UserControl

                #region DataSet or DataTables

                MemoryTool.DataTableRelease(ref _dtConfigurableTable);

                MemoryTool.DataSetRelease(ref _dsTotal);
                MemoryTool.DataSetRelease(ref _dsTmp);
                MemoryTool.DataSetRelease(ref _dsSpec);
                MemoryTool.DataSetRelease(ref _dsChangeXAxis);
                MemoryTool.DataSetRelease(ref _dsChartSeriesData);
                MemoryTool.DataSetRelease(ref _dsExport);
                MemoryTool.DataSetRelease(ref _dsSlot);
                MemoryTool.DataSetRelease(ref _dsLot);
                MemoryTool.DataSetRelease(ref _dsStep);

                MemoryTool.DataTableRelease(ref dt_SeriesGroup);

                #endregion DataSet or DataTables

                #region Dictionary, ArrayList, SortedList, LinkedList

                if (_slButtonList != null)
                {
                    _slButtonList.Clear();
                    _slButtonList = null;
                }

                if (_movePosition != null)
                {
                    _movePosition.Dispose();
                    _movePosition = null;
                }

                if (_eqpModuleID != null)
                {
                    _eqpModuleID.Clear();
                    _eqpModuleID = null;
                }

                if (_alEQPID != null)
                {
                    _alEQPID.Clear();
                    _alEQPID = null;
                }

                if (_lstConfigurableColumn != null)
                {
                    _lstConfigurableColumn.Clear();
                    _lstConfigurableColumn = null;
                }

                if (_stepTableNameList != null)
                {
                    _stepTableNameList.Clear();
                    _stepTableNameList = null;
                }

                if (_slColumnIndex != null)
                {
                    _slColumnIndex.Clear();
                    _slColumnIndex = null;
                }

                if (_listSeriesInfo != null)
                {
                    _listSeriesInfo.Clear();
                    _listSeriesInfo = null;
                }

                if (_chartMenuList != null)
                {
                    _chartMenuList.Clear();
                    _chartMenuList = null;
                }

                if (_listCustomContextMenuForSeries != null)
                {
                    foreach (var listCustomContextMenuForSeries in _listCustomContextMenuForSeries)
                        listCustomContextMenuForSeries.Value.Clear();

                    _listCustomContextMenuForSeries.Clear();
                    _listCustomContextMenuForSeries = null;
                }

                if (_dUCLOFF != null)
                {
                    _dUCLOFF.Dispose();
                    _dUCLOFF = null;
                }

                if (_dUSLOFF != null)
                {
                    _dUSLOFF.Dispose();
                    _dUSLOFF = null;
                }

                if (_dLCLOFF != null)
                {
                    _dLCLOFF.Dispose();
                    _dLCLOFF = null;
                }

                if (_dLSLOFF != null)
                {
                    _dLSLOFF.Dispose();
                    _dLSLOFF = null;
                }

                if (_lstSeriesContextMenu != null)
                    _lstSeriesContextMenu.Clear();

                #endregion Dictionary, ArrayList, SortedList, LinkedList

                #region Series or Shapes

                if (_shapeSeries != null)
                {
                    _shapeSeries.Clear();
                    _shapeSeries = null;
                }

                if (_cursorToolForAddCommentLine != null)
                {
                    _cursorToolForAddCommentLine.Dispose();
                    _cursorToolForAddCommentLine = null;
                }

                if (_defaultPolor != null)
                {
                    _defaultPolor.Clear();
                    _defaultPolor = null;
                }

                if (_seriesTemp != null)
                {
                    _seriesTemp.Clear();
                    _seriesTemp.Dispose();
                    _seriesTemp = null;
                }

                if (_cHighLine != null)
                {
                    _cHighLine.Dispose();
                    _cHighLine = null;
                }

                if (_cLowLine != null)
                {
                    _cLowLine.Dispose();
                    _cLowLine = null;
                }

                if (_sHighLine != null)
                {
                    _sHighLine.Dispose();
                    _sHighLine = null;
                }

                if (_sLowLine != null)
                {
                    _sLowLine.Dispose();
                    _sLowLine = null;
                }

                if (_hHighLine != null)
                {
                    _hHighLine.Dispose();
                    _hHighLine = null;
                }

                if (_hLowLine != null)
                {
                    _hLowLine.Dispose();
                    _hLowLine = null;
                }

                if (_cSpecShape != null)
                {
                    _cSpecShape.Dispose();
                    _cSpecShape = null;
                }

                if (_sSpecShape != null)
                {
                    _sSpecShape.Dispose();
                    _sSpecShape = null;
                }

                if (_hSpecShape != null)
                {
                    _hSpecShape.Dispose();
                    _hSpecShape = null;
                }

                if (_startSettlingLine != null)
                {
                    _startSettlingLine.Dispose();
                    _startSettlingLine = null;
                }

                if (_endSettlingLine != null)
                {
                    _endSettlingLine.Dispose();
                    _endSettlingLine = null;
                }

                #endregion Series or Shapes

                #region SeriesInfo

                if (_siControl != null)
                {
                    //_siControl.Dispose();
                    _siControl = null;
                }
                if (_siSpec != null)
                {
                    //_siSpec.Dispose();
                    _siSpec = null;
                }
                if (_siControlHigh != null)
                {
                    //_siControlHigh.Dispose();
                    _siControlHigh = null;
                }
                if (_siControlLow != null)
                {
                    //_siControlLow.Dispose();
                    _siControlLow = null;
                }
                if (_siSpecLow != null)
                {
                    //_siSpecLow.Dispose();
                    _siSpecLow = null;
                }

                #endregion SeriesInfo
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, e);
            }
        }

        private void LinkRemove()
        {
            if (bcht_UnitedChart != null)
            {
                bcht_UnitedChart.ClickMenuOfBackground -= bcht_UnitedChart_ClickMenuOfBackground;
                bcht_UnitedChart.ClickMenuOfSeries -= bcht_UnitedChart_ClickMenuOfSeries;
                bcht_UnitedChart.ClickSeries -= bcht_UnitedChart_ClickSeries;
                bcht_UnitedChart.ShiftSeries -= bcht_UnitedChart_ShiftSeries;
                bcht_UnitedChart.ClickBackground -= bcht_UnitedChart_ClickBackground;

                bcht_UnitedChart.SelectedEndSeriesPoint -= bcht_UnitedChart_SelectedEndSeriesPoint;

                try
                {
                    if (bcht_UnitedChart.ActiveChartSeriesGroup.Chart != null)
                    {
                        bcht_UnitedChart.Chart.MouseMove -= bcht_UnitedChart_MouseMove;
                        bcht_UnitedChart.Chart.MouseUp -= bcht_UnitedChart_MouseUp;
                        bcht_UnitedChart.Chart.MouseDown -= bcht_UnitedChart_MouseDown;
                        bcht_UnitedChart.Chart.KeyDown -= bcht_UnitedChart_KeyDown;
                        bcht_UnitedChart.Chart.KeyUp -= bcht_UnitedChart_KeyUp;
                    }
                }
                catch
                {
                    Console.WriteLine("error");
                }
            }
        }

        #endregion -- For Memory

        #region : Constructor

        public BTChartUC()
        {
            InitializeComponent();
        }

        #endregion : Constructor

        #region : Override

        public override void PageInit()
        {
            InitializePage();
        }

        private void InitChartColor()
        {
            ColorList colorList = bcht_UnitedChart.SeriesColor;

            for (int i = 0; i < colorList.ListColors.Count; i++)
            {
                if (colorList.ListColors[i] == Color.Red || colorList.ListColors[i] == Color.Yellow || colorList.ListColors[i] == Color.Green)
                {
                    bcht_UnitedChart.SeriesColor.ListColors.Remove(colorList.ListColors[i]);
                }
            }
        }

        #endregion : Override

        #region : Initialization

        public void InitializePage()
        {
            InitializeVariable();
            InitializeDataButton();
            InitializeChart();
        }

        public void InitializeVariable()
        {
            _initialization = new Initialization();
            _initialization.InitializePath();
        }

        public void InitializeDataButton()
        {
            if (_parentItemkey == "" || _parentPagekey == "")
            {
                Console.WriteLine(@"XML NOT EXIST!");
                bapnl_Button.Visible = false;
            }
            else
            {
                _slButtonList = _initialization.InitializeChartButtonList(bbtnl_UnitedChart, _parentPagekey, _parentItemkey, sessionData);

                if (_slButtonList.Count == 0)
                {
                    bapnl_Button.Visible = false;
                }

                int count = bbtnl_UnitedChart.Items.Count;

                for (int i = 0; i < count; i++)
                {
                    if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_ZOOM_IN))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_CHANGE_X_AXIS))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_TOOL_TIP_COMMAND))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_SNAP_SHOT))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_LEGEND_VISIBLITY))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_LEGEND_ALL_CHECK))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_SERIES_SHIFT_HORI))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_SERIES_SHIFT_VERT))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_CLEAR_SHIFT))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_SAME_START_POINT))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_EXCEL_EXPORT))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_DELETE_BLANK))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_POINT_MARKING))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_VARIATION))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_REALTIME))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_MULTI_TOOL_TIP))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_COPY_CHART))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_CHANGE_SERIES_STYLE))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_CHANGE_LEGEND_LOCATION))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_INITIALIZE))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_LOT_TO_LOT))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_SERIES_GROUPING))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_ADDITIONAL_TOOL))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_EVENT_DISPLAY))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_X_AXIS_ALIGN))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_NORMALIZATION))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                    else if (bbtnl_UnitedChart.Items[i].Name.Contains(Definition.BUTTON_KEY_CHART_RAW_DATA))
                    {
                        if (bbtnl_UnitedChart.Items[i].Visible)
                        {
                            bcht_UnitedChart.AddMenuOfBackground(BTeeChart.ChartMenuItem.EMPTY, bbtnl_UnitedChart.Items[i].ToolTip, false, null);
                        }
                    }
                }
            }
            bcht_UnitedChart.AddMenuItemComplete();
        }

        public void InitializeChart()
        {
            //*** 2009. 12. 21 Emily
            // Chart Series style 을 User별로 save할 수 있도록 설정.
            bcht_UnitedChart.UserDefineKey.PageKey = _parentPagekey;
            bcht_UnitedChart.UserDefineKey.ControlKey = _parentItemkey;

            _controluserDefineMng.AddControl(bcht_UnitedChart);
            //***

            const string NODE_PATH = "/Settings/page/PageConfig/Item";
            string chartTimeFormat = _initialization.GetConfigurationValue(Definition.PAGE_KEY_UNITED_CHART_UC, NODE_PATH, Definition.CONFIG_KEY_MILLISECOND_TIME_EXPRESSION);

            if (chartTimeFormat.Equals("Y"))
            {
                bcht_UnitedChart.AxisDateTimeFormat = "MM-dd HH:mm:ss.fff";
            }
            else
            {
                bcht_UnitedChart.AxisDateTimeFormat = "MM-dd HH:mm:ss";
            }
            bcht_UnitedChart.LegendPosition = Steema.TeeChart.LegendAlignments.Bottom;

            bcht_UnitedChart.ClickMenuOfBackground -= bcht_UnitedChart_ClickMenuOfBackground;
            bcht_UnitedChart.ClickMenuOfBackground += bcht_UnitedChart_ClickMenuOfBackground;
            bcht_UnitedChart.ClickMenuOfSeries -= bcht_UnitedChart_ClickMenuOfSeries;
            bcht_UnitedChart.ClickMenuOfSeries += bcht_UnitedChart_ClickMenuOfSeries;
            bcht_UnitedChart.ClickSeries -= bcht_UnitedChart_ClickSeries;
            bcht_UnitedChart.ClickSeries += bcht_UnitedChart_ClickSeries;
            bcht_UnitedChart.ShiftSeries -= bcht_UnitedChart_ShiftSeries;
            bcht_UnitedChart.ShiftSeries += bcht_UnitedChart_ShiftSeries;
            bcht_UnitedChart.ClickBackground -= bcht_UnitedChart_ClickBackground;
            bcht_UnitedChart.ClickBackground += bcht_UnitedChart_ClickBackground;

            bcht_UnitedChart.SelectedEndSeriesPoint -= bcht_UnitedChart_SelectedEndSeriesPoint;
            bcht_UnitedChart.SelectedEndSeriesPoint += bcht_UnitedChart_SelectedEndSeriesPoint;

            bcht_UnitedChart.Chart.MouseMove -= bcht_UnitedChart_MouseMove;
            bcht_UnitedChart.Chart.MouseMove += bcht_UnitedChart_MouseMove;
            bcht_UnitedChart.Chart.MouseUp -= bcht_UnitedChart_MouseUp;
            bcht_UnitedChart.Chart.MouseUp += bcht_UnitedChart_MouseUp;
            bcht_UnitedChart.Chart.MouseDown -= bcht_UnitedChart_MouseDown;
            bcht_UnitedChart.Chart.MouseDown += bcht_UnitedChart_MouseDown;
            bcht_UnitedChart.Chart.KeyDown -= bcht_UnitedChart_KeyDown;
            bcht_UnitedChart.Chart.KeyDown += bcht_UnitedChart_KeyDown;
            bcht_UnitedChart.Chart.KeyUp -= bcht_UnitedChart_KeyUp;
            bcht_UnitedChart.Chart.KeyUp += bcht_UnitedChart_KeyUp;

            if (_useCustomLegend)
            {
                bcht_UnitedChart.LegendVisible = false;
                bcht_UnitedChart.IsCustomLegend = true;
            }
            else
            {
                bcht_UnitedChart.IsCustomLegend = false;
                bcht_UnitedChart.LegendVisible = true;
            }

            bcht_UnitedChart.IsHighlightSeries = true;
            bcht_UnitedChart.IsAutoValueFormatLeftAxis = true;
            bcht_UnitedChart.IsAutoValueFormatRightAxis = true;

            //Reset delete blank
            bcht_UnitedChart.Chart.Axes.Bottom.EndPosition = 100;
            bcht_UnitedChart.Chart.Axes.Bottom.MinimumOffset = _xAxisMinOffset;
            bcht_UnitedChart.Chart.Axes.Bottom.MaximumOffset = _xAxisMaxOffset;
            //bcht_UnitedChart.SetXAxisRegularInterval(bRegular);
            bcht_UnitedChart.SetXAxisCustomInterval(false);

            SetSeriesDetailAnalysisInfo(false, false, false);

            //bcht_UnitedChart.IsUndoZoom = true; //2010.03.23 by Zoe : 단계별 Zoom Out 기능 추가됨. (추후 Option으로 설정할 수 있도록 수정해야할 것으로 보임)

            //_stt.Clear();
            if (_parentPagekey != "" && _stt.Count.Equals(0))
            {
                LinkedList slToolTipList = _initialization.InitializeToolTipList(_parentPagekey, _parentToolTipItemkey, sessionData);

                for (int i = 0; i < slToolTipList.Count; i++)
                {
                    string sLabel = slToolTipList.GetKey(i).ToString();
                    string sFieldName = slToolTipList.GetValue(i).ToString();

                    //_stt.Add(new SeriesToolTipOneRowInfo(sLabel, new[] { sFieldName }));

                    //두개 이상의 Field Binding
                    string[] arrFieldName = sFieldName.Split(',');

                    if (arrFieldName.Length > 1)
                    {
                        string format = "";

                        for (int formatIdx = 0; formatIdx < arrFieldName.Length; formatIdx++)
                        {
                            format += "{" + formatIdx + "}  ";
                        }

                        _stt.Add(new SeriesToolTipOneRowInfo(sLabel, format, arrFieldName));
                    }
                    else
                        _stt.Add(new SeriesToolTipOneRowInfo(sLabel, arrFieldName));
                }

                if (_isAttachRSDContextOnTooltip)
                {
                    //Add Context Reserved Column
                    DataSet dsResult = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetUsedRSDColumnList(true);

                    for (int i = 0; i < dsResult.Tables[0].Rows.Count; i++)
                    {
                        string sFieldName = dsResult.Tables[0].Rows[i][Definition.CONDITION_KEY_CODE].ToString();
                        string sLabel = dsResult.Tables[0].Rows[i][Definition.CONDITION_KEY_NAME].ToString();

                        _stt.Add(new SeriesToolTipOneRowInfo(sLabel, new[] { sLabel }));
                    }
                }

                bcht_UnitedChart.DefaultToolTipInfo = _stt;
            }

            InitChartColor();

            ClearPointMarking();
        }

        private void bcht_UnitedChart_SelectedEndSeriesPoint(object sender, Steema.TeeChart.Styles.Series[] selectedSeries, List<int>[] selectedValueIndex)
        {
            //bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.SELECTED_SERIESPOINT;
            SelectedEndSeriesPoint(sender, selectedSeries, selectedValueIndex);
            bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.SELECTED_SERIESPOINT;
        }

        private void bcht_UnitedChart_MouseUp(object sender, MouseEventArgs e)
        {
            _isBackgroundClick = false;

            if (_isPointMarking && e.Button.Equals(MouseButtons.Left))
            {
                _endPositionX = e.X;
                _endPositionY = e.Y;

                if (_isPointSelected)
                {
                    if (_endPositionX - _startPositionX > 0 && _endPositionY - _startPositionY > 0)
                    {
                        _shapeSeries.Active = true;
                        _shapeSeries.X0 = bcht_UnitedChart.Chart.Axes.Bottom.CalcPosPoint(_startPositionX);
                        _shapeSeries.Y0 = bcht_UnitedChart.Chart.Axes.Left.CalcPosPoint(_startPositionY);
                        _shapeSeries.X1 = bcht_UnitedChart.Chart.Axes.Bottom.CalcPosPoint(_endPositionX);
                        _shapeSeries.Y1 = bcht_UnitedChart.Chart.Axes.Left.CalcPosPoint(_endPositionY);

                        _isPointSelected = false;
                    }
                }
            }
        }

        private void bcht_UnitedChart_ClickBackground(object sender, MouseEventArgs e)
        {
            _isBackgroundClick = true;
        }

        private void bcht_UnitedChart_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isSettlingColorLine)
            {
                Cursor = Cursors.Default;
            }

            if (_isPointMarking)
            {
                _endPositionX = e.X;
                _endPositionY = e.Y;

                if (_isPointSelected)
                {
                    if (_endPositionX - _startPositionX > 0 && _endPositionY - _startPositionY > 0)
                    {
                        _shapeSeries.Active = true;
                        _shapeSeries.X0 = bcht_UnitedChart.Chart.Axes.Bottom.CalcPosPoint(_startPositionX);
                        _shapeSeries.Y0 = bcht_UnitedChart.Chart.Axes.Left.CalcPosPoint(_startPositionY);
                        _shapeSeries.X1 = bcht_UnitedChart.Chart.Axes.Bottom.CalcPosPoint(_endPositionX);
                        _shapeSeries.Y1 = bcht_UnitedChart.Chart.Axes.Left.CalcPosPoint(_endPositionY);
                    }
                }
            }
        }

        public void bcht_UnitedChart_ShiftSeries(object sender, Steema.TeeChart.Styles.Series s, double shiftHori, double shiftVert, PeakPerformance.Client.BISTelControl.BTeeCharts.ChartAction.ShiftChartClickAction.ShiftDirectionAxis direct)
        {
            if (GetSeriesShift != null)
                GetSeriesShift(sender, s, shiftHori, shiftVert);
        }

        #endregion : Initialization

        #region : Editor

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Zoom
        {
            get { return _isStatusZoom; }
            set { _isStatusZoom = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Change_X_Axis
        {
            get { return _isStatusChangeXAxis; }
            set { _isStatusChangeXAxis = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool ToolTipCommand
        {
            get { return _isStatusToolTipCommand; }
            set { _isStatusToolTipCommand = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool SnapShot
        {
            get { return _isStatusSnapShot; }
            set { _isStatusSnapShot = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool LegendVisible
        {
            get { return _isStatusLegendVisible; }
            set { _isStatusLegendVisible = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool SeriesAllCheck
        {
            get { return _isStatusSeriesAllCheck; }
            set { _isStatusSeriesAllCheck = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool SeriesShiftHori
        {
            get { return _isStatusSeriesShiftHori; }
            set { _isStatusSeriesShiftHori = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool SameStartPoint
        {
            get { return _isStatusSameStartPoint; }
            set { _isStatusSameStartPoint = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool ExcelExport
        {
            get { return _isStatusExcelExport; }
            set { _isStatusExcelExport = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool DeleteBlank
        {
            get { return _isStatusDeleteBlank; }
            set { _isStatusDeleteBlank = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool PointMarking
        {
            get { return _isStatusPointMarking; }
            set { _isStatusPointMarking = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Variation
        {
            get { return _isStatusVariation; }
            set { _isStatusVariation = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool RealTime
        {
            get { return _isStatusRealTime; }
            set { _isStatusRealTime = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool MultiToolTip
        {
            get { return _isStatusMultiToolTip; }
            set { _isStatusMultiToolTip = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool CopyChart
        {
            get { return _isStatusCopyChart; }
            set { _isStatusCopyChart = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Change_Series_Style
        { get; set; }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool SeriesShiftVert
        {
            get { return _isStatusSeriesShiftVert; }
            set { _isStatusSeriesShiftVert = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Change_Legend_Location
        {
            get { return _isStatusChangeLegendLocation; }
            set { _isStatusChangeLegendLocation = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool INITAILIZE { get; set; }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool LOT_TO_LOT
        {
            get { return _isStatusLotToLot; }
            set { _isStatusLotToLot = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool SLOT_TO_SLOT
        {
            get { return _isStatusSlotToSlot; }
            set { _isStatusSlotToSlot = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool STEP_TO_STEP
        {
            get { return _isStatusStepToStep; }
            set { _isStatusStepToStep = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool CLEAR_SHIFT
        {
            get { return _isStatusClearShift; }
            set { _isStatusClearShift = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Series_Grouping
        {
            get { return _isStatusSeriesGrouping; }
            set { _isStatusSeriesGrouping = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Additional_Tool
        {
            get { return _isStatusAdditionalTool; }
            set { _isStatusAdditionalTool = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Event_Display
        {
            get { return _isStatusEventDisplay; }
            set { _isStatusEventDisplay = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool X_Axis_Align
        {
            get { return _isStatusXAxisAlign; }
            set { _isStatusXAxisAlign = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Normalization
        {
            get { return _isStatusNormalization; }
            set { _isStatusNormalization = value; }
        }

        [Category("Button List Select")]
        [Editor(typeof(string), typeof(bool))]
        public bool Raw_Data
        {
            get { return _isStatusRawData; }
            set { _isStatusRawData = value; }
        }

        public string ButtonListPanel_BssClass
        {
            get { return bapnl_Button.BssClass; }
            set { bapnl_Button.BssClass = value; }
        }

        #endregion : Editor

        #region : Public

        /// <summary>
        /// 차트를 그린다.
        /// </summary>
        /// <param name="seriesInfo">using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos.SeriesInfo</param>
        /// <param name="visibleAdditionalTool">AdditonalTool 사용 유/무</param>
        /// <returns></returns>
        public Series DrawChart(SeriesInfo seriesInfo, bool visibleAdditionalTool)
        {
            if (visibleAdditionalTool)
                seriesInfo = AdditionalSeriesInfo(seriesInfo);

            return bcht_UnitedChart.AddSeries(seriesInfo);
        }

        /// <summary>
        /// 차트를 그린다.
        /// </summary>
        /// <param name="seriesInfo">using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos.SeriesInfo</param>
        /// <returns></returns>
        public Series DrawChart(SeriesInfo seriesInfo)
        {
            if (_isUseAdditionalTool)
                seriesInfo = AdditionalSeriesInfo(seriesInfo);

            Series tSeries = bcht_UnitedChart.AddSeries(seriesInfo);

            return tSeries;
        }

        public void AddRealTimeDataNoRefreshChart(string seriesName, DataRow addDataRow)
        {
            AddRealTimeDataNoRefreshChart(new string[] { seriesName }, new DataRow[] { addDataRow });
        }

        public void AddRealTimeDataNoRefreshChart(string[] seriesName, DataRow[] addDataRow)
        {
            bcht_UnitedChart.Chart.AutoRepaint = false;
            int count = seriesName.Length;

            for (int i = 0; i < count; i++)
            {
                Series s = bcht_UnitedChart.GetSeriesByName(seriesName[i]);
                if (s == null)
                {
                    continue;
                }

                SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(s);
                if (si == null)
                {
                    continue;
                }

                si.AddOneDataRowView(addDataRow[i], s);

                if (s.XValues.Count > _saveCount)
                {
                    si.RemovePoint(0);
                }
            }
        }

        public void DrawChart(List<SeriesInfo> seriesInfo)
        {
            if (seriesInfo.Count > 0)
                bcht_UnitedChart.AddSeries(seriesInfo.ToArray());
        }

        public void SetBaseData(BTChartUC chart, Type type, DataSet ds, string seriesName, string sXFieldName, string sYFieldName)
        {
            _charttmp = chart;
            _typetmp = type;
            _dsTmp = ds;
            _seriesNameTmp = seriesName;
            _sXFieldNameTmp = sXFieldName;
            _sYFieldNameTmp = sYFieldName;
        }

        private bool _drawAdditionalInfoWithStart = true;

        public bool DRAW_ADDITIONALINFO_WITHSTART
        {
            get { return _drawAdditionalInfoWithStart; }
            set { _drawAdditionalInfoWithStart = value; }
        }

        private void SetColorByParameter(Dictionary<string, Color> paramColorList, SeriesInfo si, string key)
        {
            if (this.bcbxForceColorByParam.Checked)
            {
                if (paramColorList == null)
                {
                    paramColorList = new Dictionary<string, Color>();
                }

                bool isReplaceGroupColor = true;
                string paramKey = string.Empty;

                if (_sChartStatus.Equals(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                {
                    // 맨 뒤의 Slot 제거 --> Param 단 까지만 구분
                    paramKey = key.Substring(0, key.LastIndexOf('^'));
                }
                else if (_sChartStatus.Equals(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                {
                    // 맨 뒤의 Step 과 Slot 까지 제거 --> Param 단 까지만 구분
                    paramKey = key.Substring(0, key.LastIndexOf('^'));
                    paramKey = paramKey.Substring(0, paramKey.LastIndexOf('^'));
                }
                else
                {
                    isReplaceGroupColor = false;
                }

                if (isReplaceGroupColor)
                {
                    if (!paramColorList.ContainsKey(paramKey))
                    {
                        Color selectColor = bcht_UnitedChart.SeriesColor.GetColor(paramColorList.Count);
                        paramColorList.Add(paramKey, selectColor);
                    }

                    si.SeriesColor = paramColorList[paramKey];
                }
            }
        }

        /// <summary>
        /// 차트를 그린다.
        /// </summary>
        /// <param name="chart">그릴려는 차트</param>
        /// <param name="type">시리즈 타입</param>
        /// <param name="ds">뿌려줄 데이타</param>
        /// <param name="seriesName">사용하고자하는 이름</param>
        /// <param name="sXFieldName">X축으로 사용할 데이터 칼럼명</param>
        /// <param name="sYFieldName">Y축으로 사용할 데이터 칼럼명</param>
        /// <param name="sXColumnSorted">X축 컬럼 Sort 여부</param>
        private void DrawUTChart(BTChartUC chart, Type type, DataSet ds, string seriesName, string sXFieldName, string sYFieldName, bool sXColumnSorted)
        {
            DrawUTChart(chart, type, ds, seriesName, sXFieldName, sYFieldName, "", sXColumnSorted);
        }

        private void DrawUTChart(BTChartUC chart, Type type, DataSet ds, string seriesName, string sXFieldName, string sYFieldName, string sXLabelFieldName, bool sXColumnSorted)
        {
            try
            {
                _listSeriesInfo = new List<SeriesInfo>();
                _dsSpec = ds;
                _dsChartSeriesData = ds;
                /////////////////////////////////////////////////////////////////////////////////
                // EXPAND, LOT TO LOT, SLOT TO SLOT, STEP TO STEP 기능을 사용하기 위해 쓰는부분  //
                /////////////////////////////////////////////////////////////////////////////////

                //2016.01.15 dkshin chartTypeNmae add.
                //if (_isOriginalData)
                if (_isOriginalData)
                {
                    _dsTmp = ds;
                }

                if (_isSetTmpData)
                {
                    _charttmp = chart;
                    _typetmp = type;
                    _dsTmp = ds;
                    _seriesNameTmp = seriesName;
                    _sXFieldNameTmp = sXFieldName;
                    _sYFieldNameTmp = sYFieldName;
                    _isSetTmpData = false;//2016.01.15 dkshin chartTypeNmae add.
                }
                ///////////////////////////////////////////////////////////////////////////////////

                Dictionary<string, Color> forceColorByParamList = new Dictionary<string, Color>();

                if (seriesName == "")
                {
                    if (sXFieldName == "")
                    {
                        for (int i = 0; i < ds.Tables.Count; i++)
                        {
                            int rowCount = ds.Tables[i].Rows.Count;
                            double tmpValue;

                            if (rowCount < 1 && !IS_REALTIME_CHART)
                            {
                                continue;
                            }

                            if (IS_REALTIME_CHART || (double.TryParse(ds.Tables[i].Rows[0][sYFieldName].ToString(), out tmpValue) &&
                                double.TryParse(ds.Tables[i].Rows[rowCount - 1][sYFieldName].ToString(), out tmpValue)))
                            {
                                SeriesInfo si = new SeriesInfo(type, ds.Tables[i], sYFieldName)
                                {
                                    Group = "All",
                                    YUnit = UNIT_MARK
                                };

                                si.IsBaseElapseCustomLabelAxis = this.IsBaseElapseCustomLabelAxis;

                                //if (si.SeriesData.Columns.Contains(Definition.CHART_KEY_SELECT))
                                //{
                                //    si.XLabelColumn = Definition.CHART_KEY_SELECT;
                                //    //Steema.TeeChart.Styles.Bar bar = (Steema.TeeChart.Styles.Bar)si.Series;
                                //    //bar.Gradient.Direction = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
                                //    //bar.Gradient.Visible = true;
                                //}

                                //if (si.SeriesData.Columns.Contains(Definition.CHART_KEY_X_COLUMNS))
                                //{
                                //    si.XColumn = Definition.CHART_KEY_X_COLUMNS;
                                //}

                                if (!string.IsNullOrEmpty(sXLabelFieldName))
                                {
                                    si.XLabelColumn = sXLabelFieldName;
                                }

                                if (!sXColumnSorted)
                                {
                                    si.XColumnSorted = false;
                                }

                                if (_isUseAdditionalTool)
                                {
                                    si = AdditionalSeriesInfo(si);

                                    if (!_drawAdditionalInfoWithStart)
                                    {
                                        for (int j = 0; j < si.AdditionalInfo.Count; j++)
                                        {
                                            si.AdditionalInfo[j].IsVisible = false;
                                        }
                                    }
                                }

                                _listSeriesInfo.Add(si);

                                SetColorByParameter(forceColorByParamList, si, ds.Tables[i].TableName);

                                if (_useTraceDataForMemroy)
                                {
                                    SeriesToolTipForMemory(si, ds.Tables[i]);
                                }
                            }
                        }

                        chart.DrawChart(_listSeriesInfo);
                    }
                    else
                    {
                        for (int i = 0; i < ds.Tables.Count; i++)
                        {
                            int rowCount = ds.Tables[i].Rows.Count;
                            double tmpValue;

                            if (rowCount < 1 && !IS_REALTIME_CHART)
                            {
                                continue;
                            }

                            if (IS_REALTIME_CHART || (double.TryParse(ds.Tables[i].Rows[0][sYFieldName].ToString(), out tmpValue) &&
                                double.TryParse(ds.Tables[i].Rows[rowCount - 1][sYFieldName].ToString(), out tmpValue)))
                            {
                                SeriesInfo si = new SeriesInfo(type, ds.Tables[i], sXFieldName, sYFieldName)
                                {
                                    YUnit = UNIT_MARK,
                                    Group = "All"
                                };

                                si.IsBaseElapseCustomLabelAxis = this.IsBaseElapseCustomLabelAxis;

                                if (!string.IsNullOrEmpty(sXLabelFieldName))
                                {
                                    si.XLabelColumn = sXLabelFieldName;
                                }
                                if (!sXColumnSorted)
                                {
                                    si.XColumnSorted = false;
                                }
                                if (_isUseAdditionalTool)
                                {
                                    si = AdditionalSeriesInfo(si);

                                    if (!_drawAdditionalInfoWithStart)
                                    {
                                        for (int j = 0; j < si.AdditionalInfo.Count; j++)
                                        {
                                            si.AdditionalInfo[j].IsVisible = false;
                                        }
                                    }
                                }

                                _listSeriesInfo.Add(si);

                                SetColorByParameter(forceColorByParamList, si, ds.Tables[i].TableName);

                                if (_useTraceDataForMemroy)
                                {
                                    SeriesToolTipForMemory(si, ds.Tables[i]);
                                }
                            }
                        }

                        chart.DrawChart(_listSeriesInfo);
                    }
                }
                else
                {
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        int rowCount = ds.Tables[i].Rows.Count;
                        double tmpValue;

                        if (rowCount < 1 && !IS_REALTIME_CHART)
                        {
                            continue;
                        }

                        if (IS_REALTIME_CHART || (double.TryParse(ds.Tables[i].Rows[0][sYFieldName].ToString(), out tmpValue) &&
                            double.TryParse(ds.Tables[i].Rows[rowCount - 1][sYFieldName].ToString(), out tmpValue)))
                        {
                            SeriesInfo si = new SeriesInfo(type, seriesName, ds.Tables[i], sXFieldName, sYFieldName)
                            {
                                Group = "All",
                                YUnit = UNIT_MARK
                            };

                            if (!string.IsNullOrEmpty(sXLabelFieldName))
                            {
                                si.XLabelColumn = sXLabelFieldName;
                            }
                            if (!sXColumnSorted)
                            {
                                si.XColumnSorted = false;
                            }
                            if (_isUseAdditionalTool)
                            {
                                si = AdditionalSeriesInfo(si);
                            }

                            _listSeriesInfo.Add(si);

                            SetColorByParameter(forceColorByParamList, si, ds.Tables[i].TableName);

                            if (_useTraceDataForMemroy)
                            {
                                SeriesToolTipForMemory(si, ds.Tables[i]);
                            }
                        }
                    }

                    chart.DrawChart(_listSeriesInfo);
                }

                if (GetChartDataSet != null)
                {
                    GetChartDataSet(ds);
                }
                
                _xAxisMinOffset = bcht_UnitedChart.Chart.Axes.Bottom.MinimumOffset;
                _xAxisMaxOffset = bcht_UnitedChart.Chart.Axes.Bottom.MaximumOffset;
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"DrawUTChart Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        public void DrawBoxPlotChart(DataSet ds, string sYFieldName)
        {
            this.DrawBoxPlotChart(ds, sYFieldName, true);
        }

        public void DrawBoxPlotChart(DataSet ds, string sYFieldName, bool buttonVisible)
        {
            InitializeChart();

            if (buttonVisible)
            {
                if (!bapnl_Button.Visible && bbtnl_UnitedChart.Items.Count < 1)
                {
                    bapnl_Button.Visible = true;

                    bbtnl_UnitedChart.Items.Clear();
                    //bbtnl_UnitedChart.Items.Add(Definition.BUTTON_KEY_CHART_ZOOM_IN);
                    //bbtnl_UnitedChart.Items.Add(Definition.BUTTON_KEY_CHART_SNAP_SHOT);
                    bbtnl_UnitedChart.Items.Add(Definition.BUTTON_KEY_CHART_LEGEND_VISIBLITY);
                    bbtnl_UnitedChart.Items.Add(Definition.BUTTON_KEY_CHART_CHANGE_LEGEND_LOCATION);
                    bbtnl_UnitedChart.Items.Add(Definition.BUTTON_KEY_CHART_LEGEND_ALL_CHECK);
                    bbtnl_UnitedChart.Items.Add(Definition.BUTTON_KEY_CHART_COPY_CHART);
                    bbtnl_UnitedChart.Show();
                }
            }

            _listSeriesInfo = new List<SeriesInfo>();

            for (int i = 0; i < ds.Tables.Count; i++)
            {
                SeriesInfo si = new SeriesInfo(typeof(Box), ds.Tables[i], sYFieldName);
                //si.IsVisibleToolTip = false;
                _listSeriesInfo.Add(si);
            }

            DrawChart(_listSeriesInfo);

            for (int i = 0; i < _listSeriesInfo.Count; i++)
            {
                Box box = (Box)_listSeriesInfo[i].Series;

                double[] dAllValues = CommonUtility.ConvertDataColumnIntoDoubleArray(ds.Tables[i], sYFieldName);

                double median = PeakPerformance.Statistics.Algorithm.Stat.StStat.median(dAllValues);
                double[] quantile = PeakPerformance.Statistics.Algorithm.Stat.StStat.Quantile(dAllValues);
                double max = PeakPerformance.Statistics.Algorithm.Stat.StStat.max(dAllValues);
                double min = PeakPerformance.Statistics.Algorithm.Stat.StStat.min(dAllValues);

                box.UseCustomValues = true;
                box.Median = median;
                box.Quartile1 = quantile[0];
                box.Quartile3 = quantile[2];
                box.AdjacentPoint1 = min;
                box.AdjacentPoint3 = max;
                box.InnerFence1 = median;
                box.InnerFence3 = median;
                box.OuterFence1 = median;
                box.OuterFence3 = median;

                box.Add(dAllValues);

                box.Position = i;
                box.Box.HorizSize = 10;

                box.ExtrOut.Style = PointerStyles.Star;
                box.ExtrOut.Visible = false;
                box.Marks.Symbol.Shadow.Height = 1;
                box.Marks.Symbol.Shadow.Visible = true;
                box.Marks.Symbol.Shadow.Width = 1;
                box.MedianPen.Style = System.Drawing.Drawing2D.DashStyle.Dot;
                box.MildOut.Style = PointerStyles.Circle;
                box.MildOut.Visible = false;
                box.Pointer.Draw3D = false;
                box.Pointer.Style = PointerStyles.Rectangle;

                ////MakeTooltip
                //SeriesToolTip sttData = new SeriesToolTip();
                //SeriesToolTipOneRowInfo stMin = new SeriesToolTipOneRowInfo("Min", min.ToString());
                //sttData.Add(stMin);
                //SeriesToolTipOneRowInfo stMax = new SeriesToolTipOneRowInfo("Max", max.ToString());
                //sttData.Add(stMax);
                //SeriesToolTipOneRowInfo stMedian = new SeriesToolTipOneRowInfo("Median", median.ToString());
                //sttData.Add(stMedian);
                //SeriesToolTipOneRowInfo stQ1 = new SeriesToolTipOneRowInfo("Q1", quantile[0].ToString());
                //sttData.Add(stQ1);
                //SeriesToolTipOneRowInfo stQ2 = new SeriesToolTipOneRowInfo("Q3", quantile[2].ToString());
                //sttData.Add(stQ2);
                //ListSeriesInfo[i].ToolTipInfo = sttData;
            }

            bcht_UnitedChart.Chart.Axes.Bottom.Increment = 1;
            bcht_UnitedChart.Chart.Axes.Bottom.Automatic = true;
            bcht_UnitedChart.Chart.Axes.Bottom.SetMinMax(-1, _listSeriesInfo.Count);
            bcht_UnitedChart.Chart.Axes.Bottom.Visible = false;

            //if (ListSeriesInfo.Count < 6)
            //    UseCustomLegend = false;
            //else
            //    UseCustomLegend = true;

            //bcht_UnitedChart.LegendVisible = true;

            UseCustomLegend = false;
        }

        #region 안씀

        //private void SeriesToolTip(SeriesInfo si, DataTable dt)
        //{
        //    if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_LOTID) || dt.Columns.Contains(Definition.BLOB_FIELD_NAME_RECIPE) || dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_ALIAS)) return;

        //    SeriesToolTip sttData = new SeriesToolTip();

        //    for (int i = 0; i < _stt.Count; i++)
        //    {
        //        string sDTName = dt.TableName;
        //        string[] sData = sDTName.Split('^');
        //        SeriesToolTipOneRowInfo ORInfo = _stt[i];
        //        if (ORInfo.Label.Trim() == "Lot ID")
        //        {
        //            if (sData.Length == 5)
        //            {
        //                SeriesToolTipOneRowInfo newORInfo = new SeriesToolTipOneRowInfo(ORInfo.Label, sData[2]);
        //                sttData.Add(newORInfo);
        //            }
        //        }
        //        else if (ORInfo.Label.Trim() == "Recipe ID")
        //        {
        //            if (sData.Length == 5)
        //            {
        //                SeriesToolTipOneRowInfo newORInfo = new SeriesToolTipOneRowInfo(ORInfo.Label, sData[3]);
        //                sttData.Add(newORInfo);
        //            }

        //        }
        //        else if (ORInfo.Label.Trim() == "Param Alias")
        //        {
        //            if (sData.Length == 5)
        //            {
        //                SeriesToolTipOneRowInfo newORInfo = new SeriesToolTipOneRowInfo(ORInfo.Label, sData[4]);
        //                sttData.Add(newORInfo);
        //            }
        //        }
        //        else
        //        {
        //            sttData.Add(ORInfo);
        //        }
        //    }

        //    si.ToolTipInfo = sttData;
        //}

        #endregion 안씀

        //#MEMORY
        private void SeriesToolTipForMemory(SeriesInfo si, DataTable dt)
        {
            SeriesToolTip sttData = new SeriesToolTip();

            for (int i = 0; i < _stt.Count; i++)
            {
                string sDTName = dt.TableName;

                if (SLOT_TO_SLOT || _sChartStatus.Equals(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                    sDTName = sDTName.Substring(0, sDTName.LastIndexOf('^'));
                else if (STEP_TO_STEP || _sChartStatus.Equals(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                {
                    sDTName = sDTName.Substring(0, sDTName.LastIndexOf('^'));
                    sDTName = sDTName.Substring(0, sDTName.LastIndexOf('^'));
                }

                SeriesToolTipOneRowInfo oneRowInfo = _stt[i];
                if (oneRowInfo.Label.Trim() == MSGHandler.GetVariable(Definition.CHART_TOOL_TIP_LOT_ID))
                {
                    if (_traceTrxDataInfo.ContainsKey(sDTName))
                    {
                        SeriesToolTipOneRowInfo newORInfo = new SeriesToolTipOneRowInfo(oneRowInfo.Label, _traceTrxDataInfo[sDTName][Definition.BLOB_FIELD_NAME_LOTID]);
                        sttData.Add(newORInfo);
                    }
                    else
                        sttData.Add(oneRowInfo);
                }
                else if (oneRowInfo.Label.Trim() == MSGHandler.GetVariable(Definition.CHART_TOOL_TIP_RECIPE_ID))
                {
                    if (_traceTrxDataInfo.ContainsKey(sDTName))
                    {
                        SeriesToolTipOneRowInfo newORInfo = new SeriesToolTipOneRowInfo(oneRowInfo.Label, _traceTrxDataInfo[sDTName][Definition.BLOB_FIELD_NAME_RECIPE]);
                        sttData.Add(newORInfo);
                    }
                    else
                        sttData.Add(oneRowInfo);
                }
                else if (oneRowInfo.Label.Trim() == MSGHandler.GetVariable(Definition.CHART_TOOL_TIP_PARAM_NAME))
                {
                    if (_traceTrxDataInfo.ContainsKey(sDTName))
                    {
                        SeriesToolTipOneRowInfo newORInfo = new SeriesToolTipOneRowInfo(oneRowInfo.Label, _traceTrxDataInfo[sDTName][Definition.BLOB_FIELD_NAME_PARAM_ALIAS]);
                        sttData.Add(newORInfo);
                    }
                    else
                        sttData.Add(oneRowInfo);
                }
                else
                {
                    sttData.Add(oneRowInfo);
                }
            }

            si.ToolTipInfo = sttData;
        }

        private SeriesInfo AdditionalSeriesInfo(SeriesInfo si)
        {
            try
            {
                if(_initialization != null)
                {
                    //# 모든 Page의 Chart Additional을 XML Config로 변경  #//
                    List<AdditionalSeriesInfo> slAdditionalList = _initialization.InitializeAdditionalList(_parentPagekey, "Additional", sessionData);

                    si.AdditionalInfo.AddRange(slAdditionalList.ToArray());
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"AdditionalSeriesInfo Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }

            return si;
        }

        //2009.09.22.Sean  [enable change X axis]
        //9월초 code merge 중 chageXAxis용  dataset 할당 부분을 제거한 것 같습니다.
        //주석이 없어서 개발자에게 문의 후 처리했지만, 확신할 수 없는 부분이라 기록해 둡니다.
        //DrawUTChart 라는 부분에서 이 처리를 담당하는데 메서드를 전면 수정하면서 해당 코드가 제거되었습니다. 담당 개발자 기억에는 merge 중 제거한 것 같다고 합니다.
        //DrawUTChart overloading method 중 Summary Data View에서만 사용하는 method가 있는데, 여기에서는 이전에도 changeXAxis 부분이 처리되지 않았습니다.
        //이번에 수정하면서 이 부분에서 changeXAxis가 가능하게 코드 추가했습니다.
        //changeXAxis 관련 코드가 제거된 코드는 9월 2일자 코드입니다.(수정자 배경수)
        //이후 문제가 발생하면 이 부분 변경 내역부터 다시 trace 하기 바랍니다.

        /// <summary>
        /// 차트를 그린다.
        /// </summary>
        /// <param name="chart">그릴려는 차트</param>
        /// <param name="type">시리즈 타입</param>
        /// <param name="ds">뿌려줄 데이타</param>
        /// <param name="seriesName">사용하고자하는 이름</param>
        /// <param name="sXFieldName">X축으로 사용할 데이터 칼럼명</param>
        /// <param name="sYFieldName">Y축으로 사용할 데이터 칼럼명</param>
        /// <param name="chartForm">BISTel.eFDC.Common.ChartForm</param>
        /// <param name="sXColumnSorted">XColumnData 정렬 여부</param>
        public void DrawUTChart(BTChartUC chart, Type type, DataSet ds, string seriesName, string sXFieldName, string sYFieldName, ChartForm chartForm, bool sXColumnSorted)
        {
            try
            {
                InitializeChart();

                //[enable change X axis]
                _dsChangeXAxis = ds;

                DataSet dsReconstruction = new DataSet();
                if (chartForm == ChartForm.Lot_To_Lot)
                {
                    _isOriginalData = false;
                    bcht_UnitedChart.ClearChart();
                    bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "dd HH:mm:ss";

                    DataTable dtLot = null;
                    List<string> lotList = new List<string>();

                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        for (int j = 0; j < ds.Tables[i].Rows.Count; j++)
                        {
                            string lotID = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                            string recipe = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                            string parameter = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                            //string Slot = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                            //string Step = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_STEP].ToString();

                            if (!lotList.Contains(lotID))
                            {
                                lotList.Add(lotID);
                                if (dtLot != null)
                                    dsReconstruction.Tables.Add(dtLot);

                                dtLot = ds.Tables[0].Clone();

                                dtLot.TableName = lotID + "^" + recipe + "^" + parameter;

                                dtLot.ImportRow(ds.Tables[i].Rows[j]);
                            }
                            else
                            {
                                if (dtLot != null) dtLot.ImportRow(ds.Tables[i].Rows[j]);
                            }
                        }
                        lotList.Clear();
                    }

                    if (dtLot != null) dsReconstruction.Tables.Add(dtLot);

                    _dsLot = new DataSet();
                    _dsLot.Merge(dsReconstruction);
                    int tableCount = _dsLot.Tables.Count;
                    for (int i = 0; i < tableCount; i++)
                    {
                        _dsLot.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));

                        DateTime dtStart = new DateTime();
                        DateTime dtTemp = new DateTime();
                        dtStart = (DateTime)_dsLot.Tables[i].Rows[0][Definition.CONDITION_KEY_TIME];

                        int rowCount = _dsLot.Tables[i].Rows.Count;
                        for (int j = 0; j < rowCount; j++)
                        {
                            dtTemp = (DateTime)_dsLot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];

                            if (dtStart > dtTemp)
                                dtStart = dtTemp;
                        }
                        for (int j = 0; j < rowCount; j++)
                        {
                            DateTime dtNew = new DateTime();
                            DateTime dtFirst = new DateTime();
                            DateTime dtSecond = new DateTime();

                            dtFirst = dtStart;
                            dtSecond = (DateTime)_dsLot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
                            dtNew = dtSecond.AddTicks(-(dtFirst.Ticks));

                            dtNew = dtNew.AddYears(2007);

                            _dsLot.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = dtNew;
                        }
                    }

                    DrawUTChart(chart, type, _dsLot, seriesName, Definition.BLOB_FIELD_NAME_TIME_LOT, sYFieldName, sXColumnSorted);
                }
                else if (chartForm == ChartForm.Slot_To_Slot)
                {
                    _isOriginalData = false;
                    bcht_UnitedChart.ClearChart();

                    bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "dd HH:mm:ss";

                    DataTable dtSlot = null;
                    List<string> lotList = new List<string>();

                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        for (int j = 0; j < ds.Tables[i].Rows.Count; j++)
                        {
                            string lotID = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                            string Recipe = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                            string Parameter = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                            string Slot = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                            //string Step = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_STEP].ToString();

                            if (!lotList.Contains(Slot))
                            {
                                lotList.Add(Slot);
                                if (dtSlot != null)
                                    dsReconstruction.Tables.Add(dtSlot);

                                dtSlot = ds.Tables[0].Clone();

                                if (Slot == "")
                                    dtSlot.TableName = lotID + "^" + Recipe + "^" + Parameter + "^NULL";
                                else
                                    dtSlot.TableName = lotID + "^" + Recipe + "^" + Parameter + "^" + Slot;

                                dtSlot.ImportRow(ds.Tables[i].Rows[j]);
                            }
                            else
                            {
                                if (dtSlot != null) dtSlot.ImportRow(ds.Tables[i].Rows[j]);
                            }
                        }
                        lotList.Clear();
                    }

                    if (dtSlot != null) dsReconstruction.Tables.Add(dtSlot);

                    _dsSlot = new DataSet();
                    _dsSlot.Merge(dsReconstruction);
                    int tableCount = _dsSlot.Tables.Count;
                    for (int i = 0; i < tableCount; i++)
                    {
                        _dsSlot.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));

                        DateTime dtStart = new DateTime();
                        DateTime dtTemp = new DateTime();
                        dtStart = (DateTime)_dsSlot.Tables[i].Rows[0][Definition.CONDITION_KEY_TIME];

                        int rowCount = _dsSlot.Tables[i].Rows.Count;
                        for (int j = 0; j < rowCount; j++)
                        {
                            dtTemp = (DateTime)_dsSlot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];

                            if (dtStart > dtTemp)
                                dtStart = dtTemp;
                        }

                        for (int j = 0; j < rowCount; j++)
                        {
                            DateTime dtNew = new DateTime();
                            DateTime dtFirst = new DateTime();
                            DateTime dtSecond = new DateTime();

                            dtFirst = dtStart;
                            dtSecond = (DateTime)_dsSlot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
                            dtNew = dtSecond.AddTicks(-(dtFirst.Ticks));

                            dtNew = dtNew.AddYears(2007);

                            _dsSlot.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = dtNew;
                        }
                    }
                    DrawUTChart(chart, type, _dsSlot, seriesName, Definition.BLOB_FIELD_NAME_TIME_LOT, sYFieldName, sXColumnSorted);
                }
                else if (chartForm == ChartForm.Step_To_Step)
                {
                }
                else if (chartForm == ChartForm.Expand)
                {
                    _isOriginalData = true;
                    _sChartStatus = Definition.BUTTON_KEY_CHART_INITIALIZE;
                    DrawUTChart(chart, type, ds, seriesName, sXFieldName, sYFieldName, sXColumnSorted);
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"DrawUTChart Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        public void DrawUTChartForMemory(BTChartUC chart, Type type, DataSet ds, TraceTrxDataInfo traceTrxDataInfo, string seriesName, string sXFieldName, string sYFieldName, ChartForm chartForm)
        {
            _useTraceDataForMemroy = true;
            _traceTrxDataInfo = traceTrxDataInfo;
            DrawUTChart(chart, type, ds, seriesName, sXFieldName, sYFieldName, chartForm);
        }

        /// <summary>
        /// 차트를 그린다.
        /// </summary>
        /// <param name="chart">그릴려는 차트</param>
        /// <param name="type">시리즈 타입</param>
        /// <param name="ds">뿌려줄 데이타</param>
        /// <param name="seriesName">사용하고자하는 이름</param>
        /// <param name="sXFieldName">X축으로 사용할 데이터 칼럼명</param>
        /// <param name="sYFieldName">Y축으로 사용할 데이터 칼럼명</param>
        /// <param name="chartForm">BISTel.eFDC.Common.ChartForm</param>
        /// FDC-3645 Draw
        public void DrawUTChart(BTChartUC chart, Type type, DataSet ds, string seriesName, string sXFieldName, string sYFieldName, ChartForm chartForm)
        {
            DrawUTChart(chart, type, ds, seriesName, sXFieldName, sYFieldName, "", chartForm);
        }

        public void DrawUTChart(BTChartUC chart, Type type, DataSet ds, string seriesName, string sXFieldName, string sYFieldName, string sXLabelFieldName, ChartForm chartForm)
        {
            bool bShowMsg = false;

            try
            {
                InitializeChart();

                //[enable change X axis]
                _dsChangeXAxis = ds;

                IsBaseElapseCustomLabelAxis = false;

                //DataSet ds_Reconstruction = new DataSet();
                if (chartForm == ChartForm.Lot_To_Lot)
                {
                    if (!IS_REALTIME_CHART && !_bShowLoadingMsg)
                    {
                        //MsgShow("LOADING DATA");
                        EESProgressBar.ShowProgress(this, "DRAWING CHART", false);
                        bShowMsg = true;
                    }

                    _dsTmp = ds;

                    // FDC-2253
                    //======================================================================
                    if (sXFieldName.Equals(Definition.BLOB_FIELD_NAME_TIME))
                        sXFieldName = Definition.BLOB_FIELD_NAME_TIME_LOT;
                    else if (sXFieldName.Equals(Definition.BLOB_FIELD_NAME_COUNT))
                        sXFieldName = Definition.BLOB_FIELD_NAME_COUNT_LOT;

                    IsBaseElapseCustomLabelAxis = true;

                    this.DrawUTChart_LotToLot(chart, type, ds, seriesName, sYFieldName);
                    //======================================================================

                    if (this._isSubstrateBase)
                    {
                        for (int i = 0; i < _dsChartSeriesData.Tables.Count; i++)
                        {
                            Series s = this.GetSeriesByName(_dsChartSeriesData.Tables[i].TableName);

                            DataRow[] dr = _dsChartSeriesData.Tables[i].Select(String.Format("STEP_SUM_SECTION = '{0}'", "Y"), "time asc");

                            for (int iRow = 1; iRow <= dr.Length; iRow++)
                            {
                                DateTime stepSectionTime = (DateTime)dr[iRow - 1][Definition.BLOB_FIELD_NAME_TIME_LOT];

                                if (iRow % 2 == 1)
                                {
                                    this.DrawStepSumSectionline(stepSectionTime, double.NaN, Color.Blue, _dsChartSeriesData.Tables[i].TableName, "time");
                                }
                                else
                                {
                                    this.DrawStepSumSectionline(stepSectionTime, double.NaN, Color.Red, _dsChartSeriesData.Tables[i].TableName, "time");
                                }
                            }
                        }
                    }

                    _dsTmp = ds;
                }
                else if (chartForm == ChartForm.Slot_To_Slot)
                {
                    string sSlotColumn = "";

                    if (_isSlotToSlotButton)
                    {
                        DialogResult result = MessageBox.Show(@"What is SortColumn? SLOT_ID(YES) SUBSTRATE_ID(NO)", @"SLOT TO SLOT", MessageBoxButtons.YesNo);

                        if (result == DialogResult.Yes)
                        {
                            sSlotColumn = Definition.BLOB_FIELD_NAME_SLOT;
                            _slotColumn = Definition.BLOB_FIELD_NAME_SLOT;
                        }
                        if (result == DialogResult.No)
                        {
                            sSlotColumn = Definition.BLOB_FIELD_NAME_SUBSTRATEID;
                            _slotColumn = Definition.BLOB_FIELD_NAME_SUBSTRATEID;
                        }

                        _isSlotToSlotButton = false;
                    }
                    else
                    {
                        string NODE_PATH = "/Settings/page/PageConfig/Item";
                        string chart_type_keep = _initialization.GetConfigurationValue(Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC, NODE_PATH, Definition.CONFIG_KEY_LOT_HISTORY_CHART_TYPE_KEEP);

                        if (chart_type_keep.Contains("Y") && !_slotColumn.Equals(""))
                        {
                            sSlotColumn = _slotColumn;
                        }
                        else
                        {
                            sSlotColumn = Definition.BLOB_FIELD_NAME_SLOT;
                        }
                    }

                    if (!IS_REALTIME_CHART && !_bShowLoadingMsg)
                    {
                        //MsgShow("LOADING DATA");
                        EESProgressBar.ShowProgress(this, "DRAWING CHART", false);
                        bShowMsg = true;
                    }

                    _dsTmp = ds;//2016.01.15 dkshin chartTypeNmae add.

                    // FDC-2253
                    //=======================================================================
                    if (sXFieldName.ToUpper().Equals(ChartFDType.TIME.ToString()))
                        sXFieldName = Definition.BLOB_FIELD_NAME_TIME_SLOT;
                    else if (sXFieldName.ToUpper().Equals(ChartFDType.COUNT.ToString()))
                        sXFieldName = Definition.BLOB_FIELD_NAME_COUNT_SLOT;

                    IsBaseElapseCustomLabelAxis = true;
                    this.DrawUTChart_SlotToSlot(chart, type, ds, seriesName, sXFieldName, sYFieldName, sSlotColumn);
                    //=======================================================================

                    if (this._isSubstrateBase)
                    {
                        for (int i = 0; i < SlotData.Tables.Count; i++)
                        {
                            Series s = this.GetSeriesByName(SlotData.Tables[i].TableName);

                            DataRow[] dr = SlotData.Tables[i].Select(String.Format("STEP_SUM_SECTION = '{0}'", "Y"), "time asc");

                            for (int iRow = 1; iRow <= dr.Length; iRow++)
                            {
                                if (sXFieldName == Definition.BLOB_FIELD_NAME_COUNT_SLOT)
                                {
                                    double stepSectionTime = (double)dr[iRow - 1][sXFieldName];

                                    if (iRow % 2 == 1)
                                    {
                                        this.DrawStepSumSectionline(DateTime.Now, stepSectionTime, Color.Blue, SlotData.Tables[i].TableName, "count");
                                    }
                                    else
                                    {
                                        this.DrawStepSumSectionline(DateTime.Now, stepSectionTime, Color.Red, SlotData.Tables[i].TableName, "count");
                                    }
                                }
                                else
                                {
                                    DateTime stepSectionTime = (DateTime)dr[iRow - 1][sXFieldName];

                                    if (iRow % 2 == 1)
                                    {
                                        this.DrawStepSumSectionline(stepSectionTime, double.NaN, Color.Blue, SlotData.Tables[i].TableName, "time");
                                    }
                                    else
                                    {
                                        this.DrawStepSumSectionline(stepSectionTime, double.NaN, Color.Red, SlotData.Tables[i].TableName, "time");
                                    }
                                }
                            }
                        }
                    }

                    _dsTmp = ds;//2016.01.15 dkshin chartTypeNmae add.
                }
                else if (chartForm == ChartForm.Step_To_Step)
                {
                    //2016.01.15 dkshin chartTypeNmae add.
                    _dsTmp = ds;
                    this.Keep_Click_STEP_TO_STEP_Button();
                    //lot 선택시 차트 그려줄 수 있게 data복원??
                    _dsTmp = ds;
                }
                else if (chartForm == ChartForm.Expand)
                {
                    if (!IS_REALTIME_CHART && !_bShowLoadingMsg)
                    {
                        EESProgressBar.ShowProgress(this, "DRAWING CHART", false);
                        //MsgShow("LOADING DATA");
                        bShowMsg = true;
                    }

                    _isOriginalData = true;
                    _dsChartSeriesData = ds;
                    _sChartStatus = Definition.BUTTON_KEY_CHART_INITIALIZE;
                    bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "MM-dd HH:mm:ss";

                    DrawUTChart(chart, type, ds, seriesName, sXFieldName, sYFieldName, sXLabelFieldName, true);

                    if (this._isSubstrateBase)
                    {
                        for (int i = 0; i < ds.Tables.Count; i++)
                        {
                            Series s = this.GetSeriesByName(ds.Tables[i].TableName);

                            DataRow[] dr = ds.Tables[i].Select(String.Format("STEP_SUM_SECTION = '{0}'", "Y"), "time asc");

                            for (int iRow = 1; iRow <= dr.Length; iRow++)
                            {
                                DateTime stepSectionTime = (DateTime)dr[iRow - 1]["time"];

                                if (iRow % 2 == 1)
                                {
                                    this.DrawStepSumSectionline(stepSectionTime, double.NaN, Color.Blue, ds.Tables[i].TableName, "time");
                                }
                                else
                                {
                                    this.DrawStepSumSectionline(stepSectionTime, double.NaN, Color.Red, ds.Tables[i].TableName, "time");
                                }
                            }
                        }
                    }
                }

                _xAxisMinOffset = bcht_UnitedChart.Chart.Axes.Bottom.MinimumOffset;
                _xAxisMaxOffset = bcht_UnitedChart.Chart.Axes.Bottom.MaximumOffset;
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"DrawUTChart Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
            finally
            {
                if (bShowMsg)
                {
                    EESProgressBar.CloseProgress(this);
                    CommonUtility.FormActivate(this);
                }
            }
        }

        private void DrawUTChart_LotToLot(BTChartUC chart, Type type, DataSet ds, string seriesName, string sYFieldName)
        {
            System.Diagnostics.Debug.WriteLine(@"1 : " + DateTime.Now);

            _isOriginalData = false;
            bcht_UnitedChart.ClearChart();
            bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "dd HH:mm:ss";

            DataSet dsLot = ReorganizeLot(ds);

            _dsChartSeriesData = dsLot;
            _sChartStatus = Definition.BUTTON_KEY_CHART_LOT_TO_LOT;
            DrawUTChart(chart, type, dsLot, seriesName, Definition.BLOB_FIELD_NAME_TIME_LOT, sYFieldName, true);
            bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "HH:mm:ss";

            if (GetCurrentSeriesList != null)
            {
                ArrayList alSeriesList = new ArrayList();
                foreach (Series series in bcht_UnitedChart.GetAllSeries())
                {
                    string seriesTitle = series.Title;
                    if (seriesTitle.Contains("^") && !alSeriesList.Contains(seriesTitle))
                        alSeriesList.Add(seriesTitle);
                }

                GetCurrentSeriesList(alSeriesList);
            }
        }

        private void DrawUTChart_SlotToSlot(BTChartUC chart, Type type, DataSet ds, string seriesName, string sXFieldName, string sYFieldName, string sSlotColumn)
        {
            _isOriginalData = false;
            bcht_UnitedChart.ClearChart();
            //bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "dd HH:mm:ss";

            _dsSlot = ReorganizeSlot(ds, sSlotColumn);

            _dsChartSeriesData = _dsSlot;
            _sChartStatus = Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT;
            DrawUTChart(chart, type, _dsSlot, seriesName, sXFieldName, sYFieldName, true);

            bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "HH:mm:ss";

            if (GetCurrentSeriesList != null)
            {
                ArrayList alSeriesList = new ArrayList();
                foreach (Series series in bcht_UnitedChart.GetAllSeries())
                {
                    string seriesTitle = series.Title;
                    if (seriesTitle.Contains("^") && !alSeriesList.Contains(seriesTitle))
                        alSeriesList.Add(seriesTitle);
                }

                GetCurrentSeriesList(alSeriesList);
            }
        }

        public List<SortedList<string, long>> DrawUTChart_SlotToSlotWithStepAlign(BTChartUC chart, Type type, DataSet ds, string seriesName, string sXFieldName, string sYFieldName)
        {
            bool bShowMsg = false;

            List<SortedList<string, long>> lstStepStartTime = new List<SortedList<string, long>>();

            try
            {
                //[enable change X axis]
                _dsChangeXAxis = ds;

                string sSlotColumn = "";

                if (_isSlotToSlotButton)
                {
                    DialogResult result = MessageBox.Show(@"What is SortColumn? SLOT_ID(YES) SUBSTRATE_ID(NO)", @"SLOT TO SLOT", MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                        sSlotColumn = Definition.BLOB_FIELD_NAME_SLOT;
                    if (result == DialogResult.No)
                        sSlotColumn = Definition.BLOB_FIELD_NAME_SUBSTRATEID;

                    _isSlotToSlotButton = false;
                }
                else
                    sSlotColumn = Definition.BLOB_FIELD_NAME_SLOT;

                if (!IS_REALTIME_CHART && !_bShowLoadingMsg)
                {
                    MsgShow("LOADING DATA");
                    bShowMsg = true;
                }

                //## Multi Step 일 때 Data 보정

                //#Checking Step Order
                List<string> lstStepOrder = new List<string>();

                DataTable dtStep = null;

                int iLotStepCount = 0;

                //최근 LOT 순서로 Check
                for (int i = ds.Tables.Count - 1; -1 < i; i--)
                {
                    DataTable dt = ds.Tables[i];

                    dtStep = dt.DefaultView.ToTable(true, Definition.BLOB_FIELD_NAME_STEP);

                    iLotStepCount = dtStep.Rows.Count;

                    for (int r = 0; r < iLotStepCount; r++)
                    {
                        DataRow dr = dtStep.Rows[r];

                        if (lstStepOrder.Contains(dr[0].ToString()))
                        {
                            //Step 진행 순서가 같은지 확인, 같지 않으면 끝냄
                            if (lstStepOrder.IndexOf(dr[0].ToString()).Equals(r))
                                continue;
                            else
                            {
                                if (bShowMsg) this.MsgClose();
                                MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("FDC_ERROR_MULTI_STEP_STEP_SEQUENCE"));

                                return lstStepStartTime;
                            }
                        }
                        else
                        {
                            lstStepOrder.Add(dr[0].ToString());
                        }
                    }

                    dtStep.Clear();
                    dtStep.Dispose();
                    dtStep = null;
                }

                InitializeChart();

                //#Slot to Slot
                _isOriginalData = false;
                bcht_UnitedChart.ClearChart();
                bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "dd HH:mm:ss";

                _dsSlot = ReorganizeSlot(ds, sSlotColumn);

                int iCol_StdOrder = _dsSlot.Tables[0].Columns.IndexOf(sXFieldName);
                int iCol_XFieldName = 0;

                bool isCount = (sXFieldName.ToUpper().Equals(Definition.BLOB_FIELD_NAME_COUNT.ToUpper())) ? true : false;

                if (isCount)
                {
                    #region : FD TYPE - COUNT

                    iCol_XFieldName = _dsSlot.Tables[0].Columns.IndexOf(Definition.BLOB_FIELD_NAME_COUNT_SLOT);

                    long lglobalTime = long.Parse(_dsSlot.Tables[0].Rows[0][iCol_XFieldName].ToString());
                    lstStepStartTime.Add(new SortedList<string, long> { { lstStepOrder[0], lglobalTime } });

                    List<DataRow[]> lstTempDataRow = new List<DataRow[]>();

                    for (int i = 1; i < lstStepOrder.Count; i++)
                    {
                        long lTemp = 0;
                        long lStartStep = 0;

                        string step = lstStepOrder[i];

                        foreach (DataTable dtSlot in _dsSlot.Tables)
                        {
                            DataRow[] dr = dtSlot.Select(Definition.BLOB_FIELD_NAME_STEP + " = '" + step + "'");

                            if (dr.Length > 0)
                            {
                                lTemp = long.Parse(dr[0][iCol_XFieldName].ToString());

                                if (lStartStep < lTemp) lStartStep = lTemp;
                            }
                        }

                        lstTempDataRow.Clear();

                        lglobalTime = long.Parse(lStartStep.ToString());
                        lstStepStartTime.Add(new SortedList<string, long> { { step, lglobalTime } });
                    }

                    //#Draw Chart
                    _dsChartSeriesData = _dsSlot;
                    _sChartStatus = Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT;

                    DrawUTChart(chart, type, _dsSlot, seriesName, Definition.BLOB_FIELD_NAME_COUNT_SLOT, sYFieldName, true);

                    bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "HH:mm:ss";

                    if (GetCurrentSeriesList != null)
                    {
                        ArrayList alSeriesList = new ArrayList();
                        foreach (Series series in bcht_UnitedChart.GetAllSeries())
                        {
                            string seriesTitle = series.Title;
                            if (seriesTitle.Contains("^") && !alSeriesList.Contains(seriesTitle))
                                alSeriesList.Add(seriesTitle);
                        }

                        GetCurrentSeriesList(alSeriesList);
                    }

                    //Step 시작 시점에 Line을 추가하여 Step 구분을 명확히 한다.
                    foreach (SortedList<string, long> stepStartTime in lstStepStartTime)
                    {
                        this.AddColorLineOfVert(stepStartTime.Values[0], Color.Black);
                    }

                    #endregion : FD TYPE - COUNT
                }
                else
                {
                    #region : FD TYPE - TIME

                    //Step 시간 정렬 작업
                    iCol_XFieldName = _dsSlot.Tables[0].Columns.IndexOf(Definition.BLOB_FIELD_NAME_TIME_SLOT);

                    long lglobalTime = long.Parse(((DateTime)_dsSlot.Tables[0].Rows[0][iCol_XFieldName]).TimeOfDay.TotalMilliseconds.ToString());
                    lstStepStartTime.Add(new SortedList<string, long> { { lstStepOrder[0], lglobalTime } });

                    List<DataRow[]> lstTempDataRow = new List<DataRow[]>();

                    for (int i = 1; i < lstStepOrder.Count; i++)
                    {
                        DateTime dtTemp = DateTime.MinValue;
                        DateTime dtStartStep = DateTime.MinValue;

                        string step = lstStepOrder[i];

                        foreach (DataTable dtSlot in _dsSlot.Tables)
                        {
                            DataRow[] dr = dtSlot.Select(Definition.BLOB_FIELD_NAME_STEP + " = '" + step + "'");

                            if (dr.Length > 0)
                            {
                                dtTemp = (DateTime)dr[0][iCol_XFieldName];

                                if (dtStartStep < dtTemp) dtStartStep = dtTemp;

                                dr = dtSlot.Select(string.Format("{0} >= '{1}' OR {0} >= '#{1}#'", Definition.BLOB_FIELD_NAME_TIME, (DateTime)dr[0][iCol_StdOrder]));

                                lstTempDataRow.Add(dr);
                            }
                        }

                        foreach (DataRow[] drs in lstTempDataRow)
                        {
                            dtTemp = (DateTime)drs[0][iCol_XFieldName];

                            if (dtStartStep.Equals(dtTemp))
                                continue;

                            TimeSpan tgap = dtStartStep - dtTemp;

                            foreach (DataRow dr in drs)
                            {
                                dr[iCol_XFieldName] = ((DateTime)dr[iCol_XFieldName]).Add(tgap);
                            }
                        }

                        lstTempDataRow.Clear();

                        lglobalTime = long.Parse(dtStartStep.TimeOfDay.TotalMilliseconds.ToString());
                        lstStepStartTime.Add(new SortedList<string, long> { { step, lglobalTime } });
                    }

                    //#Draw Chart
                    _dsChartSeriesData = _dsSlot;
                    _sChartStatus = Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT;

                    DrawUTChart(chart, type, _dsSlot, seriesName, Definition.BLOB_FIELD_NAME_TIME_SLOT, sYFieldName, true);

                    bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "HH:mm:ss";

                    if (GetCurrentSeriesList != null)
                    {
                        ArrayList alSeriesList = new ArrayList();
                        foreach (Series series in bcht_UnitedChart.GetAllSeries())
                        {
                            string seriesTitle = series.Title;
                            if (seriesTitle.Contains("^") && !alSeriesList.Contains(seriesTitle))
                                alSeriesList.Add(seriesTitle);
                        }

                        GetCurrentSeriesList(alSeriesList);
                    }

                    //Step 시작 시점에 Line을 추가하여 Step 구분을 명확히 한다.
                    foreach (SortedList<string, long> stepStartTime in lstStepStartTime)
                    {
                        DateTime dtTime = new DateTime();
                        dtTime = dtTime.AddTicks(stepStartTime.Values[0] * 10000);
                        dtTime = dtTime.AddYears(System.DateTime.Now.Year - 1);

                        this.AddColorLineOfVert(dtTime, Color.Black);
                    }

                    #endregion : FD TYPE - TIME
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"DrawUTChart Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
            finally
            {
                if (bShowMsg)
                {
                    MsgClose();
                }
            }

            return lstStepStartTime;
        }

        #region 안씀

        ///// <summary>
        ///// 차트를 그린다.
        ///// </summary>
        ///// <param name="chart">그릴려는 차트</param>
        ///// <param name="type">시리즈 타입</param>
        ///// <param name="ds">뿌려줄 데이타</param>
        ///// <param name="seriesName">사용하고자하는 이름</param>
        ///// <param name="sXFieldName">X축으로 사용할 데이터 칼럼명</param>
        ///// <param name="sYFieldName">Y축으로 사용할 데이터 칼럼명</param>
        ///// <param name="chartForm">BISTel.eFDC.Common.ChartForm</param>
        //public void DrawUTChart(BTChartUC chart, Type type, DataSet ds, string seriesName, string sXFieldName, string sYFieldName, ChartForm chartForm)
        //{
        //    try
        //    {
        //        ds_ChangeXAxis = ds;
        //        DataSet ds_Reconstruction = new DataSet();
        //        if (chartForm == ChartForm.Lot_To_Lot)
        //        {
        //            _IsOriginalData = false;
        //            bcht_UnitedChart.ClearChart();
        //            bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "dd HH:mm:ss";

        //            DataTable dt_Lot = null;
        //            List<string> lotList = new List<string>();

        //            for (int i = 0; i < ds.Tables.Count; i++)
        //            {
        //                for (int j = 0; j < ds.Tables[i].Rows.Count; j++)
        //                {
        //                    string lotID = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_LOTID].ToString();
        //                    string Recipe = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
        //                    string Parameter = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
        //                    string Slot = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_SLOT].ToString();
        //                    string Step = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_STEP].ToString();

        //                    if (!lotList.Contains(lotID))
        //                    {
        //                        lotList.Add(lotID);
        //                        if (dt_Lot != null)
        //                        {
        //                            if (!ds_Reconstruction.Tables.Contains(dt_Lot.TableName))
        //                                ds_Reconstruction.Tables.Add(dt_Lot);
        //                        }
        //                        dt_Lot = new DataTable(lotID);
        //                        dt_Lot = ds.Tables[0].Clone();

        //                        dt_Lot.TableName = lotID + "^" + Recipe + "^" + Parameter;

        //                        dt_Lot.ImportRow(ds.Tables[i].Rows[j]);

        //                    }
        //                    else
        //                    {
        //                        dt_Lot.ImportRow(ds.Tables[i].Rows[j]);
        //                    }

        //                }
        //                lotList.Clear();

        //            }
        //            if (!ds_Reconstruction.Tables.Contains(dt_Lot.TableName))
        //                ds_Reconstruction.Tables.Add(dt_Lot);

        //            ds_Lot = new DataSet();
        //            ds_Lot.Merge(ds_Reconstruction);
        //            int TableCount = ds_Lot.Tables.Count;
        //            for (int i = 0; i < TableCount; i++)
        //            {
        //                ds_Lot.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));

        //                DateTime dt_Start = new DateTime();
        //                DateTime dt_Temp = new DateTime();
        //                dt_Start = (DateTime)ds_Lot.Tables[i].Rows[0][Definition.CONDITION_KEY_TIME];

        //                int RowCount = ds_Lot.Tables[i].Rows.Count;
        //                for (int j = 0; j < RowCount; j++)
        //                {
        //                    dt_Temp = (DateTime)ds_Lot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];

        //                    if (dt_Start > dt_Temp)
        //                    {
        //                        dt_Start = dt_Temp;
        //                    }

        //                }
        //                for (int j = 0; j < RowCount; j++)
        //                {
        //                    DateTime dt_New = new DateTime();
        //                    DateTime dt_First = new DateTime();
        //                    DateTime dt_Second = new DateTime();

        //                    dt_First = dt_Start;
        //                    dt_Second = (DateTime)ds_Lot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
        //                    dt_New = dt_Second.AddTicks(-(dt_First.Ticks));

        //                    dt_New = dt_New.AddYears(2007);

        //                    ds_Lot.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = dt_New;

        //                }
        //            }
        //            ds_ChartSeriesData = ds_Lot;
        //            sChartStatus = Definition.BUTTON_KEY_CHART_LOT_TO_LOT;
        //            DrawUTChart(chart, type, ds_Lot, seriesName, Definition.BLOB_FIELD_NAME_TIME_LOT, sYFieldName, true);
        //        }
        //        else if (chartForm == ChartForm.Slot_To_Slot)
        //        {
        //            _IsOriginalData = false;
        //            bcht_UnitedChart.ClearChart();
        //            bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "dd HH:mm:ss";

        //            DataTable dt_Slot = null;
        //            List<string> lotList = new List<string>();

        //            for (int i = 0; i < ds.Tables.Count; i++)
        //            {
        //                for (int j = 0; j < ds.Tables[i].Rows.Count; j++)
        //                {
        //                    string lotID = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_LOTID].ToString();
        //                    string Recipe = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
        //                    string Parameter = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
        //                    string Slot = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_SLOT].ToString();
        //                    string Step = ds.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_STEP].ToString();

        //                    if (!lotList.Contains(Slot))
        //                    {
        //                        lotList.Add(Slot);
        //                        if (dt_Slot != null)
        //                        {
        //                            if (!ds_Reconstruction.Tables.Contains(dt_Slot.TableName))
        //                                ds_Reconstruction.Tables.Add(dt_Slot);
        //                        }
        //                        dt_Slot = new DataTable(Slot);
        //                        dt_Slot = ds.Tables[0].Clone();
        //                        if (Slot == "")
        //                        {
        //                            dt_Slot.TableName = lotID + "^" + Recipe + "^" + Parameter + "^NULL";
        //                        }
        //                        else
        //                        {
        //                            dt_Slot.TableName = lotID + "^" + Recipe + "^" + Parameter + "^" + Slot;
        //                        }
        //                        dt_Slot.ImportRow(ds.Tables[i].Rows[j]);
        //                    }
        //                    else
        //                    {
        //                        dt_Slot.ImportRow(ds.Tables[i].Rows[j]);
        //                    }

        //                }
        //                lotList.Clear();

        //            }
        //            if (!ds_Reconstruction.Tables.Contains(dt_Slot.TableName))
        //                ds_Reconstruction.Tables.Add(dt_Slot);

        //            ds_Slot = new DataSet();
        //            ds_Slot.Merge(ds_Reconstruction);
        //            int TableCount = ds_Slot.Tables.Count;
        //            for (int i = 0; i < TableCount; i++)
        //            {
        //                ds_Slot.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));

        //                DateTime dt_Start = new DateTime();
        //                DateTime dt_Temp = new DateTime();
        //                dt_Start = (DateTime)ds_Slot.Tables[i].Rows[0][Definition.CONDITION_KEY_TIME];

        //                int RowCount = ds_Slot.Tables[i].Rows.Count;
        //                for (int j = 0; j < RowCount; j++)
        //                {
        //                    dt_Temp = (DateTime)ds_Slot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];

        //                    if (dt_Start > dt_Temp)
        //                    {
        //                        dt_Start = dt_Temp;
        //                    }
        //                }

        //                for (int j = 0; j < RowCount; j++)
        //                {
        //                    DateTime dt_New = new DateTime();
        //                    DateTime dt_First = new DateTime();
        //                    DateTime dt_Second = new DateTime();

        //                    dt_First = dt_Start;
        //                    dt_Second = (DateTime)ds_Slot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
        //                    dt_New = dt_Second.AddTicks(-(dt_First.Ticks));

        //                    dt_New = dt_New.AddYears(2007);

        //                    ds_Slot.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = dt_New;
        //                }
        //            }
        //            ds_ChartSeriesData = ds_Slot;
        //            sChartStatus = Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT;
        //            DrawUTChart(chart, type, ds_Slot, seriesName, Definition.BLOB_FIELD_NAME_TIME_LOT, sYFieldName, true);
        //        }
        //        else if (chartForm == ChartForm.Step_To_Step)
        //        {
        //        }
        //        else if (chartForm == ChartForm.Expand)
        //        {
        //            _IsOriginalData = true;
        //            ds_ChartSeriesData = ds;
        //            sChartStatus = Definition.BUTTON_KEY_CHART_INITAILIZE;
        //            //bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "MM-dd HH:mm:ss";
        //            DrawUTChart(chart, type, ds, seriesName, sXFieldName, sYFieldName, true);
        //        }
        //    }
        //    catch (Exception exec)
        //    {
        //        System.Console.WriteLine("DrawUTChart Exception");
        //        LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
        //    }
        //}

        //public void DrawDefaultPolarZone()
        //{
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        dt.TableName = "PolorZone";

        //        dt.Columns.Add(Definition.CHART_KEY_X_COLUMNS);
        //        dt.Columns.Add(Definition.CHART_KEY_Y_COLUMNS);

        //        dt.Rows.Add(0, 0);

        //        SeriesInfo si = new SeriesInfo(typeof(Steema.TeeChart.Styles.Polar), dt, Definition.CHART_KEY_X_COLUMNS, Definition.CHART_KEY_Y_COLUMNS);
        //        DefaultPolor = (Steema.TeeChart.Styles.Polar)bcht_UnitedChart.AddSeries(si);

        //        DefaultPolor.BeforeDrawValues += new Steema.TeeChart.PaintChartEventHandler(DefaultPolor_BeforeDrawValues);
        //    }
        //    catch (Exception exec)
        //    {
        //        System.Console.WriteLine("DrawDefaultPolarZone Exception");
        //        LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
        //    }
        //}
        //void DefaultPolor_BeforeDrawValues(object sender, Steema.TeeChart.Drawing.Graphics3D g)
        //{
        //    try
        //    {
        //        g.Brush.Color = Color.Green;
        //        _defaultPolor.DrawZone(0, 20, bcht_UnitedChart.Chart.Aspect.Width3D);
        //        g.Brush.Color = Color.Yellow;
        //        _defaultPolor.DrawZone(20, 50, bcht_UnitedChart.Chart.Aspect.Width3D);
        //        g.Brush.Color = Color.Red;
        //        _defaultPolor.DrawZone(50, 100, bcht_UnitedChart.Chart.Aspect.Width3D);
        //    }
        //    catch (Exception exec)
        //    {
        //        System.Console.WriteLine("DefaultPolor_BeforeDrawValues Exception");
        //        LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
        //    }
        //}

        #endregion 안씀

        /// <summary>
        /// Chart Clear
        /// </summary>
        public void Clear()
        {
            try
            {
                IsXAxisAligned = false;
                _isSettlingColorLine = false;

                if (_movePosition != null)
                {
                    _movePosition.Dispose();
                    _movePosition = null;
                    _movePosition = new LinkedList();
                }

                bcht_UnitedChart.IsKeepToolTip = false;
                bcht_UnitedChart.Chart.Zoom.Undo();
                bcht_UnitedChart.ClearChart();
                bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "MM-dd HH:mm:ss";
                bcht_UnitedChart.LegendPosition = Steema.TeeChart.LegendAlignments.Bottom;
                _bRegular = false;
                bcht_UnitedChart.SetXAxisRegularInterval(_bRegular);
                _isSeriesAllCheck = true;
                bcht_UnitedChart.SetSeriesAllCheck(_isSeriesAllCheck);
                if (_isRealTime)
                {
                    bcht_UnitedChart.RealTimeEnd();
                    _isRealTime = !_isRealTime;
                }
                //bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = true;

                #region ---- 처리 불가..

                _dsChartSeriesData = null;

                //MemoryTool.DataTableRelease(ref _dtConfigurableTable);

                //MemoryTool.DataSetRelease(ref _dsTotal);
                //MemoryTool.DataSetRelease(ref _dsTmp);
                //MemoryTool.DataSetRelease(ref _dsSpec);
                //MemoryTool.DataSetRelease(ref _dsChangeXAxis);
                //MemoryTool.DataSetRelease(ref _dsChartSeriesData);
                //MemoryTool.DataSetRelease(ref _dsExport);
                //MemoryTool.DataSetRelease(ref _dsSlot);
                //MemoryTool.DataSetRelease(ref _dsLot);
                //MemoryTool.DataSetRelease(ref _dsStep);

                //MemoryTool.DataTableRelease(ref dt_SeriesGroup);

                #endregion ---- 처리 불가..

                DisableTooltipAddComment();
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"Chart Clear Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        /// <summary>
        /// 수평 Color Band
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <param name="minColor"></param>
        /// <param name="maxColor"></param>
        /// <param name="bandColor"></param>
        public ColorBand AddColorBandOfHori(double min, double max, Color minColor, Color maxColor, Color bandColor)
        {
            ColorBand band = bcht_UnitedChart.AddColorBandOfHori(min, max, minColor, maxColor, bandColor);
            return band;
        }

        /// <summary>
        /// 수직 Color Band
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <param name="minColor"></param>
        /// <param name="maxColor"></param>
        /// <param name="bandColor"></param>
        public ColorBand AddColorBandOfVert(double min, double max, Color minColor, Color maxColor, Color bandColor)
        {
            ColorBand band = bcht_UnitedChart.AddColorBandOfVert(min, max, minColor, maxColor, bandColor);
            return band;
        }

        /// <summary>
        /// 수평 Color Line
        /// </summary>
        /// <param name="value"></param>
        /// <param name="lineColor"></param>
        public ColorLine AddColorLineOfHori(double value, Color lineColor)
        {
            ColorLine line = bcht_UnitedChart.AddColorLineOfHori(value, lineColor);

            return line;
        }

        /// <summary>
        /// 수직 Color Line
        /// </summary>
        /// <param name="value"></param>
        /// <param name="lineColor"></param>
        public ColorLine AddColorLineOfVert(double value, Color lineColor)
        {
            ColorLine line = bcht_UnitedChart.AddColorLineOfVert(value, lineColor);
            return line;
        }

        public ColorLine AddColorLineOfVert(DateTime value, Color lineColor)
        {
            double dTime = Steema.TeeChart.Utils.DateTime(value);
            ColorLine line = bcht_UnitedChart.AddColorLineOfVert(dTime, lineColor);
            return line;
        }

        public void ChangeSpecMode()
        {
            try
            {
                for (int i = 0; i < bcht_UnitedChart.Chart.Series.Count; i++)
                {
                    SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(bcht_UnitedChart.Chart.Series[i]);
                    if (si == null) continue;

                    si.IsShiftable = false;
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"ChangeSpecMode Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        // 2009.10.13.Sean. [Use MakeUp object for drawing Spec in TraceSpecModel]
        // 수정 전 사용 메서드
        [Obsolete("Old Method", true)]
        public void DrawSeriesSpecOLD(DataSet ds, string seriesName, string sXFieldName)
        {
            try
            {
                bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = false;

                int tableCount = ds.Tables.Count;

                for (int i = 0; i < tableCount; i++)
                {
                    DataTable dt = ds.Tables[i].Copy();

                    ExtremeBFastHighLow LCL_UCL;
                    ExtremeBFastHighLow LSL_USL;
                    ExtremeBFastHighLow LHL_UHL;

                    ExtremeBFastLine TARGET;

                    if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET))
                    {
                        SeriesInfo siTarget = new SeriesInfo();
                        siTarget.SeriesType = typeof(ExtremeBFastLine);
                        siTarget.XColumn = sXFieldName;
                        siTarget.YColumn = Definition.BLOB_FIELD_NAME_PARAM_TARGET;
                        dt.TableName = seriesName + "_Target";
                        siTarget.SeriesData = dt;
                        siTarget.ShowLegend = false;
                        siTarget.SeriesColor = Color.Blue;
                        siTarget.IsShiftable = true;
                        TARGET = (ExtremeBFastLine)bcht_UnitedChart.AddSeries(siTarget);
                        TARGET.Pointer.Visible = false;
                        TARGET.ShowInLegend = false;
                        bcht_UnitedChart.Chart.Series.MoveTo(TARGET, 0);
                    }

                    if (ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL) && ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL))
                    {
                        SeriesInfo si_LCL_UCL = new SeriesInfo();
                        si_LCL_UCL.SeriesType = typeof(ExtremeBFastHighLow);
                        si_LCL_UCL.XColumn = sXFieldName;
                        si_LCL_UCL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                        si_LCL_UCL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                        dt.TableName = seriesName + "_Control";
                        si_LCL_UCL.SeriesData = dt;
                        si_LCL_UCL.ShowLegend = false;

                        si_LCL_UCL.SeriesColor = Color.Green;// Color.FromArgb(108, 214, 2);
                        LCL_UCL = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LCL_UCL);

                        bcht_UnitedChart.Chart.Series.MoveTo(LCL_UCL, 0);
                        LCL_UCL.ShowInLegend = false;
                    }

                    if (ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL) && ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL))
                    {
                        SeriesInfo si_LSL_USL = new SeriesInfo();
                        si_LSL_USL.SeriesType = typeof(ExtremeBFastHighLow);
                        si_LSL_USL.XColumn = sXFieldName;
                        si_LSL_USL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                        si_LSL_USL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                        dt.TableName = seriesName + "_Spec";
                        si_LSL_USL.SeriesData = dt;
                        si_LSL_USL.ShowLegend = false;
                        si_LSL_USL.SeriesColor = Color.Yellow; // Color.FromArgb(255, 232, 12);

                        LSL_USL = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LSL_USL);

                        bcht_UnitedChart.Chart.Series.MoveTo(LSL_USL, 0);
                        LSL_USL.ShowInLegend = false;
                    }

                    if (ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LHL) && ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UHL))
                    {
                        SeriesInfo si_LHL_UHL = new SeriesInfo();
                        si_LHL_UHL.SeriesType = typeof(ExtremeBFastHighLow);
                        si_LHL_UHL.XColumn = sXFieldName;
                        si_LHL_UHL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UHL;
                        si_LHL_UHL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LHL;
                        dt.TableName = seriesName + "_High";
                        si_LHL_UHL.SeriesData = dt;
                        si_LHL_UHL.ShowLegend = false;
                        si_LHL_UHL.SeriesColor = Color.Red;

                        LHL_UHL = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LHL_UHL);

                        bcht_UnitedChart.Chart.Series.MoveTo(LHL_UHL, 0);
                        LHL_UHL.ShowInLegend = false;
                    }
                }
                bcht_UnitedChart.ResetAllAxis();
            }
            catch (Exception exec)
            {
                MessageBox.Show(exec.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        // 2009.10.13.Sean. [Use MakeUp object for drawing Spec in TraceSpecModel]
        // 수정 후 메서드. Series 를 MakeUp 객체로 해결.
        public void DrawSeriesSpec(DataSet ds, string seriesName, string sXFieldName)
        {
            try
            {
                ArrayList seriesList = new ArrayList();

                bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = false;

                int tableCount = ds.Tables.Count;
                int tranparency = 80;
                int alpha = 120;

                for (int i = 0; i < tableCount; i++)
                {
                    DataTable dt = ds.Tables[i].Copy();

                    //Steema.TeeChart.Styles.HighLow LCL_UCL;
                    //Steema.TeeChart.Styles.HighLow LSL_USL;
                    //Steema.TeeChart.Styles.HighLow LHL_UHL;
                    //Steema.TeeChart.Styles.Line TARGET = new Steema.TeeChart.Styles.Line();

                    if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET))
                    {
                        SeriesInfo siTarget = new SeriesInfo();
                        siTarget.SeriesType = typeof(ExtremeBFastLine);
                        siTarget.XColumn = sXFieldName;
                        siTarget.YColumn = Definition.BLOB_FIELD_NAME_PARAM_TARGET;
                        siTarget.SeriesData = dt;
                        siTarget.ShowLegend = false;
                        siTarget.SeriesColor = Color.Blue;
                        siTarget.IsShiftable = true;
                        siTarget.SeriesName = seriesName + "_Target";
                        siTarget.SeriesMakeUp = new LineMakeUp(bcht_UnitedChart.Chart, Color.Blue);
                        siTarget.YUnit = UNIT_MARK;
                        siTarget.IsExcelExport = false;
                        seriesList.Add(siTarget);
                    }

                    if (ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL) && ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL))
                    {
                        SeriesInfo si_LCL_UCL = new SeriesInfo();
                        si_LCL_UCL.SeriesType = typeof(ExtremeBFastHighLow);
                        si_LCL_UCL.XColumn = sXFieldName;
                        si_LCL_UCL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                        si_LCL_UCL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                        si_LCL_UCL.SeriesData = dt;
                        si_LCL_UCL.ShowLegend = false;
                        si_LCL_UCL.SeriesName = seriesName + "_Control";
                        si_LCL_UCL.SeriesColor = Color.FromArgb(alpha, Color.Green.R, Color.Green.G, Color.Green.B);
                        si_LCL_UCL.SeriesMakeUp = new HighLowMakeUp(bcht_UnitedChart.Chart, Color.Green, tranparency);
                        si_LCL_UCL.YUnit = UNIT_MARK;
                        si_LCL_UCL.IsClickBackGround = true;
                        si_LCL_UCL.IsExcelExport = false;
                        seriesList.Add(si_LCL_UCL);
                    }

                    if (ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL) && ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL))
                    {
                        SeriesInfo si_LSL_USL = new SeriesInfo();
                        si_LSL_USL.SeriesType = typeof(ExtremeBFastHighLow);
                        si_LSL_USL.XColumn = sXFieldName;
                        si_LSL_USL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                        si_LSL_USL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                        si_LSL_USL.SeriesData = dt;
                        si_LSL_USL.ShowLegend = false;
                        si_LSL_USL.SeriesName = seriesName + "_Spec";
                        si_LSL_USL.SeriesColor = Color.FromArgb(alpha, Color.Yellow.R, Color.Yellow.G, Color.Yellow.B);
                        si_LSL_USL.SeriesMakeUp = new HighLowMakeUp(bcht_UnitedChart.Chart, Color.Yellow, tranparency);
                        si_LSL_USL.YUnit = UNIT_MARK;
                        si_LSL_USL.IsClickBackGround = true;
                        si_LSL_USL.IsExcelExport = false;
                        seriesList.Add(si_LSL_USL);
                    }

                    if (ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LHL) && ds.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UHL))
                    {
                        SeriesInfo si_LHL_UHL = new SeriesInfo();
                        si_LHL_UHL.SeriesType = typeof(ExtremeBFastHighLow);
                        si_LHL_UHL.XColumn = sXFieldName;
                        si_LHL_UHL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UHL;
                        si_LHL_UHL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LHL;
                        si_LHL_UHL.SeriesData = dt;
                        si_LHL_UHL.ShowLegend = false;
                        si_LHL_UHL.SeriesName = seriesName + "_High";
                        si_LHL_UHL.SeriesColor = Color.FromArgb(alpha, Color.Red.R, Color.Red.G, Color.Red.B);
                        si_LHL_UHL.SeriesMakeUp = new HighLowMakeUp(bcht_UnitedChart.Chart, Color.Red, tranparency);
                        si_LHL_UHL.YUnit = UNIT_MARK;
                        si_LHL_UHL.IsClickBackGround = true;
                        si_LHL_UHL.IsExcelExport = false;
                        seriesList.Add(si_LHL_UHL);
                    }
                }
                // chart에 series add
                SeriesInfo[] seriesArr = (SeriesInfo[])seriesList.ToArray(typeof(SeriesInfo));
                bcht_UnitedChart.AddSeries(seriesArr);

                bcht_UnitedChart.ResetAllAxis();
            }
            catch (Exception exec)
            {
                MessageBox.Show(exec.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        // 2009.09.13.Sean. [DrawSeriesSpec Performance]
        // chart에 spec 선을 나타낼 때 시간이 오래 걸려서 성능 향상 위해 AddSeries를 묶음으로 수행

        /// <summary>
        /// 스펙을 그린다. 2009.09.13.Sean. one row를 하나의 series로 그리는 방식으로 성능 문제로 사용하지 않는다.
        /// </summary>
        /// <param name="seriesName"></param>
        [Obsolete("Old Method", true)]
        public void DrawSeriesSpecOLD(string seriesName)
        {
            try
            {
                //bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = true;
                bool IsSpec;
                bool IsSpec1 = false;

                string groupName;

                groupName = bcht_UnitedChart.GetSeriesInfo(GetSeriesByName(seriesName)).Group;

                //X축이 time 칼럼이 아니면 에러난다.
                DataSet ds = new DataSet();
                ds.Merge(_dsSpec.Tables[seriesName].Select("TARGET IS NOT NULL"));

                DataTable dt = new DataTable();
                dt = _dsSpec.Tables[seriesName].Clone();
                dt.TableName = seriesName + "_Spec";

                if (ds.Tables.Count != 0)
                {
                    ExtremeBFastHighLow LCL_UCL = new ExtremeBFastHighLow();
                    ExtremeBFastHighLow LSL_USL = new ExtremeBFastHighLow();
                    ExtremeBFastLine TARGET = new ExtremeBFastLine();

                    SeriesInfo si_Target = new SeriesInfo();
                    SeriesInfo si_LCL_UCL = new SeriesInfo();
                    SeriesInfo si_LSL_USL = new SeriesInfo();

                    ExtremeBFastHighLow LCL_UCL_1 = new ExtremeBFastHighLow();
                    ExtremeBFastHighLow LSL_USL_1 = new ExtremeBFastHighLow();
                    ExtremeBFastLine TARGET_1 = new ExtremeBFastLine();

                    SeriesInfo si_Target_1 = new SeriesInfo();
                    SeriesInfo si_LCL_UCL_1 = new SeriesInfo();
                    SeriesInfo si_LSL_USL_1 = new SeriesInfo();

                    int selectSeriesIndex = -1;
                    int seriesCount = bcht_UnitedChart.Chart.Series.Count;

                    for (int i = 0; i < seriesCount; i++)
                    {
                        if (bcht_UnitedChart.Chart.Series[i].Title == seriesName)
                        {
                            selectSeriesIndex = i;
                            i = seriesCount;
                        }
                    }

                    Series si = bcht_UnitedChart.Chart.Series[selectSeriesIndex];

                    if (_dsSpec.Tables[seriesName].Rows[0][Definition.BLOB_FIELD_NAME_PARAM_TARGET].ToString() != "")
                    {
                        if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET))
                        {
                            si_Target = new SeriesInfo();
                            si_Target.SeriesType = typeof(ExtremeBFastLine);
                            si_Target.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                            si_Target.YColumn = Definition.BLOB_FIELD_NAME_PARAM_TARGET;
                            si_Target.SeriesData = dt;
                            si_Target.ShowLegend = false;
                            si_Target.SeriesColor = Color.Blue;
                            si_Target.ToolTipInfo = null;
                            si_Target.Group = groupName;
                            TARGET = (ExtremeBFastLine)bcht_UnitedChart.AddSeries(si_Target);
                            TARGET.Pointer.Visible = false;
                            TARGET.ShowInLegend = false;
                            bcht_UnitedChart.Chart.Series.MoveTo(TARGET, 0);
                            selectSeriesIndex++;
                        }

                        if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL))
                        {
                            si_LCL_UCL = new SeriesInfo();
                            si_LCL_UCL.SeriesType = typeof(ExtremeBFastHighLow);
                            si_LCL_UCL.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                            si_LCL_UCL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                            si_LCL_UCL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                            si_LCL_UCL.SeriesData = dt;
                            si_LCL_UCL.ShowLegend = false;
                            si_LCL_UCL.ToolTipInfo = null;
                            si_LCL_UCL.Group = groupName;
                            LCL_UCL = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LCL_UCL);
                            LCL_UCL.Color = Color.FromArgb(108, 214, 2);

                            LCL_UCL.ColorEach = false;

                            LCL_UCL.HighPen.Color = Color.FromArgb(108, 214, 2);
                            LCL_UCL.HighBrush.Color = Color.FromArgb(108, 214, 2);
                            LCL_UCL.HighBrush.Visible = true;

                            LCL_UCL.LowPen.Color = Color.FromArgb(108, 214, 2);
                            LCL_UCL.LowBrush.Color = Color.FromArgb(108, 214, 2);
                            LCL_UCL.LowBrush.Visible = true;
                            LCL_UCL.ShowInLegend = false;
                            bcht_UnitedChart.Chart.Series.MoveTo(LCL_UCL, 0);
                            selectSeriesIndex++;
                        }

                        if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL))
                        {
                            si_LSL_USL = new SeriesInfo();
                            si_LSL_USL.SeriesType = typeof(ExtremeBFastHighLow);
                            si_LSL_USL.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                            si_LSL_USL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                            si_LSL_USL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                            si_LSL_USL.SeriesData = dt;
                            si_LSL_USL.ShowLegend = false;
                            si_LSL_USL.ToolTipInfo = null;
                            si_LSL_USL.Group = groupName;
                            LSL_USL = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LSL_USL);
                            LSL_USL.Color = Color.FromArgb(255, 232, 12);

                            LSL_USL.ColorEach = false;

                            LSL_USL.HighPen.Color = Color.FromArgb(255, 232, 12);
                            LSL_USL.HighBrush.Color = Color.FromArgb(255, 232, 12);
                            LSL_USL.HighBrush.Visible = true;

                            LSL_USL.LowPen.Color = Color.FromArgb(255, 232, 12);
                            LSL_USL.LowBrush.Color = Color.FromArgb(255, 232, 12);
                            LSL_USL.LowBrush.Visible = true;
                            LSL_USL.ShowInLegend = false;
                            bcht_UnitedChart.Chart.Series.MoveTo(LSL_USL, 0);
                            selectSeriesIndex++;
                        }
                    }

                    bool bSecondSpecExist = false;

                    if (_dsSpec.Tables[seriesName].Columns[Definition.BLOB_FIELD_NAME_PARAM_TARGET_1] != null)
                    {
                        bSecondSpecExist = true;
                        if (_dsSpec.Tables[seriesName].Rows[0][Definition.BLOB_FIELD_NAME_PARAM_TARGET_1].ToString() != "")
                        {
                            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET_1))
                            {
                                si_Target_1 = new SeriesInfo();
                                si_Target_1.SeriesType = typeof(ExtremeBFastLine);
                                si_Target_1.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                                si_Target_1.YColumn = Definition.BLOB_FIELD_NAME_PARAM_TARGET_1;
                                si_Target_1.SeriesData = dt;
                                si_Target_1.ShowLegend = false;
                                si_Target_1.SeriesColor = Color.Blue;
                                si_Target_1.ToolTipInfo = null;
                                si_Target_1.Group = groupName;
                                TARGET_1 = (ExtremeBFastLine)bcht_UnitedChart.AddSeries(si_Target_1);
                                TARGET_1.Pointer.Visible = false;
                                TARGET_1.ShowInLegend = false;
                                bcht_UnitedChart.Chart.Series.MoveTo(TARGET_1, 0);
                                selectSeriesIndex++;
                            }

                            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL_1))
                            {
                                si_LCL_UCL_1 = new SeriesInfo();
                                si_LCL_UCL_1.SeriesType = typeof(ExtremeBFastHighLow);
                                si_LCL_UCL_1.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                                si_LCL_UCL_1.X2Column = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                                si_LCL_UCL_1.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL_1;
                                si_LCL_UCL_1.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL_1;
                                si_LCL_UCL_1.SeriesData = dt;
                                si_LCL_UCL_1.ShowLegend = false;
                                si_LCL_UCL_1.ToolTipInfo = null;
                                si_LCL_UCL_1.Group = groupName;
                                LCL_UCL_1 = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LCL_UCL_1);
                                LCL_UCL_1.Color = Color.FromArgb(108, 214, 2);

                                si_LCL_UCL_1.XColumnSorted = true;

                                LCL_UCL_1.ColorEach = false;

                                LCL_UCL_1.HighPen.Color = Color.FromArgb(108, 214, 2);
                                LCL_UCL_1.HighBrush.Color = Color.FromArgb(108, 214, 2);
                                LCL_UCL_1.HighBrush.Visible = true;

                                LCL_UCL_1.LowPen.Color = Color.FromArgb(108, 214, 2);
                                LCL_UCL_1.LowBrush.Color = Color.FromArgb(108, 214, 2);
                                LCL_UCL_1.LowBrush.Visible = true;
                                LCL_UCL_1.ShowInLegend = false;
                                bcht_UnitedChart.Chart.Series.MoveTo(LCL_UCL_1, 0);
                                selectSeriesIndex++;
                            }

                            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL_1))
                            {
                                si_LSL_USL_1 = new SeriesInfo();
                                si_LSL_USL_1.SeriesType = typeof(ExtremeBFastHighLow);
                                si_LSL_USL_1.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                                si_LSL_USL_1.X2Column = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                                si_LSL_USL_1.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL_1;
                                si_LSL_USL_1.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL_1;
                                si_LSL_USL_1.SeriesData = dt;
                                si_LSL_USL_1.ShowLegend = false;
                                si_LSL_USL_1.ToolTipInfo = null;
                                si_LSL_USL_1.Group = groupName;
                                LSL_USL_1 = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LSL_USL_1);
                                LSL_USL_1.Color = Color.FromArgb(255, 232, 12);

                                LSL_USL_1.ColorEach = false;

                                LSL_USL_1.HighPen.Color = Color.FromArgb(255, 232, 12);
                                LSL_USL_1.HighBrush.Color = Color.FromArgb(255, 232, 12);
                                LSL_USL_1.HighBrush.Visible = true;

                                LSL_USL_1.LowPen.Color = Color.FromArgb(255, 232, 12);
                                LSL_USL_1.LowBrush.Color = Color.FromArgb(255, 232, 12);
                                LSL_USL_1.LowBrush.Visible = true;
                                LSL_USL_1.ShowInLegend = false;
                                bcht_UnitedChart.Chart.Series.MoveTo(LSL_USL_1, 0);
                                selectSeriesIndex++;
                            }
                        }
                    }
                    bool isFirst = true;
                    bool isFirst1 = true;

                    int rowCount = _dsSpec.Tables[seriesName].Rows.Count;

                    for (int i = 0; i < rowCount; i++)
                    {
                        Console.WriteLine(i);
                        if (_dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_TARGET].ToString() == "")
                        {
                            IsSpec = false;
                        }
                        else
                        {
                            IsSpec = true;
                            isFirst = true;
                        }

                        if (bSecondSpecExist)
                        {
                            if (_dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_TARGET_1].ToString() == "")
                            {
                                IsSpec1 = false;
                            }
                            else
                            {
                                IsSpec1 = true;
                                isFirst1 = true;
                            }
                        }

                        if (IsSpec)
                        {
                            DataRow drSeries = _dsSpec.Tables[seriesName].Rows[i];

                            string sTarget = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET].ToString();

                            string sLCL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString();
                            string sUCL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString();
                            string sLSL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString();
                            string sUSL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL].ToString();
                            string sLHL = "";
                            string sUHL = "";

                            if (sLCL == "" && sUCL != "")
                            {
                                if (sLSL == "")
                                {
                                    sLCL = bcht_UnitedChart.Chart.Axes.Left.Minimum.ToString();
                                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL] = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                                }
                                else
                                {
                                    sLCL = sLSL;
                                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL] = double.Parse(sLCL);
                                }
                            }
                            else if (sLCL != "" && sUCL == "")
                            {
                                if (sUSL == "")
                                {
                                    sUCL = bcht_UnitedChart.Chart.Axes.Left.Maximum.ToString();
                                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                                }
                                else
                                {
                                    sUCL = sUSL;
                                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL] = double.Parse(sUCL);
                                }
                            }

                            if (sLSL == "" && sUSL != "")
                            {
                                sLSL = bcht_UnitedChart.Chart.Axes.Left.Minimum.ToString();
                                drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL] = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                            }
                            else if (sLSL != "" && sUSL == "")
                            {
                                sUSL = bcht_UnitedChart.Chart.Axes.Left.Maximum.ToString();
                                drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                            }

                            Hashtable htSpecData = new Hashtable();
                            htSpecData.Add(Definition.COL_HEADER_KEY_TARGET, sTarget);
                            htSpecData.Add(Definition.COL_HEADER_KEY_LHL, sLHL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_LSL, sLSL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_LCL, sLCL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_UCL, sUCL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_USL, sUSL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_UHL, sUHL);

                            Hashtable htAdjustedSpecData = GetSpecSeriesData(htSpecData);

                            sTarget = htAdjustedSpecData[Definition.COL_HEADER_KEY_TARGET].ToString();
                            sLSL = htAdjustedSpecData[Definition.COL_HEADER_KEY_LSL].ToString();
                            sLCL = htAdjustedSpecData[Definition.COL_HEADER_KEY_LCL].ToString();
                            sUCL = htAdjustedSpecData[Definition.COL_HEADER_KEY_UCL].ToString();
                            sUSL = htAdjustedSpecData[Definition.COL_HEADER_KEY_USL].ToString();

                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL] = sLCL;
                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL] = sUCL;
                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL] = sLSL;
                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL] = sUSL;

                            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL))
                            {
                                if (_dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString() != "" && _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString() != "")
                                {
                                    si_LCL_UCL.AddOneDataRowView(drSeries, LCL_UCL);
                                }
                            }
                            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL))
                            {
                                if (_dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString() != "" && _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_USL].ToString() != "")
                                {
                                    si_LSL_USL.AddOneDataRowView(drSeries, LSL_USL);
                                }
                            }
                            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET))
                            {
                                si_Target.AddOneDataRowView(drSeries, TARGET);
                            }
                        }
                        else
                        {
                            if (isFirst)
                            {
                                //MemoryTool.DataTableRelease(ref dt);
                                //dt = new DataTable();
                                dt = _dsSpec.Tables[seriesName].Clone();
                                dt.TableName = seriesName + "_Spec";

                                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET))
                                {
                                    si_Target = new SeriesInfo();
                                    si_Target.SeriesType = typeof(ExtremeBFastLine);
                                    si_Target.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                                    si_Target.YColumn = Definition.BLOB_FIELD_NAME_PARAM_TARGET;
                                    si_Target.SeriesData = dt;
                                    si_Target.ShowLegend = false;
                                    si_Target.SeriesColor = Color.Blue;
                                    si_Target.ToolTipInfo = null;
                                    si_Target.Group = groupName;
                                    TARGET = (ExtremeBFastLine)bcht_UnitedChart.AddSeries(si_Target);
                                    TARGET.Pointer.Visible = false;
                                    bcht_UnitedChart.Chart.Series.MoveTo(TARGET, 0);
                                    TARGET.ShowInLegend = false;
                                }
                                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL))
                                {
                                    si_LCL_UCL = new SeriesInfo();
                                    si_LCL_UCL.SeriesType = typeof(ExtremeBFastHighLow);
                                    si_LCL_UCL.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                                    si_LCL_UCL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                                    si_LCL_UCL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                                    si_LCL_UCL.SeriesData = dt;
                                    si_LCL_UCL.ShowLegend = false;
                                    si_LCL_UCL.ToolTipInfo = null;
                                    si_LCL_UCL.Group = groupName;
                                    LCL_UCL = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LCL_UCL);
                                    LCL_UCL.Color = Color.FromArgb(108, 214, 2);

                                    LCL_UCL.ColorEach = false;

                                    LCL_UCL.HighPen.Color = Color.FromArgb(108, 214, 2);
                                    LCL_UCL.HighBrush.Color = Color.FromArgb(108, 214, 2);
                                    LCL_UCL.HighBrush.Visible = true;

                                    LCL_UCL.LowPen.Color = Color.FromArgb(108, 214, 2);
                                    LCL_UCL.LowBrush.Color = Color.FromArgb(108, 214, 2);
                                    LCL_UCL.LowBrush.Visible = true;
                                    bcht_UnitedChart.Chart.Series.MoveTo(LCL_UCL, 0);
                                    LCL_UCL.ShowInLegend = false;
                                }
                                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL))
                                {
                                    si_LSL_USL = new SeriesInfo();
                                    si_LSL_USL.SeriesType = typeof(ExtremeBFastHighLow);
                                    si_LSL_USL.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                                    si_LSL_USL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                                    si_LSL_USL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                                    si_LSL_USL.SeriesData = dt;
                                    si_LSL_USL.ShowLegend = false;
                                    si_LSL_USL.ToolTipInfo = null;
                                    si_LSL_USL.Group = groupName;

                                    LSL_USL = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LSL_USL);
                                    LSL_USL.Color = Color.FromArgb(255, 232, 12);

                                    LSL_USL.ColorEach = false;

                                    LSL_USL.HighPen.Color = Color.FromArgb(255, 232, 12);
                                    LSL_USL.HighBrush.Color = Color.FromArgb(255, 232, 12);
                                    LSL_USL.HighBrush.Visible = true;

                                    LSL_USL.LowPen.Color = Color.FromArgb(255, 232, 12);
                                    LSL_USL.LowBrush.Color = Color.FromArgb(255, 232, 12);
                                    LSL_USL.LowBrush.Visible = true;
                                    bcht_UnitedChart.Chart.Series.MoveTo(LSL_USL, 0);
                                    LSL_USL.ShowInLegend = false;
                                }
                                isFirst = false;
                            }
                        }

                        if (IsSpec1)
                        {
                            DataRow drSeries = _dsSpec.Tables[seriesName].Rows[i];

                            string sTarget = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET_1].ToString();
                            string sLCL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL_1].ToString();
                            string sUCL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL_1].ToString();
                            string sLSL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1].ToString();
                            string sUSL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1].ToString();
                            string sLHL = "";
                            string sUHL = "";

                            if (sLCL == "" && sUCL != "")
                            {
                                if (sLSL == "")
                                {
                                    sLCL = bcht_UnitedChart.Chart.Axes.Left.Minimum.ToString();
                                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL] = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                                }
                                else
                                {
                                    sLCL = sLSL;
                                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL] = double.Parse(sLCL);
                                }
                            }
                            else if (sLCL != "" && sUCL == "")
                            {
                                if (sUSL == "")
                                {
                                    sUCL = bcht_UnitedChart.Chart.Axes.Left.Maximum.ToString();
                                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                                }
                                else
                                {
                                    sUCL = sUSL;
                                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL] = double.Parse(sUCL);
                                }
                            }

                            if (sLSL == "" && sUSL != "")
                            {
                                sLSL = bcht_UnitedChart.Chart.Axes.Left.Minimum.ToString();
                                drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL] = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                            }
                            else if (sLSL != "" && sUSL == "")
                            {
                                sUSL = bcht_UnitedChart.Chart.Axes.Left.Maximum.ToString();
                                drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                            }

                            Hashtable htSpecData = new Hashtable();
                            htSpecData.Add(Definition.COL_HEADER_KEY_TARGET, sTarget);
                            htSpecData.Add(Definition.COL_HEADER_KEY_LHL, sLHL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_LSL, sLSL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_LCL, sLCL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_UCL, sUCL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_USL, sUSL);
                            htSpecData.Add(Definition.COL_HEADER_KEY_UHL, sUHL);

                            Hashtable htAdjustedSpecData = GetSpecSeriesData(htSpecData);

                            sTarget = htAdjustedSpecData[Definition.COL_HEADER_KEY_TARGET].ToString();
                            sLSL = htAdjustedSpecData[Definition.COL_HEADER_KEY_LSL].ToString();
                            sLCL = htAdjustedSpecData[Definition.COL_HEADER_KEY_LCL].ToString();
                            sUCL = htAdjustedSpecData[Definition.COL_HEADER_KEY_UCL].ToString();
                            sUSL = htAdjustedSpecData[Definition.COL_HEADER_KEY_USL].ToString();

                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL_1] = sLCL;
                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL_1] = sUCL;
                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1] = sLSL;
                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1] = sUSL;

                            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL_1))
                            {
                                if (sLCL.Length > 0 && sUCL.Length > 0)
                                    si_LCL_UCL_1.AddOneDataRowView(drSeries, LCL_UCL_1);
                            }
                            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL_1))
                            {
                                if (sLSL.Length > 0 && sUSL.Length > 0)
                                    si_LSL_USL_1.AddOneDataRowView(drSeries, LSL_USL_1);
                            }
                            if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET_1))
                            {
                                si_Target_1.AddOneDataRowView(drSeries, TARGET_1);
                            }
                        }
                        else
                        {
                            if (isFirst1)
                            {
                                //MemoryTool.DataTableRelease(ref dt);

                                dt = _dsSpec.Tables[seriesName].Clone();
                                dt.TableName = seriesName + "_Spec";

                                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET_1))
                                {
                                    si_Target_1 = new SeriesInfo();
                                    si_Target_1.SeriesType = typeof(ExtremeBFastLine);
                                    si_Target_1.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn; //Definition.CONDITION_KEY_TIME;
                                    si_Target_1.YColumn = Definition.BLOB_FIELD_NAME_PARAM_TARGET;
                                    si_Target_1.SeriesData = dt;
                                    si_Target_1.ShowLegend = false;
                                    si_Target_1.SeriesColor = Color.Blue;
                                    si_Target_1.ToolTipInfo = null;
                                    si_Target_1.Group = groupName;
                                    TARGET_1 = (ExtremeBFastLine)bcht_UnitedChart.AddSeries(si_Target_1);
                                    TARGET_1.Pointer.Visible = false;
                                    bcht_UnitedChart.Chart.Series.MoveTo(TARGET_1, 0);
                                    TARGET_1.ShowInLegend = false;
                                }
                                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL_1))
                                {
                                    si_LCL_UCL_1 = new SeriesInfo();
                                    si_LCL_UCL_1.SeriesType = typeof(ExtremeBFastHighLow);
                                    si_LCL_UCL_1.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn; //Definition.CONDITION_KEY_TIME;
                                    si_LCL_UCL_1.X2Column = bcht_UnitedChart.GetSeriesInfo(si).XColumn; //Definition.CONDITION_KEY_TIME;
                                    si_LCL_UCL_1.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL_1;
                                    si_LCL_UCL_1.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL_1;
                                    si_LCL_UCL_1.XColumnSorted = true;
                                    si_LCL_UCL_1.SeriesData = dt;
                                    si_LCL_UCL_1.ShowLegend = false;
                                    si_LCL_UCL_1.ToolTipInfo = null;
                                    si_LCL_UCL_1.Group = groupName;
                                    LCL_UCL_1 = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LCL_UCL_1);
                                    LCL_UCL_1.Color = Color.FromArgb(108, 214, 2);

                                    LCL_UCL_1.ColorEach = false;

                                    LCL_UCL_1.HighPen.Color = Color.FromArgb(108, 214, 2);
                                    LCL_UCL_1.HighBrush.Color = Color.FromArgb(108, 214, 2);
                                    LCL_UCL_1.HighBrush.Visible = true;

                                    LCL_UCL_1.LowPen.Color = Color.FromArgb(108, 214, 2);
                                    LCL_UCL_1.LowBrush.Color = Color.FromArgb(108, 214, 2);
                                    LCL_UCL_1.LowBrush.Visible = true;
                                    bcht_UnitedChart.Chart.Series.MoveTo(LCL_UCL, 0);
                                    LCL_UCL_1.ShowInLegend = false;
                                }
                                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL_1))
                                {
                                    si_LSL_USL_1 = new SeriesInfo();
                                    si_LSL_USL_1.SeriesType = typeof(ExtremeBFastHighLow);
                                    si_LSL_USL_1.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn; //Definition.CONDITION_KEY_TIME;
                                    si_LSL_USL_1.X2Column = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
                                    si_LSL_USL_1.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL_1;
                                    si_LSL_USL_1.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL_1;
                                    si_LSL_USL_1.SeriesData = dt;
                                    si_LSL_USL_1.ShowLegend = false;
                                    si_LSL_USL_1.ToolTipInfo = null;
                                    si_LSL_USL_1.Group = groupName;
                                    LSL_USL_1 = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(si_LSL_USL_1);
                                    LSL_USL_1.Color = Color.FromArgb(255, 232, 12);

                                    LSL_USL_1.ColorEach = false;

                                    LSL_USL_1.HighPen.Color = Color.FromArgb(255, 232, 12);
                                    LSL_USL_1.HighBrush.Color = Color.FromArgb(255, 232, 12);
                                    LSL_USL_1.HighBrush.Visible = true;

                                    LSL_USL_1.LowPen.Color = Color.FromArgb(255, 232, 12);
                                    LSL_USL_1.LowBrush.Color = Color.FromArgb(255, 232, 12);
                                    LSL_USL_1.LowBrush.Visible = true;
                                    bcht_UnitedChart.Chart.Series.MoveTo(LSL_USL_1, 0);
                                    LSL_USL_1.ShowInLegend = false;
                                }
                                isFirst1 = false;
                            }
                        }
                    }
                }
                bcht_UnitedChart.ResetAllAxis();
            }
            catch (Exception exec)
            {
                MessageBox.Show(exec.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        // 2009.10.13.Sean. [DrawSeriesSpec with slotToSlot mode in LotHistory]
        // chart의 series명은 ...^Param(대표) 으로 되어 있는데, 각 slot 별 series에 대한 group 명 등을 찾아서
        // spec을 그리려 해서 에러 발생.
        // series name 찾을 수 없으면,series가 하나인 경우에는 해당 series 이용.
        // clear 시에도 series name을 찾을 수 없기 때문에 _SPEC series는 모두 clear.

        // 2009.09.13.Sean. [DrawSeriesSpec Performance]
        // chart에 spec 선을 나타낼 때 시간이 오래 걸려서 성능 향상 위해 AddSeries를 묶음으로 수행
        /// <summary>
        /// Draw Spec
        ///
        /// 2009.09.13.Sean. 기존 DrawSeriesSpec method 로직을 그대로 사용했으나, 기존 로직에서
        /// 각 spec series의 첫번째 data를 고의로 누락했는지 실수인 지 확인해야 한다.
        ///
        /// 2009.11.16.Zoe. Multi Spec 에서의 오류 수정
        /// </summary>
        /// <param name="seriesName"></param>
        public void DrawSeriesSpec(string seriesName)
        {
            DrawSeriesSpec(seriesName, true);
        }

        public void DrawSeriesSpec(string seriesName, bool showMsg)
        {
            DrawSeriesSpec(new string[] { seriesName }, showMsg);
        }

        public void DrawSeriesSpec(string[] seriesName, bool showMsg)
        {
            try
            {
                if (showMsg)
                {
                    EESProgressBar.ShowProgress(this, "DRAWING SPEC", false);
                }

                Dictionary<string, ArrayList> dicSeriesInfos = new Dictionary<string, ArrayList>();

                // Make spec data for all series.
                ArrayList allSeriesInfos = new ArrayList();
                foreach (string seriesNameTemp in seriesName)
                {
                    SeriesInfo[] si = GetSeriesInfoToDrawSpec(seriesNameTemp);
                    if (si != null)
                    {
                        dicSeriesInfos.Add(seriesNameTemp, new ArrayList());
                        ArrayList alSeriesInfos = dicSeriesInfos[seriesNameTemp];
                        for (int i = 0; i < si.Length; i++)
                        {
                            alSeriesInfos.Add(si[i]);
                            allSeriesInfos.Add(si[i]);
                        }
                    }
                }

                if (allSeriesInfos.Count > 0)
                {
                    // Add spec series. (batch all)
                    SeriesInfo[] allSeriesArr = (SeriesInfo[])allSeriesInfos.ToArray(typeof(SeriesInfo));
                    bcht_UnitedChart.AddSeries(allSeriesArr);

                    // Set options.
                    foreach (string seriesNameTemp in dicSeriesInfos.Keys)
                    {
                        Series series = GetSeriesByName(seriesNameTemp);

                        SeriesInfo[] seriesArr = (SeriesInfo[])dicSeriesInfos[seriesNameTemp].ToArray(typeof(SeriesInfo));
                        for (int i = 0; i < seriesArr.Length; i++)
                        {
                            if (seriesArr[i].Series is Area)
                            {
                                Area areaSeries = seriesArr[i].Series as Area;

                                areaSeries.AreaLines.Visible = false;
                                areaSeries.LinePen.Visible = false;

                                if (areaSeries.Title.Contains("_Lower"))
                                {
                                    string upperColumn = areaSeries.Title.Contains(SLowerControlLimit) ?
                                        Definition.BLOB_FIELD_NAME_PARAM_UCL : Definition.BLOB_FIELD_NAME_PARAM_USL;

                                    areaSeries.UseOrigin = true;

                                    if (!string.IsNullOrEmpty(seriesArr[i].SeriesData.Rows[0][upperColumn].ToString()))
                                    {
                                        areaSeries.Origin = Convert.ToDouble(seriesArr[i].SeriesData.Rows[0][upperColumn].ToString());
                                    }
                                    else
                                    {
                                        double upperValue = areaSeries.Chart.Chart.Axes.Left.Maximum;
                                        if (areaSeries.Chart.Chart.Axes.Right.Maximum > upperValue)
                                        {
                                            upperValue = areaSeries.Chart.Chart.Axes.Right.Maximum;
                                        }
                                        areaSeries.Origin = upperValue;
                                    }
                                }
                                else if (areaSeries.Title.Contains("_Upper"))
                                {
                                    string lowerColumn = areaSeries.Title.Contains(SUpperControlLimit) ?
                                        Definition.BLOB_FIELD_NAME_PARAM_LCL : Definition.BLOB_FIELD_NAME_PARAM_LSL;

                                    areaSeries.UseOrigin = true;
                                    if (!string.IsNullOrEmpty(seriesArr[i].SeriesData.Rows[0][lowerColumn].ToString()))
                                    {
                                        areaSeries.Origin = Convert.ToDouble(seriesArr[i].SeriesData.Rows[0][lowerColumn].ToString());
                                    }
                                    else
                                    {
                                        double lowerValue = areaSeries.Chart.Chart.Axes.Left.Minimum;
                                        if (areaSeries.Chart.Chart.Axes.Right.Minimum < lowerValue)
                                        {
                                            lowerValue = areaSeries.Chart.Chart.Axes.Right.Minimum;
                                        }
                                        areaSeries.Origin = lowerValue;
                                    }
                                }
                            }

                            series.Chart.Series.MoveTo(seriesArr[seriesArr.Length - 1 - i].Series, i);
                        }

                        double minBottomAixs = series.Chart.Chart.Axes.Bottom.Minimum;
                        double maxBottomAixs = series.Chart.Chart.Axes.Bottom.Maximum;

                        if (bcht_UnitedChart.IsShowByGroup)
                        {
                            series.Chart.Axes.Bottom.SetMinMax(minBottomAixs, maxBottomAixs);
                        }

                        if (series.VertAxis.Equals(VerticalAxis.Right))
                        {
                            series.Chart.Axes.Right.AdjustMaxMin();

                            bool isAuto = series.Chart.Axes.Right.Automatic;
                            series.Chart.Axes.Right.Automatic = true;
                            series.Chart.Axes.Right.AdjustMaxMin();
                            series.Chart.Axes.Right.Automatic = isAuto;

                            for (int i = 0; i < seriesArr.Length; i++)
                            {
                                seriesArr[i].Series.VertAxis = VerticalAxis.Right;
                            }
                        }
                        else
                        {
                            bool isAuto = series.Chart.Axes.Left.Automatic;
                            series.Chart.Axes.Left.Automatic = true;
                            series.Chart.Axes.Left.AdjustMaxMin();
                            series.Chart.Axes.Left.Automatic = isAuto;

                            for (int i = 0; i < seriesArr.Length; i++)
                            {
                                seriesArr[i].Series.VertAxis = VerticalAxis.Left;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (showMsg)
                {
                    MsgClose();
                    showMsg = false;
                }

                MessageBox.Show(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                if (showMsg)
                {
                    MsgClose();
                    showMsg = false;
                }
            }
        }

        /// <summary>
        /// 차트 데이터로부터 Spec 을 표현하는 Series 를 생성합니다.
        /// </summary>
        /// <param name="seriesName">Spec 을 생성할 대상 Series 의 Title</param>
        /// <returns>생성된 Spec 의 SeriesInfo</returns>
        private SeriesInfo[] GetSeriesInfoToDrawSpec(string seriesName)
        {
            ArrayList specTargetList = new ArrayList();

            ArrayList bothControlList = new ArrayList();
            ArrayList upSideControlList = new ArrayList();
            ArrayList downSideControlList = new ArrayList();

            ArrayList bothSpecList = new ArrayList();
            ArrayList upSideSpecList = new ArrayList();
            ArrayList downSideSpecList = new ArrayList();

            bool hasSpec = false;
            bool hasSpecMulti = false;

            string groupName = string.Empty;

            Series series = null;
            SeriesInfo si = null;

            try
            {
                if (!_dsSpec.Tables.Contains(seriesName))
                {
                    return null;
                }

                series = GetSeriesByName(seriesName);
                if (series == null)
                {
                    return null;
                }

                si = bcht_UnitedChart.GetSeriesInfo(series);
                groupName = si.Group;
            }
            catch (Exception ex)
            {
                try
                {
                    List<Series> seriesAll = bcht_UnitedChart.GetAllSeries();
                    if (seriesAll.Count == 1)
                    {
                        series = seriesAll[0];
                        groupName = bcht_UnitedChart.GetSeriesInfo(series).Group;
                        seriesName = series.Title;
                    }
                    else
                    {
                        throw new Exception("Cannot resolve series name - " + seriesName);
                    }
                }
                catch (Exception innerEx)
                {
                    throw new Exception("Cannot resolve series name - " + seriesName);
                }
            }

            SeriesInfo siTarget = new SeriesInfo();
            SeriesInfo siLclUcl = new SeriesInfo();
            SeriesInfo siLslUsl = new SeriesInfo();

            bool isMultiSpec = false;

            string targetSeriesName = seriesName + STargetLimit;

            bool isFirst = true;
            bool isFirstMulti = true;

            DataTable dtTarget = _dsSpec.Tables[seriesName].Clone();
            dtTarget.TableName = targetSeriesName;
            specTargetList.Add(dtTarget);

            DataTable dtLCL = null;
            DataTable dtLSL = null;
            DataTable dtUpSideLCL = null;
            DataTable dtDownSideLCL = null;
            DataTable dtUpSideLSL = null;
            DataTable dtDownSideLSL = null;

            DataTable dtTarget1 = _dsSpec.Tables[seriesName].Clone();
            dtTarget1.TableName = targetSeriesName;
            specTargetList.Add(dtTarget1);

            DataTable dtLCL1 = null;
            DataTable dtLSL1 = null;
            DataTable dtUpSideLCL1 = null;
            DataTable dtDownSideLCL1 = null;
            DataTable dtUpSideLSL1 = null;
            DataTable dtDownSideLSL1 = null;

            bool hasTimeLot = dtTarget.Columns.Contains(Definition.BLOB_FIELD_NAME_TIME_LOT);
            bool hasTimeSlot = dtTarget.Columns.Contains(Definition.BLOB_FIELD_NAME_TIME_SLOT);

            if (_dsSpec.Tables[seriesName].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET_1))
            {
                isMultiSpec = true;
            }

            string preSpecStatus = string.Empty;
            string curSpecStatus = string.Empty;

            string preControlStatus = string.Empty;
            string curControlStatus = string.Empty;

            string preSpecStatus1 = string.Empty;
            string curSpecStatus1 = string.Empty;

            string preControlStatus1 = string.Empty;
            string curControlStatus1 = string.Empty;

            int rowCount = _dsSpec.Tables[seriesName].Rows.Count;
            for (int i = 0; i < rowCount; i++)
            {
                string sTarget = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_TARGET].ToString();
                string sUCL = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString();
                string sLCL = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString();
                string sLSL = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString();
                string sUSL = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_USL].ToString();

                if (string.IsNullOrEmpty(sTarget) && string.IsNullOrEmpty(sUCL) && string.IsNullOrEmpty(sLCL)
                    && string.IsNullOrEmpty(sUSL) && string.IsNullOrEmpty(sLSL))
                {
                    hasSpec = false;
                }
                else
                {
                    hasSpec = true;
                    isFirst = true;
                }

                #region : Exist Spec

                if (hasSpec)
                {
                    DataRow drSeries = _dsSpec.Tables[seriesName].Rows[i];

                    #region : Control Limit

                    if (!string.IsNullOrEmpty(sLCL) && !string.IsNullOrEmpty(sUCL))
                    {
                        //BOTH CONTROL
                        curControlStatus = Definition.BLOB_FIELD_NAME_PARAM_LCL + Definition.BLOB_FIELD_NAME_PARAM_UCL;

                        if (!curControlStatus.Equals(preControlStatus))
                        {
                            dtLCL = _dsSpec.Tables[seriesName].Clone();
                            dtLCL.TableName = seriesName + SControlLimit;
                            bothControlList.Add(dtLCL);

                            preControlStatus = curControlStatus;
                        }

                        DataRow drTmpLCL = dtLCL.NewRow();
                        drTmpLCL[Definition.BLOB_FIELD_NAME_PARAM_LCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL];
                        drTmpLCL[Definition.BLOB_FIELD_NAME_PARAM_UCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL];
                        drTmpLCL[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                        if (hasTimeLot)
                        {
                            drTmpLCL[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                        }
                        if (hasTimeSlot)
                        {
                            drTmpLCL[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                        }
                        dtLCL.Rows.Add(drTmpLCL);
                    }
                    else if (!string.IsNullOrEmpty(sLCL) && string.IsNullOrEmpty(sUCL))
                    {
                        //UP SIDE CONTROL
                        curControlStatus = Definition.BLOB_FIELD_NAME_PARAM_LCL;

                        if (!curControlStatus.Equals(preControlStatus))
                        {
                            dtUpSideLCL = _dsSpec.Tables[seriesName].Clone();
                            dtUpSideLCL.TableName = seriesName + SLowerControlLimit;
                            upSideControlList.Add(dtUpSideLCL);

                            preControlStatus = curControlStatus;
                        }

                        DataRow drTmp = dtUpSideLCL.NewRow();
                        drTmp[Definition.BLOB_FIELD_NAME_PARAM_LCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL];
                        drTmp[Definition.BLOB_FIELD_NAME_PARAM_UCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL];
                        drTmp[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                        if (hasTimeLot)
                        {
                            drTmp[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                        }
                        if (hasTimeSlot)
                        {
                            drTmp[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                        }
                        dtUpSideLCL.Rows.Add(drTmp);
                    }
                    else if (string.IsNullOrEmpty(sLCL) && !string.IsNullOrEmpty(sUCL))
                    {
                        //DOWN SIDE CONTROL
                        curControlStatus = Definition.BLOB_FIELD_NAME_PARAM_UCL;

                        if (!curControlStatus.Equals(preControlStatus))
                        {
                            dtDownSideLCL = _dsSpec.Tables[seriesName].Clone();
                            dtDownSideLCL.TableName = seriesName + SUpperControlLimit;
                            downSideControlList.Add(dtDownSideLCL);

                            preControlStatus = curControlStatus;
                        }

                        DataRow drTmp = dtDownSideLCL.NewRow();
                        drTmp[Definition.BLOB_FIELD_NAME_PARAM_LCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL];
                        drTmp[Definition.BLOB_FIELD_NAME_PARAM_UCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL];
                        drTmp[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                        if (hasTimeLot)
                        {
                            drTmp[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                        }
                        if (hasTimeSlot)
                        {
                            drTmp[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                        }
                        dtDownSideLCL.Rows.Add(drTmp);
                    }

                    #endregion : Control Limit

                    #region : Spec Limit

                    if (!string.IsNullOrEmpty(sLSL) && !string.IsNullOrEmpty(sUSL))
                    {
                        //BOTH SPEC
                        curSpecStatus = Definition.BLOB_FIELD_NAME_PARAM_LSL + Definition.BLOB_FIELD_NAME_PARAM_USL;

                        if (!curSpecStatus.Equals(preSpecStatus))
                        {
                            dtLSL = _dsSpec.Tables[seriesName].Clone();
                            dtLSL.TableName = seriesName + SSpecLimit;
                            bothSpecList.Add(dtLSL);

                            preSpecStatus = curSpecStatus;
                        }

                        DataRow drTmpLSL = dtLSL.NewRow();
                        drTmpLSL[Definition.BLOB_FIELD_NAME_PARAM_LSL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL];
                        drTmpLSL[Definition.BLOB_FIELD_NAME_PARAM_USL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL];
                        drTmpLSL[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                        if (hasTimeLot)
                        {
                            drTmpLSL[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                        }
                        if (hasTimeSlot)
                        {
                            drTmpLSL[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                        }
                        dtLSL.Rows.Add(drTmpLSL);
                    }
                    else if (!string.IsNullOrEmpty(sLSL) && string.IsNullOrEmpty(sUSL))
                    {
                        //UP SIDE SPEC
                        curSpecStatus = Definition.BLOB_FIELD_NAME_PARAM_LSL;

                        if (!curSpecStatus.Equals(preSpecStatus))
                        {
                            dtUpSideLSL = _dsSpec.Tables[seriesName].Clone();
                            dtUpSideLSL.TableName = seriesName + SLowerSpecLimit;
                            upSideSpecList.Add(dtUpSideLSL);

                            preSpecStatus = curSpecStatus;
                        }

                        DataRow drTmp = dtUpSideLSL.NewRow();
                        drTmp[Definition.BLOB_FIELD_NAME_PARAM_LSL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL];
                        drTmp[Definition.BLOB_FIELD_NAME_PARAM_USL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL];
                        drTmp[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                        if (hasTimeLot)
                        {
                            drTmp[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                        }
                        if (hasTimeSlot)
                        {
                            drTmp[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                        }
                        dtUpSideLSL.Rows.Add(drTmp);
                    }
                    else if (string.IsNullOrEmpty(sLSL) && !string.IsNullOrEmpty(sUSL))
                    {
                        //DOWN SIDE SPEC
                        curSpecStatus = Definition.BLOB_FIELD_NAME_PARAM_USL;

                        if (!curSpecStatus.Equals(preSpecStatus))
                        {
                            dtDownSideLSL = _dsSpec.Tables[seriesName].Clone();
                            dtDownSideLSL.TableName = seriesName + SUpperSpecLimit;
                            downSideSpecList.Add(dtDownSideLSL);

                            preSpecStatus = curSpecStatus;
                        }

                        DataRow drTmp = dtDownSideLSL.NewRow();
                        drTmp[Definition.BLOB_FIELD_NAME_PARAM_LSL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL];
                        drTmp[Definition.BLOB_FIELD_NAME_PARAM_USL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL];
                        drTmp[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                        if (hasTimeLot)
                        {
                            drTmp[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                        }
                        if (hasTimeSlot)
                        {
                            drTmp[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                        }
                        dtDownSideLSL.Rows.Add(drTmp);
                    }

                    #endregion : Spec Limit

                    #region : Target

                    DataRow drTmpTarget = dtTarget.NewRow();
                    drTmpTarget[Definition.BLOB_FIELD_NAME_PARAM_TARGET] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET];
                    string tmpTargetValue = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET].ToString();

                    if (tmpTargetValue.Trim().Length > 0)
                    {
                        drTmpTarget[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                        if (hasTimeLot)
                        {
                            drTmpTarget[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                        }
                        if (hasTimeSlot)
                        {
                            drTmpTarget[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                        }
                        dtTarget.Rows.Add(drTmpTarget);
                    }

                    #endregion : Target
                }

                #endregion : Exist Spec

                #region : No-Exist Spec

                else
                {
                    if (isFirst)
                    {
                        //TARGET
                        dtTarget = _dsSpec.Tables[seriesName].Clone();
                        dtTarget.TableName = targetSeriesName;
                        specTargetList.Add(dtTarget);

                        //CONTROL
                        if (preControlStatus.Equals(Definition.BLOB_FIELD_NAME_PARAM_LCL + Definition.BLOB_FIELD_NAME_PARAM_UCL))
                        {
                            //BOTH CONTROL
                            dtLCL = _dsSpec.Tables[seriesName].Clone();
                            dtLCL.TableName = seriesName + SControlLimit;
                            bothControlList.Add(dtLCL);

                            preControlStatus = string.Empty;
                        }
                        else if (preControlStatus.Equals(Definition.BLOB_FIELD_NAME_PARAM_LCL))
                        {
                            //UP SIDE CONTROL
                            dtUpSideLCL = _dsSpec.Tables[seriesName].Clone();
                            dtUpSideLCL.TableName = seriesName + SLowerControlLimit;
                            upSideControlList.Add(dtUpSideLCL);

                            preControlStatus = string.Empty;
                        }
                        else if (preControlStatus.Equals(Definition.BLOB_FIELD_NAME_PARAM_UCL))
                        {
                            //DOWN SIDE CONTROL
                            dtDownSideLCL = _dsSpec.Tables[seriesName].Clone();
                            dtDownSideLCL.TableName = seriesName + SUpperControlLimit;
                            downSideControlList.Add(dtDownSideLCL);

                            preControlStatus = string.Empty;
                        }

                        //SPEC
                        if (preSpecStatus.Equals(Definition.BLOB_FIELD_NAME_PARAM_LSL + Definition.BLOB_FIELD_NAME_PARAM_USL))
                        {
                            //BOTH SPEC
                            dtLSL = _dsSpec.Tables[seriesName].Clone();
                            dtLSL.TableName = seriesName + SSpecLimit;
                            bothSpecList.Add(dtLSL);

                            preSpecStatus = string.Empty;
                        }
                        else if (preSpecStatus.Equals(Definition.BLOB_FIELD_NAME_PARAM_LSL))
                        {
                            //UP SIDE SPEC
                            dtUpSideLSL = _dsSpec.Tables[seriesName].Clone();
                            dtUpSideLSL.TableName = seriesName + SLowerSpecLimit;
                            upSideSpecList.Add(dtUpSideLSL);

                            preSpecStatus = string.Empty;
                        }
                        else if (preSpecStatus.Equals(Definition.BLOB_FIELD_NAME_PARAM_USL))
                        {
                            //DOWN SIDE SPEC
                            dtDownSideLSL = _dsSpec.Tables[seriesName].Clone();
                            dtDownSideLSL.TableName = seriesName + SUpperSpecLimit;
                            downSideSpecList.Add(dtDownSideLSL);

                            preSpecStatus = string.Empty;
                        }

                        isFirst = false;
                    }
                }

                #endregion : No-Exist Spec

                #region : Multi-Spec Check

                if (isMultiSpec)
                {
                    string sTarget1 = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_TARGET_1].ToString();
                    string sUCL1 = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_UCL_1].ToString();
                    string sLCL1 = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LCL_1].ToString();
                    string sLSL1 = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LSL_1].ToString();
                    string sUSL1 = _dsSpec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_USL_1].ToString();

                    if (string.IsNullOrEmpty(sTarget1) && string.IsNullOrEmpty(sUCL1) && string.IsNullOrEmpty(sLCL1)
                        && string.IsNullOrEmpty(sLSL1) && string.IsNullOrEmpty(sUSL1))
                    {
                        hasSpecMulti = false;
                    }
                    else
                    {
                        hasSpecMulti = true;
                        isFirstMulti = true;
                    }

                    #region : Exist Multi-Spec

                    if (hasSpecMulti)
                    {
                        DataRow drSeries = _dsSpec.Tables[seriesName].Rows[i];

                        #region : Control Limit

                        if (!string.IsNullOrEmpty(sLCL1) && !string.IsNullOrEmpty(sUCL1))
                        {
                            //BOTH CONTROL
                            curControlStatus1 = Definition.BLOB_FIELD_NAME_PARAM_LCL_1 + Definition.BLOB_FIELD_NAME_PARAM_UCL_1;

                            if (!curControlStatus1.Equals(preControlStatus1))
                            {
                                dtLCL1 = _dsSpec.Tables[seriesName].Clone();
                                dtLCL1.TableName = seriesName + SControlLimit;
                                bothControlList.Add(dtLCL1);

                                preControlStatus1 = curControlStatus1;
                            }

                            DataRow drTmpLCL = dtLCL1.NewRow();
                            drTmpLCL[Definition.BLOB_FIELD_NAME_PARAM_LCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL_1];
                            drTmpLCL[Definition.BLOB_FIELD_NAME_PARAM_UCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL_1];
                            drTmpLCL[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                            if (hasTimeLot)
                            {
                                drTmpLCL[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                            }
                            if (hasTimeSlot)
                            {
                                drTmpLCL[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                            }
                            dtLCL1.Rows.Add(drTmpLCL);
                        }
                        else if (!string.IsNullOrEmpty(sLCL1) && string.IsNullOrEmpty(sUCL1))
                        {
                            //UP SIDE CONTROL
                            curControlStatus1 = Definition.BLOB_FIELD_NAME_PARAM_LCL_1;

                            if (!curControlStatus1.Equals(preControlStatus1))
                            {
                                dtUpSideLCL1 = _dsSpec.Tables[seriesName].Clone();
                                dtUpSideLCL1.TableName = seriesName + SLowerControlLimit;
                                upSideControlList.Add(dtUpSideLCL1);

                                preControlStatus1 = curControlStatus1;
                            }

                            DataRow drTmp = dtUpSideLCL1.NewRow();
                            drTmp[Definition.BLOB_FIELD_NAME_PARAM_LCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL_1];
                            drTmp[Definition.BLOB_FIELD_NAME_PARAM_UCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1];
                            drTmp[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                            if (hasTimeLot)
                            {
                                drTmp[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                            }
                            if (hasTimeSlot)
                            {
                                drTmp[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                            }
                            dtUpSideLCL1.Rows.Add(drTmp);
                        }
                        else if (string.IsNullOrEmpty(sLCL1) && !string.IsNullOrEmpty(sUCL1))
                        {
                            //DOWN SIDE CONTROL
                            curControlStatus1 = Definition.BLOB_FIELD_NAME_PARAM_UCL_1;

                            if (!curControlStatus1.Equals(preControlStatus1))
                            {
                                dtDownSideLCL1 = _dsSpec.Tables[seriesName].Clone();
                                dtDownSideLCL1.TableName = seriesName + SUpperControlLimit;
                                downSideControlList.Add(dtDownSideLCL1);

                                preControlStatus1 = curControlStatus1;
                            }

                            DataRow drTmp = dtDownSideLCL1.NewRow();
                            drTmp[Definition.BLOB_FIELD_NAME_PARAM_LCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1];
                            drTmp[Definition.BLOB_FIELD_NAME_PARAM_UCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL_1];
                            drTmp[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                            if (hasTimeLot)
                            {
                                drTmp[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                            }
                            if (hasTimeSlot)
                            {
                                drTmp[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                            }
                            dtDownSideLCL1.Rows.Add(drTmp);
                        }

                        #endregion : Control Limit

                        #region : Spec Limit

                        //SPLIT SPEC DATA
                        if (!string.IsNullOrEmpty(sLSL1) && !string.IsNullOrEmpty(sUSL1))
                        {
                            //BOTH SPEC
                            curSpecStatus1 = Definition.BLOB_FIELD_NAME_PARAM_LSL_1 + Definition.BLOB_FIELD_NAME_PARAM_USL_1;

                            if (!curSpecStatus1.Equals(preSpecStatus1))
                            {
                                dtLSL1 = _dsSpec.Tables[seriesName].Clone();
                                dtLSL1.TableName = seriesName + SSpecLimit;
                                bothSpecList.Add(dtLSL1);

                                preSpecStatus1 = curSpecStatus1;
                            }

                            DataRow drTmpLSL = dtLSL1.NewRow();
                            drTmpLSL[Definition.BLOB_FIELD_NAME_PARAM_LSL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1];
                            drTmpLSL[Definition.BLOB_FIELD_NAME_PARAM_USL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1];
                            drTmpLSL[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                            if (hasTimeLot)
                            {
                                drTmpLSL[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                            }
                            if (hasTimeSlot)
                            {
                                drTmpLSL[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                            }
                            dtLSL1.Rows.Add(drTmpLSL);
                        }
                        else if (!string.IsNullOrEmpty(sLSL1) && string.IsNullOrEmpty(sUSL1))
                        {
                            //UP SIDE SPEC
                            curSpecStatus1 = Definition.BLOB_FIELD_NAME_PARAM_LSL_1;

                            if (!curSpecStatus1.Equals(preSpecStatus1))
                            {
                                dtUpSideLSL1 = _dsSpec.Tables[seriesName].Clone();
                                dtUpSideLSL1.TableName = seriesName + SLowerSpecLimit;
                                upSideSpecList.Add(dtUpSideLSL1);

                                preSpecStatus1 = curSpecStatus1;
                            }

                            DataRow drTmp = dtUpSideLSL1.NewRow();
                            drTmp[Definition.BLOB_FIELD_NAME_PARAM_LSL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1];
                            drTmp[Definition.BLOB_FIELD_NAME_PARAM_USL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1];
                            drTmp[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                            if (hasTimeLot)
                            {
                                drTmp[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                            }
                            if (hasTimeSlot)
                            {
                                drTmp[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                            }
                            dtUpSideLSL1.Rows.Add(drTmp);
                        }
                        else if (string.IsNullOrEmpty(sLSL1) && !string.IsNullOrEmpty(sUSL1))
                        {
                            //DOWN SIDE SPEC
                            curSpecStatus1 = Definition.BLOB_FIELD_NAME_PARAM_USL_1;

                            if (!curSpecStatus1.Equals(preSpecStatus1))
                            {
                                dtDownSideLSL1 = _dsSpec.Tables[seriesName].Clone();
                                dtDownSideLSL1.TableName = seriesName + SUpperSpecLimit;
                                downSideSpecList.Add(dtDownSideLSL1);

                                preSpecStatus1 = curSpecStatus1;
                            }

                            DataRow drTmp = dtDownSideLSL1.NewRow();
                            drTmp[Definition.BLOB_FIELD_NAME_PARAM_LSL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1];
                            drTmp[Definition.BLOB_FIELD_NAME_PARAM_USL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1];
                            drTmp[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                            if (hasTimeLot)
                            {
                                drTmp[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                            }
                            if (hasTimeSlot)
                            {
                                drTmp[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                            }
                            dtDownSideLSL1.Rows.Add(drTmp);
                        }

                        #endregion : Spec Limit

                        #region : Target

                        DataRow drTmpTarget = dtTarget1.NewRow();
                        drTmpTarget[Definition.BLOB_FIELD_NAME_PARAM_TARGET] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET_1];
                        string tmpTargetValue = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET_1].ToString();

                        if (tmpTargetValue.Trim().Length > 0)
                        {
                            drTmpTarget[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
                            if (hasTimeLot)
                            {
                                drTmpTarget[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
                            }
                            if (hasTimeSlot)
                            {
                                drTmpTarget[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
                            }
                            dtTarget1.Rows.Add(drTmpTarget);
                        }

                        #endregion : Target
                    }

                    #endregion : Exist Multi-Spec

                    #region : No-Exist Multi-Spec

                    else
                    {
                        if (isFirstMulti)
                        {
                            //TARGET
                            dtTarget1 = _dsSpec.Tables[seriesName].Clone();
                            dtTarget1.TableName = targetSeriesName;
                            specTargetList.Add(dtTarget1);

                            //CONTROL
                            if (preControlStatus1.Equals(Definition.BLOB_FIELD_NAME_PARAM_LCL_1 + Definition.BLOB_FIELD_NAME_PARAM_UCL_1))
                            {
                                //BOTH CONTROL
                                dtLCL1 = _dsSpec.Tables[seriesName].Clone();
                                dtLCL1.TableName = seriesName + SControlLimit;
                                bothControlList.Add(dtLCL1);

                                preControlStatus1 = string.Empty;
                            }
                            else if (preControlStatus1.Equals(Definition.BLOB_FIELD_NAME_PARAM_LCL_1))
                            {
                                //UP SIDE CONTROL
                                dtUpSideLCL1 = _dsSpec.Tables[seriesName].Clone();
                                dtUpSideLCL1.TableName = seriesName + SLowerControlLimit;
                                upSideControlList.Add(dtUpSideLCL1);

                                preControlStatus1 = string.Empty;
                            }
                            else if (preControlStatus1.Equals(Definition.BLOB_FIELD_NAME_PARAM_UCL_1))
                            {
                                //DOWN SIDE CONTROL
                                dtDownSideLCL1 = _dsSpec.Tables[seriesName].Clone();
                                dtDownSideLCL1.TableName = seriesName + SUpperControlLimit;
                                downSideControlList.Add(dtDownSideLCL1);

                                preControlStatus1 = string.Empty;
                            }

                            //SPEC
                            if (preSpecStatus1.Equals(Definition.BLOB_FIELD_NAME_PARAM_LSL_1 + Definition.BLOB_FIELD_NAME_PARAM_USL_1))
                            {
                                //BOTH SPEC
                                dtLSL1 = _dsSpec.Tables[seriesName].Clone();
                                dtLSL1.TableName = seriesName + SSpecLimit;
                                bothSpecList.Add(dtLSL1);

                                preSpecStatus1 = string.Empty;
                            }
                            else if (preSpecStatus1.Equals(Definition.BLOB_FIELD_NAME_PARAM_LSL_1))
                            {
                                //UP SIDE SPEC
                                dtUpSideLSL1 = _dsSpec.Tables[seriesName].Clone();
                                dtUpSideLSL1.TableName = seriesName + SLowerSpecLimit;
                                upSideSpecList.Add(dtUpSideLSL1);

                                preSpecStatus1 = string.Empty;
                            }
                            else if (preSpecStatus1.Equals(Definition.BLOB_FIELD_NAME_PARAM_USL_1))
                            {
                                //DOWN SIDE SPEC
                                dtDownSideLSL1 = _dsSpec.Tables[seriesName].Clone();
                                dtDownSideLSL1.TableName = seriesName + SUpperSpecLimit;
                                downSideSpecList.Add(dtDownSideLSL1);

                                preSpecStatus1 = string.Empty;
                            }

                            isFirstMulti = false;
                        }
                    }

                    #endregion : No-Exist Multi-Spec
                }

                #endregion : Multi-Spec Check
            }

            // 분류한 spec data를 SeriesInfo 로 표현.
            int totalSpecSeriesCount =
                specTargetList.Count + bothControlList.Count + upSideControlList.Count + downSideControlList.Count
                + bothSpecList.Count + upSideSpecList.Count + downSideSpecList.Count;

            ArrayList seriesList = new ArrayList(totalSpecSeriesCount);
            DataTable dtSeries;

            string sXColumn = bcht_UnitedChart.GetSeriesInfo(series).XColumn;

            for (int i = 0; i < specTargetList.Count; i++)
            {
                dtSeries = specTargetList[i] as DataTable;
                if (dtSeries == null || dtSeries.Rows.Count == 0)
                {
                    continue; // data가 없는 series는 삭제
                }

                siTarget = new SeriesInfo();
                siTarget.SeriesType = typeof(ExtremeBFastLine);
                siTarget.XColumn = sXColumn;
                siTarget.YColumn = Definition.BLOB_FIELD_NAME_PARAM_TARGET;
                siTarget.SeriesData = dtSeries;
                siTarget.ShowLegend = false;
                siTarget.SeriesColor = Color.Blue;
                siTarget.ToolTipInfo = null;
                siTarget.Group = groupName;
                siTarget.YUnit = UNIT_MARK;
                siTarget.SeriesMakeUp = new LineMakeUp(bcht_UnitedChart.Chart, Color.Blue);
                siTarget.IsExcelExport = false;
                seriesList.Add(siTarget);
            }

            for (int i = 0; i < bothControlList.Count; i++)
            {
                dtSeries = bothControlList[i] as DataTable;
                if (dtSeries == null || dtSeries.Rows.Count == 0)
                {
                    continue;
                }

                siLclUcl = new SeriesInfo();
                siLclUcl.SeriesType = typeof(ExtremeBFastHighLow);
                siLclUcl.XColumn = sXColumn;
                siLclUcl.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                siLclUcl.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                siLclUcl.SeriesData = dtSeries;
                siLclUcl.ShowLegend = false;
                siLclUcl.SeriesColor = Color.Green;   //Color.FromArgb(108, 214, 2);
                siLclUcl.ToolTipInfo = null;
                siLclUcl.Group = groupName;
                siLclUcl.YUnit = UNIT_MARK;
                siLclUcl.IsClickBackGround = true;
                siLclUcl.SeriesMakeUp = new HighLowMakeUp(bcht_UnitedChart.Chart, Color.Green);
                siLclUcl.IsExcelExport = false;
                seriesList.Add(siLclUcl);
            }

            for (int i = 0; i < bothSpecList.Count; i++)
            {
                dtSeries = bothSpecList[i] as DataTable;
                if (dtSeries == null || dtSeries.Rows.Count == 0)
                {
                    continue;
                }

                siLslUsl = new SeriesInfo();
                siLslUsl.SeriesType = typeof(ExtremeBFastHighLow);
                siLslUsl.XColumn = sXColumn;
                siLslUsl.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                siLslUsl.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                siLslUsl.SeriesData = dtSeries;
                siLslUsl.ShowLegend = false;
                siLslUsl.SeriesColor = Color.Yellow;  //Color.FromArgb(255, 232, 12);
                siLslUsl.ToolTipInfo = null;
                siLslUsl.Group = groupName;
                siLslUsl.YUnit = UNIT_MARK;
                siLslUsl.IsClickBackGround = true;
                siLslUsl.SeriesMakeUp = new HighLowMakeUp(bcht_UnitedChart.Chart, Color.Yellow);
                siLslUsl.IsExcelExport = false;
                seriesList.Add(siLslUsl);
            }

            //UP SIDE CONTROL
            for (int i = 0; i < upSideControlList.Count; i++)
            {
                dtSeries = upSideControlList[i] as DataTable;
                if (dtSeries == null || dtSeries.Rows.Count == 0)
                {
                    continue;
                }

                siLclUcl = new SeriesInfo();
                siLclUcl.SeriesType = typeof(Area);
                siLclUcl.XColumn = sXColumn;
                siLclUcl.X2Column = sXColumn;
                siLclUcl.YColumn = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                siLclUcl.SeriesData = dtSeries;
                siLclUcl.ShowLegend = false;
                siLclUcl.SeriesColor = Color.Green;   //Color.FromArgb(108, 214, 2);
                siLclUcl.ToolTipInfo = null;
                siLclUcl.Group = groupName;
                siLclUcl.YUnit = UNIT_MARK;
                siLclUcl.IsClickBackGround = true;
                siLclUcl.IsExcelExport = false;
                seriesList.Add(siLclUcl);
            }

            //DOWN SIDE CONTROL
            for (int i = 0; i < downSideControlList.Count; i++)
            {
                dtSeries = downSideControlList[i] as DataTable;
                if (dtSeries == null || dtSeries.Rows.Count == 0)
                {
                    continue;
                }

                siLclUcl = new SeriesInfo();
                siLclUcl.SeriesType = typeof(Area);
                siLclUcl.XColumn = sXColumn;
                siLclUcl.X2Column = sXColumn;
                siLclUcl.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                siLclUcl.SeriesData = dtSeries;
                siLclUcl.ShowLegend = false;
                siLclUcl.SeriesColor = Color.Green;   //Color.FromArgb(108, 214, 2);
                siLclUcl.ToolTipInfo = null;
                siLclUcl.Group = groupName;
                siLclUcl.YUnit = UNIT_MARK;
                siLclUcl.IsClickBackGround = true;
                siLclUcl.IsExcelExport = false;
                seriesList.Add(siLclUcl);
            }

            //UP SIDE SPEC
            for (int i = 0; i < upSideSpecList.Count; i++)
            {
                dtSeries = upSideSpecList[i] as DataTable;
                if (dtSeries == null || dtSeries.Rows.Count == 0)
                {
                    continue;
                }

                siLclUcl = new SeriesInfo();
                siLclUcl.SeriesType = typeof(Area);
                siLclUcl.XColumn = sXColumn;
                siLclUcl.X2Column = sXColumn;
                siLclUcl.YColumn = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                siLclUcl.SeriesData = dtSeries;
                siLclUcl.ShowLegend = false;
                siLclUcl.SeriesColor = Color.Yellow;   //Color.FromArgb(108, 214, 2);
                siLclUcl.ToolTipInfo = null;
                siLclUcl.Group = groupName;
                siLclUcl.YUnit = UNIT_MARK;
                siLclUcl.IsClickBackGround = true;
                siLclUcl.IsExcelExport = false;
                seriesList.Add(siLclUcl);
            }

            //DOWN SIDE SPEC
            for (int i = 0; i < downSideSpecList.Count; i++)
            {
                dtSeries = downSideSpecList[i] as DataTable;
                if (dtSeries == null || dtSeries.Rows.Count == 0)
                {
                    continue;
                }

                siLclUcl = new SeriesInfo();
                siLclUcl.SeriesType = typeof(Area);
                siLclUcl.XColumn = sXColumn;
                siLclUcl.X2Column = sXColumn;
                siLclUcl.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                siLclUcl.SeriesData = dtSeries;
                siLclUcl.ShowLegend = false;
                siLclUcl.SeriesColor = Color.Yellow;   //Color.FromArgb(108, 214, 2);
                siLclUcl.ToolTipInfo = null;
                siLclUcl.Group = groupName;
                siLclUcl.YUnit = UNIT_MARK;
                siLclUcl.IsClickBackGround = true;
                siLclUcl.IsExcelExport = false;
                seriesList.Add(siLclUcl);
            }

            // Return Series
            return (SeriesInfo[])seriesList.ToArray(typeof(SeriesInfo));
        }

        #region 안씀

        //public void DrawSeriesSpec(string seriesName, bool showMsg)
        //{
        //    try
        //    {
        //        if (showMsg)
        //        {
        //            MsgShow("LOADING DATA");
        //        }

        //        ArrayList specTargetList = new ArrayList();
        //        ArrayList specLCLList = new ArrayList();
        //        ArrayList specLSLList = new ArrayList();
        //        ArrayList specTarget1List = new ArrayList();
        //        ArrayList specLCL1List = new ArrayList();
        //        ArrayList specLSL1List = new ArrayList();

        //        //bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = true;
        //        bool IsSpec = false;
        //        bool IsSpec_1 = false;

        //        string groupName = "";

        //        // 2009.10.13.Sean. [DrawSeriesSpec with slotToSlot mode in LotHistory]
        //        //groupName = bcht_UnitedChart.GetSeriesInfo(bcht_UnitedChart.GetSeriesByName(seriesName)).Group;
        //        Steema.TeeChart.Styles.Series series = null;
        //        try
        //        {
        //            series = bcht_UnitedChart.GetSeriesByName(seriesName);

        //            if (series == null)
        //                return;

        //            groupName = bcht_UnitedChart.GetSeriesInfo(series).Group;
        //        }
        //        catch (Exception ex)
        //        {
        //            // 2009.10.13.Sean.
        //            // chart 변환 등으로 series 가 변경되면 spec 그릴 series를 찾을 수 없는 상황 발생.
        //            // series가 하나인 경우에는 해당 series에 대한 spec을 그린다.
        //            try
        //            {
        //                List<Steema.TeeChart.Styles.Series> seriesAll = bcht_UnitedChart.GetAllSeries();
        //                if (seriesAll.Count == 1)
        //                {
        //                    series = seriesAll[0];
        //                    groupName = bcht_UnitedChart.GetSeriesInfo(series).Group;
        //                    seriesName = series.Title;
        //                }
        //                else
        //                {
        //                    throw new Exception("Cannot resolve series name - " + seriesName);
        //                }
        //            }
        //            catch (Exception innerEx)
        //            {
        //                throw new Exception("Cannot resolve series name - " + seriesName);
        //            }
        //        }

        //        DataSet ds = new DataSet();
        //        //ds.Merge(ds_Spec.Tables[seriesName].Select("TARGET IS NOT NULL"));
        //        ds.Merge(ds_Spec.Tables[seriesName].Select(""));

        //        // Target Value가 없는 경우에 대한 Test를 위해서
        //        //for (int i = 0; i < ds_Spec.Tables[0].Rows.Count; i++)
        //        //{
        //        //    ds_Spec.Tables[0].Rows[i]["TARGET"] = "";
        //        //}

        //        //
        //        SeriesInfo si_Target = new SeriesInfo();
        //        SeriesInfo si_LCL_UCL = new SeriesInfo();
        //        SeriesInfo si_LSL_USL = new SeriesInfo();

        //        SeriesInfo si_Target_1 = new SeriesInfo();
        //        SeriesInfo si_LCL_UCL_1 = new SeriesInfo();
        //        SeriesInfo si_LSL_USL_1 = new SeriesInfo();

        //        //int SelectSeriesIndex = -1;
        //        //int SeriesCount = bcht_UnitedChart.Chart.Series.Count;

        //        //for (int i = 0; i < SeriesCount; i++)
        //        //{
        //        //    if (bcht_UnitedChart.Chart.Series[i].Title == seriesName)
        //        //    {
        //        //        SelectSeriesIndex = i;
        //        //        i = SeriesCount;
        //        //    }
        //        //}

        //        //Steema.TeeChart.Styles.Series si = null;
        //        //if (SelectSeriesIndex >= 0)
        //        //    si = bcht_UnitedChart.Chart.Series[SelectSeriesIndex];
        //        //else
        //        //    return;

        //        Steema.TeeChart.Styles.Series si = series;

        //        //--

        //        bool bSecondSpecExist = false;

        //        //
        //        //string specSeriesName = seriesName + "_Spec";
        //        //string specSeriesName_1 = seriesName + "_Spec_1";

        //        string specSeriesName = seriesName + sSpecLimit;
        //        string controlSeriesName = seriesName + sControlLimit;
        //        string targetSeriesName = seriesName + sTargetLimit;

        //        string specSeriesName_1 = seriesName + sSpecLimit + "_1";
        //        string controlSeriesName_1 = seriesName + sControlLimit + "_1";
        //        string targetSeriesName_1 = seriesName + sTargetLimit + "_1";
        //        //--

        //        DataTable dt = new DataTable();
        //        dt = ds_Spec.Tables[seriesName].Clone();
        //        dt.TableName = specSeriesName;

        //        if (ds.Tables.Count != 0)
        //        {
        //            bool Isfirst = true;
        //            bool IsFirst_1 = true;

        //            int RowCount = ds_Spec.Tables[seriesName].Rows.Count;

        //            // series data 를 spec 종류별로 저장.
        //            //DataTable dtTarget = ds_Spec.Tables[seriesName].Clone();
        //            //dtTarget.TableName = specSeriesName;
        //            //specTargetList.Add(dtTarget);
        //            //DataTable dtLCL = ds_Spec.Tables[seriesName].Clone();
        //            //dtLCL.TableName = specSeriesName;
        //            //specLCLList.Add(dtLCL);
        //            //DataTable dtLSL = ds_Spec.Tables[seriesName].Clone();
        //            //dtLSL.TableName = specSeriesName;
        //            //specLSLList.Add(dtLSL);

        //            //DataTable dtTarget1 = ds_Spec.Tables[seriesName].Clone();
        //            //dtTarget1.TableName = specSeriesName_1;
        //            //specTarget1List.Add(dtTarget1);
        //            //DataTable dtLCL1 = ds_Spec.Tables[seriesName].Clone();
        //            //dtLCL1.TableName = specSeriesName_1;
        //            //specLCL1List.Add(dtLCL1);
        //            //DataTable dtLSL1 = ds_Spec.Tables[seriesName].Clone();
        //            //dtLSL1.TableName = specSeriesName_1;
        //            //specLSL1List.Add(dtLSL1);

        //            DataTable dtTarget = ds_Spec.Tables[seriesName].Clone();
        //            dtTarget.TableName = targetSeriesName;
        //            specTargetList.Add(dtTarget);

        //            DataTable dtLCL = ds_Spec.Tables[seriesName].Clone();
        //            dtLCL.TableName = controlSeriesName;
        //            specLCLList.Add(dtLCL);

        //            DataTable dtLSL = ds_Spec.Tables[seriesName].Clone();
        //            dtLSL.TableName = specSeriesName;
        //            specLSLList.Add(dtLSL);

        //            DataTable dtTarget1 = ds_Spec.Tables[seriesName].Clone();
        //            dtTarget1.TableName = targetSeriesName_1;
        //            specTarget1List.Add(dtTarget1);
        //            DataTable dtLCL1 = ds_Spec.Tables[seriesName].Clone();
        //            dtLCL1.TableName = controlSeriesName_1;
        //            specLCL1List.Add(dtLCL1);
        //            DataTable dtLSL1 = ds_Spec.Tables[seriesName].Clone();
        //            dtLSL1.TableName = specSeriesName_1;
        //            specLSL1List.Add(dtLSL1);
        //            //--

        //            // 2009.09.16.Sean. [Enabling Spec for StepToStep]
        //            // field "Time"을 Definition.BLOB_FIELD_NAME_TIME 로 변경.
        //            // field Definition.BLOB_FIELD_NAME_TIME_LOT 값 복사 추가 - step to step 용.
        //            bool hasTimeLot = dtTarget.Columns.Contains(Definition.BLOB_FIELD_NAME_TIME_LOT);
        //            bool hasTimeSlot = dtTarget.Columns.Contains(Definition.BLOB_FIELD_NAME_TIME_SLOT);

        //            if (ds_Spec.Tables[seriesName].Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET_1))
        //                bSecondSpecExist = true;

        //            //2010.02.11 by Zoe : USL, UCL, TARGET, LCL, LSL 이 모두 없을 때만 Spec drawing을 제외시킨다.
        //            for (int i = 0; i < RowCount; i++)
        //            {
        //                System.Console.WriteLine(i);
        //                if (ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_TARGET].ToString() == ""
        //                    && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString() == ""
        //                    && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString() == ""
        //                    && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString() == ""
        //                    && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_USL].ToString() == "")
        //                {
        //                    IsSpec = false;
        //                }
        //                else
        //                {
        //                    IsSpec = true;
        //                    Isfirst = true;
        //                }
        //                //IsSpec = true;
        //                //Isfirst = true;

        //                if (bSecondSpecExist)
        //                {
        //                    if (ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_TARGET].ToString() == ""
        //                        && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString() == ""
        //                        && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString() == ""
        //                        && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString() == ""
        //                        && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_USL].ToString() == "")
        //                    {
        //                        IsSpec_1 = false;
        //                    }
        //                    else
        //                    {
        //                        IsSpec_1 = true;
        //                        IsFirst_1 = true;
        //                    }
        //                    //IsSpec_1 = true;
        //                    //IsFirst_1 = true;
        //                }

        //                if (IsSpec)
        //                {
        //                    DataRow drSeries = (DataRow)ds_Spec.Tables[seriesName].Rows[i];

        //                    string sTarget = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET].ToString();

        //                    string sLCL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString();
        //                    string sUCL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString();
        //                    string sLSL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString();
        //                    string sUSL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL].ToString();
        //                    string sLHL = "";
        //                    string sUHL = "";

        //                    if (sLCL == "" && sUCL != "")
        //                    {
        //                        if (sLSL == "")
        //                        {
        //                            sLCL = bcht_UnitedChart.Chart.Axes.Left.Minimum.ToString();
        //                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL] = bcht_UnitedChart.Chart.Axes.Left.Minimum;
        //                        }
        //                        else
        //                        {
        //                            sLCL = sLSL;
        //                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL] = double.Parse(sLCL);
        //                        }

        //                    }
        //                    else if (sLCL != "" && sUCL == "")
        //                    {
        //                        if (sUSL == "")
        //                        {
        //                            sUCL = bcht_UnitedChart.Chart.Axes.Left.Maximum.ToString();
        //                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
        //                        }
        //                        else
        //                        {
        //                            sUCL = sUSL;
        //                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL] = double.Parse(sUCL);
        //                        }
        //                    }

        //                    if (sLSL == "" && sUSL != "")
        //                    {
        //                        sLSL = bcht_UnitedChart.Chart.Axes.Left.Minimum.ToString();
        //                        drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL] = bcht_UnitedChart.Chart.Axes.Left.Minimum;

        //                    }
        //                    else if (sLSL != "" && sUSL == "")
        //                    {
        //                        sUSL = bcht_UnitedChart.Chart.Axes.Left.Maximum.ToString();
        //                        drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
        //                    }

        //                    Hashtable htSpecData = new Hashtable();
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_TARGET, sTarget);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_LHL, sLHL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_LSL, sLSL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_LCL, sLCL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_UCL, sUCL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_USL, sUSL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_UHL, sUHL);

        //                    Hashtable htAdjustedSpecData = GetSpecSeriesData(htSpecData);

        //                    sTarget = htAdjustedSpecData[Definition.COL_HEADER_KEY_TARGET].ToString();
        //                    sLSL = htAdjustedSpecData[Definition.COL_HEADER_KEY_LSL].ToString();
        //                    sLCL = htAdjustedSpecData[Definition.COL_HEADER_KEY_LCL].ToString();
        //                    sUCL = htAdjustedSpecData[Definition.COL_HEADER_KEY_UCL].ToString();
        //                    sUSL = htAdjustedSpecData[Definition.COL_HEADER_KEY_USL].ToString();

        //                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL] = sLCL;
        //                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL] = sUCL;
        //                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL] = sLSL;
        //                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL] = sUSL;

        //                    if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL))
        //                    {
        //                        if (ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString() != "" && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString() != "")
        //                        {
        //                            //si_LCL_UCL.AddOneDataRowView(drSeries, LCL_UCL);
        //                            DataRow drTmpLCL = dtLCL.NewRow();
        //                            drTmpLCL[Definition.BLOB_FIELD_NAME_PARAM_LCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL];
        //                            drTmpLCL[Definition.BLOB_FIELD_NAME_PARAM_UCL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL];
        //                            //drTmpLCL["Time"] = drSeries["Time"];
        //                            // 2009.09.16.Sean. [Enabling Spec for StepToStep]
        //                            drTmpLCL[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
        //                            if (hasTimeLot) drTmpLCL[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
        //                            if (hasTimeSlot) drTmpLCL[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
        //                            dtLCL.Rows.Add(drTmpLCL);
        //                        }
        //                    }
        //                    if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL))
        //                    {
        //                        if (ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString() != "" && ds_Spec.Tables[seriesName].Rows[i][Definition.BLOB_FIELD_NAME_PARAM_USL].ToString() != "")
        //                        {
        //                            //si_LSL_USL.AddOneDataRowView(drSeries, LSL_USL);
        //                            DataRow drTmpLSL = dtLSL.NewRow();
        //                            drTmpLSL[Definition.BLOB_FIELD_NAME_PARAM_LSL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL];
        //                            drTmpLSL[Definition.BLOB_FIELD_NAME_PARAM_USL] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL];
        //                            //drTmpLSL["Time"] = drSeries["Time"];
        //                            // 2009.09.16.Sean. [Enabling Spec for StepToStep]
        //                            drTmpLSL[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
        //                            if (hasTimeLot) drTmpLSL[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
        //                            if (hasTimeSlot) drTmpLSL[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
        //                            dtLSL.Rows.Add(drTmpLSL);
        //                        }
        //                    }
        //                    if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET))
        //                    {
        //                        //si_Target.AddOneDataRowView(drSeries, TARGET);
        //                        DataRow drTmpTarget = dtTarget.NewRow();
        //                        drTmpTarget[Definition.BLOB_FIELD_NAME_PARAM_TARGET] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET];
        //                        //drTmpTarget["Time"] = drSeries["Time"];
        //                        string tmpTargetValue = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET].ToString();

        //                        if (tmpTargetValue.Trim().Length > 0)
        //                        {
        //                            // 2009.09.16.Sean. [Enabling Spec for StepToStep]
        //                            drTmpTarget[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
        //                            if (hasTimeLot) drTmpTarget[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
        //                            if (hasTimeSlot) drTmpTarget[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];

        //                            dtTarget.Rows.Add(drTmpTarget);
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    if (Isfirst)
        //                    {
        //                        dt = new DataTable();
        //                        dt = ds_Spec.Tables[seriesName].Clone();
        //                        dt.TableName = specSeriesName;

        //                        if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET))
        //                        {
        //                            dtTarget = ds_Spec.Tables[seriesName].Clone();
        //                            //dtTarget.TableName = specSeriesName;
        //                            dtTarget.TableName = targetSeriesName;
        //                            specTargetList.Add(dtTarget);

        //                        }
        //                        if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL))
        //                        {
        //                            dtLCL = ds_Spec.Tables[seriesName].Clone();
        //                            //dtLCL.TableName = specSeriesName;
        //                            dtLCL.TableName = controlSeriesName;
        //                            specLCLList.Add(dtLCL);
        //                        }
        //                        if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL))
        //                        {
        //                            dtLSL = ds_Spec.Tables[seriesName].Clone();
        //                            dtLSL.TableName = specSeriesName;
        //                            specLSLList.Add(dtLSL);
        //                        }
        //                        Isfirst = false;
        //                    }
        //                }

        //                if (IsSpec_1)
        //                {
        //                    DataRow drSeries = (DataRow)ds_Spec.Tables[seriesName].Rows[i];

        //                    string sTarget = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET_1].ToString();
        //                    string sLCL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL_1].ToString();
        //                    string sUCL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL_1].ToString();
        //                    string sLSL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1].ToString();
        //                    string sUSL = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1].ToString();
        //                    string sLHL = "";
        //                    string sUHL = "";

        //                    if (sLCL == "" && sUCL != "")
        //                    {
        //                        if (sLSL == "")
        //                        {
        //                            sLCL = bcht_UnitedChart.Chart.Axes.Left.Minimum.ToString();
        //                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL_1] = bcht_UnitedChart.Chart.Axes.Left.Minimum;
        //                        }
        //                        else
        //                        {
        //                            sLCL = sLSL;
        //                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL_1] = double.Parse(sLCL);
        //                        }

        //                    }
        //                    else if (sLCL != "" && sUCL == "")
        //                    {
        //                        if (sUSL == "")
        //                        {
        //                            sUCL = bcht_UnitedChart.Chart.Axes.Left.Maximum.ToString();
        //                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL_1] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
        //                        }
        //                        else
        //                        {
        //                            sUCL = sUSL;
        //                            drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL_1] = double.Parse(sUCL);
        //                        }
        //                    }

        //                    if (sLSL == "" && sUSL != "")
        //                    {
        //                        sLSL = bcht_UnitedChart.Chart.Axes.Left.Minimum.ToString();
        //                        drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1] = bcht_UnitedChart.Chart.Axes.Left.Minimum;

        //                    }
        //                    else if (sLSL != "" && sUSL == "")
        //                    {
        //                        sUSL = bcht_UnitedChart.Chart.Axes.Left.Maximum.ToString();
        //                        drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
        //                    }

        //                    Hashtable htSpecData = new Hashtable();
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_TARGET, sTarget);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_LHL, sLHL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_LSL, sLSL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_LCL, sLCL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_UCL, sUCL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_USL, sUSL);
        //                    htSpecData.Add(Definition.COL_HEADER_KEY_UHL, sUHL);

        //                    Hashtable htAdjustedSpecData = GetSpecSeriesData(htSpecData);

        //                    sTarget = htAdjustedSpecData[Definition.COL_HEADER_KEY_TARGET].ToString();
        //                    sLSL = htAdjustedSpecData[Definition.COL_HEADER_KEY_LSL].ToString();
        //                    sLCL = htAdjustedSpecData[Definition.COL_HEADER_KEY_LCL].ToString();
        //                    sUCL = htAdjustedSpecData[Definition.COL_HEADER_KEY_UCL].ToString();
        //                    sUSL = htAdjustedSpecData[Definition.COL_HEADER_KEY_USL].ToString();

        //                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL_1] = sLCL;
        //                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL_1] = sUCL;
        //                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1] = sLSL;
        //                    drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1] = sUSL;

        //                    if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL_1))
        //                    {
        //                        //if (sLCL.Length > 0 && sUCL.Length > 0)
        //                        //si_LCL_UCL_1.AddOneDataRowView(drSeries, LCL_UCL_1);
        //                        if (sLCL.Length > 0 && sUCL.Length > 0)
        //                        {
        //                            DataRow drTmpLCL1 = dtLCL1.NewRow();//drSeries;//
        //                            drTmpLCL1[Definition.BLOB_FIELD_NAME_PARAM_LCL_1] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LCL_1];
        //                            drTmpLCL1[Definition.BLOB_FIELD_NAME_PARAM_UCL_1] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_UCL_1];
        //                            //drTmpLCL1["Time"] = drSeries["Time"];
        //                            // 2009.09.16.Sean. [Enabling Spec for StepToStep]
        //                            drTmpLCL1[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
        //                            if (hasTimeLot) drTmpLCL1[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
        //                            if (hasTimeSlot) drTmpLCL1[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
        //                            dtLCL1.Rows.Add(drTmpLCL1);
        //                        }
        //                    }
        //                    if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL_1))
        //                    {
        //                        //if (sLSL.Length > 0 && sUSL.Length > 0)
        //                        //    si_LSL_USL_1.AddOneDataRowView(drSeries, LSL_USL_1);
        //                        if (sLSL.Length > 0 && sUSL.Length > 0)
        //                        {
        //                            DataRow drTmpLSL1 = dtLSL1.NewRow(); //drSeries;//
        //                            drTmpLSL1[Definition.BLOB_FIELD_NAME_PARAM_LSL_1] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_LSL_1];
        //                            drTmpLSL1[Definition.BLOB_FIELD_NAME_PARAM_USL_1] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_USL_1];
        //                            //drTmpLSL1["Time"] = drSeries["Time"];
        //                            // 2009.09.16.Sean. [Enabling Spec for StepToStep]
        //                            drTmpLSL1[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
        //                            if (hasTimeLot) drTmpLSL1[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
        //                            if (hasTimeSlot) drTmpLSL1[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
        //                            dtLSL1.Rows.Add(drTmpLSL1);
        //                        }
        //                    }
        //                    if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET_1))
        //                    {
        //                        //si_Target_1.AddOneDataRowView(drSeries, TARGET_1);
        //                        DataRow drTmpTarget1 = dtTarget1.NewRow(); //drSeries;//
        //                        drTmpTarget1[Definition.BLOB_FIELD_NAME_PARAM_TARGET_1] = drSeries[Definition.BLOB_FIELD_NAME_PARAM_TARGET_1];
        //                        //drTmpTarget1["Time"] = drSeries["Time"];
        //                        // 2009.09.16.Sean. [Enabling Spec for StepToStep]
        //                        drTmpTarget1[Definition.BLOB_FIELD_NAME_TIME] = drSeries[Definition.BLOB_FIELD_NAME_TIME];
        //                        if (hasTimeLot) drTmpTarget1[Definition.BLOB_FIELD_NAME_TIME_LOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_LOT];
        //                        if (hasTimeSlot) drTmpTarget1[Definition.BLOB_FIELD_NAME_TIME_SLOT] = drSeries[Definition.BLOB_FIELD_NAME_TIME_SLOT];
        //                        dtTarget1.Rows.Add(drTmpTarget1);
        //                    }
        //                }
        //                else
        //                {
        //                    if (IsFirst_1)
        //                    {
        //                        dt = new DataTable();
        //                        dt = ds_Spec.Tables[seriesName].Clone();
        //                        dt.TableName = specSeriesName_1;

        //                        if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET_1))
        //                        {
        //                            dtTarget1 = ds_Spec.Tables[seriesName].Clone();
        //                            //dtTarget1.TableName = specSeriesName_1;
        //                            dtTarget1.TableName = targetSeriesName_1;
        //                            specTarget1List.Add(dtTarget1);
        //                        }
        //                        if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL_1))
        //                        {
        //                            dtLCL1 = ds_Spec.Tables[seriesName].Clone();
        //                            //dtLCL1.TableName = specSeriesName_1;
        //                            dtLCL1.TableName = controlSeriesName_1;
        //                            specLCL1List.Add(dtLCL1);
        //                        }
        //                        if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL_1) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL_1))
        //                        {
        //                            dtLSL1 = ds_Spec.Tables[seriesName].Clone();
        //                            dtLSL1.TableName = specSeriesName_1;
        //                            specLSL1List.Add(dtLSL1);
        //                        }
        //                        IsFirst_1 = false;
        //                    }
        //                }

        //            }
        //        }

        //        // 분류한 spec data를 SeriesInfo 로 표현.
        //        int totalSpecSeriesCount =
        //            specTargetList.Count + specLCLList.Count + specLSLList.Count
        //            + specTarget1List.Count + specLCL1List.Count + specLSL1List.Count;
        //        ArrayList seriesList = new ArrayList(totalSpecSeriesCount);
        //        DataTable dtSeries = null;

        //        for (int i = 0; i < specTargetList.Count; i++)
        //        {
        //            dtSeries = specTargetList[i] as DataTable;
        //            if (dtSeries == null || dtSeries.Rows.Count == 0) continue; // data가 없는 series는 삭제
        //            si_Target = new SeriesInfo();
        //            si_Target.SeriesType = typeof(Steema.TeeChart.Styles.Line);
        //            si_Target.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
        //            si_Target.YColumn = Definition.BLOB_FIELD_NAME_PARAM_TARGET;
        //            si_Target.SeriesData = dtSeries;
        //            si_Target.ShowLegend = false;
        //            si_Target.SeriesColor = Color.Blue;
        //            si_Target.ToolTipInfo = null;
        //            si_Target.Group = groupName;
        //            si_Target.SeriesMakeUp = new LineMakeUp(bcht_UnitedChart.Chart, Color.Blue);
        //            seriesList.Add(si_Target);
        //        }

        //        for (int i = 0; i < specLCLList.Count; i++)
        //        {
        //            dtSeries = specLCLList[i] as DataTable;
        //            if (dtSeries == null || dtSeries.Rows.Count == 0) continue;
        //            si_LCL_UCL = new SeriesInfo();
        //            si_LCL_UCL.SeriesType = typeof(Steema.TeeChart.Styles.HighLow);
        //            si_LCL_UCL.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
        //            si_LCL_UCL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
        //            si_LCL_UCL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL;
        //            si_LCL_UCL.SeriesData = dtSeries;
        //            si_LCL_UCL.ShowLegend = false;
        //            si_LCL_UCL.SeriesColor = Color.Green;   //Color.FromArgb(108, 214, 2);
        //            si_LCL_UCL.ToolTipInfo = null;
        //            si_LCL_UCL.Group = groupName;
        //            si_LCL_UCL.SeriesMakeUp = new HighLowMakeUp(bcht_UnitedChart.Chart, Color.Green);
        //            seriesList.Add(si_LCL_UCL);
        //        }

        //        for (int i = 0; i < specLSLList.Count; i++)
        //        {
        //            dtSeries = specLSLList[i] as DataTable;
        //            if (dtSeries == null || dtSeries.Rows.Count == 0) continue;
        //            si_LSL_USL = new SeriesInfo();
        //            si_LSL_USL.SeriesType = typeof(Steema.TeeChart.Styles.HighLow);
        //            si_LSL_USL.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
        //            si_LSL_USL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
        //            si_LSL_USL.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL;
        //            si_LSL_USL.SeriesData = dtSeries;
        //            si_LSL_USL.ShowLegend = false;
        //            si_LSL_USL.SeriesColor = Color.Yellow;  //Color.FromArgb(255, 232, 12);
        //            si_LSL_USL.ToolTipInfo = null;
        //            si_LSL_USL.Group = groupName;
        //            si_LSL_USL.SeriesMakeUp = new HighLowMakeUp(bcht_UnitedChart.Chart, Color.Yellow);
        //            seriesList.Add(si_LSL_USL);
        //        }

        //        // spec 1
        //        for (int i = 0; i < specTarget1List.Count; i++)
        //        {
        //            dtSeries = specTarget1List[i] as DataTable;
        //            if (dtSeries == null || dtSeries.Rows.Count == 0) continue;
        //            si_Target_1 = new SeriesInfo();
        //            si_Target_1.SeriesType = typeof(Steema.TeeChart.Styles.Line);
        //            si_Target_1.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn; //Definition.CONDITION_KEY_TIME;
        //            si_Target_1.YColumn = Definition.BLOB_FIELD_NAME_PARAM_TARGET_1;
        //            si_Target_1.SeriesData = dtSeries;
        //            si_Target_1.ShowLegend = false;
        //            si_Target_1.SeriesColor = Color.Blue;
        //            si_Target_1.ToolTipInfo = null;
        //            si_Target_1.Group = groupName;
        //            si_Target_1.SeriesMakeUp = new LineMakeUp(bcht_UnitedChart.Chart, Color.Blue);
        //            seriesList.Add(si_Target_1);
        //        }
        //        for (int i = 0; i < specLCL1List.Count; i++)
        //        {
        //            dtSeries = specLCL1List[i] as DataTable;
        //            if (dtSeries == null || dtSeries.Rows.Count == 0) continue;
        //            si_LCL_UCL_1 = new SeriesInfo();
        //            si_LCL_UCL_1.SeriesType = typeof(Steema.TeeChart.Styles.HighLow);
        //            si_LCL_UCL_1.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn; //Definition.CONDITION_KEY_TIME;
        //            si_LCL_UCL_1.X2Column = bcht_UnitedChart.GetSeriesInfo(si).XColumn; //Definition.CONDITION_KEY_TIME;
        //            si_LCL_UCL_1.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL_1;
        //            si_LCL_UCL_1.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL_1;
        //            si_LCL_UCL_1.XColumnSorted = true;
        //            si_LCL_UCL_1.SeriesData = dtSeries;
        //            si_LCL_UCL_1.ShowLegend = false;
        //            si_LCL_UCL_1.SeriesColor = Color.Green;
        //            si_LCL_UCL_1.ToolTipInfo = null;
        //            si_LCL_UCL_1.Group = groupName;
        //            si_LCL_UCL_1.SeriesMakeUp = new HighLowMakeUp(bcht_UnitedChart.Chart, Color.Green);
        //            seriesList.Add(si_LCL_UCL_1);
        //        }

        //        for (int i = 0; i < specLSL1List.Count; i++)
        //        {
        //            dtSeries = specLSL1List[i] as DataTable;
        //            if (dtSeries == null || dtSeries.Rows.Count == 0) continue;
        //            si_LSL_USL_1 = new SeriesInfo();
        //            si_LSL_USL_1.SeriesType = typeof(Steema.TeeChart.Styles.HighLow);
        //            si_LSL_USL_1.XColumn = bcht_UnitedChart.GetSeriesInfo(si).XColumn; //Definition.CONDITION_KEY_TIME;
        //            si_LSL_USL_1.X2Column = bcht_UnitedChart.GetSeriesInfo(si).XColumn;
        //            si_LSL_USL_1.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL_1;
        //            si_LSL_USL_1.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL_1;
        //            si_LSL_USL_1.SeriesData = dtSeries;
        //            si_LSL_USL_1.ShowLegend = false;
        //            si_LSL_USL_1.SeriesColor = Color.Yellow;
        //            si_LSL_USL_1.ToolTipInfo = null;
        //            si_LSL_USL_1.Group = groupName;
        //            si_LSL_USL_1.SeriesMakeUp = new HighLowMakeUp(bcht_UnitedChart.Chart, Color.Yellow);
        //            seriesList.Add(si_LSL_USL_1);
        //        }

        //        // chart에 series add
        //        SeriesInfo[] seriesArr = (SeriesInfo[])seriesList.ToArray(typeof(SeriesInfo));
        //        bcht_UnitedChart.AddSeries(seriesArr);

        //        for (int i = 0; i < seriesArr.Length; i++)
        //        {
        //            //MoveTo(seriesArr[i].Series, i);

        //            series.Chart.Series.MoveTo(seriesArr[seriesArr.Length - 1 - i].Series, i);
        //        }

        //        //bcht_UnitedChart.ResetAllAxis();
        //        series.Chart.Axes.Left.AdjustMaxMin();
        //    }
        //    catch (Exception exec)
        //    {
        //        MessageBox.Show(exec.ToString());
        //        LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
        //    }
        //    finally
        //    {
        //        if (showMsg)
        //        {
        //            MsgClose();
        //        }
        //    }
        //}

        #endregion 안씀

        /// <summary>
        /// 지정된 차트에 MSPC Result Data 의 T2 Chart Spec 을 그립니다.
        /// </summary>
        /// <param name="seriesName">Spec 을 그릴 Series 의 Title</param>
        /// <param name="showMsg">Drawing Spec Progress Bar 표시 여부</param>
        public void DrawT2ResultSpec(string seriesName, bool showMsg)
        {
            try
            {
                if (showMsg)
                {
                    EESProgressBar.ShowProgress(this, "DRAWING SPEC", false);
                }

                Series series = null;
                SeriesInfo seriesInfo = null;
                string groupName = string.Empty;

                try
                {
                    if (!_dsSpec.Tables.Contains(seriesName))
                    {
                        return;
                    }

                    series = GetSeriesByName(seriesName);
                    if (series == null)
                    {
                        return;
                    }

                    seriesInfo = bcht_UnitedChart.GetSeriesInfo(series);
                    groupName = series.Title;
                }
                catch (Exception ex)
                {
                    try
                    {
                        List<Series> seriesAll = bcht_UnitedChart.GetAllSeries();
                        if (seriesAll.Count == 1)
                        {
                            series = seriesAll[0];
                            groupName = bcht_UnitedChart.GetSeriesInfo(series).Group;
                            seriesName = series.Title;
                        }
                        else
                        {
                            throw new Exception("Cannot resolve series name - " + seriesName);
                        }
                    }
                    catch (Exception innerEx)
                    {
                        throw new Exception("Cannot resolve series name - " + seriesName);
                    }
                }

                // Start
                DataTable specInfos = _dsSpec.Tables[seriesName];

                DataTable controlLimits = new DataTable();
                controlLimits.TableName = seriesName + SControlLimit;
                controlLimits.Columns.Add(Definition.BLOB_FIELD_NAME_TIME, typeof(DateTime));
                controlLimits.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_UCL, typeof(string));

                DataTable specLimits = new DataTable();
                specLimits.TableName = seriesName + SUpperSpecLimit;
                specLimits.Columns.Add(Definition.BLOB_FIELD_NAME_TIME, typeof(DateTime));
                specLimits.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_USL, typeof(string));

                DataTable hardLimits = new DataTable();
                hardLimits.TableName = seriesName + "_LowerHardLimit_Spec";
                hardLimits.Columns.Add(Definition.BLOB_FIELD_NAME_TIME, typeof(DateTime));
                hardLimits.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LHL, typeof(string));

                foreach (DataRow specLimit in specInfos.Rows)
                {
                    DataRow newControlData = controlLimits.NewRow();
                    newControlData[Definition.BLOB_FIELD_NAME_TIME] = specLimit["TIME"];
                    newControlData[Definition.BLOB_FIELD_NAME_PARAM_UCL] = specLimit["UCL"];
                    controlLimits.Rows.Add(newControlData);

                    DataRow newSpecData = specLimits.NewRow();
                    newSpecData[Definition.BLOB_FIELD_NAME_TIME] = specLimit["TIME"];
                    newSpecData[Definition.BLOB_FIELD_NAME_PARAM_USL] = specLimit["USL"];
                    specLimits.Rows.Add(newSpecData);

                    DataRow newHardData = hardLimits.NewRow();
                    newHardData[Definition.BLOB_FIELD_NAME_TIME] = specLimit["TIME"];
                    newHardData[Definition.BLOB_FIELD_NAME_PARAM_LHL] = specLimit["USL"];
                    hardLimits.Rows.Add(newHardData);
                }

                // UCL
                SeriesInfo seriesInfo_UCL = new SeriesInfo();
                seriesInfo_UCL.SeriesType = typeof(Area);
                seriesInfo_UCL.XColumn = Definition.BLOB_FIELD_NAME_TIME;
                seriesInfo_UCL.X2Column = Definition.BLOB_FIELD_NAME_TIME;
                seriesInfo_UCL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                seriesInfo_UCL.SeriesData = controlLimits;
                seriesInfo_UCL.ShowLegend = false;
                seriesInfo_UCL.SeriesColor = Color.Green;
                seriesInfo_UCL.ToolTipInfo = null;
                seriesInfo_UCL.Group = groupName;
                seriesInfo_UCL.YUnit = UNIT_MARK;
                seriesInfo_UCL.IsClickBackGround = true;
                seriesInfo_UCL.IsExcelExport = false;

                // USL
                SeriesInfo seriesInfo_USL = new SeriesInfo();
                seriesInfo_USL.SeriesType = typeof(Area);
                seriesInfo_USL.XColumn = Definition.BLOB_FIELD_NAME_TIME;
                seriesInfo_USL.X2Column = Definition.BLOB_FIELD_NAME_TIME;
                seriesInfo_USL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                seriesInfo_USL.SeriesData = specLimits;
                seriesInfo_USL.ShowLegend = false;
                seriesInfo_USL.SeriesColor = Color.Yellow;
                seriesInfo_USL.ToolTipInfo = null;
                seriesInfo_USL.Group = groupName;
                seriesInfo_USL.YUnit = UNIT_MARK;
                seriesInfo_USL.IsClickBackGround = true;
                seriesInfo_USL.IsExcelExport = false;

                // LHL
                SeriesInfo seriesInfo_LHL = new SeriesInfo();
                seriesInfo_LHL.SeriesType = typeof(Area);
                seriesInfo_LHL.XColumn = Definition.BLOB_FIELD_NAME_TIME;
                seriesInfo_LHL.X2Column = Definition.BLOB_FIELD_NAME_TIME;
                seriesInfo_LHL.YColumn = Definition.BLOB_FIELD_NAME_PARAM_LHL;
                seriesInfo_LHL.SeriesData = hardLimits;
                seriesInfo_LHL.ShowLegend = false;
                seriesInfo_LHL.SeriesColor = Color.Red;
                seriesInfo_LHL.ToolTipInfo = null;
                seriesInfo_LHL.Group = groupName;
                seriesInfo_LHL.YUnit = UNIT_MARK;
                seriesInfo_LHL.IsClickBackGround = true;
                seriesInfo_LHL.IsExcelExport = false;

                //============
                bcht_UnitedChart.AddSeries(seriesInfo_UCL);
                bcht_UnitedChart.AddSeries(seriesInfo_USL);
                bcht_UnitedChart.AddSeries(seriesInfo_LHL);

                List<Series> groupSeries = bcht_UnitedChart.GetAllSeries();

                for (int i = 0; i < groupSeries.Count; i++)
                {
                    series.Chart.Series.MoveTo(groupSeries[groupSeries.Count - 1 - i], i);

                    Area seriesArea = groupSeries[i] as Area;
                    if (seriesArea != null)
                    {
                        seriesArea.Transparency = 0;
                        seriesArea.ColorEach = false;
                        seriesArea.AreaLines.Visible = false;
                        seriesArea.LinePen.Visible = false;

                        if (seriesArea.Title.Contains("_LowerHardLimit_Spec"))
                        {
                            seriesArea.UseOrigin = true;
                            seriesArea.Origin = seriesArea.VertAxis.Equals(VerticalAxis.Right)
                                                  ? series.Chart.Axes.Right.Maximum + 5
                                                  : series.Chart.Axes.Left.Maximum + 5;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                if (showMsg)
                {
                    MsgClose();
                }
            }
        }

        //Line으로 임시 대응
        public void CreateRealTimeSpecSeries(string seriesName, bool isControlHigh, bool isControlLow, bool isSpecHigh, bool isSpecLow)
        {
            Series series = GetSeriesByName(seriesName);
            SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);

            DataTable dt = si.SeriesData.Clone();

            if (isControlHigh)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL))
                {
                    _siControlHigh.SeriesType = typeof(ExtremeBFastLine);
                    _siControlHigh.XColumn = si.XColumn;
                    _siControlHigh.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                    _siControlHigh.SeriesData = dt;
                    _siControlHigh.ShowLegend = false;
                    _siControlHigh.SeriesColor = Color.Green;
                    _siControlHigh.SeriesName = seriesName + SControlLimit + "_High";
                    _siControlHigh.Group = si.Group;
                    _siControlHigh.ToolTipInfo = null;
                    _siControlHigh.IsExcelExport = false;

                    Series seriesControlHigh = bcht_UnitedChart.AddSeries(_siControlHigh);
                    ExtremeBFastLine lseriesControlHigh = (ExtremeBFastLine)seriesControlHigh;
                    lseriesControlHigh.Pointer.Visible = false;
                    lseriesControlHigh.LinePen.Width = 5;

                    MoveTo(seriesControlHigh, 0);
                }
            }
            if (isControlLow)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL))
                {
                    _siControlLow.SeriesType = typeof(ExtremeBFastLine);
                    _siControlLow.XColumn = si.XColumn;
                    _siControlLow.YColumn = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                    _siControlLow.SeriesData = dt;
                    _siControlLow.ShowLegend = false;
                    _siControlLow.SeriesColor = Color.Green;
                    _siControlLow.SeriesName = seriesName + SControlLimit + "_Low";
                    _siControlLow.Group = si.Group;
                    _siControlLow.ToolTipInfo = null;
                    _siControlLow.IsExcelExport = false;

                    Series seriesControlLow = bcht_UnitedChart.AddSeries(_siControlLow);
                    ExtremeBFastLine lseriesControlLow = (ExtremeBFastLine)seriesControlLow;
                    lseriesControlLow.Pointer.Visible = false;
                    lseriesControlLow.LinePen.Width = 5;

                    MoveTo(seriesControlLow, 0);
                }
            }

            if (isSpecHigh)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL))
                {
                    _siSpecHigh.SeriesType = typeof(ExtremeBFastLine);
                    _siSpecHigh.XColumn = si.XColumn;
                    _siSpecHigh.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                    _siSpecHigh.SeriesData = dt;
                    _siSpecHigh.ShowLegend = false;
                    _siSpecHigh.SeriesColor = Color.Yellow;
                    _siSpecHigh.SeriesName = seriesName + SSpecLimit + "_High";
                    _siSpecHigh.Group = si.Group;
                    _siSpecHigh.ToolTipInfo = null;
                    _siSpecHigh.IsExcelExport = false;

                    Series seriesSpecHigh = bcht_UnitedChart.AddSeries(_siSpecHigh);
                    ExtremeBFastLine lseriesSpecHigh = (ExtremeBFastLine)seriesSpecHigh;
                    lseriesSpecHigh.Pointer.Visible = false;
                    lseriesSpecHigh.LinePen.Width = 5;

                    MoveTo(seriesSpecHigh, 0);
                }
            }
            if (isSpecLow)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL))
                {
                    _siSpecLow.SeriesType = typeof(ExtremeBFastLine);
                    _siSpecLow.XColumn = si.XColumn;
                    _siSpecLow.YColumn = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                    _siSpecLow.SeriesData = dt;
                    _siSpecLow.ShowLegend = false;
                    _siSpecLow.SeriesColor = Color.Yellow;
                    _siSpecLow.SeriesName = seriesName + SSpecLimit + "_Low";
                    _siSpecLow.Group = si.Group;
                    _siSpecLow.ToolTipInfo = null;
                    _siSpecLow.IsExcelExport = false;

                    Series seriesSpecLow = bcht_UnitedChart.AddSeries(_siSpecLow);
                    ExtremeBFastLine lseriesSpecLow = (ExtremeBFastLine)seriesSpecLow;
                    lseriesSpecLow.Pointer.Visible = false;
                    lseriesSpecLow.LinePen.Width = 5;

                    MoveTo(seriesSpecLow, 0);
                }
            }
        }

        // 2009.11.5 Emily
        // Real Time view에서 Multi spec에 대한 Spec line을 볼 수 있도록 추가.
        public void CreateRealTimeMultiSpecSeries(string seriesName, int iIndex, bool isControlHigh, bool isControlLow, bool isSpecHigh, bool isSpecLow)
        {
            Series series = GetSeriesByName(seriesName);
            SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);

            DataTable dt = si.SeriesData.Clone();

            if (isControlHigh)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL))
                {
                    SeriesInfo[] siControlHighMS = new SeriesInfo[iIndex];
                    for (int i = 0; i < iIndex; i++)
                    {
                        siControlHighMS[i] = new SeriesInfo();

                        //siControlHighMS[i].SeriesType = typeof(Line);
                        siControlHighMS[i].SeriesType = typeof(ExtremeBFastLine);
                        siControlHighMS[i].XColumn = si.XColumn;
                        //si_Control_High_ms[i].YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                        siControlHighMS[i].YColumn = i.Equals(0)
                                                            ? Definition.BLOB_FIELD_NAME_PARAM_UCL
                                                            : Definition.BLOB_FIELD_NAME_PARAM_UCL + "_" + i;

                        siControlHighMS[i].SeriesData = dt;
                        siControlHighMS[i].ShowLegend = false;
                        siControlHighMS[i].SeriesColor = Color.Green;
                        siControlHighMS[i].SeriesName = seriesName + SControlLimit + i + "_High";
                        siControlHighMS[i].Group = si.Group;
                        siControlHighMS[i].ToolTipInfo = null;
                        siControlHighMS[i].IsExcelExport = false;
                        siControlHighMS[i].YUnit = si.YUnit;

                        Series seriesControlHigh = bcht_UnitedChart.AddSeries(siControlHighMS[i]);
                        //Line lseriesControlHigh = (Line)seriesControlHigh;
                        //Steema.TeeChart.Styles.Line lseries_control_high = (Steema.TeeChart.Styles.Line)series_control_high;
                        ExtremeBFastLine lseriesControlHigh = (ExtremeBFastLine)seriesControlHigh;
                        lseriesControlHigh.Pointer.Visible = false;
                        lseriesControlHigh.LinePen.Width = 5;

                        MoveTo(seriesControlHigh, 0);
                    }
                }
            }
            if (isControlLow)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL))
                {
                    SeriesInfo[] siControlLowMS = new SeriesInfo[iIndex];
                    for (int i = 0; i < iIndex; i++)
                    {
                        siControlLowMS[i] = new SeriesInfo();

                        siControlLowMS[i].SeriesType = typeof(ExtremeBFastLine);
                        siControlLowMS[i].XColumn = si.XColumn;
                        //si_Control_Low_ms[i].YColumn = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                        if (i.Equals(0))
                            siControlLowMS[i].YColumn = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                        else
                            siControlLowMS[i].YColumn = Definition.BLOB_FIELD_NAME_PARAM_LCL + "_" + i;

                        siControlLowMS[i].SeriesData = dt;
                        siControlLowMS[i].ShowLegend = false;
                        siControlLowMS[i].SeriesColor = Color.Green;
                        siControlLowMS[i].SeriesName = seriesName + SControlLimit + i + "_Low";
                        siControlLowMS[i].Group = si.Group;
                        siControlLowMS[i].ToolTipInfo = null;
                        siControlLowMS[i].IsExcelExport = false;
                        siControlLowMS[i].YUnit = si.YUnit;

                        Series seriesControlLow = bcht_UnitedChart.AddSeries(siControlLowMS[i]);
                        ExtremeBFastLine lseriesControlLow = (ExtremeBFastLine)seriesControlLow;
                        lseriesControlLow.Pointer.Visible = false;
                        lseriesControlLow.LinePen.Width = 5;

                        MoveTo(seriesControlLow, 0);
                    }
                }
            }

            if (isSpecHigh)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL))
                {
                    SeriesInfo[] siSpecHighMS = new SeriesInfo[iIndex];
                    for (int i = 0; i < iIndex; i++)
                    {
                        siSpecHighMS[i] = new SeriesInfo();

                        siSpecHighMS[i].SeriesType = typeof(ExtremeBFastLine);
                        siSpecHighMS[i].XColumn = si.XColumn;
                        //si_Spec_High_ms[i].YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                        siSpecHighMS[i].YColumn = i.Equals(0)
                                                         ? Definition.BLOB_FIELD_NAME_PARAM_USL
                                                         : Definition.BLOB_FIELD_NAME_PARAM_USL + "_" + i;

                        siSpecHighMS[i].SeriesData = dt;
                        siSpecHighMS[i].ShowLegend = false;
                        siSpecHighMS[i].SeriesColor = Color.Yellow;
                        siSpecHighMS[i].SeriesName = seriesName + SSpecLimit + i + "_High";
                        siSpecHighMS[i].Group = si.Group;
                        siSpecHighMS[i].ToolTipInfo = null;
                        siSpecHighMS[i].IsExcelExport = false;
                        siSpecHighMS[i].YUnit = si.YUnit;

                        Series seriesSpecHigh = bcht_UnitedChart.AddSeries(siSpecHighMS[i]);
                        ExtremeBFastLine lseriesSpecHigh = (ExtremeBFastLine)seriesSpecHigh;
                        lseriesSpecHigh.Pointer.Visible = false;
                        lseriesSpecHigh.LinePen.Width = 5;

                        MoveTo(seriesSpecHigh, 0);
                    }
                }
            }
            if (isSpecLow)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL))
                {
                    SeriesInfo[] siSpecLowMS = new SeriesInfo[iIndex];
                    for (int i = 0; i < iIndex; i++)
                    {
                        siSpecLowMS[i] = new SeriesInfo();

                        siSpecLowMS[i].SeriesType = typeof(ExtremeBFastLine);
                        siSpecLowMS[i].XColumn = si.XColumn;
                        //si_Spec_Low_ms[i].YColumn = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                        if (i.Equals(0))
                            siSpecLowMS[i].YColumn = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                        else
                            siSpecLowMS[i].YColumn = Definition.BLOB_FIELD_NAME_PARAM_LSL + "_" + i;

                        siSpecLowMS[i].SeriesData = dt;
                        siSpecLowMS[i].ShowLegend = false;
                        siSpecLowMS[i].SeriesColor = Color.Yellow;
                        siSpecLowMS[i].SeriesName = seriesName + SSpecLimit + i + "_Low";
                        siSpecLowMS[i].Group = si.Group;
                        siSpecLowMS[i].ToolTipInfo = null;
                        siSpecLowMS[i].IsExcelExport = false;
                        siSpecLowMS[i].YUnit = si.YUnit;

                        Series seriesSpecLow = bcht_UnitedChart.AddSeries(siSpecLowMS[i]);
                        ExtremeBFastLine lseriesSpecLow = (ExtremeBFastLine)seriesSpecLow;
                        lseriesSpecLow.Pointer.Visible = false;
                        lseriesSpecLow.LinePen.Width = 5;

                        MoveTo(seriesSpecLow, 0);
                    }
                }
            }
        }

        public void DrawRealTimeSpec(string seriesName, DataRow dr)
        {
            if (dr[Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString() != "")
            {
                bcht_UnitedChart.AddOneRow(seriesName + SControlLimit + "_High", dr);
                _isUCL = true;
            }
            else
            {
                if (_isUCL)
                {
                    Series series = GetSeriesByName(seriesName + SControlLimit + "_High");
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }

                    CreateRealTimeSpecSeries(seriesName, true, false, false, false);
                    _isUCL = false;
                }
            }

            if (dr[Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString() != "")
            {
                bcht_UnitedChart.AddOneRow(seriesName + SControlLimit + "_Low", dr);
                _isLCL = true;
            }
            else
            {
                if (_isLCL)
                {
                    Series series = GetSeriesByName(seriesName + SControlLimit + "_Low");
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }

                    CreateRealTimeSpecSeries(seriesName, false, true, false, false);
                    _isLCL = false;
                }
            }

            if (dr[Definition.BLOB_FIELD_NAME_PARAM_USL].ToString() != "")
            {
                bcht_UnitedChart.AddOneRow(seriesName + SSpecLimit + "_High", dr);
                _isUSL = true;
            }
            else
            {
                if (_isUSL)
                {
                    Series series = GetSeriesByName(seriesName + SSpecLimit + "_High");
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }

                    CreateRealTimeSpecSeries(seriesName, false, false, true, false);
                    _isUSL = false;
                }
            }

            if (dr[Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString() != "")
            {
                bcht_UnitedChart.AddOneRow(seriesName + SSpecLimit + "_Low", dr);
                _isLSL = true;
            }
            else
            {
                if (_isLSL)
                {
                    Series series = GetSeriesByName(seriesName + SSpecLimit + "_Low");
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }

                    CreateRealTimeSpecSeries(seriesName, false, false, false, true);
                    _isLSL = false;
                }
            }
        }

        // 2009.11.5 Emily
        // Real Time view에서 Multi spec에 대한 Spec line을 볼 수 있도록 추가.
        public void DrawRealTimeMultiSpec(string seriesName, DataRow dr, int iIndex)
        {
            string sIndex = iIndex.ToString();

            if (dr[Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString() != "")
            {
                Series series = GetSeriesByName(seriesName + SControlLimit + sIndex + "_High");
                if (series == null)
                {
                    CreateRealTimeMultiSpecSeries(seriesName, iIndex + 1, true, true, true, true);
                }

                AddRealTimeDataNoRefreshChart(seriesName + SControlLimit + sIndex + "_High", dr);
                _isUCL = true;
            }
            else
            {
                if (_isUCL)
                {
                    Series series = GetSeriesByName(seriesName + SControlLimit + sIndex + "_High");
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }

                    CreateRealTimeMultiSpecSeries(seriesName, iIndex, true, false, false, false);
                    _isUCL = false;
                }
            }

            if (dr[Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString() != "")
            {
                Series series = GetSeriesByName(seriesName + SControlLimit + sIndex + "_Low");
                if (series == null)
                {
                    CreateRealTimeMultiSpecSeries(seriesName, iIndex + 1, true, true, true, true);
                }

                AddRealTimeDataNoRefreshChart(seriesName + SControlLimit + sIndex + "_Low", dr);
                _isLCL = true;
            }
            else
            {
                if (_isLCL)
                {
                    Series series = GetSeriesByName(seriesName + SControlLimit + sIndex + "_Low");
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }

                    CreateRealTimeMultiSpecSeries(seriesName, iIndex, false, true, false, false);
                    _isLCL = false;
                }
            }

            if (dr[Definition.BLOB_FIELD_NAME_PARAM_USL].ToString() != "")
            {
                Series series = GetSeriesByName(seriesName + SSpecLimit + sIndex + "_High");
                if (series == null)
                {
                    CreateRealTimeMultiSpecSeries(seriesName, iIndex + 1, true, true, true, true);
                }

                AddRealTimeDataNoRefreshChart(seriesName + SSpecLimit + sIndex + "_High", dr);
                _isUSL = true;
            }
            else
            {
                if (_isUSL)
                {
                    Series series = GetSeriesByName(seriesName + SSpecLimit + sIndex + "_High");
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }

                    CreateRealTimeMultiSpecSeries(seriesName, iIndex, false, false, true, false);
                    _isUSL = false;
                }
            }

            if (dr[Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString() != "")
            {
                Series series = GetSeriesByName(seriesName + SSpecLimit + sIndex + "_Low");
                if (series == null)
                {
                    CreateRealTimeMultiSpecSeries(seriesName, iIndex + 1, true, true, true, true);
                }

                AddRealTimeDataNoRefreshChart(seriesName + SSpecLimit + sIndex + "_Low", dr);
                _isLSL = true;
            }
            else
            {
                if (_isLSL)
                {
                    Series series = GetSeriesByName(seriesName + SSpecLimit + sIndex + "_Low");
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }

                    CreateRealTimeMultiSpecSeries(seriesName, iIndex, false, false, false, true);
                    _isLSL = false;
                }
            }
        }

        //Band로 그려지기 위한 Create
        public void CreateRealTimeSpecSeries_V2(string seriesName, bool isControl, bool isSpec)
        {
            Series series = GetSeriesByName(seriesName);
            SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);

            DataTable dt = si.SeriesData.Clone();

            _siControl = new SeriesInfo();
            _siSpec = new SeriesInfo();

            if (isControl)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_UCL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LCL))
                {
                    _siControl.SeriesType = typeof(ExtremeBFastHighLow);
                    _siControl.XColumn = si.XColumn;
                    _siControl.YColumn = Definition.BLOB_FIELD_NAME_PARAM_UCL;
                    _siControl.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LCL;
                    _siControl.SeriesData = dt;
                    _siControl.ShowLegend = false;
                    _siControl.SeriesColor = Color.Green;
                    _siControl.SeriesName = seriesName + SControlLimit;
                    _siControl.Group = si.Group;
                    _siControl.ToolTipInfo = null;

                    ExtremeBFastHighLow hlControl = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(_siControl);
                    hlControl.Color = Color.FromArgb(108, 214, 2);

                    hlControl.ColorEach = false;

                    hlControl.HighPen.Color = Color.FromArgb(108, 214, 2);
                    hlControl.HighBrush.Color = Color.FromArgb(108, 214, 2);
                    hlControl.HighBrush.Visible = true;

                    hlControl.LowPen.Color = Color.FromArgb(108, 214, 2);
                    hlControl.LowBrush.Color = Color.FromArgb(108, 214, 2);
                    hlControl.LowBrush.Visible = true;

                    MoveTo(hlControl, 0);
                }
            }

            if (isSpec)
            {
                if (dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_USL) && dt.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_LSL))
                {
                    _siSpec.SeriesType = typeof(ExtremeBFastHighLow);
                    _siSpec.XColumn = si.XColumn;
                    _siSpec.YColumn = Definition.BLOB_FIELD_NAME_PARAM_USL;
                    _siSpec.Y2Column = Definition.BLOB_FIELD_NAME_PARAM_LSL;
                    _siSpec.SeriesData = dt;
                    _siSpec.ShowLegend = false;
                    _siSpec.SeriesColor = Color.Yellow;
                    _siSpec.SeriesName = seriesName + SSpecLimit;
                    _siSpec.Group = si.Group;
                    _siSpec.ToolTipInfo = null;

                    ExtremeBFastHighLow hlSpec = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(_siSpec);
                    hlSpec.Color = Color.FromArgb(255, 232, 12);

                    hlSpec.ColorEach = false;

                    hlSpec.HighPen.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.HighBrush.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.HighBrush.Visible = true;

                    hlSpec.LowPen.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.LowBrush.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.LowBrush.Visible = true;

                    MoveTo(hlSpec, 0);
                }
            }
        }

        /// <summary>
        /// Draw RealTimeSpec
        /// </summary>
        public void DrawRealTimeSpec_V2(string seriesName, DataRow dr)
        {
            try
            {
                if ((double)dr["y"] > bcht_UnitedChart.Chart.Axes.Left.Maximum)
                {
                    if (SpecMax < (double)dr["y"])
                        SpecMax = (double)dr["y"];

                    Series seriesUCL = GetSeriesByName(seriesName + SControlLimit);
                    SeriesInfo siUCL = bcht_UnitedChart.GetSeriesInfo(seriesUCL);
                    DataTable dtUCL = siUCL.SeriesData;

                    int countUCL = _dUCLOFF.Count;// bcht_UnitedChart.Chart.Axes.Bottom.Minimum
                    for (int i = 0; i < countUCL; i++)
                    {
                        //double keyTime = (double)dUCLOFF.GetKey(i);
                        double keyTime = Steema.TeeChart.Utils.DateTime((DateTime)_dUCLOFF.GetKey(i));
                        if (keyTime > bcht_UnitedChart.Chart.Axes.Bottom.Minimum)
                        {
                            int rowcount = dtUCL.Rows.Count;
                            DateTime tmpTime = Steema.TeeChart.Utils.DateTime(keyTime);
                            for (int j = 0; j < rowcount; j++)
                            {
                                if (dtUCL.Rows[j]["time"].ToString() == tmpTime.ToString())
                                    dtUCL.Rows[j][Definition.BLOB_FIELD_NAME_PARAM_UCL] = SpecMax + 10;
                            }
                        }
                    }

                    siUCL.SeriesData = dtUCL;
                    bcht_UnitedChart.RemoveSeries(seriesUCL);
                    //bcht_UnitedChart.AddSeries(si_UCL);

                    ExtremeBFastHighLow hlControl = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(siUCL);
                    hlControl.Color = Color.FromArgb(108, 214, 2);

                    hlControl.ColorEach = false;

                    hlControl.HighPen.Color = Color.FromArgb(108, 214, 2);
                    hlControl.HighBrush.Color = Color.FromArgb(108, 214, 2);
                    hlControl.HighBrush.Visible = true;

                    hlControl.LowPen.Color = Color.FromArgb(108, 214, 2);
                    hlControl.LowBrush.Color = Color.FromArgb(108, 214, 2);
                    hlControl.LowBrush.Visible = true;

                    MoveTo(hlControl, 0);

                    Series seriesUSL = GetSeriesByName(seriesName + SSpecLimit);
                    SeriesInfo siUSL = bcht_UnitedChart.GetSeriesInfo(seriesUSL);
                    DataTable dtUSL = siUSL.SeriesData;

                    int countUSL = _dUSLOFF.Count;// bcht_UnitedChart.Chart.Axes.Bottom.Minimum
                    for (int i = 0; i < countUSL; i++)
                    {
                        //double keyTime = (double)dUSLOFF.GetKey(i);
                        double keyTime = Steema.TeeChart.Utils.DateTime((DateTime)_dUSLOFF.GetKey(i));
                        if (keyTime > bcht_UnitedChart.Chart.Axes.Bottom.Minimum)
                        {
                            int rowcount = dtUSL.Rows.Count;
                            DateTime tmpTime = Steema.TeeChart.Utils.DateTime(keyTime);
                            for (int j = 0; j < rowcount; j++)
                            {
                                if (dtUSL.Rows[j]["time"].ToString() == tmpTime.ToString())
                                    dtUSL.Rows[j][Definition.BLOB_FIELD_NAME_PARAM_USL] = SpecMax + 10;
                            }
                        }
                    }

                    siUSL.SeriesData = dtUSL;
                    bcht_UnitedChart.RemoveSeries(seriesUSL);
                    //bcht_UnitedChart.AddSeries(si_USL);

                    ExtremeBFastHighLow hlSpec = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(siUSL);
                    hlSpec.Color = Color.FromArgb(255, 232, 12);

                    hlSpec.ColorEach = false;

                    hlSpec.HighPen.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.HighBrush.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.HighBrush.Visible = true;

                    hlSpec.LowPen.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.LowBrush.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.LowBrush.Visible = true;

                    MoveTo(hlSpec, 0);
                }
                else if ((double)dr["y"] < bcht_UnitedChart.Chart.Axes.Left.Minimum)
                {
                    if (SpecMin > (double)dr["y"])
                        SpecMin = (double)dr["y"];

                    Series seriesLCL = GetSeriesByName(seriesName + SControlLimit);
                    SeriesInfo siLCL = bcht_UnitedChart.GetSeriesInfo(seriesLCL);
                    DataTable dtLCL = siLCL.SeriesData;

                    int countLCL = _dLCLOFF.Count;// bcht_UnitedChart.Chart.Axes.Bottom.Minimum
                    for (int i = 0; i < countLCL; i++)
                    {
                        double keyTime = Steema.TeeChart.Utils.DateTime((DateTime)_dLCLOFF.GetKey(i));
                        if (keyTime > bcht_UnitedChart.Chart.Axes.Bottom.Minimum)
                        {
                            int rowcount = dtLCL.Rows.Count;
                            DateTime tmpTime = Steema.TeeChart.Utils.DateTime(keyTime);
                            for (int j = 0; j < rowcount; j++)
                            {
                                if (dtLCL.Rows[j]["time"].ToString() == tmpTime.ToString())
                                    dtLCL.Rows[j][Definition.BLOB_FIELD_NAME_PARAM_LCL] = SpecMin - 10;
                            }
                        }
                    }

                    siLCL.SeriesData = dtLCL;
                    bcht_UnitedChart.RemoveSeries(seriesLCL);
                    //bcht_UnitedChart.AddSeries(si_LCL);

                    ExtremeBFastHighLow hlControl = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(siLCL);
                    hlControl.Color = Color.FromArgb(108, 214, 2);

                    hlControl.ColorEach = false;

                    hlControl.HighPen.Color = Color.FromArgb(108, 214, 2);
                    hlControl.HighBrush.Color = Color.FromArgb(108, 214, 2);
                    hlControl.HighBrush.Visible = true;

                    hlControl.LowPen.Color = Color.FromArgb(108, 214, 2);
                    hlControl.LowBrush.Color = Color.FromArgb(108, 214, 2);
                    hlControl.LowBrush.Visible = true;

                    MoveTo(hlControl, 0);

                    Series seriesLSL = GetSeriesByName(seriesName + SSpecLimit);
                    SeriesInfo siLSL = bcht_UnitedChart.GetSeriesInfo(seriesLSL);
                    DataTable dtLSL = siLSL.SeriesData;

                    int countLSL = _dLSLOFF.Count;// bcht_UnitedChart.Chart.Axes.Bottom.Minimum
                    for (int i = 0; i < countLSL; i++)
                    {
                        //double keyTime = (double)dLSLOFF.GetKey(i);
                        double keyTime = Steema.TeeChart.Utils.DateTime((DateTime)_dLSLOFF.GetKey(i));
                        if (keyTime > bcht_UnitedChart.Chart.Axes.Bottom.Minimum)
                        {
                            int rowcount = dtLSL.Rows.Count;
                            DateTime tmpTime = Steema.TeeChart.Utils.DateTime(keyTime);
                            for (int j = 0; j < rowcount; j++)
                            {
                                if (dtLSL.Rows[j]["time"].ToString() == tmpTime.ToString())
                                    dtLSL.Rows[j][Definition.BLOB_FIELD_NAME_PARAM_LSL] = SpecMin - 10;
                            }
                        }
                    }

                    siLSL.SeriesData = dtLSL;
                    bcht_UnitedChart.RemoveSeries(seriesLSL);
                    //bcht_UnitedChart.AddSeries(si_LSL);
                    ExtremeBFastHighLow hlSpec = (ExtremeBFastHighLow)bcht_UnitedChart.AddSeries(siLSL);
                    hlSpec.Color = Color.FromArgb(255, 232, 12);

                    hlSpec.ColorEach = false;

                    hlSpec.HighPen.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.HighBrush.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.HighBrush.Visible = true;

                    hlSpec.LowPen.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.LowBrush.Color = Color.FromArgb(255, 232, 12);
                    hlSpec.LowBrush.Visible = true;

                    MoveTo(hlSpec, 0);
                }

                if (dr[Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString() != "" && dr[Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString() != "")
                {
                    bcht_UnitedChart.AddOneRow(seriesName + SControlLimit, dr);
                }
                else if (dr[Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString() == "" && dr[Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString() != "")
                {
                    _dUCLOFF.Add(dr["time"], dr[Definition.BLOB_FIELD_NAME_PARAM_UCL]);
                    dr[Definition.BLOB_FIELD_NAME_PARAM_UCL] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                    bcht_UnitedChart.AddOneRow(seriesName + SControlLimit, dr);
                }
                else if (dr[Definition.BLOB_FIELD_NAME_PARAM_UCL].ToString() != "" && dr[Definition.BLOB_FIELD_NAME_PARAM_LCL].ToString() == "")
                {
                    _dLCLOFF.Add(dr["time"], dr[Definition.BLOB_FIELD_NAME_PARAM_LCL]);
                    dr[Definition.BLOB_FIELD_NAME_PARAM_LCL] = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                    bcht_UnitedChart.AddOneRow(seriesName + SControlLimit, dr);
                }
                else
                {
                    Series series = GetSeriesByName(seriesName + SControlLimit);
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }

                    CreateRealTimeSpecSeries(seriesName, true, true, false, false);// + sControlLimit);
                }

                if (dr[Definition.BLOB_FIELD_NAME_PARAM_USL].ToString() != "" && dr[Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString() != "")
                {
                    bcht_UnitedChart.AddOneRow(seriesName + SSpecLimit, dr);
                }
                else if (dr[Definition.BLOB_FIELD_NAME_PARAM_USL].ToString() == "" && dr[Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString() != "")
                {
                    _dUSLOFF.Add(dr["time"], dr[Definition.BLOB_FIELD_NAME_PARAM_USL]);
                    dr[Definition.BLOB_FIELD_NAME_PARAM_USL] = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                    bcht_UnitedChart.AddOneRow(seriesName + SSpecLimit, dr);
                }
                else if (dr[Definition.BLOB_FIELD_NAME_PARAM_USL].ToString() != "" && dr[Definition.BLOB_FIELD_NAME_PARAM_LSL].ToString() == "")
                {
                    _dLSLOFF.Add(dr["time"], dr[Definition.BLOB_FIELD_NAME_PARAM_LSL]);
                    dr[Definition.BLOB_FIELD_NAME_PARAM_LSL] = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                    bcht_UnitedChart.AddOneRow(seriesName + SSpecLimit, dr);
                }
                else
                {
                    Series series = GetSeriesByName(seriesName + SSpecLimit);
                    if (series != null)
                    {
                        series.Title = @"Dummy";
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(series);
                        si.SeriesName = "Dummy";
                    }
                    CreateRealTimeSpecSeries(seriesName, false, false, true, true);// + sSpecLimit);
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(exec.ToString());
            }
        }

        public void ClearRealTimeSpec()
        {
            List<Series> lSeries = bcht_UnitedChart.GetAllSeries();
            //int lSeriesCount = lSeries.Count;
            foreach (Series series in lSeries)
            {
                if (series.Title.Contains(SControlLimit) || series.Title.Contains(SSpecLimit) || series.Title.Contains("Dummy"))
                    bcht_UnitedChart.RemoveSeries(series);
            }

            //_IsRealTimeSpec = false;
        }

        /// <summary>
        /// 시리즈 우선순위 변경해주는 부분
        /// </summary>
        /// <param name="series"></param>
        /// <param name="index"></param>
        public void MoveTo(Series series, int index)
        {
            //bcht_UnitedChart.Chart.Series.MoveTo(Series, index);
            series.Chart.Series.MoveTo(series, index);
        }

        // 2009.10.13.Sean. [DrawSeriesSpec with slotToSlot mode in LotHistory]
        // 신규 추가.
        /// <summary>
        /// 스펙 제거. _Spec 으로 끝나는 series는 모두 제거.
        /// RealTime Chart에서는 현재 _rControlLimit_Spec_High.. 등 _High, _Low 등을 _Spec 뒤에 붙여서 사용한다.
        /// 현재 Real Time에 영향을 미치지 않기 위해 ClearSeriesSpec은 _Spec을 포함하는 series가 아닌 _Spec으로 끝나는 Series를 처리.
        /// Multi Spec인 경우 _1Spec_1도 삭제 (2009.11.16 by Zoe)
        /// naming 이 변경되면 맞게 수정해야 한다.
        /// </summary>
        public void ClearSeriesSpec()
        {
            try
            {
                List<Series> lSeries = bcht_UnitedChart.GetAllSeries();
                int seriesCount = lSeries.Count;

                for (int i = seriesCount - 1; i >= 0; i--)
                {
                    if (specSeriesNameCheck(lSeries[i].Title))
                    {
                        bcht_UnitedChart.RemoveSeries(lSeries[i], false);
                    }
                }

                bcht_UnitedChart.Chart.Axes.Left.AdjustMaxMin();
            }
            catch (Exception exec)
            {
                try
                {
                    bcht_UnitedChart.ResetAllAxis();
                }
                catch (Exception ex)
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
                Console.WriteLine(@"ClearSeriesSpec Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        /// <summary>
        /// 스펙 제거
        /// </summary>
        /// <param name="seriesName"></param>
        public void ClearSeriesSpec(string seriesName)
        {
            try
            {
                List<Series> lSeries = bcht_UnitedChart.GetAllSeries();
                int seriesCount = lSeries.Count;
                for (int i = seriesCount - 1; i >= 0; i--)
                {
                    if (lSeries[i].Title.Contains(seriesName) && specSeriesNameCheck(lSeries[i].Title))
                    {
                        bcht_UnitedChart.RemoveSeries(lSeries[i], false);
                    }
                }

                Series s = GetSeriesByName(seriesName);

                if (s.VertAxis == VerticalAxis.Left)
                {
                    bool isAuto = s.Chart.Axes.Left.Automatic;
                    s.Chart.Axes.Left.Automatic = true;
                    s.Chart.Axes.Left.AdjustMaxMin();
                    s.Chart.Axes.Left.Automatic = isAuto;
                }
                else
                {
                    bool isAuto = s.Chart.Axes.Right.Automatic;
                    s.Chart.Axes.Right.Automatic = true;
                    s.Chart.Axes.Right.AdjustMaxMin();
                    s.Chart.Axes.Right.Automatic = isAuto;
                }
            }
            catch (Exception exec)
            {
                // 2009.09.14.Sean. [Remove Unnecessary ResetAllAxis call]
                try
                {
                    bcht_UnitedChart.ResetAllAxis();
                }
                catch (Exception ex)
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
                Console.WriteLine(@"ClearSeriesSpec Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        public void ClearSeriesSpec(ArrayList alSeriesNameList)
        {
            try
            {
                List<Series> toAdjustSeriesList = new List<Series>();
                List<Series> allSeriesList = bcht_UnitedChart.GetAllSeries();

                for (int i = 0; i < alSeriesNameList.Count; i++)
                {
                    string seriesName = alSeriesNameList[i] as string;
                    if (string.IsNullOrEmpty(seriesName))
                    {
                        continue;
                    }

                    for (int j = 0; j < allSeriesList.Count; j++)
                    {
                        if (allSeriesList[j].Title.Equals(seriesName))
                        {
                            toAdjustSeriesList.Add(allSeriesList[j]);
                        }
                        else if (allSeriesList[j].Title.Contains(seriesName) && specSeriesNameCheck(allSeriesList[j].Title))
                        {
                            bcht_UnitedChart.RemoveSeries(allSeriesList[j], false);
                        }
                    }
                }

                foreach (Series s in toAdjustSeriesList)
                {
                    if (s.VertAxis == VerticalAxis.Left)
                    {
                        bool isAuto = s.Chart.Axes.Left.Automatic;
                        s.Chart.Axes.Left.Automatic = true;
                        s.Chart.Axes.Left.AdjustMaxMin();
                        s.Chart.Axes.Left.Automatic = isAuto;
                    }
                    else
                    {
                        bool isAuto = s.Chart.Axes.Right.Automatic;
                        s.Chart.Axes.Right.Automatic = true;
                        s.Chart.Axes.Right.AdjustMaxMin();
                        s.Chart.Axes.Right.Automatic = isAuto;
                    }
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"ClearSeriesSpec Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        public bool specSeriesNameCheck(string seriesName)
        {
            bool checkResult = false;

            if(seriesName.Contains(SControlLimit)
                || seriesName.Contains(SSpecLimit)
                || seriesName.Contains(STargetLimit)
                || seriesName.Contains(SUpperControlLimit)
                || seriesName.Contains(SLowerControlLimit)
                || seriesName.Contains(SUpperSpecLimit)
                || seriesName.Contains(SLowerSpecLimit)
                || seriesName.Contains("_LowerHardLimit_Spec")
                || seriesName.EndsWith("_Spec"))
            {
                checkResult = true;
            }
            
            return checkResult; 
        }

        public void ResetAllAxis()
        {
            bcht_UnitedChart.ResetAllAxis();
        }

        /// <summary>
        /// 선택한 시리즈의 축을 Right로 변경
        /// </summary>
        /// <param name="seriesName"></param>
        public void Axes_Right(string seriesName)
        {
            Axes_Right(seriesName, false);
        }

        public void Axes_Right(string seriesName, bool isWithSpecLine)
        {
            try
            {
                Series series = GetSeriesByName(seriesName);
                Steema.TeeChart.Chart chart = series.Chart;

                series.VertAxis = VerticalAxis.Right;
                int count = chart.Series.Count;
                if (isWithSpecLine)
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (chart.Series[i].Title.Contains(seriesName) && specSeriesNameCheck(chart.Series[i].Title))
                        {
                            chart.Series[i].VertAxis = VerticalAxis.Right;
                        }
                    }
                }

                chart.Axes.Right.Visible = true;

                bool isAuto = chart.Axes.Right.Automatic;
                chart.Axes.Right.Automatic = true;
                chart.Axes.Right.AdjustMaxMin();
                chart.Axes.Right.Automatic = isAuto;

                isAuto = chart.Axes.Left.Automatic;
                chart.Axes.Left.Automatic = true;
                chart.Axes.Left.AdjustMaxMin();
                chart.Axes.Left.Automatic = isAuto;

                bcht_UnitedChart.ResetAllAxis();
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"Axes_Right Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        /// <summary>
        /// 선택한 시리즈의 축을 Left로 변경
        /// </summary>
        /// <param name="seriesName"></param>
        public void Axes_Left(string seriesName)
        {
            Axes_Left(seriesName, false);
        }

        public void Axes_Left(string SeriesName, bool isWithSpecLine)
        {
            try
            {
                Series series = GetSeriesByName(SeriesName);
                Steema.TeeChart.Chart chart = series.Chart;

                series.VertAxis = VerticalAxis.Left;
                int count = chart.Series.Count;
                if (isWithSpecLine)
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (chart.Series[i].Title.Contains(SeriesName) && specSeriesNameCheck(chart.Series[i].Title))
                        {
                            chart.Series[i].VertAxis = VerticalAxis.Left;
                        }
                    }
                }

                bool isAuto = chart.Axes.Left.Automatic;
                chart.Axes.Left.Automatic = true;
                chart.Axes.Left.AdjustMaxMin();
                chart.Axes.Left.Automatic = isAuto;

                isAuto = chart.Axes.Right.Automatic;
                chart.Axes.Right.Automatic = true;
                chart.Axes.Right.AdjustMaxMin();
                chart.Axes.Right.Automatic = isAuto;
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"Axes_Left Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        /// <summary>
        /// SortedList로 보낸 ToolTip추가
        /// </summary>
        /// <param name="slToopTipList"></param>
        public void Add_Tool_Tip(SortedList slToopTipList)
        {
            try
            {
                for (int iToolTipCount = 0; iToolTipCount < slToopTipList.Count; iToolTipCount++)
                {
                    SortedList slToolTip = (SortedList)slToopTipList[iToolTipCount];

                    string sLabel = slToolTip[Definition.CHART_TOOLTIP_LABEL].ToString();
                    ArrayList alColumnList = (ArrayList)slToolTip[Definition.CHART_TOOLTIP_COLUMN_LIST];
                    string[] saColumnList = (string[])alColumnList.ToArray(typeof(string));
                    string sValueFormat;
                    string sSpliter;

                    if (slToolTip.Count == 2)
                    {
                        _stt.Add(new SeriesToolTipOneRowInfo(sLabel, saColumnList));
                    }
                    else if (slToolTip.Count == 3)
                    {
                        sValueFormat = slToolTip[Definition.CHART_TOOLTIP_VALUE_FORMAT].ToString();
                        _stt.Add(new SeriesToolTipOneRowInfo(sLabel, sValueFormat, saColumnList));
                    }
                    else if (slToolTip.Count == 4)
                    {
                        sValueFormat = slToolTip[Definition.CHART_TOOLTIP_VALUE_FORMAT].ToString();
                        sSpliter = slToolTip[Definition.CHART_TOOLTIP_SPLITER].ToString();
                        _stt.Add(new SeriesToolTipOneRowInfo(sLabel, sValueFormat, saColumnList, sSpliter));
                    }
                }

                bcht_UnitedChart.DefaultToolTipInfo = _stt;
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"Add_Tool_Tip Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        /// <summary>
        /// 툴팁 추가
        /// </summary>
        /// <param name="label"></param>
        /// <param name="valueColumnNames"></param>
        public void Add_Tool_Tip(string label, string[] valueColumnNames)
        {
            _stt.Add(new SeriesToolTipOneRowInfo(label, valueColumnNames));
        }

        public void Add_Tool_Tip(string label, string valueFormat, string[] valueColumnNames)
        {
            _stt.Add(new SeriesToolTipOneRowInfo(label, valueFormat, valueColumnNames));
        }

        public void Add_Tool_Tip(string label, string valueFormat, string[] valueColumnNames, string spliter)
        {
            _stt.Add(new SeriesToolTipOneRowInfo(label, valueFormat, valueColumnNames, spliter));
        }

        public void Complete_Tool_Tip()
        {
            bcht_UnitedChart.DefaultToolTipInfo = _stt;
        }

        public void Remove_ColorBand_All()
        {
            try
            {
                int count = bcht_UnitedChart.Chart.Tools.Count;
                for (int i = count - 1; i >= 0; i--)
                {
                    if (bcht_UnitedChart.Chart.Tools[i].GetType() == typeof(ColorBand))
                        bcht_UnitedChart.Chart.Tools.RemoveAt(i);
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"Remove_ColorBand_All Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        /// <summary>
        /// Steema.TeeChart.Styles.Series 두개에 대한 SeriesBand를 그린다.
        /// </summary>
        /// <param name="lowSeries"></param>
        /// <param name="highSeries"></param>
        /// <param name="color"></param>
        public void Add_SeriesBand(Series lowSeries, Series highSeries, Color color)
        {
            try
            {
                SeriesBandTool seriesBand = new SeriesBandTool();
                bcht_UnitedChart.Chart.Tools.Add(seriesBand);
                seriesBand.Series = lowSeries;
                seriesBand.Series2 = highSeries;

                seriesBand.Gradient.Visible = true;
                seriesBand.Gradient.StartColor = color;
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"Add_SeriesBand Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        /// <summary>
        /// SeriesName으로 SeriesBand를 그린다.
        /// </summary>
        /// <param name="lowSeriesName"></param>
        /// <param name="highSeriesName"></param>
        /// <param name="color"></param>
        public void Add_SeriesBand(string lowSeriesName, string highSeriesName, Color color)
        {
            try
            {
                bool findLowSeries = false;
                bool findHighSeries = false;

                int lowSeriesIndex = 0;
                int highSeriesIndex = 0;
                int seriesCount = bcht_UnitedChart.Chart.Series.Count;
                for (int i = 0; i < seriesCount; i++)
                {
                    string seriesName = bcht_UnitedChart.Chart.Series[i].Title;

                    if (seriesName == lowSeriesName)
                    {
                        lowSeriesIndex = i;
                        findLowSeries = true;
                    }
                    if (seriesName == highSeriesName)
                    {
                        highSeriesIndex = i;
                        findHighSeries = true;
                    }
                }
                if (findLowSeries)
                {
                    if (findHighSeries)
                    {
                        SeriesBandTool seriesBand = new SeriesBandTool();
                        bcht_UnitedChart.Chart.Tools.Add(seriesBand);
                        seriesBand.Series = bcht_UnitedChart.Chart.Series[lowSeriesIndex];
                        seriesBand.Series2 = bcht_UnitedChart.Chart.Series[highSeriesIndex];

                        seriesBand.Gradient.Visible = true;
                        seriesBand.Gradient.StartColor = color;
                    }
                    else
                    {
                        MessageBox.Show(@"Not Correct HighSeriesName!");
                    }
                }
                else
                {
                    MessageBox.Show(@"Not Correct LowSeriesName!");
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"Add_SeriesBand Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        public void AddMenuOfBackground(string menuName)
        {
            bcht_UnitedChart.AddMenuOfBackground(menuName);
        }

        public void AddMenuOfBackground(BTeeChart.ChartMenuItem menu, string aliasMenuName)
        {
            bcht_UnitedChart.AddMenuOfBackground(menu, aliasMenuName);
        }

        public void AddMenuOfBackground(string menuName, string toggleMenuName)
        {
            bcht_UnitedChart.AddMenuOfBackground(menuName, toggleMenuName);
        }

        public void AddMenuOfBackground(BTeeChart.ChartMenuItem menu, string aliasMenuName, string toggleMenuName)
        {
            bcht_UnitedChart.AddMenuOfBackground(menu, aliasMenuName, toggleMenuName);
        }

        public void AddMenuOfBackground(string menuName, bool isVisibleCheck, Image img)
        {
            bcht_UnitedChart.AddMenuOfBackground(menuName, isVisibleCheck, img);
        }

        public void AddMenuOfBackground(BTeeChart.ChartMenuItem menu, string aliasMenuName, bool isVisibleCheck, Image img)
        {
            bcht_UnitedChart.AddMenuOfBackground(menu, aliasMenuName, isVisibleCheck, img);
        }

        public void AddMenuOfBackground(string menuName, string toggleMenuName, bool isVisibleCheck, Image img)
        {
            bcht_UnitedChart.AddMenuOfBackground(menuName, toggleMenuName, isVisibleCheck, img);
        }

        public void AddMenuOfBackground(BTeeChart.ChartMenuItem menu, string aliasMenuName, string toggleMenuName, bool isVisibleCheck, Image img)
        {
            bcht_UnitedChart.AddMenuOfBackground(menu, aliasMenuName, toggleMenuName, isVisibleCheck, img);
        }

        public void AddMenuOfSeries(string menuName)
        {
            if (!_lstSeriesContextMenu.Contains(menuName))
                _lstSeriesContextMenu.Add(menuName);

            bcht_UnitedChart.AddMenuOfSeries(menuName);
        }

        public void AddMenuOfSeries(BTeeChart.ChartMenuItem menu, string aliasMenuName)
        {
            bcht_UnitedChart.AddMenuOfSeries(menu, aliasMenuName);
        }

        public void AddMenuOfSeries(string menuName, string toggleMenuName)
        {
            bcht_UnitedChart.AddMenuOfSeries(menuName, toggleMenuName);
        }

        public void AddMenuOfSeries(BTeeChart.ChartMenuItem menu, string aliasMenuName, string toggleMenuName)
        {
            bcht_UnitedChart.AddMenuOfSeries(menu, aliasMenuName, toggleMenuName);
        }

        public void AddMenuOfSeries(string menuName, bool isVisibleCheck, Image img)
        {
            bcht_UnitedChart.AddMenuOfSeries(menuName, isVisibleCheck, img);
        }

        public void AddMenuOfSeries(BTeeChart.ChartMenuItem menu, string aliasMenuName, bool isVisibleCheck, Image img)
        {
            bcht_UnitedChart.AddMenuOfSeries(menu, aliasMenuName, isVisibleCheck, img);
        }

        public void AddMenuOfSeries(string menuName, string toggleMenuName, bool isVisibleCheck, Image img)
        {
            bcht_UnitedChart.AddMenuOfSeries(menuName, toggleMenuName, isVisibleCheck, img);
        }

        public void AddMenuOfSeries(BTeeChart.ChartMenuItem menu, string aliasMenuName, string toggleMenuName, bool isVisibleCheck, Image img)
        {
            bcht_UnitedChart.AddMenuOfSeries(menu, aliasMenuName, toggleMenuName, isVisibleCheck, img);
        }

        public void StartRealTime(double interval, int period, int saveCount)
        {
            _interval = interval;
            _period = period;
            _saveCount = saveCount;

            int nInterval = Convert.ToInt32(interval * 1000);

            bcht_UnitedChart.RealTimeStart(nInterval, period, saveCount);

            if (_timerRealTimeRefresh == null)
            {
                _timerRealTimeRefresh = new Timer();
                _timerRealTimeRefresh.Tick += new EventHandler(_timerRealTimeRefresh_Tick);
            }

            _timerRealTimeRefresh.Interval = nInterval;
            _timerRealTimeRefresh.Enabled = true;
            _timerRealTimeRefresh.Start();
        }

        public void StartRealTime(double interval, int period, int saveCount, DateTime pStartDateTime)
        {
            _interval = interval;
            _period = period;
            _saveCount = saveCount;

            int nInterval = Convert.ToInt32(interval * 1000);

            bcht_UnitedChart.RealTimeStart(nInterval, period, saveCount, pStartDateTime);

            if (_timerRealTimeRefresh == null)
            {
                _timerRealTimeRefresh = new Timer();
                _timerRealTimeRefresh.Tick += new EventHandler(_timerRealTimeRefresh_Tick);
            }

            _timerRealTimeRefresh.Interval = nInterval;
            _timerRealTimeRefresh.Enabled = true;
            _timerRealTimeRefresh.Start();
        }

        private void _timerRealTimeRefresh_Tick(object sender, EventArgs e)
        {
            if (bcht_UnitedChart.IsShowByGroup)
            {
                string[] charGroupNames = CommonUtility.ConvertDataColumnIntoArray(dt_SeriesGroup, Definition.COL_HEADER_KEY_SERIES_GROUP, true);

                foreach (string chartGroupName in charGroupNames)
                {
                    bcht_UnitedChart.SetActiveGroup(chartGroupName);

                    bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.AutomaticMaximum = !_isRealTimeCustomRangeMax;
                    bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.AutomaticMaximum = !_isRealTimeCustomRangeMax;
                    if (_isRealTimeCustomRangeMax)
                    {
                        bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.Maximum = _realTimeCustomRangeMax;
                        bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Maximum = _realTimeCustomRangeMax;
                    }

                    bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.AutomaticMinimum = !_isRealTimeCustomRangeMin;
                    bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.AutomaticMinimum = !_isRealTimeCustomRangeMin;
                    if (_isRealTimeCustomRangeMin)
                    {
                        bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.Minimum = _realTimeCustomRangeMin;
                        bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Minimum = _realTimeCustomRangeMin;
                    }
                }
            }
            else
            {
                bcht_UnitedChart.Chart.Chart.Axes.Left.AutomaticMaximum = !_isRealTimeCustomRangeMax;
                bcht_UnitedChart.Chart.Chart.Axes.Right.AutomaticMaximum = !_isRealTimeCustomRangeMax;
                if (_isRealTimeCustomRangeMax)
                {
                    bcht_UnitedChart.Chart.Chart.Axes.Left.Maximum = _realTimeCustomRangeMax;
                    bcht_UnitedChart.Chart.Chart.Axes.Right.Maximum = _realTimeCustomRangeMax;
                }

                bcht_UnitedChart.Chart.Chart.Axes.Left.AutomaticMinimum = !_isRealTimeCustomRangeMin;
                bcht_UnitedChart.Chart.Chart.Axes.Right.AutomaticMinimum = !_isRealTimeCustomRangeMin;
                if (_isRealTimeCustomRangeMin)
                {
                    bcht_UnitedChart.Chart.Chart.Axes.Left.Minimum = _realTimeCustomRangeMin;
                    bcht_UnitedChart.Chart.Chart.Axes.Right.Minimum = _realTimeCustomRangeMin;
                }
            }

            //강제 Refresh
            if (!bcht_UnitedChart.Chart.InvokeRequired)
            {
                bcht_UnitedChart.RefreshChart();
            }
        }

        public void EndRealTime()
        {
            bcht_UnitedChart.RealTimeEnd();

            if (_timerRealTimeRefresh != null)
                _timerRealTimeRefresh.Stop();
        }

        public void AddOneRow(string name, DataRow row)
        {
            bcht_UnitedChart.AddOneRow(name, row);
        }

        public Series GetChartSeries(int index)
        {
            return bcht_UnitedChart.Chart.Series[index];
        }

        public SeriesInfo GetSeriesInfoData(Series s)
        {
            return bcht_UnitedChart.GetSeriesInfo(s);
        }

        public int GetChartSeriesCount()
        {
            return bcht_UnitedChart.Chart.Series.Count;
        }

        public BTeeChart Get_Chart()
        {
            return bcht_UnitedChart;
        }

        public void Set_Chart(BTeeChart chart)
        {
            bcht_UnitedChart = chart;
        }

        public void ShowButtonList(bool bShow)
        {
            bapnl_Button.Visible = bShow;
        }

        public void DrawBullsEyeBase()
        {
            try
            {
                bcht_UnitedChart.Chart.Aspect.Elevation = 315;
                bcht_UnitedChart.Chart.Aspect.ElevationFloat = 315;
                bcht_UnitedChart.Chart.Aspect.Orthogonal = false;
                bcht_UnitedChart.Chart.Aspect.Perspective = 0;
                bcht_UnitedChart.Chart.Aspect.Rotation = 360;
                bcht_UnitedChart.Chart.Aspect.RotationFloat = 360;
                bcht_UnitedChart.Chart.Aspect.View3D = false;

                DataTable dt = new DataTable();
                dt.Columns.Add(Definition.CHART_KEY_X_COLUMNS);
                dt.Columns.Add(Definition.CHART_KEY_Y_COLUMNS);

                dt.Rows.Add(0, 0);

                Shape sh;

                SeriesInfo redCircle = new SeriesInfo(typeof(Shape), dt, Definition.CHART_KEY_X_COLUMNS, Definition.CHART_KEY_Y_COLUMNS);
                redCircle.SeriesColor = Color.FromArgb(255, 128, 128);
                sh = (Shape)bcht_UnitedChart.AddSeries(redCircle);
                sh.Style = ShapeStyles.Circle;
                sh.X0 = -100;
                sh.X1 = 100;
                sh.Y0 = -100;
                sh.Y1 = 100;
                sh.ShowInLegend = false;
                sh.Pen.Transparency = 70;

                SeriesInfo yellowCircle = new SeriesInfo(typeof(Shape), dt, Definition.CHART_KEY_X_COLUMNS, Definition.CHART_KEY_Y_COLUMNS);
                yellowCircle.SeriesColor = Color.FromArgb(255, 255, 128);
                sh = (Steema.TeeChart.Styles.Shape)bcht_UnitedChart.AddSeries(yellowCircle);
                sh.Style = ShapeStyles.Circle;
                sh.X0 = -70;
                sh.X1 = 70;
                sh.Y0 = -70;
                sh.Y1 = 70;
                sh.ShowInLegend = false;
                sh.Pen.Transparency = 70;

                SeriesInfo greenCircle = new SeriesInfo(typeof(Shape), dt, Definition.CHART_KEY_X_COLUMNS, Definition.CHART_KEY_Y_COLUMNS);
                greenCircle.SeriesColor = Color.FromArgb(128, 255, 128);
                sh = (Steema.TeeChart.Styles.Shape)bcht_UnitedChart.AddSeries(greenCircle);
                sh.Style = ShapeStyles.Circle;
                sh.X0 = -40;
                sh.X1 = 40;
                sh.Y0 = -40;
                sh.Y1 = 40;
                sh.ShowInLegend = false;
                sh.Pen.Transparency = 70;

                bcht_UnitedChart.Chart.Axes.Bottom.Visible = false;
                bcht_UnitedChart.Chart.Axes.Bottom.Automatic = true;
                bcht_UnitedChart.Chart.Axes.Left.Visible = false;
                bcht_UnitedChart.Chart.Axes.Left.Automatic = true;

                bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = true;

                bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.EMPTY;
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"DrawBullsEyeBase Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
        }

        public void DrawGaugeBase()
        {
            bcht_UnitedChart.AddColorBandOfHori(60.0, 100.0, Color.Green, Color.Green, Color.Green);
            bcht_UnitedChart.AddColorBandOfHori(30.0, 60.0, Color.Yellow, Color.Yellow, Color.Yellow);
            bcht_UnitedChart.AddColorBandOfHori(0.0, 30.0, Color.Red, Color.Red, Color.Red);

            //bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.EMPTY;
            bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = true;
            bcht_UnitedChart.Chart.Axes.Left.Automatic = false;
            bcht_UnitedChart.Chart.Axes.Left.Minimum = 0;
            bcht_UnitedChart.Chart.Axes.Left.Maximum = 100;
            bcht_UnitedChart.Chart.Axes.Left.MinimumOffset = 0;
        }

        public void RefreshChartUnitMarkAxes(SortedList<string, string> mappingData)
        {
            RefreshChartUnitMarkAxes(mappingData, false, null);
        }

        public void RefreshChartUnitMarkAxes(SortedList<string, string> mappingData, bool isSpecCheck, MakeParsingSpecSeriesName func)
        {
            List<SeriesInfo> allSeriesInfos = Get_Chart().GetAllSeriesInfos();
            foreach (SeriesInfo seriesInfo in allSeriesInfos)
            {
                string seriesKey = seriesInfo.SeriesName;

                if (isSpecCheck && func != null)
                {
                    seriesKey = func(seriesKey);
                }

                if (mappingData.ContainsKey(seriesKey))
                {
                    seriesInfo.YUnit = mappingData[seriesKey];
                }
            }

            DisplayAxesUnit();
        }

        public void RefreshChartUnitMarkAxes(DataTable refData, string keyColName, string unitColName)
        {
            RefreshChartUnitMarkAxes(refData, keyColName, unitColName, false, null);
        }

        public void RefreshChartUnitMarkAxes(DataTable refData, string keyColName, string unitColName, bool isSpecCheck, MakeParsingSpecSeriesName func)
        {
            List<SeriesInfo> allSeriesInfos = Get_Chart().GetAllSeriesInfos();
            foreach (SeriesInfo seriesInfo in allSeriesInfos)
            {
                string seriesKey = seriesInfo.SeriesName;

                if (isSpecCheck && func != null)
                {
                    seriesKey = func(seriesKey);
                }

		DataRow[] unitInfo = refData.Select(keyColName + " ='" + seriesKey.Replace("'", "''") + "'");
                if (unitInfo.Length > 0)
                {
                    seriesInfo.YUnit = unitInfo[0][unitColName].ToString();
                }
            }

            DisplayAxesUnit();
        }

        /// <summary>
        /// Series 의 Vertical Axes (Left/Right) 에 따라 자동으로 YUnit 의 위치를 조정, 화면에 표시합니다.
        /// </summary>
        public void DisplayAxesUnit()
        {
            string activeGroupName = bcht_UnitedChart.ActiveChartSeriesGroup.GroupName;

            string[] seriesGroups = CommonUtility.ConvertDataColumnIntoArray(dt_SeriesGroup, Definition.COL_HEADER_KEY_SERIES_GROUP, true);
            if (seriesGroups.Length > 0)
            {
                foreach (string seriesGroup in seriesGroups)
                {
                    bcht_UnitedChart.SetActiveGroup(seriesGroup);

                    // Common 에서 제공하는 Unit 위치 이동, 표시 메서드. (private --> public)
                    // Axes LEFT 가 있을 경우, 한 번 수행시 LEFT 만 체크하므로 RIGHT 도 체크할 수 있도록 두 번 수행시킴.
                    bcht_UnitedChart.ActiveChartSeriesGroup.DisplayAxisUnit(); // LEFT
                    bcht_UnitedChart.ActiveChartSeriesGroup.DisplayAxisUnit(); // RIGHT
                }
            }
            else
            {
                // Series Group 이 선택되지 않은 상태에서 다른방식으로 Axes 가 변경된 경우
                bcht_UnitedChart.ActiveChartSeriesGroup.DisplayAxisUnit(); // LEFT
                bcht_UnitedChart.ActiveChartSeriesGroup.DisplayAxisUnit(); // RIGHT
            }

            bcht_UnitedChart.SetActiveGroup(activeGroupName);
        }

        #endregion : Public

        #region : Button

        private void Click_ZOOM_IN_Button()
        {
            bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.DEFAULT;

            Popup.LotZoomPopup Zoom = new Popup.LotZoomPopup(this);
            Zoom.ShowDialog();
        }

        private void Click_CHANGE_X_AXIS_Button()
        {
            Click_CHANGE_X_AXIS_Button(null);
        }

        private void Click_CHANGE_X_AXIS_Button(string xLabel)
        {
            //Additional Problem??
            if (_dsChangeXAxis.Tables.Count == 0)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "Please Draw Chart");
                return;
            }

            if (string.IsNullOrEmpty(xLabel))
            {
                Popup.LotChangeXAxisPopup pop = new Popup.LotChangeXAxisPopup(this, _dsChangeXAxis);
                pop.ShowDialog();
                DialogResult dResult = pop.ButtonResult;

                if (dResult == DialogResult.OK)
                {
                    xLabel = pop.getXAxisColumn();
                }
                else
                {
                    return;
                }
            }

            if (xLabel == null)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "Please Select a Type");
                return;
            }

            EESProgressBar.ShowProgress(this, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_PLEASE_WAIT), false);

            if (xLabel.ToUpper().Equals("VALUE"))
            {
                bcht_UnitedChart.ChangeXLabelColumnDefault(xLabel);
                bcht_UnitedChart.XAxisLabel = BTeeChart.XAxisLabelType.VALUE;
            }
            else if (xLabel.ToUpper().Equals("TIME"))
            {
                if (bcht_UnitedChart.XAxisLabel != BTeeChart.XAxisLabelType.VALUE)
                {
                    bcht_UnitedChart.XAxisLabel = BTeeChart.XAxisLabelType.VALUE;
                }
                bcht_UnitedChart.ChangeXLabelColumnDefault(xLabel);
                bcht_UnitedChart.XAxisLabel = BTeeChart.XAxisLabelType.TIME_ELAPSE_BY_SERIES;
            }
            else
            {
                if (bcht_UnitedChart.XAxisLabel != BTeeChart.XAxisLabelType.VALUE)
                {
                    bcht_UnitedChart.XAxisLabel = BTeeChart.XAxisLabelType.VALUE;
                }
                bcht_UnitedChart.ChangeXLabelColumn(xLabel);
                //FDC-3645 문제
                bcht_UnitedChart.XAxisLabel = BTeeChart.XAxisLabelType.LABEL;
            }

            bcht_UnitedChart.AdditionalRefresh();

            this.MsgClose();
        }


        private void Click_TOOL_TIP_COMMAND_Button()
        {
            if (_toggleTooltipAddComment)
            {
                DisableTooltipAddComment();
            }
            else
            {                
                EnableTooltipAddComment();
            }
        }

        private void EnableTooltipAddComment()
        {
            _toggleTooltipAddComment = true;

            if (!bcht_UnitedChart.IsKeepToolTip)
            {
                bcht_UnitedChart.IsKeepToolTip = true;
            }

            //for Default Context Menu
            if (!_lstSeriesContextMenu.Contains(ADD_COMMENT))
            {
                _lstSeriesContextMenu.Add(ADD_COMMENT);

                bcht_UnitedChart.AddMenuOfSeries(BTeeChart.ChartMenuItem.ADD_COMMENT_TO_TOOLTIP, ADD_COMMENT);
                bcht_UnitedChart.AddMenuItemComplete();
            }

            //for Custom Context Menu
            if (_listCustomContextMenuForSeries != null && _listCustomContextMenuForSeries.Count > 0)
            {
                foreach (List<string> menuItems in _listCustomContextMenuForSeries.Values)
                {
                    if (!menuItems.Contains(ADD_COMMENT))
                    {
                        menuItems.Add(ADD_COMMENT);
                    }
                }
            }
        }

        private void DisableTooltipAddComment()
        {
            _toggleTooltipAddComment = false;

            bcht_UnitedChart.IsKeepToolTip = false;

            //for Default Context Menu
            if (_lstSeriesContextMenu.Contains(ADD_COMMENT))
            {
                _lstSeriesContextMenu.Remove(ADD_COMMENT);

                bcht_UnitedChart.RemoveSeriesMenu(BTeeChart.ChartMenuItem.ADD_COMMENT_TO_TOOLTIP);
                bcht_UnitedChart.AddMenuItemComplete();
            }

            //for Custom Context Menu
            if (_listCustomContextMenuForSeries != null && _listCustomContextMenuForSeries.Count > 0)
            {
                foreach (List<string> menuItems in _listCustomContextMenuForSeries.Values)
                {
                    if (menuItems.Contains(ADD_COMMENT))
                    {
                        menuItems.Remove(ADD_COMMENT);
                    }
                }
            }
        }

        private void Click_SNAP_SHOT_Button()
        {
            // P3-2284 - Fault & Alarm > Trace Data > Snap Shot , Chart를 그리기 전에 실행 시, Snap Shot 되지 않음 2010.10.19 by ANDREW KO
            if (_dsChartSeriesData != null)
            {
                if (bcht_UnitedChart.ClickAction == BTeeChart.ChartClickAction.SNAPSHOT)
                    bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.DEFAULT;
                else
                {
                    ClearPointMarking();
                    ClearUserComment();
                    bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.SNAPSHOT;
                }
            }
            else
                MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(Definition.MSG_KEY_NO_FUNCTION_WITHOUT_DRAW_CHART));
        }

        private void Click_LEGEND_VISIBLITY_Button()
        {
            bcht_UnitedChart.LegendVisible = !bcht_UnitedChart.LegendVisible;
        }

        private void Click_LEGEND_ALL_CHECK_Button()
        {
            _isSeriesAllCheck = !_isSeriesAllCheck;
            bcht_UnitedChart.SetSeriesAllCheck(_isSeriesAllCheck);
        }

        public void Click_SERIES_SHIFT_Button()
        {
            Popup.LotSelectSeriesPopup Shift = new Popup.LotSelectSeriesPopup();
            Shift.ShowDialog();

            switch (Shift.SelectedIndex)
            {
                case 0:
                    Click_SERIES_SHIFT_HORI_Button();
                    break;

                case 1:
                    Click_SERIES_SHIFT_VERT_Button();
                    break;

                case 2:
                    Click_SAME_START_POINT_Button();
                    break;

                case 3:
                    Click_CLEAR_SHIFT_Button();
                    break;
            }
        }

        private int chartTypeNum = 0;//2016.01.15 dkshin chartTypeNmae add.

        public int chartTypeNumVal
        {
            get { return chartTypeNum; }
            set { chartTypeNum = value; }
        }

        public void Click_SERIES_DETAIL_ANALYSIS_Button()
        {
            Popup.LotSeriesDetailAnalysisPopup Detail = new Popup.LotSeriesDetailAnalysisPopup();
            Detail.ShowDialog();

            chartTypeNum = Detail.ChartTypeNumVal;//2016.01.15 dkshin chartTypeNmae add.

            switch (chartTypeNum)
            {
                case 0:
                    Click_INITIALIZE_Button();
                    break;

                case 1:
                    Click_LOT_TO_LOT_Button();
                    break;

                case 2:
                    Click_SLOT_TO_SLOT_Button();
                    break;

                case 3:
                    Click_STEP_TO_STEP_Button();
                    break;
            }
        }

        public void Click_SERIES_SHIFT_HORI_Button()
        {
            bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.SERIES_SHIFT_HORI;
        }

        public void Click_SERIES_SHIFT_VERT_Button()
        {
            bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.SERIES_SHIFT_VERT;
        }

        public void Click_SAME_START_POINT_Button()
        {
            bcht_UnitedChart.ShiftEqualStartSeries(PeakPerformance.Client.BISTelControl.BTeeCharts.ChartAction.ShiftChartClickAction.ShiftDirectionAxis.BOTH);
        }

        private void Click_EXCEL_EXPORT_Button()
        {
            DataSet ds = _dsTmp;
            if (ds.Tables.Count > 0)
            {
                try
                {
                    List<string> excludeColumns = new List<string>();

                    excludeColumns.Add("STEP_SUM_SECTION");
                    excludeColumns.Add(Definition.TCOL_SPLIT_SOURCE_YN);

                    bcht_UnitedChart.ExportDataForExcel(null, true, excludeColumns);
                }
                catch (System.IO.FileNotFoundException exec)
                {
                    MSGHandler.DisplayMessage(MSGType.Information,
                                              exec.GetType() +
                                              MSGHandler.GetMessage(Definition.MSG_KEY_EXCEL_NOT_EXIST));
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
                }
            }
            else
            {
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NO_FUNCTION_WITHOUT_DRAW_CHART));
            }
        }

        private void Click_DELETE_BLANK_Button()
        {
            _bRegular = !_bRegular;
            bcht_UnitedChart.SetXAxisCustomInterval(_bRegular);

            List<SeriesInfo> SeriesInfoList = bcht_UnitedChart.GetAllSeriesInfos();
            Axis DefaultVertAxis = bcht_UnitedChart.Chart.Axes.Custom[0];

            ArrayList alFaultVert = new ArrayList();

            Axis DefaultFaultVertAxis = null;

            foreach (SeriesInfo Info in SeriesInfoList)
            {
                foreach (IAdditionalSeriesInfo AdditionalSeriesInfo in Info.AdditionalInfo)
                {
                    if (AdditionalSeriesInfo.ContentName.Equals("Fault_Level"))
                    {
                        alFaultVert.Add(AdditionalSeriesInfo.Series.GetVertAxis);
                        alFaultVert.Add(AdditionalSeriesInfo.Series.CustomVertAxis);
                    }
                }
            }

            foreach (Axis axis in bcht_UnitedChart.Chart.Axes.Custom)
            {
                for (int i = 0; i < alFaultVert.Count; i++)
                {
                    if (axis == alFaultVert[i])
                    {
                        DefaultFaultVertAxis = axis;
                    }
                }
            }

            foreach (SeriesInfo Info in SeriesInfoList)
            {
                Axis tmpHorizAxis = Info.Series.GetHorizAxis;

                foreach (IAdditionalSeriesInfo AdditionalSeriesInfo in Info.AdditionalInfo)
                {
                    if (AdditionalSeriesInfo.ContentName.Equals("step") || AdditionalSeriesInfo.ContentName.Equals("slot"))
                    {
                        AdditionalSeriesInfo.Series.CustomHorizAxis = tmpHorizAxis;
                        AdditionalSeriesInfo.Series.CustomVertAxis = DefaultVertAxis;
                    }
                    if (AdditionalSeriesInfo.ContentName.Equals("Fault_Level"))
                    {
                        AdditionalSeriesInfo.Series.CustomHorizAxis = tmpHorizAxis;
                        AdditionalSeriesInfo.Series.CustomVertAxis = DefaultFaultVertAxis;
                    }
                }
            }

            if (!_bRegular)
            {
                if (bcht_UnitedChart.IsShowByGroup)
                {
                    string[] seriesGroups = CommonUtility.ConvertDataColumnIntoArray(dt_SeriesGroup, Definition.COL_HEADER_KEY_SERIES_GROUP, true);
                    foreach (string seriesGroup in seriesGroups)
                    {
                        bcht_UnitedChart.SetActiveGroup(seriesGroup);

                        bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Bottom.MinimumOffset = _xAxisMinOffset;
                        bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Bottom.MaximumOffset = _xAxisMaxOffset;
                    }
                }
                else
                {
                    bcht_UnitedChart.Chart.Axes.Bottom.MinimumOffset = _xAxisMinOffset;
                    bcht_UnitedChart.Chart.Axes.Bottom.MaximumOffset = _xAxisMaxOffset;
                }
            }
        }

        public void Click_CLEAR_SHIFT_Button()
        {
            bcht_UnitedChart.ClearShift();
        }

        private void Click_POINT_MARKING_Button()
        {
            if (_isPointMarking)
            {
                bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.DEFAULT;
                _isPointSelected = false;

                List<Series> lSeries = bcht_UnitedChart.GetAllSeries();

                int seriesCount = lSeries.Count;
                for (int index1 = seriesCount - 1; index1 >= 0; index1--)
                {
                    if (lSeries[index1] is Shape)
                        bcht_UnitedChart.RemoveSeries(lSeries[index1], false);
                }

                _isPointMarking = false;
            }
            else
            {
                if (_shapeSeries != null && bcht_UnitedChart.Chart.Series.IndexOf(_shapeSeries) > -1)
                    bcht_UnitedChart.Chart.Series.Remove(_shapeSeries);

                _shapeSeries = new Shape();
                bcht_UnitedChart.Chart.Series.Add(_shapeSeries);
                _shapeSeries.Active = false;
                _shapeSeries.ShowInLegend = false;
                _shapeSeries.Pen.Style = System.Drawing.Drawing2D.DashStyle.Solid;
                _shapeSeries.Style = ShapeStyles.Rectangle;
                _shapeSeries.XYStyle = ShapeXYStyles.Axis;
                _shapeSeries.Color = Color.FromArgb(125, Color.Blue);
                _shapeSeries.Pen.Color = Color.FromArgb(200, Color.Blue);

                bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.SELECTED_SERIESPOINT;
                _isPointMarking = true;
            }
        }

        public void ClearPointMarking()
        {
            if (_isPointMarking) Click_POINT_MARKING_Button();
        }

        private void bcht_UnitedChart_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (_isPointMarking)
                {
                    _startPositionX = e.X;
                    _startPositionY = e.Y;

                    if (_isPressedCTRL && !_isPointSelected)
                    {
                        _shapeSeries = new Shape();
                        bcht_UnitedChart.Chart.Series.Add(_shapeSeries);
                        _shapeSeries.Active = false;
                        _shapeSeries.ShowInLegend = false;
                        _shapeSeries.Pen.Style = System.Drawing.Drawing2D.DashStyle.Solid;
                        _shapeSeries.Style = ShapeStyles.Rectangle;
                        _shapeSeries.XYStyle = ShapeXYStyles.Axis;
                        _shapeSeries.Color = Color.FromArgb(125, Color.Blue);
                        _shapeSeries.Pen.Color = Color.FromArgb(200, Color.Blue);
                    }

                    _isPointSelected = true;
                    bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.SELECTED_SERIESPOINT;
                }
                else
                {
                    _isPointSelected = false;
                }
            }
        }

        public DataSet GetSelectedPointData(bool isGroupBySeries)
        {
            DataSet dsSelectedData = null;

            if (_isPointMarking)
            {
                dsSelectedData = new DataSet();

                List<Series> lSeries = bcht_UnitedChart.GetAllSeries();

                for (int i = 0; i < lSeries.Count; i++)
                {
                    if (lSeries[i] is Shape)
                    {
                        Shape s = (Shape)lSeries[i];
                        if (!s.Active || !s.Visible) continue;

                        DateTime dtX0 = Steema.TeeChart.Utils.DateTime(s[0].X);
                        DateTime dtX1 = Steema.TeeChart.Utils.DateTime(s[1].X);

                        double xMin = Convert.ToDouble(s[0].X);
                        double xMax = Convert.ToDouble(s[1].X);

                        double yMin = Convert.ToDouble(s.YValues.Minimum);
                        double yMax = Convert.ToDouble(s.YValues.Maximum);

                        for (int j = 0; j < _dsChartSeriesData.Tables.Count; j++)
                        {
                            Series s2 = GetSeriesByName(_dsChartSeriesData.Tables[j].TableName);
                            SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(s2);

                            DataRow[] drX;

                            if (si.SeriesData.Columns[si.XColumn].DataType.Equals(typeof(System.DateTime)))
                                drX = _dsChartSeriesData.Tables[j].Select(string.Format("({0} >= '{1}' AND {0} <= '{2}') OR ({0} >= '#{1}#' AND {0} <= '#{2}#')", si.XColumn, dtX0, dtX1));
                            else if (si.SeriesData.Columns[si.XColumn].DataType.Equals(typeof(string)))
                                drX = _dsChartSeriesData.Tables[j].Select(string.Format("{0} >= '{1}' AND {0} <= '{2}'", si.XColumn, xMin, xMax));
                            else
                                drX = _dsChartSeriesData.Tables[j].Select(string.Format("{0} >= {1} AND {0} <= {2}", si.XColumn, xMin, xMax));

                            if (drX.Length > 0) //drX != null &&
                            {
                                DataSet dsTemp = new DataSet();
                                dsTemp.Merge(drX);

                                if (!isGroupBySeries) dsTemp.Tables[0].TableName = "SelectedPointData";

                                DataRow[] drY = dsTemp.Tables[0].Select(string.Format("({0} >= {1} AND {0} <= {2}) OR ({0} >= '{1}' AND {0} <= '{2}')", si.YColumn, yMin, yMax));
                                dsSelectedData.Merge(drY);

                                dsTemp.Clear();
                                dsTemp.Dispose();
                            }
                        }
                    }
                }
            }

            return dsSelectedData;
        }

        private void bcht_UnitedChart_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                _isPressedCTRL = false;
            }
        }

        private void bcht_UnitedChart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                _isPressedCTRL = true;
            }
        }

        private void Click_VARIATION_Button()
        {
            this._isClickVariableButton = !this._isClickVariableButton;
            if (this._isClickVariableButton)
            {
                bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.DELTA;
            }
        }

        private void Click_REALTIME_Button()
        {
            //To configure the Refresh Interval.
            eFDC.Page.Common.Popup.RealTimePopup realTimePopup = new eFDC.Page.Common.Popup.RealTimePopup();

            realTimePopup.IntervalPopup = _interval;
            realTimePopup.PeriodPopup = _period;
            realTimePopup.SaveCountPopup = _saveCount;

            realTimePopup.SetText(_interval, _period, _saveCount);

            if (realTimePopup.ShowDialog() == DialogResult.OK)
            {
                _interval = realTimePopup.IntervalPopup;
                _period = realTimePopup.PeriodPopup;
                _saveCount = realTimePopup.SaveCountPopup;

                int nInterval = Convert.ToInt32(_interval * 1000);

                if (Itemkey == Definition.GAGE_CHART)
                {
                    _gaugeInterval = _interval;
                    _gaugePeriod = _period;
                    _gaugeSaveCount = _saveCount;
                }

                if (_timerRealTimeRefresh != null)
                    _timerRealTimeRefresh.Stop();

                bcht_UnitedChart.RealTimeEnd();

                DateTime dt = DateTime.FromOADate(bcht_UnitedChart.Chart.Axes.Bottom.Maximum);
                bcht_UnitedChart.RealTimeStart(nInterval, _period, _saveCount, dt);

                if (_timerRealTimeRefresh != null)
                {
                    _timerRealTimeRefresh.Interval = nInterval;
                    _timerRealTimeRefresh.Start();
                }
            }
        }

        private void Click_MULTI_TOOL_TIP_Button()
        {
            bcht_UnitedChart.IsMultiToolTip = false;

            if (_toggleTooltipAddComment)
            {
                DisableTooltipAddComment();
            }
            else
            {
                bcht_UnitedChart.IsKeepToolTip = !bcht_UnitedChart.IsKeepToolTip;
            }
        }

        private void Click_COPY_CHART_Button()
        {
            if (_useTraceDataForMemroy)
            {
                bcht_UnitedChart.ChartCopyToClipboard();
            }
            else
            {
                DataSet ds = _dsTmp;
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Dictionary<string, int> dicMessageFormat = new Dictionary<string, int>();
                    Dictionary<string, string> dicMessageValue = new Dictionary<string, string>();

                    if (ds.Tables[0].Columns.Contains(Definition.BLOB_FIELD_NAME_MODULE_ID))
                    {
                        string moduleId = ds.Tables[0].Rows[0][Definition.BLOB_FIELD_NAME_MODULE_ID].ToString();
                        if (!string.IsNullOrEmpty(moduleId))
                        {
                            ArrayList moduleIdList = new ArrayList();
                            moduleIdList.Add(moduleId);

                            LinkedList llstData = new LinkedList();
                            llstData.Add(Definition.CONDITION_KEY_MODULE_ID_LIST, moduleIdList);

                            DataSet dsEqpAlias = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetEqpAliasByModules(llstData.GetSerialData());
                            if (dsEqpAlias.Tables.Count > 0 && dsEqpAlias.Tables[0].Rows.Count == 1)
                            {
                                string eqpAlias = dsEqpAlias.Tables[0].Rows[0][Definition.CONDITION_KEY_EQP_ALIAS].ToString();
                                dicMessageFormat.Add("EQP Alias", 14);
                                dicMessageValue.Add("EQP Alias", eqpAlias);

                                string moduleAlias = dsEqpAlias.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ALIAS].ToString();
                                dicMessageFormat.Add("Module Alias", 12);
                                dicMessageValue.Add("Module Alias", moduleAlias);
                            }
                        }
                    }

                    if (ds.Tables.Count == 1)
                    {
                        if (ds.Tables[0].Columns.Contains(Definition.BLOB_FIELD_NAME_LOTID))
                        {
                            string lotId = ds.Tables[0].Rows[0][Definition.BLOB_FIELD_NAME_LOTID].ToString();

                            dicMessageFormat.Add("LOT ID", 14);
                            dicMessageValue.Add("LOT ID", lotId);
                        }

                        if (ds.Tables[0].Columns.Contains(Definition.BLOB_FIELD_NAME_RECIPE))
                        {
                            string recipeId = ds.Tables[0].Rows[0][Definition.BLOB_FIELD_NAME_RECIPE].ToString();

                            dicMessageFormat.Add("RECIPE", 14);
                            dicMessageValue.Add("RECIPE", recipeId);
                        }
                    }

                    // Add Message To Chart
                    //==================================================================================
                    if (dicMessageFormat.Count > 0 && dicMessageValue.Count > 0)
                    {
                        System.Text.StringBuilder sbMessageInfo = new System.Text.StringBuilder();

                        bool isFirstMessage = true;
                        foreach (string key in dicMessageFormat.Keys)
                        {
                            if (!isFirstMessage)
                            {
                                sbMessageInfo.AppendLine();
                            }

                            int distance = dicMessageFormat[key];
                            string value = dicMessageValue[key];

                            string messageFormat = " {0,-" + distance + "} : {1} ";
                            sbMessageInfo.Append(string.Format(messageFormat, key, value));

                            isFirstMessage = false;
                        }

                        bcht_UnitedChart.AddMessageToChart(sbMessageInfo.ToString(), 0, 67);
                    }

                    if (bcht_UnitedChart.IsShowByGroup)
                    {
                        bcht_UnitedChart.ChartGroupCopyToClipboard();
                    }
                    else
                    {
                        bcht_UnitedChart.ChartCopyToClipboard();
                    }
                    bcht_UnitedChart.RemoveMessageToChart();
                }
                else
                {
                    ////P3-2361 - Trace Data에서 검색 전에, Copy Chart 실행 시, Error 발생 2010.10.09 by ANDREW KO
                    //MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_EMPTY_COPY_CHART));
                    if (bcht_UnitedChart.IsShowByGroup)
                    {
                        bcht_UnitedChart.ChartGroupCopyToClipboard();
                    }
                    else
                    {
                        bcht_UnitedChart.ChartCopyToClipboard();
                    }
                }
            }
        }

        private void Click_CHANGE_SERIES_STYLE_Button()
        {
            if (bcht_UnitedChart.Chart.Series != null)
            {
                switch (_changeSeriesStyle)
                {
                    case 0:
                        bcht_UnitedChart.ChangeAllSeriesStyle(typeof(Line));
                        _changeSeiiesStyleMath++;
                        _changeSeriesStyle = _changeSeiiesStyleMath % 2;
                        break;

                    case 1:
                        bcht_UnitedChart.ChangeAllSeriesStyle(typeof(Points));
                        _changeSeiiesStyleMath++;
                        _changeSeriesStyle = _changeSeiiesStyleMath % 2;
                        break;
                }
            }
        }

        private void Click_CHANGE_LEGEND_LOCATION_Button()
        {
            if (bcht_UnitedChart.LegendPosition.ToString() == Definition.Right)
            {
                bcht_UnitedChart.LegendPosition = Steema.TeeChart.LegendAlignments.Bottom;
                _legendLocation = Definition.Bottom;
            }
            else if (bcht_UnitedChart.LegendPosition.ToString() == Definition.Bottom)
            {
                bcht_UnitedChart.LegendPosition = Steema.TeeChart.LegendAlignments.Left;
                _legendLocation = Definition.Left;
            }
            else if (bcht_UnitedChart.LegendPosition.ToString() == Definition.Left)
            {
                bcht_UnitedChart.LegendPosition = Steema.TeeChart.LegendAlignments.Top;
                _legendLocation = Definition.Top;
            }
            else
            {
                bcht_UnitedChart.LegendPosition = Steema.TeeChart.LegendAlignments.Right;
                _legendLocation = Definition.Right;
            }
        }

        //FDC-3645
        public void Click_INITIALIZE_Button()
        {
            if (_dsTmp != null)
            {
                _sXFieldNameTmp = Definition.BLOB_FIELD_NAME_TIME;
                Click_CHANGE_X_AXIS_Button(_sXFieldNameTmp); // 같은 동작. Progress Bar 포함.
                //bcht_UnitedChart.ChangeXLabelColumnDefault(_sXFieldNameTmp);
                //bcht_UnitedChart.XAxisLabel = BTeeChart.XAxisLabelType.VALUE;

                Clear();

                if (GetCurrentSeriesList != null)
                    GetCurrentSeriesList(null);

                SetSeriesDetailAnalysisInfo(false, false, false);

                //_sXFieldNameTmp = Definition.BLOB_FIELD_NAME_TIME;//2016.01.15 dkshin chartTypeNmae add.
                DrawUTChart(_charttmp, _typetmp, _dsTmp, _seriesNameTmp, _sXFieldNameTmp, _sYFieldNameTmp, ChartForm.Expand);

            }
        }

        public void Click_LOT_TO_LOT_Button()
        {
            if (_dsTmp != null)
            {
                Clear();

                SetDefaultChartInfo();

                SetSeriesDetailAnalysisInfo(true, false, false);
                DrawUTChart(_charttmp, _typetmp, _dsTmp, _seriesNameTmp, _sXFieldNameTmp, _sYFieldNameTmp, ChartForm.Lot_To_Lot);

                Click_CHANGE_X_AXIS_Button("TIME"); // Time Elapse by Series 로 X 축을 초기화
            }
        }

        public void Click_SLOT_TO_SLOT_Button()
        {
            if (_dsTmp != null)
            {
                Clear();

                SetSeriesDetailAnalysisInfo(false, true, false);
                _isSlotToSlotButton = true;

                SetDefaultChartInfo();

                _sXFieldNameTmp = Definition.BLOB_FIELD_NAME_TIME_SLOT;//2016.01.15 dkshin chartTypeNmae add.
                DrawUTChart(_charttmp, _typetmp, _dsTmp, _seriesNameTmp, _sXFieldNameTmp, _sYFieldNameTmp, ChartForm.Slot_To_Slot);

                Click_CHANGE_X_AXIS_Button("TIME"); // Time Elapse by Series 로 X 축을 초기화
            }
        }

        public void Keep_Click_STEP_TO_STEP_Button()
        {
            try
            {
                if (_dsTmp != null)
                {
                    DataSet dsReconstruction = new DataSet();
                    //DataTable dt_Step = null;
                    //List<string> slotList = new List<string>();
                    //List<string> stepList = new List<string>();
                    List<string> stepListCombo = new List<string>();

                    string eqpID = string.Empty;
                    string moduleAlias = string.Empty;
                    string lotID = string.Empty;
                    string Recipe = string.Empty;
                    string Parameter = string.Empty;
                    string Slot = string.Empty;
                    string Step = string.Empty;
                    string SlotStep = string.Empty;

                    #region MyRegion

                    //for (int i = 0; i < ds_tmp.Tables.Count; i++)
                    //{
                    //    for (int j = 0; j < ds_tmp.Tables[i].Rows.Count; j++)
                    //    {
                    //        if (_useTraceDataForMemroy)
                    //        {
                    //            eqpID = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_EQP_ID];
                    //            moduleAlias = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_MODULE_ALIAS];

                    //            lotID = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_LOTID];
                    //            Recipe = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                    //            Parameter = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                    //        }
                    //        else
                    //        {
                    //            eqpID = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_EQP_ID].ToString();
                    //            moduleAlias = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_MODULE_ALIAS].ToString();

                    //            lotID = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                    //            Recipe = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                    //            Parameter = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                    //        }

                    //        Slot = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                    //        Step = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_STEP].ToString();
                    //        SlotStep = Slot + Step;

                    //        if (!stepListCombo.Contains(Step))
                    //        {
                    //            stepListCombo.Add(Step);
                    //        }

                    //        if (!stepList.Contains(SlotStep))
                    //        {
                    //            stepList.Add(SlotStep);
                    //            if (dt_Step != null)
                    //            {
                    //                ds_Reconstruction.Tables.Add(dt_Step);
                    //            }
                    //            dt_Step = new DataTable();
                    //            dt_Step = ds_tmp.Tables[0].Clone();
                    //            if (Slot == "")
                    //            {
                    //                if (Step == "")
                    //                {
                    //                    dt_Step.TableName = string.Format("{0}^{1}^{2}^{3}^{4}^NULL^NULL", eqpID, moduleAlias, lotID, Recipe, Parameter);
                    //                }
                    //                else
                    //                {
                    //                    dt_Step.TableName = string.Format("{0}^{1}^{2}^{3}^{4}^NULL^{5}", eqpID, moduleAlias, lotID, Recipe, Parameter, Step);
                    //                }
                    //            }
                    //            else
                    //            {
                    //                if (Step == "")
                    //                {
                    //                    dt_Step.TableName = string.Format("{0}^{1}^{2}^{3}^{4}^{5}^NULL", eqpID, moduleAlias, lotID, Recipe, Parameter, Slot);
                    //                }
                    //                else
                    //                {
                    //                    dt_Step.TableName = string.Format("{0}^{1}^{2}^{3}^{4}^{5}^{6}", eqpID, moduleAlias, lotID, Recipe, Parameter, Slot, Step);
                    //                }
                    //            }
                    //            dt_Step.ImportRow(ds_tmp.Tables[i].Rows[j]);
                    //        }
                    //        else
                    //        {
                    //            dt_Step.ImportRow(ds_tmp.Tables[i].Rows[j]);
                    //        }

                    //    }

                    //    stepList.Clear();
                    //}

                    //ds_Reconstruction.Tables.Add(dt_Step);

                    #endregion MyRegion

                    string strTableName = string.Empty;

                    for (int i = 0; i < _dsTmp.Tables.Count; i++)
                    {
                        for (int j = 0; j < _dsTmp.Tables[i].Rows.Count; j++)
                        {
                            if (_useTraceDataForMemroy)
                            {
                                eqpID = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_EQP_ID];
                                moduleAlias = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_MODULE_ALIAS];

                                lotID = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_LOTID];
                                Recipe = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                                Parameter = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                            }
                            else
                            {
                                eqpID = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_EQP_ID].ToString();
                                moduleAlias = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_MODULE_ALIAS].ToString();

                                lotID = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                                Recipe = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                                Parameter = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                            }

                            Slot = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                            Step = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_STEP].ToString();

                            if (!stepListCombo.Contains(Step))
                            {
                                stepListCombo.Add(Step);
                            }

                            if (Slot == "")
                            {
                                //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
                                //strTableName = Step == ""
                                //    ? string.Format("{0}^{1}^{2}^{3}^{4}^NULL^NULL", eqpID, moduleAlias, lotID, Recipe, Parameter)
                                //    : string.Format("{0}^{1}^{2}^{3}^{4}^NULL^{5}", eqpID, moduleAlias, lotID, Recipe, Parameter, Step);
                                strTableName = Step == ""
                                    ? string.Format("NULL^NULL^{0}^{1}^{2}^NULL^NULL", lotID, Recipe, Parameter)
                                    : string.Format("NULL^NULL^{0}^{1}^{2}^NULL^{3}", lotID, Recipe, Parameter, Step);
                            }
                            else
                            {
                                //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
                                //strTableName = Step == ""
                                //                   ? string.Format("{0}^{1}^{2}^{3}^{4}^{5}^NULL", eqpID, moduleAlias, lotID, Recipe, Parameter, Slot)
                                //                   : string.Format("{0}^{1}^{2}^{3}^{4}^{5}^{6}", eqpID, moduleAlias, lotID, Recipe, Parameter, Slot, Step);
                                strTableName = Step == ""
                                                   ? string.Format("NULL^NULL^{0}^{1}^{2}^{3}^NULL", lotID, Recipe, Parameter, Slot)
                                                   : string.Format("NULL^NULL^{0}^{1}^{2}^{3}^{4}", lotID, Recipe, Parameter, Slot, Step);
                            }

                            if (dsReconstruction.Tables.Contains(strTableName))
                                dsReconstruction.Tables[strTableName].ImportRow(_dsTmp.Tables[i].Rows[j]);
                            else
                            {
                                DataTable dtStep = _dsTmp.Tables[0].Clone();
                                dtStep.ImportRow(_dsTmp.Tables[i].Rows[j]);
                                dtStep.TableName = strTableName;

                                dsReconstruction.Tables.Add(dtStep);
                            }
                        }
                    }

                    _dsStep = new DataSet();
                    _dsStep.Merge(dsReconstruction);
                    int tableCount = _dsStep.Tables.Count;
                    for (int i = 0; i < tableCount; i++)
                    {
                        //2016.01.15 dkshin chartTypeNmae add.
                        //_dsStep.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));
                        if (!_dsStep.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_TIME_LOT))
                            _dsStep.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));

                        DateTime dt_Start = new DateTime();
                        DateTime dt_Temp = new DateTime();
                        dt_Start = (DateTime)_dsStep.Tables[i].Rows[0][Definition.CONDITION_KEY_TIME];

                        int rowCount = _dsStep.Tables[i].Rows.Count;
                        for (int j = 0; j < rowCount; j++)
                        {
                            dt_Temp = (DateTime)_dsStep.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];

                            if (dt_Start > dt_Temp)
                                dt_Start = dt_Temp;
                        }

                        for (int j = 0; j < rowCount; j++)
                        {
                            DateTime dt_New = new DateTime();
                            DateTime dt_First = new DateTime();
                            DateTime dt_Second = new DateTime();

                            dt_First = dt_Start;
                            dt_Second = (DateTime)_dsStep.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
                            dt_New = dt_Second.AddTicks(-(dt_First.Ticks));

                            dt_New = dt_New.AddYears(2007);

                            _dsStep.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = dt_New;
                        }
                    }

                    DataTable dtSpred = new DataTable();
                    dtSpred.Columns.Add(Definition.COL_HEADER_KEY_SERIES_NAME);

                    int count = _dsStep.Tables.Count;
                    for (int i = 0; i < count; i++)
                        dtSpred.Rows.Add(_dsStep.Tables[i].TableName);

                    MsgClose();//2016.01.15 dkshin chartTypeNmae add.

                    eFDC.Page.Common.Popup.StepToStepPopup stepToStep = new eFDC.Page.Common.Popup.StepToStepPopup();
                    stepToStep.SetSpread(dtSpred);

                    string[] stepListComboBox = new string[stepListCombo.Count];
                    for (int i = 0; i < stepListCombo.Count; i++)
                        stepListComboBox[i] = stepListCombo[i];

                    stepToStep.SetComboList(stepListComboBox);

                    if (stepToStep.ShowDialog() == DialogResult.OK)
                    {
                        stepToStep.Close();
                        MsgShow("LOADING DATA");
                        //2016-01-26 dkshin series check
                        if (stepToStep.TableNameArrayList.Count < 1)
                        {
                            MsgClose();
                            //MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_SELECT_SINGLE_ONE), "Series Name"));
                            MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_CHECKBOX));
                            Keep_Click_STEP_TO_STEP_Button();
                            return;
                        }
                        else
                        {
                            _stepTableNameList = stepToStep.TableNameArrayList;

                            if (GetCurrentSeriesList != null)
                                GetCurrentSeriesList(_stepTableNameList);

                            try
                            {
                                tableCount = _dsStep.Tables.Count;
                                for (int i = tableCount - 1; i >= 0; i--)
                                {
                                    if (!stepToStep.TableNameArrayList.Contains(_dsStep.Tables[i].TableName))
                                        _dsStep.Tables.RemoveAt(i);
                                }
                                _isOriginalData = false;
                                bcht_UnitedChart.ClearChart();
                                _dsChartSeriesData = _dsStep;
                                _sChartStatus = Definition.BUTTON_KEY_CHART_STEP_TO_STEP;

                                SetDefaultChartInfo();

                                DrawUTChart(_charttmp, _typetmp, _dsStep, _seriesNameTmp, Definition.BLOB_FIELD_NAME_TIME_LOT, _sYFieldNameTmp, false);

                                SetSeriesDetailAnalysisInfo(false, false, false);
                            }
                            catch (Exception exec)
                            {
                                Console.WriteLine(exec.ToString());
                                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
                            }
                        }
                    }
                    else
                    {
                        Click_INITIALIZE_Button();
                    }

                    Click_CHANGE_X_AXIS_Button("TIME"); // Time Elapse by Series 로 X 축을 초기화
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"Click_STEP_TO_STEP_Button Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
            finally
            {
                MsgClose();
            }
        }

        public void Click_STEP_TO_STEP_Button()
        {
            try
            {
                if (_dsTmp != null)
                {
                    DataSet dsReconstruction = new DataSet();
                    //DataTable dt_Step = null;
                    //List<string> slotList = new List<string>();
                    //List<string> stepList = new List<string>();
                    List<string> stepListCombo = new List<string>();

                    string eqpID = string.Empty;
                    string moduleAlias = string.Empty;
                    string lotID = string.Empty;
                    string Recipe = string.Empty;
                    string Parameter = string.Empty;
                    string Slot = string.Empty;
                    string Step = string.Empty;
                    string SlotStep = string.Empty;

                    #region MyRegion

                    //for (int i = 0; i < ds_tmp.Tables.Count; i++)
                    //{
                    //    for (int j = 0; j < ds_tmp.Tables[i].Rows.Count; j++)
                    //    {
                    //        if (_useTraceDataForMemroy)
                    //        {
                    //            eqpID = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_EQP_ID];
                    //            moduleAlias = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_MODULE_ALIAS];

                    //            lotID = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_LOTID];
                    //            Recipe = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                    //            Parameter = _traceTrxDataInfo[ds_tmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                    //        }
                    //        else
                    //        {
                    //            eqpID = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_EQP_ID].ToString();
                    //            moduleAlias = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_MODULE_ALIAS].ToString();

                    //            lotID = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                    //            Recipe = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                    //            Parameter = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                    //        }

                    //        Slot = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                    //        Step = ds_tmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_STEP].ToString();
                    //        SlotStep = Slot + Step;

                    //        if (!stepListCombo.Contains(Step))
                    //        {
                    //            stepListCombo.Add(Step);
                    //        }

                    //        if (!stepList.Contains(SlotStep))
                    //        {
                    //            stepList.Add(SlotStep);
                    //            if (dt_Step != null)
                    //            {
                    //                ds_Reconstruction.Tables.Add(dt_Step);
                    //            }
                    //            dt_Step = new DataTable();
                    //            dt_Step = ds_tmp.Tables[0].Clone();
                    //            if (Slot == "")
                    //            {
                    //                if (Step == "")
                    //                {
                    //                    dt_Step.TableName = string.Format("{0}^{1}^{2}^{3}^{4}^NULL^NULL", eqpID, moduleAlias, lotID, Recipe, Parameter);
                    //                }
                    //                else
                    //                {
                    //                    dt_Step.TableName = string.Format("{0}^{1}^{2}^{3}^{4}^NULL^{5}", eqpID, moduleAlias, lotID, Recipe, Parameter, Step);
                    //                }
                    //            }
                    //            else
                    //            {
                    //                if (Step == "")
                    //                {
                    //                    dt_Step.TableName = string.Format("{0}^{1}^{2}^{3}^{4}^{5}^NULL", eqpID, moduleAlias, lotID, Recipe, Parameter, Slot);
                    //                }
                    //                else
                    //                {
                    //                    dt_Step.TableName = string.Format("{0}^{1}^{2}^{3}^{4}^{5}^{6}", eqpID, moduleAlias, lotID, Recipe, Parameter, Slot, Step);
                    //                }
                    //            }
                    //            dt_Step.ImportRow(ds_tmp.Tables[i].Rows[j]);
                    //        }
                    //        else
                    //        {
                    //            dt_Step.ImportRow(ds_tmp.Tables[i].Rows[j]);
                    //        }

                    //    }

                    //    stepList.Clear();
                    //}

                    //ds_Reconstruction.Tables.Add(dt_Step);

                    #endregion MyRegion

                    string strTableName = string.Empty;

                    for (int i = 0; i < _dsTmp.Tables.Count; i++)
                    {
                        for (int j = 0; j < _dsTmp.Tables[i].Rows.Count; j++)
                        {
                            if (_useTraceDataForMemroy)
                            {
                                eqpID = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_EQP_ID];
                                moduleAlias = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_MODULE_ALIAS];

                                lotID = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_LOTID];
                                Recipe = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                                Parameter = _traceTrxDataInfo[_dsTmp.Tables[i].TableName][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                            }
                            else
                            {
                                eqpID = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_EQP_ID].ToString();
                                moduleAlias = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_MODULE_ALIAS].ToString();

                                lotID = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                                Recipe = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                                Parameter = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                            }

                            Slot = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                            Step = _dsTmp.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_STEP].ToString();

                            if (!stepListCombo.Contains(Step))
                            {
                                stepListCombo.Add(Step);
                            }

                            if (Slot == "")
                            {
                                //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
                                //strTableName = Step == ""
                                //    ? string.Format("{0}^{1}^{2}^{3}^{4}^NULL^NULL", eqpID, moduleAlias, lotID, Recipe, Parameter)
                                //    : string.Format("{0}^{1}^{2}^{3}^{4}^NULL^{5}", eqpID, moduleAlias, lotID, Recipe, Parameter, Step);
                                strTableName = Step == ""
                                    ? string.Format("NULL^NULL^{0}^{1}^{2}^NULL^NULL", lotID, Recipe, Parameter)
                                    : string.Format("NULL^NULL^{0}^{1}^{2}^NULL^{3}", lotID, Recipe, Parameter, Step);
                            }
                            else
                            {
                                //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
                                //strTableName = Step == ""
                                //                   ? string.Format("{0}^{1}^{2}^{3}^{4}^{5}^NULL", eqpID, moduleAlias, lotID, Recipe, Parameter, Slot)
                                //                   : string.Format("{0}^{1}^{2}^{3}^{4}^{5}^{6}", eqpID, moduleAlias, lotID, Recipe, Parameter, Slot, Step);
                                strTableName = Step == ""
                                                   ? string.Format("NULL^NULL^{0}^{1}^{2}^{3}^NULL", lotID, Recipe, Parameter, Slot)
                                                   : string.Format("NULL^NULL^{0}^{1}^{2}^{3}^{4}", lotID, Recipe, Parameter, Slot, Step);
                            }

                            if (dsReconstruction.Tables.Contains(strTableName))
                                dsReconstruction.Tables[strTableName].ImportRow(_dsTmp.Tables[i].Rows[j]);
                            else
                            {
                                DataTable dtStep = _dsTmp.Tables[0].Clone();
                                dtStep.ImportRow(_dsTmp.Tables[i].Rows[j]);
                                dtStep.TableName = strTableName;

                                dsReconstruction.Tables.Add(dtStep);
                            }
                        }
                    }

                    _dsStep = new DataSet();
                    _dsStep.Merge(dsReconstruction);
                    int tableCount = _dsStep.Tables.Count;
                    for (int i = 0; i < tableCount; i++)
                    {
                        //2016.01.15 dkshin chartTypeNmae add.
                        //_dsStep.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));
                        if (!_dsStep.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_TIME_LOT))
                            _dsStep.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));

                        DateTime dt_Start = new DateTime();
                        DateTime dt_Temp = new DateTime();
                        dt_Start = (DateTime)_dsStep.Tables[i].Rows[0][Definition.CONDITION_KEY_TIME];

                        int rowCount = _dsStep.Tables[i].Rows.Count;
                        for (int j = 0; j < rowCount; j++)
                        {
                            dt_Temp = (DateTime)_dsStep.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];

                            if (dt_Start > dt_Temp)
                                dt_Start = dt_Temp;
                        }

                        for (int j = 0; j < rowCount; j++)
                        {
                            DateTime dt_New = new DateTime();
                            DateTime dt_First = new DateTime();
                            DateTime dt_Second = new DateTime();

                            dt_First = dt_Start;
                            dt_Second = (DateTime)_dsStep.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
                            dt_New = dt_Second.AddTicks(-(dt_First.Ticks));

                            dt_New = dt_New.AddYears(2007);

                            _dsStep.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = dt_New;
                        }
                    }

                    DataTable dtSpred = new DataTable();
                    dtSpred.Columns.Add(Definition.COL_HEADER_KEY_SERIES_NAME);

                    int count = _dsStep.Tables.Count;
                    for (int i = 0; i < count; i++)
                        dtSpred.Rows.Add(_dsStep.Tables[i].TableName);

                    MsgClose();//2016.01.15 dkshin chartTypeNmae add.

                    eFDC.Page.Common.Popup.StepToStepPopup stepToStep = new eFDC.Page.Common.Popup.StepToStepPopup();
                    stepToStep.SetSpread(dtSpred);

                    string[] stepListComboBox = new string[stepListCombo.Count];
                    for (int i = 0; i < stepListCombo.Count; i++)
                        stepListComboBox[i] = stepListCombo[i];

                    stepToStep.SetComboList(stepListComboBox);

                    if (stepToStep.ShowDialog() == DialogResult.OK)
                    {
                        stepToStep.Close();
                        MsgShow("LOADING DATA");
                        //2016-01-26 dkshin series check
                        if (stepToStep.TableNameArrayList.Count < 1)
                        {
                            MsgClose();
                            //MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_SELECT_SINGLE_ONE), "Series Name"));
                            MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_CHECKBOX));
                            Click_STEP_TO_STEP_Button();
                            return;
                        }
                        else
                        {
                            _stepTableNameList = stepToStep.TableNameArrayList;

                            if (GetCurrentSeriesList != null)
                                GetCurrentSeriesList(_stepTableNameList);

                            try
                            {
                                tableCount = _dsStep.Tables.Count;
                                for (int i = tableCount - 1; i >= 0; i--)
                                {
                                    if (!stepToStep.TableNameArrayList.Contains(_dsStep.Tables[i].TableName))
                                        _dsStep.Tables.RemoveAt(i);
                                }
                                _isOriginalData = false;
                                bcht_UnitedChart.ClearChart();
                                _dsChartSeriesData = _dsStep;
                                _sChartStatus = Definition.BUTTON_KEY_CHART_STEP_TO_STEP;

                                SetDefaultChartInfo();

                                DrawUTChart(_charttmp, _typetmp, _dsStep, _seriesNameTmp, Definition.BLOB_FIELD_NAME_TIME_LOT, _sYFieldNameTmp, false);

                                SetSeriesDetailAnalysisInfo(false, false, false);
                            }
                            catch (Exception exec)
                            {
                                Console.WriteLine(exec.ToString());
                                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
                            }
                        }
                    }

                    Click_CHANGE_X_AXIS_Button("TIME"); // Time Elapse by Series 로 X 축을 초기화
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(@"Click_STEP_TO_STEP_Button Exception");
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
            finally
            {
                MsgClose();
            }
        }

        private void SetDefaultChartInfo()
        {
            if (this._charttmp == null)
                this._charttmp = this;

            if (this._typetmp == null)
                this._typetmp = typeof(ExtremeBFastLine);

            if (this._sYFieldNameTmp == string.Empty)
                this._sYFieldNameTmp = Definition.BLOB_FIELD_NAME_PARAM_VALUE;
        }

        //#MEMORY
        private void Click_Series_Grouping_Button()
        {
            if (_useTraceDataForMemroy)
            {
                SetSeriesGroupingForMemory();
            }
            else
            {
                SetSeriesGrouping();
            }
        }

        //private void Click_Series_Grouping_Button()
        private void SetSeriesGroupingForMemory()
        {
            try
            {
                DataTable dtSeriesGroup = new DataTable();
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_SERIES_NAME);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_EQP_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_EQP_ALIAS);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_MODULE_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_MODULE_ALIAS);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_RECIPE_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_LOT_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_CASSETTE_SLOT);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_SUBSTRATE_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_PARAM_ALIAS);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_STEP_ID);
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_SERIES_GROUP);
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_COLOR);
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_SYMBOL);
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_YAXIS);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_START_DTTS, typeof(DateTime));

                List<Series> groupSeries = bcht_UnitedChart.GetAllSeries();
                foreach (Series nodeSeries in groupSeries)
                {
                    string seriesName = nodeSeries.Title;
                    string sSeriesType = "";
                    string sYAxis = VerticalAxis.Left.ToString();

                    if (seriesName == Definition.BLOB_FIELD_NAME_SLOT || seriesName == Definition.BLOB_FIELD_NAME_STEP || seriesName == Definition.BLOB_FIELD_NAME_SUBSTRATEID ||
                        seriesName.Contains(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT) || seriesName.Contains("[EVENT]_") || seriesName.Contains("[STEP_SUM_SECTION]_") ||
                        seriesName.Contains("Dummy") || specSeriesNameCheck(seriesName) ||
                        seriesName.Contains(Definition.BLOB_FIELD_NAME_STEPNAME) || seriesName.Contains(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS))
                    {
                        // Do Nothing.
                    }
                    else
                    {
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(nodeSeries);
                        if (si != null)
                        {
                            if (si.SeriesType == typeof(Line))
                            {
                                Line lineSeries = (Line)nodeSeries;
                                sSeriesType = lineSeries.Pointer.Style.ToString();
                                //sYAxis = LineSeries.VertAxis.ToString();
                            }
                            else if (si.SeriesType == typeof(Points))
                            {
                                Points pointSeries = (Points)nodeSeries;
                                sSeriesType = pointSeries.Pointer.Style.ToString();
                                //sYAxis = PointSeries.VertAxis.ToString();
                            }
                            else if (nodeSeries is CustomPoint)
                            {
                                CustomPoint pointSeries = (CustomPoint)nodeSeries;
                                sSeriesType = pointSeries.Pointer.Style.ToString();
                                //sYAxis = PointSeries.VertAxis.ToString();
                            }
                            else
                            {
                                Console.WriteLine(@"Series Type ERROR");
                            }

                            DataTable dtTemp = new DataTable();
                            dtTemp = bcht_UnitedChart.GetSeriesInfo(nodeSeries).SeriesData;

                            string sModuleID;
                            string sModuleAlias;
                            string sRecipe;
                            string sLotID;
                            string sSlotID = "";
                            string sSubstrateID = "";
                            //string sParamName = "";
                            string sParamAlias;
                            string sStep = "";
                            DateTime dTime = new DateTime();

                            if (_sChartStatus.Equals(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                            {
                                string originalSeriesName = seriesName.Substring(0, seriesName.LastIndexOf('^'));

                                sModuleID = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_MODULE_ID];
                                sModuleAlias = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_MODULE_ALIAS];
                                sRecipe = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_RECIPE];
                                sLotID = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_LOTID];
                                sParamAlias = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_PARAM_ALIAS];
                            }
                            else if (_sChartStatus.Equals(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                            {
                                string originalSeriesName = seriesName.Substring(0, seriesName.LastIndexOf('^'));
                                originalSeriesName = originalSeriesName.Substring(0, originalSeriesName.LastIndexOf('^'));

                                sModuleID = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_MODULE_ID];
                                sModuleAlias = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_MODULE_ALIAS];
                                sRecipe = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_RECIPE];
                                sLotID = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_LOTID];
                                sParamAlias = _traceTrxDataInfo[originalSeriesName][Definition.BLOB_FIELD_NAME_PARAM_ALIAS];
                            }
                            else
                            {
                                sModuleID = _traceTrxDataInfo[seriesName][Definition.BLOB_FIELD_NAME_MODULE_ID];
                                sModuleAlias = _traceTrxDataInfo[seriesName][Definition.BLOB_FIELD_NAME_MODULE_ALIAS];
                                sRecipe = _traceTrxDataInfo[seriesName][Definition.BLOB_FIELD_NAME_RECIPE];
                                sLotID = _traceTrxDataInfo[seriesName][Definition.BLOB_FIELD_NAME_LOTID];
                                sParamAlias = _traceTrxDataInfo[seriesName][Definition.BLOB_FIELD_NAME_PARAM_ALIAS];
                            }

                            //SLOT
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_SLOT))
                            {
                                sSlotID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                            }
                            else if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_CASSETTE_SLOT))
                            {
                                sSlotID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_CASSETTE_SLOT].ToString();
                            }
                            //SUBSTATE ID
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_SUBSTRATEID))
                            {
                                sSubstrateID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_SUBSTRATEID].ToString();
                            }
                            else if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_SUBSTRATE_ID))
                            {
                                sSubstrateID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_SUBSTRATE_ID].ToString();
                            }
                            //STEP
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_STEP))
                            {
                                sStep = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_STEP].ToString();
                            }
                            else if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_STEP_ID))
                            {
                                sStep = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_STEP_ID].ToString();
                            }
                            //TIME
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_TIME))
                            {
                                dTime = (DateTime)dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_TIME];
                            }

                            if (_sChartStatus == Definition.BUTTON_KEY_CHART_INITIALIZE)
                            {
                                dtSeriesGroup.Rows.Add(
                                    seriesName,
                                    "",
                                    "",
                                    sModuleID,
                                    sModuleAlias,
                                    sRecipe,
                                    sLotID,
                                    (filterType.Equals(Definition.FILTER_TYPE_SLOT) || filterType.Equals(Definition.FILTER_TYPE_STEP)) ? sSlotID : "",//slot
                                    "",
                                    sParamAlias,
                                    filterType.Equals(Definition.FILTER_TYPE_STEP) ? sStep : "",//step
                                    si.Group,
                                    nodeSeries.Color,
                                    sSeriesType,
                                    sYAxis,
                                    dTime);
                            }
                            else if (_sChartStatus == Definition.BUTTON_KEY_CHART_LOT_TO_LOT)
                            {
                                dtSeriesGroup.Rows.Add(
                                    seriesName,
                                    "",
                                    "",
                                    sModuleID,
                                    sModuleAlias,
                                    sRecipe,
                                    sLotID,
                                    "",
                                    "",
                                    sParamAlias,
                                    "",
                                    si.Group,
                                    nodeSeries.Color,
                                    sSeriesType,
                                    sYAxis,
                                    dTime);
                            }
                            else if (_sChartStatus == Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT)
                            {
                                dtSeriesGroup.Rows.Add(
                                    seriesName,
                                    "",
                                    "",
                                    sModuleID,
                                    sModuleAlias,
                                    sRecipe,
                                    sLotID,
                                    sSlotID,
                                    sSubstrateID,
                                    sParamAlias,
                                    "",
                                    si.Group,
                                    nodeSeries.Color,
                                    sSeriesType,
                                    sYAxis,
                                    dTime);
                            }
                            else if (_sChartStatus == Definition.BUTTON_KEY_CHART_STEP_TO_STEP)
                            {
                                dtSeriesGroup.Rows.Add(
                                    seriesName,
                                    "",
                                    "",
                                    sModuleID,
                                    sModuleAlias,
                                    sRecipe,
                                    sLotID,
                                    sSlotID,
                                    sSubstrateID,
                                    sParamAlias,
                                    sStep,
                                    si.Group,
                                    nodeSeries.Color,
                                    sSeriesType,
                                    sYAxis,
                                    dTime);
                            }
                        }
                    }
                }

                if (_dtConfigurableTable != null && (_lstConfigurableColumn != null && _lstConfigurableColumn.Count > 0))
                {
                    foreach (KeyValuePair<string, string> kvp in _lstConfigurableColumn)
                    {
                        if (!dtSeriesGroup.Columns.Contains(kvp.Key))
                        {
                            dtSeriesGroup.Columns.Add("+" + kvp.Value);
                        }
                    }

                    foreach (DataRow drSeriesGroup in dtSeriesGroup.Rows)
                    {
                        string filter = string.Empty;
                        if (!_dtConfigurableTable.Columns.Contains(Definition.CONTEXT_TYPE_START_DTTS) && !_dtConfigurableTable.Columns.Contains(Definition.CONTEXT_TYPE_END_DTTS) && _dtConfigurableTable.Columns.Contains(Definition.CONTEXT_TYPE_EVENT_DTTS))
                        {
                            filter = string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND ({6} = '{7}' OR {6} <= '#{7}#')",
                                     Definition.CONTEXT_TYPE_MODULE_ID, drSeriesGroup[Definition.CONTEXT_TYPE_MODULE_ID],
                                     Definition.CONTEXT_TYPE_LOT_ID, drSeriesGroup[Definition.CONTEXT_TYPE_LOT_ID],
                                     Definition.CONTEXT_TYPE_RECIPE_ID, drSeriesGroup[Definition.CONTEXT_TYPE_RECIPE_ID],
                                     Definition.CONTEXT_TYPE_EVENT_DTTS, drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS]);
                        }
                        else
                        {
                            filter = string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND (({6} <= '{7}' AND {8} >= '{9}') OR ({10} <= '{11}' AND {12} >= '{13}') OR ({6} <= '#{7}#' AND {8} >= '#{9}#') OR ({10} <= '#{11}#' AND {12} >= '#{13}#'))",
                                     Definition.CONTEXT_TYPE_MODULE_ID, drSeriesGroup[Definition.CONTEXT_TYPE_MODULE_ID],
                                     Definition.CONTEXT_TYPE_LOT_ID, drSeriesGroup[Definition.CONTEXT_TYPE_LOT_ID],
                                     Definition.CONTEXT_TYPE_RECIPE_ID, drSeriesGroup[Definition.CONTEXT_TYPE_RECIPE_ID],
                                     Definition.CONTEXT_TYPE_START_DTTS, drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS],
                                     Definition.CONTEXT_TYPE_END_DTTS, drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS],
                                     Definition.CONTEXT_TYPE_START_DTTS, ((DateTime)drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS]).AddSeconds(1),
                                     Definition.CONTEXT_TYPE_END_DTTS, drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS]);
                        }

                        DataRow[] drConfigData = _dtConfigurableTable.Select(filter);

                        foreach (KeyValuePair<string, string> kvp in _lstConfigurableColumn)
                        {
                            if (dtSeriesGroup.Columns.Contains("+" + kvp.Value))
                            {
                                drSeriesGroup["+" + kvp.Value] = drConfigData[0][kvp.Key];
                            }
                        }
                    }
                }

                Popup.LotSeriesGroupingPopup seriesGroupingPopup = new Popup.LotSeriesGroupingPopup(dtSeriesGroup, bcht_UnitedChart.SeriesColor.ListColors, _isRealTimeChart, false);
                if (seriesGroupingPopup.ShowDialog() == DialogResult.OK)
                {
                    dt_SeriesGroup = seriesGroupingPopup.DataTableForDraw;
                    int count = dt_SeriesGroup.Rows.Count;

                    // Value 로 X 축을 초기화 : 기본 시간
                    // 이 코드는 반드시 bcht_UnitedChart.IsShowByGroup = value 전에 위치해야 함.
                    Click_CHANGE_X_AXIS_Button("VALUE");

                    for (int i = 0; i < count; i++)
                    {
                        string sSeriesName = dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SERIES_NAME].ToString();
                        Series tSeries = GetSeriesByName(sSeriesName);

                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(tSeries);
                        si.Group = dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SERIES_GROUP].ToString();

                        for (int j = 0; j < groupSeries.Count; j++)
                        {
                            if (groupSeries[j].Title.Contains(sSeriesName) && specSeriesNameCheck(groupSeries[j].Title))
                            {
                                SeriesInfo siSpec = bcht_UnitedChart.GetSeriesInfo(groupSeries[j]);
                                siSpec.Group = si.Group;
                            }

                            if (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains("[STEP_SUM_SECTION]_"))
                            {
                                SeriesInfo siStepSection = bcht_UnitedChart.GetSeriesInfo(groupSeries[j]);
                                siStepSection.Group = si.Group;
                                si.VisibleSyncWithSeries.Add(siStepSection);
                            }
                        }

                        string sColor = dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_COLOR].ToString();
                        sColor = sColor.Replace("Color [", "");
                        sColor = sColor.Replace("]", "");
                        si.SeriesColor = Color.FromName(sColor);
                        tSeries.Color = Color.FromName(sColor);
                    }

                    groupSeries = bcht_UnitedChart.GetAllSeries();

                    foreach (Series series in groupSeries)
                    {
                        if (series.Title.Contains("Dummy"))
                        {
                            bcht_UnitedChart.RemoveSeries(series);
                        }
                    }

                    bcht_UnitedChart.DivideChartType = BTeeChart.DivideType.Matrix;
                    bcht_UnitedChart.DivideWidthAtShowGroup = seriesGroupingPopup.GroupingColumnCount;

                    if (seriesGroupingPopup.GroupingColumnCount >= seriesGroupingPopup.GetGroupCount())
                    {
                        bcht_UnitedChart.DivideHeightAtShowGroup = 1;
                    }
                    else
                    {
                        bcht_UnitedChart.DivideHeightAtShowGroup = 2;
                    }

                    bcht_UnitedChart.IsFitDivideMatrixAtShowGroup = seriesGroupingPopup.FitChartOnDisplayArea;
                    bcht_UnitedChart.IsShowByGroup = true;

                    for (int i = 0; i < count; i++)
                    {
                        string sSeriesName = dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SERIES_NAME].ToString();
                        Series tSeries = GetSeriesByName(sSeriesName);

                        VerticalAxis vertAxis = (VerticalAxis)Enum.Parse(typeof(VerticalAxis), dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_YAXIS].ToString());

                        Type seriesTyp = tSeries.GetType();
                        if (seriesTyp == typeof(Points))
                        {
                            Points p = (Points)tSeries;
                            p.Pointer.Style = (PointerStyles)Enum.Parse(typeof(PointerStyles), dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SYMBOL].ToString());
                            p.VertAxis = vertAxis;
                        }
                        else if (seriesTyp == typeof(Line))
                        {
                            Line line = (Line)tSeries;
                            line.Pointer.Style = (PointerStyles)Enum.Parse(typeof(PointerStyles), dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SYMBOL].ToString());
                            line.VertAxis = vertAxis;
                        }
                        else if (tSeries is CustomPoint)
                        {
                            CustomPoint cp = (CustomPoint)tSeries;
                            cp.Pointer.Style = (PointerStyles)Enum.Parse(typeof(PointerStyles), dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SYMBOL].ToString());
                            cp.VertAxis = vertAxis;
                        }

                        if (_isRealTimeChart)
                        {
                            groupSeries = bcht_UnitedChart.GetAllSeries();

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains(STargetLimit))
                                {
                                    CustomPoint specLine = (CustomPoint)groupSeries[j];
                                    specLine.Pointer.Visible = false;
                                    specLine.LinePen.Width = 5;
                                    specLine.VertAxis = vertAxis;
                                    MoveTo(groupSeries[j], 0);
                                }
                            }

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains(SControlLimit))
                                {
                                    CustomPoint specLine = (CustomPoint)groupSeries[j];
                                    specLine.Pointer.Visible = false;
                                    specLine.LinePen.Width = 5;
                                    specLine.VertAxis = vertAxis;
                                    MoveTo(groupSeries[j], 0);
                                }
                            }

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains(SSpecLimit))
                                {
                                    CustomPoint specLine = (CustomPoint)groupSeries[j];
                                    specLine.Pointer.Visible = false;
                                    specLine.LinePen.Width = 5;
                                    specLine.VertAxis = vertAxis;
                                    MoveTo(groupSeries[j], 0);
                                }
                            }
                        }
                        else
                        {
                            groupSeries = bcht_UnitedChart.GetAllSeries();

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains(STargetLimit))
                                {
                                    groupSeries[j].VertAxis = vertAxis;
                                    MoveTo(groupSeries[j], 0);
                                }
                            }

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if (groupSeries[j].Title.Contains(sSeriesName) && (groupSeries[j].Title.Contains(SControlLimit) || groupSeries[j].Title.Contains(SUpperControlLimit) || groupSeries[j].Title.Contains(SLowerControlLimit)))
                                {
                                    groupSeries[j].VertAxis = vertAxis;
                                    MoveTo(groupSeries[j], 0);

                                    if (groupSeries[j] is Area)
                                    {
                                        Area sArea = (Area)groupSeries[j];

                                        sArea.Color = Color.Green;
                                        sArea.AreaLines.Color = Color.Green;
                                        sArea.Transparency = 0;

                                        if (sArea.Title.Contains(SLowerControlLimit))
                                        {
                                            sArea.UseOrigin = true;

                                            sArea.Origin = sArea.VertAxis == VerticalAxis.Right
                                                               ? sArea.Chart.Axes.Right.Maximum
                                                               : sArea.Chart.Axes.Left.Maximum;
                                        }

                                        sArea.LinePen.Visible = false;
                                    }
                                }

                                if (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains("[STEP_SUM_SECTION]_"))
                                {
                                    MoveTo(groupSeries[j], 0);
                                }
                            }

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if (groupSeries[j].Title.Contains(sSeriesName) && (groupSeries[j].Title.Contains(SSpecLimit) || groupSeries[j].Title.Contains(SUpperSpecLimit) || groupSeries[j].Title.Contains(SLowerSpecLimit)))
                                {
                                    groupSeries[j].VertAxis = vertAxis;
                                    MoveTo(groupSeries[j], 0);

                                    if (groupSeries[j] is Area)
                                    {
                                        Area sArea = (Area)groupSeries[j];

                                        sArea.Color = Color.Yellow;
                                        sArea.AreaLines.Color = Color.Yellow;
                                        sArea.Transparency = 0;

                                        if (sArea.Title.Contains(SLowerSpecLimit))
                                        {
                                            sArea.UseOrigin = true;

                                            sArea.Origin = sArea.VertAxis == VerticalAxis.Right
                                                               ? sArea.Chart.Axes.Right.Maximum
                                                               : sArea.Chart.Axes.Left.Maximum;
                                        }

                                        sArea.LinePen.Visible = false;
                                    }
                                }
                            }
                        }
                    }

                    double minBottomAixs = bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Bottom.Minimum;
                    double maxBottomAixs = bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Bottom.Maximum;

                    if (!seriesGroupingPopup.AutoBottomAxisByGroup)
                    {
                        for (int i = 0; i < groupSeries.Count; i++)
                        {
                            if (minBottomAixs > groupSeries[i].Chart.Axes.Bottom.Minimum)
                            {
                                minBottomAixs = groupSeries[i].Chart.Axes.Bottom.Minimum;
                            }
                            if (maxBottomAixs < groupSeries[i].Chart.Axes.Bottom.Maximum)
                            {
                                maxBottomAixs = groupSeries[i].Chart.Axes.Bottom.Maximum;
                            }
                        }
                    }

                    string activeGroupName = bcht_UnitedChart.ActiveChartSeriesGroup.GroupName;

                    string[] seriesGroups = CommonUtility.ConvertDataColumnIntoArray(dt_SeriesGroup, Definition.COL_HEADER_KEY_SERIES_GROUP, true);
                    foreach (string seriesGroup in seriesGroups)
                    {
                        bcht_UnitedChart.SetActiveGroup(seriesGroup);

                        if (!seriesGroupingPopup.AutoBottomAxisByGroup)
                        {
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Bottom.SetMinMax(minBottomAixs, maxBottomAixs);
                        }

                        DataRow[] drRightYAxis = dt_SeriesGroup.Select(string.Format("{0} = '{1}' AND {2} = '{3}'",
                                                                            Definition.COL_HEADER_KEY_SERIES_GROUP, seriesGroup,
                                                                            Definition.COL_HEADER_KEY_YAXIS, VerticalAxis.Right.ToString()));

                        if (drRightYAxis.Length > 0)    //drRightYAxis != null &&
                        {
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Visible = true;

                            bool isAutoAxies = bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Automatic;
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Automatic = true;
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.AdjustMaxMin();
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Automatic = isAutoAxies;

                            isAutoAxies = bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.Automatic;
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.Automatic = true;
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.AdjustMaxMin();
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.Automatic = isAutoAxies;
                        }
                    }

                    bcht_UnitedChart.SetActiveGroup(activeGroupName);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new[] { ex.Message, ex.StackTrace });
            }
        }

        private void SetSeriesGrouping()
        {
            try
            {
                DataTable dtSeriesGroup = new DataTable();
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_SERIES_NAME);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_EQP_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_EQP_ALIAS);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_MODULE_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_MODULE_ALIAS);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_RECIPE_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_LOT_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_CASSETTE_SLOT);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_SUBSTRATE_ID);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_PARAM_ALIAS);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_STEP_ID);
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_SERIES_GROUP);
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_COLOR);
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_SYMBOL);
                dtSeriesGroup.Columns.Add(Definition.COL_HEADER_KEY_YAXIS);
                dtSeriesGroup.Columns.Add(Definition.CONTEXT_TYPE_START_DTTS, typeof(DateTime));

                List<Series> groupSeries = bcht_UnitedChart.GetAllSeries();
                //P3-2282 - Fault & Alarm > Trace Data > Series Grouping에서 Draw 실행 시, 아무것도 표시되지 않고, 창 종료됨 2010.10.18 by Andrew Ko
                if (groupSeries.Count == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NO_DATA_TO_GROUP_SERIES));
                    return;
                }

                foreach (Series nodeSeries in groupSeries)
                {
                    string SeriesName = nodeSeries.Title;
                    string sSeriesType = "";
                    string sYAxis = VerticalAxis.Left.ToString();

                    if (SeriesName == Definition.BLOB_FIELD_NAME_SLOT || SeriesName == Definition.BLOB_FIELD_NAME_STEP || SeriesName == Definition.BLOB_FIELD_NAME_SUBSTRATEID ||
                        SeriesName.Contains(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT) || SeriesName.Contains("[EVENT]_") || SeriesName.Contains("[STEP_SUM_SECTION]_") ||
                        SeriesName.Contains("Dummy") || specSeriesNameCheck(SeriesName) ||
                        SeriesName.Contains(Definition.BLOB_FIELD_NAME_STEPNAME) || SeriesName.Contains(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS))
                    {
                        // Do Nothing.
                    }
                    else
                    {
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(nodeSeries);
                        if (si != null)
                        {
                            if (si.SeriesType == typeof(Line))
                            {
                                Line lineSeries = (Line)nodeSeries;
                                sSeriesType = lineSeries.Pointer.Style.ToString();
                                //sYAxis = LineSeries.VertAxis.ToString();
                            }
                            else if (si.SeriesType == typeof(Points))
                            {
                                Points PointSeries = (Points)nodeSeries;
                                sSeriesType = PointSeries.Pointer.Style.ToString();
                                //sYAxis = PointSeries.VertAxis.ToString();
                            }
                            else if (si.Series is Steema.TeeChart.Styles.CustomPoint)
                            {
                                Steema.TeeChart.Styles.CustomPoint customPoint = (Steema.TeeChart.Styles.CustomPoint)nodeSeries;
                                sSeriesType = customPoint.Pointer.Style.ToString();
                            }
                            else
                            {
                                Console.WriteLine("Series Type ERROR");
                            }

                            DataTable dtTemp = new DataTable();
                            dtTemp = bcht_UnitedChart.GetSeriesInfo(nodeSeries).SeriesData;

                            if (dtTemp.Rows.Count == 0)
                            {
                                continue;
                            }

                            string sModuleID = "";
                            string sModuleAlias = "";
                            string sRecipe = "";
                            string sLotID = "";
                            string sSlotID = "";
                            string sSubstrateID = "";
                            //string sParamName = "";
                            string sParamAlias = "";
                            string sStep = "";
                            DateTime dTime = new DateTime();

                            //MODULE ID
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_MODULE_ID))
                            {
                                sModuleID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_MODULE_ID].ToString();
                            }
                            //MODULE ALIAS
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_MODULE_ALIAS))
                            {
                                sModuleAlias = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_MODULE_ALIAS].ToString();
                            }
                            //RECIPE
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_RECIPE))
                            {
                                sRecipe = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                            }
                            else if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_RECIPE_ID))
                            {
                                sRecipe = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_RECIPE_ID].ToString();
                            }
                            //LOT ID
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_LOTID))
                            {
                                sLotID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                            }
                            else if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_LOT_ID))
                            {
                                sLotID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_LOT_ID].ToString();
                            }
                            //SLOT
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_SLOT))
                            {
                                sSlotID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                            }
                            else if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_CASSETTE_SLOT))
                            {
                                sSlotID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_CASSETTE_SLOT].ToString();
                            }
                            //SUBSTATE ID
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_SUBSTRATEID))
                            {
                                sSubstrateID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_SUBSTRATEID].ToString();
                            }
                            else if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_SUBSTRATE_ID))
                            {
                                sSubstrateID = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_SUBSTRATE_ID].ToString();
                            }
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_ALIAS))
                            {
                                sParamAlias = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                            }
                            else if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_NAME))
                            {
                                sParamAlias = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_PARAM_NAME].ToString();
                            }
                            //STEP
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_STEP))
                            {
                                sStep = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_STEP].ToString();
                            }
                            else if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_STEP_ID))
                            {
                                sStep = dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_STEP_ID].ToString();
                            }
                            //TIME
                            if (dtTemp.Columns.Contains(Definition.BLOB_FIELD_NAME_TIME))
                            {
                                dTime = (DateTime)dtTemp.Rows[0][Definition.BLOB_FIELD_NAME_TIME];
                            }

                            if (_sChartStatus == Definition.BUTTON_KEY_CHART_INITIALIZE)
                            {
                                dtSeriesGroup.Rows.Add(
                                    SeriesName,
                                    "",
                                    "",
                                    sModuleID,
                                    sModuleAlias,
                                    sRecipe,
                                    sLotID,
                                    (filterType.Equals(Definition.FILTER_TYPE_SLOT) || filterType.Equals(Definition.FILTER_TYPE_STEP)) ? sSlotID : "",//slot
                                    "",
                                    sParamAlias,
                                    filterType.Equals(Definition.FILTER_TYPE_STEP) ? sStep : "",//step
                                    si.Group,
                                    nodeSeries.Color,
                                    sSeriesType,
                                    sYAxis,
                                    dTime);
                            }
                            else if (_sChartStatus == Definition.BUTTON_KEY_CHART_LOT_TO_LOT)
                            {
                                dtSeriesGroup.Rows.Add(
                                    SeriesName,
                                    "",
                                    "",
                                    sModuleID,
                                    sModuleAlias,
                                    sRecipe,
                                    sLotID,
                                    "",
                                    "",
                                    sParamAlias,
                                    "",
                                    si.Group,
                                    nodeSeries.Color,
                                    sSeriesType,
                                    sYAxis,
                                    dTime);
                            }
                            else if (_sChartStatus == Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT)
                            {
                                dtSeriesGroup.Rows.Add(
                                    SeriesName,
                                    "",
                                    "",
                                    sModuleID,
                                    sModuleAlias,
                                    sRecipe,
                                    sLotID,
                                    sSlotID,
                                    sSubstrateID,
                                    sParamAlias,
                                    "",
                                    si.Group,
                                    nodeSeries.Color,
                                    sSeriesType,
                                    sYAxis,
                                    dTime);
                            }
                            else if (_sChartStatus == Definition.BUTTON_KEY_CHART_STEP_TO_STEP)
                            {
                                dtSeriesGroup.Rows.Add(
                                    SeriesName,
                                    "",
                                    "",
                                    sModuleID,
                                    sModuleAlias,
                                    sRecipe,
                                    sLotID,
                                    sSlotID,
                                    sSubstrateID,
                                    sParamAlias,
                                    sStep,
                                    si.Group,
                                    nodeSeries.Color,
                                    sSeriesType,
                                    sYAxis,
                                    dTime);
                            }
                        }
                    }
                }

                if (_dtConfigurableTable != null && (_lstConfigurableColumn != null && _lstConfigurableColumn.Count > 0))
                {
                    foreach (KeyValuePair<string, string> kvp in _lstConfigurableColumn)
                    {
                        if (!dtSeriesGroup.Columns.Contains(kvp.Key))
                        {
                            dtSeriesGroup.Columns.Add("+" + kvp.Value);
                        }
                    }

                    foreach (DataRow drSeriesGroup in dtSeriesGroup.Rows)
                    {
                        string filter = string.Empty;
                        if (!_dtConfigurableTable.Columns.Contains(Definition.CONTEXT_TYPE_START_DTTS) && !_dtConfigurableTable.Columns.Contains(Definition.CONTEXT_TYPE_END_DTTS) && _dtConfigurableTable.Columns.Contains(Definition.CONTEXT_TYPE_EVENT_DTTS))
                        {
                            //filter = string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND ({6} = '{7}' OR {6} <= '#{7}#')",
                            filter = string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND (({6} > '{7}' AND {6} < '{8}') OR ({6} > '#{7}#' AND {6} < '#{8}#'))",
                                     Definition.CONTEXT_TYPE_MODULE_ID, drSeriesGroup[Definition.CONTEXT_TYPE_MODULE_ID],
                                     Definition.CONTEXT_TYPE_LOT_ID, drSeriesGroup[Definition.CONTEXT_TYPE_LOT_ID],
                                     Definition.CONTEXT_TYPE_RECIPE_ID, drSeriesGroup[Definition.CONTEXT_TYPE_RECIPE_ID],
                                     Definition.CONTEXT_TYPE_EVENT_DTTS,
                                     ((DateTime)drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS]).AddSeconds(-1),
                                     ((DateTime)drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS]).AddSeconds(1)
                                     );
                        }
                        else
                        {
                            filter = string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND (({6} <= '{7}' AND {8} >= '{9}') OR ({10} <= '{11}' AND {12} >= '{13}') OR ({6} <= '#{7}#' AND {8} >= '#{9}#') OR ({10} <= '#{11}#' AND {12} >= '#{13}#'))",
                                     Definition.CONTEXT_TYPE_MODULE_ID, drSeriesGroup[Definition.CONTEXT_TYPE_MODULE_ID],
                                     Definition.CONTEXT_TYPE_LOT_ID, drSeriesGroup[Definition.CONTEXT_TYPE_LOT_ID],
                                     Definition.CONTEXT_TYPE_RECIPE_ID, drSeriesGroup[Definition.CONTEXT_TYPE_RECIPE_ID],
                                     Definition.CONTEXT_TYPE_START_DTTS, drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS],
                                     Definition.CONTEXT_TYPE_END_DTTS, drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS],
                                     Definition.CONTEXT_TYPE_START_DTTS, ((DateTime)drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS]).AddSeconds(1),
                                     Definition.CONTEXT_TYPE_END_DTTS, drSeriesGroup[Definition.CONTEXT_TYPE_START_DTTS]);
                        }

                        DataRow[] drConfigData = _dtConfigurableTable.Select(filter);

                        if (drConfigData.Length > 0)    //drConfigData != null &&
                        {
                            foreach (KeyValuePair<string, string> kvp in _lstConfigurableColumn)
                            {
                                if (dtSeriesGroup.Columns.Contains("+" + kvp.Value))
                                {
                                    drSeriesGroup["+" + kvp.Value] = drConfigData[0][kvp.Key];
                                }
                            }
                        }
                    }
                }

                Popup.LotSeriesGroupingPopup seriesGroupingPopup = new Popup.LotSeriesGroupingPopup(dtSeriesGroup, bcht_UnitedChart.SeriesColor.ListColors, _isRealTimeChart, false);
                if (seriesGroupingPopup.ShowDialog() == DialogResult.OK)
                {
                    dt_SeriesGroup = seriesGroupingPopup.DataTableForDraw;
                    int count = dt_SeriesGroup.Rows.Count;

                    string[] seriesGroups = CommonUtility.ConvertDataColumnIntoArray(dt_SeriesGroup, Definition.COL_HEADER_KEY_SERIES_GROUP, true);

                    // Value 로 X 축을 초기화 : 기본 시간
                    // 이 코드는 반드시 bcht_UnitedChart.IsShowByGroup = value 전에 위치해야 함.
                    Click_CHANGE_X_AXIS_Button("VALUE");

                    for (int i = 0; i < count; i++)
                    {
                        string sSeriesName = dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SERIES_NAME].ToString();
                        Series tSeries = GetSeriesByName(sSeriesName);

                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(tSeries);
                        si.Group = dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SERIES_GROUP].ToString();

                        for (int j = 0; j < groupSeries.Count; j++)
                        {
                            if (groupSeries[j].Title.Contains(sSeriesName) && specSeriesNameCheck(groupSeries[j].Title))
                            {
                                SeriesInfo siSpec = bcht_UnitedChart.GetSeriesInfo(groupSeries[j]);
                                siSpec.Group = si.Group;
                            }

                            if (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains("[STEP_SUM_SECTION]_"))
                            {
                                SeriesInfo siStepSection = bcht_UnitedChart.GetSeriesInfo(groupSeries[j]);
                                siStepSection.Group = si.Group;
                                si.VisibleSyncWithSeries.Add(siStepSection);
                            }
                        }

                        string sColor = dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_COLOR].ToString();
                        sColor = sColor.Replace("Color [", "");
                        sColor = sColor.Replace("]", "");
                        si.SeriesColor = Color.FromName(sColor);
                        tSeries.Color = Color.FromName(sColor);
                    }

                    groupSeries = bcht_UnitedChart.GetAllSeries();

                    Dictionary<string, SeriesInfo> eventLineSeriesInfos = new Dictionary<string, SeriesInfo>();

                    foreach (Series series in groupSeries)
                    {
                        if (series.Title.Contains("Dummy"))
                        {
                            bcht_UnitedChart.RemoveSeries(series);
                        }

                        if (series.Title.StartsWith("[EVENT]_"))
                        {
                            if (!eventLineSeriesInfos.ContainsKey(series.Title))
                            {
                                eventLineSeriesInfos.Add(series.Title, bcht_UnitedChart.GetSeriesInfo(series));
                            }

                            bcht_UnitedChart.RemoveSeries(series);
                        }
                    }                    

                    bcht_UnitedChart.DivideChartType = BTeeChart.DivideType.Matrix;
                    bcht_UnitedChart.DivideWidthAtShowGroup = seriesGroupingPopup.GroupingColumnCount;

                    if (seriesGroupingPopup.GroupingColumnCount >= seriesGroupingPopup.GetGroupCount())
                    {
                        bcht_UnitedChart.DivideHeightAtShowGroup = 1;
                    }
                    else
                    {
                        bcht_UnitedChart.DivideHeightAtShowGroup = 2;
                    }

                    bcht_UnitedChart.IsFitDivideMatrixAtShowGroup = seriesGroupingPopup.FitChartOnDisplayArea;
                    bcht_UnitedChart.IsShowByGroup = true;

                    for (int i = 0; i < count; i++)
                    {
                        string sSeriesName = dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SERIES_NAME].ToString();
                        Series tSeries = GetSeriesByName(sSeriesName);

                        VerticalAxis vertAxis = (VerticalAxis)Enum.Parse(typeof(VerticalAxis), dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_YAXIS].ToString());

                        Type seriesTyp = tSeries.GetType();
                        if (seriesTyp == typeof(Points))
                        {
                            Points p = (Points)tSeries;
                            p.Pointer.Style = (PointerStyles)Enum.Parse(typeof(PointerStyles), dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SYMBOL].ToString());
                            p.VertAxis = vertAxis;
                        }
                        else if (seriesTyp == typeof(Line))
                        {
                            Line line = (Line)tSeries;
                            line.Pointer.Style = (PointerStyles)Enum.Parse(typeof(PointerStyles), dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SYMBOL].ToString());
                            line.VertAxis = vertAxis;
                        }
                        else if (tSeries is Steema.TeeChart.Styles.CustomPoint)
                        {
                            Steema.TeeChart.Styles.CustomPoint customPoint = (Steema.TeeChart.Styles.CustomPoint)tSeries;
                            customPoint.Pointer.Style = (PointerStyles)Enum.Parse(typeof(PointerStyles), dt_SeriesGroup.Rows[i][Definition.COL_HEADER_KEY_SYMBOL].ToString());
                            customPoint.VertAxis = vertAxis;
                        }

                        if (_isRealTimeChart)
                        {
                            groupSeries = bcht_UnitedChart.GetAllSeries();

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if ((groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains(STargetLimit))
                                    || (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains(SControlLimit))
                                    || (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains(SSpecLimit)))
                                {
                                    if (groupSeries[j] is Steema.TeeChart.Styles.CustomPoint)
                                    {
                                        Steema.TeeChart.Styles.CustomPoint specLine = (Steema.TeeChart.Styles.CustomPoint)groupSeries[j];
                                        specLine.Pointer.Visible = false;
                                        specLine.LinePen.Width = 5;
                                        specLine.VertAxis = vertAxis;
                                        MoveTo(groupSeries[j], 0);
                                    }
                                    else
                                    {
                                        Line specLine = (Line)groupSeries[j];
                                        specLine.Pointer.Visible = false;
                                        specLine.LinePen.Width = 5;
                                        specLine.VertAxis = vertAxis;
                                        MoveTo(groupSeries[j], 0);
                                    }
                                }
                            }
                        }
                        else
                        {
                            groupSeries = bcht_UnitedChart.GetAllSeries();

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains(STargetLimit))
                                {
                                    groupSeries[j].VertAxis = vertAxis;
                                    MoveTo(groupSeries[j], 0);
                                }
                            }

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if (groupSeries[j].Title.Contains(sSeriesName) && (groupSeries[j].Title.Contains(SControlLimit) || groupSeries[j].Title.Contains(SUpperControlLimit) || groupSeries[j].Title.Contains(SLowerControlLimit)))
                                {
                                    groupSeries[j].VertAxis = vertAxis;
                                    MoveTo(groupSeries[j], 0);

                                    if (groupSeries[j] is Area)
                                    {
                                        Area sArea = (Area)groupSeries[j];

                                        sArea.Color = Color.Green;
                                        sArea.AreaLines.Color = Color.Green;
                                        sArea.Transparency = 0;

                                        if (sArea.Title.Contains(SLowerControlLimit))
                                        {
                                            sArea.UseOrigin = true;

                                            if (sArea.VertAxis == VerticalAxis.Right)
                                            {
                                                sArea.Origin = sArea.Chart.Axes.Right.Maximum;
                                            }
                                            else
                                            {
                                                sArea.Origin = sArea.Chart.Axes.Left.Maximum;
                                            }
                                        }

                                        sArea.LinePen.Visible = false;
                                    }
                                }

                                if (groupSeries[j].Title.Contains(sSeriesName) && groupSeries[j].Title.Contains("[STEP_SUM_SECTION]_"))
                                {
                                    MoveTo(groupSeries[j], 0);
                                }
                            }

                            for (int j = 0; j < groupSeries.Count; j++)
                            {
                                if (groupSeries[j].Title.Contains(sSeriesName) && (groupSeries[j].Title.Contains(SSpecLimit) || groupSeries[j].Title.Contains(SUpperSpecLimit) || groupSeries[j].Title.Contains(SLowerSpecLimit)))
                                {
                                    groupSeries[j].VertAxis = vertAxis;
                                    MoveTo(groupSeries[j], 0);

                                    if (groupSeries[j] is Area)
                                    {
                                        Area sArea = (Area)groupSeries[j];

                                        sArea.Color = Color.Yellow;
                                        sArea.AreaLines.Color = Color.Yellow;
                                        sArea.Transparency = 0;

                                        if (sArea.Title.Contains(SLowerSpecLimit))
                                        {
                                            sArea.UseOrigin = true;

                                            if (sArea.VertAxis == VerticalAxis.Right)
                                            {
                                                sArea.Origin = sArea.Chart.Axes.Right.Maximum;
                                            }
                                            else
                                            {
                                                sArea.Origin = sArea.Chart.Axes.Left.Maximum;
                                            }
                                        }

                                        sArea.LinePen.Visible = false;
                                    }
                                }
                            }
                        }                        
                    }                    

                    double minBottomAixs = bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Bottom.Minimum;
                    double maxBottomAixs = bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Bottom.Maximum;

                    if (!seriesGroupingPopup.AutoBottomAxisByGroup)
                    {
                        for (int i = 0; i < groupSeries.Count; i++)
                        {
                            if (minBottomAixs > groupSeries[i].Chart.Axes.Bottom.Minimum)
                            {
                                minBottomAixs = groupSeries[i].Chart.Axes.Bottom.Minimum;
                            }
                            if (maxBottomAixs < groupSeries[i].Chart.Axes.Bottom.Maximum)
                            {
                                maxBottomAixs = groupSeries[i].Chart.Axes.Bottom.Maximum;
                            }
                        }
                    }

                    string activeGroupName = bcht_UnitedChart.ActiveChartSeriesGroup.GroupName;

                    foreach (string seriesGroup in seriesGroups)
                    {
                        bcht_UnitedChart.SetActiveGroup(seriesGroup);

                        if (!seriesGroupingPopup.AutoBottomAxisByGroup)
                        {
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Bottom.SetMinMax(minBottomAixs, maxBottomAixs);
                        }

                        DataRow[] drRightYAxis = dt_SeriesGroup.Select(string.Format("{0} = '{1}' AND {2} = '{3}'",
                                                                            Definition.COL_HEADER_KEY_SERIES_GROUP, seriesGroup,
                                                                            Definition.COL_HEADER_KEY_YAXIS, VerticalAxis.Right));

                        if (drRightYAxis.Length > 0)    //drRightYAxis != null &&
                        {
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Visible = true;

                            bool isAutoAxies = bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Automatic;
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Automatic = true;
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.AdjustMaxMin();
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Right.Automatic = isAutoAxies;

                            isAutoAxies = bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.Automatic;
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.Automatic = true;
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.AdjustMaxMin();
                            bcht_UnitedChart.ActiveChartSeriesGroup.Chart.Axes.Left.Automatic = isAutoAxies;
                        }

                        bcht_UnitedChart.ActiveChartSeriesGroup.IsKeepToolTip = bcht_UnitedChart.IsKeepToolTip;
                    }

                    bcht_UnitedChart.SetActiveGroup(activeGroupName);



                    #region for event line
                    if (eventLineSeriesInfos.Count > 0)
                    {
                        foreach (string seriesGroup in seriesGroups)
                        {
                            foreach (KeyValuePair<string, SeriesInfo> eventLineSeriesInfo in eventLineSeriesInfos)
                            {
                                SeriesInfo siOrignEvLine = eventLineSeriesInfo.Value;

                                SeriesInfo siNewEvLine = new SeriesInfo();
                                siNewEvLine.SeriesType = siOrignEvLine.SeriesType;
                                siNewEvLine.XColumn = Definition.CHART_KEY_X_COLUMNS;
                                siNewEvLine.YColumn = Definition.CHART_KEY_Y_COLUMNS;

                                siNewEvLine.SeriesColor = siOrignEvLine.SeriesColor;
                                siNewEvLine.SeriesName = siOrignEvLine.SeriesName;
                                siNewEvLine.Group = seriesGroup;

                                SeriesToolTip seriesTooltip = new SeriesToolTip();
                                int tooltipItemCount = siOrignEvLine.ToolTipInfo.Count;

                                for (int t = 0; t < tooltipItemCount; t++)
                                {
                                    seriesTooltip.Add(new SeriesToolTipOneRowInfo(eventLineSeriesInfo.Value.ToolTipInfo[t].Label, new[] { eventLineSeriesInfo.Value.ToolTipInfo[t].Label }));
                                }

                                siNewEvLine.ToolTipInfo = seriesTooltip;
                                siNewEvLine.SeriesData = siOrignEvLine.SeriesData.Copy();

                                Series series = DrawChart(siNewEvLine);

                                CustomPoint lseries = (CustomPoint)series;
                                lseries.Pointer.Visible = false;
                            }
                        }

                        foreach (KeyValuePair<string, SeriesInfo> eventLineSeriesInfo in eventLineSeriesInfos)
                        {
                            SeriesInfo si = eventLineSeriesInfo.Value;
                            DataTable dt = si.SeriesData;
                            MemoryTool.DataTableRelease(ref dt);
                        }
                        eventLineSeriesInfos.Clear();
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new[] { ex.Message, ex.StackTrace });
            }
        }

        private void Click_Additional_Tool_Button()
        {
        }

        private void Click_Event_Display_Button()
        {
            eFDC.Page.Common.Popup.EventDisplayPopup eventDisplayPopup = new eFDC.Page.Common.Popup.EventDisplayPopup();

            double dStart = bcht_UnitedChart.Chart.Axes.Bottom.Minimum;
            double dEnd = bcht_UnitedChart.Chart.Axes.Bottom.Maximum;
            DateTime dtStart = Steema.TeeChart.Utils.DateTime(dStart);
            DateTime dtEnd = Steema.TeeChart.Utils.DateTime(dEnd);
            eventDisplayPopup.SetDateTimeControl(dtStart, dtEnd);
            if (eventDisplayPopup.ShowDialog() == DialogResult.OK)
            {
                ClearEventLine();

                DataSet dsEvent = eventDisplayPopup._dsSpread_Pu;
                int shiftRowCount = dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows.Count;
                for (int i = 0; i < shiftRowCount; i++)
                {
                    LinkedList llData = new LinkedList();
                    llData.Add(Definition.CONDITION_KEY_TYPE, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_TYPE].ToString());
                    llData.Add(Definition.CONDITION_KEY_ID, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_ID].ToString());
                    llData.Add(Definition.CONDITION_KEY_TEXT, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_TEXT].ToString());
                    llData.Add(Definition.CONDITION_KEY_AREA, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_AREA].ToString());
                    llData.Add(Definition.CONDITION_KEY_SAP_EQ_NR, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_SAP_EQ_NR].ToString());
                    llData.Add(Definition.CONDITION_KEY_ALIAS, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_ALIAS].ToString());
                    llData.Add(Definition.CONDITION_KEY_STATUS, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_STATUS].ToString());
                    llData.Add(Definition.CONDITION_KEY_PRIORITY, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_PRIORITY].ToString());
                    llData.Add(Definition.CONDITION_KEY_CREATE_DTTS, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_CREATE_DTTS].ToString());
                    llData.Add(Definition.CONDITION_KEY_CREATE_BY, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_CREATE_BY].ToString());
                    llData.Add(Definition.CONDITION_KEY_LAST_UPDATE_DTTS, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_LAST_UPDATE_DTTS].ToString());
                    llData.Add(Definition.CONDITION_KEY_LAST_UPDATE_BY, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_LAST_UPDATE_BY].ToString());
                    DrawEventline(llData, (DateTime)dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_CREATE_DTTS], Color.OrangeRed, dsEvent.Tables[Definition.CHART_KEY_SHIFT_LOG].Rows[i][Definition.CONDITION_KEY_CREATE_DTTS].ToString());
                }

                int EccosRowCount = dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows.Count;
                for (int i = 0; i < EccosRowCount; i++)
                {
                    LinkedList llData = new LinkedList();
                    llData.Add(Definition.CONDITION_KEY_EQ_NR, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_EQ_NR].ToString());
                    llData.Add(Definition.CONDITION_KEY_EQ_ID, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_EQ_ID].ToString());
                    llData.Add(Definition.CONDITION_KEY_EL_TY, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_EL_TY].ToString());
                    llData.Add(Definition.CONDITION_KEY_EL_ID, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_EL_ID].ToString());
                    llData.Add(Definition.CONDITION_KEY_EL_PARENT, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_EL_PARENT].ToString());
                    llData.Add(Definition.CONDITION_KEY_CREATE_DTTS, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_CREATE_DTTS].ToString());
                    llData.Add(Definition.CONDITION_KEY_CREATE_BY, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_CREATE_BY].ToString());
                    llData.Add(Definition.CONDITION_KEY_LAST_UPDATE_DTTS, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_LAST_UPDATE_DTTS].ToString());
                    llData.Add(Definition.CONDITION_KEY_LAST_UPDATE_BY, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_LAST_UPDATE_BY].ToString());
                    DrawEventline(llData, (DateTime)dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_CREATE_DTTS], Color.OrangeRed, dsEvent.Tables[Definition.CHART_KEY_ECCOS].Rows[i][Definition.CONDITION_KEY_CREATE_DTTS].ToString());
                }
            }
            else if (eventDisplayPopup.DialogResult == DialogResult.Abort)
            {
                ClearEventLine();
            }
        }

        //private void Click_External_Event_Button()
        //{
        //    Popup.ExternalEventPopup externalEventPopup = new BISTel.eFDC.Page.Common.Popup.ExternalEventPopup();

        //    double dStart = bcht_UnitedChart.Chart.Axes.Bottom.Minimum;
        //    double dEnd = bcht_UnitedChart.Chart.Axes.Bottom.Maximum;
        //    DateTime dtStart = Steema.TeeChart.Utils.DateTime(dStart);
        //    DateTime dtEnd = Steema.TeeChart.Utils.DateTime(dEnd);

        //    // 2009.10.12.Sean. [user define date]
        //    if (CONDITION_START_DATETIME != DateTime.MinValue)
        //    {
        //        dtStart = CONDITION_START_DATETIME;
        //        dtEnd = CONDITION_END_DATETIME;
        //    }

        //    externalEventPopup.SetDateTimeControl(dtStart, dtEnd);
        //    externalEventPopup.EQPModuleIDList = EQPModuleIDList;
        //    externalEventPopup.EQPIDList = _alEQPID;
        //    if (externalEventPopup.ShowDialog() == DialogResult.OK)
        //    {
        //        ClearEventLine();

        //        ArrayList aCategory = new ArrayList();
        //        aCategory = externalEventPopup.CategoryList;
        //        DataSet ds_Event = externalEventPopup._dsSpread_Pu;

        //        if (aCategory.Count == 4)
        //        {
        //            for (int a = 0; a < aCategory.Count; a++)
        //            {
        //                int iRowCount = ds_Event.Tables[aCategory[a].ToString()].Rows.Count;
        //                for (int i = 0; i < iRowCount; i++)
        //                {
        //                    LinkedList llData = new LinkedList();
        //                    llData.Add(Definition.CONDITION_KEY_CATEGORY_TAG, aCategory[a].ToString());
        //                    llData.Add(Definition.CONDITION_KEY_MODULE_NAME_TAG, ds_Event.Tables[aCategory[a].ToString()].Rows[i][Definition.CONDITION_KEY_MODULE_ID].ToString());
        //                    llData.Add(Definition.CONDITION_KEY_CMD_TAG, ds_Event.Tables[aCategory[a].ToString()].Rows[i][Definition.CONDITION_KEY_CMD].ToString());
        //                    llData.Add(Definition.CONDITION_KEY_EVENT_NAME_TAG, ds_Event.Tables[aCategory[a].ToString()].Rows[i][Definition.CONDITION_KEY_EVENT_NAME].ToString());
        //                    llData.Add(Definition.CONDITION_KEY_EVENT_DTTS_TAG, ds_Event.Tables[aCategory[a].ToString()].Rows[i][Definition.CONDITION_KEY_EVENT_DTTS].ToString());

        //                    DrawEventline(llData, (DateTime)ds_Event.Tables[aCategory[a].ToString()].Rows[i][Definition.CONDITION_KEY_EVENT_DTTS], Color.OrangeRed, ds_Event.Tables[aCategory[a].ToString()].Rows[i][Definition.CONDITION_KEY_EVENT_DTTS].ToString());

        //                }
        //            }
        //        }
        //    }
        //    else if (externalEventPopup.DialogResult == DialogResult.Abort)
        //    {
        //        ClearEventLine();
        //    }
        //}

        private void Click_User_Comment_Button()
        {
            if (_isPointSelected) Click_POINT_MARKING_Button();

            if (_isAddCommentLineSelect)
            {
                bcht_UnitedChart.Chart.Tools.Remove(_cursorToolForAddCommentLine);
                _isAddCommentLineSelect = false;
            }
            else
            {
                if (bcht_UnitedChart.XAxisLabel == BTeeChart.XAxisLabelType.VALUE)
                {
                    _isAddCommentLineSelect = true;

                    _cursorToolForAddCommentLine = new CursorTool();
                    _cursorToolForAddCommentLine.Style = CursorToolStyles.Both;
                    _cursorToolForAddCommentLine.Active = true;
                    _cursorToolForAddCommentLine.FollowMouse = true;
                    _cursorToolForAddCommentLine.Pen.Color = Color.Gray;

                    bcht_UnitedChart.Chart.Tools.Add(_cursorToolForAddCommentLine);
                }
                else
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("FDC_INFO_CHART_USER_COMMENT"));
                }
            }
        }

        public void ClearUserComment()
        {
            if (_isAddCommentLineSelect)
            {
                bcht_UnitedChart.Chart.Tools.Remove(_cursorToolForAddCommentLine);
                _isAddCommentLineSelect = false;
            }
        }

        private DataTable SortTable(DataTable source, params string[] sortColumns)
        {
            DataTable target = source;
            foreach (string sortColumn in sortColumns)
            {
                if (target.Columns.Contains(sortColumn))
                {
                    DataView dv = target.DefaultView;
                    dv.Sort = sortColumn;
                    target = dv.ToTable();
                }
            }
            return target;
        }

        private void Click_X_Axis_Align_Button()
        {
            IsXAxisAligned = false;

            #region : LOT TO LOT

            if (_sChartStatus.Equals(Definition.BUTTON_KEY_CHART_LOT_TO_LOT))
            {
                DataSet dsRawData = _dsTmp;

                bool hasSlot = false;

                for (int i = 0; i < dsRawData.Tables.Count; i++)
                {
                    string slot = dsRawData.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_SLOT].ToString();

                    if (!string.IsNullOrEmpty(slot))
                    {
                        hasSlot = true;
                        break;
                    }
                }

                if (hasSlot)
                {
                    SetXAxisAlignBySlot();
                }
                else
                {
                    SetXAxisAlignByStep();
                }
            }

            #endregion : LOT TO LOT

            #region : SLOT TO SLOT

            else if (_sChartStatus.Equals(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
            {
                SetXAxisAlignByStep();
            }

            #endregion : SLOT TO SLOT

            else if (_sChartStatus == Definition.BUTTON_KEY_CHART_INITIALIZE || _sChartStatus == Definition.BUTTON_KEY_CHART_STEP_TO_STEP)
            {
                MessageBox.Show(MultiLanguageHandler.getInstance().GetMessage(Definition.MSG_KEY_CHART_X_AXIS_ALIGN_ERROR));
            }
            else
            {
                Console.WriteLine("X_axis_Align ERROR");
            }
        }

        private void SetXAxisAlignBySlot()
        {
            try
            {
                EESProgressBar.ShowProgress(this, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_DRAWING_DATA_NO_CANCEL), false);

                _isOriginalData = false;
                bcht_UnitedChart.ClearChart();
                bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "dd HH:mm:ss";

                // Define
                List<string> slotList = new List<string>();
                Dictionary<string, List<string>> seriesPairList = new Dictionary<string, List<string>>();

                List<string> slotTotalCountChecker = new List<string>();

                #region -- 1. 기본 데이터 가공

                DataTable dtInformation = new DataTable();
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_LOTID, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_RECIPE, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_ALIAS, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_SLOT, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_COLOR, typeof(System.Drawing.Color));
                dtInformation.Columns.Add(Definition.CHART_KEY_LT_SERIES_NAME, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_TIME_PLUS, typeof(System.DateTime));

                DataSet dsRawData = _dsTmp;
                DataSet dsReconstruction = new DataSet();
                DataTable dtSlot = null;

                int idx_col_lotid = -1;
                int idx_col_recipe = -1;
                int idx_col_parameter = -1;
                int idx_col_slot = -1;

                string lot = string.Empty;
                string recipe = string.Empty;
                string parameter = string.Empty;
                string slot = string.Empty;

                for (int i = 0; i < dsRawData.Tables.Count; i++)
                {
                    slotList.Clear();

                    DataTable dtRawData = dsRawData.Tables[i];

                    idx_col_lotid = dtRawData.Columns.IndexOf(Definition.BLOB_FIELD_NAME_LOTID);
                    idx_col_recipe = dtRawData.Columns.IndexOf(Definition.BLOB_FIELD_NAME_RECIPE);
                    idx_col_parameter = dtRawData.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_ALIAS);
                    idx_col_slot = dtRawData.Columns.IndexOf(Definition.BLOB_FIELD_NAME_SLOT);

                    for (int j = 0; j < dtRawData.Rows.Count; j++)
                    {
                        lot = dtRawData.Rows[j][idx_col_lotid].ToString();
                        recipe = dtRawData.Rows[j][idx_col_recipe].ToString();
                        parameter = dtRawData.Rows[j][idx_col_parameter].ToString();
                        slot = dtRawData.Rows[j][idx_col_slot].ToString();
                        Color selectColor = bcht_UnitedChart.SeriesColor.GetColor(i);

                        //string tableKey = lot + "^" + recipe + "^" + parameter + "^" + (string.IsNullOrEmpty(slot) ? "NULL" : slot);
                        string tableKey = dtRawData.TableName + "^" + (string.IsNullOrEmpty(slot) ? "NULL" : slot);

                        if (!slotList.Contains(slot))
                        {
                            slotList.Add(slot);
                            dtInformation.Rows.Add(lot, recipe, parameter, slot, selectColor, tableKey);

                            if (dtSlot != null)
                            {
                                if (!dsReconstruction.Tables.Contains(tableKey))
                                {
                                    dsReconstruction.Tables.Add(dtSlot);
                                }
                            }
                            dtSlot = dsRawData.Tables[0].Clone();

                            dtSlot.TableName = tableKey;
                            dtSlot.ImportRow(dtRawData.Rows[j]);

                            if (!slotTotalCountChecker.Contains(slot))
                            {
                                slotTotalCountChecker.Add(slot);
                            }
                        }
                        else
                        {
                            if(dtSlot != null)
                                dtSlot.ImportRow(dtRawData.Rows[j]);
                        }
                    }
                }
                if (dtSlot != null && !dsReconstruction.Tables.Contains(dtSlot.TableName))
                {
                    dsReconstruction.Tables.Add(dtSlot);
                }

                if (slotTotalCountChecker.Count <= 1)
                {
                    //Batch 처리로 인해 Slot 이 없거나 또는 Slot 이 하나뿐인 경우 Step 으로 Align 하도록 한다.
                    MemoryTool.DataSetRelease(ref dsReconstruction);
                    MemoryTool.DataTableRelease(ref dtInformation);

                    SetXAxisAlignByStep();
                    return;
                }

                _dsSlot = new DataSet();
                _dsSlot.Merge(dsReconstruction);

                #endregion -- 1. 기본 데이터 가공

                #region -- 2. Elapsed Time 을 계산하여 추가 (시작시간 2008/01/01 00:00:00 기준)

                for (int i = 0; i < _dsSlot.Tables.Count; i++)
                {
                    _dsSlot.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));

                    // Get fastest time.
                    DateTime fastestTime = (DateTime)_dsSlot.Tables[i].Rows[0][Definition.CONDITION_KEY_TIME];
                    for (int j = 1; j < _dsSlot.Tables[i].Rows.Count; j++)
                    {
                        DateTime currentTime = (DateTime)_dsSlot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
                        if (fastestTime > currentTime)
                        {
                            fastestTime = currentTime;
                        }
                    }

                    // Set elapsed time
                    for (int j = 0; j < _dsSlot.Tables[i].Rows.Count; j++)
                    {
                        DateTime currentTime = (DateTime)_dsSlot.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
                        DateTime timeLot = currentTime.AddTicks(-(fastestTime.Ticks)).AddYears(2007);

                        _dsSlot.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = timeLot;
                    }
                }

                #endregion -- 2. Elapsed Time 을 계산하여 추가 (시작시간 2008/01/01 00:00:00 기준)

                #region -- 3. 중복제거 및 시간 추가

                DataTable dtSlotTime = new DataTable();
                dtSlotTime.Columns.Add(Definition.BLOB_FIELD_NAME_SLOT, typeof(System.String));
                dtSlotTime.Columns.Add(Definition.CHART_KEY_LT_SERIES_NAME, typeof(System.String));
                dtSlotTime.Columns.Add(Definition.CONDITION_KEY_START_TIME, typeof(System.DateTime));
                dtSlotTime.Columns.Add(Definition.CONDITION_KEY_END_TIME, typeof(System.DateTime));
                dtSlotTime.Columns.Add(Definition.BLOB_FIELD_NAME_TIME_PLUS, typeof(System.DateTime));

                slotList.Clear();

                dtInformation = SortTable(dtInformation, Definition.BLOB_FIELD_NAME_SLOT);

                DataRow drPreSlotTime = null;
                for (int i = 0; i < dtInformation.Rows.Count; i++)
                {
                    slot = dtInformation.Rows[i][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                    string tableName = dtInformation.Rows[i][Definition.CHART_KEY_LT_SERIES_NAME].ToString();

                    DateTime startTime = (DateTime)_dsSlot.Tables[tableName].Rows[0][Definition.BLOB_FIELD_NAME_TIME];
                    DateTime endTime = (DateTime)_dsSlot.Tables[tableName].Rows[_dsSlot.Tables[tableName].Rows.Count - 1][Definition.BLOB_FIELD_NAME_TIME_LOT];

                    if (!slotList.Contains(slot))
                    {
                        slotList.Add(slot);
                        drPreSlotTime = dtSlotTime.Rows.Add(slot, tableName, startTime, endTime);
                    }
                    else
                    {
                        DateTime startTimeTemp = (DateTime)_dsSlot.Tables[tableName].Rows[0][Definition.BLOB_FIELD_NAME_TIME];
                        DateTime endTimeTemp = (DateTime)_dsSlot.Tables[tableName].Rows[_dsSlot.Tables[tableName].Rows.Count - 1][Definition.BLOB_FIELD_NAME_TIME_LOT];

                        bool isChangeTime = false;

                        if (startTime > startTimeTemp)
                        {
                            startTime = startTimeTemp;
                            isChangeTime = true;
                        }
                        if (endTime < endTimeTemp)
                        {
                            endTime = endTimeTemp;
                            isChangeTime = true;
                        }

                        if (isChangeTime && drPreSlotTime != null)
                        {
                            drPreSlotTime[Definition.CONDITION_KEY_START_TIME] = startTime;
                            drPreSlotTime[Definition.CONDITION_KEY_END_TIME] = endTime;
                        }
                    }
                }

                #endregion -- 3. 중복제거 및 시간 추가

                #region -- 4. 시작시간에 Gap 추가 (각각의 Series 가 구분되는 시간 = 60초)

                dtSlotTime = SortTable(dtSlotTime, Definition.CONDITION_KEY_START_TIME);

                DateTime startPlusTime = new DateTime(0);
                for (int i = 0; i < dtSlotTime.Rows.Count; i++)
                {
                    if (i == 0)
                    {
                        dtSlotTime.Rows[i][Definition.BLOB_FIELD_NAME_TIME_PLUS] = startPlusTime;
                    }
                    else
                    {
                        DateTime previousPlusTime = (DateTime)dtSlotTime.Rows[i - 1][Definition.BLOB_FIELD_NAME_TIME_PLUS];
                        DateTime previousTempTime = (DateTime)dtSlotTime.Rows[i - 1][Definition.CONDITION_KEY_END_TIME];
                        DateTime plusTickTime = new DateTime(0001, previousTempTime.Month, previousTempTime.Day, previousTempTime.Hour, previousTempTime.Minute, previousTempTime.Second);

                        dtSlotTime.Rows[i][Definition.BLOB_FIELD_NAME_TIME_PLUS] = previousPlusTime.AddTicks(((plusTickTime).AddSeconds(60)).Ticks);
                    }
                }

                #endregion -- 4. 시작시간에 Gap 추가 (각각의 Series 가 구분되는 시간 = 60초)

                #region -- 5. 차트 데이터에 시간 적용

                for (int i = 0; i < dtInformation.Rows.Count; i++)
                {
                    slot = dtInformation.Rows[i][Definition.BLOB_FIELD_NAME_SLOT].ToString();

                    string filter = string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_SLOT, slot);
                    DataRow[] sameSlotData = dtSlotTime.Select(filter);

                    if (sameSlotData.Length > 0)
                    {
                        dtInformation.Rows[i][Definition.BLOB_FIELD_NAME_TIME_PLUS] = (DateTime)sameSlotData[0][Definition.BLOB_FIELD_NAME_TIME_PLUS];
                    }

                    DateTime plusTime = (DateTime)dtInformation.Rows[i][Definition.BLOB_FIELD_NAME_TIME_PLUS];
                    string tableName = dtInformation.Rows[i][Definition.CHART_KEY_LT_SERIES_NAME].ToString();

                    if (_dsSlot.Tables.Contains(tableName))
                    {
                        for (int j = 0; j < _dsSlot.Tables[tableName].Rows.Count; j++)
                        {
                            DateTime originalTime = (DateTime)_dsSlot.Tables[tableName].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT];
                            _dsSlot.Tables[tableName].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = originalTime.AddTicks(plusTime.Ticks);
                        }
                    }
                }

                #endregion -- 5. 차트 데이터에 시간 적용

                #region -- 6. 차트에 Series 추가

                List<SeriesInfo> lstSeriesInfo = new List<SeriesInfo>();
                for (int i = 0; i < _dsSlot.Tables.Count; i++)
                {
                    string currentSlot = _dsSlot.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                    string currentTableName = _dsSlot.Tables[i].TableName;

                    string filter = string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_SLOT, currentSlot);
                    DataRow[] sameSlotRow = dtSlotTime.Select(filter);

                    if (sameSlotRow.Length > 0)
                    {
                        string seriesName = sameSlotRow[0][Definition.CHART_KEY_LT_SERIES_NAME].ToString();

                        SeriesInfo si = new SeriesInfo(typeof(ExtremeBFastLine), _dsSlot.Tables[i], Definition.BLOB_FIELD_NAME_TIME_LOT, "Value");

                        filter = string.Format("{0} = '{1}'", Definition.CHART_KEY_LT_SERIES_NAME, currentTableName.Replace("'", "''"));
                        DataRow[] sameSeriesRow = dtInformation.Select(filter);

                        if (sameSeriesRow.Length > 0)
                        {
                            si.SeriesColor = (Color)sameSeriesRow[0][Definition.BLOB_FIELD_NAME_COLOR];
                        }

                        if (currentTableName.Equals(seriesName))
                        {
                            si.IsBaseElapseCustomLabelAxis = true;

                            //ColorLine
                            ColorLine cl = new ColorLine();
                            cl.Value = ((DateTime)_dsSlot.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_TIME_LOT]).ToOADate();
                            cl.Axis = bcht_UnitedChart.Chart.Axes.Bottom;
                            cl.Pen.Color = Color.Black;
                            cl.AllowDrag = false;

                            bcht_UnitedChart.Chart.Tools.Add(cl);
                        }
                        si = AdditionalSeriesInfo(si);
                        lstSeriesInfo.Add(si);

                        if (GetXAxisAlignedSeries != null)
                        {
                            string currentLot = _dsSlot.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                            string currentRecipe = _dsSlot.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                            string currentParameter = _dsSlot.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();

                            for (int j = 0; j < dsRawData.Tables.Count; j++)
                            {
                                recipe = dsRawData.Tables[j].Rows[0][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                                parameter = dsRawData.Tables[j].Rows[0][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                                lot = dsRawData.Tables[j].Rows[0][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                                slot = dsRawData.Tables[j].Rows[0][Definition.BLOB_FIELD_NAME_SLOT].ToString();

                                if (currentLot.Equals(lot) && currentRecipe.Equals(recipe) && currentParameter.Equals(parameter))
                                {
                                    List<string> addSeries = new List<string>();
                                    if (seriesPairList.ContainsKey(dsRawData.Tables[j].TableName))
                                    {
                                        addSeries = seriesPairList[dsRawData.Tables[j].TableName];
                                    }
                                    else
                                    {
                                        seriesPairList.Add(dsRawData.Tables[j].TableName, addSeries);
                                    }

                                    addSeries.Add(si.SeriesName);
                                    break;
                                }
                            }
                        }
                    }
                }
                bcht_UnitedChart.AddSeries(lstSeriesInfo.ToArray());
                bcht_UnitedChart.XAxisLabel = BTeeChart.XAxisLabelType.TIME_ELAPSE_BY_SERIES;

                _dsSpec = _dsSlot;

                #endregion -- 6. 차트에 Series 추가

                IsXAxisAligned = true;
                if (GetXAxisAlignedSeries != null)
                {
                    GetXAxisAlignedSeries(seriesPairList);
                }
            }
            catch (Exception exec)
            {
                System.Console.WriteLine(exec.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
            finally
            {
                MsgClose();
            }
        }

        private void SetXAxisAlignByStep()
        {
            try
            {
                EESProgressBar.ShowProgress(this, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_DRAWING_DATA_NO_CANCEL), false);

                _isOriginalData = false;
                bcht_UnitedChart.ClearChart();
                bcht_UnitedChart.Chart.Axes.Bottom.Labels.DateTimeFormat = "dd HH:mm:ss";

                // Define
                List<string> slotList = new List<string>();
                List<string> stepList = new List<string>();
                Dictionary<string, List<string>> seriesPairList = new Dictionary<string, List<string>>();

                #region -- 1. 기본 데이터 가공

                // Lot, Recipe, Parameter, Slot, Step 별로 구분하기 위함.
                // 추후, 각각의 Row 가 하나의 Series 를 생성한다고 볼 수 있음.

                DataTable dtInformation = new DataTable();
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_LOTID, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_RECIPE, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_ALIAS, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_SLOT, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_STEP, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_COLOR, typeof(System.Drawing.Color));
                dtInformation.Columns.Add(Definition.CHART_KEY_LT_SERIES_NAME, typeof(System.String));
                dtInformation.Columns.Add(Definition.BLOB_FIELD_NAME_TIME_PLUS, typeof(System.DateTime));

                DataSet dsRawData = _dsTmp;
                DataSet dsReconstruction = new DataSet();
                DataTable dtStep = null;

                int idx_col_lotid = -1;
                int idx_col_recipe = -1;
                int idx_col_parameter = -1;
                int idx_col_slot = -1;
                int idx_col_step = -1;

                string lot = string.Empty;
                string recipe = string.Empty;
                string parameter = string.Empty;
                string slot = string.Empty;
                string step = string.Empty;

                int latestColorSequence = 0;

                for (int i = 0; i < dsRawData.Tables.Count; i++)
                {
                    slotList.Clear();
                    stepList.Clear();

                    DataTable dtRawData = dsRawData.Tables[i];

                    idx_col_lotid = dtRawData.Columns.IndexOf(Definition.BLOB_FIELD_NAME_LOTID);
                    idx_col_recipe = dtRawData.Columns.IndexOf(Definition.BLOB_FIELD_NAME_RECIPE);
                    idx_col_parameter = dtRawData.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_ALIAS);
                    idx_col_slot = dtRawData.Columns.IndexOf(Definition.BLOB_FIELD_NAME_SLOT);
                    idx_col_step = dtRawData.Columns.IndexOf(Definition.BLOB_FIELD_NAME_STEP);

                    string preDefaultKey = string.Empty;
                    List<string> defaultKeyList = new List<string>();

                    for (int j = 0; j < dtRawData.Rows.Count; j++)
                    {
                        // PARAM KEY = PARAMETER^SLOT^STEP
                        lot = dtRawData.Rows[j][idx_col_lotid].ToString();
                        recipe = dtRawData.Rows[j][idx_col_recipe].ToString();
                        parameter = dtRawData.Rows[j][idx_col_parameter].ToString();
                        slot = dtRawData.Rows[j][idx_col_slot].ToString();
                        step = dtRawData.Rows[j][idx_col_step].ToString();

                        string defaultKey = parameter + "^" + (string.IsNullOrEmpty(slot) ? "NULL" : slot) + "^" + (string.IsNullOrEmpty(step) ? "NULL" : step);
                        //string tableKey = lot + "^" + recipe + "^" + defaultKey;
                        string tableKey = dtRawData.TableName + "^" + (string.IsNullOrEmpty(slot) ? "NULL" : slot) + "^" + (string.IsNullOrEmpty(step) ? "NULL" : step);

                        if (preDefaultKey.Equals(defaultKey))
                        {
                            // 계속 : 데이터 추가
                            dtStep.ImportRow(dtRawData.Rows[j]);
                            continue;
                        }
                        else if (!defaultKeyList.Contains(defaultKey))
                        {
                            // Parameter, Slot, Step 중 하나라도 바뀐 경우
                            defaultKeyList.Add(defaultKey);

                            if (!slotList.Contains(slot))
                            {
                                slotList.Add(slot);
                                latestColorSequence++;
                            }

                            Color selectColor = bcht_UnitedChart.SeriesColor.GetColor((this.bcbxForceColorByParam.Checked) ? i : latestColorSequence);
                            dtInformation.Rows.Add(lot, recipe, parameter, slot, step, selectColor, tableKey);
                        }
                        else
                        {
                            // 이 경우는 거의 있을 수 없음
                            if (dsReconstruction.Tables.Contains(tableKey))
                            {
                                DataTable dtStepTemp = dsReconstruction.Tables[tableKey];
                                dtStepTemp.ImportRow(dtRawData.Rows[j]);
                                continue;
                            }
                            else
                            {
                                Color selectColor = bcht_UnitedChart.SeriesColor.GetColor((this.bcbxForceColorByParam.Checked) ? i : latestColorSequence);
                                dtInformation.Rows.Add(lot, recipe, parameter, slot, step, selectColor, tableKey);
                            }
                        }

                        if (dtStep != null)
                        {
                            dsReconstruction.Tables.Add(dtStep);
                        }
                        dtStep = _dsTmp.Tables[0].Clone();

                        // TABLE KEY = LOT^RECIPE^PARAM^SLOT^STEP
                        dtStep.TableName = tableKey;
                        dtStep.ImportRow(dtRawData.Rows[j]);

                        preDefaultKey = defaultKey;
                    }
                }

                dsReconstruction.Tables.Add(dtStep);

                _dsStep = new DataSet();
                _dsStep.Merge(dsReconstruction);

                #endregion -- 1. 기본 데이터 가공

                #region -- 2. Elapsed Time 을 계산하여 추가 (시작시간 2008/01/01 00:00:00 기준)

                for (int i = 0; i < _dsStep.Tables.Count; i++)
                {
                    _dsStep.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));

                    // Get fastest time.
                    DateTime fastestTime = (DateTime)_dsStep.Tables[i].Rows[0][Definition.CONDITION_KEY_TIME];
                    for (int j = 1; j < _dsStep.Tables[i].Rows.Count; j++)
                    {
                        DateTime currentTime = (DateTime)_dsStep.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
                        if (fastestTime > currentTime)
                        {
                            fastestTime = currentTime;
                        }
                    }

                    // Set elapsed time
                    for (int j = 0; j < _dsStep.Tables[i].Rows.Count; j++)
                    {
                        DateTime currentTime = (DateTime)_dsStep.Tables[i].Rows[j][Definition.CONDITION_KEY_TIME];
                        DateTime timeLot = currentTime.AddTicks(-(fastestTime.Ticks)).AddYears(2007);

                        _dsStep.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = timeLot;
                    }
                }

                #endregion -- 2. Elapsed Time 을 계산하여 추가 (시작시간 2008/01/01 00:00:00 기준)

                #region -- 3. 중복제거 및 시간추가

                DataTable dtStepTime = new DataTable();
                dtStepTime.Columns.Add(Definition.BLOB_FIELD_NAME_SLOT, typeof(System.String));
                dtStepTime.Columns.Add(Definition.BLOB_FIELD_NAME_STEP, typeof(System.String));
                dtStepTime.Columns.Add(Definition.CHART_KEY_LT_SERIES_NAME, typeof(System.String));
                dtStepTime.Columns.Add(Definition.CONDITION_KEY_START_TIME, typeof(System.DateTime));
                dtStepTime.Columns.Add(Definition.CONDITION_KEY_END_TIME, typeof(System.DateTime));
                dtStepTime.Columns.Add(Definition.BLOB_FIELD_NAME_TIME_PLUS, typeof(System.DateTime));

                slotList.Clear();
                stepList.Clear();

                dtInformation = SortTable(dtInformation, Definition.BLOB_FIELD_NAME_STEP, Definition.BLOB_FIELD_NAME_SLOT);

                DataRow drPreStepTime = null;
                for (int i = 0; i < dtInformation.Rows.Count; i++)
                {
                    slot = dtInformation.Rows[i][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                    step = dtInformation.Rows[i][Definition.BLOB_FIELD_NAME_STEP].ToString();
                    string tableName = dtInformation.Rows[i][Definition.CHART_KEY_LT_SERIES_NAME].ToString();

                    DateTime startTime = (DateTime)_dsStep.Tables[tableName].Rows[0][Definition.BLOB_FIELD_NAME_TIME];
                    DateTime endTime = (DateTime)_dsStep.Tables[tableName].Rows[_dsStep.Tables[tableName].Rows.Count - 1][Definition.BLOB_FIELD_NAME_TIME_LOT];

                    if (!slotList.Contains(slot))
                    {
                        slotList.Add(slot);

                        stepList.Clear();
                        stepList.Add(step);

                        drPreStepTime = dtStepTime.Rows.Add(slot, step, tableName, startTime, endTime);
                    }
                    else if (!stepList.Contains(step))
                    {
                        stepList.Add(step);

                        drPreStepTime = dtStepTime.Rows.Add(slot, step, tableName, startTime, endTime);
                    }
                    else
                    {
                        DateTime startTimeTemp = (DateTime)_dsStep.Tables[tableName].Rows[0][Definition.BLOB_FIELD_NAME_TIME];
                        DateTime endTimeTemp = (DateTime)_dsStep.Tables[tableName].Rows[_dsStep.Tables[tableName].Rows.Count - 1][Definition.BLOB_FIELD_NAME_TIME_LOT];

                        bool isChangeTime = false;

                        if (startTime > startTimeTemp)
                        {
                            startTime = startTimeTemp;
                            isChangeTime = true;
                        }
                        if (endTime < endTimeTemp)
                        {
                            endTime = endTimeTemp;
                            isChangeTime = true;
                        }

                        if (isChangeTime && drPreStepTime != null)
                        {
                            drPreStepTime[Definition.CONDITION_KEY_START_TIME] = startTime;
                            drPreStepTime[Definition.CONDITION_KEY_END_TIME] = endTime;
                        }
                    }
                }

                #endregion -- 3. 중복제거 및 시간추가

                #region -- 4. 시작시간 및 종료시간 동기화

                int startRowIndex = 0, endRowIndex = 0;
                string currentTableName = string.Empty;

                DateTime gFastestTime = new DateTime();
                DateTime gLatestTime = new DateTime();

                stepList.Clear();

                dtStepTime = SortTable(dtStepTime, Definition.BLOB_FIELD_NAME_STEP);

                for (int i = 0; i < dtStepTime.Rows.Count; i++)
                {
                    step = dtStepTime.Rows[i][Definition.BLOB_FIELD_NAME_STEP].ToString();

                    if (!stepList.Contains(step))
                    {
                        if (i > 0)
                        {
                            endRowIndex++;
                            for (int j = startRowIndex; j < endRowIndex; j++)
                            {
                                dtStepTime.Rows[j][Definition.CHART_KEY_LT_SERIES_NAME] = currentTableName;
                                dtStepTime.Rows[j][Definition.CONDITION_KEY_START_TIME] = gFastestTime;
                                dtStepTime.Rows[j][Definition.CONDITION_KEY_END_TIME] = gLatestTime;
                            }

                            startRowIndex = endRowIndex;
                        }

                        stepList.Add(step);
                        gFastestTime = (DateTime)dtStepTime.Rows[i][Definition.CONDITION_KEY_START_TIME];
                        gLatestTime = (DateTime)dtStepTime.Rows[i][Definition.CONDITION_KEY_END_TIME];
                        currentTableName = dtStepTime.Rows[i][Definition.CHART_KEY_LT_SERIES_NAME].ToString();
                    }
                    else
                    {
                        endRowIndex++;
                        currentTableName = dtStepTime.Rows[i][Definition.CHART_KEY_LT_SERIES_NAME].ToString();

                        DateTime currentStartTime = (DateTime)dtStepTime.Rows[i][Definition.CONDITION_KEY_START_TIME];
                        DateTime currentEndTime = (DateTime)dtStepTime.Rows[i][Definition.CONDITION_KEY_END_TIME];
                        if (gLatestTime < currentEndTime)
                        {
                            gLatestTime = currentEndTime;
                        }
                        if (gFastestTime > currentStartTime)
                        {
                            gFastestTime = currentStartTime;
                        }
                    }
                }
                for (int i = startRowIndex; i < endRowIndex + 1; i++)
                {
                    dtStepTime.Rows[i][Definition.CHART_KEY_LT_SERIES_NAME] = currentTableName;
                    dtStepTime.Rows[i][Definition.CONDITION_KEY_START_TIME] = gFastestTime;
                    dtStepTime.Rows[i][Definition.CONDITION_KEY_END_TIME] = gLatestTime;
                }

                #endregion -- 4. 시작시간 및 종료시간 동기화

                #region -- 5. 시작 시간에 Gap 추가 (각각의 Series 가 구분되는 시간 = 10초)

                slotList.Clear();

                dtStepTime = SortTable(dtStepTime, Definition.BLOB_FIELD_NAME_STEP, Definition.CONDITION_KEY_START_TIME, Definition.BLOB_FIELD_NAME_SLOT);

                DateTime startPlusTime = new DateTime(0);
                for (int i = 0; i < dtStepTime.Rows.Count; i++)
                {
                    slot = dtStepTime.Rows[i][Definition.BLOB_FIELD_NAME_SLOT].ToString();

                    if (!slotList.Contains(slot))
                    {
                        slotList.Add(slot);
                        dtStepTime.Rows[i][Definition.BLOB_FIELD_NAME_TIME_PLUS] = startPlusTime;
                    }
                    else
                    {
                        DateTime previousPlusTime = (DateTime)dtStepTime.Rows[i - 1][Definition.BLOB_FIELD_NAME_TIME_PLUS];
                        DateTime previousTempTime = (DateTime)dtStepTime.Rows[i - 1][Definition.CONDITION_KEY_END_TIME];
                        DateTime plusTickTime = new DateTime(0001, previousTempTime.Month, previousTempTime.Day, previousTempTime.Hour, previousTempTime.Minute, previousTempTime.Second);

                        dtStepTime.Rows[i][Definition.BLOB_FIELD_NAME_TIME_PLUS] = previousPlusTime.AddTicks(((plusTickTime).AddSeconds(10)).Ticks);
                    }
                }

                #endregion -- 5. 시작 시간에 Gap 추가 (각각의 Series 가 구분되는 시간 = 10초)

                #region -- 6. 차트 데이터에 시간 적용

                stepList.Clear();

                for (int i = 0; i < dtInformation.Rows.Count; i++)
                {
                    step = dtInformation.Rows[i][Definition.BLOB_FIELD_NAME_STEP].ToString();

                    string filter = string.Format("{0} = '{1}'", Definition.BLOB_FIELD_NAME_STEP, step);
                    DataRow[] sameStepDatas = dtStepTime.Select(filter);

                    if (sameStepDatas.Length > 0)
                    {
                        dtInformation.Rows[i][Definition.BLOB_FIELD_NAME_TIME_PLUS] = (DateTime)sameStepDatas[0][Definition.BLOB_FIELD_NAME_TIME_PLUS];
                    }

                    DateTime plusTime = (DateTime)dtInformation.Rows[i][Definition.BLOB_FIELD_NAME_TIME_PLUS];
                    string tableName = dtInformation.Rows[i][Definition.CHART_KEY_LT_SERIES_NAME].ToString();

                    if (_dsStep.Tables.Contains(tableName))
                    {
                        for (int j = 0; j < _dsStep.Tables[tableName].Rows.Count; j++)
                        {
                            DateTime originalTime = (DateTime)_dsStep.Tables[tableName].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT];
                            _dsStep.Tables[tableName].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = originalTime.AddTicks(plusTime.Ticks);
                        }
                    }
                }

                #endregion -- 6. 차트 데이터에 시간 적용

                #region -- 7. 차트에 Series 추가

                List<SeriesInfo> lstSeriesInfo = new List<SeriesInfo>();
                for (int i = 0; i < _dsStep.Tables.Count; i++)
                {
                    string currentSlot = _dsStep.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_SLOT].ToString();
                    string currentStep = _dsStep.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_STEP].ToString();

                    string filter = string.Format("{0} = '{1}' AND {2} = '{3}'", Definition.BLOB_FIELD_NAME_SLOT, currentSlot, Definition.BLOB_FIELD_NAME_STEP, currentStep);
                    DataRow[] sameSlotStepRow = dtStepTime.Select(filter);

                    if (sameSlotStepRow.Length > 0)
                    {
                        string seriesName = sameSlotStepRow[0][Definition.CHART_KEY_LT_SERIES_NAME].ToString();

                        SeriesInfo si = new SeriesInfo(typeof(ExtremeBFastLine), _dsStep.Tables[i], Definition.BLOB_FIELD_NAME_TIME_LOT, "Value");

                        filter = string.Format("{0} = '{1}'", Definition.CHART_KEY_LT_SERIES_NAME, _dsStep.Tables[i].TableName.Replace("'", "''"));
                        DataRow[] sameSeriesRow = dtInformation.Select(filter);

                        if (sameSeriesRow.Length > 0)
                        {
                            si.SeriesColor = (Color)sameSeriesRow[0][Definition.BLOB_FIELD_NAME_COLOR];
                        }

                        if (_dsStep.Tables[i].TableName.Equals(seriesName))
                        {
                            //새로 추가된 속성만 주면 된다.
                            si.IsBaseElapseCustomLabelAxis = true;

                            //ColorLine
                            ColorLine cl = new ColorLine();
                            cl.Value = ((DateTime)_dsStep.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_TIME_LOT]).ToOADate();
                            cl.Axis = bcht_UnitedChart.Chart.Axes.Bottom;
                            cl.Pen.Color = Color.Black;
                            cl.AllowDrag = false;

                            bcht_UnitedChart.Chart.Tools.Add(cl);
                        }

                        si = AdditionalSeriesInfo(si);
                        lstSeriesInfo.Add(si);

                        if (GetXAxisAlignedSeries != null)
                        {
                            string currentLot = _dsStep.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                            string currentRecipe = _dsStep.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                            string currentParameter = _dsStep.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();

                            for (int j = 0; j < _dsSlot.Tables.Count; j++)
                            {
                                recipe = _dsSlot.Tables[j].Rows[0][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                                parameter = _dsSlot.Tables[j].Rows[0][Definition.BLOB_FIELD_NAME_PARAM_ALIAS].ToString();
                                lot = _dsSlot.Tables[j].Rows[0][Definition.BLOB_FIELD_NAME_LOTID].ToString();
                                slot = _dsSlot.Tables[j].Rows[0][Definition.BLOB_FIELD_NAME_SLOT].ToString();

                                if (currentLot.Equals(lot) && currentRecipe.Equals(recipe) && currentParameter.Equals(parameter) && currentSlot.Equals(slot))
                                {
                                    List<string> addSeries = new List<string>();
                                    if (seriesPairList.ContainsKey(_dsSlot.Tables[j].TableName))
                                    {
                                        addSeries = seriesPairList[_dsSlot.Tables[j].TableName];
                                    }
                                    else
                                    {
                                        seriesPairList.Add(_dsSlot.Tables[j].TableName, addSeries);
                                    }

                                    addSeries.Add(si.SeriesName);
                                    break;
                                }
                            }
                        }
                    }
                }
                bcht_UnitedChart.AddSeries(lstSeriesInfo.ToArray());
                bcht_UnitedChart.XAxisLabel = BTeeChart.XAxisLabelType.TIME_ELAPSE_BY_SERIES;

                _dsSpec = _dsStep;

                #endregion -- 7. 차트에 Series 추가

                IsXAxisAligned = true;
                if (GetXAxisAlignedSeries != null)
                {
                    GetXAxisAlignedSeries(seriesPairList);
                }
            }
            catch (Exception exec)
            {
                Console.WriteLine(exec.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
            finally
            {
                MsgClose();
            }
        }

        private void Click_Normalization_Button()
        {
        }

        private void Click_History_Data_Chart_Button()
        {
            eFDC.Page.Common.Popup.RealTimeHistoryDataChartPopup RealTimeHistoryDataChartPopup = new eFDC.Page.Common.Popup.RealTimeHistoryDataChartPopup(_dsTmp.Copy());
            RealTimeHistoryDataChartPopup.ShowDialog();
        }

        private void Click_Raw_Data_Chart_Button()
        {
            if (_dsChartSeriesData != null && _dsChartSeriesData.Tables.Count > 0)
            {
                eFDC.Page.Common.Popup.RawDataPopup lawDataPopup = new eFDC.Page.Common.Popup.RawDataPopup();
                lawDataPopup.InitializePage();
                lawDataPopup.SetRawData(_dsChartSeriesData);

                lawDataPopup.ShowDialog();
            }
            else
            {
                MSGHandler.DisplayMessage(MSGType.Warning, MultiLanguageHandler.getInstance().GetMessage(Definition.MSG_KEY_NO_DATA));
            }
        }

        #endregion : Button

        private void SetSeriesDetailAnalysisInfo(bool bLottoLot, bool bSlottoSlot, bool bSteptoStep)
        {
            LOT_TO_LOT = bLottoLot;
            SLOT_TO_SLOT = bSlottoSlot;
            STEP_TO_STEP = bSteptoStep;
        }

        #region : Event

        private void bbtnl_UnitedChart_ButtonClick(string name)
        {
            try
            {
                bbtnl_UnitedChart.Focus();

                //=======================================================
                // Call After Click Event
                //=======================================================
                if (this.BeforeClickButtonList != null)
                {
                    if (this.InvokeRequired)
                    {
                        this.Invoke(new DataButtonClickEventHandler(this.BeforeClickButtonList), name);
                    }
                    else
                    {
                        this.BeforeClickButtonList(name);
                    }
                }
                //=======================================================

                // Copy Chart 는 Button Setting 을 Default로 안가고 기존 Setting 으로 가기 때문에
                // DefaultSetting 이 되기전에 따로 앞으로 if 문을 통해 빼놓음.
                // 2010.05.18 by Andrew Ko
                if (name.ToUpper() == Definition.BUTTON_KEY_CHART_COPY_CHART)
                    Click_COPY_CHART_Button();
                else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_SNAP_SHOT)
                    Click_SNAP_SHOT_Button();
                else
                {
                    DefaultButtonSetting();

                    if (name.ToUpper() == Definition.BUTTON_KEY_CHART_ZOOM_IN)
                    {
                        ClearPointMarking();
                        Click_ZOOM_IN_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_CHANGE_X_AXIS)
                    {
                        ClearPointMarking();
                        ClearUserComment();
                        Click_CHANGE_X_AXIS_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_TOOL_TIP_COMMAND)
                    {
                        ClearPointMarking();
                        ClearUserComment();
                        Click_TOOL_TIP_COMMAND_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_LEGEND_VISIBLITY)
                        Click_LEGEND_VISIBLITY_Button();
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_LEGEND_ALL_CHECK)
                        Click_LEGEND_ALL_CHECK_Button();
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_SERIES_SHIFT)
                    {
                        ClearPointMarking();
                        ClearUserComment();
                        Click_SERIES_SHIFT_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_EXCEL_EXPORT)
                        Click_EXCEL_EXPORT_Button();
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_DELETE_BLANK)
                        Click_DELETE_BLANK_Button();
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_POINT_MARKING)
                    {
                        ClearUserComment();
                        Click_POINT_MARKING_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_VARIATION)
                    {
                        ClearPointMarking();
                        ClearUserComment();
                        Click_VARIATION_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_REALTIME)
                        Click_REALTIME_Button();
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_MULTI_TOOL_TIP)
                    {
                        ClearPointMarking();
                        Click_MULTI_TOOL_TIP_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_CHANGE_SERIES_STYLE)
                    {
                        ClearPointMarking();
                        Click_CHANGE_SERIES_STYLE_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_CHANGE_LEGEND_LOCATION)
                        Click_CHANGE_LEGEND_LOCATION_Button();
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_SERIES_DETAIL_ANALYSIS)
                    {
                        ClearPointMarking();
                        ClearUserComment();
                        Click_SERIES_DETAIL_ANALYSIS_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_INITIALIZE)
                    {
                        Click_INITIALIZE_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_SERIES_GROUPING)
                    {
                        ClearPointMarking();
                        ClearUserComment();
                        Click_Series_Grouping_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_ADDITIONAL_TOOL)
                        Click_Additional_Tool_Button();
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_USER_COMMENT)
                    {
                        ClearPointMarking();
                        Click_User_Comment_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_X_AXIS_ALIGN)
                    {
                        ClearPointMarking();
                        Click_X_Axis_Align_Button();
                    }
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_NORMALIZATION)
                        Click_Normalization_Button();
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_HISTORYDATA)
                        Click_History_Data_Chart_Button();
                    else if (name.ToUpper() == Definition.BUTTON_KEY_CHART_RAW_DATA)
                        Click_Raw_Data_Chart_Button();
                }
                //=======================================================
                // Call After Click Event
                //=======================================================
                if (this.AfterClickButtonList != null)
                {
                    if (this.InvokeRequired)
                    {
                        this.Invoke(new DataButtonClickEventHandler(this.AfterClickButtonList), name);
                    }
                    else
                    {
                        this.AfterClickButtonList(name);
                    }
                }
                //=======================================================
            }
            catch (Exception exec)
            {
                MSGHandler.DisplayMessage(MSGType.Error, exec.Message);
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, exec);
            }
            finally
            {
            }
        }

        private void bcht_UnitedChart_ClickMenuOfBackground(object sender, EventArgs e, string menuName)
        {
            DefaultButtonSetting();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_ZOOM_IN))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_ZOOM_IN].ToolTip)
                    Click_ZOOM_IN_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_CHANGE_X_AXIS))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_CHANGE_X_AXIS].ToolTip)
                    Click_CHANGE_X_AXIS_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_TOOL_TIP_COMMAND))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_TOOL_TIP_COMMAND].ToolTip)
                    Click_TOOL_TIP_COMMAND_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_SNAP_SHOT))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_SNAP_SHOT].ToolTip)
                    Click_SNAP_SHOT_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_LEGEND_VISIBLITY))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_LEGEND_VISIBLITY].ToolTip)
                    Click_LEGEND_VISIBLITY_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_LEGEND_ALL_CHECK))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_LEGEND_ALL_CHECK].ToolTip)
                    Click_LEGEND_ALL_CHECK_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_SERIES_SHIFT_HORI))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_SERIES_SHIFT_HORI].ToolTip)
                    Click_SERIES_SHIFT_HORI_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_SERIES_SHIFT_VERT))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_SERIES_SHIFT_VERT].ToolTip)
                    Click_SERIES_SHIFT_VERT_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_CLEAR_SHIFT))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_CLEAR_SHIFT].ToolTip)
                    Click_CLEAR_SHIFT_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_SAME_START_POINT))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_SAME_START_POINT].ToolTip)
                    Click_SAME_START_POINT_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_EXCEL_EXPORT))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_EXCEL_EXPORT].ToolTip)
                    Click_EXCEL_EXPORT_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_DELETE_BLANK))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_DELETE_BLANK].ToolTip)
                    Click_DELETE_BLANK_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_POINT_MARKING))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_POINT_MARKING].ToolTip)
                    Click_POINT_MARKING_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_VARIATION))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_VARIATION].ToolTip)
                    Click_VARIATION_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_REALTIME))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_REALTIME].ToolTip)
                    Click_REALTIME_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_MULTI_TOOL_TIP))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_MULTI_TOOL_TIP].ToolTip)
                    Click_MULTI_TOOL_TIP_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_COPY_CHART))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_COPY_CHART].ToolTip)
                    Click_COPY_CHART_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_CHANGE_SERIES_STYLE))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_CHANGE_SERIES_STYLE].ToolTip)
                    Click_CHANGE_SERIES_STYLE_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_CHANGE_LEGEND_LOCATION))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_CHANGE_LEGEND_LOCATION].ToolTip)
                    Click_CHANGE_LEGEND_LOCATION_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_INITIALIZE))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_INITIALIZE].ToolTip)
                    Click_INITIALIZE_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_LOT_TO_LOT))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_LOT_TO_LOT].ToolTip)
                    Click_LOT_TO_LOT_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT].ToolTip)
                    Click_SLOT_TO_SLOT_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_STEP_TO_STEP].ToolTip)
                    Click_STEP_TO_STEP_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_SERIES_GROUPING))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_SERIES_GROUPING].ToolTip)
                    Click_Series_Grouping_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_EVENT_DISPLAY))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_EVENT_DISPLAY].ToolTip)
                    Click_Event_Display_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_X_AXIS_ALIGN))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_X_AXIS_ALIGN].ToolTip)
                    Click_X_Axis_Align_Button();

            if (bbtnl_UnitedChart.Items.Contains(Definition.BUTTON_KEY_CHART_RAW_DATA))
                if (menuName == bbtnl_UnitedChart.Items[Definition.BUTTON_KEY_CHART_RAW_DATA].ToolTip)
                    Click_Raw_Data_Chart_Button();
        }

        private void bcht_UnitedChart_ClickMenuOfSeries(object sender, EventArgs e, string menuName)
        {
            if (GetSeriesInfo != null)
            {
                if (bcht_UnitedChart.XAxisLabel == BTeeChart.XAxisLabelType.LABEL)
                {
                    List<Series> seriesList = this.bcht_UnitedChart.GetAllSeries();
                    foreach (Series series in seriesList)
                    {
                        //if (_seriesTemp.Title.Substring(0, series.Title.Length) == series.Title)
                        if (_seriesTemp.Title == series.Title)
                        {
                            GetSeriesInfo(_dsSpec, series, _index, menuName);
                            return;
                        }
                    }
                }

                GetSeriesInfo(_dsSpec, _seriesTemp, _index, menuName);
            }
        }

        public void AddCustomContextMenuForSeries(SeriesInfo s, string menuItem)
        {
            AddCustomContextMenuForSeries(s.SeriesName, new string[] { menuItem });
        }

        public void AddCustomContextMenuForSeries(SeriesInfo s, params string[] menuItem)
        {
            AddCustomContextMenuForSeries(s.SeriesName, menuItem);
        }

        public void AddCustomContextMenuForSeries(Steema.TeeChart.Styles.Series s, string menuItem)
        {
            AddCustomContextMenuForSeries(s.Title, new string[] { menuItem });
        }

        public void AddCustomContextMenuForSeries(Steema.TeeChart.Styles.Series s, params string[] menuItem)
        {
            AddCustomContextMenuForSeries(s.Title, menuItem);
        }

        private void AddCustomContextMenuForSeries(string seriesName, params string[] menuItem)
        {
            List<string> list = null;

            if (_listCustomContextMenuForSeries.ContainsKey(seriesName))
            {
                list = _listCustomContextMenuForSeries[seriesName];

                for (int i = 0; i < menuItem.Length; i++)
                {
                    if (!list.Contains(menuItem[i]))
                        list.Add(menuItem[i]);
                }

                _listCustomContextMenuForSeries[seriesName] = list;
            }
            else
            {
                list = new List<string>();
                list.AddRange(menuItem);

                _listCustomContextMenuForSeries.Add(seriesName, list);
            }
        }

        private void bcht_UnitedChart_ClickSeries(object sender, Steema.TeeChart.Styles.Series s, int valueIndex, MouseEventArgs e)
        {
            _seriesTemp = s;
            _index = valueIndex;

            if (e.Button.Equals(MouseButtons.Right))
            {
                if (_isAddCommentLineSelect)
                {
                    eFDC.Page.Common.Popup.ChartCommentPopup cmtPopup = new eFDC.Page.Common.Popup.ChartCommentPopup(bcht_UnitedChart, s, valueIndex, sessionData, EditType.CREATE);
                    cmtPopup.URL = URL;

                    if (cmtPopup.ShowDialog() == DialogResult.OK)
                    {
                        SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(s);
                        DataTable dt = si.SeriesData;

                        LinkedList llstData = new LinkedList();
                        ArrayList alModuleIdList = new ArrayList();

                        string sModuleId = dt.Rows[0][Definition.BLOB_FIELD_NAME_MODULE_ID].ToString();

                        alModuleIdList.Add(sModuleId);
                        llstData.Add(Definition.CONDITION_KEY_MODULE_ID_LIST, alModuleIdList);

                        DataSet dsModuleAlias = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetEqpAliasByModules(llstData.GetSerialData());

                        string sEqpAlias = dt.Rows[0][Definition.BLOB_FIELD_NAME_EQP_ID].ToString();
                        string sModuleAlias = sModuleId;
                        if (dsModuleAlias != null && DSUtil.CheckRowCount(dsModuleAlias))
                        {
                            DataRow[] drSelectedEqp = dsModuleAlias.Tables[0].Select(string.Format("MODULE_ID = '{0}'", sModuleId));
                            if (drSelectedEqp.Length == 1)
                            {
                                sEqpAlias = drSelectedEqp[0]["EQP_ALIAS"].ToString();
                                sModuleAlias = drSelectedEqp[0]["MODULE_ALIAS"].ToString();
                            }
                        }

                        LinkedList llToolTip = new LinkedList();
                        llToolTip.Add("EQP_ALIAS", sEqpAlias);
                        llToolTip.Add("MODULE_ALIAS", sModuleAlias);
                        llToolTip.Add("EVENT_NAME", cmtPopup.TitleText);
                        llToolTip.Add("TIME", cmtPopup.SaveDtts.ToString(Definition.DATETIME_FORMAT_MS));
                        llToolTip.Add("COMMENT", cmtPopup.ContentsText);

                        double dMinAxes = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                        double dMaxAxes = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                        double dAxesSize = dMaxAxes - dMinAxes;

                        string lineKey = dt.Rows[0][Definition.BLOB_FIELD_NAME_EQP_ID].ToString() + " " + cmtPopup.EventDtts.ToString(Definition.DATETIME_FORMAT_MS);

                        DrawEventline(llToolTip, cmtPopup.EventDtts, Color.Red, lineKey, dMinAxes, dMaxAxes, dAxesSize);
                    }

                    bcht_UnitedChart.Chart.Tools.Remove(_cursorToolForAddCommentLine);
                    _isAddCommentLineSelect = false;
                }
                else
                {
                    if (_listCustomContextMenuForSeries.ContainsKey(s.Title))
                    {
                        List<string> items = _listCustomContextMenuForSeries[s.Title];

                        ContextMenuStrip contextMenu = new ContextMenuStrip();

                        foreach (string item in items)
                        {
                            ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
                            toolStripMenuItem.Name = s.Title;
                            toolStripMenuItem.Text = item;
                            toolStripMenuItem.Click += new EventHandler(toolStripMenuItem_Click);

                            contextMenu.Items.Add(toolStripMenuItem);
                        }

                        contextMenu.Size = contextMenu.PreferredSize;
                        contextMenu.Show(s.Chart.Parent.GetControl(), e.X, e.Y);

                        //FDC에서 Chart에 추가하는 CustomContextMenu와 BTChart의 ContextMenu의 기능 충돌을 방지하기 위해
                        //CustomContextMenu가 있을 경우 BTChart의 ContextMenu를 Clear하고
                        //CustomContextMenu가 Close될때 다시 BTChart의 ContextMenu를 셋팅하도록 함.
                        if (_lstSeriesContextMenu.Count > 0)
                        {
                            bcht_UnitedChart.ClearAllSeriesMenu();
                            contextMenu.Closed += new ToolStripDropDownClosedEventHandler(customContextMenu_Closed);
                        }
                    }
                }
            }

            // [Display PropertyPane for Chart Tooltip]
            // Property 띄워 달라는 event 던진다
            try
            {
                if (MoreInformation != null)
                {
                    BISTel.PeakPerformance.Client.CommonLibrary.Property.CustomVirtualClass cvp = bcht_UnitedChart.GetCustomPropertyOfToolTip(s, valueIndex);
                    BISTel.PeakPerformance.Client.CommonLibrary.EventArguments.MoreInformationEventArgs mifea
                        = new BISTel.PeakPerformance.Client.CommonLibrary.EventArguments.MoreInformationEventArgs(EESConstants.InformationType.Data, "Chart ToolTip", cvp);

                    MoreInformation(this, mifea);
                }
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { "BTChartUC MoreInformation", ex.Message, ex.StackTrace });
            }

            //[Display Configurable Tooltip Property]
            if (ConfigurableTooltip != null && _dtConfigurableTable != null && _lstConfigurableColumn != null && _lstConfigurableColumn.Count > 0)
            {
                try
                {
                    SeriesInfo siSelectedSeries = bcht_UnitedChart.GetSeriesInfo(s);
                    DataTable dtSelectedSeries = siSelectedSeries.SeriesData;

                    DataRow drSelectedSereis = dtSelectedSeries.Rows[valueIndex];

                    string filter = string.Empty;
                    if (!_dtConfigurableTable.Columns.Contains(Definition.CONTEXT_TYPE_START_DTTS) && !_dtConfigurableTable.Columns.Contains(Definition.CONTEXT_TYPE_END_DTTS) && _dtConfigurableTable.Columns.Contains(Definition.CONTEXT_TYPE_EVENT_DTTS))
                    {
                        filter = string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND ({6} >= '{7}' OR {6} >= '#{7}#')",
                                 Definition.CONTEXT_TYPE_MODULE_ID, drSelectedSereis[Definition.BLOB_FIELD_NAME_MODULE_ID],
                                 Definition.CONTEXT_TYPE_LOT_ID, drSelectedSereis[Definition.BLOB_FIELD_NAME_LOTID],
                                 Definition.CONTEXT_TYPE_RECIPE_ID, drSelectedSereis[Definition.BLOB_FIELD_NAME_RECIPE],
                                 Definition.CONTEXT_TYPE_EVENT_DTTS, drSelectedSereis[Definition.BLOB_FIELD_NAME_TIME]);
                    }
                    else
                    {
                        filter = string.Format("{0} = '{1}' AND {2} = '{3}' AND {4} = '{5}' AND (({6} <= '{7}' AND {8} >= '{9}') OR ({10} <= '{11}' AND {12} >= '{13}') OR ({6} <= '#{7}#' AND {8} >= '#{9}#') OR ({10} <= '#{11}#' AND {12} >= '#{13}#'))",
                                 Definition.CONTEXT_TYPE_MODULE_ID, drSelectedSereis[Definition.BLOB_FIELD_NAME_MODULE_ID],
                                 Definition.CONTEXT_TYPE_LOT_ID, drSelectedSereis[Definition.BLOB_FIELD_NAME_LOTID],
                                 Definition.CONTEXT_TYPE_RECIPE_ID, drSelectedSereis[Definition.BLOB_FIELD_NAME_RECIPE],
                                 Definition.CONTEXT_TYPE_START_DTTS, drSelectedSereis[Definition.BLOB_FIELD_NAME_TIME],
                                 Definition.CONTEXT_TYPE_END_DTTS, drSelectedSereis[Definition.BLOB_FIELD_NAME_TIME],
                                 Definition.CONTEXT_TYPE_START_DTTS, ((DateTime)drSelectedSereis[Definition.BLOB_FIELD_NAME_TIME]).AddSeconds(1),
                                 Definition.CONTEXT_TYPE_END_DTTS, drSelectedSereis[Definition.BLOB_FIELD_NAME_TIME]);
                    }

                    DataRow[] drConfigData = _dtConfigurableTable.Select(filter);

                    BISTel.PeakPerformance.Client.CommonLibrary.Property.CustomVirtualClass cvcConfigToolTip = Get_Chart().GetCustomPropertyOfToolTip(s, valueIndex);

                    if (drConfigData != null && drConfigData.Length > 0)
                    {
                        List<BISTel.PeakPerformance.Client.CommonLibrary.Property.VirtualProperty> vpConfigToolTip = new List<PeakPerformance.Client.CommonLibrary.Property.VirtualProperty>();

                        IEnumerator cvcConfigToolTipList = cvcConfigToolTip.GetEnumerator();
                        bool isExistConfigToolTip = false;

                        foreach (KeyValuePair<string, string> kvp in _lstConfigurableColumn)
                        {
                            cvcConfigToolTipList.Reset();
                            isExistConfigToolTip = false;

                            while (cvcConfigToolTipList.MoveNext())
                            {
                                if (((PeakPerformance.Client.CommonLibrary.Property.VirtualProperty)cvcConfigToolTipList.Current).Name.Equals(kvp.Value))
                                {
                                    isExistConfigToolTip = true;
                                    break;
                                }
                            }

                            if (isExistConfigToolTip)
                            {
                                continue;
                            }
                            else
                            {
                                if (_dtConfigurableTable.Columns.Contains(kvp.Key))
                                {
                                    vpConfigToolTip.Add(new PeakPerformance.Client.CommonLibrary.Property.VirtualProperty(kvp.Value, drConfigData[0][kvp.Key], true, true));
                                }
                                else if (_dtConfigurableTable.Columns.Contains(kvp.Value))
                                {
                                    vpConfigToolTip.Add(new PeakPerformance.Client.CommonLibrary.Property.VirtualProperty(kvp.Value, drConfigData[0][kvp.Value], true, true));
                                }
                                else
                                {
                                    vpConfigToolTip.Add(new PeakPerformance.Client.CommonLibrary.Property.VirtualProperty(kvp.Value, "", true, false));
                                }
                            }
                        }

                        cvcConfigToolTip.AddRange(vpConfigToolTip);
                    }

                    PeakPerformance.Client.CommonLibrary.EventArguments.MoreInformationEventArgs configListInfo
                        = new PeakPerformance.Client.CommonLibrary.EventArguments.MoreInformationEventArgs(EESConstants.InformationType.Data, "Chart ToolTip", cvcConfigToolTip);

                    ConfigurableTooltip(this, configListInfo);
                }
                catch (Exception ex)
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { "BTChartUC ConfigurableTooltip", ex.Message, ex.StackTrace });
                }
            }
        }

        private void customContextMenu_Closed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            if (_lstSeriesContextMenu.Count > 0)
            {
                foreach (string contextMenu in _lstSeriesContextMenu)
                {
                    if(contextMenu.Equals(ADD_COMMENT))
                    {
                        bcht_UnitedChart.AddMenuOfSeries(BTeeChart.ChartMenuItem.ADD_COMMENT_TO_TOOLTIP, ADD_COMMENT);                        
                    }
                    else
                    {
                        bcht_UnitedChart.AddMenuOfSeries(contextMenu);
                    }
                }

                bcht_UnitedChart.AddMenuItemComplete();
            }            
        }

        public void SetConfigurableTableData(DataSet dsConfigurableTable, Dictionary<string, string> addedColumnList)
        {
            SetConfigurableTableData(dsConfigurableTable.Tables[0], addedColumnList);
        }

        public void SetConfigurableTableData(DataTable dtConfigurableTable, Dictionary<string, string> addedColumnList)
        {
            _dtConfigurableTable = dtConfigurableTable;
            _lstConfigurableColumn = addedColumnList;
        }

        private void toolStripMenuItem_Click(object sender, EventArgs e)
        {
            Series s = GetSeriesByName(((ToolStripMenuItem)sender).Name);
            SeriesInfo si = bcht_UnitedChart.GetSeriesInfo(s);

            if(((ToolStripMenuItem)sender).Text.Equals(ADD_COMMENT))
            {
                ChartToolStripMenuItem item = new ChartToolStripMenuItem();
                item.ChartMenuItem = BTeeChart.ChartMenuItem.ADD_COMMENT_TO_TOOLTIP;

                bcht_UnitedChart.ActiveChartSeriesGroup.ClickMenuDefautProcess(item, e);
            }
            else
            {
                if (GetSeriesInfo != null)
                {
                    GetSeriesInfo(si.SeriesData.DataSet, s, _index, ((ToolStripMenuItem)sender).Text);
                }
            }          
        }


        private void DefaultButtonSetting()
        {
            bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.DEFAULT;
            //bcht_UnitedChart.IsMultiToolTip = false;
        }

        #endregion : Event

        #region -- 안씀

        //private void bcht_UnitedChart_DoubleClick(object sender, EventArgs e)
        //{
        //    bcht_UnitedChart.Show();
        //}

        #endregion -- 안씀

        public Hashtable GetSpecSeriesData(Hashtable htSpecData)
        {
            string sSettlingTime = "";

            if (htSpecData[Definition.COL_HEADER_KEY_SETTING_TIME] != null)
                sSettlingTime = htSpecData[Definition.COL_HEADER_KEY_SETTING_TIME].ToString();

            string sActivationTime = "";
            if (htSpecData[Definition.COL_HEADER_KEY_ACTIVATION_TIME] != null)
                sActivationTime = htSpecData[Definition.COL_HEADER_KEY_ACTIVATION_TIME].ToString();

            string sTarget = htSpecData[Definition.COL_HEADER_KEY_TARGET].ToString();
            string sLHL = htSpecData[Definition.COL_HEADER_KEY_LHL].ToString();
            string sLSL = htSpecData[Definition.COL_HEADER_KEY_LSL].ToString();
            string sLCL = htSpecData[Definition.COL_HEADER_KEY_LCL].ToString();
            string sUCL = htSpecData[Definition.COL_HEADER_KEY_UCL].ToString();
            string sUSL = htSpecData[Definition.COL_HEADER_KEY_USL].ToString();
            string sUHL = htSpecData[Definition.COL_HEADER_KEY_UHL].ToString();

            double upperValue = bcht_UnitedChart.Chart.Axes.Left.Maximum;
            if (bcht_UnitedChart.Chart.Axes.Right.Maximum > upperValue)
            {
                upperValue = bcht_UnitedChart.Chart.Axes.Right.Maximum;
            }

            double lowerValue = bcht_UnitedChart.Chart.Axes.Left.Minimum;
            if (bcht_UnitedChart.Chart.Axes.Right.Minimum < lowerValue)
            {
                lowerValue = bcht_UnitedChart.Chart.Axes.Right.Minimum;
            }

            if ((sLHL.Length > 0 || sUHL.Length > 0))
            {
                if (sUHL.Length == 0)
                    sUHL = upperValue.ToString();

                if (sLHL.Length == 0)
                    sLHL = lowerValue.ToString();
            }

            if (sLSL.Length > 0 || sUSL.Length > 0)
            {
                if (sUSL.Length == 0)
                    sUSL = !string.IsNullOrEmpty(sUHL) ? sUHL : upperValue.ToString();

                if (sLSL.Length == 0)
                    sLSL = !string.IsNullOrEmpty(sLHL) ? sLHL : lowerValue.ToString();
            }

            if (sLCL.Length > 0 || sUCL.Length > 0)
            {
                if (sUCL.Length == 0)
                    sUCL = !string.IsNullOrEmpty(sUSL) ? sUSL : !string.IsNullOrEmpty(sUHL) ? sUHL : upperValue.ToString();

                if (sLCL.Length == 0)
                    sLCL = !string.IsNullOrEmpty(sLSL) ? sLSL : !string.IsNullOrEmpty(sLHL) ? sUHL : lowerValue.ToString();
            }

            htSpecData.Clear();
            htSpecData.Add(Definition.COL_HEADER_KEY_SETTING_TIME, sSettlingTime);
            htSpecData.Add(Definition.COL_HEADER_KEY_ACTIVATION_TIME, sActivationTime);
            htSpecData.Add(Definition.COL_HEADER_KEY_TARGET, sTarget);
            htSpecData.Add(Definition.COL_HEADER_KEY_LHL, sLHL);
            htSpecData.Add(Definition.COL_HEADER_KEY_LSL, sLSL);
            htSpecData.Add(Definition.COL_HEADER_KEY_LCL, sLCL);
            htSpecData.Add(Definition.COL_HEADER_KEY_UCL, sUCL);
            htSpecData.Add(Definition.COL_HEADER_KEY_USL, sUSL);
            htSpecData.Add(Definition.COL_HEADER_KEY_UHL, sUHL);

            return htSpecData;
        }

        public void SetStartSettlingTime(double value)
        {
            _startSettlingLine.Value = value;
            StartSettlingLine_EndDragLine(this);
        }

        public void SetEndSettlingTime(double value)
        {
            _endSettlingLine.Value = value;
            EndSettlingLine_EndDragLine(this);
        }

        public double GetCurrentStartSettlingValue()
        {
            return _startSettlingLine.Value;
        }

        public double GetCurrentEndSettlingValue()
        {
            return _endSettlingLine.Value;
        }

        public void ClearSpecOrderToSeries()
        {
            _specOrderToSeriesList.Clear();
        }

        public void SetSpecShape(string specOrder, string sStartSettlingTime, string sEndSettlingTime, string UHL, string USL, string UCL, string LCL, string LSL, string LHL)
        {
            bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = true;

            double startSettlingTime = double.Parse(sStartSettlingTime);
            double endSettlingTime = double.Parse(sEndSettlingTime);

            bool isXAxesDateTime = true;
            if (this._sXFieldNameTmp.Equals(ChartFDType.COUNT.ToString()))
            {
                isXAxesDateTime = false;
            }

            if (UCL != "" && LCL != "")
            {
                double low = double.Parse(LCL);
                double high = double.Parse(UCL);

                _cSpecShape = new Shape();
                _cSpecShape.Title = string.Format("Spec_{0}_{1}", SpecLimit.ControlLimit, specOrder);
                _cSpecShape.Style = ShapeStyles.Rectangle;
                _cSpecShape.X0 = startSettlingTime;
                _cSpecShape.Y0 = low;
                _cSpecShape.X1 = endSettlingTime;
                _cSpecShape.Y1 = high;
                _cSpecShape.Color = Color.Green;
                _cSpecShape.ShowInLegend = false;
                _cSpecShape.XValues.DateTime = isXAxesDateTime;
                _cSpecShape.Pen.Color = Color.Green;

                Series shapeSeries = bcht_UnitedChart.Chart.Series.Add(_cSpecShape);
                bcht_UnitedChart.Chart.Series.MoveTo(shapeSeries, 0);

                _specOrderToSeriesList.Add(new SpecOrderToSeries(specOrder, _cSpecShape.Title));
            }
            else if (UCL == "" && LCL != "")
            {
                double low = double.Parse(LCL);

                _cSpecShape = new Shape();
                _cSpecShape.Title = string.Format("Spec_{0}_{1}", SpecLimit.ControlLimit, specOrder);
                _cSpecShape.Style = ShapeStyles.Rectangle;
                _cSpecShape.X0 = startSettlingTime;
                _cSpecShape.Y0 = low;
                _cSpecShape.X1 = endSettlingTime;
                _cSpecShape.Y1 = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                _cSpecShape.Color = Color.Green;
                _cSpecShape.ShowInLegend = false;
                _cSpecShape.XValues.DateTime = isXAxesDateTime;
                _cSpecShape.Pen.Color = Color.Green;

                Series shapeSeries = bcht_UnitedChart.Chart.Series.Add(_cSpecShape);
                bcht_UnitedChart.Chart.Series.MoveTo(shapeSeries, 0);

                _specOrderToSeriesList.Add(new SpecOrderToSeries(specOrder, _cSpecShape.Title));
            }
            else if (LCL == "" && UCL != "")
            {
                double high = double.Parse(UCL);

                _cSpecShape = new Shape();
                _cSpecShape.Title = string.Format("Spec_{0}_{1}", SpecLimit.ControlLimit, specOrder);
                _cSpecShape.Style = ShapeStyles.Rectangle;
                _cSpecShape.X0 = startSettlingTime;
                _cSpecShape.Y0 = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                _cSpecShape.X1 = endSettlingTime;
                _cSpecShape.Y1 = high;
                _cSpecShape.Color = Color.Green;
                _cSpecShape.ShowInLegend = false;
                _cSpecShape.XValues.DateTime = isXAxesDateTime;
                _cSpecShape.Pen.Color = Color.Green;

                Series shapeSeries = bcht_UnitedChart.Chart.Series.Add(_cSpecShape);
                bcht_UnitedChart.Chart.Series.MoveTo(shapeSeries, 0);

                _specOrderToSeriesList.Add(new SpecOrderToSeries(specOrder, _cSpecShape.Title));
            }

            if (USL != "" && LSL != "")
            {
                double low = double.Parse(LSL);
                double high = double.Parse(USL);

                _sSpecShape = new Shape();
                _sSpecShape.Title = string.Format("Spec_{0}_{1}", SpecLimit.SpecLimit, specOrder);
                _sSpecShape.Style = ShapeStyles.Rectangle;
                _sSpecShape.X0 = startSettlingTime;
                _sSpecShape.Y0 = low;
                _sSpecShape.X1 = endSettlingTime;
                _sSpecShape.Y1 = high;
                _sSpecShape.Color = Color.Yellow;
                _sSpecShape.ShowInLegend = false;
                _sSpecShape.XValues.DateTime = isXAxesDateTime;
                _sSpecShape.Pen.Color = Color.Yellow;

                Series shapeSeries = bcht_UnitedChart.Chart.Series.Add(_sSpecShape);
                bcht_UnitedChart.Chart.Series.MoveTo(shapeSeries, 0);

                _specOrderToSeriesList.Add(new SpecOrderToSeries(specOrder, _sSpecShape.Title));
            }
            else if (USL == "" && LSL != "")
            {
                double low = double.Parse(LSL);

                _sSpecShape = new Shape();
                _sSpecShape.Title = string.Format("Spec_{0}_{1}", SpecLimit.SpecLimit, specOrder);
                _sSpecShape.Style = ShapeStyles.Rectangle;
                _sSpecShape.X0 = startSettlingTime;
                _sSpecShape.Y0 = low;
                _sSpecShape.X1 = endSettlingTime;
                _sSpecShape.Y1 = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                _sSpecShape.Color = Color.Yellow;
                _sSpecShape.ShowInLegend = false;
                _sSpecShape.XValues.DateTime = isXAxesDateTime;
                _sSpecShape.Pen.Color = Color.Yellow;

                Series shapeSeries = bcht_UnitedChart.Chart.Series.Add(_sSpecShape);
                bcht_UnitedChart.Chart.Series.MoveTo(shapeSeries, 0);

                _specOrderToSeriesList.Add(new SpecOrderToSeries(specOrder, _sSpecShape.Title));
            }
            else if (LSL == "" && USL != "")
            {
                double high = double.Parse(USL);

                _sSpecShape = new Shape();
                _sSpecShape.Title = string.Format("Spec_{0}_{1}", SpecLimit.SpecLimit, specOrder);
                _sSpecShape.Style = ShapeStyles.Rectangle;
                _sSpecShape.X0 = startSettlingTime;
                _sSpecShape.Y0 = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                _sSpecShape.X1 = endSettlingTime;
                _sSpecShape.Y1 = high;
                _sSpecShape.Color = Color.Yellow;
                _sSpecShape.ShowInLegend = false;
                _sSpecShape.XValues.DateTime = isXAxesDateTime;
                _sSpecShape.Pen.Color = Color.Yellow;

                Series shapeSeries = bcht_UnitedChart.Chart.Series.Add(_sSpecShape);
                bcht_UnitedChart.Chart.Series.MoveTo(shapeSeries, 0);

                _specOrderToSeriesList.Add(new SpecOrderToSeries(specOrder, _sSpecShape.Title));
            }

            if (UHL != "" && LHL != "")
            {
                double low = double.Parse(LHL);
                double high = double.Parse(UHL);

                _hSpecShape = new Shape();
                _hSpecShape.Title = string.Format("Spec_{0}_{1}", SpecLimit.HardLimit, specOrder);
                _hSpecShape.Style = ShapeStyles.Rectangle;
                _hSpecShape.X0 = startSettlingTime;
                _hSpecShape.Y0 = low;
                _hSpecShape.X1 = endSettlingTime;
                _hSpecShape.Y1 = high;
                _hSpecShape.Color = Color.Red;
                _hSpecShape.ShowInLegend = false;
                _hSpecShape.XValues.DateTime = isXAxesDateTime;
                _hSpecShape.Pen.Color = Color.Red;

                Series shapeSeries = bcht_UnitedChart.Chart.Series.Add(_hSpecShape);
                bcht_UnitedChart.Chart.Series.MoveTo(shapeSeries, 0);

                _specOrderToSeriesList.Add(new SpecOrderToSeries(specOrder, _hSpecShape.Title));
            }
            else if (UHL == "" && LHL != "")
            {
                double low = double.Parse(LHL);

                _hSpecShape = new Shape();
                _hSpecShape.Title = string.Format("Spec_{0}_{1}", SpecLimit.HardLimit, specOrder);
                _hSpecShape.Style = ShapeStyles.Rectangle;
                _hSpecShape.X0 = startSettlingTime;
                _hSpecShape.Y0 = low;
                _hSpecShape.X1 = endSettlingTime;
                _hSpecShape.Y1 = bcht_UnitedChart.Chart.Axes.Left.Maximum;
                _hSpecShape.Color = Color.Red;
                _hSpecShape.ShowInLegend = false;
                _hSpecShape.XValues.DateTime = isXAxesDateTime;
                _hSpecShape.Pen.Color = Color.Red;

                Series shapeSeries = bcht_UnitedChart.Chart.Series.Add(_hSpecShape);
                bcht_UnitedChart.Chart.Series.MoveTo(shapeSeries, 0);

                _specOrderToSeriesList.Add(new SpecOrderToSeries(specOrder, _hSpecShape.Title));
            }
            else if (LHL == "" && UHL != "")
            {
                double high = double.Parse(UHL);

                _hSpecShape = new Shape();
                _hSpecShape.Title = string.Format("Spec_{0}_{1}", SpecLimit.HardLimit, specOrder);
                _hSpecShape.Style = ShapeStyles.Rectangle;
                _hSpecShape.X0 = startSettlingTime;
                _hSpecShape.Y0 = bcht_UnitedChart.Chart.Axes.Left.Minimum;
                _hSpecShape.X1 = endSettlingTime;
                _hSpecShape.Y1 = high;
                _hSpecShape.Color = Color.Red;
                _hSpecShape.ShowInLegend = false;
                _hSpecShape.XValues.DateTime = isXAxesDateTime;
                _hSpecShape.Pen.Color = Color.Red;

                Series shapeSeries = bcht_UnitedChart.Chart.Series.Add(_hSpecShape);
                bcht_UnitedChart.Chart.Series.MoveTo(shapeSeries, 0);

                _specOrderToSeriesList.Add(new SpecOrderToSeries(specOrder, _hSpecShape.Title));
            }
        }

        public void SetSpecLine(string sStartSettlingTime, string sEndSettlingTime, string UHL, string USL, string UCL, string LCL, string LSL, string LHL)
        {
            bcht_UnitedChart.IsUseAutomaticAxisOfTeeChart = true;

            double startSettlingTime = double.Parse(sStartSettlingTime);
            double endSettlingTime = double.Parse(sEndSettlingTime);

            if (UCL != "" && LCL != "")
            {
                double low = double.Parse(LCL);
                double high = double.Parse(UCL);

                _cHighLine = bcht_UnitedChart.AddColorLineOfHori(high, Color.Green);
                _cHighLine.AllowDrag = true;
                _cHighLine.NoLimitDrag = true;
                _cHighLine.EndDragLine -= new ColorLineToolOnDragEventHandler(cHighLine_EndDragLine);
                _cHighLine.EndDragLine += new ColorLineToolOnDragEventHandler(cHighLine_EndDragLine);

                _cLowLine = bcht_UnitedChart.AddColorLineOfHori(low, Color.Green);
                _cLowLine.AllowDrag = true;
                _cLowLine.NoLimitDrag = true;
                _cLowLine.EndDragLine -= new ColorLineToolOnDragEventHandler(cLowLine_EndDragLine);
                _cLowLine.EndDragLine += new ColorLineToolOnDragEventHandler(cLowLine_EndDragLine);
            }
            else if (UCL == "" && LCL != "")
            {
                double low = double.Parse(LCL);

                _cLowLine = bcht_UnitedChart.AddColorLineOfHori(low, Color.Green);
                _cLowLine.AllowDrag = true;
                _cLowLine.NoLimitDrag = true;
                _cLowLine.EndDragLine -= new ColorLineToolOnDragEventHandler(cLowLine_EndDragLine);
                _cLowLine.EndDragLine += new ColorLineToolOnDragEventHandler(cLowLine_EndDragLine);
            }
            else if (LCL == "" && UCL != "")
            {
                double high = double.Parse(UCL);

                _cHighLine = bcht_UnitedChart.AddColorLineOfHori(high, Color.Green);
                _cHighLine.AllowDrag = true;
                _cHighLine.NoLimitDrag = true;
                _cHighLine.EndDragLine -= new ColorLineToolOnDragEventHandler(cHighLine_EndDragLine);
                _cHighLine.EndDragLine += new ColorLineToolOnDragEventHandler(cHighLine_EndDragLine);
            }

            if (USL != "" && LSL != "")
            {
                double low = double.Parse(LSL);
                double high = double.Parse(USL);

                _sHighLine = bcht_UnitedChart.AddColorLineOfHori(high, Color.Yellow);
                _sHighLine.AllowDrag = true;
                _sHighLine.NoLimitDrag = true;
                _sHighLine.EndDragLine -= new ColorLineToolOnDragEventHandler(sHighLine_EndDragLine);
                _sHighLine.EndDragLine += new ColorLineToolOnDragEventHandler(sHighLine_EndDragLine);

                _sLowLine = bcht_UnitedChart.AddColorLineOfHori(low, Color.Yellow);
                _sLowLine.AllowDrag = true;
                _sLowLine.NoLimitDrag = true;
                _sLowLine.EndDragLine -= new ColorLineToolOnDragEventHandler(sLowLine_EndDragLine);
                _sLowLine.EndDragLine += new ColorLineToolOnDragEventHandler(sLowLine_EndDragLine);
            }
            else if (USL == "" && LSL != "")
            {
                double low = double.Parse(LSL);

                _sLowLine = bcht_UnitedChart.AddColorLineOfHori(low, Color.Yellow);
                _sLowLine.AllowDrag = true;
                _sLowLine.NoLimitDrag = true;
                _sLowLine.EndDragLine -= new ColorLineToolOnDragEventHandler(sLowLine_EndDragLine);
                _sLowLine.EndDragLine += new ColorLineToolOnDragEventHandler(sLowLine_EndDragLine);
            }
            else if (LSL == "" && USL != "")
            {
                double high = double.Parse(USL);

                _sHighLine = bcht_UnitedChart.AddColorLineOfHori(high, Color.Yellow);
                _sHighLine.AllowDrag = true;
                _sHighLine.NoLimitDrag = true;
                _sHighLine.EndDragLine -= new ColorLineToolOnDragEventHandler(sHighLine_EndDragLine);
                _sHighLine.EndDragLine += new ColorLineToolOnDragEventHandler(sHighLine_EndDragLine);
            }

            if (UHL != "" && LHL != "")
            {
                double low = double.Parse(LHL);
                double high = double.Parse(UHL);

                _hHighLine = bcht_UnitedChart.AddColorLineOfHori(high, Color.Red);
                _hHighLine.AllowDrag = true;
                _hHighLine.NoLimitDrag = true;
                _hHighLine.EndDragLine -= new ColorLineToolOnDragEventHandler(hHighLine_EndDragLine);
                _hHighLine.EndDragLine += new ColorLineToolOnDragEventHandler(hHighLine_EndDragLine);

                _hLowLine = bcht_UnitedChart.AddColorLineOfHori(low, Color.Red);
                _hLowLine.AllowDrag = true;
                _hLowLine.NoLimitDrag = true;
                _hLowLine.EndDragLine -= new ColorLineToolOnDragEventHandler(hLowLine_EndDragLine);
                _hLowLine.EndDragLine += new ColorLineToolOnDragEventHandler(hLowLine_EndDragLine);
            }
            else if (UHL == "" && LHL != "")
            {
                double low = double.Parse(LHL);

                _hLowLine = bcht_UnitedChart.AddColorLineOfHori(low, Color.Red);
                _hLowLine.AllowDrag = true;
                _hLowLine.NoLimitDrag = true;
                _hLowLine.EndDragLine -= new ColorLineToolOnDragEventHandler(hLowLine_EndDragLine);
                _hLowLine.EndDragLine += new ColorLineToolOnDragEventHandler(hLowLine_EndDragLine);
            }
            else if (LHL == "" && UHL != "")
            {
                double high = double.Parse(UHL);

                _hHighLine = bcht_UnitedChart.AddColorLineOfHori(high, Color.Red);
                _hHighLine.AllowDrag = true;
                _hHighLine.NoLimitDrag = true;
                _hHighLine.EndDragLine -= new ColorLineToolOnDragEventHandler(hHighLine_EndDragLine);
                _hHighLine.EndDragLine += new ColorLineToolOnDragEventHandler(hHighLine_EndDragLine);
            }

            if (!_isSettlingColorLine)
            {
                _startSettlingLine = bcht_UnitedChart.AddColorLineOfHori(startSettlingTime, Color.Orange);
                _startSettlingLine.Axis = bcht_UnitedChart.Chart.Axes.Bottom;
                _startSettlingLine.AllowDrag = true;
                _startSettlingLine.NoLimitDrag = true;
                _startSettlingLine.EndDragLine -= new ColorLineToolOnDragEventHandler(StartSettlingLine_EndDragLine);
                _startSettlingLine.EndDragLine += new ColorLineToolOnDragEventHandler(StartSettlingLine_EndDragLine);

                _endSettlingLine = bcht_UnitedChart.AddColorLineOfHori(endSettlingTime, Color.SkyBlue);
                _endSettlingLine.Axis = bcht_UnitedChart.Chart.Axes.Bottom;
                _endSettlingLine.AllowDrag = true;
                _endSettlingLine.NoLimitDrag = true;
                _endSettlingLine.EndDragLine -= new ColorLineToolOnDragEventHandler(EndSettlingLine_EndDragLine);
                _endSettlingLine.EndDragLine += new ColorLineToolOnDragEventHandler(EndSettlingLine_EndDragLine);

                _isSettlingColorLine = true;
            }
        }

        private void hLowLine_EndDragLine(object sender)
        {
            if (GetSpecColorLine != null && !_isBackgroundClick)
            {
                string seriesName = _specOrderToSeriesList.GetSeriesName(CURRENT_SPEC_ORDER, SpecLimit.HardLimit.ToString());

                _hSpecShape = (Shape)GetSeriesByName(seriesName);
                _hSpecShape.Y0 = _hLowLine.Value;
                GetSpecColorLine(_hLowLine, "LHL", _hLowLine.Value);
            }
        }

        private void hHighLine_EndDragLine(object sender)
        {
            if (GetSpecColorLine != null && !_isBackgroundClick)
            {
                string seriesName = _specOrderToSeriesList.GetSeriesName(CURRENT_SPEC_ORDER, SpecLimit.HardLimit.ToString());

                _hSpecShape = (Shape)GetSeriesByName(seriesName);
                _hSpecShape.Y1 = _hHighLine.Value;

                GetSpecColorLine(_hHighLine, "UHL", _hHighLine.Value);
            }
        }

        private void sLowLine_EndDragLine(object sender)
        {
            if (GetSpecColorLine != null && !_isBackgroundClick)
            {
                string seriesName = _specOrderToSeriesList.GetSeriesName(CURRENT_SPEC_ORDER, SpecLimit.SpecLimit.ToString());

                _sSpecShape = (Shape)GetSeriesByName(seriesName);
                _sSpecShape.Y0 = _sLowLine.Value;

                GetSpecColorLine(_sLowLine, "LSL", _sLowLine.Value);
            }
        }

        private void sHighLine_EndDragLine(object sender)
        {
            if (GetSpecColorLine != null && !_isBackgroundClick)
            {
                string seriesName = _specOrderToSeriesList.GetSeriesName(CURRENT_SPEC_ORDER, SpecLimit.SpecLimit.ToString());

                _sSpecShape = (Shape)GetSeriesByName(seriesName);
                _sSpecShape.Y1 = _sHighLine.Value;

                GetSpecColorLine(_sHighLine, "USL", _sHighLine.Value);
            }
        }

        private void cLowLine_EndDragLine(object sender)
        {
            if (GetSpecColorLine != null && !_isBackgroundClick)
            {
                string seriesName = _specOrderToSeriesList.GetSeriesName(CURRENT_SPEC_ORDER, SpecLimit.ControlLimit.ToString());

                _cSpecShape = (Shape)GetSeriesByName(seriesName);
                _cSpecShape.Y0 = _cLowLine.Value;
                GetSpecColorLine(_cLowLine, "LCL", _cLowLine.Value);
            }
        }

        private void cHighLine_EndDragLine(object sender)
        {
            if (GetSpecColorLine != null && !_isBackgroundClick)
            {
                string seriesName = _specOrderToSeriesList.GetSeriesName(CURRENT_SPEC_ORDER, SpecLimit.ControlLimit.ToString());

                _cSpecShape = (Shape)GetSeriesByName(seriesName);
                _cSpecShape.Y1 = _cHighLine.Value;
                GetSpecColorLine(_cHighLine, "UCL", _cHighLine.Value);
            }
        }

        private void EndSettlingLine_EndDragLine(object sender)
        {
            if (GetSpecColorLine != null && !_isBackgroundClick)
            {
                ArrayList seriesList = _specOrderToSeriesList.GetSeriesNameList(CURRENT_SPEC_ORDER);

                List<Series> lSeries = bcht_UnitedChart.GetAllSeries();
                foreach (Series series in lSeries)
                {
                    //if (Series.Title.Contains("Spec_"))
                    if (seriesList.Contains(series.Title))
                    {
                        Shape specShape = (Shape)series;
                        specShape.X1 = _endSettlingLine.Value;
                    }
                }

                GetSpecColorLine(_endSettlingLine, "EndSettlingTime", _endSettlingLine.Value);
            }
        }

        private void StartSettlingLine_EndDragLine(object sender)
        {
            if (GetSpecColorLine != null && !_isBackgroundClick)
            {
                ArrayList seriesList = _specOrderToSeriesList.GetSeriesNameList(CURRENT_SPEC_ORDER);

                List<Series> lSeries = bcht_UnitedChart.GetAllSeries();
                foreach (Series series in lSeries)
                {
                    //if (Series.Title.Contains("Spec_"))
                    if (seriesList.Contains(series.Title))
                    {
                        Shape specShape = (Shape)series;
                        specShape.X0 = _startSettlingLine.Value;
                    }
                }

                GetSpecColorLine(_startSettlingLine, "StartSettlingTime", _startSettlingLine.Value);
            }
        }

        public void SetSpecShape(SpecLimit limit, string seriesName, string sStartSettlingTime, string sEndSettlingTime, string sLow, string sHigh, Color limitColor)
        {
            if (sStartSettlingTime.Length >= 0 || sEndSettlingTime.Length >= 0)
            {
                string sLimit = limit.ToString();

                double startSettlingTime = 0.0;
                double endSettlingTime = 0.0;
                double low = 0.0;
                double high = 0.0;

                if (sStartSettlingTime.Length > 0)
                    startSettlingTime = double.Parse(sStartSettlingTime);
                if (sEndSettlingTime.Length > 0)
                    endSettlingTime = double.Parse(sEndSettlingTime);
                if (sLow.Length > 0)
                    low = double.Parse(sLow);
                if (sHigh.Length > 0)
                    high = double.Parse(sHigh);

                //DataSet ds2 = new DataSet();
                DataTable dt2 = new DataTable();
                dt2.Columns.Add(Definition.CHART_KEY_X_COLUMNS);
                dt2.Columns.Add(Definition.CHART_KEY_Y_COLUMNS);

                dt2.Rows.Add(startSettlingTime, low);
                dt2.Rows.Add(endSettlingTime, high);
                dt2.AcceptChanges();
                //ds2.Tables.Add(dt2);

                Shape controlRec = new Shape();

                if (sHigh.Length <= 0 || sLow.Length <= 0)
                {
                }
                else
                {
                    controlRec.Style = ShapeStyles.Rectangle;
                    controlRec.Title = string.Format("{0}_Shape_{1}", sLimit, seriesName);
                    controlRec.Color = limitColor;
                    controlRec.X0 = startSettlingTime;
                    controlRec.X1 = endSettlingTime;
                    controlRec.Y0 = low;
                    controlRec.Y1 = high;
                    controlRec.ShowInLegend = false;
                    controlRec.XValues.DateTime = true;

                    bcht_UnitedChart.Chart.Series.Add(controlRec);
                    bcht_UnitedChart.Chart.Series.MoveTo(controlRec, 0);
                }

                if (sLow.Length <= 0)
                {
                }
                else
                {
                    dt2.Clear();
                    dt2.Rows.Add(startSettlingTime, low);
                    dt2.Rows.Add(endSettlingTime, low);
                    dt2.AcceptChanges();

                    SeriesInfo controlRecSILow = new SeriesInfo();
                    controlRecSILow.SeriesType = typeof(ExtremeBFastLine);
                    controlRecSILow.SeriesName = sLimit + "_L_" + seriesName;
                    controlRecSILow.XColumn = Definition.CHART_KEY_X_COLUMNS;
                    controlRecSILow.YColumn = Definition.CHART_KEY_Y_COLUMNS;
                    controlRecSILow.SeriesData = dt2;
                    controlRecSILow.SeriesColor = Color.Black;
                    controlRecSILow.ShowLegend = false;

                    Series controlRecLow = bcht_UnitedChart.AddSeries(controlRecSILow);
                    CustomPoint lControlRecLow = (CustomPoint)controlRecLow;
                    lControlRecLow.Pointer.Visible = false;

                    bcht_UnitedChart.Chart.Series.MoveTo(controlRecLow, 0);
                    SeriesMoveEventSetting(controlRecLow);
                }

                if (sHigh.Length <= 0)
                {
                }
                else
                {
                    dt2.Clear();
                    dt2.Rows.Add(startSettlingTime, high);
                    dt2.Rows.Add(endSettlingTime, high);
                    dt2.AcceptChanges();

                    SeriesInfo controlRecSIHigh = new SeriesInfo();
                    controlRecSIHigh.SeriesType = typeof(ExtremeBFastLine);
                    controlRecSIHigh.SeriesName = sLimit + "_H_" + seriesName;
                    controlRecSIHigh.XColumn = Definition.CHART_KEY_X_COLUMNS;
                    controlRecSIHigh.YColumn = Definition.CHART_KEY_Y_COLUMNS;
                    controlRecSIHigh.SeriesData = dt2;
                    controlRecSIHigh.SeriesColor = Color.Black;
                    controlRecSIHigh.ShowLegend = false;

                    Series controlRecHigh = bcht_UnitedChart.AddSeries(controlRecSIHigh);
                    CustomPoint lControlRecHigh = (CustomPoint)controlRecHigh;
                    lControlRecHigh.Pointer.Visible = false;

                    bcht_UnitedChart.Chart.Series.MoveTo(controlRecHigh, 0);
                    SeriesMoveEventSetting(controlRecHigh);
                }

                if (sHigh.Length <= 0 || sLow.Length <= 0)
                {
                }
                else
                {
                    bcht_UnitedChart.Chart.Series.MoveTo(controlRec, 0);
                }

                DateTime dtStart = Steema.TeeChart.Utils.DateTime(startSettlingTime);

                if (sLow.Length <= 0 || sHigh.Length <= 0)
                {
                    if (sLow.Length <= 0)
                    {
                        dt2.Clear();
                        dt2.Rows.Add(dtStart, high);
                        dt2.AcceptChanges();

                        SeriesInfo siDummy = new SeriesInfo();
                        siDummy.SeriesType = typeof(ExtremeBFastPoints);
                        siDummy.SeriesName = "spec_dummy";
                        siDummy.SeriesColor = limitColor;
                        siDummy.XColumn = Definition.CHART_KEY_X_COLUMNS;
                        siDummy.YColumn = Definition.CHART_KEY_Y_COLUMNS;
                        siDummy.SeriesData = dt2;
                        siDummy.ShowLegend = false;

                        ExtremeBFastPoints seriesDummy = (ExtremeBFastPoints)bcht_UnitedChart.AddSeries(siDummy);
                        seriesDummy.Visible = false;

                        bcht_UnitedChart.Chart.Series.MoveTo(seriesDummy, 0);
                    }
                    else
                    {
                        dt2.Clear();
                        dt2.Rows.Add(dtStart, low);

                        SeriesInfo siDummy = new SeriesInfo();
                        siDummy.SeriesType = typeof(ExtremeBFastPoints);
                        siDummy.SeriesName = "spec_dummy";
                        siDummy.SeriesColor = limitColor;
                        siDummy.XColumn = Definition.CHART_KEY_X_COLUMNS;
                        siDummy.YColumn = Definition.CHART_KEY_Y_COLUMNS;
                        siDummy.SeriesData = dt2;
                        siDummy.ShowLegend = false;

                        ExtremeBFastPoints seriesDummy = (ExtremeBFastPoints)bcht_UnitedChart.AddSeries(siDummy);
                        seriesDummy.Visible = false;

                        bcht_UnitedChart.Chart.Series.MoveTo(seriesDummy, 0);
                    }
                }
                else
                {
                    dt2.Clear();
                    dt2.Rows.Add(dtStart, low);
                    dt2.AcceptChanges();

                    SeriesInfo siDummy = new SeriesInfo();
                    siDummy.SeriesType = typeof(Points);
                    siDummy.SeriesName = "spec_dummy";
                    siDummy.SeriesColor = limitColor;
                    siDummy.XColumn = Definition.CHART_KEY_X_COLUMNS;
                    siDummy.YColumn = Definition.CHART_KEY_Y_COLUMNS;
                    siDummy.SeriesData = dt2;
                    siDummy.ShowLegend = false;

                    ExtremeBFastPoints seriesDummy = (ExtremeBFastPoints)bcht_UnitedChart.AddSeries(siDummy);
                    seriesDummy.Visible = false;

                    bcht_UnitedChart.Chart.Series.MoveTo(seriesDummy, 0);
                }

                bcht_UnitedChart.AxisDateTimeFormat = "MM-dd HH:mm:ss";
            }
        }

        public void ClearSpecShape()
        {
            _isSettlingColorLine = false;

            List<Series> lSeries = bcht_UnitedChart.GetAllSeries();
            int count = lSeries.Count;
            for (int i = count - 1; i >= 0; i--)
                if (lSeries[i].Title.Contains("Spec_"))
                    bcht_UnitedChart.RemoveSeries(lSeries[i]);

            int toolCount = bcht_UnitedChart.Chart.Tools.Count;
            for (int i = toolCount - 1; i >= 0; i--)
                if (bcht_UnitedChart.Chart.Tools[i].ToString().ToUpper() == "COLOR LINE")
                    bcht_UnitedChart.Chart.Tools.RemoveAt(i);
        }

        private void SeriesMoveEventSetting(Series series)
        {
            series.Cursor = Cursors.HSplit;
            //series.MouseEnter += new EventHandler(series_MouseEnter);
            //series.MouseLeave += new EventHandler(series_MouseLeave);
            series.Click += new MouseEventHandler(series_Click);
        }

        private void series_Click(object sender, MouseEventArgs e)
        {
            bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.SERIES_SHIFT_VERT;
        }

        //List<BTeeChart.ChartClickAction> lAction = new List<BTeeChart.ChartClickAction>();

        //void series_MouseLeave(object sender, EventArgs e)
        //{
        //    bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.DEFAULT;
        //}

        //void series_MouseEnter(object sender, EventArgs e)
        //{
        //    bcht_UnitedChart.ClickAction = BTeeChart.ChartClickAction.SERIES_SHIFT_VERT;
        //}

        /// <summary>
        /// 배경수 선희에게
        /// 예전엔 하나의 EventLine이 생성되었기 때문에
        /// 하나의 시리즈를 리턴 받았지만
        /// 이제는 복수개의 Series를 생성함으로 복수개의 리턴값을 받아야 한다.
        /// 그러인한 Return형식도 변경되고 호출해서 사용하는 것도 바뀌어야 한다.
        /// </summary>
        /// <param name="llData">Key는 항목 Value는 값 // 형태) Key : Value</param>
        /// <param name="dtEventTime">그릴 시간</param>
        /// <param name="color"></param>
        /// <param name="key">Series 구분을 위한 Key</param>
        /// <returns></returns>
        public List<Series> DrawEventline(LinkedList llData, DateTime dtEventTime, Color color, String key)
        {
            List<Series> listSeries = new List<Series>();

            LinkedList llgroup = new LinkedList();

            List<SeriesInfo> lSeries = bcht_UnitedChart.GetAllSeriesInfos();

            for (int i = 0; i < lSeries.Count; i++)
            {
                if (!llgroup.Contains(lSeries[i].Group))
                {
                    llgroup.Add(lSeries[i].Group, lSeries[i].Group);
                    string temp = lSeries[i].XColumn;
                }
            }

            for (int j = 0; j < llgroup.Count; j++)
            {
                double dLow = bcht_UnitedChart.Chart.Axes.Left.MinYValue;
                double dHigh = bcht_UnitedChart.Chart.Axes.Left.MaxYValue;

                if (dLow == dHigh)
                    dHigh = dLow + 1;

                DataTable dt = new DataTable();
                dt.Columns.Add(Definition.CHART_KEY_X_COLUMNS, typeof(DateTime));
                dt.Columns.Add(Definition.CHART_KEY_Y_COLUMNS);

                dt.Rows.Add(dtEventTime, dHigh);
                dt.Rows.Add(dtEventTime, dLow);

                SeriesInfo siEvLine = new SeriesInfo();
                siEvLine.SeriesType = typeof(ExtremeBFastLine);
                siEvLine.XColumn = Definition.CHART_KEY_X_COLUMNS;
                siEvLine.YColumn = Definition.CHART_KEY_Y_COLUMNS;
                siEvLine.SeriesData = dt;
                siEvLine.SeriesColor = color;
                //si_EV_Line.SeriesName = "EV_" + key;
                siEvLine.SeriesName = "[EVENT]_" + key;
                siEvLine.Group = llgroup.GetValue(j).ToString();

                SeriesToolTip seriesTooltip = new SeriesToolTip();

                int count = llData.Count;
                for (int i = 0; i < count; i++)
                {
                    dt.Columns.Add(llData.GetKey(i).ToString());
                    dt.Rows[0][llData.GetKey(i).ToString()] = llData.GetValue(i).ToString();
                    dt.Rows[1][llData.GetKey(i).ToString()] = llData.GetValue(i).ToString();

                    //seriesTooltip.Add(new SeriesToolTipOneRowInfo(llData.GetKey(i).ToString() + " : ", new string[] { llData.GetKey(i).ToString() }));
                    seriesTooltip.Add(new SeriesToolTipOneRowInfo(llData.GetKey(i).ToString(), new[] { llData.GetKey(i).ToString() }));
                }
                siEvLine.ToolTipInfo = seriesTooltip;

                siEvLine.SeriesData = dt;

                Series series = DrawChart(siEvLine);
                MoveTo(series, 0);
                CustomPoint lseries = (CustomPoint)series;
                lseries.Pointer.Visible = false;

                listSeries.Add(series);
            }

            return listSeries;
        }

        public List<Series> DrawEventline(LinkedList llData, DateTime dtEventTime, Color color, String key, double dMinAxes, double dMaxAxes, double dAxesSize)
        {
            List<Series> listSeries = new List<Series>();
            LinkedList llgroup = new LinkedList();
            List<SeriesInfo> lSeries = bcht_UnitedChart.GetAllSeriesInfos();

            for (int i = 0; i < lSeries.Count; i++)
            {
                if (!llgroup.Contains(lSeries[i].Group))
                {
                    llgroup.Add(lSeries[i].Group, lSeries[i].Group);
                }              
            }

            for (int j = 0; j < llgroup.Count; j++)
            {
                double dLow = dMinAxes - dAxesSize * 0.1; //bcht_UnitedChart.Chart.Axes.Left.MinYValue;
                double dHigh = dMaxAxes + dAxesSize * 0.1;//bcht_UnitedChart.Chart.Axes.Left.MaxYValue;

                if (dLow == dHigh)
                {
                    dHigh = dLow + 1;
                }

                DataTable dt = new DataTable();
                dt.Columns.Add(Definition.CHART_KEY_X_COLUMNS, typeof(DateTime));
                dt.Columns.Add(Definition.CHART_KEY_Y_COLUMNS);

                dt.Rows.Add(dtEventTime, dHigh);
                dt.Rows.Add(dtEventTime, dLow);

                SeriesInfo siEvLine = new SeriesInfo();
                siEvLine.SeriesType = typeof(ExtremeBFastLine);
                siEvLine.XColumn = Definition.CHART_KEY_X_COLUMNS;
                siEvLine.YColumn = Definition.CHART_KEY_Y_COLUMNS;
                siEvLine.SeriesData = dt;
                siEvLine.SeriesColor = color;
                siEvLine.SeriesName = "[EVENT]_" + key;
                siEvLine.Group = llgroup.GetValue(j).ToString();

                SeriesToolTip seriesTooltip = new SeriesToolTip();
                int count = llData.Count;

                for (int i = 0; i < count; i++)
                {
                    dt.Columns.Add(llData.GetKey(i).ToString());
                    dt.Rows[0][llData.GetKey(i).ToString()] = llData.GetValue(i).ToString();
                    dt.Rows[1][llData.GetKey(i).ToString()] = llData.GetValue(i).ToString();

                    seriesTooltip.Add(new SeriesToolTipOneRowInfo(llData.GetKey(i).ToString(), new[] { llData.GetKey(i).ToString() }));
                }
                siEvLine.ToolTipInfo = seriesTooltip;

                siEvLine.SeriesData = dt;

                Series series = DrawChart(siEvLine);
                MoveTo(series, 0);
                CustomPoint lseries = (CustomPoint)series;
                lseries.Pointer.Visible = false;

                listSeries.Add(series);
            }

            return listSeries;
        }

        public void ClearEventLine()
        {
            List<Series> lSeries = bcht_UnitedChart.GetAllSeries();
            int count = lSeries.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                string seriesName = lSeries[i].Title;
                //if (SeriesName.Contains("EV_"))
                if (seriesName.Contains("[EVENT]_"))
                    bcht_UnitedChart.RemoveSeries(lSeries[i]);
            }
        }

        public List<Series> DrawStepSumSectionline(DateTime dtEventTime, double dtEventIndex, Color color, String key, String type)
        {
            List<Series> listSeries = new List<Series>();

            LinkedList llgroup = new LinkedList();

            List<SeriesInfo> lSeries = bcht_UnitedChart.GetAllSeriesInfos();

            for (int i = 0; i < lSeries.Count; i++)
            {
                if (!llgroup.Contains(lSeries[i].Group))
                {
                    llgroup.Add(lSeries[i].Group, lSeries[i].Group);
                    string temp = lSeries[i].XColumn;
                }
            }

            for (int j = 0; j < lSeries.Count; j++)
            {
                if (lSeries[j].SeriesName == key)
                {
                    double dLow = bcht_UnitedChart.Chart.Axes.Left.MinYValue;
                    double dHigh = bcht_UnitedChart.Chart.Axes.Left.MaxYValue;

                    if (dLow == dHigh)
                        dHigh = dLow + 1;

                    DataTable dt = new DataTable();
                    if (type == "count")
                    {
                        dt.Columns.Add(Definition.CHART_KEY_X_COLUMNS, typeof(double));
                        dt.Columns.Add(Definition.CHART_KEY_Y_COLUMNS);

                        dt.Rows.Add(dtEventIndex, dHigh);
                        dt.Rows.Add(dtEventTime, dLow);
                    }
                    else
                    {
                        dt.Columns.Add(Definition.CHART_KEY_X_COLUMNS, typeof(DateTime));
                        dt.Columns.Add(Definition.CHART_KEY_Y_COLUMNS);

                        dt.Rows.Add(dtEventTime, dHigh);
                        dt.Rows.Add(dtEventTime, dLow);
                    }

                    SeriesInfo siEvLine = new SeriesInfo();
                    siEvLine.SeriesType = typeof(Volume);
                    siEvLine.XColumn = Definition.CHART_KEY_X_COLUMNS;
                    siEvLine.YColumn = Definition.CHART_KEY_Y_COLUMNS;
                    siEvLine.SeriesData = dt;
                    siEvLine.SeriesColor = color;
                    siEvLine.SeriesName = "[STEP_SUM_SECTION]_" + key;
                    siEvLine.Group = lSeries[j].Group;

                    siEvLine.SeriesData = dt;

                    siEvLine.ShowLegend = false;

                    siEvLine.IsVisibleToolTip = false;
                    siEvLine.IsExcelExport = false;

                    bool originalUseAdditionalTool = this._isUseAdditionalTool;
                    this._isUseAdditionalTool = false;
                    Series series = DrawChart(siEvLine);
                    this._isUseAdditionalTool = originalUseAdditionalTool;

                    lSeries[j].VisibleSyncWithSeries.Add(siEvLine);

                    MoveTo(series, 0);
                    CustomPoint lseries = (CustomPoint)series;
                    lseries.Pointer.Visible = false;

                    listSeries.Add(series);
                }
            }

            return listSeries;
        }

        public void OffAdditional()
        {
            List<string> lAdditional = bcht_UnitedChart.AdditionalUIStyleManager.GetAllContent();

            AdditionalUIStyleInfo aui;

            for (int i = 0; i < lAdditional.Count; i++)
            {
                aui = bcht_UnitedChart.AdditionalUIStyleManager[lAdditional[i]];
                aui.IsVisible = false;
            }

            bcht_UnitedChart.ApplyAll(bcht_UnitedChart.AdditionalUIStyleManager);
        }

        public void IsVisibleButtonPanel(bool isVisible)
        {
            bapnl_Button.Visible = isVisible;
        }

        private DataSet ReorganizeLot(DataSet ds)
        {
            DataSet dsReLot = new DataSet();
            DateTime startTime = new DateTime();
            DateTime tempTime = new DateTime();
            int tempCount = 0;

            dsReLot = ds.Copy();

            int tableCount = dsReLot.Tables.Count;

            for (int i = 0; i < tableCount; i++)
            {
                int rowCount = dsReLot.Tables[i].Rows.Count;

                if (rowCount > 0)
                {
                    startTime = (DateTime)dsReLot.Tables[i].Rows[0][Definition.BLOB_FIELD_NAME_TIME];
                    //2016.01.15 dkshin chartTypeNmae add.
                    //dsReLot.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));
                    //dsReLot.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_COUNT_LOT, typeof(Int32));
                    if (!dsReLot.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_TIME_LOT))
                        dsReLot.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_TIME_LOT, typeof(DateTime));
                    if (!dsReLot.Tables[i].Columns.Contains(Definition.BLOB_FIELD_NAME_COUNT_LOT))
                        dsReLot.Tables[i].Columns.Add(Definition.BLOB_FIELD_NAME_COUNT_LOT, typeof(Int32));

                    for (int j = 0; j < rowCount; j++)
                    {
                        tempTime = (DateTime)dsReLot.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME];
                        tempTime = tempTime.AddTicks(-(startTime.Ticks));
                        tempTime = tempTime.AddYears(2007);
                        tempCount = j;

                        dsReLot.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_TIME_LOT] = tempTime;
                        dsReLot.Tables[i].Rows[j][Definition.BLOB_FIELD_NAME_COUNT_LOT] = tempCount;
                    }
                }
            }

            return dsReLot;
        }

        //Slot_ID나 Substrate_ID둘중에 하나는 유니크하고 사용자가 그걸 안다는 전제로 만들어진 Function.
        private DataSet ReorganizeSlot(DataSet ds, string slotField)
        {
            return this.ReorganizeSlot(ds, slotField, Definition.BLOB_FIELD_NAME_TIME);
        }

        private DataSet ReorganizeSlot(DataSet ds, string slotField, string timeField)
        {
            DataSet dsReSlot = ds.Copy();

            //선택한 Column으로 정렬
            //_comUtil.SortDataSet(dsReSlot, sortColumn, SortType.asc); <-불필요
            //2015.09.04 dkshin Raw Data time 정렬
            CommonUtility.SortDataSet(dsReSlot, timeField, SortType.asc);

            //Slot 단위로 테이블 쪼개기

            DataSet dsTemp = new DataSet();
            DataTable dtTemp = null;

            DateTime startTime = System.DateTime.Now;
            DateTime tempTime = System.DateTime.Now;
            int tempAddYear = DateTime.Now.Year - 1;

            // [FDC-2259] Deleted by Dylan (2012.02.10)
            // Multi-Spec table columns are different Single-Spec (or another) table columns.
            //=============================================================
            //int iCol_StartTime = dsReSlot.Tables[0].Columns.IndexOf(timeField);
            //int iCol_TimeSlot = dsReSlot.Tables[0].Columns.Count;
            //=============================================================

            foreach (DataTable dtReSlot in dsReSlot.Tables)
            {
                //2016.01.15 dkshin chartTypeNmae add.
                //dtReSlot.Columns.Add(Definition.BLOB_FIELD_NAME_TIME_SLOT, typeof(DateTime));
                //dtReSlot.Columns.Add(Definition.BLOB_FIELD_NAME_COUNT_SLOT, typeof(Int32));
                if (!dtReSlot.Columns.Contains(Definition.BLOB_FIELD_NAME_TIME_SLOT))
                    dtReSlot.Columns.Add(Definition.BLOB_FIELD_NAME_TIME_SLOT, typeof(DateTime));
                if (!dtReSlot.Columns.Contains(Definition.BLOB_FIELD_NAME_COUNT_SLOT))
                    dtReSlot.Columns.Add(Definition.BLOB_FIELD_NAME_COUNT_SLOT, typeof(Int32));

                // [FDC-2259] Added by Dylan (2012.02.10)
                // Column indexes must get from each table when setting iCol_$ values.
                //=============================================================
                int iCol_StartTime = dtReSlot.Columns.IndexOf(timeField);
                int iCol_TimeSlot = dtReSlot.Columns.IndexOf(Definition.BLOB_FIELD_NAME_TIME_SLOT);
                int iCol_CountSlot = dtReSlot.Columns.IndexOf(Definition.BLOB_FIELD_NAME_COUNT_SLOT);
                //=============================================================

                DataTable dtSlotList = dtReSlot.DefaultView.ToTable(true, slotField);

                int drCount = 0;
                int tempCount = 0;

                if (dtSlotList.Rows.Count > 1)
                {
                    foreach (DataRow drSlotList in dtSlotList.Rows)
                    {
                        DataRow[] drSlot = dtReSlot.Select(slotField + " = '" + drSlotList[0].ToString() + "'");

                        drCount = drSlot.Length;

                        if (drCount > 0)
                        {
                            dtTemp = dtReSlot.Clone();

                            startTime = (DateTime)drSlot[0][iCol_StartTime];
                            tempCount = 0;

                            foreach (DataRow dr in drSlot)
                            {
                                tempTime = (DateTime)dr[iCol_StartTime];
                                tempTime = tempTime.AddTicks(-(startTime.Ticks));
                                tempTime = tempTime.AddYears(tempAddYear);

                                dr[iCol_TimeSlot] = tempTime;
                                dr[iCol_CountSlot] = tempCount++;

                                dtTemp.ImportRow(dr);
                            }

                            dtTemp.TableName = dtReSlot.TableName + "^" + drSlotList[0].ToString();
                            dsTemp.Merge(dtTemp);

                            dtTemp.Clear();
                            dtTemp.Dispose();
                            dtTemp = null;
                        }
                    }
                }
                else
                {
                    if (dtReSlot.Rows.Count > 0)
                    {
                        startTime = (DateTime)dtReSlot.Rows[0][iCol_StartTime];
                        tempCount = 0;

                        foreach (DataRow dr in dtReSlot.Rows)
                        {
                            tempTime = (DateTime)dr[iCol_StartTime];
                            tempTime = tempTime.AddTicks(-(startTime.Ticks));
                            tempTime = tempTime.AddYears(tempAddYear);

                            dr[iCol_TimeSlot] = tempTime;
                            dr[iCol_CountSlot] = tempCount++;
                        }

                        if (!dtReSlot.TableName.EndsWith("^" + dtSlotList.Rows[0][0].ToString()))
                            dtReSlot.TableName = dtReSlot.TableName + "^" + dtSlotList.Rows[0][0].ToString();

                        dsTemp.Merge(dtReSlot);
                    }
                }

                dtSlotList.Clear();
                dtSlotList.Dispose();
                dtSlotList = null;

                dtReSlot.Clear();
                dtReSlot.Dispose();
            }

            dsReSlot.Clear();
            dsReSlot.Dispose();
            dsReSlot = null;

            return dsTemp;
        }

        public MenuStrip ChartMenu
        {
            get { return menuChartMenu; }
            set { menuChartMenu = value; }
        }

        public string ChartMenuTitle
        {
            get { return menuChartMenuTitle.Text; }
            set { menuChartMenuTitle.Text = value; }
        }

        public Image ChartMenuTitleIcon
        {
            get { return menuChartMenuTitle.Image; }
            set { menuChartMenuTitle.Image = value; }
        }

        public bool ChartMenuVisable
        {
            get { return menuChartMenu.Visible; }
            set { menuChartMenu.Visible = value; }
        }

        public bool ForceColorByParameterVisible
        {
            get { return bcbxForceColorByParam.Visible; }
            set { bcbxForceColorByParam.Visible = value; }
        }

        public Dictionary<string, string> ChartMenuList
        {
            get { return _chartMenuList; }
        }

        public void ShowChartMenu()
        {
            if (_parentPagekey != "")
            {
                ClearChartMenuItem();
                ChartMenuVisable = true;

                string strXMLPath = Configuration.getInstance().URL + "/" + Definition.PATH_APPLICATION + "/" + Definition.PATH_EFDC + "/" + _parentPagekey + ".xml";

                XmlDocument xdocPageStyle = new XmlDocument();

                xdocPageStyle.Load(strXMLPath);

                #region :XML Example

                //<ChartMenus key = "CHART">
                //  <ChartMenu title = "Additional Info">
                //    <MenuItem index="0" key="FDC_CHART_MENU_ALARM_LIST"          name="Alarm List"                     visible="true" icon="" />
                //    <MenuItem index="1" key="FDC_CHART_MENU_LOT_INFO"            name="Lot And Substrate Information"  visible="true" icon="" />
                //    <MenuItem index="2" key="FDC_CHART_MENU_METROLOGY_DATA"      name="Metrology Data"                 visible="true" icon="" />
                //    <MenuItem index="3" key="FDC_CHART_MENU_NORMAL_DISTRIBUTION" name="Normal Distribution Chart"      visible="true" icon="" />
                //    <MenuItem index="4" key="FDC_CHART_MENU_EXTERNAL_EVENT"      name="External Event"                 visible="true" icon="" />
                //    <MenuItem index="5" key="FDC_CHART_MENU_EXTERNAL_LINK"       name ="Link External System"          visible="true" icon="" >
                //      <SubMenuItem index="0" key="FDC_CHART_MENU_EXTERNAL_LINK_DAVIS" name="DaVis" visible="true" icon="" />
                //      <SubMenuItem index="1" key="FDC_CHART_MENU_EXTERNAL_LINK_ANSUR" name="Ansur" visible="true" icon="" />
                //    </MenuItem>
                //  </ChartMenu>
                //</ChartMenus>

                #endregion :XML Example

                XmlNodeList xnListChartMenus = xdocPageStyle.SelectNodes("/Settings/page/ChartMenus");

                if (xnListChartMenus != null)
                    foreach (XmlNode nodeChartMenu in xnListChartMenus)
                    {
                        string sKey = "";

                        if (nodeChartMenu.Attributes[Definition.XML_VARIABLE_KEY] != null)
                        {
                            sKey = nodeChartMenu.Attributes[Definition.XML_VARIABLE_KEY].Value;
                        }

                        if (sKey == _parentItemkey)
                        {
                            foreach (XmlNode nodeChartMenuItems in nodeChartMenu)
                            {
                                //Menu Title
                                ChartMenuTitle = nodeChartMenuItems.Attributes["title"].Value;

                                //Menu Item
                                foreach (XmlNode nodeChartMenuItem in nodeChartMenuItems)
                                {
                                    if (nodeChartMenuItem.Attributes != null)
                                    {
                                        if (!nodeChartMenuItem.Attributes["visible"].Value.ToUpper().Equals("TRUE"))
                                            continue;

                                        ToolStripMenuItem menuItem = AddChartMenuItem(menuChartMenuTitle,
                                                                                      nodeChartMenuItem.Attributes["key"].Value,
                                                                                      nodeChartMenuItem.Attributes["name"].Value,
                                                                                      nodeChartMenuItem.Attributes["icon"].Value);

                                        //Sub Menu Item
                                        foreach (XmlNode nodeChartSubMenuItem in nodeChartMenuItem)
                                        {
                                            if (nodeChartSubMenuItem.Attributes != null)
                                            {
                                                if (!nodeChartSubMenuItem.Attributes["visible"].Value.ToUpper().Equals("TRUE"))
                                                    continue;

                                                AddChartMenuItem(menuItem,
                                                                 nodeChartSubMenuItem.Attributes["key"].Value,
                                                                 nodeChartSubMenuItem.Attributes["name"].Value,
                                                                 nodeChartMenuItem.Attributes["icon"].Value);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
            }
        }

        public ToolStripMenuItem AddChartMenuItem(string menuKey, string menuDisplayName, string iconPath)
        {
            return AddChartMenuItem(menuChartMenuTitle, menuKey, menuDisplayName, iconPath);
        }

        public ToolStripMenuItem AddChartMenuItem(ToolStripMenuItem parentMenu, string menuKey, string menuDisplayName, string iconPath)
        {
            Image img = null;

            if (!string.IsNullOrEmpty(iconPath))
            {
                string url = Configuration.getInstance().URL + iconPath;

                try
                {
                    WebRequest reqimage = WebRequest.Create(url);
                    WebResponse repimage = reqimage.GetResponse();
                    if (repimage != null) img = Image.FromStream(repimage.GetResponseStream());
                }
                catch (Exception ex)
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
            }

            return AddChartMenuItem(parentMenu, menuKey, menuDisplayName, img);
        }

        public ToolStripMenuItem AddChartMenuItem(string menuKey, string menuDisplayName, Image menuIcon)
        {
            return AddChartMenuItem(menuChartMenuTitle, menuKey, menuDisplayName, menuIcon);
        }

        public ToolStripMenuItem AddChartMenuItem(ToolStripMenuItem parentMenu, string menuKey, string menuDisplayName, Image menuIcon)
        {
            if (_chartMenuList.ContainsKey(menuKey) || _chartMenuList.ContainsValue(menuDisplayName))
                return null;

            _chartMenuList.Add(menuKey, menuDisplayName);

            ToolStripMenuItem newMenuItem = new ToolStripMenuItem();
            newMenuItem.Name = menuKey;
            newMenuItem.Click += new EventHandler(newMenuItem_Click);

            if (menuIcon != null)
                newMenuItem.Image = menuIcon;

            //newMenuItem.Name = "menuChartMenuTitle";
            //newMenuItem.Size = new System.Drawing.Size(108, 20);
            newMenuItem.Text = menuDisplayName;

            parentMenu.DropDownItems.Add(newMenuItem);
            //menuChartMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {menuChartMenuTitle});

            return newMenuItem;
        }

        //public void AddChartMenuItem(ChartMenuItem chartMenuItem)
        //{
        //    AddChartMenuItem(menuChartMenuTitle, chartMenuItem.Key, chartMenuItem.DisplayName, chartMenuItem.Icon);
        //}

        //public void AddRangeChartMenuItem(ChartMenuItem[] chartMenuItems)
        //{
        //    if (chartMenuItems == null || chartMenuItems.Length == 0)
        //        return;

        //    foreach (ChartMenuItem charMenuItem in chartMenuItems)
        //    {
        //        AddChartMenuItem(charMenuItem);
        //    }
        //}

        public void RemoveChartMenuItemByKey(string menuKey)
        {
            if (_chartMenuList.ContainsKey(menuKey))
            {
                if (menuChartMenuTitle.DropDownItems.ContainsKey(menuKey))
                {
                    menuChartMenuTitle.DropDownItems[menuKey].Click -= newMenuItem_Click;
                    menuChartMenuTitle.DropDownItems.RemoveByKey(menuKey);
                }
                _chartMenuList.Remove(menuKey);
            }
        }

        public void ClearChartMenuItem()
        {
            if (menuChartMenuTitle.DropDownItems.Count > 0)
            {
                for (int i = menuChartMenuTitle.DropDownItems.Count - 1; i >= 0; i--)
                {
                    menuChartMenuTitle.DropDownItems[i].Click -= newMenuItem_Click;
                    menuChartMenuTitle.DropDownItems.RemoveAt(i);
                }

                //menuChartMenuTitle.DropDownItems.Clear();
            }
            _chartMenuList.Clear();
        }

        private void newMenuItem_Click(object sender, EventArgs e)
        {
            if (ClickChartMenuItem != null)
            {
                foreach (KeyValuePair<string, string> kvp in _chartMenuList)
                {
                    if (kvp.Value.Equals(sender.ToString()))
                    {
                        ClickChartMenuItem(sender, e, kvp.Key);
                        break;
                    }
                }
            }
        }

        // FDC-2518
        // BTChart 에 포함되어 있는 Button Authority 추가.
        //=======================================================
        public void ApplyAuthory(string applicationName, string functionName, SessionData sessionData)
        {
            this.ApplicationName = applicationName;
            this.FunctionName = functionName;
            this.sessionData = sessionData;

            ApplyAuthory(this.bbtnl_UnitedChart);
        }

        public void ApplyAuthory(string applicationName, string functionName, SessionData sessionData, string site, string fab, string line, string area)
        {
            this.ApplicationName = applicationName;
            this.FunctionName = functionName;
            this.sessionData = sessionData;

            ApplyAuthory(this.bbtnl_UnitedChart, site, fab, line, area);
        }

        //=======================================================

        public Series GetSeriesByName(string seriesName)
        {
            Series selectedSeries = null;

            List<Series> allSeries = bcht_UnitedChart.GetAllSeries();
            foreach (Series series in allSeries)
            {
                if (series.Title.Equals(seriesName))
                {
                    selectedSeries = series;
                    break;
                }
            }

            return selectedSeries;
        }

        private void bcbxForceColorByParamCheckedChanged(object sender, EventArgs e)
        {
            if (GetChartSeriesCount() == 0)
            {
                return;
            }

            MsgShow("DRAWING DATA");

            Dictionary<string, Color> paramColorList = new Dictionary<string, Color>();

            bool isReplaceGroupColor = true;
            string paramKey = string.Empty;

            int iSiCount = this._listSeriesInfo.Count;

            for (int i = 0; i < iSiCount; i++)
            {
                string key = this._listSeriesInfo[i].SeriesName;

                if (this.bcbxForceColorByParam.Checked)
                {
                    if (_sChartStatus.Equals(Definition.BUTTON_KEY_CHART_SLOT_TO_SLOT))
                    {
                        paramKey = key.Substring(0, key.LastIndexOf('^'));
                    }
                    else if (_sChartStatus.Equals(Definition.BUTTON_KEY_CHART_STEP_TO_STEP))
                    {
                        paramKey = key.Substring(0, key.LastIndexOf('^'));
                        paramKey = paramKey.Substring(0, paramKey.LastIndexOf('^'));
                    }
                    else
                    {
                        isReplaceGroupColor = false;
                    }
                }
                else
                {
                    paramKey = key;
                }

                if (isReplaceGroupColor)
                {
                    if (!paramColorList.ContainsKey(paramKey))
                    {
                        Color selectColor = bcht_UnitedChart.SeriesColor.GetColor(paramColorList.Count);
                        paramColorList.Add(paramKey, selectColor);
                    }

                    this._listSeriesInfo[i].SeriesColor = paramColorList[paramKey];

                    ExtremeBFastLine s = (ExtremeBFastLine)this._listSeriesInfo[i].Series;

                    s.Pointer.Color = paramColorList[paramKey];
                }
            }

            MsgClose();
        }
    }

    // 2009.09.13.Sean. [DrawSeriesSpec Performance]
    // chart에 spec 선을 나타낼 때 시간이 오래 걸려서 성능 향상 위해 AddSeries를 묶음으로 수행
    // series style용 ISeriesMakeUp 구현체 HighLowMakeUp, LineMakeUp 추가.

    /// <summary>
    /// HighLow
    /// </summary>
    public class HighLowMakeUp : ISeriesMakeUp
    {
        private readonly Steema.TeeChart.TChart _chart;
        private readonly Color _color;
        private readonly int _transparency;

        public HighLowMakeUp(Steema.TeeChart.TChart chart, Color color)
        {
            _chart = chart;
            _color = color;
        }

        public HighLowMakeUp(Steema.TeeChart.TChart chart, Color color, int transparency)
        {
            _chart = chart;
            _color = color;
            _transparency = transparency;
        }

        /// <summary>
        /// HighLow
        /// </summary>
        /// <param name="s">HighLow </param>
        public void MakeUp(Series s)
        {
            try
            {
                ExtremeBFastHighLow hl = (ExtremeBFastHighLow)s;
                s.bBrush.Transparency = _transparency;
                hl.Color = _color;

                hl.ColorEach = false;

                hl.HighPen.Color = _color;
                hl.HighPen.Transparency = _transparency;
                hl.HighBrush.Color = _color;
                hl.HighBrush.Visible = true;
                hl.HighBrush.Transparency = _transparency;

                hl.LowPen.Color = _color;
                hl.LowPen.Transparency = _transparency;
                hl.LowBrush.Color = _color;
                hl.LowBrush.Visible = true;
                hl.LowBrush.Transparency = _transparency;
                _chart.Series.MoveTo(s, 0);
                //_chart.Series.MoveTo(s, _chart.Series.Count);
                hl.ShowInLegend = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }

    /// <summary>
    /// Line
    /// </summary>
    public class LineMakeUp : ISeriesMakeUp
    {
        private readonly Steema.TeeChart.TChart _chart;
        private readonly Color _color;

        public LineMakeUp(Steema.TeeChart.TChart chart, Color color)
        {
            _chart = chart;
            _color = color;
        }

        /// <summary>
        /// Line
        /// </summary>
        /// <param name="s">Line </param>
        public void MakeUp(Series s)
        {
            try
            {
                ExtremeBFastLine line = (ExtremeBFastLine)s;

                line.Color = _color;
                line.Pointer.Visible = false;
                line.ShowInLegend = false;
                _chart.Series.MoveTo(s, 0);
                //_chart.Series.MoveTo(s, _chart.Series.Count);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }

    public class AreaMakeUp : ISeriesMakeUp
    {
        private readonly Steema.TeeChart.TChart _chart;
        private readonly Color _color;
        private readonly int _transparency;

        public AreaMakeUp(Steema.TeeChart.TChart chart, Color color)
        {
            _chart = chart;
            _color = color;
        }

        public AreaMakeUp(Steema.TeeChart.TChart chart, Color color, int transparency)
        {
            _chart = chart;
            _color = color;
            _transparency = transparency;
        }

        /// <summary>
        /// Area
        /// </summary>
        /// <param name="s">Area </param>
        public void MakeUp(Series s)
        {
            try
            {
                Area area = (Area)s;

                area.Color = _color;
                area.Transparency = _transparency;

                area.ColorEach = false;

                area.AreaLines.Color = _color;
                area.AreaLines.Transparency = _transparency;

                area.LinePen.Visible = false;

                _chart.Series.MoveTo(s, 0);
                area.ShowInLegend = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }

    internal class SpecOrderToSeriesList : List<SpecOrderToSeries>
    {
        public ArrayList GetSeriesNameList(string specOrder)
        {
            ArrayList resultList = new ArrayList();

            foreach (SpecOrderToSeries item in this)
            {
                if (item.SPEC_ORDER == specOrder)
                {
                    if (!resultList.Contains(item.SERIES_NAME))
                        resultList.Add(item.SERIES_NAME);
                }
            }

            return resultList;
        }

        //#MULTI
        public string GetSeriesName(string specOrder, string SpecLimitType)
        {
            string seriesName = string.Empty;

            foreach (SpecOrderToSeries item in this)
            {
                if (item.SPEC_ORDER == specOrder && item.SERIES_NAME.Contains(SpecLimitType))
                {
                    seriesName = item.SERIES_NAME;
                    break;
                }
            }

            return seriesName;
        }
    }

    internal class SpecOrderToSeries
    {
        private readonly string _specOrder;
        private readonly string _seriesName;

        public SpecOrderToSeries(string specOrder, string seriesName)
        {
            _specOrder = specOrder;
            _seriesName = seriesName;
        }

        public string SPEC_ORDER
        {
            get { return _specOrder; }
        }

        public string SERIES_NAME
        {
            get { return _seriesName; }
        }
    }
}