using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.FacadeCallWS.eSPCWebService;
using BISTel.eSPC.Custom.FacadeCallWS.eSPCCustomWebService;
using BISTel.eSPC.Custom.Page.Common;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;
using FarPoint.Win.Spread;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BISTel.eSPC.Custom.Page.Modeling;
using System.Diagnostics;

namespace BISTel.eSPC.Custom.Page.Popup
{
    public partial class ImportSPCModel : BasePopupFrm
    {
        #region Fields

        public BasePageUCtrl basePageUCtrl
        {
            set;
            get;
        }

        public SessionData SessionData
        {
            set;
            get;
        }

        public IExcelImporter ExcelImporter
        {
            set { _IExcelImporter = value; }
            get { return _IExcelImporter; }
        }
        #endregion

        #region Properties

        private int _ColIdx_MAIN_YN = -1;
        private int _ColIdx_INTERLOCK_YN = -1;
        private int _ColIdx_ACTIVATION_YN = -1;
        private int _ColIdx_CHART_ID = -1;

        //private Columns _parentColumns = null;
        //private string _modelgroupName = string.Empty;
        //private ArrayList _parentChartIds = null;

        private IExcelImporter _IExcelImporter;
        private ArrayList _alNewList = new ArrayList();
        private ArrayList _alModifyList = new ArrayList();
        private ArrayList _alDuplicateList = new ArrayList();
        private ArrayList _alErrorList = new ArrayList();

        private Hashtable _htErrorList = new Hashtable();
        private Hashtable _htColumnList = new Hashtable(); 
        private Hashtable _htCellNoteList = new Hashtable();

        //private bool _validatePass = true;
        MultiLanguageHandler _mlthandler;
        eSPCCustomWebService _wsCustomSPC;
        eSPCWebService _wsSPC;
        private bool _bUseProhibitedWords = false;
        private const int AUTO_COLUMN_COUNT = 2;
        private const string MSG_KEY_INFO_IMPORT_SETTING_ERROR = "导入的Excel格式有误！！";//"The import settings are incorrect at the application page.";
        private const string MSG_KEY_INFO_CANNOT_ENTER_NULL = "不允许输入空值！！";//"Cannot enter a null value.";
        private const string MSG_KEY_INFO_OUT_OF_RANGE = "输入值超出了范围！！";//"Out of range.";
        private const string MSG_KEY_INFO_VALUE_IS_NOT_AVALIABLE = "输入值不可用！！";//"This value is not available.";
        private const string MSG_KEY_INFO_LAGER_DEFINED_COLUMNSIZE = "输入值超过了长度限制！！";//"The value is larger than defined column size.";
        private const string MSG_KEY_INFO_DUPLICATE_UNIQUE_KEY = "唯一键值重复！！";//"The unique key value is duplicated.";
        private const string MSG_KEY_INFO_NORM_MGMT_MSG1 = "请至少选择一条记录！！";//"Please select one or more items.";
        private const string MSG_KEY_INFO_NORM_MGMT_MSG2 = "请最多选择{0}条导入！！！";
        private int _maxLimitCount = 3000;
        #endregion

        public ImportSPCModel()
        {
            InitializeComponent();
        }

        public void InitializePopup()
        {
            this.Title = "Import Excel Popup";
            //this._validatePass = false;
            MsgShow("Loading...");
            this._mlthandler = MultiLanguageHandler.getInstance();

            if (this._wsSPC == null)
            {
                this._wsSPC = new WebServiceController<eSPCWebService>().Create();
            }

            if (this._wsCustomSPC == null)
            {
                this._wsCustomSPC = new WebServiceController<eSPCCustomWebService>().Create();
            }

            this.checkBoxNew.Visible = false;

            this.InitializeConfig();

            this.InitializeSpread();
            MsgClose();
        }

        #region Private
        public void InitializeConfig()
        {
            try
            {
                LinkedList lk = new LinkedList();
                lk.Add(Definition.CONDITION_KEY_CATEGORY, "LIMITATION_CONFIG");
                DataSet ds = this._wsSPC.GetCodeData(lk.GetSerialData());
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow[] drs = ds.Tables[0].Select("CODE='USE_PROHIBITED_CHAR'");
                    if (drs.Length > 0)
                    {
                        if (drs[0][Definition.CONDITION_KEY_NAME].ToString().ToUpper() == "Y")
                        {
                            this._bUseProhibitedWords = true;
                        }                        
                    }                   
                }

                this._maxLimitCount = this._wsCustomSPC.GetSpcMultipeMaxImportCount();
                this.labFootTips.Text = string.Format("请最多选择{0}条！", this._maxLimitCount);
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                this._bUseProhibitedWords = false;
            }
        }

        private void InitializeSpread()
        {
            this.bSpreadData.UseGeneralContextMenu = false;
            this.bSpreadData.UseEdit = true;
            this.bSpreadData.IsCellCopy = false;
            this.bSpreadData.AllowNewRow = false;
            this.bSpreadData.UseHeadColor = false;
            this.bSpreadData.HeadHeight = 24;
            this.bSpreadData.UseSpreadEdit = false;
            
            
            this.bSpreadData.ContextMenu = new ContextMenu();
            MenuItem menu = new MenuItem();
            menu.Text = "Select All";
            menu.Name = "Select All";
            menu.Visible = false;
            menu.Click += new EventHandler(Select_ALL_Click);
            this.bSpreadData.ContextMenu.MenuItems.Add(menu);
            this.bSpreadData.SetFilterVisible(false);
            this.bSpreadData.EnterCell += new EnterCellEventHandler(bSpreadData_EnterCell);
            this.bSpreadData.LeaveCell += new LeaveCellEventHandler(bSpreadData_LeaveCell);
            this.bSpreadData.CellClick += new CellClickEventHandler(bSpreadData_CellClick);
            //this.bSpreadData.KeyDown += new KeyEventHandler(bSpreadData_KeyDown);

            this.bSpreadData.Reset();
            this.bSpreadData.ClearData();
            this.bSpreadData.ClearHead();
            

            //this.bSpreadData.AddHead(0, "GROUP_NAME", "GROUP_NAME", 90, 20, null, null, null, ColumnAttribute.Null, ColumnType.Null, null, null, null, false, true);
            int i = 0;
            foreach (var col in this._IExcelImporter.ColumnInformation)
            {
                string colName = col.ColumnName;
                //if (colName.Trim().Equals(COLUMN.MODEL_RAWID))
                //    continue;

                int colWidth = (int)col.ColumnWidth;
                bool colVisible = true;
                var colType = ColumnType.Null;
                if (colName.Trim().Equals("") || colName.Trim().Equals(COLUMN.MODEL_RAWID) || colName.Trim().Equals("OCAP"))
                    colVisible = false;
                else if(colName.Trim().Equals(COLUMN.SELECT) || colName.Trim().Equals("MODIFY"))
                {
                    colVisible = false;
                    colType = ColumnType.CheckBox;
                }

                this.bSpreadData.AddHead(i, colName, colName, colWidth, -1, null, null, null, ColumnAttribute.Null, colType, null, null, null, false, colVisible);
                i++;
            }

            this.bSpreadData.AddHeadComplete();

            DataSet dsOriginal = (DataSet)this._IExcelImporter.OriginalBSpread.DataSet;
            DataTable dt = dsOriginal.Tables[0].Clone();
            DataSet ds = new DataSet();
            ds.Tables.Add(dt);
            this.bSpreadData.DataSet = ds;
        }

