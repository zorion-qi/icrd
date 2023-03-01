using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;

using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.SQLHandler;

namespace BISTel.Common.Common
{
    [Serializable]
    public class IDManager
    {
        private static readonly IDManager idmanager;
        private readonly IDictionary<string, IDMaker> idMakers = new Dictionary<string, IDMaker>();
        
        private static int _ref_bufsize;
        public static int REF_BUFSIZE
        {
            get
            {
                return _ref_bufsize;
            }
            set
            {
                _ref_bufsize = value;
            }
        }

        private class IDMaker
        {
            //  ID 버퍼의 크기를 지정한다.
            private readonly int ID_BUF_SIZE;

            private readonly string key;
            private readonly long[] ids;
            private int idx;

            private const string dbName = "DEFAULT";
            private const string idTable = "ID_MST_PP";

            public IDMaker(string key)
            {
                this.key = key;
                ID_BUF_SIZE = REF_BUFSIZE;
                ids = new long[ID_BUF_SIZE];
                idx = ID_BUF_SIZE;
            }

            /// <summary>
            /// 다음 ID를 long으로 리턴한다.
            /// </summary>
            /// <returns>next ID</returns>
            public long GetID()
            {
                lock (ids)
                {
                    if (idx == ID_BUF_SIZE)
                        FillIDs();

                    return ids[idx++];
                }
            }

            /// <summary>
            /// 다음 ID를 String으로 리턴한다.
            /// </summary>
            /// <returns>next ID</returns>
            public string GetStringID()
            {
                return GetID().ToString();
            }

            /// <summary>
            /// 데이터베이스에 ID를 갱신하고 버퍼에 ID를 채운다.
            /// </summary>
            private void FillIDs()
            {
                long val = UpdateID(ID_BUF_SIZE);

                for (int i = 0; i < ID_BUF_SIZE; i++) //  ID_BUF_SIZE 만큼의 키를 구한다.
                    ids[i] = val++;

                idx = 0;
            }

            public long UpdateID(int size)
            {
                SQLHandler sqlHandler = new SQLHandler(dbName);

                try
                {
                    sqlHandler.BeginTrans();

                    if (ExecuteUpdate(sqlHandler) == 0)
                    {
                        try
                        {
                            LinkedList fieldData = new LinkedList();
                            fieldData.Add("ID_KEY", key);
                            fieldData.Add("ID_VALUE", ID_BUF_SIZE + 1); // ID는 1부터 시작이다.
                            sqlHandler.Insert(idTable, fieldData);
                        }
                        catch
                        {
                            ExecuteUpdate(sqlHandler);
                        }
                    }

                    string query = SQLHandler.TranslateQuery(sqlHandler, "SELECT ID_VALUE FROM ID_MST_PP WHERE ID_KEY = :ID_KEY");
                    DataSet ds = sqlHandler.Query(query, new LinkedList("ID_KEY", key));

                    long val = Convert.ToInt64(ds.Tables[0].Rows[0][0]) - size;

                    sqlHandler.Commit();
                    return val;
                }
                catch (Exception err)
                {
                    LogHandler.LogWriteDB(LogHandler.LogType.Error, GetType().Name, err.StackTrace);
                    sqlHandler.RollBack();

                    string msg = err.ToString();
                    if (err.InnerException != null)
                        msg = string.Format("{0}{1}{2}", err.InnerException, Environment.NewLine, msg);

                    throw new Exception(string.Format("IDManager.UpdateID() Error. {0}{1}", Environment.NewLine, msg));
                }
                finally
                {
                    sqlHandler.Close();
                }
            }

