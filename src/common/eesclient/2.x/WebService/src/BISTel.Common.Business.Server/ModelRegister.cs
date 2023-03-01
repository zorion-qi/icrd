using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using BISTel.PeakPerformance.Client.SQLHandler;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;
using BISTel.Common.Data.Server;

/// <summary>
/// Name     : 
/// Contents : 
/// Author   : 
/// Create   : 
/// Modify   : 
/// </summary>
namespace BISTel.Common.Business.Server
{
    public class ModelRegister : DataBase
    {
        #region :Field

        private BISTel.Common.Data.Server.ModelRegister _modelRegister = new BISTel.Common.Data.Server.ModelRegister();

        #endregion

        #region :Model Version Info

        #endregion

        #region :Model Event Info

        /// <summary>
        /// PP_DC_Model_Event_Info 테이블로 부터 EqpModelVersionIndex 에 해당하는 Event 목록을 가져옵니다.
        /// </summary>
        /// <param name="eqpModelVersionIndex">장비모델 버전 인덱스</param>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetModelEventInfoList(string eqpModelVersionIndex)
        //{
        //    return this._modelRegister.GetModelEventInfoList(eqpModelVersionIndex);
        //}

        #endregion

        #region :Model Variable Info

        /// <summary>
        /// PP_DC_Model_Variable_Info 테이블로 부터 EqpModelVersionIndex 에 해당하는 Variable 목록을 가져옵니다.
        /// </summary>
        /// <param name="eqpModelVersionIndex">장비모델 버전 인덱스</param>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetModelVariableInfoList(string eqpModelVersionIndex)
        //{
        //    return this._modelRegister.GetModelVariableInfoList(eqpModelVersionIndex);
        //}

        #endregion

        #region :Model Vid List  

        /// <summary>
        /// MODEL_MST_PP, MODEL_VID_MST_PP 테이블로 부터 VID LIST 에 대한 목록을 가져옵니다
        /// </summary>
        /// <param name="modelRawId">모델에 대한 RAW ID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetModelVidList(string modelRawId)
        //{
        //    return this._modelRegister.GetModelVidList(modelRawId);
        //}

        /// <summary>
        /// MODEL_VER_MST_PP, MODEL_CEID_MST_PP 로 부터 CEID LIST 에 대한 목록을 가져옵니다.
        /// </summary>
        /// <param name="versionRawId">Version 에 대한 RawID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetModelCEIDList(string versionRawId)
        //{
        //    return this._modelRegister.GetModelCEIDList(versionRawId);
        //}

        /// <summary>
        /// VERSION VID 가 존재하는 MODEL VID LIST 를 가져온다.
        /// </summary>
        /// <param name="versionRawId">Version 에 대한 RawID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetModelVersionVidList_Exist(string versionRawId)
        //{
        //    return this._modelRegister.GetModelVersionVidList_Exist(versionRawId);
        //}

        /// <summary>
        /// VERSION VID 가 존재하지 않은 MODEL VID LIST 를 가져온다.
        /// </summary>
        /// <param name="versionRawId">Version 에 대한 RawID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetModelVersionVidList_NotExist(string versionRawId)
        //{
        //    return this._modelRegister.GetModelVersionVidList_NotExist(versionRawId);
        //}

        /// <summary>
        /// Module Model 에 대한 Description 을 변경 한다.
        /// </summary>
        /// <param name="modelRawId">모델에 대한 RAW ID</param>
        /// <returns>DataSet Query Result</returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetModuleModelInfo(string modelRawId)
        //{
        //    return this._modelRegister.GetModuleModelInfo(modelRawId);
        //}

       

        /// <summary>
        /// SaveJobResult
        /// </summary>
        /// <param name="tableName">Target Table Name</param>
        /// <param name="dsInsert">Insert Ds</param>
        /// <param name="dsModify">Modify Ds</param>
        /// <param name="dsDelete">Delete DS</param>
        /// <returns>Success Return 1 else Return 0</returns>
        public int SaveJobResult(string tableName, DataSet dsInsert, DataSet dsModify, DataSet dsModifyWhere, DataSet dsDelete, string[] modifyField, string[] deleteKeyValue)
        {
            try
            {
                this._modelRegister.ParentSQLHandler = this; //Parent Transaction 개체를 Child 개체에 넘김
                base.BeginTrans();

                if (dsDelete != null)
                {
                    this._modelRegister.DeleteFrom(tableName, dsDelete, deleteKeyValue);
                }
                
                if (tableName != "MODEL_LINK_MST_PP")
                {
                    this._modelRegister.ModifyTo(tableName, dsModify,dsModifyWhere, modifyField);
                }

                if (dsInsert != null)
                {
                    this._modelRegister.InsertInto(tableName, dsInsert);
                }
                
                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
                return 0;
            }

            return 1;
        }     


        /// <summary>
        /// CATEGORY 에 대한 CODE LIST검색
        /// </summary>
        /// <param name="category">category</param>
        /// <returns>DataSet</returns>
        public DataSet GetCodeListData(string[] category)
        {
            return this._modelRegister.GetCodeListData(category);
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetLineListData()
        //{
        //    return this._modelRegister.GetLineListData();
        //}

        /// <summary>
        /// Line List
        /// </summary>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetLineListDataFromMES()
        //{
        //    return this._modelRegister.GetLineListDataFromMES();
        //}

        /// <summary>
        /// EQP REGISTER EQP INFO
        /// </summary>
        /// <param name="areaCD">AREA CD</param>
        /// <param name="eqpModel">EQP MODEL</param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetEQPRegisterInfo(string areaCD, string eqpModel)
        //{
        //    return this._modelRegister.GetEQPRegisterInfo(areaCD, eqpModel);
        //}

        /// <summary>
        /// MES EQP 정보를 얻어온다.
        /// </summary>
        /// <param name="areaCD"></param>
        /// <param name="eqpModel"></param>
        /// <returns></returns>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetMESEQPRegisterInfo(string areaCD, string eqpModel)
        //{
        //    return this._modelRegister.GetMESEQPRegisterInfo(areaCD, eqpModel);
        //}

        /// <summary>
        /// Get CodeValue by Category
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        public DataSet GetCodeValue(string category)
        {
            return this._modelRegister.GetCodeValue(category);
        }

        public DataSet GetEqpRegisterComboValue_ModelName()
        {
            return this._modelRegister.GetEqpRegisterComboValue_ModelName();
        }

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetEqpRegisterComboValue_ModuleModel(string modelRawId)
        //{
        //    return this._modelRegister.GetEqpRegisterComboValue_ModuleModel(modelRawId);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetEqpRegisterComboValue_EQPIdFromMES(string line, string areaCD, string eqpModel)
        //{
        //    return this._modelRegister.GetEqpRegisterComboValue_EQPIdFromMES(line,areaCD,eqpModel);
        //}
       
        #endregion 
    }
}
