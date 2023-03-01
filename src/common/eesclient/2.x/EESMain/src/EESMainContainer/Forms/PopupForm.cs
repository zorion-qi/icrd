using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EESMainContainer
{
    public partial class PopupForm : System.Windows.Forms.Form
    {
        private WindowFormUtil _WFUtil = new WindowFormUtil();
        private string _Title = "Title";
        public PopupForm()
        {
            InitializeComponent();
            ControlEvent();
            this.AutoScaleMode = AutoScaleMode.None;
        }
        private void ControlEvent()
        {

            //_WFUtil.TopControls.Add(picTop_Middle);
            _WFUtil.TopLeftControl.Add(picTop_Left);
            _WFUtil.TopRightControls.Add(picTop_Right);
            _WFUtil.LeftControls.Add(picLeft);
            _WFUtil.RightControls.Add(picRight);
            _WFUtil.BottomControls.Add(picBottom_Midlle);
            _WFUtil.BottomLeftControl.Add(picBottom_Left);
            _WFUtil.BottomRightControls.Add(picBottom_Right);

            _WFUtil.MoveControls.Add(pnlTop_Middle);

            _WFUtil.SetButtonControl(rpicMinimize, rpicNormal, rpicMaximize, rpicClose);
            _WFUtil.Form = this;

            _WFUtil.Running();


        }
        public string Title
        {
            get { return _Title; }
            set { _Title = value; Invalidate(); }
        }
        public bool FixSize
        {
            get { return _WFUtil.FixSize; }
            set { _WFUtil.FixSize = value; }
        }
        private void pnlTop_Middle_Paint(object sender, PaintEventArgs e)
        {
            Font font = new Font("Tahoma", 13, FontStyle.Bold, GraphicsUnit.Pixel);
            System.Drawing.StringFormat sf = new System.Drawing.StringFormat(System.Drawing.StringFormatFlags.DisplayFormatControl);
            System.Drawing.SizeF sizef = e.Graphics.MeasureString(_Title, font, Int32.MaxValue, sf);

            //pnlTop_Middle.Width = (int)sizef.Width + 5;
            float x = 0;
            float y = (pnlTop_Middle.Height-7) / 2 - sizef.Height / 2 +7;
            //e.Graphics.DrawString(_Title, font, new System.Drawing.SolidBrush(Color.Black), x + 1, y + 1);
            //e.Graphics.DrawString(_Title, font, new System.Drawing.SolidBrush(Color.White), x, y);

            e.Graphics.DrawString(_Title, font, new System.Drawing.SolidBrush(Color.FromArgb(7, 92, 166)), x, y);
        }
    }
}