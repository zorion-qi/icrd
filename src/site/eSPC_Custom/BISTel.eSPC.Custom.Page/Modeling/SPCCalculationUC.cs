using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.IO;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Statistics.Algorithm.Stat;

using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;
using BISTel.PeakPerformance.Client.DataHandler;

using BISTel.PeakPerformance.Client.DataAsyncHandler;
using BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar;

using BISTel.eSPC.Common;
using BISTel.eSPC.Page.Common;
using FarPoint.Win.Spread;
using Steema.TeeChart.Tools;
using Steema.TeeChart.Styles;

using System.CodeDom;
using System.Globalization;
using System.Text.RegularExpressions;
using BISTel.PeakPerformance.Statistics;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition.DCControl;
using BISTel.PeakPerformance.Client.BISTelControl.BConditionTree;
using BISTel.eSPC.FacadeCallWS.eSPCWebService;
using Series = Steema.TeeChart.Styles.Series;
using System.Linq;
using BISTel.eSPC.Page.Modeling;
using BISTel.eSPC.Custom.Page.Common;
using static BISTel.eSPC.Custom.Page.Common.Controls.CalculateChart;

namespace BISTel.eSPC.Custom.Page.Modeling
{
    public partial class SPCCalculationUC : BasePageUCtrl
    {

        #region ::: Field

        private eSPCWebService.eSPCWebService _wsSPC = null;
        private eSPCCustomWebService.eSPCCustomWebService _ws = null;

        Initialization _Initialization;
        LinkedList _llstSearchCondition = new LinkedList();

        BISTel.eSPC.Common.BSpreadUtility _SpreadUtil;
        BISTel.eSPC.Common.CommonUtility _ComUtil;

        private SortedList _slParamColumnIndex = new SortedList();
        private SortedList _slSpcModelingIndex = new SortedList();

        private string _sSiteRawid;
        private string _sSite;
        private string _sFabRawid;
        private string _sFab;
        private string _sParamTypeCD;
        private string _sLineRawid;
        private string _sLine;
        private string _sAreaRawid;
        private string _sArea;
        private string _sEQPModel;
        private string _sSPCModelRawid;
        private string _sSPCModelName;
        private string _filter = null;

        private int _iSelectColIndex = -1;
        private int _iModifyColIndex = -1;
        private int _iRawidColIndex = -1;
        private int _iSpcModelNameColIndex = -1;
        private int _iParamAliasColIndex = -1;
        private int _iMainYnColIndex = -1;
        private int _iModuleIdColIndex = -1;
        private int _iInterlockYnColIndex = -1;
        private int _iActivationYnColIndex = -1;
        private int _iUpperSpecColIndex = -1;
        private int _iLowerSpecColIndex = -1;
        private int _iTargetColIndex = -1;
        private int _iUpperControlColIndex = -1;
        private int _iLowerControlColIndex = -1;
        private int _iRawUclColIndex = -1;
        private int _iRawLclColIndex = -1;

        private DataSet _dsSPCModeData = new DataSet();
        private DataTable _dtTableOriginal = new DataTable();

        ChartInterface mChartVariable;
        SourceDataManager _dataManager = null;
        DataSet mDSChart = null;
        ChartUtility mChartUtil;
        LinkedList mllstChartSeriesVisibleType = null;
        private bool _bsprDataValidate = true;

        private string mStartTime = string.Empty;
        private string mEndTime = string.Empty;

        //SPC-812
        public bool _sCalculation = true;

        DefaultRawChart chartBase;
        DefaultCalcChart chartCalcBase;

        int iValueIndex = -1;

        private string _sModelConfigRawID;
        private string _sModelConfigRawIDforSave;
        private string _sMainYNforSave;
        private string _sParamAlias;
        LinkedList mllstContextType;
        private string _sUSL = "";
        private string _sLSL = "";
        private string _sChartValueType;

        ContextMenu ctChart;
        ContextMenu ctSpread;
        ArrayList arrOutlierList = new ArrayList();
        ArrayList _alViolatedDataList = new ArrayList();

        private string _sChartType = string.Empty;
        LinkedList _mllstChart = new LinkedList();
        LinkedList llstTraceCondition = new LinkedList();

        private List<int> lstTempForSetOulierPreview = new List<int>();

        private int _selectedRawID = -1;
        private int _prevSumOptionClickedRawID = -1;
        private int _iRawIdForRuleOption = -1;

        private string _sTarget;
        private bool _bUseComma;
        private bool _isSummaryOptionSetting = false;
        private bool _isUseRuleSimulation = false;
        private bool _isPreveiwMouseUp = false;

        private DataSet _dsSummaryOptionResult;
        private DataRestriction _dataRestriction;

        private DataSet _dsFilter;
        private DataSet _dsCustomContext;
        private DataSet _dsEQPModelFilter;

        //SPC-1594, kblee, EQP Restriction 사전작업에 쓰이는 Multi Thread용 ArrayList
        private ArrayList _arrAcceptedEQPId;
        private ArrayList _arrAcceptedModuleName;
        private ArrayList _arrAcceptedModuleId;
        private ArrayList _arrAcceptedAlias;

        private Hashtable _htCalcInfo;
        private bool _isMet;
        private bool USE_STANDARD_MODEL = false;
        private LinkedList _llCondition;

        public event LinkTraceDataViewEventHandlerPopup linkTraceDataViewEventPopup;

        enum OutlierLimitType
        {
            CONSTANT,
            VALUE,
            SIGMA,
            CONTROL
        }

        #endregion


        #region ::: Properties

        public ChartInterface ChartVariable
        {
            get { return this.mChartVariable; }
            set { this.mChartVariable = value; }
        }

        public SessionData SessionData
        {
            get { return this.sessionData; }
            set { this.sessionData = value; }
        }

        public string SModelConfigRawID
        {
            get { return this._sModelConfigRawID; }
            set { this._sModelConfigRawID = value; }
        }

        public string SParamAlias
        {
            get { return this._sParamAlias; }
            set { this._sParamAlias = value; }
        }
        public string SSITE
        {
            set { this._sSite = value; }
        }

        public string SFAB
        {
            set { this._sFab = value; }
        }

        public string SLINE
        {
            set { this._sLine = value; }
        }

        public string SAREA
        {
            set { this._sArea = value; }
        }

        public string SLINE_RAWID
        {
            set { this._sLineRawid = value; }
        }

        public string SAREA_RAWID
        {
            set { this._sAreaRawid = value; }
        }

        public string SEQP_MODEL
        {
            set { this._sEQPModel = value; }
        }

        public string FILTER
        {
            get { return this._filter; }
            set { this._filter = value; }
        }

        public bool ISSUMMARYOPTIONSETTING
        {
            get { return this._isSummaryOptionSetting; }
            set { this._isSummaryOptionSetting = value; }
        }

        public DataSet SUMMARYOPTIONRESULT
        {
            get { return this._dsSummaryOptionResult; }
            set { this._dsSummaryOptionResult = value; }
        }

        public string SApplicationName
        {
            set { this.ApplicationName = value; }
        }

        public bool IsMet
        {
            set { this._isMet = value; }
        }

        #endregion


        #region ::: Constructor

        public SPCCalculationUC()
        {
            InitializeComponent();
        }

        #endregion

        #region ::: Override Method
        string _spcModelLevel = string.Empty;

        public override void PageInit()
        {
            this.InitializePage();

            BISTel.PeakPerformance.Client.CommonLibrary.GlobalDefinition.IsDeveloping = true;

            if (this.GetType().FullName == "BISTel.eSPC.Custom.Page.Modeling.SPCCalculationUC")
            {
                this.KeyOfPage = "BISTel.eSPC.Custom.Page.Modeling.SPCCalculationUC";
            }
            else if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
            {
                LinkedList llstCondtion = new LinkedList();
                llstCondtion.Add(Definition.CONDITION_KEY_USE_YN, "Y");
                llstCondtion.Add(Definition.CONDITION_KEY_CATEGORY, "SPC_MODEL_LEVEL");

                DataSet dsModelLevel = _wsSPC.GetCodeData(llstCondtion.GetSerialData());
                if (DSUtil.CheckRowCount(dsModelLevel))
                {
                    _spcModelLevel = dsModelLevel.Tables[0].Rows[0][COLUMN.CODE].ToString();
                }

                this.KeyOfPage = "BISTel.eSPC.Page.Modeling.SPCModelingUC";

                if (_spcModelLevel == Definition.CONDITION_KEY_EQP_MODEL)
                {
                    this._dsEQPModelFilter = _wsSPC.GetEQPModelFilter(this.sessionData.UserRawID);

                    DCBar dc = (DCBar)this.DynaminCondition;

                    BTreeCombo bCombo = dc.GetControlByContextID("ESPC_COMBO_TREE") as BTreeCombo;
                    BTreeView _btvCondition = bCombo.TreeView;

                    _btvCondition.BeforeExpand += new TreeViewCancelEventHandler(this.Tree_BeforeExpand);
                    _btvCondition.AfterExpand += new TreeViewEventHandler(this.btv_AfterExpand);
                    _btvCondition.RefreshNode += new BTreeView.RefreshNodeEventHandler(this.Tree_RefreshNode);
                }
            }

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
        }

        void btv_AfterExpand(object sender, TreeViewEventArgs e)
        {
            DCValueOfTree dcValue = TreeDCUtil.GetDCValue(e.Node); // TreeNode에서 DCValueOfTree값을 추출.
            if (dcValue == null) return;

            if (this._spcModelLevel == Definition.CONDITION_KEY_EQP_MODEL)
            {
                if (dcValue.ContextId == Definition.CONDITION_SEARCH_KEY_AREA)
                {
                    for (int i = 0; i < e.Node.Nodes.Count; i++)
                    {
                        BTreeNode btn = (BTreeNode)e.Node.Nodes[i];

                        btn.Nodes.Clear();
                        btn.IsVisibleCheckBox = true;
                        btn.IsVisibleNodeType = true;
                    }
                }

            }
            else
            {
                if (dcValue.ContextId == Definition.CONDITION_SEARCH_KEY_LINE)
                {
                    for (int i = 0; i < e.Node.Nodes.Count; i++)
                    {
                        BTreeNode btn = (BTreeNode)e.Node.Nodes[i];

                        btn.Nodes.Clear();
                        btn.IsVisibleCheckBox = true;
                        btn.IsVisibleNodeType = true;
                    }
                }
            }
        }

        void Tree_RefreshNode(object sender, RefreshNodeEventArgs e)
        {
            DCValueOfTree dcValue = TreeDCUtil.GetDCValue(e.TargetNode);
            if (dcValue == null) return;

            if (dcValue.ContextId == Definition.CONDITION_SEARCH_KEY_EQP)
            {
                e.TargetNode.Nodes.Clear();
            }
        }

        void Tree_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            DCValueOfTree dcValue = TreeDCUtil.GetDCValue(e.Node); // TreeNode에서 DCValueOfTree값을 추출.
            if (dcValue == null) return;

            if (this._spcModelLevel == Definition.CONDITION_KEY_EQP_MODEL)
            {
                if (dcValue.ContextId == Definition.CONDITION_SEARCH_KEY_AREA)
                {
                    for (int i = e.Node.Nodes.Count - 1; i >= 0; i--)
                    {
                        this.DeleteNode(e.Node);
                    }
                }
            }
        }

        public void DeleteNode(TreeNode node)
        {
            if (_dsEQPModelFilter != null)
            {

                DCValueOfTree dcParent = TreeDCUtil.GetDCValue(node);
                for (int i = node.Nodes.Count - 1; i >= 0; i--)
                {
                    DCValueOfTree dcValue = TreeDCUtil.GetDCValue(node.Nodes[i]);
                    if (!IsShowNode(dcParent.Value, dcValue.Value))
                    {
                        node.Nodes.RemoveAt(i);
                    }
                }

            }
        }

        public bool IsShowNode(string dcParent, string dcValue)
        {
            bool bResult = false;

            if (_dsEQPModelFilter != null)
            {
                foreach (DataRow dr in _dsEQPModelFilter.Tables[0].Rows)
                {
                    if (dr[Definition.CONDITION_KEY_AREA_RAWID].ToString() == dcParent && dr[Definition.CONDITION_KEY_EQP_MODEL].ToString() == dcValue)
                    {
                        bResult = true;
                    }
                }
            }
            else
            {
                bResult = true;
            }

            return bResult;
        }

        public void InitializeCondition()
        {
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

                    _llstSearchCondition.Add(Definition.CONDITION_SEARCH_KEY_AREA, _dtArea);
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
                    _llstSearchCondition.Add(Definition.CONDITION_SEARCH_KEY_EQPMODEL, dtEQPModel);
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

                    _llstSearchCondition.Add(Definition.CONDITION_KEY_FILTER, _dtFilter);
                }

                DataTable dtSPCModelList = dtTemp.Clone();

