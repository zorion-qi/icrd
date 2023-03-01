using System;
using System.Threading;
using System.Xml;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
//using System.Data;
using System.Drawing;
using System.Text;
using System.Net;
using System.IO;
using System.Windows.Forms;
//using IWshRuntimeLibrary;

namespace EESDataManager
{
    public partial class StartForm_V3 : Form
    {
        #region : Field
        private bool _bIsDragging = false;

        private Point _mousePosition;
        private Queue _queueRemoveTarget = new Queue();
        private Queue _queueAddTarget = new Queue();

        public delegate void UpdateProgessBarCallback(int value);
        public delegate void UpdateLogCallback(string message);
        public delegate void UpdateProgessTextCallback(string message);

        public event UpdateProgessBarCallback UpdateProgressBar;
        public event UpdateLogCallback UpdateLog;
        public event UpdateProgessTextCallback UpdateProgressText;


        private Stream localStream;
        private HttpWebRequest webRequest;
        private HttpWebResponse webResponse;



        private string _sFromPath = "";
        private string _sToPath = "";
        private string _sProgressText = "";  

        private List<string> _lstFileList = new List<string>();
        private List<string> _lstRemoveFileList = new List<string>();


        public List<string> FileList { get { return this._lstFileList; } set { this._lstFileList = value; } }
        public List<string> RemoveFileList { get { return this._lstRemoveFileList; } set { this._lstRemoveFileList = value; } }
        public string FromPath { get { return this._sFromPath; } set { this._sFromPath = value; } }
        public string ToPath { get { return this._sToPath; } set { this._sToPath = value; } }

        private System.Threading.Thread thCompare = null;

        private DialogResult _buttonResult = new DialogResult();

        private bool _bISButtonClicked = false;
        private bool _bISNetworkDeployed = false;
        private string _sCustomDefaultApp = "";

        private string _sConfigAbsoluteURL = "";
        private string _sConfigLocalDownloadPath = "";
        private string _sConfigUserID = "";
        private string _sConfigUserPWD = "";

        private bool _bIsIdentical = false;
        private bool _bIsCompleteInit = false;
        #endregion

        #region : Constructor
        public StartForm_V3()
        {
            InitializeComponent();
            InitializeEvent();

            this.GetConfig(Application.StartupPath);

            InitializePathInfo(true,this._sConfigAbsoluteURL, this._sConfigLocalDownloadPath);

            StartVersionCheck();
        }

        public StartForm_V3(
		
		    bool netWorkDeployed, 
            string absoluteURI, 
            string localDownloadPath, 
            Dictionary<string, string> customPassData)
        {
            Thread thInitComponent = new Thread(DoInit);
            thInitComponent.IsBackground = true;
            thInitComponent.Start();
            



            this._bISNetworkDeployed = netWorkDeployed;
            this._sCustomDefaultApp = this.GetCustomDefaultApp(customPassData);

            if (this._bISNetworkDeployed.Equals(false))
            {
                //ReadFromConfig
                this.GetConfig(Application.StartupPath);

                absoluteURI = this._sConfigAbsoluteURL;
                localDownloadPath = this._sConfigLocalDownloadPath;

                this._sConfigUserID = Global.customerUserID;
                this._sConfigUserPWD = Global.customerUserPWD;

                InitializePathInfo(true, absoluteURI, localDownloadPath);
            }
            else
            {
                InitializePathInfo(false, absoluteURI, localDownloadPath);
            }


            CommonUtils.CreateFolder(Global.downLoadRoot);           
            LoadFile.DownLoadServerXML(this);
            this.CheckAndCreateEmptyManifestFile();  
            _bIsIdentical = CheckIsIdentical();
           


            while (!_bIsCompleteInit)
            {
                Thread.Sleep(100);
            }




            if (_bIsIdentical)
            {
                System.IO.File.Delete(Global.localDownLoadPath);
                this.StartEESMainContainer(); 
                //StartVersionCheck();
            }
            else
            {
                
                InitializeEvent();
                StartVersionCheck();
            }
        }



