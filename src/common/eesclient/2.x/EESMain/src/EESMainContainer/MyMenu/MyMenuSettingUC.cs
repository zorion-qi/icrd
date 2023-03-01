using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace EESMainContainer.MyMenu
{
    public partial class MyMenuSettingUC : BISTel.PeakPerformance.Client.BaseUserCtrl.BasePageUCtrl
    {
        private BISTel.PeakPerformance.Client.CommonLibrary.LinkedList _SolutionMenu = new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList();
        private BISTel.PeakPerformance.Client.CommonLibrary.LinkedList _SelectedSolutionMenu = new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList();

        private SkinHandler _SkinHandler = null;
        private string _SelectedApplicationName = "";
        private Util _Util = new Util();



        public event EventHandler CloseEvent;
        public MyMenuSettingUC()
        {
            InitializeComponent();
            this.pnlBack.BackColor = Color.White;
            
        }
        public override void PageInit()
        {
            #region Initialize Image List

            ArrayList arrIcons = _SkinHandler.GetMyMenuFunctionImageList();

            imageList1.Images.Clear();

            for (int i = 0; i < arrIcons.Count; i++)
            {
                imageList1.Images.Add(_SkinHandler.GetMyMenuFunctionImage((string)arrIcons[i]));
                ListViewItem lvItem = lvwIcon.Items.Add("", i);
                lvItem.SubItems.Add((string)arrIcons[i]);
            }

            #endregion

            BISTel.PeakPerformance.Client.DBHandler.EESDataHandler dh = new BISTel.PeakPerformance.Client.DBHandler.EESDataHandler();
            BISTel.PeakPerformance.Client.CommonLibrary.LinkedList whereField = new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList();


            whereField.Add("USER_MST_RAWID", Definition._SessionData.UserRawID);
            DataSet ds = dh.Query("SELECT A.RAWID,A.USER_MST_RAWID,A.APP_NAME,A.USED_YN,A.APP_ORDER,B.RAWID,B.MYMENU_MST_RAWID,B.ICON_NAME,B.MENU_ORDER,B.MENU_NAME  FROM MYMENU_MST_PP A,MYMENU_MENU_MST_PP B WHERE USER_MST_RAWID=:USER_MST_RAWID AND A.RAWID=B.MYMENU_MST_RAWID ORDER BY A.APP_ORDER,B.MENU_ORDER", whereField);


            if (DSUtil.GetResultSucceed(ds) == 1)
            {
                _SelectedSolutionMenu = new BISTel.PeakPerformance.Client.CommonLibrary.LinkedList();

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string sAppName = (string)ds.Tables[0].Rows[i]["APP_NAME"];

                    Function function = new Function();

                    function.IconName = (string)ds.Tables[0].Rows[i]["ICON_NAME"];
                    function.Name = (string)ds.Tables[0].Rows[i]["MENU_NAME"];


                    if (_SelectedSolutionMenu[sAppName]!=null)
                    {
                        Function AppFunction = (Function)_SelectedSolutionMenu[sAppName];
                        AppFunction.Functions.Add(function);
                    }
                    else
                    {
                        Function AppFunction = new Function();
                        AppFunction.Visible = ds.Tables[0].Rows[i]["USED_YN"].ToString() == "Y" ? true : false;
                        AppFunction.Functions.Add(function);
                        _SelectedSolutionMenu.Add(sAppName, AppFunction);
                    }
                }


                //Database에 없는 것 중 menu.xml에 있는 것을 추가
                for (int i = 0; i < _SolutionMenu.Count; i++)
                {
                    string sAppName = (string)_SolutionMenu.GetKey(i);
                    if (sAppName.ToUpper() != "HOME")
                    {
                        if (_SelectedSolutionMenu[sAppName] ==null)
                        {
                            Function AppFunction = new Function();
                            AppFunction.Visible = true;

                            Functions functions = ((Solution)_SolutionMenu[sAppName]).Functions;

                            for (int iFunctionMenu = 0; iFunctionMenu < functions.Count; iFunctionMenu++)
                            {
                                for (int iFunction = 0; iFunction < functions[iFunctionMenu].Functions.Count; iFunction++)
                                {
                                    if (functions[iFunctionMenu].Functions[iFunction].IsMyMenu)
                                    {
                                        Function function = new Function();
                                        function.IconName = functions[iFunctionMenu].Functions[iFunction].IconName;
                                        function.Name = functions[iFunctionMenu].Functions[iFunction].Name;
                                        AppFunction.Functions.Add(function);
                                    }
                                }
                            }
                            _SelectedSolutionMenu.Add(sAppName, AppFunction);
                        }
                    }
                }


                sprApplication.ActiveSheet.RowCount = _SelectedSolutionMenu.Count;
                for (int i = 0; i < _SelectedSolutionMenu.Count; i++)
                {
                    sprApplication.ActiveSheet.SetValue(i, 0, ((Function)_SelectedSolutionMenu.GetValue(i)).Visible);
                    sprApplication.ActiveSheet.SetText(i, 1, _SelectedSolutionMenu.GetKey(i).ToString());
                }

                int iFindRow = -1;
                int iFIndCol = -1;
                string sResult = sprApplication.Search(0, _SelectedApplicationName, true, true, true, false, 0, 1, ref iFindRow, ref iFIndCol);

                sprApplication.ActiveSheet.Models.Selection.ClearSelection();
                sprApplication.ActiveSheet.Models.Selection.AddSelection(iFindRow, 0, 1, 2);
                sprApplication.ActiveSheet.ActiveColumnIndex = 1;
                sprApplication.ActiveSheet.ActiveRowIndex = iFindRow;

                DisplayMenuList(iFindRow);

                

            }            
        }

        private void sprApplication_CellClick(object sender, FarPoint.Win.Spread.CellClickEventArgs e)
        {
            //if (e.Column == 1)
            //{

                sprApplication.ActiveSheet.ActiveRowIndex = e.Row;
                sprApplication.ActiveSheet.ActiveColumnIndex = e.Column;

                DisplayMenuList(e.Row);
            //}
        }
        private void DisplayMenuList(int row)
        {
            string sAppName = sprApplication.ActiveSheet.GetText(row, 1);

            if (_SelectedSolutionMenu[sAppName]!=null)
            {
                Function function = (Function)_SelectedSolutionMenu[sAppName];

                sprSelectedMenu.ActiveSheet.RowCount = function.Functions.Count;

                for (int i = 0; i < function.Functions.Count; i++)
                {
                    FarPoint.Win.Spread.CellType.GeneralCellType cellType = new FarPoint.Win.Spread.CellType.GeneralCellType();
                    cellType.BackgroundImage = new FarPoint.Win.Picture(_SkinHandler.GetMyMenuFunctionImage(function.Functions[i].IconName));
                    sprSelectedMenu.ActiveSheet.Cells[i, 0].CellType = cellType;

                    sprSelectedMenu.ActiveSheet.SetText(i, 1, function.Functions[i].Name);

                    sprSelectedMenu.ActiveSheet.SetText(i, 2, function.Functions[i].IconName);

                }
            }
            else
            {
                sprSelectedMenu.ActiveSheet.ClearRange(0, 0, sprSelectedMenu.ActiveSheet.RowCount - 1, sprSelectedMenu.ActiveSheet.ColumnCount - 1, true);
                sprSelectedMenu.ActiveSheet.RowCount = 0;
            }

            if (_SolutionMenu[sAppName]!=null)
            {
                bcboMenuList.Items.Clear();
                Functions functions = ((Solution)_SolutionMenu[sAppName]).Functions;

                for (int i = 0; i < functions.Count; i++)
                {
                    bcboMenuList.Items.Add(functions[i].Name);
                }
                if (bcboMenuList.Items.Count > 0)
                    bcboMenuList.SelectedIndex = 0;

            }
        }

        public void SetInitData(BISTel.PeakPerformance.Client.CommonLibrary.LinkedList solutionMneuList, SkinHandler skinHandler,string selectedApplicationName)
        {
            _SolutionMenu = solutionMneuList;
            _SkinHandler = skinHandler;
            _SelectedApplicationName = selectedApplicationName;

        }

        private void bcboMenuList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(bcboMenuList.Items.Count==0)
                return;

            string sAppName = sprApplication.ActiveSheet.GetText(sprApplication.ActiveSheet.ActiveRowIndex, sprApplication.ActiveSheet.ActiveColumnIndex);
            if (_SolutionMenu[sAppName]!=null)
            {
                Functions functionMenus = ((Solution)_SolutionMenu[sAppName]).Functions;

                if (functionMenus.GetFunctionByName(bcboMenuList.Text)!=null)
                {
                    Function function = functionMenus.GetFunctionByName(bcboMenuList.Text);
                    //sprMenu.ActiveSheet.RowCount = function.Functions.Count;
                    sprMenu.ActiveSheet.RowCount = 0;

                    for (int i = 0; i < function.Functions.Count; i++)
                    {
                        if (_Util.SpreadSearch(sprSelectedMenu, 1, function.Functions[i].Name) == -1)
                        {
                            sprMenu.ActiveSheet.RowCount++;
                            int iRow = sprMenu.ActiveSheet.RowCount - 1;
                            sprMenu.ActiveSheet.SetText(iRow, 1, function.Functions[i].Name);
                            FarPoint.Win.Spread.CellType.GeneralCellType cellType = new FarPoint.Win.Spread.CellType.GeneralCellType();
                            cellType.BackgroundImage = new FarPoint.Win.Picture(_SkinHandler.GetMyMenuFunctionImage(function.Functions[i].IconName));
                            sprMenu.ActiveSheet.Cells[iRow, 0].CellType = cellType;
                            sprMenu.ActiveSheet.SetText(iRow, 2, function.Functions[i].IconName);
                        }
                    }
                }
            }

        }

        private void lvwIcon_DoubleClick(object sender, EventArgs e)
        {
            if (lvwIcon.SelectedItems.Count > 0 && sprSelectedMenu.ActiveSheet.RowCount>0 && sprSelectedMenu.ActiveSheet.ActiveRowIndex >= 0 && sprSelectedMenu.ActiveSheet.ActiveColumnIndex >= 0)
            {
                string sMenuName = sprSelectedMenu.ActiveSheet.GetText(sprSelectedMenu.ActiveSheet.ActiveRowIndex, 1);

                if (BISTel.PeakPerformance.Client.CommonLibrary.MSGHandler.DialogQuestionResult("Do you want to change menu icon[" + sMenuName + "] ?", null, MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string sAppName = sprApplication.ActiveSheet.GetText(sprApplication.ActiveSheet.ActiveRowIndex,sprApplication.ActiveSheet.ActiveColumnIndex);
                    Function AppFunction =(Function) _SelectedSolutionMenu[sAppName];

                    string sIconName = lvwIcon.SelectedItems[0].SubItems[1].Text;

                    FarPoint.Win.Spread.CellType.GeneralCellType cellType = new FarPoint.Win.Spread.CellType.GeneralCellType();
                    cellType.BackgroundImage = new FarPoint.Win.Picture( _SkinHandler.GetMyMenuFunctionImage(sIconName));

                    sprSelectedMenu.ActiveSheet.Cells[sprSelectedMenu.ActiveSheet.ActiveRowIndex, 0].CellType = cellType;

                    sprSelectedMenu.ActiveSheet.SetText(sprSelectedMenu.ActiveSheet.ActiveRowIndex,2, sIconName);


                    Function function = AppFunction.Functions.GetFunctionByName(sMenuName);
                    function.IconName = sIconName;

                }
            }
        }

        private void bbtnOk_Click(object sender, EventArgs e)
        {

            BISTel.PeakPerformance.Client.DBHandler.EESDataHandler dh = new BISTel.PeakPerformance.Client.DBHandler.EESDataHandler();
            BISTel.PeakPerformance.Client.CommonLibrary.LinkedList whereData = new LinkedList();
            whereData.Add(":USER_MST_RAWID", this.sessionData.UserRawID);
            dh.Delete("MYMENU_MENU_MST_PP", "WHERE MYMENU_MST_RAWID IN (SELECT RAWID FROM MYMENU_MST_PP WHERE USER_MST_RAWID=:USER_MST_RAWID)", whereData);
            dh.Delete("MYMENU_MST_PP", "WHERE USER_MST_RAWID =:USER_MST_RAWID ", whereData);

            string table = dh.GetDBType("DEFAULT").ToUpper() == "GAUSS" ? "SYS_DUMMY" : "DUAL";
            for (int i = 0; i < sprApplication.ActiveSheet.RowCount; i++)
            {
                DataSet ds = dh.Query("SELECT SEQ_MYMENU_MST_PP.NEXTVAL FROM " + table + " ", new LinkedList());

                if (DSUtil.GetResultSucceed(ds) != 1)
                {
                    MSGHandler.DisplayMessage(MSGType.Error, DSUtil.GetResultMsg(ds));
                    return;
                }

                LinkedList fieldData = new LinkedList();
                string sAppName = sprApplication.ActiveSheet.GetText(i,1);
                string sUSE_YN = "N";

                if(sprApplication.ActiveSheet.GetValue(i,0) != null && (bool)sprApplication.ActiveSheet.GetValue(i,0) == true)
                {
                    sUSE_YN ="Y";
                }


                string sSEQ = ds.Tables[0].Rows[0][0].ToString();
                fieldData.Add("RAWID", sSEQ);
                fieldData.Add("APP_NAME", sAppName);
                fieldData.Add("USER_MST_RAWID", this.sessionData.UserRawID);
                fieldData.Add("USED_YN", sUSE_YN);
                fieldData.Add("APP_ORDER", i);

                dh.Insert("MYMENU_MST_PP", fieldData);

                if (_SelectedSolutionMenu[sAppName]!=null)
                {
                    Function function = (Function)_SelectedSolutionMenu[sAppName];
                    for (int iSub = 0; iSub < function.Functions.Count; iSub++)
                    {
                        fieldData = new LinkedList();
                        fieldData.Add("RAWID+SEQ_MYMENU_MENU_MST_PP.NEXTVAL", "");
                        fieldData.Add("MYMENU_MST_RAWID", sSEQ);
                        fieldData.Add("MENU_NAME",function.Functions[iSub].Name);
                        fieldData.Add("ICON_NAME",function.Functions[iSub].IconName);
                        fieldData.Add("MENU_ORDER",iSub);

                        dh.Insert("MYMENU_MENU_MST_PP",fieldData);
                    }
                }

            }

            DataSet dsResult = dh.Execute();
            if(DSUtil.GetResultSucceed(dsResult)!=1)
            {
                MessageBox.Show(DSUtil.GetResultMsg(dsResult));
                return;
            }

            MessageBox.Show("Save complelete!","SAVE",MessageBoxButtons.OK,MessageBoxIcon.Information);

            Configurations.MainDefinition._DataPass.Add("SAVE", "OK");

            if (CloseEvent != null)
            {
                CloseEvent(this, e);
            }


        }

        private void bbtnCancel_Click(object sender, EventArgs e)
        {
            if (CloseEvent != null)
            {
                CloseEvent(this, e);
            }
        }

        private void bbtnAPPUp_Click(object sender, EventArgs e)
        {
            _Util.SpreadMoveUp(sprApplication);
        }

        private void bbtnAPPDown_Click(object sender, EventArgs e)
        {
            _Util.SpreadMoveDown(sprApplication);
        }

        private void bbtnSelectedDown_Click(object sender, EventArgs e)
        {
            _Util.SpreadMoveDown(sprSelectedMenu);
            SelectedMenuKeep();
        }

        private void bbtnSelectedUp_Click(object sender, EventArgs e)
        {
            _Util.SpreadMoveUp(sprSelectedMenu);
            SelectedMenuKeep();
        }

        private void bbtnAdd_Click(object sender, EventArgs e)
        {
            //string sMenu = sprMenu.ActiveSheet.GetText(sprMenu.ActiveSheet.ActiveRowIndex, 1);
            //string sIconName = sprMenu.ActiveSheet.GetText(sprMenu.ActiveSheet.ActiveRowIndex, 2);

            int iReturn = SpreadMoveTo(sprMenu, sprSelectedMenu);
            if (iReturn == -1)
                return;
            string sAppName = sprApplication.ActiveSheet.GetText(sprApplication.ActiveSheet.ActiveRowIndex, 1);

            for (int i = iReturn; i < sprSelectedMenu.ActiveSheet.RowCount; i++)
            {
                if (_SelectedSolutionMenu[sAppName]!=null)
                {
                    Function function = (Function)_SelectedSolutionMenu[sAppName];

                    string sMenu = sprSelectedMenu.ActiveSheet.GetText(i, 1);
                    string sIconName = sprSelectedMenu.ActiveSheet.GetText(i, 2);

                    Function newFunction = new Function();
                    newFunction.Name = sMenu;
                    newFunction.IconName = sIconName;

                    function.Functions.Add(newFunction);

                }
                else
                {
                    Function function = new Function();

                    bool bVisible = (bool)sprApplication.ActiveSheet.GetValue(sprApplication.ActiveSheet.ActiveRowIndex, 0);

                    function.Name = sAppName;
                    function.Visible = bVisible;

                    string sMenu = sprSelectedMenu.ActiveSheet.GetText(i, 1);
                    string sIconName = sprSelectedMenu.ActiveSheet.GetText(i, 2);

                    Function newFunction = new Function();
                    newFunction.Name = sMenu;
                    newFunction.IconName = sIconName;

                    function.Functions.Add(newFunction);

                    _SelectedSolutionMenu.Add(sAppName, function);

                }
            }
        }

        private void SelectedMenuKeep()
        {
            string sAppName = sprApplication.ActiveSheet.GetText(sprApplication.ActiveSheet.ActiveRowIndex, 1);

            if (_SelectedSolutionMenu.Contains(sAppName))
            {
                Function function = (Function)_SelectedSolutionMenu[sAppName];
                function.Functions.Clear();
            }
            for (int i = 0; i < sprSelectedMenu.ActiveSheet.RowCount; i++)
            {
                if (_SelectedSolutionMenu[sAppName] != null)
                {
                    Function function = (Function)_SelectedSolutionMenu[sAppName];

                    string sMenu = sprSelectedMenu.ActiveSheet.GetText(i, 1);
                    string sIconName = sprSelectedMenu.ActiveSheet.GetText(i, 2);

                    Function newFunction = new Function();
                    newFunction.Name = sMenu;
                    newFunction.IconName = sIconName;

                    function.Functions.Add(newFunction);
                    if(sprSelectedMenu.ActiveSheet.RowCount==1)
                        _SelectedSolutionMenu.Add(sAppName, function);
                }
                else
                {
                    Function function = new Function();

                    bool bVisible = (bool)sprApplication.ActiveSheet.GetValue(sprApplication.ActiveSheet.ActiveRowIndex, 0);

                    function.Name = sAppName;
                    function.Visible = bVisible;

                    string sMenu = sprSelectedMenu.ActiveSheet.GetText(i, 1);
                    string sIconName = sprSelectedMenu.ActiveSheet.GetText(i, 2);

                    Function newFunction = new Function();
                    newFunction.Name = sMenu;
                    newFunction.IconName = sIconName;

                    function.Functions.Add(newFunction);

                    _SelectedSolutionMenu.Add(sAppName, function);

                }
            }
            
        }
        private void bbtnRemove_Click(object sender, EventArgs e)
        {

            int iReturn = SpreadMoveTo(sprSelectedMenu, sprMenu);
            if (iReturn == -1)
                return;


            string sAppName = sprApplication.ActiveSheet.GetText(sprApplication.ActiveSheet.ActiveRowIndex, 1);

            for (int i = iReturn; i < sprMenu.ActiveSheet.RowCount; i++)
            {
                if (_SelectedSolutionMenu[sAppName]!=null)
                {
                    string sMenu = sprMenu.ActiveSheet.GetText(i, 1);
                    
                    Function function = (Function)_SelectedSolutionMenu[sAppName];
                    Function findFunction = function.Functions.GetFunctionByName(sMenu);
                    function.Functions.Remove(findFunction);
                }
            }
        }

        public int SpreadMoveTo(FarPoint.Win.Spread.FpSpread fromSpread, FarPoint.Win.Spread.FpSpread toSpread)
        {
            int iCurrentToSpreadRow = toSpread.ActiveSheet.RowCount; 
            if(fromSpread.ActiveSheet.Models.Selection.Count<=0)
                return -1;

            SortedList selectedRows = new SortedList();

            for (int i = 0; i < fromSpread.ActiveSheet.Models.Selection.Count; i++)
            {
                FarPoint.Win.Spread.Model.CellRange cr =  fromSpread.ActiveSheet.Models.Selection[i];

                for (int iCount = 0; iCount < cr.RowCount; iCount++)
                {
                    int iNewRow = cr.Row + iCount;

                    selectedRows.Add(iNewRow.ToString().PadLeft(5,'0'),iNewRow);
                }

            }


            for (int i = 0; i < selectedRows.Count; i++)
            {

                int iRow =(int) selectedRows.GetByIndex(selectedRows.Count-i-1);
                string sIconName = "";
                string sMenu = "";

                int iFindCol = -1;
                int iFindRow = -1;



                sIconName = fromSpread.ActiveSheet.GetText(iRow, 2);
                sMenu = fromSpread.ActiveSheet.GetText(iRow, 1);

                toSpread.Search(0, sMenu, true, true, false, false, 0, 1, ref iFindRow, ref iFindCol);

                if (iFindRow < 0)
                {
                    fromSpread.ActiveSheet.RemoveRows(iRow, 1);
                    toSpread.ActiveSheet.RowCount++;

                    toSpread.ActiveSheet.SetText(toSpread.ActiveSheet.RowCount - 1, 1, sMenu);
                    toSpread.ActiveSheet.SetText(toSpread.ActiveSheet.RowCount - 1, 2, sIconName);

                    FarPoint.Win.Spread.CellType.GeneralCellType cellType = new FarPoint.Win.Spread.CellType.GeneralCellType();
                    cellType.BackgroundImage = new FarPoint.Win.Picture(_SkinHandler.GetMyMenuFunctionImage(sIconName));

                    toSpread.ActiveSheet.Cells[toSpread.ActiveSheet.RowCount - 1, 0].CellType = cellType;
                }
            }

            return iCurrentToSpreadRow;
        }

        private void sprApplication_EnterCell(object sender, FarPoint.Win.Spread.EnterCellEventArgs e)
        {
            DisplayMenuList(e.Row);

        }

    }
}
