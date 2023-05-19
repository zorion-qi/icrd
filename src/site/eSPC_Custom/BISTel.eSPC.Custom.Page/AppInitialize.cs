using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using BISTel.PeakPerformance.Client.EESInterface;
using BISTel.PeakPerformance.Client.DataHandler;
//using BISTel.eSPC.Custom.FacadeCallWS.eSPCCustomWebService;

namespace BISTel.eSPC.Custom.Page
{
    public class AppInitialize : IConnection
    {
        public void MakeSession()
        {
            eSPCCustomWebService.eSPCCustomWebService ws = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();
            ws.GetPreConnection();
        }

        public void GenerateDummyPage(string dllFullName, Panel basePanel)
        {
            
        }
    }
}
