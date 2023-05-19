using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using FarPoint.Win.Spread;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BISTel.eSPC.Custom.Condition.Controls
{
    public partial class BSpreadUtil : UserControl
    {
        private string _keyName = string.Empty;
        public string KeyName
        {
            get { return _keyName; }
            set { _keyName = value; }
        }


        public BSpreadUtil()
        {
            InitializeComponent();
        }

        public void BindData(DataSet ds)
        {
            this.bSpread1.ClearHead();
            this.bSpread1.ClearData();

            if (DataUtil.IsNullOrEmptyDataSet(ds))
                return;


            DataTable dt = ds.Tables[0];
            this.bSpread1.AddHead(0, Definition.COL_SELECT, Definition.COL_SELECT, 50, 50, null, null, null, ColumnAttribute.Null, ColumnType.CheckBox, null, null, null, false, true);
            for (int i = 1; i < dt.Columns.Count; i++)
            {
                string colName = dt.Columns[i].ColumnName;
                this.bSpread1.AddHead(i, colName, colName, 120, 200, null, null, null, ColumnAttribute.Null, ColumnType.String, null, null, null, false, true);
            }
            this.bSpread1.AddHeadComplete();

            this.bSpread1.DataSource = ds;
        }

        public void SetLockedByColumn(bool locked, int iCol)
        {
            this.bSpread1.ActiveSheet.Columns[iCol].Locked = locked;
        }

        public void SetLocked(bool locked, ArrayList lockedColumns = null)
        {
            if (lockedColumns == null)
            {
                this.bSpread1.ActiveSheet.Columns[1, this.bSpread1.ActiveSheet.ColumnCount - 1].Locked = locked;
            }
            else
            {
                foreach (var item in lockedColumns)
                {
                    if (int.TryParse(item.ToString(), out int iCol))
                    {
                        this.bSpread1.ActiveSheet.Columns[iCol].Locked = locked;
                    }
                }
            }
        }

        public string GetSelectedColumnText(int col, string splitChar = ";")
        {
            string chartIds = string.Empty;
            for (int i = 0; i < this.bSpread1.ActiveSheet.RowCount; i++)
            {
                if (bool.TryParse(this.bSpread1.ActiveSheet.GetText(i, 0), out bool isChecked))
                {
                    if(isChecked)
                    {
                        string colText = this.bSpread1.ActiveSheet.GetText(i, col);
                        if (string.IsNullOrEmpty(chartIds))
                            chartIds = colText;
                        else
                            chartIds += splitChar + colText;
                    }
                }
            }

            return chartIds;
        }

        public void SetSelectedByIds(int col, string selectedIds, char splitChar = ';')
        {
            var arrSelected = selectedIds.Split(splitChar);
            if (arrSelected.Length == 0)
                return;

            for (int i = 0; i < this.bSpread1.ActiveSheet.RowCount; i++)
            {
                foreach (string sId in arrSelected)
                {
                    if (this.bSpread1.ActiveSheet.GetText(i, col) == sId)
                    {
                        this.bSpread1.ActiveSheet.SetValue(i, 0, true);
                    }
                }
            }
        }

        public void bSpread_CellClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Left && e.Column == 0)
                {
                    var selectRange = this.bSpread1.ActiveSheet.GetSelection(0);
                    if (selectRange == null)
                        return;
                    bool bChecked = Convert.ToBoolean(this.bSpread1.GetCellValue(e.Row, e.Column)) == true;
                    ArrayList selectCheckedIds = new ArrayList(), selectUnCheckedIds = new ArrayList();
                    for (int j = 0; j < selectRange.RowCount; j++)
                    {
                        int idxRow = selectRange.Row + j;
                        if (e.Row != idxRow)
                            this.bSpread1.ActiveSheet.Cells[idxRow, e.Column].Value = !bChecked;
                    }
                }
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Error, ex.Message, null, null, true);
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }
    }
}