        private void SetColumnStyle()
        {
            FarPoint.Win.Spread.CellType.CheckBoxCellType cbct = new FarPoint.Win.Spread.CellType.CheckBoxCellType();

            for (int i = 0; i < this.bSpreadData.ActiveSheet.ColumnCount; i++)
            {
                Column col = this.bSpreadData.ActiveSheet.Columns[i];
                if (col.Label.Trim().Equals("") || col.Label.Trim().Equals(COLUMN.MODEL_RAWID))
                {
                    col.Visible = false;
                }
                else if (col.Label.Trim().Equals(COLUMN.SELECT) || col.Label.Trim().Equals("MODIFY"))
                {
                    col.Visible = false;
                    col.CellType = cbct;
                    col.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
                }
                else if (col.Label.Trim().Equals(COLUMN.INTERLOCK_YN))
                {
                    this._ColIdx_INTERLOCK_YN = i;
                    col.CellType = cbct;
                    col.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
                }
                else if (col.Label.Trim().Equals(COLUMN.ACTIVATION_YN))
                {
                    this._ColIdx_ACTIVATION_YN = i;
                    col.CellType = cbct;
                    col.HorizontalAlignment = FarPoint.Win.Spread.CellHorizontalAlignment.Center;
                }
                else if (col.Label.Trim().Equals(COLUMN.MAIN_YN))
                {
                    this._ColIdx_MAIN_YN = i;
                    //col.Locked = true;
                }
                else if (col.Label.Trim().Equals(COLUMN.CHART_ID))
                {
                    this._ColIdx_CHART_ID = i;
                    //col.Locked = true;
                }
            }

            for (int j = 0; j < this.bSpreadData.ActiveSheet.RowCount; j++)
            {
                bool isMain = this.bSpreadData.GetCellText(j, this._ColIdx_MAIN_YN) == Definition.VARIABLE_Y;
                if(isMain)
                {
                    this.bSpreadData.ActiveSheet.Rows[j].BackColor = Color.LightGreen;
                }

                //this.bSpreadData.SetCellText(j, 0, this._modelgroupName);

                this.SetCheckBoxCell(j, this._ColIdx_INTERLOCK_YN);
                this.SetCheckBoxCell(j, this._ColIdx_ACTIVATION_YN);
            }

            //set all cells readonly
            //this.bSpreadData.ActiveSheet.Columns[0, this.bSpreadData.ActiveSheet.ColumnCount - 1].Locked = true;
        }

        private void SetCheckBoxCell(int iRow, int iCol)
        {
            Cell thisCell = this.bSpreadData.ActiveSheet.Cells[iRow, iCol];
            string newText = this.bSpreadData.ActiveSheet.GetText(iRow, iCol);
            if (thisCell.Value.ToString() == Definition.VARIABLE_Y ||
                    thisCell.Value.ToString().ToUpper() == "TRUE")
            {
                thisCell.Value = true;
                thisCell.Text = Definition.VARIABLE_TRUE;
            }
            else
            {
                thisCell.Value = false;
                thisCell.Text = newText;
            }
        }

        private void RefreshSpread()
        {
            for (int i = 0; i < this._alNewList.Count; i++)
            {
                this.bSpreadData.ActiveSheet.Rows[(int)this._alNewList[i]].Visible = this.checkBoxNew.Checked;
            }

            for (int i = 0; i < this._alModifyList.Count; i++)
            {
                this.bSpreadData.ActiveSheet.Rows[(int)this._alModifyList[i]].Visible = this.checkBoxModify.Checked;
            }

            for (int i = 0; i < this._alDuplicateList.Count; i++)
            {
                this.bSpreadData.ActiveSheet.Rows[(int)this._alDuplicateList[i]].Visible = this.checkBoxDuplicate.Checked;
            }

            for (int i = 0; i < this._alErrorList.Count; i++)
            {
                this.bSpreadData.ActiveSheet.Rows[(int)this._alErrorList[i]].Visible = this.checkBoxError.Checked;
            }
        }

        private void SelectAll(bool Check)
        {
            DataSet dsImport = (DataSet)this.bSpreadData.DataSet;
            for (int i = 0; i < this.bSpreadData.ActiveSheet.RowCount; i++)
            {
                if (!this.bSpreadData.ActiveSheet.Cells[i, 0].Locked && this.bSpreadData.ActiveSheet.Rows[i].Visible)
                {
                    this.bSpreadData.ActiveSheet.Cells[i, 0].Value = Check;
                    dsImport.Tables[0].Rows[i]["MODIFY"] = Check;
                }

            }
            if (Check)
            {
                this.bSpreadData.ContextMenu.MenuItems["Select All"].Text = "UnSelect All";
                this.bSpreadData.ActiveSheet.ColumnHeader.Cells[0, 0].Value = true;
            }
            else
            {

                this.bSpreadData.ContextMenu.MenuItems["Select All"].Text = "Select All";
                this.bSpreadData.ActiveSheet.ColumnHeader.Cells[0, 0].Value = false;
            }
        }

        private void ClearValidateList()
        {
            _alNewList.Clear();
            _alModifyList.Clear();
            _alDuplicateList.Clear();
            _alErrorList.Clear();
        }

        private void RemoveAllNote()
        {
            int iRowIndex;
            string sColumnTemp;
            string[] sColumns;
            int iColumnIndex;
            foreach (DictionaryEntry item in this._htCellNoteList)
            {
                iRowIndex = (int)item.Key;
                sColumnTemp = item.Value.ToString();
                sColumns = sColumnTemp.Split('^');
                for (int i = 0; i < sColumns.Length; i++)
                {
                    iColumnIndex = int.Parse(sColumns[i]);
                    this.bSpreadData.ActiveSheet.Cells[iRowIndex, iColumnIndex].Note = null;
                }
            }
            this._htCellNoteList.Clear();
        }

        #endregion


