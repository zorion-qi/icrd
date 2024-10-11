using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISTel.eSPC.Custom.Data.Server.Common
{
    public class CommonUtil
    {
        public static string MakeVariablesNumberList(ArrayList alValues)
        {
            string text = "";
            try
            {
                if (alValues.Count > 0)
                {
                    for (int i = 0; i < alValues.Count; i++)
                    {
                        text = ((i != 0) ? (text + "," + alValues[i].ToString()) : (alValues[0].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite("ESPC", ex);
            }

            return text;
        }

        public static string MakeVariablesNumberList_Null(ArrayList alValues)
        {
            string text = "";
            try
            {
                if (alValues.Count > 0)
                {
                    for (int i = 0; i < alValues.Count; i++)
                    {
                        text = ((i != 0) ? ((!(alValues[i].ToString().Trim() != "")) ? "-1" : (text + "," + alValues[i].ToString())) : ((!(alValues[i].ToString().Trim() != "")) ? "-1" : (alValues[0].ToString())));
                    }
                }
            }
            catch (Exception ex)
            {
                LogHandler.ExceptionLogWrite("ESPC", ex);
            }

            return text;
        }
    }
}
