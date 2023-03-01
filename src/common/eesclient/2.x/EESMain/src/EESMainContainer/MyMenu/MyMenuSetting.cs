using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EESMainContainer
{
    public partial class MyMenuSetting : BISTel.PeakPerformance.Client.BaseUserCtrl.BasePopupFrm
    {
        public MyMenuSetting()
        {
            InitializeComponent();
            this.BackColor = Color.White;
        }
        public void ShowForm(string sessionInfo,string url,string port,  BISTel.PeakPerformance.Client.CommonLibrary.LinkedList solutionMneuList, SkinHandler skinHandler,string selectedApplicationName)
        {
            this.myMenuSettingUC1.SetInitData(solutionMneuList, skinHandler, selectedApplicationName);
            this.myMenuSettingUC1.PageInfo(sessionInfo, "", url, port, "", "", "", "");
            //base.FixSize = true;
            this.myMenuSettingUC1.CloseEvent += new EventHandler(myMenuSettingUC1_CloseEvent);
            Configurations.MainDefinition._DataPass.Clear();
            this.ShowDialog();


        }

        void myMenuSettingUC1_CloseEvent(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}