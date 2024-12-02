using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.SQLHandler;

namespace BISTel.eSPC.Custom.Data.Server
{
    public class DataServerFactory
    {
        private string _dbType = null;

        private static readonly object lockObject = new object();
        private static DataServerFactory _factory = null;

        public static string ORACLE = "ORACLE";
        public static string MSSQL = "MSSQL";
        public static string GAUSS = "GAUSS";

        public static DataServerFactory GetInstance()
        {
            if (_factory == null)
            {
                lock (lockObject)
                {
                    if (_factory == null)
                    {
                        _factory = new DataServerFactory();
                    }
                }
            }
            return _factory;
        }

        private DataServerFactory()
        {
            string dbType = "";
            //dbType = SQLConfiguration.GetDBType(Definition.DBName);
            dbType = Configuration.GetConfigValue("configuration/general/dbconfig/@dbType", "");
            LogHandler.LogWriteDB(LogHandler.LogType.Information, Definition.DB_NAME, "DB Type Configuration [configuration/general/dbconfig/@dbType] : " + dbType);
            if (dbType != null && dbType.Length > 0)
            {
                this._dbType = dbType;
            }
            else
            {
                this._dbType = ORACLE;
                LogHandler.LogWriteDB(LogHandler.LogType.Information, Definition.DB_NAME, "DB Type Configuration is empty. Default DB Type will be used : " + ORACLE);
            }
            LogHandler.LogWriteDB(LogHandler.LogType.Information, Definition.DB_NAME, "DataServerFactory created : " + this._dbType);
        }

        public string DBType
        {
            get { return this._dbType; }
        }

        public DataBase GetDataServer(string p_name)
        {
            DataBase server = null;
            if (this._dbType == ORACLE)
            {
                server = GetOracleDataServer(p_name);
            }
            else if (this._dbType == GAUSS)
            {
                server = GetGaussDataServer(p_name);
            }
            else
            {
                server = GetDefaultDataServer(p_name);
            }
            return server;
        }

        private DataBase GetDefaultDataServer(string p_name)
        {
            DataBase server = null;
            switch (p_name)
            {
                //case "AnalysisData":
                //    server = new BISTel.eSPC.Data.Server.Analysis.AnalysisData();
                //    break;
                //case "ATTConditionData":
                //    server = new BISTel.eSPC.Data.Server.Common.ATTConditionData();
                //    break;
                //case "ATTOCAPData":
                //    server = new BISTel.eSPC.Data.Server.OCAP.ATTOCAPData();
                //    break;
                //case "ATTProcessCapabilityData":
                //    server = new BISTel.eSPC.Data.Server.Report.ATTProcessCapabilityData();
                //    break;
                case "CommonData":
                    server = new BISTel.eSPC.Custom.Data.Server.Common.CommonData();
                    break;
                //case "ConditionData":
                //    server = new BISTel.eSPC.Data.Server.Common.ConditionData();
                //    break;
                //case "InterfaceData":
                //    server = new BISTel.eSPC.Data.Server.InterfaceData();
                //    break;
                //case "OCAPData":
                //    server = new BISTel.eSPC.Data.Server.OCAP.OCAPData();
                //    break;
                //case "ProcessCapabilityData":
                //    server = new BISTel.eSPC.Data.Server.Report.ProcessCapabilityData();
                //    break;
                //case "SPCATTControlChartData":
                //    server = new BISTel.eSPC.Data.Server.Report.SPCATTControlChartData();
                //    break;
                //case "SPCATTDataExport":
                //    server = new BISTel.eSPC.Data.Server.Tool.SPCATTDataExport();
                //    break;
                //case "SPCATTModelCompareData":
                //    server = new BISTel.eSPC.Data.Server.Compare.SPCATTModelCompareData();
                //    break;
                //case "SPCATTModelData":
                //    server = new BISTel.eSPC.Data.Server.Modeling.SPCATTModelData();
                //    break;
                //case "SPCATTModelHistoryData":
                //    server = new BISTel.eSPC.Data.Server.History.SPCATTModelHistoryData();
                //    break;
                //case "SPCControlChartData":
                //    server = new BISTel.eSPC.Data.Server.Report.SPCControlChartData();
                //    break;
                //case "SPCDataExport":
                //    server = new BISTel.eSPC.Data.Server.Tool.SPCDataExport();
                //    break;
                //case "SPCMigrationData":
                //    server = new BISTel.eSPC.Data.Server.Tool.SPCMigrationData();
                //    break;
                //case "SPCModelCompareData":
                //    server = new BISTel.eSPC.Data.Server.Compare.SPCModelCompareData();
                //    break;
                //case "SPCModelData":
                //    server = new BISTel.eSPC.Custom.Data.Server.Modeling.SPCModelData();
                //    break;
                //case "SPCModelDataCall":
                //    server = new BISTel.eSPC.Data.Server.Modeling.SPCModelDataCall();
                //    break;
                //case "SPCModelHistoryData":
                //    server = new BISTel.eSPC.Data.Server.History.SPCModelHistoryData();
                //    break;
                //case "StandardModelData":
                //    server = new BISTel.eSPC.Data.Server.QualityControl.StandardModelData();
                //    break;
                case "MultiSPCModelData":
                    server = new BISTel.eSPC.Custom.Data.Server.Modeling.MultiSPCModelData();
                    break;
                case "MultiConditionData":
                    server = new BISTel.eSPC.Custom.Data.Server.Common.MultiConditionData();
                    break;
                case "MultiSPCControlChartData":
                    server = new BISTel.eSPC.Custom.Data.Server.Report.MultiSPCControlChartData();
                    break;
                case "ProcessCapabilityData":
                    server = new BISTel.eSPC.Custom.Data.Server.Report.ProcessCapabilityData();
                    break;
                default:
                    break;
            }
            return server;
        }

