using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using BISTel.PeakPerformance.Client.SQLHandler;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;

namespace BISTel.Common.Data.Server
{
    public class CustomContext : DataBase
    {
        public DataSet GetContextList(string rawID, string contextID)
        {
            DataSet ds = null;
            StringBuilder buf = new StringBuilder();
            LinkedList ll = new LinkedList();

            try
            {
                buf.Append(" SELECT RAWID                ");
                buf.Append("      , CONTEXT_ID           ");
                buf.Append("      , CONTEXT_DISPLAY_NAME ");
                buf.Append("      , DESCRIPTION          ");
                buf.Append("      , CREATE_DTTS          ");
                buf.Append("      , CREATE_BY            ");
                buf.Append("      , LAST_UPDATE_DTTS     ");
                buf.Append("      , LAST_UPDATE_BY       ");
                buf.Append("   FROM CCR_CONTEXT_MST_PP   ");


                if (String.IsNullOrEmpty(rawID) == false)
                {
                    buf.Append(" WHERE RAWID = :vRAWID ");
                    ll.Add("RvRAWIDAWID", rawID);
                }
                else if (String.IsNullOrEmpty(contextID) == false)
                {
                    buf.Append(" WHERE CONTEXT_ID = :vCONTEXT_ID ");
                    ll.Add("vCONTEXT_ID", contextID);
                }

                ds = base.Query(buf.ToString(), ll);
                if (base.ErrorMessage.Length > 0)
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                else
                    DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", ex.ToString());
            }

            return ds;
        }

        public DataSet GetContextInfo(string context_id)
        {
            DataSet ds = null;
            StringBuilder buf = new StringBuilder();
            LinkedList ll = new LinkedList();

            try
            {
                buf.Append(" SELECT RAWID                                                ");
                buf.Append("      , CONTEXT_ID                                           ");
                buf.Append("      , PROPERTY_ID                                          ");
                buf.Append("      , DISPLAY_NAME                                         ");
                buf.Append("      , DESCRIPTION                                          ");
                buf.Append("      , DATA_TYPE                                            ");
                buf.Append("      , DATA_LENGTH                                          ");
                buf.Append("      , FK_CONTEXT_ID                                        ");
                buf.Append("      , FK_CONTEXT_PROPERTY                                  ");
                buf.Append("      , IS_PK                                                ");
                buf.Append("      , ORDER_INDEX                                          ");
                buf.Append("      , CASE WHEN IS_PK = 'Y' THEN 1 ELSE 0 END AS IS_PK_CHK ");
                buf.Append("      , CREATE_DTTS                                          ");
                buf.Append("      , CREATE_BY                                            ");
                buf.Append("      , LAST_UPDATE_DTTS                                     ");
                buf.Append("      , LAST_UPDATE_BY                                       ");
                buf.Append("   FROM CCR_CONTEXT_PROPERTY_MST_PP                          ");
                buf.Append("  WHERE CONTEXT_ID = :vCONTEXT_ID                            ");
                buf.Append(" ORDER BY ORDER_INDEX                                        ");

                ll.Add("vCONTEXT_ID", context_id);

                ds = base.Query(buf.ToString(), ll);
                if (base.ErrorMessage.Length > 0)
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                else
                    DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", ex.ToString());
            }

            return ds;
        }

        public DataSet GetContextDataCount(string context_id)
        {
            DataSet ds = null;
            StringBuilder buf = new StringBuilder();
            LinkedList ll = new LinkedList();

            try
            {
                buf.Append("      SELECT COUNT(*) ");
                buf.AppendFormat("  FROM {0}      ", context_id);
                ds = base.Query(buf.ToString(), ll);
                if (base.ErrorMessage.Length > 0)
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                else
                    DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                if (ds == null) ds = new DataSet();
                DSUtil.SetResult(ds, 0, "", ex.ToString());
            }

            return ds;
        }