        private delegate void DoInitDelegate();
        private void DoInit()
        {
            if (this.InvokeRequired == false)
            {
                InitializeComponent();
                _bIsCompleteInit = true;
            }
            else
            {
                DoInitDelegate dd
                    = new DoInitDelegate(DoInit);
                object[] t = new object[] {};
                this.BeginInvoke(dd, t);
            }
        }


        #endregion

        #region : Initialize

        

        private void InitializePathInfo(bool fromConfig,string absoluteURI,string localDownloadPath )
        {
            string sURL = "";

            if (fromConfig.Equals(false))
            {
                sURL = absoluteURI.Substring(0, absoluteURI.LastIndexOf('/'));
            }
            else
            {
                sURL = absoluteURI;
            }

            Global.webServerRoot = sURL;
            Global.serverPath = Global.webServerRoot + "/EESManifest.manifest";

            Global.downLoadRoot = localDownloadPath;

            Global.localOriginalPath = Global.downLoadRoot +"\\"+ Global.localFileName;
            Global.localDownLoadPath = Global.downLoadRoot + "\\" + Global.downLoadFileName;
            Global.localDiffGramPath = Global.downLoadRoot + "\\" + Global.diffFileName;
            Global.localChangedDiffGramPath = Global.downLoadRoot + "\\" + Global.changedDiffFileName;




        } 


        private void InitializeEvent()
        {
            this.UpdateLog += new UpdateLogCallback(this_UpdateLog);
            this.UpdateProgressBar += new UpdateProgessBarCallback(this_UpdateProgressBar);
            this.UpdateProgressText += new UpdateProgessTextCallback(this_UpdateProgressText);
        }
        #endregion

        #region : Page Logic

        private string GetCustomDefaultApp(Dictionary<string, string> customPassData)
        {
            string result = "";

            if (customPassData != null)
            {
                if (customPassData.ContainsKey("APPLICATION"))
                {
                    result = customPassData["APPLICATION"];
                }
            }


            return result;
        }

        private void GetConfig(string configPath)
        {
            try
            {
                using (XmlTextReader reader = new XmlTextReader(configPath + "\\" + Global.localDownloadConfigName))
                {
                    while (reader.Read())
                    {
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element:
                                switch (reader.Name)
                                {
                                    case "PATH_INFO":
                                        this._sConfigAbsoluteURL = reader.GetAttribute("ABSOLUTEURI");
                                        this._sConfigLocalDownloadPath = reader.GetAttribute("LOCALDOWNLOADPATH");
                                        break;
                                    default: break;
                                }
                                break;
                            default: break;
                        }
                    }
                }

                //XmlDocument doc = new XmlDocument();
                //doc.Load(configPath + "\\" + Global.localDownloadConfigName);

                //this._sConfigAbsoluteURL = doc.SelectSingleNode("/PATH_INFO/ABSOLUTEURI").InnerText;
                //this._sConfigLocalDownloadPath = doc.SelectSingleNode("/PATH_INFO/LOCALDOWNLOADPATH").InnerText;
            }
            catch (Exception err)
            {
                this._sConfigAbsoluteURL = "";
                this._sConfigLocalDownloadPath = "";
            }
        }


        private void StartVersionCheck()
        {
            this.thCompare = new Thread(DoCompare);
            this.thCompare.IsBackground = true;
            this.thCompare.Start();

            //this.DoCompare();
        }


