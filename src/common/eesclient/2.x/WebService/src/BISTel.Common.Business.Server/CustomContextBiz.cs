using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Data.Server;
using BISTel.Common.Common;

namespace BISTel.Common.Business.Server
{
    public class CustomContextBiz 
    {
        public DataSet GetContextList()
        {
            CustomContext ccData = new CustomContext();
            return ccData.GetContextList(null, null);
        }

        public DataSet GetContextByRawID(string rawid)
        {
            CustomContext ccData = new CustomContext();
            return ccData.GetContextList(rawid, null);
        }
        public DataSet GetContextByID(string context_id)
        {
            CustomContext ccData = new CustomContext();
            return ccData.GetContextList(null, context_id);
        }

        public DataSet GetContextInfo(string context_id)
        {
            CustomContext ccData = new CustomContext();
            return ccData.GetContextInfo(context_id);
        }

        public DataSet GetContextDataCount(string context_id)
        {
            CustomContext ccData = new CustomContext();
            return ccData.GetContextDataCount(context_id);
        }

        public DataSet GetAllContextQueryKey()
        {
            CustomContext ccData = new CustomContext();
            return ccData.GetContextQueryKey(null, true);
        }

        public String[] GetBindingVariable(string queryKey)
        {
            CustomContext ccData = new CustomContext();
            return ccData.GetBindingVariable(queryKey);
        }

        public DataSet GetContextQueryKey(string queryKey)
        {
            CustomContext ccData = new CustomContext();
            return ccData.GetContextQueryKey(queryKey, false);
        }

        public DataSet GetContextData(string queryKey, byte[] fkContext, byte[] bindingValue)
        {
            DataSet ds = null;
            try
            {
                DataSet dsQueryKey = this.GetContextQueryKey(queryKey);
                if (DSUtil.GetResultSucceed(dsQueryKey) == 0)
                    throw new Exception(DSUtil.GetResultMsg(dsQueryKey));

                DataTable dtQueryKey = dsQueryKey.Tables[0];
                
                string isCustom = dtQueryKey.Rows[0]["IS_CUSTOM"].ToString();
                if (isCustom == "0")
                {
                    string contextId = dtQueryKey.Rows[0]["CONTEXT_ID"].ToString();

                    DataSet dsFieldInfo = this.GetContextInfo(contextId);
                    if (DSUtil.GetResultSucceed(dsFieldInfo) == 0)
                        throw new Exception(DSUtil.GetResultMsg(dsFieldInfo));

                    LinkedList llBind = new LinkedList();
                    if (bindingValue != null)
                        llBind.SetSerialData(bindingValue);

                    LinkedList llWhere = new LinkedList();

                    StringBuilder buf = new StringBuilder();
                    buf.Append("SELECT *   ");
                    buf.AppendFormat("  FROM {0} ", contextId);
                    bool isAppendedWhere = false;
                    if (dtQueryKey.Rows[0]["WHERE_COND"] != DBNull.Value)
                    {
                        string whereQuery = dtQueryKey.Rows[0]["WHERE_COND"].ToString();
                        this.MakeWhereClause(buf, false, whereQuery, llWhere, llBind);
                    }

                    if (fkContext != null)
                    {
                        LinkedList llFK = new LinkedList();
                        llFK.SetSerialData(fkContext);
                        for (int i = 0, count = dsFieldInfo.Tables[0].Rows.Count; i < count; i++)
                        {
                            DataRow dr = dsFieldInfo.Tables[0].Rows[i];
                            if (dr["FK_CONTEXT_ID"] == DBNull.Value) continue;

                            string fkContextId = dr["FK_CONTEXT_ID"].ToString();
                            if (String.IsNullOrEmpty(fkContextId)) continue;
                            if (llFK.Contains(fkContextId) == false) continue;

                            string field = dr["PROPERTY_ID"].ToString();
                            string fkField = dr["FK_CONTEXT_PROPERTY"].ToString();
                            if (isAppendedWhere)
                                buf.AppendFormat(" AND {0} = :{1} ", field, fkField);
                            else
                                buf.AppendFormat(" WHERE {0} = :{1} ", field, fkField);

                            llWhere.Add(fkField, llFK[fkContextId]);
                        }
                    }
                    CustomContext ccData = new CustomContext();
                    ds = ccData.Query(buf.ToString(), llWhere);
                }
                else if (isCustom == "1")
                {
                    string query = dtQueryKey.Rows[0]["CUSTOM_QUERY"].ToString();
                    ds = GetContextDataByCustom(query, bindingValue);
                }
            }
            catch (Exception ex)
            {
                EESUtil.DebugLog("CustomContextBiz", "GetContextData", ex);
                throw ex;
            }

            return ds;
        }

