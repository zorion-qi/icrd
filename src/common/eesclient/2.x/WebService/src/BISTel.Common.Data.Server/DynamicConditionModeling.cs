using System;
using System.Text;
using System.Data;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;


namespace BISTel.Common.Data.Server
{
    public class DynamicConditionModeling : DataBase
    {
        #region ---- 새로운 메소드 --------------------------------------------

        public virtual DataSet GetDCNames(string pageClassName)
        {
            DataSet dataSet = null;
            var builder = new StringBuilder();
            var ll = new LinkedList();

            try
            {
                if (DBType == "GAUSS") {
                    builder.Append(" SELECT RAWID                      ");
                    builder.Append("      , PAGE_NAME                  ");
                    builder.Append("      , DC_NAME                    ");
                    builder.Append("      , CASE WHEN ACTIVE_YN = 'Y'  ");
                    builder.Append("             THEN '* - '           ");
                    builder.Append("             ELSE ' '              ");
                    builder.Append("        END                        ");
                    builder.Append("        || DC_NAME AS DISP_NAME    ");
                    builder.Append("      , ACTIVE_YN                  ");
                }
                else {
                    builder.Append(" SELECT RAWID                                                       ");
                    builder.Append("      , PAGE_NAME                                                   ");
                    builder.Append("      , DC_NAME                                                     ");
                    builder.Append("      , DECODE(ACTIVE_YN, 'Y', '* - ', ' ') || DC_NAME AS DISP_NAME ");
                    builder.Append("      , ACTIVE_YN                                                   ");
                }
                builder.Append("        FROM CTX_CONDITION_MST_PP        ");

                if (String.IsNullOrEmpty(pageClassName) == false)
                {
                    builder.Append("       WHERE PAGE_NAME = :vPAGEKEY        ");
                    ll.Add("vPAGEKEY", pageClassName);
                }

                builder.Append("    ORDER BY PAGE_NAME, DC_NAME          ");

                dataSet = Query(builder.ToString(), ll);
                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(dataSet, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(dataSet, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dataSet, 0, "", ex.ToString());
            }

            return dataSet;
        }

        public virtual DataSet GetDCModeling(string pageClassName, string dcName)
        {
            DataSet dataSet;
            var builder = new StringBuilder();
            var ll = new LinkedList();

            try
            {
                builder.Append(" SELECT CCDMP.APP_NAME                           ");
                builder.Append("      , CCDMP.PAGE_NAME                          ");
                builder.Append("      , CCDMP.DC_NAME                            ");
                builder.Append("      , CCDMP.ACTIVE_YN                          ");
                builder.Append("      , CCDMP.DESCRIPTION                        ");
                builder.Append("      , CCDMP.CONDITION_WIDTH                    ");
                builder.Append("      , CCDMP.SEARCH_BOTTOM_YN                   ");
                builder.Append("      , CMP.RAWID                                ");
                builder.Append("      , CMP.CONTEXT_RAWID || '' AS CONTEXT_RAWID ");
                builder.Append("      , CMP.UI_LABEL                             ");
                builder.Append("      , CMP.CONTROL_TYPE_CD                      ");
                builder.Append("      , CMP.CONTROL_WIDTH                        ");
                builder.Append("      , CMP.CTX_LEVEL                            ");
                builder.Append("      , CMP.INCLUDE_ALL                          ");
                builder.Append("      , CMP.CHECKBOX_DESC                        ");
                builder.Append("      , CMP.CONTROL_PROPERTY                     ");
                builder.Append("      , CMP.PAGE_RAWID                           ");
                builder.Append("      , CMP.CONTROL_GROUP                        ");
                builder.Append("      , CMP.CONTROL_GROUP_PROPERTY               ");
                builder.Append("      , CMP.DEFAULT_VALUE                        ");
                builder.Append("      , CCMP.CONTEXT_NAME                        ");
                builder.Append("      , CCMP.CONTEXT_ID                          ");
                builder.Append("      , CCMP.VIEW_NAME                           ");
                builder.Append("      , CCMP.VALUE_FIELD                         ");
                builder.Append("      , CCMP.DISP_FIELD                          ");
                builder.Append("      , CCMP.WHERE_SYNTAX                        ");
                builder.Append("      , CCMP.ORDER_SYNTAX                        ");
                builder.Append("      , CCMP.CONTEXT_DLLS                        ");
                builder.Append("      , CCMP.CONTEXT_CLASS                       ");
                builder.Append("      , CCMP.ADDITIONAL_FIELD                    ");
                builder.Append("   FROM CTX_CONDITION_MST_PP CCDMP               ");
                builder.Append("        JOIN CTX_MST_PP CMP                      ");
                builder.Append("          ON CMP.PAGE_RAWID = CCDMP.RAWID        ");
                builder.Append("        JOIN CTX_CONTEXT_MST_PP CCMP             ");
                builder.Append("          ON CCMP.RAWID = CMP.CONTEXT_RAWID      ");
                builder.Append("        JOIN CODE_MST_PP C                       ");
                builder.Append("          ON C.CODE = CMP.CONTROL_TYPE_CD        ");
                builder.Append("         AND C.CATEGORY = 'CONTROL_TYPE'         ");
                builder.Append("  WHERE CCDMP.PAGE_NAME = :vPAGE_NAME            ");

                ll.Add("vPAGE_NAME", pageClassName);

                if (String.IsNullOrEmpty(dcName))
                    builder.Append("   AND CCDMP.ACTIVE_YN = 'Y'   ");
                else
                {
                    builder.Append("   AND CCDMP.DC_NAME   = :vDC_NAME    ");
                    ll.Add("vDC_NAME", dcName);
                }

                builder.Append(" ORDER BY CMP.CTX_LEVEL ASC              ");
                
                dataSet = Query(builder.ToString(), ll);

                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(dataSet, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(dataSet, 1, "", "");
            }
            catch (Exception ex)
            {
                dataSet = new DataSet();
                DSUtil.SetResult(dataSet, 0, "", ex.ToString());
            }

            return dataSet;
        }

        public virtual int SaveDCContextMstPP(byte[] conditionParam, DataSet spreadParam)
        {
            int result;

            try
            {
                var condition = new LinkedList();
                condition.SetSerialData(conditionParam);

                //1. ctx_condition_mst_pp 저장            
                result = SaveCtxConditionMstPP(condition);

                //2. ctx_mst_pp 저장
                result += SaveCtxMstPP(condition, spreadParam);
            }
            catch
            {
                result = DSUtil.GetResultSucceed(spreadParam);
                RollBack();
            }
            finally
            {
                Close();
            }
            return result;
        }

        #region ---- CTX_MST_PP 저장 ------------------------------------------
        
        private int SaveCtxMstPP(LinkedList llData , DataSet dsData)
        {
            var pageName = llData["PAGE_NAME"].ToString();
            var dcName = llData["DC_NAME"].ToString();
            var rawIdOfParent = GetRawIdOfCtxConditionMstPP(pageName, dcName);

            var result = 0;
            BeginTrans();
            if (dsData.Tables["INSERT"] != null)
            {
                for (var i = 0; i < dsData.Tables["INSERT"].Rows.Count; i++)
                {
                    var fieldData = new LinkedList();
                    fieldData.Add("RAWID+SEQ_CTX_MST_PP.NEXTVAL", "");
                    fieldData.Add("PAGE_RAWID", rawIdOfParent);

                    SetLinkedListForDBSave(fieldData, dsData.Tables["INSERT"].Rows[i]);

                    result = Insert("CTX_MST_PP", fieldData);
                }
            }
            if (dsData.Tables["UPDATE"] != null)
            {
                for (var i = 0; i < dsData.Tables["UPDATE"].Rows.Count; i++)
                {
                    var fieldData = new LinkedList();
                    fieldData.Add("PAGE_RAWID", rawIdOfParent);
                    SetLinkedListForDBSave(fieldData, dsData.Tables["UPDATE"].Rows[i]);

                    const string whereQuery = "  WHERE  RAWID = :vRAWID ";
                    var whereData = new LinkedList();
                    whereData.Add("vRAWID", dsData.Tables["UPDATE"].Rows[i]["RAWID"].ToString());

                    result = Update("CTX_MST_PP", fieldData, whereQuery, whereData);
                }
            }
            if (dsData.Tables["DELETE"] != null)
            {
                for (var i = 0; i < dsData.Tables["DELETE"].Rows.Count; i++)
                {
                    //CTX_COLUMN_MST_PP 테이블 먼저 지워줘야 한다. 
                    var whereData = new LinkedList();
                    string whereQuery = "  WHERE  CTX_RAWID = :vRAWID ";
                    whereData.Add("vRAWID", dsData.Tables["DELETE"].Rows[i]["RAWID"].ToString());
                    Delete("CTX_COLUMN_MST_PP", whereQuery, whereData);

                    whereData = new LinkedList();
                    whereQuery = "  WHERE  RAWID = :vRAWID ";
                    whereData.Add("vRAWID", dsData.Tables["DELETE"].Rows[i]["RAWID"].ToString());
                    result = Delete("CTX_MST_PP", whereQuery, whereData);
                }
            }
            Commit();

            return result;
        }

        private void SetLinkedListForDBSave(LinkedList llForDB, DataRow drData)
        {
            llForDB.Add("CONTEXT_RAWID", drData["CONTEXT_RAWID"].ToString());
            llForDB.Add("CONTROL_TYPE_CD", drData["CONTROL_TYPE_CD"].ToString());
            llForDB.Add("CONTROL_WIDTH", drData["CONTROL_WIDTH"].ToString());
            llForDB.Add("CTX_LEVEL", drData["CTX_LEVEL"].ToString());
            llForDB.Add("INCLUDE_ALL", drData["INCLUDE_ALL"].ToString());
            llForDB.Add("UI_LABEL", drData["UI_LABEL"].ToString());
            llForDB.Add("DEFAULT_VALUE", drData["DEFAULT_VALUE"].ToString());
            
            llForDB.Add("CONTROL_GROUP", drData["CONTROL_GROUP"] == DBNull.Value ? "" : drData["CONTROL_GROUP"].ToString());
            llForDB.Add("CONTROL_GROUP_PROPERTY", drData["CONTROL_GROUP_PROPERTY"] == DBNull.Value ? "" : drData["CONTROL_GROUP_PROPERTY"].ToString());

            llForDB.Add("CONTROL_PROPERTY", drData["CONTROL_PROPERTY"] == DBNull.Value ? "" : drData["CONTROL_PROPERTY"].ToString());
            llForDB.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");
        }

        #endregion

        #region ---- CTX_CONTION_MST_PP table ---------------------------------

        private int SaveCtxConditionMstPP(LinkedList llData)
        {
            var appName = (string)llData["APP_NAME"];
            var pageName = (string)llData["PAGE_NAME"];
            var description = (string)llData["DESCRIPTION"];
            var conditionWidth = (string)llData["CONDITION_WIDTH"];
            var dcName = (string)llData["DC_NAME"];
            var activeYN = (string)llData["ACTIVE_YN"];
            var searchBottomYN = (string)llData["SEARCH_BOTTOM_YN"];

            var isDup = CheckDupCtxConditionMstPP(pageName, dcName);

            BeginTrans();

            // 페이지별 Active_yn은 하나여야 한다.
            if (activeYN == "Y")
                UpdateActiveYNCtxConditonMstPP(pageName);

            int result;
            if (isDup == false)
            {
                var fieldData = new LinkedList();
                fieldData.Add("RAWID+SEQ_CTX_CONDITION_MST_PP.NEXTVAL", "");
                fieldData.Add("APP_NAME", appName);
                fieldData.Add("PAGE_NAME", pageName);

                fieldData.Add("DC_NAME", dcName);
                fieldData.Add("ACTIVE_YN", activeYN);
                fieldData.Add("SEARCH_BOTTOM_YN", searchBottomYN);

                fieldData.Add("DESCRIPTION", description);
                fieldData.Add("CONDITION_WIDTH", conditionWidth);
                fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
                result = Insert("CTX_CONDITION_MST_PP", fieldData);
            }
            else
            {
                var whereFieldData = new LinkedList();
                whereFieldData.Add("PAGE_NAME", pageName);

                var fieldData = new LinkedList();
                fieldData.Add("APP_NAME", appName);
                fieldData.Add("CONDITION_WIDTH", conditionWidth);

                fieldData.Add("ACTIVE_YN", activeYN);
                fieldData.Add("SEARCH_BOTTOM_YN", searchBottomYN);

                fieldData.Add("DESCRIPTION", description);
                fieldData.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");

                var whereQuery = "";
                whereQuery += " WHERE page_name =:PAGE_NAME ";
                whereQuery += "   AND dc_name   =:DC_NAME ";
                var whereData = new LinkedList();
                whereData.Add("PAGE_NAME", pageName);
                whereData.Add("DC_NAME", dcName);
                result = Update("CTX_CONDITION_MST_PP", fieldData, whereQuery, whereData);
            }
            Commit();

            return result;
        }

        private void UpdateActiveYNCtxConditonMstPP(string pageName)
        {

            var llUpdateData = new LinkedList();
            llUpdateData.Add("ACTIVE_YN", "N");


            var whereQuery = "";
            var llWhere = new LinkedList();
            whereQuery += " WHERE page_name =:PAGE_NAME ";
            llWhere.Add("PAGE_NAME", pageName);

            Update("CTX_CONDITION_MST_PP", llUpdateData, whereQuery, llWhere);
        }

        private bool CheckDupCtxConditionMstPP(string pageName, string dcName)
        {
            string rawID = GetRawIdOfCtxConditionMstPP(pageName, dcName);

            return rawID != null;
        }

        private string GetRawIdOfCtxConditionMstPP(string pageName, string dcName)
        {
            var llWhere = new LinkedList();
            var builder = new StringBuilder();

            builder.Append("SELECT RAWID                   ");
            builder.Append("  FROM CTX_CONDITION_MST_PP    ");
            builder.Append(" WHERE PAGE_NAME = :vPAGE_NAME "); 
            builder.Append("   AND DC_NAME   = :vDC_NAME   "); 

            llWhere.Add("vPAGE_NAME", pageName);
            llWhere.Add("vDC_NAME", dcName);

            var dataSet = Query(builder.ToString(), llWhere);

            if (dataSet.Tables.Count <= 0) 
                return null;

            return dataSet.Tables[0].Rows.Count <= 0 ? null : dataSet.Tables[0].Rows[0]["rawid"].ToString();
        }
        #endregion

        #region ---- Context 내용 가져오기 ------------------------------------

        public virtual DataSet GetContextData(byte[] bytes)
        {
            var llCondition = new LinkedList();
            llCondition.SetSerialData(bytes);

            DataSet dataSet;
            var queryFormat = new StringBuilder();
            var builder = new StringBuilder();

            try
            {
                var ORDER_SYNTAX = llCondition["ORDER_SYNTAX"].ToString();
                var VALUE_FIELD = llCondition["VALUE_FIELD"].ToString();
                var DISP_FIELD = llCondition["DISP_FIELD"].ToString();
                var VIEW_NAME = llCondition["VIEW_NAME"].ToString();
                var WHERE_SYNTAX = llCondition["WHERE_SYNTAX"].ToString();
                var ADDITIONAL_FIELD = "";
                if (llCondition.Contains("ADDITIONAL_FIELD"))
                    ADDITIONAL_FIELD = llCondition["ADDITIONAL_FIELD"].ToString();

                builder.AppendFormat(" SELECT {0} AS VALUE_FIELD  ", VALUE_FIELD);
                builder.AppendFormat("      , {0} AS DISP_FIELD   ", DISP_FIELD);
                if (String.IsNullOrEmpty(ORDER_SYNTAX) == false)
                    builder.AppendFormat("  , {0}                 ", ORDER_SYNTAX);
                if (String.IsNullOrEmpty(ADDITIONAL_FIELD) == false)
                    builder.AppendFormat("  , {0}                 ", ADDITIONAL_FIELD);

                builder.AppendFormat("   FROM {0}                 ", VIEW_NAME);
                builder.AppendFormat("  WHERE {0} IS NOT NULL     ", VALUE_FIELD);

                var llWhere = new LinkedList();
                var dt = (DataTable)llCondition["AND_QUERY"];
                for (var i = 0; i < dt.Rows.Count; i++)
                {
                    var dr = dt.Rows[i];
                    var field = dr["FIELD"].ToString();
                    var operation = dr["OPERATION"].ToString();
                    var value = dr["VALUE"].ToString();

                    if (String.IsNullOrEmpty(value)) continue;

                    if (operation == "in")
                    {
                        builder.AppendFormat(" AND {0} {1} ({2})", field, operation, value);
                    }
                    else
                    {
                        var key = GetBindingName(llWhere, field);
                        builder.AppendFormat(" AND {0} {1} :{2}", field, operation, key);
                        llWhere.Add(key, value);
                    }
                }

                if (!string.IsNullOrEmpty(WHERE_SYNTAX))
                {
                    builder.AppendFormat(WHERE_SYNTAX.Trim().ToUpper().StartsWith("GROUP BY") ? " {0} " : " AND {0} ", WHERE_SYNTAX);
                }

                queryFormat.Append(      "SELECT DISTINCT VALUE_FIELD, TO_CHAR(DISP_FIELD) AS DISP_FIELD ");
                if (String.IsNullOrEmpty(ORDER_SYNTAX) == false)
                    queryFormat.AppendFormat("  ,{0}   ", ORDER_SYNTAX);
                if (String.IsNullOrEmpty(ADDITIONAL_FIELD) == false)
                    queryFormat.AppendFormat("  ,{0}   ", ADDITIONAL_FIELD);

                queryFormat.AppendFormat("  FROM ({0}) ", builder);
                if (String.IsNullOrEmpty(ORDER_SYNTAX) == false)
                    queryFormat.AppendFormat(" ORDER BY {0} ASC NULLS FIRST", ORDER_SYNTAX);

                dataSet = Query(queryFormat.ToString(), llWhere);
                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(dataSet, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(dataSet, 1, "", "");
            }
            catch (Exception ex)
            {
                dataSet = new DataSet();
                DSUtil.SetResult(dataSet, 0, "", ex.ToString());
            }
            return dataSet;
        }

        private string GetBindingName(LinkedList ll, string field)
        {
            var index = 0;
            var key = field;
            while (ll.Contains(key))
            {
                key = field + index;
            }
            return key;
        }

        #endregion

        public virtual DataSet GetRelation(string dcNameRawid, int ctxRawid)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            var llWhere = new LinkedList();
            try
            {
                buf.Append(" SELECT P.CONTEXT_ID                                      ");
                buf.Append("      , P.UI_LABEL                                        ");
                buf.Append("      , P.CONTROL_TYPE_CD                                 ");
                buf.Append("      , P.CTX_LEVEL                                       ");
                buf.Append("      , CCLMP.PARENT_WHERE                                ");
                buf.Append("      , CCLMP.RESERVED1 AS SYNTAX                         ");
                buf.Append("      , CCLMP.RAWID                                       ");
                buf.Append("      , CSMP.WHERE_FIELD                                  ");
                buf.Append("      , CSMP.WHERE_VALUE                                  ");
                buf.Append("      , CCLMP.CTX_RAWID                                   ");
                buf.Append("   FROM CTX_COLUMN_MST_PP CCLMP                           ");
                buf.Append("        LEFT OUTER JOIN CTX_SUBCOLUMN_MST_PP CSMP         ");
                buf.Append("                     ON CSMP.PARENT_RAWID = CCLMP.RAWID   ");
                buf.Append("        JOIN (SELECT CCMP.RAWID                           ");
                buf.Append("                   , CCMP.CONTEXT_ID                      ");
                buf.Append("                   , CMP.UI_LABEL                         ");
                buf.Append("                   , CMP.CONTROL_TYPE_CD                  ");
                buf.Append("                   , CMP.CTX_LEVEL                        ");
                buf.Append("                FROM CTX_MST_PP CMP                       ");
                buf.Append("                     JOIN CTX_CONTEXT_MST_PP CCMP         ");
                buf.Append("                       ON CCMP.RAWID = CMP.CONTEXT_RAWID  ");
                buf.Append("               WHERE CMP.PAGE_RAWID = :vPAGE_RAWID) P     ");
                buf.Append("           ON P.RAWID = CCLMP.PARENT_CONTROL              ");
                buf.Append("  WHERE CCLMP.CTX_RAWID = :vCTX_RAWID                     ");
                buf.Append(" ORDER BY P.CTX_LEVEL ASC                                 ");

                llWhere.Add("vPAGE_RAWID", Convert.ToInt32(dcNameRawid));
                llWhere.Add("vCTX_RAWID", ctxRawid);

                ds = Query(buf.ToString(), llWhere);
                if (ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public virtual DataSet GetCtxColumnInfos(string context_rawid)
        {
            var dataSet = new DataSet();
            var sb = new StringBuilder();

            try
            {
                var llCond = new LinkedList();
                sb.Append(" SELECT '' AS VALUEFIELD                                      ");
                sb.Append("      , '' AS DISPLAYFIELD                                    ");
                sb.Append("   FROM DUAL                                                  ");
                sb.Append(" UNION ALL                                                    ");
                sb.Append(" SELECT '*' AS VALUEFIELD                                     ");
                sb.Append("      , '*' AS DISPLAYFIELD                                   ");
                sb.Append("   FROM DUAL                                                  ");
                sb.Append(" UNION ALL                                                    ");
                sb.Append(" SELECT COLUMN_NAME AS VALUEFIELD                             ");
                sb.Append("      , COLUMN_NAME AS DISPLAYFIELD                           ");
                sb.Append("   FROM USER_COL_COMMENTS                                     ");
                sb.Append("  WHERE TABLE_NAME IN (SELECT VIEW_NAME                       ");
                sb.Append("                         FROM CTX_MST_PP A                    ");
                sb.Append("                              JOIN CTX_CONTEXT_MST_PP B       ");
                sb.Append("                                ON B.RAWID = A.CONTEXT_RAWID  ");
                sb.Append("                        WHERE A.RAWID = :vRAWID)              ");

                llCond.Add("vRAWID", context_rawid);

                string query = sb.ToString();
                /**
                 * [eCommonC] SQL Migration to ANSISQL
                 * Edward 2021.03.30
                 * Dependency GaussDB : USER_COL_COMMENTS ==> MY_COL_COMMENTS
                 */
                query = DBType.ToUpper() == "GAUSS" ? query.Replace("DUAL", "SYS_DUMMY") : query;
                query = DBType.ToUpper() == "GAUSS" ? query.Replace("USER_COL_COMMENTS", "MY_COL_COMMENTS") : query;

                dataSet = Query(query, llCond);

                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(dataSet, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(dataSet, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dataSet, 0, "", ex.ToString());
            }

            return dataSet;
        }

        public virtual DataSet GetCtxColumnMstPpOfParent(string pageRawIdOfCtxMstPp, string rawidOfCtxMstPp)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                buf.Append(" SELECT " + rawidOfCtxMstPp + " AS CTX_RAWID                   ");
                buf.Append("      , CMP.CTX_LEVEL                                          ");
                buf.Append("      , CMP.CONTEXT_RAWID                                      ");
                buf.Append("      , CMP.UI_LABEL                                           ");
                buf.Append("      , CMP.CONTROL_TYPE_CD                                    ");
                buf.Append("      , CCMP.CONTEXT_NAME                                      ");
                buf.Append("      , CCMP.VIEW_NAME                                         ");
                buf.Append("      , CCMP.DISP_FIELD                                        ");
                buf.Append("      , CCMP.VALUE_FIELD                                       ");
                buf.Append("      , CCMP.CONTEXT_ID                                        ");
                buf.Append("      , CCLMP.RAWID                                            ");
                buf.Append("      , CCMP.RAWID AS PARENT_CONTROL                           ");
                buf.Append("      , CCLMP.PARENT_WHERE                                     ");
                buf.Append("      , CCLMP.SYNTAX                                           ");
                buf.Append("   FROM CTX_MST_PP CMP                                         ");
                buf.Append("        JOIN CTX_CONTEXT_MST_PP CCMP                           ");
                buf.Append("          ON CCMP.RAWID = CMP.CONTEXT_RAWID                    ");
                buf.Append("        LEFT OUTER JOIN (SELECT RAWID                          ");
                buf.Append("                              , PARENT_CONTROL                 ");
                buf.Append("                              , PARENT_WHERE                   ");
                buf.Append("                              , RESERVED1 AS SYNTAX            ");
                buf.Append("                           FROM CTX_COLUMN_MST_PP              ");
                buf.Append("                          WHERE CTX_RAWID = :vCTX_RAWID) CCLMP ");
                buf.Append("                     ON CCLMP.PARENT_CONTROL = CCMP.RAWID      ");
                buf.Append("  WHERE CMP.PAGE_RAWID = :vPAGE_RAWID                          ");
                buf.Append("    AND CMP.CTX_LEVEL < (SELECT CTX_LEVEL                      ");
                buf.Append("                           FROM CTX_MST_PP                     ");
                buf.Append("                          WHERE RAWID = :vCTX_1_RAWID)         ");
                buf.Append(" UNION ALL                                                     ");
                buf.Append(" SELECT CCLMP.CTX_RAWID                                        ");
                buf.Append("      , NULL AS CTX_LEVEL                                      ");
                buf.Append("      , NULL AS CONTEXT_RAWID                                  ");
                buf.Append("      , ''   AS UI_LABEL                                       ");
                buf.Append("      , NULL AS CONTROL_TYPE_CD                                ");
                buf.Append("      , CCMP.CONTEXT_NAME                                      ");
                buf.Append("      , CCMP.VIEW_NAME                                         ");
                buf.Append("      , CCMP.DISP_FIELD                                        ");
                buf.Append("      , CCMP.VALUE_FIELD                                       ");
                buf.Append("      , CCMP.CONTEXT_ID                                        ");
                buf.Append("      , CCLMP.RAWID                                            ");
                buf.Append("      , CCLMP.PARENT_CONTROL                                   ");
                buf.Append("      , CCLMP.PARENT_WHERE                                     ");
                buf.Append("      , CCLMP.RESERVED1 AS SYNTAX                              ");
                buf.Append("   FROM CTX_CONTEXT_MST_PP CCMP                                ");
                buf.Append("        JOIN CTX_COLUMN_MST_PP CCLMP                           ");
                buf.Append("          ON CCLMP.PARENT_CONTROL = CCMP.RAWID                 ");
                buf.Append("         AND CCLMP.CTX_RAWID      = :vCTX_2_RAWID              ");
                buf.Append("  WHERE CCMP.RAWID NOT IN (SELECT CONTEXT_RAWID                ");
                buf.Append("                             FROM CTX_MST_PP                   ");
                buf.Append("                            WHERE PAGE_RAWID = :vPAGE_1_RAWID) ");
                buf.Append(" ORDER BY CTX_LEVEL                                            ");


                var llCond = new LinkedList();
                
                llCond.Add("vCTX_RAWID", rawidOfCtxMstPp);
                llCond.Add("vPAGE_RAWID", pageRawIdOfCtxMstPp);
                llCond.Add("vCTX_1_RAWID", rawidOfCtxMstPp);
                llCond.Add("vCTX_2_RAWID", rawidOfCtxMstPp);
                llCond.Add("vPAGE_1_RAWID", pageRawIdOfCtxMstPp);

                ds = Query(buf.ToString(), llCond);

                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", ex.ToString());
            }

            return ds;
        }

        #region ---- CTX_COLUMN_MST_PP ------------------------------

        public virtual int SaveCtxColumnMstPPOfRelation(DataSet dsSaveData)
        {
            int result;

            try
            {
                //string table = ;
                BeginTrans();

                for (int index = 0, count = dsSaveData.Tables.Count; index < count; index++)
                {
                    var dt = dsSaveData.Tables[index];
                    if (dt.TableName == "DELETE")
                        DeleteCtxColumnMstPP(dt);
                    else
                        ModifiyCtxColumnMstPP(dt);
                }

                Commit();
                result = 1;
            }
            catch (Exception ex)
            {
                RollBack();
                throw ex;
            }
            finally
            {
                Close();
            }
            return result;
        }

        private void ModifiyCtxColumnMstPP(DataTable dt)
        {

            for (int i = 0, countRow = dt.Rows.Count; i < countRow; i++)
            {
                var drRelation = dt.Rows[i];
                if (IsDuplicateCtxColumnMstPP(drRelation) == false)
                {
                    var llInsert = new LinkedList();
                    llInsert.Add("RAWID+SEQ_CTX_COLUMN_MST_PP.NEXTVAL", "");
                    llInsert.Add("CTX_RAWID", drRelation["CTX_RAWID"].ToString());
                    llInsert.Add("PARENT_CONTROL", drRelation["PARENT_CONTROL"].ToString());
                    llInsert.Add("PARENT_WHERE", drRelation["PARENT_WHERE"].ToString());
                    llInsert.Add("RESERVED1", drRelation["SYNTAX"].ToString());
                    llInsert.Add("CREATE_DTTS+SYSTIMESTAMP", "");

                    Insert("CTX_COLUMN_MST_PP", llInsert);
                }
                else
                {
                    var llUpdate = new LinkedList();
                    var llUpdateWhere = new LinkedList();
                    const string whereQuery = " WHERE CTX_RAWID = :vCTX_RAWID AND PARENT_CONTROL = :vPARENT_CONTROL ";
                    llUpdateWhere.Add("vCTX_RAWID", drRelation["CTX_RAWID"].ToString());
                    llUpdateWhere.Add("vPARENT_CONTROL", drRelation["PARENT_CONTROL"].ToString());

                    llUpdate.Add("PARENT_WHERE", drRelation["PARENT_WHERE"].ToString());
                    llUpdate.Add("RESERVED1", drRelation["SYNTAX"].ToString());
                    llUpdate.Add("CREATE_DTTS+SYSTIMESTAMP", "");

                    Update("CTX_COLUMN_MST_PP", llUpdate, whereQuery, llUpdateWhere);
                }
            }
        }

        private bool IsDuplicateCtxColumnMstPP(DataRow drRelation)
        {
            if (drRelation["RAWID"] == DBNull.Value)
                return false;

            var rawid = drRelation["RAWID"].ToString();
            if (String.IsNullOrEmpty(rawid))
                return false;

            var sqlCheckDuplication = ""; // 중복체크를 한다. (MODIFY로 와도 신규입력 일 수 있다. 그래서 체크함.)
            sqlCheckDuplication += "SELECT COUNT(1)          ";
            sqlCheckDuplication += "  FROM CTX_COLUMN_MST_PP ";
            sqlCheckDuplication += " WHERE RAWID = :vRAWID      ";

            var llWhereForDup = new LinkedList();
            llWhereForDup.Add("vRAWID", rawid);

            var dsDup = Query(sqlCheckDuplication, llWhereForDup);

            return dsDup.Tables[0].Rows[0][0].ToString() != "0";
        }

        private void DeleteCtxColumnMstPP(DataTable dt)
        {
            for (int i = 0, countRow = dt.Rows.Count; i < countRow; i++)
            {
                var drRelation = dt.Rows[i];

                if (drRelation["RAWID"] == DBNull.Value) 
                    continue;

                if (String.IsNullOrEmpty(drRelation["RAWID"].ToString()))
                    continue;

                var llWhere = new LinkedList();
                const string whereQuery = " WHERE RAWID = :vRAWID ";
                llWhere.Add("vRAWID", drRelation["RAWID"].ToString());

                Delete("CTX_COLUMN_MST_PP", whereQuery, llWhere);
            }
        }

        #endregion

        public int SaveCtxColumnMstPP(DataSet spreadData)
        {
            int result;

            const string sql =
                @"  SELECT COUNT(1)
                      FROM CTX_COLUMN_MST_PP
                     WHERE CTX_RAWID      = :vCTX_RAWID
                       AND PARENT_CONTROL = :vPARENT_CONTROL ";

            try
            {
                var table = "CTX_COLUMN_MST_PP";
                base.BeginTrans();
                if (spreadData.Tables["UPDATE"] != null)
                {
                    for (var i = 0; i < spreadData.Tables["UPDATE"].Rows.Count; i++)
                    {
                        var whereFieldData = new LinkedList();
                        whereFieldData.Add("vCTX_RAWID", spreadData.Tables["UPDATE"].Rows[i]["CTX_RAWID"].ToString());
                        whereFieldData.Add("vPARENT_CONTROL", spreadData.Tables["UPDATE"].Rows[i]["CONTEXT_RAWID"].ToString());

                        var ds = base.Query(sql, whereFieldData);

                        //데이터가 있는지 없는지를 우선 판단해야 한다. 
                        if (ds.Tables[0].Rows[0][0].ToString() == "0")
                        {
                            //Insert瑜??섍퀬 Unique???먮윭媛 諛쒖깮?섎㈃, Update瑜??쒕떎. 
                            var fieldData = new LinkedList();
                            fieldData.Add("RAWID+SEQ_CTX_COLUMN_MST_PP.NEXTVAL", "");
                            fieldData.Add("CTX_RAWID", spreadData.Tables["UPDATE"].Rows[i]["CTX_RAWID"].ToString());
                            fieldData.Add("PARENT_CONTROL", spreadData.Tables["UPDATE"].Rows[i]["CONTEXT_RAWID"].ToString());
                            fieldData.Add("PARENT_WHERE", spreadData.Tables["UPDATE"].Rows[i]["PARENT_WHERE"].ToString());
                            fieldData.Add("RESERVED1", spreadData.Tables["UPDATE"].Rows[i]["SYNTAX"].ToString());
                            fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
                            Insert(table, fieldData);
                        }
                        else
                        {
                            var fieldData = new LinkedList();
                            var whereQuery = " WHERE CTX_RAWID = :vCTX_RAWID AND PARENT_CONTROL = :vPARENT_CONTROL ";
                            var whereData = new LinkedList();

                            fieldData.Add("PARENT_WHERE", spreadData.Tables["UPDATE"].Rows[i]["PARENT_WHERE"].ToString());
                            fieldData.Add("RESERVED1", spreadData.Tables["UPDATE"].Rows[i]["SYNTAX"].ToString());
                            fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");

                            whereData.Add("vCTX_RAWID", spreadData.Tables["UPDATE"].Rows[i]["CTX_RAWID"].ToString());
                            whereData.Add("vPARENT_CONTROL", spreadData.Tables["UPDATE"].Rows[i]["CONTEXT_RAWID"].ToString());

                            Update(table, fieldData, whereQuery, whereData);
                        }
                    }
                }
                Commit();
                
                //?뺤긽?곸쑝濡?COMMIT???덉쑝硫?洹멸쾬? ?뺤긽?곸씤 泥섎━?대떎.
                //洹몃젃湲??뚮Ц??RESULT??1??由ы꽩?댁빞 ?쒕떎. 
                result = 1;
            }
            catch (Exception ex)
            {
                DSUtil.GetResultSucceed(spreadData);
                RollBack();
                throw ex;
            }
            finally
            {
                base.Close();
            }
            return result;
        }

        #endregion

        //DynamicCondition??紐⑤뱺 ?곗씠?곕뱾??留곹겕 ?뚯씠釉?Context_mst_pp) ???곗씠?곕? ??ν븳?? 李멸퀬濡?Ctx_condition_mst_pp ?뚯씠釉붿뿉????μ쓣 ?쒕떎.
        public int SaveContextMstPP(byte[] conditionParam, DataSet SpreadParam)
        {
            int result;

            try
            {
                //1. ctx_condition_mst_pp ?뚯씠釉붿뿉 ?곗씠??Operation            
                base.BeginTrans();
                LinkedList Condition = new LinkedList();
                Condition.SetSerialData(conditionParam);

                string ApplicationName = (string)Condition["bTextApplication"];
                string ClassName = (string)Condition["bTextClassName"];
                string Description = (string)Condition["bTextDesc"];
                string ConditionWidth = (string)Condition["bTextColumnWidth"];

                string table = "CTX_CONDITION_MST_PP";

                string Query = string.Format(@" SELECT COUNT(1) 
                                                  FROM {0} 
                                                 WHERE PAGE_NAME = :vPAGE_NAME ", table);

                var whereFieldData = new LinkedList();
                whereFieldData.Add("vPAGE_NAME", ClassName);

                var ds = base.Query(Query, whereFieldData);

                //?뚯씠釉붿뿉 ?곗씠?곌? ?놁쑝硫?Insert瑜??섍퀬 
                //?뚯씠釉붿뿉 ?곗씠?곌? ?덉쑝硫?Update瑜??쒕떎. 

                string whereQuery;
                if (ds.Tables[0].Rows[0][0].ToString() == "0")
                {
                    var fieldData = new LinkedList();
                    fieldData.Add("RAWID+SEQ_CTX_CONDITION_MST_PP.NEXTVAL", "");
                    fieldData.Add("APP_NAME", ApplicationName);
                    fieldData.Add("PAGE_NAME", ClassName);
                    fieldData.Add("DESCRIPTION", Description);
                    fieldData.Add("CONDITION_WIDTH", ConditionWidth);
                    fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
                    Insert(table, fieldData);
                }
                else
                {
                    var fieldData = new LinkedList();
                    var whereData = new LinkedList();
                    fieldData.Add("APP_NAME", ApplicationName);
                    fieldData.Add("DESCRIPTION", Description);
                    fieldData.Add("CONDITION_WIDTH", ConditionWidth);
                    fieldData.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");
                    whereQuery = " where PAGE_NAME=:PAGE_NAME ";
                    whereData.Add("PAGE_NAME", ClassName);
                    Update(table, fieldData, whereQuery, whereData);
                }
                base.Commit();

                //2. ctx_mst_pp ?뚯씠釉붿뿉 ?곗씠??Operation
                Query = string.Format(@" SELECT RAWID AS SEQUENCE 
                                           FROM {0} 
                                          WHERE PAGE_NAME = :vPAGE_NAME ", table);

                whereFieldData = new LinkedList();
                whereFieldData.Add("vPAGE_NAME", ClassName);

                ds = base.Query(Query, whereFieldData);

                var Sequence = ds.Tables[0].Rows[0]["SEQUENCE"].ToString();

                //?뚯씠釉붾챸 蹂寃?
                table = "CTX_MST_PP";
                base.BeginTrans();
                if (SpreadParam.Tables["INSERT"] != null)
                {
                    for (var i = 0; i < SpreadParam.Tables["INSERT"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();
                        fieldData.Add("RAWID+SEQ_CTX_MST_PP.NEXTVAL", "");
                        fieldData.Add("PAGE_RAWID", Sequence);
                        fieldData.Add("CONTEXT_RAWID", SpreadParam.Tables["INSERT"].Rows[i]["CONTEXT_NAME"].ToString());
                        fieldData.Add("CONTROL_TYPE_CD", SpreadParam.Tables["INSERT"].Rows[i]["CONTROL_TYPE_CD"].ToString());
                        fieldData.Add("CONTROL_WIDTH", SpreadParam.Tables["INSERT"].Rows[i]["CONTROL_WIDTH"].ToString());
                        fieldData.Add("CTX_LEVEL", SpreadParam.Tables["INSERT"].Rows[i]["CTX_LEVEL"].ToString());
                        fieldData.Add("INCLUDE_ALL", SpreadParam.Tables["INSERT"].Rows[i]["INCLUDE_ALL"].ToString());
                        fieldData.Add("UI_LABEL", SpreadParam.Tables["INSERT"].Rows[i]["UI_LABEL"].ToString());
                        fieldData.Add("CHECKBOX_DESC", SpreadParam.Tables["INSERT"].Rows[i]["CHECKBOX_DESC"].ToString());
                        fieldData.Add("CHECKBOX_SELECT", SpreadParam.Tables["INSERT"].Rows[i]["CHECKBOX_SELECT"].ToString());
                        fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
                        Insert(table, fieldData);
                    }
                }
                if (SpreadParam.Tables["UPDATE"] != null)
                {
                    for (var i = 0; i < SpreadParam.Tables["UPDATE"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();
                        whereQuery = "  where  RAWID = :RAWID ";
                        var whereData = new LinkedList();

                        fieldData.Add("PAGE_RAWID", Sequence);
                        fieldData.Add("CONTEXT_RAWID", SpreadParam.Tables["UPDATE"].Rows[i]["CONTEXT_NAME"].ToString());
                        fieldData.Add("CONTROL_TYPE_CD", SpreadParam.Tables["UPDATE"].Rows[i]["CONTROL_TYPE_CD"].ToString());
                        fieldData.Add("CONTROL_WIDTH", SpreadParam.Tables["UPDATE"].Rows[i]["CONTROL_WIDTH"].ToString());
                        fieldData.Add("CTX_LEVEL", SpreadParam.Tables["UPDATE"].Rows[i]["CTX_LEVEL"].ToString());
                        fieldData.Add("INCLUDE_ALL", SpreadParam.Tables["UPDATE"].Rows[i]["INCLUDE_ALL"].ToString());
                        fieldData.Add("UI_LABEL", SpreadParam.Tables["UPDATE"].Rows[i]["UI_LABEL"].ToString());
                        fieldData.Add("CHECKBOX_DESC", SpreadParam.Tables["UPDATE"].Rows[i]["CHECKBOX_DESC"].ToString());
                        fieldData.Add("CHECKBOX_SELECT", SpreadParam.Tables["UPDATE"].Rows[i]["CHECKBOX_SELECT"].ToString());
                        fieldData.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");

                        whereData.Add("RAWID", SpreadParam.Tables["UPDATE"].Rows[i]["RAWID"].ToString());
                        Update(table, fieldData, whereQuery, whereData);
                    }
                }
                if (SpreadParam.Tables["DELETE"] != null)
                {
                    for (var i = 0; i < SpreadParam.Tables["DELETE"].Rows.Count; i++)
                    {
                        //CTX_COLUMN_MST_PP 테이블 먼저 지워줘야 한다. 
                        var whereData = new LinkedList();
                        whereQuery = "  where  CTX_RAWID = :RAWID ";
                        whereData.Add("RAWID", SpreadParam.Tables["DELETE"].Rows[i]["RAWID"].ToString());
                        Delete("CTX_COLUMN_MST_PP", whereQuery, whereData);

                        whereData = new LinkedList();
                        whereQuery = "  where  RAWID = :RAWID ";
                        whereData.Add("RAWID", SpreadParam.Tables["DELETE"].Rows[i]["RAWID"].ToString());
                        Delete(table, whereQuery, whereData);
                    }
                }
                base.Commit();
                //?뺤긽?곸쑝濡?COMMIT???덉쑝硫?洹멸쾬? ?뺤긽?곸씤 泥섎━?대떎.
                //洹몃젃湲??뚮Ц??RESULT??1??由ы꽩?댁빞 ?쒕떎. 
                result = 1;
            }
            catch (Exception ex)
            {
                DSUtil.GetResultSucceed(SpreadParam);
                base.RollBack();
                throw ex;
            }
            finally
            {
                base.Close();
            }
            return result;
        }

        //DynamicCondition Master ?뺣낫瑜?Insert, Update, Delete ?묒뾽???쒕떎.
        public virtual int SaveContextMasterId(DataSet saveData)
        {
            int result;
            try
            {
                var tablename = "CTX_CONTEXT_MST_PP";
                var whereQuery = " WHERE RAWID  = :vRAWID ";
                var columnName = "";

                base.BeginTrans();

                if (saveData.Tables["INSERT"] != null)
                {
                    for (int i = 0; i < saveData.Tables["INSERT"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();

                        for (int j = 0; j < saveData.Tables["INSERT"].Columns.Count; j++)
                        {
                            columnName = saveData.Tables["INSERT"].Columns[j].ColumnName;
                            if (columnName != "_INSERT" && columnName != "_MODIFY" && columnName != "_DELETE")
                            {
                                switch (columnName)
                                {
                                    case "RAWID":
                                        fieldData.Add("RAWID+SEQ_CTX_CONTEXT_MST_PP.NEXTVAL", "");
                                        break;
                                    case "CREATE_DTTS":
                                        fieldData.Add("CREATE_DTTS+SYSDATE", "");
                                        break;
                                    default:
                                        fieldData.Add(columnName, saveData.Tables["INSERT"].Rows[i][columnName].ToString());
                                        break;
                                }
                            }
                        }
                        base.Insert(tablename, fieldData);
                    }
                }
                if (saveData.Tables["UPDATE"] != null)
                {
                    for (var i = 0; i < saveData.Tables["UPDATE"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();
                        var whereData = new LinkedList();

                        whereData.Add("vRAWID", saveData.Tables["UPDATE"].Rows[i]["RAWID"].ToString());

                        for (var j = 0; j < saveData.Tables["UPDATE"].Columns.Count; j++)
                        {
                            columnName = saveData.Tables["UPDATE"].Columns[j].ColumnName;
                            if (columnName != "_INSERT" && columnName != "_MODIFY" && columnName != "_DELETE")
                            {
                                fieldData.Add(columnName, saveData.Tables["UPDATE"].Rows[i][columnName].ToString());
                            }
                        }
                        fieldData.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");
                        base.Update(tablename, fieldData, whereQuery, whereData);
                    }
                }
                if (saveData.Tables["DELETE"] != null)
                {
                    for (var i = 0; i < saveData.Tables["DELETE"].Rows.Count; i++)
                    {
                        var whereData = new LinkedList();
                        whereData.Add("RAWID", saveData.Tables["DELETE"].Rows[i]["RAWID"].ToString());

                        base.Delete(tablename, whereQuery, whereData);
                    }
                }
                base.Commit();
                //?뺤긽?곸쑝濡?COMMIT???덉쑝硫?洹멸쾬? ?뺤긽?곸씤 泥섎━?대떎.
                //洹몃젃湲??뚮Ц??RESULT??1??由ы꽩?댁빞 ?쒕떎. 
                result = 1;
            }
            catch (Exception ex)
            {
                DSUtil.GetResultSucceed(saveData);
                base.RollBack();
                throw ex;
            }
            finally
            {
                base.Close();
            }
            return result;
        }

        //DynamicCondition Master ?뺣낫??Detail???뺣낫瑜?媛吏怨??⑤떎.
        public virtual DataSet getContextMasterDetail(string context_name)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append(" SELECT RAWID              ");
                buf.Append("      , CONTEXT_ID         ");
                buf.Append("      , CONTEXT_NAME       ");
                buf.Append("      , VIEW_NAME          ");
                buf.Append("      , VALUE_FIELD        ");
                buf.Append("      , DISP_FIELD         ");
                buf.Append("      , ADDITIONAL_FIELD   ");
                buf.Append("      , WHERE_SYNTAX       ");
                buf.Append("      , ORDER_SYNTAX       ");
                buf.Append("      , CONTEXT_DLLS       ");
                buf.Append("      , CONTEXT_CLASS      ");
                buf.Append("   FROM CTX_CONTEXT_MST_PP ");

                if (context_name != "ALL")
                    buf.AppendFormat("     WHERE CONTEXT_NAME = '{0}' ", context_name);
                buf.Append(" ORDER BY CONTEXT_NAME ");

                ds = base.Query(buf.ToString());

                if (ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //DynamicCondition Master ?뺣낫瑜?媛吏怨??⑤떎.
        public virtual DataSet getContextMasterId()
        {
            var ds = new DataSet();

            try
            {
                var buf = new StringBuilder();
                buf.Append(" SELECT DISTINCT CONTEXT_NAME ");
                buf.Append("   FROM CTX_CONTEXT_MST_PP    ");
                buf.Append(" ORDER BY CONTEXT_NAME        ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //DynamicCondition Modeling ?붾㈃
        public DataSet GetDynamicConditionModeling(byte[] condi)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            var condition = new LinkedList();

            condition.SetSerialData(condi);

            var pageName = (string)condition["ClassName"];

            try
            {
                buf.Append(" SELECT A.RAWID                             ");
                buf.Append("      , A.CONTEXT_RAWID                     ");
                buf.Append("      , B.CONTEXT_ID                        ");
                buf.Append("      , B.CONTEXT_NAME                      ");
                buf.Append("      , B.VIEW_NAME                         ");
                buf.Append("      , B.VALUE_FIELD                       ");
                buf.Append("      , B.DISP_FIELD                        ");
                buf.Append("      , B.WHERE_SYNTAX                      ");
                buf.Append("      , B.ORDER_SYNTAX                      ");
                buf.Append("      , B.CONTEXT_DLLS                      ");
                buf.Append("      , A.CONTROL_TYPE_CD                   ");
                buf.Append("      , A.CONTROL_WIDTH                     ");
                buf.Append("      , A.CTX_LEVEL                         ");
                buf.Append("      , A.INCLUDE_ALL                       ");
                buf.Append("      , D.CONDITION_WIDTH                   ");
                buf.Append("      , A.UI_LABEL                          ");
                buf.Append("      , D.DESCRIPTION                       ");
                buf.Append("      , B.CONTEXT_CLASS                     ");
                buf.Append("      , A.CHECKBOX_DESC                     ");
                buf.Append("      , A.CHECKBOX_SELECT                   ");
                buf.Append("   FROM CTX_MST_PP A                        ");
                buf.Append("        JOIN CTX_CONTEXT_MST_PP B           ");
                buf.Append("          ON B.RAWID = A.CONTEXT_RAWID      ");
                buf.Append("        JOIN CODE_MST_PP C                  ");
                buf.Append("          ON C.CODE     = A.CONTROL_TYPE_CD ");
                buf.Append("         AND C.CATEGORY = 'CONTROL_TYPE'    ");
                buf.Append("        JOIN CTX_CONDITION_MST_PP D         ");
                buf.AppendFormat("    ON D.PAGE_NAME = '{0}'            ", pageName);
                buf.Append("         AND D.RAWID     = A.PAGE_RAWID     ");
                buf.Append(" ORDER BY CTX_LEVEL ASC                     ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //DynamicCondition?먯꽌 ?ъ슜?섎뒗 Control?ㅼ쓣 媛吏怨??⑤떎.
        public virtual DataSet getConditionControlType()
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append(" SELECT CODE                      ");
                buf.Append("      , NAME                      ");
                buf.Append("   FROM CODE_MST_PP               ");
                buf.Append("  WHERE CATEGORY = 'CONTROL_TYPE' ");
                buf.Append(" ORDER BY NAME                    ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //DynamicContext??Context蹂?遺紐?Component瑜??뺤쓽?쒕떎. 
        public virtual DataSet getCtxColumnMstPp(string rawid)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append(" SELECT A.RAWID     AS CTX_RAWID                            ");
                buf.Append("      , A.CTX_LEVEL                                         ");
                buf.Append("      , A.CONTEXT_RAWID                                     ");
                buf.Append("      , A.VIEW_NAME                                         ");
                buf.Append("      , A.UI_LABEL                                          ");
                buf.Append("      , A.CONTROL_TYPE_CD                                   ");
                buf.Append("      , A.NAME      AS CONTROL_TYPE                         ");
                buf.Append("      , B.PARENT_WHERE                                      ");
                buf.Append("      , B.RESERVED1 AS SYNTAX                               ");
                buf.Append("      , B.RAWID                                             ");
                buf.Append("   FROM     (SELECT RAWID                                   ");
                buf.Append("                  , VIEW_NAME                               ");
                buf.Append("                  , B.CTX_LEVEL                             ");
                buf.Append("                  , UI_LABEL                                ");
                buf.Append("                  , B.CONTEXT_RAWID                         ");
                buf.Append("                  , B.CONTROL_TYPE_CD                       ");
                buf.Append("                  , B.NAME                                  ");
                buf.Append("               FROM (SELECT A.RAWID                         ");
                buf.Append("                          , A.PAGE_RAWID                    ");
                buf.Append("                          , A.CONTEXT_RAWID                 ");
                buf.Append("                          , A.CTX_LEVEL                     ");
                buf.Append("                          , B.VIEW_NAME                     ");
                buf.Append("                       FROM CTX_MST_PP A                    ");
                buf.Append("                            JOIN CTX_CONTEXT_MST_PP B       ");
                buf.Append("                              ON B.RAWID = A.CONTEXT_RAWID  ");
                buf.AppendFormat("                WHERE A.RAWID = '{0}' ) A             ", rawid);
                buf.Append("                  , (SELECT PAGE_RAWID                      ");
                buf.Append("                          , CTX_LEVEL                       ");
                buf.Append("                          , UI_LABEL                        ");
                buf.Append("                          , CONTEXT_RAWID                   ");
                buf.Append("                          , CONTROL_TYPE_CD                 ");
                buf.Append("                          , NAME                            ");
                buf.Append("                       FROM CTX_MST_PP A                    ");
                buf.Append("                            JOIN CODE_MST_PP B              ");
                buf.Append("                              ON B.CODE = A.CONTROL_TYPE_CD ");
                buf.Append("                      WHERE B.CATEGORY = 'CONTROL_TYPE') B  ");
                buf.Append("              WHERE A.PAGE_RAWID = B.PAGE_RAWID             ");
                buf.Append("                AND A.CTX_LEVEL > B.CTX_LEVEL) A            ");
                buf.Append("        LEFT OUTER JOIN CTX_COLUMN_MST_PP B                 ");
                buf.Append("                     ON B.CTX_RAWID      = A.RAWID          ");
                buf.Append("                    AND B.PARENT_CONTROL = A.CONTEXT_RAWID  ");
                buf.Append(" ORDER BY CTX_LEVEL                                         ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //CtxColumnMstPp ?뚯씠釉붿뿉 ?곗씠?곕? ??ν븳?? 
        public virtual int SaveCtxColumnMstPp(DataSet spreadData)
        {
            var result = 0;
            var sql =
                @"  SELECT COUNT(1)
                      FROM CTX_COLUMN_MST_PP
                     WHERE CTX_RAWID      = :vCTX_RAWID
                       AND PARENT_CONTROL = :vPARENT_CONTROL ";

            try
            {
                var table = "CTX_COLUMN_MST_PP";
                base.BeginTrans();
                if (spreadData.Tables["UPDATE"] != null)
                {
                    for (var i = 0; i < spreadData.Tables["UPDATE"].Rows.Count; i++)
                    {
                        var whereFieldData = new LinkedList();
                        whereFieldData.Add("vCTX_RAWID", spreadData.Tables["UPDATE"].Rows[i]["CTX_RAWID"].ToString());
                        whereFieldData.Add("vPARENT_CONTROL", spreadData.Tables["UPDATE"].Rows[i]["CONTEXT_RAWID"].ToString());

                        var ds = base.Query(sql, whereFieldData);

                        //데이터가 있는지 없는지를 우선 판단해야 한다. 
                        if (ds.Tables[0].Rows[0][0].ToString() == "0")
                        {
                            //Insert瑜??섍퀬 Unique???먮윭媛 諛쒖깮?섎㈃, Update瑜??쒕떎. 
                            var fieldData = new LinkedList();
                            fieldData.Add("RAWID+SEQ_CTX_COLUMN_MST_PP.NEXTVAL", "");
                            fieldData.Add("CTX_RAWID", spreadData.Tables["UPDATE"].Rows[i]["CTX_RAWID"].ToString());
                            fieldData.Add("PARENT_CONTROL", spreadData.Tables["UPDATE"].Rows[i]["CONTEXT_RAWID"].ToString());
                            fieldData.Add("PARENT_WHERE", spreadData.Tables["UPDATE"].Rows[i]["PARENT_WHERE"].ToString());
                            fieldData.Add("RESERVED1", spreadData.Tables["UPDATE"].Rows[i]["SYNTAX"].ToString());
                            fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
                            Insert(table, fieldData);
                        }
                        else 
                        {
                            var fieldData = new LinkedList();
                            var whereQuery = " WHERE CTX_RAWID = :vCTX_RAWID AND PARENT_CONTROL = :vPARENT_CONTROL ";
                            var whereData = new LinkedList();

                            fieldData.Add("PARENT_WHERE", spreadData.Tables["UPDATE"].Rows[i]["PARENT_WHERE"].ToString());
                            fieldData.Add("RESERVED1", spreadData.Tables["UPDATE"].Rows[i]["SYNTAX"].ToString());
                            fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");

                            whereData.Add("vCTX_RAWID", spreadData.Tables["UPDATE"].Rows[i]["CTX_RAWID"].ToString());
                            whereData.Add("vPARENT_CONTROL", spreadData.Tables["UPDATE"].Rows[i]["CONTEXT_RAWID"].ToString());

                            Update(table, fieldData, whereQuery, whereData);
                        }
                    }
                }
                base.Commit();
                //?뺤긽?곸쑝濡?COMMIT???덉쑝硫?洹멸쾬? ?뺤긽?곸씤 泥섎━?대떎.
                //洹몃젃湲??뚮Ц??RESULT??1??由ы꽩?댁빞 ?쒕떎. 
                result = 1;
            }
            catch (Exception ex)
            {
                DSUtil.GetResultSucceed(spreadData);
                base.RollBack();
                throw ex;
            }
            finally
            {
                base.Close();
            }
            return result;
        }

        public DataSet getDynamicCondition(string Condition_Key)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append("      SELECT B.CONTEXT_RAWID                ");
                buf.Append("           , B.CONTROL_TYPE_CD              ");
                buf.Append("           , B.CONTROL_WIDTH                ");
                buf.Append("           , B.CTX_LEVEL                    ");
                buf.Append("           , B.INCLUDE_ALL                  ");
                buf.Append("           , B.UI_LABEL                     ");
                buf.Append("           , C.VIEW_NAME                    ");
                buf.Append("           , C.VALUE_FIELD                  ");
                buf.Append("           , C.DISP_FIELD                   ");
                buf.Append("           , C.WHERE_SYNTAX                 ");
                buf.Append("           , C.ORDER_SYNTAX                 ");
                buf.Append("        FROM CTX_CONDITION_MST_PP A         ");
                buf.Append("             JOIN CTX_MST_PP B              ");
                buf.Append("               ON B.PAGE_RAWID = A.RAWID    ");
                buf.Append("             JOIN CTX_CONTEXT_MST_PP C      ");
                buf.Append("               ON C.RAWID = B.CONTEXT_RAWID ");
                buf.AppendFormat(" WHERE A.PAGE_NAME = '{0}'            ", Condition_Key);
                buf.Append("      ORDER BY B.CTX_LEVEL ASC              ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //DynamicCondition??Setting 媛믪쓣 媛吏怨????Condition Control???앹꽦?쒕떎.
        public DataSet getConditionBar(string _PageKey)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append("       SELECT C.CONTEXT_ID                   ");
                buf.Append("            , C.CONTEXT_NAME                 ");
                buf.Append("            , B.RAWID                        ");
                buf.Append("            , A.CONDITION_WIDTH              ");
                buf.Append("            , B.CONTEXT_RAWID                ");
                buf.Append("            , B.CONTROL_TYPE_CD              ");
                buf.Append("            , B.CONTROL_WIDTH                ");
                buf.Append("            , B.CTX_LEVEL                    ");
                buf.Append("            , B.INCLUDE_ALL                  ");
                buf.Append("            , B.UI_LABEL                     ");
                buf.Append("            , C.VIEW_NAME                    ");
                buf.Append("            , C.VALUE_FIELD                  ");
                buf.Append("            , C.DISP_FIELD                   ");
                buf.Append("            , C.WHERE_SYNTAX                 ");
                buf.Append("            , C.ORDER_SYNTAX                 ");
                buf.Append("            , C.CONTEXT_DLLS                 ");
                buf.Append("            , C.CONTEXT_CLASS                ");
                buf.Append("            , B.CHECKBOX_DESC                ");
                buf.Append("            , B.CHECKBOX_SELECT              ");
                buf.Append("         FROM CTX_CONDITION_MST_PP A         ");
                buf.Append("              JOIN CTX_MST_PP B              ");
                buf.Append("                ON B.PAGE_RAWID = A.RAWID    ");
                buf.Append("              JOIN CTX_CONTEXT_MST_PP C      ");
                buf.Append("                ON C.RAWID = B.CONTEXT_RAWID ");
                buf.AppendFormat("  WHERE A.PAGE_NAME = '{0}'            ", _PageKey);
                buf.AppendFormat("    AND A.DC_NAME   = '{0}'            ", _PageKey);
                buf.Append("       ORDER BY B.CTX_LEVEL ASC              ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //DynamicCondition??Setting 媛믩뱾???댁슜?댁꽌 荑쇰━瑜??ㅽ뻾?쒓퀬 Combo諛뺤뒪 諛?CheckCombo??Item???곗씠?곕? ?ｌ뼱以??
        public virtual DataSet MakeControlQuery(byte[] bytes)
        {
            var cabinet = new LinkedList();
            cabinet.SetSerialData(bytes);

            var cp = (ComponentProperty)cabinet["ComponentProperty"];

            var SubWhereField = cp.COMPONENTCOLUMN;
            var WhereValue = (LinkedList)cabinet["SubWhereValue"];


            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                if (cp.INCLUDE_ALL == "TRUE" && cp.CONTROL_TYPE_CD == "CB")
                {
                    string table = DBType.ToUpper() == "GAUSS" ? "SYS_DUMMY" : "DUAL";
                    buf.AppendFormat(" SELECT NULL AS VALUE_FIELD, 'ALL' AS DISP_FIELD, NULL AS {0} FROM " + table + " UNION ALL ", cp.ORDER_SYNTAX);
                }

                buf.Append("  SELECT DISTINCT VALUE_FIELD               ");
                buf.Append("       , TO_CHAR(DISP_FIELD) AS DISP_FIELD  ");
                buf.AppendFormat(" , {0}                                ", cp.ORDER_SYNTAX);
                buf.Append("    FROM (                                  ");
                buf.Append("          SELECT                            ");
                buf.AppendFormat("           {0} AS VALUE_FIELD         ", cp.VALUE_FIELD);
                buf.AppendFormat("         , {0} AS DISP_FIELD          ", cp.DISP_FIELD);
                buf.AppendFormat("         , {0}                        ", cp.ORDER_SYNTAX);
                buf.AppendFormat("      FROM {0}                        ", cp.VIEW_NAME);
                buf.Append("           WHERE 1=1                        ");
                buf.AppendFormat("       AND {0} IS NOT NULL            ", cp.VALUE_FIELD);

                if (!string.IsNullOrEmpty(cp.WHERE_SYNTAX))
                {
                    buf.AppendFormat("   AND {0}                        ", cp.WHERE_SYNTAX);
                }

                for (var i = 0; i < SubWhereField.Length; i++)
                {
                    var cc = SubWhereField[i];

                    //    1. User Control???꾨땺 寃쎌슦
                    if (cc.CONTROL_TYPE_CD != "USER")
                    {
                        //where 議곌굔???덇퀬......
                        if (!string.IsNullOrEmpty(cc.PARENT_WHERE))
                        {
                            //?섏뼱??蹂?섏뿉 ?대떦 媛믪씠 ?덉쑝硫?...
                            if (WhereValue.Contains(cc.CONTEXT_ID) && getWhereField((DataTable)WhereValue[cc.CONTEXT_ID]) != "''")
                            {
                                //Syntax가 있으면 그것을 사용한다. 
                                if (!string.IsNullOrEmpty(cc.SYNTAX))
                                {
                                    buf.AppendFormat(" AND {0} {1} ({2}) ", cc.PARENT_WHERE, cc.SYNTAX, getWhereField((DataTable)WhereValue[cc.CONTEXT_ID]));
                                }
                                else
                                {
                                    buf.AppendFormat(" AND {0} IN ({1}) ", cc.PARENT_WHERE, getWhereField((DataTable)WhereValue[cc.CONTEXT_ID]));
                                }
                            }
                        }
                    }
                    //    2. User Control??寃쎌슦??
                    else
                    {
                        //where 議곌굔???덇퀬.....
                        if (!string.IsNullOrEmpty(cc.WHERE_FIELD))
                        {
                            //?섏뼱??蹂?섏뿉 ?대떦 媛믪씠 ?덉쑝硫?...
                            if (WhereValue.Contains(cc.WHERE_VALUE) && getWhereField((DataTable)WhereValue[cc.WHERE_VALUE]) != "''")
                            {
                                var innerQuery = new StringBuilder();
                                innerQuery.AppendFormat(cc.WHERE_FIELD, getWhereField((DataTable)WhereValue[cc.WHERE_VALUE]));

                                buf.AppendFormat(" AND {0} ", innerQuery);
                            }
                        }
                    }

                }
                //Order by 가 Null 이 아닐 경우
                if (cp.ORDER_SYNTAX != null)
                {
                    buf.AppendFormat("        ORDER BY {0} ASC                      ", cp.ORDER_SYNTAX);
                }
                buf.AppendFormat("    ) ORDER BY {0} ASC NULLS FIRST", cp.ORDER_SYNTAX);

                Console.WriteLine(buf.ToString());

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public string getWhereField(DataTable _dt)
        {
            var result = "";
            for (var i = 0; i < _dt.Rows.Count; i++)
            {
                result = result + String.Format("'{0}',", _dt.Rows[i]["DISPLAYDATA"]);
            }
            if (result.Length != 0)
            {
                if (result.LastIndexOf(",") == result.Length - 1)
                    result = result.Remove(result.Length - 1, 1);
            }
            else {
                result = "''";
            }
            return result;
        }

        public DataSet getCOMPONENTCOLUMN(string _PageKey, int Context_Rawid)
        {
            DataSet ds;
            
            try
            {
                var buf = new StringBuilder();
                buf.Append("       SELECT C.CONTEXT_ID                           ");
                buf.Append("            , UI_LABEL                               ");
                buf.Append("            , PARENT_WHERE                           ");
                buf.Append("            , D.RESERVED1 AS SYNTAX                  ");
                buf.Append("            , B.CONTROL_TYPE_CD                      ");
                buf.Append("            , D.RAWID                                ");
                buf.Append("            , E.WHERE_FIELD                          ");
                buf.Append("            , E.WHERE_VALUE                          ");
                buf.Append("         FROM CTX_CONDITION_MST_PP A                 ");
                buf.Append("              JOIN CTX_MST_PP B                      ");
                buf.Append("                ON B.PAGE_RAWID = A.RAWID            ");
                buf.Append("              JOIN CTX_CONTEXT_MST_PP C              ");
                buf.Append("                ON C.RAWID = B.CONTEXT_RAWID         ");
                buf.Append("              JOIN CTX_COLUMN_MST_PP D               ");
                buf.Append("                ON D.PARENT_CONTROL = C.RAWID        ");
                buf.AppendFormat("         AND D.CTX_RAWID      = '{0}'          ", Context_Rawid);
                buf.Append("               AND D.PARENT_WHERE  <> '*'            ");
                buf.Append("              LEFT OUTER JOIN CTX_SUBCOLUMN_MST_PP E ");
                buf.Append("                ON E.PARENT_RAWID = D.RAWID          ");
                buf.AppendFormat("  WHERE A.PAGE_NAME = '{0}'                    ", _PageKey);
                buf.AppendFormat("    AND A.DC_NAME   = '{0}'                    ", _PageKey);
                buf.Append("       ORDER BY CTX_RAWID, CTX_LEVEL ASC             ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public virtual DataSet getCtxColumnInformation(string Rawid)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append(" SELECT '' AS VALUEFIELD                                     ");
                buf.Append("      , '' AS DISPLAYFIELD                                   ");
                buf.Append("   FROM DUAL                                                 ");
                buf.Append(" UNION ALL                                                   ");
                buf.Append(" SELECT COLUMN_NAME AS VALUEFIELD                            ");
                buf.Append("      , COLUMN_NAME AS DISPLAYFIELD                          ");
                buf.Append("   FROM USER_COL_COMMENTS                                    ");
                buf.Append("  WHERE TABLE_NAME IN (SELECT VIEW_NAME                      ");
                buf.Append("                         FROM CTX_MST_PP A                   ");
                buf.Append("                              JOIN CTX_CONTEXT_MST_PP B      ");
                buf.Append("                                ON B.RAWID = A.CONTEXT_RAWID ");
                buf.AppendFormat("                  WHERE A.RAWID = '{0}')               ", Rawid);

                string query = buf.ToString();
                /**
                 * [eCommonC] SQL Migration to ANSISQL
                 * Edward 2021.03.30
                 * Dependency GaussDB : USER_COL_COMMENTS ==> MY_COL_COMMENTS
                 */
                query = DBType.ToUpper() == "GAUSS" ? query.Replace("DUAL", "SYS_DUMMY") : query;
                query = DBType.ToUpper() == "GAUSS" ? query.Replace("USER_COL_COMMENTS", "MY_COL_COMMENTS") : query;

                ds = base.Query(query); // buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public virtual DataSet getCtxSubColumnMstPp(string Rawid)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append("       SELECT RAWID                ");
                buf.Append("            , PARENT_RAWID         ");
                buf.Append("            , WHERE_FIELD          ");
                buf.Append("            , WHERE_VALUE          ");
                buf.Append("         FROM CTX_SUBCOLUMN_MST_PP ");
                buf.AppendFormat("  WHERE PARENT_RAWID = {0}   ", Rawid);
                buf.Append("       ORDER BY RAWID ASC          ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public virtual int SaveCtxSubColumnMstPp(DataSet saveData)
        {
            var result = 0;
            try
            {
                const string tablename = "CTX_SUBCOLUMN_MST_PP";
                const string whereQuery = " WHERE RAWID  = :vRAWID ";

                base.BeginTrans();

                if (saveData.Tables["INSERT"] != null)
                {
                    for (var i = 0; i < saveData.Tables["INSERT"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();
                        fieldData.Add("RAWID+SEQ_CTX_CONTEXT_MST_PP.NEXTVAL", "");
                        fieldData.Add("PARENT_RAWID", saveData.Tables["INSERT"].Rows[i]["PARENT_RAWID"].ToString());
                        fieldData.Add("WHERE_FIELD", saveData.Tables["INSERT"].Rows[i]["WHERE_FIELD"].ToString());
                        fieldData.Add("WHERE_VALUE", saveData.Tables["INSERT"].Rows[i]["WHERE_VALUE"].ToString());
                        fieldData.Add("CREATE_DTTS+SYSDATE", "");
                        base.Insert(tablename, fieldData);
                    }
                }
                if (saveData.Tables["UPDATE"] != null)
                {
                    for (var i = 0; i < saveData.Tables["UPDATE"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();
                        var whereData = new LinkedList();

                        whereData.Add("RAWID", saveData.Tables["UPDATE"].Rows[i]["RAWID"].ToString());
                        fieldData.Add("PARENT_RAWID", saveData.Tables["UPDATE"].Rows[i]["PARENT_RAWID"].ToString());
                        fieldData.Add("WHERE_FIELD", saveData.Tables["UPDATE"].Rows[i]["WHERE_FIELD"].ToString());
                        fieldData.Add("WHERE_VALUE", saveData.Tables["UPDATE"].Rows[i]["WHERE_VALUE"].ToString());
                        fieldData.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");
                        base.Update(tablename, fieldData, whereQuery, whereData);
                    }
                }
                if (saveData.Tables["DELETE"] != null)
                {
                    for (var i = 0; i < saveData.Tables["DELETE"].Rows.Count; i++)
                    {
                        var whereData = new LinkedList();
                        whereData.Add("vRAWID", saveData.Tables["DELETE"].Rows[i]["RAWID"].ToString());

                        base.Delete(tablename, whereQuery, whereData);
                    }
                }
                base.Commit();
                //?뺤긽?곸쑝濡?COMMIT???덉쑝硫?洹멸쾬? ?뺤긽?곸씤 泥섎━?대떎.
                //洹몃젃湲??뚮Ц??RESULT??1??由ы꽩?댁빞 ?쒕떎. 
                result = 1;
            }
            catch (Exception ex)
            {
                DSUtil.GetResultSucceed(saveData);
                base.RollBack();
                throw ex;
            }
            finally
            {
                base.Close();
            }
            return result;
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't use MPA Product
         */
        //public virtual DataSet getMPATableList()
        //{
        //    DataSet ds;

        //    try
        //    {
        //        var buf = new StringBuilder();
        //        buf.Append("      SELECT distinct table_name                                                      ");
        //        buf.Append("        FROM all_tables                                                               ");
        //        buf.Append("       WHERE owner IN ('BUSANMPA', 'EESDB', 'TANGJUNGMPA', 'EESADM', 'INNOLUX')       ");
        //        buf.Append("         AND table_name NOT LIKE '%PMM'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%RMS'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%LSS'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%0526'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0705'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0729'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0104'                                              ");
        //        buf.Append("         AND table_name NOT LIKE 'BIN%'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%0228'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0724'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0305'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0701'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0807'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%20080731'                                          ");
        //        buf.Append("         AND table_name NOT LIKE '%FDC'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%0627'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0219'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0402'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0219'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0122'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0115'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%_T'                                                ");
        //        buf.Append("         AND table_name NOT LIKE '%0121'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%R2R'                                               ");
        //        buf.Append("         AND table_name NOT LIKE 'RMM%'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%ILS%'                                              ");
        //        buf.Append("    ORDER BY table_name                                                               ");

        //        ds = base.Query(buf.ToString());

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
        //        }
        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    return ds;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't use MPA Product
         */
        //public virtual DataSet getMPAColumnList(string Tablename)
        //{
        //    DataSet ds;

        //    try
        //    {
        //        var query = @"SELECT   owner, table_name, column_name, data_type, data_length, column_id, data_default
        //                        FROM all_tab_columns
        //                       WHERE owner IN ('BUSANMPA', 'EESDB', 'TANGJUNGMPA', 'EESADM', 'INNOLUX')
        //                         AND table_name NOT LIKE '%PMM'
        //                         AND table_name NOT LIKE '%RMS'
        //                         AND table_name NOT LIKE '%LSS'
        //                         AND table_name NOT LIKE '%0526'
        //                         AND table_name NOT LIKE '%0705'
        //                         AND table_name NOT LIKE '%0729'
        //                         AND table_name NOT LIKE '%0104'
        //                         AND table_name NOT LIKE 'BIN%'
        //                         AND table_name NOT LIKE '%0228'
        //                         AND table_name NOT LIKE '%0724'
        //                         AND table_name NOT LIKE '%0305'
        //                         AND table_name NOT LIKE '%0701'
        //                         AND table_name NOT LIKE '%0807'
        //                         AND table_name NOT LIKE '%20080731'
        //                         AND table_name NOT LIKE '%FDC'
        //                         AND table_name NOT LIKE '%0627'
        //                         AND table_name NOT LIKE '%0219'
        //                         AND table_name NOT LIKE '%0402'
        //                         AND table_name NOT LIKE '%0219'
        //                         AND table_name NOT LIKE '%0122'
        //                         AND table_name NOT LIKE '%0115'
        //                         AND table_name NOT LIKE '%_T'
        //                         AND table_name NOT LIKE '%0121'
        //                         AND table_name NOT LIKE '%R2R'
        //                         AND table_name NOT LIKE 'RMM%'
        //                         AND table_name NOT LIKE '%ILS%'
        //                         AND table_name = '"+Tablename+"' ORDER BY table_name, column_id";

        //        ds = base.Query(query);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
        //        }
        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    return ds;
        //}

        public virtual DataSet getTimeData()
        {
            DataSet ds;
            try
            {
                var query = 
                    @" SELECT CUTOFF_CYCLE
                            , CUTOFF_KIND
                            , CUTOFF_CODE
                            , FROM_TIME
                            , TO_TIME
                            , DURATION
                        FROM CTX_TIME_MST_PP
                        WHERE USE_YN = 'Y'
                    ORDER BY RAWID ";

                ds = base.Query(query);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public virtual DataSet getConditionAppName() 
        {
            DataSet ds;
            try
            {
                var query =
                    @" SELECT DISTINCT APP_NAME 
                         FROM CTX_CONDITION_MST_PP ";

                ds = base.Query(query);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public virtual DataSet getDynamicConditionAllData(string App_Name)
        {
            var dsResult = new DataSet();

            try
            {
                var query = new StringBuilder();
                query.Append(" SELECT APP_NAME             ");
                query.Append("      , PAGE_NAME            ");
                query.Append("      , DESCRIPTION          ");
                query.Append("      , DC_NAME              ");
                query.Append("      , ACTIVE_YN            ");
                query.Append("      , SEARCH_BOTTOM_YN     ");
                query.Append("      , CONDITION_WIDTH      ");
                query.Append("   FROM CTX_CONDITION_MST_PP ");

                if (!string.IsNullOrEmpty(App_Name)) {
                    query.AppendFormat(" WHERE APP_NAME = '{0}' ", App_Name);
                }
                var dsTemp = this.Query(query.ToString());
                var dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_CONDITION_MST_PP";
                dsResult.Tables.Add(dt);

                query = new StringBuilder();
                query.Append(" SELECT CONTEXT_ID                                                  ");
                query.Append("      , CONTEXT_NAME                                                ");
                query.Append("      , VIEW_NAME                                                   ");
                query.Append("      , VALUE_FIELD                                                 ");
                query.Append("      , DISP_FIELD                                                  ");
                query.Append("      , WHERE_SYNTAX                                                ");
                query.Append("      , ORDER_SYNTAX                                                ");
                query.Append("      , CONTEXT_DLLS                                                ");
                query.Append("      , CONTEXT_CLASS                                               ");
                query.Append("   FROM CTX_CONTEXT_MST_PP                                          ");
                query.Append("  WHERE RAWID IN (SELECT DISTINCT CONTEXT_RAWID                     ");
                query.Append("                    FROM CTX_MST_PP                                 ");
                query.Append("                   WHERE PAGE_RAWID IN (SELECT DISTINCT             ");
                query.Append("                                               RAWID                ");
                query.Append("                                          FROM CTX_CONDITION_MST_PP ");

                if (!string.IsNullOrEmpty(App_Name))
                {
                    query.AppendFormat(" WHERE APP_NAME = '{0}' ", App_Name);
                }
                query.Append(")) ");

                //MemoryTool.DataSetRelease(ref dsTemp);
                //MemoryTool.DataTableRelease(ref dt);

                dsTemp = Query(query.ToString());
                dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_CONTEXT_MST_PP";
                dsResult.Tables.Add(dt);

                query = new StringBuilder();
                query.Append(" SELECT B.PAGE_NAME                    ");
                query.Append("      , B.DC_NAME                      ");
                query.Append("      , C.CONTEXT_ID                   ");
                query.Append("      , C.CONTEXT_NAME                 ");
                query.Append("      , A.CONTROL_TYPE_CD              ");
                query.Append("      , A.CONTROL_WIDTH                ");
                query.Append("      , A.CTX_LEVEL                    ");
                query.Append("      , A.INCLUDE_ALL                  ");
                query.Append("      , A.UI_LABEL                     ");
                query.Append("      , A.CHECKBOX_DESC                ");
                query.Append("      , A.CHECKBOX_SELECT              ");
                query.Append("      , A.CONTROL_PROPERTY             ");
                query.Append("      , A.CONTROL_GROUP                ");
                query.Append("      , A.CONTROL_GROUP_PROPERTY       ");
                query.Append("   FROM CTX_MST_PP A                   ");
                query.Append("        JOIN CTX_CONDITION_MST_PP B    ");
                query.Append("          ON B.RAWID = A.PAGE_RAWID    ");
                query.Append("        JOIN CTX_CONTEXT_MST_PP C      ");
                query.Append("          ON C.RAWID = A.CONTEXT_RAWID ");
                query.Append("  WHERE 1 = 1                          ");

                if (!string.IsNullOrEmpty(App_Name))
                {
                    query.AppendFormat(" AND B.APP_NAME='{0}' ", App_Name);
                }
                
                dsTemp = this.Query(query.ToString());
                dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_MST_PP";
                dsResult.Tables.Add(dt);

                query = new StringBuilder();
                query.Append(" SELECT PAGE_NAME                                 ");
                query.Append("      , DC_NAME                                   ");
                query.Append("      , CONTEXT_NAME                              ");
                query.Append("      , UI_LABEL                                  ");
                query.Append("      , PARENT_ID                                 ");
                query.Append("      , PARENT_NAME                               ");
                query.Append("      , PARENT_WHERE                              ");
                query.Append("   FROM (SELECT B.PAGE_NAME                       ");
                query.Append("              , B.DC_NAME                         ");
                query.Append("              , C.CONTEXT_NAME                    ");
                query.Append("              , A.UI_LABEL                        ");
                query.Append("              , (SELECT CONTEXT_ID                ");
                query.Append("                   FROM CTX_CONTEXT_MST_PP        ");
                query.Append("                  WHERE RAWID = D.PARENT_CONTROL) ");
                query.Append("                    AS PARENT_ID                  ");
                query.Append("              , (SELECT CONTEXT_NAME              ");
                query.Append("                   FROM CTX_CONTEXT_MST_PP        ");
                query.Append("                  WHERE RAWID = D.PARENT_CONTROL) ");
                query.Append("                    AS PARENT_NAME                ");
                query.Append("              , D.PARENT_WHERE                    ");
                query.Append("           FROM CTX_MST_PP A                      ");
                query.Append("                JOIN CTX_CONDITION_MST_PP B       ");
                query.Append("                  ON B.RAWID = A.PAGE_RAWID       ");
                query.Append("                JOIN CTX_CONTEXT_MST_PP C         ");
                query.Append("                  ON C.RAWID = A.CONTEXT_RAWID    ");
                query.Append("                JOIN CTX_COLUMN_MST_PP D          ");
                query.Append("                  ON D.CTX_RAWID = A.RAWID        ");
                query.Append("          WHERE 1 = 1                             ");

                if (!string.IsNullOrEmpty(App_Name))
                {
                    query.AppendFormat(" AND B.APP_NAME = '{0}' ", App_Name);
                }
                query.Append(" ) ");
                query.Append("             WHERE LENGTH (PARENT_ID) > 0 AND LENGTH (PARENT_NAME) > 0  ");

                //MemoryTool.DataSetRelease(ref dsTemp);
                //MemoryTool.DataTableRelease(ref dt);

                dsTemp = this.Query(query.ToString());
                dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_COLUMN_MST_PP";
                dsResult.Tables.Add(dt);

                query = new StringBuilder();
                query.Append(" SELECT PAGE_NAME                                                ");
                query.Append("      , DC_NAME                                                  ");
                query.Append("      , UI_LABEL                                                 ");
                query.Append("      , CONTEXT_ID                                               ");
                query.Append("      , CONTEXT_NAME                                             ");
                query.Append("      , PARENT_ID                                                ");
                query.Append("      , PARENT_NAME                                              ");
                query.Append("      , WHERE_FIELD                                              ");
                query.Append("      , WHERE_VALUE                                              ");
                query.Append("   FROM (SELECT A.APP_NAME                                       ");
                query.Append("              , A.PAGE_NAME                                      ");
                query.Append("              , A.DC_NAME                                        ");
                query.Append("              , B.CONTEXT_ID                                     ");
                query.Append("              , B.CONTEXT_NAME                                   ");
                query.Append("              , C.UI_LABEL                                       ");
                query.Append("              , D.PARENT_CONTROL                                 ");
                query.Append("              , D.RAWID                                          ");
                query.Append("              , (SELECT CONTEXT_ID                               ");
                query.Append("                   FROM CTX_CONTEXT_MST_PP                       ");
                query.Append("                  WHERE RAWID = D.PARENT_CONTROL) AS PARENT_ID   ");
                query.Append("              , (SELECT CONTEXT_NAME                             ");
                query.Append("                   FROM CTX_CONTEXT_MST_PP                       ");
                query.Append("                  WHERE RAWID = D.PARENT_CONTROL) AS PARENT_NAME ");
                query.Append("              , E.WHERE_FIELD                                    ");
                query.Append("              , E.WHERE_VALUE                                    ");
                query.Append("           FROM CTX_CONDITION_MST_PP A                           ");
                query.Append("                JOIN CTX_MST_PP C                                ");
                query.Append("                  ON C.PAGE_RAWID = A.RAWID                      ");
                query.Append("                JOIN CTX_CONTEXT_MST_PP B                        ");
                query.Append("                  ON B.RAWID = C.CONTEXT_RAWID                   ");
                query.Append("                JOIN CTX_COLUMN_MST_PP D                         ");
                query.Append("                  ON D.CTX_RAWID = C.RAWID                       ");
                query.Append("                JOIN CTX_SUBCOLUMN_MST_PP E                      ");
                query.Append("                  ON E.PARENT_RAWID = D.RAWID                    ");
                query.Append("          WHERE 1 = 1                                            ");

                if (!string.IsNullOrEmpty(App_Name))
                {
                    query.AppendFormat(" AND A.APP_NAME='{0}' ", App_Name);
                }
                query.Append("   ) ");

                dsTemp = this.Query(query.ToString());
                dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_SUBCOLUMN_MST_PP";
                dsResult.Tables.Add(dt);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(dsResult, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dsResult;
        }

        public virtual DataSet GetPublicDataTypeList(string page_key)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append(" SELECT A.CODE                                     ");
                buf.Append("      , A.NAME                                     ");
                buf.Append("   FROM CODE_MST_PP A                              ");
                buf.Append("        JOIN (SELECT DISTINCT PUBLIC_TYPE          ");
                buf.Append("                FROM USER_FAVORITECONDITION_MST_PP ");
                buf.AppendFormat("         WHERE PAGE_KEY = '{0}') B           ", page_key);
                buf.Append("          ON B.PUBLIC_TYPE = A.CODE                ");
                buf.Append("  WHERE A.CATEGORY = 'FAVORITE_PUBLIC_TYPE'        ");
                buf.Append(" ORDER BY A.NAME                                   ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }

            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }
        public virtual DataSet GetPublicDataValueList(string page_key,string publicDataType)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append("       SELECT DISTINCT PUBLIC_VALUE         ");
                buf.Append("         FROM USER_FAVORITECONDITION_MST_PP ");
                buf.AppendFormat("  WHERE PAGE_KEY    = '{0}'           ", page_key);
                buf.AppendFormat("    AND PUBLIC_TYPE = '{0}'           ", publicDataType);
                buf.Append("       ORDER BY PUBLIC_VALUE                ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }

            catch (Exception ex)
            {
                throw ex;
            }

            return ds;

        }
        public virtual DataSet getFavoriteConditionList(string userID, string page_key, string publicDataType, string publicDataValue,string name,bool isPublic)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append(" SELECT A.USER_ID                             ");
                buf.Append("      , A.PAGE_KEY                            ");
                buf.Append("      , B.NAME                                ");
                buf.Append("      , B.DATASET_XML                         ");
                buf.Append("      , A.AUTO_YN                             ");
                buf.Append("      , A.PUBLIC_TYPE                         ");
                buf.Append("      , A.PUBLIC_VALUE                        ");
                buf.Append("      , A.PUBLIC_YN                           ");
                buf.Append("   FROM USER_FAVORITECONDITION_MST_PP A       ");
                buf.Append("        JOIN USER_FAVORITECONDITION_PAGE_PP B ");
                buf.Append("          ON B.MST_RAWID = A.RAWID            ");
                buf.Append("  WHERE 1 = 1                                 ");

                if (!isPublic)
                    buf.AppendFormat("  AND A.USER_ID = '{0}' ", userID);
                else
                {
                    buf.AppendFormat("  AND A.PUBLIC_TYPE = '{0}' ", publicDataType);
                    buf.AppendFormat("  AND A.PUBLIC_VALUE = '{0}' ", publicDataValue);
                }
                buf.AppendFormat("  AND A.PAGE_KEY = '{0}' ", page_key);

                buf.AppendFormat("  AND A.PUBLIC_YN = '{0}' ", isPublic ? "Y" : "N");

                if(name.Length>0)
                    buf.AppendFormat("  AND B.NAME = '{0}' ", name);

                var sOrderBy = Configuration.GetGeneralExtention("dynamic_condition_order", "CREATE_DTTS DESC");
                if (sOrderBy.Trim().Length == 0)
                {
                    sOrderBy = "CREATE_DTTS DESC";
                }
                buf.Append(" ORDER BY B."+sOrderBy);
                
                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public virtual DataSet GetSearchConditionHistory(string userID, string page_key, int day)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();

                buf.Append("       SELECT A.USER_ID                                        ");
                buf.Append("            , A.PAGE_KEY                                       ");
                buf.Append("            , B.NAME                                           ");
                buf.Append("            , B.DATASET_XML                                    ");
                buf.Append("         FROM USER_SEARCHCONDITION_MST_PP A                    ");
                buf.Append("              JOIN USER_SEARCHCONDITION_PAGE_PP B              ");
                buf.Append("                ON B.MST_RAWID = A.RAWID                       ");
                buf.Append("               AND B.CREATE_DTTS > SYSTIMESTAMP - " + day + "  ");
                buf.AppendFormat("  WHERE A.USER_ID  = '{0}'                               ", userID);
                buf.AppendFormat("    AND A.PAGE_KEY = '{0}'                               ", page_key);
                buf.Append("       ORDER BY B.CREATE_DTTS DESC                             ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public virtual bool CheckName(string user_id, string page_key, string Name)
        {
            var result = false;
            try
            {            
                var buf = new StringBuilder();
                buf.Append("       SELECT B.NAME                                ");
                buf.Append("         FROM USER_FAVORITECONDITION_MST_PP A       ");
                buf.Append("              JOIN USER_FAVORITECONDITION_PAGE_PP B ");
                buf.Append("                ON B.MST_RAWID = A.RAWID            ");
                buf.AppendFormat("         AND B.NAME = '{0}'                   ", Name);
                buf.AppendFormat("  WHERE A.USER_ID  = '{0}'                    ", user_id);
                buf.AppendFormat("    AND A.PAGE_KEY = '{0}'                    ", page_key);

                var ds = base.Query(buf.ToString());

                if (ds.Tables[0].Rows.Count > 0)
                {
                    result = true;
                }

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        public virtual int SaveFavoriteCondition(string user_id, string auto_Apply, string page_key, string Name, string publicDataType, string publicDataValue, string dataset_xml, bool checkName, string _Sequence,bool isPublic)
        {
            var sSequence = "";

            try
            {
                if (checkName) //Name이 중복 되어 확인 후 삭제 후 Insert
                {
                    DeleteFavoriteCondition(user_id, page_key, Name,publicDataType,publicDataValue,isPublic);
                }

                if (_Sequence.Length == 0)
                {
                    base.BeginTrans();

                    sSequence = this.GetSequence(Definition.SEQ_USER_FAVORITECONDITION_MST).ToString();
                    var fieldData = new LinkedList();

                    fieldData.Add("rawid", sSequence);
                    fieldData.Add("user_id", user_id);
                    fieldData.Add("page_key", page_key);
                    if (isPublic)
                    {
                        fieldData.Add("public_type", publicDataType);
                        fieldData.Add("public_value", publicDataValue);
                        fieldData.Add("public_yn", "Y");
                    }
                    else
                    {
                        fieldData.Add("public_yn", "N");
                    }

                    fieldData.Add("auto_yn", auto_Apply);
                    fieldData.Add("create_dtts", base.GetDBTimeStamp());

                    base.Insert("user_favoritecondition_mst_pp", fieldData);

                    base.Commit();
                }
                else
                    sSequence = _Sequence;

                SaveFavoriteCondition_page(sSequence, dataset_xml, Name);
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return int.Parse(sSequence);
        }

        private void SaveFavoriteCondition_page(string mst_rawid, string dataset_xml, string Name)
        {
            try
            {
                base.BeginTrans();

                var sSequence = this.GetSequence(Definition.SEQ_USER_FAVORITECONDITION_PAG).ToString();
                var fieldData = new LinkedList();

                fieldData.Add("rawid", sSequence);
                fieldData.Add("mst_rawid", mst_rawid);
                fieldData.Add("dataset_xml", dataset_xml);
                fieldData.Add("name", Name);
                fieldData.Add("create_dtts", base.GetDBTimeStamp());

                base.Insert("user_favoritecondition_page_pp", fieldData);

                base.Commit();


            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }
        }

        public virtual int SaveSearchConditionHistory(string user_id, string page_key, string Name, string dataset_xml, string sequence)
        {
            var sSequence = "";

            try
            {
                if (sequence.Length == 0)
                {
                    base.BeginTrans();

                    sSequence = this.GetSequence(Definition.SEQ_USER_SEARCHCONDITION_MST).ToString();
                    var fieldData = new LinkedList();

                    fieldData.Add("rawid", sSequence);
                    fieldData.Add("user_id", user_id);
                    fieldData.Add("page_key", page_key);

                    fieldData.Add("create_dtts", base.GetDBTimeStamp());

                    base.Insert("user_searchcondition_mst_pp", fieldData);

                    base.Commit();
                }
                else
                {
                    sSequence = sequence;
                }

                SaveSearchCondition_Page(sSequence, dataset_xml, Name);
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return int.Parse(sSequence);
        }

        private void SaveSearchCondition_Page(string mst_rawid, string dataset_xml, string Name)
        {
            try
            {
                base.BeginTrans();

                var sSequence = this.GetSequence(Definition.SEQ_USER_SEARCHCONDITION_PAGE).ToString();
                var fieldData = new LinkedList();

                fieldData.Add("rawid", sSequence);
                fieldData.Add("mst_rawid", mst_rawid);
                fieldData.Add("dataset_xml", dataset_xml);
                fieldData.Add("name", Name);
                fieldData.Add("create_dtts", base.GetDBTimeStamp());

                base.Insert("user_searchcondition_page_pp", fieldData);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }
        }


        public virtual int DeleteFavoriteCondition(string user_id, string page_key, string Name, string publicDataType, string publicDataValue,bool isPublic)
        {
            try
            {
                base.BeginTrans();

                var fieldWhere = new LinkedList();
                var sbQuery = new StringBuilder();

                sbQuery.Append(" SELECT DISTINCT MST_RAWID                    ");
                sbQuery.Append("   FROM USER_FAVORITECONDITION_MST_PP A       ");
                sbQuery.Append("        JOIN USER_FAVORITECONDITION_PAGE_PP B ");
                sbQuery.Append("          ON B.MST_RAWID = A.RAWID            ");
                sbQuery.Append("         AND B.NAME      = :vNAME             ");
                sbQuery.Append("  WHERE A.USER_ID  = :vUSER_ID                ");
                sbQuery.Append("    AND A.PAGE_KEY = :vPAGE_KEY               ");

                if (isPublic)
                {
                    sbQuery.Append("    AND A.PUBLIC_TYPE  = :vPUBLIC_TYPE  ");
                    sbQuery.Append("    AND A.PUBLIC_VALUE = :vPUBLIC_VALUE ");
                }
                sbQuery.Append(" AND A.PUBLIC_YN = :vPUBLIC_YN    ");

                fieldWhere.Clear();
                fieldWhere.Add("vNAME", Name);
                fieldWhere.Add("vUSER_ID", user_id);
                fieldWhere.Add("vPAGE_KEY", page_key);

                if (isPublic)
                {
                    fieldWhere.Add("vPUBLIC_TYPE", publicDataType);
                    fieldWhere.Add("vPUBLIC_VALUE", publicDataValue);
                    fieldWhere.Add("vPUBLIC_YN", "Y");
                }
                else
                {
                    fieldWhere.Add("vPUBLIC_YN", "N");
                }

                var ds = base.Query(sbQuery.ToString(), fieldWhere);


                var whereData = new LinkedList();
                var whereQuery = "   WHERE MST_RAWID = :vMST_RAWID ";

                whereData.Add("vMST_RAWID", ds.Tables[0].Rows[0]["mst_rawid"].ToString());
                Delete("user_favoritecondition_page_pp", whereQuery, whereData);

                base.Delete("user_favoritecondition_page_pp", whereQuery, whereData);


                var whereData1 = new LinkedList();
                whereQuery = "        WHERE RAWID = :vMST_RAWID  ";
                whereData1.Add("vMST_RAWID", ds.Tables[0].Rows[0]["mst_rawid"].ToString());

                Delete("user_favoritecondition_mst_pp", whereQuery, whereData1);

                base.Delete("user_favoritecondition_mst_pp", whereQuery, whereData1);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return 1;
        }
    }
}