        private DataBase GetOracleDataServer(string p_name)
        {
            DataBase server = null;
            switch (p_name)
            {
                //case "AnalysisData":
                //    server = new BISTel.eSPC.Data.Server.Analysis.AnalysisData();
                //    break;
                //case "ATTConditionData":
                //    server = new BISTel.eSPC.Data.Server.Common.ATTConditionData();
                //    break;
                //case "ATTOCAPData":
                //    server = new BISTel.eSPC.Data.Server.OCAP.ATTOCAPData();
                //    break;
                //case "ATTProcessCapabilityData":
                //    server = new BISTel.eSPC.Data.Server.Report.ATTProcessCapabilityData();
                //    break;
                case "CommonData":
                    server = new BISTel.eSPC.Custom.Data.Server.Common.CommonData();
                    break;
                //case "ConditionData":
                //    server = new BISTel.eSPC.Data.Server.Common.ConditionData();
                //    break;
                //case "InterfaceData":
                //    server = new BISTel.eSPC.Data.Server.InterfaceData();
                //    break;
                //case "OCAPData":
                //    server = new BISTel.eSPC.Data.Server.OCAP.OCAPData();
                //    break;
                //case "ProcessCapabilityData":
                //    server = new BISTel.eSPC.Data.Server.Report.ProcessCapabilityData();
                //    break;
                //case "SPCATTControlChartData":
                //    server = new BISTel.eSPC.Data.Server.Report.SPCATTControlChartData();
                //    break;
                //case "SPCATTDataExport":
                //    server = new BISTel.eSPC.Data.Server.Tool.SPCATTDataExport();
                //    break;
                //case "SPCATTModelCompareData":
                //    server = new BISTel.eSPC.Data.Server.Compare.SPCATTModelCompareData();
                //    break;
                //case "SPCATTModelData":
                //    server = new BISTel.eSPC.Data.Server.Modeling.SPCATTModelData();
                //    break;
                //case "SPCATTModelHistoryData":
                //    server = new BISTel.eSPC.Data.Server.History.SPCATTModelHistoryData();
                //    break;
                //case "SPCControlChartData":
                //    server = new BISTel.eSPC.Data.Server.Report.SPCControlChartData();
                //    break;
                //case "SPCDataExport":
                //    server = new BISTel.eSPC.Data.Server.Tool.SPCDataExport();
                //    break;
                //case "SPCMigrationData":
                //    server = new BISTel.eSPC.Data.Server.Tool.SPCMigrationData();
                //    break;
                //case "SPCModelCompareData":
                //    server = new BISTel.eSPC.Data.Server.Compare.SPCModelCompareData();
                //    break;
                //case "SPCModelData":
                //    server = new BISTel.eSPC.Custom.Data.Server.Modeling.SPCModelData();
                //    break;
                //case "SPCModelDataCall":
                //    server = new BISTel.eSPC.Data.Server.Modeling.SPCModelDataCall();
                //    break;
                //case "SPCModelHistoryData":
                //    server = new BISTel.eSPC.Data.Server.History.SPCModelHistoryData();
                //    break;
                //case "StandardModelData":
                //    server = new BISTel.eSPC.Data.Server.QualityControl.StandardModelData();
                //    break;
                case "MultiSPCModelData":
                    server = new BISTel.eSPC.Custom.Data.Server.Modeling.MultiSPCModelData();
                    break;
                case "MultiConditionData":
                    server = new BISTel.eSPC.Custom.Data.Server.Common.MultiConditionData();
                    break;
                case "MultiSPCControlChartData":
                    server = new BISTel.eSPC.Custom.Data.Server.Report.MultiSPCControlChartData();
                    break;
                case "ProcessCapabilityData":
                    server = new BISTel.eSPC.Custom.Data.Server.Report.ProcessCapabilityData();
                    break;
                default:
                    break;
            }
            return server;
        }