        private void DoCompare()
        {           
            //this.LogWrite("START Compare : Original : [" + Global.localOriginalPath + "] Compare With : [" + Global.serverPath + "]");


            ////
            //// Create Download Folder
            //CommonUtils.CreateFolder(Global.downLoadRoot);

            ////
            //// Download Server EESManifest File    
            //this.WriteProgressValue(0);
            //LoadFile.DownLoadServerXML(this);
            //this.WriteProgressValue(30);

            

            //
            // Find Diffenrence
            this.FindDiffNodes();        
            //this.LogWrite("END Compare");
            this.WriteProgressText("Update Completed");            
            //
            // Start EES MainContainer
            this.StartEESMainContainer(); 
        }




        private void FindDiffNodes()
        {

            //this.CheckAndCreateEmptyManifestFile();

            if (this._bIsIdentical)
            {
                this.DoActIsIdentical();
            }
            else
            {
                this.WriteProgressValue(70);

                //this._bISButtonClicked = false;
                //this._buttonResult = DialogResult.No;


                //this.ShowOnOffMessageBox(true);

                //while (!this._bISButtonClicked)
                //{
                //    //Waiting Button Event
                //}

                //this.ShowOnOffMessageBox(false);

                //if (this._buttonResult.Equals(DialogResult.Yes))
                //{
                //    this.DoActCompare();
                //}
                //else
                //{
                //    this.DoActCancel();
                //}

                DialogResult digResult = new DialogResult();
                //digResult = MessageBox.Show(new Form() { TopMost = true }, "You can use new version EES. Download it now?", "Information", MessageBoxButtons.YesNo);

                digResult = TopMostMessageBox.Show("You can use new version EES. Download it now?", "Information", MessageBoxButtons.YesNo);

                //MessageBox.Show(new Form(){TopMost = true},"");

                if (digResult.Equals(DialogResult.Yes))
                {
                    this.DoActCompare();
                }
                else
                {
                    this.DoActCancel();
                }
            }

        }

        //private delegate void FindDiffNodesDelegate();
        //private void FindDiffNodes()
        //{
        //    if (this.InvokeRequired == false)
        //    {
        //        this.CheckAndCreateEmptyManifestFile();

        //        if (CheckIsIdentical())
        //        {
        //            this.DoActIsIdentical();
        //        }
        //        else
        //        {
        //            this.WriteProgressValue(70);

        //            DialogResult digResult = new DialogResult();
        //            digResult = MessageBox.Show(this, "You can use new version EES. Download it now?", "Information", MessageBoxButtons.YesNo);

        //            if (digResult.Equals(DialogResult.Yes))
        //            {
        //                this.DoActCompare();
        //            }
        //            else
        //            {
        //                this.DoActCancel();
        //            }
        //        }
        //    }
        //    else
        //    {
        //        FindDiffNodesDelegate dd
        //            = new FindDiffNodesDelegate(FindDiffNodes);
        //        object[] t = new object[] {  };
        //        this.BeginInvoke(dd, t);
        //    }
        //}

        private void DoActIsIdentical()
        {
            //this.LogWrite("The versions are identical");
            //this.WriteProgressText("The versions are identical");
            //this.WriteProgressValue(100);
            System.IO.File.Delete(Global.localDownLoadPath);
        }

        private void DoActCompare()
        {
            this.WriteProgressText("Updating..");
            this.WriteProgressValue(0);
            StartCompare();
            StartDownLoad();
            this.WriteProgressText("Update Completed.");
        }


        private void StartCompare()
        {
            //Compare
            XmlDocument localDom = new XmlDocument();
            XmlDocument serverDom = new XmlDocument();

            XmlNodeList localNodeList = null;
            XmlNodeList serverNodeList = null;

            localDom = LoadFile.LoadXML(Global.localOriginalPath);
            serverDom = LoadFile.LoadXML(Global.localDownLoadPath);

            localNodeList = localDom.SelectNodes("Manifest");
            serverNodeList = serverDom.SelectNodes("Manifest");

            if (localNodeList.Count > 0 && serverNodeList.Count > 0)
            {
                this.WriteProgressText("Compare Diff nodes..");
                this.WriteProgressValue(0);
                this.CompareNodes(localNodeList[0], serverNodeList[0]);
                this.WriteProgressValue(100);
            }

            //
            // Rename File : 
            // Delete local Original Path
            // Copy localDownloadPath to localOriginalPath
            // Delete localDownloadPath
            if (System.IO.File.Exists(Global.localOriginalPath))
            {
                System.IO.File.Delete(Global.localOriginalPath);
            }

            System.IO.File.Move(Global.localDownLoadPath, Global.localOriginalPath);
            System.IO.File.Delete(Global.localDownLoadPath);
        }

