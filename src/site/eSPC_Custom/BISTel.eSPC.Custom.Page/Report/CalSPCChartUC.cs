using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using BISTel.eSPC.Page.Common.Popup;
using BISTel.eSPC.Page.Report.Popup;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Statistics.Algorithm.Stat;

using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;
using BISTel.PeakPerformance.Client.DataHandler;
using BISTel.PeakPerformance.Client.DataAsyncHandler;
using BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar;

using BISTel.eSPC.Common;
using BISTel.eSPC.Page.Common;
using BISTel.eSPC.FacadeCallWS.eSPCWebService;

using Steema.TeeChart.Tools;
using Steema.TeeChart.Styles;
using System.Threading.Tasks;
using static BISTel.PeakPerformance.Client.CommonLibrary.LogHandler;
using System.Threading;
using BISTel.PeakPerformance.Client.Customizing.DefaultPlugIn.MoreInformation;
using BISTel.eSPC.Condition.ATT.Report;
using BISTel.eSPC.Custom.Page.Common;

namespace BISTel.eSPC.Custom.Page.Report
{
    public partial class CalSPCChartUC : BasePageUCtrl
    {

        #region ::: Field

        eSPCWebService.eSPCWebService _wsSPC = null;
        BSpreadUtility mBSpreadUtil;
        Initialization mInitialization;
        MultiLanguageHandler mMHandler;

        CommonUtility mComUtil;
        ChartUtility mChartUtil;
        ChartInterface mChartVariable;
        //ChartInformationV2 mChartInfomationUI;
        CHART_PARENT_MODE mChartMode = CHART_PARENT_MODE.SPC_CONTROL_CHART;

        DataTableGroupBy mDTGroupBy = new DataTableGroupBy();
        DataSet mDSChart = null;
        DataSet mDSOCAPValue = null;
        DataSet _dsOcapComment = null;
        DataTable dtToggleInfo = null;

        LinkedList mllstSearchCondition = new LinkedList();
        LinkedList mllstChartSearchData = new LinkedList();
        LinkedList mllstChart = new LinkedList();
        LinkedList mllstChartSeriesVisibleType = null;
        LinkedList llstTmpOcapComment = null;
        LinkedList llstContextList = null;
        List<Task> _controlTasks = null;

        SourceDataManager _dataManager = null;
        SPCStruct.ChartContextInfo strucContextinfo;
        BasePageUCtrl basePageUCtrl;
        UIMoreInfo uiMoreInfo;
        PropertyGrid propertyGrid;
        SPCDataInfoForRaw dataInfoForRaw;
        SPCDataInfoForStats dataInfoForStats;
        SeriesToolTip _stt;

        int iValueIndex = -1;

        string mSite = string.Empty;
        string mFab = string.Empty;
        string mLineRawID = string.Empty;
        string mLine = string.Empty;
        string mAreaRawID = string.Empty;
        string mArea = string.Empty;
        string mStartTime = string.Empty;
        string mEndTime = string.Empty;
        string mParamTypeCd = string.Empty;
        string mEQPModel = string.Empty;
        string sChartID = string.Empty;

        string _sOCAPComment = string.Empty;
        string _sOCAPRawIDURL = string.Empty;
        bool mApplyRestric = false;
        //added by enkim 2012.10.05 SPC-910
        bool _isNormalChart = false;
        bool _isPassedComp = true;

        DataTable mDTContext;
        DataTable mDTCustomContext;
        DataSet _ds = null;
        bool isRawClick = false;
        DataTable _dtOCAPData = null;
        //bool _isURLOPen = false;

        private CalBaseChart clickedChart = null;
        private Series clickedSeries = null;
        private int clickedIndex = -1;

        private bool includingToggleData = false;

        private SeriesGroupingAndFilteringPopup filteringPopup = null;
        private bool isFiltered = false;
        private DataSet filteredRawData = null;

        public delegate void LinkTraceDataViewEventHandler(object sender, EventArgs e, LinkedList llstTraceLinkData);
        public delegate void AddPanelControl_Involk(CalDefaultChart chartBase);
        public event LinkTraceDataViewEventHandler linkTraceDataViewEvent;

        GrouperAndFilter _grouperAndFilter = new GrouperAndFilter();

        bool isMETChartPage = false;
        bool isMETChartPopUp = false;
        bool isPopup = false;
        private string _sGroupName;
        private bool _bUseComma;
        private bool _isDataLimitApplied = false; //SPC-1605, data limit 기능이 적용되었는지 여부
        Dictionary<string, object> _dicCopiedVariables; //SPC-1605, data limit 적용 시 기존 변수값들 저장소.
        bool _usePmRecalculation = false;
        CommonSPCStat comSPCStat;
        double _uclCal = 0.0d;
        double _lclCal = 0.0d;
        double _uslCal = 0.0d;
        double _lslCal = 0.0d;
        bool _uclVisible = false;
        bool _lclVisible = false;
        bool _uslVisible = false;
        bool _lslVisible = false;
        #endregion


        #region ::: Properties
        public LinkedList LlstTmpOcapComment
        {
            get { return llstTmpOcapComment; }
            set { llstTmpOcapComment = value; }
        }

        public BasePageUCtrl PageUCtrl
        {
            get { return this.basePageUCtrl; }
        }

        public LinkedList llstSearchCondition
        {
            set
            {
                this.mllstSearchCondition = value;
            }
            get
            {
                return this.mllstSearchCondition;
            }
        }

        public CHART_PARENT_MODE CHART_MODE
        {
            get { return this.mChartMode; }
            set { this.mChartMode = value; }
        }

        public ChartInterface ChartVariable
        {
            get { return this.mChartVariable; }
            set { this.mChartVariable = value; }
        }

        public string ParamTypeCD
        {
            get { return this.mParamTypeCd; }
            set { this.mParamTypeCd = value; }
        }

        //added by enkim 2012.10.05 SPC-910
        public bool isNormalChart
        {
            get { return this._isNormalChart; }
            set { this._isNormalChart = value; }
        }
        //added end SPC-910

        public string GROUP_NAME
        {
            get { return _sGroupName; }
            set { _sGroupName = value; }
        }

        public string AREA_RAWID
        {
            get { return mAreaRawID; }
            set { mAreaRawID = value; }
        }

        public string LINE_RAWID
        {
            get { return mLineRawID; }
            set { mLineRawID = value; }
        }

        public bool ISMETCHARTPOPUP
        {
            get { return this.isMETChartPopUp; }
            set { this.isMETChartPopUp = value; }
        }

