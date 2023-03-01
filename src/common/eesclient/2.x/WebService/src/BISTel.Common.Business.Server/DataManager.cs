using System;
using System.Data;
using System.Collections.Generic;
using System.Text;

namespace BISTel.Common.Business.Server
{
	public class DataManager
	{
		private BISTel.Common.Data.Server.DataManager _dataManager;

		public DataManager()
		{
			// something to do
			this._dataManager = new BISTel.Common.Data.Server.DataManager();
		}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //      public DataSet GetFunctions(string dbName)
        //{
        //	return this._dataManager.GetFunctions(dbName);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
  //      public DataSet GetObjects(string dbName, string functionName)
		//{
		//	return this._dataManager.GetObjects(dbName, functionName);
		//}

		public DataSet GetCustomQuery(string query)
		{
			return this._dataManager.Query(query);
		}

		public DataSet GetCategory()
		{
			return this._dataManager.GetCategory();
		}
	}
}
