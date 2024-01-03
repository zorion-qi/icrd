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
using System.Threading;
using System.Data;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.IO.Compression;
using System.Collections;
using Newtonsoft.Json;
//using BISTel.eSPC.Custom.FacadeCallWS.eSPCCustomWebService;

namespace BISTel.eSPC.Custom.Page.Common.Class
{
    public class CommonPageUtilUsingThread
    {
        private static CommonUtility _ComUtil = new CommonUtility();
        private static eSPCCustomWebService.eSPCCustomWebService _ws = null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static DataSet GetMultiSPCModelData(eSPCCustomWebService.eSPCCustomWebService ws, ArrayList param)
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
                        _ws = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();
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

        public static void GetModelMstSpc_Multi(DataSet dsReturn, ArrayList param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            string paramJsonStr = JsonConvert.SerializeObject(param);
            //LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
            Task<DataTable> task = Task.Run(() => _ws.GetModelMstSpc_Multi(paramJsonStr));
            lstTask.Add(task);
        }

        public static void GetModelConfigMstSpc_Multi(DataSet dsReturn, ArrayList param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            //ws.Timeout = 300000;
            string paramJsonStr = JsonConvert.SerializeObject(param);
            //LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
            Task<DataTable> task = Task.Run(() => _ws.GetModelConfigMstSpc_Multi(paramJsonStr));
            lstTask.Add(task);
        }

        public static void GetModelConfigOptMstSpc_Multi(DataSet dsReturn, ArrayList param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            string paramJsonStr = JsonConvert.SerializeObject(param);
            //LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
            Task<DataTable> task = Task.Run(() => _ws.GetModelConfigOptMstSpc_Multi(paramJsonStr));
            lstTask.Add(task);
        }

        public static void GetModelContextMstSpc_Multi(DataSet dsReturn, ArrayList param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            string paramJsonStr = JsonConvert.SerializeObject(param);
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
            Task<DataTable> task = Task.Run(() => _ws.GetModelContextMstSpc_Multi(paramJsonStr));
            lstTask.Add(task);
        }

        public static void GetModelRuleMstSpc_Multi(DataSet dsReturn, ArrayList param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            string paramJsonStr = JsonConvert.SerializeObject(param);
            //LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
            Task<DataTable> task = Task.Run(() => _ws.GetModelRuleMstSpc_Multi(paramJsonStr));
            lstTask.Add(task);
        }

        public static void GetModelRuleOptMstSpc_Multi(DataSet dsReturn, ArrayList param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService.eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();
            string paramJsonStr = JsonConvert.SerializeObject(param);
            //LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
            Task<DataTable> task = Task.Run(() => _ws.GetModelRuleOptMstSpc_Multi(paramJsonStr));
            lstTask.Add(task);
        }

        public static void GetModelSuspensionMstSpc_Multi(DataSet dsReturn, ArrayList param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            string paramJsonStr = JsonConvert.SerializeObject(param);
            //LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
            Task<DataTable> task = Task.Run(() => _ws.GetModelSuspensionMstSpc_Multi(paramJsonStr));
            lstTask.Add(task);
        }

        public static void GetConfigPmRecalcMstSpc_Multi(DataSet dsReturn, ArrayList param, List<Task<DataTable>> lstTask)
        {
            //eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService>().Create();
            string paramJsonStr = JsonConvert.SerializeObject(param);
            //LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "paramJsonStr：", paramJsonStr);
            Task<DataTable> task = Task.Run(() => _ws.GetConfigPmRecalcMstSpc_Multi(paramJsonStr));
            lstTask.Add(task);
        }

        //public static DataSet GetMultiSPCModelDataNew(byte[] param)
        //{
        //    DataSet dsReturn = new DataSet();
        //    List<Task<byte[]>> lstTask = new List<Task<byte[]>>();

        //    try
        //    {
        //        GetDataTableBytes("GetModelMstSpc_Multi", alCodeList, lstTask);
        //        GetDataTableBytes("GetModelConfigMstSpc_Multi", param, lstTask);
        //        GetDataTableBytes("GetModelConfigOptMstSpc_Multi", param, lstTask);
        //        GetDataTableBytes("GetModelContextMstSpc_Multi", param, lstTask);
        //        GetDataTableBytes("GetModelRuleMstSpc_Multi", param, lstTask);
        //        GetDataTableBytes("GetModelRuleOptMstSpc_Multi", param, lstTask);

        //        if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_alarm_suspension"), "false", true)))
        //            GetDataTableBytes("GetModelSuspensionMstSpc_Multi", param, lstTask);
        //        if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", true)))
        //            GetDataTableBytes("GetConfigPmRecalcMstSpc_Multi", param, lstTask);

        //        lock (lstTask)
        //        {
        //            Task.WaitAll(lstTask.ToArray());
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
        //        throw ex;
        //    }
        //    finally
        //    {
        //        for (int s = 0; s < lstTask.Count; s++)
        //        {
        //            if (lstTask[s].Status != TaskStatus.Faulted && lstTask[s].Result != null)
        //            {
        //                DataTable dt = RetrieveDataSetDecompress(lstTask[s].Result);
        //                dsReturn.Tables.Add(dt);
        //            }

