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
    public class TraceModelBiz
    {
        public bool RefreshTraceModelSpecData(byte[] baData)
        {
            bool bResult = true;
            try
            {
                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(baData);

                ArrayList messageInformData = new ArrayList();
                if (llstParam.Contains("MessageInformData"))
                {
                    messageInformData = (ArrayList)llstParam["MessageInformData"];
                }


                if (messageInformData.Count > 0)
                {
                    MsgInterfaceBusiness msgBussiness = new MsgInterfaceBusiness();
                    foreach (object obj in messageInformData)
                    {
                        LinkedList refreshInfo = (LinkedList)obj;
                        msgBussiness.SetTraceModel(refreshInfo.GetSerialData());
                    }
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
