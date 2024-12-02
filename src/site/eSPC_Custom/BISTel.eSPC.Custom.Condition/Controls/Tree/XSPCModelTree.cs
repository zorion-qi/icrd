using System;
using System.Collections.Generic;
using System.Text;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition;
using BISTel.PeakPerformance.Client.BISTelControl;
using System.Windows.Forms;
using BISTel.PeakPerformance.Client.BISTelControl.BConditionTree;
using BISTel.PeakPerformance.Client.CommonLibrary;
using System.Data;
using BISTel.PeakPerformance.Client.BaseUserCtrl.DynamicCondition.DCControl;
using BISTel.eSPC.Common;
using System.Drawing;
using System.Collections;
using BISTel.eSPC.Condition.Controls.Tree;
using BISTel.PeakPerformance.Client.DataHandler;

namespace BISTel.eSPC.Custom.Condition.Controls.Tree
{
    public class XSPCModelTree : TreeInterface
    {
        #region : Field

        private TreeNode _treeNode = null;
        BTreeNode btnRoot = null;
        public DataTable dtLine = null;
        public DataTable dtArea = null;
        Initialization _Initialization;
        BTreeNode btnSPCModel = null;
        public string _sEqpModel = string.Empty;

        public eSPCCustomWebService.eSPCCustomWebService _wsCustomSPC = null;

        #endregion

        #region : Initialization

        public XSPCModelTree(BTreeView btv)
        {
            this._wsCustomSPC = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();
            this.XTreeView = btv;
            _Initialization = new Initialization();
            //btv.BeforeExpand += new TreeViewCancelEventHandler(Tree_BeforeExpand);
            btv.RefreshNode += new BTreeView.RefreshNodeEventHandler(Tree_RefreshNode);
        }

        #endregion

        #region : Public

        public void AddRootNode(TreeNode node)
        {
            if (BTreeView.IsOnlyDummyNode((BTreeNode)node))
                node.Nodes.Clear();

            TreeNode tnCurrent = node;
            _treeNode = node;

            DCValueOfTree dcValue = TreeDCUtil.GetDCValue(node);

            if (tnCurrent.Nodes.Count <= 0)
                AddSPCModelNode(tnCurrent);

            if (tnCurrent.Nodes.Count > 0) return;
        }

        public void AddRootNode()
        {
            _treeNode = null;
            AddSPCModelNode();
        }

        public void Tree_RefreshNode(object sender, RefreshNodeEventArgs e)
        {
            _treeNode = null;
            AddSPCModelNode();
        }

        public void Tree_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
        }

        #endregion

        #region : Private

