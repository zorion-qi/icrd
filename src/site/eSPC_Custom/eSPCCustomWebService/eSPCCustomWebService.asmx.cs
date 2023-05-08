using BISTel.eSPC.Custom.Data.Server.Modeling;
using BISTel.eSPC.Custom.Data.Server;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using BISTel.eSPC.Data.Server.Common;
using System.Collections;
using Newtonsoft.Json;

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

        [WebMethod]
        public bool RefreshSPCModelSpecData(string arrRawIDJsonStr, string arrMainYNJsonStr, string userId, string changeItems)
        {
            bool bResult = false;
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "saveDtJsonStr：", arrRawIDJsonStr);
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "dtRuleJsonStr：", arrMainYNJsonStr);
                ArrayList arrRawID = JsonConvert.DeserializeObject<ArrayList>(arrRawIDJsonStr);
                ArrayList arrMainYN = JsonConvert.DeserializeObject<ArrayList>(arrMainYNJsonStr);
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                bResult = server.RefreshSPCModelSpecData(arrRawID, arrMainYN, userId, changeItems);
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
    }
}