        public DataSet GetContextQueryKey(string queryKey, bool isLike)
        {
            DataSet ds = null;
            StringBuilder buf = new StringBuilder();
            LinkedList ll = new LinkedList();

            try
            {
                /**
                 * [eCommonC] SQL Migration to ANSISQL
                 * Edward 2021.03.30
                 * ANSISQL : DECODE ==> CASE WHEN
                 */
                buf.Append(" SELECT RAWID                        ");
                buf.Append("      , QUERY_KEY                    ");
                buf.Append("      , CUSTOM_YN                    ");
                buf.Append("      , CASE WHEN CUSTOM_YN = 'Y'    ");
                buf.Append("             THEN 1                  ");
                buf.Append("             ELSE 0                  ");
                buf.Append("        END AS IS_CUSTOM             ");
                buf.Append("      , CONTEXT_ID                   ");
                buf.Append("      , WHERE_COND                   ");
                buf.Append("      , CUSTOM_QUERY                 ");
                buf.Append("      , DESCRIPTION                  ");
                buf.Append("      , CREATE_DTTS                  ");
                buf.Append("      , CREATE_BY                    ");
                buf.Append("      , LAST_UPDATE_DTTS             ");
                buf.Append("      , LAST_UPDATE_BY               ");
                buf.Append("   FROM CCR_CONTEXT_QUERYKEY_MST_PP  ");

                if (String.IsNullOrEmpty(queryKey) == false)
                {
                    if (isLike == false)
                        buf.Append(" WHERE QUERY_KEY = :vQUERY_KEY "); 
                    else
                        buf.Append(" WHERE QUERY_KEY LIKE :vQUERY_KEY "); 

                    ll.Add("vQUERY_KEY", queryKey);
               }
                buf.Append(" ORDER BY QUERY_KEY ");

                ds = base.Query(buf.ToString(), ll);
                if (base.ErrorMessage.Length > 0)
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                else
                    DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", ex.ToString());
            }

            return ds;
        }

        /// <summary>
        /// QueryKey이름을 입력하여,
        /// . BindingVariable의 정보를 받는다.
        /// </summary>
        /// <param name="queryKey">가져오려는 QueryKey의 이름</param>
        /// <returns>String[]</returns>
        public String[] GetBindingVariable(string queryKey)
        {

            DataSet ds = this.GetContextQueryKey(queryKey, false);

            string queryField = "";

            object objCustomYN = ds.Tables[0].Rows[0]["custom_yn"];
            if (objCustomYN == DBNull.Value || objCustomYN.ToString() == "N")
                queryField = "where_cond";
            else
                queryField = "custom_query";

            string query = ds.Tables[0].Rows[0][queryField].ToString();

            return this.ParsingWhereQuery(query);
        }

        public string[] ParsingWhereQuery(string query)
        {
            List<string> bv = new List<string>();
            int startKey = 0;
            int endKey = 0;

            while ((startKey = query.IndexOf(":", endKey)) >= 0)
            {
                endKey = query.IndexOf(" ", startKey);
                if (endKey < 0)
                    endKey = query.Length - 1;

                bv.Add(query.Substring(startKey + 1, endKey - startKey).Trim());
            }

            return bv.ToArray();
        }

        #region ---- Context Key 추가/수정/삭제 -------------------------------

        public int InsertContext(DataTable dtInsert)
        {
            if (dtInsert == null) return 0;
            if (dtInsert.Rows.Count <= 0) return 0;

            int result = 0;
            for (int i = 0, count = dtInsert.Rows.Count; i < count; i++)
            {
                LinkedList fieldData = new LinkedList();
                fieldData.Add("RAWID+SEQ_CCR_CONTEXT_MST_PP.NEXTVAL", "");
                fieldData.Add("CREATE_DTTS+sysdate", "");
                fieldData.Add("LAST_UPDATE_DTTS+sysdate", "");

                fieldData.Add("CONTEXT_ID", dtInsert.Rows[i]["context_id"]);
                fieldData.Add("CONTEXT_DISPLAY_NAME", dtInsert.Rows[i]["CONTEXT_DISPLAY_NAME"]);
                fieldData.Add("DESCRIPTION", dtInsert.Rows[i]["DESCRIPTION"]);
                fieldData.Add("CREATE_BY", dtInsert.Rows[i]["CREATE_BY"]);
                fieldData.Add("LAST_UPDATE_BY", dtInsert.Rows[i]["CREATE_BY"]);

                result += base.Insert("CCR_CONTEXT_MST_PP", fieldData);
                if (base.ErrorMessage.Length > 0)
                    throw new Exception(base.ErrorMessage);
            }

            return result;
        }

