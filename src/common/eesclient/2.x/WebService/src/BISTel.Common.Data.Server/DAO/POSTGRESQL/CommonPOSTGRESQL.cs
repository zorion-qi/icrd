using System;
using System.Text;
using System.Data;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;

namespace BISTel.Common.Data.Server.DAO.POSTGRESQL
{
    public class CommonPOSTGRESQL : Common
    {
        #region :DB Sequence

        public override string GetSequence(string sequenceName)
        {
            return IDManager.GetStringID(sequenceName);
        }

        #endregion

        public override string SaveLoginOut(string applicationName, string userRawID, bool isLogIn, string loginRawID, string IP)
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
                    fieldData.Add("RAWID+SEQ_EES_LOGIN_HST_PP.NEXTVAL", null);
                    fieldData.Add("APPLICATION_NAME", applicationName);
                    fieldData.Add("CREATE_BY", userRawID);
                    fieldData.Add("LOGIN_DTTS+SYSDATE", "");
                    fieldData.Add("CREATE_DTTS+SYSDATE", "");
                    fieldData.Add("LOGIN_IP", IP);
                    Insert("EES_LOGIN_HST_PP", fieldData);
                    sResult = sSequence;

                }
                else
                {
                    fieldData.Add("LOGOUT_DTTS+SYSDATE", "");
                    fieldData.Add("LAST_UPDATE_DTTS+SYSDATE", "");
                    fieldData.Add("LAST_UPDATE_BY", userRawID);
                    LinkedList whereData = new LinkedList();
                    whereData.Add("RAWID", loginRawID);
                    Update("EES_LOGIN_HST_PP", fieldData, " WHERE RAWID = :RAWID ", whereData);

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
                fieldData.Add("CREATE_DTTS+SYSDATE", "");
                fieldData.Add("EES_LOGIN_HST_RAWID",logInRawID);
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
            sbQuery.Append(" where  user_id = :USER_ID  ");
            sbQuery.Append(" and    page_key = :PAGE_KEY ");
            sbQuery.Append(" and    control_key = :CONTROL_KEY ");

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
                string whereQuery = "  WHERE  USER_ID = :USER_ID ";
                whereQuery += "  AND PAGE_KEY = :PAGE_KEY ";
                whereQuery += "  AND CONTROL_KEY = :CONTROL_KEY ";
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

        #region :Page Hit View
        public override DataSet GetPageHitViewData(string sQuery, string sFromDate, string sToDate)
        {
            LinkedList fieldWhere = new LinkedList();

            fieldWhere.Clear();
            fieldWhere.Add("FROMDATE", sFromDate);
            fieldWhere.Add("TODATE", sToDate);

            return Query(sQuery, fieldWhere);
        }
        #endregion
    }
}
