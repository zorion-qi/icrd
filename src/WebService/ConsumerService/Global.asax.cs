using System;
using System.Collections;
using System.ComponentModel;
using System.Web;
using System.Web.SessionState;


using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using System.Runtime.Remoting.Lifetime;

namespace ConsumerService 
{
	/// <summary>
	/// ConsumerConnectionData class holds data about each connection to the DCP Manager, the
	/// session ID and the callback pointer.  It also contains a static method for session Hash code
	/// calculation.
	/// </summary>
	public class ConsumerConnectionData
	{
		/// <summary>
		/// Public ConsumerConnectionData constructor
		/// </summary>
		/// <param name="sessionID">Session ID</param>
		/// <param name="clientID">Connecting client ID</param>
		/// <param name="cb">IConnection interface callback pointer</param>
		public ConsumerConnectionData(string sessionID, string clientID, string eqName, ConsumerConnection.IConnection cb)
		{
			m_sessionID = sessionID;
			m_clientID = clientID;
			m_eqName = eqName;
			m_sessionHash = GetSessionHash(sessionID);
			m_cb = cb;
		}

		/// <summary>
		/// Calculate hash code for a given session ID
		/// </summary>
		/// <param name="sessionID">Session ID</param>
		/// <returns>byte[] hash code</returns>
		static public byte[] GetSessionHash(string sessionID)
		{
			byte[] tmp = System.Text.Encoding.UTF8.GetBytes(sessionID);
			System.Security.Cryptography.SHA1 sha = new System.Security.Cryptography.SHA1CryptoServiceProvider(); 
			return sha.ComputeHash(tmp);
		}

		public string m_sessionID;
		public string m_clientID;
		public string m_eqName;
		public byte[] m_sessionHash;
		public ConsumerConnection.IConnection m_cb;
	}

	/// <summary>
	/// ConsumerConnectionSrv implements IConsumerConnection interface and handles all requests from
	/// DCP Manager to the Consumer.
	/// </summary>
	public class ConsumerConnectionSrv : MarshalByRefObject, ConsumerConnection.IConsumerConnection
	{
		// set a leaseing time for infinity
		public override Object InitializeLifetimeService()
		{
			ILease lease = (ILease)base.InitializeLifetimeService();
			if(lease.CurrentState == LeaseState.Initial)  
			{
				lease.InitialLeaseTime = TimeSpan.Zero;
			}
			return lease;
		}

		/// <summary>
		/// Register new session callback.  DCP Manager will use this method whenever it establishes new
		/// EDA session with Interface A Server and wants to receive notifications on session callbacks.
		/// </summary>
		/// <param name="sessionID">New EDA session ID</param>
		/// <param name="clientID">Connecting client ID</param>
		/// <param name="cb">Callback interface pointer</param>
		public void Register(string sessionID, string clientID, string eqName, ConsumerConnection.IConnection cb)
		{
			ConsumerConnectionData connectionData = new ConsumerConnectionData(sessionID, clientID, eqName, cb);
            string s = Convert.ToBase64String(connectionData.m_sessionHash);
            m_sessionCallbacks[s] = connectionData;
		}
		/// <summary>
		/// Close session and unregister callback.  DCP Manager will use this method whenever it closes an EDA
		/// session.
		/// </summary>
		/// <param name="sessionID"></param>
		public void Unregister(string sessionID)
		{
			try
			{
				m_sessionCallbacks.Remove(Convert.ToBase64String(ConsumerConnectionData.GetSessionHash(sessionID)));
			}
			catch{}
		}
		/// <summary>
		/// Set client ID that the consumer will return in response to SessionPing web service.  We use
		/// this API beacuse we don't have session ID from the Server yet, only trying to establish the session
		/// and can't register the DCP Manager with session ID at this moment.
		/// </summary>
		/// <param name="clientID"></param>
		public void SetConnectingClientID(string clientID)
		{
			m_clientID = clientID;
		}

		/// <summary>
		/// Container for ConsumerConnectionData objects holding DCP Manager callback information
		/// </summary>
		static private Hashtable m_sessionCallbacks = Hashtable.Synchronized(new Hashtable());

		static private string m_clientID = null;

