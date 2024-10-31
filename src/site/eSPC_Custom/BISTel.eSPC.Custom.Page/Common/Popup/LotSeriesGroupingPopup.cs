using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using BISTel.eFDC.Common;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.eFDC.Page.Common.Popup;

namespace BISTel.eSPC.Custom.Page.Common.Popup
{
    public partial class LotSeriesGroupingPopup : BasePopupFrm
    {
        #region : Field

        private SortedList _slColumnIndex;
        private Initialization _Initialization;
        private MultiLanguageHandler _mlthandler;

        private int _iSeriesNameColIndex = 0;
        private int _iEQPIDColIndex = 0;
        private int _iEQPAliasColIndex = 0;
        private int _iModuleIDColIndex = 0;
        private int _iModuleAliasColIndex = 0;
        private int _iRecipeIDColIndex = 0;
        private int _iLotIDColIndex = 0;
        private int _iSlotIDColIndex = 0;
        private int _iSubStrateIDColIndex = 0;
        private int _iStepIDColIndex = 0;
        private int _iSeriesGroupColIndex = 0;
        private int _iColorColIndex = 0;
        private int _iSymbolColIndex = 0;
        private int _iParamColIndex = 0;
        private int _iParamAliasColIndex = 0;

        private int _iYAxisColIndex = 0;

        private bool _isV2 = false;

        //int _iSelectColIndex = 0;
        //int _iSeriesNameColIndex = 0;
        //int _iStepIDColIndex = 0;

        private DataTable dt_BsprDataTable;

        private BSpreadUtility bUtil = new BSpreadUtility();
        private string[] saColor = null;
        private string[] saSymbol = null;
        private string[] saYAxis = null;
        private ImageList colorImageList = null;

        private readonly List<Color> _chartColorList;
        private readonly bool _isRealTimeChart;
        public DataTable DataTableForDraw;

        #endregion : Field

        #region : Constructor

        public LotSeriesGroupingPopup(DataTable table, List<Color> colorList, bool isRealTime, bool isV2)
        {
            InitializeComponent();
            this.dt_BsprDataTable = table;
            _chartColorList = colorList;
            _isRealTimeChart = isRealTime;
            _isV2 = isV2;

            Init();
        }

        #endregion : Constructor

        #region : Initialize

        private void Init()
        {
            this._Initialization = new Initialization();
            this._mlthandler = MultiLanguageHandler.getInstance();
            this._Initialization.InitializePath();

            this.InitializeBSpread();
            this.InitializeVariable();
            this.InitializeDatabing();
            this.InitializeLayout();
        }

        private void InitializeBSpread()
        {
            this._slColumnIndex = this._Initialization.InitializeColumnHeader(ref bspr_SeriesGrouping, Definition.PAGE_KEY_SERIESGROUPING_POPUP, true, "");
            this.bspr_SeriesGrouping.UseHeadColor = true;

            string sSeriesNameColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_SERIES_NAME);
            this._iSeriesNameColIndex = (int)this._slColumnIndex[sSeriesNameColName];

            string sEQPIDColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_EQP_ID);
            this._iEQPIDColIndex = (int)this._slColumnIndex[sEQPIDColName];

