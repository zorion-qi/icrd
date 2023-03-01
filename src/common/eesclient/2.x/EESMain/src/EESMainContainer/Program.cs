using System;
using System.Collections.Specialized;
using System.Collections.Generic;
using System.Deployment.Application;
using System.Diagnostics;
using System.Web;
using System.Windows.Forms;
//using BISTel.Common.Page.Home;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.EESInterface;
using System.Runtime.InteropServices;
using System.IO;

namespace EESMainContainer
{
    static class Program
    {
        [DllImport("User32", EntryPoint = "FindWindow")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern void SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern void BringWindowToTop(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        private const int SW_SHOWNORMAL = 1;

        static private bool _isLinkRun;
        static private bool _isRunning;

        private static Form _frmContainer = null;
        private static Timer _timerVersionCheck = null;
        private static bool _isVersionAlerted = false;
        private static VersionAlertPopup _versionAlert = null;

        private static BISTel.PeakPerformance.Client.FacadeCallWS.CommonWebService.CommonWebService _cw;
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main(string[] arg)
        {
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string url = "";
            string host = "";
            string localPath = "";
            string downloadPath = "";
            string usingLocalDLL = "";
            string customDefaultApp = "";

            string usingCustomPath = "";
            string customPath = "";

            string absoluteURI = "";
            string applicationDataFolder = "";

            LogHandler.IsLocal = true; //2-Tier인 경우 Log의 위치를 달리 하기 위해 Setting


            //NameValueCollection nameValueTable = new NameValueCollection();

            //host = Program.GetHost();
            //localPath = Program.GetLocalPath();

            //nameValueTable = Program.GetQueryStringParameters();

            //usingLocalDLL = nameValueTable.Get("localdownload");
            //downloadPath = @"c:\"+host+localPath;

            //Program.SetQueryStringParameters(ref host, ref localPath, ref usingLocalDLL, ref downloadPath, ref absoluteURI,arg);



            //Definition._URL = uri.Substring(0, uri.LastIndexOf('/'));
            //Configuration.Instance.URL = Definition._URL;
            //configUrl = Definition._URL + String.Format("/{0}/{1}", EESConstants.CONFIGURATION_FILE_WEBPATH, EESConstants.CONFIGURATION_FILE);
            //Configuration.Instance.ConfigrationURL = configUrl;



            ////For Test
            //absoluteURI = @"http://clienta/EES/EES.application?localdownload=true";
            //absoluteURI = absoluteURI.Substring(0, absoluteURI.LastIndexOf('/'));
            //downloadPath = @"c:\clienta_ees\EES";

            //Program.InitializeLocalConfiguration(absoluteURI, downloadPath);
            ////Program.StartLocalDownload(absoluteURI, downloadPath);
            ////Environment.Exit(0); 





            //Real

            if (ApplicationDeployment.IsNetworkDeployed)
            {
                //Get Real Info
                NameValueCollection nameValueTable = new NameValueCollection();
                host = Program.GetHost();
                localPath = Program.GetLocalPath();
                absoluteURI = Program.GetAbsoluteURI();

                //SetConfig
                string sURL = "";
                if (absoluteURI != null && absoluteURI.Length > 0) sURL = absoluteURI.Substring(0, absoluteURI.LastIndexOf('/')); 

                nameValueTable = Program.GetQueryStringParameters();

                if (nameValueTable == null)
                {
                    usingLocalDLL = "false";
                    usingCustomPath = "false";
                    customPath = "";
                }
                else
                {
                    usingLocalDLL = nameValueTable.Get("localdownload");
                    usingCustomPath = nameValueTable.Get("UseCustomPath");
                    customPath = nameValueTable.Get("CustomPath");

                    if (usingLocalDLL == null) usingLocalDLL = "false";
                    if (usingCustomPath == null) usingCustomPath = "false";
                    if (customPath == null) customPath = "";
                }

                if (usingCustomPath.ToLower().Equals("true") && customPath != null && customPath.Length > 0)
                {
                    downloadPath = customPath;
                  
                    //Set Config.
                    bool exist = System.IO.Directory.Exists(downloadPath+"\\"+"DLLS"+"\\"+"eDataManager");
                    if (!exist)
                    {
                        System.IO.Directory.CreateDirectory(downloadPath + "\\" + "DLLS" + "\\" + "eDataManager");
                    }

        //            string config =
        //@"<PATH_INFO><ABSOLUTEURI>"
        //+ sURL
        //+ "</ABSOLUTEURI><LOCALDOWNLOADPATH>"
        //+ downloadPath
        //+ "</LOCALDOWNLOADPATH></PATH_INFO>";


                    string config ="<PATH_INFO ABSOLUTEURI=\""+sURL+"\" LOCALDOWNLOADPATH=\""+ downloadPath+"\""+"></PATH_INFO>";

                    FileStream fo = new FileStream(
                        downloadPath + "\\" + "DLLS" + "\\" + "eDataManager"+ "\\" + "EESDataManagerConfig.xml"
                        , FileMode.Create);
                    StreamWriter so = new StreamWriter(fo, System.Text.Encoding.Default);
                    so.Write(config);
                    so.Close();
                    fo.Close();
                }
                else
                {
                    applicationDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                    localPath = localPath.Replace("/", "");
                    downloadPath = (applicationDataFolder + @"\" + host + "_" + localPath + @"\" + localPath).Replace("/", "_");
                }





                ////For debugging
                //host = "clienta";
                //localPath = "/ees/EES.application";
                //usingLocalDLL =  "true";
                //absoluteURI = @"http://clienta/EES/EES.application?localdownload=true";
                //downloadPath = @"c:\clienta/ees/EES.application\EES";

                if (usingLocalDLL.Length > 0)
                {
                    if (usingLocalDLL.ToLower().Equals("true"))
                    {
                        Program.StartLocalDownload(absoluteURI, downloadPath, Program.GetCustomPassData());
                        Environment.Exit(0);
                        //로컬 Initialize Configuration 진행
                    }
                    else
                    {
                        //기존 방식 진행
                        InitializeConfiguration(url);
                    }
                }
                else
                {
                    //기존 방식 진행
                    InitializeConfiguration(url);
                }

                #region COMMON-2930
                // ApplicationDeployment.IsNetworkDeployed

                /* 
                 * 향후 해당 부분은 bcm 에 옮겨질 예정이며 내용은 소스 판매시 이 주석이 함께 들어가면 안될것 같음.
                 * 
                 * 현 위치가 localdownload 이전 위치 마지막 부분이라 여기서 trial 수행을 마쳐야 한다.
                 * 해당 위치에서 수행해야 할 조건
                 * 1. 특정 serial number 인 경우 이 로직을 타야 하는데.. Installshield 에서 자체적으로 해당 정보를 넘겨준다는건 말이 안됨.
                 * 1.1 하지만 Installshield 와 IIS Server 단에서 구동되는것의 연관성을 해 줄 수 있는것은 추가 특정 파일 복사정도.
                 * 2. EES Server Install 후 복사하여 사용할 경우 IIS 경로만 돌려서 새로 할수도 있으니 이 부분도 막아야 함.
                 * 3. systeminfo 를 가져오는 방식이 생각보다 속도가 나오지 않기 때문에 존재하는 정보 기준으로 살릴 방법을 찾아야 함.
                 * 4. 일반 사용에 영향을 끼치지 않기 위해 
                 * 
                 * IIS Server 정보, registry 정보, 그외 serieal number 를 통해 추가 될 DLL ? 또는 없을 DLL 로 인해 이 부분을 처리해야 함
                 * IIS Server 기준 폴더 이동의 경우는 올바른 루틴이라 할 수 없으므로 registry Install location 정보와 비교
                 *  - C:\ C:\\ (내부 정보 표기) 또는 network 폴더의 문제등이 있을것도 같지만 trial 버전을 그렇게까지 쓸거 같지는 않음.. (아마)
                 *  - InstallShield 를 통한 registry folder 정보의 날짜 && trial file(dll?) version 의 효용성이 애매할 수 있다.
                 *  - 
                 *  
                 *  DB Query 날짜, 시스템 날짜, rial file 내용, installshield folder 날짜 4개를 엮어서 검사.
                 *  
                */


                // query - dual
                // systeminfo ? 성능상 제외.
                // registry folder (install folder) 정보로 만든 날짜 (그런데 이건 재설치시 문제 아닌가? )
                // trail version 이라 아예 삭제 후 하는게 어찌 보면 맞음. 그러니 이런 체크가 문제 없다고 생각. (20200902)

                bool isTrial = false;   // 

                // file check
                // don't have dll - isTrial = true
                // multilanguage tool 을 이용한 복사 로직을 같이 써야 할지 고민.

                // System 및 folder 의 날짜 변경이 손쉽게 가능하므로 이를 비교 조건에 넣어서는 안될것 같음.
                // 그저 보조 용도가 맞음. 주는 DB Time 을 비교하는것이 맞는것 같음.
                // 그런점에서 신규 파일에 DB Stamp 를 기입(암호화, 이후 로그인시 DB 시간과 비교하는것이 어떨가 싶음.)
                // 기껏 로직 만들다가 갑자기 떠올라서 검색해보고 괜한짓 한것을 알게 됨.

                //isTrial = true;
                // EES\LicenseManager\License.ees or License_Trial.ees
                // 둘 다 없을 경우 종료(개발모드 제외)
                // License_Trial 일 경우 날짜 체크
                // License_Trial 에도 기본적으로 생성 정보 및 제작 일자? 등의 추가 정보가 필요함
                // 설치 머신의 정보 (CPU, MainBoard, Hard, ...) 를 이용한 crypt 방식까지 필요할까
                // 

                if (isTrial)    // licensemanager 에서 한번에 처리.
                {
                    if (_cw == null)
                    {
                        _cw = new BISTel.PeakPerformance.Client.FacadeCallWS.CommonWebService.CommonWebService();
                    }

                    try
                    {
                        // var result = _cw.GetEESCurrentVersion();
                        var result = _cw.GetEESStamp();

                        if (result == false)
                        {
                            //MessageBox.Show("Trail version has expired");

                            AutoClosingMessageBox.Show("Trial version has expired", "", 2500);
                            Environment.Exit(0);
                        }
                    }
                    catch (Exception ex)
                    {
                        AutoClosingMessageBox.Show("Trial version has expired", "", 2500);
                        Environment.Exit(0);
                    }
                }
                #endregion
            }
            else
            {
                if (arg.Length >= 2)
                {
                    //로컬 Initialize Configuration 진행
                    absoluteURI = arg[0];
                    downloadPath = arg[1];

                    //MessageBox.Show("START SET LOCAL CONFIGURATION");
                    if (arg.Length == 6)
                    {
                        GlobalDefinition.ExternalSessionData = new ExternalSessionData();
                        GlobalDefinition.ExternalSessionData.UserId = arg[3] + "@#%" + arg[4];

                        customDefaultApp = arg[5];
                        Program.SetCustomPassData(customDefaultApp);
                    }


                    InitializeLocalConfiguration(absoluteURI, downloadPath);
                }
                else
                {
                    if (arg.Length == 1)
                        url = arg[0];

                    InitializeConfiguration(url);
                    //MessageBox.Show("Invalid Arguments - Argument is null");
                }
            }

            


            //if (arg != null && arg.Length > 0)
            //{
            //    url = arg[0];
            //}
            //InitializeConfiguration(url);

            //System.Threading.Thread thAppInitialize = new System.Threading.Thread(DoAppInitialize);
            //SetGlobalization(thAppInitialize);
            //thAppInitialize.IsBackground = true;

            //thAppInitialize.SetApartmentState(System.Threading.ApartmentState.STA);
            //thAppInitialize.Start();


            if (Configuration.GetConfigValue("/configuration/general/maincontainer/@showdebugmsg", false))
                MessageBox.Show("you can debug now.");

            if (_isLinkRun && !Configuration.GetConfigValue("/configuration/general/maincontainer/singleappmenu/@use", false))
            {
                Process[] processes = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName);
                if (processes.Length > 0)
                {
                    for (int i = 0; i < processes.Length; i++)
                    {
                        try
                        {
                            if (processes[i].Id != Process.GetCurrentProcess().Id
                                && processes[i].MainModule.FileName == Process.GetCurrentProcess().MainModule.FileName
                                )
                            {
                                if (ApplicationDeployment.IsNetworkDeployed)
                                {
                                    var activationUri = ApplicationDeployment.CurrentDeployment.ActivationUri.ToString();
                                    var activationQueryUri = HttpUtility.UrlDecode(ApplicationDeployment.CurrentDeployment.ActivationUri.Query);
                                    var result = activationUri.Remove(activationUri.Length - activationQueryUri.Length).Contains(Configuration.getInstance().URL);

                                    if (result == false) continue;
                                }

                                WritePassParameter();
                                string nameFinder = processes[i].ProcessName;
                                if (Configuration.GetConfigValue("/configuration/general/maincontainer/@showdebugmsg", false))
                                    MessageBox.Show(nameFinder);
                                IntPtr procHandler = processes[i].MainWindowHandle;
                                ShowWindow(procHandler, SW_SHOWNORMAL);
                                BringWindowToTop(procHandler);
                                SetForegroundWindow(procHandler);

                                Environment.Exit(-1);
                            }
                        }
                        catch (Exception ex)
                        {
                            LogHandler.LogWriteClient(LogHandler.LogType.Warning, "Access Warning", ex.StackTrace);
                        }
                    }
                }
            }
            else if (Configuration.GetConfigValue("/configuration/general/maincontainer/@multiexecute", true) == false)
            {
                Process[] processes = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName);
                if (processes.Length > 0)
                {
                    for (int i = 0; i < processes.Length; i++)
                    {
                        try
                        {
                            if (processes[i].Id != Process.GetCurrentProcess().Id
                                && processes[i].MainModule.FileName == Process.GetCurrentProcess().MainModule.FileName
                                )
                            {
                                if (ApplicationDeployment.IsNetworkDeployed)
                                {
                                    var activationUri = ApplicationDeployment.CurrentDeployment.ActivationUri.ToString();
                                    var activationQueryUri = HttpUtility.UrlDecode(ApplicationDeployment.CurrentDeployment.ActivationUri.Query);
                                    var result = activationUri.Remove(activationUri.Length - activationQueryUri.Length).Contains(Configuration.getInstance().URL);

                                    if (result == false) continue;
                                }

                                string nameFinder = processes[i].ProcessName;
                                if (Configuration.GetConfigValue("/configuration/general/maincontainer/@showdebugmsg", false))
                                    MessageBox.Show("multiexecute" + Configuration.GetConfigValue("/configuration/general/maincontainer/@multiexecute", true).ToString());
                                IntPtr procHandler = processes[i].MainWindowHandle;
                                ShowWindow(procHandler, SW_SHOWNORMAL);
                                BringWindowToTop(procHandler);
                                SetForegroundWindow(procHandler);

                                Environment.Exit(-1);
                            }
                        }
                        catch (Exception ex)
                        {
                            LogHandler.LogWriteClient(LogHandler.LogType.Warning, "Access Warning", ex.StackTrace);
                        }
                        
                    }
                }
            }

            DialogResult dr;
            do
            {
                _frmContainer = null;
                Version ver = new Version(Configuration.Instance.Container.Version);
                if (ver.Major >= 2)
                {
                    //    frmContainer = new EESMainMDI.EESMainContainer();
                    //}
                    //else if(ver.Major>1)
                    //{
                    _frmContainer = new EESMainMDI.EESMainContainer();
                }
                else
                {
                    _frmContainer = new EESMainContainerMain();
                }

                //Login 처리 끝내고 왔나??



                //_frmContainer.Activated += new EventHandler(frmContainer_Activated);

                
                //Program._timerVersionCheck.Interval = 10000;
                var istimecheck = Configuration.GetConfigValue("/configuration/general/versioncheck/isuse", false);
                if (istimecheck)
                {
                    var checktime = Configuration.GetConfigValue("/configuration/general/versioncheck/checktime", 0);
                    if (checktime > 0)
                    {
                        Program._timerVersionCheck = new Timer();
                        Program._timerVersionCheck.Tick += new EventHandler(_timerVersionCheck_Tick);

                        Program._timerVersionCheck.Interval = checktime*1000*60; // minutes
                        Program._timerVersionCheck.Start();
                    }
                }

                ////Run version check thread
                //System.Threading.Thread thVersionCheck = new System.Threading.Thread(DoVersionCheck);
                //SetGlobalization(thVersionCheck);
                //thVersionCheck.IsBackground = true;

                //thVersionCheck.SetApartmentState(System.Threading.ApartmentState.STA);
                //thVersionCheck.Start();


                if (GlobalDefinition.SessionData.IsNeedChangePassword)
                {
                    var changePasswordPopup = new ChangePasswordPopUp() { Session = GlobalDefinition.SessionData };

                    changePasswordPopup.InitializePopUp();
                    changePasswordPopup.ShowDialog();

                    //return _changePasswordPopup.DialogResult == DialogResult.OK;
                }

                Application.Run(_frmContainer);
                dr = _frmContainer.DialogResult;
                if (ver.Major < 2 && (_frmContainer.IsDisposed == false || _frmContainer.Disposing == false))
                {
                    _frmContainer.Dispose();
                    Environment.Exit(-1);
                }

                //try
                //{
                //    _frmContainer.Activated -= new EventHandler(frmContainer_Activated);
                //}
                //catch { }


                _frmContainer = null;
            }
            while (dr == DialogResult.OK);
        }

        

        


        /// <summary>
        /// EESMainMDI/EESMainContainer.cs 에도 동일한 코드 존재
        /// 차후 통합 필요
        /// 
        /// 발생한 Thread 에 대한 Globalization 적용
        /// </summary>
        /// <param name="currentThread"></param>
        private static void SetGlobalization(System.Threading.Thread currentThread)
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Set CurrentThread Globalization");
            if (BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.UseGlobalization == false)
            {
                System.Globalization.CultureInfo tmp_ci = new System.Globalization.CultureInfo("en-us");

                tmp_ci.NumberFormat.NumberDecimalSeparator = ".";
                tmp_ci.DateTimeFormat.LongDatePattern = "yyyy MMMM dddd dd";
                tmp_ci.DateTimeFormat.LongTimePattern = "h:mm:ss tt";
                tmp_ci.DateTimeFormat.ShortDatePattern = "yyyy/M/d";
                tmp_ci.DateTimeFormat.ShortTimePattern = "h:mm tt";
                tmp_ci.DateTimeFormat.FullDateTimePattern = "yyyy MMMM dddd dd h:mm:ss tt";

                currentThread.CurrentCulture = tmp_ci;
            }
        }


