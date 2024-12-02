using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;
using System.IO.Compression;

using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;
using BISTel.eFDC.Common;
using BISTel.eFDC.Page.Admin.DataRestriction.Data;
using BISTel.eFDC.Page.Common;

namespace BISTel.eSPC.Custom.Page.Common
{
    public class TraceTrxDataParse : IDisposable
    {
        //eFDCWebService _ws;

        private string[] _lineInfos;
        private string[] _svidInfos;
        private string[] _paramInfos;
        private string[] _paramNames;
        private string[] _paramAlias;
        private string[] _dataTypeCD;
        private string[] _mspcInfos;
        private string[] _units;

        private DataTable _defaultTable;
        //private DataTable _defaultValueTable;

        private List<string> _listRawid;
        private List<string> _listParamName;
        private List<string> _listParamAlias;

        private List<string> _listSlotID;
        private List<string> _AddContextTypeList;
        private Dictionary<string, string> _AddContextTypeListValue;

        //private LinkedList _llstLotData = new LinkedList();
        private ArrayList _tmpParamAlias = new ArrayList(); //parameter 중복체크
        private SortedList _specYNs = new SortedList();

        private DataRestriction _dataRestrictionFilter;
        private Dictionary<string, string> _contextBlobHeaderMapping = new Dictionary<string, string>();
        
        private TraceTrxParserErrCode _errCode = TraceTrxParserErrCode.NO_ERROR;
        public TraceTrxParserErrCode ERRCODE
        {
            get { return this._errCode; }
        }

        private int _nContextCount;
        private int _nNewContextCount = 0;
        public int ContextCount
        {
            get
            {
                return _nContextCount + _nNewContextCount;
            }
        }

        //#MEMORY
        //Dictionary<string, Dictionary<string, string>> _TraceDataSetInfo = new Dictionary<string, Dictionary<string, string>>();
        TraceTrxDataInfo _traceDataSetInfo = new TraceTrxDataInfo();

        public TraceTrxDataInfo TraceDataSetInfo
        {
            get { return _traceDataSetInfo; }
        }

        public TraceTrxDataInfo GetTraceDataSetInfo()
        {
            return _traceDataSetInfo;
        }


        //#MEMORY
        List<string> _lstTraceDataSetInfoCol = new List<string>(new string[] { Definition.BLOB_FIELD_NAME_LOTID, Definition.BLOB_FIELD_NAME_RECIPE, Definition.BLOB_FIELD_NAME_PRODUCT, Definition.BLOB_FIELD_NAME_STATUS });


        private bool _isCheckRSDCol;
        public LinkedList _llstRSDCol;
        private bool _isExportRawdata;

        private string[] _step;
        private string[] _stepName;

        private string[] _slot;
        private string[] _substrateID;

        //FDC-3694, kblee, Summary Page 만드는 데 필요한 변수 설정
        private string _sEqpID;
        private string _sChamberID;


        bool _useAlarmTraceDataView;
        ArrayList _selectedParameterFromAlarmTraceDataView;
        int count;

