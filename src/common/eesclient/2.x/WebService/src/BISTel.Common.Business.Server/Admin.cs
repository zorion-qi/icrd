using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.SQLHandler;

namespace BISTel.Common.Business.Server
{
    public class Admin : IDisposable
    {
        private Data.Server.Admin _admin;
        
        public void Dispose()
        {
            if(_admin != null)
            {
                _admin.Dispose();
            }
            _admin = null;            
        }

        public Admin()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Admin"));
            _admin = (Data.Server.Admin)BizFactory.GetInstance("BISTel.Common.Data.Server.Admin", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _admin.GetType().FullName));

            //_Admin = new BISTel.Common.Data.Server.Admin();
        }

        public DataSet GetCheckPassword(SQLHandler sqlHandler, string dbName, string sUserRawID, string sPassword)
        {
            return _admin.GetCheckPassword(sqlHandler, dbName, sUserRawID, sPassword);
        }

        public DataSet SaveChangePassword(SQLHandler sqlHandler, string dbName, string sUserRawID, string sPassword)
        {
            return _admin.SaveChangePassword(sqlHandler, dbName, sUserRawID, sPassword);
        }

        public DataSet getUserAuthorityInfo(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sSite = (string) ldlCondition["SITE"];
            string sFab = (string)ldlCondition["FAB"];
            string sArea = (string)ldlCondition["AREA"];
            string sUserId = (string)ldlCondition["USERID"];
            string sUserName = (string)ldlCondition["USERNAME"];

            return _admin.getUserAuthorityInfo(sSite, sFab,sArea, sUserId, sUserName);
        }

        public DataSet getUserInfo(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sUserId = (string)ldlCondition["USERID"];

            return _admin.getUserInfo(sUserId);
        }

        public DataSet getMailInfo(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sArea = (string)ldlCondition["AREA"];
            string sModel = (string)ldlCondition["MODEL"];
            string sEqpID = (string)ldlCondition["EQPID"];
            string sUserID = (string)ldlCondition["USERID"];

            return _admin.getMailInfo(sArea, sModel, sEqpID, sUserID);

        }

        public DataSet getGroupAuthority(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);
            

            string sApplication = (string)ldlCondition["APPLICATION"];
            string sGroup = (string)ldlCondition["GROUP"];

            return _admin.getGroupAuthority(sApplication, sGroup);
        }

        public DataSet MailInfoSave(DataSet dataSet, byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sUserID = (string)ldlCondition["USERID"];
            string sCreateUser = (string)ldlCondition["USERRAWID"];

            return _admin.MailInfoSave(dataSet, sCreateUser, sUserID);
        }

        public DataSet getSDPTInfo(byte[] condition)
        {
            return _admin.getSDPTInfo();
        }

        public DataSet getAREAInfo(byte[] condition)
        {
            return _admin.getAREAInfo();
        }

        public DataSet getAreaUserInfo(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sGubun = (string)ldlCondition["GUBUN"];
            string sAreaTeam = (string)ldlCondition["AREATEAM"];


            return _admin.getAreaUserInfo(sGubun, sAreaTeam);
        }

        public DataSet getSearchUserInfo(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sGubun = (string)ldlCondition["GUBUN"];
            string sAreaTeam = (string)ldlCondition["AREATEAM"];
            string sUserID = (string)ldlCondition["USERID"];

            if (sAreaTeam == "ALL")
            {
                sAreaTeam = "%";
            }

            if (sUserID == "0")
            {
                sUserID = "%";
            }

            return _admin.getSearchUserInfo(sGubun, sAreaTeam, sUserID);
        }

        public DataSet getApprovalSearchUserInfo(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sGubun = (string)ldlCondition["GUBUN"];
            string sAreaTeam = (string)ldlCondition["AREASDPT"];
            string sNotInUserID = (string)ldlCondition["NOTINUSERID"];

            if (sAreaTeam == "ALL")
            {
                sAreaTeam = "%";
            }

            return _admin.getApprovalSearchUserInfo(sGubun, sAreaTeam, sNotInUserID);
        }

        public DataSet copyMailInfo(DataSet dataSet, byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sUserID = (string)ldlCondition["USERID"];
            string sCreateUserID = (string)ldlCondition["CREATEUSERRAWID"];

            return _admin.copyMailInfo(dataSet, sUserID, sCreateUserID);
        }

        public DataSet GetSDWTData()
        {
            return this._admin.GetSDWTData();
        }

        public DataSet GetLine()
       {
          return this._admin.getLine();
       }

       public DataSet GetArea()
       {
          return this._admin.getAREAInfo();
       }

       public DataSet GetSdwtType()
       {
          return this._admin.getSdwtType();
       }

       public DataSet SaveSDWTData(DataSet ds, string userid)
       {
          _admin = new BISTel.Common.Data.Server.Admin();
          return this._admin.SaveSDWTData(ds, userid);
       }

       public DataSet GetSDWT()
       {
          return this._admin.GetSDWT();
       }

       public DataSet GetEQPModelBySDWT(string sdwt)
       {
          return this._admin.GetEQPModelBySDWT(sdwt);
       }

       public DataSet GetAssignedEQP(string rawid)
       {
          return this._admin.GetAssignedEQP(rawid);
       }

       public DataSet GetForAssignEQP(string rawid, string eqp_model)
       {
          return this._admin.GetForAssignEQP(rawid, eqp_model);
       }

       public DataSet SaveCancelAssignEQP(DataSet ds, string userid)
       {
          return this._admin.SaveCancelAssignEQP(ds, userid);
       }

       public DataSet SaveAssignEQP(DataSet ds, string userid)
       {
          return this._admin .SaveAssignEQP(ds, userid);
       }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet getApprovalInfo(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sModule = (string)ldlCondition["MODULE"];
        //    string sCurrState = (string)ldlCondition["CURRSTATE"];
        //    string sLine = (string)ldlCondition["FAB"];
        //    string sArea = (string)ldlCondition["AREA"];
        //    string sSdpt = (string)ldlCondition["SDPT"];
        //    string sFromDate = (string)ldlCondition["FROMDATE"];
        //    string sToDate = (string)ldlCondition["TODATE"];
        //    string sMyCheck = (string)ldlCondition["MYCHECK"];
        //    string sUserID = (string)ldlCondition["USERID"];

        //    return _admin.getApprovalInfo(sModule, sCurrState, sLine, sArea, sSdpt, sFromDate, sToDate, sMyCheck, sUserID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetApprovalForSheet(DataSet dataSet, byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sType = (string)ldlCondition["TYPE"];

        //    return _admin.GetApprovalForSheet(dataSet, sType);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetApproval(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sRawID = (string)ldlCondition["RAWID"];

        //    return _admin.GetApproval(sRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetOutApprover(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sRawID = (string)ldlCondition["RAWID"];

        //    return _admin.GetOutApprover(sRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetNextApprover(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sRawID = (string)ldlCondition["RAWID"];
        //    string sCurrApprover = (string)ldlCondition["CUR_APPROVER"];
        //    string sReporterOrd = (string)ldlCondition["REPORTER_ORD"];

        //    return _admin.GetNextApprover(sRawID, sCurrApprover, sReporterOrd);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetBeforeApprover(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sRawID = (string)ldlCondition["RAWID"];
        //    string sCurUserid = (string)ldlCondition["CUR_USER"];

        //    return _admin.GetBeforeApprover(sRawID, sCurUserid);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetApprovalHistory(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sRawID = (string)ldlCondition["RAWID"];

        //    return _admin.GetApprovalHistory(sRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetApprover(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sRawID = (string)ldlCondition["RAWID"];

        //    return _admin.GetApprover(sRawID);
        //}

        public DataSet Get_MaintSheetFilled_YN(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sRawID = (string)ldlCondition["RAWID"];

            return _admin.Get_MaintSheetFilled_YN(sRawID);
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetApprovalLine(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sModuleType = (string)ldlCondition["MODULETYPE"];

        //    return _admin.GetApprovalLine(sModuleType);
        //}

        public DataSet GetInformnoteMasterData(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sRawID = (string)ldlCondition["MODULERAWID"];

            return _admin.GetInformnoteMasterData(sRawID);
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetDefaultApprover(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sUserRawID = (string)ldlCondition["USERRAWID"];
        //    string sModuleType = (string)ldlCondition["MODULETYPE"];

        //    return _admin.GetDefaultApprover(sUserRawID, sModuleType);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet SaveApprovalRegist(DataSet dataSet, byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    Hashtable _hstParam = new Hashtable();
        //    BISTel.Common.Common.ParamData _paramdata = new BISTel.Common.Common.ParamData();

        //    _hstParam.Clear();
        //    _hstParam.Add("APPROVAL_RAWID", (string)ldlCondition["APPROVAL_RAWID"]);
        //    _hstParam.Add("MODULE_TYPE", (string)ldlCondition["MODULE_TYPE"]);
        //    _hstParam.Add("MODULE_RAWID", (string)ldlCondition["MODULE_RAWID"]);
        //    _hstParam.Add("CURR_STATE_CD", (string)ldlCondition["CURR_STATE_CD"]);
        //    _hstParam.Add("BEFORE_STATE_CD", (string)ldlCondition["BEFORE_STATE_CD"]);
        //    _hstParam.Add("REPORTER_ORD", (string)ldlCondition["REPORTER_ORD"]);

        //    _hstParam.Add("REPORTER", (string)ldlCondition["REPORTER"]);
        //    _hstParam.Add("CREATE_BY", (string)ldlCondition["CREATE_BY"]);
        //    _hstParam.Add("CURR_APPROVER_ORD", (string)ldlCondition["CURR_APPROVER_ORD"]);
        //    _hstParam.Add("CURR_APPROVER", (string)ldlCondition["CURR_APPROVER"]);
        //    _hstParam.Add("LAST_APPROVER", (string)ldlCondition["LAST_APPROVER"]);

        //    _hstParam.Add("ACTION_NAME", (string)ldlCondition["ACTION_NAME"]);

        //    _hstParam.Add("APPROVAL_TITLE", (string)ldlCondition["APPROVAL_TITLE"]);
        //    _hstParam.Add("APPROVAL_CONTETNS", (string)ldlCondition["APPROVAL_CONTETNS"]);
        //    _hstParam.Add("COMMENT", (string)ldlCondition["COMMENT"]);
        //    _hstParam.Add("EMAIL", (string)ldlCondition["EMAIL"]);
        //    _hstParam.Add("SMS", (string)ldlCondition["SMS"]);

        //    _paramdata.SetData = _hstParam;

        //    string sUserRawID = (string)ldlCondition["REPORTER"];

        //    return _admin.SaveApprovalRegist(_paramdata.Complete(), dataSet, sUserRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet SaveCommitReject(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    Hashtable _hstParam = new Hashtable();
        //    BISTel.Common.Common.ParamData _paramdata = new BISTel.Common.Common.ParamData();

        //    _hstParam.Clear();
        //    _hstParam.Add("MODULETYPE", (string)ldlCondition["MODULETYPE"]);
        //    _hstParam.Add("MODULENAME", (string)ldlCondition["MODULENAME"]);
        //    _hstParam.Add("RAWID", (string)ldlCondition["RAWID"]);
        //    _hstParam.Add("TYPE", (string)ldlCondition["TYPE"]);
        //    _hstParam.Add("APPROVAL_RAWID", (string)ldlCondition["APPROVAL_RAWID"]);
        //    _hstParam.Add("BEFORE_APPROVER", (string)ldlCondition["BEFORE_APPROVER"]);
        //    _hstParam.Add("BEFORE_APPROVER_ORD", (string)ldlCondition["BEFORE_APPROVER_ORD"]);
        //    _hstParam.Add("BEFORE_APPROVER_RAWID", (string)ldlCondition["BEFORE_APPROVER_RAWID"]);
        //    _hstParam.Add("CURR_APPROVER", (string)ldlCondition["CURR_APPROVER"]);
        //    _hstParam.Add("CURR_APPROVER_ORD", (string)ldlCondition["CURR_APPROVER_ORD"]);
        //    _hstParam.Add("CURR_APPROVER_RAWID", (string)ldlCondition["CURR_APPROVER_RAWID"]);
        //    _hstParam.Add("NEXT_APPROVER", (string)ldlCondition["NEXT_APPROVER"]);
        //    _hstParam.Add("NEXT_APPROVER_ORD", (string)ldlCondition["NEXT_APPROVER_ORD"]);
        //    _hstParam.Add("BEFORE_STATE_CD", (string)ldlCondition["BEFORE_STATE_CD"]);
        //    _hstParam.Add("CURR_STATE_CD", (string)ldlCondition["CURR_STATE_CD"]);
        //    _hstParam.Add("LAST_APAPROVER", (string)ldlCondition["LAST_APAPROVER"]);
        //    _hstParam.Add("REPORTER_ORD", (string)ldlCondition["REPORTER_ORD"]);
        //    _hstParam.Add("ACTION_CD", (string)ldlCondition["ACTION_CD"]);
        //    _hstParam.Add("COMMENT", (string)ldlCondition["COMMENT"]);
        //    _hstParam.Add("LAST_UPDATE_BY", (string)ldlCondition["LAST_UPDATE_BY"]);
        //    _hstParam.Add("OUT_APPROVER", (string)ldlCondition["OUT_APPROVER"]);
        //    _hstParam.Add("OUT_APPROVER_RAWID", (string)ldlCondition["OUT_APPROVER_RAWID"]);
        //    _hstParam.Add("ISOUTAPPROVER", (string)ldlCondition["ISOUTAPPROVER"]);

        //    _paramdata.SetData = _hstParam;

        //    return _admin.SaveCommitReject(_paramdata.Complete());
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetBackUpMember(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sUserRawID = (string)ldlCondition["USERRAWID"];
        //    string sISSRCUSEROUTSTATE = (string)ldlCondition["ISSRCUSEROUTSTATE"];
        //    string sISBACKUPOUTSTATE = (string)ldlCondition["ISBACKUPOUTSTATE"];
        //    string sISONLYOWNERISOUT = (string)ldlCondition["ISONLYOWNERISOUT"];
        //    string sISINCLUEDSDPT = (string)ldlCondition["ISINCLUEDSDPT"];

        //    return _admin.GetBackUpMember(sUserRawID, sISSRCUSEROUTSTATE, sISBACKUPOUTSTATE, sISONLYOWNERISOUT, sISINCLUEDSDPT);
        //}

        public DataSet SendPagerSMSMessages(DataSet dataSet, byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            string sMessage = (string)ldlCondition["MESSAGE"];

            return _admin.SendPagerSMSMessages(dataSet, sMessage);
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //public DataSet GetModuleName(byte[] condition)
        //{
        //    LinkedList ldlCondition = new LinkedList();
        //    ldlCondition.SetSerialData(condition);

        //    string sModuleType = (string)ldlCondition["MODULETYPE"];

        //    return _admin.GetModuleName(sModuleType);
        //}

        public DataSet GetSOPSheetAuto(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            //string sModuleType = (string)ldlCondition["MODULETYPE"];

            return _admin.GetSOPSheetAuto();
        }

        public DataSet CompleteApproval_Maint(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            //string sModuleType = (string)ldlCondition["MODULETYPE"];

            return _admin.CompleteApproval_Maint();
        }

        public DataSet RejectApproval_Proc(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            //string sModuleType = (string)ldlCondition["MODULETYPE"];

            return _admin.RejectApproval_Proc();
        }

        public DataSet CompleteApproval_Proc(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            //string sModuleType = (string)ldlCondition["MODULETYPE"];

            return _admin.CompleteApproval_Proc();
        }

        public DataSet SavePMDelayApproval(byte[] condition)
        {
            LinkedList ldlCondition = new LinkedList();
            ldlCondition.SetSerialData(condition);

            //string sModuleType = (string)ldlCondition["MODULETYPE"];

            return _admin.SavePMDelayApproval();
        }

    }
    
}
