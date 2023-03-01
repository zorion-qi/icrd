using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

using BISTel.PeakPerformance.Client.SQLHandler;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;
using BISTel.Common.Data.Server;

/// <summary>
/// Name     : Analysis
/// Contents : 공통부분을 처리하는 Biz Logic 클래스 입니다.
/// Author   : R&D Client Client / Gary Jang, Charlie Lee
/// Create   : 2006.12.01
/// Modify   : 
/// </summary>
namespace BISTel.Common.Business.Server
{
    public class Common : DataBase
    {
        #region :Field

        private Data.Server.Common _common;

        #endregion

        public Common()
        {
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loading Type : {0}", "BISTel.Common.Data.Server.Common"));
            var _common = (Data.Server.Common)BizFactory.GetInstance("BISTel.Common.Data.Server.Common", true);
            LogHandler.LogWriteCommonWS(LogHandler.LogType.Trace, "LOADING", string.Format("BizFactory - Loaded Type : {0}", _common.GetType().FullName));
        }

        #region :Code

        /// <summary>
        /// category 에 해당하는 Code 와 Name 목록을 pp_code_value 테이블로 부터 가져옵니다.
        /// </summary>
        /// <param name="category">Code Category</param>
        public DataSet GetCodeList(string category)
        {
            return this._common.GetCodeList(category);
        }

        /// <summary>
        /// pp_code_value 테이블에 있는 모든 Category, code 목록을 가져옵니다.
        /// </summary>
        public DataSet GetCodeList()
        {
            return this._common.GetCodeList();
        }

        #endregion

        #region :DC Schedule

        /// <summary>
        /// pp_dc_schedule_info 테이블에 DC Schedule 를 등록합니다.
        /// </summary>
        public int AddDcSchedule(string dcpName, string eqpModelVersionIndex, string eqpIndex, string startTime, string endTime)
        {
            try
            {
                base.BeginTrans();

                this._common.ParentSQLHandler = this;
                this._common.AddDcSchedule(dcpName, eqpModelVersionIndex, eqpIndex, startTime, endTime);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }

            return 1;
        }

        /// <summary>
        /// pp_dc_schedule_info 테이블에 DC Schedule 을 업데이트 합니다.
        /// </summary>
        public int ModifyDcSchedule(string dcpName, string eqpModelVersionIndex, string eqpIndex, string startTime, string endTime)
        {
            try
            {
                base.BeginTrans();

                this._common.ParentSQLHandler = this;
                this._common.ModifyDcSchedule(dcpName, eqpModelVersionIndex, eqpIndex, startTime, endTime);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }


            return 1;
        }

        /// <summary>
        /// eqp_model_version_index 과 eqp_Index 로 pp_dc_schedule_info 테이블에 저장된 스케쥴을 가져옵니다.
        /// </summary>
        /// <param name="eqpModelVersionIndex">Model 버전 Index</param>
        /// <param name="eqpIndex">EQP Index</param>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetDcSchedule(string eqpModelVersionIndex, string eqpIndex)
        //{
        //    return this._common.GetDcSchedule(eqpModelVersionIndex, eqpIndex);
        //}

        /// <summary>
        /// dcp_index 로 pp_dc_schedule_info 테이블에 저장된 스케쥴을 가져옵니다.
        /// </summary>
        /// <param name="dcpIndex">DC Schedule Index</param>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetDcSchedule(string dcpIndex)
        //{
        //    return this._common.GetDcSchedule(dcpIndex);
        //}


        public int ModifyDcScheduleRequestTime(string dcpIndex, string requestTime)
        {
            try
            {
                base.BeginTrans();

                this._common.ParentSQLHandler = this;
                this._common.ModifyDcScheduleRequestTime(dcpIndex, requestTime);

                base.Commit();
            }
            catch (Exception ex)
            {
                base.RollBack(ex);
            }


            return 1;
        }

        #endregion

        #region :EQP Info Popup

        /// <summary>
        /// eqpModelVersionIndex 에 해당하는 장비 목록을 가져옵니다.
        /// </summary>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetEqpInfoTreeListByEqpModelVersionIndex(string eqpModelVersionIndex)
        //{
        //    return this._common.GetEqpInfoTreeListByEqpModelVersionIndex(eqpModelVersionIndex);
        //}

        /// <summary>
        /// 전체 장비 목록을 가져옵니다.
        /// </summary>
        /**
         * [eCommonC] SQL Migration to ANSISQL
         * Edward 2021.03.31
         * Don't exist Table Or Columns
         */
        //public DataSet GetEqpInfoTreeList()
        //{
        //    return this._common.GetEqpInfoTreeList();
        //}

        #endregion

        public DataSet GetPageLinkData(string rawid)
        {
            return this._common.GetPageLinkData(rawid);
        }
    }
}
