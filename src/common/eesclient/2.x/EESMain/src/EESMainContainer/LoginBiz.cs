using System;
using System.Text;
using System.Windows.Forms;
using System.Data;
using BISTel.PeakPerformance.Client.CommonLibrary;
//using BISTel.Common.Page.Home;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.DataHandler;
using BISTel.PeakPerformance.Client.DBHandler;

namespace EESMainContainer
{
	public class LoginBiz
	{
		private const int Default_LockCount = 10;
		private readonly Control _UserID;
		private readonly Control _Password;
		private int _ChangeDate;
		private readonly Control _OkButton;
		private readonly Control _CancelButton;
		private readonly Form _Form;
		private readonly int lockCount;

		public LoginBiz( Form form, Control UserID, Control Password, Control OkButton, Control CancelButton, Control info )
		{
			string sPhone = Configuration.getInstance().CustomConfig( "phone" );
			info.Text = sPhone;

			_Form = form;
			_UserID = UserID;
			_Password = Password;
			_OkButton = OkButton;
			_CancelButton = CancelButton;

			TextBox tb = (TextBox)_Password;
			tb.PasswordChar = '*';

			_OkButton.Click += new EventHandler( _OkButton_Click );
			_CancelButton.Click += new EventHandler( _CancelButton_Click );
			_UserID.Leave += new EventHandler( _UserID_Leave );
			_UserID.KeyDown += new KeyEventHandler( _UserID_KeyDown );
			_Password.KeyDown += new KeyEventHandler( _Password_KeyDown );

			lockCount = Configuration.GetConfigValue( "configuration.general.maxloginfailcount", Default_LockCount );
		}

		private void _Password_KeyDown( object sender, KeyEventArgs e )
		{
			if ( e.KeyCode == Keys.Enter )
			{
				_OkButton_Click( sender, new EventArgs() );
			}
		}

		private void _UserID_KeyDown( object sender, KeyEventArgs e )
		{
			if ( e.KeyCode == Keys.Enter )
			{
				_Password.Focus();
			}
		}


		private void _UserID_Leave( object sender, EventArgs e )
		{
			_UserID.Text = Configuration.GetConfigValue( "configuration.general.useupperid", true ) ? _UserID.Text.ToUpper() : _UserID.Text;
		}

		private void _CancelButton_Click( object sender, EventArgs e )
		{
			Cancel();
		}

		private void _OkButton_Click( object sender, EventArgs e )
		{
			if ( LogOn() )
			{
                //Get EES Version
			    BISTel.PeakPerformance.Client.FacadeCallWS.CommonWebService.CommonWebService cw = new WebServiceController<BISTel.PeakPerformance.Client.FacadeCallWS.CommonWebService.CommonWebService>().Create();

                try
                {
                    GlobalDefinition.EESVersion = cw.GetEESCurrentVersion();
                }
                catch
                {
                    GlobalDefinition.EESVersion = "";
                }


				_Form.DialogResult = DialogResult.OK;
				_Form.Close();
			}
		}

