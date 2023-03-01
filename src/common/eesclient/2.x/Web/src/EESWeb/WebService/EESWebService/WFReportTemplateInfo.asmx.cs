using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Web.Services;

namespace BISTel.PeakPerformance.Web.EES.WebService.EESWebService
{
    /// <summary>
    /// GwfReportTemplateInfo의 요약 설명입니다.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class WFReportTemplateInfo : System.Web.Services.WebService
    {
        private static readonly List<string> extentions = new List<string>();

        static WFReportTemplateInfo()
        {
            extentions.AddRange(new string[] { ".HTM", ".HTML", ".MHT" });
        }

        [WebMethod]
        public string[] GetTemplateList()
        {
            //string path = Path.Combine(Server.MapPath("~"), @"WfReport\Template");
            string path = Path.Combine(Server.MapPath("~"), string.Format(@"WfReport{0}Template", Path.DirectorySeparatorChar));
            DirectoryInfo[] childDirectory = new DirectoryInfo(path).GetDirectories();

            string[] dirNames = new string[childDirectory.Length];
            for (int i = 0, iend = childDirectory.Length; i < iend; i++ )
                dirNames[i] = childDirectory[i].Name;

            return dirNames;
        }

        [WebMethod]
        public string GetTemplateFile(string templatename)
        {
            //string path = Path.Combine(Server.MapPath("~"), string.Format(@"WfReport\Template\{0}", templatename));
            string path = Path.Combine(Server.MapPath("~"), string.Format(@"WfReport{0}Template{1}{2}", Path.DirectorySeparatorChar, Path.DirectorySeparatorChar, templatename));

            FileInfo[] childFile = new DirectoryInfo(path).GetFiles();
            for (int i = 0, iend = childFile.Length; i < iend; i++)
            {
                if (extentions.Contains(childFile[i].Extension.ToUpper()))
                    return childFile[i].Name;
            }

            return string.Empty;
        }

        [WebMethod]
        public string[] GetTemplateResource(string templatename)
        {
            string path = Path.Combine(Server.MapPath("~"), string.Format(@"WfReport{0}Template{1}{2}", Path.DirectorySeparatorChar, Path.DirectorySeparatorChar, templatename));

            FileInfo[] childFile = new DirectoryInfo(path).GetFiles();

            string[] fileNames = new string[childFile.Length];
            for (int i = 0, iend = childFile.Length; i < iend; i++ )
                fileNames[i] = childFile[i].Name;

            return fileNames;
        }
    }
}