        public int UpdateContext(DataTable dtUpdate)
        {
            if (dtUpdate == null) return 0;
            if (dtUpdate.Rows.Count <= 0) return 0;

            int result = 0;
            for (int i = 0, count = dtUpdate.Rows.Count; i < count; i++)
            {
                LinkedList fieldData = new LinkedList();
                LinkedList whereData = new LinkedList();

                whereData.Add("vRAWID", dtUpdate.Rows[i]["RAWID"]);
                
                fieldData.Add("CONTEXT_DISPLAY_NAME", dtUpdate.Rows[i]["CONTEXT_DISPLAY_NAME"]);
                fieldData.Add("DESCRIPTION", dtUpdate.Rows[i]["DESCRIPTION"]);
                fieldData.Add("LAST_UPDATE_BY", dtUpdate.Rows[i]["CREATE_BY"]);
                fieldData.Add("LAST_UPDATE_DTTS+sysdate", "");

                result += base.Update("CCR_CONTEXT_MST_PP", fieldData, "WHERE RAWID = :vRAWID", whereData);
                if (base.ErrorMessage.Length > 0)
                    throw new Exception(base.ErrorMessage);

            }

            return result;
        }

        public int DeleteContext(DataTable dtDelete)
        {
            if (dtDelete == null) return 0;
            if (dtDelete.Rows.Count <= 0) return 0;

            int result = 0;
            for (int i = 0, count = dtDelete.Rows.Count; i < count; i++)
            {
                LinkedList whereData = new LinkedList();
                whereData.Add("vRAWID", dtDelete.Rows[i]["RAWID"]);

                result += base.Delete("CCR_CONTEXT_MST_PP", "WHERE RAWID = :vRAWID", whereData);
                if (base.ErrorMessage.Length > 0)
                    throw new Exception(base.ErrorMessage);
            }

            return result;
        }

        #endregion

        #region ---- Property Key 추가/수정/삭제 -------------------------------

        public int InsertProperty(DataTable dtInsert)
        {
            if (dtInsert == null) return 0;
            if (dtInsert.Rows.Count <= 0) return 0;

            int result = 0;
            for (int i = 0, count = dtInsert.Rows.Count; i < count; i++)
            {
                LinkedList fieldData = new LinkedList();
                fieldData.Add("RAWID+SEQ_CCR_CONTEXT_PROPERTY_MST.NEXTVAL", "");
                fieldData.Add("CREATE_DTTS+sysdate", "");
                fieldData.Add("LAST_UPDATE_DTTS+sysdate", "");
                fieldData.Add("CREATE_BY", dtInsert.Rows[i]["CREATE_BY"]);

                this.MoveDataRowIntoLinkedList(dtInsert.Rows[i], fieldData);

                result += base.Insert("CCR_CONTEXT_PROPERTY_MST_PP", fieldData);
                if (base.ErrorMessage.Length > 0)
                    throw new Exception(base.ErrorMessage);
            }

            return result;
        }

        public int UpdateProperty(DataTable dtUpdate)
        {
            if (dtUpdate == null) return 0;
            if (dtUpdate.Rows.Count <= 0) return 0;

            int result = 0;
            for (int i = 0, count = dtUpdate.Rows.Count; i < count; i++)
            {
                LinkedList fieldData = new LinkedList();
                LinkedList whereData = new LinkedList();

                whereData.Add("vRAWID", dtUpdate.Rows[i]["RAWID"]);

                fieldData.Add("LAST_UPDATE_DTTS+sysdate", "");
                this.MoveDataRowIntoLinkedList(dtUpdate.Rows[i], fieldData);

                result += base.Update("CCR_CONTEXT_PROPERTY_MST_PP", fieldData, "WHERE RAWID = :vRAWID", whereData);
                if (base.ErrorMessage.Length > 0)
                    throw new Exception(base.ErrorMessage);
            }

            return result;
        }

        private void MoveDataRowIntoLinkedList(DataRow row, LinkedList fieldData)
        {
            fieldData.Add("CONTEXT_ID", row["CONTEXT_ID"]);
            fieldData.Add("PROPERTY_ID", row["PROPERTY_ID"]);
            fieldData.Add("DISPLAY_NAME", row["DISPLAY_NAME"]);
            fieldData.Add("DESCRIPTION", row["DESCRIPTION"]);
            fieldData.Add("DATA_TYPE", row["DATA_TYPE"]);

            fieldData.Add("DATA_LENGTH", row["DATA_LENGTH"]);
            if (row["IS_PK"] == DBNull.Value)
                fieldData.Add("IS_PK", "N");
            else
            {
                bool isPK = false;
                try
                {
                    isPK = Convert.ToBoolean(row["IS_PK"]);
                }
                catch {   }
                fieldData.Add("IS_PK", isPK ? "Y" : "N");
            }

            fieldData.Add("FK_CONTEXT_ID", row["FK_CONTEXT_ID"]);
            fieldData.Add("FK_CONTEXT_PROPERTY", row["FK_CONTEXT_PROPERTY"]);
            fieldData.Add("ORDER_INDEX", row["ORDER_INDEX"]);
            fieldData.Add("LAST_UPDATE_BY", row["LAST_UPDATE_BY"]);
        }

