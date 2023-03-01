using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.Data;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using System.IO;

using BISTel.PeakPerformance.Client.SQLHandler;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.Common.Common;
using Microsoft.Win32;
using System.Diagnostics;
using BISTel.PeakPerformance.Client.LicenseManager;

/// <summary>
/// Name     : Analysis
/// Contents : 공통부분을 처리하는 Data Access 클래스 입니다.
/// Author   : R&D Client Client / Gary Jang, Charlie Lee
/// Create   : 2006.12.01
/// Modify   : 
/// </summary>
namespace BISTel.Common.Data.Server.GAUSS
{
    public class CommonGAUSS : Common
    {
        #region :DB Sequence

        public override string GetSequence(string sequenceName)
        {
            string sQuery = string.Format("select {0}.nextval from SYS_DUMMY", sequenceName);
            DataSet ds = Query(sQuery);
            return (ds.Tables.Count>0 && ds.Tables[0].Rows.Count > 0) ? ds.Tables[0].Rows[0][0].ToString() : "";
        }

        #endregion

        #region LengthB : COMMON-2011

        public override int GetLengthB(string value)
        {
            int byteLength = Encoding.Default.GetByteCount(value);

            try
            {
                DataSet ds = base.Query(
                    string.Format(@"SELECT LENGTHB('{0}') AS BYTE_LENGTH FROM SYS_DUMMY", 
                    value));

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    string trimmedValue = ds.Tables[0].Rows[0]["BYTE_LENGTH"].ToString().Trim();
                    if (!string.IsNullOrEmpty(trimmedValue))
                    {
                        byteLength = Convert.ToInt32(trimmedValue);
                    }
                }

            }
            catch { }

            return byteLength;
        }

        #endregion


    }
}
