using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Drawing;
namespace EESMainContainer
{
    public class WindowFormUtil
    {
        private enum PositionType
        {
            None,
            Top,
            Right,
            Bottom,
            left,
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight,
            Move
        }
        private Form _Form = null;
        private List<Control> _TopLeftControls = new List<Control>();
        private List<Control> _TopControls = new List<Control>();
        private List<Control> _TopRightControls = new List<Control>();
        private List<Control> _RightControls = new List<Control>();
        private List<Control> _BottomLeftControls = new List<Control>();
        private List<Control> _BottomControls = new List<Control>();
        private List<Control> _BottomRightControls = new List<Control>();
        private List<Control> _LeftControls = new List<Control>();

        private List<Control> _MoveControls = new List<Control>();

        
        private Control _Minimize = null;
        private Control _Maximize = null;
        private Control _Normal = null;
        private Control _Close = null;

        private Dictionary<Control, PositionType> _Controls = new Dictionary<Control, PositionType>();


        private FormWindowState _WindowState = FormWindowState.Normal;
        private Rectangle _PrePosition = new Rectangle(0, 0, 0, 0);

        private PositionType _PositionType = PositionType.None;

        private bool _FixSize = false;

        //Form Move
//        private bool bMouseClick = false;
        private int ClickPosX = 0;
        private int ClickPosY = 0;
        private int StartX = 0;
        private int StartY = 0;

        private int _Width = 0;
        private int _Height = 0;

        private bool _MouseDown = false;

        private bool _Resizable = true;

        private bool _IsMove = false;

        public List<Control> TopLeftControl
        {
            get { return _TopLeftControls; }
            set { _TopLeftControls = value; }
        }
        public List<Control> TopControls
        {
            get { return _TopControls; }
            set { _TopControls = value; }
        }
        public List<Control> TopRightControls
        {
            get { return _TopRightControls; }
            set { _TopRightControls = value; }
        }
        public List<Control> BottomRightControls
        {
            get { return _BottomRightControls; }
            set { _BottomRightControls = value; }
        }
        public List<Control> BottomLeftControl
        {
            get { return _BottomLeftControls; }
            set { _BottomLeftControls = value; }
        }
        public List<Control> RightControls
        {
            get { return _RightControls; }
            set { _RightControls = value; }
        }
        public List<Control> BottomControls
        {
            get { return _BottomControls; }
            set { _BottomControls = value; }
        }

        public List<Control> LeftControls
        {
            get { return _LeftControls; }
            set { _LeftControls = value; }
        }
        public List<Control> MoveControls
        {
            get { return _MoveControls; }
            set { _MoveControls = value; }
        }
        public bool FixSize
        {
            get { return _FixSize; }
            set { _FixSize = value; FixSizeAction(); }
        }
        public FormWindowState WindowState
        {
            get { return _WindowState; }
            set { _WindowState = value; WindowResize(); }
        }
        private void FixSizeAction()
        {
            if (_FixSize)
            {
                _Maximize.Visible = false;
                _Minimize.Visible = false;
                _Normal.Visible = false;
            }
            else
            {
                _Maximize.Visible = true;
                _Minimize.Visible = true;
                _Normal.Visible = true;

            }

        }
        public Form Form
        {
            get { return _Form; }
            set { _Form = value; }
        }
        public void SetButtonControl(Control minimize, Control normal, Control maximize, Control close)
        {
            _Minimize = minimize;
            _Maximize = maximize;
            _Normal = normal;
            _Close = close;
        }
        public void Running()
        {
            if (!_FixSize)
            {
                controlEvent(_TopLeftControls);
                controlEvent(_TopControls);
                controlEvent(_TopRightControls);
                controlEvent(_RightControls);
                controlEvent(_BottomRightControls);
                controlEvent(_BottomControls);
                controlEvent(_BottomLeftControls);
                controlEvent(_LeftControls);
            }
            controlEvent(_MoveControls);

            if (!_FixSize)
            {
                MakeMenuBuffer(PositionType.Top, _TopControls);
                MakeMenuBuffer(PositionType.TopLeft, _TopLeftControls);
                MakeMenuBuffer(PositionType.TopRight, _TopRightControls);
                MakeMenuBuffer(PositionType.Bottom, _BottomControls);
                MakeMenuBuffer(PositionType.BottomLeft, _BottomLeftControls);
                MakeMenuBuffer(PositionType.BottomRight, _BottomRightControls);
                MakeMenuBuffer(PositionType.left, _LeftControls);
                MakeMenuBuffer(PositionType.Right, _RightControls);
            }
            MakeMenuBuffer(PositionType.Move, _MoveControls);

            if (!_FixSize)
            {
                _Minimize.Click += new EventHandler(rpMinimize_Click);
                _Normal.Click += new EventHandler(rpNormal_Click);
                _Maximize.Click += new EventHandler(rpMaxium_Click);
            }
            _Close.Click += new EventHandler(_Close_Click);

            for (int i = 0; i < _MoveControls.Count; i++)
            {
                Control control = _MoveControls[i];
                control.DoubleClick += new EventHandler(Top_DoubleClick);
            }

        }

