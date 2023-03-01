using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using BISTel.eSPC.Common;
using BISTel.eSPC.Data.Server.Gauss.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System.Collections;

namespace BISTel.eSPC.Custom.Data.Server.Modeling
{
    public class MultiSPCModelDataCall : DataBase
    {
        CommonUtility _ComUtil = new CommonUtility();
        CommonData _commondata = new CommonData();

        public DataTable GetModelMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            //LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);

                //if (llstParam[Definition.VARIABLE_USE_COMMA] is bool)
                //{
                //    useComma = (bool)llstParam[Definition.VARIABLE_USE_COMMA];
                //}

                //#00. MODEL_MST_SPC
                sb.Append(" SELECT RAWID            ");
                sb.Append("      , SPC_MODEL_NAME   ");
                sb.Append("      , LOCATION_RAWID   ");
                sb.Append("      , AREA_RAWID       ");
                sb.Append("      , DESCRIPTION      ");
                sb.Append("      , CREATE_BY        ");
                sb.Append("      , CREATE_DTTS      ");
                sb.Append("      , LAST_UPDATE_BY   ");
                sb.Append("      , LAST_UPDATE_DTTS ");
                sb.Append("      , EQP_MODEL        ");
                sb.Append("      , GROUP_RAWID      ");
                sb.Append("   FROM " + TABLE.MODEL_MST_SPC);
                sb.Append("  WHERE 1 = 1            ");

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    //sb.Append("   AND RAWID = :vMODEL_RAWID ");
                    //llstCondition.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" AND RAWID IN ({0}) ", sCodeList));
                }