        private static void SetCustomPassData(string customDefaultApp)
        {
            if (GlobalDefinition.PassData == null)
                GlobalDefinition.PassData = new Dictionary<string, string>();


            if (GlobalDefinition.PassData.ContainsKey("APPLICATION"))
            {
                GlobalDefinition.PassData.Remove("APPLICATION");
            }

            GlobalDefinition.PassData.Add("APPLICATION", customDefaultApp);
        }

        private static Dictionary<string, string> GetCustomPassData()
        {
            GlobalDefinition.PassData = new Dictionary<string, string>();

            try
            {
                if (Configuration.GetConfigValue("/configuration/general/maincontainer/@showdebugmsg", false))
                    MessageBox.Show("03 - 02 : URL : ApplicationDeployment.CurrentDeployment.ActivationUri.Query : " + HttpUtility.UrlDecode(ApplicationDeployment.CurrentDeployment.ActivationUri.Query));

                System.Collections.Specialized.NameValueCollection nameValueCollection = EESUtil.GetQueryStringParameters();

                for (int i = 0; i < nameValueCollection.Count; i++)
                {
                    string sKey = nameValueCollection.GetKey(i);
                    string sValue = nameValueCollection.Get(i);

                    GlobalDefinition.PassData.Add(sKey, sValue);

                    _isLinkRun = true;
                }

            }
            catch (Exception err)
            {
                //if (Configuration.GetConfigValue("/configuration/general/maincontainer/@showdebugmsg", false))
                //MessageBox.Show("06. Init Config - _IsLinkRun 확인용 - IsLinkRun 실패 : " + err.StackTrace.ToString());

            }

            return GlobalDefinition.PassData;
        }


