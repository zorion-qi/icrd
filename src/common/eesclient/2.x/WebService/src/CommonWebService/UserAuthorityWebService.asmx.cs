using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Web.Services;
using System.ComponentModel;
using System.Text;
using BISTel.Common.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.SQLHandler;

namespace BISTel.PeakPerformance.Web.CommonWebService
{
    /// <summary>
    /// UserAuthorityWebService의 요약 설명입니다.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class UserAuthorityWebService : WebService
    {
        #region definition of table

        private const string USER_MST_PP = "USER_MST_PP";
        private const string USER_GROUP_MST_PP = "USER_GROUP_MST_PP";
        private const string USER_GROUP_LINK_MST_PP = "USER_GROUP_LINK_MST_PP";
        private const string USER_ABLE_ITEM_MST_PP = "USER_ABLE_ITEM_MST_PP";

        private const string LOG_FILE = "USER_AUTHORITY";

        private const string DEFAULT_DB_NAME = "DEFAULT";

        #endregion


        /// <summary>
        /// USER_ABLE_ITEM_MST_PP 테이블에서 특정 TYPE의 ITEM을 조회한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="type">ITEM에 정의된 TYPE값</param>
        /// <returns>ITEM 목록 DataSet을 반환</returns>
        /// <remarks>
        /// DataSet은 테이블에 다음과 같은 필드를 포함한다.
        ///     RAWID - rawid 값
        ///     TYPE - item type  
        ///     ITEM_NAME - item name
        ///     ITEM_VALUE - item value
        ///     DESCRIPTION - item description
        ///     CREATE_BY - item creator
        ///     CREATE_DTTS - item create time
        /// </remarks>
        [WebMethod]
        public DataSet GetBaseDatas(string dbName, string type)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            try
            {
                LinkedList whereField = new LinkedList();

                whereField.Add(":TYPE", type);

                ds = sqlHandler.Query("SELECT RAWID,TYPE,ITEM_NAME,ITEM_VALUE,DESCRIPTION,(SELECT USER_NAME FROM USER_MST_PP WHERE RAWID=ITEM.CREATE_BY) CREATE_BY,CREATE_DTTS  FROM " + USER_ABLE_ITEM_MST_PP + " ITEM WHERE TYPE=:TYPE ", whereField);

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// USER_ABLE_ITEM_MST_PP 테이블에서 TYPE, RAWID, ITEMNAME 등을 이용하여 ITEM을 조회한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="type">ITEM에 정의된 TYPE값</param>
        /// <param name="rawID">ITEM RAWID값</param>
        /// <param name="itemName">ITEM NAME값</param>
        /// <returns>ITEM 목록 DataSet을 반환</returns>
        /// <remarks>
        /// DataSet은 테이블에 다음과 같은 필드를 포함한다.
        ///     RAWID - rawid 값
        ///     TYPE - item type  
        ///     ITEM_NAME - item name
        ///     ITEM_VALUE - item value
        ///     DESCRIPTION - item description
        ///     CREATE_BY - item creator
        ///     CREATE_DTTS - item create time
        /// </remarks>
        [WebMethod]
        public DataSet GetBaseDataInfo(string dbName, string type, string rawID, string itemName)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            try
            {
                LinkedList whereField = new LinkedList();
                whereField.Add(":TYPE", type);

                string sWhere = " WHERE TYPE=:TYPE ";

                if (rawID.Length > 0)
                {
                    whereField.Add(":RAWID", rawID);
                    sWhere += " AND RAWID=:RAWID ";
                }
                if (itemName.Length > 0)
                {
                    whereField.Add(":ITEM_NAME", itemName);
                    sWhere += " AND ITEM_NAME=:ITEM_NAME ";
                }

                ds = sqlHandler.Query("SELECT  RAWID,TYPE,ITEM_NAME,DESCRIPTION, ITEM_VALUE,CREATE_BY,CREATE_DTTS,LAST_UPDATE_BY,LAST_UPDATE_DTTS  FROM " + USER_ABLE_ITEM_MST_PP + sWhere, whereField);

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }

            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// USER_ABLE_ITEM_MST_PP 테이블에서 ITEM을 저장한다. 
        /// RAWID가 입력되었다면 기존 ITEM을 업데이트하고 입력되지 않았다면 ITEM을 추가합니다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="userID">저장하는 사용자의 아이디</param>
        /// <param name="rawID">ITEM RAWID값</param>
        /// <param name="type">ITEM에 정의된 TYPE값</param>
        /// <param name="itemName">ITEM NAME값</param>
        /// <param name="itemValue">ITEM VALUE값</param>
        /// <param name="description">ITEM 설명값</param>
        /// <returns>수행 결과 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RESULT_SUCCEED - 값이 1이면 성고, 0이면 실패
        ///     RESULT_MSGID - 메시지 아이디;
        ///     RESULT_MSG - 수행결과가 0일때 즉, 실패일 경우 그 메시지;
        ///     RESULT_BOOLEAN - 수행결과에 대한 Bool 값;
        ///     RESULT_DATETIME - 수행시간;
        ///     RESULT_DOUBLE - 수행결과에 대한 Duble 값
        ///     RESULT_INT - 수행결과에 대한 Int값
        ///     RESULT_STRING - 수행결과에 대한 String값 실패이면 string.Empty
        /// </remarks>
        [WebMethod]
        public DataSet SaveBaseData(string dbName, string userID, string rawID, string type, string itemName, string itemValue, string description)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            sqlHandler.BeginTrans();

            DataSet ds = new DataSet();

            try
            {
                if (rawID.Length > 0)
                {

                    if (type == "P")
                    {

                        DataSet dsItems = sqlHandler.Query("SELECT  RAWID,TYPE,ITEM_NAME,ITEM_VALUE,CREATE_BY,CREATE_DTTS,LAST_UPDATE_BY,LAST_UPDATE_DTTS  FROM USER_ABLE_ITEM_MST_PP WHERE TYPE='P' ");
                        if (sqlHandler.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                            sqlHandler.RollBack();
                            sqlHandler.Close();
                            return ds;
                        }
                        else if (dsItems.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsItems.Tables[0].Rows.Count; i++)
                            {
                                if (dsItems.Tables[0].Rows[i]["ITEM_VALUE"].ToString() == itemValue && dsItems.Tables[0].Rows[i]["RAWID"].ToString() != rawID)
                                {
                                    DSUtil.SetResult(ds, 0, "", "Already exist property");
                                    sqlHandler.RollBack();
                                    sqlHandler.Close();
                                    return ds;
                                }
                            }
                        }
                    }


                    LinkedList fieldData = new LinkedList();

                    fieldData.Add("ITEM_NAME", itemName);
                    fieldData.Add("ITEM_VALUE", itemValue);
                    fieldData.Add("DESCRIPTION", description);

                    LinkedList whereField = new LinkedList();
                    whereField.Add(":RAWID", rawID);
                    sqlHandler.Update(USER_ABLE_ITEM_MST_PP, fieldData, " WHERE RAWID=:RAWID", whereField);

                    if (sqlHandler.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                        sqlHandler.RollBack();
                        sqlHandler.Close();
                        return ds;
                    }
                }
                else
                {
                    //string sequence = GetSequence("USER_AUTHORITYBASEDATA", 1, sqlHandler)[0].ToString();
                    ////					string strTime=DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    //string strTime = "@CMD_TO_CHAR(SYSDATE,'YYYY-MM-DD HH24:MI:SS')";

                    if (type == "P")
                    {

                        DataSet dsItems = sqlHandler.Query("SELECT  RAWID,TYPE,ITEM_NAME,ITEM_VALUE,CREATE_BY,CREATE_DTTS,LAST_UPDATE_BY,LAST_UPDATE_DTTS  FROM USER_ABLE_ITEM_MST_PP WHERE TYPE='P' ");
                        if (sqlHandler.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                            sqlHandler.RollBack();
                            sqlHandler.Close();
                            return ds;
                        }
                        else if (dsItems.Tables[0].Rows.Count > 0)
                        {
                            for (int i = 0; i < dsItems.Tables[0].Rows.Count; i++)
                            {
                                if (dsItems.Tables[0].Rows[i]["ITEM_VALUE"].ToString() == itemValue)
                                {
                                    DSUtil.SetResult(ds, 0, "", "Already exist property");
                                    sqlHandler.RollBack();
                                    sqlHandler.Close();
                                    return ds;
                                }
                            }
                        }
                    }

                    LinkedList fieldData = new LinkedList();

                    fieldData.Add("RAWID+SEQ_" + USER_ABLE_ITEM_MST_PP + ".NEXTVAL", "");
                    fieldData.Add("TYPE", type);
                    fieldData.Add("ITEM_NAME", itemName);

                    if (itemValue.Length > 0)
                    {
                        fieldData.Add("ITEM_VALUE", itemValue);
                    }

                    fieldData.Add("CREATE_BY", GetUserRawID(dbName, userID));
                    fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
                    //					fieldData.Add("CREATETIME","@CMD_SYSDATE");
                    fieldData.Add("DESCRIPTION", description);

                    sqlHandler.Insert(USER_ABLE_ITEM_MST_PP, fieldData);

                    if (sqlHandler.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                        sqlHandler.RollBack();
                        sqlHandler.Close();
                        return ds;
                    }
                }

                sqlHandler.Commit();

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception err)
            {
                sqlHandler.RollBack();

                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// USER_ABLE_ITEM_MST_PP 테이블에서 ITEM을 삭제한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="userID">삭제하는 사용자 아이디</param>
        /// <param name="rawID">삭제하려는 ITEM의 RAWID</param>
        /// <returns>수행 결과 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RESULT_SUCCEED - 값이 1이면 성고, 0이면 실패
        ///     RESULT_MSGID - 메시지 아이디;
        ///     RESULT_MSG - 수행결과가 0일때 즉, 실패일 경우 그 메시지;
        ///     RESULT_BOOLEAN - 수행결과에 대한 Bool 값;
        ///     RESULT_DATETIME - 수행시간;
        ///     RESULT_DOUBLE - 수행결과에 대한 Duble 값
        ///     RESULT_INT - 수행결과에 대한 Int값
        ///     RESULT_STRING - 수행결과에 대한 String값 실패이면 string.Empty
        /// </remarks>
        [WebMethod]
        public DataSet DeleteBaseData(string dbName, string userID, string rawID)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            sqlHandler.BeginTrans();

            DataSet ds = new DataSet();
            LinkedList whereFieldData = new LinkedList();

            try
            {
                whereFieldData.Add("RAWID", rawID);

                sqlHandler.Delete(USER_ABLE_ITEM_MST_PP, "WHERE RAWID=:RAWID", whereFieldData);

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                    sqlHandler.RollBack();
                    sqlHandler.Close();
                    return ds;
                }

                sqlHandler.Commit();

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception err)
            {
                sqlHandler.RollBack();

                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 등록된 모든 권한그룹에 대한 정보를 목록으로 구한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <returns>권한그룹 목록을 가진 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RAWID - 권한그룹의 RAWID
        ///     GROUP_ID - 권한그룹의 그룹아이디
        ///     FUNCTIONS - 권한그룹의 권한 XML
        ///     CHILD_GROUP_RAWID - 자식권한그룹의 RAWID
        ///     DESCRIPTION - 권한그룹 설명
        ///     CREATE_BY - 권한그룹을 생성한 사용자 아이디
        ///     CREATE_DTTS - 권한그룹을 생성한 날짜
        ///     LAST_UPDATE_DTTS - 권한그룹을 수정한 사용자 아이디
        ///     LAST_UPDATE_BY - 권한그룹을 수정한 날짜
        /// </remarks>
        [WebMethod]
        public DataSet GetGroups(string dbName)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            try
            {
                ds = sqlHandler.Query("SELECT  RAWID ,GROUP_ID,FUNCTIONS,CHILD_GROUP_RAWID,DESCRIPTION,CREATE_BY,CREATE_DTTS,LAST_UPDATE_DTTS,LAST_UPDATE_BY FROM " + USER_GROUP_MST_PP, new LinkedList());

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 특정 권한그룹아이디를 이용하여 해당 권한그룹의 정보를 구한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="groupID">권한그룹의 그룹아이디</param>
        /// <returns>권한그룹 정보를 가진 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RAWID - 권한그룹의 RAWID
        ///     GROUP_ID - 권한그룹의 그룹아이디
        ///     FUNCTIONS - 권한그룹의 권한 XML
        ///     CHILD_GROUP_RAWID - 자식권한그룹의 RAWID
        ///     DESCRIPTION - 권한그룹 설명
        ///     CREATE_BY - 권한그룹을 생성한 사용자 아이디
        ///     CREATE_DTTS - 권한그룹을 생성한 날짜
        ///     LAST_UPDATE_DTTS - 권한그룹을 수정한 사용자 아이디
        ///     LAST_UPDATE_BY - 권한그룹을 수정한 날짜
        /// </remarks>
        [WebMethod]
        public DataSet GetGroupInfo(string dbName, string groupID)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            try
            {
                const string query = "SELECT RAWID, GROUP_ID, FUNCTIONS, CHILD_GROUP_RAWID, DESCRIPTION, CREATE_BY, CREATE_DTTS, LAST_UPDATE_DTTS, LAST_UPDATE_BY FROM USER_GROUP_MST_PP WHERE GROUP_ID=:GROUP_ID";
                ds = sqlHandler.Query(SQLHandler.TranslateQuery(sqlHandler, query) , new LinkedList("GROUP_ID", groupID));

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 입력된 그룹정보를 이용하여 권한그룹을 저장한다. 
        /// RAWID가 입력되었다면 기존 권한그룹을 업데이트하고 입력되지 않았다면 권한그룹을 추가합니다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="user_RawID">저장하는 사용자의 RAWID</param>
        /// <param name="rawID">권한그룹 RAWID</param>
        /// <param name="groupID">권한그룹 아이디</param>
        /// <param name="functions">권한그룹의 권한 XML</param>
        /// <param name="description">권한그룹의 설명</param>
        /// <returns>수행 결과 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RESULT_SUCCEED - 값이 1이면 성고, 0이면 실패
        ///     RESULT_MSGID - 메시지 아이디;
        ///     RESULT_MSG - 수행결과가 0일때 즉, 실패일 경우 그 메시지;
        ///     RESULT_BOOLEAN - 수행결과에 대한 Bool 값;
        ///     RESULT_DATETIME - 수행시간;
        ///     RESULT_DOUBLE - 수행결과에 대한 Duble 값
        ///     RESULT_INT - 수행결과에 대한 Int값
        ///     RESULT_STRING - 수행결과에 대한 String값 실패이면 string.Empty
        /// </remarks>
        [WebMethod]
        public DataSet SaveGroup(string dbName, string user_RawID, string rawID, string groupID, string functions, string description)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            sqlHandler.BeginTrans();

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

                    sqlHandler.Update(USER_GROUP_MST_PP, fieldData,
                                      SQLHandler.TranslateQuery(sqlHandler, "WHERE RAWID=:RAWID"),
                                      new LinkedList("RAWID", rawID));

                    if (sqlHandler.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                        sqlHandler.RollBack();
                        sqlHandler.Close();
                        return ds;
                    }
                }
                else
                {
                    LinkedList fieldData = new LinkedList();
                    fieldData.Add("RAWID", new CommonWebService().GetSequence("SEQ_USER_GROUP_MST_PP"));
                    fieldData.Add("GROUP_ID", groupID);
                    fieldData.Add("CREATE_BY", GetUserRawID(dbName, user_RawID));
                    fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
                    fieldData.Add("FUNCTIONS", functions);
                    fieldData.Add("DESCRIPTION", description);

                    sqlHandler.Insert(USER_GROUP_MST_PP, fieldData);

                    if (sqlHandler.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                        sqlHandler.RollBack();
                        sqlHandler.Close();
                        return ds;
                    }
                }

                sqlHandler.Commit();

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception err)
            {
                sqlHandler.RollBack();

                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 권한그룹을 삭제한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="userID">권한그룹을 삭제하는 사용자 아이디</param>
        /// <param name="rawID">권한그룹 RAWID</param>
        /// <returns>수행 결과 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RESULT_SUCCEED - 값이 1이면 성고, 0이면 실패
        ///     RESULT_MSGID - 메시지 아이디;
        ///     RESULT_MSG - 수행결과가 0일때 즉, 실패일 경우 그 메시지;
        ///     RESULT_BOOLEAN - 수행결과에 대한 Bool 값;
        ///     RESULT_DATETIME - 수행시간;
        ///     RESULT_DOUBLE - 수행결과에 대한 Duble 값
        ///     RESULT_INT - 수행결과에 대한 Int값
        ///     RESULT_STRING - 수행결과에 대한 String값 실패이면 string.Empty
        /// </remarks>
        [WebMethod]
        public DataSet DeleteGroup(string dbName, string userID, string rawID)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            sqlHandler.BeginTrans();

            DataSet ds = new DataSet();

            try
            {
                sqlHandler.Delete(USER_GROUP_MST_PP, SQLHandler.TranslateQuery(sqlHandler, " WHERE RAWID=:RAWID"), new LinkedList("RAWID", rawID));

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                    sqlHandler.RollBack();
                    sqlHandler.Close();
                    return ds;
                }

                sqlHandler.Commit();

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception err)
            {
                sqlHandler.RollBack();

                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }


        /// <summary>
        /// 등록된 모든 사용자에 대한 정보를 목록으로 구한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <returns>사용자정보 목록을 가진 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RAWID - 사용자 RAWID
        ///     AREA - 사용자가 속한 AREA
        ///     LINE -  사용자가 속한 LINE
        ///     USER_ID - 사용자 아이디
        ///     USER_NAME - 사용자 이름
        ///     PASSWORD - 사용자 로그인 패스워드
        ///     DESCRIPTION - 설명
        ///     CREATE_BY - 사용자를 생성한 관리자(사용자) 아이디
        ///     CREATE_DTTS - 사용자를 생성한 날짜
        ///     LAST_UPDATE_BY - 사용자 정보를 수정한 관리자(사용자) 아이디
        ///     LAST_UPDATE_DTTS - 사용자 정보를 수정한 날짜
        ///     EMAILADDRESS - 사용자 이메일 주소
        /// </remarks>
        [WebMethod]
        public DataSet GetUsers(string dbName)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();
            try
            {
                StringBuilder sb = new StringBuilder();

                //sb.Append("SELECT (SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='AREA' AND CODE=UM.AREA_CD) AREA, UM.RAWID,UM.LINE,UM.USER_ID,UM.USER_NAME,UM.PASSWORD,UM.DESCRIPTION,UM.CREATE_BY,UM.CREATE_DTTS,UM.LAST_UPDATE_DTTS,UM.LAST_UPDATE_BY,UM.EMAILADDRESS,GL.*,UG.* FROM " + USER_MST_PP + " UM ");
                //sb.Append("LEFT OUTER JOIN " + USER_GROUP_LINK_MST_PP + " GL ON UM.USER_ID=GL.USER_ID ");
                //sb.Append("LEFT OUTER JOIN " + USER_GROUP_MST_PP + " UG ON GL.USER_GROUP_RAWID = UG.RAWID ");
                //sb.Append("ORDER BY UM.USER_ID ");

                //sb.Append("SELECT * ");
                //sb.Append("FROM USER_INFO UI,USER_INFO_GROUP_LINK UIGL,USER_GROUP UG ");
                //sb.Append("WHERE UI.USER_INFO_INDEX = UIGL.USER_INFO_INDEX(+) ");
                //sb.Append("AND UIGL.USER_GROUP_INDEX=UG.USER_GROUP_INDEX(+) ");
                //sb.Append("ORDER BY UI.USER_INFO_INDEX ");


                ds = sqlHandler.Query(sb.ToString(), new LinkedList());

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbName"></param>
        /// <param name="sUserID"></param>
        /// <returns></returns>
        [WebMethod]
        [ObsoleteAttribute("This method has been deprecated.")]
        public DataSet GetChkUsers(string dbName, string sUserID)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            LinkedList whereFieldData = new LinkedList();
            DataSet ds = new DataSet();
            try
            {
                StringBuilder sb = new StringBuilder();

                //sb.Append("SELECT (SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='AREA' AND CODE=UM.AREA_CD) AREA, UM.RAWID,UM.LINE,UM.USER_ID,UM.USER_NAME,UM.PASSWORD,UM.DESCRIPTION,UM.CREATE_BY,UM.CREATE_DTTS,UM.LAST_UPDATE_DTTS,UM.LAST_UPDATE_BY,UM.EMAILADDRESS,GL.*,UG.* FROM " + USER_MST_PP + " UM ");
                //sb.Append("LEFT OUTER JOIN " + USER_GROUP_LINK_MST_PP + " GL ON UM.USER_ID=GL.USER_ID ");
                //sb.Append("LEFT OUTER JOIN " + USER_GROUP_MST_PP + " UG ON GL.USER_GROUP_RAWID = UG.RAWID ");
                //sb.Append("ORDER BY UM.USER_ID ");

                //sb.Append("SELECT * ");
                //sb.Append("FROM USER_INFO UI,USER_INFO_GROUP_LINK UIGL,USER_GROUP UG ");
                //sb.Append("WHERE UI.USER_INFO_INDEX = UIGL.USER_INFO_INDEX(+) ");
                //sb.Append("AND UIGL.USER_GROUP_INDEX=UG.USER_GROUP_INDEX(+) ");
                //sb.Append("ORDER BY UI.USER_INFO_INDEX ");

                sb.Append("SELECT USER_NAME FROM USER_MST_PP ");

                whereFieldData.Add("USERID", sUserID);

                ds = sqlHandler.Query(sb + " Where User_ID=:USERID", whereFieldData);

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 사용자 RAWID 혹은 아이디를 이용하여 사용자 정보를 구한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="rawID">사용자 RAWID</param>
        /// <param name="userID">사용자 아이디</param>
        /// <returns>사용자정보를 가진 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///		RAWID - 사용자 RAWID
        ///		LOCATION_RAWID - 사용자가 속한 LOCATION(SITE -  FAB -  LINE)의 LOCATION RAWID
        ///		USER_ID - 사용자 아이디
        ///		USER_NAME - 사용자 이름
        ///		PASSWORD - 사용자 로그인 암호
        ///		AREA_RAWID - 사용자가 속한 AREA RAWID
        ///		EMAILADDRESS - 사용자 이메일
        ///		DESCRIPTION - 설명
        ///		CREATE_BY - 사용자를 생성한 관리자(사용자)의 아이디
        ///		CREATE_DTTS - 사용자를 생성한 날짜
        ///		LAST_UPDATE_DTTS - 사용자를 수정한 날짜
        ///		LAST_UPDATE_BY - 사용자를 수정한 관리자(사용자)의 아이디
        ///		PASSWORD_CH_DTTS - 사용자의 암호를 변경한 날짜
        ///		DEPARTMENT - 사용자가 속한 부서
        ///		PHONE_NO - 사용자 전화번호
        ///		PAGER_NO - 사용자 삐삐번호
        ///		TITLE - 사용자 직함
        ///		RESPONSIBILITIES - 사용자 직책
        ///		CONDITION - 사용자가 가진 권한그룹을 적용할 조건(SITE:FAB:LINE:AREA)
        ///		GROUP_ID - 사용자가 가진 권한그룹 아이디
        ///		FUNCTIONS - 사용자가 가진 권한그룹을 나타내는 권한 XML
        ///		SITE - 사용자가 속한 SITE
        ///		LINE - 사용자가 속한 LINE
        /// </remarks>
        [WebMethod]
        public DataSet GetUserInfo(string dbName, string rawID, string userID)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            try
            {
                LinkedList whereFieldData = new LinkedList();

                string sWhere = "";

                if (rawID.Length > 0)
                {
                    sWhere = " AND UM.RAWID = :RAWID ";
                    whereFieldData.Add("RAWID", rawID);
                }
                if (string.IsNullOrEmpty(rawID) && userID.Length > 0)
                {
                    sWhere = " AND UM.USER_ID = :USER_ID";
                    whereFieldData.Add("USER_ID", userID);
                }

                string query = "SELECT  UM.RAWID, UM.LOCATION_RAWID, UM.USER_ID, UM.USER_NAME, UM.PASSWORD, UM.AREA_RAWID, "
                               + " UM.EMAILADDRESS, UM.DESCRIPTION, UM.CREATE_BY, UM.CREATE_DTTS, UM.LAST_UPDATE_DTTS, UM.LAST_UPDATE_BY, UM.PASSWORD_CH_DTTS, "
                               + " UM.DEPARTMENT, UM.PHONE_NO, UM.PAGER_NO, UM.TITLE, UM.RESPONSIBILITIES, "
                               + " UL.RAWID USER_INFO_GROUP_LINK_INDEX, UL.CONDITION,UL.CREATE_BY,UL.START_DTTS,UL.END_DTTS,UL.MODIFY_BY, "
                               + " UG.RAWID USER_GROUP_INDEX,UG.GROUP_ID,UG.FUNCTIONS, UG.DESCRIPTION,UG.CREATE_BY,UG.CREATE_DTTS,UG.LAST_UPDATE_DTTS,UG.LAST_UPDATE_BY, "
                               + " LM.SITE, LM.LINE "
                               + " FROM  USER_MST_PP UM, USER_GROUP_LINK_MST_PP UL, USER_COND_GROUPSET_MST_PP GSM, USER_GROUP_MST_PP UG, LOCATION_MST_PP LM "
                               + " WHERE UL.USER_RAWID = UM.RAWID AND UL.END_DTTS > SYSTIMESTAMP AND GSM.USER_COND_RAWID = UL.RAWID AND GSM.GROUP_RAWID = UG.RAWID "
                               + " AND GSM.END_DTTS > SYSTIMESTAMP AND UM.LOCATION_RAWID = LM.RAWID(+) ";

                query += sWhere;

                ds = sqlHandler.Query(query, whereFieldData);


                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }

            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        [WebMethod]
        public DataSet getUserCount(string sGroupRawID)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Admin"));
            Common.Data.Server.Admin serverAdmin = (Common.Data.Server.Admin)BizFactory.GetInstance("BISTel.Common.Data.Server.Admin", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", serverAdmin.GetType().FullName));

            //Common.Data.Server.Admin serverAdmin = new BISTel.Common.Data.Server.Admin();

            return serverAdmin.getUserCount(sGroupRawID); ;

        }
        /// <summary>
        /// 입력된 사용자 정보를 이용하여 사용자를 저장한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="SaveUserID">저장하는 사용자의 아이디</param>
        /// <param name="rawID">저장할 사용자의 RAWID</param>
        /// <param name="userID">저장할 사용자 아이디</param>
        /// <param name="userName">저장할 사용자 이름</param>
        /// <param name="password">저장할 사용자 로그인 암호</param>
        /// <param name="site">저장할 사용자가 속한 SITE</param>
        /// <param name="line">저장할 사용자가 속한 LINE</param>
        /// <param name="areaRawID">저장할 사용자가 속한 AREA RAWID</param>
        /// <param name="eMail">저장할 사용자 이메일</param>
        /// <param name="department">저장할 사용자가 속한 부서</param>
        /// <param name="phone_no">저장할 사용자 전화번호</param>
        /// <param name="pager_no">저장할 사용자 삐삐 번호</param>
        /// <param name="title">저장할 사용자의 직함</param>
        /// <param name="responsibilities">저장할 사용자의 직책</param>
        /// <param name="description">저장할 사용자에 대한 설명</param>
        /// <param name="userGroupLinkRawID">저장할 사용자가 가진 권한그룹 조건리스트의 RAWID 리스트</param>
        /// <param name="userGroupRawID">저장할 사용자가 가질 권한그룹에 대한 GROUP RAWID 리스트</param>
        /// <param name="condition">저장할 사용자가 가질 권한그룹에 대해 적용할 조건 리스트</param>
        /// <returns>수행 결과 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RESULT_SUCCEED - 값이 1이면 성고, 0이면 실패
        ///     RESULT_MSGID - 메시지 아이디;
        ///     RESULT_MSG - 수행결과가 0일때 즉, 실패일 경우 그 메시지;
        ///     RESULT_BOOLEAN - 수행결과에 대한 Bool 값;
        ///     RESULT_DATETIME - 수행시간;
        ///     RESULT_DOUBLE - 수행결과에 대한 Duble 값
        ///     RESULT_INT - 수행결과에 대한 Int값
        ///     RESULT_STRING - 수행결과에 대한 String값 실패이면 string.Empty
        /// </remarks>
        /// 
        [WebMethod]
        public DataSet SaveUser(string dbName, string SaveUserID, string rawID, string userID, string userName, string password, string site, string line, string areaRawID, string eMail,string department,string phone_no,string pager_no,string title,string responsibilities, string description,
            string[] userGroupLinkRawID, string[] userGroupRawID, string[] condition)
        {
            string locationRawID = string.Empty;

            SQLHandler sqlHandler = new SQLHandler(dbName);
            sqlHandler.BeginTrans();

            DataSet ds = new DataSet();

            try
            {
                LinkedList paramlist = new LinkedList();
                paramlist.Add("SITE", site);
                paramlist.Add("LINE", line);
                DataSet locDs = sqlHandler.Query("SELECT RAWID FROM LOCATION_MST_PP WHERE SITE = :SITE AND LINE = :LINE", paramlist);
                if (locDs.Tables[0].Rows.Count > 0)
                {
                    locationRawID = locDs.Tables[0].Rows[0][0].ToString();
                }

                if (rawID.Length > 0)
                {
                    LinkedList whereFieldData = new LinkedList();
                    whereFieldData.Add(":RAWID", rawID);
                    sqlHandler.Delete(USER_GROUP_LINK_MST_PP, "WHERE USER_RAWID=:RAWID", whereFieldData);

                    if (sqlHandler.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                        sqlHandler.RollBack();
                        sqlHandler.Close();
                        return ds;
                    }

                    LinkedList fieldData = new LinkedList();
                    fieldData.Add("USER_ID", userID);
                    fieldData.Add("USER_NAME", userName);
                    fieldData.Add("PASSWORD", password);
                    fieldData.Add("PASSWORD_CH_DTTS+SYSDATE", "");
                    fieldData.Add("LOCATION_RAWID", locationRawID);
                    fieldData.Add("AREA_RAWID", areaRawID);
                    fieldData.Add("EMAILADDRESS", eMail);
                    fieldData.Add("DEPARTMENT", department);
                    fieldData.Add("PHONE_NO", phone_no);
                    fieldData.Add("PAGER_NO", pager_no);
                    fieldData.Add("TITLE", title);
                    fieldData.Add("RESPONSIBILITIES", responsibilities);
                    fieldData.Add("DESCRIPTION", description);


                    whereFieldData = new LinkedList();
                    whereFieldData.Add(":RAWID", rawID);

                    sqlHandler.Update(USER_MST_PP, fieldData, "WHERE RAWID=:RAWID", whereFieldData);

                    if (sqlHandler.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                        sqlHandler.RollBack();
                        sqlHandler.Close();
                        return ds;
                    }

                    for (int i = 0; i < userGroupRawID.Length; i++)
                    {
                        fieldData = new LinkedList();

                        if (userGroupLinkRawID[i].Length > 0) //수정
                        {
                            fieldData.Add("RAWID", userGroupLinkRawID[i]);
                        }
                        else //추가
                        {
                            fieldData.Add("RAWID+SEQ_" + USER_GROUP_LINK_MST_PP + ".NEXTVAL", "");
                        }

                        fieldData.Add("USER_RAWID", rawID);
                        fieldData.Add("USER_GROUP_RAWID", userGroupRawID[i]);
                        fieldData.Add("CONDITION", condition[i]);

                        sqlHandler.Insert(USER_GROUP_LINK_MST_PP, fieldData);

                        if (sqlHandler.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                            sqlHandler.RollBack();
                            sqlHandler.Close();
                            return ds;
                        }
                    }
                }
                else
                {
                    LinkedList fieldData = new LinkedList();
                    fieldData.Add("RAWID+SEQ_" + USER_MST_PP + ".NEXTVAL", "");
                    fieldData.Add("USER_ID", userID);
                    fieldData.Add("USER_NAME", userName);
                    fieldData.Add("PASSWORD", password);
                    fieldData.Add("PASSWORD_CH_DTTS+SYSDATE", "");
                    fieldData.Add("LOCATION_RAWID", locationRawID);
                    fieldData.Add("AREA_RAWID", areaRawID);
                    fieldData.Add("EMAILADDRESS", eMail);
                    fieldData.Add("DEPARTMENT", department);
                    fieldData.Add("PHONE_NO", phone_no);
                    fieldData.Add("PAGER_NO", pager_no);
                    fieldData.Add("TITLE", title);
                    fieldData.Add("RESPONSIBILITIES", responsibilities);
                    fieldData.Add("DESCRIPTION", description);
                    sqlHandler.Insert(USER_MST_PP, fieldData);

                    if (sqlHandler.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                        sqlHandler.RollBack();
                        sqlHandler.Close();
                        return ds;
                    }

                    for (int i = 0; i < userGroupRawID.Length; i++)
                    {
                        fieldData = new LinkedList();
                        fieldData.Add("RAWID+SEQ_" + USER_GROUP_LINK_MST_PP + ".NEXTVAL", "");
                        fieldData.Add("USER_RAWID+(select RAWID FROM " + USER_MST_PP + " WHERE USER_ID = '" + userID + "')", "");
                        fieldData.Add("USER_GROUP_RAWID", userGroupRawID[i]);
                        fieldData.Add("CONDITION", condition[i]);

                        sqlHandler.Insert(USER_GROUP_LINK_MST_PP, fieldData);

                        if (sqlHandler.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                            sqlHandler.RollBack();
                            sqlHandler.Close();
                            return ds;
                        }
                    }
                }

                sqlHandler.Commit();

                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception err)
            {
                sqlHandler.RollBack();

                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 새로운 사용자를 추가한다.
        /// </summary>
        /// <param name="creatorID">추가하는 사용자의 아이디</param>
        /// <param name="userID">추가되는 사용자의 아이디</param>
        /// <param name="userName">추가되는 사용자의 이름</param>
        /// <param name="password">추가되는 사용자의 패스워드(Base64로 인코됭 되어있어야 한다.)</param>
        /// <param name="site">추가되는 사용자가 속한 SITE</param>
        /// <param name="fab">추가되는 사용자가 속한 FAB</param>
        /// <param name="line">추가되는 사용자가 속한 LINE</param>
        /// <param name="area">추가되는 사용자가 속한 AREA</param>
        /// <param name="mail">추가되는 사용자의 메일주소</param>
        /// <param name="dept">추가되는 사용자의 부서명</param>
        /// <param name="phone">추가되는 사용자의 핸드폰번호</param>
        /// <param name="pager">추가되는 사용자의 삐삐번호</param>
        /// <param name="title">추가되는 사용자의 직함/param>
        /// <param name="responsibilities">?</param>
        /// <param name="description">설명</param>
        /// <param name="conditions">추가되는 사용자가 가진 권한그룹에 대한 조건목록</param>
        /// <param name="condGroupIDs">추가되는 사용자가 가진 권한그룹목록</param>
        /// <returns></returns>
        /// <remarks>
        /// conditions Array는 SITE:FAB:LINE:AREA 으로 구성된 문자열 목록으로 구성되며 
        /// 각각에 대해 모든 권한을 나타낼 때는 ALL을 사용한다. 예) ALL:ALL:ALL:ALL
        /// 또한 conditions 목록에는 동일한 조건이 있어서는 안된다.
        /// 
        /// condGroupIDs Array는 한 condition에 해당하는 권한그룹이 기술되며 콤마(,)를 사용하여 GROUP_ID를 기술할 수 있다.
        /// 예)ADMINS,GUEST,TESTGROUP
        /// conditions 목록과 condGroupIDs 목록의 갯수는 일치해야 한다.
        /// 
        /// 다음과 같은 항목에 대해 테스트 됨.
        /// 1. conditions와 condGroupIDs중 하나 혹은 모두가 null로 입력될 경우      - 적절한 Exception을 발생한다.
        /// 2. conditions와 condGroupIDs의 갯수가 0개일 경우                        - 적절한 Exception을 발생한다.
        /// 3. conditions와 condGroupIDs의 갯수가 일치하지 않을 경우                - 적절한 Exception을 발생한다.
        /// 4. Site, Fab, Line 중 일부가 틀려 location_rawid를 찾지 못할 경우       - 적절한 Exception을 발생한다.
        /// 5. Area 가 틀려 AreaRawID를 찾지 못할 경우                              - 적절한 Exception을 발생한다.
        /// 6. condGroupIDs에 존재하지 않는 GROUP_ID를 입력할 경우                  - 적절한 Exception을 발생한다.
        /// 7. userID가 중복될 경우                                                 - DB Key 중복 Exception이 발생한다.
        /// </remarks>
        [WebMethod]
        public DataSet CreateUser(string creatorID, string userID, string userName, string password, string site, string fab, string line, string area, string mail, string dept, string phone, string pager, string title, string responsibilities, string description, string[] conditions, string[] condGroupIDs)
        {
            SQLHandler sqlHandler = new SQLHandler(DEFAULT_DB_NAME);
            sqlHandler.BeginTrans();

            try
            {
                CheckUserInfoParam(sqlHandler, site, fab, line, area, conditions, condGroupIDs);

                string userRawID = InsertUser(sqlHandler, site, fab, line, area, userID, userName, password, mail, phone, pager, dept, title, responsibilities, description, creatorID);

                for (int i = 0, iend = conditions.Length; i < iend; i++ )
                {
                    string userCondRawID = InsertUserCondition(sqlHandler, creatorID, userRawID, conditions[i]);
                    InsertUserCondGroupSet(sqlHandler, userCondRawID, condGroupIDs[i]);
                }

                sqlHandler.Commit();
                return DSUtil.GetSuccessDs();
            }
            catch (Exception err)
            {
                sqlHandler.RollBack();
                return DSUtil.GetFailDs(err.ToString());
            }
            finally
            {
                sqlHandler.Close();
            }
        }

        /// <summary>
        /// 등록된 AREA 목록을 구한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="line">LINE 이름(사용되지 않음)</param>
        /// <returns>Area 정보를 가진 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RAWID - AREA RAWID
        ///     AREA - AREA 이름
        /// </remarks>
        [WebMethod]
        public DataSet GetAreaName(string dbName, string line)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            StringBuilder sb = new StringBuilder();
            LinkedList field = new LinkedList();
            sb.Append("SELECT RAWID,AREA FROM AREA_MST_PP  ORDER BY AREA ");

            try
            {
                ds = sqlHandler.Query(sb.ToString(), field);
                //ds = sqlHandler.Query(sb.ToString(), new LinkedList());

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 등록된 LOCATION 목록을 구한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <returns>Location 정보를 가진 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RAWID - LOCATION RAWID
        ///     SITE - SITE 이름
        ///     LINE - LINE 이름
        /// </remarks>
        [WebMethod]
        public DataSet GetLocation(string dbName)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            try
            {
                ds = sqlHandler.Query("SELECT RAWID, SITE, FAB, LINE FROM LOCATION_MST_PP", new LinkedList());

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 등록된 SITE 목록을 구한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <returns>Site 정보를 가진 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     SITE - SITE 이름
        ///     SITENAME - SITE 이름
        /// </remarks>
        [WebMethod]
        public DataSet GetSiteName(string dbName)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            try
            {
                ds = sqlHandler.Query("SELECT DISTINCT SITE, SITE AS SITENAME FROM LOCATION_MST_PP", new LinkedList());

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 등록된 LINE 목록을 구한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <returns>Line 정보를 가진 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     LINE - LINE 이름
        ///     LINENAME - LINE 이름
        /// </remarks>
        [WebMethod]
        public DataSet GetLineName(string dbName)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            try
            {
                ds = sqlHandler.Query("SELECT DISTINCT LINE, LINE AS LINENAME FROM LOCATION_MST_PP", new LinkedList());

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 등록된 그룹 이름목록을 구한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <returns>권한그룹 이름 정보를 가진 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     GROUPID - 권한그룹 아이디
        /// </remarks>
        [WebMethod]
        public DataSet GetGroupName(string dbName)
        {
            SQLHandler sqlHandler = new SQLHandler(dbName);
            DataSet ds = new DataSet();

            try
            {
                ds = sqlHandler.Query("SELECT GROUPID FROM " + USER_GROUP_MST_PP + " GROUP BY GROUPID", new LinkedList());

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }

            return ds;
        }

        /// <summary>
        /// 입력된 사용자 아이디를 이용하여 사용자를 삭제한다.
        /// </summary>
        /// <param name="userID">사용자 아이디</param>
        /// <returns>수행 결과 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RESULT_SUCCEED - 값이 1이면 성고, 0이면 실패
        ///     RESULT_MSGID - 메시지 아이디;
        ///     RESULT_MSG - 수행결과가 0일때 즉, 실패일 경우 그 메시지;
        ///     RESULT_BOOLEAN - 수행결과에 대한 Bool 값;
        ///     RESULT_DATETIME - 수행시간;
        ///     RESULT_DOUBLE - 수행결과에 대한 Duble 값
        ///     RESULT_INT - 수행결과에 대한 Int값
        ///     RESULT_STRING - 수행결과에 대한 String값 실패이면 string.Empty
        /// </remarks>
        [WebMethod]
        public DataSet DeleteUser(string userID)
        {
            SQLHandler sqlHandler = new SQLHandler(DEFAULT_DB_NAME);
            sqlHandler.BeginTrans();

            try
            {
                LinkedList fieldData = new LinkedList("USER_ID", userID);

                sqlHandler.Query("DELETE FROM USER_COND_GROUPSET_MST_PP WHERE USER_COND_RAWID IN (SELECT b.RAWID FROM USER_MST_PP a, USER_GROUP_LINK_MST_PP b WHERE b.USER_RAWID = a.RAWID AND a.USER_ID = :USER_ID)", fieldData);
                sqlHandler.Query("DELETE FROM USER_GROUP_LINK_MST_PP WHERE USER_RAWID IN (SELECT RAWID FROM USER_MST_PP WHERE USER_ID = :USER_ID)", fieldData);
                sqlHandler.Query("DELETE FROM USER_MST_PP WHERE USER_ID = :USER_ID", fieldData);

                sqlHandler.Commit();
                return DSUtil.GetSuccessDs();
            }
            catch (Exception err)
            {
                sqlHandler.RollBack();
                return DSUtil.GetFailDs(err.Message);
            }
            finally
            {
                sqlHandler.Close();
            }
        }


        /// <summary>
        /// 사용자의 로그인 암호를 수정한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="sUserRawID">수정할 사용자의 RAWID</param>
        /// <param name="sPassword">수정할 사용자 로그인 암호</param>
        /// <returns>수행 결과 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RESULT_SUCCEED - 값이 1이면 성고, 0이면 실패
        ///     RESULT_MSGID - 메시지 아이디;
        ///     RESULT_MSG - 수행결과가 0일때 즉, 실패일 경우 그 메시지;
        ///     RESULT_BOOLEAN - 수행결과에 대한 Bool 값;
        ///     RESULT_DATETIME - 수행시간;
        ///     RESULT_DOUBLE - 수행결과에 대한 Duble 값
        ///     RESULT_INT - 수행결과에 대한 Int값
        ///     RESULT_STRING - 수행결과에 대한 String값 실패이면 string.Empty
        /// </remarks>
        [WebMethod]
        public DataSet SaveChangePassword(string dbName, string sUserRawID, string sPassword)
        {
            var sqlHandler = new SQLHandler(dbName);
            var ds = new DataSet();

            try
            {
                var admin = new Common.Business.Server.Admin();
                ds = admin.SaveChangePassword(sqlHandler, dbName, sUserRawID, sPassword);

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            return ds;
        }

        /// <summary>
        /// 입력된 사용자 RAWID를 이용하여 해당 암호가 일치하는지 검사한다.
        /// </summary>
        /// <param name="dbName">Database연결정보에 해당하는 키이름</param>
        /// <param name="sUserRawID">암호를 검사할 사용자의 RAWID</param>
        /// <param name="sPassword">사용자의 암호</param>
        /// <returns>수행 결과 DataSet을 반환</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     RESULT_SUCCEED - 값이 1이면 성고, 0이면 실패
        ///     RESULT_MSGID - 메시지 아이디;
        ///     RESULT_MSG - 수행결과가 0일때 즉, 실패일 경우 그 메시지;
        ///     RESULT_BOOLEAN - 수행결과에 대한 Bool 값;
        ///     RESULT_DATETIME - 수행시간;
        ///     RESULT_DOUBLE - 수행결과에 대한 Duble 값
        ///     RESULT_INT - 수행결과에 대한 Int값
        ///     RESULT_STRING - 수행결과에 대한 String값 실패이면 string.Empty
        /// </remarks>
        [WebMethod]
        public DataSet GetCheckPassword(string dbName, string sUserRawID, string sPassword)
        {
            var sqlHandler = new SQLHandler(dbName);
            var ds = new DataSet();
            
            try
            {
                var admin = new Common.Business.Server.Admin();
                ds = admin.GetCheckPassword(sqlHandler, dbName, sUserRawID, sPassword);

                if (sqlHandler.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
                }
                else
                {
                    DSUtil.SetResult(ds, 1, "", "");
                }
            }
            catch (Exception err)
            {
                EESUtil.DebugLog(LOG_FILE, MethodBase.GetCurrentMethod().Name, err);
                DSUtil.SetResult(ds, 0, "", err.Message);
            }
            return ds;
        }

        /// <summary>
        /// CODE_MST_PP 테이블에서 CATEGORY가 'LINE'인 코드와 코드이름 목록을 구한다.
        /// </summary>
        /// <returns>수행결과 DataSet을 반환한다.</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     CODE - CODE 값
        ///     NAME - CODE NAME
        /// </remarks>
        [WebMethod]
        public DataSet GetLine()
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.GetLine();

            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }

        /// <summary>
        /// CODE_MST_PP 테이블에서 CATEGORY가 'AREA'인 코드와 코드이름 목록을 구한다.
        /// </summary>
        /// <returns>수행결과 DataSet을 반환한다.</returns>
        /// <remarks>
        /// 수행결과 DataSet은 테이블에 다음과 같은 정보를 갖는다.
        ///     CODE - CODE 값
        ///     NAME - CODE NAME
        /// </remarks>
        [WebMethod]
        public DataSet GetArea()
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.GetArea();

            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist APPROVAL_MST_PP
         */
        //[WebMethod]
        //public DataSet GetSDWTData()
        //{
        //    DataSet _ds = new DataSet();
        //    try
        //    {
        //        Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
        //        _ds = _Admin.GetSDWTData();
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }
        //    return _ds;

        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ds"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveSDWTData(DataSet ds, string userid)
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.SaveSDWTData(ds, userid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetSdwtType()
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.GetSdwtType();

            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetSDWT()
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.GetSDWT();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sdwt"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetEQPModelBySDWT(string sdwt)
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.GetEQPModelBySDWT(sdwt);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rawid"></param>
        /// <param name="eqp_model"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetForAssignEQP(string rawid, string eqp_model)
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.GetForAssignEQP(rawid, eqp_model);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rawid"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetAssignedEQP(string rawid)
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.GetAssignedEQP(rawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ds"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveCancelAssignEQP(DataSet ds, string userid)
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.SaveCancelAssignEQP(ds, userid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ds"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveAssignedEQP(DataSet ds, string userid)
        {
            DataSet _ds = new DataSet();
            try
            {
                Common.Business.Server.Admin _Admin = new Common.Business.Server.Admin();
                _ds = _Admin.SaveAssignEQP(ds, userid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        #region Private Method...
        /// <summary>
        /// 사용자 테이블에 사용자를 추가한다.
        /// </summary>
        /// <param name="sqlHandler"></param>
        /// <param name="site"></param>
        /// <param name="fab"></param>
        /// <param name="line"></param>
        /// <param name="area"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="mail"></param>
        /// <param name="phone"></param>
        /// <param name="pager"></param>
        /// <param name="dept"></param>
        /// <param name="title"></param>
        /// <param name="responsibilities"></param>
        /// <param name="description"></param>
        /// <param name="creatorID"></param>
        private static string InsertUser(SQLHandler sqlHandler, string site, string fab, string line, string area, string userID, string userName, string password, string mail, string phone, string pager, string dept, string title, string responsibilities, string description, string creatorID)
        {
            string userRawID = GetSequenceNextVal(sqlHandler, "SEQ_USER_MST_PP");
            const string insertQuery = " INSERT INTO USER_MST_PP (RAWID, USER_ID, USER_NAME, PASSWORD, PASSWORD_CH_DTTS, EMAILADDRESS, "
                                       + " PHONE_NO, PAGER_NO, DEPARTMENT, TITLE, RESPONSIBILITIES, DESCRIPTION, LOCATION_RAWID, AREA_RAWID, "
                                       + " CREATE_BY, CREATE_DTTS, LAST_UPDATE_BY, LAST_UPDATE_DTTS)"
                                       + " SELECT :RAWID, :USER_ID, :USER_NAME, :PASSWORD, SYSTIMESTAMP, :EMAIL, :PHONE, :PAGER, "
                                       + " :DEPT, :TITLE, :RESPONSIBILITIES, :DESCRIPTION, a.RAWID LOCATION_RAWID, b.RAWID AREA_RAWID, "
                                       + " :CREATE_BY, SYSTIMESTAMP, :UPDATE_BY, SYSTIMESTAMP "
                                       + " FROM LOCATION_MST_PP a, AREA_MST_PP b "
                                       + " WHERE a.SITE = :SITE AND a.FAB = :FAB AND a.LINE = :LINE AND b.AREA = :AREA";

            LinkedList fieldData = new LinkedList();
            fieldData.Add("RAWID", userRawID);
            fieldData.Add("USER_ID", userID);
            fieldData.Add("USER_NAME", userName);
            fieldData.Add("PASSWORD", password);
            fieldData.Add("EMAIL", mail);
            fieldData.Add("PHONE", phone);
            fieldData.Add("PAGER", pager);
            fieldData.Add("DEPT", dept);
            fieldData.Add("TITLE", title);
            fieldData.Add("RESPONSIBILITIES", responsibilities);
            fieldData.Add("DESCRIPTION", description);
            fieldData.Add("CREATE_BY", creatorID);
            fieldData.Add("UPDATE_BY", creatorID);
            fieldData.Add("SITE", site);
            fieldData.Add("FAB", fab);
            fieldData.Add("LINE", line);
            fieldData.Add("AREA", area);

            sqlHandler.Query(insertQuery, fieldData);

            return userRawID;
        }

        /// <summary>
        /// 사용자가 가진 권한그룹에 대한 조건(CONDITION)을 추가한다.
        /// </summary>
        /// <param name="sqlHandler"></param>
        /// <param name="creatorID"></param>
        /// <param name="userRawID"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        private static string InsertUserCondition(SQLHandler sqlHandler, string creatorID, string userRawID, string condition)
        {
            const string insertQuery = " INSERT INTO USER_GROUP_LINK_MST_PP(RAWID, USER_RAWID, CONDITION, CREATE_BY, START_DTTS, END_DTTS) "
                                       + " VALUES (:USER_COND_RAWID, :USER_RAWID, :CONDITION, :CREATE_BY, SYSTIMESTAMP, TO_DATE('9999:12:31 23:59:59', 'YYYY:MM:DD HH24:MI:SS'))";

            string userCondRawID = GetSequenceNextVal(sqlHandler, "SEQ_USER_GROUP_LINK_MST_PP");

            LinkedList fieldData = new LinkedList();
            fieldData.Add("USER_COND_RAWID", userCondRawID);
            fieldData.Add("USER_RAWID", userRawID);
            fieldData.Add("CONDITION", condition);
            fieldData.Add("CREATE_BY", creatorID);

            sqlHandler.Query(insertQuery, fieldData);

            return userCondRawID;
        }

        /// <summary>
        /// 사용자에 할당된 조건(CONDITION)에 권한그룹을 매핑(추가)한다.
        /// </summary>
        /// <param name="sqlHandler"></param>
        /// <param name="userCondRawID"></param>
        /// <param name="groupIDs">그룹 아이디 목록, GROUP_ID가 콤마(,)로 구분되어 있다.</param>
        private static void InsertUserCondGroupSet(SQLHandler sqlHandler, string userCondRawID, string groupIDs)
        {
            const string insertQuery =
                " INSERT INTO USER_COND_GROUPSET_MST_PP(RAWID, USER_COND_RAWID, GROUP_RAWID, START_DTTS, END_DTTS) "
                + " SELECT SEQ_USER_COND_GROUPSET_MST_PP.NEXTVAL , :USER_COND_RAWID, RAWID GROUP_RAWID, SYSTIMESTAMP, TO_DATE('9999:12:31 23:59:59', 'YYYY:MM:DD HH24:MI:SS')"
                + " FROM USER_GROUP_MST_PP WHERE GROUP_ID IN (@GROUP_IDs)";

            string groupIDStr = string.Empty;
            string[] groupIDArr = groupIDs.Split(',');
            foreach (string groupID in groupIDArr)
            {
                if (!groupID.Trim().Equals(string.Empty))
                    groupIDStr = "'" + groupID + "',";
            }

            if(groupIDStr.Length == 0)
                return;


            sqlHandler.Query(insertQuery.Replace("@GROUP_IDs", groupIDStr.Substring(0, groupIDStr.Length - 1)), new LinkedList("USER_COND_RAWID", userCondRawID));
        }

        #endregion

        #region ================ Util ==================
        /// <summary>
        /// 사용자를 추가할 때 입력된 값에 대해 적절한지 검사한다.
        /// </summary>
        /// <param name="sqlHandler"></param>
        /// <param name="site">Site 명</param>
        /// <param name="fab">Fab 명</param>
        /// <param name="line">Line 명</param>
        /// <param name="area">Area 명</param>
        /// <param name="conds">Condition Array</param>
        /// <param name="condGroupIDs">GroupIDs Array</param>
        /// <returns></returns>
        /// <exception cref="Exception"><c>Exception</c>.</exception>
        private static bool CheckUserInfoParam(SQLHandler sqlHandler, string site, string fab, string line, string area, ICollection<string> conds, ICollection<string> condGroupIDs)
        {
            if (conds == null || condGroupIDs == null)          // 1. conditions와 condGroupIDs중 하나 혹은 모두가 null로 입력될 경우
                throw new Exception("the conds or the condGroupIDs is null. It must be one or more condition or groupid.");
            if (conds.Count == 0 || condGroupIDs.Count == 0)    // 2. conditions와 condGroupIDs의 갯수가 0개일 경우
                throw new Exception("the conds or the condGroupIDs length is 0. It must be one or more condition or groupid.");
            if (conds.Count != condGroupIDs.Count)              // 3. conditions와 condGroupIDs의 갯수가 일치하지 않을 경우
                throw new Exception("the conds and the condGroupIDs are not the same length. It must be the same lenth.");

            GetLocationRawID(sqlHandler, site, fab, line);      // 4. Site, Fab, Line 중 일부가 틀려 location_rawid를 찾지 못할 경우
            GetAreaRawID(sqlHandler, area);                     // 5. Area 가 틀려 AreaRawID를 찾지 못할 경우

            List<string> groupIDList = new List<string>();
            foreach (string groupID in condGroupIDs)
            {
                string[] groupIDs = groupID.Split(',');
                foreach (string id in groupIDs)
                {
                    string trimID = id.Trim();
                    if (!trimID.Equals(string.Empty) && !groupIDList.Contains(trimID))
                        groupIDList.Add(trimID);
                }
            }
                                                                // 6. condGroupIDs에 존재하지 않는 GROUP_ID를 입력할 경우
            if(groupIDList.Count == 0 || groupIDList.Count != GetExistGroupIDCount(sqlHandler, groupIDList))
                throw new Exception(string.Format("There is one or more no defined groupid. check your input groupid - {0}", string.Join(",", groupIDList.ToArray())));

            return true;
        }

        private static int GetExistGroupIDCount(SQLHandler sqlHandler, IList<string> groupIDList)
        {
            const string query = "SELECT COUNT(1) CNT FROM USER_GROUP_MST_PP WHERE GROUP_ID IN (@ID_LIST)";
            

            LinkedList fieldData = new LinkedList();

            string IDListStr = string.Empty;
            for(int i=0,iend=groupIDList.Count; i<iend; i++)
            {
                IDListStr += string.Format(":PARAM{0},", i);
                fieldData.Add("PARAM" + i, groupIDList[i]);
            }

            DataSet ds = sqlHandler.Query(query.Replace("@ID_LIST", IDListStr.Substring(0, IDListStr.Length - 1)), fieldData);

            return Int32.Parse(ds.Tables[0].Rows[0][0].ToString());
        }

        /// <summary>
        /// LOCATION_MST_PP 테이블에서 LOCATION_RAWID 값을 구한다.
        /// </summary>
        /// <param name="sqlHandler"></param>
        /// <param name="site">Site 명</param>
        /// <param name="fab">Fab 명</param>
        /// <param name="line">Line 명</param>
        /// <returns></returns>
        /// <exception cref="Exception"><c>Exception</c>.</exception>
        private static string GetLocationRawID(SQLHandler sqlHandler, string site, string fab, string line)
        {
            const string query = "SELECT RAWID LOCATION_RAWID FROM LOCATION_MST_PP WHERE SITE = :SITE AND FAB = :FAB AND LINE = :LINE ";

            LinkedList field = new LinkedList();
            field.Add("SITE", site);
            field.Add("FAB", fab);
            field.Add("LINE", line);

            DataSet ds = sqlHandler.Query(query, field);

            if(ds.Tables[0].Rows.Count == 0)
                throw new Exception(string.Format("There is no location rawid - site:{0}, fab:{1}, line:{2}", site, fab, line));

            return ds.Tables[0].Rows[0][0].ToString();
        }

        /// <summary>
        /// AREA_MST_PP 테이블에서 AREA_RAWID 값을 구한다.
        /// </summary>
        /// <param name="sqlHandler"></param>
        /// <param name="area">Area 명</param>
        /// <returns></returns>
        /// <exception cref="Exception"><c>Exception</c>.</exception>
        private static string GetAreaRawID(SQLHandler sqlHandler, string area)
        {
            const string query = "SELECT RAWID AREA_RAWID FROM AREA_MST_PP WHERE AREA = :AREA";

            LinkedList field = new LinkedList();
            field.Add("AREA", area);

            DataSet ds = sqlHandler.Query(query, field);

            if(ds.Tables[0].Rows.Count == 0)
                throw new Exception(string.Format("There is no area rawid - area:{0}", area));

            return ds.Tables[0].Rows[0][0].ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbName"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        private static int GetUserRawID(string dbName, string userID)
        {
            int rawID = -1;

            SQLHandler sqlHandler = new SQLHandler(dbName);

            try
            {
                DataSet ds = sqlHandler.Query(SQLHandler.TranslateQuery(sqlHandler, "SELECT RAWID FROM USER_MST_PP WHERE USER_ID=:USER_ID"),
                        new LinkedList("USER_ID", userID));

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

        /// <summary>
        /// 입력된 시쿼스의 다음값을 구한다.
        /// </summary>
        /// <param name="sqlHandler"></param>
        /// <param name="seqName">시퀀스 명</param>
        /// <returns></returns>
        private static string GetSequenceNextVal(SQLHandler sqlHandler, string seqName)
        {
            string table = sqlHandler.DBType.ToUpper() == "GAUSS" ? "SYS_DUMMY" : "DUAL";
            DataSet ds = sqlHandler.Query(string.Format("SELECT {0}.NEXTVAL FROM " + table, seqName), null);
            return ds.Tables[0].Rows[0][0].ToString();
        }
        #endregion

    }
}
