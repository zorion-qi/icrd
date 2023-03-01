using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EESMainContainer
{
    public partial class RollPictureBox : System.Windows.Forms.PictureBox
    {
        private System.Drawing.Image _Image = null;
        private System.Drawing.Image _RolImage = null;
        private int _Order = 0;
        public RollPictureBox()
        {
            InitializeComponent();
        }
        protected override void OnMouseHover(EventArgs e)
        {
            this.Cursor = System.Windows.Forms.Cursors.Hand;

            if (_RolImage != null)
                base.Image = _RolImage;
            base.OnMouseHover(e);
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            this.Cursor = System.Windows.Forms.Cursors.Default;
            if (_Image != null)
                base.Image = _Image;
            base.OnMouseLeave(e);
        }


        public RollPictureBox(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
        public new System.Drawing.Image Image
        {
            get { return base.Image; }
            set 
            { 
                base.Image = value;
                _Image = value;
            }
        }
        public System.Drawing.Image ImageRollOver
        {
            get { return _RolImage; }
            set { _RolImage = value; }
        }
        public int Order
        {
            get { return _Order; }
            set { _Order = value; }
        }
    }
}