        public bool ISPOPUP
        {
            get { return this.isPopup; }
            set { this.isPopup = value; }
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

        #endregion


        #region ::: Contructor & Initialization

        public CalSPCChartUC()
        {
            this.InitializeComponent();
        }

        public void InitializeCommon()
        {
            this.mComUtil = new CommonUtility();
            this.mBSpreadUtil = new BSpreadUtility();
            this.mMHandler = MultiLanguageHandler.getInstance();
            this._wsSPC = new WebServiceController<eSPCWebService.eSPCWebService>().Create();
            this.mInitialization = new Initialization();
            this._dataManager = new SourceDataManager();
            this.mInitialization.InitializePath();
            this.mChartUtil = new ChartUtility();
            this.strucContextinfo = new SPCStruct.ChartContextInfo();
            this._usePmRecalculation = bool.Parse(mComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", true));
            this.comSPCStat = new CommonSPCStat();

            this.InitializeLayout();
            this.InitializeDataButton();
            this.InitializeCode();
        }


        public void InitializePage()
        {
            if (propertyGrid == null)
            {
                propertyGrid = new PropertyGrid();
                dataInfoForRaw = new SPCDataInfoForRaw();
                dataInfoForStats = new SPCDataInfoForStats();
                this.InitalizePropertyGridItem();
            }

            if (ChartVariable == null)
            {
                this.ProcessLink();
            }
            else
            {
                for (int i = 0; i < this.bbtnListChart.Items.Count; i++)
                {
                    if (CHART_MODE == CHART_PARENT_MODE.SPC_CONTROL_CHART)
                    {
                        if ((this.bbtnListChart.Items[i].Name.ToUpper() == Definition.ButtonKey.CUSTOM_CONTEXT && ChartVariable.MAIN_YN != "Y"))
                            this.bbtnListChart.Items[i].Visible = false;                       
                    }
                    else
                    {
                    }
                }


                this.iValueIndex = -1;
                this.mllstChart.Clear();
                this.mllstChart = GetDefaultChart();
                this.InitializeChartSeriesVisibleType();
                this.InitializeChart();

                CalBaseChart baseChart = this.FindFirstChart();
                this.SetPropertyModelInfomation(baseChart, null);
                this.InvokeMoreInfomation(baseChart);

                if (this.includingToggleData)
                    this.RefreshTogglePoint();

                if (!this.includingToggleData && this.mChartVariable != null && this.mChartVariable.OCAPRawID.Length > 0)
                {
                    this.FindSelectedOCAP();
                }
            }
        }

        /// <summary>
        /// If this page opened by URL link, it read condition of parameters of the requested URL and display chart
        /// Ex : http://192.168.1.94/ees/EES.application?func=TRACE_DATA&queryxml=<ees><page_info><dll>eFDC/BISTel.eFDC.Page.dll</dll><class>BISTel.eFDC.Page.Report.TraceDataViewPUC</class><page>TraceDataViewPUC</page><pageTitle>TraceData</pageTitle><page_type>link</page_type></page_info><request><EQP_ID><value>vFAB_EQ_02</value></EQP_ID><MODULE_ID><value>vFAB_SITE/vFAB_FAB/vFAB_LINE/AREA1:vFAB_EQ_02</value></MODULE_ID><DCP_ID><value>vFAB_EQ_02_DCP</value></DCP_ID><RECIPE_ID><value>2798</value></RECIPE_ID><STEP_ID><value></value></STEP_ID><PARAMETER_ID><value>DATA_QUALITY_1</value></PARAMETER_ID><LOT_ID><value>LOT000000020000</value></LOT_ID><TRACE_DATE><value>2009-09-10 10:59:00</value></TRACE_DATE></request></ees>
        /// </summary>
        private void ProcessLink()
        {
            try
            {
                if (!GlobalDefinition.PassData.ContainsKey("queryxml"))
                {
                    return;
                }

                // Parse queryxml
                XmlDocument queryXml = new XmlDocument();
                string tempXml = GlobalDefinition.PassData["queryxml"];
                GlobalDefinition.PassData.Clear();
                queryXml.LoadXml(tempXml);

                //TraceDataViewLinkData linkData = new TraceDataViewLinkData(queryXml);

                XmlElement linkData = queryXml.DocumentElement;
                XmlNode requestInfo = linkData.GetElementsByTagName("request")[0];
                XmlNode xNodeModelConfigRawID = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.MODEL_CONFIG_RAWID)[0];                

                //SPC-1552, kblee, OCAP이 아닐 때의 URL 처리
                XmlNode xNodeMode = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.MODE)[0];
                string sMode = "";

                if (xNodeMode != null)
                {
                    sMode = xNodeMode.InnerText;
                }

                //SPC-1552, kblee, OCAP link와 Normal link 구분.
                if (sMode.ToUpper().Equals(Definition.URL_LINK_CODE.MESSAGE_MODE_NORMAL))
                {
                    ProcessLink_NormalMode(requestInfo);
                }
                else
                {
                    if (xNodeModelConfigRawID != null)
                    {
                        XmlNode xNodeOCAPRawID = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.OCAP_RAWID)[0];
                        XmlNode xNodeOCAPDtts = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.OCAP_DTTS)[0];
                        string sModelConfigRawID = xNodeModelConfigRawID.InnerText;
                        string sOCAPRawID = xNodeOCAPRawID.InnerText;
                        string sOCAPDtts = xNodeOCAPDtts.InnerText;
                        //MSGHandler.DisplayMessage(MSGType.Information, sModelConfigRawID + "^" + sOCAPRawID + "^" + sOCAPDtts);

                        LinkedList lnkListConditionFromURL = new LinkedList();

                        if (sModelConfigRawID.Length > 0)
                        {
                            DataTable dt = new DataTable();

                            dt.Columns.Add(Definition.DynamicCondition_Condition_key.VALUEDATA, typeof(string));
                            dt.Columns.Add(Definition.DynamicCondition_Condition_key.DISPLAYDATA, typeof(string));

                            DataRow dr = null;
                            dr = dt.NewRow();
                            dr[Definition.DynamicCondition_Condition_key.VALUEDATA] = Definition.DynamicCondition_Search_key.CHART_ID;
                            dr[Definition.DynamicCondition_Condition_key.DISPLAYDATA] = sModelConfigRawID.Trim();
                            dt.Rows.Add(dr);

                            lnkListConditionFromURL.Add(Definition.DynamicCondition_Search_key.CHART_ID, dt);
                        }

                        if (sOCAPRawID.Length > 0)
                        {
                            this._sOCAPRawIDURL = sOCAPRawID;
                        }

                        if (sOCAPDtts.Length > 0)
                        {
                            String sStartTime = DateTime.Parse(sOCAPDtts).AddHours(-12.0).ToString(Definition.DATETIME_FORMAT);
                            String sEndTime = DateTime.Parse(sOCAPDtts).AddHours(12.0).ToString(Definition.DATETIME_FORMAT);

                            DataTable dtStartValue = DCUtil.MakeDataTableForDCValue(DateTime.Parse(sOCAPDtts).AddHours(-12.0).ToString(Definition.DATETIME_FORMAT), DateTime.Parse(sOCAPDtts).AddHours(-12.0).ToString(Definition.DATETIME_FORMAT));
                            DataTable dtEndValue = DCUtil.MakeDataTableForDCValue(DateTime.Parse(sOCAPDtts).AddHours(12.0).ToString(Definition.DATETIME_FORMAT), DateTime.Parse(sOCAPDtts).AddHours(12.0).ToString(Definition.DATETIME_FORMAT));
                            lnkListConditionFromURL.Add(Definition.DynamicCondition_Search_key.DATETIME_FROM, dtStartValue);
                            lnkListConditionFromURL.Add(Definition.DynamicCondition_Search_key.DATETIME_TO, dtEndValue);
                        }

                        this.PageSearch(lnkListConditionFromURL);
                        this.DynaminCondition.RefreshCondition(lnkListConditionFromURL);
                        this._sOCAPRawIDURL = string.Empty;
                    }
                    else
                    {
                        base.MsgClose();

                        XmlNode xNodeEQPID = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.EQP_ID)[0];
                        XmlNode xNodeSumParamAlias = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.SUM_PARAM_ALIAS)[0];
                        XmlNode xNodeEvSumParamAlias = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.EVENT_PARAM_ALIAS)[0];
                        XmlNode xNodeStartDate = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.START_DATE)[0];
                        XmlNode xNodeEndDate = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.END_DATE)[0];

                        string strNodeEQPID = xNodeEQPID.InnerText;
                        string strNodeSumParamAlias = "";
                        if (xNodeSumParamAlias != null)
                        {
                            strNodeSumParamAlias = xNodeSumParamAlias.InnerText;
                        }
                        string strNodeEvSumParamAlias = "";
                        if (xNodeEvSumParamAlias != null)
                        {
                            strNodeEvSumParamAlias = xNodeEvSumParamAlias.InnerText;
                        }
                        string strNodeStartDate = xNodeStartDate.InnerText;
                        string strNodeEndDate = xNodeEndDate.InnerText;

                        string strParamAliasT = "";

                        if (!string.IsNullOrEmpty(strNodeSumParamAlias))
                        {
                            strParamAliasT = strNodeSumParamAlias;
                        }
                        else
                        {
                            strParamAliasT = strNodeEvSumParamAlias;
                        }

                        LinkedList llstCondtion = new LinkedList();
                        llstCondtion.Add(Definition.CONDITION_KEY_CATEGORY, "SPC_MODEL_LEVEL");
                        llstCondtion.Add(Definition.CONDITION_KEY_USE_YN, "Y");

                        DataSet dsModelLevel = this._wsSPC.GetCodeData(llstCondtion.GetSerialData());

                        string sSPCModelLevel = "";

                        if (DSUtil.CheckRowCount(dsModelLevel))
                        {
                            sSPCModelLevel = dsModelLevel.Tables[0].Rows[0][COLUMN.CODE].ToString();
                        }

                        llstCondtion.Clear();

                        llstCondtion.Add(Definition.CONDITION_KEY_EQP_ID, strNodeEQPID);
                        DataSet dsBaseInfo = this._wsSPC.GetBaseInfoWithEQPID(llstCondtion.GetSerialData());

                        llstCondtion.Clear();

                        string sAreaRawIDT = string.Empty;
                        string sAreaT = string.Empty;
                        string sEQPModelT = string.Empty;

                        if (DSUtil.CheckRowCount(dsBaseInfo))
                        {
                            sAreaRawIDT = dsBaseInfo.Tables[0].Rows[0][COLUMN.AREA_RAWID].ToString();
                            sAreaT = dsBaseInfo.Tables[0].Rows[0][COLUMN.AREA].ToString();
                            sEQPModelT = dsBaseInfo.Tables[0].Rows[0][COLUMN.EQP_MODEL].ToString();
                        }

                        llstCondtion.Add(Definition.CONDITION_KEY_AREA_RAWID, sAreaRawIDT);

                        if (sSPCModelLevel.Equals(Definition.CONDITION_KEY_EQP_MODEL))
                        {
                            llstCondtion.Add(Definition.CONDITION_KEY_EQP_MODEL, sEQPModelT);
                        }

                        llstCondtion.Add(Definition.CONDITION_KEY_PARAM_ALIAS, strParamAliasT);

                        DataSet dsSPCModelInfo = this._wsSPC.GetSPCModelListbyBaseInfo(llstCondtion.GetSerialData());

                        if (DSUtil.CheckRowCount(dsSPCModelInfo))
                        {
                            SelectSPCModelListPopup ssMls = new SelectSPCModelListPopup();

                            ssMls.isShowSubList = true;
                            ssMls.sSPCModelLevel = sSPCModelLevel;
                            ssMls.sAreaT = sAreaT;
                            ssMls.sEQPModelT = sEQPModelT;
                            ssMls.sAreaRawIDT = sAreaRawIDT;
                            ssMls.dsSPCModelList = dsSPCModelInfo;
                            ssMls.strParamAliasT = strParamAliasT;

                            ssMls.InitializeControl();

                            if (ssMls.ShowDialog() == DialogResult.OK)
                            {
                                string sModelConfigRawID = ssMls.CONFIG_RAWID;

                                LinkedList lnkListConditionFromURL = new LinkedList();

                                if (sModelConfigRawID.Length > 0)
                                {
                                    DataTable dt = new DataTable();

                                    dt.Columns.Add(Definition.DynamicCondition_Condition_key.VALUEDATA, typeof(string));
                                    dt.Columns.Add(Definition.DynamicCondition_Condition_key.DISPLAYDATA, typeof(string));

                                    DataRow dr = null;
                                    dr = dt.NewRow();
                                    dr[Definition.DynamicCondition_Condition_key.VALUEDATA] = Definition.DynamicCondition_Search_key.CHART_ID;
                                    dr[Definition.DynamicCondition_Condition_key.DISPLAYDATA] = sModelConfigRawID.Trim();
                                    dt.Rows.Add(dr);

                                    lnkListConditionFromURL.Add(Definition.DynamicCondition_Search_key.CHART_ID, dt);
                                }

                                DataTable dtStartValue = DCUtil.MakeDataTableForDCValue(strNodeStartDate, strNodeStartDate);
                                DataTable dtEndValue = DCUtil.MakeDataTableForDCValue(strNodeEndDate, strNodeEndDate);
                                lnkListConditionFromURL.Add(Definition.DynamicCondition_Search_key.DATETIME_FROM, dtStartValue);
                                lnkListConditionFromURL.Add(Definition.DynamicCondition_Search_key.DATETIME_TO, dtEndValue);

                                this.PageSearch(lnkListConditionFromURL);

                                this._sOCAPRawIDURL = string.Empty;
                            }
                        }
                        else
                        {
                            //show create spc model popup
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_NO_SPC_MODEL", null, null);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        //SPC-1552, kblee, OCAP이 아닌 상황(=Normal_Mode)일 때의 Link 처리
        private void ProcessLink_NormalMode(XmlNode requestInfo)
        {
            XmlNode xNodeChartID = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.CHART_ID)[0];
            XmlNode xNodeStartTime = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.START_TIME)[0];
            XmlNode xNodeEndTime = ((XmlElement)requestInfo).GetElementsByTagName(Definition.URL_LINK_CODE.END_TIME)[0];

            //넘겨받은 xml format에 CHART_ID, START_TIME, END_TIME이 있는지 확인 없으면 return.
            if (xNodeChartID == null)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_NOT_EXIST", new string[] { Definition.URL_LINK_CODE.CHART_ID }, null);
                return;
            }
            else if (xNodeStartTime == null)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_NOT_EXIST", new string[] { Definition.URL_LINK_CODE.START_TIME }, null);
                return;
            }
            else if (xNodeEndTime == null)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_NOT_EXIST", new string[] { Definition.URL_LINK_CODE.END_TIME }, null);
                return;
            }

            //넘겨받은 값이 공백인지 아닌지 확인. 공백이라면 return.
            if (xNodeChartID.InnerText.Length <= 0)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_EMPTY", new string[] { Definition.URL_LINK_CODE.CHART_ID }, null);
                return;
            }
            else if (xNodeStartTime.InnerText.Length <= 0)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_EMPTY", new string[] { Definition.URL_LINK_CODE.START_TIME }, null);
                return;
            }
            else if (xNodeEndTime.InnerText.Length <= 0)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_EMPTY", new string[] { Definition.URL_LINK_CODE.END_TIME }, null);
                return;
            }

            //Start Time이 End Time보다 늦을 경우 return.
            if (DateTime.Parse(xNodeStartTime.InnerText) >= DateTime.Parse(xNodeEndTime.InnerText))
            {
                EESProgressBar.CloseProgress(this);
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHECK_PERIOD", null, null);
                return;
            }

            string sModelConfigRawID = xNodeChartID.InnerText;
            string sStartTime = DateTime.Parse(xNodeStartTime.InnerText).ToString(Definition.DATETIME_FORMAT);
            string sEndTime = DateTime.Parse(xNodeEndTime.InnerText).ToString(Definition.DATETIME_FORMAT);

            LinkedList lnkListConditionFromURL = new LinkedList(); //PageSearch에 보내는 LinkedList
            
            DataTable dt = new DataTable();
            dt.Columns.Add(Definition.DynamicCondition_Condition_key.VALUEDATA, typeof(string));
            dt.Columns.Add(Definition.DynamicCondition_Condition_key.DISPLAYDATA, typeof(string));

            DataRow dr = null;
            dr = dt.NewRow();
            dr[Definition.DynamicCondition_Condition_key.VALUEDATA] = Definition.DynamicCondition_Search_key.CHART_ID;
            dr[Definition.DynamicCondition_Condition_key.DISPLAYDATA] = sModelConfigRawID.Trim();
            dt.Rows.Add(dr);

            lnkListConditionFromURL.Add(Definition.DynamicCondition_Search_key.CHART_ID, dt);

            DataTable dtStartValue = DCUtil.MakeDataTableForDCValue(DateTime.Parse(sStartTime).ToString(Definition.DATETIME_FORMAT), DateTime.Parse(sStartTime).ToString(Definition.DATETIME_FORMAT));
            DataTable dtEndValue = DCUtil.MakeDataTableForDCValue(DateTime.Parse(sEndTime).ToString(Definition.DATETIME_FORMAT), DateTime.Parse(sEndTime).ToString(Definition.DATETIME_FORMAT));
            lnkListConditionFromURL.Add(Definition.DynamicCondition_Search_key.DATETIME_FROM, dtStartValue);
            lnkListConditionFromURL.Add(Definition.DynamicCondition_Search_key.DATETIME_TO, dtEndValue);

            this.PageSearch(lnkListConditionFromURL);
            this.DynaminCondition.RefreshCondition(lnkListConditionFromURL);
        }

        private void InitializeChartSeriesVisibleType()
        {
            this.mllstChartSeriesVisibleType = new LinkedList();
            this.panel1.Enabled = true;
            this.panel1.Controls.Clear();
            Hashtable htButtonList = null;
            if (this.KeyOfPage == "BISTel.eSPC.Custom.Page.Report.CalSPCChartUC")
            {
                htButtonList = this.mInitialization.InitializeChartSeriesList(Definition.PAGE_KEY_SPC_CONTROL_CHART_UC, Definition.CHART_BUTTON.CHART_SERIES, this.sessionData);
            }
            else if (this.KeyOfPage == "BISTel.eSPC.Page.Report.MET.SPCChartUC")
            {
                htButtonList = this.mInitialization.InitializeChartSeriesList(Definition.PAGE_KEY_SPC_MET_CONTROL_CHART_UC, Definition.CHART_BUTTON.CHART_SERIES, this.sessionData);
            }

            if (htButtonList != null)
            {
                BCheckBox bchk = null;

                if (_uslVisible || _lslVisible)
                {
                    bchk = initBCheck("SPC_SERIES_SPEC_CAL", "Spec( Cal )", Definition.VARIABLE_FALSE, htButtonList.Count);
                    this.mllstChartSeriesVisibleType.Add(bchk.Text, bchk.Checked);
                    this.panel1.Controls.Add(bchk);
                }

                if (_uclVisible || _lclVisible)
                {
                    bchk = initBCheck("SPC_SERIES_CONTROL_LIMIT_CAL", "Control Limit( Cal )", Definition.VARIABLE_FALSE, htButtonList.Count);
                    bchk.Width = 150;
                    this.mllstChartSeriesVisibleType.Add(bchk.Text, bchk.Checked);
                    this.panel1.Controls.Add(bchk);
                }

                for (int i = htButtonList.Count - 1; i >= 0; i--)
                {
                    Hashtable htButtonAttributes = (Hashtable)htButtonList[i.ToString()];
                    string sButtonName = htButtonAttributes[Definition.XML_VARIABLE_BUTTONKEY].ToString();
                    string Visible = htButtonAttributes[Definition.XML_VARIABLE_BUTTONVISIBLE].ToString().ToUpper();
                    string DefaultVisible = htButtonAttributes[Definition.XML_VARIABLE_DEFAULTVALUE].ToString().ToUpper();

                    if (Visible == Definition.VARIABLE_TRUE.ToUpper())
                    {
                        //bchk = new BCheckBox();
                        //bchk.Text = this.mMHandler.GetVariable(sButtonName);
                        //bchk.Name = sButtonName;
                        //bchk.Click += new EventHandler(bchk_Click);
                        //bchk.Dock = DockStyle.Left;
                        //bchk.TabIndex = i;

                        //if (DefaultVisible == Definition.VARIABLE_TRUE.ToUpper())
                        //{
                        //    bchk.Checked = true;
                        //}
                        //else
                        //{
                        //    bchk.Checked = false;
                        //}

                        //if (sButtonName == Definition.CHART_SERIES.POINT)
                        //{
                        //    if (ChartVariable.complex_yn != "Y")
                        //    {
                        //        bchk.Visible = false;
                        //    }
                        //    else
                        //    {
                        //        bchk.Visible = true;
                        //    }
                        //}
                        string sButtonText = this.mMHandler.GetVariable(sButtonName);
                        bchk = initBCheck(sButtonName, sButtonText, DefaultVisible, i);

                        this.mllstChartSeriesVisibleType.Add(bchk.Text, bchk.Checked);
                        this.panel1.Controls.Add(bchk);
                    }
                }
            }
        }

        private BCheckBox initBCheck(string sButtonName, string sButtonText, string sDefaultVisible, int tabIndex)
        {
            BCheckBox bchk = new BCheckBox();
            bchk.Text = sButtonText;
            bchk.Name = sButtonName;
            bchk.Click += new EventHandler(bchk_Click);
            bchk.Dock = DockStyle.Left;
            bchk.TabIndex = tabIndex;

            if (sDefaultVisible == Definition.VARIABLE_TRUE.ToUpper())
            {
                bchk.Checked = true;
            }
            else
            {
                bchk.Checked = false;
            }

            if (sButtonName == Definition.CHART_SERIES.POINT)
            {
                if (ChartVariable.complex_yn != "Y")
                {
                    bchk.Visible = false;
                }
                else
                {
                    bchk.Visible = true;
                }
            }
            return bchk;
        }

        private void InitializeCode()
        {
            LinkedList lk = new LinkedList();
            lk.Add(Definition.CONDITION_KEY_CATEGORY, Definition.CODE_CATEGORY_CONTROL_CHART);
            lk.Add(Definition.CONDITION_KEY_USE_YN, "Y");
            this.mDSChart = this._wsSPC.GetCodeData(lk.GetSerialData());
        }

        public void InitializeChart()
        {
            try
            {
                if (this.ChartVariable.dtParamData != null && this.ChartVariable.dtParamData.Rows.Count > 0)
                {
                    ArrayList arrEQPID = new ArrayList();
                    ArrayList arrModuleID = new ArrayList();
                    LinkedList llstEQPModule = new LinkedList();
                    List<Task> lstAddChartTasks = new List<Task>();
                    _controlTasks = new List<Task>();
                    dtToggleInfo = new DataTable();

                    _dataManager.RawDataTableOriginal = this.ChartVariable.dtParamData;
                    _dataManager.ParsingRawDataTable = this.ChartVariable.dtParseRawData;

                    dtToggleInfo = _dataManager.RawDataTableOriginal.Clone();

                    int iChart = mllstChart.Count;
                    int iHeight = 300;
                    if (iChart > 1)
                    {
                        //iHeight = this.pnlChart.Height / 2;
                        this.pnlChart.Height = iChart * iHeight;
                    }

                    if (this.ChartVariable.dtParseRawData != null && this.ChartVariable.dtParseRawData.Rows.Count > 0
                        && this.ChartVariable.dtParseRawData.Columns.Contains(COLUMN.MODEL_CONFIG_RAWID))
                    {
                        //string _sTempModelConfigRawid = this.ChartVariable.dtParseRawData.Rows[0][COLUMN.MODEL_CONFIG_RAWID].ToString();

                        for (int i = 0; i < this.ChartVariable.dtParseRawData.Rows.Count; i++)
                        {
                            string strEQPIDTemp = this.ChartVariable.dtParseRawData.Rows[i][Definition.CHART_COLUMN.EQP_ID].ToString();
                            string strModuleIDTemp = this.ChartVariable.dtParseRawData.Rows[i][Definition.CHART_COLUMN.MODULE_ALIAS].ToString();
                            string strEQPIDKey = "";
                            ArrayList arrModuleIDValue = new ArrayList();

                            if (strEQPIDTemp != null && strEQPIDTemp.Length > 0)
                            {
                                if (!arrEQPID.Contains(strEQPIDTemp))
                                {
                                    arrEQPID.Add(strEQPIDTemp);
                                }
                                strEQPIDKey = strEQPIDTemp;
                            }

                            if (strModuleIDTemp != null && strModuleIDTemp.Length > 0)
                            {
                                if (!arrModuleID.Contains(strModuleIDTemp))
                                {
                                    arrModuleID.Add(strModuleIDTemp);
                                }
                                if (!arrModuleIDValue.Contains(strModuleIDTemp))
                                {
                                    arrModuleIDValue.Add(strModuleIDTemp);
                                }
                            }

                            if (strEQPIDKey.Length > 0 && arrModuleIDValue.Count > 0)
                            {
                                if (llstEQPModule.Contains(strEQPIDKey))
                                {
                                    ArrayList arrTempModuleValue = (ArrayList)llstEQPModule[strEQPIDKey];
                                    for (int idxModuleValue = 0; idxModuleValue < arrModuleIDValue.Count; idxModuleValue++)
                                    {
                                        if (!arrTempModuleValue.Contains(arrModuleIDValue[idxModuleValue].ToString()))
                                        {
                                            arrTempModuleValue.Add(arrModuleIDValue[idxModuleValue].ToString());
                                        }
                                    }
                                }
                                else
                                {
                                    llstEQPModule.Add(strEQPIDKey, arrModuleIDValue);
                                }
                            }
                        }
                    }

                    for (int idxCtlCnt = this.pnlChart.Controls.Count - 1; idxCtlCnt >= 0; idxCtlCnt--)
                    {
                        if (this.pnlChart.Controls[idxCtlCnt].GetType() == typeof(CalDefaultChart))
                        {
                            ((CalDefaultChart)this.pnlChart.Controls[idxCtlCnt]).Dispose();
                        }
                    }
                    
                    this.pnlChart.Controls.Clear();                    

                    List< CalDefaultChart> llSPCChartList = new List<CalDefaultChart>();                    
                    List<Task> tasks = new List<Task>();

                    for (int i = mllstChart.Count - 1; i >= 0; i--)
                    {
                        string strKey = mllstChart.GetKey(i).ToString();
                        string strValue = mllstChart.GetValue(i).ToString();

                        CalDefaultChart newChart = CreateChart(strKey, strValue, arrEQPID, arrModuleID, llstEQPModule, iChart, iHeight);
                        newChart.USL_CAL = this.USL_CAL;
                        newChart.LSL_CAL = this.LSL_CAL;
                        newChart.UCL_CAL = this.UCL_CAL;
                        newChart.LCL_CAL = this.LCL_CAL;
                        newChart.USL_VISIBLE = this.USL_VISIBLE;
                        newChart.LSL_VISIBLE = this.LSL_VISIBLE;
                        newChart.UCL_VISIBLE = this.UCL_VISIBLE;
                        newChart.LCL_VISIBLE = this.LCL_VISIBLE;

                        Task drawTask = Task.Run(() => { newChart.DrawSPCChart(); });

                        tasks.Add(drawTask);

                        llSPCChartList.Add(newChart);                                                
                    }

                    Task.WaitAll(tasks.ToArray());                   

                    this.AddSPCChartToControls(llSPCChartList);

                    //if (this.mParamTypeCd != "MET")
                    //{
                    //    dtRawData = ((DefaultChartV2)llSPCChartList["RAW"]).dtDataSource.Copy();
                    //    if (dtRawData.Columns.Contains(Definition.CHART_COLUMN.TIME2))
                    //    {
                    //        dtRawData.Columns.Remove(Definition.CHART_COLUMN.TIME2);
                    //    }
                    //    if (dtRawData.Columns.Contains(CommonChart.COLUMN_NAME_SEQ_INDEX))
                    //    {
                    //        dtRawData.Columns.Remove(CommonChart.COLUMN_NAME_SEQ_INDEX);
                    //    }
                    //}

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
                else
                {
                    for (int idxCtlCnt = this.pnlChart.Controls.Count - 1; idxCtlCnt >= 0; idxCtlCnt--)
                    {
                        if (this.pnlChart.Controls[idxCtlCnt].GetType() == typeof(CalDefaultChart))
                        {
                            ((CalDefaultChart)this.pnlChart.Controls[idxCtlCnt]).Dispose();
                        }
                    }

                    this.pnlChart.Controls.Clear();
                }
            }
            catch (Exception ex)
            {                
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                EESProgressBar.CloseProgress(this);
            }
            finally
            {
                _controlTasks = null;
                EESProgressBar.CloseProgress(this);
            }
        }

        private CalDefaultChart CreateChart(string strKey, string strValue, ArrayList arrEQPID, ArrayList arrModuleID, LinkedList llstEQPModule, int iChart, int iHeight)
        {
            CalDefaultChart chartBase = new CalDefaultChart(_dataManager);

            chartBase.ClearChart();
            chartBase.Title = strValue;
            chartBase.Name = strKey;
            chartBase.ParamTypeCD = this.mParamTypeCd;
            chartBase.GroupVisible = false;           

            if (this.KeyOfPage == "BISTel.eSPC.Custom.Page.Report.CalSPCChartUC")
            {
                chartBase.Pagekey = Definition.PAGE_KEY_SPC_CONTROL_CHART_UC;
            }
            else if (this.KeyOfPage == "BISTel.eSPC.Page.Report.MET.SPCChartUC")
            {
                chartBase.Pagekey = Definition.PAGE_KEY_SPC_MET_CONTROL_CHART_UC;
            }
            chartBase.Itemkey = Definition.CHART_BUTTON.CHART_DEFAULT;
            chartBase.SPCChartTitlePanel.Name = strKey;
            chartBase.Height = iHeight;
            chartBase.URL = this.URL;

            if (iChart == 1)
            {
                chartBase.Dock = System.Windows.Forms.DockStyle.Fill;
            }
            else
            {
                chartBase.Dock = System.Windows.Forms.DockStyle.Top;
            }

            chartBase.ContextMenu = this.bbtnListChart.ContextMenu;
            chartBase.ParentControl = this.pnlChart;
            chartBase.StartDateTime = ChartVariable.dateTimeStart;
            chartBase.EndDateTime = ChartVariable.dateTimeEnd;
            chartBase.ARREQPID = arrEQPID;
            chartBase.ARRMODULEID = arrModuleID;
            chartBase._llstEQPModule = llstEQPModule;
            chartBase.SettingXBarInfo(strKey, Definition.CHART_COLUMN.TIME, ChartVariable.lstRawColumn, mllstChartSeriesVisibleType);
            chartBase.SPCChart.ClickSeries += new Steema.TeeChart.TChart.SeriesEventHandler(SPCChart_ClickSeries);
            chartBase.SPCChart.ClickBackground += new MouseEventHandler(SPCChart_ClickBackground);

            if (this._usePmRecalculation == true)
            {
                if (((strKey == "X-BAR") || (strKey == "RAW")))
                {
                    List<List<DateTime>> pmStartEndTimeList = new List<List<DateTime>>();

                    // Check Chart Type
                    string chartType = (strKey == "X-BAR") ? "MEAN" : "RAW";

                    // Create Linked List
                    LinkedList ll = new LinkedList();
                    ll.Add(Definition.COL_MODEL_CONFIG_RAWID, ChartVariable.MODEL_CONFIG_RAWID);
                    ll.Add(Definition.COL_CHART_TYPE, chartType);
                    ll.Add(Definition.COL_PM_CALC_START_DTTS, ChartVariable.dateTimeStart);
                    ll.Add(Definition.COL_PM_CALC_END_DTTS, ChartVariable.dateTimeEnd);

                    // Query
                    DataSet ds = this._wsSPC.GetSPCReCalculationAfterPM(ll.GetSerialData());
                    if ((ds != null) && (ds.Tables != null) && (ds.Tables[0].Rows != null) && (ds.Tables[0].Rows.Count > 0))
                    {
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            if (row[Definition.COL_PM_CALC_START_DTTS] == DBNull.Value)
                            {
                                continue;
                            }

                            List<DateTime> pmCalcDtts = new List<DateTime>();
                            pmCalcDtts.Add((DateTime)row[Definition.COL_PM_CALC_START_DTTS]);

                            if (row[Definition.COL_PM_CALC_END_DTTS] != DBNull.Value)
                            {
                                pmCalcDtts.Add((DateTime)row[Definition.COL_PM_CALC_END_DTTS]);
                            }

                            pmStartEndTimeList.Add(pmCalcDtts);
                        }
                    }

                    chartBase.PMStartEndTimeList = pmStartEndTimeList;
                }
            }

            return chartBase;
        }


        private void AddSPCChartToControls(List<CalDefaultChart> llSPCChartList)
        {
            foreach (CalDefaultChart baseChart in llSPCChartList)
            {
                baseChart.SPCChart.DefaultToolTipInfo = _stt;

                this.AddSPCChartCursorTool(baseChart);

                if (_usePmRecalculation == true)
                {
                    baseChart.DrawSPCRecalculationAfterPMChart();
                }

                this.pnlChart.Controls.Add(baseChart);
            }

            //this.pnlChart.Controls.AddRange(llSPCChartList.ToArray());
        }

        private void AddSPCChartCursorTool(CalDefaultChart chartBase)
        {
            try
            {
                Steema.TeeChart.Tools.CursorTool cursorTool = new Steema.TeeChart.Tools.CursorTool();

                cursorTool.Active = true;
                cursorTool.Style = Steema.TeeChart.Tools.CursorToolStyles.Both;
                cursorTool.Pen.Style = System.Drawing.Drawing2D.DashStyle.Dot;
                cursorTool.Pen.Color = Color.Gray;
                cursorTool.FollowMouse = true;

                if (chartBase.SPCChart.GetAllSeries().Count > 0)
                {
                    cursorTool.Series = chartBase.SPCChart.GetAllSeries()[0];
                }
                if (!(chartBase.ParamTypeCD != "MET" && chartBase.NAME == "RAW"))
                {
                    cursorTool.Change += new Steema.TeeChart.Tools.CursorChangeEventHandler(CursorTool_Change);
                }

                chartBase.SPCChart.Chart.Tools.Add(cursorTool);
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private void CursorTool_Change(object sender, Steema.TeeChart.Tools.CursorChangeEventArgs e)
        {
            try
            {
                Steema.TeeChart.Tools.CursorTool _currentCursor = sender as Steema.TeeChart.Tools.CursorTool;
                double xValue = _currentCursor.XValue;
                double yValue = _currentCursor.YValue;
                ControlCollection parentControl = pnlChart.Controls;
                for (int i = 0; i < parentControl.Count; i++)
                {
                    if (parentControl[i] is CalBaseChart)
                    {
                        CalBaseChart baseChart = parentControl[i] as CalBaseChart;
                        if (!(baseChart.ParamTypeCD != "MET" && baseChart.NAME == "RAW"))
                        {
                            for (int j = 0; j < baseChart.SPCChart.Chart.Tools.Count; j++)
                            {
                                if (baseChart.SPCChart.Chart.Tools[j].GetType() == typeof(Steema.TeeChart.Tools.CursorTool))
                                {
                                    Steema.TeeChart.Tools.CursorTool _CursorDesc = (Steema.TeeChart.Tools.CursorTool)baseChart.SPCChart.Chart.Tools[j];
                                    if (_CursorDesc.Pen.Color == Color.Gray)
                                    {
                                        if (xValue != _CursorDesc.XValue && yValue != _CursorDesc.YValue)
                                        {
                                            CursorSynchronize(_currentCursor, _CursorDesc);
                                            break;
                                        }
                                    }

                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private void CursorSynchronize(Steema.TeeChart.Tools.CursorTool SRC, Steema.TeeChart.Tools.CursorTool DEST)
        {
            DEST.XValue = SRC.XValue;
            DEST.YValue = SRC.YValue;
        }

        public void AddPanel_Control(CalDefaultChart chartBase)
        {
            if (this.pnlChart.InvokeRequired)
            {
                System.Diagnostics.Debug.WriteLine("add panel involk : " + chartBase.NAME + " thread number : " + Thread.CurrentThread.ManagedThreadId.ToString());
                AddPanelControl_Involk involk = new AddPanelControl_Involk(AddPanel_Control);
                Task task = Task.Run(() => this.pnlChart.BeginInvoke(involk, chartBase));
                this._controlTasks.Add(task);
            }
            else
            {
                this.pnlChart.Controls.Add(chartBase);
                System.Diagnostics.Debug.WriteLine("add panel : " + chartBase.NAME + " thread number : " + Thread.CurrentThread.ManagedThreadId.ToString());
            }
        }

        public void InitializeLayout()
        {
            this.bTitlePanel1.Title = this.mMHandler.GetVariable(Definition.TITLE_KEY_SPC_CONTROL_CHART);
            this._bUseComma = AppConfiguration.GetConfigValue(Definition.PATH_ESPC, Definition.PATH_SPC_MODELING, Definition.CONFIG_USE_COMMA, false);

            if (isPopup)
            {
                basePageUCtrl = new BasePageUCtrl();
                uiMoreInfo = new UIMoreInfo();
                basePageUCtrl.Controls.Add(uiMoreInfo);
                uiMoreInfo.Dock = DockStyle.Fill;
                basePageUCtrl.Dock = DockStyle.Fill;
                basePageUCtrl.BackColor = Color.White;
            }
        }

        public void InitializeDataButton()
        {
            if (string.IsNullOrEmpty(this.KeyOfPage))
            {
                this.KeyOfPage = this.GetType().FullName;
            }

            if (this.KeyOfPage == "BISTel.eSPC.Custom.Page.Report.CalSPCChartUC")
            {
                this.isMETChartPage = false;
                this.mInitialization.InitializeButtonList(this.bbtnListChart, Definition.PAGE_KEY_SPC_CONTROL_CHART_UC, Definition.BUTTONLIST_KEY_CHART, this.sessionData);
                this.FunctionName = Definition.FUNC_KEY_SPC_CONTROL_CHART;
            }
            else if (this.KeyOfPage == "BISTel.eSPC.Page.Report.MET.SPCChartUC")
            {
                this.isMETChartPage = true;
                this.mInitialization.InitializeButtonList(this.bbtnListChart, Definition.PAGE_KEY_SPC_MET_CONTROL_CHART_UC, Definition.BUTTONLIST_KEY_MET_CHART, this.sessionData);
                this.FunctionName = Definition.FUNC_KEY_SPC_MET_CONTROL_CHART;
            }

            

            if (this.ApplicationName == null || this.ApplicationName == "")
            {
                this.ApplicationName = "ESPC:ESPC_REPROT";
            }
            base.ApplyAuthory(this.bbtnListChart);
        }

        #endregion


        #region ::: Override Method

        public override void PageInit()
        {
            BISTel.PeakPerformance.Client.CommonLibrary.GlobalDefinition.IsDeveloping = true;
            this.KeyOfPage = this.GetType().FullName; // 필수 입력 (Key값을 받은 후 DC을 Active해주기 때문이다.
            
            this.InitializeCommon();

            bool bUseComponent = false;

            try
            {
                bUseComponent = Configuration.GetConfig("configuration/general/componentcondition").GetAttribute("isuse", false);

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            if (bUseComponent)
            {
                this.InitializeCondition();
            }

            this.InitializePage();
        }

        public void InitializeCondition()
        {
            //DCBar.
            if (ComponentCondition.GetInstance().Count > 0)
            {
                DataTable dtTemp = new DataTable();
                dtTemp.Columns.Add(Definition.CONDITION_SEARCH_KEY_VALUEDATA);
                dtTemp.Columns.Add(Definition.CONDITION_SEARCH_KEY_DISPLAYDATA);
                dtTemp.Columns.Add(Definition.CONDITION_SEARCH_KEY_CHECKED);

                if (ComponentCondition.GetInstance().Contains(Definition.CONDITION_SEARCH_KEY_AREA))
                {
                    DataTable _dtArea = dtTemp.Clone();
                    _dtArea.Columns.Add(Definition.CONDITION_KEY_AREA);
                    _dtArea.Columns.Add(Definition.CONDITION_SEARCH_KEY_LINE);
                    _dtArea.Columns.Add(Definition.CONDITION_SEARCH_KEY_FAB);
                    _dtArea.Columns.Add(Definition.CONDITION_SEARCH_KEY_SITE);

                    string value = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_AREA_RAWID);
                    string disValue = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_AREA);

                    ArrayList valueList = new ArrayList();
                    ArrayList disValueList = new ArrayList();

                    foreach (string str in value.Split(','))
                    {
                        if (!valueList.Contains(str))
                        {
                            valueList.Add(str);
                        }
                    }
                    foreach (string str in disValue.Split(','))
                    {
                        if (!disValueList.Contains(str))
                        {
                            disValueList.Add(str);
                        }
                    }

                    for (int i = 0; i < valueList.Count; i++)
                    {
                        DataRow dr = _dtArea.NewRow();
                        dr[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = valueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = disValueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_CHECKED] = "T";

                        if (ComponentCondition.GetInstance().Contains(Definition.CONDITION_SEARCH_KEY_EQPMODEL))
                        {
                            dr[Definition.CONDITION_KEY_AREA] = disValueList[i];
                        }
                        else
                        {
                            dr[Definition.CONDITION_KEY_AREA] = valueList[i];
                        }
                        dr[Definition.CONDITION_SEARCH_KEY_LINE] = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_LINE_RAWID);
                        dr[Definition.CONDITION_SEARCH_KEY_FAB] = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_FAB);
                        dr[Definition.CONDITION_SEARCH_KEY_SITE] = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_SITE);
                        _dtArea.Rows.Add(dr);
                    }

                    mllstSearchCondition.Add(Definition.CONDITION_SEARCH_KEY_AREA, _dtArea);
                }

                if (ComponentCondition.GetInstance().Contains(Definition.CONDITION_SEARCH_KEY_EQPMODEL))
                {
                    DataTable dtEQPModel = dtTemp.Clone();
                    dtEQPModel.Columns.Add(Definition.CONDITION_KEY_EQPMODEL);
                    dtEQPModel.Columns.Add(Definition.CONDITION_SEARCH_KEY_AREA);
                    dtEQPModel.Columns.Add(Definition.CONDITION_SEARCH_KEY_LINE);
                    dtEQPModel.Columns.Add(Definition.CONDITION_SEARCH_KEY_FAB);
                    dtEQPModel.Columns.Add(Definition.CONDITION_SEARCH_KEY_SITE);

                    string value = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_EQPMODEL);
                    string areaValue = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_EQP_AREA_RAWID);

                    ArrayList valueList = new ArrayList();
                    ArrayList areaValueList = new ArrayList();

                    foreach (string str in value.Split(','))
                    {
                        if (!valueList.Contains(str))
                        {
                            valueList.Add(str);
                        }
                    }
                    foreach (string str in areaValue.Split(','))
                    {
                        areaValueList.Add(str);
                    }

                    for (int i = 0; i < valueList.Count; i++)
                    {
                        DataRow dr = dtEQPModel.NewRow();
                        dr[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = valueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = valueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_CHECKED] = "T";
                        dr[Definition.CONDITION_KEY_EQPMODEL] = valueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_AREA] = areaValueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_LINE] = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_LINE_RAWID);
                        dr[Definition.CONDITION_SEARCH_KEY_FAB] = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_FAB);
                        dr[Definition.CONDITION_SEARCH_KEY_SITE] = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_SITE);
                        dtEQPModel.Rows.Add(dr);
                    }
                    mllstSearchCondition.Add(Definition.CONDITION_SEARCH_KEY_EQPMODEL, dtEQPModel);
                }

                if (ComponentCondition.GetInstance().Contains(Definition.CONDITION_SEARCH_KEY_FILTER))
                {
                    DataTable _dtFilter = new DataTable();
                    _dtFilter.Columns.Add(Definition.CONDITION_SEARCH_KEY_VALUEDATA);
                    _dtFilter.Columns.Add(Definition.CONDITION_SEARCH_KEY_DISPLAYDATA);

                    DataRow dr = _dtFilter.NewRow();
                    dr[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_FILTER);
                    dr[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_FILTER);
                    _dtFilter.Rows.Add(dr);

                    mllstSearchCondition.Add(Definition.CONDITION_KEY_FILTER, _dtFilter);
                }

                DataTable dtSPCModelList = dtTemp.Clone();

                DataRow row = dtSPCModelList.NewRow();
                row[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = "SPC MODEL LIST";
                row[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = "SPC MODEL LIST";
                row[Definition.CONDITION_SEARCH_KEY_CHECKED] = "F";

                dtSPCModelList.Rows.Add(row);

                mllstSearchCondition.Add("SPC MODEL LIST", dtSPCModelList);
                //}

                if (ComponentCondition.GetInstance().Contains(Definition.CONDITION_SEARCH_KEY_GROUP_NAME))
                {
                    DataTable dtGroup = dtTemp.Clone();
                    dtGroup.Columns.Add("SPC MODEL LIST");

                    string value = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_GROUP_NAME);

                    ArrayList valueList = new ArrayList();

                    foreach (string str in value.Split(','))
                    {
                        valueList.Add(str);
                    }

                    for (int i = 0; i < valueList.Count; i++)
                    {
                        DataRow dr = dtGroup.NewRow();
                        dr[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = valueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = valueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_CHECKED] = "F";
                        dr["SPC MODEL LIST"] = "SPC MODEL LIST";

                        dtGroup.Rows.Add(dr);
                    }
                    mllstSearchCondition.Add(Definition.CONDITION_KEY_GROUP_NAME, dtGroup);
                }

                if (ComponentCondition.GetInstance().Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                {
                    DataTable dtSPCModel = dtTemp.Clone();
                    dtSPCModel.Columns.Add(Definition.CONDITION_KEY_LOCATION_RAWID);
                    dtSPCModel.Columns.Add(Definition.CONDITION_KEY_AREA_RAWID);
                    dtSPCModel.Columns.Add(Definition.CONDITION_KEY_GROUP_NAME);
                    dtSPCModel.Columns.Add("SPC MODEL LIST");

                    string value = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_MODEL_CONFIG_RAWID);
                    string disValue = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_SPCMODEL);
                    string group = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_GROUP_NAME);
                    string area = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_MODLE_AREA_RAWID);

                    ArrayList valueList = new ArrayList();
                    ArrayList disValueList = new ArrayList();
                    ArrayList groupList = new ArrayList();
                    ArrayList areaList = new ArrayList();

                    foreach (string str in value.Split(','))
                    {
                        valueList.Add(str);
                    }
                    foreach (string str in disValue.Split(','))
                    {
                        disValueList.Add(str);
                    }
                    foreach (string str in group.Split(','))
                    {
                        groupList.Add(str);
                    }
                    foreach (string str in area.Split(','))
                    {
                        areaList.Add(str);
                    }

                    for (int i = 0; i < valueList.Count; i++)
                    {
                        DataRow dr = dtSPCModel.NewRow();
                        dr[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = valueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = disValueList[i];
                        dr[Definition.CONDITION_SEARCH_KEY_CHECKED] = "T";
                        dr[Definition.CONDITION_KEY_LOCATION_RAWID] = ComponentCondition.GetInstance().GetValue(Definition.CONDITION_SEARCH_KEY_LINE_RAWID);
                        dr[Definition.CONDITION_KEY_AREA_RAWID] = areaList[i];
                        dr[Definition.CONDITION_KEY_GROUP_NAME] = groupList[i];
                        dr["SPC MODEL LIST"] = "SPC MODEL LIST";

                        dtSPCModel.Rows.Add(dr);
                    }

                    mllstSearchCondition.Add(Definition.CONDITION_SEARCH_KEY_SPCMODEL, dtSPCModel);
                }

                if (ComponentCondition.GetInstance().Contains(Definition.DynamicCondition_Search_key.DATETIME_PERIOD))
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add(Definition.CONDITION_SEARCH_KEY_VALUEDATA);
                    dt.Columns.Add(Definition.CONDITION_SEARCH_KEY_DISPLAYDATA);

                    DataRow dr = dt.NewRow();
                    dr[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = ComponentCondition.GetInstance().GetValue(Definition.DynamicCondition_Search_key.DATETIME_PERIOD);
                    dr[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = ComponentCondition.GetInstance().GetDisplayValue(Definition.DynamicCondition_Search_key.DATETIME_PERIOD);
                    dt.Rows.Add(dr);

                    mllstSearchCondition.Add(Definition.DynamicCondition_Search_key.DATETIME_PERIOD, dt);
                }

                if (ComponentCondition.GetInstance().Contains(Definition.DynamicCondition_Search_key.DATETIME_FROM))
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add(Definition.CONDITION_SEARCH_KEY_VALUEDATA);
                    dt.Columns.Add(Definition.CONDITION_SEARCH_KEY_DISPLAYDATA);

                    DataRow dr = dt.NewRow();
                    dr[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = ComponentCondition.GetInstance().GetValue(Definition.DynamicCondition_Search_key.DATETIME_FROM);
                    dr[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = ComponentCondition.GetInstance().GetDisplayValue(Definition.DynamicCondition_Search_key.DATETIME_FROM);
                    dt.Rows.Add(dr);

                    mllstSearchCondition.Add(Definition.DynamicCondition_Search_key.DATETIME_FROM, dt);
                }

                if (ComponentCondition.GetInstance().Contains(Definition.DynamicCondition_Search_key.DATETIME_TO))
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add(Definition.CONDITION_SEARCH_KEY_VALUEDATA);
                    dt.Columns.Add(Definition.CONDITION_SEARCH_KEY_DISPLAYDATA);

                    DataRow dr = dt.NewRow();
                    dr[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = ComponentCondition.GetInstance().GetValue(Definition.DynamicCondition_Search_key.DATETIME_TO);
                    dr[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = ComponentCondition.GetInstance().GetDisplayValue(Definition.DynamicCondition_Search_key.DATETIME_TO);
                    dt.Rows.Add(dr);

                    mllstSearchCondition.Add(Definition.DynamicCondition_Search_key.DATETIME_TO, dt);
                }
            }

            this.RefreshConditions(this.mllstSearchCondition);
        }

        public override void PageSearch(LinkedList llstCondition)
        {
            _isDataLimitApplied = mInitialization.GetDataCountLimitAlarm(Definition.PAGE_KEY_SPC_CONTROL_CHART_UC);

            ///---member변수 전부 복사본 떠놓기 (후에 user가 검색 안 할시에 변수값들 원상복구)
            if (_isDataLimitApplied)
            {
                SetCopyVariableForDataCountLimit();
            }

            DataTable dt = null;
            sChartID = "";
            filteringPopup = null;
            isFiltered = false;
            this.includingToggleData = false;

            try
            {
                if (this.mllstSearchCondition != null)
                {
                    this.mllstSearchCondition.Clear();
                    this.mllstSearchCondition.Dispose();
                    this.mllstSearchCondition = null;
                }

                this.mllstSearchCondition = llstCondition;


                bool bChartIDExist = false;
                if (this.mChartVariable != null)
                {
                    this.mChartVariable.ReleaseChartData();
                    this.mChartVariable = null;
                }
                BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataTableRelease(ref this._dtOCAPData);

                this.mChartVariable = new ChartInterface();

                if (llstCondition[Definition.DynamicCondition_Search_key.CHART_ID] != null)
                {
                    dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.CHART_ID];
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0][Definition.DynamicCondition_Condition_key.DISPLAYDATA].ToString().Length > 0)
                        {
                            bChartIDExist = true;
                            sChartID = dt.Rows[0][Definition.DynamicCondition_Condition_key.DISPLAYDATA].ToString();
                        }
                    }
                }

                if (bChartIDExist)
                {
                    LinkedList lnkTemp = new LinkedList();
                    DataSet dsTempChartID = new DataSet();
                    lnkTemp.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sChartID);

                    dsTempChartID = this._wsSPC.GetSPCModelDatabyChartID(lnkTemp.GetSerialData());

                    if (dsTempChartID != null && dsTempChartID.Tables != null && dsTempChartID.Tables.Count == 4 && dsTempChartID.Tables[0].Rows.Count > 0 && dsTempChartID.Tables[1].Rows.Count > 0)
                    {
                        this.mSite = dsTempChartID.Tables[0].Rows[0][Definition.DynamicCondition_Condition_key.SITE].ToString();
                        this.mFab = dsTempChartID.Tables[0].Rows[0][Definition.DynamicCondition_Condition_key.FAB].ToString();
                        this.mLineRawID = dsTempChartID.Tables[0].Rows[0][COLUMN.LOCATION_RAWID].ToString();
                        this.mLine = dsTempChartID.Tables[0].Rows[0][Definition.DynamicCondition_Condition_key.LINE].ToString();
                        mChartVariable.LINE = this.mLine;
                        mChartVariable.SPC_MODEL = dsTempChartID.Tables[0].Rows[0][COLUMN.SPC_MODEL_NAME].ToString();
                        mChartVariable.SPC_MODEL_RAWID = dsTempChartID.Tables[0].Rows[0][COLUMN.MODEL_RAWID].ToString();
                        this.mParamTypeCd = dsTempChartID.Tables[1].Rows[0][COLUMN.PARAM_TYPE_CD].ToString();
                        mChartVariable.PARAM_ALIAS = dsTempChartID.Tables[1].Rows[0][COLUMN.PARAM_ALIAS].ToString();
                        mChartVariable.DEFAULT_CHART = dsTempChartID.Tables[2].Rows[0][COLUMN.DEFAULT_CHART_LIST].ToString();
                        mChartVariable.MAIN_YN = dsTempChartID.Tables[1].Rows[0][COLUMN.MAIN_YN].ToString();
                        mChartVariable.MODEL_CONFIG_RAWID = dsTempChartID.Tables[1].Rows[0][COLUMN.RAWID].ToString();
                        mChartVariable.RESTRICT_SAMPLE_DAYS = "";
                        mChartVariable.AREA = dsTempChartID.Tables[0].Rows[0][COLUMN.AREA].ToString();
                        mChartVariable.EQP_MODEL = dsTempChartID.Tables[0].Rows[0][COLUMN.EQP_MODEL].ToString();
                        this.mAreaRawID = dsTempChartID.Tables[0].Rows[0][COLUMN.AREA_RAWID].ToString();
                        this.mArea = mChartVariable.AREA;
                        this.mApplyRestric = false;
                    }

                    BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataSetRelease(ref dsTempChartID);

                    if (!base.ApplyAuthory(this.bbtnListChart, this.mSite, this.mFab, this.mLine, this.mArea))
                    {
                        MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("GENERAL_NOT_ENOUGHT_SUFFICIENT"), null, null, true);

                        if (_isDataLimitApplied)
                        {
                            ClearCopyVariable();
                        }

                        this.InitializePage();
                        return;
                    }
                }
                else
                {
                    if (!setComponentCondition(llstCondition))
                    {
                        if (_isDataLimitApplied)
                        {
                            ClearCopyVariable();
                        }

                        return;
                    }

                    if (llstCondition[Definition.DynamicCondition_Search_key.SITE] != null)
                    {
                        dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.SITE];
                        this.mSite = DCUtil.GetValueData(dt);
                    }
                    else
                        this.mSite = null;

                    if (llstCondition[Definition.DynamicCondition_Search_key.FAB] != null)
                    {
                        dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.FAB];
                        this.mFab = DCUtil.GetValueData(dt);
                    }
                    else
                        this.mFab = null;

                    if (llstCondition[Definition.DynamicCondition_Search_key.LINE] != null)
                    {
                        dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.LINE];
                        this.mLineRawID = DCUtil.GetValueData(dt);
                        this.mLine = DataUtil.GetDisplayData(dt);
                        mChartVariable.LINE = this.mLine;
                    }
                    else
                        this.mLine = null;

                    if (llstCondition[Definition.DynamicCondition_Search_key.AREA] != null)
                    {
                        dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.AREA];
                        this.mAreaRawID = DCUtil.GetValueData(dt);
                        this.mArea = DataUtil.GetDisplayData(dt);
                        mChartVariable.AREA = this.mArea;
                    }
                    else
                        this.mArea = null;

                    if (llstCondition[Definition.DynamicCondition_Search_key.EQPMODEL] != null)
                    {
                        dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.EQPMODEL];
                        this.mEQPModel = DCUtil.GetValueData(dt);
                    }
                    else
                        this.mEQPModel = null;

                    if (llstCondition[Definition.DynamicCondition_Search_key.SPCMODEL] != null)
                    {
                        dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.SPCMODEL];
                        mChartVariable.SPC_MODEL = DataUtil.GetDisplayData(dt);
                        mChartVariable.SPC_MODEL_RAWID = DCUtil.GetValueData(dt);
                    }

                    //if (!base.ApplyAuthory(this.bbtnListChart, this.mSite, this.mFab, this.mLine, DataUtil.GetConditionKeyData(dt, Definition.DynamicCondition_Condition_key.DISPLAYDATA)))
                    if (!base.ApplyAuthory(this.bbtnListChart, this.mSite, this.mFab, this.mLine, this.mArea))
                    {
                        MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("GENERAL_NOT_ENOUGHT_SUFFICIENT"), null, null, true);

                        if (_isDataLimitApplied)
                        {
                            ClearCopyVariable();
                        }

                        this.InitializePage();
                        return;
                    }

                    this.mParamTypeCd = mComUtil.GetConditionData((DataTable)llstCondition[Definition.DynamicCondition_Search_key.PARAM_TYPE], Definition.DynamicCondition_Condition_key.VALUEDATA);
                    if (llstCondition[Definition.DynamicCondition_Search_key.SPC_MODEL_CONFIG_RAWID] != null)
                    {
                        dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.SPC_MODEL_CONFIG_RAWID];

                        if (string.IsNullOrEmpty(DataUtil.GetConditionKeyData(dt, Definition.DynamicCondition_Condition_key.VALUEDATA)))
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_MODEL_OR_CHART_ID", null, null);

                            if (_isDataLimitApplied)
                            {
                                ClearCopyVariable();
                            }

                            return;
                        }

                        mChartVariable.PARAM_ALIAS = DataUtil.GetDisplayData(dt);
                        mChartVariable.DEFAULT_CHART = DataUtil.GetConditionKeyData(dt, Definition.DynamicCondition_Condition_key.DEFAULT_CHART_LIST);
                        mChartVariable.MAIN_YN = DataUtil.GetConditionKeyData(dt, Definition.DynamicCondition_Condition_key.MAIN_YN);
                        mChartVariable.MODEL_CONFIG_RAWID = DCUtil.GetValueData(dt);
                        mChartVariable.RESTRICT_SAMPLE_DAYS = DataUtil.GetConditionKeyData(dt, Definition.DynamicCondition_Condition_key.RESTRICT_SAMPLE_DAYS);
                        mChartVariable.AREA = DataUtil.GetConditionKeyData(dt, Definition.DynamicCondition_Condition_key.AREA);
                        mChartVariable.EQP_MODEL = DataUtil.GetConditionKeyData(dt, Definition.DynamicCondition_Condition_key.EQP_MODEL);
                        this.mAreaRawID = DataUtil.GetConditionKeyData(dt, Definition.DynamicCondition_Condition_key.AREA_RAWID);
                        this.mArea = mChartVariable.AREA;

                        LinkedList lnkTemp = new LinkedList();
                        DataSet dsTempChartID = new DataSet();
                        lnkTemp.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, mChartVariable.MODEL_CONFIG_RAWID);
                        dsTempChartID = this._wsSPC.GetSPCModelDatabyChartID(lnkTemp.GetSerialData());

                        this.mParamTypeCd = dsTempChartID.Tables[1].Rows[0][COLUMN.PARAM_TYPE_CD].ToString();

                        if (string.IsNullOrEmpty(mChartVariable.MODEL_CONFIG_RAWID))
                        {
                            this.MsgClose();
                            MSGHandler.DisplayMessage(MSGType.Warning, string.Format(MSGHandler.GetMessage("GENERAL_NO_ITEM"), "SPC Model"));

                            if (_isDataLimitApplied)
                            {
                                ClearCopyVariable();
                            }

                            return;
                        }

                        if (string.IsNullOrEmpty(mChartVariable.DEFAULT_CHART))
                        {
                            this.MsgClose();
                            MSGHandler.DisplayMessage(MSGType.Warning, string.Format(MSGHandler.GetMessage("GENERAL_NO_ITEM"), "Default Charts"));

                            if (_isDataLimitApplied)
                            {
                                ClearCopyVariable();
                            }

                            return;
                        }

                        BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataSetRelease(ref dsTempChartID);
                    }
                    else
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_MODEL", null, null);
                        return;
                    }


                    if (llstCondition[Definition.DynamicCondition_Search_key.CONTEXT] != null)
                    {
                        this.mDTContext = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.CONTEXT];
                    }

                    if (llstCondition[Definition.DynamicCondition_Search_key.CUSTOM_CONTEXT] != null)
                    {
                        this.mDTCustomContext = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.CUSTOM_CONTEXT];
                    }
                }

                if (llstCondition[Definition.DynamicCondition_Search_key.DATETIME_FROM] != null)
                {
                    dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.DATETIME_FROM];
                    this.mStartTime = dt.Rows[0][Definition.DynamicCondition_Condition_key.VALUEDATA].ToString();
                }
                if (llstCondition[Definition.DynamicCondition_Search_key.DATETIME_TO] != null)
                {
                    dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.DATETIME_TO];
                    this.mEndTime = dt.Rows[0][Definition.DynamicCondition_Condition_key.VALUEDATA].ToString();
                }
                if (llstCondition[Definition.DynamicCondition_Search_key.RESTRICT_CONDITION] != null)
                {
                    dt = (DataTable)llstCondition[Definition.DynamicCondition_Search_key.RESTRICT_CONDITION];
                    if (dt.Rows[0][Definition.DynamicCondition_Condition_key.VALUEDATA].ToString().ToUpper() == "TRUE")
                        this.mApplyRestric = true;
                    else
                        this.mApplyRestric = false;
                }
                if (DateTime.Parse(this.mStartTime) > DateTime.Parse(this.mEndTime))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHECK_PERIOD", null, null);

                    if (_isDataLimitApplied)
                    {
                        ClearCopyVariable();
                    }

                    return;
                }

                if (this._sOCAPRawIDURL.Length > 0)
                {
                    this.mChartVariable.OCAPRawID = this._sOCAPRawIDURL;
                }

                if (llstCondition.Contains(COLUMN.GROUP_NAME))
                {
                    dt = (DataTable)llstCondition[COLUMN.GROUP_NAME];
                    this._sGroupName = dt.Rows[0][Definition.DynamicCondition_Condition_key.VALUEDATA].ToString();
                }

                PROC_DataBinding();

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                if (dt != null) dt.Dispose();
            }

        }

        public override void ReceiveMessage(PeakPerformance.Client.CommonLibrary.EventArguments.PageMessageArg pma)
        {
            LinkedList llPageInfo = pma.ObjArg as LinkedList;
            
            //MESSAGE_TYPE 확인하고 SHOW_SPC_CHART 아니면 경고창 띄우기
            //아직은 SHOW_SPC_CHART 하나 뿐이라 간단한 경고창 처리만 해줌.
            if (!llPageInfo.Contains(Definition.PAGE_LINK_CODE.MESSAGE_TYPE) || llPageInfo[Definition.PAGE_LINK_CODE.MESSAGE_TYPE] == null)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_NOT_EXIST", new string[] { Definition.PAGE_LINK_CODE.SPC_MODEL_RAWID }, null);
                return;
            }
            if (llPageInfo[Definition.PAGE_LINK_CODE.MESSAGE_TYPE].ToString() != Definition.PAGE_LINK_CODE.SHOW_SPC_CHART)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_NOT_EXIST", new string[] { Definition.PAGE_LINK_CODE.SPC_MODEL_RAWID }, null);
                return;
            }

            //속성 key가 없거나 value가 null이면 경고창 띄우기
            if (!llPageInfo.Contains(Definition.PAGE_LINK_CODE.SPC_MODEL_RAWID) || llPageInfo[Definition.PAGE_LINK_CODE.SPC_MODEL_RAWID] == null)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_NOT_EXIST", new string[] { Definition.PAGE_LINK_CODE.SPC_MODEL_RAWID }, null);
                return;
            }
            if (!llPageInfo.Contains(Definition.PAGE_LINK_CODE.SPC_OCAP_RAWID) || llPageInfo[Definition.PAGE_LINK_CODE.SPC_OCAP_RAWID] == null)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_NOT_EXIST", new string[] { Definition.PAGE_LINK_CODE.SPC_OCAP_RAWID }, null);
                return;
            }
            if (!llPageInfo.Contains(Definition.PAGE_LINK_CODE.START_DTTS) || llPageInfo[Definition.PAGE_LINK_CODE.START_DTTS] == null)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_NOT_EXIST", new string[] { Definition.PAGE_LINK_CODE.START_DTTS }, null);
                return;
            }
            if (!llPageInfo.Contains(Definition.PAGE_LINK_CODE.END_DTTS) || llPageInfo[Definition.PAGE_LINK_CODE.END_DTTS] == null)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_VALUE_IS_NOT_EXIST", new string[] { Definition.PAGE_LINK_CODE.END_DTTS }, null);
                return;
            }

            string sModelConfigRawID = llPageInfo[Definition.PAGE_LINK_CODE.SPC_MODEL_RAWID].ToString();
            DateTime dtStartTime = (DateTime)llPageInfo[Definition.PAGE_LINK_CODE.START_DTTS];
            DateTime dtEndTime = (DateTime)llPageInfo[Definition.PAGE_LINK_CODE.END_DTTS];
            _sOCAPRawIDURL = llPageInfo[Definition.PAGE_LINK_CODE.SPC_OCAP_RAWID].ToString();

            DataTable dt = new DataTable();
            dt.Columns.Add(Definition.DynamicCondition_Condition_key.VALUEDATA, typeof(string));
            dt.Columns.Add(Definition.DynamicCondition_Condition_key.DISPLAYDATA, typeof(string));

            DataRow dr = null;
            dr = dt.NewRow();
            dr[Definition.DynamicCondition_Condition_key.VALUEDATA] = Definition.DynamicCondition_Search_key.CHART_ID;
            dr[Definition.DynamicCondition_Condition_key.DISPLAYDATA] = sModelConfigRawID.Trim();
            dt.Rows.Add(dr);

            LinkedList llCondition = new LinkedList(); //PageSearch로 보내버리는 LinkedList
            llCondition.Add(Definition.DynamicCondition_Search_key.CHART_ID, dt);

            DataTable dtStartValue = DCUtil.MakeDataTableForDCValue(dtStartTime.ToString(Definition.DATETIME_FORMAT), dtStartTime.ToString(Definition.DATETIME_FORMAT));
            DataTable dtEndValue = DCUtil.MakeDataTableForDCValue(dtEndTime.ToString(Definition.DATETIME_FORMAT), dtEndTime.ToString(Definition.DATETIME_FORMAT));
            llCondition.Add(Definition.DynamicCondition_Search_key.DATETIME_FROM, dtStartValue);
            llCondition.Add(Definition.DynamicCondition_Search_key.DATETIME_TO, dtEndValue);

            this.PageSearch(llCondition);
            this.DynaminCondition.RefreshCondition(llCondition);
            _sOCAPRawIDURL = string.Empty;

            base.ReceiveMessage(pma);
        }

        #endregion


        #region ::: User Defined Method.

        private void GetLine()
        {
            DataSet ds = null;
            try
            {
                mllstChartSearchData.Clear();
                mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.LINE, ChartVariable.LINE);
                ds = _wsSPC.GetAnalysisLine(mllstChartSearchData.GetSerialData());
                if (!DataUtil.IsNullOrEmptyDataSet(ds))
                {
                    this.mSite = ds.Tables[0].Rows[0]["SITE"].ToString();
                    this.mFab = ds.Tables[0].Rows[0]["FAB"].ToString();
                    this.mLineRawID = ds.Tables[0].Rows[0][COLUMN.RAWID].ToString();
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                if (ds != null) ds.Dispose();

            }
        }
        
        private void GetArea()
        {
            DataSet ds = null;
            try
            {
                this.mllstChartSearchData.Clear();
                this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.AREA, ChartVariable.AREA);
                ds = _wsSPC.GetAnalysisArea(mllstChartSearchData.GetSerialData());
                if (!DataUtil.IsNullOrEmptyDataSet(ds))
                {
                    this.mAreaRawID = ds.Tables[0].Rows[0]["RAWID"].ToString();
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                if (ds != null) ds.Dispose();
            }
        }


        private LinkedList GetDefaultChart()
        {
            LinkedList _llstDefaultChart = new LinkedList();
            _llstDefaultChart.Clear();

            if (DataUtil.IsNullOrEmptyDataSet(mDSChart)) return _llstDefaultChart;

            if (ChartVariable == null) return _llstDefaultChart;

            foreach (DataRow dr in this.mDSChart.Tables[0].Rows)
            {
                string strkey = dr[COLUMN.CODE].ToString();
                if (ChartVariable.lstDefaultChart.Contains(strkey))
                {
                    _llstDefaultChart.Add(strkey, dr[COLUMN.DESCRIPTION].ToString());
                }
            }
            return _llstDefaultChart;
        }
        
        /// <summary>
        /// SPC Model이 Main이고 Custom Context인경우
        /// </summary>
        private string getCustomContext()
        {
            StringBuilder sb = new StringBuilder();
            //sb.AppendFormat(" TIME >='{0}' AND TIME <='{1}'", this.mStartTime,this.mEndTime);         
            if (this.mChartVariable.MAIN_YN.Equals("Y") && !DataUtil.IsNullOrEmptyDataTable(this.mDTCustomContext))
            {
                sb.Append(" 1=1");
                for (int i = 0; i < this.mDTCustomContext.Rows.Count; i++)
                {
                    string sKey = this.mDTCustomContext.Rows[i][Definition.DynamicCondition_Condition_key.VALUEDATA].ToString();
                    string sValue = this.mDTCustomContext.Rows[i][Definition.DynamicCondition_Condition_key.DISPLAYDATA].ToString();

                    if (sValue == Definition.VARIABLE.STAR) continue;

                    if (sValue.IndexOf(Definition.VARIABLE.STAR) > -1) continue;

                    if (sValue.IndexOf(";") > -1)
                        sb.AppendFormat(" AND {0} in ({1}) ", sKey, "'" + sValue.Replace(";", "','") + "'");
                    else
                        sb.AppendFormat(" AND {0}='{1}'", sKey, sValue);
                }
            }
            return sb.ToString();
        }
        
        private DataSet GetDSContextCall()
        {
            DataSet _dsContext = null;
            try
            {
                this.mllstChartSearchData.Clear();
                mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.LINE_RAWID, this.mLineRawID);
                mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.AREA_RAWID, this.mAreaRawID);
                mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD, this.mParamTypeCd);
                mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.PARAM_ALIAS, this.ChartVariable.PARAM_ALIAS);
                mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.SPC_MODEL_RAWID, this.ChartVariable.SPC_MODEL_RAWID);
                mllstChartSearchData.Add(Definition.VARIABLE_USE_COMMA, _bUseComma);
                _dsContext = this._wsSPC.GetSPCContextList(mllstChartSearchData.GetSerialData());
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }

            return _dsContext;
        }
        
        private DataTable PROC_CreateDTContext(LinkedList _llstContext)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(Definition.DynamicCondition_Condition_key.VALUEDATA, typeof(string));
            dt.Columns.Add(Definition.DynamicCondition_Condition_key.DISPLAYDATA, typeof(string));

            DataRow dr = null;
            for (int i = 0; i < _llstContext.Count; i++)
            {
                dr = dt.NewRow();
                dr[Definition.DynamicCondition_Condition_key.VALUEDATA] = _llstContext.GetKey(i).ToString();
                dr[Definition.DynamicCondition_Condition_key.DISPLAYDATA] = _llstContext.GetValue(i).ToString();
                dt.Rows.Add(dr);
            }
            return dt;
        }

        public void SearchDataCall(LinkedList llSearchCondition)
        {
            this.mStartTime = llSearchCondition[Definition.CONDITION_KEY_START_DTTS].ToString();
            this.mEndTime = llSearchCondition[Definition.CONDITION_KEY_END_DTTS].ToString();
            PROC_DataBinding();
        }

        private void PROC_DataBinding()
        {
            try
            {
                EESProgressBar.ShowProgress(this, this.mMHandler.GetMessage(Definition.LOADING_DATA), true);

                if (this.mStartTime.Length == 0 && this.mChartVariable != null)
                    this.mStartTime = CommonPageUtil.StartDate(this.mChartVariable.dateTimeStart.ToString(Definition.DATETIME_FORMAT));

                if (this.mEndTime.Length == 0 && this.mChartVariable != null)
                    this.mEndTime = CommonPageUtil.EndDate(this.mChartVariable.dateTimeEnd.ToString(Definition.DATETIME_FORMAT));

                this.mllstChartSearchData.Clear();
                this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.START_DTTS, this.mStartTime);
                this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.END_DTTS, this.mEndTime);
                this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID, mChartVariable.MODEL_CONFIG_RAWID);

                if (this.ParamTypeCD == "MET" || mApplyRestric== true)
                {
                    AsyncCallHandler ach = new AsyncCallHandler(EESProgressBar.AsyncCallManager);
                    object objDataSet = ach.SendWait(_wsSPC, "GetSPCControlChartData2", new object[] { mllstChartSearchData.GetSerialData() });
                    //EESProgressBar.CloseProgress(this);

                    if (objDataSet != null)
                    {
                        BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataSetRelease(ref this._ds);
                        this._ds = (DataSet)objDataSet;
                        PROC_DataBinding1();
                    }
                    else
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, $"Chart:{mChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");

                        if (_isDataLimitApplied)
                        {
                            ClearCopyVariable();
                        }

                        this.Focus();
                    }
                }
                else
                {
                    _isPassedComp = _wsSPC.IsPassedCompress(mllstChartSearchData.GetSerialData());
                    PROC_DataBinding1();
                }
                //_wsSPC.GetSPCControlChartDataAsync(mllstChartSearchData.GetSerialData());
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
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
            }
        }
        
        private void PROC_DataBinding1()
        {
            CreateChartDataTable _createChartDT = new CreateChartDataTable();
            DataTable mDTChartData = new DataTable(); ;
            DataTable mDTParsingData = new DataTable();
            DataTable mDTParsingRawData = new DataTable();
            DataSet mDTParsingDataSet = new DataSet(); ;
            DataSet dsParsingDataOriginal = new DataSet();

            try
            {
                if (this.ParamTypeCD == "MET")
                {
                    if (DataUtil.IsNullOrEmptyDataSet(_ds))
                    {
                        EESProgressBar.CloseProgress(this);
                        MSGHandler.DisplayMessage(MSGType.Information, $"Chart:{mChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");

                        if (_isDataLimitApplied)
                        {
                            ClearCopyVariable();
                        }

                        this.Focus();
                    }
                    else
                    {
                        if (this.mllstChartSearchData.Contains(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST))
                        {
                            this.mllstChartSearchData.Remove(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST);
                        }

                        this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST, getCustomContext());

                        mDTParsingData = CommonPageUtilUsingThread.CLOBnBLOBParsing(_ds, mllstChartSearchData, false, false, includingToggleData);

                        if (DataUtil.IsNullOrEmptyDataTable(mDTParsingData))
                        {
                            EESProgressBar.CloseProgress(this);
                            MSGHandler.DisplayMessage(MSGType.Warning, $"Chart:{mChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");

                            if (_isDataLimitApplied)
                            {
                                ClearCopyVariable();
                            }
                        }
                        else
                        {
                            mDTChartData = DataUtil.DataTableImportRow(mDTParsingData.Select(null, Definition.CHART_COLUMN.TIME));
                        }
                    }
                }
                else
                {
                    if (mApplyRestric)
                    {
                        if (DataUtil.IsNullOrEmptyDataSet(_ds))
                        {
                            //MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("INFORMATION_NODATA"));

                            if (_isDataLimitApplied)
                            {
                                ClearCopyVariable();
                            }

                            this.Focus();
                        }
                        else
                        {
                            if (this.mllstChartSearchData.Contains(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST))
                            {
                                this.mllstChartSearchData.Remove(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST);
                            }

                            this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST, getCustomContext());

                            EESProgressBar.ShowProgress(this, "DRAWING CHART...Can't Cancel!!!", false);

                            dsParsingDataOriginal = CommonPageUtilUsingThread.CLOBnBLOBParsingRaw(_ds, mllstChartSearchData, false, includingToggleData, this.mApplyRestric, mStartTime, mEndTime, _isPassedComp);

                            if (DataUtil.IsNullOrEmptyDataSet(dsParsingDataOriginal))
                            {
                                EESProgressBar.CloseProgress(this);
                                MSGHandler.DisplayMessage(MSGType.Warning, $"Chart:{mChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");

                                if (_isDataLimitApplied)
                                {
                                    ClearCopyVariable();
                                }

                                return;
                            }

                            mDTChartData = dsParsingDataOriginal.Tables[0];   //DATA, TEMPDATA, SUMTEMP
                            mDTParsingRawData = dsParsingDataOriginal.Tables["RAWDATA"];
                        }
                    }
                    else
                    {
                        if (this.mllstChartSearchData.Contains(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST))
                        {
                            this.mllstChartSearchData.Remove(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST);
                        }

                        this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST, getCustomContext());

                        EESProgressBar.ShowProgress(this, "DRAWING CHART...Can't Cancel!!!", false);

                        dsParsingDataOriginal = CommonPageUtilUsingThread.CLOBnBLOBParsingRaw(_ds, mllstChartSearchData, false, includingToggleData, this.mApplyRestric, mStartTime, mEndTime, _isPassedComp);

                        if(DataUtil.IsNullOrEmptyDataSet(dsParsingDataOriginal) && mChartVariable.CHART_PARENT_MODE == CHART_PARENT_MODE.MODELING)
                        {
                            DataSet DTTSTemp = _wsSPC.GetLastTRXDataDTTs(ChartVariable.MODEL_CONFIG_RAWID);

                            string temp = "";
                            foreach (DataRow dr in DTTSTemp.Tables[0].Rows)
                            {
                                temp = dr[0].ToString();
                            }

                            if (temp.Length != 0)
                            {
                                double dSearchPeriod = mChartVariable.searchPeriod;

                                foreach (DataRow dr in DTTSTemp.Tables[0].Rows)
                                {
                                    DateTime dt = (DateTime)dr[0];
                                    mllstChartSearchData[Definition.CONDITION_KEY_END_DTTS] = dt.ToString(Definition.DATETIME_FORMAT);
                                    this.mEndTime = mllstChartSearchData[Definition.CONDITION_KEY_END_DTTS].ToString();

                                    if (!double.IsNaN(dSearchPeriod))
                                    {
                                        mllstChartSearchData[Definition.CONDITION_KEY_START_DTTS] = dt.AddDays(dSearchPeriod).ToString(Definition.DATETIME_FORMAT);
                                    }
                                    else
                                    {
                                        mllstChartSearchData[Definition.CONDITION_KEY_START_DTTS] = dt.AddDays(-7).ToString(Definition.DATETIME_FORMAT);
                                    }
                                    this.mStartTime = mllstChartSearchData[Definition.CONDITION_KEY_START_DTTS].ToString();
                                }
                                dsParsingDataOriginal = CommonPageUtilUsingThread.CLOBnBLOBParsingRaw(_ds, mllstChartSearchData, false, includingToggleData, this.mApplyRestric, mStartTime, mEndTime, _isPassedComp);
                            }
                            else
                            {
                                EESProgressBar.CloseProgress(this);
                                MSGHandler.DisplayMessage(MSGType.Warning, $"Chart:{mChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");
                                return;
                            }
                        }

                        if (DataUtil.IsNullOrEmptyDataSet(dsParsingDataOriginal))
                        {
                            EESProgressBar.CloseProgress(this);
                            MSGHandler.DisplayMessage(MSGType.Warning, $"Chart:{mChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");

                            if (_isDataLimitApplied)
                            {
                                ClearCopyVariable();
                            }

                            return;
                        }

                        mDTChartData = dsParsingDataOriginal.Tables[0];   //DATA, TEMPDATA, SUMTEMP
                        mDTParsingRawData = dsParsingDataOriginal.Tables["RAWDATA"];

                        if (mChartVariable.CHART_PARENT_MODE == CHART_PARENT_MODE.MODELING)
                        {
                            mChartVariable.DEFAULT_CHART = mDTChartData.Rows[0][COLUMN.DEFAULT_CHART_LIST].ToString();
                        }
                    }
                    
                }

                if (mChartVariable.DEFAULT_CHART.Contains("RAW"))
                {
                    mChartVariable.DEFAULT_CHART = "RAW";
                }
                else
                {
                    mChartVariable.DEFAULT_CHART = string.Empty;
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();

                if (DataUtil.IsNullOrEmptyDataTable(mDTChartData) || string.IsNullOrEmpty(mChartVariable.DEFAULT_CHART))
                {
                    this.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Warning, $"Chart:{mChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");

                    if (_isDataLimitApplied)
                    {
                        ClearCopyVariable();
                    }
                }
                else
                {
                    //mDTParsingData.Dispose();
                    MemoryTool.DataTableRelease(ref mDTParsingData);

                    /*SPC-1605, Data 수 확인하여 사용자에게 Limit 알림 시작*/
                    if (_isDataLimitApplied)
                    {
                        int dataCount = GetRawDataCount(mDTChartData);
                        int dataCountLimit = mInitialization.GetDataCountLimit(Definition.PAGE_KEY_SPC_CONTROL_CHART_UC); //xml 속성값이 없으면 -1 반환.

                        if (dataCountLimit >= 0 && dataCount > dataCountLimit)
                        {
                            DialogResult dialogResult = MSGHandler.DialogQuestionResult("SPC_INFO_CHART_DATA_COUNT_LIMIT",
                                new string[] { string.Format("{0:n0}", dataCountLimit), string.Format("{0:n0}", dataCount) },
                                MessageBoxButtons.YesNo);

                            if (dialogResult == DialogResult.No)
                            {
                                GetCopyVariableForDataCountLimit();
                                ClearCopyVariable();
                                return;
                            }
                            else
                            {
                                ClearCopyVariable();
                            }
                        }
                    }

                    List<string> rawIDs = new List<string>();

                    if (mDTChartData.Columns.Contains(Definition.CHART_COLUMN.OCAP_RAWID))
                    {
                        bool bRawOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.RAW_OCAP_LIST);
                        bool bMeanOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.MEAN_OCAP_LIST);
                        bool bStdOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.STDDEV_OCAP_LIST);
                        bool bRangeOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.RANGE_OCAP_LIST);
                        bool bMaOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.MA_OCAP_LIST);
                        bool bMsOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.MSD_OCAP_LIST);
                        bool bMrOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.MR_OCAP_LIST);
                        bool bEwmaMeanOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST);
                        bool bEwmaStdOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST);
                        bool bEwmaRangeOcap = mDTChartData.Columns.Contains(Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST);

                        foreach (DataRow dr in mDTChartData.Rows)
                        {
                            string rawid;
                            string sTemp;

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

                        foreach (DataRow dr in mDTParsingRawData.Rows)
                        {
                            if (bRawOcap)
                            {
                                string rawid = dr[Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString();

                                string sTemp = rawid.Replace("^", "").Replace(";", "");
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
                        }

                        if (rawIDs.Count == 0)
                        rawIDs.Add("");

                        llstTmpOcapComment = new LinkedList();
                        llstTmpOcapComment.Add(Definition.CONDITION_KEY_OOC_TRX_SPC_RAWID, rawIDs.ToArray());

                        if (this.mllstSearchCondition[Definition.DynamicCondition_Search_key.DATETIME_FROM] != null)
                        {
                            DataTable dt = (DataTable)this.mllstSearchCondition[Definition.DynamicCondition_Search_key.DATETIME_FROM];
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_START_DTTS, (DateTime.Parse(dt.Rows[0][Definition.DynamicCondition_Condition_key.VALUEDATA].ToString()).AddHours(-12)).ToString(Definition.DATETIME_FORMAT_MS));
                        }
                        else if (this.mStartTime != null && this.mStartTime.Length > 0)
                        {
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_START_DTTS, (DateTime.Parse(this.mStartTime).AddHours(-12)).ToString(Definition.DATETIME_FORMAT_MS));
                        }
                        if (this.mllstSearchCondition[Definition.DynamicCondition_Search_key.DATETIME_TO] != null)
                        {
                            DataTable dt = (DataTable)this.mllstSearchCondition[Definition.DynamicCondition_Search_key.DATETIME_TO];
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_END_DTTS, (DateTime.Parse(dt.Rows[0][Definition.DynamicCondition_Condition_key.VALUEDATA].ToString()).AddHours(12)).ToString(Definition.DATETIME_FORMAT_MS));
                        }
                        else if (this.mEndTime != null && this.mEndTime.Length > 0)
                        {
                            llstTmpOcapComment.Add(Definition.CONDITION_KEY_END_DTTS, (DateTime.Parse(this.mEndTime).AddHours(12)).ToString(Definition.DATETIME_FORMAT_MS));
                        }

                        byte[] baData = llstTmpOcapComment.GetSerialData();

                        _dsOcapComment = _wsSPC.GetOCAPCommentList_New(baData);
                    }

                    this._isNormalChart = _wsSPC.GetUseNormalValuebyChartID(this.mllstChartSearchData.GetSerialData());

                    mChartVariable.lstDefaultChart.Clear();
                    mChartVariable.complex_yn = Definition.VARIABLE_Y;
                    mChartVariable.OPERATION_ID = mDTChartData.Rows[0][Definition.CHART_COLUMN.OPERATION_ID].ToString();
                    mChartVariable.PRODUCT_ID = mDTChartData.Rows[0][Definition.CHART_COLUMN.PRODUCT_ID].ToString();
                    mChartVariable.lstDefaultChart = CommonPageUtil.DefaultChartSplit(mChartVariable.DEFAULT_CHART);

                    mChartVariable.CHART_PARENT_MODE = CHART_PARENT_MODE.SPC_CONTROL_CHART;
                    mChartVariable.dateTimeStart = DateTime.Parse(this.mStartTime);
                    mChartVariable.dateTimeEnd = DateTime.Parse(this.mEndTime);
                    mChartVariable.dtParseRawData = _createChartDT.GetMakeDataTable(mDTParsingRawData);
                    mChartVariable.dtParamData = _createChartDT.GetMakeDataTable(mDTChartData);
                    mChartVariable.lstRawColumn = _createChartDT.lstRawColumn;

                    _createChartDT.COMPLEX_YN = Definition.VARIABLE_Y;

                    if (_dsOcapComment != null)
                        mChartVariable.dtOCAP = _dsOcapComment.Tables[0];

                    if (mDTChartData != null) mDTChartData.Dispose();
                    if (_createChartDT != null) _createChartDT = null;
                }
                //EESProgressBar.CloseProgress(this);
                this.InitializePage();
            }
            catch (Exception ex)
            {
                this.MsgClose();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                EESProgressBar.CloseProgress(this);
            }
        }

        private void CopiedVeriableMemoryRelease()
        {
            try
            {
                if (_dicCopiedVariables != null)
                {
                    foreach (KeyValuePair<string, object> _dicCopiedVariable in _dicCopiedVariables)
                    {
                        switch (_dicCopiedVariable.Key)
                        {
                            case Definition.COPIED_VARIABLE.VAR_CHART_VARIABLE:
                                if (_dicCopiedVariable.Value != null)
                                {
                                    ChartInterface chartVariableCopy = _dicCopiedVariable.Value as ChartInterface;
                                    chartVariableCopy.ReleaseChartData();
                                    chartVariableCopy = null;
                                }
                                break;

                            case Definition.COPIED_VARIABLE.VAR_OCAP_DATA:
                            case Definition.COPIED_VARIABLE.VAR_CONTEXT_DATA:
                            case Definition.COPIED_VARIABLE.VAR_CUSTOM_CONTEXT_DATA:
                                if (_dicCopiedVariable.Value != null)
                                {
                                    DataTable dtData = _dicCopiedVariable.Value as DataTable;
                                    MemoryTool.DataTableRelease(ref dtData);
                                }
                                break;
                        }

                        Object obj = _dicCopiedVariables[_dicCopiedVariable.Key];
                        obj = null;
                    }
                    _dicCopiedVariables.Clear();
                    _dicCopiedVariables = null;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        /// <summary>
        /// Search 수행 시 Data Count Limit 기능 적용할 때 기존 변수들 저장해두기 (몇몇 변수 값들이 변하기 때문에)
        /// </summary>
        private void SetCopyVariableForDataCountLimit()
        {
            CopiedVeriableMemoryRelease();

            _dicCopiedVariables = new Dictionary<string, object>();

            if (this.mChartVariable == null)
            {
                _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_CHART_VARIABLE, null);
            }
            else
            {
                ChartInterface ciTemp = (ChartInterface)this.mChartVariable.Clone();
                ciTemp.dtOCAP = mChartVariable.dtOCAP.Copy();
                ciTemp.dtParamData = mChartVariable.dtParamData.Copy();
                ciTemp.dtResource = mChartVariable.dtResource.Copy();

                _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_CHART_VARIABLE, ciTemp);
            }

            if (this._dtOCAPData == null)
            {
                _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_OCAP_DATA, null);
            }
            else
            {
                _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_OCAP_DATA, this._dtOCAPData.Copy());
            }

            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_SITE, this.mSite);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_FAB, this.mFab);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_LINE_RAWID, this.mLineRawID);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_LINE, this.mLine);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_PARAM_TYPE_CD, this.mParamTypeCd);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_AREA_RAWID, this.mAreaRawID);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_AREA, this.mArea);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_IS_APPLY_RESTRICT, this.mApplyRestric);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_EQP_MODEL, this.mEQPModel);

            if (this.mDTContext == null)
            {
                _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_CONTEXT_DATA, null);
            }
            else
            {
                _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_CONTEXT_DATA, this.mDTContext.Copy());
            }

            if (this.mDTCustomContext == null)
            {
                _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_CUSTOM_CONTEXT_DATA, null);
            }
            else
            {
                _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_CUSTOM_CONTEXT_DATA, this.mDTCustomContext.Copy());
            }
            
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_START_TIME, this.mStartTime);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_END_TIME, this.mEndTime);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_OCAP_RAWID_URL, this._sOCAPRawIDURL);
            _dicCopiedVariables.Add(Definition.COPIED_VARIABLE.VAR_GROUP_NAME, this._sGroupName);
        }

        /// <summary>
        /// Data Count Limit 처리 때 Copy해뒀던 변수값 돌려받기
        /// </summary>
        private void GetCopyVariableForDataCountLimit()
        {
            if (_dicCopiedVariables == null)
            {
                return;
            }

            //chartVariable
            ChartInterface chartVariableCopy = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_CHART_VARIABLE] as ChartInterface;

            if (chartVariableCopy == null)
            {
                if(this.mChartVariable != null)
                {
                    this.mChartVariable.ReleaseChartData();
                    this.mChartVariable = null;
                }
            }
            else
            {
                this.mChartVariable = (ChartInterface)chartVariableCopy.Clone();
                this.mChartVariable.dtOCAP = chartVariableCopy.dtOCAP.Copy();
                this.mChartVariable.dtParamData = chartVariableCopy.dtParamData.Copy();
                this.mChartVariable.dtResource = chartVariableCopy.dtResource.Copy();

                chartVariableCopy.ReleaseChartData();
                chartVariableCopy = null;
                _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_CHART_VARIABLE] = null; //효율적 memory 관리를 위하여 바로 null 시켜버림
            }

            //_dtOCAPData
            DataTable dtOcapDataCopy = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_OCAP_DATA] as DataTable;

            if (dtOcapDataCopy == null)
            {
                MemoryTool.DataTableRelease(ref this._dtOCAPData);
            }
            else
            {
                this._dtOCAPData = dtOcapDataCopy.Copy();

                MemoryTool.DataTableRelease(ref dtOcapDataCopy);
                _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_OCAP_DATA] = null;
            }

            //mSite
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_SITE] == null)
            {
                this.mSite = null;
            }
            else
            {
                this.mSite = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_SITE].ToString();
            }

            //mFab
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_FAB] == null)
            {
                this.mFab = null;
            }
            else
            {
                this.mFab = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_FAB].ToString();
            }

            //mLineRawID
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_LINE_RAWID] == null)
            {
                this.mLineRawID = null;
            }
            else
            {
                this.mLineRawID = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_LINE_RAWID].ToString();
            }

            //mLine
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_LINE] == null)
            {
                this.mLine = null;
            }
            else
            {
                this.mLine = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_LINE].ToString();
            }

            //mParamTypeCd
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_PARAM_TYPE_CD] == null)
            {
                this.mParamTypeCd = null;
            }
            else
            {
                this.mParamTypeCd = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_PARAM_TYPE_CD].ToString();
            }

            //mAreaRawID
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_AREA_RAWID] == null)
            {
                this.mAreaRawID = null;
            }
            else
            {
                this.mAreaRawID = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_AREA_RAWID].ToString();
            }

            //mArea
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_AREA] == null)
            {
                this.mArea = null;
            }
            else
            {
                this.mArea = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_AREA].ToString();
            }
            
            //mApplyRestric
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_IS_APPLY_RESTRICT] != null)
            {
                this.mApplyRestric = (bool)_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_IS_APPLY_RESTRICT];
            }

            //mEQPModel
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_EQP_MODEL] == null)
            {
                this.mEQPModel = null;
            }
            else
            {
                this.mEQPModel = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_EQP_MODEL].ToString();
            }

            //mDTContext
            DataTable dtContextCopy = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_CONTEXT_DATA] as DataTable;

            if (dtContextCopy == null)
            {
                MemoryTool.DataTableRelease(ref this.mDTContext);
            }
            else
            {
                this.mDTContext = dtContextCopy.Copy();
                dtContextCopy.Clear();
                dtContextCopy = null;
                _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_CONTEXT_DATA] = null;
            }

            //mDTCustomContext
            DataTable dtCustomContextCopy = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_CUSTOM_CONTEXT_DATA] as DataTable;
            
            if (dtCustomContextCopy == null)
            {
                MemoryTool.DataTableRelease(ref this.mDTCustomContext);
            }
            else
            {
                this.mDTCustomContext = dtCustomContextCopy.Copy();
                dtCustomContextCopy.Clear();
                dtCustomContextCopy = null;
                _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_CUSTOM_CONTEXT_DATA] = null;
            }

            //mStartTime
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_START_TIME] == null)
            {
                this.mStartTime = null;
            }
            else
            {
                this.mStartTime = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_START_TIME].ToString();
            }

            //mEndTime
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_END_TIME] == null)
            {
                this.mEndTime = null;
            }
            else
            {
                this.mEndTime = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_END_TIME].ToString();
            }

            //_sOCAPRawIDURL
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_OCAP_RAWID_URL] == null)
            {
                this._sOCAPRawIDURL = null;
            }
            else
            {
                this._sOCAPRawIDURL = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_OCAP_RAWID_URL].ToString();
            }

            //_sGroupName
            if (_dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_GROUP_NAME] == null)
            {
                this._sGroupName = null;
            }
            else
            {
                this._sGroupName = _dicCopiedVariables[Definition.COPIED_VARIABLE.VAR_GROUP_NAME].ToString();
            }

            CopiedVeriableMemoryRelease();
        }

        /// <summary>
        /// Copy 변수값들 Clear하기
        /// </summary>
        private void ClearCopyVariable()
        {
            _dicCopiedVariables.Clear();            
            _dicCopiedVariables = null;

            _isDataLimitApplied = false;
        }

        /// <summary>
        /// Raw Data의 개수를 Get
        /// </summary>
        /// <param name="dtChartData"></param>
        /// <returns>Count of raw data</returns>
        private int GetRawDataCount(DataTable dtChartData)
        {
            int dataCount = 0;

            if (dtChartData.Rows.Count < 1 || this.mParamTypeCd == "MET")
            {
                return 0;
            }

            bool isWaferColumn = false;

            for (int i = 0; i < dtChartData.Columns.Count; i++)
            {
                if (dtChartData.Columns[i].ColumnName.Contains("wafer"))
                {
                    isWaferColumn = true;
                    break;
                }
            }

            if (isWaferColumn && dtChartData.Rows.Count > 0)
            {
                foreach (DataRow dr in dtChartData.Rows)
                {
                    string sRaw_dtts = dr[COLUMN.RAW_DTTS].ToString();
                    string[] saRaw_dtts = sRaw_dtts.Split(';');
                    string[] saRaw = dr["RAW"].ToString().Split(';');

                    if (sRaw_dtts.Length != 0)
                    {
                        if ((saRaw_dtts.Length != saRaw.Length || saRaw_dtts.Length != dr[COLUMN.PARAM_LIST].ToString().Split(';').Length) &&
                            (saRaw_dtts.Length != saRaw.Length || saRaw_dtts.Length != dr[COLUMN.PARAM_LIST].ToString().Split(';').Length - 1))
                        {
                            continue;
                        }

                        for (int i = 0; i < saRaw.Length; i++)
                        {
                            if (saRaw[i].Length > 0)
                            {
                                dataCount++;
                            }
                        }
                    }
                    else
                    {
                        dataCount++;
                    }
                }
            }
            else
            {
                dataCount = dtChartData.Rows.Count;
            }

            return dataCount;
        }

        #endregion

        #region ::: EventHandler

        #region ::: Event Methods
        private CalBaseChart FindSPCChart(Control ctl)
        {
            Control parentControl = ctl.Parent;
            while (parentControl != null)
            {
                if (parentControl is CalBaseChart)
                    return parentControl as CalBaseChart;
                else
                    parentControl = parentControl.Parent;
            }

            return null;
        }

        private CalBaseChart FindFirstChart()
        {
            CalBaseChart chart = null;

            if (this.pnlChart.Controls.Count == this.mllstChart.Count)
            {
                for (int i=0; i<this.mllstChart.Count; i++)
                {
                    string chartKey = this.mllstChart.GetKey(i).ToString();

                    for (int j = 0; j < this.pnlChart.Controls.Count; j++)
                    {
                        if ((chartKey == this.pnlChart.Controls[j].Name ) && this.pnlChart.Controls[j] is CalBaseChart)
                        {
                            chart = this.pnlChart.Controls[j] as CalBaseChart;

                            if (chart.dtDataSource == null || chart.dtDataSource.Rows.Count < 1)
                            {
                                continue;
                            }
                                                            
                            return chart;
                        }
                    }
                }
            }
            
            return chart;
        }

        private string GetOCAPRawID(DataTable dt, int rowIndex)
        {
            string strRawid = string.Empty;
            if (dt.Columns.Contains(Definition.CHART_COLUMN.OCAP_RAWID))
                strRawid = dt.Rows[0][Definition.CHART_COLUMN.OCAP_RAWID].ToString();

            if (string.IsNullOrEmpty(strRawid))
            {
                if (this.clickedChart != null)
                {
                    switch (this.clickedChart.Name)
                    {
                        case Definition.CHART_TYPE.RAW:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString().Replace("^",";");
                            break;
                        case Definition.CHART_TYPE.XBAR:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.MEAN_OCAP_LIST].ToString().Replace("^", ";");
                            break;
                        case Definition.CHART_TYPE.RANGE:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.RANGE_OCAP_LIST].ToString().Replace("^", ";");
                            break;
                        case Definition.CHART_TYPE.STDDEV:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.STDDEV_OCAP_LIST].ToString().Replace("^", ";");
                            break;
                        case Definition.CHART_TYPE.MA:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.MA_OCAP_LIST].ToString().Replace("^", ";");
                            break;
                        case Definition.CHART_TYPE.MSD:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.MSD_OCAP_LIST].ToString().Replace("^", ";");
                            break;
                        case Definition.CHART_TYPE.MR:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.MR_OCAP_LIST].ToString().Replace("^", ";");
                            break;
                        case Definition.CHART_TYPE.EWMA_MEAN:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST].ToString().Replace("^", ";");
                            break;
                        case Definition.CHART_TYPE.EWMA_RANGE:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST].ToString().Replace("^", ";");
                            break;
                        case Definition.CHART_TYPE.EWMA_STDDEV:
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST].ToString().Replace("^",";");
                            break;

                    }
                }
            }

            return strRawid;
        }

        private void ClickButtonCalc()
        {
            Common.ChartCalculationPopup chartCalcPopup = new BISTel.eSPC.Custom.Page.Common.ChartCalculationPopup();
            chartCalcPopup.URL = this.URL;
            chartCalcPopup.SessionData = this.sessionData;
            chartCalcPopup.SModelConfigRawID = ChartVariable.MODEL_CONFIG_RAWID;
            //SPC-929, KBLEE, START
            chartCalcPopup.SSite = mSite;
            chartCalcPopup.SFab = mFab;
            chartCalcPopup.SLine = mLine;
            chartCalcPopup.SArea = mArea;
            chartCalcPopup.SLineRawId = mLineRawID;
            chartCalcPopup.SAreaRawId = mAreaRawID;
            chartCalcPopup.SEQPModel = mEQPModel;
            chartCalcPopup.SApplicatioinName = this.ApplicationName;
            //SPC-929, KBLEE, END
            chartCalcPopup.InitializePopup();
            chartCalcPopup.ShowDialog(this);
        }

        private void ClickButtonChartView()
        {
            if (IsToggleInformationChanged())
            {
                if (DialogResult.Yes != MSGHandler.DialogQuestionResult("SPC_INFO_NOT_SAVE_TOGGLE_INFO",
                                                                        new string[] { "" }, MessageBoxButtons.YesNo))
                    return;
            }

            BISTel.eSPC.Page.Common.Popup.ChartViewSelectedPopup chartViewPop = new BISTel.eSPC.Page.Common.Popup.ChartViewSelectedPopup();
            chartViewPop.URL = this.URL;
            chartViewPop.SessionData = this.sessionData;
            chartViewPop.DataSetChart = mDSChart; //Chart 종류   
            chartViewPop.llstDefaultChart = mllstChart;
            chartViewPop.InitializePopup();
            DialogResult result = chartViewPop.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                EESProgressBar.ShowProgress(this, "DRAWING CHART", false);
                mllstChart.Clear();
                mllstChart = chartViewPop.llstResultListChart;
                this.includingToggleData = false;
                CommonPageUtilUsingThread.DeleteToggleOffData(this.ChartVariable.dtParamData);
                CommonPageUtilUsingThread.DeleteToggleOffData(this.ChartVariable.dtParseRawData);
                this.InitializeChartSeriesVisibleType();
                this.InitializeChart();

                CalBaseChart baseChart = this.FindFirstChart();
                this.SetPropertyModelInfomation(baseChart, null);
                this.InvokeMoreInfomation(baseChart);

                //chart 다시 그림  
                chartViewPop.Dispose();
            }
        }

        private void ClickButtonConfiguration()
        {
            eSPC.Page.Modeling.SPCConfigurationPopup spcConifgPopup = new eSPC.Page.Modeling.SPCConfigurationPopup();
            spcConifgPopup.SESSIONDATA = this.sessionData;
            spcConifgPopup.URL = this.URL;
            spcConifgPopup.PORT = this.Port;
            spcConifgPopup.CONFIG_MODE = ConfigMode.MODIFY;
            spcConifgPopup.CONFIG_RAWID = ChartVariable.MODEL_CONFIG_RAWID;
            spcConifgPopup.MAIN_YN = ChartVariable.MAIN_YN;
            spcConifgPopup.LINE_RAWID = this.mLineRawID;
            spcConifgPopup.AREA_RAWID = this.mAreaRawID;
            spcConifgPopup.GROUP_NAME = this.GROUP_NAME;
            if (ChartVariable.MAIN_YN.ToUpper() == "Y")
            {
                if (0 < _wsSPC.GetTheNumberOfSubConfigOfModel(ChartVariable.MODEL_CONFIG_RAWID))
                    spcConifgPopup.HAS_SUBCONFIGS = true;
                else
                    spcConifgPopup.HAS_SUBCONFIGS = false;
            }
            if (isMETChartPage)
            {
                spcConifgPopup.MODELINGTYPE = "MET";
            }
            else
            {
                if (isMETChartPopUp)
                {
                    spcConifgPopup.MODELINGTYPE = "MET";
                }
                else
                {
                    spcConifgPopup.MODELINGTYPE = "TRACE";
                }
            }

            spcConifgPopup.GROUP_NAME = _sGroupName;
            spcConifgPopup.CHART_ID = sChartID;
            spcConifgPopup.InitializePopup();
            DialogResult result = spcConifgPopup.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                if (this.CHART_MODE == CHART_PARENT_MODE.SPC_CONTROL_CHART)
                {
                    if (llstSearchCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                    {
                        DataTable dtModelMst = spcConifgPopup.SPCMODELDATA_DATASET.Tables[TABLE.MODEL_MST_SPC];

                        DataTable dtSPCModel = (DataTable)this.llstSearchCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                        dtSPCModel.Rows[0][COLUMN.GROUP_NAME] = spcConifgPopup.GROUP_NAME;

                        DataTable dtSPCGroup = (DataTable)llstSearchCondition[Definition.CONDITION_KEY_GROUP_NAME];

                        dtSPCGroup.Rows[0][DCUtil.VALUE_FIELD] = spcConifgPopup.GROUP_NAME;
                        dtSPCGroup.Rows[0][DCUtil.DISPLAY_FIELD] = spcConifgPopup.GROUP_NAME;
                        dtSPCGroup.Rows[0]["CHECKED"] = "T";

                        this._sGroupName = spcConifgPopup.GROUP_NAME;

                        this.RefreshConditions(llstSearchCondition);
                    }
                }
                this.GROUP_NAME = spcConifgPopup.GROUP_NAME;
                spcConifgPopup.Dispose();
            }

        }

        private void ClickButtonShowChartData()
        {
            ChartDataPopup chartDataPop = null;
            if (isFiltered)
            {
                chartDataPop = new ChartFilteredDataPopup { URL = this.URL, SessionData = this.sessionData };
                //DataSet filteredParam = new DataSet();
                //foreach (DataTable table in _dataManager.FilteredRawDataSet.Tables)
                //{
                //    DataTable dt = CommonPageUtilUsingThread.ExcelExport(table.Copy(), ChartVariable.lstRawColumn);
                //    dt.TableName = table.TableName;
                //    filteredParam.Tables.Add(dt);
                //}
                chartDataPop.AddParamData(_dataManager.FilteredRawDataSet);
            }
            else
            {
                chartDataPop = new ChartDataPopup { URL = this.URL, SessionData = this.sessionData };
                //DataTable dt = _dataManager.RawDataTableOriginal.Copy();
                //chartDataPop.AddParamData(CommonPageUtilUsingThread.ExcelExport(dt, ChartVariable.lstRawColumn));
                chartDataPop.AddParamData(_dataManager.RawDataTableOriginal);
            }
            
            if (this.mParamTypeCd != "MET")
            {
                if (_dataManager.ParsingRawDataTable != null)
                {
                    chartDataPop.isVisibleRawData = true;
                    if (isFiltered)
                    {
                        //DataSet filteredRaw = new DataSet();
                        //foreach (DataTable table in this.filteredRawData.Tables)
                        //{
                        //    DataTable dt = CommonPageUtilUsingThread.ExcelExportRaw(table, ChartVariable.lstRawColumn);
                        //    dt.TableName = table.TableName;
                        //    filteredRaw.Tables.Add(dt);
                        //}
                        chartDataPop.AddRawData(this.filteredRawData);
                    }
                    else
                    {
                        //DataTable dtRaw = _dataManager.ParsingRawDataTable.Copy();
                        //chartDataPop.AddRawData(CommonPageUtilUsingThread.ExcelExportRaw(dtRaw, ChartVariable.lstRawColumn));
                        chartDataPop.AddRawData(_dataManager.ParsingRawDataTable);
                    }
                }
            }

            chartDataPop.InitializePopup(ChartVariable.lstRawColumn);
            DialogResult result = chartDataPop.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                chartDataPop.Dispose();
            }
        }


        //private void CursorSynchronize(Steema.TeeChart.Tools.CursorTool SRC, Steema.TeeChart.Tools.CursorTool DEST)
        //{
        //    DEST.XValue = SRC.XValue;
        //    DEST.YValue = SRC.YValue;
        //}

        #endregion



        private void SPCChart_Resize(object sender, System.EventArgs e)
        {
            CalBaseChart baseChart = null;
            int iCount = this.pnlChart.Controls.Count;
            int iHeight = 0;
            if (iCount == 1)
            {
                iHeight = this.pnlChart.Height;
            }
            else if (iCount > 1)
            {
                iHeight = this.pnlChart.Height / 2;
            }


            for (int i = 0; i < this.pnlChart.Controls.Count; i++)
            {
                baseChart = (CalBaseChart)this.pnlChart.Controls[i];
                baseChart.Height = iHeight;
            }
        }


        public void bTitlePanel1_Resize(object sender, System.EventArgs e)
        {

            BTitlePanel _bTitlePanel = sender as BTitlePanel;

            try
            {
                SPCChart_Resize(this, null);
            }
            catch (Exception ex)
            {
                EESUtil.DebugLog(ex);
            }
        }

        private void bchk_Click(object sender, System.EventArgs e)
        {
            BCheckBox chk = (BCheckBox)sender;
            if (chk == null) return;
            CalBaseChart baseChart = null;
            for (int i = 0; i < this.pnlChart.Controls.Count; i++)
            {
                baseChart = (CalBaseChart)this.pnlChart.Controls[i];
                this.mllstChartSeriesVisibleType.Remove(chk.Text);
                this.mllstChartSeriesVisibleType.Add(chk.Text, chk.Checked);
                baseChart.llstChartSeriesVisibleType = mllstChartSeriesVisibleType;
                baseChart.ChangeSeriesStyle(chk.Text, chk.Checked);
            }
        }



        void SPCChart_ClickBackground(object sender, MouseEventArgs e)
        {
            CalBaseChart baseChart = FindSPCChart((Control)sender);
            RemoveToggleOn(baseChart);
            RemoveToggleOff(baseChart);
            RemoveLinkTraceChart(baseChart);
            iValueIndex = -1;
        }

        private void SPCChart_ClickSeries(object sender, Series s, int valueIndex, MouseEventArgs e)
        {
            try
            {
                if (e.Button == System.Windows.Forms.MouseButtons.Left)
                {
                    if (((ChartSeriesGroup)sender).ActtcaToolTip.IsMovingToolTip)
                    {
                        return;
                    }

                    SeriesInfo seriesInfo = ((ChartSeriesGroup)sender).GetSeriesInfo(s);

                    if (seriesInfo == null || !seriesInfo.SeriesData.Columns.Contains(CommonChart.COLUMN_NAME_SEQ_INDEX) || s[valueIndex] == null)
                    {
                        return;
                    }
                                                          
                    CalBaseChart baseChart = FindSPCChart((Control)sender);

                    if (baseChart is CalDefaultChart)
                    {
                        #region ::Null Point Tooltip Treatment
                        // ## Null 로 보여지지 않는 Point 가 Data 가 있는 Point 와 겹쳐져 있는 경우 Mouse 가 Click 된 Pixel 내에 Data 가 있는 Series 의 Point 찾아 Tooltip 이 연결되도록 한다.
                        try
                        {
                            if (s.Visible == true && s is Steema.TeeChart.Styles.CustomPoint && s[valueIndex].Color.Name.Equals("Transparent"))
                            {
                                Series targetSeries = null;
                                int targetValueIndex = -1;

                                int tempValueIndex = valueIndex;

                                float xPosition = 0;
                                float yPosition = 0;

                                float horizGapSize = 0;
                                float vertGapSize = 0;

                                float xUpperPosition = 0;
                                float xLowerPosition = 0;

                                float yUpperPosition = 0;
                                float yLowerPosition = 0;

                                for (int i = 0; i < 10; i++)
                                {
                                    if (0 < tempValueIndex)
                                    {
                                        foreach (Series series in baseChart.SPCChart.GetAllSeries())
                                        {
                                            if (!series.Visible
                                                || series[tempValueIndex].Color.Name.Equals("Transparent")
                                                || !(series is Steema.TeeChart.Styles.CustomPoint)
                                                )
                                            {
                                                continue;
                                            }

                                            xPosition = series.CalcXPos(tempValueIndex);
                                            yPosition = series.CalcYPos(tempValueIndex);

                                            horizGapSize = (float)((Steema.TeeChart.Styles.CustomPoint)series).Pointer.HorizSize / 2;
                                            vertGapSize = (float)((Steema.TeeChart.Styles.CustomPoint)series).Pointer.VertSize / 2;

                                            xUpperPosition = xPosition + horizGapSize;
                                            xLowerPosition = xPosition - horizGapSize;

                                            yUpperPosition = yPosition + vertGapSize;
                                            yLowerPosition = yPosition - vertGapSize;

                                            if (xLowerPosition <= e.X && e.X <= xUpperPosition
                                                && yLowerPosition <= e.Y && e.Y <= yUpperPosition)
                                            {
                                                targetSeries = series;
                                                targetValueIndex = tempValueIndex;
                                                break;
                                            }
                                        }

                                        if (targetValueIndex > 0)
                                        {
                                            break;
                                        }

                                        tempValueIndex--;
                                    }
                                }

                                if (targetSeries != null)
                                {
                                    SPCChart_ClickSeries(sender, targetSeries, targetValueIndex, new MouseEventArgs(e.Button, e.Clicks, e.X, e.Y, e.Delta));
                                    return;
                                }
                                else
                                {
                                    ((ChartSeriesGroup)sender).ActtcaToolTip.Hide();
                                    baseChart.SPCChart.PointCrossLine.ClearCrossLine();
                                    return;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                        }

                        #endregion


                        #region ::ToolTip Make

                        this.clickedChart = baseChart;
                        this.clickedSeries = s;
                        this.clickedIndex = valueIndex;

                        RefreshToggleOnOffInContextMenu(baseChart, s, valueIndex);

                        string strCol = s.Title;

                        if (strCol == Definition.CHART_COLUMN.AVG)
                        {
                            strCol = Definition.CHART_COLUMN.MEAN;
                        }
                        else if (strCol == Definition.CHART_COLUMN.USL_LSL)
                            strCol = Definition.CHART_COLUMN.USL;
                        else if (strCol == Definition.CHART_COLUMN.UCL_LCL)
                            strCol = Definition.CHART_COLUMN.UCL;

                        if (!seriesInfo.SeriesData.Columns.Contains(strCol))
                        {
                            strCol = baseChart.SPCChart.GetSeriesInfo(s).YColumn;
                        }
                        string strValue = seriesInfo.SeriesData.Rows[valueIndex][strCol].ToString();
                        int _iSEQIdx = Convert.ToInt32(seriesInfo.SeriesData.Rows[valueIndex][CommonChart.COLUMN_NAME_SEQ_INDEX].ToString());

                        int iDTSOURCEID = -1;
                        if(seriesInfo.SeriesData.Columns.Contains(Definition.CHART_COLUMN.DTSOURCEID))
                            iDTSOURCEID = Convert.ToInt32(seriesInfo.SeriesData.Rows[valueIndex][Definition.CHART_COLUMN.DTSOURCEID].ToString());
                      

                        if (this.mParamTypeCd != "MET" && baseChart.Name == "RAW")
                        {
                            this.isRawClick = true;
                            if(valueIndex == _iSEQIdx)
                            {
                                DataRow dr = this._dataManager.ParsingRawDataTable.Rows[valueIndex];
                                if (iDTSOURCEID > 0)
                                {
                                    SetPropertyModelInfomation(baseChart, dr);
                                }

                                MemoryTool.DataTableRelease(ref this._dtOCAPData);
                                this._dtOCAPData = ChartVariable.dtParseRawData.Clone();
                                this._dtOCAPData.ImportRow(dr);
                                iValueIndex = valueIndex;
                            }
                            else
                            {
                                DataRow dr = this._dataManager.ParsingRawDataTable.Rows[_iSEQIdx];
                                if (iDTSOURCEID > 0)
                                {
                                    SetPropertyModelInfomation(baseChart, dr);
                                }

                                MemoryTool.DataTableRelease(ref this._dtOCAPData);
                                this._dtOCAPData = ChartVariable.dtParseRawData.Clone();
                                this._dtOCAPData.ImportRow(dr);
                                iValueIndex = _iSEQIdx;
                            }
                        }
                        else
                        {
                            if(valueIndex == _iSEQIdx)
                            {
                                this.isRawClick = false;

                                MemoryTool.DataTableRelease(ref this._dtOCAPData);
                                this._dtOCAPData = ChartVariable.dtParamData.Clone();

                                if (iDTSOURCEID > 0)
                                {
                                    DataRow[] drOrinigal = this._dataManager.RawDataTableOriginal.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + iDTSOURCEID + "'");
                                    SetPropertyModelInfomation(baseChart, drOrinigal[0]);
                                    this._dtOCAPData.ImportRow(drOrinigal[0]);
                                }
                                else
                                {
                                    DataRow drOrinigal = this._dataManager.RawDataTableOriginal.Rows[valueIndex];
                                    this._dtOCAPData.ImportRow(drOrinigal);
                                }
                                iValueIndex = valueIndex;
                            }
                            else
                            {
                                this.isRawClick = false;

                                MemoryTool.DataTableRelease(ref this._dtOCAPData);
                                this._dtOCAPData = ChartVariable.dtParamData.Clone();

                                if (iDTSOURCEID > 0)
                                {
                                    DataRow[] drOrinigal = this._dataManager.RawDataTableOriginal.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + iDTSOURCEID + "'");
                                    SetPropertyModelInfomation(baseChart, drOrinigal[0]);
                                    this._dtOCAPData.ImportRow(drOrinigal[0]);
                                }
                                else
                                {
                                    DataRow drOrinigal = this._dataManager.RawDataTableOriginal.Rows[_iSEQIdx];
                                    this._dtOCAPData.ImportRow(drOrinigal);
                                }
                                
                                iValueIndex = _iSEQIdx;
                            }
                        }
                        
                        if (!propertyGrid.Visible)
                        {
                            this.InvokeMoreInfomation(baseChart);
                        }

                        seriesInfo.IsCustomToolTip = true;                        
                        seriesInfo.IsVisibleToolTip = false;

                        _stt = baseChart.seriesToolTip;

                        this.CreateToolTip(strCol, strValue, baseChart.NAME, this._dtOCAPData);
                        baseChart.SPCChart.DefaultToolTipInfo = _stt;

                        string sTooltip = baseChart.seriesToolTip.GetToolTip(this._dtOCAPData.Rows[0]);
                        baseChart.SPCChart.CustomToolTipContent(sender, sTooltip, s, valueIndex, e);
                    }

                    #endregion
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                iValueIndex = -1;
            }
        }

        private void CreateToolTip(string strCol, string strValue, string chartName, DataTable dtData)
        {
            LinkedList llstChartSeries = new LinkedList();
            _stt.Clear();

            string _sEQPID = "-";
            string _sModuleAlias = "-";
            string _sLOTID = "-";
            string _sOperationID = "-";
            string _sSubstrateID = "-";
            string _sProductID = "-";
            string _sRecipeID = "-";

            try
            {
                if (dtData.Columns.Contains(Definition.CHART_COLUMN.EQP_ID))
                {
                    _sEQPID = dtData.Rows[0][Definition.CHART_COLUMN.EQP_ID].ToString();
                    if (_sEQPID.Length > 0 && _sEQPID.Split(';').Length > 1)
                    {
                        _sEQPID = _sEQPID.Split(';')[0];
                    }
                    _stt.Add(new SeriesToolTipOneRowInfo(Definition.CHART_COLUMN.EQP_ID, _sEQPID, new string[] { Definition.CHART_COLUMN.EQP_ID }));
                }

                if (dtData.Columns.Contains(Definition.CHART_COLUMN.MODULE_ALIAS))
                {
                    _sModuleAlias = dtData.Rows[0][Definition.CHART_COLUMN.MODULE_ALIAS].ToString();
                    if (_sModuleAlias.Length > 0 && _sModuleAlias.Split(';').Length > 1)
                    {
                        _sModuleAlias = _sModuleAlias.Split(';')[0];
                    }
                    _stt.Add(new SeriesToolTipOneRowInfo(Definition.CHART_COLUMN.MODULE_ALIAS, _sModuleAlias, new string[] { Definition.CHART_COLUMN.MODULE_ALIAS }));
                }

                if (dtData.Columns.Contains(Definition.CHART_COLUMN.LOT_ID))
                {
                    _sLOTID = dtData.Rows[0][Definition.CHART_COLUMN.LOT_ID].ToString();
                    if (_sLOTID.Length > 0 && _sLOTID.Split(';').Length > 1)
                    {
                        _sLOTID = _sLOTID.Split(';')[0];
                    }
                    _stt.Add(new SeriesToolTipOneRowInfo(Definition.CHART_COLUMN.LOT_ID, _sLOTID, new string[] { Definition.CHART_COLUMN.LOT_ID }));
                }

                if (dtData.Columns.Contains(Definition.CHART_COLUMN.OPERATION_ID))
                {
                    _sOperationID = dtData.Rows[0][Definition.CHART_COLUMN.OPERATION_ID].ToString();
                    if (_sOperationID.Length > 0 && _sOperationID.Split(';').Length > 1)
                    {
                        _sOperationID = _sOperationID.Split(';')[0];
                    }
                    _stt.Add(new SeriesToolTipOneRowInfo(Definition.CHART_COLUMN.OPERATION_ID, _sOperationID, new string[] { Definition.CHART_COLUMN.OPERATION_ID }));
                }

                if (dtData.Columns.Contains(Definition.CHART_COLUMN.SUBSTRATE_ID))
                {
                    _sSubstrateID = dtData.Rows[0][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();
                    if (_sSubstrateID.Length > 0 && _sSubstrateID.Split(';').Length > 1)
                    {
                        _sSubstrateID = _sSubstrateID.Split(';')[0];
                    }
                    _stt.Add(new SeriesToolTipOneRowInfo(Definition.CHART_COLUMN.SUBSTRATE_ID, _sSubstrateID, new string[] { Definition.CHART_COLUMN.SUBSTRATE_ID }));
                }

                if (dtData.Columns.Contains(Definition.CHART_COLUMN.PRODUCT_ID))
                {
                    _sProductID = dtData.Rows[0][Definition.CHART_COLUMN.PRODUCT_ID].ToString();
                    if (_sProductID.Length > 0 && _sProductID.Split(';').Length > 1)
                    {
                        _sProductID = _sProductID.Split(';')[0];
                    }
                    _stt.Add(new SeriesToolTipOneRowInfo(Definition.CHART_COLUMN.PRODUCT_ID, _sProductID, new string[] { Definition.CHART_COLUMN.PRODUCT_ID }));
                }

                if (dtData.Columns.Contains(Definition.CHART_COLUMN.RECIPE_ID))
                {
                    _sRecipeID = dtData.Rows[0][Definition.CHART_COLUMN.RECIPE_ID].ToString();
                    if (_sRecipeID.Length > 0 && _sRecipeID.Split(';').Length > 1)
                    {
                        _sRecipeID = _sRecipeID.Split(';')[0];
                    }
                    _stt.Add(new SeriesToolTipOneRowInfo(Definition.CHART_COLUMN.RECIPE_ID, _sRecipeID, new string[] { Definition.CHART_COLUMN.RECIPE_ID }));
                }

                if (mllstChart.Contains(chartName))
                {
                    llstChartSeries = CommonChart.GetChartSeries(chartName, ChartVariable.lstRawColumn);

                    if (chartName == Definition.CHART_TYPE.RAW)
                    {
                        if (!(llstChartSeries.Contains(Definition.BLOB_FIELD_NAME.PARAM_LIST) || llstChartSeries.Contains(Definition.BLOB_FIELD_NAME.PARAM_LIST.ToUpper())))
                        {
                            llstChartSeries.Add(Definition.BLOB_FIELD_NAME.PARAM_LIST, Definition.BLOB_FIELD_NAME.PARAM_LIST);
                        }
                        for (int i = llstChartSeries.Count - 1; i >= 0; i--)
                        {
                            if (llstChartSeries.GetKey(i).ToString().Contains("wafer"))
                            {
                                llstChartSeries.Remove(llstChartSeries.GetKey(i));
                            }
                        }
                    }

                    for (int i = 0; i < llstChartSeries.Count; i++)
                    {
                        string sKey = llstChartSeries.GetKey(i).ToString();
                        string sValue = llstChartSeries.GetValue(i).ToString();

                        if (sValue.Equals(Definition.CHART_COLUMN.USL) ||
                            sValue.Equals(Definition.CHART_COLUMN.LSL) ||
                            sValue.Equals(Definition.CHART_COLUMN.UCL) ||
                            sValue.Equals(Definition.CHART_COLUMN.LCL) ||
                            sValue.Equals(Definition.CHART_COLUMN.TARGET) ||
                            sValue.Equals(Definition.COL_TOGGLE_YN) ||
                            sValue.Equals(Definition.CHART_COLUMN.DTSOURCEID)) continue;

                        if (dtData.Columns.Contains(sKey))
                        {
                            if (dtData.Rows[0][sKey] != null && dtData.Rows[0][sKey].ToString().Length > 0)
                            {
                                if (chartName == Definition.CHART_TYPE.RAW)
                                {
                                    if (sKey.Equals(Definition.CHART_COLUMN.TIME) && dtData.Columns[sKey].DataType == typeof(DateTime))
                                    {
                                        //_stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), ((DateTime)dtData.Rows[0][sKey]).ToString(Definition.DATETIME_FORMAT_MS), new string[] { Definition.CHART_COLUMN.TIME }));
                                        _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), new string[] { Definition.CHART_COLUMN.TIME }));
                                    }
                                    else
                                    {
                                        //_stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), dtData.Rows[0][sKey].ToString(), new string[] { sValue }));
                                        _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), new string[] { sKey }));
                                    }
                                }
                                else
                                {
                                    if (strCol.Contains("wafer"))
                                    {
                                        if (chartName != Definition.CHART_TYPE.RAW)
                                        {
                                            //_stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), dtData.Rows[0][sKey].ToString(), new string[] { sValue }));
                                            _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), new string[] { sKey }));
                                        }
                                    }
                                    else
                                    {
                                        if (chartName != Definition.CHART_TYPE.XBAR && sKey.Contains("wafer"))
                                        {
                                            continue;
                                        }

                                        if (sKey.Equals(Definition.CHART_COLUMN.TIME) && dtData.Columns[sKey].DataType == typeof(DateTime))
                                        {
                                            //_stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), ((DateTime)dtData.Rows[0][sKey]).ToString(Definition.DATETIME_FORMAT_MS), new string[] { Definition.CHART_COLUMN.TIME }));
                                            _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), new string[] { Definition.CHART_COLUMN.TIME }));
                                        }
                                        else
                                        {
                                            //_stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), dtData.Rows[0][sKey].ToString(), new string[] { sValue }));
                                            _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(sValue), new string[] { sKey }));
                                        }
                                    }
                                }
                            }
                        }
                    }
                    llstChartSeries = null;
                }

                if (this._isNormalChart && chartName == Definition.CHART_TYPE.RAW)
                {
                    string sNormalType = "";
                    string sNormalOption = "";
                    string sNormalOptionValue = "";
                    string sOriginalValue = "";

                    if (dtData.Columns.Contains(Definition.CHART_COLUMN.NORMAL_TYPE_LIST))
                        sNormalType = dtData.Rows[0][Definition.CHART_COLUMN.NORMAL_TYPE_LIST].ToString();

                    if (dtData.Columns.Contains(Definition.CHART_COLUMN.NORMAL_OPTION_LIST))
                        sNormalOption = dtData.Rows[0][Definition.CHART_COLUMN.NORMAL_OPTION_LIST].ToString();

                    if (dtData.Columns.Contains(Definition.CHART_COLUMN.NORMAL_OPTION_VALUE_LIST))
                        sNormalOptionValue = dtData.Rows[0][Definition.CHART_COLUMN.NORMAL_OPTION_VALUE_LIST].ToString();

                    if (dtData.Columns.Contains(Definition.CHART_COLUMN.ORIGINAL_PARAM_VALUE_LIST))
                        sOriginalValue = dtData.Rows[0][Definition.CHART_COLUMN.ORIGINAL_PARAM_VALUE_LIST].ToString();

                    if (!string.IsNullOrEmpty(sNormalType) && !sNormalType.Equals("NULL"))
                    {
                        _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.NORMAL_TYPE_LIST), sNormalType, new string[] { mMHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.NORMAL_TYPE_LIST) }));
                        _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.NORMAL_OPTION_LIST), sNormalOption, new string[] { mMHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.NORMAL_OPTION_LIST) }));
                        _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.NORMAL_OPTION_VALUE_LIST), sNormalOptionValue, new string[] { mMHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.NORMAL_OPTION_VALUE_LIST) }));
                        _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.ORIGINAL_PARAM_VALUE_LIST), sOriginalValue, new string[] { mMHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.ORIGINAL_PARAM_VALUE_LIST) }));
                    }
                }


                if (!String.IsNullOrEmpty(_sOCAPComment))
                {
                    string strToolTipComment = _sOCAPComment;
                    if (strToolTipComment.Length > 100)
                    {
                        strToolTipComment = strToolTipComment.Substring(0, 100);
                    }
                    _stt.Add(new SeriesToolTipOneRowInfo(mMHandler.GetVariable(Definition.SpreadHeaderColKey.OOC_COMMENT), strToolTipComment, new string[] { mMHandler.GetVariable(Definition.SpreadHeaderColKey.OOC_COMMENT) }));
                }
            }
            catch(Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private void RefreshToggleOnOffInContextMenu(CalBaseChart baseChart, Series s, int valueIndex)
        {
            RemoveToggleOn(baseChart);
            RemoveToggleOff(baseChart);
            RemoveLinkTraceChart(baseChart);
            AddLinkTraceChart(baseChart);

            if (!IsToggleFlagNeeded(baseChart, s))
                return;

            string toggleInfo = GetToggleInformation(baseChart, s, valueIndex);

            if (toggleInfo == "Y")
            {
                AddToggleOn(baseChart);
            }
            else if (toggleInfo == "N")
            {
                AddToggleOff(baseChart);
            }
        }

        private string GetToggleInformation(CalBaseChart baseChart, int seqIndex)
        {
            DataRow[] dr = baseChart.dtDataSource.Select("$SEQ_INDEX$ = '" + seqIndex + "'");
            if (dr.Length > 0)
            {
                DataRow[] rawDr = baseChart.dtDataSource.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + dr[0][Definition.CHART_COLUMN.DTSOURCEID] + "'");

                switch (rawDr[0][Definition.CHART_COLUMN.TABLENAME].ToString())
                {
                    case Definition.TableName.USERNAME_DATA_SHORT:
                    //case Definition.TableName.USERNAME_TEMPDATA_SHORT:
                        return rawDr[0][Definition.COL_TOGGLE_YN].ToString();
                    default:
                        return string.Empty;
                }
            }
            else
            {
                return string.Empty;
            }
        }

        private string GetToggleInformation(CalBaseChart baseChart, Series s, int valueIndexOfSeries)
        {
            string seq_index = ((DataSet)s.DataSource).Tables[0].Rows[valueIndexOfSeries]["X"].ToString();

            return GetToggleInformation(baseChart, int.Parse(seq_index));
        }

        private void AddToggleOn(CalBaseChart baseChart)
        {
            MenuItem mi = new MenuItem("Toggle On");
            mi.Name = "Toggle On";
            mi.Click += new EventHandler(ToggleOn);
            baseChart.ContextMenu.MenuItems.Add(mi);
        }

        private void AddToggleOff(CalBaseChart baseChart)
        {
            MenuItem mi = new MenuItem("Toggle Off");
            mi.Name = "Toggle Off";
            mi.Click += new EventHandler(ToggleOff);
            baseChart.ContextMenu.MenuItems.Add(mi);
        }

        private void AddLinkTraceChart(CalBaseChart baseChart)
        {
            MenuItem mi = new MenuItem("Link Trace Data");
            mi.Name = "LINK_TRACE_DATA_FDC";
            mi.Click += new EventHandler(mi_Click);
            baseChart.ContextMenu.MenuItems.Add(mi);
        }

        void mi_Click(object sender, EventArgs e)
        {
            this.bbtnListChart_ButtonClick("LINK_TRACE_DATA_FDC");
        }

        private void RemoveToggleOn(CalBaseChart baseChart)
        {
            baseChart.ContextMenu.MenuItems.RemoveByKey("Toggle On");
        }

        private void RemoveToggleOff(CalBaseChart baseChart)
        {
            baseChart.ContextMenu.MenuItems.RemoveByKey("Toggle Off");
        }

        private void RemoveLinkTraceChart(CalBaseChart baseChart)
        {
            baseChart.ContextMenu.MenuItems.RemoveByKey("LINK_TRACE_DATA_FDC");
        }

        private void ToggleOn(System.Object sender, System.EventArgs e)
        {
            ChangeToggleValue("N");
        }

        private void ToggleOff(System.Object sender, System.EventArgs e)
        {
            ChangeToggleValue("Y");
        }

        private void ChangeToggleValue(string value)
        {
            string seq_index = ((DataSet)clickedSeries.DataSource).Tables[0].Rows[clickedIndex]["X"].ToString();

            DataRow[] drSelected = clickedChart.dtDataSource.Select(Definition.COL_SEQ_INDEX + " = '" + seq_index + "'");

            DataRow[] drOrignal = _dataManager.RawDataTableOriginal.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + drSelected[0][Definition.CHART_COLUMN.DTSOURCEID] + "'");

            if (drSelected.Length > 0)
            {
                string dtSourceID = drOrignal[0][Definition.CHART_COLUMN.DTSOURCEID].ToString();
                //DataRow[] rawDr = clickedChart.dtDataSource.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + dr[0][Definition.CHART_COLUMN.DTSOURCEID] + "'");

                switch (drOrignal[0][Definition.CHART_COLUMN.TABLENAME].ToString())
                {
                    case Definition.TableName.USERNAME_DATA_SHORT:
                        //case Definition.TableName.USERNAME_TEMPDATA_SHORT:                                                                    

                        DataRow[] rawDr = dtToggleInfo.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + drOrignal[0][Definition.CHART_COLUMN.DTSOURCEID] + "'");
                   
                        if(rawDr.Length > 0)
                        {
                            dtToggleInfo.Rows.Remove(rawDr[0]);
                        }
                        else
                        {
                            string orignalToggleValue = drOrignal[0][Definition.COL_TOGGLE_YN].ToString();
                            drOrignal[0][Definition.COL_TOGGLE_YN] = value;

                            dtToggleInfo.ImportRow(drOrignal[0]);

                            drOrignal[0][Definition.COL_TOGGLE_YN] = orignalToggleValue;  //after import to toggle table, restore toggle value to orinalal value in orignal table.
                        }

                        drSelected[0][Definition.COL_TOGGLE_YN] = value;

                        break;
                }

                UpdateToggleValuesOfCharts(dtSourceID, value);

                RefreshTogglePoint();
            }
        }

        private void UpdateToggleValuesOfCharts(string dtSourceId, string toggleYN)
        {
            for (int i = 0; i < this.pnlChart.Controls.Count; i++)
            {
                CalBaseChart baseChart = (CalBaseChart)this.pnlChart.Controls[i];
                DataRow[] dr = baseChart.dtDataSource.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + dtSourceId + "'");

                if(dr.Length > 0)
                {
                    foreach(DataRow row in dr)
                    {
                        row[Definition.COL_TOGGLE_YN] = toggleYN;
                    }
                }
            }
        }

        private void RefreshTogglePoint()
        {
            for (int i = 0; i < this.pnlChart.Controls.Count; i++)
            {
                CalBaseChart baseChart = (CalBaseChart)this.pnlChart.Controls[i];

                baseChart.SPCChart.PointCrossLine.PointHighLightOff();

                List<SeriesInfo> siList = new List<SeriesInfo>();
                List<List<int>> indexLists = new List<List<int>>();
                for (int j = 0; j < baseChart.SPCChart.Chart.Series.Count; j++)
                {
                    if (!IsToggleFlagNeeded(baseChart, baseChart.SPCChart.Chart.Series[j]))
                        continue;

                    SeriesInfo si = baseChart.SPCChart.GetSeriesInfo(baseChart.SPCChart.Chart.Series[j]);
                    siList.Add(si);
                    List<int> indexList = new List<int>();
                    indexLists.Add(indexList);
                    for (int k = 0; k < baseChart.SPCChart.Chart.Series[j].Count; k++)
                    {
                        string toggleInfo = this.GetToggleInformation(baseChart, baseChart.SPCChart.Chart.Series[j], k);
                        if (toggleInfo == "Y")
                        {
                            indexList.Add(k);
                        }
                    }
                }

                HighlightOnPoint(baseChart, siList, indexLists, Color.Gold);
            }
        }

        public void bbtnListChart_ButtonClick(string name)
        {
            try
            {
                if (ChartVariable == null || ChartVariable.dtParamData == null || ChartVariable.dtParamData.Rows.Count == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, $"Chart:{mChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");
                    return;
                }

                if (name.ToUpper() == Definition.ButtonKey.CALC)
                    this.ClickButtonCalc();
                else if (name.ToUpper() == Definition.ButtonKey.SELECT_CHART_TO_VIEW)
                    this.ClickButtonChartView();
                else if (name.ToUpper() == Definition.ButtonKey.DEFAULT_CHART)
                {
                    mllstChart.Clear();
                    mllstChart = GetDefaultChart();
                    this.InitializeChartSeriesVisibleType();
                    CommonPageUtilUsingThread.DeleteToggleOffData(ChartVariable.dtParamData);
                    CommonPageUtilUsingThread.DeleteToggleOffData(ChartVariable.dtParseRawData);
                    this.InitializeChart();
                    CalBaseChart baseChart = this.FindFirstChart();
                    SetPropertyModelInfomation(baseChart, null);
                    this.InvokeMoreInfomation(baseChart);
                }
                else if (name.ToUpper() == Definition.ButtonKey.CONFIGURATION)
                {
                    this.ClickButtonConfiguration();
                }
                else if (name.ToUpper() == Definition.ButtonKey.CHART_DATA)
                {
                    this.ClickButtonShowChartData();
                }                    
                else if (name.ToUpper() == Definition.ButtonKey.OCAP_VIEW || name.ToUpper() == Definition.ButtonKey.OCAP_MODIFY)
                {
                    if (iValueIndex == -1)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_CLICK_SERIES));
                        return;
                    }

                    string strRawid = GetOCAPRawID(this._dtOCAPData, iValueIndex);
                    string[] arr = strRawid.Split(';');
                    string sRawid = string.Empty;
                    for (int i = 0; i < arr.Length; i++)
                    {
                        if (string.IsNullOrEmpty(arr[i])) continue;
                        sRawid += arr[i] + ",";
                    }
                    if (sRawid.EndsWith(",")) sRawid = sRawid.Substring(0, sRawid.Length - 1);

                    if (string.IsNullOrEmpty(sRawid))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, $"Chart:{mChartVariable.MODEL_CONFIG_RAWID} {MSGHandler.GetMessage("INFORMATION_NODATA")}");
                        return;
                    }

                    BISTel.eSPC.Page.OCAP.OCAPDetailsPopup popupOCAP = new BISTel.eSPC.Page.OCAP.OCAPDetailsPopup();
                    popupOCAP.BSHOWVIEWCHARTBUTTON = false;
                    popupOCAP.ChartVariable = (ChartInterface)ChartVariable.Clone();
                    popupOCAP.ChartVariable.CHART_PARENT_MODE = CHART_PARENT_MODE.OCAP;
                    popupOCAP.ChartVariable.OPERATION_ID = this._dtOCAPData.Columns.Contains(Definition.COL_OPERATION_ID) ? this._dtOCAPData.Columns[Definition.COL_OPERATION_ID].ToString() : string.Empty;
                    popupOCAP.ChartVariable.PRODUCT_ID = this._dtOCAPData.Columns.Contains(Definition.COL_PRODUCT_ID) ? this._dtOCAPData.Columns[Definition.COL_PRODUCT_ID].ToString() : string.Empty;
                    popupOCAP.ChartVariable.llstInfoCondition = CommonPageUtilUsingThread.GetOCAPParameter(_dataManager.ParsingRawDataTable, iValueIndex);
                    popupOCAP.ChartVariable.OCAPRawID = sRawid;
                    if (name.ToUpper() == Definition.ButtonKey.OCAP_VIEW)
                        popupOCAP.PopUpType = enum_PopupType.View;
                    // JIRA SPC-613 [GF] Annotation cannot key in comment. - 2011.10.04 by ANDREW KO
                    // No.25 Item on GF Communication Sheet-20110612 V1.21 - 2011.10.04 by ANDREW KO
                    else
                        popupOCAP.PopUpType = enum_PopupType.Modify;
                    popupOCAP.SessionData = this.sessionData;
                    popupOCAP.URL = this.URL;
                    popupOCAP.InitializePopup();

                    if (popupOCAP.DialogResult != DialogResult.Cancel)
                    {
                        popupOCAP.ShowDialog(this);

                        if (popupOCAP.DialogResult == DialogResult.OK)
                        {
                            popupOCAP.Dispose();
                        }

                        if (this.llstTmpOcapComment != null && this.llstTmpOcapComment.Count > 0)
                        {
                            byte[] baData = llstTmpOcapComment.GetSerialData();
                            _dsOcapComment = _wsSPC.GetOCAPCommentList_New(baData);
                            if (_dsOcapComment != null)
                                ChartVariable.dtOCAP = _dsOcapComment.Tables[0];
                        }
                    }

                    if (this.llstTmpOcapComment != null && this.llstTmpOcapComment.Count > 0)
                    {
                        byte[] baData = llstTmpOcapComment.GetSerialData();
                        _dsOcapComment = _wsSPC.GetOCAPCommentList_New(baData);
                        if (_dsOcapComment != null)
                            ChartVariable.dtOCAP = _dsOcapComment.Tables[0];
                    }
                }
                else if (name.ToUpper() == Definition.ButtonKey.ANALYSIS_CHART)
                {

                    string _sOperationID = this._dtOCAPData.Columns.Contains(Definition.COL_OPERATION_ID) ? this._dtOCAPData.Columns[Definition.COL_OPERATION_ID].ToString() : string.Empty;
                    string _sMetOperationID = string.Empty;
                    string _sParamItem = this._dtOCAPData.Columns.Contains(Definition.CHART_COLUMN.PARAM_ALIAS) ? this._dtOCAPData.Columns[Definition.CHART_COLUMN.PARAM_ALIAS].ToString() : string.Empty;

                    if (this.mParamTypeCd.Equals("MET"))
                        _sMetOperationID = this._dtOCAPData.Columns.Contains(Definition.CHART_COLUMN.MEASURE_OPERATION_ID) ? this._dtOCAPData.Columns[Definition.CHART_COLUMN.MEASURE_OPERATION_ID].ToString() : string.Empty;
                    else
                        _sMetOperationID = _sOperationID;


                    LinkedList lk = new LinkedList();
                    lk.Add(Definition.DynamicCondition_Search_key.SITE, CommonPageUtil.AddArrayList(this.mSite));
                    lk.Add(Definition.DynamicCondition_Search_key.FAB, CommonPageUtil.AddArrayList(this.mFab));
                    lk.Add(Definition.DynamicCondition_Search_key.LINE, CommonPageUtil.AddArrayList(this.mLineRawID + ";" + this.mLine));
                    lk.Add(Definition.DynamicCondition_Search_key.AREA, CommonPageUtil.AddArrayList(this.mAreaRawID + ";" + this.mArea));
                    lk.Add(Definition.DynamicCondition_Search_key.PARAM_TYPE, CommonPageUtil.AddArrayList(this.mParamTypeCd));

                    if (!string.IsNullOrEmpty(ChartVariable.EQP_MODEL))
                        lk.Add(Definition.DynamicCondition_Search_key.EQPMODEL, CommonPageUtil.AddArrayList(ChartVariable.EQP_MODEL));
                    lk.Add(Definition.DynamicCondition_Search_key.OPERATION, CommonPageUtil.AddArrayList(_sMetOperationID));
                    lk.Add(Definition.DynamicCondition_Search_key.PARAM, CommonPageUtil.AddArrayList(_sParamItem));
                    lk.Add(Definition.DynamicCondition_Search_key.SUBDATA, CommonPageUtil.AddArrayList("MEAN" + ";" + "AVG"));
                    lk.Add(Definition.DynamicCondition_Search_key.SORTING_KEY, CommonPageUtil.AddArrayList("EQP_ID" + ";" + "MACHINE"));
                    lk.Add(Definition.DynamicCondition_Search_key.TARGET_TYPE, CommonPageUtil.AddArrayList("PROC;PROC"));
                    lk.Add(Definition.DynamicCondition_Search_key.TARGET, CommonPageUtil.AddArrayList(_sOperationID));
                    lk.Add(Definition.DynamicCondition_Search_key.CHART_LIST, CommonPageUtil.AddArrayList("RUN" + ";" + "RUN Chart"));
                    lk.Add(Definition.DynamicCondition_Search_key.DATETIME_PERIOD, CommonPageUtil.AddArrayList("CUSTOM"));
                    lk.Add(Definition.DynamicCondition_Search_key.DATETIME_FROM, CommonPageUtil.AddArrayList(ChartVariable.dateTimeStart.ToString(Definition.DATETIME_FORMAT_MS)));
                    lk.Add(Definition.DynamicCondition_Search_key.DATETIME_TO, CommonPageUtil.AddArrayList(ChartVariable.dateTimeEnd.ToString(Definition.DATETIME_FORMAT_MS)));

                    base.SubmitPage("DLLS/eSPC/BISTel.eSPC.Page.dll", "BISTel.eSPC.Page.Analysis.SPCAnalysisUC", "Analysis", "Analysis", false, lk);
                }
                else if (name.ToUpper() == Definition.ButtonKey.CUSTOM_CONTEXT)
                {
                    if (ChartVariable.MAIN_YN != "Y")
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_MAIN", null, null);
                        return;
                    }
                    if (this.strucContextinfo == null)
                        this.strucContextinfo = new SPCStruct.ChartContextInfo();

                    this.strucContextinfo.AREA = this.ChartVariable.AREA;
                    this.strucContextinfo.LINE = this.ChartVariable.LINE;
                    this.strucContextinfo.MODEL_CONFIG_RAWID = this.ChartVariable.MODEL_CONFIG_RAWID;
                    this.strucContextinfo.MAIN_YN = this.ChartVariable.MAIN_YN;
                    this.strucContextinfo.SPC_MODEL_NAME = this.ChartVariable.SPC_MODEL;
                    this.strucContextinfo.PARAM_ALIAS = this.ChartVariable.PARAM_ALIAS;
                    this.strucContextinfo.SPCModelType = SPCMODEL_TYPE.SPC_CHART;

                    DataSet _ds = GetDSContextCall();
                    if (!DataUtil.IsNullOrEmptyDataSet(_ds))
                        this.strucContextinfo.DTModelContext = _ds.Tables[0];

                    if (!DataUtil.IsNullOrEmptyDataTable(this.mDTCustomContext))
                    {
                        this.strucContextinfo.llstCustomContext = new LinkedList();
                        foreach (DataRow dr in this.mDTCustomContext.Rows)
                            this.strucContextinfo.llstCustomContext.Add(dr[Definition.DynamicCondition_Condition_key.VALUEDATA], dr[Definition.DynamicCondition_Condition_key.DISPLAYDATA]);
                    }

                    if (!DataUtil.IsNullOrEmptyDataTable(this.mDTContext))
                    {
                        this.strucContextinfo.llstContext = new LinkedList();
                        foreach (DataRow dr in this.mDTContext.Rows)
                            this.strucContextinfo.llstContext.Add(dr[Definition.DynamicCondition_Condition_key.VALUEDATA], dr[Definition.DynamicCondition_Condition_key.DISPLAYDATA]);
                    }

                    SPCChartConditionPopup _chartConditionPop = new SPCChartConditionPopup();
                    _chartConditionPop.CONTEXT_INFO = strucContextinfo;
                    _chartConditionPop.InitializePopup();
                    _chartConditionPop.ShowDialog();
                    DialogResult dResult = _chartConditionPop.ButtonResult;
                    if (dResult == DialogResult.OK)
                    {
                        this.strucContextinfo = _chartConditionPop.CONTEXT_INFO;
                        this.mDTContext = PROC_CreateDTContext(this.strucContextinfo.llstContext);
                        this.mDTCustomContext = PROC_CreateDTContext(this.strucContextinfo.llstCustomContext);
                        this.PROC_DataBinding();
                    }
                }
                else if (name.ToUpper() == "SPC_FIND_ANNOTATION")
                {
                    this.FindAnnotationOCAP();
                }
                else if (name.ToUpper() == "SAVE")
                {
                    this.SaveToggleInformation();
                }
                else if (name.ToUpper() == "SPC_SHOW_EXCLUDED")
                {
                    this.ChangeToggleVisible();
                }
                else if (name.ToUpper() == "FILTER")
                {
                    this.Filter();
                }
                else if (name.ToUpper() == "LINK_TRACE_DATA_FDC")
                {
                    if (iValueIndex == -1)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_SERIES", null, null);
                        return;
                    }

                    if (this._dtOCAPData != null && this._dtOCAPData.Rows.Count > 0)
                    {
                        if (this.ParamTypeCD != "TRS")
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_TRACE_SUM_DATA", null, null);
                            return;
                        }

                        string strTraceEQP = "";
                        string strTraceModule = "";
                        string strTraceDCP = "";
                        string strTraceLot = "";
                        string strTraceRecipe = "";
                        DateTime dtEventTime = new DateTime();
                        string strTraceSubStrateID = "";
                        string strParamAlias = "";
                        if (_dtOCAPData.Columns.Contains(Definition.CHART_COLUMN.EQP_ID))
                        {
                            strTraceEQP = this._dtOCAPData.Rows[0][Definition.CHART_COLUMN.EQP_ID].ToString();
                            if (!string.IsNullOrEmpty(strTraceEQP))
                            {
                                string[] strArrTraceEQP = strTraceEQP.Split(';');
                                strTraceEQP = strArrTraceEQP[0];
                            }
                        }

                        if (_dtOCAPData.Columns.Contains(Definition.CHART_COLUMN.MODULE_ID))
                        {
                            strTraceModule = this._dtOCAPData.Rows[0][Definition.CHART_COLUMN.MODULE_ID].ToString();
                            if (!string.IsNullOrEmpty(strTraceModule))
                            {
                                string[] strArrTraceModule = strTraceModule.Split(';');
                                strTraceModule = strArrTraceModule[0];
                            }
                        }

                        if (_dtOCAPData.Columns.Contains("DCP_ID"))
                        {
                            strTraceDCP = this._dtOCAPData.Rows[0]["DCP_ID"].ToString();
                            if (!string.IsNullOrEmpty(strTraceDCP))
                            {
                                string[] strArrTraceDCP = strTraceDCP.Split(';');
                                strTraceDCP = strArrTraceDCP[0];
                            }
                        }

                        if (_dtOCAPData.Columns.Contains(Definition.CHART_COLUMN.LOT_ID))
                        {
                            strTraceLot = this._dtOCAPData.Rows[0][Definition.CHART_COLUMN.LOT_ID].ToString();
                            if (!string.IsNullOrEmpty(strTraceLot))
                            {
                                string[] strArrTraceLot = strTraceLot.Split(';');
                                strTraceLot = strArrTraceLot[0];
                            }
                        }

                        if (_dtOCAPData.Columns.Contains(Definition.CHART_COLUMN.RECIPE_ID))
                        {
                            strTraceRecipe = this._dtOCAPData.Rows[0][Definition.CHART_COLUMN.RECIPE_ID].ToString();
                            if (!string.IsNullOrEmpty(strTraceRecipe))
                            {
                                string[] strArrTracerecipe = strTraceRecipe.Split(';');
                                strTraceRecipe = strArrTracerecipe[0];
                            }
                        }

                        if (_dtOCAPData.Columns.Contains(Definition.CHART_COLUMN.TIME))
                        {
                            if (this._dtOCAPData.Columns[Definition.CHART_COLUMN.TIME].DataType == typeof(DateTime))
                            {
                                dtEventTime = (DateTime)this._dtOCAPData.Rows[0][Definition.CHART_COLUMN.TIME];
                            }
                            else
                            { 
                                string strTempEventTime = this._dtOCAPData.Rows[0][Definition.CHART_COLUMN.TIME].ToString();
                                if (!string.IsNullOrEmpty(strTempEventTime))
                                {
                                    string[] strArrTraceEventTime = strTempEventTime.Split(';');
                                    strTempEventTime = strArrTraceEventTime[0];
                                    if (!string.IsNullOrEmpty(strTempEventTime))
                                    {
                                        dtEventTime = DateTime.Parse(strTempEventTime);
                                    }
                                }
                            }
                        }

                        if (_dtOCAPData.Columns.Contains(Definition.CHART_COLUMN.SUBSTRATE_ID))
                        {
                            string strTempSubStrateID = this._dtOCAPData.Rows[0][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();
                            if (!string.IsNullOrEmpty(strTempSubStrateID))
                            {
                                string[] strArrTraceSubStrateID = strTempSubStrateID.Split(';');
                                bool isMultiSubStrate = false;

                                if (strArrTraceSubStrateID.Length > 1)
                                {
                                    for (int idxTraceSubStrate = 1; idxTraceSubStrate < strArrTraceSubStrateID.Length; idxTraceSubStrate++)
                                    {
                                        if (!string.IsNullOrEmpty(strArrTraceSubStrateID[idxTraceSubStrate]))
                                        {
                                            if (strArrTraceSubStrateID[0] != strArrTraceSubStrateID[idxTraceSubStrate])
                                            {
                                                strTraceSubStrateID = "";
                                                isMultiSubStrate = true;
                                                break;
                                            }
                                        }
                                    }
                                }

                                if (!isMultiSubStrate)
                                {
                                    strTraceSubStrateID = strArrTraceSubStrateID[0];
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(strTraceEQP))
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[]{"EQP ID"}, null);
                            return;
                        }

                        if (string.IsNullOrEmpty(strTraceModule))
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[]{"Module ID"}, null);
                            return;
                        }

                        if (string.IsNullOrEmpty(strTraceDCP))
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[]{"DCP ID"}, null);
                            return;
                        }

                        if (string.IsNullOrEmpty(strTraceLot))
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[]{"LOT ID"}, null);
                            return;
                        }

                        if (string.IsNullOrEmpty(strTraceRecipe))
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[]{"Recipe ID"}, null);
                            return;
                        }

                        LinkedList llstGetParamAlias = new LinkedList();
                        llstGetParamAlias.Add(Definition.CONDITION_KEY_EQP_MODULE_ID, strTraceModule);
                        llstGetParamAlias.Add(Definition.CONDITION_KEY_EQP_DCP_ID, strTraceDCP);
                        llstGetParamAlias.Add(Definition.CONDITION_KEY_SUM_PARAM_ALIAS, ChartVariable.PARAM_ALIAS);
                        strParamAlias = this._wsSPC.GetParamAlias(llstGetParamAlias.GetSerialData());

                        LinkedList llstTraceCondition = new LinkedList();
                        llstTraceCondition.Add("MESSAGE_TYPE", "SHOW_CHART_FORM_CONTEXT");
                        llstTraceCondition.Add("EQP_ID", strTraceEQP);
                        llstTraceCondition.Add("MODULE_ID", strTraceModule);
                        llstTraceCondition.Add("DCP_ID", strTraceDCP);
                        llstTraceCondition.Add("LOT_ID", strTraceLot);
                        llstTraceCondition.Add("RECIPE_ID", strTraceRecipe);
                        if (!string.IsNullOrEmpty(strTraceSubStrateID))
                        {
                            llstTraceCondition.Add("SUBSTRATE_ID", strTraceSubStrateID);
                        }
                        llstTraceCondition.Add("EVENT_DTTS", dtEventTime);
                        llstTraceCondition.Add("PARAM_ALIAS", strParamAlias);

                        if (this.linkTraceDataViewEvent != null)
                        {
                            linkTraceDataViewEvent(this, null, llstTraceCondition);
                        }
                        else
                        {
                            this.SendMessage("TRACE_DATA", true, llstTraceCondition, 0);
                        }
                    }
                    else
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_CLICK_SERIES));
                        return;
                    }
                }
                //added end

            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
        }

        void SPCChart_ActiveDynamicCondition(object sender, BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition.ActiveDCEventArgs csea)
        {
            //throw new NotImplementedException();
        }



        public void bTitPanelInformation_MinimizedPanel(object sender, System.EventArgs e)
        {
            //this.bplInformation.Width = 40;
            //this.bplInformation.Controls[0].Dock = DockStyle.Fill;
            //BTitlePanel bTitlePanel = this.bplInformation.Controls[0] as BTitlePanel;
            //bTitlePanel.Dock = DockStyle.Fill;
        }

        public void bTitPanelInformation_MaximizedPanel(object sender, System.EventArgs e)
        {
            //this.bplInformation.Width = 300;
            //this.bplInformation.Controls[0].Dock = DockStyle.Fill;
            //BTitlePanel bTitlePanel = this.bplInformation.Controls[0] as BTitlePanel;
            //bTitlePanel.Dock = DockStyle.Fill;
        }

        private void FindAnnotationOCAP()
        {
            try
            {
                if (IsToggleInformationChanged())
                {
                    if (DialogResult.Yes !=
                        MSGHandler.DialogQuestionResult("SPC_INFO_NOT_SAVE_TOGGLE_INFO", new string[] { "" }, MessageBoxButtons.YesNo))
                        return;
                }

                //base.MsgShow("Finding Annotated OCAP Data");
                EESProgressBar.ShowProgress(this, "Finding the annotated OCAP Data", false);

                bool isExistAnnotatedOCAP = false;                
                CalBaseChart baseChart = null;
                SortedList lnkOCAPData = new SortedList();
                string sOCAPRAWID = "";
                Series sOCAPSeries = null;

                for (int i = 0; i < this.pnlChart.Controls.Count; i++)
                {
                    sOCAPRAWID = "";
                    lnkOCAPData.Clear();
                    baseChart = (CalBaseChart)this.pnlChart.Controls[i];

                    baseChart.SPCChart.PointCrossLine.PointHighLightOff();

                    if (baseChart.SPCChart.Chart.Series.Count > 0)
                    {
                        for (int n = 0; n < baseChart.SPCChart.Chart.Series.Count; n++)
                        {
                            if (baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.AVG ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.RAW ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.STDDEV ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.RANGE ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.MA ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.MR ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.MSD)
                            {
                                sOCAPSeries = baseChart.SPCChart.Chart.Series[n];
                            }
                        }
                    }

                    bool bRawOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.RAW_OCAP_LIST);
                    bool bMeanOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MEAN_OCAP_LIST);
                    bool bStdOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.STDDEV_OCAP_LIST);
                    bool bRangeOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.RANGE_OCAP_LIST);
                    bool bMaOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MA_OCAP_LIST);
                    bool bMsOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MSD_OCAP_LIST);
                    bool bMrOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MR_OCAP_LIST);
                    bool bEwmaMeanOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST);
                    bool bEwmaStdOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST);
                    bool bEwmaRangeOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST);


                    for (int j = 0; j < baseChart.dtDataSource.Rows.Count; j++)
                    {
                        string sTempOcapRawID = string.Empty;

                        switch (baseChart.Name)
                        {
                            case Definition.CHART_TYPE.RAW:
                                if (bRawOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    if (baseChart.dtDataSource.Columns.Contains(CommonChart.COLUMN_NAME_SEQ_INDEX) && !String.IsNullOrEmpty(baseChart.dtDataSource.Rows[j][CommonChart.COLUMN_NAME_SEQ_INDEX].ToString()))
                                                    {
                                                        if (j.ToString() != baseChart.dtDataSource.Rows[j][CommonChart.COLUMN_NAME_SEQ_INDEX].ToString())
                                                        {
                                                            lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                        }
                                                        else
                                                        {
                                                            lnkOCAPData.Add(sArrTemp[l], baseChart.dtDataSource.Rows[j][CommonChart.COLUMN_NAME_SEQ_INDEX].ToString());
                                                        }
                                                    }
                                                    else
                                                    {
                                                        lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                    }

                                                }
                                                else
                                                {
                                                    if (baseChart.dtDataSource.Columns.Contains(CommonChart.COLUMN_NAME_SEQ_INDEX) && !String.IsNullOrEmpty(baseChart.dtDataSource.Rows[j][CommonChart.COLUMN_NAME_SEQ_INDEX].ToString()))
                                                    {
                                                        if (j.ToString() != baseChart.dtDataSource.Rows[j][CommonChart.COLUMN_NAME_SEQ_INDEX].ToString())
                                                        {
                                                            lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                        }
                                                        else
                                                        {
                                                            lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.DTSOURCEID].ToString();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                    }

                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }

                                break;

                            case Definition.CHART_TYPE.XBAR:
                                if (bMeanOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MEAN_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MEAN_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                }
                                                else
                                                {
                                                    lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;

                            case Definition.CHART_TYPE.STDDEV:
                                if (bStdOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.STDDEV_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.STDDEV_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                }
                                                else
                                                {
                                                    lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;

                            case Definition.CHART_TYPE.RANGE:
                                if (bRangeOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.RANGE_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.RANGE_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                }
                                                else
                                                {
                                                    lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;

                            case Definition.CHART_TYPE.MA:
                                if (bMaOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MA_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MA_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                }
                                                else
                                                {
                                                    lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;

                            case Definition.CHART_TYPE.MSD:
                                if (bMsOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MSD_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MSD_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                }
                                                else
                                                {
                                                    lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;

                            case Definition.CHART_TYPE.MR:
                                if (bMrOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MR_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MR_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                }
                                                else
                                                {
                                                    lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;

                            case Definition.CHART_TYPE.EWMA_MEAN:
                                if (bEwmaMeanOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                }
                                                else
                                                {
                                                    lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;

                            case Definition.CHART_TYPE.EWMA_RANGE:
                                if (bEwmaRangeOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                }
                                                else
                                                {
                                                    lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;

                            case Definition.CHART_TYPE.EWMA_STDDEV:
                                if (bEwmaStdOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }

                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0)
                                            {
                                                if (!lnkOCAPData.Contains(sArrTemp[l]))
                                                {
                                                    lnkOCAPData.Add(sArrTemp[l], j.ToString());
                                                }
                                                else
                                                {
                                                    lnkOCAPData[sArrTemp[l]] = lnkOCAPData[sArrTemp[l]].ToString() + "," + j.ToString();
                                                }
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                        }
                    }

                    if (lnkOCAPData.Count > 0)
                    {
                        this.mllstChartSearchData.Clear();
                        if (this.mStartTime.Length == 0)
                            this.mStartTime = CommonPageUtil.StartDate(this.mChartVariable.dateTimeStart.ToString(Definition.DATETIME_FORMAT));

                        if (this.mEndTime.Length == 0)
                            this.mEndTime = CommonPageUtil.EndDate(this.mChartVariable.dateTimeEnd.ToString(Definition.DATETIME_FORMAT));


                        this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.START_DTTS, this.mStartTime);
                        this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.END_DTTS, this.mEndTime);
                        this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID, mChartVariable.MODEL_CONFIG_RAWID);
                        this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.OCAP_RAWID, lnkOCAPData);
                        DataSet dsTemp = _wsSPC.FindAnnotationOCAP(mllstChartSearchData.GetSerialData());

                        if (dsTemp != null && dsTemp.Tables != null && dsTemp.Tables[0].Rows.Count > 0)
                        {
                            isExistAnnotatedOCAP = true;
                            ArrayList arrAnnotationIdx = new ArrayList();
                            List<int> lsAnnotationIdxTemp = new List<int>();
                            List<List<int>> lsAnnotationIdx = new List<List<int>>();
                            for (int m = 0; m < dsTemp.Tables[0].Rows.Count; m++)
                            {
                                if (lnkOCAPData.Contains(dsTemp.Tables[0].Rows[m][0].ToString()))
                                {
                                    string stridxTemp = lnkOCAPData[dsTemp.Tables[0].Rows[m][0].ToString()].ToString();
                                    string[] strArridxTemp = stridxTemp.Split(',');
                                    for (int k = 0; k < strArridxTemp.Length; k++)
                                    {
                                        int idxTemp = Convert.ToInt32(strArridxTemp[k]);
                                        if (!arrAnnotationIdx.Contains(idxTemp))
                                        {
                                            arrAnnotationIdx.Add(idxTemp);
                                            lsAnnotationIdxTemp.Add(idxTemp);
                                        }
                                    }
                                    stridxTemp = null;
                                    strArridxTemp = null;
                                }
                            }

                            Annotation ann = null;

                            for (int idxtool = 0; idxtool < baseChart.SPCChart.Chart.Tools.Count; idxtool++)
                            {
                                if (baseChart.SPCChart.Chart.Tools[idxtool].GetType() == typeof(Steema.TeeChart.Tools.Annotation))
                                {
                                    ann = (Annotation)baseChart.SPCChart.Chart.Tools[idxtool];
                                }
                            }

                            if (ann != null)
                            {
                                ann.Active = false;
                            }

                            arrAnnotationIdx = null;
                            SeriesInfo si = baseChart.SPCChart.GetSeriesInfo(sOCAPSeries);
                            List<SeriesInfo> lsSeries = new List<SeriesInfo>();
                            lsSeries.Add(si);

                            lsAnnotationIdx.Add(lsAnnotationIdxTemp);

                            baseChart.SPCChart.PointCrossLine.PointHighLightOn(lsSeries, lsAnnotationIdx);
                            baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].SeriesColor = Color.Green;
                            
                            ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).LinePen.Visible = false;

                            //common lib 변경으로 인한 code 변경
                            //((Points)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.HorizSize = 4;
                            //((Points)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.VertSize = 4;

                            ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.HorizSize = 4;
                            ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.VertSize = 4;
                            ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.InflateMargins = true;

                            if (ann != null)
                            {
                                ann.Active = true;
                            }
                            //end

                            //baseChart.SPCChart.Chart.Axes.Bottom.Labels.Style = Steema.TeeChart.AxisLabelStyle.Text;// = BTeeChart.XAxisLabelType.t;
                            //baseChart.SPCChart.Chart.Axes.Bottom.Labels.ValueFormat = "yy-MM-dd";
                            //baseChart.SPCChart.ChangeXLabelColumn("TIME2");
                            //baseChart.SPCChart.Chart.Axes.Bottom.Increment = Steema.TeeChart.Utils.DateTimeStep[(int)Steema.TeeChart.DateTimeSteps.OneDay];
                            //baseChart.SPCChart.Refresh();

                        }
                    }
                }
                if (!isExistAnnotatedOCAP)
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_NO_ANNOTATE_OCAP", null, null);
                }
            }
            catch(Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                EESProgressBar.CloseProgress(this);
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
            }
        }

        private void FindSelectedOCAP()
        {
            try
            {
                //base.MsgShow("FIND Selected OCAP DATA");
                //EESProgressBar.ShowProgress(this, "Finding the selected OCAP data", false);

                CalBaseChart baseChart = null;
                ArrayList arrIdxOCAP = new ArrayList();
                string sOCAPRAWID = "";
                Series sOCAPSeries = null;
                ArrayList arrsOCAPSeries = new ArrayList();
                for (int i = 0; i < this.pnlChart.Controls.Count; i++)
                {
                    sOCAPRAWID = "";
                    arrsOCAPSeries.Clear();
                    arrIdxOCAP.Clear();
                    baseChart = (CalBaseChart)this.pnlChart.Controls[i];
                    baseChart.SPCChart.PointCrossLine.PointHighLightOff();
                    if (baseChart.SPCChart.Chart.Series.Count > 0)
                    {
                        for (int n = 0; n < baseChart.SPCChart.Chart.Series.Count; n++)
                        {
                            if (baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.AVG ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.RAW ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.STDDEV ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.RANGE ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.MA ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.MR ||
                                baseChart.SPCChart.Chart.Series[n].Title == Definition.CHART_COLUMN.MSD)
                            {
                                sOCAPSeries = baseChart.SPCChart.Chart.Series[n];
                            }
                            if (this.mParamTypeCd == "MET" && baseChart.Name == "RAW")
                            {
                                if (baseChart.lstRawColumn.Count > 0)
                                {
                                    if (baseChart.lstRawColumn.Contains(baseChart.SPCChart.Chart.Series[n].Title))
                                    {
                                        arrsOCAPSeries.Add(baseChart.SPCChart.Chart.Series[n]);
                                    }
                                }
                            }
                        }
                    }
                    bool bRawOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.RAW_OCAP_LIST);
                    bool bMeanOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MEAN_OCAP_LIST);
                    bool bStdOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.STDDEV_OCAP_LIST);
                    bool bRangeOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.RANGE_OCAP_LIST);
                    bool bMaOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MA_OCAP_LIST);
                    bool bMsOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MSD_OCAP_LIST);
                    bool bMrOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MR_OCAP_LIST);
                    bool bEwmaMeanOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST);
                    bool bEwmaStdOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST);
                    bool bEwmaRangeOcap = baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST);

                    for (int j = 0; j < baseChart.dtDataSource.Rows.Count; j++)
                    {
                        string sTempOcapRawID;
                        switch (baseChart.Name)
                        {
                            case Definition.CHART_TYPE.RAW:
                                if (bRawOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string strParamList = "";
                                        string[] strArrParamList = null;
                                        if (baseChart.dtDataSource.Columns.Contains("PARAM_LIST"))
                                        {
                                            strParamList = baseChart.dtDataSource.Rows[j]["PARAM_LIST"].ToString();
                                        }
                                        if (!string.IsNullOrEmpty(strParamList))
                                        {
                                            strArrParamList = strParamList.Split(';');
                                        }
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString().Split(';');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k]))
                                                continue;
                                            string[] arrTemp = arr[k].Split('^');
                                            for (int t = 0; t < arrTemp.Length; t++)
                                            {
                                                if (string.IsNullOrEmpty(arrTemp[t]))
                                                    continue;
                                                sRawid += "," + arrTemp[t];
                                                if (arrTemp[t] == this.mChartVariable.OCAPRawID)
                                                {
                                                    if (!string.IsNullOrEmpty(strParamList) && strArrParamList != null)
                                                    {
                                                        if (strArrParamList.Length >= k)
                                                        {
                                                            if (arrsOCAPSeries.Count > 0)
                                                            {
                                                                for (int idxt = arrsOCAPSeries.Count - 1; idxt >= 0; idxt--)
                                                                {
                                                                    if (((Series)arrsOCAPSeries[idxt]).Title != strArrParamList[k])
                                                                    {
                                                                        arrsOCAPSeries.RemoveAt(idxt);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }

                                break;
                            case Definition.CHART_TYPE.XBAR:
                                if (bMeanOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MEAN_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MEAN_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                            case Definition.CHART_TYPE.STDDEV:
                                if (bStdOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.STDDEV_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.STDDEV_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                            case Definition.CHART_TYPE.RANGE:
                                if (bRangeOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.RANGE_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.RANGE_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                            case Definition.CHART_TYPE.MA:
                                if (bMaOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MA_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MA_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                            case Definition.CHART_TYPE.MSD:
                                if (bMsOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MSD_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MSD_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                            case Definition.CHART_TYPE.MR:
                                if (bMrOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MR_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.MR_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                            case Definition.CHART_TYPE.EWMA_MEAN:
                                if (bEwmaMeanOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                            case Definition.CHART_TYPE.EWMA_RANGE:
                                if (bEwmaRangeOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                            case Definition.CHART_TYPE.EWMA_STDDEV:
                                if (bEwmaStdOcap)
                                {
                                    sTempOcapRawID = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST].ToString().Replace(";", "").Replace(",", "").Replace("^", "").TrimEnd();
                                    if (!string.IsNullOrEmpty(sTempOcapRawID))
                                    {
                                        sTempOcapRawID = null;
                                        string[] arr = baseChart.dtDataSource.Rows[j][Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST].ToString().Split('^');
                                        string sRawid = string.Empty;
                                        for (int k = 0; k < arr.Length; k++)
                                        {
                                            if (string.IsNullOrEmpty(arr[k])) continue;
                                            sRawid += "," + arr[k];
                                        }
                                        sOCAPRAWID += sRawid;
                                        string[] sArrTemp = sRawid.Split(',');
                                        for (int l = 0; l < sArrTemp.Length; l++)
                                        {
                                            if (sArrTemp[l].Length > 0 && sArrTemp[l] == this.mChartVariable.OCAPRawID)
                                            {
                                                if (!arrIdxOCAP.Contains(j))
                                                    arrIdxOCAP.Add(j);
                                            }
                                        }
                                        sArrTemp = null;
                                    }
                                }
                                break;
                        }
                    }
                    if (arrIdxOCAP.Count > 0)
                    {
                        List<int> lsAnnotationIdxTemp = new List<int>();
                        List<List<int>> lsAnnotationIdx = new List<List<int>>();
                        for (int m = 0; m < arrIdxOCAP.Count; m++)
                        {
                            int idxTemp = Convert.ToInt32(arrIdxOCAP[m].ToString());
                            lsAnnotationIdxTemp.Add(idxTemp);
                        }
                        SeriesInfo si = null;
                        if (sOCAPSeries != null)
                        {
                            si = baseChart.SPCChart.GetSeriesInfo(sOCAPSeries);
                        }

                        List<SeriesInfo> lsSeries = new List<SeriesInfo>();
                        if (si != null)
                        {
                            lsSeries.Add(si);
                        }
                        if (lsSeries.Count == 0 && arrsOCAPSeries.Count > 0)
                        {
                            lsSeries.Add(baseChart.SPCChart.GetSeriesInfo((Series)arrsOCAPSeries[0]));
                            if (((DataSet)(((Series)arrsOCAPSeries[0]).DataSource)).Tables[0].Columns.Contains("X") && lsAnnotationIdxTemp.Count > 0)
                            {
                                for (int idxDs = 0; idxDs < ((DataSet)(((Series)arrsOCAPSeries[0]).DataSource)).Tables[0].Rows.Count; idxDs++)
                                {
                                    if (((DataSet)(((Series)arrsOCAPSeries[0]).DataSource)).Tables[0].Rows[idxDs]["X"].ToString() == lsAnnotationIdxTemp[0].ToString())
                                    {
                                        lsAnnotationIdxTemp[0] = idxDs;
                                    }
                                }
                            }
                        }
                        if (lsSeries.Count > 0)
                        {
                            lsAnnotationIdx.Add(lsAnnotationIdxTemp);
                            baseChart.SPCChart.PointCrossLine.PointHighLightOn(lsSeries, lsAnnotationIdx);
                            baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].SeriesColor = Color.Yellow;
                            ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).LinePen.Visible = false;
                            ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.HorizSize = 4;
                            ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.VertSize = 4;
                            ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.InflateMargins = true;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                //EESProgressBar.CloseProgress(this);
            }
            finally
            {
                //EESProgressBar.CloseProgress(this);
            }
        }

        public void ProgressBarClose()
        {
            EESProgressBar.CloseProgress(this);
        }

        private void SaveToggleInformation()
        {
            if (!IsToggleInformationChanged())
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_NO_SAVE_DATA", null, null);
                return;
            }

            List<string> rawIDs = new List<string>();
            List<string> toggles = new List<string>();
            List<string> modelConfigRawids = new List<string>();
            List<string> spcDataDttses = new List<string>();
            List<string> toggleYNs = new List<string>();

            //for (int i = 0; i < this._dataManager.RawDataTableOriginal.Rows.Count; i++)
            //{
            //    DataRow dr = this._dataManager.RawDataTableOriginal.Rows[i];

            //    switch (dr[Definition.CHART_COLUMN.TABLENAME].ToString())
            //    {
            //        case Definition.TableName.USERNAME_DATA_SHORT:
            //            AddToggleInformation(i, rawIDs, toggles);
            //            break;
            //    }
            //}

            for (int i = 0; i < this.dtToggleInfo.Rows.Count; i++)
            {
                DataRow dr = this.dtToggleInfo.Rows[i];

                switch (dr[Definition.CHART_COLUMN.TABLENAME].ToString())
                {
                    case Definition.TableName.USERNAME_DATA_SHORT:
                        AddToggleInformation(i, rawIDs, toggles);
                        break;
                }
            }

            MsgShow(COMMON_MSG.Save_Data);
            if (_wsSPC.SaveToggleInformation(rawIDs.ToArray(), toggles.ToArray(), modelConfigRawids.ToArray(), spcDataDttses.ToArray(), toggleYNs.ToArray()))
            {
                MsgClose();
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_SUCCESS_SAVE_CHANGE_DATA));
                this.includingToggleData = false;
                MemoryTool.DataTableRelease(ref dtToggleInfo);
                PROC_DataBinding();
            }
            else
            {
                MsgClose();
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_FAIL_SAVE_CHANGE_DATA));
            }
        }

        private void AddToggleInformation(int rowIndex, List<string> rawIDs, List<string> toggles)
        {
            //BaseChartV2 baseChart = FindFirstChart();
            //DataTable raw = baseChart.dtDataSource;
            DataTable raw = dtToggleInfo;
            DataTable original = this._dataManager.RawDataTableOriginal;
            
            // check if the row is already processed
            if (rawIDs.Contains(raw.Rows[rowIndex][Definition.COL_RAW_ID].ToString()))
                return;

            DataRow[] drSelectOriginRow = original.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + raw.Rows[0][Definition.CHART_COLUMN.DTSOURCEID] + "'");
            // check if the row changed
            if (string.IsNullOrEmpty(raw.Rows[rowIndex][Definition.COL_TOGGLE_YN].ToString()) || drSelectOriginRow.Length == 0)
            {
                return;
            }

            // collect changed toggle information of the rawID and add
            DataRow[] drs = raw.Select(Definition.COL_RAW_ID + " = '" + raw.Rows[rowIndex][Definition.COL_RAW_ID] + "'", Definition.CHART_COLUMN.ORDERINFILEDATA);
            int sampleCount = int.Parse(drs[0][Definition.COL_SAMPLE_COUNT].ToString());
            List<string> tempToggle = new List<string>();
            for (int i = 0; i < sampleCount; i++)
            {
                // Cause toggled data can not be included in the data table, the default value is 'Y'
                tempToggle.Add("N");
            }

            for (int i = 0; i < drs.Length; i++)
            {
                int order = int.Parse(drs[i][Definition.CHART_COLUMN.ORDERINFILEDATA].ToString());
                string toggle = string.Empty;
                if (string.IsNullOrEmpty(drs[i][Definition.COL_TOGGLE_YN].ToString()))
                {
                    toggle = "N";
                }
                else
                {
                    toggle = drs[i][Definition.COL_TOGGLE_YN].ToString();
                }

                tempToggle[order] = toggle;
            }

            rawIDs.Add(raw.Rows[rowIndex][Definition.COL_RAW_ID].ToString());
            toggles.Add(string.Join(";", tempToggle.ToArray()) + ";");
        }

        private void AddToggleYNInformation(int rowIndex, List<string> modelConfigRawIDs, List<string> spcDataDttses, List<string> toggleYNs)
        {
            DataTable raw = this._dataManager.RawDataTable;
            DataTable original = this._dataManager.RawDataTableOriginal;

            // check if the row changed
            if (string.IsNullOrEmpty(raw.Rows[rowIndex][Definition.COL_TOGGLE_YN].ToString()) ||
                raw.Rows[rowIndex][Definition.COL_TOGGLE_YN].ToString() == original.Rows[rowIndex][Definition.COL_TOGGLE_YN].ToString())
            {
                return;
            }

            modelConfigRawIDs.Add(raw.Rows[rowIndex][Definition.COL_MODEL_CONFIG_RAWID].ToString());
            spcDataDttses.Add(raw.Rows[rowIndex][Definition.CHART_COLUMN.TIME].ToString());
            toggleYNs.Add(raw.Rows[rowIndex][Definition.COL_TOGGLE_YN].ToString());
        }

        private void HighlightOnPoint(CalBaseChart baseChart, List<SeriesInfo> siList, List<List<int>> indexLists, Color color)
        {
            baseChart.SPCChart.PointCrossLine.PointHighLightOn(siList, indexLists);
            for (int i = 0; i < baseChart.SPCChart.PointCrossLine.PointHighLightSeries.Count; i++)
            {
                baseChart.SPCChart.PointCrossLine.PointHighLightSeries[i].SeriesColor = color;
                ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[i].Series).LinePen.Visible = false;
                ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[i].Series).Pointer.HorizSize = 4;
                ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[i].Series).Pointer.VertSize = 4;
                ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[i].Series).Pointer.InflateMargins = true;
            }
        }

        public bool setComponentCondition(LinkedList llCondition)
        {
            string site = string.Empty;
            string fab = string.Empty;
            string sAreaRawid = string.Empty;
            string sArea = string.Empty;
            string sLine = string.Empty;
            string sLineRawid = string.Empty;
            string sSPCGroupName = string.Empty;
            string sConditionFilter = string.Empty;
            string sEQPModel = string.Empty;
            string sSPCModelRawid = string.Empty;
            string sSPCModelName = string.Empty;
            string ChartId = string.Empty;
            string EqpId = string.Empty;
            string ModuleId = string.Empty;
            string Lot = string.Empty;
            string Substrate = string.Empty;
            string Recipe = string.Empty;
            string OcapOoc = string.Empty;
            string Period = string.Empty;
            string FromDate = string.Empty;
            string ToDate = string.Empty;
            string value = string.Empty;
            string disValue = string.Empty;

            DataTable dtSite = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SITE];
            if (dtSite != null)
            {
                site = dtSite.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_SITE, Definition.CONDITION_SEARCH_KEY_SITE, site);
            }

            DataTable dtFab = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_FAB];
            if (dtFab != null)
            {
                fab = dtFab.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_FAB, Definition.CONDITION_SEARCH_KEY_FAB, fab);
            }

            DataTable dtArea = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_AREA];
            if (dtArea != null)
            {
                int count = 0;
                foreach (DataRow dr in dtArea.Rows)
                {
                    sAreaRawid = sAreaRawid == string.Empty ? dtArea.Rows[count][DCUtil.VALUE_FIELD].ToString() : sAreaRawid + "," + dtArea.Rows[count][DCUtil.VALUE_FIELD].ToString();
                    sArea = sArea == string.Empty ? dtArea.Rows[count][DCUtil.DISPLAY_FIELD].ToString() : sArea + "," + dtArea.Rows[count][DCUtil.DISPLAY_FIELD].ToString();
                    count++;
                }

                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_AREA, Definition.CONDITION_SEARCH_KEY_AREA, sArea);
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_AREA_RAWID, Definition.CONDITION_SEARCH_KEY_AREA_RAWID, sAreaRawid);
            }
            if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_LINE))
            {
                dtArea = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_LINE];
                sLine = dtArea.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                sLineRawid = DCUtil.GetValueData(dtArea);
            }

            ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_LINE, Definition.CONDITION_SEARCH_KEY_LINE, sLine);
            ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_LINE_RAWID, Definition.CONDITION_SEARCH_KEY_LINE_RAWID, sLineRawid);

            if (llCondition.Contains(Definition.CONDITION_KEY_GROUP_NAME))
            {
                DataTable dtGroup = (DataTable)llCondition[Definition.CONDITION_KEY_GROUP_NAME];

                sSPCGroupName = dtGroup.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_GROUP_NAME, Definition.CONDITION_SEARCH_KEY_GROUP_NAME, sSPCGroupName);
            }

            if (llCondition.Contains(Definition.CONDITION_KEY_FILTER))
            {
                DataTable dtFilter = (DataTable)llCondition[Definition.CONDITION_KEY_FILTER];
                sConditionFilter = dtFilter.Rows[0][DCUtil.VALUE_FIELD].ToString();
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_FILTER, Definition.CONDITION_SEARCH_KEY_FILTER, sConditionFilter);
            }
            else
            {
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_FILTER, Definition.CONDITION_SEARCH_KEY_FILTER, "");
            }

            if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_EQPMODEL))
            {
                DataTable dtEQPModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_EQPMODEL];

                bool useEqpModel = false;

                foreach (DataRow dr in dtEQPModel.Rows)
                {
                    if (dr["CHECKED"].Equals("T"))
                    {
                        useEqpModel = true;
                    }
                }

                if (useEqpModel)
                {
                    if (!llCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_MODEL_OR_CHART_ID", null, null);
                        return false;
                    }
                    else
                    {
                        string eqpArea = string.Empty;
                        string modelArea = string.Empty;
                        string modelGroup = string.Empty;

                        int count = 0;
                        foreach (DataRow dr in dtEQPModel.Rows)
                        {
                            eqpArea = eqpArea == string.Empty ? dtEQPModel.Rows[count][Definition.CONDITION_SEARCH_KEY_AREA].ToString() : eqpArea + "," + dtEQPModel.Rows[count][Definition.CONDITION_SEARCH_KEY_AREA].ToString();
                            sEQPModel = sEQPModel == string.Empty ? dtEQPModel.Rows[count][DCUtil.VALUE_FIELD].ToString() : sEQPModel + "," + dtEQPModel.Rows[count][DCUtil.VALUE_FIELD].ToString();
                            count++;
                        }
                        ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_EQP_AREA_RAWID, Definition.CONDITION_SEARCH_KEY_EQP_AREA_RAWID, eqpArea);
                        ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_EQPMODEL, Definition.CONDITION_SEARCH_KEY_EQPMODEL, sEQPModel);

                        DataTable dtSPCModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                        sSPCModelRawid = string.Empty;
                        sSPCModelName = string.Empty;
                        modelArea = string.Empty;
                        sEQPModel = string.Empty;

                        count = 0;
                        foreach (DataRow dr in dtSPCModel.Rows)
                        {
                            sSPCModelRawid = sSPCModelRawid == string.Empty ? dtSPCModel.Rows[count][DCUtil.VALUE_FIELD].ToString() : sSPCModelRawid + "," + dtSPCModel.Rows[count][DCUtil.VALUE_FIELD].ToString();
                            sSPCModelName = sSPCModelName == string.Empty ? dtSPCModel.Rows[count][DCUtil.DISPLAY_FIELD].ToString() : sSPCModelName + "," + dtSPCModel.Rows[count][DCUtil.DISPLAY_FIELD].ToString();
                            modelArea = modelArea == string.Empty ? dtSPCModel.Rows[count]["AREA_RAWID"].ToString() : modelArea + "," + dtSPCModel.Rows[count]["AREA_RAWID"].ToString();
                            modelGroup = modelGroup == string.Empty ? dtSPCModel.Rows[count]["GROUP_NAME"].ToString() : modelGroup + "," + dtSPCModel.Rows[count]["GROUP_NAME"].ToString();
                            count++;
                        }

                        ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_MODLE_AREA_RAWID, Definition.CONDITION_SEARCH_KEY_MODLE_AREA_RAWID, modelArea);
                        ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_GROUP_NAME, Definition.CONDITION_SEARCH_KEY_GROUP_NAME, modelGroup);
                        ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_MODEL_CONFIG_RAWID, Definition.CONDITION_SEARCH_KEY_MODEL_CONFIG_RAWID, sSPCModelRawid);
                        ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_SPCMODEL, Definition.CONDITION_SEARCH_KEY_SPCMODEL, sSPCModelName);
                    }

                }
            }
            else
            {
                sEQPModel = "";

                if (!llCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_MODEL_OR_CHART_ID", null, null);
                    return false;
                }

                DataTable dtSPCModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                string modelArea = string.Empty;
                string modelGroup = string.Empty;

                int count = 0;
                foreach (DataRow dr in dtSPCModel.Rows)
                {
                    sSPCModelRawid = sSPCModelRawid == string.Empty ? dtSPCModel.Rows[count][DCUtil.VALUE_FIELD].ToString() : sSPCModelRawid + "," + dtSPCModel.Rows[count][DCUtil.VALUE_FIELD].ToString();
                    sSPCModelName = sSPCModelName == string.Empty ? dtSPCModel.Rows[count][DCUtil.DISPLAY_FIELD].ToString() : sSPCModelName + "," + dtSPCModel.Rows[count][DCUtil.DISPLAY_FIELD].ToString();
                    modelArea = modelArea == string.Empty ? dtSPCModel.Rows[count]["AREA_RAWID"].ToString() : modelArea + "," + dtSPCModel.Rows[count]["AREA_RAWID"].ToString();
                    modelGroup = modelGroup == string.Empty ? dtSPCModel.Rows[count]["GROUP_NAME"].ToString() : modelGroup + "," + dtSPCModel.Rows[count]["GROUP_NAME"].ToString();
                    count++;
                }

                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_MODLE_AREA_RAWID, Definition.CONDITION_SEARCH_KEY_MODLE_AREA_RAWID, modelArea);
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_GROUP_NAME, Definition.CONDITION_SEARCH_KEY_GROUP_NAME, modelGroup);
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_MODEL_CONFIG_RAWID, Definition.CONDITION_SEARCH_KEY_MODEL_CONFIG_RAWID, sSPCModelRawid);
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_SPCMODEL, Definition.CONDITION_SEARCH_KEY_SPCMODEL, sSPCModelName);
            }

            if (llCondition.Contains(Definition.DynamicCondition_Search_key.DATETIME_PERIOD))
            {
                DataTable dtPeriod = (DataTable)llCondition[Definition.DynamicCondition_Search_key.DATETIME_PERIOD];

                disValue = dtPeriod.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                value = dtPeriod.Rows[0][DCUtil.VALUE_FIELD].ToString();
                ComponentCondition.GetInstance().Set(Definition.DynamicCondition_Search_key.DATETIME_PERIOD, disValue, value);
            }

            if (llCondition.Contains(Definition.DynamicCondition_Search_key.DATETIME_FROM))
            {
                DataTable dtFromData = (DataTable)llCondition[Definition.DynamicCondition_Search_key.DATETIME_FROM];

                disValue = dtFromData.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                value = dtFromData.Rows[0][DCUtil.VALUE_FIELD].ToString();
                ComponentCondition.GetInstance().Set(Definition.DynamicCondition_Search_key.DATETIME_FROM, disValue, value);
            }

            if (llCondition.Contains(Definition.DynamicCondition_Search_key.DATETIME_TO))
            {
                DataTable dtToDate = (DataTable)llCondition[Definition.DynamicCondition_Search_key.DATETIME_TO];

                disValue = dtToDate.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                value = dtToDate.Rows[0][DCUtil.VALUE_FIELD].ToString();
                ComponentCondition.GetInstance().Set(Definition.DynamicCondition_Search_key.DATETIME_TO, disValue, value);
            }

            return true;
        }

        private void HighlightOffPoint(CalBaseChart baseChart)
        {
            baseChart.SPCChart.PointCrossLine.PointHighLightOff();
        }

        private void ChangeToggleVisible()
        {
            if (IsToggleInformationChanged())
            {
                if (DialogResult.Yes != MSGHandler.DialogQuestionResult("SPC_INFO_NOT_SAVE_TOGGLE_INFO",
                                                                        new string[] { "" }, MessageBoxButtons.YesNo))
                    return;
            }

            //this.includingToggleData = !this.includingToggleData;
            this.includingToggleData = true;
            this.PROC_DataBinding();
        }

        private bool IsToggleInformationChanged()
        {
            int iDTSourceId = dtToggleInfo.Columns.IndexOf(Definition.CHART_COLUMN.DTSOURCEID);
            int iToggleYN = dtToggleInfo.Columns.IndexOf(Definition.COL_TOGGLE_YN);
            int iDtSourceIdOrigin = this._dataManager.RawDataTableOriginal.Columns.IndexOf(Definition.CHART_COLUMN.DTSOURCEID);
            int iToggleYNOrigin = this._dataManager.RawDataTableOriginal.Columns.IndexOf(Definition.COL_TOGGLE_YN);
            Dictionary<string, string> dictionary = new Dictionary<string, string>();

            for(int i =0; i<dtToggleInfo.Rows.Count; i++)
            {
                dictionary.Add(dtToggleInfo.Rows[i][iDTSourceId].ToString(), dtToggleInfo.Rows[i][iToggleYN].ToString());
            }
            for(int i =0;i < this._dataManager.RawDataTableOriginal.Rows.Count; i++)
            {
                string sKey = this._dataManager.RawDataTableOriginal.Rows[i][iDtSourceIdOrigin].ToString();
                string sToggleYN = string.Empty;

                if (dictionary.ContainsKey(sKey))
                {
                    dictionary.TryGetValue(sKey, out sToggleYN);
                    if (string.IsNullOrEmpty(sToggleYN)) sToggleYN = "N";

                    if (sToggleYN != this._dataManager.RawDataTableOriginal.Rows[i][iToggleYNOrigin].ToString())
                    {
                        return true;
                    }
                }
            }

            dictionary.Clear();
            dictionary = null;
            return false;
        }

        private bool IsToggleFlagNeeded(CalBaseChart baseChart, Series s)
        {
            string seriesName = s.Title;

            if (this.ParamTypeCD == "MET" &&
                baseChart.NAME == Definition.CHART_TYPE.RAW)
            {
                if (seriesName == Definition.CHART_COLUMN.USL ||
                    seriesName == Definition.CHART_COLUMN.LSL ||
                    seriesName == Definition.CHART_COLUMN.UCL ||
                    seriesName == Definition.CHART_COLUMN.LCL ||
                    seriesName == Definition.CHART_COLUMN.TARGET)
                    return false;

            }
            else if (!((seriesName == Definition.CHART_COLUMN.RAW)
                   || (seriesName == Definition.CHART_COLUMN.STDDEV)
                   || (seriesName == Definition.CHART_COLUMN.AVG)
                   || (seriesName == Definition.CHART_COLUMN.RANGE)
                   || (seriesName == Definition.CHART_COLUMN.MA)
                   || (seriesName == Definition.CHART_COLUMN.MSD)
                   || (seriesName == Definition.CHART_COLUMN.MR)
                   || (seriesName == Definition.CHART_COLUMN.MEAN)
                   || (seriesName == Definition.CHART_COLUMN.EWMAMEAN)
                   || (seriesName == Definition.CHART_COLUMN.EWMARANGE)
                   || (seriesName == Definition.CHART_COLUMN.EWMASTDDEV)))
                return false;

            return true;
        }

        private void Filter()
        {
            if (filteringPopup == null)
            {
                InitializeFilteringPopup();
            }

            if (filteringPopup.ContextNames.Count == 0)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_NO_CONTEXT_GROUP_FILTER", null, null);
                return;
            }

            if (DialogResult.OK != filteringPopup.ShowDialog())
            {
                return;
            }

            try
            {
                EESProgressBar.ShowProgress(this, "Filtering Data");

                DataTable dtFilter = filteringPopup.GetFilterInfo();
                ArrayList alGrouping = filteringPopup.GetGroupingInfo();

                if (dtFilter.Rows.Count == 0 && alGrouping.Count == 0)
                {
                    isFiltered = false;
                    filteredRawData = null;
                    panel1.Enabled = true;
                }
                else
                {
                    isFiltered = true;
                    FilterRawTable(dtFilter, alGrouping);
                    panel1.Enabled = false;
                }

                LinkedList lstChartSeriesColor = null;
                for (int i = 0; i < this.pnlChart.Controls.Count; i++)
                {
                    CalBaseChart baseChart = (CalBaseChart)this.pnlChart.Controls[i];
                    baseChart.LlstChartSeriesColor = lstChartSeriesColor;

                    Annotation ann = null;

                    for (int idxtool = 0; idxtool < baseChart.SPCChart.Chart.Tools.Count; idxtool++)
                    {
                        if (baseChart.SPCChart.Chart.Tools[idxtool].GetType() == typeof(Steema.TeeChart.Tools.Annotation))
                        {
                            ann = (Annotation)baseChart.SPCChart.Chart.Tools[idxtool];
                        }
                    }

                    if (ann != null)
                    {
                        ann.Active = false;
                    }

                    if (mParamTypeCd.Equals("MET"))
                    {
                        baseChart.Filter(dtFilter, alGrouping, true);
                    }
                    else
                    {
                        baseChart.Filter(dtFilter, alGrouping, false);
                    }

                    if (baseChart.LlstChartSeriesColor != null)
                    {
                        lstChartSeriesColor = baseChart.LlstChartSeriesColor;
                    }
                }

                this._dataManager.Filter(dtFilter, alGrouping);
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
            }
        }

        private void FilterRawTable(Dictionary<string, string[]> groupingAndFilteringCondition)
        {
            if(this._dataManager.ParsingRawDataTable != null)
                this.filteredRawData = _grouperAndFilter.GroupingAndFiltering(this._dataManager.ParsingRawDataTable, groupingAndFilteringCondition);
        }

        //SPC-1172, Filter 기능 추가
        private void FilterRawTable(DataTable dtFilter, ArrayList alGrouping)
        {
            if(this._dataManager.ParsingRawDataTable != null)
            {
                this.filteredRawData = _grouperAndFilter.GroupingAndFiltering(this._dataManager.ParsingRawDataTable, dtFilter, alGrouping);
            }
        }

        private void InitializeFilteringPopup()
        {
            DataTable dtFilterContextData = new DataTable();

            if (mParamTypeCd.Equals("MET"))
            {
                dtFilterContextData = this._dataManager.RawDataTable;
            }
            else
            {
                dtFilterContextData = this._dataManager.ParsingRawDataTable;
            }

            ArrayList contexts = new ArrayList();
            if (dtFilterContextData.Columns.Contains(Definition.CHART_COLUMN.MODULE_ID))
                contexts.Add(Definition.CHART_COLUMN.MODULE_ID);
            if (dtFilterContextData.Columns.Contains(Definition.CHART_COLUMN.EQP_ID))
                contexts.Add(Definition.CHART_COLUMN.EQP_ID);
            if (dtFilterContextData.Columns.Contains(Definition.CHART_COLUMN.RECIPE_ID))
                contexts.Add(Definition.CHART_COLUMN.RECIPE_ID);
            if (dtFilterContextData.Columns.Contains(Definition.CHART_COLUMN.PRODUCT_ID))
                contexts.Add(Definition.CHART_COLUMN.PRODUCT_ID);
            if (dtFilterContextData.Columns.Contains(Definition.CHART_COLUMN.OPERATION_ID))
                contexts.Add(Definition.CHART_COLUMN.OPERATION_ID);
            if (dtFilterContextData.Columns.Contains(Definition.CHART_COLUMN.STEP_ID))
                contexts.Add(Definition.CHART_COLUMN.STEP_ID);

            filteringPopup = new SeriesGroupingAndFilteringPopup();

            filteringPopup.SESSIONDATA = this.sessionData;
            filteringPopup.Data = dtFilterContextData;
            filteringPopup.ContextNames = contexts;
            filteringPopup.InitializePopup();
        }

        #endregion


        //2012-03-23 added by rachel -->
        //[SPC-659]
        public override bool GetDirtyStatus()
        {
            BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataTableRelease(ref this._dtOCAPData);
            BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataTableRelease(ref this.mDTContext);
            BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataTableRelease(ref this.mDTCustomContext);

            BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataSetRelease(ref this._ds);
            BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataSetRelease(ref this._dsOcapComment);
            BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataSetRelease(ref this.mDSChart);
            BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataSetRelease(ref this.mDSOCAPValue);
            BISTel.PeakPerformance.Client.CommonLibrary.MemoryTool.DataSetRelease(ref this.filteredRawData);

            if (this.linkTraceDataViewEvent != null)
                this.linkTraceDataViewEvent = null;

            if(mChartVariable!=null)
                this.mChartVariable.ReleaseChartData();

            for (int i = 0; i < this.pnlChart.Controls.Count; i++)
            {
                CalBaseChart tempChart = (CalBaseChart)this.pnlChart.Controls[i];
                if (tempChart != null)
                {
                    tempChart.ReleaseData();
                    tempChart.ReleaseDataManager();
                }
            }

            _dataManager.ReleaseData();

            return false;
        }

        private void InitalizePropertyGridItem()
        {
            propertyGrid.CategoryForeColor = Color.Green;
            propertyGrid.ToolbarVisible = false;
            propertyGrid.HelpVisible = false;
            propertyGrid.PropertySort = PropertySort.Categorized;
            propertyGrid.ViewForeColor = Color.Gray;
            propertyGrid.Size = new Size(250, 500);
            //propertyGrid.SelectedObject = dataInfoForRaw;
            propertyGrid.ExpandAllGridItems();

            LinkedList llstParam = new LinkedList();
            llstParam.Add(Definition.CONDITION_KEY_USE_YN, "Y");
            DataSet dsContext = _wsSPC.GetContextType(llstParam.GetSerialData());

            if (!DataUtil.IsNullOrEmptyDataSet(dsContext))
            {
                this.llstContextList = new LinkedList();
                foreach (DataRow dr in dsContext.Tables[0].Rows)
                {
                    llstContextList.Add(dr[Definition.CONDITION_KEY_CODE].ToString(), dr[Definition.CONDITION_KEY_NAME].ToString());
                }
            }

            foreach (var prop in dataInfoForRaw.GetType().GetProperties())
            {
                if (llstContextList.Contains(prop.Name))
                {
                    string sDisplayName = llstContextList[prop.Name].ToString();
                    mComUtil.PropertyGridPropertyDisplayName(dataInfoForRaw, prop.Name, sDisplayName);
                    mComUtil.PropertyGridPropertyDisplayName(dataInfoForStats, prop.Name, sDisplayName);

                }
                else
                {
                    object[] categoryAttribute = prop.GetCustomAttributes(typeof(CategoryAttribute), false);
                    if (categoryAttribute.Length > 0 && ((CategoryAttribute)categoryAttribute[0]).Category.Contains("Context Data"))
                    {
                        mComUtil.PropertyGridPropertyBrowsable(dataInfoForRaw, prop.Name, false);
                        mComUtil.PropertyGridPropertyBrowsable(dataInfoForStats, prop.Name, false);
                    }
                }
            }

            MemoryTool.DataSetRelease(ref dsContext);
            llstParam.Dispose();
        }

        private void SetPropertyModelInfomation(CalBaseChart chart, DataRow row)
        {
            try
            {
                CalBaseChart baseChart = chart;

                if (baseChart != null)
                {
                    SPCDataInfo dataInfo;

                    if (baseChart.NAME == Definition.CHART_TYPE.RAW)
                    {
                        dataInfo = this.dataInfoForRaw;
                    }
                    else
                    {
                        dataInfo = this.dataInfoForStats;
                    }

                    int iDTSOURCEID = Convert.ToInt32(baseChart.dtDataSource.Rows[baseChart.dtDataSource.Rows.Count - 1][Definition.CHART_COLUMN.DTSOURCEID].ToString());
                    if (row == null)
                    {
                        if(baseChart.NAME == Definition.CHART_TYPE.RAW)
                        {
                            DataRow[] drOrinigal = this._dataManager.ParsingRawDataTable.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + iDTSOURCEID + "'");
                            row = drOrinigal[0];
                        }
                        else
                        {
                            DataRow[] drOrinigal = this._dataManager.RawDataTableOriginal.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + iDTSOURCEID + "'");
                            row = drOrinigal[0];
                        }
                    }
                   
                    dataInfo.LINE = ChartVariable.LINE;
                    dataInfo.AREA = ChartVariable.AREA;
                    dataInfo.SPC_MODEL_NAME = ChartVariable.SPC_MODEL;
                    dataInfo.MODEL_CONFIG_RAWID = ChartVariable.MODEL_CONFIG_RAWID;

                    //#03. Annotation Data 생성
                    string[] ids;
                    ArrayList splitedIDs = new ArrayList();
                    
                    switch (baseChart.NAME)
                    {
                        case Definition.CHART_TYPE.RAW:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.RAW].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.RAW_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;

                        case Definition.CHART_TYPE.XBAR:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.MEAN].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MEAN_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.MEAN_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;

                        case Definition.CHART_TYPE.RANGE:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.RANGE].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.RANGE_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.RANGE_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;

                        case Definition.CHART_TYPE.STDDEV:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.STDDEV].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.STDDEV_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.STDDEV_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;

                        case Definition.CHART_TYPE.MA:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.MA].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MA_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.MA_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;

                        case Definition.CHART_TYPE.MSD:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.MSD].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MSD_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.MSD_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;

                        case Definition.CHART_TYPE.MR:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.MR].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MR_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.MR_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;

                        case Definition.CHART_TYPE.EWMA_MEAN:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.EWMAMEAN].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.EWMAMEAN_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;

                        case Definition.CHART_TYPE.EWMA_RANGE:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.EWMARANGE].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.EWMARANGE_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;

                        case Definition.CHART_TYPE.EWMA_STDDEV:
                            dataInfo.VALUE = row[Definition.CHART_COLUMN.EWMASTDDEV].ToString();

                            if (baseChart.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST))
                            {
                                ids = row[Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST].ToString().Split('^');
                                foreach (string id in ids)
                                {
                                    if (string.IsNullOrEmpty(id)) continue;
                                    if (!splitedIDs.Contains(id))
                                        splitedIDs.Add(id);
                                }
                            }
                            break;
                    }

                    DataRow ocapDatarow = null;

                    if (splitedIDs.Count > 0 && ChartVariable.dtOCAP != null && ChartVariable.dtOCAP.Rows.Count > 0)
                    {
                        DataRow[] drs =
                            ChartVariable.dtOCAP.Select(Definition.COL_RAW_ID + " in ('" + string.Join("', '", splitedIDs.ToArray()) + "')");
                        if(drs.Length > 0)
                        {
                            ocapDatarow = drs[0];
                        }
                        foreach (DataRow datarow in drs)
                        {
                            if (!string.IsNullOrEmpty(datarow[Definition.CHART_COLUMN.OCAP_PROBLEM].ToString())
                                || !string.IsNullOrEmpty(datarow[Definition.CHART_COLUMN.OCAP_CAUSE].ToString())
                                || !string.IsNullOrEmpty(datarow[Definition.CHART_COLUMN.OCAP_SOLUTION].ToString())
                                || !string.IsNullOrEmpty(datarow[Definition.CHART_COLUMN.OCAP_COMMENT].ToString())
                                || "N" != datarow[Definition.CHART_COLUMN.OCAP_FALSE_ALARM_YN].ToString())
                            {
                                ocapDatarow = datarow;
                            }
                        }
                    }

                    if(ocapDatarow == null)
                    {
                        dataInfo.OOC_PROBLEM = string.Empty;
                        dataInfo.OOC_CAUSE = string.Empty;
                        dataInfo.OOC_SOLUTION = string.Empty;
                        dataInfo.OOC_COMMENT = string.Empty;
                    }
                    else
                    {
                        _sOCAPComment = ocapDatarow[Definition.CHART_COLUMN.OCAP_COMMENT].ToString();
                        dataInfo.OOC_PROBLEM = ocapDatarow[Definition.CHART_COLUMN.OCAP_PROBLEM].ToString();
                        dataInfo.OOC_CAUSE = ocapDatarow[Definition.CHART_COLUMN.OCAP_CAUSE].ToString();
                        dataInfo.OOC_SOLUTION = ocapDatarow[Definition.CHART_COLUMN.OCAP_SOLUTION].ToString();
                        dataInfo.OOC_COMMENT = ocapDatarow[Definition.CHART_COLUMN.OCAP_COMMENT].ToString();
                    }
                    

                    //#04.Chart Context 생성
                    if (baseChart.NAME == Definition.CHART_TYPE.RAW)
                    {
                        foreach (var prop in dataInfo.GetType().GetProperties())
                        {
                            if (llstContextList.Contains(prop.Name))
                            {
                                string sDisplayName = llstContextList[prop.Name].ToString();
                                if (row.Table.Columns.Contains(sDisplayName))
                                {
                                    prop.SetValue(dataInfo, row[sDisplayName].ToString());
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (var prop in dataInfo.GetType().GetProperties())
                        {
                            if (llstContextList.Contains(prop.Name))
                            {
                                string sDisplayName = llstContextList[prop.Name].ToString();
                                if (row.Table.Columns.Contains(sDisplayName))
                                {
                                    prop.SetValue(dataInfo, row[sDisplayName].ToString().Split(';'));
                                }
                            }
                        }
                    }

                    //#05.Chart Data 생성
                    LinkedList llstColList = CommonChart.GetChartSeries(baseChart.NAME, null);
                    
                    if(baseChart.NAME == Definition.CHART_TYPE.RAW)
                    {
                        dataInfo.TIME = row[Definition.CHART_COLUMN.RAW_DTTS].ToString();
                        dataInfo.USL = row[Definition.CHART_COLUMN.RAW_USL].ToString();
                        dataInfo.LSL = row[Definition.CHART_COLUMN.RAW_LSL].ToString();
                    }
                    else
                    {
                        dataInfo.TIME = ((DateTime)row[Definition.CHART_COLUMN.TIME]).ToString(Definition.DATETIME_FORMAT_MS);
                        if (row.Table.Columns.Contains(Definition.CHART_COLUMN.MEAN_USL))
                        {
                            dataInfo.USL = row[Definition.CHART_COLUMN.MEAN_USL].ToString();
                        }
                        else
                        {
                            dataInfo.USL = "";
                        }
                        if (row.Table.Columns.Contains(Definition.CHART_COLUMN.MEAN_USL))
                        {
                            dataInfo.LSL = row[Definition.CHART_COLUMN.MEAN_LSL].ToString();
                        }
                        else
                        {
                            dataInfo.LSL = "";
                        }
                    }

                    for(int i =0; i < llstColList.Count; i++)
                    {
                        string key = llstColList.GetKey(i).ToString();
                        string value = row.Table.Columns.Contains(key) ? row[key].ToString() : string.Empty;
                        if (key.Contains("_UCL"))
                        {
                            dataInfo.UCL = value;
                        }
                        else if (key.Contains("_LCL"))
                        {
                            dataInfo.LCL = value;
                        }
                        else if (key.Contains("_TARGET"))
                        {
                            dataInfo.TARGET = value;
                        }
                    }

                    string sUsl = dataInfo.USL;
                    string sLsl = dataInfo.LSL;
                    double usl = double.NaN;
                    double lsl = double.NaN;
                    if (!String.IsNullOrEmpty(sUsl))
                    {
                        string[] lSplitUsl = sUsl.Split(';');

                        if (lSplitUsl.Length > 0)
                        {
                            usl = double.Parse(lSplitUsl[0]);
                        }
                        else
                        {
                            usl = double.Parse(sUsl);
                        }
                    }

                    if (!string.IsNullOrEmpty(sLsl))
                    {
                        string[] lSplitLsl = sLsl.Split(';');

                        if (lSplitLsl.Length > 0)
                        {
                            lsl = double.Parse(lSplitLsl[0]);
                        }
                        else
                        {
                            lsl = double.Parse(sLsl);
                        }
                    }

                    DataTable dt = new DataTable();
                    dt = row.Table.Clone();
                    dt.ImportRow(row);
                    List<double> listRawData = comSPCStat.AddDataList(dt);

                    comSPCStat.CalcPpk(listRawData.ToArray(), usl, lsl);
                    dataInfo.AVG = comSPCStat.mean.ToString();
                    dataInfo.MIN = comSPCStat.min.ToString();
                    dataInfo.MAX = comSPCStat.max.ToString();
                    dataInfo.STDDEV = comSPCStat.stddev.ToString();
                    dataInfo.RANGE = comSPCStat.range.ToString();

                    propertyGrid.SelectedObject = dataInfo;
                    propertyGrid.Refresh();
                }

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }
        

        public void InvokeMoreInfomation(CalBaseChart baseChart)
        {
            if (DataUtil.IsNullOrEmptyDataTable(this._dataManager.RawDataTableOriginal) || _dataManager.RawDataTableOriginal.Rows.Count == 0
                    || baseChart == null || baseChart.dtDataSource.Rows.Count == 0)
            {
                Panel pnlDumy = new Panel();
                pnlDumy.Size = new Size(250, 500);

                if (isPopup)
                {
                    this.basePageUCtrl.InvokeMoreInformation(EESConstants.InformationType.UI, true, this.KeyOfPage, "Chart Data Infomation", pnlDumy, false);
                    this.uiMoreInfo.SetInformation(new PeakPerformance.Client.CommonLibrary.EventArguments.MoreInformationEventArgs(EESConstants.InformationType.UI, this.KeyOfPage, "Chart Data Information", pnlDumy, true, true, new Rectangle(Screen.PrimaryScreen.WorkingArea.Width - 250, 100, 250, 500), EESConstants.InformationDock.Right, EESConstants.InformationDock.Left), basePageUCtrl.SetMoreInformation);
                }
                else
                {
                    this.InvokeMoreInformation(EESConstants.InformationType.UI, true, this.KeyOfPage, "Chart Data Information", pnlDumy, false);
                }

                return;
            }

            if (isPopup)
            {
                this.basePageUCtrl.InvokeMoreInformation(EESConstants.InformationType.UI, true, this.KeyOfPage, "Chart Data Infomation", propertyGrid, true);
                this.uiMoreInfo.SetInformation(new PeakPerformance.Client.CommonLibrary.EventArguments.MoreInformationEventArgs(EESConstants.InformationType.UI, this.KeyOfPage, "Chart Data Information", propertyGrid, true, true, new Rectangle(Screen.PrimaryScreen.WorkingArea.Width - 250, 100, 250, 500), EESConstants.InformationDock.Right, EESConstants.InformationDock.Left), basePageUCtrl.SetMoreInformation);
            }
            else
            {
                this.InvokeMoreInformation(EESConstants.InformationType.UI, true, this.KeyOfPage, "Chart Data Information", propertyGrid, true, new Rectangle(Screen.PrimaryScreen.WorkingArea.Width - 250, 100, 250, 500), EESConstants.InformationDock.Right, EESConstants.InformationDock.Left);
            }
        }
    }
}
