using System;
using System.Collections.Generic;
using System.Text;

namespace BISTel.Common.Common
{
    public class Definition_eDCP
    {

        #region : DB
        public const string DB_NAME = "EDCP";

        #endregion

        #region : FILE PATH

        public const string PATH_APPLICATION = "Application";
        public const string PATH_EDCP = "eDCP";
        public const string PATH_XML_CONFIGURATION = "/Configuration/Configuration.xml";
        public const string PATH_COMMON_FIELD = "/COMMON_FIELD.xml";
        public const string PATH_EQP_CONFIGURATION = "EQPConfigPUC_Config.xml";

        #endregion

        #region : VARIABLE KEY

        public const string VARIABLE_TRUE = "TRUE";
        public const string VARIABLE_True = "True";


        #endregion

        #region : PAGE FUNCTION KEY

        public const string FUNCTION_KEY_EQP_CONFIG = "EQP_CONFIG";

        #endregion

        #region : MESSAGE KEY

        public const string MSG_KEY_INFO_LAGER_DEFINED_COLUMNSIZE = "DCP_INFO_LAGER_DEFINED_COLUMNSIZE";
        public const string MSG_KEY_INFO_COLUMNS_DO_NOT_MATCH = "DCP_INFO_COLUMNS_DO_NOT_MATCH";
        public const string MSG_KEY_INFO_INVALID_EXCEL_FORMAT = "DCP_INFO_INVALID_EXCEL_FORMAT";
        public const string MSG_KEY_INFO_DUPLICATE_UNIQUE_KEY = "DCP_INFO_DUPLICATE_UNIQUE_KEY";
        public const string MSG_KEY_INFO_IMPORT_SETTING_ERROR = "DCP_INFO_IMPORT_SETTING_ERROR";
        public const string MSG_KEY_INFO_CANNOT_ENTER_NULL = "DCP_INFO_CANNOT_ENTER_NULL";
        public const string MSG_KEY_INFO_OUT_OF_RANGE = "DCP_INFO_OUT_OF_RANGE";
        public const string MSG_KEY_INFO_VALUE_IS_NOT_AVALIABLE = "DCP_INFO_VALUE_IS_NOT_AVALIABLE";
        public const string MSG_KEY_INFO_KEY_COLUMN_HIDDEN_IMPORT_IMPOSSIBLE = "DCP_INFO_KEY_COLUMN_HIDDEN_IMPORT_IMPOSSIBLE";
        public const string MSG_KEY_INFO_NORM_MGMT_MSG1 = "DCP_NORM_MGMT_MSG1";
        
        #endregion

        #region : PAGE KEY

        public const string PAGE_KEY_SESC_STRATEGY_TRACE_PARAM_RESULT = "DCP_STRATEGY_TRACE_PARAM_RESULT";
        public const string PAGE_KEY_SECS_STRATEGY_ALARM = "DCP_SECS_STRATEGY_ALARM";
        public const string PAGE_KEY_EDA_STRATEGY_ALARM = "DCP_EDA_STRATEGY_ALARM";
        public const string PAGE_KEY_EDA_STRATEGE_TRACE_PARAM_RESULT = "DCP_EDA_STRATEGE_TRACE_PARAM_RESULT";
        #endregion

        #region : ITEM KEY

        public const string ITEM_KEY_DCP_SECS_STRATEGY_EVENT_RESULT = "DCP_SECS_STRATEGY_EVENT_RESULT";
        public const string ITEM_KEY_DCP_SECS_STRATEGY_EVENT_GROUP_RESULT = "DCP_SECS_STRATEGY_EVENT_GROUP_RESULT";
        public const string ITEM_KEY_EDCP_TRACE_SUM_PLAN = "EDCP_TRACE_SUM_PLAN";

        #endregion

        #region : XML VARIABLE

        public const string XML_VARIABLE_INDEX = "index";
        public const string XML_VARIABLE_KEY = "key";
        public const string XML_VARIABLE_NAME = "name";
        public const string XML_VARIABLE_MAXBYTES = "MaxBytes";
        public const string XML_VARIABLE_FIELDNAME = "FieldName";
        public const string XML_VARIABLE_TABLENAME = "TableName";
        public const string XML_VARIABLE_HEADERKEY = "HeaderKey";
        public const string XML_VARIABLE_HEADNAME = "HeadName";
        public const string XML_VARIABLE_FIELD = "Field";
        public const string XML_VARIABLE_WIDTH = "Width";
        public const string XML_VARIABLE_MAXLENGTH = "MaxLength";
        public const string XML_VARIABLE_SAVETABLE = "SaveTable";
        public const string XML_VARIABLE_SAVEFIELD = "SaveField";
        public const string XML_VARIABLE_SEQUENCETABLE = "SequenceTable";
        public const string XML_VARIABLE_COLUMNATTRIBUTE = "ColumnAttribute";
        public const string XML_VARIABLE_COLUMNTYPE = "ColumnType";
        public const string XML_VARIABLE_COLUMNDATA = "ColumnData";
        public const string XML_VARIABLE_CODEGROUPTEXT = "CodeGroupText";
        public const string XML_VARIABLE_DEFAULTVALUE = "DefaultValue";
        public const string XML_VARIABLE_COMBOVISIBLE = "ComboVisible";
        public const string XML_VARIABLE_COLUMNVISIBLE = "ColumnVisible";
        public const string XML_VARIABLE_DEFAULTVISIBLE = "DefaultVisible";
        public const string XML_VARIABLE_CONTEXTMENUNAME = "ContextMenuName";

        #endregion

        #region : COL HEADER KEY

        //Common
        public const string COL_HEADER_KEY_V_INSERT = "DCP_V_INSERT";
        public const string COL_HEADER_KEY_V_MODIFY = "DCP_V_MODIFY";
        public const string COL_HEADER_KEY_V_DELETE = "DCP_V_DELETE";
        public const string COL_HEADER_KEY_V_SELECT = "DCP_V_SELECT";
       

        #endregion

        #region : Table Column
        /// <summary>
        /// [2009.04.27] CHANDLER 
        /// Table의 Column 명을 정의한다. 
        /// 알파벳으로 정렬해서 추가 하도록!!!!!! 
        /// </summary>


        //E

        public const string COL_EQP_ID = "EQP_ID";
        public const String COL_EQP_MODULE_ID = "EQP_MODULE_ID";
        public const string COL_EQP_DCP_ID = "EQP_DCP_ID";

        //P        
        public const string COL_PARAM_ALIAS = "PARAM_ALIAS";
       

        #endregion

        #region : Normalization :
        public const string PAGE_KEY_NORMALIZATION = "DCP_NORMALIZATION";
        public const string PAGE_KEY_NORMALIZATION_OPTION = "NORMALIZATION_OPTION";
        public const string PAGE_KEY_NORMALIZATION_SELECTION = "NORMALIZATION_SELECTION";
        public const string PAGE_KEY_NORMALIZATION_SETTING = "NORMALIZATION_SETTING";
        public const string PAGE_KEY_NORMALIZATION_MGMT = "NORM_MGMT";
        public const string PAGE_KEY_NORMALIZATION_MODEL = "NORM_MODEL";
        #endregion


    }

}


