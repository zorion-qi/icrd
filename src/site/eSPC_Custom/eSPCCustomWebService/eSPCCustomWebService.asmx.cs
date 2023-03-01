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

        #region Multiple SPC Model
        [WebMethod]
        public DataTable GetModelMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelConfigMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelConfigMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelConfigOptMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelConfigOptMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelContextMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelContextMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelRuleMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelRuleMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelRuleOptMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelRuleOptMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelSuspensionMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelSuspensionMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelAutoCalcMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelAutoCalcMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelChartUdcMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetModelChartUdcMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetConfigPmRecalcMstSpc_Multi(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                MultiSPCModelData server = (MultiSPCModelData)DataServerFactory.GetInstance().GetDataServer("MultiSPCModelData");
                _dt = server.GetConfigPmRecalcMstSpc_Multi(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _dt;
        }
        #endregion
    }
}