        private void CompareNodes(XmlNode localTopNode, XmlNode serverTopNode)
        {
            this._queueRemoveTarget = new Queue();
            this._queueAddTarget = new Queue();

            XmlNodeList originalNodes = null;
            XmlNodeList serverNodes = null;

            originalNodes = localTopNode.SelectNodes("File");
            serverNodes = serverTopNode.SelectNodes("File");

            //
            // Origianl Node 의 Count 가 0 이면 Server Node 의 노드들을
            // Add Queue 에 추가 시킨다. ( 로컬엔 없는 노드 이기 때문에)
            if (originalNodes.Count > 0)
            {
                CompareWithSubNodes(
                    localTopNode,
                    serverTopNode,
                    ref originalNodes,
                    ref serverNodes);
            }
            else
            {
                foreach (XmlNode xNode in serverNodes)
                {
                    this._queueAddTarget.Enqueue(xNode);
                }
            }
        }

        private void CompareWithSubNodes(
            XmlNode localTopNode,
            XmlNode serverTopNode,
            ref XmlNodeList originalNodes,
            ref XmlNodeList serverNodes)
        {
            string sServerFilePath = "";
            string sServerFileSize = "";
            string sServerFileVersion = "";
            string sServerCreateDate = "";

            string sOriginalFilePath = "";
            string sOriginalFileSize = "";
            string sOriginalFileVersion = "";
            string sOriginalCreateDate = "";


            //
            // Server 의 Manifest file 을 검사한다.
            // 로컬에 존재하는 Manifest file 과 비교하여
            // 속성이 같은 파일은 서버와, 로컬에서 노드 삭제
            // 속성중 파일 이름은 같지만 다른 속성이 다른 경우에는
            // 해당 파일을 Queue 에 등록 후 노드 삭제
            foreach (XmlNode xNode in serverNodes)
            {
                if (xNode.Attributes != null)
                {
                    sServerFilePath = xNode.Attributes["Path"].Value;
                    sServerFileSize = xNode.Attributes["Size"].Value;
                    sServerFileVersion = xNode.Attributes["Version"].Value;
                    sServerCreateDate = xNode.Attributes["Date"].Value;

                    foreach (XmlNode xSubNode in originalNodes)
                    {
                        sOriginalFilePath = xSubNode.Attributes["Path"].Value;
                        sOriginalFileSize = xSubNode.Attributes["Size"].Value;
                        sOriginalFileVersion = xSubNode.Attributes["Version"].Value;
                        sOriginalCreateDate = xSubNode.Attributes["Date"].Value;

                        if (sServerFilePath.Equals(sOriginalFilePath)
                            && sServerFileSize.Equals(sOriginalFileSize)
                            && sServerFileVersion.Equals(sOriginalFileVersion)
                            && sServerCreateDate.Equals(sOriginalCreateDate))
                        {
                            localTopNode.RemoveChild(xSubNode);
                            serverTopNode.RemoveChild(xNode);

                            break;
                        }
                        else if (sServerFilePath.Equals(sOriginalFilePath))
                        {
                            //file 이름은 같지만 다른속성값들이 다른 경우는 Change.
                            if (!sServerFileSize.Equals(sOriginalFileSize)
                            || !sServerFileVersion.Equals(sOriginalFileVersion)
                            || !sServerCreateDate.Equals(sOriginalCreateDate))
                            {
                                this._queueRemoveTarget.Enqueue(xSubNode);
                                this._queueAddTarget.Enqueue(xNode);

                                this.LogWrite("# CHANGED NODE : LOCAL INFO --> SERVER INFO");
                                this.LogWrite("# Path : " + sOriginalFilePath + "-->" + sServerFilePath);
                                this.LogWrite("# Size : " + sOriginalFileSize + "-->" + sServerFileSize);
                                this.LogWrite("# Version : " + sOriginalFileVersion + "-->" + sServerFileVersion);
                                this.LogWrite("# CreateDate : " + sOriginalCreateDate + "-->" + sServerCreateDate);
                                this.LogWrite("");


                                localTopNode.RemoveChild(xSubNode);
                                serverTopNode.RemoveChild(xNode);

                                break;
                            }
                        }
                    }
                }
            }


            originalNodes = localTopNode.SelectNodes("File");
            serverNodes = serverTopNode.SelectNodes("File");

            //
            // 비교 후 서버쪽 Manifest 파일에 남겨진 노드들은 
            // 새로 추가되어야 할 파일 들이기 때문에 Add Queue 에 등록
            foreach (XmlNode xNode in serverNodes)
            {
                this._queueAddTarget.Enqueue(xNode);

                sServerFilePath = xNode.Attributes["Path"].Value;
                sServerFileSize = xNode.Attributes["Size"].Value;
                sServerFileVersion = xNode.Attributes["Version"].Value;
                sServerCreateDate = xNode.Attributes["Date"].Value;

                this.LogWrite("# ADD NODE : SERVER INFO "
                + " # Path : " + sServerFilePath
                + " # Size : " + sServerFileSize
                + " # Version : " + sServerFileVersion
                + " # CreateDate : " + sServerCreateDate);

            }

            // 비교 후 로컬쪽 Manifest 파일에 남겨진 노드들은
            // 없어져야 할 파일 들이기 때문에 Remove Queue 에 등록
            foreach (XmlNode xNode in originalNodes)
            {
                this._queueRemoveTarget.Enqueue(xNode);


                sServerFilePath = xNode.Attributes["Path"].Value;
                sServerFileSize = xNode.Attributes["Size"].Value;
                sServerFileVersion = xNode.Attributes["Version"].Value;
                sServerCreateDate = xNode.Attributes["Date"].Value;

                this.LogWrite("# REMOVE NODE : LOCAL INFO "
                + " # Path : " + sServerFilePath
                + " # Size : " + sServerFileSize
                + " # Version : " + sServerFileVersion
                + " # CreateDate : " + sServerCreateDate);
            }
        }


