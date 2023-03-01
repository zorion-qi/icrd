using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using BISTel.PeakPerformance.Client.SQLHandler;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;

/// <summary>
/// Name     : 
/// Contents : 
/// Author   : 
/// Create   : 
/// Modify   : 
/// </summary>
namespace BISTel.Common.Data.Server
{
    public class EqpRegister : DataBase
    {

        #region Eqp Info

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist EQP_MST_PP.MAX_PROCESS_TIME Column
         */
        //public DataSet GetEqpInfos(string line, string areaCD, string eqpModel, string eqpType)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    string sWhere = "";
        //    DataSet dsResult = new DataSet();

        //    #region Where Condition
        //    //sWhere = " AND A.USED_YN = 'Y' ";

        //    if (line.Length > 0)
        //    {
        //        sWhere += " AND A.LINE =:vLINE ";
        //        whereFieldData.Add("vLINE", line);
        //    }
        //    if (areaCD.Length > 0)
        //    {
        //        sWhere += " AND A.AREA_CD =:vAREA_CD ";
        //        whereFieldData.Add("vAREA_CD", areaCD);

        //    }
        //    if (eqpModel.Length > 0)
        //    {
        //        sWhere += " AND A.EQP_MODEL =:vEQP_MODEL ";
        //        whereFieldData.Add("vEQP_MODEL", eqpModel);

        //    }
        //    if (eqpType.Length > 0)
        //    {
        //        sWhere += " AND A.EQP_TYPE =:vEQP_TYPE ";
        //        whereFieldData.Add("vEQP_TYPE", eqpType);

        //    }
        //    #endregion

        //    #region EQP QUERY
        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append("SELECT                           ");
        //    sbQuery.Append("        RAWID,                   ");
        //    sbQuery.Append("        EQP_ID,                  ");
        //    sbQuery.Append("        MODULE_NAME,             ");
        //    sbQuery.Append("        MODULE_ID,               ");
        //    sbQuery.Append("        ALIAS,                   ");
        //    sbQuery.Append("        PARENT,                  ");
        //    sbQuery.Append("        LINE,                    ");
        //    sbQuery.Append("        AREA_CD,                 ");
        //    sbQuery.Append("        (SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='AREA' AND CODE=AREA_CD) AREA,                 ");
        //    sbQuery.Append("        BAY,                     ");
        //    sbQuery.Append("        EQP_MODEL,               ");
        //    sbQuery.Append("        EQP_TYPE,                ");
        //    sbQuery.Append("        MODULE_TYPE_CD,          ");
        //    sbQuery.Append("        (SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='MODULE_TYPE' AND CODE=MODULE_TYPE_CD) MODULE_TYPE,                 ");
        //    sbQuery.Append("        DESCRIPTION,             ");
        //    sbQuery.Append("        USED_YN,                 ");
        //    sbQuery.Append("        MODULE_LEVEL,            ");
        //    sbQuery.Append("        PROCESS_TYPE_CD,         ");
        //    sbQuery.Append("        (SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='PROCESS_TYPE' AND CODE=PROCESS_TYPE_CD) PROCESS_TYPE,                 ");
        //    sbQuery.Append("        MODULE_MODEL_RAWID,      ");
        //    sbQuery.Append("        MODEL_VER_RAWID,         ");
        //    sbQuery.Append("        (SELECT MODEL_VERSION_NAME FROM MODEL_VER_MST_PP WHERE RAWID=MODEL_VER_RAWID) MODEL_VER,                 ");
        //    sbQuery.Append("        DEFAULT_MODEL_YN,        ");
        //    sbQuery.Append("        EVENT_DATA_TIMEOUT,      ");
        //    sbQuery.Append("        TRACE_DATA_TIMEOUT,      ");
        //    sbQuery.Append("        CREATE_DTTS,             ");
        //    sbQuery.Append("        CREATE_BY,               ");
        //    sbQuery.Append("        LAST_UPDATE_DTTS,        ");
        //    sbQuery.Append("        LAST_UPDATE_BY,          ");
        //    sbQuery.Append("        MAX_PROCESS_TIME         ");
        //    sbQuery.Append("FROM EQP_MST_PP  A               ");
        //    sbQuery.Append("WHERE                            ");
        //    sbQuery.Append("        A.DISPLAY_YN = 'Y' AND MODULE_LEVEL IS NOT NULL ");

