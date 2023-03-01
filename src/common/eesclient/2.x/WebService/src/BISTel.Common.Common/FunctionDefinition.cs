namespace BISTel.Common.Common
{
    public class FunctionDefinition
    {
        public const string APP_Path_HiAPC = "HIAPC";
        public const string APP_Path_HiRMS = "HIRMS";
        public const string APP_Path_HiEPA = "HIEPA";
        public const string APP_Path_HiPMS = "HIPMS";
        public const string APP_Path_HiINFORMNOTE = "INFORMNOTE";
        public const string APP_Path_ADMIN = "ADMIN";
        public const string APP_Path_HOME = "HOME";

        public enum HIAPC
        {
            FACILITY,
            AREA,
            SETUPKEY,
            SETUP_SCHEMA,
            SETUP_DATA,
            MAPPING,

            DEADBAND,
            CONTROLLER,
            PREDICTOR,
            OPTIMIZER,
            SAMPLE,
            REWORK,
            DATA_FILTER,
            EXTENSION,

            MODELSET,
            WORKFLOW,
            COMPOSITE_MODEL,
            COMPOSITE_GROUP,
            COMPOSITE_GROUP_MAPPING,

            HISTORY_EVENT,
            PPS_LINK,
            PRODUCT,
            PROCESS,
            STEP,
            RECIPE,
            RECIPE_PARAMETER,
            DC_PARAMETER,
            DURABLE,

            C2C_DEPLOY,
            PROCESS_SPEC_PHOTO,
            PROCESS_SPEC_ETCH,
            PROCESS_SPEC_CMP,
            PROCESS_SPEC_CLEANING,
            MODELING_PHOTO,
            MODELING_ETCH,
            MODELING_CMP,
            MODELING_Cleaning,
            FORMULA,
            FORMULA_GROUP,
            FORMULA_GROUP_MAPPING,
            RESET,
            EXCLUDE_LOT,
            PREDICTOR_UPLOAD,
            MODEL_SETUP_STATUS,

            PARAMETER_ANALYSIS,
            PARAMETER_ANALYSIS_ETCH,
            LOT_DATA,
            MULTI_LOT_DATA,
            APC_INQUIRY_HISTORY,
            FEEDBACK_HISTORY,
            FEEDFORWARD_DETAIL,
            APC_SUMMARY,
            REWORK_SUMMARY,
            PREDICTOR_SUMMARY,
            EQUIPMENT_HISTORY,
            TREND_FACTOR_ANALYSIS,
            DEADBAND_ANALYSIS,

            CALCULATION,
            CALCULATION_TIME_TREND	
        }

        public enum HIRMS
        {
            PARAMETER_INFO,
            EQ_INFO,

            MODEL_RECIPES,
            EQ_RECIPES,
            REAL_EQP_RECIPES,

            RECIPE_EDITOR,
            RECIPE_COMPARE,
            PARAMETER_EDITOR,
            UPDATE_RECIPE_STRUCTURE,

            RECIPE_HISTORY,
            EQP_HISTORY,

            REGISTRATION_STATUS,
            VALIDATION,
            REVISION_HISTORY,
            SEQUENCE_RECIPE_INFO,
            EQP_MODEL_INFO,
            DAILY_REPORT,

            EC_EQ_CONSTANT,
            EC_SPEC_LIST_COPY,
            EC_COMPARE,
            EC_COMPARE_MODELING,
            EC_COMPARE_REPORT,
            EC_INTERLOCK_HISTORY,
            EC_INTERLOCK_APPLY,
            EC_INTERLOCK_OCCUR,
            EC_DAILY_REPORT
        }

        public enum HIILS
        {
            PTRT_HISTORY,
            PTRT_IL_HISTORY,
            SPOT_CHANGE_HISTORY,
            KEYPARADCOP_CHANGE_HISTORY,
            KEYPARADCOP_IL_HISTORY,
            SPOT_IL_HISTORY,

            PTRT_MODELING,
            KEYPARADCOP_MODELING,
            SPOT_IL_MODELING,

            PTRT_MONITORING
        }

        public enum HIEPA
        {
            REPORT3,
            OEE_EQP,
            OEE_PROCESS,
            REPORT6,
            TROUBLE_COUNT_REPORT,
            ACTUAL_REPORT,
            CHAMBER_REPORT,
            DOWN_EVENT_DETAIL_REPORT,
            UP_EVENT_DETAIL_REPORT,
            EVENT_CODE_ANALYSIS,
            EVENTDOWNTIMEGRAPH,
            NON_OPERATIONAL_DETAIL_GRAPH_ANALYSIS,

            INFORM_REPORT,
            MI_REPORT,
            MEASURE_EQP_WIP_STATUS,
            WET_SINK_REPORT,
            PHOTO_REPORT,
            IMP_REPORT,

            WAFER_HISTORY,
            WAFER_MOVING_HISTORY,
            WAFER_CHAMBER_HISTORY,

            APW_ANALYSIS,
            APW_SEARCH,
            PROCESSING_INDEX_ANALYSIS,

            ALARM_HISTORY,
            ALARM_AUTO_EVENT_HISTORY,
            TROUBLE_TREND,
            TROUBLECOUNT,
            BM_LIST,
            TOP_3_TROUBLE_TREND,

            ALARM_REGISTER,
            ALARM_SUMMARY_TYPE,
            PHOTO_SHOT_REPORT,
            MACHINE_TYPE_MODELING,
            MACHINE_TYPE_HISTORY,
            MI_NEW_SUMMARY_EQ_ASSING,
            ALARM_EVENT_FLAG,

            LOT_SUMMARY,
            LOT_HISTORY,
            LOT_TRACE_CHART,
            PROCESSTIME_ANALYSIS,
            ST_ANALYSIS,
            ST_MANAGEMENT,
            DIFFERENCE_ANALYSIS,
            TAT_ANALYSIS,

            EVENT_DESC,
            EVENT_FLOW,
            MES_HISTORY,
            STView
        }

        public enum HIPMS
        {
            BASE_CODE,
            TASK,
            JOBPLAN,
            MAINT_CHECK_ITEM,

            WORKORDER,

            TBM,
            CBM,
            PM_CALENDAR,
            CBM_SIMULATOR,
            PM_DELAY_REPORT,
            PM_INTERLOCK_REPORT,
            USAGE_PM_DATA_TREND,

            LAMP_MANAGEMENT,
            WASTING_PART_BASE_CODE,
            PR_BASE_CODE,
            PR_MANAGEMENT,

            PARTS,
            PARTS_HISTORY,
            PARTS_RECOMMANDEDSTOCK,

            MINISPEC_PARAMGRPREGISTER_VIEW,
            MINISPEC_SPECREGISTER_VIEW,
            MINISPEC_INITDATA_SAVE,
            PROC_CHECKITEM_REGISTER_VIEW,
            PROC_ITEMREGISTER_VIEW,
            ACCIDENT_REGITER_VIEW,
            RETICLE_REGISTER

        }

        public enum INFORMNOTE
        {
            INFORM_NOTE,
            INFORM_NOTICE,

            PROC_INFORM_NOTE,
            SDPT_INFORM_NOTE
        }

        public enum ADMIN
        {
            MAILINGINFO,
            USER_AUTHORITY_INFO,
            PROPERTY_AUTHORITY_INFO,
            FUNCTION_AUTHORITY_INFO,
            GROUP_AUTHORITY_INFO,
            SPREAD_DESIGNER,
            SDPT_MGT,
            APPROVAL,
            CBM_MAPPING,
            PAGE_HIT_VIEW,

            CODE_REGISTER,

            MODEL_REGISTER,
            MODEL_CEID_REGISTER,
            EQP_REGISTER,
            EVENT_GROUP,
            MODEL_ALARM_REGISTER,
            EQP_ALARM_REGISTER

        }

        public enum HOME
        {
            USER_INFO,
            INTRO_PAGE,
            INFORM_LIST_BOARD,
            QA_LIST_BOARD,
            DATA_LIST_BOARD,
            DYNAMIC_CONDITION
        }

        public enum Property
        {
            VIEW,
            WRITE,
            ADD,
            MODIFY,
            DELETE
        }
    }
}
