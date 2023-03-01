using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

using BISTel.Common.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.Common.Data.Server.DAO.POSTGRESQL
{
    public class LogInPOSTGRESQL : LogIn
    {
        public override int GetLastLogin(String UserID)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Get Last Login");

            LinkedList whereData = new LinkedList();
            whereData.Add("USER_ID", UserID);

            StringBuilder sb = new StringBuilder();
            sb.Append(" SELECT TO_CHAR((SYSDATE - LOGIN_DTTS), 'DD') LAST_LOGIN  ");
            sb.Append(" FROM USER_MST_PP A, EES_LOGIN_HST_PP B  ");
            sb.Append(" WHERE A.USER_ID=:USER_ID AND A.RAWID = B.CREATE_BY ");
            sb.Append(" ORDER BY LAST_LOGIN ");

            int iLastLoginDay = -1;
            DataSet ds = base.Query(sb.ToString(), whereData);
            if (base.ErrorMessage.Length <= 0)
            {
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    iLastLoginDay = Int32.Parse(ds.Tables[0].Rows[0]["LAST_LOGIN"].ToString());
                    return iLastLoginDay;
                }
            }
            return iLastLoginDay;
        }

        public override DataSet GetUserInfo(String UserID)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Get User Info");

            LinkedList whereData = new LinkedList();
            whereData.Add("USER_ID", UserID);

            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append("SELECT A.RAWID, A.USER_NAME, A.USER_ID, A.LOCATION_RAWID, A.AREA_RAWID,   ");
            sbQuery.Append("       TO_CHAR (( SYSDATE - password_ch_dtts), 'DD') CHANGE_DATE, ");
            sbQuery.Append("       (SELECT AREA FROM AREA_MST_PP ");
            sbQuery.Append("         WHERE RAWID=A.AREA_RAWID) AREA, ");
            sbQuery.Append("       lmp.site, ");
            sbQuery.Append("       lmp.fab, ");
            sbQuery.Append("       lmp.line, ");
            sbQuery.Append("       C.RAWID SDWT_RAWID, C.SDWT_NAME SDWT, A.EMAILADDRESS, ");
            sbQuery.Append("       A.PHONE_NO, ");
            sbQuery.Append("       A.LOCKED_YN ");
            sbQuery.Append("  FROM USER_MST_PP A, ");
            sbQuery.Append("       LOCATION_MST_PP lmp, ");
            sbQuery.Append("       SDWT_LINK_USER_MST_PP B, ");
            sbQuery.Append("       SDWT_MST_PP C ");
            sbQuery.Append(" WHERE A.RAWID = B.USER_RAWID (+) ");
            sbQuery.Append("   AND B.SDWT_RAWID = C.RAWID (+) ");
            sbQuery.Append("   AND a.location_rawid = lmp.rawid(+) ");
            sbQuery.Append("   AND USER_ID = :USER_ID ");

            DataSet ds = new DataSet();
            try
            {
                ds = base.Query(sbQuery.ToString(), whereData);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", ex.Message);
                return ds;
            }

            return ds;
        }

        public override DataSet GetUserInfo(String UserID, String Password)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Get User Info");

            LinkedList whereData = new LinkedList();
            whereData.Add("USER_ID", UserID);
            whereData.Add("PASSWORD", Password);

            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append("SELECT A.RAWID, A.USER_NAME, A.USER_ID, A.LOCATION_RAWID, A.AREA_RAWID,   ");
            sbQuery.Append("       TO_CHAR (( SYSDATE - password_ch_dtts), 'DD') CHANGE_DATE, ");
            sbQuery.Append("       (SELECT AREA FROM AREA_MST_PP ");
            sbQuery.Append("         WHERE RAWID=A.AREA_RAWID) AREA, ");
            sbQuery.Append("       lmp.site, ");
            sbQuery.Append("       lmp.fab, ");
            sbQuery.Append("       lmp.line, ");
            sbQuery.Append("       C.RAWID SDWT_RAWID, C.SDWT_NAME SDWT, A.EMAILADDRESS, ");
            sbQuery.Append("       A.PHONE_NO, ");
            sbQuery.Append("       A.LOCKED_YN ");
            sbQuery.Append("  FROM USER_MST_PP A, ");
            sbQuery.Append("       LOCATION_MST_PP lmp, ");
            sbQuery.Append("       SDWT_LINK_USER_MST_PP B, ");
            sbQuery.Append("       SDWT_MST_PP C ");
            sbQuery.Append(" WHERE A.RAWID = B.USER_RAWID (+) ");
            sbQuery.Append("   AND B.SDWT_RAWID = C.RAWID (+) ");
            sbQuery.Append("   AND a.location_rawid = lmp.rawid(+) ");
            sbQuery.Append("   AND USER_ID = :USER_ID ");
            sbQuery.Append("   AND PASSWORD = :PASSWORD ");

            DataSet ds = new DataSet();
            try
            {
                ds = base.Query(sbQuery.ToString(), whereData);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", ex.Message);
                return ds;
            }

            return ds;
        }

        public override int SaveLoginFailCount(String userID)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Save Login Fail Count");

            LinkedList whereData = new LinkedList();
            whereData.Add("USER_ID", userID);

            try
            {
                LinkedList fieldData = new LinkedList();
                DataSet dsResult = new DataSet();

                fieldData.Add("PASSWORD_FAIL_COUNT+PASSWORD_FAIL_COUNT+1", "");

                base.BeginTrans();
                base.Update("USER_MST_PP", fieldData, "WHERE USER_ID=:USER_ID", whereData);
                if (base.ErrorMessage.Length > 0)
                {
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Save Login Fail Count - Update Error");
                    base.RollBack();
                    return -1;
                }
                base.Commit();

                dsResult = base.Query("SELECT PASSWORD_FAIL_COUNT FROM USER_MST_PP WHERE USER_ID=:USER_ID", whereData);
                if (base.ErrorMessage.Length > 0)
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
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Save Login Fail Count - Error : " + ex.ToString());
                return -1;
            }
            return 0;
        }

        public override int ClearLoginFailCount(String userID)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Clear Login Fail Count");

            LinkedList whereData = new LinkedList();
            whereData.Add("USER_ID", userID);

            try
            {
                LinkedList fieldData = new LinkedList();
                DataSet dsResult = new DataSet();

                fieldData.Add("PASSWORD_FAIL_COUNT", "0");
                base.BeginTrans();
                base.Update("USER_MST_PP", fieldData, "WHERE USER_ID=:USER_ID", whereData);
                if (base.ErrorMessage.Length > 0)
                {
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Clear Login Fail Count - Update Error");
                    base.RollBack();
                    return -1;
                }
                base.Commit();

                dsResult = base.Query("SELECT PASSWORD_FAIL_COUNT FROM USER_MST_PP WHERE USER_ID=:USER_ID", whereData);
                if (base.ErrorMessage.Length > 0)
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
                LogHandler.LogWriteClient(LogHandler.LogType.Trace, "LOADING", "Clear Login Fail Count - Error : " + ex.ToString());
                return -1;
            }
            return 0;
        }

        public override bool SaveLock(string UserID)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Save Lock process...");

            LinkedList fieldData = new LinkedList();
            LinkedList whereData = new LinkedList();

            fieldData.Add("LOCKED_YN", "Y");

            whereData.Add("USER_ID", UserID);

            base.BeginTrans();
            base.Update("USER_MST_PP", fieldData, "WHERE USER_ID=:USER_ID", whereData);
            if (base.ErrorMessage.Length > 0)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Save Lock Update Fail");
                base.RollBack();
                return false;
            }
            base.Commit();

            return true;
        }
    }
}