        //    if (sWhere.Length > 0)
        //    {
        //        sbQuery.Append(sWhere);
        //    }

        //    sbQuery.Append("ORDER BY                         ");
        //    sbQuery.Append("        EQP_ID,                  ");
        //    sbQuery.Append("        MODULE_LEVEL             "); 

        //    DataSet dsEQP = base.Query(sbQuery.ToString(), whereFieldData);
        //    if (base.ErrorMessage.Length > 0)
        //    {
        //        DSUtil.SetResult(dsResult,0,"",base.ErrorMessage);
        //        return dsResult;
        //    }

        //    dsEQP.Tables[0].TableName ="EQP";
        //    dsResult.Tables.Add(dsEQP.Tables[0].Copy());

        //    #endregion

        //    #region EQP EXT QUERY
        //    sbQuery = new StringBuilder();

        //    sbQuery.Append("SELECT                       ");
        //    sbQuery.Append("        A.RAWID EQP_RAWID,   ");
        //    sbQuery.Append("        B.RAWID,             ");
        //    sbQuery.Append("        B.KEY,               ");
        //    sbQuery.Append("        B.VALUE              ");
        //    sbQuery.Append("FROM EQP_MST_PP A,           ");
        //    sbQuery.Append("        EQP_SUB_MST_PP B     ");
        //    sbQuery.Append("WHERE A.RAWID = B.EQP_RAWID  ");
        //    sbQuery.Append("     AND A.DISPLAY_YN = 'Y'  ");  

        //    if (sWhere.Length > 0)
        //    {
        //        sbQuery.Append(sWhere);
        //    }

        //    sbQuery.Append("ORDER BY EQP_RAWID           ");

        //    DataSet dsEqpExt = base.Query(sbQuery.ToString(), whereFieldData);
        //    if (base.ErrorMessage.Length > 0)
        //    {
        //        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
        //        return dsResult;
        //    }

        //    dsEqpExt.Tables[0].TableName = "EQP_EXT";
        //    dsResult.Tables.Add(dsEqpExt.Tables[0].Copy());

        //    #endregion

        //    #region EQP EXT KEY QUERY
        //    sbQuery = new StringBuilder();

        //    sbQuery.Append("SELECT                                    ");
        //    sbQuery.Append("	'ALL' APPLICATION_NAME,           ");
        //    sbQuery.Append("	A.RAWID,                          ");
        //    sbQuery.Append("	A.SUB_NAME,                       ");
        //    sbQuery.Append("	A.SUB_TYPE,                       ");
        //    sbQuery.Append("	A.DISPLAY_MEMBER,                 ");
        //    sbQuery.Append("	A.VALUE_MEMBER,                   ");
        //    sbQuery.Append("	A.SQL_STATEMENT,                  ");
        //    sbQuery.Append("	A.COMBO_VALUE,                    ");
        //    sbQuery.Append("	A.FORMAT,                         ");
        //    sbQuery.Append("	A.CLASS_NAME,                     ");
        //    sbQuery.Append("	A.DESCRIPTION                     ");
        //    sbQuery.Append("FROM EQP_SUB_KEY_MST_PP A,                ");
        //    sbQuery.Append("	EQP_SUB_KEY_LINK_MST_PP B         ");
        //    sbQuery.Append("WHERE A.RAWID = B.EQP_SUB_KEY_RAWID AND   ");
        //    sbQuery.Append("	APPLICATION_CD = 'ALL'            ");
        //    sbQuery.Append("UNION ALL                                 ");
        //    sbQuery.Append("SELECT C.NAME APPLICATION_NAME,           ");
        //    sbQuery.Append("	A.RAWID,                          ");
        //    sbQuery.Append("	A.SUB_NAME,                       ");
        //    sbQuery.Append("	A.SUB_TYPE,                       ");
        //    sbQuery.Append("	A.DISPLAY_MEMBER,                 ");
        //    sbQuery.Append("	A.VALUE_MEMBER,                   ");
        //    sbQuery.Append("	A.SQL_STATEMENT,                  ");
        //    sbQuery.Append("	A.COMBO_VALUE,                    ");
        //    sbQuery.Append("	A.FORMAT,                         ");
        //    sbQuery.Append("	A.CLASS_NAME,                     ");
        //    sbQuery.Append("	A.DESCRIPTION                     ");
        //    sbQuery.Append("FROM EQP_SUB_KEY_MST_PP A,                ");
        //    sbQuery.Append("	EQP_SUB_KEY_LINK_MST_PP B,        ");
        //    sbQuery.Append("	CODE_MST_PP C                     ");
        //    sbQuery.Append("WHERE A.RAWID = B.EQP_SUB_KEY_RAWID AND   ");
        //    sbQuery.Append("	APPLICATION_CD = C.CODE AND       ");
        //    sbQuery.Append("	C.CATEGORY='APPLICATION'          ");
        //    sbQuery.Append("ORDER BY APPLICATION_NAME                 ");

