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
                else if(Definition.COL_CHAMBER.Equals(groupLevel))
                {
                    groupColumn = "ALIAS AS GROUP_LEVEL,EQP_MODULE_ID AS GROUP_VALUE,";
                    groupLevel = "ALIAS,EQP_MODULE_ID";
                }
                else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
                {
                    groupColumn = "EQP_RECIPE_ID AS GROUP_LEVEL,EQP_RECIPE_ID AS GROUP_VALUE,";
                    groupLevel = "EQP_RECIPE_ID";
                }
                else
                {
                    groupColumn = groupLevel + " AS GROUP_LEVEL,"+ groupLevel + " AS GROUP_VALUE,";
                }


                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND a.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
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
                sb.Append(" 	ROUND(SUM(DECODE(ACTIVATE_YN,'Y',1,0))*100/COUNT(1),2)||'%' ACTIVED_RATE,SUM(DECODE(INTERLOCK_YN,'Y',1,0)) INTERLOCK_COUNT, ");
                sb.Append(" 	ROUND(SUM(DECODE(INTERLOCK_YN,'Y',1,0))*100/COUNT(1),2)||'%' INTERLOCK_RATE FROM TRACE_MODEL_DATA                           ");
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
                    string area = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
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
                sb.Append(" 	b.INTERLOCK_YN,a.ACTIVATE_YN,UHL,USL,UCL,LCL,LSL,LHL,                                                     ");
                sb.Append(" 	UH_FAULT_LEVEL_CD,US_FAULT_LEVEL_CD,UC_FAULT_LEVEL_CD,                                                    ");
                sb.Append(" 	LC_FAULT_LEVEL_CD,LS_FAULT_LEVEL_CD,LH_FAULT_LEVEL_CD,                                                    ");
                sb.Append(" CASE WHEN TRIM(USL) IS NOT NULL AND TRIM(UCL) IS NOT NULL AND TRIM(LCL) IS NOT NULL AND TRIM(LSL) IS NOT NULL THEN 'Y' ELSE 'N' END AS SPEC_YN  ");
                sb.Append(" FROM                                                                                                          ");
                sb.Append(" 	EQP_TRACE_SPEC_MST_FDC a                                                                                  ");
                sb.Append(" LEFT JOIN EQP_TRACE_MTSPEC_MST_FDC b                                                                          ");
                sb.Append(" ON                                                                                                            ");
                sb.Append(" 	A.RAWID = B.EQP_TRACE_SPEC_RAWID                                                                          ");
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
                    sb.Append(" SELECT SEQ_EQP_TRACE_SPEC_HST_FDC.nextval,to_char(SYSDATE,'yyyy-MM-dd hh24:mi:ss') SPEC_VERSION,   ");
                    sb.Append(" 'D' HST_TYPE_CD,RAWID SPEC_MST_RAWID,EQP_MODULE_ID,PRODUCT_ID,EQP_RECIPE_ID,EQP_STEP_ID,           ");
                    sb.Append(" EQP_PARAM_ALIAS,SPEC_UNIT_CD,SPEC_TYPE_CD,INPUT_TYPE_CD,ACTIVATE_YN,IDLE_CHECK_YN,                 ");
                    sb.Append(" SPEC_MODEL_GROUP_RAWID,DESCRIPTION,CREATE_DTTS,CREATE_BY,SYSDATE,:LAST_UPDATE_BY,          ");
                    sb.Append(" FD_TYPE_CD,AUTO_SPEC_ENABLED_YN,CTT_SPEC_RAWID FROM EQP_TRACE_SPEC_MST_FDC                         ");
                    string rawId = _commondata.MakeVariablesList(rawIdList);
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
                    sb.Append(" SELECT SEQ_EQP_TRACE_MTSPEC_HST_FDC.nextval RAWID,to_char(SYSDATE,'yyyy-MM-dd hh24:mi:ss') SPEC_VERSION,'D' HST_TYPE_CD,   ");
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
                    sb.Append(" to_char(SYSDATE,'yyyy-MM-dd hh24:mi:ss') SPEC_VERSION,'D' HST_TYPE_CD,                ");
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

        public DataSet GetSPCModelingStatusSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                bool isModule = false, isRecipe = false;
                llstParam.SetSerialData(param);
                string groupColumn = string.Empty;
                string groupLevel = llstParam["GROUP_LEVEL"].ToString();

                if (Definition.CONDITION_KEY_AREA.Equals(groupLevel))
                {
                    groupColumn = groupLevel + " AS GROUP_LEVEL,AREA_RAWID AS GROUP_VALUE,";
                    groupLevel = groupLevel + ",AREA_RAWID";
                }
                else if (Definition.COL_CHAMBER.Equals(groupLevel))
                {
                    isModule = true;
                    groupColumn = "ALIAS AS GROUP_LEVEL,EQP_MODULE_ID AS GROUP_VALUE,";
                    groupLevel = "ALIAS,EQP_MODULE_ID";
                }
                else if (Definition.COL_RECIPE_ID.Equals(groupLevel))
                {
                    isRecipe = true;
                    groupColumn = "EQP_RECIPE_ID AS GROUP_LEVEL,EQP_RECIPE_ID AS GROUP_VALUE,";
                    groupLevel = "EQP_RECIPE_ID";
                }
                else if ("MODEL_GROUP".Equals(groupLevel))
                {
                    groupColumn = "GROUP_NAME AS GROUP_LEVEL,GROUP_RAWID AS GROUP_VALUE,";
                    groupLevel = "GROUP_NAME,GROUP_RAWID";
                }
                else
                {
                    if(Definition.TYPE_DISPLAY_EQP_ID.Equals(groupLevel)|| Definition.CONDITION_KEY_MODULE_ID.Equals(groupLevel))
                        isModule = true;
                    groupColumn = groupLevel + " AS GROUP_LEVEL," + groupLevel + " AS GROUP_VALUE,";
                }


                sb.Append(" WITH MODEL_INFO AS (                                                                          ");
                sb.Append(" 	SELECT A.*,B.AREA,C.GROUP_NAME FROM MODEL_MST_SPC A JOIN AREA_MST_PP B ON A.AREA_RAWID = B.RAWID       ");
                sb.Append(" 	JOIN MODEL_GROUP_MST_SPC C ON A.GROUP_RAWID = C.RAWID        ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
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
                sb.Append(" ),                                                                                            ");
                sb.Append(" MODEL_CONFIG AS(                                                                              ");
                sb.Append(" 	SELECT B.*,A.AREA,A.AREA_RAWID,A.EQP_MODEL,A.SPC_MODEL_NAME,A.GROUP_NAME,A.GROUP_RAWID    ");
                sb.Append(" 	FROM MODEL_INFO A JOIN MODEL_CONFIG_MST_SPC B ON A.RAWID = B.MODEL_RAWID                  ");
                sb.Append(" ),                                                                                            ");
                sb.Append(" GROUP_ITEM AS(                                                                                ");
                sb.Append(" 	SELECT A.AREA_RAWID,A.AREA,A.EQP_MODEL,A.GROUP_NAME,A.GROUP_RAWID,                      ");
                if (isModule || llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" 	C.EQP_ID,C.MODULE_ID EQP_MODULE_ID,C.ALIAS,                      ");
                }
                if (isRecipe)
                {
                    sb.Append(" 	B.CONTEXT_VALUE EQP_RECIPE_ID,                          ");
                }
                sb.Append(" 	A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,A.MAIN_YN,A.INTERLOCK_YN,                          ");
                sb.Append(" 	A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC                            ");
                sb.Append(" 	FROM MODEL_CONFIG A JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID        ");

                if (isModule || llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" 	AND B.CONTEXT_KEY IN ('EQP_ID','MODULE_ID')              ");
                    sb.Append(" 	JOIN EQP_MST_PP C ON DECODE(B.CONTEXT_KEY,'EQP_ID',C.EQP_ID,C.MODULE_ID)=B.CONTEXT_VALUE  ");

                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null)
                    {
                        string eqpId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_EQP_ID]);
                        if (!string.IsNullOrEmpty(eqpId) && !eqpId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND C.EQP_ID IN ({0}) ", eqpId);
                        }
                    }
                    if (llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        string moduleId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODULE_ID]);
                        if (!string.IsNullOrEmpty(moduleId) && !moduleId.Equals(Definition.VARIABLE_ALL))
                        {
                            sb.AppendFormat(" AND C.MODULE_ID IN ({0}) ", moduleId);
                        }
                    }
                }

                if(isRecipe)
                {
                    sb.Append(" 	AND B.CONTEXT_KEY IN ('RECIPE_ID')              ");
                }

                sb.Append(" 	GROUP BY A.AREA_RAWID,A.AREA,A.EQP_MODEL, A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,         ");
                sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,               ");
                sb.Append(" 	A.LOWER_SPEC,A.GROUP_NAME,A.GROUP_RAWID                     ");
                if (isModule || llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" 	,C.EQP_ID, C.MODULE_ID,C.ALIAS                      ");
                }
                if (isRecipe)
                {
                    sb.Append(" 	,B.CONTEXT_VALUE              ");
                }
                sb.Append(" ),                                                                                            ");
                sb.Append(" OTHER_ITEM AS(                                                                                ");
                sb.Append(" 	SELECT A.AREA_RAWID,A.AREA,A.EQP_MODEL,A.GROUP_NAME,A.GROUP_RAWID,                        ");
                if (isModule || llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" 	'UNDEFINE' EQP_ID,'UNDEFINE' MODULE_ID,'UNDEFINE' ALIAS,                              ");
                }
                if (isRecipe)
                {
                    sb.Append(" 	'UNDEFINE' EQP_RECIPE_ID,              ");
                }
                sb.Append(" 	A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,                                                   ");
                sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC   ");
                sb.Append(" 	FROM MODEL_CONFIG A JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID        ");
                sb.Append(" 	WHERE B.MODEL_CONFIG_RAWID NOT IN (SELECT RAWID FROM GROUP_ITEM)                          ");
                sb.Append(" 	GROUP BY A.AREA_RAWID,A.AREA,A.EQP_MODEL, A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,         ");
                sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC,   ");
                sb.Append(" 	A.GROUP_NAME,A.GROUP_RAWID                                                                ");
                sb.Append(" ),                                                                                            ");
                sb.Append(" FINAL_DATA AS (                                                                               ");
                sb.Append(" SELECT * FROM GROUP_ITEM                                                                      ");
                sb.Append(" UNION ALL                                                                                     ");
                sb.Append(" SELECT * FROM OTHER_ITEM                                                                      ");
                sb.Append(" )                                                                                             ");
                sb.Append(" SELECT ROWNUM,* FROM (                                                                                        ");
                sb.Append(" SELECT   ").Append(groupColumn);
                sb.Append(" 	COUNT(1) CHART_COUNT,SUM(DECODE(ACTIVATION_YN,'Y',1,0)) ACTIVED_COUNT,                               ");
                sb.Append(" 	ROUND(SUM(DECODE(ACTIVATION_YN,'Y',1,0))*100/COUNT(1),2)||'%' ACTIVED_RATE,SUM(DECODE(INTERLOCK_YN,'Y',1,0)) INTERLOCK_COUNT, ");
                sb.Append(" 	ROUND(SUM(DECODE(INTERLOCK_YN,'Y',1,0))*100/COUNT(1),2)||'%' INTERLOCK_RATE FROM FINAL_DATA                           ");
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

        public DataSet GetSPCModelingDetailStatusSummary(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            LinkedList llstParam = new LinkedList();
            StringBuilder sb = new StringBuilder();
            try
            {
                bool isFullMatching = true;
                llstParam.SetSerialData(param);
                string groupColumn = string.Empty;
                //string groupLevel = llstParam["GROUP_LEVEL"].ToString();

                sb.Append(" WITH MODEL_INFO AS (                                                                          ");
                sb.Append(" 	SELECT A.*,B.AREA,C.GROUP_NAME FROM MODEL_MST_SPC A JOIN AREA_MST_PP B ON A.AREA_RAWID = B.RAWID       ");
                sb.Append(" 	JOIN MODEL_GROUP_MST_SPC C ON A.GROUP_RAWID = C.RAWID        ");
                if (llstParam[Definition.CONDITION_KEY_LINE_RAWID] != null)
                {
                    string line = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_LINE_RAWID]);
                    if (!string.IsNullOrEmpty(line) && !line.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.LOCATION_RAWID IN ({0}) ", line);
                    }
                }

                if (llstParam["GROUP_RAWID"] != null)
                {
                    string group = _commondata.MakeVariablesList((ArrayList)llstParam["GROUP_RAWID"]);
                    if (!string.IsNullOrEmpty(group) && !group.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" AND A.GROUP_RAWID IN ({0}) ", group);
                    }
                }

                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    string area = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_AREA_RAWID]);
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
                sb.Append(" ),                                                                                            ");
                sb.Append(" MODEL_CONFIG AS(                                                                              ");
                sb.Append(" 	SELECT B.*,A.AREA,A.AREA_RAWID,A.EQP_MODEL,A.SPC_MODEL_NAME,A.GROUP_NAME,A.GROUP_RAWID    ");
                sb.Append(" 	FROM MODEL_INFO A JOIN MODEL_CONFIG_MST_SPC B ON A.RAWID = B.MODEL_RAWID                  ");
                sb.Append(" ),                                                                                            ");
                sb.Append(" DETAIL_CONFIG AS(                                                                             ");
                sb.Append(" SELECT A.RAWID,B.CONTEXT_KEY,B.CONTEXT_VALUE FROM  MODEL_CONFIG A JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID "); 
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" 	AND B.CONTEXT_KEY IN ('EQP_ID','MODULE_ID')              ");
                }

                if (llstParam[Definition.CONDITION_KEY_RECIPE_ID] != null)
                {
                    sb.Append(" AND B.CONTEXT_KEY IN('RECIPE_ID') ");
                }
                sb.Append(" ),                                                                                            ");
                sb.Append(" GROUP_ITEM AS(                                                                              ");
                sb.Append(" 	SELECT A.RAWID    ");
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" 	,B.EQP_ID,B.MODULE_ID EQP_MODULE_ID,B.ALIAS                      ");
                }
                sb.Append(" 	FROM DETAIL_CONFIG A      ");

                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" 	JOIN EQP_MST_PP B ON DECODE(A.CONTEXT_KEY,'EQP_ID',B.EQP_ID,B.MODULE_ID)=A.CONTEXT_VALUE  ");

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

                if (llstParam[Definition.CONDITION_KEY_RECIPE_ID] != null)
                {
                    string recipeId = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_RECIPE_ID]);
                    if (!string.IsNullOrEmpty(recipeId) && !recipeId.Equals(Definition.VARIABLE_ALL))
                    {
                        sb.AppendFormat(" WHERE A.CONTEXT_KEY IN ('RECIPE_ID') AND A.CONTEXT_VALUE In ({0}) ", recipeId);
                    }

                    if (!recipeId.Contains("UNDEFINE"))
                    {
                        isFullMatching = false;
                    }
                }

                sb.Append(" ),                                                                                            ");


                sb.Append(" GROUP_FINALL_ITEM AS(                                                                         ");
                sb.Append(" 	SELECT A.AREA_RAWID,A.MODEL_RAWID,A.AREA,A.EQP_MODEL,A.GROUP_NAME,A.GROUP_RAWID,          ");
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" 	C.EQP_ID,C.EQP_MODULE_ID,C.ALIAS,                      ");
                }
                sb.Append(" 	A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,A.MAIN_YN,A.INTERLOCK_YN,                          ");
                sb.Append(" 	A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC,                           ");
                sb.Append("     LISTAGG(DISTINCT b.CONTEXT_KEY || ':' || b.CONTEXT_VALUE ,                                ");
                sb.Append("     ',') WITHIN GROUP ( ORDER BY b.CONTEXT_KEY) AS CONTEXT_INFO,                              ");
                sb.Append("     LISTAGG(DISTINCT D.SPC_RULE_NO || ':' || D.OCAP_LIST,                                     ");
                sb.Append("     ',') WITHIN GROUP ( ORDER BY D.SPC_RULE_NO, D.OCAP_LIST) AS RULE_INFO                     ");
                sb.Append(" 	FROM MODEL_CONFIG A JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID        ");
                sb.Append(" 	JOIN GROUP_ITEM C ON B.MODEL_CONFIG_RAWID = C.RAWID                                       ");
                sb.Append(" 	JOIN MODEL_RULE_MST_SPC D ON A.RAWID = D.MODEL_CONFIG_RAWID                               ");

                sb.Append(" 	GROUP BY A.AREA_RAWID,A.MODEL_RAWID,A.AREA,A.EQP_MODEL, A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,         ");
                sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,               ");
                sb.Append(" 	A.LOWER_SPEC,A.GROUP_NAME,A.GROUP_RAWID                     ");
                if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                {
                    sb.Append(" 	,C.EQP_ID, C.EQP_MODULE_ID,C.ALIAS                      ");
                }
                sb.Append(" )                                                                                            ");
                if (isFullMatching)
                {
                    sb.Append(" ,OTHER_ITEM AS(                                                                               ");
                    sb.Append(" 	SELECT A.AREA_RAWID,A.MODEL_RAWID,A.AREA,A.EQP_MODEL,A.GROUP_NAME,A.GROUP_RAWID,                        ");
                    if (llstParam[Definition.CONDITION_KEY_EQP_ID] != null || llstParam[Definition.CONDITION_KEY_MODULE_ID] != null)
                    {
                        sb.Append(" 	'UNDEFINE' EQP_ID,'UNDEFINE' MODULE_ID,'UNDEFINE' ALIAS,                              ");
                    }
                    sb.Append(" 	A.SPC_MODEL_NAME,A.RAWID,A.PARAM_ALIAS,                                                   ");
                    sb.Append(" 	A.MAIN_YN,A.INTERLOCK_YN,A.ACTIVATION_YN,A.RAW_UCL, A.RAW_LCL,A.UPPER_SPEC,A.LOWER_SPEC,  ");
                    sb.Append(" 	LISTAGG(DISTINCT B.CONTEXT_KEY || ':' || B.CONTEXT_VALUE ,                                ");
                    sb.Append(" 	',') WITHIN GROUP (  ORDER BY B.CONTEXT_KEY) AS CONTEXT_INFO,                             ");
                    sb.Append(" 	LISTAGG(DISTINCT C.SPC_RULE_NO || ':' || C.OCAP_LIST, ',') WITHIN GROUP (                 ");
                    sb.Append(" 	ORDER BY C.SPC_RULE_NO, C.OCAP_LIST) AS RULE_INFO                                         ");
                    sb.Append(" 	FROM MODEL_CONFIG A JOIN MODEL_CONTEXT_MST_SPC B ON A.RAWID = B.MODEL_CONFIG_RAWID        ");
                    sb.Append(" 	JOIN MODEL_RULE_MST_SPC C ON A.RAWID = C.MODEL_CONFIG_RAWID                               ");
                    sb.Append(" 	WHERE B.MODEL_CONFIG_RAWID NOT IN (SELECT RAWID FROM DETAIL_CONFIG)                       ");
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
                sb.Append(" SELECT MODEL_CONFIG_RAWID,SUM(SAMPLE_COUNT) DATA_COUNT FROM DATA_TRX_SPC      ");
                sb.Append(" WHERE                                                ");
                if (llstParam["MODEL_CONFIG_RAWID"] != null)
                {
                    modelConfigRawid = _commondata.MakeVariablesList((ArrayList)llstParam["MODEL_CONFIG_RAWID"]);
                }

                if (!string.IsNullOrEmpty(modelConfigRawid) && !modelConfigRawid.Equals(Definition.VARIABLE_ALL))
                {
                    sb.AppendFormat(" MODEL_CONFIG_RAWID IN ({0}) ", modelConfigRawid);
                }
                sb.Append(" 	AND ((SPC_START_DTTS >= to_date(:vSTART_DTTS_1,'yyyy-MM-dd hh24:mi:ss' )                        ");
                sb.Append(" 		AND SPC_START_DTTS <= to_date(:vEND_DTTS_1,'yyyy-MM-dd hh24:mi:ss' ))                   ");
                sb.Append(" 		OR (SPC_START_DTTS >= to_date(:vSTART_DTTS_2,'yyyy-MM-dd hh24:mi:ss' )                    ");
                sb.Append(" 			AND SPC_END_DTTS <= to_date(:vEND_DTTS_2,'yyyy-MM-dd hh24:mi:ss' ))               ");
                sb.Append(" 			OR (SPC_END_DTTS >= to_date(:vSTART_DTTS_3,'yyyy-MM-dd hh24:mi:ss' )                ");
                sb.Append(" 				AND SPC_END_DTTS < to_date(:vEND_DTTS_3,'yyyy-MM-dd hh24:mi:ss' )))          ");
                sb.Append(" GROUP BY MODEL_CONFIG_RAWID                                    ");
                sb.Append(" UNION ALL                                               ");
                sb.Append(" SELECT MODEL_CONFIG_RAWID,COUNT(1) DATA_COUNT  FROM DATA_TEMP_TRX_SPC            ");
                sb.Append(" WHERE                                                ");
                if (!string.IsNullOrEmpty(modelConfigRawid) && !modelConfigRawid.Equals(Definition.VARIABLE_ALL))
                {
                    sb.AppendFormat(" MODEL_CONFIG_RAWID IN ({0}) ", modelConfigRawid);
                }
                sb.Append(" AND SPC_DATA_DTTS BETWEEN to_date(:vSTART_DTTS_1,'yyyy-MM-dd hh24:mi:ss' ) AND to_date(:vEND_DTTS_2,'yyyy-MM-dd hh24:mi:ss' ) ");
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

        public DataSet DeleteSPCModelInfo(byte[] param,bool isATT = false)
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

                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);
                llfieldData.Add(string.Format("{0}+SYSTIMESTAMP", COLUMN.LAST_UPDATE_DTTS), "");
                llfieldData.Add(COLUMN.LAST_UPDATE_BY, llstParam[Definition.CONDITION_KEY_USER_ID].ToString());
                base.BeginTrans();

                //llstWhereData.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));
                string modelRawid = string.Empty, modelConfigRawid = string.Empty;

                if (llstParam[Definition.CONDITION_KEY_MODEL_RAWID] != null)
                {
                    modelRawid = _commondata.MakeVariablesList((ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID]);
                    sb.AppendFormat(" MODEL_CONFIG_RAWID IN (SELECT RAWID FROM " + modelConfigMstTblName + " WHERE MODEL_RAWID IN ({0})) ", modelRawid);
                }

                if (llstParam["MODEL_CONFIG_RAWID"] != null)
                {
                    if (sb.Length > 0)
                        sb.Append(" OR ");
                    modelConfigRawid = _commondata.MakeVariablesList((ArrayList)llstParam["MODEL_CONFIG_RAWID"]);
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
    }
}
