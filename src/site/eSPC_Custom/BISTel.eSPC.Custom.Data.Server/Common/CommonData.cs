using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Common
{
    public class CommonData : DataBase
    {
        public CommonData()
            : base("ESPC_CUSTOM")
        {
        }

        public CommonData(string dbName)
            : base("ESPC_CUSTOM")
        {
        }

        public virtual void GetPreConnection()
        {
            this.Query("SELECT 1 FROM DUAL");
        }


        private const string SQL_QUERY_CODE_DATA =
            @"  SELECT RAWID
                     , CATEGORY
                     , CODE
                     , NAME
                     , USE_YN
                     , DESCRIPTION
                     , DEFAULT_COL
                  FROM CODE_MST_PP
                 WHERE CATEGORY = :vCATEGORY ";

        public DataSet QueryCodeData(byte[] baData)
        {
            DataSet ds = new DataSet();
            try
            {
                LinkedList llstData = new LinkedList();

                LinkedList llstCondition = new LinkedList();
                llstCondition.SetSerialData(baData);

                string sSQL = SQL_QUERY_CODE_DATA;

                string sCategory = "";
                ArrayList alCodeList = new ArrayList();

                if (llstCondition[Definition.CONDITION_KEY_CATEGORY] != null)
                {
                    sCategory = llstCondition[Definition.CONDITION_KEY_CATEGORY].ToString();
                }

                llstData.Add("vCATEGORY", sCategory);

                if (llstCondition[Definition.CONDITION_KEY_CODE_LIST] != null)
                {
                    alCodeList = (ArrayList)llstCondition[Definition.CONDITION_KEY_CODE_LIST];

                    string sCodeList = this.MakeVariablesList(alCodeList);
                    sSQL = sSQL + string.Format("AND CODE IN ({0}) ", sCodeList);
                }

                if (llstCondition[Definition.CONDITION_KEY_USE_YN] != null)
                {
                    sSQL = sSQL + " AND USE_YN = :vUSE_YN ";
                    llstData.Add("vUSE_YN", llstCondition[Definition.CONDITION_KEY_USE_YN].ToString());
                }

                if (llstCondition[Definition.CONDITION_KEY_DEFAULT_COL] != null)
                {
                    sSQL = sSQL + " AND DEFAULT_COL = :vDEFAULT_COL ";
                    llstData.Add("vDEFAULT_COL", llstCondition[Definition.CONDITION_KEY_DEFAULT_COL].ToString());
                }

                sSQL = sSQL + "ORDER BY CODE_ORDER ";
                ds = base.Query(sSQL, llstData);

                if (DSUtil.GetResultSucceed(ds) == 0)
                    ds = new DataSet();
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return ds;
        }

        public virtual string MakeVariablesList(ArrayList alValues)
        {
            string sValueList = "";

            try
            {
                if (alValues.Count > 0)
                {

                    for (int i = 0; i < alValues.Count; i++)
                    {
                        if (i == 0)
                        {
                            sValueList = "'" + alValues[0].ToString() + "'";
                        }
                        else
                        {
                            sValueList = sValueList + ",'" + alValues[i].ToString() + "'";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return sValueList;
        }

        public virtual DataSet GetTableSchemaInfo(string sTableName)
        {
            DataSet dsReturn = new DataSet();

            StringBuilder sb = new StringBuilder();
            sb.Append(" SELECT COLUMN_NAME                ");
            sb.Append("      , DATA_TYPE                  ");
            sb.Append("      , DATA_LENGTH                ");
            sb.Append("      , NULLABLE                   ");
            sb.Append("      , COLUMN_ID                  ");
            sb.Append("      , DATA_DEFAULT               ");
            sb.Append("   FROM USER_TAB_COLUMNS           ");
            sb.Append("  WHERE TABLE_NAME = :vTABLE_NAME  ");
            sb.Append(" ORDER BY COLUMN_ID                ");

            try
            {
                LinkedList llstCondition = new LinkedList();

                llstCondition.Add("vTABLE_NAME", sTableName);

                dsReturn = base.Query(sb.ToString(), llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            return dsReturn;
        }

        public DataSet GetLastTRXDataDTTs(string modelConfigRawid)
        {
            DataSet dsResult = new DataSet();
            string strSQL = string.Empty;
            try
            {
                strSQL = string.Format(@"   SELECT MAX(SPC_END_DTTS) + 1 / 24 AS LAST_DTTS
                                              FROM DATA_TRX_SPC
                                             WHERE MODEL_CONFIG_RAWID = {0} ", modelConfigRawid);

                dsResult = base.Query(strSQL);
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            return dsResult;
        }
    }
}
