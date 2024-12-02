using BISTel.eSPC.Custom.Data.Server.Modeling;
using BISTel.eSPC.Data.Server.Gauss.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Gauss.Modeling
{
    public class ModelingCustomData : BISTel.eSPC.Custom.Data.Server.Modeling.ModelingCustomData
    {
        ModelingCustomDataCall _dataCall = new ModelingCustomDataCall();
        CommonData _commondata = new CommonData();
    }
}
