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
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Diagnostics;

namespace BISTel.eSPC.Custom.Data.Server.Modeling
{
    public class MultiSPCModelDataCall : DataBase
    {
        public MultiSPCModelDataCall()
            : base("ESPC_CUSTOM")
        {
        }

        public MultiSPCModelDataCall(string dbName)
            : base("ESPC_CUSTOM")
        {
        }

        CommonUtility _ComUtil = new CommonUtility();
        CommonData _commondata = new CommonData();

        public DataSet GetCodeData(string sCategory)
        {
            DataSet ds = new DataSet();
            try
            {
                LinkedList llstData = new LinkedList();

                string sSQL = @"  SELECT RAWID
                     , CATEGORY
                     , CODE
                     , NAME
                     , USE_YN
                     , DESCRIPTION
                     , DEFAULT_COL
                  FROM CODE_MST_PP
                 WHERE CATEGORY = :vCATEGORY AND USE_YN = 'Y' ORDER BY CODE_ORDER ";

                llstData.Add("vCATEGORY", sCategory);
                ds = base.Query(sSQL, llstData);

                if (DSUtil.GetResultSucceed(ds) == 0)
                    ds = new DataSet();
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            return ds;
        }

        public DataSet GetVirtualGroupList(string lineRawid, string areaRawids,string sEqpModel)
        {
            StringBuilder sb = new StringBuilder();
            DataSet ds = null;

            try
            {
                LinkedList whereFieldData = new LinkedList();
                //#00. MODEL_MST_SPC
                sb.Append(" with Model_Info as (                                                                                         ");
                sb.Append(" 	SELECT DISTINCT                                                                                          ");
                sb.Append("   MMS.RAWID                                                                                                  ");
                sb.Append("   ,MMS.SPC_MODEL_NAME                                                                                        ");
                sb.Append("   ,MMS.LOCATION_RAWID                                                                                        ");
                sb.Append("   ,MMS.AREA_RAWID                                                                                            ");
                sb.Append("   ,MMS.DESCRIPTION                                                                                           ");
                sb.Append("   ,MMS.EQP_MODEL                                                                                             ");
                sb.Append("   ,MMS.GROUP_RAWID                                                                                           ");
                sb.Append("   ,MCMS.CHART_MODE_CD                                                                                        ");
                sb.Append("   ,MCMS.CHART_MODE                                                                                           ");
                sb.Append("   ,MODEL_CONFIG_RAWID                                                                                        ");
                sb.Append(" FROM                                                                                                         ");
                sb.Append("   MODEL_MST_SPC MMS                                                                                          ");
                sb.Append("   ,(                                                                                                         ");
                sb.Append("   SELECT                                                                                                     ");
                sb.Append("     MODEL_RAWID                                                                                              ");
                sb.Append("     ,COALESCE(CHART_MODE_CD, 'NOT DEFINED') AS CHART_MODE_CD                                                 ");
                sb.Append("     ,COALESCE(NAME, 'NOT DEFINED') AS CHART_MODE                                                             ");
                sb.Append("     ,PARAM_TYPE_CD                                                                                           ");
                sb.Append("     ,A.RAWID AS MODEL_CONFIG_RAWID                                                                           ");
                sb.Append("   FROM                                                                                                       ");
                sb.Append("     MODEL_CONFIG_MST_SPC A                                                                                   ");
                sb.Append("   LEFT OUTER JOIN                                                                                            ");
                sb.Append("     CODE_MST_PP B                                                                                            ");
                sb.Append("   ON                                                                                                         ");
                sb.Append("     B.CODE = A.CHART_MODE_CD                                                                                 ");
                sb.Append("     AND B.CATEGORY = 'SPC_CHART_MODE'                                                                        ");
                sb.Append("   WHERE                                                                                                      ");
                sb.Append("     A.MAIN_YN = 'Y') MCMS                                                                                    ");
                sb.Append(" WHERE                                                                                                        ");
                sb.Append("   MMS.RAWID = MCMS.MODEL_RAWID                                                                               ");
                sb.Append("    AND MMS.LOCATION_RAWID = :vLINE_RAWID                          ");

                whereFieldData.Add("vLINE_RAWID", lineRawid);
                if (!string.IsNullOrEmpty(areaRawids))
                {
                    sb.AppendFormat(" AND MMS.AREA_RAWID In ({0}) ", areaRawids);
                }

                if (!string.IsNullOrEmpty(sEqpModel))
                {
                    sb.AppendFormat(" AND MMS.EQP_MODEL IN ('{0}') ", sEqpModel);
                }

                sb.Append("   AND MCMS.PARAM_TYPE_CD NOT IN ( 'MET' )                                                                    ");
                sb.Append(" )                                                                                                            ");
                sb.Append(" select listagg(CONTEXT_KEY,',') WITHIN GROUP (order by context.CONTEXT_KEY) as Group_name,Model_Info.RAWID,  ");
                sb.Append(" Model_Info.MODEL_CONFIG_RAWID from MODEL_CONTEXT_MST_SPC context join Model_Info                             ");
                sb.Append(" on context.model_config_rawid=Model_Info.MODEL_CONFIG_RAWID                                                  ");
                sb.Append(" group by Model_Info.RAWID,Model_Info.MODEL_CONFIG_RAWID                                                      ");
                sb.Append(" order by Group_name                                                                                          ");

                ds = base.Query(sb.ToString(), whereFieldData);
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            return ds;
        }

        public DataSet GetRuleNoList()
        {
            StringBuilder sb = new StringBuilder();
            DataSet ds = null;

            try
            {
                LinkedList whereFieldData = new LinkedList();
                sb.Append(" SELECT                                                    ");
                sb.Append(" 	A.RAWID                                               ");
                sb.Append(" 	,A.SPC_RULE_NO || '. ' || A.DESCRIPTION AS SPC_RULE   ");
                sb.Append(" 	,A.SPC_RULE_NO                                        ");
                sb.Append(" 	,A.DESCRIPTION                                        ");
                sb.Append(" FROM                                                      ");
                sb.Append(" 	RULE_MST_SPC A                                        ");
                sb.Append(" ORDER BY                                                  ");
                sb.Append(" 	A.SPC_RULE_NO                                         ");
                ds = base.Query(sb.ToString(), whereFieldData);
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            return ds;
        }

        public DataSet GetRuleInfo()
        {
            StringBuilder sb = new StringBuilder();
            DataSet ds = null;

            try
            {
                LinkedList whereFieldData = new LinkedList();
                sb.Append(" SELECT                       ");
                sb.Append(" 	B.RAWID                  ");
                sb.Append(" 	,B.RULE_RAWID            ");
                sb.Append(" 	,B.RULE_OPTION_NO        ");
                sb.Append(" 	,B.OPTION_NAME           ");
                sb.Append(" 	,B.DESCRIPTION           ");
                sb.Append(" 	,A.SPC_RULE_NO           ");
                sb.Append(" 	,'' AS RULE_OPTION_VALUE ");
                sb.Append(" FROM                         ");
                sb.Append(" 	RULE_MST_SPC A           ");
                sb.Append(" INNER JOIN                   ");
                sb.Append(" 	RULE_OPT_MST_SPC B       ");
                sb.Append(" ON                           ");
                sb.Append(" 	B.RULE_RAWID = A.RAWID   ");
                ds = base.Query(sb.ToString(), whereFieldData);
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            return ds;
        }

        public DataTable GetModelMstSpc_Multi(ArrayList alCodeList)
        {
            StringBuilder sb = new StringBuilder();
            //LinkedList llstParam = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                //llstParam.SetSerialData(param);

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

                if (alCodeList != null)
                {
                    //var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = MakeVariablesListStr(alCodeList);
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

        public DataTable GetModelConfigMstSpc_Multi(ArrayList alCodeList)
        {
            StringBuilder sb = new StringBuilder();
            //LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataTable dtReturn = new DataTable();

            try
            {
                //llstParam.SetSerialData(param);

                sb.Remove(0, sb.Length);
                sb.Append("");
                sb.Append("SELECT   MCMS.RAWID ,");
                sb.Append("         MCMS.MODEL_RAWID ,");
                sb.Append("         MCMS.MAIN_YN ,");
                sb.Append("         MCMS.INTERLOCK_YN ,");
                sb.Append("         MCMS.ACTIVATION_YN ,");
                sb.Append("         MCMS.PARAM_ALIAS ,");
                sb.Append("         MCMS.CHART_DESCRIPTION ,");
                sb.Append("         TRUNC(MCMS.UPPER_SPEC, 16) AS UPPER_SPEC,");
                sb.Append("         TRUNC(MCMS.LOWER_SPEC, 16) AS LOWER_SPEC,");
                sb.Append("         TRUNC(MCMS.TARGET, 16) AS TARGET,");
                sb.Append("         TRUNC(MCMS.UPPER_CONTROL, 16) AS UPPER_CONTROL,");
                sb.Append("         TRUNC(MCMS.LOWER_CONTROL, 16) AS LOWER_CONTROL,");
                sb.Append("         TRUNC(MCMS.CENTER_LINE , 16) AS CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.RAW_UCL, 16) AS RAW_UCL,");
                sb.Append("         TRUNC(MCMS.RAW_LCL, 16) AS RAW_LCL,");
                sb.Append("         TRUNC(MCMS.RAW_CENTER_LINE, 16) AS RAW_CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.STD_UCL, 16) AS STD_UCL,");
                sb.Append("         TRUNC(MCMS.STD_LCL, 16) AS STD_LCL,");
                sb.Append("         TRUNC(MCMS.STD_CENTER_LINE, 16) AS STD_CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.RANGE_UCL, 16) AS RANGE_UCL,");
                sb.Append("         TRUNC(MCMS.RANGE_LCL, 16) AS RANGE_LCL,");
                sb.Append("         TRUNC(MCMS.RANGE_CENTER_LINE, 16) AS RANGE_CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.EWMA_M_UCL, 16) AS EWMA_MEAN_UCL,");
                sb.Append("         TRUNC(MCMS.EWMA_M_LCL, 16) AS EWMA_MEAN_LCL,");
                sb.Append("         TRUNC(MCMS.EWMA_M_CENTER_LINE, 16) AS EWMA_MEAN_CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.EWMA_R_UCL, 16) AS EWMA_RANGE_UCL,");
                sb.Append("         TRUNC(MCMS.EWMA_R_LCL, 16) AS EWMA_RANGE_LCL,");
                sb.Append("         TRUNC(MCMS.EWMA_R_CENTER_LINE, 16) AS EWMA_RANGE_CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.EWMA_S_UCL, 16) AS EWMA_STD_UCL,");
                sb.Append("         TRUNC(MCMS.EWMA_S_LCL, 16) AS EWMA_STD_LCL,");
                sb.Append("         TRUNC(MCMS.EWMA_S_CENTER_LINE, 16) AS EWMA_STD_CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.MA_UCL, 16) AS MA_UCL,");
                sb.Append("         TRUNC(MCMS.MA_LCL, 16) AS MA_LCL,");
                sb.Append("         TRUNC(MCMS.MA_CENTER_LINE, 16) AS MA_CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.MR_UCL, 16) AS MR_UCL,");
                sb.Append("         TRUNC(MCMS.MR_LCL, 16) AS MR_LCL,");
                sb.Append("         TRUNC(MCMS.MR_CENTER_LINE, 16) AS MR_CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.MS_UCL, 16) AS MS_UCL,");
                sb.Append("         TRUNC(MCMS.MS_LCL, 16) AS MS_LCL,");
                sb.Append("         TRUNC(MCMS.MS_CENTER_LINE, 16) AS MS_CENTER_LINE,");
                sb.Append("         TRUNC(MCMS.UPPER_TECHNICAL_LIMIT, 16) AS UPPER_TECHNICAL_LIMIT,");
                sb.Append("         TRUNC(MCMS.LOWER_TECHNICAL_LIMIT, 16) AS LOWER_TECHNICAL_LIMIT,");
                sb.Append("         MCMS.SAVE_COMMENT");
                sb.Append(" FROM  MODEL_CONFIG_MST_SPC MCMS");
                sb.Append("     WHERE  1 = 1");

                //if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                if (alCodeList != null)
                {
                    //var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = MakeVariablesListStr(alCodeList);
                    sb.Append(string.Format(" AND MCMS.MODEL_RAWID IN ({0}) ", sCodeList));
                }


                sb.Append(" ORDER BY MCMS.MODEL_RAWID ,MCMS.MAIN_YN DESC, MCMS.RAWID ");

                DataSet dsTemp = this.Query(sb.ToString(), llstCondition);
                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    //dtReturn = dsTemp.Tables[0].Copy();
                    dtReturn = dsTemp.Tables[0];
                    dtReturn.TableName = TABLE.MODEL_CONFIG_MST_SPC;
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                throw ex;
            }

            return dtReturn;
        }

        public DataTable GetModelConfigOptMstSpc_Multi(ArrayList param)
        {
            StringBuilder sb = new StringBuilder();
            DataSet dsTemp = null;
            //LinkedList llstParam = new LinkedList();
            DataTable dtReturn = new DataTable();

            try
            {
                //llstParam.SetSerialData(param);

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
                //if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                if (param != null)
                {

                    sb.Append("    AND A.MODEL_CONFIG_RAWID IN (SELECT RAWID                        ");
                    sb.Append("                                   FROM MODEL_CONFIG_MST_SPC         ");

                    //var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    //string sCodeList = MakeVariablesListStr(alCodeList);
                    string sCodeList = MakeVariablesListStr(param);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) )", sCodeList));
                }

                dsTemp = this.Query(sb.ToString());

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

        public DataTable GetModelContextMstSpc_Multi(ArrayList param)
        {
            StringBuilder sb = new StringBuilder();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();
            //LinkedList llstParam = new LinkedList();

            try
            {
                //llstParam.SetSerialData(param);

                sb.Remove(0, sb.Length);

                sb.Append(" SELECT MCMS.RAWID                                                      ");
                sb.Append("      , MCMS.MODEL_CONFIG_RAWID                                         ");
                sb.Append("      , MCMS.CONTEXT_KEY                                                ");
                sb.Append("      , MCMS.CONTEXT_VALUE                                              ");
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
                //if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                if (param != null)
                {
                    sb.Append("    AND MCMS.MODEL_CONFIG_RAWID IN (SELECT RAWID                        ");
                    sb.Append("                                      FROM MODEL_CONFIG_MST_SPC         ");
                    //var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    //string sCodeList = MakeVariablesListStr(alCodeList);
                    string sCodeList = MakeVariablesListStr(param);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) )", sCodeList));
                }

                sb.Append(" ORDER BY MCMS.KEY_ORDER ASC                                            ");

                dsTemp = this.Query(sb.ToString());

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

        public DataTable GetModelRuleMstSpc_Multi(ArrayList param)
        {
            StringBuilder sb = new StringBuilder();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();
            LinkedList llstParam = new LinkedList();

            try
            {
                //llstParam.SetSerialData(param);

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
                //if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                if (param != null)
                {
                    sb.Append("    AND A.MODEL_CONFIG_RAWID IN (SELECT RAWID                                             ");
                    sb.Append("                                   FROM " + TABLE.MODEL_CONFIG_MST_SPC + "                ");

                    //var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    //string sCodeList = MakeVariablesListStr(alCodeList);
                    string sCodeList = MakeVariablesListStr(param);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) )", sCodeList));
                }

                sb.Append(" ORDER BY A.SPC_RULE_NO ASC                                                               ");

                dsTemp = this.Query(sb.ToString());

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

        

        public DataTable GetModelRuleOptMstSpc_Multi(ArrayList param)
        {
            StringBuilder sb = new StringBuilder();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();
            //LinkedList llstParam = new LinkedList();

            try
            {
                //llstParam.SetSerialData(param);

                sb.Remove(0, sb.Length);

                sb.Append(" SELECT A.RAWID                                                                             ");
                sb.Append("      , A.MODEL_RULE_RAWID                                                                  ");
                sb.Append("      , A.RULE_OPTION_NO                                                                    ");
                sb.Append("      , A.CREATE_DTTS                                                                       ");
                sb.Append("      , A.CREATE_BY                                                                         ");
                sb.Append("      , A.LAST_UPDATE_DTTS                                                                  ");
                sb.Append("      , A.LAST_UPDATE_BY                                                                    ");

                sb.Append("      , A.RULE_OPTION_VALUE                                                                 ");

                sb.Append("      , A.VERSION                                                                           ");
                sb.Append("      , A.SPC_RULE_NO                                                                       ");
                sb.Append("      , B.OPTION_NAME                                                                       ");
                sb.Append("      , B.DESCRIPTION  , A.MODEL_CONFIG_RAWID                                                                     ");
                sb.Append("   FROM (SELECT MRO.RAWID                                                                   ");
                sb.Append("              , MRO.MODEL_RULE_RAWID                                                        ");
                sb.Append("              , MRO.RULE_OPTION_NO                                                          ");
                sb.Append("              , MRO.CREATE_DTTS                                                             ");
                sb.Append("              , MRO.CREATE_BY                                                               ");
                sb.Append("              , MRO.LAST_UPDATE_DTTS                                                        ");
                sb.Append("              , MRO.LAST_UPDATE_BY                                                          ");
                sb.Append("              , MRO.RULE_OPTION_VALUE                                                       ");
                sb.Append("              , MRO.VERSION                                                                 ");
                sb.Append("              , MRM.SPC_RULE_NO  , MRM.MODEL_CONFIG_RAWID                                                           ");
                sb.Append("           FROM " + TABLE.MODEL_RULE_OPT_MST_SPC + " MRO                                                  ");
                sb.Append("                RIGHT OUTER JOIN (SELECT MRM.RAWID                                          ");
                sb.Append("                                       , MRM.SPC_RULE_NO , MRM.MODEL_CONFIG_RAWID                                    ");
                sb.Append("                                    FROM " + TABLE.MODEL_RULE_MST_SPC + " MRM                             ");
                sb.Append("                                         JOIN " + TABLE.MODEL_CONFIG_MST_SPC + " MCM                      ");
                sb.Append("                                           ON MRM.MODEL_CONFIG_RAWID = MCM.RAWID            ");
                //if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                if (param != null)
                {
                    //var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    //string sCodeList = MakeVariablesListStr(alCodeList);
                    string sCodeList = MakeVariablesListStr(param);
                    sb.Append(string.Format(" AND MCM.MODEL_RAWID IN ({0}) ", sCodeList));
                }
                sb.Append("                                    WHERE 1 = 1                                             ");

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


                dsTemp = this.Query(sb.ToString());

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

        public DataTable GetModelSuspensionMstSpc_Multi(ArrayList param)
        {
            StringBuilder sb = new StringBuilder();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();
            //LinkedList llstParam = new LinkedList();

            try
            {
                //llstParam.SetSerialData(param);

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
                //if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                if (param != null)
                {
                    sb.Append("    AND MODEL_CONFIG_RAWID IN (SELECT RAWID                              ");
                    sb.Append("                                 FROM " + TABLE.MODEL_CONFIG_MST_SPC + " ");

                    //var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    //string sCodeList = MakeVariablesListStr(alCodeList);
                    string sCodeList = MakeVariablesListStr(param);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) )", sCodeList));
                }


                dsTemp = this.Query(sb.ToString());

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

        public DataTable GetConfigPmRecalcMstSpc_Multi(ArrayList param)
        {
            StringBuilder sb = new StringBuilder();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();
            //LinkedList llstParam = new LinkedList();

            try
            {
                //llstParam.SetSerialData(param);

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

                //if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                if (param != null)
                {
                    sb.Append("            AND MPMS.MODEL_CONFIG_RAWID IN (SELECT RAWID                                         ");
                    sb.Append("                                              FROM MODEL_CONFIG_MST_SPC                          ");
                    //var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    //string sCodeList = MakeVariablesListStr(alCodeList);
                    string sCodeList = MakeVariablesListStr(param);
                    sb.Append(string.Format(" WHERE MODEL_RAWID IN ({0}) ))", sCodeList));
                }
                sb.Append("  WHERE RNK = 1                                                                                  ");
                sb.Append(" GROUP BY MODEL_CONFIG_RAWID, PM_CALC_YN, RAW_SAMPLE_COUNT, MEAN_SAMPLE_COUNT                    ");

                dsTemp = this.Query(sb.ToString());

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

        public bool SaveInterlockYN(byte[] param, bool isATT)
        {
            bool bReturn = true;
            ArrayList arrRawID = new ArrayList();
            ArrayList arrInterlock = new ArrayList();
            ArrayList arrActivation = new ArrayList();
            ArrayList arrAlarmSuspension = new ArrayList(); //sus
            string sWhereQuery = "WHERE RAWID = :RAWID";
            string sWhereQuery2 = "WHERE MODEL_CONFIG_RAWID = :RAWID";
            LinkedList llstFieldData = new LinkedList();
            LinkedList llstFieldData2 = new LinkedList();
            LinkedList llstWhereData = new LinkedList();
            string sUserID = "";
            string sComment = string.Empty;
            string sChangedItems = string.Empty;

            //ATT에 따른 처리 by KBLEE, Start
            string modelConfigMstTblName = string.Empty;
            string modelSuspensionMstTblName = string.Empty;

            if (isATT)
            {
                modelConfigMstTblName = TABLE.MODEL_CONFIG_ATT_MST_SPC;
            }
            else
            {
                modelConfigMstTblName = TABLE.MODEL_CONFIG_MST_SPC;
                modelSuspensionMstTblName = TABLE.MODEL_SUSPENSION_MST_SPC; //sus
            }
            //ATT에 따른 처리 by KBLEE, End

            base.BeginTrans();

            try
            {
                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);
                sUserID = llstParam[Definition.CONDITION_KEY_USER_ID].ToString();

                if (llstParam.Contains(Definition.DynamicCondition_Condition_key.RAWID))
                {
                    arrRawID = (ArrayList)llstParam[Definition.DynamicCondition_Condition_key.RAWID];
                }

                if (llstParam.Contains(Definition.DynamicCondition_Condition_key.INTERLOCK_YN))
                {
                    arrInterlock = (ArrayList)llstParam[Definition.DynamicCondition_Condition_key.INTERLOCK_YN];
                }

                if (llstParam.Contains(Definition.DynamicCondition_Condition_key.ACTIVATION_YN))
                {
                    arrActivation = (ArrayList)llstParam[Definition.DynamicCondition_Condition_key.ACTIVATION_YN];
                }
                //sus
                if (llstParam.Contains(Definition.DynamicCondition_Condition_key.ALARM_SUSPENSION_YN))
                {
                    arrAlarmSuspension = (ArrayList)llstParam[Definition.DynamicCondition_Condition_key.ALARM_SUSPENSION_YN];
                }

                if (llstParam.Contains(COLUMN.SAVE_COMMENT))
                {
                    sComment = llstParam[COLUMN.SAVE_COMMENT].ToString();
                }

                if (llstParam.Contains(COLUMN.CHANGED_ITEMS))
                {
                    sChangedItems = llstParam[COLUMN.CHANGED_ITEMS].ToString();
                }

                for (int i = 0; i < arrRawID.Count; i++)
                {
                    llstFieldData.Clear();

                    if (Convert.ToBoolean(arrInterlock[i].ToString()))
                    {
                        llstFieldData.Add(Definition.DynamicCondition_Condition_key.INTERLOCK_YN, Definition.VARIABLE_Y);
                    }
                    else
                    {
                        llstFieldData.Add(Definition.DynamicCondition_Condition_key.INTERLOCK_YN, Definition.VARIABLE_N);
                    }

                    if (Convert.ToBoolean(arrActivation[i].ToString()))
                    {
                        llstFieldData.Add(Definition.DynamicCondition_Condition_key.ACTIVATION_YN, Definition.VARIABLE_Y);
                    }
                    else
                    {
                        llstFieldData.Add(Definition.DynamicCondition_Condition_key.ACTIVATION_YN, Definition.VARIABLE_N);
                    }


                    llstFieldData2.Clear();

                    //sus
                    if (arrAlarmSuspension.Count > 0)
                    {
                        if (Convert.ToBoolean(arrAlarmSuspension[i].ToString()))
                        {
                            llstFieldData2.Add(Definition.DynamicCondition_Condition_key.ALARM_SUSPENSION_ACTIVATION, Definition.VARIABLE_Y);
                        }
                        else
                        {
                            llstFieldData2.Add(Definition.DynamicCondition_Condition_key.ALARM_SUSPENSION_ACTIVATION, Definition.VARIABLE_N);
                        }
                    }

                    if (!isATT)
                    {
                        //spc-977
                        llstFieldData.Add(COLUMN.SAVE_COMMENT, sComment);
                        llstFieldData.Add(COLUMN.CHANGED_ITEMS, sChangedItems);
                    }


                    llstFieldData.Add(COLUMN.LAST_UPDATE_BY, sUserID);
                    llstFieldData.Add(string.Format("{0}+SYSTIMESTAMP", COLUMN.LAST_UPDATE_DTTS), "");

                    llstFieldData2.Add(COLUMN.LAST_UPDATE_BY, sUserID);
                    llstFieldData2.Add(string.Format("{0}+SYSTIMESTAMP", COLUMN.LAST_UPDATE_DTTS), "");

                    llstWhereData.Clear();
                    llstWhereData.Add(Definition.DynamicCondition_Condition_key.RAWID, arrRawID[i].ToString());

                    base.Update(modelConfigMstTblName, llstFieldData, sWhereQuery, llstWhereData);
                    base.Update(modelSuspensionMstTblName, llstFieldData2, sWhereQuery2, llstWhereData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        bReturn = false;
                    }
                }
            }
            catch (Exception ex)
            {
                base.RollBack();
                bReturn = false;
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            base.Commit();

            return bReturn;
        }

        //public bool SaveSPCModelSpecData(byte[] param)
        public bool SaveSPCModelSpecData(DataTable saveDt, DataTable dtRule, DataTable dtRuleOpt, string comment, string changeItems, string userId)
        {
            bool bReturn = true;

            ArrayList arrTempSpecRawID = new ArrayList();

            //string userId = "";
            //string comment = "";
            //string changeItems = "";

            base.BeginTrans();

            try
            {

                //LinkedList llstParam = new LinkedList();
                //llstParam.SetSerialData(param);


                //DataTable saveDt = (DataTable)llstParam[TABLE.DATA_SAVE_UPDATE];
                //DataTable dtRule = (DataTable)llstParam[TABLE.MODEL_RULE_MST_SPC];
                //DataTable dtRuleOpt = (DataTable)llstParam[TABLE.MODEL_RULE_OPT_MST_SPC];
                //userId = llstParam[Definition.CONDITION_KEY_USER_ID].ToString();
                //comment = llstParam[COLUMN.SAVE_COMMENT].ToString();
                //changeItems = llstParam[COLUMN.CHANGED_ITEMS].ToString();

                //DataTable saveDt, DataTable dtRule, DataTable dtRuleOpt,string comment,string changeItems,string userId
                for (int i = 0; i < saveDt.Rows.Count; i++)
                {
                    arrTempSpecRawID.Add(saveDt.Rows[i][COLUMN.RAWID].ToString());
                    LinkedList llstFieldData = new LinkedList();
                    llstFieldData.Add(COLUMN.RAWID, saveDt.Rows[i][COLUMN.RAWID].ToString());
                    llstFieldData.Add(COLUMN.MAIN_YN, saveDt.Rows[i][COLUMN.MAIN_YN].ToString());
                    llstFieldData.Add(COLUMN.CHART_DESCRIPTION, saveDt.Rows[i][COLUMN.CHART_DESCRIPTION].ToString());
                    llstFieldData.Add(COLUMN.UPPER_SPEC, saveDt.Rows[i][COLUMN.UPPER_SPEC].ToString());
                    llstFieldData.Add(COLUMN.LOWER_SPEC, saveDt.Rows[i][COLUMN.LOWER_SPEC].ToString());
                    llstFieldData.Add(COLUMN.UPPER_CONTROL, saveDt.Rows[i][COLUMN.UPPER_CONTROL].ToString());
                    llstFieldData.Add(COLUMN.LOWER_CONTROL, saveDt.Rows[i][COLUMN.LOWER_CONTROL].ToString());
                    llstFieldData.Add(COLUMN.RAW_UCL, saveDt.Rows[i][COLUMN.RAW_UCL].ToString());
                    llstFieldData.Add(COLUMN.RAW_LCL, saveDt.Rows[i][COLUMN.RAW_LCL].ToString());
                    llstFieldData.Add(COLUMN.STD_UCL, saveDt.Rows[i][COLUMN.STD_UCL].ToString());
                    llstFieldData.Add(COLUMN.STD_LCL, saveDt.Rows[i][COLUMN.STD_LCL].ToString());
                    llstFieldData.Add(COLUMN.RANGE_UCL, saveDt.Rows[i][COLUMN.RANGE_UCL].ToString());
                    llstFieldData.Add(COLUMN.RANGE_LCL, saveDt.Rows[i][COLUMN.RANGE_LCL].ToString());
                    llstFieldData.Add(COLUMN.EWMA_M_UCL, saveDt.Rows[i][COLUMN.EWMA_MEAN_UCL].ToString());
                    llstFieldData.Add(COLUMN.EWMA_M_LCL, saveDt.Rows[i][COLUMN.EWMA_MEAN_LCL].ToString());
                    llstFieldData.Add(COLUMN.EWMA_R_UCL, saveDt.Rows[i][COLUMN.EWMA_RANGE_UCL].ToString());
                    llstFieldData.Add(COLUMN.EWMA_R_LCL, saveDt.Rows[i][COLUMN.EWMA_RANGE_LCL].ToString());
                    llstFieldData.Add(COLUMN.EWMA_S_UCL, saveDt.Rows[i][COLUMN.EWMA_STD_UCL].ToString());
                    llstFieldData.Add(COLUMN.EWMA_S_LCL, saveDt.Rows[i][COLUMN.EWMA_STD_LCL].ToString());
                    llstFieldData.Add(COLUMN.MA_UCL, saveDt.Rows[i][COLUMN.MA_UCL].ToString());
                    llstFieldData.Add(COLUMN.MA_LCL, saveDt.Rows[i][COLUMN.MA_LCL].ToString());
                    llstFieldData.Add(COLUMN.MS_UCL, saveDt.Rows[i][COLUMN.MS_UCL].ToString());
                    llstFieldData.Add(COLUMN.MS_LCL, saveDt.Rows[i][COLUMN.MS_LCL].ToString());
                    llstFieldData.Add(COLUMN.MR_UCL, saveDt.Rows[i][COLUMN.MR_UCL].ToString());
                    llstFieldData.Add(COLUMN.MR_LCL, saveDt.Rows[i][COLUMN.MR_LCL].ToString());
                    llstFieldData.Add(COLUMN.UPPER_TECHNICAL_LIMIT, saveDt.Rows[i][COLUMN.UPPER_TECHNICAL_LIMIT].ToString());
                    llstFieldData.Add(COLUMN.LOWER_TECHNICAL_LIMIT, saveDt.Rows[i][COLUMN.LOWER_TECHNICAL_LIMIT].ToString());
                    llstFieldData.Add(COLUMN.TARGET, saveDt.Rows[i][COLUMN.TARGET].ToString());
                    llstFieldData.Add(COLUMN.CENTER_LINE, saveDt.Rows[i][COLUMN.CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.RAW_CENTER_LINE, saveDt.Rows[i][COLUMN.RAW_CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.STD_CENTER_LINE, saveDt.Rows[i][COLUMN.STD_CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.RANGE_CENTER_LINE, saveDt.Rows[i][COLUMN.RANGE_CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.EWMA_M_CENTER_LINE, saveDt.Rows[i][COLUMN.EWMA_MEAN_CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.EWMA_R_CENTER_LINE, saveDt.Rows[i][COLUMN.EWMA_RANGE_CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.EWMA_S_CENTER_LINE, saveDt.Rows[i][COLUMN.EWMA_STD_CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.MA_CENTER_LINE, saveDt.Rows[i][COLUMN.MA_CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.MS_CENTER_LINE, saveDt.Rows[i][COLUMN.MS_CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.MR_CENTER_LINE, saveDt.Rows[i][COLUMN.MR_CENTER_LINE].ToString());
                    llstFieldData.Add(COLUMN.STD, saveDt.Rows[i][COLUMN.STD].ToString());
                    llstFieldData.Add(COLUMN.ZONE_A_UCL, saveDt.Rows[i][COLUMN.ZONE_A_UCL].ToString());
                    llstFieldData.Add(COLUMN.ZONE_A_LCL, saveDt.Rows[i][COLUMN.ZONE_A_LCL].ToString());
                    llstFieldData.Add(COLUMN.ZONE_B_UCL, saveDt.Rows[i][COLUMN.ZONE_B_UCL].ToString());
                    llstFieldData.Add(COLUMN.ZONE_B_LCL, saveDt.Rows[i][COLUMN.ZONE_B_LCL].ToString());
                    llstFieldData.Add(COLUMN.ZONE_C_UCL, saveDt.Rows[i][COLUMN.ZONE_C_UCL].ToString());
                    llstFieldData.Add(COLUMN.ZONE_C_LCL, saveDt.Rows[i][COLUMN.ZONE_C_LCL].ToString());

                    if (saveDt.Columns.Contains(COLUMN.ALARM_SUSPENSION))
                    {
                        if (Convert.ToBoolean(saveDt.Rows[i][COLUMN.ALARM_SUSPENSION].ToString()))
                        {
                            llstFieldData.Add(COLUMN.ALARM_SUSPENSION, Definition.VARIABLE_Y);
                        }
                        else
                        {
                            llstFieldData.Add(COLUMN.ALARM_SUSPENSION, Definition.VARIABLE_N);
                        }
                    }


                    if (Convert.ToBoolean(saveDt.Rows[i][COLUMN.INTERLOCK_YN].ToString()))
                    {
                        llstFieldData.Add(Definition.DynamicCondition_Condition_key.INTERLOCK_YN, Definition.VARIABLE_Y);
                    }
                    else
                    {
                        llstFieldData.Add(Definition.DynamicCondition_Condition_key.INTERLOCK_YN, Definition.VARIABLE_N);
                    }

                    if (Convert.ToBoolean(saveDt.Rows[i][COLUMN.ACTIVATION_YN].ToString()))
                    {
                        llstFieldData.Add(Definition.DynamicCondition_Condition_key.ACTIVATION_YN, Definition.VARIABLE_Y);
                    }
                    else
                    {
                        llstFieldData.Add(Definition.DynamicCondition_Condition_key.ACTIVATION_YN, Definition.VARIABLE_N);
                    }

                    base.Insert("MODEL_CONFIG_MST_SPC_TEMP", llstFieldData);
                    if (base.ErrorMessage.Length > 0)
                    {
                        bReturn = false;
                        return false;
                    }
                }

                //Update  MODEL_CONFIG_MST_SPC
                StringBuilder sqlBuilder = new StringBuilder();
                sqlBuilder.Append(" MERGE INTO MODEL_CONFIG_MST_SPC X                                                                               ");
                sqlBuilder.Append(" USING (select * from MODEL_CONFIG_MST_SPC_TEMP) Y                                                               ");
                sqlBuilder.Append(" ON (X.RAWID = Y.RAWID)                                                                                          ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                                                                               ");
                sqlBuilder.Append("   UPDATE SET X.MAIN_YN = Y.MAIN_YN ,X.CHART_DESCRIPTION = Y.CHART_DESCRIPTION ,                                 ");
                sqlBuilder.Append("   X.UPPER_SPEC = Y.UPPER_SPEC,X.LOWER_SPEC = Y.LOWER_SPEC ,X.UPPER_CONTROL = Y.UPPER_CONTROL,                   ");
                sqlBuilder.Append("   X.LOWER_CONTROL = Y.LOWER_CONTROL,X.RAW_UCL = Y.RAW_UCL,X.RAW_LCL = Y.RAW_LCL,                                ");
                sqlBuilder.Append("   X.STD_UCL = Y.STD_UCL,X.STD_LCL = Y.STD_LCL,X.RANGE_UCL = Y.RANGE_UCL,                                        ");
                sqlBuilder.Append("   X.RANGE_LCL = Y.RANGE_LCL,X.EWMA_M_UCL = Y.EWMA_M_UCL,X.EWMA_M_LCL = Y.EWMA_M_LCL,                            ");
                sqlBuilder.Append("   X.EWMA_R_UCL = Y.EWMA_R_UCL,X.EWMA_R_LCL = Y.EWMA_R_LCL,X.EWMA_S_UCL = Y.EWMA_S_UCL,                          ");
                sqlBuilder.Append("   X.EWMA_S_LCL = Y.EWMA_S_LCL,X.MA_UCL = Y.MA_UCL,X.MA_LCL = Y.MA_LCL,X.MS_UCL = Y.MS_UCL,                      ");
                sqlBuilder.Append("   X.MS_LCL = Y.MS_LCL,X.MR_UCL = Y.MR_UCL,X.MR_LCL = Y.MR_LCL,X.UPPER_TECHNICAL_LIMIT = Y.UPPER_TECHNICAL_LIMIT,");
                sqlBuilder.Append("   X.LOWER_TECHNICAL_LIMIT = Y.LOWER_TECHNICAL_LIMIT,X.TARGET = Y.TARGET,X.CENTER_LINE = Y.CENTER_LINE,          ");
                sqlBuilder.Append("   X.RAW_CENTER_LINE = Y.RAW_CENTER_LINE,X.STD_CENTER_LINE = Y.STD_CENTER_LINE,                                  ");
                sqlBuilder.Append("   X.RANGE_CENTER_LINE = Y.RANGE_CENTER_LINE,X.EWMA_M_CENTER_LINE = Y.EWMA_M_CENTER_LINE,                        ");
                sqlBuilder.Append("   X.EWMA_R_CENTER_LINE = Y.EWMA_R_CENTER_LINE,X.EWMA_S_CENTER_LINE = Y.EWMA_S_CENTER_LINE,                      ");
                sqlBuilder.Append("   X.MA_CENTER_LINE = Y.MA_CENTER_LINE,X.MS_CENTER_LINE = Y.MS_CENTER_LINE,X.MR_CENTER_LINE = Y.MR_CENTER_LINE,  ");
                sqlBuilder.Append("   X.STD = Y.STD,X.ZONE_A_UCL = Y.ZONE_A_UCL,X.ZONE_A_LCL = Y.ZONE_A_LCL,X.ZONE_B_UCL = Y.ZONE_B_UCL,            ");
                sqlBuilder.Append("   X.ZONE_B_LCL = Y.ZONE_B_LCL,X.ZONE_C_UCL = Y.ZONE_C_UCL,X.ZONE_C_LCL = Y.ZONE_C_LCL,X.INTERLOCK_YN = Y.INTERLOCK_YN,X.ACTIVATION_YN = Y.ACTIVATION_YN,");
                sqlBuilder.Append("   X.SAVE_COMMENT = '").Append(comment).Append("',      ");
                sqlBuilder.Append("   X.CHANGED_ITEMS = '").Append(changeItems).Append("',X.LAST_UPDATE_BY = '").Append(userId).Append("',");
                sqlBuilder.Append("   X.LAST_UPDATE_DTTS = SYSTIMESTAMP                    ");

                base.Query(sqlBuilder.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                //update MODEL_SUSPENSION_MST_SPC

                sqlBuilder.Clear();
                sqlBuilder.Append(" MERGE INTO MODEL_SUSPENSION_MST_SPC X                        ");
                sqlBuilder.Append(" USING (select * from MODEL_CONFIG_MST_SPC_TEMP) Y            ");
                sqlBuilder.Append(" ON (X.RAWID = Y.RAWID)                                       ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                            ");
                sqlBuilder.Append("   UPDATE SET X.LAST_UPDATE_BY = '").Append(userId).Append("',");
                sqlBuilder.Append("   X.LAST_UPDATE_DTTS = SYSTIMESTAMP                    ");
                //sus
                if (saveDt.Columns.Contains(COLUMN.ALARM_SUSPENSION))
                {
                    sqlBuilder.Append("   ,X.ACTIVATION_YN = Y.ALARM_SUSPENSION ");
                }

                base.Query(sqlBuilder.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                sqlBuilder.Clear();
                sqlBuilder.Append(" UPDATE MODEL_CONFIG_MST_SPC SET VERSION = NVL(VERSION, '-1') + 1 WHERE RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP) ");

                base.Query(sqlBuilder.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                LinkedList llstWhereData = new LinkedList();

                ArrayList configRawIDs = MakeVariablesList(arrTempSpecRawID);

                foreach (var configraw in configRawIDs)
                {
                    string delSql = string.Format("DELETE FROM MODEL_RULE_OPT_MST_SPC  WHERE MODEL_RULE_RAWID IN (SELECT RAWID FROM MODEL_RULE_MST_SPC WHERE MODEL_CONFIG_RAWID IN ({0}))", configraw);
                    //llstWhereData.Add(COLUMN.MODEL_CONFIG_RAWID, configRawID);

                    //sb.Append(string.Format(" AND RAWID IN ({0}) ", sCodeList));
                    base.Query(delSql);
                    if (base.ErrorMessage.Length > 0)
                    {
                        bReturn = false;
                        return false;
                    }

                    delSql = string.Format("DELETE FROM MODEL_RULE_MST_SPC B  WHERE MODEL_CONFIG_RAWID IN ({0})", configraw);

                    base.Query(delSql);
                    if (base.ErrorMessage.Length > 0)
                    {
                        bReturn = false;
                        return false;
                    }
                }

                foreach (DataRow drRule in dtRule.Rows)
                //ParallelLoopResult resultRule = Parallel.For(0, dtRule.Rows.Count, new ParallelOptions { MaxDegreeOfParallelism = 12 }, (i, stateOpt) =>
                {
                    //try
                    //{
                    //DataRow drRule = dtRule.Rows[i];
                    decimal ruleRawID = base.GetSequence(SEQUENCE.SEQ_MODEL_RULE_MST_SPC);

                    LinkedList llstFieldData = new LinkedList();
                    llstFieldData.Add(COLUMN.RAWID, ruleRawID);
                    llstFieldData.Add(COLUMN.MODEL_CONFIG_RAWID, drRule[COLUMN.MODEL_CONFIG_RAWID]);

                    llstFieldData.Add(COLUMN.SPC_RULE_NO, drRule[COLUMN.SPC_RULE_NO]);
                    llstFieldData.Add(COLUMN.OCAP_LIST, drRule[COLUMN.OCAP_LIST]);
                    llstFieldData.Add(COLUMN.ALARM_LEVEL_CD, drRule[COLUMN.ALARM_LEVEL_CD]);
                    llstFieldData.Add(COLUMN.USE_MAIN_SPEC_YN, drRule[COLUMN.USE_MAIN_SPEC_YN]);
                    llstFieldData.Add(COLUMN.RULE_ORDER, drRule[COLUMN.RULE_ORDER]);

                    llstFieldData.Add(COLUMN.CREATE_BY, userId);
                    llstFieldData.Add(string.Format("{0}+SYSTIMESTAMP", COLUMN.CREATE_DTTS), "");

                    base.Insert(TABLE.MODEL_RULE_MST_SPC, llstFieldData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        bReturn = false;
                        return false;
                    }

                    DataRow[] drRuleOpts;
                    if (drRule["RAWID"] != DBNull.Value)
                    {
                        drRuleOpts = dtRuleOpt.Select(string.Format("{0} = '{1}'", COLUMN.MODEL_RULE_RAWID, drRule["RAWID"]), COLUMN.RULE_OPTION_NO);
                    }
                    else
                    {
                        drRuleOpts = dtRuleOpt.Select(string.Format("{0} = '{1}'", "RULE_RAW_ID", drRule["RULE_RAW_ID"]), COLUMN.RULE_OPTION_NO);
                    }

                    //if (drRuleOpts == null || drRuleOpts.Length == 0) { stateOpt.Break(); return; }
                    if (drRuleOpts == null || drRuleOpts.Length == 0) continue;

                    //#06. MODEL_RULE_OPT_MST_SPC
                    foreach (DataRow drRuleOpt in drRuleOpts)
                    {
                        llstFieldData.Clear();
                        llstFieldData.Add(string.Format("{0}+{1}.NEXTVAL", COLUMN.RAWID, SEQUENCE.SEQ_MODEL_RULE_OPT_MST_SPC), "");
                        llstFieldData.Add(COLUMN.MODEL_RULE_RAWID, ruleRawID);

                        llstFieldData.Add(COLUMN.RULE_OPTION_NO, drRuleOpt[COLUMN.RULE_OPTION_NO]);

                        //if (useComma)
                        //{
                        //    string ruleOPTValue = drRuleOpt[COLUMN.RULE_OPTION_VALUE].ToString();
                        //    drRuleOpt[COLUMN.RULE_OPTION_VALUE] = ruleOPTValue.Replace(",", ";");
                        //}

                        llstFieldData.Add(COLUMN.RULE_OPTION_VALUE, drRuleOpt[COLUMN.RULE_OPTION_VALUE]);

                        llstFieldData.Add(COLUMN.CREATE_BY, userId);
                        llstFieldData.Add(string.Format("{0}+SYSTIMESTAMP", COLUMN.CREATE_DTTS), "");

                        base.Insert(TABLE.MODEL_RULE_OPT_MST_SPC, llstFieldData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            bReturn = false;
                            return false;
                        }
                    }
                    //}
                    //catch (Exception ex)
                    //{
                    //    bReturn = false;
                    //    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
                    //    stateOpt.Stop();
                    //    return;
                    //}
                    //});

                    //while (!resultRule.IsCompleted) { }
                }



                sqlBuilder.Clear();
                sqlBuilder.Append(" MERGE INTO {0} X                                                                             ");
                sqlBuilder.Append(" USING (SELECT RAWID,VERSION FROM MODEL_CONFIG_MST_SPC WHERE RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP)) Y  ");
                sqlBuilder.Append(" ON (X.MODEL_CONFIG_RAWID = Y.RAWID)                                                                               ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                                                                                 ");
                sqlBuilder.Append("   UPDATE SET X.Version = Y.Version                                                                                ");

                string updateVersionSql = sqlBuilder.ToString();
                base.Query(string.Format(updateVersionSql, "MODEL_CONFIG_OPT_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                base.Query(string.Format(updateVersionSql, "MODEL_CONTEXT_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                base.Query(string.Format(updateVersionSql, "MODEL_AUTOCALC_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                base.Query(string.Format(updateVersionSql, "MODEL_SUSPENSION_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                base.Query(string.Format(updateVersionSql, "MODEL_CHART_UDC_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", isEmptyCheck: true)))
                {
                    base.Query(string.Format(updateVersionSql, "MODEL_PMRECALC_MST_SPC"));
                    if (base.ErrorMessage.Length > 0)
                    {
                        bReturn = false;
                        return false;
                    }
                }

                base.Query(string.Format(updateVersionSql, "MODEL_RULE_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                sqlBuilder.Clear();
                sqlBuilder.Append(" MERGE INTO MODEL_RULE_OPT_MST_SPC X                                                                                           ");
                sqlBuilder.Append(" USING (select RAWID,Version from MODEL_RULE_MST_SPC where MODEL_CONFIG_RAWID in (select rawid FROM MODEL_CONFIG_MST_SPC_TEMP)) Y   ");
                sqlBuilder.Append(" ON (X.MODEL_RULE_RAWID = Y.RAWID)                                                                                             ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                                                                                             ");
                sqlBuilder.Append("   UPDATE SET X.Version = Y.Version                                                                                            ");
                base.Query(sqlBuilder.ToString());
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }
            }
            catch (Exception ex)
            {
                base.RollBack();
                bReturn = false;
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }
            finally
            {
                if (!bReturn)
                {
                    base.RollBack();
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { base.ErrorMessage });
                }
            }

            base.Commit();

            return bReturn;
        }

        public string MakeVariablesListStr(ArrayList alValues)
        {
            string text = "";
            try
            {
                LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "alValues：COUNT", alValues.Count.ToString());
                if (alValues.Count > 0)
                {
                    for (int i = 0; i < alValues.Count; i++)
                    {
                        text = ((i != 0) ? (text + ",'" + alValues[i].ToString() + "'") : ("'" + alValues[0].ToString() + "'"));
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite("ESPC", ex);
            }
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "alValues：Value", text);
            return text;
        }

        public ArrayList MakeVariablesList(ArrayList alValues,int limitCount = 3000)
        {
            ArrayList result = new ArrayList();
            try
            {
                if (alValues.Count > 0)
                {
                    string text = "";
                    for (int i = 0; i < alValues.Count; i++)
                    {
                        if (i != 0 && i % limitCount == 0)
                        {
                            result.Add(text);
                            text = string.Empty;
                        }

                        text = ((i % limitCount != 0) ? (text + ",'" + alValues[i].ToString() + "'") : ("'" + alValues[i].ToString() + "'"));

                    }
                    if (alValues.Count % limitCount != 0)
                        result.Add(text);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite("ESPC", ex);
            }
            return result;
        }

        //public byte[] GetDataTableBytes(string method, byte[] param)
        //{
        //    DataTable dt = new DataTable();
        //    switch (method)
        //    {
        //        case "GetModelMstSpc_Multi":
        //            dt = GetModelMstSpc_Multi(param);
        //            break;
        //        case "GetModelConfigMstSpc_Multi":
        //            dt = GetModelConfigMstSpc_Multi(param);
        //            break;
        //        case "GetModelConfigOptMstSpc_Multi":
        //            dt = GetModelConfigOptMstSpc_Multi(param);
        //            break;
        //        case "GetModelContextMstSpc_Multi":
        //            dt = GetModelContextMstSpc_Multi(param);
        //            break;
        //        case "GetModelRuleMstSpc_Multi":
        //            dt = GetModelRuleMstSpc_Multi(param);
        //            break;
        //        case "GetModelRuleOptMstSpc_Multi":
        //            dt = GetModelRuleOptMstSpc_Multi(param);
        //            break;
        //        case "GetModelSuspensionMstSpc_Multi":
        //            dt = GetModelSuspensionMstSpc_Multi(param);
        //            break;
        //        case "GetConfigPmRecalcMstSpc_Multi":
        //            dt = GetConfigPmRecalcMstSpc_Multi(param);
        //            break;
        //        default:
        //            break;
        //    }

        //    return GetBinaryFormatDataCompress(dt);
        //}

        private byte[] GetBinaryFormatDataCompress(DataTable dsOriginal)
        {
            byte[] binaryDataResult = null;
            MemoryStream memStream = new MemoryStream();
            IFormatter brFormatter = new BinaryFormatter();
            dsOriginal.RemotingFormat = SerializationFormat.Binary;
            brFormatter.Serialize(memStream, dsOriginal);
            binaryDataResult = memStream.ToArray();
            memStream.Close();
            memStream.Dispose();
            return Compress(binaryDataResult);
        }

        private byte[] Compress(byte[] data)
        {
            byte[] bData;
            MemoryStream ms = new MemoryStream();
            GZipStream stream = new GZipStream(ms, CompressionMode.Compress, true);
            stream.Write(data, 0, data.Length);
            stream.Close();
            stream.Dispose();
            //必须把stream流关闭才能返回ms流数据,不然数据会不完整
            //并且解压缩方法stream.Read(buffer, 0, buffer.Length)时会返回0
            bData = ms.ToArray();
            ms.Close();
            ms.Dispose();
            return bData;
        }

        public int GetSpcMultipeMaxImportCount()
        {
            int iCount = 1000;
            StringBuilder sb = new StringBuilder();

            try
            {

                sb.Append(" SELECT  CODE FROM CODE_MST_PP WHERE CATEGORY = 'SPC_MAX_IMPORT_COUNT' ; ");

                DataSet dsReturn = this.Query(sb.ToString(), null);

                if (base.ErrorMessage.Length > 0)
                {
                }
                else
                {
                    if (dsReturn != null && dsReturn.Tables.Count > 0)
                    {
                        int.TryParse(dsReturn.Tables[0].Rows[0][0].ToString(), out iCount);
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            return iCount;
        }


        public DataSet GetSPCModelDatabyChartIDs(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataSet dsTemp = null;
            string groupRawid = string.Empty;

            //ATT에 따른 처리 by KBLEE, Start
            string modelMstTblName = string.Empty;
            string modelConfigMstTblName = string.Empty;
            string modelConfigOptMstTblName = string.Empty;
            string modelGroupMstTblName = string.Empty;


            modelMstTblName = TABLE.MODEL_MST_SPC;
            modelConfigMstTblName = TABLE.MODEL_CONFIG_MST_SPC;
            modelConfigOptMstTblName = TABLE.MODEL_CONFIG_OPT_MST_SPC;
            modelGroupMstTblName = TABLE.MODEL_GROUP_MST_SPC;

            //ATT에 따른 처리 by KBLEE, End

            try
            {
                llstParam.SetSerialData(param);

                //#00. MODEL_MST_SPC
                sb.Append(" SELECT B.RAWID LOCATION_RAWID                          ");
                sb.Append("      , B.SITE                                          ");
                sb.Append("      , B.LINE                                          ");
                sb.Append("      , B.FAB                                           ");
                sb.Append("      , C.RAWID AREA_RAWID                              ");
                sb.Append("      , C.AREA                                          ");
                sb.Append("      , A.RAWID MODEL_RAWID                             ");
                sb.Append("      , A.SPC_MODEL_NAME                                ");
                sb.Append("      , A.EQP_MODEL                                     ");
                sb.Append("      , A.GROUP_RAWID                                   ");
                sb.Append("   FROM " + modelMstTblName + " A                       ");
                sb.Append("        JOIN LOCATION_MST_PP B                          ");
                sb.Append("          ON B.RAWID = A.LOCATION_RAWID                 ");
                sb.Append("        JOIN AREA_MST_PP C                              ");
                sb.Append("          ON C.RAWID = A.AREA_RAWID                     ");
                sb.Append("  WHERE 1 = 1                                           ");

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    sb.Append("    AND A.RAWID IN (SELECT MODEL_RAWID                   ");
                    sb.Append("                     FROM " + modelConfigMstTblName + " ");
                    //sb.Append("                    WHERE RAWID = :vMODEL_CONFIG_RAWID) ");
                    //llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));

                    ArrayList arrRawIds = new ArrayList(((string)llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]).Split(';'));
                    string spcModelList = _commondata.MakeVariablesList(arrRawIds);
                    sb.AppendFormat(" WHERE RAWID IN ({0}))", spcModelList);
                }

                dsTemp = this.Query(sb.ToString(), llstCondition);
                llstCondition.Clear();

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                    return dsReturn;
                }
                else
                {
                    DataTable dtConfig = dsTemp.Tables[0].Copy();
                    dtConfig.TableName = modelMstTblName;

                    dsReturn.Tables.Add(dtConfig);

                    if (dsTemp.Tables.Count > 0 && dsTemp.Tables[0].Rows.Count > 0)
                    {
                        groupRawid = dsTemp.Tables[0].Rows[0][COLUMN.GROUP_RAWID].ToString();
                    }
                }


                //#01. MODEL_CONFIG_MST_SPC
                //2009-12-07 bskwon 수정
                sb.Remove(0, sb.Length);

                sb.Append(" SELECT MCMS.RAWID                                               ");
                sb.Append("      , MCMS.MODEL_RAWID                                         ");
                sb.Append("      , MCMS.PARAM_TYPE_CD                                       ");
                sb.Append("      , MCMS.PARAM_ALIAS                                         ");
                sb.Append("      , MCMS.MAIN_YN                                             ");
                sb.Append("      , B.NAME AS PARAM_TYPE                                     ");
                sb.Append("      , CC.NAME AS MANAGE_TYPE_NAME                              ");
                sb.Append("   FROM MODEL_CONFIG_MST_SPC MCMS                                ");
                sb.Append("        LEFT OUTER JOIN (SELECT CODE                             ");
                sb.Append("                              , NAME                             ");
                sb.Append("                           FROM CODE_MST_PP                      ");
                sb.Append("                          WHERE CATEGORY = 'SPC_PARAM_TYPE') B   ");
                sb.Append("            ON MCMS.PARAM_TYPE_CD = B.CODE                       ");
                sb.Append("        LEFT OUTER JOIN (SELECT CODE                             ");
                sb.Append("                              , NAME                             ");
                sb.Append("                           FROM CODE_MST_PP                      ");
                sb.Append("                          WHERE CATEGORY = 'SPC_MANAGE_TYPE') CC ");
                sb.Append("            ON MCMS.MANAGE_TYPE_CD = CC.CODE                     ");
                sb.Append("  WHERE 1 = 1                                                    ");


                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    //sb.Append("    AND MCMS.RAWID = :vMODEL_CONFIG_RAWID                        ");
                    //llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                    ArrayList arrRawIds = new ArrayList(((string)llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]).Split(';'));
                    string spcModelList = _commondata.MakeVariablesList(arrRawIds);
                    sb.AppendFormat(" AND MCMS.RAWID IN ({0})", spcModelList);
                }

                sb.Append(" ORDER BY MCMS.RAWID                                             ");

                dsTemp = this.Query(sb.ToString(), llstCondition);
                llstCondition.Clear();

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                    return dsReturn;
                }
                else
                {
                    DataTable dtConfig = dsTemp.Tables[0].Copy();
                    dtConfig.TableName = modelConfigMstTblName;

                    dsReturn.Tables.Add(dtConfig);
                }

                //#02. MODEL_CONFIG_OPT_MST_SPC
                sb.Remove(0, sb.Length);
                sb.Append(" SELECT A.MODEL_CONFIG_RAWID                                       ");
                sb.Append("      ,A.DEFAULT_CHART_LIST                                        ");
                sb.Append("      , B.NAME AS SPC_PARAM_CATEGORY                               ");
                sb.Append("      , C.NAME AS SPC_PRIORITY                                     ");
                sb.Append("   FROM " + modelConfigOptMstTblName + " A                         ");
                sb.Append("        LEFT OUTER JOIN (SELECT CODE                               ");
                sb.Append("                              , NAME                               ");
                sb.Append("                           FROM CODE_MST_PP                        ");
                sb.Append("                          WHERE CATEGORY = 'SPC_PARAM_CATEGORY') B ");
                sb.Append("            ON (A.SPC_PARAM_CATEGORY_CD = B.CODE)                  ");
                sb.Append("        LEFT OUTER JOIN (SELECT CODE                               ");
                sb.Append("                              , NAME                               ");
                sb.Append("                           FROM CODE_MST_PP                        ");
                sb.Append("                          WHERE CATEGORY = 'SPC_PRIOTIRY') C       ");
                sb.Append("            ON (A.SPC_PRIORITY_CD = C.CODE)                        ");
                sb.Append("  WHERE 1 = 1                                                      ");

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    //sb.Append("    AND A.MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID                ");
                    //llstCondition.Add("vMODEL_CONFIG_RAWID", _ComUtil.NVL(llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]));
                    ArrayList arrRawIds = new ArrayList(((string)llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]).Split(';'));
                    string spcModelList = _commondata.MakeVariablesList(arrRawIds);
                    sb.AppendFormat(" AND A.MODEL_CONFIG_RAWID IN ({0})", spcModelList);
                }

                dsTemp = this.Query(sb.ToString(), llstCondition);
                llstCondition.Clear();

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                    return dsReturn;
                }
                else
                {
                    DataTable dtConfigOPT = dsTemp.Tables[0].Copy();
                    dtConfigOPT.TableName = modelConfigOptMstTblName;

                    dsReturn.Tables.Add(dtConfigOPT);
                }

                //#04. MODEL_GROUP_MST_SPC
                sb.Remove(0, sb.Length);
                sb.Append(" SELECT RAWID                ");
                sb.Append("      , LOCATION_RAWID       ");
                sb.Append("      , AREA_RAWID           ");
                sb.Append("      , EQP_MODEL            ");
                sb.Append("      , GROUP_NAME           ");
                sb.Append("      , CREATE_DTTS          ");
                sb.Append("      , CREATE_BY            ");
                sb.Append("      , LAST_UPDATE_DTTS     ");
                sb.Append("      , LAST_UPDATE_BY       ");
                sb.Append("   FROM " + modelGroupMstTblName);

                if (String.IsNullOrEmpty(groupRawid))
                {
                    sb.Append(string.Format(" WHERE RAWID IS NULL "));
                }
                else
                {
                    sb.Append(string.Format(" WHERE RAWID = :vRAWID ", groupRawid));
                    llstCondition.Add("vRAWID", groupRawid);
                }

                dsTemp = this.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                    return dsReturn;
                }
                else
                {
                    DataTable dtGroup = dsTemp.Tables[0].Copy();
                    dtGroup.TableName = modelGroupMstTblName;

                    if (String.IsNullOrEmpty(groupRawid))
                    {
                        if (!dtGroup.Columns.Contains(COLUMN.GROUP_NAME))
                        {
                            dtGroup.Columns.Add(COLUMN.GROUP_NAME);
                        }

                        DataRow dr = dtGroup.NewRow();

                        dr[COLUMN.GROUP_NAME] = Definition.VARIABLE_UNASSIGNED_MODEL;
                        dtGroup.Rows.Add(dr);
                    }

                    dsReturn.Tables.Add(dtGroup);
                }

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }
            finally
            {
                if (dsTemp != null)
                {
                    dsTemp.Dispose();
                    dsTemp = null;
                }

                llstParam.Clear(); llstParam = null;
                llstCondition.Clear(); llstCondition = null;
                sb.Remove(0, sb.Length); sb = null;
            }

            return dsReturn;
        }


        #region SPC Auto Calculate 
        public bool SaveSPCModelConfigData(byte[] param)
        {

            bool bReturn = true;
            base.BeginTrans();
            try
            {

                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);
                ArrayList saveDt = (ArrayList)llstParam[TABLE.DATA_SAVE_UPDATE];
                string userId = llstParam[Definition.CONDITION_KEY_USER_ID].ToString();
                string changeItems = llstParam[COLUMN.CHANGED_ITEMS].ToString();
                string isAutoCalConfig = llstParam["IS_AUTO_CAL_CONFIG"].ToString();
                for (int i = 0; i < saveDt.Count; i++)
                {
                    LinkedList llstFieldData = (LinkedList)saveDt[i];
                    base.Insert("MODEL_CONFIG_MST_SPC_TEMP", llstFieldData);
                    if (base.ErrorMessage.Length > 0)
                    {
                        bReturn = false;
                        return false;
                    }
                }

                StringBuilder sqlBuilder = new StringBuilder();
                if (Definition.VARIABLE_N.Equals(isAutoCalConfig))
                {
                    //Update  MODEL_CONFIG_MST_SPC
                    sqlBuilder.Append(" MERGE INTO MODEL_CONFIG_MST_SPC X                                                                               ");
                    sqlBuilder.Append(" USING (SELECT * FROM MODEL_CONFIG_MST_SPC_TEMP) Y                                                           ");
                    sqlBuilder.Append(" ON (X.RAWID = Y.RAWID)                                                                                          ");
                    sqlBuilder.Append(" WHEN MATCHED THEN                                                                                               ");
                    sqlBuilder.Append("   UPDATE SET                                                                                                    ");
                    sqlBuilder.Append("   X.UPPER_SPEC = Y.UPPER_SPEC,X.LOWER_SPEC = Y.LOWER_SPEC, X.RAW_UCL = Y.RAW_UCL,X.RAW_LCL = Y.RAW_LCL,         ");
                    sqlBuilder.Append("   X.TARGET = Y.TARGET,X.RAW_CENTER_LINE = Y.RAW_CENTER_LINE,          ");
                    if (Definition.VARIABLE_Y.Equals(llstParam["IS_CAL_MODIFY"]))
                    {
                        sqlBuilder.Append("   X.INTERLOCK_YN = Y.INTERLOCK_YN,X.ACTIVATION_YN = Y.ACTIVATION_YN,          ");
                    }
                    else
                    {
                        sqlBuilder.Append("   X.AUTOCALC_YN = Y.AUTOCALC_YN,          ");
                    }
                    sqlBuilder.Append("   X.CHANGED_ITEMS = '").Append(changeItems).Append("',X.LAST_UPDATE_BY = '").Append(userId).Append("',");
                    sqlBuilder.Append("   X.LAST_UPDATE_DTTS = SYSTIMESTAMP                    ");

                    base.Query(sqlBuilder.ToString());
                    if (!Definition.VARIABLE_Y.Equals(llstParam["IS_CAL_MODIFY"]))
                    {
                        //Update  MODEL_CONFIG_MST_SPC
                        sqlBuilder.Clear();
                        sqlBuilder.Append(" MERGE INTO MODEL_AUTOCALC_RESULT_SPC X                                               ");
                        sqlBuilder.Append(" USING (SELECT RAWID,AUTO_APPLY_YN FROM MODEL_CONFIG_MST_SPC_TEMP) Y                  ");
                        sqlBuilder.Append(" ON (X.MODEL_CONFIG_RAWID = Y.RAWID)                                                  ");
                        sqlBuilder.Append(" WHEN MATCHED THEN                                                                    ");
                        sqlBuilder.Append("   UPDATE SET                                                                         ");
                        sqlBuilder.Append("   X.AUTO_APPLY_YN = Y.AUTO_APPLY_YN, ");
                        sqlBuilder.Append("   X.LAST_UPDATE_BY = '").Append(userId).Append("',X.LAST_UPDATE_DTTS = SYSTIMESTAMP  ");
                        sqlBuilder.Append(" WHEN NOT MATCHED THEN                                                                                    ");
                        sqlBuilder.Append(" 	INSERT (X.RAWID,X.MODEL_CONFIG_RAWID,X.AUTO_APPLY_YN,X.CREATE_DTTS,X.CREATE_BY)                      ");
                        sqlBuilder.Append(" 	VALUES(SEQ_MODEL_AUTOCALC_RESULT_SPC.NEXTVAL,Y.RAWID,Y.AUTO_APPLY_YN,SYSTIMESTAMP,'").Append(userId).Append("') ");
                        base.Query(sqlBuilder.ToString());
                    }
                }
                else
                {
                    LinkedList llstWhere = new LinkedList();
                    llstWhere.Add("AUTOCALC_YN", llstParam["AUTOCALC_YN"]);
                    //Update  MODEL_CONFIG_MST_SPC
                    sqlBuilder.Clear();
                    sqlBuilder.Append(" MERGE INTO MODEL_CONFIG_MST_SPC X                                                    ");
                    sqlBuilder.Append(" USING (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP) Y                                ");
                    sqlBuilder.Append(" ON (X.RAWID = Y.RAWID)                                                               ");
                    sqlBuilder.Append(" WHEN MATCHED THEN                                                                    ");
                    sqlBuilder.Append("   UPDATE SET                                                                         ");
                    sqlBuilder.Append("   X.AUTOCALC_YN = :AUTOCALC_YN,X.CHANGED_ITEMS = '").Append(changeItems).Append("', ");
                    sqlBuilder.Append("   X.LAST_UPDATE_BY = '").Append(userId).Append("',X.LAST_UPDATE_DTTS = SYSTIMESTAMP  ");
                    base.Query(sqlBuilder.ToString(), llstWhere);

                    //Update  MODEL_CONFIG_MST_SPC
                    sqlBuilder.Clear();
                    LinkedList llst = (LinkedList)llstParam["AUTOCALC_RESULT_CONFIG"];
                    sqlBuilder.Append(" MERGE INTO MODEL_AUTOCALC_RESULT_SPC X                                               ");
                    sqlBuilder.Append(" USING (SELECT RAWID,AUTO_APPLY_YN FROM MODEL_CONFIG_MST_SPC_TEMP) Y                  ");
                    sqlBuilder.Append(" ON (X.MODEL_CONFIG_RAWID = Y.RAWID)                                                  ");
                    sqlBuilder.Append(" WHEN MATCHED THEN                                                                    ");
                    sqlBuilder.Append("   UPDATE SET                                                                         ");
                    sqlBuilder.Append("   X.AUTO_APPLY_YN = :AUTO_APPLY_YN_1,X.SPEC_LIMIT = :SPEC_LIMIT_1,                   ");
                    sqlBuilder.Append("   X.SPEC_LIMIT_OPTION = :SPEC_LIMIT_OPTION_1,X.SPEC_THRESHOLD = :SPEC_THRESHOLD_1,   ");
                    sqlBuilder.Append("   X.SPEC_THRESHOLD_OFF_YN = :SPEC_THRESHOLD_OFF_YN_1,X.SPEC_SHIFT_CALC_YN = :SPEC_SHIFT_CALC_YN_1, ");
                    sqlBuilder.Append("   X.SPEC_PRE_CL_COMPARISON_SKIP_YN = :SPEC_PRE_CL_COMPARISON_SKIP_YN_1,X.SPEC_CALC_SIDED = :SPEC_CALC_SIDED_1, ");
                    sqlBuilder.Append("   X.SPEC_CALC_CNT = :SPEC_CALC_CNT_1,X.SPEC_CL_YN = :SPEC_CL_YN_1, ");
                    sqlBuilder.Append("   X.LAST_UPDATE_BY = '").Append(userId).Append("',X.LAST_UPDATE_DTTS = SYSTIMESTAMP  ");
                    sqlBuilder.Append(" WHEN NOT MATCHED THEN                                                                ");
                    sqlBuilder.Append(" 	INSERT (X.RAWID,X.MODEL_CONFIG_RAWID,X.AUTO_APPLY_YN,X.CREATE_DTTS,X.CREATE_BY,  ");
                    sqlBuilder.Append(" 	X.SPEC_LIMIT,X.SPEC_LIMIT_OPTION,X.SPEC_THRESHOLD,X.SPEC_THRESHOLD_OFF_YN,       ");
                    sqlBuilder.Append(" 	X.SPEC_SHIFT_CALC_YN,X.SPEC_PRE_CL_COMPARISON_SKIP_YN,X.SPEC_CALC_SIDED,X.SPEC_CALC_CNT,X.SPEC_CL_YN)         ");
                    sqlBuilder.Append(" 	VALUES(SEQ_MODEL_AUTOCALC_RESULT_SPC.NEXTVAL,Y.RAWID,:AUTO_APPLY_YN_2,SYSTIMESTAMP,'").Append(userId).Append("',");
                    sqlBuilder.Append(" 	:SPEC_LIMIT_2,:SPEC_LIMIT_OPTION_2,:SPEC_THRESHOLD_2,:SPEC_THRESHOLD_OFF_YN_2,   ");
                    sqlBuilder.Append(" 	:SPEC_SHIFT_CALC_YN_2,:SPEC_PRE_CL_COMPARISON_SKIP_YN_2,:SPEC_CALC_SIDED_2,      ");
                    sqlBuilder.Append(" 	:SPEC_CALC_CNT_2,:SPEC_CL_YN_2)      ");
                    base.Query(sqlBuilder.ToString(), llst);

                    //Update  MODEL_AUTOCALC_MST_SPC
                    sqlBuilder.Clear();
                    llst = (LinkedList)llstParam["AUTO_CAL_CONFIG"];
                    sqlBuilder.Append(" MERGE INTO MODEL_AUTOCALC_MST_SPC X                                                                             ");
                    sqlBuilder.Append(" USING (SELECT * FROM MODEL_CONFIG_MST_SPC_TEMP) Y                                                           ");
                    sqlBuilder.Append(" ON (X.MODEL_CONFIG_RAWID = Y.RAWID)                                                                             ");
                    sqlBuilder.Append(" WHEN MATCHED THEN                                                                                               ");
                    sqlBuilder.Append("   UPDATE SET                                                                                                    ");
                    sqlBuilder.Append(" X.AUTOCALC_PERIOD=:AUTOCALC_PERIOD_1,X.MIN_SAMPLES=:MIN_SAMPLES_1,X.DEFAULT_PERIOD=:DEFAULT_PERIOD_1,                     ");
                    sqlBuilder.Append(" X.MAX_PERIOD=:MAX_PERIOD_1,X.CONTROL_LIMIT=:CONTROL_LIMIT_1,X.CONTROL_THRESHOLD=:CONTROL_THRESHOLD_1,                     ");
                    sqlBuilder.Append(" X.CALC_COUNT=:CALC_COUNT_1,X.STD_YN=:STD_YN_1,X.RAW_CL_YN=:RAW_CL_YN_1,X.MEAN_CL_YN=:MEAN_CL_YN_1,                          ");
                    sqlBuilder.Append(" X.STD_CL_YN=:STD_CL_YN_1,X.RANGE_CL_YN=:RANGE_CL_YN_1,X.EWMA_M_CL_YN=:EWMA_M_CL_YN_1,                                     ");
                    sqlBuilder.Append(" X.EWMA_R_CL_YN=:EWMA_R_CL_YN_1,X.EWMA_S_CL_YN=:EWMA_S_CL_YN_1,X.MA_CL_YN=:MA_CL_YN_1,                                     ");
                    sqlBuilder.Append(" X.MR_CL_YN=:MR_CL_YN_1,X.MS_CL_YN=:MS_CL_YN_1,X.ZONE_YN=:ZONE_YN_1,X.SHIFT_CALC_YN=:SHIFT_CALC_YN_1,                        ");
                    sqlBuilder.Append(" X.WITHOUT_IQR_YN=:WITHOUT_IQR_YN_1,X.VERSION=:VERSION_1,X.THRESHOLD_OFF_YN=:THRESHOLD_OFF_YN_1,                           ");
                    sqlBuilder.Append(" X.INITIAL_CALC_COUNT=:INITIAL_CALC_COUNT_1,X.RAW_CALC_CNT=:RAW_CALC_CNT_1,X.MEAN_CALC_CNT=:MEAN_CALC_CNT_1,               ");
                    sqlBuilder.Append(" X.STD_CALC_CNT=:STD_CALC_CNT_1,X.RANGE_CALC_CNT=:RANGE_CALC_CNT_1,X.EWMA_M_CALC_CNT=:EWMA_M_CALC_CNT_1,                   ");
                    sqlBuilder.Append(" X.EWMA_R_CALC_CNT=:EWMA_R_CALC_CNT_1,X.EWMA_S_CALC_CNT=:EWMA_S_CALC_CNT_1,X.MA_CALC_CNT=:MA_CALC_CNT_1,                   ");
                    sqlBuilder.Append(" X.MR_CALC_CNT=:MR_CALC_CNT_1,X.MS_CALC_CNT=:MS_CALC_CNT_1,X.USE_GLOBAL_YN=:USE_GLOBAL_YN_1,                               ");
                    sqlBuilder.Append(" X.CONTROL_LIMIT_OPTION=:CONTROL_LIMIT_OPTION_1,X.RAW_CALC_VALUE=:RAW_CALC_VALUE_1,                                      ");
                    sqlBuilder.Append(" X.MEAN_CALC_VALUE=:MEAN_CALC_VALUE_1,X.STD_CALC_VALUE=:STD_CALC_VALUE_1,X.RANGE_CALC_VALUE=:RANGE_CALC_VALUE_1,           ");
                    sqlBuilder.Append(" X.EWMA_M_CALC_VALUE=:EWMA_M_CALC_VALUE_1,X.EWMA_R_CALC_VALUE=:EWMA_R_CALC_VALUE_1,                                      ");
                    sqlBuilder.Append(" X.EWMA_S_CALC_VALUE=:EWMA_S_CALC_VALUE_1,X.MA_CALC_VALUE=:MA_CALC_VALUE_1,X.MR_CALC_VALUE=:MR_CALC_VALUE_1,               ");
                    sqlBuilder.Append(" X.MS_CALC_VALUE=:MS_CALC_VALUE_1,X.RAW_CALC_OPTION=:RAW_CALC_OPTION_1,X.MEAN_CALC_OPTION=:MEAN_CALC_OPTION_1,             ");
                    sqlBuilder.Append(" X.STD_CALC_OPTION=:STD_CALC_OPTION_1,X.RANGE_CALC_OPTION=:RANGE_CALC_OPTION_1,                                          ");
                    sqlBuilder.Append(" X.EWMA_M_CALC_OPTION=:EWMA_M_CALC_OPTION_1,X.EWMA_R_CALC_OPTION=:EWMA_R_CALC_OPTION_1,                                  ");
                    sqlBuilder.Append(" X.EWMA_S_CALC_OPTION=:EWMA_S_CALC_OPTION_1,X.MA_CALC_OPTION=:MA_CALC_OPTION_1,X.MR_CALC_OPTION=:MR_CALC_OPTION_1,         ");
                    sqlBuilder.Append(" X.MS_CALC_OPTION=:MS_CALC_OPTION_1,X.RAW_CALC_SIDED=:RAW_CALC_SIDED_1,X.MEAN_CALC_SIDED=:MEAN_CALC_SIDED_1,               ");
                    sqlBuilder.Append(" X.STD_CALC_SIDED=:STD_CALC_SIDED_1,X.RANGE_CALC_SIDED=:RANGE_CALC_SIDED_1,X.EWMA_M_CALC_SIDED=:EWMA_M_CALC_SIDED_1,       ");
                    sqlBuilder.Append(" X.EWMA_R_CALC_SIDED=:EWMA_R_CALC_SIDED_1,X.EWMA_S_CALC_SIDED=:EWMA_S_CALC_SIDED_1,X.MA_CALC_SIDED=:MA_CALC_SIDED_1,       ");
                    sqlBuilder.Append(" X.MR_CALC_SIDED=:MR_CALC_SIDED_1,X.MS_CALC_SIDED=:MS_CALC_SIDED_1,X.AUTO_CALC_TYPE=:AUTO_CALC_TYPE_1,                     ");
                    sqlBuilder.Append(" X.SAMPLE_RAW_PERIOD=:SAMPLE_RAW_PERIOD_1,X.SAMPLE_RAW_CNT=:SAMPLE_RAW_CNT_1,X.SAMPLE_RAW_CALC_CNT=:SAMPLE_RAW_CALC_CNT_1, ");
                    sqlBuilder.Append(" X.SAMPLE_RAW_INITIAL_CNT=:SAMPLE_RAW_INITIAL_CNT_1,X.SAMPLE_STATS_PERIOD=:SAMPLE_STATS_PERIOD_1,                        ");
                    sqlBuilder.Append(" X.SAMPLE_STATS_CNT=:SAMPLE_STATS_CNT_1,X.SAMPLE_STATS_CALC_CNT=:SAMPLE_STATS_CALC_CNT_1,                                ");
                    sqlBuilder.Append(" X.SAMPLE_STATS_INITIAL_CNT=:SAMPLE_STATS_INITIAL_CNT_1,X.SAMPLE_WITHOUT_OOS_YN=:SAMPLE_WITHOUT_OOS_YN_1,                ");
                    sqlBuilder.Append(" X.PRE_CL_COMPARISON_SKIP_YN=:PRE_CL_COMPARISON_SKIP_YN_1,                                                             ");
                    sqlBuilder.Append(" X.LAST_UPDATE_BY = '").Append(userId).Append("',X.LAST_UPDATE_DTTS = SYSTIMESTAMP                    ");
                    sqlBuilder.Append(" WHEN NOT MATCHED THEN                                                                                               ");
                    sqlBuilder.Append(" 	INSERT ( ");
                    sqlBuilder.Append(" X.RAWID,X.MODEL_CONFIG_RAWID,X.AUTOCALC_PERIOD,X.MIN_SAMPLES,X.DEFAULT_PERIOD,X.MAX_PERIOD,X.CONTROL_LIMIT,         ");
                    sqlBuilder.Append(" X.CONTROL_THRESHOLD,X.CREATE_DTTS,X.CREATE_BY,X.CALC_COUNT,X.STD_YN,X.RAW_CL_YN,X.MEAN_CL_YN,X.STD_CL_YN,           ");
                    sqlBuilder.Append(" X.RANGE_CL_YN,X.EWMA_M_CL_YN,X.EWMA_R_CL_YN,X.EWMA_S_CL_YN,X.MA_CL_YN,X.MR_CL_YN,X.MS_CL_YN,X.ZONE_YN,              ");
                    sqlBuilder.Append(" X.SHIFT_CALC_YN,X.WITHOUT_IQR_YN,X.VERSION,X.THRESHOLD_OFF_YN,X.INITIAL_CALC_COUNT,X.RAW_CALC_CNT,X.MEAN_CALC_CNT,  ");
                    sqlBuilder.Append(" X.STD_CALC_CNT,X.RANGE_CALC_CNT,X.EWMA_M_CALC_CNT,X.EWMA_R_CALC_CNT,X.EWMA_S_CALC_CNT,X.MA_CALC_CNT,X.MR_CALC_CNT,  ");
                    sqlBuilder.Append(" X.MS_CALC_CNT,X.USE_GLOBAL_YN,X.CONTROL_LIMIT_OPTION,X.RAW_CALC_VALUE,X.MEAN_CALC_VALUE,X.STD_CALC_VALUE,           ");
                    sqlBuilder.Append(" X.RANGE_CALC_VALUE,X.EWMA_M_CALC_VALUE,X.EWMA_R_CALC_VALUE,X.EWMA_S_CALC_VALUE,X.MA_CALC_VALUE,X.MR_CALC_VALUE,     ");
                    sqlBuilder.Append(" X.MS_CALC_VALUE,X.RAW_CALC_OPTION,X.MEAN_CALC_OPTION,X.STD_CALC_OPTION,X.RANGE_CALC_OPTION,X.EWMA_M_CALC_OPTION,    ");
                    sqlBuilder.Append(" X.EWMA_R_CALC_OPTION,X.EWMA_S_CALC_OPTION,X.MA_CALC_OPTION,X.MR_CALC_OPTION,X.MS_CALC_OPTION,X.RAW_CALC_SIDED,      ");
                    sqlBuilder.Append(" X.MEAN_CALC_SIDED,X.STD_CALC_SIDED,X.RANGE_CALC_SIDED,X.EWMA_M_CALC_SIDED,X.EWMA_R_CALC_SIDED,X.EWMA_S_CALC_SIDED,  ");
                    sqlBuilder.Append(" X.MA_CALC_SIDED,X.MR_CALC_SIDED,X.MS_CALC_SIDED,X.AUTO_CALC_TYPE,X.SAMPLE_RAW_PERIOD,X.SAMPLE_RAW_CNT,              ");
                    sqlBuilder.Append(" X.SAMPLE_RAW_CALC_CNT,X.SAMPLE_RAW_INITIAL_CNT,X.SAMPLE_STATS_PERIOD,X.SAMPLE_STATS_CNT,X.SAMPLE_STATS_CALC_CNT,    ");
                    sqlBuilder.Append(" X.SAMPLE_STATS_INITIAL_CNT,X.SAMPLE_WITHOUT_OOS_YN,X.PRE_CL_COMPARISON_SKIP_YN                                      ");
                    sqlBuilder.Append(" )   ");
                    sqlBuilder.Append(" 	VALUES( ");
                    sqlBuilder.Append(" SEQ_MODEL_AUTOCALC_MST_SPC.NEXTVAL,Y.RAWID,:AUTOCALC_PERIOD_2,:MIN_SAMPLES_2,:DEFAULT_PERIOD_2,:MAX_PERIOD_2,:CONTROL_LIMIT_2,         ");
                    sqlBuilder.Append(" :CONTROL_THRESHOLD_2,SYSTIMESTAMP,'").Append(userId).Append("',:CALC_COUNT_2,:STD_YN_2,:RAW_CL_YN_2,:MEAN_CL_YN_2,:STD_CL_YN_2,            ");
                    sqlBuilder.Append(" :RANGE_CL_YN_2,:EWMA_M_CL_YN_2,:EWMA_R_CL_YN_2,:EWMA_S_CL_YN_2,:MA_CL_YN_2,:MR_CL_YN_2,:MS_CL_YN_2,:ZONE_YN_2,               ");
                    sqlBuilder.Append(" :SHIFT_CALC_YN_2,:WITHOUT_IQR_YN_2,:VERSION_2,:THRESHOLD_OFF_YN_2,:INITIAL_CALC_COUNT_2,:RAW_CALC_CNT_2,:MEAN_CALC_CNT_2,  ");
                    sqlBuilder.Append(" :STD_CALC_CNT_2,:RANGE_CALC_CNT_2,:EWMA_M_CALC_CNT_2,:EWMA_R_CALC_CNT_2,:EWMA_S_CALC_CNT_2,:MA_CALC_CNT_2,:MR_CALC_CNT_2,  ");
                    sqlBuilder.Append(" :MS_CALC_CNT_2,:USE_GLOBAL_YN_2,:CONTROL_LIMIT_OPTION_2,:RAW_CALC_VALUE_2,:MEAN_CALC_VALUE_2,:STD_CALC_VALUE_2,          ");
                    sqlBuilder.Append(" :RANGE_CALC_VALUE_2,:EWMA_M_CALC_VALUE_2,:EWMA_R_CALC_VALUE_2,:EWMA_S_CALC_VALUE_2,:MA_CALC_VALUE_2,:MR_CALC_VALUE_2,    ");
                    sqlBuilder.Append(" :MS_CALC_VALUE_2,:RAW_CALC_OPTION_2,:MEAN_CALC_OPTION_2,:STD_CALC_OPTION_2,:RANGE_CALC_OPTION_2,:EWMA_M_CALC_OPTION_2,   ");
                    sqlBuilder.Append(" :EWMA_R_CALC_OPTION_2,:EWMA_S_CALC_OPTION_2,:MA_CALC_OPTION_2,:MR_CALC_OPTION_2,:MS_CALC_OPTION_2,:RAW_CALC_SIDED_2,     ");
                    sqlBuilder.Append(" :MEAN_CALC_SIDED_2,:STD_CALC_SIDED_2,:RANGE_CALC_SIDED_2,:EWMA_M_CALC_SIDED_2,:EWMA_R_CALC_SIDED_2,:EWMA_S_CALC_SIDED_2, ");
                    sqlBuilder.Append(" :MA_CALC_SIDED_2,:MR_CALC_SIDED_2,:MS_CALC_SIDED_2,:AUTO_CALC_TYPE_2,:SAMPLE_RAW_PERIOD_2,:SAMPLE_RAW_CNT_2,             ");
                    sqlBuilder.Append(" :SAMPLE_RAW_CALC_CNT_2,:SAMPLE_RAW_INITIAL_CNT_2,:SAMPLE_STATS_PERIOD_2,:SAMPLE_STATS_CNT_2,:SAMPLE_STATS_CALC_CNT_2,  ");
                    sqlBuilder.Append(" :SAMPLE_STATS_INITIAL_CNT_2,:SAMPLE_WITHOUT_OOS_YN_2,:PRE_CL_COMPARISON_SKIP_YN_2                                  ");
                    sqlBuilder.Append(" ) ");
                    base.Query(sqlBuilder.ToString(), llst);
                }

                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                sqlBuilder.Clear();
                sqlBuilder.Append(" UPDATE MODEL_CONFIG_MST_SPC SET VERSION = NVL(VERSION, '-1') + 1 WHERE RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP) ");

                base.Query(sqlBuilder.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                sqlBuilder.Clear();
                sqlBuilder.Append(" MERGE INTO {0} X                                                                             ");
                sqlBuilder.Append(" USING (SELECT RAWID,VERSION FROM MODEL_CONFIG_MST_SPC WHERE RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP)) Y  ");
                sqlBuilder.Append(" ON (X.MODEL_CONFIG_RAWID = Y.RAWID)                                                                               ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                                                                                 ");
                sqlBuilder.Append("   UPDATE SET X.Version = Y.Version                                                                                ");

                string updateVersionSql = sqlBuilder.ToString();
                base.Query(string.Format(updateVersionSql, "MODEL_CONFIG_OPT_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                base.Query(string.Format(updateVersionSql, "MODEL_CONTEXT_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                base.Query(string.Format(updateVersionSql, "MODEL_AUTOCALC_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                base.Query(string.Format(updateVersionSql, "MODEL_SUSPENSION_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                base.Query(string.Format(updateVersionSql, "MODEL_CHART_UDC_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                if (bool.Parse(_ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_use_pm_recalculation"), "false", isEmptyCheck: true)))
                {
                    base.Query(string.Format(updateVersionSql, "MODEL_PMRECALC_MST_SPC"));
                    if (base.ErrorMessage.Length > 0)
                    {
                        bReturn = false;
                        return false;
                    }
                }

                base.Query(string.Format(updateVersionSql, "MODEL_RULE_MST_SPC"));
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }

                sqlBuilder.Clear();
                sqlBuilder.Append(" MERGE INTO MODEL_RULE_OPT_MST_SPC X                                                                                           ");
                sqlBuilder.Append(" USING (SELECT RAWID,VERSION FROM MODEL_RULE_MST_SPC WHERE MODEL_CONFIG_RAWID IN (SELECT RAWID FROM MODEL_CONFIG_MST_SPC_TEMP)) Y   ");
                sqlBuilder.Append(" ON (X.MODEL_RULE_RAWID = Y.RAWID)                                                                                             ");
                sqlBuilder.Append(" WHEN MATCHED THEN                                                                                                             ");
                sqlBuilder.Append("   UPDATE SET X.VERSION = Y.VERSION                                                                                            ");
                base.Query(sqlBuilder.ToString());
                if (base.ErrorMessage.Length > 0)
                {
                    bReturn = false;
                    return false;
                }
            }
            catch (Exception ex)
            {
                base.RollBack();
                bReturn = false;
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }
            finally
            {
                if (!bReturn)
                {
                    base.RollBack();
                    LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { base.ErrorMessage });
                }
            }

            base.Commit();

            return bReturn;
        }
        #endregion
    }
}