		public bool CheckRelexTime( string userID )
		{
			LogHandler.LogWritePPCF( LogHandler.LogType.Trace, "LOADING", "Check last login" );

			EESDataHandler dh = new EESDataHandler();

			LinkedList whereData = new LinkedList();
			whereData.Add( "USER_ID", userID );

			//Last Login Check
			StringBuilder sb = new StringBuilder();
			sb.Append( " SELECT FLOOR ( SYSDATE - TO_DATE (TO_CHAR (LOGIN_DTTS, 'YYYYMMDDHH24MISS'), 'YYYY:MM:DD HH24miss')) LAST_LOGIN  " );
			sb.Append( " FROM USER_MST_PP A, EES_LOGIN_HST_PP B  " );
			sb.Append( " WHERE A.USER_ID=:USER_ID AND A.RAWID = B.CREATE_BY " );
			sb.Append( " ORDER BY LAST_LOGIN " );

			try
			{
				DataSet dsLastLogin = dh.Query( sb.ToString(), whereData );

				if ( dsLastLogin != null && dsLastLogin.Tables.Count > 1 && dsLastLogin.Tables[ 0 ].Rows.Count > 0 )
				{
					int iLastLoginDay = Int32.Parse( dsLastLogin.Tables[ 0 ].Rows[ 0 ][ "LAST_LOGIN" ].ToString() );
					if ( iLastLoginDay >= 180 )
					{
						MSGHandler.DisplayMessage( MSGType.Warning, "GENERAL_NOT_USE_6MONTH", null, null );
						return SaveLock( userID );
					}
				}

			}
			catch ( Exception ex )
			{
				MSGHandler.DisplayMessage( MSGType.Error, ex.Message );
				return false;
			}
			return true;
		}
		private static bool SaveLock( string userID )
		{
			LogHandler.LogWritePPCF( LogHandler.LogType.Trace, "LOADING", "Save Lock process..." );

			EESDataHandler dh = new EESDataHandler();

			LinkedList fieldData = new LinkedList();
			LinkedList whereData = new LinkedList();

			fieldData.Add( "LOCKED_YN", "Y" );
			whereData.Add( "USER_ID", userID );

			dh.Update( "USER_MST_PP", fieldData, "WHERE USER_ID=:USER_ID", whereData );
			DataSet dsResult = dh.Execute();
			if ( DSUtil.GetResultSucceed( dsResult ) != 1 )
			{
				MSGHandler.DisplayMessage( MSGType.Error, DSUtil.GetResultMsg( dsResult ) );
				return false;
			}
			return false;

		}
		//Modiby by Mitchell 2008/08/01
		private static int SaveLoginFailInfo( string userID, bool isClear )
		{
			LogHandler.LogWritePPCF( LogHandler.LogType.Trace, "LOADING", "Check fail count" );

			EESDataHandler dh = new EESDataHandler();

			LinkedList whereData = new LinkedList();
			whereData.Add( "USER_ID", userID );
			//Last Login Check

			try
			{
				LinkedList fieldData = new LinkedList();
				if ( isClear==false )
					fieldData.Add( "PASSWORD_FAIL_COUNT+PASSWORD_FAIL_COUNT+1", "" );
				else
					fieldData.Add( "PASSWORD_FAIL_COUNT", "0" );
				dh.Update( "USER_MST_PP", fieldData, "WHERE USER_ID=:USER_ID", whereData );
				DataSet dsResult = dh.Execute();
				if ( DSUtil.GetResultSucceed( dsResult ) != 1 )
				{
					MSGHandler.DisplayMessage( MSGType.Error, DSUtil.GetResultMsg( dsResult ) );
					return -1;
				}

				dsResult = dh.Query( "SELECT PASSWORD_FAIL_COUNT FROM USER_MST_PP WHERE USER_ID=:USER_ID", whereData );
				if ( DSUtil.GetResultSucceed( dsResult ) != 1 )
				{
					MSGHandler.DisplayMessage( MSGType.Error, DSUtil.GetResultMsg( dsResult ) );
					return -1;
				}

				if ( dsResult != null && dsResult.Tables.Count > 0 && dsResult.Tables[ 0 ].Rows.Count > 0 )
				{
					return int.Parse( dsResult.Tables[ 0 ].Rows[ 0 ][ "PASSWORD_FAIL_COUNT" ].ToString() );
				}

			}
			catch ( Exception ex )
			{
				// show message;
				MSGHandler.DisplayMessage( MSGType.Error, ex.Message );
				return -1;
			}
			return 0;
		}

