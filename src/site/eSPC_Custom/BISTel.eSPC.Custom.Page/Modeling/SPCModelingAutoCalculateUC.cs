using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.Page.Common;
using BISTel.eSPC.Custom.Page.Common.Class;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;
using FarPoint.Win.Spread;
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
    public partial class SPCModelingAutoCalculateUC : BasePageUCtrl
    {

        #region ::Field
        private MultiLanguageHandler _mlthandler;
        private string _sConditionSite = string.Empty;
        private string _sConditionFab = string.Empty;
        private DateTime _startTime = new DateTime();
        private DateTime _endTime = new DateTime();

        private Initialization _Initialization;
        private eSPCCustomWebService.eSPCCustomWebService _ws = null;

        private LinkedList _llCondition;
        private string _showContextRuleYN = "N";
        private int _spcRefreshCountLimit = 20;
        private DataSet _ds_ContextRule;
        private bool _bsprDataValidate = true;

        private string _sSite = string.Empty;
        private string _sFab = string.Empty; 
        private string _sLineRawid;
        private string _sLine;
        private string _sAreaRawid;
        private string _sArea;
        private string _sEQPModel;
        private string _sSPCGroupName;

        private int _iSelectColIndex = -1;
        private int _iModifyColIndex = -1;
        private int _iChartIdColIndex = -1;
        private int _iModelNameColIndex = -1;
        private int _iParamAliasColIndex = -1;
        private int _iParamTypeColIndex = -1;
        private int _iMainYnColIndex = -1;
        private int _iAutoCalYnColIndex = -1;
        private int _iAutoApplyColIndex = -1;
        private int _iUslExistColIndex = -1;
        private int _iLslExistColIndex = -1;
        private int _iTargetExistColIndex = -1;
        private int _iUclExistColIndex = -1;
        private int _iLclExistColIndex = -1;
        private int _iRawUclExistColIndex = -1;
        private int _iRawLclExistColIndex = -1;
        private int _iCenterExistColIndex = -1;
        private int _iApplyUslColIndex = -1;
        private int _iUslCalColIndex = -1;
        private int _iApplyLslColIndex = -1;
        private int _iLslCalColIndex = -1;
        private int _iApplyTargetColIndex = -1;
        private int _iTargetCalColIndex = -1;
        private int _iApplyUclColIndex = -1;
        private int _iRawUclCalColIndex = -1;
        private int _iApplyLclColIndex = -1;
        private int _iRawLclCalColIndex = -1;
        private int _iApplyCenterColIndex = -1;
        private int _iCenterCalColIndex = -1;

        #endregion

        public SPCModelingAutoCalculateUC()
        {
            InitializeComponent();
            calculateChart1.BackColor = Color.White;
        }

        #region ::Override
        /// <summary>
        /// 初始化
        /// </summary>
        public override void PageInit()
        {
            this.InitializePage();
            this.InitializeDataButton();
            this.InitializeBSpread();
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
                _llCondition = llCondition;

                DataTable dtSite = (DataTable)_llCondition[Definition.CONDITION_SEARCH_KEY_SITE];
                if (dtSite != null)
                {
                    _sSite = dtSite.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
                }

                DataTable dtFab = (DataTable)_llCondition[Definition.CONDITION_SEARCH_KEY_FAB];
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
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_AREA", null, null);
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

                if (llCondition.Contains(Definition.CONDITION_KEY_GROUP_NAME))
                {
                    DataTable dtGroup = (DataTable)llCondition[Definition.CONDITION_KEY_GROUP_NAME];

                    this._sSPCGroupName = dtGroup.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
                }

                if (!base.ApplyAuthory(this.bbtnList, _sSite, _sFab, this._sLine, this._sArea.Trim('\'')))
                {
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage("GENERAL_NOT_ENOUGHT_SUFFICIENT"), null, null, true);
                    this.InitializePage();
                    return;
                }

                ArrayList arrSPCModelRawId = new ArrayList();
                if (llCondition.Contains(Definition.CONDITION_SEARCH_KEY_EQPMODEL))
                {
                    DataTable dtEQPModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_EQPMODEL];

                    if (dtEQPModel.Rows[0]["CHECKED"].Equals("T"))
                    {
                        if (!llCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                        {
                            this._sEQPModel = dtEQPModel.Rows[0][DCUtil.VALUE_FIELD].ToString();
                            MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                            return;
                        }
                        else
                        {
                            DataTable dtSPCModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                            foreach (DataRow row in dtSPCModel.Rows)
                            {
                                arrSPCModelRawId.Add(row[DCUtil.VALUE_FIELD].ToString());
                            }
                            this._sEQPModel = dtEQPModel.Rows[0][DCUtil.VALUE_FIELD].ToString();
                        }
                    }
                }
                else
                {
                    this._sEQPModel = "";

                    if (!llCondition.Contains(Definition.CONDITION_SEARCH_KEY_SPCMODEL))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                        return;
                    }

                    DataTable dtSPCModel = (DataTable)llCondition[Definition.CONDITION_SEARCH_KEY_SPCMODEL];

                    foreach (DataRow row in dtSPCModel.Rows)
                    {
                        arrSPCModelRawId.Add(row[DCUtil.VALUE_FIELD].ToString());
                    }
                }

                if (arrSPCModelRawId.Count <= 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                if (arrSPCModelRawId.Count > 5)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "Exceeding the limit: " + 5);
                    return;
                }

                base.MsgShow(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_SEARCHING_DATA));
                this.bsprData.ClearData();
                InitTabControl();
                DataSet dsReturn_tmp = new DataSet();
                List<Task<DataTable>> lstTaskTmp = new List<Task<DataTable>>();
                try
                {
                    LinkedList llst = new LinkedList();
                    llst.Add(Definition.CONDITION_KEY_MODEL_RAWID, arrSPCModelRawId);
                    Task<DataTable> task_chart_data = Task.Run(() =>
                    {
                        DataTable dt_tmp = new DataTable();
                        DataSet ds = _ws.GetSpcAutoCalculateResult(llst.GetSerialData());
                        if (DSUtil.CheckRowCount(ds))
                        {
                            dt_tmp = ds.Tables[0].Copy();
                            dt_tmp.TableName = "DT_SPC_AUTO_CALCULATE";
                        }
                        return dt_tmp;
                    });
                    lstTaskTmp.Add(task_chart_data);
                    if ("Y".Equals(this._showContextRuleYN))
                    {
                        Task<DataTable> task_context_data = Task.Run(() =>
                        {
                            DataTable dt_tmp = new DataTable();
                            DataSet ds = _ws.GetSpcContextInfo(llst.GetSerialData());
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

                if (!DSUtil.CheckRowCount(dsReturn_tmp))
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                if ("Y".Equals(this._showContextRuleYN))
                {
                    LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "MERGE", "MergeSpcAutoCalculateResult Start.");
                    var finalDt = (from a in dsReturn_tmp.Tables["DT_SPC_AUTO_CALCULATE"].AsEnumerable()
                                   join c in dsReturn_tmp.Tables["DT_CONTEXT"].AsEnumerable()
                                   on a.Field<Decimal>("RAWID").ToString() equals c.Field<String>("RAWID")
                                   select new
                                   {
                                       RAWID = a["RAWID"],
                                       SPC_MODEL_NAME = a["SPC_MODEL_NAME"],
                                       PARAM_ALIAS = a["PARAM_ALIAS"],
                                       MAIN_YN = a["MAIN_YN"],
                                       CONTEXT = c["CONTEXT_INFO"],
                                       AUTOCALC_YN = string.Equals(a["AUTOCALC_YN"], "Y") ? true : false,
                                       AUTO_APPLY_YN = string.Equals(a["AUTO_APPLY_YN"], "Y") ? true : false,
                                       UPPER_SPEC = a["UPPER_SPEC"],
                                       LOWER_SPEC = a["LOWER_SPEC"],
                                       TARGET = a["TARGET"],
                                       UPPER_CONTROL = a["UPPER_CONTROL"],
                                       LOWER_CONTROL = a["LOWER_CONTROL"],
                                       RAW_UCL = a["RAW_UCL"],
                                       RAW_LCL = a["RAW_LCL"],
                                       RAW_CENTER_LINE = a["RAW_CENTER_LINE"],
                                       APPLY_USL = false,
                                       UPPER_SPEC_CAL = a["UPPER_SPEC_CAL"],
                                       APPLY_LSL = false,
                                       LOWER_SPEC_CAL = a["LOWER_SPEC_CAL"],
                                       APPLY_TARGET = false,
                                       TARGET_CAL = a["TARGET_CAL"],
                                       APPLY_UCL = false,
                                       RAW_UCL_CAL = a["RAW_UCL_CAL"],
                                       APPLY_LCL = false,
                                       RAW_LCL_CAL = a["RAW_LCL_CAL"],
                                       APPLY_CENTER = false,
                                       RAW_CENTER_LINE_CAL = a["RAW_CENTER_LINE_CAL"],
                                       PARAM_TYPE_CD = a["PARAM_TYPE_CD"]
                                   }).ToList();
                    LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "MERGE", "MergeSPCModelWaferCount End.");
                    DataTable dt = DataTableExtend.ToDataTable(finalDt);
                    dt.TableName = "DT_RESULT";
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dt);
                    bsprData.DataSet = ds;
                }
                else
                {
                    dsReturn_tmp.Tables[0].Columns.Add("APPLY_USL");
                    dsReturn_tmp.Tables[0].Columns.Add("APPLY_LSL");
                    dsReturn_tmp.Tables[0].Columns.Add("APPLY_TARGET");
                    dsReturn_tmp.Tables[0].Columns.Add("APPLY_UCL");
                    dsReturn_tmp.Tables[0].Columns.Add("APPLY_LCL");
                    dsReturn_tmp.Tables[0].Columns.Add("APPLY_CENTER");
                    for (int i = 0; i < dsReturn_tmp.Tables[0].Rows.Count; i++)
                    {
                        string val = dsReturn_tmp.Tables[0].Rows[i]["AUTOCALC_YN"].ToString();
                        dsReturn_tmp.Tables[0].Rows[i]["AUTOCALC_YN"] = string.Equals(val, "Y") ? true : false;
                        val = dsReturn_tmp.Tables[0].Rows[i]["AUTO_APPLY_YN"].ToString();
                        dsReturn_tmp.Tables[0].Rows[i]["AUTO_APPLY_YN"] = string.Equals(val, "Y") ? true : false;
                        dsReturn_tmp.Tables[0].Rows[i]["APPLY_USL"] =  false;
                        dsReturn_tmp.Tables[0].Rows[i]["APPLY_LSL"] = false;
                        dsReturn_tmp.Tables[0].Rows[i]["APPLY_TARGET"] = false;
                        dsReturn_tmp.Tables[0].Rows[i]["APPLY_UCL"] = false;
                        dsReturn_tmp.Tables[0].Rows[i]["APPLY_LCL"] = false;
                        dsReturn_tmp.Tables[0].Rows[i]["APPLY_CENTER"] = false;
                    }
                    bsprData.DataSet = dsReturn_tmp;
                }

                SpecialCellBackColor(0, bsprData.ActiveSheet.RowCount);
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

        private void InitTabControl()
        {
            this.bTabControl.TabPages.Clear();
            TabPage tabPage = new TabPage();
            tabPage.Text = "Chart Id      ";
            Common.Controls.CalculateChart calculateChart = new Common.Controls.CalculateChart();
            calculateChart.BackColor = Color.White;
            calculateChart.Dock = DockStyle.Fill;
            calculateChart.URL = this.URL;
            calculateChart.SessionData = this.sessionData;
            calculateChart.Enabled = false;
            tabPage.Controls.Add(calculateChart);
            this.bTabControl.TabPages.Add(tabPage);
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

                    if (CustomDefine.MODELING_STATUS_SPC_REFRESH_COUNT_LIMIT.Equals(code))
                    {
                        Int32.TryParse(name, out _spcRefreshCountLimit);
                    }
                }
            }
        }

        /// <summary>
        /// 初始化按钮
        /// </summary>
        private void InitializeDataButton()
        {
            this._Initialization.InitializeButtonList(this.bbtnList, ref bsprData, CustomDefine.PAGE_KEY_SPC_AUTO_CALCULATE_UC, CustomDefine.BTNLIST_AUTO_CALCULATE, this.sessionData);
            //按钮权限
            base.ApplyAuthory(this.bbtnList);
        }

        /// <summary>
        /// 初始化Spread
        /// </summary>
        private void InitializeBSpread()
        {
            SortedList slColumnIndex = this._Initialization.InitializeColumnHeader(ref bsprData, CustomDefine.PAGE_KEY_SPC_AUTO_CALCULATE_UC, false, CustomDefine.PAGE_KEY_AUTO_CALCULATE_KEY);
            this.bsprData.IsCellCopy = true;
            //this.bsprData.columnInformation.KeyFields = new ArrayList(slColumnIndex.Values);
            _iSelectColIndex = (int)slColumnIndex[GetMultiLanguageValue(Definition.COL_HEADER_KEY_V_SELECT)];
            _iModifyColIndex = (int)slColumnIndex[GetMultiLanguageValue(Definition.COL_HEADER_KEY_V_MODIFY)];
            _iChartIdColIndex = (int)slColumnIndex[GetMultiLanguageValue("CHART ID")];
            _iModelNameColIndex = (int)slColumnIndex[GetMultiLanguageValue("MODEL NAME")];
            _iParamAliasColIndex = (int)slColumnIndex[GetMultiLanguageValue("PARAMETER ALIAS")];
            _iMainYnColIndex = (int)slColumnIndex[GetMultiLanguageValue("MAIN YN")];
            _iAutoCalYnColIndex = (int)slColumnIndex[GetMultiLanguageValue("AutoCal YN")];
            _iAutoApplyColIndex = (int)slColumnIndex[GetMultiLanguageValue("AutoApply YN")];
            _iUslExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("USL EXIST")];
            _iLslExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("LSL EXIST")];
            _iTargetExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("TARGET EXIST")];
            _iUclExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("MEAN UCL EXIST")];
            _iLclExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("MEAN LCL EXIST")];
            _iRawUclExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("UCL EXIST")];
            _iRawLclExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("LCL EXIST")];
            _iCenterExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("CENTER")];
            _iApplyUslColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY USL")];
            _iUslCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("USL Calc")];
            _iApplyLslColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY LSL")];
            _iLslCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("LSL Calc")];
            _iApplyTargetColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY TARGET")];
            _iTargetCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("TARGET Calc")];
            _iApplyUclColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY UCL")];
            _iRawUclCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("UCL Calc")];
            _iApplyLclColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY LCL")];
            _iRawLclCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("LCL Calc")];
            _iApplyCenterColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY CENTER")];
            _iCenterCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("LCL Center")];
            _iParamTypeColIndex = (int)slColumnIndex[GetMultiLanguageValue("PARAM TYPE CD")];
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iSelectColIndex);
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iAutoCalYnColIndex);
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iAutoApplyColIndex);
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iApplyUslColIndex);
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iApplyLslColIndex);
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iApplyTargetColIndex);
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iApplyUclColIndex);
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iApplyLclColIndex);
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iApplyCenterColIndex);
        }

        #endregion


        #region :: Events

        private void bsprData_CellClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e)
        {
            if (this.bsprData.ActiveSheet.RowCount > 0)
            {
                if (e.ColumnHeader)
                {
                    if (e.Column == _iSelectColIndex || e.Column == _iAutoCalYnColIndex || e.Column == _iAutoApplyColIndex
                        || e.Column == _iApplyUslColIndex || e.Column == _iApplyLslColIndex || e.Column == _iApplyTargetColIndex
                        || e.Column == _iApplyUclColIndex || e.Column == _iApplyLclColIndex || e.Column == _iApplyCenterColIndex)
                    {
                        FarPoint.Win.Spread.CellType.ICellType ct = this.bsprData.ActiveSheet.ColumnHeader.Cells[e.Row, e.Column].CellType;
                        if (ct is FarPoint.Win.Spread.CellType.CheckBoxCellType)
                        {
                            try
                            {
                                base.MsgShow(MSGHandler.GetMessage(Definition.LOADING_DATA));
                                //this._Initialization.SetCheckColumnHeaderStatus(this.bsprData, e.Column);
                                string colVal = bsprData.ActiveSheet.ColumnHeader.Cells[0, e.Column].Value.ToString();
                                bool checkVal = true;
                                if (!colVal.ToUpper().Equals("TRUE"))
                                {
                                    if (!bsprData.ActiveSheet.ColumnHeader.Cells[0, e.Column].Locked)
                                    {
                                        checkVal = true;
                                    }
                                }
                                else
                                {
                                    if (!bsprData.ActiveSheet.ColumnHeader.Cells[0, e.Column].Locked)
                                    {
                                        checkVal = false;
                                    }
                                }
                                bsprData.ActiveSheet.ColumnHeader.Cells[0, e.Column].Value = checkVal;
                                for (int i = 0; i < bsprData.ActiveSheet.RowCount; i++)
                                {
                                    if (!bsprData.ActiveSheet.Cells[i, e.Column].Locked)
                                        bsprData.SetCellValue(i, e.Column, checkVal);
                                }
                            }
                            catch(Exception ex)
                            {
                                base.MsgClose();
                                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
                            }
                            finally
                            {
                                base.MsgClose();
                            }
                        }
                    }
                }
            }
        }

        private void bsprData_ButtonClick(object sender, EditorNotifyEventArgs e)
        {
            this.bsprData.LeaveCellAction();
        }

        private void bbtnList_ButtonClick(string name)
        {
            try
            {
                if (name.Equals("SPC_CAL_TEMPLATE_SETTING"))
                {
                    ClickTemplateSettingButton();
                }
                else if (name.Equals("SPC_CAL_TEMPLATE_APPLY"))
                {
                    ClickTemplateApplyButton();
                }
                else if (name.Equals("SPC_CAL_DRAW_CHART"))
                {
                    ClickDrawChartButton();
                }
                else if (name.Equals("SPC_CALC"))
                {
                    ClickCalcButton();
                }
                else if (name.Equals("SPC_SAVE"))
                {
                    ClickSaveButton();
                }
                else if (name.Equals("SPC_EXPORT"))
                {
                    this.bsprData.Export(false);
                }
                else if (name.Equals("SPC_CAL_AUTO_CAL_SETTING"))
                {
                    ClickAutoCalcuSettingButton();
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

        private void bsprData_Change(object sender, FarPoint.Win.Spread.ChangeEventArgs e)
        {
            string sErrMsg = string.Empty;

            if (e.Column >= _iUslExistColIndex && e.Column <= _iCenterExistColIndex)
            {
                string sValue = CellValue(this.bsprData, e.Row, e.Column);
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
            string sLSL = CellValue(this.bsprData, e.Row, _iLslExistColIndex);
            string sUSL = CellValue(this.bsprData, e.Row, _iUslExistColIndex);
            string sTarget = CellValue(this.bsprData, e.Row, _iTargetExistColIndex);

            string sUCL = CellValue(this.bsprData, e.Row, _iUclExistColIndex);
            string sLCL = CellValue(this.bsprData, e.Row, _iLclExistColIndex);

            string sRawUCL = CellValue(this.bsprData, e.Row, _iRawUclExistColIndex);
            string sRawLCL = CellValue(this.bsprData, e.Row, _iRawLclExistColIndex);

            #region usl & ucl(raw,mean)
            //if (string.IsNullOrEmpty(sErrMsg))
            //{
            //    if (sUSL.Length > 0 && sUCL.Length > 0)
            //    {
            //        dUpper = double.Parse(sUSL);
            //        dLower = double.Parse(sUCL);

            //        if (dUpper < dLower)
            //        {
            //            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "USL", "MEAN UCL" });
            //        }
            //    }
            //}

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
            //if (string.IsNullOrEmpty(sErrMsg))
            //{
            //    if (sLSL.Length > 0 && sLCL.Length > 0)
            //    {
            //        dUpper = double.Parse(sLCL);
            //        dLower = double.Parse(sLSL);

            //        if (dUpper < dLower)
            //        {
            //            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "MEAN LCL", "LSL" });
            //        }
            //    }
            //}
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
            //if (string.IsNullOrEmpty(sErrMsg))
            //{
            //    if (sLSL.Length > 0 && sUCL.Length > 0)
            //    {
            //        dUpper = double.Parse(sUCL);
            //        dLower = double.Parse(sLSL);

            //        if (dUpper < dLower)
            //        {
            //            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "MEAN UCL", "LSL" });
            //        }
            //    }
            //}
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
            //if (string.IsNullOrEmpty(sErrMsg))
            //{
            //    if (sUSL.Length > 0 && sLCL.Length > 0)
            //    {
            //        dUpper = double.Parse(sUSL);
            //        dLower = double.Parse(sLCL);

            //        if (dUpper < dLower)
            //        {
            //            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "USL", "MEAN LCL" });
            //        }
            //    }
            //}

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
                        this.bsprData.ActiveSheet.Cells[e.Row, _iTargetExistColIndex].Text = dCenter.ToString();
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

            //if (string.IsNullOrEmpty(sErrMsg))
            //{
            //    if (sUCL.Length > 0 && sLCL.Length > 0)
            //    {
            //        dUpper = double.Parse(sUCL);
            //        dLower = double.Parse(sLCL);

            //        if (dUpper < dLower)
            //        {
            //            sErrMsg = MSGHandler.GetTransMessage("SPC_INFO_VALID_VALUE_SMALLER", new string[] { "Mean UCL", "Mean LCL" });
            //        }
            //    }
            //}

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

        #endregion


        #region ::Functions

        private void Validation(int row, 
            string sLSL, string sUSL, string sTarget, string sRawLCL, string sRawUCL,
            string sLslColName, string sUslColName, string sTargetColName, string sLclColName, string sUclColName,
            ref StringBuilder sReturnErrMsg)
        {
            double dUpper = 0;
            double dLower = 0;
            //string sUCL = CellValue(this.bsprData, row, _iUclExistColIndex);
            //string sLCL = CellValue(this.bsprData, row, _iLclExistColIndex);

            StringBuilder sErrMsg = new StringBuilder();

            #region usl & ucl(raw,mean)
            //    if (sUSL.Length > 0 && sUCL.Length > 0)
            //    {
            //        dUpper = double.Parse(sUSL);
            //        dLower = double.Parse(sUCL);

            //        if (dUpper < dLower)
            //        {
            //            sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sUslColName, "MEAN UCL" });
            //        }
            //    }

            if (sUSL.Length > 0 && sRawUCL.Length > 0)
            {
                dUpper = double.Parse(sUSL);
                dLower = double.Parse(sRawUCL);

                if (dUpper < dLower)
                {
                    sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sUslColName, sUclColName });
                }
            }

            #endregion

            #region lsl & lcl(raw,mean)
            //    if (sLSL.Length > 0 && sLCL.Length > 0)
            //    {
            //        dUpper = double.Parse(sLCL);
            //        dLower = double.Parse(sLSL);

            //        if (dUpper < dLower)
            //        {
            //            sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { "MEAN LCL", sLslColName });
            //        }
            //    }

            if (sLSL.Length > 0 && sRawLCL.Length > 0)
            {
                dUpper = double.Parse(sRawLCL);
                dLower = double.Parse(sLSL);

                if (dUpper < dLower)
                {
                    sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sLclColName, sLslColName });
                }
            }
            #endregion

            #region lsl & ucl(raw,mean)
            //    if (sLSL.Length > 0 && sUCL.Length > 0)
            //    {
            //        dUpper = double.Parse(sUCL);
            //        dLower = double.Parse(sLSL);

            //        if (dUpper < dLower)
            //        {
            //            sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { "MEAN UCL", sLslColName });
            //        }
            //    }

            if (sLSL.Length > 0 && sRawUCL.Length > 0)
            {
                dUpper = double.Parse(sRawUCL);
                dLower = double.Parse(sLSL);

                if (dUpper < dLower)
                {
                    sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sUclColName, sLslColName });
                }
            }

            #endregion

            #region usl & lcl(raw,mean)
            //    if (sUSL.Length > 0 && sLCL.Length > 0)
            //    {
            //        dUpper = double.Parse(sUSL);
            //        dLower = double.Parse(sLCL);

            //        if (dUpper < dLower)
            //        {
            //            sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sUslColName, "MEAN LCL" });
            //        }
            //    }


            if (sUSL.Length > 0 && sRawLCL.Length > 0)
            {
                dUpper = double.Parse(sUSL);
                dLower = double.Parse(sRawLCL);

                if (dUpper < dLower)
                {
                    sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sUslColName, sLclColName });
                }
            }
            #endregion

            if (sUSL.Length > 0 && sLSL.Length > 0)
            {
                dUpper = double.Parse(sUSL);
                dLower = double.Parse(sLSL);

                if (dUpper < dLower)
                {
                    sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sUslColName, sLslColName });
                }
                else if (sTarget.Length == 0)
                {
                    double dCenter = (dUpper + dLower) / 2;
                    this.bsprData.ActiveSheet.Cells[row, _iTargetExistColIndex].Text = dCenter.ToString();
                }

            }

            if (sTarget.Length > 0)
            {
                double dCenter = double.Parse(sTarget);
                if (sLSL.Length > 0)
                {
                    dLower = double.Parse(sLSL);
                    if (dCenter < dLower)
                    {
                        sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sTargetColName, sLslColName });
                    }
                }
                if (sUSL.Length > 0)
                {
                    dUpper = double.Parse(sUSL);
                    if (dCenter > dUpper)
                    {
                        sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sTargetColName, sUslColName });
                    }
                }
            }
            if (sRawUCL.Length > 0 && sRawLCL.Length > 0)
            {
                dUpper = double.Parse(sRawUCL);
                dLower = double.Parse(sRawLCL);

                if (dUpper < dLower)
                {
                    sErrMsg.AppendFormat("{0} value is small than {1} value;", new string[] { sUclColName, sLclColName });
                }
            }

            //sReturnErrMsg.Append(sErrMsg);
            if (sErrMsg.Length > 0)
            {
                sReturnErrMsg.Append(sErrMsg).Append(" Please check it!");
            }

        }

        private string GetMultiLanguageValue(string item)
        {
            string val = MultiLanguageHandler.getInstance().GetVariable(item);
            if (val == null)
            {
                val = item;
            }
            return val;
        }

        private void ClickTemplateSettingButton()
        {
            try
            {
                DataTable dtAutoCalc = _ws.GetSpcAutoCalculateTemplateConfig((new LinkedList()).GetSerialData()).Tables[0].Copy();
                if (dtAutoCalc.Rows.Count <= 0)
                {
                    DataRow row = dtAutoCalc.NewRow();
                    row["CREATE_BY"] = this.sessionData.UserId;
                    row["CREATE_DTTS"] = DateTime.Now;
                    dtAutoCalc.Rows.Add(row);
                }

                AutoCalcConfigurationPopup autoCalcConfigurationPopup = new AutoCalcConfigurationPopup();
                autoCalcConfigurationPopup.SessionData = this.sessionData;
                autoCalcConfigurationPopup.InitializePopup();
                autoCalcConfigurationPopup.AUTOCALC_DATASET = dtAutoCalc.Copy();
                autoCalcConfigurationPopup.ShowDialog();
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

        private void ClickAutoCalcuSettingButton()
        {
            try
            {
                if (bsprData.ActiveSheet.RowCount <= 0) return;

                int iRowIndex = -1;

                ArrayList alCheckRowIndex = this.bsprData.GetCheckedList(0);

                if (alCheckRowIndex.Count == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_ROW", null, null);
                    return;
                }
                else if (alCheckRowIndex.Count == 1)
                {
                    iRowIndex = (int)alCheckRowIndex[0];
                    string sConfigRawID = CellValue(bsprData, iRowIndex, _iChartIdColIndex);
                    string sParamAlias = CellValue(bsprData, iRowIndex, _iParamAliasColIndex);
                    LinkedList llst = new LinkedList();
                    llst.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sConfigRawID);
                    DataTable dtAutoCalc = _ws.GetSpcAutoCalculateConfig(llst.GetSerialData()).Tables[0].Copy();
                    AutoCalcConfigurationPopup autoCalcConfigurationPopup = new AutoCalcConfigurationPopup();
                    autoCalcConfigurationPopup.SessionData = this.sessionData;
                    autoCalcConfigurationPopup.Title = "Auto Calculate Setting";
                    autoCalcConfigurationPopup.InitializePopup();
                    autoCalcConfigurationPopup.CONFIG_RAWID = sConfigRawID;
                    autoCalcConfigurationPopup.AUTOCALC_DATASET = dtAutoCalc.Copy();
                    autoCalcConfigurationPopup.ShowDialog();

                    if (autoCalcConfigurationPopup.REFRESH_YN)
                        this.PageSearch(this._llCondition);

                }
                else if (alCheckRowIndex.Count > 1)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ALLOW_SINGLE_ONE), "SPC Chart"));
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

                //ArrayList arrSaveData = new ArrayList();
                //ArrayList arrSpecMainYN = new ArrayList();
                ArrayList arrSpecRawId = new ArrayList();

                bool validateFlag = true;
                base.MsgShow(COMMON_MSG.Save_Data);
                ArrayList finalData = new ArrayList();
                finalData.Add(new LinkedList());
                bool visibleMeanUcl = bsprData.ActiveSheet.ColumnHeader.Columns[_iUclExistColIndex].Visible;
                bool visibleMeanLcl = bsprData.ActiveSheet.ColumnHeader.Columns[_iLclExistColIndex].Visible;
                for (int i = 0; i < bsprData.ActiveSheet.RowCount; i++)
                {
                    string modifyFlag = CellValue(bsprData, i, _iModifyColIndex);

                    if (!modifyFlag.ToUpper().Equals("TRUE"))
                    {
                        continue;
                    }

                    string chartId = CellValue(bsprData, i, _iChartIdColIndex);
                    string mainYnInfo = CellValue(bsprData, i, _iMainYnColIndex);
                    //arrSpecMainYN.Add(mainYnInfo);

                    string autoApplyYn = CellValue(bsprData, i, _iAutoApplyColIndex);
                    string autoCalcYn = CellValue(bsprData, i, _iAutoCalYnColIndex);
                    string applyUsl = CellValue(bsprData, i, _iApplyUslColIndex);
                    string applyLsl = CellValue(bsprData, i, _iApplyLslColIndex);
                    string applyTarget = CellValue(bsprData, i, _iApplyTargetColIndex);
                    string applyUcl = CellValue(bsprData, i, _iApplyUclColIndex);
                    string applyLcl = CellValue(bsprData, i, _iApplyLclColIndex);
                    string applyCenter = CellValue(bsprData, i, _iApplyCenterColIndex);

                    string sLSL = CellValue(this.bsprData, i, _iLslExistColIndex);
                    string sUSL = CellValue(this.bsprData, i, _iUslExistColIndex);
                    string sTarget = CellValue(this.bsprData, i, _iTargetExistColIndex);
                    string sUCL = CellValue(this.bsprData, i, _iUclExistColIndex);
                    string sLCL = CellValue(this.bsprData, i, _iLclExistColIndex);
                    string sRawUCL = CellValue(this.bsprData, i, _iRawUclExistColIndex);
                    string sRawLCL = CellValue(this.bsprData, i, _iRawLclExistColIndex);
                    string sCenter = CellValue(this.bsprData, i, _iCenterExistColIndex);

                    string sLSLCal = CellValue(this.bsprData, i, _iLslCalColIndex);
                    string sUSLCal = CellValue(this.bsprData, i, _iUslCalColIndex);
                    string sTargetCal = CellValue(this.bsprData, i, _iTargetCalColIndex);
                    string sRawUCLCal = CellValue(this.bsprData, i, _iRawUclCalColIndex);
                    string sRawLCLCal = CellValue(this.bsprData, i, _iRawLclCalColIndex);
                    string sCenterCal = CellValue(bsprData, i, _iCenterCalColIndex);
                    bool applyCal = false;
                    string sLSLFinal = sLSL;
                    string sUSLFinal = sUSL;
                    string sTargetFinal = sTarget;
                    string sRawLCLFinal = sRawLCL;
                    string sRawUCLFinal = sRawUCL;
                    string sRawCenterFinal = sCenter;

                    string sLSLName = bsprData.ActiveSheet.ColumnHeader.Columns[_iLslExistColIndex].Label;
                    string sUSLName = bsprData.ActiveSheet.ColumnHeader.Columns[_iUslExistColIndex].Label;
                    string sTargetName = bsprData.ActiveSheet.ColumnHeader.Columns[_iTargetExistColIndex].Label;
                    string sRawLCLName = bsprData.ActiveSheet.ColumnHeader.Columns[_iRawUclExistColIndex].Label;
                    string sRawUCLName = bsprData.ActiveSheet.ColumnHeader.Columns[_iRawLclExistColIndex].Label;
                    if ("TRUE".Equals(applyLsl.ToUpper()) || "1".Equals(applyLsl.ToUpper()))
                    {
                        sLSLName = bsprData.ActiveSheet.ColumnHeader.Columns[_iLslCalColIndex].Label;
                        applyCal = true;
                        sLSLFinal = sLSLCal;
                    }

                    if ("TRUE".Equals(applyUsl.ToUpper()) || "1".Equals(applyUsl.ToUpper()))
                    {
                        sUSLName = bsprData.ActiveSheet.ColumnHeader.Columns[_iUslCalColIndex].Label;
                        applyCal = true;
                        sUSLFinal = sUSLCal;
                    }

                    if ("TRUE".Equals(applyTarget.ToUpper()) || "1".Equals(applyTarget.ToUpper()))
                    {
                        sTargetName = bsprData.ActiveSheet.ColumnHeader.Columns[_iTargetCalColIndex].Label;
                        applyCal = true;
                        sTargetFinal = sTargetCal;
                    }

                    if ("TRUE".Equals(applyLcl.ToUpper()) || "1".Equals(applyLcl.ToUpper()))
                    {
                        sRawLCLName = bsprData.ActiveSheet.ColumnHeader.Columns[_iRawLclCalColIndex].Label;
                        applyCal = true;
                        sRawLCLFinal = sRawLCLCal;
                    }

                    if ("TRUE".Equals(applyUcl.ToUpper()) || "1".Equals(applyUcl.ToUpper()))
                    {
                        sRawUCLName = bsprData.ActiveSheet.ColumnHeader.Columns[_iRawUclCalColIndex].Label;
                        applyCal = true;
                        sRawUCLFinal = sRawUCLCal;
                    }

                    if ("TRUE".Equals(applyCenter.ToUpper()) || "1".Equals(applyCenter.ToUpper()))
                    {
                        applyCal = true;
                        sRawCenterFinal = sCenterCal;
                    }


                    LinkedList llstConfig = new LinkedList();
                    llstConfig.Add(COLUMN.RAWID, chartId);
                    llstConfig.Add(COLUMN.UPPER_SPEC, sUSLFinal);
                    llstConfig.Add(COLUMN.LOWER_SPEC, sLSLFinal);
                    if (visibleMeanUcl)
                        llstConfig.Add(COLUMN.UPPER_CONTROL, sUCL);
                    if (visibleMeanLcl)
                        llstConfig.Add(COLUMN.LOWER_CONTROL, sLCL);
                    llstConfig.Add(COLUMN.RAW_UCL, sRawUCLFinal);
                    llstConfig.Add(COLUMN.RAW_LCL, sRawLCLFinal);
                    llstConfig.Add(COLUMN.TARGET, sTargetFinal);
                    llstConfig.Add(COLUMN.RAW_CENTER_LINE, sRawCenterFinal);
                    llstConfig.Add(COLUMN.AUTOCALC_YN, ("TRUE".Equals(autoCalcYn.ToUpper()) || "1".Equals(autoCalcYn.ToUpper())) ? "Y" : "N");
                    llstConfig.Add("AUTO_APPLY_YN", ("TRUE".Equals(autoApplyYn.ToUpper()) || "1".Equals(autoApplyYn.ToUpper())) ? "Y" : "N");
                    //arrSaveData.Add(llstConfig);
                    if (applyCal)
                    {
                        StringBuilder sErrMsg = new StringBuilder();
                        Validation(i, sLSLFinal, sUSLFinal, sTargetFinal, sRawLCLFinal, sRawUCLFinal,
                            sLSLName, sUSLName, sTargetName, sRawLCLName, sRawUCLName, ref sErrMsg);
                        this.bsprData.ActiveSheet.Cells[i, _iChartIdColIndex].Note = sErrMsg.ToString();

                        if (sErrMsg.Length > 0)
                        {
                            validateFlag = false;
                        }
                    }

                    if (validateFlag)
                    {

                        LinkedList llst = (LinkedList)finalData[finalData.Count - 1];
                        ArrayList selChartId = GetItemInfo(ref llst, "SEL_CHART_ID");
                        ArrayList mainYn = GetItemInfo(ref llst, "SPC_MAIN_YN");
                        ArrayList saveData = GetItemInfo(ref llst, "SAVE_DATA");

                        if (!selChartId.Contains(chartId))
                        {
                            selChartId.Add(chartId);
                            mainYn.Add(mainYnInfo);
                            saveData.Add(llstConfig);
                            arrSpecRawId.Add(chartId);
                        }

                        if (selChartId.Count >= this._spcRefreshCountLimit)
                        {
                            finalData.Add(new LinkedList());
                        }
                    }

                }

                if (!validateFlag)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, "Data verification failed, please refer to the detailed information！！");
                    return;
                }

                if (arrSpecRawId.Count <= 0)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                for (int i = 0; i < finalData.Count; i++)
                {
                    LinkedList llst = (LinkedList)finalData[i];
                    ArrayList selChartId = GetItemInfo(ref llst, "SEL_CHART_ID");
                    ArrayList mainYn = GetItemInfo(ref llst, "SPC_MAIN_YN");
                    ArrayList saveData = GetItemInfo(ref llst, "SAVE_DATA");

                    LinkedList llstData = new LinkedList();
                    llstData.Add(TABLE.DATA_SAVE_UPDATE, saveData);
                    llstData.Add(COLUMN.CHANGED_ITEMS, "Config,Limit");
                    llstData.Add("IS_AUTO_CAL_CONFIG", Definition.VARIABLE_N);
                    llstData.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                    bool bResult = _ws.SaveSPCModelConfigData(llstData.GetSerialData());

                    if (bResult)
                    {
                        LinkedList lnkLstRefresh = new LinkedList();
                        lnkLstRefresh.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                        lnkLstRefresh.Add(Definition.CONDITION_KEY_FUNCTION, "update");
                        lnkLstRefresh.Add(COLUMN.CHANGED_ITEMS, "Config,Limit");
                        lnkLstRefresh.Add(Definition.DynamicCondition_Condition_key.RAWID, selChartId);
                        lnkLstRefresh.Add(Definition.DynamicCondition_Condition_key.MAIN_YN, mainYn);
                        bResult = this._ws.RefreshSPCModelSpecData(lnkLstRefresh.GetSerialData());
                    }

                    if (!bResult)
                    {
                        base.MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_FAIL_SAVE_CHANGE_DATA));
                        return;
                    }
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

        private void ClickDrawChartButton()
        {
            if (bsprData.ActiveSheet.RowCount <= 0) return;

            ArrayList alCheckRowIndex = this.bsprData.GetCheckedList(0);

            if (alCheckRowIndex.Count == 0)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_ROW", null, null);
                return;
            }

            if (alCheckRowIndex.Count > 10)
            {
                base.MsgClose();
                MSGHandler.DisplayMessage(MSGType.Information, "Exceeding the limit: 10");
                return;
            }

            this.bTabControl.TabPages.Clear();
            foreach(int rowIndex in alCheckRowIndex)
            {
                string modelConfigRawid = CellValue(bsprData, rowIndex, _iChartIdColIndex);
                TabPage tabPage = new TabPage();
                tabPage.Text = $"Chart Id:{modelConfigRawid}      ";
                Common.Controls.CalculateChart calculateChart = new Common.Controls.CalculateChart();
                calculateChart.BackColor = Color.White;
                calculateChart.Dock = DockStyle.Fill;
                calculateChart.URL = this.URL;
                calculateChart.SessionData = this.sessionData;

                calculateChart.LINE_RAWID = this._sLineRawid;
                calculateChart.AREA_RAWID = this._sAreaRawid;
                calculateChart.GROUP_NAME = this._sSPCGroupName;
                calculateChart.ParamTypeCD = CellValue(bsprData, rowIndex, this._iParamTypeColIndex);

                calculateChart.ChartVariable.CHART_PARENT_MODE = CHART_PARENT_MODE.MODELING;
                calculateChart.ChartVariable.LINE = this._sLine;
                calculateChart.ChartVariable.AREA = this._sArea;
                calculateChart.ChartVariable.SPC_MODEL = CellValue(bsprData, rowIndex, _iModelNameColIndex);
                calculateChart.ChartVariable.PARAM_ALIAS = CellValue(bsprData, rowIndex, _iParamAliasColIndex);
                calculateChart.ChartVariable.MODEL_CONFIG_RAWID = modelConfigRawid;
                double calValue = 0.0d;
                calculateChart.USL_VISIBLE = double.TryParse(CellValue(bsprData, rowIndex, _iUslCalColIndex), out calValue);
                calculateChart.USL_CAL = calValue;
                calculateChart.LSL_VISIBLE = double.TryParse(CellValue(bsprData, rowIndex, _iLslCalColIndex), out calValue);
                calculateChart.LSL_CAL = calValue;
                calculateChart.UCL_VISIBLE = double.TryParse(CellValue(bsprData, rowIndex, _iRawUclCalColIndex), out calValue);
                calculateChart.UCL_CAL = calValue;
                calculateChart.LCL_VISIBLE = double.TryParse(CellValue(bsprData, rowIndex, _iRawLclCalColIndex), out calValue);
                calculateChart.LCL_CAL = calValue;


                calculateChart.InitializePopup();

                calculateChart.linkTraceDataViewEventPopup -= new Common.Controls.CalculateChart.LinkTraceDataViewEventHandlerPopup(chartViewPop_linkTraceDataViewEventPopup);
                calculateChart.linkTraceDataViewEventPopup += new Common.Controls.CalculateChart.LinkTraceDataViewEventHandlerPopup(chartViewPop_linkTraceDataViewEventPopup);

                tabPage.Controls.Add(calculateChart);
                this.bTabControl.TabPages.Add(tabPage);
            }
        }

        public void chartViewPop_linkTraceDataViewEventPopup(object sender, EventArgs e, LinkedList llstTraceLinkData)
        {
            this.SendMessage("TRACE_DATA", true, llstTraceLinkData, 0);
        }

        private void ClickCalcButton()
        {
            if (bsprData.ActiveSheet.RowCount <= 0) return;

            int iRowIndex = -1;

            ArrayList alCheckRowIndex = this.bsprData.GetCheckedList(0);

            if (alCheckRowIndex.Count == 0)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_ROW", null, null);
                return;
            }
            else if (alCheckRowIndex.Count == 1)
            {
                iRowIndex = (int)alCheckRowIndex[0];
                string sConfigRawID = CellValue(bsprData, iRowIndex, _iChartIdColIndex);
                string sParamAlias = CellValue(bsprData, iRowIndex, _iParamAliasColIndex);

                Common.ChartCalculationPopup chartCalcPopup = new BISTel.eSPC.Custom.Page.Common.ChartCalculationPopup();
                chartCalcPopup.URL = this.URL;
                chartCalcPopup.SessionData = this.sessionData;
                chartCalcPopup.SModelConfigRawID = sConfigRawID;
                chartCalcPopup.SParamAlias = sParamAlias;
                chartCalcPopup.SSite = _sSite;
                chartCalcPopup.SFab = _sFab;
                chartCalcPopup.SLine = _sLine;
                chartCalcPopup.SArea = _sArea;
                chartCalcPopup.SLineRawId = _sLineRawid;
                chartCalcPopup.SAreaRawId = _sAreaRawid;
                chartCalcPopup.SEQPModel = _sEQPModel;
                chartCalcPopup._sCalculation = false;
                chartCalcPopup.SApplicatioinName = this.ApplicationName;
                chartCalcPopup.IsMet = false;

                chartCalcPopup.linkTraceDataViewEventPopup -= new Common.Controls.CalculateChart.LinkTraceDataViewEventHandlerPopup(chartViewPop_linkTraceDataViewEventPopup);
                chartCalcPopup.linkTraceDataViewEventPopup += new Common.Controls.CalculateChart.LinkTraceDataViewEventHandlerPopup(chartViewPop_linkTraceDataViewEventPopup);

                chartCalcPopup.InitializePopup();
                chartCalcPopup.ShowDialog(this);

                this.PageSearch(this._llCondition);

            }
            else if (alCheckRowIndex.Count > 1)
            {
                MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ALLOW_SINGLE_ONE), "SPC Chart"));
            }

        }

        private void ClickTemplateApplyButton()
        {
            try
            {
                if (this.bsprData.ActiveSheet.RowCount == 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }

                //ArrayList arrSaveData = new ArrayList();
                //ArrayList arrSpecMainYN = new ArrayList();
                ArrayList arrSpecRawId = new ArrayList();
                ArrayList finalData = new ArrayList();
                finalData.Add(new LinkedList());

                for (int i = 0; i < bsprData.ActiveSheet.RowCount; i++)
                {

                    if (bsprData.ActiveSheet.Cells[i, _iSelectColIndex].Value == null)
                    {
                        continue;
                    }

                    string selectFlag = CellValue(bsprData, i, _iSelectColIndex);

                    if (!selectFlag.ToUpper().Equals("TRUE"))
                    {
                        continue;
                    }
                    string chartId = CellValue(bsprData, i, _iChartIdColIndex);
                    string mainYnInfo = CellValue(bsprData, i, _iMainYnColIndex);
                    //arrSpecRawId.Add(chartId);
                    //arrSpecMainYN.Add(CellValue(bsprData, i, _iMainYnColIndex));

                    LinkedList llstConfig = new LinkedList();
                    llstConfig.Add(COLUMN.RAWID, chartId);
                    //arrSaveData.Add(llstConfig);

                    LinkedList llst = (LinkedList)finalData[finalData.Count - 1];
                    ArrayList selChartId = GetItemInfo(ref llst, "SEL_CHART_ID");
                    ArrayList mainYn = GetItemInfo(ref llst, "SPC_MAIN_YN");
                    ArrayList saveData = GetItemInfo(ref llst, "SAVE_DATA");

                    if (!selChartId.Contains(chartId))
                    {
                        selChartId.Add(chartId);
                        mainYn.Add(mainYnInfo);
                        saveData.Add(llstConfig);
                        arrSpecRawId.Add(chartId);
                    }

                    if (selChartId.Count >= this._spcRefreshCountLimit)
                    {
                        finalData.Add(new LinkedList());
                    }

                }

                if (arrSpecRawId.Count <= 0)
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                bool applyFlag = MessageBox.Show("Whether to apply template configuration to the selected item?", "Apply template configuration", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;

                if (!applyFlag)
                {
                    return;
                }
                base.MsgShow(COMMON_MSG.Save_Data);
                DataSet ds = _ws.GetSpcAutoCalculateTemplateConfig((new LinkedList()).GetSerialData());

                if (!DSUtil.CheckRowCount(ds))
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, "No template information. Please Check!");
                    return;
                }

                string autoApply = Definition.VARIABLE_N;
                if (ds.Tables[0].Rows[0]["AUTO_APPLY_YN"] != null && !string.IsNullOrEmpty(ds.Tables[0].Rows[0]["AUTO_APPLY_YN"].ToString()))
                {
                    autoApply = ds.Tables[0].Rows[0]["AUTO_APPLY_YN"].ToString();
                }
                LinkedList calConfig = new LinkedList();
                LinkedList resultConfig = new LinkedList();
                resultConfig.Add("AUTO_APPLY_YN_1", autoApply);
                resultConfig.Add("SPEC_LIMIT_1", ds.Tables[0].Rows[0]["SPEC_LIMIT"]);
                resultConfig.Add("SPEC_LIMIT_OPTION_1", ds.Tables[0].Rows[0]["SPEC_LIMIT_OPTION"]);
                resultConfig.Add("SPEC_THRESHOLD_1", ds.Tables[0].Rows[0]["SPEC_THRESHOLD"]);
                resultConfig.Add("SPEC_THRESHOLD_OFF_YN_1", ds.Tables[0].Rows[0]["SPEC_THRESHOLD_OFF_YN"]);
                resultConfig.Add("SPEC_SHIFT_CALC_YN_1", ds.Tables[0].Rows[0]["SPEC_SHIFT_CALC_YN"]);
                resultConfig.Add("SPEC_PRE_CL_COMPARISON_SKIP_YN_1", ds.Tables[0].Rows[0]["SPEC_PRE_CL_COMPARISON_SKIP_YN"]);
                resultConfig.Add("SPEC_CALC_SIDED_1", ds.Tables[0].Rows[0]["SPEC_CALC_SIDED"]);
                resultConfig.Add("SPEC_CALC_CNT_1", ds.Tables[0].Rows[0]["SPEC_CALC_CNT"]);
                resultConfig.Add("SPEC_CL_YN_1", ds.Tables[0].Rows[0]["SPEC_CL_YN"]);
                resultConfig.Add("AUTO_APPLY_YN_2", autoApply);
                resultConfig.Add("SPEC_LIMIT_2", ds.Tables[0].Rows[0]["SPEC_LIMIT"]);
                resultConfig.Add("SPEC_LIMIT_OPTION_2", ds.Tables[0].Rows[0]["SPEC_LIMIT_OPTION"]);
                resultConfig.Add("SPEC_THRESHOLD_2", ds.Tables[0].Rows[0]["SPEC_THRESHOLD"]);
                resultConfig.Add("SPEC_THRESHOLD_OFF_YN_2", ds.Tables[0].Rows[0]["SPEC_THRESHOLD_OFF_YN"]);
                resultConfig.Add("SPEC_SHIFT_CALC_YN_2", ds.Tables[0].Rows[0]["SPEC_SHIFT_CALC_YN"]);
                resultConfig.Add("SPEC_PRE_CL_COMPARISON_SKIP_YN_2", ds.Tables[0].Rows[0]["SPEC_PRE_CL_COMPARISON_SKIP_YN"]);
                resultConfig.Add("SPEC_CALC_SIDED_2", ds.Tables[0].Rows[0]["SPEC_CALC_SIDED"]);
                resultConfig.Add("SPEC_CALC_CNT_2", ds.Tables[0].Rows[0]["SPEC_CALC_CNT"]);
                resultConfig.Add("SPEC_CL_YN_2", ds.Tables[0].Rows[0]["SPEC_CL_YN"]);

                calConfig.Add("AUTOCALC_PERIOD_1", ds.Tables[0].Rows[0]["AUTOCALC_PERIOD"]);
                calConfig.Add("MIN_SAMPLES_1", ds.Tables[0].Rows[0]["MIN_SAMPLES"]);
                calConfig.Add("DEFAULT_PERIOD_1", ds.Tables[0].Rows[0]["DEFAULT_PERIOD"]);
                calConfig.Add("MAX_PERIOD_1", ds.Tables[0].Rows[0]["MAX_PERIOD"]);
                calConfig.Add("CONTROL_LIMIT_1", ds.Tables[0].Rows[0]["CONTROL_LIMIT"]);
                calConfig.Add("CONTROL_THRESHOLD_1", ds.Tables[0].Rows[0]["CONTROL_THRESHOLD"]);
                calConfig.Add("CALC_COUNT_1", ds.Tables[0].Rows[0]["CALC_COUNT"]);
                calConfig.Add("STD_YN_1", ds.Tables[0].Rows[0]["STD_YN"]);
                calConfig.Add("RAW_CL_YN_1", ds.Tables[0].Rows[0]["RAW_CL_YN"]);
                calConfig.Add("MEAN_CL_YN_1", ds.Tables[0].Rows[0]["MEAN_CL_YN"]);
                calConfig.Add("STD_CL_YN_1", ds.Tables[0].Rows[0]["STD_CL_YN"]);
                calConfig.Add("RANGE_CL_YN_1", ds.Tables[0].Rows[0]["RANGE_CL_YN"]);
                calConfig.Add("EWMA_M_CL_YN_1", ds.Tables[0].Rows[0]["EWMA_M_CL_YN"]);
                calConfig.Add("EWMA_R_CL_YN_1", ds.Tables[0].Rows[0]["EWMA_R_CL_YN"]);
                calConfig.Add("EWMA_S_CL_YN_1", ds.Tables[0].Rows[0]["EWMA_S_CL_YN"]);
                calConfig.Add("MA_CL_YN_1", ds.Tables[0].Rows[0]["MA_CL_YN"]);
                calConfig.Add("MR_CL_YN_1", ds.Tables[0].Rows[0]["MR_CL_YN"]);
                calConfig.Add("MS_CL_YN_1", ds.Tables[0].Rows[0]["MS_CL_YN"]);
                calConfig.Add("ZONE_YN_1", ds.Tables[0].Rows[0]["ZONE_YN"]);
                calConfig.Add("SHIFT_CALC_YN_1", ds.Tables[0].Rows[0]["SHIFT_CALC_YN"]);
                calConfig.Add("WITHOUT_IQR_YN_1", ds.Tables[0].Rows[0]["WITHOUT_IQR_YN"]);
                calConfig.Add("VERSION_1", ds.Tables[0].Rows[0]["VERSION"]);
                calConfig.Add("THRESHOLD_OFF_YN_1", ds.Tables[0].Rows[0]["THRESHOLD_OFF_YN"]);
                calConfig.Add("INITIAL_CALC_COUNT_1", ds.Tables[0].Rows[0]["INITIAL_CALC_COUNT"]);
                calConfig.Add("RAW_CALC_CNT_1", ds.Tables[0].Rows[0]["RAW_CALC_CNT"]);
                calConfig.Add("MEAN_CALC_CNT_1", ds.Tables[0].Rows[0]["MEAN_CALC_CNT"]);
                calConfig.Add("STD_CALC_CNT_1", ds.Tables[0].Rows[0]["STD_CALC_CNT"]);
                calConfig.Add("RANGE_CALC_CNT_1", ds.Tables[0].Rows[0]["RANGE_CALC_CNT"]);
                calConfig.Add("EWMA_M_CALC_CNT_1", ds.Tables[0].Rows[0]["EWMA_M_CALC_CNT"]);
                calConfig.Add("EWMA_R_CALC_CNT_1", ds.Tables[0].Rows[0]["EWMA_R_CALC_CNT"]);
                calConfig.Add("EWMA_S_CALC_CNT_1", ds.Tables[0].Rows[0]["EWMA_S_CALC_CNT"]);
                calConfig.Add("MA_CALC_CNT_1", ds.Tables[0].Rows[0]["MA_CALC_CNT"]);
                calConfig.Add("MR_CALC_CNT_1", ds.Tables[0].Rows[0]["MR_CALC_CNT"]);
                calConfig.Add("MS_CALC_CNT_1", ds.Tables[0].Rows[0]["MS_CALC_CNT"]);
                calConfig.Add("USE_GLOBAL_YN_1", ds.Tables[0].Rows[0]["USE_GLOBAL_YN"]);
                calConfig.Add("CONTROL_LIMIT_OPTION_1", ds.Tables[0].Rows[0]["CONTROL_LIMIT_OPTION"]);
                calConfig.Add("RAW_CALC_VALUE_1", ds.Tables[0].Rows[0]["RAW_CALC_VALUE"]);
                calConfig.Add("MEAN_CALC_VALUE_1", ds.Tables[0].Rows[0]["MEAN_CALC_VALUE"]);
                calConfig.Add("STD_CALC_VALUE_1", ds.Tables[0].Rows[0]["STD_CALC_VALUE"]);
                calConfig.Add("RANGE_CALC_VALUE_1", ds.Tables[0].Rows[0]["RANGE_CALC_VALUE"]);
                calConfig.Add("EWMA_M_CALC_VALUE_1", ds.Tables[0].Rows[0]["EWMA_M_CALC_VALUE"]);
                calConfig.Add("EWMA_R_CALC_VALUE_1", ds.Tables[0].Rows[0]["EWMA_R_CALC_VALUE"]);
                calConfig.Add("EWMA_S_CALC_VALUE_1", ds.Tables[0].Rows[0]["EWMA_S_CALC_VALUE"]);
                calConfig.Add("MA_CALC_VALUE_1", ds.Tables[0].Rows[0]["MA_CALC_VALUE"]);
                calConfig.Add("MR_CALC_VALUE_1", ds.Tables[0].Rows[0]["MR_CALC_VALUE"]);
                calConfig.Add("MS_CALC_VALUE_1", ds.Tables[0].Rows[0]["MS_CALC_VALUE"]);
                calConfig.Add("RAW_CALC_OPTION_1", ds.Tables[0].Rows[0]["RAW_CALC_OPTION"]);
                calConfig.Add("MEAN_CALC_OPTION_1", ds.Tables[0].Rows[0]["MEAN_CALC_OPTION"]);
                calConfig.Add("STD_CALC_OPTION_1", ds.Tables[0].Rows[0]["STD_CALC_OPTION"]);
                calConfig.Add("RANGE_CALC_OPTION_1", ds.Tables[0].Rows[0]["RANGE_CALC_OPTION"]);
                calConfig.Add("EWMA_M_CALC_OPTION_1", ds.Tables[0].Rows[0]["EWMA_M_CALC_OPTION"]);
                calConfig.Add("EWMA_R_CALC_OPTION_1", ds.Tables[0].Rows[0]["EWMA_R_CALC_OPTION"]);
                calConfig.Add("EWMA_S_CALC_OPTION_1", ds.Tables[0].Rows[0]["EWMA_S_CALC_OPTION"]);
                calConfig.Add("MA_CALC_OPTION_1", ds.Tables[0].Rows[0]["MA_CALC_OPTION"]);
                calConfig.Add("MR_CALC_OPTION_1", ds.Tables[0].Rows[0]["MR_CALC_OPTION"]);
                calConfig.Add("MS_CALC_OPTION_1", ds.Tables[0].Rows[0]["MS_CALC_OPTION"]);
                calConfig.Add("RAW_CALC_SIDED_1", ds.Tables[0].Rows[0]["RAW_CALC_SIDED"]);
                calConfig.Add("MEAN_CALC_SIDED_1", ds.Tables[0].Rows[0]["MEAN_CALC_SIDED"]);
                calConfig.Add("STD_CALC_SIDED_1", ds.Tables[0].Rows[0]["STD_CALC_SIDED"]);
                calConfig.Add("RANGE_CALC_SIDED_1", ds.Tables[0].Rows[0]["RANGE_CALC_SIDED"]);
                calConfig.Add("EWMA_M_CALC_SIDED_1", ds.Tables[0].Rows[0]["EWMA_M_CALC_SIDED"]);
                calConfig.Add("EWMA_R_CALC_SIDED_1", ds.Tables[0].Rows[0]["EWMA_R_CALC_SIDED"]);
                calConfig.Add("EWMA_S_CALC_SIDED_1", ds.Tables[0].Rows[0]["EWMA_S_CALC_SIDED"]);
                calConfig.Add("MA_CALC_SIDED_1", ds.Tables[0].Rows[0]["MA_CALC_SIDED"]);
                calConfig.Add("MR_CALC_SIDED_1", ds.Tables[0].Rows[0]["MR_CALC_SIDED"]);
                calConfig.Add("MS_CALC_SIDED_1", ds.Tables[0].Rows[0]["MS_CALC_SIDED"]);
                calConfig.Add("AUTO_CALC_TYPE_1", ds.Tables[0].Rows[0]["AUTO_CALC_TYPE"]);
                calConfig.Add("SAMPLE_RAW_PERIOD_1", ds.Tables[0].Rows[0]["SAMPLE_RAW_PERIOD"]);
                calConfig.Add("SAMPLE_RAW_CNT_1", ds.Tables[0].Rows[0]["SAMPLE_RAW_CNT"]);
                calConfig.Add("SAMPLE_RAW_CALC_CNT_1", ds.Tables[0].Rows[0]["SAMPLE_RAW_CALC_CNT"]);
                calConfig.Add("SAMPLE_RAW_INITIAL_CNT_1", ds.Tables[0].Rows[0]["SAMPLE_RAW_INITIAL_CNT"]);
                calConfig.Add("SAMPLE_STATS_PERIOD_1", ds.Tables[0].Rows[0]["SAMPLE_STATS_PERIOD"]);
                calConfig.Add("SAMPLE_STATS_CNT_1", ds.Tables[0].Rows[0]["SAMPLE_STATS_CNT"]);
                calConfig.Add("SAMPLE_STATS_CALC_CNT_1", ds.Tables[0].Rows[0]["SAMPLE_STATS_CALC_CNT"]);
                calConfig.Add("SAMPLE_STATS_INITIAL_CNT_1", ds.Tables[0].Rows[0]["SAMPLE_STATS_INITIAL_CNT"]);
                calConfig.Add("SAMPLE_WITHOUT_OOS_YN_1", ds.Tables[0].Rows[0]["SAMPLE_WITHOUT_OOS_YN"]);
                calConfig.Add("PRE_CL_COMPARISON_SKIP_YN_1", ds.Tables[0].Rows[0]["PRE_CL_COMPARISON_SKIP_YN"]);

                calConfig.Add("AUTOCALC_PERIOD_2", ds.Tables[0].Rows[0]["AUTOCALC_PERIOD"]);
                calConfig.Add("MIN_SAMPLES_2", ds.Tables[0].Rows[0]["MIN_SAMPLES"]);
                calConfig.Add("DEFAULT_PERIOD_2", ds.Tables[0].Rows[0]["DEFAULT_PERIOD"]);
                calConfig.Add("MAX_PERIOD_2", ds.Tables[0].Rows[0]["MAX_PERIOD"]);
                calConfig.Add("CONTROL_LIMIT_2", ds.Tables[0].Rows[0]["CONTROL_LIMIT"]);
                calConfig.Add("CONTROL_THRESHOLD_2", ds.Tables[0].Rows[0]["CONTROL_THRESHOLD"]);
                calConfig.Add("CALC_COUNT_2", ds.Tables[0].Rows[0]["CALC_COUNT"]);
                calConfig.Add("STD_YN_2", ds.Tables[0].Rows[0]["STD_YN"]);
                calConfig.Add("RAW_CL_YN_2", ds.Tables[0].Rows[0]["RAW_CL_YN"]);
                calConfig.Add("MEAN_CL_YN_2", ds.Tables[0].Rows[0]["MEAN_CL_YN"]);
                calConfig.Add("STD_CL_YN_2", ds.Tables[0].Rows[0]["STD_CL_YN"]);
                calConfig.Add("RANGE_CL_YN_2", ds.Tables[0].Rows[0]["RANGE_CL_YN"]);
                calConfig.Add("EWMA_M_CL_YN_2", ds.Tables[0].Rows[0]["EWMA_M_CL_YN"]);
                calConfig.Add("EWMA_R_CL_YN_2", ds.Tables[0].Rows[0]["EWMA_R_CL_YN"]);
                calConfig.Add("EWMA_S_CL_YN_2", ds.Tables[0].Rows[0]["EWMA_S_CL_YN"]);
                calConfig.Add("MA_CL_YN_2", ds.Tables[0].Rows[0]["MA_CL_YN"]);
                calConfig.Add("MR_CL_YN_2", ds.Tables[0].Rows[0]["MR_CL_YN"]);
                calConfig.Add("MS_CL_YN_2", ds.Tables[0].Rows[0]["MS_CL_YN"]);
                calConfig.Add("ZONE_YN_2", ds.Tables[0].Rows[0]["ZONE_YN"]);
                calConfig.Add("SHIFT_CALC_YN_2", ds.Tables[0].Rows[0]["SHIFT_CALC_YN"]);
                calConfig.Add("WITHOUT_IQR_YN_2", ds.Tables[0].Rows[0]["WITHOUT_IQR_YN"]);
                calConfig.Add("VERSION_2", ds.Tables[0].Rows[0]["VERSION"]);
                calConfig.Add("THRESHOLD_OFF_YN_2", ds.Tables[0].Rows[0]["THRESHOLD_OFF_YN"]);
                calConfig.Add("INITIAL_CALC_COUNT_2", ds.Tables[0].Rows[0]["INITIAL_CALC_COUNT"]);
                calConfig.Add("RAW_CALC_CNT_2", ds.Tables[0].Rows[0]["RAW_CALC_CNT"]);
                calConfig.Add("MEAN_CALC_CNT_2", ds.Tables[0].Rows[0]["MEAN_CALC_CNT"]);
                calConfig.Add("STD_CALC_CNT_2", ds.Tables[0].Rows[0]["STD_CALC_CNT"]);
                calConfig.Add("RANGE_CALC_CNT_2", ds.Tables[0].Rows[0]["RANGE_CALC_CNT"]);
                calConfig.Add("EWMA_M_CALC_CNT_2", ds.Tables[0].Rows[0]["EWMA_M_CALC_CNT"]);
                calConfig.Add("EWMA_R_CALC_CNT_2", ds.Tables[0].Rows[0]["EWMA_R_CALC_CNT"]);
                calConfig.Add("EWMA_S_CALC_CNT_2", ds.Tables[0].Rows[0]["EWMA_S_CALC_CNT"]);
                calConfig.Add("MA_CALC_CNT_2", ds.Tables[0].Rows[0]["MA_CALC_CNT"]);
                calConfig.Add("MR_CALC_CNT_2", ds.Tables[0].Rows[0]["MR_CALC_CNT"]);
                calConfig.Add("MS_CALC_CNT_2", ds.Tables[0].Rows[0]["MS_CALC_CNT"]);
                calConfig.Add("USE_GLOBAL_YN_2", ds.Tables[0].Rows[0]["USE_GLOBAL_YN"]);
                calConfig.Add("CONTROL_LIMIT_OPTION_2", ds.Tables[0].Rows[0]["CONTROL_LIMIT_OPTION"]);
                calConfig.Add("RAW_CALC_VALUE_2", ds.Tables[0].Rows[0]["RAW_CALC_VALUE"]);
                calConfig.Add("MEAN_CALC_VALUE_2", ds.Tables[0].Rows[0]["MEAN_CALC_VALUE"]);
                calConfig.Add("STD_CALC_VALUE_2", ds.Tables[0].Rows[0]["STD_CALC_VALUE"]);
                calConfig.Add("RANGE_CALC_VALUE_2", ds.Tables[0].Rows[0]["RANGE_CALC_VALUE"]);
                calConfig.Add("EWMA_M_CALC_VALUE_2", ds.Tables[0].Rows[0]["EWMA_M_CALC_VALUE"]);
                calConfig.Add("EWMA_R_CALC_VALUE_2", ds.Tables[0].Rows[0]["EWMA_R_CALC_VALUE"]);
                calConfig.Add("EWMA_S_CALC_VALUE_2", ds.Tables[0].Rows[0]["EWMA_S_CALC_VALUE"]);
                calConfig.Add("MA_CALC_VALUE_2", ds.Tables[0].Rows[0]["MA_CALC_VALUE"]);
                calConfig.Add("MR_CALC_VALUE_2", ds.Tables[0].Rows[0]["MR_CALC_VALUE"]);
                calConfig.Add("MS_CALC_VALUE_2", ds.Tables[0].Rows[0]["MS_CALC_VALUE"]);
                calConfig.Add("RAW_CALC_OPTION_2", ds.Tables[0].Rows[0]["RAW_CALC_OPTION"]);
                calConfig.Add("MEAN_CALC_OPTION_2", ds.Tables[0].Rows[0]["MEAN_CALC_OPTION"]);
                calConfig.Add("STD_CALC_OPTION_2", ds.Tables[0].Rows[0]["STD_CALC_OPTION"]);
                calConfig.Add("RANGE_CALC_OPTION_2", ds.Tables[0].Rows[0]["RANGE_CALC_OPTION"]);
                calConfig.Add("EWMA_M_CALC_OPTION_2", ds.Tables[0].Rows[0]["EWMA_M_CALC_OPTION"]);
                calConfig.Add("EWMA_R_CALC_OPTION_2", ds.Tables[0].Rows[0]["EWMA_R_CALC_OPTION"]);
                calConfig.Add("EWMA_S_CALC_OPTION_2", ds.Tables[0].Rows[0]["EWMA_S_CALC_OPTION"]);
                calConfig.Add("MA_CALC_OPTION_2", ds.Tables[0].Rows[0]["MA_CALC_OPTION"]);
                calConfig.Add("MR_CALC_OPTION_2", ds.Tables[0].Rows[0]["MR_CALC_OPTION"]);
                calConfig.Add("MS_CALC_OPTION_2", ds.Tables[0].Rows[0]["MS_CALC_OPTION"]);
                calConfig.Add("RAW_CALC_SIDED_2", ds.Tables[0].Rows[0]["RAW_CALC_SIDED"]);
                calConfig.Add("MEAN_CALC_SIDED_2", ds.Tables[0].Rows[0]["MEAN_CALC_SIDED"]);
                calConfig.Add("STD_CALC_SIDED_2", ds.Tables[0].Rows[0]["STD_CALC_SIDED"]);
                calConfig.Add("RANGE_CALC_SIDED_2", ds.Tables[0].Rows[0]["RANGE_CALC_SIDED"]);
                calConfig.Add("EWMA_M_CALC_SIDED_2", ds.Tables[0].Rows[0]["EWMA_M_CALC_SIDED"]);
                calConfig.Add("EWMA_R_CALC_SIDED_2", ds.Tables[0].Rows[0]["EWMA_R_CALC_SIDED"]);
                calConfig.Add("EWMA_S_CALC_SIDED_2", ds.Tables[0].Rows[0]["EWMA_S_CALC_SIDED"]);
                calConfig.Add("MA_CALC_SIDED_2", ds.Tables[0].Rows[0]["MA_CALC_SIDED"]);
                calConfig.Add("MR_CALC_SIDED_2", ds.Tables[0].Rows[0]["MR_CALC_SIDED"]);
                calConfig.Add("MS_CALC_SIDED_2", ds.Tables[0].Rows[0]["MS_CALC_SIDED"]);
                calConfig.Add("AUTO_CALC_TYPE_2", ds.Tables[0].Rows[0]["AUTO_CALC_TYPE"]);
                calConfig.Add("SAMPLE_RAW_PERIOD_2", ds.Tables[0].Rows[0]["SAMPLE_RAW_PERIOD"]);
                calConfig.Add("SAMPLE_RAW_CNT_2", ds.Tables[0].Rows[0]["SAMPLE_RAW_CNT"]);
                calConfig.Add("SAMPLE_RAW_CALC_CNT_2", ds.Tables[0].Rows[0]["SAMPLE_RAW_CALC_CNT"]);
                calConfig.Add("SAMPLE_RAW_INITIAL_CNT_2", ds.Tables[0].Rows[0]["SAMPLE_RAW_INITIAL_CNT"]);
                calConfig.Add("SAMPLE_STATS_PERIOD_2", ds.Tables[0].Rows[0]["SAMPLE_STATS_PERIOD"]);
                calConfig.Add("SAMPLE_STATS_CNT_2", ds.Tables[0].Rows[0]["SAMPLE_STATS_CNT"]);
                calConfig.Add("SAMPLE_STATS_CALC_CNT_2", ds.Tables[0].Rows[0]["SAMPLE_STATS_CALC_CNT"]);
                calConfig.Add("SAMPLE_STATS_INITIAL_CNT_2", ds.Tables[0].Rows[0]["SAMPLE_STATS_INITIAL_CNT"]);
                calConfig.Add("SAMPLE_WITHOUT_OOS_YN_2", ds.Tables[0].Rows[0]["SAMPLE_WITHOUT_OOS_YN"]);
                calConfig.Add("PRE_CL_COMPARISON_SKIP_YN_2", ds.Tables[0].Rows[0]["PRE_CL_COMPARISON_SKIP_YN"]);

                for (int i = 0; i < finalData.Count; i++)
                {

                    LinkedList llst = (LinkedList)finalData[i];
                    ArrayList selChartId = GetItemInfo(ref llst, "SEL_CHART_ID");
                    ArrayList mainYn = GetItemInfo(ref llst, "SPC_MAIN_YN");
                    ArrayList saveData = GetItemInfo(ref llst, "SAVE_DATA");

                    LinkedList llstData = new LinkedList();
                    llstData.Add(TABLE.DATA_SAVE_UPDATE, saveData);
                    llstData.Add(COLUMN.CHANGED_ITEMS, "Config,Limit");
                    llstData.Add("AUTOCALC_YN", ds.Tables[0].Rows[0]["AUTO_CAL_YN"]);
                    llstData.Add("IS_AUTO_CAL_CONFIG", Definition.VARIABLE_Y);
                    llstData.Add("AUTOCALC_RESULT_CONFIG", resultConfig);
                    llstData.Add("AUTO_CAL_CONFIG", calConfig);
                    llstData.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                    bool bResult = _ws.SaveSPCModelConfigData(llstData.GetSerialData());

                    if (bResult)
                    {
                        LinkedList lnkLstRefresh = new LinkedList();
                        lnkLstRefresh.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
                        lnkLstRefresh.Add(Definition.CONDITION_KEY_FUNCTION, "update");
                        lnkLstRefresh.Add(COLUMN.CHANGED_ITEMS, "Config,Limit");
                        lnkLstRefresh.Add(Definition.DynamicCondition_Condition_key.RAWID, selChartId);
                        lnkLstRefresh.Add(Definition.DynamicCondition_Condition_key.MAIN_YN, mainYn);
                        bResult = this._ws.RefreshSPCModelSpecData(lnkLstRefresh.GetSerialData());
                    }

                    if (!bResult)
                    {
                        base.MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_FAIL_SAVE_CHANGE_DATA));
                        return;
                    }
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

        private void SpecialCellBackColor(int startRow, int endRow)
        {
            if (startRow > endRow)
                return;

            if (startRow < 0)
                startRow = 0;
            if (endRow < 0 || endRow > bsprData.ActiveSheet.RowCount)
                endRow = bsprData.ActiveSheet.RowCount;
            Console.Out.WriteLine($"Cell Color Start: {DateTime.Now.ToString()}");
            do
            {
                Console.Out.WriteLine($"Cell Color row:{startRow} begin time: {DateTime.Now.ToString()}");
                string sLSL = CellValue(this.bsprData, startRow, _iLslExistColIndex);
                string sUSL = CellValue(this.bsprData, startRow, _iUslExistColIndex);
                string sRawUCL = CellValue(this.bsprData, startRow, _iRawUclExistColIndex);
                string sRawLCL = CellValue(this.bsprData, startRow, _iRawLclExistColIndex);

                string sLSLCal = CellValue(this.bsprData, startRow, _iLslCalColIndex);
                string sUSLCal = CellValue(this.bsprData, startRow, _iUslCalColIndex);
                string sRawUCLCal = CellValue(this.bsprData, startRow, _iRawUclCalColIndex);
                string sRawLCLCal = CellValue(this.bsprData, startRow, _iRawLclCalColIndex);
                string sCenterCal = CellValue(this.bsprData, startRow, _iCenterCalColIndex);
                string sTargetCal = CellValue(this.bsprData, startRow, _iTargetCalColIndex);

                if (string.IsNullOrEmpty(sLSLCal))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iApplyLslColIndex].Locked = true;
                }

                if (string.IsNullOrEmpty(sUSLCal))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iApplyUslColIndex].Locked = true;
                }

                if (string.IsNullOrEmpty(sRawUCLCal))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iApplyUclColIndex].Locked = true;
                }

                if (string.IsNullOrEmpty(sRawLCLCal))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iApplyLclColIndex].Locked = true;
                }

                if (string.IsNullOrEmpty(sCenterCal))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iApplyCenterColIndex].Locked = true;
                }

                if (string.IsNullOrEmpty(sTargetCal))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iApplyTargetColIndex].Locked = true;
                }

                //usl
                if (LimitCompare(sUSL, sUSLCal, true))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iUslCalColIndex].BackColor = Color.Yellow;
                }

                //lsl
                if (LimitCompare(sLSL, sLSLCal, false))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iLslCalColIndex].BackColor = Color.Yellow;
                }

                //ucl
                if (LimitCompare(sRawUCL, sRawUCLCal, true))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iRawUclCalColIndex].BackColor = Color.Yellow;
                }

                //lcl
                if (LimitCompare(sRawLCL, sRawLCLCal, false))
                {
                    this.bsprData.ActiveSheet.Cells[startRow, _iRawLclCalColIndex].BackColor = Color.Yellow;
                }
                startRow++;
                Console.Out.WriteLine($"Cell Color row:{startRow} end time: {DateTime.Now.ToString()}");
            } while (startRow < endRow);

            Console.Out.WriteLine($"Cell Color End: {DateTime.Now.ToString()}");
        }

        private bool LimitCompare(string valStr,string calStr,bool upperYN)
        {
            bool result = false;
            double val = 0.0d, cal = 0.0d;
            if (string.IsNullOrEmpty(valStr) && !string.IsNullOrEmpty(calStr))
            {
                result = true;
            }

            else if (!string.IsNullOrEmpty(valStr) && !string.IsNullOrEmpty(calStr))
            {
                double.TryParse(valStr, out val);
                double.TryParse(calStr, out cal);
                if ((upperYN && val < cal) || (!upperYN && val > cal))
                {
                    result = true;
                }
            }
            return result;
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


        #endregion


    }
}
