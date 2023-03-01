using System;
using System.Data;
using System.Text;
using BISTel.Common.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using DSUtil=BISTel.PeakPerformance.Client.CommonLibrary.DSUtil;

namespace BISTel.Common.Data.Server.DAO.MSSQL
{
    public class DynamicConditionModelingMSSQL : DynamicConditionModeling
    {
        #region :DB Sequence

        public new string GetSequence(string sequenceName)
        {
            return IDManager.GetStringID(sequenceName);
        }

        #endregion

        #region Overrides of DynamicConditionModeling

        #region ---- DC -------------------------------------------

        public override DataSet GetDCNames(string pageClassName)
        {
            DataSet dataSet = null;
            var builder = new StringBuilder();
            var ll = new LinkedList();

            try
            {
                builder.Append("      SELECT rawid, page_name, dc_name, CASE active_yn WHEN 'Y' THEN '* - ' ELSE ' ' END + dc_name AS disp_name, active_yn  ");
                builder.Append("        FROM ctx_condition_mst_pp        ");

                if (String.IsNullOrEmpty(pageClassName) == false)
                {
                    builder.Append("       WHERE page_name = @PAGEKEY        ");
                    ll.Add("PAGEKEY", pageClassName);
                }

                builder.Append("    ORDER BY page_name, dc_name          ");

                dataSet = Query(builder.ToString(), ll);
                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(dataSet, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(dataSet, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dataSet, 0, "", ex.ToString());
            }

            return dataSet;
        }

        public override DataSet GetDCModeling(string pageClassName, string dcName)
        {
            DataSet dataSet;
            var builder = new StringBuilder();
            var ll = new LinkedList();

            try
            {
                builder.Append("SELECT ");
                builder.Append("       ccdmp.app_name     , ccdmp.page_name  , ccdmp.dc_name,        ");
                builder.Append("       ccdmp.active_yn    , ccdmp.description, ccdmp.condition_width,");
                builder.Append("       ccdmp.search_bottom_yn, ");

                builder.Append("       cmp.rawid          , Convert(nvarchar, cmp.context_rawid) + '' context_rawid, cmp.ui_label,        ");
                builder.Append("       cmp.control_type_cd, cmp.control_width, cmp.ctx_level,       ");
                builder.Append("       cmp.include_all    , cmp.checkbox_desc, cmp.control_property,");
                builder.Append("       cmp.page_rawid     , cmp.control_group, cmp.control_group_property, ");
                builder.Append("       cmp.default_value  , ");

                builder.Append("       ccmp.context_name,   ");
                builder.Append("       ccmp.context_id,   ccmp.view_name    , ccmp.value_field,     ");
                builder.Append("       ccmp.disp_field,   ccmp.where_syntax , ccmp.order_syntax,    ");
                builder.Append("       ccmp.context_dlls, ccmp.context_class, ccmp.additional_field ");

                builder.Append("  FROM ctx_condition_mst_pp ccdmp, ");
                builder.Append("       ctx_mst_pp cmp,             ");
                builder.Append("       ctx_context_mst_pp ccmp,    ");
                builder.Append("       code_mst_pp c               ");
                builder.Append(" WHERE cmp.page_rawid      = ccdmp.rawid   ");
                builder.Append("   AND cmp.context_rawid   = ccmp.rawid    ");
                builder.Append("   AND cmp.control_type_cd = c.code        ");
                builder.Append("   AND c.CATEGORY          = 'CONTROL_TYPE'");
                builder.Append("   AND ccdmp.page_name = @PAGE_NAME  "); ll.Add("PAGE_NAME", pageClassName);

                if (String.IsNullOrEmpty(dcName))
                    builder.Append("   AND ccdmp.active_yn = 'Y'   ");
                else
                {
                    builder.Append("   AND ccdmp.dc_name   = @DC_NAME    "); ll.Add("DC_NAME", dcName);
                }

                builder.Append(" ORDER BY ctx_level ASC              ");

                dataSet = Query(builder.ToString(), ll);

                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(dataSet, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(dataSet, 1, "", "");
            }
            catch (Exception ex)
            {
                dataSet = new DataSet();
                DSUtil.SetResult(dataSet, 0, "", ex.ToString());
            }

            return dataSet;
        }

        public override DataSet GetCtxColumnMstPpOfParent(string pageRawIdOfCtxMstPp, string rawidOfCtxMstPp)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                //buf.Append("SELECT cmp.rawid as ctx_rawid, cmp.ctx_level, cmp.context_rawid, cmp.ui_label, ");
                buf.Append("SELECT " + rawidOfCtxMstPp + " as ctx_rawid, cmp.ctx_level, cmp.context_rawid, cmp.ui_label, ");
                buf.Append("       cmp.control_type_cd, ");
                buf.Append("       ccmp.context_name, ccmp.view_name, ccmp.disp_field, ccmp.value_field,   ccmp.context_id, ");
                buf.Append("       cclmp.rawid, ccmp.rawid as parent_control, cclmp.parent_where, cclmp.syntax     ");
                buf.Append("  FROM ctx_mst_pp cmp,                                                         ");
                buf.Append("       ctx_context_mst_pp ccmp left outer join                                                 ");
                buf.Append("       (SELECT rawid, parent_control, parent_where, reserved1 as syntax        ");
                buf.Append("          FROM ctx_column_mst_pp                                               ");
                buf.Append("         WHERE ctx_rawid = @CTX_RAWID) cclmp on ccmp.rawid = cclmp.parent_control              ");
                buf.Append(" WHERE cmp.context_rawid = ccmp.rawid                                          ");
                buf.Append("   AND cmp.page_rawid = @PAGE_RAWID                                            ");
                buf.Append("   AND cmp.CTX_LEVEL < (SELECT ctx_level FROM ctx_mst_pp WHERE rawid = @CTX_RAWID1)   ");
                //buf.Append("   AND ccmp.rawid = cclmp.parent_control(+)                                    ");
                buf.Append(" UNION ALL ");
                buf.Append("SELECT cclmp.ctx_rawid, null as ctx_level, null as context_rawid, '' as ui_label,       ");
                buf.Append("       null as control_type_cd, ");
                buf.Append("       ccmp.context_name, ccmp.view_name, ccmp.disp_field, ccmp.value_field,   ccmp.context_id,  ");
                buf.Append("       cclmp.rawid, cclmp.parent_control, cclmp.parent_where, cclmp.reserved1 as syntax ");
                buf.Append("  FROM ctx_context_mst_pp ccmp,                                                         ");
                buf.Append("       ctx_column_mst_pp cclmp                                                          ");
                buf.Append(" WHERE ccmp.rawid = cclmp.parent_control                                                ");
                buf.Append("   AND cclmp.ctx_rawid = @CTX_RAWID2                                                    ");
                buf.Append("   AND ccmp.rawid not in (SELECT context_rawid FROM ctx_mst_pp WHERE page_rawid = @PAGE_RAWID1)  ");
                buf.Append(" ORDER BY ctx_level                                                                     ");

                var llCond = new LinkedList();

                llCond.Add("CTX_RAWID", rawidOfCtxMstPp);
                llCond.Add("CTX_RAWID1", rawidOfCtxMstPp);
                llCond.Add("CTX_RAWID2", rawidOfCtxMstPp);
                llCond.Add("PAGE_RAWID", pageRawIdOfCtxMstPp);
                llCond.Add("PAGE_RAWID1", pageRawIdOfCtxMstPp);

                ds = Query(buf.ToString(), llCond);

                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "", ex.ToString());
            }

            return ds;
        }

