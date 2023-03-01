using System.Data;
using System.Runtime.CompilerServices;
using System;
using System.Reflection;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.CommonLibrary;

/// <summary>
/// Name     : Definition
/// Contents : 공통으로 사용할 필드,상수 등을 정의합니다.
/// Author   : R&D Client Team/Mitchell
/// Create   : 2006.11.15
/// Modify   : 
/// </summary>
namespace BISTel.Common.Common
{
    public enum ConditionParams
    {
        MODEL_MST_PP_RAWID,
        MODEL_VER_MST_PP_RAWID,
        EQP_MST_PP_RAWID,
        EQP_ID,
        MODEL_CD,
        LINE,
        AREA_CD,
        MAKER_CD
    }

    [Serializable]
    public class Definition
    {
        public const string DBName = "DEFAULT";
        public const string NullData = "NullData";

//        public static BISTel.PeakPerformance.Client.UserAuthorityHandler.UserAuthorityHandler USER_AUTHORITY_HANDLER = new BISTel.PeakPerformance.Client.UserAuthorityHandler.UserAuthorityHandler();

        //DC Schedule Status
        public const string DCP_STATUS_CREATE = "Create";
        public const string DCP_STATUS_REQUEST = "Request";
        public const string DCP_STATUS_PROCESS = "Process";
        public const string DCP_STATUS_FINISH = "Finish";
        public const string DCP_STATUS_NOTCREATE = "Not Create";

        //DB Sequence Name
        public const string SEQ_DCP = "SEQ_DCP_INDEX";
        public const string SEQ_MODEL_EG = "SEQ_MODEL_EG_INDEX";
        public const string SEQ_EG = "SEQ_EG_INDEX";
        public const string SEQ_EQP = "SEQ_EQP_INDEX";
        public const string SEQ_EQP_MODEL_VERSION = "SEQ_EQP_MODEL_VERSION_INDEX";
        public const string SEQ_EQP_PARAM = "SEQ_EQP_PARAM_INDEX";
        public const string SEQ_MODEL_PARAM = "SEQ_MODEL_PARAM_INDEX";
        public const string SEQ_TMODEL_PARAM = "SEQ_TMODEL_PARAM_INDEX";
        public const string SEQ_TRACE_MODEL_GROUP = "SEQ_TRACE_MODEL_GROUP_INDEX";
        public const string SEQ_TRACE_PARAM = "SEQ_TRACE_PARAM_INDEX";
        public const string SEQ_USER_CONTROLUSERDEFINE_PP = "SEQ_USER_CONTROLUSERDEFINE_PP";

        public const string SEQ_USER_FAVORITECONDITION_MST = "SEQ_USER_FAVORITECONDITION_MST";
        public const string SEQ_USER_FAVORITECONDITION_PAG = "SEQ_USER_FAVORITECONDITION_PAG";

        public const string SEQ_USER_SEARCHCONDITION_MST = "SEQ_USER_SEARCHCONDITION_MST";
        public const string SEQ_USER_SEARCHCONDITION_PAGE = "SEQ_USER_SEARCHCONDITION_PAGE";

        //PoupData Transfer
        private static System.Collections.SortedList _databuffer = new System.Collections.SortedList();
        public static System.Collections.SortedList DataBuffer
        {
            get
            {
                return _databuffer;
            }
            set
            {
                _databuffer = value;
            }
        }

        //Title Name
        public const string TITLE_USER_AUTHORITY_INFO = "User Authority Info";
        public const string TITLE_MAILING_INFO = "Mailing Info.";
        public const string TITLE_PAGE_HIT_VIEW = "Page Hit View";

        //Message
        public const string MSG_KEY_LOADING_DATA = "Search for the Data";
        public const string MSG_KEY_INFO_NO_SEARCH_DATA = "Data does not exist.";

        //Thread Board
        public const string SEARCH_CONDITION_KEY_SEARCHKEY = "SEARCHKEY";
        public const string SEARCH_CONDITION_KEY_KEYWORD = "KEYWORD";
        public const string SEARCH_CONDITION_KEY_FROMDATE = "FROMDATE";
        public const string SEARCH_CONDITION_KEY_TODATE = "TODATE";

        //Board Type
        public const string BOARD_TYPE_INFORM = "INFORM";
        public const string BOARD_TYPE_DATA = "DATA";
        public const string BOARD_TYPE_QA = "QA";

        //Thread Board Name
        public const string BOARD_TITLE_INFORM = "INFORM";
        public const string BOARD_TITLE_DATA = "DATA";
        public const string BOARD_TITLE_QA = "Q and A";

        //Dynamic Condition Name
        public const string DYNAMIC_CONDITION_TITLE = "DYNAMIC CONDITION";


        public const string DIR_UPLOAD_SUB_DIRECTORY = "BOARD";

