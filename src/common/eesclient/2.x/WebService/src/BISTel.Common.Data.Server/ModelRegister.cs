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
    public class ModelRegister : DataBase
    {
        #region :Model Version Info

        #endregion

        #region :Model Event Info

        /// <summary>
        /// PP_DC_Model_Event_Info 테이블로 부터 EqpModelVersionIndex 에 해당하는 Event 목록을 가져옵니다.
        /// </summary>
        /// <param name="eqpModelVersionIndex">장비모델 버전 인덱스</param>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist PP_DC_MODEL_EVENT_INFO
         */
        //public DataSet GetModelEventInfoList(string eqpModelVersionIndex)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("eqp_model_version_index", eqpModelVersionIndex);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append(" select   ceid,                                            ");
        //    sbQuery.Append("          event_name,                                      ");
        //    sbQuery.Append("          module_type,                                     ");
        //    sbQuery.Append("          module_id,                                       ");
        //    sbQuery.Append("          description,                                     ");
        //    sbQuery.Append("          (event_name || ' / ' || ceid) eventname_ceid     ");
        //    sbQuery.Append(" from     pp_dc_model_event_info                           ");
        //    sbQuery.Append(" where    eqp_model_version_index=:eqp_model_version_index ");
        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        #endregion

        #region :Model Variable Info

        /// <summary>
        /// PP_DC_Model_Variable_Info 테이블로 부터 EqpModelVersionIndex 에 해당하는 Variable 목록을 가져옵니다.
        /// </summary>
        /// <param name="eqpModelVersionIndex">장비모델 버전 인덱스</param>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist PP_DC_MODEL_VARIABLE_INFO
         */
        //public DataSet GetModelVariableInfoList(string eqpModelVersionIndex)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("eqp_model_version_index", eqpModelVersionIndex);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append(" select   variable_id,                                     ");
        //    sbQuery.Append("          variable_name,                                   ");
        //    sbQuery.Append("          variable_class,                                  ");
        //    sbQuery.Append("          variable_usage,                                  ");
        //    sbQuery.Append("          variable_format_name,                            ");
        //    sbQuery.Append("          base_secs_index,                                 ");
        //    sbQuery.Append("          module_list,                                     ");
        //    sbQuery.Append("          description                                      ");
        //    sbQuery.Append(" from     pp_dc_model_variable_info                        ");
        //    sbQuery.Append(" where    eqp_model_version_index=:eqp_model_version_index ");
        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        #endregion

        #region :Model Vid List

        /// <summary>
        /// MODEL_MST_PP, MODEL_VID_MST_PP 테이블로 부터 VID LIST 에 대한 목록을 가져옵니다
        /// </summary>
        /// <param name="modelRawId">모델에 대한 RAW ID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MODEL_VID_MST_PP
         */
        //public DataSet GetModelVidList(string modelRawId)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("MODEL_RAWID", modelRawId);

        //   StringBuilder sbQuery = new StringBuilder();           
        //   sbQuery.Append("  SELECT	                                                ");
        //   sbQuery.Append("        MODEL_VID_MST_PP.RAWID,	                        ");
        //   sbQuery.Append("        MODEL_VID_MST_PP.MODEL_RAWID,	                "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP.VARIABLE_ID,	                "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP.VARIABLE_NAME,	                "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP.VARIABLE_CLASS,		            ");        
        //   sbQuery.Append("        MODEL_VID_MST_PP.VARIABLE_UNIT,	                "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP.VARIABLE_FORMAT_NAME,	        "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP.BASE_SECS_INDEX,	            "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP.MODULE_LIST,	                "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP.DESCRIPTION,	                "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP.MIN,	                        "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP.MAX,	                        "); 
        //sbQuery.Append("        MODEL_VID_MST_PP.DATA_SOURCE,	                "); 
        //sbQuery.Append("        MODEL_VID_MST_PP.CREATE_DTTS,	                "); 
        //sbQuery.Append("        MODEL_VID_MST_PP.CREATE_BY,	                    "); 
        //sbQuery.Append("        MODEL_VID_MST_PP.LAST_UPDATE_DTTS,	            "); 
        //sbQuery.Append("        MODEL_VID_MST_PP.LAST_UPDATE_BY	                "); 
        //   sbQuery.Append("  FROM    	                                            "); 
        //   sbQuery.Append("        MODEL_VID_MST_PP	                                ");


        //       sbQuery.Append("  WHERE	                                                ");
        //       sbQuery.Append("        MODEL_VID_MST_PP.MODEL_RAWID = :MODEL_RAWID	    ");


        //   return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        /// <summary>
        /// MODEL_VER_MST_PP, MODEL_CEID_MST_PP 로 부터 CEID LIST 에 대한 목록을 가져옵니다.
        /// </summary>
        /// <param name="versionRawId">Version 에 대한 RawID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MODEL_CEID_MST_PP
         */
        //public DataSet GetModelCEIDList(string versionRawId)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("MODEL_VER_RAWID", versionRawId);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append("  SELECT 	    ");
        //    sbQuery.Append("          MODEL_CEID_MST_PP.RAWID, 	                ");
        //    sbQuery.Append("          MODEL_CEID_MST_PP.MODEL_VER_RAWID,        "); 
        //    sbQuery.Append("          MODEL_CEID_MST_PP.CEID, 	                ");           
        //    sbQuery.Append("          MODEL_CEID_MST_PP.EVENT_NAME, 	        ");
        //    sbQuery.Append("          (SELECT NAME FROM CODE_MST_PP WHERE CATEGORY='MODULE_TYPE' AND USE_YN='Y' AND CODE=MODEL_CEID_MST_PP.MODULE_TYPE_CD) MODULE_TYPE_CD, 	    ");           
        //    sbQuery.Append("          MODEL_CEID_MST_PP.MODULE_ID, 	            ");           
        //    sbQuery.Append("          MODEL_CEID_MST_PP.DESCRIPTION, 	        ");           
        //    sbQuery.Append("          MODEL_CEID_MST_PP.CREATE_DTTS, 	        ");           
        //    sbQuery.Append("          MODEL_CEID_MST_PP.CREATE_BY, 	            ");           
        //    sbQuery.Append("          MODEL_CEID_MST_PP.LAST_UPDATE_DTTS, 	    ");           
        //    sbQuery.Append("          MODEL_CEID_MST_PP.LAST_UPDATE_BY 	        ");           
        //    sbQuery.Append("  FROM	                	                        ");           
        // sbQuery.Append("         MODEL_CEID_MST_PP 	                        ");


        //        sbQuery.Append("  WHERE 	                                        ");
        //        sbQuery.Append("        MODEL_CEID_MST_PP.MODEL_VER_RAWID = :MODEL_VER_RAWID 	");

        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}


        /// <summary>
        /// VERSION VID 가 존재하는 MODEL VID LIST 를 가져온다.
        /// </summary>
        /// <param name="versionRawId">Version 에 대한 RawID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MODEL_VID_MST_PP
         */
        //public DataSet GetModelVersionVidList_Exist(string versionRawId)
        //{

        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("MODEL_VER_RAWID", versionRawId);

        //    StringBuilder sbQuery = new StringBuilder();


        //        sbQuery.Append("  SELECT * FROM  ");
        //        sbQuery.Append("      (		  ");
        //        sbQuery.Append("      SELECT	  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.RAWID, MODEL_VID_MST_PP.VARIABLE_ID,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.VARIABLE_NAME,	MODEL_VID_MST_PP.VARIABLE_CLASS,	   ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.VARIABLE_UNIT,	MODEL_VID_MST_PP.VARIABLE_FORMAT_NAME,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.BASE_SECS_INDEX, MODEL_VID_MST_PP.MODULE_LIST,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.DESCRIPTION, MODEL_VID_MST_PP.MIN, MODEL_VID_MST_PP.MAX,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.DATA_SOURCE, MODEL_VID_MST_PP.CREATE_DTTS, MODEL_VID_MST_PP.CREATE_BY,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.LAST_UPDATE_DTTS, MODEL_VID_MST_PP.LAST_UPDATE_BY,'YES' ExistFlag  ");
        //        sbQuery.Append("      FROM      ");
        //        sbQuery.Append("              MODEL_VID_MST_PP  ");

        //        sbQuery.Append("     WHERE  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.RAWID IN  ");
        //        sbQuery.Append("              ( 		  ");
        //        sbQuery.Append("               SELECT MODEL_VER_VID_MST_PP.MODEL_VID_RAWID   ");
        //        sbQuery.Append("               FROM  	MODEL_VER_VID_MST_PP  ");
        //        sbQuery.Append("               WHERE 	MODEL_VER_VID_MST_PP.MODEL_VER_RAWID = :MODEL_VER_RAWID  ");
        //        sbQuery.Append("               )  ");
        //        sbQuery.Append("      union all  ");
        //        sbQuery.Append("      SELECT	  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.RAWID, MODEL_VID_MST_PP.VARIABLE_ID,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.VARIABLE_NAME,	MODEL_VID_MST_PP.VARIABLE_CLASS,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.VARIABLE_UNIT,	MODEL_VID_MST_PP.VARIABLE_FORMAT_NAME,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.BASE_SECS_INDEX, MODEL_VID_MST_PP.MODULE_LIST,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.DESCRIPTION, MODEL_VID_MST_PP.MIN, MODEL_VID_MST_PP.MAX,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.DATA_SOURCE, MODEL_VID_MST_PP.CREATE_DTTS, MODEL_VID_MST_PP.CREATE_BY,  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.LAST_UPDATE_DTTS, MODEL_VID_MST_PP.LAST_UPDATE_BY,'NO' ExistFlag  ");
        //        sbQuery.Append("      FROM     ");
        //        sbQuery.Append("              MODEL_VID_MST_PP  ");
        //        sbQuery.Append("     WHERE  ");
        //        sbQuery.Append("              MODEL_VID_MST_PP.RAWID NOT IN  ");
        //        sbQuery.Append("              ( 				  ");
        //        sbQuery.Append("               SELECT MODEL_VER_VID_MST_PP.MODEL_VID_RAWID   ");
        //        sbQuery.Append("               FROM  	MODEL_VER_VID_MST_PP  ");
        //        sbQuery.Append("               WHERE 	MODEL_VER_VID_MST_PP.MODEL_VER_RAWID = :MODEL_VER_RAWID  ");
        //        sbQuery.Append("              )  ");
        //        sbQuery.Append("      ) TABLEUNION  ");
        //        sbQuery.Append("      order by TABLEUNION.RAWID  ");


        //    return base.Query(sbQuery.ToString(), whereFieldData);

        //}

        /// <summary>
        /// VERSION VID 가 존재하지 않은 MODEL VID LIST 를 가져온다.
        /// </summary>
        /// <param name="versionRawId">Version 에 대한 RawID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MODEL_VID_MST_PP
         */
        //public DataSet GetModelVersionVidList_NotExist(string versionRawId)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("MODEL_VER_RAWID", versionRawId);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append("  SELECT ");
        //    sbQuery.Append("          MODEL_VID_MST_PP.RAWID, MODEL_VID_MST_PP.VARIABLE_ID, ");
        //    sbQuery.Append("          MODEL_VID_MST_PP.VARIABLE_NAME,	MODEL_VID_MST_PP.VARIABLE_CLASS, ");
        //    sbQuery.Append("          MODEL_VID_MST_PP.VARIABLE_UNIT,	MODEL_VID_MST_PP.VARIABLE_FORMAT_NAME, ");
        //    sbQuery.Append("          MODEL_VID_MST_PP.BASE_SECS_INDEX, MODEL_VID_MST_PP.MODULE_LIST, ");
        //    sbQuery.Append("          MODEL_VID_MST_PP.DESCRIPTION, MODEL_VID_MST_PP.MIN, MODEL_VID_MST_PP.MAX, ");
        //    sbQuery.Append("          MODEL_VID_MST_PP.DATA_SOURCE, MODEL_VID_MST_PP.CREATE_DTTS, MODEL_VID_MST_PP.CREATE_BY, ");
        //    sbQuery.Append("          MODEL_VID_MST_PP.LAST_UPDATE_DTTS, MODEL_VID_MST_PP.LAST_UPDATE_BY,'NO' ExistFlag ");
        //    sbQuery.Append("  FROM     ");
        //    sbQuery.Append("          MODEL_VID_MST_PP ");
        //    sbQuery.Append("  WHERE ");
        //    sbQuery.Append("          MODEL_VID_MST_PP.RAWID NOT IN ");
        //    sbQuery.Append("          (            		 ");
        //    sbQuery.Append("           SELECT  MODEL_VER_VID_MST_PP.MODEL_VID_RAWID  ");
        //    sbQuery.Append("           FROM    MODEL_VER_VID_MST_PP ");
        //    sbQuery.Append("           WHERE   MODEL_VER_VID_MST_PP.MODEL_VER_RAWID = :MODEL_VER_RAWID  ");
        //    sbQuery.Append("          ) ");
        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        /// <summary>
        /// Module Model 에 대한 Description 을 변경 한다.
        /// </summary>
        /// <param name="modelRawId">모델에 대한 RAW ID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MODULE_MODEL_MST_PP
         */
        //public DataSet GetModuleModelInfo(string modelRawId)
        //{

        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("MODEL_RAWID", modelRawId);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append("    SELECT  ");
        //    sbQuery.Append("               MODULE_MODEL_MST_PP.RAWID, ");
        //    sbQuery.Append("               MODULE_MODEL_MST_PP.MODEL_RAWID, ");
        //    sbQuery.Append("               MODULE_MODEL_MST_PP.MODULE_MODEL_NAME, ");
        //    sbQuery.Append("               MODULE_MODEL_MST_PP.DESCRIPTION, ");
        //    sbQuery.Append("               MODULE_MODEL_MST_PP.CREATE_DTTS, ");
        //    sbQuery.Append("               MODULE_MODEL_MST_PP.CREATE_BY, ");
        //    sbQuery.Append("               MODULE_MODEL_MST_PP.LAST_UPDATE_DTTS, ");
        //    sbQuery.Append("               MODULE_MODEL_MST_PP.LAST_UPDATE_BY ");
        //    sbQuery.Append("       FROM ");
        //    sbQuery.Append("               MODULE_MODEL_MST_PP ");

            
        //        sbQuery.Append("       WHERE ");
        //        sbQuery.Append("               MODULE_MODEL_MST_PP.MODEL_RAWID = :MODEL_RAWID	 ");
            

        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        /// <summary>
        /// CATEGORY 에 대한 CODE LIST검색
        /// </summary>
        /// <param name="category">category</param>
        /// <returns>DataSet</returns>
        public DataSet GetCodeListData(string[] category)
        {
            int     count           =   0;
            int     categoryCount   =   0;
            string  whereQuery      =   null; //Where Query

            categoryCount = category.Length;            

            whereQuery = "WHERE ";
            for(count = 0 ; count < categoryCount ; count++)
            {
                if (count == 0)
                {
                    whereQuery += "CATEGORY ='" + category[count] + "' ";
                }
                else
                {
                    whereQuery += "OR CATEGORY ='" + category[count] + "' ";
                }               
            }

            return base.Query("SELECT * FROM CODE_MST_PP " + whereQuery);
            
        }

        /// <summary>
        /// Line List
        /// </summary>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist EQP_MST_PP.AREA_CD Column
         */
        //public DataSet GetLineListData()
        //{
        //   StringBuilder sbQuery = new StringBuilder();
        //   sbQuery.Append("    SELECT ");
        //   sbQuery.Append("    EQP_MST_PP.RAWID, ");
        //   sbQuery.Append("    EQP_MST_PP.EQP_ID, ");
        //   sbQuery.Append("    EQP_MST_PP.MODULE_NAME, ");
        //   sbQuery.Append("    EQP_MST_PP.MODULE_ID, ");
        //   sbQuery.Append("    EQP_MST_PP.ALIAS, ");
        //   sbQuery.Append("    EQP_MST_PP.PARENT, ");
        //   sbQuery.Append("    EQP_MST_PP.LINE, ");
        //   sbQuery.Append("    (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='AREA' AND CODE_MST_PP.CODE= EQP_MST_PP.AREA_CD) AREA, ");
        //   sbQuery.Append("    EQP_MST_PP.AREA_CD, ");
        //   sbQuery.Append("     EQP_MST_PP.BAY, ");
        //   sbQuery.Append("    EQP_MST_PP.EQP_MODEL, ");
        //   sbQuery.Append("    EQP_MST_PP.EQP_TYPE, ");
        //   sbQuery.Append("    (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='MODULE_TYPE' AND CODE_MST_PP.CODE= EQP_MST_PP.MODULE_TYPE_CD) MODULE_TYPE ");	  	  
        //   sbQuery.Append("    FROM ");
        //   sbQuery.Append("    EQP_MST_PP ");
        //   sbQuery.Append("    WHERE DISPLAY_YN = 'Y' ");

        //   return base.Query(sbQuery.ToString());
        //}

        /// <summary>
        /// Line List
        /// </summary>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MES_EQP_MST_PP
         */
        //public DataSet GetLineListDataFromMES()
        //{
        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append("    SELECT ");
        //    sbQuery.Append("    MES_EQP_MST_PP.RAWID, ");
        //    sbQuery.Append("    MES_EQP_MST_PP.EQP_ID, ");
        //    sbQuery.Append("    MES_EQP_MST_PP.MODULE_NAME, ");
        //    sbQuery.Append("    MES_EQP_MST_PP.MODULE_ID, ");
        //    sbQuery.Append("    MES_EQP_MST_PP.ALIAS, ");
        //    sbQuery.Append("    MES_EQP_MST_PP.PARENT, ");
        //    sbQuery.Append("    MES_EQP_MST_PP.LINE, ");
        //    sbQuery.Append("    (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='AREA' AND CODE_MST_PP.CODE= MES_EQP_MST_PP.AREA_CD) AREA, ");
        //    sbQuery.Append("    MES_EQP_MST_PP.AREA_CD, ");
        //    sbQuery.Append("     MES_EQP_MST_PP.BAY, ");
        //    sbQuery.Append("    MES_EQP_MST_PP.EQP_MODEL, ");
        //    sbQuery.Append("    MES_EQP_MST_PP.EQP_TYPE, ");
        //    sbQuery.Append("    (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='MODULE_TYPE' AND CODE_MST_PP.CODE= MES_EQP_MST_PP.MODULE_TYPE_CD) MODULE_TYPE ");
        //    sbQuery.Append("    FROM ");
        //    sbQuery.Append("    MES_EQP_MST_PP ");

        //    return base.Query(sbQuery.ToString());
        //}

        /// <summary>
        /// EQP REGISTER EQPINFO
        /// </summary>
        /// <param name="areaCD">AREA_CD</param>
        /// <param name="eqpModel">EQP MODEL</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MODULE_MODEL_MST_PP
         */
        //public DataSet GetEQPRegisterInfo(string areaCD,string eqpModel)
        //{
        //    DataSet ds = new DataSet();

        //    DataTable dt1 = new DataTable();
        //    DataTable dt2 = new DataTable();

        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("AREA_CD", areaCD);
        //    whereFieldData.Add("EQP_MODEL", eqpModel);

        //    LinkedList whereFieldData2 = new LinkedList();
        //    whereFieldData2.Add("AREA_CD", areaCD);
        //    whereFieldData2.Add("EQP_MODEL", eqpModel);

        //    StringBuilder sbQuery_Parent = new StringBuilder();

        //    #region sbQuery_Parent :: PARENT QUERY

        //    sbQuery_Parent.Append("  SELECT ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.MODULE_NAME TREE_INFO,  ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.MODULE_NAME, ");  
        //    sbQuery_Parent.Append("  EQP_MST_PP.MODULE_ID, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.EQP_ID, "); 
        //    sbQuery_Parent.Append("  MODEL_MST_PP.MODEL_NAME, "); 
        //    sbQuery_Parent.Append("  MODEL_VER_MST_PP.MODEL_RAWID, "); 
        //    sbQuery_Parent.Append("  '' MODEL_VERSION_NAME, ");
        //    sbQuery_Parent.Append("  (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='MODULE_TYPE' AND CODE_MST_PP.CODE= EQP_MST_PP.MODULE_TYPE_CD) MODULE_TYPE, ");
        //    sbQuery_Parent.Append("  MODULE_MODEL_MST_PP.MODULE_MODEL_NAME, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.MODULE_MODEL_RAWID, ");

        //    sbQuery_Parent.Append("  MODEL_MST_PP.EES_MODEL, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.EQP_MODEL, ");
        //    sbQuery_Parent.Append("  (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='AREA' AND CODE_MST_PP.CODE= EQP_MST_PP.AREA_CD) AREA, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.EQP_TYPE, "); 
        //    sbQuery_Parent.Append("  EQP_MST_PP.CREATE_TIME, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.CREATOR, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.USED_YN, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.DESCRIPTION, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.LINE, ");

        //    sbQuery_Parent.Append("  EQP_MST_PP.BAY, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.PARENT, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.RAWID, ");            
        //    sbQuery_Parent.Append("  EQP_MST_PP.ALIAS, ");
        //    sbQuery_Parent.Append("  EQP_MST_PP.AREA_CD, ");            
        //    sbQuery_Parent.Append("  EQP_MST_PP.MODULE_TYPE_CD, "); 
        //    sbQuery_Parent.Append("  EQP_MST_PP.MODEL_VER_RAWID, ");
        //    sbQuery_Parent.Append("  'EES' EQP_FLAG,	 ");
        //    sbQuery_Parent.Append("  'P' TREE_STATE,    ");
        //    sbQuery_Parent.Append("  'OLD' DATA_STATE,    ");
        //    sbQuery_Parent.Append("   '' IMDN_STATE    ");
        //    sbQuery_Parent.Append("  FROM ");
        //    sbQuery_Parent.Append("  EQP_MST_PP,MODEL_VER_MST_PP,MODEL_MST_PP, MODULE_MODEL_MST_PP  ");
        //    sbQuery_Parent.Append("  WHERE ");
        //    sbQuery_Parent.Append("  MODEL_VER_MST_PP.RAWID    		(+)=    EQP_MST_PP.MODEL_VER_RAWID   ");
        //    sbQuery_Parent.Append("  AND MODEL_VER_MST_PP.MODEL_RAWID = MODEL_MST_PP.RAWID ");
        //    sbQuery_Parent.Append("  AND MODULE_MODEL_MST_PP.RAWID  (+)= EQP_MST_PP.MODULE_MODEL_RAWID ");            
        //    sbQuery_Parent.Append("  AND EQP_MST_PP.AREA_CD = :AREA_CD ");
        //    sbQuery_Parent.Append("  AND EQP_MST_PP.EQP_MODEL = :EQP_MODEL ");
        //    sbQuery_Parent.Append("  AND EQP_MST_PP.DISPLAY_YN = 'Y' ");
        //    sbQuery_Parent.Append("  AND EQP_MST_PP.PARENT is null ");

        //    #endregion


        //    StringBuilder sbQuery_Child = new StringBuilder();

        //    #region sbQuery_Child :: Child Query
        //    sbQuery_Child.Append("  SELECT ");
        //    sbQuery_Child.Append("  CONCAT('[',CONCAT(EQP_MST_PP.MODULE_TYPE_CD,CONCAT('] ',EQP_MST_PP.MODULE_NAME))) TREE_INFO,	");
        //    sbQuery_Child.Append("  EQP_MST_PP.MODULE_NAME, "); 
        //    sbQuery_Child.Append("  EQP_MST_PP.MODULE_ID, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.EQP_ID, ");   
        //    //sbQuery_Child.Append("  EQP_MST_PP.EQP_ID_TEMP, ");
        //    sbQuery_Child.Append("  MODEL_MST_PP.MODEL_NAME, "); 
        //    sbQuery_Child.Append("  MODEL_VER_MST_PP.MODEL_RAWID, ");
        //    sbQuery_Child.Append("  '' MODEL_VERSION_NAME, ");
        //    sbQuery_Child.Append("  (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='MODULE_TYPE' AND CODE_MST_PP.CODE= EQP_MST_PP.MODULE_TYPE_CD) MODULE_TYPE, ");
        //    sbQuery_Child.Append("  MODULE_MODEL_MST_PP.MODULE_MODEL_NAME, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.MODULE_MODEL_RAWID, ");

        //    sbQuery_Child.Append("  MODEL_MST_PP.EES_MODEL, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.EQP_MODEL, ");
        //    sbQuery_Child.Append("  (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='AREA' AND CODE_MST_PP.CODE= EQP_MST_PP.AREA_CD) AREA, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.EQP_TYPE, ");            
        //    sbQuery_Child.Append("  EQP_MST_PP.CREATE_TIME, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.CREATOR, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.USED_YN, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.DESCRIPTION, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.LINE, ");

        //    sbQuery_Child.Append("  EQP_MST_PP.BAY, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.PARENT, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.RAWID, ");            
        //    sbQuery_Child.Append("  EQP_MST_PP.ALIAS, ");
        //    sbQuery_Child.Append("  EQP_MST_PP.AREA_CD, ");            
        //    sbQuery_Child.Append("  EQP_MST_PP.MODULE_TYPE_CD, ");            
        //    sbQuery_Child.Append("  EQP_MST_PP.MODEL_VER_RAWID, ");            
        //    sbQuery_Child.Append("  'EES' EQP_FLAG,	 ");
        //    sbQuery_Child.Append("  'C' TREE_STATE,   ");
        //    sbQuery_Child.Append("  'OLD' DATA_STATE,    ");
        //    sbQuery_Child.Append("   '' IMDN_STATE    ");
        //    sbQuery_Child.Append("  FROM ");
        //    sbQuery_Child.Append("  EQP_MST_PP,MODEL_VER_MST_PP,MODEL_MST_PP, MODULE_MODEL_MST_PP  ");
        //    sbQuery_Child.Append("  WHERE ");
        //    sbQuery_Child.Append("  MODEL_VER_MST_PP.RAWID    		(+)=    EQP_MST_PP.MODEL_VER_RAWID   ");
        //    sbQuery_Child.Append("  AND MODEL_VER_MST_PP.MODEL_RAWID = MODEL_MST_PP.RAWID ");
        //    sbQuery_Child.Append("  AND MODULE_MODEL_MST_PP.RAWID  (+)= EQP_MST_PP.MODULE_MODEL_RAWID ");            
        //    sbQuery_Child.Append("  AND EQP_MST_PP.AREA_CD = :AREA_CD ");
        //    sbQuery_Child.Append("  AND EQP_MST_PP.EQP_MODEL = :EQP_MODEL ");
        //    sbQuery_Child.Append("  AND EQP_MST_PP.DISPLAY_YN = 'Y' ");
        //    sbQuery_Child.Append("  AND EQP_MST_PP.PARENT is not null ");
        //    #endregion

        //    dt1 = base.Query(sbQuery_Parent.ToString(), whereFieldData).Tables[0].Copy();
        //    dt2 = base.Query(sbQuery_Child.ToString(), whereFieldData2).Tables[0].Copy();

        //    dt1.TableName = "ParentEES";
        //    dt2.TableName = "ChildEES";

        //    ds.Tables.Add(dt1);
        //    ds.Tables.Add(dt2);

        //    return ds;
        //}

        /// <summary>
        /// MES EQP 정보를 얻어온다.
        /// </summary>
        /// <param name="areaCD"></param>
        /// <param name="eqpModel"></param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MODULE_MODEL_MST_PP
         */
        //public DataSet GetMESEQPRegisterInfo(string areaCD, string eqpModel)
        //{
        //    DataSet ds = new DataSet();

        //    DataTable dt1 = new DataTable();
        //    DataTable dt2 = new DataTable();

        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("AREA_CD", areaCD);
        //    whereFieldData.Add("EQP_MODEL", eqpModel);

        //    LinkedList whereFieldData2 = new LinkedList();
        //    whereFieldData2.Add("AREA_CD", areaCD);
        //    whereFieldData2.Add("EQP_MODEL", eqpModel);

        //    StringBuilder sbQuery_Parent = new StringBuilder();

        //    #region sbQuery_Parent :: PARENT QUERY

        //    sbQuery_Parent.Append("  SELECT ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.MODULE_NAME TREE_INFO,  ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.MODULE_NAME, ");  
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.MODULE_ID, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.EQP_ID, "); 
        //    sbQuery_Parent.Append("  MODEL_MST_PP.MODEL_NAME, "); 
        //    sbQuery_Parent.Append("  MODEL_VER_MST_PP.MODEL_RAWID, "); 
        //    sbQuery_Parent.Append("  '' MODEL_VERSION_NAME, ");
        //    sbQuery_Parent.Append("  (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='MODULE_TYPE' AND CODE_MST_PP.CODE= MES_EQP_MST_PP.MODULE_TYPE_CD) MODULE_TYPE, ");
        //    sbQuery_Parent.Append("  MODULE_MODEL_MST_PP.MODULE_MODEL_NAME, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.MODULE_MODEL_RAWID, ");
            
        //    sbQuery_Parent.Append("  MODEL_MST_PP.EES_MODEL, ");
        //    sbQuery_Parent.Append("  (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='AREA' AND CODE_MST_PP.CODE= MES_EQP_MST_PP.AREA_CD) AREA, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.EQP_MODEL, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.EQP_TYPE, "); 
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.CREATE_TIME, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.CREATOR, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.USED_YN, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.DESCRIPTION, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.LINE, ");
            
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.BAY, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.PARENT, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.RAWID, ");            
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.ALIAS, ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.AREA_CD, ");            
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.MODULE_TYPE_CD, "); 
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP.MODEL_VER_RAWID, ");
        //    sbQuery_Parent.Append("  'MES' EQP_FLAG,	 ");
        //    sbQuery_Parent.Append("  'P' TREE_STATE,    ");
        //    sbQuery_Parent.Append("  'OLD' DATA_STATE,    ");
        //    sbQuery_Parent.Append("   '' IMDN_STATE    ");
        //    sbQuery_Parent.Append("  FROM ");
        //    sbQuery_Parent.Append("  MES_EQP_MST_PP,MODEL_VER_MST_PP,MODEL_MST_PP, MODULE_MODEL_MST_PP  ");
        //    sbQuery_Parent.Append("  WHERE ");
        //    sbQuery_Parent.Append("  MODEL_VER_MST_PP.RAWID  (+)=	MES_EQP_MST_PP.MODEL_VER_RAWID ");
        //    sbQuery_Parent.Append("  AND MODEL_VER_MST_PP.MODEL_RAWID = MODEL_MST_PP.RAWID ");
        //    sbQuery_Parent.Append("  AND MODULE_MODEL_MST_PP.RAWID    (+)=  MES_EQP_MST_PP.MODULE_MODEL_RAWID ");
        //    sbQuery_Parent.Append("  AND MES_EQP_MST_PP.AREA_CD = :AREA_CD ");
        //    sbQuery_Parent.Append("  AND MES_EQP_MST_PP.EQP_MODEL = :EQP_MODEL ");
        //    sbQuery_Parent.Append("  AND MES_EQP_MST_PP.PARENT is null ");

        //    #endregion


        //    StringBuilder sbQuery_Child = new StringBuilder();

        //    #region sbQuery_Child :: Child Query
        //    sbQuery_Child.Append("  SELECT ");
        //    sbQuery_Child.Append("  CONCAT('[',CONCAT(MES_EQP_MST_PP.MODULE_TYPE_CD,CONCAT('] ',MES_EQP_MST_PP.MODULE_NAME))) TREE_INFO,	");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.MODULE_NAME, "); 
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.MODULE_ID, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.EQP_ID, ");   
        //    //sbQuery_Child.Append("  MES_EQP_MST_PP.EQP_ID_TEMP, ");
        //    sbQuery_Child.Append("  MODEL_MST_PP.MODEL_NAME, "); 
        //    sbQuery_Child.Append("  MODEL_VER_MST_PP.MODEL_RAWID, ");
        //    sbQuery_Child.Append("  '' MODEL_VERSION_NAME, ");
        //    sbQuery_Child.Append("  (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='MODULE_TYPE' AND CODE_MST_PP.CODE= MES_EQP_MST_PP.MODULE_TYPE_CD) MODULE_TYPE, ");
        //    sbQuery_Child.Append("  MODULE_MODEL_MST_PP.MODULE_MODEL_NAME, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.MODULE_MODEL_RAWID, ");
            
        //    sbQuery_Child.Append("  MODEL_MST_PP.EES_MODEL, ");
        //    sbQuery_Child.Append("  (SELECT CODE_MST_PP.NAME FROM CODE_MST_PP WHERE CODE_MST_PP.CATEGORY ='AREA' AND CODE_MST_PP.CODE= MES_EQP_MST_PP.AREA_CD) AREA, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.EQP_MODEL, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.EQP_TYPE, ");            
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.CREATE_TIME, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.CREATOR, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.USED_YN, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.DESCRIPTION, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.LINE, ");
            
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.BAY, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.PARENT, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.RAWID, ");            
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.ALIAS, ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.AREA_CD, ");            
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.MODULE_TYPE_CD, ");            
        //    sbQuery_Child.Append("  MES_EQP_MST_PP.MODEL_VER_RAWID, ");            
        //    sbQuery_Child.Append("  'MES' EQP_FLAG,	 ");
        //    sbQuery_Child.Append("  'C' TREE_STATE,   ");
        //    sbQuery_Child.Append("  'OLD' DATA_STATE,    ");
        //    sbQuery_Child.Append("   '' IMDN_STATE    ");
        //    sbQuery_Child.Append("  FROM ");
        //    sbQuery_Child.Append("  MES_EQP_MST_PP,MODEL_VER_MST_PP,MODEL_MST_PP, MODULE_MODEL_MST_PP  ");
        //    sbQuery_Child.Append("  WHERE ");
        //    sbQuery_Child.Append("  MODEL_VER_MST_PP.RAWID  (+)=	MES_EQP_MST_PP.MODEL_VER_RAWID ");
        //    sbQuery_Child.Append("  AND MODEL_VER_MST_PP.MODEL_RAWID = MODEL_MST_PP.RAWID ");
        //    sbQuery_Child.Append("  AND MODULE_MODEL_MST_PP.RAWID    (+)=  MES_EQP_MST_PP.MODULE_MODEL_RAWID ");
        //    sbQuery_Child.Append("  AND MES_EQP_MST_PP.AREA_CD = :AREA_CD ");
        //    sbQuery_Child.Append("  AND MES_EQP_MST_PP.EQP_MODEL = :EQP_MODEL ");
        //    sbQuery_Child.Append("  AND MES_EQP_MST_PP.PARENT is not null ");
        //    #endregion

        //    dt1 = base.Query(sbQuery_Parent.ToString(), whereFieldData).Tables[0].Copy();
        //    dt2 = base.Query(sbQuery_Child.ToString(), whereFieldData2).Tables[0].Copy();

        //    dt1.TableName = "ParentMES";
        //    dt2.TableName = "ChildMES";

        //    ds.Tables.Add(dt1);
        //    ds.Tables.Add(dt2);

        //    return ds;
        //}

        /// <summary>
        /// Get CodeValue by Category
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        public DataSet GetCodeValue(string category)
        {
            LinkedList whereFieldData = new LinkedList();
            whereFieldData.Add("vCATEGORY", category);

            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT CODE                  ");
            sbQuery.Append("      , NAME                  ");
            sbQuery.Append("   FROM CODE_MST_PP           ");
            sbQuery.Append("  WHERE CATEGORY = :vCATEGORY ");
            sbQuery.Append(" ORDER BY NAME ASC            ");

            return base.Query(sbQuery.ToString(), whereFieldData);
        }

        public DataSet GetEqpRegisterComboValue_ModelName()
        {
            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT MMP.RAWID                        ");
            sbQuery.Append("      , MMP.MODEL_NAME                   ");
            sbQuery.Append("      , MMP.EES_MODEL                    ");
            sbQuery.Append("      , MVM.RAWID VER_RAWID              ");
            sbQuery.Append("      , MVM.MODEL_VERSION_NAME           ");
            sbQuery.Append("   FROM MODEL_MST_PP MMP                 ");
            sbQuery.Append("        JOIN MODEL_VER_MST_PP MVM        ");
            sbQuery.Append("          ON MVM.MODEL_RAWID = MMP.RAWID ");
            sbQuery.Append(" ORDER BY MMP.MODEL_NAME ASC             ");

            return base.Query(sbQuery.ToString());
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MODULE_MODEL_MST_PP
         */
        //public DataSet GetEqpRegisterComboValue_ModuleModel(string modelRawId)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("MODEL_RAWID", modelRawId);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append("    SELECT RAWID, MODEL_RAWID, MODULE_MODEL_NAME ");
        //    sbQuery.Append("    FROM   MODULE_MODEL_MST_PP ");
        //    sbQuery.Append("    WHERE  MODEL_RAWID = :MODEL_RAWID ");           

        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist MES_EQP_MST_PP
         */
        //public DataSet GetEqpRegisterComboValue_EQPIdFromMES(string line, string areaCD, string eqpModel)
        //{
        //    LinkedList whereFieldData = new LinkedList();
        //    whereFieldData.Add("LINE"     , line    );
        //    whereFieldData.Add("AREA_CD"  , areaCD  );
        //    whereFieldData.Add("EQP_MODEL", eqpModel);

        //    StringBuilder sbQuery = new StringBuilder();
        //    sbQuery.Append("SELECT DISTINCT EQP_ID FROM MES_EQP_MST_PP WHERE LINE = :LINE AND AREA_CD = :AREA_CD AND EQP_MODEL = :EQP_MODEL");
        //    return base.Query(sbQuery.ToString(), whereFieldData);
        //}

        /// <summary>
        /// Get Area Code Combo Value ( CODE, NAME)
        /// </summary>
        /// <returns></returns>
        public DataSet GetAreaCodeComboValue()
        {
            StringBuilder sbQuery = new StringBuilder();
            sbQuery.Append(" SELECT CODE              ");
            sbQuery.Append("      , NAME              ");
            sbQuery.Append("   FROM CODE_MST_PP       ");
            sbQuery.Append("  WHERE CATEGORY = 'AREA' ");

            return base.Query(sbQuery.ToString());
        }
        

        /// <summary>
        /// TarGet Table 에 Insert
        /// </summary>
        /// <param name="tableName">Target table name</param>
        /// <param name="dsInsert">Insert Field/Value</param>
        /// <returns>int</returns>  
        public int InsertInto(string tableName, DataSet dsInsert)
        {
            int row             = 0;    //loop row
            int column          = 0;    //loop column
            int dsRowCount      = 0;    //Row Count
            int dsColumnCount   = 0;    //Column Count           

            int kk  = 0;

            LinkedList insertFieldData = new LinkedList();

            try
            {
                if (dsInsert.Tables.Count > 0 && dsInsert.Tables[0].Rows.Count>0)
                {
                    dsRowCount = dsInsert.Tables[0].Rows.Count;
                    dsColumnCount = dsInsert.Tables[0].Columns.Count;
                }
                base.BeginTrans();

                for (row = 0; row < dsRowCount; row++)
                {
                    for (column = 0; column < dsColumnCount; column++)
                    {
                        insertFieldData.Add(dsInsert.Tables[0].Columns[column].ColumnName, dsInsert.Tables[0].Rows[row][column]);
                    }
                    base.Insert(tableName, insertFieldData);
                    insertFieldData.Clear();

                    if (base.ErrorMessage.Length > 0)
                    {
                        base.RollBack();
                        return 0;
                    }
                }

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
                return 0;
            }

            return 1;
        }

       /// <summary>
       /// Target table 에서 Delete
       /// </summary>
       /// <param name="tableName">Target table name</param>
       /// <param name="dsDelete">Delete table info</param>
       /// <returns>info</returns>
        public int DeleteFrom(string tableName, DataSet dsDelete, string[] deleteKeyValue)
        {
            int row             = 0;    //loop row
            int column          = 0;    //loop column
            int keyColumn       = 0;    //Key Column
            int dsRowCount      = 0;    //Row Count
            int dsColumnCount   = 0;    //Column Count 
            int keyColumnCount  = 0;    //Key Column Count 
            string whereQuery   = null; //Where Query
            string columnName   = null; //Column Name
            string columnValue  = null; //Column Value

            //string[] keyColumnList  = { "1", "2" };

            LinkedList deleteFieldData = new LinkedList();

            try
            {
                if (dsDelete.Tables.Count > 0 && dsDelete.Tables[0].Rows.Count>0)
                {
                    dsRowCount = dsDelete.Tables[0].Rows.Count;
                    dsColumnCount = dsDelete.Tables[0].Columns.Count;
                }
                keyColumnCount  = deleteKeyValue.Length;

                whereQuery      = " WHERE (";

                base.BeginTrans();

                /* WHERE 절을 만들기 위해 다음과 같은 로직을 사용하여 다음 String 을 도출해낸다.
                 * 
                 * WHERE 
                 *       (MODEL_VER_RAWID = : MODEL_VER_RAWID AND MODEL_VID_RAWID = : MODEL_VID_RAWID )  
                 *    OR (MODEL_VER_RAWID = : MODEL_VER_RAWID AND MODEL_VID_RAWID = : MODEL_VID_RAWID ) 
                 */
                #region WHERE 절을 만들기 위한 LOOP Logic
                for (row = 0; row < dsRowCount; row++)
                {
                    if (row == 0)
                    {
                        for (keyColumn = 0; keyColumn < keyColumnCount; keyColumn++)
                        {
                            columnName = dsDelete.Tables[0].Columns[deleteKeyValue[keyColumn]].ColumnName;
                            columnValue = dsDelete.Tables[0].Rows[row][deleteKeyValue[keyColumn]].ToString();

                            deleteFieldData.Add(columnName, columnValue);

                            if (keyColumn == 0)
                            {
                                whereQuery += columnName + " = : " + columnName;
                            }
                            else
                            {
                                whereQuery +=" AND "+ columnName + " = : " + columnName;
                            }
                        }

                        whereQuery += " ) ";
                    }
                    else
                    {
                        whereQuery += " OR ( ";

                        for (keyColumn = 0; keyColumn < keyColumnCount; keyColumn++)
                        {
                            columnName = dsDelete.Tables[0].Columns[deleteKeyValue[keyColumn]].ColumnName;
                            columnValue = dsDelete.Tables[0].Rows[row][deleteKeyValue[keyColumn]].ToString();

                            deleteFieldData.Add(columnName, columnValue);

                            if (keyColumn == 0)
                            {
                                whereQuery += columnName + " = : " + columnName;
                            }
                            else
                            {
                                whereQuery += " AND " + columnName + " = : " + columnName;
                            }
                        }

                        whereQuery += " ) ";
                    }
                       
                    
                    base.Delete(tableName,whereQuery,deleteFieldData);
                    deleteFieldData.Clear();
                }
                #endregion

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
                return 0;
            }

            return 1;
        }

        public int ModifyTo(string tableName, DataSet dsModify, DataSet dsModifyWhere, string[] modifyField)
        { 
            int         i                   =   0;
            int         j                   =   0;
            int         k                   =   0;
            int         l                   =   0;
            int         m                   =   0;

            int         dsModifyRowCount            =   0;
            int         dsModifyColumnCount         =   0;
            int         dsModifyWhereRowCount       =   0;
            int         dsModifyWhereColumnCount    =   0;
            int         modifyFieldCount            =   0;

            LinkedList fieldData    =   null;
            LinkedList whereData    =   null;

            string     whereQuery   =   null;

            try
            {
                base.BeginTrans();

                //dsModify, dsModifyWhere, modifyFiels
                if (dsModify.Tables.Count > 0 && dsModify.Tables[0].Rows.Count>0)
                {
                    dsModifyRowCount = dsModify.Tables[0].Rows.Count;
                    dsModifyColumnCount = dsModify.Tables[0].Columns.Count;
                }
                if (dsModifyWhere.Tables.Count > 0 && dsModifyWhere.Tables[0].Rows.Count>0)
                {
                    dsModifyWhereRowCount = dsModifyWhere.Tables[0].Rows.Count;
                    dsModifyWhereColumnCount = dsModifyWhere.Tables[0].Columns.Count;
                }
                modifyFieldCount            =   modifyField.Length;

                whereQuery += " WHERE ";
                for (m = 0; m < modifyFieldCount; m++)
                {
                    if (m == 0)
                    {
                        whereQuery += modifyField[m].ToString() + " =:" + modifyField[m].ToString();
                    }
                    else
                    {
                        whereQuery +=" AND "+modifyField[m].ToString() + " =:" + modifyField[m].ToString();
                    }
                }         

                for (i = 0; i < dsModifyRowCount; i++)
                {
                    fieldData = new LinkedList();

                    for (j = 0; j < dsModifyColumnCount; j++)
                    {
                        fieldData.Add(dsModify.Tables[0].Columns[j].ColumnName,dsModify.Tables[0].Rows[i][j].ToString());
                    }  
                    
                    whereData =  new LinkedList();    

                    for(l = 0 ; l < dsModifyWhereColumnCount ; l++)
                    {
                        whereData.Add(dsModifyWhere.Tables[0].Columns[l].ColumnName,dsModifyWhere.Tables[0].Rows[i][l].ToString());
                    }     
                              
                    base.Update(tableName, fieldData, whereQuery, whereData);
                }


                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
                return 0;
            }
            return 1;
        }
        #endregion
    }
}
