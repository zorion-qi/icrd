using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.RocketMQ;
using BISTel.eSPC.Custom.Business.Server.Common;

namespace BISTel.eSPC.Custom.Business.Server.Interface
{
    /*
     * modified by hanson 2010.09.01
     * 
     * */

    public class RocketMQInterface
    {
        private RocketMQAgent mMsgAgent = null;

        public static string _sNameServer = "";
        public static string _sGroupName = "";
        public static string _sMessageModel = "";
        public static string _sTopic = "";

        object lockobj = new object();

        private string _resultMessage = "";
        public string ResultMessage
        {
            get
            {
                return _resultMessage;
            }
        }

        public RocketMQInterface()
        {
            this.SetTragetConfig();

            this.mMsgAgent = new RocketMQAgent();
        }

        ~RocketMQInterface()
        {
            if (mMsgAgent != null)
            {
                mMsgAgent = null;
            }
        }

        public void SetTragetConfig()
        {
            try
            {
                //#RocketMQ SEND CONIFG
                InterfaceData inerfaceData = new InterfaceData();

                LinkedList condition = new LinkedList();
                condition.Add(Definition.CONDITION_KEY_TARGET_NAME, Definition.TARGET_SEND_SERVER_RMQ);

                DataSet dsRMQConfig = inerfaceData.QueryTargetConfig(condition.GetSerialData());

                foreach (DataRow row in dsRMQConfig.Tables[0].Rows)
                {
                    if (row["ITEM_TYPE"].ToString().ToUpper() == Definition.TARGET_CONFIG_ITEM_NAMESERVER)
                    {
                        _sNameServer = row["ITEM_NAME"].ToString();
                    }
                    else if (row["ITEM_TYPE"].ToString().ToUpper() == Definition.TARGET_CONFIG_ITEM_GROUPNAME)
                    {
                        _sGroupName = row["ITEM_NAME"].ToString();
                    }
                    else if (row["ITEM_TYPE"].ToString().ToUpper() == Definition.TARGET_CONFIG_ITEM_MESSAGEMODEL)
                    {
                        _sMessageModel = row["ITEM_NAME"].ToString();
                    }
                    else if (row["ITEM_TYPE"].ToString().ToUpper() == Definition.TARGET_CONFIG_ITEM_TOPIC)
                    {
                        _sTopic = row["ITEM_NAME"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite("RocketMQInterface SetTragetConfig", ex);
            }
        }

        public bool Send(string sMessage)
        {
            bool isSuccess = false;
            try
            {
                lock (lockobj)
                {
                    RocketMQAgent l_rocketmqSend = new RocketMQAgent();
                    l_rocketmqSend.Send(_sNameServer, _sGroupName, _sTopic, sMessage);
                }
                System.Diagnostics.Debug.WriteLine("Sent : Topic = " + _sTopic + ", msg = " + sMessage);
                isSuccess = true;
            }
            catch (Exception ex)
            {
                _resultMessage = ex.Message;
                LogHandler.ExceptionLogWrite("RocketMQInterface Send", ex);
            }
            return isSuccess;
        }
    }
}
