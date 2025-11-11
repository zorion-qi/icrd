using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.Page.Common;
using BISTel.eSPC.Custom.Page.Common.Class;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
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

namespace BISTel.eSPC.Custom.Page.Report
{
    public partial class ModelRuningSummary : BasePageUCtrl
    {

        #region ::Field
        private string _chartType = "FDC";
        private MultiLanguageHandler _mlthandler;
        private string _sConditionSite = string.Empty;
        private string _sConditionFab = string.Empty;
        private DateTime _startTime = new DateTime();
        private DateTime _endTime = new DateTime();

        private Initialization _Initialization;
        private eSPCCustomWebService.eSPCCustomWebService _ws = null;
        private LinkedList _searchDetailParam = new LinkedList();
        private LinkedList _lnklstSearchCondition = new LinkedList();

        private int _iDetailSelectColIndex = -1;
        private int _iDetailChartIdColIndex = -1;
        private int _iDetailModelRawIdColIndex = -1;
        private int _iDetailEqpIdColIndex = -1;
        private int _iDetailMainYNColIndex = -1;
        private int _iDetailModuleIdColIndex = -1;
        private int _iDetailParamterAliasColIndex = -1;
        private int _iDetailProductIdColIndex = -1;
        private int _iDetailRecipeIdColIndex = -1;
        private int _iDetailStepIdColIndex = -1;
        private string _groupLevel;
        private LinkedList _llCondition;
        private string _showContextRuleYN = "N";
        private DataSet _ds_ContextRule;

        #endregion

        public ModelRuningSummary()
        {
            InitializeComponent();
        }

        #region ::Override
        /// <summary>
        /// 初始化
        /// </summary>
        public override void PageInit()
        {
            this.InitializePage();
            this.InitializeDataButton();
            this.InitializeDetailDataButton();
            this.InitializeBSpread();
            this.InitializeDetailBSpread();
            this.loadSummaryLevelItem();
            this.InitializeVariable();
        }

        /// <summary>
        /// Condition查询
        /// </summary>
        /// <param name="llCondition"></param>
        public override void PageSearch(LinkedList llCondition)
        {
            try
            {
                //点击查询
                _sConditionSite = string.Empty;
                _sConditionFab = string.Empty;
                string line = string.Empty;
                string area = string.Empty;

                bool hasPermission = true;

                if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_AREA))
                {
                    DataTable selectedLineInfos = (DataTable)llCondition[CustomDefine.CONDITION_SEARCH_KEY_LINE];
                    DataTable selectedAreaInfos = (DataTable)llCondition[CustomDefine.CONDITION_SEARCH_KEY_AREA];

                    foreach (DataRow selectedAreaInfo in selectedAreaInfos.Rows)
                    {
                        area = selectedAreaInfo[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
                        string lineRawId = selectedAreaInfo[CustomDefine.CONDITION_SEARCH_KEY_LINE].ToString();

                        DataRow[] selectedLineInfo = selectedLineInfos.Select(Definition.CONDITION_SEARCH_KEY_VALUEDATA + " = " + lineRawId);
                        if (selectedLineInfo.Length == 0)
                        {
                            continue;
                        }

                        line = selectedLineInfo[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
                        _sConditionSite = selectedLineInfo[0][CustomDefine.CONDITION_SEARCH_KEY_SITE].ToString();
                        _sConditionFab = selectedLineInfo[0][CustomDefine.CONDITION_SEARCH_KEY_FAB].ToString();

                        hasPermission = UserAuthorityHandler.isAvailableFunction(Definition.APPLICATION_NAME, true, this.FunctionName, base.sessionData.UserId, _sConditionSite, _sConditionFab, line, area);
                        if (!hasPermission)
                        {
                            break;
                        }
                    }
                }
                else if (llCondition.Contains(CustomDefine.CONDITION_SEARCH_KEY_LINE))
                {
                    DataTable selectedLineInfos = (DataTable)llCondition[CustomDefine.CONDITION_SEARCH_KEY_LINE];

                    foreach (DataRow selectedLineInfo in selectedLineInfos.Rows)
                    {
                        line = selectedLineInfo[Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
                        _sConditionSite = selectedLineInfo[CustomDefine.CONDITION_SEARCH_KEY_SITE].ToString();
                        _sConditionFab = selectedLineInfo[CustomDefine.CONDITION_SEARCH_KEY_FAB].ToString();

                        hasPermission = UserAuthorityHandler.isAvailableFunction(Definition.APPLICATION_NAME, true, this.FunctionName, base.sessionData.UserId, _sConditionSite, _sConditionFab, line, area);
                        if (!hasPermission)
                        {
                            break;
                        }
                    }
                }

                if (!hasPermission)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(Definition.MSG_KEY_GENERAL_NOT_ENOUGHT_SUFFICIENT), null, null, true);
                    return;
                }


                DataTable dt_ChartType = (DataTable)llCondition[CustomDefine.CONDITION_SEARCH_KEY_CHART_TYPE];

                this._chartType = dt_ChartType.Rows[0][Definition.CONDITION_SEARCH_KEY_VALUEDATA].ToString();
                //loadSummaryLevelItem();

                ApplyAuthory(this.bbtnChartList, _sConditionSite, _sConditionFab, line, area);
                ApplyAuthory(this.bbtnWaferList, _sConditionSite, _sConditionFab, line, area);
                ApplyAuthory(this.bbtnLotList, _sConditionSite, _sConditionFab, line, area);

                _llCondition = llCondition;
                this.ClickSearchButton(llCondition);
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

        #endregion

        #region ::Initialization
        /// <summary>
        /// 初始化Page
        /// </summary>
        private void InitializePage()
        {
            GlobalDefinition.IsDeveloping = true;
            base.KeyOfPage = this.GetType().FullName;

            this._Initialization = new Initialization();
            this._Initialization.InitializePath();
            this._mlthandler = MultiLanguageHandler.getInstance();
            if (this._ws == null)
            {
                this._ws = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();
            }
            _ws.Timeout = CustomDefine.WEBSERVICE_TIMEOUT;
        }

        private void InitializeVariable()
        {
            DataSet ds = _ws.GetCodeData(CustomDefine.CODE_CONFIG_MODELING_STATUS);
            if (DSUtil.CheckRowCount(ds))
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string code = ds.Tables[0].Rows[i][Definition.VARIABLE_CODE].ToString();
                    string name = ds.Tables[0].Rows[i][Definition.VARIABLE_NAME].ToString();

                    if (CustomDefine.MODELING_STATUS_SHOW_CONTEXT_RULE_YN.Equals(code))
                    {
                        this._showContextRuleYN = name;
                    }
                }
            }
        }

