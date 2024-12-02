using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using BISTel.eSPC.Common;
using BISTel.eSPC.Data.Server.Gauss.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System.Collections;
//using BISTel.eSPC.Custom.Business.Server.Interface;

namespace BISTel.eSPC.Custom.Data.Server.Modeling
{
    public class MultiSPCModelData : DataBase
    {
        public MultiSPCModelData()
            : base("ESPC_CUSTOM")
        {
        }

        public MultiSPCModelData(string dbName)
            : base("ESPC_CUSTOM")
        {
        }

        MultiSPCModelDataCall _dataCall = new MultiSPCModelDataCall();
        CommonData _commondata = new CommonData();

        public virtual DataSet GetCodeData(string sCategory)
        {
            return _dataCall.GetCodeData(sCategory);
        }

        public virtual DataSet GetVirtualGroupList(string lineRawid, string areaRawids, string sEqpModel)
        {
            return _dataCall.GetVirtualGroupList(lineRawid, areaRawids, sEqpModel);
        }

        public virtual DataSet GetRuleNoList()
        {
            return _dataCall.GetRuleNoList();
        }

        public virtual DataSet GetRuleInfo()
        {
            return _dataCall.GetRuleInfo();
        }

        public virtual DataTable GetModelMstSpc_Multi(ArrayList param)
        {
            return _dataCall.GetModelMstSpc_Multi(param);
        }

        public virtual DataTable GetModelConfigMstSpc_Multi(ArrayList param)
        {
            return _dataCall.GetModelConfigMstSpc_Multi(param);
        }

        public virtual DataTable GetModelConfigOptMstSpc_Multi(ArrayList param)
        {
            return _dataCall.GetModelConfigOptMstSpc_Multi(param);
        }

        public virtual DataTable GetModelContextMstSpc_Multi(ArrayList param)
        {
            return _dataCall.GetModelContextMstSpc_Multi(param);
        }

        public virtual DataTable GetModelRuleMstSpc_Multi(ArrayList param)
        {
            return _dataCall.GetModelRuleMstSpc_Multi(param);
        }

        public virtual DataTable GetModelRuleOptMstSpc_Multi(ArrayList param)
        {
            return _dataCall.GetModelRuleOptMstSpc_Multi(param);
        }

        public virtual DataTable GetModelSuspensionMstSpc_Multi(ArrayList param)
        {
            return _dataCall.GetModelSuspensionMstSpc_Multi(param);
        }

        public virtual DataTable GetConfigPmRecalcMstSpc_Multi(ArrayList param)
        {
            return _dataCall.GetConfigPmRecalcMstSpc_Multi(param);
        }

        //public virtual byte[] GetDataTableBytes(string method, byte[] param)
        //{
        //    return _dataCall.GetDataTableBytes(method, param);
        //}

        //public bool SaveSPCModelSpecData(byte[] param)
        public bool SaveSPCModelSpecData(DataTable saveDt, DataTable dtRule, DataTable dtRuleOpt, string comment, string changeItems, string userId)
        {

            bool bResult = true;

            //string sMainConfigRawID = "";
            //string sSubConfigRawID = "";

            try
            {
                //bResult = _dataCall.SaveSPCModelSpecData(param);
                bResult = _dataCall.SaveSPCModelSpecData(saveDt, dtRule, dtRuleOpt, comment, changeItems, userId);
            }
            catch (Exception ex)
            {
                bResult = false;
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return bResult;
        }

        /*
        public bool RefreshSPCModelSpecData(ArrayList arrRawID, ArrayList arrMainYN,string userId,string changeItems)
        {

            bool bResult = true;

            string sMainConfigRawID = "";
            string sSubConfigRawID = "";


            try
            {
                LinkedList llstParam = new LinkedList();

                if (arrRawID != null && arrMainYN != null && arrRawID.Count == arrMainYN.Count)
                {
                    for (int i = 0; i < arrMainYN.Count; i++)
                    {
                        if (arrMainYN[i].ToString() == Definition.VARIABLE_Y)
                        {
                            sMainConfigRawID += ";" + arrRawID[i].ToString();
                        }
                        else
                        {
                            sSubConfigRawID += ";" + arrRawID[i].ToString();
                        }
                    }
                }

                if (sMainConfigRawID.Length > 0)
                {
                    sMainConfigRawID = sMainConfigRawID.Substring(1);
                    LinkedList llstCondition = new LinkedList();
                    llstCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sMainConfigRawID);
                    llstCondition.Add(Definition.CONDITION_KEY_MAIN_YN, Definition.VARIABLE_Y);
                    llstCondition.Add(Definition.CONDITION_KEY_FUNCTION, "update");
                    llstCondition.Add(Definition.CONDITION_KEY_USER_ID, userId);
                    llstCondition.Add(Definition.CONDITION_KEY_CHANGED_ITEMS, changeItems);

                    MsgInterfaceBusiness msgBussiness = new MsgInterfaceBusiness();
                    msgBussiness.SetSPCModel(llstCondition.GetSerialData());
                }

                if (sSubConfigRawID.Length > 0)
                {
                    sSubConfigRawID = sSubConfigRawID.Substring(1);
                    LinkedList llstCondition = new LinkedList();
                    llstCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sSubConfigRawID);
                    llstCondition.Add(Definition.CONDITION_KEY_MAIN_YN, Definition.VARIABLE_N);
                    llstCondition.Add(Definition.CONDITION_KEY_FUNCTION, "update");
                    llstCondition.Add(Definition.CONDITION_KEY_USER_ID, userId);
                    llstCondition.Add(Definition.CONDITION_KEY_CHANGED_ITEMS, changeItems);

                    MsgInterfaceBusiness msgBussiness = new MsgInterfaceBusiness();
                    msgBussiness.SetSPCModel(llstCondition.GetSerialData());
                }
            }
            catch (Exception ex)
            {
                bResult = false;
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return bResult;
        }
        */
        public virtual int GetSpcMultipeMaxImportCount()
        {
            return _dataCall.GetSpcMultipeMaxImportCount();
        }

        public virtual DataSet GetSPCModelDatabyChartIDs(byte[] param)
        {
            return _dataCall.GetSPCModelDatabyChartIDs(param);
        }

        public bool SaveSPCModelConfigData(byte[] param)
        {
            return _dataCall.SaveSPCModelConfigData(param);
        }
    }
}
