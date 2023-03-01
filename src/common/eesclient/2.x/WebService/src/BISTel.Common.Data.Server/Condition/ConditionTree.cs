using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.Common.Data.Server.Condition
{
	public class ConditionTree : BISTel.Common.Common.DataBase
	{
		private StringBuilder _sbQuery;

		public ConditionTree()
		{
			// something to do
			this._sbQuery = new StringBuilder(4096);
			this._myName = this.GetType().FullName;
		}

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_MST_PP.AREA_CD Column
         */
        //      public DataSet GetEquipmentInformation()
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("LINE, CD_AREA.NAME AREA, EQP_MODEL, MODULE_NAME, EQP.RAWID EQP_RAWID, AREA_CD ");
        //	this._sbQuery.Append("FROM EQP_MST_PP EQP ");
        //	this._sbQuery.Append("INNER JOIN CODE_MST_PP CD_AREA ");
        //	this._sbQuery.Append("ON CD_AREA.CODE = EQP.AREA_CD AND CD_AREA.CATEGORY = :CATEGORY ");
        //	this._sbQuery.Append("WHERE EQP.MODULE_TYPE_CD = :MODULE_TYPE_CD ");
        //          this._sbQuery.Append("AND EQP.DISPLAY_YN = 'Y' ");
        //          this._sbQuery.Append("ORDER BY LINE, AREA, EQP_MODEL, MODULE_NAME ");


        //          LinkedList param = new LinkedList();

        //	param.Add("CATEGORY", "AREA");
        //	param.Add("MODULE_TYPE_CD", "M");

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_SPC_SPEC_MST_FDC
         */
        //      public DataSet GetEquipmentModelingInformation()
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("EQP.LINE, CD_AREA.NAME AREA, EQP.EQP_MODEL, EQP.MODULE_NAME, EQP.RAWID EQP_RAWID, EQP.AREA_CD ");
        //	this._sbQuery.Append(", SUBSTR(DECODE(MAX(SP.RAWID), NULL, '', ', Trace') || ");
        //	this._sbQuery.Append("DECODE(MAX(SUM.RAWID), NULL, '', ', Summary') || ");
        //	this._sbQuery.Append("DECODE(MAX(SPC.RAWID), NULL, '', ', EQPSummary'), 3, 4000) TOOLTIPTEXT ");
        //	this._sbQuery.Append("FROM EQP_MST_PP EQP ");
        //	this._sbQuery.Append("INNER JOIN EQP_MST_PP MOD ON MOD.PARENT=EQP.RAWID ");
        //	this._sbQuery.Append("INNER JOIN CODE_MST_PP CD_AREA ");
        //	this._sbQuery.Append("ON CD_AREA.CODE = EQP.AREA_CD AND CD_AREA.CATEGORY = :CATEGORY ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_TRACE_SPEC_MST_FDC SP ON SP.EQP_RAWID=MOD.RAWID ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_SUMMARY_SPEC_MST_FDC SUM ON SUM.EQP_RAWID=MOD.RAWID ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_SPC_SPEC_MST_FDC SPC ON SPC.EQP_RAWID=MOD.RAWID ");
        //	this._sbQuery.Append("WHERE EQP.MODULE_TYPE_CD = :MODULE_TYPE_CD ");
        //          this._sbQuery.Append("AND EQP.DISPLAY_YN = 'Y' ");
        //          this._sbQuery.Append("AND MOD.DISPLAY_YN = 'Y' ");
        //          this._sbQuery.Append("GROUP BY EQP.LINE, CD_AREA.NAME, EQP.EQP_MODEL, EQP.MODULE_NAME, EQP.RAWID, EQP.AREA_CD ");
        //	this._sbQuery.Append("ORDER BY LINE, AREA, EQP_MODEL, MODULE_NAME ");

        //	LinkedList param = new LinkedList();

        //	param.Add("CATEGORY", "AREA");
        //	param.Add("MODULE_TYPE_CD", "M");

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_SPC_SPEC_MST_FDC
         */
        //      public DataSet GetChamberInformation(string eqpRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("EQP.MODULE_NAME, EQP.RAWID EQP_RAWID, EQP.MODULE_MODEL_RAWID ");
        //	this._sbQuery.Append(", SUBSTR(DECODE(MAX(SP.RAWID), NULL, '', ', TRACE') || ");
        //	this._sbQuery.Append("DECODE(MAX(SUM.RAWID), NULL, '', ', SUMMARY') || ");
        //	this._sbQuery.Append("DECODE(MAX(SPC.RAWID), NULL, '', ', EQPSUMMARY'), 3, 4000) TOOLTIPTEXT ");
        //	this._sbQuery.Append("FROM EQP_MST_PP EQP ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_TRACE_SPEC_MST_FDC SP ON EQP.RAWID=SP.EQP_RAWID AND SP.SPEC_UNIT_CD=:SP_UNIT_CD ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_SUMMARY_SPEC_MST_FDC SUM ON EQP.RAWID=SUM.EQP_RAWID AND SUM.SPEC_UNIT_CD=:SUM_UNIT_CD ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_SPC_SPEC_MST_FDC SPC ON EQP.RAWID=SPC.EQP_RAWID AND SPC.SPEC_UNIT_CD=:SPC_UNIT_CD ");
        //	this._sbQuery.Append(" WHERE EQP.PARENT=:RAWID AND EQP.MODULE_TYPE_CD=:MODULE_TYPE_CD ");
        //          this._sbQuery.Append("AND EQP.DISPLAY_YN = 'Y' ");
        //          this._sbQuery.Append("GROUP BY EQP.MODULE_NAME, EQP.RAWID, EQP.MODULE_MODEL_RAWID ");
        //	this._sbQuery.Append(" ORDER BY MODULE_NAME ");

        //	LinkedList param = new LinkedList();

        //	param.Add("SP_UNIT_CD", "CH");
        //	param.Add("SUM_UNIT_CD", "CH");
        //	param.Add("SPC_UNIT_CD", "CH");
        //	param.Add("RAWID", eqpRawID);
        //	param.Add("MODULE_TYPE_CD", "C");

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist EQP_TRACE_SPEC_MST_FDC.EQP_TRACE_PARAM_RAWID Column
        */
        //      public DataSet GetModelingTraceParameterInformationByChamber(string eqpRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("PARAM_NAME ");
        //	this._sbQuery.Append("FROM EQP_TRACE_PARAM_MST_PP PARAM ");
        //	this._sbQuery.Append("INNER JOIN EQP_TRACE_SPEC_MST_FDC SP ON SP.EQP_RAWID=PARAM.EQP_RAWID ");
        //	this._sbQuery.Append("AND PARAM.RAWID=SP.EQP_TRACE_PARAM_RAWID AND SP.SPEC_UNIT_CD=:SPEC_UNIT_CD ");
        //	this._sbQuery.Append("WHERE PARAM.EQP_RAWID=:EQP_RAWID ");

        //	LinkedList param = new LinkedList();

        //	param.Add("SPEC_UNIT_CD", "CH");
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_SUMMARY_SPEC_MST_FDC
         */
        //      public DataSet GetModelingSummaryParameterInformationByChamber(string eqpRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("PARAM_NAME ");
        //	this._sbQuery.Append("FROM EQP_TRACE_PARAM_MST_PP PARAM ");
        //	this._sbQuery.Append("INNER JOIN EQP_SUMMARY_MST_PP SUM ON SUM.EQP_TRACE_PARAM_RAWID=PARAM.RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_SUMMARY_SPEC_MST_FDC SPEC ON SPEC.EQP_RAWID=PARAM.EQP_RAWID ");
        //	this._sbQuery.Append("AND SPEC.EQP_SUMMARY_RAWID=SUM.RAWID ");
        //	this._sbQuery.Append("AND SPEC.SPEC_UNIT_CD=:SPEC_UNIT_CD ");
        //	this._sbQuery.Append("WHERE PARAM.EQP_RAWID=:EQP_RAWID ");

        //	LinkedList param = new LinkedList();

        //	param.Add("SPEC_UNIT_CD", "CH");
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist EQP_SUMMARY_SPEC_MST_FDC
        */
        //      public DataSet GetModelingEQPSummaryParameterInformationByChamber(string eqpRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("MAIN_PARAM_NAME ");
        //	this._sbQuery.Append("FROM EQP_SPC_MAIN_MST_PP PARAM ");
        //	this._sbQuery.Append("INNER JOIN EQP_SPC_PARAM_MST_PP SPC ON SPC.EQP_SPC_MAIN_RAWID=PARAM.RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_SPC_SPEC_MST_FDC SPEC ON SPEC.EQP_RAWID=PARAM.EQP_RAWID ");
        //	this._sbQuery.Append("AND SPEC.EQP_SPC_PARAM_RAWID=SPC.RAWID ");
        //	this._sbQuery.Append("AND SPEC.SPEC_UNIT_CD=:SPEC_UNIT_CD ");
        //	this._sbQuery.Append("WHERE PARAM.EQP_RAWID=:EQP_RAWID ");

        //	LinkedList param = new LinkedList();

        //	param.Add("SPEC_UNIT_CD", "CH");
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_SPC_SPEC_MST_FDC
         */
        //      public DataSet GetRecipeInformation(string eqpRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("RECIPE.RECIPE_NAME, RECIPE.RAWID EQP_RECIPE_RAWID, RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append(", SUBSTR(DECODE(MAX(TRACE.RAWID), NULL, '', ', Trace') || ");
        //	this._sbQuery.Append("DECODE(MAX(SUM.RAWID), NULL, '', ', Summary') || ");
        //	this._sbQuery.Append("DECODE(MAX(SPC.RAWID), NULL, '', ', EQPSummary'), 3, 4000) TOOLTIPTEXT ");
        //	this._sbQuery.Append("FROM EQP_RECIPE_MST_PP RECIPE ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_RECIPE_STEP_MST_PP STEP ON STEP.EQP_RECIPE_RAWID = RECIPE.RAWID ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_TRACE_SPEC_MST_FDC TRACE ON TRACE.EQP_RECIPE_STEP_RAWID=STEP.RAWID AND TRACE.EQP_RAWID=RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append(" AND TRACE.SPEC_UNIT_CD=:TRACE_UNIT ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_SPC_SPEC_MST_FDC SPC ON SPC.EQP_RECIPE_STEP_RAWID=STEP.RAWID AND SPC.EQP_RAWID=RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append(" AND SPC.SPEC_UNIT_CD=:SPC_UNIT ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_SUMMARY_SPEC_MST_FDC SUM ON SPC.EQP_RECIPE_STEP_RAWID=STEP.RAWID AND SUM.EQP_RAWID=RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append(" AND SUM.SPEC_UNIT_CD=:SUM_UNIT ");
        //	this._sbQuery.Append("WHERE RECIPE.EQP_RAWID=:EQP_RAWID ");
        //	this._sbQuery.Append("GROUP BY RECIPE.RECIPE_NAME, RECIPE.RAWID, RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append("ORDER BY RECIPE.RECIPE_NAME ");

        //	LinkedList param = new LinkedList();
        //	param.Add("TRACE_UNIT", "RE");
        //	param.Add("SPC_UNIT", "RE");
        //	param.Add("SUM_UNIT", "RE");
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_SUMMARY_SPEC_MST_FDC
         */
        //      public DataSet GetRecipeStepInformation(string eqpRecipeRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("STEP.STEP_ID, STEP.RAWID EQP_RECIPE_STEP_RAWID, STEP.EQP_RECIPE_RAWID, RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append(", SUBSTR(DECODE(MAX(TRACE.RAWID), NULL, '', ', Trace') || ");
        //	this._sbQuery.Append("DECODE(MAX(SUM.RAWID), NULL, '', ', Summary') || ");
        //	this._sbQuery.Append("DECODE(MAX(SPC.RAWID), NULL, '', ', EQPSummary'), 3, 4000) TOOLTIPTEXT ");
        //	this._sbQuery.Append("FROM EQP_RECIPE_STEP_MST_PP STEP ");
        //	this._sbQuery.Append("INNER JOIN EQP_RECIPE_MST_PP RECIPE ON RECIPE.RAWID=STEP.EQP_RECIPE_RAWID ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_TRACE_SPEC_MST_FDC TRACE ON TRACE.EQP_RECIPE_STEP_RAWID=STEP.RAWID AND TRACE.EQP_RAWID=RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append(" AND TRACE.SPEC_UNIT_CD=:TRACE_UNIT ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_SPC_SPEC_MST_FDC SPC ON SPC.EQP_RECIPE_STEP_RAWID=STEP.RAWID AND SPC.EQP_RAWID=RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append(" AND SPC.SPEC_UNIT_CD=:SPC_UNIT ");
        //	this._sbQuery.Append("LEFT OUTER JOIN EQP_SUMMARY_SPEC_MST_FDC SUM ON SPC.EQP_RECIPE_STEP_RAWID=STEP.RAWID AND SUM.EQP_RAWID=RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append(" AND SUM.SPEC_UNIT_CD=:SUM_UNIT ");
        //	this._sbQuery.Append("WHERE STEP.EQP_RECIPE_RAWID=:EQP_RECIPE_RAWID ");
        //	this._sbQuery.Append("GROUP BY STEP.STEP_ID, STEP.RAWID, STEP.EQP_RECIPE_RAWID, RECIPE.EQP_RAWID ");
        //	this._sbQuery.Append("ORDER BY STEP.STEP_ID ");

        //	LinkedList param = new LinkedList();
        //	param.Add("TRACE_UNIT", "RE");
        //	param.Add("SPC_UNIT", "RE");
        //	param.Add("SUM_UNIT", "RE");
        //	param.Add("EQP_RECIPE_RAWID", eqpRecipeRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_TRACE_PARAM_MST_PP.EQP_RAWID Column
         */
        //      public DataSet GetTraceParameterInformation(string eqpRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("PARAM_NAME, RAWID EQP_TRACE_PARAM_RAWID, EQP_RAWID ");
        //	this._sbQuery.Append("FROM EQP_TRACE_PARAM_MST_PP ");
        //	this._sbQuery.Append("WHERE EQP_RAWID=:EQP_RAWID ");
        //	this._sbQuery.Append("ORDER BY PARAM_NAME ");

        //	LinkedList param = new LinkedList();
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist EQP_TRACE_PARAM_MST_PP.EQP_RAWID Column
        */
        //      public DataSet GetModelingTraceParameterInformation(string eqpRawID, string recipeRawID, string stepRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("PARAM_NAME ");
        //	this._sbQuery.Append("FROM EQP_MST_PP EQP ");
        //	this._sbQuery.Append("INNER JOIN EQP_RECIPE_MST_PP RECIPE ON RECIPE.EQP_RAWID=EQP_RAWID AND RECIPE.RAWID=:RECIPE_RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_RECIPE_STEP_MST_PP STEP ON STEP.EQP_RECIPE_RAWID=RECIPE.RAWID AND STEP.RAWID=:STEP_RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_TRACE_PARAM_MST_PP TRACE ON TRACE.EQP_RAWID=EQP.RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_TRACE_SPEC_MST_FDC SPEC ON SPEC.EQP_RAWID=EQP.RAWID AND SPEC.SPEC_UNIT_CD=:SPEC_UNIT_CD ");
        //	this._sbQuery.Append("AND SPEC.EQP_TRACE_PARAM_RAWID=TRACE.RAWID ");
        //	this._sbQuery.Append("AND SPEC.EQP_RECIPE_STEP_RAWID=STEP.RAWID ");
        //	this._sbQuery.Append("WHERE EQP.RAWID=:EQP_RAWID ");
        //          this._sbQuery.Append("AND EQP.DISPLAY_YN = 'Y' ");

        //          LinkedList param = new LinkedList();
        //	param.Add("RECIPE_RAWID", recipeRawID);
        //	param.Add("STEP_RAWID", stepRawID);
        //	param.Add("SPEC_UNIT_CD", "RE");
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist EQP_SUMMARY_SPEC_MST_FDC
        */
        //      public DataSet GetModelingSummaryParameterInformation(string eqpRawID, string recipeRawID, string stepRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("PARAM_NAME ");
        //	this._sbQuery.Append("FROM EQP_MST_PP EQP ");
        //	this._sbQuery.Append("INNER JOIN EQP_TRACE_PARAM_MST_PP PARAM ON PARAM.EQP_RAWID=EQP.RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_RECIPE_MST_PP RECIPE ON RECIPE.EQP_RAWID=EQP.RAWID AND RECIPE.RAWID = :RECIPE_RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_RECIPE_STEP_MST_PP STEP ON STEP.EQP_RECIPE_RAWID=RECIPE.RAWID AND STEP.RAWID = :STEP_RAWID ");
        //	this._sbQuery.Append("INNER JOIN ( ");
        //	this._sbQuery.Append("SELECT SUM.EQP_TRACE_PARAM_RAWID, SPEC.* FROM EQP_SUMMARY_MST_PP SUM ");
        //	this._sbQuery.Append("INNER JOIN EQP_TRACE_PARAM_MST_PP PARAM ON PARAM.RAWID=SUM.EQP_TRACE_PARAM_RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_MST_PP EQP ON EQP.RAWID=PARAM.EQP_RAWID AND EQP.RAWID=:EQP_RAWID_SUB ");
        //	this._sbQuery.Append("INNER JOIN EQP_SUMMARY_SPEC_MST_FDC SPEC ON SUM.RAWID=SPEC.EQP_SUMMARY_RAWID ");
        //	this._sbQuery.Append("AND SPEC.SPEC_UNIT_CD=:SPEC_UNIT_CD ");
        //	this._sbQuery.Append(") SPEC ON SPEC.EQP_TRACE_PARAM_RAWID=PARAM.RAWID AND SPEC.EQP_RAWID=EQP.RAWID AND SPEC.EQP_RECIPE_STEP_RAWID=STEP.RAWID ");
        //	this._sbQuery.Append("WHERE EQP.RAWID=:EQP_RAWID ");
        //          this._sbQuery.Append("AND EQP.DISPLAY_YN = 'Y' ");

        //          LinkedList param = new LinkedList();
        //	param.Add("RECIPE_RAWID", recipeRawID);
        //	param.Add("STEP_RAWID", stepRawID);
        //	param.Add("EQP_RAWID_SUB", eqpRawID);
        //	param.Add("SPEC_UNIT_CD", "RE");
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_SUMMARY_SPEC_MST_FDC
         */
        //      public DataSet GetModelingEQPSummaryParameterInformation(string eqpRawID, string recipeRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("PARAM.MAIN_PARAM_NAME PARAM_NAME ");
        //	this._sbQuery.Append("FROM EQP_MST_PP EQP ");
        //	this._sbQuery.Append("INNER JOIN EQP_SPC_MAIN_MST_PP PARAM ON EQP.RAWID=PARAM.EQP_RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_RECIPE_MST_PP RECIPE ON RECIPE.EQP_RAWID=EQP.RAWID AND RECIPE.RAWID=:RECIPE_RAWID ");
        //	this._sbQuery.Append("INNER JOIN ( ");
        //	this._sbQuery.Append("SELECT SPC.EQP_SPC_MAIN_RAWID, SPEC.* FROM EQP_SPC_PARAM_MST_PP SPC ");
        //	this._sbQuery.Append("INNER JOIN EQP_SPC_MAIN_MST_PP PARAM ON PARAM.RAWID=SPC.EQP_SPC_MAIN_RAWID ");
        //	this._sbQuery.Append("INNER JOIN EQP_MST_PP EQP ON EQP.RAWID=PARAM.EQP_RAWID AND EQP.RAWID=:EQP_RAWID_SUB ");
        //	this._sbQuery.Append("INNER JOIN EQP_SPC_SPEC_MST_FDC SPEC ON SPC.RAWID=SPEC.EQP_SPC_PARAM_RAWID ");
        //	this._sbQuery.Append("AND SPEC.SPEC_UNIT_CD=:SPEC_UNIT_CD ");
        //	this._sbQuery.Append(") SPEC ON SPEC.EQP_RAWID = EQP.RAWID AND PARAM.RAWID=SPEC.EQP_SPC_MAIN_RAWID ");
        //	this._sbQuery.Append("WHERE EQP.RAWID=:EQP_RAWID ");
        //          this._sbQuery.Append("AND EQP.DISPLAY_YN = 'Y' ");

        //          LinkedList param = new LinkedList();
        //	param.Add("RECIPE_RAWID", recipeRawID);
        //	param.Add("EQP_RAWID_SUB", eqpRawID);
        //	param.Add("SPEC_UNIT_CD", "RE");
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist EQP_TRACE_PARAM_MST_PP.EQP_RAWID Column
        */
        //      public DataSet GetSummaryParameterInformation(string eqpRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("PARAM_NAME, RAWID EQP_TRACE_PARAM_RAWID, EQP_RAWID ");
        //	this._sbQuery.Append("FROM EQP_TRACE_PARAM_MST_PP ");
        //	this._sbQuery.Append("WHERE EQP_RAWID=:EQP_RAWID ");
        //	this._sbQuery.Append("ORDER BY PARAM_NAME ");

        //	LinkedList param = new LinkedList();
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist EQP_SPC_MAIN_MST_PP
        */
        //      public DataSet GetEQPSummaryParameterInformation(string eqpRawID)
        //{
        //	this._sbQuery.Remove(0, this._sbQuery.Length);

        //	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //	this._sbQuery.Append("MAIN_PARAM_NAME PARAM_NAME, RAWID EQP_SPC_MAIN_RAWID, EQP_RAWID ");
        //	this._sbQuery.Append("FROM EQP_SPC_MAIN_MST_PP ");
        //	this._sbQuery.Append("WHERE EQP_RAWID=:EQP_RAWID ");
        //	this._sbQuery.Append("ORDER BY MAIN_PARAM_NAME ");

        //	LinkedList param = new LinkedList();
        //	param.Add("EQP_RAWID", eqpRawID);

        //	return base.Query(this._sbQuery.ToString(), param);
        //}

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist EQP_MVA_MST_FDC.EQP_RAWID Column
        */
  //      public DataSet GetMVAInformation(string eqpRawID, string recipeName)
		//{
		//	this._sbQuery.Remove(0, this._sbQuery.Length);

		//	LinkedList param = new LinkedList();


		//	this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
		//	this._sbQuery.Append("MVA_NAME MODEL_NAME, RAWID EQP_MVA_RAWID, EQP_RAWID ");
		//	this._sbQuery.Append("FROM EQP_MVA_MST_FDC ");
		//	this._sbQuery.Append("WHERE EQP_RAWID=:EQP_RAWID ");

		//	param.Add("EQP_RAWID", eqpRawID);

		//	if (recipeName.Length > 0)
		//	{
		//		this._sbQuery.Append(" AND RECIPE_NAME = :RECIPE_NAME ");
		//		param.Add("RECIPE_NAME", recipeName);
		//	}
		//	else
		//	{
		//		this._sbQuery.Append(" AND RECIPE_NAME IS NULL ");
		//	}

		//	this._sbQuery.Append("ORDER BY MVA_NAME ");


		//	return base.Query(this._sbQuery.ToString(), param);
  //      }


        #region :DCP Common Tree :: 2007_07_25

        /// <summary>
        /// GET MODEL LIST
        /// </summary>
        /// <returns>DataSet</returns>
        public DataSet GetModelList()
        {
            this._sbQuery.Remove(0, this._sbQuery.Length);

            this._sbQuery.AppendFormat(" SELECT /* {0}.{1} */          ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
            this._sbQuery.Append("              MODEL_NAME             ");
            this._sbQuery.Append("            , RAWID                  ");
            this._sbQuery.Append("         FROM MODEL_MST_PP           ");
            this._sbQuery.Append("        WHERE MODEL_NAME IS NOT NULL ");
            this._sbQuery.Append("       ORDER BY MODEL_NAME           ");


            return base.Query(this._sbQuery.ToString());
        }

        /// <summary>
        /// GET VERSION LIST BY MODEL_RAWID
        /// </summary>
        /// <param name="modelRawID">MODEL RAWID</param>
        /// <returns>DataSet</returns>
        public DataSet GetVersionList(string modelRawID)
        {
            this._sbQuery.Remove(0, this._sbQuery.Length);

            this._sbQuery.AppendFormat(" SELECT /* {0}.{1} */               ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
            this._sbQuery.Append("              MODEL_VERSION_NAME          ");
            this._sbQuery.Append("            , RAWID MODEL_VERSION_RAWID   ");
            this._sbQuery.Append("         FROM MODEL_VER_MST_PP            ");
            this._sbQuery.Append("        WHERE MODEL_RAWID = :vMODEL_RAWID ");
            this._sbQuery.Append("       ORDER BY MODEL_VERSION_NAME        ");


            LinkedList param = new LinkedList();
			param.Add("MODEL_RAWID", modelRawID);

			return base.Query(this._sbQuery.ToString(), param);
        }

        /// <summary>
        /// GET EQP LIST BY MODEL RAWID
        /// </summary>
        /// <param name="modelRawID">MODEL RAWID</param>
        /// <returns></returns>
        public DataSet GetEqpList(string modelRawID)
        {
            this._sbQuery.Remove(0, this._sbQuery.Length);

            this._sbQuery.AppendFormat(" SELECT /* {0}.{1} */                                   ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
            this._sbQuery.Append("              EQP.EQP_ID AS EQP_NAME                          ");
            this._sbQuery.Append("            , EQP.RAWID  AS EQP_RAWID                         ");
            this._sbQuery.Append("         FROM MODEL_MST_PP MODEL                              ");
            this._sbQuery.Append("              INNER JOIN MODEL_VER_MST_PP VERSION             ");
            this._sbQuery.Append("                  ON MODEL.RAWID = VERSION.MODEL_RAWID        ");
            this._sbQuery.Append("                 AND MODEL.RAWID = :vMODEL_RAWID              ");
            this._sbQuery.Append("              INNER JOIN EQP_MST_PP EQP                       ");
            this._sbQuery.Append("                  ON VERSION.RAWID      = EQP.MODEL_VER_RAWID ");
            this._sbQuery.Append("                 AND EQP.MODULE_TYPE_CD = :vMODULE_TYPE_CD    ");
            this._sbQuery.Append("        WHERE EQP.DISPLAY_YN = 'Y'                            ");
            this._sbQuery.Append("       ORDER BY EQP.EQP_ID                                    ");


            LinkedList param = new LinkedList();
			param.Add("vMODEL_RAWID", modelRawID);
            param.Add("vMODULE_TYPE_CD", "M");

			return base.Query(this._sbQuery.ToString(), param);
        }

        /// <summary>
        /// GET CHAMBER LIST BY EQP RAWID _EQP_PARAM
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        public DataSet GetChamberList_EQP_PARAM(string eqpRawID)
        {
            this._sbQuery.Remove(0, this._sbQuery.Length);

            this._sbQuery.AppendFormat(" SELECT /* {0}.{1} */                ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
            this._sbQuery.Append("              MODULE_NAME AS CHAMBER_NAME  ");
            this._sbQuery.Append("            , RAWID       AS CHAMBER_RAWID ");
            this._sbQuery.Append("         FROM EQP_MST_PP                   ");
            this._sbQuery.Append("        WHERE PARENT = :vEQP_RAWID_001     ");
            this._sbQuery.Append("           OR  RAWID = :vEQP_RAWID_002     ");
            this._sbQuery.Append("           AND DISPLAY_YN = 'Y'            ");
            this._sbQuery.Append("       ORDER BY MODULE_NAME                ");


            LinkedList param = new LinkedList();
            param.Add("vEQP_RAWID_001", eqpRawID);
            param.Add("vEQP_RAWID_002", eqpRawID);

			return base.Query(this._sbQuery.ToString(), param);
        }

        /// <summary>
        /// GET CHAMBER LIST BY EQP RAWID 
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        public DataSet GetChamberList(string eqpRawID)
        {
            this._sbQuery.Remove(0, this._sbQuery.Length);

            this._sbQuery.AppendFormat(" SELECT /* {0}.{1} */                ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
            this._sbQuery.Append("              MODULE_NAME AS CHAMBER_NAME  ");
            this._sbQuery.Append("            , RAWID       AS CHAMBER_RAWID ");
            this._sbQuery.Append("         FROM EQP_MST_PP                   ");
            this._sbQuery.Append("        WHERE PARENT     = :vEQP_RAWID     ");
            this._sbQuery.Append("          AND DISPLAY_YN = 'Y'             ");
            this._sbQuery.Append("       ORDER BY MODULE_NAME                ");


            LinkedList param = new LinkedList();
            param.Add("vEQP_RAWID", eqpRawID);

			return base.Query(this._sbQuery.ToString(), param);
        }


        /// <summary>
        /// GET CHAMBER LIST BY EQP RAWID _TRACE PARAM
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        public DataSet GetChamberList_TRACE_PARAM(string eqpRawID)
        {
            this._sbQuery.Remove(0, this._sbQuery.Length);

            this._sbQuery.AppendFormat(" SELECT /* {0}.{1} */                                       ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
            this._sbQuery.Append("              EQP.MODULE_NAME AS CHAMBER_NAME                     ");
            this._sbQuery.Append("            , EQP.RAWID       AS CHAMBER_RAWID                    ");
            this._sbQuery.Append("         FROM MODEL_VER_MST_PP VERSION                            ");
            this._sbQuery.Append("              INNER JOIN EQP_MST_PP EQP                           ");
            this._sbQuery.Append("                      ON VERSION.RAWID      = EQP.MODEL_VER_RAWID ");
            this._sbQuery.Append("                     AND MODEL_RAWID        = :vMODEL_RAWID       ");
            this._sbQuery.Append("                     AND EQP.MODULE_TYPE_CD = 'C'                 ");
            this._sbQuery.Append("        WHERE EQP.DISPLAY_YN = 'Y'                                ");
            this._sbQuery.Append("       ORDER BY CHAMBER_NAME                                      ");

            LinkedList param = new LinkedList();
            param.Add("vMODEL_RAWID", eqpRawID);

			return base.Query(this._sbQuery.ToString(), param);
        }

        /// <summary>
        /// GET DCP NAME BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>

        /**
        * [eCommonC] SQL Migration to ANSISQL
        * Edward 2021.03.30
        * Don't exist EQP_TRACE_DCP_MST_PP
        */
        //     public DataSet GetDCPList(string eqpRawID)
        //     {
        //         this._sbQuery.Remove(0, this._sbQuery.Length);

        //         this._sbQuery.AppendFormat(" SELECT /* {0}.{1} */           ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //         this._sbQuery.Append("              DCP_NAME                ");
        //         this._sbQuery.Append("            , RAWID AS DCP_RAWID      ");
        //         this._sbQuery.Append("         FROM EQP_TRACE_DCP_MST_PP    ");
        //         this._sbQuery.Append("        WHERE EQP_RAWID = :vEQP_RAWID ");
        //         this._sbQuery.Append("       ORDER BY DCP_NAME              ");

        //         LinkedList param = new LinkedList();
        //         param.Add("vEQP_RAWID", eqpRawID);

        //return base.Query(this._sbQuery.ToString(), param);
        //     }

        /// <summary>
        /// GET RECIPE NAME BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_RECIPE_MST_PP.RECIPE_NAME Column
         */
   //     public DataSet GetRecipeList(string eqpRawID)
   //     {
   //         this._sbQuery.Remove(0, this._sbQuery.Length);

   //         this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
   //         this._sbQuery.Append(" RECIPE_NAME ");
   //         this._sbQuery.Append(" ,RAWID RECIPE_RAWID");
   //         this._sbQuery.Append(" FROM ");
   //         this._sbQuery.Append(" EQP_RECIPE_MST_PP ");
   //         this._sbQuery.Append(" WHERE ");
   //         this._sbQuery.Append(" EQP_RAWID = :EQP_RAWID ");
   //         this._sbQuery.Append(" ORDER BY RECIPE_NAME ");

   //         LinkedList param = new LinkedList();
   //         param.Add("EQP_RAWID", eqpRawID);

			//return base.Query(this._sbQuery.ToString(), param);
   //     }

        /// <summary>
        /// GET STEP NAME BY RECIPE RAWID
        /// </summary>
        /// <param name="eqpRawID">RECIPE RAWID</param>
        /// <returns></returns>
        public DataSet GetStepList(string recipeRawID)
        {
            this._sbQuery.Remove(0, this._sbQuery.Length);

            this._sbQuery.AppendFormat(" SELECT /* {0}.{1} */                         ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
            this._sbQuery.Append("              STEP_NAME                             ");
            this._sbQuery.Append("            , RAWID STEP_RAWID                      ");
            this._sbQuery.Append("         FROM EQP_RECIPE_STEP_MST_PP                ");
            this._sbQuery.Append("        WHERE EQP_RECIPE_RAWID = :vEQP_RECIPE_RAWID ");


            LinkedList param = new LinkedList();
            param.Add("EQP_RECIPE_RAWID", recipeRawID);

			return base.Query(this._sbQuery.ToString(), param);
        }

        /// <summary>
        /// GET PARAMETER LIST BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_TRACE_PARAM_MST_PP.EQP_RAWID Column
         */
        //     public DataSet GetParameterList(string eqpRawID)
        //     {
        //         this._sbQuery.Remove(0, this._sbQuery.Length);

        //         this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
        //         this._sbQuery.Append(" PARAM_NAME ");
        //         this._sbQuery.Append(" ,RAWID PARAM_RAWID");
        //         this._sbQuery.Append(" FROM ");
        //         this._sbQuery.Append(" EQP_TRACE_PARAM_MST_PP ");
        //         this._sbQuery.Append(" WHERE ");
        //         this._sbQuery.Append(" EQP_RAWID = :EQP_RAWID ");
        //         this._sbQuery.Append(" ORDER BY PARAM_NAME ");

        //         LinkedList param = new LinkedList();
        //         param.Add("EQP_RAWID", eqpRawID);

        //return base.Query(this._sbQuery.ToString(), param);
        //     }

        /// <summary>
        /// GET DCP NAME LIST BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist EQP_EVENT_DCP_MST_PP
         */
   //     public DataSet GetEventDCPNameList(string eqpRawID)
   //     {
   //         this._sbQuery.Remove(0, this._sbQuery.Length);

   //         this._sbQuery.AppendFormat("SELECT /* {0}.{1} */ ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
   //         this._sbQuery.Append(" DCP_NAME ");
   //         this._sbQuery.Append(" ,RAWID DCP_RAWID ");
   //         this._sbQuery.Append(" FROM ");
   //         this._sbQuery.Append(" EQP_EVENT_DCP_MST_PP ");
   //         this._sbQuery.Append(" WHERE ");
   //         this._sbQuery.Append(" EQP_RAWID = :EQP_RAWID ");
   //         this._sbQuery.Append(" ORDER BY DCP_NAME ");

   //         LinkedList param = new LinkedList();
   //         param.Add("EQP_RAWID", eqpRawID);

			//return base.Query(this._sbQuery.ToString(), param);
   //     }


        /// <summary>
        /// GET MODEL CD
        /// </summary>
        /// <returns></returns>
        public DataSet GetModelCDList()
        {
            this._sbQuery.Remove(0, this._sbQuery.Length);

            this._sbQuery.AppendFormat(" SELECT /* {0}.{1} */      ", this._myName, System.Reflection.MethodInfo.GetCurrentMethod().Name);
            this._sbQuery.Append("              NAME CODE_NAME     ");
            this._sbQuery.Append("            , CODE CODE_CD       ");
            this._sbQuery.Append("         FROM CODE_MST_PP        ");
            this._sbQuery.Append("        WHERE CATEGORY = 'MODEL' ");

            return base.Query(this._sbQuery.ToString());
        }


        #endregion
    }
}
