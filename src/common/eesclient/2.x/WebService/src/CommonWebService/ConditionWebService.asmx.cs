using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;

using BISTel.Common.Data.Server;
using BISTel.Common.Common;

using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.PeakPerformance.Web.CommonWebService
{
	/// <summary>
	/// ConditionWebService의 요약 설명입니다.
	/// </summary>
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class ConditionWebService : System.Web.Services.WebService
	{
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetEquipmentInformation()
        //{
        //	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetEquipmentInformation();
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetEquipmentModelingInformation()
        //{
        //	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetEquipmentModelingInformation();
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetChamberInformation(string eqpRawID)
        //{
        //	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetChamberInformation(eqpRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetRecipeInformation(string eqpRawID)
        //{
        //	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetRecipeInformation(eqpRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetRecipeStepInformation(string eqpRecipeRawID)
        //{
        //	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetRecipeStepInformation(eqpRecipeRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetTraceParameterInformation(string eqpRawID)
        //{
        //	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetTraceParameterInformation(eqpRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetModelingParameterInformation(string category, string eqpRawID, string recipeRawID, string stepRawID)
        //{
        //	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetModelingParameterInformation(category, eqpRawID, recipeRawID, stepRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetModelingParameterInformationByChamber(string category, string eqpRawID)
        //{
        //	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetModelingParameterInformationByChamber(category, eqpRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetEQPSummaryParameterInformation(string eqpRawID)
        //{
        //	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetEQPSummaryParameterInformation(eqpRawID);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
  //      [WebMethod]
		//public DataSet GetMVAInformation(string eqpRawID, string recipeName)
		//{
		//	return new BISTel.Common.Business.Server.Condition.ConditionTree().GetMVAInformation(eqpRawID, recipeName);
  //      }


        #region :DCP TREE 2007_07_25
        /// <summary>
        /// GET MODEL LIST
        /// </summary>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet GetModelList()
        {
            return new BISTel.Common.Business.Server.Condition.ConditionTree().GetModelList();
        }

        /// <summary>
        /// GET VERSION LIST BY MODEL_RAWID
        /// </summary>
        /// <param name="modelRawID">MODEL RAWID</param>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet GetVersionList(string modelRawID)
        {
            return new BISTel.Common.Business.Server.Condition.ConditionTree().GetVersionList(modelRawID);
        }

        /// <summary>
        /// GET EQP LIST BY MODEL RAWID
        /// </summary>
        /// <param name="modelRawID">MODEL RAWID</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetEqpList(string modelRawID)
        {
            return new BISTel.Common.Business.Server.Condition.ConditionTree().GetEqpList(modelRawID);
        }

        /// <summary>
        /// GET CHAMBER LIST BY EQP RAWID
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetChamberList_EQP_PARAM(string eqpRawID)
        {
            return new BISTel.Common.Business.Server.Condition.ConditionTree().GetChamberList_EQP_PARAM(eqpRawID);
        }

         /// <summary>
        /// GET CHAMBER LIST BY EQP RAWID _TRACE PARAM
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetChamberList_TRACE_PARAM(string eqpRawID)
        {
            return new BISTel.Common.Business.Server.Condition.ConditionTree().GetChamberList_TRACE_PARAM(eqpRawID);
        }

         /// <summary>
        /// GET CHAMBER LIST BY EQP RAWID 
        /// </summary>
        /// <param name="eqpRawID">EQP RAWID</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetChamberList(string eqpRawID)
        {
            return new BISTel.Common.Business.Server.Condition.ConditionTree().GetChamberList(eqpRawID);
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
        //[WebMethod]
        //public DataSet GetDCPList(string eqpRawID)
        //{
        //    return new BISTel.Common.Business.Server.Condition.ConditionTree().GetDCPList(eqpRawID);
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
        //[WebMethod]
        //public DataSet GetRecipeList(string eqpRawID)
        //{
        //    return new BISTel.Common.Business.Server.Condition.ConditionTree().GetRecipeList(eqpRawID);
        //}

        /// <summary>
        /// GET STEP NAME BY RECIPE RAWID
        /// </summary>
        /// <param name="eqpRawID">RECIPE RAWID</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetStepList(string recipeRawID)
        {
            return new BISTel.Common.Business.Server.Condition.ConditionTree().GetStepList(recipeRawID);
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
        //[WebMethod]
        //public DataSet GetParameterList(string eqpRawID)
        //{
        //    return new BISTel.Common.Business.Server.Condition.ConditionTree().GetParameterList(eqpRawID);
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
        //[WebMethod]
        //public DataSet GetEventDCPNameList(string eqpRawID)
        //{
        //    return new BISTel.Common.Business.Server.Condition.ConditionTree().GetEventDCPNameList(eqpRawID);
        //}

        /// <summary>
        /// GET MODEL CD
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetModelCDList()
        {
            return new BISTel.Common.Business.Server.Condition.ConditionTree().GetModelCDList();
        }

        #endregion 

        #region : DynamicCondition Modeling 화면
        [WebMethod]
        public DataSet GetDynamicConditionModeling(byte[] condition) {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.GetDynamicConditionModeling(condition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally {                
            }
            return _ds;
        }
        #endregion

        #region : DynamicCondition Master 정보를 가지고 온다.
        [WebMethod]
        public DataSet getContextMasterId() {
            DataSet _ds = new DataSet();
            try {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getContextMasterId();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
            }
            return _ds;
        }
        #endregion

        #region : DynamicCondition Master 정보의 Detail한 정보를 가지고 온다.
        [WebMethod]
        public DataSet getContextMasterDetail(string context_id) {
            DataSet _ds = new DataSet();
            try {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getContextMasterDetail(context_id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
            }
            return _ds;
        }
        #endregion

        #region : DynamicCondition Master 정보를 Insert, Update, Delete 작업을 한다.
        [WebMethod]
        public int SaveContextMasterId(DataSet saveData) {
            int result = 0;
            try {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                result = dcm.SaveContextMasterId(saveData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
            }
            return result;
        }
        #endregion

        #region : DynamicCondition에서 사용하는 Control들을 가지고 온다.
        [WebMethod]
        public DataSet getConditionControlType() {
            DataSet _ds = new DataSet();
            try
            {
                
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getConditionControlType();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally { 
            
            }
            return _ds;
        }
        #endregion

        #region : DynamicCondition의 모든 데이터들의 링크 테이블(Context_mst_pp) 에 데이터를 저장한다. 참고로 Ctx_condition_mst_pp 테이블에도 저장을 한다.
        [WebMethod]
        public int SaveContextMstPP(byte[] conditionParam, DataSet SpreadParam) {
            int result = 0;
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                result = dcm.SaveContextMstPP(conditionParam, SpreadParam);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally { 
                
            }
            return result;
        }
        #endregion

        #region : DynamicContext의 Context별 부모 Component를 정의한다. 
        [WebMethod]
        public DataSet getCtxColumnMstPp(string rawid) {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getCtxColumnMstPp(rawid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally { 
                
            }
            return _ds;
        }
        #endregion

        #region : CtxColumnMstPp 테이블에 데이터를 저장한다. 
        [WebMethod]
        public int SaveCtxColumnMstPp(DataSet spreadData) {
            int result = 0;
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                result = dcm.SaveCtxColumnMstPp(spreadData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
            }
            return result;
        }
        #endregion

        #region : DynamicCondition의 Setting 값을 가지고 와서 Condition Control을 생성한다.
        [WebMethod]
        public DataSet getConditionBar(string _PageKey)
        {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getConditionBar(_PageKey);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally { 
            
            }
            return _ds;
        }
        #endregion

        #region : DynamicCondition의 Setting 값들을 이용해서 쿼리를 실행한고 Combo박스 및 CheckCombo의 Item에 데이터를 넣어준다.
        [WebMethod]
        public DataSet MakeControlQuery(byte[] bytes)
        {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.MakeControlQuery(bytes);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally { 
                
            }
            return _ds;
        }
        #endregion

        #region : DynamicCondition의 한줄한줄의 데이터들중에서 where 조건을 만족하는 컬럼들에 대한 정보들을 가지고 온다.
        [WebMethod]
        public DataSet getCOMPONENTCOLUMN(string _PageKey, int Context_Rawid) {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getCOMPONENTCOLUMN(_PageKey, Context_Rawid);
            }
            catch (Exception ex) 
            { 
                throw ex;
            }
            finally 
            { 
                
            }
            return _ds;
        }
        #endregion

        #region : DynamicCondition에 해당되는 테이블들의 Column 정보를 가지고 온다.
        [WebMethod]
        public DataSet getCtxColumnInformation(string Rawid) {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getCtxColumnInformation(Rawid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return _ds;
        }
        #endregion

        #region : CTX_SUBCOLUMN_MST_PP 테이블에서 정보를 가지고 온다. 
        [WebMethod]
        public DataSet getCtxSubColumnMstPp(string Rawid)
        {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getCtxSubColumnMstPp(Rawid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return _ds;
        }
        #endregion

        #region : CTX_SUB_COLUMN_MST_PP 테이블에서 수정된 내용을 DB에 저장한다. 
        [WebMethod]
        public int SaveCtxSubColumnMstPp(DataSet spreadData)
        {
            int result = 0;
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                result = dcm.SaveCtxSubColumnMstPp(spreadData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
            }
            return result;
        }
        #endregion

        #region : DynamicCondition과 관련된 테이블의 모든 데이터를 읽어온다. 그리고 스트립트화 시킨다.
        [WebMethod]
        public DataSet getDynamicConditionAllData(string App_Name) {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getDynamicConditionAllData(App_Name);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally { 
                
            }
            return _ds;
        }
        #endregion

        #region : DynamicCondition의 시간에 관련된 데이터를 읽어온다.
        [WebMethod]
        public DataSet getTimeData()
        {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getTimeData();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return _ds;
        }
        #endregion

        #region : MPA 관련 통합 TableList를 가지고 온다.
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet getMPATableList()
        //{
        //    DataSet result = new DataSet();
        //    try
        //    {
        //        DynamicConditionModeling dcm = new DynamicConditionModeling();
        //        result = dcm.getMPATableList();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //    }
        //    return result;
        //}
        #endregion

        #region : MPA 관련 통합 ColumnList를 가지고 온다.
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //[WebMethod]
        //public DataSet getMPAColumnList(string Tablename)
        //{
        //    DataSet result = new DataSet();
        //    try
        //    {
        //        DynamicConditionModeling dcm = new DynamicConditionModeling();
        //        result = dcm.getMPAColumnList(Tablename);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //    }
        //    return result;
        //}
        #endregion

        #region : DynamicCondition에 등록되어 있는 APP LIST를 가지고 온다.
        [WebMethod]
        public DataSet getConditionAppName() {
            DataSet _ds = new DataSet();
            try
            {
                DynamicConditionModeling dcm = new DynamicConditionModeling();
                _ds = dcm.getConditionAppName();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return _ds;
        }
        #endregion
    }
}