        private static void StartLocalDownload(string absoluteURI,string localDownloadPath,Dictionary<string,string> customPassData)
        {   
            Application.Run(new EESDataManager.StartForm_V3(true,absoluteURI,localDownloadPath,customPassData));
        }

        //private static void SetQueryStringParameters(
        //    ref string host, ref string localPath, 
        //    ref string usingLocalDLL, ref string downloadPath,
        //    ref string absoluteURI,string[] arg)
        //{
        //    if (ApplicationDeployment.IsNetworkDeployed)
        //    {
        //        ////Get Real Info
        //        //NameValueCollection nameValueTable = new NameValueCollection();
        //        //host = Program.GetHost();
        //        //localPath = Program.GetLocalPath();
        //        //absoluteURI = Program.GetAbsoluteURI();
        //        //nameValueTable = Program.GetQueryStringParameters();
        //        //usingLocalDLL = nameValueTable.Get("localdownload");
        //        //downloadPath = @"c:\" + host + localPath + "\\" + "EES";

               
        //        ////For debugging
        //        host = "clienta";
        //        localPath = "/ees/EES.application";
        //        usingLocalDLL = "true";
        //        absoluteURI = @"http://clienta/EES/EES.application?localdownload=true";
        //        downloadPath = @"c:\clienta/ees/EES.application\EES";


