using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections;
using Steema.TeeChart.Styles;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;

using BISTel.eFDC.Common;
using BISTel.eFDC.Page.Common;
using BISTel.eFDC.Page.View;
using BTChartUC = BISTel.eSPC.Custom.Page.Common.BTChartUC;

namespace BISTel.eSPC.Custom.Page.View.Popup
{
    public partial class AlarmFaultWarningListPopup : BasePopupFrm
    {
        #region : Constructor
        public AlarmFaultWarningListPopup()
        {
            InitializeComponent();
        }
        #endregion

        #region -- For Memory

        internal void MemoryReleaseAction()
        {
            try
            {
                if (alarmFaultListUC != null)
                {
                    alarmFaultListUC.FaultList_ButtonClicked -= bsprFaultList_ButtonClicked;
                    alarmFaultListUC.AlarmList_ButtonClicked -= bsprAlarmList_ButtonClicked;
                    alarmFaultListUC.WarningList_ButtonClicked -= bsprWarningList_ButtonClicked;
                    alarmFaultListUC.EventList_ButtonClicked -= bsprEventList_ButtonClicked;

                    alarmFaultListUC.Dispose();
                    alarmFaultListUC = null;
                }
                if (_Initialization != null)
                {
                    _Initialization.Dispose();
                    _Initialization = null;
                }

                if (_bspreadutility != null)
                {
                    _bspreadutility.Dispose();
                    _bspreadutility = null;
                }
                //if (_ws != null)
                //{
                //    _ws.Dispose();
                //    _ws = null;
                //}

                //Base로 부터 넘겨 받은 것은 메모리 해제하면 안됨
                //if (sessionData != null)
                //    sessionData = null;
                            
                //if (LotHistoryViewPUC != null)
                //{
                //    //LotHistoryViewPUC.MemoryReleaseAction();  // Dispose에서 수행하도록 수정
                //    LotHistoryViewPUC.Dispose();
                //    LotHistoryViewPUC = null;
                //}
                //if (TraceDataViewPUC != null)
                //{
                //    //TraceDataViewPUC.MemoryReleaseAction();   // Dispose에서 수행하도록 수정
                //    TraceDataViewPUC.Dispose();
                //    TraceDataViewPUC = null;
                //}
                //// 아래 3종 Clear() 메서드 새로 해야 할것으로 예상.
                //if (uchartSingle != null)
                //{
                //    uchartSingle.Dispose();
                //    uchartSingle = null;
                //}

                //if (uchartTrendChart != null)
                //{
                //    uchartTrendChart.Dispose();
                //    uchartTrendChart = null;
                //}

                //if (uchartDataChart != null)
                //{
                //    uchartDataChart.Dispose();
                //    uchartDataChart = null;
                //}

                //if (_htAlarmColorLine != null)
                //{
                //    _htAlarmColorLine.Clear();
                //    _htAlarmColorLine = null;
                //}

                //if (_htFaultColorLine != null)
                //{
                //    _htFaultColorLine.Clear();
                //    _htFaultColorLine = null;
                //}

                //if (_htWarningColorLine != null)
                //{
                //    _htWarningColorLine.Clear();
                //    _htWarningColorLine = null;
                //}

                //if (alEqpParamAlias != null)
                //{
                //    alEqpParamAlias.Clear();
                //    alEqpParamAlias = null;
                //}

                if (_llstAlarmToolTipList != null)
                {
                    _llstAlarmToolTipList.Clear();
                    _llstAlarmToolTipList = null;
                }

                if (_llstFaultToolTipList != null)
                {
                    _llstFaultToolTipList.Clear();
                    _llstFaultToolTipList = null;
                }
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.ToString());
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, e);
            }
        }

        #endregion

        #region : Field

        Initialization _Initialization;
        
        BSpreadUtility _bspreadutility;
        //eFDCWebService _ws;

        SessionData sessionData;

        //LotHistoryViewPUC LotHistoryViewPUC;
        //TraceDataViewPUC TraceDataViewPUC;

        BTChartUC uchartSingle;// = new BTChartUC();
        BTChartUC uchartTrendChart;// = new BTChartUC();
        BTChartUC uchartDataChart;// = new BTChartUC();
        //BTChartUC uchartTraceDataViewChart = new BTChartUC();
        //BTChartUC uchartSummaryDataViewChart = new BTChartUC();

        private Hashtable _htAlarmColorLine = new Hashtable();
        private Hashtable _htFaultColorLine = new Hashtable();
        private Hashtable _htWarningColorLine = new Hashtable();

        private ArrayList alEqpParamAlias = new ArrayList();
        public bool _bClickOK;

        int _selectedIndex;

        double _dMinAxes;
        double _dMaxAxes;
        double _dAxesSize;

        private LinkedList _llstAlarmToolTipList;
        private LinkedList _llstFaultToolTipList;

        #endregion

        #region : Properity

        public SessionData SessionData
        {
            get { return sessionData; }
            set { sessionData = value; }
        }

        public BTChartUC UchartSingle
        {
            get { return uchartSingle; }
            set { uchartSingle = value; }
        }

        public BTChartUC UchartTrendChart
        {
            get { return uchartTrendChart; }
            set { uchartTrendChart = value; }
        }

        public BTChartUC UchartTDataChart
        {
            get { return uchartDataChart; }
            set { uchartDataChart = value; }
        }

        //public BTChartUC UchartTraceDataViewChart
        //{
        //    get { return uchartTraceDataViewChart; }
        //    set { uchartTraceDataViewChart = value; }
        //}

        //public BTChartUC UchartSummaryDataViewChart
        //{
        //    get { return uchartSummaryDataViewChart; }
        //    set { uchartSummaryDataViewChart = value; }
        //}

        public Hashtable htAlarmColorLine
        {
            get { return _htAlarmColorLine; }
            set { _htAlarmColorLine = value; }
        }

        public Hashtable htFaultColorLine
        {
            get { return _htFaultColorLine; }
            set { _htFaultColorLine = value; }
        }

        public Hashtable htWarningColorLine
        {
            get { return _htWarningColorLine; }
            set { _htWarningColorLine = value; }
        }

        public ArrayList alEQPParamAlias
        {
            get { return alEqpParamAlias; }
            set { alEqpParamAlias = value; }
        }

        public int btctlChart_SelectedIndex
        {
            get { return _selectedIndex; }
            set { _selectedIndex = value; }
        }

        public double dMinAxes
        {
            get { return _dMinAxes; }
            set { _dMinAxes = value; }
        }

        public double dMaxAxes
        {
            get { return _dMaxAxes; }
            set { _dMaxAxes = value; }
        }

        public double dAxesSize
        {
            get { return _dAxesSize; }
            set { _dAxesSize = value; }
        }

        #endregion

        #region : Initialization

        public void InitializePopup()
        {
            InitializeVariable();
            InitializeLayout();

            alarmFaultListUC.PageInfo(sessionData.GetXml(), "", URL, "", "", "", "", "");
            alarmFaultListUC.ShowCheck(true);
            alarmFaultListUC.SetMaxPanel("pnlTopBody");
            alarmFaultListUC.FaultList_ButtonClicked += new AlramFaultListUC.FaultList_ButtonClickHandler(bsprFaultList_ButtonClicked);
            alarmFaultListUC.AlarmList_ButtonClicked += new AlramFaultListUC.AlarmList_ButtonClickHandler(bsprAlarmList_ButtonClicked);
            alarmFaultListUC.WarningList_ButtonClicked += new AlramFaultListUC.WarningList_ButtonClickHandler(bsprWarningList_ButtonClicked);
            alarmFaultListUC.EventList_ButtonClicked += new AlramFaultListUC.EventList_ButtonClickHandler(bsprEventList_ButtonClicked);

            FormClosed += new FormClosedEventHandler(AlarmList_Closed);

            _llstAlarmToolTipList = _Initialization.InitializeToolTipList(Definition.PAGE_KEY_ALARM_FAULT_LIST_UC, Definition.PAGE_KEY_ALARM_LIST, sessionData);
            _llstFaultToolTipList = _Initialization.InitializeToolTipList(Definition.PAGE_KEY_ALARM_FAULT_LIST_UC, Definition.PAGE_KEY_FAULT_LIST, sessionData);
        }

        public void InitializeVariable()
        {
            //_ws = new WebServiceController<eFDCWebService>().Create();

            _Initialization = new Initialization();
            _Initialization.InitializePath();
            _bspreadutility = new BSpreadUtility();

            //LotHistoryViewPUC = new LotHistoryViewPUC();
            //TraceDataViewPUC = new TraceDataViewPUC();
        }

        public void InitializeLayout()
        {
            Title = MultiLanguageHandler.getInstance().GetVariable(Definition.POPUP_TITLE_KEY_ALARM_FAULT_WARNING_LIST);
            alarmFaultListUC.SetMaxPanel(string.Empty);
        }

        #endregion

        //private void DisposeControl()
        //{
        //    try
        //    {

        //        _Initialization = null; ;
                
        //        _bspreadutility = null;
        //        _ws = null;

        //        sessionData = null;

        //        //if (LotHistoryViewPUC != null)
        //        //    LotHistoryViewPUC.Dispose();

        //        //if (TraceDataViewPUC != null)
        //        //    TraceDataViewPUC.Dispose();

        //        //LotHistoryViewPUC = null;
        //        //TraceDataViewPUC = null;

        //        //if (uchartSingle != null)
        //        //    uchartSingle.Dispose();
        //        //if (uchartTrendChart != null)
        //        //    uchartTrendChart.Dispose();
        //        //if (uchartDataChart != null)
        //        //    uchartDataChart.Dispose();

        //        //uchartSingle = null;
        //        //uchartTrendChart = null;
        //        //uchartDataChart = null;


        //        _htAlarmColorLine = null;
        //        _htFaultColorLine = null;
        //        _htWarningColorLine = null;

        //        alEqpParamAlias = null;

        //        _llstAlarmToolTipList = null;
        //        _llstFaultToolTipList = null;

        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex);
        //    }
        //}

        #region : Alarm & Fault & Warning List

        void bsprFaultList_ButtonClicked(bool check, string rawid, string value)
        {
            BTChartUC uchart = null;
            if (_selectedIndex == 0)
                uchart = uchartSingle;
            else if (_selectedIndex == 1)
                uchart = uchartTrendChart;
            else if (_selectedIndex == 2)
                uchart = uchartDataChart;//uchartTraceDataViewChart;
            //else if (SelectedIndex == 3)
            //    uchart = uchartSummaryDataViewChart;
            else
                return;

            if (uchart == null || uchart.GetChartSeriesCount() <= 0) 
                return;

            DateTime dt = Convert.ToDateTime(value);
            LinkedList llst = new LinkedList();
            llst.Add("Time", value);

            if (check)
            {
                if (_htFaultColorLine.ContainsKey(rawid))
                {
                    //ColorLine line = (ColorLine)_htFaultColorLine[rawid];
                    //line.Active = true;

                }
                else
                {
                    List<Series> series = uchart.DrawEventline(llst, dt, Color.Red, rawid, _dMinAxes, _dMaxAxes, _dAxesSize);
                    _htFaultColorLine.Add(rawid, series);
                }
            }
            else
            {
                if (_htFaultColorLine.ContainsKey(rawid))
                {
                    //ColorLine line = (ColorLine)_htFaultColorLine[rawid];
                    //line.Active = false;
                    List<Series> series = (List<Series>)_htFaultColorLine[rawid];
                    for (int i = 0; i < series.Count; i++)
                    {
                        series[i].Clear();
                    }
                    //series.Clear();
                    _htFaultColorLine.Remove(rawid);
                }
                else
                {
                    //ColorLine line = uchart.AddColorLineOfVert(dt, Color.Red);
                    //_htFaultColorLine.Add(rawid, line);
                    //line.Active = false;
                }
            }
        }

        void bsprAlarmList_ButtonClicked(bool check, string rawid, string value)
        {
            BTChartUC uchart = null;
            if (_selectedIndex == 0)
                uchart = uchartSingle;
            else if (_selectedIndex == 1)
                uchart = uchartTrendChart;
            else if (_selectedIndex == 2)
                uchart = uchartDataChart;//uchartTraceDataViewChart;
            //else if (SelectedIndex == 3)
            //    uchart = uchartSummaryDataViewChart;
            else
                return;

            if (uchart == null || uchart.GetChartSeriesCount() <= 0) 
                return;

            DateTime dt = Convert.ToDateTime(value);
            LinkedList llst = new LinkedList();
            llst.Add("Time", value);

            if (check)
            {
                if (_htAlarmColorLine.ContainsKey(rawid))
                {
                    //ColorLine line = (ColorLine)_htAlarmColorLine[rawid];
                    //line.Active = true;
                }
                else
                {
                    //ColorLine line = uchart.AddColorLineOfVert(dt, Color.Green);
                    //_htAlarmColorLine.Add(rawid, line);
                    List<Series> series = uchart.DrawEventline(llst, dt, Color.Green, rawid, _dMinAxes, _dMaxAxes, _dAxesSize);
                    _htAlarmColorLine.Add(rawid, series);
                }
            }
            else
            {
                if (_htAlarmColorLine.ContainsKey(rawid))
                {
                    //ColorLine line = (ColorLine)_htAlarmColorLine[rawid];
                    //line.Active = false;
                    List<Series> series = (List<Series>)_htAlarmColorLine[rawid];
                    for (int i = 0; i < series.Count; i++)
                    {
                        series[i].Clear();
                    }
                    //series.Clear();
                    _htAlarmColorLine.Remove(rawid);
                }
                else
                {
                    //ColorLine line = uchart.AddColorLineOfVert(dt, Color.Green);
                    //_htAlarmColorLine.Add(rawid, line);
                    //line.Active = false;
                }
            }
        }

        void bsprWarningList_ButtonClicked(bool check, string rawid, string value)
        {
            BTChartUC uchart = null;
            if (_selectedIndex == 0)
                uchart = uchartSingle;
            else if (_selectedIndex == 1)
                uchart = uchartTrendChart;
            else if (_selectedIndex == 2)
                uchart = uchartDataChart;//uchartTraceDataViewChart;
            //else if (SelectedIndex == 3)
            //    uchart = uchartSummaryDataViewChart;
            else
                return;

            if (uchart == null || uchart.GetChartSeriesCount() <= 0) 
                return;

            DateTime dt = Convert.ToDateTime(value);
            LinkedList llst = new LinkedList();
            llst.Add("Time", value);

            if (check)
            {
                if (_htWarningColorLine.ContainsKey(rawid))
                {
                    //ColorLine line = (ColorLine)_htWarningColorLine[rawid];
                    //line.Active = true;
                }
                else
                {
                    //ColorLine line = uchart.AddColorLineOfVert(dt, Color.Yellow);
                    //_htWarningColorLine.Add(rawid, line);
                    List<Series> series = uchart.DrawEventline(llst, dt, Color.Yellow, rawid, _dMinAxes, _dMaxAxes, _dAxesSize);
                    _htWarningColorLine.Add(rawid, series);
                }
            }
            else
            {
                if (_htWarningColorLine.ContainsKey(rawid))
                {
                    //ColorLine line = (ColorLine)_htWarningColorLine[rawid];
                    //line.Active = false;
                    List<Series> series = (List<Series>)_htWarningColorLine[rawid];
                    for (int i = 0; i < series.Count; i++)
                    {
                        series[i].Clear();
                    }
                    //series.Clear();
                    _htWarningColorLine.Remove(rawid);
                }
                else
                {
                    //ColorLine line = uchart.AddColorLineOfVert(dt, Color.Yellow);
                    //_htWarningColorLine.Add(rawid, line);
                    //line.Active = false;
                }
            }
        }

        void bsprEventList_ButtonClicked(bool check, string rawid, string param, DateTime value, string type, DataRow dr) //--
        {
            BTChartUC uchart = null;
            if (_selectedIndex == 0)
                uchart = uchartSingle;
            else if (_selectedIndex == 1)
                uchart = uchartTrendChart;
            else if (_selectedIndex == 2)
                uchart = uchartDataChart;//uchartTraceDataViewChart;
            //else if (SelectedIndex == 3)
            //    uchart = uchartSummaryDataViewChart;
            else
                return;

            if (uchart == null || uchart.GetChartSeriesCount() <= 0) 
                return;

            //DateTime dt = Convert.ToDateTime(value);
            LinkedList llst = new LinkedList();

            //string type = dr["type"].ToString();
            //string param = dr["param_name"].ToString();
            //string recipe = dr["recipe_id"].ToString();

            if (check)
            {
                if (type == alarmFaultListUC.AlarmTypeName)
                {
                    if (_htAlarmColorLine.ContainsKey(rawid))
                    {
                    }
                    else
                    {
                        string sLable = string.Empty;
                        string sColumn = string.Empty;

                        for (int j = 0; j < _llstAlarmToolTipList.Count; j++)
                        {
                            sLable = _llstAlarmToolTipList.GetKey(j).ToString();
                            sColumn = _llstAlarmToolTipList.GetValue(j).ToString();

                            if (dr.Table.Columns.Contains(sColumn))
                                llst.Add(sLable, dr[sColumn].ToString());
                        }


                        List<Series> series = uchart.DrawEventline(llst, value, Color.Green, rawid, _dMinAxes, _dMaxAxes, _dAxesSize);
                        _htAlarmColorLine.Add(rawid, series);
                    }
                }
                else if (type == alarmFaultListUC.FaultTypeName)
                {
                    if (_htFaultColorLine.ContainsKey(rawid))
                    {
                    }
                    else
                    {
                        for (int i = 0; i < alEqpParamAlias.Count; i++)
                        {
                            if (alEqpParamAlias[i].ToString() != param)
                            {
                            }

                            else
                            {
                                string sLable = string.Empty;
                                string sColumn = string.Empty;

                                for (int j = 0; j < _llstFaultToolTipList.Count; j++)
                                {
                                    sLable = _llstFaultToolTipList.GetKey(j).ToString();
                                    sColumn = _llstFaultToolTipList.GetValue(j).ToString();

                                    if (dr.Table.Columns.Contains(sColumn))
                                        llst.Add(sLable, dr[sColumn].ToString());
                                }

                                List<Series> series = uchart.DrawEventline(llst, value, Color.Red, rawid, _dMinAxes, _dMaxAxes, _dAxesSize);
                                _htFaultColorLine.Add(rawid, series);
                            }
                        }
                    }
                }
                else if (type == alarmFaultListUC.WarningTypeName)
                {
                    if (_htWarningColorLine.ContainsKey(rawid))
                    {
                    }
                    else
                    {
                        for (int i = 0; i < alEqpParamAlias.Count; i++)
                        {
                            if (alEqpParamAlias[i].ToString() != param)
                            {
                            }

                            else
                            {
                                string sLable = string.Empty;
                                string sColumn = string.Empty;

                                for (int j = 0; j < _llstFaultToolTipList.Count; j++)
                                {
                                    sLable = _llstFaultToolTipList.GetKey(j).ToString();
                                    sColumn = _llstFaultToolTipList.GetValue(j).ToString();

                                    if (dr.Table.Columns.Contains(sColumn))
                                        llst.Add(sLable, dr[sColumn].ToString());
                                }
                               

                                List<Series> series = uchart.DrawEventline(llst, value, Color.Yellow, rawid, _dMinAxes, _dMaxAxes, _dAxesSize);
                                _htWarningColorLine.Add(rawid, series);
                            }
                        }
                    }
                }
            }
            else
            {
                if (type == alarmFaultListUC.AlarmTypeName)
                {
                    if (_htAlarmColorLine.ContainsKey(rawid))
                    {
                        List<Series> series = (List<Series>)_htAlarmColorLine[rawid];
                        for (int i = 0; i < series.Count; i++)
                        {
                            series[i].Clear();
                        }
                        //series.Clear();
                        _htAlarmColorLine.Remove(rawid);
                    }
                }
                else if (type == alarmFaultListUC.FaultTypeName)
                {
                    if (_htFaultColorLine.ContainsKey(rawid))
                    {
                        List<Series> series = (List<Series>)_htFaultColorLine[rawid];
                        for (int i = 0; i < series.Count; i++)
                        {
                            series[i].Clear();
                        }
                        //series.Clear();
                        _htFaultColorLine.Remove(rawid);
                    }
                }
                else if (type == alarmFaultListUC.WarningTypeName)
                {
                    if (_htWarningColorLine.ContainsKey(rawid))
                    {
                        List<Series> series = (List<Series>)_htWarningColorLine[rawid];
                        for (int i = 0; i < series.Count; i++)
                        {
                            series[i].Clear();
                        }
                        //series.Clear();
                        _htWarningColorLine.Remove(rawid);
                    }
                }
            }
        }




        #endregion

        #region : Button

        #region :: Function
        #endregion

        #region :: Event

        private void bbtnAlarmListOK_Click(object sender, EventArgs e)
        {
            Close();

            _bClickOK = true;
        }

        private void bbtnAlarmListCancel_Click(object sender, EventArgs e)
        {
            Close();

            if (alarmFaultListUC != null)
                alarmFaultListUC.ClearList();

            if (uchartSingle != null && uchartSingle.GetChartSeriesCount() > 0)
            {
                uchartSingle.ClearEventLine();
                uchartTrendChart.ClearEventLine();
                _htAlarmColorLine.Clear();
                _htFaultColorLine.Clear();
                _htWarningColorLine.Clear();
            }

            if (uchartDataChart != null && uchartDataChart.GetChartSeriesCount() > 0)
            {
                uchartDataChart.ClearEventLine();
                _htAlarmColorLine.Clear();
                _htFaultColorLine.Clear();
                _htWarningColorLine.Clear();
            }

            //if (uchartSummaryDataViewChart.GetChartSeriesCount() > 0)
            //{
            //    uchartSummaryDataViewChart.ClearEventLine();
            //    _htAlarmColorLine.Clear();
            //    _htFaultColorLine.Clear();
            //    _htWarningColorLine.Clear();
            //}

            _bClickOK = false;
        }

        private void AlarmList_Closed(object sender, EventArgs e)
        {
            if (!_bClickOK)
            {
                if (uchartSingle != null && uchartSingle.GetChartSeriesCount() > 0)
                {
                    alarmFaultListUC.ClearList();
                    uchartSingle.ClearEventLine();
                    uchartTrendChart.ClearEventLine();
                    _htAlarmColorLine.Clear();
                    _htFaultColorLine.Clear();
                    _htWarningColorLine.Clear();
                }

                if (uchartDataChart != null && uchartDataChart.GetChartSeriesCount() > 0)
                {
                    uchartDataChart.ClearEventLine();
                    _htAlarmColorLine.Clear();
                    _htFaultColorLine.Clear();
                    _htWarningColorLine.Clear();
                }

                //if (uchartSummaryDataViewChart.GetChartSeriesCount() > 0)
                //{
                //    uchartSummaryDataViewChart.ClearEventLine();
                //    _htAlarmColorLine.Clear();
                //    _htFaultColorLine.Clear();
                //    _htWarningColorLine.Clear();
                //}
            }
            _bClickOK = false;
        }

        #endregion

        #endregion

        #region : Public
        public void ClearList()
        {
            alarmFaultListUC.ClearList();
        }
        public void SetRowFocus(DateTime dt)
        {
            alarmFaultListUC.SetRowFocus(dt);
        }
        public void SetCheck(Hashtable _htRawID)
        {
            if (_htRawID.Count > 0)
            {
                alarmFaultListUC.SetCheck(_htRawID);
            }
        }

        public void SetAlarmFaultList(string eqpAlias, string moduleid, ArrayList alparamAlias, string lotid, DateTime start, DateTime end)
        {
            alarmFaultListUC.SetAlarmFaultList(eqpAlias, moduleid, alparamAlias, lotid, start, end);
        }

        //public void SetAlarmFaultList(DataTable dtCondition, string eqpColumn, string moduleColumn, string paramColumn, string lotColumn, string startColumn, string endColumn)
        //{
        //    if (dtCondition != null && dtCondition.Rows.Count > 0)
        //    {
        //        if (dtCondition.Columns.Contains(eqpColumn) && dtCondition.Columns.Contains(moduleColumn) && dtCondition.Columns.Contains(paramColumn) &&
        //            dtCondition.Columns.Contains(lotColumn) && dtCondition.Columns.Contains(startColumn)  && dtCondition.Columns.Contains(endColumn))
        //        {
        //            foreach (DataRow dr in dtCondition.Rows)
        //            {
        //                alarmFaultListUC.SetAlarmFaultList(dr[eqpColumn].ToString(), dr[moduleColumn].ToString(), 
        //                                                        dr[paramColumn].ToString(), dr[lotColumn].ToString(), 
        //                                                        dr[startColumn], dr[endColumn]);
        //            }
        //        }
        //    }
        //}
        #endregion
    }
}