        //    DataSet dsEqpExtKey = base.Query(sbQuery.ToString(),new LinkedList());
        //    if (base.ErrorMessage.Length > 0)
        //    {
        //        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
        //        return dsResult;
        //    }

        //    dsEqpExtKey.Tables[0].TableName = "EQP_EXT_KEY";
        //    dsResult.Tables.Add(dsEqpExtKey.Tables[0].Copy());

        //    #endregion

        //    #region EQP EXT APP QUERY
        //    sbQuery = new StringBuilder();

        //    sbQuery.Append("SELECT                       ");
        //    sbQuery.Append("        DISTINCT B.NAME      ");
        //    sbQuery.Append("FROM EQP_SUB_KEY_LINK_MST_PP A,           ");
        //    sbQuery.Append("        CODE_MST_PP B     ");
        //    sbQuery.Append("WHERE A.APPLICATION_CD = B.CODE AND ");
        //    sbQuery.Append("      B.CATEGORY = 'APPLICATION' ");
        //    sbQuery.Append("ORDER BY B.NAME           ");

        //    DataSet dsEqpExtApp = base.Query(sbQuery.ToString(),new LinkedList());
        //    if (base.ErrorMessage.Length > 0)
        //    {
        //        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
        //        return dsResult;
        //    }

        //    dsEqpExtApp.Tables[0].TableName = "EQP_EXT_APP";
        //    dsResult.Tables.Add(dsEqpExtApp.Tables[0].Copy());

        //    #endregion

        //    DSUtil.SetResult(dsResult, 1, "", "");
        //    return dsResult;

        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist EQP_MST_PP.MAX_PROCESS_TIME Column
         */
        //public DataSet GetEqpInfo(string module_Name,string rawID)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    string sWhere = "";
        //    if (module_Name.Length > 0)
        //    {
        //        whereFieldData.Add("MODULE_NAME", module_Name);
        //        sWhere = " AND MODULE_NAME=:MODULE_NAME";
        //    }
        //    if (rawID.Length > 0)
        //    {
        //        whereFieldData.Add("RAWID", rawID);
        //        sWhere = " AND EQP_ID =(SELECT EQP_ID FROM EQP_MST_PP WHERE RAWID=:RAWID AND DISPLAY_YN = 'Y' )";
        //    }
        //    DataSet dsResult = new DataSet();