        private void StartDownLoad()
        {
            this.ToPath = Global.downLoadRoot;
            List<string> lstFileList = new List<string>();

            int i = 0;
            int count = 0;

            XmlNode xNode = null;

            string path = "";

            count = this._queueRemoveTarget.Count;
            List<string> lstFile = new List<string>();

            for (i = 0; i < count; i++)
            {
                xNode = (XmlNode)this._queueRemoveTarget.Dequeue();
                path = xNode.Attributes["Path"].Value;
                path = this.ToPath + "\\" + path;

                lstFile.Add(path);
            }
            this.RemoveFileList = lstFile;
            this.Delete();

            lstFile = new List<string>();
            count = this._queueAddTarget.Count;
            for (i = 0; i < count; i++)
            {
                xNode = (XmlNode)this._queueAddTarget.Dequeue();
                path = xNode.Attributes["Path"].Value;
                lstFile.Add(path);
            }
            this.FileList = lstFile;
            this.Download();
        }



        private void Download()
        {

            int i = 0;
            int count = 0;

            count = this.FileList.Count;
            for (i = 0; i < count; i++)
            {
                DownloadFile(i,count);
            }
            this.WriteProgressText("Update Successfully Completed");
        }

        private void DownloadFile(int i,int count)
        {
            WebClient wcDownload = null;
            try
            {
                string url = "";
                string selectedFile = "";

                wcDownload = new WebClient();

                selectedFile = this.FileList[i];

                url = selectedFile.Replace("\\", "/");
                url = Global.webServerRoot + "/" + url;

                webRequest = (HttpWebRequest)WebRequest.Create(url);
                webRequest.Proxy = null;
                webResponse = (HttpWebResponse)webRequest.GetResponse();
                Int64 fileSize = webResponse.ContentLength;

                this.CheckAndCreateFolder(this.ToPath + "\\" + selectedFile);
                localStream = new FileStream(this.ToPath + "\\" + selectedFile, FileMode.Create, FileAccess.Write, FileShare.None);

                int iValue = 0;
                int bytesSize = 0;
                byte[] downBuffer = new byte[2048];


                this.WriteLog("START DOWNLOAD " + selectedFile);
                this.WriteProgressText("["+(i+1).ToString()+"/"+(count+1).ToString()+"] "+selectedFile);
                while ((bytesSize = webResponse.GetResponseStream().Read(downBuffer, 0, downBuffer.Length)) > 0)
                {
                    localStream.Write(downBuffer, 0, bytesSize);
                    iValue = this.GetProgressValue(localStream.Length, fileSize);

                    if (UpdateProgressBar != null)
                    {
                        //this.WriteProgressText("Downloaded " + localStream.Length + " out of " + fileSize + " (" + iValue + "%)");
                        UpdateProgressBar(iValue);
                    }
                }
                this.WriteLog("END DOWNLOAD " + selectedFile);
            }
            catch (Exception err)
            {
                this.WriteLog("ERROR : " + err.ToString());
            }
            finally
            {
                localStream.Close();
            }
        }

