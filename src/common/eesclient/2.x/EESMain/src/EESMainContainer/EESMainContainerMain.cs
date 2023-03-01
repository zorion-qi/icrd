using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Net;
using System.IO;
using System.Collections;
using System.Reflection;

using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.DataHandler;
using BISTel.PeakPerformance.Client.UserAuthorityHandler;
using Microsoft.Win32;
using System.Collections.Specialized;
using System.Web;
using System.Deployment.Application;
using System.Security.Permissions;
using System.Xml.XPath;

namespace EESMainContainer
{
    public partial class EESMainContainerMain : Form
    {

        #region Field

        private BISTel.PeakPerformance.Client.CommonLibrary.LinkedList _SolutionMenu = new  LinkedList();

        private SkinHandler _SkinHandler = new SkinHandler();

        private SortedList<string, ArrayList> _DllClassAndFunction = new SortedList<string, ArrayList>();

        private bool mouseDown = false;

        private string _DefaultSolution = "HOME";
        private string _sLoginRawID = "";

        private string _sUserRawID = "";

        #endregion

        public EESMainContainerMain()
        {
            InitializeComponent();
//            GetURL();

            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Constructor - start");

            this.Text = BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.Container.Title;

            SetGlobalization();

            backgroundWorker1.RunWorkerAsync();
            if (Definition._SessionData == null )
            {
// LogIn
                LogIn login = new LogIn();
                if (login.ShowDialog() != DialogResult.OK)
                {
                    Environment.Exit(-1);
                }
//
            }

            if (Definition._SessionData != null)
            {
                GlobalDefinition.SessionData = Definition._SessionData;
                _sUserRawID = Definition._SessionData.UserRawID;
            }

            SaveLoginOut(true);
            mnuToolBar.Size = new Size(220, 499);

            btabMain.TabPageRemoveClick += new BISTel.PeakPerformance.Client.BISTelControl.BTabControl.TabPageRemoveEventHandler(btabMain_TabPageRemoveClick);

            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Constructor - end");
        }

        private void SetGlobalization()
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Set Globalization");
            if (BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.UseGlobalization == false)
            {
                System.Globalization.CultureInfo tmp_ci = new System.Globalization.CultureInfo("en-us");

                tmp_ci.NumberFormat.NumberDecimalSeparator = ".";
                tmp_ci.DateTimeFormat.LongDatePattern = "yyyy MMMM dddd dd";
                tmp_ci.DateTimeFormat.LongTimePattern = "h:mm:ss tt";
                tmp_ci.DateTimeFormat.ShortDatePattern = "yyyy/M/d";
                tmp_ci.DateTimeFormat.ShortTimePattern = "h:mm tt";
                tmp_ci.DateTimeFormat.FullDateTimePattern = "yyyy MMMM dddd dd h:mm:ss tt";

                System.Threading.Thread.CurrentThread.CurrentCulture = tmp_ci;
            }
        }

        #region Event

        private void EESMainContainerMain_Load(object sender, EventArgs e)
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Load Event - start");
            ImageSelection();

            WindowResizeAction();

            mnuToolBar.SetUser(Definition._SessionData.UserName);
            mnuToolBar.AreaComboChange += new MenuToolbar.AreaComboChangeDelegate(mnuToolBar_AreaComboChange);

#region queryString

            string mainMenuName = null;
            string menuName = null;
            string funcName = null; //            funcName = "CUSTOM_CONTEXT";

            NameValueCollection GetQuerySP = GetQueryStringParameters();

            if (GetQuerySP.Count != 0)
            {
                foreach (string s in GetQuerySP.AllKeys)
                {
                    if ("func" == s.ToLower())
                    {
                        funcName = GetQuerySP.Get(s).ToUpper();
                    }
                }
            }

            LinkedList path = new LinkedList();

            GlobalDefinition.IsDeveloping = true;
            if (GlobalDefinition.IsDeveloping == true)
                path = LoadMenu(Definition._SessionData.Area, funcName);
            else
                LoadMenuOld(Definition._SessionData.Area);

            if (!String.IsNullOrEmpty(funcName))
            {
                _DefaultSolution = path["appName"].ToString();
                mainMenuName = path["mainMenuName"].ToString();
                menuName = path["menuName"].ToString();
            }
#endregion
            LoadSkin();

            rpAlign.ShowAlign();

            MakeLeftMenu(_DefaultSolution);

            btabMain.TabPageClose = true;

            if (!(Definition.isDevelopExecute() && Definition.DevelopTimeShowLogin == false))
            {
                if (mnuToolBar.FirstMenuName.Length > 0 )
                {
                    timer1.Enabled = true;
                }
            }
// 2009/07/17
//            SaveLoginOut(true);

            MyMenuSetting();

            mnuToolBar.SetComboData("SELECT NAME,CODE FROM CODE_MST_PP WHERE CATEGORY='R2R_AREA' ", "NAME", "CODE");

            //Modify by mitchell 2008/06/09
            mnuToolBar.SetDefaultArea(Definition._SessionData.Area);

            mnuToolBar.PixFix = false;

            ControlHandler.getInstance().SetControlStyle(bConditionPanel1);
#region -------- MenuClick Event Use ----------------
            if (!string.IsNullOrEmpty(mainMenuName) && !String.IsNullOrEmpty(menuName))
                this.mnuToolBar_MenuClick(sender, mainMenuName, menuName);
#endregion
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Load Event - end");

        }
#region -------- Get QueryStringParameters() --------
        public static NameValueCollection GetQueryStringParameters()
        {
            NameValueCollection nameValueTable = new NameValueCollection();

            if (ApplicationDeployment.IsNetworkDeployed)    // if (true)
            {
                if (null != ApplicationDeployment.CurrentDeployment.ActivationUri)  // if (true)
                {
                    string queryString = ApplicationDeployment.CurrentDeployment.ActivationUri.Query; // string queryString = "?funcName=REPORT_GENERAL_SCHEDULE";
                    nameValueTable = HttpUtility.ParseQueryString(queryString);
                }
            }
            return nameValueTable;
        }