        //    #region EQP QUERY
        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append("SELECT                           ");
        //    sbQuery.Append("        RAWID,                   ");
        //    sbQuery.Append("        EQP_ID,                  ");
        //    sbQuery.Append("        MODULE_NAME,             ");
        //    sbQuery.Append("        MODULE_ID,               ");
        //    sbQuery.Append("        ALIAS,                   ");
        //    sbQuery.Append("        PARENT,                  ");
        //    sbQuery.Append("        LINE,                    ");
        //    sbQuery.Append("        AREA_CD,                 ");
        //    sbQuery.Append("        (SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='AREA' AND CODE=AREA_CD) AREA,                 ");
        //    sbQuery.Append("        BAY,                     ");
        //    sbQuery.Append("        EQP_MODEL,               ");
        //    sbQuery.Append("        EQP_TYPE,                ");
        //    sbQuery.Append("        MODULE_TYPE_CD,          ");
        //    sbQuery.Append("        (SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='MODULE_TYPE' AND CODE=MODULE_TYPE_CD) MODULE_TYPE,                 ");
        //    sbQuery.Append("        DESCRIPTION,             ");
        //    sbQuery.Append("        USED_YN,                 ");
        //    sbQuery.Append("        MODULE_LEVEL,            ");
        //    sbQuery.Append("        PROCESS_TYPE_CD,         ");
        //    sbQuery.Append("        (SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='PROCESS_TYPE' AND CODE=PROCESS_TYPE_CD) PROCESS_TYPE,                 ");
        //    sbQuery.Append("        MODULE_MODEL_RAWID,      ");
        //    sbQuery.Append("        MODEL_VER_RAWID,         ");
        //    sbQuery.Append("        (SELECT MODEL_VERSION_NAME FROM MODEL_VER_MST_PP WHERE RAWID=MODEL_VER_RAWID) MODEL_VER,                 ");
        //    sbQuery.Append("        DEFAULT_MODEL_YN,        ");
        //    sbQuery.Append("        EVENT_DATA_TIMEOUT,      ");
        //    sbQuery.Append("        TRACE_DATA_TIMEOUT,      ");
        //    sbQuery.Append("        CREATE_DTTS,             ");
        //    sbQuery.Append("        CREATE_BY,               ");
        //    sbQuery.Append("        LAST_UPDATE_DTTS,        ");
        //    sbQuery.Append("        LAST_UPDATE_BY,          ");
        //    sbQuery.Append("        MAX_PROCESS_TIME         ");
        //    sbQuery.Append("FROM EQP_MST_PP  A               ");
        //    //sbQuery.Append("WHERE PARENT IS NOT NULL AND     ");
        //    sbQuery.Append("WHERE                            ");
        //    sbQuery.Append("        A.DISPLAY_YN = 'Y' AND MODULE_LEVEL IS NOT NULL ");

        //    sbQuery.Append(sWhere);

        //    sbQuery.Append(" ORDER BY                         ");
        //    sbQuery.Append("                                 ");
        //    sbQuery.Append("        EQP_ID,                  ");
        //    sbQuery.Append("        MODULE_LEVEL             ");

        //    DataSet dsEQP = base.Query(sbQuery.ToString(), whereFieldData);
        //    if (base.ErrorMessage.Length > 0)
        //    {
        //        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
        //        return dsResult;
        //    }

        //    dsEQP.Tables[0].TableName = "EQP";
        //    dsResult.Tables.Add(dsEQP.Tables[0].Copy());

        //    #endregion

        //    #region EQP EXT QUERY

        //    sWhere = "";
        //    whereFieldData.Clear();

        //    if (module_Name.Length > 0)
        //    {
        //        whereFieldData.Add("MODULE_NAME", module_Name);
        //        sWhere = " AND A.MODULE_NAME=:MODULE_NAME ";
        //    }
        //    if (rawID.Length > 0)
        //    {
        //        whereFieldData.Add("RAWID", rawID);
        //        sWhere = " AND A.EQP_ID =(SELECT EQP_ID FROM EQP_MST_PP WHERE RAWID=:RAWID AND DISPLAY_YN = 'Y' ) ";
        //    }


        //    sbQuery = new StringBuilder();

        //    sbQuery.Append("SELECT                       ");
        //    sbQuery.Append("        A.RAWID EQP_RAWID,   ");
        //    sbQuery.Append("        B.RAWID,             ");
        //    sbQuery.Append("        B.KEY,               ");
        //    sbQuery.Append("        B.VALUE              ");
        //    sbQuery.Append("FROM EQP_MST_PP A,           ");
        //    sbQuery.Append("        EQP_SUB_MST_PP B     ");
        //    sbQuery.Append("WHERE A.RAWID = B.EQP_RAWID  ");
        //    sbQuery.Append("      AND A.DISPLAY_YN = 'Y' ");
        //    sbQuery.Append(sWhere);


