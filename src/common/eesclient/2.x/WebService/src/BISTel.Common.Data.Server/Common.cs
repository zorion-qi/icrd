using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using System.IO;

using BISTel.PeakPerformance.Client.SQLHandler;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;
using Microsoft.Win32;
using System.Diagnostics;
using BISTel.PeakPerformance.Client.LicenseManager;

/// <summary>
/// Name     : Analysis
/// Contents : 공통부분을 처리하는 Data Access 클래스 입니다.
/// Author   : R&D Client Client / Gary Jang, Charlie Lee
/// Create   : 2006.12.01
/// Modify   : 
/// </summary>
namespace BISTel.Common.Data.Server
{
    public class Common : DataBase
    {
        #region :DB Sequence

        public new virtual string GetSequence(string sequenceName)
        {
            string table = DBType.ToUpper() == "GAUSS" ? "SYS_DUMMY" : "DUAL";
            string sQuery = string.Format("select {0}.nextval from " + table, sequenceName);
            DataSet ds = Query(sQuery);
            return (ds.Tables.Count>0 && ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0][0].ToString() : "";
        }

        #endregion

        #region :Code

        /// <summary>
        /// category 에 해당하는 Code 와 Name 목록을 CODE_MST_PP 테이블로 부터 가져옵니다.
        /// </summary>
        /// <param name="category">Code Category</param>
        public virtual DataSet GetCodeList(string category)
        {
            LinkedList whereFieldData = new LinkedList();
            whereFieldData.Add("vCATEGORY", category);
            
            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT CODE                  ");
            sbQuery.Append("      , NAME                  ");
            sbQuery.Append("      , DEFAULT_COL           ");
            sbQuery.Append("   FROM CODE_MST_PP           ");
            sbQuery.Append("  WHERE CATEGORY = :vCATEGORY ");
            sbQuery.Append("    AND USE_YN = 'Y'          ");
            sbQuery.Append(" ORDER BY CODE_ORDER ASC      ");

            return base.Query(sbQuery.ToString(), whereFieldData);
        }

        /// <summary>
        /// CODE_MST_PP 테이블에 있는 모든 Category, code 목록을 가져옵니다.
        /// </summary>
        public virtual DataSet GetCodeList()
        {
            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT CATEGORY         ");
            sbQuery.Append("      , CODE             ");
            sbQuery.Append("      , NAME             ");
            sbQuery.Append("      , DEFAULT_COL      ");
            sbQuery.Append("   FROM CODE_MST_PP      ");
            sbQuery.Append("  WHERE USE_YN = 'Y'     ");
            sbQuery.Append(" ORDER BY CODE_ORDER ASC ");

            return base.Query(sbQuery.ToString());
        }

        #endregion

        #region :DC Schedule

