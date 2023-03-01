using System;
using System.Data;

using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Data.Server;

namespace BISTel.Common.Business.Server
{
    ///<summary>
    ///</summary>
    public class LogInBiz
    {
        private int _changeDate;
        private int _iFailCount;

        private int _accountExpirationDate = -1;
        private int _passwordExpirationDate = -1;
        private int _lockCount = 10;
        private bool _autoLogin;
        private string _ip = "";
        private string _macAddress = "";

        ///<summary>
        ///</summary>
        ///<param name="UserID"></param>
        ///<param name="Password"></param>
        ///<param name="LoginInfo"></param>
        ///<param name="logicconf"></param>
        ///<returns></returns>
        public DataSet LogOn(String UserID, String Password, byte[] LoginInfo, byte[] logicconf)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Login - start");


            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "Loading Type, BISTel.Common.Data.Server.LogIn"));
            var LI = (LogIn)BizFactory.GetInstance("BISTel.Common.Data.Server.LogIn", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", LI.GetType().FullName));

            ParsingLoginInfo(LoginInfo);

            #region RelexTime
            if (_accountExpirationDate != -1)                         // check relexTime
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Login - GetLastLogin");
                var iLastLogin = LI.GetLastLogin(UserID);
                if (iLastLogin > _accountExpirationDate)
                {
                    var errDS = new DataSet();
                    DSUtil.SetResult(errDS, 0, "GENERAL_NOT_USE_CHECKDAY", (LI.GetLastLogin(UserID)).ToString());   // - relexTimeCheck
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "(Relax Time) Login - SaveLock");
                    LI.SaveLock(UserID);
                    return errDS;
                }
            }
            #endregion
            //To do greenit관련 수정 해야함
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Login - GetUserInfo");

            var ds = _autoLogin ? LI.GetUserInfo(UserID) : LI.GetUserInfo(UserID, Password);
            //DataSet ds = LI.GetUserInfo(UserID, Password);

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Login - UserInfo Validation");   // success and clear FailCount, check (Lock and changePass)

                #region InfoSetAndValidation

                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Login - Clear Login Fail Count");

                _iFailCount = LI.ClearLoginFailCount(UserID);     // Fail Count Set 0
                if (_iFailCount == -1)
                {
                    DSUtil.SetResult(ds, 0, "", "ClearLoginFailCountError"); // FailCount Set Fail..
                    return ds;
                }

                if (ds.Tables[0].Rows[0]["LOCKED_YN"].ToString() == "Y")        // LOCKED Check
                {
                    DSUtil.SetResult(ds, 0, "GENERAL_USERID_LOCKED", "");
                    return ds;
                }

                if (!String.IsNullOrEmpty(Password) || _passwordExpirationDate != -1)    // Password Check X
                {
                    // wsCommon -> SaveLoginOut
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
                    var common = (Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", common.GetType().FullName));
                    var sLoginRawID = common.SaveLoginOut("ALL", ds.Tables[0].Rows[0]["RAWID"].ToString(), true, "", _ip,_macAddress);

                    if (ds.Tables[0].Rows.Count > 0)  //Log Out을 위해 Login RawID를 Return
                    {
                        ds.Tables[0].Columns.Add("LOGIN_RAWID");
                        ds.Tables[0].Rows[0]["LOGIN_RAWID"] = sLoginRawID;
                    }

                    DSUtil.SetResult(ds, 1, "", "");
                }
                else
                {
                    try
                    {
                        if (ds.Tables[0].Rows[0]["CHANGE_DATE"] != DBNull.Value)
                            _changeDate = Int32.Parse(ds.Tables[0].Rows[0]["CHANGE_DATE"].ToString());
                    }
                    catch
                    {
                        _changeDate = 0;
                    }
                    DSUtil.SetResult(ds, 1, "", _changeDate.ToString());  // return and changePassword
                }

                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Login - success");   // success and clear FailCount, check (Lock and changePass)

                #endregion
            }
            else
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Login - fail"); // fail and FailCount++, and error message validation

                #region InfoErrorValidation
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "Login - SaveLoginFailCount");
                _iFailCount = LI.SaveLoginFailCount(UserID);     // FailCount++
                if (_iFailCount == -1)
                {
                    DSUtil.SetResult(ds, 0, "", "SaveLoginFailCountError"); // FailCount Set Fail..
                    return ds;
                }

                if (_lockCount > 0 && _iFailCount >= _lockCount && !UserID.ToUpper().Equals("SA"))        // Lock
                {
                    DSUtil.SetResult(ds, 0, "GLOBAL_INFO_AUTHENTICATION_PASSWORD_FAIL_LOCKED", "");
                    LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", "(Fail Count) Login - SaveLock");
                    LI.SaveLock(UserID);
                }
                else if (_lockCount > 0 && _iFailCount > 0 && !UserID.ToUpper().Equals("SA"))                  // FailCount Print..
                {
                    DSUtil.SetResult(ds, 0, "GLOBAL_INFO_AUTHENTICATION_PASSWORD_FAIL_COUNT", _iFailCount.ToString());
                }
                else
                {
                    DSUtil.SetResult(ds, 0, "GLOBAL_INFO_AUTHENTICATION_FAIL", "");                             // Invalid User
                }
                #endregion
            }
            return ds;
        }

        private void ParsingLoginInfo(byte[] LoginInfo)
        {
            try
            {
                var logininfo = new LinkedList();
                logininfo.SetSerialData(LoginInfo);
                if (logininfo.Contains("AccountExpirationDate"))
                    _accountExpirationDate = int.Parse(logininfo["AccountExpirationDate"].ToString());
                if (logininfo.Contains("PasswordExpirationDate"))
                    _passwordExpirationDate = int.Parse(logininfo["PasswordExpirationDate"].ToString());
                if (logininfo.Contains("lockCount"))
                    _lockCount = int.Parse(logininfo["lockCount"].ToString());
                if (logininfo.Contains("autoLogin"))
                    _autoLogin = bool.Parse(logininfo["autoLogin"].ToString());
                if (logininfo.Contains("ip"))
                    _ip = logininfo["ip"].ToString();
                if (logininfo.Contains("macAddress"))
                {
                    _macAddress = logininfo["macAddress"].ToString();
                }
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Error, "LOADING", "LogInBiz", "ParsingLoginInfo", "Login - LoginInfo parsing error", ex);
            }
        }
    }
}
