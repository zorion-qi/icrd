using System;
using System.Data;
using System.Collections.Generic;
using System.Text;

namespace BISTel.Common.Data.Server
{
	public class DataManager : BISTel.Common.Common.DataBase
	{
		public DataManager()
		{
			// something to do
		}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist GRID_MST_PP
         */
        //      public DataSet GetFunctions(string dbName)
        //{
        //	string query = "SELECT FUNCTION_NAME FROM GRID_MST_PP ";
        //	query += " WHERE DATABASE_NAME = :pDataBaseName ";
        //	query += " GROUP BY FUNCTION_NAME ";
        //	query += " ORDER BY FUNCTION_NAME ";

        //	BISTel.PeakPerformance.Client.CommonLibrary.LinkedList linkParam = new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList();

        //	linkParam.Add("pDataBaseName", dbName);

        //	return base.Query(query, linkParam);
        //}

        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.30
         * Don't exist GRID_MST_PP
         */
  //      public DataSet GetObjects(string dbName, string functionName)
		//{
		//	string query = "SELECT OBJECT_NAME FROM GRID_MST_PP ";
		//	query += " WHERE DATABASE_NAME = :pDataBaseName ";
		//	query += " AND FUNCTION_NAME = :pFunctionName ";
		//	query += " GROUP BY OBJECT_NAME ";
		//	query += " ORDER BY OBJECT_NAME ";

		//	BISTel.PeakPerformance.Client.CommonLibrary.LinkedList linkParam = new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList();

		//	linkParam.Add("pDataBaseName", dbName);
		//	linkParam.Add("pFunctionName", functionName);

		//	return base.Query(query, linkParam);
		//}

		public DataSet GetCategory()
		{
			string query =
                @"  SELECT CATEGORY
                      FROM CODE_MST_PP
                    GROUP BY CATEGORY
                    ORDER BY CATEGORY ";

			return base.Query(query);
		}
	}
}
