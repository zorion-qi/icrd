using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;
//using BISTel.eSPC.Custom.FacadeCallWS.eSPCWebService;
//using BISTel.eSPC.Custom.FacadeCallWS.eSPCCustomWebService;
using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.BISTelControl;
using System.Collections;
using BISTel.eSPC.Page.Common;
using BISTel.eSPC.Page.Modeling;
using static BISTel.eSPC.Common.Constants;
using BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
using Steema.TeeChart.Styles;
using BISTel.PeakPerformance.Client.DataAsyncHandler;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;
using Steema.TeeChart.Tools;
using BaseChart = BISTel.eSPC.Custom.Page.Common.BaseChart;
using DefaultChart = BISTel.eSPC.Custom.Page.Common.DefaultChart;
using System.Diagnostics;

namespace BISTel.eSPC.Custom.Page.Report
{
    public partial class MultiSPCChartUC : BasePageUCtrl
    {
        #region ::: Field
        eSPCWebService.eSPCWebService _wsSPC = null;
        eSPCCustomWebService.eSPCCustomWebService _customWsSPC = null;
        Initialization mInitialization;
        MultiLanguageHandler mMHandler;
        CommonUtility mComUtil;

        //SourceDataManager _dataManager = null;
        SPCStruct.ChartContextInfo strucContextinfo;
        ChartUtility mChartUtil;
        LinkedList mllstSearchCondition = new LinkedList();
        LinkedList mllstChartSearchData = new LinkedList();
        LinkedList mllstChartSeriesVisibleType = null;
        //ChartInterface mChartVariable;
        //LinkedList mllstChart = new LinkedList();
        //Dictionary<string, LinkedList> dictChartOptions = new Dictionary<string, LinkedList>();
        LinkedList lklChartOptions = new LinkedList();
        LinkedList mllstAllChart = new LinkedList();
        List<Task> _controlTasks = null;
        //string mParamTypeCd = string.Empty;
        SeriesToolTip _stt;
        bool _usePmRecalculation = false;
        int iValueIndex = -1;
        DataSet mDSChart = null;
        //DataSet _ds = null;
        LinkedList lklDataSet = new LinkedList();
        LinkedList lklOCAPData = new LinkedList();
        LinkedList lklNormalChart = new LinkedList();
        LinkedList lklToggleInfo = new LinkedList();
        DataTable mDTContext;
        DataTable mDTCustomContext;
        private bool includingToggleData = false;
        //DataTable dtToggleInfo = null;
        bool mApplyRestric = false;
        bool _isPassedComp = true;
        bool isRawClick = false;

        private BaseChart clickedChart = null;
        private Series clickedSeries = null;
        private int clickedIndex = -1;

        #region Conditions
        string mSite = string.Empty;
        string mFab = string.Empty;
        string mLineRawID = string.Empty;
        string mLine = string.Empty;
        string mAreaRawID = string.Empty;
        string mArea = string.Empty;
        string mStartTime = string.Empty;
        string mEndTime = string.Empty;
        string mEQPModel = string.Empty;
        string sChartID = string.Empty;
        //DataTable _dtOCAPData = null;
        private string _sGroupName;
        #endregion

        private const string TITLE_MULTI_SPC_CONTROL_CHART_UC = "Multi SPC Control Chart";
        private const string PAGE_KEY_MULTI_SPC_CONTROL_CHART_UC = "SPC_CONTROL_MULTI_CHART_UC";
        private const string FUNC_KEY_MULTI_SPC_CONTROL_CHART_UC = "SPC_CONTROL_MULTI_CHART";
        private const string BUTTONLIST_KEY_MULTI_SPC_CONTROL_CHART_UC = "BTNLIST_MULTI_SPC_CHART";
        #endregion

        #region ::: Properties
        //public ChartInterface ChartVariable
        //{
        //    get { return this.mChartVariable; }
        //    set { this.mChartVariable = value; }
        //}

        //public string ParamTypeCD
        //{
        //    get { return this.mParamTypeCd; }
        //    set { this.mParamTypeCd = value; }
        //}

        private List<ChartInterface> lstChartVariable;
        public List<ChartInterface> ChartVariableList
        {
            get { return this.lstChartVariable; }
            set { this.lstChartVariable = value; }
        }

        private Dictionary<string, string> dictParamTypeCd;
        public Dictionary<string, string> ParamTypeCdDictionary
        {
            get { return this.dictParamTypeCd; }
            set { this.dictParamTypeCd = value; }
        }

        public string GROUP_NAME
        {
            get { return _sGroupName; }
            set { _sGroupName = value; }
        }

        private Dictionary<string, List<string>> dictOcapList = new Dictionary<string, List<string>>();
        #endregion

        #region ::: Contructor & Initialization
        public MultiSPCChartUC()
        {
            InitializeComponent();
        }