        //    sbQuery.Append(" ORDER BY EQP_RAWID           ");

        //    DataSet dsEqpExt = base.Query(sbQuery.ToString(), whereFieldData);
        //    if (base.ErrorMessage.Length > 0)
        //    {
        //        DSUtil.SetResult(dsResult, 0, "", base.ErrorMessage);
        //        return dsResult;
        //    }

        //    dsEqpExt.Tables[0].TableName = "EQP_EXT";
        //    dsResult.Tables.Add(dsEqpExt.Tables[0].Copy());

        //    #endregion

        //    DSUtil.SetResult(dsResult, 1, "", "");
        //    return dsResult;

        //}
        public DataSet GetUnique(string sEqpId, string sModule_name)
        {
            LinkedList whereField = new LinkedList();
            StringBuilder sbSQL = new StringBuilder();

            sbSQL.Append(" SELECT *                           ");
            sbSQL.Append("   FROM EQP_MST_PP                  ");
            sbSQL.Append("  WHERE EQP_ID      = :vEQPID       ");
            sbSQL.Append("    AND MODULE_NAME = :vMODULE_NAME ");
            sbSQL.Append("    AND ROWNUM = 1                  ");
            sbSQL.Append("    AND DISPLAY_YN = 'Y'            ");


            whereField.Clear();
            whereField.Add("vEQPID", sEqpId);
            whereField.Add("vMODULE_NAME", sModule_name);

            DataSet ds = base.Query(sbSQL.ToString(), whereField);
            if (base.ErrorMessage.Length > 0)
            {
                DSUtil.SetResult(ds, 0, "", base.ErrorMessage.ToString());
                return ds;
            }

            DSUtil.SetResult(ds, 1, "", "");

            return ds;
        }
        #endregion

