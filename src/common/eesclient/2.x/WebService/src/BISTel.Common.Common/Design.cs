using System;
using System.Reflection;
using System.Runtime.CompilerServices;

using BISTel.PeakPerformance.Client.CommonLibrary;


namespace BISTel.Common.Common
{
    [Serializable]
    public static class Design
    {
        static Design()
        {
            TitlePanelTopPadding = 5;
            ButtonListRightMargin = 25;
        }

        private static int _titlepaneltoppadding;
        public static int TitlePanelTopPadding
        {
            get
            {
                return _titlepaneltoppadding;
            }
            set
            {
                _titlepaneltoppadding = value;
            }
        }

        private static int _buttonlistrightmargin;
        public static int ButtonListRightMargin
        {
            get
            {
                return _buttonlistrightmargin;
            }
            set
            {
                _buttonlistrightmargin = value;
            }
        }

    }
}