#endregion

        private void ImageSelection()
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Load logo image...");
            try
            {
                if (File.Exists(Application.StartupPath + "\\" + EESConstants.LOGO_ICON) == false)
                {
                    WebClient wc = new WebClient();
                    wc.DownloadFile(BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.SkinPath + "0_0 Logo/" + EESConstants.LOGO_ICON, Application.StartupPath + "\\" + EESConstants.LOGO_ICON);
                }
                Icon = new Icon(Application.StartupPath + "\\" + EESConstants.LOGO_ICON);
            }
            catch (Exception ex)
            {
                MessageBox.Show("File Not Found(Logo Image)\r\n\rn" + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void EESMainContainerMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            //++LogOut Hit Save
            SaveLoginOut(false);
            DisposePage();
            Environment.Exit(-1);
        }

        private void mnuToolBar_LogOutClick(object sender)
        {
            //++LogOut Hit Save
            SaveLoginOut(false);
            DisposePage();
            Environment.Exit(-1);
        }

        private void DisposePage()
        {
            foreach (TabPage tp in btabMain.TabPages)
            {
                if (tp.Controls.Count <= 0) continue;
                try
                {
                    Control control = tp.Controls[0];
                    control.Dispose();
                }
                catch (Exception ex)
                {
                    EESUtil.DebugLog("EESMainContainerMain", "DisposePage", ex);
                }
            } 
        }

        private void mnuToolBar_AreaComboChange(object sender, string text)
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "", "Area Change");
            string sPrevApp = _DefaultSolution;
            LoadMenu(text,null);
            LoadSkin();
            rpAlign.ShowAlign();
            MakeLeftMenu(sPrevApp);
            _DefaultSolution = sPrevApp;

            ComboBox cb = (ComboBox)sender;

            Definition._SessionData.SelectedArea = cb.Text;
            if (cb.SelectedValue != null )
                Definition._SessionData.SelectedAreaRawID = cb.SelectedValue.ToString();
        }


        #region Window Form Docking

        private void btabMain_MouseDown(object sender, MouseEventArgs e)
        {
            //this.DoDragDrop(btabMain.SelectedTab, DragDropEffects.All);
            mouseDown = true;


        }

        private void btabMain_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseDown && e.Button == MouseButtons.Left)
            {
                if (btabMain.IsClickedClose)
                    return;

                Rectangle rec = btabMain.RectangleToScreen(new Rectangle(0, 27, btabMain.Width, btabMain.Height - 27));

                if (rec.Contains(new Point(MousePosition.X, MousePosition.Y)))
                {
                    Cursor = Cursors.Hand;

                }

            }
            else
            {
                mouseDown = false;
            }
        }

        private void btabMain_MouseUp(object sender, MouseEventArgs e)
        {
            if (mouseDown)
            {
                if (btabMain.IsClickedClose)
                    return;

                Rectangle rec = btabMain.RectangleToScreen(new Rectangle(0, 27, btabMain.Width, btabMain.Height - 27));

                if (rec.Contains(new Point(MousePosition.X, MousePosition.Y)))
                {
                    Cursor = Cursors.Default;
                    TabPage tp = btabMain.SelectedTab;

                    //Form form = new Form();
                    //form.Controls.Add(tp.Controls[0]);
                    //form.Show();
                    PageForm form = new PageForm();
                    btabMain.TabPages.Remove(tp);
                    form.Width = btabMain.Width;
                    form.Height = btabMain.Height;
                    form.Activate();
                    form.TopMost = false;
                    form.Owner = this;
                    form.SmartClientSubmitPagePopup += new PageForm.SmartClientSubmitPopup(form_SmartClientSubmitPagePopup);
                    form.ShowForm(tp.Controls[0], tp.Text, tp.ImageKey, imageList1.Images[tp.ImageKey]);
                    form.DockingClick += new EventHandler(form_DockingClick);
                }

            }
        }


        private void form_DockingClick(object sender, EventArgs e)
        {
            PageForm form = (PageForm)sender;
            TabPage tp = new TabPage();
            tp.Text = form.GetTitle();
            btabMain.TabPages.Add(tp);
            tp.Controls.Add(form.GetPage());
            tp.ImageKey = form.GetAppName();
            btabMain.TabPages[btabMain.TabPages.Count - 1].Tag = form.GetAppName();
            btabMain.SelectedIndex = btabMain.TabPages.Count - 1;
            btabMain.TabPages[btabMain.TabPages.Count - 1].BackColor = Color.White;

            form.Close();
        }

        private void btabMain_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        #endregion

        #region MenuClick Action

        private void App_Click(object sender, EventArgs e)
        {
            if (sender is RollPictureBox)
            {
                RollPictureBox rp = (RollPictureBox)sender;

                if (rp.Name == "rpHILMS")
                {
                    try
                    {
                        string url = BISTel.PeakPerformance.Client.CommonLibrary.Configuration.getInstance().URL;

                        System.Diagnostics.Process process = new System.Diagnostics.Process();
                        process.StartInfo.FileName = url + "/LogSheet/LogSheet.application";
                        process.StartInfo.CreateNoWindow = true;
                        process.Start();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                else
                {
                    MakeLeftMenu(rp.Name.Substring(2));
                    _DefaultSolution = rp.Name.Substring(2);
                }
            }
            else
            {
                MakeLeftMenu("HOME");
                _DefaultSolution = "HOME";
            }
        }

        private void mnuToolBar_MenuClick(object sender, string menuName, string function)
        {
            //Function function = _SolutionMenu.Functions[mnuToolBar.AppName.ToUpper()].GetFunctionByName(name);
            //MessageBox.Show(function.URL);
            //MessageBox.Show(mnuToolBar.AppName.ToUpper() + " " + menuName + " " + function);
            CallPage(mnuToolBar.AppName.ToUpper(), menuName, function);
        }
        private void mnuToolBar_MenuDoubleClick(object sender, string menuName, string function)
        {
            //Function function = _SolutionMenu.Functions[mnuToolBar.AppName.ToUpper()].GetFunctionByName(name);
            //MessageBox.Show(function.URL);
            CallPage(mnuToolBar.AppName.ToUpper(), menuName, function,true);
        }


        #region MyMenu관련

        //private void appIcons1_ClickMenuImage(object sender, string menuName)
        //{
        //    MessageBox.Show(menuName);
        //}


        private void myMnuToolBar_ClickMenuImage(object sender, string appName, string menuName)
        {
            CallPage(appName, "", menuName);
        }


        private void myMnuToolBar_ClickConfig(object sender, string appName)
        {

            MyMenuSetting form = new MyMenuSetting();

            form.ShowForm(Definition._SessionData.GetXml(), Definition._URL, Definition._Port, _SolutionMenu, _SkinHandler, appName);
            if (Configurations.MainDefinition._DataPass.Count > 0)
                MyMenuSetting();

        }


        #endregion

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    PageForm form = new PageForm();
        //    form.Show();
        //}

        #endregion

        private void picEES_MouseHover(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void picEES_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        /// <summary>
        /// Background로 모든 Application Form을 Loading 하여 속도 향상 시키고자 만듬.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Background - Start");

            SpeedLoader form = new SpeedLoader();
            for (int i = 0; i < _SolutionMenu.Count; i++)
            {

                try
                {
                    Functions functions = ((Solution)_SolutionMenu.GetValue(i)).Functions;

                    if (functions.Count > 0)
                    {
                        Function functionMenu = functions[0];
                        if (functionMenu.Functions.Count > 0)
                            if (functionMenu.Functions.Count > 0)
                            {
                                Function function = functionMenu.Functions[0];

                                string sLoc = String.Format("{0}/{1}", Definition._URL, function.DLL);
                                Assembly frmAssembly = Assembly.LoadFrom(sLoc);
                                Type frmType = frmAssembly.GetType(function.ClassName);
                                BasePageUCtrl uc = (BasePageUCtrl)frmAssembly.CreateInstance(frmType.FullName);

                                uc.URL = Definition._URL;

                                form.Controls.Add(uc);
                                uc.Dock = DockStyle.Fill;
                                Console.WriteLine(sLoc);
                            }
                    }
                }
                catch (Exception err)
                { Console.WriteLine(err.Message); }
                System.Threading.Thread.Sleep(500);
            }
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Background - End");
        }


        private void rpAlign_SizeChanged(object sender, EventArgs e)
        {
            rpAlign.ShowAlign();
        }

        private void form_SmartClientSubmitPagePopup(BasePageUCtrl uc)
        {
            ChildShow(uc);
        }

        private void uc_SmartClientSubmitPage()
        {
            BasePageUCtrl control = (BasePageUCtrl)btabMain.SelectedTab.Controls[0];

            ChildShow(control);
        }

        private void ChildShow(BasePageUCtrl control)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(control.QueryXML);

            string strJDLLName = xmlDoc.SelectSingleNode("/ees_querystring/page_info").ChildNodes.Item(0).InnerText;
            string strJClassName = xmlDoc.SelectSingleNode("/ees_querystring/page_info").ChildNodes.Item(1).InnerText;
            string strJPageName = xmlDoc.SelectSingleNode("/ees_querystring/page_info").ChildNodes.Item(2).InnerText;
            string strJTitle = xmlDoc.SelectSingleNode("/ees_querystring/page_info").ChildNodes.Item(3).InnerText;
            string strJPageType = xmlDoc.SelectSingleNode("/ees_querystring/page_info").ChildNodes.Item(4).InnerText;


            if (_DllClassAndFunction.ContainsKey(strJDLLName.ToUpper() + "_" + strJClassName.ToUpper()))
            {

                ArrayList arrData = _DllClassAndFunction[strJDLLName.ToUpper() + "_" + strJClassName.ToUpper()];

                string sAPPName = (string)arrData[0];
                string sMenuName = (string)arrData[1];
                string sFunctionName = (string)arrData[2];

                CallPage(sAPPName, sMenuName, sFunctionName, control.QueryXML, false);
            }
        }

        #endregion

        #region Util

// Keep for Logout
// SaveLoginOut Position
//
        private void SaveLoginOut(bool isLogIn)
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Save log " + (isLogIn ? "log-in..." : "log-out..."));

            IPHostEntry ipEntry = Dns.GetHostByName(Dns.GetHostName());
            IPAddress[] addr = ipEntry.AddressList;

            string ip = "";
            if (addr.Length > 0)
                ip = addr[0].ToString();

            if (Definition._SessionData != null)
            {
                try
                {
                    //++Login Hit Save
                    BISTel.PeakPerformance.Client.FacadeCallWS.CommonWebService.CommonWebService cw = new WebServiceController<BISTel.PeakPerformance.Client.FacadeCallWS.CommonWebService.CommonWebService>().Create();

                    if(isLogIn)
                        _sLoginRawID = cw.SaveLoginOut(Definition._ApplicationName, _sUserRawID, isLogIn, "",ip);
                    else
                        cw.SaveLoginOut(Definition._ApplicationName, _sUserRawID, isLogIn, _sLoginRawID,"");
                }
                catch (Exception err)
                {
                    MessageBox.Show(err.Message);
                }
            }
        }

        private void SaveAccessFunction(string sMenuName)
        {
            //++Page Hit Save
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "PAGE", "Save access page count");
            try
            {
                //CommonWebService.CommonWebService _ws = new CommonWebService.CommonWebService();
                BISTel.PeakPerformance.Client.FacadeCallWS.CommonWebService.CommonWebService _ws = new WebServiceController<BISTel.PeakPerformance.Client.FacadeCallWS.CommonWebService.CommonWebService>().Create();
                _ws.SaveAccessFunction(Definition._ApplicationName, sMenuName, Definition._SessionData.UserRawID,_sLoginRawID);
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

//  [2009/07/14] move to Program.cs
//  GetUrl position
//

        private void ReceivedSessionData()
        {
            string sSessionInfo = GetKeyValue(@"SOFTWARE\BISTel\TEMP", "SMART", "");

            if (sSessionInfo.Length > 0)
            {
                Definition._SessionData = new SessionData();
                Definition._SessionData.SetXml(sSessionInfo);

                SetKeyValue(@"SOFTWARE\BISTel\TEMP", "SMART", "");
            }
        }
        
        private void WindowResizeAction()
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Load frame image...");
            WindowFormUtil util = new WindowFormUtil();
            //util.TopControls.Add(picFrame_Top_Middle);
            util.TopLeftControl.Add(picFrame_Top_Left);
            util.TopLeftControl.Add(picFrame_Left_Top);
            util.TopRightControls.Add(picFrame_Top_Right);
            util.TopRightControls.Add(picFrame_Right_Top);


            util.LeftControls.Add(picFrame_Left_Middle);
            util.RightControls.Add(picFrame_Right_Middle);

            util.BottomLeftControl.Add(picFrame_Left_Bottom);
            util.BottomLeftControl.Add(picFrame_Bottom_Left);

            util.BottomControls.Add(picFrame_Bottom_Middle);

            util.BottomRightControls.Add(picFrame_Bottom_Right);
            util.BottomRightControls.Add(picFrame_Right_Bottom);

            util.MoveControls.Add(picFrame_Top_Middle);

            util.SetButtonControl(rpMinimize, rpNormal, rpMaxium, rpClose);

            util.Form = this;
            //string windowstate =
            //    BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.GeneralExtions.ContainsKey(
            //        "windowstate")
            //        ? BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.GeneralExtions["windowstate"]
            //        : string.Empty;
            //if (string.IsNullOrEmpty(windowstate) || !windowstate.ToLower().Equals("normal"))
                //util.WindowState = FormWindowState.Maximized;
            if (Configuration.Instance.Container.WindowState != FormWindowState.Normal)
                util.WindowState = FormWindowState.Maximized;
            util.Running();
        }

        private void LoadSkin()
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Load skin image...");
            #region Skin Load

            LoadApplicationMenuControl();

            if(BISTel.PeakPerformance.Client.CommonLibrary.Configuration.getInstance().CustomConfig("r2r") != null && BISTel.PeakPerformance.Client.CommonLibrary.Configuration.getInstance().CustomConfig("r2r").ToLower() == "true")
                _SkinHandler.Path = Definition._URL + "/images/skin2";
            else
                _SkinHandler.Path = Definition._URL + "/images/skin2";

            _SkinHandler.SetLeftArea(mnuToolBar);
            _SkinHandler.SetRightArea(dynamicConditionbar1);
            _SkinHandler.SetMainTabPage(btabMain);
            _SkinHandler.SetTopApplicationMenu(rpAlign);
            _SkinHandler.SetTopArea(picEES,  rpMinimize, rpMaxium, rpNormal, rpClose);
            _SkinHandler.SetWindowFrame(picFrame_Top_Left,picFrame_Top_Middle,picFrame_Top_Right,picFrame_Left_Top,picFrame_Left_Middle,picFrame_Left_Bottom,picFrame_Right_Top,picFrame_Right_Middle,picFrame_Right_Bottom,picFrame_Bottom_Left,picFrame_Bottom_Middle,picFrame_Bottom_Right);
            _SkinHandler.SetTabApplicationImageList(rpAlign, imageList1);
            #endregion
        }

        private void LoadApplicationMenuControl()
        {
            int iCount = rpAlign.Controls.Count-1;
            for(int i=0;i<rpAlign.Controls.Count;i++)
            {
                RollPictureBox rp = (RollPictureBox) rpAlign.Controls[iCount - i];
                rp.Click -= new EventHandler(App_Click);
                rpAlign.Controls[iCount - i].Dispose();
            }
            rpAlign.Controls.Clear();


            for (int i = 0; i < _SolutionMenu.Count; i++)
            {
                Solution solution =(Solution) _SolutionMenu.GetValue(i);
                if(solution.Visible)
                {
                    if (_SolutionMenu.GetKey(i).ToString().ToUpper() != "HOME")
                    {
                        RollPictureBox rp = new RollPictureBox();
                        rp.Name = "rp" + _SolutionMenu.GetKey(i);
                        rp.Left = i * 10;
                        rp.Click += new EventHandler(App_Click);
                        rpAlign.Controls.Add(rp);
                    }
                }
            }
        }


        #region Menu
        private LinkedList LoadMenu(string area, string funcName)
        {
            LinkedList retvalue = new LinkedList();

            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Load menu....");

            _SolutionMenu.Clear();
            UserAuthorityHandler userAuthority = new UserAuthorityHandler("DEFAULT");

            XmlDocument doc = this.LoadXmlDocument("mainmenuitem.xml");
            XmlNodeList xmlNodeList = doc.SelectNodes("/service/solution");

            //Solution
            for (int i = 0; i < xmlNodeList.Count; i++)
            {
                XmlNode xmlNode = xmlNodeList[i];
                Solution solution = MakeSolutionByXmlNode(xmlNode);

                XmlDocument xdocSolution = LoadXmlDocument(String.Format("{0}MenuItem.xml", solution.Name));
                if (xdocSolution == null) continue;

                _SolutionMenu.Add(solution.Name, solution);
                XmlNodeList xmlNodeListOfSol = xdocSolution.SelectNodes("/menus/menu");
                if (xmlNodeListOfSol == null || xmlNodeListOfSol.Count <= 0) continue;

                Function funcTopMenu = null;
                for (int indexMenu = 0, menuCount = xmlNodeListOfSol.Count; indexMenu < menuCount; indexMenu++)
                {
                    XmlNode xnMenu = xmlNodeListOfSol[indexMenu];
                    funcTopMenu = MakeFunctionByXmlNode(xnMenu);
                    solution.Functions.Add(funcTopMenu);
                    funcTopMenu.Visible = false;

                    for (int index = 0, itemCount = xnMenu.ChildNodes.Count; index < itemCount; index++)
                    {
                        XmlNode xnItem = xnMenu.ChildNodes[index];
                        Function funcItem = this.MakeFunctionOfItemByXmlNode(xnItem);
                        if (funcItem == null) continue;
#region -------- funcName check ----------------
                        if (!String.IsNullOrEmpty(funcName) && funcItem.Func == funcName)
                        {
                            retvalue.Add("appName", solution.Name);
                            retvalue.Add("mainMenuName", funcTopMenu.Name);
                            retvalue.Add("menuName", funcItem.Name);
                        }
#endregion
                        funcTopMenu.Functions.Add(funcItem);
                        if (Definition._UseAuthority == false)
                            funcTopMenu.Visible = true;
                        else
                        {
                            bool isAvailable = userAuthority.isAvailableFunction(solution.Name, funcItem.Func, Definition._SessionData.UserId, "ALL", "ALL", Definition._SessionData.Line, Definition._SessionData.Area);
                            if (isAvailable == true)
                                funcTopMenu.Visible = true; // 보이는 것이 가능 한 메뉴가 있으면.. topMenu 보이기 됨.
                            else
                            {
                                funcItem.Visible = false;
                                funcItem.IsMyMenu = false;
                            }
                        }
                        ArrayList arrData = new ArrayList();
                        arrData.Add(solution.Name);
                        arrData.Add(funcTopMenu.Name);
                        arrData.Add(funcItem.Name);
                        try
                        {
                            _DllClassAndFunction.Add(funcItem.DLL.ToUpper() + "_" + funcItem.ClassName.ToUpper(), arrData);
                        }
                        catch (Exception err)
                        {
                            LogHandler.ExceptionLogWrite("EESMainContainerMain", err);
                        }
                    }
                }
            }
            return retvalue;
        }

        private XmlDocument LoadXmlDocument(string xmlFile)
        {
            string fullPath = String.Format("{0}/configuration/{1}", Definition._URL, xmlFile);

            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Load menu ("+ fullPath + ")");
            try
            {
                WebRequest req = WebRequest.Create(fullPath);
                req.Proxy = Configuration.getInstance().Proxy.Equals(false) ? req.Proxy = null : req.Proxy;
                WebResponse rep = req.GetResponse();
                Encoding encode = Encoding.GetEncoding("UTF-8");

                XmlDocument doc = new XmlDocument();
                doc.Load(new StreamReader(rep.GetResponseStream(), encode));

                return doc;
            }
            catch (Exception ex)
            {
                EESUtil.DebugLog("EESMainContainerMain", "LoadXmlDocument", fullPath + "\r\n" + ex.ToString());
                //MSGHandler.DisplayMessage(MSGType.Error, "LoadXmlDocument : " + fullPath + "\r\n", ex); 
                return null;
            }
        }

        private Solution MakeSolutionByXmlNode(XmlNode xmlNode)
        {
            Solution solution = new Solution();

            solution.Name = this.GetAttribute(xmlNode, "name");

            solution.Visible = GetAttribute(xmlNode, "visible") == "T" ? true: false;
            solution.DefaultSolution = GetAttribute(xmlNode, "default") == "T" ? true : false;
            solution.IsVisibleAreaAtTabTitle = GetAttribute(xmlNode, "visible_area_at_tabtitle") == "T" ? true : false;
            solution.ConditionPosition = GetAttribute(xmlNode, "condition_position");

            return solution;
        }

        private Function MakeFunctionByXmlNode(XmlNode xmlNode)
        {
            Function function = new Function();
            function.Name = this.GetAttribute(xmlNode, "name");
            function.Func = this.GetAttribute(xmlNode, "func");

            return function;
        }

        private Function MakeFunctionOfItemByXmlNode(XmlNode xmlNode)
        {
            if (xmlNode.Attributes == null || xmlNode.Attributes.Count < 0)
                return null;

            Function function = new Function();
            function.Name = GetAttribute(xmlNode, "name");
            function.Func = GetAttribute(xmlNode, "func");
            function.URL = GetAttribute(xmlNode, "url");
            function.Visible = GetAttribute(xmlNode, "visible") == "Y" ? true : false;
            function.DLL = GetAttribute(xmlNode, "dll");
            function.ClassName = GetAttribute(xmlNode, "classname");
            function.IconName = GetAttribute(xmlNode, "icon");
            function.IsMyMenu = GetAttribute(xmlNode, "mymenu") == "Y" ? true : false;
            function.IsOnlyOne = GetAttribute(xmlNode, "onlyone") == "N" ? true : false;

            return function;
        }

        private void LoadMenuOld(string area)
        {
            _SolutionMenu.Clear();
            BISTel.PeakPerformance.Client.UserAuthorityHandler.UserAuthorityHandler userAuthority = new BISTel.PeakPerformance.Client.UserAuthorityHandler.UserAuthorityHandler("DEFAULT");

            WebRequest req = WebRequest.Create(Definition._URL + "/configuration/menuitem.xml");
            req.Proxy = Configuration.getInstance().Proxy.Equals(false) ? req.Proxy = null : req.Proxy;
            WebResponse rep = req.GetResponse();
            Encoding encode = Encoding.GetEncoding("UTF-8");

            XmlDocument doc = new XmlDocument();
            doc.Load(new StreamReader(rep.GetResponseStream(), encode));

            XmlNodeList xmlNodeList = doc.SelectNodes("/service/solution");

            //Solution
            for (int i = 0; i < xmlNodeList.Count; i++)
            {
                XmlNode xmlNode = xmlNodeList[i];

                string sSolutionName = GetAttribute(xmlNode, "name");
                string sSolutionVisible = GetAttribute(xmlNode, "visible");
                string sSolutionDefault = GetAttribute(xmlNode, "default");
                string sSolutionVisibleAreaAtTabTitle = GetAttribute(xmlNode, "visible_area_at_tabtitle");
                string sSolutionConditionPosition = GetAttribute(xmlNode, "condition_position");

                Functions topMenus = new Functions();
                //Menu
                for (int iChild = 0; iChild < xmlNode.ChildNodes[0].ChildNodes.Count; iChild++)
                {
                    XmlNode xmlChildNode = xmlNode.ChildNodes[0].ChildNodes.Item(iChild);
                    string sMenuName = GetAttribute(xmlChildNode, "name");
                    string sFunc = GetAttribute(xmlChildNode, "func");

                    Function topMenu = new Function();
                    topMenu.Name = sMenuName;
                    topMenu.Func = sFunc;

                    Functions functions = new Functions();

                    bool bCanUseMoreThanOne = false;

                    //Item
                    for (int iItem = 0; iItem < xmlChildNode.ChildNodes.Count; iItem++)
                    {
                        XmlNode xmlItemNode = xmlChildNode.ChildNodes.Item(iItem);

                        if (xmlItemNode.Attributes != null && xmlItemNode.Attributes.Count > 0) //<!-- 처리 된것은 Skip
                        {
                            string sFunctionName = GetAttribute(xmlItemNode, "name");
                            string sFunctionFunc = GetAttribute(xmlItemNode, "func");
                            string sFunctionURL = GetAttribute(xmlItemNode, "url");
                            string sFunctionVisible = GetAttribute(xmlItemNode, "visible");
                            string sFunctionDLL = GetAttribute(xmlItemNode, "dll");
                            string sFunctionClassName = GetAttribute(xmlItemNode, "classname");
                            string sFunctionIconName = GetAttribute(xmlItemNode, "icon");
                            string sFunctionMyMenu = GetAttribute(xmlItemNode, "mymenu");
                            string sFunctionOnlyOne = GetAttribute(xmlItemNode, "onlyone");

                            Function function = new Function();
                            function.Name = sFunctionName;
                            function.Func = sFunctionFunc;
                            function.URL = sFunctionURL;
                            function.ClassName = sFunctionClassName;
                            function.DLL = sFunctionDLL;
                            function.IsMyMenu = sFunctionMyMenu == "Y" ? true : false;
                            function.Visible = sFunctionVisible == "Y" ? true : false;
                            function.IconName = sFunctionIconName;
                            function.IsOnlyOne = sFunctionOnlyOne == "N" ? false : true;

                            functions.Add(function);

                            if (Definition._UseAuthority)
                            {
                                string sPath = sSolutionName;
                                string sFunctionOnly = sFunctionFunc;

                                if (!userAuthority.isAvailableFunction(sPath, sFunctionOnly, Definition._SessionData.UserId, "ALL", "ALL", Definition._SessionData.Line, Definition._SessionData.Area))
                                {
                                    function.Visible = false;
                                    function.IsMyMenu = false;
                                }
                                else
                                    bCanUseMoreThanOne = true;
                            }

                            ArrayList arrData = new ArrayList();
                            arrData.Add(sSolutionName);
                            arrData.Add(sMenuName);
                            arrData.Add(sFunctionName);
                            try
                            {
                                _DllClassAndFunction.Add(sFunctionDLL.ToUpper() + "_" + sFunctionClassName.ToUpper(), arrData);
                            }
                            catch (Exception err)
                            {
                                LogHandler.ExceptionLogWrite("EESMainContainerMain", err);
                            }
                        }
                    }

                    if (Definition._UseAuthority)
                    {
                        if (!bCanUseMoreThanOne)
                            topMenu.Visible = false;
                    }

                    topMenu.Functions = functions;

                    topMenus.Add(topMenu);

                }


                Solution solution = new Solution();
                solution.Functions = topMenus;
                solution.Visible = sSolutionVisible == "T" ? true : false;
                if (sSolutionDefault == "T")
                {
                    solution.DefaultSolution = true;
                    _DefaultSolution = sSolutionName;
                }
                solution.IsVisibleAreaAtTabTitle = sSolutionVisibleAreaAtTabTitle == "T" ? true : false;
                solution.ConditionPosition = sSolutionConditionPosition;

                _SolutionMenu.Add(sSolutionName, solution);
            }
        }

        private void MakeLeftMenu(string name)
        {
            Solution solution = (Solution)_SolutionMenu[name];
            
            mnuToolBar.SetAreaCombEnable(solution.IsVisibleAreaAtTabTitle);

            Functions functions = solution.Functions;

            MenuItem menuItem = new MenuItem();

            if (functions != null)
            {
                for (int i = 0; i < functions.Count; i++)
                {
                    Function function = functions[i];

                    if (function.Visible)
                    {
                        MenuItem menuItemChild = new MenuItem();
                        menuItemChild.Text = function.Name;

                        for (int iChild = 0; iChild < function.Functions.Count; iChild++)
                        {
                            Function funcChild = function.Functions[iChild];
                            if (funcChild.Visible)
                            {

                                menuItemChild.MenuItems.Add(funcChild.Name);
                            }
                        }

                        menuItem.MenuItems.Add(menuItemChild);
                    }
                }
            }

            mnuToolBar.ImageApplication = _SkinHandler.GetLeftApplicationImage(name);
            mnuToolBar.AppName = name;
            mnuToolBar.MenuItemList = menuItem;
            mnuToolBar.ExpandAll = true;
            string sInfo = MultiLanguageHandler.getInstance().GetMessage("EXCEPTION_OPERATOR_INFO_TEL");
            mnuToolBar.SetInformation(sInfo);
            
        }

        private void MyMenuSetting()
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Load mymenu ....");
            myMnuToolBar.Clear();
            BISTel.PeakPerformance.Client.DBHandler.EESDataHandler dh = new BISTel.PeakPerformance.Client.DBHandler.EESDataHandler();

            LinkedList whereField = new LinkedList();
            whereField.Add("USER_MST_RAWID", Definition._SessionData.UserRawID);
            DataSet ds = dh.Query("SELECT A.RAWID,A.USER_MST_RAWID,A.APP_NAME,A.USED_YN,A.APP_ORDER,B.RAWID,B.MYMENU_MST_RAWID,B.ICON_NAME,B.MENU_ORDER,B.MENU_NAME FROM MYMENU_MST_PP A,MYMENU_MENU_MST_PP B WHERE USER_MST_RAWID=:USER_MST_RAWID AND A.RAWID=B.MYMENU_MST_RAWID ORDER BY A.APP_ORDER,B.MENU_ORDER", whereField);

            if (DSUtil.GetResultSucceed(ds) == 0)
            {
                MSGHandler.DisplayMessage(MSGType.Error, DSUtil.GetResultMsg(ds));
            }
            else if (ds.Tables[0].Rows.Count > 0)
            {
                string sPreAppName = "";
                string sUsed_YN = "";
                MenuImages menuImages = new MenuImages();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string sAppName = (string)ds.Tables[0].Rows[i]["APP_NAME"];

                    if (sPreAppName != "" && sPreAppName != sAppName && sAppName.ToUpper() != "HOME")
                    {
                        if (sUsed_YN == "Y" && this.CheckVisibleSolution(sPreAppName) == true)
                            myMnuToolBar.AddMenu(sPreAppName, _SkinHandler.GetMyMenuApplicationImage(sPreAppName), menuImages);
                        menuImages = new MenuImages();
                    }
                    if (ds.Tables[0].Rows[i]["USED_YN"].ToString() == "Y")
                    {
                        MenuImage menuImage = new MenuImage();
                        menuImage.Image = _SkinHandler.GetMyMenuFunctionImage((string)ds.Tables[0].Rows[i]["ICON_NAME"]);
                        menuImage.MenuName = (string)ds.Tables[0].Rows[i]["MENU_NAME"];
                        menuImages.Add(menuImage);
                    }
                    sPreAppName = sAppName;
                    if (i == ds.Tables[0].Rows.Count - 1)
                    {
                        if (ds.Tables[0].Rows[i]["USED_YN"].ToString() == "Y" && this.CheckVisibleSolution(sPreAppName) == true)
                            myMnuToolBar.AddMenu(sPreAppName, _SkinHandler.GetMyMenuApplicationImage(sPreAppName), menuImages);
                    }
                    sUsed_YN = ds.Tables[0].Rows[i]["USED_YN"].ToString();
                }
            }
            else
            {
                for (int i = 0; i < _SolutionMenu.Count; i++)
                {
                    string sAppName = (string)_SolutionMenu.GetKey(i);

                    MenuImages menuImages = new MenuImages();
                    
                    Solution solution = (Solution)_SolutionMenu.GetValue(i);
                    if (solution.Visible == false) continue;

                    Functions functions = solution.Functions;
                    for (int iMenu = 0; iMenu < functions.Count; iMenu++)
                    {
                        Function functionMenu = functions[iMenu];
                        if (functionMenu.Visible == false) continue;

                        for (int iFunction = 0; iFunction < functionMenu.Functions.Count; iFunction++)
                        {
                            Function function = functionMenu.Functions[iFunction];
                            if (function.IsMyMenu)
                            {
                                MenuImage menuImage = new MenuImage();
                                menuImage.Image = _SkinHandler.GetMyMenuFunctionImage(function.IconName);
                                menuImage.MenuName = function.Name;
                                menuImages.Add(menuImage);
                            }
                        }
                    }

                    if (sAppName.ToUpper() != "HOME")
                        myMnuToolBar.AddMenu(sAppName, _SkinHandler.GetMyMenuApplicationImage(sAppName), menuImages);
                }
            }
            myMnuToolBar.ShowToolBar();
        }

        private bool CheckVisibleSolution(string solutionName)
        {
            if (_SolutionMenu.Contains(solutionName) == false)
                return false;
            Solution solution = (Solution)_SolutionMenu[solutionName];
            return solution.Visible;
            //if (solution.Visible == false)
            //    return false;
        }

        #endregion

        #region CallPage
        private void CallPage(string appName, string MainMenuName, string menuName,bool isNewPage)
        {
            CallPage(appName, MainMenuName, menuName, "", isNewPage);
        }
        private void CallPage(string appName, string MainMenuName, string menuName)
        {
            CallPage(appName, MainMenuName, menuName, "",false);
        }
        private void CallPage_old(string appName,string MainMenuName,string menuName,string queryXML,bool isNewPage)
        {
            //if (menuName.Replace(" ", "").IndexOf("(예정)") >= 0)
            //{
            //    MessageBox.Show("현재 개발 진행 중 입니다.", "정보", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}
            try
            {
                bool isExist = false;
                for (int i = 0; i < btabMain.TabPages.Count; i++)
                {
                    if (btabMain.TabPages[i].Text.Trim() == "[" + Definition._SessionData.SelectedArea + "] " + menuName)
                    {
                        if (!isNewPage)
                        {
                            btabMain.SelectedIndex = i;
                            isExist = true;
                            if (queryXML.Length > 0)
                            {
                                BasePageUCtrl uc = (BasePageUCtrl)btabMain.SelectedTab.Controls[0];
                                uc.PageInfo(Definition._SessionData.GetXml(), queryXML, Definition._URL, Definition._Port, "", "", "", "");
                            }

                            break;
                        }

                        break;
                    }
                }
                if (isExist == false)
                {
                    //Functions functions = (Functions)_SolutionMenu[appName.ToUpper()];
                    Solution solution = (Solution)_SolutionMenu[appName.ToUpper()];
                    Functions functions = solution.Functions;

                    Function functionMenu;
                    Function function = null;
                    if (MainMenuName.Length == 0)
                    {
                        for (int i = 0; i < functions.Count; i++)
                        {
                            functionMenu = functions[i];
                            function = functionMenu.Functions.GetFunctionByName(menuName);
                            if (function != null)
                                break;
                        }
                    }
                    else
                    {
                        functionMenu = functions.GetFunctionByName(MainMenuName);
                        function = functionMenu.Functions.GetFunctionByName(menuName);
                    }

                    CallPageNormal(appName, menuName, queryXML, function);

                    //++Page Hit Save
                    SaveAccessFunction(menuName);
                }

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void CallPage(string appName, string MainMenuName, string menuName, string queryXML, bool isNewPage)
        {
            //if (menuName.Replace(" ", "").IndexOf("(예정)") >= 0)
            //{
            //    MessageBox.Show("현재 개발 진행 중 입니다.", "정보", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    return;
            //}
            try
            {
                BasePageUCtrl bpuCurrent = null;

                Solution solution = (Solution)_SolutionMenu[appName.ToUpper()];
                Function function = solution.FindFunction(MainMenuName, menuName);


                if (solution.IsVisibleAreaAtTabTitle && Definition._SessionData.SelectedArea.Length > 0)
                    menuName = String.Format("[{0}]{1}", Definition._SessionData.SelectedArea, menuName);

                if (!isNewPage)
                {
                    if (function.IsOnlyOne)
                        bpuCurrent = FindPageNActive(menuName);
                }

                if (bpuCurrent != null)
                {
                    if (!string.IsNullOrEmpty(queryXML))
                        bpuCurrent.PageInfo(Definition._SessionData.GetXml(), queryXML, Definition._URL, Definition._Port, "", "", "", "");
                }
                else
                {
                    bpuCurrent = CreatePage(appName, MainMenuName, menuName, queryXML, function);
                    bpuCurrent.ActiveDynamicCondition += new BasePageUCtrl.ActiveDynamicConditionEventHandler(bpuCurrent_ActiveDynamicCondition);
                }
                bpuCurrent.ActiveDynamicConditions();

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        void bpuCurrent_ActiveDynamicCondition(object sender, BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition.ActiveDCEventArgs csea)
        {

            Solution solution =(Solution) _SolutionMenu[btabMain.SelectedTab.Tag.ToString()];

            if (solution.ConditionPosition.Length == 0 || solution.ConditionPosition == "left")
            {
                bConditionPanel1.Visible = false;
                splitTopCondition.Visible = false;

                dynamicConditionbar1.Visible = true;
                splitLeftCondition.Visible = true;
                dynamicConditionbar1.SetDynamicCondition(csea.DynamicCondition);
                if (csea.DynamicCondition == null)
                {
                    dynamicConditionbar1.Visible = false;
                    splitLeftCondition.Visible = false;
                }

            }
            else if (solution.ConditionPosition == "top")
            {
                dynamicConditionbar1.Visible = false;
                splitLeftCondition.Visible = false;

                splitTopCondition.Visible = true;
                bConditionPanel1.Visible = true;

                int iHeight = csea.DynamicCondition.Height;
                bConditionPanel1.Controls.Clear();
                bConditionPanel1.Controls.Add(csea.DynamicCondition);

                //bConditionPanel1.Height = iHeight;

                csea.DynamicCondition.Dock = DockStyle.Fill;
            }

        }

        private BasePageUCtrl CreatePage(string appName, string mainMenuName, string menuName, string queryXML, Function function)
        {
            BasePageUCtrl bpu = CallPageNormal(appName, menuName, queryXML, function);

            //++Page Hit Save
            SaveAccessFunction(menuName);

            return bpu;
        }

        //private string namechecker()
        //{
        //    // need name check method
        //    //if (menuName.Trim().ToUpper() == "CUSTOMCONTEXT")
        //    //    function.DLL = "DLLS/eCOMMON/BISTel.Common.Page.dll";
        //    //else if (menuName == "R2R")
        //    //    function.DLL = "DLLS/eR2R/BISTel.eR2R.Page.dll";
        //    //else if (menuName == "DCP")
        //    //    function.DLL = "DLLS/eDCP/BISTel.eDCP.Page.dll";
        //    //else if (menuName == "FDC")
        //    //    function.DLL = "DLLS/eFDC/BISTel.eFDC.Page.dll";
        //    //else if (menuName == "MPA")
        //    //    function.DLL = "DLLS/eFDC/BISTel.eMPA.Page.dll";
        //    //else if (menuName == "VMS")
        //    //    function.DLL = "DLLS/eFDC/BISTel.eVMS.Page.dll";

        //    return "";
        //}

        private BasePageUCtrl FindPageNActive(string menuName)
        {
            BasePageUCtrl bpu = null;

            for (int i = 0; i < btabMain.TabPages.Count; i++)
            {
                if (btabMain.TabPages[i].Text.Trim() == menuName)
                {
                    btabMain.SelectedIndex = i;
                    bpu = (BasePageUCtrl)btabMain.SelectedTab.Controls[0];
                    break;
                }
            }

            return bpu;
        }

        // Modify by Mitchell 2008/06/09
        private string GetRealMenuName(string menuName)
        {
            if (menuName.Length > 0)
            {
                if (menuName.Trim().Substring(0, 1) == "[")
                {
                    int ipos = menuName.IndexOf("]");
                    if (ipos > 0)
                    {
                        string sMenu = menuName.Substring(ipos+1);
                        return sMenu.Trim();
                    }
                }
            }

            return menuName;
        }
        private BasePageUCtrl CallPageNormal(string appName, string menuName, string queryXML, Function function)
        {
            string sLoc = String.Format("{0}/{1}", Definition._URL, function.DLL);
            Assembly frmAssembly = Assembly.LoadFrom(sLoc);
            Type frmType = frmAssembly.GetType(function.ClassName);

            if (frmType == null)
            {
                MessageBox.Show("Please check class name! [" + function.ClassName + "]","Check Class", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            BasePageUCtrl uc;
            try
            {
                uc = (BasePageUCtrl)frmAssembly.CreateInstance(frmType.FullName);
            }
            catch (Exception ex)
            {
                AssemblyName[] asmNames = frmAssembly.GetReferencedAssemblies();
                List<string> lstLoadedAsm = GetCurrentLoadedAssemblies();
                StringBuilder buf1 = new StringBuilder();
                StringBuilder buf = new StringBuilder();
                buf1.Append(frmAssembly.FullName + "loading").Append("\r\n");
                buf1.Append("Reference Assembly Not Found").Append("\r\n").Append("\r\n");
                for (int i = 0; i < asmNames.Length; i++)
                {
                    if (!lstLoadedAsm.Contains(asmNames[i].FullName))
                        buf.AppendFormat(" - {0}\r\n", asmNames[i].FullName);
                }
                if (buf.Length > 0)
                    buf.Insert(0, buf1.ToString());
                buf.Append("\r\n");
                buf.Append("ERROR StackTrace").Append("\r\n");
                buf.Append(ex.StackTrace);

                MessageBox.Show(buf.ToString());
                throw;
            }

            uc.ApplicationName = appName;

            uc.FunctionName = function.Func;

            uc.URL = Definition._URL;

            uc.Visible = false;

            //if (uc.Controls.Count > 0 && uc.Controls[0] is BISTel.PeakPerformance.Client.BISTelControl.BTabControl)
            //{
            //    BISTel.PeakPerformance.Client.BISTelControl.BTabControl bt = (BISTel.PeakPerformance.Client.BISTelControl.BTabControl)uc.Controls[0];
            //    bt.Visible = false;
            //    uc.BackColor = bt.TabPages[0].BackColor;
            //    uc.Controls.Add(bt.TabPages[0].Controls[0]);
            //}


            btabMain.TabPages.Add(menuName + "       ");
            btabMain.TabPages[btabMain.TabPages.Count - 1].Controls.Add(uc);
            btabMain.TabPages[btabMain.TabPages.Count - 1].BackColor = Color.White;
            btabMain.SelectedIndex = btabMain.TabPages.Count - 1;
            btabMain.TabPages[btabMain.TabPages.Count - 1].ImageKey = appName;
            btabMain.TabPages[btabMain.TabPages.Count - 1].Tag = appName;

            uc.Dock = DockStyle.Fill;
            uc.PageInfo(Definition._SessionData.GetXml(), queryXML, Definition._URL, Definition._Port, "", "", "", "");
            uc.SmartClientSubmitPage += new BISTel.PeakPerformance.Client.BaseUserCtrl.BasePageUCtrl.SmartClientSubmit(uc_SmartClientSubmitPage);
            uc.Visible = true;

            return uc;
        }

        void btabMain_TabPageRemoveClick(object sender, BISTel.PeakPerformance.Client.BISTelControl.TabPageRemoveClickEventArgs e)
        {
            try
            {
                e.SelectedTab.Dispose();
            }
            catch (Exception ex)
            {
                EESUtil.DebugLog(ex);
            }
        }

        private List<string> GetCurrentLoadedAssemblies()
        {
            Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();
            List<string> lstAsm = new List<string>();

            for (int i = 0; i < asms.Length; i++)
            {
                lstAsm.Add(asms[i].FullName);
            }

            return lstAsm;
        }

        private void AddTab(string name,Control uc,string appName)
        {
            if (btabMain.InvokeRequired)
            {
                btabMain.BeginInvoke((System.Threading.ThreadStart)delegate() { AddTab(name,uc,appName); });
            }
            else
            {
                btabMain.TabPages.Add(name);
                btabMain.TabPages[btabMain.TabPages.Count - 1].Controls.Add(uc);
                btabMain.TabPages[btabMain.TabPages.Count - 1].BackColor = Color.White;
                btabMain.SelectedIndex = btabMain.TabPages.Count - 1;
                btabMain.TabPages[btabMain.TabPages.Count - 1].ImageKey = appName;

            }
        }
        private void UCLoad(BISTel.PeakPerformance.Client.BaseUserCtrl.BasePageUCtrl uc,string queryXML)
        {
            if (uc.InvokeRequired)
            {
                uc.BeginInvoke((System.Threading.ThreadStart)delegate() { UCLoad(uc,queryXML); });
            }
            else
            {
                uc.Visible = true;
            }

        }
        #endregion


        private string GetAttribute(XmlNode xmlNode, string field)
        {
            if (xmlNode.Attributes!= null && xmlNode.Attributes[field] != null)
            {
                return xmlNode.Attributes[field].Value;
            }

            return "";
        }

        private string GetKeyValue(string RootKey, string SubKey, string DefaultValue)
        {
            string Result;
            RegistryKey inetKey = Registry.LocalMachine.OpenSubKey(RootKey, false);
            try
            {
                if (inetKey != null) // Open Registry Key
                {
                    Result = (string)inetKey.GetValue(SubKey);
                    if (Result == null)
                    {
                        SetKeyValue(RootKey, SubKey, DefaultValue);
                        Result = DefaultValue;
                    }
                }
                else
                {
                    SetKeyValue(RootKey, SubKey, DefaultValue);
                    Result = DefaultValue;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                Result = DefaultValue;
            }

            if (inetKey != null)
                inetKey.Close();
            
            return Result;
        }

        private void SetKeyValue(string RootKey, string SubKey, string Value)
        {
            RegistryKey inetKey = Registry.LocalMachine.OpenSubKey(RootKey, true);
            try
            {
                if (inetKey == null)
                {
                    inetKey = Registry.LocalMachine.CreateSubKey(RootKey);
                    if (inetKey != null) inetKey.SetValue(SubKey, Value);
                }
                else
                {
                    inetKey.SetValue(SubKey, Value);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(GetType().FullName + "." + System.Reflection.MethodBase.GetCurrentMethod().Name + " : " + ex.Message);
            }

            if (inetKey != null)
                inetKey.Close();
        }

        #endregion

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (mnuToolBar.FirstMainMenuName.Length > 0 && mnuToolBar.FirstMenuName.Length > 0)
            {
                Solution solution = (Solution)_SolutionMenu[_DefaultSolution];
                if (solution.DefaultSolution)
                    CallPage(mnuToolBar.AppName, mnuToolBar.FirstMainMenuName, mnuToolBar.FirstMenuName);
            }

            timer1.Enabled = false;

        }

        private void btabMain_Selected(object sender, TabControlEventArgs e)
        {
            if (e.TabPage != null && e.TabPage.Controls.Count > 0)
            {
                BasePageUCtrl bpu = (BasePageUCtrl)e.TabPage.Controls[0];
                bpu.ActiveDynamicConditions();
            }
        }

        private void splitLeftCondition_DoubleClick(object sender, EventArgs e)
        {
            dynamicConditionbar1.Width += 50;
        }

        [SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.Infrastructure)]
        public override object InitializeLifetimeService()
        {
            return null;
        }
    }
}