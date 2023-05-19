using BISTel.eSPC.Common;
using BISTel.eSPC.Data.Server.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Report
{
    public class MultiSPCControlChartDataCall : DataBase
    {
        public MultiSPCControlChartDataCall()
            : base("ESPC_CUSTOM")
        {
        }

        public MultiSPCControlChartDataCall(string dbName)
            : base("ESPC_CUSTOM")
        {
        }

        CommonData _commondata = new CommonData();
        public virtual DataSet GetSPCControlChartToDayData(byte[] baData)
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
                          FROM USER_TABLES
                         WHERE TABLE_NAME IN (SELECT 'DATA_TEMP_TRX_SPC' AS TABLE_NAME FROM DUAL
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
                        @"  SELECT 
                                       MMS.SPC_MODEL_NAME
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

        public DataSet GetSPCControlChartData2(byte[] baData, bool isATT)
        {
            DataSet ds = new DataSet();

            string strWhere = string.Empty;
            string strWhere2 = string.Empty;
            string strWhere3 = string.Empty;
            string strSQL = string.Empty;

            try
            {
                LinkedList llstData = new LinkedList();
                LinkedList llstCondition = new LinkedList();
                llstData.SetSerialData(baData);

                if (isATT)
                {
                    strSQL =
                        @"  SELECT DTS.RAWID
                                 , MMS.SPC_MODEL_NAME
                                 , TO_CHAR(DTS.SPC_START_DTTS, 'yyyy-MM-dd') AS WORKDATE
                                 , MCMS.RAWID AS MODEL_CONFIG_RAWID
                                 , MCMS.PARAM_ALIAS
                                 , MCMS.MAIN_YN
                                 , MCOMS.DEFAULT_CHART_LIST
                                 , COALESCE(MCOMS.RESTRICT_SAMPLE_DAYS, 0)  AS RESTRICT_SAMPLE_DAYS
                                 , COALESCE(MCOMS.RESTRICT_SAMPLE_COUNT, 0) AS RESTRICT_SAMPLE_COUNT
                                 , COALESCE(MCOMS.RESTRICT_SAMPLE_HOURS, 0) AS RESTRICT_SAMPLE_HOURS
                                 , AMP.AREA
                                 , DTS.FILE_DATA
                                 , DTS.TOGGLE
                                 , DTS.TOGGLE1
                                 , DTS.TOGGLE2
                                 , DTS.TOGGLE3
                                 , DTS.TOGGLE4
                                 , DTS.TOGGLE5
                              FROM MODEL_CONFIG_ATT_MST_SPC MCMS
                                   JOIN MODEL_ATT_MST_SPC MMS
                                     ON MCMS.MODEL_RAWID = MMS.RAWID
                                   JOIN MODEL_CONFIG_OPT_ATT_MST_SPC MCOMS
                                     ON MCOMS.MODEL_CONFIG_RAWID = MCMS.RAWID
                                   JOIN DATA_TRX_SPC DTS
                                     ON MCMS.RAWID = DTS.MODEL_CONFIG_RAWID
                                     AND ((DTS.SPC_START_DTTS >= TO_TIMESTAMP(:vSTART_DTTS_1, 'yyyy-MM-dd HH24:MI:SS.FF3')
                                        AND DTS.SPC_START_DTTS <= TO_TIMESTAMP(:vEND_DTTS_1, 'yyyy-MM-dd HH24:MI:SS.FF3'))
                                        OR  (DTS.SPC_END_DTTS >= TO_TIMESTAMP(:vSTART_DTTS_2, 'yyyy-MM-dd HH24:MI:SS.FF3')
                                         AND DTS.SPC_END_DTTS <= TO_TIMESTAMP(:vEND_DTTS_2, 'yyyy-MM-dd HH24:MI:SS.FF3')))
                                    {2}
                                   JOIN AREA_MST_PP AMP
                                     ON MMS.AREA_RAWID = AMP.RAWID
                                    {0}
                             WHERE 1 = 1
                               {1}
                            ORDER BY DTS.SPC_START_DTTS ";

                    llstCondition.Add("vSTART_DTTS_1", llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                    llstCondition.Add("vEND_DTTS_1", llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());
                    llstCondition.Add("vSTART_DTTS_2", llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                    llstCondition.Add("vEND_DTTS_2", llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());
                }
                else
                {
                    /**
                     * [eSPCC] SQL Migration to ANSISQL
                     * Edward 2021.03.23
                     * Tuning for loWer performance SQL
                     */
                    strSQL =
                            @"  SELECT DTS.RAWID
                                     , MCMS.SPC_MODEL_NAME
                                     , TO_CHAR(DTS.SPC_START_DTTS, 'yyyy-MM-dd') AS WORKDATE
                                     , MCMS.RAWID AS MODEL_CONFIG_RAWID
                                     , MCMS.PARAM_ALIAS
                                     , COALESCE(MCMS.COMPLEX_YN, 'N') AS COMPLEX_YN
                                     , MCMS.MAIN_YN
                                     , MCMS.DEFAULT_CHART_LIST
                                     , COALESCE(MCMS.RESTRICT_SAMPLE_DAYS, 0) AS RESTRICT_SAMPLE_DAYS
                                     , COALESCE(MCMS.RESTRICT_SAMPLE_COUNT, 0) AS RESTRICT_SAMPLE_COUNT
                                     , COALESCE(MCMS.RESTRICT_SAMPLE_HOURS, 0) AS RESTRICT_SAMPLE_HOURS
                                     , MCMS.AREA
                                     , DTS.TOGGLE
                                     , DTS.TOGGLE1
                                     , DTS.TOGGLE2
                                     , DTS.TOGGLE3
                                     , DTS.TOGGLE4
                                     , DTS.TOGGLE5
                                     , DTS.SAMPLE_COUNT
                                     , DTS.SPC_START_DTTS
                                     , DTS.SPC_END_DTTS
                                FROM (    
                                        SELECT MCMS.RAWID
                                             , MMS.SPC_MODEL_NAME
                                             , MCMS.PARAM_ALIAS
                                             , MCMS.COMPLEX_YN
                                             , MCMS.MAIN_YN
                                             , MCOMS.DEFAULT_CHART_LIST
                                             , MCOMS.RESTRICT_SAMPLE_DAYS
                                             , MCOMS.RESTRICT_SAMPLE_COUNT
                                             , MCOMS.RESTRICT_SAMPLE_HOURS
                                             , AMP.AREA
                                          FROM MODEL_CONFIG_MST_SPC MCMS
                                               JOIN MODEL_MST_SPC MMS
                                                 ON MCMS.MODEL_RAWID         = MMS.RAWID
                                               JOIN MODEL_CONFIG_OPT_MST_SPC MCOMS
                                                 ON MCOMS.MODEL_CONFIG_RAWID = MCMS.RAWID
                                               JOIN AREA_MST_PP AMP
                                                 ON MMS.AREA_RAWID           = AMP.RAWID
                                                 {0}
                                            WHERE 1 = 1
                                              {1}
                                      ) MCMS
                                      JOIN DATA_TRX_SPC DTS
                                        ON DTS.MODEL_CONFIG_RAWID = MCMS.RAWID
                                       AND ( 
                                               ( DTS.SPC_START_DTTS >= TO_TIMESTAMP ( :vSTART_DTTS_1 , 'yyyy-MM-dd HH24:MI:SS.FF3' ) 
                                                 AND DTS.SPC_START_DTTS <= TO_TIMESTAMP ( :vEND_DTTS_1 , 'yyyy-MM-dd HH24:MI:SS.FF3' )) 
                                               OR 
                                               ( DTS.SPC_END_DTTS >= TO_TIMESTAMP ( :vSTART_DTTS_2 , 'yyyy-MM-dd HH24:MI:SS.FF3' ) 
                                                 AND DTS.SPC_END_DTTS <= TO_TIMESTAMP ( :vEND_DTTS_2 , 'yyyy-MM-dd HH24:MI:SS.FF3' )) 
                                               OR 
                                               ( DTS.SPC_START_DTTS <= TO_TIMESTAMP ( :vSTART_DTTS_3 , 'yyyy-MM-dd HH24:MI:SS.FF3' ) 
                                                 AND DTS.SPC_END_DTTS >= TO_TIMESTAMP ( :vEND_DTTS_3 , 'yyyy-MM-dd HH24:MI:SS.FF3' )) 
                                           )
                                      {2}
                                    ORDER BY DTS.SPC_START_DTTS ";

                    llstCondition.Add("vSTART_DTTS_1", llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                    llstCondition.Add("vEND_DTTS_1", llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());
                    llstCondition.Add("vSTART_DTTS_2", llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                    llstCondition.Add("vEND_DTTS_2", llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());
                    llstCondition.Add("vSTART_DTTS_3", llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                    llstCondition.Add("vEND_DTTS_3", llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());

                }

                if (llstData[Definition.DynamicCondition_Condition_key.AREA] != null)
                {
                    strWhere += string.Format(" AND AMP.AREA  IN ({0})", llstData[Definition.DynamicCondition_Condition_key.AREA].ToString());
                }

                if (llstData[Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD] != null)
                {
                    strWhere2 += string.Format(" AND MCMS.PARAM_TYPE_CD   = '{0}'", llstData[Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD].ToString());
                }

                if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID] != null)
                {
                    //strWhere2 += " AND MCMS.RAWID  = :vMODEL_CONFIG_RAWID ";
                    //llstCondition.Add("vMODEL_CONFIG_RAWID", llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString());
                    strWhere2 += string.Format(" AND MCMS.RAWID  = {0} ", llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString());
                }

                if (llstData[Definition.DynamicCondition_Condition_key.PERIOD_PPK] != null)
                {
                    string sPeriod = "-";

                    if (llstData[Definition.DynamicCondition_Condition_key.PERIOD] != null)
                    {
                        sPeriod = llstData[Definition.DynamicCondition_Condition_key.PERIOD].ToString();
                    }

                    string strType = llstData[Definition.DynamicCondition_Condition_key.PERIOD_PPK].ToString();

                    if (strType == Definition.PERIOD_PPK.DAILY)
                    {
                        strWhere3 = string.Format(" AND TO_CHAR(DTS.SPC_START_DTTS, 'YYYY-MM-DD') = '{0}'  ", sPeriod);
                    }
                    else if (strType == Definition.PERIOD_PPK.WEEKLY)
                    {
                        strWhere3 = string.Format(" AND TO_CHAR(DTS.SPC_START_DTTS, 'IW') = '{0}'  ", sPeriod);
                    }
                    else if (strType == Definition.PERIOD_PPK.MONTHLY)
                    {
                        strWhere3 = string.Format(" AND TO_CHAR(DTS.SPC_START_DTTS, 'YYYY-MM') = '{0}' ", sPeriod);
                    }
                }

                ds = base.Query(string.Format(strSQL, strWhere, strWhere2, strWhere3), llstCondition);
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

        public virtual DataSet GetSPCChartViewSumTempData(byte[] baData)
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
                          FROM USER_TABLES
                         WHERE TABLE_NAME IN (SELECT 'DATA_SUM_TMP_TRX_SPC' AS TABLE_NAME FROM DUAL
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


        public DataSet GetUseNormalValuebyChartIDs(byte[] param)
        {
            StringBuilder sb = new StringBuilder();
            LinkedList llstParam = new LinkedList();
            DataSet dsTemp = new DataSet();

            try
            {
                llstParam.SetSerialData(param);

                if (llstParam.Contains(Definition.CONDITION_KEY_MODEL_CONFIG_RAWID))
                {
                    
                    sb.Append(" SELECT mcms.RAWID,COALESCE(mcms.USE_NORM_YN, 'N') AS USE_NORMAL     ");
                    sb.Append("     FROM MODEL_CONFIG_MST_SPC mmcms                                 ");
                    sb.Append("     ,MODEL_CONFIG_MST_SPC mcms                                      ");
                    sb.Append("  WHERE mmcms.MODEL_RAWID = mcms.MODEL_RAWID                         ");
                    sb.Append("  AND mmcms.MAIN_YN = 'Y'                                            ");

                    ArrayList arrRawIds = new ArrayList(((string)llstParam[Definition.CONDITION_KEY_MODEL_CONFIG_RAWID]).Split(';'));
                    string spcModelList = _commondata.MakeVariablesList(arrRawIds);
                    sb.AppendFormat(" AND mcms.RAWID IN ({0})", spcModelList);

                }

                dsTemp = this.Query(sb.ToString(), null);               
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }
           
            return dsTemp;
        }


        public DataSet GetOCAPCommentList_New(byte[] baData)
        {
            string query =
                  " SELECT RAWID                                                              "
                + "      , OOC_PROBLEM                                                        "
                + "      , OOC_CAUSE                                                          "
                + "      , OOC_SOLUTION                                                       "
                + "      , OOC_COMMENT                                                        "
                + "      , COALESCE(FALSE_ALARM_YN, 'N') AS FALSE_ALARM_YN                    "
                + "   FROM OOC_TRX_SPC                                                        "
                + "  WHERE RAWID = {0}                                                        "
                + "    AND OOC_DTTS >= TO_TIMESTAMP(:vSTART_DTTS,'yyyy-MM-dd HH24:MI:SS.FF3') "
                + "    AND OOC_DTTS <= TO_TIMESTAMP(:vEND_DTTS,'yyyy-MM-dd HH24:MI:SS.FF3')   ";

            LinkedList llstData = new LinkedList();
            LinkedList llstCondition = new LinkedList();
            llstData.SetSerialData(baData);

            string[] OOCRawID = null;

            if (llstData[Definition.CONDITION_KEY_OOC_TRX_SPC_RAWID] != null)
            {
                OOCRawID = (string[])llstData[Definition.CONDITION_KEY_OOC_TRX_SPC_RAWID];
            }

            llstCondition.Add("vSTART_DTTS", llstData[Definition.CONDITION_KEY_START_DTTS].ToString());
            llstCondition.Add("vEND_DTTS", llstData[Definition.CONDITION_KEY_END_DTTS].ToString());

            DataSet ds = new DataSet();

            try
            {
                if (OOCRawID != null)
                {
                    //StringBuilder rawIds = new StringBuilder();
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < OOCRawID.Length; i ++)
                    {
                        if (string.IsNullOrEmpty(OOCRawID[i]))
                            continue;

                        if (sb.Length > 0)
                        {
                            sb.Append(" UNION ALL ");
                        }
                        sb.AppendFormat(query, OOCRawID[i]);
                    }

                    if (sb.Length > 0)
                        ds = this.Query(sb.ToString(), llstCondition);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

        public int GetTheNumberOfSubConfigOfModel(string modelConfigRawid, bool isATT)
        {
            //ATT에 따른 변화 부분, KBLEE, START
            string modelConfigMstTblName = string.Empty;

            if (isATT)
            {
                modelConfigMstTblName = TABLE.MODEL_CONFIG_ATT_MST_SPC;
            }
            else
            {
                modelConfigMstTblName = TABLE.MODEL_CONFIG_MST_SPC;
            }
            //ATT에 따른 변화 부분, KBLEE, END

            string query =
                @" SELECT COUNT(1) 
                   FROM " + modelConfigMstTblName +
                @" WHERE MODEL_RAWID = (SELECT MODEL_RAWID 
                                        FROM " + modelConfigMstTblName +
                 "                      WHERE RAWID = :vRAWID) ";

            LinkedList llstCondition = new LinkedList();

            try
            {
                llstCondition.Add("vRAWID", modelConfigRawid);

                DataSet ds = base.Query(query, llstCondition);

                if (ds.Tables[0].Rows.Count != 0)
                {
                    return int.Parse(ds.Tables[0].Rows[0][0].ToString()) - 1;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return -1;
        }

        public DataSet FindAnnotationOCAP(byte[] baData)
        {
            DataSet ds = new DataSet();
            string sqlQuery = string.Empty;

            try
            {
                LinkedList llstData = new LinkedList();
                LinkedList llstCondition = new LinkedList();
                SortedList llOCAPRAWID = new SortedList();
                string sOCAPRAWID = "";
                llstData.SetSerialData(baData);

                sqlQuery = @"   SELECT RAWID
                                  FROM OOC_TRX_SPC
                                 WHERE RAWID IN ({0})
                                   AND MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID
                                   AND OOC_DTTS >= TO_TIMESTAMP(:vSTART_DTTS, 'yyyy-MM-dd HH24:MI:SS.FF3')
                                   AND OOC_DTTS <= TO_TIMESTAMP(:vEND_DTTS, 'yyyy-MM-dd HH24:MI:SS.FF3')
                                   AND (OOC_CAUSE IS NOT NULL
                                     OR  OOC_PROBLEM IS NOT NULL
                                     OR  OOC_SOLUTION IS NOT NULL
                                     OR  OOC_COMMENT IS NOT NULL) ";

                if (llstData[Definition.DynamicCondition_Condition_key.OCAP_RAWID] != null)
                {
                    llOCAPRAWID = (SortedList)llstData[Definition.DynamicCondition_Condition_key.OCAP_RAWID];
                }

                llstCondition.Add("vMODEL_CONFIG_RAWID", llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID]);
                llstCondition.Add("vSTART_DTTS", llstData[Definition.DynamicCondition_Condition_key.START_DTTS].ToString());
                llstCondition.Add("vEND_DTTS", llstData[Definition.DynamicCondition_Condition_key.END_DTTS].ToString());

                if (llOCAPRAWID.Count > 1000)
                {
                    int iTemp = 0;
                    ArrayList arrsOCAPRawID = new ArrayList();

                    for (int i = 0; i < llOCAPRAWID.Count; i++)
                    {
                        sOCAPRAWID += "," + llOCAPRAWID.GetKey(i).ToString();
                        iTemp++;

                        if (iTemp == 990)
                        {
                            arrsOCAPRawID.Add(sOCAPRAWID);
                            iTemp = 0;
                            sOCAPRAWID = "";
                        }
                    }

                    if (sOCAPRAWID.Length > 0)
                    {
                        arrsOCAPRawID.Add(sOCAPRAWID);
                    }

                    for (int j = 0; j < arrsOCAPRawID.Count; j++)
                    {
                        DataSet dsTemp = base.Query(string.Format(sqlQuery, arrsOCAPRawID[j].ToString().Substring(1)), llstCondition);
                        ds.Merge(dsTemp);
                    }
                }
                else
                {
                    for (int i = 0; i < llOCAPRAWID.Count; i++)
                    {
                        sOCAPRAWID += "," + llOCAPRAWID.GetKey(i).ToString();
                    }

                    sOCAPRAWID = sOCAPRAWID.Substring(1);
                    ds = base.Query(string.Format(sqlQuery, sOCAPRAWID), llstCondition);
                }

            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }


        public DataSet GetSPCReCalculationAfterPM(byte[] buffer)
        {
            DataSet ds = new DataSet();

            try
            {
                LinkedList listData = new LinkedList();
                listData.SetSerialData(buffer);

                string rawID = listData[Definition.COL_MODEL_CONFIG_RAWID].ToString();
                string chartType = listData[Definition.COL_CHART_TYPE].ToString();
                DateTime startDateTime = (DateTime)listData[Definition.COL_PM_CALC_START_DTTS];
                DateTime endDateTime = (DateTime)listData[Definition.COL_PM_CALC_END_DTTS];

                StringBuilder sbQuery = new StringBuilder();
                sbQuery.Append(" SELECT PM_CALC_START_DTTS                                                     ");
                sbQuery.Append("      , PM_CALC_END_DTTS                                                       ");
                sbQuery.Append("   FROM DATA_PMRECALC_TRX_SPC                                                  ");
                sbQuery.Append("  WHERE PM_CALC_COMPLETE_YN = 'Y'                                              ");
                sbQuery.Append("    AND PM_CALC_START_DTTS IS NOT NULL                                         ");
                sbQuery.Append("    AND MODEL_CONFIG_RAWID = :vMODEL_CONFIG_RAWID                              ");
                sbQuery.Append("    AND CHART_TYPE         = :vCHART_TYPE                                      ");
                sbQuery.Append("    AND (PM_CALC_START_DTTS   BETWEEN :vSTART_DTTS_1     AND :vEND_DTTS_1      ");
                sbQuery.Append("         OR  PM_CALC_END_DTTS BETWEEN :vSTART_DTTS_2     AND :vEND_DTTS_2      ");
                sbQuery.Append("         OR  :vSTART_DTTS_3   BETWEEN PM_CALC_START_DTTS AND PM_CALC_END_DTTS  ");
                sbQuery.Append("         OR  :vEND_DTTS_3     BETWEEN PM_CALC_START_DTTS AND PM_CALC_END_DTTS) ");
                sbQuery.Append(" ORDER BY PM_CALC_START_DTTS ASC                                               ");

                LinkedList llstCondition = new LinkedList();
                llstCondition.Add("vMODEL_CONFIG_RAWID", rawID);
                llstCondition.Add("vCHART_TYPE", chartType);
                llstCondition.Add("vSTART_DTTS_1", startDateTime);
                llstCondition.Add("vEND_DTTS_1", endDateTime);
                llstCondition.Add("vSTART_DTTS_2", startDateTime);
                llstCondition.Add("vEND_DTTS_2", endDateTime);
                llstCondition.Add("vSTART_DTTS_3", startDateTime);
                llstCondition.Add("vEND_DTTS_3", endDateTime);

                ds = base.Query(sbQuery.ToString(), llstCondition);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

    }
}
