using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BISTel.eSPC.Page.Common;
using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.DataHandler;
using BISTel.eSPC.Custom.FacadeCallWS.eSPCCustomWebService;
using System.Threading;
using System.Data;

namespace BISTel.eSPC.Custom.Page.Common.Class
{
    public class CommonPageUtilUsingThread
    {
        private static CommonUtility _ComUtil = new CommonUtility();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static DataSet GetMultiSPCModelData(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            List<Task<DataTable>> lstTask = new List<Task<DataTable>>();

            try
            {
                GetModelMstSpc_Multi(dsReturn, param, lstTask);
                GetModelConfigMstSpc_Multi(dsReturn, param, lstTask);
                GetModelConfigOptMstSpc_Multi(dsReturn, param, lstTask);
                GetModelContextMstSpc_Multi(dsReturn, param, lstTask);
                GetModelRuleMstSpc_Multi(dsReturn, param, lstTask);
                GetModelRuleOptMstSpc_Multi(dsReturn, param, lstTask);

                if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_alarm_suspension"), "false", true)))
                    GetModelSuspensionMstSpc_Multi(dsReturn, param, lstTask);

                GetModelAutoCalcMstSpc_Multi(dsReturn, param, lstTask);
                GetModelChartUdcMstSpc_Multi(dsReturn, param, lstTask);

                if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", true)))
                    GetConfigPmRecalcMstSpc_Multi(dsReturn, param, lstTask);

                lock (lstTask)
                {
                    Task.WaitAll(lstTask.ToArray());
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                for (int s = 0; s < lstTask.Count; s++)
                {
                    if (lstTask[s].Status != TaskStatus.Faulted && lstTask[s].Result != null)
                        dsReturn.Tables.Add(lstTask[s].Result);

                    lstTask[s].Dispose();
                    lstTask[s] = null;
                }

                lstTask.Clear();
                lstTask = null;
            }
            return dsReturn;

        }

        public static void GetModelMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            //ws.GetModelMstSpc(param, ref dsReturn, false);
            Task<DataTable> task = Task.Run(() => ws.GetModelMstSpc_Multi(param, false));
            lstTask.Add(task);
        }

        public static void GetModelConfigMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetModelConfigMstSpc_Multi(param, false));
            lstTask.Add(task);
        }

        public static void GetModelConfigOptMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetModelConfigOptMstSpc_Multi(param, false));
            lstTask.Add(task);
        }

        public static void GetModelContextMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetModelContextMstSpc_Multi(param, false));
            lstTask.Add(task);
        }

        public static void GetModelRuleMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetModelRuleMstSpc_Multi(param, false));
            lstTask.Add(task);
        }

        public static void GetModelRuleOptMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetModelRuleOptMstSpc_Multi(param, false));
            lstTask.Add(task);
        }

        public static void GetModelSuspensionMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetModelSuspensionMstSpc_Multi(param, false));
            lstTask.Add(task);
        }

        public static void GetModelAutoCalcMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetModelAutoCalcMstSpc_Multi(param, false));
            lstTask.Add(task);
        }

        public static void GetModelChartUdcMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetModelChartUdcMstSpc_Multi(param, false));
            lstTask.Add(task);
        }

        public static void GetConfigPmRecalcMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetConfigPmRecalcMstSpc_Multi(param, false));
            lstTask.Add(task);
        }
    }
}
