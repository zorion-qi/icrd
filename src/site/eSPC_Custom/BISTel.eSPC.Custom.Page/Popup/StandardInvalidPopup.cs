using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Web.Services;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.eSPC.Common;

namespace BISTel.eSPC.Custom.Page.Popup
{
    /// <summary>
    /// 
    /// </summary>
    public partial class StandardInvalidPopup : BasePopupFrm
    {
        #region : Constructor :
        public StandardInvalidPopup()
        {
            InitializeComponent();
        }
        #endregion

        #region : Field :

        private Initialization _Initialization;
        private SortedList _slColumnIndex;

        public object data;

        #endregion

        #region : Initialization :

        public void InitializePopup()
        {
            try
            {
                this.Title = "Warning";

                this._Initialization = new Initialization();
                this._Initialization.InitializePath();

                this.InitializeBSpread();
                this.InitializeData();
            }
            catch (Exception ex)
            {
                MSGHandler.DisplayMessage(MSGType.Warning, ex.Message);
            }
        }

        private void InitializeBSpread()
        {
            this._slColumnIndex = this._Initialization.InitializeColumnHeader(ref bsprData, Definition.PAGE_KEY_SPC_STANDARD_INVALID_POPUP, false, Definition.PAGE_KEY_SPC_STANDARD_INVALID_POPUP);

            int COL_IDX_SPC_STANDARD_SPEC_ID = (int)_slColumnIndex["STANDARD ID"];
            int COL_IDX_SPC_USL = (int)_slColumnIndex["USL"];
            int COL_IDX_SPC_LSL = (int)_slColumnIndex["LSL"];

            this.bsprData.ActiveSheet.ColumnHeader.Cells.Get(0, COL_IDX_SPC_STANDARD_SPEC_ID).BackColor = Color.LightGreen;
            this.bsprData.ActiveSheet.ColumnHeader.Cells.Get(0, COL_IDX_SPC_USL).BackColor = Color.LightGreen;
            this.bsprData.ActiveSheet.ColumnHeader.Cells.Get(0, COL_IDX_SPC_LSL).BackColor = Color.LightGreen;
        }

        private void InitializeData()
        {
            this.bsprData.DataSet = this.data;
        }
        #endregion

        #region : event :
        private void bbtnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}
