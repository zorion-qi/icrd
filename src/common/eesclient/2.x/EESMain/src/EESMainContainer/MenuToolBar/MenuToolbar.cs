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
    public partial class MenuToolbar : UserControl
    {
        #region Variables
        private MenuItem _MenuItem = new MenuItem();
        private Image _Image = null;
        private bool _IsPinFix = true;
        private Size _Size = new Size(10, 10);
        private Form _form = null;
        private int _MaxWidth = 0;
        private Hashtable _MenuOpenListByAPP = new Hashtable();
        private string _AppName = "";
        private bool _ExpandAll = false;
        private string _Query = "";
        private string _DisplayMember = "";
        private string _ValueMember = "";


        public IntPtr _Handle = new IntPtr();



        public delegate void MenuClickDelegate(object sender, string MainMenuName,string menuName);
        public delegate void LogOutClickDelegate(object sender);
        public delegate void AreaComboChangeDelegate(object sender, string text);
        public event MenuClickDelegate MenuClick;
        public event MenuClickDelegate MenuDoubleClick;
        public event LogOutClickDelegate LogOutClick;
        public event AreaComboChangeDelegate AreaComboChange;
        #endregion
        public MenuToolbar()
        {
            InitializeComponent();
            this.Load += new EventHandler(MenuToolbar_Load);
            _Size = new Size(270, 499); //base.Size;
        }

        #region Event
        void MenuToolbar_Load(object sender, EventArgs e)
        {
            DrawMenu();
            pnlSlide.Width = 0;

            Control control = this.Parent;
            for (int i = 0; i < 20; i++)
            {
                if (control != null && control is Form)
                {
                    _form = (Form)control;
                    break;
                }
                control = control.Parent;

            }

        }

        void _ActivityHook_OnMouseActivity(object sender, MouseEventArgs e)
        {
            Rectangle rc = this.RectangleToScreen(this.ClientRectangle);
            
            if(rc.Contains(new Point(MousePosition.X,MousePosition.Y))==false)
            {
                MouseLeaveAction();
            }


        }
        private void ml_DoubleClickEvent(object sender, string menuName, object data)
        {
            if (MenuDoubleClick != null)
            {
                MenuDoubleClick(this, menuName, data.ToString());
            }

        }

        private void ml_ClickEvent(object sender, string menuName, object data)
        {
            if (MenuClick != null)
            {

                MenuClick(this, menuName, data.ToString());
            }
        }

        void ml_ClickMenuName(object sender, EventArgs e)
        {
            MenuResize();

            ArrayList arrSelectMenu = new ArrayList();
            if (_MenuOpenListByAPP.Contains(_AppName))
            {
                _MenuOpenListByAPP.Remove(_AppName);
            }

            for (int i = 0; i < this.pnlFill_Menu.Controls.Count; i++)
            {
                if (this.pnlFill_Menu.Controls[i] is MenuList)
                {
                    MenuList menuList = (MenuList)this.pnlFill_Menu.Controls[i];

                    if (menuList.DisplaySubMenu)
                    {
                        arrSelectMenu.Add(menuList.MenuName);
                    }

                }
            }
            _MenuOpenListByAPP.Add(_AppName, arrSelectMenu);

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
                //if (_ActivityHook == null)
                //{
                //    _ActivityHook = new UserActivityHook(_Handle);
                //    _ActivityHook.OnMouseActivity += new MouseEventHandler(_ActivityHook_OnMouseActivity);
                //}

                //_ActivityHook.Stop();

                timer1.Enabled = false;
            }
            else
            {
                picHide.Image = picPinAuto.Image;
                //if (_ActivityHook == null)
                //{
                //    _ActivityHook = new UserActivityHook(_Handle);
                //    _ActivityHook.OnMouseActivity += new MouseEventHandler(_ActivityHook_OnMouseActivity);
                //}
                //_ActivityHook.Start();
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
        private void picLogOut_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void picLogOut_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void picLogOut_Click(object sender, EventArgs e)
        {
            if (LogOutClick != null)
                LogOutClick(sender);
        }
        #endregion

        #region Util
        private void DrawMenu()
        {
            _IsPinFix = false;
            PinClickAction();
            MenuShowFromHide();


            this.SuspendLayout();
            this.pnlFill_Menu.Visible = false;
            for (int i = this.pnlFill_Menu.Controls.Count ; i > 0; i--)
            {
                Control control = this.pnlFill_Menu.Controls[i - 1];
                if (control is TextPanel)
                {
                    control.Dispose();
                }
                else if (control is MenuList)
                {
                    control.Dispose();
                }
            }

            pnlFill_Menu.Left = 0;
            pnlFill_Menu.Top = 0;

            ArrayList arrSelectMenu = new ArrayList();
            if (_MenuOpenListByAPP.Contains(_AppName))
            {
                arrSelectMenu = (ArrayList)_MenuOpenListByAPP[_AppName];
            }


            for (int i = 0; i < _MenuItem.MenuItems.Count; i++)
            {

                MenuList ml = new MenuList();
                ml.MenuItemList = _MenuItem.MenuItems[i];
                ml.MenuName = _MenuItem.MenuItems[i].Text;

                this.pnlFill_Menu.Controls.Add(ml);
                ml.Dock = DockStyle.Top;
                ml.BringToFront();
                
                if (_ImageMenuTitleBack != null)
                {
                    ml.ImageMenuTitleBack = _ImageMenuTitleBack;
                }
                if (_ImageSubMenu != null)
                {
                    ml.ImageSubMenu = _ImageSubMenu;
                }
                if (_ImageSubMenuRollOver != null)
                {
                    ml.ImageSubMenuRollOver = _ImageSubMenuRollOver;
                }
                if (_ImageSubMenuBack != null)
                {
                    ml.ImageSubMenuBack = _ImageSubMenuBack;
                }


                ml.DrawMenu();

                if (_ExpandAll)
                {
                    ml.DisplaySubMenu = true;
                }
                else if (arrSelectMenu.Contains(ml.MenuName))
                    ml.DisplaySubMenu = true;

                ml.ClickMenuName += new EventHandler(ml_ClickMenuName);
                ml.ClickEvent += new MenuList.ClickEventDelegate(ml_ClickEvent);
                ml.DoubleClickEvent += new MenuList.ClickEventDelegate(ml_DoubleClickEvent);



            }


            if (_MenuItem.MenuItems.Count == 1)
            {
                MenuList ml =(MenuList) this.pnlFill_Menu.Controls[0];
                ml.DisplaySubMenu = true;
            }

            MenuResize();
            this.pnlFill_Menu.Visible = true;
            ResumeLayout();
        }


        private void CalcuMaxWidth()
        {
            _MaxWidth = 0;
            for (int i = 0; i < this.pnlFill_Menu.Controls.Count; i++)
            {

                MenuList ml =(MenuList) this.pnlFill_Menu.Controls[i];

                if (_MaxWidth < ml.MaxWidth)
                    _MaxWidth = ml.MaxWidth;

            }

        }

        private void MenuResize()
        {
            int iHeight = 0;
            for (int i = 0; i < pnlFill_Menu.Controls.Count; i++)
            {
                MenuList ml = (MenuList)pnlFill_Menu.Controls[i];
                iHeight += ml.Height;
            }

            CalcuMaxWidth();

            pnlFill_Menu.Height = iHeight;
            if (_MaxWidth > pnlMenuPanel_Fill.Width)
                pnlFill_Menu.Width = _MaxWidth;
            else
                pnlFill_Menu.Width = pnlMenuPanel_Fill.Width;

        }

        private void MouseLeaveAction()
        {
            if (!_IsPinFix)
            {
                //pnlSlide.Width = 24;
                //pnlMenuPanel.Visible = false;
                //this.Width = 24;
                this.LeaveAction();
            }
        }

        private void LeaveAction()
        {
            pnlSlide.Width = 24;
            pnlMenuPanel.Visible = false;
            this.Width = 24;
        }

        #endregion        

        #region Property
        public string FirstMenuName
        {
            get
            {
                if (_MenuItem.MenuItems.Count > 0 && _MenuItem.MenuItems[0].MenuItems.Count > 0)
                    return _MenuItem.MenuItems[0].MenuItems[0].Text;
                return "";
            }
        }
        public string FirstMainMenuName
        {
            get
            {
                if (_MenuItem.MenuItems.Count > 0 && _MenuItem.MenuItems[0].MenuItems.Count > 0)
                    return _MenuItem.MenuItems[0].Text;
                return "";
            }
        }
        public bool ExpandAll
        {
            get { return _ExpandAll; }
            set { _ExpandAll = value; }
        }
        public MenuItem MenuItemList
        {
            get { return _MenuItem; }
            set { _MenuItem = value; DrawMenu(); }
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

        #region Public Method

        public void SetAreaCombEnable(bool bEnable)
        {
            bcboArea.Enabled = bEnable;
        }
        
        public void SetInformation(string info)
        {
            blblCall.Text = info;
        }
        public void SetUser(string userInfo)
        {
            blblName.Text = userInfo;
        }
        public void SetComboData(string query, string displayMember, string valueMember)
        {
            _Query = query;
            _DisplayMember = displayMember;
            _ValueMember = valueMember;
        }

        //Modify by mitchell 2008/06/09
        public void SetDefaultArea(string area)
        {
            LogHandler.LogWritePPCF(LogHandler.LogType.Trace, "LOADING", "Load area info...");
            if (bcboArea.Items.Count <= 0)
            {
                GetComboData();
                if (bcboArea.Items.Count > 0)
                {
                    try
                    {
                        bcboArea.Text = area;

                        if (AreaComboChange != null)
                            AreaComboChange(bcboArea, bcboArea.Text);

                    }
                    catch (Exception err)
                    {
                        Console.WriteLine(err.Message);
                    }
                }
            }
        }
        #endregion

        private void bcboArea_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (AreaComboChange != null)
                AreaComboChange(bcboArea, bcboArea.Text);

        }

        private void bcboArea_DropDown(object sender, EventArgs e)
        {
            if (bcboArea.Text == "ALL" || bcboArea.Text.Length == 0)
            {
                //Modify by mitchell 2008/06/09
                GetComboData();
            }
        }

        //Modify by mitchell 2008/06/09
        private void GetComboData()
        {
            if (_Query.Length > 0)
            {
                BISTel.PeakPerformance.Client.DBHandler.EESDataHandler dh = new BISTel.PeakPerformance.Client.DBHandler.EESDataHandler();
                DataSet ds = dh.Query(_Query, new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList());
                if (BISTel.PeakPerformance.Client.CommonLibrary.DSUtil.IsError(ds))
                {
                    return;
                }

                bcboArea.DataSource = ds.Tables[0];
                bcboArea.DisplayMember = _DisplayMember;
                bcboArea.ValueMember = _ValueMember;
            }

        }

        private void picSlide_Click(object sender, EventArgs e)
        {

        }

        private void picSlide_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.PixFix == true)
                MenuShowFromHide();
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

    }
}