                DataRow row = dtSPCModelList.NewRow();
                row[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = "SPC MODEL LIST";
                row[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA] = "SPC MODEL LIST";
                row[Definition.CONDITION_SEARCH_KEY_CHECKED] = "F";

                dtSPCModelList.Rows.Add(row);

                _llstSearchCondition.Add("SPC MODEL LIST", dtSPCModelList);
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
                    _llstSearchCondition.Add(Definition.CONDITION_KEY_GROUP_NAME, dtGroup);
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

                    _llstSearchCondition.Add(Definition.CONDITION_SEARCH_KEY_SPCMODEL, dtSPCModel);
                }
            }

            this.RefreshConditions(this._llstSearchCondition);
        }

        public override void PageSearch(LinkedList llCondition)
        {
            //초기화
            this.InitializePageData();
            DataTable dt = new DataTable();

            //SPC-929, KBLEE, START 
            if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_SITE))
            {
                dt = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SITE];
                this._sSite = dt.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                this._sSiteRawid = DCUtil.GetValueData(dt);
            }

            if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_FAB))
            {
                dt = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_FAB];
                this._sFab = dt.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                this._sFabRawid = DCUtil.GetValueData(dt);
            }
            //SPC-929, KBLEE. END 

            if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_LINE))
            {
                dt = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_LINE];
                this._sLine = dt.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                this._sLineRawid = DCUtil.GetValueData(dt);
            }

            if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_AREA))
            {
                dt = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_AREA];
                this._sAreaRawid = DCUtil.GetValueData(dt);
                this._sArea = dt.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
            }
            else
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_AREA", null, null);
                return;
            }

            if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_EQPMODEL))
            {
                dt = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_EQPMODEL];
                this._sEQPModel = dt.Rows[0][DCUtil.VALUE_FIELD].ToString();

                if (!llCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_MODEL", null, null);
                    return;
                }
                else
                {
                    DataTable dtSPCModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                    this._sSPCModelRawid = dtSPCModel.Rows[0][DCUtil.VALUE_FIELD].ToString();
                    this._sSPCModelName = dtSPCModel.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                }
            }
            else
            {
                this._sEQPModel = "";

                if (!llCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_MODEL", null, null);
                    return;
                }
                else
                {
                    DataTable dtSPCModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                    this._sSPCModelRawid = dtSPCModel.Rows[0][DCUtil.VALUE_FIELD].ToString();
                    this._sSPCModelName = dtSPCModel.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                }
            }

            if (llCondition.Contains(Definition.CONDITION_KEY_GROUP_NAME))
            {
                DataTable dtGroup = (DataTable)llCondition[Definition.CONDITION_KEY_GROUP_NAME];

                string _sSPCGroupName = dtGroup.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
            }

            if (llCondition.Contains(Definition.CONDITION_KEY_FILTER))
            {
                DataTable dtFilter = (DataTable)llCondition[Definition.CONDITION_KEY_FILTER];
                string _sConditionFilter = dtFilter.Rows[0][DCUtil.VALUE_FIELD].ToString();
            }
            else
            {
                ComponentCondition.GetInstance().Set(Definition.CONDITION_SEARCH_KEY_FILTER, Definition.CONDITION_SEARCH_KEY_FILTER, "");
            }

            setComponentCondition(llCondition);

            if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
            {
                if (!UserAuthorityHandler.isAvailableFunction(this.ApplicationName, true, "SPC_DATA_RESTRICTION", this.sessionData.UserId, this._sSite, this._sFab, this._sLine, this._sArea.Trim('\'')))
                {
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("GENERAL_NOT_ENOUGHT_SUFFICIENT"), null, null, true);
                    this.InitializePage();
                    return;
                }
            }
            else
            {
                if (!UserAuthorityHandler.isAvailableFunction(this.ApplicationName, true, this.FunctionName, this.sessionData.UserId, this._sSite, this._sFab, this._sLine, this._sArea.Trim('\'')))
                {
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("GENERAL_NOT_ENOUGHT_SUFFICIENT"), null, null, true);
                    this.InitializePage();
                    return;
                }
            }

            this._llCondition = llCondition;

            //SPC-812
            this.ConfigListDataBinding(true);
            this.CheckUserAuth();

        }

        #endregion

        #region ::: PageLoad & Initialize

        public void InitializePopup()
        {
            this.InitializePage();
            this.ConfigListDataBindingPopup();
            this.CheckUserAuth();
        }


        public void InitializePage()
        {
            this._wsSPC = new WebServiceController<eSPCWebService.eSPCWebService>().Create();

            if (this._ws == null)
            {
                this._ws = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();
            }
            _ws.Timeout = CustomDefine.WEBSERVICE_TIMEOUT;

            this._Initialization = new Initialization();
            this._Initialization.InitializePath();

            this._SpreadUtil = new BSpreadUtility();
            this._ComUtil = new CommonUtility();

            this.mChartVariable = new ChartInterface();
            this._dataManager = new SourceDataManager();
            this.mChartUtil = new ChartUtility();

            this._dataRestriction = new DataRestriction();

            _dsSummaryOptionResult = new DataSet(); //SPC-929, KBLEE

            this.InitializeCode();
            this.InitializeDataButton();
            this.InitializeBSpread();
            this.InitializeLayout();
        }

        public void InitializeLayout()
        {
            //spc-1281
            this._bUseComma = AppConfiguration.GetConfigValue(Definition.PATH_ESPC, Definition.PATH_SPC_MODELING, Definition.CONFIG_USE_COMMA, false);

            this.bDtStart.Value = DateTime.Now.AddDays(-7).Subtract(TimeSpan.FromHours(1));
            this.bDtEnd.Value = DateTime.Now.Subtract(TimeSpan.FromHours(-1));
            ctChart = new ContextMenu();
            ctChart.MenuItems.Add("Set Outlier", new EventHandler(ChartMenuClick));
            ctChart.MenuItems.Add("UnSet Outlier", new EventHandler(ChartMenuClick));

            ctSpread = new ContextMenu();
            ctSpread.MenuItems.Add("Set Outlier", new EventHandler(SpreadMenuClick));
            ctSpread.MenuItems.Add("UnSet Outlier", new EventHandler(SpreadMenuClick));

            this.bcboOutlierType.SelectedIndex = 0;

            this.bchkSummaryData.Enabled = false; //SPC-929, KBLee
            this.bbtnSummaryOption.Enabled = false; //SPC-929, KBLee

            _sChartValueType = Definition.CHART_COLUMN.MEAN; //SPC-930, KBLEE

            if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
            {
                this.bapnlUSL.Visible = false;
                this.bapnlTarget.Visible = false;
                this.bapnlLSL.Visible = false;
                this.bapnlSave.Visible = false;
                this.rbtnControlLimit.Visible = false;
                this.rbtnAverage.Visible = false;
                this.panel42.Visible = false;

                Label lblAverage = new Label();
                lblAverage.Text = "Use Average";
                lblAverage.TextAlign = ContentAlignment.MiddleLeft;

                Label lblPanel = new Label();
                lblPanel.Image = global::BISTel.eSPC.Custom.Page.Properties.Resources.bullet_01;

                Panel pAverage = new Panel();
                pAverage.Width = 12;
                pAverage.Height = 24;


                this.panel5.Controls.Add(lblAverage);
                lblAverage.Dock = DockStyle.Fill;

                pAverage.Controls.Add(lblPanel);
                lblPanel.Dock = DockStyle.Fill;

                this.panel5.Controls.Add(pAverage);
                pAverage.Dock = DockStyle.Left;

                this.bapnlUSL.AutoSize = true;
                this.bapnlTarget.AutoSize = true;
                this.bapnlLSL.AutoSize = true;
                this.bapnlSave.AutoSize = true;
                this.panel42.AutoSize = true;
            }

            this.bcboSidedOption.Items.Clear();
            this.bcboSidedOption.Items.AddRange(Definition.CALCULATION_SIDED);
        }

        private void InitializeCode()
        {
            LinkedList lk = new LinkedList();
            lk.Add(Definition.CONDITION_KEY_CATEGORY, Definition.CODE_CATEGORY_CONTROL_CHART);
            lk.Add(Definition.CONDITION_KEY_USE_YN, "Y");
            this.mDSChart = this._wsSPC.GetCodeData(lk.GetSerialData());

            if (!DataUtil.IsNullOrEmptyDataSet(this.mDSChart) && this.bcboChartType.Items.Count == 0)
            {
                _ComUtil.SetBComboBoxData(this.bcboChartType, this.mDSChart, COLUMN.CODE, COLUMN.CODE, "", true);

                foreach (DataRow dr in this.mDSChart.Tables[0].Rows)
                {
                    if (!this._mllstChart.Contains(dr[COLUMN.CODE]))
                    {
                        this._mllstChart.Add(dr[COLUMN.CODE], dr[COLUMN.DESCRIPTION]);
                    }
                }
            }

            LinkedList _llstData = new LinkedList();
            DataSet dsContextType = _wsSPC.GetContextType(_llstData.GetSerialData());
            this.mllstContextType = CommonPageUtil.SetContextType(dsContextType);

            USE_STANDARD_MODEL = bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_standard_model"), "false", true));
        }

        private void InitializeChartSeriesVisibleType()
        {
            this.mllstChartSeriesVisibleType = new LinkedList();
            Hashtable htButtonList = this._Initialization.InitializeChartSeriesList(Definition.PAGE_KEY_SPC_CONTROL_CHART_UC, Definition.CHART_BUTTON.CHART_SERIES, this.sessionData);
            for (int i = htButtonList.Count - 1; i >= 0; i--)
            {
                Hashtable htButtonAttributes = (Hashtable)htButtonList[i.ToString()];
                string sButtonName = htButtonAttributes[Definition.XML_VARIABLE_BUTTONKEY].ToString();
                string Visible = htButtonAttributes[Definition.XML_VARIABLE_BUTTONVISIBLE].ToString().ToUpper();
                string DefaultVisible = htButtonAttributes[Definition.XML_VARIABLE_DEFAULTVALUE].ToString().ToUpper();

                if (Visible == Definition.VARIABLE_TRUE.ToUpper())
                {
                    this.mllstChartSeriesVisibleType.Add(MSGHandler.GetVariable(sButtonName), true);
                }
            }

        }

        public void InitializeDataButton()
        {
            if (this._isMet || this.GetType().FullName == "BISTel.eSPC.Page.Modeling.MET.Modeling.SPCCalculationUC")
            {
                this.FunctionName = Definition.FUNC_KEY_SPC_MET_CALCULATION;
            }
            else
            {
                this.FunctionName = Definition.FUNC_KEY_SPC_CALCULATION;
            }
            this.bbtnList.Items.Add(Definition.ButtonKey.SPC_SAVE, true);
            this.bbtnList.Show();
            //this.bbtnList.Items.Add("SPC_SAVE");
            base.ApplyAuthory(this.bbtnList);
        }

        public void InitializeBSpread()
        {
            this.bsprData.ClearHead();
            this.bsprData.AddHeadComplete();
            this.bsprData.UseSpreadEdit = true;
            this.bsprData.AutoGenerateColumns = true;
            this.bsprData.DataAutoHeadings = true;
            this.bsprData.UseAutoSort = false;

            this.bsprChartData.ClearHead();
            this.bsprChartData.AddHeadComplete();
            this.bsprChartData.UseSpreadEdit = false;
            this.bsprChartData.AutoGenerateColumns = true;
            this.bsprChartData.DataAutoHeadings = true;
            this.bsprChartData.UseAutoSort = false;
            this.bsprChartData.Locked = true;

            //SPC-761 By Louis - ContextMenu 삭제
            this.bsprChartData.UseGeneralContextMenu = false;
        }

        public void InitializeBTextBox()
        {
            this._sUSL = "";
            this._sLSL = "";
            this._sTarget = "";
            this.btxtCSigma.Clear();
            this.btxtAvg.Clear();
            this.btxtLCL.Clear();
            this.btxtLSL.Clear();
            this.btxtSTD.Clear();
            this.btxtUCL.Clear();
            this.btxtUSL.Clear();
            this.btxtTarget.Clear();

            this.ntxtOutlierAverage.AllowDecimalSeperator = true;
        }

        public void InitializePageData()
        {
            this._sLineRawid = null;
            this._sAreaRawid = null;
            this._sEQPModel = null;

            //SPC-930, KBLEE, START
            this.bcboRule.Items.Clear();
            this.blbRuleResult.Text = "";

            _alViolatedDataList.Clear();
            _isUseRuleSimulation = false;
            //SPC-930, KBLEE, END

            this.InitializeBSpread();
            this.InitializeBTextBox();
            this.pnlChart.Controls.Clear();
            this._dtTableOriginal = new DataTable();
        }

        public void InitializeChart()
        {
            try
            {
                if (this.ChartVariable.dtParamData != null && this.ChartVariable.dtParamData.Rows.Count > 0)
                {
                    _dataManager.RawDataTableOriginal = this.ChartVariable.dtParamData.Copy();
                    _dataManager.RawDataTable = this.ChartVariable.dtParamData.Copy();
                }

                this.pnlChart.Controls.Clear();

                chartBase = null;
                chartCalcBase = null;

                Steema.TeeChart.Tools.CursorTool _cursorTool = null;

                this._sChartType = bcboChartType.Text;
                string strKey = this._sChartType;
                string strValue = this._mllstChart[strKey].ToString();

                if (this._sChartType == Definition.CHART_TYPE.RAW)
                {
                    chartBase = new DefaultRawChart(_dataManager);
                    chartBase.ClearChart();
                    chartBase.Title = strValue;
                    chartBase.Name = strKey;
                    chartBase.Pagekey = Definition.PAGE_KEY_SPC_CONTROL_CHART_UC;
                    chartBase.Itemkey = Definition.CHART_BUTTON.CHART_DEFAULT;
                    chartBase.SPCChartTitlePanel.Name = strKey;
                    chartBase.SPCChartTitlePanel.MaxResizable = false;
                    chartBase.URL = this.URL;
                    chartBase.Dock = System.Windows.Forms.DockStyle.Fill;

                    //SPC-929, KBLEE, START
                    if (bchkSummaryData.Checked)
                    {
                        chartBase.ISSUMMARYDATA = true;
                    }
                    //SPC-929, KBLEE, END

                    chartBase.ContextMenu = ctChart;
                    this.bsprChartData.ContextMenu = ctSpread;
                    chartBase.ParentControl = this.pnlChart;
                    chartBase.StartDateTime = ChartVariable.dateTimeStart;
                    chartBase.EndDateTime = ChartVariable.dateTimeEnd;
                    chartBase.mllstContextType = this.mllstContextType;
                    chartBase.SettingXBarInfo(strKey, Definition.CHART_COLUMN.TIME, ChartVariable.lstRawColumn, mllstChartSeriesVisibleType);

                    bool result = false;

                    if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                    {
                        chartBase.PageName = this.GetType().FullName;
                        chartBase.dsFilter = _dsFilter;
                        chartBase.dsContextData = _dsCustomContext;
                    }

                    if (bchkSampling.Checked)
                    {
                        result = chartBase.DrawSPCChart(true, int.Parse(btxtSamplePeriod.Text), int.Parse(btxtSampleCnt.Text), int.Parse(btxtWSampleCnt.Text));
                    }
                    else
                    {
                        result = chartBase.DrawSPCChart();
                    }

                    if (result)
                    {
                        _cursorTool = new Steema.TeeChart.Tools.CursorTool();
                        _cursorTool.Active = true;
                        _cursorTool.Style = Steema.TeeChart.Tools.CursorToolStyles.Both;
                        _cursorTool.Pen.Style = System.Drawing.Drawing2D.DashStyle.Dot;
                        _cursorTool.Pen.Color = Color.Gray;
                        _cursorTool.FollowMouse = true;
                        chartBase.SPCChart.Chart.Tools.Add(_cursorTool);

                        chartBase.SPCChart.Chart.MouseLeave += new EventHandler(Chart_MouseLeave);
                        chartBase.SPCChart.ClickSeries += new Steema.TeeChart.TChart.SeriesEventHandler(SPCChart_ClickSeries);

                        this.pnlChart.Controls.Add(chartBase);

                        if (chartBase.IsWaferColumn)
                        {
                            DataTable dt = chartBase.dtDataSource.Copy();
                            if (dt.Columns.Contains(Definition.CHART_COLUMN.TIME2))
                            {
                                dt.Columns.Remove(Definition.CHART_COLUMN.TIME2);
                            }
                            if (dt.Columns.Contains("TIME"))
                            {
                                dt.Columns.Remove("TIME");
                            }
                            if (dt.Columns.Contains(CommonChart.COLUMN_NAME_SEQ_INDEX))
                            {
                                dt.Columns.Remove(CommonChart.COLUMN_NAME_SEQ_INDEX);
                            }

                            this.bsprChartData.DataSet = dt;
                        }
                        else
                        {
                            //SPC-929, KBLEE, START
                            if (bchkSummaryData.Checked)
                            {
                                this.bsprChartData.DataSource = CommonPageUtilUsingThread.ExcelExportUsingSummaryData(_dataManager.RawDataTable, ChartVariable.lstRawColumn);
                                this.bsprChartData.ChangeDateToDateTimeFormat(Definition.DATETIME_FORMAT_MS, false);

                                int columnNum = this.bsprChartData.ActiveSheet.Columns.Count;

                                for (int i = 0; i < columnNum; i++)
                                {
                                    string columnName = this.bsprChartData.ActiveSheet.Columns[i].Label;

                                    if (columnName.Equals(Definition.COL_RAW_USL) || columnName.Equals(Definition.COL_RAW_LSL) ||
                                        columnName.Equals(Definition.COL_RAW_UCL) || columnName.Equals(Definition.COL_RAW_LCL) ||
                                        columnName.Equals(Definition.COL_RAW_TARGET))
                                    {
                                        this.bsprChartData.ActiveSheet.Columns[i].Visible = false;
                                    }
                                }
                            }
                            else
                            {
                                this.bsprChartData.DataSet = CommonPageUtilUsingThread.ExcelExport(_dataManager.RawDataTableOriginal, ChartVariable.lstRawColumn);
                                this.bsprChartData.ChangeDateToDateTimeFormat(Definition.DATETIME_FORMAT_MS, false);
                            }
                            //SPC-929, KBLEE, END                            
                        }

                        //Column Size 조절
                        for (int cIdx = 0; cIdx < this.bsprChartData.ActiveSheet.Columns.Count; cIdx++)
                        {
                            //this.bsprChartData.ActiveSheet.ColumnHeader.Cells[0, cIdx].Text = ((DataSet)this.bsprChartData.DataSource).Tables[0].Columns[cIdx].ToString();
                            if (((DataSet)this.bsprChartData.DataSet).Tables[0].Columns[cIdx].ToString() == Definition.CHART_COLUMN.TIME)
                            {
                                //this.bsprChartData.ActiveSheet.Columns[cIdx].Width = this.bsprChartData.ActiveSheet.Columns[cIdx].GetPreferredWidth();
                                this.bsprChartData.ActiveSheet.Columns[cIdx].Width = this.bsprChartData.ActiveSheet.GetPreferredColumnWidth(cIdx, PreferredSizeColumnOptions.IncludeAll) + 5;
                            }
                        }

                        int rowCount = 0;

                        rowCount = chartBase.dtDataSource.Rows.Count;

                        DataTable dtDataDisplay = new DataTable();
                        dtDataDisplay.Columns.Add(CommonChart.COLUMN_NAME_SEQ_INDEX);
                        dtDataDisplay.Columns.Add(Definition.CHART_COLUMN.PREVIEWUPPERLIMIT);
                        dtDataDisplay.Columns.Add(Definition.CHART_COLUMN.PREVIEWLOWERLIMIT);
                        dtDataDisplay.Columns.Add("PREVIEWSPECUPPERLIMIT");
                        dtDataDisplay.Columns.Add("PREVIEWSPECLOWERLIMIT");

                        for (int i = 0; i < rowCount; i++)
                        {
                            if (i == 0 || i == rowCount - 1)
                            {
                                DataRow dr = dtDataDisplay.NewRow();
                                dr[CommonChart.COLUMN_NAME_SEQ_INDEX] = chartBase.dtDataSource.Rows[i][CommonChart.COLUMN_NAME_SEQ_INDEX];
                                dr[Definition.CHART_COLUMN.PREVIEWUPPERLIMIT] = 0;
                                dr[Definition.CHART_COLUMN.PREVIEWLOWERLIMIT] = 0;
                                dr["PREVIEWSPECUPPERLIMIT"] = 0;
                                dr["PREVIEWSPECLOWERLIMIT"] = 0;
                                dtDataDisplay.Rows.Add(dr);
                            }
                        }

                        SeriesInfo siUpperLimit = new SeriesInfo(typeof(ExtremeBFastLine), Definition.CHART_COLUMN.PREVIEWUPPERLIMIT,
                                                     dtDataDisplay, CommonChart.COLUMN_NAME_SEQ_INDEX, Definition.CHART_COLUMN.PREVIEWUPPERLIMIT);
                        SeriesInfo siLowerLimit = new SeriesInfo(typeof(ExtremeBFastLine), Definition.CHART_COLUMN.PREVIEWLOWERLIMIT,
                                                                 dtDataDisplay, CommonChart.COLUMN_NAME_SEQ_INDEX, Definition.CHART_COLUMN.PREVIEWLOWERLIMIT);
                        SeriesInfo siSpecUpperLimit = new SeriesInfo(typeof(ExtremeBFastLine), "PREVIEWSPECUPPERLIMIT",
                                                     dtDataDisplay, CommonChart.COLUMN_NAME_SEQ_INDEX, "PREVIEWSPECUPPERLIMIT");
                        SeriesInfo siSpecLowerLimit = new SeriesInfo(typeof(ExtremeBFastLine), "PREVIEWSPECLOWERLIMIT",
                                                                 dtDataDisplay, CommonChart.COLUMN_NAME_SEQ_INDEX, "PREVIEWSPECLOWERLIMIT");

                        ChartUtility util = new ChartUtility();
                        siUpperLimit.ShowLegend = false;
                        siLowerLimit.ShowLegend = false;
                        siUpperLimit.SeriesColor = util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.SPECPREVIEW);
                        siLowerLimit.SeriesColor = util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.SPECPREVIEW);
                        siSpecUpperLimit.ShowLegend = false;
                        siSpecLowerLimit.ShowLegend = false;
                        siSpecUpperLimit.SeriesColor = util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.COUNT);
                        siSpecLowerLimit.SeriesColor = util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.COUNT);

                        Series su = chartBase.SPCChart.AddSeries(siUpperLimit);
                        su.Visible = false;
                        ((ExtremeBFastLine)su).LinePen.Width = 2;
                        ((ExtremeBFastLine)su).Pointer.Visible = false;

                        Series sl = chartBase.SPCChart.AddSeries(siLowerLimit);
                        sl.Visible = false;
                        ((ExtremeBFastLine)sl).LinePen.Width = 2;
                        ((ExtremeBFastLine)sl).Pointer.Visible = false;

                        Series ssu = chartBase.SPCChart.AddSeries(siSpecUpperLimit);
                        ssu.Visible = false;
                        ((ExtremeBFastLine)ssu).LinePen.Width = 2;
                        ((ExtremeBFastLine)ssu).Pointer.Visible = false;

                        Series ssl = chartBase.SPCChart.AddSeries(siSpecLowerLimit);
                        ssl.Visible = false;
                        ((ExtremeBFastLine)ssl).LinePen.Width = 2;
                        ((ExtremeBFastLine)ssl).Pointer.Visible = false;

                        chartBase.SPCChart.Chart.Axes.Bottom.Labels.Style = Steema.TeeChart.AxisLabelStyle.Text;

                        if (!chartBase.SPCChart.Chart.Axes.Left.Labels.ValueFormat.Contains("E"))
                        {
                            chartBase.SPCChart.Chart.Axes.Left.Labels.ValueFormat = "#,##0.###";
                        }
                    }

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
                else
                {
                    chartCalcBase = new DefaultCalcChart(_dataManager);
                    chartCalcBase.ClearChart();
                    chartCalcBase.Title = strValue;
                    chartCalcBase.Name = strKey;
                    chartCalcBase.Pagekey = Definition.PAGE_KEY_SPC_CONTROL_CHART_UC;
                    chartCalcBase.Itemkey = Definition.CHART_BUTTON.CHART_DEFAULT;
                    chartCalcBase.SPCChartTitlePanel.Name = strKey;
                    chartCalcBase.SPCChartTitlePanel.MaxResizable = false;
                    chartCalcBase.URL = this.URL;
                    chartCalcBase.Dock = System.Windows.Forms.DockStyle.Fill;

                    chartCalcBase.ContextMenu = ctChart;
                    this.bsprChartData.ContextMenu = ctSpread;
                    chartCalcBase.ParentControl = this.pnlChart;
                    chartCalcBase.StartDateTime = ChartVariable.dateTimeStart;
                    chartCalcBase.EndDateTime = ChartVariable.dateTimeEnd;
                    chartCalcBase.SettingXBarInfo(strKey, Definition.CHART_COLUMN.TIME, ChartVariable.lstRawColumn, mllstChartSeriesVisibleType);

                    bool result = false;

                    if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                    {
                        chartCalcBase.PageName = this.GetType().FullName;
                        chartCalcBase.dsFilter = _dsFilter;
                        chartCalcBase.dsContextData = _dsCustomContext;
                    }
                    if (bchkSampling.Checked)
                    {
                        result = chartCalcBase.DrawSPCChart(true, int.Parse(btxtSamplePeriod.Text), int.Parse(btxtSampleCnt.Text));
                    }
                    else
                    {
                        result = chartCalcBase.DrawSPCChart();
                    }

                    if (result)
                    {
                        _cursorTool = new Steema.TeeChart.Tools.CursorTool();
                        _cursorTool.Active = true;
                        _cursorTool.Style = Steema.TeeChart.Tools.CursorToolStyles.Both;
                        _cursorTool.Pen.Style = System.Drawing.Drawing2D.DashStyle.Dot;
                        _cursorTool.Pen.Color = Color.Gray;
                        _cursorTool.FollowMouse = true;
                        chartCalcBase.SPCChart.Chart.Tools.Add(_cursorTool);

                        chartCalcBase.SPCChart.Chart.MouseLeave += new EventHandler(Chart_MouseLeave);
                        chartCalcBase.SPCChart.ClickSeries += new Steema.TeeChart.TChart.SeriesEventHandler(SPCChart_ClickSeries);

                        this.pnlChart.Controls.Add(chartCalcBase);

                        if (chartCalcBase.IsWaferColumn)
                        {
                            DataTable dt = chartCalcBase.dtDataSource.Copy();
                            if (dt.Columns.Contains(Definition.CHART_COLUMN.TIME2))
                            {
                                dt.Columns.Remove(Definition.CHART_COLUMN.TIME2);
                            }
                            if (dt.Columns.Contains("TIME"))
                            {
                                dt.Columns.Remove("TIME");
                            }
                            if (dt.Columns.Contains(CommonChart.COLUMN_NAME_SEQ_INDEX))
                            {
                                dt.Columns.Remove(CommonChart.COLUMN_NAME_SEQ_INDEX);
                            }

                            this.bsprChartData.DataSet = dt;
                        }
                        else
                        {
                            this.bsprChartData.DataSet = CommonPageUtilUsingThread.ExcelExport(_dataManager.RawDataTable, ChartVariable.lstRawColumn);
                            this.bsprChartData.ChangeDateToDateTimeFormat(Definition.DATETIME_FORMAT_MS, false);
                        }

                        //Column Size 조절
                        for (int cIdx = 0; cIdx < this.bsprChartData.ActiveSheet.Columns.Count; cIdx++)
                        {
                            //this.bsprChartData.ActiveSheet.ColumnHeader.Cells[0, cIdx].Text = ((DataSet)this.bsprChartData.DataSource).Tables[0].Columns[cIdx].ToString();

                            if (((DataSet)this.bsprChartData.DataSet).Tables[0].Columns[cIdx].ToString() == Definition.CHART_COLUMN.TIME)
                            {
                                //this.bsprChartData.ActiveSheet.Columns[cIdx].Width = this.bsprChartData.ActiveSheet.Columns[cIdx].GetPreferredWidth();
                                this.bsprChartData.ActiveSheet.Columns[cIdx].Width = this.bsprChartData.ActiveSheet.GetPreferredColumnWidth(cIdx, PreferredSizeColumnOptions.IncludeAll) + 5;
                            }
                        }

                        //TODO: Data Restriction Column 설정

                        int rowCount = 0;

                        rowCount = chartCalcBase.dtDataSource.Rows.Count;

                        DataTable dtDataDisplay = new DataTable();
                        dtDataDisplay.Columns.Add(CommonChart.COLUMN_NAME_SEQ_INDEX);
                        dtDataDisplay.Columns.Add(Definition.CHART_COLUMN.PREVIEWUPPERLIMIT);
                        dtDataDisplay.Columns.Add(Definition.CHART_COLUMN.PREVIEWLOWERLIMIT);
                        dtDataDisplay.Columns.Add("PREVIEWSPECUPPERLIMIT");
                        dtDataDisplay.Columns.Add("PREVIEWSPECLOWERLIMIT");

                        for (int i = 0; i < rowCount; i++)
                        {
                            if (i == 0 || i == rowCount - 1)
                            {
                                DataRow dr = dtDataDisplay.NewRow();
                                dr[CommonChart.COLUMN_NAME_SEQ_INDEX] = chartCalcBase.dtDataSource.Rows[i][CommonChart.COLUMN_NAME_SEQ_INDEX];
                                dr[Definition.CHART_COLUMN.PREVIEWUPPERLIMIT] = 0;
                                dr[Definition.CHART_COLUMN.PREVIEWLOWERLIMIT] = 0;
                                dr["PREVIEWSPECUPPERLIMIT"] = 0;
                                dr["PREVIEWSPECLOWERLIMIT"] = 0;
                                dtDataDisplay.Rows.Add(dr);
                            }
                        }

                        SeriesInfo siUpperLimit = new SeriesInfo(typeof(ExtremeBFastLine), Definition.CHART_COLUMN.PREVIEWUPPERLIMIT,
                                                     dtDataDisplay, CommonChart.COLUMN_NAME_SEQ_INDEX, Definition.CHART_COLUMN.PREVIEWUPPERLIMIT);
                        SeriesInfo siLowerLimit = new SeriesInfo(typeof(ExtremeBFastLine), Definition.CHART_COLUMN.PREVIEWLOWERLIMIT,
                                                                 dtDataDisplay, CommonChart.COLUMN_NAME_SEQ_INDEX, Definition.CHART_COLUMN.PREVIEWLOWERLIMIT);
                        SeriesInfo siSpecUpperLimit = new SeriesInfo(typeof(ExtremeBFastLine), "PREVIEWSPECUPPERLIMIT",
                                                     dtDataDisplay, CommonChart.COLUMN_NAME_SEQ_INDEX, "PREVIEWSPECUPPERLIMIT");
                        SeriesInfo siSpecLowerLimit = new SeriesInfo(typeof(ExtremeBFastLine), "PREVIEWSPECLOWERLIMIT",
                                                                 dtDataDisplay, CommonChart.COLUMN_NAME_SEQ_INDEX, "PREVIEWSPECLOWERLIMIT");

                        ChartUtility util = new ChartUtility();
                        siUpperLimit.ShowLegend = false;
                        siLowerLimit.ShowLegend = false;
                        siUpperLimit.SeriesColor = util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.SPECPREVIEW);
                        siLowerLimit.SeriesColor = util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.SPECPREVIEW);
                        siSpecUpperLimit.ShowLegend = false;
                        siSpecLowerLimit.ShowLegend = false;
                        siSpecUpperLimit.SeriesColor = util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.COUNT);
                        siSpecLowerLimit.SeriesColor = util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.COUNT);

                        Series su = chartCalcBase.SPCChart.AddSeries(siUpperLimit);
                        su.Visible = false;
                        ((ExtremeBFastLine)su).LinePen.Width = 2;
                        ((ExtremeBFastLine)su).Pointer.Visible = false;

                        Series sl = chartCalcBase.SPCChart.AddSeries(siLowerLimit);
                        sl.Visible = false;
                        ((ExtremeBFastLine)sl).LinePen.Width = 2;
                        ((ExtremeBFastLine)sl).Pointer.Visible = false;

                        Series ssu = chartCalcBase.SPCChart.AddSeries(siSpecUpperLimit);
                        ssu.Visible = false;
                        ((ExtremeBFastLine)ssu).LinePen.Width = 2;
                        ((ExtremeBFastLine)ssu).Pointer.Visible = false;

                        Series ssl = chartCalcBase.SPCChart.AddSeries(siSpecLowerLimit);
                        ssl.Visible = false;
                        ((ExtremeBFastLine)ssl).LinePen.Width = 2;
                        ((ExtremeBFastLine)ssl).Pointer.Visible = false;

                        chartCalcBase.SPCChart.Chart.Axes.Bottom.Labels.Style = Steema.TeeChart.AxisLabelStyle.Text;

                        if (!chartCalcBase.SPCChart.Chart.Axes.Left.Labels.ValueFormat.Contains("E"))
                        {
                            chartCalcBase.SPCChart.Chart.Axes.Left.Labels.ValueFormat = "#,##0.###";
                        }
                    }

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }

                //Spec 정보가 포함된 Column은 안보이도록 처리
                if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                {
                    DataSet dsTemp = this.bsprChartData.DataSet as DataSet;
                    DataTable dtTemp = dsTemp.Tables[0].Copy();

                    foreach (DataColumn dc in dsTemp.Tables[0].Columns)
                    {
                        if (dc.ColumnName.ToUpper().Contains(Definition.CHART_COLUMN.UCL) || dc.ColumnName.ToUpper().Contains(Definition.CHART_COLUMN.LCL) ||
                            dc.ColumnName.ToUpper().Contains(Definition.CHART_COLUMN.USL) || dc.ColumnName.ToUpper().Contains(Definition.CHART_COLUMN.LSL) ||
                            dc.ColumnName.ToUpper().Contains(Definition.CHART_COLUMN.MIN) || dc.ColumnName.ToUpper().Contains(Definition.CHART_COLUMN.MAX) ||
                            dc.ColumnName.ToUpper().Contains(Definition.CHART_COLUMN.TARGET) || dc.ColumnName.ToUpper().Contains(Definition.CHART_COLUMN.OCAP_LIST))
                        {
                            dtTemp.Columns.Remove(dc.ColumnName);
                        }
                    }

                    this.bsprChartData.ClearHead();
                    this.bsprChartData.AddHeadComplete();
                    this.bsprChartData.DataSet = dtTemp;
                    this.bsprChartData.ChangeDateToDateTimeFormat(Definition.DATETIME_FORMAT_MS, false);

                    //SPC-1694, bug fix in spread filter
                    //for (int cIdx = 0; cIdx < this.bsprChartData.ActiveSheet.Columns.Count; cIdx++)
                    //{
                    //    this.bsprChartData.ActiveSheet.ColumnHeader.Cells[0, cIdx].Text = ((DataSet)this.bsprChartData.DataSource).Tables[0].Columns[cIdx].ToString();
                    //}
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }
        #endregion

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

        protected void ChartMenuClick(System.Object sender, System.EventArgs e)
        {
            MenuItem menuItem = (MenuItem)sender;

            try
            {
                if (this.bsprChartData.ActiveSheet.Rows.Count <= 0)
                    return;

                bool isPointMarking = false;
                if ((this.chartCalcBase != null && this.chartCalcBase.IsPointMarking)
                    || (this.chartBase != null && this.chartBase.IsPointMarking))
                {
                    isPointMarking = true;
                }
                if (this.iValueIndex < 0 && isPointMarking == false)
                    return;


                if (menuItem.Text == "Set Outlier")
                {
                    if (this.chartCalcBase != null && this.chartCalcBase.IsPointMarking)
                    {
                        SetOutlier(this.chartCalcBase.GetSelectedShape());
                    }
                    else if (this.chartBase != null && this.chartBase.IsPointMarking)
                    {
                        SetOutlier(this.chartBase.GetSelectedShape());
                    }
                    else
                    {
                        SetOutlier(iValueIndex, true);
                    }
                }
                else if ((menuItem.Text == "UnSet Outlier"))
                {
                    if (this.chartCalcBase != null && this.chartCalcBase.IsPointMarking)
                    {
                        UnsetOutlier(this.chartCalcBase.GetSelectedShape());
                    }
                    else if (this.chartBase != null && this.chartBase.IsPointMarking)
                    {
                        UnsetOutlier(this.chartBase.GetSelectedShape());
                    }
                    else
                    {
                        UnsetOutlier(iValueIndex, true);
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteException(Definition.APPLICATION_NAME, ex.Message, ex);
            }
        }

        protected void SpreadMenuClick(System.Object sender, System.EventArgs e)
        {
            MenuItem menuItem = (MenuItem)sender;

            try
            {
                if (this.bsprChartData.ActiveSheet.RowCount <= 0)
                    return;

                FarPoint.Win.Spread.Model.CellRange range = this.bsprChartData.ActiveSheet.GetSelection(0);
                if (menuItem.Text == "Set Outlier")
                {
                    if (range.RowCount == -1)
                    {
                        for (int i = 0; i < bsprChartData.ActiveSheet.RowCount; i++)
                        {
                            SetOutlier(i, true);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < range.RowCount; i++)
                        {
                            SetOutlier(range.Row + i, true);
                        }
                    }
                }
                else if (menuItem.Text == "UnSet Outlier")
                {
                    if (range.RowCount == -1)
                    {
                        for (int i = 0; i < bsprChartData.ActiveSheet.RowCount; i++)
                        {
                            UnsetOutlier(i, true);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < range.RowCount; i++)
                        {
                            UnsetOutlier(range.Row + i, true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }


        #region ::: User Defined Method.

        private void ConfigListDataBinding(bool main)
        {
            try
            {
                _llstSearchCondition.Clear();
                _llstSearchCondition.Add(Definition.VARIABLE_USE_COMMA, _bUseComma);

                EESProgressBar.ShowProgress(this, MSGHandler.GetMessage(Definition.LOADING_DATA), true);

                AsyncCallHandler ach = new AsyncCallHandler(EESProgressBar.AsyncCallManager);
                object objDataSet = null;

                //SPC-750 Calculate Spec/Control Limit
                if (main)
                {
                    _llstSearchCondition.Add(Definition.DynamicCondition_Condition_key.LINE_RAWID, this._sLineRawid);
                    _llstSearchCondition.Add(Definition.DynamicCondition_Condition_key.AREA_RAWID, this._sAreaRawid);
                    _llstSearchCondition.Add(Definition.DynamicCondition_Condition_key.EQP_MODEL, this._sEQPModel);
                    _llstSearchCondition.Add(Definition.DynamicCondition_Condition_key.MODEL_RAWID, this._sSPCModelRawid);

                    objDataSet = ach.SendWait(_wsSPC, "GetSPCCalcModelData", new object[] { _llstSearchCondition.GetSerialData() });
                }
                else
                {
                    _llstSearchCondition.Add(Definition.DynamicCondition_Condition_key.MODEL_RAWID, this.bsprData.ActiveSheet.Cells[0, 1].Value);

                    objDataSet = ach.SendWait(_wsSPC, "GetSPCCalcModelDataSave", new object[] { _llstSearchCondition.GetSerialData() });
                }

                EESProgressBar.CloseProgress(this);
                if (objDataSet != null)
                {
                    _dsSPCModeData = (DataSet)objDataSet;
                }
                else
                {
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));
                    return;
                }

                if (!DSUtil.CheckRowCount(_dsSPCModeData, TABLE.MODEL_MST_SPC))
                {
                    //this.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));
                    return;
                }

                EESProgressBar.ShowProgress(this, MSGHandler.GetMessage("PROCESS_LOADING_PAGE_DATA"), false);


                DataTable dtMaster = _dsSPCModeData.Tables[TABLE.MODEL_MST_SPC];
                DataTable dtConfig = _dsSPCModeData.Tables[TABLE.MODEL_CONFIG_MST_SPC];
                DataTable dtContext = _dsSPCModeData.Tables[TABLE.MODEL_CONTEXT_MST_SPC];

                //#01. SPC Model Chart List를 위한 Datatable 생성
                DataTable dtSPCModelChartList = new DataTable();
                int colIndex = 0;
                dtSPCModelChartList.Columns.Add(COLUMN.SELECT, typeof(Boolean));
                _iSelectColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add("_MODIFY", typeof(Boolean));
                _iModifyColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.RAWID);
                _iRawidColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.SPC_MODEL_NAME);
                _iSpcModelNameColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.PARAM_ALIAS);
                _iParamAliasColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.MAIN_YN);
                _iMainYnColIndex = colIndex++;

                if (!main)
                {
                    foreach (DataRow drContext in dtContext.Rows)
                    {
                        dtSPCModelChartList.Columns.Add(drContext[COLUMN.CONTEXT_KEY].ToString());
                        colIndex++;
                    }
                }
                else
                {

                    //CONTEXT COLUMN 생성
                    DataRow[] drConfigs = dtConfig.Select(COLUMN.MAIN_YN + " = 'Y'", COLUMN.RAWID);

                    if (drConfigs != null && drConfigs.Length > 0)
                    {
                        DataRow[] drMainContexts = dtContext.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, drConfigs[0][COLUMN.RAWID]), COLUMN.KEY_ORDER);

                        foreach (DataRow drMainContext in drMainContexts)
                        {
                            dtSPCModelChartList.Columns.Add(drMainContext["CONTEXT_KEY"].ToString());
                            colIndex++;
                        }
                    }
                }

                if (!(this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC"))
                {
                    dtSPCModelChartList.Columns.Add(COLUMN.INTERLOCK_YN);
                    _iInterlockYnColIndex = colIndex++;
                    dtSPCModelChartList.Columns.Add(COLUMN.ACTIVATION_YN);
                    _iActivationYnColIndex = colIndex++;
                    dtSPCModelChartList.Columns.Add(COLUMN.UPPER_SPEC);
                    _iUpperSpecColIndex = colIndex++;
                    dtSPCModelChartList.Columns.Add(COLUMN.LOWER_SPEC);
                    _iLowerSpecColIndex = colIndex++;
                    dtSPCModelChartList.Columns.Add(COLUMN.TARGET);
                    _iTargetColIndex = colIndex++;
                    dtSPCModelChartList.Columns.Add(COLUMN.UPPER_CONTROL);
                    _iUpperControlColIndex = colIndex++;
                    dtSPCModelChartList.Columns.Add(COLUMN.LOWER_CONTROL);
                    _iLowerControlColIndex = colIndex++;
                    dtSPCModelChartList.Columns.Add(COLUMN.RAW_UCL);
                    _iRawUclColIndex = colIndex++;
                    dtSPCModelChartList.Columns.Add(COLUMN.RAW_LCL);
                    _iRawLclColIndex = colIndex++;
                    dtSPCModelChartList.Columns.Add(COLUMN.STD_UCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.STD_LCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.RANGE_UCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.RANGE_LCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.EWMA_MEAN_UCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.EWMA_MEAN_LCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.EWMA_RANGE_UCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.EWMA_RANGE_LCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.EWMA_STD_UCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.EWMA_STD_LCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.MA_UCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.MA_LCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.MS_UCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.MS_LCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.MR_UCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.MR_LCL);
                    dtSPCModelChartList.Columns.Add(COLUMN.UPPER_TECHNICAL_LIMIT);
                    dtSPCModelChartList.Columns.Add(COLUMN.LOWER_TECHNICAL_LIMIT);
                }

                dtSPCModelChartList.Columns.Add(COLUMN.CREATE_BY);
                dtSPCModelChartList.Columns.Add(COLUMN.CREATE_DTTS);
                dtSPCModelChartList.Columns.Add(COLUMN.LAST_UPDATE_BY);
                dtSPCModelChartList.Columns.Add(COLUMN.LAST_UPDATE_DTTS);

                //SPC-1523, kblee, restricted data 정보 가져오기 (화면에 보여질 애들 가져오기)
                _arrAcceptedEQPId = new ArrayList();
                _arrAcceptedModuleName = new ArrayList();
                _arrAcceptedModuleId = new ArrayList();
                _arrAcceptedAlias = new ArrayList();
                bool isRestrictExist = false;

                if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                {
                    _dsCustomContext = _wsSPC.GetContextTypeData();

                    LinkedList llParam = new LinkedList();
                    llParam.Add("USER_RAWID", this.sessionData.UserRawID);
                    llParam.Add("LOCATION_RAWID", _sLineRawid);
                    llParam.Add("AREA_RAWID", _sAreaRawid);
                    llParam.Add("EQP_MODEL", _sEQPModel);
                    byte[] baParam = llParam.GetSerialData();
                    _dsFilter = _wsSPC.GetRestrictionFilter(baParam);

                    if (_dsFilter.Tables[0].Rows.Count > 0)
                    {
                        isRestrictExist = true;
                    }

                    //_dsFilter의 Table[1] 이후가 전부 module 정보 담은 table.
                    for (int i = 1; i < _dsFilter.Tables.Count; i++)
                    {
                        DataTable dtModule = _dsFilter.Tables[i];

                        if (dtModule.Rows.Count <= 0)
                        {
                            continue;
                        }

                        foreach (DataRow drModule in dtModule.Rows)
                        {
                            if (!_arrAcceptedEQPId.Contains(drModule[Definition.COL_EQP_ID].ToString()))
                            {
                                _arrAcceptedEQPId.Add(drModule[Definition.COL_EQP_ID].ToString());
                            }
                            if (!_arrAcceptedModuleName.Contains(drModule[Definition.CONDITION_KEY_MODULE_NAME].ToString()))
                            {
                                _arrAcceptedModuleName.Add(drModule[Definition.CONDITION_KEY_MODULE_NAME].ToString());
                            }
                            if (!_arrAcceptedAlias.Contains(drModule[Definition.CONDITION_KEY_ALIAS].ToString()))
                            {
                                _arrAcceptedAlias.Add(drModule[Definition.CONDITION_KEY_ALIAS].ToString());
                            }

                            //Module ID는 어차피 다 달라서 중복성 체크 안 해도 됨
                            _arrAcceptedModuleId.Add(drModule[Definition.CONDITION_KEY_MODULE_ID].ToString());
                        }
                    }

                    for (int i = 1; i < _dsFilter.Tables.Count; i++)
                    {
                        _dsFilter.Tables[i].Clear();
                        _dsFilter.Tables.RemoveAt(i);
                    }
                }

                //#02. CONFIG MST에 생성된 CONTEXT COLUMN에 Data 입력
                foreach (DataRow drConfig in dtConfig.Rows)
                {
                    DataRow drChartList = dtSPCModelChartList.NewRow();

                    drChartList[COLUMN.RAWID] = drConfig[COLUMN.RAWID].ToString();
                    drChartList[COLUMN.PARAM_ALIAS] = drConfig[COLUMN.PARAM_ALIAS].ToString();
                    drChartList[COLUMN.MAIN_YN] = drConfig[COLUMN.MAIN_YN].ToString();

                    DataRow[] drMaster = dtMaster.Select(string.Format("{0} = '{1}'", COLUMN.RAWID, drConfig[COLUMN.MODEL_RAWID]));
                    drChartList[COLUMN.SPC_MODEL_NAME] = drMaster[0][COLUMN.SPC_MODEL_NAME].ToString();

                    DataRow[] drContexts = dtContext.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, drConfig[COLUMN.RAWID]));

                    bool isAcceptedRow = false;

                    foreach (DataRow drContext in drContexts)
                    {
                        //2009-11-27 bskwon 추가 : Sub Model 상속 구조가 아닌경우 예외처리
                        drChartList[drContext[COLUMN.CONTEXT_KEY].ToString()] = drContext[COLUMN.CONTEXT_VALUE].ToString();

                        //SPC-1523, kblee, 제한되지 않은 데이터만 spread에 보여주기
                        if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC" && isRestrictExist)
                        {
                            string contextValue = drContext[COLUMN.CONTEXT_VALUE].ToString();

                            if (!drContext[COLUMN.CONTEXT_KEY].Equals(Definition.COL_EQP_ID) &&
                                !drContext[COLUMN.CONTEXT_KEY].Equals(Definition.COL_MODULE_NAME) &&
                                !drContext[COLUMN.CONTEXT_KEY].Equals(Definition.COL_MODULE_ID) &&
                                !drContext[COLUMN.CONTEXT_KEY].Equals(Definition.CONDITION_KEY_ALIAS))
                            {
                                isAcceptedRow = true;
                            }
                            else if (drContext[COLUMN.CONTEXT_KEY].Equals(Definition.COL_EQP_ID) && _arrAcceptedEQPId.Contains(contextValue) ||
                                drContext[COLUMN.CONTEXT_KEY].Equals(Definition.COL_MODULE_NAME) && _arrAcceptedModuleName.Contains(contextValue) ||
                                drContext[COLUMN.CONTEXT_KEY].Equals(Definition.COL_MODULE_ID) && _arrAcceptedModuleId.Contains(contextValue) ||
                                drContext[COLUMN.CONTEXT_KEY].Equals(Definition.CONDITION_KEY_ALIAS) && _arrAcceptedAlias.Contains(contextValue))
                            {
                                isAcceptedRow = true;
                            }
                            else
                            {
                                isAcceptedRow = false;
                                break;
                            }
                        }
                    }

                    if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC" && isRestrictExist && !isAcceptedRow)
                    {
                        continue;
                    }

                    //MODEL 정보                
                    if (!(this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC"))
                    {
                        drChartList[COLUMN.UPPER_SPEC] = drConfig[COLUMN.UPPER_SPEC].ToString();
                        drChartList[COLUMN.LOWER_SPEC] = drConfig[COLUMN.LOWER_SPEC].ToString();
                        drChartList[COLUMN.TARGET] = drConfig[COLUMN.TARGET].ToString();
                        drChartList[COLUMN.UPPER_CONTROL] = drConfig[COLUMN.UPPER_CONTROL].ToString();
                        drChartList[COLUMN.LOWER_CONTROL] = drConfig[COLUMN.LOWER_CONTROL].ToString();
                        drChartList[COLUMN.RAW_UCL] = drConfig[COLUMN.RAW_UCL].ToString();
                        drChartList[COLUMN.RAW_LCL] = drConfig[COLUMN.RAW_LCL].ToString();
                        drChartList[COLUMN.STD_UCL] = drConfig[COLUMN.STD_UCL].ToString();
                        drChartList[COLUMN.STD_LCL] = drConfig[COLUMN.STD_LCL].ToString();
                        drChartList[COLUMN.RANGE_UCL] = drConfig[COLUMN.RANGE_UCL].ToString();
                        drChartList[COLUMN.RANGE_LCL] = drConfig[COLUMN.RANGE_LCL].ToString();
                        drChartList[COLUMN.EWMA_MEAN_UCL] = drConfig[COLUMN.EWMA_M_UCL].ToString();
                        drChartList[COLUMN.EWMA_MEAN_LCL] = drConfig[COLUMN.EWMA_M_LCL].ToString();
                        drChartList[COLUMN.EWMA_RANGE_UCL] = drConfig[COLUMN.EWMA_R_UCL].ToString();
                        drChartList[COLUMN.EWMA_RANGE_LCL] = drConfig[COLUMN.EWMA_R_LCL].ToString();
                        drChartList[COLUMN.EWMA_STD_UCL] = drConfig[COLUMN.EWMA_S_UCL].ToString();
                        drChartList[COLUMN.EWMA_STD_LCL] = drConfig[COLUMN.EWMA_S_LCL].ToString();
                        drChartList[COLUMN.MA_UCL] = drConfig[COLUMN.MA_UCL].ToString();
                        drChartList[COLUMN.MA_LCL] = drConfig[COLUMN.MA_LCL].ToString();
                        drChartList[COLUMN.MS_UCL] = drConfig[COLUMN.MS_UCL].ToString();
                        drChartList[COLUMN.MS_LCL] = drConfig[COLUMN.MS_LCL].ToString();
                        drChartList[COLUMN.MR_UCL] = drConfig[COLUMN.MR_UCL].ToString();
                        drChartList[COLUMN.MR_LCL] = drConfig[COLUMN.MR_LCL].ToString();
                        drChartList[COLUMN.UPPER_TECHNICAL_LIMIT] = drConfig[COLUMN.UPPER_TECHNICAL_LIMIT].ToString();
                        drChartList[COLUMN.LOWER_TECHNICAL_LIMIT] = drConfig[COLUMN.LOWER_TECHNICAL_LIMIT].ToString();
                        drChartList[COLUMN.INTERLOCK_YN] = _ComUtil.NVL(drConfig[COLUMN.INTERLOCK_YN], "N", true) == "Y" ? true : false;
                        drChartList[COLUMN.ACTIVATION_YN] = _ComUtil.NVL(drConfig[COLUMN.ACTIVATION_YN], "N", true) == "Y" ? true : false;
                    }

                    drChartList[COLUMN.CREATE_BY] = drConfig[COLUMN.CREATE_BY].ToString();
                    drChartList[COLUMN.CREATE_DTTS] = drConfig[COLUMN.CREATE_DTTS] == DBNull.Value ? null : DateTime.Parse(drConfig[COLUMN.CREATE_DTTS].ToString()).ToString(Definition.DATETIME_FORMAT_MS).ToString();
                    drChartList[COLUMN.LAST_UPDATE_BY] = drConfig[COLUMN.LAST_UPDATE_BY].ToString();
                    drChartList[COLUMN.LAST_UPDATE_DTTS] = drConfig[COLUMN.LAST_UPDATE_DTTS] == DBNull.Value ? null : DateTime.Parse(drConfig[COLUMN.LAST_UPDATE_DTTS].ToString()).ToString(Definition.DATETIME_FORMAT_MS).ToString();

                    dtSPCModelChartList.Rows.Add(drChartList);

                    //SPC-929, KBLEE, START
                    _sParamTypeCD = drConfig[COLUMN.PARAM_TYPE_CD].ToString();
                    _sParamAlias = drConfig[COLUMN.PARAM_ALIAS].ToString();
                }

                //다 쓴 ArrayList들의 Item 제거
                if (_arrAcceptedEQPId.Count > 0)
                {
                    _arrAcceptedEQPId.Clear();
                }
                if (_arrAcceptedModuleName.Count > 0)
                {
                    _arrAcceptedModuleName.Clear();
                }
                if (_arrAcceptedModuleId.Count > 0)
                {
                    _arrAcceptedModuleId.Clear();
                }
                if (_arrAcceptedAlias.Count > 0)
                {
                    _arrAcceptedAlias.Clear();
                }

                dtSPCModelChartList.AcceptChanges();

                this.bsprData.ClearHead();
                this.bsprData.Locked = true;
                this.bsprData.UseEdit = true;
                this.bsprData.IsCellCopy = true;
                this.bsprData.AutoGenerateColumns = false;
                this.bsprData.DataAutoHeadings = false;
                for (int i = 0; i < dtSPCModelChartList.Columns.Count; i++)
                {
                    string sColumn = dtSPCModelChartList.Columns[i].ColumnName.ToString();

                    if (i == _iSelectColIndex)
                    {
                        string headerName = MSGHandler.GetVariable("SPC_V_SELECT");
                        this.bsprData.AddHead(i, headerName, "SEL", 100, 20, null, null, null, ColumnAttribute.Null,
                                              ColumnType.CheckBox, null, null, null, false, true);
                    }
                    else if (i == _iRawidColIndex)
                    {
                        this.bsprData.AddHead(i, sColumn, sColumn, 100, -1, null, null, null, ColumnAttribute.Key,
                                              ColumnType.Null, null, null, null, false, false);
                    }
                    else if (i == _iModifyColIndex)
                    {
                        string headerName = MSGHandler.GetVariable("SPC_V_MODIFY");
                        this.bsprData.AddHead(i, headerName, sColumn, 100, 20, null, null, null, ColumnAttribute.ReadOnly,
                                              ColumnType.Modify, null, null, null, false, true);
                    }
                    else if (sColumn == COLUMN.INTERLOCK_YN || sColumn == COLUMN.ACTIVATION_YN)
                    {
                        this.bsprData.AddHead(i, sColumn, sColumn, 100, 20, null, null, null, ColumnAttribute.Null,
                                              ColumnType.CheckBox, null, null, null, false, true);
                    }
                    else if (sColumn == COLUMN.UPPER_CONTROL)
                    {
                        string headerName = MSGHandler.GetVariable("SPC_MEAN_UCL");
                        this.bsprData.AddHead(i, headerName, sColumn, 100, -1, null, null, null, ColumnAttribute.ReadOnly,
                                              ColumnType.Null, null, null, null, false, true);
                    }
                    else if (sColumn == COLUMN.LOWER_CONTROL)
                    {
                        string headerName = MSGHandler.GetVariable("SPC_MEAN_LCL");
                        this.bsprData.AddHead(i, headerName, sColumn, 100, -1, null, null, null, ColumnAttribute.ReadOnly,
                                              ColumnType.Null, null, null, null, false, true);
                    }
                    else if (i == _iUpperSpecColIndex || i == _iLowerSpecColIndex || i == _iTargetColIndex
                            || i == _iRawUclColIndex || i == _iRawLclColIndex)
                    {
                        this.bsprData.AddHead(i, sColumn, sColumn, 100, -1, null, null, null, ColumnAttribute.Null,
                                              ColumnType.Null, null, null, null, false, true);
                    }
                    else
                    {
                        this.bsprData.AddHead(i, sColumn, sColumn, 100, -1, null, null, null, ColumnAttribute.ReadOnly,
                                          ColumnType.Null, null, null, null, false, true);
                    }
                }
                this.bsprData.AddHeadComplete();

                this.bsprData.ActiveSheet.Columns[_iSelectColIndex].Locked = false;
                this.bsprData.ActiveSheet.Columns[_iRawidColIndex].Visible = false;
                this.bsprData.ActiveSheet.Columns[_iInterlockYnColIndex].Locked = false;
                this.bsprData.ActiveSheet.Columns[_iActivationYnColIndex].Locked = false;
                this.bsprData.ActiveSheet.Columns[_iUpperSpecColIndex].Locked = false;
                this.bsprData.ActiveSheet.Columns[_iLowerSpecColIndex].Locked = false;
                this.bsprData.ActiveSheet.Columns[_iTargetColIndex].Locked = false;
                this.bsprData.ActiveSheet.Columns[_iRawUclColIndex].Locked = false;
                this.bsprData.ActiveSheet.Columns[_iRawLclColIndex].Locked = false;

                this._dtTableOriginal = dtSPCModelChartList.Copy();

                this.bsprData.DataSet = dtSPCModelChartList;

                for (int i = 0; i < dtSPCModelChartList.Rows.Count; i++)
                {
                    this.bsprData.ActiveSheet.Cells[i, _iSelectColIndex].Locked = false;
                    this.bsprData.ActiveSheet.Cells[i, _iInterlockYnColIndex].Locked = false;
                    this.bsprData.ActiveSheet.Cells[i, _iActivationYnColIndex].Locked = false;
                    this.bsprData.ActiveSheet.Cells[i, _iUpperSpecColIndex].Locked = false;
                    this.bsprData.ActiveSheet.Cells[i, _iLowerSpecColIndex].Locked = false;
                    this.bsprData.ActiveSheet.Cells[i, _iTargetColIndex].Locked = false;
                    this.bsprData.ActiveSheet.Cells[i, _iRawUclColIndex].Locked = false;
                    this.bsprData.ActiveSheet.Cells[i, _iRawLclColIndex].Locked = false;
                }

                //FarPoint.Win.Spread.CellType.TextCellType tc = new FarPoint.Win.Spread.CellType.TextCellType();
                //tc.MaxLength = 1024;

                //Column Size 조절
                float preferredColumnWidth = 0;

                for (int cIdx = 0; cIdx < this.bsprData.ActiveSheet.Columns.Count; cIdx++)
                {
                    if (!bsprData.ActiveSheet.Columns[cIdx].Visible)
                    {
                        continue;
                    }

                    //this.bsprData.ActiveSheet.Columns[cIdx].Width = this.bsprData.ActiveSheet.Columns[cIdx].GetPreferredWidth();

                    preferredColumnWidth = this.bsprData.ActiveSheet.GetPreferredColumnWidth(cIdx, PreferredSizeColumnOptions.IncludeAll) + 5;

                    if (preferredColumnWidth > 150)
                    {
                        this.bsprData.ActiveSheet.Columns[cIdx].Width = 150;
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Columns[cIdx].Width = preferredColumnWidth;
                    }

                    //if (this.bsprData.ActiveSheet.Columns[cIdx].CellType is FarPoint.Win.Spread.CellType.TextCellType)
                    //{
                    //    ((FarPoint.Win.Spread.CellType.TextCellType)this.bsprData.ActiveSheet.Columns[cIdx].CellType).MaxLength = 1024;
                    //}
                }

                this.bcboChartType_SelectedIndexChanged(this.bcboChartType, new EventArgs());

                DataTable dtCalculationSided = _dsSPCModeData.Tables[TABLE.MODEL_AUTOCALC_MST_SPC];

                this._htCalcInfo = new Hashtable();

                foreach (DataRow row in dtCalculationSided.Rows) {
                    DataRow[] dr = dtConfig.Select("RAWID=" + row[COLUMN.MODEL_CONFIG_RAWID]);

                    if (dr != null && dr.Length > 0) {
                        this._htCalcInfo.Add(row[COLUMN.MODEL_CONFIG_RAWID].ToString(), getCalcInfoByChart(row, dr[0]));
                    }
                }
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

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
            }
        }

        private void ConfigListDataBindingPopup()
        {
            try
            {
                this.MsgShow(COMMON_MSG.Query_Data);

                _llstSearchCondition.Clear();
                _llstSearchCondition.Add(Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID, this._sModelConfigRawID);
                _llstSearchCondition.Add(Definition.VARIABLE_USE_COMMA, _bUseComma);

                _dsSPCModeData = _wsSPC.GetSPCCalcModelDataPopup(_llstSearchCondition.GetSerialData());
                this.bArrangePanel9.Visible = false;
                if (!DSUtil.CheckRowCount(_dsSPCModeData, TABLE.MODEL_MST_SPC))
                {
                    this.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));
                    return;
                }

                DataTable dtMaster = _dsSPCModeData.Tables[TABLE.MODEL_MST_SPC];
                DataTable dtConfig = _dsSPCModeData.Tables[TABLE.MODEL_CONFIG_MST_SPC];
                DataTable dtContext = _dsSPCModeData.Tables[TABLE.MODEL_CONTEXT_MST_SPC];

                //#01. SPC Model Chart List를 위한 Datatable 생성
                DataTable dtSPCModelChartList = new DataTable();
                int colIndex = 0;
                dtSPCModelChartList.Columns.Add(COLUMN.SELECT, typeof(Boolean));
                _iSelectColIndex = colIndex++;
                //dtSPCModelChartList.Columns.Add("_MODIFY", typeof(Boolean));
                //_iModifyColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.RAWID);
                _iRawidColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.SPC_MODEL_NAME);
                _iSpcModelNameColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.PARAM_ALIAS);
                _iParamAliasColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.MAIN_YN);
                _iMainYnColIndex = colIndex++;
                foreach (DataRow drContext in dtContext.Rows)
                {
                    dtSPCModelChartList.Columns.Add(drContext[COLUMN.CONTEXT_KEY].ToString());
                    colIndex++;
                }

                dtSPCModelChartList.Columns.Add(COLUMN.INTERLOCK_YN);
                _iInterlockYnColIndex = colIndex++;
                //dtSPCModelChartList.Columns.Add(COLUMN.ACTIVATION_YN);
                //_iActivationYnColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.UPPER_SPEC);
                _iUpperSpecColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.LOWER_SPEC);
                _iLowerSpecColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.TARGET);
                _iTargetColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.RAW_UCL);
                _iRawUclColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.RAW_LCL);
                _iRawLclColIndex = colIndex++;
                dtSPCModelChartList.Columns.Add(COLUMN.CREATE_BY);
                dtSPCModelChartList.Columns.Add(COLUMN.CREATE_DTTS);

                //#02. CONFIG MST에 생성된 CONTEXT COLUMN에 Data 입력
                foreach (DataRow drConfig in dtConfig.Rows)
                {
                    DataRow drChartList = dtSPCModelChartList.NewRow();

                    drChartList[COLUMN.RAWID] = drConfig[COLUMN.RAWID].ToString();
                    drChartList[COLUMN.PARAM_ALIAS] = drConfig[COLUMN.PARAM_ALIAS].ToString();
                    drChartList[COLUMN.MAIN_YN] = drConfig[COLUMN.MAIN_YN].ToString();

                    DataRow[] drMaster = dtMaster.Select(string.Format("{0} = '{1}'", COLUMN.RAWID, drConfig[COLUMN.MODEL_RAWID]));
                    drChartList[COLUMN.SPC_MODEL_NAME] = drMaster[0][COLUMN.SPC_MODEL_NAME].ToString();

                    DataRow[] drContexts = dtContext.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_CONFIG_RAWID, drConfig[COLUMN.RAWID]));

                    foreach (DataRow drContext in drContexts)
                    {
                        //2009-11-27 bskwon 추가 : Sub Model 상속 구조가 아닌경우 예외처리
                        drChartList[drContext[COLUMN.CONTEXT_KEY].ToString()] = drContext[COLUMN.CONTEXT_VALUE].ToString();
                    }

                    //MODEL 정보                
                    drChartList[COLUMN.UPPER_SPEC] = drConfig[COLUMN.UPPER_SPEC].ToString();
                    drChartList[COLUMN.LOWER_SPEC] = drConfig[COLUMN.LOWER_SPEC].ToString();
                    drChartList[COLUMN.TARGET] = drConfig[COLUMN.TARGET].ToString();
                    drChartList[COLUMN.RAW_UCL] = drConfig[COLUMN.RAW_UCL].ToString();
                    drChartList[COLUMN.RAW_LCL] = drConfig[COLUMN.RAW_LCL].ToString();
                    drChartList[COLUMN.INTERLOCK_YN] = _ComUtil.NVL(drConfig[COLUMN.INTERLOCK_YN], "N", true);

                    drChartList[COLUMN.CREATE_BY] = drConfig[COLUMN.CREATE_BY].ToString();
                    drChartList[COLUMN.CREATE_DTTS] = drConfig[COLUMN.CREATE_DTTS] == DBNull.Value ? null : DateTime.Parse(drConfig[COLUMN.CREATE_DTTS].ToString()).ToString(Definition.DATETIME_FORMAT_MS).ToString();

                    dtSPCModelChartList.Rows.Add(drChartList);

                    //SPC-929, KBLEE, START
                    _sParamTypeCD = drConfig[COLUMN.PARAM_TYPE_CD].ToString();
                    _sParamAlias = drConfig[COLUMN.PARAM_ALIAS].ToString();
                    //SPC-929, KBLEE, END
                }

                dtSPCModelChartList.AcceptChanges();

                this.bsprData.ClearHead();
                this.bsprData.AutoGenerateColumns = true;
                this.bsprData.DataAutoHeadings = true;

                this.bsprData.DataSet = dtSPCModelChartList;
                this._dtTableOriginal = dtSPCModelChartList.Copy();

                this.bsprData.Locked = true;
                this.bsprData.ActiveSheet.Columns[_iSelectColIndex].Locked = false;
                this.bsprData.ActiveSheet.Columns[_iRawidColIndex].Visible = false;
                //this.bsprData.ActiveSheet.Columns[_iModifyColIndex].Visible = false;
                //this.bsprData.ActiveSheet.Columns[_iInterlockYnColIndex].Locked = false;
                //this.bsprData.ActiveSheet.Columns[_iActivationYnColIndex].Visible = false;
                //this.bsprData.ActiveSheet.Columns[_iUpperSpecColIndex].Locked = false;
                //this.bsprData.ActiveSheet.Columns[_iLowerSpecColIndex].Locked = false;
                //this.bsprData.ActiveSheet.Columns[_iTargetColIndex].Locked = false;
                //this.bsprData.ActiveSheet.Columns[_iRawUclColIndex].Locked = false;
                //this.bsprData.ActiveSheet.Columns[_iRawLclColIndex].Locked = false;

                //FarPoint.Win.Spread.CellType.TextCellType tc = new FarPoint.Win.Spread.CellType.TextCellType();
                //tc.MaxLength = 1024;

                //Column Size 조절
                float preferredColumnWidth = 0;

                for (int cIdx = 0; cIdx < this.bsprData.ActiveSheet.Columns.Count; cIdx++)
                {
                    //this.bsprData.ActiveSheet.ColumnHeader.Cells[0, cIdx].Text = dtSPCModelChartList.Columns[cIdx].ToString();
                    //this.bsprData.ActiveSheet.Columns[cIdx].Width = this.bsprData.ActiveSheet.Columns[cIdx].GetPreferredWidth();

                    preferredColumnWidth = this.bsprData.ActiveSheet.GetPreferredColumnWidth(cIdx, PreferredSizeColumnOptions.IncludeAll) + 5;

                    if (preferredColumnWidth > 150)
                    {
                        this.bsprData.ActiveSheet.Columns[cIdx].Width = 150;
                    }
                    else
                    {
                        this.bsprData.ActiveSheet.Columns[cIdx].Width = preferredColumnWidth;
                    }

                    if (this.bsprData.ActiveSheet.Columns[cIdx].CellType is FarPoint.Win.Spread.CellType.TextCellType)
                    {
                        ((FarPoint.Win.Spread.CellType.TextCellType)this.bsprData.ActiveSheet.Columns[cIdx].CellType).MaxLength = 1024;
                    }
                }

                if (this.bsprData.ActiveSheet.Rows.Count > 0)
                {
                    this.bsprData.ActiveSheet.Cells[0, 0].Value = true;
                }

                DataTable dtCalculationSided = _dsSPCModeData.Tables[TABLE.MODEL_AUTOCALC_MST_SPC];

                this._htCalcInfo = new Hashtable();

                foreach (DataRow row in dtCalculationSided.Rows)
                {
                    DataRow[] dr = dtConfig.Select("RAWID=" + row[COLUMN.MODEL_CONFIG_RAWID]);
                    if (dr != null && dr.Length > 0)
                    {
                        this._htCalcInfo.Add(row[COLUMN.MODEL_CONFIG_RAWID].ToString(), getCalcInfoByChart(row, dr[0]));
                    }
                }
            }
            catch (Exception ex)
            {
                this.MsgClose();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                this.MsgClose();
            }
        }

        /// <summary>
        /// SPC-1842 Read Only Template still able to modify Control Limit from Manual Calc
        /// 저장권한여부를 체크한다.
        /// </summary>
        private void CheckUserAuth()
        {
            bool hasSavingAuth = UserAuthorityHandler.IsAvailableProperty(
                this.ApplicationName,
                true,
                this.FunctionName,
                this.sessionData.UserId,
                Definition.ButtonKey.SAVE_MENUALCALC,
                this._sSite,
                this._sFab,
                this._sLine,
                this._sArea);

            this.bbtnSave.Enabled = hasSavingAuth;
            this.bbtnSave.FlatStyle = hasSavingAuth ? FlatStyle.Popup : FlatStyle.System;
        }

        #endregion

        /// <summary>
        /// Check if a series is a data series
        /// </summary>
        /// <param name="title">Title of series</param>
        /// <returns></returns>
        private bool IsDataSeriesOfCurrentChartType(string title)
        {
            if (chartBase != null)
            {
                if (title == "RAW")
                {
                    return true;
                }
                return false;
            }
            else if (chartCalcBase != null)
            {
                if ((this._sChartType == Definition.CHART_TYPE.MSD && title == Definition.BLOB_FIELD_NAME.MSD)
                    || (this._sChartType == Definition.CHART_TYPE.XBAR && title == Definition.CHART_COLUMN.AVG)
                    || (this._sChartType == Definition.CHART_TYPE.STDDEV && title == Definition.CHART_COLUMN.STDDEV)
                    || (this._sChartType == Definition.CHART_TYPE.RANGE && title == Definition.CHART_COLUMN.RANGE)
                    || (this._sChartType == Definition.CHART_TYPE.EWMA_MEAN && title == Definition.CHART_COLUMN.AVG)
                    || (this._sChartType == Definition.CHART_TYPE.EWMA_RANGE && title == Definition.CHART_COLUMN.RANGE)
                    || (this._sChartType == Definition.CHART_TYPE.EWMA_STDDEV && title == Definition.CHART_COLUMN.STDDEV)
                    || (this._sChartType == Definition.CHART_TYPE.MA && title == Definition.CHART_COLUMN.MA)
                    || (this._sChartType == Definition.CHART_TYPE.MSD && title == Definition.CHART_COLUMN.MSD)
                    || (this._sChartType == Definition.CHART_TYPE.MR && title == Definition.CHART_COLUMN.MR))
                {
                    return true;
                }
                return false;
            }

            return false;
        }

        /// <summary>
        /// Set outlier a point
        /// </summary>
        /// <param name="rowIndex">Row index of bsprChartData or Series</param>
        /// <returns>if set, returns true, if already be set, returns false</returns>
        private bool SetOutlier(int rowIndex, bool isApplySpread)
        {
            SeriesCollection seriesCollection = GetSeriesCollection();
            if (seriesCollection == null)
            {
                Exception ex = new Exception("seriesCollection is null");
                LogHandler.LogWriteException(Definition.APPLICATION_NAME, ex.Message, ex);
                throw ex;
            }

            DataTable dtDataSource = null;
            if (chartBase != null)
                dtDataSource = chartBase.dtDataSource;
            else if (chartCalcBase != null)
                dtDataSource = _dataManager.RawDataTableOriginal;
            else
            {
                Exception ex = new Exception("Can not assign dtDataSource");
                LogHandler.LogWriteException(Definition.APPLICATION_NAME, ex.Message, ex);
                throw ex;
            }

            //SPC-929, KBLEE, START
            if (bchkSummaryData.Checked)
            {
                dtDataSource = _dataManager.RawDataTable;
            }
            //SPC-929, KBLEE, END

            bool result = false;
            foreach (Series s in seriesCollection)
            {
                if (!IsDataSeriesOfCurrentChartType(s.Title))
                    continue;

                s[rowIndex].Color = Color.Red;

                if (isApplySpread)
                {
                    this.bsprChartData.ActiveSheet.Rows[rowIndex].BackColor = Color.LightGreen;

                    string sOutlier = GetStringForSavingOutlier(dtDataSource, rowIndex);
                    if (!arrOutlierList.Contains(sOutlier))
                    {
                        arrOutlierList.Add(sOutlier);
                        result = true;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Set outlier points in the shape
        /// </summary>
        /// <param name="shape">shape containing to be set outlier points</param>
        /// <returns>if set, returns true, if already be set, returns false</returns>
        private bool SetOutlier(Steema.TeeChart.Styles.Shape shape)
        {
            List<Series> series = GetAllSeriesOfChart();
            if (series == null) return false;

            if (shape.X0 > shape.X1)
            {
                double temp = shape.X1;
                shape.X1 = shape.X0;
                shape.X0 = temp;
            }
            if (shape.Y1 > shape.Y0)
            {
                double temp = shape.Y0;
                shape.Y0 = shape.Y1;
                shape.Y1 = temp;
            }

            bool result = false;
            foreach (Series s in series)
            {
                if (IsDataSeriesOfCurrentChartType(s.Title))
                {
                    DataTable dtSource = ((DataSet)s.DataSource).Tables[0];
                    DataRow[] dtRows = dtSource.Select(string.Format("X > {0} and X < {1} and Y > {2} and Y < {3}", shape.X0, shape.X1, shape.Y1, shape.Y0));
                    for (int i = 0; i < dtRows.Length; i++)
                    {
                        SetOutlier(int.Parse(dtRows[i]["X"].ToString()), true);
                    }
                    result = true;
                }
            }

            return result;
        }

        private List<Series> GetAllSeriesOfChart()
        {
            if (this.chartCalcBase != null)
            {
                return this.chartCalcBase.SPCChart.GetAllSeries();
            }
            else if (this.chartBase != null)
            {
                return this.chartBase.SPCChart.GetAllSeries();
            }
            else
                return null;
        }

        /// <summary>
        /// Unset outlier a point
        /// </summary>
        /// <param name="rowIndex">Row index of bsprChartData or Series</param>
        private void UnsetOutlier(int rowIndex, bool isApplySpread)
        {
            SeriesCollection seriesCollection = GetSeriesCollection();
            if (seriesCollection == null)
                return;

            DataTable dtDataSource = null;
            if (chartBase != null)
                dtDataSource = chartBase.dtDataSource;
            else if (chartCalcBase != null)
                dtDataSource = _dataManager.RawDataTableOriginal;
            else
                return;

            foreach (Series s in seriesCollection)
            {
                if (!IsDataSeriesOfCurrentChartType(s.Title))
                    continue;

                //SPC-930, KBLEE, START
                if (_isUseRuleSimulation)
                {
                    bool isViolatedData = false;

                    for (int j = 0; j < _alViolatedDataList.Count; j++)
                    {
                        if (rowIndex == Int32.Parse(_alViolatedDataList[j].ToString()))
                        {
                            isViolatedData = true;
                            break;
                        }
                    }

                    if (isViolatedData)
                    {
                        s[rowIndex].Color = Color.Yellow;
                    }
                    else
                    {
                        s[rowIndex].Color = Color.Black;
                    }
                }
                else
                {
                    s[rowIndex].Color = Color.Black;
                }
                //SPC-930, KBLEE, END                

                if (isApplySpread)
                {
                    this.bsprChartData.ActiveSheet.Rows[rowIndex].ResetBackColor();

                    string sOutlier = GetStringForSavingOutlier(dtDataSource, rowIndex);
                    if (arrOutlierList.Contains(sOutlier))
                    {
                        arrOutlierList.Remove(sOutlier);
                    }
                }
            }
        }

        // <summary>
        /// Unset outlier points in the shape
        /// </summary>
        /// <param name="shape">shape containing to be unset outlier points</param>
        /// <returns>if unset, returns true, if already be unset, returns false</returns>
        private bool UnsetOutlier(Steema.TeeChart.Styles.Shape shape)
        {
            List<Series> series = GetAllSeriesOfChart();
            if (series == null) return false;

            if (shape.X0 > shape.X1)
            {
                double temp = shape.X1;
                shape.X1 = shape.X0;
                shape.X0 = temp;
            }
            if (shape.Y1 > shape.Y0)
            {
                double temp = shape.Y0;
                shape.Y0 = shape.Y1;
                shape.Y1 = temp;
            }

            bool result = false;
            foreach (Series s in series)
            {
                if (IsDataSeriesOfCurrentChartType(s.Title))
                {
                    DataTable dtSource = ((DataSet)s.DataSource).Tables[0];
                    DataRow[] dtRows = dtSource.Select(string.Format("X > {0} and X < {1} and Y > {2} and Y < {3}", shape.X0, shape.X1, shape.Y1, shape.Y0));
                    for (int i = 0; i < dtRows.Length; i++)
                    {
                        UnsetOutlier(int.Parse(dtRows[i]["X"].ToString()), true);
                    }
                    result = true;
                }
            }

            return result;
        }

        /// <summary>
        /// Check the row is outlier
        /// </summary>
        /// <param name="rowIndex">index of row</param>
        /// <returns>if it is outlier it returns true, if not false</returns>
        private bool IsOutlier(int rowIndex)
        {
            SeriesCollection seriesCollection = GetSeriesCollection();
            if (seriesCollection == null)
                throw new Exception();

            DataTable dtDataSource = null;
            if (chartBase != null)
                dtDataSource = chartBase.dtDataSource;
            else if (chartCalcBase != null)
                dtDataSource = _dataManager.RawDataTableOriginal;
            else
                throw new Exception();

            foreach (Series s in seriesCollection)
            {
                if (!IsDataSeriesOfCurrentChartType(s.Title))
                    continue;

                string sOutlier = GetStringForSavingOutlier(dtDataSource, rowIndex);
                if (arrOutlierList.Contains(sOutlier))
                {
                    return true;
                }
                return false;
            }

            throw new Exception();
        }

        /// <summary>
        /// Get string value for saving outlier to outlier list
        /// </summary>
        /// <param name="dt">DataTable having lot ID and substarate ID</param>
        /// <param name="rowIndex">Target row index to make string</param>
        /// <returns>return string value for saving outlier</returns>
        private string GetStringForSavingOutlier(DataTable dt, int rowIndex)
        {
            string sLOTID = "";
            string sSubstrateID = "";

            if (dt.Columns.Contains(Definition.CHART_COLUMN.LOT_ID))
                sLOTID = dt.Rows[rowIndex][Definition.CHART_COLUMN.LOT_ID].ToString();

            if (dt.Columns.Contains(Definition.CHART_COLUMN.SUBSTRATE_ID))
                sSubstrateID = dt.Rows[rowIndex][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();

            return sLOTID + "^" + sSubstrateID;
        }

        private SeriesCollection GetSeriesCollection()
        {
            if (chartBase != null)
            {
                return chartBase.SPCChart.Chart.Series;
            }
            else if (chartCalcBase != null)
            {
                return chartCalcBase.SPCChart.Chart.Series;
            }
            else
                return null;
        }

        public void bsprData_ButtonClicked(object sender, FarPoint.Win.Spread.EditorNotifyEventArgs e)
        {
            if (e.Column != _iSelectColIndex)
                return;

            if ((bool)this.bsprData.GetCellValue(e.Row, _iSelectColIndex) == true)
            {
                for (int i = 0; i < this.bsprData.ActiveSheet.RowCount; i++)
                {
                    if (e.Row == i)
                    {
                        if (e.Column != _iSelectColIndex)
                            this.bsprData.ActiveSheet.Cells[i, _iSelectColIndex].Value = 1;

                        int.TryParse(this.bsprData.GetCellText(e.Row, _iRawidColIndex), out _selectedRawID);
                        continue;
                    }
                    this.bsprData.ActiveSheet.Cells[i, _iSelectColIndex].Value = 0;
                }
            }
        }

        public void bbtnSearch_Click(object sender, EventArgs e)
        {
            this.InitializeBTextBox();
            this._dataManager = new SourceDataManager();

            if (bsprData.ActiveSheet.RowCount <= 0) return;

            int iRowIndex = -1;

            ArrayList alCheckRowIndex = this.bsprData.GetCheckedList(0);

            if (alCheckRowIndex.Count == 0)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_ROW", null, null);

                return;
            }
            else if (alCheckRowIndex.Count > 1)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_SINGLE_ITEM", null, null);
                return;
            }
            else
            {
                iRowIndex = (int)alCheckRowIndex[0];
            }

            //SPC-929, KBLEE, START
            if (bchkSummaryData.Checked == true)
            {
                if (!_isSummaryOptionSetting || !_selectedRawID.Equals(_prevSumOptionClickedRawID))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SET_SUMMARY_DATA_OPTION", null, null);
                    return;
                }
            }
            //SPC-929, KBLEE, END

            if (bchkSampling.Checked)
            {
                if (string.IsNullOrEmpty(btxtSampleCnt.Text) ||
                    string.IsNullOrEmpty(btxtSamplePeriod.Text) ||
                    (bcboChartType.Text == "RAW" && string.IsNullOrEmpty(btxtWSampleCnt.Text)))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_SAMPLE_CONDITION", null, null);
                    return;
                }

                //spc-1188 by stella : period, sample count의 Max값 먼저 체크후 0 체크.
                if (Convert.ToDouble(btxtSamplePeriod.Text) > 100)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_SAMPLE_PERIOD", null, null);
                    return;
                }

                if (Convert.ToDouble(btxtSampleCnt.Text) > 10000 || (bcboChartType.Text == "RAW" && Convert.ToDouble(btxtWSampleCnt.Text) > 10000))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_CNT", null, null);
                    return;
                }

                if (int.Parse(btxtSampleCnt.Text) == 0 ||
                    int.Parse(btxtSamplePeriod.Text) == 0 ||
                    (bcboChartType.Text == "RAW" && int.Parse(btxtWSampleCnt.Text) == 0))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_CONDITION", null, null);
                    return;
                }

            }

            if (this.bDtStart.Value > this.bDtEnd.Value)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CHECK_PERIOD", null, null);
                return;
            }

            this.mChartVariable = new ChartInterface();
            this.mStartTime = CommonPageUtil.CalcStartDate(this.bDtStart.Value.ToString(Definition.DATETIME_FORMAT));
            this.mEndTime = CommonPageUtil.CalcEndDate(this.bDtEnd.Value.ToString(Definition.DATETIME_FORMAT));
            this.mChartVariable.MODEL_CONFIG_RAWID = this.bsprData.ActiveSheet.Cells[iRowIndex, _iRawidColIndex].Text;
            this.mChartVariable.MAIN_YN = this.bsprData.ActiveSheet.Cells[iRowIndex, _iMainYnColIndex].Text;

            LinkedList llstGetParamAlias = new LinkedList();
            llstGetParamAlias.Add(Definition.CONDITION_KEY_EQP_MODULE_ID, llstTraceCondition["MODULE_ID"]);
            llstGetParamAlias.Add(Definition.CONDITION_KEY_EQP_DCP_ID, llstTraceCondition["DCP_ID"]);
            llstGetParamAlias.Add(Definition.CONDITION_KEY_SUM_PARAM_ALIAS, _sParamAlias);
            string strParamAlias = this._wsSPC.GetParamAlias(llstGetParamAlias.GetSerialData());
            this.mChartVariable.PARAM_ALIAS = strParamAlias;

            //SPC-3223
            DataTable dt;
            if (this.bsprData.DataSet is DataSet)
            {
                dt = ((DataSet)this.bsprData.DataSet).Tables[0];
            }
            else
            {
                dt = (DataTable)this.bsprData.DataSet;
            }
            List<string> Cols = dt.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToList();
            int idxUsl = Cols.IndexOf("UPPER_SPEC");
            if (idxUsl > -1) this._sUSL = (string)dt.Rows[iRowIndex][idxUsl];
            int idxLsl = Cols.IndexOf("LOWER_SPEC");
            if (idxLsl > -1) this._sLSL = (string)dt.Rows[iRowIndex][idxLsl];
            int idxTarget = Cols.IndexOf("TARGET");
            if (idxTarget > -1) this._sTarget = (string)dt.Rows[iRowIndex][idxTarget];

            this.bsprChartData.ClearHead();
            this.bsprChartData.AddHeadComplete();
            this.bsprChartData.UseSpreadEdit = false;
            this.bsprChartData.AutoGenerateColumns = true;
            this.bsprChartData.DataAutoHeadings = true;
            this.bsprChartData.UseAutoSort = false;

            this.blbRuleResult.Text = ""; //SPC-930, KBLEE

            //SPC-930, KBLEE, START
            string chartType = "";

            if (bcboChartType.Text.Equals(Definition.CHART_TYPE.XBAR))
            {
                chartType = Definition.CHART_TYPE_ALIAS.MEAN;
                _sChartValueType = Definition.CHART_COLUMN.MEAN;
            }
            else if (bcboChartType.Text.Equals(Definition.CHART_TYPE.STDDEV))
            {
                chartType = Definition.CHART_TYPE_ALIAS.STD;
                _sChartValueType = Definition.CHART_COLUMN.STDDEV;
            }
            else if (bcboChartType.Text.Equals(Definition.CHART_TYPE.EWMA_MEAN))
            {
                chartType = Definition.CHART_TYPE_ALIAS.EWMA;
                _sChartValueType = Definition.CHART_COLUMN.EWMAMEAN;
            }
            else if (bcboChartType.Text.Equals(Definition.CHART_TYPE.MSD))
            {
                chartType = Definition.CHART_TYPE_ALIAS.MSTD;
                _sChartValueType = Definition.CHART_COLUMN.MSD;
            }
            else
            {
                chartType = bcboChartType.Text;

                if (bcboChartType.Text.Equals(Definition.CHART_TYPE.EWMA_RANGE))
                {
                    _sChartValueType = Definition.CHART_COLUMN.EWMARANGE;
                }
                else if (bcboChartType.Text.Equals(Definition.CHART_TYPE.EWMA_STDDEV))
                {
                    _sChartValueType = Definition.CHART_COLUMN.EWMASTDDEV;
                }
                else
                {
                    _sChartValueType = chartType;
                }
            }

            LinkedList llparam = new LinkedList();
            llparam.Add(Definition.CHART_TYPE_STRING, chartType);
            byte[] bParam = llparam.GetSerialData();
            DataSet dsRule = _wsSPC.GetRuleListByChartType(bParam);
            DataTable dtRule = dsRule.Tables[0];

            bcboRule.Items.Clear();
            bcboRule.Items.Add(Definition.NONE);

            for (int i = 0; i < dtRule.Rows.Count; i++)
            {
                DataRow dr = dtRule.Rows[i];
                string sRuleNo = dr[Definition.SPC_RULE_NO].ToString();
                string sRuleDescription = dr[Definition.DESCRIPTION].ToString();

                //Data Restriction 적용 시에는 Spec 정보 관련 Rule, Technical Limit 관련 Rule(43~46),
                //X-BAR Chart에서 Raw-UCL을 쓰는 Rule(41, 42)은 보이지 않도록 함.
                if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                {
                    if (sRuleNo.Equals("1") || sRuleNo.Equals("2") || sRuleNo.Equals("29") ||
                        sRuleNo.Equals("30") || sRuleNo.Equals("31") || sRuleNo.Equals("35") ||
                        sRuleNo.Equals("36") || sRuleNo.Equals("41") || sRuleNo.Equals("42") ||
                        sRuleNo.Equals("43") || sRuleNo.Equals("44") || sRuleNo.Equals("45") ||
                        sRuleNo.Equals("46"))
                    {
                        continue;
                    }
                }

                bcboRule.Items.Add(sRuleNo + ". " + sRuleDescription);
            }

            if (_selectedRawID == -1) //Modeling에서 Popup 띄우면 _selectedRawID가 -1일 수 있음
            {
                int.TryParse(this.bsprData.GetCellText(0, _iRawidColIndex), out _iRawIdForRuleOption);
            }
            else
            {
                _iRawIdForRuleOption = _selectedRawID;
            }

            _alViolatedDataList.Clear();
            _isUseRuleSimulation = false;
            //SPC-930, KBLEE, END

            this.PROC_DataBinding();
        }

        private void Chart_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                if (chartBase != null)
                {
                    BaseRawChart baseChart = FindSPCChart((Control)sender);
                    Annotation ann;
                    if (baseChart is DefaultRawChart)
                    {
                        for (int i = 0; i < baseChart.SPCChart.Chart.Tools.Count; i++)
                        {
                            if (baseChart.SPCChart.Chart.Tools[i].GetType() == typeof(Annotation))
                            {
                                ann = baseChart.SPCChart.Chart.Tools[i] as Annotation;
                                if (ann.Active)
                                {
                                    ann.Active = false;
                                }
                            }
                        }
                    }
                }
                else if (chartCalcBase != null)
                {
                    BaseCalcChart baseCalcChart = FindSPCCalcChart((Control)sender);
                    Annotation ann;
                    if (baseCalcChart is DefaultCalcChart)
                    {
                        for (int i = 0; i < baseCalcChart.SPCChart.Chart.Tools.Count; i++)
                        {
                            if (baseCalcChart.SPCChart.Chart.Tools[i].GetType() == typeof(Annotation))
                            {
                                ann = baseCalcChart.SPCChart.Chart.Tools[i] as Annotation;
                                if (ann.Active)
                                {
                                    ann.Active = false;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                EESUtil.DebugLog(ex);
            }
        }

        private void SPCChart_ClickSeries(object sender, Series s, int valueIndex, MouseEventArgs e)
        {
            try
            {
                SeriesInfo seriesInfo = ((ChartSeriesGroup)sender).GetSeriesInfo(s);
                if (seriesInfo == null || !seriesInfo.SeriesData.Columns.Contains(CommonChart.COLUMN_NAME_SEQ_INDEX)) return;

                #region ToolTip
                if (chartBase != null)
                {
                    BaseRawChart baseChart = FindSPCChart((Control)sender);
                    if (baseChart is DefaultRawChart)
                    {
                        iValueIndex = valueIndex;

                        string strCol = s.Title;
                        if (strCol == Definition.CHART_COLUMN.USL_LSL)
                            strCol = Definition.CHART_COLUMN.USL;
                        else if (strCol == Definition.CHART_COLUMN.UCL_LCL)
                            strCol = Definition.CHART_COLUMN.UCL;

                        string strValue = seriesInfo.SeriesData.Rows[valueIndex][strCol].ToString();
                        int _iSEQIdx = Convert.ToInt32(seriesInfo.SeriesData.Rows[valueIndex][CommonChart.COLUMN_NAME_SEQ_INDEX].ToString());
                        
                        string toolTips = string.Empty;

                        if (valueIndex == _iSEQIdx)
                            toolTips = CreateToolTipString(strCol, strValue, valueIndex, baseChart.NAME);
                        else
                            toolTips = CreateToolTipString(strCol, strValue, _iSEQIdx, baseChart.NAME);

                        for (int i = 0; i < baseChart.SPCChart.Chart.Tools.Count; i++)
                        {
                            if (baseChart.SPCChart.Chart.Tools[i].GetType() == typeof(Steema.TeeChart.Tools.Annotation))
                            {
                                Annotation ann = (Annotation)baseChart.SPCChart.Chart.Tools[i]; 
                                this.mChartUtil.ShowAnnotate(baseChart.SPCChart.Chart, ann, e.X, e.Y, toolTips);
                                break;
                            }
                        }

                        if (e.Button == MouseButtons.Right)
                        {
                            MenuItem[] menus = new MenuItem[]
                            {
                                new MenuItem("Set Outlier", new EventHandler(ChartMenuClick)),
                                new MenuItem("UnSet Outlier", new EventHandler(ChartMenuClick)),
                                new MenuItem("Link Trace Data", new EventHandler(mi_Click))
                            };
                            baseChart.ContextMenu = new ContextMenu(menus);
                        }
                    }
                }
                else if (chartCalcBase != null)
                {
                    BaseCalcChart baseCalcChart = FindSPCCalcChart((Control)sender);
                    if (baseCalcChart is DefaultCalcChart)
                    {
                        iValueIndex = valueIndex;

                        string strCol = s.Title;
                        if (strCol == Definition.CHART_COLUMN.USL_LSL)
                            strCol = Definition.CHART_COLUMN.USL;
                        else if (strCol == Definition.CHART_COLUMN.UCL_LCL)
                            strCol = Definition.CHART_COLUMN.UCL;

                        string strValue = seriesInfo.SeriesData.Rows[valueIndex][strCol].ToString();
                        int _iSEQIdx = Convert.ToInt32(seriesInfo.SeriesData.Rows[valueIndex][CommonChart.COLUMN_NAME_SEQ_INDEX].ToString());

                        string toolTips = string.Empty;
                        if (valueIndex == _iSEQIdx)
                            toolTips = CreateToolTipString(strCol, strValue, valueIndex, baseCalcChart.NAME);
                        else
                            toolTips = CreateToolTipString(strCol, strValue, _iSEQIdx, baseCalcChart.NAME);

                        for (int i = 0; i < baseCalcChart.SPCChart.Chart.Tools.Count; i++)
                        {
                            if (baseCalcChart.SPCChart.Chart.Tools[i].GetType() == typeof(Steema.TeeChart.Tools.Annotation))
                            {
                                Annotation ann = (Annotation)baseCalcChart.SPCChart.Chart.Tools[i];
                                this.mChartUtil.ShowAnnotate(baseCalcChart.SPCChart.Chart, ann, e.X, e.Y, toolTips);
                                break;
                            }
                        }
                    }

                    if (e.Button == MouseButtons.Right)
                    {
                        MenuItem[] menus = new MenuItem[]
                        {
                            new MenuItem("Set Outlier", new EventHandler(ChartMenuClick)),
                            new MenuItem("UnSet Outlier", new EventHandler(ChartMenuClick)),
                            new MenuItem("Link Trace Data", new EventHandler(mi_Click))
                        };
                        baseCalcChart.ContextMenu = new ContextMenu(menus);
                    }
                }

                #endregion
            }
            catch (Exception ex)
            {
                EESUtil.DebugLog(ex);
            }
        }

        //SPC-929, KBLEE, START
        private void bbtnSummaryOption_Click(object sender, EventArgs e)
        {
            if (bsprData.ActiveSheet.RowCount <= 0)
            {
                return;
            }

            ArrayList alCheckRowIndex = this.bsprData.GetCheckedList(0);
            int iRowIndex = -1;

            if (alCheckRowIndex.Count <= 0)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_ROW", null, null);
                return;
            }
            else
            {
                iRowIndex = (int)alCheckRowIndex[0];
            }

            if (_sEQPModel == null)
            {
                _sEQPModel = "";
            }

            LinkedList llparam = new LinkedList();
            llparam.Add(Definition.CONDITION_KEY_PARAM_ALIAS, _sParamAlias);
            llparam.Add(Definition.CONDITION_KEY_LINE_RAWID, _sLineRawid);
            llparam.Add(Definition.CONDITION_KEY_AREA_RAWID, _sAreaRawid);

            DataSet dsEqpModuleId = null;

            //SPC-1365, Antonio kwak
            if (this._sParamTypeCD == "TRS")
                dsEqpModuleId = _wsSPC.GetEqpModuleInfoByParamAlias(llparam.GetSerialData());
            else if (this._sParamTypeCD == "EVS")
                dsEqpModuleId = _wsSPC.GetEqpModuleEventInfoByParamAlias(llparam.GetSerialData());

            if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
            {
                if (dsEqpModuleId != null && dsEqpModuleId.Tables.Count > 0 && dsEqpModuleId.Tables[0].Rows.Count > 0)
                {
                    string sFilter = this._dataRestriction.GetEQPFilterDataByRaw(this._dsFilter);
                    DataRow[] drEQP = dsEqpModuleId.Tables[0].Select(sFilter);
                    DataTable dtEQP = dsEqpModuleId.Tables[0].Clone();

                    foreach (DataRow row in drEQP)
                    {
                        dtEQP.ImportRow(row);
                    }

                    DataSet dsTemp = new DataSet();
                    dsTemp.Tables.Add(dtEQP);
                    dsEqpModuleId = dsTemp;
                }
            }

            SummaryDataOptionPopup sdoPopup = new SummaryDataOptionPopup();
            sdoPopup.SSESIONDATA = this.sessionData;
            sdoPopup.PARAMETER = this.bsprData.ActiveSheet.Cells[iRowIndex, _iParamAliasColIndex].Text;
            sdoPopup.EQPMODULEDATA = dsEqpModuleId;
            sdoPopup.FAB = _sFab;
            sdoPopup.LINE = _sLine;
            sdoPopup.AREA = _sArea;
            sdoPopup.EQPMODEL = _sEQPModel;
            sdoPopup.SUMMARYOPTIONRESULT = _dsSummaryOptionResult;

            //SPC-1365, Antonio
            if (this._sParamTypeCD == "TRS") sdoPopup.SParamTypeCD = "TRS";

            if (!_selectedRawID.Equals(_prevSumOptionClickedRawID))
            {
                sdoPopup.ISSELECTEDRAWCHANGE = true;
                _isSummaryOptionSetting = false;
            }

            DataTable dt = ((DataSet)bsprData.DataSet).Tables[0];

            if (dt.Columns.Contains("RECIPE_ID"))
            {
                int columnIndex = dt.Columns.IndexOf("RECIPE_ID");
                sdoPopup.RECIPE = this.bsprData.ActiveSheet.Cells[iRowIndex, columnIndex].Text;
                sdoPopup.ISRECIPEEXIST = true;
            }

            if (_sParamAlias.Contains("STEP"))
            {
                sdoPopup.ISSTEPEXIST = true;
            }

            sdoPopup.InitializePopup();

            if (sdoPopup.ShowDialog() == DialogResult.OK)
            {
                _prevSumOptionClickedRawID = _selectedRawID;
                _isSummaryOptionSetting = true;

                _dsSummaryOptionResult = sdoPopup.SUMMARYOPTIONRESULT;
            }
        }
        //SPC-929, KBLEE, END

        private void PROC_DataBinding()
        {
            DataSet _ds = null;
            CreateChartDataTable _createChartDT = null;
            DataTable mDTChartData = null;
            _sModelConfigRawIDforSave = "";
            _sMainYNforSave = "";

            try
            {
                mDTChartData = new DataTable();
                _createChartDT = new CreateChartDataTable();

                LinkedList lnkChartSearchData = new LinkedList();

                lnkChartSearchData.Clear();

                lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.START_DTTS, this.mStartTime);
                lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.END_DTTS, this.mEndTime);
                lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID, mChartVariable.MODEL_CONFIG_RAWID);

                EESProgressBar.ShowProgress(this, MSGHandler.GetMessage(Definition.LOADING_DATA), true);

                AsyncCallHandler ach = new AsyncCallHandler(EESProgressBar.AsyncCallManager);

                //SPC-929, KBLEE, START
                if (bchkSummaryData.Checked == true)
                {
                    DataRow[] drArraySumOptResult = _dsSummaryOptionResult.Tables[0].Select(null, Definition.COL_EQP_MODULE_ID + " asc");
                    DataSet dsSortedSumOptResult = new DataSet();

                    dsSortedSumOptResult.Merge(drArraySumOptResult);

                    bool isFirstModule = true;
                    string currentEqpModuleId = string.Empty;
                    string previousEqpModuleId = string.Empty;
                    DataSet dsOneModuleSumOptResult = dsSortedSumOptResult.Copy();
                    EqpSummaryTrxDataParse summaryParser = new EqpSummaryTrxDataParse();
                    DataSet dsOneModuleData = new DataSet();
                    DataSet dsTemp = new DataSet();

                    dsOneModuleSumOptResult.Tables[0].Rows.Clear();

                    for (int i = 0; i < dsSortedSumOptResult.Tables[0].Rows.Count; i++)
                    {
                        bool isLastIndex = false;

                        if (i >= dsSortedSumOptResult.Tables[0].Rows.Count - 1)
                        {
                            isLastIndex = true;
                        }

                        DataRow dr = dsSortedSumOptResult.Tables[0].Rows[i];

                        currentEqpModuleId = dr[Definition.COL_EQP_MODULE_ID].ToString();

                        if (i == 0)
                        {
                            previousEqpModuleId = currentEqpModuleId;
                        }

                        if (currentEqpModuleId.Equals(previousEqpModuleId) && !isLastIndex)
                        {
                            dsOneModuleSumOptResult.Tables[0].ImportRow(dr);
                        }
                        else
                        {
                            if (currentEqpModuleId.Equals(previousEqpModuleId) && isLastIndex)
                            {
                                dsOneModuleSumOptResult.Tables[0].ImportRow(dr);
                            }

                            lnkChartSearchData.Clear();

                            lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.START_DTTS, (DateTime.Parse(this.mStartTime)).ToString(Definition.DATETIME_FORMAT));
                            lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.END_DTTS, (DateTime.Parse(this.mEndTime)).ToString(Definition.DATETIME_FORMAT));
                            lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID, mChartVariable.MODEL_CONFIG_RAWID);

                            lnkChartSearchData.Add(Definition.CONDITION_KEY_MODULE_ID, previousEqpModuleId);
                            lnkChartSearchData.Add(Definition.CONDITION_KEY_PARAM_ALIAS, _sParamAlias);

                            if (_sParamTypeCD.ToUpper() == "TRS")
                            {
                                lnkChartSearchData.Add(Definition.CONDITION_KEY_DATA_CATEGORY_CD, Definition.DATA_CATEGORY_CODE.TS);
                                lnkChartSearchData.Add(Definition.CONDITION_KEY_SUM_CATEGORY_CD, Definition.DATA_CATEGORY_CODE.MP);
                            }
                            else
                            {
                                lnkChartSearchData.Add(Definition.CONDITION_KEY_DATA_CATEGORY_CD, Definition.DATA_CATEGORY_CODE.EV);
                                lnkChartSearchData.Add(Definition.CONDITION_KEY_SUM_CATEGORY_CD, Definition.DATA_CATEGORY_CODE.MP);
                            }

                            summaryParser = new EqpSummaryTrxDataParse();
                            summaryParser.ASYNCMANAGER = EESProgressBar.AsyncCallManager;

                            if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                            {
                                summaryParser.DsFilter = _dsFilter;
                                dsOneModuleData = summaryParser.GetSummaryDataSet(lnkChartSearchData, true);
                            }
                            else
                            {
                                dsOneModuleData = summaryParser.GetSummaryDataSet(lnkChartSearchData, false);
                            }

                            if (!DataUtil.IsNullOrEmptyDataSet(dsOneModuleData))
                            {
                                string filter = makeDataTableFilter(dsOneModuleSumOptResult.Tables[0]);
                                DataRow[] drFiltered = dsOneModuleData.Tables[0].Select(filter, "time asc");

                                if (isFirstModule && drFiltered.Length > 0)
                                {
                                    dsTemp.Merge(drFiltered);

                                    isFirstModule = false;
                                }
                                else
                                {
                                    for (int j = 0; j < drFiltered.Length; j++)
                                    {
                                        dsTemp.Tables[0].ImportRow(drFiltered[j]);
                                    }
                                }
                            }

                            dsOneModuleSumOptResult.Tables[0].Rows.Clear();
                            dsOneModuleSumOptResult.Tables[0].ImportRow(dr);

                            if (!currentEqpModuleId.Equals(previousEqpModuleId) && isLastIndex)
                            {
                                lnkChartSearchData.Remove(Definition.CONDITION_KEY_MODULE_ID);
                                lnkChartSearchData.Add(Definition.CONDITION_KEY_MODULE_ID, currentEqpModuleId);

                                summaryParser = new EqpSummaryTrxDataParse();
                                summaryParser.ASYNCMANAGER = EESProgressBar.AsyncCallManager;

                                if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                                {
                                    summaryParser.DsFilter = _dsFilter;
                                    dsOneModuleData = summaryParser.GetSummaryDataSet(lnkChartSearchData, true);
                                }
                                else
                                {
                                    dsOneModuleData = summaryParser.GetSummaryDataSet(lnkChartSearchData, false);
                                }

                                if (!DataUtil.IsNullOrEmptyDataSet(dsOneModuleData))
                                {
                                    string filter = makeDataTableFilter(dsOneModuleSumOptResult.Tables[0]);

                                    DataRow[] drFiltered = dsOneModuleData.Tables[0].Select(filter, "time asc");

                                    if (isFirstModule && drFiltered.Length > 0)
                                    {
                                        dsTemp.Merge(drFiltered);

                                        isFirstModule = false;
                                    }
                                    else
                                    {
                                        for (int j = 0; j < drFiltered.Length; j++)
                                        {
                                            dsTemp.Tables[0].ImportRow(drFiltered[j]);
                                        }
                                    }
                                }
                            }
                        }

                        previousEqpModuleId = currentEqpModuleId;
                    }

                    EESProgressBar.CloseProgress(this);

                    if (dsTemp != null)
                    {
                        _ds = dsTemp;
                    }
                    else
                    {
                        MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));
                        return;
                    }
                }
                else
                {
                    DataTable dt1 = ((DataSet)bsprData.DataSet).Tables[0];
                    lnkChartSearchData.Clear();
                    lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.START_DTTS, this.mStartTime);
                    lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.END_DTTS, this.mEndTime);
                    lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID, mChartVariable.MODEL_CONFIG_RAWID);

                    object objDataSet = _wsSPC.GetSPCControlChartData(lnkChartSearchData.GetSerialData());

                    EESProgressBar.CloseProgress(this);

                    if (objDataSet != null)
                    {
                        _ds = (DataSet)objDataSet;
                    }
                    else
                    {
                        MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));
                        return;
                    }
                }
                //SPC-929, KBLEE, END

                if (DataUtil.IsNullOrEmptyDataSet(_ds))
                {
                    this.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("INFORMATION_NODATA"));
                }
                else
                {
                    EESProgressBar.ShowProgress(this, MSGHandler.GetMessage("PROCESS_LOADING_PAGE_DATA"), false);

                    lnkChartSearchData.Add(Definition.DynamicCondition_Condition_key.CONTEXT_KEY_LIST, "");

                    //SPC-929, KBLEE, START
                    if (bchkSummaryData.Checked == true)
                    {
                        mDTChartData = new DataTable(); //bsprChartData의 Data Source로 활용되는 DataTable.

                        this._slParamColumnIndex = new SortedList();
                        this._slParamColumnIndex = this._Initialization.InitializeColumnHeader(ref bsprChartData, "SPC_SUMMARYDATA_OPTION_POPUP", true, "");

                        foreach (string sColumn in _slParamColumnIndex.Keys)
                        {
                            mDTChartData.Columns.Add(sColumn);
                        }

                        mDTChartData.Columns.Add(Definition.COL_RAW);
                        mDTChartData.Columns.Add(Definition.COL_RAW_TARGET);
                        mDTChartData.Columns.Add(Definition.COL_RAW_UCL);
                        mDTChartData.Columns.Add(Definition.COL_RAW_LCL);
                        mDTChartData.Columns.Add(Definition.COL_RAW_USL);
                        mDTChartData.Columns.Add(Definition.COL_RAW_LSL);
                        mDTChartData.Columns.Add(Definition.CONDITION_KEY_TIME);

                        //UseYN = true인 Context Type들 추가 시작
                        DataSet dsContextType = _wsSPC.GetContextTypeData();
                        DataTable dtContextType = dsContextType.Tables[0];

                        ArrayList alUsedContextType = new ArrayList();

                        for (int i = 0; i < dtContextType.Rows.Count; i++)
                        {
                            DataRow dr = dtContextType.Rows[i];

                            if (dr[Definition.CONDITION_KEY_CODE].ToString().Contains(Definition.RSD))
                            {
                                mDTChartData.Columns.Add(dr[Definition.CONDITION_KEY_NAME].ToString());

                                alUsedContextType.Add(dr[Definition.CONDITION_KEY_NAME].ToString());
                            }
                        }
                        //UseYN = true인 Context Type들 추가 종료

                        int count = _ds.Tables[0].Rows.Count;
                        int iRowIndex = (int)this.bsprData.GetCheckedList(0)[0];

                        string configRawId = bsprData.ActiveSheet.GetText(iRowIndex, _iRawidColIndex);

                        LinkedList llparam = new LinkedList();
                        llparam.Add(Definition.COL_RAW_ID, configRawId);

                        DataSet dsConfigData = _wsSPC.GetConfigInfoByRawId(llparam.GetSerialData());
                        DataTable dtConfigData = dsConfigData.Tables[0];

                        string rawUCL = dtConfigData.Rows[0][Definition.COL_RAW_UCL].ToString();
                        string rawLCL = dtConfigData.Rows[0][Definition.COL_RAW_LCL].ToString();
                        string USL = dtConfigData.Rows[0][Definition.COL_USL].ToString();
                        string LSL = dtConfigData.Rows[0][Definition.COL_LSL].ToString();
                        string target = dtConfigData.Rows[0][Definition.COL_TARGET].ToString();

                        string prevModuleId = string.Empty;
                        string moduleName = string.Empty;

                        for (int i = 0; i < count; i++)
                        {
                            DataRow dr = _ds.Tables[0].Rows[i];
                            DataRow drData = mDTChartData.NewRow();

                            string currModuleId = dr[Definition.COL_MODULE_ID].ToString();

                            if (!currModuleId.Equals(prevModuleId))
                            {
                                LinkedList llp = new LinkedList();
                                llp.Add(Definition.COL_MODULE_ID, currModuleId);

                                DataSet dsModuleName = _wsSPC.GetModuleNameByModuleId(llp.GetSerialData());

                                moduleName = dsModuleName.Tables[0].Rows[0][Definition.COL_MODULE_NAME].ToString();
                            }

                            drData[Definition.CONDITION_KEY_CONTEXT_KEY] = dr[Definition.CONDITION_KEY_CONTEXT_KEY];
                            drData[Definition.COL_LOT_ID] = dr[Definition.COL_LOTID];

                            if (_ds.Tables[0].Columns.Contains(Definition.COL_LOTTYPE))
                            {
                                drData[Definition.COL_LOT_TYPE] = dr[Definition.COL_LOTTYPE];
                            }
                            else
                            {
                                drData[Definition.COL_LOT_TYPE] = "";
                            }

                            drData[Definition.COL_SUBSTRATE_ID] = dr[Definition.COL_SUBSTRATEID];
                            drData[Definition.COL_CASSETTE_SLOT] = dr[Definition.COL_SLOT];
                            drData[Definition.COL_PRODUCT_ID] = dr[Definition.COL_PRODUCT];
                            drData[Definition.COL_OPERATION_ID] = dr[Definition.COL_OPERATION];
                            drData[Definition.COL_RECIPE_ID] = dr[Definition.COL_RECIPE];
                            drData[Definition.COL_STEP_ID] = dr[Definition.COL_STEP];
                            drData[Definition.COL_STATUS_CD] = ""; //dr의 토대가 되는 EQP_SUMMARY_STATUS_PP의 BLOB에는 Status_CD 정보가 없음
                            drData[Definition.COL_EQP_ID] = dr[Definition.COL_EQP_ID];
                            drData[Definition.COL_MODULE_ALIAS] = dr[Definition.COL_MODULE_ALIAS];
                            drData[Definition.COL_MODULE_ID] = dr[Definition.COL_MODULE_ID];

                            drData[Definition.COL_RAW] = dr[Definition.COL_SUM_VALUE];
                            drData[Definition.COL_RAW_UCL] = rawUCL;
                            drData[Definition.COL_RAW_LCL] = rawLCL;
                            drData[Definition.COL_RAW_USL] = USL;
                            drData[Definition.COL_RAW_LSL] = LSL;
                            drData[Definition.COL_RAW_TARGET] = target;
                            drData[Definition.CONDITION_KEY_TIME] = dr[Definition.CONDITION_KEY_TIME];

                            for (int j = 0; j < alUsedContextType.Count; j++)
                            {
                                if (_ds.Tables[0].Columns.Contains(alUsedContextType[j].ToString()))
                                {
                                    drData[alUsedContextType[j].ToString()] = dr[alUsedContextType[j].ToString()];
                                }
                                else
                                {
                                    drData[alUsedContextType[j].ToString()] = "";
                                }
                            }

                            mDTChartData.Rows.Add(drData);

                            prevModuleId = currModuleId;
                        }// count for문
                    }
                    else //no summary data option check
                    {
                        //SPC-1555, kblee, 최초로 dataset만들 때 data restriction 적용
                        if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                        {
                            CommonPageUtil.DSFilter = _dsFilter;

                            //Simulation Page임에도 restriction이 없다면 그냥 검색 수행
                            if (_dsFilter.Tables[0].Rows.Count > 0)
                            {
                                CommonPageUtil.DSContext = _dsCustomContext;
                                mDTChartData = CommonPageUtil.CLOBnBLOBParsingwithRestriction(_ds, lnkChartSearchData, false, _dsFilter);
                            }
                            else
                            {
                                mDTChartData = CommonPageUtil.CLOBnBLOBParsing(_ds, lnkChartSearchData, false);
                            }
                        }
                        else
                        {
                            mDTChartData = CommonPageUtil.CLOBnBLOBParsing(_ds, lnkChartSearchData, false);
                        }
                    }

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    //SPC-929, KBLEE, END

                    if (DataUtil.IsNullOrEmptyDataTable(mDTChartData))
                    {
                        this.MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("INFORMATION_NODATA"));
                    }
                    else
                    {
                        this._sChartType = this.bcboChartType.Text;
                        _sModelConfigRawIDforSave = mChartVariable.MODEL_CONFIG_RAWID;
                        _sMainYNforSave = mChartVariable.MAIN_YN;
                        mDTChartData = DataUtil.DataTableImportRow(mDTChartData.Select(null, Definition.CHART_COLUMN.TIME));
                        mChartVariable.lstDefaultChart.Clear();
                        mChartVariable.complex_yn = Definition.VARIABLE_Y;
                        mChartVariable.CHART_PARENT_MODE = CHART_PARENT_MODE.SPC_CONTROL_CHART;
                        mChartVariable.dateTimeStart = DateTime.Parse(this.mStartTime);
                        mChartVariable.dateTimeEnd = DateTime.Parse(this.mEndTime);
                        _createChartDT.COMPLEX_YN = Definition.VARIABLE_Y;

                        if (this._sChartType == Definition.CHART_TYPE.RAW)
                        {
                            mChartVariable.dtParamData = _createChartDT.GetMakeDataTablePopup(mDTChartData);
                        }
                        else
                        {
                            mChartVariable.dtParamData = _createChartDT.GetMakeDataTable(mDTChartData);
                        }

                        mChartVariable.lstRawColumn = _createChartDT.lstRawColumn;

                        if (mDTChartData != null)
                        {
                            mDTChartData.Dispose();
                        }
                        if (_createChartDT != null)
                        {
                            _createChartDT = null;
                        }

                        Hashtable htCalcInfoByChart = (Hashtable)(this._htCalcInfo[this._sModelConfigRawIDforSave]);

                        string selectedCalculationSided = ((CalcInfoByChart)htCalcInfoByChart[this.bcboChartType.Text]).CalculationSided;
                        this.btxtCalculationSided.Text = selectedCalculationSided;
                        this.bcboSidedOption.Text = selectedCalculationSided;
                    }
                }

                this.InitializeCode();
                this.InitializeChartSeriesVisibleType();
                this.InitializeChart();

                if (arrOutlierList.Count > 0)
                {
                    if (chartBase != null)
                    {
                        Series RawSeries = null;

                        foreach (Series s in chartBase.SPCChart.Chart.Series)
                        {
                            if (s.Title == "RAW")
                            {
                                RawSeries = s;
                            }
                        }

                        if (this.bsprChartData != null && this.bsprChartData.ActiveSheet.RowCount > 0 && RawSeries != null)
                        {
                            for (int i = 0; i < chartBase.dtDataSource.Rows.Count; i++)
                            {
                                string sLOTID = "";
                                string sSubstrateID = "";
                                string sOutlier = "";

                                if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.LOT_ID))
                                    sLOTID = chartBase.dtDataSource.Rows[i][Definition.CHART_COLUMN.LOT_ID].ToString();


                                //SPC-929, KBLEE, START
                                if (bchkSummaryData.Checked)
                                {
                                    sLOTID = _dataManager.RawDataTable.Rows[i][Definition.CHART_COLUMN.LOT_ID].ToString();
                                }
                                //SPC-929, KBLEE, END

                                if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.SUBSTRATE_ID))
                                    sSubstrateID = chartBase.dtDataSource.Rows[i][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();

                                //SPC-929, KBLEE, START
                                if (bchkSummaryData.Checked)
                                {
                                    sSubstrateID = _dataManager.RawDataTable.Rows[i][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();
                                }
                                //SPC-929, KBLEE, END

                                sOutlier = sLOTID + "^" + sSubstrateID;

                                if (arrOutlierList.Contains(sOutlier))
                                {
                                    this.bsprChartData.ActiveSheet.Rows[i].BackColor = Color.LightGreen;
                                    RawSeries[i].Color = Color.Red;
                                }
                            }
                        }
                    }
                    else if (chartCalcBase != null)
                    {
                        Series sSeries = null;
                        foreach (Series s in chartCalcBase.SPCChart.Chart.Series)
                        {
                            if (s.Title != Definition.CHART_COLUMN.UCL && s.Title != Definition.CHART_COLUMN.LCL 
                                && s.Title != Definition.CHART_COLUMN.USL && s.Title != Definition.CHART_COLUMN.LSL 
                                && s.Title != Definition.CHART_COLUMN.TARGET && s.Title != Definition.CHART_COLUMN.MIN 
                                && s.Title != Definition.CHART_COLUMN.MAX && s.Title != Definition.CHART_COLUMN.PREVIEWUPPERLIMIT 
                                && s.Title != Definition.CHART_COLUMN.PREVIEWLOWERLIMIT && s.Title != "PREVIEWSPECUPPERLIMIT"
                                && s.Title != "PREVIEWSPECLOWERLIMIT")
                            {
                                sSeries = s;
                            }
                        }

                        if (this.bsprChartData != null && this.bsprChartData.ActiveSheet.RowCount > 0 && sSeries != null)
                        {
                            for (int i = 0; i < chartCalcBase.dtDataSource.Rows.Count; i++)
                            {
                                string sLOTID = "";
                                string sSubstrateID = "";
                                string sOutlier = "";

                                if (_dataManager.RawDataTableOriginal.Columns.Contains(Definition.CHART_COLUMN.LOT_ID))
                                    sLOTID = _dataManager.RawDataTableOriginal.Rows[i][Definition.CHART_COLUMN.LOT_ID].ToString();

                                if (_dataManager.RawDataTableOriginal.Columns.Contains(Definition.CHART_COLUMN.SUBSTRATE_ID))
                                    sSubstrateID = _dataManager.RawDataTableOriginal.Rows[i][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();

                                sOutlier = sLOTID + "^" + sSubstrateID;

                                if (arrOutlierList.Contains(sOutlier))
                                {
                                    this.bsprChartData.ActiveSheet.Rows[i].BackColor = Color.LightGreen;
                                    sSeries[i].Color = Color.Red;
                                }
                            }
                        }
                    }
                }

                //SPC-929, KBLEE, START
                if (bchkSummaryData.Checked && bsprChartData != null)
                {
                    for (int i = 0; i < bsprChartData.ActiveSheet.Columns.Count; i++)
                    {
                        if (bsprChartData.ActiveSheet.Columns[i].Label.Equals(Definition.COL_STATUS))
                        {
                            bsprChartData.ActiveSheet.Columns[i].Visible = false;
                            break;
                        }
                    }
                }
                //SPC-929, KBLEE, END

                //Data Restriction - Spec 정보를 제외한 데이터만 보여줌.
                if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                {
                    this.RemoveLimitSeries();
                }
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

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
                GC.Collect();
                GC.WaitForPendingFinalizers();
                this.MsgClose();
            }
        }

        //SPC-929, KBLEE, START
        private string makeDataTableFilter(DataTable dt)
        {
            string sRetrun = string.Empty;

            StringBuilder sbFilter = new StringBuilder();

            for (int j = 0; j < dt.Rows.Count; j++)
            {
                DataRow dr = dt.Rows[j];
                if (_sParamTypeCD.ToUpper() == "TRS")
                {
                    if (dr[Definition.COL_RECIPE].ToString().Equals(Definition.VARIABLE.STAR) &&
                        dr[Definition.COL_STEP].ToString().Equals(Definition.VARIABLE.STAR))
                    {
                        sRetrun = null;

                        break;
                    }
                    else if (dr[Definition.COL_RECIPE].ToString().Equals(Definition.VARIABLE.STAR))
                    {
                        sbFilter.Append(Definition.COL_STEP);
                        sbFilter.Append(" = ");
                        sbFilter.Append("'" + dr[Definition.COL_STEP].ToString() + "'");
                    }
                    else if (dr[Definition.COL_STEP].ToString().Equals(Definition.VARIABLE.STAR))
                    {
                        sbFilter.Append(Definition.COL_RECIPE);
                        sbFilter.Append(" = ");
                        sbFilter.Append("'" + dr[Definition.COL_RECIPE].ToString() + "'");
                    }
                    else
                    {
                        sbFilter.Append(Definition.COL_RECIPE);
                        sbFilter.Append(" = ");
                        sbFilter.Append("'" + dr[Definition.COL_RECIPE].ToString() + "'");
                        sbFilter.Append(" AND ");
                        sbFilter.Append(Definition.COL_STEP);
                        sbFilter.Append(" = ");
                        sbFilter.Append("'" + dr[Definition.COL_STEP].ToString() + "'");
                    }
                }
                //SPC-1365 Antonio Kwak
                else if (_sParamTypeCD.ToUpper() == "EVS" && !dr[Definition.COL_RECIPE].ToString().Equals(Definition.VARIABLE.STAR))
                {
                    sbFilter.Append(Definition.COL_RECIPE);
                    sbFilter.Append(" = ");
                    sbFilter.Append("'" + dr[Definition.COL_RECIPE].ToString() + "'");
                }
                else if (_sParamTypeCD.ToUpper() == "EVS" && dr[Definition.COL_RECIPE].ToString().Equals(Definition.VARIABLE.STAR)) {
                    sRetrun = null;

                    break;
                }
                if (j < dt.Rows.Count - 1)
                {
                    sbFilter.Append(" OR ");
                }
            }

            sRetrun = sbFilter.ToString();

            return sRetrun;
        }
        //SPC-929, KBLEE, END

        //SPC-930, KBLEE, START
        private void ChangeViolatedDataPointColor(ArrayList alViolatedDataList)
        {
            if (alViolatedDataList != null)
            {
                alViolatedDataList.Sort();
            }

            SeriesCollection seriesCollection = GetSeriesCollection();

            if (seriesCollection == null)
            {
                Exception ex = new Exception("seriesCollection is null");
                LogHandler.LogWriteException(Definition.APPLICATION_NAME, ex.Message, ex);
                throw ex;
            }

            foreach (Series s in seriesCollection)
            {
                if (!IsDataSeriesOfCurrentChartType(s.Title))
                {
                    continue;
                }

                //Outlier들의 Index를 얻는 부분, Start
                List<int> lstTempOutlier = new List<int>();
                string dataValueColumnName = GetDataValueColumnName();
                DataTable dtChartData = ((DataSet)bsprChartData.DataSource).Tables[0];
                if (!dtChartData.Columns.Contains(dataValueColumnName))
                {
                    return;
                }

                // copy original outlier to preview
                for (int i = 0; i < dtChartData.Rows.Count; i++)
                {
                    if (this.bsprChartData.ActiveSheet.Rows[i].BackColor == Color.LightGreen)
                    {
                        lstTempOutlier.Add(i);
                    }
                }
                //Outlier들의 Index를 얻는 부분, End

                DataSet dsSeriesData = (DataSet)s.DataSource;
                DataTable dtSeriesData = dsSeriesData.Tables[0];

                for (int i = 0; i < dtSeriesData.Rows.Count; i++)
                {
                    if (lstTempOutlier.Count > 0)
                    {
                        bool isOutlierIndex = false;

                        for (int j = 0; j < lstTempOutlier.Count; j++)
                        {
                            int outlierIndex = Int32.Parse(lstTempOutlier[j].ToString());

                            if (i == outlierIndex)
                            {
                                s[i].Color = Color.Red;

                                isOutlierIndex = true;
                                break;
                            }
                        }

                        if (isOutlierIndex)
                        {
                            if (alViolatedDataList != null)
                            {
                                if (alViolatedDataList.Count > 0)
                                {
                                    if (i == Int32.Parse(alViolatedDataList[0].ToString()))
                                    {
                                        alViolatedDataList.RemoveAt(0);
                                    }
                                }
                            }
                            continue;
                        }
                    }

                    if (alViolatedDataList == null)
                    {
                        s[i].Color = Color.Black;

                        continue;
                    }

                    if (alViolatedDataList.Count <= 0)
                    {
                        s[i].Color = Color.Black;

                        continue;
                    }

                    //alViolatedDataList는 작은 수부터 큰 수 순서대로 저장되므로 그냥 index=0만 뽑으면 됨.
                    if (i == Int32.Parse(alViolatedDataList[0].ToString()))
                    {
                        s[i].Color = Color.Yellow;

                        alViolatedDataList.RemoveAt(0);
                    }
                    else
                    {
                        s[i].Color = Color.Black;
                    }
                }
            }
        }
        //SPC-930, KBLEE, END

        private BaseRawChart FindSPCChart(Control ctl)
        {
            Control parentControl = ctl.Parent;
            while (parentControl != null)
            {
                if (parentControl is BaseRawChart)
                    return parentControl as BaseRawChart;
                else
                    parentControl = parentControl.Parent;
            }

            return null;
        }

        private BaseCalcChart FindSPCCalcChart(Control ctl)
        {
            Control parentControl = ctl.Parent;
            while (parentControl != null)
            {
                if (parentControl is BaseCalcChart)
                    return parentControl as BaseCalcChart;
                else
                    parentControl = parentControl.Parent;
            }

            return null;
        }

        private string CreateToolTipString(string strCol, string strValue, int rowIndex, string strChartName)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstChartSeries = new LinkedList();
            llstTraceCondition = new LinkedList();
            llstTraceCondition.Add("MESSAGE_TYPE", "SHOW_CHART_FORM_CONTEXT");

            if (chartBase != null)
            {
                if (chartBase.IsWaferColumn)
                {
                    string _sEQPID = "-";
                    string _sModuleAlias = "-";
                    string _sLOTID = "-";
                    string _sOperationID = "-";
                    string _sSubstrateID = "-";
                    string _sProductID = "-";
                    string _sTime = "-";
                    string _sParamList = "-";
                    string _sRawValue = "-";
                    string _sRawUSL = "-";
                    string _sRawUCL = "-";
                    string _sRawTarget = "-";
                    string _sRawLCL = "-";
                    string _sRawLSL = "-";
                    
                    if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.EQP_ID))
                    {
                        _sEQPID = chartBase.dtDataSource.Rows[rowIndex][Definition.CHART_COLUMN.EQP_ID].ToString();
                        llstTraceCondition.Add("EQP_ID", _sEQPID);
                        llstTraceCondition.Add("DCP_ID", $"{_sEQPID}_DCP");
                    }

                    if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MODULE_ALIAS))
                    {
                        _sModuleAlias = chartBase.dtDataSource.Rows[rowIndex][Definition.CHART_COLUMN.MODULE_ALIAS].ToString();
                    }

                    if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MODULE_ID))
                    {
                        llstTraceCondition.Add("MODULE_ID", chartBase.dtDataSource.Rows[rowIndex][Definition.CHART_COLUMN.MODULE_ID].ToString());
                    }

                    if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.RECIPE_ID))
                    {
                        llstTraceCondition.Add("RECIPE_ID", chartBase.dtDataSource.Rows[rowIndex][Definition.CHART_COLUMN.RECIPE_ID].ToString());
                    }

                    if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.LOT_ID))
                    {
                        _sLOTID = chartBase.dtDataSource.Rows[rowIndex][Definition.CHART_COLUMN.LOT_ID].ToString();
                        llstTraceCondition.Add("LOT_ID", _sLOTID);
                    }

                    if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.OPERATION_ID))
                        _sOperationID = chartBase.dtDataSource.Rows[rowIndex][Definition.CHART_COLUMN.OPERATION_ID].ToString();

                    if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.SUBSTRATE_ID))
                    {
                        _sSubstrateID = chartBase.dtDataSource.Rows[rowIndex][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();
                        if (!string.IsNullOrEmpty(_sSubstrateID))
                        {
                            llstTraceCondition.Add("SUBSTRATE_ID", _sSubstrateID);
                        }
                    }

                    if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.PRODUCT_ID))
                        _sProductID = chartBase.dtDataSource.Rows[rowIndex][Definition.CHART_COLUMN.PRODUCT_ID].ToString();

                    if (chartBase.dtDataSource.Columns.Contains("TIME"))
                    {
                        _sTime = chartBase.dtDataSource.Rows[rowIndex]["TIME"].ToString();
                        llstTraceCondition.Add("EVENT_DTTS", chartBase.dtDataSource.Rows[rowIndex]["TIME"]);
                    }

                    if (chartBase.dtDataSource.Columns.Contains(COLUMN.PARAM_LIST))
                        _sParamList = chartBase.dtDataSource.Rows[rowIndex][COLUMN.PARAM_LIST].ToString();

                    if (chartBase.dtDataSource.Columns.Contains("RAW"))
                        _sRawValue = chartBase.dtDataSource.Rows[rowIndex]["RAW"].ToString();

                    if (chartBase.dtDataSource.Columns.Contains("RAW_USL"))
                        _sRawUSL = chartBase.dtDataSource.Rows[rowIndex]["RAW_USL"].ToString();

                    if (chartBase.dtDataSource.Columns.Contains("RAW_UCL"))
                        _sRawUCL = chartBase.dtDataSource.Rows[rowIndex]["RAW_UCL"].ToString();

                    if (chartBase.dtDataSource.Columns.Contains("RAW_TARGET"))
                        _sRawTarget = chartBase.dtDataSource.Rows[rowIndex]["RAW_TARGET"].ToString();

                    if (chartBase.dtDataSource.Columns.Contains("RAW_LCL"))
                        _sRawLCL = chartBase.dtDataSource.Rows[rowIndex]["RAW_LCL"].ToString();

                    if (chartBase.dtDataSource.Columns.Contains("RAW_LSL"))
                        _sRawLSL = chartBase.dtDataSource.Rows[rowIndex]["RAW_LSL"].ToString();


                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.PRODUCT_ID), _sProductID);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.EQP_ID), _sEQPID);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.MODULE_ALIAS), _sModuleAlias);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.LOT_ID), _sLOTID);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.OPERATION_ID), _sOperationID);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.SUBSTRATE_ID), _sSubstrateID);
                    sb.AppendFormat("{0} : {1}\r\n", "TIME", _sTime);
                    sb.AppendFormat("{0} : {1}\r\n", "PARAM LIST", _sParamList);
                    sb.AppendFormat("{0} : {1}\r\n", "VALUE", _sRawValue);

                    if (!(this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC"))
                    {
                        sb.AppendFormat("{0} : {1}\r\n", "USL", _sRawUSL);
                        sb.AppendFormat("{0} : {1}\r\n", "UCL", _sRawUCL);
                        sb.AppendFormat("{0} : {1}\r\n", "TARGET", _sRawTarget);
                        sb.AppendFormat("{0} : {1}\r\n", "LCL", _sRawLCL);
                        sb.AppendFormat("{0} : {1}\r\n", "LSL", _sRawLSL);
                    }
                }
                else
                {
                    string _sEQPID = "-";
                    string _sModuleAlias = "-";
                    string _sLOTID = "-";
                    string _sOperationID = "-";
                    string _sSubstrateID = "-";
                    string _sProductID = "-";

                    if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.EQP_ID))
                    {
                        _sEQPID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.EQP_ID].ToString();
                        llstTraceCondition.Add("EQP_ID", _sEQPID);
                        llstTraceCondition.Add("DCP_ID", $"{_sEQPID}_DCP");
                    }

                    if (chartBase.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.MODULE_ALIAS))
                    {
                        _sModuleAlias = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.MODULE_ALIAS].ToString();
                    }

                    if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.MODULE_ID))
                    {
                        llstTraceCondition.Add("MODULE_ID", _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.MODULE_ID].ToString());
                    }

                    if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.RECIPE_ID))
                    {
                        llstTraceCondition.Add("RECIPE_ID", _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.RECIPE_ID].ToString());
                    }

                    if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.LOT_ID))
                    {
                        _sLOTID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.LOT_ID].ToString();
                        llstTraceCondition.Add("LOT_ID", _sLOTID);
                    }

                    if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.OPERATION_ID))
                        _sOperationID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.OPERATION_ID].ToString();

                    if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.SUBSTRATE_ID))
                    {
                        _sSubstrateID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();
                        if (!string.IsNullOrEmpty(_sSubstrateID))
                        {
                            llstTraceCondition.Add("SUBSTRATE_ID", _sSubstrateID);
                        }
                    }

                    if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.PRODUCT_ID))
                        _sProductID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.PRODUCT_ID].ToString();

                    if (_dataManager.RawDataTable.Columns.Contains("TIME"))
                    {
                        llstTraceCondition.Add("EVENT_DTTS", _dataManager.RawDataTable.Rows[rowIndex]["TIME"]);
                    }


                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.PRODUCT_ID), _sProductID);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.EQP_ID), _sEQPID);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.MODULE_ALIAS), _sModuleAlias);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.LOT_ID), _sLOTID);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.OPERATION_ID), _sOperationID);
                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.SUBSTRATE_ID), _sSubstrateID);


                    llstChartSeries = CommonChart.GetChartSeries(strChartName, ChartVariable.lstRawColumn);
                    for (int i = 0; i < llstChartSeries.Count; i++)
                    {
                        string sKey = llstChartSeries.GetKey(i).ToString();
                        string sValue = llstChartSeries.GetValue(i).ToString();

                        if (sValue.Equals(Definition.CHART_COLUMN.USL) ||
                            sValue.Equals(Definition.CHART_COLUMN.LSL) ||
                            sValue.Equals(Definition.CHART_COLUMN.UCL) ||
                            sValue.Equals(Definition.CHART_COLUMN.LCL) ||
                            sValue.Equals(Definition.CHART_COLUMN.TARGET)) continue;

                        if (_dataManager.RawDataTable.Columns.Contains(sKey))
                        {
                            if (_dataManager.RawDataTable.Rows[rowIndex][sKey] != null && _dataManager.RawDataTable.Rows[rowIndex][sKey].ToString().Length > 0)
                            {
                                if (strCol.Contains("wafer"))
                                {
                                    if (strChartName == Definition.CHART_TYPE.RAW)
                                    {
                                        if (sKey.Equals(Definition.CHART_TYPE.RAW))
                                        {
                                            continue;
                                        }
                                        else
                                        {
                                            if (sKey.Contains("wafer"))
                                            {
                                                if (sKey.Contains(strCol + "^"))
                                                {
                                                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(sValue), _dataManager.RawDataTable.Rows[rowIndex][sKey].ToString());
                                                }
                                            }
                                            else
                                            {
                                                sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(sValue), _dataManager.RawDataTable.Rows[rowIndex][sKey].ToString());
                                            }
                                        }
                                    }
                                    else
                                    {
                                        sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(sValue), _dataManager.RawDataTable.Rows[rowIndex][sKey].ToString());
                                    }
                                }
                                else
                                {
                                    sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(sValue), _dataManager.RawDataTable.Rows[rowIndex][sKey].ToString());
                                }
                            }
                        }
                    }
                }
            }
            else if (chartCalcBase != null)
            {
                string _sEQPID = "-";
                string _sModuleAlias = "-";
                string _sModuleID = "-";
                string _sRecipeID = "-";
                string _sLOTID = "-";
                string _sTime = "-";
                string _sOperationID = "-";
                string _sSubstrateID = "-";
                string _sProductID = "-";

                if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.EQP_ID))
                {
                    _sEQPID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.EQP_ID].ToString();
                    if (_sEQPID.Length > 0 && _sEQPID.Split(';').Length > 1)
                    {
                        _sEQPID = _sEQPID.Split(';')[0];
                    }
                    llstTraceCondition.Add("EQP_ID", _sEQPID);
                    llstTraceCondition.Add("DCP_ID", $"{_sEQPID}_DCP");
                }

                if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.MODULE_ALIAS))
                {
                    _sModuleAlias = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.MODULE_ALIAS].ToString();
                    if (_sModuleAlias.Length > 0 && _sModuleAlias.Split(';').Length > 1)
                    {
                        _sModuleAlias = _sModuleAlias.Split(';')[0];
                    }
                }

                if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.MODULE_ID))
                {
                    _sModuleID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.MODULE_ID].ToString();
                    if (_sModuleID.Length > 0 && _sModuleID.Split(';').Length > 1)
                    {
                        _sModuleID = _sModuleID.Split(';')[0];
                    }
                    llstTraceCondition.Add("MODULE_ID", _sModuleID);
                }

                if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.RECIPE_ID))
                {
                    _sRecipeID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.RECIPE_ID].ToString();
                    if (_sRecipeID.Length > 0 && _sRecipeID.Split(';').Length > 1)
                    {
                        _sRecipeID = _sRecipeID.Split(';')[0];
                    }
                    llstTraceCondition.Add("RECIPE_ID", _sRecipeID);
                }

                if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.LOT_ID))
                {
                    _sLOTID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.LOT_ID].ToString();
                    if (_sLOTID.Length > 0 && _sLOTID.Split(';').Length > 1)
                    {
                        _sLOTID = _sLOTID.Split(';')[0];
                    }
                    llstTraceCondition.Add("LOT_ID", _sLOTID);
                }

                if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.OPERATION_ID))
                {
                    _sOperationID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.OPERATION_ID].ToString();
                    if (_sOperationID.Length > 0 && _sOperationID.Split(';').Length > 1)
                    {
                        _sOperationID = _sOperationID.Split(';')[0];
                    }
                }

                if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.SUBSTRATE_ID))
                {
                    _sSubstrateID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.SUBSTRATE_ID].ToString();
                    if (_sSubstrateID.Length > 0 && _sSubstrateID.Split(';').Length > 1)
                    {
                        _sSubstrateID = _sSubstrateID.Split(';')[0];
                    }
                    if (!string.IsNullOrEmpty(_sSubstrateID))
                    {
                        llstTraceCondition.Add("SUBSTRATE_ID", _sSubstrateID);
                    }
                }


                if (_dataManager.RawDataTable.Columns.Contains(Definition.CHART_COLUMN.PRODUCT_ID))
                {
                    _sProductID = _dataManager.RawDataTable.Rows[rowIndex][Definition.CHART_COLUMN.PRODUCT_ID].ToString();
                    if (_sProductID.Length > 0 && _sProductID.Split(';').Length > 1)
                    {
                        _sProductID = _sProductID.Split(';')[0];
                    }
                }

                if (_dataManager.RawDataTable.Columns.Contains("TIME"))
                {
                    llstTraceCondition.Add("EVENT_DTTS", _dataManager.RawDataTable.Rows[rowIndex]["TIME"]);
                }

                sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.PRODUCT_ID), _sProductID);
                sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.EQP_ID), _sEQPID);
                sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.MODULE_ALIAS), _sModuleAlias);
                sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.LOT_ID), _sLOTID);
                sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.OPERATION_ID), _sOperationID);
                sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(Definition.SPC_LABEL_ + Definition.CHART_COLUMN.SUBSTRATE_ID), _sSubstrateID);

                llstChartSeries = CommonChart.GetChartSeries(strChartName, ChartVariable.lstRawColumn);
                for (int i = 0; i < llstChartSeries.Count; i++)
                {
                    string sKey = llstChartSeries.GetKey(i).ToString();
                    string sValue = llstChartSeries.GetValue(i).ToString();

                    if (sValue.Equals(Definition.CHART_COLUMN.MIN) ||
                        sValue.Equals(Definition.CHART_COLUMN.MAX) ||
                        sValue.Contains("wafer")
                        ) continue;

                    if (this.GetType().FullName == "BISTel.eSPC.Page.Modeling.SPCDataRestrictionUC")
                    {
                        if (sValue.Equals(Definition.CHART_COLUMN.UCL) || sValue.Equals(Definition.CHART_COLUMN.USL) || sValue.Equals(Definition.CHART_COLUMN.TARGET) ||
                        sValue.Equals(Definition.CHART_COLUMN.LCL) || sValue.Equals(Definition.CHART_COLUMN.LSL) || //sValue.Equals(Definition.CHART_COLUMN.AVG) ||
                        sValue.Contains("wafer")
                        ) continue;
                    }

                    if (_dataManager.RawDataTable.Columns.Contains(sKey))
                    {
                        if (_dataManager.RawDataTable.Rows[rowIndex][sKey] != null && _dataManager.RawDataTable.Rows[rowIndex][sKey].ToString().Length > 0)
                        {
                            sb.AppendFormat("{0} : {1}\r\n", MSGHandler.GetVariable(sValue), _dataManager.RawDataTable.Rows[rowIndex][sKey].ToString());
                        }
                    }
                }


            }
            llstChartSeries = null;

            if (string.IsNullOrEmpty(ChartVariable.PARAM_ALIAS))
            {
                LinkedList llstGetParamAlias = new LinkedList();
                llstGetParamAlias.Add(Definition.CONDITION_KEY_EQP_MODULE_ID, llstTraceCondition["MODULE_ID"]);
                llstGetParamAlias.Add(Definition.CONDITION_KEY_EQP_DCP_ID, llstTraceCondition["DCP_ID"]);
                llstGetParamAlias.Add(Definition.CONDITION_KEY_SUM_PARAM_ALIAS, _sParamAlias);
                string strParamAlias = this._wsSPC.GetParamAlias(llstGetParamAlias.GetSerialData());
                ChartVariable.PARAM_ALIAS = strParamAlias;
                llstTraceCondition.Add("PARAM_ALIAS", ChartVariable.PARAM_ALIAS);
            }
            else
            {
                llstTraceCondition.Add("PARAM_ALIAS", ChartVariable.PARAM_ALIAS);
            }

            return sb.ToString();
        }

        public void bbtnCalculation_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.bsprChartData.ActiveSheet.Rows.Count == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SEARCH_SAMPLE_DATA_USE_BTN", null, null);
                    return;
                }

                if (string.IsNullOrEmpty(this.bcboCOptionList.Text))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_OPTION", null, null);
                    return;
                }

                if (this.btxtCSigma.Text.Trim().Length == 0)
                {
                    if (bcboCOptionList.Text == "SIGMA")
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_SIGMA", null, null);
                        return;
                    }
                    else if (bcboCOptionList.Text == "%")
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_PERCENT", null, null);
                        return;
                    }
                    else if (bcboCOptionList.Text == "CONSTANT")
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_CONSTANT", null, null);
                        return;
                    }
                }

                double avg = 0;
                double std = 0;
                double dUCL = 0;
                double dLCL = 0;
                double dUSL = 0;
                double dLSL = 0;

                double[] dsValueList = GetValueListOfChartData(false);

                if (dsValueList.Length == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_NO_CALC_CONTROL_LIMIT", null, null);
                    return;
                }

                avg = StStat.mean(dsValueList);
                std = StStat.std(dsValueList);


                if (bcboCOptionList.Text.Equals("SIGMA"))
                {
                    double dsigma = 0;

                    bool isParseSigma = double.TryParse(this.btxtCSigma.Text.Trim(), out dsigma);
                    if (!isParseSigma)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "sigma" }, null);
                        return;
                    }

                    dUCL = avg + (std * dsigma);
                    dLCL = avg - (std * dsigma);
                }
                else if (bcboCOptionList.Text.Equals("CONSTANT"))
                {
                    double dconstant = 0;

                    bool isParseConstant = double.TryParse(this.btxtCSigma.Text.Trim(), out dconstant);
                    if (!isParseConstant)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "constant" }, null);
                        return;
                    }

                    dUCL = avg + dconstant;
                    dLCL = avg - dconstant;

                }
                else if (bcboCOptionList.Text.Equals("%"))
                {
                    double dPercentage = 0;

                    bool isParsePercent = double.TryParse(this.btxtCSigma.Text.Trim(), out dPercentage);
                    if (!isParsePercent)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "Percent" }, null);
                        return;
                    }

                    dUCL = avg + Math.Abs(avg) * dPercentage / 100;
                    dLCL = avg - Math.Abs(avg) * dPercentage / 100;
                }

                if (bcboSOptionList.Text.Equals("SIGMA"))
                {
                    double dsigma = 0;

                    bool isParseSigma = double.TryParse(this.btxtSSigma.Text.Trim(), out dsigma);
                    if (!isParseSigma)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "sigma" }, null);
                        return;
                    }

                    dUSL = avg + (std * dsigma);
                    dLSL = avg - (std * dsigma);
                }
                else if (bcboSOptionList.Text.Equals("CONSTANT"))
                {
                    double dconstant = 0;

                    bool isParseConstant = double.TryParse(this.btxtSSigma.Text.Trim(), out dconstant);
                    if (!isParseConstant)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "constant" }, null);
                        return;
                    }

                    dUSL = avg + dconstant;
                    dLSL = avg - dconstant;

                }
                else if (bcboSOptionList.Text.Equals("%"))
                {
                    double dPercentage = 0;

                    bool isParsePercent = double.TryParse(this.btxtSSigma.Text.Trim(), out dPercentage);
                    if (!isParsePercent)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "Percent" }, null);
                        return;
                    }

                    dUSL = avg + Math.Abs(avg) * dPercentage / 100;
                    dLSL = avg - Math.Abs(avg) * dPercentage / 100;
                }

                this.btxtSTD.Text = std.ToString();
                this.btxtAvg.Text = avg.ToString();

                Hashtable htCalcInfoByChart = (Hashtable)(this._htCalcInfo[this._sModelConfigRawIDforSave]);

                this.btxtLCL.Text = ((CalcInfoByChart)htCalcInfoByChart[this._sChartType]).Lcl;
                this.btxtUCL.Text = ((CalcInfoByChart)htCalcInfoByChart[this._sChartType]).Ucl;

                this.btxtUSL.Text = this._sUSL;
                this.btxtLSL.Text = this._sLSL;
                this.btxtTarget.Text = this._sTarget;

                if (Definition.VARIABLE_UPPER.Equals(this.bcboSidedOption.Text) ||
                    Definition.VARIABLE_BOTH.Equals(this.bcboSidedOption.Text))
                {
                    this.btxtUCL.Text = dUCL.ToString();
                    if (!string.IsNullOrEmpty(bcboSOptionList.Text))
                        this.btxtUSL.Text = dUSL.ToString();
                }

                if (Definition.VARIABLE_LOWER.Equals(this.bcboSidedOption.Text) ||
                    Definition.VARIABLE_BOTH.Equals(this.bcboSidedOption.Text))
                {
                    this.btxtLCL.Text = dLCL.ToString();
                    if (!string.IsNullOrEmpty(bcboSOptionList.Text))
                        this.btxtLSL.Text = dLSL.ToString();
                }

                if (this._sChartType == Definition.CHART_TYPE.RAW || this._sChartType == Definition.CHART_TYPE.XBAR)
                {
                    if ((_ComUtil.IsNullOrWhiteSpace(btxtUSL.Text) || _ComUtil.IsNullOrWhiteSpace(btxtUCL.Text)) == false)
                    {
                        double dUCLTemp = Convert.ToDouble(btxtUCL.Text);
                        double dUSLTemp = Convert.ToDouble(btxtUSL.Text);

                        if (dUCLTemp > dUSLTemp)
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CALC_VALUE_BIGGER", new string[] { "UCL", "USL" }, null);
                        }
                    }

                    if ((_ComUtil.IsNullOrWhiteSpace(btxtLSL.Text) || _ComUtil.IsNullOrWhiteSpace(btxtLCL.Text)) == false)
                    {
                        double dLSLTemp = Convert.ToDouble(btxtLSL.Text);
                        double dLCLTemp = Convert.ToDouble(btxtLCL.Text);

                        if (dLCLTemp < dLSLTemp)
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CALC_VALUE_SMALLER", new string[] { "LCL", "LSL" }, null);
                        }
                    }
                }
            }
            catch
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_ERROR_CALC", null, null);
            }
        }

        private string GetBLOBFieldNameFromChartType(string chartType)
        {
            switch (chartType)
            {
                case Definition.CHART_TYPE.RAW:
                    return Definition.BLOB_FIELD_NAME.RAW;
                case Definition.CHART_TYPE.XBAR:
                    return Definition.BLOB_FIELD_NAME.MEAN;
                case Definition.CHART_TYPE.STDDEV:
                    return Definition.BLOB_FIELD_NAME.STDDEV;
                case Definition.CHART_TYPE.RANGE:
                    return Definition.BLOB_FIELD_NAME.RANGE;
                case Definition.CHART_TYPE.EWMA_MEAN:
                    return Definition.BLOB_FIELD_NAME.EWMAMEAN;
                case Definition.CHART_TYPE.EWMA_RANGE:
                    return Definition.BLOB_FIELD_NAME.EWMARANGE;
                case Definition.CHART_TYPE.EWMA_STDDEV:
                    return Definition.BLOB_FIELD_NAME.EWMASTDDEV;
                case Definition.CHART_TYPE.MA:
                    return Definition.BLOB_FIELD_NAME.MA;
                case Definition.CHART_TYPE.MSD:
                    return Definition.BLOB_FIELD_NAME.MSD;
                case Definition.CHART_TYPE.MR:
                    return Definition.BLOB_FIELD_NAME.MR;
                default:
                    return string.Empty;
            }
        }

        public void bbtnSave_Click(object sender, EventArgs e)
        {
            if (this.bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_SEARCH_SAMPLE_DATA));
                return;
            }

            LinkedList lnkListSaveData = new LinkedList();
            bool uclSettingYN = true, lclSettingYN = true;
            if (this.btxtUCL.Text.Trim().Length > 0)
            {
                double dUCL = 0;

                bool isParse = double.TryParse(this.btxtUCL.Text.Trim(), out dUCL);
                if (!isParse)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "UCL" }, null);
                    return;
                }
                lnkListSaveData.Add(Definition.CHART_COLUMN.UCL, dUCL.ToString());
            }
            else if (Definition.VARIABLE_UPPER.Equals(this.bcboSidedOption.Text) ||
                    Definition.VARIABLE_BOTH.Equals(this.bcboSidedOption.Text))
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE", new string[] { "UCL" }, null);
                return;
            }
            else
            {
                uclSettingYN = false;
                //lnkListSaveData.Add(Definition.CHART_COLUMN.UCL, "");
            }

            if (this.btxtLCL.Text.Trim().Length > 0)
            {
                double dLCL = 0;

                bool isParse = double.TryParse(this.btxtLCL.Text.Trim(), out dLCL);
                if (!isParse)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "LCL" }, null);
                    return;
                }
                lnkListSaveData.Add(Definition.CHART_COLUMN.LCL, dLCL.ToString());
            }
            else if (Definition.VARIABLE_LOWER.Equals(this.bcboSidedOption.Text) ||
                    Definition.VARIABLE_BOTH.Equals(this.bcboSidedOption.Text))
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE", new string[] { "LCL" }, null);
                return;
            }
            else
            {
                lclSettingYN = false;
                //lnkListSaveData.Add(Definition.CHART_COLUMN.LCL, "");
            }

            if (this.btxtUSL.Text.Trim().Length > 0)
            {
                double dUSL = 0;

                bool isParse = double.TryParse(this.btxtUSL.Text.Trim(), out dUSL);
                if (!isParse)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "USL" }, null);
                    return;
                }
                lnkListSaveData.Add(COLUMN.UPPER_SPEC, dUSL.ToString());
            }
            else
            {
                lnkListSaveData.Add(COLUMN.UPPER_SPEC, "");
            }

            if (this.btxtLSL.Text.Trim().Length > 0)
            {
                double dLSL = 0;

                bool isParse = double.TryParse(this.btxtLSL.Text.Trim(), out dLSL);
                if (!isParse)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "LSL" }, null);
                    return;
                }
                lnkListSaveData.Add(COLUMN.LOWER_SPEC, dLSL.ToString());
            }
            else
            {
                lnkListSaveData.Add(COLUMN.LOWER_SPEC, "");
            }

            //spc-1219
            if (this.btxtTarget.Text.Trim().Length > 0)
            {
                double dTarget = 0;

                bool isParse = double.TryParse(this.btxtTarget.Text.Trim(), out dTarget);
                if (!isParse)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { "Target" }, null);
                    return;
                }
                lnkListSaveData.Add(COLUMN.TARGET, dTarget.ToString());
            }
            else
            {
                lnkListSaveData.Add(COLUMN.TARGET, "");
            }

            if (this._sModelConfigRawIDforSave.Length > 0)
            {
                lnkListSaveData.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, this._sModelConfigRawIDforSave);
            }
            else
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SEARCH_SAMPLE_DATA", null, null);
                return;
            }

            if (this._sMainYNforSave.Length > 0)
            {
                lnkListSaveData.Add(COLUMN.MAIN_YN, this._sMainYNforSave);
            }
            else
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SEARCH_SAMPLE_DATA", null, null);
                return;
            }

            if (lnkListSaveData.Count == 0)
                return;

            double dUCLTemp = 0.0, dLCLTemp = 0.0;
            double.TryParse(btxtUCL.Text, out dUCLTemp);
            double.TryParse(btxtLCL.Text, out dLCLTemp);

            //modified by enkim 2012.10.18 SPC-923
            if (this._sChartType == Definition.CHART_TYPE.RAW || this._sChartType == Definition.CHART_TYPE.XBAR)
            {
                if (uclSettingYN && btxtUSL.Text != null && btxtUSL.Text != "")
                {
                    double dUSLTemp = Convert.ToDouble(btxtUSL.Text);
                    if (dUCLTemp > dUSLTemp)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_SVAE_CALC_BIGGER", new string[] { "UCL", "USL" }, null);
                        return;
                    }
                }

                if (lclSettingYN && btxtLSL.Text != null && btxtLSL.Text != "")
                {
                    double dLSLTemp = Convert.ToDouble(btxtLSL.Text);

                    if (dLSLTemp > dLCLTemp)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_SVAE_CALC_SMALLER", new string[] { "LCL", "LSL" }, null);
                        return;
                    }
                }
            }

            if (uclSettingYN && lclSettingYN && dUCLTemp < dLCLTemp)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_SVAE_CALC_SMALLER", new string[] { "UCL", "LCL" }, null);
                return;
            }

            if (btxtUSL.Text != null && btxtUSL.Text != "" && btxtLSL.Text != null && btxtLSL.Text != "")
            {
                double dUSLTemp = Convert.ToDouble(btxtUSL.Text);
                double dLSLTemp = Convert.ToDouble(btxtLSL.Text);
                if (dLSLTemp > dUSLTemp)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_SVAE_CALC_SMALLER", new string[] { "USL", "LSL" }, null);
                    return;
                }
            }

            if (btxtUSL.Text != null && btxtUSL.Text != "" || btxtLSL.Text != null && btxtLSL.Text != "")
            {
                double dUSLTemp = 0.0;
                double dLSLTemp = 0.0;

                if (btxtUSL.Text != null && btxtUSL.Text != "")
                {
                    dUSLTemp = Convert.ToDouble(btxtUSL.Text);
                }
                if (btxtLSL.Text != null && btxtLSL.Text != "")
                {
                    dLSLTemp = Convert.ToDouble(btxtLSL.Text);
                }

                //SPC-1522, KBLee, Target값이 있을 때만 limit값과 비교하게끔 변경
                if (btxtTarget.Text != null && btxtTarget.Text != string.Empty)
                {
                    double dTarget = Convert.ToDouble(btxtTarget.Text);

                    if (dTarget > dUSLTemp && (btxtUSL.Text != null && btxtUSL.Text != "") ||
                        dTarget < dLSLTemp && (btxtLSL.Text != null && btxtLSL.Text != ""))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_SVAE_CALC_TARGET", null, null);
                        return;
                    }
                }
            }

            // SPC-3177
            if (this.USE_STANDARD_MODEL)
            {
                EESProgressBar.ShowProgress(this, "ANALYZING DATA", false);
                DataSet dsResult = this._wsSPC.FindAndValidationStandardModelByChartId(lnkListSaveData.GetSerialData());
                EESProgressBar.CloseProgress(this);

                DataTable dtResult = dsResult.Tables[Definition.CONDITION_KEY_RESULT];

                EnumerableRowCollection<DataRow> drInvalid = dtResult.AsEnumerable().Where(r => r.Field<string>(Definition.CONDITION_KEY_RESULT) == Definition.VALID_STATE.INVALID);
                bool isValid = (drInvalid.Count() < 1);

                if (!isValid)
                {
                    Popup.StandardInvalidPopup popup = new Popup.StandardInvalidPopup();
                    popup.data = drInvalid.CopyToDataTable();
                    popup.InitializePopup();
                    popup.ShowDialog(this);

                    return;
                }
            }

            //modified end SPC-923

            this.MsgShow(COMMON_MSG.Save_Data);

            lnkListSaveData.Add("CHART_TYPE", this._sChartType);
            lnkListSaveData.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
            lnkListSaveData.Add(COLUMN.SAVE_COMMENT, "Manual Calculation");
            lnkListSaveData.Add(COLUMN.CHANGED_ITEMS, "Limit");

            bool bSuccess = this._wsSPC.SaveSPCCalcModelData(lnkListSaveData.GetSerialData());

            this.MsgClose();

            if (bSuccess)
            {
                this._sUSL = lnkListSaveData[COLUMN.UPPER_SPEC].ToString();
                this._sLSL = lnkListSaveData[COLUMN.LOWER_SPEC].ToString();
                this._sTarget = lnkListSaveData[COLUMN.TARGET].ToString();
                //SPC-812 
                if (_sCalculation)
                {
                    ConfigListDataBinding(true);
                }
                else
                {
                    ConfigListDataBinding(false);
                }
                //
                SelectRow(int.Parse(this.mChartVariable.MODEL_CONFIG_RAWID));
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_SUCCESS_SAVE_CHANGE_DATA));
            }
            else
            {
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_FAIL_SAVE_CHANGE_DATA));
            }
        }

        /// <summary>
        /// Select a row of bsprData
        /// </summary>
        /// <param name="rawID">Raw ID of selected row</param>
        private void SelectRow(int rawID)
        {
            if (-1 == rawID)
                return;

            int temp;
            for (int i = 0; i < bsprData.ActiveSheet.Rows.Count; i++)
            {
                if (!int.TryParse(this.bsprData.GetCellText(i, _iRawidColIndex), out temp))
                    continue;

                if (temp == rawID)
                {
                    this.bsprData.SetCellValue(i, _iSelectColIndex, true);
                    FarPoint.Win.Spread.EditorNotifyEventArgs e =
                        new EditorNotifyEventArgs(this.bsprData.GetRootWorkbook(), this.bsprData.EditingControl, i,
                                                  _iSelectColIndex);
                    this.bsprData_ButtonClicked(this.bsprData, e);
                }
            }
        }

        public void bbtnDisplayResult_MouseDown(object sender, MouseEventArgs e)
        {
            if (this.bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                return;
            }

            try
            {
                double dUCL = 0;
                double dLCL = 0;
                double dUSL = 0;
                double dLSL = 0;

                bool IsUpperLimitParsed = double.TryParse(this.btxtUCL.Text.Trim(), out dUCL);
                bool IsLowerLimitParsed = double.TryParse(this.btxtLCL.Text.Trim(), out dLCL);

                bool IsSpecUpperLimitParsed = double.TryParse(this.btxtUSL.Text.Trim(), out dUSL);
                bool IsSpecLowerLimitParsed = double.TryParse(this.btxtLSL.Text.Trim(), out dLSL);

                ChartUtility util = new ChartUtility();
                ShowPreviewSeries(dUCL, dLCL, IsUpperLimitParsed, IsLowerLimitParsed, util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.SPECPREVIEW));
                ShowPreviewSeries(dUSL, dLSL, IsSpecUpperLimitParsed, IsSpecLowerLimitParsed, util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.COUNT), "PREVIEWSPECUPPERLIMIT", "PREVIEWSPECLOWERLIMIT");

                int numOOC = 0, numOOS = 0;
                string dataValueColumnName = GetDataValueColumnName();
                int total = ((DataSet)bsprChartData.ActiveSheet.DataSource).Tables[0].Rows.Count;
                for (int i = 0; i < total; i++)
                {
                    double value;
                    if (
                        !double.TryParse(((DataSet)bsprChartData.ActiveSheet.DataSource).Tables[0].Rows[i][dataValueColumnName].ToString(), out value))
                        continue;

                    if (IsSpecUpperLimitParsed && value > dUSL)
                    {
                        numOOS++;
                        continue;
                    }


                    if (((IsSpecUpperLimitParsed && value <= dUSL) || !IsSpecUpperLimitParsed) && (IsUpperLimitParsed && value > dUCL))
                    {
                        numOOC++;
                        continue;
                    }

                    if (((IsSpecLowerLimitParsed && value >= dLSL) || !IsSpecLowerLimitParsed) && (IsLowerLimitParsed && value < dLCL))
                    {
                        numOOC++;
                        continue;
                    }

                    if (IsLowerLimitParsed && value < dLSL)
                    {
                        numOOS++;
                        continue;
                    }
                }
                this.blbNumOOC.Text = numOOC + " / " + total + " (" + (Convert.ToDouble(numOOC) / Convert.ToDouble(total) * 100).ToString("0.00") + "%)";
                this.blbNumOOS.Text = numOOS + " / " + total + " (" + (Convert.ToDouble(numOOS) / Convert.ToDouble(total) * 100).ToString("0.00") + "%)";
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        public void bbtnDisplayResult_MouseUp(object sender, MouseEventArgs e)
        {
            if (this.bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                return;
            }

            HidePreviewSeries();

            this.blbNumOOC.Text = "";
            this.blbNumOOS.Text = "";

        }

        public void bbtnApplyOutlier_Click(object sender, EventArgs e)
        {
            // check it can apply
            if (this.bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                return;
            }

            double rangeValue = 0;
            if (this.rbtnAverage.Checked)
            {
                if (this.ntxtOutlierAverage.Text.Length == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_INPUT_OUTLIER_VALUE));
                    return;
                }

                if (!double.TryParse(this.ntxtOutlierAverage.Text, out rangeValue))
                {
                    return;
                }
            }

            string dataValueColumnName = GetDataValueColumnName();
            DataTable dtChartData = ((DataSet)bsprChartData.DataSource).Tables[0];
            if (!dtChartData.Columns.Contains(dataValueColumnName))
            {
                return;
            }

            ClearOutlierOfCurrentChart();

            // check all data and set outlier if it is
            OutlierLimitType type = GetOutlierLimitType();

            ApplyOutlier(type, dataValueColumnName, rangeValue, false, Color.Empty, true);
        }

        /// <summary>
        /// Apply outlier setting
        /// </summary>
        /// <param name="type">outlier setting type</param>
        /// <param name="dataValueColumnName">data colum name to use</param>
        /// <param name="rangeValue">boundary to decide outlier</param>
        /// <param name="previewLine">whether it draws preview line or not</param>
        /// <param name="previewLineColor">color of preview line</param>
        private void ApplyOutlier(OutlierLimitType type, string dataValueColumnName, double rangeValue, bool previewLine, Color previewLineColor, bool isApplySpread)
        {
            double upperLimit = 0;
            double lowerLimit = 0;
            bool IsUpperParsed = false;
            bool IsLowerParsed = false;

            if (type == OutlierLimitType.VALUE
                    || type == OutlierLimitType.SIGMA
                    || type == OutlierLimitType.CONSTANT)
            {
                IsUpperParsed = TryGetOutlierUpperLimitUsingAverage(type, rangeValue, out upperLimit);
                IsLowerParsed = TryGetOutlierLowerLimitUsingAverage(type, rangeValue, out lowerLimit);

                if (previewLine)
                {
                    ShowPreviewSeries(upperLimit, lowerLimit, IsUpperParsed, IsLowerParsed, previewLineColor);
                }
            }

            for (int i = 0; i < bsprChartData.ActiveSheet.Rows.Count; i++)
            {
                double value;
                if (!double.TryParse(((DataSet)bsprChartData.ActiveSheet.DataSource).Tables[0].Rows[i][dataValueColumnName].ToString(), out value))
                    continue;

                if (type == OutlierLimitType.CONTROL)
                {
                    IsUpperParsed = TryGetUpperControlValue(i, out upperLimit);
                    IsLowerParsed = TryGetLowerControlValue(i, out lowerLimit);
                }

                if (IsUpperParsed
                    && value > upperLimit)
                {
                    SetOutlier(i, isApplySpread);
                }
                if (IsLowerParsed
                    && value < lowerLimit)
                {
                    SetOutlier(i, isApplySpread);
                }
            }
        }

        public void bbtnPreview_MouseDown(object sender, MouseEventArgs e)
        {
            // check it can previews
            if (this.bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                return;
            }
            double rangeValue = 0;
            if (this.rbtnAverage.Checked)
            {
                if (this.ntxtOutlierAverage.Text.Length == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_INPUT_OUTLIER_VALUE));
                    return;
                }

                if (!double.TryParse(this.ntxtOutlierAverage.Text, out rangeValue))
                {
                    return;
                }
            }

            string dataValueColumnName = GetDataValueColumnName();
            DataTable dtChartData = ((DataSet)bsprChartData.DataSource).Tables[0];
            if (!dtChartData.Columns.Contains(dataValueColumnName))
            {
                return;
            }

            // copy original outlier to preview
            for (int i = 0; i < dtChartData.Rows.Count; i++)
            {
                if (this.bsprChartData.ActiveSheet.Rows[i].BackColor == Color.LightGreen)
                {
                    lstTempForSetOulierPreview.Add(i);
                    UnsetOutlier(i, false);
                }
            }

            // check all data and set outlier if it is
            OutlierLimitType type = GetOutlierLimitType();

            ChartUtility util = new ChartUtility();
            ApplyOutlier(type, dataValueColumnName, rangeValue, true, util.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.OUTLIERPREVIEW), false);
        }

        private OutlierLimitType GetOutlierLimitType()
        {
            if (this.rbtnAverage.Checked)
            {
                string text = this.bcboOutlierType.SelectedItem.ToString().ToUpper();
                if (text == "CONSTANT")
                    return OutlierLimitType.CONSTANT;
                else if (text == "VALUE")
                    return OutlierLimitType.VALUE;
                else if (text == "SIGMA")
                {
                    return OutlierLimitType.SIGMA;
                }
            }
            else if (this.rbtnControlLimit.Checked)
            {
                return OutlierLimitType.CONTROL;
            }

            throw new Exception();
        }

        public void bbtnPreview_MouseUp(object sender, MouseEventArgs e)
        {
            if (this.bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                return;
            }

            ClearOutlierOfCurrentChart();

            foreach (int i in lstTempForSetOulierPreview)
            {
                SetOutlier(i, true);
            }
            lstTempForSetOulierPreview.Clear();

            HidePreviewSeries();
        }

        private void ClearOutlierOfCurrentChart()
        {
            arrOutlierList.Clear();
            DataTable dtChartData = ((DataSet)bsprChartData.DataSource).Tables[0];

            for (int i = 0; i < dtChartData.Rows.Count; i++)
            {
                UnsetOutlier(i, true);
            }
        }

        /// <summary>
        /// Show Preview Series
        /// </summary>
        /// <param name="upperLimit">upper limit value</param>
        /// <param name="lowerLimit">lower limit value</param>
        /// <param name="isShowUpperLimit">whether it shows upper limit or not</param>
        /// <param name="isShowLowerLimit">whether it shows lower limit or not</param>
        /// <param name="previewLineColor">color of previewLine</param>
        private void ShowPreviewSeries(double upperLimit, double lowerLimit, bool isShowUpperLimit, bool isShowLowerLimit, Color previewLineColor, string upperSeriesTitle = Definition.CHART_COLUMN.PREVIEWUPPERLIMIT, string lowerSeriesTitle = Definition.CHART_COLUMN.PREVIEWLOWERLIMIT)
        {
            BTeeChart chart = null;
            if (chartCalcBase != null)
            {
                chart = chartCalcBase.SPCChart;
            }
            else if (chartBase != null)
            {
                chart = chartBase.SPCChart;
            }
            else
                return;

            for (int i = chart.Chart.Series.Count - 1; i >= 0; i--)
            {
                if ((chart.Chart.Series[i].Title.Equals(upperSeriesTitle) && isShowUpperLimit)
                    || (chart.Chart.Series[i].Title.Equals(lowerSeriesTitle) && isShowLowerLimit))
                {
                    for (int j = 0; j < chart.Chart.Series[i].XValues.Count; j++)
                    {
                        if (chart.Chart.Series[i].Title.Equals(upperSeriesTitle) && isShowUpperLimit)
                        {
                            chart.Chart.Series[i].Color = previewLineColor;
                            chart.Chart.Series[i][j].Y = upperLimit;
                        }
                        else if (chart.Chart.Series[i].Title.Equals(lowerSeriesTitle) && isShowLowerLimit)
                        {
                            chart.Chart.Series[i].Color = previewLineColor;
                            chart.Chart.Series[i][j].Y = lowerLimit;
                        }
                    }
                    chart.Chart.Series[i].Visible = true;
                }
            }
        }

        /// <summary>
        /// Hide preview series
        /// </summary>
        private void HidePreviewSeries()
        {
            BTeeChart chart = null;
            if (chartCalcBase != null)
            {
                chart = chartCalcBase.SPCChart;
            }
            else if (chartBase != null)
            {
                chart = chartBase.SPCChart;
            }
            else
                return;

            for (int i = chart.Chart.Series.Count - 1; i >= 0; i--)
            {
                if (chart.Chart.Series[i].Title.Equals(Definition.CHART_COLUMN.PREVIEWUPPERLIMIT)
                    || chart.Chart.Series[i].Title.Equals(Definition.CHART_COLUMN.PREVIEWLOWERLIMIT)
                    || chart.Chart.Series[i].Title.Equals("PREVIEWSPECUPPERLIMIT")
                    || chart.Chart.Series[i].Title.Equals("PREVIEWSPECLOWERLIMIT"))
                {
                    chart.Chart.Series[i].Visible = false;
                }
            }
            chart.Chart.Invalidate();
        }

        /// <summary>
        /// Get outlier upper limit value from chart data using average
        /// </summary>
        /// <param name="type">Outlier limit type</param>
        /// <param name="value">range value to calculate, if type is control it is not used</param>
        /// <param name="outlierUpperLimit">Upper limit value</param>
        /// <returns>Whether it gets limit value</returns>
        private bool TryGetOutlierUpperLimitUsingAverage(OutlierLimitType type, double value, out double outlierUpperLimit)
        {
            try
            {
                double[] dsValueList = GetValueListOfChartData(true);
                double avg = StStat.mean(dsValueList);
                double std = StStat.std(dsValueList);

                if (type == OutlierLimitType.CONSTANT)
                {
                    outlierUpperLimit = avg + value;
                    return true;
                }
                else if (type == OutlierLimitType.VALUE)
                {
                    outlierUpperLimit = avg + System.Math.Abs(avg) * value * 0.01;
                    return true;
                }
                else if (type == OutlierLimitType.SIGMA)
                {
                    outlierUpperLimit = avg + (std * value);
                    return true;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            throw new Exception();
        }

        /// <summary>
        /// Get values of chart data
        /// </summary>
        /// <param name="containOutlier">if it is true, the result contains outliers</param>
        /// <returns>value list of chart data</returns>
        private double[] GetValueListOfChartData(bool containOutlier)
        {
            ArrayList arrOutlierData = new ArrayList();

            if (containOutlier == false)
            {
                for (int i = 0; i < this.bsprChartData.ActiveSheet.Rows.Count; i++)
                {
                    if (this.bsprChartData.ActiveSheet.Rows[i].BackColor == Color.LightGreen)
                    {
                        arrOutlierData.Add(i);
                    }
                }
            }

            ArrayList arrData = new ArrayList();
            DataSet dsTemp = (DataSet)this.bsprChartData.DataSource;
            string BLOBFieldName = GetBLOBFieldNameFromChartType(this._sChartType);
            if (!string.IsNullOrEmpty(BLOBFieldName))
            {
                for (int i = 0; i < dsTemp.Tables[0].Rows.Count; i++)
                {
                    if (arrOutlierData.Contains(i))
                        continue;
                    if (dsTemp.Tables[0].Rows[i][BLOBFieldName].ToString().Length > 0)
                    {
                        double dOutPut = 0;
                        bool isParse = double.TryParse(dsTemp.Tables[0].Rows[i][BLOBFieldName].ToString(), out dOutPut);

                        if (isParse)
                            arrData.Add(dOutPut);
                    }
                }
            }

            return (double[])arrData.ToArray(typeof(double));
        }

        /// <summary>
        /// Get outlier lower limit value from chart data using average
        /// </summary>
        /// <param name="type">Outlier limit type</param>
        /// <param name="value">Limit value</param>
        /// <param name="outlierLowerLimit">Lower limit value to assign</param>
        /// <returns>Whether it gets limit value</returns>
        private bool TryGetOutlierLowerLimitUsingAverage(OutlierLimitType type, double value, out double outlierLowerLimit)
        {
            try
            {
                double[] dsValueList = GetValueListOfChartData(true);
                double avg = StStat.mean(dsValueList);
                double std = StStat.std(dsValueList);

                if (type == OutlierLimitType.CONSTANT)
                {
                    outlierLowerLimit = avg - value;
                    return true;
                }
                else if (type == OutlierLimitType.VALUE)
                {
                    outlierLowerLimit = avg - System.Math.Abs(avg) * value * 0.01;
                    return true;
                }
                else if (type == OutlierLimitType.SIGMA)
                {
                    outlierLowerLimit = avg - (std * value);
                    return true;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            throw new Exception();
        }


        /// <summary>
        /// Get target value used by the chart
        /// </summary>
        /// <returns>It returns true if success to get value</returns>
        private bool TryGetTargetValue(int rowIndex, out double target)
        {
            if (bsprChartData == null || bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                string exceptionMsg = "Chart Data is null or have not rows.";
                Exception ex = new Exception(exceptionMsg);
                LogHandler.LogWriteException("SPC", "SPCCalculationUC", "GetTargetValue", exceptionMsg, ex);
                throw ex;
            }

            string targetValue = GetColumnValue(GetAverageColumnName(), rowIndex);

            return double.TryParse(targetValue, out target);
        }

        /// <summary>
        /// Get average value used by the chart
        /// </summary>
        /// <returns>It returns true if success to get value</returns>
        private bool TryGetAverageValue(int rowIndex, out double average)
        {
            if (bsprChartData == null || bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                string exceptionMsg = "Chart Data is null or have not rows.";
                Exception ex = new Exception(exceptionMsg);
                LogHandler.LogWriteException("SPC", "SPCCalculationUC", "GetTargetValue", exceptionMsg, ex);
                throw ex;
            }

            string averageValue = GetColumnValue(GetAverageColumnName(), rowIndex);

            return double.TryParse(averageValue, out average);
        }

        /// <summary>
        /// Get upper control value used by the chart
        /// </summary>
        /// <returns>It returns true if success to get value</returns>
        private bool TryGetUpperControlValue(int rowIndex, out double upperControl)
        {
            if (bsprChartData == null || bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                string exceptionMsg = "Chart Data is null or have not rows.";
                Exception ex = new Exception(exceptionMsg);
                LogHandler.LogWriteException("SPC", "SPCCalculationUC", "GetTargetValue", exceptionMsg, ex);
                throw ex;
            }

            string upperControlValue = GetColumnValue(GetUpperControlCoulmnName(), rowIndex);

            return double.TryParse(upperControlValue, out upperControl);
        }

        /// <summary>
        /// Get lower control value used by the chart
        /// </summary>
        /// <returns>It returns true if success to get value</returns>
        private bool TryGetLowerControlValue(int rowIndex, out double upperControl)
        {
            if (bsprChartData == null || bsprChartData.ActiveSheet.Rows.Count == 0)
            {
                string exceptionMsg = "Chart Data is null or have not rows.";
                Exception ex = new Exception(exceptionMsg);
                LogHandler.LogWriteException("SPC", "SPCCalculationUC", "GetTargetValue", exceptionMsg, ex);
                throw ex;
            }

            string upperControlValue = GetColumnValue(GetLowerControlCoulmnName(), rowIndex);

            return double.TryParse(upperControlValue, out upperControl);
        }

        /// <summary>
        /// Get value of dtChartData
        /// </summary>
        /// <param name="columnName">Column Name</param>
        /// <param name="rowIndex">Index of row</param>
        /// <returns>string value</returns>
        private string GetColumnValue(string columnName, int rowIndex)
        {
            int indexColumn = -1;
            DataTable dtChartData = ((DataSet)bsprChartData.ActiveSheet.DataSource).Tables[0];
            for (int i = 0; i < bsprChartData.ActiveSheet.Columns.Count; i++)
            {
                if (dtChartData.Columns[i].ColumnName.ToUpper() == columnName.ToUpper())
                {
                    indexColumn = i;
                    break;
                }
            }
            return dtChartData.Rows[rowIndex][indexColumn].ToString();
        }

        /// <summary>
        /// Get name of data value column used by the chart
        /// </summary>
        /// <returns>if found it returns name of data value column, else empty value</returns>
        private string GetDataValueColumnName()
        {
            try
            {
                LinkedList llstChartSeries = GetChartSeries();

                for (int i = 0; i < llstChartSeries.Count; i++)
                {
                    string value = llstChartSeries.GetValue(i).ToString();
                    if (value == Definition.BLOB_FIELD_NAME.MSD
                        || value == Definition.CHART_COLUMN.AVG
                        || value == Definition.CHART_COLUMN.STDDEV
                        || value == Definition.CHART_COLUMN.RANGE
                        || value == Definition.CHART_COLUMN.AVG
                        || value == Definition.CHART_COLUMN.RANGE
                        || value == Definition.CHART_COLUMN.STDDEV
                        || value == Definition.CHART_COLUMN.MA
                        || value == Definition.CHART_COLUMN.MSD
                        || value == Definition.CHART_COLUMN.MR
                        || value == Definition.CHART_COLUMN.RAW)
                    {
                        return llstChartSeries.GetKey(i).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return string.Empty;
        }

        /// <summary>
        /// Get name of average column used by the chart
        /// </summary>
        /// <returns>if found it returns name of target column, else empty value</returns>
        private string GetAverageColumnName()
        {
            try
            {
                LinkedList llstChartSeries = GetChartSeries();

                for (int i = 0; i < llstChartSeries.Count; i++)
                {
                    if (llstChartSeries.GetValue(i).ToString() == Definition.CHART_COLUMN.AVG)
                        return llstChartSeries.GetKey(i).ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return string.Empty;
        }

        /// <summary>
        /// Get name of upper control column used by the chart
        /// </summary>
        /// <returns>if found it returns name of target column, else empty value</returns>
        private string GetUpperControlCoulmnName()
        {
            try
            {
                LinkedList llstChartSeries = GetChartSeries();

                for (int i = 0; i < llstChartSeries.Count; i++)
                {
                    if (llstChartSeries.GetValue(i).ToString() == Definition.CHART_COLUMN.UCL)
                        return llstChartSeries.GetKey(i).ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return string.Empty;
        }

        /// <summary>
        /// Get name of lower control column used by the chart
        /// </summary>
        /// <returns>if found it returns name of target column, else empty value</returns>
        private string GetLowerControlCoulmnName()
        {
            try
            {
                LinkedList llstChartSeries = GetChartSeries();

                for (int i = 0; i < llstChartSeries.Count; i++)
                {
                    if (llstChartSeries.GetValue(i).ToString() == Definition.CHART_COLUMN.LCL)
                        return llstChartSeries.GetKey(i).ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return string.Empty;
        }

        /// <summary>
        /// Get name of target column used by the chart
        /// </summary>
        /// <returns>if found it returns name of target column, else empty value</returns>
        private string GetTargetColumnName()
        {
            try
            {
                LinkedList llstChartSeries = GetChartSeries();

                for (int i = 0; i < llstChartSeries.Count; i++)
                {
                    if (llstChartSeries.GetValue(i).ToString() == Definition.CHART_COLUMN.TARGET)
                        return llstChartSeries.GetKey(i).ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return string.Empty;
        }

        private LinkedList GetChartSeries()
        {
            string strChartName = string.Empty;

            if (chartBase != null)
                strChartName = chartBase.Name;
            else if (chartCalcBase != null)
                strChartName = chartCalcBase.Name;
            else
            {
                string exceptionMsg = "Chart is null";
                Exception ex = new Exception(exceptionMsg);
                LogHandler.LogWriteException("SPC", "SPCCalculationUC", "GetTargetColumnName", exceptionMsg, ex);
                throw ex;
            }

            return CommonChart.GetChartSeries(strChartName, ChartVariable.lstRawColumn);
        }

        public void SetOutlier_CheckedChanged(object sender, EventArgs e)
        {
            if (sender == this.rbtnAverage)
            {
                if (rbtnAverage.Checked)
                {
                    this.rbtnControlLimit.Checked = false;
                    this.bcboOutlierType.Enabled = true;
                    this.ntxtOutlierAverage.Enabled = true;
                }
                else
                {
                    this.bcboOutlierType.Enabled = false;
                    this.ntxtOutlierAverage.Enabled = false;
                }
            }
            else if (sender == rbtnControlLimit)
            {
                if (this.rbtnControlLimit.Checked)
                {
                    this.rbtnAverage.Checked = false;
                }
            }
        }

        public void bcboOutlierType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BComboBox box = (BComboBox)sender;
            if (box.Text == "SIGMA")
            {
                this.blblOutlierSymbol.Text = "sigma";
            }
            else if (box.Text == "VALUE")
            {
                this.blblOutlierSymbol.Text = "%";
            }
            else if (box.Text == "CONSTANT")
            {
                this.blblOutlierSymbol.Text = "";
            }
        }

        public void bchkSampling_CheckStateChanged(object sender, System.EventArgs e)
        {
            if (bchkSampling.Checked)
            {
                if (this.bcboChartType.Text == "RAW")
                    this.btxtWSampleCnt.Enabled = true;

                this.btxtSampleCnt.Enabled = true;
                this.btxtSamplePeriod.Enabled = true;
            }
            else
            {
                this.btxtWSampleCnt.Enabled = false;
                this.btxtSampleCnt.Enabled = false;
                this.btxtSamplePeriod.Enabled = false;
                this.btxtWSampleCnt.Text = "";
                this.btxtSampleCnt.Text = "";
                this.btxtSamplePeriod.Text = "";
            }
        }

        public void bcboChartType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bchkSampling.Checked)
            {
                if (bcboChartType.Text == "RAW" && this._sParamTypeCD == "TRS")
                {
                    this.btxtWSampleCnt.Enabled = true;
                }
                else
                {
                    this.btxtWSampleCnt.Enabled = false;
                    this.btxtWSampleCnt.Text = "";
                }
            }

            //SPC-929, KBLEE, Start
            if ((bcboChartType.Text == "RAW" && this._sParamTypeCD == "TRS") || (bcboChartType.Text == "RAW" && this._sParamTypeCD == "EVS"))
            {
                this.bchkSummaryData.Enabled = true;
            }
            else
            {
                this.bchkSummaryData.Enabled = false;
                this.bchkSummaryData.Checked = false;
            }
            //SPC-929, KBLEE, End
        }

        public void bsprChartData_CellClick(object sender, CellClickEventArgs e)
        {

        }

        private void btxt_Validated(object sender, EventArgs e)
        {
            if (btxtTarget.Text.Length == 0 && btxtUSL.Text.Length > 0 && btxtLSL.Text.Length > 0)
            {
                double iUpper = string.IsNullOrEmpty(this.btxtUSL.Text) ? 0 : double.Parse(this.btxtUSL.Text);
                double iLower = string.IsNullOrEmpty(this.btxtLSL.Text) ? 0 : double.Parse(this.btxtLSL.Text);

                this.btxtTarget.Text = ((iUpper + iLower) / 2).ToString();
            }
        }

        //SPC-929, KBLEE
        private void bchkSummaryData_CheckedChanged(object sender, EventArgs e)
        {
            bbtnSummaryOption.Enabled = bchkSummaryData.Checked;
            bchkSampling.Enabled = !bchkSummaryData.Checked;

            if (bchkSummaryData.Checked)
            {
                bchkSampling.Checked = false;
            }
        }

        private void RemoveLimitSeries()
        {
            if (chartBase != null)
            {
                for (int idxSeries = chartBase.SPCChart.Chart.Series.Count - 1; idxSeries >= 0; idxSeries--)
                {
                    Series s = chartBase.SPCChart.Chart.Series[idxSeries];
                    if (s.Title == Definition.CHART_COLUMN.UCL || s.Title == Definition.CHART_COLUMN.LCL || s.Title == Definition.CHART_COLUMN.USL || s.Title == Definition.CHART_COLUMN.LSL || s.Title == Definition.CHART_COLUMN.TARGET)
                    {
                        chartBase.SPCChart.RemoveSeries(s);
                    }
                }
            }
            else if (chartCalcBase != null)
            {
                for (int idxSeries = chartCalcBase.SPCChart.Chart.Series.Count - 1; idxSeries >= 0; idxSeries--)
                {
                    Series s = chartCalcBase.SPCChart.Chart.Series[idxSeries];
                    if (s.Title == Definition.CHART_COLUMN.UCL || s.Title == Definition.CHART_COLUMN.LCL || s.Title == Definition.CHART_COLUMN.USL || s.Title == Definition.CHART_COLUMN.LSL || s.Title == Definition.CHART_COLUMN.TARGET)
                    {
                        chartCalcBase.SPCChart.RemoveSeries(s);
                    }
                }
            }
        }

        //SPC-930, KBLEE
        private void bcboRule_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sRuleNumber = bcboRule.Text.Split('.')[0];
            double usl = 0.0;
            double lsl = 0.0;
            double ucl = 0.0;
            double lcl = 0.0;

            if (sRuleNumber.Equals(Definition.NONE)) //NONE일 때의 처리
            {
                this.blbRuleResult.Text = "";
                ChangeViolatedDataPointColor(null); //Chart 내의 Point 빨갛게 하는 부분

                _alViolatedDataList.Clear();
                _isUseRuleSimulation = false;

                return;
            }

            _isUseRuleSimulation = true;

            if (sRuleNumber.Equals("1") || sRuleNumber.Equals("29") || sRuleNumber.Equals("30") ||
                sRuleNumber.Equals("35"))
            {
                if (!Double.TryParse(btxtUSL.Text, out usl))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { Definition.CHART_COLUMN.USL }, null);
                    return;
                }
            }
            if (sRuleNumber.Equals("2") || sRuleNumber.Equals("29") || sRuleNumber.Equals("31") ||
                sRuleNumber.Equals("36"))
            {
                if (!Double.TryParse(btxtLSL.Text, out lsl))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { Definition.CHART_COLUMN.LSL }, null);
                    return;
                }
            }
            if (sRuleNumber.Equals("3") || sRuleNumber.Equals("5") || sRuleNumber.Equals("7") ||
                sRuleNumber.Equals("11") || sRuleNumber.Equals("12") || sRuleNumber.Equals("13") ||
                sRuleNumber.Equals("14") || sRuleNumber.Equals("15") || sRuleNumber.Equals("16") ||
                sRuleNumber.Equals("17") || sRuleNumber.Equals("20") || sRuleNumber.Equals("22") ||
                sRuleNumber.Equals("24") || sRuleNumber.Equals("32") || sRuleNumber.Equals("33") ||
                sRuleNumber.Equals("37") || sRuleNumber.Equals("39") || sRuleNumber.Equals("49") ||
                sRuleNumber.Equals("51") || sRuleNumber.Equals("53"))
            {
                if (!Double.TryParse(btxtUCL.Text, out ucl))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { Definition.CHART_COLUMN.UCL }, null);
                    return;
                }
            }
            if (sRuleNumber.Equals("4") || sRuleNumber.Equals("6") || sRuleNumber.Equals("8") ||
                sRuleNumber.Equals("11") || sRuleNumber.Equals("12") || sRuleNumber.Equals("13") ||
                sRuleNumber.Equals("14") || sRuleNumber.Equals("15") || sRuleNumber.Equals("16") ||
                sRuleNumber.Equals("17") || sRuleNumber.Equals("21") || sRuleNumber.Equals("23") ||
                sRuleNumber.Equals("25") || sRuleNumber.Equals("32") || sRuleNumber.Equals("34") ||
                sRuleNumber.Equals("38") || sRuleNumber.Equals("40") || sRuleNumber.Equals("50") ||
                sRuleNumber.Equals("52") || sRuleNumber.Equals("54"))
            {
                if (!Double.TryParse(btxtLCL.Text, out lcl))
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_VALUE_AS_NUM", new string[] { Definition.CHART_COLUMN.LCL }, null);
                    return;
                }
            }

            DataSet dsChartData = (DataSet)this.bsprChartData.DataSet;
            _alViolatedDataList = new ArrayList();

            int total = dsChartData.Tables[0].Rows.Count;
            int count = 0; // rule 위반 개수 (위반한 Data의 개수가 아닌, rule이 위반당한 회수이다.)

            ///Popup창 없이 바로 RuleSimulation을 수행하는 Rule들 명시
            if (sRuleNumber.Equals("1") || sRuleNumber.Equals("2") || sRuleNumber.Equals("3") ||
                sRuleNumber.Equals("4") || sRuleNumber.Equals("5") || sRuleNumber.Equals("6") ||
                sRuleNumber.Equals("7") || sRuleNumber.Equals("8") || sRuleNumber.Equals("20") ||
                sRuleNumber.Equals("21") || sRuleNumber.Equals("22") || sRuleNumber.Equals("23") ||
                sRuleNumber.Equals("24") || sRuleNumber.Equals("25") || sRuleNumber.Equals("35") ||
                sRuleNumber.Equals("36") || sRuleNumber.Equals("39") || sRuleNumber.Equals("40") ||
                sRuleNumber.Equals("49") || sRuleNumber.Equals("50") || sRuleNumber.Equals("51") ||
                sRuleNumber.Equals("52") || sRuleNumber.Equals("53") || sRuleNumber.Equals("54"))
            {
                RuleSimulation ruleSimulation = new RuleSimulation();
                ruleSimulation.Initialize();

                ruleSimulation.USL = usl;
                ruleSimulation.LSL = lsl;
                ruleSimulation.UCL = ucl;
                ruleSimulation.LCL = lcl;
                ruleSimulation.VALUETYPE = _sChartValueType;
                ruleSimulation.CHART_DATA = dsChartData.Tables[0];

                EESProgressBar.ShowProgress(this, MSGHandler.GetMessage(Definition.VALIDATING_RULE), true);

                _alViolatedDataList = ruleSimulation.Simulate(sRuleNumber);
                count = ruleSimulation.REAL_COUNT;
            }
            else
            {
                //Config Data 얻기, Start
                LinkedList llparam = new LinkedList();
                llparam.Add(Definition.COL_RAW_ID, _iRawIdForRuleOption);
                byte[] baParam = llparam.GetSerialData();
                DataSet dsConfig = _wsSPC.GetConfigInfoByRawId(baParam);
                DataTable dtConfig = dsConfig.Tables[0];
                //Config Data 얻기, End

                RuleSimulationOptionPopup ruleSimOptPopup = new RuleSimulationOptionPopup();
                ruleSimOptPopup.USL = usl;
                ruleSimOptPopup.LSL = lsl;
                ruleSimOptPopup.UCL = ucl;
                ruleSimOptPopup.LCL = lcl;
                ruleSimOptPopup.RULE_DESCRIPTION = bcboRule.Text;
                ruleSimOptPopup.VALUETYPE = _sChartValueType;
                ruleSimOptPopup.CHART_DATA = dsChartData.Tables[0];
                ruleSimOptPopup.CONTROL_CALLING_THIS = this;

                if (sRuleNumber.Equals("13") || sRuleNumber.Equals("14") || sRuleNumber.Equals("15") ||
                    sRuleNumber.Equals("16") || sRuleNumber.Equals("17"))
                {
                    double dStd = 0.0;

                    if (!double.TryParse(dtConfig.Rows[0][Definition.CHART_TYPE_ALIAS.STD].ToString(), out dStd))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_RULE_VALUE_NOT_SET", new string[] { Definition.CHART_TYPE_ALIAS.STD }, null);
                    }

                    ruleSimOptPopup.STD = dStd;
                }
                else if (sRuleNumber.Equals("41"))
                {
                    double dRawUCL = 0.0;

                    if (!double.TryParse(dtConfig.Rows[0][Definition.CHART_COLUMN.RAW_UCL].ToString(), out dRawUCL))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_RULE_VALUE_NOT_SET", new string[] { Definition.CHART_COLUMN.RAW_UCL }, null);
                    }

                    ruleSimOptPopup.RAW_UCL = dRawUCL;
                }
                else if (sRuleNumber.Equals("42"))
                {
                    double dRawLCL = 0.0;

                    if (!double.TryParse(dtConfig.Rows[0][Definition.CHART_COLUMN.RAW_LCL].ToString(), out dRawLCL))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_RULE_VALUE_NOT_SET", new string[] { Definition.CHART_COLUMN.RAW_LCL }, null);
                    }

                    ruleSimOptPopup.RAW_LCL = dRawLCL;
                }
                else if (sRuleNumber.Equals("43") || sRuleNumber.Equals("45"))
                {
                    double dUTL = 0.0;

                    if (!double.TryParse(dtConfig.Rows[0][Definition.CHART_COLUMN.UPPER_TECHNICAL_LIMIT].ToString(), out dUTL))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_RULE_VALUE_NOT_SET", new string[] { Definition.CHART_COLUMN.UTL }, null);
                    }

                    ruleSimOptPopup.UTL = dUTL;
                }
                else if (sRuleNumber.Equals("44") || sRuleNumber.Equals("46"))
                {
                    double dLTL = 0.0;

                    if (!double.TryParse(dtConfig.Rows[0][Definition.CHART_COLUMN.LOWER_TECHNICAL_LIMIT].ToString(), out dLTL))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_RULE_VALUE_NOT_SET", new string[] { Definition.CHART_COLUMN.LTL }, null);
                    }

                    ruleSimOptPopup.LTL = dLTL;
                }
                else if (sRuleNumber.Equals("9") || sRuleNumber.Equals("10") || sRuleNumber.Equals("47") ||
                    sRuleNumber.Equals("48"))
                {
                    double dTrend = 0.0;

                    llparam = new LinkedList();
                    llparam.Add(Definition.COL_MODEL_CONFIG_RAWID, _iRawIdForRuleOption);
                    llparam.Add(Definition.SPC_RULE_NO, sRuleNumber);
                    llparam.Add(Definition.OPTION_NAME, Definition.CHART_COLUMN.TREND_LIMIT);
                    byte[] badata = llparam.GetSerialData();

                    DataSet dsRuleOption = _wsSPC.GetRuleOptionByRuleNo(badata);
                    DataTable dtRuleOption = dsRuleOption.Tables[0];

                    if (sRuleNumber.Equals("9") || sRuleNumber.Equals("10"))
                    {
                        if (dtRuleOption.Rows.Count <= 0)
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_RULE_VALUE_NOT_SET", new string[] { Definition.CHART_COLUMN.TREND_LIMIT }, null);
                        }
                        else
                        {
                            if (!double.TryParse(dtRuleOption.Rows[0][Definition.RULE_OPTION_VALUE].ToString(), out dTrend))
                            {
                                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_RULE_VALUE_NOT_SET", new string[] { Definition.CHART_COLUMN.TREND_LIMIT }, null);
                            }
                        }
                    }

                    ruleSimOptPopup.TREND_LIMIT = dTrend;
                }

                ruleSimOptPopup.InitializePopup();

                if (ruleSimOptPopup.ShowDialog() == DialogResult.OK)
                {
                    _alViolatedDataList = ruleSimOptPopup.VIOLATED_DATA_LIST;
                    count = ruleSimOptPopup.REAL_COUNT;
                }
                else
                {
                    return;
                }
            }

            ////violatedDataIndexList와 rule 위반 count는 이미 구해놓음.
            string probability = (Convert.ToDouble(count) / Convert.ToDouble(total) * 100).ToString("0.00");

            if (probability.Equals("NaN"))
            {
                probability = "0";
            }

            this.blbRuleResult.Text = count + " / " + total + " (" + probability + "%)";

            ArrayList alTempViolatedDataList = (ArrayList)_alViolatedDataList.Clone();
            ChangeViolatedDataPointColor(alTempViolatedDataList); //Chart 내의 Point 빨갛게 하는 부분

            EESProgressBar.CloseProgress(this);
        }

        private Hashtable getCalcInfoByChart(DataRow drCalculationSided, DataRow drConfig)
        {
            Hashtable htCalcInfoByChart = new Hashtable();

            htCalcInfoByChart.Add(Definition.CHART_TYPE.RAW, new CalcInfoByChart(
                Definition.CHART_TYPE.RAW,
                drConfig[COLUMN.RAW_UCL].ToString(),
                drConfig[COLUMN.RAW_LCL].ToString(),
                drCalculationSided[COLUMN.RAW_CALC_SIDED].ToString()));

            htCalcInfoByChart.Add(Definition.CHART_TYPE.XBAR, new CalcInfoByChart(
                Definition.CHART_TYPE.XBAR,
                drConfig[COLUMN.UPPER_CONTROL].ToString(),
                drConfig[COLUMN.LOWER_CONTROL].ToString(),
                drCalculationSided[COLUMN.MEAN_CALC_SIDED].ToString()));

            htCalcInfoByChart.Add(Definition.CHART_TYPE.RANGE, new CalcInfoByChart(
                Definition.CHART_TYPE.RANGE,
                drConfig[COLUMN.RANGE_UCL].ToString(),
                drConfig[COLUMN.RANGE_LCL].ToString(),
                drCalculationSided[COLUMN.RANGE_CALC_SIDED].ToString()));

            htCalcInfoByChart.Add(Definition.CHART_TYPE.STDDEV, new CalcInfoByChart(
                Definition.CHART_TYPE.STDDEV,
                drConfig[COLUMN.STD_UCL].ToString(),
                drConfig[COLUMN.STD_LCL].ToString(),
                drCalculationSided[COLUMN.STD_CALC_SIDED].ToString()));

            htCalcInfoByChart.Add(Definition.CHART_TYPE.EWMA_MEAN, new CalcInfoByChart(
                Definition.CHART_TYPE.EWMA_MEAN,
                drConfig[COLUMN.EWMA_M_UCL].ToString(),
                drConfig[COLUMN.EWMA_M_LCL].ToString(),
                drCalculationSided[COLUMN.EWMA_M_CALC_SIDED].ToString()));

            htCalcInfoByChart.Add(Definition.CHART_TYPE.EWMA_RANGE, new CalcInfoByChart(
                Definition.CHART_TYPE.EWMA_RANGE,
                drConfig[COLUMN.EWMA_R_UCL].ToString(),
                drConfig[COLUMN.EWMA_R_LCL].ToString(),
                drCalculationSided[COLUMN.EWMA_R_CALC_SIDED].ToString()));

            htCalcInfoByChart.Add(Definition.CHART_TYPE.EWMA_STDDEV, new CalcInfoByChart(
                Definition.CHART_TYPE.EWMA_STDDEV,
                drConfig[COLUMN.EWMA_S_UCL].ToString(),
                drConfig[COLUMN.EWMA_S_LCL].ToString(),
                drCalculationSided[COLUMN.EWMA_S_CALC_SIDED].ToString()));

            htCalcInfoByChart.Add(Definition.CHART_TYPE.MA, new CalcInfoByChart(
                Definition.CHART_TYPE.MA,
                drConfig[COLUMN.MA_UCL].ToString(),
                drConfig[COLUMN.MA_LCL].ToString(),
                drCalculationSided[COLUMN.MA_CALC_SIDED].ToString()));

            htCalcInfoByChart.Add(Definition.CHART_TYPE.MSD, new CalcInfoByChart(
                Definition.CHART_TYPE.MSD,
                drConfig[COLUMN.MS_UCL].ToString(),
                drConfig[COLUMN.MS_LCL].ToString(),
                drCalculationSided[COLUMN.MS_CALC_SIDED].ToString()));

            htCalcInfoByChart.Add(Definition.CHART_TYPE.MR, new CalcInfoByChart(
                Definition.CHART_TYPE.MR,
                drConfig[COLUMN.MR_UCL].ToString(),
                drConfig[COLUMN.MR_LCL].ToString(),
                drCalculationSided[COLUMN.MR_CALC_SIDED].ToString()));

            return htCalcInfoByChart;
        }

        private class CalcInfoByChart
        {
            private string strChartType;
            private string strUcl;
            private string strLcl;
            private string strCalculationSided;

            public CalcInfoByChart(string strChartType, string strUcl, string strLcl, string strCalculationSided)
            {
                this.strChartType = strChartType;
                this.strUcl = strUcl;
                this.strLcl = strLcl;
                this.strCalculationSided = strCalculationSided;
            }

            public string ChartType
            {
                get { return strChartType; }
            }

            public string Ucl
            {
                get { return strUcl; }
            }

            public string Lcl
            {
                get { return strLcl; }
            }

            public string CalculationSided
            {
                get { return strCalculationSided; }
            }
        }

        private void bbtnList_ButtonClick(string name)
        {
            try
            {
                if (name.Equals("SPC_SAVE"))
                {
                    ClickSaveButton();
                }
            }
            catch (Exception ex)
            {
                base.MsgClose();
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
            finally
            {
                base.MsgClose();
            }
        }

        private void ClickSaveButton()
        {
            try
            {
                if (this.bsprData.ActiveSheet.RowCount == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                if (!this._bsprDataValidate)
                {
                    this.bsprData.LeaveCellAction();
                    return;
                }

                ArrayList arrSaveData = new ArrayList();
                ArrayList arrSpecMainYN = new ArrayList();
                ArrayList arrSpecRawId = new ArrayList();

                for (int i = 0; i < bsprData.ActiveSheet.RowCount; i++)
                {

                    if (bsprData.ActiveSheet.Cells[i, _iModifyColIndex].Value == null)
                    {
                        continue;
                    }

                    string modifyFlag = CellValue(bsprData, i, _iModifyColIndex);

                    if (!modifyFlag.ToUpper().Equals("TRUE"))
                    {
                        continue;
                    }
                    string chartId = CellValue(bsprData, i, _iRawidColIndex);
                    arrSpecRawId.Add(chartId);
                    arrSpecMainYN.Add(CellValue(bsprData, i, _iMainYnColIndex));

                    string usl = CellValue(bsprData, i, _iUpperSpecColIndex);
                    string lsl = CellValue(bsprData, i, _iLowerSpecColIndex);
                    string ucl = CellValue(bsprData, i, _iRawUclColIndex);
                    string lcl = CellValue(bsprData, i, _iRawLclColIndex);
                    string target = CellValue(bsprData, i, _iTargetColIndex);
                    string center = string.Empty;

                    if (string.IsNullOrEmpty(target) && !string.IsNullOrEmpty(usl) && !string.IsNullOrEmpty(usl))
                    {
                        double dUSL = Convert.ToDouble(usl);
                        double dLSL = Convert.ToDouble(lsl);
                        target = ((dUSL + dLSL) / 2).ToString();
                    }

                    if (!string.IsNullOrEmpty(ucl) && !string.IsNullOrEmpty(lcl))
                    {
                        double dUCL = Convert.ToDouble(ucl);
                        double dLCL = Convert.ToDouble(lcl);
                        center = ((dUCL + dLCL) / 2).ToString();
                    }


                    LinkedList llstConfig = new LinkedList();
                    llstConfig.Add(COLUMN.RAWID, chartId);
                    string interlockYN = CellValue(bsprData, i, _iInterlockYnColIndex);
                    string activationYN = CellValue(bsprData, i, _iActivationYnColIndex);

                    llstConfig.Add(COLUMN.INTERLOCK_YN, ("TRUE".Equals(interlockYN.ToUpper()) || "1".Equals(interlockYN.ToUpper())) ? "Y" : "N");
                    llstConfig.Add(COLUMN.ACTIVATION_YN, ("TRUE".Equals(activationYN.ToUpper()) || "1".Equals(activationYN.ToUpper())) ? "Y" : "N");
                    llstConfig.Add(COLUMN.UPPER_SPEC, CellValue(bsprData, i, _iUpperSpecColIndex));
                    llstConfig.Add(COLUMN.LOWER_SPEC, CellValue(bsprData, i, _iLowerSpecColIndex));
                    llstConfig.Add(COLUMN.RAW_UCL, CellValue(bsprData, i, _iRawUclColIndex));
                    llstConfig.Add(COLUMN.RAW_LCL, CellValue(bsprData, i, _iRawLclColIndex));
                    llstConfig.Add(COLUMN.TARGET, CellValue(bsprData, i, _iTargetColIndex));
                    llstConfig.Add(COLUMN.RAW_CENTER_LINE, center);
                    arrSaveData.Add(llstConfig);
                }

                if (arrSaveData.Count <= 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                LinkedList llstData = new LinkedList();
                llstData.Add(TABLE.DATA_SAVE_UPDATE, arrSaveData);
                llstData.Add(COLUMN.CHANGED_ITEMS, "Limit");
                llstData.Add("IS_AUTO_CAL_CONFIG", Definition.VARIABLE_N);
                llstData.Add("IS_CAL_MODIFY", Definition.VARIABLE_Y);
                llstData.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                bool bResult = _ws.SaveSPCModelConfigData(llstData.GetSerialData());

                if (bResult)
                {
                    LinkedList lnkLstRefresh = new LinkedList();
                    lnkLstRefresh.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                    lnkLstRefresh.Add(Definition.CONDITION_KEY_FUNCTION, "update");
                    lnkLstRefresh.Add(COLUMN.CHANGED_ITEMS, "Limit");
                    lnkLstRefresh.Add(Definition.DynamicCondition_Condition_key.RAWID, arrSpecRawId);
                    lnkLstRefresh.Add(Definition.DynamicCondition_Condition_key.MAIN_YN, arrSpecMainYN);
                    bResult = this._ws.RefreshSPCModelSpecData(lnkLstRefresh.GetSerialData());
                }

                if (!bResult)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_FAIL_SAVE_CHANGE_DATA));
                    return;
                }

                base.MsgClose();
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_SUCCESS_SAVE_CHANGE_DATA));




                this.PageSearch(this._llCondition);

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

        private string CellValue(PeakPerformance.Client.BISTelControl.BSpread bSpread, int rowIndex, int colIndex)
        {
            string val = string.Empty;

            try
            {
                val = bSpread.ActiveSheet.Cells[rowIndex, colIndex].Value.ToString();
            }
            catch (Exception) { }

            return val;
        }

        private void bsprData_Change(object sender, ChangeEventArgs e)
        {
            string sErrMsg = string.Empty;

            //if (this.bsprData.ActiveSheet.RowCount > 0)
            //{
            //    return;
            //}
            if (e.Column >= _iUpperSpecColIndex && e.Column <= _iTargetColIndex)
            {
                string sValue = this.bsprData.ActiveSheet.Cells[e.Row, e.Column].Text.Trim();
                if (sValue.Length > 0)
                {
                    double dValue = 0;
                    bool isDouble = double.TryParse(sValue, out dValue);
                    if (!isDouble)
                    {
                        sErrMsg = MSGHandler.GetMessage("SPC_INFO_INPUT_SPEC_LIMIT");
                    }
                }
            }

            double dUpper = 0;
            double dLower = 0;
            string sLSL = this.bsprData.ActiveSheet.Cells[e.Row, _iLowerSpecColIndex].Text.Trim();
            string sUSL = this.bsprData.ActiveSheet.Cells[e.Row, _iUpperSpecColIndex].Text.Trim();
            string sTarget = this.bsprData.ActiveSheet.Cells[e.Row, _iTargetColIndex].Text.Trim();

            string sUCL = this.bsprData.ActiveSheet.Cells[e.Row, _iUpperControlColIndex].Text.Trim();
            string sLCL = this.bsprData.ActiveSheet.Cells[e.Row, _iLowerControlColIndex].Text.Trim();

            string sRawUCL = this.bsprData.ActiveSheet.Cells[e.Row, _iRawUclColIndex].Text.Trim();
            string sRawLCL = this.bsprData.ActiveSheet.Cells[e.Row, _iRawLclColIndex].Text.Trim();

            #region usl & ucl(raw,mean)
            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sUSL.Length > 0 && sUCL.Length > 0)
                {
                    dUpper = double.Parse(sUSL);
                    dLower = double.Parse(sUCL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "USL", "MEAN UCL" });
                    }
                }
            }

            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sUSL.Length > 0 && sRawUCL.Length > 0)
                {
                    dUpper = double.Parse(sUSL);
                    dLower = double.Parse(sRawUCL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "USL", "RAW UCL" });
                    }
                }
            }
            #endregion

            #region lsl & lcl(raw,mean)
            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sLSL.Length > 0 && sLCL.Length > 0)
                {
                    dUpper = double.Parse(sLCL);
                    dLower = double.Parse(sLSL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "MEAN LCL", "LSL" });
                    }
                }
            }
            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sLSL.Length > 0 && sRawLCL.Length > 0)
                {
                    dUpper = double.Parse(sRawLCL);
                    dLower = double.Parse(sLSL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "RAW LCL", "LSL" });
                    }
                }
            }
            #endregion

            #region lsl & ucl(raw,mean)
            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sLSL.Length > 0 && sUCL.Length > 0)
                {
                    dUpper = double.Parse(sUCL);
                    dLower = double.Parse(sLSL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "MEAN UCL", "LSL" });
                    }
                }
            }
            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sLSL.Length > 0 && sRawUCL.Length > 0)
                {
                    dUpper = double.Parse(sRawUCL);
                    dLower = double.Parse(sLSL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "RAW UCL", "LSL" });
                    }
                }
            }

            #endregion

            #region usl & lcl(raw,mean)
            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sUSL.Length > 0 && sLCL.Length > 0)
                {
                    dUpper = double.Parse(sUSL);
                    dLower = double.Parse(sLCL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "USL", "MEAN LCL" });
                    }
                }
            }

            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sUSL.Length > 0 && sRawLCL.Length > 0)
                {
                    dUpper = double.Parse(sUSL);
                    dLower = double.Parse(sRawLCL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "USL", "RAW LCL" });
                    }
                }
            }
            #endregion

            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sUSL.Length > 0 && sLSL.Length > 0)
                {
                    dUpper = double.Parse(sUSL);
                    dLower = double.Parse(sLSL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "USL", "LSL" });
                    }
                    else if (sTarget.Length == 0)
                    {
                        double dCenter = (dUpper + dLower) / 2;
                        this.bsprData.ActiveSheet.Cells[e.Row, _iTargetColIndex].Text = dCenter.ToString();
                    }

                }
            }
            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sTarget.Length > 0)
                {
                    double dCenter = double.Parse(sTarget);
                    if (sLSL.Length > 0)
                    {
                        dLower = double.Parse(sLSL);
                        if (dCenter < dLower)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "Target", "LSL" });
                        }
                    }
                    if (sUSL.Length > 0)
                    {
                        dUpper = double.Parse(sUSL);
                        if (dCenter > dUpper)
                        {
                            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "Target", "USL" });
                        }
                    }
                }
            }
            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sRawUCL.Length > 0 && sRawLCL.Length > 0)
                {
                    dUpper = double.Parse(sRawUCL);
                    dLower = double.Parse(sRawLCL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "Raw UCL", "Raw LCL" });
                    }
                }
            }

            if (string.IsNullOrEmpty(sErrMsg))
            {
                if (sUCL.Length > 0 && sLCL.Length > 0)
                {
                    dUpper = double.Parse(sUCL);
                    dLower = double.Parse(sLCL);

                    if (dUpper < dLower)
                    {
                        sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "Mean UCL", "Mean LCL" });
                    }
                }
            }

            if (sErrMsg.Length > 0)
            {
                e.View.CancelCellEditing();
                this._bsprDataValidate = false;
                MSGHandler.DisplayMessage(MSGType.Information, sErrMsg);
            }
        }

        public void bsprData_LeaveCell(object sender, FarPoint.Win.Spread.LeaveCellEventArgs e)
        {
            this._bsprDataValidate = true;
        }


        void mi_Click(object sender, EventArgs e)
        {
            if (llstTraceCondition["EQP_ID"] == null || string.IsNullOrEmpty(llstTraceCondition["EQP_ID"].ToString()))
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[] { "EQP ID" }, null);
                return;
            }

            if (llstTraceCondition["MODULE_ID"] == null || string.IsNullOrEmpty(llstTraceCondition["MODULE_ID"].ToString()))
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[] { "Module ID" }, null);
                return;
            }

            if (llstTraceCondition["DCP_ID"] == null || string.IsNullOrEmpty(llstTraceCondition["DCP_ID"].ToString()))
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_CANT_DRAW_TRACE_CHART", new string[] { "DCP ID" }, null);
                return;
            }

            if (linkTraceDataViewEventPopup != null)
            {
                linkTraceDataViewEventPopup(sender, e, llstTraceCondition);
            }
            else
            {
                this.SendMessage("TRACE_DATA", true, llstTraceCondition, 0);
            }
        }
    }
}