		/// <summary>
		/// Retrieve a DCP Manager callback for specific session.
		/// </summary>
		/// <param name="sessionHash">Hash code for session ID</param>
		/// <returns>IConnection interface callback pointer</returns>
		static public ConsumerConnection.IConnection GetCallback(byte[] sessionHash)
		{
			try
			{
				string key = Convert.ToBase64String(sessionHash);
				if( m_sessionCallbacks.ContainsKey(key) )
				{
                    ConsumerConnectionData connectionData = (ConsumerConnectionData)m_sessionCallbacks[key];
                    return connectionData.m_cb;
				}
			}
			catch{}

			return null;
		}

		/// <summary>
		/// Get client Id from the session hash.  This API is used in SessionPing callback.
		/// </summary>
		/// <param name="sessionHash">session hash</param>
		/// <returns>client id</returns>
		static public string GetClientID(byte[] sessionHash)
		{
			try
			{
				string key = Convert.ToBase64String(sessionHash);
				if( m_sessionCallbacks.ContainsKey(key) )
				{
                    ConsumerConnectionData connectionData = (ConsumerConnectionData)m_sessionCallbacks[key];
                    return connectionData.m_clientID;
				}
				else
				{
					string clientID = m_clientID;
					m_clientID = null;
					return clientID;
				}
			}
			catch{}

			return null;
		}

		/// <summary>
		/// Check that all fields of the E132HashHeader inside of E132/E134/E125 callback are valid.
		/// </summary>
		/// <param name="E132HashHeader">E132HashHeaderType header to validate</param>
		/// <returns>true if valid</returns>
		static public bool IsValid(SessionConsumer.E132HashHeaderType E132HashHeader)
		{
			try
			{
				string key = Convert.ToBase64String(E132HashHeader.SessionIDHash);
				if( m_sessionCallbacks.ContainsKey(key) )
				{
                    ConsumerConnectionData connectionData = (ConsumerConnectionData)m_sessionCallbacks[key];
                    if (connectionData.m_clientID == E132HashHeader.To && connectionData.m_eqName == E132HashHeader.From) return true;
				}
				if( E132HashHeader.From == "DCPManager" && E132HashHeader.To == "ConsumerService" ) return true;
			}
			catch{}

			return false;
		}

		static public Hashtable GetRegsiteredCallbacks()
		{
			return (Hashtable)m_sessionCallbacks.Clone();
		}
	}

	/// <summary>
	/// See 'Global.asax File' article in MSDN for full description.
	/// </summary>
	public class Global : System.Web.HttpApplication
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

        private const int Port = 9911;

		public Global()
		{
			InitializeComponent();
		}	
		
		protected void Application_Start(Object sender, EventArgs e)
		{

			// Get .NET remoting pipe port number from .config file
			System.Configuration.AppSettingsReader cfg = new System.Configuration.AppSettingsReader();
            int portID = Port;
			try
			{
				portID = (int)cfg.GetValue("ConnectionPort", typeof(int));
			}
			catch{}

			// Start .NET remoting server
			BinaryServerFormatterSinkProvider serverProv = new BinaryServerFormatterSinkProvider();
			serverProv.TypeFilterLevel = System.Runtime.Serialization.Formatters.TypeFilterLevel.Full;

			BinaryClientFormatterSinkProvider clientProv = new BinaryClientFormatterSinkProvider();

			System.Collections.IDictionary props = new System.Collections.Hashtable();
			props["port"] = portID;

			ChannelServices.RegisterChannel(new TcpChannel(props, clientProv, serverProv));

			RemotingConfiguration.RegisterWellKnownServiceType(
				typeof(ConsumerConnectionSrv),
				"ConsumerConnectionSrv.rem",
				WellKnownObjectMode.Singleton);
		}
 
		protected void Session_Start(Object sender, EventArgs e)
		{
		}

		protected void Application_BeginRequest(Object sender, EventArgs e)
		{
		}

		protected void Application_EndRequest(Object sender, EventArgs e)
		{
		}

		protected void Application_AuthenticateRequest(Object sender, EventArgs e)
		{
		}

		protected void Application_Error(Object sender, EventArgs e)
		{
		}

		protected void Session_End(Object sender, EventArgs e)
		{
		}

		protected void Application_End(Object sender, EventArgs e)
		{
		}
			
		#region Web Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    
			this.components = new System.ComponentModel.Container();
		}
		#endregion
	}
}