        /// <summary>
        /// Query 의 Where절을 완성한다.
        /// </summary>
        /// <param name="buf">select, from 절이 있는 문자열</param>
        /// <param name="isAppendedWhere">where 이 buf에 추가되었는지 유무</param>
        /// <param name="whereQuery">bindingvariable이 존재하는 where 구문</param>
        /// <param name="llWhere">새롭게 만들 조건</param>
        /// <param name="llBind">Client로 부터 받은 조건 데이타</param>
        private void MakeWhereClause(StringBuilder buf, bool isAppendedWhere, string whereQuery, LinkedList llWhere, LinkedList llBind)
        {
            if (String.IsNullOrEmpty(whereQuery)) return;

            List<string> lstQuery = this.SplitQuery(new string[] { "and", "AND", "or", "OR" }, whereQuery);
            
            for (int i = 0, count = lstQuery.Count; i < count; i += 2)
            {
                string oneQuery = lstQuery[i];
                string bindingVariable = this.ParsingBindingVariable(oneQuery);

                if (String.IsNullOrEmpty(bindingVariable))
                {
                    if (isAppendedWhere == false)
                    {
                        buf.Append(" WHERE ");
                        isAppendedWhere = true;
                    }
                    else
                    {
                        if (i > 0) // and, or 구문 추가
                            buf.AppendFormat(" {0} ", lstQuery[i - 1]);
                    }
                    buf.AppendFormat(" {0} ", oneQuery);
                }
                else
                {
                    if (llBind.Contains(bindingVariable))
                    {
                        if (isAppendedWhere == false)
                        {
                            isAppendedWhere = true;
                            buf.Append(" WHERE ");
                        }
                        else
                        {
                            if (i > 0) // and, or 구문 추가
                                buf.AppendFormat(" {0} ", lstQuery[i - 1]);
                        }

                        buf.AppendFormat(" {0} ", oneQuery);
                        llWhere.Add(bindingVariable, llBind[bindingVariable]);
                    }
                }
            }
        }

        private List<string> SplitQuery(string[] separators, string whereQuery)
        {
            List<string> lstQuery = new List<string>();
            int queryStart = 0;
            int length = whereQuery.Length;
            for (int i = 0, count = whereQuery.Length; i < count; i++)
            {
                foreach (string item in separators)
                {
                    if (i + item.Length > length) continue;
                    string compStr = whereQuery.Substring(i, item.Length);
                    if (compStr.Equals(item))
                    {
                        lstQuery.Add(whereQuery.Substring(queryStart, i - queryStart).Trim());
                        lstQuery.Add(item);
                        i += item.Length;
                        queryStart = i;
                        break;
                    }
                }
            }
            lstQuery.Add(whereQuery.Substring(queryStart, length - queryStart).Trim());

            return lstQuery;
        }

        private string ParsingBindingVariable(string oneQuery)
        {
            int loc = oneQuery.IndexOf(":");
            if (loc < 0) 
                return "";
            else
                return oneQuery.Substring(loc + 1, oneQuery.Length - loc - 1);
        }

        private DataSet GetContextDataByCustom(string query, byte[] bindingValue)
        {
            //DataSet dsQueryKey = this.GetContextQueryKey(queryKey);
            //if (DSUtil.GetResultSucceed(dsQueryKey) == 0)
            //    throw new Exception(DSUtil.GetResultMsg(dsQueryKey));

            StringBuilder buf = new StringBuilder();
            //string query = dsQueryKey.Tables[0].Rows[0]["CUSTOM_QUERY"].ToString();

            string[] clause = query.Split(new string[] { "WHERE", "where", "Where" }, StringSplitOptions.None);
            buf.Append(clause[0]);
            if (bindingValue == null)
                throw new Exception("Require binding variable");

            LinkedList llWhere = new LinkedList();
            LinkedList llBind = new LinkedList();
            llBind.SetSerialData(bindingValue);
            //System.Collections.ArrayList alKey = llBind.GetKeyList();
            //for (int i = 0, count = alKey.Count; i < count; i++)
            //{
            //    llWhere.Add(alKey[i], llBind[alKey[i]]);
            //}

            if(clause.Length >= 2)
                this.MakeWhereClause(buf, false, clause[1], llWhere, llBind);

            CustomContext ccData = new CustomContext();
            return ccData.Query(buf.ToString(), llWhere);
        }

        #region ---- Context 저장 ---------------------------------------------

        /// <summary>
        /// 삭제가 있을 경우...
        /// 삭제을 성공해도 context_id에 해당하는 table을 drop해야한다.
        /// drop만 실패한 경우 
        /// DataSet의 success 값은 1로 성공이고, 메세지만 리턴한다.
        /// 즉, drop 권한 혹은 다른 문제로 실패하더라도 데이타을 지우면 성공임.
        /// </summary>
        /// <param name="dsSaveData"></param>
        /// <returns></returns>
        public DataSet SaveContext(DataSet dsSaveData)
        {
            CustomContext ccData = new CustomContext();
            DataSet dsResult = new DataSet();
            try
            {
                ccData.BeginTrans();
                string addMsg = "";
                int deleteCount = this.DeleteContext(ccData, dsSaveData.Tables["DELETE"], ref addMsg);
                int insertCount = ccData.InsertContext(dsSaveData.Tables["INSERT"]);
                int updateCount = ccData.UpdateContext(dsSaveData.Tables["UPDATE"]);
                ccData.Commit();
                DSUtil.SetResult(dsResult, 1, "", addMsg);

            }
            catch (Exception ex)
            {
                ccData.RollBack();
                EESUtil.DebugLog("CustomContextBiz", "SaveContext", ex);

                if (dsResult == null) dsResult = new DataSet();
                DSUtil.SetResult(dsResult, 0, "", ex.Message);
            }
            return dsResult;
        }

