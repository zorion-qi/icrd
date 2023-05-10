using BISTel.eSPC.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Report
{
    public class MultiSPCControlChartData : DataBase
    {
        MultiSPCControlChartDataCall dataCall = new MultiSPCControlChartDataCall();
        public virtual DataSet GetSPCControlChartToDayData(byte[] baData)
        {
            DataSet ds = dataCall.GetSPCControlChartToDayData(baData);

            return ds;
        }

        public virtual DataSet GetSPCControlChartData2(byte[] baData)
        {
            DataSet ds = dataCall.GetSPCControlChartData2(baData, false);

            return ds;
        }

        public virtual DataSet GetSPCChartViewSumTempData(byte[] baData)
        {
            DataSet ds = dataCall.GetSPCChartViewSumTempData(baData);

            return ds;
        }

        public virtual DataSet GetUseNormalValuebyChartIDs(byte[] baData)
        {
            DataSet ds = dataCall.GetUseNormalValuebyChartIDs(baData);

            return ds;
        }

        public virtual DataSet GetOCAPCommentList_New(byte[] baData)
        {
            DataSet ds = dataCall.GetOCAPCommentList_New(baData);

            return ds;
        }
    }
}
