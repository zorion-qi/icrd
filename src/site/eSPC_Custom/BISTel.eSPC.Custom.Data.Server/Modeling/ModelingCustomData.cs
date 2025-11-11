using BISTel.eSPC.Common;
using BISTel.eSPC.Data.Server.Gauss.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Modeling
{
    public class ModelingCustomData : DataBase
    {

        public ModelingCustomData()
            : base("ESPC_CUSTOM")
        {
        }

        public ModelingCustomData(string dbName)
            : base("ESPC_CUSTOM")
        {
        }

        CommonData _commondata = new CommonData();
        ModelingCustomDataCall _dataCall = new ModelingCustomDataCall();

        public virtual DataSet GetTraceModelingStatusSummary(byte[] param)
        {
            return _dataCall.GetTraceModelingStatusSummary(param);
        }

        public virtual DataSet GetTraceModelingStatusDetailSummary(byte[] param)
        {
            return _dataCall.GetTraceModelingStatusDetailSummary(param);
        }

        public virtual DataSet GetTraceDataBlobCount(byte[] param)
        {
            return _dataCall.GetTraceDataBlobCount(param);
        }

        public virtual DataSet DeleteTraceModelInfo(byte[] param)
        {
            return _dataCall.DeleteTraceModelInfo(param);
        }

        public virtual DataSet GetLatestFaultTrxData(byte[] param)
        {
            return _dataCall.GetLatestFaultTrxData(param);
        }

        public virtual DataSet GetSPCModelingStatusSummary(byte[] param)
        {
            return _dataCall.GetSPCModelingStatusSummary(param);
        }

        public virtual DataSet GetSPCModelingDetailStatusSummary(byte[] param)
        {
            return _dataCall.GetSPCModelingDetailStatusSummary(param);
        }

        public virtual DataSet GetSpcContextInfo(byte[] param)
        {
            return _dataCall.GetSpcContextInfo(param);
        }

        public virtual DataSet GetSpcContextInfoByOoc(byte[] param)
        {
            return _dataCall.GetSpcContextInfoByOoc(param);
        }

        public virtual DataSet IsExistSpcModelConfigInfoByOoc(byte[] param)
        {
            return _dataCall.IsExistSpcModelConfigInfoByOoc(param);
        }

        public virtual DataSet GetSpcRuleListInfo(byte[] param)
        {
            return _dataCall.GetSpcRuleListInfo(param);
        }

        public virtual DataSet GetSPCDataCount(byte[] param)
        {
            return _dataCall.GetSPCDataCount(param);
        }

        public virtual DataSet DeleteSPCModelInfo(byte[] param)
        {
            return _dataCall.DeleteSPCModelInfo(param);
        }

        public virtual DataSet GetLatestOocTrxData(byte[] param)
        {
            return _dataCall.GetLatestOocTrxData(param);
        }

        public virtual DataSet GetTraceModelRuningSummary(byte[] param)
        {
            return _dataCall.GetTraceModelRuningSummary(param);
        }

        public virtual DataSet GetTraceModelDetailRuningSummary(byte[] param)
        {
            return _dataCall.GetTraceModelDetailRuningSummary(param);
        }

        public virtual DataSet GetTraceModelDetailLOWRuningSummary(byte[] param)
        {
            return _dataCall.GetTraceModelDetailLOWRuningSummary(param);
        }
        public virtual DataSet GetSpcModelRuningSummary_ModelConfigRawid(byte[] param)
        {
            return _dataCall.GetSpcModelRuningSummary_ModelConfigRawid(param);
        }

        public virtual DataSet GetSpcModelRuningSummary(byte[] param)
        {
            return _dataCall.GetSpcModelRuningSummary(param);
        }

        public virtual DataSet GetSpcModelDetailRuningSummary(byte[] param)
        {
            return _dataCall.GetSpcModelDetailRuningSummary(param);
        }

        public virtual DataSet GetSPCModelWaferCount(byte[] param)
        {
            return _dataCall.GetSPCModelWaferCount(param);
        }
        

        public virtual DataSet GetSpcModelDetailLOWRuningSummary(byte[] param)
        {
            return _dataCall.GetSpcModelDetailLOWRuningSummary(param);
        }

        public virtual DataSet DeleteMainSPCModelInfo(byte[] param)
        {
            return _dataCall.DeleteMainSPCModelInfo(param);
        }

        public virtual DataSet DeleteSubSPCModelInfo(byte[] param)
        {
            return _dataCall.DeleteSubSPCModelInfo(param);
        }

        public virtual DataSet DeleteMainSubSPCModelInfo(byte[] param)
        {
            return _dataCall.DeleteMainSubSPCModelInfo(param);
        }

        #region SPC Auto Calculate 
        public virtual DataSet GetSpcAutoCalculateResult(byte[] param)
        {
            return _dataCall.GetSpcAutoCalculateResult(param);
        }

        public virtual DataSet GetSpcAutoCalculateConfig(byte[] param)
        {
            return _dataCall.GetSpcAutoCalculateConfig(param);
        }

        public virtual DataSet CreateOrUpdateSpcAutoCalculateConfig(byte[] param)
        {
            return _dataCall.CreateOrUpdateSpcAutoCalculateConfig(param);
        }

        public virtual DataSet GetSpcAutoCalculateTemplateConfig(byte[] param)
        {
            return _dataCall.GetSpcAutoCalculateTemplateConfig(param);
        }

        public virtual DataSet CreateOrUpdateSpcAutoCalculateTemplateConfig(byte[] param)
        {
            return _dataCall.CreateOrUpdateSpcAutoCalculateTemplateConfig(param);
        }

        public virtual DataSet DeleteSpcAutoCalculateConfig(byte[] param)
        {
            return _dataCall.DeleteSpcAutoCalculateConfig(param);
        }

        #endregion

    }
}
