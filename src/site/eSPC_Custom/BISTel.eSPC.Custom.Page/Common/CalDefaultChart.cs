using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
using Steema.TeeChart.Styles;
using BISTel.PeakPerformance.Statistics.Application.ControlChart;

//modified by enkim 2012.05.21 SPC-851
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.Styles;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts;
using System.Threading;
using BISTel.eSPC.Page.Common;
//modified end SPC-851

namespace BISTel.eSPC.Custom.Page.Common
{
    public partial class CalDefaultChart : CalBaseChart
    {

        string _xBarChartType = Definition.CHART_TYPE.XBAR;
        string[] _parameters;
        ChartUtility _chartUtil;

        public CalDefaultChart(SourceDataManager dataManager)
        {
            InitializeComponent();
            this.DataManager = dataManager;
            _chartUtil = new ChartUtility();

        }

        #region PageLoad & Initialize

        #endregion

        #region Override Method.
        
        protected override void MakeDataSourceToDrawSPCChart()
        {
            if (this.Name.Equals(Definition.CHART_TYPE.RAW))
            {
                base.MakeDataSourceToDrawSPCChart(false);
                return;
            }
            else
            {
                this.MakeDataSourceToDrawSPCChart(false);
            }
        }

        protected override void MakeDataSourceToDrawSPCChart(bool includeEQPModule)
        {
            if (this.Name.Equals(Definition.CHART_TYPE.RAW))
            {
                base.MakeDataSourceToDrawSPCChart(includeEQPModule);
                return;
            }
            else
            {
                DateTime startDt = DateTime.Now;
                System.Diagnostics.Debug.WriteLine("[Diagnostics] worker thread {0}: ** MakeDataSourceToDrawSPCChart {1} ** start - {2}", Thread.CurrentThread.ManagedThreadId, this.NAME, startDt.ToString("yyyy-MM-dd HH:mm:ss.fff"));

                ReleaseData();

                this.dtDataSource = this.DataManager.RawDataTableOriginal.Clone();

                LinkedList chartBindingColumnNames = CommonChart.GetChartBindingColumns(this._xBarChartType, lstRawColumn, includeEQPModule);

                List<string> chartOrignalColumnNames = new List<string>();
                foreach (DataColumn dataColumn in this.dtDataSource.Columns)
                {
                    chartOrignalColumnNames.Add(dataColumn.ColumnName);
                }

                foreach (string columnName in chartOrignalColumnNames)
                {
                    if (!chartBindingColumnNames.Contains(columnName.ToUpper()) && !chartBindingColumnNames.Contains(columnName.ToLower()))
                    {
                        this.dtDataSource.Columns.Remove(columnName);
                    }
                }

                if (!this.dtDataSource.Columns.Contains(Definition.CHART_COLUMN.TIME2))
                {
                    this.dtDataSource.Columns.Add(Definition.CHART_COLUMN.TIME2, typeof(string));
                }
                if (!this.dtDataSource.Columns.Contains(CommonChart.COLUMN_NAME_SEQ_INDEX))
                {
                    this.dtDataSource.Columns.Add(CommonChart.COLUMN_NAME_SEQ_INDEX, typeof(int));
                }

                string chartName = CommonChart.GetChartNameSeries(this.Name);


                int iChartDataIdx = this.DataManager.RawDataTableOriginal.Columns.IndexOf(chartName);
                int iTimeIdxOrigin = this.DataManager.RawDataTableOriginal.Columns.IndexOf(Definition.CHART_COLUMN.TIME);

                int iTimeIdx = this.dtDataSource.Columns.IndexOf(Definition.CHART_COLUMN.TIME);
                int iTime2Idx = this.dtDataSource.Columns.IndexOf(Definition.CHART_COLUMN.TIME2);
                int iSeqIdx = this.dtDataSource.Columns.IndexOf(CommonChart.COLUMN_NAME_SEQ_INDEX);

                int iRow = 0;

                for (int i = 0; i < this.DataManager.DataRowCount; i++)
                {
                    if (iChartDataIdx > 0 && this.DataManager.RawDataTableOriginal.Rows[i][iChartDataIdx].ToString() != "")
                    {
                        this.dtDataSource.ImportRow(this.DataManager.RawDataTableOriginal.Rows[i]);

                        //string sTime = this.DataManager.RawDataTableOriginal.Rows[i][iTimeIdxOrigin].ToString();
                        this.dtDataSource.Rows[iRow][iTime2Idx] = ((DateTime)this.DataManager.RawDataTableOriginal.Rows[i][iTimeIdxOrigin]).ToString(Definition.DATETIME_FORMAT_yyyyMMDDHHmm);
                        this.dtDataSource.Rows[iRow][iSeqIdx] = iRow;

                        iRow++;
                    }
                }

                this.dtDataSource.AcceptChanges();

                DateTime endDt = DateTime.Now;
                System.Diagnostics.Debug.WriteLine("[Diagnostics] worker thread {0}: ** MakeDataSourceToDrawSPCChart : {1} ** end - {2}, duration: {3}", Thread.CurrentThread.ManagedThreadId, chartName, endDt.ToString("yyyy-MM-dd HH:mm:ss.fff"), endDt - startDt);
                System.Diagnostics.Debug.WriteLine("[Diagnostics]");
            }
        }