        public override int SaveDCContextMstPP(byte[] conditionParam, DataSet spreadParam)
        {
            int result;

            try
            {
                var Condition = new LinkedList();
                Condition.SetSerialData(conditionParam);

                //1. ctx_condition_mst_pp 저장            
                result = SaveCtxConditionMstPP(Condition);

                //2. ctx_mst_pp 저장
                result += SaveCtxMstPP(Condition, spreadParam);
            }
            catch
            {
                result = DSUtil.GetResultSucceed(spreadParam);
                RollBack();
            }
            finally
            {
                Close();
            }
            return result;
        }

        #endregion

        #region ---- CTX_MST_PP 저장 ------------------------------------------

        private int SaveCtxMstPP(LinkedList llData, DataSet dsData)
        {
            var pageName = llData["PAGE_NAME"].ToString();
            var dcName = llData["DC_NAME"].ToString();
            var rawIdOfParent = GetRawIdOfCtxConditionMstPP(pageName, dcName);

            var result = 0;
            BeginTrans();
            if (dsData.Tables["INSERT"] != null)
            {
                for (var i = 0; i < dsData.Tables["INSERT"].Rows.Count; i++)
                {
                    var fieldData = new LinkedList();
                    fieldData.Add("RAWID+SEQ_CTX_MST_PP.NEXTVAL", null);
                    fieldData.Add("PAGE_RAWID", rawIdOfParent);

                    SetLinkedListForDBSave(fieldData, dsData.Tables["INSERT"].Rows[i]);

                    result = Insert("CTX_MST_PP", fieldData);
                }
            }
            if (dsData.Tables["UPDATE"] != null)
            {
                for (var i = 0; i < dsData.Tables["UPDATE"].Rows.Count; i++)
                {
                    var fieldData = new LinkedList();
                    fieldData.Add("PAGE_RAWID", rawIdOfParent);
                    SetLinkedListForDBSave(fieldData, dsData.Tables["UPDATE"].Rows[i]);

                    const string whereQuery = "  where  RAWID = @RAWID ";
                    var whereData = new LinkedList();
                    whereData.Add("RAWID", dsData.Tables["UPDATE"].Rows[i]["RAWID"].ToString());

                    result = Update("CTX_MST_PP", fieldData, whereQuery, whereData);
                }
            }
            if (dsData.Tables["DELETE"] != null)
            {
                for (var i = 0; i < dsData.Tables["DELETE"].Rows.Count; i++)
                {
                    //CTX_COLUMN_MST_PP 테이블 먼저 지워줘야 한다. 
                    var whereData = new LinkedList();
                    var whereQuery = "  where  CTX_RAWID = @RAWID ";
                    whereData.Add("RAWID", dsData.Tables["DELETE"].Rows[i]["RAWID"].ToString());
                    Delete("CTX_COLUMN_MST_PP", whereQuery, whereData);

                    whereData = new LinkedList();
                    whereQuery = "  where  RAWID = @RAWID ";
                    whereData.Add("RAWID", dsData.Tables["DELETE"].Rows[i]["RAWID"].ToString());
                    result = Delete("CTX_MST_PP", whereQuery, whereData);
                }
            }
            Commit();

            return result;
        }

        private void SetLinkedListForDBSave(LinkedList llForDB, DataRow drData)
        {
            llForDB.Add("CONTEXT_RAWID", drData["CONTEXT_RAWID"].ToString());
            llForDB.Add("CONTROL_TYPE_CD", drData["CONTROL_TYPE_CD"].ToString());
            llForDB.Add("CONTROL_WIDTH", drData["CONTROL_WIDTH"].ToString());
            llForDB.Add("CTX_LEVEL", drData["CTX_LEVEL"].ToString());
            llForDB.Add("INCLUDE_ALL", drData["INCLUDE_ALL"].ToString());
            llForDB.Add("UI_LABEL", drData["UI_LABEL"].ToString());
            llForDB.Add("DEFAULT_VALUE", drData["DEFAULT_VALUE"].ToString());

            llForDB.Add("CONTROL_GROUP", drData["CONTROL_GROUP"] == DBNull.Value ? "" : drData["CONTROL_GROUP"].ToString());
            llForDB.Add("CONTROL_GROUP_PROPERTY", drData["CONTROL_GROUP_PROPERTY"] == DBNull.Value ? "" : drData["CONTROL_GROUP_PROPERTY"].ToString());

            if (drData["CONTROL_PROPERTY"] == DBNull.Value)
                llForDB.Add("CONTROL_PROPERTY", "");
            else
                llForDB.Add("CONTROL_PROPERTY", drData["CONTROL_PROPERTY"].ToString());
            llForDB.Add("LAST_UPDATE_DTTS+GETDATE()", "");
        }

        #endregion

        #region ---- CTX_CONTION_MST_PP table ---------------------------------

        private int SaveCtxConditionMstPP(LinkedList llData)
        {
            var appName = (string)llData["APP_NAME"];
            var pageName = (string)llData["PAGE_NAME"];
            var description = (string)llData["DESCRIPTION"];
            var conditionWidth = (string)llData["CONDITION_WIDTH"];
            var dcName = (string)llData["DC_NAME"];
            var activeYN = (string)llData["ACTIVE_YN"];
            var searchBottomYN = (string)llData["SEARCH_BOTTOM_YN"];

            var isDup = CheckDupCtxConditionMstPP(pageName, dcName);

            BeginTrans();

            // 페이지별 Active_yn은 하나여야 한다.
            if (activeYN == "Y")
                UpdateActiveYNCtxConditonMstPP(pageName);

            int result;
            if (isDup == false)
            {
                var fieldData = new LinkedList();
                fieldData.Add("RAWID+SEQ_CTX_CONDITION_MST_PP.NEXTVAL", null);
                fieldData.Add("APP_NAME", appName);
                fieldData.Add("PAGE_NAME", pageName);

                fieldData.Add("DC_NAME", dcName);
                fieldData.Add("ACTIVE_YN", activeYN);
                fieldData.Add("SEARCH_BOTTOM_YN", searchBottomYN);

                fieldData.Add("DESCRIPTION", description);
                fieldData.Add("CONDITION_WIDTH", conditionWidth);
                fieldData.Add("CREATE_DTTS+GETDATE()", "");
                result = Insert("CTX_CONDITION_MST_PP", fieldData);
            }
            else
            {
                var whereFieldData = new LinkedList();
                whereFieldData.Add("PAGE_NAME", pageName);

                var fieldData = new LinkedList();
                fieldData.Add("APP_NAME", appName);
                fieldData.Add("CONDITION_WIDTH", conditionWidth);

                fieldData.Add("ACTIVE_YN", activeYN);
                fieldData.Add("SEARCH_BOTTOM_YN", searchBottomYN);

                fieldData.Add("DESCRIPTION", description);
                fieldData.Add("LAST_UPDATE_DTTS+GETDATE()", "");

                var whereQuery = "";
                whereQuery += " WHERE page_name =@PAGE_NAME ";
                whereQuery += "   AND dc_name   =@DC_NAME ";
                var whereData = new LinkedList();
                whereData.Add("PAGE_NAME", pageName);
                whereData.Add("DC_NAME", dcName);
                result = Update("CTX_CONDITION_MST_PP", fieldData, whereQuery, whereData);
            }
            Commit();

            return result;
        }

        private void UpdateActiveYNCtxConditonMstPP(string pageName)
        {

            var llUpdateData = new LinkedList();
            llUpdateData.Add("ACTIVE_YN", "N");


            var whereQuery = "";
            var llWhere = new LinkedList();
            whereQuery += " WHERE page_name =@PAGE_NAME ";
            llWhere.Add("PAGE_NAME", pageName);

            Update("CTX_CONDITION_MST_PP", llUpdateData, whereQuery, llWhere);
        }

