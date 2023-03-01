using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Deployment;
using System.Deployment.Application;
using Microsoft.Win32;

using BISTel.PeakPerformance.Client.CommonLibrary;
////////
namespace EESMainContainer
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();

            ImageSelection();

            try
            {
                if (!Definition.isDevelopExecute())
                    lblVersion.Text = ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
                else
                    lblVersion.Text = System.Reflection.Assembly.GetExecutingAssembly().ImageRuntimeVersion;
            }
            catch 
            {
            }

            alphaFormTransformer1.AfterPaint += new PaintEventHandler(alphaFormTransformer1_AfterPaint);
            chkRemeberId.CheckedChanged += new EventHandler(chkRemeberId_CheckedChanged);
        }

        private void ImageSelection()
        {
            try
            {
                PictureBox pb = new PictureBox();
                pb.Load(BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.SkinPath + "0_0 Logo/LoginBG.png");

                alphaFormTransformer1.BackgroundImage = pb.Image;

                pb.Dispose();
                pb = null;

                WebClient wc = new WebClient();
                wc.DownloadFile(BISTel.PeakPerformance.Client.CommonLibrary.Configuration.Instance.SkinPath + "0_0 Logo/" + EESConstants.LOGO_ICON, Application.StartupPath + "\\" + EESConstants.LOGO_ICON);
                this.Icon = new Icon(Application.StartupPath + "\\" + EESConstants.LOGO_ICON);
            }
            catch (Exception ex)
            {
                MessageBox.Show("File Not Found(Logo Image)\r\n\rn" + ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal Icon GetIconFromImage(Image image)
        {
            if (image != null)
            {
                Size NewIconSize = new Size(16, 16);
                Bitmap RawImage = new Bitmap(image, NewIconSize);
                return Icon.FromHandle(RawImage.GetHicon()); ;
            }
            else
                return null;
        }

        private void LogIn_Load(object sender, EventArgs e)
        {
            alphaFormTransformer1.TransformForm();

            //LoginBiz login = new LoginBiz(this, btxtUserID, btxtPassword, rpLogin, rpCancel,lblPhone);
            //if (Definition.isDevelopExecute() && Definition.DevelopTimeShowLogin ==false)
            //{
            //    login.LogOn();
            //}
        }

        private void lblPhone_Click(object sender, EventArgs e)
        {

        }

        void alphaFormTransformer1_AfterPaint(object sender, PaintEventArgs e)
        {
            try
            {
                e.Graphics.DrawString(lblVersion.Text, this.Font, new SolidBrush(Color.WhiteSmoke), 217, 364);
            }
            catch 
            {
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                LoginBiz login = new LoginBiz(this, btxtUserID, btxtPassword, rpLogin, rpCancel, lblPhone);

                string ID = this.GetKeyValue(@"SOFTWARE\BISTel\Login", "USER_ID", "").ToString();
                this.btxtUserID.Text = ID;
                chkRemeberId.Checked = !String.IsNullOrEmpty(ID);

                //if (Definition.isDevelopExecute() && Configuration.Instance.Container.AutoLogIn)
                //{
                //    this.btxtUserID.Text = Configuration.Instance.Container.AutoLogInID;
                //    this.btxtPassword.Text = ""; // Configuration.Instance.Container.AutoLogInPW;
                //    login.LogOn();
                //}
            }
            catch (Exception ex)
            {
                EESUtil.DebugLog("LogIn", "OnLoad", ex);
            }

        }

        private void LogIn_Paint(object sender, PaintEventArgs e)
        {
            
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            try
            {
                if (this.DialogResult == DialogResult.OK) {
                    if (chkRemeberId.Checked == true)
                        this.SetKeyValue(@"SOFTWARE\BISTel\Login", "USER_ID", btxtUserID.Text);
                    else
                        this.SetKeyValue(@"SOFTWARE\BISTel\Login", "USER_ID", "");
                }
            }
            catch (Exception ex)
            {
                EESUtil.DebugLog("LogIn", "OnClosing", ex);
            }
        }

        void chkRemeberId_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRemeberId.Checked == false)
                this.SetKeyValue(@"SOFTWARE\BISTel\Login", "USER_ID", "");
        }

        private string GetKeyValue(string RootKey, string SubKey, string DefaultValue)
        {
            string Result = "";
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
                EESUtil.DebugLog("LogIn", "GetKeyValue", ex);
                Result = DefaultValue;
            }
            if (inetKey != null)
                inetKey.Close();
            inetKey = null;
            return Result;
        }

        /// <summary>
        /// Set Registry Value, if the key is not exist, create the key
        /// </summary>
        /// <param name="RootKey"></param>
        /// <param name="SubKey"></param>
        /// <param name="Value"></param>
        private void SetKeyValue(string RootKey, string SubKey, string Value)
        {
            RegistryKey inetKey = Registry.LocalMachine.OpenSubKey(RootKey, true);
            try
            {
                if (inetKey == null)
                {
                    inetKey = Registry.LocalMachine.CreateSubKey(RootKey);
                    inetKey.SetValue(SubKey, Value);
                }
                else
                {
                    inetKey.SetValue(SubKey, Value);
                }
            }
            catch (Exception ex)
            {
                EESUtil.DebugLog("LogIn", "SetKeyValue", ex);
            }
            if (inetKey != null)
                inetKey.Close();
            inetKey = null;
        }

    }
}