        //modified by enkim 2012.05.25 SPC-851
        protected override void DrawChartWithSeriesInfo()
        {
            SeriesInfo si = null;
            ChartUtility chartUtil = new ChartUtility();
            CommonChart.llstChartColumn = new LinkedList();
            LinkedList llstChartColumn = CommonChart.GetChartSeries(this._xBarChartType, lstRawColumn);
            int iCount = (int)ChartUtility.CHAERT_SERIES_COLOR.COUNT;

            for (int i = 0; i < this.dtDataSource.Columns.Count; i++)
            {
                string seriesName = this.dtDataSource.Columns[i].ColumnName;

                if (seriesName == CommonChart.COLUMN_NAME_SEQ_INDEX ||
                    seriesName == Definition.CHART_COLUMN.TIME ||
                    seriesName == Definition.CHART_COLUMN.TIME2 ||
                    seriesName == Definition.CHART_COLUMN.DTSOURCEID ||
                    seriesName == Definition.COL_TOGGLE_YN ||
                    lstRawColumn.Contains(seriesName))
                    continue;
                si = new SeriesInfo(typeof(ExtremeBFastLine), seriesName, this.dtDataSource, CommonChart.COLUMN_NAME_SEQ_INDEX, seriesName);
                si.TreatNulls = TreatNullsStyle.DoNotPaint;


                switch (seriesName)
                {
                    case Definition.CHART_COLUMN.UCL: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.UCL); break;
                    case Definition.CHART_COLUMN.LCL: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.LCL); break;
                    case Definition.CHART_COLUMN.LSL: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.LSL); break;
                    case Definition.CHART_COLUMN.USL: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.USL); break;
                    case Definition.CHART_COLUMN.MIN: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.MIN); break;
                    case Definition.CHART_COLUMN.MAX: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.MAX); break;
                    case Definition.CHART_COLUMN.TARGET: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.TARGET); break;
                    default:
                        if ((seriesName == Definition.CHART_COLUMN.RAW)
                           || (seriesName == Definition.CHART_COLUMN.STDDEV)
                           || (seriesName == Definition.CHART_COLUMN.AVG)
                           || (seriesName == Definition.CHART_COLUMN.RANGE)
                           || (seriesName == Definition.CHART_COLUMN.MA)
                           || (seriesName == Definition.CHART_COLUMN.MSD)
                           || (seriesName == Definition.CHART_COLUMN.MR)
                           || (seriesName == Definition.CHART_COLUMN.MEAN)
                           || (seriesName == Definition.CHART_COLUMN.EWMAMEAN)
                           || (seriesName == Definition.CHART_COLUMN.EWMARANGE)
                           || (seriesName == Definition.CHART_COLUMN.EWMASTDDEV))
                        {
                            si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.AVG);
                        }
                        else
                            si.SeriesColor = chartUtil.GetSeriesColor(iCount++);

                        break;
                }
                this.DrawChart(si);
            }
        }

        protected override void DrawChartWithRawSeriesInfo()
        {
            SeriesInfo si = null;
            ChartUtility chartUtil = new ChartUtility();
            DataTable dtTemp = new DataTable();
            ArrayList arrTemp = new ArrayList();
            Type tempType = null;
            LinkedList lnkList = new LinkedList();

            if (this.dtDataSource.Rows.Count == 0)
                return;

            for (int i = 0; i < this.dtDataSource.Columns.Count; i++)
            {
                string seriesName = this.dtDataSource.Columns[i].ColumnName;
                string seriesNameTemp = this.dtDataSource.Columns[i].ColumnName.Split('^')[0];

                if (seriesName == CommonChart.COLUMN_NAME_SEQ_INDEX)
                {
                    tempType = this.dtDataSource.Rows[0][i].GetType();
                }
                else if (lstRawColumn.Contains(seriesName))
                {
                    if (dtTemp.Columns.Contains(seriesNameTemp))
                        continue;
                    else if (!lnkList.Contains(seriesNameTemp))
                    {
                        dtTemp = new DataTable();
                        dtTemp.Columns.Add(CommonChart.COLUMN_NAME_SEQ_INDEX, tempType);
                        if (!dtTemp.Columns.Contains("TIME"))
                        {
                            dtTemp.Columns.Add("TIME", typeof(DateTime));
                        }
                        if (!dtTemp.Columns.Contains(Definition.CHART_COLUMN.TIME2))
                        {
                            dtTemp.Columns.Add(Definition.CHART_COLUMN.TIME2, typeof(string));
                        }
                        for (int k = 0; k < this.dtDataSource.Rows.Count; k++)
                        {
                            if (this.dtDataSource.Rows[k][i] != null && this.dtDataSource.Rows[k][i].ToString().Length > 0)
                            {
                                dtTemp.Columns.Add(seriesNameTemp, this.dtDataSource.Rows[k][i].GetType());
                                break;
                            }
                        }
                        lnkList.Add(seriesNameTemp, dtTemp.Clone());
                        arrTemp.Add(seriesNameTemp);
                    }
                }
            }

            if (lnkList.Count > 0)
            {
                for (int i = 0; i < arrTemp.Count; i++)
                {
                    DataRow dr = null;
                    DataTable dt = new DataTable();
                    dt = ((DataTable)lnkList[arrTemp[i].ToString()]).Clone();
                    if (dt.Columns.Count > 3)
                    {
                        string sTempColumnName = dt.Columns[3].ColumnName;

                        for (int j = 0; j < this.dtDataSource.Rows.Count; j++)
                        {
                            for (int k = 0; k < this.dtDataSource.Columns.Count; k++)
                            {
                                if (this.dtDataSource.Columns[k].ColumnName.Split('^')[0] == sTempColumnName)
                                {
                                    if (this.dtDataSource.Rows[j][k] != null && this.dtDataSource.Rows[j][k].ToString().Length > 0)
                                    {
                                        dr = dt.NewRow();
                                        dr[0] = dtDataSource.Rows[j][CommonChart.COLUMN_NAME_SEQ_INDEX]; ;
                                        dr[1] = dtDataSource.Rows[j]["TIME"];
                                        dr[2] = dtDataSource.Rows[j][Definition.CHART_COLUMN.TIME2];
                                        dr[3] = dtDataSource.Rows[j][k];
                                        dt.Rows.Add(dr);
                                    }
                                }
                            }
                        }

                        lnkList.Remove(arrTemp[i].ToString());
                        lnkList.Add(arrTemp[i].ToString(), dt);
                    }
                }

                int jcolor = 0;

                for (int i = 0; i < arrTemp.Count; i++)
                {
                    si = new SeriesInfo(typeof(ExtremeBFastLine), arrTemp[i].ToString(), ((DataTable)lnkList[arrTemp[i].ToString()]), CommonChart.COLUMN_NAME_SEQ_INDEX, arrTemp[i].ToString());
                    si.TreatNulls = TreatNullsStyle.DoNotPaint;

                    si.SeriesColor = chartUtil.GetSeriesColor(jcolor);
                    if (si.SeriesColor == Color.Red || si.SeriesColor == Color.Black)
                    {
                        jcolor++;
                        si.SeriesColor = chartUtil.GetSeriesColor(jcolor);
                    }
                    this.DrawChart(si);
                    jcolor++;
                }
            }
        }


        protected override void DrawChartWithSeriesInfoForSumChart()
        {
            SeriesInfo si = null;
            ChartUtility chartUtil = new ChartUtility();
            LinkedList llstChartColumn = CommonChart.GetChartSeries(this._xBarChartType, lstRawColumn);
            int iCount = (int)ChartUtility.CHAERT_SERIES_COLOR.COUNT;

            DateTime startDt = DateTime.Now;
            System.Diagnostics.Debug.WriteLine("[Diagnostics] worker thread {0}: ** DrawChartWithSeriesInfoForSumChart {1} ** start - {2}", Thread.CurrentThread.ManagedThreadId, this.NAME, startDt.ToString("yyyy-MM-dd HH:mm:ss.fff"));

            for (int i = 0; i < llstChartColumn.Count; i++)
            {
                string colName = llstChartColumn.GetKey(i).ToString();

                if (colName != CommonChart.COLUMN_NAME_SEQ_INDEX &&
                    colName != Definition.CHART_COLUMN.TIME &&
                    colName != Definition.CHART_COLUMN.TIME2 &&
                    colName != Definition.CHART_COLUMN.DTSOURCEID &&
                    colName != Definition.COL_TOGGLE_YN &&
                    !lstRawColumn.Contains(colName))
                {
                    string seriesName = llstChartColumn[colName.ToUpper()].ToString();

                    si = new SeriesInfo(typeof(ExtremeBFastLine), seriesName, this.dtDataSource, CommonChart.COLUMN_NAME_SEQ_INDEX, colName.ToUpper());
                    si.TreatNulls = TreatNullsStyle.DoNotPaint;

                    switch (seriesName)
                    {
                        case Definition.CHART_COLUMN.UCL: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.UCL); break;
                        case Definition.CHART_COLUMN.LCL: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.LCL); break;
                        case Definition.CHART_COLUMN.LSL: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.LSL); break;
                        case Definition.CHART_COLUMN.USL: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.USL); break;
                        case Definition.CHART_COLUMN.MIN: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.MIN); break;
                        case Definition.CHART_COLUMN.MAX: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.MAX); break;
                        case Definition.CHART_COLUMN.TARGET: si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.TARGET); break;
                        default:
                            if ((seriesName == Definition.CHART_COLUMN.RAW)
                               || (seriesName == Definition.CHART_COLUMN.STDDEV)
                               || (seriesName == Definition.CHART_COLUMN.AVG)
                               || (seriesName == Definition.CHART_COLUMN.RANGE)
                               || (seriesName == Definition.CHART_COLUMN.MA)
                               || (seriesName == Definition.CHART_COLUMN.MSD)
                               || (seriesName == Definition.CHART_COLUMN.MR)
                               || (seriesName == Definition.CHART_COLUMN.MEAN)
                               || (seriesName == Definition.CHART_COLUMN.EWMAMEAN)
                               || (seriesName == Definition.CHART_COLUMN.EWMARANGE)
                               || (seriesName == Definition.CHART_COLUMN.EWMASTDDEV))
                            {
                                si.SeriesColor = chartUtil.GetSeriesColor((int)ChartUtility.CHAERT_SERIES_COLOR.AVG);
                            }
                            else
                                si.SeriesColor = chartUtil.GetSeriesColor(iCount++);

                            break;
                    }

                    DateTime startDtts = DateTime.Now;
                    System.Diagnostics.Debug.WriteLine("[Diagnostics] worker thread {0}: ** DrawChart {1} ** start - {2}", Thread.CurrentThread.ManagedThreadId, this.NAME, startDtts.ToString("yyyy-MM-dd HH:mm:ss.fff"));

                    this.DrawChart(si);

                    DateTime endDtts = DateTime.Now;
                    System.Diagnostics.Debug.WriteLine("[Diagnostics] worker thread {0}: ** DrawChart : {1} ** end - {2}, duration: {3}", Thread.CurrentThread.ManagedThreadId, this.NAME, endDtts.ToString("yyyy-MM-dd HH:mm:ss.fff"), endDtts - startDt);
                    System.Diagnostics.Debug.WriteLine("[Diagnostics]");
                }
            }

            DateTime endDt = DateTime.Now;
            System.Diagnostics.Debug.WriteLine("[Diagnostics] worker thread {0}: ** DrawChartWithSeriesInfoForSumChart : {1} ** end - {2}, duration: {3}", Thread.CurrentThread.ManagedThreadId, this.NAME, endDt.ToString("yyyy-MM-dd HH:mm:ss.fff"), endDt - startDt);
            System.Diagnostics.Debug.WriteLine("[Diagnostics]");
        }
        protected override void DrawChartWithRawSeriesInfoForSumChart()
        {
            SeriesInfo si = null;
            ChartUtility chartUtil = new ChartUtility();
            DataTable dtTemp = new DataTable();
            ArrayList arrTemp = new ArrayList();
            LinkedList lnkList = new LinkedList();

            if (this.dtDataSource.Rows.Count == 0)
                return;

            DateTime startDt = DateTime.Now;
            System.Diagnostics.Debug.WriteLine("[Diagnostics] worker thread {0}: ** DrawChartWithRawSeriesInfoForSumChart {1} ** start - {2}", Thread.CurrentThread.ManagedThreadId, this.NAME, startDt.ToString("yyyy-MM-dd HH:mm:ss.fff"));

            for (int i = 0; i < this.dtDataSource.Columns.Count; i++)
            {
                string seriesName = this.dtDataSource.Columns[i].ColumnName;
                string seriesNameTemp = this.dtDataSource.Columns[i].ColumnName.Split('^')[0];

                if (lstRawColumn.Contains(seriesName))
                {
                    if (dtTemp.Columns.Contains(seriesNameTemp))
                        continue;
                    else if (!lnkList.Contains(seriesNameTemp))
                    {
                        dtTemp = new DataTable();
                        dtTemp.Columns.Add(CommonChart.COLUMN_NAME_SEQ_INDEX, typeof(int));
                        if (!dtTemp.Columns.Contains("TIME"))
                        {
                            dtTemp.Columns.Add("TIME", typeof(DateTime));
                        }
                        if (!dtTemp.Columns.Contains(Definition.CHART_COLUMN.TIME2))
                        {
                            dtTemp.Columns.Add(Definition.CHART_COLUMN.TIME2, typeof(string));
                        }

                        for (int k = 0; k < this.dtDataSource.Rows.Count; k++)
                        {
                            if (this.dtDataSource.Rows[k][i] != null && this.dtDataSource.Rows[k][i].ToString().Length > 0)
                            {
                                dtTemp.Columns.Add(seriesNameTemp, this.dtDataSource.Rows[k][i].GetType());
                                break;
                            }
                        }
                        lnkList.Add(seriesNameTemp, dtTemp.Clone());
                        arrTemp.Add(seriesNameTemp);
                    }
                }
            }

            if (lnkList.Count > 0)
            {
                for (int i = 0; i < arrTemp.Count; i++)
                {
                    DataRow dr = null;
                    DataTable dt = new DataTable();
                    dt = ((DataTable)lnkList[arrTemp[i].ToString()]).Clone();
                    if (dt.Columns.Count > 3)
                    {
                        string sTempColumnName = dt.Columns[3].ColumnName;
                        for (int j = 0; j < this.dtDataSource.Rows.Count; j++)
                        {
                            for (int k = 0; k < this.dtDataSource.Columns.Count; k++)
                            {
                                if (this.dtDataSource.Columns[k].ColumnName.Split('^')[0] == sTempColumnName)
                                {
                                    if (this.dtDataSource.Rows[j][k] != null && this.dtDataSource.Rows[j][k].ToString().Length > 0)
                                    {
                                        dr = dt.NewRow();
                                        dr[0] = dtDataSource.Rows[j][CommonChart.COLUMN_NAME_SEQ_INDEX];
                                        dr[1] = dtDataSource.Rows[j]["TIME"];
                                        dr[2] = dtDataSource.Rows[j][Definition.CHART_COLUMN.TIME2];
                                        dr[3] = dtDataSource.Rows[j][k];
                                        dt.Rows.Add(dr);
                                    }
                                }
                            }
                        }

                        lnkList.Remove(arrTemp[i].ToString());
                        lnkList.Add(arrTemp[i].ToString(), dt);
                    }
                }

                int jcolor = 0;

                for (int i = 0; i < arrTemp.Count; i++)
                {
                    si = new SeriesInfo(typeof(ExtremeBFastLine), arrTemp[i].ToString(), ((DataTable)lnkList[arrTemp[i].ToString()]), CommonChart.COLUMN_NAME_SEQ_INDEX, arrTemp[i].ToString());
                    si.TreatNulls = TreatNullsStyle.DoNotPaint;

                    si.SeriesColor = chartUtil.GetSeriesColor(jcolor);
                    if (si.SeriesColor == Color.Red || si.SeriesColor == Color.Black)
                    {
                        jcolor++;
                        si.SeriesColor = chartUtil.GetSeriesColor(jcolor);
                    }
                    this.DrawChart(si);
                    jcolor++;
                }
            }

            DateTime endDt = DateTime.Now;
            System.Diagnostics.Debug.WriteLine("[Diagnostics] worker thread {0}: ** DrawChartWithRawSeriesInfoForSumChart : {1} ** end - {2}, duration: {3}", Thread.CurrentThread.ManagedThreadId, this.NAME, endDt.ToString("yyyy-MM-dd HH:mm:ss.fff"), endDt - startDt);
            System.Diagnostics.Debug.WriteLine("[Diagnostics]");
        }
        //modified end SPC-851

        public override string[] UsedParameters(Steema.TeeChart.Styles.Series s)
        {
            return _parameters;
        }

        public override void DrawCrossLine_WithParametersSEQIndex(string seqIndex)
        {

            foreach (Series s in this.SPCChart.Chart.Series)
            {
                if (s.Visible)
                {
                    SeriesInfo seriesInfo = this.SPCChart.GetSeriesInfo(s);

                    string filter = CommonChart.COLUMN_NAME_SEQ_INDEX + "='" + seqIndex + "'";
                    DataRow[] selectedRow = seriesInfo.SeriesData.Select(filter);

                    if (selectedRow.Length == 1)
                    {
                        string yValue = selectedRow[0][seriesInfo.SeriesName].ToString();

                        DrawCrossLine(Convert.ToDouble(seqIndex), Convert.ToDouble(yValue));
                    }

                }
            }

        }

        private bool GetSeriesVisibleType(string _key)
        {
            bool bRtn = true;
            _key = this._mlthandler.GetVariable(_key);
            if (llstChartSeriesVisibleType == null) return bRtn;
            for (int j = 0; j < llstChartSeriesVisibleType.Count; j++)
            {
                string strKey = llstChartSeriesVisibleType.GetKey(j).ToString();
                if (_key.Equals(strKey))
                {
                    bRtn = (bool)llstChartSeriesVisibleType.GetValue(j);
                    break;
                }
            }

            return bRtn;
        }

        #endregion


        #region EventHandler



        #endregion


        #region User Defined Method.
        protected void MakeDataTable(LinkedList lstChartColumn)
        {
            int iRow = 0;
            string chartName = this.NAME;

            if (this.Name == Definition.CHART_TYPE.XBAR)
            {
                chartName = Definition.CHART_COLUMN.MEAN;
            }
            else if (this.NAME.Contains("EWMA_"))
            {
                chartName = this.NAME.Replace("_", "");
            }

            for(int idx = 0; idx < lstChartColumn.Count; idx++)
            {
                if (!this.DataManager.RawDataTableOriginal.Columns.Contains(lstChartColumn.GetKey(idx).ToString()))
                {
                    this.DataManager.RawDataTableOriginal.Columns.Add(lstChartColumn.GetKey(idx).ToString());
                }
                if (!this.dtDataSource.Columns.Contains(lstChartColumn.GetKey(idx).ToString()))
                {
                    this.dtDataSource.Columns.Add(lstChartColumn.GetKey(idx).ToString());
                }
            }

            for (int i = 0; i < this.DataManager.DataRowCount; i++)
            {
                if (this.DataManager.RawDataTableOriginal.Rows[i][chartName].ToString() != "")
                {
                    this.dtDataSource.ImportRow(this.DataManager.RawDataTableOriginal.Rows[i]);

                    //string sTime = this.dtDataSource.Rows[iRow][Definition.CHART_COLUMN.TIME].ToString();
                    this.dtDataSource.Rows[iRow][Definition.CHART_COLUMN.TIME2] = ((DateTime)this.dtDataSource.Rows[iRow][Definition.CHART_COLUMN.TIME]).ToString(Definition.DATETIME_FORMAT_yyyyMMDDHHmm);
                    this.dtDataSource.Rows[iRow][CommonChart.COLUMN_NAME_SEQ_INDEX] = iRow;

                    iRow++;
                }
            }
        }

        public void SettingXBarInfo(string xBarChartType, string sXLabel, List<string> _lstRawColumn, LinkedList _llstChartSeriesVisibleType)
        {
            this._xBarChartType = xBarChartType;
            this.xLabel = sXLabel;
            this.lstRawColumn = _lstRawColumn;
            this.llstChartSeriesVisibleType = _llstChartSeriesVisibleType;
            this.isViewButtonList = true;
            this.IsVisibleLegendScrollBar = true;
            this.IsVisibleShadow = true;

            this.InitializePage();
        }


        private string ChartSeriesGroupName(string sSeriesName)
        {

            string sGroupName = string.Empty;
            if (sSeriesName == Definition.CHART_COLUMN.UCL || sSeriesName == Definition.CHART_COLUMN.LCL)
                sGroupName = this._mlthandler.GetVariable(Definition.CHART_SERIES.CONTROL_LIMIT);
            else if (sSeriesName == Definition.CHART_COLUMN.USL || sSeriesName == Definition.CHART_COLUMN.LSL)
                sGroupName = this._mlthandler.GetVariable(Definition.CHART_SERIES.SPEC);
            else if (sSeriesName == Definition.CHART_COLUMN.MIN || sSeriesName == Definition.CHART_COLUMN.MAX)
                sGroupName = this._mlthandler.GetVariable(Definition.CHART_SERIES.MIN_MAX);
            else
            {
                if (this.lstRawColumn.Contains(sSeriesName))
                    sGroupName = this._mlthandler.GetVariable(Definition.CHART_SERIES.POINT);
                else
                    sGroupName = sSeriesName;
            }

            return sGroupName;
        }
        #endregion
    }
}
