using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
//using BISTel.eSPC.Data.Server.Common;
using System.Collections;
using Newtonsoft.Json;
using BISTel.eSPC.Custom.Business.Server;
using BISTel.eSPC.Custom.Data.Server;
using BISTel.eSPC.Custom.Data.Server.Modeling;
using BISTel.eSPC.Custom.Data.Server.Report;
using BISTel.eSPC.Custom.Data.Server.Common;

namespace eSPCCustomWebService
{
    /// <summary>
    /// eSPCCustomWebService 的摘要说明
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // 若要允许使用 ASP.NET AJAX 从脚本中调用此 Web 服务，请取消注释以下行。 
    // [System.Web.Script.Services.ScriptService]
    public class eSPCCustomWebService : System.Web.Services.WebService
    {
        #region : Field

        private DataSet _ds;
        private bool _bSuccess = false;

        #endregion

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }

        [WebMethod]
        public void GetPreConnection()
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
            server.GetPreConnection();
        }

        [WebMethod]
        public DataSet GetCodeData(string sCategory)
        {
            DataSet _ds = new DataSet();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _ds = server.GetCodeData(sCategory);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _ds;
        }

        #region Multiple SPC Model Condition
        [WebMethod]
        public DataSet GetVirtualGroupList(string lineRawid, string areaRawids, string sEqpModel)
        {
            DataSet _ds = new DataSet();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _ds = server.GetVirtualGroupList(lineRawid, areaRawids, sEqpModel);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _ds;
        }
        #endregion

        #region Multiple SPC Model-> Rule List& Ocap
        [WebMethod]
        public DataSet GetRuleNoList()
        {
            DataSet _ds = new DataSet();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _ds = server.GetRuleNoList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _ds;
        }

        [WebMethod]
        public DataSet GetRuleInfo()
        {
            DataSet _ds = new DataSet();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _ds = server.GetRuleInfo();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _ds;
        }
        #endregion

        #region Multiple SPC Model
        [WebMethod]
        public DataTable GetModelMstSpc_Multi(string paramJsonStr)
        {
            DataTable _dt = new DataTable();
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
                ArrayList param = JsonConvert.DeserializeObject<ArrayList>(paramJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelMstSpc_Multi((ArrayList)param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }

        [WebMethod]
        public DataTable GetModelConfigMstSpc_Multi(string paramJsonStr)
        {
            DataTable _dt = new DataTable();
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
                ArrayList param = JsonConvert.DeserializeObject<ArrayList>(paramJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelConfigMstSpc_Multi(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }


        [WebMethod]
        public DataTable GetModelConfigOptMstSpc_Multi(string paramJsonStr)
        {
            DataTable _dt = new DataTable();
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
                ArrayList param = JsonConvert.DeserializeObject<ArrayList>(paramJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelConfigOptMstSpc_Multi(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }

        [WebMethod]
        public DataTable GetModelContextMstSpc_Multi(string paramJsonStr)
        {
            DataTable _dt = new DataTable();
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
                ArrayList param = JsonConvert.DeserializeObject<ArrayList>(paramJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelContextMstSpc_Multi(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }

        [WebMethod]
        public DataTable GetModelRuleMstSpc_Multi(string paramJsonStr)
        {
            DataTable _dt = new DataTable();
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
                ArrayList param = JsonConvert.DeserializeObject<ArrayList>(paramJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelRuleMstSpc_Multi(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }

        [WebMethod]
        public DataTable GetModelRuleOptMstSpc_Multi(string paramJsonStr)
        {
            DataTable _dt = new DataTable();
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
                ArrayList param = JsonConvert.DeserializeObject<ArrayList>(paramJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelRuleOptMstSpc_Multi(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }

        [WebMethod]
        public DataTable GetModelSuspensionMstSpc_Multi(string paramJsonStr)
        {
            DataTable _dt = new DataTable();
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
                ArrayList param = JsonConvert.DeserializeObject<ArrayList>(paramJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelSuspensionMstSpc_Multi(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }


        [WebMethod]
        public DataTable GetConfigPmRecalcMstSpc_Multi(string paramJsonStr)
        {
            DataTable _dt = new DataTable();
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
                ArrayList param = JsonConvert.DeserializeObject<ArrayList>(paramJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetConfigPmRecalcMstSpc_Multi(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _dt;
        }


        [WebMethod]
        public bool SaveSPCModelSpecData(string saveDtJsonStr, string dtRuleJsonStr, string dtRuleOptJsonStr, string comment, string changeItems, string userId)
        {
            bool bResult = false;
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "saveDtJsonStr：", saveDtJsonStr);
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "dtRuleJsonStr：", dtRuleJsonStr);
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "dtRuleOptJsonStr：", dtRuleOptJsonStr);
                DataTable saveDt = JsonConvert.DeserializeObject<DataTable>(saveDtJsonStr);
                DataTable dtRule = JsonConvert.DeserializeObject<DataTable>(dtRuleJsonStr);
                DataTable dtRuleOpt = JsonConvert.DeserializeObject<DataTable>(dtRuleOptJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                bResult = server.SaveSPCModelSpecData(saveDt, dtRule, dtRuleOpt, comment, changeItems, userId);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
            return bResult;
        }

        //[WebMethod]
        //public bool RefreshSPCModelSpecData(string arrRawIDJsonStr, string arrMainYNJsonStr, string userId, string changeItems)
        //{
        //    bool bResult = false;
        //    try
        //    {
        //        LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "saveDtJsonStr：", arrRawIDJsonStr);
        //        LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "dtRuleJsonStr：", arrMainYNJsonStr);
        //        ArrayList arrRawID = JsonConvert.DeserializeObject<ArrayList>(arrRawIDJsonStr);
        //        ArrayList arrMainYN = JsonConvert.DeserializeObject<ArrayList>(arrMainYNJsonStr);
        //        //MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
        //        BISTel.eSPC.Custom.Business.Server.Modeling.MultiSPCModelBiz biz = new BISTel.eSPC.Custom.Business.Server.Modeling.MultiSPCModelBiz();
        //        bResult = biz.RefreshSPCModelSpecData(arrRawID, arrMainYN, userId, changeItems);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //        return false;
        //    }
        //    return bResult;
        //}

        [WebMethod]
        public bool RefreshSPCModelSpecData(byte[] baData)
        {
            bool bResult = false;
            try
            {
                BISTel.eSPC.Custom.Business.Server.Modeling.MultiSPCModelBiz biz = new BISTel.eSPC.Custom.Business.Server.Modeling.MultiSPCModelBiz();
                bResult = biz.RefreshSPCModelSpecData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
            return bResult;
        }

        //[WebMethod]
        //public byte[] GetDataTableBytes(string method, byte[] param)
        //{
        //    byte[] _dt;
        //    try
        //    {
        //        MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
        //        _dt = server.GetDataTableBytes(method, param);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return _dt;
        //}

        [WebMethod]
        public int GetSpcMultipeMaxImportCount()
        {
            int iResult = 1000;
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                iResult = server.GetSpcMultipeMaxImportCount();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return iResult;
        }
        #endregion

        #region Multi SPC Control Chart

        [WebMethod]
        public DataSet GetSPCContextList_Multi(byte[] baData)
        {
            MultiConditionData server = (MultiConditionData)DataServerFactory.GetInstance().GetDataServer("MultiConditionData");

            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetSPCContextList_Multi(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetSPCModelDatabyChartIDs(byte[] baData)
        {
            MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");

            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetSPCModelDatabyChartIDs(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }


        [WebMethod]
        public DataSet GetMultiSPCControlChartData(byte[] baData)
        {
            BISTel.eSPC.Custom.Business.Server.Report.MultiSPCControlChartBiz bizControlChart = new BISTel.eSPC.Custom.Business.Server.Report.MultiSPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetMultiSPCControlChartData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetUseNormalValuebyChartIDs(byte[] baData)
        {
            MultiSPCControlChartData server = (MultiSPCControlChartData)DataServerFactory.GetInstance().GetDataServer("MultiSPCControlChartData");
            try
            {
                this._ds = server.GetUseNormalValuebyChartIDs(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetOCAPCommentList_New(byte[] baData)
        {
            MultiSPCControlChartData server = (MultiSPCControlChartData)DataServerFactory.GetInstance().GetDataServer("MultiSPCControlChartData");
            try
            {
                this._ds = server.GetOCAPCommentList_New(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        #region Copy From SPC Product
        [WebMethod]
        public DataSet GetCodeDataByte(byte[] baData)
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = server.QueryCodeData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModel(byte[] param)
        {
            try
            {
                MultiConditionData server = (MultiConditionData)DataServerFactory.GetInstance().GetDataServer("MultiConditionData");
                this._ds = server.GetSPCModel(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetGroupList(byte[] param)
        {
            try
            {
                MultiConditionData server = (MultiConditionData)DataServerFactory.GetInstance().GetDataServer("MultiConditionData");
                this._ds = server.GetGroupList(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModelOfLines(string[] lineRawid, string[] areaRawid, string eqpModelName, string paramTypeCD, string filterValue)
        {
            try
            {
                MultiConditionData server = (MultiConditionData)DataServerFactory.GetInstance().GetDataServer("MultiConditionData");
                this._ds = server.GetSPCModelOfLines(lineRawid, areaRawid, eqpModelName, paramTypeCD, filterValue);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetOperationID(byte[] baData)
        {
            ProcessCapabilityData server = (ProcessCapabilityData)DataServerFactory.GetInstance().GetDataServer("ProcessCapabilityData");
            try
            {
                this._ds = server.GetOperationID(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public int GetTheNumberOfSubConfigOfModel(string modelConfigRawid)
        {
            MultiSPCControlChartData server = (MultiSPCControlChartData)DataServerFactory.GetInstance().GetDataServer("MultiSPCControlChartData");

            try
            {
                return server.GetTheNumberOfSubConfigOfModel(modelConfigRawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return -1;
        }

        [WebMethod]
        public DataSet FindAnnotationOCAP(byte[] param)
        {
            DataSet dsReturn = null;
            MultiSPCControlChartData server = (MultiSPCControlChartData)DataServerFactory.GetInstance().GetDataServer("MultiSPCControlChartData");

            try
            {
                dsReturn = server.FindAnnotationOCAP(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        [WebMethod]
        public DataSet GetSPCReCalculationAfterPM(byte[] buffer)
        {
            MultiSPCControlChartData server = (MultiSPCControlChartData)DataServerFactory.GetInstance().GetDataServer("MultiSPCControlChartData");

            try
            {
                this._ds = server.GetSPCReCalculationAfterPM(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool IsPassedCompress(byte[] baData)
        {
            BISTel.eSPC.Custom.Business.Server.Report.MultiSPCControlChartBiz bizControlChart = new BISTel.eSPC.Custom.Business.Server.Report.MultiSPCControlChartBiz();
            bool isPassedComp = true;
            try
            {
                isPassedComp = bizControlChart.IsPassedCompress(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return isPassedComp;
        }

        [WebMethod]
        public DataSet GetLastTRXDataDTTs(string modelConfigRawid)
        {
            DataSet dsResult = new DataSet();
            BISTel.eSPC.Custom.Business.Server.Report.MultiSPCControlChartBiz bizControlChart = new BISTel.eSPC.Custom.Business.Server.Report.MultiSPCControlChartBiz();
            try
            {
                dsResult = bizControlChart.GetLastTRXDataDTTs(modelConfigRawid);
            }
            catch
            {
            }
            return dsResult;
        }
        #endregion

        #endregion

        #region ICEM new Require

        [WebMethod]
        public DataSet GetTraceModelingStatusSummary(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetTraceModelingStatusSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceModelingStatusDetailSummary(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetTraceModelingStatusDetailSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceDataBlobCount(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetTraceDataBlobCount(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpcContextInfo(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetSpcContextInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpcContextInfoByOoc(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetSpcContextInfoByOoc(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet IsExistSpcModelConfigInfoByOoc(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.IsExistSpcModelConfigInfoByOoc(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        

       [WebMethod]
        public DataSet GetSpcRuleListInfo(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetSpcRuleListInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteTraceModelInfo(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.DeleteTraceModelInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetLatestFaultTrxData(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetLatestFaultTrxData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModelingStatusSummary(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetSPCModelingStatusSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModelingDetailStatusSummary(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetSPCModelingDetailStatusSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCDataCount(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.GetSPCDataCount(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteSPCModelInfo(byte[] baData)
        {
            ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
            try
            {
                this._ds = server.DeleteSPCModelInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool RefreshTraceModelSpecData(byte[] baData)
        {
            bool bResult = false;
            try
            {
                BISTel.eSPC.Custom.Business.Server.Modeling.TraceModelBiz biz = new BISTel.eSPC.Custom.Business.Server.Modeling.TraceModelBiz();
                bResult = biz.RefreshTraceModelSpecData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
            return bResult;
        }

        [WebMethod]
        public DataSet GetLatestOocTrxData(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetLatestOocTrxData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }


        [WebMethod]
        public DataSet GetTraceModelRuningSummary(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetTraceModelRuningSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }


        [WebMethod]
        public DataSet GetTraceModelDetailRuningSummary(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetTraceModelDetailRuningSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceModelDetailLOWRuningSummary(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetTraceModelDetailLOWRuningSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpcModelRuningSummary_ModelConfigRawid(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetSpcModelRuningSummary_ModelConfigRawid(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpcModelRuningSummary(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetSpcModelRuningSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpcModelDetailRuningSummary(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetSpcModelDetailRuningSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModelWaferCount(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetSPCModelWaferCount(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpcModelDetailLOWRuningSummary(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetSpcModelDetailLOWRuningSummary(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteMainSPCModelInfo(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.DeleteMainSPCModelInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteSubSPCModelInfo(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.DeleteSubSPCModelInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteMainSubSPCModelInfo(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.DeleteMainSubSPCModelInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }
        #endregion

        #region SPC Auto Calculate 
        [WebMethod]
        public DataSet GetSpcAutoCalculateResult(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetSpcAutoCalculateResult(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpcAutoCalculateConfig(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetSpcAutoCalculateConfig(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet CreateOrUpdateSpcAutoCalculateConfig(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.CreateOrUpdateSpcAutoCalculateConfig(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpcAutoCalculateTemplateConfig(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.GetSpcAutoCalculateTemplateConfig(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet CreateOrUpdateSpcAutoCalculateTemplateConfig(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.CreateOrUpdateSpcAutoCalculateTemplateConfig(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public bool SaveSPCModelConfigData(byte[] baData)
        {
            bool result = false;
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                result = server.SaveSPCModelConfigData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return result;
        }

        [WebMethod]
        public DataSet DeleteSpcAutoCalculateConfig(byte[] baData)
        {
            try
            {
                ModelingCustomData server = (ModelingCustomData)DataServerFactory.GetInstance().GetDataServer("ModelingCustomData");
                this._ds = server.DeleteSpcAutoCalculateConfig(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }
        #endregion
    }
}
