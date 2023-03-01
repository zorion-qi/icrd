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
/*
	document.all.LeftMenu.target = "mainFrame";
	document.all.LeftMenu.action = url;
	document.all.LeftMenu.submit();
	*/
	//var modelId = document.LeftMenu.ddlEqpModelID;
	//var strUser = document.all.userId.value;
	//var strTitle = document.all.title.value;
	var param1;
	var param2; 
	var param3;
	
	/*if(modelId)
	{
		var selO = modelId.options[modelId.selectedIndex];
		var strSel = selO.text;		
		if(selO.value.indexOf("D")>=0) strSel = "";
		param2 = strSel;
		param3 = "Y";
	}
	else
	{
		param3 = "N";
	} */
	
	// Delete by mkkim(20040903) 
	// outer login일 경우 page.Request["modelId"]가 항상 같음
	// action이 항상 아래의 url로만 되기때문
	
	//param1 ="?modelId="+param2+"&isRequiredModel="+param3+"&userId="+strUser;//+"&title="+strTitle;
	//parent.mainFrame.location = url+param1;	

	/*
	var frm = parent.mainFrame.document;
	var param1 = parent.mainFrame.document.createElement("<input type=hidden name=modelId value="+param2+">");
	var param2 = parent.mainFrame.document.createElement("<input type=hidden name=isRequiredModel value="+param3+">");
	var param3 = parent.mainFrame.document.createElement("<input type=hidden name=userId value="+strUser+">");
	parent.mainFrame.document.appendChild(param1);
	parent.mainFrame.document.appendChild(param2);
	parent.mainFrame.document.appendChild(param3);
	//alert(frm.modelId.value);
	
	temp ="?userId="+strUser;
	parent.mainFrame.submit() = url+temp;
	*/

	var frm =document.createElement("Form");
		frm.name = "frmMainFrame";
		frm.method = "post";
    /*
	var param1 = document.createElement("<input type=hidden name=modelId value="+param2+">");
		frm.appendChild(param1);
	var param2 = document.createElement("<input type=hidden name=isRequiredModel value="+param3+">");
		frm.appendChild(param2);
	var param3 = document.createElement("<input type=hidden name=userId value="+strUser+">");
		frm.appendChild(param3);
	*/	
	//alert(parent.mainFrame.name);
	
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