        #region Validate
        private void ColumnCheck()
        {
            string sColumnName = string.Empty;
            foreach (IExcelImporter.DetailColumnInformaion dciTemp in this._IExcelImporter.ColumnInformation)
            {
                if (this.bSpreadData.ActiveSheet.Columns[dciTemp.ColumnIndex].Label == dciTemp.ColumnName)
                {
                    if (dciTemp.ImportColumnType == IExcelImporter.ImportColumnType.Int)
                    {
                        ValidateIntType(dciTemp);
                    }
                    else if (dciTemp.ImportColumnType == IExcelImporter.ImportColumnType.Double)
                    {
                        ValidateDoubleType(dciTemp);
                    }
                    else if (dciTemp.ImportColumnType == IExcelImporter.ImportColumnType.String)
                    {
                        ValidateStringType(dciTemp);
                    }
                    else if (dciTemp.ImportColumnType == IExcelImporter.ImportColumnType.Null)
                    {
                        ValidateNullType(dciTemp);
                    }
                    else if (dciTemp.ImportColumnType == IExcelImporter.ImportColumnType.CheckBox)
                    {
                        ValidateCheckBoxType(dciTemp);
                    }
                }
                else if ((dciTemp.ColumnName == "MEAN_UCL" || dciTemp.ColumnName == "MEAN_LCL" || dciTemp.ColumnName == "MEAN_CENTER") && dciTemp.ImportColumnType == IExcelImporter.ImportColumnType.Double)
                {
                    ValidateDoubleType(dciTemp);
                }
                else
                {
                    MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(MSG_KEY_INFO_IMPORT_SETTING_ERROR));
                    CommonUtility.FormActivate(this);
                    return;
                }
            }
        }
        
        public void ValidateIntType(IExcelImporter.DetailColumnInformaion dci)
        {
            string sText = string.Empty;
            bool bDouble = false;
            bool bInteger = false;
            long iNumber = 0;
            double dTempData;

            string CannotEnterNullError = MSGHandler.GetMessage(MSG_KEY_INFO_CANNOT_ENTER_NULL);
            string OutofRangeError = MSGHandler.GetMessage(MSG_KEY_INFO_OUT_OF_RANGE);
            string IsNotAvaliableError = MSGHandler.GetMessage(MSG_KEY_INFO_VALUE_IS_NOT_AVALIABLE);
            string LagerDefinedColumnSizeError = MSGHandler.GetMessage(MSG_KEY_INFO_LAGER_DEFINED_COLUMNSIZE);

            for (int rowIndex = 0; rowIndex < this.bSpreadData.ActiveSheet.Rows.Count; rowIndex++)
            {
                sText = this.bSpreadData.ActiveSheet.GetText(rowIndex, dci.ColumnIndex).Trim();

                if (sText.Trim() == string.Empty && dci.NullCheck == true)
                {
                    if (sText == string.Empty)
                    {
                        SetError(rowIndex, dci.ColumnIndex, CannotEnterNullError);
                    }
                    else
                    {
                        SetError(rowIndex, dci.ColumnIndex, IsNotAvaliableError);
                    }
                }
                else if (sText == string.Empty && dci.NullCheck == false)
                {

                }
                else
                {
                    bDouble = double.TryParse(sText, out dTempData);
                    bInteger = long.TryParse(dTempData.ToString(), out iNumber);
                    if (bDouble && bInteger)
                    {
                        if (dci.NullCheck == false)
                            this.bSpreadData.ActiveSheet.Cells[rowIndex, dci.ColumnIndex].ResetText();
                        this.bSpreadData.ActiveSheet.SetText(rowIndex, dci.ColumnIndex, iNumber.ToString());
                        sText = iNumber.ToString();
                        if (dci.MIN != null && iNumber < dci.MIN)
                        {
                            SetError(rowIndex, dci.ColumnIndex, OutofRangeError);
                        }
                        else if (dci.MAX != null && iNumber > dci.MAX)
                        {
                            SetError(rowIndex, dci.ColumnIndex, OutofRangeError);
                        }
                    }
                    else if (dci.InputList == null || !dci.InputList.Contains(sText))
                    {
                        SetError(rowIndex, dci.ColumnIndex, IsNotAvaliableError);
                    }

                    if (sText.Length > this._IExcelImporter.OriginalBSpread.columnInformation.ColumnDatas[dci.ColumnIndex].MaxLength
                        && this._IExcelImporter.OriginalBSpread.columnInformation.ColumnDatas[dci.ColumnIndex].MaxLength > 0)
                    {
                        SetError(rowIndex, dci.ColumnIndex, LagerDefinedColumnSizeError);
                    }
                }
            }
        }

        public void ValidateDoubleType(IExcelImporter.DetailColumnInformaion dci)
        {
            string sText = string.Empty;
            bool bNumber = false;
            double dNumber = 0;
            string CannotEnterNullError = MSGHandler.GetMessage(MSG_KEY_INFO_CANNOT_ENTER_NULL);
            string OutofRangeError = MSGHandler.GetMessage(MSG_KEY_INFO_OUT_OF_RANGE);
            string IsNotAvaliableError = MSGHandler.GetMessage(MSG_KEY_INFO_VALUE_IS_NOT_AVALIABLE);
            string LagerDefinedColumnSizeError = MSGHandler.GetMessage(MSG_KEY_INFO_LAGER_DEFINED_COLUMNSIZE);

            for (int rowIndex = 0; rowIndex < this.bSpreadData.ActiveSheet.Rows.Count; rowIndex++)
            {
                sText = this.bSpreadData.ActiveSheet.GetText(rowIndex, dci.ColumnIndex).Trim();

                if (sText.Trim() == string.Empty && dci.NullCheck == true)
                {
                    if (sText == string.Empty)
                    {
                        SetError(rowIndex, dci.ColumnIndex, CannotEnterNullError);
                    }
                    else
                    {
                        SetError(rowIndex, dci.ColumnIndex, IsNotAvaliableError);
                    }
                }
                else if (sText == string.Empty && dci.NullCheck == false)
                {

                }
                else
                {
                    bNumber = double.TryParse(sText, out dNumber);
                    if (bNumber)
                    {
                        string sInputNumber = dNumber.ToString("0.##########", CultureInfo.CreateSpecificCulture("en-GB"));

                        //if (sInputNumber.Contains("."))
                        //{
                        //    string[] sTemp = sInputNumber.Split('.');
                        //    if (sTemp[1].Length % 2 != 0)
                        //    {
                        //        sInputNumber += "0";
                        //    }
                        //}
                        this.bSpreadData.ActiveSheet.SetText(rowIndex, dci.ColumnIndex, sInputNumber);
                        sText = sInputNumber;

                        if (dci.MIN != null && dNumber < dci.MIN)
                        {
                            SetError(rowIndex, dci.ColumnIndex, OutofRangeError);
                        }
                        else if (dci.MAX != null && dNumber > dci.MAX)
                        {
                            SetError(rowIndex, dci.ColumnIndex, OutofRangeError);
                        }
                    }
                    else if (dci.InputList == null || !dci.InputList.Contains(sText))
                    {
                        SetError(rowIndex, dci.ColumnIndex, IsNotAvaliableError);
                    }

                    if (sText.Length > this._IExcelImporter.OriginalBSpread.columnInformation.ColumnDatas[dci.ColumnIndex].MaxLength
                        && this._IExcelImporter.OriginalBSpread.columnInformation.ColumnDatas[dci.ColumnIndex].MaxLength > 0)
                    {
                        SetError(rowIndex, dci.ColumnIndex, LagerDefinedColumnSizeError);
                    }
                }
            }
        }

        private void ValidateStringType(IExcelImporter.DetailColumnInformaion dci)
        {
            string sText = string.Empty;
            string CannotEnterNullError = MSGHandler.GetMessage(MSG_KEY_INFO_CANNOT_ENTER_NULL);
            string IsNotAvaliableError = MSGHandler.GetMessage(MSG_KEY_INFO_VALUE_IS_NOT_AVALIABLE);
            string LagerDefinedColumnSizeError = MSGHandler.GetMessage(MSG_KEY_INFO_LAGER_DEFINED_COLUMNSIZE);
            double dTemp;
            int iTemp;
            //const int COLUMN_IDX_EQPID = 10;
            //const int COLUMN_IDX_MODULE_NAME = 13;

            for (int rowIndex = 0; rowIndex < this.bSpreadData.ActiveSheet.Rows.Count; rowIndex++)
            {
                sText = this.bSpreadData.ActiveSheet.GetText(rowIndex, dci.ColumnIndex);

                if (sText.Trim() == string.Empty && dci.NullCheck == true)
                {
                    if (sText == string.Empty)
                    {
                        SetError(rowIndex, dci.ColumnIndex, CannotEnterNullError);
                    }
                    else
                    {
                        SetError(rowIndex, dci.ColumnIndex, IsNotAvaliableError);
                    }
                }
                else if (sText == string.Empty && dci.NullCheck == false)
                {

                }
                else if (sText.Length > this._IExcelImporter.OriginalBSpread.columnInformation.ColumnDatas[dci.ColumnIndex].MaxLength
                    && this._IExcelImporter.OriginalBSpread.columnInformation.ColumnDatas[dci.ColumnIndex].MaxLength > 0)
                {
                    SetError(rowIndex, dci.ColumnIndex, LagerDefinedColumnSizeError);
                }
                else
                {
                    if (dci.InputList != null && dci.SplitInputList != null)
                    {
                        char separator = char.Parse(dci.SplitInputList.ToString());
                        string[] sTemps = sText.Split(separator);
                        for (int Index = 0; Index < sTemps.Length; Index++)
                        {
                            if (!dci.InputList.Contains(sTemps[Index]))
                            {
                                SetError(rowIndex, dci.ColumnIndex, IsNotAvaliableError);
                                break;
                            }
                        }
                    }
                }

            }
        }

        private void ValidateNullType(IExcelImporter.DetailColumnInformaion dci)
        {
            string sText = string.Empty;
            string CannotEnterNullError = MSGHandler.GetMessage(MSG_KEY_INFO_CANNOT_ENTER_NULL);
            string IsNotAvaliableError = MSGHandler.GetMessage(MSG_KEY_INFO_VALUE_IS_NOT_AVALIABLE);
            string LagerDefinedColumnSizeError = MSGHandler.GetMessage(MSG_KEY_INFO_LAGER_DEFINED_COLUMNSIZE);

            for (int rowIndex = 0; rowIndex < this.bSpreadData.ActiveSheet.Rows.Count; rowIndex++)
            {
                sText = this.bSpreadData.ActiveSheet.GetText(rowIndex, dci.ColumnIndex);

                if (sText.Trim() == string.Empty && dci.NullCheck == true)
                {
                    if (sText == string.Empty)
                    {
                        SetError(rowIndex, dci.ColumnIndex, CannotEnterNullError);
                    }
                    else
                    {
                        SetError(rowIndex, dci.ColumnIndex, IsNotAvaliableError);
                    }
                }
                else if (sText.Length > this._IExcelImporter.OriginalBSpread.columnInformation.ColumnDatas[dci.ColumnIndex].MaxLength
                    && this._IExcelImporter.OriginalBSpread.columnInformation.ColumnDatas[dci.ColumnIndex].MaxLength > 0)
                {
                    SetError(rowIndex, dci.ColumnIndex, LagerDefinedColumnSizeError);
                }
            }
        }

        private void ValidateCheckBoxType(IExcelImporter.DetailColumnInformaion dci)
        {
            string sText = string.Empty;
            string IsNotAvaliableError = MSGHandler.GetMessage(MSG_KEY_INFO_VALUE_IS_NOT_AVALIABLE);

            for (int rowIndex = 0; rowIndex < this.bSpreadData.ActiveSheet.Rows.Count; rowIndex++)
            {
                sText = this.bSpreadData.ActiveSheet.GetText(rowIndex, dci.ColumnIndex);
                sText = sText.ToUpper();
                if (sText == "TRUE")
                {
                    this.bSpreadData.ActiveSheet.SetText(rowIndex, dci.ColumnIndex, "True");
                }
                else if (sText == "FALSE" || sText == string.Empty)
                {
                    this.bSpreadData.ActiveSheet.SetText(rowIndex, dci.ColumnIndex, "False");
                }
                else
                {
                    SetError(rowIndex, dci.ColumnIndex, IsNotAvaliableError);
                }
            }
        }

        private void UniqueCheckNew()
        {
            Hashtable htOriginalUnique = this._IExcelImporter.MakeDataRows(this._IExcelImporter.OriginalBSpread, this._IExcelImporter.UniqueKeyColumn);
            Hashtable htOriginalColumn = this._IExcelImporter.MakeDataRows(this._IExcelImporter.OriginalBSpread, this._IExcelImporter.DuplicateCheckColum);

            Hashtable htImportUnique = this._IExcelImporter.MakeDataRows(this.bSpreadData, this._IExcelImporter.UniqueKeyColumn);
            Hashtable htImportColumn = this._IExcelImporter.MakeDataRows(this.bSpreadData, this._IExcelImporter.DuplicateCheckColum);

            Dictionary<string, int> dict = new Dictionary<string, int>();
            foreach (DictionaryEntry item in htImportUnique)
            {
                DataRow row = item.Value as DataRow;
                int idxRow = (int)item.Key;
                string sErrorMessage = MSGHandler.GetMessage(MSG_KEY_INFO_DUPLICATE_UNIQUE_KEY);
                foreach (DictionaryEntry uKey in this._IExcelImporter.UniqueKeyColumn)
                {
                    //ID=5
                    string sKey = string.Format("{0}={1}", uKey.Key.ToString(), row[uKey.Key.ToString()].ToString());
                    if(dict.ContainsKey(sKey))
                    {
                        dict[sKey] = dict[sKey] + 1;
                    }
                    else 
                    {
                        dict.Add(sKey, 1);
                    }

                    if (dict[sKey] > 1)
                    {
                        SetError(idxRow, (int)uKey.Value, sErrorMessage);
                    }                  
                }
            }
        }

        private void UniqueCheck()
        {
            Hashtable htOriginalUniqueKey = new Hashtable();
            Hashtable htOriginalColumnKey = new Hashtable();
            Hashtable htImportUniqueKey = new Hashtable();
            Hashtable htImportColumnKey = new Hashtable();

            htOriginalUniqueKey = this._IExcelImporter.MakeColumnKey(this._IExcelImporter.OriginalBSpread, this._IExcelImporter.UniqueKeyColumn);
            htOriginalColumnKey = this._IExcelImporter.MakeColumnKey(this._IExcelImporter.OriginalBSpread, this._IExcelImporter.DuplicateCheckColum);

            htImportUniqueKey = this._IExcelImporter.MakeColumnKey(this.bSpreadData, this._IExcelImporter.UniqueKeyColumn);
            htImportColumnKey = this._IExcelImporter.MakeColumnKey(this.bSpreadData, this._IExcelImporter.DuplicateCheckColum);

            ArrayList alImportColumnKeyTemp = new ArrayList();
            for (int i = 0; i < this.bSpreadData.RowCount(); i++)
            {
                alImportColumnKeyTemp.Add("");
            }
            foreach (DictionaryEntry item in htImportColumnKey)
            {
                string sTempRow = item.Value.ToString();
                string[] sRows = sTempRow.Split('^');
                int iRow = -1;
                for (int i = 0; i < sRows.Length; i++)
                {
                    iRow = int.Parse(sRows[i]);
                    alImportColumnKeyTemp[iRow] = item.Key;
                }
            }

            foreach (DictionaryEntry item in htImportUniqueKey)
            {
                string sValue = item.Value.ToString();
                string[] sRows = sValue.Split('^');
                string sErrorMessage = MSGHandler.GetMessage(MSG_KEY_INFO_DUPLICATE_UNIQUE_KEY);

                if (sRows.Length > 1)
                {
                    for (int i = 1; i < sRows.Length; i++)
                    {
                        foreach (DictionaryEntry UniqueKey in this._IExcelImporter.UniqueKeyColumn)
                        {
                            SetError(int.Parse(sRows[i]), (int)UniqueKey.Value, sErrorMessage);
                        }
                    }
                    if (htOriginalUniqueKey.ContainsKey(item.Key))
                    {
                        if (htOriginalColumnKey.ContainsKey(alImportColumnKeyTemp[int.Parse(sRows[0])]) && !this._htErrorList.ContainsKey(sRows[0]))
                        {
                            this._htErrorList.Add(sRows[0], "DUPLICATE");
                        }
                        else
                        {
                            if (!this._htErrorList.ContainsKey(sRows[0]))
                            {
                                this._htErrorList.Add(sRows[0], "MODIFY");
                            }
                        }
                    }
                }
                else
                {
                    if (htOriginalUniqueKey.ContainsKey(item.Key))
                    {
                        if (htOriginalColumnKey.ContainsKey(alImportColumnKeyTemp[(int)item.Value]) && !this._htErrorList.ContainsKey(item.Value.ToString()))
                        {
                            this._htErrorList.Add(item.Value.ToString(), "DUPLICATE");
                        }
                        else
                        {
                            if (!this._htErrorList.ContainsKey(item.Value.ToString()))
                            {
                                this._htErrorList.Add(item.Value.ToString(), "MODIFY");
                            }
                        }
                    }
                }
            }
        }

        private void DuplicateCheck()
        {
            Dictionary<string, int> OriginalAlias = AliasCheck();

            Dictionary<string, int> ImportAlias = new Dictionary<string, int>();
            int iParamAliasColumIndex = this.bSpreadData.columnInformation.GetColumnByFieldName(COLUMN.PARAM_ALIAS);

            string tmpAliasValue = string.Empty;

            if (iParamAliasColumIndex < 1)
                return;

            for (int rowIndex = 0; rowIndex < this.bSpreadData.ActiveSheet.Rows.Count; rowIndex++)
            {
                tmpAliasValue = this.bSpreadData.ActiveSheet.Cells[rowIndex, iParamAliasColumIndex].Text;

                if (ImportAlias.ContainsKey(tmpAliasValue))
                {
                    if (this._htErrorList.ContainsKey(rowIndex.ToString()))
                    {
                        if (this._htErrorList[rowIndex.ToString()].Equals("MODIFY"))
                        {
                            this._htErrorList.Remove(rowIndex.ToString());
                            //this._htErrorList.Add(ImportAlias[tmpAliasValue].ToString(), "DUPLICATE");
                            SetError(rowIndex, iParamAliasColumIndex, MSGHandler.GetMessage(MSG_KEY_INFO_DUPLICATE_UNIQUE_KEY));
                        }
                    }

                    if (this._htErrorList.ContainsKey(rowIndex.ToString()))
                    {
                        if (this._htErrorList[rowIndex.ToString()].Equals("MODIFY"))
                        {
                            this._htErrorList.Remove(rowIndex.ToString());
                            SetError(rowIndex, iParamAliasColumIndex, MSGHandler.GetMessage(MSG_KEY_INFO_DUPLICATE_UNIQUE_KEY));
                        }
                    }


                    if (!this._htErrorList.ContainsKey(ImportAlias[tmpAliasValue].ToString()))
                    {
                        SetError(rowIndex, iParamAliasColumIndex, MSGHandler.GetMessage(MSG_KEY_INFO_DUPLICATE_UNIQUE_KEY));
                    }

                    if (!this._htErrorList.ContainsKey(rowIndex.ToString()))
                    {
                        SetError(rowIndex, iParamAliasColumIndex, MSGHandler.GetMessage(MSG_KEY_INFO_DUPLICATE_UNIQUE_KEY));
                    }

                }
            }
        }


        private Dictionary<string, int> AliasCheck()
        {
            Dictionary<string, int> dcOriginalAlias = new Dictionary<string, int>();

            string sAliasValue = COLUMN.PARAM_ALIAS;
            string tmpAlias = string.Empty;
            int iParamAliasColumIndex = this._IExcelImporter.OriginalBSpread.columnInformation.GetColumnByFieldName(sAliasValue);

            for (int rowIndex = 0; rowIndex < this._IExcelImporter.OriginalBSpread.ActiveSheet.Rows.Count; rowIndex++)
            {
                tmpAlias = this._IExcelImporter.OriginalBSpread.ActiveSheet.Cells[rowIndex, iParamAliasColumIndex].Text;

                if (!dcOriginalAlias.ContainsKey(tmpAlias))
                {
                    dcOriginalAlias.Add(tmpAlias, rowIndex);
                }
            }
            return dcOriginalAlias;
        }

        private void SetError(int iRowIndex, int iColumnIndex, string ErrorMessage)
        {
            try
            {
                this._htErrorList.Add(iRowIndex.ToString(), "ERROR");
            }
            catch (ArgumentException ex)
            {
                this._htErrorList[iRowIndex.ToString()] = "ERROR";
            }
            this.bSpreadData.ActiveSheet.Cells[iRowIndex, iColumnIndex].Note = ErrorMessage;
            this.SetNoteList(iRowIndex, iColumnIndex);
        }

        private void SetNoteList(int rowIndex, int ColumnIndex)
        {
            if (this._htCellNoteList.ContainsKey(rowIndex))
            {
                this._htCellNoteList[rowIndex] = this._htCellNoteList[rowIndex].ToString() + "^" + ColumnIndex.ToString();
            }
            else
            {
                this._htCellNoteList.Add(rowIndex, ColumnIndex.ToString());
            }
        }

        private bool CheckSpecialCharacter(string p_Str, bool bUseProhibitedChar)
        {
            if (p_Str.Trim().Equals(string.Empty))
            {
                return true;
            }

            for (int i = 0; i < p_Str.Length; i++)
            {
                int asciiCode = 0;

                try
                {
                    asciiCode = Convert.ToInt32(p_Str[i]);

                    if (!(asciiCode == 32) && // blank
                        !(asciiCode == 45) && // -
                        !(asciiCode >= 48 && asciiCode <= 57) && // 0,1,2,3,4,5,6,7,8,9
                        !(asciiCode >= 65 && asciiCode <= 90) && // A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z
                        !(asciiCode == 95) && // _
                        !(asciiCode >= 97 && asciiCode <= 122)) // a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z
                    {
                        if (!bUseProhibitedChar)
                        {
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    return false;
                }
            }

            return true;
        }

        private void AllCellLock(bool isCellLock)
        {
            if (isCellLock)
            {
                for (int i = 0; i < this.bSpreadData.ActiveSheet.Columns.Count; i++)
                {
                    this.bSpreadData.ActiveSheet.Columns[i].Locked = isCellLock;
                }
            }
            else
            {
                for (int rowIndex = 0; rowIndex < this.bSpreadData.ActiveSheet.RowCount; rowIndex++)
                {
                    this.bSpreadData.ActiveSheet.Cells[rowIndex, 0].Locked = true;
                    this.bSpreadData.ActiveSheet.Cells[rowIndex, 0].Text = "False";
                }
                this.bSpreadData.ActiveSheet.Columns[1].Locked = true;
                for (int i = AUTO_COLUMN_COUNT; i < this.bSpreadData.ActiveSheet.Columns.Count; i++)
                {
                    if (this._IExcelImporter.DuplicateCheckColum.ContainsKey(this.bSpreadData.ActiveSheet.Columns[i].DataField))
                    {
                        this.bSpreadData.ActiveSheet.Columns[i].Locked = isCellLock;
                    }

                }
            }
        }

        private void AddColumnsAfterValidate()
        {
            //add columns
            this.bSpreadData.ActiveSheet.Columns.Add(0, 1);
            this.bSpreadData.ActiveSheet.Columns[0].Label = "RESULT";
            //this.bSpreadData.ActiveSheet.Columns[0].Tag = "IMPORT_RESULT";

            this.bSpreadData.ActiveSheet.Columns.Add(0, 1);
            FarPoint.Win.Spread.CellType.CheckBoxCellType checkbox = new FarPoint.Win.Spread.CellType.CheckBoxCellType();
            this.bSpreadData.ActiveSheet.Columns[0].Label = "IMPORT";
            //this.bSpreadData.ActiveSheet.Columns[0].Tag = "IMPORT_SELECT";
            this.bSpreadData.ActiveSheet.Columns[0].CellType = checkbox;
            this.bSpreadData.ActiveSheet.Columns[0].HorizontalAlignment = CellHorizontalAlignment.Center;

            //add headers
            FarPoint.Win.Spread.CellType.CheckBoxCellType checkbox2 = new FarPoint.Win.Spread.CellType.CheckBoxCellType();
            string sColText = this.bSpreadData.ActiveSheet.ColumnHeader.Cells[0, 0].Text;
            if (sColText.Length == 0)
                sColText = this._mlthandler.GetVariable(Definition.COL_HEADER_KEY_V_SELECT);

            this.bSpreadData.ActiveSheet.ColumnHeader.Cells[0, 0].CellType = checkbox2;
            checkbox2.Caption = sColText;
            this.bSpreadData.ActiveSheet.ColumnHeader.Cells[0, 0].Text = sColText;
        }

        private ArrayList GetSelectRowIndex(BSpread bsprData, int SelectColumnIndex)
        {
            int foundRowIndex = 0;
            int foundColumnIndex = 0;
            int startRowIndex = 0;
            ArrayList alSelectColumns = new ArrayList();
            string sSearchResult = "";
            while (sSearchResult != null)
            {
                sSearchResult = this.bSpreadData.Search(0, "True", false, false, false, false, startRowIndex, SelectColumnIndex, this.bSpreadData.ActiveSheet.RowCount - 1, SelectColumnIndex, ref foundRowIndex, ref foundColumnIndex);
                alSelectColumns.Add(foundRowIndex);
                startRowIndex = foundRowIndex + 1;
            }
            alSelectColumns.Remove(-1);
            return alSelectColumns;
        }

        private void ClosePopup()
        {
            this._IExcelImporter.ColumnInformation.Clear();
            this._IExcelImporter.DuplicateCheckColum.Clear();
            this._IExcelImporter.UniqueKeyColumn.Clear();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        #endregion

        #region Events
        private void Form_Shown(object sender, EventArgs e)
        {
            this.bbtnValidate.Enabled = false;
            this.bbtnEdit.Enabled = false;
            this.bbtnImport.Enabled = false;
        }

        private void bbtnOpen_Click(object sender, EventArgs e)
        {
            MsgShow("Open File...");
            // import data from excel
            bool importResult = true;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            try
            {
                this._htCellNoteList.Clear();
                this._htErrorList.Clear();
                if (this.bSpreadData.ActiveSheet.Columns[1].Label == "RESULT")
                {
                    this.AllCellLock(false);
                    this.bSpreadData.ActiveSheet.Columns[0].Remove();
                    this.bSpreadData.ActiveSheet.Columns[0].Remove();
                }

                //importResult = this.bSpreadData.OpenExcelFile(true);                
                importResult = this.bSpreadData.Import(true);
                if (importResult)
                {
                    this.bbtnValidate.Enabled = true;
                    this.bbtnEdit.Enabled = false;
                    this.bbtnImport.Enabled = false;

                    this.checkBoxNew.Checked = true;
                    this.checkBoxModify.Checked = true;
                    this.checkBoxDuplicate.Checked = true;
                    this.checkBoxError.Checked = true;
                }
            }
            catch (Exception ex)
            {
                MsgClose();
                MSGHandler.DisplayMessage(MSGType.Error, "SPC_ERROR_IMPORT", null, ex);

                importResult = false;

                if (this.bSpreadData.ActiveSheet == null)
                    this.bSpreadData.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] { this.bSpreadData_Sheet1 });
            }
            //finally
            //{
            //    MsgClose();
            //    //this.bSpreadData.Locked = true;
            //    //this._validatePass = false;
            //}

            LogHandler.ClientLogWrite(string.Format("Process=[Excel Open],Row Count=[{0}],Take Time=[{1}]ms", this.bSpreadData.ActiveSheet.RowCount, stopwatch.ElapsedMilliseconds));

            if (!importResult)
            {
                this.bbtnValidate.Enabled = false;
                this.bbtnEdit.Enabled = false;
                this.bbtnImport.Enabled = false;

                MsgClose();

                return;
            }

            this.SetColumnStyle();

            MsgClose();
        }

        private void bbtnValidate_Click(object sender, EventArgs e)
        {
            MsgShow("Validating...");

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            try
            {

                this.ClearValidateList();
                if (this.bSpreadData.ActiveSheet.Columns[1].Label == "RESULT")
                {
                    this.bSpreadData.ActiveSheet.Columns[0].Remove();
                    this.bSpreadData.ActiveSheet.Columns[0].Remove();
                    this._htErrorList.Clear();
                    this.RemoveAllNote();
                }

                bool isOK = false;

                this.ColumnCheck();
                this.UniqueCheck();
                this.DuplicateCheck();

                
                this.AllCellLock(true);

                this.AddColumnsAfterValidate();

                DataSet dsImport = (DataSet)this.bSpreadData.DataSet;
                for (int rowIndex = 0; rowIndex < this.bSpreadData.ActiveSheet.RowCount; rowIndex++)
                {
                    if (this._htErrorList.ContainsKey(rowIndex.ToString()))
                    {
                        this.bSpreadData.ActiveSheet.SetText(rowIndex, 1, this._htErrorList[rowIndex.ToString()].ToString());
                        if (this.bSpreadData.ActiveSheet.Cells[rowIndex, 1].Text == "DUPLICATE")
                        {
                            this.bSpreadData.ActiveSheet.Cells[rowIndex, 1].BackColor = Color.FromArgb(222, 137, 28);
                            this.bSpreadData.ActiveSheet.Cells[rowIndex, 0].Locked = true;
                            this._alDuplicateList.Add(rowIndex);
                        }
                        else if (this.bSpreadData.ActiveSheet.Cells[rowIndex, 1].Text == "MODIFY")
                        {
                            this.bSpreadData.ActiveSheet.Cells[rowIndex, 1].BackColor = Color.FromArgb(29, 114, 221);
                            this.bSpreadData.ActiveSheet.Cells[rowIndex, 0].Locked = false;
                            isOK = true;
                            this._alModifyList.Add(rowIndex);

   
                            this.BuildOCAPShort(dsImport.Tables[0], rowIndex);
                        }
                        else if (this.bSpreadData.ActiveSheet.Cells[rowIndex, 1].Text == "ERROR")
                        {
                            this.bSpreadData.ActiveSheet.Cells[rowIndex, 1].BackColor = Color.FromArgb(255, 36, 36);
                            this.bSpreadData.ActiveSheet.Cells[rowIndex, 0].Locked = true;
                            this._alErrorList.Add(rowIndex);
                        }
                    }
                    else
                    {
                        this.bSpreadData.ActiveSheet.SetText(rowIndex, 1, "NEW");
                        this.bSpreadData.ActiveSheet.Cells[rowIndex, 1].BackColor = Color.FromArgb(143, 31, 79);

                        this.bSpreadData.ActiveSheet.Cells[rowIndex, 0].Locked = false;
                        isOK = true;
                        this._alNewList.Add(rowIndex);
                    }
                }

                //this._validatePass = true;
                this.bbtnEdit.Enabled = true;
                this.RefreshSpread();
                this.bSpreadData.Locked = true;
                MsgClose();
                CommonUtility.FormActivate(this);
                if (isOK)
                {
                    this.bbtnImport.Enabled = true;
                }
                else
                {
                    this.bbtnImport.Enabled = false;
                }
            }
            catch(Exception ex)
            {
                MsgClose();
                MSGHandler.DisplayMessage(MSGType.Error, "SPC_ERROR_VALIDATION", null, ex);
            }

            LogHandler.ClientLogWrite(string.Format("Process=[Excel Validate],Row Count=[{0}],Take Time=[{1}]ms", this.bSpreadData.ActiveSheet.RowCount, stopwatch.ElapsedMilliseconds));
        }

        private void bbtnEdit_Click(object sender, EventArgs e)
        {
            this.bSpreadData.ActiveSheet.Columns[0, this.bSpreadData.ActiveSheet.ColumnCount - 1].Locked = false;
            if (this.bSpreadData.ActiveSheet.Columns[1].Label.ToString() == "RESULT")
            {
                this.bSpreadData.ActiveSheet.Columns[0, 1].Locked = true;
                this.bSpreadData.ActiveSheet.Columns[this._ColIdx_CHART_ID + AUTO_COLUMN_COUNT].Locked = true;
            }
            else
            {
                this.bSpreadData.ActiveSheet.Columns[this._ColIdx_CHART_ID].Locked = true;
            }
            //this._validatePass = false;
        }

        private void bbtnImport_Click(object sender, EventArgs e)
        {
            MsgShow("Import Data...");

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            int iCount = 0;
            try
            {
                ArrayList alSelectRows = GetSelectRowIndex(this.bSpreadData, 0);
                if (alSelectRows.Count == 0)
                {
                    MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(MSG_KEY_INFO_NORM_MGMT_MSG1));
                    CommonUtility.FormActivate(this);
                    return;
                }
                if(alSelectRows.Count > this._maxLimitCount)
                {
                    MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(string.Format(MSG_KEY_INFO_NORM_MGMT_MSG2, this._maxLimitCount)));
                    CommonUtility.FormActivate(this);
                    return;
                }

                DataSet dsOriginal = (DataSet)this._IExcelImporter.OriginalBSpread.DataSet;
                DataSet dsImport = (DataSet)this.bSpreadData.DataSet;
                dsImport.AcceptChanges();
                dsOriginal.EnforceConstraints = false;
                dsImport.EnforceConstraints = false;

                if (this.bSpreadData.ActiveSheet.Columns[1].Label.ToString() == "RESULT")
                {
                    var arrUniqueCols = new string[this._IExcelImporter.UniqueKeyColumn.Count];
                    this._IExcelImporter.UniqueKeyColumn.Keys.CopyTo(arrUniqueCols, 0);
                    DataTable dtDist = dsImport.Tables[0].Copy().DefaultView.ToTable("DistinctByUniqueKey", true, arrUniqueCols);
                    if (dtDist.Rows.Count < dsImport.Tables[0].Rows.Count)
                    {
                        MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(MSG_KEY_INFO_IMPORT_SETTING_ERROR));
                        CommonUtility.FormActivate(this);
                        dsOriginal.Dispose();
                        dsImport.Dispose();
                        dtDist.Dispose();
                        return;
                    }

                    DataTable dtModify = dsImport.Tables[0].Select("MODIFY='True'").CopyToDataTable();
                    dtModify.PrimaryKey = new DataColumn[] { dtModify.Columns[COLUMN.CHART_ID] };
                    iCount = dtModify.Rows.Count;

                    DataTable dt = dsOriginal.Tables[0];
                    dt.PrimaryKey = new DataColumn[] { dt.Columns[COLUMN.CHART_ID] };

                    dt.Merge(dtModify);
                    DataView dv = dt.DefaultView;
                    dv.Sort = "MODEL_RAWID ASC,MAIN_YN DESC,CHART_ID ASC";

                    DataSet dsNew = new DataSet();
                    dsNew.Tables.Add(dv.ToTable());

                    this._IExcelImporter.OriginalBSpread.ActiveSheet.DataSource = dsNew;
                }

                MsgClose();
                CommonUtility.FormActivate(this);
                dsOriginal.Dispose();
                dsImport.Dispose();
                this._IExcelImporter.OriginalBSpread.Refresh();

                this.ClosePopup();
            }
            catch (Exception ex)
            {
                MsgClose();
                MSGHandler.DisplayMessage(MSGType.Error, "SPC_ERROR_VALIDATION", null, ex);
            }
            LogHandler.ClientLogWrite(string.Format("Process=[Excel Import],Row Count=[{0}],Take Time=[{1}]ms", iCount, stopwatch.ElapsedMilliseconds));
        }


        /*
        private void bbtnImport_Click(object sender, EventArgs e)
        {
            MsgShow("Import Data...");

            ArrayList alSelectRows = GetSelectRowIndex(this.bSpreadData, 0);
            if (alSelectRows.Count == 0)
            {
                MsgClose();
                MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(MSG_KEY_INFO_NORM_MGMT_MSG1));
                CommonUtility.FormActivate(this);
                return;
            }

            //if (this._validatePass == false)
            //{
            //    MsgClose();
            //    MSGHandler.DisplayMessage(MSGType.Warning, "Validate未通过，请先进行Validate！", null, null);
            //    return;
            //}

            DataSet dsOriginal = (DataSet)this._IExcelImporter.OriginalBSpread.DataSet;
            DataSet dsImport = (DataSet)this.bSpreadData.DataSet;
            //DataSet dsNormGroupRow = dsImport.Clone();
            dsImport.AcceptChanges();
            dsOriginal.EnforceConstraints = false;
            dsImport.EnforceConstraints = false;

            int ColumnLocation = 0;
            if (this.bSpreadData.ActiveSheet.Columns[1].Label.ToString() == "RESULT")
            {
                ColumnLocation = AUTO_COLUMN_COUNT;
            }

            var parentPUC = (MultiSPCModelingUC)this.basePageUCtrl;
            for (int i = 0; i < alSelectRows.Count; i++)
            {
                //string sConfigRawId = dsImport.Tables[0].Rows[i]["CHART_ID"].ToString();
                string editType = this.bSpreadData.ActiveSheet.GetText((int)alSelectRows[i], 1);
                //if (editType != "MODIFY")
                //{
                //    this.RemoveRuleAndOptionCache(sConfigRawId);
                //}

                if (editType == "NEW")
                {
                    MsgClose();
                    MSGHandler.DisplayMessage(MSGType.Warning, "Can not create a new SPC Model");
                    CommonUtility.FormActivate(this);
                    return;
                }
                else if (editType == "MODIFY")
                {
                    StringBuilder sbExpression = new StringBuilder();
                    int modifyRow = 0;
                    foreach (DictionaryEntry item in this._IExcelImporter.UniqueKeyColumn)
                    {
                        string sColumnName = item.Key.ToString();
                        int iColumn = (int)item.Value + ColumnLocation;
                        
                        string sUniqueKey = this.bSpreadData.ActiveSheet.GetText((int)alSelectRows[i], iColumn);
                        if (sbExpression.ToString() != "")
                        {
                            sbExpression.Append(" and ");
                        }
                        if (sUniqueKey == "")
                        {
                            sbExpression.Append(sColumnName + " is null OR " + sColumnName + "= ''");
                        }
                        else
                        {
                            if (sUniqueKey.Contains("'"))
                            {
                                sUniqueKey = sUniqueKey.Replace("'", "''");
                            }
                            sbExpression.Append(sColumnName + " = '" + sUniqueKey + "'");
                        }
                    }
                    DataRow[] drTemps = dsOriginal.Tables[0].Select(sbExpression.ToString());
                    if (drTemps.Length == 0)
                    {
                        MsgClose();
                        MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(MSG_KEY_INFO_IMPORT_SETTING_ERROR));
                        CommonUtility.FormActivate(this);
                        return;
                    }
                    else if (drTemps.Length > 1)
                    {
                        int NotSameCount = 0;
                        for (int drTempIndex = 0; drTempIndex < drTemps.Length; drTempIndex++)
                        {
                            bool bSame = true;
                            foreach (DictionaryEntry item in this._IExcelImporter.UniqueKeyColumn)
                            {
                                string sColumnName = item.Key.ToString();
                                int iColumn = (int)item.Value + ColumnLocation;
                                string sUniqueKey = this.bSpreadData.ActiveSheet.GetText((int)alSelectRows[i], iColumn);
                                if (drTemps[drTempIndex][sColumnName].ToString() != sUniqueKey)
                                {
                                    NotSameCount++;
                                    bSame = false;
                                    break;
                                }
                            }
                            if (bSame)
                            {
                                modifyRow = drTempIndex;
                            }
                        }
                        if (drTemps.Length != NotSameCount + 1)
                        {
                            MsgClose();
                            MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(MSG_KEY_INFO_IMPORT_SETTING_ERROR));
                            CommonUtility.FormActivate(this);
                            dsOriginal.Dispose();
                            dsImport.Dispose();
                            return;
                        }
                    }

                    foreach (DictionaryEntry item in this._IExcelImporter.DuplicateCheckColum)
                    {
                        string ColumnDataField = item.Key.ToString();
                        if (ColumnDataField.Equals("MEAN_UCL"))
                            ColumnDataField = COLUMN.UPPER_CONTROL;
                        else if (ColumnDataField.Equals("MEAN_LCL"))
                            ColumnDataField = COLUMN.LOWER_CONTROL;
                        else if (ColumnDataField.Equals("MEAN_CENTER"))
                            ColumnDataField = COLUMN.CENTER_LINE;

                        int ActiveColumnIndex = (int)item.Value;
                        if (this.bSpreadData.ActiveSheet.GetText((int)alSelectRows[i], ActiveColumnIndex + ColumnLocation) != "")
                        {
                            drTemps[modifyRow][ColumnDataField] = this.bSpreadData.ActiveSheet.GetText((int)alSelectRows[i], ActiveColumnIndex + ColumnLocation);
                        }
                        else
                        {
                            drTemps[modifyRow][ColumnDataField] = DBNull.Value;
                        }
                    }
                    drTemps[modifyRow]["MODIFY"] = "True";
                    //this._ImportModifyRowCount++;

                    //remove old rules&rule options
                    //parentPUC._dtRules.Select(string.Format("{0}='{1}'", COLUMN.MODEL_CONFIG_RAWID, sConfigRawId)).ToList().ForEach((x) =>
                    //{
                    //    parentPUC._dtRuleOpt.Select(string.Format("{0}='{1}'", COLUMN.MODEL_RULE_RAWID, x["RAWID"])).ToList().ForEach((y) =>
                    //    {
                    //        parentPUC._dtRuleOpt.Rows.Remove(y);
                    //    });
                    //    parentPUC._dtRules.Rows.Remove(x);
                    //});
                }
            }

            //merge new rules&rule options
            //parentPUC._dtRules.Merge(this._ruleData);
            //parentPUC._dtRuleOpt.Merge(this._ruleOptionData);

            MsgClose();
            CommonUtility.FormActivate(this);
            dsOriginal.Dispose();
            dsImport.Dispose();
            this._IExcelImporter.OriginalBSpread.Refresh();

            //this.DialogResult = DialogResult.OK;
            this.ClosePopup();
        }
        */

        private void bbtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void CheckedChanged(object sender, EventArgs e)
        {
            if (this.bbtnValidate.Enabled)
            {
                MsgShow(BasePageUCtrl.COMMON_MSG.Query_Data);
                this.RefreshSpread();
                MsgClose();
                CommonUtility.FormActivate(this);
            }
        }

        private void Select_ALL_Click(object sender, EventArgs e)
        {
            if (this.bSpreadData.ContextMenu.MenuItems["Select All"].Text == "Select All")
            {
                this.SelectAll(true);
            }
            else if (this.bSpreadData.ContextMenu.MenuItems["Select All"].Text == "UnSelect All")
            {
                this.SelectAll(false);
            }
        }

        private void bSpreadData_EnterCell(object sender, EnterCellEventArgs e)
        {
            this.bSpreadData.ActiveSheet.Cells[e.Row, e.Column].NoteStyle = NoteStyle.StickyNote;
            if (this.bSpreadData.ActiveSheet.Columns[e.Column].Label.ToString() == "IMPORT" || this.bSpreadData.ActiveSheet.Columns[e.Column].Label.ToString() == "RESULT")
            {

            }
            else
            {
                this.bSpreadData.ActiveSheet.Cells[e.Row, e.Column].ResetLocked();
            }
        }

        private void bSpreadData_LeaveCell(object sender, LeaveCellEventArgs e)
        {
            this.bSpreadData.ActiveSheet.Cells[e.Row, e.Column].NoteStyle = NoteStyle.PopupNote;
            int ColumnLocation = 0;
            if (this.bSpreadData.ActiveSheet.Columns[1].Label.ToString() == "RESULT")
            {
                ColumnLocation = AUTO_COLUMN_COUNT;
            }
            if (e.Column - ColumnLocation == this._ColIdx_ACTIVATION_YN || e.Column - ColumnLocation == this._ColIdx_INTERLOCK_YN)
            {
                if (this.bSpreadData.ActiveSheet.GetText(e.Row, e.Column).ToLower() == "true")
                {
                    this.bSpreadData.ActiveSheet.SetText(e.Row, e.Column, "True");
                }
                else if (this.bSpreadData.ActiveSheet.GetText(e.Row, e.Column).ToLower() == "false")
                {
                    this.bSpreadData.ActiveSheet.SetText(e.Row, e.Column, "False");
                }
            }
        }

        private void bSpreadData_CellClick(object sender, CellClickEventArgs e)
        {
            if (e.Column == 0)
            {
                if (e.ColumnHeader)
                {
                    FarPoint.Win.Spread.CellType.ICellType ct = this.bSpreadData.ActiveSheet.ColumnHeader.Cells[e.Row, e.Column].CellType;
                    if (ct is FarPoint.Win.Spread.CellType.CheckBoxCellType)
                    {
                        string sValue = this.bSpreadData.ActiveSheet.ColumnHeader.Cells[0, 0].Value.ToString();
                        if ((sValue.ToUpper().Equals(Definition.VARIABLE_TRUE)))
                        {
                            this.SelectAll(false);
                        }
                        else
                        {
                            this.SelectAll(true);
                        }
                    }
                }
                else if (e.Button == MouseButtons.Left)
                {
                    string sModify = this.bSpreadData.ActiveSheet.GetText(e.Row, e.Column + 1);
                    if (sModify == "MODIFY")
                    {
                        DataSet dsImport = (DataSet)this.bSpreadData.DataSet;
                        string sValue = string.Empty;
                        if (this.bSpreadData.ActiveSheet.Cells[e.Row, e.Column].Value != null)
                            sValue = this.bSpreadData.ActiveSheet.Cells[e.Row, e.Column].Value.ToString();
                        dsImport.Tables[0].Rows[e.Row]["MODIFY"] = sValue.ToUpper().Equals(Definition.VARIABLE_TRUE) ? false : true;
                    }
                }
            }
        }

        private void BuildOCAPShort(DataTable dt,int rowIndex)
        {
            DataRow row = dt.Rows[rowIndex];
            if (row != null)
            {              
                string newOcapInfos = row["OCAP_INFO"].ToString();

                if (string.IsNullOrEmpty(newOcapInfos) == false)
                {
                    StringBuilder sbOcap = new StringBuilder();

                    var arrOcapInfos = newOcapInfos.Split(new string[] { "],[" }, System.StringSplitOptions.RemoveEmptyEntries);
                    if (arrOcapInfos != null && arrOcapInfos.Length > 0)
                    {
                        for (int i = 0; i < arrOcapInfos.Length; i++)
                        {
                            string info = arrOcapInfos[i].Replace("[", "").Replace("]", "");
                            int iFirst = info.IndexOf(',');
                            if (iFirst < 0)
                                continue;

                            int iSecond = info.Substring(iFirst + 1, info.Length - iFirst - 1).IndexOf(',');
                            if (iSecond < 0)
                                continue;

                            if (i == 0)
                            {
                                sbOcap.AppendFormat("[{0}]", info.Substring(0, iFirst + iSecond + 1));
                            }
                            else
                            {
                                sbOcap.AppendFormat(",[{0}]", info.Substring(0, iFirst + iSecond + 1));
                            }
                        }
                    }
                    row["OCAP"] = sbOcap.ToString();
                }

            }         
        }

        private LinkedList GetRuleListByOCAPInfo(string ocapInfo)
        {
            //[RULE37,MA;AL,RULE_ORDER:1,ALARM_LEVEL:S,m:1;n:2]
            LinkedList llRules = new LinkedList();
            if (string.IsNullOrEmpty(ocapInfo) == false)
            {
                var arrOcapInfos = ocapInfo.Split(new string[] { "],[" }, System.StringSplitOptions.RemoveEmptyEntries);
                if (arrOcapInfos != null && arrOcapInfos.Length > 0)
                {
                    for (int i = 0; i < arrOcapInfos.Length; i++)
                    {
                        string info = arrOcapInfos[i].Replace("[", "").Replace("]", "");
                        var arrOptions = info.Split(',');
                        if (arrOptions != null && arrOptions.Length > 0)
                        {
                            string ruleName = arrOptions[0];
                            Dictionary<string, string> dict = new Dictionary<string, string>();
                            if (string.IsNullOrEmpty(ruleName) == false && ruleName.Contains("RULE"))
                            {
                                dict.Add(COLUMN.SPC_RULE_NO, ruleName.Replace("RULE", ""));
                                if (arrOptions.Length > 1)
                                    dict.Add(COLUMN.OCAP_LIST, arrOptions[1]);

                                if (arrOptions.Length > 2)
                                {
                                    for (int j = 2; j < arrOptions.Length; j++)
                                    {
                                        string sValue = arrOptions[j];
                                        var arrValue = sValue.Split(':');
                                        if (arrValue != null && arrValue.Length == 2)
                                        {
                                            dict.Add(arrValue[0], arrValue[1]);
                                        }
                                    }
                                }
                            }
                            llRules.Add(ruleName, dict);
                        }
                    }
                }
            }

            return llRules;
        }
        #endregion
    }
}