        public const string Information_NODATA = "GENERAL_NO_DATA";
        public const string Information_ALREADY = "INFORMATION_ALREADY";
        public const string Information_SAVE_COMPLETE = "GENERAL_SAVE_SUCCESS";
        public const string Information_SAVE_FAIL = "GENERAL_SAVE_FAIL";
        public const string Information_INPUT_SPACE = "INFORMATION_INPUT_SPACE";

        public class ApprovalAction
        {
            public ApprovalAction()
            {
            }

            public const string Report = "REPORT";
            public const string Reject = "REJECT";
            public const string Commit = "COMMIT";

            public const string State_All = "REPROTE,REJECT,COMMIT";
        }

        public class ApprovalState
        {
            public ApprovalState()
            {
            }

            public const string Report = "REPORT";
            public const string Approved = "APPROVED";
            public const string Review = "REVIEW";
            public const string WaitApproval = "WAITAPPROVAL";
            public const string Reject = "REJECT";
            public const string ReReport = "REREPORT";

            public const string State_ALL = "APPROVED,REVIEW,WAITAPPROVAL,REJECT,REREPORT";
        }

        public class ModuleType
        {
            public ModuleType()
            {
            }

            public const string Process_SOP = "PS";
            public const string Maint_SOP = "MS";
            public const string INFORMNOTE = "IN";
            public const string PM_DELAY_REQUEST = "PD";
            public const string WORKORDER = "WO";

            public const string SOP_ALL = "MAINT_SOP,PROCESS_SOP";

        }

        public static bool IsUpperCase(string ChkString)
        {
            for (int i = 0; i < ChkString.Length; i++)
            {
                if (char.IsUpper(ChkString[i]))
                    return true;
            }
            return false;
        }

        public static bool IsLowerCase(string ChkString)
        {
            for (int i = 0; i < ChkString.Length; i++)
            {
                if (char.IsLower(ChkString[i]))
                    return true;
            }
            return false;
        }

        public static bool IsSymbol(string ChkString)
        {
            for (int i = 0; i < ChkString.Length; i++)
            {
                if (char.IsSymbol(ChkString[i]) || char.IsPunctuation(ChkString[i]))
                    return true;
            }
            return false;
        }

        public static bool IsNumeric(string ChkString)
        {
            //double _parseDouble;

            //bool Result = new bool();
            //Result = true;

            //try
            //{
            //    _parseDouble = double.Parse(ChkString);
            //}
            //catch
            //{
            //    Result = false;
            //    return Result;
            //}

            //return Result;

            for (int i = 0; i < ChkString.Length; i++)
            {
                if (char.IsNumber(ChkString[i]))
                    return true;
            }
            return false;
        }
        public static bool IsAlphabet(string ChkString)
        {
            //int _parseInt;

            //bool Result = new bool();
            //Result = false;


            //    for (int i = 0; i < ChkString.Length; i++)
            //    {
            //        try
            //        {
            //            _parseInt = int.Parse(ChkString.Substring(i,1));
            //            Result = false;
            //            return Result;
            //        }
            //        catch
            //        {
            //            Result =true;
            //        }

            //    }
            //return Result;


            for (int i = 0; i < ChkString.Length; i++)
            {
                if (char.IsLetter(ChkString[i]))
                    return true;
            }
            return false;
        }

        public static DataTable DynamicConditionSetting(BComboBox bc)
        {
            if (bc.SelectedValue == null)
                return null;
            else
                return DynamicConditionSetting(bc.SelectedValue.ToString(), bc.Text);
        }

        public static DataTable DynamicConditionSetting(BCheckCombo bcc)
        {
            string[] value_temp = new string[bcc.chkBox.CheckedItems.Count];
            string[] display_temp = new string[bcc.chkBox.CheckedItems.Count];

            for (int i = 0; i < bcc.chkBox.CheckedItems.Count; i++)
            {
                value_temp[i] = bcc.chkBox.CheckedItems[i].ToString();
                display_temp[i] = bcc.chkBox.CheckedItems[i].ToString();
            }
            return DynamicConditionSetting(value_temp, display_temp);
        }

        public static DataTable DynamicConditionSetting(string p)
        {
            return DynamicConditionSetting(p, p);
        }

        public static DataTable DynamicConditionSetting(string value, string display)
        {
            string[] value_temp = new string[1];
            string[] display_temp = new string[1];

            value_temp[0] = value;
            display_temp[0] = display;

            return DynamicConditionSetting(value_temp, display_temp);
        }

        public static DataTable DynamicConditionSetting(string[] value, string[] display) {
            DataTable _dt = new DataTable();
            
            DataColumn column;
            
            column = new DataColumn();
            column.ColumnName = "VALUEDATA";
            _dt.Columns.Add(column);

            column = new DataColumn();
            column.ColumnName = "DISPLAYDATA";
            _dt.Columns.Add(column);

            for(int i=0; i<value.Length; i++){
                DataRow _dr = _dt.NewRow();
                _dr["VALUEDATA"] = value[i];
                _dr["DISPLAYDATA"] = display[i];
                _dt.Rows.Add(_dr);
            }
            return _dt;
        }        
    }
}
