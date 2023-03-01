using System;
using System.Collections;
using System.Reflection;

using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.Common.Common
{
    [Serializable]
    public class ComponentProperty
    {
        public int RAWID;
        public int CONDITION_WIDTH;
        public int CONTEXT_RAWID;
        public string CONTROL_TYPE_CD;
        public int CONTROL_WIDTH;
        public int CTX_LEVEL;
        public string INCLUDE_ALL;
        public string UI_LABEL;
        public string VIEW_NAME;
        public string VALUE_FIELD;
        public string DISP_FIELD;
        public string WHERE_SYNTAX;
        public string ORDER_SYNTAX;
        public string CONTEXT_DLLS;
        public string CONTEXT_CLASS;
        public ComponentColumn[] COMPONENTCOLUMN;
    }
    [Serializable]
    public class ComponentColumn {
        public string UI_LABEL;
        public string PARENT_WHERE;
        public string CONTROL_TYPE_CD;
        public string RAWID;
        public string WHERE_FIELD;
        public string WHERE_VALUE;
    }
}
