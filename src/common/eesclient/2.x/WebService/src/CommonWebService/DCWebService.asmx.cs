using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;

using BISTel.Common.Data.Server;
using BISTel.Common.Common;

using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.PeakPerformance.Web.CommonWebService
{
	/// <summary>
	/// ConditionWebService의 요약 설명입니다.
	/// </summary>
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class DCWebService : System.Web.Services.WebService
	{
        [WebMethod]
        public DataSet GetDCModeling(string pageClassName, string dcName)
        {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.GetDCModeling(pageClassName, dcName);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetDCModeling_Multi(string pageClassName, string dcName, string changeUrl)
        {
            DataSet _ds = new DataSet();
            try
            {
                WebServiceAPIProxy eAPIProxy = new WebServiceAPIProxy(changeUrl);
                LinkedList ll = new LinkedList();
                ll.Add("pageClassName", pageClassName);
                ll.Add("dcName", dcName);

                _ds = eAPIProxy.InvokePost("GetDCModeling", ll.GetSerialData());
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetDCNames(string pageClassName)
        {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.GetDCNames(pageClassName);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet getConditionBar(string _PageKey)
        {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.GetDCModeling(_PageKey, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetCtxColumnMstPpOfParent(string pageRawIdOfCtxMstPp, string rawidCtxMstPp)
        {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.GetCtxColumnMstPpOfParent(pageRawIdOfCtxMstPp, rawidCtxMstPp);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public int SaveContextMstPP(byte[] conditionParam, DataSet SpreadParam)
        {
            int result = 0;
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                result = dcm.SaveDCContextMstPP(conditionParam, SpreadParam);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        [WebMethod]
        public int SaveCtxColumnMstPPOfRelation(DataSet dsSaveData)
        {
            int result = 0;
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                result = dcm.SaveCtxColumnMstPPOfRelation(dsSaveData);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        #region : DynamicCondition Master 정보를 가지고 온다.
        [WebMethod]
        public DataSet getContextMasterId() {
            DataSet _ds = new DataSet();
            try {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.getContextMasterId();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }
        #endregion

        #region : DynamicCondition Master 정보의 Detail한 정보를 가지고 온다.
        [WebMethod]
        public DataSet getContextMasterDetail(string context_id) {
            DataSet _ds = new DataSet();
            try {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.getContextMasterDetail(context_id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }
        #endregion

        #region : DynamicCondition Master 정보를 Insert, Update, Delete 작업을 한다.
        [WebMethod]
        public int SaveContextMasterId(DataSet saveData) {
            int result = 0;
            try {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                result = dcm.SaveContextMasterId(saveData);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }
        #endregion

        #region : DynamicCondition에서 사용하는 Control들을 가지고 온다.
        [WebMethod]
        public DataSet getConditionControlType() {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.getConditionControlType();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }
        #endregion

        #region : DynamicContext의 Context별 부모 Component를 정의한다. 
        [WebMethod]
        public DataSet getCtxColumnMstPp(string rawid) {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.getCtxColumnMstPp(rawid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return _ds;
        }
        #endregion

        #region : CtxColumnMstPp 테이블에 데이터를 저장한다. 
        [WebMethod]
        public int SaveCtxColumnMstPp(DataSet spreadData) {
            int result = 0;
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                result = dcm.SaveCtxColumnMstPp(spreadData);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }
        #endregion

        #region : DynamicCondition의 Setting 값들을 이용해서 쿼리를 실행한고 Combo박스 및 CheckCombo의 Item에 데이터를 넣어준다.
        [WebMethod]
        public DataSet MakeControlQuery(byte[] bytes)
        {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                //_ds = dcm.MakeControlQuery(bytes);
                _ds = dcm.GetContextData(bytes);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }
        #endregion

        #region : DynamicCondition의 Setting 값들을 이용해서 쿼리를 실행한고 Combo박스 및 CheckCombo의 Item에 데이터를 넣어준다.
        [WebMethod]
        public DataSet MakeControlQuery_Multi(byte[] bytes, string changeUrl)
        {
            DataSet _ds = new DataSet();
            try
            {
                WebServiceAPIProxy eAPIProxy = new WebServiceAPIProxy(changeUrl);
                _ds = eAPIProxy.InvokePost("MakeControlQuery", bytes);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }
        #endregion

        #region : DynamicCondition의 한줄한줄의 데이터들중에서 where 조건을 만족하는 컬럼들에 대한 정보들을 가지고 온다.
        [WebMethod]
        public DataSet getCOMPONENTCOLUMN(string _PageKey, int Context_Rawid) {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.GetRelation(_PageKey, Context_Rawid);
            }
            catch (Exception ex) 
            { 
                throw ex;
            }
            
            return _ds;
        }
        #endregion

        #region : DynamicCondition에 해당되는 테이블들의 Column 정보를 가지고 온다.
        [WebMethod]
        public DataSet getCtxColumnInformation(string Rawid) {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.GetCtxColumnInfos(Rawid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return _ds;
        }
        #endregion

        #region : CTX_SUBCOLUMN_MST_PP 테이블에서 정보를 가지고 온다. 
        [WebMethod]
        public DataSet getCtxSubColumnMstPp(string Rawid)
        {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.getCtxSubColumnMstPp(Rawid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return _ds;
        }
        #endregion

        #region : CTX_SUB_COLUMN_MST_PP 테이블에서 수정된 내용을 DB에 저장한다. 
        [WebMethod]
        public int SaveCtxSubColumnMstPp(DataSet spreadData)
        {
            int result = 0;
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                result = dcm.SaveCtxSubColumnMstPp(spreadData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return result;
        }
        #endregion

        #region : DynamicCondition과 관련된 테이블의 모든 데이터를 읽어온다. 그리고 스트립트화 시킨다.
        [WebMethod]
        public DataSet getDynamicConditionAllData(string App_Name) {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.getDynamicConditionAllData(App_Name);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }
        #endregion

        #region : DynamicCondition의 시간에 관련된 데이터를 읽어온다.
        [WebMethod]
        public DataSet getTimeData()
        {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.getTimeData();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return _ds;
        }
        #endregion

        #region : MPA 관련 통합 TableList를 가지고 온다.
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet getMPATableList()
        //{
        //    DataSet result = new DataSet();
        //    try
        //    {
        //        LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
        //        DynamicConditionModeling dcm =
        //            (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
        //        LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

        //        result = dcm.getMPATableList();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    return result;
        //}
        #endregion

        #region : MPA 관련 통합 ColumnList를 가지고 온다.
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet getMPAColumnList(string Tablename)
        //{
        //    DataSet result = new DataSet();
        //    try
        //    {
        //        LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
        //        DynamicConditionModeling dcm =
        //            (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
        //        LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

        //        result = dcm.getMPAColumnList(Tablename);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
            
        //    return result;
        //}
        #endregion

        #region : DynamicCondition에 등록되어 있는 APP LIST를 가지고 온다.
        [WebMethod]
        public DataSet getConditionAppName() {
            DataSet _ds = new DataSet();
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.getConditionAppName();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return _ds;
        }
        #endregion

        #region : Favorite Condition List 가져오기 & 저장 하기 & 삭제 하기

        [WebMethod]
        public DataSet GetPublicDataTypeList(string page_Key)
        {
            DataSet _ds = new DataSet();

            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.GetPublicDataTypeList(page_Key);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return _ds;

        }
        [WebMethod]
        public DataSet GetPublicDataValueList(string page_Key,string publicDataType)
        {
            DataSet _ds = new DataSet();

            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.GetPublicDataValueList(page_Key,publicDataType);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
            return _ds;

        }

        [WebMethod]
        public DataSet getFavoriteConditionList(string userID, string func, string publicDataType, string publicDataValue,string name,bool isPublic)
        {
            DataSet _ds = new DataSet();

            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.getFavoriteConditionList(userID, func, publicDataType, publicDataValue,name,isPublic);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetSearchConditionHistory(string userID, string func, int day)//, string publicDataType, string publicDataValue, string name, bool isPublic)
        {
            DataSet _ds = new DataSet();

            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                _ds = dcm.GetSearchConditionHistory(userID, func, day);//, publicDataType, publicDataValue, name, isPublic);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public bool CheckName(string user_id, string page_key, string Name)
        {
            bool result = false;
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                result = dcm.CheckName(user_id, page_key, Name);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        [WebMethod]
        public int SaveFavoriteCondition(string user_id, string auto_Apply, string page_key, string Name, string publicDataType, string publicDataValue, string dataset_xml, bool checkName, string _Sequence,bool isPublic)
        {
            int i = 0;
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                i = dcm.SaveFavoriteCondition(user_id, auto_Apply, page_key, Name,publicDataType,publicDataValue, dataset_xml, checkName, _Sequence,isPublic);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return i;
        }

        [WebMethod]
        public int SaveSearchConditionHistory(string user_id, string page_key, string Name, string dataset_xml, string sequence)
        {
            int i = 0;
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                i = dcm.SaveSearchConditionHistory(user_id, page_key, Name, dataset_xml, sequence);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return i;
        }

        [WebMethod]
        public int DeleteFavoriteCondition(string user_id, string page_key, string Name, string publicDataType, string publicDataValue,bool isPublic)
        {
            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.DynamicConditionModeling"));
                DynamicConditionModeling dcm =
                    (DynamicConditionModeling)BizFactory.GetInstance("BISTel.Common.Data.Server.DynamicConditionModeling", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", dcm.GetType().FullName));

                int i = dcm.DeleteFavoriteCondition(user_id, page_key, Name,publicDataType,publicDataValue,isPublic);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return 1;
        }
        #endregion
    }
}