        //            lstTask[s].Dispose();
        //            lstTask[s] = null;
        //        }

        //        lstTask.Clear();
        //    }
        //    return dsReturn;

        //}
        //public static void GetDataTableBytes(string funcName, byte[] param, List<Task<byte[]>> lstTask)
        //{
        //    eSPCCustomWebService.eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();
        //    ws.Timeout = 300000;
        //    Task<byte[]> task = Task.Run(() => ws.GetDataTableBytes(funcName, param));
        //    lstTask.Add(task);
        //}

        //private static DataTable RetrieveDataSetDecompress(byte[] binaryData)
        //{
        //    DataTable dsOriginal = null;
        //    MemoryStream memStream = new MemoryStream(Decompress(binaryData));
        //    IFormatter brFormatter = new BinaryFormatter();
        //    Object obj = brFormatter.Deserialize(memStream);
        //    dsOriginal = (DataTable)obj;
        //    return dsOriginal;
        //}

        //private static byte[] Decompress(byte[] data)
        //{
        //    byte[] bData;
        //    MemoryStream ms = new MemoryStream();
        //    ms.Write(data, 0, data.Length);
        //    ms.Position = 0;

        //    GZipStream stream = new GZipStream(ms, CompressionMode.Decompress, true);
        //    byte[] buffer = new byte[1024];
        //    MemoryStream temp = new MemoryStream();
        //    int read = stream.Read(buffer, 0, buffer.Length);
        //    while (read > 0)
        //    {
        //        temp.Write(buffer, 0, read);
        //        read = stream.Read(buffer, 0, buffer.Length);
        //    }
        //    //必须把stream流关闭才能返回ms流数据,不然数据会不完整
        //    stream.Close();
        //    stream.Dispose();
        //    ms.Close();
        //    ms.Dispose();
        //    bData = temp.ToArray();
        //    temp.Close();
        //    temp.Dispose();

        //    return bData;
        //}

        //public static void RefreshRuleAndOCAPTable(DataTable dtSpread, ArrayList arrRawIds, LinkedList ruleOptInfoLink, ref DataTable dtRules, ref DataTable dtRuleOptions)
        //{
        //    List<Task<LinkedList>> lstTask = new List<Task<LinkedList>>();
        //    try
        //    {
        //        DataTable ruels = dtRules.Clone();
        //        DataTable options = dtRuleOptions.Clone();

        //        foreach (string modelConfigRawId in arrRawIds)
        //        {
        //            DataRow row = dtSpread.Rows.Find(modelConfigRawId);
                    
        //            Task<LinkedList> task = Task.Run(() => { return ExcuteRefreshRuleAndOCAP(row, modelConfigRawId, ruleOptInfoLink, ruels, options); });
        //            lstTask.Add(task);
        //        }

        //        lock (lstTask)
        //        {
        //            Task.WaitAll(lstTask.ToArray());
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
        //        throw ex;
        //    }
        //    finally
        //    {
        //        for (int i = 0; i < lstTask.Count; i++)
        //        {
        //            if (lstTask[i].Status != TaskStatus.Faulted && lstTask[i].Result != null)
        //            {
        //                DataTable ruels = (DataTable)lstTask[i].Result["RULE"];                      
        //                //ruels.PrimaryKey = new DataColumn[] { ruels.Columns[COLUMN.RAWID] };

        //                DataTable options = (DataTable)lstTask[i].Result["RULEOPTION"];
        //                //options.PrimaryKey = new DataColumn[] { options.Columns[COLUMN.RAWID] };

        //                dtRules.Merge(ruels);
        //                dtRuleOptions.Merge(options);
        //            }

        //            lstTask[i].Dispose();
        //        }

        //        lstTask.Clear();
        //    }
        //}

        //private static LinkedList ExcuteRefreshRuleAndOCAP(DataRow row, string modelConfigRawId, LinkedList ruleOptInfoLink, DataTable dtRules, DataTable dtRuleOptions)
        //{
        //    LinkedList lstResult = new LinkedList();
        //    if (row != null)
        //    {
        //        //DataTable dtRules = new DataTable(), dtRuleOptions = new DataTable();
        //        string newRules = row["RULE_LIST"].ToString();
        //        string newOcapInfos = row["OCAP_INFO"].ToString();

        //        var arrNewRules = newRules.Split(';');
        //        var llRules = GetRuleListByOCAPInfo(newOcapInfos);
        //        if (arrNewRules != null && arrNewRules.Length > 0
        //                && llRules != null && llRules.Count > 0
        //                && arrNewRules.Length == llRules.Count)
        //        {
        //            //add new rules and options
        //            for (int i = 0; i < arrNewRules.Length; i++)
        //            {
        //                string key = arrNewRules[i];
        //                if (llRules[key] != null)
        //                {
        //                    string newRuleId = Guid.NewGuid().ToString();
        //                    DataRow drRule = dtRules.NewRow();
        //                    drRule["RULE_RAW_ID"] = newRuleId;
        //                    drRule[COLUMN.MODEL_CONFIG_RAWID] = modelConfigRawId;
        //                    drRule[COLUMN.USE_MAIN_SPEC_YN] = "Y";

