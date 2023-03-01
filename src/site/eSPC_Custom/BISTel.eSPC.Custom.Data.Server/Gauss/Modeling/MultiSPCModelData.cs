using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using BISTel.eSPC.Common;
using BISTel.eSPC.Data.Server.Gauss.Common;

namespace BISTel.eSPC.Custom.Data.Server.Gauss.Modeling
{
    public class MultiSPCModelData : BISTel.eSPC.Custom.Data.Server.Modeling.MultiSPCModelData
    {
        MultiSPCModelDataCall _dataCall = new MultiSPCModelDataCall();
        CommonData _commondata = new CommonData();
        bool _isATT = false;

        //public override DataSet GetSPCModelData(byte[] param)
        //{
        //    DataSet dsReturn = _dataCall.GetSPCModelData(param, _isATT);

        //    return dsReturn;
        //}
    }
}