        private bool CheckDupCtxConditionMstPP(string pageName, string dcName)
        {
            var rawID = GetRawIdOfCtxConditionMstPP(pageName, dcName);

            return rawID != null;
        }

        private string GetRawIdOfCtxConditionMstPP(string pageName, string dcName)
        {
            var llWhere = new LinkedList();
            var builder = new StringBuilder();

            builder.Append("SELECT rawid                ");
            builder.Append("  FROM CTX_CONDITION_MST_PP ");
            builder.Append(" WHERE page_name = @PAGE_NAME "); llWhere.Add("PAGE_NAME", pageName);
            builder.Append("   AND dc_name   = @DC_NAME   "); llWhere.Add("DC_NAME", dcName);

            var dataSet = Query(builder.ToString(), llWhere);

            if (dataSet.Tables.Count <= 0)
                return null;

            return dataSet.Tables[0].Rows.Count <= 0 ? null : dataSet.Tables[0].Rows[0]["rawid"].ToString();
        }
        #endregion

        #region ---- CTX_COLUMN_MST_PP ------------------------------

        public override int SaveCtxColumnMstPPOfRelation(DataSet dsSaveData)
        {
            int result;

            try
            {
                //string table = ;
                BeginTrans();

                for (int index = 0, count = dsSaveData.Tables.Count; index < count; index++)
                {
                    DataTable dt = dsSaveData.Tables[index];
                    if (dt.TableName == "DELETE")
                        DeleteCtxColumnMstPP(dt);
                    else
                        ModifiyCtxColumnMstPP(dt);
                }

                Commit();
                result = 1;
            }
            catch (Exception ex)
            {
                RollBack();
                throw ex;
            }
            finally
            {
                Close();
            }
            return result;
        }

        private void ModifiyCtxColumnMstPP(DataTable dt)
        {

            for (int i = 0, countRow = dt.Rows.Count; i < countRow; i++)
            {
                var drRelation = dt.Rows[i];
                if (this.IsDuplicateCtxColumnMstPP(drRelation) == false)
                {
                    var llInsert = new LinkedList();
                    llInsert.Add("RAWID+SEQ_CTX_COLUMN_MST_PP.NEXTVAL", null);
                    llInsert.Add("CTX_RAWID", drRelation["CTX_RAWID"].ToString());
                    llInsert.Add("PARENT_CONTROL", drRelation["PARENT_CONTROL"].ToString());
                    llInsert.Add("PARENT_WHERE", drRelation["PARENT_WHERE"].ToString());
                    llInsert.Add("RESERVED1", drRelation["SYNTAX"].ToString());
                    llInsert.Add("CREATE_DTTS+GETDATE()", "");

                    Insert("CTX_COLUMN_MST_PP", llInsert);
                }
                else
                {
                    var llUpdate = new LinkedList();
                    var llUpdateWhere = new LinkedList();
                    const string whereQuery = " WHERE CTX_RAWID = @CTX_RAWID AND PARENT_CONTROL = @PARENT_CONTROL ";
                    llUpdateWhere.Add("CTX_RAWID", drRelation["CTX_RAWID"].ToString());
                    llUpdateWhere.Add("PARENT_CONTROL", drRelation["PARENT_CONTROL"].ToString());

                    llUpdate.Add("PARENT_WHERE", drRelation["PARENT_WHERE"].ToString());
                    llUpdate.Add("RESERVED1", drRelation["SYNTAX"].ToString());
                    llUpdate.Add("CREATE_DTTS+GETDATE()", "");

                    Update("CTX_COLUMN_MST_PP", llUpdate, whereQuery, llUpdateWhere);
                }
            }
        }

        private bool IsDuplicateCtxColumnMstPP(DataRow drRelation)
        {
            if (drRelation["RAWID"] == DBNull.Value)
                return false;

            var rawid = drRelation["RAWID"].ToString();
            if (String.IsNullOrEmpty(rawid))
                return false;

            var sqlCheckDuplication = ""; // 중복체크를 한다. (MODIFY로 와도 신규입력 일 수 있다. 그래서 체크함.)
            sqlCheckDuplication += "SELECT COUNT(1)          ";
            sqlCheckDuplication += "  FROM CTX_COLUMN_MST_PP ";
            sqlCheckDuplication += " WHERE RAWID = @RAWID      ";
            //sqlCheckDuplication += " WHERE CTX_RAWID      = :CTX_RAWID      ";
            //sqlCheckDuplication += "   AND PARENT_CONTROL = :PARENT_CONTROL ";

            var llWhereForDup = new LinkedList();
            llWhereForDup.Add("RAWID", rawid);
            //llWhereForDup.Add("CTX_RAWID", drRelation["CTX_RAWID"].ToString());
            //llWhereForDup.Add("PARENT_CONTROL", drRelation["CONTEXT_RAWID"].ToString());

            var dsDup = Query(sqlCheckDuplication, llWhereForDup);

            return dsDup.Tables[0].Rows[0][0].ToString() != "0";
        }

        private void DeleteCtxColumnMstPP(DataTable dt)
        {
            for (int i = 0, countRow = dt.Rows.Count; i < countRow; i++)
            {
                var drRelation = dt.Rows[i];

                if (drRelation["RAWID"] == DBNull.Value)
                    continue;

                if (String.IsNullOrEmpty(drRelation["RAWID"].ToString()))
                    continue;

                var llWhere = new LinkedList();
                const string whereQuery = " WHERE RAWID = @RAWID ";
                llWhere.Add("RAWID", drRelation["RAWID"].ToString());

                Delete("CTX_COLUMN_MST_PP", whereQuery, llWhere);
            }
        }

        #endregion

        #region ---- DynamicCondition Master ------------------------------------------

