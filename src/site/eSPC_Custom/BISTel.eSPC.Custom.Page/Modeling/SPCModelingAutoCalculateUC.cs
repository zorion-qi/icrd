using BISTel.eSPC.Common;
using BISTel.eSPC.Custom.Page.Common;
using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.PeakPerformance.Client.DataHandler;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BISTel.eSPC.Custom.Page.Modeling
{
    public partial class SPCModelingAutoCalculateUC : BasePageUCtrl
    {

        #region ::Field
        private string _chartType = "FDC";
        private MultiLanguageHandler _mlthandler;
        private string _sConditionSite = string.Empty;
        private string _sConditionFab = string.Empty;
        private DateTime _startTime = new DateTime();
        private DateTime _endTime = new DateTime();

        private Initialization _Initialization;
        private eSPCCustomWebService.eSPCCustomWebService _ws = null;

        private LinkedList _llCondition;
        private string _showContextRuleYN = "N";
        private DataSet _ds_ContextRule;

        #endregion

        public SPCModelingAutoCalculateUC()
        {
            InitializeComponent();
            calculateChart1.BackColor = Color.White;
        }

        #region ::Override
        /// <summary>
        /// 初始化
        /// </summary>
        public override void PageInit()
        {
            this.InitializePage();
            this.InitializeDataButton();
            this.InitializeBSpread();
            this.InitializeVariable();
        }

        /// <summary>
        /// Condition查询
        /// </summary>
        /// <param name="llCondition"></param>
        public override void PageSearch(LinkedList llCondition)
        {

        }

        #endregion

        #region ::Initialization
        /// <summary>
        /// 初始化Page
        /// </summary>
        private void InitializePage()
        {
            GlobalDefinition.IsDeveloping = true;
            base.KeyOfPage = this.GetType().FullName;

            this._Initialization = new Initialization();
            this._Initialization.InitializePath();
            this._mlthandler = MultiLanguageHandler.getInstance();
            if (this._ws == null)
            {
                this._ws = new WebServiceController<eSPCCustomWebService.eSPCCustomWebService>().Create();
            }
            _ws.Timeout = CustomDefine.WEBSERVICE_TIMEOUT;
        }

        private void InitializeVariable()
        {
            DataSet ds = _ws.GetCodeData(CustomDefine.CODE_CONFIG_MODELING_STATUS);
            if (DSUtil.CheckRowCount(ds))
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string code = ds.Tables[0].Rows[i][Definition.VARIABLE_CODE].ToString();
                    string name = ds.Tables[0].Rows[i][Definition.VARIABLE_NAME].ToString();

                    if (CustomDefine.MODELING_STATUS_SHOW_CONTEXT_RULE_YN.Equals(code))
                    {
                        this._showContextRuleYN = name;
                    }
                }
            }
        }

        /// <summary>
        /// 初始化按钮
        /// </summary>
        private void InitializeDataButton()
        {
            this._Initialization.InitializeButtonList(this.bbtnList, ref bsprData, CustomDefine.PAGE_KEY_SPC_AUTO_CALCULATE_UC, CustomDefine.BTNLIST_AUTO_CALCULATE, this.sessionData);
            //按钮权限
            base.ApplyAuthory(this.bbtnList);
        }

        /// <summary>
        /// 初始化Spread
        /// </summary>
        private void InitializeBSpread()
        {
            this._Initialization.InitializeColumnHeader(ref bsprData, CustomDefine.PAGE_KEY_SPC_AUTO_CALCULATE_UC, false, CustomDefine.PAGE_KEY_AUTO_CALCULATE_KEY);
            this.bsprData.IsCellCopy = true;
        }

        #endregion

        #region ::Functions
        #endregion
    }
}
