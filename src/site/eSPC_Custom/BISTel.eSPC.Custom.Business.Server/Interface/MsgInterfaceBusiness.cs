using BISTel.eSPC.Business.Server.Interface;
using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.Business.Server.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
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

                int iTimeOut = MESSAGE._TIME_OUT;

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
    }
}
