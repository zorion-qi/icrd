using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.Business.Server.Interface;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Business.Server.Modeling
{
    public class MultiSPCModelBiz
    {

        //public bool RefreshSPCModelSpecData(byte[] param)
        public bool RefreshSPCModelSpecData(byte[] baData)
        {

            bool bResult = true;
            string sModelRawid = "";
            string sMainConfigRawID = "";
            string sSubConfigRawID = "";

            string userId = string.Empty, changeItems = string.Empty, function = string.Empty;
            try
            {

                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(baData);

                ArrayList arrRawID = new ArrayList(); 
                ArrayList arrMainYN = new ArrayList();
                ArrayList arrModelRawid = new ArrayList();
                ArrayList arrModelRawidFull = new ArrayList();
                if (llstParam.Contains(COLUMN.RAWID))
                {
                    arrRawID = (ArrayList)llstParam[COLUMN.RAWID];
                }

                if (llstParam.Contains(COLUMN.MODEL_RAWID))
                {
                    arrModelRawidFull = (ArrayList)llstParam[COLUMN.MODEL_RAWID];
                }

                if (llstParam.Contains(COLUMN.MAIN_YN))
                {
                    arrMainYN = (ArrayList)llstParam[COLUMN.MAIN_YN];
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_USER_ID))
                {
                    userId = llstParam[Definition.CONDITION_KEY_USER_ID].ToString();
                }

                if (llstParam.Contains(COLUMN.CHANGED_ITEMS))
                {
                    changeItems = llstParam[COLUMN.CHANGED_ITEMS].ToString();
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_FUNCTION))
                {
                    function = llstParam[Definition.CONDITION_KEY_FUNCTION].ToString();
                }

                bool deleteModelYn = "remove".Equals(function) && arrModelRawidFull != null && arrRawID.Count == arrModelRawidFull.Count;
                if (arrRawID != null && arrMainYN != null && arrRawID.Count == arrMainYN.Count)
                {
                    for (int i = 0; i < arrMainYN.Count; i++)
                    {
                        if (arrMainYN[i].ToString() == Definition.VARIABLE_Y)
                        {
                            sMainConfigRawID += ";" + arrRawID[i].ToString();

                            if(deleteModelYn)
                            {
                                string modelRawid = arrModelRawidFull[i].ToString()+":"+arrRawID[i].ToString();
                                if (!arrModelRawid.Contains(modelRawid))
                                {
                                    arrModelRawid.Add(modelRawid);
                                }
                            }
                        }
                        else
                        {
                            sSubConfigRawID += ";" + arrRawID[i].ToString();
                        }
                    }
                }

                if (!"remove".Equals(function) && sMainConfigRawID.Length > 0)
                {
                    sMainConfigRawID = sMainConfigRawID.Substring(1);
                    LinkedList llstCondition = new LinkedList();
                    llstCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sMainConfigRawID);
                    llstCondition.Add(Definition.CONDITION_KEY_MAIN_YN, Definition.VARIABLE_Y);
                    llstCondition.Add(Definition.CONDITION_KEY_FUNCTION, function);
                    llstCondition.Add(Definition.CONDITION_KEY_USER_ID, userId);
                    llstCondition.Add(Definition.CONDITION_KEY_CHANGED_ITEMS, changeItems);

                    MsgInterfaceBusiness msgBussiness = new MsgInterfaceBusiness();
                    msgBussiness.SetSPCModel(llstCondition.GetSerialData());
                }

                if (deleteModelYn)
                {
                    foreach (string modelRawid in arrModelRawid)
                    {
                        string[] mainConfigRawId = modelRawid.Split(':');
                        LinkedList llstCondition = new LinkedList();
                        llstCondition.Add(Definition.CONDITION_KEY_MODEL_RAWID, mainConfigRawId[0]);
                        llstCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, mainConfigRawId[1]);
                        llstCondition.Add(Definition.CONDITION_KEY_MAIN_YN, Definition.VARIABLE_Y);
                        llstCondition.Add(Definition.CONDITION_KEY_FUNCTION, function);
                        llstCondition.Add(Definition.CONDITION_KEY_USER_ID, userId);
                        llstCondition.Add(Definition.CONDITION_KEY_CHANGED_ITEMS, changeItems);

                        MsgInterfaceBusiness msgBussiness = new MsgInterfaceBusiness();
                        msgBussiness.SetSPCModel(llstCondition.GetSerialData());

                        try
                        {
                            System.Threading.Thread.Sleep(100);
                        }
                        catch (Exception)
                        {

                        }
                    }
                }

                if (sSubConfigRawID.Length > 0)
                {
                    sSubConfigRawID = sSubConfigRawID.Substring(1);
                    LinkedList llstCondition = new LinkedList();
                    llstCondition.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, sSubConfigRawID);
                    llstCondition.Add(Definition.CONDITION_KEY_MAIN_YN, Definition.VARIABLE_N);
                    llstCondition.Add(Definition.CONDITION_KEY_FUNCTION, function);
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
    }
}
