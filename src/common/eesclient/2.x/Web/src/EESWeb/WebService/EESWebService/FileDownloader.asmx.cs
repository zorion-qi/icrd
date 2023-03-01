using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Web.Services;

namespace BISTel.PeakPerformance.Web.EES.WebService.EESWebService
{
    /// <summary>
    /// PPDownloadManager의 요약 설명입니다.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class FileDownloader : System.Web.Services.WebService
    {
        private const string DisplayDTF = "yyyy-MM-dd HH:mm:ss";         
        private static readonly IDictionary<string, string> cache = new Dictionary<string, string>();

        [WebMethod]
        public bool IsSameVersion(string path, string filename, string createtime)
        {
            string key = string.Format("{0}.{1}", path, filename);
            lock (cache)
            {
                return cache.ContainsKey(key) && cache[key].Equals(createtime);
            }
        }

        [WebMethod]
        public DataTable GetFilesDT(string path, string[] extentions)
        {
            string currentPath = Path.Combine(Server.MapPath(".\\..\\.."), path);

            if (!Directory.Exists(currentPath))
                return null;

            IList<string> extention = new List<string>();
            if (extentions != null && extentions.Length > 0)
            {
                foreach (string ext in extentions)
                    extention.Add(string.Format(".{0}", ext.ToUpper()));
            }

            DataTable dt = new DataTable("PPServer");
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("FileBytes", typeof(byte[]));
            dt.Columns.Add("CreateTime", typeof (string));

            DirectoryInfo di = new DirectoryInfo(currentPath);
            foreach (FileInfo file in di.GetFiles())
            {
                if (extention.Count > 0 && !extention.Contains(file.Extension.ToUpper()))
                    continue;

                UpdateCache(path, file);

                dt.Rows.Add(new object[]
                                {file.Name, GetBytesFromFile(file.FullName), file.CreationTime.ToString(DisplayDTF)});
            }

            return dt;
        }

        private static void UpdateCache(string path, FileSystemInfo file)
        {
            string key = string.Format("{0}.{1}", path, file.Name);
            lock (cache)
            {
                if (cache.ContainsKey(key))
                    cache[key] = file.CreationTime.ToString(DisplayDTF);
                else
                    cache.Add(key, file.CreationTime.ToString(DisplayDTF));
            }
        }

        /// <summary>
        /// 파일을 읽어 파일의 내용을 byte[]로 반환한다.
        /// </summary>
        /// <param name="file">파일경로를 포함한 파일이름</param>
        /// <returns></returns>
        private static byte[] GetBytesFromFile(string file)
        {
            if (file.Length == 0)
                return null;

            FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read);

            long length = fs.Length;
            if (length > int.MaxValue)
            {
                // File is too large
            }

            byte[] bytes = new byte[(int)length];

            int offset = 0;
            int numRead;
            while (offset < bytes.Length && (numRead = fs.Read(bytes, offset, bytes.Length - offset)) >= 0)
            {
                offset += numRead;
            }

            if (offset < bytes.Length)
            {
                throw new IOException("Could not completely read file " + file);
            }

            fs.Close();
            return bytes;
        }

        //private static byte[] GetBytesFromFileSimple(string file)
        //{
        //    string fcontent;
        //    using (StreamReader sr = new StreamReader(File.OpenRead(file)))
        //    {
        //        fcontent = sr.ReadToEnd();
        //    }

        //    return Encoding.UTF8.GetBytes(fcontent);
        //}
    }
}
