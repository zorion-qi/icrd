using System;
//using System.Collections.Generic;
using System.Text;
using System.Data;
//using System.IO;
//using System.Collections;
using System.Net.Sockets;

//using System.Runtime.Serialization;
//using System.Runtime.Serialization.Formatters.Binary;

//using BISTel.Common.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.SQLHandler;


namespace BISTel.Common.Data.Server
{
    public class Admin : BISTel.Common.Common.DataBase, IDisposable
    {
        Common appcom = new Common();
        private const string USER_GROUP_MST_PP = "USER_GROUP_MST_PP";

        public Admin()
        {

        }

        public void Dispose()
        {
            appcom = null;
        }

        public virtual DataSet GetCheckPassword(SQLHandler sqlHandler, string dbName, string sUserRawID, string sPassword)
        {
            var whereField = new LinkedList();
            var sbSQL = new StringBuilder();
            sbSQL.Append(" SELECT USER_ID            ");
            sbSQL.Append("   FROM USER_MST_PP        ");
            sbSQL.Append("  WHERE RAWID    = :vRAWID ");
            sbSQL.Append("    AND PASSWORD = :vPWS   ");

            whereField.Clear();
            whereField.Add("vRAWID", sUserRawID);
            whereField.Add("vPWS", sPassword);

            var ds = sqlHandler.Query(sbSQL.ToString(), whereField);

            return ds;
        }

        public virtual DataSet SaveChangePassword(SQLHandler sqlHandler, string dbName, string sUserRawID, string sPassword)
        {
            var whereField = new LinkedList();
            var sbSQL = new StringBuilder();
            sbSQL.Append(" UPDATE USER_MST_PP                     ");
            sbSQL.Append("    SET PASSWORD         = :vPWD        ");
            sbSQL.Append("      , PASSWORD_CH_DTTS = SYSTIMESTAMP ");
            sbSQL.Append("  WHERE RAWID    = :vRAWID              ");

            whereField.Clear();
            whereField.Add("vPWD", sPassword);
            whereField.Add("vRAWID", sUserRawID);

            var ds = sqlHandler.Query(sbSQL.ToString(), whereField);
            return ds;
        }

        public virtual DataSet getUserAuthorityInfo(string sSite, string sFab, string sArea,string sUserId, string sUserName)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;
            try
            {
                string sWhere = "";
                StringBuilder sb = new StringBuilder();

                string query =
                    @"  SELECT A.RAWID
                             , A.USER_ID
                             , A.USER_NAME
                             , A.PASSWORD
                             , A.DESCRIPTION
                             , A.CREATE_BY
                             , A.CREATE_DTTS
                             , A.LAST_UPDATE_DTTS
                             , A.LAST_UPDATE_BY
                             , A.EMAILADDRESS
                             , B.CONDITION
                             , E.SITE
                             , E.LINE
                             , E.FAB
                             , F.AREA
                             , D.GROUP_ID
                          FROM USER_MST_PP A
                               JOIN USER_GROUP_LINK_MST_PP B
                                 ON B.USER_RAWID = A.RAWID
                                AND B.END_DTTS   > SYSTIMESTAMP
                               JOIN USER_COND_GROUPSET_MST_PP C
                                 ON C.USER_COND_RAWID = B.RAWID
                                AND C.END_DTTS        > SYSTIMESTAMP
                               JOIN USER_GROUP_MST_PP D
                                 ON D.RAWID = C.GROUP_RAWID
                               LEFT OUTER JOIN LOCATION_MST_PP E
                                 ON E.RAWID = A.LOCATION_RAWID 
                               LEFT OUTER JOIN AREA_MST_PP F
                                 ON F.RAWID = A.AREA_RAWID ";

                if(!string.IsNullOrEmpty(sUserId))
                {
                    query += " AND A.USER_ID LIKE '%' || :vUSER_ID || '%' ";
                    whereField.Add("vUSER_ID", sUserId);
                }
                if(!string.IsNullOrEmpty(sUserName))
                {
                    query += " AND A.USER_NAME LIKE '%' || :vUSER_NAME || '%' ";
                    whereField.Add("vUSER_NAME", sUserName);
                }
                if(!string.IsNullOrEmpty(sSite) && !sSite.Equals("ALL"))
                {
                    query += " AND E.SITE = :vSITE ";
                    whereField.Add("vSITE", sSite);
                }
                if(!string.IsNullOrEmpty(sFab) && !sFab.Equals("ALL"))
                {
                    query += "AND E.FAB = :vFAB ";
                    whereField.Add("vFAB", sFab);
                }
                if(!string.IsNullOrEmpty(sArea) && !sArea.Equals("ALL"))
                {
                    query += "AND F.AREA = :vAREA";
                    whereField.Add("vAREA", sArea);
                }

                query += " ORDER BY A.USER_ID ";
                
                sb.Append(query);

                ds = base.Query(sb + sWhere, whereField);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;
        }
         
        public virtual DataSet getUserInfo(string sUserID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append(" SELECT A.USER_ID USERID                        ");
                sb.Append("      , A.USER_NAME USERNAME                    ");
                sb.Append("      , A.EMAILADDRESS EMAIL                    ");
                sb.Append("      , D.SDWT_NAME SDPT                        ");
                sb.Append("   FROM USER_MST_PP A                           ");
                sb.Append("        LEFT OUTER JOIN SDWT_LINK_USER_MST_PP C ");
                sb.Append("                     ON C.USER_RAWID = A.RAWID  ");
                sb.Append("        LEFT OUTER JOIN SDWT_MST_PP D           ");
                sb.Append("                     ON D.RAWID = C.SDWT_RAWID  ");
                sb.Append("  WHERE A.USER_ID = :vUSERID                    ");

                whereField.Add("vUSERID", sUserID);

                ds = base.Query(sb.ToString(), whereField);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;
        }

        public virtual DataSet getUserCount(string sGroupRawID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {

                string query =
                    @"  SELECT COUNT(1)
                          FROM USER_GROUP_LINK_MST_PP A
                               JOIN USER_COND_GROUPSET_MST_PP B
                                 ON B.USER_COND_RAWID = A.RAWID
                                AND B.GROUP_RAWID     = :vGROUP_RAWID
                                AND B.END_DTTS        > SYSTIMESTAMP
                         WHERE A.END_DTTS    > SYSTIMESTAMP ";

                whereField.Add("vGROUP_RAWID", sGroupRawID);

                ds = base.Query(query, whereField);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
                                            
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;
        }

        public DataSet SaveGroup(string dbName, string user_RawID, string rawID, string groupID, string functions, string description)
        {
            DataSet ds = new DataSet();

            try
            {
                if (rawID.Length > 0)
                {
                    LinkedList fieldData = new LinkedList();

                    fieldData.Add("GROUP_ID", groupID);
                    fieldData.Add("FUNCTIONS", functions);
                    fieldData.Add("DESCRIPTION", description);
                    fieldData.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");
                    fieldData.Add("LAST_UPDATE_BY", user_RawID);

                    base.Update(USER_GROUP_MST_PP, fieldData, "WHERE RAWID = :vRAWID", new LinkedList("vRAWID", rawID));

                    if (ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(ds, 0, "", ErrorMessage);
                        
                        return ds;
                    }
                }
                else
                {
                    LinkedList fieldData = new LinkedList();

                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
                    Common _common = (Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));
                    
                    string sSeq = "";

                    sSeq = _common.GetSequence("SEQ_USER_GROUP_MST_PP");

                    fieldData.Add("RAWID", sSeq);
                    fieldData.Add("GROUP_ID", groupID);
                    fieldData.Add("CREATE_BY", GetUserRawID(dbName, user_RawID));
                    fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
                    fieldData.Add("FUNCTIONS", functions);
                    fieldData.Add("DESCRIPTION", description);

                    base.Insert(USER_GROUP_MST_PP, fieldData);

                    if (ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(ds, 0, "", ErrorMessage);
                        RollBack();
                        Close();
                        return ds;
                    }
                }

                Commit();

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception err)
            {
                RollBack();
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                Close();
            }

            return ds;
        }

        public int GetUserRawID(string dbName, string userID)
        {
            int rawID = -1;

            SQLHandler sqlHandler = new SQLHandler(dbName);

            try
            {
                DataSet ds = sqlHandler.Query(SQLHandler.TranslateQuery(sqlHandler, "SELECT RAWID FROM USER_MST_PP WHERE USER_ID = :vUSER_ID"),
                        new LinkedList("vUSER_ID", userID));

                if (ds.Tables[0].Rows.Count > 0)
                    rawID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
            }
            catch
            {
            }
            finally
            {
                sqlHandler.Close();
            }

            return rawID;
        }

        public DataSet getMailInfo(string sArea, string sModel, string sEqpID, string sUserID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                if (sArea.Length == 0 || sArea == "ALL")
                {
                    sArea = "%";
                }

                if (sModel.Length == 0 || sModel == "ALL")
                {
                    sModel = "%";
                }

                if (sEqpID.Length == 0 || sEqpID == "ALL")
                {
                    sEqpID = "%";
                }

                StringBuilder sb = new StringBuilder();

                sb.Append(" SELECT B.NAME      AS AREA                                             ");
                sb.Append("      , A.EQP_MODEL AS MODEL                                            ");
                sb.Append("      , A.MODULE_NAME                                                   ");
                sb.Append("      , A.RAWID     AS EQPRAWID                                         ");
                sb.Append("      , :vUSERID_1  AS USERID                                           ");
                sb.Append("      , A.MODULE_TYPE_CD                                                ");
                sb.Append("      , SUM(CASE WHEN (SELECT 'Y'                                       ");
                sb.Append("                      FROM MAILING_MODULE_MST_PP D                      ");
                sb.Append("                     WHERE D.RAWID = C.MAILING_MODULE_RAWID             ");
                sb.Append("                       AND D.RAWID = 1) = 'Y'                           ");
                sb.Append("                 THEN 1                                                 ");
                sb.Append("                 ELSE 0                                                 ");
                sb.Append("            END) AS CBM                                                 ");
                sb.Append("      , SUM(CASE WHEN (SELECT 'Y'                                       ");
                sb.Append("                      FROM MAILING_MODULE_MST_PP D                      ");
                sb.Append("                     WHERE D.RAWID = C.MAILING_MODULE_RAWID             ");
                sb.Append("                       AND D.RAWID = 2) = 'Y'                           ");
                sb.Append("                 THEN 1                                                 ");
                sb.Append("                 ELSE 0                                                 ");
                sb.Append("            END) AS TBM                                                 ");
                sb.Append("      , SUM(CASE WHEN (SELECT 'Y'                                       ");
                sb.Append("                      FROM MAILING_MODULE_MST_PP D                      ");
                sb.Append("                     WHERE D.RAWID = C.MAILING_MODULE_RAWID             ");
                sb.Append("                       AND D.RAWID = 3) = 'Y'                           ");
                sb.Append("                 THEN 1                                                 ");
                sb.Append("                 ELSE 0                                                 ");
                sb.Append("            END) AS STOCK                                               ");
                sb.Append("      , SUM(CASE WHEN (SELECT 'Y'                                       ");
                sb.Append("                      FROM MAILING_MODULE_MST_PP D                      ");
                sb.Append("                     WHERE D.RAWID = C.MAILING_MODULE_RAWID             ");
                sb.Append("                       AND D.RAWID = 4) = 'Y'                           ");
                sb.Append("                 THEN 1                                                 ");
                sb.Append("                 ELSE 0                                                 ");
                sb.Append("            END) AS EC                                                  ");
                sb.Append("      , SUM(CASE WHEN (SELECT 'Y'                                       ");
                sb.Append("                      FROM MAILING_MODULE_MST_PP D                      ");
                sb.Append("                     WHERE D.RAWID = C.MAILING_MODULE_RAWID             ");
                sb.Append("                       AND D.RAWID = 5) = 'Y'                           ");
                sb.Append("                 THEN 1                                                 ");
                sb.Append("                 ELSE 0                                                 ");
                sb.Append("            END) AS LAMP                                                ");
                sb.Append("      , SUM(CASE WHEN (SELECT 'Y'                                       ");
                sb.Append("                      FROM MAILING_MODULE_MST_PP D                      ");
                sb.Append("                     WHERE D.RAWID = C.MAILING_MODULE_RAWID             ");
                sb.Append("                       AND D.RAWID = 6) = 'Y'                           ");
                sb.Append("                 THEN 1                                                 ");
                sb.Append("                 ELSE 0                                                 ");
                sb.Append("            END) AS PTRT                                                ");
                sb.Append("      , SUM(CASE WHEN (SELECT 'Y'                                       ");
                sb.Append("                      FROM MAILING_MODULE_MST_PP D                      ");
                sb.Append("                     WHERE D.RAWID = C.MAILING_MODULE_RAWID             ");
                sb.Append("                       AND D.RAWID = 7) = 'Y'                           ");
                sb.Append("                 THEN 1                                                 ");
                sb.Append("                 ELSE 0                                                 ");
                sb.Append("            END) AS KEYPARA                                             ");
                sb.Append("      , SUM(CASE WHEN (SELECT 'Y'                                       ");
                sb.Append("                      FROM MAILING_MODULE_MST_PP D                      ");
                sb.Append("                     WHERE D.RAWID = C.MAILING_MODULE_RAWID             ");
                sb.Append("                       AND D.RAWID = 8) = 'Y'                           ");
                sb.Append("                 THEN 1                                                 ");
                sb.Append("                 ELSE 0                                                 ");
                sb.Append("            END) AS PPBODY                                              ");
                sb.Append("   FROM EQP_MST_PP A                                                    ");
                sb.Append("        JOIN CODE_MST_PP B                                              ");
                sb.Append("          ON B.CODE     = A.AREA_CD                                     ");
                sb.Append("         AND B.CATEGORY = 'AREA'                                        ");
                sb.Append("         AND B.CODE LIKE :vAREA                                         ");
                sb.Append("        LEFT OUTER JOIN (SELECT T.MAILING_MODULE_RAWID                  ");
                sb.Append("                              , T.EQP_RAWID                             ");
                sb.Append("                           FROM MAILING_MST_PP T                        ");
                sb.Append("                                JOIN USER_MST_PP W                      ");
                sb.Append("                                  ON W.RAWID   = T.USER_RAWID           ");
                sb.Append("                                 AND W.USER_ID = :vUSERID_2             ");
                sb.Append("                        ) C                                             ");
                sb.Append("                     ON C.EQP_RAWID = A.RAWID                           ");
                sb.Append("  WHERE A.EQP_MODEL   LIKE :vMODEL                                      ");
                sb.Append("    AND A.MODULE_NAME LIKE :vMODULE_NAME                                ");
                sb.Append("    AND A.DISPLAY_YN  = 'Y'                                             ");
                sb.Append(" GROUP BY A.RAWID, B.NAME, A.EQP_MODEL, A.MODULE_NAME, A.MODULE_TYPE_CD ");
                sb.Append(" ORDER BY B.NAME, A.EQP_MODEL, A.MODULE_NAME                            ");

                whereField.Add("vUSERID_1", sUserID);
                whereField.Add("vAREA", sArea);
                whereField.Add("vUSERID_2", sUserID);
                whereField.Add("vMODEL", sModel);
                whereField.Add("vMODULE_NAME", sEqpID);

                ds = base.Query(sb.ToString(), whereField);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;
        }

