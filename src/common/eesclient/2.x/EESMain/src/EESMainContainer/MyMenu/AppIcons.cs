using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace EESMainContainer
{
    public partial class AppIcons : UserControl
    {
        #region Variable
        private MenuImages _MenuImages =new MenuImages();
        private Image _APPImage = null;
        private ToolTip _ToolTip = new ToolTip();
        private string _AppName = "";
        private PictureBox _PrePictureBox = null;

        public delegate void ClickMenuImageDelegate(object sender,string appName, string menuName);
        public delegate void ClickConfigDelegate(object sender, string appName);
        public event ClickMenuImageDelegate ClickMenuImage;
        public event ClickConfigDelegate ClickConfig;



        #endregion
        public AppIcons()
        {
            InitializeComponent();
        }

        #region Property
        public Image AppImage
        {
            get{return _APPImage;}
            set { _APPImage = value; picAppIcon.Image = value; }
        }
        public string AppName
        {
            get { return _AppName; }
            set { _AppName = value; }
        }
        [Browsable(false)]
        public MenuImages MenuImages
        {
            get { return _MenuImages; }
            set { _MenuImages = value; }
        }
        
        #endregion

        public void ShowImage()
        {
            _ToolTip.RemoveAll();
            foreach (Control control in pnlFill.Controls)
            {
                control.Dispose();
            }


            //3+pic1+ 3+ 3 + pic2
            //이렇게 구현 해야 되는데 Rollover시 Box를 2Pixel Image밖으로 보이게 하려고 아래와 같이 코딩됨.
            int iLastPos = 0;
            for (int i = 0; i < _MenuImages.Count; i++)
            {
                PictureBox pic = new PictureBox();
                pnlFill.Controls.Add(pic);

                try
                {
                    pic.Image = _MenuImages[i].Image;
                    pic.Tag = _MenuImages[i].MenuName;
                    pic.Width = pic.Image.Width + 4;
                    pic.Height = pic.Image.Height + 4;
                    pic.SizeMode = PictureBoxSizeMode.CenterImage;
                    pic.Left = (i + 1) * 1 + (pic.Width + 1) * i;
                    iLastPos = pic.Left + pic.Width + 1;
                    pic.Top = 3;
                    pic.BackColor = Color.Transparent;
                    pic.Click += new EventHandler(pic_Click);
                    pic.MouseHover += new EventHandler(pic_MouseHover);
                    pic.MouseLeave += new EventHandler(pic_MouseLeave);

                    _ToolTip.SetToolTip(pic, _MenuImages[i].MenuName);
                    _ToolTip.Active = true;
                }
                catch { }
            }

            this.Width = picAppIcon.Width + picRight.Width + picSpaceRight.Width + iLastPos;
        }

        void pic_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;
            pic.BorderStyle = BorderStyle.None;
            
        }

        void pic_MouseHover(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;
            pic.BorderStyle = BorderStyle.FixedSingle;
            if (_PrePictureBox != null && _PrePictureBox != pic)
                _PrePictureBox.BorderStyle = BorderStyle.None;
            _PrePictureBox = pic;
        }

        private void pic_Click(object sender, EventArgs e)
        {
            if (ClickMenuImage != null)
            {
                PictureBox pic = (PictureBox) sender;
                ClickMenuImage(this,this._AppName, pic.Tag.ToString());
            }
        }

        private void picAppIcon_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = System.Windows.Forms.Cursors.Hand;
        }

        private void picAppIcon_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = System.Windows.Forms.Cursors.Default;
        }

        private void picAppIcon_Click(object sender, EventArgs e)
        {
            if (ClickConfig != null)
                ClickConfig(this, this.AppName);
        }
    }
}
