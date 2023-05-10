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
using BISTel.eSPC.Data.Server.Gauss.Modeling;

namespace BISTel.eSPC.Custom.Data.Server.Modeling
{
    public class MultiSPCModelData : DataBase
    {
        MultiSPCModelDataCall _dataCall = new MultiSPCModelDataCall();
        CommonData _commondata = new CommonData();

        public virtual DataSet GetVirtualGroupList(byte[] param)
        {
            return _dataCall.GetVirtualGroupList(param);
        }

        public virtual DataSet GetRuleNoList(byte[] param)
        {
            return _dataCall.GetRuleNoList(param);
        }

        public virtual DataSet GetRuleInfo(byte[] param)
        {
            return _dataCall.GetRuleInfo(param);
        }

        public virtual DataTable GetModelMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelMstSpc_Multi(param);
        }

        public virtual DataTable GetModelConfigMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelConfigMstSpc_Multi(param);
        }

        public virtual DataTable GetModelConfigOptMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelConfigOptMstSpc_Multi(param);
        }

        public virtual DataTable GetModelContextMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelContextMstSpc_Multi(param);
        }

        public virtual DataTable GetModelRuleMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelRuleMstSpc_Multi(param);
        }

        public virtual DataTable GetModelRuleOptMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelRuleOptMstSpc_Multi(param);
        }

        public virtual DataTable GetModelSuspensionMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelSuspensionMstSpc_Multi(param);
        }

        public virtual DataTable GetConfigPmRecalcMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetConfigPmRecalcMstSpc_Multi(param);
        }

        public virtual byte[] GetDataTableBytes(string method, byte[] param)
        {
            return _dataCall.GetDataTableBytes(method, param);
        }

        public bool SaveSPCModelSpecData(byte[] param)
        {

            bool bResult = true;

            //string sMainConfigRawID = "";
            //string sSubConfigRawID = "";


            try
            {
                bResult = _dataCall.SaveSPCModelSpecData(param);
                //if (bResult)
                //{
                //    bResult = RefreshSPCModelSpecData(param);
                    //LinkedList llstParam = new LinkedList();
                    //llstParam.SetSerialData(param);

                    //ArrayList arrRawID = new ArrayList();
                    //ArrayList arrMainYN = new ArrayList();

                    //if (llstParam.Contains(COLUMN.RAWID))
                    //{
                    //    arrRawID = (ArrayList)llstParam[COLUMN.RAWID];
                    //}
                    //if (llstParam.Contains(COLUMN.MAIN_YN))
                    //{
                    //    arrMainYN = (ArrayList)llstParam[COLUMN.MAIN_YN];
                    //}

                    //if (arrRawID.Count == arrMainYN.Count)
                    //{
                    //    for (int i = 0; i < arrMainYN.Count; i++)
                    //    {
                    //        if (arrMainYN[i].ToString() == Definition.VARIABLE_Y)
                    //        {
                    //            sMainConfigRawID += ";" + arrRawID[i].ToString();
                    //        }
                    //        else
                    //        {
                    //            sSubConfigRawID += ";" + arrRawID[i].ToString();
                    //        }
                    //    }
                    //}

                    //if (sMainConfigRawID.Length > 0)
                    //{
                    //    sMainConfigRawID = sMainConfigRawID.Substring(1);
                    //    LinkedList llstCondition = new LinkedList();
                    //    llstCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sMainConfigRawID);
                    //    llstCondition.Add(Definition.CONDITION_KEY_MAIN_YN, Definition.VARIABLE_Y);
                    //    llstCondition.Add(Definition.CONDITION_KEY_FUNCTION, "update");
                    //    llstCondition.Add(Definition.CONDITION_KEY_USER_ID, llstParam[COLUMN.USER_ID].ToString());
                    //    llstCondition.Add(Definition.CONDITION_KEY_CHANGED_ITEMS, llstParam[COLUMN.CHANGED_ITEMS].ToString());

                    //    Business.Server.Interface.MsgInterfaceBusiness msgBussiness = new BISTel.eSPC.Business.Server.Interface.MsgInterfaceBusiness();
                    //    msgBussiness.SetSPCModel(llstCondition.GetSerialData());
                    //}

                    //if (sSubConfigRawID.Length > 0)
                    //{
                    //    sSubConfigRawID = sSubConfigRawID.Substring(1);
                    //    LinkedList llstCondition = new LinkedList();
                    //    llstCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sSubConfigRawID);
                    //    llstCondition.Add(Definition.CONDITION_KEY_MAIN_YN, Definition.VARIABLE_N);
                    //    llstCondition.Add(Definition.CONDITION_KEY_FUNCTION, "update");
                    //    llstCondition.Add(Definition.CONDITION_KEY_USER_ID, llstParam[COLUMN.USER_ID].ToString());
                    //    llstCondition.Add(Definition.CONDITION_KEY_CHANGED_ITEMS, llstParam[COLUMN.CHANGED_ITEMS].ToString());

                    //    Business.Server.Interface.MsgInterfaceBusiness msgBussiness = new BISTel.eSPC.Business.Server.Interface.MsgInterfaceBusiness();
                    //    msgBussiness.SetSPCModel(llstCondition.GetSerialData());
                    //}
                //}
            }
            catch (Exception ex)
            {
                bResult = false;
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return bResult;
        }

        public bool RefreshSPCModelSpecData(byte[] param)
        {

            bool bResult = true;

            string sMainConfigRawID = "";
            string sSubConfigRawID = "";


            try
            {
                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);

                ArrayList arrRawID = new ArrayList();
                ArrayList arrMainYN = new ArrayList();

                if (llstParam.Contains(COLUMN.RAWID))
                {
                    arrRawID = (ArrayList)llstParam[COLUMN.RAWID];
                }
                if (llstParam.Contains(COLUMN.MAIN_YN))
                {
                    arrMainYN = (ArrayList)llstParam[COLUMN.MAIN_YN];
                }

                if (arrRawID.Count == arrMainYN.Count)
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
                    llstCondition.Add(Definition.CONDITION_KEY_USER_ID, llstParam[COLUMN.USER_ID].ToString());
                    llstCondition.Add(Definition.CONDITION_KEY_CHANGED_ITEMS, llstParam[COLUMN.CHANGED_ITEMS].ToString());

                    Business.Server.Interface.MsgInterfaceBusiness msgBussiness = new BISTel.eSPC.Business.Server.Interface.MsgInterfaceBusiness();
                    msgBussiness.SetSPCModel(llstCondition.GetSerialData());
                }

                if (sSubConfigRawID.Length > 0)
                {
                    sSubConfigRawID = sSubConfigRawID.Substring(1);
                    LinkedList llstCondition = new LinkedList();
                    llstCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sSubConfigRawID);
                    llstCondition.Add(Definition.CONDITION_KEY_MAIN_YN, Definition.VARIABLE_N);
                    llstCondition.Add(Definition.CONDITION_KEY_FUNCTION, "update");
                    llstCondition.Add(Definition.CONDITION_KEY_USER_ID, llstParam[COLUMN.USER_ID].ToString());
                    llstCondition.Add(Definition.CONDITION_KEY_CHANGED_ITEMS, llstParam[COLUMN.CHANGED_ITEMS].ToString());

                    Business.Server.Interface.MsgInterfaceBusiness msgBussiness = new BISTel.eSPC.Business.Server.Interface.MsgInterfaceBusiness();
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

        public virtual int GetSpcMultipeMaxImportCount()
        {
            return _dataCall.GetSpcMultipeMaxImportCount();
        }

        public virtual DataSet GetSPCModelDatabyChartIDs(byte[] param)
        {
            return _dataCall.GetSPCModelDatabyChartIDs(param);
        }
    }
}