        private int DeleteContext(CustomContext ccData, DataTable dtDelete, ref string addMsg)
        {
            if (dtDelete == null) return 0;
            if (dtDelete.Rows.Count <= 0) return 0;

            for (int i = 0, count = dtDelete.Rows.Count; i < count; i++)
            {
                string contextID = (string)dtDelete.Rows[i]["context_id"];
                string dropQuery = String.Format("DROP TABLE {0}", contextID);
                try
                {
                    ccData.Query(dropQuery);
                }
                catch(Exception ex) 
                {
                    if (ex.Message.IndexOf("ORA-00942") < 0)
                        addMsg += dropQuery + "\r\n";
                }
                ccData.DeleteAllProperty(contextID);
            }
            int deleteCount = ccData.DeleteContext(dtDelete);

            return deleteCount;
        }

        #endregion

        #region ---- Property 저장 --------------------------------------------

        public DataSet SavePropertyInfo(DataSet dsSaveData, byte[] dml)
        {
            DataSet dsResult = new DataSet();
            CustomContext ccData = new CustomContext();
            LinkedList llDml = new LinkedList();
            try
            {
                llDml.SetSerialData(dml);

                ccData.BeginTrans();
                int deleteCount = ccData.DeleteProperty(dsSaveData.Tables["DELETE"]);
                int insertCount = ccData.InsertProperty(dsSaveData.Tables["INSERT"]);
                int updateCount = ccData.UpdateProperty(dsSaveData.Tables["UPDATE"]);
                ccData.Commit();

                string addMsg = this.DDLExecute(ccData, llDml);
                DSUtil.SetResult(dsResult, 1, "", addMsg);
            }
            catch (Exception ex)
            {
                ccData.RollBack();
                EESUtil.DebugLog("CustomContextBiz", "SaveContext", ex);

                DSUtil.SetResult(dsResult, 0, "", ex.Message);
            }
            return dsResult;

        }

        private string DDLExecute(CustomContext ccData, LinkedList llDDL)
        {
            if (llDDL== null || llDDL.Count <= 0) return "";

            try
            {
                System.Collections.ArrayList alDDL = llDDL.GetValueList();

                for (int i = 0, count = alDDL.Count; i < count; i++)
                {
                    string ddlQuery = alDDL[i].ToString();
                    if (String.IsNullOrEmpty(ddlQuery) == false)
                        ccData.Query(ddlQuery);
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

            return "";
        }

        #endregion

        #region ---- Context QueryKey 저장 ------------------------------------

        public DataSet SaveContextQueryKey(byte[] saveData)
        {
            CustomContext ccData = new CustomContext();
            DataSet dsResult = new DataSet();
            try
            {
                ccData.BeginTrans();

                LinkedList llSaveData = new LinkedList();
                llSaveData.SetSerialData(saveData);

                object objRawId = llSaveData["RAWID"];
                int result = -1;
                if (objRawId == null || String.IsNullOrEmpty(objRawId.ToString()))
                    result = ccData.InsertContextQueryKey(llSaveData);
                else
                    result = ccData.UpdateContextQueryKey(llSaveData);

                if (result > 0)
                {
                    ccData.Commit();
                    DSUtil.SetResult(dsResult, 1, "", "");
                }
                else
                {
                    ccData.RollBack();
                    DSUtil.SetResult(dsResult, 0, "", ccData.ErrorMessage);
                }
                
            }
            catch (Exception ex)
            {
                ccData.RollBack();
                throw ex;
            }
            return dsResult;
        }

        public DataSet DeleteContextQueryKey(byte[] saveData)
        {
            DataSet dsResult = new DataSet();
            CustomContext ccData = new CustomContext();
            try
            {
                ccData.BeginTrans();

                LinkedList llSaveData = new LinkedList();
                llSaveData.SetSerialData(saveData);

                int result = ccData.DeleteContextQueryKey(llSaveData);
                if (result > 0)
                {
                    ccData.Commit();
                    DSUtil.SetResult(dsResult, 1, "", "");
                }
                else
                {
                    ccData.RollBack();
                    DSUtil.SetResult(dsResult, 0, "", ccData.ErrorMessage);
                }

            }
            catch (Exception ex)
            {
                ccData.RollBack();
                throw ex;
            }
            return dsResult;
        }

        #endregion
    }
}
