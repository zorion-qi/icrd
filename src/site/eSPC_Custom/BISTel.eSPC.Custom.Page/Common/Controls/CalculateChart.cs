using BISTel.eSPC.Common;
using BISTel.eSPC.Page.Common;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataAsyncHandler;
using BISTel.PeakPerformance.Client.DataHandler;
using Steema.TeeChart.Styles;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BISTel.eSPC.Custom.Page.Common.Controls
{
    public partial class CalculateChart : BasePageUCtrl
    {
        #region : Field

        CommonUtility _comUtil;
        SessionData _SessionData;
        MultiLanguageHandler _mlthandler;
        eSPCWebService.eSPCWebService _wsSPC;

        //private DataQuery.eSPCWebServiceAsync _wsAsync;

        DataSet _dsOcapComment = null;

        ChartInterface _ChartVariable = new ChartInterface();
        Initialization mInitialization;
        string mParamTypeCd = string.Empty;

        //2012-03-23 added by rachel -->
        //[SPC-659]
        BISTel.eSPC.Custom.Page.Report.CalSPCChartUC spcControlChart;

        LinkedList llstTmpOcapComment_Popup = null;
        DockForm chartForm = new DockForm();
        DockForm infoForm = new DockForm();
        Panel pnlProperty = new Panel();
        double _uclCal = 0.0d;
        double _lclCal = 0.0d;
        double _uslCal = 0.0d;
        double _lslCal = 0.0d;
        bool _uclVisible = false;
        bool _lclVisible = false;
        bool _uslVisible = false;
        bool _lslVisible = false;

        public LinkedList LlstTmpOcapComment_Popup
        {
            get { return llstTmpOcapComment_Popup; }
            set { llstTmpOcapComment_Popup = value; }
        }

        public string GROUP_NAME
        {
            get { return _sGroupName; }
            set { _sGroupName = value; }
        }

        public string AREA_RAWID
        {
            get { return _sAreaRawID; }
            set { _sAreaRawID = value; }
        }

        public string LINE_RAWID
        {
            get { return _sLineRawID; }
            set { _sLineRawID = value; }
        }
        public double UCL_CAL
        {
            get { return _uclCal; }
            set { _uclCal = value; }
        }

        public double LCL_CAL
        {
            get { return _lclCal; }
            set { _lclCal = value; }
        }

        public double USL_CAL
        {
            get { return _uslCal; }
            set { _uslCal = value; }
        }

        public double LSL_CAL
        {
            get { return _lslCal; }
            set { _lslCal = value; }
        }

        public bool UCL_VISIBLE
        {
            get { return _uclVisible; }
            set { _uclVisible = value; }
        }

        public bool LCL_VISIBLE
        {
            get { return _lclVisible; }
            set { _lclVisible = value; }
        }

        public bool USL_VISIBLE
        {
            get { return _uslVisible; }
            set { _uslVisible = value; }
        }

        public bool LSL_VISIBLE
        {
            get { return _lslVisible; }
            set { _lslVisible = value; }
        }

        MultiLanguageHandler _lang;

        public delegate void LinkTraceDataViewEventHandlerPopup(object sender, EventArgs e, LinkedList llstTraceLinkData);
        public event LinkTraceDataViewEventHandlerPopup linkTraceDataViewEventPopup;
        private string _sGroupName = string.Empty;
        private string _sAreaRawID;
        private string _sLineRawID;

        #endregion

        #region : Constructor

        public CalculateChart()
        {
            InitializeComponent();

            this.mInitialization = new Initialization();
            this._wsSPC = new WebServiceController<eSPCWebService.eSPCWebService>().Create();
            this._mlthandler = MultiLanguageHandler.getInstance();
            this._comUtil = new CommonUtility();
        }

        void spcControlChart_linkTraceDataViewEvent(object sender, EventArgs e, LinkedList llstTraceLinkData)
        {
            if (linkTraceDataViewEventPopup != null)
            {
                linkTraceDataViewEventPopup(this, null, llstTraceLinkData);
            }
        }

        void ChartViewPopup_CancelEvent(object sender)
        {
            //BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar.EESProgressBar.CloseProgress(this);
            //_wsSPC.CancelAsync(null);
        }

        #endregion

        #region : Initialization

        public void InitializePopup()
        {
            this._lang = MultiLanguageHandler.getInstance();

            this.InitializeLayout();
            this.InitializeCondition();

            //if (this.llstTmpOcapComment_Popup != null && this.llstTmpOcapComment_Popup.Count > 0)
            //{
            //    this.spcControlChart.LlstTmpOcapComment = this.llstTmpOcapComment_Popup;
            //}
        }

        public void InitializeCondition()
        {

            CreateChartDataTable _createChartDT = new CreateChartDataTable();

            try
            {
                double dSearchPeriod = double.NaN;

                //this.MsgShow(BasePageUCtrl.COMMON_MSG.Query_Data);

                this.bapSearch.Visible = true;
                if (this.ChartVariable.CHART_PARENT_MODE == CHART_PARENT_MODE.MODELING)
                {
                    ArrayList arrSearchCondition = this.mInitialization.GetSearchPeriod(Definition.PAGE_KEY_SPC_CONTROL_CHART_UC);
                    if (arrSearchCondition != null && arrSearchCondition.Count == 2)
                    {
                        string sSearchType = arrSearchCondition[0].ToString();
                        string sSearchValue = arrSearchCondition[1].ToString();

                        bool bResult = double.TryParse(sSearchValue, out dSearchPeriod);

                        if (bResult)
                        {
                            dSearchPeriod = 0 - dSearchPeriod;
                            if (sSearchType.ToUpper() == "DAY")
                            {
                                this.bDtStart.Value = ChartVariable.dateTimeEnd.AddDays(dSearchPeriod);
                                this.bDtEnd.Value = ChartVariable.dateTimeEnd;
                            }
                            else
                            {
                                this.bDtStart.Value = ChartVariable.dateTimeStart;
                                this.bDtEnd.Value = ChartVariable.dateTimeEnd;
                            }
                        }
                        else
                        {
                            this.bDtStart.Value = ChartVariable.dateTimeStart;
                            this.bDtEnd.Value = ChartVariable.dateTimeEnd;
                        }
                    }
                    else
                    {
                        this.bDtStart.Value = ChartVariable.dateTimeStart;
                        this.bDtEnd.Value = ChartVariable.dateTimeEnd;
                    }
                }
                else
                {
                    this.bDtStart.Value = ChartVariable.dateTimeStart;
                    this.bDtEnd.Value = ChartVariable.dateTimeEnd;
                }

                ChartVariable.dateTimeStart = this.bDtStart.Value;
                ChartVariable.dateTimeEnd = this.bDtEnd.Value;
                ChartVariable.searchPeriod = dSearchPeriod;

                if (ChartVariable.CHART_PARENT_MODE == CHART_PARENT_MODE.MODELING)
                {
                    if (string.IsNullOrEmpty(ChartVariable.MODEL_CONFIG_RAWID))
                    {
                        EESProgressBar.CloseProgress(this);
                        MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_SELECT_MODEL", null, null);
                        return;
                    }

                    //this.pnlChart.Controls.Clear();
                    ClearControls(this.pnlChart);
                    this.InitializeSPCChart();
                    return;
                }
                else
                {
                    //this.MsgShow("Drawing Chart... Can't Cancel!!!");

                    if (ChartVariable.llstInfoCondition[Definition.CONDITION_KEY_EQP_ID] != null)
                        ChartVariable.EQP_ID = _comUtil.GetConditionString(ChartVariable.llstInfoCondition, Definition.CONDITION_KEY_EQP_ID, Definition.CONDITION_KEY_EQP_ID);

                    if (ChartVariable.llstInfoCondition[Definition.CONDITION_KEY_PRODUCT_ID] != null)
                        ChartVariable.PRODUCT_ID = _comUtil.GetConditionString(ChartVariable.llstInfoCondition, Definition.CONDITION_KEY_PRODUCT_ID, Definition.CONDITION_KEY_PRODUCT_ID);

                    if (ChartVariable.llstInfoCondition[Definition.CONDITION_KEY_LOT_ID] != null)
                        ChartVariable.LOT_ID = _comUtil.GetConditionString(ChartVariable.llstInfoCondition, Definition.CONDITION_KEY_LOT_ID, Definition.CONDITION_KEY_LOT_ID);

                    if (ChartVariable.llstInfoCondition[Definition.CONDITION_KEY_OPERATION_ID] != null)
                        ChartVariable.OPERATION_ID = _comUtil.GetConditionString(ChartVariable.llstInfoCondition, Definition.CONDITION_KEY_OPERATION_ID, Definition.CONDITION_KEY_OPERATION_ID);

                    if (ChartVariable.llstInfoCondition[Definition.CONDITION_KEY_SUBSTRATE_ID] != null)
                        ChartVariable.SUBSTRATE_ID = _comUtil.GetConditionString(ChartVariable.llstInfoCondition, Definition.CONDITION_KEY_SUBSTRATE_ID, Definition.CONDITION_KEY_SUBSTRATE_ID);

                    _createChartDT.COMPLEX_YN = Definition.VARIABLE_Y;

                    ChartVariable.lstDefaultChart.Clear();
                    ChartVariable.lstDefaultChart = CommonPageUtil.DefaultChartSplit(ChartVariable.DEFAULT_CHART);

                    //this.pnlChart.Controls.Clear();
                    ClearControls(this.pnlChart);
                    this.InitializeSPCChart();
                }

            }
            catch (Exception ex)
            {
                this.MsgClose();
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
            finally
            {
                _createChartDT = null;
                EESProgressBar.CloseProgress(this);
            }

        }

        public void InitializeLayout()
        {
            this.Title = this._mlthandler.GetVariable(Definition.TITLE_SPC_CHART);
            //this.dockPanel1.DockPaneCaptionFactory = new DockPaneCaptionFactory();
            //this.dockPanel1.AutoHideStripFactory = new AutoHideStripFactory();

            chartForm.CloseButton = false;
            chartForm.DockHandler.TabText = "SPC Chart";
            chartForm.Dock = DockStyle.Fill;
            chartForm.PnlTop.Visible = false;

            infoForm.DockHandler.TabText = "Chart Data Informations";
            infoForm.Dock = DockStyle.Fill;
        }

        public void ClearControls(Control ctrl)
        {
            if (ctrl.Controls.Count > 0)
            {
                for (int i = ctrl.Controls.Count - 1; i >= 0; i--)
                {
                    ctrl.Controls[i].Dispose();
                }
            }
        }

        public void InitializeSPCChart()
        {
            this.spcControlChart = new BISTel.eSPC.Custom.Page.Report.CalSPCChartUC();

            spcControlChart.URL = this.URL;
            spcControlChart.sessionData = this.SessionData;

            //added by enkim 2012.10.05 SPC-910
            LinkedList lnkTemp = new LinkedList();
            lnkTemp.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, ChartVariable.MODEL_CONFIG_RAWID);
            spcControlChart.isNormalChart = _wsSPC.GetUseNormalValuebyChartID(lnkTemp.GetSerialData());
            //added end SPC-910
            spcControlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            //spcControlChart.BorderStyle = BorderStyle.FixedSingle;
            spcControlChart.ChartVariable = ChartVariable;
            spcControlChart.Height = this.pnlChart.Height;
            spcControlChart.CHART_MODE = ChartVariable.CHART_PARENT_MODE;
            spcControlChart.ParamTypeCD = this.mParamTypeCd;
            spcControlChart.GROUP_NAME = this._sGroupName;
            spcControlChart.LINE_RAWID = this._sLineRawID;
            spcControlChart.AREA_RAWID = this._sAreaRawID;
            spcControlChart.ChartVariable.dateTimeStart = this.bDtStart.Value;
            spcControlChart.ChartVariable.dateTimeEnd = this.bDtEnd.Value;

            LinkedList _llstSearchCondition = new LinkedList();
            _llstSearchCondition.Add(Definition.CONDITION_KEY_START_DTTS, CommonPageUtil.StartDate(this.bDtStart.Value.ToString(Definition.DATETIME_FORMAT)));
            _llstSearchCondition.Add(Definition.CONDITION_KEY_END_DTTS, CommonPageUtil.EndDate(this.bDtEnd.Value.ToString(Definition.DATETIME_FORMAT)));
            _llstSearchCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, ChartVariable.MODEL_CONFIG_RAWID);
            if (!string.IsNullOrEmpty(ChartVariable.CONTEXT_LIST))
            {
                _llstSearchCondition.Add(Definition.CONDITION_KEY_CONTEXT_KEY_LIST, ChartVariable.CONTEXT_LIST);
            }

            if (this.mParamTypeCd == "MET")
            {
                spcControlChart.ISMETCHARTPOPUP = true;
            }
            else
            {
                spcControlChart.ISPOPUP = true;
            }
            if (this.llstTmpOcapComment_Popup != null && this.llstTmpOcapComment_Popup.Count > 0)
            {
                spcControlChart.LlstTmpOcapComment = this.llstTmpOcapComment_Popup;
            }

            spcControlChart.USL_CAL = this.USL_CAL;
            spcControlChart.LSL_CAL = this.LSL_CAL;
            spcControlChart.UCL_CAL = this.UCL_CAL;
            spcControlChart.LCL_CAL = this.LCL_CAL;
            spcControlChart.USL_VISIBLE = this.USL_VISIBLE;
            spcControlChart.LSL_VISIBLE = this.LSL_VISIBLE;
            spcControlChart.UCL_VISIBLE = this.UCL_VISIBLE;
            spcControlChart.LCL_VISIBLE = this.LCL_VISIBLE;

            spcControlChart.InitializeCommon();
            spcControlChart.SearchDataCall(_llstSearchCondition);

            this.pnlChart.Controls.Add(spcControlChart);
            this.pnlProperty.Controls.Add(spcControlChart.PageUCtrl);

            spcControlChart.linkTraceDataViewEvent += new Report.CalSPCChartUC.LinkTraceDataViewEventHandler(spcControlChart_linkTraceDataViewEvent);
            this.bDtStart.Value = spcControlChart.ChartVariable.dateTimeStart;
            this.bDtEnd.Value = spcControlChart.ChartVariable.dateTimeEnd;

            spcControlChart.ProgressBarClose();
        }

        #endregion



        #region : Popup Logic

        private void CallDataTrxData()
        {
            DataSet _ds = null;
            //if (_wsAsync == null) _wsAsync = new DataQuery.eSPCWebServiceAsync();

            DataTable _dtChartData = new DataTable();
            DataTable _dtParsingChartData = new DataTable();
            DataSet selectedCahrtData = new DataSet();
            CreateChartDataTable _createChartDT = new CreateChartDataTable();

            try
            {
                LinkedList _llstSearchCondition = new LinkedList();
                _llstSearchCondition.Add(Definition.CONDITION_KEY_START_DTTS, CommonPageUtil.StartDate(this.bDtStart.Value.ToString(Definition.DATETIME_FORMAT)));
                _llstSearchCondition.Add(Definition.CONDITION_KEY_END_DTTS, CommonPageUtil.EndDate(this.bDtEnd.Value.ToString(Definition.DATETIME_FORMAT)));
                _llstSearchCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, ChartVariable.MODEL_CONFIG_RAWID);
                if (!string.IsNullOrEmpty(ChartVariable.CONTEXT_LIST))
                    _llstSearchCondition.Add(Definition.CONDITION_KEY_CONTEXT_KEY_LIST, ChartVariable.CONTEXT_LIST);

                //Louis >> Cancle기능 추가
                EESProgressBar.ShowProgress(this, this._lang.GetMessage(Definition.LOADING_DATA), true);

                AsyncCallHandler ach = new AsyncCallHandler(EESProgressBar.AsyncCallManager);

                object objDataSet = ach.SendWait(_wsSPC, "GetSPCControlChartData", new object[] { _llstSearchCondition.GetSerialData() });

                EESProgressBar.CloseProgress(this);
                //
                //_ds = _wsSPC.GetSPCControlChartData(_llstSearchCondition.GetSerialData());

                if (objDataSet != null)
                {
                    _ds = (DataSet)objDataSet;
                }
                else
                {

                    MSGHandler.DisplayMessage(MSGType.Warning, $"Chart:{ChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");
                    return;
                }


                //_ds = dsCallDataTrxData(_ds, _llstSearchCondition);
                //if(_ds == null) return;

                ChartVariable.dateTimeStart = this.bDtStart.Value;
                ChartVariable.dateTimeEnd = this.bDtEnd.Value;

                if (DataUtil.IsNullOrEmptyDataSet(_ds))
                {
                    //this.MsgClose();

                    MSGHandler.DisplayMessage(MSGType.Warning, $"Chart:{ChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");
                    //this.pnlChart.Controls.Clear();
                    ClearControls(this.pnlChart);
                }
                else
                {
                    this.MsgShow("Drawing Chart... Can't Cancel!!!");

                    if (this.ParamTypeCD == "MET")
                    {
                        _dtParsingChartData = CommonPageUtil.CLOBnBLOBParsing(_ds, _llstSearchCondition, false);
                    }
                    else
                    {
                        _dtParsingChartData = CommonPageUtil.CLOBnBLOBParsingRaw(_ds, _llstSearchCondition, false, false);
                    }

                    string filter = string.Format("time >= '{0}' AND time <= '{1}'", this.bDtStart.Value.ToString(Definition.DATETIME_FORMAT), this.bDtEnd.Value.ToString(Definition.DATETIME_FORMAT));

                    DataRow[] selectedChartRow = _dtParsingChartData.Select(filter, "time");

                    if (selectedChartRow.Length > 0)
                    {
                        selectedCahrtData.Merge(selectedChartRow);
                        _dtChartData = selectedCahrtData.Tables[0].Copy();
                    }

                    if (_dtParsingChartData != null)
                    {
                        _dtParsingChartData.Dispose();
                        MemoryTool.DataSetRelease(ref selectedCahrtData);
                    }

                    if (!DataUtil.IsNullOrEmptyDataTable(_dtChartData))
                    {
                        _dtChartData = DataUtil.DataTableImportRow(_dtChartData.Select(null, Definition.CHART_COLUMN.TIME));
                        ChartVariable.DEFAULT_CHART = _dtChartData.Rows[0][COLUMN.DEFAULT_CHART_LIST].ToString();
                        ChartVariable.MAIN_YN = _dtChartData.Rows[0][COLUMN.MAIN_YN].ToString();
                        //ChartVariable.complex_yn = _dtChartData.Rows[0][COLUMN.COMPLEX_YN].ToString();
                        ChartVariable.complex_yn = "Y";
                        ChartVariable.CHART_PARENT_MODE = CHART_PARENT_MODE.SPC_CONTROL_CHART;
                        ChartVariable.dtResource = _dtChartData;
                        _createChartDT.COMPLEX_YN = ChartVariable.complex_yn;
                        ChartVariable.dtParamData = _createChartDT.GetMakeDataTable(_dtChartData);
                        ChartVariable.lstRawColumn = _createChartDT.lstRawColumn;
                        ChartVariable.lstDefaultChart.Clear();
                        ChartVariable.lstDefaultChart = CommonPageUtil.DefaultChartSplit(ChartVariable.DEFAULT_CHART);

                        List<string> rawIDs = new List<string>();
                        if (_dtChartData.Columns.Contains(Definition.CHART_COLUMN.OCAP_RAWID))
                        {
                            bool bRawOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.RAW_OCAP_LIST);
                            bool bMeanOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.MEAN_OCAP_LIST);
                            bool bStdOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.STDDEV_OCAP_LIST);
                            bool bRangeOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.RANGE_OCAP_LIST);
                            bool bMaOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.MA_OCAP_LIST);
                            bool bMsOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.MSD_OCAP_LIST);
                            bool bMrOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.MR_OCAP_LIST);
                            bool bEwmaMeanOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST);
                            bool bEwmaStdOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST);
                            bool bEwmaRangeOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST);

                            foreach (DataRow dr in _dtChartData.Rows)
                            {
                                string rawid = dr[Definition.CHART_COLUMN.OCAP_RAWID].ToString();

                                string sTemp = rawid.Replace(";", "");

                                if (sTemp.Length > 0)
                                {
                                    string[] ids = rawid.Split(';');
                                    foreach (string id in ids)
                                    {
                                        if (string.IsNullOrEmpty(id))
                                            continue;
                                        if (!rawIDs.Contains(id))
                                            rawIDs.Add(id);
                                    }
                                }

                                if (bRawOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "").Replace(";", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Replace(";", "^").Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bMeanOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.MEAN_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bStdOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.STDDEV_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bRangeOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.RANGE_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bMaOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.MA_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bMsOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.MSD_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bMrOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.MR_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bEwmaMeanOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bEwmaStdOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bEwmaRangeOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }
                            }
                            if (rawIDs.Count == 0)
                                rawIDs.Add("");

                            LinkedList llstTmpOcapComment = new LinkedList();
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_OOC_TRX_SPC_RAWID, rawIDs.ToArray());
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_START_DTTS, (this.bDtStart.Value.AddHours(-12)).ToString(Definition.DATETIME_FORMAT_MS));
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_END_DTTS, (this.bDtEnd.Value.AddHours(12)).ToString(Definition.DATETIME_FORMAT_MS));

                            byte[] baData = llstTmpOcapComment.GetSerialData();

                            //_dsOcapComment = _wsSPC.GetOCAPCommentList(rawIDs.ToArray());
                            _dsOcapComment = _wsSPC.GetOCAPCommentList_New(baData);
                            ChartVariable.dtOCAP = _dsOcapComment.Tables[0];

                            this.llstTmpOcapComment_Popup = llstTmpOcapComment;
                        }

                        //ChartVariable.lstDefaultChart = CommonPageUtil.DefaultChartSplit(Definition.INITIAL_DISPLAY_CHART);
                        //ChartVariable.lstDefaultChart = CommonPageUtil.DefaultChartSplit(this._mlthandler.GetVariable(Definition.VARIABLE_SPC_INITIAL_DISPLAY_CHART));
                    }
                    //this.pnlChart.Controls.Clear();
                    ClearControls(this.pnlChart);
                    this.InitializeSPCChart();
                    EESProgressBar.CloseProgress(this);
                }


                //this.pnlChart.Controls.Clear();
                //this.InitializeSPCChart();

            }
            catch (Exception ex)
            {
                EESProgressBar.CloseProgress(this);
                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    MSGHandler.DisplayMessage(MSGType.Error, ex.Message, null, null, true);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                    MSGHandler.DisplayMessage(MSGType.Error, ex.Message, null, null, true);
                }
                //MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
            finally
            {
                if (_createChartDT != null) _createChartDT = null;
                if (_dtChartData != null) _dtChartData.Dispose();
                if (_ds != null) _ds.Dispose();

                EESProgressBar.CloseProgress(this);
            }
        }

        #endregion

        #region :: Button Event & Method

        private void bbtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (bDtStart.Value > bDtEnd.Value)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHECK_PERIOD", null, null);
                    return;
                }
                //this.pnlChart.Controls.Clear();
                ClearControls(this.pnlChart);
                ClearControls(this.pnlProperty);
                this.InitializeSPCChart();
                //this.MsgClose();
            }
            catch (Exception ex)
            {
                EESProgressBar.CloseProgress(this);
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
            }
        }

        private void ReleaseChartData()
        {
            if (pnlChart.Controls.Count > 0)
            {
                if (this.spcControlChart != null)
                {
                    spcControlChart.linkTraceDataViewEvent -= new Report.CalSPCChartUC.LinkTraceDataViewEventHandler(spcControlChart_linkTraceDataViewEvent);
                    spcControlChart.GetDirtyStatus();
                }
            }

            //modified by enkim 2012.05.14 SPC-851
            if (this._dsOcapComment != null)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataSetRelease(ref this._dsOcapComment);
            }

            if (this._ChartVariable != null)
            {
                this._ChartVariable.ReleaseChartData();
                this._ChartVariable = null;
            }
            //modified end SPC-851
        }
        //<--
        #endregion

        //SPC-678 Start by Louis
        private void CallDataTrxDataFirst(double dSearchPeriod)
        {
            DataSet _ds = null;
            //if (_wsAsync == null) _wsAsync = new DataQuery.eSPCWebServiceAsync();

            DataTable _dtChartData = new DataTable();
            CreateChartDataTable _createChartDT = new CreateChartDataTable();
            try
            {
                LinkedList _llstSearchCondition = new LinkedList();
                _llstSearchCondition.Add(Definition.CONDITION_KEY_START_DTTS, CommonPageUtil.StartDate(this.bDtStart.Value.ToString(Definition.DATETIME_FORMAT)));
                _llstSearchCondition.Add(Definition.CONDITION_KEY_END_DTTS, CommonPageUtil.EndDate(this.bDtEnd.Value.ToString(Definition.DATETIME_FORMAT)));
                _llstSearchCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, ChartVariable.MODEL_CONFIG_RAWID);
                if (!string.IsNullOrEmpty(ChartVariable.CONTEXT_LIST))
                    _llstSearchCondition.Add(Definition.CONDITION_KEY_CONTEXT_KEY_LIST, ChartVariable.CONTEXT_LIST);

                //Louis >> Cancle기능 추가
                EESProgressBar.ShowProgress(this, this._lang.GetMessage(Definition.LOADING_DATA), true);

                AsyncCallHandler ach = new AsyncCallHandler(EESProgressBar.AsyncCallManager);

                object objDataSet = ach.SendWait(_wsSPC, "GetSPCControlChartData", new object[] { _llstSearchCondition.GetSerialData() });

                EESProgressBar.CloseProgress(this);
                //
                //_ds = _wsSPC.GetSPCControlChartData(_llstSearchCondition.GetSerialData());

                if (objDataSet != null)
                {
                    _ds = (DataSet)objDataSet;
                }
                else
                {
                    MSGHandler.DisplayMessage(MSGType.Warning, $"Chart:{ChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");
                    return;
                }


                //_ds = dsCallDataTrxData(_ds, _llstSearchCondition);
                //if(_ds == null) return;

                ChartVariable.dateTimeStart = this.bDtStart.Value;
                ChartVariable.dateTimeEnd = this.bDtEnd.Value;

                if (DataUtil.IsNullOrEmptyDataSet(_ds))
                {
                    //this.MsgClose();

                    DataSet DTTSTemp = _wsSPC.GetLastTRXDataDTTs(ChartVariable.MODEL_CONFIG_RAWID);

                    string temp = "";
                    foreach (DataRow dr in DTTSTemp.Tables[0].Rows)
                    {
                        temp = dr[0].ToString();
                    }

                    if (temp.Length != 0)
                    {
                        foreach (DataRow dr in DTTSTemp.Tables[0].Rows)
                        {
                            DateTime dt = (DateTime)dr[0];
                            this.bDtEnd.Value = dt;

                            if (!double.IsNaN(dSearchPeriod))
                            {
                                this.bDtStart.Value = dt.AddDays(dSearchPeriod);
                            }
                            else
                            {
                                this.bDtStart.Value = dt.AddDays(-7);
                            }
                        }
                        this.CallDataTrxData();
                    }
                    else
                    {
                        MSGHandler.DisplayMessage(MSGType.Warning, $"Chart:{ChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");
                        return;
                    }


                }
                else
                {
                    this.MsgShow("Drawing Chart... Can't Cancel!!!");

                    if (this.ParamTypeCD == "MET")
                        _dtChartData = CommonPageUtil.CLOBnBLOBParsing(_ds, _llstSearchCondition, false);
                    else
                        _dtChartData = CommonPageUtil.CLOBnBLOBParsingRaw(_ds, _llstSearchCondition, false, false);

                    if (!DataUtil.IsNullOrEmptyDataTable(_dtChartData))
                    {
                        _dtChartData = DataUtil.DataTableImportRow(_dtChartData.Select(null, Definition.CHART_COLUMN.TIME));
                        ChartVariable.DEFAULT_CHART = _dtChartData.Rows[0][COLUMN.DEFAULT_CHART_LIST].ToString();
                        ChartVariable.MAIN_YN = _dtChartData.Rows[0][COLUMN.MAIN_YN].ToString();
                        //ChartVariable.complex_yn = _dtChartData.Rows[0][COLUMN.COMPLEX_YN].ToString();
                        ChartVariable.complex_yn = "Y";
                        ChartVariable.CHART_PARENT_MODE = CHART_PARENT_MODE.SPC_CONTROL_CHART;
                        ChartVariable.dtResource = _dtChartData;
                        _createChartDT.COMPLEX_YN = ChartVariable.complex_yn;
                        ChartVariable.dtParamData = _createChartDT.GetMakeDataTable(_dtChartData);
                        ChartVariable.lstRawColumn = _createChartDT.lstRawColumn;
                        ChartVariable.lstDefaultChart.Clear();
                        ChartVariable.lstDefaultChart = CommonPageUtil.DefaultChartSplit(ChartVariable.DEFAULT_CHART);

                        List<string> rawIDs = new List<string>();
                        if (_dtChartData.Columns.Contains(Definition.CHART_COLUMN.OCAP_RAWID))
                        {
                            bool bRawOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.RAW_OCAP_LIST);
                            bool bMeanOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.MEAN_OCAP_LIST);
                            bool bStdOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.STDDEV_OCAP_LIST);
                            bool bRangeOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.RANGE_OCAP_LIST);
                            bool bMaOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.MA_OCAP_LIST);
                            bool bMsOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.MSD_OCAP_LIST);
                            bool bMrOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.MR_OCAP_LIST);
                            bool bEwmaMeanOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST);
                            bool bEwmaStdOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST);
                            bool bEwmaRangeOcap = _dtChartData.Columns.Contains(Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST);

                            foreach (DataRow dr in _dtChartData.Rows)
                            {
                                string rawid = dr[Definition.CHART_COLUMN.OCAP_RAWID].ToString();

                                string sTemp = rawid.Replace(";", "");

                                if (sTemp.Length > 0)
                                {
                                    string[] ids = rawid.Split(';');
                                    foreach (string id in ids)
                                    {
                                        if (string.IsNullOrEmpty(id))
                                            continue;
                                        if (!rawIDs.Contains(id))
                                            rawIDs.Add(id);
                                    }
                                }

                                if (bRawOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "").Replace(";", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Replace(";", "^").Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bMeanOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.MEAN_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bStdOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.STDDEV_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bRangeOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.RANGE_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bMaOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.MA_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bMsOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.MSD_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bMrOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.MR_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bEwmaMeanOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bEwmaStdOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }

                                if (bEwmaRangeOcap)
                                {
                                    rawid = dr[Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST].ToString();

                                    sTemp = rawid.Replace("^", "");
                                    if (sTemp.Length > 0)
                                    {
                                        string[] ids = rawid.Split('^');
                                        foreach (string id in ids)
                                        {
                                            if (string.IsNullOrEmpty(id))
                                                continue;
                                            if (!rawIDs.Contains(id))
                                                rawIDs.Add(id);
                                        }
                                    }
                                }
                            }
                            if (rawIDs.Count == 0)
                                rawIDs.Add("");

                            LinkedList llstTmpOcapComment = new LinkedList();
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_OOC_TRX_SPC_RAWID, rawIDs.ToArray());
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_START_DTTS, (this.bDtStart.Value.AddHours(-12)).ToString(Definition.DATETIME_FORMAT_MS));
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_END_DTTS, (this.bDtEnd.Value.AddHours(12)).ToString(Definition.DATETIME_FORMAT_MS));

                            byte[] baData = llstTmpOcapComment.GetSerialData();

                            //_dsOcapComment = _wsSPC.GetOCAPCommentList(rawIDs.ToArray());
                            _dsOcapComment = _wsSPC.GetOCAPCommentList_New(baData);
                            ChartVariable.dtOCAP = _dsOcapComment.Tables[0];

                            this.llstTmpOcapComment_Popup = llstTmpOcapComment;

                        }

                        //ChartVariable.lstDefaultChart = CommonPageUtil.DefaultChartSplit(Definition.INITIAL_DISPLAY_CHART);
                        //ChartVariable.lstDefaultChart = CommonPageUtil.DefaultChartSplit(this._mlthandler.GetVariable(Definition.VARIABLE_SPC_INITIAL_DISPLAY_CHART));
                    }
                    //this.pnlChart.Controls.Clear();
                    ClearControls(this.pnlChart);
                    this.InitializeSPCChart();
                    EESProgressBar.CloseProgress(this);
                }


                //this.pnlChart.Controls.Clear();
                //this.InitializeSPCChart();

            }
            catch (Exception ex)
            {
                EESProgressBar.CloseProgress(this);
                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    MSGHandler.DisplayMessage(MSGType.Error, ex.Message, null, null, true);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                    MSGHandler.DisplayMessage(MSGType.Error, ex.Message, null, null, true);
                }
                //MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
            finally
            {
                if (_createChartDT != null) _createChartDT = null;
                if (_dtChartData != null) _dtChartData.Dispose();
                if (_ds != null) _ds.Dispose();

                EESProgressBar.CloseProgress(this);
            }
        }
        //SPC-678 end

        #region : Public

        public ChartInterface ChartVariable
        {
            get { return _ChartVariable; }
            set { _ChartVariable = value; }
        }

        public SessionData SessionData
        {
            get { return _SessionData; }
            set { _SessionData = value; }
        }

        public string ParamTypeCD
        {
            get { return this.mParamTypeCd; }
            set { this.mParamTypeCd = value; }
        }

        #endregion
    }
}
