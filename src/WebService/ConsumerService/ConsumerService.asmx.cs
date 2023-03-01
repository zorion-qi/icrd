using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Web;
using System.Web.Services;
using DCPConsumer;
using System.IO;
using System.Text;

using SessionConsumer;
using MetadataConsumer;
using BISTel.eDCP.Common;
using BISTel.eDCP.Data.Server.Common;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace ConsumerService
{
	/// <summary>
	/// ConsumerService implements the EDA E134, E132 and E125 callback web service interfaces and notifies
	/// DCP Manager about the callbacks.
	/// </summary>
	[WebService(Namespace="urn:cimetrix:ws.V1000.050104.DCM")]
	public class ConsumerService : System.Web.Services.WebService
	{
		public ConsumerService()
		{
			//CODEGEN: This call is required by the ASP.NET Web Services Designer
			InitializeComponent();
		}
		public static ArrayList m_errorLog = new ArrayList();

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
		protected override void Dispose( bool disposing )
		{
			if(disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);		
		}
		
		#endregion

		// Callback method delegates, allowing ConsumerService to call DCP Manager asynchronously
		public delegate void DelegateNewData(System.DateTime time, string xml,string svc);
		public delegate void DelegateDCP(System.DateTime time, string[] planIDs, string xml);	//DCPDeactivation, DCPHibernation
		public delegate void DelegateAllOther(System.DateTime time, string xml);	//Ping, PerformanceWarning, PerformanceRestored, SessionPing, SessionFrozen, SessionClosed, MetadataRevised

        public delegate void DelegateUserDefined(System.DateTime time, string message);

		public SessionConsumer.E132HashHeaderType E132HashHeader;
        public ConsumerConnection0710.SyncHashHeader SyncHashHeaderValue;

        private static Object lockObject = new Object();

        //private static EDARemoting ed = new EDARemoting();               
        //private static DelegateNewData d = new DelegateNewData(ed.NewData);

        private static Queue _Queue = new Queue();
        //private static ArrayList _arrData   =   new ArrayList();       

	
		//-------------------------------------------------------------
		// E134 callbacks
		//-------------------------------------------------------------
		/// <summary>
		/// Interface A Server calls this method to deliver a Data collection report.
		/// </summary>
		[System.Web.Services.Protocols.SoapHeaderAttribute("E132HashHeader")]
		[System.Web.Services.WebMethodAttribute()]
		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E134-1.V1105.DCPConsumer-binding:NewData", OneWay=true, Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Bare)]
		public void NewData([System.Xml.Serialization.XmlElementAttribute(Namespace="urn:semi-org:xsd.E134-1.V1105.DCM")] NewDataNotificationType NewDataNotification)
		{
			try
			{
                string xml = ConsumerConnection.XmlHelper.ObjectToXML(NewDataNotification);

                ConsumerConnection.IConnection cb = ConsumerConnectionSrv.GetCallback(E132HashHeader.SessionIDHash);
                if (cb != null)
                {
                    // Call DCP Manager IConnection.PerformanceWarning method asynchronously
                    DelegateNewData d = new DelegateNewData(cb.NewData);
                    try
                    {
                        d.BeginInvoke(System.DateTime.Now, xml,"NewDataNotification",null, null);
                    }
                    catch { }
                }

                lock (lockObject)
                {
                    //_Queue.Enqueue(NewDataNotification);

                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                    {
                        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " :: " + NewDataNotification.ToString());
                        sw.Close();
                    }

                }    
               
			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}
		}

        [WebMethod]
        public void CheckCallBackState(string message)
        {
            try
			{
                ConsumerConnection.IConnection cb = ConsumerConnectionSrv.GetCallback(E132HashHeader.SessionIDHash);
                if (cb != null)
                {
                    // Call DCP Manager IConnection.PerformanceWarning method asynchronously
                    DelegateUserDefined d = new DelegateUserDefined(cb.CheckCallBackState);
                    
                    try
                    {
                        d.BeginInvoke(System.DateTime.Now, message,null,null);
                    }
                    catch { }
                }

                lock (lockObject)
                {
                    //_Queue.Enqueue(NewDataNotification);

                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                    {
                        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " :: " + message.ToString());
                        sw.Close();
                    }
                }   
			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}
        }

		/// <summary>
		/// When Interface A Server encounters a performance degradation, Interface A Server calls this method to tell the client
		/// about the limitation and about all plans and jobs that are being deactivated.
		/// </summary>
		[System.Web.Services.Protocols.SoapHeaderAttribute("E132HashHeader")]
		[System.Web.Services.WebMethodAttribute()]
		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E134-1.V1105.DCPConsumer-binding:PerformanceWarning", OneWay=true, Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Bare)]
		public void PerformanceWarning([System.Xml.Serialization.XmlElementAttribute(Namespace="urn:semi-org:xsd.E134-1.V1105.DCM")] PerformanceWarningNotificationType PerformanceWarningNotification)
		{
			try
			{
                //string xml = ECCEConsumerConnection.XmlHelper.ObjectToXML(PerformanceWarningNotification);

                //ECCEConsumerConnection.IECCEConnection cb = ECCEConsumerConnectionSrv.GetECCECallback(E132HashHeader.SessionIDHash);
                //if( cb != null )
                //{
                //    // Call DCP Manager IECCEConnection.PerformanceWarning method asynchronously
                //    DelegateAllOther d = new DelegateAllOther(cb.PerformanceWarning);
                //    try
                //    {
                //        d.BeginInvoke(System.DateTime.Now, xml, null, null);
                //    }
                //    catch{}
                //}

                //if( !ECCEConsumerConnectionSrv.IsValid(E132HashHeader) )
                //{
                //    ErrorLogEntry newLog = new ErrorLogEntry();
                //    newLog.time = DateTime.Now;
                //    newLog.E132HashHeader = E132HashHeader;
                //    newLog.MethodName = "E134 PerformanceWarning";
                //    newLog.MethodData = xml;

                //    m_errorLog.Add(newLog);
                //    while( m_errorLog.Count > 100 )
                //        m_errorLog.RemoveAt(0);
                //}
			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}
		}
    
		/// <summary>
		/// This method is called by Interface A Server to notify the client that performance has returned to normal operating
		/// conditions.  Note that when the performance degradation occurred, Interface A Server may automatically deactivate
		/// active DCPs.
		/// </summary>
		[System.Web.Services.Protocols.SoapHeaderAttribute("E132HashHeader")]
		[System.Web.Services.WebMethodAttribute()]
		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E134-1.V1105.DCPConsumer-binding:PerformanceRestored", OneWay=true, Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Bare)]
		public void PerformanceRestored([System.Xml.Serialization.XmlElementAttribute(Namespace="urn:semi-org:xsd.E134-1.V1105.DCM")] PerformanceRestoredNotificationType PerformanceRestoredNotification)
		{
			try
			{
                //string xml = ECCEConsumerConnection.XmlHelper.ObjectToXML(PerformanceRestoredNotification);

                //ECCEConsumerConnection.IECCEConnection cb = ECCEConsumerConnectionSrv.GetECCECallback(E132HashHeader.SessionIDHash);
                //if( cb != null )
                //{
                //    // Call DCP Manager IECCEConnection.PerformanceRestored method asynchronously
                //    DelegateAllOther d = new DelegateAllOther(cb.PerformanceRestored);
                //    try
                //    {
                //        d.BeginInvoke(System.DateTime.Now, xml, null, null);
                //    }
                //    catch{}
                //}

                //if( !ECCEConsumerConnectionSrv.IsValid(E132HashHeader) )
                //{
                //    ErrorLogEntry newLog = new ErrorLogEntry();
                //    newLog.time = DateTime.Now;
                //    newLog.E132HashHeader = E132HashHeader;
                //    newLog.MethodName = "E134 PerformanceRestored";
                //    newLog.MethodData = xml;

                //    m_errorLog.Add(newLog);
                //    while( m_errorLog.Count > 100 )
                //        m_errorLog.RemoveAt(0);
                //}
			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}
		}
    
		/// <summary>
		/// Interface A Server calls this method when this client's DCPs have been deactivated for any reason.  For example, a
		/// client with sufficient authority can deactivate a plan for another client.
		/// </summary>
		[System.Web.Services.Protocols.SoapHeaderAttribute("E132HashHeader")]
		[System.Web.Services.WebMethodAttribute()]
		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E134-1.V1105.DCPConsumer-binding:DCPDeactivation", OneWay=true, Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Bare)]
		public void DCPDeactivation([System.Xml.Serialization.XmlArrayAttribute(Namespace="urn:semi-org:xsd.E134-1.V1105.DCM")] [System.Xml.Serialization.XmlArrayItemAttribute("DeactivationNotice", Namespace="urn:semi-org:xsd.E134-1.V1105.DCM", IsNullable=false)] DCPDeactivatedType[] DCPDeactivationNotification)
		{
			try
			{
                string xml = ConsumerConnection.XmlHelper.ObjectToXML(DCPDeactivationNotification);

                bool bErr = true;

                ConsumerConnection.IConnection cb = ConsumerConnectionSrv.GetCallback(E132HashHeader.SessionIDHash);
                //string  clientID        =   ConsumerConnectionSrv.GetClientID(E132HashHeader.SessionIDHash);

                //if (clientID != null)
                //{
                //    resp.Item   =   clientID;
                //    bErr        =   false;
                //}

                if( cb != null )
                {
                    string[] planIDs = null;

                    if( DCPDeactivationNotification != null && DCPDeactivationNotification.Length > 0 )
                    {
                        planIDs = new string[DCPDeactivationNotification.Length];
                        for( int i=0; i < DCPDeactivationNotification.Length; i++ )
                        {
                            planIDs[i] = DCPDeactivationNotification[i].planId;
                        }
                    }
                    // Call DCP Manager IECCEConnection.SessionPing method asynchronously
                    DelegateDCP d = new DelegateDCP(cb.DCPDeactivation);
                    try
                    {
                        d.BeginInvoke(System.DateTime.Now, planIDs, xml, null, null);
                        bErr = false;
                    }
                    catch{}
                }
                //string xml = ECCEConsumerConnection.XmlHelper.ObjectToXML(DCPDeactivationNotification);

                //ECCEConsumerConnection.IECCEConnection cb = ECCEConsumerConnectionSrv.GetECCECallback(E132HashHeader.SessionIDHash);
                //if( cb != null )
                //{
                //    string[] planIDs = null;
                //    if( DCPDeactivationNotification != null && DCPDeactivationNotification.Length > 0 )
                //    {
                //        planIDs = new string[DCPDeactivationNotification.Length];
                //        for( int i=0; i < DCPDeactivationNotification.Length; i++ )
                //        {
                //            planIDs[i] = DCPDeactivationNotification[i].planId;
                //        }
                //    }

                //    // Call DCP Manager IECCEConnection.DCPDeactivation method asynchronously
                //    DelegateDCP d = new DelegateDCP(cb.DCPDeactivation);
                //    try
                //    {
                //        d.BeginInvoke(System.DateTime.Now, planIDs, xml, null, null);
                //    }
                //    catch{}
                //}

                //if( !ECCEConsumerConnectionSrv.IsValid(E132HashHeader) )
                //{
                //    ErrorLogEntry newLog = new ErrorLogEntry();
                //    newLog.time = DateTime.Now;
                //    newLog.E132HashHeader = E132HashHeader;
                //    newLog.MethodName = "E134 DCPDeactivation";
                //    newLog.MethodData = xml;

                //    m_errorLog.Add(newLog);
                //    while( m_errorLog.Count > 100 )
                //        m_errorLog.RemoveAt(0);
                //}


                //try
                //{
                //    lock (lockObject)
                //    {
                //        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                //        {
                //            sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                //            ArrayList arrData = new ArrayList();
                //            arrData.Add("DCPDeactivationNotification");
                //            arrData.Add(DCPDeactivationNotification);
                //            arrData.Add(E132HashHeader.To.ToString());
                //            _Queue.Enqueue(arrData);
                //            if (_Queue.Count > 30)
                //            {
                //                for(int i=0;i<20;i++)
                //                {
                //                    if(_Queue.Count<=20)
                //                        break;
                //                    _Queue.Dequeue();
                //                }
                //            }
                //            sw.WriteLine(_Queue.Count.ToString());
                //            sw.Close();
                //        }
                //    }
                   
                //}
                //catch(Exception ex)
                //{
                //    System.Diagnostics.Debug.Assert(false, ex.Message);
                //}

                lock (lockObject)
                {
                    //_Queue.Enqueue(NewDataNotification);

                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                    {
                        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " :: " + DCPDeactivationNotification.ToString());
                        sw.Close();
                    }

                }  

			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}
		}
   
		/// <summary>
		/// Interface A Server calls this method when a performance degradation has occurred.
		/// </summary>
		[System.Web.Services.Protocols.SoapHeaderAttribute("E132HashHeader")]
		[System.Web.Services.WebMethodAttribute()]
		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E134-1.V1105.DCPConsumer-binding:DCPHibernation", OneWay=true, Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Bare)]
		public void DCPHibernation([System.Xml.Serialization.XmlArrayAttribute(Namespace="urn:semi-org:xsd.E134-1.V1105.DCM")] [System.Xml.Serialization.XmlArrayItemAttribute("HibernatingPlan", Namespace="urn:semi-org:xsd.E134-1.V1105.DCM", IsNullable=false)] DCPHibernatedType[] DCPHibernatedNotification)
		{
			try
			{
                string xml = ConsumerConnection.XmlHelper.ObjectToXML(DCPHibernatedNotification);

                bool bErr = true;

                ConsumerConnection.IConnection cb = ConsumerConnectionSrv.GetCallback(E132HashHeader.SessionIDHash);
                //string  clientID        =   ConsumerConnectionSrv.GetClientID(E132HashHeader.SessionIDHash);

                //if (clientID != null)
                //{
                //    resp.Item   =   clientID;
                //    bErr        =   false;
                //}

                if( cb != null )
                {
                    string[] planIDs = null;

                    if( DCPHibernatedNotification != null && DCPHibernatedNotification.Length > 0 )
                    {
                        planIDs = new string[DCPHibernatedNotification.Length];
                        for( int i=0; i < DCPHibernatedNotification.Length; i++ )
                        {
                            planIDs[i] = DCPHibernatedNotification[i].planId;
                        }
                    }
                    // Call DCP Manager IECCEConnection.SessionPing method asynchronously
                    DelegateDCP d = new DelegateDCP(cb.DCPHibernation);
                    try
                    {
                        d.BeginInvoke(System.DateTime.Now, planIDs, xml, null, null);
                        bErr = false;
                    }
                    catch{}
                }
                //string xml = ECCEConsumerConnection.XmlHelper.ObjectToXML(DCPHibernatedNotification);

                //ECCEConsumerConnection.IECCEConnection cb = ECCEConsumerConnectionSrv.GetECCECallback(E132HashHeader.SessionIDHash);
                //if( cb != null )
                //{
                //    string[] planIDs = null;
                //    if( DCPHibernatedNotification != null && DCPHibernatedNotification.Length > 0 )
                //    {
                //        planIDs = new string[DCPHibernatedNotification.Length];
                //        for( int i=0; i < DCPHibernatedNotification.Length; i++ )
                //        {
                //            planIDs[i] = DCPHibernatedNotification[i].planId;
                //        }
                //    }

                //    // Call DCP Manager IECCEConnection.DCPHibernation method asynchronously
                //    DelegateDCP d = new DelegateDCP(cb.DCPHibernation);
                //    try
                //    {
                //        d.BeginInvoke(System.DateTime.Now, planIDs, xml, null, null);
                //    }
                //    catch{}
                //}

                //if( !ECCEConsumerConnectionSrv.IsValid(E132HashHeader) )
                //{
                //    ErrorLogEntry newLog = new ErrorLogEntry();
                //    newLog.time = DateTime.Now;
                //    newLog.E132HashHeader = E132HashHeader;
                //    newLog.MethodName = "E134 DCPHibernation";
                //    newLog.MethodData = xml;

                //    m_errorLog.Add(newLog);
                //    while( m_errorLog.Count > 100 )
                //        m_errorLog.RemoveAt(0);
                //}

                //try
                //{
                //    lock (lockObject)
                //    {
                //        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                //        {
                //            sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                //            ArrayList arrData = new ArrayList();
                //            arrData.Add("DCPHibernatedNotification");
                //            arrData.Add(DCPHibernatedNotification);
                //            arrData.Add(E132HashHeader.To.ToString());
                //            _Queue.Enqueue(arrData);
                //            if (_Queue.Count > 30)
                //            {
                //                for(int i=0;i<20;i++)
                //                {
                //                    if(_Queue.Count<=20)
                //                        break;
                //                    _Queue.Dequeue();
                //                }
                //            }
                //            sw.WriteLine(_Queue.Count.ToString());
                //            sw.Close();
                //        }
                //    }
               
                //}
                //catch(Exception ex)
                //{
                //    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                //    {
                //        sw.WriteLine("DCPHibernatedNotification"+"\r\n-----------------"+ex.Message+ex.StackTrace);
                //        sw.Close();
                //    }
                //    System.Diagnostics.Debug.Assert(false, ex.Message);
                //}

                lock (lockObject)
                {
                    //_Queue.Enqueue(NewDataNotification);

                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                    {
                        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " :: " + DCPHibernatedNotification.ToString());
                        sw.Close();
                    }

                }

			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}
		}

		//-------------------------------------------------------------
		// E132 callbacks
		//-------------------------------------------------------------
		/// <remarks/>
		[System.Web.Services.Protocols.SoapHeaderAttribute("E132HashHeader", Direction=System.Web.Services.Protocols.SoapHeaderDirection.InOut)]
		[System.Web.Services.WebMethodAttribute()]
		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E132-1.V0305.sessClient-binding:SessionPing", Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Bare)]
		[return: System.Xml.Serialization.XmlElementAttribute("SessionPingResponse", Namespace="urn:semi-org:xsd.E132-1.V0305.auth")]
		public SessionPingResponseType SessionPing([System.Xml.Serialization.XmlElementAttribute(Namespace="urn:semi-org:xsd.E132-1.V0305.auth")] SessionPingRequestType SessionPingRequest)
		{
            SessionPingResponseType response = new SessionPingResponseType();
            LinkedList llCondition = new LinkedList();
            string from = E132HashHeader.From;
            string to = E132HashHeader.To;

            try
            {
                EDAConnectionManagementData EDAConnManager = new EDAConnectionManagementData();

                string strEdaEqpName = E132HashHeader.From;
                string strACL = E132HashHeader.To;

                llCondition.Add("FROM_NAME", strACL);
                llCondition.Add("TO_NAME", strEdaEqpName);
                DataSet dsResult = EDAConnManager.GetSessionInfo(llCondition.GetSerialData());

                if (DSUtil.GetResultSucceed(dsResult) == 0)
                {
                    string errMsg = DSUtil.GetResultMsg(dsResult);

                    ErrorType error = new ErrorType();
                    error.code = -9999;
                    error.Description = "Consumer inner exception : " + errMsg;
                    response.Item = error;

                    return response;
                }

                if (dsResult.Tables == null || dsResult.Tables.Count <= 0 || dsResult.Tables[0].Rows.Count <= 0)
                {
                    ErrorType error = new ErrorType();
                    error.code = -9999;
                    error.Description = "Session was expired";
                    response.Item = error;

                    return response;
                }

                E132HashHeader.From = to;
                E132HashHeader.To = from;
                response.Item = strACL;
            }
            catch (Exception ex)
            {
                ErrorType error = new ErrorType();
                error.code = -9999;
                error.Description = "Consumer inner exception : " + ex.Message;

                response.Item = error;
                return response;
            }

            return response;

            #region : OrgCode
            /*
			SessionPingResponseType resp = new SessionPingResponseType();
			resp.Item = "Consumer";

			try
			{
                string xml = ConsumerConnection.XmlHelper.ObjectToXML(SessionPingRequest);

                bool bErr = true;

                ConsumerConnection.IConnection cb = ConsumerConnectionSrv.GetCallback(E132HashHeader.SessionIDHash);
                string  clientID        =   ConsumerConnectionSrv.GetClientID(E132HashHeader.SessionIDHash);

                if (clientID != null)
                {
                    resp.Item   =   clientID;
                    bErr        =   false;
                }

                if( cb != null )
                {
                    // Call DCP Manager IECCEConnection.SessionPing method asynchronously
                    DelegateAllOther d = new DelegateAllOther(cb.SessionPing);
                    try
                    {
                        d.BeginInvoke(System.DateTime.Now, xml, null, null);
                        bErr = false;
                    }
                    catch{}
                }

                //string clientID = ECCEConsumerConnectionSrv.GetECCEClientID(E132HashHeader.SessionIDHash);
                //if( clientID != null )
                //{
                //    resp.Item = clientID;
                //    bErr = false;
                //}

                //if( bErr || !ECCEConsumerConnectionSrv.IsValid(E132HashHeader) )
                //{
                //    if( E132HashHeader.From != "DCPManager" || E132HashHeader.To != "ConsumerService" )
                //    {
                //        ErrorLogEntry newLog = new ErrorLogEntry();
                //        newLog.time = DateTime.Now;
                //        newLog.E132HashHeader = E132HashHeader;
                //        newLog.MethodName = "E132 SessionPing";
                //        newLog.MethodData = xml;

                //        m_errorLog.Add(newLog);
                //        while( m_errorLog.Count > 100 )
                //            m_errorLog.RemoveAt(0);
                //    }
                //}
                //else if( E132HashHeader != null )
                //{
                //    // Flip the From and To fields
                //    string sFrom = E132HashHeader.From;
                //    E132HashHeader.From = E132HashHeader.To;
                //    E132HashHeader.To = sFrom;
                //}

                //try
                //{
                //    lock (lockObject)
                //    {
                //        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                //        {
                //            sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                //            ArrayList arrData = new ArrayList();
                //            arrData.Add("SessionPingRequest");
                //            arrData.Add(SessionPingRequest);
                //            arrData.Add(E132HashHeader.To.ToString());
                //            _Queue.Enqueue(arrData);
                //            if (_Queue.Count > 30)
                //            {
                //                for(int i=0;i<20;i++)
                //                {
                //                    if(_Queue.Count<=20)
                //                        break;
                //                    _Queue.Dequeue();
                //                }
                //            }
                //            sw.WriteLine(_Queue.Count.ToString());
                //            sw.Close();
                //        }
                //    }
               
                //}
                //catch(Exception ex)
                //{
                //    System.Diagnostics.Debug.Assert(false, ex.Message);
                //}

                lock (lockObject)
                {
                    //_Queue.Enqueue(NewDataNotification);

                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                    {
                        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " :: " + "SessionPing :: ClientID ["+clientID+"]");
                        sw.Close();
                    }

                }

			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}

			return resp;
             */
            #endregion
        }

        [WebMethod]
        [System.Web.Services.Protocols.SoapHeaderAttribute("SyncHashHeaderValue", Direction = System.Web.Services.Protocols.SoapHeaderDirection.InOut)]
        [System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E132-1.V0310.sessClient-binding:SessionPing", Use = System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle = System.Web.Services.Protocols.SoapParameterStyle.Bare)]
        [return: System.Xml.Serialization.XmlElementAttribute("SessionPingResponse", Namespace = "urn:semi-org:xsd.E132-1.V0310.auth")]
        public ConsumerConnection0710.SessionPingResponseType SessionPing([System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:semi-org:xsd.E132-1.V0310.auth")] ConsumerConnection0710.SessionPingRequestType SessionPingRequest)
        {
            ConsumerConnection0710.SessionPingResponseType response = new ConsumerConnection0710.SessionPingResponseType();

            try
            {
                // Get Header Info
                string from = SyncHashHeaderValue.From;
                string to = SyncHashHeaderValue.To;

                // Add Linked List
                LinkedList ll = new LinkedList();
                ll.Add("FROM_NAME", to);
                ll.Add("TO_NAME", from);
                DataSet ds = new EDAConnectionManagementData().GetSessionInfo(ll.GetSerialData());

                // Check Result
                if (DSUtil.GetResultSucceed(ds) == 0)
                {
                    ConsumerConnection0710.ErrorType errorType = new ConsumerConnection0710.ErrorType();
                    errorType.code = -9999;
                    errorType.Description = "Consumer inner exception : " + DSUtil.GetResultMsg(ds);
                    response.Item = errorType;
                }
                else if (ds.Tables == null || ds.Tables.Count <= 0 || ds.Tables[0].Rows.Count <= 0)
                {
                    ConsumerConnection0710.ErrorType errorType = new ConsumerConnection0710.ErrorType();
                    errorType.code = -9999;
                    errorType.Description = "Session was expired";
                    response.Item = errorType;
                }
                else
                {
                    SyncHashHeaderValue.From = to;
                    SyncHashHeaderValue.To = from;
                    response.Item = to;
                }
            }
            catch
            {
                // Error
                ConsumerConnection0710.ErrorType errorType = new ConsumerConnection0710.ErrorType();
                errorType.code = -9999;
                errorType.Description = "Session was expired";
                response.Item = errorType;
            }

            // Return
            return response;
        }

        [WebMethod]
        [System.Web.Services.Protocols.SoapHeaderAttribute("SyncHashHeaderValue")]
        [System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E132-1.V1107.sessClient-binding:SessionClosed", OneWay = true, Use = System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle = System.Web.Services.Protocols.SoapParameterStyle.Bare)]
        public void SessionClosed([System.Xml.Serialization.XmlElementAttribute(Namespace = "urn:semi-org:xsd.E132-1.V0310.auth")] ConsumerConnection0710.SessionClosedNotificationType SessionClosedNotification)
        {
            // Check Session
            string sessionID = SessionClosedNotification.SessionId;
            if (string.IsNullOrEmpty(sessionID))
            {
                return;
            }

            // Add Linked List
            try
            {
                LinkedList ll = new LinkedList();
                ll.Add("SESSION_ID", sessionID);
                new EDAConnectionManagementData().DeleteSessionInfo(ll.GetSerialData());
            }
            catch
            {
            }
        }

        /// <remarks/>
        [System.Web.Services.Protocols.SoapHeaderAttribute("E132HashHeader")]
		[System.Web.Services.WebMethodAttribute(Description="E132 Session Frozen Method")]
		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E132-1.V0305.sessClient-binding:SessionFrozen", OneWay=true, Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Bare)]
		public void SessionFrozen([System.Xml.Serialization.XmlElementAttribute(Namespace="urn:semi-org:xsd.E132-1.V0305.auth")] SessionFrozenNotificationType SessionFrozenNotification)
		{
			try
			{
                string xml = ConsumerConnection.XmlHelper.ObjectToXML(SessionFrozenNotification);

                bool bErr = true;

                ConsumerConnection.IConnection cb = ConsumerConnectionSrv.GetCallback(E132HashHeader.SessionIDHash);
                //string  clientID        =   ConsumerConnectionSrv.GetClientID(E132HashHeader.SessionIDHash);

                //if (clientID != null)
                //{
                //    resp.Item   =   clientID;
                //    bErr        =   false;
                //}

                if( cb != null )
                {
                    // Call DCP Manager IECCEConnection.SessionPing method asynchronously
                    DelegateAllOther d = new DelegateAllOther(cb.SessionFrozen);
                    try
                    {
                        d.BeginInvoke(System.DateTime.Now, xml, null, null);
                        bErr = false;
                    }
                    catch{}
                }

                //string xml = ECCEConsumerConnection.XmlHelper.ObjectToXML(SessionFrozenNotification);

                //ECCEConsumerConnection.IECCEConnection cb = ECCEConsumerConnectionSrv.GetECCECallback(E132HashHeader.SessionIDHash);
                //if( cb != null )
                //{
                //    // Call DCP Manager IECCEConnection.SessionFrozen method asynchronously
                //    DelegateAllOther d = new DelegateAllOther(cb.SessionFrozen);
                //    try
                //    {
                //        d.BeginInvoke(System.DateTime.Now, xml, null, null);
                //    }
                //    catch{}
                //}

                //if( !ECCEConsumerConnectionSrv.IsValid(E132HashHeader) )
                //{
                //    ErrorLogEntry newLog = new ErrorLogEntry();
                //    newLog.time = DateTime.Now;
                //    newLog.E132HashHeader = E132HashHeader;
                //    newLog.MethodName = "E132 SessionFrozen";
                //    newLog.MethodData = xml;

                //    m_errorLog.Add(newLog);
                //    while( m_errorLog.Count > 100 )
                //        m_errorLog.RemoveAt(0);
                //}

                //try
                //{
                //    lock (lockObject)
                //    {
                //        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                //        {
                //            sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                //            ArrayList arrData = new ArrayList();
                //            arrData.Add("SessionFrozenNotification");
                //            arrData.Add(SessionFrozenNotification);
                //            arrData.Add(E132HashHeader.To.ToString());
                //            _Queue.Enqueue(arrData);
                //            if (_Queue.Count > 30)
                //            {
                //                for(int i=0;i<20;i++)
                //                {
                //                    if(_Queue.Count<=20)
                //                        break;
                //                    _Queue.Dequeue();
                //                }
                //            }
                //            sw.WriteLine(_Queue.Count.ToString());
                //            sw.Close();
                //        }
                //    }
               
                //}
                //catch(Exception ex)
                //{
                //    System.Diagnostics.Debug.Assert(false, ex.Message);
                //}

                lock (lockObject)
                {
                    //_Queue.Enqueue(NewDataNotification);

                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                    {
                        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " :: " + SessionFrozenNotification.ToString());
                        sw.Close();
                    }

                }
			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}
		}
        
		/// <remarks/>
		[System.Web.Services.Protocols.SoapHeaderAttribute("E132HashHeader")]
		[System.Web.Services.WebMethodAttribute(Description="E132 Session Closed Method")]
		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E132-1.V0305.sessClient-binding:SessionClosed", OneWay=true, Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Bare)]
		public void SessionClosed([System.Xml.Serialization.XmlElementAttribute(Namespace="urn:semi-org:xsd.E132-1.V0305.auth")] SessionClosedNotificationType SessionClosedNotification)
        {
            try
            {
                string strSessionID = SessionClosedNotification.SessionID;
                
                if(string.IsNullOrEmpty(strSessionID))
                    return;

                EDAConnectionManagementData EDAConnManager = new EDAConnectionManagementData();

                LinkedList llCondition = new LinkedList();
                llCondition.Add("SESSION_ID",strSessionID);

                DataSet dsResult = EDAConnManager.DeleteSessionInfo(llCondition.GetSerialData());

                if (DSUtil.GetResultSucceed(dsResult) == 0)
                {
                   //
                }

                if (dsResult.Tables == null || dsResult.Tables.Count <= 0 || dsResult.Tables[0].Rows.Count <= 0)
                {
                    //
                }

            }
            catch (Exception ex)
            {
                //
            }

            #region OrgCode
            /*
            try
			{
                string xml = ConsumerConnection.XmlHelper.ObjectToXML(SessionClosedNotification);

                bool bErr = true;

                ConsumerConnection.IConnection cb = ConsumerConnectionSrv.GetCallback(E132HashHeader.SessionIDHash);
                //string  clientID        =   ConsumerConnectionSrv.GetClientID(E132HashHeader.SessionIDHash);

                //if (clientID != null)
                //{
                //    resp.Item   =   clientID;
                //    bErr        =   false;
                //}

                if( cb != null )
                {
                    // Call DCP Manager IECCEConnection.SessionPing method asynchronously
                    DelegateAllOther d = new DelegateAllOther(cb.SessionClosed);
                    try
                    {
                        d.BeginInvoke(System.DateTime.Now, xml, null, null);
                        bErr = false;
                    }
                    catch{}
                }

                //string xml = ECCEConsumerConnection.XmlHelper.ObjectToXML(SessionClosedNotification);

                //ECCEConsumerConnection.IECCEConnection cb = ECCEConsumerConnectionSrv.GetECCECallback(E132HashHeader.SessionIDHash);
                //if( cb != null )
                //{
                //    // Call DCP Manager IECCEConnection.SessionClosed method asynchronously
                //    DelegateAllOther d = new DelegateAllOther(cb.SessionClosed);
                //    try
                //    {
                //        d.BeginInvoke(System.DateTime.Now, xml, null, null);
                //    }
                //    catch{}
                //}

                //if( !ECCEConsumerConnectionSrv.IsValid(E132HashHeader) )
                //{
                //    ErrorLogEntry newLog = new ErrorLogEntry();
                //    newLog.time = DateTime.Now;
                //    newLog.E132HashHeader = E132HashHeader;
                //    newLog.MethodName = "E132 SessionClosed";
                //    newLog.MethodData = xml;

                //    m_errorLog.Add(newLog);
                //    while( m_errorLog.Count > 100 )
                //        m_errorLog.RemoveAt(0);
                //}

                //try
                //{
                //    lock (lockObject)
                //    {
                //        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                //        {
                //            sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                //            ArrayList arrData = new ArrayList();
                //            arrData.Add("SessionClosedNotification");
                //            arrData.Add(SessionClosedNotification);
                //            arrData.Add(E132HashHeader.To.ToString());
                //            _Queue.Enqueue(arrData);
                //            if (_Queue.Count > 30)
                //            {
                //                for(int i=0;i<20;i++)
                //                {
                //                    if(_Queue.Count<=20)
                //                        break;
                //                    _Queue.Dequeue();
                //                }
                //            }
                //            sw.WriteLine(_Queue.Count.ToString());
                //            sw.Close();
                //        }
                //    }
               
                //}
                //catch(Exception ex)
                //{
                //    System.Diagnostics.Debug.Assert(false, ex.Message);
                //}

                lock (lockObject)
                {
                    //_Queue.Enqueue(NewDataNotification);

                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                    {
                        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " :: " + SessionClosedNotification.ToString());
                        sw.Close();
                    }

                }
			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}
             */
            #endregion
        }


		//-------------------------------------------------------------
		// E125 callbacks
		//-------------------------------------------------------------
		[System.Web.Services.Protocols.SoapHeaderAttribute("E132HashHeader")]
		[System.Web.Services.WebMethodAttribute()]
		[System.Web.Services.Protocols.SoapDocumentMethodAttribute("urn:semi-org:ws.E125-1.V0305.esdMetaClt-binding:MetadataRevised", OneWay=true, Use=System.Web.Services.Description.SoapBindingUse.Literal, ParameterStyle=System.Web.Services.Protocols.SoapParameterStyle.Bare)]
		public void MetadataRevised([System.Xml.Serialization.XmlElementAttribute(Namespace="urn:semi-org:xsd.E125-1.V0305.esd")] MetadataRevisedNotificationType MetadataRevisedNotification)
		{
			try
			{
                //string xml = ECCEConsumerConnection.XmlHelper.ObjectToXML(MetadataRevisedNotification);

                //ECCEConsumerConnection.IECCEConnection cb = ECCEConsumerConnectionSrv.GetECCECallback(E132HashHeader.SessionIDHash);
                //if( cb != null )
                //{
                //    // Call DCP Manager IECCEConnection.MetadataRevised method asynchronously
                //    DelegateAllOther d = new DelegateAllOther(cb.MetadataRevised);
                //    try
                //    {
                //        d.BeginInvoke(System.DateTime.Now, xml, null, null);
                //    }
                //    catch{}
                //}

                //if( !ECCEConsumerConnectionSrv.IsValid(E132HashHeader) )
                //{
                //    ErrorLogEntry newLog = new ErrorLogEntry();
                //    newLog.time = DateTime.Now;
                //    newLog.E132HashHeader = E132HashHeader;
                //    newLog.MethodName = "E1252 MetadataRevised";
                //    newLog.MethodData = xml;

                //    m_errorLog.Add(newLog);
                //    while( m_errorLog.Count > 100 )
                //        m_errorLog.RemoveAt(0);
                //}
                //try
                //{
                //    lock (lockObject)
                //    {
                //        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                //        {
                //            //E132HashHeader.SessionIDHash;
                //            sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                //            ArrayList arrData = new ArrayList();
                //            arrData.Add("MetadataRevisedNotification");
                //            arrData.Add(MetadataRevisedNotification);
                //            arrData.Add(E132HashHeader.To.ToString());
                //            _Queue.Enqueue(arrData);
                //            if (_Queue.Count > 30)
                //            {
                //                for(int i=0;i<20;i++)
                //                {
                //                    if(_Queue.Count<=20)
                //                        break;
                //                    _Queue.Dequeue();
                //                }
                //            }
                //            sw.WriteLine(_Queue.Count.ToString());
                //            sw.Close();
                //        }
                //    }
               
                //}
                //catch(Exception ex)
                //{
                //    System.Diagnostics.Debug.Assert(false, ex.Message);
                //}


                lock (lockObject)
                {
                    //_Queue.Enqueue(NewDataNotification);

                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
                    {
                        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " :: " + MetadataRevisedNotification.ToString());
                        sw.Close();
                    }

                }

			}
			catch(Exception ex)
			{
				System.Diagnostics.Debug.Assert(false, ex.Message);
			}
		}

        [WebMethod]
        public string[] ReturnNewData(ArrayList arrData)
        {  
            string[] sDatas = new string[1];
            return sDatas;
        }

        [WebMethod]
        public string[] GetEvent()
        {
            while (true)
            {
                int queueCount = _Queue.Count;

                if (queueCount == 0) queueCount = 1;

                string[] sDatas = new string[queueCount];

                NewDataNotificationType data = (NewDataNotificationType)_Queue.Dequeue();
                string xmlData = BISTel.eDCP.Common.XMLManager.ObjectToXML(data);
                sDatas[0] = xmlData;

                for (int i = 1; i < queueCount; i++)
                {
                    data = (NewDataNotificationType)_Queue.Dequeue();
                    xmlData = BISTel.eDCP.Common.XMLManager.ObjectToXML(data);
                    sDatas[i] = xmlData;
                }

                return sDatas;
            }

            //while (true)
            //{
            //    if (_Queue.Count > 0)
            //    {
            //        ArrayList arrData =(ArrayList) _Queue.Dequeue();
            //        string sType = (string) arrData[0];
                    
            //        //if (sType == "NewDataNotification")
            //        //{
            //        //    NewDataNotificationType data = (NewDataNotificationType)arrData[1];
            //        //    string dequeue = XMLManageMent.ObjectToXML(data);
            //        //    string[] sDatas = new string[3];
            //        //    sDatas[0]=sType;
            //        //    sDatas[1] = dequeue;
            //        //    sDatas[2] = (string)arrData[2];

            //        //    return sDatas;
            //        //}

            //        if (sType == "DCPDeactivationNotification")
            //        {
            //            DCPDeactivatedType[] datas  =   (DCPDeactivatedType[])arrData[1];

            //            int i       =   0;
            //            int count   =   datas.Length;

            //            for( i = 0 ; i < count ; i++)
            //            {
            //                string dequeue  =   XMLManageMent.ObjectToXML(datas[i]);
            //                 string[] sDatas = new string[3];
            //                sDatas[0]=sType;
            //                sDatas[1] = dequeue;
            //                sDatas[2] = (string)arrData[2];

            //                return sDatas;
            //            }                        
            //        }
            //        else if ( sType == "DCPHibernatedNotification")
            //        {
            //            DCPHibernatedType[] datas  =   (DCPHibernatedType[])arrData[1];

            //            int i       =   0;
            //            int count   =   datas.Length;

            //            try
            //            {
            //                for (i = 0; i < count; i++)
            //                {
            //                    string dequeue = XMLManageMent.ObjectToXML(datas[i]);
            //                    string[] sDatas = new string[3];
            //                    sDatas[0] = sType;
            //                    sDatas[1] = dequeue;
            //                    sDatas[2] = (string)arrData[2];

            //                    return sDatas;
            //                }
            //            }
            //            catch(Exception ex)
            //            {
            //                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(@"c:\temp\aa.txt", true))
            //                {
            //                    sw.WriteLine("DCPHibernatedNotification"+"\r\n-----------------"+ex.Message+ex.StackTrace);
            //                    sw.Close();
            //                }
            //            }

            //        }
            //        else if ( sType == "SessionPingRequest")
            //        {
            //            SessionPingRequestType data = (SessionPingRequestType)arrData[1];
            //            string dequeue = XMLManageMent.ObjectToXML(data);
            //             string[] sDatas = new string[3];
            //            sDatas[0]=sType;
            //            sDatas[1] = dequeue;
            //            sDatas[2] = (string)arrData[2];

            //            return sDatas;
            //        }
            //        else if ( sType == "SessionFrozenNotification")
            //        {
            //            SessionFrozenNotificationType data = (SessionFrozenNotificationType)arrData[1];
            //            string dequeue = XMLManageMent.ObjectToXML(data);
            //             string[] sDatas = new string[3];
            //            sDatas[0]=sType;
            //            sDatas[1] = dequeue;
            //            sDatas[2] = (string)arrData[2];

            //            return sDatas;
            //        }
            //        else if ( sType == "SessionClosedNotification")
            //        {
            //            SessionClosedNotificationType data = (SessionClosedNotificationType)arrData[1];
            //            string dequeue = XMLManageMent.ObjectToXML(data);
            //             string[] sDatas = new string[3];
            //            sDatas[0]=sType;
            //            sDatas[1] = dequeue;
            //            sDatas[2] = (string)arrData[2];

            //            return sDatas;
            //        }
            //        else if ( sType == "MetadataRevisedNotification")
            //        {
            //            MetadataRevisedNotificationType data = (MetadataRevisedNotificationType)arrData[1];
            //            string dequeue = XMLManageMent.ObjectToXML(data);
            //             string[] sDatas = new string[3];
            //            sDatas[0]=sType;
            //            sDatas[1] = dequeue;
            //            sDatas[2] = (string)arrData[2];

            //            return sDatas;
            //        }

                    
                     

            //    }
            //    System.Threading.Thread.Sleep(500);
            //}
        }
	}

	public class ErrorLogEntry
	{
		public DateTime time;
		public SessionConsumer.E132HashHeaderType E132HashHeader;
		public string MethodName;
		public string MethodData;
	}
}
