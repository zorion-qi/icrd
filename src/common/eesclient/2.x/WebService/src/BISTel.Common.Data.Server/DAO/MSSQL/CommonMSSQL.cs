using System;
using System.Text;
using System.Data;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;

namespace BISTel.Common.Data.Server.DAO.MSSQL
{
    public class CommonMSSQL : Common
    {
        #region :DB Sequence

        public override string GetSequence(string sequenceName)
        {
            return IDManager.GetStringID(sequenceName);
        }

        #endregion

        #region :Code

        /// <summary>
        /// category 에 해당하는 Code 와 Name 목록을 CODE_MST_PP 테이블로 부터 가져옵니다.
        /// </summary>
        /// <param name="category">Code Category</param>
        public override DataSet GetCodeList(string category)
        {
            LinkedList whereFieldData = new LinkedList();
            whereFieldData.Add("CATEGORY", category);

            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT   CODE, NAME, DEFAULT_COL    ");
            sbQuery.Append(" FROM     CODE_MST_PP              ");
            sbQuery.Append(" WHERE    CATEGORY=@CATEGORY         ");
            sbQuery.Append(" AND      USE_YN='Y'                 ");
            sbQuery.Append(" ORDER BY CODE_ORDER ASC             ");
            return base.Query(sbQuery.ToString(), whereFieldData);
        }

        /// <summary>
        /// CODE_MST_PP 테이블에 있는 모든 Category, code 목록을 가져옵니다.
        /// </summary>
        public override DataSet GetCodeList()
        {
            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" select   category, code, name, default_col    ");
            sbQuery.Append(" from     CODE_MST_PP                        ");
            sbQuery.Append(" where    use_yn='Y'                           ");
            sbQuery.Append(" order by code_order asc                       ");
            return base.Query(sbQuery.ToString());
        }

        #endregion

        public override string SaveLoginOut(string applicationName, string userRawID, bool isLogIn, string loginRawID, string IP)
        {
            string sResult = "";
            try
            {
                BeginTrans();

                //string sSequence = this.GetSequence("SEQ_EES_LOGIN_HST_PP");  // for das mssql
                //string sSequence = "";

                LinkedList fieldData = new LinkedList();
                if (isLogIn)
                {
                    //fieldData.Add("RAWID", sSequence);
                    //fieldData.Add("RAWID+SEQ_EES_LOGIN_HST_PP.NEXTVAL", null);
                    fieldData.Add("APPLICATION_NAME", applicationName);
                    fieldData.Add("CREATE_BY", userRawID);
                    fieldData.Add("LOGIN_DTTS+GETDATE()", "");
                    fieldData.Add("CREATE_DTTS+GETDATE()", "");
                    fieldData.Add("LOGIN_IP", IP);
                    Insert("EES_LOGIN_HST_PP", fieldData);
                    //sResult = sSequence;

                }
                else
                {
                    fieldData.Add("LOGOUT_DTTS+GETDATE()", "");
                    fieldData.Add("LAST_UPDATE_DTTS+GETDATE()", "");
                    fieldData.Add("LAST_UPDATE_BY", userRawID);
                    LinkedList whereData = new LinkedList();
                    whereData.Add("RAWID", loginRawID);
                    Update("EES_LOGIN_HST_PP", fieldData, " WHERE RAWID = @RAWID ", whereData);

                }
                //Login한 rawid가져 오기 위해 수정
                DataSet dsResult = Query("SELECT TOP 1 @@IDENTITY LAST_RAWID FROM EES_LOGIN_HST_PP", new LinkedList());
                if (dsResult != null && dsResult.Tables.Count > 0 && dsResult.Tables[0].Rows.Count > 0)
                {
                    sResult = dsResult.Tables[0].Rows[0]["LAST_RAWID"].ToString();
                }
                
                Commit();
                return sResult;
            }
            catch (Exception ex)
            {
                RollBack(ex);
                return "ERROR:" + ex.Message;
            }
        }

