using System.Web.Services;
using System.ComponentModel;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.PeakPerformance.Web.EES.WebService.EESWebService
{
	/// <summary>
	/// LogWebService의 요약 설명입니다.
	/// </summary>
	[WebService(Namespace = "http://tempuri.org/")]
	[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
	[ToolboxItem(false)]
	public class LogWebService : System.Web.Services.WebService
	{
		public LogWebService()
		{
			//CODEGEN: This call is required by the ASP.NET Web Services Designer
			InitializeComponent();
		}

		#region Component Designer generated code

		//Required by the Web Services Designer 
		private IContainer components = null;

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#endregion

		/// <summary>
		/// 클라이언트에 발생된 예외 로그를 서버에 기록합니다.
		/// </summary>
		/// <param name="message">로그 메시지 입니다.</param>
		/// <param name="Information">메시지외에 로그로 남길 정보를 담은 문자열 배열입니다.</param>
		[WebMethod]
		public void ExceptionLogWrite(string message, string[] Information)
		{
            if (Configuration.getInstance().LogWebServiceEncryption.Equals(true))
            {
                message = BISTel.PeakPerformance.Client.CommonLibrary.Crypto.DecryptStringAES(message, "1001-1002-1003-1004-1005-1006");
            }

			LogHandler.ExceptionLogWrite(message, Information);
		}
	}
}



