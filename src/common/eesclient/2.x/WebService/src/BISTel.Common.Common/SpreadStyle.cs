using System;
using BISTel.PeakPerformance.Client.BISTelControl;

namespace BISTel.Common.Common
{
    public class SpreadStyle    
    {        
        public SpreadStyle()
        {
        }
        
        public static void SetColumnWidth(BSpread spread)
        {
            int iColCount = spread.ActiveSheet.ColumnCount;

            for (int iCol = 0; iCol < iColCount; iCol++)
            {
                if (spread.ActiveSheet.ColumnHeader.Columns[iCol].Visible == false) continue;

                var t4 = spread.ActiveSheet.ColumnHeader.Columns[iCol].Label;
                var t5 = spread.ActiveSheet.Columns[iCol].Label;

                float fColHeaderWidth = spread.ActiveSheet.ColumnHeader.Columns[iCol].GetPreferredWidth();
                float fColWidth = spread.ActiveSheet.GetPreferredColumnWidth(iCol, false, false, false);//.Columns[iCol].GetPreferredWidth();

                spread.ActiveSheet.Columns[iCol].Width = fColHeaderWidth > fColWidth
                                                             ? Convert.ToInt32(fColHeaderWidth + 5)
                                                             : Convert.ToInt32(fColWidth + 5);
            }
        }
        public static void GetComboBoxCellTypeByText(FarPoint.Win.Spread.Cell cell, string[] itemData, string[] items, string selectText)
        {
            FarPoint.Win.Spread.CellType.ComboBoxCellType celltype = new FarPoint.Win.Spread.CellType.ComboBoxCellType();
            cell.Value = null;

            if (items.Length > 0)
            {
                celltype.ItemData = itemData;
                celltype.Items = items;
                celltype.EditorValue = FarPoint.Win.Spread.CellType.EditorValue.ItemData;

                cell.CellType = celltype;

                if (selectText.Length > 0)
                {
                    bool isExist = false;
                    for (int i = 0; i < items.Length; i++)
                    {
                        if (items.GetValue(i).ToString() == selectText)
                        {
                            isExist = true;
                            break;
                        }
                    }

                    cell.Text = isExist ? selectText : items[0];
                }
                //else
                //    cell.Text = items[0];
            }
            else
                cell.CellType = celltype;
        }
        public static void GetComboBoxCellTypeByValue(FarPoint.Win.Spread.Cell cell, string[] itemData, string[] items, string selectValue)
        {
            FarPoint.Win.Spread.CellType.ComboBoxCellType celltype = new FarPoint.Win.Spread.CellType.ComboBoxCellType();
            cell.Value = null;

            if (items.Length > 0)
            {
                celltype.ItemData = itemData;
                celltype.Items = items;
                celltype.EditorValue = FarPoint.Win.Spread.CellType.EditorValue.ItemData;

                cell.CellType = celltype;

                if (selectValue.Length > 0)
                {
                    bool isExist = false;
                    for (int i = 0; i < items.Length; i++)
                    {
                        if (itemData.GetValue(i).ToString() == selectValue)
                        {
                            isExist = true;
                            break;
                        }
                    }

                    cell.Value = isExist ? selectValue : itemData[0];
                }
                else
                    cell.Value = itemData[0];
            }
            else
                cell.CellType = celltype;
        }
    }
}
