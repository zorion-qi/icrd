using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.eSPC.Custom.Page.Popup
{
    public partial class SaveConfirmPopup : BasePopupFrm
    {
        public SaveConfirmPopup()
        {
            InitializeComponent();

            MultiLanguageHandler _mlthandler = MultiLanguageHandler.getInstance();

            this.btxtMsg.Text = _mlthandler.GetMessage("FDC_INFO_UPDATE_SPEC_MODEL");
            this.bchbForceRefresh.Text = _mlthandler.GetVariable("FDC_FORCE_REFRESH");
            this.btxtComment.Text = string.Format(_mlthandler.GetMessage("FDC_INFO_FORCE_REFRESH_COMMENT"), this.bchbForceRefresh.Text);
            this.btxtComment.ForeColor = Color.Gray;
        }

        public bool ForceRefresh
        {
            get { return this.bchbForceRefresh.Checked; }
        }

        private void bbtnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void bbtnCANCEL_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

    }
}
