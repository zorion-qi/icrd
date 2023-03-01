using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;

namespace EESMainContainer.DCBar
{
    public partial class DynamicConditionbar : UserControl
    {
        #region Variables
        
        private Image _Image = null;
        private bool _IsPinFix = true;
        private Size _Size = new Size(10, 10);
        //private int _MaxWidth = 0;
        private Hashtable _MenuOpenListByAPP = new Hashtable();
        private string _AppName = "";
        private bool _ExpandAll = false;
        private bool _FirstHide = true;
        //private ADynamicCondition _dcCondition = null;

        public IntPtr _Handle = new IntPtr();

        #endregion
        public DynamicConditionbar()
        {
            InitializeComponent();
            this.Load += new EventHandler(DynamicConditionbar_Load); // new EventHandler(MenuToolbar_Load);
            _Size = new Size(270, 499); //base.Size;
//            pnlFill_DC.Dock = DockStyle.Fill;
        }

        #region Event

        void DynamicConditionbar_Load(object sender, EventArgs e)
        {
            pnlSlide.Width = 0;
        }

        private void picHide_Click(object sender, EventArgs e)
        {
            PinClickAction();
        }
        private void PinClickAction()
        {
            if (System.Diagnostics.Process.GetCurrentProcess().ProcessName.ToLower() == "devenv")
                return;

            _IsPinFix = !_IsPinFix;

            PinFixAction();

        }

        private void PinFixAction()
        {
            if (_IsPinFix)
            {
                picHide.Image = picPinFix.Image;

                timer1.Enabled = false;
                _FirstHide = true;
            }
            else
            {
                picHide.Image = picPinAuto.Image;
                timer1.Enabled = true;
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            Rectangle rc = this.RectangleToScreen(this.ClientRectangle);

            if (rc.Contains(new Point(MousePosition.X, MousePosition.Y)) == false)
            {
                MouseLeaveAction();
            }
        }

        private void picSlide_MouseHover(object sender, EventArgs e)
        {
            if (this.PixFix == false)
                MenuShowFromHide();
        }
        private void MenuShowFromHide()
        {
            pnlSlide.Width = 0;
            pnlMenuPanel.Visible = true;
            this.Width = _Size.Width;
            

        }

        #endregion

        #region Util

        //private void CalcuMaxWidth()
        //{
        //    _MaxWidth = 0;
        //}

        //private void MenuResize()
        //{
        //    int iHeight = 0;
        //    CalcuMaxWidth();

        //    pnlFill_DC.Height = iHeight;
        //    if (_MaxWidth > pnlDCPanel_Fill.Width)
        //        pnlFill_DC.Width = _MaxWidth;
        //    else
        //        pnlFill_DC.Width = pnlDCPanel_Fill.Width;

        //}

        private void MouseLeaveAction()
        {
            if (!_IsPinFix)
            {
                LeaveAction();
            }

        }

        private void LeaveAction()
        {
            if (_FirstHide)
                _Size = new Size(this.Width, this.Height);
            _FirstHide = false;

            if (this.Width != 0)
            {
                pnlSlide.Width = 24;
                pnlMenuPanel.Visible = false;
                this.Width = 24;
            }
        }

        #endregion        

        public void SetDynamicCondition(ADynamicCondition dc)
        {
            pnlFill_DC.Controls.Clear();

            if (dc == null)
            {
                if (this.Width != 0)
                {
                    if(pnlMenuPanel.Visible)
                        _Size = new Size(this.Width, this.Height);
                }
                this.Width = 0;


                return;
            }

            if (this.Width == 0)
            {
                MenuShowFromHide();
            }

            pnlFill_DC.Controls.Add(dc);
            dc.Dock = DockStyle.Fill;

            //BISTel.PeakPerformance.Client.BaseUserCtrl.ControlHandler.getInstance().SetControlStyle(dc);
            //BISTel.PeakPerformance.Client.BaseUserCtrl.ControlHandler.getInstance().SetMultiLanguage(dc);
        }

        #region Property

        public bool ExpandAll
        {
            get { return _ExpandAll; }
            set { _ExpandAll = value; }
        }

        public Image ImageApplication
        {
            get { return _Image; }
            set 
            {
                if (value != null)
                {
                    _Image = value;
                    picApp.Image = value;
                }
            }
        }
        public string AppName
        {
            get { return _AppName; }
            set { _AppName = value; }
        }
        private Image _ImageApplicationFill = null;
        private Image _ImagePinAuto = null;
        private Image _ImagePinFix = null;
        private Image _ImageViewTab = null;
        private Image _ImageMenuTitleBack = null;
        private Image _ImageSubMenu = null;
        private Image _ImageSubMenuRollOver = null;
        private Image _ImageSubMenuBack = null;

        public Image ImageApplicationFill
        {
            set
            {
                if (value != null)
                {
                    _ImageApplicationFill = value;
                    picAppFill.Image = value;
                }
            }

        }
        public Image ImagePinAuto
        {
            set
            {
                if (value != null)
                {
                    _ImagePinAuto = value;
                    picPinAuto.Image = value;
                }
            }

        }
        public Image ImagePinFix
        {
            set
            {
                if (value != null)
                {
                    _ImagePinFix = value;
                    picPinFix.Image = value;
                    if (_IsPinFix)
                        picHide.Image = picPinFix.Image;
                }
            }

        }
        public Image ImageViewTab
        {
            set
            {
                if (value != null)
                {
                    _ImageViewTab = value;
                    picSlide.Image = value;
                }
            }

        }
        public Image ImageMenuTitleBack
        {
            set
            {
                _ImageMenuTitleBack = value;
            }

        }
        public Image ImageSubMenu
        {
            set
            {
                _ImageSubMenu = value;
            }

        }
        public Image ImageSubMenuRollOver
        {
            set
            {
                _ImageSubMenuRollOver = value;
            }

        }
        public Image ImageSubMenuBack
        {
            set
            {
                _ImageSubMenuBack = value;
            }

        }
        public new Size Size
        {
            get { return base.Size; }
            set { base.Size = value; _Size = value; }
        }
        public bool PixFix
        {
            get { return _IsPinFix; }
            set { _IsPinFix = value; PinFixAction(); }
        }

        #endregion

        private void DynamicConditionbar_Resize(object sender, EventArgs e)
        {
            //this.Invalidate();
            this.Refresh();
        }

        private void picApp_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.PixFix == true)
                LeaveAction();
        }

        private void picAppFill_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.PixFix == true)
                LeaveAction();
        }

        private void picSlide_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.PixFix == true)
                MenuShowFromHide();
        }
    }
}