        public DataSet MailInfoSave(DataSet dataSet, string sCreateUser, string sUserID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            DataTable dtUpdate = dataSet.Tables["UPDATE"];

            try
            {
                base.BeginTrans();

                if (dtUpdate.Rows.Count > 0)
                {
                    for (int i = 0; i < dtUpdate.Rows.Count; i++)
                    {
                        StringBuilder _sbDeleteSql = new StringBuilder();

                        //MAILING_MST_PP의 사용자별, 장비별로 등록된 데이타를 모두 지우고 새로 INSERT한다.
                        _sbDeleteSql.Append(" DELETE MAILING_MST_PP A                             ");
                        _sbDeleteSql.Append("  WHERE A.EQP_RAWID  = :vEQPRAWID                    ");
                        _sbDeleteSql.Append("    AND A.USER_RAWID = (SELECT B.RAWID               ");
                        _sbDeleteSql.Append("                          FROM USER_MST_PP B         ");
                        _sbDeleteSql.Append("                         WHERE B.USER_ID = :vUSERID) ");

                        whereField.Clear();
                        whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                        whereField.Add("vUSERID", sUserID);

                        ds = base.Query(_sbDeleteSql.ToString(), whereField);

                        //INSERT PROCESS

                        //CBM INSERT
                        if (dtUpdate.Rows[i]["CBM"].ToString() == "1")
                        {
                            StringBuilder _sbInsertSql = new StringBuilder();

                            _sbInsertSql.Append(" INSERT INTO MAILING_MST_PP(RAWID                ");
                            _sbInsertSql.Append("                          , MAILING_MODULE_RAWID ");
                            _sbInsertSql.Append("                          , EQP_RAWID            ");
                            _sbInsertSql.Append("                          , USER_RAWID           ");
                            _sbInsertSql.Append("                          , KIND                 ");
                            _sbInsertSql.Append("                          , CREATE_BY            ");
                            _sbInsertSql.Append("                          , CREATE_DT)           ");
                            _sbInsertSql.Append(" VALUES (SEQ_MAILING_MST_PP.NEXTVAL              ");
                            _sbInsertSql.Append("       , 1                                       ");
                            _sbInsertSql.Append("       , :vEQPRAWID                              ");
                            _sbInsertSql.Append("       , (SELECT RAWID                           ");
                            _sbInsertSql.Append("            FROM USER_MST_PP                     ");
                            _sbInsertSql.Append("           WHERE USER_ID = :vUSERID)             ");
                            _sbInsertSql.Append("       , 'I'                                     ");
                            _sbInsertSql.Append("       , :vCREATE_BY                             ");
                            _sbInsertSql.Append("       , SYSTIMESTAMP)                           ");

                            whereField.Clear();
                            whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                            whereField.Add("vUSERID", sUserID);
                            whereField.Add("vCREATE_BY", sCreateUser);

                            ds = base.Query(_sbInsertSql.ToString(), whereField);
                        }

                        //TBM INSERT
                        if (dtUpdate.Rows[i]["TBM"].ToString() == "1")
                        {
                            StringBuilder _sbInsertSql = new StringBuilder();

                            _sbInsertSql.Append(" INSERT INTO MAILING_MST_PP(RAWID                ");
                            _sbInsertSql.Append("                          , MAILING_MODULE_RAWID ");
                            _sbInsertSql.Append("                          , EQP_RAWID            ");
                            _sbInsertSql.Append("                          , USER_RAWID           ");
                            _sbInsertSql.Append("                          , KIND                 ");
                            _sbInsertSql.Append("                          , CREATE_BY            ");
                            _sbInsertSql.Append("                          , CREATE_DT)           ");
                            _sbInsertSql.Append(" VALUES (SEQ_MAILING_MST_PP.NEXTVAL              ");
                            _sbInsertSql.Append("       , 2                                       ");
                            _sbInsertSql.Append("       , :vEQPRAWID                              ");
                            _sbInsertSql.Append("       , (SELECT RAWID                           ");
                            _sbInsertSql.Append("            FROM USER_MST_PP                     ");
                            _sbInsertSql.Append("           WHERE USER_ID = :vUSERID)             ");
                            _sbInsertSql.Append("       , 'I'                                     ");
                            _sbInsertSql.Append("       , :vCREATE_BY                             ");
                            _sbInsertSql.Append("       , SYSTIMESTAMP)                           ");

                            whereField.Clear();
                            whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                            whereField.Add("vUSERID", sUserID);
                            whereField.Add("vCREATE_BY", sCreateUser);

                            ds = base.Query(_sbInsertSql.ToString(), whereField);
                        }

                        //STOCK INSERT
                        if (dtUpdate.Rows[i]["STOCK"].ToString() == "1")
                        {
                            StringBuilder _sbInsertSql = new StringBuilder();

                            _sbInsertSql.Append(" INSERT INTO MAILING_MST_PP(RAWID                ");
                            _sbInsertSql.Append("                          , MAILING_MODULE_RAWID ");
                            _sbInsertSql.Append("                          , EQP_RAWID            ");
                            _sbInsertSql.Append("                          , USER_RAWID           ");
                            _sbInsertSql.Append("                          , KIND                 ");
                            _sbInsertSql.Append("                          , CREATE_BY            ");
                            _sbInsertSql.Append("                          , CREATE_DT)           ");
                            _sbInsertSql.Append(" VALUES (SEQ_MAILING_MST_PP.NEXTVAL              ");
                            _sbInsertSql.Append("       , 3                                       ");
                            _sbInsertSql.Append("       , :vEQPRAWID                              ");
                            _sbInsertSql.Append("       , (SELECT RAWID                           ");
                            _sbInsertSql.Append("            FROM USER_MST_PP                     ");
                            _sbInsertSql.Append("           WHERE USER_ID = :vUSERID)             ");
                            _sbInsertSql.Append("       , 'I'                                     ");
                            _sbInsertSql.Append("       , :vCREATE_BY                             ");
                            _sbInsertSql.Append("       , SYSTIMESTAMP)                           ");


                            whereField.Clear();
                            whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                            whereField.Add("vUSERID", sUserID);
                            whereField.Add("vCREATE_BY", sCreateUser);

                            ds = base.Query(_sbInsertSql.ToString(), whereField);
                        }

                        //EC INSERT
                        if (dtUpdate.Rows[i]["EC"].ToString() == "1")
                        {
                            StringBuilder _sbInsertSql = new StringBuilder();

                            _sbInsertSql.Append(" INSERT INTO MAILING_MST_PP(RAWID                ");
                            _sbInsertSql.Append("                          , MAILING_MODULE_RAWID ");
                            _sbInsertSql.Append("                          , EQP_RAWID            ");
                            _sbInsertSql.Append("                          , USER_RAWID           ");
                            _sbInsertSql.Append("                          , KIND                 ");
                            _sbInsertSql.Append("                          , CREATE_BY            ");
                            _sbInsertSql.Append("                          , CREATE_DT)           ");
                            _sbInsertSql.Append(" VALUES (SEQ_MAILING_MST_PP.NEXTVAL              ");
                            _sbInsertSql.Append("       , 4                                       ");
                            _sbInsertSql.Append("       , :vEQPRAWID                              ");
                            _sbInsertSql.Append("       , (SELECT RAWID                           ");
                            _sbInsertSql.Append("            FROM USER_MST_PP                     ");
                            _sbInsertSql.Append("           WHERE USER_ID = :vUSERID)             ");
                            _sbInsertSql.Append("       , 'I'                                     ");
                            _sbInsertSql.Append("       , :vCREATE_BY                             ");
                            _sbInsertSql.Append("       , SYSTIMESTAMP)                           ");

                            whereField.Clear();
                            whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                            whereField.Add("vUSERID", sUserID);
                            whereField.Add("vCREATE_BY", sCreateUser);

                            ds = base.Query(_sbInsertSql.ToString(), whereField);

                            if (dtUpdate.Rows[i]["MODULE_TYPE_CD"].ToString() == "M")
                            {
                                //장비 정보가 메일링에 존재하는지 확인
                                string query = "";
                                query += string.Format(@"SELECT M.RAWID
                                                           FROM MAILING_RMS M
                                                                JOIN USER_MST_PP U
                                                                  ON U.RAWID = M.USER_RAWID
                                                                 AND U.USER_ID = '{0}'
                                                          WHERE M.EQP_RAWID = '{1}' ", sUserID, dtUpdate.Rows[i]["EQPRAWID"].ToString());
                                ds = base.Query(query);

                                if (ds.Tables[0].Rows.Count <= 0)
                                {
                                    //rms detail Mailing setting
                                    _sbInsertSql = new StringBuilder();
                                    _sbInsertSql.Append(" INSERT INTO MAILING_RMS(RAWID       ");
                                    _sbInsertSql.Append("                       , USER_RAWID  ");
                                    _sbInsertSql.Append("                       , EQP_RAWID   ");
                                    _sbInsertSql.Append("                       , CREATE_BY   ");
                                    _sbInsertSql.Append("                       , CREATE_DT)  ");
                                    _sbInsertSql.Append(" VALUES (SEQ_MAILING_RMS.NEXTVAL     ");
                                    _sbInsertSql.Append("       , (SELECT RAWID               ");
                                    _sbInsertSql.Append("            FROM USER_MST_PP         ");
                                    _sbInsertSql.Append("           WHERE USER_ID = :vUSERID) ");
                                    _sbInsertSql.Append("       , :vEQPRAWID                  ");
                                    _sbInsertSql.Append("       , :vCREATE_BY                 ");
                                    _sbInsertSql.Append("       , SYSTIMESTAMP)               ");

                                    whereField.Clear();
                                    whereField.Add("vUSERID", sUserID);
                                    whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                                    whereField.Add("vCREATE_BY", sCreateUser);

                                    ds = base.Query(_sbInsertSql.ToString(), whereField);
                                }
                            }
                        }
                       

                        //LAMP INSERT
                        if (dtUpdate.Rows[i]["LAMP"].ToString() == "1")
                        {
                            StringBuilder _sbInsertSql = new StringBuilder();

                            _sbInsertSql.Append(" INSERT INTO MAILING_MST_PP(RAWID                ");
                            _sbInsertSql.Append("                          , MAILING_MODULE_RAWID ");
                            _sbInsertSql.Append("                          , EQP_RAWID            ");
                            _sbInsertSql.Append("                          , USER_RAWID           ");
                            _sbInsertSql.Append("                          , KIND                 ");
                            _sbInsertSql.Append("                          , CREATE_BY            ");
                            _sbInsertSql.Append("                          , CREATE_DT)           ");
                            _sbInsertSql.Append(" VALUES (SEQ_MAILING_MST_PP.NEXTVAL              ");
                            _sbInsertSql.Append("       , 5                                       ");
                            _sbInsertSql.Append("       , :vEQPRAWID                              ");
                            _sbInsertSql.Append("       , (SELECT RAWID                           ");
                            _sbInsertSql.Append("            FROM USER_MST_PP                     ");
                            _sbInsertSql.Append("           WHERE USER_ID = :vUSERID)             ");
                            _sbInsertSql.Append("       , 'I'                                     ");
                            _sbInsertSql.Append("       , :vCREATE_BY                             ");
                            _sbInsertSql.Append("       , SYSTIMESTAMP)                           ");

                            whereField.Clear();
                            whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                            whereField.Add("vUSERID", sUserID);
                            whereField.Add("vCREATE_BY", sCreateUser);

                            ds = base.Query(_sbInsertSql.ToString(), whereField);
                        }

                        //PTRT INSERT
                        if (dtUpdate.Rows[i]["PTRT"].ToString() == "1")
                        {
                            StringBuilder _sbInsertSql = new StringBuilder();

                            _sbInsertSql.Append(" INSERT INTO MAILING_MST_PP(RAWID                ");
                            _sbInsertSql.Append("                          , MAILING_MODULE_RAWID ");
                            _sbInsertSql.Append("                          , EQP_RAWID            ");
                            _sbInsertSql.Append("                          , USER_RAWID           ");
                            _sbInsertSql.Append("                          , KIND                 ");
                            _sbInsertSql.Append("                          , CREATE_BY            ");
                            _sbInsertSql.Append("                          , CREATE_DT)           ");
                            _sbInsertSql.Append(" VALUES (SEQ_MAILING_MST_PP.NEXTVAL              ");
                            _sbInsertSql.Append("       , 6                                       ");
                            _sbInsertSql.Append("       , :vEQPRAWID                              ");
                            _sbInsertSql.Append("       , (SELECT RAWID                           ");
                            _sbInsertSql.Append("            FROM USER_MST_PP                     ");
                            _sbInsertSql.Append("           WHERE USER_ID = :vUSERID)             ");
                            _sbInsertSql.Append("       , 'I'                                     ");
                            _sbInsertSql.Append("       , :vCREATE_BY                             ");
                            _sbInsertSql.Append("       , SYSTIMESTAMP)                           ");

                            whereField.Clear();
                            whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                            whereField.Add("vUSERID", sUserID);
                            whereField.Add("vCREATE_BY", sCreateUser);

                            ds = base.Query(_sbInsertSql.ToString(), whereField);
                        }

                        //KEYPARA INSERT
                        if (dtUpdate.Rows[i]["KEYPARA"].ToString() == "1")
                        {
                            StringBuilder _sbInsertSql = new StringBuilder();

                            _sbInsertSql.Append(" INSERT INTO MAILING_MST_PP(RAWID                ");
                            _sbInsertSql.Append("                          , MAILING_MODULE_RAWID ");
                            _sbInsertSql.Append("                          , EQP_RAWID            ");
                            _sbInsertSql.Append("                          , USER_RAWID           ");
                            _sbInsertSql.Append("                          , KIND                 ");
                            _sbInsertSql.Append("                          , CREATE_BY            ");
                            _sbInsertSql.Append("                          , CREATE_DT)           ");
                            _sbInsertSql.Append(" VALUES (SEQ_MAILING_MST_PP.NEXTVAL              ");
                            _sbInsertSql.Append("       , 7                                       ");
                            _sbInsertSql.Append("       , :vEQPRAWID                              ");
                            _sbInsertSql.Append("       , (SELECT RAWID                           ");
                            _sbInsertSql.Append("            FROM USER_MST_PP                     ");
                            _sbInsertSql.Append("           WHERE USER_ID = :vUSERID)             ");
                            _sbInsertSql.Append("       , 'I'                                     ");
                            _sbInsertSql.Append("       , :vCREATE_BY                             ");
                            _sbInsertSql.Append("       , SYSTIMESTAMP)                           ");

                            whereField.Clear();
                            whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                            whereField.Add("vUSERID", sUserID);
                            whereField.Add("vCREATE_BY", sCreateUser);

                            ds = base.Query(_sbInsertSql.ToString(), whereField);
                        }

                        //PPBODY INSERT
                        if (dtUpdate.Rows[i]["PPBODY"].ToString() == "1")
                        {
                            StringBuilder _sbInsertSql = new StringBuilder();

                            _sbInsertSql.Append(" INSERT INTO MAILING_MST_PP(RAWID                ");
                            _sbInsertSql.Append("                          , MAILING_MODULE_RAWID ");
                            _sbInsertSql.Append("                          , EQP_RAWID            ");
                            _sbInsertSql.Append("                          , USER_RAWID           ");
                            _sbInsertSql.Append("                          , KIND                 ");
                            _sbInsertSql.Append("                          , CREATE_BY            ");
                            _sbInsertSql.Append("                          , CREATE_DT)           ");
                            _sbInsertSql.Append(" VALUES (SEQ_MAILING_MST_PP.NEXTVAL              ");
                            _sbInsertSql.Append("       , 8                                       ");
                            _sbInsertSql.Append("       , :vEQPRAWID                              ");
                            _sbInsertSql.Append("       , (SELECT RAWID                           ");
                            _sbInsertSql.Append("            FROM USER_MST_PP                     ");
                            _sbInsertSql.Append("           WHERE USER_ID = :vUSERID)             ");
                            _sbInsertSql.Append("       , 'I'                                     ");
                            _sbInsertSql.Append("       , :vCREATE_BY                             ");
                            _sbInsertSql.Append("       , SYSTIMESTAMP)                           ");

                            whereField.Clear();
                            whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                            whereField.Add("vUSERID", sUserID);
                            whereField.Add("vCREATE_BY", sCreateUser);

                            ds = base.Query(_sbInsertSql.ToString(), whereField);
                           
                        }

                        //RMS_MAILING에 정보를 저장한다.
                        if (dtUpdate.Rows[i]["PPBODY"].ToString() == "1" || dtUpdate.Rows[i]["EC"].ToString() == "1")
                        {
                            StringBuilder _sbInsertSql;

                            if (dtUpdate.Rows[i]["MODULE_TYPE_CD"].ToString() == "M")
                            {
                                //장비 정보가 메일링에 존재하는지 확인
                                //ds = base.Query(string.Format("SELECT RAWID FROM USER_MST_PP WHERE USER_ID = '{0}'", sUserID).ToString());

                                //string userRAWID = ds.Tables[0].Rows[0][0].ToString();

                                string query = "";
                                query += string.Format(@" SELECT M.RAWID
                                                            FROM MAILING_RMS M
                                                                JOIN USER_MST_PP U
                                                                    ON U.RAWID   = M.USER_RAWID
                                                                AND U.USER_ID = '{0}' 
                                                            WHERE M.EQP_RAWID = '{1}' ", sUserID, dtUpdate.Rows[i]["EQPRAWID"].ToString());
                                ds = base.Query(query);

                                if (ds.Tables[0].Rows.Count <= 0)
                                {
                                    //rms detail Mailing setting
                                    _sbInsertSql = new StringBuilder();
                                    _sbInsertSql.Append(" INSERT INTO MAILING_RMS(RAWID       ");
                                    _sbInsertSql.Append("                       , USER_RAWID  ");
                                    _sbInsertSql.Append("                       , EQP_RAWID   ");
                                    _sbInsertSql.Append("                       , CREATE_BY   ");
                                    _sbInsertSql.Append("                       , CREATE_DT)  ");
                                    _sbInsertSql.Append(" VALUES (SEQ_MAILING_RMS.NEXTVAL     ");
                                    _sbInsertSql.Append("       , (SELECT RAWID               ");
                                    _sbInsertSql.Append("            FROM USER_MST_PP         ");
                                    _sbInsertSql.Append("           WHERE USER_ID = :vUSERID) ");
                                    _sbInsertSql.Append("       , :vEQPRAWID                  ");
                                    _sbInsertSql.Append("       , :vCREATE_BY                 ");
                                    _sbInsertSql.Append("       , SYSTIMESTAMP)               ");

                                    whereField.Clear();
                                    whereField.Add("vUSERID", sUserID);
                                    whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                                    whereField.Add("vCREATE_BY", sCreateUser);

                                    ds = base.Query(_sbInsertSql.ToString(), whereField);
                                }
                            }
                        }

                        //할당되지 않은 EQP는 RMS_MAILING에서 제거 한다.
                        if (dtUpdate.Rows[i]["PPBODY"].ToString() == "0" && dtUpdate.Rows[i]["EC"].ToString() == "0")
                        {
                            if (dtUpdate.Rows[i]["MODULE_TYPE_CD"].ToString() == "M")
                            {
                                StringBuilder _sbDeleteSql_rms = new StringBuilder();


                                _sbDeleteSql_rms.Append(" DELETE MAILING_RMS A                                ");
                                _sbDeleteSql_rms.Append("  WHERE A.EQP_RAWID = :vEQPRAWID                     ");
                                _sbDeleteSql_rms.Append("    AND A.USER_RAWID = (SELECT B.RAWID               ");
                                _sbDeleteSql_rms.Append("                          FROM USER_MST_PP B         ");
                                _sbDeleteSql_rms.Append("                         WHERE B.USER_ID = :vUSERID) ");

                                whereField.Clear();
                                whereField.Add("vEQPRAWID", dtUpdate.Rows[i]["EQPRAWID"].ToString());
                                whereField.Add("vUSERID", sUserID);

                                ds = base.Query(_sbDeleteSql_rms.ToString(), whereField);
                            }
                        }
                    }
                }

                base.Commit();

            }
            catch (Exception ex)
            {
                base.RollBack();
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
                throw ex;
            }
            finally
            {
                //base.RollBack();
            }

            return ds;
        }

        public DataSet getSDPTInfo()
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append(" SELECT SDWT_NAME AS NAME ");
                sb.Append("      , RAWID     AS CODE ");
                sb.Append("   FROM SDWT_MST_PP       ");

                ds = base.Query(sb.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;
        }

        public DataSet getAREAInfo()
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append(" SELECT NAME              ");
                sb.Append("      , CODE              ");
                sb.Append("   FROM CODE_MST_PP       ");
                sb.Append("  WHERE CATEGORY = 'AREA' ");
                sb.Append(" ORDER BY NAME            ");

                ds = base.Query(sb.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;
        }

        public DataSet getAreaUserInfo(string sGubun, string sAreaTeam)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                if (sGubun == "Area")
                {
                    StringBuilder sb = new StringBuilder();

                    sb.Append(" SELECT USER_NAME AS NAME   ");
                    sb.Append("      , RAWID     AS CODE   ");
                    sb.Append("   FROM USER_MST_PP         ");
                    sb.Append("  WHERE AREA_CD = :vAREA_CD ");
                    sb.Append(" ORDER BY USER_NAME         ");

                    whereField.Clear();
                    whereField.Add("vAREA_CD", sAreaTeam);

                    ds = base.Query(sb.ToString(), whereField);

                }
                else if (sGubun == "Team")
                {
                    StringBuilder sb = new StringBuilder();

                    sb.Append(" SELECT B.USER_NAME AS NAME         ");
                    sb.Append("      , B.RAWID     AS CODE         ");
                    sb.Append("   FROM SDWT_LINK_USER_MST_PP A     ");
                    sb.Append("        JOIN USER_MST_PP B          ");
                    sb.Append("          ON B.RAWID = A.USER_RAWID ");
                    sb.Append("  WHERE A.SDWT_RAWID = :vSDWT_CD    ");
                    sb.Append(" ORDER BY B.USER_NAME               ");

                    whereField.Clear();
                    whereField.Add("vSDWT_CD", sAreaTeam);

                    ds = base.Query(sb.ToString(), whereField);
                }
                else if (sGubun == "ALL")
                {
                    StringBuilder sb = new StringBuilder();

                    sb.Append(" SELECT USER_NAME AS NAME ");
                    sb.Append("      , RAWID     AS CODE ");
                    sb.Append("   FROM USER_MST_PP       ");
                    sb.Append(" ORDER BY USER_NAME       ");

                    ds = base.Query(sb.ToString());
                }

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;
        }

        public DataSet getSearchUserInfo(string sGubun, string sAreaTeam, string sUserID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                if (sGubun == "ALL")
                {
                    StringBuilder sb = new StringBuilder();

                    sb.Append(" SELECT USER_NAME    AS USERNAME     ");
                    sb.Append("      , USER_ID      AS USERID       ");
                    sb.Append("      , AREA_CD      AS AREA_CD      ");
                    sb.Append("      , EMAILADDRESS AS EMAILADDRESS ");
                    sb.Append("      , 0            AS CHK          ");
                    sb.Append("   FROM USER_MST_PP                  ");
                    sb.Append("  WHERE RAWID LIKE :vUSERID          ");
                    sb.Append(" ORDER BY USER_NAME                  ");

                    whereField.Clear();
                    whereField.Add("vUSERID", sUserID);
                    ds = base.Query(sb.ToString(), whereField);
                }
                else if (sGubun == "Area")
                {
                    StringBuilder sb = new StringBuilder();

                    sb.Append(" SELECT USER_NAME    AS USERNAME     ");
                    sb.Append("      , USER_ID      AS USERID       ");
                    sb.Append("      , AREA_CD      AS AREA_CD      ");
                    sb.Append("      , EMAILADDRESS AS EMAILADDRESS ");
                    sb.Append("      , 0            AS CHK          ");
                    sb.Append("   FROM USER_MST_PP                  ");
                    sb.Append("  WHERE AREA_CD LIKE :vAREA_CD       ");
                    sb.Append("    AND RAWID   LIKE :vUSERID        ");
                    sb.Append(" ORDER BY USER_NAME                  ");

                    whereField.Clear();
                    whereField.Add("vAREA_CD", sAreaTeam);
                    whereField.Add("vUSERID", sUserID);

                    ds = base.Query(sb.ToString(), whereField);
                }
                else if (sGubun == "Team")
                {
                    StringBuilder sb = new StringBuilder();

                    sb.Append(" SELECT B.USER_NAME    AS USERNAME     ");
                    sb.Append("      , B.USER_ID      AS USERID       ");
                    sb.Append("      , B.AREA_CD      AS AREA_CD      ");
                    sb.Append("      , B.EMAILADDRESS AS EMAILADDRESS ");
                    sb.Append("      , 0              AS CHK          ");
                    sb.Append("   FROM SDWT_LINK_USER_MST_PP A        ");
                    sb.Append("        JOIN USER_MST_PP B             ");
                    sb.Append("          ON B.RAWID    = A.USER_RAWID ");
                    sb.Append("         AND B.RAWID LIKE :vUSERID     ");
                    sb.Append("  WHERE A.SDWT_RAWID LIKE :vSDWT_RAWID ");
                    sb.Append(" ORDER BY B.USER_NAME                  ");

                    whereField.Clear();
                    whereField.Add("vUSERID", sUserID);
                    whereField.Add("vSDWT_RAWID", sAreaTeam);

                    ds = base.Query(sb.ToString(), whereField);
                }

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;

        }

        public DataSet getApprovalSearchUserInfo(string sGubun, string sAreaTeam, string sNotInUserID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                if (sGubun == "USERNAME")
                {
                    StringBuilder sb = new StringBuilder();

                    /**
                     * [eCommonC] SQL Migration to ANSISQL
                     * Edward 2021.03.30
                     * ANSISQL : NVL ==> COALESCE
                     */
                    sb.Append(" SELECT LINE                                                                         ");
                    sb.Append("      , AREA_CD                                                                      ");
                    sb.Append("      , USER_ID                                                                      ");
                    sb.Append("      , USER_NAME                                                                    ");
                    sb.Append("      , EMAILADDRESS                                                                 ");
                    sb.Append("      , RAWID                                                                        ");
                    sb.Append("   FROM USER_MST_PP                                                                  ");
                    sb.Append("  WHERE USER_NAME LIKE :vUSERNAME || '%'                                             ");
                    sb.Append("    AND INSTR(',' || :vNOTINUSERID, ',' || COALESCE(TO_CHAR(RAWID), '^') || ',') = 0 ");
                    sb.Append(" ORDER BY USER_NAME                                                                  ");

                    whereField.Clear();
                    whereField.Add("vUSERNAME", sAreaTeam);
                    whereField.Add("vNOTINUSERID", sNotInUserID);

                    ds = base.Query(sb.ToString(), whereField);
                }
                else if (sGubun == "AREA")
                {
                    StringBuilder sb = new StringBuilder();

                    /**
                     * [eCommonC] SQL Migration to ANSISQL
                     * Edward 2021.03.30
                     * ANSISQL : NVL ==> COALESCE
                     */
                    sb.Append(" SELECT LINE                                                                         ");
                    sb.Append("      , AREA_CD                                                                      ");
                    sb.Append("      , USER_ID                                                                      ");
                    sb.Append("      , USER_NAME                                                                    ");
                    sb.Append("      , EMAILADDRESS                                                                 ");
                    sb.Append("      , RAWID                                                                        ");
                    sb.Append("   FROM USER_MST_PP                                                                  ");
                    sb.Append("  WHERE AREA_CD LIKE :vAREA_CD                                                       ");
                    sb.Append("    AND INSTR(',' || :vNOTINUSERID, ',' || COALESCE(TO_CHAR(RAWID), '^') || ',') = 0 ");
                    sb.Append(" ORDER BY USER_NAME                                                                  ");

                    whereField.Clear();
                    whereField.Add("vAREA_CD", sAreaTeam);
                    whereField.Add("vNOTINUSERID", sNotInUserID);

                    ds = base.Query(sb.ToString(), whereField);
                }
                else if (sGubun == "SDPT")
                {
                    StringBuilder sb = new StringBuilder();

                    /**
                     * [eCommonC] SQL Migration to ANSISQL
                     * Edward 2021.03.30
                     * ANSISQL : NVL ==> COALESCE
                     */
                    sb.Append(" SELECT B.LINE                                                                              ");
                    sb.Append("      , B.AREA_CD                                                                           ");
                    sb.Append("      , B.USER_ID                                                                           ");
                    sb.Append("      , B.USER_NAME                                                                         ");
                    sb.Append("      , B.EMAILADDRESS                                                                      ");
                    sb.Append("      , B.RAWID                                                                             ");
                    sb.Append("   FROM SDWT_LINK_USER_MST_PP A                                                             ");
                    sb.Append("        JOIN USER_MST_PP B                                                                  ");
                    sb.Append("          ON B.RAWID = A.USER_RAWID                                                         ");
                    sb.Append("         AND INSTR(',' || :vNOTINUSERID, ',' || COALESCE(TO_CHAR(B.RAWID), '^') || ',') = 0 ");
                    sb.Append("  WHERE A.SDWT_RAWID LIKE :vSDWT_RAWID                                                      ");
                    sb.Append(" ORDER BY B.USER_NAME                                                                       ");

                    whereField.Clear();
                    whereField.Add("vNOTINUSERID", sNotInUserID);
                    whereField.Add("vSDWT_RAWID", sAreaTeam);

                    ds = base.Query(sb.ToString(), whereField);
                }

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;

        }

        public DataSet copyMailInfo(DataSet dataSet, string sUserID, string sCreateUserID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;
            string copyUser;

            try
            {
                base.BeginTrans();
                StringBuilder _sbSql = new StringBuilder();

                for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                {
                    copyUser = dataSet.Tables[0].Rows[i][1].ToString();

                    //DELETE
                    _sbSql.Remove(0, _sbSql.Length);
                    _sbSql.Append(" DELETE MAILING_MST_PP                                  ");
                    _sbSql.Append("  WHERE USER_RAWID = (SELECT RAWID                      ");
                    _sbSql.Append("                        FROM USER_MST_PP                ");
                    _sbSql.Append("                       WHERE USER_ID = :vCOPYUSERRAWID) ");
                    
                    whereField.Clear();
                    whereField.Add("vCOPYUSERRAWID", copyUser);

                    ds = base.Query(_sbSql.ToString(), whereField);

                    //INSERT
                    _sbSql.Remove(0, _sbSql.Length);
                    _sbSql.Append(" INSERT INTO MAILING_MST_PP(RAWID                    ");
                    _sbSql.Append("                          , MAILING_MODULE_RAWID     ");
                    _sbSql.Append("                          , EQP_RAWID                ");
                    _sbSql.Append("                          , USER_RAWID               ");
                    _sbSql.Append("                          , KIND                     ");
                    _sbSql.Append("                          , CREATE_BY                ");
                    _sbSql.Append("                          , CREATE_DT)               ");
                    _sbSql.Append("     SELECT SEQ_MAILING_MST_PP.NEXTVAL               ");
                    _sbSql.Append("          , MAILING_MODULE_RAWID                     ");
                    _sbSql.Append("          , EQP_RAWID                                ");
                    _sbSql.Append("          , (SELECT RAWID                            ");
                    _sbSql.Append("               FROM USER_MST_PP                      ");
                    _sbSql.Append("              WHERE USER_ID = :vCOPYUSERRAWID)       ");
                    _sbSql.Append("          , KIND                                     ");
                    _sbSql.Append("          , :vCREATEBY                               ");
                    _sbSql.Append("          , SYSTIMESTAMP                             ");
                    _sbSql.Append("       FROM MAILING_MST_PP                           ");
                    _sbSql.Append("      WHERE USER_RAWID = (SELECT RAWID               ");
                    _sbSql.Append("                            FROM USER_MST_PP         ");
                    _sbSql.Append("                           WHERE USER_ID = :vUSERID) ");


                    whereField.Clear();
                    whereField.Add("vCOPYUSERRAWID", copyUser);
                    whereField.Add("vCREATEBY", sCreateUserID);
                    whereField.Add("vUSERID", sUserID);

                    ds = base.Query(_sbSql.ToString(), whereField);

                }

                base.Commit();

            }
            catch (Exception ex)
            {
                base.RollBack();
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
                throw ex;
            }

            return ds;

        }

        public DataSet getGroupAuthority(string sApplication, string sGroup)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {


            }
            catch (Exception ex)
            {

            }

            return ds;
        }