        #region Eqp Save
        private bool DeleteEquipment(string rawID)
        {
            LinkedList fieldData = new LinkedList();
            fieldData.Add("vRAWID", rawID);
            DataSet ds = base.Query("SELECT RAWID,PARENT FROM EQP_MST_PP WHERE PARENT = :vRAWID AND DISPLAY_YN = 'Y' ",fieldData);
            if (base.ErrorMessage.Length == 0)
            {

                base.Delete("EQP_MST_PP", "WHERE RAWID=:vRAWID", fieldData);
                base.Delete("EQP_SUB_MST_PP", "WHERE EQP_RAWID=:vRAWID", fieldData);
                if (base.ErrorMessage.Length > 0)
                    return false;
            }
            else
                return false;
            return true;
        }
        public DataSet SaveEqpInfos(DataSet ds,byte[] condition)
        {

            //Multi Row Data를 처리 하려 했으나 하나의 row씩 입력 하기 때문에 싱글 처리 했음.


            DataSet dsReturn = new DataSet();

            LinkedList dataCondition = new LinkedList();
            dataCondition.SetSerialData(condition);

            try
            {
                base.BeginTrans();
                LinkedList fieldData = new LinkedList();
                LinkedList whereData = new LinkedList();
                StringBuilder sbQuery = new StringBuilder();

                string eqpRawID = "-1";


                string USER_RAWID = dataCondition["USER_RAWID"].ToString();

                #region Delete

                if (ds.Tables["DELETE"] != null)
                {
                    foreach (DataRow dr in ds.Tables["DELETE"].Rows)
                    {
                        eqpRawID = dr["RAWID"].ToString();

                        if (DeleteEquipment(dr["RAWID"].ToString()) == false)
                        {
                            DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                            base.RollBack();
                            return dsReturn;
                        }
                    }
                }
                #endregion

                #region Modify
                if (ds.Tables["MODIFY"] != null)
                {

                    foreach (DataRow dr in ds.Tables["MODIFY"].Rows)
                    {
                        fieldData.Clear();
                        whereData.Clear();

                        eqpRawID = dr["RAWID"].ToString();

                        string sEqp_ID = dr["EQP_ID"].ToString();
                        string sEqpModel = dr["EQP_MODEL"].ToString();
                        string sEqpModelVer_RawID = dr["MODEL_VER_RAWID"].ToString();
                        string sLine = dr["LINE"].ToString();
                        string sAreaCD = dr["AREA_CD"].ToString();
                        string sBay = dr["BAY"].ToString();

                        string sModule_Name = dr["MODULE_NAME"].ToString();
                        string sParent = dr["PARENT"].ToString();
                        string sModule_Level = dr["MODULE_LEVEL"].ToString();



                        SetFieldData(fieldData, "MODULE_NAME", dr);
                        SetFieldData(fieldData, "MODULE_ID", dr);
                        SetFieldData(fieldData, "ALIAS", dr);
                        SetFieldData(fieldData, "PARENT", dr);
                        SetFieldData(fieldData, "LINE", dr);
                        SetFieldData(fieldData, "AREA_CD", dr);
                        SetFieldData(fieldData, "BAY", dr);
                        SetFieldData(fieldData, "EQP_MODEL", dr);
                        SetFieldData(fieldData, "EQP_TYPE", dr);
                        SetFieldData(fieldData, "MODULE_TYPE_CD", dr);
                        SetFieldData(fieldData, "DESCRIPTION", dr);
                        SetFieldData(fieldData, "USED_YN", dr);
                        SetFieldData(fieldData, "MODULE_LEVEL", dr);
                        SetFieldData(fieldData, "PROCESS_TYPE_CD", dr);
                        SetFieldData(fieldData, "MODULE_MODEL_RAWID", dr);
                        SetFieldData(fieldData, "MODEL_VER_RAWID", dr);
                        SetFieldData(fieldData, "DEFAULT_MODEL_YN", dr);
                        SetFieldData(fieldData, "EVENT_DATA_TIMEOUT", dr);
                        SetFieldData(fieldData, "TRACE_DATA_TIMEOUT", dr);
                        SetFieldData(fieldData, "MAX_PROCESS_TIME", dr);

                        fieldData.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");
                        fieldData.Add("LAST_UPDATE_BY", USER_RAWID);

                        SetFieldData(whereData, "vRAWID", dr);

                        base.Update("EQP_MST_PP", fieldData, " WHERE RAWID =:vRAWID ", whereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                            base.RollBack();
                            return dsReturn;
                        }
                        if (dataCondition["EQP_ID"] != null)
                        {
                            string sORG_EqpID = dataCondition["EQP_ID"].ToString();
                            if (sParent.Length == 0 && sModule_Level == "0")
                            {
                                fieldData = new LinkedList();
                                fieldData.Add("EQP_ID", sModule_Name);
                                fieldData.Add("EQP_MODEL", sEqpModel);
                                fieldData.Add("MODEL_VER_RAWID", sEqpModelVer_RawID);
                                fieldData.Add("LINE", sLine);
                                fieldData.Add("AREA_CD", sAreaCD);
                                fieldData.Add("BAY", sBay);
                                whereData = new LinkedList();
                                whereData.Add("EQP_ID", sORG_EqpID);

                                base.Update("EQP_MST_PP", fieldData, "WHERE EQP_ID='"+sORG_EqpID+"'" , new LinkedList());

                                if (base.ErrorMessage.Length > 0)
                                {
                                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                                    base.RollBack();
                                    return dsReturn;
                                }
                            }
                        }
                    }


                }
                if (ds.Tables["MODIFY_EXT"] != null)
                {

                    foreach (DataRow dr in ds.Tables["MODIFY_EXT"].Rows)
                    {
                        fieldData.Clear();
                        whereData.Clear();

                        SetFieldData(fieldData, "VALUE", dr, true);
                        SetFieldData(whereData, "vRAWID", dr);

                        base.Update("EQP_SUB_MST_PP", fieldData, " WHERE RAWID =:vRAWID", whereData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                            base.RollBack();
                            return dsReturn;
                        }
                    }
                }

                #endregion

                #region Insert
                if (ds.Tables["INSERT"] != null)
                {
                    foreach (DataRow dr in ds.Tables["INSERT"].Rows)
                    {
                        fieldData.Clear();

                        eqpRawID = base.GetSequence("SEQ_EQP_MST_PP").ToString();

                        SetFieldData(fieldData, "EQP_ID", dr);
                        SetFieldData(fieldData, "MODULE_NAME", dr);
                        SetFieldData(fieldData, "MODULE_ID", dr);
                        SetFieldData(fieldData, "ALIAS", dr);
                        SetFieldData(fieldData, "PARENT", dr);
                        SetFieldData(fieldData, "LINE", dr);
                        SetFieldData(fieldData, "AREA_CD", dr);
                        SetFieldData(fieldData, "BAY", dr);
                        SetFieldData(fieldData, "EQP_MODEL", dr);
                        SetFieldData(fieldData, "EQP_TYPE", dr);
                        SetFieldData(fieldData, "MODULE_TYPE_CD", dr);
                        SetFieldData(fieldData, "DESCRIPTION", dr);
                        SetFieldData(fieldData, "USED_YN", dr);
                        SetFieldData(fieldData, "MODULE_LEVEL", dr);
                        SetFieldData(fieldData, "PROCESS_TYPE_CD", dr);
                        SetFieldData(fieldData, "MODULE_MODEL_RAWID", dr);
                        SetFieldData(fieldData, "MODEL_VER_RAWID", dr);
                        SetFieldData(fieldData, "DEFAULT_MODEL_YN", dr);
                        SetFieldData(fieldData, "EVENT_DATA_TIMEOUT", dr);
                        SetFieldData(fieldData, "TRACE_DATA_TIMEOUT", dr);
                        SetFieldData(fieldData, "MAX_PROCESS_TIME", dr);

                        fieldData.Add("RAWID", eqpRawID.ToString());
                        fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
                        fieldData.Add("CREATE_BY", USER_RAWID);

                        base.Insert("EQP_MST_PP", fieldData);

                        if (base.ErrorMessage.Length > 0)
                        {
                            DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                            base.RollBack();
                            return dsReturn;
                        }
                    }

            }
            if (ds.Tables["INSERT_EXT"] != null)
            {
                foreach (DataRow dr in ds.Tables["INSERT_EXT"].Rows)
                {
                    fieldData.Clear();

                    //                            SetFieldData(fieldData, "EQP_RAWID", dr);
                    SetFieldData(fieldData, "KEY", dr);
                    SetFieldData(fieldData, "VALUE", dr, true);

                    fieldData.Add("RAWID+SEQ_EQP_SUB_MST_PP.NEXTVAL", "");
                    fieldData.Add("EQP_RAWID", eqpRawID);

                    base.Insert("EQP_SUB_MST_PP", fieldData);

                    if (base.ErrorMessage.Length > 0)
                    {
                        DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                        base.RollBack();
                        return dsReturn;
                    }
                }
            }
    
            base.Commit();

            DSUtil.SetResult(dsReturn, 1, "", "");
            #endregion

            }
            catch (Exception ex)
            {
                base.RollBack(ex);
                DSUtil.SetResult(dsReturn, 0, "", ex.Message.ToString());
            }
            finally
            {
                
            }

            return dsReturn;
        }
        private LinkedList SetFieldData(LinkedList linkedData, string fieldName, DataRow dataRow)
        {
            return SetFieldData(linkedData, fieldName, dataRow, false);
        }
        private LinkedList SetFieldData(LinkedList linkedData, string fieldName, DataRow dataRow,bool isAllowEmpty)
        {
            if (dataRow[fieldName] != null && (dataRow[fieldName].ToString().Length > 0 || isAllowEmpty ))
            {
                linkedData.Add(fieldName, dataRow[fieldName].ToString());
            }
            return linkedData;
        }
        #endregion
    }
}
