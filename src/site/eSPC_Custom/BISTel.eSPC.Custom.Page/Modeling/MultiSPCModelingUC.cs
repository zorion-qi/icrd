using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.CodeDom;
using System.Globalization;
using System.Xml;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Statistics.Algorithm.Stat;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;
using BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar;
using BISTel.PeakPerformance.Client.DataAsyncHandler;
using BISTel.PeakPerformance.Client.DataHandler;
using FarPoint.Win.Spread;
using FarPoint.Win.Spread.Model;
using BISTel.eSPC.Common;
using BISTel.eSPC.Page.Common;
using BISTel.eSPC.Custom.FacadeCallWS.eSPCWebService;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using BISTel.eSPC.Page.Modeling;
using System.Diagnostics;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition.DCControl;
using BISTel.eSPC.Custom.Page.Common.Class;
using BISTel.eSPC.Custom.FacadeCallWS.eSPCCustomWebService;

namespace BISTel.eSPC.Custom.Page.Modeling
{
    public partial class MultiSPCModelingUC : BasePageUCtrl
    {

        #region ::: Field

        eSPCWebService _wsSPC = null;
        eSPCCustomWebService _wsSPCCustom = null;

        public BISTel.eSPC.Custom.FacadeCallWS.eSPCCustomWebService.eSPCCustomWebService _wsCustomSPC = null;

        Initialization _Initialization;
        MultiLanguageHandler _mlthandler;
        LinkedList _llstSearchCondition = new LinkedList();


        BISTel.eSPC.Common.BSpreadUtility _SpreadUtil;
        BISTel.eSPC.Common.CommonUtility _ComUtil;

        private SortedList _slParamColumnIndex = new SortedList();
        private SortedList _slSpcModelingIndex = new SortedList();

        #region column_index
        private int _ColIdx_SELECT = 0;
        private int _ColIdx_MAIN_YN = -1;
        int _ColIdx_MODEL_RAWID = 0;
        int _ColIdx_CHART_ID = 0;
        int _ColIdx_PARAM_ALIAS = 0;
        int _ColIdx_VERSION = 0;
        int _ColIdx_MODE = 0;

        int _ColIdx_INTERLOCK_YN = 0;
        int _ColIdx_ACTIVATION_YN = 0;
        int _ColIdx_ALARM_SUSPENSION = 0;

        //private int _ColIdx_PARAM_TYPE_CD = 0;
        private int _ColIdx_RULE_LIST = 0;
        private int _ColIdx_OCAP_ACTION = 0;
        //private int _ColIdx_ALARM_LEVEL_CD = 0;

        private int _ColIdx_UPPER_SPEC = 0;
        private int _ColIdx_LOWER_SPEC = 0;
        private int _ColIdx_UPPER_CONTROL = 0;
        private int _ColIdx_LOWER_CONTROL = 0;
        private int _ColIdx_RAW_UCL = 0;
        private int _ColIdx_RAW_LCL = 0;
        private int _ColIdx_STD_UCL = 0;
        private int _ColIdx_STD_LCL = 0;
        private int _ColIdx_RANGE_UCL = 0;
        private int _ColIdx_RANGE_LCL = 0;
        private int _ColIdx_EWMA_MEAN_UCL = 0;
        private int _ColIdx_EWMA_MEAN_LCL = 0;
        private int _ColIdx_EWMA_RANGE_UCL = 0;
        private int _ColIdx_EWMA_RANGE_LCL = 0;
        private int _ColIdx_EWMA_STD_UCL = 0;
        private int _ColIdx_EWMA_STD_LCL = 0;
        private int _ColIdx_MA_UCL = 0;
        private int _ColIdx_MA_LCL = 0;
        private int _ColIdx_MS_UCL = 0;
        private int _ColIdx_MS_LCL = 0;
        private int _ColIdx_MR_UCL = 0;
        private int _ColIdx_MR_LCL = 0;
        private int _ColIdx_UPPER_TECHNICAL_LIMIT = 0;
        private int _ColIdx_LOWER_TECHNICAL_LIMIT = 0;
        private int _ColIdx_TARGET = 0;
        private int _ColIdx_CENTER_LINE = 0;
        private int _ColIdx_RAW_CENTER_LINE = 0;
        private int _ColIdx_STD_CENTER_LINE = 0;
        private int _ColIdx_RANGE_CENTER_LINE = 0;
        private int _ColIdx_EWMA_MEAN_CENTER_LINE = 0;
        private int _ColIdx_EWMA_RANGE_CENTER_LINE = 0;
        private int _ColIdx_EWMA_STD_CENTER_LINE = 0;
        private int _ColIdx_MA_CENTER_LINE = 0;
        private int _ColIdx_MS_CENTER_LINE = 0;
        private int _ColIdx_MR_CENTER_LINE = 0;
        private int _ColIdx_STD = 0;
        private int _ColIdx_ZONE_A_UCL = 0;
        private int _ColIdx_ZONE_A_LCL = 0;
        private int _ColIdx_ZONE_B_UCL = 0;
        private int _ColIdx_ZONE_B_LCL = 0;
        private int _ColIdx_ZONE_C_UCL = 0;
        private int _ColIdx_ZONE_C_LCL = 0;
        private int _ColIdx_CREATE_BY = 0;
        private int _ColIdx_CREATE_DTTS = 0;
        private int _ColIdx_LAST_UPDATE_BY = 0;
        private int _ColIdx_LAST_UPDATE_DTTS = 0;

        //SPC-676 ChartDesc
        private int _ColIdx_CHART_DESCRIPTION = 0;

        #endregion


        private string _sSite = string.Empty;
        private string _sFab  = string.Empty; //SPC-929
        private string _sLineRawid;
        private string _sLine;
        private string _sAreaRawid;
        private string _sArea;
        private string _sEQPModel;
        private string _sSPCModelRawid;
        private string _sSPCModelName;
        private string _sSPCGroupName;
        private string _sConditionFilter;

        private DataSet _dsSPCModeData = new DataSet();
        private DataTable _dtTableOriginal = new DataTable();

        private CellRange _bsprDataSelectedRange = null;

        private List<string> _valueForActivation = null;

        private bool _bsprDataValidate = true;

        //private bool copyClicked = false;

        private bool _importcompleted = true;

        ArrayList _arrColConfig;
        ArrayList _arrColContext; 
        ArrayList _arrColOption;
        ArrayList _arrColAutoCalc;
        ArrayList _arrColRule;
        ArrayList _arrColLimit;
        ArrayList _arrColPMReCalc;
        ArrayList _arrColSuspension;

        private bool _bUseComma = false;
        private bool USE_PM_RE_CALC = false;
        private bool USE_SUSPENSION_YN = false;
        private bool USE_STANDARD_MODEL = false;



        enum iColIdx
        {
            DETAIL,
            SELECT,
            MODIFY,
            //MAIN_YN,
            //INTERLOCK_YN,
            //ACTIVATION_YN,
            //CHART_ID        
        }

        enum iDetailColIdx
        {
            SELECT,
            MODEL_CONFIG_RAWID,
            MODEL_RULE_RAWID,
            SPC_RULE_NO,
            OCAP,
            ALARM_LEVEL,
            RULE_ORDER,
            N1,
            M,
            N2,
            TREND_LIMIT,
            VIOLATION_COUNT,
            LIST_OF_RULES,
            SAMPLE_COUNT,
            CENTER_LINE,
            LCL,
            UCL,
            USL,
            LSL,
            UTL,
            LTL,
            ZONE_A,
            ZONE_B,
            ZONE_C,
            LAMBDA
        }
        #endregion

        //string _copyModel = "Copy Model Info";
        //string _pasteModel = "Paste Model Info";
        private const string RULE_LIST = "RULE_LIST";
        private const string OCAP_ACTION = "OCAP";
        private const string MODE = "MODE";
        SPCCopySpec _popUp = null;


        //SPC-854 Louisyou  ContextMenu추가
        MenuItem fiterHide;
        MenuItem freeze;
        MenuItem unfreeze;
        MenuItem filter;
       
        private bool filterClicked = false;

        SpreadFilter _sfilter;

        MultiLanguageHandler _lang;

        private const string PAGE_KEY = "SPC_MODELING_MULTIPLE";
        private const string FUNC_KEY = "MULTI_SPC_MODELING";
        private const string EXPAND_TEXT = "+";
        private const string COLLAPSE_TEXT = " -";
        private ArrayList _arrSPCModelRawId = new ArrayList();
        private DataTable _dtRules = new DataTable(), _dtRuleOpt = new DataTable();
        //private bool bValidate = false;
        private ArrayList _arrEditableIndex = new ArrayList();
        #region ::: Properties

        private BTreeView _bTreeComb = null;

        private int mSelectedNodeXCord = -1;
        private int mSelectedNodeYCord = -1;

        private const string CHECK_ALL = "全选";
        private const string UNCHECK_ALL = "取消全选";
        private const string CHECK_R = "反选";
        private ToolStripMenuItem _tsmi_check_all = null;
        private ToolStripMenuItem _tsmi_uncheck_all = null;
        private ToolStripMenuItem _tsmi_check_r = null;

        #region rule list & ocap
        private BSpreadUtility _bspreadutility;
        private string[] _ruleListColumns, _ruleNos, _Ocaps, _alarmLevels;
        private bool _selectChartIdChanged = false;
        private ArrayList _selectChartIdArray;
        private LinkedList _ruleInfoLink,_selectChartRowInfo;
        private DataSet _dsOcap, _dsAlarmLevel, _dsRuleNo, _dsRuleInfo;
        private const string _lockColume = "'Center line','LCL','UCL','USL','LSL','UTL','LTL','zone A','zone B','zone C','lambda'";
        private const string _unlockColumeSC = "'60','61','62','63'";
        //private LinkedList _chartIdRuleList = new LinkedList();
        #endregion

        #endregion
        //测试用
        private const bool TEST_DEFAULT_LOAD_ALL = false;
        private const string MAIN_SPREAD_SORT_RULE = "MODEL_RAWID ASC,CHART_ID ASC";
        private Dictionary<string, bool> _dictExpand = new Dictionary<string, bool>();
        private ArrayList _arrMainChartIds = new ArrayList();
        private ArrayList _arrAllChartIds = new ArrayList();
        private CellRange _copyRange = null;
        #region ::: Constructor

        public MultiSPCModelingUC()
        {
            InitializeComponent();
        }

        #endregion

        #region ::: Override Method

        public override void PageInit()
        {
            BISTel.PeakPerformance.Client.CommonLibrary.GlobalDefinition.IsDeveloping = true;

            this.KeyOfPage = this.GetType().FullName; 

            bool bUseComponent = false;

            try
            {
                bUseComponent = Configuration.GetConfig("configuration/general/componentcondition").GetAttribute("isuse", false);
                
            }
            catch(Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            this._bspreadutility = new BSpreadUtility();
            this.InitializeCondition();

            this.InitializePage();

            InitRuleListCodeInfo();
        }

        public void InitializeCondition()
        {
            //DCBar.
            DCBar dcbar = ((DCBar)this.DynaminCondition);

            Control ctrlCombo = dcbar.GetControlByContextID("ESPC_TREE");

            this._bTreeComb = (BTreeView)ctrlCombo;

            //this._bTreeComb.ContextMenu.MenuItems.Clear();

            this._bTreeComb.MouseDown += new MouseEventHandler(_bTreeComb_MouseDown);

            this._bTreeComb.MouseClick += new MouseEventHandler(_bTreeComb_MouseClick);

            this._tsmi_check_r = new ToolStripMenuItem();
            this._tsmi_check_r.Text = CHECK_R;
            _bTreeComb.AddContextMenu(this._tsmi_check_r);
            this._tsmi_check_r.Click += new EventHandler(tsmi_check_r_Click);

            this._tsmi_check_all = new ToolStripMenuItem();
            this._tsmi_check_all.Text = CHECK_ALL;
            _bTreeComb.AddContextMenu(this._tsmi_check_all);
            this._tsmi_check_all.Click += new EventHandler(tsmi_check_all_Click);

            this._tsmi_uncheck_all = new ToolStripMenuItem();
            this._tsmi_uncheck_all.Text = UNCHECK_ALL;
            _bTreeComb.AddContextMenu(this._tsmi_uncheck_all);
            this._tsmi_uncheck_all.Click += new EventHandler(tsmi_uncheck_all_Click);
        }

        private void InitRuleListCodeInfo()
        {
            //OCAP info
            LinkedList llstData = new LinkedList();
            llstData.Add(Definition.CONDITION_KEY_CATEGORY, "SPC_OCAP_TYPE");
            llstData.Add(Definition.CONDITION_KEY_USE_YN, "Y");
            _dsOcap = _wsSPC.GetCodeData(llstData.GetSerialData());
            if (!DataUtil.IsNullOrEmptyDataSet(_dsOcap))
            {
                _Ocaps = new string[_dsOcap.Tables[0].Rows.Count];
                for (int i = 0; i < _dsOcap.Tables[0].Rows.Count; i++)
                {
                    _Ocaps[i] = _dsOcap.Tables[0].Rows[i]["CODE"].ToString();
                }
            }

            //alarm level
            llstData.Remove(Definition.CONDITION_KEY_CATEGORY);
            llstData.Add(Definition.CONDITION_KEY_CATEGORY, "SPC_ALARM_LEVEL");
            _dsAlarmLevel = _wsSPC.GetCodeData(llstData.GetSerialData());
            if (!DataUtil.IsNullOrEmptyDataSet(_dsAlarmLevel))
            {
                _alarmLevels = new string[_dsAlarmLevel.Tables[0].Rows.Count];
                for (int i=0;i< _dsAlarmLevel.Tables[0].Rows.Count; i++)
                {
                    _alarmLevels[i] = _dsAlarmLevel.Tables[0].Rows[i]["CODE"].ToString();
                }
            }

            //rule no
            llstData.Clear();
            _dsRuleNo = _wsCustomSPC.GetRuleNoList(llstData.GetSerialData());
            if (!DataUtil.IsNullOrEmptyDataSet(_dsRuleNo))
            {
                _ruleNos = new string[_dsRuleNo.Tables[0].Rows.Count];
                for (int i = 0; i < _dsRuleNo.Tables[0].Rows.Count; i++)
                {
                    _ruleNos[i] = _dsRuleNo.Tables[0].Rows[i]["SPC_RULE_NO"].ToString();
                }
            }

            //rule info
            _dsRuleInfo = _wsCustomSPC.GetRuleInfo(llstData.GetSerialData());
            if (!DataUtil.IsNullOrEmptyDataSet(_dsRuleInfo))
            {
                _ruleInfoLink = new LinkedList();
                for (int i = 0; i < _dsRuleInfo.Tables[0].Rows.Count; i++)
                {
                    string optionName = _dsRuleInfo.Tables[0].Rows[i]["OPTION_NAME"].ToString();
                    string spcRuleNo = _dsRuleInfo.Tables[0].Rows[i]["SPC_RULE_NO"].ToString();

                    string optionNames = string.Empty;
                    if (_ruleInfoLink.Contains(spcRuleNo))
                    {
                        optionNames = (string)_ruleInfoLink[spcRuleNo];
                        _ruleInfoLink.Remove(spcRuleNo);
                    }
                    optionNames += "," + optionName;

                    _ruleInfoLink.Add(spcRuleNo, optionNames);

                }
            }
            

        }

        private void tsmi_check_all_Click(object sender, EventArgs e)
        {
            tsmi_Check_Click(sender, e, true);
        }

        private void tsmi_check_r_Click(object sender, EventArgs e)
        {
            TreeNode tn = this._bTreeComb.GetNodeAt(this.mSelectedNodeXCord, this.mSelectedNodeYCord);
            foreach (TreeNode node in tn.Nodes)
            {
                node.Checked = !node.Checked;
            }
        }

        private void tsmi_uncheck_all_Click(object sender, EventArgs e)
        {
            tsmi_Check_Click(sender, e, false);
        }


        private void tsmi_Check_Click(object sender, EventArgs e, bool checkedFlag)
        {
            TreeNode tn = this._bTreeComb.GetNodeAt(this.mSelectedNodeXCord, this.mSelectedNodeYCord);

            foreach (TreeNode node in tn.Nodes)
            {
                node.Checked = checkedFlag;
            }

        }

        private void _bTreeComb_MouseClick(object sender, MouseEventArgs e)
        {
            if (_bTreeComb.ContextMenuStrip != null && _bTreeComb.ContextMenuStrip.Items.Count > 0)
            {
                for (int i = 0; i < _bTreeComb.ContextMenuStrip.Items.Count; i++)
                {
                    _bTreeComb.ContextMenuStrip.Items[i].Visible = false;
                }
            }

            _bTreeComb_MouseDown(sender, e);

        }

        private void _bTreeComb_MouseDown(object sender, MouseEventArgs e)
        {
            TreeNode tn = null;

            //modified by hanson(2009.12.14) - 왼쪽, 오른쪽 모두 선택가능
            this.mSelectedNodeXCord = e.X;
            this.mSelectedNodeYCord = e.Y;

            //this._tsmi.Visible = false;

            this._tsmi_check_all.Visible = false;
            this._tsmi_uncheck_all.Visible = false;

            if (e.Button == MouseButtons.Right)
            {
                tn = this._bTreeComb.GetNodeAt(this.mSelectedNodeXCord, this.mSelectedNodeYCord);
            }
            else
            {
                tn = this._bTreeComb.SelectedNode;
            }
            //TreeNode tn = this._bTreeComb.SelectedNode;

            if (tn != null && (e.Button.Equals(MouseButtons.Right)))
            {
                DCValueOfTree dvt = TreeDCUtil.GetDCValue(tn);

                string sKey = dvt.ContextId;
                string sValue = dvt.Value;
                string sName = dvt.Disp;

                if ("SPC MODEL LIST".Equals(sKey) || "GROUP_NAME".Equals(sKey))
                {
                    this._tsmi_uncheck_all.Visible = true;
                }

                if ("GROUP_NAME".Equals(sKey))
                {
                    this._tsmi_check_all.Visible = true;
                    this._tsmi_check_r.Visible = true;
                }


            }
            else
            {
                this._tsmi_check_all.Visible = false;
                this._tsmi_uncheck_all.Visible = false;
                this._tsmi_check_r.Visible = false;
            }
        }




        LinkedList llstDynamicCondition = new LinkedList();
        public override void PageSearch(LinkedList llCondition)
        {
            //초기화
            this.InitializePageData();
            llstDynamicCondition = llCondition;

            DataTable dtSite = (DataTable)llstDynamicCondition[Definition.CONDITION_SEARCH_KEY_SITE];
            if (dtSite != null)
            {
                _sSite = dtSite.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
            }

            DataTable dtFab = (DataTable)llstDynamicCondition[Definition.CONDITION_SEARCH_KEY_FAB];            
            if (dtFab != null)
            {
                _sFab = dtFab.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();                
            }
            
            //DataTable dt = ((DataTable)llstDynamicCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL]);
            //while (dt != null && dt.Rows.Count > 1)
            //{
            //    dt.Rows.RemoveAt(0);
            //}

            if (!llCondition.Contains(Definition.CONDITION_SEARCH_KEY_AREA))
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_AREA",null, null);
                return;
            }

            DataTable dtArea = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_AREA];

            this._sAreaRawid = DCUtil.GetValueData(dtArea);
            this._sArea = dtArea.Rows[0][DCUtil.DISPLAY_FIELD].ToString();