        private void _Close_Click(object sender, EventArgs e)
        {
            _Form.Close();
        }
        private void MakeMenuBuffer(PositionType positionType ,List<Control> controls)
        {
            for (int i = 0; i < controls.Count; i++)
            {
                Control control = controls[i];
                _Controls.Add(control, positionType);
            }
        }


        private void controlEvent(List<Control> controls)
        {
            for (int i = 0; i < controls.Count; i++)
            {
                Control control = controls[i];
                control.MouseHover += new EventHandler(control_MouseHover);
                control.MouseDown += new MouseEventHandler(control_MouseDown);
                control.MouseMove += new MouseEventHandler(control_MouseMove);
                control.MouseUp += new MouseEventHandler(control_MouseUp);
                control.MouseLeave += new EventHandler(control_MouseLeave);
            }
        }

        private void control_MouseDown(object sender, MouseEventArgs e)
        {
            if (!_Resizable)
                return;

            _MouseDown = true;
            ClickPosX = Control.MousePosition.X;
            ClickPosY = Control.MousePosition.Y;
            StartX = _Form.Left;
            StartY = _Form.Top;
            _Width = _Form.Width;
            _Height = _Form.Height;

            if (_PositionType == PositionType.Move)
                _IsMove = true;

        }
        private void control_MouseLeave(object sender, EventArgs e)
        {
            _Form.Cursor = Cursors.Default;
            _MouseDown = false;
            _IsMove = false;
        }
        
        private void control_MouseMove(object sender, MouseEventArgs e)
        {
            if (_MouseDown)
            {
                if (_IsMove)
                {
                    int x = Control.MousePosition.X - ClickPosX;
                    int y = Control.MousePosition.Y - ClickPosY;

                    //Rectangle rec = Screen.PrimaryScreen.WorkingArea;

                    //if (StartX + x > 0)
                        _Form.Left = StartX + x;
                    //if (StartY + y > 0)
                        _Form.Top = StartY + y;

                }
                else
                {
                    if (_FixSize)
                        return;

                    int x = Control.MousePosition.X - ClickPosX;
                    int y = Control.MousePosition.Y - ClickPosY;

                    if (_PositionType == PositionType.TopRight || _PositionType == PositionType.Right || _PositionType == PositionType.BottomRight)
                    {
                        if (ClickPosX - StartX + x > 10)
                            _Form.Width = ClickPosX - StartX + x;
                    }
                    if (_PositionType == PositionType.Bottom || _PositionType == PositionType.BottomRight || _PositionType == PositionType.BottomLeft)
                    {
                        if (ClickPosY - StartY + y > 10)
                            _Form.Height = ClickPosY - StartY + y;

                    }

                    if (_PositionType == PositionType.left || _PositionType == PositionType.TopLeft || _PositionType == PositionType.BottomLeft)
                    {
                        if (_Form.Width-( ClickPosX - StartX + x) > 10)
                        {
                            _Form.Width =_Width - (ClickPosX - StartX + x);
                            _Form.Left = Control.MousePosition.X;
                        }
                    }
                    if (_PositionType == PositionType.Top || _PositionType == PositionType.TopLeft || _PositionType == PositionType.TopRight)
                    {
                        if (_Form.Height - (ClickPosY - StartY + y) > 10)
                        {
                            _Form.Height =_Height- (ClickPosY - StartY + y);
                            _Form.Top = Control.MousePosition.Y;

                        }
                    }

                }
            }
        }