        internal void MemoryReleaseAction()
        {
            try
            {
                //if (_ws !=null)
                //{
                //    _ws.Dispose();
                //    _ws = null;
                //}

                if (_lineInfos != null)
                {
                    for (int i = 0; i < _lineInfos.Length; i++)
                        _lineInfos[i] = null;
                    _lineInfos = null;
                }
                if (_svidInfos != null)
                {
                    for (int i = 0; i < _svidInfos.Length; i++)
                        _svidInfos[i] = null;
                    _svidInfos = null;
                }
                if (_paramInfos != null)
                {
                    for (int i = 0; i < _paramInfos.Length; i++)
                        _paramInfos[i] = null;
                    _paramInfos = null;
                }
                if (_paramNames != null)
                {
                    for (int i = 0; i < _paramNames.Length; i++)
                        _paramNames[i] = null;
                    _paramNames = null;
                }
                if (_paramAlias != null)
                {
                    for (int i = 0; i < _paramAlias.Length; i++)
                        _paramAlias[i] = null;
                    _paramAlias = null;
                }
                if (_dataTypeCD != null)
                {
                    for (int i = 0; i < _dataTypeCD.Length; i++)
                        _dataTypeCD[i] = null;
                    _dataTypeCD = null;
                }
                if (_mspcInfos != null)
                {
                    for (int i = 0; i < _mspcInfos.Length; i++)
                        _mspcInfos[i] = null;
                    _mspcInfos = null;
                }
                if (_units != null)
                {
                    for (int i = 0; i < _units.Length; i++)
                        _units[i] = null;
                    _units = null;
                }
                if (_step != null)
                {
                    for (int i = 0; i < _step.Length; i++)
                        _step[i] = null;
                    _step = null;
                }
                if (_stepName != null)
                {
                    for (int i = 0; i < _stepName.Length; i++)
                        _stepName[i] = null;
                    _stepName = null;
                }
                if (_slot != null)
                {
                    for (int i = 0; i < _slot.Length; i++)
                        _slot[i] = null;
                    _slot = null;
                }
                if (_substrateID != null)
                {
                    for (int i = 0; i < _substrateID.Length; i++)
                        _substrateID[i] = null;
                    _substrateID = null;
                }

                MemoryTool.DataTableRelease(ref _defaultTable);
                
                if (_listRawid != null)
                {
                    _listRawid.Clear();
                    _listRawid = null;
                }
                if (_listParamName != null)
                {
                    _listParamName.Clear();
                    _listParamName = null;
                }
                if (_listParamAlias != null)
                {
                    _listParamAlias.Clear();
                    _listParamAlias = null;
                }
                if (_listSlotID != null)
                {
                    _listSlotID.Clear();
                    _listSlotID = null;
                }
                if (_tmpParamAlias != null)
                {
                    _tmpParamAlias.Clear();
                    _tmpParamAlias = null;
                }
                if (_specYNs != null)
                {
                    _specYNs.Clear();
                    _specYNs = null;
                }            
                if (_traceDataSetInfo != null)
                {
                    _traceDataSetInfo.Dispose();
                    _traceDataSetInfo = null;
                }
                if (_lstTraceDataSetInfoCol != null)
                {
                    _lstTraceDataSetInfoCol.Clear();
                    _lstTraceDataSetInfoCol = null;
                }
                if(_llstRSDCol != null)
                {
                    _llstRSDCol.Dispose();
                    _llstRSDCol = null;
                }
                if(_selectedParameterFromAlarmTraceDataView !=null)
                {
                    _selectedParameterFromAlarmTraceDataView.Clear();
                    _selectedParameterFromAlarmTraceDataView = null;
                }
            }
            catch (Exception ex)
            {                
                System.Diagnostics.Debug.WriteLine(ex);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        public void Dispose()
        {
            MemoryReleaseAction();
        }

        // 2011.09.05 Dylan : Optional Parameter 사용 불가에 따라 Overload 된 생성자와
        // Default 생성자와의 코드 중복에 의해 위임 생성자 호출 루틴으로 변경
        public TraceTrxDataParse() : this(false, false)
        {
            
            //_listRAWID = new List<string>();
            //_listParamName = new List<string>();
            //_listParamAlias = new List<string>();

            //_listSlotID = new List<string>();

            //// 2011.09.02 Dylan
            //// RSD 컬럼명을 NAME 으로 변경하기 위해 추가
            //if (_ws == null) _ws = new eFDCWebService();
            //_llstRSDCol = new LinkedList();
            //DataSet dsResult = _ws.GetUsedRSDColumnList(false);
            //for (int i = 0; i < dsResult.Tables[0].Rows.Count; i++)
            //{
            //    string key = dsResult.Tables[0].Rows[i][0].ToString();
            //    string val = dsResult.Tables[0].Rows[i][1].ToString();
            //    _llstRSDCol.Add(key, val);
            //}
        }
               
        public DataSet GetTraceDataSet(LinkedList llstData)
        {
            //if (_ws == null) _ws = new WebServiceController<eFDCWebService>().Create();

            #region ** Option Description

            /**
             * [R]equre, [O]ption
             * 
             * #1.CONTEXT 정보로 BLOB를 가져올 시
             * [ ] CONDITION_KEY_EQP_ID
             * [R] CONDITION_KEY_MODULE_ID
             * [R] CONDITION_KEY_LOT_ID             //LOT 단위 조회
             * [O] CONDITION_KEY_LOT_ID_LIST        //LOT LIST 조회
             * [O] CONDITION_KEY_SLOT               //SLOT 단위 조희
             * [O] CONDITION_KEY_SUBSTRATE_ID       //SUBSTRATE 단위 조회
             * [ ] CONDITION_KEY_PRODUCT_ID
             * [R] CONDITION_KEY_RECIPE_ID
             * [O] CONDITION_KEY_START_DTTS
             * [O] CONDITION_KEY_END_DTTS
             * [O] CONDITION_KEY_EVENT_DTTS
             * 
             * #2.LOT_SUBSTRATE DataSet으로 가져올 시 (DB Column 정보와 일치하여야함)
             * [R] CONDITION_KEY_DATASET
             * 
             * #3.RAWID로 BLOB DATA를 가져올 시
             * [R] CONDITION_KEY_RAWID OR CONDITION_KEY_PARAM_RAWID_LIST
             * 
             * ## 공통 옵션
             * [O] CONDITION_KEY_TRACE_PARSE_TYPE
             * [ ] CONDITION_KEY_PARAM_NAME OR CONDITION_KEY_PARAM_NAME_LIST
             * [O] CONDITION_KEY_PARAM_ALIAS OR CONDITION_KEY_PARAM_ALIAS_LIST
             * [O] CONDITION_KEY_STEP_ID
             * */
            
            #endregion

            DataSet dsTraceDataSet = new DataSet();

            //DataSet dsFile = new DataSet();

            if (llstData[Definition.CONDITION_KEY_DATASET] != null)
            {
                DataSet dsLotSubstrateList = (DataSet)llstData[Definition.CONDITION_KEY_DATASET];

                if (DSUtil.CheckRowCount(dsLotSubstrateList))
                {
                    CommonUtility.SortDataSet(dsLotSubstrateList, "START_DTTS", SortType.asc);

                    LinkedList llstFile = new LinkedList();

                    bool hasSubstrateColumn = dsLotSubstrateList.Tables[0].Columns.Contains("SUBSTRATE_ID");

                    foreach (DataRow drLotSubstrate in dsLotSubstrateList.Tables[0].Rows)
                    {
                        llstFile.Clear();
                        //llstFile.Add(Definition.CONDITION_KEY_MODULE_RAWID, drLotSubstrate["EQP_RAWID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_MODULE_ID, drLotSubstrate["MODULE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_LOT_ID, drLotSubstrate["LOT_ID"].ToString());

                        if (hasSubstrateColumn)
                            llstFile.Add(Definition.CONDITION_KEY_SUBSTRATE_ID, CommonUtility.NVL(drLotSubstrate["SUBSTRATE_ID"]));

                        llstFile.Add(Definition.CONDITION_KEY_RECIPE_ID, drLotSubstrate["RECIPE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_START_DTTS, drLotSubstrate["START_DTTS"]);
                        llstFile.Add(Definition.CONDITION_KEY_END_DTTS, drLotSubstrate["END_DTTS"]);
                        if (dsLotSubstrateList.Tables[0].Columns.Contains("STATUS_CD"))
                        {
                            llstFile.Add(Definition.CONDITION_KEY_STATUS, drLotSubstrate["STATUS_CD"]);
                        }

                        #region for ws logging
                        if (llstData.Contains(Definition.CONDITION_PAGE_KEY))
                        {
                            llstFile.Add(Definition.CONDITION_PAGE_KEY, llstData[Definition.CONDITION_PAGE_KEY]);
                        }
                        if (llstData.Contains(Definition.CONDITION_ACTION))
                        {
                            llstFile.Add(Definition.CONDITION_ACTION, llstData[Definition.CONDITION_ACTION]);
                        }
                        if (llstData.Contains(Definition.CONDITION_KEY_USER_ID))
                        {
                            llstFile.Add(Definition.CONDITION_KEY_USER_ID, llstData[Definition.CONDITION_KEY_USER_ID]);
                        }
                        if (llstData.Contains(Definition.CONDITION_WEB_METHOD_NAME))
                        {
                            llstFile.Add(Definition.CONDITION_WEB_METHOD_NAME, llstData[Definition.CONDITION_WEB_METHOD_NAME]);
                        }
                        #endregion

                        //byte[] data = llstFile.GetSerialData();
                        //dsFile = _ws.GetTraceTrxFileData(data);
                        //DataSet dsFile = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstFile.GetSerialData());
                        DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstFile.GetSerialData());

                        if (DSUtil.CheckRowCount(dsFile))
                        {
                            //dsTraceDataSet.Merge(GetTraceDataSet(llstData, dsFile));
                            //DataSet dsTrace = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceDataSet", llstData, dsFile);
                            DataSet dsTrace = GetTraceDataSet(llstData, dsFile);

                            dsTraceDataSet.Merge(dsTrace);

                            dsTrace.Dispose();
                            dsTrace = null;
                        }

                        dsFile.Dispose();
                        dsFile = null;
                    }
                }
            }
            else
            {
                //byte[] btdata = llstData.GetSerialData();
                //dsFile = _ws.GetTraceTrxFileData(btdata);
                //DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstData.GetSerialData());
                DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstData.GetSerialData());

                if (DSUtil.CheckRowCount(dsFile))
                {
                    dsTraceDataSet = GetTraceDataSet(llstData, dsFile);
                    //dsTraceDataSet = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceDataSet", llstData, dsFile);
                }

                dsFile.Dispose();
                dsFile = null;
            }

            return dsTraceDataSet;
        }


        public DataSet GetTraceDataSetForTraceModel(LinkedList llstData)
        {
            //if (_ws == null) _ws = new WebServiceController<eFDCWebService>().Create();

            /**
             * [R]equre, [O]ption
             * 
             * #1.CONTEXT 정보로 BLOB를 가져올 시
             * [ ] CONDITION_KEY_EQP_ID
             * [R] CONDITION_KEY_MODULE_ID
             * [R] CONDITION_KEY_LOT_ID             //LOT 단위 조회
             * [O] CONDITION_KEY_LOT_ID_LIST        //LOT LIST 조회
             * [O] CONDITION_KEY_SLOT               //SLOT 단위 조희
             * [O] CONDITION_KEY_SUBSTRATE_ID       //SUBSTRATE 단위 조회
             * [ ] CONDITION_KEY_PRODUCT_ID
             * [R] CONDITION_KEY_RECIPE_ID
             * [O] CONDITION_KEY_START_DTTS
             * [O] CONDITION_KEY_END_DTTS
             * [O] CONDITION_KEY_EVENT_DTTS
             * 
             * #2.LOT_SUBSTRATE DataSet으로 가져올 시 (DB Column 정보와 일치하여야함)
             * [R] CONDITION_KEY_DATASET
             * 
             * #3.RAWID로 BLOB DATA를 가져올 시
             * [R] CONDITION_KEY_RAWID OR CONDITION_KEY_PARAM_RAWID_LIST
             * 
             * ## 공통 옵션
             * [O] CONDITION_KEY_TRACE_PARSE_TYPE
             * [ ] CONDITION_KEY_PARAM_NAME OR CONDITION_KEY_PARAM_NAME_LIST
             * [O] CONDITION_KEY_PARAM_ALIAS OR CONDITION_KEY_PARAM_ALIAS_LIST
             * [O] CONDITION_KEY_STEP_ID
             * */
            DataSet dsTraceDataSet = new DataSet();

            //DataSet dsFile = new DataSet();

            if (llstData[Definition.CONDITION_KEY_DATASET] != null)
            {
                DataSet dsLotSubstrateList = (DataSet)llstData[Definition.CONDITION_KEY_DATASET];

                if (DSUtil.CheckRowCount(dsLotSubstrateList))
                {
                    CommonUtility.SortDataSet(dsLotSubstrateList, "START_DTTS", SortType.asc);

                    LinkedList llstFile = new LinkedList();

                    bool hasSubstrateColumn = dsLotSubstrateList.Tables[0].Columns.Contains("SUBSTRATE_ID");

                    SortedList<string, int> sameSlotCount = new SortedList<string, int>();

                    foreach (DataRow drLotSubstrate in dsLotSubstrateList.Tables[0].Rows)
                    {
                        llstFile.Clear();
                        //llstFile.Add(Definition.CONDITION_KEY_MODULE_RAWID, drLotSubstrate["EQP_RAWID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_MODULE_ID, drLotSubstrate["MODULE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_LOT_ID, drLotSubstrate["LOT_ID"].ToString());

                        if (hasSubstrateColumn)
                            llstFile.Add(Definition.CONDITION_KEY_SUBSTRATE_ID, CommonUtility.NVL(drLotSubstrate["SUBSTRATE_ID"]));

                        llstFile.Add(Definition.CONDITION_KEY_RECIPE_ID, drLotSubstrate["RECIPE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_START_DTTS, drLotSubstrate["START_DTTS"]);
                        llstFile.Add(Definition.CONDITION_KEY_END_DTTS, drLotSubstrate["END_DTTS"]);
                        if (dsLotSubstrateList.Tables[0].Columns.Contains("STATUS_CD"))
                        {
                            llstFile.Add(Definition.CONDITION_KEY_STATUS, drLotSubstrate["STATUS_CD"]);
                        }

                        //byte[] data = llstFile.GetSerialData();
                        //dsFile = _ws.GetTraceTrxFileData(data);
                        //DataSet dsFile = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstFile.GetSerialData());
                        DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstFile.GetSerialData());

                        if (DSUtil.CheckRowCount(dsFile))
                        {
                            //dsTraceDataSet.Merge(GetTraceDataSet(llstData, dsFile));
                            //DataSet dsTrace = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceDataSet", llstData, dsFile);
                            DataSet dsTrace = GetTraceDataSet(llstData, dsFile);

                            if (DSUtil.CheckRowCount(dsTrace))
                            {
                                if (hasSubstrateColumn)
                                {
                                    string tableName = dsTrace.Tables[0].TableName;
                                    string slotNo = dsTrace.Tables[0].Rows[0][Definition.BLOB_FIELD_NAME_SLOT].ToString();

                                    string slotTableName = string.Format("{0}^{1}", tableName, slotNo);

                                    if (sameSlotCount.ContainsKey(slotTableName))
                                    {
                                        dsTrace.Tables[0].TableName = string.Format("{0}^{1}^{2}", tableName, sameSlotCount[slotTableName], slotNo);
                                        sameSlotCount[slotTableName]++;
                                    }
                                    else
                                    {
                                        dsTrace.Tables[0].TableName = slotTableName;
                                        sameSlotCount.Add(slotTableName, 1);
                                    }

                                    dsTraceDataSet.Merge(dsTrace);
                                }
                                else
                                {
                                    string slotTableName = dsTrace.Tables[0].TableName;

                                    if (sameSlotCount.ContainsKey(slotTableName))
                                    {
                                        dsTrace.Tables[0].TableName = string.Format("{0}^{1}", slotTableName, sameSlotCount[slotTableName]);
                                        sameSlotCount[slotTableName]++;
                                    }
                                    else
                                    {
                                        sameSlotCount.Add(slotTableName, 1);
                                    }

                                    dsTraceDataSet.Merge(dsTrace);
                                }
                            }

                            MemoryTool.DataSetRelease(ref dsTrace);
                        }

                        MemoryTool.DataSetRelease(ref dsFile);
                    }

                    sameSlotCount.Clear();
                    sameSlotCount = null;
                }
            }
            else
            {
                //byte[] btdata = llstData.GetSerialData();
                //dsFile = _ws.GetTraceTrxFileData(btdata);
                //DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstData.GetSerialData());
                DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstData.GetSerialData());

                if (DSUtil.CheckRowCount(dsFile))
                {
                    dsTraceDataSet = GetTraceDataSet(llstData, dsFile);
                    //dsTraceDataSet = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceDataSet", llstData, dsFile);
                }

                dsFile.Dispose();
                dsFile = null;
            }

            return dsTraceDataSet;
        }


        public DataSet GetTraceDataSet(string eqpID, string moduleID, string dcpID, string recipeID, string stepID, string parameterID, string lotID, DateTime traceDate)
        {
            //if (_ws == null) _ws = new WebServiceController<eFDCWebService>().Create();

            //return _ws.GetTraceTrxFileData2(eqpID, moduleID, dcpID, recipeID, stepID, parameterID, lotID, traceDate);
            //return BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData2(eqpID, moduleID, dcpID, recipeID, stepID, parameterID, lotID, traceDate);
            return (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData2", eqpID, moduleID, dcpID, recipeID, stepID, parameterID, lotID, traceDate);
        }

        public DataSet GetTraceDataSetForMemory(LinkedList llstData)
        {
            //if (_ws == null) _ws = new WebServiceController<eFDCWebService>().Create();

            _traceDataSetInfo = new TraceTrxDataInfo();

            /**
             * [R]equre, [O]ption
             * 
             * #1.CONTEXT 정보로 BLOB를 가져올 시
             * [ ] CONDITION_KEY_EQP_ID
             * [R] CONDITION_KEY_MODULE_ID
             * [R] CONDITION_KEY_LOT_ID             //LOT 단위 조회
             * [O] CONDITION_KEY_LOT_ID_LIST        //LOT LIST 조회
             * [O] CONDITION_KEY_SLOT               //SLOT 단위 조희
             * [O] CONDITION_KEY_SUBSTRATE_ID       //SUBSTRATE 단위 조회
             * [ ] CONDITION_KEY_PRODUCT_ID
             * [R] CONDITION_KEY_RECIPE_ID
             * [O] CONDITION_KEY_START_DTTS
             * [O] CONDITION_KEY_END_DTTS
             * [O] CONDITION_KEY_EVENT_DTTS
             * 
             * #2.LOT_SUBSTRATE DataSet으로 가져올 시 (DB Column 정보와 일치하여야함)
             * [R] CONDITION_KEY_DATASET
             * 
             * #3.RAWID로 BLOB DATA를 가져올 시
             * [R] CONDITION_KEY_RAWID OR CONDITION_KEY_PARAM_RAWID_LIST
             * 
             * ## 공통 옵션
             * [O] CONDITION_KEY_TRACE_PARSE_TYPE
             * [ ] CONDITION_KEY_PARAM_NAME OR CONDITION_KEY_PARAM_NAME_LIST
             * [O] CONDITION_KEY_PARAM_ALIAS OR CONDITION_KEY_PARAM_ALIAS_LIST
             * [O] CONDITION_KEY_STEP_ID
             * */
            DataSet dsTraceDataSet = new DataSet();

            //DataSet dsFile = new DataSet();

            if (llstData[Definition.CONDITION_KEY_DATASET] != null)
            {
                DataSet dsLotSubstrateList = (DataSet)llstData[Definition.CONDITION_KEY_DATASET];

                if (DSUtil.CheckRowCount(dsLotSubstrateList))
                {
                    CommonUtility.SortDataSet(dsLotSubstrateList, "START_DTTS", SortType.asc);

                    LinkedList llstFile = new LinkedList();

                    bool hasSubstrateColumn = dsLotSubstrateList.Tables[0].Columns.Contains("SUBSTRATE_ID");

                    foreach (DataRow drLotSubstrate in dsLotSubstrateList.Tables[0].Rows)
                    {
                        llstFile.Clear();
                        //llstFile.Add(Definition.CONDITION_KEY_MODULE_RAWID, drLotSubstrate["EQP_RAWID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_MODULE_ID, drLotSubstrate["MODULE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_LOT_ID, drLotSubstrate["LOT_ID"].ToString());

                        if (hasSubstrateColumn)
                            llstFile.Add(Definition.CONDITION_KEY_SUBSTRATE_ID, CommonUtility.NVL(drLotSubstrate["SUBSTRATE_ID"]));

                        llstFile.Add(Definition.CONDITION_KEY_RECIPE_ID, drLotSubstrate["RECIPE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_START_DTTS, drLotSubstrate["START_DTTS"]);
                        llstFile.Add(Definition.CONDITION_KEY_END_DTTS, drLotSubstrate["END_DTTS"]);

                        #region for ws logging
                        if (llstData.Contains(Definition.CONDITION_PAGE_KEY))
                        {
                            llstFile.Add(Definition.CONDITION_PAGE_KEY, llstData[Definition.CONDITION_PAGE_KEY]);
                        }
                        if (llstData.Contains(Definition.CONDITION_ACTION))
                        {
                            llstFile.Add(Definition.CONDITION_ACTION, llstData[Definition.CONDITION_ACTION]);
                        }
                        if (llstData.Contains(Definition.CONDITION_KEY_USER_ID))
                        {
                            llstFile.Add(Definition.CONDITION_KEY_USER_ID, llstData[Definition.CONDITION_KEY_USER_ID]);
                        }
                        if (llstData.Contains(Definition.CONDITION_WEB_METHOD_NAME))
                        {
                            llstFile.Add(Definition.CONDITION_WEB_METHOD_NAME, llstData[Definition.CONDITION_WEB_METHOD_NAME]);
                        }
                        #endregion

                        //dsFile = _ws.GetTraceTrxFileData(llstFile.GetSerialData());
                        //DataSet dsFile = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstFile.GetSerialData());
                        DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstFile.GetSerialData());

                        if (DSUtil.CheckRowCount(dsFile))
                        {
                            DataSet dsTrace = GetTraceDataSetForMemory(llstData, dsFile);
                            //DataSet dsTrace = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceDataSetForMemory", llstData, dsFile);
                            dsTraceDataSet.Merge(dsTrace);

                            dsTrace.Dispose();
                            dsTrace = null;
                        }

                        dsFile.Dispose();
                        dsFile = null;
                    }
                }
            }
            else
            {
                //byte[] btdata = llstData.GetSerialData();
                //dsFile = _ws.GetTraceTrxFileData(btdata);
                //DataSet dsFile = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstData.GetSerialData());
                DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstData.GetSerialData());

                if (DSUtil.CheckRowCount(dsFile))
                {
                    dsTraceDataSet = GetTraceDataSetForMemory(llstData, dsFile);
                }

                dsFile.Dispose();
                dsFile = null;
            }

            return dsTraceDataSet;
        }


        public DataSet GetTraceDataSet(LinkedList llstData, DataSet dsFile)
        {
            string sTraceParseType = TraceParseType.Parameter.ToString();
            string[] saParamName = null;
            string[] saParamAlias = null;
            string[] saParamRawID = null;
            //string sStepID = "";
            string[] saStepID = null;
            string sRecipeID = "";

            _errCode = TraceTrxParserErrCode.NO_ERROR;

            //PARSE TYPE
            if (llstData[Definition.CONDITION_KEY_TRACE_PARSE_TYPE] != null)
            {
                //0 : Parameter,  1 : MSPC,  2 : Slot
                sTraceParseType = llstData[Definition.CONDITION_KEY_TRACE_PARSE_TYPE].ToString();
            }

            //PARAM NAME
            if (llstData[Definition.CONDITION_KEY_PARAM_NAME] != null)
            {
                saParamName = new string[1];
                saParamName[0] = llstData[Definition.CONDITION_KEY_PARAM_NAME].ToString();
            }

            if (llstData[Definition.CONDITION_KEY_PARAM_NAME_LIST] != null)
            {
                ArrayList alParamNameList = (ArrayList)llstData[Definition.CONDITION_KEY_PARAM_NAME_LIST];
                saParamName = (string[])alParamNameList.ToArray(typeof(string));
            }

            //PARAM ALIAS
            if (llstData[Definition.CONDITION_KEY_PARAM_ALIAS] != null)
            {
                saParamAlias = new string[1];
                saParamAlias[0] = llstData[Definition.CONDITION_KEY_PARAM_ALIAS].ToString();
            }

            if (llstData[Definition.CONDITION_KEY_PARAM_ALIAS_LIST] != null)
            {
                ArrayList alParamAliasList = (ArrayList)llstData[Definition.CONDITION_KEY_PARAM_ALIAS_LIST];
                saParamAlias = (string[])alParamAliasList.ToArray(typeof(string));
            }

            //PARAM RAWID
            //if (llstData[Definition.CONDITION_KEY_PARAM_RAWID] != null)
            //{
            //    saParamRawID = new string[1];
            //    saParamRawID[0] = llstData[Definition.CONDITION_KEY_PARAM_RAWID].ToString();
            //}

            //if (llstData[Definition.CONDITION_KEY_PARAM_RAWID_LIST] != null)
            //{
            //    ArrayList alParamRawIDList = (ArrayList)llstData[Definition.CONDITION_KEY_PARAM_RAWID_LIST];
            //    saParamRawID = (string[])alParamRawIDList.ToArray(typeof(string));
            //}

            //STEP ID
            if (llstData[Definition.CONDITION_KEY_STEP_ID] != null)
            {
                //sStepID = llstData[Definition.CONDITION_KEY_STEP_ID].ToString();

                saStepID = new string[1];
                saStepID[0] = llstData[Definition.CONDITION_KEY_STEP_ID].ToString();
            }

            //STEP ID
            if (llstData[Definition.CONDITION_KEY_STEP_ID_LIST] != null)
            {
                if (llstData[Definition.CONDITION_KEY_STEP_ID_LIST] is ArrayList)
                {
                    ArrayList alStepIDList = (ArrayList)llstData[Definition.CONDITION_KEY_STEP_ID_LIST];
                    saStepID = (string[])alStepIDList.ToArray(typeof(string));
                }
                else if (llstData[Definition.CONDITION_KEY_STEP_ID_LIST] is string[])
                {
                    saStepID = (string[])llstData[Definition.CONDITION_KEY_STEP_ID_LIST];
                }
            }

            //RECIPE ID
            if (llstData[Definition.CONDITION_KEY_RECIPE_ID] != null)
            {
                sRecipeID = llstData[Definition.CONDITION_KEY_RECIPE_ID].ToString();
            }


            DataSet dsTrace = new DataSet();

            try
            {
                //DataSet dsFile = _ws.GetTraceTrxFileData(baData);

                if (DSUtil.CheckRowCount(dsFile))
                {
                    //BISTel.PeakPerformance.Client.CommonUtil.GZip gZip = new BISTel.PeakPerformance.Client.CommonUtil.GZip();

                    string eqp_id = string.Empty;
                    string module_id = string.Empty;
                    string module_alias = string.Empty;

                    string sConfigData = Configuration.getInstance().CustomConfig("fdc_use_filedecompress");
                    
                    bool useFile = sConfigData == "true" ? true : false;

                    foreach (DataRow drFile in dsFile.Tables[0].Rows)
                    {
                        eqp_id = drFile[Definition.BLOB_FIELD_NAME_EQP_ID].ToString();
                        module_id = drFile[Definition.BLOB_FIELD_NAME_MODULE_ID].ToString();
                        module_alias = drFile[Definition.BLOB_FIELD_NAME_MODULE_ALIAS].ToString();

                        StreamReader srTrace = null;
                        try
                        {
                            if (useFile)
                                srTrace = CommonUtility.ConvertBLOBToStreamReaderFile(drFile["FILE_DATA"]);
                            else
                                srTrace = CommonUtility.ConvertBLOBToStreamReader(drFile["FILE_DATA"]);

                            if (srTrace != null)
                            {
                                //if (sStepID == null || sStepID == string.Empty || sStepID.ToUpper().Equals("ALL"))
                                if (saStepID == null || saStepID.Length.Equals(0))
                                {
                                    switch ((TraceParseType)Enum.Parse(typeof(TraceParseType), sTraceParseType))
                                    {
                                        //Tolerence
                                        case TraceParseType.MSPC:
                                            dsTrace.Merge(Parse(srTrace, TraceParseType.MSPC, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                        case TraceParseType.Slot:
                                            dsTrace.Merge(Parse(srTrace, TraceParseType.Slot, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                        default: //TraceParseType.Parameter
                                            dsTrace.Merge(Parse(srTrace, TraceParseType.Parameter, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                    }
                                }
                                else
                                {
                                    DataSet dsTempTrace = new DataSet();

                                    switch ((TraceParseType)Enum.Parse(typeof(TraceParseType), sTraceParseType))
                                    {
                                        //Tolerence                                                                                    
                                        case TraceParseType.MSPC:
                                            dsTempTrace.Merge(Parse(srTrace, TraceParseType.MSPC, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                        case TraceParseType.Slot:
                                            dsTempTrace.Merge(Parse(srTrace, TraceParseType.Slot, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                        default: //TraceParseType.Parameter
                                            dsTempTrace.Merge(Parse(srTrace, TraceParseType.Parameter, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                    }

                                    if (!DSUtil.CheckRowCount(dsTempTrace))
                                    {
                                        _errCode = TraceTrxParserErrCode.NO_EXIST_PARAMETER;
                                    }
                                    else
                                    {
                                        string stepFilter = String.Format("{0} IN ({1})", Definition.BLOB_FIELD_NAME_STEP, CommonUtility.ConvertArrayIntoStringList(saStepID, "'", ","));

                                        foreach (DataTable dtTempTrace in dsTempTrace.Tables)
                                        {
                                            //dsTrace.Merge(dtTempTrace.Select(String.Format("{0}='{1}'", Definition.BLOB_FIELD_NAME_STEP, sStepID)));
                                            dsTrace.Merge(dtTempTrace.Select(stepFilter));

                                            dtTempTrace.Clear();
                                            dtTempTrace.Dispose();
                                        }

                                        if (!DSUtil.CheckRowCount(dsTrace))
                                        {
                                            _errCode = TraceTrxParserErrCode.NO_EXIST_STEP;
                                        }
                                    }

                                    dsTempTrace.Clear();
                                    dsTempTrace.Dispose();
                                    dsTempTrace = null;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine(ex);
                            LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                        }
                        finally
                        {
                            if (srTrace != null)
                            {
                                srTrace.Close();
                                srTrace = null;
                            }
                        }
                    }
                }
                //GC.Collect();

                if (DSUtil.CheckRowCount(dsTrace))
                {
                    _errCode = TraceTrxParserErrCode.NO_ERROR;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsTrace;
        }


        public DataSet GetTraceDataSetForMemory(LinkedList llstData, DataSet dsFile)
        {
            string sTraceParseType = TraceParseType.Parameter.ToString();
            string[] saParamName = null;
            string[] saParamAlias = null;
            string[] saParamRawID = null;
            string sStepID = "";
            string sRecipeID = "";

            //PARSE TYPE
            if (llstData[Definition.CONDITION_KEY_TRACE_PARSE_TYPE] != null)
            {
                //0 : Parameter,  1 : MSPC,  2 : Slot
                sTraceParseType = llstData[Definition.CONDITION_KEY_TRACE_PARSE_TYPE].ToString();
            }

            //PARAM NAME
            if (llstData[Definition.CONDITION_KEY_PARAM_NAME] != null)
            {
                saParamName = new string[1];
                saParamName[0] = llstData[Definition.CONDITION_KEY_PARAM_NAME].ToString();
            }

            if (llstData[Definition.CONDITION_KEY_PARAM_NAME_LIST] != null)
            {
                ArrayList alParamNameList = (ArrayList)llstData[Definition.CONDITION_KEY_PARAM_NAME_LIST];
                saParamName = (string[])alParamNameList.ToArray(typeof(string));
            }

            //PARAM ALIAS
            if (llstData[Definition.CONDITION_KEY_PARAM_ALIAS] != null)
            {
                saParamAlias = new string[1];
                saParamAlias[0] = llstData[Definition.CONDITION_KEY_PARAM_ALIAS].ToString();
            }

            if (llstData[Definition.CONDITION_KEY_PARAM_ALIAS_LIST] != null)
            {
                ArrayList alParamAliasList = (ArrayList)llstData[Definition.CONDITION_KEY_PARAM_ALIAS_LIST];
                saParamAlias = (string[])alParamAliasList.ToArray(typeof(string));
            }

            //PARAM RAWID
            //if (llstData[Definition.CONDITION_KEY_PARAM_RAWID] != null)
            //{
            //    saParamRawID = new string[1];
            //    saParamRawID[0] = llstData[Definition.CONDITION_KEY_PARAM_RAWID].ToString();
            //}

            //if (llstData[Definition.CONDITION_KEY_PARAM_RAWID_LIST] != null)
            //{
            //    ArrayList alParamRawIDList = (ArrayList)llstData[Definition.CONDITION_KEY_PARAM_RAWID_LIST];
            //    saParamRawID = (string[])alParamRawIDList.ToArray(typeof(string));
            //}

            //STEP ID
            if (llstData[Definition.CONDITION_KEY_STEP_ID] != null)
            {
                sStepID = llstData[Definition.CONDITION_KEY_STEP_ID].ToString();
            }

            //RECIPE ID
            if (llstData[Definition.CONDITION_KEY_RECIPE_ID] != null)
            {
                sRecipeID = llstData[Definition.CONDITION_KEY_RECIPE_ID].ToString();
            }


            DataSet dsTrace = new DataSet();

            try
            {
                //DataSet dsFile = _ws.GetTraceTrxFileData(baData);

                if (DSUtil.CheckRowCount(dsFile))
                {
                    //BISTel.PeakPerformance.Client.CommonUtil.GZip gZip = new BISTel.PeakPerformance.Client.CommonUtil.GZip();

                    string eqp_id = string.Empty;
                    string module_id = string.Empty;
                    string module_alias = string.Empty;

                    string lot_id = string.Empty;
                    string recipe_id = string.Empty;
                    string product = string.Empty;
                    string status = string.Empty;

                    string sConfigData = Configuration.getInstance().CustomConfig("fdc_use_filedecompress");

                    bool useFile = sConfigData == "true" ? true : false;

                    foreach (DataRow drFile in dsFile.Tables[0].Rows)
                    {
                        eqp_id = drFile[Definition.BLOB_FIELD_NAME_EQP_ID].ToString();
                        module_id = drFile[Definition.BLOB_FIELD_NAME_MODULE_ID].ToString();
                        module_alias = drFile[Definition.BLOB_FIELD_NAME_MODULE_ALIAS].ToString();

                        lot_id = drFile[Definition.BLOB_FIELD_NAME_LOT_ID].ToString();
                        recipe_id = drFile[Definition.BLOB_FIELD_NAME_RECIPE_ID].ToString();
                        product = drFile[Definition.BLOB_FIELD_NAME_PRODUCT_ID].ToString();
                        status = drFile[Definition.BLOB_FIELD_NAME_STATUS_CD].ToString();

                        StreamReader srTrace = null;
                        try
                        {
                            if (useFile)
                                srTrace = CommonUtility.ConvertBLOBToStreamReaderFile(drFile["FILE_DATA"]);
                            else
                                srTrace = CommonUtility.ConvertBLOBToStreamReader(drFile["FILE_DATA"]);

                            if (srTrace != null)
                            {
                                if (sStepID == null || sStepID == string.Empty || sStepID.ToUpper().Equals("ALL"))
                                {
                                    switch ((TraceParseType)Enum.Parse(typeof(TraceParseType), sTraceParseType))
                                    {
                                        //Tolerence
                                        case TraceParseType.MSPC:
                                            dsTrace.Merge(Parse(srTrace, TraceParseType.MSPC, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                        case TraceParseType.Slot:
                                            dsTrace.Merge(Parse(srTrace, TraceParseType.Slot, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                        default: //TraceParseType.Parameter
                                            dsTrace.Merge(ParseForMemory(srTrace, TraceParseType.Parameter, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias, lot_id, recipe_id, product, status));
                                            break;
                                    }
                                }
                                else
                                {
                                    DataSet dsTempTrace = new DataSet();

                                    switch ((TraceParseType)Enum.Parse(typeof(TraceParseType), sTraceParseType))
                                    {
                                        //Tolerence                                                                                    
                                        case TraceParseType.MSPC:
                                            dsTempTrace.Merge(Parse(srTrace, TraceParseType.MSPC, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                        case TraceParseType.Slot:
                                            dsTempTrace.Merge(Parse(srTrace, TraceParseType.Slot, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias));
                                            break;
                                        default: //TraceParseType.Parameter
                                            dsTempTrace.Merge(ParseForMemory(srTrace, TraceParseType.Parameter, saParamRawID, saParamName, saParamAlias, eqp_id, module_id, module_alias, lot_id, recipe_id, product, status));
                                            break;
                                    }

                                    foreach (DataTable dtTempTrace in dsTempTrace.Tables)
                                    {
                                        dsTrace.Merge(dtTempTrace.Select(String.Format("{0}='{1}'", Definition.BLOB_FIELD_NAME_STEP, sStepID)));

                                        dtTempTrace.Clear();
                                        dtTempTrace.Dispose();
                                    }

                                    dsTempTrace.Clear();
                                    dsTempTrace.Dispose();
                                    dsTempTrace = null;
                                }
                            }                            
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine(ex);

                            LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                        }
                        finally
                        {
                            if (srTrace != null)
                            {
                                srTrace.Close();
                                srTrace = null;
                            }
                        }

                    }
                }
                //GC.Collect();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsTrace;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="parseType"></param>
        /// <returns></returns>
        private DataSet Parse(StreamReader sr, TraceParseType parseType, string[] paramRawIDs, string[] paramNames, string[] paramAlias, string eqp_id, string module_id, string module_alias)
        {
            ParseHeader(sr);

            MakeDefaultDataTable();

            bool[] matchRowInfo;
            UserGroupOptionData[] filterOptionRowInfo;

            ParseLineInfo(sr, parseType, out matchRowInfo, out filterOptionRowInfo);

            //Translate(traceRAWIDs);
            //Translate(paramRawIDs, _listRAWID);
            Translate(paramNames, _listParamName);
            Translate(paramAlias, _listParamAlias);

            DataSet dsTrace = null;

            switch (parseType)
            {
                case TraceParseType.Slot:
                case TraceParseType.Parameter:
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_EQP_ID);
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_MODULE_ID);
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_MODULE_ALIAS);
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_ALIAS);
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_DATA_TYPE_CD);
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_UNIT);

                    dsTrace = ParseParameter(sr, eqp_id, module_id, module_alias, matchRowInfo, filterOptionRowInfo);

                    if (parseType.Equals(TraceParseType.Slot))
                    {
                        dsTrace = ConvertTableForSlot(dsTrace);
                    }

                    break;
                case TraceParseType.MSPC:
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_MSPC_RAWID);
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_MSPC_VALUE);

                    dsTrace = ParseMSPC(sr);

                    break;
            }

            //Resource Clear
            _listRawid.Clear();
            _listParamName.Clear();
            _listParamAlias.Clear();

            _listSlotID.Clear();
            _defaultTable = null;

            _lineInfos = null;
            _svidInfos = null;
            _paramInfos = null;
            _paramNames = null;
            _paramAlias = null;
            _dataTypeCD = null;
            _mspcInfos = null;

            return dsTrace;
        }


        //Memory 증가 때문에 새로 만듬.
        //중복되는 Data제거
        private DataSet ParseForMemory(StreamReader sr, TraceParseType parseType, string[] paramRawIDs, string[] paramNames, string[] paramAlias, string eqp_id, string module_id, string module_alias, string lot_id, string recipe_id, string product, string status)
        {
            ParseHeader(sr);

            //#MEMORY
            //MakeDefaultDataTable();
            MakeDefaultDataTableForMemory();

            //#MEMORY
            //ParseLineInfo(sr, parseType);
            bool[] matchRowInfo;
            UserGroupOptionData[] filterOptionRowInfo;

            ParseLineInfoForMemory(sr, parseType, out matchRowInfo, out filterOptionRowInfo);

            //Translate(traceRAWIDs);
            //Translate(paramRawIDs, _listRAWID);
            Translate(paramNames, _listParamName);
            Translate(paramAlias, _listParamAlias);

            DataSet dsTrace = null;

            switch (parseType)
            {
                case TraceParseType.Slot:
                case TraceParseType.Parameter:
                    //Mitchell
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_EQP_ID);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_MODULE_ID);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_MODULE_ALIAS);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_NAME);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_ALIAS);

                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_RAWID);

                    //Mitchell
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_VALUE_LIST);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_VALUE);

                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_VALUE, typeof(double));

                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_DATA_TYPE_CD);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_UNIT);

                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_TARGET);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LSL);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LCL);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_UCL);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_USL);
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_TARGET, typeof(double));
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LSL, typeof(double));
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LCL, typeof(double));
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_UCL, typeof(double));
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_USL, typeof(double));
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_UHL, typeof(double));
                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LHL,typeof(double));

                    //_defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT);

                    dsTrace = ParseParameterForMemory(sr, eqp_id, module_id, module_alias, lot_id, recipe_id, product, status, matchRowInfo, filterOptionRowInfo);

                    if (parseType.Equals(TraceParseType.Slot))
                    {
                        dsTrace = ConvertTableForSlot(dsTrace);
                    }

                    break;
                case TraceParseType.MSPC:
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_MSPC_RAWID);
                    _defaultTable.Columns.Add(Definition.BLOB_FIELD_NAME_MSPC_VALUE);

                    dsTrace = ParseMSPC(sr);

                    break;
            }

            //Resource Clear
            _listRawid.Clear();
            _listParamName.Clear();
            _listParamAlias.Clear();

            _listSlotID.Clear();
            _defaultTable = null;

            _lineInfos = null;
            _svidInfos = null;
            _paramInfos = null;
            _paramNames = null;
            _paramAlias = null;
            _dataTypeCD = null;
            _mspcInfos = null;

            return dsTrace;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="sr"></param>
        //private void PrepareHeader(StreamReader sr)
        private void ParseHeader(StreamReader sr)
        {
            string line = string.Empty;

            // skip open tag of <header>
            while (sr.Peek() > -1)
            {
                line = sr.ReadLine();

                if (line.IndexOf(Definition.BLOB_FIELD_NAME_HEADER_OPENING) > -1)
                {
                    break;
                }
            }

            // string of header
            while (sr.Peek() > -1)
            {
                line = sr.ReadLine();

                if (line.IndexOf(Definition.BLOB_FIELD_NAME_HEADER_CLOSING) > -1)
                {
                    break;
                }

                if (line.IndexOf(Definition.BLOB_FIELD_NAME_LINE_INFO) > -1)
                {
                    _lineInfos = ParseHeader(line);
                    _nContextCount = _lineInfos.Length;
                }
                else if (line.IndexOf(Definition.BLOB_FIELD_NAME_SVID_INFO) > -1)
                {
                    _svidInfos = ParseHeader(line);
                }
                else if (line.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_INFO) > -1)
                {
                    //_paramInfos = ParseHeader(line);
                    _paramAlias = ParseHeader(line);
                }
                else if (line.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_NAME) > -1)
                {
                    _paramNames = ParseHeader(line);
                }
                //else if (line.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_ALIAS) > -1)
                //{
                //    _paramAlias = ParseHeader(line);
                //}
                else if (line.IndexOf(Definition.BLOB_FIELD_NAME_DATA_TYPE_CD) > -1)
                {
                    _dataTypeCD = ParseHeader(line);
                }
                else if (line.IndexOf(Definition.BLOB_FIELD_NAME_UNIT) > -1)
                {
                    _units = ParseHeader(line);
                }
                else if (line.IndexOf(Definition.BLOB_FIELD_NAME_MSPC_INFO) > -1)
                {
                    _mspcInfos = ParseHeader(line);
                }
            }
        }

        private string[] ParseHeader(string source)
        {
            string[] name_value = source.Split('=');

            if (name_value.Length == 2)
            {
                if (name_value[1].Length > 0)
                {
                    // 2010.08.26 Dylan 추가
                    // 사용하는 RSD 컬럼만 테이블에 추가  ==========
                    if (_isCheckRSDCol && name_value[0].Equals(Definition.BLOB_FIELD_NAME_LINE_INFO))
                    {
                        string[] allValues = name_value[1].Split('\t');
                        List<string> filteredValues = new List<string>();

                        for (int i = 0; i < allValues.Length; i++)
                        {
                            if (allValues[i].ToUpper().Contains("RSD_"))
                            {
                                if (_llstRSDCol.Contains(allValues[i].ToUpper()))
                                {
                                    filteredValues.Add(allValues[i]);
                                }
                            }
                            else
                            {
                                filteredValues.Add(allValues[i]);
                            }
                        }
                        return filteredValues.ToArray();
                    }//======================================================
                    else
                    {
                        return name_value[1].Split('\t');
                    }
                }
            }

            return null;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="parseType"></param>
        private void MakeDefaultDataTable()
        {
            _defaultTable = new DataTable();

            if (_lineInfos.Length > 0)
            {
                foreach (string item in _lineInfos)
                {
                    // 2011.09.06 Dylan : RSD 컬럼은 CODE 가 아닌, NAME 으로 생성
                    if (item.Equals(Definition.BLOB_FIELD_NAME_TIME))
                    {
                        _defaultTable.Columns.Add(item);
                        _defaultTable.Columns[Definition.BLOB_FIELD_NAME_TIME].DataType = typeof(DateTime);
                    }
                    else if (item.ToUpper().Contains("RSD_") && _llstRSDCol[item.ToUpper()] != null)
                    {
                        string sColumnName = _llstRSDCol[item.ToUpper()].ToString();

                        string sSubColumnName = sColumnName;
                        int iTailNumber = 1;
                        while (_defaultTable.Columns.Contains(sSubColumnName))
                        {
                            sSubColumnName = sColumnName + "_" + iTailNumber.ToString();
                            iTailNumber++;
                        }

                        _defaultTable.Columns.Add(sSubColumnName);
                    }
                    else
                    {
                        _defaultTable.Columns.Add(item);
                    }
                    //_defaultTable.Columns.Add(item);

                    //if (item.Equals(Definition.BLOB_FIELD_NAME_TIME))
                    //{
                    //    _defaultTable.Columns[Definition.BLOB_FIELD_NAME_TIME].DataType = typeof(DateTime);
                    //}
                }
            }
        }


        //#MEMORY
        private void MakeDefaultDataTableForMemory()
        {
            _defaultTable = new DataTable();

            if (_lineInfos.Length > 0)
            {
                foreach (string item in _lineInfos)
                {
                    //--
                    if (_lstTraceDataSetInfoCol.Contains(item))
                        continue;

                    // 2011.09.08 Dylan : RSD 컬럼은 CODE 가 아닌, NAME 으로 생성
                    if (item.Equals(Definition.BLOB_FIELD_NAME_TIME))
                    {
                        _defaultTable.Columns.Add(item);
                        _defaultTable.Columns[Definition.BLOB_FIELD_NAME_TIME].DataType = typeof(DateTime);
                    }
                    else if (item.ToUpper().Contains("RSD_") && _llstRSDCol[item.ToUpper()] != null)
                    {
                        _defaultTable.Columns.Add(_llstRSDCol[item.ToUpper()].ToString());
                    }
                    else
                    {
                        _defaultTable.Columns.Add(item);
                    }
                    //_defaultTable.Columns.Add(item);

                    //if (item.Equals(Definition.BLOB_FIELD_NAME_TIME))
                    //{
                    //    _defaultTable.Columns[Definition.BLOB_FIELD_NAME_TIME].DataType = typeof(DateTime);
                    //}
                }
            }
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="sr"></param>
        private void ParseLineInfo(StreamReader sr, TraceParseType parseType, out bool[] matchRowInfo, out UserGroupOptionData[] filterOptionRowInfo)
        {
            matchRowInfo = null;
            filterOptionRowInfo = null;

            string[][] lineInfoDatas = new string[_lineInfos.Length][];

            string line = string.Empty;

            int lineIndex = 0;
            while (lineIndex < _lineInfos.Length && sr.Peek() > -1)
            {
                line = sr.ReadLine();

                if (line.IndexOf(_lineInfos[lineIndex]) > -1)
                {
                    lineInfoDatas[lineIndex] = line.Split('\t');
                    lineIndex++;
                }
            }

            if (lineInfoDatas.Length < 1)
            {
                return;
            }

            if (lineInfoDatas[0].Length > 0)
            {
                matchRowInfo = new bool[lineInfoDatas[0].Length - 1];
                filterOptionRowInfo = new UserGroupOptionData[matchRowInfo.Length];

                DataRow dr = null;

                for (int row = 1; row < lineInfoDatas[0].Length; row++)
                {
                    bool isMatch = true;

                    dr = _defaultTable.NewRow();

                    Dictionary<string, string> compareValue = new Dictionary<string, string>();

                    // slot 별로 table을 나누기 위한 분류
                    if (parseType.Equals(TraceParseType.Slot))
                    {
                        for (int col = 0; col < lineInfoDatas.Length; col++)
                        {
                            if (!_listSlotID.Contains(lineInfoDatas[col][row]))
                            {
                                _listSlotID.Add(lineInfoDatas[col][row]);
                            }

                            dr[col] = lineInfoDatas[col][row];
                        }
                    }
                    else
                    {
                        for (int col = 0; col < lineInfoDatas.Length; col++)
                        {
                            if (lineInfoDatas[col][0].Equals(Definition.BLOB_FIELD_NAME_TIME))
                            {
                                //dr[col] = DateTime.Parse(lineInfoDatas[col][row]);
                                dr[col] = EESUtil.ConvertStringToDateTime(lineInfoDatas[col][row]);
                            }
                            else
                            {
                                if (_dataRestrictionFilter.IsDataRestiction)
                                {
                                    string blobHeader = lineInfoDatas[col][0].ToString();

                                    string contextCode = blobHeader.ToUpper();
                                    if(_contextBlobHeaderMapping.ContainsKey(blobHeader))
                                    {
                                        contextCode = _contextBlobHeaderMapping[blobHeader];
                                    }

                                    string value = lineInfoDatas[col][row].ToString();

                                    compareValue.Add(contextCode, value);
                                }

                                dr[col] = lineInfoDatas[col][row];
                            }
                        }
                    }

                    isMatch = _dataRestrictionFilter.IsMatch(compareValue);

                    filterOptionRowInfo[row - 1] = new UserGroupOptionData();
                    if (isMatch)
                    {
                        filterOptionRowInfo[row - 1].IsDisplaySpec = _dataRestrictionFilter.CurrentOption.IsDisplaySpec;
                    }

                    matchRowInfo[row - 1] = isMatch;

                    if (isMatch || !_dataRestrictionFilter.IsDisappearNotAllowedData)
                    {
                        _defaultTable.Rows.Add(dr);
                    }
                }
            }
        }

        //#MEMORY
        private void ParseLineInfoForMemory(StreamReader sr, TraceParseType parseType, out bool[] matchRowInfo, out UserGroupOptionData[] filterOptionRowInfo)
        {
            matchRowInfo = null;
            filterOptionRowInfo = null;

            string[][] lineInfoDatas = new string[_lineInfos.Length][];
            string[][] excludeLineInfoDatas = new string[_lineInfos.Length][];

            string line = string.Empty;

            for (int i = 0; i < _lineInfos.Length && sr.Peek() > -1; /*i++*/) // 2011.09.08 Dylan
            {
                line = sr.ReadLine();

                if (_lstTraceDataSetInfoCol.Contains(_lineInfos[i]))
                {
                    excludeLineInfoDatas[i] = line.Split('\t');
                    i++; // 2011.09.08 Dylan : Loop 에서 index 증가 로직 제거에 의한 index 증가
                    continue;
                }

                if (line.IndexOf(_lineInfos[i]) > -1)
                {
                    lineInfoDatas[i] = line.Split('\t');
                    i++; // 2011.09.08 Dylan : USE_YN = 'Y' 인 RSD 컬럼만 Parsing 할 경우, index 증가 수정
                }
            }

            // 2011.09.08 Dylan : _lstTraceDataSetInfoCol 에 status 가 있을 경우,
            // StreamReader 가 status 까지 읽지 못하여 Parameter Parsing 이 잘못되는 문제 수정
            string sTmpStatus = line.Split('\t')[0];
            while (!sTmpStatus.Equals("status"))
            {
                sTmpStatus = sr.ReadLine().Split('\t')[0];
            }

            if (lineInfoDatas.Length < 1)
            {
                return;
            }

            if (lineInfoDatas[0].Length > 0)
            {
                matchRowInfo = new bool[lineInfoDatas[0].Length - 1];
                filterOptionRowInfo = new UserGroupOptionData[matchRowInfo.Length];

                DataRow dr = null;

                for (int row = 1; row < lineInfoDatas[0].Length; row++)
                {
                    bool isMatch = true;

                    dr = _defaultTable.NewRow();

                    Dictionary<string, string> compareValue = new Dictionary<string, string>();

                    // slot 별로 table을 나누기 위한 분류
                    if (parseType.Equals(TraceParseType.Slot))
                    {
                        for (int col = 0; col < lineInfoDatas.Length; col++)
                        {
                            if (!_listSlotID.Contains(lineInfoDatas[col][row]))
                            {
                                _listSlotID.Add(lineInfoDatas[col][row]);
                            }

                            dr[col] = lineInfoDatas[col][row];
                        }
                    }
                    else
                    {
                        for (int col = 0; col < lineInfoDatas.Length; col++)
                        {
                            string[][] lineInfoTempDatas = (lineInfoDatas[col] != null) ? lineInfoDatas : excludeLineInfoDatas;
                            if (lineInfoTempDatas[col] == null)
                            {
                                continue;
                            }

                            string colName = lineInfoTempDatas[col][0].ToString();

                            if (colName.Equals(Definition.BLOB_FIELD_NAME_TIME))
                            {
                                dr[colName] = EESUtil.ConvertStringToDateTime(lineInfoTempDatas[col][row]);
                            }
                            else
                            {
                                if (_dataRestrictionFilter.IsDataRestiction)
                                {
                                    string contextCode = colName.ToUpper();
                                    if (_contextBlobHeaderMapping.ContainsKey(colName))
                                    {
                                        contextCode = _contextBlobHeaderMapping[colName];
                                    }

                                    string value = lineInfoTempDatas[col][row].ToString();

                                    compareValue.Add(contextCode, value);
                                }

                                if (colName.ToUpper().StartsWith("RSD_") && _llstRSDCol[colName.ToUpper()] != null)
                                {
                                    colName = _llstRSDCol[colName.ToUpper()].ToString();
                                }
                                else
                                {
                                    colName = lineInfoTempDatas[col][0].ToString();
                                }

                                if (lineInfoTempDatas == lineInfoDatas)
                                {
                                    dr[colName] = lineInfoTempDatas[col][row];
                                }
                            }
                        }
                    }

                    isMatch = _dataRestrictionFilter.IsMatch(compareValue);

                    filterOptionRowInfo[row - 1] = new UserGroupOptionData();
                    if (isMatch)
                    {
                        filterOptionRowInfo[row - 1].IsDisplaySpec = _dataRestrictionFilter.CurrentOption.IsDisplaySpec;
                    }

                    matchRowInfo[row - 1] = isMatch;

                    if (isMatch || !_dataRestrictionFilter.IsDisappearNotAllowedData)
                    {
                        _defaultTable.Rows.Add(dr);
                    }
                }
            }
        }


        private void Translate(string[] traceRAWIDs)
        {
            _listRawid.Clear();

            if (traceRAWIDs == null)
            {
                return;
            }

            if (traceRAWIDs.Length == 0)
            {
                return;
            }

            foreach (string rawid in traceRAWIDs)
            {
                _listRawid.Add(rawid);
            }
        }

        private void Translate(string[] sourceArray, List<string> targetList)
        {
            targetList.Clear();

            if (sourceArray == null)
            {
                return;
            }

            if (sourceArray.Length == 0)
            {
                return;
            }

            foreach (string source in sourceArray)
            {
                targetList.Add(source);
            }
        }
        
        private DataSet ParseParameter(StreamReader sr, string eqp_id, string module_id, string module_alias, bool[] matchRowInfo, UserGroupOptionData[] filterOptionRowInfo)
        {
            DataSet dsParameter = new DataSet();

            try
            {
                string line = string.Empty;
                string recipe = string.Empty;
                string[] values = null;
                string[] saValue = null;
                string[] saSpecList = null;
                string[] saSpec = null;

                for (int i = 0; i < _paramAlias.Length && sr.Peek() > -1; i++)
                {
                    if (_paramAlias[i].Length == 0)
                    {
                        continue;
                    }
                        
                    if (_listParamAlias.Count > 0 || _listParamName.Count > 0)
                    {
                        if (!_listParamAlias.Contains(_paramAlias[i]) && !_listParamName.Contains(_paramNames[i]))
                        {
                            string temp=sr.ReadLine();
                            continue;
                        }
                    }

                    // Fault & Alarm UI의 Alarm에 대한 View Trace Data 를 위한 처리.
                    // [2009.09.23. Edwin]
                    if (_useAlarmTraceDataView)
                    {
                        if (!_selectedParameterFromAlarmTraceDataView.Contains(_paramAlias[i]))
                        {
                            continue;
                        }
                    }

                    line = sr.ReadLine();

                    DataTable paramTable = _defaultTable.Copy();

                    recipe = paramTable.Rows[0][Definition.BLOB_FIELD_NAME_RECIPE].ToString();

                    int index = 0;

                    if (recipe == string.Empty)
                    {
                        while (index < paramTable.Rows.Count)
                        {
                            recipe = paramTable.Rows[index][Definition.BLOB_FIELD_NAME_RECIPE].ToString();
                            if (recipe != string.Empty)
                                break;
                            index++;

                        }
                    }

                    //edit by Adil 20241031 BT-3342 Lot History 跨Module多lot能同时画图 代码初始化
                    //paramTable.TableName = string.Format("{0}^{1}^{2}^{3}^{4}", 
                    //    eqp_id, module_alias, paramTable.Rows[0][Definition.BLOB_FIELD_NAME_LOTID].ToString(),
                    //    recipe,_paramAlias[i]); //_paramNames[i]);
                    paramTable.TableName = string.Format("{0}^{1}^{2}",
                        paramTable.Rows[0][Definition.BLOB_FIELD_NAME_LOTID].ToString(),
                        recipe, _paramAlias[i]); //_paramNames[i]);

                    bool isNumDataType = true;

                    if (!dsParameter.Tables.Contains(paramTable.TableName))
                    {
                        //Data Type 이 Numeric 인지 Check
                        if (_dataTypeCD[i].Equals(Definition.PARAM_DATA_TYPE_FLT) || _dataTypeCD[i].Equals(Definition.PARAM_DATA_TYPE_INT) || _dataTypeCD[i].Equals(Definition.PARAM_DATA_TYPE_LONG))
                        {
                            if (paramTable.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_VALUE))
                            {
                                if(!(paramTable.Columns[Definition.BLOB_FIELD_NAME_PARAM_VALUE].DataType is Double))
                                {
                                    paramTable.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_VALUE);
                                    paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_VALUE, typeof(Double));
                                }
                            }
                            else
                            {
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_VALUE, typeof(Double));
                            }
                        }
                        else
                        {
                            isNumDataType = false;

                            if (!paramTable.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_VALUE))
                            {
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_VALUE);
                            }
                        }

                        dsParameter.Tables.Add(paramTable);
                    }

                    #region : Param

                    values = line.Split('\t');
                    if (values.Length == 0)
                    {
                        continue;
                    }

                    int idxCol_DATA_TYPE_CD = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_DATA_TYPE_CD);
                    int idxCol_UNIT = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_UNIT);
                    int idxCol_EQP_ID = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_EQP_ID);
                    int idxCol_MODULE_ID = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_MODULE_ID);
                    int idxCol_MODULE_ALIAS = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_MODULE_ALIAS);
                    int idxCol_PARAM_ALIAS = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_ALIAS);
                    int idxCol_PARAM_VALUE = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_VALUE);

                    SortedList<int, int> idxCol_TARGET = new SortedList<int, int>();
                    SortedList<int, int> idxCol_LSL = new SortedList<int, int>();
                    SortedList<int, int> idxCol_LCL = new SortedList<int, int>();
                    SortedList<int, int> idxCol_UCL = new SortedList<int, int>();
                    SortedList<int, int> idxCol_USL = new SortedList<int, int>();
                    SortedList<int, int> idxCol_LS_FAULT = new SortedList<int, int>();

                    List<int> deleteRowIndexList = new List<int>();

                    int idxCol_PARAM_FAULT_STATUS = -1;

                    int rowIndex = 0;
                    for (int valueIndex = 1; valueIndex < values.Length; valueIndex++)
                    {
                        if (_dataRestrictionFilter.IsDataRestiction &&
                            (!matchRowInfo[valueIndex - 1] && _dataRestrictionFilter.IsDisappearNotAllowedData))
                        {
                            continue;
                        }

                        if (paramTable.Rows.Count > rowIndex)
                        {
                            //DATA TYPE CD
                            if (_dataTypeCD != null && _dataTypeCD.Length > 0)
                            {
                                paramTable.Rows[rowIndex][idxCol_DATA_TYPE_CD] = _dataTypeCD[i];
                            }

                            if (_units != null && _units.Length > 0)
                            {
                                paramTable.Rows[rowIndex][idxCol_UNIT] = _units[i];
                            }

                            paramTable.Rows[rowIndex][idxCol_EQP_ID] = eqp_id;

                            //MODULE ID, MODULE ALIAS
                            paramTable.Rows[rowIndex][idxCol_MODULE_ID] = module_id;
                            paramTable.Rows[rowIndex][idxCol_MODULE_ALIAS] = module_alias;

                            //PARAM ALIAS
                            if (_paramAlias != null && _paramAlias.Length > 0)
                            {
                                paramTable.Rows[rowIndex][idxCol_PARAM_ALIAS] = _paramAlias[i];
                            }

                            #region : Value

                            saValue = values[valueIndex].Split('@');

                            if (isNumDataType)
                            {
                                try
                                {
                                    if (_dataRestrictionFilter.IsDataRestiction &&
                                        (!matchRowInfo[valueIndex - 1] && !_dataRestrictionFilter.IsDisappearNotAllowedData))
                                    {
                                        paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = double.NaN;
                                    }
                                    else if (string.IsNullOrEmpty(saValue[0]))
                                    {
                                        paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = double.NaN;
                                    }
                                    else if ("_".Equals(saValue[0]))
                                    {
                                        deleteRowIndexList.Add(rowIndex);
                                        rowIndex++;
                                        continue;
                                    }
                                    else
                                    {
                                        paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = EESUtil.ConvertStringToNumber(saValue[0]);
                                    }
                                }
                                catch (FormatException fex)
                                {
                                    BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, fex);
                                    BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { "Parameter value is invalid data type. So this data is ignored.", "Parameter : " + _paramAlias[i], "DataType : " + _dataTypeCD[i], "Row Num : " + rowIndex, "Data Value : " + saValue[0] });
                                }
                                catch (Exception ex)
                                {
                                    BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                                }
                            }
                            else if (_dataRestrictionFilter.IsDataRestiction &&
                                (!matchRowInfo[valueIndex - 1] && !_dataRestrictionFilter.IsDisappearNotAllowedData))
                            {
                                paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = double.NaN.ToString();
                            }
                            else if ("_".Equals(saValue[0]))
                            {
                                deleteRowIndexList.Add(rowIndex);
                                rowIndex++;
                                continue;
                            }
                            else
                            {
                                paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = saValue[0];
                            }

                            #endregion

                            #region : Spec

                            int iSpecCount = 0;
                            if (!_dataRestrictionFilter.IsDataRestiction || (matchRowInfo[valueIndex - 1] && filterOptionRowInfo[valueIndex - 1].IsDisplaySpec))
                            {
                                saSpecList = saValue[1].Split('~');
                                iSpecCount = saSpecList.Length;

                                for (int iSpec = 0; iSpec < iSpecCount; iSpec++)
                                {
                                    string sTail = string.Empty;

                                    //Spec이 두개 이상일 경우 Spec Column Name에 index를 붙인다.
                                    if (iSpec > 0)
                                        sTail = "_" + iSpec.ToString();

                                    saSpec = saSpecList[iSpec].Split('^');

                                    if (saSpec.Length > 5)
                                    {
                                        //Spec Order에 해당 Column이 없을 경우 생성
                                        if (!idxCol_TARGET.ContainsKey(iSpec))
                                        {
                                            paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_TARGET + sTail, typeof(double));
                                            paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LSL + sTail, typeof(double));
                                            paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LCL + sTail, typeof(double));
                                            paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_UCL + sTail, typeof(double));
                                            paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_USL + sTail, typeof(double));
                                            paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT + sTail);

                                            idxCol_TARGET.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_TARGET + sTail));
                                            idxCol_LSL.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LSL + sTail));
                                            idxCol_LCL.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LCL + sTail));
                                            idxCol_UCL.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_UCL + sTail));
                                            idxCol_USL.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_USL + sTail));
                                            idxCol_LS_FAULT.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT + sTail));
                                        }

                                        try
                                        {
                                            if (saSpec[0].Length > 0) { paramTable.Rows[rowIndex][idxCol_TARGET[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[0]); }
                                            if (saSpec[1].Length > 0) { paramTable.Rows[rowIndex][idxCol_LSL[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[1]); }
                                            if (saSpec[2].Length > 0) { paramTable.Rows[rowIndex][idxCol_LCL[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[2]); }
                                            if (saSpec[3].Length > 0) { paramTable.Rows[rowIndex][idxCol_UCL[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[3]); }
                                            if (saSpec[4].Length > 0) { paramTable.Rows[rowIndex][idxCol_USL[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[4]); }
                                            if (saSpec[5].Length > 0) { paramTable.Rows[rowIndex][idxCol_LS_FAULT[iSpec]] = saSpec[5]; }
                                        }
                                        catch (Exception ex)
                                        {
                                            BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                                        }
                                    }
                                }
                            }

                            #endregion

                            #region : Fault Status

                            //if (!paramTable.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET))
                            if (!idxCol_TARGET.ContainsKey(0))
                            {
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_TARGET, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LSL, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LCL, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_UCL, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_USL, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT);

                                idxCol_TARGET.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_TARGET));
                                idxCol_LSL.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LSL));
                                idxCol_LCL.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LCL));
                                idxCol_UCL.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_UCL));
                                idxCol_USL.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_USL));
                                idxCol_LS_FAULT.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT));
                            }


                            // FDC-2611
                            // FAULT_STATUS 컬럼을 추가하여 MultiSpec 과 같이 Spec 이 두 개 이상인 경우 BLOB 데이터의 FAULT_STATUS 값을,
                            // 일반적인 Single Spec 의 경우 LS_FAULT 값을 동일하게 세팅한다.
                            // Step 별로 Multi Spec 과 Normal(Single) Spec 이 혼용되어 사용되는 경우에도 FAULT_STATUS 값을 사용하여 FAULT LEVEL Bar를 그릴 수 있다.
                            //if (!paramTable.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS))
                            if (idxCol_PARAM_FAULT_STATUS.Equals(-1))
                            {
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS);
                                idxCol_PARAM_FAULT_STATUS = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS);
                            }

                            if (iSpecCount > 1)
                            {
                                string[] saFaultStatus = saSpecList[saSpecList.Length - 1].Split('$');

                                if (saFaultStatus != null && saFaultStatus.Length > 1)
                                {
                                    paramTable.Rows[rowIndex][idxCol_PARAM_FAULT_STATUS] = saFaultStatus[1];
                                }
                            }
                            else
                            {
                                paramTable.Rows[rowIndex][idxCol_PARAM_FAULT_STATUS] = paramTable.Rows[rowIndex][idxCol_LS_FAULT[0]];
                            }

                            #endregion
                        }

                        rowIndex++;
                    }

                    if (deleteRowIndexList.Count > 0)
                    {
                        for (int z = deleteRowIndexList.Count - 1; z >= 0; z--)
                        {
                            int deleteRowIndex = deleteRowIndexList[z];
                            paramTable.Rows.RemoveAt(deleteRowIndex);
                        }
                        paramTable.AcceptChanges();
                    }

                    #endregion
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);

            }

            _useAlarmTraceDataView = false;
            _selectedParameterFromAlarmTraceDataView = null;

            return dsParameter;
        }

        private DataSet ParseParameterForMemory(StreamReader sr, string eqp_id, string module_id, string module_alias, string lot_id, string recipe_id, string product, string status, bool[] matchRowInfo, UserGroupOptionData[] filterOptionRowInfo)
        {
            DataSet dsParameter = new DataSet();

            try
            {
                string line = string.Empty;
                string recipe = string.Empty;
                string[] values = null;
                string[] saValue = null;
                string[] saSpecList = null;
                string[] saSpec = null;

                for (int i = 0; i < _paramAlias.Length && sr.Peek() > -1; i++)
                {
                    if (_paramAlias[i].Length == 0)
                    {
                        continue;
                    }

                    if (_listParamAlias.Count > 0 || _listParamName.Count > 0)
                    {
                        if (!_listParamAlias.Contains(_paramAlias[i]) && !_listParamName.Contains(_paramNames[i]))
                        {
                            string temp = sr.ReadLine();
                            continue;
                        }
                    }

                    // Fault & Alarm UI의 Alarm에 대한 View Trace Data 를 위한 처리.
                    // [2009.09.23. Edwin]
                    if (_useAlarmTraceDataView)
                    {
                        if (!_selectedParameterFromAlarmTraceDataView.Contains(_paramAlias[i]))
                        {
                            continue;
                        }
                    }

                    line = sr.ReadLine();

                    DataTable paramTable = _defaultTable.Copy();

                    paramTable.TableName = string.Format("{0}^{1}^{2}^{3}^{4}",
                        eqp_id, module_alias, lot_id, recipe_id, _paramAlias[i]);

                    bool isDataTypeNumeric = true;

                    if (!dsParameter.Tables.Contains(paramTable.TableName))
                    {
                        //Data Type 이 Numeric 인지 Check
                        if (_dataTypeCD[i].Equals(Definition.PARAM_DATA_TYPE_FLT) || _dataTypeCD[i].Equals(Definition.PARAM_DATA_TYPE_INT) || _dataTypeCD[i].Equals(Definition.PARAM_DATA_TYPE_LONG))
                        {
                            if (paramTable.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_VALUE))
                            {
                                if (!(paramTable.Columns[Definition.BLOB_FIELD_NAME_PARAM_VALUE].DataType is Double))
                                {
                                    paramTable.Columns.Remove(Definition.BLOB_FIELD_NAME_PARAM_VALUE);
                                    paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_VALUE, typeof(Double));
                                }
                            }
                            else
                            {
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_VALUE, typeof(Double));
                            }
                        }
                        else
                        {
                            isDataTypeNumeric = false;

                            if (!paramTable.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_VALUE))
                            {
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_VALUE);
                            }
                        }

                        dsParameter.Tables.Add(paramTable);
                    }

                    //TraceDataSetInfo
                    Dictionary<string, string> lstTraceDataSetInfoCol = new Dictionary<string, string>();
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_EQP_ID, eqp_id);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_MODULE_ID, module_id);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_MODULE_ALIAS, module_alias);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_LOTID, lot_id);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_RECIPE, recipe_id);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_PRODUCT, product);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_STATUS, status);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_PARAM_NAME, _paramNames[i]);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_PARAM_ALIAS, _paramAlias[i]);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_DATA_TYPE_CD, _dataTypeCD[i]);
                    lstTraceDataSetInfoCol.Add(Definition.BLOB_FIELD_NAME_UNIT, _units[i]);

                    _traceDataSetInfo.Add(paramTable.TableName, lstTraceDataSetInfoCol);

                    values = line.Split('\t');
                    if (values.Length == 0)
                    {
                        continue;
                    }

                    int idxCol_PARAM_VALUE = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_VALUE);

                    SortedList<int, int> idxCol_TARGET = new SortedList<int, int>();
                    SortedList<int, int> idxCol_LSL = new SortedList<int, int>();
                    SortedList<int, int> idxCol_LCL = new SortedList<int, int>();
                    SortedList<int, int> idxCol_UCL = new SortedList<int, int>();
                    SortedList<int, int> idxCol_USL = new SortedList<int, int>();
                    SortedList<int, int> idxCol_LS_FAULT = new SortedList<int, int>();

                    List<int> deleteRowIndexList = new List<int>();
                    
                    int idxCol_PARAM_FAULT_STATUS = -1;

                    int rowIndex = 0;
                    for (int valueIndex = 1; valueIndex < values.Length; valueIndex++)
                    {
                        if (_dataRestrictionFilter.IsDataRestiction &&
                            (!matchRowInfo[valueIndex - 1] && _dataRestrictionFilter.IsDisappearNotAllowedData))
                        {
                            continue;
                        }

                        if (paramTable.Rows.Count > rowIndex)
                        {
                            #region : Value

                            saValue = values[valueIndex].Split('@');

                            if (isDataTypeNumeric)
                            {
                                try
                                {
                                    if (_dataRestrictionFilter.IsDataRestiction &&
                                        (!matchRowInfo[valueIndex - 1] && !_dataRestrictionFilter.IsDisappearNotAllowedData))
                                    {
                                        paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = double.NaN;
                                    }
                                    else if (string.IsNullOrEmpty(saValue[0]))
                                    {
                                        paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = double.NaN;
                                    }
                                    else if ("_".Equals(saValue[0]))
                                    {
                                        deleteRowIndexList.Add(rowIndex);
                                        rowIndex++;
                                        continue;
                                    }
                                    else
                                    {
                                        paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = EESUtil.ConvertStringToNumber(saValue[0]);
                                    }
                                }
                                catch (FormatException fex)
                                {
                                    BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, fex);
                                    BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { "Parameter value is invalid data type. So this data is ignored.", "Parameter : " + _paramAlias[i], "DataType : " + _dataTypeCD[i], "Row Num : " + rowIndex, "Data Value : " + saValue[0] });
                                }
                                catch (Exception ex)
                                {
                                    BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                                }
                            }
                            else if (_dataRestrictionFilter.IsDataRestiction &&
                                (!matchRowInfo[valueIndex - 1] && !_dataRestrictionFilter.IsDisappearNotAllowedData))
                            {
                                paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = double.NaN.ToString();
                            }
                            else if ("_".Equals(saValue[0]))
                            {
                                deleteRowIndexList.Add(rowIndex);
                                rowIndex++;
                                continue;
                            }
                            else
                            {
                                paramTable.Rows[rowIndex][idxCol_PARAM_VALUE] = saValue[0];
                            }

                            #endregion

                            #region : Spec

                            int iSpecCount = 0;
                            if (!_dataRestrictionFilter.IsDataRestiction || (matchRowInfo[valueIndex - 1] && filterOptionRowInfo[valueIndex - 1].IsDisplaySpec))
                            {
                                saSpecList = saValue[1].Split('~');
                                iSpecCount = saSpecList.Length;
                            }

                            for (int iSpec = 0; iSpec < iSpecCount; iSpec++)
                            {
                                string sTail = string.Empty;

                                //Spec이 두개 이상일 경우 Spec Column Name에 index를 붙인다.
                                if (iSpec > 0)
                                    sTail = "_" + iSpec.ToString();

                                saSpec = saSpecList[iSpec].Split('^');

                                if (saSpec.Length > 5)
                                {
                                    //if (!paramTable.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET + sTail))
                                    if (!idxCol_TARGET.ContainsKey(iSpec))
                                    {
                                        paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_TARGET + sTail, typeof(double));
                                        paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LSL + sTail, typeof(double));
                                        paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LCL + sTail, typeof(double));
                                        paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_UCL + sTail, typeof(double));
                                        paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_USL + sTail, typeof(double));
                                        paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT + sTail);

                                        idxCol_TARGET.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_TARGET + sTail));
                                        idxCol_LSL.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LSL + sTail));
                                        idxCol_LCL.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LCL + sTail));
                                        idxCol_UCL.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_UCL + sTail));
                                        idxCol_USL.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_USL + sTail));
                                        idxCol_LS_FAULT.Add(iSpec, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT + sTail));
                                    }

                                    try
                                    {
                                        if (saSpec[0].Length > 0) { paramTable.Rows[rowIndex][idxCol_TARGET[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[0]); }
                                        if (saSpec[1].Length > 0) { paramTable.Rows[rowIndex][idxCol_LSL[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[1]); }
                                        if (saSpec[2].Length > 0) { paramTable.Rows[rowIndex][idxCol_LCL[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[2]); }
                                        if (saSpec[3].Length > 0) { paramTable.Rows[rowIndex][idxCol_UCL[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[3]); }
                                        if (saSpec[4].Length > 0) { paramTable.Rows[rowIndex][idxCol_USL[iSpec]] = EESUtil.ConvertStringToNumber(saSpec[4]); }
                                        if (saSpec[5].Length > 0) { paramTable.Rows[rowIndex][idxCol_LS_FAULT[iSpec]] = saSpec[5]; }
                                    }
                                    catch (Exception ex)
                                    {
                                        BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                                    }
                                }
                            }

                            #endregion

                            #region : Fault Status

                            //if (!paramTable.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_TARGET))
                            if (!idxCol_TARGET.ContainsKey(0))
                            {
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_TARGET, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LSL, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LCL, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_UCL, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_USL, typeof(double));
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT);

                                idxCol_TARGET.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_TARGET));
                                idxCol_LSL.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LSL));
                                idxCol_LCL.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LCL));
                                idxCol_UCL.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_UCL));
                                idxCol_USL.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_USL));
                                idxCol_LS_FAULT.Add(0, paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_LS_FAULT));
                            }


                            // FDC-2611
                            // FAULT_STATUS 컬럼을 추가하여 MultiSpec 과 같이 Spec 이 두 개 이상인 경우 BLOB 데이터의 FAULT_STATUS 값을,
                            // 일반적인 Single Spec 의 경우 LS_FAULT 값을 동일하게 세팅한다.
                            // Step 별로 Multi Spec 과 Normal(Single) Spec 이 혼용되어 사용되는 경우에도 FAULT_STATUS 값을 사용하여 FAULT LEVEL Bar를 그릴 수 있다.
                            //if (!paramTable.Columns.Contains(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS))
                            if (idxCol_PARAM_FAULT_STATUS.Equals(-1))
                            {
                                paramTable.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS);
                                idxCol_PARAM_FAULT_STATUS = paramTable.Columns.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_FAULT_STATUS);
                            }

                            if (iSpecCount > 1)
                            {
                                string[] saFaultStatus = saSpecList[saSpecList.Length - 1].Split('$');

                                if (saFaultStatus != null && saFaultStatus.Length > 1)
                                {
                                    paramTable.Rows[rowIndex][idxCol_PARAM_FAULT_STATUS] = saFaultStatus[1];
                                }
                            }
                            else
                            {
                                paramTable.Rows[rowIndex][idxCol_PARAM_FAULT_STATUS] = paramTable.Rows[rowIndex][idxCol_LS_FAULT[0]];
                            }

                            #endregion
                        }

                        rowIndex++;
                    }

                    if (deleteRowIndexList.Count > 0)
                    {
                        for (int z = deleteRowIndexList.Count - 1; z >= 0; z--)
                        {
                            int deleteRowIndex = deleteRowIndexList[z];
                            paramTable.Rows.RemoveAt(deleteRowIndex);
                        }
                        paramTable.AcceptChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            _useAlarmTraceDataView = false;
            _selectedParameterFromAlarmTraceDataView = null;

            return dsParameter;
        }


        private DataSet ConvertTableForSlot(DataSet dsParam)
        {
            DataSet ds = new DataSet();

            try
            {
                foreach (DataTable dt in dsParam.Tables)
                {
                    for (int i = 0; i < _listSlotID.Count; i++)
                    {
                        DataSet dsTemp = new DataSet();
                        dsTemp.Merge(dt.Select(String.Format("{0}='{1}'", Definition.BLOB_FIELD_NAME_SLOT, _listSlotID[i])));

                        if (dsTemp.Tables.Count > 0)
                        {
                            if (ds.Tables.Contains(_listSlotID[i]))
                            {
                                ds.Tables[_listSlotID[i]].Merge(dsTemp.Tables[0].Copy());
                            }
                            else
                            {
                                DataTable newTable = dsTemp.Tables[0].Copy();
                                newTable.TableName = _listSlotID[i];
                                ds.Tables.Add(newTable);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }


        private DataSet ParseMSPC(StreamReader sr)
        {
            DataSet dsMSPC = new DataSet();

            for (int i = 0; i < _paramInfos.Length && sr.Peek() > -1; i++)
            {
                if (_paramInfos[i].Length > 0)
                {
                    sr.ReadLine();
                }
            }

            for (int i = 0; i < _mspcInfos.Length && sr.Peek() > -1; i++)
            {
                if (_mspcInfos[i].Length > 0)
                {
                    if (_listRawid.Count > 0)
                    {
                        if (!_listRawid.Contains(_mspcInfos[i]))
                        {
                            continue;
                        }
                    }

                    string line = sr.ReadLine();

                    DataTable mspcTable = _defaultTable.Copy();
                    mspcTable.TableName = _mspcInfos[i];

                    dsMSPC.Tables.Add(mspcTable);

                    string[] values = line.Split('\t');

                    if (values.Length > 1)
                    {
                        for (int row = 1; row < values.Length; row++)
                        {
                            if (mspcTable.Rows.Count > row - 1)
                            {
                                mspcTable.Rows[row - 1][Definition.BLOB_FIELD_NAME_MSPC_RAWID] = _mspcInfos[i];
                                mspcTable.Rows[row - 1][Definition.BLOB_FIELD_NAME_MSPC_VALUE] = values[row];
                            }
                        }
                    }
                }
            }

            return dsMSPC;
        }











        //BLOB Info   

        #region BLOB Conetext Info Parsing

        public DataSet GetLotData(LinkedList llstData)
        {
            //byte[] btData = llstData.GetSerialData();
            //DataSet dsFile = _ws.GetTraceTrxFileData(btData);

            //return dsFile;

            //return BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstData.GetSerialData());
            return (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstData.GetSerialData());
        }

        public DataSet GetContextInfo(LinkedList llstData)
        {
            //if (_ws == null) _ws = new WebServiceController<eFDCWebService>().Create();

            /**
             * [R]equre, [O]ption
             * 
             * #1.CONTEXT 정보로 BLOB를 가져올 시
             * [ ] CONDITION_KEY_EQP_RAWID
             * [R] CONDITION_KEY_MODULE_RAWID
             * [R] CONDITION_KEY_LOT_ID             //LOT 단위 조회
             * [O] CONDITION_KEY_LOT_ID_LIST        //LOT LIST 조회
             * [O] CONDITION_KEY_SLOT               //SLOT 단위 조희
             * [O] CONDITION_KEY_SUBSTRATE_ID       //SUBSTRATE 단위 조회
             * [ ] CONDITION_KEY_PRODUCT_ID
             * [R] CONDITION_KEY_RECIPE_ID
             * [R] CONDITION_KEY_START_DTTS
             * [R] CONDITION_KEY_END_DTTS
             * 
             * #2.LOT_SUBSTRATE DataSet으로 가져올 시 (DB Column 정보와 일치하여야함)
             * [R] CONDITION_KEY_DATASET
             * 
             * #3.RAWID로 BLOB DATA를 가져올 시
             * [R] CONDITION_KEY_RAWID OR CONDITION_KEY_PARAM_RAWID_LIST
             * 
             * ## 공통 옵션
             * [O] CONDITION_KEY_TRACE_PARSE_TYPE
             * [ ] CONDITION_KEY_PARAM_NAME OR CONDITION_KEY_PARAM_NAME_LIST
             * [O] CONDITION_KEY_PARAM_RAWID OR CONDITION_KEY_PARAM_RAWID_LIST
             * [O] CONDITION_KEY_STEP_ID
             * */

            //DataSet dsTraceDataSet = new DataSet();

            DataSet dsTraceInfo = new DataSet();

            //DataSet dsFile = new DataSet();

            if (llstData[Definition.CONDITION_KEY_DATASET] != null)
            {
                DataSet dsLotSubstrateList = (DataSet)llstData[Definition.CONDITION_KEY_DATASET];

                if (DSUtil.CheckRowCount(dsLotSubstrateList))
                {
                    CommonUtility.SortDataSet(dsLotSubstrateList, "START_DTTS", SortType.asc);

                    LinkedList llstFile = new LinkedList();

                    bool hasSubstrateColumn = dsLotSubstrateList.Tables[0].Columns.Contains("SUBSTRATE_ID");

                    foreach (DataRow drLotSubstrate in dsLotSubstrateList.Tables[0].Rows)
                    {
                        llstFile.Clear();
                        //Phase3
                        //llstFile.Add(Definition.CONDITION_KEY_MODULE_RAWID, drLotSubstrate["EQP_RAWID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_MODULE_ID, drLotSubstrate["MODULE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_LOT_ID, drLotSubstrate["LOT_ID"].ToString());

                        if (hasSubstrateColumn)
                            llstFile.Add(Definition.CONDITION_KEY_SUBSTRATE_ID, CommonUtility.NVL(drLotSubstrate["SUBSTRATE_ID"]));

                        llstFile.Add(Definition.CONDITION_KEY_RECIPE_ID, drLotSubstrate["RECIPE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_START_DTTS, drLotSubstrate["START_DTTS"]);
                        llstFile.Add(Definition.CONDITION_KEY_END_DTTS, drLotSubstrate["END_DTTS"]);
                        if (dsLotSubstrateList.Tables[0].Columns.Contains("STATUS_CD"))
                        {
                            llstFile.Add(Definition.CONDITION_KEY_STATUS, drLotSubstrate["STATUS_CD"]);
                        }

                        #region for ws logging
                        if (llstData.Contains(Definition.CONDITION_PAGE_KEY))
                        {
                            llstFile.Add(Definition.CONDITION_PAGE_KEY, llstData[Definition.CONDITION_PAGE_KEY]);
                        }
                        if (llstData.Contains(Definition.CONDITION_ACTION))
                        {
                            llstFile.Add(Definition.CONDITION_ACTION, llstData[Definition.CONDITION_ACTION]);
                        }
                        if (llstData.Contains(Definition.CONDITION_KEY_USER_ID))
                        {
                            llstFile.Add(Definition.CONDITION_KEY_USER_ID, llstData[Definition.CONDITION_KEY_USER_ID]);
                        }
                        if (llstData.Contains(Definition.CONDITION_WEB_METHOD_NAME))
                        {
                            llstFile.Add(Definition.CONDITION_WEB_METHOD_NAME, llstData[Definition.CONDITION_WEB_METHOD_NAME]);
                        }
                        #endregion

                        //dsFile = _ws.GetTraceTrxFileData(llstFile.GetSerialData());
                        //DataSet dsFile = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstFile.GetSerialData());
                        DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstFile.GetSerialData());

                        if (DSUtil.CheckRowCount(dsFile))
                        {
                            DataSet dsTrace = GetTraceInfo(dsFile);
                            //DataSet dsTrace = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceInfo", dsFile);
                            dsTraceInfo.Merge(dsTrace);

                            dsTrace.Dispose();
                            dsTrace = null;
                        }

                        dsFile.Dispose();
                        dsFile = null;
                    }
                }
            }
            else
            {
                //dsFile = _ws.GetTraceTrxFileData(llstData.GetSerialData());
                //DataSet dsFile = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstData.GetSerialData());
                DataSet dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstData.GetSerialData());

                if (DSUtil.CheckRowCount(dsFile))
                {
                    dsTraceInfo = GetTraceInfo(dsFile);
                    //dsTraceInfo = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceInfo", dsFile);

                }

                dsFile.Dispose();
                dsFile = null;
            }

            // FDC-2517 : Duplicated Parameter Issue
            // Parameter 중복을 제거하기 위해 Distinct = true 로 테이블을 재구성하여 리턴하도록 한다.
            //=======================================================================
            DataSet dsReturn = new DataSet();

            foreach (DataTable dtTraceInfo in dsTraceInfo.Tables)
            {
                string[] sColumns = new string[dtTraceInfo.Columns.Count];

                for(int i = 0; i < dtTraceInfo.Columns.Count; i++)
                {
                    sColumns[i] = dtTraceInfo.Columns[i].ColumnName;
                }

                DataTable dtDistinct = dtTraceInfo.DefaultView.ToTable(true, sColumns);

                dsReturn.Merge(dtDistinct);
            }

            CommonUtility.SortDataSet(dsReturn, Definition.BLOB_FIELD_NAME_PARAM_NAME, SortType.asc);
            //=======================================================================

            //CommonUtility.SortDataSet(dsTraceInfo, Definition.BLOB_FIELD_NAME_PARAM_NAME, SortType.asc);
            //CommonUtility.SortDataSet(dsTraceInfo, Definition.BLOB_FIELD_NAME_SLOT, SortType.asc);
            //CommonUtility.SortDataSet(dsTraceInfo, Definition.BLOB_FIELD_NAME_STEP, SortType.asc);

            return dsReturn;
        }




        public DataSet GetContextInfo(DataSet dsFile)
        {
            DataSet dsTraceInfo = GetTraceInfo(dsFile);
            //DataSet dsTraceInfo = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceInfo", dsFile);
            
            CommonUtility.SortDataSet(dsTraceInfo, Definition.BLOB_FIELD_NAME_PARAM_NAME, SortType.asc);
            
            return dsTraceInfo; 
        }




        private void Decompress(Stream source, Stream destination)
        {
            using (GZipStream input = new GZipStream(source, CompressionMode.Decompress))
            {
                Pump(input, destination);
            }
        }

        private void Pump(Stream input, Stream output)
        {
            byte[] buffers = new byte[8192];
            int n = 0;

            while ((n = input.Read(buffers, 0, buffers.Length)) != 0)
            {
                output.Write(buffers, 0, n);
            }

            output.Position = 0;
        }

        private StreamReader ConvertBLOBToStreamReader(object objData)
        {
            StreamReader srReturn = null;

            byte[] buffers = (byte[])objData;

            using (MemoryStream msSource = new MemoryStream(buffers))
            {
                MemoryStream msDestination = new MemoryStream();

                Decompress(msSource, msDestination);


                srReturn = new StreamReader(msDestination, Encoding.Default);
            }

            return srReturn;
        }


        public DataSet GetTraceInfo(DataSet dsFile)
        {
            DataSet dsTraceInfo = new DataSet();

            DataTable dtParamter = new DataTable(Definition.BLOB_FIELD_NAME_PARAM_INFO);
            //dtParamter.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_RAWID);
            dtParamter.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_NAME);
            dtParamter.Columns.Add(Definition.BLOB_FIELD_NAME_PARAM_ALIAS);
            dtParamter.Columns.Add(Definition.BLOB_FIELD_NAME_DATA_TYPE_CD);
            dtParamter.Columns.Add(Definition.BLOB_FIELD_NAME_UNIT);
            //dtParamter.Columns.Add ( "SPEC_YN" );  // P3-1396 2번 사항 2010.6.15 by Andrew Ko

            DataTable dtSubstrate = new DataTable(Definition.BLOB_FIELD_NAME_SUBSTRATE_INFO);
            dtSubstrate.Columns.Add(Definition.BLOB_FIELD_NAME_SLOT);
            dtSubstrate.Columns.Add(Definition.BLOB_FIELD_NAME_SUBSTRATEID);

            DataTable dtStep = new DataTable(Definition.BLOB_FIELD_NAME_STEP_INFO);
            dtStep.Columns.Add(Definition.BLOB_FIELD_NAME_STEP);
            dtStep.Columns.Add(Definition.BLOB_FIELD_NAME_STEPNAME);

            dsTraceInfo.Tables.Add(dtParamter);
            dsTraceInfo.Tables.Add(dtSubstrate);
            dsTraceInfo.Tables.Add(dtStep);

            try
            {
                if (DSUtil.CheckRowCount(dsFile))
                {
                    BISTel.PeakPerformance.Client.CommonUtil.GZip gZip = new BISTel.PeakPerformance.Client.CommonUtil.GZip();

                    string module_id = string.Empty;
                    string module_alias = string.Empty;

                    DataView view = new DataView(dsFile.Tables[0]);
                    DataSet dsDisplayParams = getDisplayParams(view.ToTable(true, Definition.BLOB_FIELD_NAME_MODULE_ID));

                    foreach (DataRow drFile in dsFile.Tables[0].Rows)
                    {
                        module_id = drFile[Definition.BLOB_FIELD_NAME_MODULE_ID].ToString();
                        module_alias = drFile[Definition.BLOB_FIELD_NAME_MODULE_ALIAS].ToString();

                        StreamReader srTrace = CommonUtility.ConvertBLOBToStreamReader(drFile["FILE_DATA"]);

                        if (srTrace != null)
                        {
                            ParseHeader(srTrace);

                            ParseContextLineInfo(srTrace);

                            if (_paramAlias != null && _paramAlias.Length > 0)
                            {
                                string paramName = string.Empty;
                                string paramAlias = string.Empty;
                                string dataTypeCD = string.Empty;
                                string unit = string.Empty;

                                for (int i = 0; i < _paramAlias.Length; i++)
                                {
                                    if (_paramNames != null) paramName = CommonUtility.NVL(_paramNames[i]);
                                    if (_paramAlias != null) paramAlias = CommonUtility.NVL(_paramAlias[i]);
                                    if (_dataTypeCD != null) dataTypeCD = CommonUtility.NVL(_dataTypeCD[i]);
                                    if (_units != null) unit = CommonUtility.NVL(_units[i]);

                                    if (dsDisplayParams != null && dsDisplayParams.Tables.Count > 0 && dsDisplayParams.Tables.Contains(module_id))
                                    {
                                        DataRow[] param = dsDisplayParams.Tables[module_id].Select(
                                            Definition.BLOB_FIELD_NAME_PARAM_NAME + "='" + paramName.Replace("'", "''") + "' AND " +
                                            Definition.BLOB_FIELD_NAME_PARAM_ALIAS + "='" + paramAlias.Replace("'", "''") + "'");

                                        if (param != null && param.Length > 0 && param[0]["DISPLAY_YN"].ToString().Equals("N"))
                                        {
                                            continue;
                                        }
                                    }

                                    if (_tmpParamAlias.Contains(paramAlias))
                                    {
                                        continue;
                                    }

                                    DataRow drNewParam = dtParamter.NewRow();

                                    drNewParam[Definition.BLOB_FIELD_NAME_PARAM_NAME] = paramName;
                                    drNewParam[Definition.BLOB_FIELD_NAME_PARAM_ALIAS] = paramAlias;
                                    drNewParam[Definition.BLOB_FIELD_NAME_DATA_TYPE_CD] = dataTypeCD;
                                    drNewParam[Definition.BLOB_FIELD_NAME_UNIT] = unit;

                                    dtParamter.Rows.Add(drNewParam);
                                    _tmpParamAlias.Add(paramAlias);
                                }
                            }

                            //Step
                            if (_step != null && _step.Length > 0)
                            {
                                DataRow[] drExitStep = null;

                                string step = string.Empty;
                                string stepName = string.Empty;

                                for (int i = 1; i < _step.Length; i++)
                                {
                                    if (_step != null) step = CommonUtility.NVL(_step[i]);
                                    if (_stepName != null) stepName = CommonUtility.NVL(_stepName[i]);

                                    drExitStep = dtStep.Select(string.Format("{0} = '{1}' AND {2} = '{3}'", Definition.BLOB_FIELD_NAME_STEP, step,
                                                                                                            Definition.BLOB_FIELD_NAME_STEPNAME, stepName));

                                    if (drExitStep != null && drExitStep.Length > 0)
                                        continue;

                                    DataRow drNewStep = dtStep.NewRow();

                                    drNewStep[Definition.BLOB_FIELD_NAME_STEP] = step;
                                    drNewStep[Definition.BLOB_FIELD_NAME_STEPNAME] = stepName;

                                    dtStep.Rows.Add(drNewStep);
                                }
                            }

                            //Substrate
                            if (_substrateID != null && _substrateID.Length > 0)
                            {
                                DataRow[] drExitSubstrate = null;

                                string slot = string.Empty;
                                string substrate = string.Empty;

                                for (int i = 1; i < _substrateID.Length; i++)
                                {
                                    if (_slot != null) slot = CommonUtility.NVL(_slot[i]);
                                    if (_substrateID != null) substrate = CommonUtility.NVL(_substrateID[i]);

                                    if (substrate.Equals("N/A"))
                                        continue;

                                    drExitSubstrate = dtSubstrate.Select(string.Format("{0} = '{1}' AND {2} = '{3}'", Definition.BLOB_FIELD_NAME_SLOT, slot,
                                                                                                                      Definition.BLOB_FIELD_NAME_SUBSTRATEID, substrate));

                                    if (drExitSubstrate != null && drExitSubstrate.Length > 0)
                                        continue;

                                    DataRow drNewSubstrate = dtSubstrate.NewRow();

                                    drNewSubstrate[Definition.BLOB_FIELD_NAME_SLOT] = slot;
                                    drNewSubstrate[Definition.BLOB_FIELD_NAME_SUBSTRATEID] = substrate;

                                    dtSubstrate.Rows.Add(drNewSubstrate);
                                }
                            }


                            //Resource Clear
                            _listRawid.Clear();
                            _listSlotID.Clear();
                            _defaultTable = null;

                            _lineInfos = null;
                            _svidInfos = null;
                            _paramInfos = null;
                            _paramNames = null;
                            _paramAlias = null;
                            _dataTypeCD = null;
                            _mspcInfos = null;
                            _units = null;
                            _specYNs = new SortedList();

                            _step = null;
                            _stepName = null;
                            _slot = null;
                            _substrateID = null;                            
                        }                        
                    }

                    _tmpParamAlias.Clear();
                }
                //GC.Collect();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsTraceInfo;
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
                        modules.Add(dr[Definition.BLOB_FIELD_NAME_MODULE_ID].ToString());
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
            catch(Exception e)
            {
                MSGHandler.DisplayMessage(MSGType.Error, e.Message + "\n" + "Failed to load data.");
                return null;
            }

            return dsDummy;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sr"></param>
        private void ParseContextLineInfo(StreamReader sr)
        {
            string line = string.Empty;

            string[] tempLine = null;

            for (int i = 0; i < _lineInfos.Length && sr.Peek() > -1; /*i++*/) // 2011.09.06 Dylan
            {
                line = sr.ReadLine();

                tempLine = line.Split('\t');

                if (tempLine == null || tempLine.Length < 2)
                    continue;

                if (tempLine[0].Equals(Definition.BLOB_FIELD_NAME_SUBSTRATEID))
                {
                    _substrateID = tempLine;
                }
                if (tempLine[0].Equals(Definition.BLOB_FIELD_NAME_SLOT))
                {
                    _slot = tempLine;
                }
                if (tempLine[0].Equals(Definition.BLOB_FIELD_NAME_STEP))
                {
                    _step = tempLine;
                }
                if (tempLine[0].Equals(Definition.BLOB_FIELD_NAME_STEPNAME))
                {
                    _stepName = tempLine;
                }

                // 2011.09.06 Dylan 모든 line_info 정보를 검사하기 위함
                if (tempLine[0].Contains(_lineInfos[i])) i++;
            }
        }


        // Spec 유무를 해당 Para 의 정보에 "^"로 조회하여 sortedlist 에 저장. 2010.06.15 by Andrew Ko
        private void ParseExitSpec(StreamReader sr)
        {
            string line = string.Empty;

            for (int i = 0; i < _paramAlias.Length && sr.Peek() > -1; i++)
            {
                line = sr.ReadLine();

                if (line.Contains("^"))
                {
                    _specYNs.Add(_paramAlias[i], "true");
                }
                else
                {
                    _specYNs.Add(_paramAlias[i], "false");
                }
            }
        }

        #endregion






        public DataSet GetTraceDataSetAsBLOB(LinkedList llstData)
        {
            //if (_ws == null) _ws = new WebServiceController<eFDCWebService>().Create();

            /**
             * [R]equre, [O]ption
             * 
             * #1.CONTEXT 정보로 BLOB를 가져올 시
             * [ ] CONDITION_KEY_EQP_ID
             * [R] CONDITION_KEY_MODULE_ID
             * [R] CONDITION_KEY_LOT_ID             //LOT 단위 조회
             * [O] CONDITION_KEY_LOT_ID_LIST        //LOT LIST 조회
             * [O] CONDITION_KEY_SLOT               //SLOT 단위 조희
             * [O] CONDITION_KEY_SUBSTRATE_ID       //SUBSTRATE 단위 조회
             * [ ] CONDITION_KEY_PRODUCT_ID
             * [R] CONDITION_KEY_RECIPE_ID
             * [O] CONDITION_KEY_START_DTTS
             * [O] CONDITION_KEY_END_DTTS
             * [O] CONDITION_KEY_EVENT_DTTS
             * 
             * #2.LOT_SUBSTRATE DataSet으로 가져올 시 (DB Column 정보와 일치하여야함)
             * [R] CONDITION_KEY_DATASET
             * 
             * #3.RAWID로 BLOB DATA를 가져올 시
             * [R] CONDITION_KEY_RAWID OR CONDITION_KEY_PARAM_RAWID_LIST
             * 
             * ## 공통 옵션
             * [O] CONDITION_KEY_TRACE_PARSE_TYPE
             * [ ] CONDITION_KEY_PARAM_NAME OR CONDITION_KEY_PARAM_NAME_LIST
             * [O] CONDITION_KEY_PARAM_ALIAS OR CONDITION_KEY_PARAM_ALIAS_LIST
             * [O] CONDITION_KEY_STEP_ID
             * */

            DataSet dsFile = new DataSet();

            if (llstData[Definition.CONDITION_KEY_DATASET] != null)
            {
                DataSet dsLotSubstrateList = (DataSet)llstData[Definition.CONDITION_KEY_DATASET];

                if (DSUtil.CheckRowCount(dsLotSubstrateList))
                {
                    CommonUtility.SortDataSet(dsLotSubstrateList, "START_DTTS", SortType.asc);

                    LinkedList llstFile = new LinkedList();

                    bool hasSubstrateColumn = dsLotSubstrateList.Tables[0].Columns.Contains("SUBSTRATE_ID");

                    foreach (DataRow drLotSubstrate in dsLotSubstrateList.Tables[0].Rows)
                    {
                        llstFile.Clear();
                        //llstFile.Add(Definition.CONDITION_KEY_MODULE_RAWID, drLotSubstrate["EQP_RAWID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_MODULE_ID, drLotSubstrate["MODULE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_LOT_ID, drLotSubstrate["LOT_ID"].ToString());

                        if (hasSubstrateColumn)
                            llstFile.Add(Definition.CONDITION_KEY_SUBSTRATE_ID, CommonUtility.NVL(drLotSubstrate["SUBSTRATE_ID"]));

                        llstFile.Add(Definition.CONDITION_KEY_RECIPE_ID, drLotSubstrate["RECIPE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_START_DTTS, drLotSubstrate["START_DTTS"]);
                        llstFile.Add(Definition.CONDITION_KEY_END_DTTS, drLotSubstrate["END_DTTS"]);

                        //dsFile = _ws.GetTraceTrxFileData(llstFile.GetSerialData());
                        //DataSet ds = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstFile.GetSerialData());
                        DataSet ds = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstFile.GetSerialData());

                        dsFile.Merge(ds);

                        ds.Dispose();
                        ds = null;
                    }
                }
            }
            else
            {
                //dsFile = _ws.GetTraceTrxFileData(llstData.GetSerialData());
                //dsFile = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstData.GetSerialData());
                dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstData.GetSerialData());
            }

            return dsFile;
        }

        public string[] GetParamAliasFromBLOBHeader(StreamReader sr)
        {
            string line = string.Empty;

            while (sr.Peek() > -1)
            {
                line = sr.ReadLine();

                if (line.IndexOf(Definition.BLOB_FIELD_NAME_HEADER_CLOSING) > -1)
                {
                    return null;
                }

                if (line.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_INFO) > -1)
                {
                    return ParseHeader(line);
                }
            }

            return null;
        }

        public DataSet GetTraceDataSetFromBLOB(LinkedList llstData, DataSet dsFile, ArrayList parameters)
        {
            _useAlarmTraceDataView = true;
            _selectedParameterFromAlarmTraceDataView = parameters;

            return GetTraceDataSet(llstData, dsFile);
        }


        #region : Get Param Value Logic

        

        /// <summary>
        /// 전체 Parameter의 Value만 가져온다. (Time/LotID/SubstrateID/Slot/Recipe/Param Value)
        /// </summary>
        /// <param name="llstData"></param>
        /// <returns></returns>
        public DataTable GetTraceValue(LinkedList llstData)
        {
            
            DataSet dsFile = new DataSet();

            _AddContextTypeList = (List<string>)llstData[Definition.ADD_CONTEXT_TYPE];//FDC-5325

            if (llstData[Definition.CONDITION_KEY_DATASET] != null)
            {
                DataSet dsLotSubstrateList = (DataSet)llstData[Definition.CONDITION_KEY_DATASET];

                if (DSUtil.CheckRowCount(dsLotSubstrateList))
                {
                    CommonUtility.SortDataSet(dsLotSubstrateList, "START_DTTS", SortType.asc);

                    LinkedList llstFile = new LinkedList();

                    bool hasSubstrateColumn = dsLotSubstrateList.Tables[0].Columns.Contains("SUBSTRATE_ID");

                    foreach (DataRow drLotSubstrate in dsLotSubstrateList.Tables[0].Rows)
                    {
                        llstFile.Clear();
                        //llstFile.Add(Definition.CONDITION_KEY_MODULE_RAWID, drLotSubstrate["EQP_RAWID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_MODULE_ID, drLotSubstrate["MODULE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_LOT_ID, drLotSubstrate["LOT_ID"].ToString());

                        if (hasSubstrateColumn)
                            llstFile.Add(Definition.CONDITION_KEY_SUBSTRATE_ID, CommonUtility.NVL(drLotSubstrate["SUBSTRATE_ID"]));

                        llstFile.Add(Definition.CONDITION_KEY_RECIPE_ID, drLotSubstrate["RECIPE_ID"].ToString());
                        llstFile.Add(Definition.CONDITION_KEY_START_DTTS, drLotSubstrate["START_DTTS"]);
                        llstFile.Add(Definition.CONDITION_KEY_END_DTTS, drLotSubstrate["END_DTTS"]);
                        //2010.03.26 by Zoe : [P3-1724] STATUS_CD도 조건에 포함시킴. 
                        llstFile.Add(Definition.CONDITION_KEY_STATUS, drLotSubstrate["STATUS_CD"]);

                        if (_AddContextTypeList != null && _AddContextTypeList.Count > 0)//FDC-5325
                        {
                            foreach (string item in _AddContextTypeList)
                            {
                                llstFile.Add(item, drLotSubstrate[item]);
                            }
                        }

                        #region for ws logging
                        if (llstData.Contains(Definition.CONDITION_PAGE_KEY))
                        {
                            llstFile.Add(Definition.CONDITION_PAGE_KEY, llstData[Definition.CONDITION_PAGE_KEY]);
                        }
                        if (llstData.Contains(Definition.CONDITION_ACTION))
                        {
                            llstFile.Add(Definition.CONDITION_ACTION, llstData[Definition.CONDITION_ACTION]);
                        }
                        if (llstData.Contains(Definition.CONDITION_KEY_USER_ID))
                        {
                            llstFile.Add(Definition.CONDITION_KEY_USER_ID, llstData[Definition.CONDITION_KEY_USER_ID]);
                        }
                        if (llstData.Contains(Definition.CONDITION_WEB_METHOD_NAME))
                        {
                            llstFile.Add(Definition.CONDITION_WEB_METHOD_NAME, llstData[Definition.CONDITION_WEB_METHOD_NAME]);
                        }
                        #endregion

                        //byte[] btdata = llstFile.GetSerialData();
                        //dsFile = _ws.GetTraceTrxFileData(btdata);
                        //dsFile = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstFile.GetSerialData());
                        dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstFile.GetSerialData());

                        if (DSUtil.CheckRowCount(dsFile))
                        {
                            GetTraceDataValue(llstData, dsFile);
                            //BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceDataValue", llstData, dsFile);
                        }
                    }
                }
            }
            else
            {
                //dsFile = _ws.GetTraceTrxFileData(llstData.GetSerialData());
                //dsFile = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstData.GetSerialData());
                dsFile = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstData.GetSerialData());

                if (DSUtil.CheckRowCount(dsFile))
                {
                    GetTraceDataValue(llstData, dsFile);
                    //BISTel.eFDC.FacadeCallWS.Async.FuncCall(this, "GetTraceDataValue", llstData, dsFile);
                }
            }

            return _defaultTable;
        }


        public void GetTraceDataValue(LinkedList llstData, DataSet dsFile)
        {
            try
            {
                if (DSUtil.CheckRowCount(dsFile))
                {
                    LineInfoItem.InitializeValue();

                    if(_AddContextTypeList != null)
                        _AddContextTypeListValue = new Dictionary<string, string>();

                    foreach (DataRow drFile in dsFile.Tables[0].Rows)
                    {
                        StreamReader srTrace = CommonUtility.ConvertBLOBToStreamReader(drFile["FILE_DATA"]);
                        
                        //FDC-3694, kblee, EQP_ID, ChamberID(DB 내부에서는 Module Alias) 값 얻기
                        _sEqpID = drFile[Definition.CONDITION_KEY_EQP_ID].ToString();
                        _sChamberID = drFile[Definition.CONDITION_KEY_MODULE_ALIAS].ToString();
                        //FDC-5325
                        if (_AddContextTypeList != null && _AddContextTypeList.Count > 0)
                        {
                            foreach (string item in _AddContextTypeList)
                            {                                
                                string contextValue = drFile[item].ToString();
                                
                                _AddContextTypeListValue.Add(item, contextValue);
                            }
                        }


                        if (srTrace != null)
                        {
                            ParseValue(srTrace);
                        }

                        if (_AddContextTypeListValue != null)
                            _AddContextTypeListValue.Clear();
                    }

                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        public DataTable GetTraceDataValueParam(DataSet dsFile)
        {
            try
            {

                if (DSUtil.CheckRowCount(dsFile))
                {
                    LineInfoItem.InitializeValue();

                    foreach (DataRow drFile in dsFile.Tables[0].Rows)
                    {
                        StreamReader srTrace = CommonUtility.ConvertBLOBToStreamReader(drFile["FILE_DATA"]);

                        //FDC-3694, kblee, EQP_ID, ChamberID(DB 내부에서는 Module Alias) 값 얻기
                        _sEqpID = drFile[Definition.CONDITION_KEY_EQP_ID].ToString();
                        _sChamberID = drFile[Definition.CONDITION_KEY_MODULE_ALIAS].ToString();

                        if (srTrace != null)
                        {
                            ParseValue(srTrace);
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            return _defaultTable;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="parseType"></param>
        private void MakeDefaultValueDataTable()
        {
            _defaultTable = new DataTable();

            if (_lineInfos.Length > 0)
            {
                foreach (string item in _lineInfos)
                {
                    if (item.Equals(Definition.BLOB_FIELD_NAME_TIME))
                    {
                        _defaultTable.Columns.Add(item);
                        _defaultTable.Columns[Definition.BLOB_FIELD_NAME_TIME].DataType = typeof(DateTime);

                        if (!_defaultTable.Columns.Contains(Definition.TCOL_SLOT_TIME))
                        {
                            _defaultTable.Columns.Add(Definition.TCOL_SLOT_TIME);
                            _nNewContextCount++;
                        }
                        if (!_defaultTable.Columns.Contains(Definition.TCOL_STEP_TIME))
                        {
                            _defaultTable.Columns.Add(Definition.TCOL_STEP_TIME);
                            _nNewContextCount++;
                        }
                    }
                    // RSD 컬럼을 NAME 으로 변경
                    else if (item.ToUpper().Contains("RSD_") && _llstRSDCol[item.ToUpper()] != null)
                    {
                        _defaultTable.Columns.Add(_llstRSDCol[item.ToUpper()].ToString());
                    }
                    else
                    {   // 2011.09.05 Dylan : CONTEXT 추가
                        string column = null;
                        if(_isExportRawdata) column = item;
                        else column = "CONTEXT_" + item;
                        
                        _defaultTable.Columns.Add(column);
                    }
                }

                

                
            }
        }


        private void ParseValue(StreamReader sr)
        {
            ParseHeader(sr);

            // _defaultTable 의 DefaultValueData를 만들때는 null 일때만. 2010.5.24 by Andrew 
            if (_defaultTable == null)
            {
                MakeDefaultValueDataTable();

                if (!_defaultTable.Columns.Contains(Definition.TCOL_EQPID))
                {
                    _defaultTable.Columns.Add(Definition.TCOL_EQPID);
                }
                if (!_defaultTable.Columns.Contains(Definition.TCOL_CHAMBERID))
                {
                    _defaultTable.Columns.Add(Definition.TCOL_CHAMBERID);
                }
                if (_AddContextTypeList != null && _AddContextTypeList.Count > 0)
                {
                    foreach (string item in _AddContextTypeList)
                    {
                        _defaultTable.Columns.Add("CONTEXT_"+item);
                        _nNewContextCount++;
                    }
                }

            }

            bool[] matchRowInfo;
            UserGroupOptionData[] filterOptionRowInfo;

            ParseLineInfo(sr, out matchRowInfo, out filterOptionRowInfo, false);

            ParseParamValue(sr, count, matchRowInfo, filterOptionRowInfo);

            count = _defaultTable.Rows.Count;

            //Resource Clear
            _listRawid.Clear();
            _listParamName.Clear();
            _listParamAlias.Clear();

            _listSlotID.Clear();
            //_defaultTable = null;

            _lineInfos = null;
            _svidInfos = null;
            _paramInfos = null;
            _paramNames = null;
            _paramAlias = null;
            _dataTypeCD = null;
            _mspcInfos = null;
            
        }

        private void ParseParamValue(StreamReader sr, int start, bool[] matchRowInfo, UserGroupOptionData[] filterOptionRowInfo)
        {
            try
            {
                string line = string.Empty;
                string[] values = null;
                string[] saValue = null;
                //bool isTypeString = false;

                for (int i = 0; i < _paramAlias.Length && sr.Peek() > -1; i++)
                {
                    line = sr.ReadLine();

                    //Parameter Column을 추가한다.
                    if (_paramAlias[i].Length <= 0) continue;

                    // 컬럼 추가
                    if (!_defaultTable.Columns.Contains(_paramAlias[i]))
                    {
                        _defaultTable.Columns.Add(_paramAlias[i], typeof(string));
                    }


                    values = line.Split('\t');
                    if (values.Length > 1)
                    {
                        int iParamColIdx = _defaultTable.Columns.IndexOf(_paramAlias[i]);

                        int rowIndex = start;
                        for (int valueIndex = 1; valueIndex < values.Length; valueIndex++)
                        {
                            if (_dataRestrictionFilter.IsDataRestiction &&
                                (!matchRowInfo[valueIndex - 1] && _dataRestrictionFilter.IsDisappearNotAllowedData))
                            {
                                continue;
                            }

                            if (_dataRestrictionFilter.IsDataRestiction &&
                                (!matchRowInfo[valueIndex - 1] && !_dataRestrictionFilter.IsDisappearNotAllowedData))
                            {
                                _defaultTable.Rows[rowIndex][iParamColIdx] = double.NaN.ToString();
                            }
                            else
                            {
                                saValue = values[valueIndex].Split('@');
                                if ("_".Equals(saValue[0]))
                                {
                                    saValue[0] = "-";
                                }
                                _defaultTable.Rows[rowIndex][iParamColIdx] = saValue[0];
                            }

                            rowIndex++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            _useAlarmTraceDataView = false;
            _selectedParameterFromAlarmTraceDataView = null;
        }

        private void ParseLineInfo(StreamReader sr, out bool[] matchRowInfo, out UserGroupOptionData[] filterOptionRowInfo, bool isRawData)
        {
            matchRowInfo = null;
            filterOptionRowInfo = null;

            string line = string.Empty;

            string[][] lineInfoDatas = new string[_lineInfos.Length][];

            int lineIndex = 0;
            while (lineIndex < _lineInfos.Length && sr.Peek() > -1)
            {
                line = sr.ReadLine();

                if (line.IndexOf(_lineInfos[lineIndex]) > -1)
                {
                    lineInfoDatas[lineIndex] = line.Split('\t');
                    lineIndex++;
                }
            }

            if (lineInfoDatas.Length < 1)
            {
                return;
            }

            if (lineInfoDatas[0].Length > 0)
            {
                matchRowInfo = new bool[lineInfoDatas[0].Length - 1];
                filterOptionRowInfo = new UserGroupOptionData[matchRowInfo.Length];

                //FDC-3694, kblee, View Additional Time Info Data 기능을 위한 변수 추가

                DataRow dr = null;

                for (int row = 1; row < lineInfoDatas[0].Length; row++)
                {
                    bool isMatch = true;

                    dr = _defaultTable.NewRow();

                    Dictionary<string, string> compareValue = new Dictionary<string, string>();

                    for (int col = 0; col < lineInfoDatas.Length; col++)
                    {
                        string colName = lineInfoDatas[col][0].ToString();

                        if (colName.Equals(Definition.BLOB_FIELD_NAME_TIME))
                        {
                            dr[colName] = EESUtil.ConvertStringToDateTime(lineInfoDatas[col][row]);
                        }
                        else
                        {
                            if (_dataRestrictionFilter.IsDataRestiction)
                            {
                                string contextCode = colName.ToUpper();
                                if (_contextBlobHeaderMapping.ContainsKey(colName))
                                {
                                    contextCode = _contextBlobHeaderMapping[colName];
                                }

                                string value = lineInfoDatas[col][row].ToString();

                                compareValue.Add(contextCode, value);
                            }

                            if (colName.ToUpper().StartsWith("RSD_") && _llstRSDCol[colName.ToUpper()] != null)
                            {
                                colName = _llstRSDCol[colName.ToUpper()].ToString();
                            }
                            else
                            {
                                colName = (_isExportRawdata ? string.Empty : "CONTEXT_") + lineInfoDatas[col][0].ToString();
                            }
                            
                            dr[colName] = lineInfoDatas[col][row];
                        }
                    }

                    isMatch = _dataRestrictionFilter.IsMatch(compareValue);

                    filterOptionRowInfo[row - 1] = new UserGroupOptionData();
                    if (isMatch)
                    {
                        filterOptionRowInfo[row - 1].IsDisplaySpec = _dataRestrictionFilter.CurrentOption.IsDisplaySpec;
                    }

                    matchRowInfo[row - 1] = isMatch;

                    //FDC-3694, kblee, View Summary Data 기능을 위한 code 추가
                    if (!isRawData)
                    {
                        if (_defaultTable.Columns.Contains(Definition.TCOL_EQPID))
                        {
                            dr[Definition.TCOL_EQPID] = _sEqpID;
                        }
                        if (_defaultTable.Columns.Contains(Definition.TCOL_CHAMBERID))
                        {
                            dr[Definition.TCOL_CHAMBERID] = _sChamberID;
                        }                       
                    }

                    if (_AddContextTypeListValue != null && _AddContextTypeListValue.Count > 0)
                    {
                        foreach (string item in _AddContextTypeListValue.Keys)
                        {
                            if (_defaultTable.Columns.Contains("CONTEXT_"+item))
                            {
                                dr["CONTEXT_"+item] = _AddContextTypeListValue[item];
                            }
                        }
                    }

                    SlotAndStepTimeLineInfo(ref dr, isRawData);

                    if (isMatch || !_dataRestrictionFilter.IsDisappearNotAllowedData)
                    {
                        _defaultTable.Rows.Add(dr);
                    }
                }
            }
        }

        public void SlotAndStepTimeLineInfo(ref DataRow dr, bool isRawData)
        {
            string sPreContext = isRawData ? "":"CONTEXT_";

            string tmpSlot = LineInfoItem.PrevSlot;
            string tmpRecipe = LineInfoItem.PrevRecipe;

            if (LineInfoItem.isNotFirstRow)
            {
                DateTime dateTimeCurrentRow = (DateTime)dr[Definition.TCOL_TIME];
                string sCurrentSlot = dr[sPreContext + Definition.TCOL_SUBSTRATEID].ToString(); //Slot의 경우 SubstrateID 기준으로 한다.
                string sCurrentStep = dr[sPreContext + Definition.TCOL_STEP].ToString();
                string sCurrentRecipe = dr[sPreContext + Definition.TCOL_RECIPE].ToString();

                if (sCurrentSlot == tmpSlot)
                {
                    if (sCurrentRecipe == tmpRecipe)
                    {
                        TimeSpan tsSlot = dateTimeCurrentRow.Subtract(LineInfoItem.PrevSlotTime);

                        if (tsSlot.TotalSeconds < 0)
                        {
                            dr[Definition.TCOL_SLOT_TIME] = 0.0;

                            LineInfoItem.PrevSlotTime = dateTimeCurrentRow;
                            LineInfoItem.PrevSlot = sCurrentSlot;
                            LineInfoItem.PrevRecipe = sCurrentRecipe;
                        }
                        else
                        {
                            dr[Definition.TCOL_SLOT_TIME] = tsSlot.TotalSeconds;
                        }
                    }
                    else
                    {
                        dr[Definition.TCOL_SLOT_TIME] = 0.0;

                        LineInfoItem.PrevSlotTime = dateTimeCurrentRow;
                        LineInfoItem.PrevSlot = sCurrentSlot;
                        LineInfoItem.PrevRecipe = sCurrentRecipe;
                    }
                }
                else
                {
                    dr[Definition.TCOL_SLOT_TIME] = 0.0;

                    LineInfoItem.PrevSlotTime = dateTimeCurrentRow;
                    LineInfoItem.PrevSlot = sCurrentSlot;
                    LineInfoItem.PrevRecipe = sCurrentRecipe;
                }

                if (sCurrentSlot == tmpSlot && sCurrentStep == LineInfoItem.PrevStep)
                {

                    if (sCurrentRecipe == tmpRecipe)
                    {
                        TimeSpan tsStep = dateTimeCurrentRow.Subtract(LineInfoItem.PrevStepTime);

                        if (tsStep.TotalSeconds < 0)
                        {
                            dr[Definition.TCOL_STEP_TIME] = 0.0;

                            LineInfoItem.PrevStepTime = dateTimeCurrentRow;
                            LineInfoItem.PrevStep = sCurrentStep;
                            LineInfoItem.PrevRecipe = sCurrentRecipe;
                        }
                        else
                        {
                            dr[Definition.TCOL_STEP_TIME] = tsStep.TotalSeconds;
                        }
                    }
                    else
                    {
                        dr[Definition.TCOL_STEP_TIME] = 0.0;

                        LineInfoItem.PrevStepTime = dateTimeCurrentRow;
                        LineInfoItem.PrevStep = sCurrentStep;
                        LineInfoItem.PrevRecipe = sCurrentRecipe;
                    }
                }
                else
                {
                    dr[Definition.TCOL_STEP_TIME] = 0.0;

                    LineInfoItem.PrevStepTime = dateTimeCurrentRow;
                    LineInfoItem.PrevStep = sCurrentStep;
                }
            }
            else
            {
                dr[Definition.TCOL_SLOT_TIME] = 0.0;
                dr[Definition.TCOL_STEP_TIME] = 0.0;

                LineInfoItem.PrevSlotTime = (DateTime)dr[Definition.TCOL_TIME];
                LineInfoItem.PrevStepTime = (DateTime)dr[Definition.TCOL_TIME];
                LineInfoItem.PrevSlot = dr[sPreContext + Definition.TCOL_SUBSTRATEID].ToString();
                LineInfoItem.PrevStep = dr[sPreContext + Definition.TCOL_STEP].ToString();
                LineInfoItem.PrevRecipe = dr[sPreContext + Definition.TCOL_RECIPE].ToString();
                LineInfoItem.isNotFirstRow = true;
            }
        }

        #endregion

        //=======================================================================================
        #region Export Raw Data

        // 2011.08.24 Dylan
        // RSD 컬럼은 사용하는 것 (USE_YN = 'Y') 만 선택할 수 있도록 함
        // ExportRawData 추가하여 CONTEXT 추가 및 제거 선택
        public TraceTrxDataParse(bool isCheckRSDCol, bool isExportRawdata) : this(isCheckRSDCol, isExportRawdata, DataRestriction.GetInstance()) { }       
        public TraceTrxDataParse(bool isCheckRSDCol, bool isExportRawdata, DataRestriction filter)
        {
            _listRawid = new List<string>();
            _listParamName = new List<string>();
            _listParamAlias = new List<string>();
            _listSlotID = new List<string>();

            _isCheckRSDCol = isCheckRSDCol;
            _isExportRawdata = isExportRawdata;            

            _llstRSDCol = new LinkedList();
            DataSet dsResult = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetUsedRSDColumnList", isCheckRSDCol);

            for (int i = 0; i < dsResult.Tables[0].Rows.Count; i++)
            {
                string key = dsResult.Tables[0].Rows[i][0].ToString();
                string val = dsResult.Tables[0].Rows[i][1].ToString();
                _llstRSDCol.Add(key, val);
            }

            if (filter == null)
            {
                filter = DataRestriction.GetInstance();
            }

            _dataRestrictionFilter = filter;
            if (_dataRestrictionFilter.IsDataRestiction)
            {
                // Make BLOB Format
                // lotid, substrateid, slot, recipe, product, step, stepname, status
                _contextBlobHeaderMapping.Clear();
                _contextBlobHeaderMapping.Add(Definition.BLOB_FIELD_NAME_LOTID, Definition.CONTEXT_TYPE_LOT_ID);
                _contextBlobHeaderMapping.Add(Definition.BLOB_FIELD_NAME_SUBSTRATEID, Definition.CONTEXT_TYPE_SUBSTRATE_ID);
                _contextBlobHeaderMapping.Add(Definition.BLOB_FIELD_NAME_SLOT, Definition.CONTEXT_TYPE_CASSETTE_SLOT);
                _contextBlobHeaderMapping.Add(Definition.BLOB_FIELD_NAME_PRODUCT, Definition.CONTEXT_TYPE_PRODUCT_ID);
                _contextBlobHeaderMapping.Add(Definition.BLOB_FIELD_NAME_RECIPE, Definition.CONTEXT_TYPE_RECIPE_ID);
                _contextBlobHeaderMapping.Add(Definition.BLOB_FIELD_NAME_STEP, Definition.CONTEXT_TYPE_STEP_ID);
                //_contextBlobHeaderMapping.Add(Definition.BLOB_FIELD_NAME_STEPNAME, Definition.CONTEXT_TYPE_STEP_ID);
                _contextBlobHeaderMapping.Add(Definition.BLOB_FIELD_NAME_STATUS, Definition.CONTEXT_TYPE_STATUS_CD);
            }
        }


        // 2011.09.02 Dylan
        // RawData 를 뽑아올 때에는 line_info, param_info 만 가져오도록 하여 속도 향상
        private void ParseHeaderRawdata(StreamReader sr)
        {
            string line = string.Empty;

            // skip open tag of <header>
            while (sr.Peek() > -1)
            {
                line = sr.ReadLine();
                if (line.IndexOf(Definition.BLOB_FIELD_NAME_HEADER_OPENING) > -1)
                {
                    break;
                }
            }

            // string of header
            while (sr.Peek() > -1)
            {
                line = sr.ReadLine();
                if (line.IndexOf(Definition.BLOB_FIELD_NAME_HEADER_CLOSING) > -1)
                {
                    break;
                }
                if (line.IndexOf(Definition.BLOB_FIELD_NAME_LINE_INFO) > -1)
                {
                    _lineInfos = ParseHeader(line);                    
                    _nContextCount = _lineInfos.Length;
                }
                else if (line.IndexOf(Definition.BLOB_FIELD_NAME_PARAM_INFO) > -1)
                {
                    //_paramInfos = ParseHeader(line);
                    _paramAlias = ParseHeader(line);
                }
            }
        }

        // 2011.08.24 Dylan
        // LotList 에서 Rows 에 대한 BLOB 파일 정보 Table 을 가져옴
        public DataTable GetTraceFilesRawdata(LinkedList llstFile)
        {
            //if (_ws == null) _ws = new WebServiceController<eFDCWebService>().Create();
            //DataSet dsFiles = null;

            //byte[] btdata = llstFile.GetSerialData();
            //dsFiles = _ws.GetTraceTrxFileData(btdata);
            //DataSet dsFiles = BISTel.eFDC.FacadeCallWS.Sync.FDCWS.GetTraceTrxFileData(llstFile.GetSerialData());
            DataSet dsFiles = (DataSet)BISTel.eFDC.FacadeCallWS.Async.FDCWSCall("GetTraceTrxFileData", llstFile.GetSerialData());

            return dsFiles.Tables[0];
        }

        // 2011.08.24 Dylan
        // BLOB 데이터의 압축을 풀고 데이터를 추출
        public DataTable GetTraceDataValueRawdata(DataRow drFile, List<string> lParam)
        {
            StreamReader srTrace = null;
            string eqp_id = string.Empty;
            string module_id = string.Empty;
            string module_alias = string.Empty;

            try
            {
                // _defaultTable 을 사용하되, 매번 테이블을 비워주도록 함
                if (_defaultTable != null)
                {
                    _defaultTable.Clear();
                }

                BISTel.PeakPerformance.Client.CommonUtil.GZip gZip = new BISTel.PeakPerformance.Client.CommonUtil.GZip();

                eqp_id = drFile[Definition.BLOB_FIELD_NAME_EQP_ID].ToString();
                module_id = drFile[Definition.BLOB_FIELD_NAME_MODULE_ID].ToString();
                module_alias = drFile[Definition.BLOB_FIELD_NAME_MODULE_ALIAS].ToString();

                srTrace = CommonUtility.ConvertBLOBToStreamReader(drFile["FILE_DATA"]);

                if (srTrace != null)
                {
                    ParseValueRawdata(srTrace, lParam);
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                // 메모리 정리
                if (srTrace != null) { srTrace.Dispose(); srTrace = null; }
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            return _defaultTable;
        }

        // 2011.08.24 Dylan
        // BLOB 데이터로부터 header, line_info, parameter 정보들을 Parsing
        private void ParseValueRawdata(StreamReader sr, List<string> lParam)
        {
            ParseHeaderRawdata(sr);

            if (_defaultTable == null)
            {
                MakeDefaultValueDataTable();
            }

            bool[] matchRowInfo;
            UserGroupOptionData[] filterOptionRowInfo;

            ParseLineInfo(sr, out matchRowInfo, out filterOptionRowInfo, true);
            ParseParamValueRawdata(sr, lParam, matchRowInfo, filterOptionRowInfo);

            // 리소스 정리
            _listRawid.Clear();
            _listParamName.Clear();
            _listParamAlias.Clear();
            _listSlotID.Clear();
            _lineInfos = null;
            _svidInfos = null;
            _paramInfos = null;
            _paramNames = null;
            _paramAlias = null;
            _dataTypeCD = null;
            _mspcInfos = null;
        }

        // 2011.08.24 Dylan
        // 선택된 Parameter 만 Parsing
        // Parameter 선택하지 않았을 경우 (ex. LotList View) 모든 데이터 Parsing
        private void ParseParamValueRawdata(StreamReader sr, List<string> lParam, bool[] matchRowInfo, UserGroupOptionData[] filterOptionRowInfo)
        {
            string line = string.Empty;
            string[] values = null;
            string[] saValue = null;

            try
            {
                for (int i = 0; i < _paramAlias.Length && sr.Peek() > -1; i++)
                {
                    // Parameter 를 선택했을 때에는 선택된 Parameter 들만 가져옴
                    if (lParam != null && lParam.Contains(_paramAlias[i]) == false) continue;
                    if (_paramAlias[i].Length <= 0) continue;

                    // Parameter Column을 추가한다.
                    if (!_defaultTable.Columns.Contains(_paramAlias[i]))
                    {
                        _defaultTable.Columns.Add(_paramAlias[i], typeof(string));
                    }

                    // 2011.08.24 by Dylan
                    // 선택된 Parameter 가 있으면 해당 Parameter 들만 Parsing 함
                    // Parameter 가 선택되어 있지 않으면 (예 : LotList) 모든 Parameter 가져옴
                    line = sr.ReadLine();
                    values = line.Split('\t');
                    if (lParam != null)
                    {
                        while (!_paramAlias[i].Equals(values[0]))
                        {
                            line = sr.ReadLine();
                            values = line.Split('\t');
                        }
                    }
                    if (values.Length > 1)
                    {
                        int iParamColIdx = _defaultTable.Columns.IndexOf(_paramAlias[i]);
                        int rowIndex = 0;

                        for (int valueIndex = 1; valueIndex < values.Length; valueIndex++)
                        {
                            if (_dataRestrictionFilter.IsDataRestiction 
                                && (!matchRowInfo[valueIndex - 1] && _dataRestrictionFilter.IsDisappearNotAllowedData))
                            {
                                continue;
                            }

                            if (_dataRestrictionFilter.IsDataRestiction
                                && (!matchRowInfo[valueIndex - 1] && !_dataRestrictionFilter.IsDisappearNotAllowedData))
                            {
                                _defaultTable.Rows[rowIndex][iParamColIdx] = double.NaN.ToString();
                            }
                            else
                            {
                                saValue = values[valueIndex].Split('@');
                                if ("_".Equals(saValue[0]))
                                {
                                    saValue[0] = "-";
                                }
                                _defaultTable.Rows[rowIndex][iParamColIdx] = saValue[0];
                            }

                            rowIndex++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);

            }
        }

        #endregion


        //FDC-3726, kblee, Slot Time, Step Time 확장
        internal class LineInfoItem
        {
            public static DateTime PrevSlotTime { get; set; }

            public static DateTime PrevStepTime { get; set; }

            public static string PrevSlot { get; set; }

            public static string PrevStep { get; set; }

            public static string PrevRecipe { get; set; }

            public static bool isNotFirstRow { get; set; }

            public static void InitializeValue()
            {
                PrevSlotTime = new DateTime();
                PrevStepTime = new DateTime();
                PrevSlot = string.Empty;
                PrevStep = string.Empty;
                PrevRecipe = string.Empty;
            }
        }
    }
}
