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
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.IO.Compression;

namespace BISTel.eSPC.Custom.Page.Common.Class
{
    public class CommonPageUtilUsingThread
    {
        private static CommonUtility _ComUtil = new CommonUtility();
        private static eSPCCustomWebService _ws = null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static DataSet GetMultiSPCModelData(eSPCCustomWebService ws, byte[] param)
        {
            DataSet dsReturn = new DataSet();
            List<Task<DataTable>> lstTask = new List<Task<DataTable>>();

            try
            {
                if (_ws == null)
                {
                    if (ws != null)
                        _ws = ws;
                    else
                        _ws = new WebServiceController<eSPCCustomWebService>().Create();
                }
                //_ws.Timeout = 300000;

                GetModelMstSpc_Multi(dsReturn, param, lstTask);
                GetModelConfigMstSpc_Multi(dsReturn, param, lstTask);
                GetModelConfigOptMstSpc_Multi(dsReturn, param, lstTask);
                GetModelContextMstSpc_Multi(dsReturn, param, lstTask);
                GetModelRuleMstSpc_Multi(dsReturn, param, lstTask);
                GetModelRuleOptMstSpc_Multi(dsReturn, param, lstTask);

                if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_alarm_suspension"), "false", true)))
                    GetModelSuspensionMstSpc_Multi(dsReturn, param, lstTask);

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
                throw ex;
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
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => _ws.GetModelMstSpc_Multi(param));
            lstTask.Add(task);
        }

        public static void GetModelConfigMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            //ws.Timeout = 300000;
            Task<DataTable> task = Task.Run(() => _ws.GetModelConfigMstSpc_Multi(param));
            lstTask.Add(task);
        }

        public static void GetModelConfigOptMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => _ws.GetModelConfigOptMstSpc_Multi(param));
            lstTask.Add(task);
        }

        public static void GetModelContextMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => _ws.GetModelContextMstSpc_Multi(param));
            lstTask.Add(task);
        }

        public static void GetModelRuleMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => _ws.GetModelRuleMstSpc_Multi(param));
            lstTask.Add(task);
        }

        public static void GetModelRuleOptMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => ws.GetModelRuleOptMstSpc_Multi(param));
            lstTask.Add(task);
        }

        public static void GetModelSuspensionMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => _ws.GetModelSuspensionMstSpc_Multi(param));
            lstTask.Add(task);
        }

        public static void GetConfigPmRecalcMstSpc_Multi(DataSet dsReturn, byte[] param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            Task<DataTable> task = Task.Run(() => _ws.GetConfigPmRecalcMstSpc_Multi(param));
            lstTask.Add(task);
        }

        public static DataSet GetMultiSPCModelDataNew(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            List<Task<byte[]>> lstTask = new List<Task<byte[]>>();

            try
            {
                GetDataTableBytes("GetModelMstSpc_Multi", param, lstTask);
                GetDataTableBytes("GetModelConfigMstSpc_Multi", param, lstTask);
                GetDataTableBytes("GetModelConfigOptMstSpc_Multi", param, lstTask);
                GetDataTableBytes("GetModelContextMstSpc_Multi", param, lstTask);
                GetDataTableBytes("GetModelRuleMstSpc_Multi", param, lstTask);
                GetDataTableBytes("GetModelRuleOptMstSpc_Multi", param, lstTask);

                if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_alarm_suspension"), "false", true)))
                    GetDataTableBytes("GetModelSuspensionMstSpc_Multi", param, lstTask);
                if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", true)))
                    GetDataTableBytes("GetConfigPmRecalcMstSpc_Multi", param, lstTask);

                lock (lstTask)
                {
                    Task.WaitAll(lstTask.ToArray());
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                throw ex;
            }
            finally
            {
                for (int s = 0; s < lstTask.Count; s++)
                {
                    if (lstTask[s].Status != TaskStatus.Faulted && lstTask[s].Result != null)
                    {
                        DataTable dt = RetrieveDataSetDecompress(lstTask[s].Result);
                        dsReturn.Tables.Add(dt);
                    }

                    lstTask[s].Dispose();
                    lstTask[s] = null;
                }

                lstTask.Clear();
            }
            return dsReturn;

        }
        public static void GetDataTableBytes(string funcName, byte[] param, List<Task<byte[]>> lstTask)
        {
            eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            ws.Timeout = 300000;
            Task<byte[]> task = Task.Run(() => ws.GetDataTableBytes(funcName, param));
            lstTask.Add(task);
        }

        private static DataTable RetrieveDataSetDecompress(byte[] binaryData)
        {
            DataTable dsOriginal = null;
            MemoryStream memStream = new MemoryStream(Decompress(binaryData));
            IFormatter brFormatter = new BinaryFormatter();
            Object obj = brFormatter.Deserialize(memStream);
            dsOriginal = (DataTable)obj;
            return dsOriginal;
        }

        private static byte[] Decompress(byte[] data)
        {
            byte[] bData;
            MemoryStream ms = new MemoryStream();
            ms.Write(data, 0, data.Length);
            ms.Position = 0;

            GZipStream stream = new GZipStream(ms, CompressionMode.Decompress, true);
            byte[] buffer = new byte[1024];
            MemoryStream temp = new MemoryStream();
            int read = stream.Read(buffer, 0, buffer.Length);
            while (read > 0)
            {
                temp.Write(buffer, 0, read);
                read = stream.Read(buffer, 0, buffer.Length);
            }
            //必须把stream流关闭才能返回ms流数据,不然数据会不完整
            stream.Close();
            stream.Dispose();
            ms.Close();
            ms.Dispose();
            bData = temp.ToArray();
            temp.Close();
            temp.Dispose();

            return bData;
        }
    }
}
