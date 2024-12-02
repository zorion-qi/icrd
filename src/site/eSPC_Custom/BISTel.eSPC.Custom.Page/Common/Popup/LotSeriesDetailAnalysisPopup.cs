using System;
using System.Drawing;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.eFDC.Common;

namespace BISTel.eSPC.Custom.Page.Common.Popup
{
    public partial class LotSeriesDetailAnalysisPopup : BasePopupFrm
    {
        public int ChartTypeNumVal = -1;

        public LotSeriesDetailAnalysisPopup()
        {
            InitializeComponent();

            InitializeLayout();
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
            bcb_Kind.Items.Clear();
            bcb_Kind.Items.Add("Initialize");
            bcb_Kind.Items.Add("Lot to Lot");
            bcb_Kind.Items.Add("Slot to Slot");
            bcb_Kind.Items.Add("Step to Step");
        }

        private void bcb_Kind_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChartTypeNumVal = bcb_Kind.SelectedIndex;
            Close();
        }
    }
}