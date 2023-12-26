using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using FarPoint.Win.Spread;
using BISTel.PeakPerformance.Client.BISTelControl;
using System.Text.RegularExpressions;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System.Data;
using BISTel.eSPC.Common;

namespace BISTel.eSPC.Custom.Page.Common
{
    public class IExcelImporter
    {
        #region :Field

        public BSpread OriginalBSpread = new BSpread(); //Original DataSet
        public Hashtable UniqueKeyColumn = new Hashtable(); //Unique Key Column Information, Key = Column DataField,Value = Column Index.
        public Hashtable DuplicateCheckColum = new Hashtable();//Duplicate Key Column Information, Key = Column DataField,Value = Column Index.

        public List<DetailColumnInformaion> ColumnInformation = new List<DetailColumnInformaion>();
        #endregion

        private const string MSG_KEY_INFO_COLUMNS_DO_NOT_MATCH = "Columns do not match.";

        public struct DetailColumnInformaion
        {
            public string ColumnName;//Column DataField
            public int ColumnIndex; //Column Index
            public ImportColumnType ImportColumnType; //Column Type
            public bool    NullCheck; //If value is true, Null values can not be entered.
            public Regex RegexString; //If value is null, Regex is not checked.
            public double? MIN; //If value is null, Min is not checked.
            public double? MAX; // If value is null, Max is not checked.
            public ArrayList InputList; //If value is null, InputList is not checked.
            public char? SplitInputList;
            public float ColumnWidth;

            public void InitDetailColumnInformation()
            {
                this.ColumnName = string.Empty;
                this.ColumnIndex = -1;
                this.ImportColumnType = IExcelImporter.ImportColumnType.Null;
                this.NullCheck = false;
                this.RegexString = null;
                this.MIN = null;
                this.MAX = null;
                this.InputList = null;
                this.SplitInputList = null;
                this.ColumnWidth = 0;
            }            
        }

        public enum ImportColumnType
        {
            Null = 0, // All values can be entered.
            Int = 1, // Set the MIN and MAX values is possible.
            Double = 2, // Set the MIN and MAX values is possible.
            String = 3, // Set the regex is possible
            CheckBox = 4 //input only true, flase, and null value.
        }

        public Hashtable MakeColumnKey(BSpread bsprTemp, Hashtable htColumnList)
        {
            Hashtable htReturn = new Hashtable();
            StringBuilder sbKey = new StringBuilder();
            bsprTemp.SetFilterVisible(false);
            string sText = string.Empty;
            for (int rowIndex = 0; rowIndex < bsprTemp.ActiveSheet.RowCount; rowIndex++)
            {
                sbKey.Remove(0, sbKey.Length);
                foreach (DictionaryEntry item in htColumnList)
                {
                    if (bsprTemp.ActiveSheet.Columns[(int)item.Value].DataField == (string)item.Key)
                    {
                        sbKey.AppendFormat("{0}=", (string)item.Key);
                        sText = bsprTemp.ActiveSheet.GetText(rowIndex, (int)item.Value);
                        if (bsprTemp.ActiveSheet.Columns[(int)item.Value].CellType.GetType().ToString() == "FarPoint.Win.Spread.CellType.CheckBoxCellType")
                        {
                            if (sText == "" || sText.ToUpper() == "FALSE")
                            {
                                sbKey.Append("False");
                            }
                            else if (sText.ToUpper() == "TRUE")
                            {
                                sbKey.Append("True");
                            }
                        }
                        else
                        {
                            sbKey.Append(sText);
                        }
                        sbKey.Append("^");
                    }
                    else
                    {
                        //MSGHandler.DisplayMessage(MSGType.Warning, MSGHandler.GetMessage(MSG_KEY_INFO_COLUMNS_DO_NOT_MATCH));                        
                        htReturn.Clear();
                        return htReturn;
                        throw new Exception(MSGHandler.GetMessage(MSG_KEY_INFO_COLUMNS_DO_NOT_MATCH));
                    }
                }
                if (htReturn.ContainsKey(sbKey.ToString()))
                {
                    htReturn[sbKey.ToString()] = htReturn[sbKey.ToString()].ToString() + "^" + rowIndex;
                }
                else
                {
                    htReturn.Add(sbKey.ToString(), rowIndex);
                }
            }
            return htReturn;
        }

        public Hashtable MakeDataRows(BSpread bsprTemp, Hashtable htColumnList)
        {
            Hashtable htReturn = new Hashtable();
            bsprTemp.SetFilterVisible(false);

            DataTable dtTemp = new DataTable();
            foreach (DictionaryEntry item in htColumnList)
            {
                dtTemp.Columns.Add((string)item.Key);
            }

            string sText = string.Empty;
            for (int rowIndex = 0; rowIndex < bsprTemp.ActiveSheet.RowCount; rowIndex++)
            {
                DataRow row = dtTemp.NewRow();
                foreach (DictionaryEntry item in htColumnList)
                {
                    if (bsprTemp.ActiveSheet.Columns[(int)item.Value].DataField == (string)item.Key)
                    {
                        sText = bsprTemp.ActiveSheet.GetText(rowIndex, (int)item.Value);
                        row[(string)item.Key] = sText;
                    }
                }
                htReturn.Add(rowIndex, row);
            }
            return htReturn;
        }
    }
}
