using BISTel.eFDC.Data.Server.Modeling;
using BISTel.eSPC.Business.Server.Interface;
using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.Business.Server.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Business.Server.Interface
{
    public class MsgInterfaceBusiness : DataBase
    {
        private string _MsgBusType = string.Empty;

        public MsgInterfaceBusiness()
            : base("ESPC_CUSTOM")
        {
            GetMsgBusType();
        }

        private void GetMsgBusType()
        {
            _MsgBusType = "AMQ";

            InterfaceData inerfaceData = new InterfaceData();

            LinkedList linkedList = new LinkedList();
            linkedList.Add("TARGET_NAME", "MSG_BUS_INFO");

            DataSet dataSet = inerfaceData.QueryTargetConfig(linkedList.GetSerialData());
            DataRow[] array = null;
            array = dataSet.Tables[0].Select(string.Format("ITEM_TYPE = '{0}'", "TYPE"));
            if (array != null && array.Length != 0)
            {
                _MsgBusType = array[0]["ITEM_NAME"].ToString();
            }
        }


        public string SetSPCModel(byte[] baData)
        {
            string sResult = "";

            try
            {
                LinkedList llstData = new LinkedList();
                llstData.SetSerialData(baData);

                string sEQPID = string.Empty;
                string sConfigRawID = string.Empty;
                string sMainYN = string.Empty;
                string sFunction = string.Empty;
                string sModelRawID = string.Empty;
                string sChangedItems = string.Empty;

                if (llstData[Definition.CONDITION_KEY_EQP_ID] != null)
                    sEQPID = llstData[Definition.CONDITION_KEY_EQP_ID].ToString();

                if (llstData[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID] != null)
                    sConfigRawID = llstData[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID].ToString();

                if (llstData[Definition.CONDITION_KEY_MAIN_YN] != null)
                    sMainYN = llstData[Definition.CONDITION_KEY_MAIN_YN].ToString();

                if (llstData[Definition.CONDITION_KEY_FUNCTION] != null)
                    sFunction = llstData[Definition.CONDITION_KEY_FUNCTION].ToString();

                if (llstData[Definition.CONDITION_KEY_MODEL_RAWID] != null)
                    sModelRawID = llstData[Definition.CONDITION_KEY_MODEL_RAWID].ToString();

                if (llstData[Definition.CONDITION_KEY_CHANGED_ITEMS] != null)
                    sChangedItems = llstData[Definition.CONDITION_KEY_CHANGED_ITEMS].ToString();


                EESMessage eesmessage = new EESMessage();

                eesmessage.ServiceID = MESSAGE._SERVICE_ID;
                eesmessage.Target = sEQPID;
                eesmessage.ReplySubject = "";
                eesmessage.Tid = "1";
                eesmessage.Source = MESSAGE._SOURCE;
                eesmessage.User = llstData[Definition.CONDITION_KEY_USER_ID].ToString();
                eesmessage.EESTid = "";
                eesmessage.Pid = "";
                eesmessage.Type = "T";
                eesmessage.MethodID = MESSAGE._METHOD_ID_SET_SPC_MODEL;

                eesmessage.AddValue("model_rawid", sModelRawID);
                eesmessage.AddValue("model_config_rawid", sConfigRawID);
                eesmessage.AddValue("is_main_model", sMainYN);
                eesmessage.AddValue("function", sFunction);
                eesmessage.AddValue("changed_items", sChangedItems);

                string sSendMessage = eesmessage.ToString();

                if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_TIB))
                {
                    TIBInterface tibinterface = new TIBInterface();
                    tibinterface.ParentSQLHandler = this;
                    //tibinterface.SetTragetConfig();

                    tibinterface.Send(sSendMessage, eesmessage);
                }
                else if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_AMQ))
                {
                    ActiveMQInterface amqinterface = new ActiveMQInterface();
                    amqinterface.Send(sSendMessage);

                }
                else if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_RMQ))
                {
                    RocketMQInterface rmqinterface = new RocketMQInterface();
                    rmqinterface.Send(sSendMessage);
                }
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            finally
            {
            }

            return sResult;
        }


        public string SetTraceModel(byte[] baData)
        {
            string result = string.Empty;
            string histroyRawID = string.Empty;
            TraceModelData traceModelData = new TraceModelData();

            try
            {
                LinkedList llstData = new LinkedList();
                llstData.SetSerialData(baData);

                ArrayList alModuleIdList = (ArrayList)llstData[Definition.CONDITION_KEY_MODULE_ID_LIST];

                string eqpId = string.Empty;
                string moduleId = string.Empty;
                string forceRefresh = Definition.VARIABLE_N;
                string userId = string.Empty;
                string status = string.Empty;

                bool useModuleIdList = false;

                if (llstData[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    eqpId = llstData[Definition.CONDITION_KEY_EQP_ID].ToString();
                }
                if (llstData[Definition.CONDITION_KEY_MODULE_RAWID] != null)
                {
                    moduleId = llstData[Definition.CONDITION_KEY_MODULE_RAWID].ToString();
                }
                if (llstData[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    moduleId = llstData[Definition.CONDITION_KEY_MODULE_ID].ToString();
                }
                if (llstData[Definition.CONDITION_KEY_MODULE_ID_LIST] != null)
                {
                    useModuleIdList = true;
                }
                if (llstData["FORCE_REFRESH_YN"] != null)
                {
                    forceRefresh = llstData["FORCE_REFRESH_YN"].ToString();
                }
                if (llstData[Definition.CONDITION_KEY_USER_ID] != null)
                {
                    userId = llstData[Definition.CONDITION_KEY_USER_ID].ToString();
                }

                if (useModuleIdList)
                {
                    for (int i = 0; i < alModuleIdList.Count; i++)
                    {
                        histroyRawID = Convert.ToString(traceModelData.InsertRefreshHistory(eqpId, alModuleIdList[i].ToString(), forceRefresh, userId));

                        EESMessage eesmessage = new EESMessage();

                        eesmessage.ServiceID = "FDC";
                        eesmessage.Target = eqpId;
                        eesmessage.ReplySubject = string.Empty;
                        eesmessage.Tid = "0";
                        eesmessage.Source = "CLIENT.FDC";
                        eesmessage.User = userId;
                        eesmessage.EESTid = string.Empty;
                        eesmessage.Pid = string.Empty;
                        eesmessage.Type = "T";
                        eesmessage.MethodID = "SET_TRACE_MODEL";
                        //eesmessage.RefreshHistoryRawID = histroyRawID;

                        eesmessage.AddValue("eqp_id", eqpId);
                        eesmessage.AddValue("module_id", alModuleIdList[i].ToString());
                        eesmessage.AddValue("force_refresh", forceRefresh);
                        eesmessage.AddValue("refresh_hst_rawid", histroyRawID);

                        string sendMessage = eesmessage.ToString();

                        if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_TIB))
                        {
                            TIBInterface tibinterface = new TIBInterface();
                            tibinterface.ParentSQLHandler = this;

                            if (!tibinterface.Send(sendMessage, eesmessage))
                            {
                                traceModelData.UpdateRefreshHistory(histroyRawID, tibinterface.ResultMessage);
                            }
                        }
                        else if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_AMQ))
                        {
                            ActiveMQInterface amqinterface = new ActiveMQInterface();
                            if (!amqinterface.Send(sendMessage))
                            {
                                traceModelData.UpdateRefreshHistory(histroyRawID, amqinterface.ResultMessage);
                            }
                        }
                        else if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_RMQ))
                        {
                            RocketMQInterface rmqinterface = new RocketMQInterface();
                            if (!rmqinterface.Send(sendMessage))
                            {
                                traceModelData.UpdateRefreshHistory(histroyRawID, rmqinterface.ResultMessage);
                            }
                        }

                        LogHandler.LogWriteClient(LogHandler.LogType.Information, Definition.APPLICATION_NAME, sendMessage);
                    }
                }
                else
                {
                    histroyRawID = Convert.ToString(traceModelData.InsertRefreshHistory(eqpId, moduleId, forceRefresh, userId));

                    EESMessage eesmessage = new EESMessage();

                    eesmessage.ServiceID = "FDC";
                    eesmessage.Target = eqpId;
                    eesmessage.ReplySubject = string.Empty;
                    eesmessage.Tid = "0";
                    eesmessage.Source = "CLIENT.FDC";
                    eesmessage.User = userId;
                    eesmessage.EESTid = string.Empty;
                    eesmessage.Pid = string.Empty;
                    eesmessage.Type = "T";
                    eesmessage.MethodID = "SET_TRACE_MODEL";
                    //eesmessage.RefreshHistoryRawID = histroyRawID;

                    eesmessage.AddValue("eqp_id", eqpId);
                    eesmessage.AddValue("module_id", moduleId);
                    eesmessage.AddValue("force_refresh", forceRefresh);
                    eesmessage.AddValue("refresh_hst_rawid", histroyRawID);

                    string sendMessage = eesmessage.ToString();

                    if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_TIB))
                    {
                        TIBInterface tibinterface = new TIBInterface();
                        tibinterface.ParentSQLHandler = this;
                        if (!tibinterface.Send(sendMessage, eesmessage))
                        {
                            traceModelData.UpdateRefreshHistory(histroyRawID, tibinterface.ResultMessage);
                        }
                    }
                    else if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_AMQ))
                    {
                        ActiveMQInterface amqinterface = new ActiveMQInterface();
                        if (!amqinterface.Send(sendMessage))
                        {
                            traceModelData.UpdateRefreshHistory(histroyRawID, amqinterface.ResultMessage);
                        }
                    }
                    else if (_MsgBusType.Equals(Definition.TARGET_MSG_BUS_INFO_RMQ))
                    {
                        RocketMQInterface rmqinterface = new RocketMQInterface();
                        if (!rmqinterface.Send(sendMessage))
                        {
                            traceModelData.UpdateRefreshHistory(histroyRawID, rmqinterface.ResultMessage);
                        }
                    }

                    LogHandler.LogWriteClient(LogHandler.LogType.Information, Definition.APPLICATION_NAME, sendMessage);

                }
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                LogHandler.LogWriteException(Definition.APPLICATION_NAME, ex.Message, ex);
            }

            return result;
        }
    }
}
