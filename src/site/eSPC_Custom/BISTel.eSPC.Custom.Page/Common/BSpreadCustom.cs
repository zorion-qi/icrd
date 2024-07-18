using BISTel.PeakPerformance.Client.BISTelControl;
using FarPoint.Win.Spread;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BISTel.eSPC.Custom.Page.Common
{
    public class BSpreadCustom : BSpread
    {

        private SpreadFilterCustom _SpreadFilter;

        public BSpreadCustom():base()
        {

            _SpreadFilter = new SpreadFilterCustom(this);
        }

        public SpreadFilterCustom SpreadFilter { get { return _SpreadFilter; } }

        public BSpreadCustom(LegacyBehaviors legacyBehaviors):base(legacyBehaviors)
        {
            _SpreadFilter = new SpreadFilterCustom(this);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.F:
                        if (SearchFilterKey)
                        {
                            _SpreadFilter.Visible = !_SpreadFilter.Visible;
                        }
                        break;
                    default:
                        base.OnKeyDown(e);
                        break;
                }
            }
            else
            {
                base.OnKeyDown(e);
            }
        }
    }
}