        //    }
        //    else
        //    {
        //        absoluteURI = arg[0];
        //        downloadPath = arg[1];
        //    }
        //}

        private static NameValueCollection GetQueryStringParameters()
        {
            NameValueCollection nameValueTable = new NameValueCollection();
            if (ApplicationDeployment.IsNetworkDeployed)
            {
                string queryString = "";

                queryString = ApplicationDeployment.CurrentDeployment.UpdateLocation.Query;
                nameValueTable = HttpUtility.ParseQueryString(queryString);
            }

            return nameValueTable;
        }

        private static string GetHost()
        {
            string host = "";

            if (ApplicationDeployment.IsNetworkDeployed)
            {
                host = ApplicationDeployment.CurrentDeployment.UpdateLocation.Host;
            }

            return host;            
        }

        private static string GetLocalPath()
        {
            string localPath = "";

            if (ApplicationDeployment.IsNetworkDeployed)
            {
                localPath = ApplicationDeployment.CurrentDeployment.UpdateLocation.LocalPath;
                localPath = localPath.Substring(0, localPath.LastIndexOf('/'));
            }

            return localPath;         
        }

        

        private static string GetAbsoluteURI()
        {
            string absoluteURI = "";

            if (ApplicationDeployment.IsNetworkDeployed)
            {
                absoluteURI = ApplicationDeployment.CurrentDeployment.UpdateLocation.AbsoluteUri;
            }

            return absoluteURI;         
        }


