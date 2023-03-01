using System;
using System.Web.Services;
using System.Data;
using System.Reflection;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Business.Server;
using BISTel.Common.Common;

namespace BISTel.PeakPerformance.Web.CommonWebService
{

    /// <summary>
    /// CommonWebService의 요약 설명입니다.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class CommonWebService : WebService
    {
        [WebMethod]
        public string GetGlobal()
        {
            return System.Globalization.CultureInfo.CurrentCulture.DisplayName;
        }

        #region ---- LogIn.LogOn ----------------
        [WebMethod]
        public DataSet LogIn(String UserID, String Password, byte[] LogInInfo, byte[] logicconf)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "COMMONWS", "Login Calling...");
            LogInBiz loginbiz = new LogInBiz();
            return loginbiz.LogOn(UserID, Password, LogInInfo, logicconf);
        }

        #endregion

        #region ---- CustomContext --------------------------------------------

        [WebMethod]
        public DataSet GetContextList()
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.GetContextList();
        }
        [WebMethod]
        public DataSet GetContextByRawID(string rawid)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.GetContextByRawID(rawid);
        }
        [WebMethod]
        public DataSet GetContextByID(string context_id)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.GetContextByID(context_id);
        }

        [WebMethod]
        public DataSet GetContextInfo(string context_id)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.GetContextInfo(context_id);
        }

        [WebMethod]
        public DataSet GetContextDataCount(string context_id)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.GetContextDataCount(context_id);
        }

        [WebMethod]
        public DataSet GetAllContextQueryKey()
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.GetAllContextQueryKey();
        }

        [WebMethod]
        public String[] GetBindingVariable(string queryKey)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.GetBindingVariable(queryKey);
        }

        [WebMethod]
        public DataSet GetContextData(string queryKey, byte[] fkContext, byte[] bindingValue)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.GetContextData(queryKey, fkContext, bindingValue);
        }

        [WebMethod]
        public DataSet GetContextQueryKey(string queryKey)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.GetContextQueryKey(queryKey);
        }

        [WebMethod]
        public DataSet SaveContextQueryKey(byte[] saveData)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.SaveContextQueryKey(saveData);
        }

        [WebMethod]
        public DataSet DeleteContextQueryKey(byte[] saveData)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.DeleteContextQueryKey(saveData);
        }

        [WebMethod]
        public DataSet SaveContext(DataSet dsSaveData)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.SaveContext(dsSaveData);
        }

        [WebMethod]
        public DataSet SavePropertyInfo(DataSet dsSaveData, byte[] dml)
        {
            CustomContextBiz ccb = new CustomContextBiz();
            return ccb.SavePropertyInfo(dsSaveData, dml);
        }

        #endregion


        [WebMethod]
        public string GetEESCurrentVersion()
        {
            string sEESVersion = "";
            Common.Data.Server.Common _common = new Common.Data.Server.Common();
            try
            {
                sEESVersion = _common.GetEESCurrentVersion();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return sEESVersion;
        }

        [WebMethod]
        public bool GetEESStamp()
        {
            bool result = false;
            Common.Data.Server.Common _common = new Common.Data.Server.Common();
            try
            {
                result = _common.GetEESStamp();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return result;
        }


        [WebMethod]
        public string GetSequence(string sequenceName)
        {
            string sSeq = "";

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
            Common.Data.Server.Common _common = (Common.Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));

            try
            {
                sSeq = _common.GetSequence(sequenceName);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return sSeq;
        }

        /// <summary>
	    /// category 에 해당하는 Code 와 Name 목록을 pp_code_value 테이블로 부터 가져옵니다.
	    /// </summary>
	    /// <param name="category">Code Category</param>
        [WebMethod]
        public DataSet GetCodeList(string category)
        {

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
            Common.Data.Server.Common _common = (Common.Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));

            try
            {
                return _common.GetCodeList(category);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return new DataSet();
        }
        
        [WebMethod]
        public DataSet GetData(ADMIN_FunctionNames function, byte[] condition)
        {
            string className = function.ToString().Substring(0, function.ToString().IndexOf("_"));
            string functionName = function.ToString().Substring(function.ToString().IndexOf("_") + 1);
            if (className == "Admin")
            {
                Admin BizServer = new Admin();

                MethodInfo mi = typeof(Admin).GetMethod(functionName);
                return (DataSet)mi.Invoke(BizServer, new object[] { condition });

            }
            return new DataSet();
        }

        [WebMethod]
        public DataSet SaveData(ADMIN_FunctionNames function, DataSet dataSet, byte[] condition)
        {
            string className = function.ToString().Substring(0, function.ToString().IndexOf("_"));
            string functionName = function.ToString().Substring(function.ToString().IndexOf("_") + 1);
            if (className == "Admin")
            {
                Admin BizServer = new Admin();

                MethodInfo mi = typeof(Admin).GetMethod(functionName);
                return (DataSet)mi.Invoke(BizServer, new object[] { dataSet, condition });

            }

            return new DataSet();
        }

        #region :Model Register

        /// <summary>
        /// SaveJobResult
        /// </summary>
        /// <param name="tableName">Target Table Name</param>
        /// <param name="dsInsert">Insert Ds</param>
        /// <param name="dsModify">Modify Ds</param>
        /// <param name="dsModifyWhere"></param>
        /// <param name="dsDelete">Delete DS</param>
        /// <param name="modifyField">ModifyFieldInfo</param>
        /// <param name="deleteKeyValue"></param>
        /// <returns>Success Return 1 else Return 0</returns>
        [WebMethod]
        public int SaveJobResult(string tableName, DataSet dsInsert, DataSet dsModify, DataSet dsModifyWhere, DataSet dsDelete, string[] modifyField, string[] deleteKeyValue)
        {
            ModelRegister _modelRegister = new ModelRegister();

            try
            {
                _modelRegister.SaveJobResult(tableName, dsInsert, dsModify, dsModifyWhere, dsDelete, modifyField, deleteKeyValue);

				try
				{
                    // EPMM --> EPPM 사용하지 않으심.
                    //if (Configuration.getInstance().GetApplicationInfo("ePMM").Use)
                    //{
                    //    ePMMWebService.ePMMWebService websvc = new ePMMWebService.ePMMWebService();
                    //    DataSet ds = new DataSet();
                    //    DataTable dt = ds.Tables.Add("GeneralTable");
                    //    dt.Columns.Add("TYPE");

                    //    dt.Rows.Add(EESConstants.GeneralEventType.EquipmentRegister.ToString());

                    //    websvc.GeneralEvent(ds);
                    //}
				}
				catch(Exception ex)
				{
					EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
					return 0;
				}
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return 0;
            }
            return 1;
        }

        /// <summary>
        /// Line List
        /// </summary>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet GetLineListData()
        //{
        //    ModelRegister _modelRegister = new ModelRegister();

        //    try
        //    {
        //        return _modelRegister.GetLineListData();
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }

        //    return new DataSet();
        //}

        /// <summary>
        /// Line List
        /// </summary>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet GetLineListDataFromMES()
        //{
        //    ModelRegister _modelRegister = new ModelRegister();

        //    try
        //    {
        //        return _modelRegister.GetLineListDataFromMES();
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }
        //    return new DataSet();
        //}

        /// <summary>
        /// EQP REGISTER EQP INFO
        /// </summary>
        /// <param name="areaCD">AREA CD</param>
        /// <param name="eqpModel">EQP MODEL</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet GetEQPRegisterInfo(string areaCD, string eqpModel)
        //{
        //    ModelRegister _modelRegister = new ModelRegister();

        //    try
        //    {
        //        return _modelRegister.GetEQPRegisterInfo(areaCD, eqpModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }
        //    return new DataSet();
        //}

        /// <summary>
        /// MES EQP 정보를 얻어온다.
        /// </summary>
        /// <param name="areaCD"></param>
        /// <param name="eqpModel"></param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet GetMESEQPRegisterInfo(string areaCD, string eqpModel)
        //{
        //    ModelRegister _modelRegister = new ModelRegister();

        //    try
        //    {
        //        return _modelRegister.GetMESEQPRegisterInfo(areaCD, eqpModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }
        //    return new DataSet();
        //}

        /// <summary>
        /// Get CodeValue by Category
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetCodeValue(string category)
        {
            ModelRegister _modelRegister = new ModelRegister();

            try
            {
                return _modelRegister.GetCodeValue(category);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return new DataSet();
        }

        [WebMethod]
        public DataSet GetEqpRegisterComboValue_ModelName()
        {
            ModelRegister _modelRegister = new ModelRegister();

            try
            {
                return _modelRegister.GetEqpRegisterComboValue_ModelName();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return new DataSet();
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet GetEqpRegisterComboValue_ModuleModel(string modelRawId)
        //{
        //    ModelRegister _modelRegister = new ModelRegister();

        //    try
        //    {
        //        return _modelRegister.GetEqpRegisterComboValue_ModuleModel(modelRawId);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }
        //    return new DataSet();
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet GetEqpRegisterComboValue_EQPIdFromMES(string line, string areaCD, string eqpModel)
        //{
        //    ModelRegister _modelRegister = new ModelRegister();

        //    try
        //    {
        //        return _modelRegister.GetEqpRegisterComboValue_EQPIdFromMES(line, areaCD, eqpModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }
        //    return new DataSet();
        //}

        #endregion

        #region Equipment Register
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet GetEqpInfos(string line, string areaCD, string eqpModel, string eqpType)
        //{
        //    Common.Data.Server.EqpRegister eqpRegister = new Common.Data.Server.EqpRegister();

        //    try
        //    {
        //        return eqpRegister.GetEqpInfos(line, areaCD, eqpModel, eqpType);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }
        //    return new DataSet();
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet GetEqpInfo(string module_Name,string rawID)
        //{
        //    Common.Data.Server.EqpRegister eqpRegister = new Common.Data.Server.EqpRegister();

        //    try
        //    {
        //        return eqpRegister.GetEqpInfo(module_Name, rawID);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }

        //    return new DataSet();
        //}

        [WebMethod]
        public DataSet SaveEqpInfos(DataSet ds,byte[] condition)
        {
            Common.Data.Server.EqpRegister eqpRegister = new Common.Data.Server.EqpRegister();

            try
            {
                return eqpRegister.SaveEqpInfos(ds, condition);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return new DataSet();
        }

        [WebMethod]
        public DataSet GetUnique(string sEqpId, string sModuleName)
        {
            Common.Data.Server.EqpRegister eqpRegister = new Common.Data.Server.EqpRegister();

            try
            {
                return eqpRegister.GetUnique(sEqpId, sModuleName);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return new DataSet();
        }

        #endregion

        #region 접속 history
        [WebMethod]
        public string SaveLoginOut(string applicationName, string userRawID, bool isLogIn,string loginRawID,string IP)
        {
            string sResult;

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
            Common.Data.Server.Common _common = (Common.Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));

            try
            {
                sResult = _common.SaveLoginOut(applicationName, userRawID, isLogIn, loginRawID,IP);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                sResult = ex.Message;
            }
            return sResult;
        }
        [WebMethod]
        public string SaveAccessFunction(string applicationName,string functionName, string userRawID,string logInRawID)
        {
            string sResult;

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
            Common.Data.Server.Common _common = (Common.Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));

            try
            {
                sResult = _common.SaveAccessFunction(applicationName, functionName, userRawID,logInRawID);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                sResult = ex.Message;
            }
            return sResult;
        }
        #endregion

        #region 시스템 사용현황 (Page Hit)
        [WebMethod]
        public DataSet GetPageHitViewData(string sQuery, string sFromDate, string sToDate)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
            Common.Data.Server.Common _common = (Common.Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));

            try
            {
                return _common.GetPageHitViewData(sQuery, sFromDate, sToDate);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return new DataSet();
        }

        [WebMethod]
        public DataSet GetPageHitViewFunction(string sQuery, string sFromDate, string sToDate)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
            Common.Data.Server.Common _common = (Common.Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));

            try
            {
                return _common.GetPageHitViewFunction(sQuery, sFromDate, sToDate);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return new DataSet();
        }
        #endregion

        #region ThreadBoard...

        [WebMethod]
        public int AddBoard(object param, string sUserid)
        {
            int iResult = 0;
            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "COMMONWS", "Board AddBoard ~");
                iResult = _common.AddBoard(param, sUserid);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "COMMONWS", String.Format("Board AddBoard iResult : {0}", iResult.ToString()));
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "COMMONWS", "Board AddBoard Exception" + ex.StackTrace);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return iResult;
        }

        [WebMethod]
        public int ModifyThreadBoard(object param, string sUserid)
        {
            int iResult = 0;
            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                iResult = _common.ModifyThreadBoard(param, sUserid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return iResult;
        }

        [WebMethod]
        public int UpdateThreadBoardReadCount(string sRawID)
        {
            int iResult = 0;
            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                iResult = _common.UpdateThreadBoardReadCount(sRawID);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return iResult;   
        }

        [WebMethod]
        public DataSet GetThreadBoardRow(string sRawID)
        {
            DataSet ds = new DataSet();

            Common.Data.Server.Common _common = new Common.Data.Server.Common();
            try
            {
                ds = _common.GetThreadBoardRow(sRawID);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        [WebMethod]
        public DataSet GetThreadBoardList(string sThreadBoardType, string sSearchKey, string sSearchKeyword, string sStartDate, string sEndDate, int iShowRowcount )
        {
            DataSet ds = new DataSet();

            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                ds = _common.GetThreadBoardList(sThreadBoardType, sSearchKey, sSearchKeyword, sStartDate, sEndDate, iShowRowcount);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        [WebMethod]
        public int DeleteThreadBoard(string sRawID)
        {
            int iResult = 0;
            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                iResult = _common.DeleteThreadBoard(sRawID);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return iResult;
        }

        #endregion

        [WebMethod]
        public DataSet GetAreaList()
        {
            DataSet ds = new DataSet();
            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                ds = _common.GetAreaList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return ds;
        }

        [WebMethod]
        public DataSet GetUnderReplyDataList(string sThreadBoardType, string sRawID)
        {
            DataSet ds = new DataSet();

            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                ds = _common.GetUnderReplyDataList(sThreadBoardType, sRawID);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        [WebMethod]
        public int GetUnderDepthDataCount(string sRawID)
        {
            int iResult = 0;
            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                iResult = _common.GetUnderDepthDataCount(sRawID);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return iResult;
        }

        [WebMethod]
        public string GetUserDefine(string user_id, string page_key, string control_key)
        {
            string result = "";

            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
                Common.Data.Server.Common _common = (Common.Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));

                result = _common.GetUserDefine(user_id, page_key, control_key);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return result;
        }
       
        [WebMethod]
        public int SaveUserDefine(string user_id, string page_key, string control_key, string xml)
        {
            int result = 0;

            try
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
                Common.Data.Server.Common _common = (Common.Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));

                result = _common.SaveUserDefine(user_id, page_key, control_key, xml);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return result;
        }

        [WebMethod]
        public DataSet GetUserDefineDS()
        {
            DataSet ds = new DataSet();

            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                ds = _common.GetUserDefineDS();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        [WebMethod]
        public DataSet GetPageLinkData(string rawid)
        {
            DataSet ds = new DataSet();

            try
            {
                Common.Data.Server.Common _common = new Common.Data.Server.Common();
                ds = _common.GetPageLinkData(rawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }
        [WebMethod]
        public object GetDataTest(int delaySecond,object returnData)
        {
            System.Threading.Thread.Sleep(delaySecond * 1000);
            return returnData;
        }

        [WebMethod]
        public int GetLengthB(string value)
        {
            int iResult = 0;
            try
            {
                //Common.Data.Server.Common _common = new Common.Data.Server.Common();
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
                Common.Data.Server.Common _common = (Common.Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));
                iResult = _common.GetLengthB(value);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return iResult;
        }

    }
}
