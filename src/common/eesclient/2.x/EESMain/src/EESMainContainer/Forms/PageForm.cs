using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;

using BISTel.PeakPerformance.Client.CommonLibrary;

namespace EESMainContainer
{
    public partial class PageForm : Form
    {
        private string _Title = "Title";
        private string _AppName = "";
        public event EventHandler DockingClick;
        public delegate void SmartClientSubmitPopup(BISTel.PeakPerformance.Client.BaseUserCtrl.BasePageUCtrl uc);
        public event SmartClientSubmitPopup SmartClientSubmitPagePopup;
        private BISTel.PeakPerformance.Client.BaseUserCtrl.BasePageUCtrl _BasePage = null;
        public PageForm()
        {
            InitializeComponent();

            string imgPath = BISTel.PeakPerformance.Client.CommonLibrary.Configuration.getInstance().SkinPath + "/2_2 Window_Data Popup/images/";
            // 외곽 Frame 이미지.
            picFrameTop_Left.Image = EESUtil.GetImage(imgPath + "dwframe_01.gif");
            picFrameTop_Middle.Image = EESUtil.GetImage(imgPath + "dwframe_02.gif");
            picFrameTop_Middle.BackgroundImage = picFrameTop_Middle.Image;
            picFrameTop_Right.Image = EESUtil.GetImage(imgPath + "dwframe_03.gif");

            picFrameLeft_Top.Image = EESUtil.GetImage(imgPath + "dwframe_04.gif");
            picFrameRight_Top.Image = EESUtil.GetImage(imgPath + "dwframe_05.gif");

            picFrameLeft_Middle.Image = EESUtil.GetImage(imgPath + "dwframe_06.gif");
            picFrameLeft_Middle.BackgroundImage = picFrameLeft_Middle.Image;
            picFrameRight_Middle.Image = EESUtil.GetImage(imgPath + "dwframe_07.gif");
            picFrameRight_Middle.BackgroundImage = picFrameRight_Middle.Image;

            picFrameLeft_Bottom.Image = EESUtil.GetImage(imgPath + "dwframe_08.gif");
            picFrameRight_Bottom.Image = EESUtil.GetImage(imgPath + "dwframe_09.gif");

            picFrameBottom_Left.Image = EESUtil.GetImage(imgPath + "dwframe_10.gif");
            picFrameBottom_Midlle.Image = EESUtil.GetImage(imgPath + "dwframe_11.gif");
            picFrameBottom_Midlle.BackgroundImage = picFrameBottom_Midlle.Image;
            picFrameBottom_Right.Image = EESUtil.GetImage(imgPath + "dwframe_12.gif");

            // title바 
            picTitle_Left1.Image = EESUtil.GetImage(imgPath + "dwTitle_lf.gif");
            picTitle_Left2.Image = EESUtil.GetImage(imgPath + "dwTitle_cn.gif");
            picTitle_Left3.Image = EESUtil.GetImage(imgPath + "dwTitle_rt.gif");
            pnlTitle_Fill.BackgroundImage = EESUtil.GetImage(imgPath + "dwTitle_bg.gif");

            pnlTitle_Fill_Right.BackgroundImage = EESUtil.GetImage(imgPath + "dwTitle_bg.gif");

            rpicMinimize.Image = EESUtil.GetImage(imgPath + "dwfunction_N.gif");
            rpicMinimize.ImageRollOver = EESUtil.GetImage(imgPath + "dwfunction_N_ov.gif");
            rpicMaximize.Image = EESUtil.GetImage(imgPath + "dwfunction_R.gif");
            rpicMaximize.ImageRollOver = EESUtil.GetImage(imgPath + "dwfunction_R_ov.gif");
            rpicNormal.Image = EESUtil.GetImage(imgPath + "dwfunction_X.gif");
            rpicNormal.ImageRollOver = EESUtil.GetImage(imgPath + "dwfunction_X_ov.gif");
            rpicClose.Image = EESUtil.GetImage(imgPath + "dwfunction_C.gif");
            rpicClose.ImageRollOver = EESUtil.GetImage(imgPath + "dwfunction_C_ov.gif");

            WindowFormUtil util = new WindowFormUtil();
            util.TopControls.Add(picFrameTop_Middle);
            util.BottomControls.Add(picFrameBottom_Midlle);
            util.LeftControls.Add(picFrameLeft_Middle);
            util.RightControls.Add(picFrameRight_Middle);
            util.TopLeftControl.Add(picFrameTop_Left);
            util.TopLeftControl.Add(picFrameLeft_Top);
            util.TopRightControls.Add(picFrameTop_Right);
            util.TopRightControls.Add(picFrameRight_Top);
            util.BottomLeftControl.Add(picFrameLeft_Bottom);
            util.BottomLeftControl.Add(picFrameBottom_Left);
            util.BottomRightControls.Add(picFrameRight_Bottom);
            util.BottomRightControls.Add(picFrameBottom_Right);

            util.MoveControls.Add(pnlTitle_Fill);
            util.MoveControls.Add(pnlTitle_Fill_Right);

            util.Form = this;

            util.SetButtonControl(rpicMinimize, rpicNormal, rpicMaximize, rpicClose);

            util.Running();

            this.AutoScaleMode = AutoScaleMode.None;

        }

        private void picTitle_Left2_Paint(object sender, PaintEventArgs e)
        {
            Font font = new Font("Tahoma",13,FontStyle.Bold,GraphicsUnit.Pixel);
            System.Drawing.StringFormat sf = new System.Drawing.StringFormat(System.Drawing.StringFormatFlags.DisplayFormatControl);
            System.Drawing.SizeF sizef = e.Graphics.MeasureString(_Title, font, Int32.MaxValue, sf);

            picTitle_Left2.Width = (int)sizef.Width + 5;
            float x = 0;
            float y = picTitle_Left2.Height / 2 - sizef.Height / 2;
            //e.Graphics.DrawString(_Title,font , new System.Drawing.SolidBrush(Color.Black), x+1, y+1);
            //e.Graphics.DrawString(_Title, font, new System.Drawing.SolidBrush(Color.White), x, y);
            e.Graphics.DrawString(_Title, font, new System.Drawing.SolidBrush(Color.FromArgb(7, 92, 166)), x, y);
        }
        public void ShowForm(Control control,string title,string appName,Image image)
        {
            pnlMain.Controls.Add(control);
            _Title = title;
            this.Text = _Title;
            this._AppName = appName;
            if (image != null)
            {
                picIcon.Image = image;
                //picIcon.Image.
            }
            if (control is BISTel.PeakPerformance.Client.BaseUserCtrl.BasePageUCtrl)
            {
                _BasePage = (BISTel.PeakPerformance.Client.BaseUserCtrl.BasePageUCtrl)control;
                _BasePage.SmartClientSubmitPage += new BISTel.PeakPerformance.Client.BaseUserCtrl.BasePageUCtrl.SmartClientSubmit(basePage_SmartClientSubmitPage);
                
            }
            this.Show();
        }

        void basePage_SmartClientSubmitPage()
        {
            if (this.SmartClientSubmitPagePopup != null)
                this.SmartClientSubmitPagePopup(_BasePage);
        }
        public string GetAppName()
        {
            return _AppName;
        }
        public Control GetPage()
        {
            return pnlMain.Controls[0];
        }
        public string GetTitle()
        {
            return _Title;
        }
        private void picTitle_Left2_DoubleClick(object sender, EventArgs e)
        {
            if (DockingClick != null)
                DockingClick(this, e);
        }


        [SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.Infrastructure)]
        public override object InitializeLifetimeService()
        {
            return null;
        }
    }
}