        public void InitializeCommon()
        {
            this.mComUtil = new CommonUtility();
            //this.mBSpreadUtil = new BSpreadUtility();
            this.mMHandler = MultiLanguageHandler.getInstance();
            this._wsSPC = new WebServiceController<eSPCWebService.eSPCWebService>().Create();
            this._customWsSPC = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();

            //Configuration.getInstance().WebServiceURL = "http://192.168.0.134/EES";

            this.mInitialization = new Initialization();
            //this._dataManager = new SourceDataManager();
            this.mInitialization.InitializePath();
            this.mChartUtil = new ChartUtility();
            this.strucContextinfo = new SPCStruct.ChartContextInfo();
            this._usePmRecalculation = bool.Parse(mComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", true));
            //this.comSPCStat = new CommonSPCStat();

            this.InitializeLayout();
            this.InitializeDataButton();
            this.InitializeCode();
        }

        public void InitializeLayout()
        {
            this.bTitlePanel1.Title = TITLE_MULTI_SPC_CONTROL_CHART_UC;
            //this._bUseComma = AppConfiguration.GetConfigValue(Definition.PATH_ESPC, Definition.PATH_SPC_MODELING, Definition.CONFIG_USE_COMMA, false);
        }

        public void InitializeDataButton()
        {

            this.mInitialization.InitializeButtonList(this.bbtnListChart, PAGE_KEY_MULTI_SPC_CONTROL_CHART_UC, BUTTONLIST_KEY_MULTI_SPC_CONTROL_CHART_UC, this.sessionData);
            
            base.ApplyAuthory(this.bbtnListChart);
        }

        public void InitializePage()
        {
            this.InitializeChartSeriesVisibleType();

            if (this.ChartVariableList != null)
            {
                this.iValueIndex = -1;

                this.mllstAllChart.Clear();
                this.lklChartOptions.Clear();
                this.mllstAllChart = this.InitChartOptions();

                this.InitializeChart();

                //if (this.includingToggleData)
                //    this.RefreshTogglePoint();
            }
        }

        private void InitializeChartSeriesVisibleType()
        {
            this.mllstChartSeriesVisibleType = new LinkedList();
            this.panel1.Enabled = true;
            this.panel1.Controls.Clear();

            var htButtonList = this.mInitialization.InitializeChartSeriesList(PAGE_KEY_MULTI_SPC_CONTROL_CHART_UC, Definition.CHART_BUTTON.CHART_SERIES, this.sessionData);
            if (htButtonList != null)
            {
                BCheckBox bchk = null;
                for (int i = htButtonList.Count - 1; i >= 0; i--)
                {
                    Hashtable htButtonAttributes = (Hashtable)htButtonList[i.ToString()];
                    string sButtonName = htButtonAttributes[Definition.XML_VARIABLE_BUTTONKEY].ToString();
                    string Visible = htButtonAttributes[Definition.XML_VARIABLE_BUTTONVISIBLE].ToString().ToUpper();
                    string DefaultVisible = htButtonAttributes[Definition.XML_VARIABLE_DEFAULTVALUE].ToString().ToUpper();

                    if (Visible == Definition.VARIABLE_TRUE.ToUpper())
                    {
                        bchk = new BCheckBox();
                        bchk.Text = this.mMHandler.GetVariable(sButtonName);
                        bchk.Name = sButtonName;
                        bchk.Click += new EventHandler(bchk_Click);
                        bchk.Dock = DockStyle.Left;
                        bchk.TabIndex = i;

                        if (DefaultVisible == Definition.VARIABLE_TRUE.ToUpper())
                        {
                            bchk.Checked = true;
                        }
                        else
                        {
                            bchk.Checked = false;
                        }

                        if (sButtonName == Definition.CHART_SERIES.POINT)
                        {
                            //if (ChartVariable.complex_yn != "Y")
                            //{
                            //    bchk.Visible = false;
                            //}
                            //else
                            //{
                            bchk.Visible = true;
                            //}
                        }
                        this.mllstChartSeriesVisibleType.Add(bchk.Text, bchk.Checked);
                        this.panel1.Controls.Add(bchk);
                    }
                }
            }
        }

        private LinkedList InitChartOptions()
        {
            LinkedList _llstDefaultChart = new LinkedList();

            foreach (var item in this.lstChartVariable)
            {
                if (DataUtil.IsNullOrEmptyDataSet(mDSChart))
                    continue;

                LinkedList llstOption = new LinkedList();
                foreach (DataRow dr in this.mDSChart.Tables[0].Rows)
                {
                    string strkey = dr[COLUMN.CODE].ToString();
                    if (item.lstDefaultChart.Contains(strkey))
                    {
                        llstOption.Add(strkey, dr[COLUMN.DESCRIPTION].ToString());

                        if(_llstDefaultChart.Contains(strkey) == false)
                        {
                            _llstDefaultChart.Add(strkey, dr[COLUMN.DESCRIPTION].ToString());
                        }
                    }
                }
                this.lklChartOptions.Add(item.MODEL_CONFIG_RAWID, llstOption);
            }

            return _llstDefaultChart;
        }

        private LinkedList GetChartOptions(LinkedList allChart)
        {
            var data = this.lklChartOptions.GetSerialData();
            LinkedList lklOptions = new LinkedList();
            lklOptions.SetSerialData(data);


            ArrayList keys = allChart.GetKeyList();
            foreach (var item in this.lstChartVariable)
            {
                LinkedList options = (LinkedList)lklOptions[item.MODEL_CONFIG_RAWID];
                if (keys.Count == 0)
                {
                    options.Clear();
                    continue;
                }

                for (int i = options.Count - 1; i >= 0; i--)
                {
                    string key = options.GetKey(i).ToString();
                    if (keys.Contains(key) == false)
                    {
                        options.Remove(key);
                    }
                }
            }

            return lklOptions;
        }

        public void InitializeChart()
        {
            MsgShow("Loading Chart...");
            try
            {
                if (this.lstChartVariable.Count > 0)
                {
                    ArrayList arrEQPID = new ArrayList();
                    ArrayList arrModuleID = new ArrayList();
                    LinkedList llstEQPModule = new LinkedList();
                    List<Task> lstAddChartTasks = new List<Task>();
                    _controlTasks = new List<Task>();

                    ArrayList arrResult = this.ResetChartPanel();
                    int iChart = (int)arrResult[0];
                    int iHeight = (int)arrResult[1];

                    List<DefaultChart> llSPCChartList = new List<DefaultChart>();
                    List<Task> tasks = new List<Task>();

                    LinkedList lklOpts = this.GetChartOptions(this.mllstAllChart);

                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();
                    foreach (var chartVariable in this.lstChartVariable)
                    {
                        string chartId = chartVariable.MODEL_CONFIG_RAWID;

                        var arrData = this.PrepearForDraw(chartVariable.dtParseRawData);
                        arrEQPID = (ArrayList)arrData[0];
                        arrModuleID = (ArrayList)arrData[1];
                        llstEQPModule = (LinkedList)arrData[2];

                        if (arrEQPID.Count == 0 || arrModuleID.Count == 0)
                            continue;

                        DataTable dtToggleInfo = new DataTable();

                        //_dataManager.RawDataTableOriginal = chartVariable.dtParamData;
                        //_dataManager.ParsingRawDataTable = chartVariable.dtParseRawData;

                        //dtToggleInfo = _dataManager.RawDataTableOriginal.Clone();
                        dtToggleInfo = chartVariable.dtParamData.Clone();
                        this.lklToggleInfo.Add(chartId, dtToggleInfo);
                        
                        var lklOpt = (LinkedList)lklOpts[chartId];
                        if (lklOpt != null)
                        {
                            for (int i = lklOpt.Count - 1; i >= 0; i--)
                            {
                                string strKey = lklOpt.GetKey(i).ToString();
                                string strValue = lklOpt.GetValue(i).ToString();
                                DefaultChart newChart = CreateChart(chartId, strKey, strValue, arrEQPID, arrModuleID, llstEQPModule, iChart, iHeight);
                                if (newChart != null)
                                {
                                    Task drawTask = Task.Run(() => { newChart.DrawSPCChart(); });
                                    tasks.Add(drawTask);
                                    llSPCChartList.Add(newChart);
                                }
                            }
                        }
                    }

                    Task.WaitAll(tasks.ToArray());

                    this.AddSPCChartToControls(llSPCChartList);

                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    stopwatch.Stop();
                    LogHandler.ClientLogWrite(string.Format("Process=[CreateChart],Time Spent[{0}]ms", stopwatch.ElapsedMilliseconds));
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                //EESProgressBar.CloseProgress(this);
            }
            finally
            {
                _controlTasks = null;
                EESProgressBar.CloseProgress(this);
            }
        }

        
        #endregion

        #region ::: Override Method
        public override void PageInit()
        {
            GlobalDefinition.IsDeveloping = true;

            if (string.IsNullOrEmpty(this.KeyOfPage))
            {
                this.KeyOfPage = this.GetType().FullName;
            }

            this.FunctionName = FUNC_KEY_MULTI_SPC_CONTROL_CHART_UC;

            this.InitializeCommon();

            //bool bUseComponent = false;

            //try
            //{
            //    bUseComponent = Configuration.GetConfig("configuration/general/componentcondition").GetAttribute("isuse", false);

            //}
            //catch (Exception ex)
            //{
            //    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            //}
            //if (bUseComponent)
            //{
            //      this.InitializeCondition();
            //}


            this.InitializePage();
        }
        

        public override void PageSearch(LinkedList llstCondition)
        {
            DataTable dt = null;
            sChartID = "";
            //filteringPopup = null;
            //isFiltered = false;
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
                //if (this.mChartVariable != null)
                //{
                //    this.mChartVariable.ReleaseChartData();
                //    this.mChartVariable = null;
                //}
                if (this.lstChartVariable != null)
                {
                    foreach (var item in this.lstChartVariable)
                    {
                        item.ReleaseChartData();
                    }

                    this.lstChartVariable.Clear();
                }

                if (this.lklDataSet != null)
                {
                    this.lklDataSet.Clear();
                }

                //MemoryTool.DataTableRelease(ref this._dtOCAPData);
                if (this.lklOCAPData != null)
                {
                    this.lklOCAPData.Clear();
                }

                if(this.lklNormalChart!=null)
                {
                    this.lklNormalChart.Clear();
                }

                if (this.lklToggleInfo != null)
                {
                    this.lklToggleInfo.Clear();
                }

                if (this.dictOcapList == null)
                    this.dictOcapList = new Dictionary<string, List<string>>();
                else
                    this.dictOcapList.Clear();

                //this.mChartVariable = new ChartInterface();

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

                    //dsTempChartID = this._wsSPC.GetSPCModelDatabyChartID(lnkTemp.GetSerialData());
                    dsTempChartID = this._customWsSPC.GetSPCModelDatabyChartIDs(lnkTemp.GetSerialData());

                    if (dsTempChartID != null && dsTempChartID.Tables != null 
                        && dsTempChartID.Tables.Count == 4 
                        && dsTempChartID.Tables[0].Rows.Count > 0 && dsTempChartID.Tables[1].Rows.Count > 0)
                    {
                        this.mSite = dsTempChartID.Tables[0].Rows[0][Definition.DynamicCondition_Condition_key.SITE].ToString();
                        this.mFab = dsTempChartID.Tables[0].Rows[0][Definition.DynamicCondition_Condition_key.FAB].ToString();
                        this.mLineRawID = dsTempChartID.Tables[0].Rows[0][COLUMN.LOCATION_RAWID].ToString();
                        this.mLine = dsTempChartID.Tables[0].Rows[0][Definition.DynamicCondition_Condition_key.LINE].ToString();
                        this.mAreaRawID = dsTempChartID.Tables[0].Rows[0][COLUMN.AREA_RAWID].ToString();
                        this.mArea = dsTempChartID.Tables[0].Rows[0][COLUMN.AREA].ToString();
                        this.mEQPModel = dsTempChartID.Tables[0].Rows[0][COLUMN.EQP_MODEL].ToString();

                        this.ReBuildChartVariable(dsTempChartID);                       
                    }

                    MemoryTool.DataSetRelease(ref dsTempChartID);

                    if (!base.ApplyAuthory(this.bbtnListChart, this.mSite, this.mFab, this.mLine, this.mArea))
                    {
                        MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("GENERAL_NOT_ENOUGHT_SUFFICIENT"), null, null, true);

                        //if (_isDataLimitApplied)
                        //{
                        //    ClearCopyVariable();
                        //}

                        this.InitializePage();
                        return;
                    }
                }
                else
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "请至少选择1个SPC Model进行查询！", null, null);
                    return;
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

                    //if (_isDataLimitApplied)
                    //{
                    //    ClearCopyVariable();
                    //}

                    return;
                }

				//if (this._sOCAPRawIDURL.Length > 0)
				//{
				//    this.mChartVariable.OCAPRawID = this._sOCAPRawIDURL;
				//}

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
        #endregion

        #region ::: Events
        public void bbtnListChart_ButtonClick(string name)
        {
            try
            {
                if (this.lstChartVariable == null || this.lstChartVariable.Any() == false || this.CheckNoChart())
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("INFORMATION_NODATA"));
                    return;
                }
               
