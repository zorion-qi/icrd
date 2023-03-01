using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;

using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.PeakPerformance.Web.EES.WebService.EESWebService
{
    /// <summary>
    /// Summary description for EESMainContainer
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class MainContainer : System.Web.Services.WebService
    {

        [WebMethod]
        public DataTable GetPlugInList()
        {
            string pluginPath = Server.MapPath("../../DLLS/plug-in");
            //string pluginPath = Server.MapPath("../../DLLS");
            return EESUtil.GetPlugInList(pluginPath);
        }
    }
}
