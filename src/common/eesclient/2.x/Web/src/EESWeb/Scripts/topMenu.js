menuPopup = window.createPopup();

var oldObjid;
var topMenuId;
var topItemId;
var isHideMenu = true;
var setOutTimeID;
var setClearTimeID;

function TopMenuOver(obj,count)
{
	obj.style.cursor='hand';
	
	clearTimeout(setOutTimeID);
	var X = obj.offsetLeft+175;
	var Y = obj.offsetHeight+23;
	var Z = count * 20 + 10;
	
	if(X>820)
	{
		X=824;
	}
		
	openMenu(X,Y,Z,obj);
}

function TopMenuOut(obj)
{
	clearTimeout(setOutTimeID);
	setOutTimeID = window.setTimeout("HideMenu()", 150);
}

function TopMenuClick(obj,i,menuName)
{
	
	if(oldObjid!=obj.id && oldObjid != null)
	{
		leftBg	= document.getElementById("TD_L"+oldObjid);
		rightBg = document.getElementById("TD_R"+oldObjid);
		olbObj = document.getElementById(oldObjid);

		leftBg.style.backgroundImage ="url("+line+")";
		leftBg.style.width ="2px";
		rightBg.style.backgroundImage ="";
		rightBg.style.width ="2px";
		olbObj.style.backgroundImage ="";
		olbObj.className = "TopMenu";
	}
	
	leftBg	= document.getElementById("TD_L"+i);
	rightBg = document.getElementById("TD_R"+i);

	leftBg.style.backgroundImage ="url("+menu01+")";
	leftBg.style.width ="8px";
	rightBg.style.backgroundImage ="url("+menu03+")";
	rightBg.style.width ="8px";
	obj.style.backgroundImage ="url("+menu02+")";
	oldObjid = obj.id;
	
	//Style
	obj.className = "TopMenuClick";
	LeftMenuMove(menuName);
}

//Load ½Ã Ã¹ Click
function InitMenuClick()
{	
	leftBg	= document.getElementById("TD_L1");
	rightBg = document.getElementById("TD_R1");

	leftBg.style.backgroundImage ="url("+menu01+")";
	leftBg.style.width ="8px";
	rightBg.style.backgroundImage ="url("+menu03+")";
	rightBg.style.width ="8px";
	obj = document.getElementById("1");
	obj.style.backgroundImage ="url("+menu02+")";
	
	oldObjid = obj.id;
	
	//Style
	obj.className = "TopMenuClick";
}

function LeftMenuMove(menuName)
{
	parent.leftFrame.location = "LeftMenu.aspx?menuName="+menuName;

	HideMenu();
}


function openMenu(menuXPos,menuYPos,height,obj){

	if(menuPopup.isOpen)
	{
		menuPopup.hide();
	}
	menuObj	= document.getElementById("Menu_"+obj.id);
	menuPopup.document.body.innerHTML = menuObj.innerHTML;
	menuPopup.show(menuXPos, menuYPos, 180, height, document.body)

}

function MenuClick(id,url_1,url_2)
{
	obj = document.getElementById(id);
	ItemMenuClick(obj,id);
	
	parent.leftFrame.location = url_2;

	HideMenu();
}

function ItemMenuClick(obj,i)
{
	
	if(oldObjid!=obj.id && oldObjid != null)
	{
		leftBg	= document.getElementById("TD_L"+oldObjid);
		rightBg = document.getElementById("TD_R"+oldObjid);
		olbObj = document.getElementById(oldObjid);

		leftBg.style.backgroundImage ="url(line)";
		leftBg.style.width ="2px";
		rightBg.style.backgroundImage ="";
		rightBg.style.width ="2px";
		olbObj.style.backgroundImage ="";
		
		//Style
		olbObj.className = "TopMenu";
	}
	
	leftBg	= document.getElementById("TD_L"+i);
	rightBg = document.getElementById("TD_R"+i);

	leftBg.style.backgroundImage ="url("+menu01+")";
	leftBg.style.width ="8px";
	rightBg.style.backgroundImage ="url("+menu03+")";
	rightBg.style.width ="8px";
	obj.style.backgroundImage ="url("+menu02+")";
	oldObjid = obj.id;
	
	//Style
	obj.className = "TopMenuClick";
}

function HideMenu()
{
	if(!isHideMenu)
	{
		clearTimeout(setOutTimeID);
		return;
	}
	if(menuPopup.isOpen) 
	{
		menuPopup.hide();	
	}
}

function MenuViewOver(obj)
{	
	isHideMenu = false;

	obj.style.backgroundColor= bgColor;
	obj.style.borderStyle= 'solid';
	obj.style.borderColor= borderColor;
	obj.style.borderWidth= '1px';	
	obj.style.cursor='hand';
}

function MenuViewOut(obj)
{
	clearTimeout(setOutTimeID);
	setOutTimeID = window.setTimeout("HideMenu()", 150);
	isHideMenu = true;
	obj.style.backgroundColor= '#f5f5f5';
	obj.style.borderStyle= 'none';
}