                if (name.ToUpper() == Definition.ButtonKey.SELECT_CHART_TO_VIEW)
                {
                    this.ClickButtonChartView();
                }
                else if (name.ToUpper() == "SPC_SHOW_EXCLUDED")
                {
                    this.ChangeToggleVisible();
                }
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
        }

        private void bchk_Click(object sender, System.EventArgs e)
        {
            BCheckBox chk = (BCheckBox)sender;
            if (chk == null) return;
            BaseChart baseChart = null;
            for (int i = 0; i < this.pnlChart.Controls.Count; i++)
            {
                baseChart = (BaseChart)this.pnlChart.Controls[i];
                this.mllstChartSeriesVisibleType.Remove(chk.Text);
                this.mllstChartSeriesVisibleType.Add(chk.Text, chk.Checked);
                baseChart.llstChartSeriesVisibleType = mllstChartSeriesVisibleType;
                baseChart.ChangeSeriesStyle(chk.Text, chk.Checked);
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
                    if (parentControl[i] is BaseChart)
                    {
                        BaseChart baseChart = parentControl[i] as BaseChart;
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

        private BaseChart FindSPCChart(Control ctl)
        {
            Control parentControl = ctl.Parent;
            while (parentControl != null)
            {
                if (parentControl is BaseChart)
                    return parentControl as BaseChart;
                else
                    parentControl = parentControl.Parent;
            }

            return null;
        }

        private void RemoveToggleOn(BaseChart baseChart)
        {
            if(baseChart.ContextMenu != null)
                baseChart.ContextMenu.MenuItems.RemoveByKey("Toggle On");
        }

        private void RemoveToggleOff(BaseChart baseChart)
        {
            if (baseChart.ContextMenu != null)
                baseChart.ContextMenu.MenuItems.RemoveByKey("Toggle Off");
        }

        private void RemoveLinkTraceChart(BaseChart baseChart)
        {
            if (baseChart.ContextMenu != null)
                baseChart.ContextMenu.MenuItems.RemoveByKey("LINK_TRACE_DATA_FDC");
        }

        private void SPCChart_ClickBackground(object sender, MouseEventArgs e)
        {
            BaseChart baseChart = FindSPCChart((Control)sender);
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

                    BaseChart baseChart = FindSPCChart((Control)sender);
                    DataRow dataRow = null;
                    if (baseChart is DefaultChart)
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
                        string chartId = this.GetChartId(baseChart.Title);
                        var mChartVariable = this.lstChartVariable.FirstOrDefault(o => o.MODEL_CONFIG_RAWID == chartId);
                        if (mChartVariable == null)
                            return;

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
                        if (seriesInfo.SeriesData.Columns.Contains(Definition.CHART_COLUMN.DTSOURCEID))
                            iDTSOURCEID = Convert.ToInt32(seriesInfo.SeriesData.Rows[valueIndex][Definition.CHART_COLUMN.DTSOURCEID].ToString());

                        DataTable dtOcap = new DataTable();

                        string sParamTypeCd = baseChart.Name;
                        if (sParamTypeCd != "MET" && sParamTypeCd == "RAW")
                        {
                            this.isRawClick = true;
                            if (valueIndex == _iSEQIdx)
                            {
                                //DataRow dr = this._dataManager.ParsingRawDataTable.Rows[valueIndex];
                                DataRow dr = mChartVariable.dtParseRawData.Rows[valueIndex];
                                if (iDTSOURCEID > 0)
                                {
                                    //SetPropertyModelInfomation(baseChart, dr);
                                    dataRow = dr;
                                }

                                //MemoryTool.DataTableRelease(ref this._dtOCAPData);
                                //this._dtOCAPData = mChartVariable.dtParseRawData.Clone();
                                //this._dtOCAPData.ImportRow(dr);
                                dtOcap = mChartVariable.dtParseRawData.Clone();
                                dtOcap.ImportRow(dr);

                                iValueIndex = valueIndex;
                            }
                            else
                            {
                                //DataRow dr = this._dataManager.ParsingRawDataTable.Rows[_iSEQIdx];
                                DataRow dr = mChartVariable.dtParseRawData.Rows[_iSEQIdx];
                                if (iDTSOURCEID > 0)
                                {
                                    //SetPropertyModelInfomation(baseChart, dr);
                                    dataRow = dr;
                                }

                                //MemoryTool.DataTableRelease(ref this._dtOCAPData);
                                //this._dtOCAPData = ChartVariable.dtParseRawData.Clone();
                                //this._dtOCAPData.ImportRow(dr);
                                dtOcap = mChartVariable.dtParseRawData.Clone();
                                dtOcap.ImportRow(dr);

                                iValueIndex = _iSEQIdx;
                            }
                        }
                        else
                        {
                            if (valueIndex == _iSEQIdx)
                            {
                                this.isRawClick = false;

                                //MemoryTool.DataTableRelease(ref this._dtOCAPData);
                                //this._dtOCAPData = ChartVariable.dtParamData.Clone();
                                dtOcap = mChartVariable.dtParamData.Clone();
                                if (iDTSOURCEID > 0)
                                {
                                    //DataRow[] drOrinigal = this._dataManager.RawDataTableOriginal.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + iDTSOURCEID + "'");
                                    //SetPropertyModelInfomation(baseChart, drOrinigal[0]);
                                    //this._dtOCAPData.ImportRow(drOrinigal[0]);

                                    DataRow[] drOrinigal = mChartVariable.dtParamData.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + iDTSOURCEID + "'");
                                    dtOcap.ImportRow(drOrinigal[0]);
                                    dataRow = drOrinigal[0];
                                }
                                else
                                {
                                    //DataRow drOrinigal = this._dataManager.RawDataTableOriginal.Rows[valueIndex];
                                    //this._dtOCAPData.ImportRow(drOrinigal);

                                    DataRow drOrinigal = mChartVariable.dtParamData.Rows[valueIndex];
                                    dtOcap.ImportRow(drOrinigal);
                                }
                                iValueIndex = valueIndex;
                            }
                            else
                            {
                                this.isRawClick = false;

                                //MemoryTool.DataTableRelease(ref this._dtOCAPData);
                                //this._dtOCAPData = ChartVariable.dtParamData.Clone();
                                dtOcap = mChartVariable.dtParamData.Clone();
                                if (iDTSOURCEID > 0)
                                {
                                    //DataRow[] drOrinigal = this._dataManager.RawDataTableOriginal.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + iDTSOURCEID + "'");
                                    //SetPropertyModelInfomation(baseChart, drOrinigal[0]);
                                    //this._dtOCAPData.ImportRow(drOrinigal[0]);

                                    DataRow[] drOrinigal = mChartVariable.dtParamData.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + iDTSOURCEID + "'");
                                    dtOcap.ImportRow(drOrinigal[0]);
                                    dataRow = drOrinigal[0];
                                }
                                else
                                {
                                    //DataRow drOrinigal = this._dataManager.RawDataTableOriginal.Rows[_iSEQIdx];
                                    //this._dtOCAPData.ImportRow(drOrinigal);

                                    DataRow drOrinigal = mChartVariable.dtParamData.Rows[_iSEQIdx];
                                    dtOcap.ImportRow(drOrinigal);
                                }

                                iValueIndex = _iSEQIdx;
                            }
                        }

                        //if (!propertyGrid.Visible)
                        //{
                        //    this.InvokeMoreInfomation(baseChart);
                        //}

                        seriesInfo.IsCustomToolTip = true;
                        seriesInfo.IsVisibleToolTip = false;

                        _stt = baseChart.seriesToolTip;

                        this.CreateToolTip(strCol, strValue, baseChart.NAME, dtOcap, mChartVariable, baseChart, dataRow);
                        baseChart.SPCChart.DefaultToolTipInfo = _stt;

                        string sTooltip = baseChart.seriesToolTip.GetToolTip(dtOcap.Rows[0]);
                        baseChart.SPCChart.CustomToolTipContent(sender, sTooltip, s, valueIndex, e);

                        baseChart.DtOCAPData = dtOcap;
                        baseChart.iValueIndex = this.iValueIndex;
                    }

                    #endregion
                }
                else if(e.Button == MouseButtons.Right)
				{
                    BaseChart baseChart = FindSPCChart((Control)sender);
                    string chartId = this.GetChartId(baseChart.Title);
                    var data = this.lstChartVariable.FirstOrDefault(o => o.MODEL_CONFIG_RAWID == chartId);
                    this._currentChart = new CustomChartData()
                    {
                        ChartControl = baseChart,
                        ChartVariable = data
                    };

                    MenuItem[] menus = new MenuItem[]
                    {
                        new MenuItem(CUSTOM_CONTEXT_MENU_CALC, new EventHandler(ChartMenuClick)),
                        new MenuItem(CUSTOM_CONTEXT_MENU_CONFIG, new EventHandler(ChartMenuClick)),
                        new MenuItem(CUSTOM_CONTEXT_MENU_RAWDATA, new EventHandler(ChartMenuClick)),
                        new MenuItem(CUSTOM_CONTEXT_MENU_ANNOTATE, new EventHandler(ChartMenuClick)),
                        new MenuItem(CUSTOM_CONTEXT_MENU_FIND_ANNOTATE, new EventHandler(ChartMenuClick)),
                        new MenuItem(CUSTOM_CONTEXT_MENU_LINK, new EventHandler(ChartMenuClick))
                    };
                    
                    baseChart.ContextMenu = new ContextMenu(menus);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                iValueIndex = -1;
            }

        }

        

        private void ToggleOn(System.Object sender, System.EventArgs e)
        {
            BaseChart baseChart = FindSPCChart((Control)sender);
            ChangeToggleValue("N", baseChart);
        }

        private void ToggleOff(System.Object sender, System.EventArgs e)
        {
            BaseChart baseChart = FindSPCChart((Control)sender);
            ChangeToggleValue("Y", baseChart);
        }

        private void ChangeToggleValue(string value, BaseChart baseChart)
        {
            string chartId = this.GetChartId(baseChart.Title);
            var dtToggleInfo = (DataTable)this.lklToggleInfo[chartId];
            var mChartVariable = this.lstChartVariable.FirstOrDefault(o => o.MODEL_CONFIG_RAWID == chartId);
            if (DataUtil.IsNullOrEmptyDataTable(dtToggleInfo) || mChartVariable == null)
                return;

            string seq_index = ((DataSet)clickedSeries.DataSource).Tables[0].Rows[clickedIndex]["X"].ToString();

            DataRow[] drSelected = clickedChart.dtDataSource.Select(Definition.COL_SEQ_INDEX + " = '" + seq_index + "'");

            //DataRow[] drOrignal = _dataManager.RawDataTableOriginal.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + drSelected[0][Definition.CHART_COLUMN.DTSOURCEID] + "'");
            DataRow[] drOrignal = mChartVariable.dtParamData.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + drSelected[0][Definition.CHART_COLUMN.DTSOURCEID] + "'");

            if (drSelected.Length > 0)
            {
                string dtSourceID = drOrignal[0][Definition.CHART_COLUMN.DTSOURCEID].ToString();
                //DataRow[] rawDr = clickedChart.dtDataSource.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + dr[0][Definition.CHART_COLUMN.DTSOURCEID] + "'");

                switch (drOrignal[0][Definition.CHART_COLUMN.TABLENAME].ToString())
                {
                    case Definition.TableName.USERNAME_DATA_SHORT:
                        //case Definition.TableName.USERNAME_TEMPDATA_SHORT:                                                                    

                        DataRow[] rawDr = dtToggleInfo.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + drOrignal[0][Definition.CHART_COLUMN.DTSOURCEID] + "'");

                        if (rawDr.Length > 0)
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
                BaseChart baseChart = (BaseChart)this.pnlChart.Controls[i];
                DataRow[] dr = baseChart.dtDataSource.Select(Definition.CHART_COLUMN.DTSOURCEID + " = '" + dtSourceId + "'");

                if (dr.Length > 0)
                {
                    foreach (DataRow row in dr)
                    {
                        row[Definition.COL_TOGGLE_YN] = toggleYN;
                    }
                }
            }
        }


        //private bool IsToggleInformationChanged()
        //{
        //    int iDTSourceId = dtToggleInfo.Columns.IndexOf(Definition.CHART_COLUMN.DTSOURCEID);
        //    int iToggleYN = dtToggleInfo.Columns.IndexOf(Definition.COL_TOGGLE_YN);
        //    int iDtSourceIdOrigin = this._dataManager.RawDataTableOriginal.Columns.IndexOf(Definition.CHART_COLUMN.DTSOURCEID);
        //    int iToggleYNOrigin = this._dataManager.RawDataTableOriginal.Columns.IndexOf(Definition.COL_TOGGLE_YN);
        //    Dictionary<string, string> dictionary = new Dictionary<string, string>();

        //    for (int i = 0; i < dtToggleInfo.Rows.Count; i++)
        //    {
        //        dictionary.Add(dtToggleInfo.Rows[i][iDTSourceId].ToString(), dtToggleInfo.Rows[i][iToggleYN].ToString());
        //    }
        //    for (int i = 0; i < this._dataManager.RawDataTableOriginal.Rows.Count; i++)
        //    {
        //        string sKey = this._dataManager.RawDataTableOriginal.Rows[i][iDtSourceIdOrigin].ToString();
        //        string sToggleYN = string.Empty;

        //        if (dictionary.ContainsKey(sKey))
        //        {
        //            dictionary.TryGetValue(sKey, out sToggleYN);
        //            if (string.IsNullOrEmpty(sToggleYN)) sToggleYN = "N";

        //            if (sToggleYN != this._dataManager.RawDataTableOriginal.Rows[i][iToggleYNOrigin].ToString())
        //            {
        //                return true;
        //            }
        //        }
        //    }

        //    dictionary.Clear();
        //    dictionary = null;
        //    return false;
        //}

        private void ChangeToggleVisible()
        {
            //if (IsToggleInformationChanged())
            //{
            //    if (DialogResult.Yes != MSGHandler.DialogQuestionResult("SPC_INFO_NOT_SAVE_TOGGLE_INFO", new string[] { "" }, MessageBoxButtons.YesNo))
            //        return;
            //}

            this.includingToggleData = true;
            this.PROC_DataBinding();
        }

        private void ClickButtonChartView()
        {
            //if (IsToggleInformationChanged())
            //{
            //    if (DialogResult.Yes != MSGHandler.DialogQuestionResult("SPC_INFO_NOT_SAVE_TOGGLE_INFO", new string[] { "" }, MessageBoxButtons.YesNo))
            //        return;
            //}

            BISTel.eSPC.Page.Common.Popup.ChartViewSelectedPopup chartViewPop = new BISTel.eSPC.Page.Common.Popup.ChartViewSelectedPopup();
            chartViewPop.URL = this.URL;
            chartViewPop.SessionData = this.sessionData;
            chartViewPop.DataSetChart = mDSChart;   
            chartViewPop.llstDefaultChart = this.mllstAllChart;
            chartViewPop.InitializePopup();
            DialogResult result = chartViewPop.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                //EESProgressBar.ShowProgress(this, "DRAWING CHART", false);
                this.mllstAllChart.Clear();
                this.mllstAllChart = chartViewPop.llstResultListChart;
                this.includingToggleData = false;
                //CommonPageUtilUsingThread.DeleteToggleOffData(this.ChartVariable.dtParamData);
                //CommonPageUtilUsingThread.DeleteToggleOffData(this.ChartVariable.dtParseRawData);
                this.lklToggleInfo.Clear();
                this.InitializeChartSeriesVisibleType();
                this.InitializeChart();

                chartViewPop.Dispose();
            }
        }
       
        #endregion

        #region ::: Private
        private string MakeTitle(string dataTypeDes, string modelName, string chartId)
        {
            if (string.IsNullOrEmpty(dataTypeDes) || string.IsNullOrEmpty(modelName) || string.IsNullOrEmpty(chartId))
                return string.Empty;
            else
                return string.Format("{0} ({1}:{2})", dataTypeDes, modelName, chartId);
        }

        private string GetChartId(string title)
        {
            if (string.IsNullOrEmpty(title) == false)
            {
                var arrTitle = title.Split(':');
                if (arrTitle.Length == 2)
                {
                    int iLen = arrTitle[1].Length;
                    if (iLen > 1)
                        return arrTitle[1].Substring(0, iLen - 1);
                }
            }
            return string.Empty;
        }

        private LinkedList GetConditionData()
        {
            LinkedList lklConditionData = new LinkedList();
            lklConditionData.Add("Site", this.mSite);
            lklConditionData.Add("Fab", this.mFab);
            lklConditionData.Add("LineRawID", this.mLineRawID);
            lklConditionData.Add("Line", this.mLine);
            lklConditionData.Add("AreaRawID", this.mAreaRawID);
            lklConditionData.Add("Area", this.mArea);
            lklConditionData.Add("EQPModel", this.mEQPModel);

            return lklConditionData;
        }

        private DefaultChart CreateChart(string chartId, string strKey, string strValue, ArrayList arrEQPID, ArrayList arrModuleID, LinkedList llstEQPModule, int iChart, int iHeight)
        {
            var chartVar = this.lstChartVariable.FirstOrDefault(o => o.MODEL_CONFIG_RAWID == chartId);
            if (chartVar == null)
                return null;

            var dataManager = new SourceDataManager();
            dataManager.RawDataTableOriginal = chartVar.dtParamData;
            dataManager.ParsingRawDataTable = chartVar.dtParseRawData;

            DefaultChart chartBase = new DefaultChart(dataManager);

            chartBase.ClearChart();
            chartBase.ChartVariable = chartVar;
            chartBase.lklCondition = this.GetConditionData();
            chartBase.llstSearchCondition = this.mllstSearchCondition;
            chartBase.llstChartSearchData = this.mllstChartSearchData;
            if( this.dictOcapList.TryGetValue(chartId,out List<string> lstArr))
            {
                chartBase.ListOCAPRawId = lstArr;
            }
            chartBase.Title = this.MakeTitle(strValue, chartVar.SPC_MODEL, chartId);
            chartBase.Name = strKey;
            if (this.dictParamTypeCd.TryGetValue(chartId, out string paramType))
                chartBase.ParamTypeCD = paramType;
            chartBase.GroupVisible = false;

            chartBase.Pagekey = PAGE_KEY_MULTI_SPC_CONTROL_CHART_UC;
            chartBase.Itemkey = Definition.CHART_BUTTON.CHART_DEFAULT;
            chartBase.SPCChartTitlePanel.Name = strKey;
            chartBase.Height = iHeight;
            chartBase.URL = this.URL;
            chartBase.sessionData = this.sessionData;

            if (iChart == 1)
            {
                chartBase.Dock = System.Windows.Forms.DockStyle.Fill;
            }
            else
            {
                chartBase.Dock = System.Windows.Forms.DockStyle.Top;
            }

            //chartBase.ContextMenu = this.bbtnListChart.ContextMenu;
            chartBase.ParentControl = this.pnlChart;
            chartBase.StartDateTime = ChartVariable.dateTimeStart;
            chartBase.EndDateTime = ChartVariable.dateTimeEnd;
            chartBase.ARREQPID = arrEQPID;
            chartBase.ARRMODULEID = arrModuleID;
            chartBase._llstEQPModule = llstEQPModule;
            chartBase.SettingXBarInfo(strKey, Definition.CHART_COLUMN.TIME, chartVar.lstRawColumn, mllstChartSeriesVisibleType);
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
                    ll.Add(Definition.COL_MODEL_CONFIG_RAWID, chartId);
                    ll.Add(Definition.COL_CHART_TYPE, chartType);
                    ll.Add(Definition.COL_PM_CALC_START_DTTS, ChartVariable.dateTimeStart);
                    ll.Add(Definition.COL_PM_CALC_END_DTTS, ChartVariable.dateTimeEnd);

                    // Query
                    DataSet ds = this._customWsSPC.GetSPCReCalculationAfterPM(ll.GetSerialData());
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

        private void AddSPCChartToControls(List<DefaultChart> llSPCChartList)
        {
            foreach (DefaultChart baseChart in llSPCChartList)
            {
                baseChart.SPCChart.DefaultToolTipInfo = _stt;

                this.AddSPCChartCursorTool(baseChart);

                this.pnlChart.Controls.Add(baseChart);
            }
        }

        private void AddSPCChartCursorTool(DefaultChart chartBase)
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

        private void InitializeCode()
        {
            LinkedList lk = new LinkedList();
            lk.Add(Definition.CONDITION_KEY_CATEGORY, Definition.CODE_CATEGORY_CONTROL_CHART);
            lk.Add(Definition.CONDITION_KEY_USE_YN, "Y");
            this.mDSChart = this._customWsSPC.GetCodeDataByte(lk.GetSerialData());
        }

        private void RefreshTogglePoint()
        {
            for (int i = 0; i < this.pnlChart.Controls.Count; i++)
            {
                BaseChart baseChart = (BaseChart)this.pnlChart.Controls[i];

                baseChart.SPCChart.PointCrossLine.PointHighLightOff();

                List<SeriesInfo> siList = new List<SeriesInfo>();
                List<List<int>> indexLists = new List<List<int>>();
                for (int j = 0; j < baseChart.SPCChart.Chart.Series.Count; j++)
                {
                    if (!IsToggleFlagNeeded(baseChart, baseChart.SPCChart.Chart.Series[j], ""))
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

        private bool IsToggleFlagNeeded(BaseChart baseChart, Series s, string paramTypeCD)
        {
            string seriesName = s.Title;

            if (paramTypeCD == "MET" &&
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
        private string GetToggleInformation(BaseChart baseChart, int seqIndex)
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

        private string GetToggleInformation(BaseChart baseChart, Series s, int valueIndexOfSeries)
        {
            string seq_index = ((DataSet)s.DataSource).Tables[0].Rows[valueIndexOfSeries]["X"].ToString();

            return GetToggleInformation(baseChart, int.Parse(seq_index));
        }

        private void HighlightOnPoint(BaseChart baseChart, List<SeriesInfo> siList, List<List<int>> indexLists, Color color)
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

        private void ReBuildChartVariable(DataSet dsTempChartID)
        {
            if (this.lstChartVariable == null)
                this.lstChartVariable = new List<ChartInterface>();
            else
                this.lstChartVariable.Clear();

            if (this.dictParamTypeCd == null)
                this.dictParamTypeCd = new Dictionary<string, string>();
            else
                this.dictParamTypeCd.Clear();

            if (DataUtil.IsNullOrEmptyDataSet(dsTempChartID) == false)
            {
                if (DataUtil.IsNullOrEmptyDataTable(dsTempChartID.Tables[1]) == false)
                {
                    for (int i = 0; i < dsTempChartID.Tables[1].Rows.Count; i++)
                    {
                        string chartId = dsTempChartID.Tables[1].Rows[i][COLUMN.RAWID].ToString();
                        string modelRawId = dsTempChartID.Tables[1].Rows[i][COLUMN.MODEL_RAWID].ToString();

                        DataRow row = dsTempChartID.Tables[0].Select(string.Format("{0}='{1}'", COLUMN.MODEL_RAWID, modelRawId)).FirstOrDefault();
                        if (row == null)
                            continue;

                        var mChartVariable = new ChartInterface();
                        mChartVariable.LINE = this.mLine;
                        mChartVariable.AREA = this.mArea;
                        mChartVariable.SPC_MODEL = row[COLUMN.SPC_MODEL_NAME].ToString();
                        mChartVariable.SPC_MODEL_RAWID = row[COLUMN.MODEL_RAWID].ToString();
                        //this.mParamTypeCd = dsTempChartID.Tables[1].Rows[0][COLUMN.PARAM_TYPE_CD].ToString();
                        mChartVariable.PARAM_ALIAS = dsTempChartID.Tables[1].Rows[i][COLUMN.PARAM_ALIAS].ToString();
                        DataRow dr = dsTempChartID.Tables[2].Select(string.Format("{0}='{1}'", COLUMN.MODEL_CONFIG_RAWID, chartId)).FirstOrDefault();
                        if (dr != null)
                        {
                            mChartVariable.DEFAULT_CHART = dr[COLUMN.DEFAULT_CHART_LIST].ToString();
                            mChartVariable.lstDefaultChart = CommonPageUtil.DefaultChartSplit(mChartVariable.DEFAULT_CHART);
                        }
                        mChartVariable.MAIN_YN = dsTempChartID.Tables[1].Rows[i][COLUMN.MAIN_YN].ToString();
                        mChartVariable.MODEL_CONFIG_RAWID = chartId;
                        mChartVariable.RESTRICT_SAMPLE_DAYS = "";
                        mChartVariable.EQP_MODEL = row[COLUMN.EQP_MODEL].ToString();

                        this.lstChartVariable.Add(mChartVariable);

                        string paramTypeCD = dsTempChartID.Tables[1].Rows[i][COLUMN.PARAM_TYPE_CD].ToString();
                        if (this.dictParamTypeCd.ContainsKey(chartId) == false)
                        {
                            this.dictParamTypeCd.Add(chartId, paramTypeCD);
                        }
                    }
                }
            }
        }

        private void PROC_DataBinding()
        {
            try
            {
                EESProgressBar.ShowProgress(this, this.mMHandler.GetMessage(Definition.LOADING_DATA), true);

                LinkedList lnkTemp = new LinkedList();
                lnkTemp.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sChartID);
                DataSet dsTemp = _customWsSPC.GetUseNormalValuebyChartIDs(lnkTemp.GetSerialData());
                if (DataUtil.IsNullOrEmptyDataSet(dsTemp) == false)
                {
                    if(DataUtil.IsNullOrEmptyDataTable(dsTemp.Tables[0]) == false)
                    {
                        foreach (DataRow dr in dsTemp.Tables[0].Rows)
                        {
                            if (this.lklNormalChart.Contains(dr["RAWID"].ToString()) == false)
                            {
                                this.lklNormalChart.Add(dr["RAWID"].ToString(), dr["USE_NORMAL"].ToString().Equals(Definition.YES));
                            }
                        }
                    }
                }

                bool noOcapDataFlag = true;
                //Stopwatch stopwatch = new Stopwatch();
                foreach (var mChartVariable in this.lstChartVariable)
                {
                    //stopwatch.Restart();

                    if (this.mStartTime.Length == 0 && mChartVariable != null)
                        this.mStartTime = CommonPageUtil.StartDate(mChartVariable.dateTimeStart.ToString(Definition.DATETIME_FORMAT));

                    if (this.mEndTime.Length == 0 && mChartVariable != null)
                        this.mEndTime = CommonPageUtil.EndDate(mChartVariable.dateTimeEnd.ToString(Definition.DATETIME_FORMAT));

                    this.mllstChartSearchData.Clear();
                    this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.START_DTTS, this.mStartTime);
                    this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.END_DTTS, this.mEndTime);
                    this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID, mChartVariable.MODEL_CONFIG_RAWID);

                    this.dictParamTypeCd.TryGetValue(mChartVariable.MODEL_CONFIG_RAWID, out string sParamTypeCd);
                    if (sParamTypeCd == "MET" || mApplyRestric == true)
                    {
                        AsyncCallHandler ach = new AsyncCallHandler(EESProgressBar.AsyncCallManager);
                        object objDataSet = ach.SendWait(_customWsSPC, "GetMultiSPCControlChartData", new object[] { mllstChartSearchData.GetSerialData() });
                        if (objDataSet != null)
                        {
                            //MemoryTool.DataSetRelease(ref this._ds);
                            //this._ds = (DataSet)objDataSet;
                            DataSet ds = (DataSet)objDataSet;
                            if(this.lklDataSet.Contains(mChartVariable.MODEL_CONFIG_RAWID))
                            {
                                var d = (DataSet)this.lklDataSet[mChartVariable.MODEL_CONFIG_RAWID];
                                MemoryTool.DataSetRelease(ref d);
                                this.lklDataSet[mChartVariable.MODEL_CONFIG_RAWID] = ds;
                            }
                            else
                            {
                                this.lklDataSet.Add(mChartVariable.MODEL_CONFIG_RAWID, ds);
                            }

                            DataBind(mChartVariable, ds, ref noOcapDataFlag);
                        }
                        else
                        {
                            //MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("INFORMATION_NODATA"));

                            //if (_isDataLimitApplied)
                            //{
                            //    ClearCopyVariable();
                            //}

                            this.Focus();
                        }
                    }
                    else
                    {
                        _isPassedComp = this._customWsSPC.IsPassedCompress(mllstChartSearchData.GetSerialData());
                        //修复BUG
                        var d = (DataSet)this.lklDataSet[mChartVariable.MODEL_CONFIG_RAWID];
                        DataBind(mChartVariable, d, ref noOcapDataFlag);
                    }


                    //LogHandler.ClientLogWrite(string.Format("Process=[Searching],SPC Model Name=[{0}],Period=[{1}]days,ChartID=[{2}],ParamTypeCD=[{3}],Time Spent[{4}]ms",
                    //    mChartVariable.SPC_MODEL, 
                    //    mChartVariable.dateTimeEnd.Subtract(mChartVariable.dateTimeStart).Days,
                    //    mChartVariable.MODEL_CONFIG_RAWID,
                    //    sParamTypeCd,
                    //    stopwatch.ElapsedMilliseconds));

                    //stopwatch.Stop();
                }

                if (noOcapDataFlag)
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("INFORMATION_NODATA"));
                    this.Focus();
                }

                this.InitializePage();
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
                GC.Collect();
                GC.WaitForPendingFinalizers();
                EESProgressBar.CloseProgress(this);
            }
        }

        private void DataBind(ChartInterface mChartVariable , DataSet _ds,ref bool flag)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            CreateChartDataTable _createChartDT = new CreateChartDataTable();
            DataTable mDTChartData = new DataTable();
            DataTable mDTParsingData = new DataTable();
            DataTable mDTParsingRawData = new DataTable();
            DataSet mDTParsingDataSet = new DataSet();
            DataSet dsParsingDataOriginal = new DataSet();

            //if (DataUtil.IsNullOrEmptyDataSet(_ds))
            //{
            //    EESProgressBar.CloseProgress(this);
            //    //MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("INFORMATION_NODATA"));
            //    this.Focus();
            //}

            this.dictParamTypeCd.TryGetValue(mChartVariable.MODEL_CONFIG_RAWID, out string sParamTypeCd);
            if(sParamTypeCd == "MET")
            {
                if (this.mllstChartSearchData.Contains(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST))
                {
                    this.mllstChartSearchData.Remove(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST);
                }

                this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST, getCustomContext(mChartVariable));
                //how to improve_1
                LogHandler.ClientLogWrite("DataBind_CLOBnBLOBParsingRaw_Begin");
                //mDTParsingData = BISTel.eSPC.Custom.Page.Common.Class.CommonPageUtilUsingThread.CLOBnBLOBParsing(_ds, mllstChartSearchData, false, false, includingToggleData);
                mDTParsingData = BISTel.eSPC.Page.Common.CommonPageUtilUsingThread.CLOBnBLOBParsing(_ds, mllstChartSearchData, false, false, includingToggleData);
                LogHandler.ClientLogWrite("DataBind_CLOBnBLOBParsingRaw_End");
                if (DataUtil.IsNullOrEmptyDataTable(mDTParsingData))
                {
                    //EESProgressBar.CloseProgress(this);
                    //MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));

                    //if (_isDataLimitApplied)
                    //{
                    //    ClearCopyVariable();
                    //}
                }
                else
                {
                    flag = false;
                    mDTChartData = DataUtil.DataTableImportRow(mDTParsingData.Select(null, Definition.CHART_COLUMN.TIME));
                }
            }
            else
            {
                if (mApplyRestric)
                {
                    if (this.mllstChartSearchData.Contains(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST))
                    {
                        this.mllstChartSearchData.Remove(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST);
                    }

                    this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST, getCustomContext(mChartVariable));

                    EESProgressBar.ShowProgress(this, "DRAWING CHART...Can't Cancel!!!", false);
                    LogHandler.ClientLogWrite("DataBind_CLOBnBLOBParsingRaw_Begin");
                    //dsParsingDataOriginal = BISTel.eSPC.Custom.Page.Common.Class.CommonPageUtilUsingThread.CLOBnBLOBParsingRaw(_ds, mllstChartSearchData, false, includingToggleData, this.mApplyRestric, mStartTime, mEndTime, _isPassedComp);
                    dsParsingDataOriginal = BISTel.eSPC.Page.Common.CommonPageUtilUsingThread.CLOBnBLOBParsingRaw(_ds, mllstChartSearchData, false, includingToggleData, this.mApplyRestric, mStartTime, mEndTime, _isPassedComp);
                    LogHandler.ClientLogWrite("DataBind_CLOBnBLOBParsingRaw_End");
                    if (DataUtil.IsNullOrEmptyDataSet(dsParsingDataOriginal))
                    {
                        //EESProgressBar.CloseProgress(this);
                        //MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));

                        //if (_isDataLimitApplied)
                        //{
                        //    ClearCopyVariable();
                        //}

                        return;
                    }
                    else
                    {
                        flag = false;
                    }

                    mDTChartData = dsParsingDataOriginal.Tables[0];   //DATA, TEMPDATA, SUMTEMP
                    mDTParsingRawData = dsParsingDataOriginal.Tables["RAWDATA"];
                }
                else
                {
                    if (this.mllstChartSearchData.Contains(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST))
                    {
                        this.mllstChartSearchData.Remove(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST);
                    }

                    this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST, getCustomContext(mChartVariable));

                    EESProgressBar.ShowProgress(this, "DRAWING CHART...Can't Cancel!!!", false);
                    LogHandler.ClientLogWrite("DataBind_CLOBnBLOBParsingRaw_Begin");
                    //dsParsingDataOriginal = BISTel.eSPC.Custom.Page.Common.Class.CommonPageUtilUsingThread.CLOBnBLOBParsingRaw(_ds, mllstChartSearchData, false, includingToggleData, this.mApplyRestric, mStartTime, mEndTime, _isPassedComp);
                    dsParsingDataOriginal = BISTel.eSPC.Page.Common.CommonPageUtilUsingThread.CLOBnBLOBParsingRaw(_ds, mllstChartSearchData, false, includingToggleData, this.mApplyRestric, mStartTime, mEndTime, _isPassedComp);
                    LogHandler.ClientLogWrite("DataBind_CLOBnBLOBParsingRaw_End");
                    if (DataUtil.IsNullOrEmptyDataSet(dsParsingDataOriginal) && mChartVariable.CHART_PARENT_MODE == CHART_PARENT_MODE.MODELING)
                    {
                        DataSet DTTSTemp = this._customWsSPC.GetLastTRXDataDTTs(mChartVariable.MODEL_CONFIG_RAWID);

                        string temp = "";
                        foreach (DataRow dr in DTTSTemp.Tables[0].Rows)
                        {
                            temp = dr[0].ToString();
                        }

                        if (temp.Length != 0)
                        {
                            flag = false;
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
                            //dsParsingDataOriginal = BISTel.eSPC.Custom.Page.Common.Class.CommonPageUtilUsingThread.CLOBnBLOBParsingRaw(_ds, mllstChartSearchData, false, includingToggleData, this.mApplyRestric, mStartTime, mEndTime, _isPassedComp);
                            dsParsingDataOriginal = BISTel.eSPC.Page.Common.CommonPageUtilUsingThread.CLOBnBLOBParsingRaw(_ds, mllstChartSearchData, false, includingToggleData, this.mApplyRestric, mStartTime, mEndTime, _isPassedComp);
                        }
                        else
                        {
                            //EESProgressBar.CloseProgress(this);
                            //MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));
                            return;
                        }
                    }

                    if (DataUtil.IsNullOrEmptyDataSet(dsParsingDataOriginal))
                    {
                        //EESProgressBar.CloseProgress(this);
                        //MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));

                        //if (_isDataLimitApplied)
                        //{
                        //    ClearCopyVariable();
                        //}

                        return;
                    }
                    else
                    {
                        flag = false;
                    }

                    mDTChartData = dsParsingDataOriginal.Tables[0];   //DATA, TEMPDATA, SUMTEMP
                    mDTParsingRawData = dsParsingDataOriginal.Tables["RAWDATA"];

                    if (mChartVariable.CHART_PARENT_MODE == CHART_PARENT_MODE.MODELING)
                    {
                        mChartVariable.DEFAULT_CHART = mDTChartData.Rows[0][COLUMN.DEFAULT_CHART_LIST].ToString();
                    }
                }
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();

            if (DataUtil.IsNullOrEmptyDataTable(mDTChartData))
            {
                //this.MsgClose();
                //MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));

                //if (_isDataLimitApplied)
                //{
                //    ClearCopyVariable();
                //}
            }
            else
            {
                flag = false;
                //mDTParsingData.Dispose();
                MemoryTool.DataTableRelease(ref mDTParsingData);

                /*SPC-1605, Data 수 확인하여 사용자에게 Limit 알림 시작*/
                //if (_isDataLimitApplied)
                //{
                //    int dataCount = GetRawDataCount(mDTChartData);
                //    int dataCountLimit = mInitialization.GetDataCountLimit(Definition.PAGE_KEY_SPC_CONTROL_CHART_UC); //xml 속성값이 없으면 -1 반환.

                //    if (dataCountLimit >= 0 && dataCount > dataCountLimit)
                //    {
                //        DialogResult dialogResult = MSGHandler.DialogQuestionResult("SPC_INFO_CHART_DATA_COUNT_LIMIT",
                //            new string[] { string.Format("{0:n0}", dataCountLimit), string.Format("{0:n0}", dataCount) },
                //            MessageBoxButtons.YesNo);

                //        if (dialogResult == DialogResult.No)
                //        {
                //            GetCopyVariableForDataCountLimit();
                //            ClearCopyVariable();
                //            return;
                //        }
                //        else
                //        {
                //            ClearCopyVariable();
                //        }
                //    }
                //}

                List<string> rawIDs = new List<string>();
                DataSet _dsOcapComment = new DataSet();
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

                    var llstTmpOcapComment = new LinkedList();
                    llstTmpOcapComment.Add(Definition.CONDITION_KEY_OOC_TRX_SPC_RAWID, rawIDs.ToArray());

                    if (this.dictOcapList.ContainsKey(mChartVariable.MODEL_CONFIG_RAWID) == false)
                        this.dictOcapList.Add(mChartVariable.MODEL_CONFIG_RAWID, rawIDs);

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

                    //_dsOcapComment = _wsSPC.GetOCAPCommentList_New(baData);
                    LogHandler.ClientLogWrite("DataBind_GetOCAPCommentList_New_Begin");
                    //how to improve_2
                    this._customWsSPC.GetOCAPCommentList_NewCompleted -= _wsSPC_GetOCAPCommentList_NewCompleted;
                    this._customWsSPC.GetOCAPCommentList_NewCompleted += _wsSPC_GetOCAPCommentList_NewCompleted;
                    this._customWsSPC.GetOCAPCommentList_NewAsync(baData);
                }

                //this._isNormalChart = _wsSPC.GetUseNormalValuebyChartID(this.mllstChartSearchData.GetSerialData());              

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

                //if (_dsOcapComment != null)
                //    mChartVariable.dtOCAP = _dsOcapComment.Tables[0];

                if (mDTChartData != null) mDTChartData.Dispose();
                if (_createChartDT != null) _createChartDT = null;
            }
            //this.InitializePage();

            LogHandler.ClientLogWrite(string.Format("Process=[DataBind],SPC Model Name=[{0}],ChartID=[{1}],ParamTypeCD=[{2}],Data Count=[{3}],Time Spent[{4}]ms",
                        mChartVariable.SPC_MODEL,
                        mChartVariable.MODEL_CONFIG_RAWID,
                        sParamTypeCd,
                        mChartVariable.dtParamData.Rows.Count,
                        stopwatch.ElapsedMilliseconds));
            stopwatch.Stop();

        }

        private void _wsSPC_GetOCAPCommentList_NewCompleted(object sender, eSPCCustomWebService.GetOCAPCommentList_NewCompletedEventArgs e)
        {
            LogHandler.ClientLogWrite("DataBind_GetOCAPCommentList_New_End");
            try
            {
                DataSet ds = e.Result;
                if (DataUtil.IsNullOrEmptyDataSet(ds) == false)
                {
                    if (DataUtil.IsNullOrEmptyDataTable(ds.Tables[0]) == false)
                    {
                        string rawId = ds.Tables[0].Rows[0][COLUMN.RAWID].ToString();
                        foreach (var item in this.dictOcapList)
                        {
                            if (item.Value.Contains(rawId))
                            {
                                var mChartVariable = this.lstChartVariable.FirstOrDefault(o => o.MODEL_CONFIG_RAWID == item.Key);
                                if (mChartVariable != null)
                                {
                                    mChartVariable.dtOCAP = ds.Tables[0];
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

        private string getCustomContext(ChartInterface mChartVariable)
        {
            StringBuilder sb = new StringBuilder();
            //sb.AppendFormat(" TIME >='{0}' AND TIME <='{1}'", this.mStartTime,this.mEndTime);         
            if (mChartVariable.MAIN_YN.Equals("Y") && !DataUtil.IsNullOrEmptyDataTable(this.mDTCustomContext))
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

        private ArrayList ResetChartPanel()
        {
            ArrayList result = new ArrayList();

            int iChart = 0;
            foreach (var chartVariable in this.lstChartVariable)
            {
                var lklOpt = (LinkedList)this.lklChartOptions[chartVariable.MODEL_CONFIG_RAWID];
                if (lklOpt != null)
                {
                    iChart = iChart + lklOpt.Count;
                }
            }
            result.Add(iChart);

            int iHeight = 300;
            if (iChart == 1)
            {
                iHeight = this.pnlChart.Height;
            }
            else if (iChart > 1)
            {
                iHeight = this.pnlChart.Height / 2;
                this.pnlChart.Height = iChart * iHeight;
            }

            result.Add(iHeight);

            for (int idxCtlCnt = this.pnlChart.Controls.Count - 1; idxCtlCnt >= 0; idxCtlCnt--)
            {
                if (this.pnlChart.Controls[idxCtlCnt].GetType() == typeof(DefaultChart))
                {
                    ((DefaultChart)this.pnlChart.Controls[idxCtlCnt]).Dispose();
                }
            }

            this.pnlChart.Controls.Clear();
            return result;
        }

        private ArrayList PrepearForDraw(DataTable dtParseRawData)
        {
            ArrayList result = new ArrayList();

            ArrayList arrEQPID = new ArrayList();
            ArrayList arrModuleID = new ArrayList();
            LinkedList llstEQPModule = new LinkedList();

            for (int i = 0; i < dtParseRawData.Rows.Count; i++)
            {
                string strEQPIDTemp = dtParseRawData.Rows[i][Definition.CHART_COLUMN.EQP_ID].ToString();
                string strModuleIDTemp = dtParseRawData.Rows[i][Definition.CHART_COLUMN.MODULE_ALIAS].ToString();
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

            result.Add(arrEQPID);
            result.Add(arrModuleID);
            result.Add(llstEQPModule);

            return result;
        }

        private void CreateToolTip(string strCol, string strValue, string chartName, DataTable dtData, ChartInterface mChartVariable, BaseChart baseChart, DataRow row)
        {
            LinkedList llstChartSeries = new LinkedList();
            _stt.Clear();

            string _sEQPID = "-";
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

                var lklOpt = (LinkedList)this.lklChartOptions[mChartVariable.MODEL_CONFIG_RAWID];

                if (lklOpt.Contains(chartName))
                {
                    llstChartSeries = CommonChart.GetChartSeries(chartName, mChartVariable.lstRawColumn);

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

                bool isNormal = (bool)this.lklNormalChart[mChartVariable.MODEL_CONFIG_RAWID];
                if (isNormal && chartName == Definition.CHART_TYPE.RAW)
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

                string[] ids;
                ArrayList splitedIDs = new ArrayList();

                switch (baseChart.NAME)
                {
                    case Definition.CHART_TYPE.RAW:
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.RAW].ToString();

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
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.MEAN].ToString();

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
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.RANGE].ToString();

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
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.STDDEV].ToString();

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
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.MA].ToString();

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
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.MSD].ToString();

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
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.MR].ToString();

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
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.EWMAMEAN].ToString();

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
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.EWMARANGE].ToString();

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
                        //dataInfo.VALUE = row[Definition.CHART_COLUMN.EWMASTDDEV].ToString();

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
                string _sOCAPComment = string.Empty;
                if (splitedIDs.Count > 0 && mChartVariable.dtOCAP != null && mChartVariable.dtOCAP.Rows.Count > 0)
                {
                    DataRow[] drs =
                        mChartVariable.dtOCAP.Select(Definition.COL_RAW_ID + " in ('" + string.Join("', '", splitedIDs.ToArray()) + "')");
                    if (drs.Length > 0)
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

                if (ocapDatarow != null)
                {
                    _sOCAPComment = ocapDatarow[Definition.CHART_COLUMN.OCAP_COMMENT].ToString();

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
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private void RefreshToggleOnOffInContextMenu(BaseChart baseChart, Series s, int valueIndex)
        {
            RemoveToggleOn(baseChart);
            RemoveToggleOff(baseChart);
            RemoveLinkTraceChart(baseChart);
            //AddLinkTraceChart(baseChart);

            if (!IsToggleFlagNeeded(baseChart, s, ""))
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

        private void AddToggleOn(BaseChart baseChart)
        {
            MenuItem mi = new MenuItem("Toggle On");
            mi.Name = "Toggle On";
            mi.Click += new EventHandler(ToggleOn);

            if (baseChart.ContextMenu != null)
                baseChart.ContextMenu.MenuItems.Add(mi);
        }

        private void AddToggleOff(BaseChart baseChart)
        {
            MenuItem mi = new MenuItem("Toggle Off");
            mi.Name = "Toggle Off";
            mi.Click += new EventHandler(ToggleOff);

            if (baseChart.ContextMenu != null)
                baseChart.ContextMenu.MenuItems.Add(mi);
        }

        private bool CheckNoChart()
        {
            for (int idxCtlCnt = this.pnlChart.Controls.Count - 1; idxCtlCnt >= 0; idxCtlCnt--)
            {
                if (this.pnlChart.Controls[idxCtlCnt].GetType() == typeof(DefaultChart))
                {
                    return false;
                }
            }
            return true;
        }
        #endregion


        #region Custom Click Event
        private CustomChartData _currentChart;

        private const string CUSTOM_CONTEXT_MENU_CALC = "Calculate Spec/Control Limit";
        private const string CUSTOM_CONTEXT_MENU_CONFIG = "SPC Configuration";
        private const string CUSTOM_CONTEXT_MENU_RAWDATA = "Chart Data";
        private const string CUSTOM_CONTEXT_MENU_ANNOTATE = "Annotate OCAP";
        private const string CUSTOM_CONTEXT_MENU_FIND_ANNOTATE = "Find Annotated OCAP Data";
        private const string CUSTOM_CONTEXT_MENU_LINK = "Link Trace Data";

        public delegate void LinkTraceDataViewEventHandler(object sender, EventArgs e, LinkedList llstTraceLinkData);
        public event LinkTraceDataViewEventHandler linkTraceDataViewEvent;
        protected void ChartMenuClick(System.Object sender, System.EventArgs e)
        {           
            try
            {
                MenuItem menuItem = (MenuItem)sender;
                if (this._currentChart == null || menuItem == null)
                    return;


                if (menuItem.Text == CUSTOM_CONTEXT_MENU_CALC)
				{
                    CustomClickCalc(this._currentChart);
                }
                else if (menuItem.Text == CUSTOM_CONTEXT_MENU_CONFIG)
                {
                    CustomClickConfig(this._currentChart);
                }
                else if (menuItem.Text == CUSTOM_CONTEXT_MENU_RAWDATA)
                {
                    CustomClickChartData(this._currentChart);
                }
                else if (menuItem.Text == CUSTOM_CONTEXT_MENU_ANNOTATE)
                {
                    CustomClickAnnotate(this._currentChart);
                }
                else if (menuItem.Text == CUSTOM_CONTEXT_MENU_FIND_ANNOTATE)
                {
                    CustomClickFindAnnotate(this._currentChart);
                }
                else if (menuItem.Text == CUSTOM_CONTEXT_MENU_LINK)
                {
                    CustomClickLink(this._currentChart);
                }
                
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message, null, null, true);
            }
        }

        private void CustomClickCalc(CustomChartData chart)
        {
            ChartCalculationPopup chartCalcPopup = new ChartCalculationPopup();
            chartCalcPopup.URL = this.URL;
            chartCalcPopup.SessionData = this.sessionData;
            chartCalcPopup.SModelConfigRawID = chart.ChartVariable.MODEL_CONFIG_RAWID;
            chartCalcPopup.SSite = mSite;
            chartCalcPopup.SFab = mFab;
            chartCalcPopup.SLine = mLine;
            chartCalcPopup.SArea = mArea;
            chartCalcPopup.SLineRawId = mLineRawID;
            chartCalcPopup.SAreaRawId = mAreaRawID;
            chartCalcPopup.SEQPModel = mEQPModel;
            chartCalcPopup.SApplicatioinName = this.ApplicationName;
            chartCalcPopup.InitializePopup();
            chartCalcPopup.ShowDialog(this);

        }

        private void CustomClickConfig(CustomChartData chart)
        {
            var data = chart.ChartVariable;
            SPCConfigurationPopup spcConifgPopup = new SPCConfigurationPopup();
            spcConifgPopup.SESSIONDATA = this.sessionData;
            spcConifgPopup.URL = this.URL;
            spcConifgPopup.PORT = this.Port;
            spcConifgPopup.CONFIG_MODE = ConfigMode.MODIFY;
            spcConifgPopup.CONFIG_RAWID = data.MODEL_CONFIG_RAWID;
            spcConifgPopup.MAIN_YN = data.MAIN_YN;
            spcConifgPopup.LINE_RAWID = this.mLineRawID;
            spcConifgPopup.AREA_RAWID = this.mAreaRawID;
            spcConifgPopup.GROUP_NAME = this.GROUP_NAME;
            if (data.MAIN_YN.ToUpper() == "Y")
            {
                if (0 < _wsSPC.GetTheNumberOfSubConfigOfModel(data.MODEL_CONFIG_RAWID))
                    spcConifgPopup.HAS_SUBCONFIGS = true;
                else
                    spcConifgPopup.HAS_SUBCONFIGS = false;
            }

            spcConifgPopup.MODELINGTYPE = "TRACE";
            spcConifgPopup.CHART_ID = sChartID;
            spcConifgPopup.InitializePopup();
            DialogResult result = spcConifgPopup.ShowDialog(this);
            if (result == DialogResult.OK)
            {

                if (mllstSearchCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                {
                    DataTable dtModelMst = spcConifgPopup.SPCMODELDATA_DATASET.Tables[TABLE.MODEL_MST_SPC];

                    DataTable dtSPCModel = (DataTable)this.mllstSearchCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                    dtSPCModel.Rows[0][COLUMN.GROUP_NAME] = spcConifgPopup.GROUP_NAME;

                    DataTable dtSPCGroup = (DataTable)mllstSearchCondition[Definition.CONDITION_KEY_GROUP_NAME];

                    dtSPCGroup.Rows[0][DCUtil.VALUE_FIELD] = spcConifgPopup.GROUP_NAME;
                    dtSPCGroup.Rows[0][DCUtil.DISPLAY_FIELD] = spcConifgPopup.GROUP_NAME;
                    dtSPCGroup.Rows[0]["CHECKED"] = "T";

                    this.RefreshConditions(mllstSearchCondition);
                }

                spcConifgPopup.Dispose();
            }
        }

        private void CustomClickChartData(CustomChartData chart)
        {
            var data = chart.ChartVariable;
            ChartDataPopup chartDataPop = new ChartDataPopup { URL = this.URL, SessionData = this.sessionData };
            chartDataPop.AddParamData(data.dtParamData);

            this.dictParamTypeCd.TryGetValue(data.MODEL_CONFIG_RAWID, out string sParamTypeCd);
            if (sParamTypeCd != "MET")
            {
                if (data.dtParseRawData != null)
                {
                    chartDataPop.isVisibleRawData = true;
                    chartDataPop.AddRawData(data.dtParseRawData);

                }
            }

            chartDataPop.InitializePopup(data.lstRawColumn);
            DialogResult result = chartDataPop.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                chartDataPop.Dispose();
            }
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
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.RAW_OCAP_LIST].ToString().Replace("^", ";");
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
                            strRawid = dt.Rows[0][Definition.CHART_COLUMN.EWMASTDDEV_OCAP_LIST].ToString().Replace("^", ";");
                            break;

                    }
                }
            }

            return strRawid;
        }

        private void CustomClickAnnotate(CustomChartData chart)
        {
            if (iValueIndex == -1)
            {
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_CLICK_SERIES));
                return;
            }

            var data = chart.ChartVariable;
            var baseChart = chart.ChartControl;
            var dtOCAP = baseChart.DtOCAPData;
            string strRawid = GetOCAPRawID(dtOCAP, iValueIndex);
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
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("INFORMATION_NODATA"));
                return;
            }

            BISTel.eSPC.Page.OCAP.OCAPDetailsPopup popupOCAP = new BISTel.eSPC.Page.OCAP.OCAPDetailsPopup();
            popupOCAP.BSHOWVIEWCHARTBUTTON = false;
            popupOCAP.ChartVariable = (ChartInterface)data.Clone();
            popupOCAP.ChartVariable.CHART_PARENT_MODE = CHART_PARENT_MODE.OCAP;
            popupOCAP.ChartVariable.OPERATION_ID = dtOCAP.Columns.Contains(Definition.COL_OPERATION_ID) ? dtOCAP.Columns[Definition.COL_OPERATION_ID].ToString() : string.Empty;
            popupOCAP.ChartVariable.PRODUCT_ID = dtOCAP.Columns.Contains(Definition.COL_PRODUCT_ID) ? dtOCAP.Columns[Definition.COL_PRODUCT_ID].ToString() : string.Empty;
            popupOCAP.ChartVariable.llstInfoCondition = CommonPageUtilUsingThread.GetOCAPParameter(data.dtParseRawData, iValueIndex);
            popupOCAP.ChartVariable.OCAPRawID = sRawid;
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
            }
        }

        private void CustomClickFindAnnotate(CustomChartData chart)
		{
            EESProgressBar.ShowProgress(this, "Finding the annotated OCAP Data", false);

            bool isExistAnnotatedOCAP = false;
            BaseChart baseChart = chart.ChartControl;
            SortedList lnkOCAPData = new SortedList();
            string sOCAPRAWID = "";
            Series sOCAPSeries = null;

            //for (int i = 0; i < this.pnlChart.Controls.Count; i++)
            //{
            //    sOCAPRAWID = "";
            //    lnkOCAPData.Clear();
            //    baseChart = (BaseChart)this.pnlChart.Controls[i];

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
                var data = chart.ChartVariable;
                    this.mllstChartSearchData.Clear();
                    if (this.mStartTime.Length == 0)
                        this.mStartTime = CommonPageUtil.StartDate(data.dateTimeStart.ToString(Definition.DATETIME_FORMAT));

                    if (this.mEndTime.Length == 0)
                        this.mEndTime = CommonPageUtil.EndDate(data.dateTimeEnd.ToString(Definition.DATETIME_FORMAT));


                    this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.START_DTTS, this.mStartTime);
                    this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.END_DTTS, this.mEndTime);
                    this.mllstChartSearchData.Add(Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID, data.MODEL_CONFIG_RAWID);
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
                        ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.HorizSize = 4;
                        ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.VertSize = 4;
                        ((BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles.ExtremeBFastPoints)baseChart.SPCChart.PointCrossLine.PointHighLightSeries[0].Series).Pointer.InflateMargins = true;

                        if (ann != null)
                        {
                            ann.Active = true;
                        }

                    }
                }
            //}
            if (!isExistAnnotatedOCAP)
            {
                EESProgressBar.CloseProgress(this);
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_NO_ANNOTATE_OCAP", null, null);
            }
        }

        private void CustomClickLink(CustomChartData chart)
        {
            if (iValueIndex == -1)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_SERIES", null, null);
                return;
            }

            var data = chart.ChartVariable;
            var baseChart = chart.ChartControl;
            var dtOCAP = baseChart.DtOCAPData;

            if (dtOCAP != null && dtOCAP.Rows.Count > 0)
            {
                this.dictParamTypeCd.TryGetValue(data.MODEL_CONFIG_RAWID, out string sParamTypeCd);
                if (sParamTypeCd != "TRS")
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
                if (dtOCAP.Columns.Contains(Definition.CHART_COLUMN.EQP_ID))
                {
                    strTraceEQP = dtOCAP.Rows[0][Definition.CHART_COLUMN.EQP_ID].ToString();
                    if (!string.IsNullOrEmpty(strTraceEQP))
                    {
                        string[] strArrTraceEQP = strTraceEQP.Split(';');
                        strTraceEQP = strArrTraceEQP[0];
                    }
                }

                if (dtOCAP.Columns.Contains(Definition.CHART_COLUMN.MODULE_ID))
                {
                    strTraceModule = dtOCAP.Rows[0][Definition.CHART_COLUMN.MODULE_ID].ToString();
                    if (!string.IsNullOrEmpty(strTraceModule))
                    {
                        string[] strArrTraceModule = strTraceModule.Split(';');
                        strTraceModule = strArrTraceModule[0];
                    }
                }

                if (dtOCAP.Columns.Contains("DCP_ID"))
                {
                    strTraceDCP = dtOCAP.Rows[0]["DCP_ID"].ToString();
                    if (!string.IsNullOrEmpty(strTraceDCP))
                    {
                        string[] strArrTraceDCP = strTraceDCP.Split(';');
                        strTraceDCP = strArrTraceDCP[0];
                    }
                }

                if (dtOCAP.Columns.Contains(Definition.CHART_COLUMN.LOT_ID))
                {
                    strTraceLot = dtOCAP.Rows[0][Definition.CHART_COLUMN.LOT_ID].ToString();
                    if (!string.IsNullOrEmpty(strTraceLot))
                    {
                        string[] strArrTraceLot = strTraceLot.Split(';');
                        strTraceLot = strArrTraceLot[0];
                    }
                }

                if (dtOCAP.Columns.Contains(Definition.CHART_COLUMN.RECIPE_ID))
                {
                    strTraceRecipe = dtOCAP.Rows[0][Definition.CHART_COLUMN.RECIPE_ID].ToString();
                    if (!string.IsNullOrEmpty(strTraceRecipe))
                    {
                        string[] strArrTracerecipe = strTraceRecipe.Split(';');
                        strTraceRecipe = strArrTracerecipe[0];
                    }
                }

                if (dtOCAP.Columns.Contains(Definition.CHART_COLUMN.TIME))
                {
                    if (dtOCAP.Columns[Definition.CHART_COLUMN.TIME].DataType == typeof(DateTime))
                    {
                        dtEventTime = (DateTime)dtOCAP.Rows[0][Definition.CHART_COLUMN.TIME];
                    }
                    else
                    {
                        string strTempEventTime = dtOCAP.Rows[0][Definition.CHART_COLUMN.TIME].ToString();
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

                if (dtOCAP.Columns.Contains(Definition.CHART_COLUMN.SUBSTRATE_ID))
                {
                    string strTempSubStrateID = dtOCAP.Rows[0][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();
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
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[] { "EQP ID" }, null);
                    return;
                }

                if (string.IsNullOrEmpty(strTraceModule))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[] { "Module ID" }, null);
                    return;
                }

                if (string.IsNullOrEmpty(strTraceDCP))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[] { "DCP ID" }, null);
                    return;
                }

                if (string.IsNullOrEmpty(strTraceLot))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[] { "LOT ID" }, null);
                    return;
                }

                if (string.IsNullOrEmpty(strTraceRecipe))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[] { "Recipe ID" }, null);
                    return;
                }

                LinkedList llstGetParamAlias = new LinkedList();
                llstGetParamAlias.Add(Definition.CONDITION_KEY_EQP_MODULE_ID, strTraceModule);
                llstGetParamAlias.Add(Definition.CONDITION_KEY_EQP_DCP_ID, strTraceDCP);
                llstGetParamAlias.Add(Definition.CONDITION_KEY_SUM_PARAM_ALIAS, data.PARAM_ALIAS);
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
        #endregion
    }

    public class CustomChartData
	{
        public ChartInterface ChartVariable { get; set; }
        public BaseChart ChartControl { get; set; }
    }
}
