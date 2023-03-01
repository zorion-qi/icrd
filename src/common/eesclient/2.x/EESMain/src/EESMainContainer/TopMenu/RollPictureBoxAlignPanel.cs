using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Collections;


namespace EESMainContainer
{
    public partial class RollPictureBoxAlignPanel : System.Windows.Forms.Panel
    {
        private System.Windows.Forms.HorizontalAlignment _Align = System.Windows.Forms.HorizontalAlignment.Center;
        private int _Space = 50;
        public RollPictureBoxAlignPanel()
        {
            InitializeComponent();
        }

        public System.Windows.Forms.HorizontalAlignment Align
        {
            get { return _Align; }
            set { _Align = value; ShowAlign(); }
        }
        public int Space
        {
            get { return _Space; }
            set { _Space = value; }
        }

        public RollPictureBoxAlignPanel(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
        public void ShowAlign()
        {
            int iAllWidth = 0;
            SortedList stlObject = new SortedList();

            for (int i = 0; i < this.Controls.Count; i++)
            {
                stlObject.Add(this.Controls[i].Left.ToString().PadLeft(5, '0'), this.Controls[i]);
                iAllWidth += this.Controls[i].Width;
            }

            int iRemainSpace = this.Width - iAllWidth-this.Padding.Left -this.Padding.Right;

            int iSpace = 0;
            if (iRemainSpace > 0 && this.Controls.Count>=2)
            {
                iSpace = iRemainSpace / (this.Controls.Count - 1);
            }

            if (_Align == System.Windows.Forms.HorizontalAlignment.Center)
            {
                int iLastPos = 0;
                for (int i = 0; i < stlObject.Count; i++)
                {
                    System.Windows.Forms.Control control = (System.Windows.Forms.Control)stlObject.GetByIndex(i);

                    control.Left = iLastPos;
                    iLastPos += control.Width + iSpace;
                }
            }
            else if (_Align == System.Windows.Forms.HorizontalAlignment.Left)
            {
                int iLastPos = 0;
                for (int i = 0; i < stlObject.Count; i++)
                {
                    System.Windows.Forms.Control control = (System.Windows.Forms.Control)stlObject.GetByIndex(i);

                    control.Left = iLastPos;
                    iLastPos += control.Width + _Space;
                }
            }

        }
    }
}