        private static void DoVersionCheck()
        {
           
        }




        static void _timerVersionCheck_Tick(object sender, EventArgs e)
        {
            string sCurrentEESVersion = "";

            //throw new NotImplementedException();
            if (_cw == null) {
                _cw = new BISTel.PeakPerformance.Client.FacadeCallWS.CommonWebService.CommonWebService();
            }

            try
            {
                sCurrentEESVersion = _cw.GetEESCurrentVersion();

                if (GlobalDefinition.EESVersion != null
                    && GlobalDefinition.EESVersion.Trim().Length == 0
                    && sCurrentEESVersion.Trim().Length > 0)
                {
                    GlobalDefinition.EESVersion = sCurrentEESVersion;
                }
                else
                {
                    if (sCurrentEESVersion != null
                        && GlobalDefinition.EESVersion.Trim().Equals(sCurrentEESVersion.Trim()))
                    {
                        // Nothing..
                    }
                    else if (sCurrentEESVersion != null && sCurrentEESVersion.Trim().Length > 0)
                    {
                        if (Program._isVersionAlerted == false)
                        {
                            ////Popup Version Alert Window
                            //Program._isVersionAlerted = true;
                            //Program._versionAlert = new VersionAlertPopup();
                            //Program._versionAlert.OnclosedEvent -= new VersionAlertPopup.OnClosedEventHandler(_versionAlert_OnclosedEvent);
                            //Program._versionAlert.OnclosedEvent += new VersionAlertPopup.OnClosedEventHandler(_versionAlert_OnclosedEvent);
                            //Program._versionAlert.Show();
                            ////increase alert count;
                            _timerVersionCheck.Stop();
                            if (((EESMainMDI.EESMainContainer)_frmContainer).ShowVersionAlert(
                                sCurrentEESVersion, GlobalDefinition.EESVersion))
                            {
                                _timerVersionCheck.Start();
                            }
                        }
                        else
                        {
                            //just increase alert count;
                        }
                    }
                }
            }
            catch (Exception err)
            {

            }            
        }


