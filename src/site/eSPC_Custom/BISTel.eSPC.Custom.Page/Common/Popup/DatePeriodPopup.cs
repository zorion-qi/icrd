using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;

namespace BISTel.eSPC.Custom.Page.Common
{
    public partial class DatePeriodPopup : BasePopupFrm
    {
        MultiLanguageHandler _mlthandler;

        SortedList _slColumnIndex;

        
        public DatePeriodPopup()
        {
            InitializeComponent();

            this.bbtnOK.Click += new EventHandler(bbtnOK_Click);
            this.bbtnCancel.Click += new EventHandler(bbtnCancel_Click);
        }




        ///////////////////////////////////////////////////////////////////////////////////
        //  Properties.
        ///////////////////////////////////////////////////////////////////////////////////

        public DateTime FROM_DATETIME
        {
            get { return this.bdttFrom.StartDateTime; }
            set { this.bdttFrom.StartDateTime = value; }
        }

        public DateTime TO_DATETIME
        {
            get { return this.bdttTo.StartDateTime; }
            set { this.bdttTo.StartDateTime = value; }
        }



        ///////////////////////////////////////////////////////////////////////////////////
        //  PageLoad & Initialize.
        ///////////////////////////////////////////////////////////////////////////////////

        public void InitializePopup()
        {
            this.InitializeVariable();
            this.InitializeLayout();
        }

        private void InitializeVariable()
        {
            this._mlthandler = MultiLanguageHandler.getInstance();
        }

        private void InitializeLayout()
        {
            this.ContentsAreaMinWidth = 330;
            this.ContentsAreaMinHeight = 165;
        }




        ///////////////////////////////////////////////////////////////////////////////////
        //  EventHandler.
        ///////////////////////////////////////////////////////////////////////////////////

        void bbtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void bbtnOK_Click(object sender, EventArgs e)
        {
            if (this.FROM_DATETIME.CompareTo(this.TO_DATETIME) >= 0)
            {
                MSGHandler.DisplayMessage(MSGType.Information, MSGHandler.GetMessage("FDC_ERROR_SEARCH_DATE"));

                this.DialogResult = DialogResult.None;
            }
            else
            {
                this.DialogResult = DialogResult.OK;

                this.Close();
            }
        }




        ///////////////////////////////////////////////////////////////////////////////////
        //  User Defined Method.
        ///////////////////////////////////////////////////////////////////////////////////

        
    }
}
