using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace BISTel.Common.Business.Server.Condition
{
	public class ConditionTree
	{
		private BISTel.Common.Data.Server.Condition.ConditionTree _condition;

		public ConditionTree()
		{
			this._condition = new BISTel.Common.Data.Server.Condition.ConditionTree();
		}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetEquipmentInformation()
        //{
        //	return this._condition.GetEquipmentInformation();
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetEquipmentModelingInformation()
        //{
        //	return this._condition.GetEquipmentModelingInformation();
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetChamberInformation(string eqpRawID)
        //{
        //	return this._condition.GetChamberInformation(eqpRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetRecipeInformation(string eqpRawID)
        //{
        //	return this._condition.GetRecipeInformation(eqpRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetRecipeStepInformation(string eqpRecipeRawID)
        //{
        //	return this._condition.GetRecipeStepInformation(eqpRecipeRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
  //      public DataSet GetTraceParameterInformation(string eqpRawID)
		//{
		//	return this._condition.GetTraceParameterInformation(eqpRawID);
		//}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetModelingParameterInformation(string category, string eqpRawID, string recipeRawID, string stepRawID)
        //{
        //	DataSet dsParam = new DataSet();

        //	switch (category)
        //	{
        //		case "Trace" :
        //			dsParam = this._condition.GetModelingTraceParameterInformation(eqpRawID, recipeRawID, stepRawID);
        //			break;
        //		case "Summary" :
        //			dsParam = this._condition.GetModelingSummaryParameterInformation(eqpRawID, recipeRawID, stepRawID);
        //			break;
        //		case "EQPSummary" :
        //			dsParam = this._condition.GetModelingEQPSummaryParameterInformation(eqpRawID, recipeRawID);
        //			break;
        //	}

        //	return dsParam;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetModelingParameterInformationByChamber(string category, string eqpRawID)
        //{
        //	DataSet dsParam = new DataSet();

        //	switch (category)
        //	{
        //		case "Trace":
        //			dsParam = this._condition.GetModelingTraceParameterInformationByChamber(eqpRawID);
        //			break;
        //		case "Summary":
        //			dsParam = this._condition.GetModelingSummaryParameterInformationByChamber(eqpRawID);
        //			break;
        //		case "EQPSummary":
        //			dsParam = this._condition.GetModelingEQPSummaryParameterInformationByChamber(eqpRawID);
        //			break;
        //	}

        //	return dsParam;
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetSummaryParameterInformation(string eqpRawID)
        //{
        //	return this._condition.GetTraceParameterInformation(eqpRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetEQPSummaryParameterInformation(string eqpRawID)
        //{
        //	return this._condition.GetEQPSummaryParameterInformation(eqpRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
  //      public DataSet GetMVAInformation(string eqpRawID, string recipeName)
		//{
		//	return this._condition.GetMVAInformation(eqpRawID, recipeName);
  //      }


        #region :DCP TREE LIST 2007_07_25

        /// <summary>
        /// GET MODEL LIST
        /// </summary>
        /// <returns>DataSet</returns>
        public DataSet GetModelList()
        {
            return this._condition.GetModelList();
        }

        /// <summary>
        /// GET VERSION LIST BY MODEL_RAWID
        /// </summary>
        /// <param name="modelRawID">MODEL RAWID</param>
        /// <returns>DataSet</returns>
        public DataSet GetVersionList(string modelRawID)
        {
            return this._condition.GetVersionList(modelRawID);
        }

        /// <summary>
        /// GET EQP LIST BY MODEL RAWID
        /// </summary>
        /// <param name="modelRawID">MODEL RAWID</param>
        /// <returns></returns>
        public DataSet GetEqpList(string modelRawID)
        {
            return this._condition.GetEqpList(modelRawID);
        }

        /// <summary>
        /// GET CHAMBER LIST BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        public DataSet GetChamberList_EQP_PARAM(string eqpRawID)
        {
            return this._condition.GetChamberList_EQP_PARAM(eqpRawID);
        }

        /// <summary>
        /// GET CHAMBER LIST BY EQP RAWID _TRACE PARAM
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        public DataSet GetChamberList_TRACE_PARAM(string eqpRawID)
        {
            return this._condition.GetChamberList_TRACE_PARAM(eqpRawID);
        }

        /// <summary>
        /// GET CHAMBER LIST BY EQP RAWID 
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        public DataSet GetChamberList(string eqpRawID)
        {
            return this._condition.GetChamberList(eqpRawID);
        }

        /// <summary>
        /// GET DCP NAME BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetDCPList(string eqpRawID)
        //{
        //    return this._condition.GetDCPList(eqpRawID);
        //}

        /// <summary>
        /// GET RECIPE NAME BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetRecipeList(string eqpRawID)
        //{
        //    return this._condition.GetRecipeList(eqpRawID);
        //}

        /// <summary>
        /// GET STEP NAME BY RECIPE RAWID
        /// </summary>
        /// <param name="eqpRawID">RECIPE RAWID</param>
        /// <returns></returns>
        public DataSet GetStepList(string recipeRawID)
        {
            return this._condition.GetStepList(recipeRawID);
        }

        /// <summary>
        /// GET PARAMETER LIST BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetParameterList(string eqpRawID)
        //{
        //    return this._condition.GetParameterList(eqpRawID);
        //}

        /// <summary>
        /// GET DCP NAME LIST BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetEventDCPNameList(string eqpRawID)
        //{
        //    return this._condition.GetEventDCPNameList(eqpRawID);
        //}

        /// <summary>
        /// GET MODEL CD
        /// </summary>
        /// <returns></returns>
        public DataSet GetModelCDList()
        {
            return this._condition.GetModelCDList();
        }

        #endregion
    }
}
