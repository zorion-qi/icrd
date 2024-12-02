using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.Page.Common;
using BISTel.eSPC.Custom.Page.Common.Class;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Design;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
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

namespace BISTel.eSPC.Custom.Page.Modeling
{
	public partial class ModelingStatusUC : BasePageUCtrl
	{

        #region ::Field
        private string _chartType = "FDC";
        private MultiLanguageHandler _mlthandler;
        private string _sConditionSite = string.Empty;
		private string _sConditionFab = string.Empty;
        private DateTime _startTime = DateTime.Now;
        private DateTime _endTime = DateTime.Now;

        private Initialization _Initialization;
		private eSPCCustomWebService.eSPCCustomWebService _ws = null;
        private LinkedList _lnklstSearchCondition = new LinkedList();

        private int _iSelectColIndex = -1;
        private int _iGroupItemColIndex = -1;
        private int _iGroupValueColIndex = -1;
        private int _iChartCountColIndex = -1;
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
        private int _iDetailDataCountColIndex = -1;
        private string _groupLevel;
        private LinkedList _llCondition;

        private int _showDetailCountLimit = 20000; 
        private int _fdcRefreshCountLimit = 20; 
        private int _spcRefreshCountLimit = 20;
        private int _dataCountBatch = 1000;
        private int _refreshInterval = 100;
        private string _showContextRuleYN = "N";
        private DataSet _ds_ContextRule;
        #endregion