        private void control_MouseUp(object sender, MouseEventArgs e)
        {
            _MouseDown = false;
        }
        private void control_MouseHover(object sender, EventArgs e)
        {
            if (!_Resizable)
                return;



            _IsMove = false;
            Control control = (Control)sender;
            PositionType pt = _Controls[control];

            if (_FixSize && pt != PositionType.Move)
                return;

            
            switch(pt)
            {
                case PositionType.Top:
                    _PositionType = PositionType.Top;
                    control.Cursor = Cursors.SizeNS;
                    break;
                case PositionType.Bottom:
                    _PositionType = PositionType.Bottom;
                    control.Cursor = Cursors.SizeNS;
                    break;

                case PositionType.TopLeft:
                    _PositionType = PositionType.TopLeft;
                    control.Cursor = Cursors.SizeNWSE;
                    break;
                case PositionType.BottomRight:
                    _PositionType = PositionType.BottomRight;
                    control.Cursor = Cursors.SizeNWSE;
                    break;

                case PositionType.TopRight:
                    _PositionType = PositionType.TopRight;
                    control.Cursor = Cursors.SizeNESW;
                    break;
                case PositionType.BottomLeft:
                    _PositionType = PositionType.BottomLeft;
                    control.Cursor = Cursors.SizeNESW;
                    break;

                case PositionType.left:
                    _PositionType = PositionType.left;
                    control.Cursor = Cursors.SizeWE;
                    break;
                case PositionType.Right:
                    _PositionType = PositionType.Right;
                    control.Cursor = Cursors.SizeWE;
                    break;
                case PositionType.Move:
                    _PositionType = PositionType.Move;
                    _IsMove = true;
                    break;

            }

            
        }

        private void rpNormal_Click(object sender, EventArgs e)
        {
            //_Form.WindowState = FormWindowState.Maximized;
            _WindowState = FormWindowState.Maximized;

            WindowResize();

        }

        private void rpMaxium_Click(object sender, EventArgs e)
        {
            //_Form.WindowState = FormWindowState.Normal;
            _WindowState = FormWindowState.Normal;

            WindowResize();
        }

        private void rpMinimize_Click(object sender, EventArgs e)
        {
            _Form.WindowState = FormWindowState.Minimized;
            //다시 돌아 올때 원래 상태로 가야 하기 때문에 window Status는 변화 하지 않음
            
        }

        private void Top_DoubleClick(object sender, EventArgs e)
        {
            if (_WindowState == FormWindowState.Maximized)
                _WindowState = FormWindowState.Normal;
            else
                _WindowState = FormWindowState.Maximized;

            WindowResize();
        }
        private void WindowResize()
        {
            if (_WindowState == FormWindowState.Maximized)
            {
                _Maximize.Visible = true;
                _Normal.Visible = false;

                _PrePosition = new Rectangle(_Form.Left, _Form.Top, _Form.Width, _Form.Height);


                for (int i = 0; i < Screen.AllScreens.Length; i++)
                {
                    if (Screen.AllScreens[i].Bounds.Contains(_Form.Left, _Form.Top))
                    {
                        _Form.Left = Screen.AllScreens[i].WorkingArea.X;
                        _Form.Top = Screen.AllScreens[i].WorkingArea.Y;
                        _Form.Width = Screen.AllScreens[i].WorkingArea.Width;
                        _Form.Height = Screen.AllScreens[i].WorkingArea.Height;
                        break;
                    }
                }

                _Resizable = false;

            }
            else
            {
                _Maximize.Visible = false;
                _Normal.Visible = true;

                _Form.Left = _PrePosition.X;
                _Form.Top = _PrePosition.Y;
                _Form.Width = _PrePosition.Width;
                _Form.Height = _PrePosition.Height;

                _Resizable = true;
            }
        }

    }
}