            string sEQPAliasColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_EQP_ALIAS);
            this._iEQPAliasColIndex = (int)this._slColumnIndex[sEQPAliasColName];

            string sModuleIDColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_MODULE_ID);
            this._iModuleIDColIndex = (int)this._slColumnIndex[sModuleIDColName];

            string sModuleAliasColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_MODULE_ALIAS);
            this._iModuleAliasColIndex = (int)this._slColumnIndex[sModuleAliasColName];

            string sRecipeIDColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_RECIPE_ID);
            this._iRecipeIDColIndex = (int)this._slColumnIndex[sRecipeIDColName];

            string sLotIDColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_LOT_ID);
            this._iLotIDColIndex = (int)this._slColumnIndex[sLotIDColName];

            string sSlotIDColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_SLOT_ID);
            this._iSlotIDColIndex = (int)this._slColumnIndex[sSlotIDColName];

            string sSubStrateIDColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_SUBSTRATE_ID);
            this._iSubStrateIDColIndex = (int)this._slColumnIndex[sSubStrateIDColName];

            string sParamColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_PARAM_ALIAS);
            this._iParamColIndex = (int)this._slColumnIndex[sParamColName];

            string sStepIDColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_STEP_ID);
            this._iStepIDColIndex = (int)this._slColumnIndex[sStepIDColName];

            string sSeriesGroupColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_SERIES_GROUP);
            this._iSeriesGroupColIndex = (int)this._slColumnIndex[sSeriesGroupColName];

            string sColorColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_COLOR);
            this._iColorColIndex = (int)this._slColumnIndex[sColorColName];

            string sSymbolColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_SYMBOL);
            this._iSymbolColIndex = (int)this._slColumnIndex[sSymbolColName];

            string sYAxisColName = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_YAXIS);
            this._iYAxisColIndex = (int)this._slColumnIndex[sYAxisColName];

            //Configurable Table Added Column
            foreach (DataColumn dataCol in this.dt_BsprDataTable.Columns)
            {
                if (dataCol.ColumnName.StartsWith("+"))
                {
                    bspr_SeriesGrouping.AddHead(bspr_SeriesGrouping.columnInformation.ColumnDatas.Count, dataCol.ColumnName, dataCol.ColumnName, 100, 256, "", "", "", BISTel.PeakPerformance.Client.BISTelControl.ColumnAttribute.Optional, BISTel.PeakPerformance.Client.BISTelControl.ColumnType.Null, "", "", "", false, true);
                }
            }

            bspr_SeriesGrouping.AddHeadComplete();
            //--
        }

        public void InitializeVariable()
        {
            //CHART COLOR
            saColor = new string[_chartColorList.Count];
            colorImageList = new ImageList();

            for (int i = 0; i < _chartColorList.Count; i++)
            {
                saColor.SetValue(_chartColorList[i].ToString(), i);

                Bitmap colorImage = new Bitmap(25, 25);
                Graphics graphics = Graphics.FromImage(colorImage);
                graphics.FillRectangle(new SolidBrush(_chartColorList[i]), new Rectangle(0, 0, 25, 25));
                colorImageList.Images.Add(colorImage);
            }
            if (!_isV2)// teechart
            {
                //CHART SYMBOL
                saSymbol = new string[]{
                "Rectangle",
                "Circle",
                "Triangle",
                "DownTriangle",
                "Cross",
                "DiagCross",
                "Star",
                "Diamond",
                "SmallDot",
                "Nothing",
                "LeftTriangle",
                "RightTriangle",
                "Sphere",
                "PolishedSphere",
                "Hexagon"};
            }
            else//lightning chart
            {                
                saSymbol= Enum.GetNames(typeof(Arction.WinForms.Charting.Shape));
            }

            //CHART AXIS
            saYAxis = new string[] { Steema.TeeChart.Styles.VerticalAxis.Left.ToString(), Steema.TeeChart.Styles.VerticalAxis.Right.ToString() };

            // ## GROUP NAME, COLOR, SYMBOL의 CONTEXT Menu 구성

            ContextMenu menu = new ContextMenu();

            if (this.bspr_SeriesGrouping.ContextMenu != null)
                menu = this.bspr_SeriesGrouping.ContextMenu;

            //SERIES GROUP NAME
            MenuItem GroupNameMenu = new MenuItem("GROUP NAME");
            GroupNameMenu.Click += new EventHandler(ContextMenu_Click);
            menu.MenuItems.Add(GroupNameMenu);

            //COLOR
            MenuItem ColorMenu = new MenuItem("COLOR");

            MenuItem[] ColorMenuItem = new MenuItem[_chartColorList.Count];

            for (int i = 0; i < _chartColorList.Count; i++)
            {
                ColorMenuItem[i] = new MenuItem(_chartColorList[i].ToString());
                ColorMenuItem[i].Click += new EventHandler(ContextMenu_Click);
            }

            ColorMenu.MenuItems.AddRange(ColorMenuItem);

            menu.MenuItems.Add(ColorMenu);

            //SYMBOL
            MenuItem SymbolMenu = new MenuItem("SYMBOL");

            MenuItem[] SymbolMenuItem = new MenuItem[saSymbol.Length];

            for (int i = 0; i < saSymbol.Length; i++)
            {
                SymbolMenuItem[i] = new MenuItem(saSymbol[i]);
                SymbolMenuItem[i].Click += new EventHandler(ContextMenu_Click);
            }

            SymbolMenu.MenuItems.AddRange(SymbolMenuItem);

            menu.MenuItems.Add(SymbolMenu);

            //Y Axis
            MenuItem YAxisMenu = new MenuItem("Y_AXIS");

            MenuItem[] YAxisMenuItem = new MenuItem[saYAxis.Length];

            for (int i = 0; i < saYAxis.Length; i++)
            {
                YAxisMenuItem[i] = new MenuItem(saYAxis[i]);
                YAxisMenuItem[i].Click += new EventHandler(ContextMenu_Click);
            }

            YAxisMenu.MenuItems.AddRange(YAxisMenuItem);

            menu.MenuItems.Add(YAxisMenu);
            //--

            this.bspr_SeriesGrouping.ContextMenu = menu;
        }

        private void InitializeDatabing()
        {
            this.bspr_SeriesGrouping.DataSet = this.dt_BsprDataTable;

            for (int i = 0; i < dt_BsprDataTable.Rows.Count; i++)
            {
                bUtil.SetComboBoxCellTypeWithImage(this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iColorColIndex], saColor, colorImageList, false);
                this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iColorColIndex].Value = this.dt_BsprDataTable.Rows[i][Definition.COL_HEADER_KEY_COLOR].ToString();

                bUtil.SetComboBoxCellType(this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iSymbolColIndex], saSymbol, false);
                this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iSymbolColIndex].Value = this.dt_BsprDataTable.Rows[i][Definition.COL_HEADER_KEY_SYMBOL].ToString();

                bUtil.SetComboBoxCellType(this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iYAxisColIndex], saYAxis, false);
                this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iYAxisColIndex].Value = this.dt_BsprDataTable.Rows[i][Definition.COL_HEADER_KEY_YAXIS].ToString();
            }
        }

        private void InitializeLayout()
        {
            //Column Size 조절
            //for (int r = 0; r < this.bspr_SeriesGrouping.ActiveSheet.Columns.Count; r++)
            //{
            //    this.bspr_SeriesGrouping.ActiveSheet.Columns[r].Width = this.bspr_SeriesGrouping.ActiveSheet.Columns[r].GetPreferredWidth();
            //}
            //--

            //RealTime Chart는 Param 기준으로 Series가 생성되므로 Context Column은 숨긴다
            //if (this.ParentUnitedChart.IS_REALTIME_CHART)
            if (_isRealTimeChart)
            {
                for (int i = 0; i < this.bspr_SeriesGrouping.ActiveSheet.ColumnCount; i++)
                {
                    this.bspr_SeriesGrouping.ActiveSheet.Columns[i].Visible = false;
                }

                this.bspr_SeriesGrouping.ActiveSheet.Columns[_iSeriesNameColIndex].Visible = true;
                //this.bspr_SeriesGrouping.ActiveSheet.Columns[_iParamColIndex].Visible = true;
                this.bspr_SeriesGrouping.ActiveSheet.Columns[_iSeriesGroupColIndex].Visible = true;
                this.bspr_SeriesGrouping.ActiveSheet.Columns[_iColorColIndex].Visible = true;
                this.bspr_SeriesGrouping.ActiveSheet.Columns[_iSymbolColIndex].Visible = true;
                this.bspr_SeriesGrouping.ActiveSheet.Columns[_iYAxisColIndex].Visible = true;

                this.cb_MODULE_ID.Visible = false;
                this.cb_RECIPE_ID.Visible = false;
                this.cb_LOT_ID.Visible = false;
                this.cb_SLOT_ID.Visible = false;
                this.cb_STEP_ID.Visible = false;

                this.bckbAutoBottomAxis.Visible = false;

                this.ContentsAreaMinWidth = 600;
                this.ContentsAreaMinHeight = 270;
            }
        }

        private void ContextMenu_Click(object sender, EventArgs e)
        {
            FarPoint.Win.Spread.Model.CellRange[] crs = this.bspr_SeriesGrouping.ActiveSheet.GetSelections();

            if (crs != null && crs.Length > 0)
            {
                MenuItem mnuSelected = (MenuItem)sender;

                if (mnuSelected.Text.Equals("GROUP NAME"))
                {
                    SeriesGroupNamePopup groupNamePopup = new SeriesGroupNamePopup();
                    DialogResult gnResult = groupNamePopup.ShowDialog();

                    if (gnResult.Equals(DialogResult.OK))
                    {
                        foreach (FarPoint.Win.Spread.Model.CellRange cr in crs)
                        {
                            for (int i = 0; i < cr.RowCount; i++)
                            {
                                this.bspr_SeriesGrouping.SetCellValue(cr.Row + i, _iSeriesGroupColIndex, groupNamePopup.GroupName);
                            }
                        }
                    }
                }
                else
                {
                    if (((MenuItem)mnuSelected.Parent).Text.Equals("COLOR"))
                    {
                        foreach (FarPoint.Win.Spread.Model.CellRange cr in crs)
                        {
                            for (int i = 0; i < cr.RowCount; i++)
                            {
                                this.bspr_SeriesGrouping.SetCellValue(cr.Row + i, _iColorColIndex, mnuSelected.Text);
                            }
                        }
                    }
                    else if (((MenuItem)mnuSelected.Parent).Text.Equals("SYMBOL"))
                    {
                        foreach (FarPoint.Win.Spread.Model.CellRange cr in crs)
                        {
                            for (int i = 0; i < cr.RowCount; i++)
                            {
                                this.bspr_SeriesGrouping.SetCellValue(cr.Row + i, _iSymbolColIndex, mnuSelected.Text);
                            }
                        }
                    }
                    else if (((MenuItem)mnuSelected.Parent).Text.Equals("Y_AXIS"))
                    {
                        foreach (FarPoint.Win.Spread.Model.CellRange cr in crs)
                        {
                            for (int i = 0; i < cr.RowCount; i++)
                            {
                                this.bspr_SeriesGrouping.SetCellValue(cr.Row + i, _iYAxisColIndex, mnuSelected.Text);
                            }
                        }
                    }
                }
            }
        }

        #endregion : Initialize

        private void bnt_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Draw_Click(object sender, EventArgs e)
        {
            DataTableForDraw = ((DataSet)this.bspr_SeriesGrouping.DataSet).Tables[0];
            //this.ParentUnitedChart.dt_SeriesGroup = dt_BsprData;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        //private void cb_EQP_ID_CheckedChanged(object sender, EventArgs e)
        //{
        //    this.ClickAction();
        //}

        private void cb_MODULE_ID_CheckedChanged(object sender, EventArgs e)
        {
            this.ClickAction();
        }

        private void cb_RECIPE_ID_CheckedChanged(object sender, EventArgs e)
        {
            this.ClickAction();
        }

        private void cb_LOT_ID_CheckedChanged(object sender, EventArgs e)
        {
            this.ClickAction();
        }

        private void cb_SLOT_ID_CheckedChanged(object sender, EventArgs e)
        {
            this.ClickAction();
        }

        private void cb_STEP_ID_CheckedChanged(object sender, EventArgs e)
        {
            this.ClickAction();
        }

        private void cb_Param_Name_CheckedChanged(object sender, EventArgs e)
        {
            this.ClickAction();
        }

        private void ClickAction()
        {
            DataSet ds_Spread = (DataSet)this.bspr_SeriesGrouping.DataSet;
            DataTable dt_Spread = ds_Spread.Tables[0];

            string GroupName = "";

            ///Check별 Sorting
            //if (cb_EQP_ID.Checked)
            //{
            //    DataView dv = dt_Spread.DefaultView;
            //    dv.Sort = Definition.COL_HEADER_KEY_EQP_ID;
            //    dt_Spread = dv.ToTable();
            //}
            if (cb_MODULE_ID.Checked)
            {
                DataView dv = dt_Spread.DefaultView;
                dv.Sort = Definition.CONTEXT_TYPE_MODULE_ID;
                dt_Spread = dv.ToTable();
            }
            if (cb_RECIPE_ID.Checked)
            {
                DataView dv = dt_Spread.DefaultView;
                dv.Sort = Definition.CONTEXT_TYPE_RECIPE_ID;
                dt_Spread = dv.ToTable();
            }
            if (cb_LOT_ID.Checked)
            {
                DataView dv = dt_Spread.DefaultView;
                dv.Sort = Definition.CONTEXT_TYPE_LOT_ID;
                dt_Spread = dv.ToTable();
            }
            if (cb_SLOT_ID.Checked)
            {
                DataView dv = dt_Spread.DefaultView;
                dv.Sort = Definition.CONTEXT_TYPE_CASSETTE_SLOT;
                dt_Spread = dv.ToTable();
            }
            if (cb_Param_Name.Checked)
            {
                DataView dv = dt_Spread.DefaultView;
                dv.Sort = Definition.CONTEXT_TYPE_PARAM_ALIAS;
                dt_Spread = dv.ToTable();
            }
            if (cb_STEP_ID.Checked)
            {
                DataView dv = dt_Spread.DefaultView;
                dv.Sort = Definition.CONTEXT_TYPE_STEP_ID;
                dt_Spread = dv.ToTable();
            }

            for (int i = 0; i < dt_Spread.Rows.Count; i++)
            {
                bool isStart = false;
                //if (cb_EQP_ID.Checked)
                //{
                //    string sEqpID = dt_Spread.Rows[i][Definition.COL_HEADER_KEY_EQP_ID].ToString();

                //    if (sEqpID == "")
                //    {
                //        sEqpID = "NULL";
                //    }

                //    if (isStart)
                //    {
                //        GroupName += "^" + sEqpID;
                //    }
                //    else
                //    {
                //        GroupName = sEqpID;
                //        isStart = true;
                //    }

                //}
                if (cb_MODULE_ID.Checked)
                {
                    string sModuleID = dt_Spread.Rows[i][Definition.CONTEXT_TYPE_MODULE_ID].ToString();

                    if (sModuleID == "")
                    {
                        sModuleID = "NULL";
                    }

                    if (isStart)
                    {
                        GroupName += "^" + sModuleID;
                    }
                    else
                    {
                        GroupName = sModuleID;
                        isStart = true;
                    }
                }
                if (cb_RECIPE_ID.Checked)
                {
                    string sRecipeID = dt_Spread.Rows[i][Definition.CONTEXT_TYPE_RECIPE_ID].ToString();

                    if (sRecipeID == "")
                    {
                        sRecipeID = "NULL";
                    }

                    if (isStart)
                    {
                        GroupName += "^" + sRecipeID;
                    }
                    else
                    {
                        GroupName = sRecipeID;
                        isStart = true;
                    }
                }
                if (cb_LOT_ID.Checked)
                {
                    string sLotID = dt_Spread.Rows[i][Definition.CONTEXT_TYPE_LOT_ID].ToString();

                    if (sLotID == "")
                    {
                        sLotID = "NULL";
                    }

                    if (isStart)
                    {
                        GroupName += "^" + sLotID;
                    }
                    else
                    {
                        GroupName = sLotID;
                        isStart = true;
                    }
                }
                if (cb_SLOT_ID.Checked)
                {
                    string sSlotID = dt_Spread.Rows[i][Definition.CONTEXT_TYPE_CASSETTE_SLOT].ToString();

                    if (sSlotID == "")
                    {
                        sSlotID = "NULL";
                    }

                    if (isStart)
                    {
                        GroupName += "^" + sSlotID;
                    }
                    else
                    {
                        GroupName = sSlotID;
                        isStart = true;
                    }
                }
                if (cb_Param_Name.Checked)
                {
                    string sParamName = dt_Spread.Rows[i][Definition.CONTEXT_TYPE_PARAM_ALIAS].ToString();

                    if (sParamName == "")
                    {
                        sParamName = "NULL";
                    }

                    if (isStart)
                    {
                        GroupName += "^" + sParamName;
                    }
                    else
                    {
                        GroupName = sParamName;
                        isStart = true;
                    }
                }
                if (cb_STEP_ID.Checked)
                {
                    string sStepID = dt_Spread.Rows[i][Definition.CONTEXT_TYPE_STEP_ID].ToString();

                    if (sStepID == "")
                    {
                        sStepID = "NULL";
                    }

                    if (isStart)
                    {
                        GroupName += "^" + sStepID;
                    }
                    else
                    {
                        GroupName = sStepID;
                        isStart = true;
                    }
                }

                dt_Spread.Rows[i][Definition.COL_HEADER_KEY_SERIES_GROUP] = GroupName;
            }

            /// 동일칼라 지정
            ///

            List<string> lGroupName = new List<string>();
            int ColorIndex = -1;

            for (int i = 0; i < dt_Spread.Rows.Count; i++)
            {
                string sGroupName = dt_Spread.Rows[i][Definition.COL_HEADER_KEY_SERIES_GROUP].ToString();
                if (!lGroupName.Contains(sGroupName))
                {
                    lGroupName.Add(sGroupName);
                    ColorIndex++;

                    if (ColorIndex == _chartColorList.Count)
                    {
                        ColorIndex = 0;
                    }

                    dt_Spread.Rows[i][Definition.COL_HEADER_KEY_COLOR] = _chartColorList[ColorIndex].ToString();
                }
                else
                {
                    dt_Spread.Rows[i][Definition.COL_HEADER_KEY_COLOR] = _chartColorList[ColorIndex].ToString();
                }
            }

            bspr_SeriesGrouping.DataSet = dt_Spread;

            for (int i = 0; i < dt_BsprDataTable.Rows.Count; i++)
            {
                bUtil.SetComboBoxCellTypeWithImage(this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iColorColIndex], saColor, colorImageList, false);
                this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iColorColIndex].Value = this.dt_BsprDataTable.Rows[i][Definition.COL_HEADER_KEY_COLOR].ToString();

                bUtil.SetComboBoxCellType(this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iSymbolColIndex], saSymbol, false);
                this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iSymbolColIndex].Value = this.dt_BsprDataTable.Rows[i][Definition.COL_HEADER_KEY_SYMBOL].ToString();

                bUtil.SetComboBoxCellType(this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iYAxisColIndex], saYAxis, false);
                this.bspr_SeriesGrouping.ActiveSheet.Cells[i, this._iYAxisColIndex].Value = this.dt_BsprDataTable.Rows[i][Definition.COL_HEADER_KEY_YAXIS].ToString();
            }

            //Column Size 조절
            //PHILIP 20100618 CONFIG6
            //for (int r = 0; r < this.bspr_SeriesGrouping.ActiveSheet.Columns.Count; r++)
            //{
            //    this.bspr_SeriesGrouping.ActiveSheet.Columns[r].Width = this.bspr_SeriesGrouping.ActiveSheet.Columns[r].GetPreferredWidth();
            //}
            //--
        }

        public bool AutoBottomAxisByGroup
        {
            get { return this.bckbAutoBottomAxis.Checked; }
        }

        public int GroupingColumnCount
        {
            get { return Convert.ToInt32(this.nudColCount.Value); }
            set { this.nudColCount.Value = value; }
        }

        public bool FitChartOnDisplayArea
        {
            get { return this.bckbFitYN.Checked; }
        }
        

        public int GetGroupCount()
        {
            int iCount = 0;

            try
            {
                //DataTable dtGroup = dt_BsprDataTable.DefaultView.ToTable(true, Definition.COL_HEADER_KEY_SERIES_GROUP);
                DataTable dtGroup = ((DataSet)bspr_SeriesGrouping.DataSet).Tables[0].DefaultView.ToTable(true, Definition.COL_HEADER_KEY_SERIES_GROUP);

                iCount = dtGroup.Rows.Count;

                dtGroup.Dispose();
                dtGroup = null;
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return iCount;
        }
    }
}