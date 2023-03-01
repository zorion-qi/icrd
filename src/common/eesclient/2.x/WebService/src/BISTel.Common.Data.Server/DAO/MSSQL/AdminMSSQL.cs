using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.SQLHandler;

namespace BISTel.Common.Data.Server.DAO.MSSQL
{
    public class AdminMSSQL : Admin
    {
        public override DataSet GetCheckPassword(SQLHandler sqlHandler, string dbName, string sUserRawID, string sPassword)
        {
            var whereField = new LinkedList();
            var sbSQL = new StringBuilder();
            sbSQL.Append(" SELECT USER_ID FROM USER_MST_PP ");
            sbSQL.Append(" WHERE RAWID = @RAWID AND PASSWORD = @PWS");
            whereField.Clear();
            whereField.Add("RAWID", sUserRawID);
            whereField.Add("PWS", sPassword);

            var ds = sqlHandler.Query(sbSQL.ToString(), whereField);

            return ds;
        }

        public override DataSet SaveChangePassword(SQLHandler sqlHandler, string dbName, string sUserRawID, string sPassword)
        {
            var whereField = new LinkedList();
            var sbSQL = new StringBuilder();
            sbSQL.Append("UPDATE USER_MST_PP SET PASSWORD = @PWD, PASSWORD_CH_DTTS = GETDATE() WHERE RAWID=@RAWID");
            whereField.Clear();
            whereField.Add("PWD", sPassword);
            whereField.Add("RAWID", sUserRawID);

            var ds = sqlHandler.Query(sbSQL.ToString(), whereField);
            return ds;
        }

        public override DataSet getUserCount(string sGroupRawID)
        {
            LinkedList whereField = new LinkedList();
            DataSet ds = null;

            try
            {

                //string query = "SELECT COUNT(*) "
                //               + " FROM USER_GROUP_LINK_MST_PP "
                //               + " INNER JOIN USER_COND_GROUPSET_MST_PP ON USER_GROUP_LINK_MST_PP.RAWID = USER_COND_GROUPSET_MST_PP.USER_COND_RAWID "
                //               + " WHERE USER_COND_GROUPSET_MST_PP.GROUP_RAWID =:GROUP_RAWID ";

                string query = "select count(1) "
                               + "from USER_GROUP_LINK_MST_PP a, user_cond_groupset_mst_pp b "
                               + "where a.end_dtts > GETDATE() and a.rawid = b.user_cond_rawid and b.group_rawid = @GROUP_RAWID and b.end_dtts > GETDATE()";

                whereField.Add("GROUP_RAWID", sGroupRawID);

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
                    fieldData.Add("LAST_UPDATE_DTTS+GETDATE()", "");
                    fieldData.Add("LAST_UPDATE_BY", user_RawID);

                    base.Update("USER_GROUP_MST_PP", fieldData, "WHERE RAWID=@RAWID", new LinkedList("RAWID", rawID));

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
                    fieldData.Add("CREATE_DTTS+GETDATE()", "");
                    fieldData.Add("FUNCTIONS", functions);
                    fieldData.Add("DESCRIPTION", description);

                    base.Insert("USER_GROUP_MST_PP", fieldData);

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
    }
}
