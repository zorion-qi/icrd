using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.eFDC.Common;

namespace BISTel.eSPC.Custom.Page.Common.Popup
{
    public partial class LotZoomPopup : BasePopupFrm
    {
        BTChartUC Chart;

        public LotZoomPopup(BTChartUC ChartParent)
        {
            InitializeComponent();

            Chart = ChartParent;
            InitializeLayout();

            bckbGroupZoom.Checked = Chart.IsShowByGroupZoom;
        }

        public void InitializeLayout()
        {
            try
            {
                Image bulletImg = CommonUtility.GetImage(Definition.BUTTON_KEY_BULLET);
                this.blblbullet01.Image = bulletImg;
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }
        }

        private void bcb_Kind_SelectedValueChanged(object sender, EventArgs e)
        {
            if (bcb_Kind.Text == "Vertical")
            {
                this.Chart.Get_Chart().ZoomDirection = Steema.TeeChart.ZoomDirections.Vertical;
                this.Close();
            }
            else if(bcb_Kind.Text == "Horizontal")
            {
                this.Chart.Get_Chart().ZoomDirection = Steema.TeeChart.ZoomDirections.Horizontal;
                this.Close();
            }
            else if (bcb_Kind.Text == "Both")
            {
                this.Chart.Get_Chart().ZoomDirection = Steema.TeeChart.ZoomDirections.Both;
                this.Close();
            }
        }

        private void bckbGroupZoom_CheckedChanged(object sender, EventArgs e)
        {
            Chart.IsShowByGroupZoom = ((BCheckBox) sender).Checked;
        }
    }
}