        private void loadSummaryLevelItem()
        {
            bcboSummaryLevel.Items.Clear();
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_AREA);
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_MODEL);
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_EQP);
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_CHAMBER);
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_RECIPE);

            //if (CustomDefine.CHART_TYPE_SPC.Equals(_chartType))
            //{
            //    bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_SPC_MODEL_GROUP);
            //}

            bcboSummaryLevel.SelectedItem = CustomDefine.CHART_SUMMARY_LEVEL_AREA;
        }

        /// <summary>
        /// 初始化按钮
        /// </summary>
        private void InitializeDataButton()
        {
            this._Initialization.InitializeButtonList(this.bbtnWaferList, ref bsprWaferData, CustomDefine.PAGE_KEY_MODEL_RUNING_UC, CustomDefine.BUTTONLIST_MODEL_RUNING_SUMMARY, this.sessionData);
            this._Initialization.InitializeButtonList(this.bbtnLotList, ref bsprLotData, CustomDefine.PAGE_KEY_MODEL_RUNING_UC, CustomDefine.BUTTONLIST_MODEL_RUNING_SUMMARY, this.sessionData);
            //按钮权限
            base.ApplyAuthory(this.bbtnWaferList);
            base.ApplyAuthory(this.bbtnLotList);
        }

        /// <summary>
        /// 初始化Spread
        /// </summary>
        private void InitializeBSpread()
        {
            this._Initialization.InitializeColumnHeader(ref bsprWaferData, CustomDefine.PAGE_KEY_MODEL_RUNING_UC, false, CustomDefine.PAGE_KEY_MODEL_RUNING_DETAIL_KEY);
            this._Initialization.InitializeColumnHeader(ref bsprLotData, CustomDefine.PAGE_KEY_MODEL_RUNING_UC, false, CustomDefine.PAGE_KEY_MODEL_RUNING_DETAIL_KEY);
            this.bsprLotData.IsCellCopy = true;
        }

        private void InitializeDetailDataButton(string chartType = CustomDefine.CHART_TYPE_FDC)
        {
            if (CustomDefine.CHART_TYPE_FDC.Equals(chartType))
            {
                this._Initialization.InitializeButtonList(this.bbtnChartList, ref bsprChartData, CustomDefine.PAGE_KEY_MODEL_RUNING_UC, CustomDefine.BUTTONLIST_MODEL_RUNING_SUMMARY_FDC, this.sessionData);

            }
            else
            {
                this._Initialization.InitializeButtonList(this.bbtnChartList, ref bsprChartData, CustomDefine.PAGE_KEY_MODEL_RUNING_UC, CustomDefine.BUTTONLIST_MODEL_RUNING_SUMMARY_SPC, this.sessionData);

            }
            base.ApplyAuthory(this.bbtnChartList);
        }

        private void InitializeDetailBSpread(string chartType = CustomDefine.CHART_TYPE_FDC)
        {
            bsprChartData.ClearData();
            bsprChartData.ClearHead();

            if (CustomDefine.CHART_TYPE_FDC.Equals(chartType))
            {
                SortedList slColumnIndex = this._Initialization.InitializeColumnHeader(ref bsprChartData, CustomDefine.PAGE_KEY_MODEL_RUNING_UC, false, CustomDefine.PAGE_KEY_MODEL_RUNING_FDC_KEY);
                _iDetailSelectColIndex = (int)slColumnIndex[GetMultiLanguageValue(Definition.COL_HEADER_KEY_V_SELECT)];
                _iDetailEqpIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("EQP_ID")];
                _iDetailModuleIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("MODULE_ID")];
                _iDetailChartIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("CHART_ID")];
                _iDetailParamterAliasColIndex = (int)slColumnIndex[GetMultiLanguageValue("PARAMETER_ALIAS")];
                _iDetailProductIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("PRODUCT_ID")];
                _iDetailRecipeIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("RECIPE_ID")];
                _iDetailStepIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("STEP_ID")];
            }
            else
            {
                SortedList slColumnIndex = this._Initialization.InitializeColumnHeader(ref bsprChartData, CustomDefine.PAGE_KEY_MODEL_RUNING_UC, false, CustomDefine.PAGE_KEY_MODEL_RUNING_SPC_KEY);
                _iDetailSelectColIndex = (int)slColumnIndex[GetMultiLanguageValue(Definition.COL_HEADER_KEY_V_SELECT)];
                _iDetailChartIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("CHART_ID")];
                _iDetailParamterAliasColIndex = (int)slColumnIndex[GetMultiLanguageValue("PARAMETER_ALIAS")];
                _iDetailMainYNColIndex = (int)slColumnIndex[GetMultiLanguageValue("MAIN_YN")];
            }
            this.bsprChartData.IsCellCopy = true;
        }
        #endregion

        #region ::Functions

        private string GetMultiLanguageValue(string item)
        {
            string val = MultiLanguageHandler.getInstance().GetVariable(item);
            if (val == null)
            {
                val = item;
            }
            return val;
        }

        private string GetSummaryLevel()
        {
            string val = string.Empty;
            object sel = this.bcboSummaryLevel.SelectedItem;

            if (CustomDefine.CHART_SUMMARY_LEVEL_EQP.Equals(sel))
            {
                val = Definition.TYPE_DISPLAY_EQP_ID;
            }
            else if (CustomDefine.CHART_SUMMARY_LEVEL_MODEL.Equals(sel))
            {
                val = Definition.CONDITION_KEY_EQP_MODEL;
            }
            else if (CustomDefine.CHART_SUMMARY_LEVEL_CHAMBER.Equals(sel))
            {
                val = Definition.COL_CHAMBER;
            }
            else if (CustomDefine.CHART_SUMMARY_LEVEL_RECIPE.Equals(sel))
            {
                val = Definition.COL_RECIPE_ID;
            }
            else if (CustomDefine.CHART_SUMMARY_LEVEL_SPC_MODEL_GROUP.Equals(sel))
            {
                val = CustomDefine.CHART_SUMMARY_LEVEL_MODEL_GROUP;
            }
            else
            {
                val = sel.ToString();
            }

            return val;
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="llstData"></param>
        private void ClickSearchButton(LinkedList llstData, bool searchChartYN = true)
        {

            try
            {
                base.MsgShow(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_SEARCHING_DATA));
                this.btChartSummaryData.ChartClear();
                this.bsprWaferData.ClearData();
                this.bsprLotData.ClearData();
                if (searchChartYN)
                {
                    this.InitializeDetailDataButton(this._chartType);
                    this.InitializeDetailBSpread(this._chartType);
                }
                this._lnklstSearchCondition = llstData;

                LinkedList searchParam = new LinkedList();

                DataTable dt_Type = new DataTable();

                dt_Type = (DataTable)llstData[CustomDefine.CONDITION_SEARCH_KEY_TYPE];

                string mGroupName = dt_Type.Rows[0][Definition.CONDITION_SEARCH_KEY_VALUEDATA].ToString();

                ArrayList selectedItemList = new ArrayList();

                if (mGroupName.Equals(Definition.FCONDITION_CD_LINE))
                {
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_LINE);
                    searchParam.Add(Definition.CONDITION_KEY_TYPE, Definition.TYPE_DISPLAY_LINE);
                }

                if (mGroupName.Equals(Definition.FCONDITION_CD_AREA))
                {
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_AREA);
                    searchParam.Add(Definition.CONDITION_KEY_TYPE, Definition.TYPE_DISPLAY_AREA);
                }

                if (mGroupName.Equals(Definition.FCONDITION_CD_EQP_MODEL))
                {
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_AREA);
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_EQPMODEL);
                    searchParam.Add(Definition.CONDITION_KEY_TYPE, Definition.TYPE_DISPLAY_EQP_MODEL);
                }

                if (mGroupName.Equals(Definition.FCONDITION_CD_EQP_ID))
                {
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_AREA);
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_EQPMODEL);
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_EQP);
                    searchParam.Add(Definition.CONDITION_KEY_TYPE, Definition.TYPE_DISPLAY_EQP_ID);
                }

                if (mGroupName.Equals(Definition.FCONDITION_CD_MODULE_ID))
                {
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_AREA);
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_EQPMODEL);
                    selectedItemList.Add(CustomDefine.CONDITION_SEARCH_KEY_EQP);
                    searchParam.Add(Definition.CONDITION_KEY_TYPE, Definition.FCONDITION_CD_MODULE_ID);
                }
                bool Selected = true;
                foreach (string selectedItem in selectedItemList)
                {
                    if (llstData[selectedItem] != null)
                    {
                        string addKey = string.Empty;
                        ArrayList selectedValue = this.GetSelectedKey((DataTable)llstData[selectedItem], Definition.CONDITION_SEARCH_KEY_VALUEDATA);
                        if (selectedItem.Equals(CustomDefine.CONDITION_SEARCH_KEY_LINE))
                        {
                            addKey = Definition.CONDITION_KEY_LINE_RAWID;
                        }
                        else if (selectedItem.Equals(CustomDefine.CONDITION_SEARCH_KEY_AREA))
                        {
                            addKey = Definition.CONDITION_KEY_AREA_RAWID;
                        }
                        else if (selectedItem.Equals(CustomDefine.CONDITION_SEARCH_KEY_EQPMODEL))
                        {
                            addKey = Definition.CONDITION_KEY_EQP_MODEL;
                        }
                        else if (selectedItem.Equals(CustomDefine.CONDITION_SEARCH_KEY_EQP))
                        {
                            addKey = Definition.CONDITION_KEY_EQP_ID;
                        }
                        else if (selectedItem.Equals(CustomDefine.CONDITION_SEARCH_KEY_MODULE))
                        {
                            addKey = Definition.CONDITION_KEY_MODULE_ID;
                        }
                        else
                        {
                            continue;
                        }

                        if (selectedValue.Count <= 0)
                        {
                            Selected = false;
                        }

                        searchParam.Add(addKey, selectedValue);
                    }
                    else
                    {
                        Selected = false;
                    }
                }

                if (Selected)
                {
                    DataTable dtStartTime = (DataTable)llstData[Definition.CONDITION_SEARCH_KEY_FROMDATE];
                    DataTable dtEndTime = (DataTable)llstData[Definition.CONDITION_SEARCH_KEY_TODATE];

                    this._startTime = (DateTime)dtStartTime.Rows[0][Definition.CONDITION_SEARCH_KEY_DATETIME_VALUEDATA];
                    this._endTime = (DateTime)dtEndTime.Rows[0][Definition.CONDITION_SEARCH_KEY_DATETIME_VALUEDATA];

                    searchParam.Add(Definition.CONDITION_KEY_START_DTTS, this._startTime);
                    searchParam.Add(Definition.CONDITION_KEY_END_DTTS, this._endTime);

                    this._groupLevel = GetSummaryLevel();
                    searchParam.Add(CustomDefine.CONDITION_SEARCH_KEY_GROUP_LEVEL, this._groupLevel);
                    DataSet ds_group = new DataSet(), ds_chart = new DataSet(), ds_lot = new DataSet(), ds_wafer = new DataSet(), ds_final = new DataSet();
                    if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                    {
                        ds_final = TraceModelQueryMultiThreadHandle(searchParam, searchChartYN);
                    }
                    else
                    {
                        ds_final = SPCModelQueryMultiThreadHandle(searchParam, searchChartYN);
                    }


                    if (DSUtil.CheckRowCount(ds_final))
                    {
                        ds_group.Tables.Add(ds_final.Tables["DT_GROUP"].Copy());
                        if (searchChartYN)
                            ds_chart.Tables.Add(ds_final.Tables["DT_CHART"].Copy());
                        ds_lot.Tables.Add(ds_final.Tables["DT_LOT"].Copy());
                        ds_wafer.Tables.Add(ds_final.Tables["DT_WAFER"].Copy());
                    }

                    if (!DSUtil.CheckRowCount(ds_group))
                    {
                        base.MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                        return;
                    }

                    Bar oocSummaryBarInfo = new Bar();
                    Bar oosSummaryBarInfo = new Bar();
                    oocSummaryBarInfo.Marks.Style = MarksStyles.Value;
                    oocSummaryBarInfo.Marks.Visible = true;
                    oocSummaryBarInfo.Title = "OOC";
                    oocSummaryBarInfo.ShowInLegend = true;
                    oocSummaryBarInfo.Color = Color.Yellow;

                    oosSummaryBarInfo.Marks.Style = MarksStyles.Value;
                    oosSummaryBarInfo.Marks.Visible = true;
                    oosSummaryBarInfo.Title = "OOS";
                    oosSummaryBarInfo.ShowInLegend = true;
                    oosSummaryBarInfo.Color = Color.Red;

                    for (int i = 0; i < ds_group.Tables[0].Rows.Count; i++)
                    {
                        oocSummaryBarInfo.Add(Double.Parse(ds_group.Tables[0].Rows[i]["OOC"].ToString()), ds_group.Tables[0].Rows[i]["GROUP_LEVEL"].ToString());
                        oosSummaryBarInfo.Add(Double.Parse(ds_group.Tables[0].Rows[i]["OOS"].ToString()), ds_group.Tables[0].Rows[i]["GROUP_LEVEL"].ToString());
                    }

                    btChartSummaryData.Series.Add(oocSummaryBarInfo);
                    btChartSummaryData.Series.Add(oosSummaryBarInfo);
                    if (searchChartYN)
                        bsprChartData.DataSet = ds_chart;
                    bsprLotData.DataSet = ds_lot;
                    bsprWaferData.DataSet = ds_wafer;


                }
                else
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                }
            }
            catch (Exception ex)
            {
                base.MsgClose();
                MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
            }
        }

        private DataSet TraceModelQueryMultiThreadHandle(LinkedList searchParam, bool searchChartYN = true)
        {
            DataSet dsReturn = new DataSet();
            List<Task<DataTable>> lstTask = new List<Task<DataTable>>();
            try
            {
                Task<DataTable> task_group = Task.Run(() =>
                {
                    DataTable dt = new DataTable();
                    LinkedList llst = new LinkedList();
                    llst.SetSerialData(searchParam.GetSerialData());
                    DataSet ds = _ws.GetTraceModelRuningSummary(llst.GetSerialData());
                    if (DSUtil.CheckRowCount(ds))
                    {
                        dt = ds.Tables[0].Copy();
                        dt.TableName = "DT_GROUP";
                    }
                    return dt;
                });

                lstTask.Add(task_group);

                if (searchChartYN)
                {
                    Task<DataTable> task_chart = Task.Run(() =>
                    {
                        DataTable dt = new DataTable();
                        LinkedList llst = new LinkedList();
                        llst.SetSerialData(searchParam.GetSerialData());
                        DataSet ds = _ws.GetTraceModelDetailRuningSummary(llst.GetSerialData());
                        if (DSUtil.CheckRowCount(ds))
                        {
                            dt = ds.Tables[0].Copy();
                            dt.TableName = "DT_CHART";
                        }
                        return dt;
                    });
                    lstTask.Add(task_chart);
                }

                Task<DataTable> task_lot = Task.Run(() =>
                {
                    DataTable dt = new DataTable();
                    LinkedList llst = new LinkedList();
                    llst.SetSerialData(searchParam.GetSerialData());
                    llst.Add("DATA_TYPE", "LOT_ID");
                    DataSet ds = _ws.GetTraceModelDetailLOWRuningSummary(llst.GetSerialData());
                    if (DSUtil.CheckRowCount(ds))
                    {
                        dt = ds.Tables[0].Copy();
                        dt.TableName = "DT_LOT";
                    }
                    return dt;
                });
                lstTask.Add(task_lot);

                Task<DataTable> task_wafer = Task.Run(() =>
                {
                    DataTable dt = new DataTable();
                    LinkedList llst = new LinkedList();
                    llst.SetSerialData(searchParam.GetSerialData());
                    llst.Add("DATA_TYPE", "LOT_ID,SUBSTRATE_ID");
                    DataSet ds = _ws.GetTraceModelDetailLOWRuningSummary(llst.GetSerialData());
                    if (DSUtil.CheckRowCount(ds))
                    {
                        dt = ds.Tables[0].Copy();
                        dt.TableName = "DT_WAFER";
                    }
                    return dt;
                });
                lstTask.Add(task_wafer);

                lock (lstTask)
                {
                    Task.WaitAll(lstTask.ToArray());
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                throw ex;
            }
            finally
            {
                for (int s = 0; s < lstTask.Count; s++)
                {
                    if (lstTask[s].Status != TaskStatus.Faulted && lstTask[s].Result != null)
                    {
                        string tableName = lstTask[s].Result.TableName;
                        if (dsReturn.Tables.Contains(tableName))
                        {
                            dsReturn.Tables[tableName].Merge(lstTask[s].Result);
                        }
                        else
                        {
                            dsReturn.Tables.Add(lstTask[s].Result);
                        }
                    }

                    lstTask[s].Dispose();
                    lstTask[s] = null;
                }

                lstTask.Clear();
                lstTask = null;
            }
            return dsReturn;
        }

        private DataSet SPCModelQueryMultiThreadHandle(LinkedList searchParam, bool searchChartYN = true)
        {
            DataSet dsReturn = new DataSet();
            List<Task<DataTable>> lstTask = new List<Task<DataTable>>();
            try
            {
                DataSet modelConfig = _ws.IsExistSpcModelConfigInfoByOoc(searchParam.GetSerialData());

                if (!DSUtil.CheckRowCount(modelConfig))
                {
                    return dsReturn;
                }
                
                if (searchChartYN)
                {
                    Task<DataTable> task_chart = Task.Run(() =>
                    {
                        DataTable dt = new DataTable();
                        DataSet dsReturn_tmp = new DataSet();
                        List<Task<DataTable>> lstTaskTmp = new List<Task<DataTable>>();

                        try
                        {
                            Task<DataTable> task_chart_data = Task.Run(() =>
                            {
                                DataTable dt_tmp = new DataTable();
                                DataSet ds = _ws.GetSpcModelDetailRuningSummary(searchParam.GetSerialData());
                                if (DSUtil.CheckRowCount(ds))
                                {
                                    dt_tmp = ds.Tables[0].Copy();
                                    dt_tmp.TableName = "DT_CHART";
                                }
                                return dt_tmp;
                            });
                            lstTaskTmp.Add(task_chart_data);

                            if ("Y".Equals(this._showContextRuleYN))
                            {
                                Task<DataTable> task_context_data = Task.Run(() =>
                                {
                                    DataTable dt_tmp = new DataTable();
                                    DataSet ds = _ws.GetSpcContextInfoByOoc(searchParam.GetSerialData());
                                    if (DSUtil.CheckRowCount(ds))
                                    {
                                        dt_tmp = ds.Tables[0].Copy();
                                        var groups = (from row in dt_tmp.AsEnumerable()
                                                      group row by row.Field<Decimal>("RAWID").ToString() into g
                                                      select new
                                                      {
                                                          RAWID = g.Key,
                                                          CONTEXT_INFO = string.Join(",", g.Select(r => $"{r.Field<string>("CONTEXT_KEY")}:{r.Field<string>("CONTEXT_VALUE")}").ToList())
                                                      }).ToList();
                                        dt_tmp = DataTableExtend.ToDataTable(groups);
                                        dt_tmp.TableName = "DT_CONTEXT";
                                    }
                                    return dt_tmp;
                                });

                                lstTaskTmp.Add(task_context_data);
                            }

                            Task<DataTable> task_wafer_count = Task.Run(() =>
                            {
                                DataTable dt_tmp = new DataTable();
                                DataSet ds = _ws.GetSPCModelWaferCount(searchParam.GetSerialData());
                                if (DSUtil.CheckRowCount(ds))
                                {
                                    dt_tmp = ds.Tables[0].Copy();
                                    dt_tmp.TableName = "DT_WAFER_COUNT";
                                }
                                return dt_tmp;
                            });
                            lstTaskTmp.Add(task_wafer_count);

                            lock (lstTaskTmp)
                            {
                                Task.WaitAll(lstTaskTmp.ToArray());
                            }
                        }
                        catch (Exception ex)
                        {
                            LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                            throw ex;
                        }
                        finally
                        {
                            for (int s = 0; s < lstTaskTmp.Count; s++)
                            {
                                if (lstTaskTmp[s].Status != TaskStatus.Faulted && lstTaskTmp[s].Result != null)
                                {
                                    string tableName = lstTaskTmp[s].Result.TableName;
                                    if (dsReturn_tmp.Tables.Contains(tableName))
                                    {
                                        dsReturn_tmp.Tables[tableName].Merge(lstTaskTmp[s].Result);
                                    }
                                    else
                                    {
                                        dsReturn_tmp.Tables.Add(lstTaskTmp[s].Result);
                                    }
                                }
                                lstTaskTmp[s].Dispose();
                                lstTaskTmp[s] = null;
                            }

                            lstTaskTmp.Clear();
                            lstTaskTmp = null;
                        }

                        if (DSUtil.CheckRowCount(dsReturn_tmp))
                        {
                            if ("Y".Equals(this._showContextRuleYN))
                            {
                                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "MERGE", "MergeSPCModelWaferCount Start.");
                                var finalDt = (from a in dsReturn_tmp.Tables["DT_CHART"].AsEnumerable()
                                               join b in dsReturn_tmp.Tables["DT_WAFER_COUNT"].AsEnumerable()
                                               on a.Field<Decimal>("RAWID").ToString() equals b.Field<Decimal>("MODEL_CONFIG_RAWID").ToString()
                                               join c in dsReturn_tmp.Tables["DT_CONTEXT"].AsEnumerable()
                                               on a.Field<Decimal>("RAWID").ToString() equals c.Field<String>("RAWID")
                                               select new
                                               {
                                                   RAWID = a["RAWID"],
                                                   SPC_MODEL_NAME = a["SPC_MODEL_NAME"],
                                                   PARAM_ALIAS = a["PARAM_ALIAS"],
                                                   MAIN_YN = a["MAIN_YN"],
                                                   CONTEXT = c["CONTEXT_INFO"],
                                                   GROUP_LEVEL = a["GROUP_LEVEL"],
                                                   OOC_COUNT = a["OOC_COUNT"],
                                                   OOS_COUNT = a["OOS_COUNT"],
                                                   OOC_OOS_COUNT = a["OOC_OOS_COUNT"],
                                                   WAFER_COUNT = b["WAFER_COUNT"],
                                                   OOC_RATIO = b == null ? "0" : Math.Round(double.Parse(a["OOC_COUNT"].ToString()) * 100 / double.Parse(b["WAFER_COUNT"].ToString()), 2) + "%",
                                                   OOS_RATIO = b == null ? "0" : Math.Round(double.Parse(a["OOS_COUNT"].ToString()) * 100 / double.Parse(b["WAFER_COUNT"].ToString()), 2) + "%",
                                                   OOC_OOS_RATIO = b == null ? "0" : Math.Round(double.Parse(a["OOC_OOS_COUNT"].ToString()) * 100 / double.Parse(b["WAFER_COUNT"].ToString()), 2) + "%",
                                               }).ToList();
                                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "MERGE", "MergeSPCModelWaferCount End.");
                                dt = DataTableExtend.ToDataTable(finalDt);
                                dt.TableName = "DT_CHART";
                            }
                            else
                            {
                                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "MERGE", "MergeSPCModelWaferCount Start.");
                                var finalDt = (from a in dsReturn_tmp.Tables["DT_CHART"].AsEnumerable()
                                               join b in dsReturn_tmp.Tables["DT_WAFER_COUNT"].AsEnumerable()
                                               on a.Field<Decimal>("RAWID").ToString() equals b.Field<Decimal>("MODEL_CONFIG_RAWID").ToString()
                                               select new
                                               {
                                                   RAWID = a["RAWID"],
                                                   SPC_MODEL_NAME = a["SPC_MODEL_NAME"],
                                                   PARAM_ALIAS = a["PARAM_ALIAS"],
                                                   MAIN_YN = a["MAIN_YN"],
                                                   GROUP_LEVEL = a["GROUP_LEVEL"],
                                                   OOC_COUNT = a["OOC_COUNT"],
                                                   OOS_COUNT = a["OOS_COUNT"],
                                                   OOC_OOS_COUNT = a["OOC_OOS_COUNT"],
                                                   WAFER_COUNT = b["WAFER_COUNT"],
                                                   OOC_RATIO = b == null ? "0" : Math.Round(double.Parse(a["OOC_COUNT"].ToString()) * 100 / double.Parse(b["WAFER_COUNT"].ToString()), 2) + "%",
                                                   OOS_RATIO = b == null ? "0" : Math.Round(double.Parse(a["OOS_COUNT"].ToString()) * 100 / double.Parse(b["WAFER_COUNT"].ToString()), 2) + "%",
                                                   OOC_OOS_RATIO = b == null ? "0" : Math.Round(double.Parse(a["OOC_OOS_COUNT"].ToString()) * 100 / double.Parse(b["WAFER_COUNT"].ToString()), 2) + "%",
                                               }).ToList();
                                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "MERGE", "MergeSPCModelWaferCount End.");
                                dt = DataTableExtend.ToDataTable(finalDt);
                                dt.TableName = "DT_CHART";
                            }
                        }
                        return dt;
                    });
                    lstTask.Add(task_chart);
                }

                Task<DataTable> task_group = Task.Run(() =>
                {
                    DataTable dt = new DataTable();
                    LinkedList llst = new LinkedList();
                    llst.SetSerialData(searchParam.GetSerialData());
                    DataSet ds = _ws.GetSpcModelRuningSummary(llst.GetSerialData());
                    if (DSUtil.CheckRowCount(ds))
                    {
                        dt = ds.Tables[0].Copy();
                        dt.TableName = "DT_GROUP";
                    }
                    return dt;
                });

                lstTask.Add(task_group);

                Task<DataTable> task_lot = Task.Run(() =>
                {
                    DataTable dt = new DataTable();
                    LinkedList llst = new LinkedList();
                    llst.SetSerialData(searchParam.GetSerialData());
                    llst.Add("DATA_TYPE", "LOT_ID");
                    DataSet ds = _ws.GetSpcModelDetailLOWRuningSummary(llst.GetSerialData());
                    if (DSUtil.CheckRowCount(ds))
                    {
                        dt = ds.Tables[0].Copy();
                        dt.TableName = "DT_LOT";
                    }
                    return dt;
                });
                lstTask.Add(task_lot);

                Task<DataTable> task_wafer = Task.Run(() =>
                {
                    DataTable dt = new DataTable();
                    LinkedList llst = new LinkedList();
                    llst.SetSerialData(searchParam.GetSerialData());
                    llst.Add("DATA_TYPE", "LOT_ID,SUBSTRATE_ID");
                    DataSet ds = _ws.GetSpcModelDetailLOWRuningSummary(llst.GetSerialData());
                    if (DSUtil.CheckRowCount(ds))
                    {
                        dt = ds.Tables[0].Copy();
                        dt.TableName = "DT_WAFER";
                    }
                    return dt;
                });
                lstTask.Add(task_wafer);

                lock (lstTask)
                {
                    Task.WaitAll(lstTask.ToArray());
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                throw ex;
            }
            finally
            {
                for (int s = 0; s < lstTask.Count; s++)
                {
                    if (lstTask[s].Status != TaskStatus.Faulted && lstTask[s].Result != null)
                    {
                        string tableName = lstTask[s].Result.TableName;
                        if (dsReturn.Tables.Contains(tableName))
                        {
                            dsReturn.Tables[tableName].Merge(lstTask[s].Result);
                        }
                        else
                        {
                            dsReturn.Tables.Add(lstTask[s].Result);
                        }
                    }

                    lstTask[s].Dispose();
                    lstTask[s] = null;
                }

                lstTask.Clear();
                lstTask = null;
            }
            return dsReturn;
        }

        private ArrayList GetSelectedKey(DataTable dtSource, string columnName)
        {
            ArrayList alResult = new ArrayList();

            if (dtSource != null)
            {
                DataTable dtResult = dtSource.DefaultView.ToTable(true, columnName);

                for (int i = 0; i < dtResult.Rows.Count; i++)
                {
                    string key = dtResult.Rows[i][columnName].ToString();

                    if (!alResult.Contains(key))
                    {
                        alResult.Add(key);
                    }
                }
            }

            return alResult;
        }

        private ArrayList GetItemInfo(ref LinkedList llst, string item)
        {
            ArrayList arrayList = null;
            if (llst.Contains(item))
            {
                arrayList = (ArrayList)llst[item];
            }
            else
            {
                arrayList = new ArrayList();
                llst.Add(item, arrayList);
            }
            return arrayList;
        }

        private void ClickLinkTraceDataButton()
        {
            try
            {
                if (this.bsprChartData.ActiveSheet.RowCount == 0)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                LinkedList llst = new LinkedList();
                string eqpId = string.Empty;
                ArrayList selChartId = new ArrayList();
                for (int i = 0; i < bsprChartData.ActiveSheet.RowCount; i++)
                {
                    if (bsprChartData.ActiveSheet.Cells[i, _iDetailModuleIdColIndex].Value != null)
                    {
                        if (bsprChartData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value != null)
                        {
                            string check = bsprChartData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value.ToString();
                            if (check.ToUpper().Equals("TRUE"))
                            {
                                string chartId = bsprChartData.ActiveSheet.Cells[i, _iDetailChartIdColIndex].Value.ToString();
                                if (!selChartId.Contains(chartId))
                                {
                                    selChartId.Add(chartId);
                                }

                                if (llst.Count <= 0)
                                {
                                    eqpId = bsprChartData.ActiveSheet.Cells[i, _iDetailEqpIdColIndex].Value.ToString();
                                    llst.Add("EQP_MODULE_ID", bsprChartData.ActiveSheet.Cells[i, _iDetailModuleIdColIndex].Value.ToString());
                                    llst.Add("EQP_PARAM_ALIAS", bsprChartData.ActiveSheet.Cells[i, _iDetailParamterAliasColIndex].Value.ToString());
                                    llst.Add("PRODUCT_ID", bsprChartData.ActiveSheet.Cells[i, _iDetailProductIdColIndex].Value.ToString());
                                    llst.Add("RECIPE_ID", bsprChartData.ActiveSheet.Cells[i, _iDetailRecipeIdColIndex].Value.ToString());
                                    llst.Add("STEP_ID", bsprChartData.ActiveSheet.Cells[i, _iDetailStepIdColIndex].Value.ToString());
                                }
                            }
                        }
                    }
                }

                if (selChartId.Count <= 0)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                if (selChartId.Count > 1)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ALLOW_SINGLE_ONE), "FDC Chart"));
                    return;
                }


                //查找时间最近的一笔数据
                DataSet ds = _ws.GetLatestFaultTrxData(llst.GetSerialData());

                if (!DSUtil.CheckRowCount(ds))
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                //Link Trace Data
                LinkedList pageInfo = new LinkedList();
                pageInfo.Add(Definition.CONDITION_KEY_EQP_ID, eqpId);
                pageInfo.Add(Definition.CONDITION_KEY_MODULE_ID, llst["EQP_MODULE_ID"]);
                pageInfo.Add(Definition.CONDITION_KEY_DCP_ID, ds.Tables[0].Rows[0]["EQP_DCP_ID"]);
                pageInfo.Add(Definition.CONDITION_KEY_LOT_ID, ds.Tables[0].Rows[0]["LOT_ID"]);
                pageInfo.Add(Definition.CONDITION_KEY_RECIPE_ID, ds.Tables[0].Rows[0]["RECIPE_ID"]);
                pageInfo.Add(Definition.CONDITION_KEY_PARAM_ALIAS, llst["EQP_PARAM_ALIAS"]);
                pageInfo.Add(Definition.CONDITION_KEY_EVENT_DTTS, ds.Tables[0].Rows[0]["FAULT_DTTS"]);
                pageInfo.Add(Definition.CONDITION_KEY_SUBSTRATE_ID, ds.Tables[0].Rows[0]["SUBSTRATE_ID"]);
                pageInfo.Add("MESSAGE_TYPE", "SHOW_CHART_FORM_CONTEXT");
                SendMessage("TRACE_DATA", true, pageInfo, GetHashCode());

            }
            catch (Exception ex)
            {
                base.MsgClose();
            }
            finally
            {
                base.MsgClose();
            }
        }

        private void ClickLinkSPCChartButton()
        {
            try
            {
                if (this.bsprChartData.ActiveSheet.RowCount == 0)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                LinkedList llst = new LinkedList();
                ArrayList selChartId = new ArrayList();
                for (int i = 0; i < bsprChartData.ActiveSheet.RowCount; i++)
                {
                    if (bsprChartData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value != null)
                    {
                        string check = bsprChartData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value.ToString();
                        if (check.ToUpper().Equals("TRUE"))
                        {
                            string chartId = bsprChartData.ActiveSheet.Cells[i, _iDetailChartIdColIndex].Value.ToString();
                            if (!selChartId.Contains(chartId))
                            {
                                selChartId.Add(chartId);
                            }
                        }
                    }
                }

                if (selChartId.Count <= 0)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                if (selChartId.Count > 1)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ALLOW_SINGLE_ONE), "SPC Chart"));
                    return;
                }


                //查找时间最近的一笔数据
                llst.Add("MODEL_CONFIG_RAWID", selChartId[0]);
                DataSet ds = _ws.GetLatestOocTrxData(llst.GetSerialData());

                string ocapRawid = string.Empty;
                DateTime startTime = this._startTime, endTime = this._endTime;
                if (!DSUtil.CheckRowCount(ds))
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }
                else
                {
                    DateTime oocDtts = (DateTime)ds.Tables[0].Rows[0]["OOC_DTTS"];
                    ocapRawid = ds.Tables[0].Rows[0]["RAWID"].ToString();
                    startTime = oocDtts.AddHours(-12.0);
                    endTime = oocDtts.AddHours(12.0);
                }

                //Link Trace Data
                LinkedList pageInfo = new LinkedList();
                pageInfo.Add(Definition.PAGE_LINK_CODE.SPC_MODEL_RAWID, selChartId[0]);
                pageInfo.Add(Definition.PAGE_LINK_CODE.SPC_OCAP_RAWID, ocapRawid);
                pageInfo.Add(Definition.PAGE_LINK_CODE.START_DTTS, startTime);
                pageInfo.Add(Definition.PAGE_LINK_CODE.END_DTTS, endTime);
                pageInfo.Add(Definition.PAGE_LINK_CODE.MESSAGE_TYPE, Definition.PAGE_LINK_CODE.SHOW_SPC_CHART);
                SendMessage("SPC_CONTROL_CHART", true, pageInfo, GetHashCode());

            }
            catch (Exception ex)
            {
                base.MsgClose();
            }
            finally
            {
                base.MsgClose();
            }
        }

        #endregion

        #region ::Event

        private void bbtnDetailList_ButtonClick(string name)
        {
        }

        private void bbtnChartList_ButtonClick(string name)
        {
            try
            {
                if (name.Equals("LINK_TRACE_DATA"))
                {
                    ClickLinkTraceDataButton();
                }
                else if (name.Equals("LINK_SPC_CONTROL_CHART"))
                {
                    ClickLinkSPCChartButton();
                }
                else if (name.Equals("BTN_SPC_EXPORT"))
                {
                    this.bsprChartData.Export(false);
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

        private void bbtnWaferList_ButtonClick(string name)
        {
            try
            {
                if (name.Equals("BTN_SPC_EXPORT"))
                {
                    this.bsprWaferData.Export(false);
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

        private void bbtnLotList_ButtonClick(string name)
        {
            try
            {
                if (name.Equals("BTN_SPC_EXPORT"))
                {
                    this.bsprLotData.Export(false);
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

        private void bcboSummaryLevel_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (_llCondition != null)
                {
                    this.ClickSearchButton(_llCondition, false);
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

        #endregion
    }
}