        /// <summary>
        /// pp_dc_schedule_info 테이블에 DC Schedule 를 등록합니다.
        /// </summary>
        public int AddDcSchedule(string dcpName, string eqpModelVersionIndex, string eqpIndex, string startTime, string endTime)
        {
            try
            {
                base.BeginTrans();

                string sSequence = this.GetSequence(Definition.SEQ_DCP);

                LinkedList fieldData = new LinkedList();
                fieldData.Add("dcp_index", sSequence);
                fieldData.Add("dcp_name", dcpName);
                fieldData.Add("eqp_model_version_index", eqpModelVersionIndex);
                fieldData.Add("eqp_index", eqpIndex);
                fieldData.Add("start_time", string.Format("@CMD_to_date('{0}', 'yyyymmdd hh24miss')", startTime));
                fieldData.Add("end_time", string.Format("@CMD_to_date('{0}', 'yyyymmdd hh24miss')", endTime));
                base.Insert("pp_dc_schedule_info", fieldData);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return 1;
        }

        /// <summary>
        /// pp_dc_schedule_info 테이블에 DC Schedule 을 업데이트 합니다.
        /// </summary>
        public int ModifyDcSchedule(string dcpName, string eqpModelVersionIndex, string eqpIndex, string startTime, string endTime)
        {
            try
            {
                base.BeginTrans();

                LinkedList fieldData = new LinkedList();
                fieldData.Add("dcp_name", dcpName);
                fieldData.Add("start_time", string.Format("@CMD_to_date('{0}', 'yyyymmdd hh24miss')", startTime));
                fieldData.Add("end_time", string.Format("@CMD_to_date('{0}', 'yyyymmdd hh24miss')", endTime));

                LinkedList whereData = new LinkedList();
                whereData.Add("vEQP_MODEL_VERSION_INDEX", eqpModelVersionIndex);
                whereData.Add("vEQP_INDEX", eqpIndex);

                StringBuilder sbWhereQuery = new StringBuilder();
                sbWhereQuery.Append("  WHERE EQP_MODEL_VERSION_INDEX = :vEQP_MODEL_VERSION_INDEX ");
                sbWhereQuery.Append("    AND EQP_INDEX               = :vEQP_INDEX               ");


                base.Update("pp_dc_schedule_info", fieldData, sbWhereQuery.ToString(), whereData);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return 1;
        }

        public int ModifyDcScheduleRequestTime(string dcpIndex, string requestTime)
        {
            try
            {
                base.BeginTrans();

                LinkedList fieldData = new LinkedList();
                fieldData.Add("dc_process_status", 'R');
                fieldData.Add("request_time", string.Format("@CMD_to_date('{0}', 'yyyymmdd hh24miss')", requestTime));
                
                LinkedList whereData = new LinkedList();
                whereData.Add("vDCP_INDEX", dcpIndex);

                StringBuilder sbWhereQuery = new StringBuilder();
                sbWhereQuery.Append(" WHERE DCP_INDEX = :vDCP_INDEX  ");

                base.Update("pp_dc_schedule_info", fieldData, sbWhereQuery.ToString(), whereData);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return 1;
        }

        /// <summary>
        /// eqp_model_version_index 과 eqp_Index 로 pp_dc_schedule_info 테이블에 저장된 스케쥴을 가져옵니다.
        /// </summary>
        /// <param name="eqpModelVersionIndex">Model 버전 Index</param>
        /// <param name="eqpIndex">EQP Index</param>

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist PP_DC_SCHEDULE_INFO
         */
        //public DataSet GetDcSchedule(string eqpModelVersionIndex, string eqpIndex)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("eqp_model_version_index", eqpModelVersionIndex);
        //    whereFieldData.Add("eqp_index", eqpIndex);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append(" select   dcp_name,                                                  ");
        //    sbQuery.Append("          to_char(start_time,'yyyy-mm-dd hh24:mi:ss') start_time,    ");
        //    sbQuery.Append("          to_char(end_time,'yyyy-mm-dd hh24:mi:ss') end_time,        ");
        //    sbQuery.Append("          dc_process_status,                                         ");
        //    sbQuery.Append("          to_char(request_time,'yyyy-mm-dd hh24:mi:ss') request_time ");
        //    sbQuery.Append(" from     pp_dc_schedule_info                                        ");
        //    sbQuery.Append(" where    eqp_model_version_index=:eqp_model_version_index           ");
        //    sbQuery.Append(" and      eqp_index=:eqp_index                                       ");
        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        /// <summary>
        /// dcp_index 로 pp_dc_schedule_info 테이블에 저장된 스케쥴을 가져옵니다.
        /// </summary>
        /// <param name="dcpIndex">DC Schedule Index</param>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist PP_DC_SCHEDULE_INFO
         */
        //public DataSet GetDcSchedule(string dcpIndex)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("dcp_index", dcpIndex);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append(" select   dcp_name,                                                  ");
        //    sbQuery.Append("          to_char(start_time,'yyyy-mm-dd hh24:mi:ss') start_time,    ");
        //    sbQuery.Append("          to_char(end_time,'yyyy-mm-dd hh24:mi:ss') end_time,        ");
        //    sbQuery.Append("          dc_process_status,                                         ");
        //    sbQuery.Append("          to_char(request_time,'yyyy-mm-dd hh24:mi:ss') request_time ");
        //    sbQuery.Append(" from     pp_dc_schedule_info                                        ");
        //    sbQuery.Append(" where    dcp_index=:dcp_index                                       ");
        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        #endregion

        #region :EQP Info Popup

        /// <summary>
        /// eqpModelVersionIndex 에 해당하는 장비 목록을 가져옵니다.
        /// </summary>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist PP_EQP_INFO
         */
        //public DataSet GetEqpInfoTreeListByEqpModelVersionIndex(string eqpModelVersionIndex)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("eqp_model_version_index", eqpModelVersionIndex);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append(" select     parent,                                            ");
        //    sbQuery.Append("            eqp_index,                                         ");
        //    sbQuery.Append("            module_name,                                       ");
        //    sbQuery.Append("            level                                              ");
        //    sbQuery.Append(" from       pp_eqp_info                                        ");
        //    sbQuery.Append(" where      eqp_model_version_index=:eqp_model_version_index   ");
        //    sbQuery.Append(" connect by prior eqp_index=parent                             ");
        //    sbQuery.Append(" start with parent is null                                     ");
        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        /// <summary>
        /// 전체 장비 목록을 가져옵니다.
        /// </summary>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist PP_EQP_INFO
         */
        //public DataSet GetEqpInfoTreeList()
        //{
        //    StringBuilder sbQuery = new StringBuilder();
        //    /**
        //     * [eCommonC] SQL Migration to ANSISQL
        //     * Edward 2021.03.30
        //     * ANSISQL : NVL ==> COALESCE
        //     */
        //    sbQuery.Append(" select     COALESCE(parent,0) parent_eqp_index,                    ");
        //    sbQuery.Append("            eqp_index,                                         ");
        //    sbQuery.Append("            module_name,                                       ");
        //    sbQuery.Append("            level                                              ");
        //    sbQuery.Append(" from       pp_eqp_info                                        ");
        //    sbQuery.Append(" connect by prior eqp_index=parent                             ");
        //    sbQuery.Append(" start with parent is null                                     ");
        //    return base.Query(sbQuery.ToString());
        //}
        
        #endregion

        #region :AccessHistory

        public virtual string SaveLoginOut(string applicationName, string userRawID, bool isLogIn, string loginRawID, string IP)
        {
            string sResult = "";
            try
            {
                base.BeginTrans();

                string sSequence = this.GetSequence("SEQ_EES_LOGIN_HST_PP");

                LinkedList fieldData = new LinkedList();
                if (isLogIn)
                {
                    fieldData.Add("RAWID", sSequence);
                    fieldData.Add("APPLICATION_NAME", applicationName);
                    fieldData.Add("CREATE_BY", userRawID);
                    fieldData.Add("LOGIN_DTTS+SYSDATE", "");
                    fieldData.Add("CREATE_DTTS+SYSDATE", "");
                    fieldData.Add("LOGIN_IP", IP);
                    base.Insert("EES_LOGIN_HST_PP", fieldData);
                    sResult = sSequence;

                }
                else
                {
                    fieldData.Add("LOGOUT_DTTS+SYSDATE", "");
                    fieldData.Add("LAST_UPDATE_DTTS+SYSDATE", "");
                    fieldData.Add("LAST_UPDATE_BY", userRawID);
                    LinkedList whereData = new LinkedList();
                    whereData.Add("vRAWID", loginRawID);
                    base.Update("EES_LOGIN_HST_PP", fieldData, " WHERE RAWID = :vRAWID ", whereData);

                }

                base.Commit();
                return sResult;
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
                return "ERROR:" + ex.Message;
            }
        }

        public virtual string SaveLoginOut(string applicationName, string userRawID, bool isLogIn, string loginRawID,string IP,string macAddress)
        {
            string sResult = "";
            try
            {
                base.BeginTrans();

                string sSequence = this.GetSequence("SEQ_EES_LOGIN_HST_PP");

                LinkedList fieldData = new LinkedList();
                if (isLogIn)
                {
                    fieldData.Add("RAWID", sSequence);
                    fieldData.Add("APPLICATION_NAME", applicationName);
                    fieldData.Add("CREATE_BY", userRawID);
                    fieldData.Add("LOGIN_DTTS+SYSDATE", "");
                    fieldData.Add("CREATE_DTTS+SYSDATE", "");
                    fieldData.Add("LOGIN_IP", IP);
                    fieldData.Add("MAC_ADDRESS", macAddress);
                    base.Insert("EES_LOGIN_HST_PP", fieldData);
                    sResult = sSequence;

                }
                else
                {
                    fieldData.Add("LOGOUT_DTTS+SYSDATE", "");
                    fieldData.Add("LAST_UPDATE_DTTS+SYSDATE", "");
                    fieldData.Add("LAST_UPDATE_BY", userRawID);
                    LinkedList whereData = new LinkedList();
                    whereData.Add("vRAWID", loginRawID);
                    base.Update("EES_LOGIN_HST_PP", fieldData, " WHERE RAWID = :vRAWID ", whereData);

                }

                base.Commit();
                return sResult;
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
                return "ERROR:" + ex.Message;
            }


        }
        
        public virtual string SaveAccessFunction(string applicationName, string functionName, string userRawID,string logInRawID)
        {
            string sResult = "";
            try
            {
                base.BeginTrans();

                string sSequence = this.GetSequence("SEQ_EES_ACCESS_HST_PP");

                LinkedList fieldData = new LinkedList();
                fieldData.Add("RAWID", sSequence);
                fieldData.Add("APPLICATION_NAME", applicationName);
                fieldData.Add("FUNCTION_NAME", functionName);
                fieldData.Add("CREATE_BY", userRawID);
                fieldData.Add("CREATE_DTTS+SYSDATE", "");
                fieldData.Add("EES_LOGIN_HST_RAWID", logInRawID);
                base.Insert("EES_ACCESS_HST_PP", fieldData);

                base.Commit();
                return sResult;
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
                return "ERROR:" + ex.Message;
            }

        }

        public string GetValue(object data, string key)
        {
            string returnval = "";
            MemoryStream stream = null;
            Hashtable hst = null;

            try
            {
                if (data != null)
                {
                    if (data.GetType().FullName != "System.Collections.Hashtable")
                    {
                        IFormatter formatter = new BinaryFormatter();
                        stream = new MemoryStream((byte[])data);
                        hst = (Hashtable)formatter.Deserialize(stream);
                    }
                    else
                    {
                        hst = (Hashtable)data;
                    }

                    if (hst.ContainsKey(key))
                    {
                        if (hst[key] != null)
                            returnval = hst[key].ToString();
                    }
                }
            }
            finally
            {
                if (stream != null)
                    stream.Close();

            }
            return returnval;
        }

        #endregion

        #region :Page Hit View
        public virtual DataSet GetPageHitViewData(string sQuery, string sFromDate, string sToDate)
        {
            LinkedList fieldWhere = new LinkedList();

            fieldWhere.Clear();
            fieldWhere.Add("FROMDATE", sFromDate);
            fieldWhere.Add("TODATE", sToDate);

            return base.Query(sQuery, fieldWhere);
        }
        public virtual DataSet GetPageHitViewFunction(string sQuery, string sFromDate, string sToDate)
        {
            LinkedList fieldWhere = new LinkedList();

            fieldWhere.Clear();
            fieldWhere.Add("FROMDATE", sFromDate);
            fieldWhere.Add("TODATE", sToDate);

            return base.Query(sQuery, fieldWhere);
        } 
        #endregion

        #region :Board
        private string GetNextThreadNum(string sThreadBoardType)
        {
            StringBuilder sbQuery = new StringBuilder();
            LinkedList whereData = new LinkedList();
            /**
             * [eCommonC] SQL Migration to ANSISQL
             * Edward 2021.03.30
             * ANSISQL : NVL ==> COALESCE
             */
            sbQuery.Append(" SELECT COALESCE(MAX(THREAD_NUM), 0) + 1000 ");
            sbQuery.Append("   FROM THREAD_BOARD_MST_PP                 ");
            sbQuery.Append("  WHERE TYPE = :vTYPE                       ");

            whereData.Add("vTYPE", sThreadBoardType);

            DataSet ds = base.Query(sbQuery.ToString(), whereData);
            return (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0][0].ToString() : "";
        }

        private int UpdateUnderReplyDataThreadNum(string sThreadBoardType, string sThreadNum)
        {
            int iSuccess = 0;
            DataSet dsReturn = new DataSet();
            try
            {
                StringBuilder sbQuery = new StringBuilder();
                LinkedList whereData = new LinkedList();

                whereData.Add("vTYPE", sThreadBoardType);
                whereData.Add("vTHREAD_NUM_1", sThreadNum);
                whereData.Add("vTHREAD_NUM_2", sThreadNum);

                sbQuery.Append(" UPDATE THREAD_BOARD_MST_PP             ");
                sbQuery.Append("    SET THREAD_NUM   = THREAD_NUM - 1   ");
                sbQuery.Append("  WHERE TYPE           = :vTYPE         ");
                sbQuery.Append("    AND THREAD_NUM    <= :vTHREAD_NUM_1 ");
                sbQuery.Append("    AND TOP_THREAD_NUM = :vTHREAD_NUM_2 ");

                dsReturn = base.Query(sbQuery.ToString(), whereData);

                if (base.ErrorMessage.Length > 0)
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                else
                    iSuccess = 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iSuccess;
        }

        private string GetCategoryRawID(string sCode)
        {
            DataSet ds = new DataSet();
            StringBuilder sbQuery = new StringBuilder();
            LinkedList whereData = new LinkedList();

            whereData.Add("vAREA", sCode);
            sbQuery.Append(" SELECT RAWID         ");
            sbQuery.Append("   FROM AREA_MST_PP   ");
            sbQuery.Append("  WHERE AREA = :vAREA ");


            ds = base.Query(sbQuery.ToString(), whereData);
            return (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0][0].ToString() : "";
        }

        public int AddBoard(object param, string sUserid) 
        {
            int iSuccess = 0;
            LinkedList fieldData = new LinkedList();

            try
            {
                base.BeginTrans();
                //답변인 경우
                if (GetValue(param, "THREAD_NUM") != "0")
                {
                    int iReply = UpdateUnderReplyDataThreadNum(GetValue(param, "TYPE"), GetValue(param, "THREAD_NUM"));

                    if (iReply == 1)
                    {
                        fieldData.Add("THREAD_NUM", GetValue(param, "THREAD_NUM"));
                    }
                }
                else
                {
                    fieldData.Add("THREAD_NUM", GetNextThreadNum(GetValue(param, "TYPE")));
                }

                fieldData.Add("RAWID", GetValue(param, "RAWID"));
                fieldData.Add("TYPE", GetValue(param, "TYPE"));

                if (GetValue(param, "CATEGORY_CD") != "")
                {
                    string sCategoryID = this.GetCategoryRawID(GetValue(param, "CATEGORY_CD"));
                    fieldData.Add("CATEGORY_CD", sCategoryID);
                }
                
                fieldData.Add("DEPTH", GetValue(param, "DEPTH"));
                fieldData.Add("TOP_THREAD_NUM", GetValue(param, "TOP_THREAD_NUM"));
                fieldData.Add("READCOUNT", "0");

                fieldData.Add("TITLE", GetValue(param, "TITLE"));
                fieldData.Add("CONTENT", GetValue(param, "CONTENT"));

                if (GetValue(param, "FILE_PATH").Length > 0)
                    fieldData.Add("FILE_PATH", GetValue(param, "FILE_PATH"));

                fieldData.Add("PRIORITY", GetValue(param, "PRIORITY"));

                if (GetValue(param, "ALERT_YN") == "Y")
                {
                    fieldData.Add("ALERT_YN", GetValue(param, "ALERT_YN"));
                    fieldData.Add("APPLY_FROM_DATE", GetValue(param, "APPLY_FROM_DATE"));
                    fieldData.Add("APPLY_TO_DATE", GetValue(param, "APPLY_TO_DATE"));
                }
                fieldData.Add("CREATE_BY", sUserid);
                fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");

                iSuccess = base.Insert("THREAD_BOARD_MST_PP", fieldData);
                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return iSuccess;
        }

        public int ModifyThreadBoard(object param, string sUserid) 
        {
            int iSuccess = 0;
            StringBuilder sbQuery = new StringBuilder();
            LinkedList fieldData = new LinkedList();
            LinkedList whereData = new LinkedList();

            try
            {
                base.BeginTrans();
                sbQuery.Append("WHERE RAWID = :RAWID ");
                whereData.Add("RAWID", GetValue(param, "RAWID"));

                if (GetValue(param, "CATEGORY_CD") != "")
                {
                    string sCategoryID = this.GetCategoryRawID(GetValue(param, "CATEGORY_CD"));
                    fieldData.Add("CATEGORY_CD", sCategoryID);
                }

                fieldData.Add("TITLE", GetValue(param, "TITLE"));
                fieldData.Add("CONTENT", GetValue(param, "CONTENT"));
                fieldData.Add("PRIORITY", GetValue(param, "PRIORITY"));

                if (GetValue(param, "FILE_PATH").Length > 0)
                    fieldData.Add("FILE_PATH", GetValue(param, "FILE_PATH"));

                if (GetValue(param, "ALERT_YN") == "Y")
                {
                    fieldData.Add("ALERT_YN", GetValue(param, "ALERT_YN"));
                    fieldData.Add("APPLY_FROM_DATE", GetValue(param, "APPLY_FROM_DATE"));
                    fieldData.Add("APPLY_TO_DATE", GetValue(param, "APPLY_TO_DATE"));
                }
                else
                {
                    fieldData.Add("ALERT_YN", GetValue(param, "ALERT_YN"));
                }

                fieldData.Add("LAST_UPDATE_BY", sUserid);
                fieldData.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");

                iSuccess = base.Update("THREAD_BOARD_MST_PP", fieldData, sbQuery.ToString(), whereData);
                
                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }
            return iSuccess;
        }

        public int DeleteThreadBoard(string sRawID)
        {
            int iSuccess = 0;

            try
            {
                base.BeginTrans();

                LinkedList fieldWhere = new LinkedList();
                StringBuilder sbQuery = new StringBuilder();
                sbQuery.Append("WHERE RAWID = :vRAWID");

                fieldWhere.Clear();
                fieldWhere.Add("vRAWID", sRawID);

                iSuccess = base.Delete("thread_board_mst_pp", sbQuery.ToString(), fieldWhere);
                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }
            return iSuccess;
        }

        public int UpdateThreadBoardReadCount(string sRawID)
        {
            int iSuccess = 0;
            DataSet dsReturn = new DataSet();
            try
            {
                StringBuilder sbQuery = new StringBuilder();
                LinkedList whereData = new LinkedList();

                whereData.Add("vRAWID", sRawID);

                sbQuery.Append(" UPDATE THREAD_BOARD_MST_PP       ");
                sbQuery.Append("    SET READCOUNT = READCOUNT + 1 ");
                sbQuery.Append("  WHERE RAWID = :vRAWID           ");

                dsReturn = base.Query(sbQuery.ToString(), whereData);

                if (base.ErrorMessage.Length > 0)
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                else
                    iSuccess = 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return iSuccess;
        }

// addon for bcombocategory
        public DataSet GetAreaList()
        {
            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT AREA FROM AREA_MST_PP ");

            return base.Query(sbQuery.ToString());
        }
// delete check method.
        public DataSet GetUnderReplyDataList(string sThreadBoardType, string sRawID)
        {
            StringBuilder sbQuery = new StringBuilder();
            DataSet ds = new DataSet();
            LinkedList fieldWhere = new LinkedList();

            sbQuery.Append(" SELECT A.RAWID                               ");
            sbQuery.Append("   FROM THREAD_BOARD_MST_PP A                 ");
            sbQuery.Append("        JOIN (SELECT THREAD_NUM               ");
            sbQuery.Append("                FROM THREAD_BOARD_MST_PP      ");
            sbQuery.Append("               WHERE RAWID = :vRAWID) B       ");
            sbQuery.Append("          ON B.THREAD_NUM = A.TOP_THREAD_NUM  ");
            sbQuery.Append("  WHERE A.TYPE = :vTYPE                       ");

            fieldWhere.Clear();
            fieldWhere.Add("vRAWID", sRawID);
            fieldWhere.Add("vTYPE", sThreadBoardType);            

            ds = base.Query(sbQuery.ToString(), fieldWhere);

            return ds;
        }
//

// not in use
        public int GetUnderDepthDataCount(string sRawID)
        {
            StringBuilder sbQuery = new StringBuilder();
            DataSet ds = new DataSet();
            LinkedList fieldWhere = new LinkedList();

            sbQuery.Append(" SELECT COUNT(1)                                 ");
            sbQuery.Append("   FROM THREAD_BOARD_MST_PP A                    ");
            sbQuery.Append("        JOIN (  SELECT TOP_THREAD_NUM            ");
            sbQuery.Append("                      , DEPTH                    ");
            sbQuery.Append("                   FROM THREAD_BOARD_MST_PP      ");
            sbQuery.Append("                  WHERE RAWID = :vRAWID ) B      ");
            sbQuery.Append("          ON B.TOP_THREAD_NUM = A.TOP_THREAD_NUM ");
            sbQuery.Append("         AND B.DEPTH < A.DEPTH                   ");

            fieldWhere.Clear();
            fieldWhere.Add("vRAWID", sRawID);

            ds = base.Query(sbQuery.ToString(), fieldWhere);
            return (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0) ? int.Parse(ds.Tables[0].Rows[0][0].ToString()) : 0;
        }
//

        public DataSet GetThreadBoardRow(string sRawID)
        {
            DataSet ds = new DataSet();
            StringBuilder sbQuery = new StringBuilder();
            LinkedList fieldWhere = new LinkedList();
            /**
             * [eCommonC] SQL Migration to ANSISQL
             * Edward 2021.03.30
             * ANSISQL : NVL ==> COALESCE
             */
            sbQuery.Append(" SELECT A.RAWID                                                                           ");
            sbQuery.Append("      , (SELECT AREA                                                                      ");
            sbQuery.Append("           FROM AREA_MST_PP                                                               ");
            sbQuery.Append("          WHERE RAWID = A.CATEGORY_CD) AS CATEGORY_CD                                     ");
            sbQuery.Append("      , A.THREAD_NUM                                                                      ");
            sbQuery.Append("      , A.DEPTH                                                                           ");
            sbQuery.Append("      , A.TOP_THREAD_NUM                                                                  ");
            sbQuery.Append("      , A.TITLE                                                                           ");
            sbQuery.Append("      , A.CONTENT                                                                         ");
            sbQuery.Append("      , A.FILE_PATH                                                                       ");
            sbQuery.Append("      , A.PRIORITY                                                                        ");
            sbQuery.Append("      , A.CREATE_BY AS USER_ID                                                            ");
            sbQuery.Append("      , B.USER_NAME                                                                       ");
            sbQuery.Append("      , A.ALERT_YN                                                                        ");
            sbQuery.Append("      , TO_CHAR(COALESCE(A.LAST_UPDATE_DTTS, A.CREATE_DTTS), 'YYYY-MM-DD') AS UPDATE_DTTS ");
            sbQuery.Append("      , TO_CHAR(A.APPLY_FROM_DATE, 'YYYY-MM-DD') AS APPLY_FROM_DATE                       ");
            sbQuery.Append("      , TO_CHAR(A.APPLY_TO_DATE, 'YYYY-MM-DD')   AS APPLY_TO_DATE                         ");
            sbQuery.Append("   FROM THREAD_BOARD_MST_PP A                                                             ");
            sbQuery.Append("        JOIN USER_MST_PP B                                                                ");
            sbQuery.Append("          ON B.RAWID = A.CREATE_BY                                                        ");
            sbQuery.Append("  WHERE A.RAWID = :vRAWID                                                                 ");


            fieldWhere.Clear();
            fieldWhere.Add("vRAWID", sRawID);

            ds = base.Query(sbQuery.ToString(), fieldWhere);
            return ds;
        }

        public DataSet GetThreadBoardList(string sThreadBoardType, string sSearchKey, string sSearchKeyword, string sStartDate, string sEndDate, int iShowRowCount )
        {
            DataSet ds = new DataSet();
            StringBuilder sbQuery = new StringBuilder();
            LinkedList fieldWhere = new LinkedList();

            fieldWhere.Clear();
            fieldWhere.Add("TYPE", sThreadBoardType);

            //Intro Page에서 조회되는 List는 최대 10개
            if (iShowRowCount > 0)
            {
                sbQuery.Append(" SELECT *                              ");
                sbQuery.Append("   FROM (SELECT PACK.*                 ");
                sbQuery.Append("              , TO_CHAR(ROWNUM) AS SEQ ");
                sbQuery.Append("           FROM (                      ");

            }

            /**
             * [eCommonC] SQL Migration to ANSISQL
             * Edward 2021.03.30
             * ANSISQL : NVL ==> COALESCE / DECODE ==> CASE WHEN
             */
            sbQuery.Append(" SELECT SUB.*                                                                                                                 ");
            sbQuery.Append("      , TO_CHAR(ROWNUM) AS NO                                                                                                 ");
            sbQuery.Append("   FROM (SELECT TO_CHAR(A.RAWID)        AS RAWID                                                                              ");
            sbQuery.Append("              , TO_CHAR(THREAD_NUM)     AS THREAD_NUM                                                                         ");
            sbQuery.Append("              , TO_CHAR(DEPTH)          AS DEPTH                                                                              ");
            sbQuery.Append("              , TO_CHAR(TOP_THREAD_NUM) AS TOP_THREAD_NUM                                                                     ");
            sbQuery.Append("              , TO_CHAR(PRIORITY)       AS PRIORITY                                                                           ");
            sbQuery.Append("              , A.TITLE                                                                                                       ");
            sbQuery.Append("              , CASE WHEN SYSDATE - TO_DATE(TO_CHAR(COALESCE(A.LAST_UPDATE_DTTS, A.CREATE_DTTS), 'yyyymmdd'), 'yyyymmdd') > 1 ");
            sbQuery.Append("                     THEN 'N'                                                                                                 ");
            sbQuery.Append("                     ELSE 'Y'                                                                                                 ");
            sbQuery.Append("                END AS NEW_YN                                                                                                 ");
            sbQuery.Append("              , FILE_PATH                                                                                                     ");
            sbQuery.Append("              , A.CREATE_BY AS USER_ID                                                                                        ");
            sbQuery.Append("              , B.USER_NAME AS USER_NAME                                                                                      ");
            sbQuery.Append("              , COALESCE(TO_CHAR(A.LAST_UPDATE_DTTS, 'yyyy-mm-dd'), TO_CHAR(A.CREATE_DTTS, 'yyyy-mm-dd')) AS UPDATE_DATE      ");
            sbQuery.Append("              , TO_CHAR(COALESCE(READCOUNT, 0)) AS READCOUNT                                                                  ");
            sbQuery.Append("           FROM THREAD_BOARD_MST_PP A                                                                                         ");
            sbQuery.Append("                JOIN USER_MST_PP B                                                                                            ");
            sbQuery.Append("                  ON B.RAWID = A.CREATE_BY                                                                                    ");
            sbQuery.Append("          WHERE A.TYPE = :vTYPE                                                                                               ");

            //Make Date String
            if (sStartDate != null && sStartDate != "")
            {
                sbQuery.Append("        AND COALESCE(TO_CHAR(A.LAST_UPDATE_DTTS,'yyyymmdd'),TO_CHAR(A.CREATE_DTTS,'yyyymmdd'))  ");
                sbQuery.Append("            >= CASE WHEN :vSTARTDATE_1 = ''                                                     ");
                sbQuery.Append("                    THEN '00000000'                                                             ");
                sbQuery.Append("                    ELSE :vSTARTDATE_2                                                          ");
                sbQuery.Append("               END                                                                              ");

                sStartDate = sStartDate.Replace("-", "");
                fieldWhere.Add("vSTARTDATE_1", sStartDate);
                fieldWhere.Add("vSTARTDATE_2", sStartDate);
            }

            if (sEndDate != null && sEndDate != "")
            {
                sbQuery.Append("        AND COALESCE(TO_CHAR(A.LAST_UPDATE_DTTS,'yyyymmdd'),TO_CHAR(A.CREATE_DTTS,'yyyymmdd'))  ");
                sbQuery.Append("            <= CASE WHEN :vENDDATE_1 = ''                                                       ");
                sbQuery.Append("                    THEN '99999999'                                                             ");
                sbQuery.Append("                    ELSE :vENDDATE_2                                                            ");
                sbQuery.Append("               END                                                                              ");

                sEndDate = sEndDate.Replace("-", "");
                fieldWhere.Add("vENDDATE_1", sEndDate);
                fieldWhere.Add("vENDDATE_2", sEndDate);
            }
          
            if (sSearchKey == "title")
            {
                sbQuery.Append("AND A.TITLE LIKE '%' || :vKEYWORD || '%' ");
                fieldWhere.Add("vKEYWORD", sSearchKeyword);
            }
            else if (sSearchKey == "content")
            {
                sbQuery.Append("AND A.CONTENT LIKE '%' || :vKEYWORD || '%' ");
                fieldWhere.Add("vKEYWORD", sSearchKeyword);
            }
            else if (sSearchKey == "title+content")
            {
                sbQuery.Append("AND ( A.TITLE LIKE '%' || :vKEYWORD_1 || '%' OR A.CONTENT LIKE '%' || :vKEYWORD_2 || '%' ) ");
                fieldWhere.Add("vKEYWORD_1", sSearchKeyword);
                fieldWhere.Add("vKEYWORD_2", sSearchKeyword);
            }
            sbQuery.Append(" ORDER BY A.PRIORITY DESC, TO_NUMBER(THREAD_NUM) ASC "); 
            sbQuery.Append(" ) SUB ORDER BY ROWNUM DESC ");

            if (iShowRowCount > 0)
            {
                sbQuery.AppendFormat(" ) PACK ) WHERE SEQ <= {0} ", iShowRowCount);
            }

            ds = base.Query(sbQuery.ToString(), fieldWhere);

            return ds;
        }
        #endregion

        #region :User_Controluserdefine_pp
        public virtual string GetUserDefine(string user_rawid, string page_key, string control_key)
        {
            StringBuilder sbQuery = new StringBuilder();
            DataSet ds = new DataSet();
            LinkedList fieldWhere = new LinkedList();

            sbQuery.Append(" SELECT XMLVALUE                    ");
            sbQuery.Append("   FROM USER_CONTROLUSERDEFINE_PP   ");
            sbQuery.Append("  WHERE USER_ID     = :vUSER_ID     ");
            sbQuery.Append("    AND PAGE_KEY    = :vPAGE_KEY    ");
            sbQuery.Append("    AND CONTROL_KEY = :vCONTROL_KEY ");

            fieldWhere.Clear();
            fieldWhere.Add("vUSER_ID", user_rawid);
            fieldWhere.Add("vPAGE_KEY", page_key);
            fieldWhere.Add("vCONTROL_KEY", control_key);

            ds = base.Query(sbQuery.ToString(), fieldWhere);
            return (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0][0].ToString() : "";
        }

        public virtual DataSet GetUserDefineDS()
        {
            StringBuilder sbQuery = new StringBuilder();
            DataSet ds = new DataSet();
            LinkedList fieldWhere = new LinkedList();

            sbQuery.Append(" SELECT *                       ");
            sbQuery.Append(" FROM USER_CONTROLUSERDEFINE_PP ");

            fieldWhere.Clear();

            ds = base.Query(sbQuery.ToString(), fieldWhere);
            return ds;
        }


        public virtual int DeleteUserDefine(string user_id, string page_key, string control_key)
        {
            int result = 0;
            try
            {
                base.BeginTrans();

                LinkedList whereData = new LinkedList();
                string whereQuery = "  WHERE  USER_ID    = :vUSER_ID     ";
                whereQuery += "          AND PAGE_KEY    = :vPAGE_KEY    ";
                whereQuery += "          AND CONTROL_KEY = :vCONTROL_KEY ";
                whereData.Add("vUSER_ID", user_id);
                whereData.Add("vPAGE_KEY", page_key);
                whereData.Add("vCONTROL_KEY", control_key);
                result = base.Delete("user_controluserdefine_pp", whereQuery, whereData);

                base.Delete("user_controluserdefine_pp", whereQuery, whereData);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return 1;
        }


        public virtual int SaveUserDefine(string user_id, string page_key, string control_key, string xml)
        {
            try
            {
                DeleteUserDefine(user_id, page_key, control_key);

                base.BeginTrans();

                string sSequence = this.GetSequence(Definition.SEQ_USER_CONTROLUSERDEFINE_PP);

                LinkedList fieldData = new LinkedList();

                fieldData.Add("rawid", sSequence);
                fieldData.Add("user_id", user_id);
                fieldData.Add("page_key", page_key);
                fieldData.Add("control_key", control_key);
                fieldData.Add("xmlvalue", xml);

                base.Insert("user_controluserdefine_pp", fieldData);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return 1;
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="category">Code Category</param>
        public DataSet GetPageLinkData(string rawid)
        {
            LinkedList whereFieldData = new LinkedList();
            whereFieldData.Add("vRAWID", rawid);

            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append("SELECT   *                  ");
            sbQuery.Append("  FROM PAGELINK_DATA_HST_PP ");
            sbQuery.Append(" WHERE RAWID = :vRAWID      ");
            return base.Query(sbQuery.ToString(), whereFieldData);
        }

        public string GetEESCurrentVersion()
        {
            string sEESVersion = "";
            string sRegKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
            using (RegistryKey regKey = Registry.LocalMachine.OpenSubKey(sRegKey))
            {
                foreach (string skName in regKey.GetSubKeyNames())
                {
                    using (RegistryKey subKey = regKey.OpenSubKey(skName))
                    {
                        try
                        {
                            if (subKey.GetValue("DisplayName") != null
                                && subKey.GetValue("InstallLocation") != null)
                            {
                                if (subKey.GetValue("DisplayName").Equals("EES")
                                    && subKey.GetValue("DisplayVersion") != null)
                                {
                                    sEESVersion = subKey.GetValue("DisplayVersion").ToString();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            
                        }
                    }
                }
            }
            return sEESVersion;
        }

        public bool GetEESStamp()
        {
            // COMMON-2930
            var lm = new LicenseManager();
            return lm.IsAvailable();
        }

        public string getBetween(string strSource, string strStart, string strEnd)
        {
            if (strSource.Contains(strStart) && strSource.Contains(strEnd))
            {
                int Start, End;
                Start = strSource.IndexOf(strStart, 0) + strStart.Length;
                End = strSource.IndexOf(strEnd, Start);
                return strSource.Substring(Start, End - Start);
            }

            return "";
        }

        #region LengthB : COMMON-2011

        public virtual int GetLengthB(string value)
        {
            int byteLength = Encoding.Default.GetByteCount(value);

            try
            {
                string table = "DUAL";
                if (DBType.ToUpper() == "GAUSS")
                {
                    table = "SYS_DUMMY";
                }

                DataSet ds = base.Query(
                    string.Format(@" SELECT LENGTHB('{0}') AS BYTE_LENGTH 
                                       FROM " + table, value));

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    string trimmedValue = ds.Tables[0].Rows[0]["BYTE_LENGTH"].ToString().Trim();
                    if (!string.IsNullOrEmpty(trimmedValue))
                    {
                        byteLength = Convert.ToInt32(trimmedValue);
                    }
                }

            }
            catch { }

            return byteLength;
        }

        #endregion


    }
}
