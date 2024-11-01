using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Collections;
using System.IO;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.DataHandler;

using BISTel.eFDC.Condition.View;
using BISTel.eFDC.Common;
using BISTel.eFDC.Page.View.Popup;
using BISTel.eFDC.Page.Common;
using BISTel.PeakPerformance.Client.BaseUserCtrl.ProgressBar;
using BISTel.eFDC.Page.Admin.DataRestriction.Data;
using BISTel.eFDC.Page.Common.Condition.Data;
using BISTel.eSPC.Custom.Page.Common.PageQueryWorker;

namespace BISTel.eSPC.Custom.Page.View
{
    public partial class LotHistoryViewPUC : BasePageUCtrl
    {
        #region : Field

        Popup.AlarmFaultWarningListPopup AlarmListPopup = new Popup.AlarmFaultWarningListPopup();

        private Initialization _Initialization;
        private MultiLanguageHandler _mlthandler;

        private LinkedList _lnklstSearchCondition = new LinkedList();

        private SortedList _slTrackingBtnList = new SortedList();
        private SortedList _slValueHistoryBtnList = new SortedList();
        private SortedList _slValueSummaryData = new SortedList();//2015-05-12 dkshin Summary Export 추가
        private SortedList _slLotColumnIndex = new SortedList();

        private DataSet _dsSearchLot = null;
        private DataSet _dsAllHistory = new DataSet();

        private FarPoint.Win.Spread.SheetView _svOriginValueHistory = null; //Null값을 이전값으로 표시하기 이전의 고유의 SheetView

        private LinkedList _condition = new LinkedList();

        private bool _bTempData = false;
        private bool _bLoadValueHistory = false;
        private bool _bSortAsc = false;

        private string _sAdvancedSearchFormula = string.Empty;

        ArrayList alEqpParamAlias = new ArrayList();
        ArrayList alEqpParamAlias_Single = new ArrayList();
        ArrayList alEqpParamAlias_TrendChart = new ArrayList();
        private ArrayList alFaultParamAlias = new ArrayList();

        //kal : Phase2 Metrology Result Visualization
        LinkedList llstMetData = new LinkedList();
        LinkedList llstContextData = new LinkedList();

        List<string> _addcontextList = new List<string>();

        private int _nContextCount = 0;
        private ArrayList alBLOBContext = new ArrayList();
        private string[] _saUnits = null;

        bool _isViewCondition;

        //#[Column Move 수정]
        SortedList<string, string> _lstColumns;

        private EqpRestriction _eqpRestrictFilter = null;
        private DataRestriction _dataRestrictionFilter = null;

        #endregion

        #region : Override

        public override LinkedList GetCurrentContext()
        {
            string sConfigData = BISTel.PeakPerformance.Client.CommonLibrary.Configuration.getInstance().CustomConfig("fdc_page_navigate_with_dcinfo");
            _isViewCondition = sConfigData.ToLower().Equals("true") ? true : false;

            if (!_isViewCondition)
            {
                return null;
            }

            if (_condition == null || _condition.Count < 1)
            {
                return null;
            }

            LinkedList llsend = new LinkedList();
            ArrayList condtionKey = _condition.GetKeyList();

            if (_condition.Contains(Definition.CONDITION_SEARCH_KEY_EQP))
            {
                DataTable dtEFDC_EQP_ID = ((DataTable)_condition[Definition.CONDITION_SEARCH_KEY_EQP]).Copy();
                llsend.Add(Definition.CONDITION_SEARCH_KEY_EQP, dtEFDC_EQP_ID);
            }
            else if (_condition.Contains(Definition.CONDITION_SEARCH_KEY_EQPMODEL))
            {
                DataTable dtEFDC_EQPMODEL = ((DataTable)_condition[Definition.CONDITION_SEARCH_KEY_EQPMODEL]).Copy();
                llsend.Add(Definition.CONDITION_SEARCH_KEY_EQPMODEL, dtEFDC_EQPMODEL);
            }
            else if (_condition.Contains(Definition.CONDITION_SEARCH_KEY_AREA))
            {
                DataTable dtEFDC_AREA = ((DataTable)_condition[Definition.CONDITION_SEARCH_KEY_AREA]).Copy();
                llsend.Add(Definition.CONDITION_SEARCH_KEY_AREA, dtEFDC_AREA);
            }
            else if (_condition.Contains(Definition.CONDITION_SEARCH_KEY_LINE))
            {
                DataTable dtEFDC_LINE = ((DataTable)_condition[Definition.CONDITION_SEARCH_KEY_LINE]).Copy();
                llsend.Add(Definition.CONDITION_SEARCH_KEY_LINE, dtEFDC_LINE);
            }

            if (_condition.Contains(Definition.CONDITION_SEARCH_KEY_MODULE))
            {
                int totalCount = 0;
                for (int i = 0; i < condtionKey.Count; i++)
                {
                    string keyName = condtionKey[i].ToString();

                    if (keyName.Contains("EFDC_MODULENAME_"))
                    {
                        totalCount++;
                    }
                }
                if (totalCount == 0)
                {
                    DataTable dtEFDC_MODULENAME = ((DataTable)_condition[Definition.CONDITION_SEARCH_KEY_MODULE]).Copy();
                    llsend.Add(Definition.CONDITION_SEARCH_KEY_MODULE, dtEFDC_MODULENAME);
                }
                else
                {
                    string resultColumn = "EFDC_MODULENAME_" + totalCount.ToString();
                    DataTable dtEFDC_MODULENAME = ((DataTable)_condition[resultColumn]).Copy();
                    DataSet dsEFDC_MODULENAME = new DataSet();
                    dsEFDC_MODULENAME.Merge(dtEFDC_MODULENAME);

                    for (int i = totalCount - 1; i > 0; i--)
                    {
                        string sTemp = "EFDC_MODULENAME_" + i.ToString();
                        DataTable dtTemp = ((DataTable)_condition[sTemp]).Copy();
                        dsEFDC_MODULENAME.Tables[0].Merge(dtTemp);
                    }

                    DataTable dtMODULENAME = ((DataTable)_condition[Definition.CONDITION_SEARCH_KEY_MODULE]).Copy();
                    dsEFDC_MODULENAME.Tables[0].Merge(dtMODULENAME);

                    DataRow[] selectedRow = dsEFDC_MODULENAME.Tables[0].Select("CHECKED = 'F'");

                    if (selectedRow.Length > 0)
                    {
                        foreach (DataRow row in selectedRow)
                        {
                            dsEFDC_MODULENAME.Tables[0].Rows.Remove(row);
                        }
                    }

                    llsend.Add(Definition.CONDITION_SEARCH_KEY_MODULE, dsEFDC_MODULENAME.Tables[0]);
                }
            }

            DataTable dtDateTimePeriod = ((DataTable)_condition[Definition.CONDITION_SEARCH_KEY_PERIOD]).Copy();
            DataTable dtDateTimeFrom = ((DataTable)_condition[Definition.CONDITION_SEARCH_KEY_FROMDATE]).Copy();
            DataTable dtDateTimeTo = ((DataTable)_condition[Definition.CONDITION_SEARCH_KEY_TODATE]).Copy();
            llsend.Add(Definition.CONDITION_SEARCH_KEY_PERIOD, dtDateTimePeriod);
            llsend.Add(Definition.CONDITION_SEARCH_KEY_FROMDATE, dtDateTimeFrom);
            llsend.Add(Definition.CONDITION_SEARCH_KEY_TODATE, dtDateTimeTo);

            return llsend;
        }

