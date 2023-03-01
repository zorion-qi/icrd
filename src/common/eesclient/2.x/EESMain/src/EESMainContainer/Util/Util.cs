using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Threading;
using System.Windows.Forms;
namespace EESMainContainer
{
    public class Util
    {
        public bool SpreadMoveUp(FarPoint.Win.Spread.FpSpread spread)
        {
            if (spread.ActiveSheet.RowCount > 0 && spread.ActiveSheet.ActiveRowIndex > 0)
            {
                ArrayList arrFrom = new ArrayList();
                ArrayList arrTo = new ArrayList();

                int iRow = spread.ActiveSheet.ActiveRowIndex;
                for (int i = 0; i < spread.ActiveSheet.ColumnCount; i++)
                {
                    if(spread.ActiveSheet.Cells[iRow,i].CellType is FarPoint.Win.Spread.CellType.GeneralCellType)
                    {
                        FarPoint.Win.Spread.CellType.GeneralCellType cellType = (FarPoint.Win.Spread.CellType.GeneralCellType)spread.ActiveSheet.Cells[iRow, i].CellType;
                         arrFrom.Add(cellType.BackgroundImage);
                    }
                    else
                        arrFrom.Add(spread.ActiveSheet.GetValue(iRow, i));
                }

                for (int i = 0; i < spread.ActiveSheet.ColumnCount; i++)
                {
                    if (spread.ActiveSheet.Cells[iRow-1, i].CellType is FarPoint.Win.Spread.CellType.GeneralCellType)
                    {
                        FarPoint.Win.Spread.CellType.GeneralCellType cellType = (FarPoint.Win.Spread.CellType.GeneralCellType)spread.ActiveSheet.Cells[iRow-1, i].CellType;
                        arrTo.Add(cellType.BackgroundImage);
                    }
                    else
                        arrTo.Add(spread.ActiveSheet.GetValue(iRow - 1, i));

                    if (arrFrom[i] is FarPoint.Win.Picture)
                    {
                        FarPoint.Win.Picture image = (FarPoint.Win.Picture)arrFrom[i];
                        FarPoint.Win.Spread.CellType.GeneralCellType cellType = new FarPoint.Win.Spread.CellType.GeneralCellType();

                        cellType.BackgroundImage = image;
                        spread.ActiveSheet.Cells[iRow - 1, i].CellType = cellType;
                    }
                    else
                        spread.ActiveSheet.SetValue(iRow - 1, i, arrFrom[i]);
                }

                for (int i = 0; i < spread.ActiveSheet.ColumnCount; i++)
                {

                    if (arrTo[i] is FarPoint.Win.Picture)
                    {
                        FarPoint.Win.Picture image = (FarPoint.Win.Picture)arrTo[i];
                        FarPoint.Win.Spread.CellType.GeneralCellType cellType = new FarPoint.Win.Spread.CellType.GeneralCellType();

                        cellType.BackgroundImage = image;
                        spread.ActiveSheet.Cells[iRow , i].CellType = cellType;
                    }
                    else
                        spread.ActiveSheet.SetValue(iRow, i, arrTo[i]);
                }
                spread.ActiveSheet.ActiveRowIndex = iRow - 1;

                spread.ActiveSheet.Models.Selection.ClearSelection();
                spread.ActiveSheet.Models.Selection.AddSelection(iRow - 1,0,1,spread.ActiveSheet.ColumnCount-1);

                return true;
            }
            return false;
        }
        public bool SpreadMoveDown(FarPoint.Win.Spread.FpSpread spread)
        {
            if (spread.ActiveSheet.RowCount > 1 && spread.ActiveSheet.ActiveRowIndex <spread.ActiveSheet.RowCount-1 )
            {
                ArrayList arrFrom = new ArrayList();
                ArrayList arrTo = new ArrayList();

                int iRow = spread.ActiveSheet.ActiveRowIndex;
                for (int i = 0; i < spread.ActiveSheet.ColumnCount; i++)
                {
                    if (spread.ActiveSheet.Cells[iRow, i].CellType is FarPoint.Win.Spread.CellType.GeneralCellType)
                    {
                        FarPoint.Win.Spread.CellType.GeneralCellType cellType = (FarPoint.Win.Spread.CellType.GeneralCellType)spread.ActiveSheet.Cells[iRow, i].CellType;
                        arrFrom.Add(cellType.BackgroundImage);
                    }
                    else
                        arrFrom.Add(spread.ActiveSheet.GetValue(iRow, i));
                }

                for (int i = 0; i < spread.ActiveSheet.ColumnCount; i++)
                {

                    if (spread.ActiveSheet.Cells[iRow + 1, i].CellType is FarPoint.Win.Spread.CellType.GeneralCellType)
                    {
                        FarPoint.Win.Spread.CellType.GeneralCellType cellType = (FarPoint.Win.Spread.CellType.GeneralCellType)spread.ActiveSheet.Cells[iRow + 1, i].CellType;
                        arrTo.Add(cellType.BackgroundImage);
                    }
                    else
                        arrTo.Add(spread.ActiveSheet.GetValue(iRow + 1, i));

                    if (arrFrom[i] is FarPoint.Win.Picture)
                    {
                        FarPoint.Win.Picture image = (FarPoint.Win.Picture)arrFrom[i];
                        FarPoint.Win.Spread.CellType.GeneralCellType cellType = new FarPoint.Win.Spread.CellType.GeneralCellType();

                        cellType.BackgroundImage = image;
                        spread.ActiveSheet.Cells[iRow + 1, i].CellType = cellType;
                    }
                    else
                        spread.ActiveSheet.SetValue(iRow + 1, i, arrFrom[i]);
                }

                for (int i = 0; i < spread.ActiveSheet.ColumnCount; i++)
                {

                    if (arrTo[i] is FarPoint.Win.Picture)
                    {
                        FarPoint.Win.Picture image = (FarPoint.Win.Picture)arrTo[i];
                        FarPoint.Win.Spread.CellType.GeneralCellType cellType = new FarPoint.Win.Spread.CellType.GeneralCellType();

                        cellType.BackgroundImage = image;
                        spread.ActiveSheet.Cells[iRow, i].CellType = cellType;
                    }
                    else
                        spread.ActiveSheet.SetValue(iRow, i, arrTo[i]);
                }
                spread.ActiveSheet.ActiveRowIndex = iRow + 1;

                spread.ActiveSheet.Models.Selection.ClearSelection();
                spread.ActiveSheet.Models.Selection.AddSelection(iRow + 1, 0, 1, spread.ActiveSheet.ColumnCount - 1);

                return true;

            }
            return false;
            
        }
        public int SpreadSearch(FarPoint.Win.Spread.FpSpread spread, int col, string data)
        {
            int iCol=-1;
            int iRow = -1;
            spread.Search(0, data, true, true, false, false, 0, col, ref iRow, ref iCol);
            if (iRow >= 0)
                return iRow;
            else
                return -1;
        }
        public bool IsApplicationRun(string applicationName)
        {
            System.Diagnostics.Process[] myProc = System.Diagnostics.Process.GetProcessesByName(applicationName);
            // 여기서 Mulpumi는 프로젝트 속성의 프로젝트 이름

            if (myProc.Length < 2)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

    }
}
