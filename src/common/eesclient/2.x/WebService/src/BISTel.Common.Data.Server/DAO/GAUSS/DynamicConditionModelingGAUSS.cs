using System;
using System.Text;
using System.Data;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;


namespace BISTel.Common.Data.Server.GAUSS
{
    public class DynamicConditionModelingGAUSS : DynamicConditionModeling 
    {
        public override DataSet GetCtxColumnInfos(string context_rawid)
        {
            var dataSet = new DataSet();
            var sb = new StringBuilder();

            try
            {
                var llCond = new LinkedList();
                sb.Append("SELECT '' AS VALUEFIELD, '' AS DISPLAYFIELD                    "); // 관계 없어짐.
                sb.Append("  FROM SYS_DUMMY                                                            ");
                sb.Append(" UNION ALL                                                                  ");
                sb.Append("SELECT '*' AS VALUEFIELD, '*' AS DISPLAYFIELD                    "); // 관계가 있음.
                sb.Append("  FROM SYS_DUMMY                                                                 ");
                sb.Append(" UNION ALL                                                                  ");
                sb.Append("SELECT COLUMN_NAME AS VALUEFIELD, COLUMN_NAME AS DISPLAYFIELD               ");
                sb.Append("  FROM USER_COL_COMMENTS                                                    ");
                sb.Append(" WHERE TABLE_NAME IN (SELECT VIEW_NAME                                      ");
                sb.Append("                        FROM CTX_MST_PP A, CTX_CONTEXT_MST_PP B             ");
                sb.Append("                       WHERE A.CONTEXT_RAWID = B.RAWID AND A.RAWID = :RAWID)");
                llCond.Add("RAWID", context_rawid);

                dataSet = Query(sb.ToString(), llCond);

                if (ErrorMessage.Length > 0)
                    DSUtil.SetResult(dataSet, 0, "", ErrorMessage);
                else
                    DSUtil.SetResult(dataSet, 1, "", "");
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dataSet, 0, "", ex.ToString());
            }

            return dataSet;
        }


