using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Page.Common
{
    public class CustomDefine
    {

        public const int WEBSERVICE_TIMEOUT = 600000;

        public const string CONDITION_SEARCH_KEY_TYPE = "EFDC_TYPE";
        public const string CONDITION_SEARCH_KEY_CHART_TYPE = "EFDC_SPC_TYPE";
        
        public const string CONDITION_SEARCH_KEY_SITE = "EFDC_SITE";
        public const string CONDITION_SEARCH_KEY_FAB = "EFDC_FAB";
        public const string CONDITION_SEARCH_KEY_LINE = "EFDC_LINE";
        public const string CONDITION_SEARCH_KEY_AREA = "EFDC_AREA";
        public const string CONDITION_SEARCH_KEY_EQPMODEL = "EFDC_EQPMODEL";
        public const string CONDITION_SEARCH_KEY_EQP = "EFDC_EQP_ID";
        public const string CONDITION_SEARCH_KEY_MODULE = "EFDC_MODULENAME";
        public const string CONDITION_SEARCH_KEY_MODULE_TYPE = "MODULE_TYPE";
        public const string CONDITION_SEARCH_KEY_GROUP_LEVEL = "GROUP_LEVEL";


        public const string PAGE_KEY_MODELING_STATUS_UC = "SPC_MODELING_STATUS_SUMMARY_UC";
        public const string PAGE_KEY_MODELING_STATUS_KEY = "HEADER_MODELING_STATUS_SUMMARY";
        public const string PAGE_KEY_MODELING_STATUS_FDC_KEY = "HEADER_MODELING_STATUS_SUMMARY_FDC";
        public const string PAGE_KEY_MODELING_STATUS_SPC_KEY = "HEADER_MODELING_STATUS_SUMMARY_SPC";
        public const string BUTTONLIST_MODELING_STATUS_SUMMARY = "BTNLIST_MODELING_STATUS_SUMMARY";
        public const string BUTTONLIST_MODELING_STATUS_SUMMARY_FDC = "BTNLIST_MODELING_STATUS_SUMMARY_FDC";
        public const string BUTTONLIST_MODELING_STATUS_SUMMARY_SPC = "BTNLIST_MODELING_STATUS_SUMMARY_SPC";


        public const string PAGE_KEY_MODEL_RUNING_UC = "SPC_MODEL_RUNING_SUMMARY_UC";
        public const string PAGE_KEY_MODEL_RUNING_FDC_KEY = "HEADER_MODEL_RUNING_SUMMARY_FDC";
        public const string PAGE_KEY_MODEL_RUNING_SPC_KEY = "HEADER_MODEL_RUNING_SUMMARY_SPC";
        public const string PAGE_KEY_MODEL_RUNING_DETAIL_KEY = "HEADER_MODEL_RUNING_SUMMARY_DETAIL";
        public const string BUTTONLIST_MODEL_RUNING_SUMMARY = "BTNLIST_MODEL_RUNING_SUMMARY";
        public const string BUTTONLIST_MODEL_RUNING_SUMMARY_FDC = "BTNLIST_MODEL_RUNING_SUMMARY_FDC";
        public const string BUTTONLIST_MODEL_RUNING_SUMMARY_SPC = "BTNLIST_MODEL_RUNING_SUMMARY_SPC";

        public const string PAGE_KEY_SPC_AUTO_CALCULATE_UC = "SPC_AUTO_CALCULATE_UC";
        public const string PAGE_KEY_AUTO_CALCULATE_KEY = "HEADER_AUTO_CALCULATE";
        public const string BTNLIST_AUTO_CALCULATE = "BTNLIST_AUTO_CALCULATE";


        public const string CHART_TYPE_FDC = "FDC";
        public const string CHART_TYPE_SPC = "SPC";

        public const string FCONDITION_CD_MODULE_ID = "MO";

        public const string CHART_SUMMARY_LEVEL_AREA = "AREA";
        public const string CHART_SUMMARY_LEVEL_MODEL = "Model";
        public const string CHART_SUMMARY_LEVEL_EQP = "EQP";
        public const string CHART_SUMMARY_LEVEL_CHAMBER = "Chamber";
        public const string CHART_SUMMARY_LEVEL_RECIPE = "RECIPE";
        public const string CHART_SUMMARY_LEVEL_SPC_MODEL_GROUP = "SPC Model Group";
        public const string CHART_SUMMARY_LEVEL_MODEL_GROUP = "MODEL_GROUP";

        public const string CONDITION_KEY_FORCE_REFRESH_YN = "FORCE_REFRESH_YN";


        public const string CODE_CONFIG_MODELING_STATUS = "MODELING_STATUS_CONFIG";
        public const string MODELING_STATUS_SHOW_DETAIL_LIMIT = "SHOW_DETAIL_LIMIT";
        public const string MODELING_STATUS_FDC_REFRESH_COUNT_LIMIT = "FDC_REFRESH_COUNT";
        public const string MODELING_STATUS_SPC_REFRESH_COUNT_LIMIT = "SPC_REFRESH_COUNT";
        public const string MODELING_STATUS_REFRESH_INTERVAL = "REFRESH_INTERVAL";
        public const string MODELING_STATUS_DATA_COUNT_BATCH = "DATA_COUNT_BATCH";
        public const string MODELING_STATUS_SHOW_CONTEXT_RULE_YN = "SHOW_CONTEXT_RULE_YN";
    }
}