        private void Delete()
        {
            int i = 0;
            int count = 0;

            count = this.RemoveFileList.Count;

            if (count > 0)
            {
                if (UpdateProgressBar != null)
                    UpdateProgressBar(0);

                int iIncreaseValue = 0;

                iIncreaseValue = 100 / count;

                for (i = 0; i < count; i++)
                {
                    RemoveFile(i);

                    if (UpdateProgressBar != null)
                        UpdateProgressBar(iIncreaseValue * (i + 1));
                }

                if (UpdateProgressBar != null)
                    UpdateProgressBar(100);
            }
        }

        private void RemoveFile(int i)
        {
            bool exist = System.IO.File.Exists(this.RemoveFileList[i]);

            if (exist)
            {
                System.IO.File.Delete(this.RemoveFileList[i]);
            }
        }

        private void DoActCancel()
        {
            this.LogWrite("Update was canceled");
            this.WriteProgressText("Update was canceled");
            this.WriteProgressValue(100);
        }

        private void appShortcutToDesktop(string shortCutPath,string originalPath, string file, string iconPath) 
        { 
            //string deskDir = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory); 
            using (StreamWriter writer = new StreamWriter(shortCutPath + "\\" + "EES" + ".url")) 
            {
                string app = originalPath + "\\" + file;
                writer.WriteLine("[InternetShortcut]"); 
                writer.WriteLine("URL=file:///" + app); 
                writer.WriteLine("IconIndex=0"); 
                string icon = app.Replace('\\', '/');
                writer.WriteLine("IconFile=" + iconPath); 
                writer.Flush();
            } 
        } 

        //private void CreateShortCut(string shortCutPath, string originalPath, string file,string iconPath)
        //{
        //    ShellLink
        //    WshShellClass WshShell = new WshShellClass();
        //    IWshRuntimeLibrary.IWshShortcut objShortcut;

        //    // 바로가기를 저장할 경로를 지정한다.
        //    objShortcut = (IWshRuntimeLibrary.IWshShortcut)WshShell.CreateShortcut(shortCutPath + "\\" + "EES" + ".lnk");