                dsTemp = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn.TableName = TABLE.MODEL_MST_SPC;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            return dtReturn;
        }

        public DataTable GetModelConfigMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);

                sb.Remove(0, sb.Length);

                sb.Append(" SELECT MCMS.RAWID                                                        ");
                sb.Append("      , MCMS.MODEL_RAWID                                                  ");
                sb.Append("      , MCMS.PARAM_TYPE_CD                                                ");
                sb.Append("      , MCMS.PARAM_ALIAS                                                  ");
                if (useComma)
                {
                    sb.Append("      , REPLACE(MCMS.PARAM_LIST, ';', ',')     AS PARAM_LIST              ");
                }
                else
                {
                    sb.Append("      , MCMS.PARAM_LIST                                                   ");
                }
                sb.Append("      , MCMS.COMPLEX_YN                                                   ");
                sb.Append("      , MCMS.REF_PARAM                                                    ");
                if (useComma)
                {
                    sb.Append("      , REPLACE(MCMS.REF_PARAM_LIST, ';', ',') AS REF_PARAM_LIST          ");
                }
                else
                {
                    sb.Append("      , MCMS.REF_PARAM_LIST                                               ");
                }
                sb.Append("      , MCMS.MAIN_YN                                                      ");
                sb.Append("      , MCMS.AUTO_TYPE_CD                                                 ");
                sb.Append("      , MCMS.AUTO_SUB_YN                                                  ");
                sb.Append("      , MCMS.USE_EXTERNAL_SPEC_YN                                         ");
                sb.Append("      , MCMS.INTERLOCK_YN                                                 ");
                sb.Append("      , CASE WHEN MCMS.RAWID = CNT.MODEL_CONFIG_RAWID                     ");
                sb.Append("             THEN 'Y'                                                     ");
                sb.Append("             ELSE 'N'                                                     ");
                sb.Append("        END AS ALARM_SUSPENSION                                           ");
                sb.Append("      , TRUNC(MCMS.UPPER_SPEC, 16)    AS UPPER_SPEC                       ");
                sb.Append("      , TRUNC(MCMS.LOWER_SPEC, 16)    AS LOWER_SPEC                       ");
                sb.Append("      , TRUNC(MCMS.UPPER_CONTROL, 16) AS UPPER_CONTROL                    ");
                sb.Append("      , TRUNC(MCMS.LOWER_CONTROL, 16) AS LOWER_CONTROL                    ");
                sb.Append("      , MCMS.SAMPLE_COUNT                                                 ");
                sb.Append("      , MCMS.EWMA_LAMBDA                                                  ");
                sb.Append("      , MCMS.MOVING_COUNT                                                 ");
                sb.Append("      , TRUNC(MCMS.CENTER_LINE, 16)   AS CENTER_LINE                      ");
                sb.Append("      , MCMS.DESCRIPTION                                                  ");
                sb.Append("      , MCMS.CREATE_DTTS                                                  ");
                sb.Append("      , MCMS.CREATE_BY                                                    ");
                sb.Append("      , MCMS.LAST_UPDATE_DTTS                                             ");
                sb.Append("      , MCMS.LAST_UPDATE_BY                                               ");
                sb.Append("      , MCMS.AUTOCALC_YN                                                  ");
                sb.Append("      , MCMS.SUB_ALARM_SUSPENSION_YN                                      ");
                sb.Append("      , TRUNC(MCMS.TARGET, 16)             AS TARGET                      ");
                sb.Append("      , MCMS.MANAGE_TYPE_CD                                               ");
                sb.Append("      , TRUNC(MCMS.STD, 16)                AS STD                         ");
                sb.Append("      , TRUNC(MCMS.RAW_UCL, 16)            AS RAW_UCL                     ");
                sb.Append("      , TRUNC(MCMS.RAW_LCL, 16)            AS RAW_LCL                     ");
                sb.Append("      , TRUNC(MCMS.RAW_CENTER_LINE, 16)    AS RAW_CENTER_LINE             ");
                sb.Append("      , TRUNC(MCMS.STD_UCL, 16)            AS STD_UCL                     ");
                sb.Append("      , TRUNC(MCMS.STD_LCL, 16)            AS STD_LCL                     ");
                sb.Append("      , TRUNC(MCMS.STD_CENTER_LINE, 16)    AS STD_CENTER_LINE             ");
                sb.Append("      , TRUNC(MCMS.RANGE_UCL, 16)          AS RANGE_UCL                   ");
                sb.Append("      , TRUNC(MCMS.RANGE_LCL, 16)          AS RANGE_LCL                   ");
                sb.Append("      , TRUNC(MCMS.RANGE_CENTER_LINE, 16)  AS RANGE_CENTER_LINE           ");
                sb.Append("      , TRUNC(MCMS.EWMA_M_UCL, 16)         AS EWMA_M_UCL                  ");
                sb.Append("      , TRUNC(MCMS.EWMA_M_LCL, 16)         AS EWMA_M_LCL                  ");
                sb.Append("      , TRUNC(MCMS.EWMA_M_CENTER_LINE, 16) AS EWMA_M_CENTER_LINE          ");
                sb.Append("      , TRUNC(MCMS.EWMA_R_UCL, 16)         AS EWMA_R_UCL                  ");
                sb.Append("      , TRUNC(MCMS.EWMA_R_LCL, 16)         AS EWMA_R_LCL                  ");
                sb.Append("      , TRUNC(MCMS.EWMA_R_CENTER_LINE, 16) AS EWMA_R_CENTER_LINE          ");
                sb.Append("      , TRUNC(MCMS.EWMA_S_UCL, 16)         AS EWMA_S_UCL                  ");
                sb.Append("      , TRUNC(MCMS.EWMA_S_LCL, 16)         AS EWMA_S_LCL                  ");
                sb.Append("      , TRUNC(MCMS.EWMA_S_CENTER_LINE, 16) AS EWMA_S_CENTER_LINE          ");
                sb.Append("      , TRUNC(MCMS.MA_UCL, 16)             AS MA_UCL                      ");
                sb.Append("      , TRUNC(MCMS.MA_LCL, 16)             AS MA_LCL                      ");
                sb.Append("      , TRUNC(MCMS.MA_CENTER_LINE, 16)     AS MA_CENTER_LINE              ");
                sb.Append("      , TRUNC(MCMS.MR_UCL, 16)             AS MR_UCL                      ");
                sb.Append("      , TRUNC(MCMS.MR_LCL, 16)             AS MR_LCL                      ");
                sb.Append("      , TRUNC(MCMS.MR_CENTER_LINE, 16)     AS MR_CENTER_LINE              ");
                sb.Append("      , TRUNC(MCMS.MS_UCL, 16)             AS MS_UCL                      ");
                sb.Append("      , TRUNC(MCMS.MS_LCL, 16)             AS MS_LCL                      ");
                sb.Append("      , TRUNC(MCMS.MS_CENTER_LINE, 16)     AS MS_CENTER_LINE              ");
                sb.Append("      , TRUNC(MCMS.ZONE_A_UCL, 16)         AS ZONE_A_UCL                  ");
                sb.Append("      , TRUNC(MCMS.ZONE_A_LCL, 16)         AS ZONE_A_LCL                  ");
                sb.Append("      , TRUNC(MCMS.ZONE_B_UCL, 16)         AS ZONE_B_UCL                  ");
                sb.Append("      , TRUNC(MCMS.ZONE_B_LCL, 16)         AS ZONE_B_LCL                  ");
                sb.Append("      , TRUNC(MCMS.ZONE_C_UCL, 16)         AS ZONE_C_UCL                  ");
                sb.Append("      , TRUNC(MCMS.ZONE_C_LCL, 16)         AS ZONE_C_LCL                  ");
                sb.Append("      , MCMS.ACTIVATION_YN                                                ");
                sb.Append("      , MCMS.SUB_INTERLOCK_YN                                             ");
                sb.Append("      , MCMS.INHERIT_MAIN_YN                                              ");
                sb.Append("      , MCMS.OFFSET_YN                                                    ");
                sb.Append("      , TRUNC(MCMS.SPEC_USL_OFFSET, 16)   AS SPEC_USL_OFFSET              ");
                sb.Append("      , TRUNC(MCMS.SPEC_LSL_OFFSET, 16)   AS SPEC_LSL_OFFSET              ");
                sb.Append("      , TRUNC(MCMS.MEAN_UCL_OFFSET, 16)   AS MEAN_UCL_OFFSET              ");
                sb.Append("      , TRUNC(MCMS.MEAN_LCL_OFFSET, 16)   AS MEAN_LCL_OFFSET              ");
                sb.Append("      , TRUNC(MCMS.RAW_UCL_OFFSET, 16)    AS RAW_UCL_OFFSET               ");
                sb.Append("      , TRUNC(MCMS.RAW_LCL_OFFSET, 16)    AS RAW_LCL_OFFSET               ");
                sb.Append("      , TRUNC(MCMS.STD_UCL_OFFSET, 16)    AS STD_UCL_OFFSET               ");
                sb.Append("      , TRUNC(MCMS.STD_LCL_OFFSET, 16)    AS STD_LCL_OFFSET               ");
                sb.Append("      , TRUNC(MCMS.RANGE_UCL_OFFSET, 16)  AS RANGE_UCL_OFFSET             ");
                sb.Append("      , TRUNC(MCMS.RANGE_LCL_OFFSET, 16)  AS RANGE_LCL_OFFSET             ");
                sb.Append("      , TRUNC(MCMS.EWMA_M_UCL_OFFSET, 16) AS EWMA_M_UCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.EWMA_M_LCL_OFFSET, 16) AS EWMA_M_LCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.EWMA_R_UCL_OFFSET, 16) AS EWMA_R_UCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.EWMA_R_LCL_OFFSET, 16) AS EWMA_R_LCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.EWMA_S_UCL_OFFSET, 16) AS EWMA_S_UCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.EWMA_S_LCL_OFFSET, 16) AS EWMA_S_LCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.MA_UCL_OFFSET, 16)     AS MA_UCL_OFFSET                ");
                sb.Append("      , TRUNC(MCMS.MA_LCL_OFFSET, 16)     AS MA_LCL_OFFSET                ");
                sb.Append("      , TRUNC(MCMS.MR_UCL_OFFSET, 16)     AS MR_UCL_OFFSET                ");
                sb.Append("      , TRUNC(MCMS.MR_LCL_OFFSET, 16)     AS MR_LCL_OFFSET                ");
                sb.Append("      , TRUNC(MCMS.MS_UCL_OFFSET, 16)     AS MS_UCL_OFFSET                ");
                sb.Append("      , TRUNC(MCMS.MS_LCL_OFFSET, 16)     AS MS_LCL_OFFSET                ");
                sb.Append("      , TRUNC(MCMS.ZONE_A_UCL_OFFSET, 16) AS ZONE_A_UCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.ZONE_A_LCL_OFFSET, 16) AS ZONE_A_LCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.ZONE_B_UCL_OFFSET, 16) AS ZONE_B_UCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.ZONE_B_LCL_OFFSET, 16) AS ZONE_B_LCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.ZONE_C_UCL_OFFSET, 16) AS ZONE_C_UCL_OFFSET            ");
                sb.Append("      , TRUNC(MCMS.ZONE_C_LCL_OFFSET, 16) AS ZONE_C_LCL_OFFSET            ");
                sb.Append("      , MCMS.MISSINGDATA_YN                                               ");
                sb.Append("      , TRUNC(MCMS.UPPER_HALT, 16)        AS UPPER_HALT                   ");
                sb.Append("      , TRUNC(MCMS.LOWER_HALT, 16)        AS LOWER_HALT                   ");
                sb.Append("      , TRUNC(MCMS.UPPER_FILTER, 16)      AS UPPER_FILTER                 ");
                sb.Append("      , TRUNC(MCMS.LOWER_FILTER, 16)      AS LOWER_FILTER                 ");
                sb.Append("      , MCMS.SUB_AUTOCALC_YN                                              ");
                sb.Append("      , TRUNC(MCMS.UPPER_TECHNICAL_LIMIT, 16) AS UPPER_TECHNICAL_LIMIT    ");
                sb.Append("      , TRUNC(MCMS.LOWER_TECHNICAL_LIMIT, 16) AS LOWER_TECHNICAL_LIMIT    ");
                sb.Append("      , MCMS.USE_NORM_YN                                                  ");
                sb.Append("      , MCMS.CHART_MODE_CD                                                ");
                sb.Append("      , MCMS.VERSION                                                      ");
                sb.Append("      , MCMS.VALIDATION_SAME_MODULE_YN                                    ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("      , MAIN.SPC_DATA_LEVEL                                               ");
                }
                else
                {
                    sb.Append("      , MCMS.SPC_DATA_LEVEL                                               ");
                }
                sb.Append("      , MCMS.CHART_DESCRIPTION                                            ");
                sb.Append("      , MCMS.SAVE_COMMENT                                                 ");
                sb.Append("      , B.NAME   AS PARAM_TYPE                                            ");
                sb.Append("      , CC.NAME  AS MANAGE_TYPE_NAME                                      ");
                sb.Append("   FROM MODEL_CONFIG_MST_SPC MCMS                                         ");
                sb.Append("        LEFT OUTER JOIN (SELECT CODE                                      ");
                sb.Append("                              , NAME                                      ");
                sb.Append("                           FROM CODE_MST_PP                               ");
                sb.Append("                          WHERE CATEGORY = 'SPC_PARAM_TYPE') B            ");
                sb.Append("            ON MCMS.PARAM_TYPE_CD = B.CODE                                ");
                sb.Append("        LEFT OUTER JOIN (SELECT CODE                                      ");
                sb.Append("                              , NAME                                      ");
                sb.Append("                           FROM CODE_MST_PP                               ");
                sb.Append("                          WHERE CATEGORY = 'SPC_MANAGE_TYPE') CC          ");
                sb.Append("            ON MCMS.MANAGE_TYPE_CD = CC.CODE                              ");
                sb.Append("        LEFT OUTER JOIN (SELECT MSMS.MODEL_CONFIG_RAWID                   ");
                sb.Append("                              , COUNT(MSMS.MODEL_CONFIG_RAWID) AS CNT     ");
                sb.Append("                           FROM MODEL_CONFIG_MST_SPC MCMS                 ");
                sb.Append("                                JOIN MODEL_SUSPENSION_MST_SPC MSMS        ");
                sb.Append("                                  ON MCMS.RAWID = MSMS.MODEL_CONFIG_RAWID ");
                sb.Append("                                 AND MSMS.ACTIVATION_YN = 'Y'             ");
                sb.Append("                           WHERE 1 = 1                                    ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    //sb.Append("                            AND MCMS.MODEL_RAWID = :vMODEL_RAWID_1          ");
                    //llstCondition.Add("vMODEL_RAWID_1", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" AND MCMS.MODEL_RAWID IN ({0}) ", sCodeList));
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("                            AND MCMS.RAWID       = :vMODEL_CONFIG_RAWID_1   ");
                    llstCondition.Add("vMODEL_CONFIG_RAWID_1", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                }
                sb.Append("                         GROUP BY MSMS.MODEL_CONFIG_RAWID                 ");
                sb.Append("                         HAVING COUNT(MSMS.MODEL_CONFIG_RAWID) > 0) CNT   ");
                sb.Append("            ON CNT.MODEL_CONFIG_RAWID = MCMS.RAWID                        ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("        INNER JOIN MODEL_CONFIG_MST_SPC MAIN                              ");
                    sb.Append("            ON MCMS.MODEL_RAWID = MAIN.MODEL_RAWID                        ");
                    sb.Append("           AND MAIN.MAIN_YN = 'Y'                                         ");
                }
                sb.Append("  WHERE 1 = 1                                                             ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    //sb.Append("    AND MCMS.MODEL_RAWID = :vMODEL_RAWID_2                                  ");
                    //llstCondition.Add("vMODEL_RAWID_2", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" AND MCMS.MODEL_RAWID IN ({0}) ", sCodeList));
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("    AND MCMS.RAWID       = :vMODEL_CONFIG_RAWID_2                           ");
                    llstCondition.Add("vMODEL_CONFIG_RAWID_2", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                }
                sb.Append(" ORDER BY MCMS.MODEL_RAWID ,MCMS.MAIN_YN DESC, MCMS.RAWID                                   ");

                dsTemp = this.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn.TableName = TABLE.MODEL_CONFIG_MST_SPC;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dtReturn;
        }

        public DataTable GetModelConfigOptMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);
                sb.Remove(0, sb.Length);
                sb.Append(" SELECT A.RAWID                                                      ");
                sb.Append("      , A.MODEL_CONFIG_RAWID                                         ");
                sb.Append("      , A.DEFAULT_CHART_LIST                                         ");
                sb.Append("      , A.SPC_PARAM_CATEGORY_CD                                      ");
                sb.Append("      , A.SPC_PRIORITY_CD                                            ");
                sb.Append("      , A.AUTO_CPK_YN                                                ");
                sb.Append("      , A.RESTRICT_SAMPLE_COUNT                                      ");
                sb.Append("      , A.RESTRICT_SAMPLE_DAYS                                       ");
                sb.Append("      , A.RESTRICT_SAMPLE_HOURS                                      ");
                sb.Append("      , B.NAME AS SPC_PARAM_CATEGORY                                 ");
                sb.Append("      , C.NAME AS SPC_PRIORITY                                       ");
                sb.Append("   FROM " + TABLE.MODEL_CONFIG_OPT_MST_SPC + " A ");
                sb.Append("        LEFT OUTER JOIN (SELECT CODE                                 ");
                sb.Append("                              , NAME                                 ");
                sb.Append("                           FROM CODE_MST_PP                          ");
                sb.Append("                          WHERE CATEGORY = 'SPC_PARAM_CATEGORY') B   ");
                sb.Append("            ON (A.SPC_PARAM_CATEGORY_CD = B.CODE)                    ");
                sb.Append("        LEFT OUTER JOIN (SELECT CODE                                 ");
                sb.Append("                              , NAME                                 ");
                sb.Append("                           FROM CODE_MST_PP                          ");
                sb.Append("                          WHERE CATEGORY = 'SPC_PRIOTIRY') C         ");
                sb.Append("            ON (A.SPC_PRIORITY_CD = C.CODE)                          ");
                sb.Append("  WHERE 1 = 1                                                        ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    sb.Append("    AND A.MODEL_CONFIG_RAWID IN (SELECT RAWID                        ");
                    sb.Append("                                   FROM MODEL_CONFIG_MST_SPC         ");
                    //sb.Append("                                  WHERE MODEL_RAWID = :vMODEL_RAWID) ");
                    //llstCondition.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) )", sCodeList));
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("    AND A.MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID                  ");
                    llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                }

                dsTemp = this.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn.TableName = TABLE.MODEL_CONFIG_OPT_MST_SPC;
                }

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dtReturn;
        }

        public DataTable GetModelContextMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);
                sb.Remove(0, sb.Length);

                sb.Append(" SELECT MCMS.RAWID                                                      ");
                sb.Append("      , MCMS.MODEL_CONFIG_RAWID                                         ");
                sb.Append("      , MCMS.CONTEXT_KEY                                                ");
                if (useComma)
                {
                    sb.Append("      , REPLACE(MCMS.CONTEXT_VALUE, ';', ',') AS CONTEXT_VALUE          ");
                }
                else
                {
                    sb.Append("      , MCMS.CONTEXT_VALUE                                              ");
                }
                sb.Append("      , MCMS.EXCLUDE_LIST                                               ");
                sb.Append("      , MCMS.KEY_ORDER                                                  ");
                sb.Append("      , MCMS.CREATE_DTTS                                                ");
                sb.Append("      , MCMS.CREATE_BY                                                  ");
                sb.Append("      , MCMS.LAST_UPDATE_DTTS                                           ");
                sb.Append("      , MCMS.LAST_UPDATE_BY                                             ");
                sb.Append("      , MCMS.GROUP_YN                                                   ");
                sb.Append("      , MCMS.VERSION                                                    ");
                sb.Append("      , AA.NAME AS CONTEXT_KEY_NAME                                     ");
                sb.Append("   FROM " + TABLE.MODEL_CONTEXT_MST_SPC + " MCMS                        ");
                sb.Append("      , (SELECT CODE                                                    ");
                sb.Append("              , NAME                                                    ");
                sb.Append("           FROM CODE_MST_PP                                             ");
                sb.Append("          WHERE CATEGORY = 'CONTEXT_TYPE'                               ");
                sb.Append("         UNION                                                          ");
                sb.Append("         SELECT CODE                                                    ");
                sb.Append("              , NAME                                                    ");
                sb.Append("           FROM CODE_MST_PP                                             ");
                sb.Append("          WHERE CATEGORY = 'SPC_CONTEXT_TYPE') AA                       ");
                sb.Append("  WHERE MCMS.CONTEXT_KEY = AA.CODE                                      ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    sb.Append("    AND MCMS.MODEL_CONFIG_RAWID IN (SELECT RAWID                        ");
                    sb.Append("                                      FROM MODEL_CONFIG_MST_SPC         ");
                    //sb.Append("                                     WHERE MODEL_RAWID = :vMODEL_RAWID) ");
                    //llstCondition.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) )", sCodeList));
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("    AND MCMS.MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID                  ");
                    llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                }

                sb.Append(" ORDER BY MCMS.KEY_ORDER ASC                                            ");

                dsTemp = this.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn.TableName = TABLE.MODEL_CONTEXT_MST_SPC;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dtReturn;
        }

        public DataTable GetModelRuleMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);
                sb.Remove(0, sb.Length);
                sb.Append(" SELECT A.RAWID                                                                           ");
                sb.Append("      , A.MODEL_CONFIG_RAWID                                                              ");
                sb.Append("      , A.SPC_RULE_NO                                                                     ");
                sb.Append("      , A.OCAP_LIST                                                                       ");
                sb.Append("      , A.ALARM_LEVEL_CD                                                                  ");
                sb.Append("      , A.RULE_ORDER                                                                      ");
                sb.Append("      , A.USE_MAIN_SPEC_YN                                                                ");
                sb.Append("      , B.DESCRIPTION                                                                     ");
                sb.Append("      , CASE WHEN A.USE_MAIN_SPEC_YN = 'Y' THEN 'True' WHEN A.USE_MAIN_SPEC_YN = 'N' THEN 'False' ELSE 'True' END AS USE_MAIN_SPEC ");
                sb.Append("      , '' AS RULE_OPTION                                                                 ");
                sb.Append("      , '' AS RULE_OPTION_DATA                                                            ");
                sb.Append("   FROM " + TABLE.MODEL_RULE_MST_SPC + " A                                                ");
                sb.Append("        LEFT OUTER JOIN " + TABLE.RULE_MST_SPC + " B                                      ");
                sb.Append("          ON A.SPC_RULE_NO = B.SPC_RULE_NO                                                ");
                sb.Append("  WHERE 1 = 1                                                                             ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    sb.Append("    AND A.MODEL_CONFIG_RAWID IN (SELECT RAWID                                             ");
                    sb.Append("                                   FROM " + TABLE.MODEL_CONFIG_MST_SPC + "                ");
                    //sb.Append("                                  WHERE MODEL_RAWID = :vMODEL_RAWID)                      ");
                    //llstCondition.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) )", sCodeList));
                }
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("    AND A.MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID                                       ");
                    llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                }

                sb.Append(" ORDER BY A.SPC_RULE_NO ASC                                                               ");

                dsTemp = this.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn.TableName = TABLE.MODEL_RULE_MST_SPC;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dtReturn;
        }

        public DataTable GetModelRuleOptMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);
                sb.Remove(0, sb.Length);

                sb.Append(" SELECT A.RAWID                                                                             ");
                sb.Append("      , A.MODEL_RULE_RAWID                                                                  ");
                sb.Append("      , A.RULE_OPTION_NO                                                                    ");
                sb.Append("      , A.CREATE_DTTS                                                                       ");
                sb.Append("      , A.CREATE_BY                                                                         ");
                sb.Append("      , A.LAST_UPDATE_DTTS                                                                  ");
                sb.Append("      , A.LAST_UPDATE_BY                                                                    ");
                if (useComma)
                {
                    sb.Append("      , REPLACE(A.RULE_OPTION_VALUE, ';', ',') AS RULE_OPTION_VALUE                         ");
                }
                else
                {
                    sb.Append("      , A.RULE_OPTION_VALUE                                                                 ");
                }
                sb.Append("      , A.VERSION                                                                           ");
                sb.Append("      , A.SPC_RULE_NO                                                                       ");
                sb.Append("      , B.OPTION_NAME                                                                       ");
                sb.Append("      , B.DESCRIPTION                                                                       ");
                sb.Append("   FROM (SELECT MRO.RAWID                                                                   ");
                sb.Append("              , MRO.MODEL_RULE_RAWID                                                        ");
                sb.Append("              , MRO.RULE_OPTION_NO                                                          ");
                sb.Append("              , MRO.CREATE_DTTS                                                             ");
                sb.Append("              , MRO.CREATE_BY                                                               ");
                sb.Append("              , MRO.LAST_UPDATE_DTTS                                                        ");
                sb.Append("              , MRO.LAST_UPDATE_BY                                                          ");
                sb.Append("              , MRO.RULE_OPTION_VALUE                                                       ");
                sb.Append("              , MRO.VERSION                                                                 ");
                sb.Append("              , MRM.SPC_RULE_NO                                                             ");
                sb.Append("           FROM " + TABLE.MODEL_RULE_OPT_MST_SPC + " MRO                                                  ");
                sb.Append("                RIGHT OUTER JOIN (SELECT MRM.RAWID                                          ");
                sb.Append("                                       , MRM.SPC_RULE_NO                                    ");
                sb.Append("                                    FROM " + TABLE.MODEL_RULE_MST_SPC + " MRM                             ");
                sb.Append("                                         JOIN " + TABLE.MODEL_CONFIG_MST_SPC + " MCM                      ");
                sb.Append("                                           ON MRM.MODEL_CONFIG_RAWID = MCM.RAWID            ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    //sb.Append("                                          AND MCM.MODEL_RAWID   = :vMODEL_RAWID             ");
                    //llstCondition.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" AND MCM.MODEL_RAWID IN ({0}) ", sCodeList));
                }
                sb.Append("                                    WHERE 1 = 1                                             ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("                                   AND MRM.MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID ");
                    llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                }

                sb.Append("                                   ) MRM                                                    ");
                sb.Append("                              ON MRO.MODEL_RULE_RAWID = MRM.RAWID) A                        ");
                sb.Append("        LEFT OUTER JOIN (SELECT A.RAWID AS RULE_RAWID                                       ");
                sb.Append("                              , A.SPC_RULE_NO                                               ");
                sb.Append("                              , B.RULE_OPTION_NO                                            ");
                sb.Append("                              , B.OPTION_NAME                                               ");
                sb.Append("                              , B.DESCRIPTION                                               ");
                sb.Append("                           FROM " + TABLE.RULE_MST_SPC + " A                                ");
                sb.Append("                                LEFT OUTER JOIN " + TABLE.RULE_OPT_MST_SPC + " B            ");
                sb.Append("                                             ON A.RAWID = B.RULE_RAWID) B                   ");
                sb.Append("                     ON A.SPC_RULE_NO    = B.SPC_RULE_NO                                    ");
                sb.Append("                    AND A.RULE_OPTION_NO = B.RULE_OPTION_NO                                 ");


                dsTemp = this.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn.TableName = TABLE.MODEL_RULE_OPT_MST_SPC;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dtReturn;
        }

        public DataTable GetModelSuspensionMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);
                sb.Remove(0, sb.Length);
                sb.Append(" SELECT RAWID                                                            ");
                sb.Append("      , SPC_RULE_GROUP                                                   ");
                sb.Append("      , ACTIVATION_YN                                                    ");
                sb.Append("      , AUTO_PERIOD                                                      ");
                sb.Append("      , AUTO_RESET_YN                                                    ");
                sb.Append("      , AUTO_RESET_SAMPLE_COUNT                                          ");
                sb.Append("      , MANUAL_SUSPENSION_DTTS                                           ");
                sb.Append("   FROM MODEL_SUSPENSION_MST_SPC                                         ");
                sb.Append("  WHERE 1 = 1                                                            ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    sb.Append("    AND MODEL_CONFIG_RAWID IN (SELECT RAWID                              ");
                    sb.Append("                                 FROM " + TABLE.MODEL_CONFIG_MST_SPC + " ");
                    //sb.Append("                                WHERE MODEL_RAWID = :vMODEL_RAWID)       ");
                    //llstCondition.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) )", sCodeList));
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("    AND MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID                        ");
                    llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                }

                dsTemp = this.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn.TableName = TABLE.MODEL_SUSPENSION_MST_SPC;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dtReturn;
        }

        public DataTable GetModelAutoCalcMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);
                sb.Remove(0, sb.Length);

                //SPC-1129 BY STELLA
                sb.Append(" SELECT RAWID                                                            ");
                sb.Append("      , MODEL_CONFIG_RAWID                                               ");
                sb.Append("      , AUTOCALC_PERIOD                                                  ");
                sb.Append("      , MIN_SAMPLES                                                      ");
                sb.Append("      , DEFAULT_PERIOD                                                   ");
                sb.Append("      , MAX_PERIOD                                                       ");
                sb.Append("      , CONTROL_LIMIT                                                    ");
                sb.Append("      , CONTROL_THRESHOLD                                                ");
                sb.Append("      , CREATE_DTTS                                                      ");
                sb.Append("      , CREATE_BY                                                        ");
                sb.Append("      , LAST_UPDATE_DTTS                                                 ");
                sb.Append("      , LAST_UPDATE_BY                                                   ");
                sb.Append("      , COALESCE(AUTO_CALC_TYPE, 'SCHEDULE') AS AUTO_CALC_TYPE                ");
                sb.Append("      , CALC_COUNT                                                       ");
                sb.Append("      , STD_YN                                                           ");
                sb.Append("      , RAW_CL_YN                                                        ");
                sb.Append("      , MEAN_CL_YN                                                       ");
                sb.Append("      , STD_CL_YN                                                        ");
                sb.Append("      , RANGE_CL_YN                                                      ");
                sb.Append("      , EWMA_M_CL_YN                                                     ");
                sb.Append("      , EWMA_R_CL_YN                                                     ");
                sb.Append("      , EWMA_S_CL_YN                                                     ");
                sb.Append("      , MA_CL_YN                                                         ");
                sb.Append("      , COALESCE(MR_CL_YN, 'N') AS MR_CL_YN                                   ");
                sb.Append("      , MS_CL_YN                                                         ");
                sb.Append("      , ZONE_YN                                                          ");
                sb.Append("      , SHIFT_CALC_YN                                                    ");
                sb.Append("      , WITHOUT_IQR_YN                                                   ");
                sb.Append("      , SAMPLE_WITHOUT_OOS_YN                                            ");
                sb.Append("      , VERSION                                                          ");
                sb.Append("      , SAMPLE_RAW_PERIOD                                                ");
                sb.Append("      , SAMPLE_RAW_CNT                                                   ");
                sb.Append("      , SAMPLE_RAW_CALC_CNT                                              ");
                sb.Append("      , SAMPLE_RAW_INITIAL_CNT                                           ");
                sb.Append("      , SAMPLE_STATS_PERIOD                                              ");
                sb.Append("      , SAMPLE_STATS_CNT                                                 ");
                sb.Append("      , SAMPLE_STATS_CALC_CNT                                            ");
                sb.Append("      , SAMPLE_STATS_INITIAL_CNT                                         ");
                sb.Append("      , THRESHOLD_OFF_YN                                                 ");
                sb.Append("      , INITIAL_CALC_COUNT                                               ");
                sb.Append("      , COALESCE(RAW_CALC_CNT, 0)    AS RAW_CALC_CNT                          ");
                sb.Append("      , COALESCE(MEAN_CALC_CNT, 0)   AS MEAN_CALC_CNT                         ");
                sb.Append("      , COALESCE(STD_CALC_CNT, 0)    AS STD_CALC_CNT                          ");
                sb.Append("      , COALESCE(RANGE_CALC_CNT, 0)  AS RANGE_CALC_CNT                        ");
                sb.Append("      , COALESCE(EWMA_M_CALC_CNT, 0) AS EWMA_M_CALC_CNT                       ");
                sb.Append("      , COALESCE(EWMA_R_CALC_CNT, 0) AS EWMA_R_CALC_CNT                       ");
                sb.Append("      , COALESCE(EWMA_S_CALC_CNT, 0) AS EWMA_S_CALC_CNT                       ");
                sb.Append("      , COALESCE(MA_CALC_CNT, 0)     AS MA_CALC_CNT                           ");
                sb.Append("      , COALESCE(MR_CALC_CNT, 0)     AS MR_CALC_CNT                           ");
                sb.Append("      , COALESCE(MS_CALC_CNT, 0)     AS MS_CALC_CNT                           ");
                sb.Append("      , RAW_CALC_VALUE                                                   ");
                sb.Append("      , MEAN_CALC_VALUE                                                  ");
                sb.Append("      , STD_CALC_VALUE                                                   ");
                sb.Append("      , RANGE_CALC_VALUE                                                 ");
                sb.Append("      , EWMA_M_CALC_VALUE                                                ");
                sb.Append("      , EWMA_R_CALC_VALUE                                                ");
                sb.Append("      , EWMA_S_CALC_VALUE                                                ");
                sb.Append("      , MA_CALC_VALUE                                                    ");
                sb.Append("      , MR_CALC_VALUE                                                    ");
                sb.Append("      , MS_CALC_VALUE                                                    ");
                sb.Append("      , RAW_CALC_OPTION                                                  ");
                sb.Append("      , MEAN_CALC_OPTION                                                 ");
                sb.Append("      , STD_CALC_OPTION                                                  ");
                sb.Append("      , RANGE_CALC_OPTION                                                ");
                sb.Append("      , EWMA_M_CALC_OPTION                                               ");
                sb.Append("      , EWMA_R_CALC_OPTION                                               ");
                sb.Append("      , EWMA_S_CALC_OPTION                                               ");
                sb.Append("      , MA_CALC_OPTION                                                   ");
                sb.Append("      , MR_CALC_OPTION                                                   ");
                sb.Append("      , MS_CALC_OPTION                                                   ");
                sb.Append("      , RAW_CALC_SIDED                                                   ");
                sb.Append("      , MEAN_CALC_SIDED                                                  ");
                sb.Append("      , STD_CALC_SIDED                                                   ");
                sb.Append("      , RANGE_CALC_SIDED                                                 ");
                sb.Append("      , EWMA_M_CALC_SIDED                                                ");
                sb.Append("      , EWMA_R_CALC_SIDED                                                ");
                sb.Append("      , EWMA_S_CALC_SIDED                                                ");
                sb.Append("      , MA_CALC_SIDED                                                    ");
                sb.Append("      , MR_CALC_SIDED                                                    ");
                sb.Append("      , MS_CALC_SIDED                                                    ");
                sb.Append("      , COALESCE(USE_GLOBAL_YN, 'Y')             AS USE_GLOBAL_YN             ");
                sb.Append("      , CONTROL_LIMIT_OPTION                                             ");
                sb.Append("      , COALESCE(PRE_CL_COMPARISON_SKIP_YN, 'N') AS PRE_CL_COMPARISON_SKIP_YN ");
                sb.Append("   FROM MODEL_AUTOCALC_MST_SPC                                           ");
                sb.Append("  WHERE 1 = 1                                                            ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    sb.Append("    AND MODEL_CONFIG_RAWID IN (SELECT RAWID                              ");
                    sb.Append("                                 FROM " + TABLE.MODEL_CONFIG_MST_SPC + " ");
                    //sb.Append("                                WHERE MODEL_RAWID = :vMODEL_RAWID)       ");
                    //llstCondition.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) )", sCodeList));
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("    AND MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID                        ");
                    llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                }

                dsTemp = this.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn.TableName = TABLE.MODEL_AUTOCALC_MST_SPC;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dtReturn;
        }
        public DataTable GetModelChartUdcMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = null;

            try
            {
                llstParam.SetSerialData(param);
                sb.Remove(0, sb.Length);

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append(" SELECT CHART_NAME                                ");
                    sb.Append("      , UDC_01                                    ");
                    sb.Append("      , UDC_02                                    ");
                    sb.Append("      , UDC_03                                    ");
                    sb.Append("      , UDC_04                                    ");
                    sb.Append("      , UDC_05                                    ");
                    sb.Append("   FROM MODEL_CHART_UDC_MST_SPC                   ");
                    sb.Append("  WHERE MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID ");

                    llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));

                    dsTemp = this.Query(sb.ToString(), llstCondition);

                    if (base.ErrorMessage.Length > 0)
                    {
                    }
                    else
                    {
                        dtReturn = new DataTable();
                        dtReturn = dsTemp.Tables[0].Copy();
                        dtReturn.TableName = TABLE.MODEL_CHART_UDC_MST_SPC;
                    }
                }

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dtReturn;
        }

        public DataTable GetConfigPmRecalcMstSpc_Multi(byte[] param, bool useComma)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);
                sb.Remove(0, sb.Length);

                sb.Append(" SELECT MODEL_CONFIG_RAWID                                                                       ");
                sb.Append("      , PM_CALC_YN                                                                               ");
                sb.Append("      , RAW_SAMPLE_COUNT                                                                         ");
                sb.Append("      , MEAN_SAMPLE_COUNT                                                                        ");
                sb.Append("      , MAX(CASE WHEN CHART_TYPE = 'RAW'  THEN PM_CALC_START_DTTS END) AS RAW_PM_CALC_START_DTTS  ");
                sb.Append("      , MAX(CASE WHEN CHART_TYPE = 'RAW'  THEN PM_CALC_END_DTTS   END) AS RAW_PM_CALC_END_DTTS    ");
                sb.Append("      , MAX(CASE WHEN CHART_TYPE = 'MEAN' THEN PM_CALC_START_DTTS END) AS MEAN_PM_CALC_START_DTTS ");
                sb.Append("      , MAX(CASE WHEN CHART_TYPE = 'MEAN' THEN PM_CALC_END_DTTS   END) AS MEAN_PM_CALC_END_DTTS   ");
                sb.Append("   FROM (SELECT MPMS.MODEL_CONFIG_RAWID                                                          ");
                sb.Append("              , MPMS.PM_CALC_YN                                                                  ");
                sb.Append("              , MPMS.RAW_SAMPLE_COUNT                                                            ");
                sb.Append("              , MPMS.MEAN_SAMPLE_COUNT                                                           ");
                sb.Append("              , DPTS.CHART_TYPE                                                                  ");
                sb.Append("              , DPTS.PM_CALC_START_DTTS                                                          ");
                sb.Append("              , DPTS.PM_CALC_END_DTTS                                                            ");
                sb.Append("              , RANK() OVER (PARTITION BY CHART_TYPE ORDER BY DPTS.PM_CALC_END_DTTS DESC) AS RNK ");
                sb.Append("           FROM MODEL_PMRECALC_MST_SPC MPMS                                                      ");
                sb.Append("                LEFT OUTER JOIN DATA_PMRECALC_TRX_SPC DPTS                                       ");
                sb.Append("                             ON MPMS.MODEL_CONFIG_RAWID = DPTS.MODEL_CONFIG_RAWID                ");
                sb.Append("                            AND DPTS.PM_CALC_COMPLETE_YN = 'Y'                                   ");
                sb.Append("                            AND DPTS.PM_CALC_START_DTTS IS NOT NULL                              ");
                sb.Append("                            AND DPTS.PM_CALC_END_DTTS IS NOT NULL                                ");
                sb.Append("          WHERE 1 = 1                                                                            ");
                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("            AND MPMS.MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID)                                  ");
                    llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                }

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    sb.Append("            AND MPMS.MODEL_CONFIG_RAWID IN (SELECT RAWID                                         ");
                    sb.Append("                                              FROM MODEL_CONFIG_MST_SPC                          ");
                    //sb.Append("                                             WHERE MODEL_RAWID = :vMODEL_RAWID))                 ");
                    //llstCondition.Add("vMODEL_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_RAWID]));

                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) ))", sCodeList));
                }
                sb.Append("  WHERE RNK = 1                                                                                  ");
                sb.Append(" GROUP BY MODEL_CONFIG_RAWID, PM_CALC_YN, RAW_SAMPLE_COUNT, MEAN_SAMPLE_COUNT                    ");

                dsTemp = this.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn.TableName = TABLE.MODEL_PMRECALC_MST_SPC;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            return dtReturn;
        }

    }
}
