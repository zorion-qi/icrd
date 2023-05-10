using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Business.Server.Common
{
    public class InterfaceData : DataBase
    {
        public InterfaceData()
            : base("ESPC_CUSTOM")
        {
        }

        public DataSet QueryTargetConfig(byte[] param)
        {
            string sql_query_target_config =
            @"  SELECT TM.TARGET_NAME
                     , TC.ITEM_TYPE
                     , TC.ITEM_NAME
                  FROM TARGET_MST_PP TM
                       JOIN TARGET_CONFIG_MST_PP TC
                         ON TM.RAWID = TC.TARGET_RAWID
                 WHERE TM.TARGET_NAME = :vTARGET_NAME ";


            DataSet dsReturn = new DataSet();

            try
            {
                LinkedList llstParam = new LinkedList();
                llstParam.SetSerialData(param);

                LinkedList llstCondition = new LinkedList();
                llstCondition.Add("vTARGET_NAME", llstParam[Definition.CONDITION_KEY_TARGET_NAME].ToString());

                dsReturn = base.Query(sql_query_target_config, llstCondition);

                if (base.ErrorMessage.Length > 0)
                {
                    DSUtil.SetResult(dsReturn, 0, "", base.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                DSUtil.SetResult(dsReturn, 0, "", ex.Message);
            }

            return dsReturn;
        }
    }
}
