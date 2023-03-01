using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Net;
using System.Collections;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace EESMainContainer
{
    public class SkinHandler
    {
        private string _Path = "";
        private Hashtable _AppImages = new Hashtable();

        public enum enum_AppName
        {
            Admin,
            Hero,
            HiAPC,
            HiEPA,
            HiILS,
            HiPMS,
            HiRMS,
            LogSheet,
            InformNote,
            Home
        }

        public SkinHandler()
        {

        }
        public SkinHandler(string path)
        {
            _Path = path.Trim();
            _Path = _Path.TrimEnd(Convert.ToChar("/")) + "/"; 
        }
        public string Path
        {
            get { return _Path; }
            set { 
                _Path = value;
                _Path = _Path.TrimEnd(Convert.ToChar("/")) + "/"; 
                _AppImages.Clear(); }
        }

        private Image GetImage(string name)
        {

            return BISTel.PeakPerformance.Client.CommonLibrary.EESUtil.GetImage(_Path + name);

            //try
            //{
            //    WebRequest req = WebRequest.Create(_Path + name);
            //    WebResponse rep = req.GetResponse();

            //    Image img = Image.FromStream(rep.GetResponseStream());
            //    return img;
            //}
            //catch
            //{
            //    MessageBox.Show("There is no image!\n" + _Path + name, "Get Image", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return null;
            //}

        }
        private string GetTextFile(string name)
        {
            WebRequest req = WebRequest.Create(_Path + name);
            req.Proxy = Configuration.getInstance().Proxy.Equals(false) ? req.Proxy = null : req.Proxy;
            WebResponse rep = req.GetResponse();


            System.IO.StreamReader  sr = new System.IO.StreamReader(rep.GetResponseStream(),Encoding.UTF8);
            return sr.ReadToEnd();
        }


        public void SetWindowFrame(PictureBox topLeft, PictureBox topMiddle, PictureBox topRight, PictureBox leftTop, PictureBox leftMiddle, PictureBox leftBottom, PictureBox rightTop, PictureBox rightMiddle, PictureBox rightBottom, PictureBox bottomLeft, PictureBox bottomMiddle, PictureBox bottomRight)
        {
            string sPath = "2_1 Window_frame/images/";
            topLeft.Image = GetImage(sPath + "wframe_01.gif");
            topMiddle.BackgroundImage = GetImage(sPath + "wframe_02.gif");
            topRight.Image = GetImage(sPath + "wframe_03.gif");

            leftTop.Image = GetImage(sPath + "wframe_04.gif");
            leftMiddle.BackgroundImage = GetImage(sPath + "wframe_06.gif");
            leftBottom.Image = GetImage(sPath + "wframe_08.gif");

            rightTop.Image = GetImage(sPath + "wframe_05.gif");
            rightMiddle.BackgroundImage = GetImage(sPath + "wframe_07.gif");
            rightBottom.Image = GetImage(sPath + "wframe_09.gif");

            bottomLeft.Image = GetImage(sPath + "wframe_10.gif");
            bottomMiddle.BackgroundImage = GetImage(sPath + "wframe_11.gif");
            bottomRight.Image = GetImage(sPath + "wframe_12.gif");
        }

        public void SetTopArea(PictureBox logo, RollPictureBox minimize, RollPictureBox maximize, RollPictureBox normal, RollPictureBox close)
        {
            string sPath = "3_1 Top Area/images/";
            //logo.Image = GetImage(sPath + "Top_logo_ees.gif");
            logo.Image = GetImage("/0_0 Logo/Top_logo.gif");
            
            minimize.Image = GetImage(sPath + "Top_function_N.gif");
            minimize.ImageRollOver = GetImage(sPath + "Top_function_N_ov.gif");

            normal.Image = GetImage(sPath + "Top_function_X.gif");
            normal.ImageRollOver = GetImage(sPath + "Top_function_X_ov.gif");

            maximize.Image = GetImage(sPath + "Top_function_R.gif");
            maximize.ImageRollOver = GetImage(sPath + "Top_function_R_ov.gif");

            close.Image = GetImage(sPath + "Top_function_C.gif");
            close.ImageRollOver = GetImage(sPath + "Top_function_C_ov.gif");
        }
        public void SetTopApplicationMenu(RollPictureBoxAlignPanel rpAlign)
        {
            string sPath = "3_2 Top Area_Application menu/images/";

            for (int i = 0; i < rpAlign.Controls.Count; i++)
            {
                RollPictureBox rpic = (RollPictureBox)rpAlign.Controls[i];

                rpic.Image = GetImage(sPath + "App_"+rpic.Name.Substring(2)+"_on.gif");
                rpic.ImageRollOver = GetImage(sPath + "App_" + rpic.Name.Substring(2) + "_ov.gif");
            }
        }
        public void SetLeftArea(MenuToolbar menuToolbar)
        {
            string sPath = "4_1 Left_Area/images/";
            menuToolbar.ImageApplicationFill = GetImage(sPath + "left_app_bg.gif");
            menuToolbar.ImagePinAuto = GetImage(sPath + "left_pin_auto.gif");
            menuToolbar.ImagePinFix = GetImage(sPath + "left_pin_fix.gif");
            menuToolbar.ImageViewTab = GetImage(sPath + "left_tab_on.gif");
            //menuToolbar.ImageMenuTitleBack = GetImage(sPath + "left_bg_2depth.gif");
            menuToolbar.ImageMenuTitleBack = GetImage(sPath + "icn_fold.gif");

            //menuToolbar.ImageSubMenu = GetImage(sPath + "icon_3depth.gif");
            menuToolbar.ImageSubMenu = GetImage(sPath + "icn_page.gif");
            menuToolbar.ImageSubMenuRollOver = GetImage(sPath + "icn_page_on.gif");

            menuToolbar.ImageSubMenuBack = GetImage(sPath + "left_bg.gif");

            //user.Image = GetImage(sPath + "icn_user.gif");
            //info.Image = GetImage(sPath + "icn_infom.gif");

        }
        public void SetRightArea(DCBar.DynamicConditionbar dcBar)
        {
            string sPath = "4_2 Right_Dynamic Condition/images/";
            dcBar.ImageApplication = GetImage(sPath + "DCondition_head.gif");
            dcBar.ImageApplicationFill = GetImage(sPath + "DCondition_head_bg.gif");
            dcBar.ImagePinAuto = GetImage(sPath + "pin_auto.gif");
            dcBar.ImagePinFix = GetImage(sPath + "pin_fix.gif");
            dcBar.ImageViewTab = GetImage(sPath + "DCondition_tab.gif");
            ////menuToolbar.ImageMenuTitleBack = GetImage(sPath + "left_bg_2depth.gif");
            //dcBar.ImageMenuTitleBack = GetImage(sPath + "icn_fold.gif");

            ////menuToolbar.ImageSubMenu = GetImage(sPath + "icon_3depth.gif");
            //dcBar.ImageSubMenu = GetImage(sPath + "icn_page.gif");
            //dcBar.ImageSubMenuRollOver = GetImage(sPath + "icn_page_on.gif");

            //dcBar.ImageSubMenuBack = GetImage(sPath + "left_bg.gif");

            ////user.Image = GetImage(sPath + "icn_user.gif");
            ////info.Image = GetImage(sPath + "icn_infom.gif");

        }
        public void SetMainTabPage(BISTel.PeakPerformance.Client.BISTelControl.BTabControl tabControl)
        {
            string sPath = "5_2 Main_Page title/images/";

            tabControl.TabSelectLeftImage = GetImage(sPath + "page_tab_lf_ov.gif");
            tabControl.TabSelectMiddleImage = GetImage(sPath + "page_tab_cn_ov.gif");
            tabControl.TabSelectRightImage = GetImage(sPath + "page_tab_rt_ov.gif");


            tabControl.TabUnSelectLeftImage = GetImage(sPath + "page_tab_lf_on.gif");
            tabControl.TabUnSelectMiddleImage = GetImage(sPath + "page_tab_cn_on.gif");
            tabControl.TabUnSelectRightImage = GetImage(sPath + "page_tab_rt_on.gif");

            tabControl.CloseImage = GetImage(sPath + "dwfunction_C.gif");
            tabControl.CloseRollOverImage = GetImage(sPath + "dwfunction_C_ov.gif");

            tabControl.TabBackImage = GetImage(sPath + "Page_title_bg.gif");


            tabControl.TabSelectFontColor = Color.FromArgb(164,60,119);
            tabControl.TabSelectRollOverFontColor = Color.FromArgb(255,255,255);

            tabControl.TabUnSelectFontColor = Color.Black;//Color.FromArgb(232,246,255);
            tabControl.TabUnSelectRollOverFontColor = Color.FromArgb(180,221,225);

            tabControl.Font = new Font("Tahoma",13f,FontStyle.Bold,GraphicsUnit.Pixel);

        }
        public void SetTabApplicationImageList(RollPictureBoxAlignPanel rpAlign, ImageList imageList)
        {

            string sPath = "5_2 Main_Page title/images/";

            imageList.Images.Clear();

            for (int i = 0; i < rpAlign.Controls.Count; i++)
            {
                RollPictureBox rpic = (RollPictureBox)rpAlign.Controls[i];

                imageList.Images.Add(rpic.Name.Substring(2), GetImage(sPath + "Page_tab_appicon_" + rpic.Name.Substring(2) + ".gif"));
            }

            imageList.Images.Add("HOME", GetImage(sPath + "Page_tab_appicon_home.gif"));

        }

        public Image GetMyMenuApplicationImage(string ApplicationName)
        {
            string sPath = "3_3 Top Area_Mymenu/images/";
            Image image = null;
            try
            {

                image = GetImage(sPath + "mymenu_" + ApplicationName + ".gif");
            }
            catch
            {
                MessageBox.Show("There is no image!\n" + sPath + "mymenu_" + ApplicationName + ".gif", "GetMyMenuApplicationImage", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            return image;

        }
        public Image GetMyMenuFunctionImage(string name)
        {
            string sPath = "3_3 Top Area_Mymenu/icons/";
            Image image = null;

            image = GetImage(sPath  + name.ToString());

            return image;

        }
        public ArrayList GetMyMenuFunctionImageList()
        {
            string sPath = "3_3 Top Area_Mymenu/icons/";
            string sText = GetTextFile(sPath + "icon_list.txt");
            sText = sText.Replace("\r\n", "");
            string [] sDatas = sText.Split(',');

            ArrayList arrData = new ArrayList();
            for (int i = 0; i < sDatas.Length; i++)
            {
                arrData.Add(sDatas[i]);
            }
            return arrData;
        }

        public Image GetLeftApplicationImage(string name)
        {
            Image image = null;
            if (_AppImages.ContainsKey(name) == false)
            {
                image = GetAppImage(name);
                _AppImages.Add(name, image);
            }
            else
            {
                image =(Image) _AppImages[name];
            }

            return image;

        }
        private Image GetAppImage(string name)
        {
            string sPath = "4_1 Left_Area/images/";
            Image image = null;

            image =GetImage(sPath + "left_app_"+name+".gif");

            return image;
        }
    }

}
