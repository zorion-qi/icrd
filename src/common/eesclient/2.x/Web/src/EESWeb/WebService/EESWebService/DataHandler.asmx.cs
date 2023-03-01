using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Web.Services;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.SQLHandler;
using BISTel.PeakPerformance.Client.EESSQLDataType;


namespace BISTel.PeakPerformance.Web.EES.WebService.EESWebService
{

	/// <summary>
	/// Service1에 대한 요약 설명입니다.
	/// </summary>
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class DataHandler : System.Web.Services.WebService
	{
		public DataHandler()
		{
			//CODEGEN: 이 호출은 ASP.NET 웹 서비스 디자이너에 필요합니다.
			InitializeComponent();
		}

		#region 구성 요소 디자이너에서 생성한 코드

		//웹 서비스 디자이너에 필요합니다. 
		private IContainer components = null;

		/// <summary>
		/// 디자이너 지원에 필요한 메서드입니다.
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
		/// </summary>
		private void InitializeComponent()
		{
		}

		/// <summary>
		/// 사용 중인 모든 리소스를 정리합니다.
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#endregion

		[WebMethod]
		public DataSet GetDBInformations()
		{
            //To Do 
            // Green IT ?섏젙


			DataSet ds = new DataSet();
			ds.Tables.Add("table0");
			ds.Tables[0].Columns.Add("DBNAME");
            ds.Tables[0].Columns.Add("DBTYPE");
            ds.Tables[0].Columns.Add("CONNECTSTRING");

            System.Collections.Generic.List<string> dbLists = SQLConfiguration.GetDBList();

            for (int i = 0; i < dbLists.Count; i++)
            {
                try
                {
                    ds.Tables[0].Rows.Add(new string[] { dbLists[i],SQLConfiguration.GetDBType(dbLists[i]),SQLConfiguration.GetDBConnectionString(dbLists[i]) });
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }

            //System.Collections.Specialized.NameValueCollection appSettings = WebConfigHandler.getInstance().GetAppSettings();
            //for (int i = 0; i < appSettings.Count; i++)
            //{
            //    if (appSettings.GetKey(i).ToString() != "ConfigurationFile_URL")
            //    {
            //        try
            //        {
            //            ds.Tables[0].Rows.Add(new string[] { appSettings.GetKey(i).ToString(), appSettings.GetValues(i).ToString() });
            //        }
            //        catch (Exception ex)
            //        {
            //            throw new Exception(ex.Message);
            //        }
            //    }
            //}

			return ds;
		}

        [WebMethod]
        public string DBConnectionTest(string dbName)
        {
            SQLHandler CurrentSQLHandler = new SQLHandler(dbName);
            string query = "SELECT 1 FROM DUAL";
            if (CurrentSQLHandler.DBType.ToUpper() == "GAUSS")
                query = "SELECT 1 FROM SYS_DUMMY";

            EESSQLData sqlData = new EESSQLData(EESConstants.DataActionType.QUERY, dbName, null, query);

            try
            {
                DataSet ds = CurrentSQLHandler.Query(sqlData.SQL, sqlData.WhereFieldData);
                return ds.Tables[0].Rows.Count > 0 ? "Connection Test Success." : "Connection Test Fail.";
            }
            catch (Exception err)
            {
                return string.Format("Connection Test Fail.{0}{1}", Environment.NewLine, err);
            }
        }

		[WebMethod]
		public DataSet DataHandle(object data)
		{
			IFormatter formatter = new BinaryFormatter();
			MemoryStream stream = new MemoryStream((byte[])data);
			EESSQLDatas obj = (EESSQLDatas)formatter.Deserialize(stream);
			stream.Close();

			Hashtable hstSqlHandler = new Hashtable();

			DataSet ds = new DataSet();

			SQLHandler CurrentSQLHandler = null;

            DataTable dtIdentity = new DataTable("IDENTITY");
            dtIdentity.Columns.Add("DATA");

			try
			{
				for (int i = 0; i < obj.Count; i++)
				{
					EESSQLData sqlData = (EESSQLData)obj[i];
					if (sqlData.DbName.Length == 0)
					{
						sqlData.DbName = "DEFAULT";
					}
					if (hstSqlHandler.Contains(sqlData.DbName) == true)
					{
						CurrentSQLHandler = (SQLHandler)hstSqlHandler[sqlData.DbName];
					}
					else
					{
						CurrentSQLHandler = new SQLHandler(sqlData.DbName);
						hstSqlHandler.Add(sqlData.DbName, CurrentSQLHandler);
						CurrentSQLHandler.BeginTrans();
					}


					if (sqlData.ActionType == EESConstants.DataActionType.INSERT)
					{
						if (CurrentSQLHandler.Insert(sqlData.TableName, sqlData.FieldData) != 1)
						{
							RollBack(hstSqlHandler);
							DSUtil.SetResult(ds, 0, "", CurrentSQLHandler.ErrorMessage, null);
							//LogHandler.LogWrite("DataHandler", "DataHandle", LogHandler.LogType.Error, CurrentSQLHandler.ErrorMessage);
                            LogHandler.LogWriteDB(LogHandler.LogType.Error, "INSERT", CurrentSQLHandler.ErrorMessage);
							return ds;
						}
                        GetAutoGeneratedKey(CurrentSQLHandler, dtIdentity);
					}
					else if (sqlData.ActionType == EESConstants.DataActionType.INSERTBATCH)
					{
						if (CurrentSQLHandler.InsertBatch(sqlData.TableName, sqlData.FieldData) != 1)
						{
							RollBack(hstSqlHandler);
							DSUtil.SetResult(ds, 0, "", CurrentSQLHandler.ErrorMessage, null);
							//LogHandler.LogWrite("DataHandler", "DataHandle", LogHandler.LogType.Error, CurrentSQLHandler.ErrorMessage);
                            LogHandler.LogWriteDB(LogHandler.LogType.Error, "INSERTBATCH", CurrentSQLHandler.ErrorMessage);
							return ds;
						}

					}
					else if (sqlData.ActionType == EESConstants.DataActionType.UPDATE)
					{
						if (CurrentSQLHandler.Update(sqlData.TableName, sqlData.FieldData, sqlData.Where, sqlData.WhereFieldData) != 1)
						{
							RollBack(hstSqlHandler);
							DSUtil.SetResult(ds, 0, "", CurrentSQLHandler.ErrorMessage, null);
							//LogHandler.LogWrite("DataHandler", "DataHandle", LogHandler.LogType.Error, CurrentSQLHandler.ErrorMessage);
                            LogHandler.LogWriteDB(LogHandler.LogType.Error, "UPDATE", CurrentSQLHandler.ErrorMessage);
							return ds;
						}

					}
					else if (sqlData.ActionType == EESConstants.DataActionType.DELETE)
					{
						if (CurrentSQLHandler.Delete(sqlData.TableName, sqlData.Where, sqlData.WhereFieldData) != 1)
						{
							RollBack(hstSqlHandler);
							DSUtil.SetResult(ds, 0, "", CurrentSQLHandler.ErrorMessage, null);
							//LogHandler.LogWrite("DataHandler", "DataHandle", LogHandler.LogType.Error, CurrentSQLHandler.ErrorMessage);
                            LogHandler.LogWriteDB(LogHandler.LogType.Error, "DELETE", CurrentSQLHandler.ErrorMessage);
							return ds;
						}

					}
					else if (sqlData.ActionType == EESConstants.DataActionType.QUERY)
					{
                        string sDecryption = "";
                        if (BISTel.PeakPerformance.Client.CommonLibrary.Configuration.getInstance().QueryEncryption.Equals(true))
                        {
                            sDecryption = BISTel.PeakPerformance.Client.CommonLibrary.Crypto.DecryptStringAES(
                                sqlData.SQL,
                                "1001-1002-1003-1004-1005-1006");
                        }
                        else
                        {
                            sDecryption = sqlData.SQL;
                        }

                        ds = CurrentSQLHandler.Query(sDecryption, sqlData.WhereFieldData);

                        if (!string.IsNullOrEmpty(CurrentSQLHandler.ErrorMessage))
					    {
                            RollBack(hstSqlHandler);
                            DSUtil.SetResult(ds, 0, "", CurrentSQLHandler.ErrorMessage, null);
                            return ds;
					        
					    }
                        if (sqlData.SQL.ToUpper().IndexOf("INSERT ") >= 0)
                        {
                            GetAutoGeneratedKey(CurrentSQLHandler, dtIdentity);
                        }

                        //if (ds.Tables.Count == 0)
                        //{
                        //    RollBack(hstSqlHandler);
                        //    DSUtil.SetResult(ds, 0, "", CurrentSQLHandler.ErrorMessage, null);
                        //    return ds;
                        //}
					}

				}
				Commit(hstSqlHandler);
				DSUtil.SetResult(ds, 1, "", "", null);
                ds.Tables.Add(dtIdentity);
			}
			catch (Exception err)
			{
				//LogHandler.LogWrite("DataHandler", "DataHandle", LogHandler.LogType.Error, err.Message);
                LogHandler.LogWriteDB(LogHandler.LogType.Error, "SQL", "", err);
				RollBack(hstSqlHandler);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString(), null);

				throw err;
			}
			finally
			{
				CurrentSQLHandler.Close();
				CurrentSQLHandler = null;
			}

			return ds;
		}
        private void GetAutoGeneratedKey(SQLHandler sqlHandler, DataTable dt)
        {
            try
            {
                dt.Rows.Add(new object[]{ sqlHandler.GetAutoGeneratedKey()[0]});
            }
            catch { }

        }
		private void Commit(Hashtable hstSqlHandler)
		{
			foreach (DictionaryEntry obj in hstSqlHandler)
			{
				SQLHandler sqlHandler = (SQLHandler)obj.Value;
				sqlHandler.Commit();
				sqlHandler.Close();
			}
		}
		private void RollBack(Hashtable hstSqlHandler)
		{
			foreach (DictionaryEntry obj in hstSqlHandler)
			{
				SQLHandler sqlHandler = (SQLHandler)obj.Value;
				sqlHandler.RollBack();
				sqlHandler.Close();
			}

		}
	}
}
