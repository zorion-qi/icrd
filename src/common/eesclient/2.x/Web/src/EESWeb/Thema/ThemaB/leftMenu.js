var oldObjId;
var oldArrowImgObj;
function MenuItemClick(obj,url,skinPath)
{
	if(oldObjId != obj.id && oldObjId!=null)
	{
		itemObj	= document.getElementById(oldObjId);
		itemObj.className = "LSubMenu";
	}
	else
	{
		obj.className = "LSubMenuOver";
	}
	oldArrowImgObj.src = skinPath+"icon_arr03.gif" ;
	oldObjId = obj.id;
	oldArrowImgObj = obj.firstChild;
	
	ItemClick(url);
}

//Load 시 InitItemClick
function InitItemClick(objId,url,skinPath)
{
	obj	= document.getElementById(objId);
	
	obj.className = "LSubMenuOver";
	obj.firstChild.src = skinPath+"icon_arr02.gif" ;
	oldObjId = obj.id;
	oldArrowImgObj = obj.firstChild;
	
	ItemClick(url);
}

function MenuItemOver(obj,skinPath)
{
	obj.className = "LSubMenuOver";
	obj.firstChild.src = skinPath+"icon_arr02.gif" ;
}

function MenuItemOut(obj,skinPath)
{
	if(oldObjId == obj.id && oldObjId!=null)
	{
		obj.className = "LSubMenuOver";
		obj.firstChild.src = skinPath+"icon_arr02.gif" ;
	}
	else
	{
		obj.className = "LSubMenu";
		obj.firstChild.src = skinPath+"icon_arr03.gif" ;
	}
}
function ItemClick(url)
{
	var param1;
	var param2; 
	var param3;
	
	var frm =document.createElement("Form");
		frm.name = "frmMainFrame";
		frm.method = "post";
    
	//added by mkkim[2004-09-06]
	//문제점 : 새로고침했을시 전체 페이지 리프레쉬 되면서 mainFrame의 TargetName을 찾지못해서
	//         새로운 창을 띄워 버림.
	if(parent.mainFrame.name != null)
	{
		document.body.appendChild(frm);
		frm.target = "mainFrame";

		frm.action = url;
		frm.submit();
		document.body.removeChild(frm);
	   
	}
}





