using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;

using BISTel.PeakPerformance.Client.BaseUserCtrl;
using BISTel.PeakPerformance.Client.CommonLibrary;
using BISTel.eFDC.Common;

namespace BISTel.eSPC.Custom.Page.Common.Popup
{
    public partial class LotChangeXAxisPopup : BasePopupFrm
    {
        private BTChartUC Chart;
        private readonly DataSet _ds;
        private readonly LinkedList _lk = new LinkedList();
        private string _sColumn;

        public DialogResult ButtonResult { get; set; }

        public LotChangeXAxisPopup(DataSet ds)
        {
            InitializeComponent();
            _ds = ds;
            InitializeLayout();
        }

        public LotChangeXAxisPopup(BTChartUC ChartParent, DataSet ds)
        {
            InitializeComponent();
            _ds = ds;
            Chart = ChartParent;
            InitializeLayout();
        }

        public void InitializeLayout()
        {
            try
            {
                Image bulletImg = CommonUtility.GetImage(Definition.BUTTON_KEY_BULLET);
                this.blblbullet01.Image = bulletImg;
            }
            catch (Exception ex)
            {
                BISTel.PeakPerformance.Client.CommonLibrary.LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
            }

            bcb_Kind.Items.Clear();

            _lk.Add("VALUE", "VALUE");
            bcb_Kind.Items.Add("VALUE");

            _lk.Add("TIME", "TIME");
            bcb_Kind.Items.Add("TIME");

            for (int i = 0; i < _ds.Tables[0].Columns.Count; i++)
            {
                string columnNameUpper = _ds.Tables[0].Columns[i].ColumnName.ToUpper();

                if (columnNameUpper.Equals("TIME") || columnNameUpper.Equals("VALUE"))
                {
                    continue;
                }

                if (columnNameUpper.Contains("STEP_SUM_SECTION"))
                {
                    continue;
                }

                if (!IsNullDatas(_ds.Tables[0], columnNameUpper))
                {
                    _lk.Add(columnNameUpper, columnNameUpper);
                    bcb_Kind.Items.Add(columnNameUpper);
                }
            }

            if (_ds.Tables.Count > 1)
            {
                for (int i = 1; i < _ds.Tables.Count; i++)
                {
                    for (int j = 0; j < _ds.Tables[i].Columns.Count; j++)
                    {
                        string columnNameUpper = _ds.Tables[i].Columns[j].ColumnName.ToUpper();

                        try
                        {
                            if (_lk.Contains(columnNameUpper))
                            {
                                continue;
                            }

                            if (columnNameUpper.Contains("STEP_SUM_SECTION"))
                            {
                                continue;
                            }

                            if (!IsNullDatas(_ds.Tables[i], columnNameUpper))
                            {
                                _lk.Add(columnNameUpper, columnNameUpper);
                                bcb_Kind.Items.Add(columnNameUpper);
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Console.WriteLine(ex.ToString());
                            LogHandler.ExceptionLogWrite(Definition.APPLICATION_NAME, ex);
                        }
                    }
                }
            }
        }

        private bool IsNullDatas(DataTable dt, string columnName)
        {
            bool isNullData = false;

            string filter = string.Format("{0} IS NULL OR LEN(CONVERT({0}, 'System.String')) = 0", columnName);
            DataRow[] nullDatas = dt.Select(filter);
            if (dt.Rows.Count == nullDatas.Length)
            {
                isNullData = true;
            }

            return isNullData;
        }

        private void bcb_Kind_SelectedValueChanged(object sender, EventArgs e)
        {
            _sColumn = bcb_Kind.SelectedItem.ToString();
        }

        public string getXAxisColumn()
        {
            return _sColumn;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.ButtonResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.ButtonResult = DialogResult.Cancel;
            this.Close();
        }
    }
}