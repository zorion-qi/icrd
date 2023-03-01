namespace BISTel.Common.Common
{
    //Execute 결과의 반환 값을 나타낼 식별자를 지정하는 열거형입니다.
    public enum EnumExecuteResult
    {
        Success,
        Fail,
        Cancel,
        None
    }

    /// <summary>
    /// Save 버튼 클릭이 Insert 인지 Update를 식별하는 열거형입니다.
    /// </summary>
    public enum EnumSaveMode
    {
        Insert,
        Update
    }

    /// <summary>
    /// Current Input Data 가 Table 에 Insert 되었는지 Update 되었는지를 식별하는 열거형입니다.
    /// </summary>
    public enum EnumTableRowStatus
    {
        NotCreated,
        Created
    }

    //DC Schedule 의 상태를 식별하는 열거형입니다.
    public enum EnumDCScheduleStatus
    {
        NotCreate,
        Create,
        Request,
        Process,
        Finish
    }

    #region :SpreadSheet


    #endregion

    #region :ParameterFinder

    public enum EnumParseTypeCode
    {
        Null = 0,
        Single,
        Enumerate,
        Absolute,
        Relative,

    }

    public enum EnumPFCallLocation
    {
        ToNew,                 
        ToParameterList        
    }




    #endregion

    #region :Equipment Event Parameter Register


    public enum ColumnEqpEventInfo
    {
        EXIST,
        CEID,
        EVENTNAME,
        DESCRIPTION

    }

    public enum CoulmnEqpParameterInfo
    {
        EXIST,
        EQPINDEX,
        CEID,
        EQPPARAMINDEX,
        MODELPARAMINDEX,
        PARAMNAME,
        ALIASNAME,
        ISVIRTUAL,
        CONDITIONING,
        SCALE,
        OFFSET,
        UPDATETIME
    }

    public enum CoulmnEqpEventRegisterResultInfo
    {
        ADD = 0,
        MODIFY = 1,
        REMOVE = 2,
        EQPINDEX,
        CEID,
        EVENTNAME,
        DESCRIPTION,
        ISUSE,
        UPDATETIME,
        USERID,
        EQPINDEX2,
        CEID2,
        EQPPARAMINDEX2,
        UPDATETIME2,
        USERID2
    }


    #endregion

    #region :Equipment Event Group Register

    


    #endregion

    #region : EQP Parameter Register Page


    /// <summary>
    /// EQP parameter register
    /// </summary>
    public enum ColumnEqpParam
    {
        ADD,
        MODIFY,
        REMOVE,

        MODEL_PARAM_RAWID,
        EQP_PARAM_RAWID,
        EQP_RAWID,

        ISUSE,       
        MODULE_NAME,
        MODULE_ID,
        VARIABLE_ID,
        PARAM_NAME,

        SCALE,
        OFFSET,
        VIRTUAL_YN,
        CONDITIONING,

        PARAM_CATEGORY_CD,
        PARSE_TYPE_CD,
        ADDRESS,
        MARK,
        DELIMITER,
        ORDERING,
        DESCRIPTION,
       
        VALIDATED_YN,
        MANDATORY_YN,
        DIRECT_INPUT_YN
    }

    /// <summary>
    /// EQP parameter register TABLE
    /// </summary>
    public enum ColumnEQPParamTable
    {
        RAWID,
        EQP_RAWID,
        MODEL_SPC_PARAM_RAWID,
        PARAM_NAME,        
        SCALE,
        OFFSET,
        VIRTUAL_YN,
        CONDITIONING,
        DESCRIPTION,
        CREATE_BY,
        CREATE_DTTS,
        LAST_UPDATE_DTTS,
        LAST_UPDATE_BY
    }

    #endregion

    #region : Model Parameter :
    //RAWID, MODEL_VER_RAWID, MODEL_SPC_GROUP_RAWID, VARIABLE_ID, MODEL_PARAM_NAME, DATA_CATEGORY_CD, PARSE_TYPE_CD, 
    //ADDRESS, MARK, DELIMITER, ORDERING, DESCRIPTION, VALIDATED_YN, MANDATORY_YN, DIRECT_INPUT_YN, CREATE_BY, 
    //CREATE_DTTS, LAST_UPDATE_DTTS, LAST_UPDATE_BY, SML_VID
    public enum ColumnModelParam
    {
        ADD = 0,
        MODIFY = 1,
        REMOVE = 2,

        RAWID, 
        MODEL_VER_RAWID, 
        MODEL_SPC_GROUP_RAWID, 
        VARIABLE_ID, 
        MODEL_PARAM_NAME, 
        DATA_CATEGORY_CD,
        DATA_CATEGORY_CD_NAME,
        PARSE_TYPE_CD,
        PARSE_TYPE_CD_NAME,
        ADDRESS, 
        MARK, 
        DELIMITER, 
        ORDERING, 
        DESCRIPTION, 
        VALIDATED_YN, 
        MANDATORY_YN, 
        DIRECT_INPUT_YN, 

        LAST_UPDATE_DTTS, 
        SML_VID
    }
    
    #endregion

    #region : Parameter recovery
    public enum ColumnModelRecovery
    {
        SELECT,
        MODEL_PARAM_INDEX,
        EQP_MODEL_VERSION_INDEX,
        BACKUP_TIME,
        MODEL_PARAM_NAME,
        UPDATE_TIME,
        USER_ID
    }

    public enum ColumnEqpRecovery
    {
        SELECT,
        EQP_PARAM_INDEX,
        EQP_INDEX,
        BACKUP_TIME,
        EQP_ID,
        PARAM_NAME,
        USER_ID
    }

    public enum ColumnEventRecovery
    {
        SELECT,
        EQP_INDEX,
        EQP_PARAM_INDEX,
        BACKUP_TIME,
        EVENT_NAME,
        CEID,
        UPDATE_TIME,
        USER_ID
    }

    #endregion

    #region FunctionList
    public enum ADMIN_FunctionNames
    {
        Admin_getUserAuthorityInfo,
        Admin_getUserInfo,
        Admin_getMailInfo,
        Admin_getGroupAuthority,
        Admin_MailInfoSave,
        Admin_getSDPTInfo,
        Admin_getAREAInfo,
        Admin_getAreaUserInfo,
        Admin_getSearchUserInfo,
        Admin_copyMailInfo,
        Admin_getApprovalInfo,
        Admin_GetApprovalForSheet,
        Admin_GetApproval,
        Admin_GetApprovalHistory,
        Admin_GetApprover,
        Admin_Get_MaintSheetFilled_YN,
        Admin_getApprovalSearchUserInfo,
        Admin_GetApprovalLine,
        Admin_GetInformnoteMasterData,
        Admin_GetDefaultApprover,
        Admin_SaveApprovalRegist,
        Admin_GetBackUpMember,
        Admin_SendPagerSMSMessages,
        Admin_GetModuleName,
        Admin_GetOutApprover,
        Admin_GetNextApprover,
        Admin_GetBeforeApprover,
        Admin_SaveCommitReject,
        Admin_GetSOPSheetAuto,
        Admin_CompleteApproval_Maint,
        Admin_RejectApproval_Proc,
        Admin_CompleteApproval_Proc,
        Admin_SavePMDelayApproval
    }
    #endregion

    //Board Spread Index
    public enum EnumThreadBoard
    {
        RAWID,
        THREAD_NUM,
        DEPTH,
        TOP_THREAD_NUM,
        PRIORITY,
        TITLE,
        NEW_YN,
        FILE_PATH,
        USER_ID,
        USER_NAME,
        UPDATE_DATE,
        READCOUNT,
        NO
    }

    //Dynamic Spread Index
    public enum EnumDynamicMstPp
    {
        ADD,
        MODIFY,
        DELETE,
        RAWID, 
        CTX_LEVEL,
        CONTEXT,
        CONTEXT_NAME,
        CONTROL_TYPE,
        SIZE,
        INCLUDE_ALL,
        TABLE,
        VALUE,
        DISPLAY,
        WHERE,
        ORDER_BY,
        UI_LABEL,
        CONTEXT_DLLS,
        CONTEXT_CLASSNAME,
        CHECKBOX_DESC,
        CHECKBOX_SELECT,
        PARENT_SETTING
    }

    //Dynamic Spread Context Master Information
    public enum EnumDynamicContextId {
        ADD,
        MODIFY,
        //DELETE,
        RAWID, 
        CONTEXT_ID, 
        CONTEXT_NAME, 
        VIEW_NAME, 
        VALUE_FIELD, 
        DISP_FIELD, 
        WHERE_SYNTAX, 
        ORDER_SYNTAX, 
        CONTEXT_DLLS,
        CONTEXT_CLASS
    }

    //CtxColumnMstPp
    public enum EnumCtxColumnMstPp {
        MODIFY,
        RAWID, 
        CTX_RAWID, 
        CTX_LEVEL, 
        CONTEXT_RAWID, 
        VIEW_NAME, 
        UI_LABEL, 
        CONTROL_TYPE_CD, 
        CONTROL_TYPE, 
        PARENT_WHERE,
        SYNTAX
    }

    //CtxSubColumnMstPp
    public enum CtxSubColumnMstPp { 
        ADD,
        MODIFY,
        DELETE,
        RAWID, 
        PARENT_RAWID, 
        WHERE_FIELD, 
        WHERE_VALUE
    }
}