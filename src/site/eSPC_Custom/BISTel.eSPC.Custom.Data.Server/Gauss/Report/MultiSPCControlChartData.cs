using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Gauss.Report
{
    public class MultiSPCControlChartData : BISTel.eSPC.Custom.Data.Server.Report.MultiSPCControlChartData
    {
        MultiSPCControlChartDataCall dataCall = new MultiSPCControlChartDataCall();
        public override DataSet GetSPCChartViewSumTempData(byte[] baData)
        {
            DataSet ds = dataCall.GetSPCChartViewSumTempData(baData);

            return ds;
        }

        public override DataSet GetSPCControlChartToDayData(byte[] baData)
        {
            DataSet ds = dataCall.GetSPCControlChartToDayData(baData);

            return ds;
        }
    }
}