		public bool LogOn()
		{
			LogHandler.LogWritePPCF( LogHandler.LogType.Trace, "LOADING", "Login - start" );

			EESDataHandler dh = new EESDataHandler();

			LinkedList whereData = new LinkedList();
			whereData.Add( "USER_ID", _UserID.Text );

			if ( CheckRelexTime( _UserID.Text ) == false )
				return false;

			//if (!(Definition.isDevelopExecute() && _Password.Text.Length == 0 && Configuration.Instance.Container.AutoLogIn))
			whereData.Add( "PASSWORD", ConvertCrypto( _Password.Text ) );

			StringBuilder sbQuery = new StringBuilder();
			sbQuery.Append( "SELECT A.RAWID, A.USER_NAME, A.USER_ID, A.LOCATION_RAWID, A.AREA_RAWID,   " );
			sbQuery.Append( "       FLOOR ( SYSDATE - TO_DATE (TO_CHAR (password_ch_dtts, 'YYYYMMDDHH24MISS'), " );
			sbQuery.Append( "       'YYYY:MM:DD HH24miss')) CHANGE_DATE, " );
			sbQuery.Append( "       (SELECT AREA FROM AREA_MST_PP " );
			sbQuery.Append( "         WHERE RAWID=A.AREA_RAWID) AREA, " );
			sbQuery.Append( "       (SELECT LINE FROM LOCATION_MST_PP  " );
			sbQuery.Append( "         WHERE RAWID = A.LOCATION_RAWID) LINE, " );
			sbQuery.Append( "       C.RAWID SDWT_RAWID, C.SDWT_NAME SDWT, A.EMAILADDRESS, " );
			sbQuery.Append( "       A.LOCKED_YN " );
			sbQuery.Append( "  FROM USER_MST_PP A, " );
			sbQuery.Append( "       SDWT_LINK_USER_MST_PP B, " );
			sbQuery.Append( "       SDWT_MST_PP C " );
			sbQuery.Append( " WHERE A.RAWID = B.USER_RAWID (+) " );
			sbQuery.Append( "   AND B.SDWT_RAWID = C.RAWID (+) " );
			sbQuery.Append( "   AND USER_ID = :USER_ID " );

			//if (!(Definition.isDevelopExecute() && _Password.Text.Length == 0 && Configuration.Instance.Container.AutoLogIn))
			sbQuery.Append( "   AND PASSWORD = :PASSWORD " );

			DataSet ds;
			try
			{
				ds = dh.Query( sbQuery.ToString(), whereData );
			}
			catch ( Exception ex )
			{
				MSGHandler.DisplayMessage( MSGType.Error, ex.Message );
				return false;
			}

			if ( ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[ 0 ].Rows.Count > 0 )
			{
				LogHandler.LogWritePPCF( LogHandler.LogType.Trace, "LOADING", "Login - success" );

				SessionData sd = new SessionData( ds.Tables[ 0 ].Rows[ 0 ] );

				SaveLoginFailInfo( _UserID.Text, true );
				if ( ds.Tables[ 0 ].Rows[ 0 ][ "LOCKED_YN" ].ToString() == "Y" )
				{
					MSGHandler.DisplayMessage( MSGType.Warning, "GENERAL_USERID_LOCKED", null, null );
					return false;
				}

				try
				{
					if ( ds.Tables[ 0 ].Rows[ 0 ][ "CHANGE_DATE" ] != DBNull.Value )
						_ChangeDate = Int32.Parse( ds.Tables[ 0 ].Rows[ 0 ][ "CHANGE_DATE" ].ToString() );
				}
				catch
				{
					_ChangeDate = 0;
				}

				Definition._SessionData = sd;
				//if (Definition.isDevelopExecute() && Configuration.Instance.Container.AutoLogIn) 
				//{
				//    _Form.DialogResult = DialogResult.OK;
				//    return true;
				//}

				if ( _Password.Text == "1" || _ChangeDate >= 90 )
				{

					ChangePasswordPopUp _changePasswordPopup = new ChangePasswordPopUp();
					_changePasswordPopup.Session = sd;

					_changePasswordPopup.InitializePopUp();
					_changePasswordPopup.ShowDialog();

					return _changePasswordPopup.DialogResult == DialogResult.OK;
				}

				return true;
			}

			int iFailCount = SaveLoginFailInfo( _UserID.Text, false );
			if ( iFailCount == -1 )
				return false;

			if ( lockCount > 0 && iFailCount >= lockCount && !_UserID.Text.ToUpper().Equals( "SA" ) )
			{
				MSGHandler.DisplayMessage( MSGType.Error, "GLOBAL_INFO_AUTHENTICATION_PASSWORD_FAIL_LOCKED", new string[] { lockCount.ToString() }, null );
				SaveLock( _UserID.Text );
			}
			else if ( lockCount > 0 && iFailCount > 0 && !_UserID.Text.ToUpper().Equals( "SA" ) )
			{
				MSGHandler.DisplayMessage( MSGType.Error, "GLOBAL_INFO_AUTHENTICATION_PASSWORD_FAIL_COUNT", new string[] { iFailCount.ToString() }, null );
			}
			else
				MSGHandler.DisplayMessage( MSGType.Error, "GLOBAL_INFO_AUTHENTICATION_FAIL", null, null );
			return false;
		}

		private static void Cancel()
		{
			Environment.Exit( -1 );
		}

		private static string ConvertCrypto( string src )
		{
			return Convert.ToBase64String( Encoding.ASCII.GetBytes( src ) );
		}
	}
}
