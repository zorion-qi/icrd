using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DBHandler;

namespace EESMainContainer
{
    public partial class MyMenuToolBar : UserControl
    {
        private List<string> _ApplicationNames = new List<string>();
        private Hashtable _AppList = new Hashtable();

        public event AppIcons.ClickMenuImageDelegate ClickMenuImage;
        public event AppIcons.ClickConfigDelegate ClickConfig;

        public MyMenuToolBar()
        {
            InitializeComponent();
        }
        public void Clear()
        {
            _AppList = new Hashtable();
            _ApplicationNames = new List<string>();

            while(this.Controls.Count>0)
            {
                AppIcons ai = (AppIcons)Controls[this.Controls.Count-1];
                ai.Dispose();
            }

        }
        public void AddMenu(string applicationName, Image appImage, MenuImages menuImages)
        {
            _ApplicationNames.Add(applicationName);
            ArrayList arrData = new ArrayList();
            arrData.Add(appImage);
            arrData.Add(menuImages);
            _AppList.Add(applicationName, arrData);
        }

        public void RemoveMenu(string applicationName)
        {
            try
            {
                _ApplicationNames.Remove(applicationName);
                _AppList.Remove(applicationName);
            }
            catch { }
        }
        public void ApplicationVisible(string applicationName, bool visible)
        {
            foreach (Control control in this.Controls)
            {
                AppIcons ai = (AppIcons)control;
                if (ai.AppName == applicationName)
                {
                    ai.Visible = visible;
                    break;
                }
            }
        }
        public void ShowToolBar()
        {
            foreach (Control control in this.Controls)
            {
                control.Dispose();
            }

            for (int i = 0; i < _ApplicationNames.Count; i++)
            {
                AppIcons ai = new AppIcons();
                this.Controls.Add(ai);
                ai.Dock = DockStyle.Left;

                ArrayList arrData =(ArrayList) _AppList[_ApplicationNames[i]];

                ai.AppImage = (Image)arrData[0];
                ai.MenuImages = (MenuImages)arrData[1];
                ai.AppName = _ApplicationNames[i];
                ai.ClickConfig += new AppIcons.ClickConfigDelegate(ai_ClickConfig);
                ai.ClickMenuImage += new AppIcons.ClickMenuImageDelegate(ai_ClickMenuImage);
                ai.ShowImage();
                ai.BringToFront();
                
            }
        }

        void ai_ClickConfig(object sender, string appName)
        {
            if (ClickConfig != null)
                ClickConfig(this, appName);
        }

        void ai_ClickMenuImage(object sender,string appName, string menuName)
        {
            if (ClickMenuImage != null)
                ClickMenuImage(this,appName, menuName);
        }

        private void MyMenuSetting()
        {
            //this.Clear();
            //DataSet ds = this.GetMyMenu();

            //if (DSUtil.GetResultSucceed(ds) == 0)
            //{
            //    MSGHandler.DisplayMessage(MSGType.Error, DSUtil.GetResultMsg(ds));
            //}
            //else if (ds.Tables[0].Rows.Count > 0)
            //{
            //    string sPreAppName = "";
            //    string sUsed_YN = "";
            //    MenuImages menuImages = new MenuImages();
            //    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            //    {
            //        string sAppName = (string)ds.Tables[0].Rows[i]["APP_NAME"];

            //        if (sPreAppName != "" && sPreAppName != sAppName && sAppName.ToUpper() != "HOME")
            //        {
            //            if (sUsed_YN == "Y" && this.CheckVisibleSolution(sPreAppName) == true)
            //                myMnuToolBar.AddMenu(sPreAppName, _SkinHandler.GetMyMenuApplicationImage(sPreAppName), menuImages);
            //            menuImages = new MenuImages();
            //        }
            //        if (ds.Tables[0].Rows[i]["USED_YN"].ToString() == "Y")
            //        {
            //            MenuImage menuImage = new MenuImage();
            //            menuImage.Image = _SkinHandler.GetMyMenuFunctionImage((string)ds.Tables[0].Rows[i]["ICON_NAME"]);
            //            menuImage.MenuName = (string)ds.Tables[0].Rows[i]["MENU_NAME"];
            //            menuImages.Add(menuImage);
            //        }
            //        sPreAppName = sAppName;
            //        if (i == ds.Tables[0].Rows.Count - 1)
            //        {
            //            if (ds.Tables[0].Rows[i]["USED_YN"].ToString() == "Y" && this.CheckVisibleSolution(sPreAppName) == true)
            //                myMnuToolBar.AddMenu(sPreAppName, _SkinHandler.GetMyMenuApplicationImage(sPreAppName), menuImages);
            //        }
            //        sUsed_YN = ds.Tables[0].Rows[i]["USED_YN"].ToString();
            //    }
            //}
            //else
            //{
            //    for (int i = 0; i < _SolutionMenu.Count; i++)
            //    {
            //        string sAppName = (string)_SolutionMenu.GetKey(i);

            //        MenuImages menuImages = new MenuImages();

            //        Solution solution = (Solution)_SolutionMenu.GetValue(i);
            //        if (solution.Visible == false) continue;

            //        Functions functions = solution.Functions;
            //        for (int iMenu = 0; iMenu < functions.Count; iMenu++)
            //        {
            //            Function functionMenu = functions[iMenu];
            //            if (functionMenu.Visible == false) continue;

            //            for (int iFunction = 0; iFunction < functionMenu.Functions.Count; iFunction++)
            //            {
            //                Function function = functionMenu.Functions[iFunction];
            //                if (function.IsMyMenu)
            //                {
            //                    MenuImage menuImage = new MenuImage();
            //                    menuImage.Image = _SkinHandler.GetMyMenuFunctionImage(function.IconName);
            //                    menuImage.MenuName = function.Name;
            //                    menuImages.Add(menuImage);
            //                }
            //            }
            //        }

            //        if (sAppName.ToUpper() != "HOME")
            //            myMnuToolBar.AddMenu(sAppName, _SkinHandler.GetMyMenuApplicationImage(sAppName), menuImages);
            //    }
            //}
            //myMnuToolBar.ShowToolBar();
        }

        private DataSet GetMyMenu()
        {
            EESDataHandler dh = new EESDataHandler();

            LinkedList whereField = new LinkedList();
            whereField.Add("USER_MST_RAWID", Definition._SessionData.UserRawID);

            String sql = "";
            sql += "SELECT A.RAWID,A.USER_MST_RAWID  ,A.APP_NAME ,A.USED_YN   ,A.APP_ORDER ";
            sql += "      ,B.RAWID,B.MYMENU_MST_RAWID,B.ICON_NAME,B.MENU_ORDER,B.MENU_NAME ";
            sql += "  FROM MYMENU_MST_PP A, MYMENU_MENU_MST_PP B ";
            sql += " WHERE USER_MST_RAWID = :USER_MST_RAWID      ";
            sql += "   AND A.RAWID        = B.MYMENU_MST_RAWID   ";
            sql += " ORDER BY A.APP_ORDER ,B.MENU_ORDER          ";

            return dh.Query(sql, whereField);
        }

    }
}