        //DynamicCondition??Setting 媛믩뱾???댁슜?댁꽌 荑쇰━瑜??ㅽ뻾?쒓퀬 Combo諛뺤뒪 諛?CheckCombo??Item???곗씠?곕? ?ｌ뼱以??
        public override DataSet MakeControlQuery(byte[] bytes)
        {
            var cabinet = new LinkedList();
            cabinet.SetSerialData(bytes);

            var cp = (ComponentProperty)cabinet["ComponentProperty"];

            var SubWhereField = cp.COMPONENTCOLUMN;
            var WhereValue = (LinkedList)cabinet["SubWhereValue"];


            var ds = new DataSet();
            var buf = new StringBuilder();

            try
            {
                if (cp.INCLUDE_ALL == "TRUE" && cp.CONTROL_TYPE_CD == "CB") 
                    buf.AppendFormat(" SELECT NULL VALUE_FIELD, 'ALL' DISP_FIELD, NULL AS {0} FROM SYS_DUMMY UNION ALL ", cp.ORDER_SYNTAX);

                buf.AppendFormat("    SELECT DISTINCT VALUE_FIELD, TO_CHAR(DISP_FIELD) AS DISP_FIELD, {0} FROM    ", cp.ORDER_SYNTAX);
                buf.Append("    (                                               ");
                buf.Append("        SELECT                                      ");
                buf.AppendFormat("            {0} AS VALUE_FIELD,               ", cp.VALUE_FIELD);
                buf.AppendFormat("            {0} AS DISP_FIELD,                ", cp.DISP_FIELD);
                buf.AppendFormat("            {0}                               ", cp.ORDER_SYNTAX);
                buf.AppendFormat("            FROM {0}                          ", cp.VIEW_NAME);
                buf.Append("            WHERE 1=1                               ");
                buf.AppendFormat("            AND {0} is not null               ", cp.VALUE_FIELD);

                if (!string.IsNullOrEmpty(cp.WHERE_SYNTAX))
                {
                    buf.AppendFormat("            AND {0}                       ", cp.WHERE_SYNTAX);
                }

                for (var i = 0; i < SubWhereField.Length; i++)
                {
                    var cc = SubWhereField[i];

                    //    1. User Control???꾨땺 寃쎌슦
                    if (cc.CONTROL_TYPE_CD != "USER")
                    {
                        //where 議곌굔???덇퀬......
                        if (!string.IsNullOrEmpty(cc.PARENT_WHERE))
                        {
                            //?섏뼱??蹂?섏뿉 ?대떦 媛믪씠 ?덉쑝硫?...
                            if (WhereValue.Contains(cc.CONTEXT_ID) && getWhereField((DataTable)WhereValue[cc.CONTEXT_ID]) != "''")
                            {
                                //Syntax가 있으면 그것을 사용한다. 
                                if (!string.IsNullOrEmpty(cc.SYNTAX))
                                {
                                    buf.AppendFormat(" and {0} {1} ({2}) ", cc.PARENT_WHERE, cc.SYNTAX, getWhereField((DataTable)WhereValue[cc.CONTEXT_ID]));
                                }
                                else
                                {
                                    buf.AppendFormat(" and {0} in ({1}) ", cc.PARENT_WHERE, getWhereField((DataTable)WhereValue[cc.CONTEXT_ID]));
                                }
                            }
                        }
                    }
                    //    2. User Control??寃쎌슦??
                    else
                    {
                        //where 議곌굔???덇퀬.....
                        if (!string.IsNullOrEmpty(cc.WHERE_FIELD))
                        {
                            //?섏뼱??蹂?섏뿉 ?대떦 媛믪씠 ?덉쑝硫?...
                            if (WhereValue.Contains(cc.WHERE_VALUE) && getWhereField((DataTable)WhereValue[cc.WHERE_VALUE]) != "''")
                            {
                                var innerQuery = new StringBuilder();
                                innerQuery.AppendFormat(cc.WHERE_FIELD, getWhereField((DataTable)WhereValue[cc.WHERE_VALUE]));

                                buf.AppendFormat(" and {0} ", innerQuery);
                            }
                        }
                    }

                }
                //Order by 가 Null 이 아닐 경우
                if (cp.ORDER_SYNTAX != null)
                {
                    buf.AppendFormat("        ORDER BY {0} ASC                      ", cp.ORDER_SYNTAX);
                }
                buf.AppendFormat("    ) ORDER BY {0} ASC NULLS FIRST", cp.ORDER_SYNTAX);

                Console.WriteLine(buf.ToString());

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public string getWhereField(DataTable _dt)
        {
            var result = "";
            for (var i = 0; i < _dt.Rows.Count; i++)
            {
                result = result + String.Format("'{0}',", _dt.Rows[i]["DISPLAYDATA"]);
            }
            if (result.Length != 0)
            {
                if (result.LastIndexOf(",") == result.Length - 1)
                    result = result.Remove(result.Length - 1, 1);
            }
            else {
                result = "''";
            }
            return result;
        }

        public override DataSet getCtxColumnInformation(string Rawid)
        {
            DataSet ds;

            try
            {
                var buf = new StringBuilder();
                buf.Append("  SELECT '' AS VALUEFIELD, '' AS DISPLAYFIELD                    ");
                buf.Append("    FROM SYS_DUMMY                                                            ");
                buf.Append("  UNION ALL                                                                   ");
                buf.Append("  SELECT COLUMN_NAME AS VALUEFIELD, COLUMN_NAME AS DISPLAYFIELD               ");
                buf.Append("    FROM USER_COL_COMMENTS                                                    ");
                buf.Append("   WHERE TABLE_NAME IN (SELECT VIEW_NAME                                      ");
                buf.Append("                          FROM CTX_MST_PP A, CTX_CONTEXT_MST_PP B             ");
                buf.AppendFormat("                         WHERE A.CONTEXT_RAWID = B.RAWID AND A.RAWID = '{0}') ", Rawid);

                ds = base.Query(buf.ToString());

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(ds, 0, "", base.ErrorMessage);
                }
                DSUtil.SetResult(ds, 1, "", "");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ds;
        }
    }
}