        //                    Dictionary<string, string> dict = (Dictionary<string, string>)llRules[key];
        //                    string sSpcRuleNo = string.Empty;
        //                    if (dict.TryGetValue(COLUMN.SPC_RULE_NO, out sSpcRuleNo))
        //                    {
        //                        drRule[COLUMN.SPC_RULE_NO] = sSpcRuleNo;
        //                        dict.Remove(COLUMN.SPC_RULE_NO);
        //                    }

        //                    if (dict.TryGetValue(COLUMN.OCAP_LIST, out string sOcapList))
        //                    {
        //                        drRule[COLUMN.OCAP_LIST] = sOcapList;
        //                        dict.Remove(COLUMN.OCAP_LIST);
        //                    }

        //                    if (dict.TryGetValue("RULE_ORDER", out string sRuleOrder))
        //                    {
        //                        drRule[COLUMN.RULE_ORDER] = sRuleOrder;
        //                        dict.Remove("RULE_ORDER");
        //                    }

        //                    if (dict.TryGetValue("ALARM_LEVEL", out string sAlarmLevel))
        //                    {
        //                        drRule[COLUMN.ALARM_LEVEL_CD] = sAlarmLevel;
        //                        dict.Remove("ALARM_LEVEL");
        //                    }

        //                    if (string.IsNullOrEmpty(sSpcRuleNo) == false)
        //                    {
        //                        foreach (var item in dict.Keys)
        //                        {
        //                            string tValue = dict[item];
        //                            string[] optInfo = ruleOptInfoLink[string.Format("{0}_{1}", sSpcRuleNo, item)].ToString().Split('_');

        //                            DataRow drOpt = dtRuleOptions.NewRow();
        //                            drOpt[COLUMN.MODEL_CONFIG_RAWID] = modelConfigRawId;
        //                            drOpt["RULE_RAW_ID"] = newRuleId;
        //                            drOpt[COLUMN.RULE_OPTION_NO] = optInfo[0];
        //                            drOpt[COLUMN.RULE_OPTION_VALUE] = tValue;
        //                            drOpt[COLUMN.SPC_RULE_NO] = sSpcRuleNo;
        //                            drOpt[COLUMN.OPTION_NAME] = optInfo[1];
        //                            drOpt[COLUMN.DESCRIPTION] = optInfo[2];
        //                            dtRuleOptions.Rows.Add(drOpt);
        //                        }
        //                    }

        //                    dtRules.Rows.Add(drRule);
        //                }
        //            }

        //            lstResult.Add("RULE", dtRules);
        //            lstResult.Add("RULEOPTION", dtRuleOptions);
        //        }
        //    }
        //    return lstResult;
        //}

        //private static LinkedList GetRuleListByOCAPInfo(string ocapInfo)
        //{
        //    //[RULE37,MA;AL,RULE_ORDER:1,ALARM_LEVEL:S,m:1;n:2]
        //    LinkedList llRules = new LinkedList();
        //    if (string.IsNullOrEmpty(ocapInfo) == false)
        //    {
        //        var arrOcapInfos = ocapInfo.Split(new string[] { "],[" }, System.StringSplitOptions.RemoveEmptyEntries);
        //        if (arrOcapInfos != null && arrOcapInfos.Length > 0)
        //        {
        //            for (int i = 0; i < arrOcapInfos.Length; i++)
        //            {
        //                string info = arrOcapInfos[i].Replace("[", "").Replace("]", "");
        //                var arrOptions = info.Split(',');
        //                if (arrOptions != null && arrOptions.Length > 0)
        //                {
        //                    string ruleName = arrOptions[0];
        //                    Dictionary<string, string> dict = new Dictionary<string, string>();
        //                    if (string.IsNullOrEmpty(ruleName) == false && ruleName.Contains("RULE"))
        //                    {
        //                        dict.Add(COLUMN.SPC_RULE_NO, ruleName.Replace("RULE", ""));
        //                        if (arrOptions.Length > 1)
        //                            dict.Add(COLUMN.OCAP_LIST, arrOptions[1]);

        //                        if (arrOptions.Length > 2)
        //                        {
        //                            for (int j = 2; j < arrOptions.Length; j++)
        //                            {
        //                                string sValue = arrOptions[j];
        //                                var arrValue = sValue.Split(':');
        //                                if (arrValue != null && arrValue.Length == 2)
        //                                {
        //                                    dict.Add(arrValue[0], arrValue[1]);
        //                                }
        //                            }
        //                        }
        //                    }
        //                    llRules.Add(ruleName, dict);
        //                }
        //            }
        //        }
        //    }

        //    return llRules;
        //}
    }
}
