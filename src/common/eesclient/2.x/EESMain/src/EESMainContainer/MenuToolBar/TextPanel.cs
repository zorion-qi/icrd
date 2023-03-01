using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EESMainContainer
{
    public partial class TextPanel : System.Windows.Forms.Panel
    {

        #region Variable
        private string _Text = "Text";
        private int _LeftMargin = 3;
        private System.Drawing.Image _Image = null;
        private System.Drawing.Image _RollOverImage = null;
        private System.Drawing.Font _FontRollOver = new System.Drawing.Font("Tohoma", 12);
        private System.Drawing.Color _ForeColorRollOver = System.Drawing.Color.Black;
        private System.Drawing.Font _TempFont = new System.Drawing.Font("Tohoma", 12);
        private System.Drawing.Color _TempFontColor = System.Drawing.Color.Black;
        private int _MaxWidth = 0;
        private bool _IsRollOver = false;

        #endregion

        public TextPanel()
        {
            InitializeComponent();
            this.MouseHover += new EventHandler(TextPanel_MouseHover);
            this.MouseLeave += new EventHandler(TextPanel_MouseLeave);
            _TempFont = this.Font;
            _TempFontColor = this.ForeColor;
        }

        void TextPanel_MouseLeave(object sender, EventArgs e)
        {
            //this.Cursor = System.Windows.Forms.Cursors.Default;
            _TempFont = this.Font;
            _TempFontColor = this.ForeColor;
            _IsRollOver = false;
            Invalidate();
        }

        void TextPanel_MouseHover(object sender, EventArgs e)
        {
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            _TempFont = _FontRollOver;
            _TempFontColor = _ForeColorRollOver;
            _IsRollOver = true;
            Invalidate();
        }

        //public TextPanel(IContainer container)
        //{
        //    container.Add(this);

        //    InitializeComponent();
        //}

        #region Method

        [Browsable(true)]
        new public string Text
        {
            get { return _Text; }
            set { _Text = value; Invalidate(); }
        }
        public int LeftMargin
        {
            get { return _LeftMargin; }
            set { _LeftMargin = value; Invalidate(); }
        }
        public System.Drawing.Font FontRollOver
        {
            get { return _FontRollOver; }
            set { _FontRollOver = value; Invalidate(); }

        }
        public System.Drawing.Color ForeColorRollOver
        {
            get { return _ForeColorRollOver; }
            set { _ForeColorRollOver = value; Invalidate(); }
        }
        public int MaxWidth
        {
            get 
            {
                int iTextStart = 0;
                if (_Image != null)
                {

                    iTextStart = _LeftMargin + _Image.Width + 5;
                }
                else
                    iTextStart = _LeftMargin;

                System.Drawing.Graphics g = this.CreateGraphics();
                System.Drawing.StringFormat sf = new System.Drawing.StringFormat(System.Drawing.StringFormatFlags.DisplayFormatControl);
                System.Drawing.SizeF sizef = g.MeasureString(_Text, this.Font, Int32.MaxValue, sf);
                g.Dispose();

                _MaxWidth = iTextStart + (int)sizef.Width;
                return _MaxWidth;
            }
        }
        public System.Drawing.Image Image
        {
            get { return _Image; }
            set { _Image = value; Invalidate(); }
        }
        public System.Drawing.Image ImageRollOver
        {
            get { return _RollOverImage; }
            set { _RollOverImage = value; Invalidate(); }
        }
        #endregion

        public override System.Drawing.Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                _TempFont = value;
                Invalidate();
            }
        }
        public override System.Drawing.Color ForeColor
        {
            get
            {
                return base.ForeColor;
            }
            set
            {
                base.ForeColor = value;
                _TempFontColor = value;
                Invalidate();
            }
        }
        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            base.OnPaint(e);

            DrawData(e);
        }

        private void DrawData(System.Windows.Forms.PaintEventArgs e)
        {
            int iTextStart = 0;

            System.Drawing.Image image = _Image;

            if (_IsRollOver)
            {
                if(_RollOverImage!=null)
                    image = _RollOverImage;
            }

            if (image != null)
            {
                int iStartY = this.Height / 2 - image.Height / 2;

                e.Graphics.DrawImage(image, new System.Drawing.Point(_LeftMargin, iStartY));

                iTextStart = _LeftMargin + image.Width + 5;
            }
            else
                iTextStart = _LeftMargin;

            System.Drawing.StringFormat sf = new System.Drawing.StringFormat(System.Drawing.StringFormatFlags.DisplayFormatControl);
            System.Drawing.SizeF sizef = e.Graphics.MeasureString(_Text, this.Font, Int32.MaxValue, sf);

            e.Graphics.DrawString(_Text, _TempFont, new System.Drawing.SolidBrush(_TempFontColor), iTextStart, this.Height / 2 - sizef.Height / 2);

            _MaxWidth = iTextStart + (int)sizef.Width;
        }
    }
}
