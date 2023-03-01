using System;
using System.Data;
using System.Configuration;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

namespace BISTel.PeakPerformance.Portal
{
    public class PasswordConverter : System.Web.UI.Page
    {
        public PasswordConverter()
        {

        }

        public string ConvertCrypto(string src) 
		{ 

			byte[] toByte = Encoding.ASCII.GetBytes(src); 

 

			return Convert.ToBase64String(toByte); 

		} 

		public string ConvertDeCripto(string crypto) 

		{ 

			byte[] fromByte = Convert.FromBase64String(crypto); 

 

			return System.Text.Encoding.ASCII.GetString(fromByte); 

		}
    }
}

