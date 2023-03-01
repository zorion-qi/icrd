//===============================================================
// MS가 이올라스사와의 소송에서 패소한 결과로 인해
// 2006.03.01 부터 ActiveX 패치가 이루어졌다.
//  -ActiveX 패치결과 기존 object,embed 태그로 동작하는 ActiveX
//   Control, Smart Client, Flash 등이 마우스를 클릭하지 않는한
//   활성화가되지 않는다. 따라서, 자동활성화를 위한 대응이
//   아래의 함수들이다
//===============================================================

function SmartClientLoad()
{
	document.write(' <object  style="FONT-SIZE: 10px; WIDTH: 0; HEIGHT: 0" classid="http:dlls/smartload.dll#SmartClientLoad.SmartClientLoad"  name="sm"  >	 </object> ');
}

function XLoad(url)
{

	document.write(' <OBJECT style="FONT-SIZE: 10px; WIDTH: 100%; HEIGHT: 100%"	');
	document.write(' 	classid="http:dlls/ecommon/EESMainWFA.dll#EESMainWFA.EESMainContainer"			');
	document.write('	name=WinForm id=WinForm tabindex=-1				                ');	
	document.write(' 	VIEWASTEXT>							                    ');
	document.write(' 	<PARAM NAME="HomeUrl" VALUE="'+url+'">			   		    ');
	document.write(' </OBJECT>					                     			');
	
//	document.write(' <OBJECT style="FONT-SIZE: 10px; WIDTH: 100%; HEIGHT: 100%"	');
//	document.write(' 	classid="http:dlls/ePMM/BISTel.ePMM.Page.dll#BISTel.ePMM.Page.Task_View"		');
//	document.write('	name=WinForm tabindex=-1				                ');	
//	document.write(' 	VIEWASTEXT>							                    ');
//	document.write(' </OBJECT>					                     			');
}

function SmartClientActiveXFetch(url)
{

	document.write(' <OBJECT style="FONT-SIZE: 10px; WIDTH: 100%; HEIGHT: 100%"	');
	document.write(' 	classid="http:dlls/'+sDLLName+'#'+sClassName+'"			');
	document.write('	name=WinForm id=WinForm tabindex=-1				                ');	
	document.write(' 	VIEWASTEXT>							                    ');
	document.write(' 	<PARAM NAME="URL" VALUE="'+url+'">			   		    ');
	document.write(' </OBJECT>					                     			');
	
//	document.write(' <OBJECT style="FONT-SIZE: 10px; WIDTH: 100%; HEIGHT: 100%"	');
//	document.write(' 	classid="http:dlls/ePMM/BISTel.ePMM.Page.dll#BISTel.ePMM.Page.Task_View"		');
//	document.write('	name=WinForm tabindex=-1				                ');	
//	document.write(' 	VIEWASTEXT>							                    ');
//	document.write(' </OBJECT>					                     			');
}

function FetchObjectForeFDC(application)
{
	document.write(' <OBJECT style="FONT-SIZE: 10px; WIDTH: 100%; HEIGHT: 100%"	');
	document.write(' 	classid="http:/EES/DLLS/BISTel.' + application + '.ControlLoader.DLL#BISTel.' + application + '.ControlLoader.AssemblyLoader"	');
	document.write('	name=WinForm id=WinForm tabindex=-1				        ');	
	document.write(' 	VIEWASTEXT>							                    ');
	document.write(' </OBJECT>					                     			');
}

