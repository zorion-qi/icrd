using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.eSPC.Common;
using BISTel.eSPC.Business.Server;
using BISTel.eSPC.Data.Server;
using BISTel.eSPC.Data.Server.Analysis;
using BISTel.eSPC.Data.Server.Common;
using BISTel.eSPC.Data.Server.Compare;
using BISTel.eSPC.Data.Server.History;
using BISTel.eSPC.Data.Server.Modeling;
using BISTel.eSPC.Data.Server.OCAP;
using BISTel.eSPC.Data.Server.QualityControl;
using BISTel.eSPC.Data.Server.Report;
using BISTel.eSPC.Data.Server.Tool;


namespace eSPCWebService
{
    /// <summary>
    /// Summary description for eSPCWebService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class eSPCWebService : System.Web.Services.WebService
    {

        #region : Field

        private DataSet _ds;
        private bool _bSuccess = false;

        #endregion

        [WebMethod]
        public string HelloWorld()
        {
            return "Hello World";
        }


        [WebMethod]
        public DataSet GetTableSchemaInfo(string sTableName)
        {
            try
            {
                CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
                this._ds = server.GetTableSchemaInfo(sTableName);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataTable GetTableSchema(string sTableName)
        {
            DataTable dtSchema = new DataTable();

            try
            {
                CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
                dtSchema = server.GetTableSchema(sTableName);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dtSchema;
        }

        #region : SPC MODEL

        [WebMethod]
        public DataSet GetSPCModel(byte[] param)
        {
            try
            {
                ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
                this._ds = server.GetSPCModel(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        //MET Model
        [WebMethod]
        public DataSet GetMETSPCModel(byte[] param)
        {
            try
            {
                ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
                this._ds = server.GetMETSPCModel(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        //


        [WebMethod]
        public DataSet GetSPCModelList(string lineRawID, string areaRawID, string eqpModel, string paramAlias, string paramTypeCd, bool useComma)
        {
            try
            {
                SPCModelCompareData server = (SPCModelCompareData)DataServerFactory.GetInstance().GetDataServer("SPCModelCompareData");

                this._ds = server.GetSPCModelList(lineRawID, areaRawID, eqpModel, paramAlias, paramTypeCd, useComma);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCSpecAndRule(string[] modelConfigRawIDs)
        {
            try
            {
                SPCModelCompareData server = (SPCModelCompareData)DataServerFactory.GetInstance().GetDataServer("SPCModelCompareData");
                this._ds = server.GetSPCSpecAndRule(modelConfigRawIDs);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCSpecAndRuleOfHistory(string modelConfigRawid, string[] versions)
        {
            try
            {
                SPCModelHistoryData server = (SPCModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCModelHistoryData");
                this._ds = server.GetSPCSpecAndRuleOfHistory(modelConfigRawid, versions);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModelOfLines(string[] lineRawid, string[] areaRawid, string eqpModelName, string paramTypeCD, string filterValue)
        {
            try
            {
                ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
                this._ds = server.GetSPCModelOfLines(lineRawid, areaRawid, eqpModelName, paramTypeCD, filterValue);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// 2009-10-26 bskwon√ﬂ∞°
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetSPCModelContext(byte[] param)
        {
            try
            {
                ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
                this._ds = server.GetSPCModelContext(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }



        [WebMethod]
        public DataSet GetSPCDefaultModelData(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCDefaultModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet GetSPCModelData(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModelVersionData(string modelConfigRawid, string version)
        {
            try
            {
                SPCModelHistoryData server = (SPCModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCModelHistoryData");
                this._ds = server.GetSPCModelVersionData(modelConfigRawid, version);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModelsData(string[] modelRawids, bool useComma)
        {
            try
            {
                SPCDataExport server = (SPCDataExport)DataServerFactory.GetInstance().GetDataServer("SPCDataExport");
                this._ds = server.GetSPCModelsData(modelRawids, useComma);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        
        public DataSet GetSPCModelDatabyChartID(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCModelDatabyChartID(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCCalcModelData(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCCalcModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        //SPC-812 SPC Calculation
        [WebMethod]
        public DataSet GetSPCCalcModelDataSave(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCCalcModelDataSave(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;

        }
        //

        [WebMethod]
        public DataSet GetATTSPCCalcModelDataSave(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
                this._ds = server.GetATTSPCCalcModelDataSave(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;

        }

        [WebMethod]
        public DataSet GetSPCCalcModelDataPopup(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCCalcModelDataPopup(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        //SPC-704
        [WebMethod]
        public DataSet GetSPCMulCalcModelDataPopup(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCMulCalcModelDataPopup(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCParamList(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCParamList(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet SaveSPCModelData(byte[] param)
        {
            try
            {
                BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness();
                this._ds = spcModelBusiness.SaveSPCModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool SaveSPCModelSpecData(byte[] param)
        {
            bool bResult = false;
            try
            {
                BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness();

                bResult = spcModelBusiness.SaveSPCModelSpecData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }

            return bResult;
        }

        [WebMethod]
        public bool SaveSPCCalcModelData(byte[] param)
        {
            bool bResult = false;
            try
            {
                BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness();
                bResult = spcModelBusiness.SaveSPCCalcModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }

            return bResult;
        }

        [WebMethod]
        public bool SaveSPCMulitiCalcModelData(byte[] param)
        {
            bool bResult = false;
            try
            {
                BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness();
                bResult = spcModelBusiness.SaveSPCMultiCalcModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
            return bResult;
        }

        [WebMethod]
        public DataSet DeleteSPCModel(byte[] param)
        {
            try
            {
                BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness();
                this._ds = spcModelBusiness.DeleteSPCModel(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteSPCModelConfig(byte[] param)
        {
            try
            {
                BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness();
                this._ds = spcModelBusiness.DeleteSPCModelConfig(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCRuleMasterData(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCRuleMasterData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCContextKeyTableAndColumns()
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCContextKeyTableAndColumns();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCContextValueList(string sTableName, string sColumnName, string sDisplayColumns, string sWhereCondition, string sWhereValue)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCContextValueList(sTableName, sColumnName, sDisplayColumns, sWhereCondition, sWhereValue);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public string CheckDuplicateSPCModelName(byte[] param)
        {
            string strResult = "";
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                strResult = server.CheckDuplicateSPCModelName(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return strResult;
        }

        [WebMethod]
        public string CheckDuplicateSPCModel(byte[] param)
        {
            string strResult = "";
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                strResult = server.CheckDuplicateSPCModel(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return strResult;
        }

        [WebMethod]
        public DataSet GetSPCCalcContextKey(byte[] param)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCCalcContextKey(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion


        #region Common

        /// <summary>
        /// Get default data settings.
        /// </summary>
        /// <returns>Default data settings that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetDefaultSettingData()
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = server.QueryDefaultSettingData();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Get custom data setttings.
        /// </summary>
        /// <param name="baData">spec rawid,data category cd,spec type cd,key type</param>
        /// <returns>Custom data settings that data type is DataSet </returns>
        [WebMethod]
        public DataSet GetCustomSettingData(byte[] baData)
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
            try
            {
                this._ds = server.QuerySPECSettingData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        /// <summary>
        /// Gets auto calculation data.
        /// </summary>
        /// <returns>Auto calculation data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetAutoCalculationData()
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
            try
            {
                this._ds = server.QueryAutoCalculationData();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public void GetPreConnection()
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
            server.GetPreConnection();
        }

        #endregion

        #region : Condition

        /// <summary>
        /// Gets line information
        /// </summary>
        /// <param name="baData">Site</param>
        /// <returns>Site information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetSite(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            try
            {
                this._ds = server.GetSite(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        /// <summary>
        /// Gets Fab information
        /// </summary>
        /// <param name="baData">Site</param>
        /// <returns>Fab information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetFab(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            try
            {
                this._ds = server.GetFab(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets line information
        /// </summary>
        /// <param name="baData">Site</param>
        /// <returns>Line information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetLine(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetLine(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets area information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Line</param>
        /// <returns>Area information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetArea(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetArea(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets equipment model information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Line, Area</param>
        /// <returns>Equipment model information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetEqpModel(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetEqpModel(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets equipment information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Line, Area, EQP Model</param>
        /// <returns>Equipment information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetEQP(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetEQP(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets DCP information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Line, Area, EQP Model, EQP ID</param>
        /// <returns>DCP information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetDCP(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetDCP(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets module information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Line, Area, EQP Model, EQP ID, DCP ID</param>
        /// <returns>Module information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetModuleByEQP(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetModuleByEQP(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets sub module information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Module</param>
        /// <returns>Sub module information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetSubModuleByEQP(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetSubModuleByEQP(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets module information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Line, Area, EQP Model, EQP ID, DCP ID</param>
        /// <returns>Module information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetModule(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetModule(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets product information that meets the conditions. 
        /// </summary>
        /// <param name="baData">EQP ID, Module ID</param>
        /// <returns>Product information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetProduct(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetProduct(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets recipe information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Module ID, Product ID</param>
        /// <returns>Recipe information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetRecipe(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetRecipe(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }



        /// <summary>
        /// Gets recipe information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Module ID, Product ID</param>
        /// <returns>Recipe information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetSubstrate(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetSubstrate(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets the group from the parameter.
        /// </summary>
        /// <param name="baData">Parameter</param>
        /// <returns>Group list that data type is DataSet</returns>
        /*[WebMethod]
        public DataSet GetParamGroup(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetParamGroup(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }*/

        /// <summary>
        /// Gets the parameter from the group information.
        /// </summary>
        /// <param name="baData">Parameter</param>
        /// <returns>Parameter list that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetParamByGroup(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetParamByGroup(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets the specification value from the parameter.
        /// </summary>
        /// <param name="baData">Parameter</param>
        /// <returns>Parameter specification value that data type is DataSet</returns>
        ///
        /// [eSPCC_SEL_068] SQL Migration to ANSISQL
        ///  Edward 2021.03.05
        ///  Don't exist EQP_TRACE_SPEC_MST_FDC.EQP_TRACE_PARAM_RAWID Column

            /*
        [WebMethod]
        public DataSet GetParamSpec(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetParamSpec(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }*/

        /// <summary>
        /// Gets specification information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Module ID, DCP ID, Recipe ID, Spec Exist</param>
        /// <returns>Parameter information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetParameter(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetParameter(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets multivariate model information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Module ID</param>
        /// <returns>Multivariate Model information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetMultivariateModel(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetMultivariateModel(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets step information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Recipe ID, Spec Exist</param>
        /// <returns>Step information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetRecipeStep(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetRecipeStep(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets information about the step of equipment that you select. 
        /// </summary>
        /// <param name="baData">Module Rawid, Recipe Rawid</param>
        /// <returns>Step information that data type is DataSet</returns>
        [WebMethod]
        private DataSet GetRecipeStepByEQP(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.QueryRecipeStepByEQP(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets information about the all step.
        /// </summary>
        /// <param name="baData">Recipe Rawid</param>
        /// <returns>Step information that data type is DataSet</returns>
        /*[WebMethod]
        public DataSet GetAllStep(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetAllStep(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }*/

        /// <summary>
        /// Gets Lot ID.
        /// </summary>
        /// <param name="btdata">None</param>
        /// <returns>Lot information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetLotIDList(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.GetLotIDList(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        /// <summary>
        /// Of the compressed trace data, gets trace data that meets the conditions, and gets also information about the trace data.
        /// </summary>
        /// <param name="btdata">Module ID, Recipe ID, Start Date, End Date</param>
        /// <returns>Trace data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetTraceLotHistory(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.GetTraceLotHistory(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        /// <summary>
        /// Of the compressed trace data, gets trace data that meets the conditions, and gets also information about the trace data.
        /// </summary>
        /// <param name="btdata">Module ID, Recipe ID, Start Date, End Date</param>
        /// <returns>Trace data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetTraceSubstrateHistory(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.GetTraceSubstrateHistory(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        /// <summary>
        /// Of the compressed trace data, gets trace data that meets the conditions and specified lot ID, and gets also information about the trace data.
        /// </summary>
        /// <param name="btdata">Line, Area, EQP Model, Module ID, Recipe ID</param>
        /// <returns>Trace data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetTraceLotHistoryByLot(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.GetTraceLotHistoryByLot(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        /// <summary>
        /// Of the compressed trace data, gets trace data that meets the conditions and specified lot ID, and gets also information about the trace data.
        /// </summary>
        /// <param name="btdata">Line, Area, EQP Model, Module ID, Recipe ID</param>
        /// <returns>Trace data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetTraceSubstrateHistoryByLot(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.GetTraceSubstrateHistoryByLot(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        /// <summary>
        /// Gets information about the step of equipment that meets the conditions. 
        /// </summary>
        /// <param name="btdata">Line, EQP ID</param>
        /// <returns>Step information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetRecipeStepInfos(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.QueryRecipeStepInfos(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }


        #region SPC


        [WebMethod]
        public DataSet GetSPCOperation(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.GetSPCOperation(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }


        [WebMethod]
        public DataSet GetSPCProduct(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.GetSPCProduct(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        [WebMethod]
        public DataSet GetSPCEQP(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.GetSPCEQP(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }



        [WebMethod]
        public DataSet GetParamName(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = server.GetParamName(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        #endregion

        #endregion

        #region : CODE

        /// <summary>
        /// Gets the value of code that belongs to the category.
        /// </summary>
        /// <param name="baData">Category, Code List, USE_YN, DEFAULT_COL</param>
        /// <returns>Code data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetCodeData(byte[] baData)
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
            
            try
            {
                this._ds = server.QueryCodeData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Deletes or modifies the value of pre-defined code.
        /// </summary>
        /// <param name="baData">Code Data, User Rawid</param>
        /// <returns>Save result</returns>
        [WebMethod]
        public DataSet SaveCodeData(byte[] baData)
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = server.SaveCodeData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : Web.Config Read

        /// <summary>
        /// Gets values from web.config by means of keys.
        /// </summary>
        /// <param name="name">app name</param>
        /// <returns>Value</returns>
        [WebMethod(Description = "Get Web Config")]
        public string GetWebConfig(string key)
        {
            string data = string.Empty;
            try
            {
                data = WebConfigHandler.getInstance().GetValue(key);
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return data;
        }


        #endregion


        #region : TIBRV Message Send Request
        /// <summary>
        /// Gets configurations to connection.
        /// </summary>
        /// <param name="btdata">Target Name</param>
        /// <returns>configurations</returns>
        [WebMethod]
        public DataSet GetTargetConfig(byte[] btdata)
        {
            InterfaceData server = (InterfaceData)DataServerFactory.GetInstance().GetDataServer("InterfaceData");
            try
            {
                this._ds = server.QueryTargetConfig(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion


        #region OCAP


        /// <summary>
        /// OCAP Data Save
        /// </summary>
        /// <param name="baData"></param>
        /// <returns>true/false</returns>
        [WebMethod]
        public bool SaveOCAP(byte[] baData)
        {
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");
            try
            {
                this._bSuccess = server.UpdateOCAPDate(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }


        /// <summary>
        ///  Get OCAP Context List raw data.
        /// </summary>
        /// <param name="baData">LINE,START_DATE,END_DATE,PARAMETER_CHARACTERISTIC</param>
        /// <returns>OCAP data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetOCAPList(byte[] baData)
        {
            BISTel.eSPC.Business.Server.OCAP.OCAPBiz ocapBiz = new BISTel.eSPC.Business.Server.OCAP.OCAPBiz();

            try
            {
                this._ds = ocapBiz.GetOCAPList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }




        /// <summary>
        /// OCAP Data Save
        /// </summary>
        /// <param name="baData"></param>
        /// <returns>true/false</returns>
        [WebMethod]
        public DataSet GetOCAPDetails(byte[] baData)
        {
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");

            try
            {
                this._ds = server.GetOCAPDetails(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        

        [WebMethod]
        public DataSet GetOCAPCommentList(string[] OOCRawid)
        {
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");

            try
            {
                this._ds = server.GetOCAPCommentList(OOCRawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetOCAPCommentList_New(byte[] baData)
        {
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");

            try
            {
                this._ds = server.GetOCAPCommentList_New(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet getGroupInfoByChartId(string chartId)
        {
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");

            try
            {
                this._ds = server.getGroupInfoByChartId(chartId);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetModelRawidByConfigRawid(byte[] baData)
        {
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");

            try
            {
                this._ds = server.GetModelRawidByConfigRawid(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModelInfoByConfigRawid(byte[] baData)
        {
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");

            try
            {
                this._ds = server.GetSPCModelInfoByConfigRawid(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region Ppk Report

        [WebMethod]
        public DataSet GetProcessCapabilityList(byte[] baData)
        {
            ProcessCapabilityData server = (ProcessCapabilityData)DataServerFactory.GetInstance().GetDataServer("ProcessCapabilityData");
            
            try
            {
                this._ds = server.GetProcessCapabilityList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet GetPpkReport(byte[] baData)
        {
            BISTel.eSPC.Business.Server.Report.ProcessCapabilityBiz pcData = new BISTel.eSPC.Business.Server.Report.ProcessCapabilityBiz();

            try
            {
                this._ds = pcData.GetPpkReport(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetOperationID(byte[] baData)
        {
            ProcessCapabilityData server = (ProcessCapabilityData)DataServerFactory.GetInstance().GetDataServer("ProcessCapabilityData");
            try
            {
                this._ds = server.GetOperationID(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }
        #endregion


        #region SPC Control Chart

        [WebMethod]
        public DataSet GetSPCModelConfigSearch(byte[] baData)
        {
            SPCControlChartData server = (SPCControlChartData)DataServerFactory.GetInstance().GetDataServer("SPCControlChartData");
            
            try
            {
                this._ds = server.GetSPCModelConfigSearch(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCReCalculationAfterPM(byte[] buffer)
        {
            SPCControlChartData server = (SPCControlChartData)DataServerFactory.GetInstance().GetDataServer("SPCControlChartData");
            
            try
            {
                this._ds = server.GetSPCReCalculationAfterPM(buffer);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet GetSPCControlChartData(byte[] baData)
        {
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetSPCControlChartData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool IsPassedCompress(byte[] baData)
        {
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();
            bool isPassedComp = true;
            try
            {
                isPassedComp = bizControlChart.IsPassedCompress(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return isPassedComp;
        }

        [WebMethod]
        public DataSet GetTRXChartData(byte[] baData, bool isPassedComp)
        {
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetTRXChartData(baData, isPassedComp);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTempChartData(byte[] baData, bool isPassedComp)
        {
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetTempChartData(baData, isPassedComp);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSumTempChartData(byte[] baData, bool isPassedComp)
        {
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetSumTempChartData(baData, isPassedComp);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCControlChartData2(byte[] baData)
        {
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetSPCControlChartData2(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        //SPC-704 MultiCac
        [WebMethod]
        public DataSet GetSPCMulControlChartData(byte[] baData)
        {
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetSPCMulControlChartData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;

        }


        [WebMethod]
        public DataSet GetSPCChartViewData(byte[] baData)
        {
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetSPCChartViewData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetMetEQPData(byte[] baData)
        {
            SPCControlChartData server = (SPCControlChartData)DataServerFactory.GetInstance().GetDataServer("SPCControlChartData");
            
            try
            {
                this._ds = server.GetMetEQPData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool SaveToggleInformation(string[] rawIDs, string[] toggles, string[] modelConfigRawIDs, string[] spcDataDttses, string[] toggleYNs)
        {
            SPCControlChartData server = (SPCControlChartData)DataServerFactory.GetInstance().GetDataServer("SPCControlChartData");
            
            try
            {
                return server.SaveToggleInformation(rawIDs, toggles, modelConfigRawIDs, spcDataDttses, toggleYNs);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
        }

        /// <summary>
        ///  Get compressed OCAP raw data.
        /// </summary>
        /// <param name="baData">LINE,START_DATE,END_DATE,PARAMETER_CHARACTERISTIC</param>
        /// <returns>OCAP data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetDataTRXData(byte[] baData)
        {
            BISTel.eSPC.Business.Server.Report.ProcessCapabilityBiz bizData = new BISTel.eSPC.Business.Server.Report.ProcessCapabilityBiz();

            try
            {
                this._ds = bizData.GetDataTRXData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTrxBLOBFile(byte[] baData)
        {
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizData = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();

            try
            {
                this._ds = bizData.GetTrxBLOBFile(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        #endregion

        #region EQP_MST_PP


        [WebMethod]
        public DataSet GetEQPInfo(byte[] baData)
        {
            ProcessCapabilityData server = (ProcessCapabilityData)DataServerFactory.GetInstance().GetDataServer("ProcessCapabilityData");
            try
            {
                this._ds = server.GetProcessCapabilityList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion



        #region Analysis

        /**
         * [eSPCC_SEL_015] SQL Migration to ANSISQL
         * Edward 2021.03.05
         * Don't exist CHART_VW_SPC.PARAM_LIST Column

        [WebMethod]
        public DataSet GetParamList(byte[] baData)
        {
            AnalysisData server = (AnalysisData)DataServerFactory.GetInstance().GetDataServer("AnalysisData");
            try
            {
                this._ds = dacData.GetParamList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }*/

        [WebMethod]
        public string[] GetParamListHavingSPCModel(string locationRawID, string areaRawID, string eqpModel, string paramTypeCD)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            
            try
            {
                return server.GetParamListHavingSPCModel(locationRawID, areaRawID, eqpModel, paramTypeCD);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return null;
        }

        [WebMethod]
        public DataSet GetAnalysisLine(byte[] baData)
        {
            AnalysisData server = (AnalysisData)DataServerFactory.GetInstance().GetDataServer("AnalysisData");
            
            try
            {
                this._ds = server.GetAnalysisLine(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetAnalysisArea(byte[] baData)
        {
            AnalysisData server = (AnalysisData)DataServerFactory.GetInstance().GetDataServer("AnalysisData");
            try
            {
                this._ds = server.GetAnalysisArea(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet GetAnalysisTargetMachine(byte[] baData)
        {
            AnalysisData server = (AnalysisData)DataServerFactory.GetInstance().GetDataServer("AnalysisData");
            try
            {
                this._ds = server.GetAnalysisTargetMachine(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }




        #endregion

        #region MultiData

        /**
         * [eSPCC_SEL_021] SQL Migration to ANSISQL
         * Edward 2021.03.05
         * Don't exist PROBEDATA_OPERATION Table
         
        [WebMethod]
        public DataSet GetIsNullMultiOperation(byte[] baData)
        {
            AnalysisData server = (AnalysisData)DataServerFactory.GetInstance().GetDataServer("AnalysisData");
            try
            {
                this._ds = dacData.GetIsNullMultiOperation(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
            */

        /**
        * [eSPCC_SEL_022] SQL Migration to ANSISQL
        * [eSPCC_SEL_023] SQL Migration to ANSISQL
        * Edward 2021.03.05
        * Don't exist PROBEDATA_SUMMARY Table
        
        [WebMethod]
        public DataSet GetMultiData(byte[] baData)
        {
            AnalysisData server = (AnalysisData)DataServerFactory.GetInstance().GetDataServer("AnalysisData");
            try
            {
                this._ds = dacData.GetMultiData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
            */

        /*[WebMethod]
        public string GetMOCVDName(byte[] baData)
        {
            AnalysisData server = (AnalysisData)DataServerFactory.GetInstance().GetDataServer("AnalysisData");
            string sRtn = string.Empty;
            try
            {
                sRtn = dacData.GetMOCVDName(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return sRtn;
        }*/





        #endregion

        #region Condition Context
        [WebMethod]
        public DataSet GetSPCContextList(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            
            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetSPCContextList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetSiteForCondition()
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetSiteForCondition();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }
        
        [WebMethod]
        public DataSet GetFabForCondition(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetFabForCondition(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetLineForCondition(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetLineForCondition(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetAreaForCondition(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetAreaForCondition(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetEqpModelForCondition(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetEqpModelForCondition(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetMETSPCModeList2(string locationRawid, string areaRawid, string eqpModel, string paramTypeCD)
        {
            LinkedList llstData = new LinkedList();

            llstData.Add(Definition.CONDITION_KEY_LINE_RAWID, locationRawid);
            llstData.Add(Definition.CONDITION_KEY_AREA_RAWID, areaRawid);
            llstData.Add(Definition.CONDITION_KEY_EQP_MODEL, eqpModel);
            llstData.Add(Definition.CONDITION_KEY_PARAM_TYPE_CD, paramTypeCD);

            try
            {
                ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
                this._ds = server.GetMETSPCModel(llstData.GetSerialData());
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModeList2(string locationRawid, string areaRawid, string eqpModel, string paramTypeCD)
        {
            LinkedList llstData = new LinkedList();

            llstData.Add(Definition.CONDITION_KEY_LINE_RAWID, locationRawid);
            llstData.Add(Definition.CONDITION_KEY_AREA_RAWID, areaRawid);
            llstData.Add(Definition.CONDITION_KEY_EQP_MODEL, eqpModel);
            llstData.Add(Definition.CONDITION_KEY_PARAM_TYPE_CD, paramTypeCD);

            try
            {
                ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
                this._ds = server.GetSPCModel(llstData.GetSerialData());
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion 



        #region GetContextType : OCAP_VIEW : Context Info, SPC Control Chart : Information
        [WebMethod]
        public DataSet GetContextType(byte[] baData)
        {
            SPCControlChartData server = (SPCControlChartData)DataServerFactory.GetInstance().GetDataServer("SPCControlChartData");

            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetContextType(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }
        #endregion 

        [WebMethod]
        public bool SaveInterlockYN(byte[] baData)
        {
            bool bResult = false;
            BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness spcModelBiz = new BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness();
            
            try
            {
                bResult = spcModelBiz.SaveInterlockYN(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return bResult;
        }

        [WebMethod]
        public DataSet GetProductIDMappingData()
        {
            DataSet dsReturn = new DataSet();
            SPCMigrationData server = (SPCMigrationData)DataServerFactory.GetInstance().GetDataServer("SPCMigrationData");
            
            try
            {
                dsReturn = server.GetProductIDMappingData();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return dsReturn;
        }

        [WebMethod]
        public DataSet GetSPCBLOBData(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            SPCMigrationData server = (SPCMigrationData)DataServerFactory.GetInstance().GetDataServer("SPCMigrationData");

            try
            {
                dsReturn = server.GetSPCBLOBData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return dsReturn;
        }

        [WebMethod]
        public bool ModifySPCBLOBData(byte[] param)
        {
            bool bResult = false;
            SPCMigrationData server = (SPCMigrationData)DataServerFactory.GetInstance().GetDataServer("SPCMigrationData");

            try
            {
                bResult = server.ModifySPCBLOBData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
            return bResult;
        }

        [WebMethod]
        public DataSet GetSPCTempTrxData(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            SPCMigrationData server = (SPCMigrationData)DataServerFactory.GetInstance().GetDataServer("SPCMigrationData");

            try
            {
                dsReturn = server.GetSPCTempTrxData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return dsReturn;
        }

        [WebMethod]
        public bool ModifySPCTempTrxData(byte[] param)
        {
            bool bResult = false;
            SPCMigrationData server = (SPCMigrationData)DataServerFactory.GetInstance().GetDataServer("SPCMigrationData");

            try
            {
                bResult = server.ModifySPCTempTrxData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
            return bResult;
        }

        [WebMethod]
        public DataSet GetSPCOOCData(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            SPCMigrationData server = (SPCMigrationData)DataServerFactory.GetInstance().GetDataServer("SPCMigrationData");

            try
            {
                dsReturn = server.GetSPCOOCData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return dsReturn;
        }

        [WebMethod]
        public bool ModifySPCOOCData(byte[] param)
        {
            bool bResult = false;
            SPCMigrationData server = (SPCMigrationData)DataServerFactory.GetInstance().GetDataServer("SPCMigrationData");

            try
            {
                bResult = server.ModifySPCOOCData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
            return bResult;
        }

        [WebMethod]
        public DataSet GetSPCModelContextData(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            SPCMigrationData server = (SPCMigrationData)DataServerFactory.GetInstance().GetDataServer("SPCMigrationData");

            try
            {
                dsReturn = server.GetSPCModelContextData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return dsReturn;
        }

        [WebMethod]
        public bool ModifySPCModelContextData(byte[] param)
        {
            bool bResult = false;
            SPCMigrationData server = (SPCMigrationData)DataServerFactory.GetInstance().GetDataServer("SPCMigrationData");

            try
            {
                bResult = server.ModifySPCModelContextData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
            return bResult;
        }

        [WebMethod]
        public DataSet GetGroupContextValue(byte[] param)
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
            
            try
            {
                dsReturn = server.GetGroupContextValue(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return dsReturn;
        }

        [WebMethod]
        public DataSet SearchByArea(byte[] param)
        {
            DataSet dsReturn = null;
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsReturn = server.SearchByArea(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }


        [WebMethod]
        public DataSet CopyModelInfo(byte[] param)
        {
            DataSet dsReturn = null;
            BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness();

            try
            {
                dsReturn = spcModelBusiness.CopyModelInfo(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        [WebMethod]
        public DataSet SearchByAreaSPCModelName(byte[] param)
        {
            DataSet dsReturn = null;
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsReturn = server.SearchByAreaSPCModelName(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        [WebMethod]
        public DataSet FindAnnotationOCAP(byte[] param)
        {
            DataSet dsReturn = null;
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");

            try
            {
                dsReturn = server.FindAnnotationOCAP(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        [WebMethod]
        public string GetSPCParamType(byte[] baData)
        {
            string sParamType = string.Empty;
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            
            try
            {
                sParamType = server.GetSPCParamType(baData);

            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return sParamType;
        }

        //added by enkim 2012.10.05 SPC-910

        [WebMethod]

        public bool GetUseNormalValuebyChartID(byte[] param)
        {
            bool bResult = false;
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                bResult = server.GetUseNormalValuebyChartID(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return bResult;
        }

        //added end SPC-910

        #region : SPC_MODEL_CONFIG_HISTORY

        [WebMethod]
        public DataSet GetSPCModelContextInfo(byte[] baData)
        {
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
            
            try
            {
                this._ds = server.GetSPCModelContextInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCModelHistoryInfo(byte[] baData)
        {
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                this._ds = server.GetSPCModelHistoryInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public int GetTheNumberOfSubConfigOfModel(string modelConfigRawid)
        {
            SPCControlChartData server = (SPCControlChartData)DataServerFactory.GetInstance().GetDataServer("SPCControlChartData");
            
            try
            {
                return server.GetTheNumberOfSubConfigOfModel(modelConfigRawid);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return -1;
        }

        [WebMethod]
        public DataTable GetSPCModelVersionHistory(string spcModelRawid)
        {
            SPCModelHistoryData server = (SPCModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCModelHistoryData");
            
            try
            {
                return server.GetVersionHistory(spcModelRawid);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return null;
        }

        [WebMethod]
        public string GetSPCLastestVersion(string chartID)
        {
            SPCModelHistoryData server = (SPCModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCModelHistoryData");

            try
            {
                return server.GetSPCLastestVersion(chartID);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return string.Empty;
        }

        [WebMethod]
        public bool DeleteSPCModelHistory(byte[] baData)
        {
            bool bResult = true;
            SPCModelHistoryData server = (SPCModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCModelHistoryData");

            try
            {
                bResult = server.DeleteSPCModelHistory(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return bResult;
        }

        [WebMethod]
        public DataSet GetTargetConfigSpecData(string[] targetList)
        {
            DataSet dsResult = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
            
            try
            {
                dsResult = server.GetTargetConfigSpecData(targetList);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }


            return dsResult;
        }
        [WebMethod]
        public DataSet GetSourseConfigSpecData(string sourceRawid)
        {
            DataSet dsResult = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsResult = server.GetSourceConfigSpecData(sourceRawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return dsResult;
        }

        //SPC-678
        [WebMethod]
        public DataSet GetLastTRXDataDTTs(string modelConfigRawid)
        {
            DataSet dsResult = new DataSet();
            BISTel.eSPC.Business.Server.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.Report.SPCControlChartBiz();
            try
            {
                dsResult = bizControlChart.GetLastTRXDataDTTs(modelConfigRawid);
            }
            catch
            {
            }
            return dsResult;
        }
        #endregion

        //SPC-703 by Louis
        [WebMethod]
        public DataSet GetOCAPCommends(string ocapRawid)
        {
            DataSet dsResult = new DataSet();
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");
            try
            {
                dsResult = server.GetOOCCommentList(ocapRawid);
            }
            catch
            {
            }
            return dsResult;
        }

        //SPC_679 2012.11.27 added by enkim
        [WebMethod]
        public string GetParamAlias(byte[] baData)
        {
            string strParamAlias = "";
            SPCControlChartData server = (SPCControlChartData)DataServerFactory.GetInstance().GetDataServer("SPCControlChartData");
            
            try
            {
                strParamAlias = server.GetParamAlias(baData);
            }
            catch
            {
            }
            return strParamAlias;
        }
        //added end

        //SPC-929, KBLEE, START
        /// <summary>
        /// Get Compressed Summary Data
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetEqpSummaryTrxFileData(byte[] badata)
        {
            BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness sumBiz = new BISTel.eSPC.Business.Server.Modeling.SPCModelBusiness();

            try
            {
                this._ds = sumBiz.GetEQPSummaryData(badata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        //SPC-929, KBLEE, END

        //SPC-929, KBLEE, START
        [WebMethod]
        public DataSet GetEqpModuleInfoByParamAlias(byte[] badata)
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
            
            try
            {
                dsReturn = server.GetEqpModuleInfoByParamAlias(badata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }
        //SPC-929, KBLEE, END

        //SPC-929, KBLEE, START
        [WebMethod]
        public DataSet GetRecipeStepByEqpModuleId(byte[] badata)
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsReturn = server.GetRecipeStepByEqpModuleId(badata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }
        //SPC-929, KBLEE, END

        //SPC-929, KBLEE, START
        [WebMethod]
        public DataSet GetConfigInfoByRawId(byte[] badata)
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsReturn = server.GetConfigInfoByRawId(badata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }
        //SPC-929, KBLEE, END

        //SPC-929, KBLEE, START
        [WebMethod]
        public DataSet GetModuleNameByModuleId(byte[] badata)
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsReturn = server.GetModuleNameByModuleId(badata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }
        //SPC-929, KBLEE, END

        //SPC-930, KBLEE, START
        [WebMethod]
        public DataSet GetRuleListByChartType(byte[] badata)
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsReturn = server.GetRuleListByChartType(badata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }
        //SPC-930, KBLEE, END

        //SPC-930, KBLEE, START
        [WebMethod]
        public DataSet GetRuleOptionByRuleNo(byte[] badata)
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsReturn = server.GetRuleOptionByRuleNo(badata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }
        //SPC-930, KBLEE, END
        //SPC-1365, Antonio
        [WebMethod]
        public DataSet GetEqpModuleEventInfoByParamAlias(byte[] badata)
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsReturn = server.GetEqpModuleEventInfoByParamAlias(badata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        ///////////////////////////////////////////////////////////////////////
        ///////////////////ATT SPC WEB SERVICE///////////////////////////////
        [WebMethod]
        public DataSet GetATTCodeData(byte[] baData)
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = server.QueryCodeData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCModel(byte[] param)
        {
            try
            {
                ATTConditionData server = (ATTConditionData)DataServerFactory.GetInstance().GetDataServer("ATTConditionData");
                
                this._ds = server.GetATTSPCModel(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCModelData(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
                
                this._ds = server.GetATTSPCModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCDefaultModelData(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

                this._ds = server.GetSPCDefaultModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCParamList(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

                this._ds = server.GetSPCParamList(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public string CheckDuplicateATTSPCModel(byte[] param)
        {
            string strResult = "";
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

                strResult = server.CheckDuplicateSPCModel(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return strResult;
        }

        [WebMethod]
        public DataSet SaveATTSPCModelData(byte[] param)
        {
            try
            {
                BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness();

                this._ds = spcModelBusiness.SaveSPCModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCATTModelData(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

                this._ds = server.GetATTSPCModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet DeleteATTSPCModel(byte[] param)
        {
            try
            {
                BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness();
                this._ds = spcModelBusiness.DeleteSPCModel(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        //SPC-1292, KBLEE, START
        [WebMethod]
        public DataSet DeleteATTSPCModelConfig(byte[] param)
        {
            try
            {
                BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness();
                this._ds = spcModelBusiness.DeleteSPCModelConfig(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        //SPC-1292, KBLEE, END

        [WebMethod]
        public bool SaveATTSPCModelSpecData(byte[] param)
        {
            bool bResult = false;
            try
            {
                BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness();

                bResult = spcModelBusiness.SaveSPCModelSpecData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }

            return bResult;
        }

        [WebMethod]
        public bool SaveATTInterlockYN(byte[] baData)
        {
            bool bResult = false;
            BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness spcModelBiz = new BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness();

            try
            {
                bResult = spcModelBiz.SaveInterlockYN(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return bResult;
        }

        [WebMethod]
        public DataSet ATTCopyModelInfo(byte[] param)
        {
            DataSet dsReturn = null;
            BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness();

            try
            {
                dsReturn = spcModelBusiness.CopyModelInfo(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        [WebMethod]
        public DataSet GetATTOCAPList(byte[] baData)
        {
            BISTel.eSPC.Business.Server.ATT.OCAP.OCAPBiz ocapBiz = new BISTel.eSPC.Business.Server.ATT.OCAP.OCAPBiz();

            try
            {
                this._ds = ocapBiz.GetOCAPList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTOCAPCommends(string ocapRawid)
        {
            DataSet dsResult = new DataSet();
            ATTOCAPData server = (ATTOCAPData)DataServerFactory.GetInstance().GetDataServer("ATTOCAPData");
            

            try
            {
                dsResult = server.GetOOCCommentList(ocapRawid);
            }
            catch
            {
            }
            return dsResult;
        }

        [WebMethod]
        public bool SaveATTOCAP(byte[] baData)
        {
            OCAPData server = (OCAPData)DataServerFactory.GetInstance().GetDataServer("OCAPData");

            try
            {
                this._bSuccess = server.UpdateOCAPDate(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }

        [WebMethod]
        public DataSet GetATTSPCModelDatabyChartID(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

                this._ds = server.GetSPCModelDatabyChartID(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public string[] GetATTParamListHavingSPCModel(string locationRawID, string areaRawID, string eqpModel, string paramTypeCD)
        {
            ATTConditionData server = (ATTConditionData)DataServerFactory.GetInstance().GetDataServer("ATTConditionData");
            
            try
            {
                return server.GetParamListHavingSPCModel(locationRawID, areaRawID, eqpModel, paramTypeCD);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return null;
        }

        [WebMethod]
        public DataSet GetATTSPCModelList(string lineRawID, string areaRawID, string eqpModel, string paramAlias, string paramTypeCd, bool useComma)
        {
            try
            {
                SPCATTModelCompareData server = (SPCATTModelCompareData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelCompareData");
                
                this._ds = server.GetSPCModelList(lineRawID, areaRawID, eqpModel, paramAlias, paramTypeCd, useComma);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet GetATTSPCSpecAndRule(string[] modelConfigRawIDs)
        {
            try
            {
                SPCATTModelCompareData server = (SPCATTModelCompareData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelCompareData");
                this._ds = server.GetSPCSpecAndRule(modelConfigRawIDs);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCModeList2(string locationRawid, string areaRawid, string eqpModel)
        {
            LinkedList llstData = new LinkedList();

            llstData.Add(Definition.CONDITION_KEY_LINE_RAWID, locationRawid);
            llstData.Add(Definition.CONDITION_KEY_AREA_RAWID, areaRawid);
            llstData.Add(Definition.CONDITION_KEY_EQP_MODEL, eqpModel);

            try
            {
                ATTConditionData server = (ATTConditionData)DataServerFactory.GetInstance().GetDataServer("ATTConditionData");
                this._ds = server.GetSPCModel(llstData.GetSerialData());
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTParamName(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ATTConditionData server = (ATTConditionData)DataServerFactory.GetInstance().GetDataServer("ATTConditionData");

            try
            {
                ds = server.GetParamName(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        [WebMethod]
        public DataSet GetATTSPCModelsData(string[] modelRawids, bool useComma)
        {
            try
            {
                SPCATTDataExport server = (SPCATTDataExport)DataServerFactory.GetInstance().GetDataServer("SPCATTDataExport");
                
                this._ds = server.GetATTSPCModelsData(modelRawids, useComma);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataTable GetATTSPCModelVersionHistory(string spcModelRawid)
        {
            SPCATTModelHistoryData server = (SPCATTModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelHistoryData");
            
            try
            {
                return server.GetATTVersionHistory(spcModelRawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return null;
        }

        [WebMethod]
        public DataSet GetATTSPCSpecAndRuleOfHistory(string modelConfigRawid, string[] versions)
        {
            try
            {
                SPCATTModelHistoryData server = (SPCATTModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelHistoryData");
                this._ds = server.GetATTSPCSpecAndRuleOfHistory(modelConfigRawid, versions);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public string GetATTSPCLastestVersion(string chartID)
        {
            SPCATTModelHistoryData server = (SPCATTModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelHistoryData");

            try
            {
                return server.GetATTSPCLastestVersion(chartID);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return string.Empty;
        }

        [WebMethod]
        public DataSet GetATTSPCModelVersionData(string modelConfigRawid, string version)
        {
            try
            {
                SPCATTModelHistoryData server = (SPCATTModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelHistoryData");
                this._ds = server.GetATTSPCModelVersionData(modelConfigRawid, version);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCCalcModelData(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

                this._ds = server.GetATTSPCCalcModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCContextList(byte[] baData)
        {
            ATTConditionData server = (ATTConditionData)DataServerFactory.GetInstance().GetDataServer("ATTConditionData");
            
            string sRtn = string.Empty;
            try
            {
                this._ds = server.GetSPCContextList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetATTSPCCalcModelDataPopup(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

                this._ds = server.GetATTSPCCalcModelDataPopup(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCControlChartData(byte[] baData)
        {
            BISTel.eSPC.Business.Server.ATT.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.ATT.Report.SPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetSPCControlChartData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTLastTRXDataDTTs(string modelConfigRawid)
        {
            DataSet dsResult = new DataSet();
            BISTel.eSPC.Business.Server.ATT.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.ATT.Report.SPCControlChartBiz();
            try
            {
                dsResult = bizControlChart.GetLastTRXDataDTTs(modelConfigRawid);
            }
            catch
            {
            }
            return dsResult;
        }


        [WebMethod]
        public DataSet GetATTSPCModelHistoryInfo(byte[] baData)
        {
            SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

            try
            {
                this._ds = server.GetATTSPCModelHistoryInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCModelContextInfo(byte[] baData)
        {
            SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
            
            try
            {
                this._ds = server.GetATTSPCModelContextInfo(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        //SPC-1292, KBLEE
        [WebMethod]
        public DataSet GetATTGroupInfoByChartId(string chartId)
        {
            ATTOCAPData server = (ATTOCAPData)DataServerFactory.GetInstance().GetDataServer("ATTOCAPData");

            try
            {
                this._ds = server.GetGroupInfoByChartId(chartId);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public bool SaveATTSPCCalcModelData(byte[] param)
        {
            bool bResult = false;
            try
            {
                BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness();
                bResult = spcModelBusiness.SaveSPCCalcModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }

            return bResult;
        }

        [WebMethod]
        public DataSet GetATTTargetConfigSpecData(string[] targetList)
        {
            DataSet dsResult = new DataSet();
            SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
            
            try
            {
                dsResult = server.GetATTTargetConfigSpecData(targetList);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }


            return dsResult;
        }

        [WebMethod]
        public DataSet GetATTSourseConfigSpecData(string sourceRawid)
        {
            DataSet dsResult = new DataSet();
            SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

            try
            {
                dsResult = server.GetATTSourceConfigSpecData(sourceRawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return dsResult;
        }

        [WebMethod]
        public DataSet GetATTSPCMulCalcModelDataPopup(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

                this._ds = server.GetATTSPCMulCalcModelDataPopup(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCATTRuleMasterData(byte[] param)
        {
            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");

                this._ds = server.GetSPCATTRuleMasterData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTSPCMulControlChartData(byte[] baData)
        {
            BISTel.eSPC.Business.Server.ATT.Report.SPCControlChartBiz bizControlChart = new BISTel.eSPC.Business.Server.ATT.Report.SPCControlChartBiz();
            try
            {
                this._ds = bizControlChart.GetSPCMulControlChartData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;

        }

        [WebMethod]
        public DataSet GetATTOCAPDetails(byte[] baData)
        {
            ATTOCAPData server = (ATTOCAPData)DataServerFactory.GetInstance().GetDataServer("ATTOCAPData");

            try
            {
                this._ds = server.GetOCAPDetails(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool SaveSPCATTMulitiCalcModelData(byte[] param)
        {
            bool bResult = false;
            try
            {
                BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness spcModelBusiness = new BISTel.eSPC.Business.Server.ATT.Modeling.SPCModelBusiness();
                bResult = spcModelBusiness.SaveSPCATTMultiCalcModelData(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                return false;
            }
            return bResult;
        }

        [WebMethod]
        public DataSet GetATTProcessCapabilityList(byte[] baData)
        {
            ATTProcessCapabilityData server = (ATTProcessCapabilityData)DataServerFactory.GetInstance().GetDataServer("ATTProcessCapabilityData");
            
            try
            {
                this._ds = server.GetProcessCapabilityList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetATTDataTRXData(byte[] baData)
        {
            BISTel.eSPC.Business.Server.ATT.Report.ProcessCapabilityBiz bizData = new BISTel.eSPC.Business.Server.ATT.Report.ProcessCapabilityBiz();

            try
            {
                this._ds = bizData.GetDataTRXData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool DeleteSPCATTModelHistory(byte[] baData)
        {
            bool bResult = true;
            SPCATTModelHistoryData server = (SPCATTModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelHistoryData");

            try
            {
                bResult = server.DeleteSPCATTModelHistory(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return bResult;
        }

        [WebMethod]
        public DataSet QueryWeeklyStartEnd(byte[] baData)
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = server.QueryWeeklyStartEnd(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet QueryMonthStartEnd(byte[] baData)
        {
            CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = server.QueryMonthStartEnd(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet getTimeData()
        {
            DataSet _ds = new DataSet();
            try
            {
                ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
                _ds = server.getTimeData();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet CreateAutoCalculationData(byte[] baData)
        {
            DataSet _ds = new DataSet();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _ds = server.CreateAutoCalculationDataSheet(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetAutoCalculationOption(string category)
        {
            DataSet _ds = new DataSet();
            try
            {
                CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
                
                _ds = server.GetAutoCalculationOption(category);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        //spc-977 version update.
        [WebMethod]
        public bool SetIncreaseVersion(byte[] baData)
        {
            bool _bResult;
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _bResult = server.SetIncreaseVersion(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _bResult;
        }

        //spc-1226
        [WebMethod]
        public DataSet GetSPCModelGroupList(bool isMET)
        {
            DataSet _ds = new DataSet();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                
                _ds = server.GetSPCModelGroupList(isMET);
            }
            catch(Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetSPCModelListbyGroup(byte[] param, bool isMET)
        {
            DataSet _ds = new DataSet();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _ds = server.GetSPCModelListbyGroup(param, isMET);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public bool SaveSPCGroupList(DataSet dsSave, byte[] param)
        {
            bool _bResult = false;
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _bResult = server.SaveSPCGroupList(dsSave, param);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _bResult;
        }

        [WebMethod]
        public bool SaveSPCModelMapping(DataSet dsSave, byte[] param)
        {
            bool _bResult = false;
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _bResult = server.SaveSPCModelMapping(dsSave, param);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _bResult;
        }

        [WebMethod]
        public DataSet GetGroupList(byte[] param)
        {
            DataSet ds = new DataSet();

            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                ds = server.GetGroupList(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        [WebMethod]
        public DataSet GetATTGroupList(byte[] param)
        {
            DataSet ds = new DataSet();

            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
                
                ds = server.GetATTGroupList(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        [WebMethod]
        public DataSet GetGroupNameByChartId(string ChartId)
        {
            DataSet ds = new DataSet();

            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                ds = server.GetGroupNameByChartId(ChartId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        //SPC-1292, KBLEE
        [WebMethod]
        public DataSet GetATTGroupNameByChartId(string ChartId)
        {
            DataSet ds = new DataSet();

            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
                ds = server.GetATTGroupNameByChartId(ChartId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        [WebMethod]
        public bool CheckDuplicateGroupName(DataSet dsSave, byte[] param)
        {
            bool bResult = false;

            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                bResult = server.CheckDuplicateGroupName(dsSave, param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bResult;
        }

        [WebMethod]
        public string CheckDuplicateMapping(DataTable dt, bool isEmptyGroupRawid)
        {
            string strResult = "";
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

                strResult = server.CheckDuplicateMapping(dt, isEmptyGroupRawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return strResult;
        }

        [WebMethod]
        public int CheckCountSPCModel(byte[] param)
        {
            int cntModel = -1;
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

                cntModel = server.CheckCountSPCModel(param);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return cntModel;
        }

        [WebMethod]
        public DataSet GetATTSPCModelGroupList()
        {
            DataSet ds = new DataSet();

            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
                ds = server.GetATTSPCModelGroupList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        [WebMethod]
        public bool CheckDuplicateATTGroupName(DataSet dsSave, byte[] param)
        {
            bool bResult = false;

            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
                bResult = server.CheckDuplicateATTGroupName(dsSave, param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bResult;
        }

        [WebMethod]
        public string CheckDuplicateATTMapping(DataTable dt, bool isEmptyGroupRawid)
        {
            string sResult = "";

            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
                sResult = server.CheckDuplicateATTMapping(dt, isEmptyGroupRawid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return sResult;
        }

        [WebMethod]
        public bool SaveATTSPCGroupList(DataSet dsSave, byte[] param)
        {
            bool bResult = false;

            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
                bResult = server.SaveATTSPCGroupList(dsSave, param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bResult;
        }

        [WebMethod]
        public bool SaveATTSPCModelMapping(DataSet dsSave, byte[] param)
        {
            bool bResult = false;

            try
            {
                SPCATTModelData server = (SPCATTModelData)DataServerFactory.GetInstance().GetDataServer("SPCATTModelData");
                bResult = server.SaveATTSPCModelMapping(dsSave, param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return bResult;
        }

        //SPC-1306, KBLEE, START
        [WebMethod]
        public int GetTheNumberOfATTSubConfigOfModel(string modelConfigRawid)
        {
            SPCATTControlChartData server = (SPCATTControlChartData)DataServerFactory.GetInstance().GetDataServer("SPCATTControlChartData");
            

            try
            {
                return server.GetTheNumberOfATTSubConfigOfModel(modelConfigRawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return -1;
        }
        //SPC-1306, KBLEE, END

        //SPC-1347, KBLEE, START
        [WebMethod]
        public DataSet GetSPCContextListByConfigRawId(byte[] baData)
        {
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            DataSet dsReturn = new DataSet();

            try
            {
                dsReturn = server.GetSPCContextListByConfigRawId(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }
        //SPC-1347, KBLEE, END

        //SPC-1519, Antonio Kwak, START
        [WebMethod]
        public DataSet GetConfigOptSPC(byte[] badata)
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
            
            try
            {
                dsReturn = server.GetConfigOptSPC(badata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        [WebMethod]
        public DataSet GetUDCList()
        {
            DataSet dsReturn = new DataSet();
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                dsReturn = server.GetChartUDCList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }
        //Antonio Kwak, end

        [WebMethod]
        public DataSet GetSPCChartOPTUDCName(string code, string category)
        {
            try
            {
                SPCModelHistoryData server = (SPCModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCModelHistoryData");
                
                this._ds = server.GetSPCChartOPTUDCName(code, category);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCChartOPTUDCType(string category)
        {
            try
            {
                SPCModelHistoryData server = (SPCModelHistoryData)DataServerFactory.GetInstance().GetDataServer("SPCModelHistoryData");
                this._ds = server.GetSPCChartOPTUDCType(category);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSPCChartGroupName(byte[] rawid)
        {
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                this._ds = server.GetSPCChartGroupName(rawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpcModelInfoByKey(byte[] param)
        {
            DataSet _ds = new DataSet();

            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _ds = server.GetSpcModelInfoByKey(param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _ds;
        }

        #region Message

        [WebMethod]
        public String SendSuspensionMessage(byte[] data)
        {
            string result = "";
            try
            {
                BISTel.eSPC.Business.Server.Interface.MsgInterfaceBusiness msgBussiness = new BISTel.eSPC.Business.Server.Interface.MsgInterfaceBusiness();
                result = msgBussiness.SetAlarmSuspension(data);

            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return result;
        }

        [WebMethod]
        public DataSet GetSuspensionActionHistory(byte[] baData)
        {
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                _ds = server.GetSuspensionActionHistory(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet UpdateManualSuspension(byte[] baData)
        {
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                _ds = server.UpdateManualSuspension(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSubChartActiveOpt(byte[] baData)
        {
            SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");

            try
            {
                _ds = server.GetSubChartActiveOpt(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        #endregion

        #region TOSHIBA

        [WebMethod]
        public DataSet GetBaseInfoWithEQPID(byte[] baData)
        {
            DataSet _ds = new DataSet();
            try
            {
                ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
                _ds = server.GetBaseInfoWithEQPID(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }


        [WebMethod]
        public DataSet GetSPCModelListbyBaseInfo(byte[] baData)
        {
            DataSet _ds = new DataSet();
            try
            {
                ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
                _ds = server.GetSPCModelListbyBaseInfo(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetRestrictionFilter(byte[] baParam)
        {
            DataSet _ds = new DataSet();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _ds = server.GetRestrictionFilter(baParam);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetEQPModelFilter(string userRawid)
        {
            DataSet _ds = new DataSet();
            try
            {
                SPCModelDataCall server = (SPCModelDataCall)DataServerFactory.GetInstance().GetDataServer("SPCModelDataCall");
                
                _ds = server.GetEQPModelFilter(userRawid);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetContextTypeData()
        {
            DataSet _ds = new DataSet();
            try
            {
                CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
                
                _ds = server.GetContextTypeData();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        [WebMethod]
        public DataSet GetCustomContextTypeData()
        {
            DataSet _ds = new DataSet();
            try
            {
                CommonData server = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");
                _ds = server.GetCustomContextTypeData();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _ds;
        }

        #endregion


        [WebMethod]
        public DataTable GetModelMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetModelMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelConfigMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetModelConfigMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelConfigOptMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetModelConfigOptMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelContextMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetModelContextMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelRuleMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetModelRuleMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelRuleOptMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetModelRuleOptMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelSuspensionMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetModelSuspensionMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelAutoCalcMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetModelAutoCalcMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetModelChartUdcMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetModelChartUdcMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return _dt;
        }
        [WebMethod]
        public DataTable GetConfigPmRecalcMstSpc(byte[] param, bool useComma)
        {
            DataTable _dt = new DataTable();
            try
            {
                SPCModelData server = (SPCModelData)DataServerFactory.GetInstance().GetDataServer("SPCModelData");
                _dt = server.GetConfigPmRecalcMstSpc(param, useComma);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _dt;
        }



        #region Quality Control
        [WebMethod]
        public DataSet GetSummaryParameter(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetSummaryParameter(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSummaryParameterWithStandardModel(byte[] baData)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");
            
            try
            {
                this._ds = server.GetSummaryParameterWithStandardModel(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetFilterDataForSummaryParameterWithStandardModelByModel(byte[] byteFilterItems)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
            {
                this._ds = server.GetFilterDataForSummaryParameterWithStandardModelByModel(byteFilterItems);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Standard + Standard Exclude
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetStandardModelData(byte[] btdata)
        {
            BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness data = new BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness();

            try
            {
                this._ds = data.GetStandardModelData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Get Trace Model Standard Spec Data
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetStandardData(byte[] btdata)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
            {
                this._ds = server.GetStandardData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Get historical data of FDC Standard Model which is modified by user.
        /// </summary>
        /// <param name="btdata">context condition</param>
        /// <returns>Modified history of FDC Standard Model that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetStandardModelHistoryData(byte[] btdata)
        {
            BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness data = new BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness();

            try
            {
                this._ds = data.GetStandardModelHistoryData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Save Standard Model from Excel Import popup
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public bool SaveStandardModelByImport(byte[] btdata)
        {
            BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness data = new BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness();

            try
            {
                this._bSuccess = data.SaveStandardModelByImport(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }

        /// <summary>
        /// Get historical data of FDC Standard Model which is modified by user.
        /// </summary>
        /// <param name="btdata">context condition</param>
        /// <returns>FDC Standard Model that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetStandardModelInfo(byte[] btdata)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
            {
                this._ds = server.GetStandardModelInfo(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Get historical data of SPC Standard Model which is modified by user.
        /// </summary>
        /// <param name="btdata">context condition</param>
        /// <returns>FDC Spec Model that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetSPCSpecInfo(byte[] btdata)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
            {
                this._ds = server.GetSPCSpecInfo(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Save Standard Data
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveStandardModelData(byte[] btdata)
        {
            BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness data = new BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness();

            try
            {
                this._ds = data.SaveStandardModelData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #region Apply / Validation Standard
        /// <summary>
        /// Find standard model (SPC Modeling > Popup > Apply)
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet FindStandardModel(byte[] btdata)
        {
            BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness data = new BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness();

            try
            {
                this._ds = data.FindStandardModel(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Find standard model & validataion (SPC Modeling > Popup > Save)
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet FindAndValidationStandardModelForPopup(byte[] btdata)
        {
            BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness data = new BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness();

            try
            {
                this._ds = data.FindAndValidationStandardModelForPopup(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Find standard model & validataion (SPC Modeling > Save, Apply)
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet FindAndValidationStandardModel(byte[] btdata)
        {
            BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness data = new BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness();

            try
            {
                this._ds = data.FindAndValidationStandardModel(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Find standard model & validataion (SPC Modeling > Caculate Spec/Control Limit)
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet FindAndValidationStandardModelByChartId(byte[] btdata)
        {
            BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness data = new BISTel.eSPC.Business.Server.QualityControl.StandardModelBusiness();

            try
            {
                this._ds = data.FindAndValidationStandardModelByChartId(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        #endregion


        /// <summary>
        /// Get Recipe Data for Standard
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetEqpRecipeData(byte[] btdata)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
            {
                this._ds = server.GetEqpRecipeData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        /// <summary>
        /// Get Modules by Eqp Model
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetModuleListByModel(byte[] btdata)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
           {
                this._ds = server.GetModuleListByModel(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Get Step list by recipe
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetStepByRecipe(byte[] btdata)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
            {
                this._ds = server.GetStepByRecipe(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }



        /// <summary>
        /// Get Product list when searched by model
        /// </summary>
        /// <param name="baData"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetProductByModel(byte[] baData)
        {
            ConditionData server = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = server.GetProductByModel(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #region Exclude Popup
    
        [WebMethod]
        public DataSet GetModuleForExcludeList(byte[] baData)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");
            
            try
            {
                this._ds = server.GetModuleForExcludeList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetProductForExcludeList(byte[] baData, bool excludeAll)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
            {
                this._ds = server.GetProductForExcludeList(baData, excludeAll);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetRecipeForExcludeList(byte[] baData, bool excludeAll)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
            {
                this._ds = server.GetRecipeForExcludeList(baData, excludeAll);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetStepForExcludeList(byte[] baData, bool excludeAll)
        {
            StandardModelData server = (StandardModelData)DataServerFactory.GetInstance().GetDataServer("StandardModelData");

            try
            {
                this._ds = server.GetStepForExcludeList(baData, excludeAll);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        #endregion
        #endregion


    }
}