        public DataSet GetSDWTData()
        {
            DataSet dsReturn = new DataSet();

            try
            {
                LinkedList fieldData = new LinkedList();
                StringBuilder sbQuery = new StringBuilder(1024);

                /**
                 * [eCommonC] SQL Migration to ANSISQL
                 * Edward 2021.03.30
                 * ANSISQL : DECODE ==> CASE WHEN / DECODE ==> CASE WHEN
                 */
                sbQuery.Append(" SELECT A.SDWT_NAME                                      ");
                sbQuery.Append("      , A.DESCRIPTION                                    ");
                sbQuery.Append("      , A.LINE                                           ");
                sbQuery.Append("      , A.AREA_CD                                        ");
                sbQuery.Append("      , (SELECT NAME                                     ");
                sbQuery.Append("           FROM CODE_MST_PP                              ");
                sbQuery.Append("          WHERE CATEGORY = 'AREA'                        ");
                sbQuery.Append("            AND CODE     = A.AREA_CD)                    ");
                sbQuery.Append("            AREA_NAME                                    ");
                sbQuery.Append("      , A.SDWT_TYPE_CD                                   ");
                sbQuery.Append("      , (SELECT NAME                                     ");
                sbQuery.Append("           FROM CODE_MST_PP                              ");
                sbQuery.Append("          WHERE CATEGORY = 'SDWT_TYPE'                   ");
                sbQuery.Append("            AND CODE     = A.SDWT_TYPE_CD)               ");
                sbQuery.Append("            SDWT_TYPE_NAME                               ");
                sbQuery.Append("      , CASE WHEN B.ASSIGN_EQ   IS NULL                  ");
                sbQuery.Append("             THEN 'N'                                    ");
                sbQuery.Append("             ELSE 'Y'                                    ");
                sbQuery.Append("        END AS ASSIGN_EQ                                 ");
                sbQuery.Append("      , CASE WHEN C.ASSIGN_USER IS NULL                  ");
                sbQuery.Append("             THEN 'N'                                    ");
                sbQuery.Append("             ELSE 'Y'                                    ");
                sbQuery.Append("        END AS ASSIGN_USER                               ");
                sbQuery.Append("      , A.RAWID                                          ");
                sbQuery.Append("   FROM SDWT_MST_PP A                                    ");
                sbQuery.Append("        LEFT OUTER JOIN                                  ");
                sbQuery.Append("                (SELECT SDWT_RAWID                       ");
                sbQuery.Append("                      , COUNT(EQP_RAWID) AS ASSIGN_EQ    ");
                sbQuery.Append("                   FROM SDWT_LINK_MST_PP                 ");
                sbQuery.Append("                  WHERE SDWT_RAWID IS NOT NULL           ");
                sbQuery.Append("                 GROUP BY SDWT_RAWID) B                  ");
                sbQuery.Append("             ON A.RAWID = B.SDWT_RAWID                   ");
                sbQuery.Append("        LEFT OUTER JOIN                                  ");
                sbQuery.Append("                (SELECT SDWT_RAWID                       ");
                sbQuery.Append("                      , COUNT(USER_RAWID) AS ASSIGN_USER ");
                sbQuery.Append("                   FROM USER_MST_PMM                     ");
                sbQuery.Append("                  WHERE SDWT_RAWID IS NOT NULL           ");
                sbQuery.Append("                 GROUP BY SDWT_RAWID) C                  ");
                sbQuery.Append("             ON A.RAWID = C.SDWT_RAWID                   ");
                sbQuery.Append(" ORDER BY A.RAWID                                        ");

                dsReturn = base.Query(sbQuery.ToString(), fieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception err)
            {
                DSUtil.SetResult(dsReturn, 0, "", err.Message.ToString());
            }
            finally
            {
                base.Close();
            }

            return dsReturn;
        }


        public DataSet getLine()
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append(" SELECT NAME              ");
                sb.Append("      , CODE              ");
                sb.Append("   FROM CODE_MST_PP       ");
                sb.Append("  WHERE CATEGORY = 'LINE' ");
                sb.Append(" ORDER BY NAME            ");

                ds = base.Query(sb.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;
        }

        public DataSet getSdwtType()
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append(" SELECT NAME                   ");
                sb.Append("      , CODE                   ");
                sb.Append("   FROM CODE_MST_PP            ");
                sb.Append("  WHERE CATEGORY = 'SDWT_TYPE' ");
                sb.Append(" ORDER BY NAME                 ");

                ds = base.Query(sb.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
            }
            return ds;
        }