        public int DeleteProperty(DataTable dtDelete)
        {
            if (dtDelete == null) return 0;
            if (dtDelete.Rows.Count <= 0) return 0;

            int result = 0;
            for (int i = 0, count = dtDelete.Rows.Count; i < count; i++)
            {
                LinkedList whereData = new LinkedList();
                whereData.Add("vRAWID", dtDelete.Rows[i]["RAWID"]);

                result += base.Delete("CCR_CONTEXT_PROPERTY_MST_PP", "WHERE RAWID = :vRAWID", whereData);
                if (base.ErrorMessage.Length > 0)
                    throw new Exception(base.ErrorMessage);
            }

            return result;
        }

        public int DeleteAllProperty(string contextID)
        {
            if (String.IsNullOrEmpty(contextID)) return 0;

            LinkedList whereData = new LinkedList();
            whereData.Add("vCONTEXT_ID", contextID);

            int result = base.Delete("CCR_CONTEXT_PROPERTY_MST_PP", "WHERE CONTEXT_ID = :vCONTEXT_ID", whereData);
            if (base.ErrorMessage.Length > 0)
                throw new Exception(base.ErrorMessage);

            return result;
        }

        #endregion

        #region ---- Query Key 추가/수정/삭제 ---------------------------------

        public int InsertContextQueryKey(LinkedList llData)
        {
            LinkedList fieldData = new LinkedList();
            fieldData.Add("RAWID+SEQ_CCR_CONTEXT_QUERYKEY_MST.NEXTVAL", "");
            fieldData.Add("CREATE_DTTS+sysdate", "");
            fieldData.Add("LAST_UPDATE_DTTS+sysdate", "");
            
            SetFieldByData(fieldData, llData);

            int result = base.Insert("CCR_CONTEXT_QUERYKEY_MST_PP", fieldData);
            if (base.ErrorMessage.Length > 0)
                result = -1;

            return result;
        }

        public int UpdateContextQueryKey(LinkedList llData)
        {
            LinkedList fieldData = new LinkedList();
            SetFieldByData(fieldData, llData);
            fieldData.Add("LAST_UPDATE_DTTS+sysdate", "");

            LinkedList llWhere = new LinkedList();
            llWhere.Add("vRAWID", llData["RAWID"]);

            int result = base.Update("CCR_CONTEXT_QUERYKEY_MST_PP", fieldData, " WHERE rawid = :vRAWID ", llWhere);
            if (base.ErrorMessage.Length > 0)
                result = -1;

            return result;
        }

        public int DeleteContextQueryKey(LinkedList llData)
        {
            LinkedList llWhere = new LinkedList();
            llWhere.Add("vRAWID", llData["RAWID"]);

            int result = base.Delete("CCR_CONTEXT_QUERYKEY_MST_PP", " WHERE rawid = :vRAWID ", llWhere);
            if (base.ErrorMessage.Length > 0)
                result = -1;

            return result;
        }

        private void SetFieldByData(LinkedList llField, LinkedList llData)
        {
            llField.Add("QUERY_KEY", llData["QUERY_KEY"]);
            llField.Add("CUSTOM_YN", llData["CUSTOM_YN"]);
            llField.Add("CONTEXT_ID", llData["CONTEXT_ID"]);
            llField.Add("WHERE_COND", llData["WHERE_COND"]);
            llField.Add("CUSTOM_QUERY", llData["CUSTOM_QUERY"]);
            llField.Add("DESCRIPTION", llData["DESCRIPTION"]);

            if (llData.Contains("CREATE_BY"))
                llField.Add("CREATE_BY", llData["CREATE_BY"]);

            llField.Add("LAST_UPDATE_BY", llData["LAST_UPDATE_BY"]);

        }

        #endregion
    }
}
