using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace EESMainContainer
{
    public partial class VersionAlertPopup : PopupForm
    {
        public delegate void OnClosedEventHandler();
        public event OnClosedEventHandler OnclosedEvent; 

        public VersionAlertPopup()
        {
            InitializeComponent();
            this.Title = "Version Update";
            this.FormClosed += new FormClosedEventHandler(VersionAlertPopup_FormClosed);
        }

        void VersionAlertPopup_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (OnclosedEvent != null)
            {
                OnclosedEvent();
            }
        }



    }
}