function MainFlashActiveXFetch()
{
	document.write(' <OBJECT tabindex="-1" codeBase="http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=6,0,29,0"          ');
	document.write(' 	height="208" width="760" classid="clsid:D27CDB6E-AE6D-11cf-96B8-444553540000" VIEWASTEXT>					  ');
	document.write(' 	<PARAM NAME="_cx" VALUE="20108">																			  ');
	document.write(' 	<PARAM NAME="_cy" VALUE="5503">																				  ');
	document.write(' 	<PARAM NAME="FlashVars" VALUE="">																			  ');
	document.write(' 	<PARAM NAME="Movie" VALUE="./Flash/login.swf">																  ');
	document.write(' 	<PARAM NAME="Src" VALUE="./Flash/login.swf">																  ');
	document.write(' 	<PARAM NAME="WMode" VALUE="Window">																			  ');
	document.write(' 	<PARAM NAME="Play" VALUE="0">																				  ');
	document.write(' 	<PARAM NAME="Loop" VALUE="-1">																				  ');
	document.write(' 	<PARAM NAME="Quality" VALUE="High">																			  ');
	document.write(' 	<PARAM NAME="SAlign" VALUE="">																				  ');
	document.write(' 	<PARAM NAME="Menu" VALUE="-1">																				  ');
	document.write(' 	<PARAM NAME="Base" VALUE="">																				  ');
	document.write(' 	<PARAM NAME="AllowScriptAccess" VALUE="always">																  ');
	document.write(' 	<PARAM NAME="Scale" VALUE="ShowAll">																		  ');
	document.write(' 	<PARAM NAME="DeviceFont" VALUE="0">																			  ');
	document.write(' 	<PARAM NAME="EmbedMovie" VALUE="0">																			  ');
	document.write(' 	<PARAM NAME="BGColor" VALUE="">																				  ');
	document.write(' 	<PARAM NAME="SWRemote" VALUE="">																			  ');
	document.write(' 	<PARAM NAME="MovieData" VALUE="">																			  ');
	document.write(' 	<PARAM NAME="SeamlessTabbing" VALUE="1">																	  ');
	document.write(' 	<PARAM NAME="Profile" VALUE="0">																			  ');
	document.write(' 	<PARAM NAME="ProfileAddress" VALUE="">																		  ');
	document.write(' 	<PARAM NAME="ProfilePort" VALUE="0">																		  ');
	document.write(' 	<embed src="./Flash/login.swf" quality="high" pluginspage="http://www.macromedia.com/go/getflashplayer"	  ');
	document.write(' 		type="application/x-shockwave-flash" width="760" height="249" tabindex="-1"> </embed>									  ');
	document.write(' </OBJECT>																										  ');	  
}																																	  
	
function MainFlashActiveXFetch1()
{
	document.write(' <object classid="clsid:D27CDB6E-AE6D-11cf-96B8-444553540000" codebase="http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=7,0,19,0"          ');
	document.write(' 	 width="420" height="456" title="bistel" VIEWASTEXT>					  ');
	document.write(' 	<param name="movie" value="./images/login/company.swf" />																  ');
	document.write(' 	<param name="quality" value="high">																		  ');
	document.write(' 	<embed src="images/login/company.swf" quality="high" pluginspage="http://www.macromedia.com/go/getflashplayer"	  ');
	document.write(' 		type="application/x-shockwave-flash" width="420" height="456" > </embed>									  ');
	document.write(' </OBJECT>																										  ');	  
}																																	  


function MainFlashActiveXFetch2()
{
	document.write(' <object classid="clsid:D27CDB6E-AE6D-11cf-96B8-444553540000" codebase="http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=7,0,19,0"         ');
	document.write(' 	 width="504" height="247" title="application info" VIEWASTEXT>					  ');
	document.write(' 	 <param name="movie" value="./images/login/appinfo.swf" />															  ');
	document.write(' 	 <param name="quality" value="high" />																	  ');
	document.write(' 	<embed src="images/login/appinfo.swf" quality="high" pluginspage="http://www.macromedia.com/go/getflashplayer"	  ');
	document.write(' 		type="application/x-shockwave-flash" width="504" height="247" > </embed>									  ');
	document.write(' </OBJECT>																										  ');	  
}	



//Top Flash
function TopFlashActiveXFetch(skinPath)
{
	document.write('<object classid="clsid:D27CDB6E-AE6D-11cf-96B8-444553540000" codebase="http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=7,0,19,0" ');
	document.write('	width="721" height="70" title="erms main flash" VIEWASTEXT>');
	document.write('	<param name="movie" value="'+skinPath+'main_menu1.swf">');
	document.write('	<param name="quality" value="high">');
	document.write('	<embed src="'+skinPath+'main_menu1.swf" quality="high" pluginspage="http://www.macromedia.com/go/getflashplayer"');
	document.write('		type="application/x-shockwave-flash" width="721" height="70"></embed>');
	document.write(' </object>');
}



function FetchObjectFWInstaller()
{
	document.write('<OBJECT ID="FWInstaller" ');
  document.write('CLASSID="CLSID:EA920A11-3B75-4578-9226-BB4B3737B3FD" ');
  document.write('CODEBASE="./installfiles/FWInstaller1.CAB#version=2,0,0,52"> ');
  document.write('</OBJECT> ');
  
}

function LPKPatcher()
{
  document.write('<OBJECT CLASSID="clsid:5220cb21-c88d-11cf-b347-00aa00a28331"> ');
	document.write('<PARAM NAME="LPKPath" VALUE="./installfiles/FWInstaller1.LPK"> ');
  document.write('</OBJECT> ');
}























