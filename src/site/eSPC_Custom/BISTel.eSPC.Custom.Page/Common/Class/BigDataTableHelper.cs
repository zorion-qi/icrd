using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace BISTel.eSPC.Custom.Page.Common.Class
{
    public class BigDataTableHelper
    {
        private const int PAGE_SIZE = 10000;
        public static DataSet SplitDataTableByColumnName(DataTable dtOriginal, string colName, bool bPager = false)
        {
            DataSet dsResult = new DataSet();

            if (dtOriginal.Columns.Contains(colName))
            {
                DataTable disinctTemp = dtOriginal.DefaultView.ToTable(true, new string[] { colName });
                foreach (DataRow row in disinctTemp.Rows)
                {
                    DataTable dtNew = dtOriginal.Select(string.Format("{0}='{1}'", colName, row[colName])).CopyToDataTable();
                    int rowCount = dtNew.Rows.Count;
                    if (bPager && dtNew.Rows.Count > PAGE_SIZE)
                    {
                        int tableNum = rowCount / PAGE_SIZE;
                        int remainder = rowCount % PAGE_SIZE;

                        DataTable[] tableSlice = new DataTable[tableNum];        
                        for (int i = 0; i < tableNum; i++)
                        {
                            tableSlice[i] = new DataTable();
                            foreach (DataColumn dc in dtOriginal.Columns)
                            {
                                tableSlice[i].Columns.Add(dc.ColumnName, dc.DataType);
                            }
                        }

                        for (int j = 0; j < tableNum; j++)
                        {
                            int pageNum = 0;
                            if (j != tableNum - 1)
                            {
                                for (int k = j * PAGE_SIZE; k < ((j + 1) * PAGE_SIZE); k++)
                                {
                                    tableSlice[j].ImportRow(dtOriginal.Rows[k]);
                                    pageNum = k;
                                }
                            }
                            else
                            {
                                for (int k = j * PAGE_SIZE; k < ((j + 1) * PAGE_SIZE + remainder); k++)
                                {
                                    tableSlice[j].ImportRow(dtOriginal.Rows[k]);
                                    pageNum = k;
                                }
                            }
                            tableSlice[j].TableName = string.Format("{0}_{1}={2}_{3}", dtOriginal.TableName, colName, row[colName], pageNum);
                        }
                        dsResult.Tables.AddRange(tableSlice);
                    }
                    else
                    {
                        dtNew.TableName = string.Format("{0}_{1}={2}_{3}", dtOriginal.TableName, colName, row[colName], rowCount);
                        dsResult.Tables.Add(dtNew);
                    }
                }
            }
            else
            {
                dsResult.Tables.Add(dtOriginal);
            }

            return dsResult;
        }
    }
}
