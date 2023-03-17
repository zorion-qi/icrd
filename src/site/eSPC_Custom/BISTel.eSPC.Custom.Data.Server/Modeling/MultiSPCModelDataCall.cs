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

namespace BISTel.eSPC.Custom.Data.Server.Modeling
{
    public class MultiSPCModelDataCall : DataBase
    {
        CommonUtility _ComUtil = new CommonUtility();
        CommonData _commondata = new CommonData();

        public DataSet GetVirtualGroupList(byte[] param)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            DataSet ds = null;

            try
            {
                llstParam.SetSerialData(param);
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

                whereFieldData.Add("vLINE_RAWID", llstParam[Definition.CONDITION_KEY_LINE_RAWID].ToString());
                if (llstParam[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    sb.AppendFormat(" AND MMS.AREA_RAWID In ({0}) ", llstParam[Definition.CONDITION_KEY_AREA_RAWID].ToString());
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

        public DataSet GetRuleNoList(byte[] param)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            DataSet ds = null;

            try
            {
                llstParam.SetSerialData(param);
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

        public DataSet GetRuleInfo(byte[] param)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            DataSet ds = null;

            try
            {
                llstParam.SetSerialData(param);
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

        public DataTable GetModelMstSpc_Multi(byte[] param)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            DataSet dsTemp = null;
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);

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

        public DataTable GetModelConfigMstSpc_Multi(byte[] param)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            DataTable dtReturn = new DataTable();

            try
            {
                llstParam.SetSerialData(param);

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

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_RAWID))
                {
                    var alCodeList = (ArrayList)llstParam[Definition.CONDITION_KEY_MODEL_RAWID];
                    string sCodeList = _commondata.MakeVariablesList(alCodeList);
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

        public DataTable GetModelConfigOptMstSpc_Multi(byte[] param)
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

        public DataTable GetModelContextMstSpc_Multi(byte[] param)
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

        public DataTable GetModelRuleMstSpc_Multi(byte[] param)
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

        public DataTable GetModelRuleOptMstSpc_Multi(byte[] param)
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

                sb.Append("      , A.RULE_OPTION_VALUE                                                                 ");
                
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

        public DataTable GetModelSuspensionMstSpc_Multi(byte[] param)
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

        public DataTable GetConfigPmRecalcMstSpc_Multi(byte[] param)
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

        public byte[] GetDataTableBytes(string method, byte[] param)
        {
            DataTable dt = new DataTable();
            switch(method)
            {
                case "GetModelMstSpc_Multi":
                    dt = GetModelMstSpc_Multi(param);
                    break;
                case "GetModelConfigMstSpc_Multi":
                    dt = GetModelConfigMstSpc_Multi(param);
                    break;
                case "GetModelConfigOptMstSpc_Multi":
                    dt = GetModelConfigOptMstSpc_Multi(param);
                    break;
                case "GetModelContextMstSpc_Multi":
                    dt = GetModelContextMstSpc_Multi(param);
                    break;
                case "GetModelRuleMstSpc_Multi":
                    dt = GetModelRuleMstSpc_Multi(param);
                    break;
                case "GetModelRuleOptMstSpc_Multi":
                    dt = GetModelRuleOptMstSpc_Multi(param);
                    break;
                case "GetModelSuspensionMstSpc_Multi":
                    dt = GetModelSuspensionMstSpc_Multi(param);
                    break;
                case "GetConfigPmRecalcMstSpc_Multi":
                    dt = GetConfigPmRecalcMstSpc_Multi(param);
                    break;
                default:
                    break;
            }

            return GetBinaryFormatDataCompress(dt);
        }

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
    }
}
