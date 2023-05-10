using BISTel.eSPC.Common;
using BISTel.eSPC.Data.Server.Common;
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
    public class MultiConditionData : DataBase
    {
        CommonData _commondata = new CommonData();
        public MultiConditionData()
        {
            this._sbQuery = new StringBuilder(4096);
        }

        public DataSet GetSPCContextList_Multi(byte[] baData)
        {
            DataSet ds = null;

            try
            {
                LinkedList llstData = new LinkedList();
                llstData.SetSerialData(baData);

                bool useComma = false;

                if (llstData[Definition.VARIABLE_USE_COMMA] is bool)
                    useComma = (bool)llstData[Definition.VARIABLE_USE_COMMA];

                string sWhere = "";

                LinkedList whereFieldData = new LinkedList();

                StringBuilder sb = new StringBuilder();
                sb.Append(" SELECT DISTINCT                                                                ");
                sb.Append("        MCMS.MODEL_RAWID                                                        ");
                sb.Append("      , MMS.SPC_MODEL_NAME                                                      ");
                sb.Append("      , MMS.AREA_RAWID                                                          ");
                sb.Append("      , AMP.AREA                                                                ");
                sb.Append("      , MMS.EQP_MODEL                                                           ");
                sb.Append("      , MCMS.PARAM_ALIAS                                                        ");
                sb.Append("      , MCMS.MAIN_YN                                                            ");
                sb.Append("      , MCTMS.MODEL_CONFIG_RAWID                                                ");
                sb.Append("      , CASE WHEN COALESCE(CC.NAME, '') = '' THEN MCTMS.CONTEXT_KEY ELSE CC.NAME END AS CONTEXT_KEY ");

                if (useComma)
                {
                    sb.Append(" , REPLACE(MCTMS.CONTEXT_VALUE, ';', ',') CONTEXT_VALUE  ");
                }
                else
                {
                    sb.Append(" , MCTMS.CONTEXT_VALUE   ");
                }

                sb.Append("               , COALESCE(MCTMS.KEY_ORDER, 0) AS KEY_ORDER              ");
                sb.Append("               , MCOMS.RESTRICT_SAMPLE_DAYS                        ");
                sb.Append("               , MCOMS.DEFAULT_CHART_LIST                          ");
                sb.Append("   FROM MODEL_MST_SPC                 MMS                          ");
                sb.Append("        JOIN MODEL_CONFIG_MST_SPC     MCMS                         ");
                sb.Append("          ON MCMS.MODEL_RAWID = MMS.RAWID                          ");

                if (llstData[Definition.DynamicCondition_Condition_key.SPC_MODEL_RAWID] != null)
                {
                    //sWhere += " AND MCMS.MODEL_RAWID = :vSPC_MODEL_RAWID";
                    //whereFieldData.Add("vSPC_MODEL_RAWID", llstData[Definition.DynamicCondition_Condition_key.SPC_MODEL_RAWID].ToString());

                    ArrayList arrRawIds = new ArrayList(((string)llstData[Definition.DynamicCondition_Condition_key.SPC_MODEL_RAWID]).Split(','));
                    string spcModelList = _commondata.MakeVariablesList(arrRawIds);
                    sWhere += string.Format(" AND MCMS.MODEL_RAWID in ({0})", spcModelList);
                }


                if (llstData[Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD] != null)
                {
                    sWhere += " AND MCMS.PARAM_TYPE_CD = :vPARAM_TYPE_CD";
                    whereFieldData.Add("vPARAM_TYPE_CD", llstData[Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD].ToString());
                }


                if (llstData[Definition.DynamicCondition_Condition_key.PARAM_ALIAS] != null)
                {
                    sWhere += " AND MCMS.PARAM_ALIAS = :vPARAM_ALIAS";
                    whereFieldData.Add("vPARAM_ALIAS", llstData[Definition.DynamicCondition_Condition_key.PARAM_ALIAS].ToString());

                }

                if (llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID] != null)
                {
                    sWhere += " AND MCMS.RAWID = :vMODEL_CONFIG_RAWID";
                    whereFieldData.Add("vMODEL_CONFIG_RAWID", llstData[Definition.DynamicCondition_Condition_key.MODEL_CONFIG_RAWID].ToString());
                }

                sb.Append(string.Format("{0} ", sWhere));
                sWhere = "";

                sb.Append("        JOIN MODEL_CONTEXT_MST_SPC    MCTMS                        ");
                sb.Append("          ON MCTMS.MODEL_CONFIG_RAWID = MCMS.RAWID                 ");

                if (llstData[Definition.DynamicCondition_Condition_key.CONTEXT_KEY] != null)
                {
                    sWhere += string.Format(@"  AND MCTMS.MODEL_CONFIG_RAWID IN (SELECT MODEL_CONFIG_RAWID 
                                                                                   FROM MODEL_CONTEXT_MST_SPC
                                                                                  WHERE CONTEXT_KEY   ='{0}' 
                                                                                    AND CONTEXT_VALUE ='{1}') "
                                 , llstData[Definition.DynamicCondition_Condition_key.CONTEXT_KEY].ToString()
                                 , llstData[Definition.DynamicCondition_Condition_key.CONTEXT_VALUE].ToString()
                                 );
                }
                sb.Append(string.Format("{0} ", sWhere));
                sWhere = "";

                sb.Append("        JOIN MODEL_CONFIG_OPT_MST_SPC MCOMS                        ");
                sb.Append("          ON MCOMS.MODEL_CONFIG_RAWID = MCMS.RAWID                 ");
                sb.Append("        JOIN AREA_MST_PP AMP                                       ");
                sb.Append("          ON AMP.RAWID = MMS.AREA_RAWID                            ");
                sb.Append("        LEFT OUTER JOIN (   SELECT CODE                            ");
                sb.Append("                      , NAME                                       ");
                sb.Append("                   FROM CODE_MST_PP                                ");
                sb.Append("                  WHERE CATEGORY = 'CONTEXT_TYPE'                  ");
                sb.Append("                 UNION                                             ");
                sb.Append("                 SELECT CODE                                       ");
                sb.Append("                      , NAME                                       ");
                sb.Append("                   FROM CODE_MST_PP                                ");
                sb.Append("                  WHERE CATEGORY = 'SPC_CONTEXT_TYPE'              ");
                sb.Append("             ) CC                                                  ");
                sb.Append("          ON CC.CODE = MCTMS.CONTEXT_KEY                           ");
                sb.Append("  WHERE 1 = 1                                                      ");

                if (llstData[Definition.DynamicCondition_Condition_key.LINE_RAWID] != null)
                {
                    sWhere += " AND MMS.LOCATION_RAWID = :vLINE_RAWID";
                    whereFieldData.Add("vLINE_RAWID", llstData[Definition.DynamicCondition_Condition_key.LINE_RAWID].ToString());
                }


                if (llstData[Definition.DynamicCondition_Condition_key.AREA_RAWID] != null)
                {
                    sWhere += string.Format(" AND MMS.AREA_RAWID IN ({0}) ", llstData[Definition.DynamicCondition_Condition_key.AREA_RAWID].ToString());
                }


                if (llstData[Definition.DynamicCondition_Condition_key.EQP_MODEL] != null)
                {
                    sWhere += string.Format(" AND MMS.EQP_MODEL IN ({0}) ", llstData[Definition.DynamicCondition_Condition_key.EQP_MODEL].ToString());
                }

                sb.Append(string.Format("{0} ", sWhere));

                sb.Append(" ORDER BY MMS.SPC_MODEL_NAME                                       ");
                sb.Append("        , COALESCE(MCTMS.KEY_ORDER, 0)                                  ");
                sb.Append("        , CASE WHEN COALESCE(CC.NAME, '') = '' THEN MCTMS.CONTEXT_KEY ELSE CC.NAME END ");
                sb.Append("        , MCTMS.CONTEXT_VALUE                                      ");


                ds = base.Query(sb.ToString(), whereFieldData);
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, new string[] { ex.Message, ex.Source, ex.StackTrace });
            }

            return ds;
        }
    }
}