            if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_LINE))
            {
                dtArea = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_LINE];
                this._sLine = dtArea.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                this._sLineRawid = DCUtil.GetValueData(dtArea);
            }

            if (!base.ApplyAuthory(this.bbtnList, _sSite, _sFab, this._sLine, this._sArea.Trim('\'')))
            {
                MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("GENERAL_NOT_ENOUGHT_SUFFICIENT"), null, null, true);
                this.InitializePage();
                return;
            }

            this.InitializeLayout();

            if (llCondition.Contains(Definition.CONDITION_KEY_GROUP_NAME))
            {
                DataTable dtGroup = (DataTable)llCondition[Definition.CONDITION_KEY_GROUP_NAME];

                if (dtGroup.Rows.Count > 1)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "Please select only one Model Group!", null, null);
                    return;
                }

                this._sSPCGroupName = dtGroup.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
            }

            if (llCondition.Contains(Definition.CONDITION_KEY_FILTER))
            {
                DataTable dtFilter = (DataTable)llCondition[Definition.CONDITION_KEY_FILTER];
                this._sConditionFilter = dtFilter.Rows[0][DCUtil.VALUE_FIELD].ToString();
            }

            if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_EQPMODEL))
            {
                DataTable dtEQPModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_EQPMODEL];

                if (dtEQPModel.Rows[0]["CHECKED"].Equals("T"))
                {
                    if (!llCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                    {
                        this._sEQPModel = dtEQPModel.Rows[0][DCUtil.VALUE_FIELD].ToString();
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_OR_CREATE_MODEL", null, null);
                        return;
                    }
                    else
                    {
                        DataTable dtSPCModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                        this._sSPCModelRawid = dtSPCModel.Rows[0][DCUtil.VALUE_FIELD].ToString();
                        this._sSPCModelName = dtSPCModel.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                        this._sEQPModel = dtEQPModel.Rows[0][DCUtil.VALUE_FIELD].ToString();
                    }                    
                }
            }
            else
            {
                this._sEQPModel = "";

                if (!llCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_OR_CREATE_MODEL", null, null);
                    return;
                }

                DataTable dtSPCModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                //this._sSPCModelRawid = dtSPCModel.Rows[0][DCUtil.VALUE_FIELD].ToString();
                //this._sSPCModelName = dtSPCModel.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                foreach (DataRow row in dtSPCModel.Rows)
                {
                    this._arrSPCModelRawId.Add(row[DCUtil.VALUE_FIELD].ToString());
                }
            }

            setComponentCondition(llCondition);

            //this.ConfigListDataBinding();
            this.SpreadDataBinding();
        }

        #endregion

        #region ::: PageLoad & Initialize
        private FarPoint.Win.Spread.CellType.ButtonCellType CreateButtonCell(string text)
        {
            //test
            var bctTemp = new FarPoint.Win.Spread.CellType.ButtonCellType();
            bctTemp.Text = text;
            bctTemp.BackgroundStyle = FarPoint.Win.BackStyle.Gradient;
            bctTemp.ButtonColor = Color.LightGray;
            bctTemp.ButtonColor2 = Color.White;
            bctTemp.DarkColor = Color.Black;
            bctTemp.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            bctTemp.ShadowSize = 2;

            return bctTemp;
        }
        public void InitializePage()
        {
            this._wsSPC = new WebServiceController<eSPCWebService>().Create();
            this._wsCustomSPC = new WebServiceController<BISTel.eSPC.Custom.FacadeCallWS.eSPCCustomWebService.eSPCCustomWebService>().Create();
            if (this._wsSPC == null)
                this._wsSPC = new WebServiceController<eSPCWebService>().Create();
            if (this._wsSPCCustom == null)
                this._wsSPCCustom = new WebServiceController<eSPCCustomWebService>().Create();

            this._mlthandler = MultiLanguageHandler.getInstance();
            this._lang = MultiLanguageHandler.getInstance();

            this._Initialization = new Initialization();
            this._Initialization.InitializePath();
            this._SpreadUtil = new BSpreadUtility();
            this._ComUtil = new CommonUtility();

            this.InitializeCode();
            this.InitializeDataButton();
            this.InitializeBSpread();
            
            this.InitializeLayout();
        }

        
        public void InitializeLayout()
        {
            //this.bbtnCopyModel.Visible = false;
            this._bUseComma = AppConfiguration.GetConfigValue(Definition.PATH_ESPC, Definition.PATH_SPC_MODELING, Definition.CONFIG_USE_COMMA, false);

            //SPC-901            
            this.ColumnMappingByItems();
            //this.bsprData.ContextMenu.MenuItems.Add(this.bsprData.ContextMenu.MenuItems.Count, new MenuItem(_copyModel, copyModel_Click));
            //if (copyClicked)
            //{
            //    this.bsprData.ContextMenu.MenuItems.Add(this.bsprData.ContextMenu.MenuItems.Count, new MenuItem(_pasteModel, pasteModel_Click));
            //}

            if (_sfilter == null)
            {
                _sfilter = new SpreadFilter(this.bsprData);
            }
            else
            {
                _sfilter.Visible = false;
            }

            this.bsprData.KeyUp += new KeyEventHandler(bsprData_KeyUp);


            if (!this.bsprData.ContextMenu.MenuItems.Contains(filter))
            {
                //SPC-854 by Louisyou ContextMenu추가
                filter = new MenuItem("Filter");
                filter.Click += new EventHandler(filter_Click);
                this.bsprData.ContextMenu.MenuItems.Add(filter);

                freeze = new MenuItem("Freeze");
                freeze.Click += new EventHandler(freeze_Click);
                this.bsprData.ContextMenu.MenuItems.Add(freeze);                
            }

            //int iHeight = splitContainer1.Height;
            //splitContainer1.SplitterDistance = iHeight - 200;
            //splitContainer1.IsSplitterFixed = false;
        }

        void bsprData_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                if (e.KeyCode == Keys.F)
                {
                    this.bsprData.SetFilterVisible(false);
                }
            }

            if (e.KeyCode == Keys.F)
            {
                if (!e.Control)
                {
                    this.bsprData.SetFilterVisible(false);
                }
            }
            
        }

        private void InitializeCode()
        {
            USE_PM_RE_CALC = bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", true));
            USE_SUSPENSION_YN = bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_alarm_suspension"), "false", true));
            USE_STANDARD_MODEL = bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_standard_model"), "false", true));
        }


        public void InitializeDataButton()
        {
            this._slSpcModelingIndex = this._Initialization.InitializeButtonList(this.bbtnList, ref bsprData, PAGE_KEY, "", this.sessionData);

            this.FunctionName = FUNC_KEY;

            if (this.USE_STANDARD_MODEL)
            {
                Dictionary<string, string> applyButton = Configuration.Instance.ButtonList[Definition.ButtonKey.APPLY_STANDARD];
                if (applyButton != null)
                {
                    this.bbtnList.Items.Add(Definition.ButtonKey.APPLY_STANDARD, true);
                    this.bbtnList.Show();
                    //apply standard button 젤앞으로.
                    BImageButton ibtn = this.bbtnList.Items[Definition.ButtonKey.APPLY_STANDARD];

                    int index = this.bbtnList.Items.ToArray().Select(s => s.Equals(ibtn)).ToList().FindIndex(s => s.Equals(true));
                    this.bbtnList.Items.RemoveAt(index);
                    this.bbtnList.Items.Insert(0, ibtn);

                }
            }

            //Set Save button disabled
            this.SetButtonEnable("BTN_SPC_SAVE", false);

            this.InitDetailButtons();
        }


        public void InitializeBSpread()
        {
            this.bsprData.ClearHead();
            this.bsprData.AddHeadComplete();
            this.bsprData.UseSpreadEdit = false;

            //SPC-743 by Louis you
            this.bsprData.UseGeneralContextMenu = false;
        }

        public void InitializePageData()
        {
            this._sLineRawid = null;
            this._sAreaRawid = null;
            this._sEQPModel = null;
            this._sSPCModelRawid = string.Empty;
            this._sSPCModelName = string.Empty;

            this._arrSPCModelRawId.Clear();

            this.btxtSPCModelName.Text = string.Empty;
            //this.btxtParamAlias.Text = string.Empty;
            this.bsprData.ClearData();
            if (this._dtTableOriginal != null)
            {
                MemoryTool.DataTableRelease(ref this._dtTableOriginal);
            }
            this._dtTableOriginal = new DataTable();
            this._ColIdx_INTERLOCK_YN = 0;
            this._ColIdx_ACTIVATION_YN = 0;
            this._ColIdx_ALARM_SUSPENSION = 0;

            this._dtRules = new DataTable();
            this._dtRuleOpt = new DataTable();

            _selectChartIdArray = new ArrayList();
            _selectChartRowInfo = new LinkedList();
        }


        #endregion
        private void OpenExcelImport()
        {
            this.ExpandAll(true);

            Popup.ImportSPCModel importPopup = new Popup.ImportSPCModel();
            //importPopup.ClientSize.Width
            importPopup.URL = this.URL;
            importPopup.SessionData = this.sessionData;
            importPopup.basePageUCtrl = this;
            //importPopup.ParentColumns = this.bsprData.ActiveSheet.Columns;
            importPopup.ParentChartIds = this._arrAllChartIds;
            importPopup.ModelGroupName = this._sSPCGroupName;
            importPopup.ExcelImporter = this.GetExcelImporter();
            importPopup.InitializePopup();
            importPopup.ShowDialog(this);
            if (importPopup.DialogResult == DialogResult.OK)
            {
                //todo
            }
        }
        
        private Common.IExcelImporter GetExcelImporter()
        {
            Common.IExcelImporter importer = new Common.IExcelImporter();
            importer.OriginalBSpread = this.bsprData;

            importer.UniqueKeyColumn.Add(COLUMN.CHART_ID, this._ColIdx_CHART_ID);

            Common.IExcelImporter.DetailColumnInformaion dciTemp = new Common.IExcelImporter.DetailColumnInformaion();
            int idxChartDes = -1;
            
            for (int i = 0; i < this.bsprData.ActiveSheet.ColumnCount; i++)
            {
                string colName = this.bsprData.ActiveSheet.Columns[i].Label;

                importer.DuplicateCheckColum.Add(colName, i);

                if (colName.Equals(COLUMN.CHART_DESCRIPTION))
                {
                    idxChartDes = i;
                }

                dciTemp.InitDetailColumnInformation();
                dciTemp.ColumnName = colName;
                dciTemp.ColumnIndex = i;
                dciTemp.ColumnWidth = this.bsprData.ActiveSheet.Columns[i].Width;
                if (colName.Equals(COLUMN.MAIN_YN))
                {
                    dciTemp.ImportColumnType = Common.IExcelImporter.ImportColumnType.String;
                    dciTemp.NullCheck = true;

                    ArrayList arrValues = new ArrayList();
                    arrValues.Add(Definition.YES);
                    arrValues.Add(Definition.NO);
                    dciTemp.InputList = arrValues;
                    dciTemp.SplitInputList = ',';
                }
                else if (colName.Equals(COLUMN.INTERLOCK_YN) || colName.Equals(COLUMN.ACTIVATION_YN))
                {
                    dciTemp.ImportColumnType = Common.IExcelImporter.ImportColumnType.CheckBox;
                    dciTemp.NullCheck = true;

                    ArrayList arrValues = new ArrayList();
                    arrValues.Add(Definition.VARIABLE_TRUE);
                    arrValues.Add(Definition.VARIABLE_FALSE);
                    dciTemp.InputList = arrValues;
                    dciTemp.SplitInputList = ',';
                }
                else
                {
                    if (idxChartDes > 0 && i > idxChartDes)
                    {
                        dciTemp.ImportColumnType = Common.IExcelImporter.ImportColumnType.Double;
                        dciTemp.NullCheck = false;
                    }
                    else
                    {
                        dciTemp.ImportColumnType = Common.IExcelImporter.ImportColumnType.String;
                        dciTemp.NullCheck = false;
                    }
                }

                importer.ColumnInformation.Add(dciTemp);
            }

            return importer;
        }

        /// <summary>
        /// Import data of bsprData spread from a excel file
        /// </summary>
        private void ImportBsprData()
        {
            // import data from excel
            this.bsprTempForImport.AutoGenerateColumns = true;
            this.bsprTempForImport.DataSet = bsprData.GetDataSource().Copy();
            this._importcompleted = true;

            bool importResult = true;
            try
            {
                importResult = this.bsprTempForImport.OpenExcelFile(true);
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, "SPC_ERROR_IMPORT", null, null);

                importResult = false;

                if (this.bsprTempForImport.ActiveSheet == null)
                    this.bsprTempForImport.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] { this.bSpread1_Sheet1 });
            }
            finally
            {
                this.bsprTempForImport.Visible = false;     // FarPoint.Win.Spread.FpSpread OpenExcel() 실행되면, Visible = true로 변경된다. (GrapeCity Spread ver. 12.45.20191.0)
            }
            if (!importResult)
            {
                return;
            }

            this.bsprData.GetDataSource().AcceptChanges();
            BsprDataCheckboxSetting();

            // validate and copy
            // check the rawid of rows
            bool IsFound = true;
            string rawId = string.Empty;
            for (int i = 0; i < this.bsprTempForImport.ActiveSheet.Rows.Count; i++)
            {
                if (!FindRawID(i, this.bsprTempForImport.ActiveSheet, this.bsprData.ActiveSheet))
                {
                    rawId = this.bsprTempForImport.ActiveSheet.GetText(i, (int)_ColIdx_CHART_ID);
                    IsFound = false;
                    break;
                }
            }
            if (!IsFound)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHART_ID_NOT_EXIST", new string[]{rawId}, null);
                return;
            }

            foreach (Column col in this.bsprData.ActiveSheet.Columns)
            {
                if (col.Visible
                    && col.Label != COLUMN.SELECT)
                {
                    bool isFound = false;
                    foreach (Column col2 in this.bsprTempForImport.ActiveSheet.Columns)
                    {
                        if (col.Index == (int)_ColIdx_CHART_ID)
                        {
                            if (col.Label == col2.Label
                                || col2.Label.ToUpper() == "RAW_ID")
                            {
                                isFound = true;
                                break;
                            }
                        }

                        if (col.Label == col2.Label)
                        {
                            isFound = true;
                            break;
                        }
                    }
                    if (!isFound)
                    {
                        MSGHandler.DisplayMessage(MSGType.Warning,
                            string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_WARNING_IMPORT_COLUMN_IS_NOT_EXIST), col.Label));
                        return;
                    }
                }
            }

            // copy, if some column's value is modified, it fails to copy
            DataTable dtConfig = _dsSPCModeData.Tables[TABLE.MODEL_CONFIG_MST_SPC];
            DataTable dtContext = _dsSPCModeData.Tables[TABLE.MODEL_CONTEXT_MST_SPC];

            DataRow[] drConfigs = dtConfig.Select(COLUMN.MAIN_YN + " = 'Y'", COLUMN.RAWID);
            List<string> contextColumnsForValidation = new List<string>();
            if (drConfigs != null && drConfigs.Length > 0)
            {
                DataRow[] drMainContexts = dtContext.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, drConfigs[0][COLUMN.RAWID]), COLUMN.KEY_ORDER);

                foreach (DataRow drMainContext in drMainContexts)
                {
                    contextColumnsForValidation.Add(drMainContext["CONTEXT_KEY_NAME"].ToString());
                }
            }

            for (int col = 0; col < this.bsprTempForImport.ActiveSheet.Columns.Count; col++)
            {
                string colLabel = this.bsprTempForImport.ActiveSheet.Columns[col].Label;
                if (colLabel == COLUMN.SELECT)
                    continue;

                int colIndexOfBsprData = -1;
                for (int i = 0; i < this.bsprData.ActiveSheet.Columns.Count; i++)
                {
                    if (colLabel.ToUpper() == "RAW_ID")
                    {
                        if (this.bsprData.GetColumnHeaderLabel((int)_ColIdx_CHART_ID).ToUpper() == this.bsprData.GetColumnHeaderLabel(i).ToUpper())
                        {
                            colIndexOfBsprData = i;
                            break;
                        }

                    }

                    if (colLabel.ToUpper() == this.bsprData.GetColumnHeaderLabel(i).ToUpper())
                    {
                        colIndexOfBsprData = i;
                        break;
                    }
                }
                if (-1 == colIndexOfBsprData)
                {
                    MSGHandler.DisplayMessage(MSGType.Warning,
                        string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_WARNING_IMPORT_COLUMN_IS_NOT_EXIST), colLabel));
                    return;
                }

                for (int row = 0; row < this.bsprTempForImport.ActiveSheet.Rows.Count; row++)
                {
                    int rowIndexOfSpread = -1;
                    rowIndexOfSpread = FindRowIndexOfSheet(row, this.bsprTempForImport.ActiveSheet, this.bsprData.ActiveSheet);
                    if (-1 == rowIndexOfSpread)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_RAWID_NOT_EXIST", new string[]{rawId}, null);
                        return;
                    }

                    if (colLabel == this.bsprData.GetColumnHeaderLabel(this._ColIdx_MAIN_YN)
                        || colLabel == this.bsprData.GetColumnHeaderLabel(this._ColIdx_RULE_LIST)
                        || colLabel == this.bsprData.GetColumnHeaderLabel(this._ColIdx_OCAP_ACTION)
                        || colLabel == this.bsprData.GetColumnHeaderLabel((int)_ColIdx_CHART_ID)
                        || colLabel.ToUpper() == "RAW_ID"
                        || colLabel.ToUpper() == "VERSION"
                        || contextColumnsForValidation.Contains(colLabel))
                    {
                        if (this.bsprData.GetCellText(rowIndexOfSpread, colIndexOfBsprData) != this.bsprTempForImport.GetCellText(row, col))
                        {
                            MSGHandler.DisplayMessage(
                                MSGType.Warning,
                                string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_WARNING_IMPORT_COLUMN_VALUE_CANT_BE_MODIFIED), colLabel));
                            this.bsprData.GetDataSource().RejectChanges();
                            return;
                        }
                    }
                    else if (colLabel == this.bsprData.GetColumnHeaderLabel(this._ColIdx_CREATE_BY)
                        || colLabel == this.bsprData.GetColumnHeaderLabel(this._ColIdx_CREATE_DTTS)
                        || colLabel == this.bsprData.GetColumnHeaderLabel(this._ColIdx_LAST_UPDATE_BY)
                        || colLabel == this.bsprData.GetColumnHeaderLabel(this._ColIdx_LAST_UPDATE_DTTS))
                    {
                        continue;
                    }
                    else
                    {
                        this.bsprData.SetCellText(rowIndexOfSpread, colIndexOfBsprData, bsprTempForImport.GetCellText(row, col));
                    }
                }
            }

            // check all cell is validate
            bool isValidate = true;
            for (int col = 0; col < this.bsprData.ActiveSheet.Columns.Count; col++)
            {
                for (int row = 0; row < this.bsprData.ActiveSheet.Rows.Count; row++)
                {
                    ChangeEventArgs e = new ChangeEventArgs(this.bsprData.GetRootWorkbook(), row, col);
                    string msg = this.bsprDataChange(this.bsprData, e);
                    if (msg.Length > 0)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, msg);
                        isValidate = false;
                        break;
                    }
                }
                if (!isValidate)
                    break;
            }

            // apply if validate
            if (isValidate)
            {
                this.bsprData.GetDataSource().AcceptChanges();
                BsprDataCheckboxSetting();
                if (_importcompleted)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_IMPORT", null, null);
                }

            }
            else
            {
                this.bsprData.GetDataSource().RejectChanges();
            }

        }

        private bool FindRawID(int index, SheetView sheet, SheetView targetView)
        {
            string rawId = sheet.GetText(index, (int)_ColIdx_CHART_ID);
            for (int i = 0; i < targetView.Rows.Count; i++)
            {
                if (rawId.Equals(targetView.GetText(i, (int)_ColIdx_CHART_ID)))
                    return true;
            }

            return false;
        }

        private int FindRowIndexOfSheet(int index, SheetView sheet, SheetView targetView)
        {
            string rawId = sheet.GetText(index, (int)_ColIdx_CHART_ID);
            for (int i = 0; i < targetView.Rows.Count; i++)
            {
                if (rawId.Equals(targetView.GetText(i, (int)_ColIdx_CHART_ID)))
                    return i;
            }

            return -1;
        }

        #region ::: User Defined Method.

        private void SpreadDataBinding()
        {
            try
            {
                DataTable dt = ((DataTable)llstDynamicCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL]);
                while (dt != null && dt.Rows.Count > 1)
                {
                    dt.Rows.RemoveAt(0);
                }

                _llstSearchCondition.Clear();
                _llstSearchCondition.Add(Definition.CONDITION_KEY_MODEL_RAWID, this._arrSPCModelRawId);

                this.btxtSPCModelName.Text = this._sSPCGroupName;

                this.initRuleListColumnList();
                this.InitializeBSpread(this.bSpreadDetail, _ruleListColumns, true);
                this.bSpreadDetail.ClearData();

                EESProgressBar.ShowProgress(this, this._lang.GetMessage(Definition.LOADING_DATA), true);

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                //Search data from WebService
                AsyncCallHandler ach = new AsyncCallHandler(EESProgressBar.AsyncCallManager);
                _dsSPCModeData = (DataSet)ach.SendWait(this, "GetMultiSPCModelData", new object[] { _llstSearchCondition }, Timeout.Infinite);

                stopwatch.Stop();
                
                EESProgressBar.CloseProgress(this);

                if (!DSUtil.CheckRowCount(_dsSPCModeData, TABLE.MODEL_MST_SPC))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_ALREADY_ELIMINATED", new string[] { _sSPCModelName }, null);
                    return;
                }               

                DataTable dtConfig = _dsSPCModeData.Tables[TABLE.MODEL_CONFIG_MST_SPC];
                DataTable dtContext = _dsSPCModeData.Tables[TABLE.MODEL_CONTEXT_MST_SPC];
                DataTable dtRuleMst = _dsSPCModeData.Tables[TABLE.MODEL_RULE_MST_SPC];
                this._dtRuleOpt = _dsSPCModeData.Tables[TABLE.MODEL_RULE_OPT_MST_SPC];
                this._dtRules = dtRuleMst;

                LogHandler.ClientLogWrite(string.Format("Process=[Searching],SPC Model Count=[{0}],Take Time=[{1}]ms", dtConfig.Rows.Count, stopwatch.ElapsedMilliseconds));
                stopwatch.Reset();
                stopwatch.Restart();
                EESProgressBar.ShowProgress(this, MSGHandler.GetMessage("PROCESS_LOADING_PAGE_DATA"), false);

                //Bind Dataset to Spread
                //this.bsprData.DataSet = this.BuildData(dtConfig, dtContext, dtRuleMst);
                DataTable dtSPCModelChartList = this.BuildData(dtConfig, dtContext, dtRuleMst);
                
                this._arrAllChartIds.Clear();
                this._arrAllChartIds = new ArrayList(dtSPCModelChartList.AsEnumerable().ToList().Select(o => o.Field<string>(COLUMN.CHART_ID)).ToArray());

                if (TEST_DEFAULT_LOAD_ALL)
                    this.bsprData.DataSet = dtSPCModelChartList;
                else
                {
                    this.bsprData.DataSet = dtSPCModelChartList.Select("MAIN_YN='Y'").CopyToDataTable();
                }

                this.SetMainModelStyle();

                this.SetSpreadColumnProperty();

                stopwatch.Stop();
                LogHandler.ClientLogWrite(string.Format("Process=[Loading],Take Time=[{0}]ms", stopwatch.ElapsedMilliseconds));
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);

                EESProgressBar.CloseProgress(this);
                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message, null, null, true);
                }
                else if (ex.InnerException != null && ex.InnerException.Message.IndexOf("System.OutOfMemoryException") > 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "The number of SPC Model is too big !!! Cann't query success! ", null, null, true);
                }
                else
                {
                    MSGHandler.DisplayMessage(MSGType.Error, ex.Message, null, null, true);
                }
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
            }
        }

        private Dictionary<string,int> SetConfigColumnIndex(DataTable dtConfig)
        {
            Dictionary<string, int> dictIdx = new Dictionary<string, int>();

            dictIdx.Add(COLUMN.RAWID, dtConfig.Columns.IndexOf(COLUMN.RAWID));
            dictIdx.Add(COLUMN.MODEL_RAWID, dtConfig.Columns.IndexOf(COLUMN.MODEL_RAWID));
            dictIdx.Add(COLUMN.MAIN_YN, dtConfig.Columns.IndexOf(COLUMN.MAIN_YN));
            dictIdx.Add(COLUMN.INTERLOCK_YN, dtConfig.Columns.IndexOf(COLUMN.INTERLOCK_YN));
            dictIdx.Add(COLUMN.ACTIVATION_YN, dtConfig.Columns.IndexOf(COLUMN.ACTIVATION_YN));
            dictIdx.Add(COLUMN.PARAM_ALIAS, dtConfig.Columns.IndexOf(COLUMN.PARAM_ALIAS));
            dictIdx.Add(COLUMN.CHART_DESCRIPTION, dtConfig.Columns.IndexOf(COLUMN.CHART_DESCRIPTION));
            dictIdx.Add(COLUMN.UPPER_SPEC, dtConfig.Columns.IndexOf(COLUMN.UPPER_SPEC));
            dictIdx.Add(COLUMN.LOWER_SPEC, dtConfig.Columns.IndexOf(COLUMN.LOWER_SPEC));
            dictIdx.Add(COLUMN.TARGET, dtConfig.Columns.IndexOf(COLUMN.TARGET));
            dictIdx.Add(COLUMN.UPPER_CONTROL, dtConfig.Columns.IndexOf(COLUMN.UPPER_CONTROL));
            dictIdx.Add(COLUMN.LOWER_CONTROL, dtConfig.Columns.IndexOf(COLUMN.LOWER_CONTROL));
            dictIdx.Add(COLUMN.CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.CENTER_LINE));
            dictIdx.Add(COLUMN.RAW_UCL, dtConfig.Columns.IndexOf(COLUMN.RAW_UCL));
            dictIdx.Add(COLUMN.RAW_LCL, dtConfig.Columns.IndexOf(COLUMN.RAW_LCL));
            dictIdx.Add(COLUMN.RAW_CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.RAW_CENTER_LINE));
            dictIdx.Add(COLUMN.STD_UCL, dtConfig.Columns.IndexOf(COLUMN.STD_UCL));
            dictIdx.Add(COLUMN.STD_LCL, dtConfig.Columns.IndexOf(COLUMN.STD_LCL));
            dictIdx.Add(COLUMN.STD_CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.STD_CENTER_LINE));
            dictIdx.Add(COLUMN.RANGE_UCL, dtConfig.Columns.IndexOf(COLUMN.RANGE_UCL));
            dictIdx.Add(COLUMN.RANGE_LCL, dtConfig.Columns.IndexOf(COLUMN.RANGE_LCL));
            dictIdx.Add(COLUMN.RANGE_CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.RANGE_CENTER_LINE));
            dictIdx.Add(COLUMN.EWMA_MEAN_UCL, dtConfig.Columns.IndexOf(COLUMN.EWMA_MEAN_UCL));
            dictIdx.Add(COLUMN.EWMA_MEAN_LCL, dtConfig.Columns.IndexOf(COLUMN.EWMA_MEAN_LCL));
            dictIdx.Add(COLUMN.EWMA_MEAN_CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.EWMA_MEAN_CENTER_LINE));
            dictIdx.Add(COLUMN.EWMA_RANGE_UCL, dtConfig.Columns.IndexOf(COLUMN.EWMA_RANGE_UCL));
            dictIdx.Add(COLUMN.EWMA_RANGE_LCL, dtConfig.Columns.IndexOf(COLUMN.EWMA_RANGE_LCL));
            dictIdx.Add(COLUMN.EWMA_RANGE_CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.EWMA_RANGE_CENTER_LINE));
            dictIdx.Add(COLUMN.EWMA_STD_UCL, dtConfig.Columns.IndexOf(COLUMN.EWMA_STD_UCL));
            dictIdx.Add(COLUMN.EWMA_STD_LCL, dtConfig.Columns.IndexOf(COLUMN.EWMA_STD_LCL));
            dictIdx.Add(COLUMN.EWMA_STD_CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.EWMA_STD_CENTER_LINE));
            dictIdx.Add(COLUMN.MA_UCL, dtConfig.Columns.IndexOf(COLUMN.MA_UCL));
            dictIdx.Add(COLUMN.MA_LCL, dtConfig.Columns.IndexOf(COLUMN.MA_LCL));
            dictIdx.Add(COLUMN.MA_CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.MA_CENTER_LINE));
            dictIdx.Add(COLUMN.MS_UCL, dtConfig.Columns.IndexOf(COLUMN.MS_UCL));
            dictIdx.Add(COLUMN.MS_LCL, dtConfig.Columns.IndexOf(COLUMN.MS_LCL));
            dictIdx.Add(COLUMN.MS_CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.MS_CENTER_LINE));
            dictIdx.Add(COLUMN.MR_UCL, dtConfig.Columns.IndexOf(COLUMN.MR_UCL));
            dictIdx.Add(COLUMN.MR_LCL, dtConfig.Columns.IndexOf(COLUMN.MR_LCL));
            dictIdx.Add(COLUMN.MR_CENTER_LINE, dtConfig.Columns.IndexOf(COLUMN.MR_CENTER_LINE));
            dictIdx.Add(COLUMN.UPPER_TECHNICAL_LIMIT, dtConfig.Columns.IndexOf(COLUMN.UPPER_TECHNICAL_LIMIT));
            dictIdx.Add(COLUMN.LOWER_TECHNICAL_LIMIT, dtConfig.Columns.IndexOf(COLUMN.LOWER_TECHNICAL_LIMIT));

            return dictIdx;
        }

        private Dictionary<string, int> SetContextColumnIndex(DataTable dtContext)
        {
            Dictionary<string, int> dictIdx = new Dictionary<string, int>();

            dictIdx.Add("CONTEXT_KEY_NAME", dtContext.Columns.IndexOf("CONTEXT_KEY_NAME"));
            dictIdx.Add(COLUMN.CONTEXT_VALUE, dtContext.Columns.IndexOf(COLUMN.CONTEXT_VALUE));

            return dictIdx;
        }

        private Dictionary<string, int> SetRuleColumnIndex(DataTable dtRuleMst)
        {
            Dictionary<string, int> dictIdx = new Dictionary<string, int>();

            dictIdx.Add(COLUMN.SPC_RULE_NO, dtRuleMst.Columns.IndexOf(COLUMN.SPC_RULE_NO));
            dictIdx.Add(COLUMN.OCAP_LIST, dtRuleMst.Columns.IndexOf(COLUMN.OCAP_LIST));
            //dictIdx.Add(COLUMN.ALARM_LEVEL_CD, dtRuleMst.Columns.IndexOf(COLUMN.ALARM_LEVEL_CD));

            return dictIdx;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dtConfig"></param>
        /// <param name="dtContext"></param>
        /// <param name="dtRuleMst"></param>
        /// <returns></returns>
        private DataTable BuildData(DataTable dtConfig, DataTable dtContext, DataTable dtRuleMst)
        {
            Dictionary<string, int> dictConfig = this.SetConfigColumnIndex(dtConfig);
            Dictionary<string, int> dictContext = this.SetContextColumnIndex(dtContext);
            Dictionary<string, int> dictRule = this.SetRuleColumnIndex(dtRuleMst);

            DataTable dtSPCModelChartList = new DataTable();
            dtSPCModelChartList.TableName = "MODEL_CHART_LIST";

            #region [1.Add columns]

            dtSPCModelChartList.Columns.Add(" ");
            dtSPCModelChartList.Columns.Add(COLUMN.SELECT, typeof(Boolean));
            dtSPCModelChartList.Columns.Add("MODIFY", typeof(Boolean));                       
            dtSPCModelChartList.Columns.Add(COLUMN.CHART_ID);
            dtSPCModelChartList.Columns.Add(COLUMN.MODEL_RAWID);
            dtSPCModelChartList.Columns.Add(COLUMN.PARAM_ALIAS);
            dtSPCModelChartList.Columns.Add(COLUMN.MAIN_YN);          
            
            //CONTEXT COLUMN 
            DataRow[] drConfigs = dtConfig.Select(COLUMN.MAIN_YN + " = 'Y'", COLUMN.RAWID);
            if (drConfigs != null && drConfigs.Length > 0)
            {
                foreach (DataRow config in drConfigs)
                {
                    DataRow[] drMainContexts = dtContext.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, config[COLUMN.RAWID]), COLUMN.KEY_ORDER);
                    foreach (DataRow drMainContext in drMainContexts)
                    {
                        string colName = drMainContext[dictContext["CONTEXT_KEY_NAME"]].ToString();
                        if (dtSPCModelChartList.Columns.Contains(colName) == false)
                            dtSPCModelChartList.Columns.Add(colName);
                    }
                }
            }
            
            dtSPCModelChartList.Columns.Add(COLUMN.INTERLOCK_YN);
            dtSPCModelChartList.Columns.Add(COLUMN.ACTIVATION_YN);

            //MODEL COLUMN 
            dtSPCModelChartList.Columns.Add(RULE_LIST);
            dtSPCModelChartList.Columns.Add(OCAP_ACTION);
            //dtSPCModelChartList.Columns.Add(COLUMN.ALARM_LEVEL_CD);

            dtSPCModelChartList.Columns.Add(COLUMN.CHART_DESCRIPTION);
            dtSPCModelChartList.Columns.Add(COLUMN.UPPER_SPEC);
            dtSPCModelChartList.Columns.Add(COLUMN.LOWER_SPEC);
            dtSPCModelChartList.Columns.Add(COLUMN.TARGET);

            dtSPCModelChartList.Columns.Add(COLUMN.UPPER_CONTROL);
            dtSPCModelChartList.Columns.Add(COLUMN.LOWER_CONTROL);
            dtSPCModelChartList.Columns.Add(COLUMN.CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.RAW_UCL);
            dtSPCModelChartList.Columns.Add(COLUMN.RAW_LCL);
            dtSPCModelChartList.Columns.Add(COLUMN.RAW_CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.STD_UCL);
            dtSPCModelChartList.Columns.Add(COLUMN.STD_LCL);
            dtSPCModelChartList.Columns.Add(COLUMN.STD_CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.RANGE_UCL);
            dtSPCModelChartList.Columns.Add(COLUMN.RANGE_LCL);
            dtSPCModelChartList.Columns.Add(COLUMN.RANGE_CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.EWMA_MEAN_UCL);
            dtSPCModelChartList.Columns.Add(COLUMN.EWMA_MEAN_LCL);
            dtSPCModelChartList.Columns.Add(COLUMN.EWMA_MEAN_CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.EWMA_RANGE_UCL);
            dtSPCModelChartList.Columns.Add(COLUMN.EWMA_RANGE_LCL);
            dtSPCModelChartList.Columns.Add(COLUMN.EWMA_RANGE_CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.EWMA_STD_UCL);
            dtSPCModelChartList.Columns.Add(COLUMN.EWMA_STD_LCL);
            dtSPCModelChartList.Columns.Add(COLUMN.EWMA_STD_CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.MA_UCL);
            dtSPCModelChartList.Columns.Add(COLUMN.MA_LCL);
            dtSPCModelChartList.Columns.Add(COLUMN.MA_CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.MS_UCL);
            dtSPCModelChartList.Columns.Add(COLUMN.MS_LCL);
            dtSPCModelChartList.Columns.Add(COLUMN.MS_CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.MR_UCL);
            dtSPCModelChartList.Columns.Add(COLUMN.MR_LCL);
            dtSPCModelChartList.Columns.Add(COLUMN.MR_CENTER_LINE);

            dtSPCModelChartList.Columns.Add(COLUMN.UPPER_TECHNICAL_LIMIT);
            dtSPCModelChartList.Columns.Add(COLUMN.LOWER_TECHNICAL_LIMIT);

            #endregion

            //get column index
            this.GetSpreadColumnIndex(dtSPCModelChartList);

            //2.Set row data to datatable by loop
            try
            {
                foreach (DataRow drConfig in dtConfig.Rows)
                {
                    DataRow drChartList = dtSPCModelChartList.NewRow();

                    drChartList[_ColIdx_MODEL_RAWID] = drConfig[dictConfig[COLUMN.MODEL_RAWID]].ToString();
                    drChartList[_ColIdx_CHART_ID] = drConfig[dictConfig[COLUMN.RAWID]].ToString();
                    drChartList[_ColIdx_PARAM_ALIAS] = drConfig[dictConfig[COLUMN.PARAM_ALIAS]].ToString();
                    drChartList[_ColIdx_MAIN_YN] = drConfig[dictConfig[COLUMN.MAIN_YN]].ToString();
                    drChartList[_ColIdx_INTERLOCK_YN] = _ComUtil.NVL(drConfig[dictConfig[COLUMN.INTERLOCK_YN]], "N", true) == "Y" ? true : false;
                    drChartList[_ColIdx_ACTIVATION_YN] = _ComUtil.NVL(drConfig[dictConfig[COLUMN.ACTIVATION_YN]], "N", true) == "Y" ? true : false;

                    //context columns
                    DataRow[] drContexts = dtContext.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, drConfig[dictConfig[COLUMN.RAWID]]));
                    foreach (DataRow drContext in drContexts)
                    {
                        int idx = dictContext["CONTEXT_KEY_NAME"];
                        if (!dtSPCModelChartList.Columns.Contains(drContext[idx].ToString()))
                        {
                            dtSPCModelChartList.Columns.Add(drContext[idx].ToString());
                        }

                        drChartList[drContext[idx].ToString()] = drContext[dictContext[COLUMN.CONTEXT_VALUE]].ToString();
                    }

                    #region columns
                    drChartList[_ColIdx_CHART_DESCRIPTION] = drConfig[dictConfig[COLUMN.CHART_DESCRIPTION]].ToString();
                    drChartList[_ColIdx_UPPER_SPEC] = drConfig[dictConfig[COLUMN.UPPER_SPEC]].ToString();
                    drChartList[_ColIdx_LOWER_SPEC] = drConfig[dictConfig[COLUMN.LOWER_SPEC]].ToString();
                    drChartList[_ColIdx_TARGET] = drConfig[dictConfig[COLUMN.TARGET]].ToString();
                    drChartList[_ColIdx_UPPER_CONTROL] = drConfig[dictConfig[COLUMN.UPPER_CONTROL]].ToString();
                    drChartList[_ColIdx_LOWER_CONTROL] = drConfig[dictConfig[COLUMN.LOWER_CONTROL]].ToString();
                    drChartList[_ColIdx_CENTER_LINE] = drConfig[dictConfig[COLUMN.CENTER_LINE]].ToString();
                    drChartList[_ColIdx_RAW_UCL] = drConfig[dictConfig[COLUMN.RAW_UCL]].ToString();
                    drChartList[_ColIdx_RAW_LCL] = drConfig[dictConfig[COLUMN.RAW_LCL]].ToString();
                    drChartList[_ColIdx_RAW_CENTER_LINE] = drConfig[dictConfig[COLUMN.RAW_CENTER_LINE]].ToString();
                    drChartList[_ColIdx_STD_UCL] = drConfig[dictConfig[COLUMN.STD_UCL]].ToString();
                    drChartList[_ColIdx_STD_LCL] = drConfig[dictConfig[COLUMN.STD_LCL]].ToString();
                    drChartList[_ColIdx_STD_CENTER_LINE] = drConfig[dictConfig[COLUMN.STD_CENTER_LINE]].ToString();
                    drChartList[_ColIdx_RANGE_UCL] = drConfig[dictConfig[COLUMN.RANGE_UCL]].ToString();
                    drChartList[_ColIdx_RANGE_LCL] = drConfig[dictConfig[COLUMN.RANGE_LCL]].ToString();
                    drChartList[_ColIdx_RANGE_CENTER_LINE] = drConfig[dictConfig[COLUMN.RANGE_CENTER_LINE]].ToString();
                    drChartList[_ColIdx_EWMA_MEAN_UCL] = drConfig[dictConfig[COLUMN.EWMA_MEAN_UCL]].ToString();
                    drChartList[_ColIdx_EWMA_MEAN_LCL] = drConfig[dictConfig[COLUMN.EWMA_MEAN_LCL]].ToString();
                    drChartList[_ColIdx_EWMA_MEAN_CENTER_LINE] = drConfig[dictConfig[COLUMN.EWMA_MEAN_CENTER_LINE]].ToString();
                    drChartList[_ColIdx_EWMA_RANGE_UCL] = drConfig[dictConfig[COLUMN.EWMA_RANGE_UCL]].ToString();
                    drChartList[_ColIdx_EWMA_RANGE_LCL] = drConfig[dictConfig[COLUMN.EWMA_RANGE_LCL]].ToString();
                    drChartList[_ColIdx_EWMA_RANGE_CENTER_LINE] = drConfig[dictConfig[COLUMN.EWMA_RANGE_CENTER_LINE]].ToString();
                    drChartList[_ColIdx_EWMA_STD_UCL] = drConfig[dictConfig[COLUMN.EWMA_STD_UCL]].ToString();
                    drChartList[_ColIdx_EWMA_STD_LCL] = drConfig[dictConfig[COLUMN.EWMA_STD_LCL]].ToString();
                    drChartList[_ColIdx_EWMA_STD_CENTER_LINE] = drConfig[dictConfig[COLUMN.EWMA_STD_CENTER_LINE]].ToString();
                    drChartList[_ColIdx_MA_UCL] = drConfig[dictConfig[COLUMN.MA_UCL]].ToString();
                    drChartList[_ColIdx_MA_LCL] = drConfig[dictConfig[COLUMN.MA_LCL]].ToString();
                    drChartList[_ColIdx_MA_CENTER_LINE] = drConfig[dictConfig[COLUMN.MA_CENTER_LINE]].ToString();
                    drChartList[_ColIdx_MS_UCL] = drConfig[dictConfig[COLUMN.MS_UCL]].ToString();
                    drChartList[_ColIdx_MS_LCL] = drConfig[dictConfig[COLUMN.MS_LCL]].ToString();
                    drChartList[_ColIdx_MS_CENTER_LINE] = drConfig[dictConfig[COLUMN.MS_CENTER_LINE]].ToString();
                    drChartList[_ColIdx_MR_UCL] = drConfig[dictConfig[COLUMN.MR_UCL]].ToString();
                    drChartList[_ColIdx_MR_LCL] = drConfig[dictConfig[COLUMN.MR_LCL]].ToString();
                    drChartList[_ColIdx_MR_CENTER_LINE] = drConfig[dictConfig[COLUMN.MR_CENTER_LINE]].ToString();
                    drChartList[_ColIdx_UPPER_TECHNICAL_LIMIT] = drConfig[dictConfig[COLUMN.UPPER_TECHNICAL_LIMIT]].ToString();
                    drChartList[_ColIdx_LOWER_TECHNICAL_LIMIT] = drConfig[dictConfig[COLUMN.LOWER_TECHNICAL_LIMIT]].ToString();
                    #endregion

                    //RULE LIST
                    DataRow[] drRuleMsts = dtRuleMst.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, drConfig[dictConfig[COLUMN.RAWID]]));
                    if (drRuleMsts != null && drRuleMsts.Length > 0)
                    {
                        for (int i = 0; i < drRuleMsts.Length; i++)
                        {
                            if (i == 0)
                            {
                                drChartList[_ColIdx_RULE_LIST] = string.Format("RULE{0}", drRuleMsts[i][dictRule[COLUMN.SPC_RULE_NO]]);
                                drChartList[_ColIdx_OCAP_ACTION] = string.Format("[{0},{1}]", drChartList[_ColIdx_RULE_LIST], drRuleMsts[i][dictRule[COLUMN.OCAP_LIST]]);
                                //drChartList[_ColIdx_ALARM_LEVEL_CD] = string.Format("{0}", drRuleMsts[i][dictRule[COLUMN.ALARM_LEVEL_CD]]);
                            }
                            else
                            {
                                if (_bUseComma)
                                {
                                    drChartList[_ColIdx_RULE_LIST] = string.Format("{0},RULE{1}", drChartList[_ColIdx_RULE_LIST], drRuleMsts[i][dictRule[COLUMN.SPC_RULE_NO]]);
                                }
                                else
                                {
                                    drChartList[_ColIdx_RULE_LIST] = string.Format("{0};RULE{1}", drChartList[_ColIdx_RULE_LIST], drRuleMsts[i][dictRule[COLUMN.SPC_RULE_NO]]);
                                    //drChartList[_ColIdx_ALARM_LEVEL_CD] = string.Format("{0};{1}", drChartList[_ColIdx_ALARM_LEVEL_CD], drRuleMsts[i][dictRule[COLUMN.ALARM_LEVEL_CD]]);
                                }

                                drChartList[_ColIdx_OCAP_ACTION] = string.Format("{0},[RULE{1},{2}]", drChartList[_ColIdx_OCAP_ACTION], drRuleMsts[i][dictRule[COLUMN.SPC_RULE_NO]], drRuleMsts[i][dictRule[COLUMN.OCAP_LIST]]);
                            }
                        }
                    }

                    dtSPCModelChartList.Rows.Add(drChartList);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            dtSPCModelChartList.AcceptChanges();

            this._dtTableOriginal = dtSPCModelChartList;
            //DataSet ds = Common.Class.BigDataTableHelper.SplitDataTableByColumnName(dtSPCModelChartList, "MODEL_RAWID", true);

            bsprData.ClearHead();
            bsprData.UseEdit = true;
            bsprData.UseHeadColor = true;
            bsprData.AllowNewRow = false;

            this.AddSpreadHead(dtSPCModelChartList);
            

            return dtSPCModelChartList;
        }

        private void GetSpreadColumnIndex(DataTable dtSPCModelChartList)
        {
            this._ColIdx_MODEL_RAWID = dtSPCModelChartList.Columns.IndexOf(COLUMN.MODEL_RAWID);
            this._ColIdx_CHART_ID = dtSPCModelChartList.Columns.IndexOf(COLUMN.CHART_ID);
            this._ColIdx_PARAM_ALIAS = dtSPCModelChartList.Columns.IndexOf(COLUMN.PARAM_ALIAS);
            this._ColIdx_MAIN_YN = dtSPCModelChartList.Columns.IndexOf(COLUMN.MAIN_YN);
            this._ColIdx_INTERLOCK_YN = dtSPCModelChartList.Columns.IndexOf(COLUMN.INTERLOCK_YN);
            this._ColIdx_ACTIVATION_YN = dtSPCModelChartList.Columns.IndexOf(COLUMN.ACTIVATION_YN);
            this._ColIdx_RULE_LIST = dtSPCModelChartList.Columns.IndexOf(RULE_LIST);
            this._ColIdx_OCAP_ACTION = dtSPCModelChartList.Columns.IndexOf(OCAP_ACTION);
            //this._ColIdx_ALARM_LEVEL_CD = dtSPCModelChartList.Columns.IndexOf(COLUMN.ALARM_LEVEL_CD);
            this._ColIdx_CHART_DESCRIPTION = dtSPCModelChartList.Columns.IndexOf(COLUMN.CHART_DESCRIPTION);
            this._ColIdx_UPPER_SPEC = dtSPCModelChartList.Columns.IndexOf(COLUMN.UPPER_SPEC);
            this._ColIdx_LOWER_SPEC = dtSPCModelChartList.Columns.IndexOf(COLUMN.LOWER_SPEC);
            this._ColIdx_TARGET = dtSPCModelChartList.Columns.IndexOf(COLUMN.TARGET);
            this._ColIdx_UPPER_CONTROL = dtSPCModelChartList.Columns.IndexOf(COLUMN.UPPER_CONTROL);
            this._ColIdx_LOWER_CONTROL = dtSPCModelChartList.Columns.IndexOf(COLUMN.LOWER_CONTROL);
            this._ColIdx_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.CENTER_LINE);
            this._ColIdx_RAW_UCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.RAW_UCL);
            this._ColIdx_RAW_LCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.RAW_LCL);
            this._ColIdx_RAW_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.RAW_CENTER_LINE);
            this._ColIdx_STD_UCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.STD_UCL);
            this._ColIdx_STD_LCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.STD_LCL);
            this._ColIdx_STD_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.STD_CENTER_LINE);
            this._ColIdx_RANGE_UCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.RANGE_UCL);
            this._ColIdx_RANGE_LCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.RANGE_LCL);
            this._ColIdx_RANGE_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.RANGE_CENTER_LINE);
            this._ColIdx_EWMA_MEAN_UCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.EWMA_MEAN_UCL);
            this._ColIdx_EWMA_MEAN_LCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.EWMA_MEAN_LCL);
            this._ColIdx_EWMA_MEAN_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.EWMA_MEAN_CENTER_LINE);
            this._ColIdx_EWMA_RANGE_UCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.EWMA_RANGE_UCL);
            this._ColIdx_EWMA_RANGE_LCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.EWMA_RANGE_LCL);
            this._ColIdx_EWMA_RANGE_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.EWMA_RANGE_CENTER_LINE);
            this._ColIdx_EWMA_STD_UCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.EWMA_STD_UCL);
            this._ColIdx_EWMA_STD_LCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.EWMA_STD_LCL);
            this._ColIdx_EWMA_STD_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.EWMA_STD_CENTER_LINE);
            this._ColIdx_MA_UCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.MA_UCL);
            this._ColIdx_MA_LCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.MA_LCL);
            this._ColIdx_MA_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.MA_CENTER_LINE);
            this._ColIdx_MS_UCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.MS_UCL);
            this._ColIdx_MS_LCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.MS_LCL);
            this._ColIdx_MS_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.MS_CENTER_LINE);
            this._ColIdx_MR_UCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.MR_UCL);
            this._ColIdx_MR_LCL = dtSPCModelChartList.Columns.IndexOf(COLUMN.MR_LCL);
            this._ColIdx_MR_CENTER_LINE = dtSPCModelChartList.Columns.IndexOf(COLUMN.MR_CENTER_LINE);
            this._ColIdx_UPPER_TECHNICAL_LIMIT = dtSPCModelChartList.Columns.IndexOf(COLUMN.UPPER_TECHNICAL_LIMIT);
            this._ColIdx_LOWER_TECHNICAL_LIMIT = dtSPCModelChartList.Columns.IndexOf(COLUMN.LOWER_TECHNICAL_LIMIT); 
        }

        private void AddSpreadHead(DataTable dtSPCModelChartList)
        {
            for (int i = 0; i < dtSPCModelChartList.Columns.Count; i++)
            {
                string sColumn = dtSPCModelChartList.Columns[i].ColumnName.ToString();

                if (i == (int)iColIdx.DETAIL)
                {
                    //this.bsprData.AddHead(i, sColumn, sColumn, 50, 20, null, null, null, ColumnAttribute.Null, ColumnType.CheckBox, null, null, null, false, true);
                    this.bsprData.AddHead(i, sColumn, sColumn, 50, 20, null, null, null, ColumnAttribute.Null, ColumnType.Null, null, null, null, false, true);
                }
                else if (i == (int)iColIdx.SELECT || i == (int)iColIdx.MODIFY || i == _ColIdx_ACTIVATION_YN || i == _ColIdx_INTERLOCK_YN || i == _ColIdx_ALARM_SUSPENSION)
                {
                    this.bsprData.AddHead(i, sColumn, sColumn, 50, 20, null, null, null, ColumnAttribute.Null, ColumnType.CheckBox, null, null, null, false, true);
                }
                else if (i == _ColIdx_UPPER_CONTROL)
                {
                    this.bsprData.AddHead(i, "MEAN_UCL", sColumn, 90, -1, null, null, null, ColumnAttribute.Null, ColumnType.Null, null, null, null, false, true);
                }
                else if (i == _ColIdx_LOWER_CONTROL)
                {
                    this.bsprData.AddHead(i, "MEAN_LCL", sColumn, 90, -1, null, null, null, ColumnAttribute.Null, ColumnType.Null, null, null, null, false, true);
                }
                else if (i == _ColIdx_CENTER_LINE)
                {
                    this.bsprData.AddHead(i, "MEAN_CENTER", sColumn, 90, -1, null, null, null, ColumnAttribute.Null, ColumnType.Null, null, null, null, false, true);
                }
                //else if (i == _ColIdx_ALARM_LEVEL_CD)
                //{
                //    this.bsprData.AddHead(i, sColumn, sColumn, 90, -1, null, null, null, ColumnAttribute.Null, ColumnType.Null, null, null, null, false, false);
                //}
                else
                {
                    this.bsprData.AddHead(i, sColumn, sColumn, 90, -1, null, null, null, ColumnAttribute.Null, ColumnType.Null, null, null, null, false, true);
                }
            }

            this.bsprData.AddHeadComplete();

            //var checkBoxCellType = new FarPoint.Win.Spread.CellType.CheckBoxCellType();
            //this.bsprData.ActiveSheet.ColumnHeader.Cells[0,(int)iColIdx.DETAIL].CellType = checkBoxCellType;
        }

        private void SetSpreadColumnProperty()
        {
            this.bsprData.Locked = true;
            this.bsprData.ActiveSheet.Columns[(int)iColIdx.SELECT].Locked = false;
            FarPoint.Win.Spread.CellType.TextCellType txtct = new FarPoint.Win.Spread.CellType.TextCellType();
            this.bsprData.ActiveSheet.Columns[(int)iColIdx.DETAIL].CellType = txtct;

            //this.bsprData.ActiveSheet.Columns[_ColIdx_CHART_DESCRIPTION, _ColIdx_LOWER_TECHNICAL_LIMIT].Locked = false;
            //this.bsprData.ActiveSheet.Columns[_ColIdx_ACTIVATION_YN].Locked = false;
            //this.bsprData.ActiveSheet.Columns[_ColIdx_INTERLOCK_YN].Locked = false;
            this.bsprData.ActiveSheet.Columns[this._ColIdx_MODEL_RAWID].Visible = false;
            //this.bsprData.ActiveSheet.Columns[this._ColIdx_ALARM_LEVEL_CD].Visible = false;

            //push column indexs which can edit into the cache 
            _arrEditableIndex.Clear();
            this.bsprData.ActiveSheet.Columns[this._ColIdx_INTERLOCK_YN, this._ColIdx_LOWER_TECHNICAL_LIMIT].Locked = false;
            this.bsprData.ActiveSheet.Columns[this._ColIdx_CHART_ID].Locked = true;
            this.bsprData.ActiveSheet.Columns[this._ColIdx_MAIN_YN].HorizontalAlignment = CellHorizontalAlignment.Center;
            for (int i = this._ColIdx_INTERLOCK_YN; i <= this._ColIdx_LOWER_TECHNICAL_LIMIT; i++)
            {
                if (i == this._ColIdx_CHART_ID)
                    continue;

                if (_arrEditableIndex.Contains(i) == false)
                {
                    _arrEditableIndex.Add(i);
                }
            }

            //## Adjust column size
            float preferredColumnWidth = 0;
            for (int cIdx = 0; cIdx < this.bsprData.ActiveSheet.Columns.Count; cIdx++)
            {
                if (!bsprData.ActiveSheet.Columns[cIdx].Visible)
                {
                    continue;
                }

                if (cIdx == (int)iColIdx.DETAIL)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 20;
                    continue;
                }

                if (cIdx == _ColIdx_SELECT || cIdx == (int)iColIdx.MODIFY)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 50;
                    continue;
                }

                if (cIdx == _ColIdx_CHART_ID)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 75;
                    continue;
                }

                if (cIdx == _ColIdx_MAIN_YN || cIdx == _ColIdx_VERSION || cIdx == _ColIdx_MODE)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 60;
                    continue;
                }

                if (cIdx == _ColIdx_RULE_LIST || cIdx == _ColIdx_OCAP_ACTION || cIdx == _ColIdx_CHART_DESCRIPTION)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 150;
                    continue;
                }

                if (cIdx == _ColIdx_UPPER_SPEC || cIdx == _ColIdx_LOWER_SPEC ||
                    cIdx == _ColIdx_UPPER_CONTROL || cIdx == _ColIdx_LOWER_CONTROL ||
                    cIdx == _ColIdx_RAW_UCL || cIdx == _ColIdx_RAW_LCL ||
                    cIdx == _ColIdx_STD_UCL || cIdx == _ColIdx_STD_LCL ||
                    cIdx == _ColIdx_RANGE_UCL || cIdx == _ColIdx_RANGE_LCL ||
                    cIdx == _ColIdx_EWMA_STD_UCL || cIdx == _ColIdx_EWMA_STD_LCL ||
                    cIdx == _ColIdx_MA_UCL || cIdx == _ColIdx_MA_LCL ||
                    cIdx == _ColIdx_MS_UCL || cIdx == _ColIdx_MS_LCL ||
                    cIdx == _ColIdx_MR_UCL || cIdx == _ColIdx_MR_LCL ||
                    cIdx == _ColIdx_INTERLOCK_YN ||
                    cIdx == _ColIdx_ACTIVATION_YN)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 90;
                    continue;
                }

                if (cIdx == _ColIdx_EWMA_MEAN_UCL || cIdx == _ColIdx_EWMA_MEAN_LCL ||
                    cIdx == _ColIdx_EWMA_RANGE_UCL || cIdx == _ColIdx_EWMA_RANGE_LCL)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 105;
                    continue;
                }

                if (cIdx == _ColIdx_UPPER_TECHNICAL_LIMIT || cIdx == _ColIdx_LOWER_TECHNICAL_LIMIT)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 140;
                    continue;
                }

                if (cIdx == _ColIdx_CREATE_BY || cIdx == _ColIdx_LAST_UPDATE_BY)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 100;
                    continue;
                }

                if (cIdx == _ColIdx_CREATE_DTTS || cIdx == _ColIdx_LAST_UPDATE_DTTS)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 130;
                    continue;
                }

                if(cIdx == _ColIdx_EWMA_RANGE_CENTER_LINE)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 170;
                    continue;
                }

                preferredColumnWidth = _SpreadUtil.GetPreferredColumnWidth(this.bsprData.ActiveSheet, cIdx);

                if (preferredColumnWidth > 150)
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = 150;
                }
                else
                {
                    this.bsprData.ActiveSheet.Columns[cIdx].Width = preferredColumnWidth;
                }
            }

            //this.SetPropertyModelInfomation(-1);

            this.bsprData.UseAutoSort = false;
            this.bsprData.ActiveSheet.ActiveColumn.ResetSortIndicator();

            this.bsprData.LeaveCellAction();
        }

        
        private void SetMainModelStyle()
        {
            DataSet ds = (DataSet)this.bsprData.ActiveSheet.DataSource;
            var mainRows = ds.Tables[0].Select("MAIN_YN='Y'", MAIN_SPREAD_SORT_RULE);
            if (this.bsprData.ActiveSheet.RowCount > 0)
            {
                this.bsprData.ActiveSheet.Rows[0, this.bsprData.ActiveSheet.RowCount - 1].Visible = false;

            }

            _dictExpand.Clear();
            _arrMainChartIds.Clear();
            foreach (DataRow item in mainRows)
            {
                int iMain = ds.Tables[0].Rows.IndexOf(item);
                string chartId = this.bsprData.GetCellText(iMain, this._ColIdx_CHART_ID);
                _dictExpand.Add(chartId, true);

                this.bsprData.ActiveSheet.Rows[iMain].Visible = true;
                this.bsprData.ActiveSheet.Rows[iMain].BackColor = Color.LightGreen;

                string modelId = this.bsprData.GetCellText(iMain, this._ColIdx_MODEL_RAWID);
                var subCount = this._dtTableOriginal.Select(string.Format("MAIN_YN='N' AND MODEL_RAWID='{0}'", modelId)).Length;
                if (subCount > 0)
                    this.bsprData.ActiveSheet.Cells[iMain, (int)iColIdx.DETAIL].CellType = this.CreateButtonCell(EXPAND_TEXT);
            }
            _arrMainChartIds.AddRange(_dictExpand.Keys);
        }

        private void RefreshMainModelStyle()
        {
            DataSet ds = (DataSet)this.bsprData.ActiveSheet.DataSource;
            var mainRows = ds.Tables[0].Select("MAIN_YN='Y'", MAIN_SPREAD_SORT_RULE);

            if (this.bsprData.ActiveSheet.RowCount > 0)
            {
                this.bsprData.ActiveSheet.Rows[0, this.bsprData.ActiveSheet.RowCount - 1].ResetBackColor();
                this.bsprData.ActiveSheet.Cells[0, (int)iColIdx.DETAIL, this.bsprData.ActiveSheet.RowCount - 1, (int)iColIdx.DETAIL].ResetCellType();

                foreach (DataRow item in mainRows)
                {
                    int iMain = ds.Tables[0].Rows.IndexOf(item);
                    this.bsprData.ActiveSheet.Rows[iMain].BackColor = Color.LightGreen;

                    string chartId = this.bsprData.GetCellText(iMain, this._ColIdx_CHART_ID);
                    if(_dictExpand.TryGetValue(chartId,out bool bValue))
                    {
                        this.bsprData.ActiveSheet.Cells[iMain, (int)iColIdx.DETAIL].CellType = this.CreateButtonCell(bValue ? EXPAND_TEXT : COLLAPSE_TEXT);
                    }
                }              
            }
        }
        private void SetButtonEnable(string name, bool enable)
        {
            if (this.bbtnList.Items[name] != null)
            {
                this.bbtnList.Items[name].Enabled = enable;
            }
        }
        #endregion

        private void BsprDataCheckboxSetting()
        {
            if (bsprData.DataSet == null || ((DataSet)bsprData.DataSet).Tables.Count == 0)
            {
                return;
            }

            DataTable dt = ((DataSet)bsprData.DataSet).Tables[0];
            FarPoint.Win.Spread.CellType.CheckBoxCellType cbct = new FarPoint.Win.Spread.CellType.CheckBoxCellType();

            bool hasColumn_INTERLOCK_YN = dt.Columns.Contains(COLUMN.INTERLOCK_YN);
            bool hasColumn_ACTIVATION_YN = dt.Columns.Contains(COLUMN.ACTIVATION_YN);
            bool hasColumn_ALARM_SUSPENSION = USE_SUSPENSION_YN && dt.Columns.Contains(COLUMN.ALARM_SUSPENSION);

            if (hasColumn_INTERLOCK_YN)
            {
                this._ColIdx_INTERLOCK_YN = dt.Columns.IndexOf(COLUMN.INTERLOCK_YN);
                this.bsprData.ActiveSheet.Columns[_ColIdx_INTERLOCK_YN].CellType = cbct;
                this.bsprData.ActiveSheet.Columns[_ColIdx_INTERLOCK_YN].Locked = false;
                this.bsprData.ActiveSheet.Columns[_ColIdx_INTERLOCK_YN].HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
            }

            if (hasColumn_ACTIVATION_YN)
            {
                this._ColIdx_ACTIVATION_YN = dt.Columns.IndexOf(COLUMN.ACTIVATION_YN);
                this.bsprData.ActiveSheet.Columns[_ColIdx_ACTIVATION_YN].CellType = cbct;
                this.bsprData.ActiveSheet.Columns[_ColIdx_ACTIVATION_YN].Locked = false;
                this.bsprData.ActiveSheet.Columns[_ColIdx_ACTIVATION_YN].HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
            }

            if (hasColumn_ALARM_SUSPENSION)
            {
                this._ColIdx_ALARM_SUSPENSION = dt.Columns.IndexOf(COLUMN.ALARM_SUSPENSION);
                this.bsprData.ActiveSheet.Columns[dt.Columns.IndexOf(COLUMN.ALARM_SUSPENSION)].CellType = cbct;
                this.bsprData.ActiveSheet.Columns[dt.Columns.IndexOf(COLUMN.ALARM_SUSPENSION)].Locked = false;
                this.bsprData.ActiveSheet.Columns[dt.Columns.IndexOf(COLUMN.ALARM_SUSPENSION)].HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
            }

            bool hasColumn_SELECT = dt.Columns.Contains(COLUMN.SELECT);
            if (hasColumn_SELECT)
            {
                FarPoint.Win.Spread.CellType.CheckBoxCellType cbct2 = new FarPoint.Win.Spread.CellType.CheckBoxCellType();

                this._ColIdx_SELECT = dt.Columns.IndexOf(COLUMN.SELECT);
                this.bsprData.ActiveSheet.Columns[_ColIdx_SELECT].CellType = cbct;
                this.bsprData.ActiveSheet.Columns[_ColIdx_SELECT].Locked = false;
                this.bsprData.ActiveSheet.Columns[_ColIdx_SELECT].HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
                
            }

            for (int i = 0; i < this.bsprData.ActiveSheet.RowCount; i++)
            {

                if (hasColumn_INTERLOCK_YN)
                {
                    if (this.bsprData.ActiveSheet.Cells[i, _ColIdx_INTERLOCK_YN].Value == null)
                    {
                        _importcompleted = false;
                        MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_INTERLOCK_CANT_MODIFY", null, null);
                        break;
                    }
                    else
                    {
                        if (this.bsprData.ActiveSheet.Cells[i, _ColIdx_INTERLOCK_YN].Value.ToString() == Definition.VARIABLE_Y ||
                            this.bsprData.ActiveSheet.Cells[i, _ColIdx_INTERLOCK_YN].Value.ToString().ToUpper() == "TRUE")
                        {
                            this.bsprData.ActiveSheet.Cells[i, _ColIdx_INTERLOCK_YN].Value = true;
                            this.bsprData.ActiveSheet.Cells[i, _ColIdx_INTERLOCK_YN].Text = Definition.VARIABLE_TRUE;
                        }
                        else
                        {
                            this.bsprData.ActiveSheet.Cells[i, _ColIdx_INTERLOCK_YN].Value = false;
                            this.bsprData.ActiveSheet.Cells[i, _ColIdx_INTERLOCK_YN].Text = Definition.VARIABLE_FALSE;
                        }
                    }
                }

                if (hasColumn_ACTIVATION_YN)
                {
                    if (this.bsprData.ActiveSheet.Cells[i, _ColIdx_ACTIVATION_YN].Value == null)
                    {
                        _importcompleted = false;
                        MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_ACTIVATION_CANT_MODIFY", null, null);
                        break;
                    }
                    if (this.bsprData.ActiveSheet.Cells[i, _ColIdx_ACTIVATION_YN].Value.ToString() == Definition.VARIABLE_Y ||
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ACTIVATION_YN].Value.ToString().ToUpper() == "TRUE")
                    {
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ACTIVATION_YN].Value = true;
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ACTIVATION_YN].Text = Definition.VARIABLE_TRUE;
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ACTIVATION_YN].Value = false;
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ACTIVATION_YN].Text = Definition.VARIABLE_FALSE;
                    }
                }

                if (hasColumn_ALARM_SUSPENSION)
                {
                    if (this.bsprData.ActiveSheet.Cells[i, dt.Columns.IndexOf(COLUMN.ALARM_SUSPENSION)].Value == null)
                    {
                        _importcompleted = false;
                        MSGHandler.DisplayMessage(MSGType.Warning, "SPC_INFO_ALARM_SUSPENSION_CANT_MODIFY", null, null);
                        break;
                    }
                    if (this.bsprData.ActiveSheet.Cells[i, _ColIdx_ALARM_SUSPENSION].Value.ToString() == Definition.VARIABLE_Y ||
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ALARM_SUSPENSION].Value.ToString().ToUpper() == "TRUE")
                    {
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ALARM_SUSPENSION].Value = true;
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ALARM_SUSPENSION].Text = Definition.VARIABLE_TRUE;
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ALARM_SUSPENSION].Value = false;
                        this.bsprData.ActiveSheet.Cells[i, _ColIdx_ALARM_SUSPENSION].Text = Definition.VARIABLE_FALSE;
                    }
                }
            }
        }

        public DataSet GetMultiSPCModelData(LinkedList searchCondition)
        {
            //return BISTel.eSPC.Custom.Page.Common.Class.CommonPageUtilUsingThread.GetMultiSPCModelDataNew(searchCondition.GetSerialData());
            return BISTel.eSPC.Custom.Page.Common.Class.CommonPageUtilUsingThread.GetMultiSPCModelData(this._wsSPCCustom, searchCondition.GetSerialData());
        }

        private string CheckActivation(int indexRow)
        {
            if (this.isMain(indexRow))
            {
                if (!this.isActivated(indexRow))
                {
                    for (int i = 0; i < this.bsprData.ActiveSheet.RowCount; i++)
                    {
                        if (this.isActivated(i) && !this.isMain(i))
                        {
                            return "You can not deactivate the main configuration when the sub configuration is active.";
                        }
                    }
                }
            }
            else
            {
                if (this.isActivated(indexRow))
                {
                    for (int i = 0; i < this.bsprData.ActiveSheet.RowCount; i++)
                    {
                        if (!this.isActivated(i) && this.isMain(i))
                        {
                            return "You can not activate the sub configuration when the main configuration is inactive.";
                        }
                    }

                }
            }

            return string.Empty;
        }

        public void bsprData_SelectionChanged(object sender, FarPoint.Win.Spread.SelectionChangedEventArgs e)
        {
            this._bsprDataSelectedRange = e.Range;
        }

        private bool isMain(int indexRow)
        {
            if ((string)this.bsprData.GetCellValue(indexRow, (int)_ColIdx_MAIN_YN) == Definition.VARIABLE_Y)
            {
                return true;
            }
            return false;
        }

        private bool isActivated(int indexRow)
        {
            if ((string)this.bsprData.GetCellValue(indexRow, _ColIdx_ACTIVATION_YN) == Definition.VARIABLE_TRUE || (string)this.bsprData.GetCellValue(indexRow, _ColIdx_ACTIVATION_YN) == Definition.VARIABLE_Y)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Check it is included in selected rows(not select column)
        /// </summary>
        /// <param name="indexRow">index of row</param>
        /// <returns>True or false</returns>
        private bool IsSelectedRow(int indexRow)
        {
            if (this._bsprDataSelectedRange.Row <= indexRow
                && indexRow <= this._bsprDataSelectedRange.Row + this._bsprDataSelectedRange.RowCount - 1)
                return true;

            return false;
        }

        private void ClickToExpand(int iRow)
        {
            bool isMain = this.bsprData.GetCellText(iRow, (int)_ColIdx_MAIN_YN) == Definition.VARIABLE_Y;
            if (isMain)
            {
                FarPoint.Win.Spread.CellType.ButtonCellType buttonCell = (FarPoint.Win.Spread.CellType.ButtonCellType)this.bsprData.ActiveSheet.Cells[iRow, (int)iColIdx.DETAIL].Editor;
                bool isCollapsed = buttonCell.Text.Equals(EXPAND_TEXT);
                DataSet dsOld = (DataSet)this.bsprData.ActiveSheet.DataSource;
                DataTable dt = dsOld.Tables[0];

                EESProgressBar.ShowProgress(this, "Operation is in progress, please wait...");

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                string modelId = this.bsprData.GetCellText(iRow, this._ColIdx_MODEL_RAWID);
                string chartId = this.bsprData.GetCellText(iRow, this._ColIdx_CHART_ID);
                if(_dictExpand.ContainsKey(chartId))
                {
                    _dictExpand[chartId] = isCollapsed ? false : true;
                }

                var subRows = dt.Select(string.Format("MAIN_YN='N' AND MODEL_RAWID='{0}'", modelId), MAIN_SPREAD_SORT_RULE);

                //测试用
                if (TEST_DEFAULT_LOAD_ALL == false)
                {
                    var oriSubRows = this._dtTableOriginal.Select(string.Format("MAIN_YN='N' AND MODEL_RAWID='{0}'", modelId), MAIN_SPREAD_SORT_RULE);
                    if (isCollapsed)
                    {
                        if (subRows.Length == 0 && oriSubRows.Length > 0)
                        {
                            dsOld.Dispose();

                            dt.Merge(oriSubRows.CopyToDataTable());
                            DataView dv = dt.DefaultView;
                            dv.Sort = MAIN_SPREAD_SORT_RULE;

                            DataSet dsNew = new DataSet();
                            dsNew.Tables.Add(dv.ToTable());
                            
                            this.bsprData.ActiveSheet.DataSource = dsNew;
                        }
                    }
                }

                int iStart = iRow + 1;
                int iEnd = iStart;

                DataRow dr = subRows.LastOrDefault();
                if (dr != null)
                {
                    iEnd = dt.Rows.IndexOf(dr);
                }

                if (iEnd >= iStart && this.bsprData.ActiveSheet.RowCount > iEnd)
                {
                    //Batch set visible by row index
                    this.bsprData.ActiveSheet.Rows[iStart, iEnd].Visible = isCollapsed;
                    //buttonCell.Text = isCollapsed ? COLLAPSE_TEXT : EXPAND_TEXT;
                    this.RefreshMainModelStyle();
                }
                //this.bsprData.ActiveSheet.Columns[(int)iColIdx.DETAIL].Width = 20;
                this.SetSpreadColumnProperty();

                this.BsprDataCheckboxSetting();

                stopwatch.Stop();
                LogHandler.ClientLogWrite(string.Format("Process=[{1}],Take Time=[{0}]ms", stopwatch.ElapsedMilliseconds, isCollapsed ? "EXPAND" : "COLLAPSE"));
                EESProgressBar.CloseProgress(this);
            }
        }

        private void InitDetailButtons()
        {
            //Init button
            this.bbtnListRule.Items.Clear();
            this.bbtnListRule.Items.Add("ADD_PROP");
            this.bbtnListRule.Items.Add("REMOVE");
            this.bbtnListRule.Items.Add("BTN_APPLY");
            this.bbtnListRule.Show();
            this.bSpreadDetail.ContextMenu = this.bbtnListRule.ContextMenu;
            base.ApplyAuthory(this.bbtnListRule);
        }



        private void InitializeBSpread(BSpread bSpread, string[] columns, bool isVisibleColumn)
        {
            bSpread.ClearHead();

            for (int i = 0; i < columns.Length; i++)
            {
                //Colum#Name#ReadOnly#Width#Visible
                string[] fieldInfo = columns[i].Split('#');

                if ("SELECT".Equals(fieldInfo[0]))
                {
                    bSpread.AddHead(i, fieldInfo[1], fieldInfo[0], 50, 0, "", "", "", ColumnAttribute.Null, ColumnType.CheckBox, null, "", "", true, true);
                    continue;
                }

                ColumnAttribute columnAttribute = ColumnAttribute.ReadOnly;
                if ("false".Equals(fieldInfo[2]))
                    columnAttribute = ColumnAttribute.Null;

                int width = 50;
                if (!"NULL".Equals(fieldInfo[3]))
                    int.TryParse(fieldInfo[3], out width);

                bool visible = true;
                if (!"NULL".Equals(fieldInfo[4]))
                    Boolean.TryParse(fieldInfo[4],out visible);

                bSpread.AddHead(i, fieldInfo[1], fieldInfo[0], width, 0, "", "", "", columnAttribute, ColumnType.Null, null, "", "", visible, visible);
            }

            bSpread.AddHeadComplete();
            bSpread.UseAutoSort = false;
            bSpread.UseEdit = true;
            bSpread.UseSpreadEdit = true;
            if (!isVisibleColumn)
                bSpread.HeadHeight = 0;
        }

        private void initRuleListColumnList()
        {
            _ruleListColumns = new string[25];
            //Colum#Name#ReadOnly#Width#Visible
            _ruleListColumns[0] = "SELECT#SELECT#NULL#50#NULL#NULL";
            _ruleListColumns[1] = "CHART_ID#CHART_ID#false#90#NULL#NULL";
            _ruleListColumns[2] = "MODEL_RULE_RAWID#MODEL_RULE_RAWID#NULL#90#false#NULL";
            _ruleListColumns[3] = "SPC_RULE_NO#SPC RULE NO#false#90#NULL#NULL";
            _ruleListColumns[4] = "OCAP#OCAP#false#140#NULL#NULL";
            _ruleListColumns[5] = "ALARM_LEVEL#ALARM LEVEL#false#90#NULL#NULL";
            _ruleListColumns[6] = "RULE_ORDER#RULE ORDER#false#90#NULL#NULL";
            _ruleListColumns[7] = "N1#N#false#90#NULL#NULL";
            _ruleListColumns[8] = "M#M#false#90#NULL#NULL";
            _ruleListColumns[9] = "N2#n#false#90#NULL#NULL";
            _ruleListColumns[10] = "TREND_LIMIT#Trend limit#false#90#NULL#NULL";
            _ruleListColumns[11] = "VIOLATION_COUNT#Violation count#false#90#NULL#NULL";
            _ruleListColumns[12] = "LIST_OF_RULES#List of Rules#false#90#NULL#NULL";
            _ruleListColumns[13] = "SAMPLE_COUNT#Sample count#false#90#NULL#NULL";
            _ruleListColumns[14] = "CENTER_LINE#Center line#NULL#90#NULL#NULL";
            _ruleListColumns[15] = "LCL#LCL#NULL#90#NULL#NULL";
            _ruleListColumns[16] = "UCL#UCL#NULL#90#NULL#NULL";
            _ruleListColumns[17] = "USL#USL#NULL#90#NULL#NULL";
            _ruleListColumns[18] = "LSL#LSL#NULL#90#NULL#NULL";
            _ruleListColumns[19] = "UTL#UTL#NULL#90#NULL#NULL";
            _ruleListColumns[20] = "LTL#LTL#NULL#90#NULL#NULL";
            _ruleListColumns[21] = "ZONE_A#zone A#NULL#90#NULL#NULL";
            _ruleListColumns[22] = "ZONE_B#zone B#NULL#90#NULL#NULL";
            _ruleListColumns[23] = "ZONE_C#zone C#NULL#90#NULL#NULL";
            _ruleListColumns[24] = "LAMBDA#lambda#NULL#90#NULL#NULL";

        }


        private void RefreshDetailSpread(int iRow)
        {
            DataSet ds = this.bSpreadDetail.DataSource as DataSet;
            string sConfigRawID = this.bsprData.ActiveSheet.GetText(iRow, this._ColIdx_CHART_ID);
            bool bChecked = this.bsprData.ActiveSheet.GetText(iRow, (int)iColIdx.SELECT).Equals(Definition.VARIABLE_TRUE);

            if (!bChecked)
            {
                if (!_selectChartIdArray.Contains(sConfigRawID))
                {
                    _selectChartIdChanged = true;
                    _selectChartIdArray.Add(sConfigRawID);
                    _selectChartRowInfo.Add(sConfigRawID, iRow);
                }

                string ruleRowsIndex = string.Empty;


                var rows = this._dtRules.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, sConfigRawID));
                foreach (DataRow row in rows)
                {
                    var rowCount = bSpreadDetail.ActiveSheet.RowCount;
                    bSpreadDetail.ActiveSheet.AddRows(rowCount, 1);
                    bSpreadDetail.ActiveSheet.Cells[rowCount, (int)iDetailColIdx.MODEL_CONFIG_RAWID].Text = sConfigRawID;
                    bSpreadDetail.ActiveSheet.Cells[rowCount, (int)iDetailColIdx.MODEL_RULE_RAWID].Text = row["RAWID"].ToString();
                    bSpreadDetail.ActiveSheet.Cells[rowCount, (int)iDetailColIdx.SPC_RULE_NO].Text = row["SPC_RULE_NO"].ToString();
                    bSpreadDetail.ActiveSheet.Cells[rowCount, (int)iDetailColIdx.OCAP].Text = row["OCAP_LIST"].ToString();
                    bSpreadDetail.ActiveSheet.Cells[rowCount, (int)iDetailColIdx.ALARM_LEVEL].Text = row["ALARM_LEVEL_CD"].ToString();
                    bSpreadDetail.ActiveSheet.Cells[rowCount, (int)iDetailColIdx.RULE_ORDER].Text = row["RULE_ORDER"].ToString();
                    //this.bSpreadDetail.ActiveSheet.Rows[rowCount].Locked = false;

                    DataRow[] optRows;
                    if (row["RAWID"] != DBNull.Value)
                    {
                        optRows = this._dtRuleOpt.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_RULE_RAWID, row["RAWID"]));
                    }
                    else
                    {
                        optRows = this._dtRuleOpt.Select(string.Format("{0} = '{1}'", "RULE_RAW_ID", row["RULE_RAW_ID"]));
                    }

                    foreach (DataRow optRow in optRows)
                    {
                        //bSpreadDetail.ActiveSheet.Cells[rowCount, (int)iDetailColIdx.RULE_ORDER].Text = row["RULE_ORDER"].ToString();
                        string optName = optRow["OPTION_NAME"].ToString();
                        if ("N".Equals(optName))
                            optName = "N1";

                        if ("n".Equals(optName))
                            optName = "N2";

                        optName = optName.Replace(" ", "_");

                        iDetailColIdx iDetailCol = (iDetailColIdx)Enum.Parse(typeof(iDetailColIdx), optName.ToUpper());

                        bSpreadDetail.ActiveSheet.Cells[rowCount, (int)iDetailCol].Text = optRow["RULE_OPTION_VALUE"].ToString();
                    }
                }
            }
            else
            {
                if (_selectChartIdArray.Contains(sConfigRawID))
                {
                    _selectChartIdChanged = true;
                    _selectChartIdArray.Remove(sConfigRawID);
                    _selectChartRowInfo.Remove(sConfigRawID);
                }
            }

            Stack removeIndex = new Stack();

            for (int i = 0; i < bSpreadDetail.ActiveSheet.RowCount; i++)
            {
                string sConfigRawIDTemp = this.bSpreadDetail.ActiveSheet.GetText(i, (int)iDetailColIdx.MODEL_CONFIG_RAWID);

                if (bChecked)
                {
                    if (sConfigRawID.Equals(sConfigRawIDTemp))
                    {
                        removeIndex.Push(i);
                    }
                }

                string[] items = (string[])_selectChartIdArray.ToArray(typeof(string));
                SpreadStyleUtil.GetComboBoxCellTypeByValue(this.bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.MODEL_CONFIG_RAWID], items, items, sConfigRawIDTemp);

                string ruleNo = bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.SPC_RULE_NO].Text;
                FarPoint.Win.Spread.CellType.ComboBoxCellType ruleNoCellType = SpreadStyleUtil.GetComboBoxCellTypeByValue(this.bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.SPC_RULE_NO], _ruleNos, _ruleNos, ruleNo);
                ruleNoCellType.EditorValueChanged += new EventHandler(ruleNoComboBoxList_TextChanged);


                EditorNotifyEventArgs e = new EditorNotifyEventArgs(null, null, i, (int)iDetailColIdx.SPC_RULE_NO);
                bSpreadDetail_ComboSelChange(ruleNo, e);


                if (this.bSpreadDetail.ActiveSheet.GetControl(string.Format("{0}_{1}", sConfigRawIDTemp, ruleNo)) != null)
                    this.bSpreadDetail.ActiveSheet.RemoveControl(string.Format("{0}_{1}", sConfigRawIDTemp, ruleNo));
                SpreadStyleUtil.SpreadComboCheckBoxList ocapComboCheckBoxList = new SpreadStyleUtil.SpreadComboCheckBoxList();
                ocapComboCheckBoxList.Name = string.Format("{0}_{1}", sConfigRawIDTemp, ruleNo);
                ocapComboCheckBoxList.DataSource = items;
                ocapComboCheckBoxList.Dock = DockStyle.Fill;
                ocapComboCheckBoxList.ValueMember = "CODE";
                ocapComboCheckBoxList.DisplayMember = "CODE";
                ocapComboCheckBoxList.DataSource = this._dsOcap.Copy();
                ocapComboCheckBoxList.Text = this.bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.OCAP].Text.Replace(";",",");
                ocapComboCheckBoxList.TextChanged += new EventHandler(ocapComboCheckBoxList_TextChanged);
                ocapComboCheckBoxList.Tag = this.bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.OCAP];
                this.bSpreadDetail.ActiveSheet.AddControl(ocapComboCheckBoxList, i, (int)iDetailColIdx.OCAP);

                string alarmLevel=bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.ALARM_LEVEL].Text;
                SpreadStyleUtil.GetComboBoxCellTypeByValue(this.bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.ALARM_LEVEL], _alarmLevels, _alarmLevels, alarmLevel);
                
            }

            foreach(int rowindex in removeIndex)
            {
                string ruleNo = bSpreadDetail.ActiveSheet.Cells[rowindex, (int)iDetailColIdx.SPC_RULE_NO].Text;
                bSpreadDetail.ActiveSheet.RemoveControl(string.Format("{0}_{1}", sConfigRawID, ruleNo));
                bSpreadDetail.ActiveSheet.RemoveRows(rowindex, 1);
            }

        }

        private void ocapComboCheckBoxList_TextChanged(object sender, EventArgs e)
        {
            BCheckCombo cbo = sender as BCheckCombo;           
            ((FarPoint.Win.Spread.Cell)cbo.Tag).Text= cbo.Text.Trim().Replace(",", ";");
        }

        private void ruleNoComboBoxList_TextChanged(object sender, EventArgs e)
        {
            //this.bSpreadDetail.LeaveCellAction();
            //this.bSpreadDetail.ActiveSheet.Cells[0, 0].CanFocus = false;
            //this.bSpreadDetail.ActiveSheet.Cells[0, 0].ResetCanFocus();
            //this.bsprData.Focus();
        }

        private void ExpandExcute(bool bExpand, DataTable dt)
        {
            int iStart = -1;
            int iEnd = 0;
            foreach (var chartId in _arrMainChartIds)
            {
                var row = dt.Select(string.Format("MAIN_YN='Y' AND {0}='{1}'", COLUMN.CHART_ID, chartId), MAIN_SPREAD_SORT_RULE).FirstOrDefault();
                int mainIdx = dt.Rows.IndexOf(row);

                this.bsprData.ActiveSheet.Rows[mainIdx].BackColor = Color.LightGreen;
                this.bsprData.ActiveSheet.Cells[mainIdx, (int)iColIdx.DETAIL].CellType = this.CreateButtonCell(bExpand ? COLLAPSE_TEXT : EXPAND_TEXT);
                if (_dictExpand.ContainsKey(chartId.ToString()))
                {
                    _dictExpand[chartId.ToString()] = bExpand ? false : true;
                }

                if (iStart == -1)
                    iStart = mainIdx;
                else
                    iEnd = mainIdx;

                if (iEnd > iStart)
                {
                    this.bsprData.ActiveSheet.Rows[iStart + 1, iEnd - 1].Visible = bExpand;
                    iStart = iEnd;
                }
            }

            if (bExpand == false)
                this.bsprData.ActiveSheet.Rows[iEnd + 1, this.bsprData.ActiveSheet.RowCount - 1].Visible = false;
        }

        private void ExpandAll(bool bExpand)
        {
            EESProgressBar.ShowProgress(this, "Operation is in progress, please wait...");
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            if (bExpand)
            {
                this.bsprData.DataSet = this._dtTableOriginal;

                this.ExpandExcute(true, this._dtTableOriginal);
            }
            else
            {
                DataSet ds = this.bsprData.ActiveSheet.DataSource as DataSet;
                if (ds.Tables[0].Select("MAIN_YN='N'").Length == 0)
                    return;

                this.ExpandExcute(false, ds.Tables[0]);
            }
            
            this.SetSpreadColumnProperty();

            this.BsprDataCheckboxSetting();

            stopwatch.Stop();
            LogHandler.ClientLogWrite(string.Format("Process=[{1}],Take Time=[{0}]ms", stopwatch.ElapsedMilliseconds, bExpand ? "EXPAND" : "COLLAPSE"));
            EESProgressBar.CloseProgress(this);
        }

        #region Events
        public void bbtnList_ButtonClick(string name)
        {
            if (_sLineRawid == null || _sAreaRawid == null || this._sEQPModel == null)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SEARCH", null, null);
                return;
            }

            if (name.Equals("BTN_EXPAND_ALL"))
            {
                this.ExpandAll(true);
            }
            if (name.Equals("BTN_COLLAPSE_ALL"))
            {
                this.ExpandAll(false);
            }
            if (name.Equals("BTN_VALIDATION"))
            {
                //todo
                string validationResult=Validation();
                if (validationResult.Length > 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, validationResult, null, null);
                    return;
                }

                MSGHandler.DisplayMessage(MSGType.Information, "数据校验成功.", null, null);
                SetButtonEnable("BTN_SPC_SAVE", true);
            }
            else if (name.Equals("BTN_SPC_SAVE"))
            {
                if (bsprData.ActiveSheet.RowCount <= 0) return;

                if (!this._bsprDataValidate)
                {
                    this.bsprData.LeaveCellAction();
                    return;
                }

                try
                {

                    string changedItems = string.Empty;

                    DataSet _dsTemp = (DataSet)this.bsprData.DataSource;
                    DataTable _dtTemp = _dsTemp.Tables[0];
                    ArrayList arrTempRawID = new ArrayList();
                    ArrayList arrTempInterlock = new ArrayList();
                    ArrayList arrTempActivation = new ArrayList();
                    ArrayList arrTempAlarmSuspension = new ArrayList();
                    ArrayList arrTempMainYN = new ArrayList();

                    ArrayList arrTempSpecRawID = new ArrayList();
                    ArrayList arrTempSpecMainYN = new ArrayList();

                    //SPC-676 By Louis
                    ArrayList arrTempChartDescription = new ArrayList();

                    ArrayList arrTempUPPER_SPEC = new ArrayList();
                    ArrayList arrTempLOWER_SPEC = new ArrayList();
                    ArrayList arrTempUPPER_CONTROL = new ArrayList();
                    ArrayList arrTempLOWER_CONTROL = new ArrayList();
                    ArrayList arrTempRAW_UCL = new ArrayList();
                    ArrayList arrTempRAW_LCL = new ArrayList();
                    ArrayList arrTempSTD_UCL = new ArrayList();
                    ArrayList arrTempSTD_LCL = new ArrayList();
                    ArrayList arrTempRANGE_UCL = new ArrayList();
                    ArrayList arrTempRANGE_LCL = new ArrayList();
                    ArrayList arrTempEWMA_MEAN_UCL = new ArrayList();
                    ArrayList arrTempEWMA_MEAN_LCL = new ArrayList();
                    ArrayList arrTempEWMA_RANGE_UCL = new ArrayList();
                    ArrayList arrTempEWMA_RANGE_LCL = new ArrayList();
                    ArrayList arrTempEWMA_STD_UCL = new ArrayList();
                    ArrayList arrTempEWMA_STD_LCL = new ArrayList();
                    ArrayList arrTempMA_UCL = new ArrayList();
                    ArrayList arrTempMA_LCL = new ArrayList();
                    ArrayList arrTempMS_UCL = new ArrayList();
                    ArrayList arrTempMS_LCL = new ArrayList();
                    ArrayList arrTempMR_UCL = new ArrayList();
                    ArrayList arrTempMR_LCL = new ArrayList();
                    ArrayList arrTempUPPER_TECHNICAL_LIMIT = new ArrayList();
                    ArrayList arrTempLOWER_TECHNICAL_LIMIT = new ArrayList();
                    ArrayList arrTempTARGET = new ArrayList();
                    ArrayList arrTempCENTER_LINE = new ArrayList();
                    ArrayList arrTempRAW_CENTER_LINE = new ArrayList();
                    ArrayList arrTempSTD_CENTER_LINE = new ArrayList();
                    ArrayList arrTempRANGE_CENTER_LINE = new ArrayList();
                    ArrayList arrTempEWMA_MEAN_CENTER_LINE = new ArrayList();
                    ArrayList arrTempEWMA_RANGE_CENTER_LINE = new ArrayList();
                    ArrayList arrTempEWMA_STD_CENTER_LINE = new ArrayList();
                    ArrayList arrTempMA_CENTER_LINE = new ArrayList();
                    ArrayList arrTempMS_CENTER_LINE = new ArrayList();
                    ArrayList arrTempMR_CENTER_LINE = new ArrayList();
                    ArrayList arrTempSTD = new ArrayList();
                    ArrayList arrTempZONE_A_UCL = new ArrayList();
                    ArrayList arrTempZONE_A_LCL = new ArrayList();
                    ArrayList arrTempZONE_B_UCL = new ArrayList();
                    ArrayList arrTempZONE_B_LCL = new ArrayList();
                    ArrayList arrTempZONE_C_UCL = new ArrayList();
                    ArrayList arrTempZONE_C_LCL = new ArrayList();
                    ArrayList arrConfigChangeCnt = new ArrayList();
                    ArrayList arrSuspensionChangeCnt = new ArrayList();
                    LinkedList llConfigList = new LinkedList();

                    bool bDescChange = false;
                    bool bLimitChange = false;
                    bool bSuspensionChange = false;
                    bool bConfigChange = false;

                    for (int i = 0; i < bsprData.ActiveSheet.RowCount; i++)
                    {
                        string modifyYN = bsprData.ActiveSheet.Cells[i, 2].Value.ToString();

                        if (!"TRUE".Equals(modifyYN.ToUpper()))
                            continue;

                    //    for (int i = 0; i < this._dtTableOriginal.Rows.Count; i++)
                    //{
                        //바뀐 경우만 Check
                        //if (_dtTableOriginal.Rows[i][COLUMN.CHART_ID].ToString() == _dtTemp.Rows[i][COLUMN.CHART_ID].ToString() &&
                        //    (
                        //        (
                        //            (_dtTableOriginal.Rows[i][COLUMN.INTERLOCK_YN].ToString() == Definition.VARIABLE_FALSE || _dtTableOriginal.Rows[i][COLUMN.INTERLOCK_YN].ToString() == Definition.VARIABLE_N) &&
                        //            (_dtTemp.Rows[i][COLUMN.INTERLOCK_YN].ToString() == Definition.VARIABLE_TRUE || _dtTemp.Rows[i][COLUMN.INTERLOCK_YN].ToString() == Definition.VARIABLE_Y)
                        //        ) ||
                        //        (
                        //            (_dtTableOriginal.Rows[i][COLUMN.ACTIVATION_YN].ToString() == Definition.VARIABLE_FALSE || _dtTableOriginal.Rows[i][COLUMN.ACTIVATION_YN].ToString() == Definition.VARIABLE_N) &&
                        //            (_dtTemp.Rows[i][COLUMN.ACTIVATION_YN].ToString() == Definition.VARIABLE_TRUE || _dtTemp.Rows[i][COLUMN.ACTIVATION_YN].ToString() == Definition.VARIABLE_Y)
                        //        ) ||
                        //        (
                        //            (_dtTableOriginal.Rows[i][COLUMN.INTERLOCK_YN].ToString() == Definition.VARIABLE_TRUE || _dtTableOriginal.Rows[i][COLUMN.INTERLOCK_YN].ToString() == Definition.VARIABLE_Y) &&
                        //            (_dtTemp.Rows[i][COLUMN.INTERLOCK_YN].ToString() == Definition.VARIABLE_FALSE || _dtTemp.Rows[i][COLUMN.INTERLOCK_YN].ToString() == Definition.VARIABLE_N)
                        //        ) ||
                        //        (
                        //            (_dtTableOriginal.Rows[i][COLUMN.ACTIVATION_YN].ToString() == Definition.VARIABLE_TRUE || _dtTableOriginal.Rows[i][COLUMN.ACTIVATION_YN].ToString() == Definition.VARIABLE_Y) &&
                        //            (_dtTemp.Rows[i][COLUMN.ACTIVATION_YN].ToString() == Definition.VARIABLE_FALSE || _dtTemp.Rows[i][COLUMN.ACTIVATION_YN].ToString() == Definition.VARIABLE_N)
                        //        )
                        //    )
                        //   )
                        //{
                        //    bConfigChange = true;
                            
                        //}
                        //else
                        //{
                        //    bConfigChange = false;
                        //}

                        arrConfigChangeCnt.Add(_dtTemp.Rows[i][COLUMN.CHART_ID].ToString());

                        //if (USE_SUSPENSION_YN && _dtTableOriginal.Rows[i][COLUMN.CHART_ID].ToString() == _dtTemp.Rows[i][COLUMN.CHART_ID].ToString() &&
                        //    (
                        //        (
                        //            (_dtTableOriginal.Rows[i][COLUMN.ALARM_SUSPENSION].ToString() == Definition.VARIABLE_FALSE || _dtTableOriginal.Rows[i][COLUMN.ALARM_SUSPENSION].ToString() == Definition.VARIABLE_N) &&
                        //            (_dtTemp.Rows[i][COLUMN.ALARM_SUSPENSION].ToString() == Definition.VARIABLE_TRUE || _dtTemp.Rows[i][COLUMN.ALARM_SUSPENSION].ToString() == Definition.VARIABLE_Y)
                        //        ) ||
                        //        (
                        //            (_dtTableOriginal.Rows[i][COLUMN.ALARM_SUSPENSION].ToString() == Definition.VARIABLE_TRUE || _dtTableOriginal.Rows[i][COLUMN.ALARM_SUSPENSION].ToString() == Definition.VARIABLE_Y) &&
                        //            (_dtTemp.Rows[i][COLUMN.ALARM_SUSPENSION].ToString() == Definition.VARIABLE_FALSE || _dtTemp.Rows[i][COLUMN.ALARM_SUSPENSION].ToString() == Definition.VARIABLE_N)
                        //        )
                        //    )
                        //   )
                        //{
                        //    bSuspensionChange = true;
                        //    arrSuspensionChangeCnt.Add(_dtTemp.Rows[i][COLUMN.CHART_ID].ToString());
                        //}
                        //else
                        //{
                        //    bSuspensionChange = false;
                        //}


                        arrTempRawID.Add(_dtTemp.Rows[i][COLUMN.CHART_ID].ToString());
                        arrTempInterlock.Add(_dtTemp.Rows[i][COLUMN.INTERLOCK_YN].ToString());
                        arrTempActivation.Add(_dtTemp.Rows[i][COLUMN.ACTIVATION_YN].ToString());
                        if (USE_SUSPENSION_YN)
                        {
                            arrTempAlarmSuspension.Add(_dtTemp.Rows[i][COLUMN.ALARM_SUSPENSION].ToString());
                        }
                        else
                        {
                            arrTempAlarmSuspension.Add(false);
                        }
                        arrTempMainYN.Add(_dtTemp.Rows[i][COLUMN.MAIN_YN].ToString());

                        //if (
                        //    this._dtTableOriginal.Rows[i][COLUMN.CHART_ID].ToString() == _dtTemp.Rows[i][COLUMN.CHART_ID].ToString() &&
                        //    (
                        //    //SPC-676 by Louis
                        //    this._dtTableOriginal.Rows[i][COLUMN.CHART_DESCRIPTION].ToString() != _dtTemp.Rows[i][COLUMN.CHART_DESCRIPTION].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.UPPER_SPEC].ToString() != _dtTemp.Rows[i][COLUMN.UPPER_SPEC].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.LOWER_SPEC].ToString() != _dtTemp.Rows[i][COLUMN.LOWER_SPEC].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.TARGET].ToString() != _dtTemp.Rows[i][COLUMN.TARGET].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.UPPER_CONTROL].ToString() != _dtTemp.Rows[i][COLUMN.UPPER_CONTROL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.LOWER_CONTROL].ToString() != _dtTemp.Rows[i][COLUMN.LOWER_CONTROL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.RAW_UCL].ToString() != _dtTemp.Rows[i][COLUMN.RAW_UCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.RAW_LCL].ToString() != _dtTemp.Rows[i][COLUMN.RAW_LCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.STD_UCL].ToString() != _dtTemp.Rows[i][COLUMN.STD_UCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.STD_LCL].ToString() != _dtTemp.Rows[i][COLUMN.STD_LCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.RANGE_UCL].ToString() != _dtTemp.Rows[i][COLUMN.RANGE_UCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.RANGE_LCL].ToString() != _dtTemp.Rows[i][COLUMN.RANGE_LCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.EWMA_MEAN_UCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_MEAN_UCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.EWMA_MEAN_LCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_MEAN_LCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.EWMA_RANGE_UCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_RANGE_UCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.EWMA_RANGE_LCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_RANGE_LCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.EWMA_STD_UCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_STD_UCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.EWMA_STD_LCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_STD_LCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.MA_UCL].ToString() != _dtTemp.Rows[i][COLUMN.MA_UCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.MA_LCL].ToString() != _dtTemp.Rows[i][COLUMN.MA_LCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.MS_UCL].ToString() != _dtTemp.Rows[i][COLUMN.MS_UCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.MS_LCL].ToString() != _dtTemp.Rows[i][COLUMN.MS_LCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.MR_UCL].ToString() != _dtTemp.Rows[i][COLUMN.MR_UCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.MR_LCL].ToString() != _dtTemp.Rows[i][COLUMN.MR_LCL].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.UPPER_TECHNICAL_LIMIT].ToString() != _dtTemp.Rows[i][COLUMN.UPPER_TECHNICAL_LIMIT].ToString() ||
                        //    this._dtTableOriginal.Rows[i][COLUMN.LOWER_TECHNICAL_LIMIT].ToString() != _dtTemp.Rows[i][COLUMN.LOWER_TECHNICAL_LIMIT].ToString()
                        //    )
                        //    )
                        //{
                        arrTempChartDescription.Add(_dtTemp.Rows[i][COLUMN.CHART_DESCRIPTION].ToString());
                        arrTempSpecRawID.Add(_dtTemp.Rows[i][COLUMN.CHART_ID].ToString());
                        arrTempSpecMainYN.Add(_dtTemp.Rows[i][COLUMN.MAIN_YN].ToString());
                        arrTempUPPER_SPEC.Add(_dtTemp.Rows[i][COLUMN.UPPER_SPEC].ToString());
                        arrTempLOWER_SPEC.Add(_dtTemp.Rows[i][COLUMN.LOWER_SPEC].ToString());
                        arrTempUPPER_CONTROL.Add(_dtTemp.Rows[i][COLUMN.UPPER_CONTROL].ToString());
                        arrTempLOWER_CONTROL.Add(_dtTemp.Rows[i][COLUMN.LOWER_CONTROL].ToString());
                        arrTempRAW_UCL.Add(_dtTemp.Rows[i][COLUMN.RAW_UCL].ToString());
                        arrTempRAW_LCL.Add(_dtTemp.Rows[i][COLUMN.RAW_LCL].ToString());
                        arrTempSTD_UCL.Add(_dtTemp.Rows[i][COLUMN.STD_UCL].ToString());
                        arrTempSTD_LCL.Add(_dtTemp.Rows[i][COLUMN.STD_LCL].ToString());
                        arrTempRANGE_UCL.Add(_dtTemp.Rows[i][COLUMN.RANGE_UCL].ToString());
                        arrTempRANGE_LCL.Add(_dtTemp.Rows[i][COLUMN.RANGE_LCL].ToString());
                        arrTempEWMA_MEAN_UCL.Add(_dtTemp.Rows[i][COLUMN.EWMA_MEAN_UCL].ToString());
                        arrTempEWMA_MEAN_LCL.Add(_dtTemp.Rows[i][COLUMN.EWMA_MEAN_LCL].ToString());
                        arrTempEWMA_RANGE_UCL.Add(_dtTemp.Rows[i][COLUMN.EWMA_RANGE_UCL].ToString());
                        arrTempEWMA_RANGE_LCL.Add(_dtTemp.Rows[i][COLUMN.EWMA_RANGE_LCL].ToString());
                        arrTempEWMA_STD_UCL.Add(_dtTemp.Rows[i][COLUMN.EWMA_STD_UCL].ToString());
                        arrTempEWMA_STD_LCL.Add(_dtTemp.Rows[i][COLUMN.EWMA_STD_LCL].ToString());
                        arrTempMA_UCL.Add(_dtTemp.Rows[i][COLUMN.MA_UCL].ToString());
                        arrTempMA_LCL.Add(_dtTemp.Rows[i][COLUMN.MA_LCL].ToString());
                        arrTempMS_UCL.Add(_dtTemp.Rows[i][COLUMN.MS_UCL].ToString());
                        arrTempMS_LCL.Add(_dtTemp.Rows[i][COLUMN.MS_LCL].ToString());
                        arrTempMR_UCL.Add(_dtTemp.Rows[i][COLUMN.MR_UCL].ToString());
                        arrTempMR_LCL.Add(_dtTemp.Rows[i][COLUMN.MR_LCL].ToString());
                        arrTempUPPER_TECHNICAL_LIMIT.Add(_dtTemp.Rows[i][COLUMN.UPPER_TECHNICAL_LIMIT].ToString());
                        arrTempLOWER_TECHNICAL_LIMIT.Add(_dtTemp.Rows[i][COLUMN.LOWER_TECHNICAL_LIMIT].ToString());
                        arrTempTARGET.Add(_dtTemp.Rows[i][COLUMN.TARGET].ToString());
                        arrTempCENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.CENTER_LINE].ToString());
                        arrTempRAW_CENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.RAW_CENTER_LINE].ToString());
                        arrTempSTD_CENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.STD_CENTER_LINE].ToString());
                        arrTempRANGE_CENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.RANGE_CENTER_LINE].ToString());
                        arrTempEWMA_MEAN_CENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.EWMA_MEAN_CENTER_LINE].ToString());
                        arrTempEWMA_RANGE_CENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.EWMA_RANGE_CENTER_LINE].ToString());
                        arrTempEWMA_STD_CENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.EWMA_STD_CENTER_LINE].ToString());
                        arrTempMA_CENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.MA_CENTER_LINE].ToString());
                        arrTempMS_CENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.MS_CENTER_LINE].ToString());
                        arrTempMR_CENTER_LINE.Add(_dtTemp.Rows[i][COLUMN.MR_CENTER_LINE].ToString());
                        arrTempSTD.Add(string.Empty);
                        arrTempZONE_A_UCL.Add(string.Empty);
                        arrTempZONE_A_LCL.Add(string.Empty);
                        arrTempZONE_B_UCL.Add(string.Empty);
                        arrTempZONE_B_LCL.Add(string.Empty);
                        arrTempZONE_C_UCL.Add(string.Empty);
                        arrTempZONE_C_LCL.Add(string.Empty);

                        if (this._dtTableOriginal.Rows[i][COLUMN.CHART_DESCRIPTION].ToString() != _dtTemp.Rows[i][COLUMN.CHART_DESCRIPTION].ToString())
                        {
                            bDescChange = true;
                        }
                        if (this._dtTableOriginal.Rows[i][COLUMN.UPPER_SPEC].ToString() != _dtTemp.Rows[i][COLUMN.UPPER_SPEC].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.LOWER_SPEC].ToString() != _dtTemp.Rows[i][COLUMN.LOWER_SPEC].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.TARGET].ToString() != _dtTemp.Rows[i][COLUMN.TARGET].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.UPPER_CONTROL].ToString() != _dtTemp.Rows[i][COLUMN.UPPER_CONTROL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.LOWER_CONTROL].ToString() != _dtTemp.Rows[i][COLUMN.LOWER_CONTROL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.RAW_UCL].ToString() != _dtTemp.Rows[i][COLUMN.RAW_UCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.RAW_LCL].ToString() != _dtTemp.Rows[i][COLUMN.RAW_LCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.STD_UCL].ToString() != _dtTemp.Rows[i][COLUMN.STD_UCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.STD_LCL].ToString() != _dtTemp.Rows[i][COLUMN.STD_LCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.RANGE_UCL].ToString() != _dtTemp.Rows[i][COLUMN.RANGE_UCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.RANGE_LCL].ToString() != _dtTemp.Rows[i][COLUMN.RANGE_LCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.EWMA_MEAN_UCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_MEAN_UCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.EWMA_MEAN_LCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_MEAN_LCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.EWMA_RANGE_UCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_RANGE_UCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.EWMA_RANGE_LCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_RANGE_LCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.EWMA_STD_UCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_STD_UCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.EWMA_STD_LCL].ToString() != _dtTemp.Rows[i][COLUMN.EWMA_STD_LCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.MA_UCL].ToString() != _dtTemp.Rows[i][COLUMN.MA_UCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.MA_LCL].ToString() != _dtTemp.Rows[i][COLUMN.MA_LCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.MS_UCL].ToString() != _dtTemp.Rows[i][COLUMN.MS_UCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.MS_LCL].ToString() != _dtTemp.Rows[i][COLUMN.MS_LCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.MR_UCL].ToString() != _dtTemp.Rows[i][COLUMN.MR_UCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.MR_LCL].ToString() != _dtTemp.Rows[i][COLUMN.MR_LCL].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.UPPER_TECHNICAL_LIMIT].ToString() != _dtTemp.Rows[i][COLUMN.UPPER_TECHNICAL_LIMIT].ToString() ||
                        this._dtTableOriginal.Rows[i][COLUMN.LOWER_TECHNICAL_LIMIT].ToString() != _dtTemp.Rows[i][COLUMN.LOWER_TECHNICAL_LIMIT].ToString())
                        {
                            bLimitChange = true;
                        }
                        //}

                    }

                    // SPC-3177                    
                    if (this.USE_STANDARD_MODEL && (arrTempRawID.Count > 0 || arrTempSpecRawID.Count > 0))
                    {
                        if (!this.isValidByStandardForSave(arrTempRawID, arrTempSpecRawID)) return;
                    }

                    if (arrTempRawID.Count > 0 || arrTempSpecRawID.Count > 0)
                    {
                        if (arrTempRawID.Count > 0)
                        {
                            if (arrSuspensionChangeCnt.Count > 0)
                            {
                                changedItems += "AlarmSuspensionConfig,";
                            }
                            if (arrConfigChangeCnt.Count > 0)
                            {
                                changedItems += "Config,";
                            }

                            bool isMainActive = true;
                            for (int i = 0; i < this.bsprData.ActiveSheet.RowCount; i++)
                            {
                                if ((this.bsprData.GetCellValue(i, this._ColIdx_ACTIVATION_YN).ToString() == Definition.VARIABLE_FALSE || this.bsprData.GetCellValue(i, this._ColIdx_ACTIVATION_YN).ToString() == Definition.VARIABLE_N) &&
                                    this.bsprData.GetCellText(i, (int)_ColIdx_MAIN_YN) == Definition.VARIABLE_Y)
                                {
                                    isMainActive = false;
                                    break;
                                }
                            }

                            if (!isMainActive)
                            {
                                for (int i = 0; i < this.bsprData.ActiveSheet.RowCount; i++)
                                {
                                    if (Convert.ToBoolean(this.bsprData.GetCellValue(i, this._ColIdx_ACTIVATION_YN)) == true && this.bsprData.GetCellText(i, (int)_ColIdx_MAIN_YN) == Definition.VARIABLE_N)
                                    {
                                        base.MsgClose();
                                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SUB_CANT_ACTIVE", null, null);
                                        return;
                                    }
                                }
                            }

                            LinkedList lnkLst = new LinkedList();
                            lnkLst.Add(Definition.DynamicCondition_Condition_key.RAWID, arrTempRawID);
                            lnkLst.Add(Definition.DynamicCondition_Condition_key.INTERLOCK_YN, arrTempInterlock);
                            lnkLst.Add(Definition.DynamicCondition_Condition_key.ACTIVATION_YN, arrTempActivation);
                            if (USE_SUSPENSION_YN)
                            {
                                lnkLst.Add(Definition.DynamicCondition_Condition_key.ALARM_SUSPENSION_YN, arrTempAlarmSuspension);
                            }
                            lnkLst.Add(Definition.DynamicCondition_Condition_key.MAIN_YN, arrTempMainYN);
                            lnkLst.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);

                            bool bResult = true;


                            //spc-977
                            //Spec Limit 변경 없이 Activation, Interlock만 변경된 경우도 comment popup이 필요.  
                            if (arrTempSpecRawID.Count < 1)
                            {
                                SPCModelSavePopup popup = new SPCModelSavePopup(ModifyMode.SUB, "");
                                popup.InitializeControl();
                                popup.CHANGED_ITEMS = changedItems.Substring(0, changedItems.Length - 1);
                                DialogResult result = popup.ShowDialog();

                                if (result != DialogResult.Yes)
                                    return;

                                lnkLst.Add(COLUMN.SAVE_COMMENT, popup.COMMENT);
                                lnkLst.Add(COLUMN.CHANGED_ITEMS, popup.CHANGED_ITEMS);

                                //spc-977
                                base.MsgShow(COMMON_MSG.Save_Data);

                                bResult = this._wsSPC.SaveInterlockYN(lnkLst.GetSerialData());
                            }
                            else
                            {
                                //spc-977
                                llConfigList = lnkLst;
                            }

                            if (!bResult)
                            {
                                base.MsgClose();
                                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_FAIL_SAVE_CHANGE_DATA));
                                return;
                            }

                        }
                        if (arrTempSpecRawID.Count > 0)
                        {
                            if (bLimitChange)
                                changedItems += "Limit,";

                            if (bDescChange)
                                changedItems += "ETC,";

                            LinkedList lnkLst = new LinkedList();
                            lnkLst.Add(Definition.DynamicCondition_Condition_key.RAWID, arrTempSpecRawID);
                            lnkLst.Add(Definition.DynamicCondition_Condition_key.MAIN_YN, arrTempSpecMainYN);
                            lnkLst.Add(COLUMN.CHART_DESCRIPTION, arrTempChartDescription);
                            lnkLst.Add(COLUMN.UPPER_SPEC, arrTempUPPER_SPEC);
                            lnkLst.Add(COLUMN.LOWER_SPEC, arrTempLOWER_SPEC);
                            lnkLst.Add(COLUMN.UPPER_CONTROL, arrTempUPPER_CONTROL);
                            lnkLst.Add(COLUMN.LOWER_CONTROL, arrTempLOWER_CONTROL);
                            lnkLst.Add(COLUMN.RAW_UCL, arrTempRAW_UCL);
                            lnkLst.Add(COLUMN.RAW_LCL, arrTempRAW_LCL);
                            lnkLst.Add(COLUMN.STD_UCL, arrTempSTD_UCL);
                            lnkLst.Add(COLUMN.STD_LCL, arrTempSTD_LCL);
                            lnkLst.Add(COLUMN.RANGE_UCL, arrTempRANGE_UCL);
                            lnkLst.Add(COLUMN.RANGE_LCL, arrTempRANGE_LCL);
                            lnkLst.Add(COLUMN.EWMA_MEAN_UCL, arrTempEWMA_MEAN_UCL);
                            lnkLst.Add(COLUMN.EWMA_MEAN_LCL, arrTempEWMA_MEAN_LCL);
                            lnkLst.Add(COLUMN.EWMA_RANGE_UCL, arrTempEWMA_RANGE_UCL);
                            lnkLst.Add(COLUMN.EWMA_RANGE_LCL, arrTempEWMA_RANGE_LCL);
                            lnkLst.Add(COLUMN.EWMA_STD_UCL, arrTempEWMA_STD_UCL);
                            lnkLst.Add(COLUMN.EWMA_STD_LCL, arrTempEWMA_STD_LCL);
                            lnkLst.Add(COLUMN.MA_UCL, arrTempMA_UCL);
                            lnkLst.Add(COLUMN.MA_LCL, arrTempMA_LCL);
                            lnkLst.Add(COLUMN.MS_UCL, arrTempMS_UCL);
                            lnkLst.Add(COLUMN.MS_LCL, arrTempMS_LCL);
                            lnkLst.Add(COLUMN.MR_UCL, arrTempMR_UCL);
                            lnkLst.Add(COLUMN.MR_LCL, arrTempMR_LCL);
                            lnkLst.Add(COLUMN.UPPER_TECHNICAL_LIMIT, arrTempUPPER_TECHNICAL_LIMIT);
                            lnkLst.Add(COLUMN.LOWER_TECHNICAL_LIMIT, arrTempLOWER_TECHNICAL_LIMIT);
                            lnkLst.Add(COLUMN.TARGET, arrTempTARGET);
                            lnkLst.Add(COLUMN.CENTER_LINE, arrTempCENTER_LINE);
                            lnkLst.Add(COLUMN.RAW_CENTER_LINE, arrTempRAW_CENTER_LINE);
                            lnkLst.Add(COLUMN.STD_CENTER_LINE, arrTempSTD_CENTER_LINE);
                            lnkLst.Add(COLUMN.RANGE_CENTER_LINE, arrTempRANGE_CENTER_LINE);
                            lnkLst.Add(COLUMN.EWMA_MEAN_CENTER_LINE, arrTempEWMA_MEAN_CENTER_LINE);
                            lnkLst.Add(COLUMN.EWMA_RANGE_CENTER_LINE, arrTempEWMA_RANGE_CENTER_LINE);
                            lnkLst.Add(COLUMN.EWMA_STD_CENTER_LINE, arrTempEWMA_STD_CENTER_LINE);
                            lnkLst.Add(COLUMN.MA_CENTER_LINE, arrTempMA_CENTER_LINE);
                            lnkLst.Add(COLUMN.MS_CENTER_LINE, arrTempMS_CENTER_LINE);
                            lnkLst.Add(COLUMN.MR_CENTER_LINE, arrTempMR_CENTER_LINE);
                            lnkLst.Add(COLUMN.STD, arrTempSTD);
                            lnkLst.Add(COLUMN.ZONE_A_UCL, arrTempZONE_A_UCL);
                            lnkLst.Add(COLUMN.ZONE_A_LCL, arrTempZONE_A_LCL);
                            lnkLst.Add(COLUMN.ZONE_B_UCL, arrTempZONE_B_UCL);
                            lnkLst.Add(COLUMN.ZONE_B_LCL, arrTempZONE_B_LCL);
                            lnkLst.Add(COLUMN.ZONE_C_UCL, arrTempZONE_C_UCL);
                            lnkLst.Add(COLUMN.ZONE_C_LCL, arrTempZONE_C_LCL);
                            lnkLst.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);


                            bool bResult = false;

                            //spc-977
                            SPCCustomModelSavePopup popup = new SPCCustomModelSavePopup("");
                            popup.InitializeControl();
                            popup.CHANGED_ITEMS = changedItems.Substring(0, changedItems.Length - 1);
                            DialogResult result = popup.ShowDialog();

                            if (result != DialogResult.Yes)
                                return;

                            base.MsgShow(COMMON_MSG.Save_Data);

                            //spc-977 Activation, Interlock y/n 변경이 없고 spec limit 변경만 있는 경우는 앞에서 save message를 보여주지 않으므로 보여주고,
                            //Limit과 Config가 동시에 변경되는 경우에는 Comment와 Changed Item이 함께 들어가므로 같이 Save함.
                            if (arrTempRawID.Count > 0)
                            {
                                llConfigList.Add(COLUMN.SAVE_COMMENT, popup.COMMENT);
                                llConfigList.Add(COLUMN.CHANGED_ITEMS, popup.CHANGED_ITEMS);
                                bResult = this._wsSPC.SaveInterlockYN(llConfigList.GetSerialData());
                            }

                            lnkLst.Add(COLUMN.SAVE_COMMENT, popup.COMMENT);
                            lnkLst.Add(COLUMN.CHANGED_ITEMS, popup.CHANGED_ITEMS);
                            lnkLst.Add(Definition.CONDITION_KEY_CONFIG_MODE, ConfigMode.MODIFY);

                            bResult = this._wsCustomSPC.SaveSPCModelSpecData(lnkLst.GetSerialData());

                            if (!bResult)
                            {
                                base.MsgClose();
                                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_FAIL_SAVE_CHANGE_DATA));
                                return;
                            }
                        }

                        LinkedList llRawid = this.CheckRawidDuplicate(arrTempSpecRawID, arrTempRawID);

                        //SPC-977 한꺼번에 VERSION 올림.
                        bool bVersion = this._wsSPC.SetIncreaseVersion(llRawid.GetSerialData());

                        base.MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_SUCCESS_SAVE_CHANGE_DATA));

                        //this.ConfigListDataBinding();
                        this.SpreadDataBinding();

                        Panel pnlDumy = new Panel();
                        pnlDumy.Size = new Size(250, 500);
                        this.InvokeMoreInformation(EESConstants.InformationType.UI, true, this.KeyOfPage,
                                                   "SPC Model Property", pnlDumy, false);
                    }
                    else
                    {
                        base.MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Information, this._mlthandler.GetMessage("GENERAL_NO_MODIFIED_DATA"));
                        return;
                    }
                }
                catch (Exception ex)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
                }
                finally
                {
                    base.MsgClose();
                }
            }
            //added end
            else if (name.Equals("BTN_SPC_EXPORT"))
            {
                // JIRA No.SPC-593 [GF]Dara Export Memory Out Issue - 2011.10.05 by ANDREW KO
                // No.47 on GF Communication Sheet 20110612 V1.21 - 2011.10.05 by ANDREW KO
                this.bsprData.Export(false);
            }
            else if (name.Equals("BTN_SPC_IMPORT"))
            {
                if (bsprData.ActiveSheet.RowCount <= 0) return;

                //ImportBsprData();
                this.OpenExcelImport();
            }
        }

        private string Validation()
        {
            StringBuilder returnMsg = new StringBuilder();

            for (int i = 0; i < bsprData.ActiveSheet.RowCount; i++)
            {
                string modifyYN = bsprData.ActiveSheet.Cells[i, 2].Value.ToString();

                if (!"TRUE".Equals(modifyYN.ToUpper()))
                    continue;
                StringBuilder rowValidationResult = new StringBuilder();

                #region check rule list & ocap
                string ruleListStr = bsprData.ActiveSheet.Cells[i,this._ColIdx_RULE_LIST].Value.ToString();
                string ocapActionStr = bsprData.ActiveSheet.Cells[i,this._ColIdx_OCAP_ACTION].Value.ToString();

                string[] ruleList = ruleListStr.Split(';');
                string[] ocapActions = ocapActionStr.Split(new string[] { "],[" }, System.StringSplitOptions.RemoveEmptyEntries);

                if (ruleList.Length != ocapActions.Length)
                    rowValidationResult.Append("Rule List 和 OCAP 数量不一致！！");

                if (!ocapActionStr.StartsWith("[") || !ocapActionStr.EndsWith("]"))
                    rowValidationResult.Append("OCAP 格式不正确，！！");

                for (int j = 0; j < ruleList.Length; j++)
                {
                    string rule = ruleList[j], ruleNo = ruleList[j];
                    if (rule.Contains("RULE"))
                        ruleNo = rule.Replace("RULE", "");
                    else
                    {
                        rowValidationResult.Append("Rule List 格式不正确，请检查！！");
                        continue;
                    }

                    if (!_ruleInfoLink.Contains(ruleNo))
                    {
                        rowValidationResult.Append(string.Format("Rule {0} 不存在，请检查！！", rule));
                        continue;
                    }

                    if (j == 0)
                        ocapActions[j] = ocapActions[j].Replace("[", "");

                    if(j== ruleList.Length - 1)
                        ocapActions[j] = ocapActions[j].Replace("]", "");

                    string[] ocapInfo = ocapActions[j].Split(',');

                    if (!rule.Equals(ocapInfo[0]))
                        rowValidationResult.Append("Rule List 和 OCAP 不匹配，请检查！！");

                    string[] ocapArray = ocapInfo[1].Split(';');

                    foreach(string ocap in ocapArray)
                    {
                        if(!_Ocaps.Contains(ocap))
                            rowValidationResult.Append(string.Format("Ocap {0} 不存在，请检查！！", ocap));
                    }
                }

                #endregion

                #region check USL > Center > LSL
                //Spec
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_UPPER_SPEC].Value, 
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_LOWER_SPEC].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_TARGET].Value, "SPEC"));

                //MEAN
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_UPPER_CONTROL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_LOWER_CONTROL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_CENTER_LINE].Value, "MEAN"));

                //RAW
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_RAW_UCL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_RAW_LCL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_RAW_CENTER_LINE].Value, "RAW"));

                //STD
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_STD_UCL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_STD_LCL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_STD_CENTER_LINE].Value, "STD"));

                //RANGE
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_RANGE_UCL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_RANGE_LCL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_RANGE_CENTER_LINE].Value, "RANGE"));

                //EWMA_MEAN
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_EWMA_MEAN_UCL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_EWMA_MEAN_LCL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_EWMA_MEAN_CENTER_LINE].Value, "EWMA_MEAN"));

                //EWMA_RANGE
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_EWMA_RANGE_UCL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_EWMA_RANGE_LCL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_EWMA_RANGE_CENTER_LINE].Value, "EWMA_RANGE"));

                //EWMA_STD
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_EWMA_STD_UCL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_EWMA_STD_LCL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_EWMA_STD_CENTER_LINE].Value, "EWMA_STD"));

                //MA
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_MA_UCL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_MA_LCL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_MA_CENTER_LINE].Value, "MA"));

                //MS
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_MS_UCL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_MS_LCL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_MS_CENTER_LINE].Value, "MS"));

                //MR
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_MR_UCL].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_MR_LCL].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_MR_CENTER_LINE].Value, "MR"));

                //TECHNICAL
                rowValidationResult.Append(ValidationSpec(bsprData.ActiveSheet.Cells[i, this._ColIdx_UPPER_TECHNICAL_LIMIT].Value,
                    bsprData.ActiveSheet.Cells[i, this._ColIdx_LOWER_TECHNICAL_LIMIT].Value, bsprData.ActiveSheet.Cells[i, this._ColIdx_LOWER_TECHNICAL_LIMIT].Value, "TECHNICAL"));

                #endregion
                if (rowValidationResult.Length > 0)
                {
                    rowValidationResult.Insert(0, string.Format("第{0}行，数据验证失败：", i + 1));
                    rowValidationResult.Append("\n");
                    returnMsg.Append(rowValidationResult);
                }

            }

            return returnMsg.ToString();
        }



        private string ValidationSpec(Object uslObj, Object lslObj, Object targetObj, Object specInfo)
        {
            StringBuilder returnMsg = new StringBuilder();

            double usl = 0.0, target = 0.0, lsl = 0.0;

            bool isNullUsl = false, isNulllsl = false, isNulltarget = false;

            if (uslObj == null || string.IsNullOrEmpty(uslObj.ToString()))
                isNullUsl = true;

            if (lslObj == null || string.IsNullOrEmpty(lslObj.ToString()))
                isNulllsl = true;

            if (targetObj == null || string.IsNullOrEmpty(targetObj.ToString()))
                isNulltarget = true;

            if (!isNullUsl && !double.TryParse(uslObj.ToString(), out usl))
                returnMsg.Append("USL ");
            if (!isNulllsl && !double.TryParse(targetObj.ToString(), out target))
                returnMsg.Append("TARGET ");
            if (!isNulltarget && !double.TryParse(lslObj.ToString(), out lsl))
                returnMsg.Append("LSL ");

            if (returnMsg.Length > 0)
                returnMsg.Append("格式不正确;");

            if (returnMsg.Length == 0 && ((!isNullUsl && !isNulltarget && usl < target) || (!isNullUsl && !isNulllsl && usl < lsl) || (!isNulltarget && !isNulllsl && target < lsl)))
                returnMsg.Append("请确认是否满足USL > TARGET/CENTER > LSL;");

            if (returnMsg.Length > 0)
                returnMsg.Insert(0, string.Format("{0} SPEC 格式错误:", specInfo));

            return returnMsg.ToString();
        }



        public void bbtnListRule_ButtonClick(string name)
        {
            if (name.Equals("BTN_ADD"))
            {
                if (_selectChartIdArray.Count <= 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "请选择SPC Model之后，再进行Rule的新增！！");
                    return;
                }

                var rowcount = this.bSpreadDetail.ActiveSheet.RowCount;
                this.bSpreadDetail.ActiveSheet.AddRows(rowcount, 1);
                string[] items = (string[])_selectChartIdArray.ToArray(typeof(string));

                SpreadStyleUtil.GetComboBoxCellTypeByValue(this.bSpreadDetail.ActiveSheet.Cells[rowcount, (int)iDetailColIdx.MODEL_CONFIG_RAWID], items, items, items[items.Length - 1]);
                //this.bSpreadDetail.ActiveSheet.Cells[rowcount, (int)iDetailColIdx.MODEL_CONFIG_RAWID].Locked = false;

                string ruleNo = bSpreadDetail.ActiveSheet.Cells[rowcount, (int)iDetailColIdx.SPC_RULE_NO].Text;
                FarPoint.Win.Spread.CellType.ComboBoxCellType ruleNoCellType = SpreadStyleUtil.GetComboBoxCellTypeByValue(this.bSpreadDetail.ActiveSheet.Cells[rowcount, (int)iDetailColIdx.SPC_RULE_NO], _ruleNos, _ruleNos, ruleNo);
                ruleNoCellType.EditorValueChanged += new EventHandler(ruleNoComboBoxList_TextChanged);

                if (this.bSpreadDetail.ActiveSheet.GetControl("ocapId_" + rowcount) != null)
                    this.bSpreadDetail.ActiveSheet.RemoveControl("ocapId_" + rowcount);
                SpreadStyleUtil.SpreadComboCheckBoxList ocapComboCheckBoxList = new SpreadStyleUtil.SpreadComboCheckBoxList();
                ocapComboCheckBoxList.Name = "ocapId_" + rowcount;
                ocapComboCheckBoxList.DataSource = items;
                ocapComboCheckBoxList.Dock = DockStyle.Fill;
                ocapComboCheckBoxList.ValueMember = "CODE";
                ocapComboCheckBoxList.DisplayMember = "CODE";
                ocapComboCheckBoxList.DataSource = this._dsOcap.Copy();
                ocapComboCheckBoxList.Text = this.bSpreadDetail.ActiveSheet.Cells[rowcount, (int)iDetailColIdx.OCAP].Text.Replace(";", ",");
                ocapComboCheckBoxList.TextChanged += new EventHandler(ocapComboCheckBoxList_TextChanged);
                ocapComboCheckBoxList.Tag = this.bSpreadDetail.ActiveSheet.Cells[rowcount, (int)iDetailColIdx.OCAP];
                this.bSpreadDetail.ActiveSheet.AddControl(ocapComboCheckBoxList, rowcount, (int)iDetailColIdx.OCAP);
                string alarmLevel = bSpreadDetail.ActiveSheet.Cells[rowcount, (int)iDetailColIdx.ALARM_LEVEL].Text;
                SpreadStyleUtil.GetComboBoxCellTypeByValue(this.bSpreadDetail.ActiveSheet.Cells[rowcount, (int)iDetailColIdx.ALARM_LEVEL], _alarmLevels, _alarmLevels, alarmLevel);
                //this.bSpreadDetail.ActiveSheet.Rows[rowcount].Locked = false;

            }
            else if (name.Equals("BTN_REMOVE"))
            {
                for (int i = bSpreadDetail.ActiveSheet.RowCount - 1; i >= 0; i--)
                {
                    var chk = bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.SELECT].Value;
                    if (chk != null && "TRUE".Equals(chk.ToString().ToUpper()))
                        bSpreadDetail.ActiveSheet.RemoveRows(i, 1);
                }
            }
            else if (name.Equals("BTN_APPLY"))
            {
                bSpreadDetail_RELEASE();
            }
        }

        private void bSpreadDetail_RELEASE()
        {
            LinkedList modelRuleOcapInfo = new LinkedList();
            StringBuilder validationMsg = new StringBuilder();
            for (int i = 0; i < bSpreadDetail.ActiveSheet.RowCount; i++)
            {
                for (int j = 0; j < bSpreadDetail.ActiveSheet.ColumnCount; j++)
                {
                    if (!bSpreadDetail.ActiveSheet.Cells[i, j].Locked && j != (int)iDetailColIdx.RULE_ORDER && j != (int)iDetailColIdx.ALARM_LEVEL &&
                        (bSpreadDetail.ActiveSheet.Cells[i, j].Value == null || string.IsNullOrEmpty(bSpreadDetail.ActiveSheet.Cells[i, j].Value.ToString())))
                        validationMsg.Append(bSpreadDetail.ActiveSheet.ColumnHeader.Columns[j].Label + " ");
                }

                if (validationMsg.Length > 0)
                    validationMsg.Append("不能为空; \n");


                string modelConfigRawid = this.bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.MODEL_CONFIG_RAWID].Value.ToString();
                string ruleNo = this.bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.SPC_RULE_NO].Value.ToString();
                string ocap = this.bSpreadDetail.ActiveSheet.Cells[i, (int)iDetailColIdx.OCAP].Value.ToString();

                string ruleOcapInfo = "@";
                if (modelRuleOcapInfo.Contains(modelConfigRawid))
                {
                    ruleOcapInfo = modelRuleOcapInfo[modelConfigRawid].ToString();
                    modelRuleOcapInfo.Remove(modelConfigRawid);
                }
                string[] ruleOcapInfoArray = ruleOcapInfo.Split('@');

                string rule = string.Format("RULE{0}", ruleNo);

                if (ruleOcapInfoArray[0].Contains(rule))
                    validationMsg.Append(string.Format("{0}重复设定", rule));

                ruleOcapInfoArray[0] += string.Format(";{0}", rule);
                ruleOcapInfoArray[1] += string.Format(",[{0},{1}]", rule, ocap);

                modelRuleOcapInfo.Add(modelConfigRawid, string.Format("{0}@{1}", ruleOcapInfoArray[0], ruleOcapInfoArray[1]));

                if (validationMsg.Length > 0)
                    validationMsg.Insert(0, string.Format("第{0}行，数据验证失败：", i + 1));
            }

            if (validationMsg.Length > 0)
            {
                MSGHandler.DisplayMessage(MSGType.Information, validationMsg.ToString());
                return;
            }

            for (int i=0;i< modelRuleOcapInfo.Count; i++)
            {
                string modelConfigRawid = modelRuleOcapInfo.GetKey(i).ToString();
                string[] ruleOcapInfo = modelRuleOcapInfo[modelConfigRawid].ToString().Split('@');

                int rowIndex=(int)_selectChartRowInfo[modelConfigRawid];
                bsprData.ActiveSheet.Cells[rowIndex, this._ColIdx_RULE_LIST].Value = ruleOcapInfo[0].Substring(1);
                bsprData.ActiveSheet.Cells[rowIndex, this._ColIdx_OCAP_ACTION].Value = ruleOcapInfo[1].Substring(1);
            }
        }

        public void bsprData_CellClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e)
        {
            
            //else if (e.ColumnHeader)
            //{
            //    if (e.Row == 0 && e.Column == (int)iColIdx.DETAIL)
            //    {
            //        foreach (var mainChartId in _arrMainChartIds)
            //        {
            //            DataSet ds = (DataSet)this.bsprData.ActiveSheet.DataSource;
            //            DataRow row = ds.Tables[0].Select(string.Format("{0}='{1}'", COLUMN.CHART_ID, mainChartId)).FirstOrDefault();
            //            int iMain = ds.Tables[0].Rows.IndexOf(row);
            //            this.ClickToExpand(iMain);
            //        }

            //        FarPoint.Win.Spread.CellType.ICellType ct = this.bsprData.ActiveSheet.ColumnHeader.Cells[e.Row, e.Column].CellType;
            //        if (ct is FarPoint.Win.Spread.CellType.CheckBoxCellType)
            //        {
            //            FarPoint.Win.Spread.CellType.CheckBoxCellType chkBox = (FarPoint.Win.Spread.CellType.CheckBoxCellType)this.bsprData.ActiveSheet.ColumnHeader.Cells[e.Row, e.Column].CellType;

            //            if (chkBox.ThreeState)
            //            {
            //                this.bsprData.ActiveSheet.ColumnHeader.Cells[e.Row, e.Column].Value = false;
            //                chkBox.ThreeState = false;
            //            }
            //            else
            //            {
            //                this.bsprData.ActiveSheet.ColumnHeader.Cells[e.Row, e.Column].Value = true;
            //                chkBox.ThreeState = true;
            //            }


            //        }
            //    }
            //}
        }

        private void CopyToRuleDetail(CellRange selectedRange)
        {
            if (_copyRange != null)
            {
                if (_copyRange.RowCount > 0
                    && _copyRange.Column <= this._ColIdx_RULE_LIST && _copyRange.Column + _copyRange.ColumnCount >= this._ColIdx_RULE_LIST
                    && selectedRange.Column <= this._ColIdx_RULE_LIST && selectedRange.Column + _copyRange.ColumnCount >= this._ColIdx_RULE_LIST)
                {
                    for (int iOffset = 0; iOffset < _copyRange.RowCount; iOffset++)
                    {
                        int idxOldRowOld = _copyRange.Row + iOffset;
                        int idxNewRow = selectedRange.Row + iOffset;
                        //source chart
                        string sourceChartId = this.bsprData.ActiveSheet.GetText(idxOldRowOld, this._ColIdx_CHART_ID);
                        string sourceOCAP = this.bsprData.ActiveSheet.GetText(idxOldRowOld, this._ColIdx_OCAP_ACTION);

                        //target chart                        
                        string targetChartId = this.bsprData.ActiveSheet.GetText(idxNewRow, this._ColIdx_CHART_ID);
                        string targetOCAP = this.bsprData.ActiveSheet.GetText(idxNewRow, this._ColIdx_OCAP_ACTION);
                        if (targetOCAP.Equals(sourceOCAP) == false)
                            this.bsprData.SetCellText(idxNewRow, this._ColIdx_OCAP_ACTION, sourceOCAP);

                        var ruleRows = this._dtRules.Select(string.Format("{0}='{1}'", COLUMN.MODEL_CONFIG_RAWID, sourceChartId));

                        //remove old rules and options
                        this._dtRules.Select(string.Format("{0}='{1}'", COLUMN.MODEL_CONFIG_RAWID, targetChartId)).ToList().ForEach((x) =>
                        {
                            this._dtRuleOpt.Select(string.Format("{0}='{1}'", COLUMN.MODEL_RULE_RAWID, x["RAWID"])).ToList().ForEach((y) => 
                            { 
                                this._dtRuleOpt.Rows.Remove(y); 
                            });
                            this._dtRules.Rows.Remove(x);
                        });

                        if (this._dtRuleOpt.Columns.Contains("RULE_RAW_ID") == false)
                        {
                            this._dtRuleOpt.Columns.Add("RULE_RAW_ID", typeof(string));
                        }

                        if (this._dtRules.Columns.Contains("RULE_RAW_ID") == false)
                        {
                            this._dtRules.Columns.Add("RULE_RAW_ID", typeof(string));
                        }


                        //add new rules and options
                        foreach (DataRow rule in ruleRows)
                        {
                            string newRuleId = Guid.NewGuid().ToString();
                            var optRows = this._dtRuleOpt.Select(string.Format("{0}='{1}'", COLUMN.MODEL_RULE_RAWID, rule["RAWID"]));
                            foreach (DataRow opt in optRows)
                            {
                                DataRow drOpt = this._dtRuleOpt.NewRow();
                                drOpt["RULE_RAW_ID"] = newRuleId;
                                drOpt[COLUMN.RULE_OPTION_NO] = opt[COLUMN.RULE_OPTION_NO].ToString();
                                drOpt[COLUMN.RULE_OPTION_VALUE] = opt[COLUMN.RULE_OPTION_VALUE].ToString();
                                if (opt[COLUMN.SPC_RULE_NO] != DBNull.Value)
                                    drOpt[COLUMN.SPC_RULE_NO] = opt[COLUMN.SPC_RULE_NO];
                                drOpt[COLUMN.OPTION_NAME] = opt[COLUMN.OPTION_NAME].ToString();
                                drOpt[COLUMN.DESCRIPTION] = opt[COLUMN.DESCRIPTION].ToString();
                                this._dtRuleOpt.Rows.Add(drOpt);
                            }
                            DataRow drRule = this._dtRules.NewRow();
                            drRule["RULE_RAW_ID"] = newRuleId;
                            drRule[COLUMN.MODEL_CONFIG_RAWID] = targetChartId;
                            drRule[COLUMN.SPC_RULE_NO] = rule[COLUMN.SPC_RULE_NO].ToString();
                            drRule[COLUMN.OCAP_LIST] = rule[COLUMN.OCAP_LIST].ToString();
                            drRule[COLUMN.USE_MAIN_SPEC_YN] = rule[COLUMN.USE_MAIN_SPEC_YN].ToString();
                            if (rule[COLUMN.RULE_ORDER] != DBNull.Value)
                                drRule[COLUMN.RULE_ORDER] = rule[COLUMN.RULE_ORDER];
                            drRule[COLUMN.ALARM_LEVEL_CD] = rule[COLUMN.ALARM_LEVEL_CD].ToString();
                            this._dtRules.Rows.Add(drRule);
                        }
                    }

                    //accept changes to datatable
                    this._dtRuleOpt.AcceptChanges();
                    this._dtRules.AcceptChanges();
                }
            }
        }

        public void bsprData_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Control)
                {
                    if (e.KeyCode == Keys.C)
                    {
                        _copyRange = bsprData.ActiveSheet.GetSelection(0);
                        this.bsprData.ActiveSheet.ClipboardCopy();
                    }
                    else if (e.KeyCode == Keys.V)
                    {
                        CellRange selectedRange = bsprData.ActiveSheet.GetSelection(0);
                        object[,] backupData = this._ComUtil.GetBackUpDataForPasting(this.bsprData, selectedRange.Row, selectedRange.Column);
                        if (selectedRange.Column + backupData.GetUpperBound(1) > this._ColIdx_LOWER_TECHNICAL_LIMIT)
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_PASTE_ONLY_LIMIT", null, null);
                            return;
                        }
                        this.bsprData.ActiveSheet.ClipboardPaste();
                        string sErrMsg = this.CheckBsprDataValidation(selectedRange);
                        if (sErrMsg.Length > 0)
                        {
                            this._ComUtil.Rollback(this.bsprData, selectedRange.Row, selectedRange.Column, backupData);
                            MSGHandler.DisplayMessage(MSGType.Information, sErrMsg);
                        }

                        this.CopyToRuleDetail(selectedRange);

                        this.bsprData.ActiveSheet.Cells[selectedRange.Row, (int)iColIdx.MODIFY, selectedRange.Row + selectedRange.RowCount - 1, (int)iColIdx.MODIFY].Value = true;
                        this.SetButtonEnable("BTN_SPC_SAVE", false);

                    }
                    else if (e.KeyCode == Keys.F)
                    {
                        if (this.bsprData.ContextMenu.MenuItems.Contains(fiterHide))
                        {
                            this.bsprData.SetFilterVisible(false);
                            _sfilter.Visible = false;
                            bsprData.ContextMenu.MenuItems.Remove(fiterHide);
                            fiterHide = new MenuItem("Filter_Hide");
                            fiterHide.Click += new EventHandler(filter_Click);
                            this.bsprData.ContextMenu.MenuItems.Add(filter);
                            
                        }
                        else if (this.bsprData.ContextMenu.MenuItems.Contains(filter))
                        {
                            this.bsprData.SetFilterVisible(false);
                            _sfilter.Visible = true;
                            bsprData.ContextMenu.MenuItems.Remove(filter);
                            fiterHide = new MenuItem("Filter_Hide");
                            fiterHide.Click += new EventHandler(filter_Hide_Click);
                            this.bsprData.ContextMenu.MenuItems.Add(fiterHide);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private string CheckBsprDataValidation(CellRange range)
        {
            FarPoint.Win.Spread.SpreadView view = new FarPoint.Win.Spread.SpreadView(this.bsprData);
            FarPoint.Win.Spread.Model.CellRange cellRange = this.bsprData.ActiveSheet.GetSelection(0);
            string sErrMsg = "";
            for (int i = 0; i < cellRange.ColumnCount; i++)
            {
                for (int j = 0; j < cellRange.RowCount; j++)
                {
                    FarPoint.Win.Spread.ChangeEventArgs ce = new FarPoint.Win.Spread.ChangeEventArgs(view, cellRange.Row + j, cellRange.Column + i);
                    sErrMsg = this.bsprDataChange(this.bsprData, ce);
                    if (sErrMsg.Length > 0)
                    {
                        return sErrMsg;
                    }
                }
            }

            return sErrMsg;
        }

        public void bsprData_Change(object sender, FarPoint.Win.Spread.ChangeEventArgs e)
        {
            string sErrMsg = bsprDataChange(sender, e);
            if (sErrMsg.Length > 0)
            {
                this._bsprDataValidate = false;
                e.View.CancelCellEditing();
                MSGHandler.DisplayMessage(MSGType.Information, sErrMsg);
            }
            else
            {
                if (e.Column.Equals(this._ColIdx_RULE_LIST) || e.Column.Equals(this._ColIdx_OCAP_ACTION))
                {
                    string sInput = this.bsprData.ActiveSheet.Cells[e.Row, e.Column].Text;
                    this.bsprData.ActiveSheet.Cells[e.Row, e.Column].Text = sInput.ToUpper();
                }

                //check the MODIFY checkbox
                if(_arrEditableIndex.Contains(e.Column))
                {
                    this.bsprData.ActiveSheet.Cells[e.Row, (int)iColIdx.MODIFY].Value = true;
                }
                SetButtonEnable("BTN_SPC_SAVE", false);
            }
        }

        private string bsprDataChange(object sender, FarPoint.Win.Spread.ChangeEventArgs e)
        {
            string sErrMsg = "";
            double dUpper = 0;
            double dLower = 0;
            if (this.bsprData.ActiveSheet.RowCount > 0)
            {
                if (e.Column >= this._ColIdx_UPPER_SPEC && e.Column <= this._ColIdx_LOWER_TECHNICAL_LIMIT)
                {
                    string sValue = this.bsprData.ActiveSheet.Cells[e.Row, e.Column].Text.Trim();
                    if (sValue.Length > 0)
                    {
                        double dValue = 0;
                        bool isDouble = double.TryParse(sValue, out dValue);
                        if (!isDouble)
                        {
                            sErrMsg = MSGHandler.GetMessage("SPC_INFO_INPUT_SPEC_LIMIT");
                            return sErrMsg;
                        }

                    }

                    string sUSL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_UPPER_SPEC].Text.Trim();
                    string sUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_UPPER_CONTROL].Text.Trim();
                    string sRawUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_RAW_UCL].Text.Trim();
                    string sLSL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_LOWER_SPEC].Text.Trim();
                    string sLCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_LOWER_CONTROL].Text.Trim();
                    string sRawLCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_RAW_LCL].Text.Trim();

                    string sRangeUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_RANGE_UCL].Text.Trim();
                    string sRangeLCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_RANGE_LCL].Text.Trim();
                    string sSTDUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD_UCL].Text.Trim();
                    string sSTDLCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD_LCL].Text.Trim();
                    string sEWMAMEANUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_MEAN_UCL].Text.Trim();
                    string sEWMAMEANLCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_MEAN_LCL].Text.Trim();
                    string sEWMARANGEUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_RANGE_UCL].Text.Trim();
                    string sEWMARANGELCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_RANGE_LCL].Text.Trim();
                    string sEWMASTDUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_STD_UCL].Text.Trim();
                    string sEWMASTDLCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_STD_LCL].Text.Trim();
                    string sMAUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MA_UCL].Text.Trim();
                    string sMALCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MA_LCL].Text.Trim();
                    string sMSUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MS_UCL].Text.Trim();
                    string sMSLCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MS_LCL].Text.Trim();
                    string sMRUCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MR_UCL].Text.Trim();
                    string sMRLCL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MR_LCL].Text.Trim();
                    string sUTL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_UPPER_TECHNICAL_LIMIT].Text.Trim();
                    string sLTL = this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_LOWER_TECHNICAL_LIMIT].Text.Trim();


                    #region usl & ucl(raw,mean)

                    if (sUSL.Length > 0 && sUCL.Length > 0)
                    {
                        dUpper = double.Parse(sUSL);
                        dLower = double.Parse(sUCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[]{"USL", "MEAN UCL"});
                            return sErrMsg;
                        }
                    }

                    if (sUSL.Length > 0 && sRawUCL.Length > 0)
                    {
                        dUpper = double.Parse(sUSL);
                        dLower = double.Parse(sRawUCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[]{"USL", "RAW UCL"});
                            return sErrMsg;
                        }
                    }

                    #endregion

                    #region lsl & lcl(raw,mean)

                    if (sLSL.Length > 0 && sLCL.Length > 0)
                    {
                        dUpper = double.Parse(sLCL);
                        dLower = double.Parse(sLSL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[]{"MEAN LCL", "LSL"});
                            return sErrMsg;
                        }
                    }

                    if (sLSL.Length > 0 && sRawLCL.Length > 0)
                    {
                        dUpper = double.Parse(sRawLCL);
                        dLower = double.Parse(sLSL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[]{"RAW LCL", "LSL"});
                            return sErrMsg;
                        }
                    }
                    #endregion

                    #region lsl & ucl(raw,mean)
                    if (sLSL.Length > 0 && sUCL.Length > 0)
                    {
                        dUpper = double.Parse(sUCL);
                        dLower = double.Parse(sLSL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[]{"MEAN UCL", "LSL"});
                            return sErrMsg;
                        }
                    }

                    if (sLSL.Length > 0 && sRawUCL.Length > 0)
                    {
                        dUpper = double.Parse(sRawUCL);
                        dLower = double.Parse(sLSL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[]{"RAW UCL", "LSL"});
                            return sErrMsg;
                        }
                    }

                    #endregion

                    #region usl & lcl(raw,mean)
                    if (sUSL.Length > 0 && sLCL.Length > 0)
                    {
                        dUpper = double.Parse(sUSL);
                        dLower = double.Parse(sLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[]{"USL", "MEAN LCL"});
                            return sErrMsg;
                        }
                    }

                    if (sUSL.Length > 0 && sRawLCL.Length > 0)
                    {
                        dUpper = double.Parse(sUSL);
                        dLower = double.Parse(sRawLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "USL", "RAW LCL" });
                            return sErrMsg;
                        }
                    }
                    #endregion


                    if (sUSL.Length > 0 && sLSL.Length > 0)
                    {
                        dUpper = double.Parse(sUSL);
                        dLower = double.Parse(sLSL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[]{"USL", "LSL"});
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_TARGET].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_TARGET].Text = "";
                    }

                    if (sRawUCL.Length > 0 && sRawLCL.Length > 0)
                    {
                        dUpper = double.Parse(sRawUCL);
                        dLower = double.Parse(sRawLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "Raw UCL", "Raw LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_RAW_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_RAW_CENTER_LINE].Text = "";
                    }

                    if (sUCL.Length > 0 && sLCL.Length > 0)
                    {
                        dUpper = double.Parse(sUCL);
                        dLower = double.Parse(sLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "Mean UCL", "Mean LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_CENTER_LINE].Text = "";
                    }

                    if (sSTDUCL.Length > 0 && sSTDLCL.Length > 0)
                    {
                        dUpper = double.Parse(sSTDUCL);
                        dLower = double.Parse(sSTDLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "STD UCL", "STD LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD_CENTER_LINE].Text = "";
                    }

                    if (sRangeUCL.Length > 0 && sRangeLCL.Length > 0)
                    {
                        dUpper = double.Parse(sRangeUCL);
                        dLower = double.Parse(sRangeLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "Range UCL", "Range LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_RANGE_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_RANGE_CENTER_LINE].Text = "";
                    }

                    if (sEWMAMEANUCL.Length > 0 && sEWMAMEANLCL.Length > 0)
                    {
                        dUpper = double.Parse(sEWMAMEANUCL);
                        dLower = double.Parse(sEWMAMEANLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "EWMA(Mean) UCL", "EWMA(Mean) LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_MEAN_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_MEAN_CENTER_LINE].Text = "";
                    }

                    if (sEWMASTDUCL.Length > 0 && sEWMASTDLCL.Length > 0)
                    {
                        dUpper = double.Parse(sEWMASTDUCL);
                        dLower = double.Parse(sEWMASTDLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "EWMA(STD) UCL", "EWMA(STD) LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_STD_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_STD_CENTER_LINE].Text = "";
                    }

                    if (sEWMARANGEUCL.Length > 0 && sEWMARANGELCL.Length > 0)
                    {
                        dUpper = double.Parse(sEWMARANGEUCL);
                        dLower = double.Parse(sEWMARANGELCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "EWMA(Range) UCL", "EWMA(Range) LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_RANGE_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_EWMA_RANGE_CENTER_LINE].Text = "";
                    }

                    if (sMAUCL.Length > 0 && sMALCL.Length > 0)
                    {
                        dUpper = double.Parse(sMAUCL);
                        dLower = double.Parse(sMALCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "MA UCL", "MA LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MA_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MA_CENTER_LINE].Text = "";
                    }

                    if (sMSUCL.Length > 0 && sMSLCL.Length > 0)
                    {
                        dUpper = double.Parse(sMSUCL);
                        dLower = double.Parse(sMSLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "MS UCL", "MS LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MS_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MS_CENTER_LINE].Text = "";
                    }

                    if (sMRUCL.Length > 0 && sMRLCL.Length > 0)
                    {
                        dUpper = double.Parse(sMRUCL);
                        dLower = double.Parse(sMRLCL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "MR UCL", "MR LCL" });
                            return sErrMsg;
                        }
                        else
                        {
                            double dCenter = (dUpper + dLower) / 2;
                            this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MR_CENTER_LINE].Text = dCenter.ToString();
                        }
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_MR_CENTER_LINE].Text = "";
                    }

                    #region usl & utl

                    if (sUSL.Length > 0 && sUTL.Length > 0)
                    {
                        dUpper = double.Parse(sUSL);
                        dLower = double.Parse(sUTL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "USL", "UTL" });
                            return sErrMsg;
                        }
                    }

                    #endregion

                    #region lsl & ltl

                    if (sLSL.Length > 0 && sLTL.Length > 0)
                    {
                        dUpper = double.Parse(sLTL);
                        dLower = double.Parse(sLSL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "LTL", "LSL" });
                            return sErrMsg;
                        }
                    }

                    #endregion

                    //Technical Limit
                    if (sUTL.Length > 0 && sLTL.Length > 0)
                    {
                        dUpper = double.Parse(sUTL);
                        dLower = double.Parse(sLTL);

                        if (dUpper < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "UTL", "LTL" });
                            return sErrMsg;
                        }
                    }

                    if (this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_CENTER_LINE].Text.Length > 0 && this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD].Text.Length > 0)
                    {
                        double iUpper_ZONEA = double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_CENTER_LINE].Text) + 3 * double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD].Text);
                        double iLower_ZONEA = double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_CENTER_LINE].Text) - 3 * double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD].Text);
                        double iUpper_ZONEB = double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_CENTER_LINE].Text) + 2 * double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD].Text);
                        double iLower_ZONEB = double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_CENTER_LINE].Text) - 2 * double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD].Text);
                        double iUpper_ZONEC = double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_CENTER_LINE].Text) + double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD].Text);
                        double iLower_ZONEC = double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_CENTER_LINE].Text) - double.Parse(this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_STD].Text);

                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_ZONE_A_UCL].Text = iUpper_ZONEA.ToString();
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_ZONE_A_LCL].Text = iLower_ZONEA.ToString();
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_ZONE_B_UCL].Text = iUpper_ZONEB.ToString();
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_ZONE_B_LCL].Text = iLower_ZONEB.ToString();
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_ZONE_C_UCL].Text = iUpper_ZONEC.ToString();
                        this.bsprData.ActiveSheet.Cells[e.Row, this._ColIdx_ZONE_C_LCL].Text = iLower_ZONEC.ToString();
                    }

                    return sErrMsg;
                }
                else if (e.Column == _ColIdx_ACTIVATION_YN)
                {
                    if (_bsprDataSelectedRange == null || !this.IsSelectedRow(e.Row))
                    {
                        string msg = CheckActivation(e.Row);
                        if (string.Empty != msg)
                        {
                            _valueForActivation = null;
                            return msg;
                        }
                    }
                    else
                    {
                        // validation
                        for (int i = 0; i < _bsprDataSelectedRange.RowCount; i++)
                        {
                            string msg = CheckActivation(_bsprDataSelectedRange.Row + i);
                            if (string.Empty != msg)
                            {
                                // rollback
                                for (int j = 0; j < this._bsprDataSelectedRange.RowCount; j++)
                                {
                                    this.bsprData.SetCellText(j + this._bsprDataSelectedRange.Row, this._ColIdx_ACTIVATION_YN, this._valueForActivation[j]);
                                    this.bsprData.SetCellValue(j + this._bsprDataSelectedRange.Row, this._ColIdx_ACTIVATION_YN, this._valueForActivation[j]);
                                }

                                return msg;
                            }
                        }
                    }

                    return sErrMsg;
                }
            }

            return sErrMsg;
        }

        public void bsprData_LeaveCell(object sender, FarPoint.Win.Spread.LeaveCellEventArgs e)
        {
            this._bsprDataValidate = true;
        }


        #endregion

        #region ::: Generator Property Data

        private void SetPropertyModelInfomation(int iRowIdx)
        {
            try
            {
                if (this.bsprData.ActiveSheet.RowCount == 0 || iRowIdx < 0)
                {
                    Panel pnlDumy = new Panel();
                    pnlDumy.Size = new Size(250, 500);
                    this.InvokeMoreInformation(EESConstants.InformationType.UI, true, this.KeyOfPage, "SPC Model Property", pnlDumy, false);
                    return;
                }

                string sConfigRawID = this.bsprData.GetCellText(iRowIdx, (int)_ColIdx_CHART_ID);


                DataTable dtConfig = _dsSPCModeData.Tables[TABLE.MODEL_CONFIG_MST_SPC];
                DataTable dtContext = _dsSPCModeData.Tables[TABLE.MODEL_CONTEXT_MST_SPC];
                DataTable dtRule = _dsSPCModeData.Tables[TABLE.MODEL_RULE_MST_SPC];
                DataTable dtRuleOpt = _dsSPCModeData.Tables[TABLE.MODEL_RULE_OPT_MST_SPC];

                DataRow[] drConfigs = dtConfig.Select(string.Format("{0} = '{1}'", COLUMN.RAWID, sConfigRawID));
                DataRow drConfig = drConfigs[0];
                DataRow[] drContexts = dtContext.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, sConfigRawID));
                DataRow[] drRules = dtRule.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, sConfigRawID));


                //# Category Name 정의
                string sCategoryContext = "1.Context";
                string sCategoryParameter = "2.Parameter";
                string sCategoryMasterOption = "3.Master Option";
                string sCategoryAppliedRule = "4.Applied Rule List";


                //#01.SPCModelInfo Class 생성
                DynamicCodeGenerator dynamicCodeGen = new DynamicCodeGenerator("BISTel.eSPC.Page.Modeling", "SPCModelInfo");

                dynamicCodeGen.AddReference("System.dll");

                dynamicCodeGen.AddImports("System");
                dynamicCodeGen.AddImports("System.ComponentModel");
                dynamicCodeGen.AddImports("System.Globalization");


                //#02. Expandable Converter Class 생성 후 SPCModelInfo.cs 파일의 Namespace내에 붙임
                DynamicCodeGenerator dcGenExConverter = new DynamicCodeGenerator("BISTel.eSPC.Page.Modeling", "ExpandableConverter", "ExpandableObjectConverter");

                CodeParameterDeclarationExpression exParam1 = new CodeParameterDeclarationExpression(typeof(ITypeDescriptorContext), "context");
                CodeParameterDeclarationExpression exParam2 = new CodeParameterDeclarationExpression(typeof(CultureInfo), "culture");
                CodeParameterDeclarationExpression exParam3 = new CodeParameterDeclarationExpression(typeof(object), "value");
                CodeParameterDeclarationExpression exParam4 = new CodeParameterDeclarationExpression(typeof(Type), "destinationType");

                dcGenExConverter.AddMethod(MemberAttributes.Public | MemberAttributes.Override, "ConvertTo", typeof(object), "return null;", exParam1, exParam2, exParam3, exParam4);

                dynamicCodeGen.AddClass(dcGenExConverter.GetClass());


                //#03.Context Property 생성
                string sVariableType = string.Empty;
                string sVariableName = string.Empty;
                string sVariableValue = string.Empty;
                string sPropertyName = string.Empty;
                string sPropertyDisplayName = string.Empty;
                string sPropertyDescription = string.Empty;

                int iContextIdx = 1;

                foreach (DataRow drContext in drContexts)
                {
                    sPropertyName = drContext[COLUMN.CONTEXT_KEY].ToString();
                    //sPropertyDisplayName = string.Format("{0}.{1}", iContextIdx, drContext[COLUMN.CONTEXT_KEY]);
                    sPropertyDisplayName = drContext["CONTEXT_KEY_NAME"].ToString();

                    sVariableName = string.Format("_{0}", drContext[COLUMN.CONTEXT_KEY]);
                    sVariableValue = drContext[COLUMN.CONTEXT_VALUE].ToString();

                    dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                    dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryContext, "", true);

                    iContextIdx++;
                }


                //#04. Parameter Property 생성
                //Param Name
                sVariableName = string.Format("_{0}", COLUMN.PARAM_ALIAS);
                sVariableValue = drConfig[COLUMN.PARAM_ALIAS].ToString();
                sPropertyName = COLUMN.PARAM_ALIAS;
                sPropertyDisplayName = "Parameter Alias";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryParameter, "", true);

                //Param Type
                sVariableName = string.Format("_{0}", COLUMN.PARAM_TYPE_CD);
                sVariableValue = drConfig[COLUMN.PARAM_TYPE].ToString();
                sPropertyName = COLUMN.PARAM_TYPE_CD;
                sPropertyDisplayName = "Parameter Type";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryParameter, "", true);

                //Complex
                sVariableName = string.Format("_{0}", COLUMN.COMPLEX_YN);
                sVariableValue = drConfig[COLUMN.COMPLEX_YN].ToString();
                sPropertyName = COLUMN.COMPLEX_YN;
                sPropertyDisplayName = "Complex Type";

                if (sVariableValue.Equals("Y"))
                    dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(Boolean), new CodeSnippetExpression("true"));
                else
                    dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(Boolean), new CodeSnippetExpression("false"));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(Boolean), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryParameter, "", true);

                //#05. Master Option
                //Upper Spec
                sVariableName = string.Format("_{0}", COLUMN.UPPER_SPEC);
                sVariableValue = drConfig[COLUMN.UPPER_SPEC].ToString();
                sPropertyName = COLUMN.UPPER_SPEC;
                sPropertyDisplayName = "Upper Spec";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Lower Spec
                sVariableName = string.Format("_{0}", COLUMN.LOWER_SPEC);
                sVariableValue = drConfig[COLUMN.LOWER_SPEC].ToString();
                sPropertyName = COLUMN.LOWER_SPEC;
                sPropertyDisplayName = "Lower Spec";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Center Line
                sVariableName = string.Format("_{0}", COLUMN.CENTER_LINE);
                sVariableValue = drConfig[COLUMN.CENTER_LINE].ToString();
                sPropertyName = COLUMN.CENTER_LINE;
                sPropertyDisplayName = "Center Line";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Lambda
                sVariableName = string.Format("_{0}", COLUMN.EWMA_LAMBDA);
                sVariableValue = drConfig[COLUMN.EWMA_LAMBDA].ToString();
                sPropertyName = COLUMN.EWMA_LAMBDA;
                sPropertyDisplayName = "Lambda";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Moving Count
                sVariableName = string.Format("_{0}", COLUMN.MOVING_COUNT);
                sVariableValue = drConfig[COLUMN.MOVING_COUNT].ToString();
                sPropertyName = COLUMN.MOVING_COUNT;
                sPropertyDisplayName = "Moving Count";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Upper Control
                sVariableName = string.Format("_{0}", COLUMN.UPPER_CONTROL);
                sVariableValue = drConfig[COLUMN.UPPER_CONTROL].ToString();
                sPropertyName = COLUMN.UPPER_CONTROL;
                sPropertyDisplayName = "Mean UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Lower Control
                sVariableName = string.Format("_{0}", COLUMN.LOWER_CONTROL);
                sVariableValue = drConfig[COLUMN.LOWER_CONTROL].ToString();
                sPropertyName = COLUMN.LOWER_CONTROL;
                sPropertyDisplayName = "Mean LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Raw UCL
                sVariableName = string.Format("_{0}", COLUMN.RAW_UCL);
                sVariableValue = drConfig[COLUMN.RAW_UCL].ToString();
                sPropertyName = COLUMN.RAW_UCL;
                sPropertyDisplayName = "Raw UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Raw LCL
                sVariableName = string.Format("_{0}", COLUMN.RAW_LCL);
                sVariableValue = drConfig[COLUMN.RAW_LCL].ToString();
                sPropertyName = COLUMN.RAW_LCL;
                sPropertyDisplayName = "Raw LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //STD UCL
                sVariableName = string.Format("_{0}", COLUMN.STD_UCL);
                sVariableValue = drConfig[COLUMN.STD_UCL].ToString();
                sPropertyName = COLUMN.STD_UCL;
                sPropertyDisplayName = "STD UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //STD LCL
                sVariableName = string.Format("_{0}", COLUMN.STD_LCL);
                sVariableValue = drConfig[COLUMN.STD_LCL].ToString();
                sPropertyName = COLUMN.STD_LCL;
                sPropertyDisplayName = "STD LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Range UCL
                sVariableName = string.Format("_{0}", COLUMN.RANGE_UCL);
                sVariableValue = drConfig[COLUMN.RANGE_UCL].ToString();
                sPropertyName = COLUMN.RANGE_UCL;
                sPropertyDisplayName = "Range UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //Range LCL
                sVariableName = string.Format("_{0}", COLUMN.RANGE_LCL);
                sVariableValue = drConfig[COLUMN.RANGE_LCL].ToString();
                sPropertyName = COLUMN.RANGE_LCL;
                sPropertyDisplayName = "Range LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //EWMA(Mean) UCL
                sVariableName = string.Format("_{0}", COLUMN.EWMA_M_UCL);
                sVariableValue = drConfig[COLUMN.EWMA_M_UCL].ToString();
                sPropertyName = COLUMN.EWMA_M_UCL;
                sPropertyDisplayName = "EWMA(Mean) UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //EWMA(Mean) LCL
                sVariableName = string.Format("_{0}", COLUMN.EWMA_M_LCL);
                sVariableValue = drConfig[COLUMN.EWMA_M_LCL].ToString();
                sPropertyName = COLUMN.EWMA_M_LCL;
                sPropertyDisplayName = "EWMA(Mean) LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //EWMA(Range) UCL
                sVariableName = string.Format("_{0}", COLUMN.EWMA_R_UCL);
                sVariableValue = drConfig[COLUMN.EWMA_R_UCL].ToString();
                sPropertyName = COLUMN.EWMA_R_UCL;
                sPropertyDisplayName = "EWMA(Range) UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //EWMA(Range) LCL
                sVariableName = string.Format("_{0}", COLUMN.EWMA_R_LCL);
                sVariableValue = drConfig[COLUMN.EWMA_R_LCL].ToString();
                sPropertyName = COLUMN.EWMA_R_LCL;
                sPropertyDisplayName = "EWMA(Range) LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //EWMA(STD) UCL
                sVariableName = string.Format("_{0}", COLUMN.EWMA_S_UCL);
                sVariableValue = drConfig[COLUMN.EWMA_S_UCL].ToString();
                sPropertyName = COLUMN.EWMA_S_UCL;
                sPropertyDisplayName = "EWMA(STD) UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //EWMA(STD) LCL
                sVariableName = string.Format("_{0}", COLUMN.EWMA_S_LCL);
                sVariableValue = drConfig[COLUMN.EWMA_S_LCL].ToString();
                sPropertyName = COLUMN.EWMA_S_LCL;
                sPropertyDisplayName = "EWMA(STD) LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //MA UCL
                sVariableName = string.Format("_{0}", COLUMN.MA_UCL);
                sVariableValue = drConfig[COLUMN.MA_UCL].ToString();
                sPropertyName = COLUMN.MA_UCL;
                sPropertyDisplayName = "MA UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //MA LCL
                sVariableName = string.Format("_{0}", COLUMN.MA_LCL);
                sVariableValue = drConfig[COLUMN.MA_LCL].ToString();
                sPropertyName = COLUMN.MA_LCL;
                sPropertyDisplayName = "MA LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //MS UCL
                sVariableName = string.Format("_{0}", COLUMN.MS_UCL);
                sVariableValue = drConfig[COLUMN.MS_UCL].ToString();
                sPropertyName = COLUMN.MS_UCL;
                sPropertyDisplayName = "MS UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //MS LCL
                sVariableName = string.Format("_{0}", COLUMN.MS_LCL);
                sVariableValue = drConfig[COLUMN.MS_LCL].ToString();
                sPropertyName = COLUMN.MS_LCL;
                sPropertyDisplayName = "MS LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //MR UCL
                sVariableName = string.Format("_{0}", COLUMN.MR_UCL);
                sVariableValue = drConfig[COLUMN.MR_UCL].ToString();
                sPropertyName = COLUMN.MR_UCL;
                sPropertyDisplayName = "MR UCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //MS LCL
                sVariableName = string.Format("_{0}", COLUMN.MR_LCL);
                sVariableValue = drConfig[COLUMN.MR_LCL].ToString();
                sPropertyName = COLUMN.MR_LCL;
                sPropertyDisplayName = "MR LCL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);


                //UPPER_TECHNICAL_LIMIT
                sVariableName = string.Format("_{0}", COLUMN.UPPER_TECHNICAL_LIMIT);
                sVariableValue = drConfig[COLUMN.UPPER_TECHNICAL_LIMIT].ToString();
                sPropertyName = COLUMN.UPPER_TECHNICAL_LIMIT;
                sPropertyDisplayName = "UTL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);


                //LOWER_TECHNICAL_LIMIT
                sVariableName = string.Format("_{0}", COLUMN.LOWER_TECHNICAL_LIMIT);
                sVariableValue = drConfig[COLUMN.LOWER_TECHNICAL_LIMIT].ToString();
                sPropertyName = COLUMN.LOWER_TECHNICAL_LIMIT;
                sPropertyDisplayName = "LTL";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);


                //STD
                sVariableName = string.Format("_{0}", COLUMN.STD);
                sVariableValue = drConfig[COLUMN.STD].ToString();
                sPropertyName = COLUMN.STD;
                sPropertyDisplayName = "STD";

                dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                dynamicCodeGen.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryMasterOption, "", true);

                //#06. Rule Property
                foreach (DataRow drRule in drRules)
                {
                    //Rule Property
                    sVariableType = string.Format("RuleClass{0}", drRule[COLUMN.SPC_RULE_NO]);
                    sVariableName = string.Format("_RuleClass{0}", drRule[COLUMN.SPC_RULE_NO]);
                    sVariableValue = drRule[COLUMN.SPC_RULE_NO].ToString();
                    sPropertyName = string.Format("Rule{0}", drRule[COLUMN.SPC_RULE_NO]);
                    sPropertyDisplayName = string.Format("Rule{0}", drRule[COLUMN.SPC_RULE_NO]);
                    sPropertyDescription = drRule[COLUMN.DESCRIPTION].ToString();

                    dynamicCodeGen.AddMember(MemberAttributes.Private, sVariableName, sVariableType, new CodeSnippetExpression(string.Format("new {0}()", sVariableType)));
                    dynamicCodeGen.AddProperty(MemberAttributes.Public, sVariableType, sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, sCategoryAppliedRule, sPropertyDescription, true);


                    DataRow[] drRuleOpts = dtRuleOpt.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_RULE_RAWID, drRule[COLUMN.RAWID]), COLUMN.RULE_OPTION_NO);

                    //Rule Class
                    DynamicCodeGenerator dcGenRuleClass = new DynamicCodeGenerator("BISTel.eSPC.Page.Modeling", sVariableType);
                    dcGenRuleClass.AddClassAttribute("TypeConverter", new CodeSnippetExpression("typeof(ExpandableConverter)"));

                    foreach (DataRow drRuleOpt in drRuleOpts)
                    {
                        sVariableName = string.Format("_RuleOption{0}", drRuleOpt[COLUMN.RULE_OPTION_NO]);
                        sVariableValue = drRuleOpt[COLUMN.RULE_OPTION_VALUE].ToString();
                        sPropertyName = string.Format("RuleOption{0}", drRuleOpt[COLUMN.RULE_OPTION_NO]);
                        sPropertyDisplayName = drRuleOpt[COLUMN.OPTION_NAME].ToString();
                        sPropertyDescription = drRuleOpt[COLUMN.DESCRIPTION].ToString();

                        dcGenRuleClass.AddMember(MemberAttributes.Private, sVariableName, typeof(string), new CodePrimitiveExpression(sVariableValue));
                        dcGenRuleClass.AddProperty(MemberAttributes.Public, typeof(string), sPropertyName, sPropertyDisplayName, DynamicCodeGenerator.PropertyType.GET, sVariableName, "", sPropertyDescription, true);
                    }

                    dynamicCodeGen.AddClass(dcGenRuleClass.GetClass());
                }

                dynamicCodeGen.GeneratorCode();
                //dynamicCodeGen.Code
                object ob = dynamicCodeGen.GetInstance();

                PropertyGrid propertyGrid = new PropertyGrid();
                propertyGrid.CategoryForeColor = Color.Green;
                propertyGrid.ToolbarVisible = false;
                //propertyGrid.HelpVisible = false;
                propertyGrid.PropertySort = PropertySort.Categorized;
                propertyGrid.Size = new Size(250, 500);
                propertyGrid.SelectedObject = ob;
                propertyGrid.ExpandAllGridItems();

                //this.InvokeMoreInformation(EESConstants.InformationType.UI, true, this.KeyOfPage, "SPC Model Property", propertyGrid, false);

                this.InvokeMoreInformation(EESConstants.InformationType.UI, true, this.KeyOfPage, "SPC Model Property", propertyGrid, true, new Rectangle(Screen.PrimaryScreen.WorkingArea.Width - 250, 100, 250, 500), EESConstants.InformationDock.Right, EESConstants.InformationDock.Left);                
            }
            catch (Exception ex)
            {
                Panel pnlDumy = new Panel();
                pnlDumy.Size = new Size(250, 500);
                this.InvokeMoreInformation(EESConstants.InformationType.UI, true, this.KeyOfPage, "SPC Model Property", pnlDumy, false);
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        #endregion
                
        void filter_Click(object sender, EventArgs e)
        {
            this.bsprData.SetFilterVisible(false);
            _sfilter.Visible = true;
            filterClicked = true;
            if (filterClicked)
            {
                fiterHide = new MenuItem("Filter_Hide");
                fiterHide.Click += new EventHandler(filter_Hide_Click);
                this.bsprData.ContextMenu.MenuItems.Add(fiterHide);
                this.bsprData.ContextMenu.MenuItems.Remove(filter);
            }
        }
        void filter_Hide_Click(object sender, EventArgs e)
        {
            this.bsprData.SetFilterVisible(false);
            _sfilter.Visible = false;
            filterClicked = false;
            if (!filterClicked)
            {
                bsprData.ContextMenu.MenuItems.Remove(fiterHide);
                bsprData.ContextMenu.MenuItems.Add(filter);
            }
        }
        int freeze_Count = 0;
        void freeze_Click(object sender, EventArgs e)
        {
            if (bsprData.ActiveSheet.ColumnCount <= 0)
            {
                return;
            }

            if (this.bsprData.ActiveSheet.ActiveColumnIndex >= 0)
            {
                bsprData.ActiveSheet.FrozenColumnCount = bsprData.ActiveSheet.ActiveColumnIndex;

                _sfilter.SetColumnFreeze(this.bsprData.ActiveSheet.ActiveColumnIndex);
                freeze_Count += 1;
            }
           

            unfreeze = new MenuItem("UnFreeze");
            unfreeze.Click +=new EventHandler(unfreeze_Click);
            if (freeze_Count == 1)
            {
                this.bsprData.ContextMenu.MenuItems.Add(unfreeze);
            }

            this.bsprData.Refresh();
        }
        
        void unfreeze_Click(object sender, EventArgs e)
        {
            
            bsprData.ActiveSheet.FrozenColumnCount = 0;
            _sfilter.SetColumnFreeze(0);

            bsprData.ContextMenu.MenuItems.Remove(unfreeze);            
            freeze_Count = 0;           
            
        }
        //SPC-854 end
        
        //spc-779 by stella
        private void ColumnMappingByItems()
        {
            _arrColConfig = new ArrayList();
            _arrColContext = new ArrayList();
            _arrColOption = new ArrayList();
            _arrColAutoCalc = new ArrayList();
            _arrColRule = new ArrayList();
            _arrColLimit = new ArrayList();
            _arrColSuspension = new ArrayList();
            
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_INTERLOCK);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_USE_EXTERNAL_SPEC_LIMIT);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_AUTO_CALCULATION);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_AUTO_GENERATE_SUB_CHART);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_ACTIVE);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_MODE);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_SAMPLE_COUNT);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_MANAGE_TYPE);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_AUTO_SETTING);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_GENERATE_SUB_CHART_WITH_INTERLOCK);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_GENERATE_SUB_CHART_WITH_AUTO_CALCULATION);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_USE_NORMALIZATION_VALUE);
            _arrColConfig.Add(Definition.COPY_MODEL.CONTEXT_INHERIT_THE_SPEC_OF_MAIN);

            _arrColContext.Add(Definition.COPY_MODEL.CONTEXT_CONTEXT_INFORMATION); //SPC-1218, KBLEE

            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_MASTER_SPEC_LIMIT);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_RAW);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_MEAN);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_STD);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_RANGE);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_EWMA_MEAN);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_EWMA_STD);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_EWMA_RANGE);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_MA);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_MS);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_MR);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_TECHNICAL_LIMIT);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_MOVING_OPTIONS);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_MEAN_OPTIONS);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_ZONE_A);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_ZONE_B);
            _arrColLimit.Add(Definition.COPY_MODEL.LIMIT_ZONE_C);

            if(USE_SUSPENSION_YN)
            {
                _arrColSuspension.Add(Definition.COPY_MODEL.RULE_ALARM_SUSPENSION_CONFIGURATION_SELECTION);
            }
            
            _arrColRule.Add(Definition.COPY_MODEL.RULE_RULE_SELECTION);

            _arrColOption.Add(Definition.COPY_MODEL.OPTION_PARAMETER_CATEGORY);
            _arrColOption.Add(Definition.COPY_MODEL.OPTION_CALCULATE_PPK);
            _arrColOption.Add(Definition.COPY_MODEL.OPTION_PRIORITY);
            _arrColOption.Add(Definition.COPY_MODEL.OPTION_SAMPLE_COUNTS);
            _arrColOption.Add(Definition.COPY_MODEL.OPTION_DAYS);
            _arrColOption.Add(Definition.COPY_MODEL.OPTION_DEFAULT_CHART_TO_SHOW);
            _arrColOption.Add(Definition.COPY_MODEL.OPTION_CHART_UDC);//2015-03-12 dkshin CHART UDC COLUMN 추가 관련 Data History

            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_AUTO_CALC_TYPE);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_AUTO_CALCULATION_PERIOD);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_AUTO_CALCULATION_COUNT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_MINIMUM_SAMPLES_TO_USE);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_DEFAULT_PERIOD);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_MAXIMUM_PERIOD_TO_USE);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_SAMPLE_RAW_PERIOD);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_SAMPLE_RAW_CNT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_SAMPLE_RAW_CALC_CNT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_SAMPLE_STATS_PERIOD);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_SAMPLE_STATS_CNT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_SAMPLE_STATS_CALC_CNT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_CONTROL_LIMIT_TO_USE);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_CONTROL_LIMIT_THREASHOLD);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_CALCULATION_WITH_SHIFT_COMPENSATION);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_CALCULATION_WITHOUT_IQR_FILTER);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_RAW_CONTROL_LIMIT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_MEAN_CONTROL_LIMIT); ;
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_STD_CONTROL_LIMIT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_RANGE_CONTROL_LIMIT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_EWMA_MEAN_CONTROL_LIMIT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_EWMA_STD_CONTROL_LIMIT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_EWMA_RANGE_CONTROL_LIMIT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_MA_CONTROL_LIMIT);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_MS_CONTROL_LIMIT);

            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_CALCULATION_THRESHOLD_OFF_YN);
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_SAMPLE_WITHOUT_OOS_YN);

            //spc-1155 by stella
            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_MR_CONTROL_LIMIT);

            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_USE_GLOBAL_YN);

            _arrColAutoCalc.Add(Definition.COPY_MODEL.AUTO_PRE_CL_COMPARISON_SKIP_YN);

            if (USE_PM_RE_CALC)
            {
                _arrColPMReCalc = new ArrayList();
                _arrColPMReCalc.Add(Definition.COPY_MODEL.PM_USE_RECALCULATION);
                _arrColPMReCalc.Add(Definition.COPY_MODEL.PM_RAW_SAMPLE_COUNT);
                _arrColPMReCalc.Add(Definition.COPY_MODEL.PM_MEAN_SAMPLE_COUNT);
            }

        }

        
        private LinkedList GetCopyModelList(string mainYN, bool hasSubConfigs, string sourceConfigRawID, string targetConfigRawID)
        {
            LinkedList llstConfigurationInfo = new LinkedList();
            #region setting configuration info.

            llstConfigurationInfo.Add(Definition.DynamicCondition_Condition_key.USER_ID,
                                      this.sessionData.UserRawID);

            llstConfigurationInfo.Add(Definition.CONDITION_KEY_MAIN_YN, mainYN);
            llstConfigurationInfo.Add(Definition.CONDITION_KEY_HAS_SUBCONFIG, hasSubConfigs);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.SOURCE_MODEL_CONFIG_RAWID, sourceConfigRawID);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.TARGET_MODEL_CONFIG_RAWID, targetConfigRawID);

            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_INTERLOCK,
                                      this._popUp.CONTEXT_INTERLOCK);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_USE_EXTERNAL_SPEC_LIMIT,
                                      this._popUp.CONTEXT_USE_EXTERNAL_SPEC_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_AUTO_CALCULATION,
                                      this._popUp.CONTEXT_AUTO_CALCULATION);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_AUTO_GENERATE_SUB_CHART,
                                      this._popUp.CONTEXT_AUTO_GENERATE_SUB_CHART);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_ACTIVE, this._popUp.CONTEXT_ACTIVE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_MODE, this._popUp.CONTEXT_MODE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_SAMPLE_COUNT,
                                      this._popUp.CONTEXT_SAMPLE_COUNT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_MANAGE_TYPE,
                                      this._popUp.CONTEXT_MANAGE_TYPE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_AUTO_SETTING,
                                      this._popUp.CONTEXT_AUTO_SETTING);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_GENERATE_SUB_CHART_WITH_INTERLOCK,
                                      this._popUp.CONTEXT_GENERATE_SUB_CHART_WITH_INTERLOCK);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_GENERATE_SUB_CHART_WITH_AUTO_CALCULATION,
                                      this._popUp.CONTEXT_GENERATE_SUB_CHART_WITH_AUTO_CALCULATION);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_INHERIT_THE_SPEC_OF_MAIN,
                                      this._popUp.CONTEXT_INHERIT_THE_SPEC_OF_MAIN);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_USE_NORMALIZATION_VALUE,
                                      this._popUp.CONTEXT_USE_NORMALIZATION_VALUE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_CONTEXT_INFORMATION,
                                      this._popUp.CONTEXT_CONTEXT_INFORMATION); //SPC-1218, KBLEE

            //SPC-676 by Louis
            llstConfigurationInfo.Add(Definition.COPY_MODEL.CONTEXT_CHART_DESCRIPTION, this._popUp.CONTEXT_CHART_DESCRIPTION);

            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_MASTER_SPEC_LIMIT,
                                      this._popUp.LIMIT_MASTER_SPEC_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_RAW, this._popUp.LIMIT_RAW);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_MEAN, this._popUp.LIMIT_MEAN);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_STD, this._popUp.LIMIT_STD);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_RANGE, this._popUp.LIMIT_RANGE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_EWMA_MEAN, this._popUp.LIMIT_EWMA_MEAN);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_EWMA_STD, this._popUp.LIMIT_EWMA_STD);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_EWMA_RANGE, this._popUp.LIMIT_EWMA_RANGE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_MA, this._popUp.LIMIT_MA);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_MS, this._popUp.LIMIT_MS);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_MR, this._popUp.LIMIT_MR);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_TECHNICAL_LIMIT, this._popUp.LIMIT_TECHNICAL_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_MOVING_OPTIONS,
                                      this._popUp.LIMIT_MOVING_OPTIONS);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_MEAN_OPTIONS,
                                      this._popUp.LIMIT_MEAN_OPTIONS);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_ZONE_A, this._popUp.LIMIT_ZONE_A);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_ZONE_B, this._popUp.LIMIT_ZONE_B);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.LIMIT_ZONE_C, this._popUp.LIMIT_ZONE_C);

            if(USE_SUSPENSION_YN)
            {
                llstConfigurationInfo.Add(Definition.COPY_MODEL.RULE_ALARM_SUSPENSION_CONFIGURATION_SELECTION, 
                    this._popUp.RULE_ALARM_SUSPENSION_CONFIGURATION_SELECTION);
            }
           
            llstConfigurationInfo.Add(Definition.COPY_MODEL.RULE_RULE_SELECTION,
                                      this._popUp.RULE_RULE_SELECTION);

            llstConfigurationInfo.Add(Definition.COPY_MODEL.OPTION_PARAMETER_CATEGORY,
                                      this._popUp.OPTION_PARAMETER_CATEGORY);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.OPTION_CALCULATE_PPK,
                                      this._popUp.OPTION_CALCULATE_PPK);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.OPTION_PRIORITY, this._popUp.OPTION_PRIORITY);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.OPTION_SAMPLE_COUNTS,
                                      this._popUp.OPTION_SAMPLE_COUNTS);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.OPTION_DAYS, this._popUp.OPTION_DAYS);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.OPTION_DEFAULT_CHART_TO_SHOW,
                                      this._popUp.OPTION_DEFAULT_CHART_TO_SHOW);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.OPTION_CHART_UDC,
                                      this._popUp.OPTION_CHART_UDC);//2015-03-12 dkshin CHART UDC COLUMN 추가 관련 Data History

            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_AUTO_CALC_TYPE, this._popUp.AUTO_AUTO_CALC_TYPE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_SAMPLE_RAW_PERIOD, this._popUp.AUTO_SAMPLE_RAW_PERIOD);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_SAMPLE_RAW_CNT, this._popUp.AUTO_SAMPLE_RAW_CNT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_SAMPLE_RAW_CALC_CNT, this._popUp.AUTO_SAMPLE_RAW_CALC_CNT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_SAMPLE_STATS_PERIOD, this._popUp.AUTO_SAMPLE_STATS_PERIOD);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_SAMPLE_STATS_CNT, this._popUp.AUTO_SAMPLE_STATS_CNT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_SAMPLE_STATS_CALC_CNT, this._popUp.AUTO_SAMPLE_STATS_CALC_CNT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_SAMPLE_WITHOUT_OOS_YN, this._popUp.AUTO_SAMPLE_WITHOUT_OOS_YN);

            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_AUTO_CALCULATION_PERIOD,
                                      this._popUp.AUTO_AUTO_CALCULATION_PERIOD);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_AUTO_CALCULATION_COUNT,
                                      this._popUp.AUTO_AUTO_CALCULATION_COUNT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_MINIMUM_SAMPLES_TO_USE,
                                      this._popUp.AUTO_MINIMUM_SAMPLES_TO_USE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_DEFAULT_PERIOD,
                                      this._popUp.AUTO_DEFAULT_PERIOD);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_MAXIMUM_PERIOD_TO_USE,
                                      this._popUp.AUTO_MAXIMUM_PERIOD_TO_USE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_CONTROL_LIMIT_TO_USE,
                                      this._popUp.AUTO_CONTROL_LIMIT_TO_USE);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_CONTROL_LIMIT_THREASHOLD,
                                      this._popUp.AUTO_CONTROL_LIMIT_THREASHOLD);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_CALCULATION_WITH_SHIFT_COMPENSATION,
                                      this._popUp.AUTO_CALCULATION_WITH_SHIFT_COMPENSATION);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_CALCULATION_WITHOUT_IQR_FILTER,
                                      this._popUp.AUTO_CALCULATION_WITHOUT_IQR_FILTER);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_RAW_CONTROL_LIMIT,
                                      this._popUp.AUTO_RAW_CONTROL_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_MEAN_CONTROL_LIMIT,
                                      this._popUp.AUTO_MEAN_CONTROL_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_STD_CONTROL_LIMIT,
                                      this._popUp.AUTO_STD_CONTROL_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_RANGE_CONTROL_LIMIT,
                                      this._popUp.AUTO_RANGE_CONTROL_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_EWMA_MEAN_CONTROL_LIMIT,
                                      this._popUp.AUTO_EWMA_MEAN_CONTROL_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_EWMA_STD_CONTROL_LIMIT,
                                      this._popUp.AUTO_EWMA_STD_CONTROL_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_EWMA_RANGE_CONTROL_LIMIT,
                                      this._popUp.AUTO_EWMA_RANGE_CONTROL_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_MA_CONTROL_LIMIT,
                                      this._popUp.AUTO_MA_CONTROL_LIMIT);
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_MS_CONTROL_LIMIT,
                                      this._popUp.AUTO_MS_CONTROL_LIMIT);

            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_CALCULATION_THRESHOLD_OFF_YN,
                                      this._popUp.AUTO_THRESHOLD_FUNTION);

            //spc-1155 by stella
            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_MR_CONTROL_LIMIT,
                                      this._popUp.AUTO_MR_CONTROL_LIMIT);

            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_USE_GLOBAL_YN,
                                      this._popUp.USE_GLOBAL_YN);

            llstConfigurationInfo.Add(Definition.COPY_MODEL.AUTO_PRE_CL_COMPARISON_SKIP_YN,
                                      this._popUp.PRE_CL_COMPARISON_SKIP_YN);
            if (USE_PM_RE_CALC)
            {
                llstConfigurationInfo.Add(Definition.COPY_MODEL.PM_USE_RECALCULATION,
                                      this._popUp.PM_USE_PM_RE_CALC);

                llstConfigurationInfo.Add(Definition.COPY_MODEL.PM_RAW_SAMPLE_COUNT,
                                          this._popUp.PM_RAW_SAMPLE_COUNT);

                llstConfigurationInfo.Add(Definition.COPY_MODEL.PM_MEAN_SAMPLE_COUNT,
                                          this._popUp.PM_MEAN_SAMPLE_COUNT);
            }

            llstConfigurationInfo.Add(COLUMN.CHANGED_ITEMS, this.CompareCopyModel(llstConfigurationInfo));

            #endregion

            return llstConfigurationInfo;
        }

        private string CompareCopyModel(LinkedList llstConfigurationInfo)
        {
            string key = string.Empty;
            string changedItems = string.Empty;

            for (int i = 0; i < llstConfigurationInfo.Count; i++)
            {
                key = llstConfigurationInfo.GetKey(i).ToString();

                if (_arrColConfig.Contains(key) && llstConfigurationInfo[key].ToString() == Definition.YES)
                {
                    changedItems += "Config,";
                    break;
                }
            }

            //SPC-1218, KBLEE, START
            for (int i = 0; i < llstConfigurationInfo.Count; i++)
            {
                key = llstConfigurationInfo.GetKey(i).ToString();

                if (_arrColContext.Contains(key) && llstConfigurationInfo[key].ToString() == Definition.YES)
                {
                    changedItems += "Context,";
                    break;
                }
            }
            //SPC-1218, KBLEE, END

            for (int i = 0; i < llstConfigurationInfo.Count; i++)
            {
                key = llstConfigurationInfo.GetKey(i).ToString();

                if (_arrColOption.Contains(key) && llstConfigurationInfo[key].ToString() == Definition.YES)
                {
                    changedItems += "Option,";
                    break;
                }
            }

            for (int i = 0; i < llstConfigurationInfo.Count; i++)
            {
                key = llstConfigurationInfo.GetKey(i).ToString();

                if (_arrColAutoCalc.Contains(key) && llstConfigurationInfo[key].ToString() == Definition.YES)
                {
                    changedItems += "AutoCalc,";
                    break;
                }

            }

            for (int i = 0; i < llstConfigurationInfo.Count; i++)
            {
                key = llstConfigurationInfo.GetKey(i).ToString();

                if (_arrColLimit.Contains(key) && llstConfigurationInfo[key].ToString() == Definition.YES)
                {
                    changedItems += "Limit,";
                    break;
                }
            }

            //spc-1361
            for (int i = 0; i < llstConfigurationInfo.Count; i++)
            {
                key = llstConfigurationInfo.GetKey(i).ToString();

                if (_arrColRule.Contains(key) && llstConfigurationInfo[key].ToString() == Definition.YES)
                {
                    changedItems += "Rule,";
                    break;
                }
            }

            if(USE_SUSPENSION_YN)
            {
                //AlarmSuspension
                for (int i = 0; i < llstConfigurationInfo.Count; i++)
                {
                    key = llstConfigurationInfo.GetKey(i).ToString();

                    if (_arrColSuspension.Contains(key) && llstConfigurationInfo[key].ToString() == Definition.YES)
                    {
                        changedItems += "AlarmSuspensionConfig,";
                    }
                }
            }

            if (USE_PM_RE_CALC)
            {
                for (int i = 0; i < llstConfigurationInfo.Count; i++)
                {
                    key = llstConfigurationInfo.GetKey(i).ToString();

                    if (_arrColPMReCalc.Contains(key) && llstConfigurationInfo[key].ToString() == Definition.YES)
                    {
                        changedItems += "PM ReCalc,";
                        break;
                    }
                }
            }

            for (int i = 0; i < llstConfigurationInfo.Count; i++)
            {
                key = llstConfigurationInfo.GetKey(i).ToString();

                if (key == Definition.COPY_MODEL.CONTEXT_CHART_DESCRIPTION && llstConfigurationInfo[key].ToString() == Definition.YES)
                {
                    changedItems += "ETC,";
                    break;
                }
            }

            changedItems = changedItems.Length==0 ? changedItems : changedItems.Substring(0, changedItems.Length - 1);
            return changedItems;
        }

        public void bbtnCopyModel_Click_1(object sender, EventArgs e)
        {
            if (this._popUp != null)
            {
                this._popUp.ShowDialog();
            }
        }

        //SPC-855 by Louis
        private bool CompareSpecLimit(DataSet SourceData, DataSet TargetData, string comparetype)
        {
            string sourceUSL = "";
            string sourceLSL = "";
            string sourceRawUCL = "";
            string sourceRawLCL = "";
            string sourceUpperControl = "";
            string sourceLowerControl = "";
            string sourceRawid = "";
            string targetUSL = "";
            string targetLSL = "";
            string targetRawUCL = "";
            string targetRawLCL = "";
            string targetUpperControl = "";
            string targetLowerControl = "";
            string targetRawid = "";

            if (SourceData != null && SourceData.Tables.Count > 0 && SourceData.Tables[0].Rows.Count > 0)
            {
                DataRow drSource = SourceData.Tables[0].Rows[0];

                sourceUSL = drSource[COLUMN.UPPER_SPEC].ToString();
                sourceLSL = drSource[COLUMN.LOWER_SPEC].ToString();
                sourceRawUCL = drSource[COLUMN.RAW_UCL].ToString();
                sourceRawLCL = drSource[COLUMN.RAW_LCL].ToString();
                sourceUpperControl = drSource[COLUMN.UPPER_CONTROL].ToString();
                sourceLowerControl = drSource[COLUMN.LOWER_CONTROL].ToString();
                sourceRawid = drSource[COLUMN.RAWID].ToString();
            }

            if (TargetData != null && TargetData.Tables.Count > 0 && TargetData.Tables[0].Rows.Count > 0)
            {
                DataRow drTarget = TargetData.Tables[0].Rows[0];

                if (comparetype == "111")
                {
                    targetUSL = sourceUSL;
                    targetLSL = sourceLSL;
                    targetRawUCL = sourceRawUCL;
                    targetRawLCL = sourceRawLCL;
                    targetUpperControl = sourceUpperControl;
                    targetLowerControl = sourceLowerControl;
                    targetRawid = sourceRawid;
                }
                else if (comparetype == "110")
                {
                    targetUSL = sourceUSL;
                    targetLSL = sourceLSL;
                    targetRawUCL = sourceRawUCL;
                    targetRawLCL = sourceRawLCL;
                    targetUpperControl = drTarget[COLUMN.UPPER_CONTROL].ToString();
                    targetLowerControl = drTarget[COLUMN.LOWER_CONTROL].ToString();
                    targetRawid = drTarget[COLUMN.RAWID].ToString();
                }
                else if (comparetype == "101")
                {
                    targetUSL = sourceUSL;
                    targetLSL = sourceLSL;
                    targetRawUCL = drTarget[COLUMN.RAW_UCL].ToString();
                    targetRawLCL = drTarget[COLUMN.RAW_LCL].ToString();
                    targetUpperControl = sourceUpperControl;
                    targetLowerControl = sourceLowerControl;
                    targetRawid = drTarget[COLUMN.RAWID].ToString();
                }
                else if (comparetype == "100")
                {
                    targetUSL = sourceUSL;
                    targetLSL = sourceLSL;
                    targetRawUCL = drTarget[COLUMN.RAW_UCL].ToString();
                    targetRawLCL = drTarget[COLUMN.RAW_LCL].ToString();
                    targetUpperControl = drTarget[COLUMN.UPPER_CONTROL].ToString();
                    targetLowerControl = drTarget[COLUMN.LOWER_CONTROL].ToString();
                    targetRawid = drTarget[COLUMN.RAWID].ToString();
                }
                else if (comparetype == "011")
                {
                    targetUSL = drTarget[COLUMN.UPPER_SPEC].ToString();
                    targetLSL = drTarget[COLUMN.LOWER_SPEC].ToString();
                    targetRawUCL = sourceRawUCL;
                    targetRawLCL = sourceRawLCL;
                    targetUpperControl = sourceUpperControl;
                    targetLowerControl = sourceLowerControl;
                    targetRawid = drTarget[COLUMN.RAWID].ToString();
                }
                else if (comparetype == "010")
                {
                    targetUSL = drTarget[COLUMN.UPPER_SPEC].ToString();
                    targetLSL = drTarget[COLUMN.LOWER_SPEC].ToString();
                    targetRawUCL = sourceRawUCL;
                    targetRawLCL = sourceRawLCL;
                    targetUpperControl = drTarget[COLUMN.UPPER_CONTROL].ToString();
                    targetLowerControl = drTarget[COLUMN.LOWER_CONTROL].ToString();
                    targetRawid = drTarget[COLUMN.RAWID].ToString();
                }
                else if (comparetype == "001")
                {
                    targetUSL = drTarget[COLUMN.UPPER_SPEC].ToString();
                    targetLSL = drTarget[COLUMN.LOWER_SPEC].ToString();
                    targetRawUCL = drTarget[COLUMN.RAW_UCL].ToString();
                    targetRawLCL = drTarget[COLUMN.RAW_LCL].ToString();
                    targetUpperControl = sourceUpperControl;
                    targetLowerControl = sourceLowerControl;
                    targetRawid = drTarget[COLUMN.RAWID].ToString();
                }
            }

            return CheckSpecLimit(targetUSL, targetLSL, targetRawUCL, targetRawLCL, targetUpperControl, targetLowerControl, targetRawid);
        }

        private bool CheckSpecLimit(string targetUSL, string targetLSL, string targetRawUCL, string targetRawLCL, string targetUpperControl, string targetLowerControl, string targetRawid)
        {
            double dUpper = 0;
            double dLower = 0;

            #region usl & ucl(raw,mean)

            if (!string.IsNullOrEmpty(targetUSL) && !string.IsNullOrEmpty(targetUpperControl))
            {
                dUpper = double.Parse(targetUSL);
                dLower = double.Parse(targetUpperControl);

                if (dUpper < dLower)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHART_USL_SMALLER_MEAN_UCL", new string[]{targetRawid, "USL", "MEAN UCL"}, null);
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(targetUSL) && !string.IsNullOrEmpty(targetRawUCL))
            {
                dUpper = double.Parse(targetUSL);
                dLower = double.Parse(targetRawUCL);

                if (dUpper < dLower)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHART_VALIDATION", new string[] { targetRawid, "USL", "RAW UCL" }, null);
                    return false;
                }
            }

            #endregion

            #region lsl & lcl(raw,mean)

            if (!string.IsNullOrEmpty(targetLSL) && !string.IsNullOrEmpty(targetLowerControl))
            {
                dUpper = double.Parse(targetLowerControl);
                dLower = double.Parse(targetLSL);

                if (dUpper < dLower)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHART_VALIDATION", new string[] { targetRawid, "MEAN LCL", "LSL" }, null);
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(targetLSL) && !string.IsNullOrEmpty(targetRawLCL))
            {
                dUpper = double.Parse(targetRawLCL);
                dLower = double.Parse(targetLSL);

                if (dUpper < dLower)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHART_VALIDATION", new string[] { targetRawid, "RAW LCL", "LSL" }, null);
                    return false;
                }
            }
            #endregion

            #region lsl & ucl(raw,mean)
            if (!string.IsNullOrEmpty(targetLSL) && !string.IsNullOrEmpty(targetUpperControl))
            {
                dUpper = double.Parse(targetUpperControl);
                dLower = double.Parse(targetLSL);

                if (dUpper < dLower)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHART_VALIDATION", new string[] { targetRawid, "MEAN UCL", "LSL" }, null);
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(targetLSL) && !string.IsNullOrEmpty(targetRawUCL))
            {
                dUpper = double.Parse(targetRawUCL);
                dLower = double.Parse(targetLSL);

                if (dUpper < dLower)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHART_VALIDATION", new string[] { targetRawid, "RAW UCL", "LSL" }, null);
                    return false;
                }
            }
            #endregion

            #region usl & lcl(raw,mean)
            if (!string.IsNullOrEmpty(targetUSL) && !string.IsNullOrEmpty(targetLowerControl))
            {
                dUpper = double.Parse(targetUSL);
                dLower = double.Parse(targetLowerControl);

                if (dUpper < dLower)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHART_VALIDATION", new string[] { targetRawid, "USL", "MEAN LCL" }, null);
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(targetUSL) && !string.IsNullOrEmpty(targetRawLCL))
            {
                dUpper = double.Parse(targetUSL);
                dLower = double.Parse(targetRawLCL);

                if (dUpper < dLower)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHART_VALIDATION", new string[] { targetRawid, "USL", "MEAN LCL" }, null);
                    return false;
                }
            }
            #endregion

            return true;
        }

        public void setComponentCondition(LinkedList llCondition)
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
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_OR_CREATE_MODEL", null, null);
                        return;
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
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_OR_CREATE_MODEL", null, null);
                    return;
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
        }

        private LinkedList CheckRawidDuplicate(ArrayList arrLimit, ArrayList arrConfig)
        {
            LinkedList llRawid = new LinkedList();
            ArrayList arrTemp = arrLimit.Clone() as ArrayList;

            for (int i = 0; i < arrConfig.Count; i++)
            {
                if (!arrLimit.Contains(arrConfig[i]))
                {
                    arrTemp.Add(arrConfig[i]);
                }
            }

            for (int i = 0; i < arrTemp.Count; i++)
            {
                llRawid.Add(i, arrTemp[i].ToString());
            }

            return llRawid;
        }

        private void bSpreadDetail_Change(object sender, ChangeEventArgs e)
        {

        }

        // SPC-3177
        private bool isValidByStandardForSave(ArrayList arrTempRawID, ArrayList arrTempSpecRawID)
        {
            // target model table
            DataSet _dsTemp = (DataSet)this.bsprData.DataSource;
            EnumerableRowCollection<DataRow> targetDataRows = _dsTemp.Tables[0].AsEnumerable().Where(r => arrTempRawID.Contains(r.Field<string>(Definition.CONDITION_KEY_CHART_ID)) || arrTempSpecRawID.Contains(r.Field<string>(Definition.CONDITION_KEY_CHART_ID)));
            DataTable dtModel = targetDataRows.CopyToDataTable();

            return isValidByStandard(dtModel);
        }

        private bool isValidByStandardForPaste(ArrayList arrTotalConfigList)
        {
            string sourceConfigRawID = null;
            string[] targetConfigRawIDs = new string[arrTotalConfigList.Count];
            bool chgSpecLimit = false, chgContext = false;
            for (int i = 0; i < arrTotalConfigList.Count; i++)
            {
                LinkedList llCopyModel = (LinkedList)arrTotalConfigList[i];
                if (i == 0)
                {
                    sourceConfigRawID = llCopyModel[Definition.COPY_MODEL.SOURCE_MODEL_CONFIG_RAWID].ToString();
                    chgSpecLimit = "Y".Equals(llCopyModel[Definition.COPY_MODEL.LIMIT_MASTER_SPEC_LIMIT].ToString());
                    chgContext = "Y".Equals(llCopyModel[Definition.COPY_MODEL.CONTEXT_CONTEXT_INFORMATION].ToString());
                }

                targetConfigRawIDs[i] = llCopyModel[Definition.COPY_MODEL.TARGET_MODEL_CONFIG_RAWID].ToString();
            }

            // target model table
            DataSet _dsTemp = (DataSet)this.bsprData.DataSource;
            EnumerableRowCollection<DataRow> targetDataRows = _dsTemp.Tables[0].AsEnumerable().Where(r => targetConfigRawIDs.Contains(r.Field<string>(Definition.CONDITION_KEY_CHART_ID)));
            DataTable dtModel = targetDataRows.CopyToDataTable();

            // set changed value - spec limit
            if (chgSpecLimit && sourceConfigRawID != null)
            {
                DataSet sourceSpecData = _wsSPC.GetSourseConfigSpecData(sourceConfigRawID);

                if (sourceSpecData != null && sourceSpecData.Tables.Count > 0 && sourceSpecData.Tables[0].Rows.Count > 0)
                {
                    string srcUSL = sourceSpecData.Tables[0].Rows[0][COLUMN.UPPER_SPEC].ToString();
                    string srcLSL = sourceSpecData.Tables[0].Rows[0][COLUMN.LOWER_SPEC].ToString();

                    foreach (DataRow dr in dtModel.Rows)
                    {
                        dr[Definition.COL_USL] = srcUSL;
                        dr[Definition.COL_LSL] = srcLSL;
                    }
                }
            }

            // set changed value - context
            if (chgContext && sourceConfigRawID != null)
            {
                LinkedList llstData = new LinkedList();
                llstData.Add(COLUMN.MODEL_CONFIG_RAWID, sourceConfigRawID);
                DataSet sourceContextData = _wsSPC.GetSPCModelContextInfo(llstData.GetSerialData());

                if (sourceContextData != null && sourceContextData.Tables.Count > 0 && sourceContextData.Tables[0].Rows.Count > 0)
                {
                    object srcModuleId = null, srcProductId = null, srcRecipeId = null, srcStepId = null;
                    bool srcHasModuleId = false, srcHasProductId = false, srcHasRecipeId = false, srcHasStepId = false;
                    foreach (DataRow dr in sourceContextData.Tables[0].Rows)
                    {
                        if (Definition.CONDITION_KEY_MODULE_ID.Equals(dr[Definition.CONDITION_KEY_CONTEXT_KEY]))
                        {
                            srcHasModuleId = true;
                            srcModuleId = dr[Definition.CONDITION_KEY_CONTEXT_VALUE];
                        } else if (Definition.CONDITION_KEY_PRODUCT_ID.Equals(dr[Definition.CONDITION_KEY_CONTEXT_KEY]))
                        {
                            srcHasProductId = true;
                            srcProductId = dr[Definition.CONDITION_KEY_CONTEXT_VALUE];
                        } else if (Definition.CONDITION_KEY_RECIPE_ID.Equals(dr[Definition.CONDITION_KEY_CONTEXT_KEY]))
                        {
                            srcHasRecipeId = true;
                            srcRecipeId = dr[Definition.CONDITION_KEY_CONTEXT_VALUE];
                        } else if (Definition.CONDITION_KEY_STEP_ID.Equals(dr[Definition.CONDITION_KEY_CONTEXT_KEY]))
                        {
                            srcHasStepId = true;
                            srcStepId = dr[Definition.CONDITION_KEY_CONTEXT_VALUE];
                        }
                    }

                    string[] columnNames = (from dc in dtModel.Columns.Cast<DataColumn>() select dc.ColumnName).ToArray();
                    foreach (DataRow dr in dtModel.Rows)
                    {
                        if (columnNames.Contains(Definition.CONDITION_KEY_MODULE_ID) && srcHasModuleId) dr[Definition.CONDITION_KEY_MODULE_ID] = srcModuleId;
                        if (columnNames.Contains(Definition.CONDITION_KEY_PRODUCT_ID) && srcHasProductId) dr[Definition.CONDITION_KEY_PRODUCT_ID] = srcProductId;
                        if (columnNames.Contains(Definition.CONDITION_KEY_RECIPE_ID) && srcHasRecipeId) dr[Definition.CONDITION_KEY_RECIPE_ID] = srcRecipeId;
                        if (columnNames.Contains(Definition.CONDITION_KEY_STEP_ID) && srcHasStepId) dr[Definition.CONDITION_KEY_STEP_ID] = srcStepId;
                    }
                }
            }

            return isValidByStandard(dtModel);
        }

        private bool isValidByStandard(DataTable dtModel)
        {
            bool isValid = true;

            // set data
            dtModel.TableName = Definition.CONDITION_KEY_MODEL;

            dtModel.Columns[COLUMN.CHART_ID].ColumnName = COLUMN.MODEL_CONFIG_RAWID;
            dtModel.Columns.Add(Definition.CONDITION_KEY_EQP_MODEL);

            foreach (DataRow r in dtModel.Rows)
            {
                r[Definition.CONDITION_KEY_EQP_MODEL] = this._sEQPModel;
            }

            dtModel.AcceptChanges();

            // validation
            LinkedList lnkLst = new LinkedList();
            lnkLst.Add(Definition.CONDITION_KEY_MODEL, dtModel);

            EESProgressBar.ShowProgress(this, "ANALYZING DATA", false);
            DataSet dsResult = _wsSPC.FindAndValidationStandardModel(lnkLst.GetSerialData());
            EESProgressBar.CloseProgress(this);

            DataTable dtResult = dsResult.Tables[Definition.CONDITION_KEY_RESULT];
            EnumerableRowCollection<DataRow> drInvalid = dtResult.AsEnumerable().Where(r => r.Field<string>(Definition.CONDITION_KEY_RESULT) == Definition.VALID_STATE.INVALID);
            isValid = (drInvalid.Count() < 1);

            // show result
            if (!isValid)
            {
                BISTel.eSPC.Page.Modeling.Popup.StandardInvalidPopup popup = new BISTel.eSPC.Page.Modeling.Popup.StandardInvalidPopup();
                popup.data = drInvalid.CopyToDataTable();
                popup.InitializePopup();
                popup.ShowDialog(this);
            }

            return isValid;
        }

        private void bsprData_ButtonClicked(object sender, EditorNotifyEventArgs e)
        {
            try
            {
                if (e.Column == (int)iColIdx.DETAIL)
                {
                    this.ClickToExpand(e.Row);
                    this.bsprData.LeaveCellAction();
                    this.btxtSPCModelName.Focus();
                }
                else if (e.Column == (int)iColIdx.SELECT)
                {
                    this.RefreshDetailSpread(e.Row);
                    this.bsprData.LeaveCellAction();
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
            }
        }


        private void bSpreadDetail_ComboSelChange(object sender, EditorNotifyEventArgs e)
        {
            try
            {
                if (e.Column == (int)iDetailColIdx.SPC_RULE_NO)
                {
                    for (int i = 0; i < bSpreadDetail.ActiveSheet.ColumnCount; i++)
                    {
                        bSpreadDetail.ActiveSheet.Cells[e.Row, i].BackColor = Color.Transparent;

                        if (i == (int)iDetailColIdx.ALARM_LEVEL || i == (int)iDetailColIdx.SPC_RULE_NO || i == (int)iDetailColIdx.OCAP || i == (int)iDetailColIdx.RULE_ORDER)
                            bSpreadDetail.ActiveSheet.Cells[e.Row, i].Locked = false;
                        else
                        {
                            if (e.EditingControl != null && i != (int)iDetailColIdx.MODEL_CONFIG_RAWID)
                                bSpreadDetail.ActiveSheet.Cells[e.Row, i].Value = "";
                            bSpreadDetail.ActiveSheet.Cells[e.Row, i].Locked = true;
                        }
                    }

                    string ruleNo = string.Empty;
                    if (e.EditingControl != null)
                        ruleNo = ((FarPoint.Win.FpCombo)e.EditingControl).SelectedItem.ToString();
                    else
                        ruleNo = (string)sender;

                    string[] optionNames = _ruleInfoLink[ruleNo].ToString().Substring(1).Split(',');


                    foreach (var optionName in optionNames)
                    {
                        if (string.IsNullOrEmpty(optionName))
                            continue;

                        Color backColor = Color.Yellow;
                        if (_lockColume.Contains(string.Format("'{0}'", optionName)))
                            backColor = Color.LightGreen;
                        else if ("Sample count".Equals(optionName) && _unlockColumeSC.Contains(string.Format("'{0}'", ruleNo)))
                        {
                            backColor = Color.Yellow;
                        }

                        string optionTitle = optionName;
                        if ("N".Equals(optionName))
                            optionTitle = "N1";

                        if ("n".Equals(optionName))
                            optionTitle = "N2";

                        optionTitle = optionTitle.Replace(" ", "_");

                        iDetailColIdx iDetailCol = (iDetailColIdx)Enum.Parse(typeof(iDetailColIdx), optionTitle.ToUpper());

                        bSpreadDetail.ActiveSheet.Cells[e.Row, (int)iDetailCol].BackColor = backColor;


                        if(Color.Yellow.Equals(backColor))
                            bSpreadDetail.ActiveSheet.Cells[e.Row, (int)iDetailCol].Locked = false;
                    }

                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.bSpreadDetail.LeaveCellAction();
                EESProgressBar.CloseProgress(this);
            }
        }
    }
}
