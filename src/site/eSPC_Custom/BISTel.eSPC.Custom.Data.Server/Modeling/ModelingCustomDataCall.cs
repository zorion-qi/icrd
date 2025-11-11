using BISTel.eSPC.Common;
using BISTel.eSPC.Data.Server.Gauss.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.DAS2;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Modeling
{
    public class ModelingCustomDataCall : DataBase
    {
        public ModelingCustomDataCall()
            : base("ESPC_CUSTOM")
        {
        }

        public ModelingCustomDataCall(string dbName)
            : base("ESPC_CUSTOM")
        {
        }

        CommonUtility _ComUtil = new CommonUtility();
        CommonData _commondata = new CommonData();


        public DataSet GetTraceModelingStatusSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);
                string groupColumn = string.Empty;
                string groupLevel = llstParam["GROUP_LEVEL"].ToString();
                sb.Append(" WITH EQP_INFO AS (                                                                                            ");
                sb.Append(" 	SELECT EQP_ID,ALIAS,MODULE_ID,EQP_MODEL,b.AREA,a.LOCATION_RAWID,a.AREA_RAWID                              ");
                sb.Append(" 	FROM EQP_MST_PP a JOIN AREA_MST_PP b ON a.AREA_RAWID =b.RAWID WHERE 1=1                                   ");
                //sb.Append(" 	FROM EQP_MST_PP a WHERE 1=1                                                                               ");

                if (Definition.CONDITION_KEY_AREA.Equals(groupLevel))
                {
                    groupColumn = groupLevel + " AS GROUP_LEVEL,AREA_RAWID AS GROUP_VALUE,";
                    groupLevel = groupLevel + ",AREA_RAWID";
                }
                else if (Definition.COL_CHAMBER.Equals(groupLevel))
                {
                    groupColumn = "EQP_ID||':'||ALIAS AS GROUP_LEVEL,EQP_MODULE_ID AS GROUP_VALUE,";
                    groupLevel = "ALIAS,EQP_ID,EQP_MODULE_ID";
                }
                else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
                {
                    groupColumn = "EQP_RECIPE_ID AS GROUP_LEVEL,EQP_RECIPE_ID AS GROUP_VALUE,";
                    groupLevel = "EQP_RECIPE_ID";
                }
                else
                {
                    groupColumn = groupLevel + " AS GROUP_LEVEL," + groupLevel + " AS GROUP_VALUE,";
                }


                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.EQP_ID IN ({0}) ", eqpId);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.MODULE_ID IN ({0}) ", moduleId);
                    }
                }

                sb.Append(" ),TRACE_MODEL_DATA AS (                                                                                       ");
                sb.Append(" SELECT                                                                                                        ");
                sb.Append(" 	a.RAWID,EQP_INFO.AREA,EQP_INFO.AREA_RAWID,EQP_INFO.EQP_MODEL,EQP_INFO.EQP_ID,                             ");
                sb.Append(" 	a.EQP_MODULE_ID,EQP_INFO.ALIAS,a.EQP_PARAM_ALIAS,                                                         ");
                sb.Append(" 	a.EQP_RECIPE_ID,a.PRODUCT_ID,a.EQP_STEP_ID,                                                               ");
                sb.Append(" 	b.INTERLOCK_YN,a.ACTIVATE_YN,UHL,USL,UCL,LCL,LSL,LHL,                                                     ");
                sb.Append(" 	UH_FAULT_LEVEL_CD,US_FAULT_LEVEL_CD,UC_FAULT_LEVEL_CD,                                                    ");
                sb.Append(" 	LC_FAULT_LEVEL_CD,LS_FAULT_LEVEL_CD,LH_FAULT_LEVEL_CD                                                     ");
                sb.Append(" FROM                                                                                                          ");
                sb.Append(" 	EQP_TRACE_SPEC_MST_FDC a                                                                                  ");
                sb.Append(" LEFT JOIN EQP_TRACE_MTSPEC_MST_FDC b                                                                          ");
                sb.Append(" ON                                                                                                            ");
                sb.Append(" 	A.RAWID = B.EQP_TRACE_SPEC_RAWID                                                                          ");
                sb.Append(" JOIN EQP_INFO ON                                                                                              ");
                sb.Append(" 	a.EQP_MODULE_ID = EQP_INFO.MODULE_ID                                                                      ");
                sb.Append(" )                                                                                                             ");
                sb.Append(" SELECT ROWNUM,* FROM (                                                                                        ");
                sb.Append(" SELECT   ").Append(groupColumn);
                sb.Append(" 	COUNT(1) CHART_COUNT,SUM(DECODE(ACTIVATE_YN,'Y',1,0)) ACTIVED_COUNT,                               ");
                sb.Append(" 	TO_CHAR(ROUND(SUM(DECODE(ACTIVATE_YN,'Y',1,0))*100/COUNT(1),2),'FM990.00')||'%' ACTIVED_RATE,SUM(DECODE(INTERLOCK_YN,'Y',1,0)) INTERLOCK_COUNT, ");
                sb.Append(" 	TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN,'Y',1,0))*100/COUNT(1),2),'FM990.00')||'%' INTERLOCK_RATE FROM TRACE_MODEL_DATA                           ");
                sb.Append(" GROUP BY ").Append(groupLevel).Append(" ORDER BY CHART_COUNT DESC )");

                dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetTraceModelingStatusDetailSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {

                llstParam.SetSerialData(param);
                sb.Append(" WITH EQP_INFO AS (                                                                                            ");
                sb.Append(" 	SELECT EQP_ID,ALIAS,MODULE_ID,EQP_MODEL,b.AREA                                                            ");
                sb.Append(" 	FROM EQP_MST_PP a JOIN AREA_MST_PP b ON a.AREA_RAWID =b.RAWID WHERE 1=1                                   ");

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.EQP_ID IN ({0}) ", eqpId);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.MODULE_ID IN ({0}) ", moduleId);
                    }
                }

                sb.Append(" ),TRACE_MODEL_DATA AS (                                                                                       ");
                sb.Append(" SELECT                                                                                                        ");
                sb.Append(" 	a.RAWID,EQP_INFO.AREA,EQP_INFO.EQP_MODEL,EQP_INFO.EQP_ID,                                                 ");
                sb.Append(" 	a.EQP_MODULE_ID,EQP_INFO.ALIAS,a.EQP_PARAM_ALIAS,                                                         ");
                sb.Append(" 	a.EQP_RECIPE_ID,a.PRODUCT_ID,a.EQP_STEP_ID,                                                               ");
                sb.Append(" 	b.INTERLOCK_YN,a.ACTIVATE_YN,NVL(b.UHL,c.UHL) UHL,NVL(b.USL,c.USL) USL,NVL(b.UCL,c.UCL) UCL,NVL(b.LCL,c.LCL) LCL,NVL(b.LSL,c.LSL) LSL,NVL(b.LHL,c.LHL) LHL,                                                     ");
                sb.Append(" 	NVL(b.UH_FAULT_LEVEL_CD,c.UH_FAULT_LEVEL_CD) UH_FAULT_LEVEL_CD,NVL(b.US_FAULT_LEVEL_CD,c.US_FAULT_LEVEL_CD) US_FAULT_LEVEL_CD,NVL(b.UC_FAULT_LEVEL_CD,c.UC_FAULT_LEVEL_CD) UC_FAULT_LEVEL_CD,                                                    ");
                sb.Append(" 	NVL(b.LC_FAULT_LEVEL_CD,c.LC_FAULT_LEVEL_CD) LC_FAULT_LEVEL_CD,NVL(b.LS_FAULT_LEVEL_CD,c.LS_FAULT_LEVEL_CD) LS_FAULT_LEVEL_CD,NVL(b.LH_FAULT_LEVEL_CD,c.LH_FAULT_LEVEL_CD) LH_FAULT_LEVEL_CD,                                                     ");
                sb.Append(" CASE WHEN TRIM(NVL(b.USL,c.USL)) IS NOT NULL AND TRIM(NVL(b.UCL,c.UCL)) IS NOT NULL AND TRIM(NVL(b.LCL,c.LCL)) IS NOT NULL AND TRIM(NVL(b.LSL,c.LSL)) IS NOT NULL THEN 'Y' ELSE 'N' END AS SPEC_YN  ");
                sb.Append(" FROM                                                                                                          ");
                sb.Append(" 	EQP_TRACE_SPEC_MST_FDC a                                                                                  ");
                sb.Append(" LEFT JOIN EQP_TRACE_MTSPEC_MST_FDC b                                                                          ");
                sb.Append(" ON                                                                                                            ");
                sb.Append(" 	A.RAWID = B.EQP_TRACE_SPEC_RAWID                                                                          ");
                sb.Append(" LEFT JOIN TRACE_PATTERN_MST_FDC c                                                                          ");
                sb.Append(" ON                                                                                                            ");
                sb.Append(" 	A.RAWID = C.EQP_TRACE_SPEC_RAWID                                                                          ");
                sb.Append(" JOIN EQP_INFO ON                                                                                              ");
                sb.Append(" 	a.EQP_MODULE_ID = EQP_INFO.MODULE_ID                                                                      ");
                sb.Append(" )                                                                                                             ");
                sb.Append(" SELECT * FROM TRACE_MODEL_DATA                                                                                ");

                if (llstParam[Definition.CONDITION_KEY_RECIPE_ID] != null)
                {
                    string recipeId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_RECIPE_ID]);
                    if (!string.IsNullOrEmpty(recipeId) && !recipeId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" WHERE EQP_RECIPE_ID In ({0}) ", recipeId);
                    }
                }

                dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetTraceDataBlobCount(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);
                sb.Append(" SELECT                                               ");
                sb.Append(" 	EQP_MODULE_ID,                                   ");
                sb.Append(" 	COUNT(1) DATA_COUNT                              ");
                sb.Append(" FROM                                                 ");
                sb.Append(" 	EQP_TRACE_TRX_FDC                                ");
                sb.Append(" WHERE                                                ");
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" EQP_MODULE_ID IN ({0}) ", moduleId);
                    }
                }
                sb.Append(" 	AND ((START_DTTS >= to_date(:vSTART_DTTS_1,'yyyy-MM-dd hh24:mi:ss' )                        ");
                sb.Append(" 		AND START_DTTS <= to_date(:vEND_DTTS_1,'yyyy-MM-dd hh24:mi:ss' ))                   ");
                sb.Append(" 		OR (START_DTTS >= to_date(:vSTART_DTTS_2,'yyyy-MM-dd hh24:mi:ss' )                    ");
                sb.Append(" 			AND END_DTTS <= to_date(:vEND_DTTS_2,'yyyy-MM-dd hh24:mi:ss' ))               ");
                sb.Append(" 			OR (END_DTTS >= to_date(:vSTART_DTTS_3,'yyyy-MM-dd hh24:mi:ss' )                ");
                sb.Append(" 				AND END_DTTS < to_date(:vEND_DTTS_3,'yyyy-MM-dd hh24:mi:ss' )))          ");
                sb.Append(" GROUP BY EQP_MODULE_ID                                    ");
                queryParam.Add("vSTART_DTTS_1", llstParam["START_DTTS"].ToString());
                queryParam.Add("vEND_DTTS_1", llstParam["END_DTTS"].ToString());
                queryParam.Add("vSTART_DTTS_2", llstParam["START_DTTS"].ToString());
                queryParam.Add("vEND_DTTS_2", llstParam["END_DTTS"].ToString());
                queryParam.Add("vSTART_DTTS_3", llstParam["START_DTTS"].ToString());
                queryParam.Add("vEND_DTTS_3", llstParam["END_DTTS"].ToString());
                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }


        public DataSet DeleteTraceModelInfo(byte[] param)
        {
            DataSet dsResult = new DataSet();
            StringBuilder sb = new StringBuilder();
            //DAS2 das = new DAS2(this.DBName);
            try
            {
                LinkedList llstData = new LinkedList();
                llstData.SetSerialData(param);
                LinkedList whereField = new LinkedList();
                if (llstData.Contains("CHART_ID"))
                {
                    ArrayList rawIdList = (ArrayList)llstData["CHART_ID"];
                    if (rawIdList.Count <= 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", "no chartId");
                        return dsResult;
                    }

                    whereField.Add(COLUMN.LAST_UPDATE_BY, llstData[Definition.CONDITION_KEY_USER_ID].ToString());
                    base.BeginTrans();

                    //插入SPEC历史记录
                    sb.Append(" INSERT INTO EQP_TRACE_SPEC_HST_FDC(RAWID,SPEC_VERSION,HST_TYPE_CD,SPEC_MST_RAWID,EQP_MODULE_ID,    ");
                    sb.Append(" PRODUCT_ID,EQP_RECIPE_ID,EQP_STEP_ID,EQP_PARAM_ALIAS,SPEC_UNIT_CD,SPEC_TYPE_CD,INPUT_TYPE_CD,      ");
                    sb.Append(" ACTIVATE_YN,IDLE_CHECK_YN,SPEC_MODEL_GROUP_RAWID,DESCRIPTION,CREATE_DTTS,CREATE_BY,                ");
                    sb.Append(" LAST_UPDATE_DTTS,LAST_UPDATE_BY,FD_TYPE_CD,AUTO_SPEC_ENABLED_YN,CTT_SPEC_RAWID)                    ");
                    sb.Append(" SELECT SEQ_EQP_TRACE_SPEC_HST_FDC.nextval,to_char(SYSDATE,'yyyy-MM-dd hh24:mi:ss.')||TO_CHAR(ROWNUM,'FM0000') SPEC_VERSION,   ");
                    sb.Append(" 'D' HST_TYPE_CD,RAWID SPEC_MST_RAWID,EQP_MODULE_ID,PRODUCT_ID,EQP_RECIPE_ID,EQP_STEP_ID,           ");
                    sb.Append(" EQP_PARAM_ALIAS,SPEC_UNIT_CD,SPEC_TYPE_CD,INPUT_TYPE_CD,ACTIVATE_YN,IDLE_CHECK_YN,                 ");
                    sb.Append(" SPEC_MODEL_GROUP_RAWID,DESCRIPTION,CREATE_DTTS,CREATE_BY,SYSDATE,:LAST_UPDATE_BY,          ");
                    sb.Append(" FD_TYPE_CD,AUTO_SPEC_ENABLED_YN,CTT_SPEC_RAWID FROM EQP_TRACE_SPEC_MST_FDC                         ");
                    string rawId = Common.CommonUtil.MakeVariablesNumberList(rawIdList);
                    sb.AppendFormat(" WHERE RAWID In ({0}) ", rawId);
                    base.Query(sb.ToString(), whereField);

                    //删除MST记录
                    base.Delete("EQP_TRACE_SPEC_MST_FDC", $"WHERE RAWID In ({rawId})", whereField);

                    //插入MTSPEC历史记录
                    sb.Clear();
                    sb.Append(" INSERT INTO EQP_TRACE_MTSPEC_HST_FDC(RAWID,SPEC_VERSION,HST_TYPE_CD,SPEC_MST_RAWID,  ");
                    sb.Append(" EQP_TRACE_SPEC_RAWID,BAND_ORDER,INTERLOCK_YN,TARGET,UHL,USL,UCL,LCL,LSL,LHL,         ");
                    sb.Append(" START_SETTLING_TIME,ACTIVATION_TIME,FAULT_RULE_X,FAULT_RULE_Y,DRIFT_ENABLED_YN,      ");
                    sb.Append(" SHIFT_ENABLED_YN,COMPOSITE,CREATE_DTTS,CREATE_BY,LAST_UPDATE_DTTS,LAST_UPDATE_BY,    ");
                    sb.Append(" DESCRIPTION,INPUT_TYPE_CD,END_SETTLING_TIME,US_FAULT_LEVEL_CD,UC_FAULT_LEVEL_CD,     ");
                    sb.Append(" LC_FAULT_LEVEL_CD,LS_FAULT_LEVEL_CD,OCAP_ENABLED)                                    ");
                    sb.Append(" SELECT SEQ_EQP_TRACE_MTSPEC_HST_FDC.nextval RAWID,to_char(SYSDATE,'yyyy-MM-dd hh24:mi:ss.')||TO_CHAR(ROWNUM,'FM0000') SPEC_VERSION,'D' HST_TYPE_CD,   ");
                    sb.Append(" EQP_TRACE_SPEC_RAWID SPEC_MST_RAWID,EQP_TRACE_SPEC_RAWID,BAND_ORDER,INTERLOCK_YN,     ");
                    sb.Append(" TARGET,UHL,USL,UCL,LCL,LSL,LHL,START_SETTLING_TIME,ACTIVATION_TIME,FAULT_RULE_X,      ");
                    sb.Append(" FAULT_RULE_Y,DRIFT_ENABLED_YN,SHIFT_ENABLED_YN,COMPOSITE,CREATE_DTTS,CREATE_BY,       ");
                    sb.Append(" SYSDATE,:LAST_UPDATE_BY,DESCRIPTION,INPUT_TYPE_CD,END_SETTLING_TIME,          ");
                    sb.Append(" US_FAULT_LEVEL_CD,UC_FAULT_LEVEL_CD,LC_FAULT_LEVEL_CD,LS_FAULT_LEVEL_CD,OCAP_ENABLED  ");
                    sb.Append(" FROM EQP_TRACE_MTSPEC_MST_FDC                                                         ");
                    sb.AppendFormat(" WHERE EQP_TRACE_SPEC_RAWID In ({0}) ", rawId);
                    base.Query(sb.ToString(), whereField);
                    //删除MTSPEC记录
                    base.Delete("EQP_TRACE_MTSPEC_MST_FDC", $"WHERE EQP_TRACE_SPEC_RAWID In ({rawId})", whereField);

                    //插入PMSPEC历史记录
                    sb.Clear();
                    sb.Append(" INSERT INTO TRACE_PATTERN_HST_FDC(RAWID,SPEC_VERSION,HST_TYPE_CD,SPEC_MST_RAWID,      ");
                    sb.Append(" EQP_TRACE_SPEC_RAWID,INTERLOCK_YN,FAULT_RULE_X,FAULT_RULE_Y,START_SETTLING_TIME,      ");
                    sb.Append(" ACTIVATION_TIME,PATTERN_DATA,CREATE_DTTS,CREATE_BY,LAST_UPDATE_DTTS,                  ");
                    sb.Append(" LAST_UPDATE_BY,DESCRIPTION,INPUT_TYPE_CD,PATTERN_TYPE_CD,END_SETTLING_TIME,UHL,       ");
                    sb.Append(" USL,UCL,LCL,LSL,LHL,DRIFT_ENABLED_YN,SHIFT_ENABLED_YN,COMPOSITE,US_FAULT_LEVEL_CD,    ");
                    sb.Append(" UC_FAULT_LEVEL_CD,LC_FAULT_LEVEL_CD,LS_FAULT_LEVEL_CD,OCAP_ENABLED)                   ");
                    sb.Append(" SELECT SEQ_TRACE_PATTERN_HST_FDC.nextval RAWID,                                       ");
                    sb.Append(" to_char(SYSDATE,'yyyy-MM-dd hh24:mi:ss.')||TO_CHAR(ROWNUM,'FM0000') SPEC_VERSION,'D' HST_TYPE_CD,                ");
                    sb.Append(" EQP_TRACE_SPEC_RAWID SPEC_MST_RAWID,EQP_TRACE_SPEC_RAWID,INTERLOCK_YN,FAULT_RULE_X,   ");
                    sb.Append(" FAULT_RULE_Y,START_SETTLING_TIME,ACTIVATION_TIME,PATTERN_DATA,CREATE_DTTS,CREATE_BY,  ");
                    sb.Append(" SYSDATE,:LAST_UPDATE_BY,DESCRIPTION,INPUT_TYPE_CD,PATTERN_TYPE_CD,            ");
                    sb.Append(" END_SETTLING_TIME,UHL,USL,UCL,LCL,LSL,LHL,DRIFT_ENABLED_YN,SHIFT_ENABLED_YN,          ");
                    sb.Append(" COMPOSITE,US_FAULT_LEVEL_CD,UC_FAULT_LEVEL_CD,LC_FAULT_LEVEL_CD,LS_FAULT_LEVEL_CD,    ");
                    sb.Append(" OCAP_ENABLED FROM TRACE_PATTERN_MST_FDC                                               ");
                    base.Query(sb.ToString(), whereField);
                    //删除PMSPEC记录
                    base.Delete("TRACE_PATTERN_MST_FDC", $"WHERE EQP_TRACE_SPEC_RAWID In ({rawId})", whereField);

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    base.Commit();
                }
            }
            catch (Exception ex)
            {
                base.RollBack();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsResult;
        }

        public DataSet GetLatestFaultTrxData(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);
                sb.Append(" SELECT * FROM (                                                                                       ");
                sb.Append(" SELECT EQP_DCP_ID,FAULT_DTTS,PRODUCT_ID,RECIPE_ID,STEP_ID,LOT_ID,SUBSTRATE_ID FROM EQP_FAULT_TRX_FDC  ");
                sb.Append(" WHERE EQP_MODULE_ID = :EQP_MODULE_ID AND EQP_PARAM_ALIAS=:EQP_PARAM_ALIAS                             ");

                if (llstParam["PRODUCT_ID"] != null && !"DEFAULT_ALL".Equals(llstParam["PRODUCT_ID"]))
                {
                    sb.Append(" AND PRODUCT_ID=:PRODUCT_ID ");
                    queryParam.Add("PRODUCT_ID", llstParam["PRODUCT_ID"]);
                }
                if (llstParam["RECIPE_ID"] != null && !"DEFAULT_ALL".Equals(llstParam["RECIPE_ID"]))
                {
                    sb.Append(" AND RECIPE_ID=:RECIPE_ID ");
                    queryParam.Add("RECIPE_ID", llstParam["RECIPE_ID"]);
                }

                if (llstParam["STEP_ID"] != null && !"DEFAULT_ALL".Equals(llstParam["STEP_ID"]))
                {
                    sb.Append(" AND STEP_ID=:STEP_ID ");
                    queryParam.Add("STEP_ID", llstParam["STEP_ID"]);
                }

                sb.Append(" ORDER BY FAULT_DTTS DESC                                                                              ");
                sb.Append(" ) WHERE ROWNUM =1                                                                                     ");
                queryParam.Add("EQP_MODULE_ID", llstParam["EQP_MODULE_ID"]);
                queryParam.Add("EQP_PARAM_ALIAS", llstParam["EQP_PARAM_ALIAS"]);
                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        //public DataSet GetSPCModelingStatusSummary(byte[] param)
        //{
        //    DataSet dsReturn = new DataSet();
        //    LinkedList llstParam = new LinkedList();
        //    StringBuilder sb = new StringBuilder();
        //    try
        //    {
        //        bool isModule = false, isRecipe = false, isUndefine = false;
        //        llstParam.SetSerialData(param);
        //        string groupColumn = string.Empty;
        //        string groupLevel = llstParam["GROUP_LEVEL"].ToString();

        //        if (Definition.CONDITION_KEY_AREA.Equals(groupLevel))
        //        {
        //            groupColumn = groupLevel + " AS GROUP_LEVEL,AREA_RAWID AS GROUP_VALUE,";
        //            groupLevel = groupLevel + ",AREA_RAWID";
        //        }
        //        else if (Definition.COL_CHAMBER.Equals(groupLevel))
        //        {
        //            isModule = true;
        //            isUndefine = true;
        //            groupColumn = "EQP_ID||':'||ALIAS AS GROUP_LEVEL,EQP_MODULE_ID AS GROUP_VALUE,";
        //            groupLevel = "ALIAS,EQP_ID,EQP_MODULE_ID";
        //        }
        //        else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
        //        {
        //            isRecipe = true;
        //            isUndefine = true;
        //            groupColumn = "EQP_RECIPE_ID AS GROUP_LEVEL,EQP_RECIPE_ID AS GROUP_VALUE,";
        //            groupLevel = "EQP_RECIPE_ID";
        //        }
        //        else if ("MODEL_GROUP".Equals(groupLevel))
        //        {
        //            isUndefine = true;
        //            groupColumn = "GROUP_NAME AS GROUP_LEVEL,GROUP_RAWID AS GROUP_VALUE,";
        //            groupLevel = "GROUP_NAME,GROUP_RAWID";
        //        }
        //        else
        //        {
        //            if (Definition.TYPE_DISPLAY_EQP_ID.Equals(groupLevel) || Definition.CONDITION_KEY_MODULE_ID.Equals(groupLevel))
        //            {
        //                isModule = true;
        //                isUndefine = true;
        //            }
        //            groupColumn = groupLevel + " AS GROUP_LEVEL," + groupLevel + " AS GROUP_VALUE,";
        //        }


        //        sb.Append(" WITH MODEL_INFO AS (                                                                          ");
        //        sb.Append(" 	SELECT A.*,B.AREA,C.GROUP_NAME FROM MODEL_MST_SPC A JOIN AREA_MST_PP B ON A.AREA_RAWID = B.RAWID       ");
        //        sb.Append(" 	LEFT JOIN MODEL_GROUP_MST_SPC C ON A.GROUP_RAWID = C.RAWID  WHERE 1=1      ");
        //        if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
        //        {
        //            string line = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
        //            if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
        //            {
        //                sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
        //            }
        //        }

        //        if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
        //        {
        //            string area = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
        //            if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
        //            {
        //                sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
        //            }
        //        }

        //        if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
        //        {
        //            string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
        //            if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
        //            {
        //                sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
        //            }
        //        }
        //        sb.Append(" ),                                                                                            ");
        //        sb.Append(" MODEL_CONFIG AS(                                                                              ");
        //        sb.Append(" 	SELECT B.*,A.AREA,A.AREA_RAWID,A.EQP_MODEL,A.SPC_MODEL_NAME,NVL(A.GROUP_NAME,'UNDEFINE') GROUP_NAME,A.GROUP_RAWID    ");
        //        sb.Append(" 	FROM MODEL_INFO A JOIN MODEL_CONFIG_MST_SPC B ON A.RAWID = B.MODEL_RAWID                  ");
        //        sb.Append(" ),                                                                                            ");
        //        sb.Append(" GROUP_ITEM AS(                                                                                ");
        //        sb.Append(" 	SELECT A.AREA_RAWID,A.AREA,A.EQP_MODEL,A.GROUP_NAME,A.GROUP_RAWID,                      ");
        //        if (isModule || llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
        //        {
        //            sb.Append(" 	C.EQP_ID,C.MODULE_ID EQP_MODULE_ID,C.ALIAS,                      ");
        //        }
        //        if (isRecipe)
        //        {
        //            sb.Append(" 	B.CONTEXT_VALUE EQP_RECIPE_ID,                          ");
        //        }
        //        sb.Append(" 	A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,A.MAIN_YN,A.INTERLOCK_YN,                          ");
        //        sb.Append(" 	A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC                            ");
        //        sb.Append(" 	FROM MODEL_CONFIG A JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID        ");

        //        if (isModule || llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
        //        {
        //            sb.Append(" 	AND B.CONTEXT_KEY IN ('EQP_ID','MODULE_ID')              ");
        //            sb.Append(" 	JOIN EQP_MST_PP C ON DECODE(B.CONTEXT_KEY,'EQP_ID',C.EQP_ID,C.MODULE_ID)=B.CONTEXT_VALUE  ");

        //            if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
        //            {
        //                string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
        //                if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
        //                {
        //                    sb.AppendFormat(" AND C.EQP_ID IN ({0}) ", eqpId);
        //                }
        //            }
        //            if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
        //            {
        //                string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
        //                if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
        //                {
        //                    sb.AppendFormat(" AND C.MODULE_ID IN ({0}) ", moduleId);
        //                }
        //            }
        //        }

        //        if (isRecipe)
        //        {
        //            sb.Append(" 	AND B.CONTEXT_KEY IN ('RECIPE_ID')              ");
        //        }

        //        sb.Append(" 	GROUP BY A.AREA_RAWID,A.AREA,A.EQP_MODEL, A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,         ");
        //        sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,               ");
        //        sb.Append(" 	A.LOWER_SPEC,A.GROUP_NAME,A.GROUP_RAWID                     ");
        //        if (isModule || llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
        //        {
        //            sb.Append(" 	,C.EQP_ID, C.MODULE_ID,C.ALIAS                      ");
        //        }
        //        if (isRecipe)
        //        {
        //            sb.Append(" 	,B.CONTEXT_VALUE              ");
        //        }
        //        sb.Append(" )                                                                                            ");

        //        if (isUndefine)
        //        {
        //            sb.Append(" ,OTHER_ITEM AS(                                                                                ");
        //            sb.Append(" 	SELECT A.AREA_RAWID,A.AREA,A.EQP_MODEL,A.GROUP_NAME,A.GROUP_RAWID,                        ");
        //            if (isModule || llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
        //            {
        //                sb.Append(" 	'UNDEFINE' EQP_ID,'UNDEFINE' MODULE_ID,'UNDEFINE' ALIAS,                              ");
        //            }
        //            if (isRecipe)
        //            {
        //                sb.Append(" 	'UNDEFINE' EQP_RECIPE_ID,              ");
        //            }
        //            sb.Append(" 	A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,                                                   ");
        //            sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC   ");
        //            sb.Append(" 	FROM MODEL_CONFIG A JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID        ");
        //            if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
        //            {
        //                sb.Append(" 	AND B.CONTEXT_KEY IN ('EQP_ID','MODULE_ID')              ");
        //                sb.Append(" 	JOIN EQP_MST_PP C ON DECODE(B.CONTEXT_KEY,'EQP_ID',C.EQP_ID,C.MODULE_ID)=B.CONTEXT_VALUE  ");

        //                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
        //                {
        //                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
        //                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
        //                    {
        //                        sb.AppendFormat(" AND C.EQP_ID IN ({0}) ", eqpId);
        //                    }
        //                }
        //                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
        //                {
        //                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
        //                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
        //                    {
        //                        sb.AppendFormat(" AND C.MODULE_ID IN ({0}) ", moduleId);
        //                    }
        //                }
        //            }

        //            sb.Append(" 	WHERE B.MODEL_CONFIG_RAWID NOT IN (SELECT RAWID FROM GROUP_ITEM)                          ");
        //            sb.Append(" 	GROUP BY A.AREA_RAWID,A.AREA,A.EQP_MODEL, A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,         ");
        //            sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC,   ");
        //            sb.Append(" 	A.GROUP_NAME,A.GROUP_RAWID                                                                ");
        //            sb.Append(" ),                                                                                            ");
        //            sb.Append(" FINAL_DATA AS (                                                                               ");
        //            sb.Append(" SELECT * FROM GROUP_ITEM                                                                      ");
        //            sb.Append(" UNION ALL                                                                                     ");
        //            sb.Append(" SELECT * FROM OTHER_ITEM                                                                      ");
        //            sb.Append(" )                                                                                             ");
        //        }
        //        sb.Append(" SELECT ROWNUM,* FROM (                                                                                        ");
        //        sb.Append(" SELECT   ").Append(groupColumn);
        //        sb.Append(" 	COUNT(1) CHART_COUNT,SUM(DECODE(ACTIVATION_YN,'Y',1,0)) ACTIVED_COUNT,                               ");
        //        sb.Append(" 	TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN,'Y',1,0))*100/COUNT(1),2),'FM990.00')||'%' ACTIVED_RATE,SUM(DECODE(INTERLOCK_YN,'Y',1,0)) INTERLOCK_COUNT, ");
        //        sb.Append(" 	TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN,'Y',1,0))*100/COUNT(1),2),'FM990.00')||'%' INTERLOCK_RATE FROM                           ");
        //        if (isUndefine)
        //        {
        //            sb.Append(" FINAL_DATA ");
        //        }
        //        else
        //        {
        //            sb.Append(" GROUP_ITEM ");
        //        }
        //        sb.Append(" GROUP BY ").Append(groupLevel).Append(" ORDER BY CHART_COUNT DESC )");
        //        dsReturn = this.Query(sb.ToString(), null);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
        //    }

        //    return dsReturn;
        //}

        public DataSet GetSPCModelingStatusSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            try
            {
                llstParam.SetSerialData(param);
                string groupLevel = llstParam["GROUP_LEVEL"].ToString();
                if (Definition.CONDITION_KEY_AREA.Equals(groupLevel))
                {
                    dsReturn = this.GetSPCModelingStatusSummaryGroupByArea(param);
                }
                else if (Definition.COL_CHAMBER.Equals(groupLevel))
                {
                    dsReturn = this.GetSPCModelingStatusSummaryGroupByChamber(param);
                }
                else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
                {
                    dsReturn = this.GetSPCModelingStatusSummaryGroupByRecipe(param);
                }
                else if ("MODEL_GROUP".Equals(groupLevel))
                {
                    dsReturn = this.GetSPCModelingStatusSummaryGroupByModelGroup(param);
                }
                else if (Definition.TYPE_DISPLAY_EQP_ID.Equals(groupLevel))
                {
                    dsReturn = this.GetSPCModelingStatusSummaryGroupByEqp(param);
                }
                else if (Definition.CONDITION_KEY_EQP_MODEL.Equals(groupLevel))
                {
                    dsReturn = this.GetSPCModelingStatusSummaryGroupByEqpModel(param);
                }
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSPCModelingStatusSummaryGroupByArea(byte[] param, string contextType = "MODULE_ID")
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);

                sb.Append("SELECT * FROM ( ");
                sb.Append(" SELECT AREA AS GROUP_LEVEL, A.AREA_RAWID AS GROUP_VALUE, COUNT(1) CHART_COUNT,                                        ");
                sb.Append("        SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) ACTIVED_COUNT,                                                         ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) * 100 / COUNT(1),2), 'FM990.00') || '%' ACTIVED_RATE,    ");
                sb.Append("        SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) INTERLOCK_COUNT,                                                        ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' INTERLOCK_RATE   ");
                sb.Append("   FROM MODEL_MST_SPC A JOIN AREA_MST_PP B ON A.AREA_RAWID = B.RAWID                                                 ");
                sb.Append("   JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID                                                            ");
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID        ");
                    if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID' JOIN EQP_MST_PP E ON E.MODULE_ID=D.CONTEXT_VALUE  ");
                    }
                    else
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID' JOIN EQP_MST_PP E ON E.EQP_ID=D.CONTEXT_VALUE  ");
                    }

                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                    {
                        string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                        if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                        if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                        }
                    }
                }
                sb.Append("  WHERE 1 = 1                                                                                                        ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                sb.Append("  GROUP BY AREA, A.AREA_RAWID                                                                                          ");
                sb.Append(" )WHERE CHART_COUNT >0 ");

                dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSPCModelingStatusSummaryGroupByEqpModel(byte[] param, string contextType = "MODULE_ID")
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);
                sb.Append("SELECT * FROM ( ");
                sb.Append(" SELECT A.EQP_MODEL AS GROUP_LEVEL, A.EQP_MODEL AS GROUP_VALUE, COUNT(1) CHART_COUNT,                                    ");
                sb.Append("        SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) ACTIVED_COUNT,                                                         ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) * 100 / COUNT(1),2), 'FM990.00') || '%' ACTIVED_RATE,    ");
                sb.Append("        SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) INTERLOCK_COUNT,                                                        ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' INTERLOCK_RATE   ");
                sb.Append("   FROM MODEL_MST_SPC A JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID                                       ");
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID        ");
                    if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID' JOIN EQP_MST_PP E ON E.MODULE_ID=D.CONTEXT_VALUE  ");
                    }
                    else
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID' JOIN EQP_MST_PP E ON E.EQP_ID=D.CONTEXT_VALUE  ");
                    }

                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                    {
                        string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                        if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                        if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                        }
                    }
                }
                sb.Append("  WHERE 1 = 1                                                                                                        ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                sb.Append("  GROUP BY A.EQP_MODEL                                                                                          ");
                sb.Append(" )WHERE CHART_COUNT >0 ");

                dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSPCModelingStatusSummaryGroupByEqp(byte[] param, string contextType = "MODULE_ID")
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                bool hasUndefine = true;
                llstParam.SetSerialData(param);
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    hasUndefine = false;
                sb.Append("SELECT * FROM ( ");
                if (hasUndefine)
                {
                    sb.Append(" SELECT 'UNDEFINE' AS GROUP_LEVEL, 'UNDEFINE' AS GROUP_VALUE, COUNT(1) CHART_COUNT,                                                ");
                    sb.Append("        SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) ACTIVED_COUNT,                                                                       ");
                    sb.Append("        TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' ACTIVED_RATE,                 ");
                    sb.Append("        SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) INTERLOCK_COUNT,                                                                      ");
                    sb.Append("        TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' INTERLOCK_RATE                 ");
                    sb.Append("   FROM MODEL_MST_SPC A JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID                                                     ");
                    sb.Append("  WHERE 1 = 1                                                                                                                      ");
                    if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                    {
                        string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                        if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                    {
                        string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                        if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                    {
                        string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                        if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                        }
                    }

                    sb.Append("    AND C.RAWID NOT IN (SELECT C.RAWID FROM MODEL_MST_SPC A                                                                        ");
                    sb.Append("                          JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID   ");
                    sb.Append("   JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID                                   ");
                    if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID'  ");
                    }
                    else
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID'     ");
                    }
                    sb.Append("   JOIN EQP_MST_PP E ON E.MODULE_ID = D.CONTEXT_VALUE   WHERE 1 = 1                                                                            ");
                    if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                    {
                        string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                        if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                    {
                        string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                        if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                    {
                        string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                        if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                        }
                    }

                    sb.Append(" ) ");

                    sb.Append(" UNION ALL                                                                                                                         ");
                }

                sb.Append(" SELECT EQP_ID AS GROUP_LEVEL, EQP_ID AS GROUP_VALUE, COUNT(1) CHART_COUNT,                                     ");
                sb.Append("        SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) ACTIVED_COUNT,                                                                       ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' ACTIVED_RATE,                 ");
                sb.Append("        SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) INTERLOCK_COUNT,                                                                      ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' INTERLOCK_RATE                 ");
                sb.Append("   FROM MODEL_MST_SPC A JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID                                                     ");
                sb.Append("   JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID                                   ");
                if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                {
                    sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID'  ");
                }
                else
                {
                    sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID'     ");
                }
                sb.Append("   JOIN EQP_MST_PP E ON E.MODULE_ID = D.CONTEXT_VALUE                                                                              ");
                sb.Append("  WHERE 1 = 1                                                                               ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                    }
                }

                sb.Append("  GROUP BY EQP_ID                                                                                                ");
                sb.Append(" )WHERE CHART_COUNT >0 ");
                dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }


        public DataSet GetSPCModelingStatusSummaryGroupByChamber(byte[] param, string contextType = "MODULE_ID")
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                bool hasUndefine = true;
                llstParam.SetSerialData(param);
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    hasUndefine = false;
                sb.Append("SELECT * FROM ( ");
                if (hasUndefine)
                {
                    sb.Append(" SELECT 'UNDEFINE' AS GROUP_LEVEL, 'UNDEFINE' AS GROUP_VALUE, COUNT(1) CHART_COUNT,                                                ");
                    sb.Append("        SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) ACTIVED_COUNT,                                                                       ");
                    sb.Append("        TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' ACTIVED_RATE,                 ");
                    sb.Append("        SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) INTERLOCK_COUNT,                                                                      ");
                    sb.Append("        TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' INTERLOCK_RATE                 ");
                    sb.Append("   FROM MODEL_MST_SPC A JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID                                                     ");
                    sb.Append("  WHERE 1 = 1                                                                                                                      ");
                    if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                    {
                        string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                        if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                    {
                        string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                        if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                    {
                        string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                        if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                        }
                    }

                    sb.Append("    AND C.RAWID NOT IN (SELECT C.RAWID FROM MODEL_MST_SPC A                                                                        ");
                    sb.Append("                          JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID    ");
                    sb.Append("   JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID                                   ");
                    if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID'  ");
                    }
                    else
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID'     ");
                    }
                    sb.Append("   JOIN EQP_MST_PP E ON E.MODULE_ID = D.CONTEXT_VALUE   WHERE 1 = 1                                                                            ");
                    if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                    {
                        string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                        if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                    {
                        string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                        if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                    {
                        string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                        if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                        }
                    }

                    sb.Append(" ) ");

                    sb.Append(" UNION ALL                                                                                                                         ");
                }

                sb.Append(" SELECT EQP_ID || ':' || ALIAS AS GROUP_LEVEL, MODULE_ID AS GROUP_VALUE, COUNT(1) CHART_COUNT,                                     ");
                sb.Append("        SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) ACTIVED_COUNT,                                                                       ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' ACTIVED_RATE,                 ");
                sb.Append("        SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) INTERLOCK_COUNT,                                                                      ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' INTERLOCK_RATE                 ");
                sb.Append("   FROM MODEL_MST_SPC A JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID                                                     ");
                sb.Append("   JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID                                   ");
                if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                {
                    sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID'  ");
                }
                else
                {
                    sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID'     ");
                }
                sb.Append("   JOIN EQP_MST_PP E ON E.MODULE_ID = D.CONTEXT_VALUE                                                                              ");
                sb.Append("  WHERE 1 = 1                                                                               ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                    }
                }

                sb.Append("  GROUP BY ALIAS, EQP_ID, MODULE_ID                                                                                                ");
                sb.Append(" )WHERE CHART_COUNT >0 ");
                dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSPCModelingStatusSummaryGroupByRecipe(byte[] param, string contextType = "MODULE_ID")
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);
                sb.Append("SELECT * FROM ( ");
                sb.Append(" SELECT 'UNDEFINE' AS GROUP_LEVEL, 'UNDEFINE' AS GROUP_VALUE, COUNT(1) CHART_COUNT,                                                ");
                sb.Append("        SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) ACTIVED_COUNT,                                                                       ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' ACTIVED_RATE,                 ");
                sb.Append("        SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) INTERLOCK_COUNT,                                                                      ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' INTERLOCK_RATE                 ");
                sb.Append("   FROM MODEL_MST_SPC A JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID                                                     ");
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID        ");
                    if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID' JOIN EQP_MST_PP E ON E.MODULE_ID=D.CONTEXT_VALUE  ");
                    }
                    else
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID' JOIN EQP_MST_PP E ON E.EQP_ID=D.CONTEXT_VALUE  ");
                    }

                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                    {
                        string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                        if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                        if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                        }
                    }
                }

                sb.Append("  WHERE 1 = 1                                                                                                                      ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }

                sb.Append("    AND C.RAWID NOT IN (SELECT C.RAWID FROM MODEL_MST_SPC A                                                                        ");
                sb.Append("      JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID    ");
                sb.Append("      JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID AND D.CONTEXT_KEY = 'RECIPE_ID'  WHERE 1 = 1  ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }

                sb.Append(" ) ");

                sb.Append(" UNION ALL                                                                                                                         ");

                sb.Append(" SELECT CONTEXT_VALUE AS GROUP_LEVEL, CONTEXT_VALUE AS GROUP_VALUE, COUNT(1) CHART_COUNT,                                     ");
                sb.Append("        SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) ACTIVED_COUNT,                                                                       ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' ACTIVED_RATE,                 ");
                sb.Append("        SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) INTERLOCK_COUNT,                                                                      ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' INTERLOCK_RATE                 ");
                sb.Append("   FROM MODEL_MST_SPC A JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID                                                     ");
                sb.Append("   JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID AND D.CONTEXT_KEY = 'RECIPE_ID'                                  ");
                sb.Append("  WHERE 1 = 1                                                                               ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" AND C.RAWID IN (SELECT C.RAWID FROM MODEL_CONFIG_MST_SPC C JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID        ");
                    if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID' JOIN EQP_MST_PP E ON E.MODULE_ID=D.CONTEXT_VALUE  ");
                    }
                    else
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID' JOIN EQP_MST_PP E ON E.EQP_ID=D.CONTEXT_VALUE  ");
                    }

                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                    {
                        string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                        if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                        if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                        }
                    }
                    sb.Append(" ) ");
                }


                sb.Append("  GROUP BY CONTEXT_VALUE                                                                                                ");
                sb.Append(" )WHERE CHART_COUNT >0 ");
                dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSPCModelingStatusSummaryGroupByModelGroup(byte[] param, string contextType = "MODULE_ID")
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);
                sb.Append("SELECT * FROM ( ");
                sb.Append(" SELECT NVL(GROUP_NAME,'UNDEFINE') AS GROUP_LEVEL, GROUP_RAWID AS GROUP_VALUE, COUNT(1) CHART_COUNT,                ");
                sb.Append("        SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) ACTIVED_COUNT,                                                        ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(ACTIVATION_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' ACTIVED_RATE,  ");
                sb.Append("        SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) INTERLOCK_COUNT,                                                       ");
                sb.Append("        TO_CHAR(ROUND(SUM(DECODE(INTERLOCK_YN, 'Y', 1, 0)) * 100 / COUNT(1), 2), 'FM990.00') || '%' INTERLOCK_RATE  ");
                sb.Append("   FROM MODEL_MST_SPC A LEFT JOIN MODEL_GROUP_MST_SPC B ON A.GROUP_RAWID = B.RAWID                                  ");
                sb.Append("   JOIN MODEL_CONFIG_MST_SPC C ON A.RAWID = C.MODEL_RAWID                                                           ");
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID        ");
                    if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID' JOIN EQP_MST_PP E ON E.MODULE_ID=D.CONTEXT_VALUE  ");
                    }
                    else
                    {
                        sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID' JOIN EQP_MST_PP E ON E.EQP_ID=D.CONTEXT_VALUE  ");
                    }

                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                    {
                        string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                        if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                        }
                    }

                    if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                        if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                        }
                    }
                }
                sb.Append("  WHERE 1 = 1                                                                ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                sb.Append("  GROUP BY GROUP_NAME, GROUP_RAWID                                                                                  ");
                sb.Append(" )WHERE CHART_COUNT >0 ");
                dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSPCModelingDetailStatusSummary(byte[] param, string contextType = "MODULE_ID")
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                bool isFullMatching = true, isRecipe = false;
                llstParam.SetSerialData(param);
                string groupColumn = string.Empty;
                string groupLevel = llstParam["GROUP_LEVEL"].ToString();

                sb.Append(" WITH MODEL_INFO AS (                                                                          ");
                sb.Append(" 	SELECT A.*,B.AREA,C.GROUP_NAME FROM MODEL_MST_SPC A JOIN AREA_MST_PP B ON A.AREA_RAWID = B.RAWID       ");
                sb.Append(" 	LEFT JOIN MODEL_GROUP_MST_SPC C ON A.GROUP_RAWID = C.RAWID  WHERE 1=1       ");



                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_RECIPE_ID] != null)
                {
                    isRecipe = true;
                }

                if (llstParam["GROUP_RAWID"] != null)
                {
                    bool isContainUndefine = false;
                    ArrayList groupArray = (ArrayList)llstParam["GROUP_RAWID"];

                    if (groupArray.Contains("UNDEFINE"))
                    {
                        isContainUndefine = true;
                        groupArray.Remove("UNDEFINE");
                    }
                    StringBuilder groupWhere = new StringBuilder();
                    if (groupArray.Count > 0)
                    {
                        string group = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam["GROUP_RAWID"]);
                        groupWhere.AppendFormat(" A.GROUP_RAWID IN ({0}) ", group);
                    }

                    if (isContainUndefine)
                    {
                        if (groupWhere.Length > 0)
                        {
                            groupWhere.Append(" OR ");
                        }

                        groupWhere.Append(" TRIM(A.GROUP_RAWID) IS NULL ");
                    }

                    sb.AppendFormat("AND ( {0} )", groupWhere);
                }
                sb.Append(" ),                                                                                            ");
                sb.Append(" MODEL_CONFIG AS(                                                                              ");
                sb.Append(" 	SELECT B.*,A.AREA,A.AREA_RAWID,A.EQP_MODEL,A.SPC_MODEL_NAME,NVL(A.GROUP_NAME,'UNDEFINE') GROUP_NAME,A.GROUP_RAWID    ");
                sb.Append(" 	FROM MODEL_INFO A JOIN MODEL_CONFIG_MST_SPC B ON A.RAWID = B.MODEL_RAWID                  ");
                if (isRecipe)
                {
                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        sb.Append(" WHERE B.RAWID IN (SELECT C.RAWID FROM MODEL_CONFIG_MST_SPC C JOIN MODEL_CONTEXT_MST_SPC D ON C.RAWID = D.MODEL_CONFIG_RAWID        ");
                        if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                        {
                            sb.Append(" 	AND D.CONTEXT_KEY = 'MODULE_ID' JOIN EQP_MST_PP E ON E.MODULE_ID=D.CONTEXT_VALUE  ");
                        }
                        else
                        {
                            sb.Append(" 	AND D.CONTEXT_KEY = 'EQP_ID' JOIN EQP_MST_PP E ON E.EQP_ID=D.CONTEXT_VALUE  ");
                        }

                        if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                        {
                            string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                            if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                            {
                                sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                            }
                        }

                        if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                        {
                            string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                            if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                            {
                                sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                            }
                        }
                        sb.Append(" ) ");
                    }
                }
                sb.Append(" ),                                                                                            ");
                sb.Append(" DETAIL_CONFIG AS(                                                                             ");
                sb.Append(" SELECT A.RAWID,B.CONTEXT_KEY,B.CONTEXT_VALUE FROM  MODEL_CONFIG A JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID ");
                
                if (isRecipe)
                {
                    sb.Append(" AND B.CONTEXT_KEY ='RECIPE_ID' ");
                }
                else
                {
                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        sb.Append(" 	AND B.CONTEXT_KEY IN ('EQP_ID','MODULE_ID')              ");
                    }
                }
                sb.Append(" ),                                                                                            ");
                sb.Append(" GROUP_ITEM AS(                                                                              ");
                sb.Append(" 	SELECT A.RAWID    ");
                if (!isRecipe)
                {
                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        sb.Append(" 	,B.EQP_ID,B.MODULE_ID EQP_MODULE_ID,B.ALIAS                      ");
                    }
                }
                sb.Append(" 	FROM DETAIL_CONFIG A      ");


                if (isRecipe)
                {
                    string recipeId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_RECIPE_ID]);
                    if (!string.IsNullOrEmpty(recipeId) && !recipeId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" WHERE A.CONTEXT_KEY = 'RECIPE_ID' AND A.CONTEXT_VALUE In ({0}) ", recipeId);
                    }

                    if (!recipeId.Contains("UNDEFINE"))
                    {
                        isFullMatching = false;
                    }
                }
                else
                {
                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        sb.Append(" 	JOIN EQP_MST_PP B ON   ");
                        if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                        {
                            sb.Append(" 	B.MODULE_ID=A.CONTEXT_VALUE  ");
                        }
                        else
                        {
                            sb.Append(" 	B.EQP_ID=A.CONTEXT_VALUE  ");
                        }
                        if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                        {
                            string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                            if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                            {
                                sb.AppendFormat(" AND B.EQP_ID IN ({0}) ", eqpId);
                            }
                            if (!eqpId.Contains("UNDEFINE"))
                            {
                                isFullMatching = false;
                            }
                        }

                        if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                        {
                            string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                            if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                            {
                                sb.AppendFormat(" AND B.MODULE_ID IN ({0}) ", moduleId);
                            }

                            if (!moduleId.Contains("UNDEFINE"))
                            {
                                isFullMatching = false;
                            }
                        }
                    }
                }


                sb.Append(" ),                                                                                            ");


                sb.Append(" GROUP_FINALL_ITEM AS(                                                                         ");
                sb.Append(" 	SELECT A.AREA_RAWID,A.MODEL_RAWID,A.AREA,A.EQP_MODEL,A.GROUP_NAME,A.GROUP_RAWID,          ");
                sb.Append(" 	A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,A.MAIN_YN,A.INTERLOCK_YN,                          ");
                sb.Append(" 	A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC,                           ");

                sb.Append("     ' ' AS CONTEXT_INFO,                              ");
                sb.Append("     ' ' AS RULE_INFO                     ");


                //sb.Append("     LISTAGG(DISTINCT b.CONTEXT_KEY || ':' || b.CONTEXT_VALUE ,                                ");
                //sb.Append("     ',') WITHIN GROUP ( ORDER BY b.CONTEXT_KEY) AS CONTEXT_INFO,                              ");
                //sb.Append("     LISTAGG(DISTINCT D.SPC_RULE_NO || ':' || D.OCAP_LIST,                                     ");
                //sb.Append("     ',') WITHIN GROUP ( ORDER BY D.SPC_RULE_NO, D.OCAP_LIST) AS RULE_INFO                     ");

                sb.Append(" 	FROM MODEL_CONFIG A         ");
                //sb.Append(" 	JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID        ");
                sb.Append(" 	JOIN GROUP_ITEM C ON A.RAWID = C.RAWID                                       ");
                //sb.Append(" 	JOIN MODEL_RULE_MST_SPC D ON A.RAWID = D.MODEL_CONFIG_RAWID                               ");

                sb.Append(" 	GROUP BY A.AREA_RAWID,A.MODEL_RAWID,A.AREA,A.EQP_MODEL, A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,         ");
                sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,               ");
                sb.Append(" 	A.LOWER_SPEC,A.GROUP_NAME,A.GROUP_RAWID                     ");
                sb.Append(" )                                                                                            ");
                if (isFullMatching)
                {
                    sb.Append(" ,OTHER_ITEM AS(                                                                               ");
                    sb.Append(" 	SELECT A.AREA_RAWID,A.MODEL_RAWID,A.AREA,A.EQP_MODEL,A.GROUP_NAME,A.GROUP_RAWID,                        ");
                    sb.Append(" 	A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,                                                   ");
                    sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC,  ");


                    sb.Append(" 	' ' AS CONTEXT_INFO,                             ");
                    sb.Append(" 	' ' AS RULE_INFO                                         ");

                    //sb.Append(" 	LISTAGG(DISTINCT B.CONTEXT_KEY || ':' || B.CONTEXT_VALUE ,                                ");
                    //sb.Append(" 	',') WITHIN GROUP (  ORDER BY B.CONTEXT_KEY) AS CONTEXT_INFO,                             ");
                    //sb.Append(" 	LISTAGG(DISTINCT C.SPC_RULE_NO || ':' || C.OCAP_LIST, ',') WITHIN GROUP (                 ");
                    //sb.Append(" 	ORDER BY C.SPC_RULE_NO, C.OCAP_LIST) AS RULE_INFO                                         ");
                    sb.Append(" 	FROM MODEL_CONFIG A         ");
                    //sb.Append(" 	JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID        ");
                    //sb.Append(" 	JOIN MODEL_RULE_MST_SPC C ON A.RAWID = C.MODEL_CONFIG_RAWID                               ");
                    sb.Append(" 	WHERE A.RAWID NOT IN (SELECT A.RAWID FROM DETAIL_CONFIG A                    ");
                    if (Definition.COL_CHAMBER.Equals(groupLevel) || Definition.TYPE_DISPLAY_EQP_ID.Equals(groupLevel))
                    {
                        sb.Append(" JOIN EQP_MST_PP B ON ");
                        if (Definition.CONDITION_KEY_MODULE_ID.Equals(contextType))
                        {
                            sb.Append(" 	B.MODULE_ID=A.CONTEXT_VALUE  ");
                        }
                        else
                        {
                            sb.Append(" 	E.EQP_ID=A.CONTEXT_VALUE  ");
                        }
                    }
                    sb.Append(" ) ");
                    sb.Append(" 	GROUP BY A.AREA_RAWID,A.MODEL_RAWID,A.AREA,A.EQP_MODEL, A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,         ");
                    sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC,  ");
                    sb.Append(" 	A.GROUP_NAME,A.GROUP_RAWID                                                                ");
                    sb.Append(" ),                                                                                            ");
                    sb.Append(" FINAL_DATA AS (                                                                               ");
                    sb.Append(" SELECT * FROM GROUP_FINALL_ITEM                                                               ");
                    sb.Append(" UNION ALL                                                                                     ");
                    sb.Append(" SELECT * FROM OTHER_ITEM                                                                      ");
                    sb.Append(" )                                                                                             ");

                    sb.Append(" SELECT FINAL_DATA.*,CASE WHEN TRIM(UPPER_SPEC) IS NOT NULL AND TRIM(RAW_UCL) IS NOT NULL AND TRIM(RAW_LCL) IS NOT NULL AND TRIM(LOWER_SPEC) IS NOT NULL THEN 'Y' ELSE 'N' END AS SPEC_YN  ");
                    sb.Append(" FROM FINAL_DATA                                                                      ");
                }
                else
                {
                    sb.Append(" SELECT GROUP_FINALL_ITEM.*,CASE WHEN TRIM(UPPER_SPEC) IS NOT NULL AND TRIM(RAW_UCL) IS NOT NULL AND TRIM(RAW_LCL) IS NOT NULL AND TRIM(LOWER_SPEC) IS NOT NULL THEN 'Y' ELSE 'N' END AS SPEC_YN  ");
                    sb.Append(" FROM GROUP_FINALL_ITEM                                                                      ");
                }
                dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSPCDataCount(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                string modelConfigRawid = string.Empty;
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);
                sb.Append(" SELECT MODEL_CONFIG_RAWID,SUM(DATA_COUNT)DATA_COUNT FROM (                                               ");
                sb.Append(" SELECT MODEL_CONFIG_RAWID,SUM(A.SAMPLE_COUNT) DATA_COUNT FROM DATA_TRX_SPC A  JOIN MODEL_CONFIG_MST_SPC B ON A.MODEL_CONFIG_RAWID=B.RAWID    ");
                sb.Append(" WHERE  1=1                                              ");
                if (llstParam["MODEL_CONFIG_RAWID"] != null)
                {
                    modelConfigRawid = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam["MODEL_CONFIG_RAWID"]);
                }

                if (!string.IsNullOrEmpty(modelConfigRawid) && !modelConfigRawid.Equals(Definition.VARIABLE_ALL))
                {
                    sb.AppendFormat(" AND MODEL_CONFIG_RAWID IN ({0}) ", modelConfigRawid);
                }
                sb.Append(" 	AND ((SPC_START_DTTS >= to_date(:vSTART_DTTS_1,'yyyy-MM-dd hh24:mi:ss' )                        ");
                sb.Append(" 		AND SPC_START_DTTS <= to_date(:vEND_DTTS_1,'yyyy-MM-dd hh24:mi:ss' ))                   ");
                sb.Append(" 		OR (SPC_START_DTTS >= to_date(:vSTART_DTTS_2,'yyyy-MM-dd hh24:mi:ss' )                    ");
                sb.Append(" 			AND SPC_END_DTTS <= to_date(:vEND_DTTS_2,'yyyy-MM-dd hh24:mi:ss' ))               ");
                sb.Append(" 			OR (SPC_END_DTTS >= to_date(:vSTART_DTTS_3,'yyyy-MM-dd hh24:mi:ss' )                ");
                sb.Append(" 				AND SPC_END_DTTS < to_date(:vEND_DTTS_3,'yyyy-MM-dd hh24:mi:ss' )))          ");
                sb.Append(" GROUP BY MODEL_CONFIG_RAWID                                    ");
                sb.Append(" UNION ALL                                               ");
                sb.Append(" SELECT MODEL_CONFIG_RAWID,COUNT(1) DATA_COUNT  FROM DATA_TEMP_TRX_SPC A  JOIN MODEL_CONFIG_MST_SPC B ON A.MODEL_CONFIG_RAWID=B.RAWID           ");
                sb.Append(" WHERE 1=1                                               ");
                if (!string.IsNullOrEmpty(modelConfigRawid) && !modelConfigRawid.Equals(Definition.VARIABLE_ALL))
                {
                    sb.AppendFormat(" AND MODEL_CONFIG_RAWID IN ({0}) ", modelConfigRawid);
                }
                sb.Append(" AND SPC_DATA_DTTS BETWEEN to_date(:vSTART_DTTS_4,'yyyy-MM-dd hh24:mi:ss' ) AND to_date(:vEND_DTTS_4,'yyyy-MM-dd hh24:mi:ss' ) ");
                sb.Append(" GROUP BY MODEL_CONFIG_RAWID                       ");
                sb.Append(" )GROUP BY MODEL_CONFIG_RAWID                                ");
                queryParam.Add("vSTART_DTTS_1", llstParam["START_DTTS"].ToString());
                queryParam.Add("vEND_DTTS_1", llstParam["END_DTTS"].ToString());
                queryParam.Add("vSTART_DTTS_2", llstParam["START_DTTS"].ToString());
                queryParam.Add("vEND_DTTS_2", llstParam["END_DTTS"].ToString());
                queryParam.Add("vSTART_DTTS_3", llstParam["START_DTTS"].ToString());
                queryParam.Add("vEND_DTTS_3", llstParam["END_DTTS"].ToString());
                queryParam.Add("vSTART_DTTS_4", llstParam["START_DTTS"].ToString());
                queryParam.Add("vEND_DTTS_4", llstParam["END_DTTS"].ToString());
                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSpcContextInfo(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);
                sb.Append(" SELECT B.RAWID ,C.CONTEXT_KEY, C.CONTEXT_VALUE                    ");
                //sb.Append("  LISTAGG(DISTINCT C.CONTEXT_KEY || ':' || C.CONTEXT_VALUE,        ");
                //sb.Append("  ',') WITHIN GROUP ( ORDER BY C.CONTEXT_KEY) CONTEXT_INFO         ");
                sb.Append(" FROM MODEL_MST_SPC A                                              ");
                sb.Append(" JOIN MODEL_CONFIG_MST_SPC B ON A.RAWID = B.MODEL_RAWID            ");
                sb.Append(" JOIN MODEL_CONTEXT_MST_SPC C ON B.RAWID = C.MODEL_CONFIG_RAWID    ");
                sb.Append(" WHERE 1=1    ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }

                if (llstParam["MODEL_RAWID"] != null)
                {
                    string modelRawid = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam["MODEL_RAWID"]);
                    if (!string.IsNullOrEmpty(modelRawid) && !modelRawid.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.RAWID IN ({0}) ", modelRawid);
                    }
                }

                if (llstParam["MODEL_CONFIG_RAWID"] != null)
                {
                    string modelConfigRawid = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam["MODEL_CONFIG_RAWID"]);
                    if (!string.IsNullOrEmpty(modelConfigRawid) && !modelConfigRawid.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND B.RAWID IN ({0}) ", modelConfigRawid);
                    }
                }
                //sb.Append(" GROUP BY b.RAWID                                                  ");
                sb.Append(" ORDER BY C.CONTEXT_KEY                                                  ");

                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSpcContextInfoByOoc(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                string modelConfigRawid = string.Empty;
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);

                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                sb.Append(" SELECT DISTINCT B.RAWID ,C.CONTEXT_KEY ,C.CONTEXT_VALUE                                                   ");
                //sb.Append("  LISTAGG(DISTINCT C.CONTEXT_KEY || ':' || C.CONTEXT_VALUE,         ");
                //sb.Append("  ',') WITHIN GROUP ( ORDER BY C.CONTEXT_KEY) CONTEXT_INFO          ");
                sb.Append(" FROM OOC_TRX_SPC A                                                 ");
                sb.Append(" JOIN EQP_MST_PP E ON A.MODULE_ID =E.MODULE_ID                      ");
                sb.Append(" JOIN MODEL_CONFIG_MST_SPC B ON A.MODEL_CONFIG_RAWID = B.RAWID      ");
                sb.Append(" JOIN MODEL_CONTEXT_MST_SPC C ON B.RAWID = C.MODEL_CONFIG_RAWID     ");
                sb.AppendLine(" WHERE A.OOC_DTTS > :START_DTTS ");
                sb.AppendLine(" AND A.OOC_DTTS <= :END_DTTS ");
                queryParam.Add("START_DTTS", dtStartTime);
                queryParam.Add("END_DTTS", dtEndTime);
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                    }
                }
                
                //sb.Append(" GROUP BY B.RAWID                                                   ");
                sb.Append(" ORDER BY C.CONTEXT_KEY                                                   ");
                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet IsExistSpcModelConfigInfoByOoc(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                string modelConfigRawid = string.Empty;
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);

                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                sb.Append(" SELECT B.RAWID                                                     ");
                sb.Append(" FROM OOC_TRX_SPC A                                                 ");
                sb.Append(" JOIN EQP_MST_PP E ON A.MODULE_ID =E.MODULE_ID                      ");
                sb.Append(" JOIN MODEL_CONFIG_MST_SPC B ON A.MODEL_CONFIG_RAWID = B.RAWID      ");
                sb.AppendLine(" WHERE A.OOC_DTTS > :START_DTTS ");
                sb.AppendLine(" AND A.OOC_DTTS <= :END_DTTS ");
                queryParam.Add("START_DTTS", dtStartTime);
                queryParam.Add("END_DTTS", dtEndTime);
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.EQP_ID IN ({0}) ", eqpId);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND E.MODULE_ID IN ({0}) ", moduleId);
                    }
                }

                sb.Append(" AND ROWNUM = 1                                                   ");
                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSpcRuleListInfo(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                string modelConfigRawid = string.Empty;
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);
                sb.Append(" SELECT B.RAWID ,C.SPC_RULE_NO ,C.OCAP_LIST                               ");
                //sb.Append("  LISTAGG(DISTINCT C.SPC_RULE_NO || ':' || C.OCAP_LIST,                   ");
                //sb.Append("  ',') WITHIN GROUP ( ORDER BY C.SPC_RULE_NO, C.OCAP_LIST) AS RULE_INFO   ");
                sb.Append(" FROM MODEL_MST_SPC A                                                     ");
                sb.Append(" JOIN MODEL_CONFIG_MST_SPC B ON A.RAWID = B.MODEL_RAWID                   ");
                sb.Append(" JOIN MODEL_RULE_MST_SPC  C ON B.RAWID = C.MODEL_CONFIG_RAWID             ");
                sb.Append(" WHERE 1=1    ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                
                //sb.Append(" GROUP BY b.RAWID                                                  ");
                sb.Append(" ORDER BY C.SPC_RULE_NO, C.OCAP_LIST                               ");
                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet DeleteMainSPCModelInfo_Function(DAS2 das, byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                string modelConfigRawid = string.Empty;
                QueryParameter queryParam = new QueryParameter();
                llstParam.SetSerialData(param);

                ArrayList model = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];


                foreach (string modelRawid in model)
                {

                    sb.Clear();
                    queryParam.Clear();
                    string strModelRawid = "";
                    sb.Append("SELECT RAWID FROM MODEL_RULE_MST_SPC WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = :vModelRawid)   ");
                    queryParam.Put("vModelRawid", modelRawid);
                    DataSet ds = das.Select(sb.ToString(), queryParam);
                    if (DSUtil.CheckRowCount(ds))
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (i != 0)
                            {
                                strModelRawid += ",";
                            }

                            strModelRawid += ds.Tables[0].Rows[i]["RAWID"];
                        }
                    }

                    sb.Clear();
                    sb.Append(" DECLARE                                                                                                                                             ");
                    sb.AppendFormat(" 	v_model_rawid varchar(20) := {0};  ", modelRawid);
                    sb.AppendFormat(" 	v_user_id VARCHAR(20) := '{0}';      ", llstParam["USER_ID"]);
                    sb.Append(" 	v_update_dtts DATE :=SYSTIMESTAMP;                                                                                                              ");
                    sb.Append(" BEGIN                                                                                                                                               ");
                    sb.Append(" 	UPDATE MODEL_SUSPENSION_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid);   ");
                    sb.Append(" 	DELETE FROM MODEL_SUSPENSION_MST_SPC WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid);   ");
                    sb.AppendFormat(" 	UPDATE MODEL_RULE_OPT_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE MODEL_RULE_RAWID IN ({0});    ", strModelRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_RULE_OPT_MST_SPC  WHERE MODEL_RULE_RAWID IN ({0});    ", strModelRawid);
                    sb.Append(" 	UPDATE MODEL_RULE_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid) ;        ");
                    sb.Append(" 	DELETE FROM MODEL_RULE_MST_SPC WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid) ;        ");
                    sb.Append(" 	UPDATE MODEL_CONTEXT_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid) ;        ");
                    sb.Append(" 	DELETE FROM MODEL_CONTEXT_MST_SPC WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid) ;     ");
                    sb.Append(" 	UPDATE MODEL_CONFIG_OPT_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid) ;        ");
                    sb.Append(" 	DELETE FROM MODEL_CONFIG_OPT_MST_SPC WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid);   ");
                    sb.Append(" 	UPDATE MODEL_CHART_UDC_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid) ;        ");
                    sb.Append(" 	DELETE FROM MODEL_CHART_UDC_MST_SPC WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid);    ");
                    sb.Append(" 	UPDATE MODEL_AUTOCALC_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid) ;        ");
                    sb.Append(" 	DELETE FROM MODEL_AUTOCALC_MST_SPC WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid);     ");
                    sb.Append(" 	DELETE FROM MODEL_AUTOCALC_RESULT_SPC WHERE  MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid);     ");
                    sb.Append(" 	UPDATE MODEL_CONFIG_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE MODEL_RAWID = v_model_rawid;                                                                             ");
                    sb.Append(" 	DELETE FROM MODEL_CONFIG_MST_SPC WHERE MODEL_RAWID = v_model_rawid;                                                                             ");
                    sb.Append(" 	UPDATE  MODEL_MST_SPC SET LAST_UPDATE_DTTS = v_update_dtts,LAST_UPDATE_BY=v_user_id WHERE RAWID = v_model_rawid;                                ");
                    sb.Append(" 	DELETE FROM MODEL_MST_SPC WHERE RAWID = v_model_rawid;                                                                                          ");
                    sb.Append(" END;                                                                                                                                                ");

                    das.Execute(string.Format("DELETE_SPC_MODEL_{0}", modelRawid), sb.ToString());

                    if (base.ErrorMessage.Length > 0)
                    {
                        das.Rollback();
                        DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                        return dsReturn;
                    }
                }
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                das.Rollback();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet DeleteSubSPCModelInfo_Function(DAS2 das, byte[] param)
        {
            DataSet dsResult = new DataSet();
            string sWhereQuery = string.Empty;
            StringBuilder sb = new StringBuilder();
            try
            {
                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);
                QueryParameter queryParam = new QueryParameter();

                ArrayList modelConfig = (ArrayList)llstParam["MODEL_CONFIG_RAWID"];

                ArrayList modelConfigRawidGroup = new ArrayList();
                if (modelConfig.Count > 300)
                {
                    string strTemp = "";
                    for (int i = 0; i < modelConfig.Count; i++)
                    {
                        if (i % 300 == 0)
                        {
                            strTemp = modelConfig[i].ToString();
                        }
                        else
                        {
                            strTemp = strTemp + "," + modelConfig[i].ToString();
                        }

                        if (i != 0 && i % 299 == 0)
                        {
                            // arrsModelRawID.Add(strTemp.Substring(1));
                            modelConfigRawidGroup.Add(strTemp);
                            strTemp = "";
                        }
                    }
                    if (!string.IsNullOrEmpty(strTemp))
                    {
                        modelConfigRawidGroup.Add(strTemp);
                    }
                }
                else
                {
                    modelConfigRawidGroup.Add(Common.CommonUtil.MakeVariablesNumberList(modelConfig));
                }
                int index = 0;
                foreach (object modelConfigRawid in modelConfigRawidGroup)
                {


                    sb.Clear();
                    string strModelRawid = "";
                    sb.AppendFormat("SELECT RAWID FROM MODEL_RULE_MST_SPC WHERE MODEL_CONFIG_RAWID IN  ({0})              ", modelConfigRawid);
                    DataSet ds = das.Select(sb.ToString(), queryParam);
                    if (DSUtil.CheckRowCount(ds))
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            if (i != 0)
                            {
                                strModelRawid += ",";
                            }

                            strModelRawid += ds.Tables[0].Rows[i]["RAWID"];
                        }
                    }


                    sb.Clear();
                    sb.Append(" DECLARE                                                                                                                                             ");
                    sb.AppendFormat(" 	v_user_id VARCHAR(20) :='{0}';      ", llstParam["USER_ID"]);
                    sb.Append(" 	v_update_dtts DATE :=SYSTIMESTAMP;                                                                                                              ");
                    sb.Append(" BEGIN                                                                                                                                               ");
                    sb.AppendFormat(" 	UPDATE MODEL_SUSPENSION_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN ({0});   ", modelConfigRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_SUSPENSION_MST_SPC WHERE  MODEL_CONFIG_RAWID IN ({0});              ", modelConfigRawid);
                    sb.AppendFormat(" 	UPDATE MODEL_RULE_OPT_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts  WHERE MODEL_RULE_RAWID IN ({0});    ", strModelRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_RULE_OPT_MST_SPC  WHERE MODEL_RULE_RAWID IN ({0});    ", strModelRawid);
                    sb.AppendFormat(" 	UPDATE MODEL_RULE_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN ({0});   ", modelConfigRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_RULE_MST_SPC WHERE  MODEL_CONFIG_RAWID IN ({0}) ;                   ", modelConfigRawid);
                    sb.AppendFormat(" 	UPDATE MODEL_CONTEXT_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN ({0});   ", modelConfigRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_CONTEXT_MST_SPC WHERE  MODEL_CONFIG_RAWID IN ({0}) ;                ", modelConfigRawid);
                    sb.AppendFormat(" 	UPDATE MODEL_CONFIG_OPT_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN ({0});   ", modelConfigRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_CONFIG_OPT_MST_SPC WHERE  MODEL_CONFIG_RAWID IN ({0});              ", modelConfigRawid);
                    sb.AppendFormat(" 	UPDATE MODEL_CHART_UDC_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN ({0});   ", modelConfigRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_CHART_UDC_MST_SPC WHERE  MODEL_CONFIG_RAWID IN ({0});               ", modelConfigRawid);
                    sb.AppendFormat(" 	UPDATE MODEL_AUTOCALC_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  MODEL_CONFIG_RAWID IN ({0});   ", modelConfigRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_AUTOCALC_MST_SPC WHERE  MODEL_CONFIG_RAWID IN ({0});                ", modelConfigRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_AUTOCALC_RESULT_SPC WHERE  MODEL_CONFIG_RAWID IN ({0});                ", modelConfigRawid);
                    sb.AppendFormat(" 	UPDATE MODEL_CONFIG_MST_SPC X SET X.LAST_UPDATE_BY = v_user_id ,  X.LAST_UPDATE_DTTS = v_update_dtts WHERE  RAWID IN ({0});   ", modelConfigRawid);
                    sb.AppendFormat(" 	DELETE FROM MODEL_CONFIG_MST_SPC WHERE RAWID IN ({0});                                ", modelConfigRawid);
                    sb.Append(" END;                                                                                                                                                ");
                    das.Execute(string.Format("DELETE_SPC_MODEL_{0}", index++), sb.ToString());

                    if (base.ErrorMessage.Length > 0)
                    {
                        das.Rollback();
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        return dsResult;
                    }
                }
            }
            catch (Exception ex)
            {
                das.Rollback();
                DSUtil.SetResult(dsResult, 0, "", ex.Message);
                das.Rollback();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsResult;
        }

        public DataSet DeleteMainSPCModelInfo(byte[] param, bool isATT = false, bool userTrans = true)
        {
            DataSet dsResult = new DataSet();
            string sWhereQuery = string.Empty;
            StringBuilder sb = new StringBuilder();
            StringBuilder sqlBuilder = new StringBuilder();
            try
            {
                LinkedList llfieldData = new LinkedList();
                LinkedList llstWhereData = new LinkedList();
                LinkedList llstDeleteWhereData = new LinkedList();
                string modelMstTblName = string.Empty;
                string modelConfigMstTblName = string.Empty;
                string modelConfigOptMstTblName = string.Empty;
                string modelContextMstTblName = string.Empty;
                string modelRuleMstTblName = string.Empty;
                string modelRuleOptMstTblName = string.Empty;
                string modelSuspensionMstTblName = string.Empty;
                string modelAutoCalcMstTblName = string.Empty;
                string modelChartUdcMstTblName = string.Empty;
                string modelConfigPmrecalcMstTblName = string.Empty;

                if (isATT)
                {
                    modelMstTblName = TABLE.MODEL_ATT_MST_SPC;
                    modelConfigMstTblName = TABLE.MODEL_CONFIG_ATT_MST_SPC;
                    modelConfigOptMstTblName = TABLE.MODEL_CONFIG_OPT_ATT_MST_SPC;
                    modelContextMstTblName = TABLE.MODEL_CONTEXT_ATT_MST_SPC;
                    modelRuleMstTblName = TABLE.MODEL_RULE_ATT_MST_SPC;
                    modelRuleOptMstTblName = TABLE.MODEL_RULE_OPT_ATT_MST_SPC;
                    modelAutoCalcMstTblName = TABLE.MODEL_AUTOCALC_ATT_MST_SPC;
                    modelChartUdcMstTblName = TABLE.MODEL_CHART_UDC_MST_SPC;
                }
                else
                {
                    modelMstTblName = TABLE.MODEL_MST_SPC;
                    modelConfigMstTblName = TABLE.MODEL_CONFIG_MST_SPC;
                    modelConfigOptMstTblName = TABLE.MODEL_CONFIG_OPT_MST_SPC;
                    modelContextMstTblName = TABLE.MODEL_CONTEXT_MST_SPC;
                    modelRuleMstTblName = TABLE.MODEL_RULE_MST_SPC;
                    modelRuleOptMstTblName = TABLE.MODEL_RULE_OPT_MST_SPC;
                    modelAutoCalcMstTblName = TABLE.MODEL_AUTOCALC_MST_SPC;
                    modelSuspensionMstTblName = TABLE.MODEL_SUSPENSION_MST_SPC;
                    modelChartUdcMstTblName = TABLE.MODEL_CHART_UDC_MST_SPC;
                    modelConfigPmrecalcMstTblName = TABLE.MODEL_PMRECALC_MST_SPC;
                }


                string modelAutoCalcResultTblName = "MODEL_AUTOCALC_RESULT_SPC";

                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);
                llfieldData.Add(string.Format("{0}+SYSTIMESTAMP", COLUMN.LAST_UPDATE_DTTS), "");
                llfieldData.Add(COLUMN.LAST_UPDATE_BY, llstParam[Definition.CONDITION_KEY_USER_ID].ToString());

                ArrayList model = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];

                string normalSql = string.Empty, ruleOptSql = string.Empty;
                sqlBuilder.Append(" MERGE INTO {0} X                        ");
                sqlBuilder.Append(" USING (SELECT RAWID FROM {1} WHERE MODEL_RAWID = :vMODEL_RAWID) Y            ");
                sqlBuilder.Append(" ON (X.MODEL_CONFIG_RAWID = Y.RAWID)                                       ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                            ");
                sqlBuilder.Append("   UPDATE SET X.LAST_UPDATE_BY = :vUSER_ID ,");
                sqlBuilder.Append("   X.LAST_UPDATE_DTTS = SYSTIMESTAMP                    ");
                normalSql = sqlBuilder.ToString();
                sqlBuilder.Clear();
                sqlBuilder.Append(" MERGE INTO ").Append(modelRuleOptMstTblName).Append(" X                        ");
                sqlBuilder.Append(" USING (SELECT RAWID FROM ").Append(modelRuleMstTblName).Append(" WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID FROM ").Append(modelConfigMstTblName).Append(" WHERE MODEL_RAWID = :vMODEL_RAWID)) Y            ");
                sqlBuilder.Append(" ON (X.MODEL_RULE_RAWID = Y.RAWID)                                       ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                            ");
                sqlBuilder.Append("   UPDATE SET X.LAST_UPDATE_BY = :vUSER_ID ,");
                sqlBuilder.Append("   X.LAST_UPDATE_DTTS = SYSTIMESTAMP                    ");
                ruleOptSql = sqlBuilder.ToString();

                if (userTrans)
                    base.BeginTrans();

                foreach (string modelRawid in model)
                {
                    llstWhereData.Add("vMODEL_RAWID", _ComUtil.NVL(modelRawid));
                    llstDeleteWhereData.Add("vMODEL_RAWID", _ComUtil.NVL(modelRawid));
                    llstWhereData.Add("vUSER_ID", llstParam[Definition.CONDITION_KEY_USER_ID].ToString());

                    sb.Clear();
                    sb.AppendFormat(" MODEL_CONFIG_RAWID IN (SELECT RAWID FROM " + modelConfigMstTblName + " WHERE MODEL_RAWID = :vMODEL_RAWID) ");

                    sWhereQuery = "WHERE " + sb.ToString();

                    if (!isATT)
                    {
                        if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", true)))
                        {
                            //MODEL_PMRECALC_MST_SPC
                            base.Query(string.Format(normalSql, modelConfigPmrecalcMstTblName, modelConfigMstTblName), llstWhereData);
                            //base.Update(modelConfigPmrecalcMstTblName, llfieldData, sWhereQuery, llstWhereData);
                            base.Delete(modelConfigPmrecalcMstTblName, sWhereQuery, llstDeleteWhereData);

                            if (base.ErrorMessage.Length > 0)
                            {
                                DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                                if (userTrans)
                                    base.RollBack();
                                return dsResult;
                            }
                        }

                        //MODEL_SUSPENSION_MST_SPC
                        //sWhereQuery =
                        //" WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID " +
                        //"                             FROM " + modelConfigMstTblName +
                        //"                             WHERE MODEL_RAWID = :vMODEL_RAWID) ";
                        //base.Update(modelSuspensionMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelSuspensionMstTblName, modelConfigMstTblName), llstWhereData);
                        base.Delete(modelSuspensionMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_RULE_OPT_MST_SPC
                        sWhereQuery =
                            " WHERE MODEL_RULE_RAWID IN (SELECT RAWID " +
                            "                           FROM " + modelRuleMstTblName +
                            "                           WHERE " + sb.ToString() + ") ";
                        //base.Update(modelRuleOptMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(ruleOptSql, llstWhereData);
                        base.Delete(modelRuleOptMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_RULE_MST_SPC
                        //sWhereQuery =
                        //    " WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID " +
                        //    "                             FROM " + modelConfigMstTblName +
                        //    "                             WHERE MODEL_RAWID = :vMODEL_RAWID) ";
                        sWhereQuery = "WHERE " + sb.ToString();
                        //base.Update(modelRuleMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelRuleMstTblName, modelConfigMstTblName), llstWhereData);
                        base.Delete(modelRuleMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_CONTEXT_MST_SPC
                        //base.Update(modelContextMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelContextMstTblName, modelConfigMstTblName), llstWhereData);
                        base.Delete(modelContextMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_CONFIG_OPT_MST_SPC
                        //base.Update(modelConfigOptMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelConfigOptMstTblName, modelConfigMstTblName), llstWhereData);
                        base.Delete(modelConfigOptMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_CHART_UDC_MST_SPC
                        //base.Update(modelChartUdcMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelChartUdcMstTblName, modelConfigMstTblName), llstWhereData);
                        base.Delete(modelChartUdcMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_AUTOCALC_MST_SPC
                        //base.Update(modelAutoCalcMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelAutoCalcMstTblName, modelConfigMstTblName), llstWhereData);
                        base.Delete(modelAutoCalcMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        base.Delete(modelAutoCalcResultTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_CONFIG_MST_SPC
                        //sWhereQuery = "WHERE MODEL_RAWID = :vMODEL_RAWID";
                        sb.Clear();
                        sb.Append("WHERE MODEL_RAWID = :vMODEL_RAWID ");
                        base.Update(modelConfigMstTblName, llfieldData, sb.ToString(), llstDeleteWhereData);
                        base.Delete(modelConfigMstTblName, sb.ToString(), llstDeleteWhereData);

                        //MODEL_MST_SPC
                        //sWhereQuery = "WHERE RAWID = :vMODEL_RAWID";
                        sb.Clear();
                        sb.Append("WHERE RAWID = :vMODEL_RAWID ");
                        base.Update(modelMstTblName, llfieldData, sb.ToString(), llstDeleteWhereData);
                        base.Delete(modelMstTblName, sb.ToString(), llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }
                    }
                    if (userTrans)
                        base.Commit();
                }
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dsResult, 0, "", ex.Message);
                if (userTrans)
                    base.RollBack();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsResult;
        }


        public DataSet DeleteSubSPCModelInfo(byte[] param, bool isATT = false, bool userTrans = true)
        {
            DataSet dsResult = new DataSet();
            string sWhereQuery = string.Empty;
            StringBuilder sb = new StringBuilder();
            StringBuilder sqlBuilder = new StringBuilder();
            try
            {
                LinkedList llfieldData = new LinkedList();
                LinkedList llstWhereData = new LinkedList();
                LinkedList llstDeleteWhereData = new LinkedList();
                string modelMstTblName = string.Empty;
                string modelConfigMstTblName = string.Empty;
                string modelConfigOptMstTblName = string.Empty;
                string modelContextMstTblName = string.Empty;
                string modelRuleMstTblName = string.Empty;
                string modelRuleOptMstTblName = string.Empty;
                string modelSuspensionMstTblName = string.Empty;
                string modelAutoCalcMstTblName = string.Empty;
                string modelChartUdcMstTblName = string.Empty;
                string modelConfigPmrecalcMstTblName = string.Empty;

                if (isATT)
                {
                    modelMstTblName = TABLE.MODEL_ATT_MST_SPC;
                    modelConfigMstTblName = TABLE.MODEL_CONFIG_ATT_MST_SPC;
                    modelConfigOptMstTblName = TABLE.MODEL_CONFIG_OPT_ATT_MST_SPC;
                    modelContextMstTblName = TABLE.MODEL_CONTEXT_ATT_MST_SPC;
                    modelRuleMstTblName = TABLE.MODEL_RULE_ATT_MST_SPC;
                    modelRuleOptMstTblName = TABLE.MODEL_RULE_OPT_ATT_MST_SPC;
                    modelAutoCalcMstTblName = TABLE.MODEL_AUTOCALC_ATT_MST_SPC;
                    modelChartUdcMstTblName = TABLE.MODEL_CHART_UDC_MST_SPC;
                }
                else
                {
                    modelMstTblName = TABLE.MODEL_MST_SPC;
                    modelConfigMstTblName = TABLE.MODEL_CONFIG_MST_SPC;
                    modelConfigOptMstTblName = TABLE.MODEL_CONFIG_OPT_MST_SPC;
                    modelContextMstTblName = TABLE.MODEL_CONTEXT_MST_SPC;
                    modelRuleMstTblName = TABLE.MODEL_RULE_MST_SPC;
                    modelRuleOptMstTblName = TABLE.MODEL_RULE_OPT_MST_SPC;
                    modelAutoCalcMstTblName = TABLE.MODEL_AUTOCALC_MST_SPC;
                    modelSuspensionMstTblName = TABLE.MODEL_SUSPENSION_MST_SPC;
                    modelChartUdcMstTblName = TABLE.MODEL_CHART_UDC_MST_SPC;
                    modelConfigPmrecalcMstTblName = TABLE.MODEL_PMRECALC_MST_SPC;
                }
                string modelAutoCalcResultTblName = "MODEL_AUTOCALC_RESULT_SPC";

                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);
                llfieldData.Add(string.Format("{0}+SYSTIMESTAMP", COLUMN.LAST_UPDATE_DTTS), "");
                llfieldData.Add(COLUMN.LAST_UPDATE_BY, llstParam[Definition.CONDITION_KEY_USER_ID].ToString());

                ArrayList modelConfig = (ArrayList)llstParam["MODEL_CONFIG_RAWID"];

                ArrayList modelConfigRawidGroup = new ArrayList();
                modelConfigRawidGroup.Add(new ArrayList());
                if (modelConfig.Count > 300)
                {
                    for (int i = 0; i < modelConfig.Count; i++)
                    {
                        ArrayList tempData = (ArrayList)modelConfigRawidGroup[modelConfigRawidGroup.Count - 1];
                        tempData.Add(modelConfig[i]);
                        if (i != 0 && i % 300 == 0)
                        {
                            modelConfigRawidGroup.Add(new ArrayList());
                        }
                    }
                }
                else
                {
                    modelConfigRawidGroup.Add(modelConfig);
                }

                string normalSql = string.Empty, ruleOptSql = string.Empty;
                sqlBuilder.Append(" MERGE INTO {0} X                        ");
                sqlBuilder.Append(" USING (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP) Y            ");
                sqlBuilder.Append(" ON (X.MODEL_CONFIG_RAWID = Y.RAWID)                                       ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                            ");
                sqlBuilder.Append("   UPDATE SET X.LAST_UPDATE_BY = :vUSER_ID ,");
                sqlBuilder.Append("   X.LAST_UPDATE_DTTS = SYSTIMESTAMP                    ");
                normalSql = sqlBuilder.ToString();
                sqlBuilder.Clear();
                sqlBuilder.Append(" MERGE INTO ").Append(modelRuleOptMstTblName).Append(" X                        ");
                sqlBuilder.Append(" USING (SELECT RAWID FROM ").Append(modelRuleMstTblName).Append(" WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP)) Y            ");
                sqlBuilder.Append(" ON (X.MODEL_RULE_RAWID = Y.RAWID)                                       ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                            ");
                sqlBuilder.Append("   UPDATE SET X.LAST_UPDATE_BY = :vUSER_ID ,");
                sqlBuilder.Append("   X.LAST_UPDATE_DTTS = SYSTIMESTAMP                    ");
                ruleOptSql = sqlBuilder.ToString();
                llstWhereData.Add("vUSER_ID", llstParam[Definition.CONDITION_KEY_USER_ID].ToString());
                if (userTrans)
                    base.BeginTrans();
                foreach (object modelConfigRawid in modelConfigRawidGroup)
                {

                    if (modelConfigRawid != null)
                    {
                        ArrayList modelConfigRawidArray = (ArrayList)modelConfigRawid;

                        if (modelConfigRawidArray.Count <= 0)
                        {
                            continue;
                        }

                        base.Delete("MODEL_CONFIG_MST_SPC_TEMP", string.Empty, llstDeleteWhereData);
                        foreach (object rawid in modelConfigRawidArray)
                        {
                            LinkedList llstRawid = new LinkedList();
                            llstRawid.Add("RAWID", rawid);
                            base.Insert("MODEL_CONFIG_MST_SPC_TEMP", llstRawid);
                        }
                    }
                    else
                    {
                        continue;
                    }

                    sb.Clear();
                    sb.Append(" MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP) ");

                    sWhereQuery = "WHERE " + sb.ToString();

                    if (!isATT)
                    {
                        if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", true)))
                        {
                            //MODEL_PMRECALC_MST_SPC
                            //sWhereQuery =" WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID FROM " + modelConfigMstTblName + "WHERE MODEL_RAWID = :vMODEL_RAWID) ";

                            //base.Update(modelConfigPmrecalcMstTblName, llfieldData, sWhereQuery, llstWhereData);
                            base.Query(string.Format(normalSql, modelConfigPmrecalcMstTblName), llstWhereData);
                            base.Delete(modelConfigPmrecalcMstTblName, sWhereQuery, llstDeleteWhereData);

                            if (base.ErrorMessage.Length > 0)
                            {
                                DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                                if (userTrans)
                                    base.RollBack();
                                return dsResult;
                            }
                        }

                        //MODEL_SUSPENSION_MST_SPC
                        //sWhereQuery =
                        //" WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID " +
                        //"                             FROM " + modelConfigMstTblName +
                        //"                             WHERE MODEL_RAWID = :vMODEL_RAWID) ";
                        //base.Update(modelSuspensionMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelSuspensionMstTblName), llstWhereData);
                        base.Delete(modelSuspensionMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_RULE_OPT_MST_SPC
                        sWhereQuery =
                            " WHERE MODEL_RULE_RAWID IN (SELECT RAWID " +
                            "                           FROM " + modelRuleMstTblName +
                            "                           WHERE " + sb.ToString() + ") ";
                        //base.Update(modelRuleOptMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(ruleOptSql, llstWhereData);
                        base.Delete(modelRuleOptMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_RULE_MST_SPC
                        //sWhereQuery =
                        //    " WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID " +
                        //    "                             FROM " + modelConfigMstTblName +
                        //    "                             WHERE MODEL_RAWID = :vMODEL_RAWID) ";
                        sWhereQuery = "WHERE " + sb.ToString();
                        //base.Update(modelRuleMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelRuleMstTblName), llstWhereData);
                        base.Delete(modelRuleMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_CONTEXT_MST_SPC
                        //base.Update(modelContextMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelContextMstTblName), llstWhereData);
                        base.Delete(modelContextMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_CONFIG_OPT_MST_SPC
                        //base.Update(modelConfigOptMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelConfigOptMstTblName), llstWhereData);
                        base.Delete(modelConfigOptMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_CHART_UDC_MST_SPC
                        //base.Update(modelChartUdcMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelChartUdcMstTblName), llstWhereData);
                        base.Delete(modelChartUdcMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        //MODEL_AUTOCALC_MST_SPC
                        //base.Update(modelAutoCalcMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Query(string.Format(normalSql, modelAutoCalcMstTblName), llstWhereData);
                        base.Delete(modelAutoCalcMstTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        base.Delete(modelAutoCalcResultTblName, sWhereQuery, llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        sb.Clear();
                        sb.Append("WHERE RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP) ");
                        //base.Update(modelConfigMstTblName, llfieldData, sb.ToString(), llstWhereData);
                        base.Query(string.Format(normalSql, modelConfigMstTblName).Replace("MODEL_CONFIG_RAWID", "RAWID"), llstWhereData);
                        base.Delete(modelConfigMstTblName, sb.ToString(), llstDeleteWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            if (userTrans)
                                base.RollBack();
                            return dsResult;
                        }

                    }
                }
                if (userTrans)
                    base.Commit();
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dsResult, 0, "", ex.Message);
                if (userTrans)
                    base.RollBack();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsResult;
        }

        public DataSet DeleteMainSubSPCModelInfo(byte[] param, bool isATT = false)
        {
            DAS2 das = new DAS2();
            DataSet dsResult = new DataSet();
            string sWhereQuery = string.Empty;
            StringBuilder sb = new StringBuilder();
            try
            {
                das.BeginTrans();
                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);
                if (llstParam[Definition.CONDITION_KEY_MODEL_RAWID] != null)
                {
                    dsResult = this.DeleteMainSPCModelInfo_Function(das, param);
                    if (DSUtil.GetResultSucceed(dsResult) == 0)
                    {
                        das.Rollback();
                    }
                }

                if (llstParam["MODEL_CONFIG_RAWID"] != null)
                {
                    dsResult = this.DeleteSubSPCModelInfo_Function(das, param);
                    if (DSUtil.GetResultSucceed(dsResult) == 0)
                    {
                        das.Rollback();
                    }
                }

                das.Commit();
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dsResult, 0, "", ex.Message);
                das.Rollback();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                das.Close();
            }

            return dsResult;
        }


        public DataSet DeleteSPCModelInfo(byte[] param, bool isATT = false)
        {
            DataSet dsResult = new DataSet();
            string sWhereQuery = string.Empty;
            StringBuilder sb = new StringBuilder();
            try
            {
                LinkedList llfieldData = new LinkedList();
                LinkedList llstWhereData = new LinkedList();
                string modelMstTblName = string.Empty;
                string modelConfigMstTblName = string.Empty;
                string modelConfigOptMstTblName = string.Empty;
                string modelContextMstTblName = string.Empty;
                string modelRuleMstTblName = string.Empty;
                string modelRuleOptMstTblName = string.Empty;
                string modelSuspensionMstTblName = string.Empty;
                string modelAutoCalcMstTblName = string.Empty;
                string modelChartUdcMstTblName = string.Empty;
                string modelConfigPmrecalcMstTblName = string.Empty;

                if (isATT)
                {
                    modelMstTblName = TABLE.MODEL_ATT_MST_SPC;
                    modelConfigMstTblName = TABLE.MODEL_CONFIG_ATT_MST_SPC;
                    modelConfigOptMstTblName = TABLE.MODEL_CONFIG_OPT_ATT_MST_SPC;
                    modelContextMstTblName = TABLE.MODEL_CONTEXT_ATT_MST_SPC;
                    modelRuleMstTblName = TABLE.MODEL_RULE_ATT_MST_SPC;
                    modelRuleOptMstTblName = TABLE.MODEL_RULE_OPT_ATT_MST_SPC;
                    modelAutoCalcMstTblName = TABLE.MODEL_AUTOCALC_ATT_MST_SPC;
                    modelChartUdcMstTblName = TABLE.MODEL_CHART_UDC_MST_SPC;
                }
                else
                {
                    modelMstTblName = TABLE.MODEL_MST_SPC;
                    modelConfigMstTblName = TABLE.MODEL_CONFIG_MST_SPC;
                    modelConfigOptMstTblName = TABLE.MODEL_CONFIG_OPT_MST_SPC;
                    modelContextMstTblName = TABLE.MODEL_CONTEXT_MST_SPC;
                    modelRuleMstTblName = TABLE.MODEL_RULE_MST_SPC;
                    modelRuleOptMstTblName = TABLE.MODEL_RULE_OPT_MST_SPC;
                    modelAutoCalcMstTblName = TABLE.MODEL_AUTOCALC_MST_SPC;
                    modelSuspensionMstTblName = TABLE.MODEL_SUSPENSION_MST_SPC;
                    modelChartUdcMstTblName = TABLE.MODEL_CHART_UDC_MST_SPC;
                    modelConfigPmrecalcMstTblName = TABLE.MODEL_PMRECALC_MST_SPC;
                }

                string modelAutoCalcResultTblName = "MODEL_AUTOCALC_RESULT_SPC";

                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);
                llfieldData.Add(string.Format("{0}+SYSTIMESTAMP", COLUMN.LAST_UPDATE_DTTS), "");
                llfieldData.Add(COLUMN.LAST_UPDATE_BY, llstParam[Definition.CONDITION_KEY_USER_ID].ToString());
                base.BeginTrans();

                //llstWhereData.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));
                string modelRawid = string.Empty, modelConfigRawid = string.Empty;

                if (llstParam[Definition.CONDITION_KEY_MODEL_RAWID] != null)
                {
                    modelRawid = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID]);
                    sb.AppendFormat(" MODEL_CONFIG_RAWID IN (SELECT RAWID FROM " + modelConfigMstTblName + " WHERE MODEL_RAWID IN ({0})) ", modelRawid);
                }

                if (llstParam["MODEL_CONFIG_RAWID"] != null)
                {
                    if (sb.Length > 0)
                        sb.Append(" OR ");
                    modelConfigRawid = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam["MODEL_CONFIG_RAWID"]);
                    sb.AppendFormat(" MODEL_CONFIG_RAWID IN ({0}) ", modelConfigRawid);
                }

                sWhereQuery = "WHERE " + sb.ToString();

                if (!isATT)
                {
                    if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", true)))
                    {
                        //MODEL_PMRECALC_MST_SPC
                        //sWhereQuery =" WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID FROM " + modelConfigMstTblName + "WHERE MODEL_RAWID = :vMODEL_RAWID) ";

                        base.Update(modelConfigPmrecalcMstTblName, llfieldData, sWhereQuery, llstWhereData);
                        base.Delete(modelConfigPmrecalcMstTblName, sWhereQuery, llstWhereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                            base.RollBack();
                            return dsResult;
                        }
                    }

                    //MODEL_SUSPENSION_MST_SPC
                    //sWhereQuery =
                    //" WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID " +
                    //"                             FROM " + modelConfigMstTblName +
                    //"                             WHERE MODEL_RAWID = :vMODEL_RAWID) ";
                    base.Update(modelSuspensionMstTblName, llfieldData, sWhereQuery, llstWhereData);
                    base.Delete(modelSuspensionMstTblName, sWhereQuery, llstWhereData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    //MODEL_RULE_OPT_MST_SPC
                    sWhereQuery =
                        " WHERE MODEL_RULE_RAWID IN (SELECT RAWID " +
                        "                           FROM " + modelRuleMstTblName +
                        "                           WHERE " + sb.ToString() + ") ";
                    base.Update(modelRuleOptMstTblName, llfieldData, sWhereQuery, llstWhereData);
                    base.Delete(modelRuleOptMstTblName, sWhereQuery, llstWhereData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    //MODEL_RULE_MST_SPC
                    //sWhereQuery =
                    //    " WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID " +
                    //    "                             FROM " + modelConfigMstTblName +
                    //    "                             WHERE MODEL_RAWID = :vMODEL_RAWID) ";
                    sWhereQuery = "WHERE " + sb.ToString();
                    base.Update(modelRuleMstTblName, llfieldData, sWhereQuery, llstWhereData);
                    base.Delete(modelRuleMstTblName, sWhereQuery, llstWhereData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    //MODEL_CONTEXT_MST_SPC
                    base.Update(modelContextMstTblName, llfieldData, sWhereQuery, llstWhereData);
                    base.Delete(modelContextMstTblName, sWhereQuery, llstWhereData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    //MODEL_CONFIG_OPT_MST_SPC
                    base.Update(modelConfigOptMstTblName, llfieldData, sWhereQuery, llstWhereData);
                    base.Delete(modelConfigOptMstTblName, sWhereQuery, llstWhereData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    //MODEL_CHART_UDC_MST_SPC
                    base.Update(modelChartUdcMstTblName, llfieldData, sWhereQuery, llstWhereData);
                    base.Delete(modelChartUdcMstTblName, sWhereQuery, llstWhereData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    //MODEL_AUTOCALC_MST_SPC
                    base.Update(modelAutoCalcMstTblName, llfieldData, sWhereQuery, llstWhereData);
                    base.Delete(modelAutoCalcMstTblName, sWhereQuery, llstWhereData);


                    base.Delete(modelAutoCalcResultTblName, sWhereQuery, llstWhereData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    if (!string.IsNullOrEmpty(modelConfigRawid))
                    {
                        //MODEL_CONFIG_MST_SPC
                        //sWhereQuery = "WHERE MODEL_RAWID = :vMODEL_RAWID";
                        sb.Clear();
                        sb.AppendFormat("WHERE RAWID IN ({0}) ", modelConfigRawid);
                        base.Update(modelConfigMstTblName, llfieldData, sb.ToString(), llstWhereData);
                        base.Delete(modelConfigMstTblName, sb.ToString(), llstWhereData);
                    }

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    if (!string.IsNullOrEmpty(modelRawid))
                    {
                        //MODEL_CONFIG_MST_SPC
                        //sWhereQuery = "WHERE MODEL_RAWID = :vMODEL_RAWID";
                        sb.Clear();
                        sb.AppendFormat("WHERE MODEL_RAWID IN ({0}) ", modelRawid);
                        base.Update(modelConfigMstTblName, llfieldData, sb.ToString(), llstWhereData);
                        base.Delete(modelConfigMstTblName, sb.ToString(), llstWhereData);

                        //MODEL_MST_SPC
                        //sWhereQuery = "WHERE RAWID = :vMODEL_RAWID";
                        sb.Clear();
                        sb.AppendFormat("WHERE RAWID IN ({0}) ", modelRawid);
                        base.Update(modelMstTblName, llfieldData, sb.ToString(), llstWhereData);
                        base.Delete(modelMstTblName, sb.ToString(), llstWhereData);
                    }

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsResult;
                    }

                    base.Commit();
                }
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dsResult, 0, "", ex.Message);
                base.RollBack();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsResult;
        }


        public DataSet GetLatestOocTrxData(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);
                sb.Append(" SELECT * FROM (                                             ");
                sb.Append(" SELECT MODEL_CONFIG_RAWID,OOC_DTTS,RAWID FROM OOC_TRX_SPC   ");
                sb.Append(" WHERE MODEL_CONFIG_RAWID = :MODEL_CONFIG_RAWID              ");
                sb.Append(" ORDER BY OOC_DTTS DESC                                      ");
                sb.Append(" ) WHERE ROWNUM =1                                           ");
                queryParam.Add("MODEL_CONFIG_RAWID", llstParam["MODEL_CONFIG_RAWID"]);
                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }


        public DataSet GetTraceModelRuningSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);
                string groupColumn = string.Empty;
                string groupLevel = llstParam["GROUP_LEVEL"].ToString();

                if (Definition.CONDITION_KEY_AREA.Equals(groupLevel))
                {
                    groupColumn = groupLevel + " AS GROUP_LEVEL,AREA_RAWID AS GROUP_VALUE";
                    groupLevel = groupLevel + ",AREA_RAWID";
                }
                else if (Definition.COL_CHAMBER.Equals(groupLevel))
                {
                    groupColumn = "ALIAS AS GROUP_LEVEL,a.EQP_MODULE_ID AS GROUP_VALUE";
                    groupLevel = "ALIAS,a.EQP_MODULE_ID";
                }
                else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
                {
                    groupColumn = "RECIPE_ID AS GROUP_LEVEL,RECIPE_ID AS GROUP_VALUE";
                    groupLevel = "RECIPE_ID";
                }
                else
                {
                    groupColumn = groupLevel + " AS GROUP_LEVEL," + groupLevel + " AS GROUP_VALUE";
                }

                sb.Append(" WITH BASE_DATA AS (                                                  ");
                sb.Append(" SELECT LOT_ID,SUBSTRATE_ID,                                                  ");
                sb.Append(groupColumn);
                sb.Append(" 	,SUM(CASE WHEN COALESCE(A.VALUE, 0) > COALESCE(A.USL, VALUE) OR COALESCE(A.VALUE, 0) < COALESCE(A.LSL, VALUE) THEN 1 ELSE 0 END) OOS,  ");
                sb.Append(" 	SUM(CASE WHEN (COALESCE(A.VALUE, 0) <= COALESCE(A.USL, VALUE) AND COALESCE(A.VALUE, 0) > COALESCE(A.UCL, VALUE))                     ");
                sb.Append(" 	OR (COALESCE(A.VALUE, 0) < COALESCE(A.LCL, VALUE) AND COALESCE(A.VALUE, 0) >= COALESCE(A.LSL, VALUE)) THEN 1 ELSE 0 END) AS OOC   ");
                sb.Append(" FROM EQP_FAULT_TRX_FDC a JOIN EQP_MST_PP b ON a.EQP_MODULE_ID =b.MODULE_ID    ");
                sb.Append(" JOIN AREA_MST_PP c ON b.AREA_RAWID =c.RAWID                         ");
                sb.Append(" JOIN EQP_TRACE_SPEC_MST_FDC D ON A.TRACE_MODEL_RAWID =D.RAWID  WHERE 1=1     ");

                // DateTime
                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                sb.AppendLine(" AND a.FAULT_DTTS > :START_DTTS ");
                sb.AppendLine(" AND a.FAULT_DTTS <= :END_DTTS ");

                LinkedList whereFieldData = new LinkedList();

                whereFieldData.Add("START_DTTS", dtStartTime);
                whereFieldData.Add("END_DTTS", dtEndTime);


                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.EQP_ID IN ({0}) ", eqpId);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.MODULE_ID IN ({0}) ", moduleId);
                    }
                }
                sb.Append(" GROUP BY ").Append(groupLevel).Append(",LOT_ID,SUBSTRATE_ID");
                sb.Append(" ) ");
                sb.Append(" SELECT GROUP_LEVEL,GROUP_VALUE,SUM(CASE WHEN OOS>0 THEN 1 ELSE 0 END) OOS, ");
                sb.Append(" SUM(CASE WHEN OOS<1 AND OOC>0 THEN 1 ELSE 0 END) OOC FROM BASE_DATA ");
                sb.Append("  GROUP BY GROUP_LEVEL,GROUP_VALUE ");



                dsReturn = this.Query(sb.ToString(), whereFieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetTraceModelDetailRuningSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            StringBuilder whereSb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);


                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                LinkedList whereFieldData = new LinkedList();
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_ID IN ({0}) ", eqpId);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.MODULE_ID IN ({0}) ", moduleId);
                    }
                }
                sb.Append(" WITH WAFER_DATA AS (                                                                                                                  ");
                sb.Append(" SELECT DISTINCT A.EQP_MODULE_ID,A.LOT_ID,A.SUBSTRATE_ID FROM EQP_TRACE_TRX_FDC A                 ");
                sb.Append(" JOIN EQP_MST_PP C ON A.EQP_MODULE_ID =C.MODULE_ID                            ");

                //sb.Append(" 	WHERE ((A.START_DTTS >= :vSTART_DTTS_1                        ");
                //sb.Append(" 		AND A.START_DTTS <= :vEND_DTTS_1)                   ");
                //sb.Append(" 		OR (A.START_DTTS >= :vSTART_DTTS_2                    ");
                //sb.Append(" 			AND A.END_DTTS <= :vEND_DTTS_2)               ");
                //sb.Append(" 			OR (A.END_DTTS >= :vSTART_DTTS_3                ");
                //sb.Append(" 				AND A.END_DTTS < :vEND_DTTS_3))          ");
                //whereFieldData.Add("vSTART_DTTS_1", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_1", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_2", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_2", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_3", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_3", dtEndTime);
                sb.Append(" 	WHERE A.START_DTTS >= :vSTART_DTTS_1                        ");
                sb.Append(" 		AND A.START_DTTS <= :vEND_DTTS_1                   ");
                whereFieldData.Add("vSTART_DTTS_1", dtStartTime);
                whereFieldData.Add("vEND_DTTS_1", dtEndTime);
                sb.Append(whereSb);
                //sb.Append(" GROUP BY A.EQP_MODULE_ID,A.SUBSTRATE_ID                                            ");
                sb.Append(" ),                                            ");

                sb.Append(" WAFER_COUNT AS (                                                                                                                  ");
                sb.Append(" SELECT A.EQP_MODULE_ID,COUNT(1) WAFER_COUNT FROM WAFER_DATA A                 ");
                sb.Append(" GROUP BY A.EQP_MODULE_ID                                            ");
                sb.Append(" ),                                            ");

                sb.Append(" BASE_DATA AS (                                                                                                                  ");
                sb.Append(" SELECT                                                                                                                               ");
                sb.Append(" 	B.RAWID,A.LOT_ID,A.SUBSTRATE_ID,C.EQP_ID,B.EQP_MODULE_ID,C.ALIAS,                                                                                        ");
                sb.Append(" 	B.EQP_PARAM_ALIAS,B.PRODUCT_ID,B.EQP_RECIPE_ID,B.EQP_STEP_ID,VALUE,USL,UCL,LCL,LSL,                                              ");
                sb.Append(" 	CASE WHEN COALESCE(A.VALUE, 0) > COALESCE(A.USL, VALUE) OR COALESCE(A.VALUE, 0) < COALESCE(A.LSL, VALUE) THEN 1 ELSE 0 END OOS,  ");
                sb.Append(" 	CASE WHEN (COALESCE(A.VALUE, 0) <= COALESCE(A.USL, VALUE) AND COALESCE(A.VALUE, 0) > COALESCE(A.UCL, VALUE))                     ");
                sb.Append(" 	OR (COALESCE(A.VALUE, 0) < COALESCE(A.LCL, VALUE) AND COALESCE(A.VALUE, 0) >= COALESCE(A.LSL, VALUE)) THEN 1 ELSE 0 END AS OOC   ");
                sb.Append(" FROM EQP_FAULT_TRX_FDC A                                                                                                             ");
                sb.Append(" JOIN EQP_TRACE_SPEC_MST_FDC B ON A.TRACE_MODEL_RAWID =B.RAWID                                                                        ");
                sb.Append(" JOIN EQP_MST_PP C ON A.EQP_MODULE_ID = C.MODULE_ID                                                                                   ");
                sb.Append(" JOIN AREA_MST_PP D ON C.AREA_RAWID = D.RAWID                                                                                         ");

                whereSb.AppendLine(" WHERE a.FAULT_DTTS > :START_DTTS ");
                whereSb.AppendLine(" AND a.FAULT_DTTS <= :END_DTTS ");
                whereFieldData.Add("START_DTTS", dtStartTime);
                whereFieldData.Add("END_DTTS", dtEndTime);
                sb.Append(whereSb);

                sb.Append(" ),FAULT_DATA AS (                                                                                             ");
                sb.Append(" SELECT                                                                                                        ");
                sb.Append(" 	RAWID,EQP_ID,EQP_MODULE_ID,ALIAS,EQP_PARAM_ALIAS,PRODUCT_ID,EQP_RECIPE_ID,EQP_STEP_ID,                    ");
                sb.Append(" 	CASE WHEN SUM(OOS)>0 THEN 1 ELSE 0 END OOS,CASE WHEN SUM(OOS)<1 AND SUM(OOC)>0 THEN 1 ELSE 0 END  OOC     ");
                sb.Append(" FROM BASE_DATA                                                                                                ");
                sb.Append(" GROUP BY RAWID,EQP_ID,EQP_MODULE_ID,ALIAS,EQP_PARAM_ALIAS,PRODUCT_ID,EQP_RECIPE_ID,EQP_STEP_ID,LOT_ID,SUBSTRATE_ID   ");
                sb.Append(" ),FAULT_COUNT AS (                                                                                            ");
                sb.Append(" SELECT                                                                                                        ");
                sb.Append(" 	RAWID,EQP_ID,EQP_MODULE_ID,ALIAS,EQP_PARAM_ALIAS,PRODUCT_ID,EQP_RECIPE_ID,EQP_STEP_ID,                    ");
                sb.Append(" 	SUM(OOS) OOS_COUNT,SUM(OOC) OOC_COUNT,COUNT(1) FAULT_COUNT FROM FAULT_DATA                               ");
                sb.Append(" GROUP BY RAWID,EQP_ID,EQP_MODULE_ID,ALIAS,EQP_PARAM_ALIAS,PRODUCT_ID,EQP_RECIPE_ID,EQP_STEP_ID                ");
                sb.Append(")                                                ");

                sb.Append(" SELECT                                                                                                                               ");
                sb.Append(" 	RAWID,EQP_ID,FAULT_COUNT.EQP_MODULE_ID,ALIAS,EQP_PARAM_ALIAS,PRODUCT_ID,EQP_RECIPE_ID,EQP_STEP_ID,                                           ");
                sb.Append(" 	 OOS_COUNT,OOC_COUNT,OOS_COUNT+OOC_COUNT AS OOC_OOS_COUNT,                                                ");
                sb.Append(" 	TO_CHAR(ROUND(OOS_COUNT*100/WAFER_COUNT,2),'FM990.00')||'%' OOS_RATIO,                                                        ");
                sb.Append(" 	TO_CHAR(ROUND(OOC_COUNT*100/WAFER_COUNT,2),'FM990.00')||'%' OOC_RATIO,                                                         ");
                sb.Append(" 	TO_CHAR(ROUND((OOC_COUNT+OOS_COUNT)*100/WAFER_COUNT,2),'FM990.00')||'%' OOC_OOS_RATIO                                                         ");
                sb.Append(" FROM FAULT_COUNT LEFT JOIN  WAFER_COUNT ON FAULT_COUNT.EQP_MODULE_ID=WAFER_COUNT.EQP_MODULE_ID                ");

                dsReturn = this.Query(sb.ToString(), whereFieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetTraceModelDetailLOWRuningSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            StringBuilder whereSb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);

                string type = llstParam["DATA_TYPE"].ToString();

                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                string groupColumn = string.Empty, dataGroupColumn = string.Empty;
                string groupLevel = llstParam["GROUP_LEVEL"].ToString(), dataGroupLevel = string.Empty;
                if (Definition.CONDITION_KEY_AREA.Equals(groupLevel))
                {
                    groupColumn = groupLevel + " AS GROUP_LEVEL,";
                    dataGroupColumn = "D.AREA AS GROUP_LEVEL,";
                    dataGroupLevel = "D.AREA";
                }
                else if (Definition.COL_CHAMBER.Equals(groupLevel))
                {
                    groupColumn = "EQP_ID||':'||ALIAS AS GROUP_LEVEL,";
                    groupLevel = "ALIAS,EQP_ID,EQP_MODULE_ID";
                    dataGroupColumn = "C.EQP_ID||':'||C.ALIAS AS GROUP_LEVEL,";
                    dataGroupLevel = "C.ALIAS,C.EQP_ID,A.EQP_MODULE_ID";
                }
                else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
                {
                    groupColumn = "RECIPE_ID AS GROUP_LEVEL,";
                    groupLevel = "RECIPE_ID";
                    dataGroupColumn = "A.RECIPE_ID AS GROUP_LEVEL,";
                    dataGroupLevel = "A.RECIPE_ID";
                }
                else
                {
                    groupColumn = groupLevel + " AS GROUP_LEVEL,";
                    dataGroupColumn = groupColumn;
                    dataGroupLevel = groupLevel;
                }

                LinkedList whereFieldData = new LinkedList();
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_ID IN ({0}) ", eqpId);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.MODULE_ID IN ({0}) ", moduleId);
                    }
                }
                sb.Append(" WITH WAFER_DATA AS (                                                                                                                  ");
                sb.Append(" SELECT DISTINCT ").Append(dataGroupColumn).Append(type);
                sb.Append(" FROM EQP_TRACE_TRX_FDC A                                     ");
                sb.Append(" JOIN EQP_MST_PP C ON A.EQP_MODULE_ID =C.MODULE_ID            ");
                sb.Append(" JOIN AREA_MST_PP D ON C.AREA_RAWID = D.RAWID                 ");
                //sb.Append(" 	WHERE ((A.START_DTTS >= :vSTART_DTTS_1                   ");
                //sb.Append(" 		AND A.START_DTTS <= :vEND_DTTS_1)                    ");
                //sb.Append(" 		OR (A.START_DTTS >= :vSTART_DTTS_2                   ");
                //sb.Append(" 			AND A.END_DTTS <= :vEND_DTTS_2)                  ");
                //sb.Append(" 			OR (A.END_DTTS >= :vSTART_DTTS_3                 ");
                //sb.Append(" 				AND A.END_DTTS < :vEND_DTTS_3))              ");
                //whereFieldData.Add("vSTART_DTTS_1", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_1", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_2", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_2", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_3", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_3", dtEndTime);
                sb.Append(" 	WHERE A.START_DTTS >= :vSTART_DTTS_1                   ");
                sb.Append(" 		AND A.START_DTTS <= :vEND_DTTS_1                    ");
                whereFieldData.Add("vSTART_DTTS_1", dtStartTime);
                whereFieldData.Add("vEND_DTTS_1", dtEndTime);
                sb.Append(whereSb);
                //sb.Append(" GROUP BY ").Append(dataGroupLevel).Append(",").Append(type);
                sb.Append(" ),                                                           ");

                sb.Append(" WAFER_COUNT AS (                                                                                                                  ");
                sb.Append(" SELECT A.GROUP_LEVEL,COUNT(1) WAFER_COUNT FROM WAFER_DATA A  ");
                sb.Append(" GROUP BY A.GROUP_LEVEL                                       ");
                sb.Append(" ),                                                           ");

                sb.Append(" BASE_DATA AS (                                                                                                                  ");
                sb.Append(" SELECT                                                                                                                               ");
                sb.Append(" 	B.RAWID,").Append(type).Append(",C.EQP_ID,B.EQP_MODULE_ID,C.ALIAS,D.AREA,C.EQP_MODEL,                                                      ");
                sb.Append(" 	B.EQP_PARAM_ALIAS,A.PRODUCT_ID,A.RECIPE_ID,A.STEP_ID,VALUE,USL,UCL,LCL,LSL,                                              ");
                sb.Append(" 	CASE WHEN COALESCE(A.VALUE, 0) > COALESCE(A.USL, VALUE) OR COALESCE(A.VALUE, 0) < COALESCE(A.LSL, VALUE) THEN 1 ELSE 0 END OOS,  ");
                sb.Append(" 	CASE WHEN (COALESCE(A.VALUE, 0) <= COALESCE(A.USL, VALUE) AND COALESCE(A.VALUE, 0) > COALESCE(A.UCL, VALUE))                     ");
                sb.Append(" 	OR (COALESCE(A.VALUE, 0) < COALESCE(A.LCL, VALUE) AND COALESCE(A.VALUE, 0) >= COALESCE(A.LSL, VALUE)) THEN 1 ELSE 0 END AS OOC   ");
                sb.Append(" FROM EQP_FAULT_TRX_FDC A                                                                                                             ");
                sb.Append(" JOIN EQP_TRACE_SPEC_MST_FDC B ON A.TRACE_MODEL_RAWID =B.RAWID                                                                        ");
                sb.Append(" JOIN EQP_MST_PP C ON A.EQP_MODULE_ID = C.MODULE_ID                                                                                   ");
                sb.Append(" JOIN AREA_MST_PP D ON C.AREA_RAWID = D.RAWID                                                                                         ");

                whereSb.AppendLine(" WHERE a.FAULT_DTTS > :START_DTTS ");
                whereSb.AppendLine(" AND a.FAULT_DTTS <= :END_DTTS ");
                whereFieldData.Add("START_DTTS", dtStartTime);
                whereFieldData.Add("END_DTTS", dtEndTime);
                sb.Append(whereSb);

                sb.Append(" ),FAULT_DATA AS (                                                                                             ");
                sb.Append(" SELECT                                                                                                        ");
                sb.Append(groupColumn).Append(type).Append(",");
                sb.Append(" 	CASE WHEN SUM(OOS)>0 THEN 1 ELSE 0 END OOS,CASE WHEN SUM(OOS)<0 AND SUM(OOC)>0 THEN 1 ELSE 0 END  OOC     ");
                sb.Append(" FROM BASE_DATA                                                                                                ");
                sb.Append(" GROUP BY ").Append(groupLevel).Append(",").Append(type);
                sb.Append(" ),FAULT_COUNT AS (                                                                                            ");
                sb.Append(" SELECT                                                                                                        ");
                sb.Append(" 	GROUP_LEVEL,SUM(OOS) OOS_COUNT,SUM(OOC) OOC_COUNT,COUNT(1) FAULT_COUNT FROM FAULT_DATA                    ");
                sb.Append(" GROUP BY GROUP_LEVEL");
                sb.Append(")                                                ");

                sb.Append(" SELECT                                                                                                                               ");
                sb.Append(" 	FAULT_COUNT.GROUP_LEVEL,OOS_COUNT,OOC_COUNT,OOS_COUNT+OOC_COUNT AS OOC_OOS_COUNT,                                                ");
                sb.Append(" 	TO_CHAR(ROUND(OOS_COUNT*100/WAFER_COUNT,2),'FM990.00')||'%' OOS_RATIO,                                                        ");
                sb.Append(" 	TO_CHAR(ROUND(OOC_COUNT*100/WAFER_COUNT,2),'FM990.00')||'%' OOC_RATIO,                                                         ");
                sb.Append(" 	TO_CHAR(ROUND((OOC_COUNT+OOS_COUNT)*100/WAFER_COUNT,2),'FM990.00')||'%' OOC_OOS_RATIO                                                         ");
                sb.Append(" FROM FAULT_COUNT LEFT JOIN  WAFER_COUNT ON FAULT_COUNT.GROUP_LEVEL=WAFER_COUNT.GROUP_LEVEL                ");

                dsReturn = this.Query(sb.ToString(), whereFieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }


        public DataSet GetSpcModelRuningSummary_ModelConfigRawid(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);
                string groupColumn = string.Empty;
                string groupLevel = llstParam["GROUP_LEVEL"].ToString();

                if (Definition.CONDITION_KEY_AREA.Equals(groupLevel))
                {
                    groupColumn = "C." + groupLevel + " AS GROUP_LEVEL,B.AREA_RAWID AS GROUP_VALUE";
                    groupLevel = "C." + groupLevel + ",b.AREA_RAWID";
                }
                else if (Definition.COL_CHAMBER.Equals(groupLevel))
                {
                    groupColumn = "b.ALIAS AS GROUP_LEVEL,b.MODULE_ID AS GROUP_VALUE";
                    groupLevel = "b.ALIAS,b.MODULE_ID";
                }
                else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
                {
                    groupColumn = "RECIPE_ID AS GROUP_LEVEL,RECIPE_ID AS GROUP_VALUE";
                    groupLevel = "RECIPE_ID";
                }
                else
                {
                    groupColumn = "b." + groupLevel + " AS GROUP_LEVEL," + "b." + groupLevel + " AS GROUP_VALUE";
                    groupLevel = "b." + groupLevel;
                }
                sb.Append(" SELECT DISTINCT A.MODEL_CONFIG_RAWID                                ");
                sb.Append(" FROM OOC_TRX_SPC a JOIN EQP_MST_PP b ON a.MODULE_ID =b.MODULE_ID    ");
                sb.Append(" INNER JOIN MODEL_CONFIG_MST_SPC m ON a.MODEL_CONFIG_RAWID = m.RAWID                         ");
                sb.Append(" JOIN AREA_MST_PP c ON b.AREA_RAWID =c.RAWID WHERE 1=1     ");

                // DateTime
                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                sb.AppendLine(" AND a.OOC_DTTS > :START_DTTS ");
                sb.AppendLine(" AND a.OOC_DTTS <= :END_DTTS ");

                LinkedList whereFieldData = new LinkedList();

                whereFieldData.Add("START_DTTS", dtStartTime);
                whereFieldData.Add("END_DTTS", dtEndTime);


                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.EQP_ID IN ({0}) ", eqpId);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.MODULE_ID IN ({0}) ", moduleId);
                    }
                }
                dsReturn = this.Query(sb.ToString(), whereFieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSpcModelRuningSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);
                string groupColumn = string.Empty;
                string groupLevel = llstParam["GROUP_LEVEL"].ToString();

                if (Definition.CONDITION_KEY_AREA.Equals(groupLevel))
                {
                    groupColumn = "C." + groupLevel + " AS GROUP_LEVEL,B.AREA_RAWID AS GROUP_VALUE";
                    groupLevel = "C." + groupLevel + ",b.AREA_RAWID";
                }
                else if (Definition.COL_CHAMBER.Equals(groupLevel))
                {
                    groupColumn = "b.ALIAS AS GROUP_LEVEL,b.MODULE_ID AS GROUP_VALUE";
                    groupLevel = "b.ALIAS,b.MODULE_ID";
                }
                else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
                {
                    groupColumn = "RECIPE_ID AS GROUP_LEVEL,RECIPE_ID AS GROUP_VALUE";
                    groupLevel = "RECIPE_ID";
                }
                else
                {
                    groupColumn = "b." + groupLevel + " AS GROUP_LEVEL," + "b." + groupLevel + " AS GROUP_VALUE";
                    groupLevel = "b." + groupLevel;
                }
                sb.Append(" WITH RULE_INFO AS (                                          ");
                sb.Append(" SELECT DISTINCT RMS.SPC_RULE_NO,CASE WHEN OPTION_NAME='USL' OR OPTION_NAME='LSL' THEN 'OOS' ELSE 'OOC' END FAULT_LEVEL       ");
                sb.Append(" FROM RULE_MST_SPC RMS LEFT JOIN RULE_OPT_MST_SPC ROMS ON                                                                        ");
                sb.Append(" 	ROMS.RULE_RAWID = RMS.RAWID                                                   ");
                sb.Append(" ),                                                           ");
                sb.Append(" BASE_DATA AS (                                               ");
                sb.Append(" SELECT  LOT_ID,SUBSTRATE_ID,                                        ");
                sb.Append(groupColumn);
                sb.Append(" ,SUM(CASE WHEN FAULT_LEVEL='OOS' THEN 0 ELSE 1 END) OOC,                    ");
                sb.Append(" SUM(CASE WHEN FAULT_LEVEL='OOS' THEN 1 ELSE 0 END) OOS                     ");
                sb.Append(" FROM OOC_TRX_SPC a JOIN EQP_MST_PP b ON a.MODULE_ID =b.MODULE_ID    ");
                sb.Append(" INNER JOIN MODEL_CONFIG_MST_SPC m ON a.MODEL_CONFIG_RAWID = m.RAWID                         ");
                sb.Append(" JOIN AREA_MST_PP c ON b.AREA_RAWID =c.RAWID                         ");
                sb.Append(" LEFT JOIN RULE_INFO ro ON a.RULE_NO = ro.SPC_RULE_NO  WHERE 1=1     ");

                // DateTime
                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                sb.AppendLine(" AND a.OOC_DTTS > :START_DTTS ");
                sb.AppendLine(" AND a.OOC_DTTS <= :END_DTTS ");

                LinkedList whereFieldData = new LinkedList();

                whereFieldData.Add("START_DTTS", dtStartTime);
                whereFieldData.Add("END_DTTS", dtEndTime);


                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND b.EQP_ID IN ({0}) ", eqpId);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.MODULE_ID IN ({0}) ", moduleId);
                    }
                }
                sb.Append(" GROUP BY ").Append(groupLevel).Append(",LOT_ID,SUBSTRATE_ID");
                sb.Append(" ) ");
                sb.Append(" SELECT GROUP_LEVEL,GROUP_VALUE,SUM(CASE WHEN OOS>0 THEN 1 ELSE 0 END) OOS, ");
                sb.Append(" SUM(CASE WHEN OOS<1 AND OOC>0 THEN 1 ELSE 0 END) OOC FROM BASE_DATA ");
                sb.Append("  GROUP BY GROUP_LEVEL,GROUP_VALUE ");



                dsReturn = this.Query(sb.ToString(), whereFieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSpcModelDetailRuningSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            StringBuilder whereSb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);


                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                LinkedList whereFieldData = new LinkedList();
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_ID IN ({0}) ", eqpId);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.MODULE_ID IN ({0}) ", moduleId);
                    }
                }

                if (llstParam["MODEL_CONFIG_RAWID"] != null)
                {
                    whereSb.AppendFormat(" AND A.MODEL_CONFIG_RAWID IN ({0}) ", llstParam["MODEL_CONFIG_RAWID"]);
                }

                sb.Append(" WITH RULE_INFO AS (                                                                                                             ");
                sb.Append(" SELECT DISTINCT RMS.SPC_RULE_NO,CASE WHEN OPTION_NAME='USL' OR OPTION_NAME='LSL' THEN 'OOS' ELSE 'OOC' END FAULT_LEVEL       ");
                sb.Append(" FROM RULE_MST_SPC RMS LEFT JOIN RULE_OPT_MST_SPC ROMS ON                                                                        ");
                sb.Append(" 	ROMS.RULE_RAWID = RMS.RAWID                                                   ");
                sb.Append(" ),                                                                                                                              ");
                sb.Append(" BASE_DATA AS (                                                                                                                  ");
                sb.Append(" SELECT LOT_ID,SUBSTRATE_ID,RULE_NO,MODEL_CONFIG_RAWID,A.MODULE_ID, AREA AS GROUP_LEVEL                                                 ");
                sb.Append(" FROM OOC_TRX_SPC A JOIN EQP_MST_PP C ON A.MODULE_ID = C.MODULE_ID                                                               ");
                sb.Append(" JOIN AREA_MST_PP D ON C.AREA_RAWID = D.RAWID                                                                                    ");

                sb.AppendLine(" WHERE A.OOC_DTTS > :START_DTTS ");
                sb.AppendLine(" AND A.OOC_DTTS <= :END_DTTS ");
                whereFieldData.Add("START_DTTS", dtStartTime);
                whereFieldData.Add("END_DTTS", dtEndTime);
                sb.Append(whereSb);
                //sb.Append(" ),MODEL_MODULE_INFO AS (                                                                                                          ");
                //sb.Append(" SELECT MODEL_CONFIG_RAWID,MODULE_ID FROM BASE_DATA GROUP BY MODEL_CONFIG_RAWID,MODULE_ID                                        ");
                //sb.Append(" ),                                                                                                                              ");
                //sb.Append(" TRACE_DATA AS (                                                                                                                 ");
                //sb.Append(" SELECT A.SUBSTRATE_ID,A.EQP_MODULE_ID FROM EQP_TRACE_TRX_FDC A                                                                  ");
                //sb.Append(" JOIN EQP_MST_PP C ON A.EQP_MODULE_ID = C.MODULE_ID                                                                              ");
                //sb.Append(" 	WHERE ((A.START_DTTS >= :vSTART_DTTS_1                        ");
                //sb.Append(" 		AND A.START_DTTS <= :vEND_DTTS_1)                   ");
                //sb.Append(" 		OR (A.START_DTTS >= :vSTART_DTTS_2                    ");
                //sb.Append(" 			AND A.END_DTTS <= :vEND_DTTS_2)               ");
                //sb.Append(" 			OR (A.END_DTTS >= :vSTART_DTTS_3                ");
                //sb.Append(" 				AND A.END_DTTS < :vEND_DTTS_3))          ");
                //whereFieldData.Add("vSTART_DTTS_1", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_1", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_2", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_2", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_3", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_3", dtEndTime);
                //sb.Append(whereSb);
                //sb.Append(" GROUP BY A.EQP_MODULE_ID, A.SUBSTRATE_ID                                                                                        ");
                //sb.Append(" ),                                                                                                                              ");
                //sb.Append(" DATA_COUNT AS (                                                                                                                 ");
                //sb.Append(" SELECT MODEL_CONFIG_RAWID,COUNT(1) DATA_COUNT FROM ( SELECT MODEL_CONFIG_RAWID,SUBSTRATE_ID                                     ");
                //sb.Append(" FROM MODEL_MODULE_INFO LEFT JOIN TRACE_DATA ON MODEL_MODULE_INFO.MODULE_ID=TRACE_DATA.EQP_MODULE_ID                             ");
                //sb.Append(" GROUP BY MODEL_CONFIG_RAWID,SUBSTRATE_ID )GROUP BY MODEL_CONFIG_RAWID                                                           ");
                sb.Append(" ),                                                                                                                              ");
                sb.Append(" FAULT_DATA AS (                                                                                                                 ");
                sb.Append(" SELECT MC.RAWID,M.SPC_MODEL_NAME,MC.PARAM_ALIAS ,MC.MAIN_YN ,LOT_ID,SUBSTRATE_ID,GROUP_LEVEL,                                          ");
                sb.Append(" SUM(CASE WHEN FAULT_LEVEL='OOS' THEN 0 ELSE 1 END) OOC,                    ");
                sb.Append(" SUM(CASE WHEN FAULT_LEVEL='OOS' THEN 1 ELSE 0 END) OOS                     ");
                sb.Append(" FROM BASE_DATA A JOIN MODEL_CONFIG_MST_SPC MC ON A.MODEL_CONFIG_RAWID = MC.RAWID                                                ");
                sb.Append(" JOIN MODEL_MST_SPC M ON MC.MODEL_RAWID =M.RAWID LEFT JOIN RULE_INFO RO ON A.RULE_NO = RO.SPC_RULE_NO                            ");
                sb.Append(" GROUP BY MC.RAWID,M.SPC_MODEL_NAME,MC.PARAM_ALIAS,MC.MAIN_YN,LOT_ID, SUBSTRATE_ID,GROUP_LEVEL)	                                        ");
                //sb.Append(" ),FAULT_COUNT AS (                                                                                                                ");
                sb.Append(" SELECT RAWID,SPC_MODEL_NAME,PARAM_ALIAS ,MAIN_YN,GROUP_LEVEL,SUM(OOS) OOS_COUNT,SUM(OOC) OOC_COUNT,COUNT(1) OOC_OOS_COUNT FROM (  ");
                sb.Append(" SELECT RAWID,SPC_MODEL_NAME,PARAM_ALIAS ,MAIN_YN,LOT_ID,SUBSTRATE_ID,GROUP_LEVEL,                                                      ");
                sb.Append(" SUM(CASE WHEN OOS>0 THEN 1 ELSE 0 END) OOS, SUM(CASE WHEN OOS<1 AND OOC>0 THEN 1 ELSE 0 END) OOC                                ");
                sb.Append(" FROM FAULT_DATA GROUP BY RAWID,SPC_MODEL_NAME,PARAM_ALIAS ,MAIN_YN ,LOT_ID,SUBSTRATE_ID,GROUP_LEVEL                                    ");
                sb.Append(" )GROUP BY RAWID,SPC_MODEL_NAME,PARAM_ALIAS ,MAIN_YN,GROUP_LEVEL                                                                 ");
                //sb.Append(" )                                                                                                                               ");
                //sb.Append(" SELECT RAWID,SPC_MODEL_NAME,PARAM_ALIAS ,MAIN_YN ,GROUP_LEVEL,OOS_COUNT,OOC_COUNT,OOS_COUNT + OOC_COUNT AS OOC_OOS_COUNT,       ");
                //sb.Append(" TO_CHAR(ROUND(OOS_COUNT * 100 / DATA_COUNT, 2),'FM990.00')|| '%' OOS_RATIO, TO_CHAR(ROUND(OOC_COUNT * 100 / DATA_COUNT, 2),'FM990.00')|| '%' OOC_RATIO,                 ");
                //sb.Append(" TO_CHAR(ROUND((OOC_COUNT + OOS_COUNT)* 100 / DATA_COUNT, 2),'FM990.00')|| '%' OOC_OOS_RATIO                                                         ");
                //sb.Append(" FROM FAULT_COUNT LEFT JOIN DATA_COUNT ON FAULT_COUNT.RAWID=MODEL_CONFIG_RAWID                                                   ");

                dsReturn = this.Query(sb.ToString(), whereFieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                    return dsReturn;
                }

                //DataSet dsWaferCount = this.GetSPCModelWaferCount(param);

                //if (base.ErrorMessage.Length > 0)
                //{
                //    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                //    return dsReturn;
                //}

                //var finalDt = (from a in dsReturn.Tables[0].AsEnumerable()
                //               join b in dsWaferCount.Tables[0].AsEnumerable()
                //               on a.Field<Decimal>("RAWID").ToString() equals b.Field<Decimal>("MODEL_CONFIG_RAWID").ToString()
                //               select new
                //               {
                //                   RAWID = a["RAWID"],
                //                   SPC_MODEL_NAME = a["SPC_MODEL_NAME"],
                //                   PARAM_ALIAS = a["PARAM_ALIAS"],
                //                   MAIN_YN = a["MAIN_YN"],
                //                   GROUP_LEVEL = a["GROUP_LEVEL"],
                //                   OOC_COUNT = a["OOC_COUNT"],
                //                   OOS_COUNT = a["OOS_COUNT"],
                //                   OOC_OOS_COUNT = a["OOC_OOS_COUNT"],
                //                   WAFER_COUNT = b["WAFER_COUNT"],
                //                   OOC_RATIO = b == null ? "0" : Math.Round(double.Parse(a["OOC_COUNT"].ToString()) * 100 / double.Parse(b["WAFER_COUNT"].ToString()), 2) + "%",
                //                   OOS_RATIO = b == null ? "0" : Math.Round(double.Parse(a["OOS_COUNT"].ToString()) * 100 / double.Parse(b["WAFER_COUNT"].ToString()), 2) + "%",
                //                   OOC_OOS_RATIO = b == null ? "0" : Math.Round(double.Parse(a["OOC_OOS_COUNT"].ToString()) * 100 / double.Parse(b["WAFER_COUNT"].ToString()), 2) + "%",
                //               }).ToList();
                //dsReturn = new DataSet();
                //dsReturn.Tables.Add(Common.DataTableExtend.ToDataTable(finalDt));
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSPCModelWaferCount(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            StringBuilder whereSb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);


                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_ID IN ({0}) ", eqpId);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.MODULE_ID IN ({0}) ", moduleId);
                    }
                }

                LinkedList whereFieldData = new LinkedList();

                sb.Append(" SELECT MODEL_CONFIG_RAWID,COUNT(1) WAFER_COUNT FROM (                                                     ");
                sb.Append(" SELECT DISTINCT TMP.MODEL_CONFIG_RAWID,TMP.LOT_ID,TMP.SUBSTRATE_ID                           ");
                sb.Append(" FROM (                                                                                        ");
                sb.Append(" SELECT T1.EQP_MODULE_ID,T1.LOT_ID,T1.SUBSTRATE_ID, T2.MODEL_CONFIG_RAWID FROM (                         ");
                sb.Append(" SELECT DISTINCT EQP_MODULE_ID,LOT_ID, SUBSTRATE_ID FROM EQP_TRACE_TRX_FDC A JOIN EQP_MST_PP C ON A.EQP_MODULE_ID = C.MODULE_ID                                                               ");
                sb.Append(" JOIN AREA_MST_PP D ON C.AREA_RAWID = D.RAWID                                                                                    ");
                sb.Append(" 	WHERE A.START_DTTS >= :vSTART_DTTS_1                        ");
                sb.Append(" 		AND A.START_DTTS <= :vEND_DTTS_1                   ");
                whereFieldData.Add("vSTART_DTTS_1", dtStartTime);
                whereFieldData.Add("vEND_DTTS_1", dtEndTime);
                sb.Append(whereSb);
                //sb.Append(" 	WHERE ((A.START_DTTS >= :vSTART_DTTS_1                        ");
                //sb.Append(" 		AND A.START_DTTS <= :vEND_DTTS_1)                   ");
                //sb.Append(" 		OR (A.START_DTTS >= :vSTART_DTTS_2                    ");
                //sb.Append(" 			AND A.END_DTTS <= :vEND_DTTS_2)               ");
                //sb.Append(" 			OR (A.END_DTTS >= :vSTART_DTTS_3                ");
                //sb.Append(" 				AND A.END_DTTS < :vEND_DTTS_3))          ");
                //whereFieldData.Add("vSTART_DTTS_1", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_1", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_2", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_2", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_3", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_3", dtEndTime);
                //sb.Append(" GROUP BY EQP_MODULE_ID,SUBSTRATE_ID                                                           ");
                sb.Append(" ) T1                                                                                          ");
                sb.Append(" INNER JOIN (                                                                                  ");
                sb.Append(" SELECT DISTINCT A.MODULE_ID,MODEL_CONFIG_RAWID FROM OOC_TRX_SPC A JOIN MODEL_CONFIG_MST_SPC B ON A.MODEL_CONFIG_RAWID=B.RAWID   ");
                sb.Append("  JOIN EQP_MST_PP C ON A.MODULE_ID = C.MODULE_ID                                                               ");
                sb.Append(" JOIN AREA_MST_PP D ON C.AREA_RAWID = D.RAWID                                                                                    ");
                sb.AppendLine(" WHERE A.OOC_DTTS > :START_DTTS ");
                sb.AppendLine(" AND A.OOC_DTTS <= :END_DTTS ");
                whereFieldData.Add("START_DTTS", dtStartTime);
                whereFieldData.Add("END_DTTS", dtEndTime);
                sb.Append(whereSb);
                if (llstParam["MODEL_CONFIG_RAWID"] != null)
                {
                    sb.AppendFormat(" AND A.MODEL_CONFIG_RAWID IN ({0}) ", llstParam["MODEL_CONFIG_RAWID"]);
                }
                //sb.Append(" GROUP BY MODULE_ID,MODEL_CONFIG_RAWID                                                         ");
                sb.Append(" ) T2 ON T1.EQP_MODULE_ID = T2.MODULE_ID                                                       ");
                sb.Append(" ) TMP                                                                                         ");
                //sb.Append(" GROUP BY TMP.MODEL_CONFIG_RAWID,TMP.SUBSTRATE_ID                                              ");
                sb.Append(" ) GROUP BY MODEL_CONFIG_RAWID                                                                 ");

                dsReturn = this.Query(sb.ToString(), whereFieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSpcModelDetailLOWRuningSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            StringBuilder whereSb = new StringBuilder();
            try
            {
                llstParam.SetSerialData(param);

                string type = llstParam["DATA_TYPE"].ToString();

                DateTime dtStartTime = DateTime.Now.AddDays(-1);
                DateTime dtEndTime = DateTime.Now;

                if (llstParam[Definition.CONDITION_KEY_START_DTTS] != null)
                {
                    dtStartTime = (DateTime)llstParam[Definition.CONDITION_KEY_START_DTTS];
                }
                if (llstParam[Definition.CONDITION_KEY_END_DTTS] != null)
                {
                    dtEndTime = (DateTime)llstParam[Definition.CONDITION_KEY_END_DTTS];
                }

                string dataGroupColumn = string.Empty;
                string groupLevel = llstParam["GROUP_LEVEL"].ToString(), dataGroupLevel = string.Empty;
                if (Definition.CONDITION_KEY_AREA.Equals(groupLevel))
                {
                    dataGroupColumn = "D.AREA AS GROUP_LEVEL,";
                    dataGroupLevel = "D.AREA";
                }
                else if (Definition.COL_CHAMBER.Equals(groupLevel))
                {
                    dataGroupColumn = "C.EQP_ID||':'||C.ALIAS AS GROUP_LEVEL,";
                    dataGroupLevel = "C.ALIAS,C.EQP_ID,A.EQP_MODULE_ID";
                }
                else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
                {
                    dataGroupColumn = "A.RECIPE_ID AS GROUP_LEVEL,";
                    dataGroupLevel = "A.RECIPE_ID";
                }
                else
                {
                    dataGroupColumn = "C." + groupLevel + " AS GROUP_LEVEL,";
                    dataGroupLevel = groupLevel;
                }

                LinkedList whereFieldData = new LinkedList();
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                {
                    string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                    if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.EQP_ID IN ({0}) ", eqpId);
                    }
                }
                if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                    if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                    {
                        whereSb.AppendFormat(" AND C.MODULE_ID IN ({0}) ", moduleId);
                    }
                }
                sb.Append(" WITH RULE_INFO AS (                                                                                                             ");
                sb.Append(" SELECT DISTINCT RMS.SPC_RULE_NO,CASE WHEN OPTION_NAME='USL' OR OPTION_NAME='LSL' THEN 'OOS' ELSE 'OOC' END FAULT_LEVEL       ");
                sb.Append(" FROM RULE_MST_SPC RMS LEFT JOIN RULE_OPT_MST_SPC ROMS ON                                                                        ");
                sb.Append(" 	ROMS.RULE_RAWID = RMS.RAWID                                                   ");
                sb.Append(" ),                                                                                                                              ");
                sb.Append(" WAFER_DATA AS (                                                                                                                 ");
                sb.Append(" SELECT DISTINCT ").Append(dataGroupColumn).Append(type);
                sb.Append(" FROM EQP_TRACE_TRX_FDC A                                     ");
                sb.Append(" JOIN EQP_MST_PP C ON A.EQP_MODULE_ID =C.MODULE_ID            ");
                sb.Append(" JOIN AREA_MST_PP D ON C.AREA_RAWID = D.RAWID                 ");
                sb.Append(" 	WHERE A.START_DTTS >= :vSTART_DTTS_1                   ");
                sb.Append(" 		AND A.START_DTTS <= :vEND_DTTS_1                    ");
                whereFieldData.Add("vSTART_DTTS_1", dtStartTime);
                whereFieldData.Add("vEND_DTTS_1", dtEndTime);
                //sb.Append(" 	WHERE ((A.START_DTTS >= :vSTART_DTTS_1                   ");
                //sb.Append(" 		AND A.START_DTTS <= :vEND_DTTS_1)                    ");
                //sb.Append(" 		OR (A.START_DTTS >= :vSTART_DTTS_2                   ");
                //sb.Append(" 			AND A.END_DTTS <= :vEND_DTTS_2)                  ");
                //sb.Append(" 			OR (A.END_DTTS >= :vSTART_DTTS_3                 ");
                //sb.Append(" 				AND A.END_DTTS < :vEND_DTTS_3))              ");
                //whereFieldData.Add("vSTART_DTTS_1", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_1", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_2", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_2", dtEndTime);
                //whereFieldData.Add("vSTART_DTTS_3", dtStartTime);
                //whereFieldData.Add("vEND_DTTS_3", dtEndTime);
                sb.Append(whereSb);
                //sb.Append(" GROUP BY ").Append(dataGroupLevel).Append(",").Append(type);
                sb.Append(" ),                                                           ");

                sb.Append(" WAFER_COUNT AS (                                                                                                                  ");
                sb.Append(" SELECT A.GROUP_LEVEL,COUNT(1) WAFER_COUNT FROM WAFER_DATA A  ");
                sb.Append(" GROUP BY A.GROUP_LEVEL                                       ");
                sb.Append(" ),                                                           ");

                sb.Append(" BASE_DATA AS (                                                                                                                  ");
                sb.Append(" SELECT RULE_NO,MODEL_CONFIG_RAWID,A.MODULE_ID, ").Append(dataGroupColumn).Append(type);
                sb.Append(" FROM OOC_TRX_SPC A JOIN EQP_MST_PP C ON A.MODULE_ID = C.MODULE_ID                                                               ");
                sb.Append(" JOIN AREA_MST_PP D ON C.AREA_RAWID = D.RAWID                                                                                    ");

                sb.AppendLine(" WHERE A.OOC_DTTS > :START_DTTS ");
                sb.AppendLine(" AND A.OOC_DTTS <= :END_DTTS ");
                whereFieldData.Add("START_DTTS", dtStartTime);
                whereFieldData.Add("END_DTTS", dtEndTime);
                sb.Append(whereSb);

                sb.Append(" ),FAULT_DATA AS (                                                                                             ");
                sb.Append(" SELECT ").Append(type).Append(",GROUP_LEVEL,                                                                                    ");
                sb.Append(" SUM(CASE WHEN FAULT_LEVEL='OOS' THEN 0 ELSE 1 END) OOC,                    ");
                sb.Append(" SUM(CASE WHEN FAULT_LEVEL='OOS' THEN 1 ELSE 0 END) OOS                     ");
                sb.Append(" FROM BASE_DATA A JOIN MODEL_CONFIG_MST_SPC MC ON A.MODEL_CONFIG_RAWID = MC.RAWID                                                ");
                sb.Append(" JOIN MODEL_MST_SPC M ON MC.MODEL_RAWID =M.RAWID LEFT JOIN RULE_INFO RO ON A.RULE_NO = RO.SPC_RULE_NO                            ");
                sb.Append(" GROUP BY ").Append(type).Append(",GROUP_LEVEL                                                                                   ");
                sb.Append(" ),FAULT_COUNT AS (                                                                                            ");
                sb.Append(" SELECT GROUP_LEVEL,                                                                                                             ");
                sb.Append(" SUM(CASE WHEN OOS>0 THEN 1 ELSE 0 END) OOS_COUNT, SUM(CASE WHEN OOS<1 AND OOC>0 THEN 1 ELSE 0 END) OOC_COUNT                    ");
                sb.Append(" FROM FAULT_DATA GROUP BY GROUP_LEVEL                                                                                            ");
                sb.Append(")                                                ");

                sb.Append(" SELECT                                                                                                                               ");
                sb.Append(" 	FAULT_COUNT.GROUP_LEVEL,OOS_COUNT,OOC_COUNT,OOS_COUNT+OOC_COUNT AS OOC_OOS_COUNT,                                                ");
                sb.Append(" 	TO_CHAR(ROUND(OOS_COUNT*100/WAFER_COUNT,2),'FM990.00')||'%' OOS_RATIO,                                                        ");
                sb.Append(" 	TO_CHAR(ROUND(OOC_COUNT*100/WAFER_COUNT,2),'FM990.00')||'%' OOC_RATIO,                                                         ");
                sb.Append(" 	TO_CHAR(ROUND((OOC_COUNT+OOS_COUNT)*100/WAFER_COUNT,2),'FM990.00')||'%' OOC_OOS_RATIO                                                         ");
                sb.Append(" FROM FAULT_COUNT LEFT JOIN  WAFER_COUNT ON FAULT_COUNT.GROUP_LEVEL=WAFER_COUNT.GROUP_LEVEL                ");

                dsReturn = this.Query(sb.ToString(), whereFieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }


        #region SPC Auto Calculate 
        public DataSet GetSpcAutoCalculateResult(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                string modelConfigRawid = string.Empty;
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);
                sb.Append(" SELECT                                                                                            ");
                sb.Append(" 	MCMS.RAWID , MCMS.MODEL_RAWID , MCMS.MAIN_YN , MCMS.PARAM_TYPE_CD,                            ");
                sb.Append(" 	MCMS.INTERLOCK_YN , MCMS.ACTIVATION_YN ACTIVATION_YN, MCMS.AUTOCALC_YN AUTOCALC_YN,           ");
                sb.Append(" 	NVL(MARS.AUTO_APPLY_YN,'Y') AUTO_APPLY_YN, MMS.SPC_MODEL_NAME, MCMS.PARAM_ALIAS , MCMS.CHART_DESCRIPTION ,           ");
                sb.Append(" 	TRUNC(MCMS.UPPER_SPEC,16) AS UPPER_SPEC, TRUNC(MCMS.LOWER_SPEC,16) AS LOWER_SPEC,             ");
                sb.Append(" 	TRUNC(MCMS.UPPER_CONTROL,16) AS UPPER_CONTROL, TRUNC(MCMS.LOWER_CONTROL,16) AS LOWER_CONTROL, ");
                sb.Append(" 	TRUNC(MCMS.TARGET,16) AS TARGET, TRUNC(MCMS.RAW_UCL,16) AS RAW_UCL,                           ");
                sb.Append(" 	TRUNC(MCMS.RAW_LCL,16) AS RAW_LCL, TRUNC(MCMS.RAW_CENTER_LINE,16) AS RAW_CENTER_LINE,         ");
                sb.Append(" 	TRUNC(MARS.UPPER_SPEC,16) AS UPPER_SPEC_CAL, TRUNC(MARS.LOWER_SPEC,16) AS LOWER_SPEC_CAL,     ");
                sb.Append(" 	TRUNC(MARS.TARGET,16) AS TARGET_CAL, TRUNC(MARS.RAW_UCL,16) AS RAW_UCL_CAL,                   ");
                sb.Append(" 	TRUNC(MARS.RAW_LCL,16) AS RAW_LCL_CAL, TRUNC(MARS.RAW_CENTER_LINE,16) AS RAW_CENTER_LINE_CAL  ");
                sb.Append(" FROM MODEL_MST_SPC MMS JOIN MODEL_CONFIG_MST_SPC MCMS ON MMS.RAWID = MCMS.MODEL_RAWID             ");
                sb.Append(" LEFT JOIN MODEL_AUTOCALC_RESULT_SPC MARS ON MCMS.RAWID=MARS.MODEL_CONFIG_RAWID                    ");
                //sb.Append(" WHERE MMS.RAWID IN ('241')                                                                        ");
                if (llstParam[Definition.CONDITION_KEY_MODEL_RAWID] != null)
                {
                    string modelRawid = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID]);
                    if (!string.IsNullOrEmpty(modelRawid) && !modelRawid.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" WHERE MMS.RAWID IN ({0}) ", modelRawid);
                    }
                }
                sb.Append(" ORDER BY MCMS.MODEL_RAWID, MCMS.MAIN_YN DESC, MCMS.RAWID                                          ");
                

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
                    if (!string.IsNullOrEmpty(area) && !area.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.AREA_RAWID IN ({0}) ", area);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string eqpModel = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_MODEL]);
                    if (!string.IsNullOrEmpty(eqpModel) && !eqpModel.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.EQP_MODEL IN ({0}) ", eqpModel);
                    }
                }
                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet GetSpcAutoCalculateConfig(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                LinkedList queryParam = new LinkedList();
                llstParam.SetSerialData(param);
                sb.Append(" SELECT MCMS.MAIN_YN,AUTOCALC_YN AUTO_CAL_YN,MAMS.*,NVL(MARS.AUTO_APPLY_YN,'Y') AUTO_APPLY_YN,MARS.SPEC_LIMIT,         ");
                sb.Append(" MARS.SPEC_LIMIT_OPTION,MARS.SPEC_THRESHOLD,MARS.SPEC_THRESHOLD_OFF_YN,             ");
                sb.Append(" MARS.SPEC_SHIFT_CALC_YN,MARS.SPEC_PRE_CL_COMPARISON_SKIP_YN,MARS.SPEC_CALC_SIDED,MARS.SPEC_CALC_CNT,MARS.SPEC_CL_YN   ");
                sb.Append(" FROM MODEL_CONFIG_MST_SPC MCMS                                                     ");
                sb.Append(" LEFT JOIN MODEL_AUTOCALC_MST_SPC MAMS ON MCMS.RAWID = MAMS.MODEL_CONFIG_RAWID      ");
                sb.Append(" LEFT JOIN MODEL_AUTOCALC_RESULT_SPC MARS ON MCMS.RAWID = MARS.MODEL_CONFIG_RAWID   ");
                sb.Append(" WHERE MCMS.RAWID = :MODEL_CONFIG_RAWID   ");
                queryParam.Add(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID, llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]);

                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }

        public DataSet CreateOrUpdateSpcAutoCalculateConfig(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                base.BeginTrans();
                string modelConfigRawid = string.Empty;
                llstParam.SetSerialData(param);
                ArrayList modelConfig = (ArrayList)llstParam["MODEL_CONFIG_RAWID"];
                ArrayList autoApplyYn = (ArrayList)llstParam["AUTO_APPLY_YN"];
                string userId = llstParam["USER_ID"].ToString();
                sb.Append(" MERGE INTO MODEL_AUTOCALC_RESULT_SPC X                                                                                       ");
                sb.Append(" USING (SELECT :MODEL_CONFIG_RAWID AS MODEL_CONFIG_RAWID,:AUTO_APPLY_YN AUTO_APPLY_YN,:USER_ID AS USER_ID FROM SYS_DUMMY) Y   ");
                sb.Append(" ON (X.MODEL_CONFIG_RAWID = Y.MODEL_CONFIG_RAWID)                                                                             ");
                sb.Append(" WHEN MATCHED THEN                                                                                                            ");
                sb.Append(" 	UPDATE SET X.AUTO_APPLY_YN=Y.AUTO_APPLY_YN,X.LAST_UPDATE_DTTS=SYSDATE,X.LAST_UPDATE_BY=Y.USER_ID                         ");
                sb.Append(" WHEN NOT MATCHED THEN                                                                                                        ");
                sb.Append(" 	INSERT (X.RAWID,X.MODEL_CONFIG_RAWID,X.AUTO_APPLY_YN,X.CREATE_DTTS,X.CREATE_BY)                                          ");
                sb.Append(" 	VALUES(SEQ_MODEL_AUTOCALC_RESULT_SPC.NEXTVAL,Y.MODEL_CONFIG_RAWID,Y.AUTO_APPLY_YN,SYSTIMESTAMP,Y.USER_ID)                     ");
                for(int i = 0;i< modelConfig.Count; i++)
                {
                    LinkedList queryParam = new LinkedList();
                    queryParam.Add("MODEL_CONFIG_RAWID", modelConfig[i]);
                    queryParam.Add("AUTO_APPLY_YN", autoApplyYn[i]);
                    queryParam.Add("USER_ID", userId);
                    dsReturn = this.Query(sb.ToString(), queryParam);
                }

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                    base.RollBack();
                }
            }
            catch (Exception ex)
            {
                base.RollBack();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            base.Commit();

            return dsReturn;
        }

        public DataSet GetSpcAutoCalculateTemplateConfig(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                string modelConfigRawid = string.Empty;
                llstParam.SetSerialData(param);
                LinkedList queryParam = new LinkedList();
                sb.Append(" SELECT * FROM TEMPLATE_MODEL_AUTOCALC_MST_SPC WHERE ROWNUM =1                     ");
                if (llstParam.Contains("TEMPLATE_NAME"))
                {
                    sb.Append(" AND TEMPLATE_NAME = :TEMPLATE_NAME  ");
                    queryParam.Add("TEMPLATE_NAME", llstParam["TEMPLATE_NAME"]);
                }
                dsReturn = this.Query(sb.ToString(), queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
                DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
            }

            return dsReturn;
        }

        public DataSet CreateOrUpdateSpcAutoCalculateTemplateConfig(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                base.BeginTrans();
                string modelConfigRawid = string.Empty;
                llstParam.SetSerialData(param);
                DataTable dt = (DataTable)llstParam["DATA"];
                sb.Append(" DELETE FROM TEMPLATE_MODEL_AUTOCALC_MST_SPC  ");
                base.Query(sb.ToString());
                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                    base.RollBack();
                }
                decimal rawid = base.GetSequence("SEQ_TEMPLATE_MODEL_AUTOCALC_MST_SPC");

                LinkedList queryParam = new LinkedList();
                queryParam.Add("RAWID", rawid);
                queryParam.Add("TEMPLATE_NAME", dt.Rows[0]["TEMPLATE_NAME"]);
                queryParam.Add("AUTO_CAL_YN", dt.Rows[0]["AUTO_CAL_YN"]);
                queryParam.Add("AUTO_APPLY_YN", dt.Rows[0]["AUTO_APPLY_YN"]);
                queryParam.Add("AUTOCALC_PERIOD", dt.Rows[0]["AUTOCALC_PERIOD"]);
                queryParam.Add("MIN_SAMPLES", dt.Rows[0]["MIN_SAMPLES"]);
                queryParam.Add("DEFAULT_PERIOD", dt.Rows[0]["DEFAULT_PERIOD"]);
                queryParam.Add("MAX_PERIOD", dt.Rows[0]["MAX_PERIOD"]);
                queryParam.Add("CONTROL_LIMIT", dt.Rows[0]["CONTROL_LIMIT"]);
                queryParam.Add("CONTROL_THRESHOLD", dt.Rows[0]["CONTROL_THRESHOLD"]);
                queryParam.Add("CREATE_DTTS", dt.Rows[0]["CREATE_DTTS"]);
                queryParam.Add("CREATE_BY", dt.Rows[0]["CREATE_BY"]);
                queryParam.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP","");
                queryParam.Add("LAST_UPDATE_BY", dt.Rows[0]["LAST_UPDATE_BY"]);
                queryParam.Add("CALC_COUNT", dt.Rows[0]["CALC_COUNT"]);
                queryParam.Add("STD_YN", dt.Rows[0]["STD_YN"]);
                queryParam.Add("RAW_CL_YN", dt.Rows[0]["RAW_CL_YN"]);
                queryParam.Add("MEAN_CL_YN", dt.Rows[0]["MEAN_CL_YN"]);
                queryParam.Add("STD_CL_YN", dt.Rows[0]["STD_CL_YN"]);
                queryParam.Add("RANGE_CL_YN", dt.Rows[0]["RANGE_CL_YN"]);
                queryParam.Add("EWMA_M_CL_YN", dt.Rows[0]["EWMA_M_CL_YN"]);
                queryParam.Add("EWMA_R_CL_YN", dt.Rows[0]["EWMA_R_CL_YN"]);
                queryParam.Add("EWMA_S_CL_YN", dt.Rows[0]["EWMA_S_CL_YN"]);
                queryParam.Add("MA_CL_YN", dt.Rows[0]["MA_CL_YN"]);
                queryParam.Add("MR_CL_YN", dt.Rows[0]["MR_CL_YN"]);
                queryParam.Add("MS_CL_YN", dt.Rows[0]["MS_CL_YN"]);
                queryParam.Add("ZONE_YN", dt.Rows[0]["ZONE_YN"]);
                queryParam.Add("SHIFT_CALC_YN", dt.Rows[0]["SHIFT_CALC_YN"]);
                queryParam.Add("WITHOUT_IQR_YN", dt.Rows[0]["WITHOUT_IQR_YN"]);
                queryParam.Add("VERSION", dt.Rows[0]["VERSION"]);
                queryParam.Add("THRESHOLD_OFF_YN", dt.Rows[0]["THRESHOLD_OFF_YN"]);
                queryParam.Add("INITIAL_CALC_COUNT", dt.Rows[0]["INITIAL_CALC_COUNT"]);
                queryParam.Add("RAW_CALC_CNT", dt.Rows[0]["RAW_CALC_CNT"]);
                queryParam.Add("MEAN_CALC_CNT", dt.Rows[0]["MEAN_CALC_CNT"]);
                queryParam.Add("STD_CALC_CNT", dt.Rows[0]["STD_CALC_CNT"]);
                queryParam.Add("RANGE_CALC_CNT", dt.Rows[0]["RANGE_CALC_CNT"]);
                queryParam.Add("EWMA_M_CALC_CNT", dt.Rows[0]["EWMA_M_CALC_CNT"]);
                queryParam.Add("EWMA_R_CALC_CNT", dt.Rows[0]["EWMA_R_CALC_CNT"]);
                queryParam.Add("EWMA_S_CALC_CNT", dt.Rows[0]["EWMA_S_CALC_CNT"]);
                queryParam.Add("MA_CALC_CNT", dt.Rows[0]["MA_CALC_CNT"]);
                queryParam.Add("MR_CALC_CNT", dt.Rows[0]["MR_CALC_CNT"]);
                queryParam.Add("MS_CALC_CNT", dt.Rows[0]["MS_CALC_CNT"]);
                queryParam.Add("USE_GLOBAL_YN", dt.Rows[0]["USE_GLOBAL_YN"]);
                queryParam.Add("CONTROL_LIMIT_OPTION", dt.Rows[0]["CONTROL_LIMIT_OPTION"]);
                queryParam.Add("RAW_CALC_VALUE", dt.Rows[0]["RAW_CALC_VALUE"]);
                queryParam.Add("MEAN_CALC_VALUE", dt.Rows[0]["MEAN_CALC_VALUE"]);
                queryParam.Add("STD_CALC_VALUE", dt.Rows[0]["STD_CALC_VALUE"]);
                queryParam.Add("RANGE_CALC_VALUE", dt.Rows[0]["RANGE_CALC_VALUE"]);
                queryParam.Add("EWMA_M_CALC_VALUE", dt.Rows[0]["EWMA_M_CALC_VALUE"]);
                queryParam.Add("EWMA_R_CALC_VALUE", dt.Rows[0]["EWMA_R_CALC_VALUE"]);
                queryParam.Add("EWMA_S_CALC_VALUE", dt.Rows[0]["EWMA_S_CALC_VALUE"]);
                queryParam.Add("MA_CALC_VALUE", dt.Rows[0]["MA_CALC_VALUE"]);
                queryParam.Add("MR_CALC_VALUE", dt.Rows[0]["MR_CALC_VALUE"]);
                queryParam.Add("MS_CALC_VALUE", dt.Rows[0]["MS_CALC_VALUE"]);
                queryParam.Add("RAW_CALC_OPTION", dt.Rows[0]["RAW_CALC_OPTION"]);
                queryParam.Add("MEAN_CALC_OPTION", dt.Rows[0]["MEAN_CALC_OPTION"]);
                queryParam.Add("STD_CALC_OPTION", dt.Rows[0]["STD_CALC_OPTION"]);
                queryParam.Add("RANGE_CALC_OPTION", dt.Rows[0]["RANGE_CALC_OPTION"]);
                queryParam.Add("EWMA_M_CALC_OPTION", dt.Rows[0]["EWMA_M_CALC_OPTION"]);
                queryParam.Add("EWMA_R_CALC_OPTION", dt.Rows[0]["EWMA_R_CALC_OPTION"]);
                queryParam.Add("EWMA_S_CALC_OPTION", dt.Rows[0]["EWMA_S_CALC_OPTION"]);
                queryParam.Add("MA_CALC_OPTION", dt.Rows[0]["MA_CALC_OPTION"]);
                queryParam.Add("MR_CALC_OPTION", dt.Rows[0]["MR_CALC_OPTION"]);
                queryParam.Add("MS_CALC_OPTION", dt.Rows[0]["MS_CALC_OPTION"]);
                queryParam.Add("RAW_CALC_SIDED", dt.Rows[0]["RAW_CALC_SIDED"]);
                queryParam.Add("MEAN_CALC_SIDED", dt.Rows[0]["MEAN_CALC_SIDED"]);
                queryParam.Add("STD_CALC_SIDED", dt.Rows[0]["STD_CALC_SIDED"]);
                queryParam.Add("RANGE_CALC_SIDED", dt.Rows[0]["RANGE_CALC_SIDED"]);
                queryParam.Add("EWMA_M_CALC_SIDED", dt.Rows[0]["EWMA_M_CALC_SIDED"]);
                queryParam.Add("EWMA_R_CALC_SIDED", dt.Rows[0]["EWMA_R_CALC_SIDED"]);
                queryParam.Add("EWMA_S_CALC_SIDED", dt.Rows[0]["EWMA_S_CALC_SIDED"]);
                queryParam.Add("MA_CALC_SIDED", dt.Rows[0]["MA_CALC_SIDED"]);
                queryParam.Add("MR_CALC_SIDED", dt.Rows[0]["MR_CALC_SIDED"]);
                queryParam.Add("MS_CALC_SIDED", dt.Rows[0]["MS_CALC_SIDED"]);
                queryParam.Add("AUTO_CALC_TYPE", dt.Rows[0]["AUTO_CALC_TYPE"]);
                queryParam.Add("SAMPLE_RAW_PERIOD", dt.Rows[0]["SAMPLE_RAW_PERIOD"]);
                queryParam.Add("SAMPLE_RAW_CNT", dt.Rows[0]["SAMPLE_RAW_CNT"]);
                queryParam.Add("SAMPLE_RAW_CALC_CNT", dt.Rows[0]["SAMPLE_RAW_CALC_CNT"]);
                queryParam.Add("SAMPLE_RAW_INITIAL_CNT", dt.Rows[0]["SAMPLE_RAW_INITIAL_CNT"]);
                queryParam.Add("SAMPLE_STATS_PERIOD", dt.Rows[0]["SAMPLE_STATS_PERIOD"]);
                queryParam.Add("SAMPLE_STATS_CNT", dt.Rows[0]["SAMPLE_STATS_CNT"]);
                queryParam.Add("SAMPLE_STATS_CALC_CNT", dt.Rows[0]["SAMPLE_STATS_CALC_CNT"]);
                queryParam.Add("SAMPLE_STATS_INITIAL_CNT", dt.Rows[0]["SAMPLE_STATS_INITIAL_CNT"]);
                queryParam.Add("SAMPLE_WITHOUT_OOS_YN", dt.Rows[0]["SAMPLE_WITHOUT_OOS_YN"]);
                queryParam.Add("PRE_CL_COMPARISON_SKIP_YN", dt.Rows[0]["PRE_CL_COMPARISON_SKIP_YN"]);
                queryParam.Add("SPEC_LIMIT", dt.Rows[0]["SPEC_LIMIT"]);
                queryParam.Add("SPEC_LIMIT_OPTION", dt.Rows[0]["SPEC_LIMIT_OPTION"]);
                queryParam.Add("SPEC_THRESHOLD", dt.Rows[0]["SPEC_THRESHOLD"]);
                queryParam.Add("SPEC_THRESHOLD_OFF_YN", dt.Rows[0]["SPEC_THRESHOLD_OFF_YN"]);
                queryParam.Add("SPEC_SHIFT_CALC_YN", dt.Rows[0]["SPEC_SHIFT_CALC_YN"]);
                queryParam.Add("SPEC_PRE_CL_COMPARISON_SKIP_YN", dt.Rows[0]["SPEC_PRE_CL_COMPARISON_SKIP_YN"]);
                queryParam.Add("SPEC_CALC_SIDED", dt.Rows[0]["SPEC_CALC_SIDED"]);
                queryParam.Add("SPEC_CALC_CNT", dt.Rows[0]["SPEC_CALC_CNT"]);
                queryParam.Add("SPEC_CL_YN", dt.Rows[0]["SPEC_CL_YN"]);
                base.Insert("TEMPLATE_MODEL_AUTOCALC_MST_SPC", queryParam);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                    base.RollBack();
                }
            }
            catch (Exception ex)
            {
                base.RollBack();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
                DSUtil.SetResult(dsReturn, 0, "", ex.Message);
            }

            base.Commit();

            return dsReturn;
        }

        public DataSet DeleteSpcAutoCalculateConfig(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                LinkedList llstDeleteWhereData = new LinkedList();
                llstParam.SetSerialData(param);
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    sb.AppendFormat(" MODEL_CONFIG_RAWID IN (SELECT RAWID FROM " + TABLE.MODEL_CONFIG_MST_SPC + " WHERE MODEL_RAWID = :vMODEL_RAWID) ");
                    llstDeleteWhereData.Add("vMODEL_RAWID", llstParam[Definition.CONDITION_KEY_MODEL_RAWID]);
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    if (sb.Length > 0)
                        sb.Append(" OR ");

                    string modelConfigRawid = Common.CommonUtil.MakeVariablesNumberList((ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]);

                    sb.AppendFormat(" MODEL_CONFIG_RAWID IN ({0}) ", modelConfigRawid);
                }

                string sWhereQuery = "WHERE " + sb.ToString();
                base.BeginTrans();
                base.Delete("MODEL_AUTOCALC_RESULT_SPC", sWhereQuery, llstDeleteWhereData);

                if (base.ErrorMessage.Length > 0)
                {
                    base.RollBack();
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack();
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsReturn;
        }
        #endregion
    }
}