        private string getReplace(string argValue)
        {
            if(string.IsNullOrEmpty(argValue))
            return argValue;
            else
            return "'"+argValue.Replace(",","','")+"'";        
        }
        private void AddSPCModelNode()
        {
            DataSet ds = null;
            DataSet dsGroup = new DataSet();

            if(this.dtArea == null)
            {
                LinkedList llstData = new LinkedList();

                llstData.Add(Definition.CONDITION_KEY_LINE_RAWID, this.LineRawid);
                llstData.Add(Definition.CONDITION_KEY_AREA_RAWID, this.AreaRawid);

                if (!string.IsNullOrEmpty(this.EqpModelName))
                    llstData.Add(Definition.CONDITION_KEY_EQP_MODEL, EqpModelName);

                if (!string.IsNullOrEmpty(this.ParamTypeCD))
                    llstData.Add(Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD, this.ParamTypeCD);

                if (!string.IsNullOrEmpty(this.FilterValue))
                    llstData.Add("FILTER", this.FilterValue);

                if (this.LineRawid == null || this.LineRawid.Length == 0)
                    return;

                ds = _wsCustomSPC.GetSPCModel(llstData.GetSerialData());

                //获取虚拟Group
                dsGroup = _wsCustomSPC.GetVirtualGroupList(this.LineRawid, this.AreaRawid, this._sEqpModel);

            }

            ArrayList arrGroup = new ArrayList();

            //Root Node 생성
            if (this.btnSPCModel == null)
            {
                this.btnSPCModel = TreeDCUtil.CreateBTreeNode("SPC MODEL LIST", "SPC MODEL LIST", "SPC MODEL LIST");
                btnSPCModel.IsVisibleCheckBox = false;
                btnSPCModel.IsFolder = true;
                btnSPCModel.IsVisibleNodeType = true;
                this.XTreeView.Nodes.Add(btnSPCModel);
            }
            else
            {
                this.btnSPCModel.Nodes.Clear();
            }

            //Root의 자식 Node 생성(SPC Model Group) 
            foreach (DataRow dr in dsGroup.Tables[0].Rows)
            {
                if (!arrGroup.Contains(dr[COLUMN.GROUP_NAME].ToString()))
                {
                    string sGroupName = dr[COLUMN.GROUP_NAME].ToString();
                    DataRow[] drGroup = dsGroup.Tables[0].Select(string.Format("GROUP_NAME = '{0}'", sGroupName), "GROUP_NAME ASC");

                    this.btnRoot = TreeDCUtil.CreateBTreeNode(dr[COLUMN.GROUP_NAME].ToString(), dr[COLUMN.GROUP_NAME].ToString(), dr[COLUMN.GROUP_NAME].ToString());
                    btnRoot.IsVisibleCheckBox = false;
                    btnRoot.IsFolder = true;
                    btnRoot.IsVisibleNodeType = true;
                    ((DCValueOfTree)btnRoot.Tag).ContextId = Definition.CONDITION_KEY_GROUP_NAME;
                    btnSPCModel.Nodes.Add(btnRoot);
                   
                    arrGroup.Add(btnRoot.Text);

                    
                    DataRow[] drSelectModel = null;

                    string model_rawids = "";

                    foreach (DataRow rowGroup in drGroup)
                    {
                        if (string.IsNullOrEmpty(model_rawids))
                            model_rawids = string.Format("'{0}'", rowGroup[Definition.CONDITION_KEY_RAWID]);
                        else
                            model_rawids += string.Format(",'{0}'", rowGroup[Definition.CONDITION_KEY_RAWID]);
                    }


                    drSelectModel = ds.Tables[0].Select(string.Format("RAWID in ({0})", model_rawids));

                    foreach (DataRow row in drSelectModel)
                    {
                        string sRawid = row[Definition.CONDITION_KEY_RAWID].ToString();
                        string sSPCModelName = row[Definition.CONDITION_KEY_SPC_MODEL_NAME].ToString();

                        BTreeNode btn = TreeDCUtil.CreateBTreeNode(Definition.DynamicCondition_Search_key.SPCMODEL, sRawid, sSPCModelName);
                        ((DCValueOfTree)btn.Tag).AdditionalValue.Add(COLUMN.LOCATION_RAWID, row[COLUMN.LOCATION_RAWID].ToString());
                        ((DCValueOfTree)btn.Tag).AdditionalValue.Add(COLUMN.AREA_RAWID, row[COLUMN.AREA_RAWID].ToString());
                        btn.IsVisibleCheckBox = this.IsShowCheck;
                        btn.IsFolder = false;
                        btn.IsVisibleNodeType = true;
                        if (!this.IsLastNode)
                            btn.Nodes.Add(BTreeView.CreateDummyNode());

                        btnRoot.Nodes.Add(btn);
                    }
                    
                    //btnRoot.ExpandAll();
                }
            }

            //this.btnSPCModel.ExpandAll();
            this.btnSPCModel.Expand();
        }

        private void AddSPCModelNode(TreeNode tnCurrent)
        {

            if (tnCurrent.Nodes.Count > 0)
                return;

            LinkedList llstData = new LinkedList();

            llstData.Add(Definition.CONDITION_KEY_LINE_RAWID, this.LineRawid);
            llstData.Add(Definition.CONDITION_KEY_AREA_RAWID, this.AreaRawid);

            if (!string.IsNullOrEmpty(this.EqpModelName))
            llstData.Add(Definition.CONDITION_KEY_EQP_MODEL, getReplace(EqpModelName));
            
            if(!string.IsNullOrEmpty(this.ParamTypeCD))
                llstData.Add(Definition.DynamicCondition_Condition_key.PARAM_TYPE_CD, this.ParamTypeCD);

            if (!string.IsNullOrEmpty(this.FilterValue))
                llstData.Add("FILTER", this.FilterValue);

            DataSet ds = _wsCustomSPC.GetSPCModel(llstData.GetSerialData());

            if (ds == null || ds.Tables.Count <= 0)
                return;

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                string sRawid = ds.Tables[0].Rows[i][Definition.CONDITION_KEY_RAWID].ToString();
                string sSPCModelName = ds.Tables[0].Rows[i][Definition.CONDITION_KEY_SPC_MODEL_NAME].ToString();

                BTreeNode btn = TreeDCUtil.CreateBTreeNode(Definition.DynamicCondition_Search_key.SPCMODEL, sRawid, sSPCModelName);
                ((DCValueOfTree) btn.Tag).AdditionalValue.Add(COLUMN.LOCATION_RAWID, ds.Tables[0].Rows[i][COLUMN.LOCATION_RAWID].ToString());
                ((DCValueOfTree) btn.Tag).AdditionalValue.Add(COLUMN.AREA_RAWID, ds.Tables[0].Rows[i][COLUMN.AREA_RAWID].ToString());
                btn.IsVisibleCheckBox = this.IsShowCheck;
                btn.IsFolder = false;
                btn.IsVisibleNodeType = true;
                //btn.ImageIndexList.Add((int)ImageLoader.TREE_IMAGE_INDEX.EQP);
                //btn.ImageIndex = (int)ImageLoader.TREE_IMAGE_INDEX.EQP;
                if (!this.IsLastNode)
                    btn.Nodes.Add(BTreeView.CreateDummyNode());

                tnCurrent.Nodes.Add(btn);
            }
        }

        #endregion

    }
}