        public override void SetPreviousContext(LinkedList ll)
        {
            if (ll == null)
            {
                return;
            }

            LinkedList llReceive = ll;
            if (llReceive.Contains(Definition.CONDITION_SEARCH_KEY_DCP_ID) && llReceive.Contains(Definition.CONDITION_SEARCH_KEY_PARAM))
            {
                DataTable dtEfdcDcpId = (DataTable)llReceive[Definition.CONDITION_SEARCH_KEY_DCP_ID];
                DataTable dtPARAM = (DataTable)llReceive[Definition.CONDITION_SEARCH_KEY_PARAM];

                int totalCount = 0;
                foreach (DataColumn col in dtPARAM.Columns)
                {
                    string colName = col.ColumnName;

                    if (colName.Contains("EFDC_MODULENAME_"))
                    {
                        totalCount++;
                    }
                }
                if (totalCount > 0)
                {
                    string resultColumn = "EFDC_MODULENAME_" + totalCount.ToString();

                    foreach (DataRow row in dtPARAM.Rows)
                    {
                        if (row[resultColumn].ToString() == "")
                        {
                            for (int i = 1; i < totalCount + 1; i++)
                            {
                                if (i == totalCount)
                                {
                                    row[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = row[Definition.CONDITION_SEARCH_KEY_MODULE].ToString();
                                }
                                else
                                {
                                    if (row["EFDC_MODULENAME_" + (totalCount - i).ToString()].ToString() == "")
                                    {
                                        continue;
                                    }
                                    row[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = row["EFDC_MODULENAME_" + (totalCount - i).ToString()].ToString();
                                }

                                break;
                            }
                        }
                        else
                        {
                            row[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = row[resultColumn].ToString();
                        }
                    }
                }
                else
                {
                    foreach (DataRow row in dtPARAM.Rows)
                    {
                        row[Definition.CONDITION_SEARCH_KEY_VALUEDATA] = row[Definition.CONDITION_SEARCH_KEY_MODULE].ToString();
                    }
                }

                foreach (DataColumn col in dtEfdcDcpId.Columns)
                {
                    string value = dtEfdcDcpId.Rows[0][col.ColumnName].ToString();

                    if (!dtPARAM.Columns.Contains(col.ColumnName))
                    {
                        dtPARAM.Columns.Add(col.ColumnName, typeof(string));

                        foreach (DataRow row in dtPARAM.Rows)
                        {
                            row[col.ColumnName] = value;
                        }
                    }
                }

                llReceive.Remove(Definition.CONDITION_SEARCH_KEY_MODULE);

                for (int i = totalCount; i > 0; i--)
                {
                    if (dtPARAM.Rows.Count < 1)
                    {
                        continue;
                    }

                    string columnName = "EFDC_MODULENAME_" + i.ToString();

                    string filter = columnName + " <> ''";

                    DataRow[] selectedRow = dtPARAM.Select(filter);

                    DataSet dsTempData = new DataSet();
                    dsTempData.Merge(selectedRow);

                    dtPARAM.Columns.Remove(columnName);
                    dsTempData.Tables[0].Columns.Remove(columnName);

                    llReceive.Add(columnName, dsTempData.Tables[0]);

                    foreach (DataRow row in selectedRow)
                    {
                        dtPARAM.Rows.Remove(row);
                    }
                }

                dtPARAM.Columns.Remove(Definition.CONDITION_SEARCH_KEY_MODULE);
                llReceive.Add(Definition.CONDITION_SEARCH_KEY_MODULE, dtPARAM);

            }
            else if (llReceive.Contains(Definition.CONDITION_SEARCH_KEY_DCP_ID) && llReceive.Contains(Definition.CONDITION_SEARCH_KEY_MODULE))
            {
                DataTable dtEfdcDcpId = (DataTable)llReceive[Definition.CONDITION_SEARCH_KEY_DCP_ID];
                DataTable dtModuleName = (DataTable)llReceive[Definition.CONDITION_SEARCH_KEY_MODULE];

                foreach (DataRow row in dtModuleName.Rows)
                {
                    row["CHECKED"] = "T";
                }

                foreach (DataColumn col in dtEfdcDcpId.Columns)
                {
                    string value = dtEfdcDcpId.Rows[0][col.ColumnName].ToString();

                    if (!dtModuleName.Columns.Contains(col.ColumnName))
                    {
                        dtModuleName.Columns.Add(col.ColumnName, typeof(string));

                        foreach (DataRow row in dtModuleName.Rows)
                        {
                            row[col.ColumnName] = value;
                        }
                    }
                }

                int totalCount = 0;
                foreach (DataColumn col in dtModuleName.Columns)
                {
                    string colName = col.ColumnName;

                    if (colName.Contains("EFDC_MODULENAME_"))
                    {
                        totalCount++;
                    }
                }

                llReceive.Remove(Definition.CONDITION_SEARCH_KEY_MODULE);

                if (totalCount > 0)
                {
                    for (int i = totalCount; i > 0; i--)
                    {
                        if (dtModuleName.Rows.Count < 1)
                        {
                            continue;
                        }

                        string columnName = "EFDC_MODULENAME_" + i.ToString();

                        string filter = columnName + " <> ''";

                        DataRow[] selectedRow = dtModuleName.Select(filter);

                        if (selectedRow.Length < 1)
                        {
                            dtModuleName.Columns.Remove(columnName);
                            continue;
                        }

                        DataSet dsTempData = new DataSet();
                        dsTempData.Merge(selectedRow);

                        dtModuleName.Columns.Remove(columnName);
                        dsTempData.Tables[0].Columns.Remove(columnName);

                        llReceive.Add(columnName, dsTempData.Tables[0]);

                        foreach (DataRow row in selectedRow)
                        {
                            dtModuleName.Rows.Remove(row);
                        }
                    }

                    dtModuleName.Columns.Remove(Definition.CONDITION_SEARCH_KEY_MODULE);
                    llReceive.Add(Definition.CONDITION_SEARCH_KEY_MODULE, dtModuleName);
                }
                else
                {
                    dtModuleName.Columns.Remove(Definition.CONDITION_SEARCH_KEY_MODULE);
                    llReceive.Add(Definition.CONDITION_SEARCH_KEY_MODULE, dtModuleName);
                }
            }
            else if (llReceive.Contains(Definition.CONDITION_SEARCH_KEY_EQP))
            {
                if (llReceive.Contains(Definition.CONDITION_SEARCH_KEY_MODULE))
                {
                    DataTable dtModuleName = (DataTable)llReceive[Definition.CONDITION_SEARCH_KEY_MODULE];

                    int totalCount = 0;
                    foreach (DataColumn col in dtModuleName.Columns)
                    {
                        string colName = col.ColumnName;

                        if (colName.Contains("EFDC_MODULENAME_"))
                        {
                            totalCount++;
                        }
                    }

                    if (totalCount > 0)
                    {
                        llReceive.Remove(Definition.CONDITION_SEARCH_KEY_MODULE);

                        for (int i = totalCount; i > 0; i--)
                        {
                            if (dtModuleName.Rows.Count < 1)
                            {
                                continue;
                            }

                            string columnName = "EFDC_MODULENAME_" + i.ToString();

                            string filter = columnName + " <> ''";

                            DataRow[] selectedRow = dtModuleName.Select(filter);

                            if (selectedRow.Length < 1)
                            {
                                dtModuleName.Columns.Remove(columnName);
                                continue;
                            }

                            DataSet dsTempData = new DataSet();
                            dsTempData.Merge(selectedRow);
                            llReceive.Add(columnName, dsTempData.Tables[0]);

                            dtModuleName.Columns.Remove(columnName);

                            foreach (DataRow row in selectedRow)
                            {
                                dtModuleName.Rows.Remove(row);
                            }
                        }

                        DataRow[] drSelected = dtModuleName.DefaultView.ToTable(true, Definition.CONDITION_SEARCH_KEY_MODULE).Select();
                        if (drSelected.Length > 0)
                        {
                            DataRow[] drResult = dtModuleName.Select(Definition.CONDITION_SEARCH_KEY_MODULE + " <> ''");
                            if (drResult.Length > 0)
                            {
                                DataSet dsTemp = new DataSet();
                                dsTemp.Merge(drResult);
                                llReceive.Add(Definition.CONDITION_SEARCH_KEY_MODULE, dsTemp.Tables[0]);

                                foreach (DataRow row in drResult)
                                {
                                    dtModuleName.Rows.Remove(row);
                                }

                                if (dtModuleName.Rows.Count > 0)
                                {
                                    dtModuleName.Columns.Remove(Definition.CONDITION_SEARCH_KEY_MODULE);
                                    llReceive.Add("EFDC_MODULE", dtModuleName);
                                }
                            }
                        }
                        else
                        {
                            llReceive.Add(Definition.CONDITION_SEARCH_KEY_MODULE, dtModuleName);
                        }
                    }
                }
            }
            else if (llReceive.Contains(Definition.CONDITION_SEARCH_KEY_EQPMODEL))
            {
                DataTable dtEqpModel = (DataTable)llReceive[Definition.CONDITION_SEARCH_KEY_EQPMODEL];
                dtEqpModel.Columns["EQPMODEL"].ColumnName = Definition.CONDITION_SEARCH_KEY_EQPMODEL;
                llReceive.Remove(Definition.CONDITION_SEARCH_KEY_EQPMODEL);
                llReceive.Add(Definition.CONDITION_SEARCH_KEY_EQPMODEL, dtEqpModel);
            }
            else if (llReceive.Contains(Definition.CONDITION_SEARCH_KEY_AREA))
            {
                DataTable dtAREA = (DataTable)llReceive[Definition.CONDITION_SEARCH_KEY_AREA];
                dtAREA.Columns[Definition.CONDITION_KEY_AREA].ColumnName = Definition.CONDITION_SEARCH_KEY_AREA;
                llReceive.Remove(Definition.CONDITION_SEARCH_KEY_AREA);
                llReceive.Add(Definition.CONDITION_SEARCH_KEY_AREA, dtAREA);
            }
            else if (llReceive.Contains(Definition.CONDITION_SEARCH_KEY_LINE))
            {
                DataTable dtLINE = (DataTable)llReceive[Definition.CONDITION_SEARCH_KEY_LINE];
                dtLINE.Columns[Definition.CONDITION_KEY_LINE].ColumnName = Definition.CONDITION_SEARCH_KEY_LINE;
                llReceive.Remove(Definition.CONDITION_SEARCH_KEY_LINE);
                llReceive.Add(Definition.CONDITION_SEARCH_KEY_LINE, dtLINE);
            }
            else if (llReceive.Contains(Definition.CONDITION_SEARCH_KEY_FAB))
            {
                DataTable dtFab = (DataTable)llReceive[Definition.CONDITION_SEARCH_KEY_FAB];
                dtFab.Columns[Definition.CONDITION_KEY_FAB].ColumnName = Definition.CONDITION_SEARCH_KEY_FAB;
                llReceive.Remove(Definition.CONDITION_SEARCH_KEY_FAB);
                llReceive.Add(Definition.CONDITION_SEARCH_KEY_FAB, dtFab);
            }

            DynaminCondition.RefreshCondition(llReceive);
        }

        public override ADynamicCondition CreateCustomCondition()
        {
            return new LotHistoryViewCondition();
        }

        public override void PageInit()
        {
            //condition type을 확인
            CommonCodeData codeData = new CommonCodeData();
            KeyOfPage = codeData.GetConditionType(GetType().ToString());

            this.FunctionName = Definition.FUNC_KEY_LOT_HISTORY;

            InitializePage();
        }

        public override void PageSearch(LinkedList llstCondition)
        {
            try
            {
                lotHistoryViewUC.DataRestrictionFilter = _dataRestrictionFilter;
                lotListControl.DataRestrictionFilter = _dataRestrictionFilter;
                lotListControl.EqpRestrictionFilter = _eqpRestrictFilter;

                if (Configuration.getInstance().IsUseComponentCondition)
                {
                    SetComponentCondition(ref llstCondition);
                }

                DataTable dtSite = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_SITE];
                string _sConditionSite = "";
                if (dtSite != null)
                    _sConditionSite = dtSite.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                DataTable dtFab = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_FAB];
                string _sConditionFab = "";
                if (dtFab != null)
                    _sConditionFab = dtFab.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                DataTable dtLine = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_LINE];
                string _sConditionLine = "";
                if (dtLine != null)
                    _sConditionLine = dtLine.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                DataTable dtArea = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_AREA];
                string _sConditionArea = "";
                if (dtArea != null)
                    _sConditionArea = dtArea.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                DataTable dtEqpModel = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_EQPMODEL];
                string _sConditionEqpModel = "";
                if (dtEqpModel != null)
                    _sConditionEqpModel = dtEqpModel.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                DataTable dtEqpId = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_EQP];
                string sOldEqpId = "";
                if (dtEqpId != null)
                    sOldEqpId = dtEqpId.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                DataTable dtFrom = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_FROMDATE];
                string sFromDate = "";
                if (dtFrom != null)
                {
                    sFromDate = dtFrom.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
                    DateTime sFromDT = Convert.ToDateTime(sFromDate);
                }

                DataTable dtTo = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_TODATE];
                string sToDate = "";
                if (dtTo != null)
                {
                    sToDate = dtTo.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();
                    DateTime sToDT = Convert.ToDateTime(sToDate);
                }

                DataTable dtCheckOldEqp = (DataTable)llstCondition["CHECK_EQP_FDC"];
                string sCheckOldEqp = "";
                if (dtCheckOldEqp != null)
                    sCheckOldEqp = dtCheckOldEqp.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                DataTable dtUsingTime = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_USING_TIME];
                string sConditionCheckTime = "";
                if (dtUsingTime != null)
                    sConditionCheckTime = dtUsingTime.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                DataTable dtLot = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_LOT];
                string sLotId = "";
                if (dtLot != null)
                    sLotId = dtLot.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                DataTable dtSubst = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_SUBSTRATE];
                string sSubstId = "";
                if (dtSubst != null)
                    sSubstId = dtSubst.Rows[0][Definition.CONDITION_SEARCH_KEY_DISPLAYDATA].ToString();

                // Validation for user select Dynamic Condition.
                if (dtLine != null && dtLine.Rows.Count > 1)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_CANNOT_SELECT_MORE_THAN_SOMETHING), "Line"));
                    return;
                }

                if (dtArea != null && dtArea.Rows.Count > 1)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_CANNOT_SELECT_MORE_THAN_SOMETHING), "Area"));
                    return;
                }

                if (dtEqpModel != null && dtEqpModel.Rows.Count > 1)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_CANNOT_SELECT_MORE_THAN_SOMETHING), "EQP Model"));
                    return;
                }

                if (string.IsNullOrEmpty(sOldEqpId.Trim()))
                {
                    if (string.IsNullOrEmpty(sConditionCheckTime.Trim()) || (string.IsNullOrEmpty(sLotId.Trim()) && string.IsNullOrEmpty(sSubstId.Trim())))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_LOT_SEARCH_NO_SELECT_EQP).Replace("@@n", Environment.NewLine));
                        return;
                    }
                }

                // Check Authority
                if (!UserAuthorityHandler.isAvailableFunction(Definition.APPLICATION_NAME, true, Definition.FUNC_KEY_LOT_HISTORY, this.sessionData.UserId, _sConditionSite, _sConditionFab, _sConditionLine, _sConditionArea))
                {
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(Definition.MSG_KEY_GENERAL_NOT_ENOUGHT_SUFFICIENT));
                    return;
                }

                ApplyAuthory(bbtnListLot, _sConditionSite, _sConditionFab, _sConditionLine, _sConditionArea);
                ApplyAuthory(bbtnlValueHistory, _sConditionSite, _sConditionFab, _sConditionLine, _sConditionArea);
                lotHistoryViewUC.ApplyButtonAuthority(_sConditionSite, _sConditionFab, _sConditionLine, _sConditionArea);
                lotListControl.ApplyButtonAuthority(_sConditionSite, _sConditionFab, _sConditionLine, _sConditionArea);

                // [FDC-2115] Dylan : Date 가 User Define 일 때, End Time 이 Start Time 보다 앞선 경우
                // (현재 Trace Data View 에 적용되어 있는) 날짜 입력 오류 처리 함
                DateTime dtStart = Convert.ToDateTime(sFromDate);
                DateTime dtEnd = Convert.ToDateTime(sToDate);

                if (dtEnd < dtStart)
                {
                    MessageBox.Show(_mlthandler.GetMessage(Definition.MSG_KEY_FDC_ERROR_SEARCH_DATE), MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // [FDC-5387] 조회조건 lot 또는 substrate 경우, 가능한 모든 순열을 where절 in에 넣게되므로 
                // 입력값이 32개 이상인 경우 (ORA-01795 maximum number of expressions in a list is 1000) 에러 발생 : 32 * (32-1) + 32 = 1024
                if(sLotId != null && sLotId.Split(',').Length > 31)
                {
                    MessageBox.Show(string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_FDC_ERROR_SEARCH_DATA_COUNT), "LOT ID", "31"), MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (sSubstId != null && sSubstId.Split(',').Length > 31)
                {
                    MessageBox.Show(string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_FDC_ERROR_SEARCH_DATA_COUNT), "Substrate ID", "31"), MessageBoxIcon.Warning.ToString(), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (sCheckOldEqp.ToUpper().Equals("TRUE"))
                {
                    //POPUP
                    DeletedEqpHistoryPopup delEqpList = new DeletedEqpHistoryPopup();
                    delEqpList.SessionData = sessionData;
                    delEqpList.InitializePopup();
                    delEqpList.SiteName = _sConditionSite;
                    delEqpList.FabName = _sConditionFab;
                    delEqpList.LineName = _sConditionLine;
                    delEqpList.AreaName = _sConditionArea;
                    delEqpList.EqpModelName = _sConditionEqpModel;
                    delEqpList.OldEqpID = sOldEqpId.Replace("(old)", "");
                    delEqpList.FromDate = sFromDate;
                    delEqpList.ToDate = sToDate;

                    DialogResult dlg = delEqpList.ShowDialog();
                    if (dlg == DialogResult.OK)
                    {
                        dtEqpId.Rows[0]["VALUEDATA"] = delEqpList.OldEqpID;
                        dtEqpId.Rows[0]["DISPLAYDATA"] = delEqpList.OldEqpID;
                        dtEqpId.AcceptChanges();

                        DataTable dtEqpModuleId = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_MODULE];
                        dtEqpModuleId.Rows[0]["VALUEDATA"] = delEqpList.ModuleId;
                        dtEqpModuleId.Rows[0]["DISPLAYDATA"] = delEqpList.OldEqpID;
                        dtEqpModuleId.AcceptChanges();

                        DataTable dtDcpId = (DataTable)llstCondition[Definition.CONDITION_SEARCH_KEY_DCP_ID];
                        dtDcpId.Rows[0]["VALUEDATA"] = delEqpList.DcpId;
                        dtDcpId.Rows[0]["DISPLAYDATA"] = delEqpList.DcpId;
                        dtDcpId.Rows[0]["EFDC_EQP_ID"] = delEqpList.OldEqpID;
                        dtDcpId.AcceptChanges();

                        DataTable dtSubModuleId = (DataTable)llstCondition["EFDC_MODULENAME_1"];
                        string sSubModuleAlias = dtSubModuleId.Rows[0]["DISPLAYDATA"].ToString();
                        string sSubModuleId = delEqpList.ModuleId + "/" + sSubModuleAlias;

                        dtSubModuleId.Rows[0]["VALUEDATA"] = sSubModuleId;
                        //dtSubModuleId.Rows[0]["DISPLAYDATA"] = "";
                        dtSubModuleId.Rows[0]["EFDC_MODULENAME"] = delEqpList.ModuleId;
                        dtSubModuleId.AcceptChanges();

                        dtFrom.Rows[0]["VALUEDATA"] = DateTime.Parse(delEqpList.FromDate).ToString("yyyy-MM-dd HH:mm:ss");
                        dtFrom.Rows[0]["DISPLAYDATA"] = DateTime.Parse(delEqpList.FromDate).ToString("yyyy-MM-dd HH:mm:ss");
                        dtFrom.Rows[0]["DATETIMEVALUEDATA"] = delEqpList.FromDate;
                        dtFrom.Rows[0]["FROM_DATETIME"] = delEqpList.FromDate;
                        dtFrom.Rows[0]["TO_DATETIME"] = delEqpList.FromDate;
                        dtFrom.AcceptChanges();

                        dtTo.Rows[0]["VALUEDATA"] = DateTime.Parse(delEqpList.ToDate).ToString("yyyy-MM-dd HH:mm:ss");
                        dtTo.Rows[0]["DISPLAYDATA"] = DateTime.Parse(delEqpList.ToDate).ToString("yyyy-MM-dd HH:mm:ss");
                        dtTo.Rows[0]["DATETIMEVALUEDATA"] = delEqpList.ToDate;
                        dtTo.Rows[0]["FROM_DATETIME"] = delEqpList.ToDate;
                        dtTo.Rows[0]["TO_DATETIME"] = delEqpList.ToDate;
                        dtTo.AcceptChanges();

                    }
                    else
                    {
                        return;
                    }
                }

                bool bResult = searchCondition_SearchEvent(null, llstCondition);
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_SELECT_INPUT_DATA), _mlthandler.GetVariable(Definition.LABEL_KEY_MODULE_ID)));
                LogHandler.ExceptionLogWrite("BISTel.eFDC.Page.View.LotHistoryViewPUC", ex);
            }
        }

        private void SetComponentCondition(ref LinkedList llstCondition)
        {
            // ComponentCondition
            ComponentCondition componentCondition = ComponentCondition.GetInstance();
            ComponentCondition pageCondition = Common.PageQueryWorker.CommonPageQueryWorker.GetInstance().getPageCondition;

            pageCondition.Clear();
            componentCondition.Clear();

            Dictionary<string, string> conditionData = null;
            Dictionary<string, string> pageConditionData = null;

            for (int i = 0; i < llstCondition.Count; i++)
            {
                if (!llstCondition.GetKey(i).ToString().Equals(Definition.CONDITION_SEARCH_KEY_PERIOD) && !llstCondition.GetKey(i).ToString().Equals(Definition.CONDITION_SEARCH_KEY_FROMDATE)
                    && !llstCondition.GetKey(i).ToString().Equals(Definition.CONDITION_SEARCH_KEY_TODATE))
                {

                    pageConditionData = ConditionUtility.GetConditionAllTableData(ref llstCondition, llstCondition.GetKey(i).ToString());
                    conditionData = ConditionUtility.GetConditionTableData(ref llstCondition, llstCondition.GetKey(i).ToString(), Definition.CONDITION_SEARCH_KEY_VALUEDATA, Definition.CONDITION_SEARCH_KEY_DISPLAYDATA);

                    if (conditionData != null)
                    {
                        pageCondition.Set(llstCondition.GetKey(i).ToString(), pageConditionData["All Column Names"], pageConditionData["All Column Values"]);
                        componentCondition.Set(llstCondition.GetKey(i).ToString(), llstCondition.GetKey(i).ToString(), conditionData[Definition.CONDITION_SEARCH_KEY_VALUEDATA]);
                    }
                }
            }

            ConditionUtility.SetDefaultComponentCondition(ref componentCondition, ref llstCondition);
            ConditionUtility.SetDefaultComponentCondition(ref pageCondition, ref llstCondition);
        }

        #endregion

        #region : Event Handler

        private void treeView_RefreshNode(object sender, RefreshNodeEventArgs rne)
        {
            _eqpRestrictFilter.EqpModelRestrictConditionTree(rne.TargetNode, 3);
            _eqpRestrictFilter.EqpRestrictConditionTree(rne.TargetNode, 4);
        }

        private void treeView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            _eqpRestrictFilter.EqpModelRestrictConditionTree(e.Node, 3);
            _eqpRestrictFilter.EqpRestrictConditionTree(e.Node, 4);
        }

        private void lotHistoryViewUC_LoadPage(string name, LinkedList pageInfo)
        {
            if (name == Definition.BUTTOM_KEY_LINK_TRACE_DATA)
            {
                SendMessage("TRACE_DATA", false, pageInfo, 0);
            }
        }

        private void bbtnListLot_ButtonClick(string name)
        {
            if (name.ToUpper() == Definition.BUTTON_KEY_TRACKING_HISTORY)
            {
                _dsSearchLot = lotListControl.GetSelectedValueToDataSet();

                if (_dsSearchLot.Tables[0].Rows.Count > 1)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, _mlthandler.GetMessage(Definition.MSG_KEY_ALLOW_SINGLE_SELECTED_ROW));
                    return;
                }

                if (_dsSearchLot == null || _dsSearchLot.Tables == null || _dsSearchLot.Tables.Count <= 0 || _dsSearchLot.Tables[0].Rows.Count <= 0)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, _mlthandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW));
                    return;
                }

                ClickTrackingHistoryButton(Definition.BUTTON_KEY_TRACKING_HISTORY);
            }
            //2015-05-12 dkshin Time Summary Export 추가
            else if (name.ToUpper() == Definition.BUTTON_KEY_VIEW_TIME_SUMMARY_FDC)
            {
                ClickViewTimeSummaryButton();
            }
            else if (name.ToUpper() == Definition.BUTTON_KEY_HISTORY_PARAM)
            {
                _dsSearchLot = lotListControl.GetSelectedValueToDataSet();

                //if (lotListControl.brbtnLotChecked() && _dsSearchLot.Tables[0].Rows.Count > 1)
                //{
                //    MSGHandler.DisplayMessage(MSGType.Information, _mlthandler.GetMessage(Definition.MSG_KEY_ALLOW_SINGLE_SELECTED_ROW));
                //    return;
                //}
                if (_dsSearchLot == null || _dsSearchLot.Tables.Count <= 0 || _dsSearchLot.Tables[0].Rows.Count <= 0)   //_dsSearchLot.Tables == null || always false
                {
                    // [FDC-2107] Dylan : Lot, Substrate - Radio Button 선택시 다른 메시지 출력
                    MSGHandler.DisplayMessage(MSGType.Information, _mlthandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW));
                    return;
                }

                lotHistoryViewUC.SelectedLotData = _dsSearchLot;

                //Param List를 가져온다.
                if (GetDataFromLotData())
                {
                    btctlMain.SelectedIndex = 2;
                    lotHistoryViewUC.IsTempHistory = false;
                }
            }
            else if (name.ToUpper() == Definition.BUTTON_KEY_VIEW_VALUE_HISTORY)
            {
                ClickViewValueHistoryButton();
            }
            else if (name.ToUpper() == Definition.BUTTON_KEY_TEMP_HISTORY)
            {
                GetDataFromTempData();
            }
            else if (name.ToUpper() == Definition.BUTTON_KEY_SORT)
            {
                ClickSortButton(name);
            }
            else if (name.ToUpper() == Definition.BUTTON_KEY_EXPORT)
            {
                lotListControl.ButtonClick(name);
            }
            else
            {
                lotListControl.ButtonClick(name);
            }
        }

        private void bbtnlValueHistory_ButtonClick(string name)
        {
            if (name.ToUpper() == Definition.BUTTON_KEY_SORT)
            {
                ClickValueHistorySortButton();
            }
            else if (name.ToUpper() == Definition.BUTTON_KEY_EXPORT)
            {
                if (bsprValueHistory.ActiveSheet.RowCount > 0)
                {
                    ClickExportButton();
                }
                else
                {
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_NO_SEARCH_DATA));
                }
            }
            else
            {
                bsprValueHistory.ContextMenuAction(name);
            }
        }

        private void bcbOption_CheckedChanged(object sender, EventArgs e)
        {
            if (bcbOption.Checked)
            {
                //원본 SheetView를 Backup해논다.
                _svOriginValueHistory = CopySheet(bsprValueHistory.ActiveSheet);
                //Null값을 이전값으로 바꾼다.
                ChangeNullToPreviousValue();
            }
            else
            {
                if (_svOriginValueHistory != null)
                {
                    // 원본으로 되돌린다.
                    bsprValueHistory.Sheets.Clear();
                    bsprValueHistory.Sheets.Add(_svOriginValueHistory);
                    bsprValueHistory.ActiveSheet = _svOriginValueHistory;

                    _svOriginValueHistory = null;
                }
            }
        }

        /// <summary>
        /// Value History 버튼을 선택하기 전이면 Tab Control을 선택할 수 없다. (Data Loading 전임)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btctlMain_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPageIndex == 1)
            {
                if (!_bLoadValueHistory)
                {
                    MSGHandler.DisplayMessage(MSGType.Information, "There is no data. First, Please load value history.");
                    e.Cancel = true;
                }
            }
        }

        /// <summary>
        /// Combo에서 Parameter를 선택 시 해당 Column으로 이동한다.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bcboParamColumn_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bcboParamColumn.SelectedItem != null)
            {
                string sColName = bcboParamColumn.SelectedItem.ToString();

                // 2011.09.05 Dylan : Context 와 Parameter 분리에 따라 Parameter 선택시 Spread 이동 수정
                bsprValueHistory.ShowColumn(bsprValueHistory.ActiveSheetIndex, _lstColumns.IndexOfKey(sColName) + this._nContextCount, FarPoint.Win.Spread.HorizontalPosition.Center);
            }
        }

        public bool searchCondition_SearchEvent(object Sender, LinkedList condition)
        {
            try
            {
                // Init ==================================
                lotListControl.ResetCondition();
                _bLoadValueHistory = false;
                lotHistoryViewUC.ResetChartPanel();
                lotHistoryViewUC.SelectedLotData = null;

                _condition = condition;
                lotHistoryViewUC.SearchCondition = _condition;
                //========================================

                DataTable dtModule = CommonUtility.GetModuleTable(condition);
                condition.Add(Definition.CONDITION_KEY_MODULE_ID, dtModule);

                _bTempData = false;

                lotListControl.GetLotListValue(condition);
                btctlMain.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return true;
        }

        #endregion

        #region : Initialization

        public LotHistoryViewPUC()
        {
            InitializeComponent();
        }

        public void InitializePage()
        {
            //2010.01.26 Zoe : Page Loading 속도 관련 추가
            Application.DoEvents();

            InitializeVariable();
            InitializeBSpread();
            InitializeButtonList();
            InitializeCode();
            InitializeDynamicCondition();

            lotListControl.ApplicationName = this.ApplicationName;
            lotListControl.FunctionName = this.FunctionName;
            lotListControl.PageInfo(sessionData.GetXml(), "", URL, Port, "", "", "", "");
            //lotListControl.SetSingleSelection(true);

            lotHistoryViewUC.ApplicationName = this.ApplicationName;
            lotHistoryViewUC.FunctionName = this.FunctionName;
            lotHistoryViewUC.PageInfo(sessionData.GetXml(), "", URL, Port, "", "", "", "");
            lotHistoryViewUC.LoadPage += new LotHistoryViewUC.LoadPageHandler(lotHistoryViewUC_LoadPage);

            lotHistoryViewUC.ParentControl = this;

            ProcessLink();
        }

        private void ProcessLink()
        {
            // Set Component Condition
            if (Configuration.getInstance().IsUseComponentCondition)
            {
                CommonPageQueryWorker worker = CommonPageQueryWorker.GetInstance();
                worker.SetComponentCondition(ComponentCondition.GetInstance(), "");

                LinkedList llstCondition = worker.GetCondition();
                if (llstCondition.Count > 0)
                {
                    this.DynaminCondition.RefreshCondition(llstCondition);
                }
            }
        }

        private void InitializeDynamicCondition()
        {
            _eqpRestrictFilter = EqpRestriction.GetInstance();
            _eqpRestrictFilter.LoadFilter(this.sessionData, false, true);

            DCBar dc = (DCBar)this.DynaminCondition;
            Control dcTreeView = dc.GetControlByContextID("EFDC_TREE");

            BTreeView treeView = dcTreeView as BTreeView;

            if (_eqpRestrictFilter.IsEqpRestriction)
            {
                treeView.BeforeExpand += treeView_BeforeExpand;
                treeView.RefreshNode += treeView_RefreshNode;
            }
        }

        public void InitializeVariable()
        {
            _Initialization = new Initialization();
            _mlthandler = MultiLanguageHandler.getInstance();
            _Initialization.InitializePath();

            bcboParamColumn.SelectedIndexChanged += new EventHandler(bcboParamColumn_SelectedIndexChanged);

            _dataRestrictionFilter = DataRestriction.GetInstance();
            _dataRestrictionFilter.LoadFilter(this.sessionData);

            _eqpRestrictFilter = EqpRestriction.GetInstance();
            _eqpRestrictFilter.LoadFilter(this.sessionData);
        }

        public void InitializeBSpread()
        {
            bsprValueHistory.UseEdit = true;
        }

        public void InitializeButtonList()
        {
            _slTrackingBtnList = _Initialization.InitializeButtonList(bbtnListLot, ref bsprValueHistory, Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC, Definition.BUTTON_KEY_TRACKING_HISTORY, sessionData, ApplicationName);

            _slValueHistoryBtnList = _Initialization.InitializeButtonList(bbtnlValueHistory, ref bsprValueHistory, Definition.PAGE_KEY_LOTHISTORY_DATA_VIEW_PUC, Definition.BUTTON_KEY_VIEW_VALUE_HISTORY, sessionData, ApplicationName);

            bbtnlValueHistory.ButtonClick += new ButtonList.ImageDelegate(bbtnlValueHistory_ButtonClick);

            // FDC-2518 - ButtonList Authority.
            ApplyAuthory(bbtnListLot);
            ApplyAuthory(bbtnlValueHistory);
        }

        public void InitializeCode()
        {
            DataSet ds = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetCodeNname(null);

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string code = ds.Tables[0].Rows[i][Definition.VARIABLE_CODE].ToString();
                string name = ds.Tables[0].Rows[i][Definition.VARIABLE_NAME].ToString();

                llstContextData.Add(code, name);
            }

            alBLOBContext.Add("CONTEXT_" + Definition.BLOB_FIELD_NAME_TIME);
            alBLOBContext.Add("CONTEXT_" + Definition.BLOB_FIELD_NAME_LOTID);
            alBLOBContext.Add("CONTEXT_" + Definition.BLOB_FIELD_NAME_SUBSTRATEID);
            alBLOBContext.Add("CONTEXT_" + Definition.BLOB_FIELD_NAME_STEP);
            alBLOBContext.Add("CONTEXT_" + Definition.BLOB_FIELD_NAME_STATUS);
            alBLOBContext.Add("CONTEXT_" + Definition.BLOB_FIELD_NAME_SLOT);
            alBLOBContext.Add("CONTEXT_" + Definition.BLOB_FIELD_NAME_RECIPE);
            alBLOBContext.Add("CONTEXT_" + Definition.BLOB_FIELD_NAME_PRODUCT);
            // 2011.09.05 Dylan : CONTEXT_stepname 추가
            alBLOBContext.Add("CONTEXT_" + Definition.BLOB_FIELD_NAME_STEPNAME);
        }

        #endregion

        #region : Public

        public DataTable GetValueHistoryData()
        {
            LinkedList llstData = new LinkedList();
            llstData.Add(Definition.CONDITION_KEY_DATASET, _dsSearchLot);

            //FDC-5325
            _addcontextList = new List<string>();
            _addcontextList.Add(Definition.CONTEXT_TYPE_OPERATION_ID);
            llstData.Add(Definition.ADD_CONTEXT_TYPE, _addcontextList);

            #region for ws logging
            llstData.Add(Definition.CONDITION_PAGE_KEY, this.FunctionName);
            llstData.Add(Definition.CONDITION_ACTION, "Lot History Value");
            llstData.Add(Definition.CONDITION_KEY_USER_ID, this.sessionData.UserId);
            llstData.Add(Definition.CONDITION_WEB_METHOD_NAME, "GetTraceTrxFileData");
            #endregion

            // 2011.09.05 Dylan : USE_YN = 'Y' 인 RSD Context 만 사용
            TraceTrxDataParse trxParser = new TraceTrxDataParse(true, false, _dataRestrictionFilter);

            DataTable dt = trxParser.GetTraceValue(llstData);
            _nContextCount = trxParser.ContextCount;

            CommonUtility.SortDataTable(dt, SortType.asc, "time");

            return dt;
        }

        public void CallInvokeMoreInformation(BISTel.PeakPerformance.Client.CommonLibrary.EventArguments.MoreInformationEventArgs miea)
        {
            InvokeMoreInformation(miea);
        }

        #endregion

        #region : Private

        // 2009.10.09.Sean. [enable multi selection in substrate mode]
        private bool GetDataFromLotData()
        {
            try
            {
                //string sLotListID = string.Empty;
                //string sModuleID = string.Empty;
                string sRecipeID = string.Empty;
                ArrayList lotIdList = new ArrayList();
                for (int i = 0; i < _dsSearchLot.Tables[0].Rows.Count; i++)
                {
                    string lotid = _dsSearchLot.Tables[0].Rows[i][Definition.CONDITION_KEY_LOT_ID].ToString();
                    //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
                    //string moduleid = _dsSearchLot.Tables[0].Rows[i][Definition.CONDITION_KEY_MODULE_ID].ToString();

                    //if (sLotListID == string.Empty)
                    //{
                    //    sLotListID = lotid;
                    //}
                    //if (sModuleID == string.Empty)
                    //{
                    //    sModuleID = moduleid;
                    //}

                    //if (lotid != sLotListID)
                    //{
                    //    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ERROR_SELECT_ONE_DATA), _mlthandler.GetVariable(Definition.LABEL_KEY_LOT)));
                    //    return false;
                    //}
                    //if (moduleid != sModuleID)
                    //{
                    //    MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ERROR_SELECT_ONE_DATA), _mlthandler.GetVariable(Definition.LABEL_KEY_MODULE_ID)));
                    //    return false;
                    //}

                    if (!lotIdList.Contains(lotid))
                    {
                        lotIdList.Add(lotid);
                    }

                    if (lotIdList.Count > 5)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "The selected Lot exceeding the limit: 5");
                        //MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ERROR_SELECT_ONE_DATA), _mlthandler.GetVariable(Definition.LABEL_KEY_RECIPE_ID)));
                        return false;
                    }

                    string recipeid = _dsSearchLot.Tables[0].Rows[i][Definition.CONDITION_KEY_RECIPE_ID].ToString();
                    if (sRecipeID == string.Empty)
                    {
                        sRecipeID = recipeid;
                    }
                    if (recipeid != sRecipeID)
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_ERROR_SELECT_ONE_DATA), _mlthandler.GetVariable(Definition.LABEL_KEY_RECIPE_ID)));
                        return false;
                    }
                }

                if (lotHistoryViewUC.GetDataFromLotData())
                {
                    lotHistoryViewUC.SetConfigurableTableData(_dsSearchLot, lotListControl.ConfigurableColumnList);
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return true;
        }

        private void GetDataFromTempData()
        {
            DataTable dtEqp = (DataTable)_condition[Definition.CONDITION_SEARCH_KEY_EQP];
            DataTable dtModule = CommonUtility.GetModuleTable(_condition);

            if (dtEqp == null || dtModule == null)
            {
                MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_SELECT_AND_TRY_AGAIN), "module", "search"));
                return;
            }
            else if (dtEqp.Rows.Count > 1 || dtModule.Rows.Count > 1)
            {
                MSGHandler.DisplayMessage(MSGType.Information, string.Format(MSGHandler.GetMessage(Definition.MSG_KEY_SELECT_AND_TRY_AGAIN), "only one module", "search"));
                return;
            }

            // Start
            DataTable dtLine = (DataTable)_condition[Definition.CONDITION_SEARCH_KEY_LINE];
            string sLine = dtLine.Rows[0][DCUtil.DISPLAY_FIELD].ToString();
            string sEqpid = DCUtil.GetValueData(dtEqp);
            string sModuleid = DCUtil.GetValueData(dtModule);

            if (lotHistoryViewUC.GetDataFromTempData(sLine, sEqpid, sModuleid))
            {
                btctlMain.SelectedIndex = 2;
                lotHistoryViewUC.IsTempHistory = true;
            }
            else
            {
                btctlMain.SelectedIndex = 0;
            }
        }

        private void ClickViewValueHistoryButton()
        {
            _dsSearchLot = lotListControl.GetSelectedValueToDataSet();

            if (_dsSearchLot == null || _dsSearchLot.Tables == null
                || _dsSearchLot.Tables.Count <= 0 || _dsSearchLot.Tables[0].Rows.Count <= 0)
            {
                // [FDC-2107] Dylan : Lot, Substrate - Radio Button 선택시 다른 메시지 출력
                if (lotListControl.brbtnLotChecked())
                {
                    MSGHandler.DisplayMessage(MSGType.Information, _mlthandler.GetMessage(Definition.MSG_KEY_ALLOW_SINGLE_SELECTED_ROW));
                }
                else
                {
                    MSGHandler.DisplayMessage(MSGType.Information, _mlthandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW));
                }
                return;
            }

            try
            {
                EESProgressBar.ShowProgress(this, "LOADING DATA", true);

                //value history reset
                _bSortAsc = false;
                bcboParamColumn.Items.Clear();

                bcboParamColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

                DataTable dt = (DataTable)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetValueHistoryData", null);

                DataView view = new DataView(_dsSearchLot.Tables[0]);

                if (view == null)
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Error, "Could't find Module Id in Condition");
                    CommonUtility.FormActivate(this);

                    return;
                }

                DataTable dtModule = view.ToTable(true, Definition.CONTEXT_TYPE_MODULE_ID);
                DataSet dsDisplayParams = getDisplayParams(dtModule);
                Hashtable alDisplayNParam = new Hashtable();

                if (dsDisplayParams != null && dsDisplayParams.Tables.Count > 0)
                {
                    foreach (DataRow dr in dtModule.Rows)
                    {
                        if (dsDisplayParams.Tables.Contains(dr[Definition.CONTEXT_TYPE_MODULE_ID].ToString()))
                        {
                            foreach (DataColumn dc in dt.Columns)
                            {
                                DataRow[] param = dsDisplayParams.Tables[dr[Definition.CONTEXT_TYPE_MODULE_ID].ToString()].Select(
                                    Definition.BLOB_FIELD_NAME_PARAM_ALIAS + "='" + dc.ColumnName.Replace("'", "''") + "'");

                                if (param != null && param.Length > 0 && param[0]["DISPLAY_YN"].ToString().Equals("N"))
                                {
                                    if (!alDisplayNParam.Contains(dc.ColumnName))
                                    {
                                        alDisplayNParam.Add(dc.ColumnName, 1);
                                    }
                                    else
                                    {
                                        int check = (int)alDisplayNParam[dc.ColumnName];
                                        alDisplayNParam.Remove(dc.ColumnName);
                                        alDisplayNParam.Add(dc.ColumnName, ++check);
                                    }
                                }
                            }
                        }
                    }

                    IDictionaryEnumerator enumerator = alDisplayNParam.GetEnumerator();
                    DictionaryEntry dentry;
                    if (enumerator != null)
                    {
                        while (enumerator.MoveNext())
                        {
                            dentry = (DictionaryEntry)enumerator.Current;

                            if ((int)dentry.Value == dtModule.Rows.Count)
                            {
                                dt.Columns.Remove(dentry.Key.ToString());
                            }
                        }
                    }
                }
                //FDC-3694, kblee, 불필요한 컬럼 제거
                dt.Columns.Remove(dt.Columns[Definition.TCOL_EQPID]);
                dt.Columns.Remove(dt.Columns[Definition.TCOL_CHAMBERID]);

                EESProgressBar.ShowProgress(this, "LOADING DATA", false);
                SetSpreadColumn(dt);
                bsprValueHistory.DataSet = dt;

                _bLoadValueHistory = true;

                btctlMain.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                if (ex is OperationCanceledException || ex is TimeoutException)
                {
                    EESProgressBar.CloseProgress(this);
                    MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
                }
                else
                {
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                }
            }
            finally
            {
                EESProgressBar.CloseProgress(this);
                CommonUtility.FormActivate(this);
            }

        }

        public DataSet getDisplayParams(DataTable dsModules)
        {
            LinkedList llstData = new LinkedList();
            ArrayList modules = new ArrayList();
            DataSet dsDummy = null;

            try
            {
                if (dsModules != null && dsModules.Rows.Count > 0)
                {
                    foreach (DataRow dr in dsModules.Rows)
                    {
                        modules.Add(dr[Definition.CONTEXT_TYPE_MODULE_ID].ToString());
                    }
                }
                llstData.Add(Definition.CONDITION_KEY_MODULE_ID_LIST, modules);
                DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceParamByActiveDCP", llstData.GetSerialData());

                if (dsFile.Tables.Count <= 0 || dsFile.Tables[0].Rows.Count <= 0)
                {
                    return null;
                }

                dsDummy = new DataSet();
                DataView dv = new DataView(dsFile.Tables[0]);
                DataTable dt = dv.ToTable(true, Definition.CONDITION_KEY_EQP_MODULE_ID);

                foreach (DataRow dr in dt.Rows)
                {
                    DataTable dtClone = dsFile.Tables[0].Clone();
                    dtClone.TableName = dr[Definition.CONDITION_KEY_EQP_MODULE_ID].ToString();
                    dsDummy.Tables.Add(dtClone);
                    foreach (DataRow dr2 in dsFile.Tables[0].Select(Definition.CONDITION_KEY_EQP_MODULE_ID + "='" + dr[Definition.CONDITION_KEY_EQP_MODULE_ID].ToString() + "'"))
                    {
                        dsDummy.Tables[dr[Definition.CONDITION_KEY_EQP_MODULE_ID].ToString()].Rows.Add(dr2.ItemArray);
                    }
                }

                if (dsDummy.Tables.Count <= 0 || dsDummy.Tables[0].Rows.Count <= 0)
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                MSGHandler.DisplayMessage(MSGType.Error, e.Message + "\n" + "Failed to load data.");
                return null;
            }

            return dsDummy;
        }

        //2015-05-12 dkshin Time Summary Export 추가
        private void ClickViewTimeSummaryButton()
        {
            _dsSearchLot = lotListControl.GetSelectedValueToDataSet();

            if (_dsSearchLot == null || _dsSearchLot.Tables == null
                || _dsSearchLot.Tables.Count <= 0 || _dsSearchLot.Tables[0].Rows.Count <= 0)
            {
                if (lotListControl.brbtnLotChecked())
                {
                    MSGHandler.DisplayMessage(MSGType.Information, _mlthandler.GetMessage(Definition.MSG_KEY_ALLOW_SINGLE_SELECTED_ROW));
                }
                else
                {
                    MSGHandler.DisplayMessage(MSGType.Information, _mlthandler.GetMessage(Definition.MSG_KEY_NO_SELECTED_ROW));
                }
                return;
            }

            DataTable dt = (DataTable)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetValueHistoryData", null);

            //FDC-3726, kblee, Popup창 생성
            TimeSummaryPopup tsPopup = new TimeSummaryPopup();
            tsPopup.Session = sessionData;
            tsPopup.ApplicationName = ApplicationName;
            tsPopup.ContextCount = _nContextCount;
            tsPopup.HistoryDataTable = dt;
            tsPopup.InitializePopup();

            tsPopup.Show();
        }

        private void ClickTrackingHistoryButton(string name)
        {
            if (name.ToUpper() == Definition.BUTTON_KEY_TRACKING_HISTORY)
            {
                if (_dsSearchLot.Tables.Count <= 0 || _dsSearchLot.Tables[0].Rows.Count <= 0) return;

                TrackingInformationPopup trackingPopup = new TrackingInformationPopup();
                trackingPopup.PageInit();

                string sLotID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_LOT_ID].ToString();
                DateTime dtStartTime = (DateTime)_dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_START_DTTS];
                DateTime dtEndTime = (DateTime)_dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_END_DTTS];

                //Module ID 추가
                string sModuleID = _dsSearchLot.Tables[0].Rows[0][Definition.CONDITION_KEY_MODULE_ID].ToString();

                trackingPopup.SetTrackingInformation(sModuleID, sLotID, dtStartTime, dtEndTime);

                trackingPopup.ShowDialog(this);
            }
        }

        private void ClickSortButton(string sName)
        {
            try
            {
                BSpreadUtility bsprUtil = new BSpreadUtility();
                bsprUtil.ShowSortForm(this.lotListControl.getBSread());
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
        }

        /// <summary>
        /// 2010.02.03 by Zoe : Excel Export의 Column이 많은 경우 Sheet를 분리해서 Export하도록 구현
        /// </summary>
        private string ClickExportButton()
        {
            if (bsprValueHistory.ActiveSheet.RowCount == 0)
            {
                return string.Empty;
            }

            this.bsprValueHistory.Export(true);
            return string.Empty;

            #region for old spred version, Excel 2003's limitations are 65,536 rows and 256 columns
            //// Column을 200개씩 Sheet를 분리한다.
            //int nOneSheetCount = 200;
            //int nColumnCount = bsprValueHistory.ActiveSheet.Columns.Count;
            //int nRowCount = bsprValueHistory.ActiveSheet.Rows.Count;
            //int nSheetCount = nColumnCount / nOneSheetCount;
            //if ((nColumnCount % nOneSheetCount) > 0)
            //{
            //    nSheetCount++;
            //}

            //if (nSheetCount <= 1)
            //{
            //    BSpreadUtility bsprUtil = new BSpreadUtility();
            //    bsprUtil.Export(this.bsprValueHistory, true);
            //    return string.Empty;
            //}

            //string file = string.Empty;

            //SaveFileDialog openDlg = new SaveFileDialog();
            //openDlg.Filter = "Excel Files (*.xls)|*.xls|CSV (Comma delimited)(*.csv)|*.csv";
            //openDlg.FileName = string.Empty;
            //openDlg.DefaultExt = ".xls";
            //openDlg.CheckFileExists = false;
            //openDlg.CheckPathExists = true;

            //DialogResult res = openDlg.ShowDialog();

            //if (res != DialogResult.OK)
            //{
            //    return "";
            //}

            //file = openDlg.FileName;

            //MsgShow("DATA EXPORTING..");

            //FarPoint.Win.Spread.FpSpread spread = new FarPoint.Win.Spread.FpSpread();
            //FarPoint.Win.Spread.SheetView[] arView = new FarPoint.Win.Spread.SheetView[nSheetCount];

            //for (int i = 0; i < nSheetCount; i++)
            //{
            //    arView[i] = CopySheet(bsprValueHistory.ActiveSheet);
            //    arView[i].SheetName = "ValueHistory_" + i.ToString();

            //    int nStart = nOneSheetCount * i;

            //    int nEnd = nStart + nOneSheetCount;
            //    if (nEnd > nColumnCount)
            //    {
            //        nEnd = nColumnCount;
            //    }

            //    if (nEnd < nColumnCount)
            //    {
            //        arView[i].Columns.Remove(nEnd, nColumnCount - nEnd);
            //    }

            //    if (nStart > 0)
            //    {
            //        arView[i].Columns.Remove(0, nStart);
            //    }
            //}

            //arView[0].Visible = true;
            //spread.Sheets.AddRange(arView);
            //spread.ActiveSheet = arView[0];

            //byte[] buffer = null;
            //MemoryStream stream = null;

            //try
            //{
            //    stream = new MemoryStream();
            //    spread.Save(stream, false);
            //    buffer = stream.ToArray();
            //    stream.Close();
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            //finally
            //{
            //    if (stream != null)
            //    {
            //        stream.Dispose();
            //        stream = null;
            //    }
            //}

            //stream = new MemoryStream(buffer);
            //spread.Open(stream);

            //if (stream != null)
            //{
            //    stream.Dispose();
            //    stream = null;
            //}

            //bool bCSVFile = IsCSVFile(file);

            //ArrayList alFileList = new ArrayList();
            //for (int i = 0; i < spread.Sheets.Count; i++)
            //{
            //    bool bProtect = spread.Sheets[i].Protect;
            //    spread.Sheets[i].Protect = false;

            //    if (bCSVFile)
            //    {
            //        string sFileName = file.Substring(0, file.Length - 4);
            //        string sExtention = ".csv";
            //        if (i > 0)
            //        {
            //            sFileName = sFileName + "_(" + i.ToString() + ")" + sExtention;
            //        }
            //        else
            //        {
            //            sFileName = sFileName + sExtention;
            //        }

            //        spread.Sheets[i].SaveTextFile(sFileName, FarPoint.Win.Spread.TextFileFlags.None,
            //            FarPoint.Win.Spread.Model.IncludeHeaders.ColumnHeadersCustomOnly, Environment.NewLine, ",", string.Empty);

            //        alFileList.Add(sFileName);
            //    }
            //    else
            //    {
            //        spread.SaveExcel(file, FarPoint.Win.Spread.Model.IncludeHeaders.ColumnHeadersCustomOnly);
            //    }

            //    spread.Sheets[i].Protect = bProtect;
            //}

            //MsgClose();

            //string strMessage = "It was saved successfully. Do you open saved folder?";

            //DialogResult result = MessageBox.Show(strMessage, "Open", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //if (result == DialogResult.Yes)
            //{
            //    string sFilePath = file;

            //    if (bCSVFile)
            //    {
            //        sFilePath = alFileList[0].ToString();
            //    }

            //    int nIndex = sFilePath.LastIndexOf("\\");
            //    string sFolderPath = sFilePath.Substring(0, nIndex);
            //    System.Diagnostics.Process.Start("explorer.exe", sFolderPath);
            //}

            //return file;

            #endregion
        }

        private bool IsCSVFile(string file)
        {
            string sFile = file.Trim().ToUpper() + "*";
            if (sFile.IndexOf(".CSV*") > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private FarPoint.Win.Spread.SheetView CopySheet(FarPoint.Win.Spread.SheetView sheet)
        {
            FarPoint.Win.Spread.SheetView newSheet = null;

            if (sheet != null)
            {
                System.Runtime.Serialization.Formatters.Binary.BinaryFormatter bF = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                System.IO.MemoryStream mS = new MemoryStream();

                bF.Serialize(mS, sheet);
                mS.Seek(0, System.IO.SeekOrigin.Begin);

                newSheet = (FarPoint.Win.Spread.SheetView)bF.Deserialize(mS);
            }

            return newSheet;
        }

        /// <summary>
        /// Column Sorting하는데 사용되는
        /// MoveColumn 함수가 sample이 많은 경우
        /// 시간이 오래걸려 최소한으로 Column 수만큼만 사용하도록 수정
        /// 2010.01.08 Zoe
        /// 2010.02.05 Zoe : 그래도 오래걸려 빈 컬럼 정렬 후 Array로 copy하여 paste하도로 수정
        /// </summary>
        private void ClickValueHistorySortButton()
        {
            try
            {
                MsgShow("SORTING DATA");

                LinkedList llstOriginData = new LinkedList();
                LinkedList llstSortData = new LinkedList();

                DataSet ds = (DataSet)bsprValueHistory.DataSet;

                int iColCount = bsprValueHistory.ActiveSheet.Columns.Count;

                int iStart = _nContextCount;
                bool bChangeFirst = true;

                for (int i = iStart; i < iColCount; i++)
                {
                    string source = bsprValueHistory.ActiveSheet.Columns[i].Label;
                    llstOriginData.Add(i, source);
                }

                llstSortData.SetSerialData(llstOriginData.GetSerialData());

                int iSourceStart = 0;

                DateTime before = DateTime.Now;

                while (iSourceStart < llstSortData.Count - 1)
                {
                    if (!bChangeFirst)
                    {
                        iSourceStart++;
                    }

                    bChangeFirst = false;

                    int iSource = (int)llstSortData.GetKey(iSourceStart);
                    string source = llstSortData[iSource].ToString();

                    for (int j = iSourceStart + 1; j < llstSortData.Count; j++)
                    {
                        int iTarget = (int)llstSortData.GetKey(j);
                        string target = llstSortData.GetValue(j).ToString();

                        if (!_bSortAsc)
                        {
                            if (source.CompareTo(target) > 0)
                            {
                                llstSortData[iTarget] = source;
                                llstSortData[iSource] = target;

                                iSource = iTarget;

                                bChangeFirst = true;
                            }
                        }
                        else
                        {
                            if (source.CompareTo(target) < 0)
                            {
                                llstSortData[iTarget] = source;
                                llstSortData[iSource] = target;

                                iSource = iTarget;

                                bChangeFirst = true;
                            }
                        }
                    }
                }

                if (!_bSortAsc)
                {
                    _bSortAsc = true;
                }
                else
                {
                    _bSortAsc = false;
                }

                FarPoint.Win.Spread.SheetView sheetView = bsprValueHistory.ActiveSheet.Clone();

                before = DateTime.Now;

                // Column을 정렬한다.
                for (int i = llstSortData.Count - 1; i >= 0; i--)
                {
                    int iTo = Convert.ToInt32(llstSortData.GetKey(i));
                    string colName = llstSortData.GetValue(i).ToString();
                    int iFrom = 0;

                    for (int j = 0; j < llstOriginData.Count; j++)
                    {
                        string col = llstOriginData.GetValue(j).ToString();
                        if (col == colName)
                        {
                            iFrom = (int)llstOriginData.GetKey(j);
                            break;
                        }
                    }

                    if (iFrom != iTo)
                    {
                        sheetView.MoveColumn(iFrom, iTo, true);

                        for (int index = _nContextCount; index < iColCount; index++)
                        {
                            string source = sheetView.Columns[index].Label;
                            llstOriginData[index] = source;
                        }
                    }
                }

                DateTime after = DateTime.Now;
                long ticks = after.Ticks - before.Ticks;
                DateTime time = new DateTime(ticks);
                EESUtil.DebugLog("========================= Column 정렬 : " + time.ToString("mm:ss:fff") + " ============================");

                before = DateTime.Now;

                // Data를 copy한다.
                object[,] objArray = bsprValueHistory.ActiveSheet.GetArray(0, 0, bsprValueHistory.ActiveSheet.Rows.Count, _nContextCount);
                sheetView.SetArray(0, 0, objArray);

                for (int i = 0; i < llstSortData.Count; i++)
                {
                    string col = llstSortData.GetValue(i).ToString();
                    for (int j = _nContextCount; j < bsprValueHistory.ColumnCount(); j++)
                    {
                        string column = bsprValueHistory.ActiveSheet.Columns[j].Label;
                        if (col == column)
                        {
                            object[,] array = bsprValueHistory.ActiveSheet.GetArray(0, j, bsprValueHistory.ActiveSheet.Rows.Count, 1);
                            sheetView.SetArray(0, _nContextCount + i, array);
                            break;
                        }
                    }
                }

                after = DateTime.Now;
                ticks = after.Ticks - before.Ticks;
                time = new DateTime(ticks);
                EESUtil.DebugLog("========================= Data Copy : " + time.ToString("mm:ss:fff") + " ============================");

                bsprValueHistory.Sheets.Clear();
                bsprValueHistory.Sheets.Add(sheetView);
                bsprValueHistory.ActiveSheet = sheetView;

                bsprValueHistory.ChangeDateToDateTimeFormat(Definition.DATETIME_FORMAT_MS, false);

                bcboParamColumn.Items.Clear();
                for (int i = _nContextCount; i < bsprValueHistory.ActiveSheet.Columns.Count; i++)
                {
                    string col = bsprValueHistory.ActiveSheet.Columns[i].Label;
                    bcboParamColumn.Items.Add(col);
                }
                bcboParamColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message);
            }
            finally
            {
                MsgClose();
            }
        }

        /// <summary>
        /// Spread 기본 Column 정보들을 Setting한다.
        /// </summary>
        /// <param name="dt"></param>
        private void SetSpreadColumn(DataTable dt)
        {
            if (_lstColumns == null)
            {
                _lstColumns = new SortedList<string, string>();
            }
            else
            {
                _lstColumns.Clear();
            }

            bsprValueHistory.ClearData();
            bsprValueHistory.ClearHead();
            bsprValueHistory.UseHeadColor = true;
            bsprValueHistory.HeadHeight = 30;
            bsprValueHistory.ChangeDateToDateTimeFormat(Definition.DATETIME_FORMAT_MS, false);

            bsprValueHistory.AddHead(0, "TIME", "time", 110, 100, "", "time", "", ColumnAttribute.ReadOnly, ColumnType.DateTime, null, "Group", "", false, true);

            string columnName = string.Empty;
            string displayName = string.Empty;

            // 2011.09.05 Dylan - CONTEXT 와 Parameter 를 분리시킴
            int index = 1;

            Dictionary<string, string> dicContext = new Dictionary<string, string>();
            // Context
            while (index < this._nContextCount)
            {
                columnName = dt.Columns[index].ColumnName;
                displayName = CheckContextName(columnName);

                if (!dicContext.ContainsKey(displayName) && !_addcontextList.Contains(displayName))
                {
                    dicContext.Add(displayName, columnName);
                }

                index++;
            }
            //Parameter
            while (index < dt.Columns.Count)
            {
                displayName = columnName = dt.Columns[index].ColumnName;
                if (!_lstColumns.ContainsKey(displayName))
                {
                    _lstColumns.Add(displayName, columnName);
                }

                index++;
            }

            // Context
            int iColIdx = 1;
            foreach (KeyValuePair<string, string> kvp in dicContext)
            {
                ColumnType type = ColumnType.String;
                bsprValueHistory.AddHead(iColIdx++, kvp.Key, kvp.Value, 100, 100, "", columnName, "", ColumnAttribute.ReadOnly, type, null, "Group", "", false, true);
            }

            foreach (KeyValuePair<string, string> kvp in _lstColumns)
            {
                bcboParamColumn.Items.Add(kvp.Key);
                ColumnType type = ColumnType.String;
                bsprValueHistory.AddHead(iColIdx++, kvp.Key, kvp.Value, 100, 100, "", columnName, "", ColumnAttribute.ReadOnly, type, null, "Group", "", false, true);
            }

            //FDC-5325 ADD CONTEXT 는 마지막에 추가.
            if (_addcontextList != null && _addcontextList.Count > 0)
            {
                foreach (string item in _addcontextList)
                {
                    bsprValueHistory.AddHead(iColIdx++, item, "CONTEXT_" + item, 100, 100, "", "", "", ColumnAttribute.ReadOnly, ColumnType.String, null, "Group", "", false, true);
                }
            }

            bsprValueHistory.AddHeadComplete();
            bcboParamColumn.Sorted = false;

            bcboParamColumn.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private string CheckContextName(string name)
        {
            string context = name;

            if (alBLOBContext.Contains(name))
            {
                if (name == "CONTEXT_" + Definition.BLOB_FIELD_NAME_STEP)
                {
                    context = /*"CONTEXT_" + */this.llstContextData[Definition.CONTEXT_TYPE_STEP_ID].ToString();
                }
                else if (name == "CONTEXT_" + Definition.BLOB_FIELD_NAME_SLOT)
                {
                    context = /*"CONTEXT_" + */this.llstContextData[Definition.CONTEXT_TYPE_CASSETTE_SLOT].ToString();
                }
                else if (name == "CONTEXT_" + Definition.BLOB_FIELD_NAME_LOTID)
                {
                    context = /*"CONTEXT_" + */this.llstContextData[Definition.CONTEXT_TYPE_LOT_ID].ToString();
                }
                else if (name == "CONTEXT_" + Definition.BLOB_FIELD_NAME_SUBSTRATEID)
                {
                    context = /*"CONTEXT_" + */this.llstContextData[Definition.CONTEXT_TYPE_SUBSTRATE_ID].ToString();
                }
                else if (name == "CONTEXT_" + Definition.BLOB_FIELD_NAME_RECIPE)
                {
                    context = /*"CONTEXT_" + */this.llstContextData[Definition.CONTEXT_TYPE_RECIPE_ID].ToString();
                }
                else if (name == "CONTEXT_" + Definition.BLOB_FIELD_NAME_PRODUCT)
                {
                    context = /*"CONTEXT_" + */this.llstContextData[Definition.CONTEXT_TYPE_PRODUCT_ID].ToString();
                }
                else if (name == "CONTEXT_" + Definition.BLOB_FIELD_NAME_STATUS)
                {
                    context = /*"CONTEXT_" + */this.llstContextData[Definition.CONTEXT_TYPE_STATUS_CD].ToString();
                }
                else if (name == "CONTEXT_" + Definition.BLOB_FIELD_NAME_STEPNAME) // 2011.09.05 Dylan : CONTEXT_stepname 변경 추가
                {
                    context = /*"CONTEXT_" + */Definition.CONDITION_KEY_STEP_NAME;
                }
            }

            if (_addcontextList != null && _addcontextList.Count > 0
                && _addcontextList.Contains(name.Replace("CONTEXT_", "")))
            {
                context = name.Replace("CONTEXT_", "");
            }

            return context;
        }

        /// <summary>
        /// Null 인 값을 이전 값으로 바꿔서 보여준다.
        /// </summary>
        private void ChangeNullToPreviousValue()
        {
            try
            {
                if (_svOriginValueHistory == null || _svOriginValueHistory.RowCount <= 0)
                {
                    return;
                }

                FarPoint.Win.Spread.SheetView svTemp = bsprValueHistory.ActiveSheet;

                MsgShow("CHANGING DATA");

                string temp = string.Empty;
                foreach (FarPoint.Win.Spread.Column dc in svTemp.Columns)
                {
                    foreach (FarPoint.Win.Spread.Row dr in svTemp.Rows)
                    {
                        string value = svTemp.GetValue(dr.Index, dc.Index).ToString();
                        double db = double.NaN;

                        bool bString = false;

                        // double형으로 읽기 시도한다.
                        try
                        {
                            if (!Double.TryParse(value, out db))
                            {
                                bString = true;
                            }
                            else
                            {
                                db = EESUtil.ConvertStringToNumber(value);
                            }
                        }
                        catch (Exception ex)
                        {
                            bString = true;
                        }

                        // double형이고 NaN이 아니거나 string형이고 Empty가 아닌 경우
                        if ((!bString && db.CompareTo(double.NaN) != 0) || (bString && value != string.Empty))
                        {
                            temp = value;
                        }
                        else
                        {
                            if (temp != string.Empty)
                            {
                                svTemp.SetValue(dr.Index, dc.Index, temp);
                            }
                        }
                    }
                }

                bsprValueHistory.ActiveSheet = svTemp;
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                MsgClose();
            }
        }

        #region : For Memory

        internal void MemoryReleaseAction()
        {
            try
            {
                if (_Initialization != null)
                {
                    _Initialization.Dispose();
                    _Initialization = null;
                }

                _mlthandler = null;

                if (_lnklstSearchCondition != null)
                {
                    _lnklstSearchCondition.Clear();
                    _lnklstSearchCondition = null;
                }
                if (_slTrackingBtnList != null)
                {
                    _slTrackingBtnList.Clear();
                    _slTrackingBtnList = null;
                }
                if (_slValueHistoryBtnList != null)
                {
                    _slValueHistoryBtnList.Clear();
                    _slValueHistoryBtnList = null;
                }
                if (_slLotColumnIndex != null)
                {
                    _slLotColumnIndex.Clear();
                    _slLotColumnIndex = null;
                }

                MemoryTool.DataSetRelease(ref _dsSearchLot);
                MemoryTool.DataSetRelease(ref _dsAllHistory);

                if (_svOriginValueHistory != null)
                {
                    _svOriginValueHistory.Dispose();
                    _svOriginValueHistory = null;
                }
                if (_condition != null)
                {
                    _condition.Clear();
                    _condition = null;
                }
                if (alEqpParamAlias != null)
                {
                    alEqpParamAlias.Clear();
                    alEqpParamAlias = null;
                }
                if (alEqpParamAlias_Single != null)
                {
                    alEqpParamAlias_Single.Clear();
                    alEqpParamAlias_Single = null;
                }
                if (alEqpParamAlias_TrendChart != null)
                {
                    alEqpParamAlias_TrendChart.Clear();
                    alEqpParamAlias_TrendChart = null;
                }
                if (alFaultParamAlias != null)
                {
                    alFaultParamAlias.Clear();
                    alFaultParamAlias = null;
                }
                if (AlarmListPopup != null)
                {
                    AlarmListPopup.Dispose();
                    AlarmListPopup = null;
                }
                if (llstMetData != null)
                {
                    llstMetData.Clear();
                    llstMetData = null;
                }
                if (llstContextData != null)
                {
                    llstContextData.Clear();
                    llstContextData = null;
                }
                if (alBLOBContext != null)
                {
                    alBLOBContext.Clear();
                    alBLOBContext = null;
                }
                if (bsprValueHistory != null)
                {
                    bsprValueHistory.Dispose();
                    bsprValueHistory = null;
                }
                if (_addcontextList != null)
                {
                    _addcontextList.Clear();
                    _addcontextList = null;
                }
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, e);
            }
        }

        #endregion

        #endregion
    }
}

