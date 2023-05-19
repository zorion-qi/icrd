using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Gauss.Report
{
    public class MultiSPCControlChartDataCall : BISTel.eSPC.Custom.Data.Server.Report.MultiSPCControlChartDataCall
    {
        public override DataSet GetSPCControlChartToDayData(byte[] baData)
        {
            DataSet ds = new DataSet();

            string strSQL = string.Empty;
            string strDataList = string.Empty;
            string strContextList = string.Empty;
            StringBuilder sbSQL = new StringBuilder();

            try
            {
                LinkedList llstData = new LinkedList();
                LinkedList llstCondition = new LinkedList();

                llstData.Add("vPROPERTY", "TEMP_TRX_COL_CNT");
                strSQL = @" SELECT PROPERTY_VALUE
                              FROM CONFIG_PROPERTY_MST_PP
                             WHERE PROPERTY_NAME = :vPROPERTY ";

                DataSet dsTemp = base.Query(strSQL, llstData);

                if (dsTemp != null && dsTemp.Tables != null && dsTemp.Tables[0].Rows.Count > 0)
                {
                    try
                    {
                        int idxTemp = Convert.ToInt32(dsTemp.Tables[0].Rows[0][0].ToString());

                        if (idxTemp > 1)
                        {
                            strDataList = " , DTTS.DATA_LIST";
                            strContextList = " , DTTS.CONTEXT_LIST";

                            for (int i = 1; i < idxTemp; i++)
                            {
                                strDataList += " , DTTS.DATA_LIST" + i.ToString();
                                strContextList += " , DTTS.CONTEXT_LIST" + i.ToString();
                            }
                        }
                        else
                        {
                            strDataList = " , DTTS.DATA_LIST ";
                            strContextList = " , DTTS.CONTEXT_LIST ";
                        }

                    }
                    catch
                    {
                        strDataList = " , DTTS.DATA_LIST";
                        strContextList = " , DTTS.CONTEXT_LIST";
                    }
                }
                else
                {
                    strDataList = " , DTTS.DATA_LIST ";
                    strContextList = " , DTTS.CONTEXT_LIST ";
                }

                llstData.Clear();
                strSQL = "";

                llstData.SetSerialData(baData);

                strSQL =
                    @"  SELECT DISTINCT TABLE_NAME
                          FROM MY_TABLES
                         WHERE TABLE_NAME IN (SELECT 'DATA_TEMP_TRX_SPC' AS TABLE_NAME FROM SYS_DUMMY
                                              UNION
                                              SELECT DISTINCT C.PROPERTY_VALUE AS TABLE_NAME
                                                FROM CONFIG_MST_PP A
                                                     INNER JOIN CONFIG_CLASS_MST_PP B
                                                         ON A.RAWID = B.CONFIG_RAWID
                                                     INNER JOIN CONFIG_PROPERTY_MST_PP C
                                                         ON B.RAWID = C.CONFIG_CLASS_RAWID
                                                        AND C.PROPERTY_NAME = 'SPC_TMP_TABLE' 
                                                     INNER JOIN FRAMEWORK_CONFIG_LNK_PP D
                                                         ON A.RAWID = D.CONFIG_RAWID
                                                        AND B.RAWID = D.CONFIG_CLASS_RAWID
                                               WHERE A.ITEM_TYPE     = 'APPLICATION'
                                                 AND A.ITEM_NAME     = 'SPC' )
                        ORDER BY TABLE_NAME ASC ";

                ds = base.Query(strSQL);



                if (ds != null && ds.Tables.Count > 0)
                {                   
                    strSQL =
                        @"  SELECT MMS.SPC_MODEL_NAME
                                    , TO_CHAR(DTTS.SPC_DATA_DTTS, 'yyyy-MM-dd') AS WORKDATE
                                    , MCMS.RAWID AS MODEL_CONFIG_RAWID
                                    , MCMS.PARAM_ALIAS
                                    , COALESCE(MCMS.COMPLEX_YN, 'N') AS COMPLEX_YN
                                    , MCMS.MAIN_YN
                                    , MCOMS.DEFAULT_CHART_LIST
                                    , COALESCE(MCOMS.RESTRICT_SAMPLE_DAYS, 0)  AS RESTRICT_SAMPLE_DAYS
                                    , COALESCE(MCOMS.RESTRICT_SAMPLE_COUNT, 0) AS RESTRICT_SAMPLE_COUNT
                                    , COALESCE(MCOMS.RESTRICT_SAMPLE_HOURS, 0) AS RESTRICT_SAMPLE_HOURS
                                    , DTTS.SPC_DATA_DTTS AS TIME
                                    {0} 
                                    {1}
                                    , AMP.AREA
                                    , COALESCE(DTTS.TOGGLE_YN, 'N') AS TOGGLE_YN
                                FROM (   ";

                    sbSQL.Append(strSQL);
                    

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {

                        if (i == 0)
                        {
                            sbSQL.Append(" SELECT DTTS.MODEL_CONFIG_RAWID                ");
                            sbSQL.Append("      , DTTS.SPC_DATA_DTTS                     ");
                            sbSQL.Append("      {0}                                      ");
                            sbSQL.Append("      {1}                                      ");
                            sbSQL.Append("      , COALESCE (DTTS.TOGGLE_YN, 'N') AS TOGGLE_YN ");

                            sbSQL.Append(string.Format(" FROM {0} DTTS ", ds.Tables[0].Rows[i][Definition.CONDITION_KEY_TABLE_NAME].ToString()));
                            strSQL = @" WHERE DTTS.SPC_DATA_DTTS >= TO_TIMESTAMP(:vSTART_DTTS_" + i + @", 'yyyy-MM-dd HH24:MI:SS.FF3') 
                                          AND DTTS.SPC_DATA_DTTS <= TO_TIMESTAMP(:vEND_DTTS_" + i + @",   'yyyy-MM-dd HH24:MI:SS.FF3') ";
                            sbSQL.Append(strSQL);

                            llstCondition.Add("vSTART_DTTS_" + i, llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                            llstCondition.Add("vEND_DTTS_" + i, llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());
                            if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID] != null)
                            {
                                if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString().Split(',').Length > 1)
                                {
                                    sbSQL.Append(string.Format(" AND DTTS.MODEL_CONFIG_RAWID  IN ({0})", llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString()));
                                }
                                else
                                {
                                    sbSQL.Append(" AND DTTS.MODEL_CONFIG_RAWID  = :vMODEL_CONFIG_RAWID_" + i);
                                    llstCondition.Add("vMODEL_CONFIG_RAWID_" + i, llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString());
                                }
                            }


                        }
                        else
                        {
                            sbSQL.Append(" UNION ALL ");
                            sbSQL.Append(" SELECT DTTS.MODEL_CONFIG_RAWID                ");
                            sbSQL.Append("      , DTTS.SPC_DATA_DTTS                     ");
                            sbSQL.Append("      {0}                                      ");
                            sbSQL.Append("      {1}                                      ");
                            sbSQL.Append("      , COALESCE (DTTS.TOGGLE_YN, 'N') AS TOGGLE_YN ");

                            sbSQL.Append(string.Format(" FROM {0} DTTS ", ds.Tables[0].Rows[i][Definition.CONDITION_KEY_TABLE_NAME].ToString()));
                            strSQL = @" WHERE DTTS.SPC_DATA_DTTS >= TO_TIMESTAMP(:vSTART_DTTS_" + i + @", 'yyyy-MM-dd HH24:MI:SS.FF3') 
                                          AND DTTS.SPC_DATA_DTTS <= TO_TIMESTAMP(:vEND_DTTS_" + i + @",   'yyyy-MM-dd HH24:MI:SS.FF3') ";
                            sbSQL.Append(strSQL);

                            llstCondition.Add("START_DTTS_" + i, llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                            llstCondition.Add("END_DTTS_" + i, llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());

                            if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID] != null)
                            {
                                if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString().Split(',').Length > 1)
                                {
                                    sbSQL.Append(string.Format(" AND DTTS.MODEL_CONFIG_RAWID  IN ({0})", llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString()));
                                }
                                else
                                {
                                    sbSQL.Append(" AND DTTS.MODEL_CONFIG_RAWID  = :vMODEL_CONFIG_RAWID_" + i);
                                    llstCondition.Add("vMODEL_CONFIG_RAWID_" + i, llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString());
                                }
                            }
                        }

                    }
                    sbSQL.Append(" ) DTTS ");

                    strSQL = @" JOIN MODEL_CONFIG_MST_SPC MCMS
                                  ON DTTS.MODEL_CONFIG_RAWID = MCMS.RAWID
                                JOIN MODEL_CONFIG_OPT_MST_SPC MCOMS                     
                                  ON MCOMS.MODEL_CONFIG_RAWID = MCMS.RAWID
                                JOIN MODEL_MST_SPC MMS 
                                  ON MCMS.MODEL_RAWID=MMS.RAWID
                                JOIN AREA_MST_PP AMP
                                  ON MMS.AREA_RAWID=AMP.RAWID ";

                    sbSQL.Append(strSQL);

                    ds = base.Query(string.Format(sbSQL.ToString(), strContextList, strDataList), llstCondition);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }


        public override DataSet GetSPCChartViewSumTempData(byte[] baData)
        {
            DataSet ds = new DataSet();

            string strSQL = string.Empty;
            StringBuilder sbSQL = new StringBuilder();

            try
            {
                LinkedList llstData = new LinkedList();
                LinkedList llstCondition = new LinkedList();
                llstData.SetSerialData(baData);

                strSQL =
                    @"  SELECT DISTINCT TABLE_NAME
                          FROM MY_TABLES
                         WHERE TABLE_NAME IN (SELECT 'DATA_SUM_TMP_TRX_SPC' AS TABLE_NAME FROM SYS_DUMMY
                                              UNION
                                              SELECT DISTINCT C.PROPERTY_VALUE AS TABLE_NAME
                                                FROM CONFIG_MST_PP A
                                                     INNER JOIN CONFIG_CLASS_MST_PP B
                                                         ON A.RAWID = B.CONFIG_RAWID
                                                     INNER JOIN CONFIG_PROPERTY_MST_PP C
                                                         ON B.RAWID = C.CONFIG_CLASS_RAWID
                                                        AND C.PROPERTY_NAME = 'SPC_SUM_TMP_TABLE'
                                                     INNER JOIN FRAMEWORK_CONFIG_LNK_PP D
                                                         ON A.RAWID = D.CONFIG_RAWID
                                                        AND B.RAWID = D.CONFIG_CLASS_RAWID
                                               WHERE A.ITEM_TYPE = 'APPLICATION'
                                                 AND A.ITEM_NAME = 'SPC')
                        ORDER BY TABLE_NAME ASC ";

                ds = base.Query(strSQL);

                if (ds != null && ds.Tables.Count > 0)
                {
                    
                    strSQL =
                        @"  SELECT MMS.SPC_MODEL_NAME
                                    , TO_CHAR(DSTTS.SPC_DATA_DTTS, 'yyyy-MM-dd') AS WORKDATE
                                    , MCMS.RAWID AS MODEL_CONFIG_RAWID
                                    , MCMS.PARAM_ALIAS
                                    , COALESCE(MCMS.COMPLEX_YN, 'N') AS COMPLEX_YN
                                    , MCMS.MAIN_YN
                                    , MCOMS.DEFAULT_CHART_LIST
                                    , COALESCE(MCOMS.RESTRICT_SAMPLE_DAYS, 0)  AS RESTRICT_SAMPLE_DAYS
                                    , COALESCE(MCOMS.RESTRICT_SAMPLE_COUNT, 0) AS RESTRICT_SAMPLE_COUNT
                                    , COALESCE(MCOMS.RESTRICT_SAMPLE_HOURS, 0) AS RESTRICT_SAMPLE_HOURS
                                    , DSTTS.SPC_DATA_DTTS AS TIME
                                    , DSTTS.CONTEXT_LIST
                                    , DSTTS.PARAM_VALUE DATA_LIST
                                    , DSTTS.RAW_OCAP_LIST RAW_OCAP_LIST
                                    , AMP.AREA
                                    , '' AS TOGGLE_YN
                                    , '' AS OCAP_RAWID
                            FROM ( ";

                    sbSQL.Append(strSQL);
                    

                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        if (i == 0)
                        {
                            sbSQL.Append(" SELECT MODEL_CONFIG_RAWID ");
                            sbSQL.Append("      , SPC_DATA_DTTS      ");
                            sbSQL.Append("      , CONTEXT_LIST       ");
                            sbSQL.Append("      , PARAM_VALUE        ");
                            sbSQL.Append("      , RAW_OCAP_LIST      ");

                            sbSQL.Append(string.Format(" FROM {0} ", ds.Tables[0].Rows[i][Definition.CONDITION_KEY_TABLE_NAME].ToString()));
                            strSQL = @" WHERE SPC_DATA_DTTS >= TO_TIMESTAMP(:vSTART_DTTS_" + i + @", 'yyyy-MM-dd HH24:MI:SS.FF3') 
                                          AND SPC_DATA_DTTS <= TO_TIMESTAMP(:vEND_DTTS_" + i + @",   'yyyy-MM-dd HH24:MI:SS.FF3') ";
                            sbSQL.Append(strSQL);

                            llstCondition.Add("vSTART_DTTS_" + i, llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                            llstCondition.Add("vEND_DTTS_" + i, llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());

                            if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID] != null)
                            {
                                if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString().Split(',').Length > 1)
                                {
                                    sbSQL.Append(string.Format(" AND MODEL_CONFIG_RAWID  IN ({0})", llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString()));
                                }
                                else
                                {
                                    sbSQL.Append(" AND MODEL_CONFIG_RAWID  = :vMODEL_CONFIG_RAWID_" + i);
                                    llstCondition.Add("vMODEL_CONFIG_RAWID_" + i, llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString());
                                }
                            }

                        }
                        else
                        {
                            sbSQL.Append(" UNION ALL ");
                            sbSQL.Append(" SELECT MODEL_CONFIG_RAWID ");
                            sbSQL.Append("      , SPC_DATA_DTTS      ");
                            sbSQL.Append("      , CONTEXT_LIST       ");
                            sbSQL.Append("      , PARAM_VALUE        ");
                            sbSQL.Append("      , RAW_OCAP_LIST      ");

                            sbSQL.Append(string.Format(" FROM {0} ", ds.Tables[0].Rows[i][Definition.CONDITION_KEY_TABLE_NAME].ToString()));
                            strSQL = @" WHERE SPC_DATA_DTTS >= TO_TIMESTAMP(:vSTART_DTTS_" + i + @", 'yyyy-MM-dd HH24:MI:SS.FF3') 
                                          AND SPC_DATA_DTTS <= TO_TIMESTAMP(:vEND_DTTS_" + i + @",   'yyyy-MM-dd HH24:MI:SS.FF3')  ";
                            sbSQL.Append(strSQL);

                            llstCondition.Add("vSTART_DTTS_" + i, llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                            llstCondition.Add("vEND_DTTS_" + i, llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());
                            if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID] != null)
                            {
                                if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString().Split(',').Length > 1)
                                {
                                    sbSQL.Append(string.Format(" AND MODEL_CONFIG_RAWID  IN ({0})", llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString()));
                                }
                                else
                                {
                                    sbSQL.Append(" AND MODEL_CONFIG_RAWID  = :vMODEL_CONFIG_RAWID_" + i);
                                    llstCondition.Add("vMODEL_CONFIG_RAWID_" + i, llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString());
                                }
                            }

                        }

                    }
                    sbSQL.Append(") DSTTS ");

                    strSQL = @" JOIN MODEL_CONFIG_MST_SPC MCMS
                                  ON DSTTS.MODEL_CONFIG_RAWID = MCMS.RAWID
                                JOIN MODEL_CONFIG_OPT_MST_SPC MCOMS                     
                                  ON MCOMS.MODEL_CONFIG_RAWID = MCMS.RAWID
                                JOIN MODEL_MST_SPC MMS 
                                  ON MCMS.MODEL_RAWID=MMS.RAWID
                                JOIN AREA_MST_PP AMP
                                  ON MMS.AREA_RAWID=AMP.RAWID ";

                    sbSQL.Append(strSQL);

                    ds = base.Query(sbSQL.ToString(), llstCondition);
                }

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

    }
}
