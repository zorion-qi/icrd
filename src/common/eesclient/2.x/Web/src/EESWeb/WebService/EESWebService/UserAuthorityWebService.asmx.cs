using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using System.Text;

using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.SQLHandler;

namespace BISTel.PeakPerformance.Web.EES.WebService.EESWebService
{
	/// <summary>
	/// UserAuthorityWebService의 요약 설명입니다.
	/// </summary>
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class UserAuthorityWebService : System.Web.Services.WebService
	{
		#region definition of table
		
		private readonly string USER_MST_PP = "USER_MST_PP";
		private readonly string USER_GROUP_MST_PP = "USER_GROUP_MST_PP";
		private readonly string USER_GROUP_LINK_MST_PP = "USER_GROUP_LINK_MST_PP";
		private readonly string USER_ABLE_ITEM_MST_PP = "USER_ABLE_ITEM_MST_PP";
		
		#endregion

		#region log file name

		private readonly string LOG_FILE = "USER_AUTHORITY";

		#endregion

		public UserAuthorityWebService()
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

		// 웹 서비스 예제
		// HelloWorld() 예제 서비스는 Hello World라는 문자열을 반환합니다.
		// 빌드하려면 다음 줄의 주석 처리를 제거하고 저장한 후 해당 프로젝트를 빌드합니다.
		// 이 웹 서비스를 테스트하려면 <F5> 키를 누릅니다.

		//		[WebMethod]
		//		public string HelloWorld()
		//		{
		//			return "Hello World";
		//		}

		[WebMethod]
		public DataSet GetBaseDatas(string dbName, string type)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();

			try
			{
				LinkedList whereField = new LinkedList();
			
				whereField.Add(":TYPE", type);
				
				ds = sqlHandler.Query("SELECT RAWID,TYPE,ITEM_NAME,ITEM_VALUE,CREATE_BY,CREATE_DTTS,LAST_UPDATE_BY,LAST_UPDATE_DTTS FROM " + USER_ABLE_ITEM_MST_PP + " WHERE TYPE=:TYPE", whereField);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
				}
			}
			catch (Exception err)
			{
				EESUtil.DebugLog(LOG_FILE, System.Reflection.MethodInfo.GetCurrentMethod().Name, err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet GetBaseDataInfo(string dbName, string type, string rawID, string itemName)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();

			try
			{
				LinkedList whereField = new LinkedList();
				whereField.Add(":TYPE", type);

				string sWhere = " WHERE TYPE=:TYPE ";

				if (rawID.Length > 0)
				{
					whereField.Add(":RAWID", rawID);
					sWhere += " AND RAWID=:RAWID ";
				}
				if (itemName.Length > 0)
				{
					whereField.Add(":ITEMNAME", itemName);
					sWhere += " AND ITEMNAME=:ITEMNAME ";
				}

                ds = sqlHandler.Query("SELECT  RAWID,TYPE,ITEM_NAME,ITEM_VALUE,CREATE_BY,CREATE_DTTS,LAST_UPDATE_BY,LAST_UPDATE_DTTS  FROM " + USER_ABLE_ITEM_MST_PP + sWhere, whereField);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
				}

			}
			catch (Exception err)
			{
				EESUtil.DebugLog(LOG_FILE, System.Reflection.MethodInfo.GetCurrentMethod().Name, err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet SaveBaseData(string dbName, string userID, string rawID, string type, string itemName, string itemValue, string description)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			sqlHandler.BeginTrans();

			DataSet ds = new DataSet();

			try
			{
				if (rawID.Length > 0)
				{
					LinkedList fieldData = new LinkedList();

					fieldData.Add("ITEMNAME", itemName);
					fieldData.Add("ITEMVALUE", itemValue);
					fieldData.Add("DESCRIPTION", description);

					LinkedList whereField = new LinkedList();
					whereField.Add(":RAWID", rawID);
					sqlHandler.Update(USER_ABLE_ITEM_MST_PP, fieldData, " WHERE RAWID=:RAWID", whereField);

					if (sqlHandler.ErrorMessage.Length > 0)
					{
						DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
						sqlHandler.RollBack();
						sqlHandler.Close();
						return ds;
					}

					this.SaveHistory(userID, USER_ABLE_ITEM_MST_PP, "MODIFY", fieldData, "", sqlHandler);
				}
				else
				{
					//string sequence = GetSequence("USER_AUTHORITYBASEDATA", 1, sqlHandler)[0].ToString();
					////					string strTime=DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
					//string strTime = "@CMD_TO_CHAR(SYSDATE,'YYYY-MM-DD HH24:MI:SS')";

					LinkedList fieldData = new LinkedList();

					fieldData.Add("RAWID+SEQ_" + USER_ABLE_ITEM_MST_PP + ".NEXTVAL", "");
					fieldData.Add("TYPE", type);
					fieldData.Add("ITEMNAME", itemName);

					if (itemValue.Length > 0)
					{
						fieldData.Add("ITEMVALUE", itemValue);
					}

					fieldData.Add("CREATE_BY", this.GetUserRawID(dbName, userID));
					fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
					//					fieldData.Add("CREATETIME","@CMD_SYSDATE");
					fieldData.Add("DESCRIPTION", description);

					sqlHandler.Insert(USER_ABLE_ITEM_MST_PP, fieldData);

					if (sqlHandler.ErrorMessage.Length > 0)
					{
						DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
						sqlHandler.RollBack();
						sqlHandler.Close();
						return ds;
					}

					this.SaveHistory(userID, USER_ABLE_ITEM_MST_PP, "CREATE", fieldData, "", sqlHandler);
				}

				sqlHandler.Commit();

				DSUtil.SetResult(ds, 1, "", "");
			}
			catch (Exception err)
			{
				sqlHandler.RollBack();

				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet DeleteBaseData(string dbName, string userID, string rawID)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			sqlHandler.BeginTrans();

			DataSet ds = new DataSet();
			LinkedList whereFieldData = new LinkedList();

			try
			{
				whereFieldData.Add("RAWID", rawID);

				sqlHandler.Delete(USER_ABLE_ITEM_MST_PP, "WHERE RAWID=:RAWID", whereFieldData);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
					sqlHandler.RollBack();
					sqlHandler.Close();
					return ds;
				}

				this.SaveHistory(userID, USER_ABLE_ITEM_MST_PP, "DELETE", whereFieldData, "", sqlHandler);

				sqlHandler.Commit();

				DSUtil.SetResult(ds, 1, "", "");
			}
			catch (Exception err)
			{
				sqlHandler.RollBack();

				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet GetGroups(string dbName)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();

			try
			{
                ds = sqlHandler.Query("SELECT RAWID ,GROUP_ID,FUNCTIONS,CHILD_GROUP_RAWID,DESCRIPTION,CREATE_BY,CREATE_DTTS,LAST_UPDATE_DTTS,LAST_UPDATE_BY FROM " + USER_GROUP_MST_PP, new LinkedList());

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
				}
			}
			catch (Exception err)
			{
				EESUtil.DebugLog(LOG_FILE, System.Reflection.MethodInfo.GetCurrentMethod().Name, err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet GetGroupInfo(string dbName, string groupID)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();

			try
			{
				LinkedList whereFieldData = new LinkedList();

				whereFieldData.Add(":GROUP_ID", groupID);

                ds = sqlHandler.Query("SELECT RAWID ,GROUP_ID,FUNCTIONS,CHILD_GROUP_RAWID,DESCRIPTION,CREATE_BY,CREATE_DTTS,LAST_UPDATE_DTTS,LAST_UPDATE_BY FROM " + USER_GROUP_MST_PP + " WHERE GROUP_ID=:GROUP_ID", whereFieldData);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
				}
			}
			catch (Exception err)
			{
				EESUtil.DebugLog(LOG_FILE, System.Reflection.MethodInfo.GetCurrentMethod().Name, err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet SaveGroup(string dbName, string userID, string rawID, string groupID, string functions, string description)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			sqlHandler.BeginTrans();

			DataSet ds = new DataSet();

			try
			{
				if (rawID.Length > 0)
				{
					LinkedList fieldData = new LinkedList();

					fieldData.Add("GROUP_ID", groupID);
					fieldData.Add("FUNCTIONS", functions);
					fieldData.Add("DESCRIPTION", description);
					fieldData.Add("LAST_UPDATE_DTTS+SYSTIMESTAMP", "");
					fieldData.Add("LAST_UPDATE_BY", userID);

					LinkedList whereFieldData = new LinkedList();
					whereFieldData.Add(":RAWID", rawID);

					sqlHandler.Update(USER_GROUP_MST_PP, fieldData, "WHERE RAWID=:RAWID", whereFieldData);

					if (sqlHandler.ErrorMessage.Length > 0)
					{
						DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
						sqlHandler.RollBack();
						sqlHandler.Close();
						return ds;
					}

					this.SaveHistory(userID, USER_GROUP_MST_PP, "MODIFY", fieldData, "", sqlHandler);
				}
				else
				{
					//					string strTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
					//string strTime = "@CMD_TO_CHAR(SYSDATE,'YYYY-MM-DD HH24:MI:SS')";
					//string sequence = GetSequence("USER_GROUP", 1, sqlHandler)[0].ToString();

					LinkedList fieldData = new LinkedList();
					fieldData.Add("RAWID+SEQ_" + USER_GROUP_MST_PP + ".NEXTVAL", "");
					fieldData.Add("GROUP_ID", groupID);
					fieldData.Add("CREATE_BY", this.GetUserRawID(dbName, userID));
					//					fieldData.Add("CREATETIME",strTime);
					fieldData.Add("CREATE_DTTS+SYSTIMESTAMP", "");
					fieldData.Add("FUNCTIONS", functions);
					fieldData.Add("DESCRIPTION", description);

					sqlHandler.Insert(USER_GROUP_MST_PP, fieldData);

					if (sqlHandler.ErrorMessage.Length > 0)
					{
						DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
						sqlHandler.RollBack();
						sqlHandler.Close();
						return ds;
					}

					this.SaveHistory(userID, USER_GROUP_MST_PP, "CREATE", fieldData, "", sqlHandler);
				}

				sqlHandler.Commit();

				DSUtil.SetResult(ds, 1, "", "");
			}
			catch (Exception err)
			{
				sqlHandler.RollBack();

				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet DeleteGroup(string dbName, string userID, string rawID)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			sqlHandler.BeginTrans();

			DataSet ds = new DataSet();
			LinkedList whereFieldData = new LinkedList();

			try
			{
				whereFieldData.Add(":RAWID", rawID);

				sqlHandler.Delete(USER_GROUP_MST_PP, " WHERE RAWID=:RAWID", whereFieldData);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
					sqlHandler.RollBack();
					sqlHandler.Close();
					return ds;
				}

				this.SaveHistory(userID, USER_GROUP_MST_PP, "DELETE", whereFieldData, "", sqlHandler);

				sqlHandler.Commit();

				DSUtil.SetResult(ds, 1, "", "");
			}
			catch (Exception err)
			{
				sqlHandler.RollBack();

				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet GetUsers(string dbName)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();
			try
			{
				StringBuilder sb = new StringBuilder();

                sb.Append("	SELECT  ");
                sb.Append("	UM.RAWID,UM.LINE,UM.USER_ID,UM.USER_NAME,UM.PASSWORD,UM.AREA_CD,UM.EMAILADDRESS,UM.DESCRIPTION,UM.CREATE_BY,UM.CREATE_DTTS,UM.LAST_UPDATE_DTTS,UM.LAST_UPDATE_BY,UM.PASSWORD_CH_DTTS, ");
                sb.Append("	UL.RAWID USER_INFO_GROUP_LINK_INDEX,UL.LINE,UL.USER_GROUP_RAWID,UL.CONDITION,UL.CREATE_BY,UL.CREATE_DTTS,UL.LAST_UPDATE_DTTS,UL.LAST_UPDATE_BY, ");
                sb.Append("	UG.RAWID USER_GROUP_INDEX,UG.GROUP_ID,UG.FUNCTIONS,UG.CHILD_GROUP_RAWID,UG.DESCRIPTION,UG.CREATE_BY,UG.CREATE_DTTS,UG.LAST_UPDATE_DTTS,UG.LAST_UPDATE_BY ");
                sb.Append("	FROM ");
                sb.AppendFormat(" {0} UM ", USER_MST_PP);
				sb.Append("LEFT OUTER JOIN " + USER_GROUP_LINK_MST_PP + " UL ON UM.USER_ID=UL.USER_ID ");
				sb.Append("LEFT OUTER JOIN " + USER_GROUP_MST_PP + " UG ON GL.USER_GROUP_RAWID = UG.RAWID ");
				sb.Append("ORDER BY UM.USER_ID ");

				//sb.Append("SELECT * ");
				//sb.Append("FROM USER_INFO UI,USER_INFO_GROUP_LINK UIGL,USER_GROUP UG ");
				//sb.Append("WHERE UI.USER_INFO_INDEX = UIGL.USER_INFO_INDEX(+) ");
				//sb.Append("AND UIGL.USER_GROUP_INDEX=UG.USER_GROUP_INDEX(+) ");
				//sb.Append("ORDER BY UI.USER_INFO_INDEX ");

				ds = sqlHandler.Query(sb.ToString(), new LinkedList());

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
				}
			}
			catch (Exception err)
			{
				EESUtil.DebugLog(LOG_FILE, System.Reflection.MethodInfo.GetCurrentMethod().Name, err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet GetUserInfo(string dbName, string rawID, string userID)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();

			try
			{
				LinkedList whereFieldData = new LinkedList();

				string sWhere = "";

				if (rawID.Length > 0)
				{
					sWhere = "UM.RAWID = :RAWID ";
					whereFieldData.Add(":RAWID", rawID);
				}
				if (userID.Length > 0)
				{
					if (sWhere.Length > 0)
						sWhere += " AND ";
					sWhere = "UM.USER_ID = :USER_ID ";
					whereFieldData.Add(":USER_ID", userID);
				}

				StringBuilder sb = new StringBuilder();

                sb.Append("	SELECT  ");
                sb.Append("	UM.RAWID,UM.LINE,UM.USER_ID,UM.USER_NAME,UM.PASSWORD,UM.AREA_CD,UM.EMAILADDRESS,UM.DESCRIPTION,UM.CREATE_BY,UM.CREATE_DTTS,UM.LAST_UPDATE_DTTS,UM.LAST_UPDATE_BY,UM.PASSWORD_CH_DTTS, ");
                sb.Append("	UL.RAWID USER_INFO_GROUP_LINK_INDEX,UL.LINE,UL.USER_GROUP_RAWID,UL.CONDITION,UL.CREATE_BY,UL.CREATE_DTTS,UL.LAST_UPDATE_DTTS,UL.LAST_UPDATE_BY, ");
                sb.Append("	UG.RAWID USER_GROUP_INDEX,UG.GROUP_ID,UG.FUNCTIONS,UG.CHILD_GROUP_RAWID,UG.DESCRIPTION,UG.CREATE_BY,UG.CREATE_DTTS,UG.LAST_UPDATE_DTTS,UG.LAST_UPDATE_BY ");
                sb.Append("	FROM ");
                sb.AppendFormat(" {0} UM ", USER_MST_PP);
				sb.AppendFormat(" LEFT OUTER JOIN {0} UL ON UM.RAWID=UL.USER_RAWID ", USER_GROUP_LINK_MST_PP);
				sb.AppendFormat(" LEFT OUTER JOIN {0} UG ON UL.USER_GROUP_RAWID=UG.RAWID ", USER_GROUP_MST_PP);
				sb.AppendFormat("WHERE {0}", sWhere);

				ds = sqlHandler.Query(sb.ToString(), whereFieldData);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
				}

			}
			catch (Exception err)
			{
				EESUtil.DebugLog(LOG_FILE, System.Reflection.MethodInfo.GetCurrentMethod().Name, err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet SaveUser(string dbName, string SaveUserID, string rawID, string userID, string userName, string password, string line, string area, string description,
			string[] userGroupLinkRawID, string[] userGroupRawID, string[] condition)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			sqlHandler.BeginTrans();

			DataSet ds = new DataSet();

			try
			{
				if (rawID.Length > 0)
				{
					LinkedList fieldData = new LinkedList();

					fieldData.Add("USER_ID", userID);
					fieldData.Add("USERNAME", userName);
					fieldData.Add("PASSWORD", password);
					fieldData.Add("LINE", line);
					fieldData.Add("AREA_CD", area);
					fieldData.Add("DESCRIPTION", description);

					LinkedList whereFieldData = new LinkedList();
					whereFieldData.Add(":RAWID", rawID);

					sqlHandler.Update(USER_MST_PP, fieldData, "WHERE RAWID=:RAWID", whereFieldData);

					if (sqlHandler.ErrorMessage.Length > 0)
					{
						DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
						sqlHandler.RollBack();
						sqlHandler.Close();
						return ds;
					}

					string sWhere = "WHERE USER_ID=:USER_ID ";
					sqlHandler.Delete(USER_GROUP_LINK_MST_PP, sWhere, whereFieldData);

					if (sqlHandler.ErrorMessage.Length > 0)
					{
						DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
						sqlHandler.RollBack();
						sqlHandler.Close();
						return ds;
					}

					for (int i = 0; i < userGroupRawID.Length; i++)
					{
						fieldData = new LinkedList();

						if (userGroupLinkRawID[i].Length > 0) //수정
						{
							fieldData.Add("RAWID", userGroupLinkRawID[i]);
						}
						else //추가
						{
							fieldData.Add("RAWID+SEQ_" + USER_GROUP_LINK_MST_PP + ".NEXTVAL", "");

							//string user_Info_Group_SEQ = GetSequence("USER_INFO_GROUP_LINK", 1, sqlHandler)[0].ToString();
							//fieldData.Add("USER_INFO_GROUP_LINK_INDEX", user_Info_Group_SEQ);
						}

						fieldData.Add("USER_ID", userID);
						fieldData.Add("USER_GROUP_RAWID", userGroupRawID[i]);
						fieldData.Add("CONDITION", condition[i]);

						sqlHandler.Insert(USER_GROUP_LINK_MST_PP, fieldData);

						if (sqlHandler.ErrorMessage.Length > 0)
						{
							DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
							sqlHandler.RollBack();
							sqlHandler.Close();
							return ds;
						}
					}

					this.SaveHistory(userID, USER_MST_PP, "MODIFY", fieldData, "", sqlHandler);
				}
				else
				{
					//string user_Index_SEQ = GetSequence("USER_INFO", 1, sqlHandler)[0].ToString();
					LinkedList fieldData = new LinkedList();
					//fieldData.Add("USER_INFO_INDEX", user_Index_SEQ);

					fieldData.Add("RAWID+SEQ_" + USER_MST_PP + ".NEXTVAL", "");

					fieldData.Add("USER_ID", userID);
					fieldData.Add("USERNAME", userName);
					fieldData.Add("PASSWORD", password);
					fieldData.Add("LINE", line);
					fieldData.Add("AREA_CD", area);
					fieldData.Add("DESCRIPTION", description);

					sqlHandler.Insert(USER_MST_PP, fieldData);

					if (sqlHandler.ErrorMessage.Length > 0)
					{
						DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
						sqlHandler.RollBack();
						sqlHandler.Close();
						return ds;
					}

					for (int i = 0; i < userGroupRawID.Length; i++)
					{
						//string User_Info_Group_Link_SEQ = GetSequence("USER_INFO", 1, sqlHandler)[0].ToString();
						fieldData = new LinkedList();
						//fieldData.Add("USER_INFO_GROUP_LINK_INDEX", User_Info_Group_Link_SEQ);

						fieldData.Add("RAWID+SEQ_" + USER_GROUP_LINK_MST_PP + ".NEXTVAL", "");

						fieldData.Add("USER_ID", userID);
						fieldData.Add("USER_GROUP_RAWID", userGroupRawID[i]);
						fieldData.Add("CONDITION", condition[i]);

						sqlHandler.Insert(USER_GROUP_LINK_MST_PP, fieldData);

						if (sqlHandler.ErrorMessage.Length > 0)
						{
							DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
							sqlHandler.RollBack();
							sqlHandler.Close();
							return ds;
						}
					}

					this.SaveHistory(userID, USER_GROUP_MST_PP, "CREATE", fieldData, "", sqlHandler);
				}

				sqlHandler.Commit();

				DSUtil.SetResult(ds, 1, "", "");
			}
			catch (Exception err)
			{
				sqlHandler.RollBack();

				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet GetAreaName(string dbName, string line)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();

			StringBuilder sb = new StringBuilder();
			LinkedList field = new LinkedList();

			field.Add("LINE", line);

			sb.Append("SELECT EM.AREA_CD AREA, CM.NAME FROM EQP_MST_PP EM ");
			sb.Append("INNER JOIN CODE_MST_PP CM ON CM.CODE=EM.AREA_CD AND CM.CATEGORY='AREA' ");
			sb.Append(" WHERE EM.LINE=:LINE ");
			sb.Append(" GROUP BY EM.AREA_CD, CM.NAME");

			try
			{
				ds = sqlHandler.Query(sb.ToString(), field);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
				}
			}
			catch (Exception err)
			{
				EESUtil.DebugLog(LOG_FILE, System.Reflection.MethodInfo.GetCurrentMethod().Name, err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet GetLineName(string dbName)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();

			try
			{
				ds = sqlHandler.Query("SELECT LINE FROM EQP_MST_PP GROUP BY LINE ORDER BY LINE ", new LinkedList());

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
				}
			}
			catch (Exception err)
			{
				EESUtil.DebugLog(LOG_FILE, System.Reflection.MethodInfo.GetCurrentMethod().Name, err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet GetGroupName(string dbName)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();

			try
			{
				ds = sqlHandler.Query("SELECT GROUPID FROM " + USER_GROUP_MST_PP + " GROUP BY GROUPID", new LinkedList());

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
				}
			}
			catch (Exception err)
			{
				EESUtil.DebugLog(LOG_FILE, System.Reflection.MethodInfo.GetCurrentMethod().Name, err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		[WebMethod]
		public DataSet DeleteUser(string dbName, string rawID, string userID)
		{
			SQLHandler sqlHandler = new SQLHandler(dbName);
			sqlHandler.BeginTrans();

			DataSet ds = new DataSet();
			LinkedList whereFieldData = new LinkedList();

			try
			{
				whereFieldData.Add("RAWID", rawID);

				sqlHandler.Delete(USER_MST_PP, "WHERE RAWID=:RAWID", whereFieldData);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
					sqlHandler.RollBack();
					sqlHandler.Close();
					return ds;
				}

				whereFieldData = new LinkedList();
				whereFieldData.Add("USER_ID", userID);

				sqlHandler.Delete(USER_GROUP_LINK_MST_PP, "WHERE USER_ID=:USER_ID", whereFieldData);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
					sqlHandler.RollBack();
					sqlHandler.Close();
					return ds;
				}

				this.SaveHistory(userID, USER_MST_PP, "DELETE", whereFieldData, "", sqlHandler);

				sqlHandler.Commit();

				DSUtil.SetResult(ds, 1, "", "");
			}
			catch (Exception err)
			{
				sqlHandler.RollBack();

				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return ds;
		}

		private DataSet SaveHistory(string userID, string tableName, string action, LinkedList fields, string description, SQLHandler sqlHandler)
		{
			return new DataSet();

			// 아래의 코드는 현재 user_history table이 없기 때문에 임시로 막습니다.
			// by Martin (2007. 05. 07)
			
			/*
			DataSet ds = new DataSet();

			try
			{
				string strTime = "@CMD_TO_CHAR(SYSDATE,'YYYY-MM-DD HH24:MI:SS')";

				StringBuilder sb = new StringBuilder();
				for (int i = 0; i < fields.Count; i++)
				{
					string strField = fields.GetKey(i).ToString();
					string strValue = fields.GetValue(i).ToString();
					sb.AppendFormat(",{0}=\"{1}\"", strField, strValue);
				}

				string itemValue = sb.ToString();

				if (itemValue.Length > 0)
				{
					itemValue = itemValue.Substring(1);
				}

				string sequence = GetSequence("USER_HISTORY", 1, sqlHandler)[0].ToString();
				LinkedList fieldData = new LinkedList();
				fieldData.Add("USER_HISTORY_INDEX", sequence);
				fieldData.Add("ITEMNAME", tableName + "_" + action);
				fieldData.Add("ITEMVALUE", itemValue);
				fieldData.Add("CREATEUSER", userID);
				fieldData.Add("CREATETIME", strTime);
				//				MessageBase messagebase = new MessageBase("");
				//				string strDateTime = messagebase.GetDateTime();
				//				fieldData.Add("CREATETIME",strDateTime);
				fieldData.Add("DESCRIPTION", description);

				sqlHandler.Insert("USER_HISTORY", fieldData);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
					return ds;
				}

				DSUtil.SetResult(ds, 1, "", "");
			}
			catch (Exception err)
			{

				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}

			return ds;
			*/
		}

		#region ================ Util ==================

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userID"></param>
		/// <returns></returns>
		/// <remarks>
		/// Ceated by Martin 2007. 05. 07
		/// </remarks>
		private int GetUserRawID(string dbName, string userID)
		{
			int rawID = -1;

			SQLHandler sqlHandler = new SQLHandler(dbName);
			DataSet ds = new DataSet();
			LinkedList field = new LinkedList();

			try
			{
				field.Add("USER_ID", userID);

				ds = sqlHandler.Query("SELECT RAWID FROM " + USER_MST_PP + " WHERE USER_ID=:USER_ID", field);

				if (ds.Tables[0].Rows.Count > 0)
				{
					rawID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
				}
			}
			catch (Exception err)
			{
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			finally
			{
				sqlHandler.Close();
			}

			return rawID;
		}

		private DataSet GetChildGroupInfo(string childGroup_Index, SQLHandler sqlHandler)
		{
			DataSet ds = new DataSet();
			try
			{
				LinkedList whereFieldData = new LinkedList();
				whereFieldData.Add(":CHILDGROUP_INDEX", childGroup_Index);
                ds = sqlHandler.Query("SELECT RAWID ,GROUP_ID,FUNCTIONS,CHILD_GROUP_RAWID,DESCRIPTION,CREATE_BY,CREATE_DTTS,LAST_UPDATE_DTTS,LAST_UPDATE_BY FROM USER_GRUOP WHERE CHILDGROUP_INDEX=:CHILDGROUP_INDEX", whereFieldData);

				if (sqlHandler.ErrorMessage.Length > 0)
				{
					DSUtil.SetResult(ds, 0, "", sqlHandler.ErrorMessage);
				}
				else
				{
					DSUtil.SetResult(ds, 1, "", "");
					if (ds.Tables[0].Rows[0]["CHILDGROUP_INDEX"] != null)
					{
						string sChildGroup_Index = (string)ds.Tables[0].Rows[0]["CHILDGROUP_INDEX"];
						DataSet dsChild = GetChildGroupInfo(sChildGroup_Index, sqlHandler);
						if (DSUtil.GetResultSucceed(dsChild) == 1)
						{
							ds.Tables[0].Rows.Add(dsChild.Tables[0].Rows[0]);
						}
					}
				}
			}
			catch (Exception err)
			{
				EESUtil.DebugLog("APCProductInfoData", "GetProduct", err);
				DSUtil.SetResult(ds, 0, "", err.Message.ToString());
			}
			return ds;

		}

		private ArrayList GetSequence(string tableName, int count, SQLHandler sqlHandler)
		{
			DataSet ds = new DataSet();
			ArrayList arrData = new ArrayList();

			for (int i = 0; i < count; i++)
			{
                string table = sqlHandler.DBType.ToUpper() == "GAUSS" ? "SYS_DUMMY" : "DUAL";
                string sql = "SELECT " + tableName + "_SEQ.nextval  FROM " + table;
				ds = sqlHandler.Query(sql, new LinkedList());
				if (sqlHandler.ErrorMessage.Length > 0)
				{
					throw (new Exception(sqlHandler.ErrorMessage));
				}
				arrData.Add(ds.Tables[0].Rows[0][0].ToString());

			}
			return arrData;
		}
		#endregion

	}
}
