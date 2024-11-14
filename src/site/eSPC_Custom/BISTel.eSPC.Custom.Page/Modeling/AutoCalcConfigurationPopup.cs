using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Statistics.Algorithm.Stat;

using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts.SeriesInfos;
using BISTel.PeakPerformance.Client.BISTelControl.BTeeCharts;
using BISTel.PeakPerformance.Client.DataHandler;

using BISTel.eSPC.Common;
using BISTel.eSPC.FacadeCallWS.eSPCWebService;

using Steema.TeeChart;
using Steema.TeeChart.Styles;
using System.Reflection;
using BISTel.eSPC.Custom.Page.Common;

namespace BISTel.eSPC.Custom.Page.Modeling
{
    public partial class AutoCalcConfigurationPopup : BasePopupFrm
    {
        #region ::: Field

        private eSPCWebService.eSPCWebService _wsSPC = null;
        private eSPCCustomWebService.eSPCCustomWebService _wsCustom = null;

        //Initialization _Initialization;
        BSpreadUtility _bspreadutility;
        MultiLanguageHandler _mlthandler;

        Initialization _Initialization;
        SortedList _slColumnIndex;
        LinkedList _llColumnMapping;

        //BISTel.eSPC.Common.BSpreadUtility _SpreadUtil;
        BISTel.eSPC.Common.CommonUtility _ComUtil;
        private LinkedList _LimitOptionList;

        private string _sConfigRawID;

        private DataTable _dtAutoCalc;
        private string _ori_autocalc_count="0";
        private string _ori_autocalc_raw_count="0";
        private string _ori_autocalc_stat_count="0";
        private string _defaultSampleCount;

        private SessionData _sessionData;

        #endregion


        #region ::: Properties


        #endregion


        #region ::: Constructor


        public AutoCalcConfigurationPopup()
        {
            InitializeComponent();
        }

        public void isDefaultModel()
        {
            this.bLabel3.Visible = false;
            this.blblAutoInitialCalcCount.Visible = false;
            this.btxtAutoInitialCalcCount.Visible = false;
            this.blblRawInitCount.Visible = false;
            this.btxtRawInitCount.Visible = false;
            this.blblStatInitCount.Visible = false;
            this.btxtStatInitCount.Visible = false;
        }

        #endregion


        #region ::: PageLoad & Initialize

        public void InitializePopup()
        {
            if (this._wsSPC == null)
            {
                this._wsSPC = new WebServiceController<eSPCWebService.eSPCWebService>().Create();
            }

            if (this._wsCustom == null)
            {
                this._wsCustom = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();
                _wsCustom.Timeout = CustomDefine.WEBSERVICE_TIMEOUT;
            }

            this._mlthandler = MultiLanguageHandler.getInstance();

            this._ComUtil = new CommonUtility();

            this._Initialization = new Initialization();
            this._Initialization.InitializePath();

            this._bspreadutility = new BSpreadUtility();
            this._LimitOptionList = new LinkedList();

            this.REFRESH_YN = false;
            this.bComboType.Items.AddRange(new string[] { "SCHEDULE", "COUNT" });
            this.bComboType.SelectedIndex = 0;

            _defaultSampleCount = _ComUtil.NVL(Configuration.getInstance().CustomConfig("spc_count_auto_calc_max_sample_count"), "", true);

            if (string.IsNullOrEmpty(_defaultSampleCount))
                _defaultSampleCount = "30";

            this.bLabel1.Text = string.Format("The number of sample data can not exceed {0}.", _defaultSampleCount);

            DataSet dsOption = _wsSPC.GetAutoCalculationOption(Definition.CODE_CATEGORY_AUTOCALC_OPTION);

            if (dsOption != null && dsOption.Tables.Count > 0)
            {
                foreach (DataRow dr in dsOption.Tables[0].Rows)
                {
                    this._LimitOptionList.Add(dr[Definition.VARIABLE_CODE], dr[Definition.VARIABLE_NAME].ToString());
                    this.bComboOption.Items.Add(dr[Definition.VARIABLE_NAME].ToString());
                    this.bComboSpecOption.Items.Add(dr[Definition.VARIABLE_NAME].ToString());
                }
            }

            foreach(string item in Definition.CALCULATION_SIDED) {
                this.bComboSpecSided.Items.Add(item);
            }


            //this.InitializeDataButton();
            this.InitializeBSpread();

            this.blblMinSampleCnt.Text = this._mlthandler.GetVariable(Definition.LABEL.MINSAMPLECNT);

            //AUTOCALC_DATASET = _wsCustom.GetSpcAutoCalculateTemplateConfig((new LinkedList()).GetSerialData()).Tables[0].Copy();
            //if (_dtAutoCalc.Rows.Count <= 0)
            //{
            //    DataRow row = this._dtAutoCalc.NewRow();
            //    row["CREATE_BY"] = this._sessionData.UserId;
            //    row["CREATE_DTTS"] = DateTime.Now;
            //    this._dtAutoCalc.Rows.Add(row);
            //}
        }

        //SPC-1155 AutoCalculation chart type별로 설정 - 2013.11.26 by stella kim.
        private void InitializeBSpread()
        {
            this._slColumnIndex = new SortedList();
            this._slColumnIndex = this._Initialization.InitializeColumnHeader(ref bsprAutoCalc, Definition.PAGE_KEY_SPC_CONFIGURATION, true, Definition.PAGE_KEY_SPC_CONFIGURATION_AUTO_CALCULATION);

            this.bsprAutoCalc.UseGeneralContextMenu = false;
            this.bsprAutoCalc.UseAutoSort = false;

            LinkedList llconidtion = new LinkedList();
            llconidtion.Add(Definition.CONDITION_KEY_CATEGORY, Definition.CODE_CATEGORY_CONTROL_CHART);

            DataSet dsControlChart = this._wsSPC.CreateAutoCalculationData(llconidtion.GetSerialData());
            this.bsprAutoCalc.DataSet = dsControlChart;

            string[] option = (string[])this._LimitOptionList.GetValueList().ToArray(typeof(string));
            this._bspreadutility.SetComboBoxCellTypeForColumn(this.bsprAutoCalc.ActiveSheet.Columns[(int)this._slColumnIndex[_mlthandler.GetVariable(Definition.COL_HEADER_KEY_SPC_CALCULATION_OPTION)]], option);
            this._bspreadutility.SetComboBoxCellTypeForColumn(this.bsprAutoCalc.ActiveSheet.Columns[(int)this._slColumnIndex[_mlthandler.GetVariable(Definition.COL_HEADER_KEY_SPC_CALCULATION_SIDED)]], Definition.CALCULATION_SIDED);
            
            if (!"-1".Equals(_ComUtil.NVL(_sConfigRawID, "-1", true)))
                this.bsprAutoCalc.ActiveSheet.Columns[(int)this._slColumnIndex[_mlthandler.GetVariable(Definition.COL_HEADER_KEY_SPC_CALCULATE_COUNT)]].Visible = false;

            this._llColumnMapping = new LinkedList();
            this.SetColumnMappingInfo(dsControlChart);
        }