        //DynamicCondition Master 
        public override DataSet getContextMasterId()
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                buf.Append("    select distinct CONTEXT_NAME from ctx_context_mst_pp order by CONTEXT_NAME        ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //DynamicCondition Master 
        public override DataSet getContextMasterDetail(string context_name)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                buf.Append("    SELECT rawid, context_id, context_name, view_name, value_field, disp_field, additional_field, ");
                buf.Append("           where_syntax, order_syntax, context_dlls, context_class              ");
                buf.Append("      FROM ctx_context_mst_pp                                                   ");
                if (context_name != "ALL")
                    buf.AppendFormat("     WHERE context_name = '{0}'                                       ", context_name);
                buf.Append(" ORDER BY context_name ");

                ds = base.Query(buf.ToString());

                if (ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //DynamicCondition Master Insert, Update, Delete 
        public override int SaveContextMasterId(DataSet saveData)
        {
            int result;
            try
            {
                var tablename = "CTX_CONTEXT_MST_PP";
                //LinkedList fieldData = null;
                var whereQuery = " WHERE RAWID  = @RAWID ";
                //LinkedList whereData = null;
                var columnName = "";

                base.BeginTrans();

                if (saveData.Tables["INSERT"] != null)
                {
                    for (var i = 0; i < saveData.Tables["INSERT"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();

                        for (var j = 0; j < saveData.Tables["INSERT"].Columns.Count; j++)
                        {
                            columnName = saveData.Tables["INSERT"].Columns[j].ColumnName;
                            if (columnName == "_INSERT" || columnName == "_MODIFY" || columnName == "_DELETE") continue;

                            switch (columnName)
                            {
                                case "RAWID":
                                    fieldData.Add("RAWID+SEQ_CTX_CONTEXT_MST_PP.NEXTVAL", null);
                                    break;
                                case "CREATE_DTTS":
                                    fieldData.Add("CREATE_DTTS+GETDATE()", "");
                                    break;
                                default:
                                    fieldData.Add(columnName, saveData.Tables["INSERT"].Rows[i][columnName].ToString());
                                    break;
                            }
                        }
                        base.Insert(tablename, fieldData);
                    }
                }
                if (saveData.Tables["UPDATE"] != null)
                {
                    for (var i = 0; i < saveData.Tables["UPDATE"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();
                        var whereData = new LinkedList();

                        whereData.Add("RAWID", saveData.Tables["UPDATE"].Rows[i]["RAWID"].ToString());

                        for (var j = 0; j < saveData.Tables["UPDATE"].Columns.Count; j++)
                        {
                            columnName = saveData.Tables["UPDATE"].Columns[j].ColumnName;
                            if (columnName != "_INSERT" && columnName != "_MODIFY" && columnName != "_DELETE")
                            {
                                fieldData.Add(columnName, saveData.Tables["UPDATE"].Rows[i][columnName].ToString());
                            }
                        }
                        fieldData.Add("LAST_UPDATE_DTTS+GETDATE()", "");
                        base.Update(tablename, fieldData, whereQuery, whereData);
                    }
                }
                if (saveData.Tables["DELETE"] != null)
                {
                    for (var i = 0; i < saveData.Tables["DELETE"].Rows.Count; i++)
                    {
                        var whereData = new LinkedList();
                        whereData.Add("RAWID", saveData.Tables["DELETE"].Rows[i]["RAWID"].ToString());

                        base.Delete(tablename, whereQuery, whereData);
                    }
                }
                base.Commit();
                //?뺤긽?곸쑝濡?COMMIT???덉쑝硫?洹멸쾬? ?뺤긽?곸씤 泥섎━?대떎.
                //洹몃젃湲??뚮Ц??RESULT??1??由ы꽩?댁빞 ?쒕떎. 
                result = 1;
            }
            catch (Exception ex)
            {
                DSUtil.GetResultSucceed(saveData);
                base.RollBack();
                throw ex;
            }
            finally
            {
                base.Close();
            }
            return result;
        }

        //DynamicCondition
        public override DataSet getConditionControlType()
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                buf.Append("    SELECT CODE, NAME FROM CODE_MST_PP WHERE CATEGORY='CONTROL_TYPE' ORDER BY NAME        ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //DynamicContext Context Component
        public override DataSet getCtxColumnMstPp(string rawid)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                buf.Append("SELECT   A.RAWID AS CTX_RAWID, A.CTX_LEVEL, A.CONTEXT_RAWID, A.VIEW_NAME, 					");
                buf.Append("	A.UI_LABEL, A.CONTROL_TYPE_CD, A.NAME AS CONTROL_TYPE,                                  ");
                buf.Append("	B.PARENT_WHERE, B.RESERVED1 AS SYNTAX, B.RAWID                                          ");
                buf.Append("FROM (SELECT RAWID, VIEW_NAME, B.CTX_LEVEL, UI_LABEL, B.CONTEXT_RAWID,                      ");
                buf.Append("		B.CONTROL_TYPE_CD, B.NAME                                                           ");
                buf.Append("		FROM (SELECT A.RAWID, A.PAGE_RAWID, A.CONTEXT_RAWID, A.CTX_LEVEL, B.VIEW_NAME       ");
                buf.Append("				FROM CTX_MST_PP A, CTX_CONTEXT_MST_PP B                                     ");
                buf.Append("				WHERE                                                                       ");
                buf.AppendFormat("				A.RAWID = '{0}' AND                                                     ", rawid);
                buf.Append("				A.CONTEXT_RAWID = B.RAWID) A,                                               ");
                buf.Append("			 (SELECT PAGE_RAWID, CTX_LEVEL, UI_LABEL, CONTEXT_RAWID, CONTROL_TYPE_CD, NAME  ");
                buf.Append("				FROM CTX_MST_PP A, CODE_MST_PP B                                            ");
                buf.Append("				WHERE A.CONTROL_TYPE_CD = B.CODE                                            ");
                buf.Append("				AND B.CATEGORY = 'CONTROL_TYPE') B                                          ");
                buf.Append("		WHERE A.PAGE_RAWID = B.PAGE_RAWID AND A.CTX_LEVEL > B.CTX_LEVEL) A                  ");
                buf.Append("LEFT OUTER JOIN CTX_COLUMN_MST_PP B                                                         ");
                buf.Append("	ON A.RAWID = B.CTX_RAWID AND A.CONTEXT_RAWID = B.PARENT_CONTROL                         ");
                buf.Append("ORDER BY CTX_LEVEL                                                                          ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        //CtxColumnMstPp 
        public override int SaveCtxColumnMstPp(DataSet spreadData)
        {
            var ds = new DataSet();

            var result = 0;
            var whereQuery = "";
            var sql = " SELECT COUNT(1) FROM CTX_COLUMN_MST_PP WHERE CTX_RAWID = @CTX_RAWID AND PARENT_CONTROL = @PARENT_CONTROL ";

            try
            {
                var table = "CTX_COLUMN_MST_PP";
                base.BeginTrans();
                if (spreadData.Tables["UPDATE"] != null)
                {
                    for (var i = 0; i < spreadData.Tables["UPDATE"].Rows.Count; i++)
                    {
                        var whereFieldData = new LinkedList();
                        whereFieldData.Add("CTX_RAWID", spreadData.Tables["UPDATE"].Rows[i]["CTX_RAWID"].ToString());
                        whereFieldData.Add("PARENT_CONTROL", spreadData.Tables["UPDATE"].Rows[i]["CONTEXT_RAWID"].ToString());

                        ds = base.Query(sql, whereFieldData);

                        //데이터가 있는지 없는지를 우선 판단해야 한다. 
                        if (ds.Tables[0].Rows[0][0].ToString() == "0")
                        {
                            //Insert瑜??섍퀬 Unique???먮윭媛 諛쒖깮?섎㈃, Update瑜??쒕떎. 
                            var fieldData = new LinkedList();
                            fieldData.Add("RAWID+SEQ_CTX_COLUMN_MST_PP.NEXTVAL", null);
                            fieldData.Add("CTX_RAWID", spreadData.Tables["UPDATE"].Rows[i]["CTX_RAWID"].ToString());
                            fieldData.Add("PARENT_CONTROL", spreadData.Tables["UPDATE"].Rows[i]["CONTEXT_RAWID"].ToString());
                            fieldData.Add("PARENT_WHERE", spreadData.Tables["UPDATE"].Rows[i]["PARENT_WHERE"].ToString());
                            fieldData.Add("RESERVED1", spreadData.Tables["UPDATE"].Rows[i]["SYNTAX"].ToString());
                            fieldData.Add("CREATE_DTTS+GETDATE()", "");
                            Insert(table, fieldData);
                        }
                        else
                        {
                            var fieldData = new LinkedList();
                            whereQuery = " WHERE CTX_RAWID = @CTX_RAWID AND PARENT_CONTROL = @PARENT_CONTROL ";
                            var whereData = new LinkedList();

                            fieldData.Add("PARENT_WHERE", spreadData.Tables["UPDATE"].Rows[i]["PARENT_WHERE"].ToString());
                            fieldData.Add("RESERVED1", spreadData.Tables["UPDATE"].Rows[i]["SYNTAX"].ToString());
                            fieldData.Add("CREATE_DTTS+GETDATE()", "");

                            whereData.Add("CTX_RAWID", spreadData.Tables["UPDATE"].Rows[i]["CTX_RAWID"].ToString());
                            whereData.Add("PARENT_CONTROL", spreadData.Tables["UPDATE"].Rows[i]["CONTEXT_RAWID"].ToString());

                            Update(table, fieldData, whereQuery, whereData);
                        }
                    }
                }
                base.Commit();
                //?뺤긽?곸쑝濡?COMMIT???덉쑝硫?洹멸쾬? ?뺤긽?곸씤 泥섎━?대떎.
                //洹몃젃湲??뚮Ц??RESULT??1??由ы꽩?댁빞 ?쒕떎. 
                result = 1;
            }
            catch (Exception ex)
            {
                DSUtil.GetResultSucceed(spreadData);
                base.RollBack();
                throw ex;
            }
            finally
            {
                base.Close();
            }
            return result;
        }

        #endregion

        #region ---- Context 내용 가져오기 ------------------------------------

        public override DataSet GetContextData(byte[] bytes)
        {
            var llCondition = new LinkedList();
            llCondition.SetSerialData(bytes);

            DataSet dataSet;
            var queryFormat = new StringBuilder();
            var builder = new StringBuilder();

            try
            {
                var ORDER_SYNTAX = llCondition["ORDER_SYNTAX"].ToString();
                var VALUE_FIELD = llCondition["VALUE_FIELD"].ToString();
                var DISP_FIELD = llCondition["DISP_FIELD"].ToString();
                var VIEW_NAME = llCondition["VIEW_NAME"].ToString();
                var WHERE_SYNTAX = llCondition["WHERE_SYNTAX"].ToString();
                var ADDITIONAL_FIELD = "";
                if (llCondition.Contains("ADDITIONAL_FIELD"))
                    ADDITIONAL_FIELD = llCondition["ADDITIONAL_FIELD"].ToString();

                builder.AppendFormat(" SELECT {0} AS value_field, ", VALUE_FIELD);
                builder.AppendFormat("        {0} AS disp_field   ", DISP_FIELD);
                if (String.IsNullOrEmpty(ORDER_SYNTAX) == false)
                    builder.AppendFormat("   ,{0}                 ", ORDER_SYNTAX);
                if (String.IsNullOrEmpty(ADDITIONAL_FIELD) == false)
                    builder.AppendFormat("   ,{0}                 ", ADDITIONAL_FIELD);

                builder.AppendFormat("   FROM {0}                 ", VIEW_NAME);
                builder.AppendFormat("  WHERE {0} is not null     ", VALUE_FIELD);

                var llWhere = new LinkedList();
                var dt = (DataTable)llCondition["AND_QUERY"];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    var dr = dt.Rows[i];
                    var field = dr["FIELD"].ToString();
                    var operation = dr["OPERATION"].ToString();
                    var value = dr["VALUE"].ToString();
                    
                    if (String.IsNullOrEmpty(value)) continue;

                    if (operation == "in")
                    {
                        builder.AppendFormat(" AND {0} {1} ({2})", field, operation, value);
                    }
                    else
                    {
                        var key = GetBindingName(llWhere, field);
                        builder.AppendFormat(" AND {0} {1} @{2}", field, operation, key);
                        llWhere.Add(key, value);
                    }
                }

                if (!string.IsNullOrEmpty(WHERE_SYNTAX))
                {
                    builder.AppendFormat(WHERE_SYNTAX.Trim().ToUpper().StartsWith("GROUP BY") ? " {0} " : " AND {0} ", WHERE_SYNTAX);
                }

                //MSSQL
                //queryFormat.Append("SELECT distinct value_field, TO_CHAR(disp_field) AS disp_field ");
                queryFormat.Append("SELECT distinct value_field, CAST(disp_field AS VARCHAR) AS disp_field ");

                if (String.IsNullOrEmpty(ORDER_SYNTAX) == false)
                    queryFormat.AppendFormat("  ,{0}   ", ORDER_SYNTAX);
                if (String.IsNullOrEmpty(ADDITIONAL_FIELD) == false)
                    queryFormat.AppendFormat("  ,{0}   ", ADDITIONAL_FIELD);

                //MSSQL
                //queryFormat.AppendFormat("  FROM ({0}) ", builder);
                queryFormat.AppendFormat("  FROM ({0}) A ", builder);

                if (String.IsNullOrEmpty(ORDER_SYNTAX) == false)
                    //MSSQL
                    //queryFormat.AppendFormat(" ORDER BY {0} ASC NULLS FIRST", ORDER_SYNTAX);
                    queryFormat.AppendFormat(" ORDER BY {0} ASC", ORDER_SYNTAX);

                dataSet = Query(queryFormat.ToString(), llWhere);
                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(dataSet, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(dataSet, 1, "", "");
            }
            catch (Exception ex)
            {
                dataSet = new DataSet();
                DSUtil.SetResult(dataSet, 0, "", ex.ToString());
            }
            return dataSet;
        }

        private string GetBindingName(LinkedList ll, string field)
        {
            var index = 0;
            var key = field;
            while (ll.Contains(key))
            {
                key = field + index;
            }
            return key;
        }

        #endregion

        #region ---- DynamicCondition 데이터 조건 -------------------------------

        public override DataSet GetRelation(string dcNameRawid, int ctxRawid)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            var llWhere = new LinkedList();
            try
            {
                buf.Append("SELECT p.context_id  ,p.ui_label , p.control_type_cd , p.ctx_level    ");
                buf.Append("      ,cclmp.parent_where, cclmp.reserved1 AS syntax ,cclmp.rawid     ");
                buf.Append("      ,csmp.where_field  , csmp.where_value ,cclmp.ctx_rawid          ");
                buf.Append("  FROM ctx_column_mst_pp cclmp left outer join                        ");
                buf.Append("      ctx_subcolumn_mst_pp csmp on cclmp.rawid = csmp.parent_rawid    ");
                buf.Append("      ,(   ");
                buf.Append("           SELECT ccmp.rawid, ccmp.context_id         ");
                buf.Append("                 ,cmp.ui_label, cmp.control_type_cd, cmp.ctx_level   ");
                buf.Append("             FROM ctx_mst_pp cmp                      ");
                buf.Append("                 ,ctx_context_mst_pp ccmp             ");
                buf.Append("            WHERE ccmp.rawid     = cmp.context_rawid  ");
                buf.Append("              AND cmp.page_rawid = @PAGE_RAWID        "); llWhere.Add("PAGE_RAWID", Convert.ToInt32(dcNameRawid));
                buf.Append("       ) p                                            ");
                buf.Append(" WHERE cclmp.parent_control = p.rawid                 ");
                //buf.Append("   AND cclmp.rawid          = csmp.parent_rawid(+)    ");
                buf.Append("   AND cclmp.ctx_rawid      = @CTX_RAWID              "); llWhere.Add("CTX_RAWID", ctxRawid);

                buf.Append("  ORDER BY p.ctx_level ASC       ");

                ds = Query(buf.ToString(), llWhere);
                if (ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public override DataSet GetCtxColumnInfos(string context_rawid)
        {
            var dataSet = new DataSet();
            var sb = new StringBuilder();

            try
            {
                var llCond = new LinkedList();
                sb.Append("SELECT null AS VALUEFIELD, null AS DISPLAYFIELD, GETDATE() DUAL "); // 관계 없어짐.
                sb.Append(" UNION ALL                                                      ");
                sb.Append("SELECT '*' AS VALUEFIELD, '*' AS DISPLAYFIELD, GETDATE() DUAL   "); // 관계가 있음.
                sb.Append(" UNION ALL                                                                    ");
                sb.Append("SELECT a.NAME AS VALUEFIELD, a.NAME AS DISPLAYFIELD, GETDATE() DUAL ");
                sb.Append("  from syscolumns a left outer join sysobjects b on a.id = b.id               ");
                sb.Append(" where b.type='U' and b.name IN (SELECT VIEW_NAME                             ");
                sb.Append("                        FROM CTX_MST_PP A, CTX_CONTEXT_MST_PP B               ");
                sb.Append("                       WHERE A.CONTEXT_RAWID = B.RAWID AND A.RAWID = @RAWID)  ");
                llCond.Add("RAWID", context_rawid);

                dataSet = Query(sb.ToString(), llCond);

                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(dataSet, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(dataSet, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dataSet, 0, "", ex.ToString());
            }

            return dataSet;
        }

        public override DataSet getCtxSubColumnMstPp(string Rawid)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                buf.Append("    SELECT RAWID, PARENT_RAWID, WHERE_FIELD, WHERE_VALUE          ");
                buf.AppendFormat("      FROM CTX_SUBCOLUMN_MST_PP WHERE PARENT_RAWID={0}  ORDER BY RAWID ASC    ", Rawid);

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public override int SaveCtxSubColumnMstPp(DataSet saveData)
        {
            var result = 0;
            try
            {
                var tablename = "CTX_SUBCOLUMN_MST_PP";
                var whereQuery = " WHERE RAWID  = @RAWID ";

                base.BeginTrans();

                if (saveData.Tables["INSERT"] != null)
                {
                    for (var i = 0; i < saveData.Tables["INSERT"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();
                        fieldData.Add("RAWID+SEQ_CTX_CONTEXT_MST_PP.NEXTVAL", null);
                        fieldData.Add("PARENT_RAWID", saveData.Tables["INSERT"].Rows[i]["PARENT_RAWID"].ToString());
                        fieldData.Add("WHERE_FIELD", saveData.Tables["INSERT"].Rows[i]["WHERE_FIELD"].ToString());
                        fieldData.Add("WHERE_VALUE", saveData.Tables["INSERT"].Rows[i]["WHERE_VALUE"].ToString());
                        fieldData.Add("CREATE_DTTS+GETDATE()", "");
                        base.Insert(tablename, fieldData);
                    }
                }
                if (saveData.Tables["UPDATE"] != null)
                {
                    for (var i = 0; i < saveData.Tables["UPDATE"].Rows.Count; i++)
                    {
                        var fieldData = new LinkedList();
                        var whereData = new LinkedList();

                        whereData.Add("RAWID", saveData.Tables["UPDATE"].Rows[i]["RAWID"].ToString());
                        fieldData.Add("PARENT_RAWID", saveData.Tables["UPDATE"].Rows[i]["PARENT_RAWID"].ToString());
                        fieldData.Add("WHERE_FIELD", saveData.Tables["UPDATE"].Rows[i]["WHERE_FIELD"].ToString());
                        fieldData.Add("WHERE_VALUE", saveData.Tables["UPDATE"].Rows[i]["WHERE_VALUE"].ToString());
                        fieldData.Add("LAST_UPDATE_DTTS+GETDATE()", "");
                        base.Update(tablename, fieldData, whereQuery, whereData);
                    }
                }
                if (saveData.Tables["DELETE"] != null)
                {
                    for (var i = 0; i < saveData.Tables["DELETE"].Rows.Count; i++)
                    {
                        var whereData = new LinkedList();
                        whereData.Add("RAWID", saveData.Tables["DELETE"].Rows[i]["RAWID"].ToString());

                        base.Delete(tablename, whereQuery, whereData);
                    }
                }
                base.Commit();
                //?뺤긽?곸쑝濡?COMMIT???덉쑝硫?洹멸쾬? ?뺤긽?곸씤 泥섎━?대떎.
                //洹몃젃湲??뚮Ц??RESULT??1??由ы꽩?댁빞 ?쒕떎. 
                result = 1;
            }
            catch (Exception ex)
            {
                DSUtil.GetResultSucceed(saveData);
                base.RollBack();
                throw ex;
            }
            finally
            {
                base.Close();
            }
            return result;
        }

        public override DataSet getDynamicConditionAllData(string App_Name)
        {
            var dsResult = new DataSet();

            try
            {

                var query = new StringBuilder();
                query.Append("SELECT APP_NAME, PAGE_NAME, DESCRIPTION, DC_NAME, ACTIVE_YN, SEARCH_BOTTOM_YN FROM CTX_CONDITION_MST_PP ");
                if (!string.IsNullOrEmpty(App_Name))
                {
                    query.AppendFormat(" WHERE APP_NAME='{0}' ", App_Name);
                }
                var dsTemp = this.Query(query.ToString());
                var dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_CONDITION_MST_PP";
                dsResult.Tables.Add(dt);

                query = new StringBuilder();
                query.Append("SELECT CONTEXT_ID, CONTEXT_NAME, VIEW_NAME, VALUE_FIELD, DISP_FIELD, WHERE_SYNTAX, ORDER_SYNTAX, CONTEXT_DLLS, CONTEXT_CLASS FROM CTX_CONTEXT_MST_PP  ");
                query.Append("WHERE RAWID IN (SELECT DISTINCT CONTEXT_RAWID FROM CTX_MST_PP WHERE PAGE_RAWID IN  ");
                query.Append("(SELECT DISTINCT RAWID FROM CTX_CONDITION_MST_PP  ");
                if (!string.IsNullOrEmpty(App_Name))
                {
                    query.AppendFormat(" WHERE APP_NAME='{0}' ", App_Name);
                }
                query.Append(")) ");

                MemoryTool.DataSetRelease(ref dsTemp);
                MemoryTool.DataTableRelease(ref dt);

                dsTemp = Query(query.ToString());
                dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_CONTEXT_MST_PP";
                dsResult.Tables.Add(dt);

                query = new StringBuilder();
                query.Append("SELECT B.PAGE_NAME, B.DC_NAME, C.CONTEXT_ID, C.CONTEXT_NAME, ");
                query.Append("A.CONTROL_TYPE_CD, A.CONTROL_WIDTH, A.CTX_LEVEL, A.INCLUDE_ALL, ");
                query.Append("A.UI_LABEL, A.CHECKBOX_DESC, A.CHECKBOX_SELECT, ");
                query.Append("A.CONTROL_PROPERTY, A.CONTROL_GROUP, A.CONTROL_GROUP_PROPERTY ");
                query.Append("FROM CTX_MST_PP A, CTX_CONDITION_MST_PP B, CTX_CONTEXT_MST_PP C ");
                query.Append("WHERE A.PAGE_RAWID = B.RAWID AND A.CONTEXT_RAWID = C.RAWID ");
                if (!string.IsNullOrEmpty(App_Name))
                {
                    query.AppendFormat(" AND B.APP_NAME='{0}' ", App_Name);
                }

                MemoryTool.DataSetRelease(ref dsTemp);
                MemoryTool.DataTableRelease(ref dt);

                dsTemp = this.Query(query.ToString());
                dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_MST_PP";
                dsResult.Tables.Add(dt);

                query = new StringBuilder();
                query.Append("SELECT PAGE_NAME, DC_NAME, CONTEXT_NAME, UI_LABEL, PARENT_ID, PARENT_NAME, PARENT_WHERE ");
                query.Append("              FROM (SELECT B.PAGE_NAME, B.DC_NAME, C.CONTEXT_NAME, A.UI_LABEL, (SELECT CONTEXT_ID ");
                query.Append("                                                                       FROM CTX_CONTEXT_MST_PP ");
                query.Append("                                                                      WHERE RAWID = D.PARENT_CONTROL) AS PARENT_ID, ");
                query.Append("                           (SELECT CONTEXT_NAME ");
                query.Append("                              FROM CTX_CONTEXT_MST_PP ");
                query.Append("                             WHERE RAWID = D.PARENT_CONTROL) AS PARENT_NAME, D.PARENT_WHERE ");
                query.Append("                      FROM CTX_MST_PP A, CTX_CONDITION_MST_PP B, CTX_CONTEXT_MST_PP C, CTX_COLUMN_MST_PP D ");
                query.Append("                     WHERE A.PAGE_RAWID = B.RAWID AND A.CONTEXT_RAWID = C.RAWID AND A.RAWID = D.CTX_RAWID ");
                if (!string.IsNullOrEmpty(App_Name))
                {
                    query.AppendFormat(" AND B.APP_NAME='{0}' ", App_Name);
                }
                query.Append(" ) ");
                query.Append("             WHERE LENGTH (PARENT_ID) > 0 AND LENGTH (PARENT_NAME) > 0  ");

                MemoryTool.DataSetRelease(ref dsTemp);
                MemoryTool.DataTableRelease(ref dt);

                dsTemp = this.Query(query.ToString());
                dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_COLUMN_MST_PP";
                dsResult.Tables.Add(dt);

                query = new StringBuilder();
                query.Append("SELECT PAGE_NAME, DC_NAME, UI_LABEL, CONTEXT_ID, CONTEXT_NAME, PARENT_ID, PARENT_NAME, WHERE_FIELD, WHERE_VALUE ");
                query.Append("          FROM (SELECT A.APP_NAME, A.PAGE_NAME, A.DC_NAME, B.CONTEXT_ID, B.CONTEXT_NAME, C.UI_LABEL, D.PARENT_CONTROL, D.RAWID, ");
                query.Append("                       (SELECT CONTEXT_ID ");
                query.Append("                          FROM CTX_CONTEXT_MST_PP ");
                query.Append("                         WHERE RAWID = D.PARENT_CONTROL) AS PARENT_ID, (SELECT CONTEXT_NAME ");
                query.Append("                                                                          FROM CTX_CONTEXT_MST_PP ");
                query.Append("                                                                         WHERE RAWID = D.PARENT_CONTROL) AS PARENT_NAME, ");
                query.Append("                       E.WHERE_FIELD, E.WHERE_VALUE ");
                query.Append("                  FROM CTX_CONDITION_MST_PP A, CTX_CONTEXT_MST_PP B, CTX_MST_PP C, CTX_COLUMN_MST_PP D, CTX_SUBCOLUMN_MST_PP E ");
                query.Append("                 WHERE A.RAWID = C.PAGE_RAWID AND B.RAWID = C.CONTEXT_RAWID AND C.RAWID = D.CTX_RAWID ");
                if (!string.IsNullOrEmpty(App_Name))
                {
                    query.AppendFormat(" AND A.APP_NAME='{0}' ", App_Name);
                }
                query.Append("                       AND D.RAWID = E.PARENT_RAWID) ");

                MemoryTool.DataSetRelease(ref dsTemp);
                MemoryTool.DataTableRelease(ref dt);

                dsTemp = this.Query(query.ToString());
                dt = dsTemp.Tables[0].Copy();
                dt.TableName = "CTX_SUBCOLUMN_MST_PP";
                dsResult.Tables.Add(dt);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(dsResult, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dsResult;
        }

        public override DataSet getTimeData()
        {
            var ds = new DataSet();
            try
            {
                var query = @"SELECT CUTOFF_CYCLE, CUTOFF_KIND, CUTOFF_CODE, FROM_TIME, TO_TIME FROM CTX_TIME_MST_PP WHERE use_yn = 'Y' ORDER BY RAWID";

                ds = base.Query(query);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        #endregion

        #region ---- MPA --------------------------------------------------------

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't use MPA Product
         */
        //public override DataSet getMPATableList()
        //{
        //    var ds = new DataSet();
        //    var buf = new StringBuilder();

        //    try
        //    {
        //        buf.Append("    SELECT   distinct table_name                                                      ");
        //        buf.Append("        FROM all_tables                                                               ");
        //        buf.Append("       WHERE owner IN ('BUSANMPA', 'EESDB', 'TANGJUNGMPA', 'EESADM', 'INNOLUX')       ");
        //        buf.Append("         AND table_name NOT LIKE '%PMM'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%RMS'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%LSS'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%0526'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0705'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0729'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0104'                                              ");
        //        buf.Append("         AND table_name NOT LIKE 'BIN%'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%0228'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0724'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0305'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0701'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0807'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%20080731'                                          ");
        //        buf.Append("         AND table_name NOT LIKE '%FDC'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%0627'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0219'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0402'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0219'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0122'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%0115'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%_T'                                                ");
        //        buf.Append("         AND table_name NOT LIKE '%0121'                                              ");
        //        buf.Append("         AND table_name NOT LIKE '%R2R'                                               ");
        //        buf.Append("         AND table_name NOT LIKE 'RMM%'                                               ");
        //        buf.Append("         AND table_name NOT LIKE '%ILS%'                                              ");
        //        buf.Append("    ORDER BY table_name                                                               ");

        //        ds = base.Query(buf.ToString());

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
        //        }
        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    return ds;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't use MPA Product
         */
        //public override DataSet getMPAColumnList(string Tablename)
        //{
        //    var ds = new DataSet();
        //    try
        //    {
        //        var query = @"SELECT   owner, table_name, column_name, data_type, data_length, column_id,
        //                             data_default
        //                        FROM all_tab_columns
        //                       WHERE owner IN ('BUSANMPA', 'EESDB', 'TANGJUNGMPA', 'EESADM', 'INNOLUX')
        //                         AND table_name NOT LIKE '%PMM'
        //                         AND table_name NOT LIKE '%RMS'
        //                         AND table_name NOT LIKE '%LSS'
        //                         AND table_name NOT LIKE '%0526'
        //                         AND table_name NOT LIKE '%0705'
        //                         AND table_name NOT LIKE '%0729'
        //                         AND table_name NOT LIKE '%0104'
        //                         AND table_name NOT LIKE 'BIN%'
        //                         AND table_name NOT LIKE '%0228'
        //                         AND table_name NOT LIKE '%0724'
        //                         AND table_name NOT LIKE '%0305'
        //                         AND table_name NOT LIKE '%0701'
        //                         AND table_name NOT LIKE '%0807'
        //                         AND table_name NOT LIKE '%20080731'
        //                         AND table_name NOT LIKE '%FDC'
        //                         AND table_name NOT LIKE '%0627'
        //                         AND table_name NOT LIKE '%0219'
        //                         AND table_name NOT LIKE '%0402'
        //                         AND table_name NOT LIKE '%0219'
        //                         AND table_name NOT LIKE '%0122'
        //                         AND table_name NOT LIKE '%0115'
        //                         AND table_name NOT LIKE '%_T'
        //                         AND table_name NOT LIKE '%0121'
        //                         AND table_name NOT LIKE '%R2R'
        //                         AND table_name NOT LIKE 'RMM%'
        //                         AND table_name NOT LIKE '%ILS%'
        //                         AND table_name = '" + Tablename + "' ORDER BY table_name, column_id";

        //        ds = base.Query(query);

        //        if (base.ErrorMessage.Length > 0)
        //        {
        //            DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
        //        }
        //        DSUtil.SetResult(ds, 1, "", "");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    return ds;
        //}

        #endregion

        #region ---- DynamicCondition FavoriteCondition -------------------------------------------

        public override DataSet getConditionAppName()
        {
            var ds = new DataSet();
            try
            {
                var query = @"SELECT DISTINCT APP_NAME FROM CTX_CONDITION_MST_PP";

                ds = base.Query(query);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public override DataSet GetPublicDataTypeList(string page_key)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                buf.Append(" SELECT code,name  ");
                buf.Append(" FROM CODE_MST_PP A,  ");
                buf.Append(" (SELECT distinct public_type  ");
                buf.Append("   FROM user_favoritecondition_mst_pp  ");
                buf.Append("  WHERE   ");
                buf.AppendFormat("  page_key = '{0}' ", page_key);

                buf.Append(" ) B ");
                buf.Append(" WHERE A.CATEGORY='FAVORITE_PUBLIC_TYPE' ");
                buf.Append(" AND A.CODE=B.PUBLIC_TYPE ");
                buf.Append(" ORDER BY NAME ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }

            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public override DataSet GetPublicDataValueList(string page_key, string publicDataType)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                buf.Append(" SELECT distinct public_value  ");
                buf.Append("   FROM user_favoritecondition_mst_pp  ");
                buf.Append("  WHERE   ");
                buf.AppendFormat("  page_key = '{0}' ", page_key);
                buf.AppendFormat("  and public_type = '{0}' ", publicDataType);
                buf.Append("  ORDER BY PUBLIC_VALUE   ");

                //buf.Append(" ORDER BY b.CREATE_DTTS DESC ");

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }

            catch (Exception ex)
            {
                throw ex;
            }

            return ds;

        }

        public override DataSet getFavoriteConditionList(string userID, string page_key, string publicDataType, string publicDataValue, string name, bool isPublic)
        {
            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                buf.Append(" SELECT user_id, a.page_key, NAME, dataset_xml, a.AUTO_YN,a.public_type,a.public_value,a.public_yn  ");
                buf.Append("   FROM user_favoritecondition_mst_pp a, user_favoritecondition_page_pp b  ");
                buf.Append("  WHERE a.rawid = b.mst_rawid  ");
                if (!isPublic)
                    buf.AppendFormat("  AND a.user_id = '{0}' ", userID);
                else
                {
                    buf.AppendFormat("  AND a.Public_Type = '{0}' ", publicDataType);
                    buf.AppendFormat("  AND a.Public_Value = '{0}' ", publicDataValue);
                }
                buf.AppendFormat("  AND a.page_key = '{0}' ", page_key);

                if (isPublic)
                    buf.AppendFormat("  AND a.public_yn = '{0}' ", "Y");
                else
                    buf.AppendFormat("  AND a.public_yn = '{0}' ", "N");

                if (name.Length > 0)
                    buf.AppendFormat("  AND b.name = '{0}' ", name);

                var sOrderBy = Configuration.GetGeneralExtention("dynamic_condition_order", "CREATE_DTTS DESC");
                if (sOrderBy.Trim().Length == 0)
                    sOrderBy = "CREATE_DTTS DESC";
                buf.Append(" ORDER BY b." + sOrderBy);

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }

        public override bool CheckName(string user_id, string page_key, string Name)
        {
            var result = false;
            var buf = new StringBuilder();
            try
            {
                buf.Append(" SELECT NAME ");
                buf.Append("   FROM user_favoritecondition_mst_pp a, user_favoritecondition_page_pp b  ");
                buf.Append("  WHERE a.rawid = b.mst_rawid  ");
                buf.AppendFormat("  AND user_id = '{0}' ", user_id);
                buf.AppendFormat("  AND page_key = '{0}' ", page_key);
                buf.AppendFormat("  AND Name = '{0}' ", Name);

                var ds = base.Query(buf.ToString());

                if (ds.Tables[0].Rows.Count > 0)
                {
                    result = true;
                }

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        public override int SaveFavoriteCondition(string user_id, string auto_Apply, string page_key, string Name, string publicDataType, string publicDataValue, string dataset_xml, bool checkName, string _Sequence, bool isPublic)
        {
            var sSequence = "";

            try
            {


                if (checkName) //Name이 중복 되어 확인 후 삭제 후 Insert
                {
                    DeleteFavoriteCondition(user_id, page_key, Name, publicDataType, publicDataValue, isPublic);
                }



                if (_Sequence.Length == 0)
                {
                    base.BeginTrans();

                    sSequence = this.GetSequence(Definition.SEQ_USER_FAVORITECONDITION_MST);
                    var fieldData = new LinkedList();

                    fieldData.Add("rawid", sSequence);
                    fieldData.Add("user_id", user_id);
                    fieldData.Add("page_key", page_key);
                    if (isPublic)
                    {
                        fieldData.Add("public_type", publicDataType);
                        fieldData.Add("public_value", publicDataValue);
                        fieldData.Add("public_yn", "Y");
                    }
                    else
                        fieldData.Add("public_yn", "N");

                    fieldData.Add("auto_yn", auto_Apply);
                    //fieldData.Add("create_dtts", base.GetDBTimeStamp());
                    fieldData.Add("CREATE_DTTS+GETDATE()", "");

                    base.Insert("user_favoritecondition_mst_pp", fieldData);

                    base.Commit();
                }
                else
                    sSequence = _Sequence;

                SaveFavoriteCondition_page(sSequence, dataset_xml, Name);
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return int.Parse(sSequence);
        }

        private void SaveFavoriteCondition_page(string mst_rawid, string dataset_xml, string Name)
        {
            try
            {
                base.BeginTrans();

                var sSequence = this.GetSequence(Definition.SEQ_USER_FAVORITECONDITION_PAG);

                var fieldData = new LinkedList();

                fieldData.Add("rawid", sSequence);
                fieldData.Add("mst_rawid", Convert.ToInt32(mst_rawid));
                fieldData.Add("dataset_xml", dataset_xml);
                fieldData.Add("name", Name);
                //fieldData.Add("create_dtts", base.GetDBTimeStamp());
                fieldData.Add("CREATE_DTTS+GETDATE()", "");

                base.Insert("user_favoritecondition_page_pp", fieldData);

                base.Commit();


            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }
        }
        
        public override int DeleteFavoriteCondition(string user_id, string page_key, string Name, string publicDataType, string publicDataValue, bool isPublic)
        {
            try
            {
                base.BeginTrans();

                var ds = new DataSet();
                var fieldWhere = new LinkedList();
                var sbQuery = new StringBuilder();

                sbQuery.Append(" SELECT DISTINCT mst_rawid             ");
                sbQuery.Append(" FROM user_favoritecondition_mst_pp a, ");
                sbQuery.Append(" user_favoritecondition_page_pp b      ");
                sbQuery.Append(" WHERE a.rawid = b.mst_rawid           ");
                sbQuery.Append(" AND a.user_id = @user_id              ");
                sbQuery.Append(" AND a.page_key = @page_key            ");
                sbQuery.Append(" AND b.NAME = @Name                    ");
                if (isPublic)
                {
                    sbQuery.Append(" AND a.public_type = @public_type      ");
                    sbQuery.Append(" AND a.public_value = @public_value    ");
                }
                sbQuery.Append(" AND a.public_yn = @public_yn    ");

                fieldWhere.Clear();
                fieldWhere.Add("user_id", user_id);
                fieldWhere.Add("page_key", page_key);
                fieldWhere.Add("Name", Name);
                if (isPublic)
                {
                    fieldWhere.Add("public_type", publicDataType);
                    fieldWhere.Add("public_value", publicDataValue);
                    fieldWhere.Add("public_yn", "Y");
                }
                else
                    fieldWhere.Add("public_yn", "N");

                ds = base.Query(sbQuery.ToString(), fieldWhere);


                var whereData = new LinkedList();
                var whereQuery = "        WHERE mst_rawid = @mst_rawid ";

                whereData.Add("mst_rawid", ds.Tables[0].Rows[0]["mst_rawid"].ToString());
                Delete("user_favoritecondition_page_pp", whereQuery, whereData);

                base.Delete("user_favoritecondition_page_pp", whereQuery, whereData);


                var whereData1 = new LinkedList();
                whereQuery = "        WHERE rawid = @mst_rawid  ";
                whereData1.Add("mst_rawid", ds.Tables[0].Rows[0]["mst_rawid"].ToString());

                Delete("user_favoritecondition_mst_pp", whereQuery, whereData1);

                base.Delete("user_favoritecondition_mst_pp", whereQuery, whereData1);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return 1;
        }

        #endregion

        #endregion
    }
}
