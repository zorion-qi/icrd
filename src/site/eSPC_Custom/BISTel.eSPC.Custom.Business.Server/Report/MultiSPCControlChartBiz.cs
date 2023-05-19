using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.Data.Server.Report;
using BISTel.eSPC.Custom.Data.Server.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Business.Server.Report
{
    public class MultiSPCControlChartBiz : DataBase
    {
        private MultiSPCControlChartData _dacData;
        private CommonData _commonData;

        public MultiSPCControlChartBiz() : base("ESPC_CUSTOM")
        {
            //this._dacData = new BISTel.eSPC.Data.Server.Report.SPCControlChartData();
            //this._commonData = new BISTel.eSPC.Data.Server.Common.CommonData();
            this._dacData = (MultiSPCControlChartData)BISTel.eSPC.Custom.Data.Server.DataServerFactory.GetInstance().GetDataServer("MultiSPCControlChartData");
            this._commonData = (CommonData)BISTel.eSPC.Custom.Data.Server.DataServerFactory.GetInstance().GetDataServer("CommonData");
        }

        public DataSet GetMultiSPCControlChartData(byte[] baData)
        {
            DataSet dsReturn = new DataSet();
            DataSet _dsSelect = new DataSet();
            DataTable dtResult = new DataTable();
            try
            {
                #region DATA COMPRESS PROCESS ENDED OR NOT
                bool isPassedComp = true;
                LinkedList llstData = new LinkedList();
                string strSQL = "";

                llstData.Add("vPROPERTY", "SPC_DATA_COMP_TIME");
                strSQL = " SELECT PROPERTY_VALUE FROM CONFIG_PROPERTY_MST_PP WHERE PROPERTY_NAME = :vPROPERTY ";
                DataSet dsTemp = base.Query(strSQL, llstData);

                if (dsTemp != null && dsTemp.Tables != null && dsTemp.Tables[0].Rows.Count > 0)
                {
                    try
                    {
                        int idxTemp = Convert.ToInt32(dsTemp.Tables[0].Rows[0][0].ToString());
                        //strSQL = "SELECT TRUNC((SYSDATE - TRUNC(SYSDATE, 'DD')) * 24) FROM DUAL";
                        DateTime dtNow = DateTime.Now;
                        int idxCurrent = dtNow.Hour;

                        //dsTemp = base.Query(strSQL);
                        //if (dsTemp != null && dsTemp.Tables != null && dsTemp.Tables[0].Rows.Count > 0)
                        //{
                        try
                        {
                            //int idxCurrent = Convert.ToInt32(dsTemp.Tables[0].Rows[0][0].ToString());

                            if (idxCurrent >= idxTemp)
                            {
                                isPassedComp = true;
                            }
                            else
                            {
                                isPassedComp = false;
                            }
                        }
                        catch
                        {
                            isPassedComp = true;
                        }
                        //}
                    }
                    catch
                    {
                        isPassedComp = true;
                    }
                }
                else
                {
                    isPassedComp = true;
                }

                #endregion

                #region GET DATA_TRX_SPC
                if (isPassedComp)
                {
                    _dsSelect = this._dacData.GetSPCControlChartData2(baData);
                }
                else
                {
                    string sEndDateTRX = string.Empty;
                    string sStartDateTRX = string.Empty;
                    LinkedList llstConditionTRX = new LinkedList();
                    llstConditionTRX.SetSerialData(baData);

                    if (llstConditionTRX[Definition.DynamicCondition_Condition_key.START_DTTS] != null)
                    {
                        sStartDateTRX = llstConditionTRX[Definition.DynamicCondition_Condition_key.START_DTTS].ToString();
                    }
                    if (llstConditionTRX[Definition.DynamicCondition_Condition_key.END_DTTS] != null)
                    {
                        sEndDateTRX = llstConditionTRX[Definition.DynamicCondition_Condition_key.END_DTTS].ToString();
                    }

                    if (int.Parse(DateTime.Parse(sEndDateTRX).ToString(Definition.DATETIME_FORMAT_YMD)) >= int.Parse(DateTime.Today.AddDays(-1).ToString(Definition.DATETIME_FORMAT_YMD)))
                    {
                        llstConditionTRX.Remove(Definition.DynamicCondition_Condition_key.START_DTTS);
                        llstConditionTRX.Remove(Definition.DynamicCondition_Condition_key.END_DTTS);

                        if (int.Parse(DateTime.Parse(sStartDateTRX).ToString(Definition.DATETIME_FORMAT_YMD)) >= int.Parse(DateTime.Today.AddDays(-1).ToString(Definition.DATETIME_FORMAT_YMD)))
                        {
                        }
                        else
                        {
                            llstConditionTRX.Add(Definition.DynamicCondition_Condition_key.START_DTTS, sStartDateTRX);
                            llstConditionTRX.Add(Definition.DynamicCondition_Condition_key.END_DTTS, DateTime.Today.AddDays(-1).ToString(Definition.DATETIME) + " 00:00:00");
                            _dsSelect = this._dacData.GetSPCControlChartData2(llstConditionTRX.GetSerialData());
                        }
                    }
                    else
                    {
                        _dsSelect = this._dacData.GetSPCControlChartData2(baData);
                    }
                }
                #endregion

                if (!DataUtil.IsNullOrEmptyDataSet(_dsSelect))
                {
                    dtResult = _dsSelect.Tables[0].Copy();
                    dtResult.TableName = Definition.TableName.USERNAME_DATA.ToString();
                    dsReturn.Tables.Add(dtResult);
                }

                /* 오늘일짜 Date*/
                string sEndDate = string.Empty;
                string sStartDate = string.Empty;
                LinkedList llstCondition = new LinkedList();
                LinkedList llstConditionTempTRX = new LinkedList();
                llstCondition.SetSerialData(baData);
                llstConditionTempTRX.SetSerialData(baData);
                if (llstCondition[Definition.DynamicCondition_Condition_key.START_DTTS] != null)
                {
                    sStartDate = llstCondition[Definition.DynamicCondition_Condition_key.START_DTTS].ToString();
                }
                if (llstCondition[Definition.DynamicCondition_Condition_key.END_DTTS] != null)
                {
                    sEndDate = llstCondition[Definition.DynamicCondition_Condition_key.END_DTTS].ToString();
                }

                #region GET DATA_TEMP_TRX_SPC
                if (isPassedComp)
                {
                    if (int.Parse(DateTime.Parse(sEndDate).ToString(Definition.DATETIME_FORMAT_YMD)) >= int.Parse(DateTime.Today.ToString(Definition.DATETIME_FORMAT_YMD)))
                    {
                        llstCondition.Remove(Definition.DynamicCondition_Condition_key.START_DTTS);
                        llstCondition.Remove(Definition.DynamicCondition_Condition_key.END_DTTS);
                        if (int.Parse(DateTime.Parse(sStartDate).ToString(Definition.DATETIME_FORMAT_YMD)) >= int.Parse(DateTime.Today.ToString(Definition.DATETIME_FORMAT_YMD)))
                            llstCondition.Add(Definition.DynamicCondition_Condition_key.START_DTTS, sStartDate);
                        else
                            llstCondition.Add(Definition.DynamicCondition_Condition_key.START_DTTS, DateTime.Today.ToString(Definition.DATETIME) + " 00:00:00");
                        llstCondition.Add(Definition.DynamicCondition_Condition_key.END_DTTS, sEndDate);
                        _dsSelect = _dacData.GetSPCControlChartToDayData(llstCondition.GetSerialData());
                        if (!DataUtil.IsNullOrEmptyDataSet(_dsSelect))
                        {
                            dtResult = _dsSelect.Tables[0].Copy();
                            dtResult.TableName = Definition.TableName.USERNAME_TEMPDATA.ToString();
                            dsReturn.Tables.Add(dtResult);
                        }
                    }
                }
                else
                {
                    if (int.Parse(DateTime.Parse(sEndDate).ToString(Definition.DATETIME_FORMAT_YMD)) >= int.Parse(DateTime.Today.AddDays(-1).ToString(Definition.DATETIME_FORMAT_YMD)))
                    {
                        llstConditionTempTRX.Remove(Definition.DynamicCondition_Condition_key.START_DTTS);
                        llstConditionTempTRX.Remove(Definition.DynamicCondition_Condition_key.END_DTTS);
                        if (int.Parse(DateTime.Parse(sStartDate).ToString(Definition.DATETIME_FORMAT_YMD)) >= int.Parse(DateTime.Today.AddDays(-1).ToString(Definition.DATETIME_FORMAT_YMD)))
                        {
                            llstConditionTempTRX.Add(Definition.DynamicCondition_Condition_key.START_DTTS, sStartDate);
                        }
                        else
                        {
                            llstConditionTempTRX.Add(Definition.DynamicCondition_Condition_key.START_DTTS, DateTime.Today.AddDays(-1).ToString(Definition.DATETIME) + " 00:00:00");
                        }
                        llstConditionTempTRX.Add(Definition.DynamicCondition_Condition_key.END_DTTS, sEndDate);
                        _dsSelect = _dacData.GetSPCControlChartToDayData(llstConditionTempTRX.GetSerialData());
                        if (!DataUtil.IsNullOrEmptyDataSet(_dsSelect))
                        {
                            dtResult = _dsSelect.Tables[0].Copy();
                            dtResult.TableName = Definition.TableName.USERNAME_TEMPDATA.ToString();
                            dsReturn.Tables.Add(dtResult);
                        }
                    }
                }
                #endregion


                #region GET DATA_SUM_TEMP_TRX_SPC
                if (int.Parse(DateTime.Parse(sEndDate).ToString(Definition.DATETIME_FORMAT_YMD)) >= int.Parse(DateTime.Today.AddDays(-1).ToString(Definition.DATETIME_FORMAT_YMD)))
                {
                    llstCondition.Remove(Definition.DynamicCondition_Condition_key.START_DTTS);
                    llstCondition.Remove(Definition.DynamicCondition_Condition_key.END_DTTS);
                    if (int.Parse(DateTime.Parse(sStartDate).ToString(Definition.DATETIME_FORMAT_YMD)) >= int.Parse(DateTime.Today.AddDays(-1).ToString(Definition.DATETIME_FORMAT_YMD)))
                    {
                        llstCondition.Add(Definition.DynamicCondition_Condition_key.START_DTTS, sStartDate);
                    }
                    else
                    {
                        llstCondition.Add(Definition.DynamicCondition_Condition_key.START_DTTS, DateTime.Today.AddDays(-1).ToString(Definition.DATETIME) + " 00:00:00");
                    }
                    llstCondition.Add(Definition.DynamicCondition_Condition_key.END_DTTS, sEndDate);

                    _dsSelect = _dacData.GetSPCChartViewSumTempData(llstCondition.GetSerialData());
                    if (!DataUtil.IsNullOrEmptyDataSet(_dsSelect))
                    {
                        dtResult = _dsSelect.Tables[0].Copy();
                        dtResult.TableName = Definition.TableName.USERNAME_SUMTEMPDATA.ToString();
                        dsReturn.Tables.Add(dtResult);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            finally
            {
                if (_dsSelect != null) _dsSelect.Dispose();
                if (dtResult != null) dtResult.Dispose();
            }

            return dsReturn;
        }

        public bool IsPassedCompress(byte[] baData)
        {
            bool isPassedComp = true;

            LinkedList llstData = new LinkedList();
            string strSQL = "";

            llstData.Add("vPROPERTY", "SPC_DATA_COMP_TIME");
            strSQL = " SELECT PROPERTY_VALUE FROM CONFIG_PROPERTY_MST_PP WHERE PROPERTY_NAME = :vPROPERTY ";
            DataSet dsTemp = base.Query(strSQL, llstData);

            if (dsTemp != null && dsTemp.Tables != null && dsTemp.Tables[0].Rows.Count > 0)
            {
                try
                {
                    int idxTemp = Convert.ToInt32(dsTemp.Tables[0].Rows[0][0].ToString());
                    //strSQL = "SELECT TRUNC((SYSDATE - TRUNC(SYSDATE, 'DD')) * 24) FROM DUAL";
                    DateTime dtNow = DateTime.Now;
                    int idxCurrent = dtNow.Hour;

                    //dsTemp = base.Query(strSQL);
                    //if (dsTemp != null && dsTemp.Tables != null && dsTemp.Tables[0].Rows.Count > 0)
                    //{
                    try
                    {
                        //int idxCurrent = Convert.ToInt32(dsTemp.Tables[0].Rows[0][0].ToString());

                        if (idxCurrent >= idxTemp)
                        {
                            isPassedComp = true;
                        }
                        else
                        {
                            isPassedComp = false;
                        }
                    }
                    catch
                    {
                        isPassedComp = true;
                    }
                    //}
                }
                catch
                {
                    isPassedComp = true;
                }
            }
            else
            {
                isPassedComp = true;
            }

            return isPassedComp;
        }

        public DataSet GetLastTRXDataDTTs(string modelConfigRawid)
        {
            DataSet dsResult = new DataSet();
            try
            {
                dsResult = _commonData.GetLastTRXDataDTTs(modelConfigRawid);
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
            return dsResult;
        }
    }
}
