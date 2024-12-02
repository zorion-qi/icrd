using System;
using System.Drawing;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.eFDC.Common;

namespace BISTel.eSPC.Custom.Page.Common.Popup
{
    public partial class LotSelectSeriesPopup : BasePopupFrm
    {
        public int SelectedIndex;

        public LotSelectSeriesPopup()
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
            bcb_Kind.Items.Add("Series Shift Hori");
            bcb_Kind.Items.Add("Series Shift Vert");
            bcb_Kind.Items.Add("Same Start Point");
            bcb_Kind.Items.Add("Clear Shift");
        }

        private void bcb_Kind_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedIndex = bcb_Kind.SelectedIndex;
            Close();
        }
    }
}