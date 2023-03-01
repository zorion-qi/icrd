using BISTel.Common.Data.Server;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System;
using System.Collections;
using System.Diagnostics;
using System.Web.Hosting;
using System.Web.Services;

namespace BISTel.PeakPerformance.Web.CommonWebService
{
    /// <summary>
    /// Summary description for JFormulaHandlerWebService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    public class JFormulaHandlerWebService : System.Web.Services.WebService
    {
        [WebMethod]
        public string ValidateCondition(string p_condition, string p_symbolList)
        {
            if (string.IsNullOrEmpty(p_condition)) return "";

            try
            {
                string expression = p_condition.Replace("\"", "\\\"");
                string arguments = String.Format(" -jar JFormulaHandler.jar \"{0}\" \"{1}\"", expression, p_symbolList);
                string path = HostingEnvironment.ApplicationPhysicalPath;

                RunCommand rc = new RunCommand();
                return rc.RunProcessCommand(path, arguments);
            }
            catch (Exception err)
            {
                return err.Message;
            }
        }

        [WebMethod]
        public ArrayList GetVariableList(string p_condition)
        {
            const char DELIMITER_CHAR127 = (Char)127;

            if (string.IsNullOrEmpty(p_condition)) return new ArrayList();

            try
            {
                string expression = p_condition.Replace("\"", "\\\"");
                string path = HostingEnvironment.ApplicationPhysicalPath;
                RunCommand rc = new RunCommand();
                String res = rc.RunProcessCommand(path, String.Format(" -jar JFormulaHandler.jar \"{0}\"", expression));

                string[] variableList = res.Split(DELIMITER_CHAR127);
                ArrayList arrData = new ArrayList(variableList);

                return arrData;
            }
            catch (Exception ex)
            {
                ArrayList arrData = new ArrayList();
                arrData.Add(ex);
                return arrData;

            }

        }
    }
}
