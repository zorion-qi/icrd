using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using BISTel.PeakPerformance.Client.CommonLibrary;
namespace EESMainContainer
{
    public partial class MenuList : UserControl
    {
        #region Variable
        private MenuItem _MenuItem = new MenuItem();
        private string _MenuName = "MenuName1";
        private int _SubMenuHeight = 20;
        private int _MaxWidth = 0;
        private bool _DisplaySubMenu = false;
        public delegate void ClickEventDelegate(object sender,string MainMenuName, object data);
        public event ClickEventDelegate ClickEvent;
        public event ClickEventDelegate DoubleClickEvent;
        public event EventHandler ClickMenuName;
        
        #endregion
        public MenuList()
        {
            InitializeComponent();
        }

        #region Property
        public MenuItem MenuItemList
        {
            get { return _MenuItem; }
            set { _MenuItem = value; }
        }
        public string MenuName
        {
            get { return _MenuName; }
            set { _MenuName = value; this.pnlMenuName.Text = value; }
        }
        public int MenuNameLeftMargin
        {
            get { return pnlMenuName.LeftMargin; }
            set { pnlMenuName.LeftMargin = value; }
        }
        public bool DisplaySubMenu
        {
            get { return _DisplaySubMenu; }
            set 
            { 
                _DisplaySubMenu = value;

                if (ClickMenuName != null)
                    ClickMenuName(this,new EventArgs());
                ShowSubMenu(value);
            
            }
        }
        public int MaxWidth
        {
            get 
            {
                if (_DisplaySubMenu)
                    return _MaxWidth;
                else
                    return pnlMenuName.MaxWidth;
            }
        }
        private Image _ImageMenuTitleBack = null;
        private Image _ImageSubMenu = null;
        private Image _ImageSubMenuRollOver = null;
        private Image _ImageSubMenuBack = null;
        public Image ImageMenuTitleBack
        {
            set
            {
                _ImageMenuTitleBack = value;
                if (value != null)
                {
                    pnlMenuName.BackgroundImage = _ImageMenuTitleBack;
                }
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
        #endregion

        #region Public
        public void DrawMenu()
        {

            //foreach (Control control in pnlSubMenu.Controls)
            //{
            //    if (control is TextPanel)
            //    {
            //        TextPanel deleteTP = (TextPanel)control;
            //        control.Dispose();
            //    }
                
            //}
            _MaxWidth = 0;
            for (int i = 0; i < _MenuItem.MenuItems.Count; i++)
            {
                TextPanel tp = new TextPanel();
                pnlSubMenu.Controls.Add(tp);
                tp.Height = _SubMenuHeight;
                tp.Dock = DockStyle.Top;
                tp.Text = _MenuItem.MenuItems[i].Text;
                tp.BringToFront();
                tp.Click += new EventHandler(tp_Click);
                tp.DoubleClick += new EventHandler(tp_DoubleClick);
                if (_ImageSubMenuBack != null)
                {
                    tp.BackgroundImage = _ImageSubMenuBack;
                }
                else
                {
                    tp.BackgroundImage = picTemp.Image;
                }
                tp.LeftMargin = 13;
                if (_ImageSubMenu != null)
                {
                    tp.Image = _ImageSubMenu;
                }
                else
                {
                    tp.Image = picImage.Image;
                }
                if (_ImageSubMenuRollOver != null)
                {
                    tp.ImageRollOver = _ImageSubMenuRollOver;
                }
                tp.Font = new Font("Tahoma", 11, FontStyle.Regular, GraphicsUnit.Pixel);
                tp.ForeColor = Color.FromArgb(255, 0,  107, 170 );
                tp.FontRollOver = new Font("Tahoma", 11, FontStyle.Bold, GraphicsUnit.Pixel);
                tp.ForeColorRollOver = Color.FromArgb(255, 0, 107, 170);
                if (_MaxWidth < tp.MaxWidth)
                    _MaxWidth = tp.MaxWidth;
            }

            if (_MaxWidth < pnlMenuName.MaxWidth)
                _MaxWidth = pnlMenuName.MaxWidth;

            ShowSubMenu(false);
        }

        private void tp_DoubleClick(object sender, EventArgs e)
        {
            if (DoubleClickEvent != null)
            {
                TextPanel tp = (TextPanel)sender;
                DoubleClickEvent(this, pnlMenuName.Text, tp.Text);
            }

        }

        private void tp_Click(object sender, EventArgs e)
        {
            if (ClickEvent != null)
            {
                TextPanel tp = (TextPanel)sender;
                ClickEvent(this,pnlMenuName.Text, tp.Text);
            }
        }
        #endregion

        private void pnlMenuName_Click(object sender, EventArgs e)
        {
            HeightControl();
            if (ClickMenuName != null)
                ClickMenuName(this, e);
        }
        private void ShowSubMenu(bool show)
        {
            if (!show)
            {
                this.Height = picTemp.Height;
                _DisplaySubMenu = false;
            }
            else
            {
                this.Height = (_MenuItem.MenuItems.Count) * _SubMenuHeight + picTemp.Height;
                _DisplaySubMenu = true;
            }

        }
        private void HeightControl()
        {
            if (this.Height > picTemp.Height + 10)
            {
                ShowSubMenu(false);
            }
            else
            {
                ShowSubMenu(true);
            }

        }

        private void pnlSubMenu_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void pnlSubMenu_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }
    }
}