        //    // 바로가기에 프로그램의 경로를 지정한다.
        //    objShortcut.TargetPath = originalPath + "\\" + file;
        //    // 시작 위치를 지정한다.

        //    objShortcut.WorkingDirectory = originalPath;

        //    // 바로가기의 description을 지정한다.
        //    objShortcut.Description = "Start EES DataManager";

        //    // 바로가기 아이콘을 지정한다.
        //    //objShortcut.IconLocation = originalPath + "\\" + file;
        //    objShortcut.IconLocation = iconPath;

        //    // 바로가기를 저장한다.
        //    objShortcut.Save();
        //}


        private void StartEESMainContainer()
        {
            try
            {
                string sMainContainerPath = "";
                string shortCutPath = "";
                string originalPath = "";
                string file = "";

                shortCutPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                originalPath = Global.downLoadRoot + "\\" + "DLLS" + "\\" + "eDataManager";


                if (CommonUtils.CheckFileExist(shortCutPath + "\\" + "EES" + ".url"))
                {
                    //바탕화면에 아이콘이 있는 경우에는 다시 만들지 않음.
                }
                else
                {
                    file = "EESDataManager.exe";
                    //this.CreateShortCut(shortCutPath, originalPath, file, Global.downLoadRoot + "\\" + "DLLS" + "\\" + "eMAIN" + "\\" + "EES.exe");
                    this.appShortcutToDesktop(shortCutPath,originalPath, file, Global.downLoadRoot + "\\" + "DLLS" + "\\" + "eMAIN" + "\\" + "EES.exe");
                   
                }


                System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo();               

                sMainContainerPath = Global.downLoadRoot + "\\" + "DLLS" + "\\" + "eMAIN" + "\\" + "EES.exe";
                startInfo.FileName = sMainContainerPath;
                startInfo.Arguments = 
                    @"""" + Global.webServerRoot + @"""" + " " 
                    + @"""" + Global.downLoadRoot + @"""" + " "
                    + @"""" + Global.UsingLocalDLL + @"""" + " "
                    + @"""" + Global.customerUserID + @"""" + " "
                    + @"""" + Global.customerUserPWD + @"""" + " "
                    + @"""" + this._sCustomDefaultApp + @"""";

                System.Diagnostics.Process.Start(startInfo);

                this.FormClose();
                
            }
            catch (Exception err)
            {
                this.FormClose();
            }
        }
       

        #endregion

        #region : Page Utils
        private void CheckAndCreateEmptyManifestFile()
        {
            bool isExist = false;
            isExist = CommonUtils.CheckFileExist(Global.localOriginalPath);

            if (!isExist)
            {
                this.CreateEmptyManifestFile();
            }
        }

        private void CreateEmptyManifestFile()
        {
            string sVersionID = "";
            XmlTextWriter textWriter = new XmlTextWriter(Global.localOriginalPath, System.Text.Encoding.ASCII);
            textWriter.WriteStartDocument();
            textWriter.WriteStartElement("Manifest");

            sVersionID = System.Guid.NewGuid().ToString();

            textWriter.WriteStartElement("Version");
            textWriter.WriteString(sVersionID);
            textWriter.WriteEndElement();
            textWriter.Close();
        }

        private int GetProgressValue(Int64 bytesRead, Int64 totalBytes)
        {
            return Convert.ToInt32((bytesRead * 100) / totalBytes);
        }

        private void CheckAndCreateFolder(string filePath)
        {
            string sNewPath = "";
            string[] splitStr = new string[] { };

            splitStr = filePath.Split(new string[] { "\\" }, StringSplitOptions.None);
            sNewPath = GenerateFolderPath(sNewPath, splitStr);
            CommonUtils.CreateFolder(sNewPath);
        }