            private int ExecuteUpdate(SQLHandler sqlHandler)
            {
                string query = SQLHandler.TranslateQuery(sqlHandler, "UPDATE ID_MST_PP SET ID_VALUE = ID_VALUE + :ID_BUF_SIZE WHERE ID_KEY = :ID_KEY");
                LinkedList whereField = new LinkedList();
                whereField.Add("ID_BUF_SIZE", ID_BUF_SIZE);
                whereField.Add("ID_KEY", key);

                DataSet ds = sqlHandler.Query(query, whereField);
                return Convert.ToInt32(ds.Tables[DSUtil.RESULT_TABLENAME].Rows[0][DSUtil.RESULT_MSG]);
            }

            public long getLastID()
            {
                SQLHandler sqlHandler = new SQLHandler(dbName);
                try
                {
                    string query = SQLHandler.TranslateQuery(sqlHandler, "SELECT ID_VALUE FROM ID_MST_PP WHERE ID_KEY = :ID_KEY");
                    DataSet ds = sqlHandler.Query(query, new LinkedList("ID_KEY", key));

                    return ds.Tables[0].Rows.Count > 0 ? Convert.ToInt64(ds.Tables[0].Rows[0]["ID_VALUE"]) : 0;
                }
                catch (Exception e)
                {
                    LogHandler.LogWriteDB(LogHandler.LogType.Error, GetType().Name, e.StackTrace);
                    return 0;
                }
                finally
                {
                    sqlHandler.Close();
                }
            }
        }

        static IDManager()
        {
            REF_BUFSIZE = 20;
            idmanager = new IDManager();
        }

        #region Private Method...

        /// <summary>
        /// 특정 key에 해당하는 IDMaker를 구한다.
        /// </summary>
        /// <param name="key">ID 구분 키</param>
        /// <returns>IDMaker 객체</returns>
        private IDMaker GetIDMaker(string key)
        {
            if (idMakers.ContainsKey(key))
                return idMakers[key];

            lock (idMakers)
            {
                if (!idMakers.ContainsKey(key))
                    idMakers.Add(key, new IDMaker(key));

                return idMakers[key];
            }
        }

        #endregion

        #region Static Method...

        /// <summary>
        /// key에 해당하는 다음 ID를 구한다.
        /// </summary>
        /// <param name="key">ID 구분 키</param>
        /// <returns>다음 ID</returns>
        public static string GetStringID(string key)
        {
            return idmanager.GetIDMaker(key).GetStringID();
        }

        /// <summary>
        /// key에 해당하는 다음 ID n 개를 구한다.
        /// </summary>
        /// <param name="key">ID 구분 키</param>
        /// <param name="size">구할 ID 개수</param>
        /// <returns>ID로 구성된 String array</returns>
        public static string[] GetStringID(string key, int size)
        {
            string[] ids = new string[size];
            IDMaker maker = idmanager.GetIDMaker(key);
            for (int i = 0; i < size; i++)
                ids[i] = maker.GetStringID();

            return ids;
        }

        /// <summary>
        /// key에 해당하는 다음 ID를 구한다.
        /// </summary>
        /// <param name="key">ID 구분 키</param>
        /// <returns>다음 ID</returns>
        public static int GetInt32ID(string key)
        {
            return (int)idmanager.GetIDMaker(key).GetID();
        }

        /// <summary>
        /// key에 해당하는 다음 ID를 구한다.
        /// </summary>
        /// <param name="key">ID 구분 키</param>
        /// <returns>다음 ID</returns>
        public static long GetInt64ID(string key)
        {
            return idmanager.GetIDMaker(key).GetID();
        }

        /// <summary>
        /// key에 해당하는 최근의 ID를 구한다.
        /// </summary>
        /// <param name="key">ID 구분 키</param>
        /// <returns>최근의 ID</returns>
        public static long GetLastID(string key)
        {
            return idmanager.GetIDMaker(key).getLastID();
        }

        /// <summary>
        /// key에 해당하는 최근의 ID를 구한다.
        /// </summary>
        /// <param name="key">ID 구분 키</param>
        /// <returns>최근의 ID</returns>
        public static long ClearID(string key)
        {
            return idmanager.GetIDMaker(key).UpdateID(1);
        }

        #endregion
    }
}
