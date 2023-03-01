using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Collections;

namespace EESMainContainer
{
    public class MenuImage
    {
        private Image _Image = null;
        private string _MenuName = "";
        public MenuImage()
        {

        }
        public MenuImage(string menuName,Image image)
        {
            _MenuName = menuName;
            _Image = image;
        }
        public Image Image
        {
            get { return _Image; }
            set { _Image = value; }
        }
        public string MenuName
        {
            get { return _MenuName; }
            set { _MenuName = value; }
        }
    }
    public class MenuImages:System.Collections.ArrayList
    {
        public int Add(MenuImage value)
        {
            return base.Add(value);
        }

        public void Remove(MenuImage obj)
        {
            base.Remove(obj);
        }

        public new MenuImage this[int index]
        {
            get
            {
                return (MenuImage) base[index];
            }
            set
            {
                base[index] = value;
            }
        }

    }
}