        public override string SaveLoginOut(string applicationName, string userRawID, bool isLogIn, string loginRawID, string IP, string macAddress)
        {
            string sResult = "";
            try
            {
                BeginTrans();

                //string sSequence = this.GetSequence("SEQ_EES_LOGIN_HST_PP");  // for das mssql
                string sSequence = "";

                LinkedList fieldData = new LinkedList();
                if (isLogIn)
                {
                    //fieldData.Add("RAWID", sSequence);
                    //fieldData.Add("RAWID+SEQ_EES_LOGIN_HST_PP.NEXTVAL", null);
                    fieldData.Add("APPLICATION_NAME", applicationName);
                    fieldData.Add("CREATE_BY", userRawID);
                    fieldData.Add("LOGIN_DTTS+GETDATE()", "");
                    fieldData.Add("CREATE_DTTS+GETDATE()", "");
                    fieldData.Add("LOGIN_IP", IP);
                    fieldData.Add("MAC_ADDRESS", macAddress);
                    Insert("EES_LOGIN_HST_PP", fieldData);
                    sResult = sSequence;

                }
                else
                {
                    fieldData.Add("LOGOUT_DTTS+GETDATE()", "");
                    fieldData.Add("LAST_UPDATE_DTTS+GETDATE()", "");
                    fieldData.Add("LAST_UPDATE_BY", userRawID);
                    LinkedList whereData = new LinkedList();
                    whereData.Add("RAWID", loginRawID);
                    Update("EES_LOGIN_HST_PP", fieldData, " WHERE RAWID = @RAWID ", whereData);

                }
                //Login한 rawid가져 오기 위해 수정
                DataSet dsResult = Query("SELECT TOP 1 @@IDENTITY LAST_RAWID FROM EES_LOGIN_HST_PP", new LinkedList());
                if (dsResult != null && dsResult.Tables.Count > 0 && dsResult.Tables[0].Rows.Count > 0)
                {
                    sResult = dsResult.Tables[0].Rows[0]["LAST_RAWID"].ToString();
                }

                Commit();
                return sResult;
            }
            catch (Exception ex)
            {
                RollBack(ex);
                return "ERROR:" + ex.Message;
            }
        }

        #region AccessHistory
        public override string SaveAccessFunction(string applicationName, string functionName, string userRawID,string logInRawID)
        {
            try
            {
                BeginTrans();

                //string sSequence = this.GetSequence("SEQ_EES_ACCESS_HST_PP");

                LinkedList fieldData = new LinkedList();
                fieldData.Add("RAWID+SEQ_EES_ACCESS_HST_PP.NEXTVAL", null);
                fieldData.Add("APPLICATION_NAME", applicationName);
                fieldData.Add("FUNCTION_NAME", functionName);
                fieldData.Add("CREATE_BY", userRawID);
                fieldData.Add("CREATE_DTTS+GETDATE()", "");
                fieldData.Add("EES_LOGIN_HST_RAWID", logInRawID);
                Insert("EES_ACCESS_HST_PP", fieldData);

                Commit();
                return string.Empty;
            }
            catch (Exception ex)
            {
                RollBack(ex);
                return "ERROR:" + ex.Message;
            }

        }
        #endregion

        #region :User_Controluserdefine_pp
        public override string GetUserDefine(string user_rawid, string page_key, string control_key)
        {
            StringBuilder sbQuery = new StringBuilder();
            LinkedList fieldWhere = new LinkedList();

            sbQuery.Append(" select xmlvalue from ");
            sbQuery.Append(" user_controluserdefine_pp ");
            sbQuery.Append(" where  user_id = @USER_ID  ");
            sbQuery.Append(" and    page_key = @PAGE_KEY ");
            sbQuery.Append(" and    control_key = @CONTROL_KEY ");

            fieldWhere.Clear();
            fieldWhere.Add("USER_ID", user_rawid);
            fieldWhere.Add("PAGE_KEY", page_key);
            fieldWhere.Add("CONTROL_KEY", control_key);

            DataSet ds = Query(sbQuery.ToString(), fieldWhere);
            return (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0][0].ToString() : "";
        }

        public override DataSet GetUserDefineDS()
        {
            DataSet ds = Query("select * from user_controluserdefine_pp", new LinkedList());
            return ds;
        }


        public override int DeleteUserDefine(string user_id, string page_key, string control_key)
        {
            try
            {
                BeginTrans();

                LinkedList whereData = new LinkedList();
                string whereQuery = "  WHERE  USER_ID = @USER_ID ";
                whereQuery += "  AND PAGE_KEY = @PAGE_KEY ";
                whereQuery += "  AND CONTROL_KEY = @CONTROL_KEY ";
                whereData.Add("USER_ID", user_id);
                whereData.Add("PAGE_KEY", page_key);
                whereData.Add("CONTROL_KEY", control_key);
                Delete("user_controluserdefine_pp", whereQuery, whereData);

                Commit();
            }
            catch (Exception ex)
            {
                RollBack(ex);
            }

            return 1;
        }

        public override int SaveUserDefine(string user_id, string page_key, string control_key, string xml)
        {
            try
            {
                DeleteUserDefine(user_id, page_key, control_key);

                BeginTrans();

                string sSequence = GetSequence(Definition.SEQ_USER_CONTROLUSERDEFINE_PP);

                LinkedList fieldData = new LinkedList();

                fieldData.Add("rawid", sSequence);
                fieldData.Add("user_id", user_id);
                fieldData.Add("page_key", page_key);
                fieldData.Add("control_key", control_key);
                fieldData.Add("xmlvalue", xml);

                Insert("user_controluserdefine_pp", fieldData);

                Commit();
            }
            catch (Exception ex)
            {
                RollBack(ex);
            }

            return 1;
        }
        #endregion
    }
}
