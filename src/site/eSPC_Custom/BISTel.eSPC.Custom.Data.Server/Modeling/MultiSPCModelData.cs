using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using BISTel.eSPC.Common;
using BISTel.eSPC.Data.Server.Gauss.Common;

namespace BISTel.eSPC.Custom.Data.Server.Modeling
{
    public class MultiSPCModelData : DataBase
    {
        MultiSPCModelDataCall _dataCall = new MultiSPCModelDataCall();
        CommonData _commondata = new CommonData();

        public virtual DataTable GetModelMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelMstSpc_Multi(param);
        }

        public virtual DataTable GetModelConfigMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelConfigMstSpc_Multi(param);
        }

        public virtual DataTable GetModelConfigOptMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelConfigOptMstSpc_Multi(param);
        }

        public virtual DataTable GetModelContextMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelContextMstSpc_Multi(param);
        }

        public virtual DataTable GetModelRuleMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelRuleMstSpc_Multi(param);
        }

        public virtual DataTable GetModelRuleOptMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelRuleOptMstSpc_Multi(param);
        }

        public virtual DataTable GetModelSuspensionMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelSuspensionMstSpc_Multi(param);
        }

        public virtual DataTable GetModelAutoCalcMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelAutoCalcMstSpc_Multi(param);
        }
        public virtual DataTable GetModelChartUdcMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetModelChartUdcMstSpc_Multi(param);
        }
        public virtual DataTable GetConfigPmRecalcMstSpc_Multi(byte[] param)
        {
            return _dataCall.GetConfigPmRecalcMstSpc_Multi(param);
        }
    }
}