        private static void _versionAlert_OnclosedEvent()
        {
            Program._isVersionAlerted = false;
        }

        private static void DoAppInitialize()
        {
            int i = 0;
            int count = 0;

            string dll = "";
            string className = "";
            string key = "";
            string appName = "";
            string dllFullName = "";

            count = Configuration.Instance.ApplicationInfos.Count;

            Configuration_ApplicationInfo configAPP = null;

            object instance = null;

            Panel pnlBase = new Panel();

            for (i = 0; i < count; i++)
            {
                try
                {
                    configAPP = new Configuration_ApplicationInfo();

                    key = (string)Configuration.Instance.ApplicationInfos.GetKey(i);
                    configAPP = (Configuration_ApplicationInfo)Configuration.Instance.ApplicationInfos[key];

                    appName = configAPP.Name;
                    dll = configAPP.DLL;
                    className = configAPP.ClassName;
                    
                    dllFullName = String.Format("{0}/{1}", Configuration.Instance.URL, dll);

                    if (dll.Length > 0 && className.Length > 0 && dllFullName.Length > 0 )
                    {
                        instance = EESUtil.CreateInstance(dllFullName, className);

                        LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "CONTAINER", "START APP INIT - APP[" + appName + "] DLL[" + dll + "]");
                        IConnection iConn = (IConnection)instance;
                        iConn.MakeSession();
                        //iConn.GenerateDummyPage(dllFullName, pnlBase);
                        LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "CONTAINER", "END APP INIT - APP[" + appName + "] DLL[" + dll + "]");
                    }
                }
                catch (Exception err)
                {
                    LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "CONTAINER", String.Format("{0}/{1}<{2}", Configuration.Instance.URL, dll, className) + " :: " + err.ToString());
                }
            }
        }

        private static void WritePassParameter()
        {

            try
            {
                string slogFileFullName = Environment.GetEnvironmentVariable("APPDATA") + "\\" + "passdata";



                // This text is added only once to the file.
                if (File.Exists(slogFileFullName))
                {
                    FileInfo fi = new FileInfo(slogFileFullName);
                    fi.Delete();

                }
                // Create a file to write to.
                using (StreamWriter sw = File.CreateText(slogFileFullName))
                {
                    foreach (KeyValuePair<string, string> keyvalue in GlobalDefinition.PassData)
                    {
                        sw.WriteLine(keyvalue.Key + "\t" + keyvalue.Value);
                    }
                }


            }
            catch (Exception err)
            {
                throw err;
            }
        }
        static private bool GetPassParameter()
        {

            try
            {

                string slogFileFullName = Environment.GetEnvironmentVariable("APPDATA") + "\\" + "passdata";



                // This text is added only once to the file.
                if (File.Exists(slogFileFullName))
                {
                    DateTime dtCreateTime = File.GetCreationTime(slogFileFullName);

                    if (DateTime.Now.Subtract(dtCreateTime).TotalSeconds < 120)
                    {

                        GlobalDefinition.PassData.Clear();

                        // Create a file to write to.
                        using (StreamReader sr = File.OpenText(slogFileFullName))
                        {
                            String line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                string[] sData = line.Split('\t');
                                if (sData.Length == 2)
                                {
                                    GlobalDefinition.PassData.Add(sData[0], sData[1]);
                                }
                            }
                        }
                    }

                    FileInfo fi = new FileInfo(slogFileFullName);
                    fi.Delete();
                    if (GlobalDefinition.PassData.Count == 0)
                    {
                        return false;
                    }
                }
                else
                    return false;
                return true;

            }
            catch (Exception err)
            {
                throw err;
            }
        }

        static void frmContainer_Activated(object sender, EventArgs e)
        {
            if (GlobalDefinition.SessionData != null && GlobalDefinition.SessionData.UserId.Length > 0)
            {
                GetPassParameter();
                if (_frmContainer != null && _frmContainer is EESMainMDI.EESMainContainer && GlobalDefinition.PassData != null && GlobalDefinition.PassData.Count > 0)
                {
                    if (_isRunning == false)
                    {
                        _isRunning = true;
                        ((EESMainMDI.EESMainContainer)_frmContainer).LoadFirstPage();//.LoadLinkPage();  // 초기 로딩 중복 방지용도.
                        GlobalDefinition.PassData.Clear();
                        _isRunning = false;
                    }
                }
            }

        }



        static public void InitializeLocalConfiguration(string url, string downloadPath)
        {
            string configUrl = "";
            string configPath = "";

            try
            {
                if (url.Length > 0)
                    Definition._URL = url;
                else
                    Definition._URL = "http://localhost/ees";

                if (downloadPath.Length > 0)
                    Definition._DownloadPath = downloadPath;
                else
                    Definition._DownloadPath = @"C:\ManifestFileCheck\EES";


                LogHandler.DisplayDebug = Definition.isDevelopExecute();

                Configuration.Instance.WebServiceURL = url;
                Configuration.Instance.URL = Definition._DownloadPath;
                Configuration.Instance.DownloadPath = Definition._DownloadPath;

                configUrl = Definition._URL + String.Format("/{0}/{1}", EESConstants.CONFIGURATION_FILE_WEBPATH, EESConstants.CONFIGURATION_FILE);
                configPath = Definition._DownloadPath + String.Format("\\{0}\\{1}", EESConstants.CONFIGURATION_FILE_WEBPATH, EESConstants.CONFIGURATION_FILE);


                //Configuration.Instance.ConfigrationURL = configPath;
                Configuration.Instance.ConfigurationLocalURL = configPath;

            }
            catch (Exception err)
            {
                MessageBox.Show(string.Format("Configuration Init Error\r\nWeb Url = {0}\r\nConfiguration Path = {1}\r\nError Message = {2}", Definition._URL, configUrl, err.Message));
            }
        }

        static public void InitializeConfiguration(string url)
        {
            //MessageBox.Show("01. Init Config - _IsLinkRun 확인용 - InitializeConfiguration: " + url);
            string configUrl = "";
            try
            {
                if (url.Length > 0)
                    Definition._URL = url;
                else
                    Definition._URL = "http://localhost/ees";
                LogHandler.DisplayDebug = Definition.isDevelopExecute();

                //MessageBox.Show("02. Init Config - _IsLinkRun 확인용 - Clickonce check");

                //외부 Data입력 실행시 Data 형태
                //GlobalDefinition.PassData.Add("USERID", "SA");
                //GlobalDefinition.PassData.Add("PASSWORD", "MQ==");
                //GlobalDefinition.PassData.Add("QUERYXML", "<ees_querystring><page_info><func>TRACE_DATA</func><dll>eFDC/BISTel.eFDC.Page.dll</dll><class>BISTel.eFDC.Page.View.TraceDataViewPage</class><page>TraceDataViewPUC</page><pageTitle>TraceData</pageTitle><page_type>link</page_type></page_info><request><EQP_ID><value>vFAB_EQ_02</value></EQP_ID><MODULE_ID><value>vFAB_SITE/vFAB_FAB/vFAB_LINE/AREA1:vFAB_EQ_02</value></MODULE_ID><DCP_ID><value>vFAB_EQ_02_DCP</value></DCP_ID><RECIPE_ID><value>2798</value></RECIPE_ID><STEP_ID><value></value></STEP_ID><PARAM_ALIAS><value>DATA_QUALITY_1</value></PARAM_ALIAS><LOT_ID><value>LOT000000020000</value></LOT_ID><TRACE_DATE><value>2009-09-10 10:59:00</value></TRACE_DATE></request></ees_querystring>");

                //GlobalDefinition.PassData.Add("APPLICATION","EFDC");
                if (ApplicationDeployment.IsNetworkDeployed && ApplicationDeployment.CurrentDeployment != null)
                {
                    //MessageBox.Show("03. Init Config - _IsLinkRun 확인용 - Clickonce check 후 진입");

                    string uri = ApplicationDeployment.CurrentDeployment.UpdateLocation.AbsoluteUri;

                    //
                    Definition._URL = uri.Substring(0, uri.LastIndexOf('/'));
                    Configuration.Instance.URL = Definition._URL;
                    configUrl = Definition._URL + String.Format("/{0}/{1}", EESConstants.CONFIGURATION_FILE_WEBPATH, EESConstants.CONFIGURATION_FILE);
                    Configuration.Instance.ConfigrationURL = configUrl;

                    if (Configuration.GetConfigValue("/configuration/general/maincontainer/@showdebugmsg", false))
                        MessageBox.Show("03 - 01 : URL : ApplicationDeployment.CurrentDeployment.UpdateLocation.AbsoluteUri : " + ApplicationDeployment.CurrentDeployment.UpdateLocation.AbsoluteUri);

                    GlobalDefinition.PassData = new Dictionary<string, string>();
                    try
                    {
                        if (Configuration.GetConfigValue("/configuration/general/maincontainer/@showdebugmsg", false))
                            MessageBox.Show("03 - 02 : URL : ApplicationDeployment.CurrentDeployment.ActivationUri.Query : " + HttpUtility.UrlDecode(ApplicationDeployment.CurrentDeployment.ActivationUri.Query));

                        System.Collections.Specialized.NameValueCollection nameValueCollection = EESUtil.GetQueryStringParameters();

                        for (var i = 0; i < nameValueCollection.Count; i++)
                        {
                            var sKey = nameValueCollection.GetKey(i);
                            var sValue = nameValueCollection.Get(i);

                            GlobalDefinition.PassData.Add(sKey, sValue);

                            if (Configuration.GetConfigValue("/configuration/general/componentcondition/@isuse", false))
                            {
                                ComponentCondition.GetInstance().Set(sKey, sValue, sValue); // component condition
                                ComponentCondition.GetInstance().MailCondition = ApplicationDeployment.CurrentDeployment.ActivationUri.Query;
                            }

                            _isLinkRun = true;
                        }

                    }
                    catch (Exception err)
                    {
                        //if (Configuration.GetConfigValue("/configuration/general/maincontainer/@showdebugmsg", false))
                        //MessageBox.Show("06. Init Config - _IsLinkRun 확인용 - IsLinkRun 실패 : " + err.StackTrace.ToString());

                    }

                    // deployment version - login Page View
                    GlobalDefinition.ECOMMONVersion = ApplicationDeployment.CurrentDeployment.CurrentVersion.Major.ToString()
                        + "." + ApplicationDeployment.CurrentDeployment.CurrentVersion.Minor.ToString()
                        + "." + ApplicationDeployment.CurrentDeployment.CurrentVersion.Build.ToString()
                        + "." + ApplicationDeployment.CurrentDeployment.CurrentVersion.MinorRevision.ToString();
                }

                Configuration.Instance.URL = Definition._URL;
                configUrl = Definition._URL + String.Format("/{0}/{1}", EESConstants.CONFIGURATION_FILE_WEBPATH, EESConstants.CONFIGURATION_FILE);
                Configuration.Instance.ConfigrationURL = configUrl;
            }
            catch (Exception err)
            {
                MessageBox.Show(string.Format("Configuration Init Error\r\nWeb Url = {0}\r\nConfiguration Path = {1}\r\nError Message = {2}", Definition._URL, configUrl, err.Message));
            }
        }

        static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            const string sCaption = "User Interface Layer Exception";
            string sLogMessage = e.Exception.Message + Environment.NewLine + e.Exception.StackTrace;

            MessageBox.Show(sLogMessage, sCaption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        class AutoClosingMessageBox
        {
            //c# 자체에선 할려면 메세지 박스를 상속하는 윈폼을 하나 만들어서 
            //추가 기능을 showtime과 비슷한 식으로 추가해야된다.
            //프로그램이 더 무거워 짐을 우려해 user32 winapi를 사용하여 처리한다.
            //코드 조금만 고치면 C++ 에서도 사용가능하다.

            [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
            static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
            [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
            static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);

            System.Threading.Timer _timeoutTimer; //쓰레드 타이머
            string _caption;

            const int WM_CLOSE = 0x0010; //close 명령 

            AutoClosingMessageBox(string text, string caption, int timeout)
            {
                _caption = caption;
                _timeoutTimer = new System.Threading.Timer(OnTimerElapsed,
                    null, timeout, System.Threading.Timeout.Infinite);
                MessageBox.Show(text, caption);
            }

            //생성자 함수
            public static void Show(string text, string caption, int timeout)
            {
                new AutoClosingMessageBox(text, caption, timeout);
            }

            //시간이 다되면 close 메세지를 보냄
            void OnTimerElapsed(object state)
            {
                IntPtr mbWnd = FindWindow(null, _caption);
                if (mbWnd != IntPtr.Zero)
                    SendMessage(mbWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                _timeoutTimer.Dispose();
                Environment.Exit(0);
            }
        }
    }
}