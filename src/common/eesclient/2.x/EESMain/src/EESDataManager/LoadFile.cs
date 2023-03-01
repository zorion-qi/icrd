using System;
using System.Xml;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;

namespace EESDataManager
{
    public class LoadFile
    {
        public static void LoadServerXML()
        {
            Global.xServerDOM = new System.Xml.XmlDocument();
            Encoding encode = Encoding.GetEncoding("UTF-8");            

            WebRequest req = WebRequest.Create(Global.serverPath);
            req.Proxy = null;
            WebResponse rep = req.GetResponse();
            Global.xServerDOM.Load(new StreamReader(rep.GetResponseStream(), encode));
        }

        public static void LoadLocalXML()
        {
            Global.xLocalDOM = new System.Xml.XmlDocument();
            Encoding encode = Encoding.GetEncoding("UTF-8");  
            Global.xLocalDOM.Load(new StreamReader(Global.localOriginalPath, encode));
        }

        public static void DownLoadServerXML(IWin32Window owner)
        {
            try
            {
                Global.xServerDOM = new System.Xml.XmlDocument();
                Encoding encode = Encoding.GetEncoding("UTF-8");

                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(Global.serverPath);


                //WebRequest req = WebRequest.Create(Global.serverPath);
                req.Proxy = null;

                HttpWebResponse rep = (HttpWebResponse)req.GetResponse();

                Global.xServerDOM.Load(new StreamReader(rep.GetResponseStream(), encode));
                FileStream fo = new FileStream(Global.localDownLoadPath, FileMode.Create);
                StreamWriter writer = new StreamWriter(fo, System.Text.Encoding.Default);
                writer.Write(Global.xServerDOM.InnerXml);
                writer.Close();
                fo.Close();
            }
            catch (Exception err)
            {
                MessageBox.Show(owner,"Please check the manifest file exists.\r\n"+"Web Server Path :: "+Global.serverPath+"\r\n\r\n Details :: "+err.ToString());
            }
        }


        public static XmlDocument LoadXML(string path)
        {
            XmlDocument dom = new XmlDocument();

            try
            {
                Encoding encode = Encoding.GetEncoding("UTF-8");
                StreamReader reader = new StreamReader(path, encode);
                dom.Load(reader);

                reader.Close();
            }
            catch(Exception err)
            {
                return null;
            }

            return dom;
        }
        


    }
}