        public DataSet SaveSDWTData(DataSet ds, string userid)
        {
            DataSet dsReturn = new DataSet();
            StringBuilder sbReturn = new StringBuilder(1024);
            BISTel.Common.Data.Server.Common dsCommon = new BISTel.Common.Data.Server.Common();

            int iTotal = 0;
            int iSuccess = 0;
            int iFail = 0;

            string duplicatesdpt = "";

            try
            {
                // base.BeginTrans();
                LinkedList fieldData = new LinkedList();
                StringBuilder sbQuery = new StringBuilder(1024);

                if (ds.Tables.Contains("INSERT"))
                {
                    foreach (DataRow dr in ds.Tables["INSERT"].Rows)
                    {
                        iTotal++;

                        //1. INSERT  하기 전에 동일 이름의 SDWT가 있는지 살펴보아야 한다.
                        // SDWT는 전 Line에서 Unique 한 이름으로.
                        fieldData.Clear();
                        sbQuery.Remove(0, sbQuery.Length);

                        fieldData.Add("vSDWT_NAME", dr["SDWT_NAME"].ToString());

                        sbQuery.Append(" SELECT SDWT_NAME               ");
                        sbQuery.Append("   FROM SDWT_MST_PP             ");
                        sbQuery.Append("  WHERE SDWT_NAME = :vSDWT_NAME ");

                        DataSet dsSameCode = base.Query(sbQuery.ToString(), fieldData);
                        bool isExistCode = false;

                        if (base.ErrorMessage.Length > 0)
                        {
                            iFail++;
                        }
                        else
                        {
                            if (dsSameCode.Tables.Count > 0)
                            {
                                if (dsSameCode.Tables[0].Rows.Count > 0)
                                {
                                    isExistCode = true;
                                }
                            }

                            if (isExistCode == false)
                            {
                                fieldData.Clear();
                                sbQuery.Remove(0, sbQuery.Length);

                                fieldData.Add("vSDWT_NAME", dr["SDWT_NAME"].ToString());
                                fieldData.Add("vDESCRIPTION", dr["DESCRIPTION"].ToString());
                                fieldData.Add("vLINE", dr["LINE"].ToString());
                                fieldData.Add("vAREA_CD", dr["AREA_CD"].ToString());
                                fieldData.Add("vSDWT_TYPE_CD", dr["SDWT_TYPE_CD"].ToString());
                                fieldData.Add("vCREATE_BY", userid);

                                sbQuery.Append(" INSERT INTO SDWT_MST_PP(RAWID        ");
                                sbQuery.Append("                       , SDWT_NAME    ");
                                sbQuery.Append("                       , DESCRIPTION  ");
                                sbQuery.Append("                       , LINE         ");
                                sbQuery.Append("                       , AREA_CD      ");
                                sbQuery.Append("                       , SDWT_TYPE_CD ");
                                sbQuery.Append("                       , CREATE_BY    ");
                                sbQuery.Append("                       , CREATE_DTTS) ");
                                sbQuery.Append(" VALUES (SEQ_SDWT_MST_PP.NEXTVAL      ");
                                sbQuery.Append("       , :vSDWT_NAME                  ");
                                sbQuery.Append("       , :vDESCRIPTION                ");
                                sbQuery.Append("       , :vLINE                       ");
                                sbQuery.Append("       , :vAREA_CD                    ");
                                sbQuery.Append("       , :vSDWT_TYPE_CD               ");
                                sbQuery.Append("       , :vCREATE_BY                  ");
                                sbQuery.Append("       , SYSDATE)                     ");

                                dsReturn = base.Query(sbQuery.ToString(), fieldData);

                                if (base.ErrorMessage.Length > 0)
                                {
                                    iFail++;
                                }
                                else iSuccess++;
                            }
                            else
                            {
                                duplicatesdpt += ",[" + dr["SDWT_NAME"].ToString() + "] ";
                                iFail++;
                            }
                        }
                    }
                }

                if (ds.Tables.Contains("UPDATE"))
                {

                    foreach (DataRow dr in ds.Tables["UPDATE"].Rows)
                    {
                        iTotal++;

                        //1. update  하기 전에 동일 이름의 SDWT가 있는지 살펴보아야 한다.
                        // SDWT는 전 Line에서 Unique 한 이름으로.
                        fieldData.Clear();
                        sbQuery.Remove(0, sbQuery.Length);

                        fieldData.Add("vSDWT_NAME", dr["SDWT_NAME"].ToString());
                        fieldData.Add("vRAWID", dr["RAWID"].ToString());

                        sbQuery.Append(" SELECT SDWT_NAME               ");
                        sbQuery.Append("   FROM SDWT_MST_PP             ");
                        sbQuery.Append("  WHERE SDWT_NAME = :vSDWT_NAME ");
                        sbQuery.Append("    AND RAWID    <> :vRAWID     ");

                        DataSet dsSameCode = base.Query(sbQuery.ToString(), fieldData);
                        bool isExistCode = false;

                        if (base.ErrorMessage.Length > 0)
                        {
                            iFail++;
                        }
                        else
                        {
                            if (dsSameCode.Tables.Count > 0)
                            {
                                if (dsSameCode.Tables[0].Rows.Count > 0)
                                {
                                    isExistCode = true;
                                }
                            }

                            if (isExistCode == false)
                            {
                                fieldData.Clear();
                                sbQuery.Remove(0, sbQuery.Length);

                                fieldData.Add("vSDWT_NAME", dr["SDWT_NAME"].ToString());
                                fieldData.Add("vDESCRIPTION", dr["DESCRIPTION"].ToString());
                                fieldData.Add("vLINE", dr["LINE"].ToString());
                                fieldData.Add("vAREA_CD", dr["AREA_CD"].ToString());
                                fieldData.Add("vSDWT_TYPE_CD", dr["SDWT_TYPE_CD"].ToString());
                                fieldData.Add("vLAST_UPDATE_BY", userid);
                                fieldData.Add("vRAWID", dr["RAWID"].ToString());                                

                                sbQuery.Append(" UPDATE SDWT_MST_PP                         ");
                                sbQuery.Append("    SET SDWT_NAME        = :vSDWT_NAME      ");
                                sbQuery.Append("      , DESCRIPTION      = :vDESCRIPTION    ");
                                sbQuery.Append("      , LINE             = :vLINE           ");
                                sbQuery.Append("      , AREA_CD          = :vAREA_CD        ");
                                sbQuery.Append("      , SDWT_TYPE_CD     = :vSDWT_TYPE_CD   ");
                                sbQuery.Append("      , LAST_UPDATE_BY   = :vLAST_UPDATE_BY ");
                                sbQuery.Append("      , LAST_UPDATE_DTTS = SYSDATE          ");
                                sbQuery.Append(" WHERE  RAWID            = :vRAWID          ");

                                dsReturn = base.Query(sbQuery.ToString(), fieldData);

                                if (base.ErrorMessage.Length > 0)
                                {
                                    iFail++;
                                }
                                else iSuccess++;
                            }
                            else
                            {
                                duplicatesdpt += ",[" + dr["SDWT_NAME"].ToString() + "] ";
                                iFail++;
                            }
                        }
                    }
                }

                if (ds.Tables.Contains("DELETE"))
                {
                    foreach (DataRow dr in ds.Tables["DELETE"].Rows)
                    {
                        fieldData.Clear();
                        sbQuery.Remove(0, sbQuery.Length);

                        fieldData.Add("vRAWID", dr["RAWID"].ToString());
                        fieldData.Add("vSDWT_NAME", dr["SDWT_NAME"].ToString());

                        sbQuery.Append(" DELETE SDWT_MST_PP             ");
                        sbQuery.Append("  WHERE RAWID     = :vRAWID     ");
                        sbQuery.Append("    AND SDWT_NAME = :vSDWT_NAME ");

                        dsReturn = base.Query(sbQuery.ToString(), fieldData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            iFail++;
                        }
                        else
                        {
                            iSuccess++;

                            fieldData.Clear();
                            sbQuery.Remove(0, sbQuery.Length);

                            fieldData.Add("vSDWT_RAWID", dr["RAWID"].ToString());

                            sbQuery.Append(" DELETE FROM SDWT_LINK_MST_PP     ");
                            sbQuery.Append("  WHERE SDWT_RAWID = :vSDWT_RAWID ");

                            dsReturn = base.Query(sbQuery.ToString(), fieldData);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sbReturn.Append(base.ErrorMessage);
                sbReturn.Append("\r\n");
                sbReturn.Append(ex.Message);
                DSUtil.SetResult(dsReturn, 0, "", sbReturn.ToString());
            }
            finally
            {
                base.Close();

                if (duplicatesdpt.Length > 0)
                {
                    duplicatesdpt = duplicatesdpt.Substring(1, duplicatesdpt.Length - 1);

                    DataTable dtDup = new DataTable();
                    dtDup.TableName = "DUPLICATESDPT";
                    dtDup.Columns.Add("DUPLICATESDPT");
                    DataRow dr = dtDup.NewRow();
                    dr[0] = duplicatesdpt;
                    dtDup.Rows.Add(dr);
                    dsReturn.Tables.Add(dtDup);
                }
            }

            return dsReturn;
        }

        public DataSet GetSDWT()
        {
            DataSet dsReturn = new DataSet();

            try
            {
                LinkedList whereFieldData = new LinkedList();
                StringBuilder sbQuery = new StringBuilder(1024);

                sbQuery.Append(" SELECT A.SDWT_NAME AS SDWT    ");
                sbQuery.Append("      , A.RAWID                ");
                sbQuery.Append("   FROM SDWT_MST_PP A          ");
                sbQuery.Append("  WHERE A.SDWT_TYPE_CD = 'EQP' ");

                dsReturn = base.Query(sbQuery.ToString(), whereFieldData);
            }
            catch (Exception err)
            {
                DSUtil.SetResult(dsReturn, 0, "", err.Message.ToString());
            }
            finally
            {
                base.Close();
            }

            return dsReturn;
        }

        public DataSet GetEQPModelBySDWT(string sdwt)
        {
            //SEARCH SAME AREA, SAME EQP_MODEL  BY SDWT
            DataSet dsReturn = new DataSet();

            try
            {
                LinkedList whereFieldData = new LinkedList();
                StringBuilder sbQuery = new StringBuilder(1024);

                whereFieldData.Add("vRAWID_1", sdwt);
                whereFieldData.Add("vRAWID_2", sdwt);

                /**
                 * [eCommonC] SQL Migration to ANSISQL
                 * Edward 2021.03.30
                 * ANSISQL : NVL ==> COALESCE / DECODE ==> CASE WHEN
                 */
                sbQuery.Append(" SELECT EP.EQP_MODEL                                                      ");
                sbQuery.Append("      , EP.EQP_MODEL AS CODE                                              ");
                sbQuery.Append("   FROM EQP_MST_PP EP                                                     ");
                sbQuery.Append("        JOIN SDWT_MST_PP CP                                               ");
                sbQuery.Append("          ON CP.LINE    = EP.LINE                                         ");
                sbQuery.Append("         AND CP.AREA_CD = EP.AREA_CD                                      ");
                sbQuery.Append("         AND INSTR(','|| CASE WHEN :vRAWID_1 IS NULL                      ");
                sbQuery.Append("                              THEN TO_CHAR(CP.RAWID)                      ");
                sbQuery.Append("                              ELSE :vRAWID_2                              ");
                sbQuery.Append("                         END|| ','                                        ");
                sbQuery.Append("                    , ',' || COALESCE(TO_CHAR(CP.RAWID), '^') || ',') > 0 ");
                sbQuery.Append("  WHERE EP.DISPLAY_YN = 'Y'                                               ");
                sbQuery.Append(" GROUP BY EQP_MODEL                                                       ");
                sbQuery.Append(" ORDER BY EQP_MODEL                                                       ");

                dsReturn = base.Query(sbQuery.ToString(), whereFieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }

            }
            catch (Exception err)
            {
                DSUtil.SetResult(dsReturn, 0, "", err.Message.ToString());
            }
            finally
            {
                base.Close();
            }

            return dsReturn;
        }

        public DataSet GetAssignedEQP(string rawid)
        {
            DataSet dsReturn = new DataSet();
            try
            {
                LinkedList fieldData = new LinkedList();
                StringBuilder sbQuery = new StringBuilder(1024);

                fieldData.Add("vSDWT_RAWID_1", rawid);
                fieldData.Add("vSDWT_RAWID_2", rawid);

                /**
                 * [eCommonC] SQL Migration to ANSISQL
                 * Edward 2021.03.30
                 * ANSISQL : NVL ==> COALESCE / DECODE ==> CASE WHEN
                 */
                sbQuery.Append(" SELECT 'False'       AS CHECKBOX                                     ");
                sbQuery.Append("      , A.MODULE_NAME AS EQP_ID                                       ");
                sbQuery.Append("      , B.RAWID                                                       ");
                sbQuery.Append("      , CASE WHEN B.EQP_RAWID IS NULL                                 ");
                sbQuery.Append("             THEN A.RAWID                                             ");
                sbQuery.Append("             ELSE B.EQP_RAWID                                         ");
                sbQuery.Append("        END          AS EQP_RAWID                                     ");
                sbQuery.Append("      , C.SDWT_NAME  AS SDWT_NAME                                     ");
                sbQuery.Append("      , B.SDWT_RAWID AS SDWT_RAWID                                    ");
                sbQuery.Append("   FROM EQP_MST_PP A                                                  ");
                sbQuery.Append("        JOIN SDWT_LINK_MST_PP B                                       ");
                sbQuery.Append("          ON B.EQP_RAWID = A.RAWID                                    ");
                sbQuery.Append("         AND INSTR(',' || CASE WHEN :vSDWT_RAWID_1 IS NULL            ");
                sbQuery.Append("                               THEN TO_CHAR(B.SDWT_RAWID)             ");
                sbQuery.Append("                               ELSE :vSDWT_RAWID_2                    ");
                sbQuery.Append("                          END || ','                                  ");
                sbQuery.Append("            , ',' || COALESCE(TO_CHAR(B.SDWT_RAWID), '^') || ',') > 0 ");
                sbQuery.Append("        JOIN SDWT_MST_PP C                                            ");
                sbQuery.Append("          ON C.RAWID =  B.SDWT_RAWID                                  ");
                sbQuery.Append("  WHERE A.DISPLAY_YN = 'Y'                                            ");
                sbQuery.Append(" ORDER BY EQP_ID                                                      ");

                dsReturn = base.Query(sbQuery.ToString(), fieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }

            }
            catch (Exception err)
            {
                DSUtil.SetResult(dsReturn, 0, "", err.Message.ToString());
            }
            finally
            {
                base.Close();
            }
            return dsReturn;
        }

        public DataSet GetForAssignEQP(string rawid, string eqp_model)
        {
            DataSet dsReturn = new DataSet();
            try
            {
                LinkedList fieldData = new LinkedList();
                StringBuilder sbQuery = new StringBuilder(1024);

                fieldData.Add("vEQP_MODEL_1", eqp_model);
                fieldData.Add("vEQP_MODEL_2", eqp_model);
                fieldData.Add("vSDWT_RAWID", rawid);

                /**
                 * [eCommonC] SQL Migration to ANSISQL
                 * Edward 2021.03.30
                 * ANSISQL : NVL ==> COALESCE / DECODE ==> CASE WHEN
                 */
                sbQuery.Append(" SELECT 'False'       AS CHECKBOX                                  ");
                sbQuery.Append("      , A.MODULE_NAME AS EQP_ID                                    ");
                sbQuery.Append("      , B.RAWID                                                    ");
                sbQuery.Append("      , CASE WHEN B.EQP_RAWID IS NULL                              ");
                sbQuery.Append("             THEN A.RAWID                                          ");
                sbQuery.Append("             ELSE B.EQP_RAWID                                      ");
                sbQuery.Append("        END AS EQP_RAWID                                           ");
                sbQuery.Append("      , CASE WHEN B.EQP_RAWID IS NULL                              ");
                sbQuery.Append("             THEN 'Y'                                              ");
                sbQuery.Append("             ELSE 'N'                                              ");
                sbQuery.Append("        END         AS INSERT_FLAG                                 ");
                sbQuery.Append("      , C.SDWT_NAME AS SDWT_NAME                                   ");
                sbQuery.Append("      , C.RAWID     AS SDWT_RAWID                                  ");
                sbQuery.Append("   FROM EQP_MST_PP A                                               ");
                sbQuery.Append("        LEFT OUTER JOIN SDWT_LINK_MST_PP B                         ");
                sbQuery.Append("                     ON B.EQP_RAWID = A.RAWID                      ");
                sbQuery.Append("        JOIN SDWT_MST_PP C                                         ");
                sbQuery.Append("          ON C.LINE = A.LINE                                       ");
                sbQuery.Append("         AND C.AREA_CD = A.AREA_CD                                 ");
                sbQuery.Append("         AND INSTR(',' || CASE WHEN :vEQP_MODEL_1 IS NULL          ");
                sbQuery.Append("                               THEN A.EQP_MODEL                    ");
                sbQuery.Append("                               ELSE :vEQP_MODEL_2                  ");
                sbQuery.Append("                          END || ','                               ");
                sbQuery.Append("                   , ',' || COALESCE(A.EQP_MODEL, '^') || ',') > 0 ");
                sbQuery.Append("         AND C.RAWID = :vSDWT_RAWID                                ");
                sbQuery.Append("  WHERE A.DISPLAY_YN = 'Y'                                         ");
                sbQuery.Append("    AND B.SDWT_RAWID IS NULL                                       ");
                sbQuery.Append(" ORDER BY EQP_ID                                                   ");

                dsReturn = base.Query(sbQuery.ToString(), fieldData);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }

            }
            catch (Exception err)
            {
                DSUtil.SetResult(dsReturn, 0, "", err.Message.ToString());
            }
            finally
            {
                base.Close();
            }
            return dsReturn;

        }

        public DataSet SaveCancelAssignEQP(DataSet ds, string userid)
        {
            DataSet dsReturn = new DataSet();

            StringBuilder sbReturn = new StringBuilder(1024);

            int iTotal = 0;
            int iSuccess = 0;
            int iFail = 0;

            try
            {
                LinkedList fieldData = new LinkedList();
                StringBuilder sbQuery = new StringBuilder(1024);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        string code = dr["SDWT_NAME"].ToString();
                        string rawid = dr["RAWID"].ToString();
                        string eqp_id = dr["EQP_ID"].ToString();

                        fieldData.Clear();
                        sbQuery.Remove(0, sbQuery.Length);

                        fieldData.Add("RAWID", rawid);

                        sbQuery.Append(" DELETE FROM SDWT_LINK_MST_PP ");
                        sbQuery.Append(" WHERE  RAWID=:RAWID ");

                        dsReturn = base.Query(sbQuery.ToString(), fieldData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            iFail++;
                        }
                        else
                        {
                            iSuccess++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sbReturn.Append(base.ErrorMessage);
            }
            finally
            {
                base.Close();
                sbReturn.AppendFormat("Assign Cancel EQP Total Count={0}, Success Count={1}, Fail Count={2} ", iTotal, iSuccess, iFail);

                DSUtil.SetResult(dsReturn, 1, "", sbReturn.ToString());
            }

            return dsReturn;
        }

        public DataSet SaveAssignEQP(DataSet ds, string userid)
        {
            DataSet dsReturn = new DataSet();

            StringBuilder sbReturn = new StringBuilder(1024);

            int iTotal = 0;
            int iSuccess = 0;
            int iFail = 0;

            try
            {
                LinkedList fieldData = new LinkedList();
                StringBuilder sbQuery = new StringBuilder(1024);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        iTotal++;

                        string sdwt_rawid = dr["SDWT_RAWID"].ToString();
                        string eqp_rawid = dr["EQP_RAWID"].ToString();
                        string sdwt = dr["SDWT_NAME"].ToString();
                        string rawid = dr["RAWID"].ToString();
                        string eqp_id = dr["EQP_ID"].ToString();
                        string insert_flag = dr["INSERT_FLAG"].ToString();

                        sbQuery.Remove(0, sbQuery.Length);
                        fieldData.Clear();

                        if (insert_flag == "Y")
                        {
                            fieldData.Add("vEQP_RAWID", eqp_rawid);
                            fieldData.Add("vSDWT_RAWID", sdwt_rawid);
                            fieldData.Add("vCREATE_BY", userid);

                            sbQuery.Append(" INSERT INTO SDWT_LINK_MST_PP(RAWID        ");
                            sbQuery.Append("                            , EQP_RAWID    ");
                            sbQuery.Append("                            , SDWT_RAWID   ");
                            sbQuery.Append("                            , CREATE_BY    ");
                            sbQuery.Append("                            , CREATE_DTTS) ");
                            sbQuery.Append(" VALUES (SEQ_SDWT_LINK_MST_PP.NEXTVAL      ");
                            sbQuery.Append("       , :vEQP_RAWID                       ");
                            sbQuery.Append("       , :vSDWT_RAWID                      ");
                            sbQuery.Append("       , :vCREATE_BY                       ");
                            sbQuery.Append("       , SYSDATE)                          ");

                        }
                        else
                        {
                            fieldData.Add("vSDWT_RAWID", sdwt_rawid);
                            fieldData.Add("vCREATE_BY", userid);
                            fieldData.Add("vRAWID", rawid);

                            sbQuery.Append(" UPDATE SDWT_LINK_MST_PP                ");
                            sbQuery.Append("    SET SDWT_RAWID       = :vSDWT_RAWID ");
                            sbQuery.Append("      , LAST_UPDATE_BY   = :vCREATE_BY  ");
                            sbQuery.Append("      , LAST_UPDATE_DTTS = SYSDATE      ");
                            sbQuery.Append("  WHERE RAWID = :vRAWID                 ");

                        }

                        dsReturn = base.Query(sbQuery.ToString(), fieldData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            iFail++;
                        }
                        else
                        {
                            iSuccess++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sbReturn.Append(base.ErrorMessage);
            }
            finally
            {
                base.Close();
                sbReturn.AppendFormat("Assign EQP Total Count={0}, Success Count={1}, Fail Count={2} ", iTotal, iSuccess, iFail);
                DSUtil.SetResult(dsReturn, 1, "", sbReturn.ToString());
            }

            return dsReturn;

        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet getApprovalInfo(string sModule, string sCurrState, string sLine, string sArea, string sSdpt, string sFromDate, string sToDate, string sMyCheck, string sUserID)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder();

        //        if (sMyCheck == "True")
        //        {
        //            /**
        //             * [eCommonC] SQL Migration to ANSISQL
        //             * Edward 2021.03.30
        //             * ANSISQL : NVL ==> COALESCE / DECODE ==> CASE WHEN
        //             */
        //            sb.Append(" SELECT AP.RAWID                      AS RAWID                                             ");
        //            sb.Append("      , TO_CHAR(AP.RAWID, '00000000') AS APPROVAL_ID                                       ");
        //            sb.Append("      , AP.MODULE_CD                  AS MODULE_CD                                         ");
        //            sb.Append("      , CP1.NAME                      AS MODULE_NAME                                       ");
        //            sb.Append("      , AP.MODULE_CD || TRIM(TO_CHAR(AP.MODULE_RAWID, '00000000')) AS MODULE_ID            ");
        //            sb.Append("      , AP.MODULE_RAWID        AS MODULE_RAWID                                             ");
        //            sb.Append("      , AP.CURRENT_STATE_CD    AS CURRENT_STATE_CD                                         ");
        //            sb.Append("      , CP2.NAME               AS CURRENT_STATE_NAME                                       ");
        //            sb.Append("      , AP.DRAFT_ORD           AS DRAFT_ORD                                                ");
        //            sb.Append("      , AP.DRAFT_BY            AS DRAFT_BY                                                 ");
        //            sb.Append("      , UT1.USER_NAME          AS DRAFT_NAME                                               ");
        //            sb.Append("      , TO_CHAR(AP.DRAFT_DT, 'YYYY-MM-DD HH24:MI:SS') AS DRAFT_DATE                        ");
        //            sb.Append("      , AP.CURRENT_APPROVAL_BY AS CURRENT_APPROVAL_BY                                      ");
        //            sb.Append("      , UT2.USER_NAME          AS CURRENT_APPROVAL_NAME                                    ");
        //            sb.Append("      , AP.CURRENT_APPROVAL_ORD                                                            ");
        //            sb.Append("      , AP.APPSUBJECT          AS APPSUBJECT                                               ");
        //            sb.Append("      , AP.APPROVALINFO        AS APPROVALINFO                                             ");
        //            sb.Append("      , TO_CHAR(AP.LAST_UPDATE_DT, 'YYYY-MM-DD HH24:MI:SS') AS LAST_UPDATE_DATE            ");
        //            sb.Append("      , TO_CHAR(                                                                           ");
        //            sb.Append("            ROUND(                                                                         ");
        //            sb.Append("                (TO_DATE(TO_CHAR(CASE WHEN CP2.CODE_DESC2 = 'Y'                            ");
        //            sb.Append("                                      THEN AP.LAST_UPDATE_DT                               ");
        //            sb.Append("                                      ELSE SYSDATE                                         ");
        //            sb.Append("                                 END, 'YYYYMMDDHH24MISS')                                  ");
        //            sb.Append("                       , 'YYYYMMDDHH24MISS')                                               ");
        //            sb.Append("                 - TO_DATE(TO_CHAR(AP.CREATE_DT, 'YYYYMMDDHH24MISS'), 'YYYYMMDDHH24MISS')) ");
        //            sb.Append("              , 1))                                                                        ");
        //            sb.Append("        || ' DAY' AS INTERVAL_TIME                                                         ");
        //            sb.Append("   FROM APPROVAL_MST_PP AP                                                                 ");
        //            sb.Append("        LEFT OUTER JOIN USER_MST_PP UT1                                                    ");
        //            sb.Append("                     ON UT1.RAWID = AP.DRAFT_BY                                            ");
        //            sb.Append("        LEFT OUTER JOIN USER_MST_PP UT2                                                    ");
        //            sb.Append("                     ON UT2.RAWID = AP.CURRENT_APPROVAL_BY                                 ");
        //            sb.Append("        JOIN APPROVAL_CODE_MST_PP CP1                                                      ");
        //            sb.Append("          ON CP1.KIND = 'APPROVAL_MODULE'                                                  ");
        //            sb.Append("         AND CP1.CODE = AP.MODULE_CD                                                       ");
        //            sb.Append("        JOIN APPROVAL_CODE_MST_PP CP2                                                      ");
        //            sb.Append("          ON CP2.KIND       = 'APPROVAL_STATE'                                             ");
        //            sb.Append("         AND CP2.CODE       = AP.CURRENT_STATE_CD                                          ");
        //            sb.Append("         AND CP2.CODE_DESC2 = 'N'                                                          ");
        //            sb.Append("         AND CP2.CODE_DESC1 = 'Y'                                                          ");
        //            sb.Append("         AND CP2.CODE_DESC5 = 'Y'                                                          ");
        //            sb.Append("  WHERE INSTR(',' || CASE WHEN :vMODULE_CD_1 = ''                                          ");
        //            sb.Append("                          THEN COALESCE(AP.MODULE_CD, '^')                                 ");
        //            sb.Append("                          ELSE :vMODULE_CD_2                                               ");
        //            sb.Append("                     END || ','                                                            ");
        //            sb.Append("            , ',' || COALESCE(AP.MODULE_CD, '^') || ',') > 0                               ");
        //            sb.Append("    AND AP.DRAFT_BY = :vUSERID_1                                                           ");
        //            sb.Append(" UNION ALL                                                                                 ");
        //            sb.Append(" SELECT AP.RAWID                      AS RAWID                                             ");
        //            sb.Append("      , TO_CHAR(AP.RAWID, '00000000') AS APPROVAL_ID                                       ");
        //            sb.Append("      , AP.MODULE_CD                  AS MODULE_CD                                         ");
        //            sb.Append("      , CP1.NAME                      AS MODULE_NAME                                       ");
        //            sb.Append("      , AP.MODULE_CD || TRIM(TO_CHAR(AP.MODULE_RAWID, '00000000')) AS MODULE_ID            ");
        //            sb.Append("      , AP.MODULE_RAWID     AS MODULE_RAWID                                                ");
        //            sb.Append("      , AP.CURRENT_STATE_CD AS CURRENT_STATE_CD                                            ");
        //            sb.Append("      , CP2.NAME            AS CURRENT_STATE_NAME                                          ");
        //            sb.Append("      , AP.DRAFT_ORD        AS DRAFT_ORD                                                   ");
        //            sb.Append("      , AP.DRAFT_BY         AS DRAFT_BY                                                    ");
        //            sb.Append("      , UT1.USER_NAME       AS DRAFT_NAME                                                  ");
        //            sb.Append("      , TO_CHAR(AP.DRAFT_DT, 'YYYY-MM-DD HH24:MI:SS') AS DRAFT_DATE                        ");
        //            sb.Append("      , AP.CURRENT_APPROVAL_BY AS CURRENT_APPROVAL_BY                                      ");
        //            sb.Append("      , UT2.USER_NAME          AS CURRENT_APPROVAL_NAME                                    ");
        //            sb.Append("      , AP.CURRENT_APPROVAL_ORD                                                            ");
        //            sb.Append("      , AP.APPSUBJECT   AS APPSUBJECT                                                      ");
        //            sb.Append("      , AP.APPROVALINFO AS APPROVALINFO                                                    ");
        //            sb.Append("      , TO_CHAR(AP.LAST_UPDATE_DT, 'YYYY-MM-DD HH24:MI:SS') AS LAST_UPDATE_DATE            ");
        //            sb.Append("      , TO_CHAR(                                                                           ");
        //            sb.Append("            ROUND(                                                                         ");
        //            sb.Append("                (TO_DATE(TO_CHAR(CASE WHEN CP2.CODE_DESC2 = 'Y'                            ");
        //            sb.Append("                                      THEN AP.LAST_UPDATE_DT                               ");
        //            sb.Append("                                      ELSE SYSDATE                                         ");
        //            sb.Append("                                 END, 'YYYYMMDDHH24MISS')                                  ");
        //            sb.Append("                       , 'YYYYMMDDHH24MISS')                                               ");
        //            sb.Append("                 - TO_DATE(TO_CHAR(AP.CREATE_DT, 'YYYYMMDDHH24MISS'), 'YYYYMMDDHH24MISS')) ");
        //            sb.Append("              , 1))                                                                        ");
        //            sb.Append("        || ' DAY' AS INTERVAL_TIME                                                         ");
        //            sb.Append("   FROM APPROVAL_MST_PP AP                                                                 ");
        //            sb.Append("        LEFT OUTER JOIN USER_MST_PP UT1                                                    ");
        //            sb.Append("                     ON UT1.RAWID = AP.DRAFT_BY                                            ");
        //            sb.Append("        LEFT OUTER JOIN USER_MST_PP UT2                                                    ");
        //            sb.Append("                     ON UT2.RAWID = AP.CURRENT_APPROVAL_BY                                 ");
        //            sb.Append("        JOIN APPROVAL_CODE_MST_PP CP1                                                      ");
        //            sb.Append("          ON CP1.KIND = 'APPROVAL_MODULE'                                                  ");
        //            sb.Append("         AND CP1.CODE = AP.MODULE_CD                                                       ");
        //            sb.Append("        JOIN APPROVAL_CODE_MST_PP CP2                                                      ");
        //            sb.Append("          ON CP2.KIND       = 'APPROVAL_STATE'                                             ");
        //            sb.Append("         AND CP2.CODE       = AP.CURRENT_STATE_CD                                          ");
        //            sb.Append("         AND CP2.CODE_DESC2 = 'N'                                                          ");
        //            sb.Append("         AND CP2.CODE_DESC1 = 'Y'                                                          ");
        //            sb.Append("  WHERE INSTR(',' || CASE WHEN :vMODULE_CD_3 = ''                                          ");
        //            sb.Append("                          THEN COALESCE(AP.MODULE_CD, '^')                                 ");
        //            sb.Append("                          ELSE :vMODULE_CD_4                                               ");
        //            sb.Append("                     END || ','                                                            ");
        //            sb.Append("            , ',' || COALESCE(AP.MODULE_CD, '^') || ',') > 0                               ");
        //            sb.Append("    AND AP.RAWID IN (SELECT DISTINCT B.APPROVAL_RAWID                                      ");
        //            sb.Append("                       FROM APPROVAL_MST_PP A                                              ");
        //            sb.Append("                            JOIN APPROVAL_USERS_MST_PP B                                   ");
        //            sb.Append("                              ON B.APPROVAL_RAWID = A.RAWID                                ");
        //            sb.Append("                             AND B.APPROVAL_ORD  >= A.CURRENT_APPROVAL_ORD                 ");
        //            sb.Append("                      WHERE A.DRAFT_BY = :vUSERID_2)                                       ");
        //            sb.Append(" UNION ALL                                                                                 ");
        //            sb.Append(" SELECT AP.RAWID                      AS RAWID                                             ");
        //            sb.Append("      , TO_CHAR(AP.RAWID, '00000000') AS APPROVAL_ID                                       ");
        //            sb.Append("      , AP.MODULE_CD                  AS MODULE_CD                                         ");
        //            sb.Append("      , CP1.NAME                      AS MODULE_NAME                                       ");
        //            sb.Append("      , AP.MODULE_CD || TRIM(TO_CHAR(AP.MODULE_RAWID, '00000000')) AS MODULE_ID            ");
        //            sb.Append("      , AP.MODULE_RAWID     AS MODULE_RAWID                                                ");
        //            sb.Append("      , AP.CURRENT_STATE_CD AS CURRENT_STATE_CD                                            ");
        //            sb.Append("      , CP2.NAME            AS CURRENT_STATE_NAME                                          ");
        //            sb.Append("      , AP.DRAFT_ORD        AS DRAFT_ORD                                                   ");
        //            sb.Append("      , AP.DRAFT_BY         AS DRAFT_BY                                                    ");
        //            sb.Append("      , UT1.USER_NAME       AS DRAFT_NAME                                                  ");
        //            sb.Append("      , TO_CHAR(AP.DRAFT_DT, 'YYYY-MM-DD HH24:MI:SS') AS DRAFT_DATE                        ");
        //            sb.Append("      , AP.CURRENT_APPROVAL_BY AS CURRENT_APPROVAL_BY                                      ");
        //            sb.Append("      , UT2.USER_NAME          AS CURRENT_APPROVAL_NAME                                    ");
        //            sb.Append("      , AP.CURRENT_APPROVAL_ORD                                                            ");
        //            sb.Append("      , AP.APPSUBJECT          AS APPSUBJECT                                               ");
        //            sb.Append("      , AP.APPROVALINFO        AS APPROVALINFO                                             ");
        //            sb.Append("      , TO_CHAR(AP.LAST_UPDATE_DT, 'YYYY-MM-DD HH24:MI:SS') AS LAST_UPDATE_DATE            ");
        //            sb.Append("      , TO_CHAR(                                                                           ");
        //            sb.Append("            ROUND(                                                                         ");
        //            sb.Append("                (TO_DATE(TO_CHAR(CASE WHEN CP2.CODE_DESC2 = 'Y'                            ");
        //            sb.Append("                                      THEN AP.LAST_UPDATE_DT                               ");
        //            sb.Append("                                      ELSE SYSDATE                                         ");
        //            sb.Append("                                 END, 'YYYYMMDDHH24MISS')                                  ");
        //            sb.Append("                       , 'YYYYMMDDHH24MISS')                                               ");
        //            sb.Append("                 - TO_DATE(TO_CHAR(AP.CREATE_DT, 'YYYYMMDDHH24MISS'), 'YYYYMMDDHH24MISS')) ");
        //            sb.Append("              , 1))                                                                        ");
        //            sb.Append("        || ' DAY'                                                                          ");
        //            sb.Append("            AS INTERVAL_TIME                                                               ");
        //            sb.Append("   FROM APPROVAL_MST_PP AP                                                                 ");
        //            sb.Append("        LEFT OUTER JOIN USER_MST_PP UT1                                                    ");
        //            sb.Append("                     ON UT1.RAWID = AP.DRAFT_BY                                            ");
        //            sb.Append("        LEFT OUTER JOIN USER_MST_PP UT2                                                    ");
        //            sb.Append("                     ON UT2.RAWID = AP.CURRENT_APPROVAL_BY                                 ");
        //            sb.Append("        JOIN APPROVAL_CODE_MST_PP CP1                                                      ");
        //            sb.Append("          ON CP1.KIND = 'APPROVAL_MODULE'                                                  ");
        //            sb.Append("         AND CP1.CODE = AP.MODULE_CD                                                       ");
        //            sb.Append("        JOIN APPROVAL_CODE_MST_PP CP2                                                      ");
        //            sb.Append("          ON CP2.KIND = 'APPROVAL_STATE'                                                   ");
        //            sb.Append("         AND CP2.CODE = AP.CURRENT_STATE_CD                                                ");
        //            sb.Append("         AND CP2.CODE_DESC2 = 'N'                                                          ");
        //            sb.Append("         AND CP2.CODE_DESC1 = 'N'                                                          ");
        //            sb.Append("  WHERE INSTR(',' || CASE WHEN :MODULE_CD_5 = ''                                           ");
        //            sb.Append("                          THEN COALESCE(AP.MODULE_CD, '^')                                 ");
        //            sb.Append("                          ELSE :MODULE_CD_6                                                ");
        //            sb.Append("                     END || ','                                                            ");
        //            sb.Append("            , ',' || COALESCE(AP.MODULE_CD, '^') || ',') > 0                               ");

        //            whereField.Add("MODULE_CD_1", sModule);
        //            whereField.Add("MODULE_CD_2", sModule);
        //            whereField.Add("USERID_1", sUserID);
        //            whereField.Add("MODULE_CD_3", sModule);
        //            whereField.Add("MODULE_CD_4", sModule);
        //            whereField.Add("USERID_2", sUserID);
        //            whereField.Add("MODULE_CD_5", sModule);
        //            whereField.Add("MODULE_CD_6", sModule);
                    
        //        }
        //        else
        //        {
        //            /**
        //             * [eCommonC] SQL Migration to ANSISQL
        //             * Edward 2021.03.30
        //             * ANSISQL : NVL ==> COALESCE / DECODE ==> CASE WHEN
        //             */
        //            sb.Append(" SELECT AP.RAWID                      AS RAWID                                                                         ");
        //            sb.Append("      , TO_CHAR(AP.RAWID, '00000000') AS APPROVAL_ID                                                                   ");
        //            sb.Append("      , AP.MODULE_CD                  AS MODULE_CD                                                                     ");
        //            sb.Append("      , CP1.NAME                      AS MODULE_NAME                                                                   ");
        //            sb.Append("      , AP.MODULE_CD || TRIM(TO_CHAR(AP.MODULE_RAWID, '00000000')) MODULE_ID                                           ");
        //            sb.Append("      , AP.MODULE_RAWID               AS MODULE_RAWID                                                                  ");
        //            sb.Append("      , AP.CURRENT_STATE_CD           AS CURRENT_STATE_CD                                                              ");
        //            sb.Append("      , CP2.NAME                      AS CURRENT_STATE_NAME                                                            ");
        //            sb.Append("      , AP.DRAFT_ORD                  AS DRAFT_ORD                                                                     ");
        //            sb.Append("      , AP.DRAFT_BY                   AS DRAFT_BY                                                                      ");
        //            sb.Append("      , UT1.USER_NAME                 AS DRAFT_NAME                                                                    ");
        //            sb.Append("      , TO_CHAR(AP.DRAFT_DT, 'YYYY-MM-DD HH24:MI:SS') AS DRAFT_DATE                                                    ");
        //            sb.Append("      , AP.CURRENT_APPROVAL_BY        AS CURRENT_APPROVAL_BY                                                           ");
        //            sb.Append("      , UT2.USER_NAME                 AS CURRENT_APPROVAL_NAME                                                         ");
        //            sb.Append("      , AP.CURRENT_APPROVAL_ORD                                                                                        ");
        //            sb.Append("      , AP.APPSUBJECT                 AS APPSUBJECT                                                                    ");
        //            sb.Append("      , AP.APPROVALINFO               AS APPROVALINFO                                                                  ");
        //            sb.Append("      , TO_CHAR(AP.LAST_UPDATE_DT, 'YYYY-MM-DD HH24:MI:SS') AS LAST_UPDATE_DATE                                        ");
        //            sb.Append("      , TO_CHAR(ROUND((TO_DATE(TO_CHAR(CASE WHEN CP2.CODE_DESC2 = 'Y'                                                  ");
        //            sb.Append("                                            THEN AP.LAST_UPDATE_DT                                                     ");
        //            sb.Append("                                            ELSE SYSDATE                                                               ");
        //            sb.Append("                                       END                                                                             ");
        //            sb.Append("                                     , 'YYYYMMDDHH24MISS')                                                             ");
        //            sb.Append("                             , 'YYYYMMDDHH24MISS')                                                                     ");
        //            sb.Append("                       - TO_DATE(TO_CHAR(AP.CREATE_DT, 'YYYYMMDDHH24MISS'), 'YYYYMMDDHH24MISS'))                       ");
        //            sb.Append("                    , 1))                                                                                              ");
        //            sb.Append("        || ' DAY' AS INTERVAL_TIME                                                                                     ");
        //            sb.Append("   FROM APPROVAL_MST_PP AP                                                                                             ");
        //            sb.Append("        LEFT OUTER JOIN USER_MST_PP UT1                                                                                ");
        //            sb.Append("                     ON UT1.RAWID = AP.DRAFT_BY                                                                        ");
        //            sb.Append("        LEFT OUTER JOIN USER_MST_PP UT2                                                                                ");
        //            sb.Append("                     ON UT2.RAWID = AP.CURRENT_APPROVAL_BY                                                             ");
        //            sb.Append("        JOIN APPROVAL_CODE_MST_PP CP1                                                                                  ");
        //            sb.Append("          ON CP1.KIND = 'APPROVAL_MODULE'                                                                              ");
        //            sb.Append("         AND CP1.CODE = AP.MODULE_CD                                                                                   ");
        //            sb.Append("        JOIN APPROVAL_CODE_MST_PP CP2                                                                                  ");
        //            sb.Append("          ON CP2.KIND = 'APPROVAL_STATE'                                                                               ");
        //            sb.Append("         AND CP2.CODE = AP.CURRENT_STATE_CD                                                                            ");
        //            sb.Append("  WHERE INSTR(   ','                                                                                                   ");
        //            sb.Append("              || CASE WHEN :vMODULE_CD_1 = ''                                                                          ");
        //            sb.Append("                      THEN COALESCE(AP.MODULE_CD, '^')                                                                 ");
        //            sb.Append("                      ELSE :vMODULE_CD_2                                                                               ");
        //            sb.Append("                 END                                                                                                   ");
        //            sb.Append("              || ','                                                                                                   ");
        //            sb.Append("            , ',' || COALESCE(AP.MODULE_CD, '^') || ',') > 0                                                           ");
        //            sb.Append("    AND INSTR(   ','                                                                                                   ");
        //            sb.Append("              || CASE WHEN :vCURR_STATE_CD_1 = ''                                                                      ");
        //            sb.Append("                      THEN COALESCE(AP.CURRENT_STATE_CD, '^')                                                          ");
        //            sb.Append("                      ELSE :vCURR_STATE_CD_2                                                                           ");
        //            sb.Append("                 END                                                                                                   ");
        //            sb.Append("              || ','                                                                                                   ");
        //            sb.Append("            , ',' || COALESCE(AP.CURRENT_STATE_CD, '^') || ',') > 0                                                    ");
        //            sb.Append("    AND (AP.DRAFT_BY IN (SELECT A.RAWID                                                                                ");
        //            sb.Append("                           FROM USER_MST_PP A                                                                          ");
        //            sb.Append("                                JOIN SDWT_LINK_USER_MST_PP C                                                           ");
        //            sb.Append("                                  ON C.USER_RAWID = A.RAWID                                                            ");
        //            sb.Append("                                JOIN SDWT_MST_PP B                                                                     ");
        //            sb.Append("                                  ON B.RAWID = C.SDWT_RAWID                                                            ");
        //            sb.Append("                                 AND INSTR(   ','                                                                      ");
        //            sb.Append("                                              || CASE WHEN :vSDWT_CD_1 = ''                                            ");
        //            sb.Append("                                                      THEN COALESCE(TO_CHAR(C.SDWT_RAWID), '^')                        ");
        //            sb.Append("                                                      ELSE :vSDWT_CD_2                                                 ");
        //            sb.Append("                                                 END                                                                   ");
        //            sb.Append("                                              || ','                                                                   ");
        //            sb.Append("                                            , ',' || COALESCE(TO_CHAR(C.SDWT_RAWID), '^') || ',') > 0                  ");
        //            sb.Append("                          WHERE A.LINE = :vLINE_1                                                                      ");
        //            sb.Append("                            AND INSTR(',' || COALESCE(:vAREA_CD_1, '^') || ',', ',' || A.AREA_CD || ',') > 0)          ");
        //            sb.Append("      OR  AP.RAWID IN (SELECT DISTINCT APPROVAL_RAWID                                                                  ");
        //            sb.Append("                         FROM APPROVAL_USERS_MST_PP                                                                    ");
        //            sb.Append("                        WHERE APPROVAL_USER IN (SELECT A.RAWID                                                         ");
        //            sb.Append("                                                  FROM USER_MST_PP A                                                   ");
        //            sb.Append("                                                       JOIN SDWT_MST_PP B                                              ");
        //            sb.Append("                                                         ON B.RAWID = C.SDWT_RAWID                                     ");
        //            sb.Append("                                                       JOIN SDWT_LINK_USER_MST_PP C                                    ");
        //            sb.Append("                                                         ON C.USER_RAWID = A.RAWID                                     ");
        //            sb.Append("                                                        AND INSTR(                                                     ");
        //            sb.Append("                                                               ','                                                     ");
        //            sb.Append("                                                               || CASE WHEN :SDWT_CD_3 = ''                            ");
        //            sb.Append("                                                                       THEN COALESCE(TO_CHAR(C.SDWT_RAWID), '^')       ");
        //            sb.Append("                                                                       ELSE :SDWT_CD_4                                 ");
        //            sb.Append("                                                                  END                                                  ");
        //            sb.Append("                                                               || ','                                                  ");
        //            sb.Append("                                                             , ',' || COALESCE(TO_CHAR(C.SDWT_RAWID), '^') || ',') > 0 ");
        //            sb.Append("                                                 WHERE A.LINE = :vLINE_2                                               ");
        //            sb.Append("                                                   AND INSTR(',' || COALESCE(:vAREA_CD_2, '^') || ','                  ");
        //            sb.Append("                                                           , ',' || A.AREA_CD || ',') > 0                              ");
        //            sb.Append("                                                   )))                                                                 ");
        //            sb.Append("    AND TO_CHAR(AP.CREATE_DT, 'YYYY-MM-DD') >= :vFROM_DATE                                                             ");
        //            sb.Append("    AND TO_CHAR(AP.CREATE_DT, 'YYYY-MM-DD') <= :vTO_DATE                                                               ");
        //            sb.Append(" ORDER BY AP.MODULE_RAWID DESC                                                                                         ");

        //            whereField.Add("vMODULE_CD_1", sModule);
        //            whereField.Add("vMODULE_CD_2", sModule);
        //            whereField.Add("vCURR_STATE_CD_1", sCurrState);
        //            whereField.Add("vCURR_STATE_CD_2", sCurrState);
        //            whereField.Add("vSDWT_CD_1", sSdpt.ToString());
        //            whereField.Add("vSDWT_CD_2", sSdpt.ToString());
        //            whereField.Add("vLINE_1", sLine);
        //            whereField.Add("vAREA_CD_1", sArea);
        //            whereField.Add("SDWT_CD_3", sSdpt.ToString());
        //            whereField.Add("SDWT_CD_4", sSdpt.ToString());
        //            whereField.Add("vLINE_2", sLine);
        //            whereField.Add("vAREA_CD_2", sArea);
        //            whereField.Add("vFROM_DATE", sFromDate);
        //            whereField.Add("vTO_DATE", sToDate);

        //        }

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");

        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_USERS_MST_PP / APPROVAL_STATE_HST_PP
         */
        //public DataSet GetApprovalForSheet(DataSet ds, string sType)
        //{
        //    DataSet dsReturn = new DataSet();

        //    try
        //    {
        //        LinkedList whereField = new LinkedList();
        //        StringBuilder sb = new StringBuilder(1024);

        //        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
        //        {
        //            DataTable dtResult = new DataTable(ds.Tables[0].Rows[i]["APPROVALID"].ToString());

        //            sb.Remove(0, sb.Length);

        //            whereField.Clear();


        //            //복원점,변경점,결재화면(결재화면은 SOP_RAWID가 아니고 실제로는 결재RAWID 임.)

        //            sb.Append(" SELECT SA.RAWID MODULEID,															");
        //            sb.Append("        SAU.APPROVAL_ORD ORD,                          ");
        //            sb.Append("        UT.USER_NAME APPROVER,                         ");
        //            sb.Append("        SAU.DRAFT_BY REPOTER,                          ");
        //            sb.Append("        DECODE(SAS.RAWID,'','FALSE','TRUE') APP        ");
        //            sb.Append("   FROM APPROVAL_USERS_MST_PP SAU,                     ");
        //            sb.Append("        APPROVAL_STATE_HST_PP SAS,                     ");
        //            sb.Append("        USER_MST_PP UT,                                ");
        //            sb.Append("        APPROVAL_MST_PP SA                             ");

        //            if (sType != "APPROVAL")
        //            {
        //                sb.Append("  WHERE SA.MODULE_RAWID = REPLACE(:RAWID,'0','') ");
        //                sb.Append("    AND SA.MODULE_CD = :MODULE_CD                  ");
        //            }
        //            else
        //            {
        //                sb.Append("  WHERE SA.RAWID = :RAWID                   ");
        //            }

        //            sb.Append("    AND SAU.APPROVAL_RAWID = SA.RAWID                  ");
        //            sb.Append("    AND SAU.APPROVAL_USER = UT.RAWID                   ");
        //            sb.Append("    AND SAU.APPROVAL_ORD = SAS.APPROVAL_ORD(+)         ");
        //            sb.Append("    AND SAU.APPROVAL_RAWID = SAS.APPROVAL_RAWID(+)     ");
        //            sb.Append("    ORDER BY SAU.APPROVAL_ORD                          ");

        //            whereField.Add("RAWID", ds.Tables[0].Rows[i]["APPROVALID"].ToString());

        //            if (sType != "APPROVAL")
        //            {
        //                whereField.Add("MODULE_CD", sType);
        //            }

        //            dtResult = base.Query(sb.ToString(), whereField).Tables[0];

        //            DataTable dtTemp = new DataTable();
        //            dtTemp = dtResult.Copy();
        //            dtTemp.TableName = ds.Tables[0].Rows[i]["APPROVALID"].ToString();

        //            if (base.ErrorMessage.Length > 0)
        //            {
        //                DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            }
        //            else
        //            {
        //                dsReturn.Tables.Add(dtTemp);
        //            }

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return dsReturn;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP / APPROVAL_CODE_MST_PP
         */
        //public DataSet GetApproval(string sRawID)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        whereField.Clear();

        //        sb.Append(" SELECT TO_CHAR(AP.RAWID,'00000000') APPROVAL_ID,																			");
        //        sb.Append("        AP.RAWID,                                                                      ");
        //        sb.Append("        AP.MODULE_CD,                                                                  ");
        //        sb.Append("        CM1.NAME MODULE_CD_NAME,                                                       ");
        //        sb.Append("        AP.MODULE_RAWID,                                                               ");
        //        sb.Append("        AP.CURRENT_STATE_CD,                                                           ");
        //        sb.Append("        STAT.NAME CURR_STATE,                                                          ");
        //        sb.Append("        TO_CHAR(STAT.CODE_DESC1) ISREPORT,                                             ");
        //        sb.Append("        TO_CHAR(STAT.CODE_DESC2) ISFINISH,                                             ");
        //        sb.Append("        TO_CHAR(STAT.CODE_DESC3) ISAPPROVAL,                                           ");
        //        sb.Append("        AP.DRAFT_ORD,                                                                  ");
        //        sb.Append("        AP.DRAFT_BY,                                                                   ");
        //        sb.Append("        UT1.USER_NAME DRAFT_NAME,                                                      ");
        //        sb.Append("        UT1.USER_ID DRAFT_ID,                                                          ");
        //        sb.Append("        TO_CHAR(AP.DRAFT_DT,'YYYY-MM-DD HH24:MI:SS') DRAFT_DT,                         ");
        //        sb.Append("        AP.CURRENT_APPROVAL_BY,                                                        ");
        //        sb.Append("        UT2.USER_NAME CURR_APPROVER_NAME,                                              ");
        //        sb.Append("        UT2.LINE,                                                                      ");
        //        sb.Append("        UT2.USER_ID CURR_APPROVER_ID,                                                  ");
        //        sb.Append("        UT2.EMAILADDRESS CURR_APPROVER_MAIL,                                           ");
        //        sb.Append("        AP.CURRENT_APPROVAL_ORD,                                                       ");
        //        sb.Append("        AP.LAST_APPROVAL_BY,                                                           ");
        //        sb.Append("        UT3.USER_NAME LAST_APPROVAL_NAME,                                              ");
        //        sb.Append("        AP.BEFORE_APPROVAL_BY,                                                         ");
        //        sb.Append("        UT4.USER_NAME BEFORE_APPROVAL_NAME,                                            ");
        //        sb.Append("        AP.BEFORE_APPROVAL_ORD,                                                        ");
        //        sb.Append("        AP.APPSUBJECT,                                                                 ");
        //        sb.Append("        AP.APPROVALINFO,                                                               ");
        //        sb.Append("        TO_CHAR(AP.LAST_UPDATE_DT,'YYYY-MM-DD HH24:MI:SS') CHANGE_DT,                  ");
        //        sb.Append("        NEXT_AP.APPROVAL_USER NEXT_APPROVER,                                           ");
        //        sb.Append("        UT5.USER_NAME NEXT_APPROVER_NAME,                                              ");
        //        sb.Append("        NEXT_AP.APPROVAL_ORD NEXT_APPROVER_ORD,                                        ");
        //        sb.Append("        DECODE(AP.ISMAILING,'1','Y','N') ISMAILING,                                    ");
        //        sb.Append("        DECODE(AP.ISSMS,'1','Y','N') ISSMS,                                            ");
        //        sb.Append("        UT6.USER_ID CREATER_ID,                                                        ");
        //        sb.Append("        UT6.EMAILADDRESS CREATER_MAIL,                                                 ");
        //        sb.Append("        UT6.USER_NAME CREATER_NAME                                                     ");
        //        sb.Append("   FROM APPROVAL_MST_PP AP,                                                            ");
        //        sb.Append("        APPROVAL_CODE_MST_PP CM1,                                                      ");
        //        sb.Append("        APPROVAL_CODE_MST_PP STAT,                                                     ");
        //        sb.Append("        USER_MST_PP UT1,                                                               ");
        //        sb.Append("        USER_MST_PP UT2,                                                               ");
        //        sb.Append("        USER_MST_PP UT3,                                                               ");
        //        sb.Append("        USER_MST_PP UT4,                                                               ");
        //        sb.Append("        USER_MST_PP UT5,                                                               ");
        //        sb.Append("        USER_MST_PP UT6,                                                               ");
        //        sb.Append("        (                                                                              ");
        //        sb.Append("            SELECT AU.APPROVAL_RAWID, AU.APPROVAL_USER, AU.APPROVAL_ORD                ");
        //        sb.Append("              FROM APPROVAL_USERS_MST_PP AU,                                           ");
        //        sb.Append("                   APPROVAL_USERS_MST_PP BU,                                           ");
        //        sb.Append("                   APPROVAL_MST_PP AP                                                  ");
        //        sb.Append("             WHERE BU.APPROVAL_RAWID = AU.APPROVAL_RAWID                               ");
        //        sb.Append("               AND AU.DRAFT_ORD = BU.DRAFT_ORD                                         ");
        //        sb.Append("               AND AU.APPROVAL_ORD = LTRIM(TO_CHAR(BU.APPROVAL_ORD + 1, '09'))         ");
        //        sb.Append("               AND BU.APPROVAL_USER = AP.CURRENT_APPROVAL_BY                           ");
        //        sb.Append("               AND AU.APPROVAL_RAWID = AP.RAWID                                        ");
        //        sb.Append("               AND BU.DRAFT_ORD = AP.DRAFT_ORD                                         ");
        //        sb.Append("               AND AP.RAWID = :RAWID                                                   ");
        //        sb.Append("         ) NEXT_AP                                                                     ");
        //        sb.Append("  WHERE CM1.KIND = 'APPROVAL_MODULE'                                                   ");
        //        sb.Append("    AND AP.MODULE_CD = CM1.CODE                                                        ");
        //        sb.Append("    AND STAT.KIND = 'APPROVAL_STATE'                                                   ");
        //        sb.Append("    AND AP.CURRENT_STATE_CD = STAT.CODE                                                ");
        //        sb.Append("    AND AP.DRAFT_BY = UT1.RAWID(+)                                                     ");
        //        sb.Append("    AND AP.CURRENT_APPROVAL_BY = UT2.RAWID(+)                                          ");
        //        sb.Append("    AND AP.LAST_APPROVAL_BY = UT3.RAWID(+)                                             ");
        //        sb.Append("    AND AP.BEFORE_APPROVAL_BY = UT4.RAWID(+)                                           ");
        //        sb.Append("    AND NEXT_AP.APPROVAL_USER = UT5.RAWID(+)                                           ");
        //        sb.Append("    AND AP.RAWID = :RAWID                                                              ");
        //        sb.Append("    AND AP.RAWID = NEXT_AP.APPROVAL_RAWID(+)                                           ");
        //        sb.Append("    AND AP.CREATE_BY = UT6.RAWID(+)                                                    ");

        //        whereField.Add("RAWID", sRawID);

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP / APPROVAL_CODE_MST_PP
         */
        //public DataSet GetApprovalHistory(string sRawID)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        whereField.Clear();

        //        sb.Append(" SELECT A.BEFORE_STATE_CD,																					");
        //        sb.Append("        B.NAME BEFORE_STATE_NAME,                                  ");
        //        sb.Append("        A.AFTER_STATE_CD,                                          ");
        //        sb.Append("        C.NAME AFTER_STATE_NAME,                                   ");
        //        sb.Append("        A.ACTION_CD,                                               ");
        //        sb.Append("        D.NAME ACTION_NAME,                                        ");
        //        sb.Append("        A.COMMENTS,                                                ");
        //        sb.Append("        A.CREATE_BY,                                               ");
        //        sb.Append("        E.USER_NAME ACTION_USER,                                   ");
        //        sb.Append("        TO_CHAR(A.CREATE_DT,'YYYY-MM-DD HH24:MI:SS') AS CHANGE_DT, ");
        //        sb.Append("        A.RAWID                                                    ");
        //        sb.Append("   FROM APPROVAL_HST_PP A,                                         ");
        //        sb.Append("        APPROVAL_CODE_MST_PP B,                                    ");
        //        sb.Append("        APPROVAL_CODE_MST_PP C,                                    ");
        //        sb.Append("        APPROVAL_CODE_MST_PP D,                                    ");
        //        sb.Append("        USER_MST_PP E                                              ");
        //        sb.Append("  WHERE A.APPROVAL_RAWID = :RAWID                                  ");
        //        sb.Append("    AND B.KIND = 'APPROVAL_STATE'                                  ");
        //        sb.Append("    AND A.BEFORE_STATE_CD = B.CODE(+)                              ");
        //        sb.Append("    AND C.KIND = 'APPROVAL_STATE'                                  ");
        //        sb.Append("    AND A.AFTER_STATE_CD = C.CODE(+)                               ");
        //        sb.Append("    AND D.KIND = 'APPROVAL_ACTION'                                 ");
        //        sb.Append("    AND A.ACTION_CD = D.CODE(+)                                    ");
        //        sb.Append("    AND A.CREATE_BY = E.RAWID(+)                                   ");
        //        sb.Append("  ORDER BY A.CREATE_DT DESC                                        ");

        //        whereField.Add("RAWID", sRawID);

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_USERS_MST_PP
         */
        //public DataSet GetApprover(string sRawID)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        whereField.Clear();

        //        sb.Append("SELECT TO_CHAR(A.RAWID) RAWID,	");
        //        sb.Append("       A.APPROVAL_RAWID,         ");
        //        sb.Append("       A.APPROVAL_USER,          ");
        //        sb.Append("       A.APPROVAL_ORD,           ");
        //        sb.Append("       A.DRAFT_ORD,              ");
        //        sb.Append("       A.DRAFT_BY,               ");
        //        sb.Append("       A.APPROVAL_GRP,           ");
        //        sb.Append("       B.USER_NAME,              ");
        //        sb.Append("       B.USER_ID                 ");
        //        sb.Append("  FROM APPROVAL_USERS_MST_PP A,  ");
        //        sb.Append("       USER_MST_PP B             ");
        //        sb.Append(" WHERE A.APPROVAL_USER = B.RAWID ");
        //        sb.Append("   AND A.APPROVAL_RAWID = :RAWID ");
        //        sb.Append("ORDER BY APPROVAL_ORD            ");

        //        whereField.Add("RAWID", sRawID);

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_USERS_MST_PP
         */
        //public DataSet GetNextApprover(string sRawID, string sCurrApprover, string sReporterOrd)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        whereField.Clear();

        //        if (sCurrApprover == "")
        //        {
        //            sb.Append(" SELECT B.USER_ID APPROVER, A.APPROVAL_ORD      ");
        //            sb.Append("   FROM APPROVAL_USERS_MST_PP A, USER_MST_PP B  ");
        //            sb.Append("  WHERE A.APPROVAL_USER = B.RAWID               ");
        //            sb.Append("    AND A.APPROVAL_RAWID = :APPROVAL_RAWID      ");
        //            sb.Append("    AND A.APPROVAL_ORD = '1'                    ");
        //            sb.Append("    AND A.DRAFT_ORD = :REPORTER_ORD             ");

        //            whereField.Add("APPROVAL_RAWID", sRawID);
        //            whereField.Add("REPORTER_ORD", sReporterOrd);

        //        }
        //        else
        //        {
        //            sb.Append(" SELECT T.APPROVAL_USER, T.APPROVAL_ORD                            ");
        //            sb.Append("   FROM APPROVAL_USERS_MST_PP T,                                   ");
        //            sb.Append("       ( SELECT A.APPROVAL_ORD                                     ");
        //            sb.Append("           FROM APPROVAL_USERS_MST_PP A                            ");
        //            sb.Append("          WHERE A.APPROVAL_RAWID = :APPROVAL_RAWID                 ");
        //            sb.Append("            AND A.APPROVAL_USER = :APPROVAER                       ");
        //            sb.Append("            AND A.DRAFT_ORD = :REPORTER_ORD ) W                    ");
        //            sb.Append("  WHERE T.APPROVAL_RAWID = :APPROVAL_RAWID                         ");
        //            sb.Append("    AND T.APPROVAL_ORD = LTRIM(TO_CHAR(W.APPROVAL_ORD + 1, '09'))  ");

        //            whereField.Add("APPROVAL_RAWID", sRawID);
        //            whereField.Add("APPROVAER", sCurrApprover);
        //            whereField.Add("REPORTER_ORD", sReporterOrd);

        //        }

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_HST_PP / APPROVAL_USERS_MST_PP
         */
        //public DataSet GetBeforeApprover(string sRawID, string sCurUserid)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        whereField.Clear();

        //        sb.Append(" SELECT E.ACTION_CD, E.APPROVAL_BY, G.APPROVAL_ORD                 ");
        //        sb.Append("   FROM APPROVAL_HST_PP E,                                         ");
        //        sb.Append("        (SELECT MAX(T.RAWID) RAWID                                 ");
        //        sb.Append("           FROM APPROVAL_HST_PP T, USER_MST_PP W                   ");
        //        sb.Append("          WHERE T.RAWID < (SELECT MAX(A.RAWID) RAWID               ");
        //        sb.Append("                           FROM APPROVAL_HST_PP A, USER_MST_PP B   ");
        //        sb.Append("                          WHERE A.APPROVAL_BY = B.RAWID            ");
        //        sb.Append("                            AND B.USER_ID = :USERID                ");
        //        sb.Append("                            AND A.APPROVAL_RAWID = :RAWID )        ");
        //        sb.Append("            AND APPROVAL_RAWID = :RAWID                            ");
        //        sb.Append("            AND T.APPROVAL_BY = W.RAWID                            ");
        //        sb.Append("            AND (T.APPROVAL_BY IS NULL OR W.USER_ID <> :USERID )   ");
        //        sb.Append("            AND T.ACTION_CD IN ( SELECT CODE                       ");
        //        sb.Append("                                   FROM APPROVAL_CODE_MST_PP       ");
        //        sb.Append("                                  WHERE KIND = 'APPROVAL_ACTION'   ");
        //        sb.Append("                                    AND CODE_DESC1 = 'Y' )) F,     ");
        //        sb.Append("        APPROVAL_USERS_MST_PP G                                    ");
        //        sb.Append("  WHERE E.RAWID = F.RAWID                                          ");
        //        sb.Append("    AND E.APPROVAL_BY = G.APPROVAL_USER                            ");
        //        sb.Append("    AND E.APPROVAL_RAWID = :RAWID                                  ");

        //        whereField.Add("USERID", sRawID);
        //        whereField.Add("RAWID", sCurUserid);

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet SaveCommitReject(object param)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        base.BeginTrans();

        //        StringBuilder sb = new StringBuilder(1024);

        //        string MODULETYPE = appcom.GetValue(param, "MODULETYPE");
        //        string MODULENAME = appcom.GetValue(param, "MODULENAME");
        //        string RAWID = appcom.GetValue(param, "RAWID");
        //        string APPROVAL_RAWID = appcom.GetValue(param, "APPROVAL_RAWID");
        //        string TYPE = appcom.GetValue(param, "TYPE");
        //        string BEFORE_APPROVER = appcom.GetValue(param, "BEFORE_APPROVER");
        //        string BEFORE_APPROVER_ORD = appcom.GetValue(param, "BEFORE_APPROVER_ORD");
        //        string BEFORE_APPROVER_RAWID = appcom.GetValue(param, "BEFORE_APPROVER_RAWID");
        //        string CURR_APPROVER = appcom.GetValue(param, "CURR_APPROVER");
        //        string CURR_APPROVER_ORD = appcom.GetValue(param, "CURR_APPROVER_ORD");
        //        string CURR_APPROVER_RAWID = appcom.GetValue(param, "CURR_APPROVER_RAWID");
        //        string NEXT_APPROVER = appcom.GetValue(param, "NEXT_APPROVER");
        //        string NEXT_APPROVER_ORD = appcom.GetValue(param, "NEXT_APPROVER_ORD");
        //        string BEFORE_STATE_CD = appcom.GetValue(param, "BEFORE_STATE_CD");
        //        string CURR_STATE_CD = appcom.GetValue(param, "CURR_STATE_CD");
        //        string LAST_APAPROVER = appcom.GetValue(param, "LAST_APAPROVER");
        //        string REPORTER_ORD = appcom.GetValue(param, "REPORTER_ORD");
        //        string ACTION_CD = appcom.GetValue(param, "ACTION_CD");
        //        string COMMENT = appcom.GetValue(param, "COMMENT");
        //        string LAST_UPDATE_BY = appcom.GetValue(param, "LAST_UPDATE_BY");
        //        string OUT_APPROVER = appcom.GetValue(param, "OUT_APPROVER");
        //        string OUT_APPROVER_RAWID = appcom.GetValue(param, "OUT_APPROVER_RAWID");

        //        string realApprover = "";
        //        if (OUT_APPROVER.Length > 0) realApprover = OUT_APPROVER_RAWID;
        //        else realApprover = CURR_APPROVER_RAWID; 

        //        whereField.Clear();

        //        sb.Append(" UPDATE APPROVAL_MST_PP                              ");
        //        sb.Append("    SET CURRENT_STATE_CD = :CURR_STATE_CD,           ");
        //        sb.Append("        CURRENT_APPROVAL_BY = :NEXT_APPROVER,        ");
        //        sb.Append("        CURRENT_APPROVAL_ORD = :CURR_APPROVER_ORD,   ");
        //        sb.Append("        BEFORE_APPROVAL_BY = :BEFORE_APPROVER_RAWID, ");
        //        sb.Append("        BEFORE_APPROVAL_ORD = :BEFORE_APP_ORD,       ");
        //        sb.Append("        LAST_UPDATE_DT = SYSDATE,                    ");
        //        sb.Append("        LAST_UPDATE_BY = :LAST_UPDATE_BY             ");
        //        sb.Append("  WHERE RAWID=:APPROVAL_RAWID                        ");

        //        whereField.Add("CURR_STATE_CD", CURR_STATE_CD);
        //        whereField.Add("NEXT_APPROVER", NEXT_APPROVER);
        //        whereField.Add("CURR_APPROVER_ORD", NEXT_APPROVER_ORD);
        //        whereField.Add("BEFORE_APPROVER_RAWID", BEFORE_APPROVER_RAWID);
        //        whereField.Add("BEFORE_APP_ORD", BEFORE_APPROVER_ORD);
        //        whereField.Add("APPROVAL_RAWID", APPROVAL_RAWID);

        //        if (OUT_APPROVER.Length > 0)
        //            whereField.Add("LAST_UPDATE_BY", OUT_APPROVER_RAWID);
        //        else
        //            whereField.Add("LAST_UPDATE_BY", CURR_APPROVER_RAWID);

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }
        //        else
        //        {
        //            sb.Remove(0, sb.Length);
        //            whereField.Clear();

        //            sb.Append(" INSERT INTO APPROVAL_HST_PP										    ");
        //            sb.Append("             (RAWID,                                                 ");
        //            sb.Append("              APPROVAL_RAWID, BEFORE_STATE_CD, AFTER_STATE_CD,       ");
        //            sb.Append("              ACTION_CD,  COMMENTS  ,APPROVAL_BY,                    ");
        //            sb.Append("              CREATE_DT, CREATE_BY                                   ");
        //            sb.Append("             )                                                       ");
        //            sb.Append("      VALUES (SEQ_APPROVAL_HST_PP.NEXTVAL,                           ");
        //            sb.Append("              :APPROVAL_RAWID, :BEFORE_STATE_CD,:AFTER_STATE_CD,            ");
        //            sb.Append("              :ACTION_CD, :COMMENTS , :APPROVAL_BY,           ");
        //            sb.Append("              SYSDATE, :CREATE_BY                                    ");
        //            sb.Append("             )                                                       ");

        //            whereField.Add("APPROVAL_RAWID", APPROVAL_RAWID);
        //            whereField.Add("BEFORE_STATE_CD", BEFORE_STATE_CD);
        //            whereField.Add("AFTER_STATE_CD", CURR_STATE_CD);
        //            whereField.Add("ACTION_CD", ACTION_CD);
        //            whereField.Add("COMMENTS", COMMENT);
        //            whereField.Add("APPROVAL_BY", CURR_APPROVER_RAWID);

        //            if (OUT_APPROVER.Length > 0)
        //                whereField.Add("CREATE_BY", OUT_APPROVER_RAWID);
        //            else
        //                whereField.Add("CREATE_BY", CURR_APPROVER_RAWID);

        //            ds = base.Query(sb.ToString(), whereField);

        //            if (base.ErrorMessage.Length > 0)
        //            {
        //                DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //                return ds;
        //            }
        //            else
        //            {
        //                sb.Remove(0, sb.Length);
        //                whereField.Clear();

        //                if (TYPE == "COMMIT")
        //                {
        //                    sb.Append(" INSERT INTO APPROVAL_STATE_HST_PP       ");
        //                    sb.Append("  ( RAWID, APPROVAL_RAWID, APPROVAL_BY,  ");
        //                    sb.Append("    APPROVAL_ORD, ORG_APPROVAL_BY,       ");
        //                    sb.Append("    REPORTER_ORD, CREATE_BY,             ");
        //                    sb.Append("    CREATE_DT )                          ");
        //                    sb.Append(" VALUES                                  ");
        //                    sb.Append("  (SEQ_APPROVAL_STATE_HST_PP.NEXTVAL,    ");
        //                    sb.Append("   :APPROVAL_RAWID, :APPROVAL_BY,                    ");
        //                    sb.Append("   :APPROVAL_ORD, :ORG_APPROVAL_BY,   ");
        //                    sb.Append("   :REPORTER_ORD, :CREATE_BY,            ");
        //                    sb.Append("   SYSDATE )                             ");

        //                    whereField.Add("APPROVAL_RAWID", APPROVAL_RAWID);
        //                    whereField.Add("APPROVAL_BY", realApprover);
        //                    whereField.Add("APPROVAL_ORD", CURR_APPROVER_ORD);
        //                    whereField.Add("ORG_APPROVAL_BY", CURR_APPROVER_RAWID);
        //                    whereField.Add("REPORTER_ORD", REPORTER_ORD);
        //                    whereField.Add("CREATE_BY", realApprover);

        //                }
        //                else if (TYPE == "REVIEW")
        //                {
        //                    sb.Append(" DELETE APPROVAL_STATE_HST_PP ");
        //                    sb.Append("  WHERE APPROVAL_RAWID = :RAWID ");
        //                    sb.Append("    AND APPROVAL_ORD = :BEFORE_APPROVER_ORD ");
        //                    sb.Append("    AND ORG_APPROVAL_BY = :BEFORE_APPROVER_RAWID ");

        //                    whereField.Add("RAWID", APPROVAL_RAWID);
        //                    whereField.Add("BEFORE_APPROVER_ORD", BEFORE_APPROVER_ORD);
        //                    whereField.Add("BEFORE_APPROVER_RAWID", BEFORE_APPROVER_RAWID);

        //                }
        //                else if (TYPE == "REJECT")
        //                {
        //                    sb.Append(" DELETE APPROVAL_STATE_HST_PP ");
        //                    sb.Append("  WHERE APPROVAL_RAWID = :RAWID ");

        //                    whereField.Add("RAWID", APPROVAL_RAWID);
        //                }

        //                ds = base.Query(sb.ToString(), whereField);

        //                if (base.ErrorMessage.Length > 0)
        //                {
        //                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //                    return ds;
        //                }
        //            }

        //        }

        //        base.Commit();

        //    }
        //    catch (Exception ex)
        //    {
        //        DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //        base.RollBack();
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        public DataSet Get_MaintSheetFilled_YN(string sRawID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            string isFilled = string.Empty;

            try
            {
                StringBuilder sb = new StringBuilder(1024);

                whereField.Clear();

                sb.Append("SELECT ISFILLED	");
                sb.Append("  FROM WORKORDER_MST_PMM  ");
                sb.Append(" WHERE RAWID = :RAWID ");

                whereField.Add("RAWID", sRawID);

                ds = base.Query(sb.ToString(), whereField);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
                throw ex;
            }
            finally
            {
                base.Close();
            }

            return ds;
        }

        public DataSet GetSOPSheetAuto()
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            string isFilled = string.Empty;

            try
            {
                StringBuilder sb = new StringBuilder(1024);

                whereField.Clear();

                //sb.Append("SELECT ISFILLED	");
                //sb.Append("  FROM WORKORDER_MST_PMM  ");
                //sb.Append(" WHERE RAWID = :RAWID ");

                //whereField.Add("RAWID", sRawID);

                //ds = base.Query(sb.ToString(), whereField);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
                throw ex;
            }
            finally
            {
                base.Close();
            }

            return ds;
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetOutApprover(string sRawID)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        whereField.Clear();

        //        sb.Append("SELECT TO_CHAR(A.RAWID) RAWID,					  ");
        //        sb.Append("       A.APPROVAL_RAWID,                           ");
        //        sb.Append("       A.APPROVAL_USER,                            ");
        //        sb.Append("       U.USER_NAME APPROVER_NAME,                  ");
        //        sb.Append("       A.APPROVAL_ORD,                             ");
        //        sb.Append("       A.DRAFT_ORD,                                ");
        //        sb.Append("       A.DRAFT_BY,                                 ");
        //        sb.Append("       UT.USER_ID OUT_APPROVER,                    ");
        //        sb.Append("       UT.USER_NAME OUT_APPROVER_NAME,             ");
        //        sb.Append("       UT.RAWID OUT_APPROVER_RAWID                 ");
        //        sb.Append("  FROM APPROVAL_MST_PP AP,                         ");
        //        sb.Append("       APPROVAL_USERS_MST_PP A,                    ");
        //        sb.Append("       USER_MST_PP U,                              ");
        //        sb.Append("       USER_APPROVAL_MST_PP AM,                    ");
        //        sb.Append("       USER_MST_PP UT,                             ");
        //        sb.Append("       USER_MST_PMM OS,                            ");
        //        sb.Append("       APPROVAL_CODE_MST_PP CM                     ");
        //        sb.Append(" WHERE A.APPROVAL_USER = U.RAWID                   ");
        //        sb.Append("   AND AP.RAWID = :APPROVAL_RAWID                  ");
        //        sb.Append("   AND A.APPROVAL_RAWID = AP.RAWID                 ");
        //        sb.Append("   AND AP.CURRENT_APPROVAL_ORD <= A.APPROVAL_ORD   ");
        //        sb.Append("   AND AM.USER_RAWID = A.APPROVAL_USER             ");
        //        sb.Append("   AND CM.KIND = 'OUT_APPROVER'                    ");
        //        sb.Append("   AND CM.CODE = AM.APPROVAL_CD                    ");
        //        sb.Append("   AND AM.USER_RAWID = OS.USER_RAWID(+)            ");
        //        sb.Append("   AND OS.ISOUTSTATE = 1                           ");
        //        sb.Append("   AND INSTR(','||AM.CODE_VAL||',',','||UT.RAWID||',') > 0 ");
        //        sb.Append(" ORDER BY TO_NUMBER(A.APPROVAL_ORD) ASC            ");

        //        whereField.Add("APPROVAL_RAWID", sRawID);

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist APPROVAL_CODE_MST_PP
        */
        //public DataSet GetApprovalLine(string sModuleType)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        sb.Append(" SELECT CODE, NAME, CODE_DESC1 ");
        //        sb.Append("   FROM APPROVAL_CODE_MST_PP ");
        //        sb.Append("  WHERE KIND = :MODULETYPE ");
        //        sb.Append("  ORDER BY ORD ");

        //        whereField.Clear();
        //        whereField.Add("MODULETYPE", sModuleType);

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        public DataSet GetInformnoteMasterData(string sRawID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder(1024);

                sb.Append(" SELECT B.MODULE_NAME,																");
                sb.Append("        A.UNIT,                                      ");
                sb.Append("        A.TROUBLE_NAME,                              ");
                sb.Append("        TO_CHAR(A.DOWN_DT,'YYYY-MM-DD HH24:MI:SS') DOWN_DT,  ");
                sb.Append("        TO_CHAR(A.EQUP_DT,'YYYY-MM-DD HH24:MI:SS') EQUP_DT,  ");
                sb.Append("        TO_CHAR(A.UP_DT, 'YYYY-MM-DD HH24:MI:SS') UP_DT   ");
                sb.Append("   FROM INFORMNOTE_MST_PMM A,                        ");
                sb.Append("        EQP_MST_PP B                                 ");
                sb.Append("  WHERE A.EQP_RAWID = B.RAWID                        ");
                sb.Append("    AND A.RAWID = :RAWID ");
                sb.Append("    AND B.DISPLAY_YN = 'Y' ");

                whereField.Clear();
                whereField.Add("RAWID", sRawID);

                ds = base.Query(sb.ToString(), whereField);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
                throw ex;
            }
            finally
            {
                base.Close();
            }

            return ds;
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_CODE_MST_PP
         */
        //public DataSet GetDefaultApprover(string sUserRawID, string sModuleType)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        whereField.Clear();

        //        sb.Append(" SELECT A.RAWID,   			    ");
        //        sb.Append("        A.CODE_VAL USER_RAWID,   ");
        //        sb.Append("        A.APPROVAL_CD USER_GRP,  ");
        //        sb.Append("        B.USER_NAME,             ");
        //        sb.Append("        C.NAME GROUP_NAME,       ");
        //        sb.Append("        B.USER_ID                ");
        //        sb.Append("   FROM USER_APPROVAL_MST_PP A,  ");
        //        sb.Append("        USER_MST_PP B,           ");
        //        sb.Append("        APPROVAL_CODE_MST_PP C   ");
        //        sb.Append("  WHERE A.USER_RAWID = B.RAWID   ");
        //        sb.Append("    AND A.USER_RAWID = :USERRAWID ");
        //        sb.Append("    AND C.KIND = :MODULETYPE      ");
        //        sb.Append("    AND A.APPROVAL_CD = C.CODE   ");

        //        whereField.Add("USERRAWID", sUserRawID);
        //        whereField.Add("MODULETYPE", sModuleType);

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet SaveApprovalRegist(object param, DataSet ds, string userid)
        //{

        //    DataSet dsReturn = new DataSet();

        //    StringBuilder sbReturn = new StringBuilder(1024);

        //    try
        //    {
        //        LinkedList fieldData = new LinkedList();
        //        StringBuilder sb = new StringBuilder(1024);

        //        string APPROVAL_RAWID = appcom.GetValue(param, "APPROVAL_RAWID");
        //        string MODULE_TYPE = appcom.GetValue(param, "MODULE_TYPE");
        //        string MODULE_RAWID = appcom.GetValue(param, "MODULE_RAWID");
        //        string CURR_STATE_CD = appcom.GetValue(param, "CURR_STATE_CD");
        //        string CURR_APPROVER = appcom.GetValue(param, "CURR_APPROVER");
        //        string CURR_APPROVER_ORD = appcom.GetValue(param, "CURR_APPROVER_ORD");
        //        string APPROVAL_TITLE = appcom.GetValue(param, "APPROVAL_TITLE");
        //        string APPROVAL_CONTENTS = appcom.GetValue(param, "APPROVAL_CONTETNS");
        //        string LAST_APPROVER = appcom.GetValue(param, "LAST_APPROVER");

        //        string REPORTER = appcom.GetValue(param, "REPORTER");
        //        string REPORTER_ORD = appcom.GetValue(param, "REPORTER_ORD");

        //        string BEFORE_STATE_CD = appcom.GetValue(param, "BEFORE_STATE_CD");
        //        string ACTION_CD = appcom.GetValue(param, "ACTION_NAME");
        //        string COMMENT = appcom.GetValue(param, "COMMENT");
        //        string EMAIL = appcom.GetValue(param, "EMAIL");
        //        string SMS = appcom.GetValue(param, "SMS");

        //        bool isNew = false;

        //        if (APPROVAL_RAWID.Length == 0)
        //        {
        //            //check same approval

        //            fieldData.Clear();
        //            sb.Remove(0, sb.Length);

        //            sb.Append(" SELECT RAWID FROM APPROVAL_MST_PP ");
        //            sb.Append("  WHERE MODULE_CD = :MODULE_CD ");
        //            sb.Append("    AND MODULE_RAWID = :MODULE_RAWID ");

        //            fieldData.Add("MODULE_CD", MODULE_TYPE);
        //            fieldData.Add("MODULE_RAWID", MODULE_RAWID);

        //            DataSet dsExistApproval = base.Query(sb.ToString(), fieldData);

        //            if (base.ErrorMessage.Length > 0)
        //            {
        //                DSUtil.SetResult(dsExistApproval, 0, "", base.ErrorMessage);
        //            }
        //            else
        //            {
        //                if (dsExistApproval.Tables.Count > 0 && dsExistApproval.Tables[0].Rows.Count > 0)
        //                    APPROVAL_RAWID = dsExistApproval.Tables[0].Rows[0]["RAWID"].ToString();
        //            }
        //        }

        //        //then approval regist create
        //        if (APPROVAL_RAWID.Length == 0)
        //        {
        //            //1. approval_id 
        //            fieldData.Clear();
        //            sb.Remove(0, sb.Length);

        //            isNew = true;

        //            string table = DBType.ToUpper() == "GAUSS" ? "SYS_DUMMY" : "DUAL";
        //            sb.Append(" SELECT SEQ_APPROVAL_MST_PP.NEXTVAL AS APPROVAL_RAWID FROM " + table + " ");

        //            DataSet dsNextRawid = base.Query(sb.ToString(), fieldData);
        //            if (base.ErrorMessage.Length > 0)
        //            {
        //                DSUtil.SetResult(dsNextRawid, 0, "", base.ErrorMessage);
        //            }
        //            else
        //            {
        //                if (dsNextRawid.Tables.Count > 0 && dsNextRawid.Tables[0].Rows.Count > 0)
        //                {
        //                    APPROVAL_RAWID = dsNextRawid.Tables[0].Rows[0]["APPROVAL_RAWID"].ToString();
        //                }
        //            }
        //        }

        //        if (APPROVAL_RAWID.Length > 0)
        //        {
        //            base.BeginTrans();

        //            if (isNew == true)
        //            {
        //                //2. save approval info
        //                fieldData.Clear();
        //                sb.Remove(0, sb.Length);

        //                sb.Append("INSERT INTO APPROVAL_MST_PP ( ");
        //                sb.Append("            RAWID, MODULE_CD, MODULE_RAWID, ");
        //                sb.Append("            CURRENT_STATE_CD, CURRENT_APPROVAL_BY, CURRENT_APPROVAL_ORD, ");
        //                sb.Append("            DRAFT_BY, DRAFT_ORD, APPSUBJECT, ");
        //                sb.Append("            APPROVALINFO, LAST_APPROVAL_BY, ");
        //                sb.Append("            DRAFT_DT, CREATE_DT, CREATE_BY, ISMAILING, ISSMS )");
        //                sb.Append("VALUES ( ");
        //                sb.Append("            :APPROVAL_RAWID, :MODULE_TYPE, :MODULE_RAWID, ");
        //                sb.Append("            :CURR_STATE_CD, :CURR_APPROVER1, :CURR_APPROVER_ORD,");
        //                sb.Append("            :REPORTER1,   :REPORTER_ORD,  :APPROVAL_TITLE, ");
        //                sb.Append("            :APPROVAL_CONTENTS, :LAST_APPROVER, ");
        //                sb.Append("            SYSDATE, SYSDATE, :CREATE_BY, :ISMAILING, :ISSMS ) ");

        //                fieldData.Add("APPROVAL_RAWID", APPROVAL_RAWID);
        //                fieldData.Add("MODULE_TYPE", MODULE_TYPE);
        //                fieldData.Add("MODULE_RAWID", MODULE_RAWID);
        //                fieldData.Add("CURR_STATE_CD", CURR_STATE_CD);
        //                fieldData.Add("CURR_APPROVER1", CURR_APPROVER);
        //                fieldData.Add("CURR_APPROVER_ORD", CURR_APPROVER_ORD);
        //                fieldData.Add("REPORTER1", REPORTER);
        //                fieldData.Add("REPORTER_ORD", REPORTER_ORD);
        //                fieldData.Add("APPROVAL_TITLE", APPROVAL_TITLE);
        //                fieldData.Add("APPROVAL_CONTENTS", APPROVAL_CONTENTS);
        //                fieldData.Add("LAST_APPROVER", LAST_APPROVER);
        //                fieldData.Add("CREATE_BY", REPORTER);
        //                fieldData.Add("ISMAILING", EMAIL);
        //                fieldData.Add("ISSMS", SMS);

        //            }
        //            else
        //            {
        //                fieldData.Clear();
        //                sb.Remove(0, sb.Length);

        //                sb.Append("UPDATE APPROVAL_MST_PP SET    ");
        //                sb.Append("       CURR_STATE_CD      =:CURR_STATE_CD, ");
        //                sb.Append("       CURR_APPROVER      =:CURR_APPROVER1, ");
        //                sb.Append("       CURR_APPROVER_ORD  =:CURR_APPROVER_ORD, ");
        //                sb.Append("       REPORTER           =:REPORTER, ");
        //                sb.Append("       APPROVAL_TITLE     =:APPROVAL_TITLE, ");
        //                sb.Append("       APPROVAL_CONTENTS  =:APPROVAL_CONTENTS, ");
        //                sb.Append("       REPORT_DTTS        = SYSDATE, ");
        //                sb.Append("       LAST_APPROVER      =:LAST_APPROVER, ");
        //                sb.Append("       LAST_UPDATE_DT     = SYSDATE, ");
        //                sb.Append("       LAST_UPDATE_BY     =:LAST_UPDATE_BY, ");
        //                sb.Append("       ISMAILING          =:ISMAILING, ");
        //                sb.Append("       ISSMS              =:ISSMS ");
        //                sb.Append(" WHERE RAWID=:APPROVAL_RAWID");

        //                fieldData.Add("CURR_STATE_CD", CURR_STATE_CD);
        //                fieldData.Add("CURR_APPROVER1", CURR_APPROVER);
        //                fieldData.Add("CURR_APPROVER_ORD", CURR_APPROVER_ORD);
        //                fieldData.Add("REPORTER", REPORTER);
        //                fieldData.Add("APPROVAL_TITLE", APPROVAL_TITLE);
        //                fieldData.Add("APPROVAL_CONTENTS", APPROVAL_CONTENTS);
        //                fieldData.Add("LAST_APPROVER", LAST_APPROVER);
        //                fieldData.Add("LAST_UPDATE_BY", REPORTER);
        //                fieldData.Add("APPROVAL_RAWID", APPROVAL_RAWID);
        //                fieldData.Add("ISMAILING", EMAIL);
        //                fieldData.Add("ISSMS", SMS);

        //            }

        //            dsReturn = base.Query(sb.ToString(), fieldData);

        //            if (base.ErrorMessage.Length > 0)
        //            {
        //                DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
        //                base.RollBack();
        //            }
        //            else
        //            {
        //                bool isError = false;

        //                //3. save approver

        //                fieldData.Clear();
        //                sb.Remove(0, sb.Length);
        //                fieldData.Add("APPROVAL_RAWID", APPROVAL_RAWID);

        //                sb.Append(" SELECT APPROVAL_USER FROM APPROVAL_USERS_MST_PP WHERE APPROVAL_RAWID=:APPROVAL_RAWID ");

        //                DataSet DSApprover = base.Query(sb.ToString(), fieldData);

        //                if (base.ErrorMessage.Length > 0)
        //                {
        //                    DSUtil.SetResult(DSApprover, 0, "", base.ErrorMessage);
        //                    base.RollBack();
        //                    isError = true;
        //                }
        //                else
        //                {
        //                    string old_approver_list = "";

        //                    do
        //                    {
        //                        old_approver_list += "," + base.GetField("APPROVAL_USER");
        //                    } while (base.Read());

        //                    if (old_approver_list != ",") old_approver_list += ",";

        //                    if (ds.Tables[0].Rows.Count > 0)
        //                    {
        //                        foreach (DataRow dr in ds.Tables[0].Rows)
        //                        {
        //                            fieldData.Clear();
        //                            sb.Remove(0, sb.Length);

        //                            string APPROVER = dr["APPROVER"].ToString();
        //                            string APPROVER_ORD = dr["APPROVER_ORD"].ToString();
        //                            string USER_GRP = dr["USER_GRP"].ToString();

        //                            sb.Remove(0, sb.Length);
        //                            fieldData.Clear();

        //                            if (old_approver_list.IndexOf(APPROVER) > -1)
        //                            {
        //                                old_approver_list = old_approver_list.Replace("," + APPROVER + ",", ",");

        //                                sb.Append("UPDATE APPROVAL_USERS_MST_PP SET");
        //                                sb.Append("       APPROVAL_ORD  =:APPROVER_ORD, ");
        //                                sb.Append("       DRAFT_BY      =:REPORTER1, ");
        //                                sb.Append("       DRAFT_ORD     =:REPORTER_ORD, ");
        //                                sb.Append("       APPROVAL_GRP  =:USER_GRP ");
        //                                sb.Append(" WHERE APPROVAL_USER = :APPROVER1 ");
        //                                sb.Append("   AND APPROVAL_RAWID = :APPROVAL_RAWID");

        //                                fieldData.Add("APPROVER_ORD", APPROVER_ORD);
        //                                fieldData.Add("REPORTER1", REPORTER);
        //                                fieldData.Add("REPORTER_ORD", REPORTER_ORD);
        //                                fieldData.Add("USER_GRP", USER_GRP);
        //                                fieldData.Add("LAST_UPDATE_BY", REPORTER);
        //                                fieldData.Add("APPROVER1", APPROVER);
        //                                fieldData.Add("APPROVAL_RAWID", APPROVAL_RAWID);
        //                            }
        //                            else
        //                            {
        //                                sb.Append("INSERT INTO APPROVAL_USERS_MST_PP ");
        //                                sb.Append("           (RAWID, APPROVAL_RAWID, APPROVAL_USER, ");
        //                                sb.Append("           APPROVAL_ORD, DRAFT_BY, DRAFT_ORD , ");
        //                                sb.Append("           APPROVAL_GRP, CREATE_BY,  CREATE_DT) ");
        //                                sb.Append(" VALUES ");
        //                                sb.Append("           ( SEQ_APPROVAL_USERS_MST_PP.NEXTVAL, ");
        //                                sb.Append("           :APPROVAL_RAWID, :APPROVER1, :APPROVER_ORD,");
        //                                sb.Append("           :REPORTER1, :REPORTER_ORD, ");
        //                                sb.Append("           :USER_GRP,:CREATE_BY, SYSDATE ) ");

        //                                fieldData.Add("APPROVAL_RAWID", APPROVAL_RAWID);
        //                                fieldData.Add("APPROVER1", APPROVER);
        //                                fieldData.Add("APPROVER_ORD", APPROVER_ORD);
        //                                fieldData.Add("REPORTER1", REPORTER);
        //                                fieldData.Add("REPORTER_ORD", REPORTER_ORD);
        //                                fieldData.Add("USER_GRP", USER_GRP);
        //                                fieldData.Add("CREATE_BY", REPORTER);
        //                            }

        //                            dsReturn = base.Query(sb.ToString(), fieldData);

        //                            if (base.ErrorMessage.Length > 0)
        //                            {
        //                                DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
        //                                isError = true;
        //                                base.RollBack();
        //                                break;
        //                            }
        //                        }
        //                    }

        //                    if (old_approver_list != ",")
        //                    {
        //                        fieldData.Clear();
        //                        sb.Remove(0, sb.Length);
        //                        fieldData.Add("APPROVAL_RAWID", APPROVAL_RAWID);
        //                        fieldData.Add(" DEL_APPROVER", old_approver_list);

        //                        sb.Append(" DELETE FROM APPROVAL_USERS_MST_PP ");
        //                        sb.Append("  WHERE APPROVAL_RAWID=:APPROVAL_RAWID ");
        //                        sb.Append("    AND INSTR(:DEL_APPROVER, ','||APPROVER||',' ) > 0  ");

        //                        DataSet delDSApprover = base.Query(sb.ToString(), fieldData);

        //                        if (base.ErrorMessage.Length > 0)
        //                        {
        //                            DSUtil.SetResult(delDSApprover, 0, "", base.ErrorMessage);
        //                            base.RollBack();
        //                            isError = true;
        //                        }
        //                    }
        //                }

        //                if (isError == false)
        //                {
        //                    //4. approval history
        //                    fieldData.Clear();
        //                    sb.Remove(0, sb.Length);

        //                    sb.Append(" INSERT INTO APPROVAL_HST_PP ");
        //                    sb.Append("       (RAWID, ");
        //                    sb.Append("        APPROVAL_RAWID, BEFORE_STATE_CD, AFTER_STATE_CD , ");
        //                    sb.Append("        ACTION_CD,  COMMENTS , ");
        //                    sb.Append("        CREATE_DT, CREATE_BY ");
        //                    sb.Append("        ) ");
        //                    sb.Append(" VALUES (SEQ_APPROVAL_HST_PP.NEXTVAL, ");
        //                    sb.Append("         :APPROVAL_RAWID, :BEFORE_STATE_CD,:AFTER_STATE_CD,  ");
        //                    sb.Append("         :ACTION_CD, :APROVAL_COMMENT ,  ");
        //                    sb.Append("         SYSDATE, :CREATE_BY ");
        //                    sb.Append("         ) ");

        //                    fieldData.Add("APPROVAL_RAWID", APPROVAL_RAWID);
        //                    fieldData.Add("BEFORE_STATE_CD", BEFORE_STATE_CD);
        //                    fieldData.Add("AFTER_STATE_CD", CURR_STATE_CD);
        //                    fieldData.Add("ACTION_CD", ACTION_CD);
        //                    fieldData.Add("APROVAL_COMMENT", COMMENT);
        //                    fieldData.Add("CREATE_BY", REPORTER);

        //                    dsReturn = base.Query(sb.ToString(), fieldData);
        //                    if (base.ErrorMessage.Length > 0)
        //                    {
        //                        DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
        //                        base.RollBack();
        //                    }
        //                }
        //            }
        //        }
        //        base.Commit();
        //    }
        //    catch(Exception ex)
        //    {
        //        DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
        //        base.RollBack();
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return dsReturn;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist USER_APPROVAL_MST_PP
         */
        // For SMS & PAGER
        //public DataSet GetBackUpMember(string sUserRawID, string sISSRCUSEROUTSTATE, string sISBACKUPOUTSTATE, string sISONLYOWNERISOUT, string sISINCLUEDSDPT)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet dsReturn = new DataSet();

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        whereField.Clear();

        //        sb.Append(" SELECT LINE, RAWID, USER_ID ");
        //        sb.Append("   FROM ( ");
        //        sb.Append("         SELECT B.LINE LINE, B.RAWID RAWID, B.USER_ID USER_ID");
        //        sb.Append("           FROM USER_MST_PP B, ");
        //        sb.Append("                USER_APPROVAL_MST_PP A ");
        //        sb.Append("          WHERE INSTR(A.CODE_VAL, B.RAWID) > 0 ");
        //        sb.Append("            AND A.APPROVAL_CD = 'OP' ");

        //        if (sISONLYOWNERISOUT == "Y")
        //        {
        //            //USER가 OUT 상태일때에만 부재중 BACKUP자에게 SMS를 보낼때.

        //            sb.Append("        AND A.USER_RAWID = ( SELECT USER_RAWID     ");
        //            sb.Append("                               FROM USER_MST_PMM ");
        //            sb.Append("                              WHERE USER_RAWID = :USERRAWID     ");
        //            sb.Append("                                AND ISOUTSTATE='Y' )");
        //        }
        //        else
        //            sb.Append("        AND A.USER_RAWID =:USERRAWID ");

        //        if (sISSRCUSEROUTSTATE == "Y")
        //        {
        //            sb.Append("        AND B.RAWID NOT IN ");
        //            sb.Append("                       ( SELECT USER_RAWID ");
        //            sb.Append("                           FROM USER_MST_PMM ");
        //            sb.Append("                          WHERE ISOUTSTATE='Y' ");
        //            sb.Append("                       ) ");
        //        }

        //        sb.Append("         UNION ALL ");
        //        sb.Append("         SELECT A.LINE , A.RAWID, A.USER_ID ");
        //        sb.Append("           FROM USER_MST_PP A, ");
        //        sb.Append("                USER_MST_PMM B ");
        //        sb.Append("          WHERE A.RAWID = B.USER_RAWID(+) ");
        //        sb.Append("            AND A.RAWID = :USERRAWID ");

        //        if (sISSRCUSEROUTSTATE == "Y")
        //        {
        //            sb.Append("        AND (B.ISOUTSTATE ='N' ");
        //            sb.Append("         OR B.ISOUTSTATE IS NULL) ");
        //        }

        //        if (sISINCLUEDSDPT == "Y")
        //        {
        //            sb.Append("     UNION ALL ");
        //            sb.Append("     SELECT W.LINE, W.RAWID, W.USER_ID ");
        //            sb.Append("       FROM USER_MST_PP W, SDWT_LINK_USER_MST_PP T ");
        //            sb.Append("      WHERE W.RAWID = T.USER_RAWID ");
        //            sb.Append("        AND T.SDWT_RAWID = (SELECT C.RAWID ");
        //            sb.Append("                              FROM USER_MST_PP A, SDWT_LINK_USER_MST_PP B, SDWT_MST_PP C ");
        //            sb.Append("                             WHERE A.RAWID = B.USER_RAWID ");
        //            sb.Append("                               AND B.SDWT_RAWID = C.RAWID ");
        //            sb.Append("                               AND AND A.RAWID = :USERRAWID   ");
        //            sb.Append("                           ) ");

        //            if (sISSRCUSEROUTSTATE == "Y")
        //            {
        //                sb.Append("    AND W.RAWID NOT IN ");
        //                sb.Append("                       ( SELECT USER_RAWID ");
        //                sb.Append("                           FROM USER_MST_PMM ");
        //                sb.Append("                          WHERE ISOUTSTATE ='Y' ");
        //                sb.Append("                       ) ");
        //            }
        //        }

        //        sb.Append("      ) ");
        //        sb.Append("      GROUP BY LINE,RAWID,USER_ID  ");

        //        whereField.Add("USERRAWID", sUserRawID);

        //        dsReturn = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
        //        }

        //        //DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return dsReturn;
        //}

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist APPROVAL_CODE_MST_PP
        */
        //public DataSet GetModuleName(string sModuleType)
        //{
        //    LinkedList whereField = new LinkedList();
        //    DataSet ds = null;

        //    try
        //    {
        //        StringBuilder sb = new StringBuilder(1024);

        //        sb.Append(" SELECT NAME FROM APPROVAL_CODE_MST_PP ");
        //        sb.Append("  WHERE KIND = 'APPROVAL_MODULE' ");
        //        sb.Append("    AND CODE = :MODULETYPE ");

        //        whereField.Clear();
        //        whereField.Add("MODULETYPE", sModuleType);

        //        ds = base.Query(sb.ToString(), whereField);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", ErrorMessage);
        //            return ds;
        //        }

        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        MSGHandler.DisplayMessage(MSGType.Error, ex.ToString());
        //        throw ex;
        //    }
        //    finally
        //    {
        //        base.Close();
        //    }

        //    return ds;
        //}

        public DataSet CompleteApproval_Maint()
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder(1024);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                base.RollBack();
            }
            finally
            {
                base.Close();
            }

            return ds;
        }

        public DataSet RejectApproval_Proc()
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder(1024);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                base.RollBack();
            }
            finally
            {
                base.Close();
            }

            return ds;
        }

