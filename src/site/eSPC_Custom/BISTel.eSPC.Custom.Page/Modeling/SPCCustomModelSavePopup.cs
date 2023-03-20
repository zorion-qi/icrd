using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.eSPC.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;

namespace BISTel.eSPC.Custom.Page.Modeling
{
    public partial class SPCCustomModelSavePopup : BasePopupFrm
    {
        Initialization _Initialization = null;
        MultiLanguageHandler _mlthandler = null;


        ModifyMode _configMode;
        string _messge;
        
        bool _isShowNoButton = false;
        bool _hasSubconfig = true;

        public string COMMENT
        {
            get { return btxtComment.Text; }
        }

        public string CHANGED_ITEMS
        {
            get { return btxtChangedItems.Text; }
            set { btxtChangedItems.Text = value; }
        }

        public SPCCustomModelSavePopup(string strMessage)
        {
            InitializeComponent();

            this._messge = strMessage;
        }

        public SPCCustomModelSavePopup(string strMessage, bool isShowNoBtn, bool hasSubconfig)
        {
            InitializeComponent();

            if (strMessage.Contains("@@n"))
            {
                strMessage = strMessage.Replace("@@n", "\n");
            }

            this._messge = strMessage;
            this._isShowNoButton = isShowNoBtn;
            this._hasSubconfig = hasSubconfig;
        }

        public void InitializeControl()
        {
            this._Initialization = new Initialization();
            this._mlthandler = MultiLanguageHandler.getInstance();
            this._Initialization.InitializePath();

            this.PageInit();
        }

        private void PageInit()
        {
            this.Title = "Modify SPC Model";

            this.bpnlMain.Visible = false;
            this.bpnlSub.Visible = false;
            this.bpnlCopy.Visible = false;

            if (_messge != "")
                this.blblSub.Text = _messge;
            this.bbtnNo.Visible = false;
        }


        private void BtxtComment_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox myTextBox = sender as TextBox;

            int CntBytes = Encoding.Default.GetByteCount(myTextBox.Text);

            if (CntBytes >= myTextBox.MaxLength && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }
    }
}
