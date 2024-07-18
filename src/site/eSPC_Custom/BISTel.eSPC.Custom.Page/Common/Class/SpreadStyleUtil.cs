using BISTel.Common.Common;
using BISTel.PeakPerformance.Client.BISTelControl;
using FarPoint.Win.Spread;
using FarPoint.Win.Spread.CellType;
using FarPoint.Win.Spread.DrawingSpace;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Page.Common.Class
{
    public class SpreadStyleUtil
    {

        public partial class SpreadComboCheckBoxList : BCheckCombo, IEmbeddedControlSupport
        {

            public int RowIndex { get; set; }

            //public SpreadComboCheckBoxList()
            //{
            //    InitializeComponent();
            //}

            public void ControlPaint(Graphics g, Rectangle r, Appearance appearance, object value, bool isSelected, bool isLocked,
                float zoomFactor)
            {
                appearance.ShowActive = true;
                appearance.DrawPrimaryButton = true;
                g.SetClip(r, CombineMode.Intersect);
            }

            private Moving _moving = Moving.None;
            private Sizing _sizing = Sizing.None;
            private const ChildActivationPolicy Activation = ChildActivationPolicy.Click;

            public virtual ChildActivationPolicy ActivationPolicy
            {
                get
                {
                    return Activation;
                }
                set
                {
                }
            }
            public virtual Moving CanMove
            {
                get
                {
                    return _moving;
                }
                set
                {
                    _moving = value;
                }
            }
            public virtual Sizing CanSize
            {
                get
                {
                    return _sizing;
                }
                set
                {
                    _sizing = value;
                }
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
        public static ComboBoxCellType GetComboBoxCellTypeByValue(FarPoint.Win.Spread.Cell cell, string[] itemData, string[] items, string selectValue)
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

            return celltype;
        }

        //public static void GetComboCheckBoxCellTypeByText(BSpread bSpread, string[] itemData, string[] items, string selectText)
        //{
        //    ComboBoxCellType comboBoxCellType = new ComboBoxCellType();
        //    comboBoxCellType.
        //    cell.Value = null;
        //    if (items.Length != 0)
        //    {
        //        comboBoxCellType.ItemData = itemData;
        //        comboBoxCellType.Items = items;
        //        comboBoxCellType.EditorValue = EditorValue.ItemData;
        //        cell.CellType = comboBoxCellType;
        //        if (selectText.Length <= 0)
        //        {
        //            return;
        //        }

        //        bool flag = false;
        //        for (int i = 0; i < items.Length; i++)
        //        {
        //            if (items.GetValue(i).ToString() == selectText)
        //            {
        //                flag = true;
        //                break;
        //            }
        //        }

        //        cell.Text = (flag ? selectText : items[0]);
        //    }
        //    else
        //    {
        //        cell.CellType = comboBoxCellType;
        //    }
        //}
    }
}
