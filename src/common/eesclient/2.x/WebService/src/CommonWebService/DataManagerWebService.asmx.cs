using System;
using System.Data;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;

namespace BISTel.PeakPerformance.Web.CommonWebService
{
	/// <summary>
	/// DataManagerWebService의 요약 설명입니다.
	/// </summary>
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class DataManagerWebService : System.Web.Services.WebService
	{
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      [WebMethod]
        //public DataSet GetFunctions(string dbName)
        //{
        //	return new BISTel.Common.Business.Server.DataManager().GetFunctions(dbName);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
  //      [WebMethod]
		//public DataSet GetObjects(string dbName, string functionName)
		//{
		//	return new BISTel.Common.Business.Server.DataManager().GetObjects(dbName, functionName);
		//}

		[WebMethod]
		public DataSet GetCustomQuery(string query)
		{
			return new BISTel.Common.Business.Server.DataManager().GetCustomQuery(query);
		}

		[WebMethod]
		public DataSet GetCategory()
		{
			return new BISTel.Common.Business.Server.DataManager().GetCategory();
		}
	}
}