        public ModelingStatusUC()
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
					MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(Definition.MSG_KEY_GENERAL_NOT_ENOUGHT_SUFFICIENT), null, null, true);
					return;
				}


                DataTable dt_ChartType = (DataTable)llCondition[CustomDefine.CONDITION_SEARCH_KEY_CHART_TYPE];

                this._chartType = dt_ChartType.Rows[0][Definition.CONDITION_SEARCH_KEY_VALUEDATA].ToString();
                InitializeSearchDate();
                loadSummaryLevelItem();

                ApplyAuthory(this.bbtnList, _sConditionSite, _sConditionFab, line, area);
				ApplyAuthory(this.bbtnDetailList, _sConditionSite, _sConditionFab, line, area);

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

                    if (CustomDefine.MODELING_STATUS_SHOW_DETAIL_LIMIT.Equals(code))
                    {
                        Int32.TryParse(name, out _showDetailCountLimit);
                    }

                    if (CustomDefine.MODELING_STATUS_FDC_REFRESH_COUNT_LIMIT.Equals(code))
                    {
                        Int32.TryParse(name, out _fdcRefreshCountLimit);
                    }

                    if (CustomDefine.MODELING_STATUS_SPC_REFRESH_COUNT_LIMIT.Equals(code))
                    {
                        Int32.TryParse(name, out _spcRefreshCountLimit);
                    }

                    if (CustomDefine.MODELING_STATUS_REFRESH_INTERVAL.Equals(code))
                    {
                        Int32.TryParse(name, out _refreshInterval);
                    }

                    if (CustomDefine.MODELING_STATUS_DATA_COUNT_BATCH.Equals(code))
                    {
                        Int32.TryParse(name, out _dataCountBatch);
                    }

                    if (CustomDefine.MODELING_STATUS_SHOW_CONTEXT_RULE_YN.Equals(code))
                    {
                        this._showContextRuleYN = name;
                    }
                }
            }
        }

        private void InitializeSearchDate()
        {
            this._endTime = DateTime.Now;
            this._startTime = _endTime.AddDays(-1);
        }

        private void loadSummaryLevelItem()
        {
            bcboSummaryLevel.SelectedValueChanged -= bcboSummaryLevel_SelectedValueChanged;
            bcboSummaryLevel.Items.Clear();
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_AREA);
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_MODEL);
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_EQP);
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_CHAMBER);
            bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_RECIPE);

            if (CustomDefine.CHART_TYPE_SPC.Equals(_chartType))
            {
                bcboSummaryLevel.Items.Add(CustomDefine.CHART_SUMMARY_LEVEL_SPC_MODEL_GROUP);
            }

            bcboSummaryLevel.SelectedItem = CustomDefine.CHART_SUMMARY_LEVEL_AREA;
            bcboSummaryLevel.SelectedValueChanged += bcboSummaryLevel_SelectedValueChanged;
        }

		/// <summary>
		/// 初始化按钮
		/// </summary>
		private void InitializeDataButton()
		{

			this._Initialization.InitializeButtonList(this.bbtnList, ref bsprData, CustomDefine.PAGE_KEY_MODELING_STATUS_UC, CustomDefine.BUTTONLIST_MODELING_STATUS_SUMMARY, this.sessionData);
			//按钮权限
			base.ApplyAuthory(this.bbtnList);
		}

		/// <summary>
		/// 初始化Spread
		/// </summary>
		private void InitializeBSpread()
		{
            SortedList slColumnIndex = this._Initialization.InitializeColumnHeader(ref bsprData, CustomDefine.PAGE_KEY_MODELING_STATUS_UC, false, CustomDefine.PAGE_KEY_MODELING_STATUS_KEY);
			this._Initialization.SetCheckColumnHeader(this.bsprData, 0);
			this.bsprData.IsCellCopy = true;
            string sSelectColName = MultiLanguageHandler.getInstance().GetVariable(Definition.COL_HEADER_KEY_V_SELECT);
            _iSelectColIndex = (int)slColumnIndex[sSelectColName];
            _iGroupItemColIndex = (int)slColumnIndex[GetMultiLanguageValue("GROUP_LEVEL")];
            _iGroupValueColIndex = (int)slColumnIndex[GetMultiLanguageValue("GROUP_VALUE")];
            _iChartCountColIndex = (int)slColumnIndex[GetMultiLanguageValue("CHART_COUNT")];
        }

        private void InitializeDetailDataButton(string chartType= CustomDefine.CHART_TYPE_FDC)
        {
            if (CustomDefine.CHART_TYPE_FDC.Equals(chartType))
            {
                this._Initialization.InitializeButtonList(this.bbtnDetailList, ref bsprDetailData, CustomDefine.PAGE_KEY_MODELING_STATUS_UC, CustomDefine.BUTTONLIST_MODELING_STATUS_SUMMARY_FDC, this.sessionData);
            }
            else
            {
                this._Initialization.InitializeButtonList(this.bbtnDetailList, ref bsprDetailData, CustomDefine.PAGE_KEY_MODELING_STATUS_UC, CustomDefine.BUTTONLIST_MODELING_STATUS_SUMMARY_SPC, this.sessionData);
            }
            base.ApplyAuthory(this.bbtnDetailList);
        }

        private void InitializeDetailBSpread(string chartType = CustomDefine.CHART_TYPE_FDC)
        {
            bsprDetailData.ClearData();
            bsprDetailData.ClearHead();

            if (CustomDefine.CHART_TYPE_FDC.Equals(chartType))
            {
                SortedList slColumnIndex = this._Initialization.InitializeColumnHeader(ref bsprDetailData, CustomDefine.PAGE_KEY_MODELING_STATUS_UC, false, CustomDefine.PAGE_KEY_MODELING_STATUS_FDC_KEY);
                _iDetailSelectColIndex = (int)slColumnIndex[GetMultiLanguageValue(Definition.COL_HEADER_KEY_V_SELECT)];
                _iDetailEqpIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("EQP_ID")];
                _iDetailModuleIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("MODULE_ID")];
                _iDetailChartIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("CHART_ID")];
                _iDetailParamterAliasColIndex = (int)slColumnIndex[GetMultiLanguageValue("PARAMETER_ALIAS")];
                _iDetailProductIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("PRODUCT_ID")];
                _iDetailRecipeIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("RECIPE_ID")];
                _iDetailStepIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("STEP_ID")];
                _iDetailDataCountColIndex = (int)slColumnIndex[GetMultiLanguageValue("DATA_COUNT")];
            }
            else
            {
                SortedList slColumnIndex = this._Initialization.InitializeColumnHeader(ref bsprDetailData, CustomDefine.PAGE_KEY_MODELING_STATUS_UC, false, CustomDefine.PAGE_KEY_MODELING_STATUS_SPC_KEY);
                _iDetailSelectColIndex = (int)slColumnIndex[GetMultiLanguageValue(Definition.COL_HEADER_KEY_V_SELECT)];
                _iDetailDataCountColIndex = (int)slColumnIndex[GetMultiLanguageValue("DATA_COUNT")];
                _iDetailChartIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("CHART_ID")];
                _iDetailParamterAliasColIndex = (int)slColumnIndex[GetMultiLanguageValue("PARAMETER_ALIAS")];
                _iDetailMainYNColIndex = (int)slColumnIndex[GetMultiLanguageValue("MAIN_YN")];
                _iDetailModelRawIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("MODEL_RAWID")];
            }
            this.bsprDetailData.IsCellCopy = true;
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
        private void ClickSearchButton(LinkedList llstData, bool isRefreshDetail = true)
		{

            try
            {
                base.MsgShow(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_SEARCHING_DATA));
                //EESProgressBar.ShowProgress(this, MSGHandler.GetMessage(Definition.MSG_KEY_INFO_SEARCHING_DATA), true);
                this.btChartSummaryData.ChartClear();
                this.bsprData.ClearData();
                //this.bsprDetailData.ClearData();
                if (isRefreshDetail)
                {
                    this.InitializeDetailDataButton(this._chartType);
                    this.InitializeDetailBSpread(this._chartType);
                }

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

                if (mGroupName.Equals(Definition.FCONDITION_CD_MODULE_ID) || mGroupName.Equals(CustomDefine.FCONDITION_CD_MODULE_ID))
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
                    DataSet ds = null;
                    this._groupLevel = GetSummaryLevel();
                    searchParam.Add(CustomDefine.CONDITION_SEARCH_KEY_MODULE_TYPE, mGroupName);
                    searchParam.Add(CustomDefine.CONDITION_SEARCH_KEY_GROUP_LEVEL, this._groupLevel);
                    this._lnklstSearchCondition = searchParam;
                    if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                    {
                        ds = _ws.GetTraceModelingStatusSummary(searchParam.GetSerialData());
                    }
                    else
                    {
                        ds = GetSPCModelingStatusSummary(searchParam.GetSerialData());
                    }
                    if (!DSUtil.CheckRowCount(ds))
                    {
                        base.MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                        return;
                    }

                    Bar summaryBarInfo = new Bar();
                    summaryBarInfo.Marks.Style = MarksStyles.Value;
                    summaryBarInfo.Marks.Visible = true;
                    summaryBarInfo.Title = this._groupLevel;
                    summaryBarInfo.ShowInLegend = false;
                    summaryBarInfo.Color = Color.Green;

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        summaryBarInfo.Add(Double.Parse(ds.Tables[0].Rows[i]["CHART_COUNT"].ToString()), ds.Tables[0].Rows[i]["GROUP_LEVEL"].ToString());
                    }

                    btChartSummaryData.Series.Add(summaryBarInfo);
                    bsprData.DataSet = ds;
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

        private DataSet GetSPCModelingStatusSummary(byte[] searchParam)
        {
            DataSet ds = new DataSet();
            if ("Y".Equals(this._showContextRuleYN))
            {
                this._ds_ContextRule = new DataSet();
                List<Task<DataTable>> lstTask = new List<Task<DataTable>>();
                try
                {
                    Task<DataTable> task_context = Task.Run(() =>
                    {
                        DataTable dt = new DataTable();
                        DataSet ds_temp = _ws.GetSpcContextInfo(searchParam);
                        if (DSUtil.CheckRowCount(ds_temp))
                        {
                            dt = ds_temp.Tables[0].Copy();
                            var groups = (from row in dt.AsEnumerable()
                                         group row by row.Field<Decimal>("RAWID").ToString() into g
                                         select new
                                         {
                                             RAWID = g.Key,
                                             CONTEXT_INFO = string.Join(",", g.Select(r => $"{r.Field<string>("CONTEXT_KEY")}:{r.Field<string>("CONTEXT_VALUE")}").ToList())
                                         }).ToList();
                            dt = DataTableExtend.ToDataTable(groups);
                            dt.TableName = "DT_CONTEXT";
                        }
                        return dt;
                    });

                    lstTask.Add(task_context);
                    Task<DataTable> task_rule = Task.Run(() =>
                    {
                        DataTable dt = new DataTable();
                        DataSet ds_temp = _ws.GetSpcRuleListInfo(searchParam);
                        if (DSUtil.CheckRowCount(ds_temp))
                        {
                            dt = ds_temp.Tables[0].Copy();
                            var groups = (from row in dt.AsEnumerable()
                                          group row by row.Field<Decimal>("RAWID").ToString() into g
                                          select new
                                          {
                                              RAWID = g.Key,
                                              RULE_INFO = string.Join(",", g.Select(r => $"{r.Field<Decimal>("SPC_RULE_NO")}:{r.Field<string>("OCAP_LIST")}").ToList())
                                          }).ToList();
                            dt = DataTableExtend.ToDataTable(groups);
                            dt.TableName = "DT_RULE";

                        }
                        return dt;
                    });
                    lstTask.Add(task_rule);

                    Task<DataTable> task_summary = Task.Run(() =>
                    {
                        DataTable dt = new DataTable();
                        DataSet ds_temp = _ws.GetSPCModelingStatusSummary(searchParam);
                        if (DSUtil.CheckRowCount(ds_temp))
                        {
                            dt = ds_temp.Tables[0].Copy();
                            dt.TableName = "DT_SUMMARY";
                        }
                        return dt;
                    });
                    lstTask.Add(task_summary);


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
                            if ("DT_SUMMARY".Equals(tableName))
                            {
                                ds = new DataSet();
                                ds.Tables.Add(lstTask[s].Result);
                            }
                            else
                            {
                                if (this._ds_ContextRule.Tables.Contains(tableName))
                                {
                                    this._ds_ContextRule.Tables[tableName].Merge(lstTask[s].Result);
                                }
                                else
                                {
                                    this._ds_ContextRule.Tables.Add(lstTask[s].Result);
                                }
                            }

                        }

                        lstTask[s].Dispose();
                        lstTask[s] = null;
                    }

                    lstTask.Clear();
                    lstTask = null;
                }
            }
            else
            {
                ds = _ws.GetSPCModelingStatusSummary(searchParam);
            }
            return ds;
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

        private void ClickDetailSearchButton()
        {
            try
            {
                int selChartCount = 0;
                this.bsprDetailData.ClearData();
                ArrayList selGroupItem = new ArrayList();
                LinkedList searchDetailParam = new LinkedList();
                searchDetailParam.SetSerialData(_lnklstSearchCondition.GetSerialData());
                base.MsgShow(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_SEARCHING_DATA));
                for (int i = 0; i < bsprData.ActiveSheet.RowCount; i++)
                {
                    if (bsprData.ActiveSheet.Cells[i, _iSelectColIndex].Value != null)
                    {
                        string check = bsprData.ActiveSheet.Cells[i, _iSelectColIndex].Value.ToString();

                        if (check.ToUpper().Equals("TRUE"))
                        {
                            object groupVal = bsprData.ActiveSheet.Cells[i, _iGroupValueColIndex].Value;

                            if (groupVal == null)
                            {
                                selGroupItem.Add("UNDEFINE");
                            }
                            else
                            {
                                selGroupItem.Add(groupVal.ToString());
                            }
                            string chartCount = bsprData.ActiveSheet.Cells[i, _iChartCountColIndex].Value.ToString();

                            selChartCount += Int32.Parse(chartCount);
                        }
                    }
                }

                if (selGroupItem.Count <= 0)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                if (selChartCount > _showDetailCountLimit)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, "Exceeding the limit: "+ _showDetailCountLimit);
                    return;
                }

                if (this._groupLevel.Equals(CustomDefine.CHART_SUMMARY_LEVEL_AREA))
                {
                    if (searchDetailParam.Contains(Definition.CONDITION_KEY_AREA_RAWID))
                        searchDetailParam.Remove(Definition.CONDITION_KEY_AREA_RAWID);
                    searchDetailParam.Add(Definition.CONDITION_KEY_AREA_RAWID, selGroupItem);
                }

                if (this._groupLevel.Equals(Definition.CONDITION_KEY_EQP_MODEL))
                {
                    if (searchDetailParam.Contains(Definition.CONDITION_KEY_EQP_MODEL))
                        searchDetailParam.Remove(Definition.CONDITION_KEY_EQP_MODEL);
                    searchDetailParam.Add(Definition.CONDITION_KEY_EQP_MODEL, selGroupItem);
                }

                if (this._groupLevel.Equals(Definition.TYPE_DISPLAY_EQP_ID))
                {
                    if (searchDetailParam.Contains(Definition.CONDITION_KEY_EQP_ID))
                        searchDetailParam.Remove(Definition.CONDITION_KEY_EQP_ID);
                    searchDetailParam.Add(Definition.CONDITION_KEY_EQP_ID, selGroupItem);
                }

                if (this._groupLevel.Equals(Definition.COL_CHAMBER))
                {
                    if (searchDetailParam.Contains(Definition.CONDITION_KEY_MODULE_ID))
                        searchDetailParam.Remove(Definition.CONDITION_KEY_MODULE_ID);
                    searchDetailParam.Add(Definition.CONDITION_KEY_MODULE_ID, selGroupItem);
                }

                if (this._groupLevel.Equals(Definition.CONDITION_KEY_RECIPE_ID))
                {
                    searchDetailParam.Add(Definition.CONDITION_KEY_RECIPE_ID, selGroupItem);
                }

                if (this._groupLevel.Equals(CustomDefine.CHART_SUMMARY_LEVEL_MODEL_GROUP))
                {
                    searchDetailParam.Add("GROUP_RAWID", selGroupItem);
                }

                DataSet ds = null;
                if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                    ds = _ws.GetTraceModelingStatusDetailSummary(searchDetailParam.GetSerialData());
                else
                {
                    ds = _ws.GetSPCModelingDetailStatusSummary(searchDetailParam.GetSerialData());

                    if ("Y".Equals(this._showContextRuleYN) && this._ds_ContextRule != null && this._ds_ContextRule.Tables.Contains("DT_CONTEXT") && this._ds_ContextRule.Tables.Contains("DT_RULE"))
                    {
                        var finalDt = (from a in ds.Tables[0].AsEnumerable()
                                       join b in this._ds_ContextRule.Tables["DT_RULE"].AsEnumerable()
                                       on a.Field<Decimal>("RAWID").ToString() equals b.Field<String>("RAWID")
                                       join c in this._ds_ContextRule.Tables["DT_CONTEXT"].AsEnumerable()
                                       on a.Field<Decimal>("RAWID").ToString() equals c.Field<String>("RAWID")
                                       select new
                                       {
                                           RAWID = a["RAWID"],
                                           MODEL_RAWID = a["MODEL_RAWID"],
                                           SPC_MODEL_NAME = a["SPC_MODEL_NAME"],
                                           PARAM_ALIAS = a["PARAM_ALIAS"],
                                           MAIN_YN = a["MAIN_YN"],
                                           CONTEXT_INFO = c["CONTEXT_INFO"],
                                           RULE_INFO = b["RULE_INFO"],
                                           INTERLOCK_YN = a["INTERLOCK_YN"],
                                           ACTIVED_YN = a["ACTIVATION_YN"],
                                           DATA_COUNT = "",
                                           UPPER_SPEC = a["UPPER_SPEC"],
                                           RAW_UCL = a["RAW_UCL"],
                                           RAW_LCL = a["RAW_LCL"],
                                           LOWER_SPEC = a["LOWER_SPEC"],
                                           SPEC = a["SPEC_YN"],
                                       }).ToList();
                        ds = new DataSet();
                        ds.Tables.Add(DataTableExtend.ToDataTable(finalDt));
                    }
                }

                if (!DSUtil.CheckRowCount(ds))
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                bsprDetailData.DataSet = ds;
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

        private void ClickDetailSearchPeriodButton()
        {
            try
            {
                DatePeriodPopup datePeriodPopup = new DatePeriodPopup();
                datePeriodPopup.InitializePopup();
                datePeriodPopup.FROM_DATETIME = this._startTime;
                datePeriodPopup.TO_DATETIME =  this._endTime;
                if (datePeriodPopup.ShowDialog() == DialogResult.OK)
                {
                    base.MsgShow(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_SEARCHING_DATA));
                    this._startTime = datePeriodPopup.FROM_DATETIME;
                    this._endTime = datePeriodPopup.TO_DATETIME;
                    int selGroupIndex = _iDetailModuleIdColIndex;
                    if (CustomDefine.CHART_TYPE_SPC.Equals(this._chartType))
                    {
                        selGroupIndex = _iDetailChartIdColIndex;
                    }

                    LinkedList dataCountInfo = new LinkedList();
                    //if (_dataCountBatch > 0)
                    //{
                        ArrayList selItemGroup = new ArrayList(), selItem = new ArrayList(), selAllItem = new ArrayList();
                        for (int i = 0; i < bsprDetailData.ActiveSheet.RowCount; i++)
                        {
                            if (bsprDetailData.ActiveSheet.Cells[i, selGroupIndex].Value != null)
                            {
                                string groupItem = bsprDetailData.ActiveSheet.Cells[i, selGroupIndex].Value.ToString();
                                if (!selAllItem.Contains(groupItem))
                                {
                                    selItem.Add(groupItem);
                                    selAllItem.Add(groupItem);
                                }

                                if (_dataCountBatch > 0 && selItem.Count >= this._dataCountBatch)
                                {
                                    selItemGroup.Add(selItem);
                                    selItem = new ArrayList();
                                }
                            }
                        }

                        if (selItem.Count > 0)
                        {
                            selItemGroup.Add(selItem);
                        }

                        if (selItemGroup.Count <= 0)
                        {
                            MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                            return;
                        }

                        foreach (ArrayList item in selItemGroup)
                        {
                            LinkedList llsParam = new LinkedList();
                            if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                                llsParam.Add(Definition.CONDITION_KEY_MODULE_ID, item);
                            else
                                llsParam.Add("MODEL_CONFIG_RAWID", item);
                            llsParam.Add("START_DTTS", datePeriodPopup.FROM_DATETIME.ToString("yyyy-MM-dd HH:mm:ss"));
                            llsParam.Add("END_DTTS", datePeriodPopup.TO_DATETIME.ToString("yyyy-MM-dd HH:mm:ss"));

                            DataSet ds = null;
                            if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                                ds = _ws.GetTraceDataBlobCount(llsParam.GetSerialData());
                            else
                                ds = _ws.GetSPCDataCount(llsParam.GetSerialData());

                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                string groupItemColumn = "EQP_MODULE_ID";
                                if (CustomDefine.CHART_TYPE_SPC.Equals(this._chartType))
                                    groupItemColumn = "MODEL_CONFIG_RAWID";
                                dataCountInfo.Add(ds.Tables[0].Rows[i][groupItemColumn].ToString(), Int32.Parse(ds.Tables[0].Rows[i]["DATA_COUNT"].ToString()));
                            }

                        }
                    //}
                    //else
                    //{
                    //    ArrayList selItem = new ArrayList();
                    //    for (int i = 0; i < bsprDetailData.ActiveSheet.RowCount; i++)
                    //    {
                    //        if (bsprDetailData.ActiveSheet.Cells[i, selGroupIndex].Value != null)
                    //        {
                    //            string groupItem = bsprDetailData.ActiveSheet.Cells[i, selGroupIndex].Value.ToString();
                    //            if (!selItem.Contains(groupItem))
                    //            {
                    //                selItem.Add(groupItem);
                    //            }
                    //        }
                    //    }

                    //    if (selItem.Count <= 0)
                    //    {
                    //        MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    //        return;
                    //    }
                    //    LinkedList llsParam = new LinkedList();
                    //    if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                    //        llsParam.Add(Definition.CONDITION_KEY_MODULE_ID, selItem);
                    //    else
                    //        llsParam.Add("MODEL_CONFIG_RAWID", selItem);
                    //    llsParam.Add("START_DTTS", datePeriodPopup.FROM_DATETIME.ToString("yyyy-MM-dd HH:mm:ss"));
                    //    llsParam.Add("END_DTTS", datePeriodPopup.TO_DATETIME.ToString("yyyy-MM-dd HH:mm:ss"));

                    //    DataSet ds = null;
                    //    if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                    //        ds = _ws.GetTraceDataBlobCount(llsParam.GetSerialData());
                    //    else
                    //        ds = _ws.GetSPCDataCount(llsParam.GetSerialData());

                    //    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    //    {
                    //        string groupItemColumn = "EQP_MODULE_ID";
                    //        if (CustomDefine.CHART_TYPE_SPC.Equals(this._chartType))
                    //            groupItemColumn = "MODEL_CONFIG_RAWID";
                    //        dataCountInfo.Add(ds.Tables[0].Rows[i][groupItemColumn].ToString(), Int32.Parse(ds.Tables[0].Rows[i]["DATA_COUNT"].ToString()));
                    //    }
                    //}

                    if (dataCountInfo.Count <= 0)
                    {
                        base.MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                        return;
                    }

                    for (int i = 0; i < bsprDetailData.ActiveSheet.RowCount; i++)
                    {
                        if (bsprDetailData.ActiveSheet.Cells[i, selGroupIndex].Value != null)
                        {
                            string groupItem = bsprDetailData.ActiveSheet.Cells[i, selGroupIndex].Value.ToString();

                            if (dataCountInfo.Contains(groupItem))
                                bsprDetailData.ActiveSheet.Cells[i, _iDetailDataCountColIndex].Value = dataCountInfo[groupItem];
                            else
                                bsprDetailData.ActiveSheet.Cells[i, _iDetailDataCountColIndex].Value = 0;
                        }
                    }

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

        private void ClickDetailDeleteButton()
        {
            try
            {
                if (this.bsprDetailData.ActiveSheet.RowCount == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                bool isSelected = false, isMainModel = false;
                ArrayList finalData = new ArrayList(),selModuleId = new ArrayList();
                finalData.Add(new LinkedList());

                for (int i = 0; i < bsprDetailData.ActiveSheet.RowCount; i++)
                {

                    if (bsprDetailData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value == null)
                    {
                        continue;
                    }

                    string check = bsprDetailData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value.ToString();

                    if (!check.ToUpper().Equals("TRUE"))
                    {
                        continue;
                    }

                    LinkedList llst = (LinkedList)finalData[finalData.Count - 1];
                    ArrayList selChartId = GetItemInfo(ref llst, "SEL_CHART_ID");
                    ArrayList traceModelRefreshInfo = GetItemInfo(ref llst, "TRACE_REFRESH_INFO");
                    ArrayList mainYn = GetItemInfo(ref llst, "SPC_MAIN_YN");
                    ArrayList modelRawid = GetItemInfo(ref llst, "SPC_MODEL_RAWID");
                    ArrayList modelRawidFull = GetItemInfo(ref llst, "SPC_MODEL_RAWID_FULL");
                    ArrayList subChartId = GetItemInfo(ref llst, "SPC_SUB_CHART_ID");

                    isSelected = true;

                    string chartId = bsprDetailData.ActiveSheet.Cells[i, _iDetailChartIdColIndex].Value.ToString();

                    if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                    {
                        if (!selChartId.Contains(chartId))
                        {
                            selChartId.Add(chartId);
                        }

                        string moduleId = bsprDetailData.ActiveSheet.Cells[i, _iDetailModuleIdColIndex].Value.ToString();
                        if (!selModuleId.Contains(moduleId))
                        {
                            LinkedList refreshInfo = new LinkedList();
                            string eqpId = bsprDetailData.ActiveSheet.Cells[i, _iDetailEqpIdColIndex].Value.ToString();
                            refreshInfo.Add(Definition.CONDITION_KEY_EQP_ID, eqpId);
                            refreshInfo.Add(Definition.CONDITION_KEY_MODULE_ID, moduleId);
                            //refreshInfo.Add(CustomDefine.CONDITION_KEY_FORCE_REFRESH_YN, forceRefreshYn);
                            refreshInfo.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                            traceModelRefreshInfo.Add(refreshInfo);
                            selModuleId.Add(moduleId);
                        }

                        if (traceModelRefreshInfo.Count >= this._fdcRefreshCountLimit)
                        {
                            //finalData[finalData.Count - 1] = llst;
                            finalData.Add(new LinkedList());
                        }
                    }
                    else
                    {
                        string mainYnInfo = bsprDetailData.ActiveSheet.Cells[i, _iDetailMainYNColIndex].Value.ToString();
                        string modelRawidValue = bsprDetailData.ActiveSheet.Cells[i, _iDetailModelRawIdColIndex].Value.ToString();

                        if (!selChartId.Contains(chartId))
                        {
                            selChartId.Add(chartId);
                            mainYn.Add(mainYnInfo);
                            modelRawidFull.Add(modelRawidValue);
                        }

                        if (mainYnInfo.Equals("Y"))
                        {
                            isMainModel = true;
                            if (!modelRawid.Contains(modelRawidValue))
                            {
                                modelRawid.Add(modelRawidValue);
                            }
                        }
                        else
                        {
                            string subChart = $"{modelRawid}:{chartId}";
                            if (!subChartId.Contains(subChart))
                            {
                                subChartId.Add(subChart);
                            }
                        }

                        if(selChartId.Count >= this._spcRefreshCountLimit)
                        {
                            finalData.Add(new LinkedList());
                        }
                    }
                }

                if (!isSelected)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                bool deleteFlag = false, forceRefresh = false;
                if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                {
                    Popup.SaveConfirmPopup saveConfirmPopup = new Popup.SaveConfirmPopup();
                    deleteFlag = saveConfirmPopup.ShowDialog(this) == DialogResult.OK;
                    forceRefresh = saveConfirmPopup.ForceRefresh;
                }
                else
                {
                    string str = "Do you want to delete the selected items?";
                    if (isMainModel)
                        str = "Main model is selected, and the sub models will be deleted together. " + str;
                    deleteFlag = MessageBox.Show(str, "Model Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)== DialogResult.Yes;
                    //deleteFlag = MSGHandler.DialogQuestionResult("GENERAL_ASK_REMOVE", null, MessageBoxButtons.YesNo) == DialogResult.Yes;
                }

                if (!deleteFlag)
                {
                    return;
                }

                for (int i = 0; i < finalData.Count; i++)
                {

                    LinkedList llst = (LinkedList)finalData[i];
                    ArrayList selChartId = GetItemInfo(ref llst, "SEL_CHART_ID");
                    ArrayList traceModelRefreshInfo = GetItemInfo(ref llst, "TRACE_REFRESH_INFO");
                    ArrayList mainYn = GetItemInfo(ref llst, "SPC_MAIN_YN");
                    ArrayList modelRawid = GetItemInfo(ref llst, "SPC_MODEL_RAWID");
                    ArrayList modelRawidFull = GetItemInfo(ref llst, "SPC_MODEL_RAWID_FULL");
                    ArrayList subChartInfo = GetItemInfo(ref llst, "SPC_SUB_CHART_ID");

                    if (selChartId.Count <= 0)
                    {
                        continue;
                    }

                    base.MsgShow("Delete Data...");
                    DataSet dsResult = null;
                    LinkedList llstData = new LinkedList();
                    llstData.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                    if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                    {
                        llstData.Add("CHART_ID", selChartId);
                        dsResult = _ws.DeleteTraceModelInfo(llstData.GetSerialData());
                    }
                    else
                    {
                        ArrayList subChartId = new ArrayList();
                        foreach(string obj in subChartInfo)
                        {
                            string[] subChart = obj.Split(':');
                            if (!modelRawid.Contains(subChart[0]))
                            {
                                subChartId.Add(subChart[1]);
                            }
                        }

                        if (modelRawid.Count > 0)
                            llstData.Add(Definition.CONDITION_KEY_MODEL_RAWID, modelRawid);
                        if (subChartId.Count > 0)
                            llstData.Add("MODEL_CONFIG_RAWID", subChartId);
                        dsResult = _ws.DeleteMainSubSPCModelInfo(llstData.GetSerialData());
                    }

                    if (DSUtil.GetResultSucceed(dsResult) == 0)
                    {
                        base.MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_FAIL_SAVE_CHANGE_DATA));
                        return;
                    }

                    if (CustomDefine.CHART_TYPE_FDC.Equals(this._chartType))
                    {
                        for (int j = 0; j < traceModelRefreshInfo.Count; j++)
                        {
                            ((LinkedList)traceModelRefreshInfo[i]).Add(CustomDefine.CONDITION_KEY_FORCE_REFRESH_YN, forceRefresh ? Definition.VARIABLE_Y : Definition.VARIABLE_N);
                        }

                        LinkedList lnkLst = new LinkedList();
                        lnkLst.Add("MessageInformData", traceModelRefreshInfo);
                        bool bResult = _ws.RefreshTraceModelSpecData(lnkLst.GetSerialData());
                        if (!bResult)
                        {
                            base.MsgClose();
                            MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("FDC Model Refresh Failed！"));
                            return;
                        }
                    }
                    else
                    {
                        LinkedList lnkLst = new LinkedList();
                        lnkLst.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                        lnkLst.Add(Definition.CONDITION_KEY_FUNCTION, "remove");
                        lnkLst.Add(Definition.DynamicCondition_Condition_key.RAWID, selChartId);
                        lnkLst.Add(Definition.DynamicCondition_Condition_key.MODEL_RAWID, modelRawidFull);
                        lnkLst.Add(Definition.DynamicCondition_Condition_key.MAIN_YN, mainYn);
                        bool bResult = _ws.RefreshSPCModelSpecData(lnkLst.GetSerialData());
                        if (!bResult)
                        {
                            base.MsgClose();
                            MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("SPC Model Refresh Failed！"));
                            return;
                        }
                    }

                    if (this._refreshInterval > 0 && i != 0 && i != finalData.Count - 1)
                    {
                        try
                        {
                            System.Threading.Thread.Sleep(this._refreshInterval);
                        }
                        catch (Exception)
                        {

                        }
                    }

                }
                base.MsgClose();
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("Delete Success！"));
                this.ClickSearchButton(this._llCondition);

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

        private ArrayList GetItemInfo(ref LinkedList llst,string item)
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

        private void ClickDetailLinkTraceDataButton()
        {
            try
            {
                if (this.bsprDetailData.ActiveSheet.RowCount == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                LinkedList llst = new LinkedList();
                string eqpId = string.Empty;
                ArrayList selChartId = new ArrayList();
                for (int i = 0; i < bsprDetailData.ActiveSheet.RowCount; i++)
                {
                    if (bsprDetailData.ActiveSheet.Cells[i, _iDetailModuleIdColIndex].Value != null)
                    {
                        if (bsprDetailData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value != null)
                        {
                            string check = bsprDetailData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value.ToString();
                            if (check.ToUpper().Equals("TRUE"))
                            {
                                string chartId = bsprDetailData.ActiveSheet.Cells[i, _iDetailChartIdColIndex].Value.ToString();
                                if (!selChartId.Contains(chartId))
                                {
                                    selChartId.Add(chartId);
                                }

                                if (llst.Count <= 0)
                                {
                                    eqpId = bsprDetailData.ActiveSheet.Cells[i, _iDetailEqpIdColIndex].Value.ToString();
                                    llst.Add("EQP_MODULE_ID", bsprDetailData.ActiveSheet.Cells[i, _iDetailModuleIdColIndex].Value.ToString());
                                    llst.Add("EQP_PARAM_ALIAS", bsprDetailData.ActiveSheet.Cells[i, _iDetailParamterAliasColIndex].Value.ToString());
                                    llst.Add("PRODUCT_ID", bsprDetailData.ActiveSheet.Cells[i, _iDetailProductIdColIndex].Value.ToString());
                                    llst.Add("RECIPE_ID", bsprDetailData.ActiveSheet.Cells[i, _iDetailRecipeIdColIndex].Value.ToString());
                                    llst.Add("STEP_ID", bsprDetailData.ActiveSheet.Cells[i, _iDetailStepIdColIndex].Value.ToString());
                                }
                            }
                        }
                    }
                }

                if (selChartId.Count <= 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                if (selChartId.Count > 1)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ALLOW_SINGLE_ONE),"FDC Chart"));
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
                MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
            }
            finally
            {
                base.MsgClose();
            }
        }

        private void ClickDetailLinkSPCChartButton()
        {
            try
            {
                if (this.bsprDetailData.ActiveSheet.RowCount == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                LinkedList llst = new LinkedList();
                ArrayList selChartId = new ArrayList();
                for (int i = 0; i < bsprDetailData.ActiveSheet.RowCount; i++)
                {
                    if (bsprDetailData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value != null)
                    {
                        string check = bsprDetailData.ActiveSheet.Cells[i, _iDetailSelectColIndex].Value.ToString();
                        if (check.ToUpper().Equals("TRUE"))
                        {
                            string chartId = bsprDetailData.ActiveSheet.Cells[i, _iDetailChartIdColIndex].Value.ToString();
                            if (!selChartId.Contains(chartId))
                            {
                                selChartId.Add(chartId);
                            }
                        }
                    }
                }

                if (selChartId.Count <= 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                if (selChartId.Count > 1)
                {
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
                MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
            }
            finally
            {
                base.MsgClose();
            }
        }

        #endregion

        #region ::Event
        private void bbtnList_ButtonClick(string name)
        {
            try
            {
                if (name.Equals("BTN_SPC_EXPORT"))
                {
                    this.bsprData.Export(false);
                }
                else if (name.Equals("SHOW_CHART_DETAIL"))
                {
                    ClickDetailSearchButton();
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

        private void bbtnDetailList_ButtonClick(string name)
        {
            try
            {
                if (name.Equals("SEARCH_PERIOD"))
                {
                    this.ClickDetailSearchPeriodButton();
                }
                else if (name.Equals("DELETE"))
                {
                    ClickDetailDeleteButton();
                }
                else if (name.Equals("EXPORT"))
                {
                    this.bsprDetailData.Export(false);
                }
                else if (name.Equals("LINK_TRACE_DATA"))
                {
                    ClickDetailLinkTraceDataButton();
                }
                else if (name.Equals("LINK_SPC_CONTROL_CHART"))
                {
                    ClickDetailLinkSPCChartButton();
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
                    this.ClickSearchButton(_llCondition);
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

        private void bsprData_CellClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e)
        {
            if (this.bsprData.ActiveSheet.RowCount > 0)
            {
                if (e.ColumnHeader)
                {
                    if (e.Column == _iSelectColIndex)
                    {
                        FarPoint.Win.Spread.CellType.ICellType ct = this.bsprData.ActiveSheet.ColumnHeader.Cells[e.Row, e.Column].CellType;
                        if (ct is FarPoint.Win.Spread.CellType.CheckBoxCellType)
                        {
                            this._Initialization.SetCheckColumnHeaderStatus(this.bsprData, _iSelectColIndex);
                        }
                    }
                }
            }
        }

        #endregion
    }
}
