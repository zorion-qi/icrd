using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.Page.Common;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;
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
        private DataSet _ds_ContextRule;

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
        private int _iCenterExistColIndex = -1;
        private int _iApplyUslColIndex = -1;
        private int _iUslCalColIndex = -1;
        private int _iApplyLslColIndex = -1;
        private int _iLslCalColIndex = -1;
        private int _iApplyTargetColIndex = -1;
        private int _iTargetCalColIndex = -1;
        private int _iApplyUclColIndex = -1;
        private int _iUclCalColIndex = -1;
        private int _iApplyLclColIndex = -1;
        private int _iLclCalColIndex = -1;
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
                bsprData.ClearData();
                LinkedList llst = new LinkedList();
                llst.Add(Definition.CONDITION_KEY_MODEL_RAWID, arrSPCModelRawId);
                DataSet ds = _ws.GetSpcAutoCalculateResult(llst.GetSerialData());
                if (!DSUtil.CheckRowCount(ds))
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_INFO_NO_DATA)));
                    return;
                }
                bsprData.DataSet = ds;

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
            _iUclExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("UCL EXIST")];
            _iLclExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("LCL EXIST")];
            _iCenterExistColIndex = (int)slColumnIndex[GetMultiLanguageValue("CENTER")];
            _iApplyUslColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY USL")];
            _iUslCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("USL Calc")];
            _iApplyLslColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY LSL")];
            _iLslCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("LSL Calc")];
            _iApplyTargetColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY TARGET")];
            _iTargetCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("TARGET Calc")];
            _iApplyUclColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY UCL")];
            _iUclCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("UCL Calc")];
            _iApplyLclColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY LCL")];
            _iLclCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("LCL Calc")];
            _iApplyCenterColIndex = (int)slColumnIndex[GetMultiLanguageValue("APPLY CENTER")];
            _iCenterCalColIndex = (int)slColumnIndex[GetMultiLanguageValue("LCL Center")];
            this._Initialization.SetCheckColumnHeader(this.bsprData, _iSelectColIndex);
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
                    if (e.Column == _iSelectColIndex || e.Column == _iApplyUslColIndex
                        || e.Column == _iApplyLslColIndex || e.Column == _iApplyTargetColIndex
                        || e.Column == _iApplyUclColIndex || e.Column == _iApplyLclColIndex || e.Column == _iApplyCenterColIndex)
                    {
                        FarPoint.Win.Spread.CellType.ICellType ct = this.bsprData.ActiveSheet.ColumnHeader.Cells[e.Row, e.Column].CellType;
                        if (ct is FarPoint.Win.Spread.CellType.CheckBoxCellType)
                        {
                            this._Initialization.SetCheckColumnHeaderStatus(this.bsprData, e.Column);
                        }
                    }
                }
            }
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
            bsprData.ActiveSheet.Cells[e.Row, _iModifyColIndex].Value = true;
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
                    string chartId = CellValue(bsprData, i, _iChartIdColIndex);
                    arrSpecRawId.Add(chartId);
                    arrSpecMainYN.Add(CellValue(bsprData, i, _iMainYnColIndex));

                    LinkedList llstConfig = new LinkedList();
                    llstConfig.Add(COLUMN.RAWID, chartId);
                    llstConfig.Add(COLUMN.UPPER_SPEC, CellValue(bsprData, i, _iUslExistColIndex));
                    llstConfig.Add(COLUMN.LOWER_SPEC, CellValue(bsprData, i, _iLslExistColIndex));
                    llstConfig.Add(COLUMN.RAW_UCL, CellValue(bsprData, i, _iUclExistColIndex));
                    llstConfig.Add(COLUMN.RAW_LCL, CellValue(bsprData, i, _iLclExistColIndex));
                    llstConfig.Add(COLUMN.TARGET, CellValue(bsprData, i, _iTargetExistColIndex));
                    llstConfig.Add(COLUMN.RAW_CENTER_LINE, CellValue(bsprData, i, _iCenterExistColIndex));
                    string autoCalcYn = CellValue(bsprData, i, _iAutoCalYnColIndex);
                    llstConfig.Add(COLUMN.AUTOCALC_YN, ("TRUE".Equals(autoCalcYn.ToUpper()) || "1".Equals(autoCalcYn.ToUpper())) ? "Y" : "N");
                    string autoApplyYn = CellValue(bsprData, i, _iAutoApplyColIndex);
                    llstConfig.Add("AUTO_APPLY_YN", ("TRUE".Equals(autoApplyYn.ToUpper()) || "1".Equals(autoApplyYn.ToUpper())) ? "Y" : "N");
                    arrSaveData.Add(llstConfig);
                }

                if (arrSaveData.Count<=0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                LinkedList llstData = new LinkedList();
                llstData.Add(TABLE.DATA_SAVE_UPDATE, arrSaveData);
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

        private void ClickDrawChartButton()
        {
            if (bsprData.ActiveSheet.RowCount <= 0) return;

            ArrayList alCheckRowIndex = this.bsprData.GetCheckedList(0);

            if (alCheckRowIndex.Count == 0)
            {
                MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_ROW", null, null);
                return;
            }

            this.bTabControl.TabPages.Clear();
            foreach(int rowIndex in alCheckRowIndex)
            {
                string modelConfigRawid = CellValue(bsprData, rowIndex, _iChartIdColIndex);
                TabPage tabPage = new TabPage();
                tabPage.Text = $"Chart:{modelConfigRawid}   ";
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

                ArrayList arrSaveData = new ArrayList();
                ArrayList arrSpecMainYN = new ArrayList();
                ArrayList arrSpecRawId = new ArrayList();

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
                    arrSpecRawId.Add(chartId);
                    arrSpecMainYN.Add(CellValue(bsprData, i, _iMainYnColIndex));

                    LinkedList llstConfig = new LinkedList();
                    llstConfig.Add(COLUMN.RAWID, chartId);
                    arrSaveData.Add(llstConfig);
                }

                if (arrSaveData.Count <= 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW)));
                    return;
                }

                DataSet ds = _ws.GetSpcAutoCalculateTemplateConfig((new LinkedList()).GetSerialData());

                if (!DSUtil.CheckRowCount(ds))
                {
                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, "No template information. Please Check!");
                    return;
                }

                LinkedList calConfig = new LinkedList();
                LinkedList resultConfig = new LinkedList();
                resultConfig.Add("AUTO_APPLY_YN_1", ds.Tables[0].Rows[0]["AUTO_APPLY_YN"]);
                resultConfig.Add("SPEC_LIMIT_1", ds.Tables[0].Rows[0]["SPEC_LIMIT"]);
                resultConfig.Add("SPEC_LIMIT_OPTION_1", ds.Tables[0].Rows[0]["SPEC_LIMIT_OPTION"]);
                resultConfig.Add("SPEC_THRESHOLD_1", ds.Tables[0].Rows[0]["SPEC_THRESHOLD"]);
                resultConfig.Add("SPEC_THRESHOLD_OFF_YN_1", ds.Tables[0].Rows[0]["SPEC_THRESHOLD_OFF_YN"]);
                resultConfig.Add("SPEC_SHIFT_CALC_YN_1", ds.Tables[0].Rows[0]["SPEC_SHIFT_CALC_YN"]);
                resultConfig.Add("SPEC_PRE_CL_COMPARISON_SKIP_YN_1", ds.Tables[0].Rows[0]["SPEC_PRE_CL_COMPARISON_SKIP_YN"]);
                resultConfig.Add("SPEC_CALC_SIDED_1", ds.Tables[0].Rows[0]["SPEC_CALC_SIDED"]);
                resultConfig.Add("AUTO_APPLY_YN_2", ds.Tables[0].Rows[0]["AUTO_APPLY_YN"]);
                resultConfig.Add("SPEC_LIMIT_2", ds.Tables[0].Rows[0]["SPEC_LIMIT"]);
                resultConfig.Add("SPEC_LIMIT_OPTION_2", ds.Tables[0].Rows[0]["SPEC_LIMIT_OPTION"]);
                resultConfig.Add("SPEC_THRESHOLD_2", ds.Tables[0].Rows[0]["SPEC_THRESHOLD"]);
                resultConfig.Add("SPEC_THRESHOLD_OFF_YN_2", ds.Tables[0].Rows[0]["SPEC_THRESHOLD_OFF_YN"]);
                resultConfig.Add("SPEC_SHIFT_CALC_YN_2", ds.Tables[0].Rows[0]["SPEC_SHIFT_CALC_YN"]);
                resultConfig.Add("SPEC_PRE_CL_COMPARISON_SKIP_YN_2", ds.Tables[0].Rows[0]["SPEC_PRE_CL_COMPARISON_SKIP_YN"]);
                resultConfig.Add("SPEC_CALC_SIDED_2", ds.Tables[0].Rows[0]["SPEC_CALC_SIDED"]);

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


                LinkedList llstData = new LinkedList();
                llstData.Add(TABLE.DATA_SAVE_UPDATE, arrSaveData);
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