        public DataSet CompleteApproval_Proc()
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder(1024);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                base.RollBack();
            }
            finally
            {
                base.Close();
            }

            return ds;
        }

        public DataSet SavePMDelayApproval()
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {
                StringBuilder sb = new StringBuilder(1024);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                    return ds;
                }

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                base.RollBack();
            }
            finally
            {
                base.Close();
            }

            return ds;
        }

        public DataSet SendPagerSMSMessages(DataSet ds, string message)
        {
            Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            System.Net.IPAddress broadcase = System.Net.IPAddress.Parse("177.179.2.10");
            System.Net.IPEndPoint ep = new System.Net.IPEndPoint(broadcase, 8282);

            DataSet dsReturn = new DataSet();

            try
            {
                s.Connect(ep);

                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        string tmsg = "";

                        string Line = dr["LINE"].ToString();
                        string userid = dr["USER_ID"].ToString();

                        tmsg = Line + ";SMS;" + userid + ";" + message;
                        byte[] sendbuf = Encoding.Default.GetBytes(tmsg);

                        try
                        {
                            s.SendTo(sendbuf, ep);
                        }
                        catch
                        {
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dsReturn, 0, "", ex.Message.ToString());
            }
            finally
            {
                s.Shutdown(SocketShutdown.Send);
                s.Close();
            }

            return dsReturn;
        }





    }
}
