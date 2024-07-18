using BISTel.PeakPerformance.Client.BISTelControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BISTel.eSPC.Custom.Page.Common.Controls
{
    public partial class FilterBoxCustom : FilterBox
    {
        private BSpread _spread;
        private int columnNumber;

        public FilterBoxCustom(BSpread spread, int columnNumber) : base(spread, columnNumber)
        {
            InitializeComponent();
            _spread = spread;
            this.columnNumber = columnNumber;
        }

        internal void StartFilter()
        {
            if (strCommandType.Contains("String"))
                FilterString();
            else if (strCommandType.Contains("Number"))
                FilterNumber();
            else if (strCommandType.Contains("DateTime"))
                FilterString();
            else if (strCommandType.Contains("CheckBox"))
                FilterCheckBox();
        }

        private void FilterString()
        {
            int rowCount = _spread.ActiveSheet.RowCount; //Row Count of BSpread.

            for (int a = 0; a < _spread.ActiveSheet.RowCount; a++)
            {
                bool isContain = false;// true if the row has what Filter wants
                string cellValue = (_spread.ActiveSheet.Cells[a, columnNumber].Value + "").Trim();

                if (commandType == NewFilterCommandType.String_Has_And || commandType == NewFilterCommandType.String_Has_Not || commandType == NewFilterCommandType.String_NotStartBy || commandType == NewFilterCommandType.String_NotEndBy)
                {
                    isContain = true;
                    for (int b = 0; b < insertedSearchKeyword.Count; b++)
                    {
                        if (commandType == NewFilterCommandType.String_Has_And)
                            isContain = cellValue.Contains(insertedSearchKeyword[b]);
                        else if (commandType == NewFilterCommandType.String_Has_Not)
                            isContain = !cellValue.Contains(insertedSearchKeyword[b]);
                        else if (commandType == NewFilterCommandType.String_NotStartBy)
                            isContain = !cellValue.StartsWith(insertedSearchKeyword[b]);
                        else if (commandType == NewFilterCommandType.String_NotEndBy)
                            isContain = !cellValue.EndsWith(insertedSearchKeyword[b]);

                        if (isContain == false)
                            break;
                    }
                }
                else
                {
                    for (int b = 0; b < insertedSearchKeyword.Count; b++)
                    {
                        if (commandType == NewFilterCommandType.String_Has_Or)
                            isContain = cellValue.Contains(insertedSearchKeyword[b]);
                        else if (commandType == NewFilterCommandType.String_StartBy)
                            isContain = cellValue.StartsWith(insertedSearchKeyword[b]);
                        else if (commandType == NewFilterCommandType.String_EndBy)
                            isContain = cellValue.EndsWith(insertedSearchKeyword[b]);

                        if (isContain == true)
                            break;
                    }

                }
                //if value of row does not have what Filter wants, Hide the row
                if (isContain == false)
                    _spread.ActiveSheet.Rows[a].Visible = false;
            }
        }

        private void FilterNumber()
        {
            int rowCount = _spread.ActiveSheet.RowCount; //Row Count of BSpread.
                                                         //Start Check if a row has value 
            for (int a = 0; a < _spread.ActiveSheet.RowCount; a++)
            {
                bool isContain = false;// true if the row has what Filter wants
                if ((_spread.ActiveSheet.Cells[a, columnNumber].Value + "").Trim() != "")
                {
                    double cellValue = Convert.ToDouble(_spread.ActiveSheet.Cells[a, columnNumber].Value + "");
                    //Check If the value of Row is what Filter wants.
                    for (int b = 0; b < insertedSearchKeyword.Count; b++)
                    {
                        //If value of row is what Filter wants, get True and stop
                        if (commandType == NewFilterCommandType.Number_Equal)
                            isContain = (cellValue == Convert.ToDouble(insertedSearchKeyword[b]));
                        else if (commandType == NewFilterCommandType.Number_Greater)
                            isContain = (cellValue > Convert.ToDouble(insertedSearchKeyword[b]));
                        else if (commandType == NewFilterCommandType.Number_GreaterEqual)
                            isContain = (cellValue >= Convert.ToDouble(insertedSearchKeyword[b]));
                        else if (commandType == NewFilterCommandType.Number_Less)
                            isContain = (cellValue < Convert.ToDouble(insertedSearchKeyword[b]));
                        else if (commandType == NewFilterCommandType.Number_LessEqual)
                            isContain = (cellValue <= Convert.ToDouble(insertedSearchKeyword[b]));
                        else if (commandType == NewFilterCommandType.Number_Between)
                            isContain = (cellValue >= Convert.ToDouble(insertedSearchKeyword[b]) && cellValue <= Convert.ToDouble(insertedSearchKeyword[++b]));

                        if (isContain)
                            break;
                    }
                }

                //if value of row does not have what Filter wants, Hide the row
                if (isContain == false)
                    _spread.ActiveSheet.Rows[a].Visible = false;
            }
        }

        //private void FilterDateTime()
        //{
        //    int rowCount = _spread.ActiveSheet.RowCount; //Row Count of BSpread.
        //    //Start Check if a row has value 
        //    for (int a = 0; a < _spread.ActiveSheet.RowCount; a++)
        //    {
        //        bool isContain = false;// true if the row has what Filter wants
        //        if ((_spread.ActiveSheet.Cells[a, columnNumber].Value + "").Trim() != "")
        //        {
        //            DateTime cellValue = GetDateTime(_spread.ActiveSheet.Cells[a, columnNumber].Value.ToString());

        //            if (commandType == NewFilterCommandType.DateTime_After)
        //                isContain = DateTime.Compare(cellValue, GetDateTime(insertedSearchKeyword[0])) >= 0;
        //            else if (commandType == NewFilterCommandType.DateTime_Before)
        //                isContain = DateTime.Compare(cellValue, GetDateTime(insertedSearchKeyword[0])) <= 0;
        //            else if (commandType == NewFilterCommandType.DateTime_Between)
        //                isContain = DateTime.Compare(cellValue, GetDateTime(insertedSearchKeyword[0])) >= 0 && DateTime.Compare(cellValue, GetDateTime(insertedSearchKeyword[1])) <= 0;
        //        }
        //        //if value of row does not have what Filter wants, Hide the row
        //        if (isContain == false)
        //            _spread.ActiveSheet.Rows[a].Visible = false;
        //    }
        //}

        private void FilterCheckBox()
        {
            int rowCount = _spread.ActiveSheet.RowCount; //Row Count of BSpread.
            //Start Check if a row has value 
            for (int a = 0; a < _spread.ActiveSheet.RowCount; a++)
            {
                bool isEqual = Convert.ToBoolean(_spread.ActiveSheet.Cells[a, columnNumber].Value) == Convert.ToBoolean(insertedSearchKeyword[0]);
                if (isEqual == false)
                    _spread.ActiveSheet.Rows[a].Visible = false;
            }
        }

    }
}
