using System;
using System.Text;
using System.Data;
using BISTel.Common.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.Common.Data.Server
{
    public class LogIn :DataBase
    {
        public virtual int GetLastLogin(String UserID)
        {
            LinkedList whereData = new LinkedList();
            whereData.Add("vUSER_ID", UserID);

            StringBuilder sb = new StringBuilder();
            sb.Append(" SELECT FLOOR(SYSDATE - TO_DATE(TO_CHAR(LOGIN_DTTS, 'YYYYMMDDHH24MISS'), 'YYYY:MM:DD HH24miss')) AS LAST_LOGIN ");
            sb.Append("   FROM USER_MST_PP A                                                                                          ");
            sb.Append("        JOIN EES_LOGIN_HST_PP B                                                                                ");
            sb.Append("          ON B.CREATE_BY = A.RAWID                                                                             ");
            sb.Append("  WHERE A.USER_ID = :vUSER_ID                                                                                  ");
            sb.Append(" ORDER BY LAST_LOGIN                                                                                           ");


            int iLastLoginDay = -1;
            DataSet ds = Query(sb.ToString(), whereData);
            if (ErrorMessage.Length <= 0)
            {
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    iLastLoginDay = Int32.Parse(ds.Tables[0].Rows[0]["LAST_LOGIN"].ToString());
                    return iLastLoginDay;
                }
            }
            return iLastLoginDay;
        }

        public virtual DataSet GetUserInfo(String UserID)
        {
            LinkedList whereData = new LinkedList();
            whereData.Add("vUSER_ID", UserID);

            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT A.RAWID                                                         ");
            sbQuery.Append("      , A.USER_NAME                                                     ");
            sbQuery.Append("      , A.USER_ID                                                       ");
            sbQuery.Append("      , A.LOCATION_RAWID                                                ");
            sbQuery.Append("      , A.AREA_RAWID                                                    ");
            sbQuery.Append("      , FLOOR(SYSDATE                                                   ");
            sbQuery.Append("              - TO_DATE(TO_CHAR(A.PASSWORD_CH_DTTS, 'YYYYMMDDHH24MISS') ");
            sbQuery.Append("                        , 'YYYY:MM:DD HH24miss')                        ");
            sbQuery.Append("             ) AS CHANGE_DATE                                           ");
            sbQuery.Append("      , (SELECT AREA                                                    ");
            sbQuery.Append("           FROM AREA_MST_PP                                             ");
            sbQuery.Append("          WHERE RAWID = A.AREA_RAWID)                                   ");
            sbQuery.Append("            AREA                                                        ");
            sbQuery.Append("      , LMP.SITE                                                        ");
            sbQuery.Append("      , LMP.FAB                                                         ");
            sbQuery.Append("      , LMP.LINE                                                        ");
            sbQuery.Append("      , C.RAWID SDWT_RAWID                                              ");
            sbQuery.Append("      , C.SDWT_NAME SDWT                                                ");
            sbQuery.Append("      , A.EMAILADDRESS                                                  ");
            sbQuery.Append("      , A.PHONE_NO                                                      ");
            sbQuery.Append("      , A.LOCKED_YN                                                     ");
            sbQuery.Append("   FROM USER_MST_PP A                                                   ");
            sbQuery.Append("        LEFT OUTER JOIN LOCATION_MST_PP LMP                             ");
            sbQuery.Append("                     ON LMP.RAWID = A.LOCATION_RAWID                    ");
            sbQuery.Append("        LEFT OUTER JOIN SDWT_LINK_USER_MST_PP B                         ");
            sbQuery.Append("                     ON B.USER_RAWID = A.RAWID                          ");
            sbQuery.Append("        LEFT OUTER JOIN SDWT_MST_PP C                                   ");
            sbQuery.Append("                     ON C.RAWID = B.SDWT_RAWID                          ");
            sbQuery.Append("  WHERE A.USER_ID = :vUSER_ID                                           ");

            DataSet ds = new DataSet();
            try
            {
                ds = Query(sbQuery.ToString(), whereData);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", ex.Message);
                return ds;
            }

            return ds;
        }

        public virtual DataSet GetUserInfo(String UserID, String Password)
        {
            LinkedList whereData = new LinkedList();
            whereData.Add("vUSER_ID", UserID);
            whereData.Add("vPASSWORD", Password);

            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT A.RAWID                                                         ");
            sbQuery.Append("      , A.USER_NAME                                                     ");
            sbQuery.Append("      , A.USER_ID                                                       ");
            sbQuery.Append("      , A.LOCATION_RAWID                                                ");
            sbQuery.Append("      , A.AREA_RAWID                                                    ");
            sbQuery.Append("      , FLOOR(SYSDATE                                                   ");
            sbQuery.Append("              - TO_DATE(TO_CHAR(A.PASSWORD_CH_DTTS, 'YYYYMMDDHH24MISS') ");
            sbQuery.Append("                        , 'YYYY:MM:DD HH24miss')                        ");
            sbQuery.Append("             ) AS CHANGE_DATE                                           ");
            sbQuery.Append("      , (SELECT AREA                                                    ");
            sbQuery.Append("           FROM AREA_MST_PP                                             ");
            sbQuery.Append("          WHERE RAWID = A.AREA_RAWID)                                   ");
            sbQuery.Append("            AREA                                                        ");
            sbQuery.Append("      , LMP.SITE                                                        ");
            sbQuery.Append("      , LMP.FAB                                                         ");
            sbQuery.Append("      , LMP.LINE                                                        ");
            sbQuery.Append("      , C.RAWID SDWT_RAWID                                              ");
            sbQuery.Append("      , C.SDWT_NAME SDWT                                                ");
            sbQuery.Append("      , A.EMAILADDRESS                                                  ");
            sbQuery.Append("      , A.PHONE_NO                                                      ");
            sbQuery.Append("      , A.LOCKED_YN                                                     ");
            sbQuery.Append("   FROM USER_MST_PP A                                                   ");
            sbQuery.Append("        LEFT OUTER JOIN LOCATION_MST_PP LMP                             ");
            sbQuery.Append("                     ON LMP.RAWID = A.LOCATION_RAWID                    ");
            sbQuery.Append("        LEFT OUTER JOIN SDWT_LINK_USER_MST_PP B                         ");
            sbQuery.Append("                     ON B.USER_RAWID = A.RAWID                          ");
            sbQuery.Append("        LEFT OUTER JOIN SDWT_MST_PP C                                   ");
            sbQuery.Append("                     ON C.RAWID = B.SDWT_RAWID                          ");
            sbQuery.Append("  WHERE A.USER_ID  = :vUSER_ID                                          ");
            sbQuery.Append("    AND A.PASSWORD = :vPASSWORD                                         ");

            DataSet ds = new DataSet();
            try
            {
                ds = Query(sbQuery.ToString(), whereData);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", ex.Message);
                return ds;
            }

            return ds;
        }

        public virtual int SaveLoginFailCount(String userID)
        {
            LinkedList whereData = new LinkedList();
            whereData.Add("vUSER_ID", userID);

            try
            {
                BeginTrans();
                Update("USER_MST_PP", new LinkedList("PASSWORD_FAIL_COUNT+PASSWORD_FAIL_COUNT+1", ""), "WHERE USER_ID = :vUSER_ID", whereData);
                if (ErrorMessage.Length > 0)
                {
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Save Login Fail Count - Update Error");
                    RollBack();
                    return -1;
                }
                Commit();

                DataSet dsResult = Query("SELECT PASSWORD_FAIL_COUNT FROM USER_MST_PP WHERE USER_ID = :vUSER_ID", whereData);
                if (ErrorMessage.Length > 0)
                {
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Save Login Fail Count - Query Error Count++ Fail");
                    return -1;
                }

                if (dsResult != null && dsResult.Tables.Count > 0 && dsResult.Tables[0].Rows.Count > 0)
                {
                    return int.Parse(dsResult.Tables[0].Rows[0]["PASSWORD_FAIL_COUNT"].ToString());
                }

            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Save Login Fail Count - Error : " + ex);
                return -1;
            }
            return 0;
        }

        public virtual int ClearLoginFailCount(String userID)
        {
            LinkedList whereData = new LinkedList();
            whereData.Add("vUSER_ID", userID);

            try
            {
                BeginTrans();
                Update("USER_MST_PP", new LinkedList("PASSWORD_FAIL_COUNT", "0"), "WHERE USER_ID = :vUSER_ID", whereData);
                if (ErrorMessage.Length > 0)
                {
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Clear Login Fail Count - Update Error");
                    RollBack();
                    return -1;
                }
                Commit();

                DataSet dsResult = Query("SELECT PASSWORD_FAIL_COUNT FROM USER_MST_PP WHERE USER_ID = :vUSER_ID", whereData);
                if (ErrorMessage.Length > 0)
                {
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Clear Login Fail Count - Query Error Count 0 Fail");
                    return -1;
                }

                if (dsResult != null && dsResult.Tables.Count > 0 && dsResult.Tables[0].Rows.Count > 0)
                {
                    return int.Parse(dsResult.Tables[0].Rows[0]["PASSWORD_FAIL_COUNT"].ToString());
                }

            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Clear Login Fail Count - Error : " + ex);
                return -1;
            }
            return 0;
        }

        public virtual bool SaveLock(string UserID)
        {
            LinkedList fieldData = new LinkedList("LOCKED_YN", "Y");
            LinkedList whereData = new LinkedList("vUSER_ID", UserID);

            BeginTrans();
            Update("USER_MST_PP", fieldData, "WHERE USER_ID = :vUSER_ID", whereData);
            if (ErrorMessage.Length > 0)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Save Lock Update Fail");
                RollBack();
                return false;
            }
            Commit();

            return true;
        }
    }
}
