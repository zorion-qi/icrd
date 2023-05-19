using BISTel.eSPC.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Report
{
    public class ProcessCapabilityData : DataBase
    {
        ProcessCapabilityDataCall dataCall = new ProcessCapabilityDataCall();
        public virtual DataSet GetOperationID(byte[] baData)
        {
            DataSet ds = dataCall.GetOperationID(baData);

            return ds;
        }
    }
}
