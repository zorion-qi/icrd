using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.eDCP.Common;
using BISTel.eDCP.Business.Server;

using BISTel.eDCP.Data.Server;
using BISTel.eDCP.Data.Server.Common;
using BISTel.eDCP.Data.Server.CommonAdmin;
using BISTel.eDCP.Data.Server.EDAAdmin;
using BISTel.eDCP.Data.Server.EDAStrategy;
using BISTel.eDCP.Data.Server.Monitoring;
using BISTel.eDCP.Data.Server.Normalization;
using BISTel.eDCP.Data.Server.SECSAdmin;
using BISTel.eDCP.Data.Server.SECSStrategy;
using BISTel.eDCP.Data.Server.SummaryStrategy;
using BISTel.eDCP.Data.Server.Trace;


namespace eDCPWebService
{
    /// <summary>
    /// Service1�ǿ�༳���Դϴ.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class eDCPWebService : System.Web.Services.WebService
    {
        #region : Field

        private DataSet _ds;
        private string _data;
        private string[] _datas;
        private bool _isOK;
        private int _result;
        private bool _bSuccess = false;
        private string _sSuccess;
        private byte[] _bResult;

        #endregion

        #region : Condition

        [WebMethod]
        public DataSet GetCommonComboCondition()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCommonComboCondition:Get WS Call from Client");
            try
            {
                return new BISTel.eDCP.Business.Server.Common.CommonManagementBusiness().GetCommonComboCondition();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCommonComboCondition:" + ex.Message);
                throw ex;
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCommonComboCondition:Reply to Client");
        }

        /// <summary>
        /// Gets line information
        /// </summary>
        /// <param name="baData">Site</param>
        /// <returns>Line information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetLine(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetLine:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetLine(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetLine:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetLine:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet GetAllSite()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetAllSite:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetAllSite();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetAllSite:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetAllSite:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet GetFab(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetFab:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetFab(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetFab:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetFab:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet CopyEquipment2(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "CopyEquipment2:Get WS Call from Client");
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness eqpconfigbusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = eqpconfigbusiness.CopyEquipment2(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "CopyEquipment2:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "CopyEquipment2:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet CopyEquipment(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "CopyEquipment:Get WS Call from Client");
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness eqpconfigbusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = eqpconfigbusiness.CopyEquipment(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "CopyEquipment:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "CopyEquipment:Reply to Client");
            return this._ds;
        }

        /// <summary>
        /// Gets area information that meets the conditions. 
        /// </summary>
        /// 
        /// <param name="baData">Line</param>
        /// <returns>Area information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetAreaByLine(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetAreaByLine:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetAreabyLine(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetAreaByLine:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetAreaByLine:Reply to Client");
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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEqpModel:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetEqpModel(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEqpModel:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEqpModel:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet GetOnlyEqpModel(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetOnlyEqpModel:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetOnlyEqpModel(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetOnlyEqpModel:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetOnlyEqpModel:Reply to Client");
            return this._ds;
        }

        /// <summary>
        /// Gets equipment model information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Line, Area</param>
        /// <returns>Equipment model information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetEqpModelVersion(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEqpModelVersion:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetEQPModelVersion(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEqpModelVersion:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEqpModelVersion:Reply to Client");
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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEQP:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetEQP(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEQP:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEQP:Reply to Client");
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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDCP:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetDCP(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDCP:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDCP:Reply to Client");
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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleByEQP:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetModuleByEQP(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleByEQP:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleByEQP:Reply to Client");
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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetSubModuleByEQP:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetSubModuleByEQP(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetSubModuleByEQP:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetSubModuleByEQP:Reply to Client");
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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModule:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetModule(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModule:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModule:Reply to Client");
            return this._ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetModuleIDFromMainEQP(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleIDFromMainEQP:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetModuleIDFromMainEQP(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleIDFromMainEQP:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleIDFromMainEQP:Reply to Client");
            return this._ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetModuleIDFromEQPInfo(string sEqpID, string sAlias, string sArea_RawID, string sEqpModel)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleIDFromEQPInfo:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetModuleIDFromEQPInfo(sEqpID, sAlias, sArea_RawID, sEqpModel);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleIDFromEQPInfo:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleIDFromEQPInfo:Reply to Client");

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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetProduct:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetProduct(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetProduct:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetProduct:Reply to Client");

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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipe:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetRecipe(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipe:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipe:Reply to Client");
            return this._ds;
        }


        /**
         * [eDCPC] SQL Migration to ANSISQL
         * May 2021.03.30
         * Don't exist EQP_PG_MST_PP Table
         */
        [WebMethod]
        public DataSet GetParamGroup(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetParamGroup:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetParamGroup(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetParamGroup:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetParamGroup:Reply to Client");

            return this._ds;
        }

        /// <summary>
        /// Gets the parameter from the group information.
        /// </summary>
        /// <param name="baData">Parameter</param>
        /// <returns>Parameter list that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetParamByGroup(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetParamByGroup:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetParamByGroup(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetParamByGroup:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetParamByGroup:Reply to Client");

            return this._ds;
        }

        /// <summary>
        /// Gets specification information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Module ID, DCP ID, Recipe ID, Spec Exist</param>
        /// <returns>Parameter information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetParameter(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetParameter:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetParameter(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetParameter:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetParameter:Reply to Client");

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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStep:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetRecipeStep(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStep:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStep:Reply to Client");

            return this._ds;
        }

        /// <summary>
        /// Gets step information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Recipe ID, Spec Exist</param>
        /// <returns>Step information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetRecipeStepGroup(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStepGroup:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetRecipeStepGroup(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStepGroup:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStepGroup:Reply to Client");


            return this._ds;
        }

        /// <summary>
        /// Gets step information that meets the conditions. 
        /// </summary>
        /// <param name="baData">Recipe ID, Spec Exist</param>
        /// <returns>Step information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetStepGroup(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetStepGroup:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetStepGroup(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetStepGroup:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetStepGroup:Reply to Client");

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
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStepByEQP:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.QueryRecipeStepByEQP(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStepByEQP:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStepByEQP:Reply to Client");

            return this._ds;
        }

        ///// <summary>
        ///// Gets information about the all step.
        ///// </summary>
        ///// <param name="baData">Recipe Rawid</param>
        ///// <returns>Step information that data type is DataSet</returns>
        //[WebMethod]
        //public DataSet GetAllStep(byte[] baData)
        //{
        //    ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

        //    try
        //    {
        //        this._ds = conditiondata.GetAllStep(baData);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }

        //    return this._ds;
        //}

        /// <summary>
        /// Gets information about the step of equipment that meets the conditions. 
        /// </summary>
        /// <param name="btdata">Line, EQP ID</param>
        /// <returns>Step information that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetRecipeStepInfos(byte[] btdata)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStepInfos:Get WS Call from Client");
            DataSet ds = new DataSet();
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = conditiondata.QueryRecipeStepInfos(btdata);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStepInfos:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetRecipeStepInfos:Reply to Client");
            return ds;
        }

        [WebMethod]
        public DataSet GetCommonComboTree()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCommonComboTree:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetCommonComboTree();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCommonComboTree:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCommonComboTree:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet GetArea()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetArea:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetArea();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetArea:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetArea:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet GetLocation()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetLocation:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetLocation();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetLocation:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetLocation:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet GetModel()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModel:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetModel();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModel:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModel:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet GetEQPDCOptions(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEQPDCOptions:Get WS Call from Client");
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditiondata.GetEQPDCOptions(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEQPDCOptions:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetEQPDCOptions:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet GetModuleIDbyRawid(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleIDbyRawid:Get WS Call from Client");
            CommonData _commonData = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = _commonData.GetModuleIDbyRawid(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleIDbyRawid:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleIDbyRawid:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet GetModuleByModelVersion(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleByModelVersion:Get WS Call from Client");
            MasterDataConfigData _masterDataConfigData = (MasterDataConfigData)DataServerFactory.GetInstance().GetDataServer("MasterDataConfigData");

            try
            {
                this._ds = _masterDataConfigData.GetModuleByModelVersion(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleByModelVersion:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModuleByModelVersion:Reply to Client");


            return this._ds;
        }

        [WebMethod]
        public DataSet GetBatchYN(byte[] baData)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetBatchYN:Get WS Call from Client");
            CommonData lCommonData = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = lCommonData.GetBatchYN(baData);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetBatchYN:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetBatchYN:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSpecialCharacterList()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetSpecialCharacterList:Get WS Call from Client");
            CommonData lCommonData = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = lCommonData.GetSpecialCharacterList();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetSpecialCharacterList:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetSpecialCharacterList:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet GetReservationCharacterList()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetReservationCharacterList:Get WS Call from Client");
            CommonData lCommonData = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = lCommonData.GetReservationCharacterList();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetReservationCharacterList:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetReservationCharacterList:Reply to Client");

            return this._ds;
        }

        #endregion

        #region : Code

        [WebMethod]
        public DataSet GetCodeListByCategories(string[] p_Category)
        {

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCodeListByCategories:Get WS Call from Client");
            ModelConfigData modelconfigdata = (ModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModelConfigData");

            try
            {
                this._ds = modelconfigdata.GetCodeListByCategories(p_Category);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCodeListByCategories:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCodeListByCategories:Reply to Client");

            return this._ds;
        }

        #endregion

        #region : Dispatching Config
        [WebMethod]
        public DataSet GetContextType()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetContextType:Get WS Call from Client");
            DispatchingConfigData dipatchingconfigdata = (DispatchingConfigData)DataServerFactory.GetInstance().GetDataServer("DispatchingConfigData");

            try
            {
                this._ds = dipatchingconfigdata.GetContextType();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetContextType:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetContextType:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet GetUsedRSDList()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetUsedRSDList:Get WS Call from Client");
            DispatchingConfigData dipatchingconfigdata = (DispatchingConfigData)DataServerFactory.GetInstance().GetDataServer("DispatchingConfigData");

            try
            {
                this._ds = dipatchingconfigdata.GetUsedRSDList();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetUsedRSDList:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetUsedRSDList:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet GetDispatchList()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDispatchList:Get WS Call from Client");
            DispatchingConfigData dipatchingconfigdata = (DispatchingConfigData)DataServerFactory.GetInstance().GetDataServer("DispatchingConfigData");

            try
            {
                this._ds = dipatchingconfigdata.GetDispatchList();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDispatchList:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDispatchList:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet GetDictionaryList()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDictionaryList:Get WS Call from Client");
            DispatchingConfigData dipatchingconfigdata = (DispatchingConfigData)DataServerFactory.GetInstance().GetDataServer("DispatchingConfigData");

            try
            {
                this._ds = dipatchingconfigdata.GetDictionaryList();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDictionaryList:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDictionaryList:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveDispatching(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveDispatching:Get WS Call from Client");
            BISTel.eDCP.Business.Server.CommonAdmin.DispatchingConfigBusiness _dpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.DispatchingConfigBusiness();

            try
            {
                this._ds = _dpConfigBusiness.SaveDispatching(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveDispatching:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveDispatching:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet SaveDictionaryConfig(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveDictionaryConfig:Get WS Call from Client");
            BISTel.eDCP.Business.Server.CommonAdmin.DispatchingConfigBusiness _dpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.DispatchingConfigBusiness();

            try
            {
                this._ds = _dpConfigBusiness.SaveDictionaryConfig(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveDictionaryConfig:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveDictionaryConfig:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet GetDictionaryConfig()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDictionaryConfig:Get WS Call from Client");
            DispatchingConfigData _dispatchingConfigData = (DispatchingConfigData)DataServerFactory.GetInstance().GetDataServer("DispatchingConfigData");

            try
            {
                this._ds = _dispatchingConfigData.GetDictionaryConfig();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDictionaryConfig:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetDictionaryConfig:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteDispatching(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "DeleteDispatching:Get WS Call from Client");
            DispatchingConfigData _dpConfigData = (DispatchingConfigData)DataServerFactory.GetInstance().GetDataServer("DispatchingConfigData");

            try
            {
                this._ds = _dpConfigData.DeleteDispatching(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "DeleteDispatching:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "DeleteDispatching:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        private DataSet ModifyDispatching(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "ModifyDispatching:Get WS Call from Client");
            DispatchingConfigData _dpConfigData = (DispatchingConfigData)DataServerFactory.GetInstance().GetDataServer("DispatchingConfigData");

            try
            {
                this._ds = _dpConfigData.ModifyDispatching(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "ModifyDispatching:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "ModifyDispatching:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        private DataSet InsertDispatching(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "InsertDispatching:Get WS Call from Client");
            DispatchingConfigData _dpConfigData = (DispatchingConfigData)DataServerFactory.GetInstance().GetDataServer("DispatchingConfigData");

            try
            {
                this._ds = _dpConfigData.InsertDispatching(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "InsertDispatching:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "InsertDispatching:Reply to Client");

            return this._ds;
        }

        #endregion

        #region : Model Config

        [WebMethod]
        public DataSet GetAreaListForCode()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetAreaListForCode:Get WS Call from Client");
            ModelConfigData modelconfigdata = (ModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModelConfigData");

            try
            {
                this._ds = modelconfigdata.GetAreaListForCode();
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetAreaListForCode:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetAreaListForCode:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public DataSet GetModelConfigData()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModelConfigData:Get WS Call from Client");
            ModelConfigData modelconfigdata = (ModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModelConfigData");

            try
            {
                this._ds = modelconfigdata.GetModelConfigData();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModelConfigData:" +  ex.Message);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetModelConfigData:Reply to Client");

            return this._ds;
        }

        [WebMethod]
        public string SaveModel(string line, string areaCD, DataSet dsInsert, DataSet dsModify, DataSet dsRemove)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveModel:Get WS Call from Client");
            BISTel.eDCP.Business.Server.CommonAdmin.ModelConfigBusiness modelConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.ModelConfigBusiness();

            try
            {
                this._sSuccess = modelConfigBusiness.SaveModel(line, areaCD, dsInsert, dsModify, dsRemove);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveModel:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveModel:Reply to Client");

            return this._sSuccess;
        }

        [WebMethod]
        public DataSet SaveModelConfig(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveModelConfig:Get WS Call from Client");
            BISTel.eDCP.Business.Server.CommonAdmin.ModelConfigBusiness modelConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.ModelConfigBusiness();

            try
            {
                this._ds = modelConfigBusiness.SaveModelConfig(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveModelConfig:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "SaveModelConfig:Reply to Client");
            return this._ds;
        }
        #endregion

        #region : Module Model Config

        [WebMethod]
        public DataSet GetModuleModelList()
        {
            // ٿ��������ּ�ó�� �߽�ϴ.
            // by Danny, 2009.04.20

            ModuleModelConfigData modulemodelconfigdata = (ModuleModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModuleModelConfigData");

            try
            {
                this._ds = modulemodelconfigdata.GetModuleModelList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        //[WebMethod]
        //public DataSet GetModuleModelSelectList(int arearawid)
        //{
        //    ModuleModelConfigData modulemodelconfigdata = (ModuleModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModuleModelConfigData");

        //    try
        //    {
        //        this._ds = modulemodelconfigdata.GetModuleModelSelectList(arearawid);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //    }

        //    return this._ds;
        //}

        [WebMethod]
        public DataSet GetModuleModelSelectList(byte[] p_Data)
        {
            ModuleModelConfigData modulemodelconfigdata = (ModuleModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModuleModelConfigData");

            try
            {
                this._ds = modulemodelconfigdata.GetModuleModelSelectList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveModelModule(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.ModuleModelConfigBusiness _mmConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.ModuleModelConfigBusiness();

            try
            {
                this._ds = _mmConfigBusiness.SaveModelModule(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteModelModule(byte[] p_Data)
        {
            ModuleModelConfigData _mmConfigBusiness = (ModuleModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModuleModelConfigData");

            try
            {
                this._ds = _mmConfigBusiness.DeleteModuleModel(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        private DataSet ModifyModelModule(byte[] p_Data)
        {
            ModuleModelConfigData _mmConfigBusiness = (ModuleModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModuleModelConfigData");

            try
            {
                this._ds = _mmConfigBusiness.ModifyModuleModel(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        private DataSet InsertModelModule(byte[] p_Data)
        {
            ModuleModelConfigData _mmConfigBusiness = (ModuleModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModuleModelConfigData");

            try
            {
                this._ds = _mmConfigBusiness.InsertModuleModel(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : Summary Strategy

        /// <summary>
        /// EQP_SUM_PARAM_MST_PPٿ EQP_SUM_LINK_MST_PP
        /// </summary>
        /// <param name="p_baData"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet QuerySumModelData(byte[] p_baData)
        {
            SumParamPlanData l_sumplan = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");
            _ds = null;

            try
            {
                _ds = l_sumplan.QuerySumModelData(p_baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        /// <summary>
        /// Save Summary Parameter Plan Model Data
        /// </summary>
        /// <param name="p_baData"></param>
        /// <returns></returns>
        [WebMethod]
        public Boolean SaveSumModelData(byte[] p_baData)
        {
            SumParamPlanData l_sumplan = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");
            Boolean l_result = false;

            try
            {
                l_result = l_sumplan.SaveSumModelData(p_baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return l_result;
        }

        /// <summary>
        /// Send SetSummaryModel message to SDM Service.
        /// </summary>
        /// <param name="baData"></param>
        /// <returns></returns>
        [WebMethod]
        public bool SendSetSummaryModel(byte[] baData)
        {
            bool isSuccess = false;

            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness summarystrategCommonBusiness = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness();

            try
            {
                isSuccess = summarystrategCommonBusiness.SendSetSummaryModel(baData);
            }
            catch (Exception ex)
            {
                isSuccess = false;
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return isSuccess;
        }

        /// <summary>
        /// Send SetTimeSummaryModel message to SDM Service.
        /// </summary>
        /// <param name="baData"></param>
        /// <returns></returns>
        [WebMethod]
        public bool SendSetTimeSummaryModel(byte[] baData)
        {
            bool isSuccess = false;

            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness summarystrategCommonBusiness = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness();

            try
            {
                isSuccess = summarystrategCommonBusiness.SendSetTimeSummaryModel(baData);
            }
            catch (Exception ex)
            {
                isSuccess = false;
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return isSuccess;
        }
        #endregion

        #region : Condition Common Data

        /// <summary>
        /// Of the compressed trace data, gets trace data that meets the conditions, and gets also information about the trace data.
        /// </summary>
        /// <param name="btdata">Module ID, Recipe ID, Start Date, End Date</param>
        /// <param name="p_Type"> L : Lot Base, S : Substrate Base.
        /// <returns>Trace data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetTraceLotHistoryByLot(byte[] btdata)
        {
            DataSet ds = new DataSet();
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = conditiondata.GetTraceLotHistoryByLot(btdata);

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
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = conditiondata.GetTraceSubstrateHistoryByLot(btdata);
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
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = conditiondata.GetTraceLotHistory(btdata);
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
            ConditionData conditiondata = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                ds = conditiondata.GetTraceSubstrateHistory(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }


        #endregion

        #region : EDA User Config
        [WebMethod]
        public int GetEQPMultiAttached(byte[] buffer)
        {
            int value = 0;

            try
            {
                //value = new BISTel.eDCP.Data.Server.EDAAdmin.EDAUserConfigData().GetEQPMultiAttached(buffer);
                EDAUserConfigData _DataSet = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");
                value = _DataSet.GetEQPMultiAttached(buffer);
            }
            catch
            {
                value = -1;
            }

            return value;
        }

        [WebMethod]
        public DataSet GetUserList(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");

            try
            {
                this._ds = edaUserConfigData.GetUserList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetAllEDAUserGroupList(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");
            DataSet ds = new DataSet();
            try
            {
                ds = edaUserConfigData.GetAllEDAUserGroupList(p_Data);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "ERROR", ex.Message);
            }

            return ds;
        }

        [WebMethod]
        public DataSet GetEdaUserListInEqp(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");
            DataSet ds = new DataSet();
            try
            {
                ds = edaUserConfigData.GetEdaUserListInEqp(p_Data);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "ERROR", ex.Message);
            }

            return ds;
        }

        [WebMethod]
        public DataSet GetUserGroupList(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");
            DataSet ds = new DataSet();
            try
            {
                ds = edaUserConfigData.GetUserGroupList(p_Data);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "ERROR", ex.Message);
            }

            return ds;
        }

        [WebMethod]
        public DataSet GetOnlyUserGroupList(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");
            DataSet ds = new DataSet();
            try
            {
                ds = edaUserConfigData.GetOnlyUserGroupList(p_Data);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "ERROR", ex.Message);
            }

            return ds;
        }        

        [WebMethod]
        public DataSet GetEdaUserGroupListInEqp(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");
            DataSet ds = new DataSet();
            try
            {
                ds = edaUserConfigData.GetEdaUserGroupListInEqp(p_Data);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "ERROR", ex.Message);
            }

            return ds;
        }

        [WebMethod]
        public DataSet GetEDAEquipmentUserList(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");

            try
            {
                this._ds = edaUserConfigData.GetEDAEquipmentUserList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEDAModelEquipmentList(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");

            try
            {
                this._ds = edaUserConfigData.GetEDAModelEquipmentList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEDAEquipmentListFromModule(byte[] buffer)
        {
            try
            {
                //this._ds = new BISTel.eDCP.Data.Server.EDAAdmin.EDAUserConfigData().GetEDAEquipmentListFromModule(buffer);
                EDAUserConfigData _DataSet = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");
                this._ds = _DataSet.GetEDAEquipmentListFromModule(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEDAEquipmentUserListByEqpRawId(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");

            try
            {
                this._ds = edaUserConfigData.GetEDAEquipmentUserListByEqpRawId(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEDAEquipmentInfoRawID(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");

            try
            {
                this._ds = edaUserConfigData.GetEDAEquipmentInfoRawID(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEDAEquipmentURL_IsADHoc(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");

            try
            {
                this._ds = edaUserConfigData.GetEDAEquipmentURL_IsADHoc(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEDAEquipmentURL_IsNotADHoc(byte[] p_Data)
        {
            EDAUserConfigData edaUserConfigData
                = (EDAUserConfigData)DataServerFactory.GetInstance().GetDataServer("EDAUserConfigData");

            try
            {
                this._ds = edaUserConfigData.GetEDAEquipmentURL_IsNotADHoc(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public string SaveEDAUser(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().SaveEDAUser(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveMultiEDAUser(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().SaveMultiEDAUser(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveEDAUser(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().RemoveEDAUser(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveMultiEDAUser(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().RemoveMultiEDAUser(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveUnsyncEDAUser()
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().RemoveUnsyncEDAUser();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveAllEDAUser(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().RemoveAllEDAUser(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveUserFromEquipment(byte[] buffer)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().RemoveUserFromEquipment(buffer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveEDAUserACL(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().SaveEDAUserACL(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEDAUserACL(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().GetEDAUserACL(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveEDAConnector(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAAdminMainBusiness().SaveEDAConnector(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveConnector(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAAdminMainBusiness().SaveConnector(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveEDADispatchEndPoint(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAAdminMainBusiness().RemoveEDADispatchEndPoint(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string CutOffDataFlowLayout(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAAdmin.EDAAdminMainData().CutOffDataFlowLayout(p_Data);
                EDAAdminMainData _DataSet = (EDAAdminMainData)DataServerFactory.GetInstance().GetDataServer("EDAAdminMainData");
                return _DataSet.CutOffDataFlowLayout(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEDAConnectorList()
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAAdmin.EDAAdminMainData().GetEDAConnectorList();
                EDAAdminMainData _DataSet = (EDAAdminMainData)DataServerFactory.GetInstance().GetDataServer("EDAAdminMainData");
                return _DataSet.GetEDAConnectorList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveMultiEDADataFlowLayOut(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAAdminMainBusiness().SaveMultiEDADataFlowLayOut(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveEDADataFlowLayOut(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAAdminMainBusiness().SaveEDADataFlowLayOut(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveEDADispatchEP(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAAdminMainBusiness().SaveEDADispatchEP(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet LoadEDADispatchEP(byte[] p_Data)
        {
            DataSet dsReturn = new DataSet();

            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAAdminMainBusiness().LoadEDADispatchEP(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dsReturn;
        }

        [WebMethod]
        public DataSet GetGroupListEDA(byte[] buffer)
        {
            DataSet ds = new DataSet();

            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().GetGroupListEDA(buffer);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetGroupFromUser(byte[] buffer)
        {
            DataSet ds = new DataSet();

            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().GetGroupFromUser(buffer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEquipmentListFromGroup(byte[] buffer)
        {
            DataSet ds = new DataSet();

            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().GetEquipmentListFromGroup(buffer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetDefaultACLList()
        {
            DataSet ds = new DataSet();

            try
            {
                return new BISTel.eDCP.Business.Server.EDAAdmin.EDAUserConfigBusiness().GetDefaultACLList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region : EDA Connectivity Config

        [WebMethod]
        public DataSet GetDataFlowList(byte[] p_Condition)
        {
            EDAAdminMainData edaAdminMainData
               = (EDAAdminMainData)DataServerFactory.GetInstance().GetDataServer("EDAAdminMainData");

            try
            {
                this._ds = edaAdminMainData.GetDataFlowList(p_Condition);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : SESC Master Data Config

        [WebMethod]
        public DataSet GetCodeListData(string[] category)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCodeListData:Get WS Call from Client");
            BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness _modelRegister = new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness();

            try
            {
                this._ds = _modelRegister.GetCodeListData(category);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCodeListData:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetCodeListData:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public string SaveModelEvent(string versionRawID, string modelEvent)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness().SaveModelEvent(versionRawID, modelEvent);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet DisplayModel_ModelVersionTree()
        {
            MasterDataConfigData masterDataConfigData = (MasterDataConfigData)DataServerFactory.GetInstance().GetDataServer("MasterDataConfigData");

            try
            {
                this._ds = masterDataConfigData.DisplayModel_ModelVersionTree();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVersionMasterData(string NodeName)
        {

            MasterDataConfigData masterDataConfigData = (MasterDataConfigData)DataServerFactory.GetInstance().GetDataServer("MasterDataConfigData");

            try
            {
                this._ds = masterDataConfigData.GetVersionMasterData(NodeName);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVersionEventData(string NodeName)
        {

            MasterDataConfigData masterDataConfigData = (MasterDataConfigData)DataServerFactory.GetInstance().GetDataServer("MasterDataConfigData");

            try
            {
                this._ds = masterDataConfigData.GetVersionEventData(NodeName);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVersionParameterData(string NodeName)
        {

            MasterDataConfigData masterDataConfigData = (MasterDataConfigData)DataServerFactory.GetInstance().GetDataServer("MasterDataConfigData");

            try
            {
                this._ds = masterDataConfigData.GetVersionParameterData(NodeName);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVersionAlarmData(string NodeName)
        {

            MasterDataConfigData masterDataConfigData = (MasterDataConfigData)DataServerFactory.GetInstance().GetDataServer("MasterDataConfigData");

            try
            {
                this._ds = masterDataConfigData.GetVersionAlarmData(NodeName);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetModelParameterByModelVersionRawid(string p_ModelVersionRawid)
        {
            BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness masterDataConfigData = new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness();

            try
            {
                this._ds = masterDataConfigData.GetModelParameterByModelVersionRawid(p_ModelVersionRawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public string SaveModelParameter(string versionRawID, string modelParameter)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness().SaveModelParameter(versionRawID, modelParameter);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveModelAlarm(string versionRawID, string modelAlarm)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness().SaveModelAlarm(versionRawID, modelAlarm);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetCategoryCodeList(string[] category)
        {
            MasterDataConfigData masterDataConfigData = (MasterDataConfigData)DataServerFactory.GetInstance().GetDataServer("MasterDataConfigData");

            try
            {
                this._ds = masterDataConfigData.GetCategoryCodeList(category);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;

        }

        [WebMethod]
        public DataSet SaveSECSMasterData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness _masterDataConfigBusiness = new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness();

            try
            {
                this._ds = _masterDataConfigBusiness.SaveSECSMasterData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : Recipe Config

        [WebMethod]
        public DataSet GetRecipeStepList(byte[] p_Data)
        {
            RecipeConfigData recipeconfigData = (RecipeConfigData)DataServerFactory.GetInstance().GetDataServer("RecipeConfigData");

            try
            {
                this._ds = recipeconfigData.GetRecipeStepList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveRecipeList(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.RecipeConfigBusiness recipeconfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.RecipeConfigBusiness();

            try
            {
                this._ds = recipeconfigBusiness.SaveRecipeList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteRecipe(byte[] p_Data)
        {
            RecipeConfigData recipeconfigData = (RecipeConfigData)DataServerFactory.GetInstance().GetDataServer("RecipeConfigData");

            try
            {
                this._ds = recipeconfigData.DeleteRecipe(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        private DataSet ModifyRecipe(byte[] p_Data)
        {
            RecipeConfigData recipeconfigData = (RecipeConfigData)DataServerFactory.GetInstance().GetDataServer("RecipeConfigData");

            try
            {
                this._ds = recipeconfigData.ModifyRecipe(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        private DataSet InsertRecipe(byte[] p_Data)
        {
            RecipeConfigData recipeconfigData = (RecipeConfigData)DataServerFactory.GetInstance().GetDataServer("RecipeConfigData");

            try
            {
                this._ds = recipeconfigData.InsertRecipe(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : EQP Config

        [WebMethod]
        public DataSet GetEquipmentNodeDescription(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");


            try
            {
                this._ds = _eqpConfigData.GetEquipmentNodeDescription(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Return Equipment List
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet ReturnEQPList(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.ReturnEQPList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet ReturnEDAEQPList(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData
                = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.ReturnEDAEQPList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }




        [WebMethod]
        public DataSet ExportDataCollectionPlan_EachDCP(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.ExportDataCollectionPlan_EachDCP(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet CopyAllDataCollectionPlan_EachDCP(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.CopyAllDataCollectionPlan_EachDCP(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet ExportAlias(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.ExportAlias(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet CopyAllDataCollectionPlan(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.CopyAllDataCollectionPlan(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet CopyEqpAlias(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.CopyEqpAlias(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet ScriptInsert(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.ScriptInsert(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet RemovePlanData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.RemovePlanData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet CopyAllEquipmentData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.CopyAllEquipmentData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet CheckMetadataRevision(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.CheckMetadataRevision(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEQPInfoByEQPID(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetEQPInfoByEQPID(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetAllEQPInfoByEQPID(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetAllEQPInfoByEQPID(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEQPInfoByMODULEID(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetEQPInfoByMODULEID(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEQPCountByLocationRawidNEQPID(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetEQPCountByLocationRawidNEQPID(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEquipmentConfigurationInfo(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData
                = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetEquipmentConfigurationInfo(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEQPList()
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetEQPList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Return Standard Revision List
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DataSet ReturnStandardRevisionList()
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.ReturnStandardRevisionList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Delete Equipment
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet DeleteEquipment(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.DeleteEquipment(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Modify Equipment
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        private DataSet ModifyEquipment(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.ModifyEquipment(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Insert Equipment
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        private DataSet InsertEquipment(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.InsertEquipment(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Save Equipment(Insert, Update, Delete)
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveEquipment(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.SaveEquipment(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Return Model Module List
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet ReturnModelModuleList(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.ReturnModelModuleList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Get parent Equipment infomation
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetParentEquipmentInfomation(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetParentEquipmentInfomation(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet ModifyNewEDAEquipment(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.ModifyNewEDAEquipment(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet InsertNewEDAEquipment(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.InsertNewEDAEquipment(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveOnlyEDASEMIE39(byte[] p_Data)
        {
            DataSet ds = new DataSet();
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();
            
            try
            {
                ds = _eqpConfigBusiness.SaveOnlyEDASEMIE39(p_Data);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "ERROR", ex.StackTrace);
            }

            return ds;
        }

        [WebMethod]
        public DataSet SaveEDAURLTemplate(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.SaveEDAURLTemplate(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteEDAURLTemplate(string sTemp)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.DeleteEDAURLTemplate(sTemp);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEDAURLTemplate(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                this._ds = _eqpConfigBusiness.GetEDAURLTemplate(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        //[WebMethod]
        //public string SaveEDAEquipmentStructure_LocalFile(
        //    bool isUpdate, string metadataRevisionRawID,
        //    string metadataRevision, string eqpInfoRawID,
        //    DataSet dsEquipmentNodeDesc,
        //    string xmlEquipStruct, string xmlException, string xmlSEMIE39,
        //    string xmlSEMIObj, string xmlStateMachine, string xmlParamTypeDefinition,
        //    string p_UserRawid)
        //{
        //    EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");


        //    try
        //    {
        //        //   return new BISTel.eDCP.Data.Server.CommonAdmin.EQPConfigData().SaveEDAEquipmentStructure_LocalFile(
        //        //       isUpdate, metadataRevisionRawID,
        //        //metadataRevision, eqpInfoRawID,
        //        //dsEquipmentNodeDesc,
        //        //xmlEquipStruct, xmlException, xmlSEMIE39,
        //        //xmlSEMIObj, xmlStateMachine, xmlParamTypeDefinition,
        //        //p_UserRawid);
        //        return _eqpConfigData.SaveEDAEquipmentStructure_LocalFile(
        //               isUpdate, metadataRevisionRawID,
        //        metadataRevision, eqpInfoRawID,
        //        dsEquipmentNodeDesc,
        //        xmlEquipStruct, xmlException, xmlSEMIE39,
        //        xmlSEMIObj, xmlStateMachine, xmlParamTypeDefinition,
        //        p_UserRawid);

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        [WebMethod]
        public string SaveEDAEventData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness _masterDataConfigBusiness = new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness();

            try
            {
                return new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness().SaveEDAEventData(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        [WebMethod]
        public string ResetEDAEventData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness _masterDataConfigBusiness = new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness();

            try
            {
                return new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness().ResetEDAEventData(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        ///// <summary>
        ///// Get EDA Equipment Infomation
        ///// </summary>
        ///// <param name="p_Data"></param>
        ///// <returns></returns>
        //[WebMethod]
        //public DataSet GetEDAEquipmentInfo(byte[] p_Data)
        //{
        //    EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

        //    try
        //    {
        //        this._ds = _eqpConfigData.GetEDAEquipmentInfo(p_Data);
        //    }
        //    catch (Exception ex)
        //    {
        //        EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
        //        DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
        //    }

        //    return this._ds;
        //}

        [WebMethod]
        public DataSet GetStateMachineType(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetStateMachineType(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSEMIObjectType(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetSEMIObjectType(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetException(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetException(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSEMIE39ObjectType(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetSEMIE39ObjectType(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetParamTypeDefinition(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetParamTypeDefinition(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEquipmentStructure(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetEquipmentStructure(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEquipmentCustomNodeDescription(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetEquipmentCustomNodeDescription(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

		///// <summary>
		///// Get Metadata Revision List
		///// </summary>
		///// <param name="p_Data"></param>
		///// <returns></returns>
		//[WebMethod]
  //      public DataSet GetMetaDataRevisionList(byte[] p_Data)
  //      {
  //          EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

  //          try
  //          {
  //              this._ds = _eqpConfigData.GetMetaDataRevisionList(p_Data);
  //          }
  //          catch (Exception ex)
  //          {
  //              EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
  //              DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
  //          }

  //          return this._ds;
  //      }

        /// <summary>
        /// Return Equipment Rawid
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetEquipmentRawid(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetEquipmentRawid(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Return DCP Rawid
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetDataCollectorRawid(byte[] p_Data)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetDataCollectorRawid(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : DCP Admin

        [WebMethod]
        public DataSet GetDCPAdminList(byte[] p_Data)
        {
            DCPAdminData _DCPAdminData = (DCPAdminData)DataServerFactory.GetInstance().GetDataServer("DCPAdminData");

            try
            {
                this._ds = _DCPAdminData.GetDCPAdminList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveDCPAdminList(byte[] p_Data)
        {
            DCPAdminData _DCPAdminData = (DCPAdminData)DataServerFactory.GetInstance().GetDataServer("DCPAdminData");

            try
            {
                this._ds = _DCPAdminData.SaveDCPAdminList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : Scheduler History

        [WebMethod]
        public DataSet GetSchedulerHistory(byte[] p_Data)
        {
            SchedulerHistroyData _SchedulerHistoryData = (SchedulerHistroyData)DataServerFactory.GetInstance().GetDataServer("SchedulerHistroyData");

            try
            {
                this._ds = _SchedulerHistoryData.GetSchedulerHistory(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetFailedStatus(byte[] p_Data)
        {
            SchedulerHistroyData _SchedulerHistoryData = (SchedulerHistroyData)DataServerFactory.GetInstance().GetDataServer("SchedulerHistroyData");

            try
            {
                this._ds = _SchedulerHistoryData.GetFailedStatus(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : EDA Strategy

        [WebMethod]
        public DataSet GetEvent_AllModule(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetEvent_AllModule(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetEvent_AllModule(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEventParam_AllModule(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetEventParam_AllModule(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetEventParam_AllModule(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTRID_AllModule(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetTRID_AllModule(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetTRID_AllModule(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTRID_TRIGGER_AllModule(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetTRID_TRIGGER_AllModule(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetTRID_TRIGGER_AllModule(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetOPCParam_AllModule(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetOPCParam_AllModule(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetOPCParam_AllModule(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetServerName(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetServerName(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetServerName(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [WebMethod]
        public DataSet GetAllEventParameter(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetAllEventParameter(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetAllEventParameter(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetAllTraceParameter(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetAllTraceParameter(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetAllTraceParameter(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTraceParam_AllModule(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetTraceParam_AllModule(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetTraceParam_AllModule(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetAlarm_AllModule(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetAlarm_AllModule(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetAlarm_AllModule(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTriggerPram(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetTriggerPram(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetTriggerPram(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [WebMethod]
        public DataSet GetPlanAdminInfo(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetPlanAdminInfo(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetPlanAdminInfo(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveFunction(DataSet dsFunction, DataSet dsArgument, bool isModify)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().SaveFunction(dsFunction, dsArgument, isModify);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet UpdateEDAEquipmentNodeDescription(byte[] p_data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdateEDAEquipmentNodeDescription(p_data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet UpdateEDASEMIObject(byte[] p_data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdateEDASEMIObject(p_data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string AddUserHistory(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().AddUserHistory(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string AddUserSession(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().AddUserSession(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UpdateEventParameterOrdering(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdateEventParameterOrdering(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UpdateTraceParameterOrdering(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdateTraceParameterOrdering(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [WebMethod]
        public string UpdatePyrometerSensorData(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdatePyrometerSensorData(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UpdateOPCParamAlias(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdateOPCParamAlias(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SyncParameterDataType(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().SyncParameterDataType(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UpdateCustomizedMetadata_ParamAliasSync(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdateCustomizedMetadata_ParamAliasSync(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UpdateCustomizedMetadata(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdateCustomizedMetadata(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UpdateDataCollectionPlanState(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdateDataCollectionPlanState(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UpdateDataCollectionPlanUUID(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().UpdateDataCollectionPlanUUID(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [WebMethod]
        public DataSet GetOPCParameterListByModule(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetOPCParameterListByModule(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetOPCParameterListByModule(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetDCPlanList(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetDCPlanList(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetDCPlanList(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet UpdatePlanIDList(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().UpdatePlanIDList(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.UpdatePlanIDList(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetDistinctEventList(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetDistinctEventList(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetDistinctEventList(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet DeleteDCP(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness().DeleteDCP(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UpdateAlarmRequest(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyAlarmBusiness().UpdateAlarmRequest(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetDCPlanDefinition(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetDCPlanDefinition(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetDCPlanDefinition(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetMetadataRevision(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetMetadataRevision(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetMetadataRevision(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEDAEqpGeneralInfo(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetEDAEqpGeneralInfo(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetEDAEqpGeneralInfo(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEDAConnectorURL(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetEDAConnectorURL(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetEDAConnectorURL(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// dsPlanData Byte �변�시 �류발생���변�하지 �고 그��보냄.
        /// </summary>
        /// <param name="dcplanRawID"></param>
        /// <param name="eqpID"></param>
        /// <param name="moduleID"></param>
        /// <param name="dcpID"></param>
        /// <param name="dsPlanData"></param>
        /// <returns></returns>
        [WebMethod]
        public string ParameterOrdering(string dcplanRawID, string eqpID, string moduleID, string dcpID, DataSet dsPlanData)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().ParameterOrdering(dcplanRawID, eqpID, moduleID, dcpID, dsPlanData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetLastSessionInfo(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetLastSessionInfo(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetLastSessionInfo(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }            
        }

        [WebMethod]
        public DataSet GetLastSessionInfoForConnector(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetLastSessionInfoForConnector(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetLastSessionInfoForConnector(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetSessionForHijack(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetSessionForHijack(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetSessionForHijack(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetSessionsForRemoveTrashSession(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetSessionsForRemoveTrashSession(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetSessionsForRemoveTrashSession(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet RemoveTrashSessionFromDB(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().RemoveTrashSessionFromDB(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.RemoveTrashSessionFromDB(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetLastCheckSessionInfo(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetLastCheckSessionInfo(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetLastCheckSessionInfo(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetLastCheckSessionEQPInfo(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetLastCheckSessionEQPInfo(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetLastCheckSessionEQPInfo(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetLastCheckSessionEQPMODELInfo(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetLastCheckSessionEQPMODELInfo(p_Data);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                return _DataSet.GetLastCheckSessionEQPMODELInfo(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string DCPlanSync(byte[] p_Data, DataSet dsData)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyCommonBusiness().DCPlanSync(p_Data, dsData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveEDATraceParameter_OPCParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().SaveEDATraceParameter_OPCParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveEDATraceParamete_ComplexParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().SaveEDATraceParamete_ComplexParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveEDATraceParameter(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().SaveEDATraceParameter(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [WebMethod]
        public string InsertTrigger(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyTraceData().InsertTrigger(p_Data);
                EDAStrategyTraceData _DataSet = (EDAStrategyTraceData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyTraceData");
                return _DataSet.InsertTrigger(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string InsertTriggerParam(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyTraceData().InsertTriggerParam(p_Data);
                EDAStrategyTraceData _DataSet = (EDAStrategyTraceData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyTraceData");
                return _DataSet.InsertTriggerParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string DeleteTriggerParam(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyTraceData().DeleteTriggerParam(p_Data);
                EDAStrategyTraceData _DataSet = (EDAStrategyTraceData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyTraceData");
                return _DataSet.DeleteTriggerParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UpdateTriggerParam(byte[] p_Data)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyTraceData().UpdateTriggerParam(p_Data);
                EDAStrategyTraceData _DataSet = (EDAStrategyTraceData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyTraceData");
                return _DataSet.UpdateTriggerParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public string SaveTrigger(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().SaveTrigger(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string DeleteTrigger(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().DeleteTrigger(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string AllDeleteTrigger(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().AllDeleteTrigger(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string DeleteSessionFromDB(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().DeleteSessionFromDB(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string DeactivateDCPFromDB(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().DeactivateDCPFromDB(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetExtrenalTraceParamList(byte[] p_Data)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = new  BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().GetExtrenalTraceParamList(p_Data);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "ERROR", ex.Message);
            }
            return ds;
        }

        [WebMethod]
        public DataSet SaveExtrenalTraceParameter(byte[] p_Data)
        {
            DataSet ds = new DataSet();
            try
            {
                ds = new BISTel.eDCP.Business.Server.EDAStrategy.EDAStrategyTraceBusiness().SaveExtrenalTraceParameter(p_Data);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "ERROR", ex.Message);
            }
            return ds;
        }

        #endregion

        #region : External Admin

        [WebMethod]
        public string SetOPCPlan(string opcPlanMessage)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.Interface.MsgInterfaceBusiness().SetOPCPlan(opcPlanMessage);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UnSetOPCPlan(string unSetMessage)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.Interface.MsgInterfaceBusiness().UnSetOPCPlan(unSetMessage);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string GetOPCServerList(string p_user, string opcServerIP, string opcServerPort)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.Interface.MsgInterfaceBusiness().RequestOPCServerList(opcServerIP, opcServerPort);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string GetOPCStructure(string p_user, string serverName)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.Interface.MsgInterfaceBusiness().RequestOPCStructure(serverName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string GetOPCITEMS(string p_user, string serverName, string groupName)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.Interface.MsgInterfaceBusiness().RequestOPCItems(serverName, groupName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetOPCMetadata(string hostName, string serverName)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().GetOPCMetadata(hostName, serverName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetOPCServerList_FromDB()
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().GetOPCServerList_FromDB();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetOPCGroupList(string hostName, string serverName)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().GetOPCGroupList(hostName, serverName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveOPCStructure(DataSet dsTargetEquip, string serverName, DataSet p_structure, DataSet d_structure)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().SaveOPCStructure(
                    dsTargetEquip, serverName, p_structure, d_structure);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string DeleteOPCStructure(DataSet dsTargetEquip)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().DeleteOPCStructure(
                    dsTargetEquip);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveOPCGroupList(string hostName, string serverName, string strOPCGroupList)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().SaveOPCGroupList(
                    hostName, serverName, strOPCGroupList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveOPCServerList(string hostName, string serverStructure)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().SaveOPCServerList(
                    hostName, serverStructure);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveOPCParamList(string hostName, string serverName, string groupName, string strOPCParamList)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().SaveOPCParamList(
                    hostName, serverName, groupName, strOPCParamList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEqpOPCParameterList(string moduleID)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().GetEqpOPCParameterList(
                    moduleID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEquipmentOPCParameterList(string moduleID, string serverName)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().GetEquipmentOPCParameterList(
                    moduleID, serverName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetMasterOPCData(string eqpRawID)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().GetMasterOPCData(eqpRawID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }





        [WebMethod]
        public DataSet GetEG_Compare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEG_Compare(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEG_Compare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEGLink_Compare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEGLink_Compare(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEGLink_Compare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEventData_Compare(byte[] baData, string virtualCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEventData_Compare(baData, virtualCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEventData_Compare(baData, virtualCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetOPCParam_Compare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetOPCParam_Compare(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetOPCParam_Compare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTraceID_Compare(string sourceModuleID, string targetModuleID)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTraceID_Compare(sourceModuleID, targetModuleID);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTraceID_Compare(sourceModuleID, targetModuleID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetAlarm_Compare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetAlarm_Compare(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetAlarm_Compare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTrigger_Compare(byte[] baData, string sourceModuleID, string targetModuleID)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTrigger_Compare(baData, sourceModuleID, targetModuleID);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTrigger_Compare(baData, sourceModuleID, targetModuleID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTriggerParam_Compare(byte[] baData, string sourceModuleID, string targetModuleID)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTriggerParam_Compare(baData, sourceModuleID, targetModuleID);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTriggerParam_Compare(baData, sourceModuleID, targetModuleID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetSumParamData_Compare(byte[] baData, string virtualCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetSumParamData_Compare(baData, virtualCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetSumParamData_Compare(baData, virtualCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetSumPlanData_Compare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetSumPlanData_Compare(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetSumPlanData_Compare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTimeSumParamData_Compare(byte[] baData, string virtualCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTimeSumParamData_Compare(baData, virtualCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTimeSumParamData_Compare(baData, virtualCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTraceParamData_Compare(byte[] baData, string virtualCondition, string opcCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTraceParamData_Compare(baData, virtualCondition, opcCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTraceParamData_Compare(baData, virtualCondition, opcCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEventParamData_Compare(byte[] baData, string virtualCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEventParamData_Compare(baData, virtualCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEventParamData_Compare(baData, virtualCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetContextParam_Compare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetContextParam_Compare(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetContextParam_Compare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        [WebMethod]
        public DataSet GetTridTriggerData_ALL(string modelVerRawID, string eqpID, string eqpDCPList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTridTriggerData_ALL(modelVerRawID, eqpID, eqpDCPList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTridTriggerData_ALL(modelVerRawID, eqpID, eqpDCPList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTridTriggerParamData_ALL(string modelVerRawID, string eqpID, string eqpDCPList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTridTriggerParamData_ALL(modelVerRawID, eqpID, eqpDCPList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTridTriggerParamData_ALL(modelVerRawID, eqpID, eqpDCPList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEGLinkData_ALL(string modelVerRawID, string eqpID, string eqpDCPList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEGLinkData_ALL(modelVerRawID, eqpID, eqpDCPList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEGLinkData_ALL(modelVerRawID, eqpID, eqpDCPList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEGData_ALL(string modelVerRawID, string eqpID, string eqpDCPList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEGData_ALL(modelVerRawID, eqpID, eqpDCPList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEGData_ALL(modelVerRawID, eqpID, eqpDCPList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetAlarmData_ALL(string modelVerRawID, string eqpID, string eqpDCPList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetAlarmData_ALL(modelVerRawID, eqpID, eqpDCPList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetAlarmData_ALL(modelVerRawID, eqpID, eqpDCPList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTRIDMasterData_ALL(string modelVerRawID, string eqpID, string eqpDCPList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTRIDMasterData_ALL(modelVerRawID, eqpID, eqpDCPList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTRIDMasterData_ALL(modelVerRawID, eqpID, eqpDCPList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTRIDLinkData_ALL(string modelVerRawID, string eqpID, string eqpDCPList, string sType, bool isOPC)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTRIDLinkData_ALL(modelVerRawID, eqpID, eqpDCPList, sType, isOPC);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTRIDLinkData_ALL(modelVerRawID, eqpID, eqpDCPList, sType, isOPC);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTraceParamData_ALL(string modelVerRawID, string eqpID, string eqpDCPList, string virtualCondition,string opcCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTraceParamData_ALL(modelVerRawID, eqpID, eqpDCPList, virtualCondition,opcCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTraceParamData_ALL(modelVerRawID, eqpID, eqpDCPList, virtualCondition, opcCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEventParamData_ALL(string modelVerRawID, string eqpID, string eqpDCPList, string virtualCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEventParamData_ALL(modelVerRawID, eqpID, eqpDCPList, virtualCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEventParamData_ALL(modelVerRawID, eqpID, eqpDCPList, virtualCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEventData_ALL(string modelVerRawID, string eqpID, string eqpDCPList, string virtualCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEventData_ALL(modelVerRawID, eqpID, eqpDCPList, virtualCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEventData_ALL(modelVerRawID, eqpID, eqpDCPList, virtualCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetDCPData_ALL(string modelVerRawID, string eqpID, string eqpDCPList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetDCPData_ALL(modelVerRawID, eqpID, eqpDCPList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetDCPData_ALL(modelVerRawID, eqpID, eqpDCPList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetContextData_ALL(string modelVerRawID, string eqpID, string eqpDCPList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetContextData_ALL(modelVerRawID, eqpID, eqpDCPList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetContextData_ALL(modelVerRawID, eqpID, eqpDCPList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetSumParamPlanData_ALL(string modelVerRawID, string eqpID, string eqpDCPIDList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetSumParamPlanData_ALL(modelVerRawID, eqpID, eqpDCPIDList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetSumParamPlanData_ALL(modelVerRawID, eqpID, eqpDCPIDList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetVirtualSumParamPlanData_ALL(string modelVerRawID, string eqpID, string eqpDCPIDList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetVirtualSumParamPlanData_ALL(modelVerRawID, eqpID, eqpDCPIDList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetVirtualSumParamPlanData_ALL(modelVerRawID, eqpID, eqpDCPIDList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetSumParamData_ALL(string modelVerRawID, string eqpID, string eqpDCPIDList, string virtualCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetSumParamData_ALL(modelVerRawID, eqpID, eqpDCPIDList, virtualCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetSumParamData_ALL(modelVerRawID, eqpID, eqpDCPIDList, virtualCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTimeSumParamPlanData_ALL(string modelVerRawID, string eqpID, string eqpDCPIDList)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTimeSumParamPlanData_ALL(modelVerRawID, eqpID, eqpDCPIDList);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTimeSumParamPlanData_ALL(modelVerRawID, eqpID, eqpDCPIDList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTimeSumParamData_ALL(string modelVerRawID, string eqpID, string eqpDCPIDList, string virtualCondition)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTimeSumParamData_ALL(modelVerRawID, eqpID, eqpDCPIDList, virtualCondition);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTimeSumParamData_ALL(modelVerRawID, eqpID, eqpDCPIDList, virtualCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }





        [WebMethod]
        private DataSet CountDataCollenctionPlan(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().CountDataCollenctionPlan(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.CountDataCollenctionPlan(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEquipmentLevel(string modelVerRawID, string eqpID)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEquipmentLevel(modelVerRawID, eqpID);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEquipmentLevel(modelVerRawID, eqpID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetMainEquipmentModuleID(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetMainEquipmentModuleID(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetMainEquipmentModuleID(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEDAEquipmentName(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEDAEquipmentName(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEDAEquipmentName(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetDCPlan(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetDCPlan(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetDCPlan(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }





        [WebMethod]
        public DataSet GetEventData_STA(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEventData_STA(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEventData_STA(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetAlarm_STA(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetAlarm_STA(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetAlarm_STA(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEG_STA(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEG_STA(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEG_STA(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEGLink_STA(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEGLink_STA(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEGLink_STA(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTrigger_STA(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTrigger_STA(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTrigger_STA(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTraceParam_STA(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetTraceParam_STA(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetTraceParam_STA(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetContextParam_STA(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetContextParam_STA(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetContextParam_STA(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEventParam_STA(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEventParam_STA(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEventParam_STA(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        [WebMethod]
        public DataSet GetEquipmentVersionList_AllVersion(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEquipmentVersionList_AllVersion(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEquipmentVersionList_AllVersion(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEquipmentVersionList(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEquipmentVersionList(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEquipmentVersionList(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet ExecuteQuery(string query)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().ExecuteQuery(query);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEquipmentList_Ehn(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetEquipmentList_Ehn(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetEquipmentList_Ehn(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEquipList(string p_locationRawID, string p_areaRawID)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.CommonAdmin.EQPConfigData().GetEquipList(p_locationRawID, p_areaRawID);
                EQPConfigData _DataSet = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");
                return _DataSet.GetEquipList(p_locationRawID, p_areaRawID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetEquipmentDetailData(byte[] buffer)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.CommonAdmin.EQPConfigData().GetEquipmentDetailData(buffer);
                EQPConfigData _DataSet = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");
                return _DataSet.GetEquipmentDetailData(buffer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetLocalOPCStructure(string p_eqpRawID)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().GetLocalOPCStructure(p_eqpRawID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string UnlinkOPCServer(String p_eqpRawID)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.ExternalAdmin.OPConfigurationBusiness().UnlinkOPCServer(p_eqpRawID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #endregion

        #region : Data Collection Configuration

        [WebMethod]
        public DataSet GetMainEQPList()
        {
            DCConfigData _DCConfigData = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");

            try
            {
                this._ds = _DCConfigData.GetMainEQPList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public int GetModuleDCPActiveCount(byte[] buffer)
        {
            DCConfigData data = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");
            int value = 0;

            try
            {
                value = data.GetModuleDCPActiveCount(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return value;
        }

        [WebMethod]
        public DataSet GetCreateDCList()
        {
            DCConfigData _DCConfigData = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");

            try
            {
                this._ds = _DCConfigData.GetCreateDCList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetLinkDCList()
        {
            DCConfigData _DCConfigData = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");

            try
            {
                this._ds = _DCConfigData.GetLinkDCList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet InsertCreateDC(byte[] p_Data)
        {
            DCConfigData _DCConfigData = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");

            try
            {
                this._ds = _DCConfigData.InsertCreateDC(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet InsertLinkDC(byte[] p_Data)
        {
            DCConfigData _DCConfigData = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");

            try
            {
                this._ds = _DCConfigData.InsertLinkDC(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet ModifyCreateDC(byte[] p_Data)
        {
            DCConfigData _DCConfigData = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");

            try
            {
                this._ds = _DCConfigData.ModifyCreateDC(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet ModifyLinkDC(byte[] p_Data)
        {
            DCConfigData _DCConfigData = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");

            try
            {
                this._ds = _DCConfigData.ModifyLinkDC(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteCreateDC(byte[] p_Data)
        {
            DCConfigData _DCConfigData = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");

            try
            {
                this._ds = _DCConfigData.DeleteCreateDC(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteLinkDC(byte[] p_Data)
        {
            DCConfigData _DCConfigData = (DCConfigData)DataServerFactory.GetInstance().GetDataServer("DCConfigData");

            try
            {
                this._ds = _DCConfigData.DeleteLinkDC(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveCreateDCList(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.DCConfigBusiness _DCConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.DCConfigBusiness();

            try
            {
                this._ds = _DCConfigBusiness.SaveCreateDCList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveLinkDCList(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.DCConfigBusiness _DCConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.DCConfigBusiness();

            try
            {
                this._ds = _DCConfigBusiness.SaveLinkDCList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : EDA
        [WebMethod]
        public string UpdateCreateBySessionInfo(byte[] buffer)
        {
            //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().UpdateCreateBySessionInfo(buffer);
            EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
            return _DataSet.UpdateCreateBySessionInfo(buffer);
        }

        [WebMethod]
        public DataSet GetUserRawID(byte[] buffer)
        {
            //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetUserRawID(buffer);
            EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
            return _DataSet.GetUserRawID(buffer);
        }

        [WebMethod]
        public bool GetSessionFrozenYN(byte[] buffer)
        {
            //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetSessionFrozenYN(buffer);
            EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
            return _DataSet.GetSessionFrozenYN(buffer);
        }

        [WebMethod]
        public bool UpdateSessionFrozenYN(byte[] buffer)
        {
            //return new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().UpdateSessionFrozenYN(buffer);
            EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
            return _DataSet.UpdateSessionFrozenYN(buffer);
        }

        [WebMethod]
        public DataSet GetEDAEquipmentConfigurationInfoByEqpModuleID(byte[] llCondition)
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetEDAEquipmentConfigurationInfoByEqpModuleID(llCondition);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetConnectorRelationInfo()
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetConnectorRelationInfo();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetAttachedEquipmentList()
        {
            EQPConfigData _eqpConfigData = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");

            try
            {
                this._ds = _eqpConfigData.GetAttachedEquipmentList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : EDAConnectionManagement

        /// <summary>
        /// Save EDA Metadata Revision History
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveEDAMetadataRevisionHST(byte[] p_Data)
        {
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                this._ds = edaConnectionManageData.SaveEDAMetadataRevisionHST(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Save EDA Equipment Structure
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveEDAEquipmentStructure(byte[] p_Data)
        {
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                this._ds = edaConnectionManageData.SaveEDAEquipmentStructure(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Save EDA SEMI Object Type
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveEDASEMIObjectType(byte[] p_Data)
        {
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                this._ds = edaConnectionManageData.SaveEDASEMIObjectType(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Save EDA State Machine Type
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveEDAStateMachineType(byte[] p_Data)
        {
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                this._ds = edaConnectionManageData.SaveEDAStateMachineType(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Save EDA Exception
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveEDAException(byte[] p_Data)
        {
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                this._ds = edaConnectionManageData.SaveEDAException(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Save EDA SEMI E39 Object Type
        /// </summary>
        /// <param name="p_Data"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet SaveEDAESEMIE39ObjectType(byte[] p_Data)
        {
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                this._ds = edaConnectionManageData.SaveEDAESEMIE39ObjectType(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : EDA Session

        [WebMethod]        
        public DataSet SaveSessionInfo(byte[] p_Data)
        {
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                this._ds = edaConnectionManageData.SaveSessionInfo(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet DeleteSessionInfo(byte[] p_Data)
        {
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                this._ds = edaConnectionManageData.DeleteSessionInfo(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetActivatedSessionsByEqpModuleID(byte[] p_Data)
        {
            DataSet dsReturn = new DataSet();
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                dsReturn = edaConnectionManageData.GetActivatedSessionsByEqpModuleID(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        [WebMethod]
        public DataSet GetActivatedDCPByEqpModuleID(byte[] p_Data)
        {
            DataSet dsReturn = null;
            EDAConnectionManagementData edaConnectionManageData = (EDAConnectionManagementData)DataServerFactory.GetInstance().GetDataServer("EDAConnectionManagementData");

            try
            {
                dsReturn = edaConnectionManageData.GetActivatedDCPByEqpModuleID(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        #endregion

        #region : CODE

        /// <summary>
        /// Gets the value of code that belongs to the category.
        /// </summary>
        /// <returns>Code data that category is DCP_LIMIT_ENDSETTLING</returns>
        [WebMethod]
        public DataSet GetCodeData_LimitEndSettling()
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.LimitEndSettling();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets the value of code that belongs to the category.
        /// </summary>
        /// <returns>Code data that category is DCP_LIMIT_ENDSETTLING</returns>
        [WebMethod]
        public DataSet GetProcessInterval(byte[] baData)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.GetProcessInterval(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets the value of code that belongs to the category.
        /// </summary>
        /// <returns>Code data that category is DCP_LIMIT_ENDSETTLING</returns>
        [WebMethod]
        public DataSet GetProcessInterval_V2(byte[] baData)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.GetProcessInterval_V2(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public System.Collections.Generic.List<string> GetDuplicateParamAliasList(byte[] buffer)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");
            System.Collections.Generic.List<string> duplicateParmAliasList = new System.Collections.Generic.List<string>();

            try
            {
                duplicateParmAliasList = sumParamPlanData.GetDuplicateParamAliasList(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return duplicateParmAliasList;
        }

        /// <summary>
        /// Gets the value of code that belongs to the category.
        /// </summary>
        /// <param name="baData">Category, Code List, USE_YN, DEFAULT_COL</param>
        /// <returns>Code data that data type is DataSet</returns>
        [WebMethod]
        public DataSet GetCodeData(byte[] baData)
        {
            CommonData commondata = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = commondata.QueryCodeData(baData);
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
            CommonData commondata = (CommonData)DataServerFactory.GetInstance().GetDataServer("CommonData");

            try
            {
                this._ds = commondata.SaveCodeData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : SECSStrategy

        [WebMethod]
        public DataSet GetTraceParamTRIDMasterInfo(byte[] p_Data)
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetTraceParamTRIDMasterInfo:Get WS Call from Client");
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetTraceParamTRIDMasterInfo(p_Data);
            }
            catch (Exception ex)
            {
                LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetTraceParamTRIDMasterInfo:" + ex.Message);
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, Definition.APPLICATION_NAME, "GetTraceParamTRIDMasterInfo:Reply to Client");
            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceParamTRIDData(byte[] baData)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetTraceParamTRIDData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }


        [WebMethod]
        public DataSet GetTraceParamTRIDDataCount(byte[] baData)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetTraceParamTRIDData_Count(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetParamPerTRIDLowerLimit(string locationRawid, string modelName, string areaRawid)
        {
            DCPAdminData _DCPAdmin = (DCPAdminData)DataServerFactory.GetInstance().GetDataServer("DCPAdminData");
            return _DCPAdmin.GetParamPerTRIDLowerLowerLimit(locationRawid, modelName, areaRawid);
        }

        [WebMethod]
        public DataSet GetMaxActivateCountForModelVersion(string model_ver_rawid)
        {
            DCPAdminData _DCPAdmin = (DCPAdminData)DataServerFactory.GetInstance().GetDataServer("DCPAdminData");
            return _DCPAdmin.GetMaxActivateCountForModelVersion(model_ver_rawid);
        }

        [WebMethod]
        public DataSet GetTriggerInfo(byte[] p_Data)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetTriggerInfo(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceIDListByEQP(byte[] p_Data)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetTraceIDListByEQP(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceIDTriggerListByEQP(byte[] p_Data)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetTraceIDTriggerListByEQP(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceParamResultDataWithTrigger(byte[] p_Data)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetTraceParamResultDataWithTrigger(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetAllModuleTraceParamList(byte[] p_Data)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");
            DataSet ds = new DataSet();
            try
            {
                ds = _SECSStrategyTraceParamData.GetAllModuleTraceParamList(p_Data);
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(ds, 0, "ERROR", ex.Message);
            }
            return ds;
        }

        [WebMethod]
        public DataSet GetTraceParamData(byte[] baData)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetOtherModuleTraceParamList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceParamResultData(byte[] baData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness _SECSStrategyTraceParamBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness();

            try
            {
                this._ds = _SECSStrategyTraceParamBusiness.GetTraceParamResultData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceParamDataForTraceMultiCopy(byte[] baData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness _SECSStrategyTraceParamBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness();

            try
            {
                this._ds = _SECSStrategyTraceParamBusiness.GetTraceParamDataForTraceMultiCopy(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetAlarmMasterData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyAlarmBusiness _secsStrategyAlarmBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyAlarmBusiness();

            try
            {
                this._ds = _secsStrategyAlarmBusiness.GetAlarmMasterData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet AlarmSynchronize(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyAlarmBusiness _secsStrategyAlarmBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyAlarmBusiness();

            try
            {
                this._ds = _secsStrategyAlarmBusiness.AlarmSynchronize(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEventMasterData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness _secsStrategyEventBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness();

            try
            {
                this._ds = _secsStrategyEventBusiness.GetEventMasterData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEventGroup(byte[] p_Data)
        {
            SECSStrategyEventGroupData _secsStrategyEventGroupData = (SECSStrategyEventGroupData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventGroupData");

            try
            {
                this._ds = _secsStrategyEventGroupData.GetEventGroup(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEventNParamList(byte[] p_Data)
        {
            SECSStrategyEventGroupData _secsStrategyEventGroupData = (SECSStrategyEventGroupData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventGroupData");

            try
            {
                this._ds = _secsStrategyEventGroupData.GetEventNParamList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEventGroupDispatching(byte[] p_Data)
        {
            SECSStrategyEventGroupData _secsStrategyEventGroupData = (SECSStrategyEventGroupData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventGroupData");

            try
            {
                this._ds = _secsStrategyEventGroupData.GetEventGroupDispatching(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveEventGroupDispatching(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventGroupBusiness _secsStrategyEventGroupBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventGroupBusiness();

            try
            {
                this._ds = _secsStrategyEventGroupBusiness.SaveEventGroupDispatching(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetLotNSubstrateInfo(byte[] p_Data)
        {
            SECSStrategyEventData _secsStrategyEventData = (SECSStrategyEventData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventData");

            try
            {
                this._ds = _secsStrategyEventData.GetLotNSubstrateInfo(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet CheckEventUseInEventGroup(byte[] p_Data)
        {
            SECSStrategyEventData _secsStrategyEventData = (SECSStrategyEventData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventData");

            try
            {
                this._ds = _secsStrategyEventData.CheckEventUseInEventGroup(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveLotNSubstrateInfo(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness _secsStrategyEventBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness();

            try
            {
                this._ds = _secsStrategyEventBusiness.SaveLotNSubstrateInfo(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetAlarmData(byte[] p_Data)
        {
            SECSStrategyAlarmData _secsStrategyAlarmData = (SECSStrategyAlarmData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyAlarmData");

            try
            {
                this._ds = _secsStrategyAlarmData.GetAlarmData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetAlarmDataEDA(byte[] p_Data)
        {
            EDAStrategyAlarmData  _AlarmData = (EDAStrategyAlarmData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyAlarmData");

            try
            {
                this._ds = _AlarmData.GetAlarmData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveAlarmData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyAlarmBusiness _secsStrategyAlarmBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyAlarmBusiness();

            try
            {
                this._ds = _secsStrategyAlarmBusiness.SaveAlarmData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEventPropertyData(byte[] p_Data)
        {
            SECSStrategyEventData _secsStrategyEventData = (SECSStrategyEventData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventData");

            try
            {
                this._ds = _secsStrategyEventData.GetEventPropertyData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEventNParamData(byte[] p_Data)
        {
            SECSStrategyEventData _secsStrategyEventData = (SECSStrategyEventData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventData");

            try
            {
                this._ds = _secsStrategyEventData.GetEventNParamData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetParameterMasterData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness _secsStrategyEventBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness();

            try
            {
                this._ds = _secsStrategyEventBusiness.GetParameterMasterData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet GetEventParameterList(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetEventParameterList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceParameterList(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetTraceParameterList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceSumParameterList(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetTraceSumParameterList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEquipArgumentList(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetEquipArgumentList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetDataBaseList()
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetDataBaseList();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEventList(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetEventList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }



        [WebMethod]
        public string SaveParamOrder(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().SaveParamOrder(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveParamOrder_V4(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().SaveParamOrder_V4(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveVirtualEvent(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().SaveVirtualEvent(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string ModifyVirtualContextParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().ModifyVirtualContextParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string ModifyVirtualTraceParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().ModifyVirtualTraceParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string ModifyVirtualTraceParamName(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().ModifyVirtualTraceParamName(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string ModifyVirtualEventParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().ModifyVirtualEventParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveVirtualEvent(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().RemoveVirtualEvent(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveVirtualEventParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().RemoveVirtualEventParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveEventAndEventParameter(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().RemoveEventAndEventParameter(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveVirtualTraceParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().RemoveVirtualTraceParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string RemoveVirtualContextParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().RemoveVirtualContextParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string ModifyVirtualEvent(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().ModifyVirtualEvent(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveVirtualEventParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().SaveVirtualEventParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveVirtualTraceParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().SaveVirtualTraceParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string CopyVirtualContextParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().CopyVirtualContextParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveVirtualContextParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().SaveVirtualContextParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveVirtualTraceSumParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().SaveVirtualTraceSumParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string ModifyVirtualTraceSumParam(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().ModifyVirtualTraceSumParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet SaveVirtualTraceSummaryParameter(byte[] p_Data)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness().SaveVirtualTaceSumParam(p_Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetContextParameterList(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetContextParameterList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVirtualTraceSummaryParameter(byte[] p_Data)
        {
            SumParamPlanData _sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = _sumParamPlanData.GetVirtualTraceSummaryParameter(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVirtualTraceSummaryParameter_v4(byte[] p_Data)
        {
            SumParamPlanData _sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = _sumParamPlanData.GetVirtualTraceSummaryParameter_v4(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet CopyAllVirtualParameter(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.CopyAllVirtualParameter(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVirtualEventData(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetVirtualEventData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVirtualEventParameterData(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetVirtualEventParameterData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVirtualTraceParameterData(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetVirtualTraceParameterData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVirtualContextParameterData(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetVirtualContextParameterData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVirtualTraceSummaryParameterData(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetVirtualTraceSummaryParameterData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet GetTraceIDList(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetTraceIDList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetFunctionList(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetFunctionList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetFunctionListInReturnType(byte[] p_Data)
        {
            SECSStrategyVirtualData _secsStrategyVirtualData = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");

            try
            {
                this._ds = _secsStrategyVirtualData.GetFunctionListInReturnType(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public string SendWaitEDAConnector(byte[] buffer)
        {

            BISTel.eDCP.Business.Server.Common.EDAConnectionManagementBusiness edaConnection = new BISTel.eDCP.Business.Server.Common.EDAConnectionManagementBusiness();
            string returnString = string.Empty;

            try
            {
                returnString = edaConnection.SendWaitEDAConnector(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return returnString;
        }

        [WebMethod]
        public string SendWaitValidation(byte[] baData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness _SECSStrategyVirtualBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness();
            string Result = string.Empty;
            try
            {
                Result = _SECSStrategyVirtualBusiness.SendWaitValidation(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return Result;
        }

        [WebMethod]
        public string SendWaitSimulation(byte[] baData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness _SECSStrategyVirtualBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness();
            string Result = string.Empty;
            try
            {
                Result = _SECSStrategyVirtualBusiness.SendWaitSimulation(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return Result;
        }

        [WebMethod]
        public string SendWaitSummarySimulation(byte[] buffer)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness business = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness();
            string returnString = string.Empty;

            try
            {
                returnString = business.SendWaitSummarySimulation(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return returnString;
        }

        [WebMethod]
        public DataSet SaveEventPropertyData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness _secsStrategyEventBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness();

            try
            {
                this._ds = _secsStrategyEventBusiness.SaveEventPropertyData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveEventNParamData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness _secsStrategyEventBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness();

            try
            {
                this._ds = _secsStrategyEventBusiness.SaveEventNParamData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveEventDispatching(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness _secsStrategyEventBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventBusiness();

            try
            {
                this._ds = _secsStrategyEventBusiness.SaveEventDispatching(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEventDispatching(byte[] p_Data)
        {

            SECSStrategyEventData _secsStrategyEventData = (SECSStrategyEventData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventData");

            try
            {
                this._ds = _secsStrategyEventData.GetEventDispatching(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTRIDConfigData(byte[] baData)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetTRIDConfigData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetMaxTRIDCount(byte[] p_Data)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetMaxTRIDCount(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet SetTRIDConfigData(byte[] baData)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.SetTRIDConfigData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet SaveTRIDInfomation(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness _secsStrategyTraceParamBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness();

            try
            {
                this._ds = _secsStrategyTraceParamBusiness.SaveTRIDInfomation(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetEQPMOODULEID4TRID(byte[] p_Data)
        {
            SECSStrategyTraceParamData _SECSStrategyTraceParamData = (SECSStrategyTraceParamData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyTraceParamData");

            try
            {
                this._ds = _SECSStrategyTraceParamData.GetEQPMOODULEID4TRID(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }


        [WebMethod]
        public DataSet GetEventGroupLink(byte[] p_Data)
        {
            SECSStrategyEventGroupData _secsStrategyEventGroupData = (SECSStrategyEventGroupData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventGroupData");

            try
            {
                this._ds = _secsStrategyEventGroupData.GetEventGroupLink(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet SaveEventGroup(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventGroupBusiness _secsStrategyEventGroupBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventGroupBusiness();

            try
            {
                this._ds = _secsStrategyEventGroupBusiness.SaveEventGroup(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveEventGroupLink(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventGroupBusiness _secsStrategyEventGroupBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyEventGroupBusiness();

            try
            {
                this._ds = _secsStrategyEventGroupBusiness.SaveEventGroupLink(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool SaveTraceParamResultData(byte[] p_Data)
        {
            bool result = false;

            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness _secsStrategyTraceParamBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness();

            try
            {
                result = _secsStrategyTraceParamBusiness.SaveTraceParamDataForDCPPlan(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return result;
        }



        [WebMethod]
        public DataSet GetModelVersionData(byte[] baData)
        {
            ModelConfigData modelConfigData = (ModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModelConfigData");

            try
            {
                this._ds = modelConfigData.GetModelVersionConfigData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEquipmentByModelVersion(byte[] baData)
        {
            ModelConfigData modelConfigData = (ModelConfigData)DataServerFactory.GetInstance().GetDataServer("ModelConfigData");

            try
            {
                this._ds = modelConfigData.GetEquipmentByModelVersion(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSECSMasterData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness _masterDataConfigBusiness = new BISTel.eDCP.Business.Server.SECSAdmin.MasterDataConfigBusiness();

            try
            {
                this._ds = _masterDataConfigBusiness.GetSECSMasterData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public string SaveModelVersionConfig(byte[] baData)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.ModelConfigBusiness modelConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.ModelConfigBusiness();

            try
            {
                this._sSuccess = modelConfigBusiness.SaveModelVersionConfig(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._sSuccess;
        }

        [WebMethod]
        public DataSet SaveModelVersion(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.CommonAdmin.ModelConfigBusiness modelConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.ModelConfigBusiness();

            try
            {
                this._ds = modelConfigBusiness.SaveModelVersion(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public bool SendRefreshModule(byte[] baData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness secsStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();

            try
            {
                this._isOK = secsStrategyCommonBusiness.SendRefreshModule(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._isOK;
        }

        [WebMethod]
        public bool SendSetEQPModule(byte[] baData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness secsStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();

            try
            {
                this._isOK = secsStrategyCommonBusiness.SendSetEQPModule(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._isOK;
        }

        [WebMethod]
        public void SendDCPStatus(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness secsStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();

            try
            {
                secsStrategyCommonBusiness.SendDCPStatus(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
        }


        [WebMethod]
        public DataSet GetDCPPlanConfig(byte[] baData)
        {
            SECSStrategyCommonData secsStrategyCommonData = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");

            try
            {
                this._ds = secsStrategyCommonData.GetDCPPlanConfig(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool SaveDCPPlanConfig(byte[] baData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness secsStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();

            try
            {
                this._isOK = secsStrategyCommonBusiness.SaveDCPPlanConfig(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._isOK;
        }

        [WebMethod]
        public string ImportPlanData(byte[] tmp, string userID)
        {
            string result = "";
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness secsStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();

            try
            {
                result = secsStrategyCommonBusiness.ImportPlanDataBussiness(tmp, userID);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return result;
        }
        [WebMethod]
        public string ImportPlanDataByTable(byte[] tmp, string schemaString, string userID)
        {
            string result = "";
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness secsStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();

            try
            {
                result = secsStrategyCommonBusiness.ImportPlanDataBussiness(tmp, schemaString, userID);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return result;
        }

        [WebMethod]
        public DataSet ExecuteCopyData(byte[] bData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness secsStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();

            try
            {
                this._ds = secsStrategyCommonBusiness.ExecuteCopyDataBusiness(bData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        [WebMethod]
        public DataSet ExecuteCopyDataByTable(byte[] bData, string schemaString)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness secsStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();

            try
            {
                this._ds = secsStrategyCommonBusiness.ExecuteCopyDataBusiness(bData, schemaString);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        [WebMethod]
        public DataSet SaveDCP(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness secsStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();

            try
            {
                this._ds = secsStrategyCommonBusiness.SaveDCP(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SetDefaultEvent(byte[] p_Data)
        {
            SECSStrategyEventData _secsStategyEventData = (SECSStrategyEventData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventData");

            try
            {
                this._ds = _secsStategyEventData.SetDefaultEvent(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool SetDefaultTRID(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness _SECSStrategyTraceParamBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness();

            bool result = false;

            try
            {
                result = _SECSStrategyTraceParamBusiness.SaveDefaultTRID(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return result;
        }

        [WebMethod]
        public DataSet SaveTraceParameter(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness _SECSStrategyTraceParamBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyTraceParamBusiness();

            try
            {
                this._ds = _SECSStrategyTraceParamBusiness.SaveTraceParameter(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }

        [WebMethod]
        public DataSet GetEventParameterListForEG(byte[] p_Data)
        {
            SECSStrategyEventGroupData _secsStrategyEventGroupData = (SECSStrategyEventGroupData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyEventGroupData");

            try
            {
                this._ds = _secsStrategyEventGroupData.GetEventParameterList(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }

        #endregion

        #region : Trace

        [WebMethod]
        public DataSet GetParamFromTRID(byte[] buffer)
        {
            DataSet ds = new DataSet();

            try
            {
                //ds = new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyTraceData().GetParamFromTRID(buffer);
                EDAStrategyTraceData _DataSet = (EDAStrategyTraceData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyTraceData");
                ds = _DataSet.GetParamFromTRID(buffer);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        /// <summary>
        /// Get Compressed Trace Data
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetTraceTrxFileData(byte[] btdata)
        {
            TraceTrxData traceTrxData = (TraceTrxData)DataServerFactory.GetInstance().GetDataServer("TraceTrxData");

            try
            {
                this._ds = traceTrxData.GetTraceTrxFileData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Get Compressed Vitual Simulation Trace Data
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetSimulationTraceTrxFileData(byte[] btdata)
        {
            TraceTrxData traceTrxData = (TraceTrxData)DataServerFactory.GetInstance().GetDataServer("TraceTrxData");

            try
            {
                this._ds = traceTrxData.GetSimulationTraceTrxFileData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : TRACE SUM PARAM PLAN

        /// <summary>
        /// Get Compressed Trace Data
        /// </summary>
        /// <param name="btdata"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetTraceSumParameter(byte[] btdata)
        {
            ConditionData conditionData = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");

            try
            {
                this._ds = conditionData.GetTraceSumParameter(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceSumParamPlan(byte[] btdata)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.QueryTraceSumPlan(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceTimeSumParamPlan(byte[] btdata)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.QueryTraceTimeSumPlan(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool SaveTraceSumParameter(byte[] btdata)
        {
            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness sumStratergyCommonBuz = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness();

            try
            {
                this._bSuccess = sumStratergyCommonBuz.SaveTraceSumParameter(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }

        [WebMethod]
        public DataSet CheckTraceSumPlan(byte[] btdata)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.CheckTraceSumPlan(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool SaveTraceSumParamPlan(byte[] btdata)
        {
            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness sumStratergyCommonBuz = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness();

            try
            {
                this._bSuccess = sumStratergyCommonBuz.SaveTraceSumParamPlan(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }

        [WebMethod]
        public bool SaveTraceSumPlan_V2(byte[] btdata)
        {
            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness sumStratergyCommonBuz = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness();

            try
            {
                this._bSuccess = sumStratergyCommonBuz.SaveTraceSumPlan_V2(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }

        [WebMethod]
        public bool SaveTraceSumPlan_V3(byte[] btdata)
        {
            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness sumStratergyCommonBuz = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness();

            try
            {
                this._bSuccess = sumStratergyCommonBuz.SaveTraceSumPlan_V3(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }

        [WebMethod]
        public bool SaveTraceTimeSumPlan(byte[] btdata)
        {
            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness sumStratergyCommonBuz = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness();

            try
            {
                this._bSuccess = sumStratergyCommonBuz.SaveTraceTimeSumPlan(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }

        [WebMethod]
        public bool DeleteTraceSumParamPlanData(byte[] btdata)
        {
            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness sumStratergyCommonBuz = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness();

            try
            {
                this._bSuccess = sumStratergyCommonBuz.DeleteTraceSumParamPlanData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }

        [WebMethod]
        public bool SaveTraceSumParamAndPlanData(byte[] btdata)
        {
            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness sumStratergyCommonBuz = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryStrategCommonBusiness();

            try
            {
                this._bSuccess = sumStratergyCommonBuz.SaveTraceSumParamAndPlanData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._bSuccess;
        }

        [WebMethod]
        public DataSet GetTraceParameter(byte[] btdata)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.GetTraceParameter(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetTraceSumParameters(byte[] btdata)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.GetTraceSumParameters(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// EQP_SUM_PARAM_PLAN_MST_PP 조회
        /// : 조건 = "Module ID"
        /// </summary>
        /// <param name="baData"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetSummaryParamPlan(byte[] btdata)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.GetSummaryParamPlan(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// EQP_SUM_PARAM_MST_PP 조회
        /// : 조건 = "Module ID"
        /// </summary>
        /// <param name="baData"></param>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetSummaryParamMST(byte[] btdata)
        {
            SumParamPlanData sumParamPlanData = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            try
            {
                this._ds = sumParamPlanData.GetSummaryParamMST(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public int CopyTraceSummaryPlan(int category, string pSourceEqpId, string pSourceModuleId, string pSourceDcpId, string pUserName, DataTable pTargetInfo)
        {
            int iRetValue = -1;
            DataSet ds = new DataSet();
            SumParamPlanData sppd = (SumParamPlanData)DataServerFactory.GetInstance().GetDataServer("SumParamPlanData");

            switch (category)
            {
                case 0: //new
                    ds = sppd.NewTraceSummaryPlan(pSourceEqpId, pSourceModuleId, pSourceDcpId, pUserName, pTargetInfo);

                    if (ds != null)
                        iRetValue = 1;

                    break;
                case 1: //append
                    ds = sppd.AppendTraceSummaryPlan(pSourceEqpId, pSourceModuleId, pSourceDcpId, pUserName, pTargetInfo);

                    if (ds != null)
                        iRetValue = 1;

                    break;
                case 2: //overwrite
                    ds = sppd.OverwriteTraceSummaryPlan(pSourceEqpId, pSourceModuleId, pSourceDcpId, pUserName, pTargetInfo);

                    if (ds != null)
                        iRetValue = 1;

                    break;
                default:
                    sppd = null;

                    break;
            }

            return iRetValue;
        }

        #endregion

        #region : Target Data

        /// <summary>
        /// Gets Target Data from Target_MST_PP
        /// </summary>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet GetTargetData()
        {
            TargetConfigData commondata = (TargetConfigData)DataServerFactory.GetInstance().GetDataServer("TargetConfigData");

            try
            {
                this._ds = commondata.GetTargetData();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Gets Target Config Data from Target_Config_MST_PP
        /// </summary>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet GetTargetConfigData(byte[] baData)
        {
            TargetConfigData commondata = (TargetConfigData)DataServerFactory.GetInstance().GetDataServer("TargetConfigData");

            try
            {
                this._ds = commondata.GetTargetConfigData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        /// <summary>
        /// Insert Target Config Data from Target_Config_MST_PP
        /// </summary>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet InsertTargetConfigData(byte[] baData)
        {
            TargetConfigData commondata = (TargetConfigData)DataServerFactory.GetInstance().GetDataServer("TargetConfigData");

            try
            {
                this._ds = commondata.InsertTargetConfigData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Delete Target Config Data from Target_Config_MST_PP
        /// </summary>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet DeleteTargetConfigData(byte[] baData)
        {
            TargetConfigData commondata = (TargetConfigData)DataServerFactory.GetInstance().GetDataServer("TargetConfigData");

            try
            {
                this._ds = commondata.DeleteTargetConfigData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Update Target Config Data from Target_Config_MST_PP
        /// </summary>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet UpdateTargetConfigData(byte[] baData)
        {
            TargetConfigData commondata = (TargetConfigData)DataServerFactory.GetInstance().GetDataServer("TargetConfigData");

            try
            {
                this._ds = commondata.UpdateTargetConfigData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        /// <summary>
        /// Update Target Data from Target_Config_MST_PP
        /// </summary>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet UpdateTargetData(byte[] baData)
        {
            TargetConfigData commondata = (TargetConfigData)DataServerFactory.GetInstance().GetDataServer("TargetConfigData");

            try
            {
                this._ds = commondata.UpdateTargetData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }



        /// <summary>
        /// Delete Target Data from Target_Config_MST_PP
        /// </summary>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet DeleteTargetData(byte[] baData)
        {
            TargetConfigData commondata = (TargetConfigData)DataServerFactory.GetInstance().GetDataServer("TargetConfigData");

            try
            {
                this._ds = commondata.DeleteTargetData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// Insert Target Data from Target_Config_MST_PP
        /// </summary>
        /// <returns>DataSet</returns>
        [WebMethod]
        public DataSet InsertTargetData(byte[] baData)
        {
            TargetConfigData commondata = (TargetConfigData)DataServerFactory.GetInstance().GetDataServer("TargetConfigData");

            try
            {
                this._ds = commondata.InsertTargetData(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        #endregion

        #region : Normalization

        [WebMethod]
        public DataSet GetLineBySite(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetLineBySite(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetFabByLine(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetFabByLine(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetNormalizationTreeData()
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetNormalizationTreeData();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetSumParamListTreeData(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetSumParamListTreeData(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetNormalizationList(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetNormalizationList(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetNormalBaseData(
            string eqpIDList
            , string dcpIDList
            , string aliasList
            , string productIDList
            , string recipeIDList
            , string stepIDList
            , string areaRawID
            , string eqpModel
            , string paramAlias
            , string sContextType
            )
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetNormalBaseData(eqpIDList, dcpIDList, aliasList, productIDList, recipeIDList, stepIDList,areaRawID,eqpModel,paramAlias, sContextType);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEqpIdList(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetEqpIdList(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetDcpIdList(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetDcpIdList(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetModuleAliasList(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetModuleAliasList(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetModuleAliasList_v2(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetModuleAliasList_v2(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetProductIdList(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetProductIdList(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetStepIdListWithRecipeID(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetStepIdListWithRecipeID(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetRecipeIdListWithProductID(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetRecipeIdListWithProductID(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetRecipeIdList(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetRecipeIdList(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetStepIdList(byte[] pParam)
        {
            NormalizationData normData = (NormalizationData)DataServerFactory.GetInstance().GetDataServer("NormalizationData");

            try
            {
                this._ds = normData.GetStepIdList(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveNormalizationData(byte[] p_Data)
        {
            BISTel.eDCP.Business.Server.Normalization.NormalizationBusiness normalBuiz = new BISTel.eDCP.Business.Server.Normalization.NormalizationBusiness();

            try
            {
                this._ds = normalBuiz.SaveNormalizationData(p_Data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
                DSUtil.SetResult(this._ds, 0, "ERROR", ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public bool SaveNormalizationData_V2(byte[] baData)
        {
            BISTel.eDCP.Business.Server.Normalization.NormalizationBusiness normalBuiz = new BISTel.eDCP.Business.Server.Normalization.NormalizationBusiness();

            try
            {
                this._isOK = normalBuiz.SaveNormalizationData_V2(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._isOK;
        }

        [WebMethod]
        public bool SendSetNDMConfig(byte[] baData)
        {
            BISTel.eDCP.Business.Server.Interface.MsgInterfaceBusiness msgBusiness = new BISTel.eDCP.Business.Server.Interface.MsgInterfaceBusiness();

            try
            {
                this._isOK = msgBusiness.SendToNDM(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._isOK;
        }
        #endregion

        #region : Monitoring
        [WebMethod]
        public DataSet GetIntervalCode()
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.GetIntervalCode();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetConnectorEQPData(byte[] btdata)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.GetConnectorEQPData (btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetCollectorEQPData(byte[] btdata)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.GetCollectorEQPData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetInitCollectorData(byte[] btdata)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.GetInitCollectorData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetEqpInfoByFramework(byte[] btdata)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.GetEqpInfoByFramework(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }


        [WebMethod]
        public DataSet GetConnectorState(byte[] btdata)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.GetConnectorState(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetFrameworkListByYTap(byte[] btdata)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.GetFrameworkListByYTap(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetExternalState()
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.GetExternalState();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SaveExternalState(byte[] bData)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.SaveExternalState(bData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public string UpdateWarningState(string rawid)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");
            
            try
            {
                this._sSuccess = monData.UpdateWarningState(rawid);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._sSuccess;
        }

        [WebMethod]
        public DataSet yTapGetEQPList(byte[] bData)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.yTapGetEQPList(bData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion

        #region : DataCompare

        // EDA Data Compare를 위해 기존 DataCompare로직 삭제 후 추가함. 2015.06.04 David Lee

        [WebMethod]
        public DataSet GetDCPMaxVersion(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.SECSStrategy.SECSStrategyCommonData().GetDCPMaxVersion(baData);
                SECSStrategyCommonData _DataSet = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
                return _DataSet.GetDCPMaxVersion(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetContext_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetContext_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetContext_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetTRID_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetTRID_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetTRID_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetTraceParam_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetTraceParam_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetTraceParam_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetEG_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetEG_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetEG_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetEGEvent_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetEGEvent_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetEGEvent_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetEvent_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetEvent_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetEvent_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetEventParam_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetEventParam_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetEventParam_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetSumParam_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetSumParam_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetSumParam_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetTimeSumParam_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetTimeSumParam_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetTimeSumParam_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetAlarm_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetAlarm_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetAlarm_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetTrigger_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetTrigger_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetTrigger_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetTrigger_Param_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetTrigger_Param_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetTrigger_Param_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public byte[] GetModuleStructure_DataCompare(byte[] baData)
        {
            try
            {
                //return new BISTel.eDCP.Data.Server.Common.DCPCompareData().GetModuleStructure_DataCompare(baData);
                DCPCompareData _DataSet = (DCPCompareData)DataServerFactory.GetInstance().GetDataServer("DCPCompareData");
                return _DataSet.GetModuleStructure_DataCompare(baData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region : msg communication status :
        [WebMethod]
        public DataSet GetMsgCommMonitoring(byte[] pParam)
        {
            MonitoringData monData = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");

            try
            {
                this._ds = monData.GetMsgCommMonitoring(pParam);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        
        #endregion

        [WebMethod]
        public DataSet GetEqpSummaryTrxFileData(byte[] btdata)
        {
            BISTel.eDCP.Business.Server.SummaryStrategy.SummaryDataBusiness sumData = new BISTel.eDCP.Business.Server.SummaryStrategy.SummaryDataBusiness();

            try
            {
                this._ds = sumData.GetEQPSummaryData(btdata);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        
        #region DCP Backup & Rollback

        // inserted by J.K.Jang 2010.11.16
        // Issue : P3-3131 (DCP Backup & Rollback)
        // ------------------------------>
        [WebMethod]
        public DataSet GetDCPVersion(byte[] buffer)
        {
            SECSStrategyDCPRollback service = (SECSStrategyDCPRollback)DataServerFactory.GetInstance().GetDataServer("SECSStrategyDCPRollback");
            try
            {
                this._ds = service.getDCPVersion(buffer);
            }
            catch(Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetDCPVersionList(byte[] data)
        {
            SECSStrategyDCPRollback rollbackDataService = (SECSStrategyDCPRollback)DataServerFactory.GetInstance().GetDataServer("SECSStrategyDCPRollback");
            try
            {
                this._ds = rollbackDataService.getDCPVersionList(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet backup_ForceRefresh(byte[] data)
        {
            SECSStrategyDCPRollback rollbackDataService = (SECSStrategyDCPRollback)DataServerFactory.GetInstance().GetDataServer("SECSStrategyDCPRollback");
            try
            {
                this._ds = rollbackDataService.backup_ForceRefresh(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet backup_dcp_EQP_DCP_MST_PP(byte[] data)
        {
            SECSStrategyDCPRollback rollbackDataService = (SECSStrategyDCPRollback)DataServerFactory.GetInstance().GetDataServer("SECSStrategyDCPRollback");
            try
            {
                this._ds = rollbackDataService.backup_DCP_MST_PP(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet Backup_DCP(byte[] data)
        {
            SECSStrategyDCPRollback rollbackDataService = (SECSStrategyDCPRollback)DataServerFactory.GetInstance().GetDataServer("SECSStrategyDCPRollback");
            try
            {
                this._ds = rollbackDataService.backup_DCP(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet Restore_DCP(byte[] data)
        {
            SECSStrategyDCPRollback rollbackDataService = (SECSStrategyDCPRollback)DataServerFactory.GetInstance().GetDataServer("SECSStrategyDCPRollback");
            try
            {
                this._ds = rollbackDataService.restore_DCP(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        #endregion
        
        [WebMethod]
        public int GetDCPVersionOld(byte[] buffer)
        {
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                return dataService.GetDCPVersionOld(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return -1;
        }

        // inserted by J.K.Jang 2010.11.18
        // Issue : P3-3655 
        // ------------------------------>
        [WebMethod]
        public int GetMaxDCPVersion(byte[] data)
        {
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                return dataService.GetMaxDCPVersion(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return -1;
        }

        [WebMethod]
        public int GetMaxForceRefreshVersion(byte[] data)
        {
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                return dataService.GetMaxForceRefreshVersion(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return -1;
        }

        [WebMethod]
        public string GetActivatedDCPId(byte[] data)
        {
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                return (string)dataService.GetActivatedDCPId(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return String.Empty;
        }


        [WebMethod]
        public DataSet GetActivatedDCPIdDs(byte[] data)
        {
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                return (DataSet)dataService.GetActivatedDCPIdDs(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return null;
        }

        [WebMethod]
        public DataSet GetDCPId(byte[] data)
        {
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                this._ds = dataService.GetDCPID(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return _ds;
        }

        [WebMethod]
        public DataSet InsertForceRefreshHistory(byte[] data)
        {
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                this._ds =  dataService.InsertForceRefreshHistory(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        // <------------------------------

        [WebMethod]
        public DataSet GetMultiEQPForceRefreshList(byte[] baData)
        {
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                this._ds = dataService.GetMultiEQPForceRefreshList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        [WebMethod]
        public DataSet GetMultiDCPlanControlList(byte[] baData)
        {
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                this._ds = dataService.GetMultiDCPlanControlList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
            return this._ds;
        }

        #region AppInitialize
        [WebMethod]
        public void GetAppInitialize()
        {
            AppInitializeData AppData = (AppInitializeData)DataServerFactory.GetInstance().GetDataServer("AppInitializeData");

            try
            {
                AppData.GetApplnitialize();
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }
        }
        #endregion

        [WebMethod]
        public DataSet GetPlanData(byte[] pData)
        {
            DataSet dsReturn = null;
            SECSStrategyCommonData dataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");

            try
            {
                dsReturn = dataService.GetPlanData(pData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return dsReturn;
        }

        [WebMethod]
        public DataSet GetPlanSourceList(byte[] baData)        
        {
            SECSStrategyCommonData secsStrategyCommonData = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");

            try
            {
                this._ds = secsStrategyCommonData.GetPlanSourceList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;            
        }


        [WebMethod]
        public DataSet GetPlanTargetList(byte[] baData)
        {
            SECSStrategyCommonData secsStrategyCommonData = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");

            try
            {
                this._ds = secsStrategyCommonData.GetPlanTargetList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        
        [WebMethod]
        public DataSet GetPlanTargetTraceMultiCopyParamList(byte[] baData)
        {
            SECSStrategyCommonData secsStrategyCommonData = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");

            try
            {
                this._ds = secsStrategyCommonData.GetPlanTargetTraceMultiCopyParamList(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
        [WebMethod]
        public DataSet GetDCPArrayParam(byte[] buffer)
        {
            SECSStrategyCommonData secsStrategyCommonData = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                this._ds = secsStrategyCommonData.GetDCPArrayParam(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public int GetDCPArrayParamCnt(byte[] buffer)
        {
            SECSStrategyCommonData secsStrategyCommonData = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            int count = 0;
            try
            {
                count = secsStrategyCommonData.GetDCPArrayParamCnt(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return count;
        }

        [WebMethod]
        public DataSet GetComparePlanCopy(byte[] buffer)
        {
            SECSStrategyCommonData secsStrategyCommonData = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                this._ds = secsStrategyCommonData.GetComparePlanCopy(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public string SendWaitPlanMultiCopyValidation(byte[] baData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness _SECSStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();
            string Result = string.Empty;
            try
            {
                Result = _SECSStrategyCommonBusiness.SendWaitPlanMultiCopyValidation(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return Result;
        }


        [WebMethod]
        public string SendWaitPlanMultiCopyDeploy(byte[] baData)
        {
            BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness _SECSStrategyCommonBusiness = new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyCommonBusiness();
            string Result = string.Empty;
            try
            {
                Result = _SECSStrategyCommonBusiness.SendWaitPlanMultiCopyDeploy(baData);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return Result;
        }

        [WebMethod]
        public DataSet GetXEQPEDAModelVersionTreeControlFilterData(byte[] queryDataBytesArray)
        {
            ConditionData conditionBiz = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            DataSet ds = new DataSet();
            try
            {
                ds = conditionBiz.GetXEQPEDAModelVersionTreeControlFilterData(queryDataBytesArray);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

           

            return ds;
        }

        [WebMethod]
        public DataSet GetDCPlanCommonTree(byte[] parameterArray)
        {
            ConditionData conditionBiz = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            DataSet ds = new DataSet();
            try
            {
                ds = conditionBiz.GetDCPlanCommonTree(parameterArray);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }



            return ds;
        }


        [WebMethod]
        public DataSet GetXEQPModelVersionTreeControlFilterData(byte[] queryDataBytesArray)
        {
            ConditionData conditionBiz = (ConditionData)DataServerFactory.GetInstance().GetDataServer("ConditionData");
            DataSet ds = new DataSet();
            try
            {
                ds = conditionBiz.GetXEQPModelVersionTreeControlFilterData(queryDataBytesArray);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }



            return ds;
        }

        [WebMethod]
        public bool GetViewExist(string viewName)
        {
            //return new BISTel.eDCP.Data.Server.Monitoring.MonitoringData().GetViewExist(viewName);
            MonitoringData _DataSet = (MonitoringData)DataServerFactory.GetInstance().GetDataServer("MonitoringData");
            return _DataSet.GetViewExist(viewName);
        }

        [WebMethod]
        public DataSet GetEqpHistoryList(byte[] buffer)
        {
            DataSet ds = null;

            try
            {
                ds = new EQPHistoryData().GetEqpHistoryList(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        [WebMethod]
        public string ResetEqpuimentList(byte[] buffer)
        {
            string strResult = null;
            BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness _eqpConfigBusiness = new BISTel.eDCP.Business.Server.CommonAdmin.EQPConfigBusiness();

            try
            {
                strResult = _eqpConfigBusiness.ResetEqpuimentList(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return strResult;
        }

        [WebMethod]
        public DataSet GetNotDisplayModuleList(byte[] buffer)
        {
            DataSet ds = null;

            try
            {
                ds = new EQPHistoryData().GetNotDisplayModuleList(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return ds;
        }

        [WebMethod]
        public DataSet GetImportTargetModuleList(byte[] buffer)
        {
            SECSStrategyCommonData secsStrategyCommonData = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                this._ds = secsStrategyCommonData.GetImportTargetModuleList(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet Delete_DCP_History(byte[] data)
        {
            SECSStrategyDCPRollback HistoryDataService = (SECSStrategyDCPRollback)DataServerFactory.GetInstance().GetDataServer("SECSStrategyDCPRollback");
            try
            {
                this._ds = HistoryDataService.Delete_DCP_History(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetVirtualData(byte[] data)
        {
            SECSStrategyCommonData CommonDataService = (SECSStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyCommonData");
            try
            {
                this._ds = CommonDataService.GetVirtualData(data);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public string UpdateVirtualParameterFormula(byte[] buffer)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().UpdateVirtualParameterFormula(buffer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string SaveVirtualTemplateFormula(byte[] buffer)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().SaveVirtualTemplateFormula(buffer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public string DeleteTemplateFormula(byte[] buffer)
        {
            try
            {
                return new BISTel.eDCP.Business.Server.SECSStrategy.SECSStrategyVirtualBusiness().DeleteTemplateFormula(buffer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [WebMethod]
        public DataSet GetTemplateFormulaList(byte[] buffer)
        {
            try
            {
                //this._ds = new SECSStrategyVirtualData().GetTemplateFormulaList(buffer);
                SECSStrategyVirtualData _DataSet = (SECSStrategyVirtualData)DataServerFactory.GetInstance().GetDataServer("SECSStrategyVirtualData");
                this._ds = _DataSet.GetTemplateFormulaList(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet SyncEDAEquipmentStructure(byte[] buffer)
        {
            try
            {
                //this._ds = new EQPConfigData().SyncEDAEquipmentStructure(buffer);
                EQPConfigData _DataSet = (EQPConfigData)DataServerFactory.GetInstance().GetDataServer("EQPConfigData");
                this._ds = _DataSet.SyncEDAEquipmentStructure(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }

        [WebMethod]
        public DataSet GetModelledData(byte[] buffer)
        {
            try
            {
                //this._ds = new BISTel.eDCP.Data.Server.EDAStrategy.EDAStrategyCommonData().GetModelledData(buffer);
                EDAStrategyCommonData _DataSet = (EDAStrategyCommonData)DataServerFactory.GetInstance().GetDataServer("EDAStrategyCommonData");
                this._ds = _DataSet.GetModelledData(buffer);
            }
            catch (Exception ex)
            {
                EESUtil.ThrowExceptionMessage(ex.Message, ex.StackTrace);
            }

            return this._ds;
        }
    }
}


