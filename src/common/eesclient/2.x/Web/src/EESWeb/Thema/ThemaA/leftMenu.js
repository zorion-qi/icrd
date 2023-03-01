var oldObjId;
function MenuItemClick(obj,url)
{
	if(oldObjId != obj.id && oldObjId!=null)
	{
		itemObj	= document.getElementById(oldObjId);
		itemObj.className = "MenuItem";
	}
	else
	{
		obj.className = "MenuItemClick";
	}
	oldObjId = obj.id;
	ItemClick(url);
}

//Load 시 InitItemClick
function InitItemClick(objId,url)
{
	obj	= document.getElementById(objId);
	obj.className = "MenuItemClick";
	oldObjId = obj.id;
	ItemClick(url);
}

function MenuItemOver(obj)
{
	obj.className = "MenuItemOver";
}

function MenuItemOut(obj)
{
	if(oldObjId == obj.id && oldObjId!=null)
	{
		obj.className = "MenuItemClick";
	}
	else
	{
		obj.className = "MenuItem";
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