        private void SetColumnMappingInfo(DataSet ds)   //CODE_MST_PP의 chart name과 MODEL_AUTOCALC_MST_SPC의 chart name을 mapping.
        {
            DataTable dsChart = ds.Tables[0];
            string name = string.Empty;

            foreach (DataRow row in dsChart.Rows)
            {
                name = row["NAME"].ToString();

                switch (name)
                {
                    case Definition.AUTOCALC_CHART_TYPE.EWMA_MEAN:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.EWMA_MEAN, Definition.AUTOCALC_COLUMN.EWMA_MEAN);
                        break;
                    case Definition.AUTOCALC_CHART_TYPE.EWMA_RANGE:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.EWMA_RANGE, Definition.AUTOCALC_COLUMN.EWMA_RANGE);
                        break;
                    case Definition.AUTOCALC_CHART_TYPE.EWMA_STDDEV:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.EWMA_STDDEV, Definition.AUTOCALC_COLUMN.EWMA_STDDEV);
                        break;
                    case Definition.AUTOCALC_CHART_TYPE.MA:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.MA, Definition.AUTOCALC_COLUMN.MA);
                        break;
                    case Definition.AUTOCALC_CHART_TYPE.MR:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.MR, Definition.AUTOCALC_COLUMN.MR);
                        break;
                    case Definition.AUTOCALC_CHART_TYPE.MSD:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.MSD, Definition.AUTOCALC_COLUMN.MSD);
                        break;
                    case Definition.AUTOCALC_CHART_TYPE.RANGE:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.RANGE, Definition.AUTOCALC_COLUMN.RANGE);
                        break;
                    case Definition.AUTOCALC_CHART_TYPE.RAW:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.RAW, Definition.AUTOCALC_COLUMN.RAW);
                        break;
                    case Definition.AUTOCALC_CHART_TYPE.STDDEV:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.STDDEV, Definition.AUTOCALC_COLUMN.STDDEV);
                        break;
                    case Definition.AUTOCALC_CHART_TYPE.XBAR:
                        this._llColumnMapping.Add(Definition.AUTOCALC_CHART_TYPE.XBAR, Definition.AUTOCALC_COLUMN.XBAR);
                        break;
                }
            }
        }

        private void MakeAutoCalculateData()
        {
            foreach (DataColumn dc in this._dtAutoCalc.Columns)
            {
                string colName = dc.ColumnName;
                int index = 0;

                foreach (object obj in _llColumnMapping.GetValueList())
                {
                    string chartName = (string)obj + "_";

                    if (colName.StartsWith(chartName) && !colName.Contains("RAWID"))
                    {
                        if (colName.EndsWith("_CL_YN"))     //Auto Calculation YN
                        {
                            if (this._dtAutoCalc.Rows[0][colName].ToString() == "Y")
                                this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CL_YN].Value = Definition.VARIABLE_TRUE;
                            else
                                this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CL_YN].Value = Definition.VARIABLE_FALSE;
                        }

                        if (colName.EndsWith("_CALC_CNT") && !colName.Equals(COLUMN.SAMPLE_RAW_CNT) && !colName.Equals(COLUMN.SAMPLE_STATS_CALC_CNT))  //Auto Calculation Count
                        {
                            this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CALC_CNT].Value = this._dtAutoCalc.Rows[0][colName].ToString();
                        }

                        if (colName.EndsWith("_CALC_OPTION"))     //Auto Calculation Limit to Use - Sigma, %, Constant
                        {
                            if (this._dtAutoCalc.Rows[0][colName].ToString().ToString() == "P")
                            {
                                this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CALC_OPTION].Value = this._LimitOptionList[LimitOption.PERCENT.ToString()].ToString();
                            }
                            else if (this._dtAutoCalc.Rows[0][colName].ToString() == "C")
                            {
                                this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CALC_OPTION].Value = LimitOption.CONSTANT.ToString();
                            }
                            else
                            {
                                this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CALC_OPTION].Value = LimitOption.SIGMA.ToString();
                            }
                        }

                        if (colName.EndsWith("_CALC_VALUE"))     //Auto Calculation value
                        {
                            if (!string.IsNullOrEmpty(this._dtAutoCalc.Rows[0][colName].ToString()))
                                this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CALC_VALUE].Value = this._dtAutoCalc.Rows[0][colName].ToString();
                        }
                        if (colName.EndsWith("_CALC_SIDED"))     //Auto Calculation Sided
                        {
                            if (this._dtAutoCalc.Rows[0][colName].ToString() == "L")
                            {
                                this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CALC_SIDED].Value = AutoCalcSideOption.LOWER.ToString();
                            }
                            else if (this._dtAutoCalc.Rows[0][colName].ToString() == "U")
                            {
                                this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CALC_SIDED].Value = AutoCalcSideOption.UPPER.ToString();
                            }
                            else
                            {
                                this.bsprAutoCalc.ActiveSheet.Cells[index, (int)AutoCalcColumnIndex.CALC_SIDED].Value = AutoCalcSideOption.BOTH.ToString();
                            }
                        }
                    }

                    index++;
                }
            }
        }


        //public void InitializeDataButton()
        //{
        //    this.FunctionName = Definition.FUNC_KEY_SPC_MODELING;
        //}


        #endregion


        #region :DATA PROPERTY
        //DATA PROPERTY

        public string ORI_AUTOCALC_COUNT
        {
            set { _ori_autocalc_count = value; }
        }

        public string ORI_AUTOCALC_RAW_COUNT
        {
            set { _ori_autocalc_raw_count = value; }
        }

        public SessionData SessionData
        {
            set { _sessionData = value; }
        }

        public string ORI_AUTOCALC_STAT_COUNT
        {
            set { _ori_autocalc_stat_count = value; }
        }

        public string CONFIG_RAWID
        {
            get { return _sConfigRawID; }
            set { _sConfigRawID = value; }
        }

        public string AUTOCALC_PERIOD
        {
            get { return this.btxtAutoCalcPeriod.Text; }
            set { this.btxtAutoCalcPeriod.Text = value; }
        }

        public string CALC_COUNT
        {
            get { return this.btxtAutoCalcCount.Text; }
            set { this.btxtAutoCalcCount.Text = value; }
        }

        //SPC-658 Initial Count
        public string INITIAL_CALC_COUNT
        {
            get { return this.btxtAutoInitialCalcCount.Text; }
            set { this.btxtAutoInitialCalcCount.Text = value; }

        }

        public bool REFRESH_YN { get;set; }

        public string MIN_SAMPLES
        {
            get { return this.btxtMinSamples.Text; }
            set { this.btxtMinSamples.Text = value; }
        }

        public string DEFAULT_PERIOD
        {
            get { return this.btxtDefaultPeriod.Text; }
            set { this.btxtDefaultPeriod.Text = value; }
        }

        public string MAX_PERIOD
        {
            get { return this.btxtMaxPeriod.Text; }
            set { this.btxtMaxPeriod.Text = value; }
        }

        public string CONTROL_LIMIT
        {
            get { return this.btxtControlLimit.Text; }
            set { this.btxtControlLimit.Text = value; }
        }

        public string SPEC_LIMIT
        {
            get { return this.btxtSpecLimit.Text; }
            set { this.btxtSpecLimit.Text = value; }
        }

        public string CONTROL_THRESHOLD
        {
            get { return this.btxtControlThreshold.Text; }
            set { this.btxtControlThreshold.Text = value; }
        }

        public string SPEC_THRESHOLD
        {
            get { return this.btxtSpecThreshold.Text; }
            set { this.btxtSpecThreshold.Text = value; }
        }

        //SPC-1155 by stella
        public string AUTOCALC_OPTION
        {
            get
            {
                string sOption = string.Empty;
                if (this._LimitOptionList.GetValueList().Contains(this.bComboOption.SelectedItem))
                {
                    sOption = this._LimitOptionList.GetKey(this.bComboOption.SelectedIndex).ToString();
                }

                if (sOption == LimitOption.SIGMA.ToString())
                    return "S";
                else if (sOption == LimitOption.PERCENT.ToString())
                    return "P";
                else if (sOption == LimitOption.CONSTANT.ToString())
                    return "C";
                else
                    return "S";
            }
        }

        public string AUTOCALC_SPEC_OPTION
        {
            get
            {
                string sOption = string.Empty;
                if (this._LimitOptionList.GetValueList().Contains(this.bComboSpecOption.SelectedItem))
                {
                    sOption = this._LimitOptionList.GetKey(this.bComboSpecOption.SelectedIndex).ToString();
                }

                if (sOption == LimitOption.SIGMA.ToString())
                    return "S";
                else if (sOption == LimitOption.PERCENT.ToString())
                    return "P";
                else if (sOption == LimitOption.CONSTANT.ToString())
                    return "C";
                else
                    return "S";
            }
        }

        public DataTable AUTOCALC_DATASET
        {
            get
            {
                return _dtAutoCalc;
            }
            set
            {
                _dtAutoCalc = value;

                if (_dtAutoCalc != null)
                {
                    //# Data가 없을 경우 Row를 하나 생성한다.
                    if (_dtAutoCalc.Rows.Count.Equals(0))
                    {
                        DataRow newRow = _dtAutoCalc.NewRow();
                        newRow[COLUMN.MODEL_CONFIG_RAWID] = _ComUtil.NVL(_sConfigRawID, "-1", true);

                        _dtAutoCalc.Rows.Add(newRow);
                    }

                    //#Default Binding
                    this.ControlBindings();

                    //# Default 값을 입력
                    if (_dtAutoCalc.Rows[0][COLUMN.AUTO_CALC_TYPE].Equals(DBNull.Value))
                    {
                        _dtAutoCalc.Rows[0][COLUMN.AUTO_CALC_TYPE] = Definition.TYPE_DISPLAY_SCHEDULE;
                        this.bComboType.SelectedIndex = 0;
                    }
                    else
                    {
                        if (_dtAutoCalc.Rows[0][COLUMN.AUTO_CALC_TYPE].Equals(Definition.TYPE_DISPLAY_SCHEDULE))
                            this.bComboType.SelectedIndex = 0;
                        else
                            this.bComboType.SelectedIndex = 1;
                    }

                    if (_dtAutoCalc.Rows[0][COLUMN.AUTOCALC_PERIOD].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.AUTOCALC_PERIOD] = "30";

                    if (_dtAutoCalc.Rows[0][COLUMN.MIN_SAMPLES].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.MIN_SAMPLES] = "30";

                    if (_dtAutoCalc.Rows[0][COLUMN.DEFAULT_PERIOD].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.DEFAULT_PERIOD] = "30";

                    if (_dtAutoCalc.Rows[0][COLUMN.MAX_PERIOD].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.MAX_PERIOD] = "90";

                    if (_dtAutoCalc.Rows[0][COLUMN.CONTROL_LIMIT].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.CONTROL_LIMIT] = "3";

                    if (_dtAutoCalc.Rows[0][COLUMN.CONTROL_LIMIT_OPTION].Equals(DBNull.Value))
                    {
                        this.bComboOption.SelectedIndex = 0;
                        _dtAutoCalc.Rows[0][COLUMN.CONTROL_LIMIT_OPTION] = AUTOCALC_OPTION;
                    }

                    if (_dtAutoCalc.Rows[0]["SPEC_LIMIT_OPTION"].Equals(DBNull.Value))
                    {
                        this.bComboSpecOption.SelectedIndex = 0;
                        _dtAutoCalc.Rows[0]["SPEC_LIMIT_OPTION"] = AUTOCALC_SPEC_OPTION;
                    }

                    if (_dtAutoCalc.Rows[0][COLUMN.USE_GLOBAL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.USE_GLOBAL_YN] = "Y";

                    if (_dtAutoCalc.Rows[0][COLUMN.CONTROL_THRESHOLD].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.CONTROL_THRESHOLD] = "50";

                    //if (_dtAutoCalc.Rows[0]["SPEC_THRESHOLD"].Equals(DBNull.Value))
                    //    _dtAutoCalc.Rows[0]["SPEC_THRESHOLD"] = "50";

                    if (_dtAutoCalc.Rows[0][COLUMN.STD_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.STD_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.RAW_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.RAW_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.MEAN_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.MEAN_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.STD_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.STD_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.RANGE_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.RANGE_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.EWMA_M_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.EWMA_M_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.EWMA_R_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.EWMA_R_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.EWMA_S_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.EWMA_S_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.MA_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.MA_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.MS_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.MS_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.MR_CL_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.MR_CL_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.ZONE_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.ZONE_YN] = "Y";

                    if (_dtAutoCalc.Rows[0][COLUMN.SHIFT_CALC_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.SHIFT_CALC_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.WITHOUT_IQR_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.WITHOUT_IQR_YN] = "N";

                    if (_dtAutoCalc.Rows[0][COLUMN.SAMPLE_WITHOUT_OOS_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.SAMPLE_WITHOUT_OOS_YN] = 'N';

                    if (_dtAutoCalc.Rows[0][COLUMN.THRESHOLD_OFF_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.THRESHOLD_OFF_YN] = 'N';

                    if (_dtAutoCalc.Rows[0][COLUMN.PRE_CL_COMPARISON_SKIP_YN].Equals(DBNull.Value))
                        _dtAutoCalc.Rows[0][COLUMN.PRE_CL_COMPARISON_SKIP_YN] = "N";

                    this.MakeAutoCalculateData();
                    this.InitializeLayout();
                }
            }
        }

        public void InitializeLayout()
        {
            foreach (DataRow dr in this._dtAutoCalc.Rows)
            {
                if (dr[COLUMN.USE_GLOBAL_YN].ToString() == "Y")
                    this.bCheckGlobal.Checked = true;
                else
                    this.bCheckGlobal.Checked = false;

                if (dr[COLUMN.CONTROL_LIMIT_OPTION].ToString() == "S")
                    this.bComboOption.SelectedIndex = this._LimitOptionList.GetKeyList().IndexOf(LimitOption.SIGMA.ToString());
                else if (dr[COLUMN.CONTROL_LIMIT_OPTION].ToString() == "P")
                    this.bComboOption.SelectedIndex = this._LimitOptionList.GetKeyList().IndexOf(LimitOption.PERCENT.ToString());
                else if (dr[COLUMN.CONTROL_LIMIT_OPTION].ToString() == "C")
                    this.bComboOption.SelectedIndex = this._LimitOptionList.GetKeyList().IndexOf(LimitOption.CONSTANT.ToString());

                if (dr["SPEC_LIMIT_OPTION"].ToString() == "S")
                    this.bComboSpecOption.SelectedIndex = this._LimitOptionList.GetKeyList().IndexOf(LimitOption.SIGMA.ToString());
                else if (dr["SPEC_LIMIT_OPTION"].ToString() == "P")
                    this.bComboSpecOption.SelectedIndex = this._LimitOptionList.GetKeyList().IndexOf(LimitOption.PERCENT.ToString());
                else if (dr["SPEC_LIMIT_OPTION"].ToString() == "C")
                    this.bComboSpecOption.SelectedIndex = this._LimitOptionList.GetKeyList().IndexOf(LimitOption.CONSTANT.ToString());

                if (dr["SPEC_CALC_SIDED"].ToString() == "U")
                {
                    this.bComboSpecSided.SelectedItem = AutoCalcSideOption.UPPER.ToString();
                }
                else if (dr["SPEC_LIMIT_OPTION"].ToString() == "L")
                {
                    this.bComboSpecSided.SelectedItem = AutoCalcSideOption.LOWER.ToString();
                }
                else
                {
                    this.bComboSpecSided.SelectedItem = AutoCalcSideOption.BOTH.ToString();
                }
            }
        }

        private void StringYNToBoolean(object sender, ConvertEventArgs cevent)
        {
            if (cevent.DesiredType != typeof(Boolean)) return;

            if (cevent.Value.Equals("Y"))
                cevent.Value = true;
            else
                cevent.Value = false;
        }

        private void BooleanToStringYN(object sender, ConvertEventArgs cevent)
        {
            if (cevent.DesiredType != typeof(string)) return;

            if (cevent.Value.Equals(true))
                cevent.Value = "Y";
            else
                cevent.Value = "N";
        }


        public bool InputValidation(bool isMsgDisplay)
        {
            return this.InputValidation(isMsgDisplay, false);
        }

        public bool InputValidation(bool isMsgDisplay, bool isEachCheck)
        {
            bool result = true;

            if (isEachCheck)
            {

                if (AUTOCALC_PERIOD.Length.Equals(0))
                {
                    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_AUTO_CALC_PERIOD", null, null);
                    result = false;
                }

                if (MIN_SAMPLES.Length.Equals(0))
                {
                    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_MIN_SAMPLE", null, null);
                    result = false;
                }

                if (DEFAULT_PERIOD.Length.Equals(0))
                {
                    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_DEFUALT_PERIOD", null, null);
                    result = false;
                }

                if (MAX_PERIOD.Length.Equals(0))
                {
                    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_MAX_PERIOD", null, null);
                    result = false;
                }

                if (CONTROL_LIMIT.Length.Equals(0))
                {
                    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_CONTROL_LIMIT", null, null);
                    result = false;
                }

                if (CONTROL_THRESHOLD.Length.Equals(0))
                {
                    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_THRESHOLD", null, null);
                    result = false;
                }

                //if (SPEC_THRESHOLD.Length.Equals(0))
                //{
                //    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_THRESHOLD", null, null);
                //    result = false;
                //}
            }
            else
            {
                if (this.bComboType.SelectedItem.ToString() == Definition.TYPE_DISPLAY_SCHEDULE)
                {
                    if (AUTOCALC_PERIOD.Length.Equals(0) || MIN_SAMPLES.Length.Equals(0) || DEFAULT_PERIOD.Length.Equals(0) ||
                    MAX_PERIOD.Length.Equals(0) || CONTROL_THRESHOLD.Length.Equals(0))
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_AUTO_CALC_OPTION", null, null);
                        result = false;
                    }
                }
                else
                {
                    if (CONTROL_THRESHOLD.Length.Equals(0))
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_AUTO_CALC_OPTION", null, null);
                        result = false;
                    }

                    if (this.btxtRawSampleCount.Text != "" && int.Parse(this.btxtRawSampleCount.Text) < 3)
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_VAL_GREATER_THAN_OPTION", new string[] { "Raw Sample Count", "2" }, null);
                        result = false;
                    }
                    else if (this.btxtStatSampleCount.Text != "" && int.Parse(this.btxtStatSampleCount.Text) < 3)
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_VAL_GREATER_THAN_OPTION", new string[] { "Statistics Sample Count", "2" }, null);
                        result = false;
                    }

                    if (this.btxtStatSampleCount.Text != "" && int.Parse(this.btxtRawSampleCount.Text) > 30)
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_VAL_SMALLER_THAN_OPTION", new string[] { "Raw Sample Count", "30" }, null);
                        result = false;
                    }
                    else if (this.btxtStatSampleCount.Text != "" && int.Parse(this.btxtStatSampleCount.Text) > 30)
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_VAL_SMALLER_THAN_OPTION", new string[] { "Statistics Sample Count", "30" }, null);
                        result = false;
                    }

                    if (this.btxtRawSamplePeriod.Text!="" && int.Parse(this.btxtRawSamplePeriod.Text) < 1 )
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_VAL_GREATER_THAN_OPTION", new string[] { "Raw Sample Period", "0" }, null);
                        result = false;
                    }
                    else if(this.btxtStatSamplePeriod.Text != "" && int.Parse(this.btxtStatSamplePeriod.Text) < 1)
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_VAL_GREATER_THAN_OPTION", new string[] { "Statistics Sample Period", "0" }, null);
                        result = false;
                    }
                }

                if (double.Parse(CONTROL_THRESHOLD) > 99 || double.Parse(CONTROL_THRESHOLD) < 0)
                {
                    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_NUM", null, null);
                    result = false;
                }
                if (CONTROL_THRESHOLD.Length > 5)
                {
                    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_DECIMAL", null, null);
                    result = false;
                }

                if (CONTROL_THRESHOLD == "0")
                {
                    if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_THRESHOLD", null, null);
                    result = false;
                }

                if (!SPEC_THRESHOLD.Length.Equals(0))
                {
                    if (double.Parse(SPEC_THRESHOLD) > 99 || double.Parse(SPEC_THRESHOLD) < 0)
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_INPUT_NUM", null, null);
                        result = false;
                    }
                    if (SPEC_THRESHOLD.Length > 5)
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_DECIMAL", null, null);
                        result = false;
                    }

                    if (SPEC_THRESHOLD == "0")
                    {
                        if (isMsgDisplay) MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_VALID_THRESHOLD", null, null);
                        result = false;
                    }
                }

                if (!SetAutoCalculationSpread())
                    return false;

                if (bComboType.SelectedItem.ToString() == Definition.TYPE_DISPLAY_SCHEDULE)
                {
                    if (String.IsNullOrEmpty(CALC_COUNT))
                    {
                        _dtAutoCalc.Rows[0][COLUMN.INITIAL_CALC_COUNT] = DBNull.Value;
                    }
                    else
                    {
                        _dtAutoCalc.Rows[0][COLUMN.INITIAL_CALC_COUNT] = CALC_COUNT;
                    }
                }
                else
                {
                    if(this._ori_autocalc_raw_count != _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_CALC_CNT].ToString())
                    {
                        _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_INITIAL_CNT] = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_CALC_CNT] != DBNull.Value ? _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_CALC_CNT] : DBNull.Value;
                    }

                    if (this._ori_autocalc_stat_count != _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_CALC_CNT].ToString())
                    {
                        _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_INITIAL_CNT] = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_CALC_CNT] != DBNull.Value ? _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_CALC_CNT] : DBNull.Value;
                    }
                }
            }

            return result;
        }


        #endregion


        #region ::: User Defined Method.

        //spc-1191 by stella : Config의 autocalc가 uncheck 된 경우에도 Set Auto Caculation item의 값은 변경 될 수 있어야하므로 따로 메소드화.
        public bool SetAutoCalculationSpread()
        {
            bool result = true;

            //변경된 DATA를 다시 _dtAutoCalc 테이블에 넣어줌.
            foreach (FarPoint.Win.Spread.Row row in this.bsprAutoCalc.ActiveSheet.Rows)
            {
                string chartName = this.bsprAutoCalc.ActiveSheet.Cells[row.Index, (int)AutoCalcColumnIndex.NAME].Value.ToString();

                //~~CALC_CL_YN 값 설정
                string colName = this._llColumnMapping[chartName].ToString() + "_" + AutoCalcColumnIndex.CL_YN.ToString();
                if (this.bsprAutoCalc.ActiveSheet.Cells[row.Index, (int)AutoCalcColumnIndex.CL_YN].Value.ToString() == Definition.VARIABLE_TRUE)
                {
                    this._dtAutoCalc.Rows[0][colName] = 'Y';
                }
                else
                {
                    this._dtAutoCalc.Rows[0][colName] = 'N';
                }

                //Global Setting Check
                if (this.bCheckGlobal.Checked)
                {
                    //~~CALC_VALUE
                    colName = this._llColumnMapping[chartName].ToString() + "_" + AutoCalcColumnIndex.CALC_VALUE.ToString();

                    if (CONTROL_LIMIT.Length.Equals(0))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_AUTO_CALC_OPTION", null, null);
                        return false;
                    }
                    this._dtAutoCalc.Rows[0][colName] = CONTROL_LIMIT;

                    //~~CALC_OPTION
                    colName = this._llColumnMapping[chartName].ToString() + "_" + AutoCalcColumnIndex.CALC_OPTION.ToString();

                    if (AUTOCALC_OPTION.Length.Equals(0))
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_SELECT_OPTION", null, null);
                        result = false;
                    }
                    this._dtAutoCalc.Rows[0][colName] = AUTOCALC_OPTION;

                }
                else
                {
                    //~~CALC_VALUE
                    colName = this._llColumnMapping[chartName].ToString() + "_" + AutoCalcColumnIndex.CALC_VALUE.ToString();

                    if (this.bsprAutoCalc.ActiveSheet.Cells[row.Index, (int)AutoCalcColumnIndex.CALC_VALUE].Value != null &&
                        (!string.IsNullOrEmpty(this.bsprAutoCalc.ActiveSheet.Cells[row.Index, (int)AutoCalcColumnIndex.CALC_VALUE].Value.ToString())))
                    {
                        this._dtAutoCalc.Rows[0][colName] = this.bsprAutoCalc.ActiveSheet.Cells[row.Index, (int)AutoCalcColumnIndex.CALC_VALUE].Value;
                    }
                    else
                    {
                        MSGHandler.DisplayMessage(MSGType.Information, "SPC_INFO_INPUT_CALC_VALUE", null, null);
                        return false;
                    }

                    //~~CALC_OPTION
                    colName = this._llColumnMapping[chartName].ToString() + "_" + AutoCalcColumnIndex.CALC_OPTION.ToString();

                    if (this.bsprAutoCalc.ActiveSheet.Cells[row.Index, (int)AutoCalcColumnIndex.CALC_OPTION].Value.ToString() == LimitOption.CONSTANT.ToString())
                    {
                        this._dtAutoCalc.Rows[0][colName] = "C";
                    }
                    else if (this.bsprAutoCalc.ActiveSheet.Cells[row.Index, (int)AutoCalcColumnIndex.CALC_OPTION].Value.ToString() == this._LimitOptionList[LimitOption.PERCENT.ToString()].ToString())
                    {
                        this._dtAutoCalc.Rows[0][colName] = "P";
                    }
                    else
                    {
                        this._dtAutoCalc.Rows[0][colName] = "S";
                    }
                }

                //~~CALC_SIDED
                colName = this._llColumnMapping[chartName].ToString() + "_" + AutoCalcColumnIndex.CALC_SIDED.ToString();
                if (this.bsprAutoCalc.ActiveSheet.Cells[row.Index, (int)AutoCalcColumnIndex.CALC_SIDED].Value.ToString() == AutoCalcSideOption.UPPER.ToString())
                {
                    this._dtAutoCalc.Rows[0][colName] = "U";
                }
                else if (this.bsprAutoCalc.ActiveSheet.Cells[row.Index, (int)AutoCalcColumnIndex.CALC_SIDED].Value.ToString() == AutoCalcSideOption.LOWER.ToString())
                {
                    this._dtAutoCalc.Rows[0][colName] = "L";
                }
                else
                {
                    this._dtAutoCalc.Rows[0][colName] = "B";
                }

            }

            //USE GLOBAL YN 
            if (this.bCheckGlobal.Checked)
            {
                this._dtAutoCalc.Rows[0][COLUMN.USE_GLOBAL_YN] = "Y";
                this._dtAutoCalc.Rows[0][COLUMN.CONTROL_LIMIT_OPTION] = AUTOCALC_OPTION;
            }
            else
            {
                this._dtAutoCalc.Rows[0][COLUMN.USE_GLOBAL_YN] = "N";
                this._dtAutoCalc.Rows[0][COLUMN.CONTROL_LIMIT_OPTION] = AUTOCALC_OPTION;
            }

            this._dtAutoCalc.Rows[0]["SPEC_LIMIT_OPTION"] = AUTOCALC_SPEC_OPTION;

            return result;
        }

        private void SetConfigRow(string argColumn, BTextBox bTxtBox)
        {
            if (bTxtBox.Text.Length > 0)
            {
                try
                {
                    _dtAutoCalc.Rows[0][argColumn] = double.Parse(bTxtBox.Text.Trim());
                }
                catch
                {
                    _dtAutoCalc.Rows[0][argColumn] = DBNull.Value;
                    bTxtBox.Text = null;
                }
            }
            else
                _dtAutoCalc.Rows[0][argColumn] = DBNull.Value;
        }

        // JIRA No.SPC-600 Change unit of Minimum Samples to flexable unit (like Lot, Wafer...) - 2011.09.10 by ANDREW KO
        // No.5 on GF Communication Sheet 20110612 V1.21 - 2011.09.10 by ANDREW KO
        public void SetUnitOfValue(string sUnit)
        {
            blblMinSampleCnt.Text = sUnit;
        }
        #endregion

        #region ::: EventHandler

        private void btxtSpec_Validated(object sender, EventArgs e)
        {
            BTextBox btxtMst = (BTextBox)sender;

            switch (btxtMst.Name)
            {
                case "btxtAutoCalcCount":
                    this.SetConfigRow(COLUMN.CALC_COUNT, btxtMst);
                    break;
                case "btxtRawSamplePeriod":
                    this.SetConfigRow(COLUMN.SAMPLE_RAW_PERIOD, btxtMst);
                    break;
                case "btxtRawAutoCalcCount":
                    this.SetConfigRow(COLUMN.SAMPLE_RAW_CALC_CNT, btxtMst);
                    break;
                case "btxtStatSamplePeriod":
                    this.SetConfigRow(COLUMN.SAMPLE_STATS_PERIOD, btxtMst);
                    break;
                case "btxtStatAutoCalcCount":
                    this.SetConfigRow(COLUMN.SAMPLE_STATS_CALC_CNT, btxtMst);
                    break;
                case "btxtRawSampleCount":
                    this.SetConfigRow(COLUMN.SAMPLE_RAW_CNT, btxtMst);
                    break;
                case "btxtStatSampleCount":
                    this.SetConfigRow(COLUMN.SAMPLE_STATS_CNT, btxtMst);
                    break;
            }
        }

        #endregion

        private void bCheckGlobal_CheckedChanged(object sender, EventArgs e)
        {
            if (bCheckGlobal.Checked)
            {
                this.bsprAutoCalc.ActiveSheet.Columns[(int)AutoCalcColumnIndex.CALC_VALUE].Locked = true;
                this.bsprAutoCalc.ActiveSheet.Columns[(int)AutoCalcColumnIndex.CALC_OPTION].Locked = true;

                this.btxtControlLimit.Enabled = true;
                this.bComboOption.Enabled = true;
            }
            else
            {
                this.bsprAutoCalc.ActiveSheet.Columns[(int)AutoCalcColumnIndex.CALC_VALUE].Locked = false;
                this.bsprAutoCalc.ActiveSheet.Columns[(int)AutoCalcColumnIndex.CALC_OPTION].Locked = false;

                this.btxtControlLimit.Enabled = false;
                this.bComboOption.Enabled = false;
            }
        }

        private void bComboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BComboBox bcSender = ((BComboBox)sender);

            if (bcSender.SelectedIndex == 0)         //auto calc type : schedule
            {
                this.tbPanelOptionForType.Visible = true;
                this.tblAutoCalcOptionCount.Visible = false;

                if (_dtAutoCalc != null)
                {
                    _dtAutoCalc.Rows[0][COLUMN.AUTO_CALC_TYPE] = Definition.TYPE_DISPLAY_SCHEDULE;
                    this.btxtAutoCalcPeriod.Text = _dtAutoCalc.Rows[0][COLUMN.AUTOCALC_PERIOD].Equals(DBNull.Value) ? "30" : _dtAutoCalc.Rows[0][COLUMN.AUTOCALC_PERIOD].ToString();
                    this.btxtAutoCalcCount.Text = _dtAutoCalc.Rows[0][COLUMN.CALC_COUNT].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.CALC_COUNT].ToString();
                    this.btxtAutoInitialCalcCount.Text = _dtAutoCalc.Rows[0][COLUMN.INITIAL_CALC_COUNT].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.INITIAL_CALC_COUNT].ToString();
                    this.btxtMinSamples.Text = _dtAutoCalc.Rows[0][COLUMN.MIN_SAMPLES].Equals(DBNull.Value) ? "30" : _dtAutoCalc.Rows[0][COLUMN.MIN_SAMPLES].ToString();
                    this.btxtDefaultPeriod.Text = _dtAutoCalc.Rows[0][COLUMN.DEFAULT_PERIOD].Equals(DBNull.Value) ? "30" : _dtAutoCalc.Rows[0][COLUMN.DEFAULT_PERIOD].ToString();
                    this.btxtMaxPeriod.Text = _dtAutoCalc.Rows[0][COLUMN.MAX_PERIOD].Equals(DBNull.Value) ? "90" : _dtAutoCalc.Rows[0][COLUMN.MAX_PERIOD].ToString();
                    this.bchkAutoCalcIQR.Checked = _dtAutoCalc.Rows[0][COLUMN.WITHOUT_IQR_YN].Equals("Y");
                }
            }
            else        //auto calc type : count
            {
                this.tbPanelOptionForType.Visible = false;
                this.tblAutoCalcOptionCount.Visible = true;

                if (_dtAutoCalc != null)
                {
                    _dtAutoCalc.Rows[0][COLUMN.AUTO_CALC_TYPE] = Definition.TYPE_DISPLAY_COUNT;
                    this.btxtRawSamplePeriod.Text = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_PERIOD].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_PERIOD].ToString();
                    this.btxtRawSampleCount.Text = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_CNT].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_CNT].ToString();
                    this.btxtRawAutoCalcCount.Text = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_CALC_CNT].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_CALC_CNT].ToString();
                    this.btxtRawInitCount.Text = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_INITIAL_CNT].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.SAMPLE_RAW_INITIAL_CNT].ToString();

                    this.btxtStatSamplePeriod.Text = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_PERIOD].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_PERIOD].ToString();
                    this.btxtStatSampleCount.Text = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_CNT].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_CNT].ToString();
                    this.btxtStatAutoCalcCount.Text = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_CALC_CNT].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_CALC_CNT].ToString();
                    this.btxtStatInitCount.Text = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_INITIAL_CNT].Equals(DBNull.Value) ? "" : _dtAutoCalc.Rows[0][COLUMN.SAMPLE_STATS_INITIAL_CNT].ToString();
                    this.bchkOOSFilter.Checked = _dtAutoCalc.Rows[0][COLUMN.SAMPLE_WITHOUT_OOS_YN].Equals("Y");
                }
            }

            if (_dtAutoCalc != null)
            {
                this.btxtControlThreshold.Text = _dtAutoCalc.Rows[0][COLUMN.CONTROL_THRESHOLD].Equals(DBNull.Value) ? "50" : _dtAutoCalc.Rows[0][COLUMN.CONTROL_THRESHOLD].ToString();
                this.btxtControlLimit.Text = _dtAutoCalc.Rows[0][COLUMN.CONTROL_LIMIT].Equals(DBNull.Value) ? "3" : _dtAutoCalc.Rows[0][COLUMN.CONTROL_LIMIT].ToString();
                this.bchkThresholdOffYN.Checked = _dtAutoCalc.Rows[0][COLUMN.THRESHOLD_OFF_YN].Equals("Y");
                this.bchkAutoCalcShift.Checked = _dtAutoCalc.Rows[0][COLUMN.SHIFT_CALC_YN].Equals("Y");
                this.bCheckSkipComp.Checked = _dtAutoCalc.Rows[0][COLUMN.PRE_CL_COMPARISON_SKIP_YN].Equals("Y");

                this.btxtSpecLimit.Text = _dtAutoCalc.Rows[0]["SPEC_LIMIT"].Equals(DBNull.Value) ? "3" : _dtAutoCalc.Rows[0]["SPEC_LIMIT"].ToString();
                this.btxtSpecThreshold.Text = _dtAutoCalc.Rows[0]["SPEC_THRESHOLD"].Equals(DBNull.Value) ? "50" : _dtAutoCalc.Rows[0]["SPEC_THRESHOLD"].ToString();
                this.bchkSpecThresholdOffYN.Checked = _dtAutoCalc.Rows[0]["SPEC_THRESHOLD_OFF_YN"].Equals("Y");
                this.bCheckSpecCalYn.Checked = _dtAutoCalc.Rows[0]["SPEC_CL_YN"].Equals("Y");
                this.bchkSpecAutoCalcShift.Checked = _dtAutoCalc.Rows[0]["SPEC_SHIFT_CALC_YN"].Equals("Y");
                this.bCheckSpecSkipComp.Checked = _dtAutoCalc.Rows[0]["SPEC_PRE_CL_COMPARISON_SKIP_YN"].Equals("Y");
                this.btxtCalcCount.Text = _dtAutoCalc.Rows[0]["SPEC_CALC_CNT"].Equals(DBNull.Value) ? "0" : _dtAutoCalc.Rows[0]["SPEC_CALC_CNT"].ToString();



            }
        }

        private void ControlBindings()
        {
            //AUTOCALC_PERIOD
            this.btxtAutoCalcPeriod.DataBindings.Add("Text", _dtAutoCalc, COLUMN.AUTOCALC_PERIOD);

            //SPC-658 Initial Calc Count
            this.btxtAutoInitialCalcCount.DataBindings.Add("Text", _dtAutoCalc, COLUMN.INITIAL_CALC_COUNT, true, DataSourceUpdateMode.Never);

            //CALC_COUNT
            this.btxtAutoCalcCount.DataBindings.Add("Text", _dtAutoCalc, COLUMN.CALC_COUNT, true, DataSourceUpdateMode.Never);

            //MIN_SAMPLES
            this.btxtMinSamples.DataBindings.Add("Text", _dtAutoCalc, COLUMN.MIN_SAMPLES);

            //DEFAULT_PERIOD
            this.btxtDefaultPeriod.DataBindings.Add("Text", _dtAutoCalc, COLUMN.DEFAULT_PERIOD);

            //MAX_PERIOD
            this.btxtMaxPeriod.DataBindings.Add("Text", _dtAutoCalc, COLUMN.MAX_PERIOD);

            //RAW Sample Period
            this.btxtRawSamplePeriod.DataBindings.Add("Text", _dtAutoCalc, COLUMN.SAMPLE_RAW_PERIOD, true, DataSourceUpdateMode.Never);

            //RAW Sample count
            this.btxtRawSampleCount.DataBindings.Add("Text", _dtAutoCalc, COLUMN.SAMPLE_RAW_CNT, true, DataSourceUpdateMode.Never);

            //RAW Sample calc count
            this.btxtRawAutoCalcCount.DataBindings.Add("Text", _dtAutoCalc, COLUMN.SAMPLE_RAW_CALC_CNT, true, DataSourceUpdateMode.Never);

            //RAW Sample init count
            this.btxtRawInitCount.DataBindings.Add("Text", _dtAutoCalc, COLUMN.SAMPLE_RAW_INITIAL_CNT, true, DataSourceUpdateMode.Never);

            //Stat Sample Period
            this.btxtStatSamplePeriod.DataBindings.Add("Text", _dtAutoCalc, COLUMN.SAMPLE_STATS_PERIOD, true, DataSourceUpdateMode.Never);

            //Stat Sample count
            this.btxtStatSampleCount.DataBindings.Add("Text", _dtAutoCalc, COLUMN.SAMPLE_STATS_CNT, true, DataSourceUpdateMode.Never);

            //Stat Sample calc count
            this.btxtStatAutoCalcCount.DataBindings.Add("Text", _dtAutoCalc, COLUMN.SAMPLE_STATS_CALC_CNT, true, DataSourceUpdateMode.Never);

            //Stat Sample init count
            this.btxtStatInitCount.DataBindings.Add("Text", _dtAutoCalc, COLUMN.SAMPLE_STATS_INITIAL_CNT, true, DataSourceUpdateMode.Never);

            //CONTROL_LIMIT
            this.btxtControlLimit.DataBindings.Add("Text", _dtAutoCalc, COLUMN.CONTROL_LIMIT);

            //CONTROL_THRESHOLD
            this.btxtControlThreshold.DataBindings.Add("Text", _dtAutoCalc, COLUMN.CONTROL_THRESHOLD);

            //SPEC_LIMIT
            this.btxtSpecLimit.DataBindings.Add("Text", _dtAutoCalc, "SPEC_LIMIT");

            //SPEC_THRESHOLD
            this.btxtSpecThreshold.DataBindings.Add("Text", _dtAutoCalc, "SPEC_THRESHOLD");

            //SPEC_CALC_CNT
            this.btxtCalcCount.DataBindings.Add("Text", _dtAutoCalc, "SPEC_CALC_CNT");


            //WITHOUT_IQR_YN
            Binding bdIQRFilterYN = new Binding("Checked", _dtAutoCalc, COLUMN.WITHOUT_IQR_YN);
            bdIQRFilterYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdIQRFilterYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bchkAutoCalcIQR.DataBindings.Add(bdIQRFilterYN);

            //WITHOUT_OOS_YN
            Binding bdOOSFilterYN = new Binding("Checked", _dtAutoCalc, COLUMN.SAMPLE_WITHOUT_OOS_YN);
            bdOOSFilterYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdOOSFilterYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bchkOOSFilter.DataBindings.Add(bdOOSFilterYN);

            //SHIFT_CALC_YN
            Binding bdShiftCalcYN = new Binding("Checked", _dtAutoCalc, COLUMN.SHIFT_CALC_YN);
            bdShiftCalcYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdShiftCalcYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bchkAutoCalcShift.DataBindings.Add(bdShiftCalcYN);

            //THRESHOLD_OFF_YN
            Binding bdThresholdOffYN = new Binding("Checked", _dtAutoCalc, COLUMN.THRESHOLD_OFF_YN);
            bdThresholdOffYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdThresholdOffYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bchkThresholdOffYN.DataBindings.Add(bdThresholdOffYN);

            //PRE_CL_COMPARISON_SKIP_YN
            Binding bdPreCLComparisonSkipYN = new Binding("Checked", _dtAutoCalc, COLUMN.PRE_CL_COMPARISON_SKIP_YN);
            bdPreCLComparisonSkipYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdPreCLComparisonSkipYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bCheckSkipComp.DataBindings.Add(bdPreCLComparisonSkipYN);


            //AUTO_CAL_YN
            Binding bdAutoCalYN = new Binding("Checked", _dtAutoCalc, "AUTO_CAL_YN");
            bdAutoCalYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdAutoCalYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bCheckAutoCal.DataBindings.Add(bdAutoCalYN);

            //AUTO_APPLY_YN
            Binding bdAutoApplyYN = new Binding("Checked", _dtAutoCalc, "AUTO_APPLY_YN");
            bdAutoApplyYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdAutoApplyYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bCheckAutoApply.DataBindings.Add(bdAutoApplyYN);

            //SPEC_CL_YN
            Binding bdSpecSpecCalYn = new Binding("Checked", _dtAutoCalc, "SPEC_CL_YN");
            bdSpecSpecCalYn.Format += new ConvertEventHandler(StringYNToBoolean);
            bdSpecSpecCalYn.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bCheckSpecCalYn.DataBindings.Add(bdSpecSpecCalYn);

            //SPEC_SHIFT_CALC_YN
            Binding bdSpecShiftCalcYN = new Binding("Checked", _dtAutoCalc, "SPEC_SHIFT_CALC_YN");
            bdSpecShiftCalcYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdSpecShiftCalcYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bchkSpecAutoCalcShift.DataBindings.Add(bdSpecShiftCalcYN);

            //SPEC_THRESHOLD_OFF_YN
            Binding bdSpecThresholdOffYN = new Binding("Checked", _dtAutoCalc, "SPEC_THRESHOLD_OFF_YN");
            bdSpecThresholdOffYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdSpecThresholdOffYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bchkSpecThresholdOffYN.DataBindings.Add(bdSpecThresholdOffYN);

            //SPEC_PRE_CL_COMPARISON_SKIP_YN
            Binding bdSpecPreCLComparisonSkipYN = new Binding("Checked", _dtAutoCalc, "SPEC_PRE_CL_COMPARISON_SKIP_YN");
            bdSpecPreCLComparisonSkipYN.Format += new ConvertEventHandler(StringYNToBoolean);
            bdSpecPreCLComparisonSkipYN.Parse += new ConvertEventHandler(BooleanToStringYN);
            this.bCheckSpecSkipComp.DataBindings.Add(bdSpecPreCLComparisonSkipYN);
        }

        private void btxtControlLimit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((sender as BTextBox).Text.IndexOf(System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator) > -1)
            {
                if (!Char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
                {
                    e.Handled = true;
                }
            }
            else
            {
                if (!Char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back) &&
                    e.KeyChar.ToString() != System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator)
                {
                    e.Handled = true;
                }
            }
        }


        private object _editModeOriginValue;

        private void bsprAutoCalc_EditModeOn(object sender, EventArgs e)
        {
            try
            {
                BSpread target = sender as BSpread;
                _editModeOriginValue = target.ActiveSheet.ActiveCell.Value;
            }
            catch(Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private void bsprAutoCalc_EditModeOff(object sender, EventArgs e)
        {
            try
            {
                BSpread target = sender as BSpread;
                                
                if(target.ActiveSheet.ActiveColumnIndex != (int)AutoCalcColumnIndex.CALC_VALUE)
                {
                    return;
                }

                string currentValue = target.ActiveSheet.ActiveCell.Text.Trim();
                if (string.IsNullOrEmpty(currentValue))
                {
                    target.ActiveSheet.ActiveCell.Value = _editModeOriginValue;
                }
                else
                {
                    decimal value;

                    if (decimal.TryParse(currentValue, out value))
                    {
                        if (value < 0)
                        {
                            target.ActiveSheet.ActiveCell.Value = Math.Abs(value);
                        }
                        else
                        {
                            target.ActiveSheet.ActiveCell.Value = value;
                        }
                    }
                    else
                    {
                        target.ActiveSheet.ActiveCell.Value = _editModeOriginValue;
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private void bbtnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bbtnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.InputValidation(true))
                {
                    base.MsgShow("Save Data...");
                    bool result = true;
                    if("-1".Equals(_ComUtil.NVL(_sConfigRawID, "-1", true)))
                    {
                        result = SaveTemplateData();
                    }
                    else
                    {
                        result = SaveAutoCalcuSetting();
                    }

                    base.MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("Save Success！"));

                    Close();
                }
            }
            catch (Exception ex)
            {
                base.MsgClose();
                MSGHandler.DisplayMessage(MSGType.Information, ex.Message);
            }
            finally
            {
                base.MsgClose();
            }
        }

        private bool SaveTemplateData()
        {
            _dtAutoCalc.Rows[0]["LAST_UPDATE_BY"] = this._sessionData.UserId;
            _dtAutoCalc.Rows[0]["TEMPLATE_NAME"] = "DEFAULT";
            if (this.bComboSpecSided.SelectedItem.ToString() == AutoCalcSideOption.UPPER.ToString())
            {
                this._dtAutoCalc.Rows[0]["SPEC_CALC_SIDED"] = "U";
            }
            else if (this.bComboSpecSided.SelectedItem.ToString() == AutoCalcSideOption.LOWER.ToString())
            {
                this._dtAutoCalc.Rows[0]["SPEC_CALC_SIDED"] = "L";
            }
            else
            {
                this._dtAutoCalc.Rows[0]["SPEC_CALC_SIDED"] = "B";
            }

            _dtAutoCalc.AcceptChanges();
            LinkedList llst = new LinkedList();
            llst.Add("DATA", _dtAutoCalc);
            DataSet ds = _wsCustom.CreateOrUpdateSpcAutoCalculateTemplateConfig(llst.GetSerialData());
            if (DSUtil.GetResultSucceed(ds) == 0)
            {
                base.MsgClose();
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.GENERAL_SAVE_FAIL));
                return false;
            }

            return true;
        }

        private bool SaveAutoCalcuSetting()
        {

            ArrayList arrSaveData = new ArrayList();
            ArrayList arrSpecMainYN = new ArrayList();
            ArrayList arrSpecRawId = new ArrayList();
            arrSpecRawId.Add(this._sConfigRawID);
            arrSpecMainYN.Add(this._dtAutoCalc.Rows[0]["MAIN_YN"]);
            LinkedList llstConfig = new LinkedList();
            llstConfig.Add(COLUMN.RAWID, this._sConfigRawID);
            arrSaveData.Add(llstConfig);

            LinkedList calConfig = new LinkedList();
            LinkedList resultConfig = new LinkedList();
            resultConfig.Add("AUTO_APPLY_YN_1", _dtAutoCalc.Rows[0]["AUTO_APPLY_YN"]);
            resultConfig.Add("SPEC_LIMIT_1", _dtAutoCalc.Rows[0]["SPEC_LIMIT"]);
            resultConfig.Add("SPEC_LIMIT_OPTION_1", _dtAutoCalc.Rows[0]["SPEC_LIMIT_OPTION"]);
            resultConfig.Add("SPEC_THRESHOLD_1", _dtAutoCalc.Rows[0]["SPEC_THRESHOLD"]);
            resultConfig.Add("SPEC_THRESHOLD_OFF_YN_1", _dtAutoCalc.Rows[0]["SPEC_THRESHOLD_OFF_YN"]);
            resultConfig.Add("SPEC_SHIFT_CALC_YN_1", _dtAutoCalc.Rows[0]["SPEC_SHIFT_CALC_YN"]);
            resultConfig.Add("SPEC_PRE_CL_COMPARISON_SKIP_YN_1", _dtAutoCalc.Rows[0]["SPEC_PRE_CL_COMPARISON_SKIP_YN"]);
            resultConfig.Add("SPEC_CALC_SIDED_1", _dtAutoCalc.Rows[0]["SPEC_CALC_SIDED"]);
            resultConfig.Add("SPEC_CALC_CNT_1", _dtAutoCalc.Rows[0]["SPEC_CALC_CNT"]);
            resultConfig.Add("SPEC_CL_YN_1", _dtAutoCalc.Rows[0]["SPEC_CL_YN"]);
            resultConfig.Add("AUTO_APPLY_YN_2", _dtAutoCalc.Rows[0]["AUTO_APPLY_YN"]);
            resultConfig.Add("SPEC_LIMIT_2", _dtAutoCalc.Rows[0]["SPEC_LIMIT"]);
            resultConfig.Add("SPEC_LIMIT_OPTION_2", _dtAutoCalc.Rows[0]["SPEC_LIMIT_OPTION"]);
            resultConfig.Add("SPEC_THRESHOLD_2", _dtAutoCalc.Rows[0]["SPEC_THRESHOLD"]);
            resultConfig.Add("SPEC_THRESHOLD_OFF_YN_2", _dtAutoCalc.Rows[0]["SPEC_THRESHOLD_OFF_YN"]);
            resultConfig.Add("SPEC_SHIFT_CALC_YN_2", _dtAutoCalc.Rows[0]["SPEC_SHIFT_CALC_YN"]);
            resultConfig.Add("SPEC_PRE_CL_COMPARISON_SKIP_YN_2", _dtAutoCalc.Rows[0]["SPEC_PRE_CL_COMPARISON_SKIP_YN"]);
            resultConfig.Add("SPEC_CALC_SIDED_2", _dtAutoCalc.Rows[0]["SPEC_CALC_SIDED"]);
            resultConfig.Add("SPEC_CALC_CNT_2", _dtAutoCalc.Rows[0]["SPEC_CALC_CNT"]);
            resultConfig.Add("SPEC_CL_YN_2", _dtAutoCalc.Rows[0]["SPEC_CL_YN"]);

            calConfig.Add("AUTOCALC_PERIOD_1", _dtAutoCalc.Rows[0]["AUTOCALC_PERIOD"]);
            calConfig.Add("MIN_SAMPLES_1", _dtAutoCalc.Rows[0]["MIN_SAMPLES"]);
            calConfig.Add("DEFAULT_PERIOD_1", _dtAutoCalc.Rows[0]["DEFAULT_PERIOD"]);
            calConfig.Add("MAX_PERIOD_1", _dtAutoCalc.Rows[0]["MAX_PERIOD"]);
            calConfig.Add("CONTROL_LIMIT_1", _dtAutoCalc.Rows[0]["CONTROL_LIMIT"]);
            calConfig.Add("CONTROL_THRESHOLD_1", _dtAutoCalc.Rows[0]["CONTROL_THRESHOLD"]);
            calConfig.Add("CALC_COUNT_1", _dtAutoCalc.Rows[0]["CALC_COUNT"]);
            calConfig.Add("STD_YN_1", _dtAutoCalc.Rows[0]["STD_YN"]);
            calConfig.Add("RAW_CL_YN_1", _dtAutoCalc.Rows[0]["RAW_CL_YN"]);
            calConfig.Add("MEAN_CL_YN_1", _dtAutoCalc.Rows[0]["MEAN_CL_YN"]);
            calConfig.Add("STD_CL_YN_1", _dtAutoCalc.Rows[0]["STD_CL_YN"]);
            calConfig.Add("RANGE_CL_YN_1", _dtAutoCalc.Rows[0]["RANGE_CL_YN"]);
            calConfig.Add("EWMA_M_CL_YN_1", _dtAutoCalc.Rows[0]["EWMA_M_CL_YN"]);
            calConfig.Add("EWMA_R_CL_YN_1", _dtAutoCalc.Rows[0]["EWMA_R_CL_YN"]);
            calConfig.Add("EWMA_S_CL_YN_1", _dtAutoCalc.Rows[0]["EWMA_S_CL_YN"]);
            calConfig.Add("MA_CL_YN_1", _dtAutoCalc.Rows[0]["MA_CL_YN"]);
            calConfig.Add("MR_CL_YN_1", _dtAutoCalc.Rows[0]["MR_CL_YN"]);
            calConfig.Add("MS_CL_YN_1", _dtAutoCalc.Rows[0]["MS_CL_YN"]);
            calConfig.Add("ZONE_YN_1", _dtAutoCalc.Rows[0]["ZONE_YN"]);
            calConfig.Add("SHIFT_CALC_YN_1", _dtAutoCalc.Rows[0]["SHIFT_CALC_YN"]);
            calConfig.Add("WITHOUT_IQR_YN_1", _dtAutoCalc.Rows[0]["WITHOUT_IQR_YN"]);
            calConfig.Add("VERSION_1", _dtAutoCalc.Rows[0]["VERSION"]);
            calConfig.Add("THRESHOLD_OFF_YN_1", _dtAutoCalc.Rows[0]["THRESHOLD_OFF_YN"]);
            calConfig.Add("INITIAL_CALC_COUNT_1", _dtAutoCalc.Rows[0]["INITIAL_CALC_COUNT"]);
            calConfig.Add("RAW_CALC_CNT_1", _dtAutoCalc.Rows[0]["RAW_CALC_CNT"]);
            calConfig.Add("MEAN_CALC_CNT_1", _dtAutoCalc.Rows[0]["MEAN_CALC_CNT"]);
            calConfig.Add("STD_CALC_CNT_1", _dtAutoCalc.Rows[0]["STD_CALC_CNT"]);
            calConfig.Add("RANGE_CALC_CNT_1", _dtAutoCalc.Rows[0]["RANGE_CALC_CNT"]);
            calConfig.Add("EWMA_M_CALC_CNT_1", _dtAutoCalc.Rows[0]["EWMA_M_CALC_CNT"]);
            calConfig.Add("EWMA_R_CALC_CNT_1", _dtAutoCalc.Rows[0]["EWMA_R_CALC_CNT"]);
            calConfig.Add("EWMA_S_CALC_CNT_1", _dtAutoCalc.Rows[0]["EWMA_S_CALC_CNT"]);
            calConfig.Add("MA_CALC_CNT_1", _dtAutoCalc.Rows[0]["MA_CALC_CNT"]);
            calConfig.Add("MR_CALC_CNT_1", _dtAutoCalc.Rows[0]["MR_CALC_CNT"]);
            calConfig.Add("MS_CALC_CNT_1", _dtAutoCalc.Rows[0]["MS_CALC_CNT"]);
            calConfig.Add("USE_GLOBAL_YN_1", _dtAutoCalc.Rows[0]["USE_GLOBAL_YN"]);
            calConfig.Add("CONTROL_LIMIT_OPTION_1", _dtAutoCalc.Rows[0]["CONTROL_LIMIT_OPTION"]);
            calConfig.Add("RAW_CALC_VALUE_1", _dtAutoCalc.Rows[0]["RAW_CALC_VALUE"]);
            calConfig.Add("MEAN_CALC_VALUE_1", _dtAutoCalc.Rows[0]["MEAN_CALC_VALUE"]);
            calConfig.Add("STD_CALC_VALUE_1", _dtAutoCalc.Rows[0]["STD_CALC_VALUE"]);
            calConfig.Add("RANGE_CALC_VALUE_1", _dtAutoCalc.Rows[0]["RANGE_CALC_VALUE"]);
            calConfig.Add("EWMA_M_CALC_VALUE_1", _dtAutoCalc.Rows[0]["EWMA_M_CALC_VALUE"]);
            calConfig.Add("EWMA_R_CALC_VALUE_1", _dtAutoCalc.Rows[0]["EWMA_R_CALC_VALUE"]);
            calConfig.Add("EWMA_S_CALC_VALUE_1", _dtAutoCalc.Rows[0]["EWMA_S_CALC_VALUE"]);
            calConfig.Add("MA_CALC_VALUE_1", _dtAutoCalc.Rows[0]["MA_CALC_VALUE"]);
            calConfig.Add("MR_CALC_VALUE_1", _dtAutoCalc.Rows[0]["MR_CALC_VALUE"]);
            calConfig.Add("MS_CALC_VALUE_1", _dtAutoCalc.Rows[0]["MS_CALC_VALUE"]);
            calConfig.Add("RAW_CALC_OPTION_1", _dtAutoCalc.Rows[0]["RAW_CALC_OPTION"]);
            calConfig.Add("MEAN_CALC_OPTION_1", _dtAutoCalc.Rows[0]["MEAN_CALC_OPTION"]);
            calConfig.Add("STD_CALC_OPTION_1", _dtAutoCalc.Rows[0]["STD_CALC_OPTION"]);
            calConfig.Add("RANGE_CALC_OPTION_1", _dtAutoCalc.Rows[0]["RANGE_CALC_OPTION"]);
            calConfig.Add("EWMA_M_CALC_OPTION_1", _dtAutoCalc.Rows[0]["EWMA_M_CALC_OPTION"]);
            calConfig.Add("EWMA_R_CALC_OPTION_1", _dtAutoCalc.Rows[0]["EWMA_R_CALC_OPTION"]);
            calConfig.Add("EWMA_S_CALC_OPTION_1", _dtAutoCalc.Rows[0]["EWMA_S_CALC_OPTION"]);
            calConfig.Add("MA_CALC_OPTION_1", _dtAutoCalc.Rows[0]["MA_CALC_OPTION"]);
            calConfig.Add("MR_CALC_OPTION_1", _dtAutoCalc.Rows[0]["MR_CALC_OPTION"]);
            calConfig.Add("MS_CALC_OPTION_1", _dtAutoCalc.Rows[0]["MS_CALC_OPTION"]);
            calConfig.Add("RAW_CALC_SIDED_1", _dtAutoCalc.Rows[0]["RAW_CALC_SIDED"]);
            calConfig.Add("MEAN_CALC_SIDED_1", _dtAutoCalc.Rows[0]["MEAN_CALC_SIDED"]);
            calConfig.Add("STD_CALC_SIDED_1", _dtAutoCalc.Rows[0]["STD_CALC_SIDED"]);
            calConfig.Add("RANGE_CALC_SIDED_1", _dtAutoCalc.Rows[0]["RANGE_CALC_SIDED"]);
            calConfig.Add("EWMA_M_CALC_SIDED_1", _dtAutoCalc.Rows[0]["EWMA_M_CALC_SIDED"]);
            calConfig.Add("EWMA_R_CALC_SIDED_1", _dtAutoCalc.Rows[0]["EWMA_R_CALC_SIDED"]);
            calConfig.Add("EWMA_S_CALC_SIDED_1", _dtAutoCalc.Rows[0]["EWMA_S_CALC_SIDED"]);
            calConfig.Add("MA_CALC_SIDED_1", _dtAutoCalc.Rows[0]["MA_CALC_SIDED"]);
            calConfig.Add("MR_CALC_SIDED_1", _dtAutoCalc.Rows[0]["MR_CALC_SIDED"]);
            calConfig.Add("MS_CALC_SIDED_1", _dtAutoCalc.Rows[0]["MS_CALC_SIDED"]);
            calConfig.Add("AUTO_CALC_TYPE_1", _dtAutoCalc.Rows[0]["AUTO_CALC_TYPE"]);
            calConfig.Add("SAMPLE_RAW_PERIOD_1", _dtAutoCalc.Rows[0]["SAMPLE_RAW_PERIOD"]);
            calConfig.Add("SAMPLE_RAW_CNT_1", _dtAutoCalc.Rows[0]["SAMPLE_RAW_CNT"]);
            calConfig.Add("SAMPLE_RAW_CALC_CNT_1", _dtAutoCalc.Rows[0]["SAMPLE_RAW_CALC_CNT"]);
            calConfig.Add("SAMPLE_RAW_INITIAL_CNT_1", _dtAutoCalc.Rows[0]["SAMPLE_RAW_INITIAL_CNT"]);
            calConfig.Add("SAMPLE_STATS_PERIOD_1", _dtAutoCalc.Rows[0]["SAMPLE_STATS_PERIOD"]);
            calConfig.Add("SAMPLE_STATS_CNT_1", _dtAutoCalc.Rows[0]["SAMPLE_STATS_CNT"]);
            calConfig.Add("SAMPLE_STATS_CALC_CNT_1", _dtAutoCalc.Rows[0]["SAMPLE_STATS_CALC_CNT"]);
            calConfig.Add("SAMPLE_STATS_INITIAL_CNT_1", _dtAutoCalc.Rows[0]["SAMPLE_STATS_INITIAL_CNT"]);
            calConfig.Add("SAMPLE_WITHOUT_OOS_YN_1", _dtAutoCalc.Rows[0]["SAMPLE_WITHOUT_OOS_YN"]);
            calConfig.Add("PRE_CL_COMPARISON_SKIP_YN_1", _dtAutoCalc.Rows[0]["PRE_CL_COMPARISON_SKIP_YN"]);

            calConfig.Add("AUTOCALC_PERIOD_2", _dtAutoCalc.Rows[0]["AUTOCALC_PERIOD"]);
            calConfig.Add("MIN_SAMPLES_2", _dtAutoCalc.Rows[0]["MIN_SAMPLES"]);
            calConfig.Add("DEFAULT_PERIOD_2", _dtAutoCalc.Rows[0]["DEFAULT_PERIOD"]);
            calConfig.Add("MAX_PERIOD_2", _dtAutoCalc.Rows[0]["MAX_PERIOD"]);
            calConfig.Add("CONTROL_LIMIT_2", _dtAutoCalc.Rows[0]["CONTROL_LIMIT"]);
            calConfig.Add("CONTROL_THRESHOLD_2", _dtAutoCalc.Rows[0]["CONTROL_THRESHOLD"]);
            calConfig.Add("CALC_COUNT_2", _dtAutoCalc.Rows[0]["CALC_COUNT"]);
            calConfig.Add("STD_YN_2", _dtAutoCalc.Rows[0]["STD_YN"]);
            calConfig.Add("RAW_CL_YN_2", _dtAutoCalc.Rows[0]["RAW_CL_YN"]);
            calConfig.Add("MEAN_CL_YN_2", _dtAutoCalc.Rows[0]["MEAN_CL_YN"]);
            calConfig.Add("STD_CL_YN_2", _dtAutoCalc.Rows[0]["STD_CL_YN"]);
            calConfig.Add("RANGE_CL_YN_2", _dtAutoCalc.Rows[0]["RANGE_CL_YN"]);
            calConfig.Add("EWMA_M_CL_YN_2", _dtAutoCalc.Rows[0]["EWMA_M_CL_YN"]);
            calConfig.Add("EWMA_R_CL_YN_2", _dtAutoCalc.Rows[0]["EWMA_R_CL_YN"]);
            calConfig.Add("EWMA_S_CL_YN_2", _dtAutoCalc.Rows[0]["EWMA_S_CL_YN"]);
            calConfig.Add("MA_CL_YN_2", _dtAutoCalc.Rows[0]["MA_CL_YN"]);
            calConfig.Add("MR_CL_YN_2", _dtAutoCalc.Rows[0]["MR_CL_YN"]);
            calConfig.Add("MS_CL_YN_2", _dtAutoCalc.Rows[0]["MS_CL_YN"]);
            calConfig.Add("ZONE_YN_2", _dtAutoCalc.Rows[0]["ZONE_YN"]);
            calConfig.Add("SHIFT_CALC_YN_2", _dtAutoCalc.Rows[0]["SHIFT_CALC_YN"]);
            calConfig.Add("WITHOUT_IQR_YN_2", _dtAutoCalc.Rows[0]["WITHOUT_IQR_YN"]);
            calConfig.Add("VERSION_2", _dtAutoCalc.Rows[0]["VERSION"]);
            calConfig.Add("THRESHOLD_OFF_YN_2", _dtAutoCalc.Rows[0]["THRESHOLD_OFF_YN"]);
            calConfig.Add("INITIAL_CALC_COUNT_2", _dtAutoCalc.Rows[0]["INITIAL_CALC_COUNT"]);
            calConfig.Add("RAW_CALC_CNT_2", _dtAutoCalc.Rows[0]["RAW_CALC_CNT"]);
            calConfig.Add("MEAN_CALC_CNT_2", _dtAutoCalc.Rows[0]["MEAN_CALC_CNT"]);
            calConfig.Add("STD_CALC_CNT_2", _dtAutoCalc.Rows[0]["STD_CALC_CNT"]);
            calConfig.Add("RANGE_CALC_CNT_2", _dtAutoCalc.Rows[0]["RANGE_CALC_CNT"]);
            calConfig.Add("EWMA_M_CALC_CNT_2", _dtAutoCalc.Rows[0]["EWMA_M_CALC_CNT"]);
            calConfig.Add("EWMA_R_CALC_CNT_2", _dtAutoCalc.Rows[0]["EWMA_R_CALC_CNT"]);
            calConfig.Add("EWMA_S_CALC_CNT_2", _dtAutoCalc.Rows[0]["EWMA_S_CALC_CNT"]);
            calConfig.Add("MA_CALC_CNT_2", _dtAutoCalc.Rows[0]["MA_CALC_CNT"]);
            calConfig.Add("MR_CALC_CNT_2", _dtAutoCalc.Rows[0]["MR_CALC_CNT"]);
            calConfig.Add("MS_CALC_CNT_2", _dtAutoCalc.Rows[0]["MS_CALC_CNT"]);
            calConfig.Add("USE_GLOBAL_YN_2", _dtAutoCalc.Rows[0]["USE_GLOBAL_YN"]);
            calConfig.Add("CONTROL_LIMIT_OPTION_2", _dtAutoCalc.Rows[0]["CONTROL_LIMIT_OPTION"]);
            calConfig.Add("RAW_CALC_VALUE_2", _dtAutoCalc.Rows[0]["RAW_CALC_VALUE"]);
            calConfig.Add("MEAN_CALC_VALUE_2", _dtAutoCalc.Rows[0]["MEAN_CALC_VALUE"]);
            calConfig.Add("STD_CALC_VALUE_2", _dtAutoCalc.Rows[0]["STD_CALC_VALUE"]);
            calConfig.Add("RANGE_CALC_VALUE_2", _dtAutoCalc.Rows[0]["RANGE_CALC_VALUE"]);
            calConfig.Add("EWMA_M_CALC_VALUE_2", _dtAutoCalc.Rows[0]["EWMA_M_CALC_VALUE"]);
            calConfig.Add("EWMA_R_CALC_VALUE_2", _dtAutoCalc.Rows[0]["EWMA_R_CALC_VALUE"]);
            calConfig.Add("EWMA_S_CALC_VALUE_2", _dtAutoCalc.Rows[0]["EWMA_S_CALC_VALUE"]);
            calConfig.Add("MA_CALC_VALUE_2", _dtAutoCalc.Rows[0]["MA_CALC_VALUE"]);
            calConfig.Add("MR_CALC_VALUE_2", _dtAutoCalc.Rows[0]["MR_CALC_VALUE"]);
            calConfig.Add("MS_CALC_VALUE_2", _dtAutoCalc.Rows[0]["MS_CALC_VALUE"]);
            calConfig.Add("RAW_CALC_OPTION_2", _dtAutoCalc.Rows[0]["RAW_CALC_OPTION"]);
            calConfig.Add("MEAN_CALC_OPTION_2", _dtAutoCalc.Rows[0]["MEAN_CALC_OPTION"]);
            calConfig.Add("STD_CALC_OPTION_2", _dtAutoCalc.Rows[0]["STD_CALC_OPTION"]);
            calConfig.Add("RANGE_CALC_OPTION_2", _dtAutoCalc.Rows[0]["RANGE_CALC_OPTION"]);
            calConfig.Add("EWMA_M_CALC_OPTION_2", _dtAutoCalc.Rows[0]["EWMA_M_CALC_OPTION"]);
            calConfig.Add("EWMA_R_CALC_OPTION_2", _dtAutoCalc.Rows[0]["EWMA_R_CALC_OPTION"]);
            calConfig.Add("EWMA_S_CALC_OPTION_2", _dtAutoCalc.Rows[0]["EWMA_S_CALC_OPTION"]);
            calConfig.Add("MA_CALC_OPTION_2", _dtAutoCalc.Rows[0]["MA_CALC_OPTION"]);
            calConfig.Add("MR_CALC_OPTION_2", _dtAutoCalc.Rows[0]["MR_CALC_OPTION"]);
            calConfig.Add("MS_CALC_OPTION_2", _dtAutoCalc.Rows[0]["MS_CALC_OPTION"]);
            calConfig.Add("RAW_CALC_SIDED_2", _dtAutoCalc.Rows[0]["RAW_CALC_SIDED"]);
            calConfig.Add("MEAN_CALC_SIDED_2", _dtAutoCalc.Rows[0]["MEAN_CALC_SIDED"]);
            calConfig.Add("STD_CALC_SIDED_2", _dtAutoCalc.Rows[0]["STD_CALC_SIDED"]);
            calConfig.Add("RANGE_CALC_SIDED_2", _dtAutoCalc.Rows[0]["RANGE_CALC_SIDED"]);
            calConfig.Add("EWMA_M_CALC_SIDED_2", _dtAutoCalc.Rows[0]["EWMA_M_CALC_SIDED"]);
            calConfig.Add("EWMA_R_CALC_SIDED_2", _dtAutoCalc.Rows[0]["EWMA_R_CALC_SIDED"]);
            calConfig.Add("EWMA_S_CALC_SIDED_2", _dtAutoCalc.Rows[0]["EWMA_S_CALC_SIDED"]);
            calConfig.Add("MA_CALC_SIDED_2", _dtAutoCalc.Rows[0]["MA_CALC_SIDED"]);
            calConfig.Add("MR_CALC_SIDED_2", _dtAutoCalc.Rows[0]["MR_CALC_SIDED"]);
            calConfig.Add("MS_CALC_SIDED_2", _dtAutoCalc.Rows[0]["MS_CALC_SIDED"]);
            calConfig.Add("AUTO_CALC_TYPE_2", _dtAutoCalc.Rows[0]["AUTO_CALC_TYPE"]);
            calConfig.Add("SAMPLE_RAW_PERIOD_2", _dtAutoCalc.Rows[0]["SAMPLE_RAW_PERIOD"]);
            calConfig.Add("SAMPLE_RAW_CNT_2", _dtAutoCalc.Rows[0]["SAMPLE_RAW_CNT"]);
            calConfig.Add("SAMPLE_RAW_CALC_CNT_2", _dtAutoCalc.Rows[0]["SAMPLE_RAW_CALC_CNT"]);
            calConfig.Add("SAMPLE_RAW_INITIAL_CNT_2", _dtAutoCalc.Rows[0]["SAMPLE_RAW_INITIAL_CNT"]);
            calConfig.Add("SAMPLE_STATS_PERIOD_2", _dtAutoCalc.Rows[0]["SAMPLE_STATS_PERIOD"]);
            calConfig.Add("SAMPLE_STATS_CNT_2", _dtAutoCalc.Rows[0]["SAMPLE_STATS_CNT"]);
            calConfig.Add("SAMPLE_STATS_CALC_CNT_2", _dtAutoCalc.Rows[0]["SAMPLE_STATS_CALC_CNT"]);
            calConfig.Add("SAMPLE_STATS_INITIAL_CNT_2", _dtAutoCalc.Rows[0]["SAMPLE_STATS_INITIAL_CNT"]);
            calConfig.Add("SAMPLE_WITHOUT_OOS_YN_2", _dtAutoCalc.Rows[0]["SAMPLE_WITHOUT_OOS_YN"]);
            calConfig.Add("PRE_CL_COMPARISON_SKIP_YN_2", _dtAutoCalc.Rows[0]["PRE_CL_COMPARISON_SKIP_YN"]);

            LinkedList llstData = new LinkedList();
            llstData.Add(TABLE.DATA_SAVE_UPDATE, arrSaveData);
            llstData.Add(COLUMN.CHANGED_ITEMS, "Config,Limit");
            llstData.Add("AUTOCALC_YN", _dtAutoCalc.Rows[0]["AUTO_CAL_YN"]);
            llstData.Add("IS_AUTO_CAL_CONFIG", Definition.VARIABLE_Y);
            llstData.Add("AUTOCALC_RESULT_CONFIG", resultConfig);
            llstData.Add("AUTO_CAL_CONFIG", calConfig);
            llstData.Add(Definition.CONDITION_KEY_USER_ID, this._sessionData.UserId);
            bool bResult = _wsCustom.SaveSPCModelConfigData(llstData.GetSerialData());

            if (bResult)
            {
                LinkedList lnkLstRefresh = new LinkedList();
                lnkLstRefresh.Add(Definition.CONDITION_KEY_USER_ID, this._sessionData.UserId);
                lnkLstRefresh.Add(Definition.CONDITION_KEY_FUNCTION, "update");
                lnkLstRefresh.Add(COLUMN.CHANGED_ITEMS, "Config,Limit");
                lnkLstRefresh.Add(Definition.DynamicCondition_Condition_key.RAWID, arrSpecRawId);
                lnkLstRefresh.Add(Definition.DynamicCondition_Condition_key.MAIN_YN, arrSpecMainYN);
                bResult = this._wsCustom.RefreshSPCModelSpecData(lnkLstRefresh.GetSerialData());
            }

            if (!bResult)
            {
                base.MsgClose();
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage(Definition.MSG_KEY_FAIL_SAVE_CHANGE_DATA));
                return false;
            }

            REFRESH_YN = true;
            return true;
        }
    }

}
