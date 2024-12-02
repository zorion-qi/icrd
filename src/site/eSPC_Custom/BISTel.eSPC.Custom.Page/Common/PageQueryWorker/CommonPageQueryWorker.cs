using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml;
using BISTel.eFDC.Common;
using BISTel.eFDC.Page.Common;
using BISTel.eFDC.Page.Common.Condition.Data;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.eSPC.Custom.Page.Common.PageQueryWorker
{
    class CommonPageQueryWorker : BasePageQueryClass
    {
        #region : Field
        #region : String Field

        private bool _isDataBindingSuccess = false;
        private int count = 0;

        private bool _isUsingTraceDate = false;
        private DateTime _traceDate;

        private bool _isUsingTimePeriod = false;
        private string _fromDateString = string.Empty;
        private string _toDateString = string.Empty;

        private bool _isCustomTime = false;
        private string _dateTimePeriod = string.Empty;
        private string _dateTimePeriodValue = string.Empty;

        private string _checkPoint = string.Empty;

        private DateTime _fromDate;
        private DateTime _toDate;

        #endregion

        #region : List Field

        private static CommonPageQueryWorker _pageQueryWorker;

        private ArrayList conditionName = new ArrayList();
        private ArrayList conditionData = new ArrayList();

        #endregion

        private ComponentCondition checkCondition;
        public ComponentCondition _condition;
        #endregion

        public ComponentCondition getPageCondition
        {
            get
            {
                return this._condition;
            }
        }

        private CommonPageQueryWorker()
        {
            _condition = new ComponentCondition();
        }

        public static CommonPageQueryWorker GetInstance()
        {
            if (_pageQueryWorker == null)
            {
                CommonPageQueryWorker work = new CommonPageQueryWorker();
                _pageQueryWorker = work;
            }
            return _pageQueryWorker;
        }

        public override void SetComponentCondition(ComponentCondition condition, string checkPoint)
        {
            try
            {     
                if (condition.Count == 0)
                {
                    _isDataBindingSuccess = false;
                    return;
                }

                this.dataReset();

                condition = _condition;
                checkCondition = _condition;
                _checkPoint = checkPoint;

                for (int i = 0; i < condition.Count; i++)
                {
                    string name = ConditionUtility.GetCompositeConditionDispValue(ref condition, condition.GetKey(i));
                    string data = ConditionUtility.GetCompositeConditionValue(ref condition, condition.GetKey(i));

                    conditionName.Add(name != string.Empty ? splitParam(name, new char[] { '^' }, false) : null);
                    conditionData.Add(data != string.Empty ? splitParam(data, new char[] { '^' }, false) : null);
                }

                if (condition.Contains(Definition.CONDITION_SEARCH_KEY_USING_TIME) || condition.Contains(Definition.CONDITION_SEARCH_KEY_PERIOD))
                {
                    string usingTimePeriodTemp;
                    ConditionUtility.GetCompositeConditionValue(ref condition, Definition.CONDITION_SEARCH_KEY_USING_TIME, out usingTimePeriodTemp);
                    usingTimePeriodTemp = usingTimePeriodTemp.Split('^')[0];
                    _isUsingTimePeriod = !string.IsNullOrEmpty(usingTimePeriodTemp) ? bool.Parse(usingTimePeriodTemp) : false;

                    ConditionUtility.GetCompositeConditionDispValue(ref condition, Definition.CONDITION_SEARCH_KEY_PERIOD, out _dateTimePeriod);
                    ConditionUtility.GetCompositeConditionValue(ref condition, Definition.CONDITION_SEARCH_KEY_PERIOD, out _dateTimePeriodValue);

                    if (string.IsNullOrEmpty(_dateTimePeriod))
                    {
                        _dateTimePeriod = "CURRENT";
                    }
                    if (string.IsNullOrEmpty(_dateTimePeriodValue))
                    {
                        _dateTimePeriodValue = "Today and Current";
                    }
                    _isCustomTime = _dateTimePeriod.ToUpper().Equals("CUSTOM");

                    // From Date 가 없을땐 현재시간에서 하루 전으로 설정한다.
                    ConditionUtility.GetCompositeConditionValue(ref condition, Definition.CONDITION_SEARCH_KEY_FROMDATE, out _fromDateString);
                    _fromDate = !string.IsNullOrEmpty(_fromDateString) ? DateTime.Parse(_fromDateString) : DateTime.Now.AddDays(-1);

                    // To Date 값이 없을땐 현재시간으로 설정한다.
                    ConditionUtility.GetCompositeConditionValue(ref condition, Definition.CONDITION_SEARCH_KEY_TODATE, out _toDateString);
                    _toDate = !string.IsNullOrEmpty(_toDateString) ? DateTime.Parse(_toDateString) : DateTime.Now;
                }
                _isDataBindingSuccess = true;
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteException(Definition.APPLICATION_NAME, ex.Message, ex);
            }
        }

        public override LinkedList GetCondition()
        {
            LinkedList condition = new LinkedList();

            for (int i = 0; checkCondition != null && i < checkCondition.Count; i++)
            {
                for (; i < checkCondition.Count && !checkCondition.GetKey(i).ToString().Contains("TIME"); i++)
                {
                    #region : conditon
                    this.createCondition(checkCondition.GetKey(i), conditionName[i] as ArrayList, conditionData[i] as ArrayList, ref condition);
                    #endregion
                }
                #region : USING TIME PERIOD
                if (i < checkCondition.Count && _isCustomTime)
                {
                    if (_isUsingTimePeriod)
                    {
                        string periodValue = _isUsingTimePeriod ? Definition.VARIABLE_True : Definition.VARIABLE_False;
                        DynamicConditionNode dcUsingTimePeriod = new DynamicConditionNode(Definition.CONDITION_SEARCH_KEY_USING_TIME, periodValue, periodValue, "T", null);
                        condition.Add(dcUsingTimePeriod.Key, dcUsingTimePeriod.GetDCTable());
                    }
                    // DATE TIME
                    DynamicConditionNode dcDateTimePeriod = new DynamicConditionNode(Definition.CONDITION_SEARCH_KEY_PERIOD, _dateTimePeriodValue, _dateTimePeriod, "F", null);
                    condition.Add(dcDateTimePeriod.Key, dcDateTimePeriod.GetDCTable());

                    if (_isCustomTime)
                    {
                        DateTime fromDate = _fromDate.AddHours(1);
                        string fromDateString = fromDate.ToString("yyyy-MM-dd HH:mm:ss");
                        DynamicConditionNode dcDateTimeFrom = new DynamicConditionNode(Definition.CONDITION_SEARCH_KEY_FROMDATE, fromDateString, fromDateString, "F", dcDateTimePeriod);
                        dcDateTimeFrom.AddSpecialColumn<DateTime>(Definition.CONDITION_SEARCH_KEY_DATETIME_VALUEDATA, fromDate);
                        condition.Add(dcDateTimeFrom.Key, dcDateTimeFrom.GetDCTable());

                        DynamicConditionNode dcDateTimeTo = new DynamicConditionNode(Definition.CONDITION_SEARCH_KEY_TODATE, _toDateString, _toDateString, "F", dcDateTimeFrom);
                        dcDateTimeTo.AddSpecialColumn<DateTime>(Definition.CONDITION_SEARCH_KEY_DATETIME_VALUEDATA, _toDate);
                        condition.Add(dcDateTimeTo.Key, dcDateTimeTo.GetDCTable());
                    }
                    _isUsingTimePeriod = false;
                    _isCustomTime = false;
                }
                #endregion
            }
            return condition;
        }

        public ArrayList splitParam(string param, char[] splitWord, bool check)
        {
            count = 0;

            ArrayList list = new ArrayList();

            foreach (string data in param.Split(splitWord))
            {
                if (check && data.Equals("F"))
                {
                    list.Add("T");
                }
                else
                {
                    list.Add(data);
                }
                count++;
            }

            return list;
        }

        public override void ParseXml(XmlDocument xmlDoc)
        {
            _isDataBindingSuccess = false;
        }

        public void createCondition(string key, ArrayList header, ArrayList data, ref LinkedList condition)
        {
            ArrayList dataList = new ArrayList();

            for (int i = 0; i < data.Count; i++)
            {
                bool check = false;
                if (key.Equals(_checkPoint))
                {
                    check = true;
                }

                ArrayList list = splitParam((string)data[i], new char[] { ',' }, check);
                dataList.Add(list[0]);
            }

            DynamicConditionNode node = new DynamicConditionNode(key, header, (object[])dataList.ToArray(typeof(string)));
            for (int i = 1; i < count; i++)
            {
                bool check = false;
                if (key.Equals(_checkPoint))
                {
                    check = true;
                }

                dataList.Clear();

                for (int k = 0; k < data.Count; k++)
                {
                    ArrayList list = splitParam((string)data[k], new char[] { ',' }, check);
                    dataList.Add(list[i]);
                }

                node.AddRow((object[])dataList.ToArray(typeof(string)));
            }
            condition.Add(node.Key, node.GetDCTable());
        }

        private void dataReset()
        {
            _isDataBindingSuccess = false;
            _isUsingTraceDate = false;
            _isUsingTimePeriod = false;
            _fromDateString = string.Empty;
            _toDateString = string.Empty;
            _isCustomTime = false;
            _dateTimePeriod = string.Empty;
            _dateTimePeriodValue = string.Empty;
            _checkPoint = string.Empty;

            count = 0;
            conditionName.Clear();
            conditionData.Clear();
        }
    }
}
