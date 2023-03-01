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
	obj.className = "TopMenuOver";
	
	//obj 의 Parent  TD object
	var parTDObj = obj.parentNode.parentNode.parentNode.parentNode;
	
	clearTimeout(setOutTimeID);
	var X = parTDObj.offsetLeft+160;	//자동화 하자
	var Y = parTDObj.offsetHeight+70;	//자동화 하자
	var Z = count * 23;
	
	openMenu(X,Y,Z,obj);
}

function TopMenuOut(obj)
{
	clearTimeout(setOutTimeID);
	setOutTimeID = window.setTimeout("HideMenu()", 150);
	obj.className = "TopMenu";
}

function TopMenuClick(obj,i,menuName,skinPath)
{
	if(oldObjid!=obj.id && oldObjid != null)
	{
		olbObj = document.getElementById(oldObjid);

		olbObj.previousSibling.firstChild.src = skinPath+"top_menu_lf.gif";
		olbObj.style.backgroundImage ="url('"+skinPath+"top_menu_bg.gif')";
		olbObj.nextSibling.firstChild.src = skinPath+"top_menu_rt.gif" ;
		olbObj.className = "TopMenu";
	}
	
	obj.previousSibling.firstChild.src = skinPath+"top_menu_lf_o.gif" ;
	obj.style.backgroundImage ="url('"+skinPath+"top_menu_bg_o.gif')";
	obj.nextSibling.firstChild.src = skinPath+"top_menu_rt_o.gif" ;
	oldObjid = obj.id;
	
	//Style
	obj.className = "TopMenuClick";
	alert(skinPath);
	var skinNames = skinPath.split('/');
	var skinName = "";
	if(skinNames.length > 0)
	{
		skinName = skinNames[0];
	}
	LeftMenuMove(menuName,skinName);
}

//Load 시 첫 Click
function InitMenuClick(skinPath)
{	
	obj = document.getElementById("1");
	obj.previousSibling.firstChild.src = skinPath+"top_menu_lf_o.gif" ;
	obj.style.backgroundImage ="url('"+skinPath+"top_menu_bg_o.gif')";
	obj.nextSibling.firstChild.src = skinPath+"top_menu_rt_o.gif" ;
	oldObjid = obj.id;

	//Style
	obj.className = "TopMenuClick";
}

function LeftMenuMove(menuName,skinName)
{
	parent.leftFrame.location = "LeftMenu.aspx?skin="+skinName+"&menuName="+menuName;
	HideMenu();
}


function openMenu(menuXPos,menuYPos,height,obj)
{
	if(menuPopup.isOpen)
	{
		menuPopup.hide();
	}
	menuObj	= document.getElementById("Menu_"+obj.id);
	menuPopup.document.body.innerHTML = menuObj.innerHTML;
	//alert(menuObj.innerHTML);
	menuPopup.show(menuXPos, menuYPos, 180, height, document.body)

}

function MenuClick(id,url_1,url_2,skinPath)
{
	obj = document.getElementById(id);
	ItemMenuClick(obj,id,skinPath);
	
	parent.leftFrame.location = url_2;

	HideMenu();
}

function ItemMenuClick(obj,i,skinPath)
{
	if(oldObjid!=obj.id && oldObjid != null)
	{
		olbObj = document.getElementById(oldObjid);

		olbObj.previousSibling.firstChild.src = skinPath+"top_menu_lf.gif" ;
		olbObj.style.backgroundImage ="url('"+skinPath+"top_menu_bg.gif')";
		olbObj.nextSibling.firstChild.src = skinPath+"top_menu_rt.gif" ;
		
		//Style
		olbObj.className = "TopMenu";
	}
	
	obj.previousSibling.firstChild.src = skinPath+"top_menu_lf_o.gif" ;
	obj.style.backgroundImage ="url('"+skinPath+"top_menu_bg_o.gif')";
	obj.nextSibling.firstChild.src = skinPath+"top_menu_rt_o.gif" ;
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

function MenuViewOver(obj,skinPath)
{	
	isHideMenu = false;

	obj.firstChild.src =skinPath+"icon_03.gif";
	obj.previousSibling.firstChild.src = skinPath+"top_sub_bg_lf_o.gif";
	obj.nextSibling.firstChild.src = skinPath+"top_sub_bg_rt_o.gif";
	obj.style.backgroundImage ="url('"+skinPath+"top_sub_bg_cn_o.gif')";
	obj.className = "TopMenuItemOver";
	
	obj.style.cursor='hand';
}

function MenuViewOut(obj,skinPath)
{
	clearTimeout(setOutTimeID);
	setOutTimeID = window.setTimeout("HideMenu()", 150);
	isHideMenu = true;
	
	obj.firstChild.src =skinPath+"icon_04.gif";
	obj.previousSibling.firstChild.src = skinPath+"top_sub_bg_lf.gif";
	obj.nextSibling.firstChild.src = skinPath+"top_sub_bg_rt.gif";
	obj.style.backgroundImage ="url('"+skinPath+"top_sub_bg_cn.gif')";
	obj.className = "TopMenuItem";
}