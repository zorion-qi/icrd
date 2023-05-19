using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Report
{
    public class ProcessCapabilityDataCall : DataBase
    {
        public ProcessCapabilityDataCall()
            : base("ESPC_CUSTOM")
        {
        }

        public ProcessCapabilityDataCall(string dbName)
            : base("ESPC_CUSTOM")
        {
        }

        public virtual DataSet GetOperationID(byte[] baData)
        {
            DataSet ds = new DataSet();
            DataSet dstemp = new DataSet();
            string strSQL = string.Empty;
            string strWhere = string.Empty;
            Common.CommonData commondata = new Common.CommonData();
            int DescriptionCount = 0;

            try
            {
                LinkedList llstData = new LinkedList();
                LinkedList llstCondition = new LinkedList();
                llstData.SetSerialData(baData);

                dstemp = commondata.GetTableSchemaInfo("OPERATION_ID");

                //table이 없을 때
                if (dstemp.Tables[0].Rows.Count == 0)
                {
                    strSQL = @" SELECT '' AS OPERATION_ID
                                     , '' AS DESCRIPTION  
                                  FROM DUAL ";
                    ds = base.Query(strSQL);
                }
                else
                {
                    foreach (DataRow dr in dstemp.Tables[0].Rows)
                    {
                        if (dr["COLUMN_NAME"].ToString() == Definition.DynamicCondition_Condition_key.CODE_DESCRIPTION)
                        {
                            DescriptionCount++;
                        }
                    }
                    //table도 있고 description column도 있을 때
                    if (DescriptionCount > 0)
                    {
                        if (llstData[Definition.DynamicCondition_Condition_key.OPERATION_TYPE] != null)
                        {
                            llstCondition.Add("vOPERATION_TYPE", llstData[Definition.DynamicCondition_Condition_key.OPERATION_TYPE].ToString());
                            strWhere = " AND OPERATION_TYPE = :vOPERATION_TYPE";
                        }

                        if (llstData[Definition.DynamicCondition_Condition_key.OPERATION_ID] != null)
                        {
                            llstCondition.Add("vOPERATION_ID", llstData[Definition.DynamicCondition_Condition_key.OPERATION_ID].ToString());
                            strWhere = " AND OPERATION_ID = :vOPERATION_ID";
                        }

                        if (llstData.Contains(Definition.CONDITION_KEY_SEARCH_OPERATION_ID))
                        {
                            string sOperationID = llstData[Definition.CONDITION_KEY_SEARCH_OPERATION_ID].ToString();
                            strWhere += string.Format(" AND (OPERATION_ID LIKE '%{0}%' OR DESCRIPTION LIKE '%{1}%')", sOperationID, sOperationID);
                        }


                        strSQL =
                            @" SELECT OPERATION_ID
                                    , OPERATION_ID||' '||DESCRIPTION AS DESCRIPTION
                                 FROM OPERATION_ID
                                WHERE 1=1
                                {0}
                            ORDER BY OPERATION_ID ";

                        ds = base.Query(string.Format(strSQL, strWhere), llstCondition);
                    }
                    //table은 있는데 description column 없을 때
                    else
                    {
                        if (llstData[Definition.DynamicCondition_Condition_key.OPERATION_TYPE] != null)
                        {
                            llstCondition.Add("vOPERATION_TYPE", llstData[Definition.DynamicCondition_Condition_key.OPERATION_TYPE].ToString());
                            strWhere = " AND OPERATION_TYPE = :vOPERATION_TYPE";
                        }

                        if (llstData[Definition.DynamicCondition_Condition_key.OPERATION_ID] != null)
                        {
                            llstCondition.Add("vOPERATION_ID", llstData[Definition.DynamicCondition_Condition_key.OPERATION_ID].ToString());
                            strWhere = " AND OPERATION_ID = :vOPERATION_ID";
                        }

                        if (llstData.Contains(Definition.CONDITION_KEY_SEARCH_OPERATION_ID))
                        {
                            string sOperationID = llstData[Definition.CONDITION_KEY_SEARCH_OPERATION_ID].ToString();
                            strWhere += string.Format(" AND (OPERATION_ID like '%{0}%' or DESCRIPTION like '%{1}%')", sOperationID, sOperationID);
                        }

                        strSQL = @" SELECT OPERATION_ID
                                         , OPERATION_ID||' '||'-'  AS DESCRIPTION
                                      FROM OPERATION_ID
                                     WHERE 1=1
                                       {0}
                                 ORDER BY OPERATION_ID ";

                        ds = base.Query(string.Format(strSQL, strWhere), llstCondition);
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

    }
}
