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
        bool _isATT = false;

        public virtual DataTable GetModelMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetModelMstSpc_Multi(param, useComma);
        }

        public virtual DataTable GetModelConfigMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetModelConfigMstSpc_Multi(param, useComma);
        }

        public virtual DataTable GetModelConfigOptMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetModelConfigOptMstSpc_Multi(param, useComma);
        }

        public virtual DataTable GetModelContextMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetModelContextMstSpc_Multi(param, useComma);
        }

        public virtual DataTable GetModelRuleMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetModelRuleMstSpc_Multi(param, useComma);
        }

        public virtual DataTable GetModelRuleOptMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetModelRuleOptMstSpc_Multi(param, useComma);
        }

        public virtual DataTable GetModelSuspensionMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetModelSuspensionMstSpc_Multi(param, useComma);
        }

        public virtual DataTable GetModelAutoCalcMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetModelAutoCalcMstSpc_Multi(param, useComma);
        }
        public virtual DataTable GetModelChartUdcMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetModelChartUdcMstSpc_Multi(param, useComma);
        }
        public virtual DataTable GetConfigPmRecalcMstSpc_Multi(byte[] param, bool useComma)
        {
            return _dataCall.GetConfigPmRecalcMstSpc_Multi(param, useComma);
        }
    }
}