        private DataBase GetGaussDataServer(string p_name)
        {
            DataBase server = null;
            switch (p_name)
            {
                //case "AnalysisData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Analysis.AnalysisData();
                //    break;
                //case "ATTConditionData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Common.ATTConditionData();
                //    break;
                //case "ATTOCAPData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.OCAP.ATTOCAPData();
                //    break;
                //case "ATTProcessCapabilityData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Report.ATTProcessCapabilityData();
                //    break;
                case "CommonData":
                    server = new BISTel.eSPC.Custom.Data.Server.Gauss.Common.CommonData();
                    break;
                //case "ConditionData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Common.ConditionData();
                //    break;
                //case "InterfaceData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.InterfaceData();
                //    break;
                //case "OCAPData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.OCAP.OCAPData();
                //    break;
                //case "ProcessCapabilityData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Report.ProcessCapabilityData();
                //    break;
                //case "SPCATTControlChartData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Report.SPCATTControlChartData();
                //    break;
                //case "SPCATTDataExport":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Tool.SPCATTDataExport();
                //    break;
                //case "SPCATTModelCompareData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Compare.SPCATTModelCompareData();
                //    break;
                //case "SPCATTModelData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Modeling.SPCATTModelData();
                //    break;
                //case "SPCATTModelHistoryData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.History.SPCATTModelHistoryData();
                //    break;
                //case "SPCControlChartData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Report.SPCControlChartData();
                //    break;
                //case "SPCDataExport":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Tool.SPCDataExport();
                //    break;
                //case "SPCMigrationData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Tool.SPCMigrationData();
                //    break;
                //case "SPCModelCompareData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Compare.SPCModelCompareData();
                //    break;
                //case "SPCModelData":
                //    server = new BISTel.eSPC.Custom.Data.Server.Gauss.Modeling.SPCModelData();
                //    break;
                //case "SPCModelDataCall":
                //    server = new BISTel.eSPC.Data.Server.Gauss.Modeling.SPCModelDataCall();
                //    break;
                //case "SPCModelHistoryData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.History.SPCModelHistoryData();
                //    break;
                //case "StandardModelData":
                //    server = new BISTel.eSPC.Data.Server.Gauss.QualityControl.StandardModelData();
                //    break;
                case "MultiSPCModelData":
                    server = new BISTel.eSPC.Custom.Data.Server.Gauss.Modeling.MultiSPCModelData();
                    break;
                case "ModelingCustomData":
                    server = new BISTel.eSPC.Custom.Data.Server.Gauss.Modeling.ModelingCustomData();
                    break;
                case "MultiConditionData":
                    server = new BISTel.eSPC.Custom.Data.Server.Gauss.Common.MultiConditionData();
                    break;
                case "MultiSPCControlChartData":
                    server = new BISTel.eSPC.Custom.Data.Server.Gauss.Report.MultiSPCControlChartData();
                    break;
                case "ProcessCapabilityData":
                    server = new BISTel.eSPC.Custom.Data.Server.Gauss.Report.ProcessCapabilityData();
                    break;
                default:
                    break;
            }
            return server;
        }
    }
}