        private string GenerateFolderPath(string sNewPath, string[] splitStr)
        {
            int i = 0;
            int count = 0;

            count = splitStr.Length;

            for (i = 0; i < count - 1; i++)
            {
                if (i == 0)
                {
                    sNewPath = splitStr[i];
                }
                else
                {
                    sNewPath = sNewPath + "\\" + splitStr[i];
                }
            }
            return sNewPath;
        }

        private void WriteLog(string message)
        {
            if (UpdateLog != null) UpdateLog(message);
        }


        private delegate void FormCloseDelegate();
        private void FormClose()
        {
            if (this.InvokeRequired == false)
            {
                //this.Close();
                Environment.Exit(1);
            }
            else
            {
                FormCloseDelegate dd
                    = new FormCloseDelegate(FormClose);
                object[] t = new object[] { };
                this.BeginInvoke(dd, t);
            }
        }

        private delegate void WriteProgressTextDelegate(string message);
        private void WriteProgressText(string message)
        {
            if (!this._bIsIdentical)
            {
                if (this.InvokeRequired == false)
                {
                    this.lblProgress.Text = message;
                }
                else
                {
                    WriteProgressTextDelegate dd
                        = new WriteProgressTextDelegate(WriteProgressText);
                    object[] t = new object[] { message };
                    this.BeginInvoke(dd, t);
                }
            }
        }



        private bool CheckIsIdentical()
        {
            XmlDocument localDom = new XmlDocument();
            XmlDocument serverDom = new XmlDocument();

            XmlNodeList localNodeList = null;
            XmlNodeList serverNodeList = null;

            localDom = LoadFile.LoadXML(Global.localOriginalPath);
            serverDom = LoadFile.LoadXML(Global.localDownLoadPath);



            localNodeList = localDom.GetElementsByTagName("Version");
            serverNodeList = serverDom.GetElementsByTagName("Version");

            if (localNodeList != null && localNodeList.Count > 0)
            {
                string localVersion = "";
                string serverVersion = "";

                localVersion = localNodeList[0].InnerXml;

                if (serverNodeList != null && serverNodeList.Count > 0)
                {
                    serverVersion = serverNodeList[0].InnerXml;
                }
                else
                {
                    return false;
                }

                if (localVersion.Length > 0 && serverVersion.Length > 0)
                {
                    if (localVersion.Equals(serverVersion))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        #endregion  
        
        #region : Event

        private delegate void LogWrite_Delegate(object logMessage);
        private void LogWrite(object logMessage)
        {
            //if (this.InvokeRequired == false)
            //{
            //    this.rtxtLog.AppendText(System.DateTime.Now.ToString() + " :: " + logMessage.ToString() + "\r\n");
            //}
            //else
            //{
            //    LogWrite_Delegate dd
            //        = new LogWrite_Delegate(LogWrite);
            //    object[] t = new object[] { logMessage };
            //    this.BeginInvoke(dd, t);
            //}
        }

        private delegate void WriteProgressValueDelegate(int value);
        private void WriteProgressValue(int value)
        {
            if (!_bIsIdentical)
            {
                if (this.InvokeRequired == false)
                {
                    this.prgDownload.Value = value;
                }
                else
                {
                    WriteProgressValueDelegate dd
                        = new WriteProgressValueDelegate(WriteProgressValue);
                    object[] t = new object[] { value };
                    this.BeginInvoke(dd, t);
                }
            }
        }

        private void this_UpdateLog(string message)
        {
            LogWrite(message);
        }

        private void this_UpdateProgressText(string message)
        {
            WriteProgressText(message);
        }

        private void this_UpdateProgressBar(int value)
        {
            WriteProgressValue(value);
        }        

        #endregion

        private void StartForm_V3_Load(object sender, EventArgs e)
        {
            //this.StartVersionCheck();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            this._bISButtonClicked = true;
            this._buttonResult = DialogResult.Yes;
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this._bISButtonClicked = true;
            this._buttonResult = DialogResult.No;
        }

    }
}
