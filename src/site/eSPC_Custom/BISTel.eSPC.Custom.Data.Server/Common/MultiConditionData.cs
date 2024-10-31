using BISTel.eSPC.Common;
//using BISTel.eSPC.Data.Server.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Common
{
    public class MultiConditionData : DataBase
    {
        CommonData _commondata = new CommonData();
        public MultiConditionData()
            : base("ESPC_CUSTOM")
        {
        }

        public MultiConditionData(string dbName)
            : base("ESPC_CUSTOM")
        {
        }

        public DataSet GetSPCContextList_Multi(byte[] baData)
        {
            DataSet ds = null;

            try
            {
                LinkedList llstData = new LinkedList();
                llstData.SetSerialData(baData);

                bool useComma = false;

                if (llstData[Definition.VARIABLE_USE_COMMA] is bool)
                    useComma = (bool)llstData[Definition.VARIABLE_USE_COMMA];

                string sWhere = "";

                LinkedList whereFieldData = new LinkedList();

                StringBuilder sb = new StringBuilder();
                sb.Append(" SELECT DISTINCT                                                                ");
                sb.Append("        MCMS.MODEL_RAWID                                                        ");
                sb.Append("      , MMS.SPC_MODEL_NAME                                                      ");
                sb.Append("      , MMS.AREA_RAWID                                                          ");
                sb.Append("      , AMP.AREA                                                                ");
                sb.Append("      , MMS.EQP_MODEL                                                           ");
                sb.Append("      , MCMS.PARAM_ALIAS                                                        ");
                sb.Append("      , MCMS.MAIN_YN                                                            ");
                sb.Append("      , MCTMS.MODEL_CONFIG_RAWID                                                ");
                sb.Append("      , CASE WHEN COALESCE(CC.NAME, '') = '' THEN MCTMS.CONTEXT_KEY ELSE CC.NAME END AS CONTEXT_KEY ");

                if (useComma)
                {
                    sb.Append(" , REPLACE(MCTMS.CONTEXT_VALUE, ';', ',') CONTEXT_VALUE  ");
                }
                else
                {
                    sb.Append(" , MCTMS.CONTEXT_VALUE   ");
                }

                sb.Append("               , COALESCE(MCTMS.KEY_ORDER, 0) AS KEY_ORDER              ");
                sb.Append("               , MCOMS.RESTRICT_SAMPLE_DAYS                        ");
                sb.Append("               , MCOMS.DEFAULT_CHART_LIST                          ");
                sb.Append("   FROM MODEL_MST_SPC                 MMS                          ");
                sb.Append("        JOIN MODEL_CONFIG_MST_SPC     MCMS                         ");
                sb.Append("          ON MCMS.MODEL_RAWID = MMS.RAWID                          ");

                if (llstData[Definition.DynamicCondition_Condition_key.SPC_MODEL_RAWID] != null)
                {
                    //sWhere += " AND MCMS.MODEL_RAWID = :vSPC_MODEL_RAWID";
                    //whereFieldData.Add("vSPC_MODEL_RAWID", llstData[Definition.DynamicCondition_Condition_key.SPC_MODEL_RAWID].ToString());

                    ArrayList arrRawIds = new ArrayList(((string)llstData[Definition.DynamicCondition_Condition_key.SPC_MODEL_RAWID]).Split(','));
                    string spcModelList = _commondata.MakeVariablesList(arrRawIds);
                    sWhere += string.Format(" AND MCMS.MODEL_RAWID in ({0})", spcModelList);
                }


                if (llstData[Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD] != null)
                {
                    sWhere += " AND MCMS.PARAM_TYPE_CD = :vPARAM_TYPE_CD";
                    whereFieldData.Add("vPARAM_TYPE_CD", llstData[Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD].ToString());
                }


                if (llstData[Definition.DynamicCondition_Condition_key.PARAM_ALIAS] != null)
                {
                    sWhere += " AND MCMS.PARAM_ALIAS = :vPARAM_ALIAS";
                    whereFieldData.Add("vPARAM_ALIAS", llstData[Definition.DynamicCondition_Condition_key.PARAM_ALIAS].ToString());

                }

                if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID] != null)
                {
                    sWhere += " AND MCMS.RAWID = :vMODEL_CONFIG_RAWID";
                    whereFieldData.Add("vMODEL_CONFIG_RAWID", llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString());
                }

                sb.Append(string.Format("{0} ", sWhere));
                sWhere = "";

                sb.Append("        JOIN MODEL_CONTEXT_MST_SPC    MCTMS                        ");
                sb.Append("          ON MCTMS.MODEL_CONFIG_RAWID = MCMS.RAWID                 ");

                if (llstData[Definition.DynamicCondition_Condition_key.CONTEXT_KEY] != null)
                {
                    sWhere += string.Format(@"  AND MCTMS.MODEL_CONFIG_RAWID IN (SELECT MODEL_CONFIG_RAWID 
                                                                                   FROM MODEL_CONTEXT_MST_SPC
                                                                                  WHERE CONTEXT_KEY   ='{0}' 
                                                                                    AND CONTEXT_VALUE ='{1}') "
                                 , llstData[Definition.DynamicCondition_Condition_key.CONTEXT_KEY].ToString()
                                 , llstData[Definition.DynamicCondition_Condition_key.CONTEXT_VALUE].ToString()
                                 );
                }
                sb.Append(string.Format("{0} ", sWhere));
                sWhere = "";

                sb.Append("        JOIN MODEL_CONFIG_OPT_MST_SPC MCOMS                        ");
                sb.Append("          ON MCOMS.MODEL_CONFIG_RAWID = MCMS.RAWID                 ");
                sb.Append("        JOIN AREA_MST_PP AMP                                       ");
                sb.Append("          ON AMP.RAWID = MMS.AREA_RAWID                            ");
                sb.Append("        LEFT OUTER JOIN (   SELECT CODE                            ");
                sb.Append("                      , NAME                                       ");
                sb.Append("                   FROM CODE_MST_PP                                ");
                sb.Append("                  WHERE CATEGORY = 'CONTEXT_TYPE'                  ");
                sb.Append("                 UNION                                             ");
                sb.Append("                 SELECT CODE                                       ");
                sb.Append("                      , NAME                                       ");
                sb.Append("                   FROM CODE_MST_PP                                ");
                sb.Append("                  WHERE CATEGORY = 'SPC_CONTEXT_TYPE'              ");
                sb.Append("             ) CC                                                  ");
                sb.Append("          ON CC.CODE = MCTMS.CONTEXT_KEY                           ");
                sb.Append("  WHERE 1 = 1                                                      ");

                if (llstData[Definition.DynamicCondition_Condition_key.LINE_RAWID] != null)
                {
                    sWhere += " AND MMS.LOCATION_RAWID = :vLINE_RAWID";
                    whereFieldData.Add("vLINE_RAWID", llstData[Definition.DynamicCondition_Condition_key.LINE_RAWID].ToString());
                }


                if (llstData[Definition.DynamicCondition_Condition_key.AREA_RAWID] != null)
                {
                    sWhere += string.Format(" AND MMS.AREA_RAWID IN ({0}) ", llstData[Definition.DynamicCondition_Condition_key.AREA_RAWID].ToString());
                }


                if (llstData[Definition.DynamicCondition_Condition_key.EQP_MODEL] != null)
                {
                    sWhere += string.Format(" AND MMS.EQP_MODEL IN ({0}) ", llstData[Definition.DynamicCondition_Condition_key.EQP_MODEL].ToString());
                }

                sb.Append(string.Format("{0} ", sWhere));

                sb.Append(" ORDER BY MMS.SPC_MODEL_NAME                                       ");
                sb.Append("        , COALESCE(MCTMS.KEY_ORDER, 0)                                  ");
                sb.Append("        , CASE WHEN COALESCE(CC.NAME, '') = '' THEN MCTMS.CONTEXT_KEY ELSE CC.NAME END ");
                sb.Append("        , MCTMS.CONTEXT_VALUE                                      ");


                ds = base.Query(sb.ToString(), whereFieldData);
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            return ds;
        }

        
        public DataSet GetOperationID(byte[] baData)
        {
            DataSet ds = new DataSet();
            DataSet dstemp = new DataSet();
            string strSQL = string.Empty;
            string strWhere = string.Empty;
            CommonData commondata = new CommonData();
            int DescriptionCount = 0;

            try
            {
                LinkedList llstData = new LinkedList();
                LinkedList llstCondition = new LinkedList();
                llstData.SetSerialData(baData);

                dstemp = commondata.GetTableSchemaInfo("OPERATION_ID");

                //table이 없을 때
                if (dstemp.Tables[0].Rows.Count == 0)
                {
                    strSQL = @" SELECT '' AS OPERATION_ID
                                     , '' AS DESCRIPTION  
                                  FROM SYS_DUMMY ";
                    ds = base.Query(strSQL);
                }
                else
                {
                    foreach (DataRow dr in dstemp.Tables[0].Rows)
                    {
                        if (dr["COLUMN_NAME"].ToString() == Definition.DynamicCondition_Condition_key.CODE_DESCRIPTION)
                        {
                            DescriptionCount++;
                        }
                    }
                    //table도 있고 description column도 있을 때
                    if (DescriptionCount > 0)
                    {
                        if (llstData[Definition.DynamicCondition_Condition_key.OPERATION_TYPE] != null)
                        {
                            llstCondition.Add("vOPERATION_TYPE", llstData[Definition.DynamicCondition_Condition_key.OPERATION_TYPE].ToString());
                            strWhere = " AND OPERATION_TYPE = :vOPERATION_TYPE";
                        }

                        if (llstData[Definition.DynamicCondition_Condition_key.OPERATION_ID] != null)
                        {
                            llstCondition.Add("vOPERATION_ID", llstData[Definition.DynamicCondition_Condition_key.OPERATION_ID].ToString());
                            strWhere = " AND OPERATION_ID = :vOPERATION_ID";
                        }

                        if (llstData.Contains(Definition.CONDITION_KEY_SEARCH_OPERATION_ID))
                        {
                            string sOperationID = llstData[Definition.CONDITION_KEY_SEARCH_OPERATION_ID].ToString();
                            strWhere += string.Format(" AND (OPERATION_ID LIKE '%{0}%' OR DESCRIPTION LIKE '%{1}%')", sOperationID, sOperationID);
                        }


                        strSQL =
                            @" SELECT OPERATION_ID
                                    , OPERATION_ID||' '||DESCRIPTION AS DESCRIPTION
                                 FROM OPERATION_ID
                                WHERE 1=1
                                {0}
                            ORDER BY OPERATION_ID ";

                        ds = base.Query(string.Format(strSQL, strWhere), llstCondition);
                    }
                    //table은 있는데 description column 없을 때
                    else
                    {
                        if (llstData[Definition.DynamicCondition_Condition_key.OPERATION_TYPE] != null)
                        {
                            llstCondition.Add("vOPERATION_TYPE", llstData[Definition.DynamicCondition_Condition_key.OPERATION_TYPE].ToString());
                            strWhere = " AND OPERATION_TYPE = :vOPERATION_TYPE";
                        }

                        if (llstData[Definition.DynamicCondition_Condition_key.OPERATION_ID] != null)
                        {
                            llstCondition.Add("vOPERATION_ID", llstData[Definition.DynamicCondition_Condition_key.OPERATION_ID].ToString());
                            strWhere = " AND OPERATION_ID = :vOPERATION_ID";
                        }

                        if (llstData.Contains(Definition.CONDITION_KEY_SEARCH_OPERATION_ID))
                        {
                            string sOperationID = llstData[Definition.CONDITION_KEY_SEARCH_OPERATION_ID].ToString();
                            strWhere += string.Format(" AND (OPERATION_ID like '%{0}%' or DESCRIPTION like '%{1}%')", sOperationID, sOperationID);
                        }

                        strSQL = @" SELECT OPERATION_ID
                                         , OPERATION_ID||' '||'-'  AS DESCRIPTION
                                      FROM OPERATION_ID
                                     WHERE 1=1
                                       {0}
                                 ORDER BY OPERATION_ID ";

                        ds = base.Query(string.Format(strSQL, strWhere), llstCondition);
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

        public DataSet GetSPCModel(byte[] baData)
        {
            DataSet ds = null;

            try
            {
                LinkedList llstData = new LinkedList();
                llstData.SetSerialData(baData);

                LinkedList whereFieldData = new LinkedList();

                StringBuilder sbQuery = new StringBuilder();
                sbQuery.Append(" SELECT                                                            ");
                sbQuery.Append("       DISTINCT MMS.RAWID                                          ");
                sbQuery.Append("              , MMS.SPC_MODEL_NAME                                 ");
                sbQuery.Append("              , MMS.LOCATION_RAWID                                 ");
                sbQuery.Append("              , MMS.AREA_RAWID                                     ");
                sbQuery.Append("              , MMS.DESCRIPTION                                    ");
                sbQuery.Append("              , MMS.EQP_MODEL                                      ");
                sbQuery.Append("              , MMS.GROUP_RAWID                                    ");
                sbQuery.Append("              , MCMS.CHART_MODE_CD                                 ");
                sbQuery.Append("              , MCMS.CHART_MODE                                    ");
                sbQuery.Append("   FROM MODEL_MST_SPC MMS                                          ");
                sbQuery.Append("      , (SELECT MODEL_RAWID                                        ");
                sbQuery.Append("              , COALESCE(CHART_MODE_CD, 'NOT DEFINED') AS CHART_MODE_CD ");
                sbQuery.Append("              , COALESCE(NAME, 'NOT DEFINED') AS CHART_MODE             ");
                sbQuery.Append("              , PARAM_TYPE_CD                                      ");
                sbQuery.Append("           FROM MODEL_CONFIG_MST_SPC A                             ");
                sbQuery.Append("                LEFT OUTER JOIN                                    ");
                sbQuery.Append("                    CODE_MST_PP B                                  ");
                sbQuery.Append("                ON B.CODE     = A.CHART_MODE_CD                    ");
                sbQuery.Append("               AND B.CATEGORY = 'SPC_CHART_MODE'                   ");
                sbQuery.Append("          WHERE A.MAIN_YN = 'Y') MCMS                              ");
                sbQuery.Append("  WHERE MMS.RAWID          = MCMS.MODEL_RAWID                      ");
                sbQuery.Append("    AND MMS.LOCATION_RAWID = :vLINE_RAWID                          ");

                whereFieldData.Add("vLINE_RAWID", llstData[Definition.CONDITION_KEY_LINE_RAWID].ToString());

                if (llstData[Definition.CONDITION_KEY_AREA_RAWID] != null)
                {
                    sbQuery.AppendFormat(" AND MMS.AREA_RAWID In ({0}) ", llstData[Definition.CONDITION_KEY_AREA_RAWID].ToString());
                }

                if (llstData[Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD] != null)
                {
                    sbQuery.AppendFormat(" AND MCMS.PARAM_TYPE_CD NOT IN ('{0}')", llstData[Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD].ToString());
                }

                if (llstData["FILTER"] != null)
                {
                    if (llstData["FILTER"].ToString().Trim().Length > 0)
                    {
                        sbQuery.AppendFormat(" AND UPPER(MMS.SPC_MODEL_NAME) LIKE '%{0}%' ESCAPE '\\' ", llstData["FILTER"].ToString().ToUpper().Replace("_", "\\_"));
                    }
                }

                if (llstData[Definition.CONDITION_KEY_EQP_MODEL] != null)
                {
                    string sEQPModel = llstData[Definition.CONDITION_KEY_EQP_MODEL].ToString();
                    if (sEQPModel.Length > 0 && sEQPModel.Replace("'", "").Length > 0)
                    {
                        sbQuery.AppendFormat(" AND MMS.EQP_MODEL IN ({0}) ", sEQPModel);
                    }
                }
                sbQuery.Append(" ORDER BY MMS.SPC_MODEL_NAME ASC ");
                ds = base.Query(sbQuery.ToString(), whereFieldData);
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            return ds;
        }

        public DataSet GetGroupList(byte[] param, bool isATT = false)
        {
            DataSet dsResult = null;
            LinkedList llParam = new LinkedList();
            llParam.SetSerialData(param);

            LinkedList llWhereField = new LinkedList();
            llWhereField.Add("vLOCATION_RAWID", llParam[COLUMN.LINE_RAWID].ToString());
            llWhereField.Add("vAREA_RAWID", llParam[COLUMN.AREA_RAWID].ToString());

            //ATT에 따른 처리 by KBLEE, Start
            string modelGroupMstTblName = string.Empty;

            if (isATT)
            {
                modelGroupMstTblName = TABLE.MODEL_GROUP_ATT_MST_SPC;
            }
            else
            {
                modelGroupMstTblName = TABLE.MODEL_GROUP_MST_SPC;
            }
            //ATT에 따른 처리 by KBLEE, End

            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(" SELECT RAWID                             ");
                sb.Append("      , LOCATION_RAWID                    ");
                sb.Append("      , AREA_RAWID                        ");
                sb.Append("      , EQP_MODEL                         ");
                sb.Append("      , GROUP_NAME                        ");
                sb.Append("   FROM " + modelGroupMstTblName);
                sb.Append("  WHERE LOCATION_RAWID = :vLOCATION_RAWID ");
                sb.Append("    AND AREA_RAWID     = :vAREA_RAWID     ");

                if (llParam.Contains(COLUMN.EQP_MODEL))
                {
                    sb.Append(" AND EQP_MODEL =:vEQP_MODEL ");
                    llWhereField.Add("vEQP_MODEL", llParam[COLUMN.EQP_MODEL].ToString().Replace("'", string.Empty));
                }

                sb.Append(" ORDER BY GROUP_NAME ASC ");

                dsResult = base.Query(sb.ToString(), llWhereField);
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            return dsResult;
        }

        public DataSet GetSPCModelOfLines(string[] lineRawid, string[] areaRawid, string eqpModelName, string paramTypeCD, string filterValue)
        {
            DataSet ds = null;

            try
            {
                if (lineRawid.Length == 0 || areaRawid.Length == 0
                    || lineRawid.Length != areaRawid.Length)
                    return null;

                StringBuilder sb = new StringBuilder();
                sb.Append(" SELECT                                                            ");
                sb.Append("       DISTINCT MMS.RAWID                                          ");
                sb.Append("              , MMS.SPC_MODEL_NAME                                 ");
                sb.Append("              , MMS.LOCATION_RAWID                                 ");
                sb.Append("              , MMS.AREA_RAWID                                     ");
                sb.Append("              , MMS.DESCRIPTION                                    ");
                sb.Append("              , MMS.EQP_MODEL                                      ");
                sb.Append("              , MMS.GROUP_RAWID                                    ");
                sb.Append("              , MCMS.CHART_MODE_CD                                 ");
                sb.Append("              , MCMS.CHART_MODE                                    ");
                sb.Append("   FROM MODEL_MST_SPC MMS                                          ");
                sb.Append("      , (SELECT MODEL_RAWID                                        ");
                sb.Append("              , COALESCE(CHART_MODE_CD, 'NOT DEFINED') AS CHART_MODE_CD ");
                sb.Append("              , COALESCE(NAME, 'NOT DEFINED') AS CHART_MODE             ");
                sb.Append("           FROM     MODEL_CONFIG_MST_SPC A                         ");
                sb.Append("                LEFT OUTER JOIN                                    ");
                sb.Append("                    CODE_MST_PP B                                  ");
                sb.Append("                ON A.CHART_MODE_CD = B.CODE                        ");
                sb.Append("               AND B.CATEGORY = 'SPC_CHART_MODE'                   ");
                sb.Append("          WHERE A.MAIN_YN = 'Y') MCMS                              ");
                sb.Append("  WHERE MMS.RAWID = MCMS.MODEL_RAWID                               ");
                sb.Append("    AND (                                                          ");

                for (int i = 0; i < lineRawid.Length; i++)
                {
                    if (i != 0)
                        sb.Append("OR ");
                    sb.Append("(MMS.LOCATION_RAWID = '" + lineRawid[i] + "' AND MMS.AREA_RAWID = '" + areaRawid[i] + "')");
                }
                sb.Append(")");

                if (!string.IsNullOrEmpty(filterValue))
                {
                    sb.AppendFormat(" AND UPPER(MMS.SPC_MODEL_NAME) LIKE '%{0}%' ESCAPE '\\' ", filterValue.ToUpper().Replace("_", "\\_"));
                }

                if (!string.IsNullOrEmpty(eqpModelName))
                {
                    sb.AppendFormat(" AND MMS.EQP_MODEL IN ({0}) ", eqpModelName);
                }
                sb.Append(" ORDER BY MMS.SPC_MODEL_NAME ASC ");
                ds = base.Query(sb.ToString());
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            return ds;
        }

    }
}
