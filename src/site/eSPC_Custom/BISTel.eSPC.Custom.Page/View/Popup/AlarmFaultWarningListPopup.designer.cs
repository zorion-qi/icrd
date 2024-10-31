using BISTel.eFDC.Page.View;

namespace BISTel.eSPC.Custom.Page.View.Popup
{
    partial class AlarmFaultWarningListPopup
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            #region -- For Memory

            MemoryReleaseAction();
            
            #endregion

            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
            //DisposeControl();
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlarmFaultWarningListPopup));
            this.bArrangePanel1 = new BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bbtnAlarmListOK = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.bbtnAlarmListCancel = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.panel4 = new System.Windows.Forms.Panel();
            this.alarmFaultListUC = new BISTel.eFDC.Page.View.AlramFaultListUC();
            this.pnlContentsArea.SuspendLayout();
            this.bArrangePanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContentsArea
            // 
            this.pnlContentsArea.Controls.Add(this.alarmFaultListUC);
            this.pnlContentsArea.Controls.Add(this.panel4);
            this.pnlContentsArea.Controls.Add(this.splitter1);
            this.pnlContentsArea.Controls.Add(this.bArrangePanel1);
            // 
            // bArrangePanel1
            // 
            this.bArrangePanel1.BLabelAutoPadding = true;
            this.bArrangePanel1.BssClass = "DataArrPanel";
            this.bArrangePanel1.Controls.Add(this.panel1);
            this.bArrangePanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bArrangePanel1.IsCondition = true;
            this.bArrangePanel1.Key = "";
            this.bArrangePanel1.Location = new System.Drawing.Point(3, 520);
            this.bArrangePanel1.Name = "bArrangePanel1";
            this.bArrangePanel1.Padding_Bottom = 5;
            this.bArrangePanel1.Padding_Left = 5;
            this.bArrangePanel1.Padding_Right = 5;
            this.bArrangePanel1.Padding_Top = 5;
            this.bArrangePanel1.Size = new System.Drawing.Size(534, 20);
            this.bArrangePanel1.Space = 5;
            this.bArrangePanel1.TabIndex = 1;
            this.bArrangePanel1.Title = "";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.bbtnAlarmListOK);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.bbtnAlarmListCancel);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(534, 20);
            this.panel1.TabIndex = 2;
            // 
            // bbtnAlarmListOK
            // 
            this.bbtnAlarmListOK.AutoButtonSize = false;
            this.bbtnAlarmListOK.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnAlarmListOK.BackgroundImage")));
            this.bbtnAlarmListOK.BssClass = "ConditionButton";
            this.bbtnAlarmListOK.Dock = System.Windows.Forms.DockStyle.Right;
            this.bbtnAlarmListOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnAlarmListOK.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnAlarmListOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnAlarmListOK.IsMultiLanguage = true;
            this.bbtnAlarmListOK.Key = "FDC_POPUP_BUTTON_OK";
            this.bbtnAlarmListOK.Location = new System.Drawing.Point(370, 0);
            this.bbtnAlarmListOK.Name = "bbtnAlarmListOK";
            this.bbtnAlarmListOK.Size = new System.Drawing.Size(72, 20);
            this.bbtnAlarmListOK.TabIndex = 0;
            this.bbtnAlarmListOK.Text = "OK";
            this.bbtnAlarmListOK.ToolTipText = "";
            this.bbtnAlarmListOK.UseVisualStyleBackColor = true;
            this.bbtnAlarmListOK.Click += new System.EventHandler(this.bbtnAlarmListOK_Click);
            // 
            // panel3
            // 
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(442, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(10, 20);
            this.panel3.TabIndex = 4;
            // 
            // bbtnAlarmListCancel
            // 
            this.bbtnAlarmListCancel.AutoButtonSize = false;
            this.bbtnAlarmListCancel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnAlarmListCancel.BackgroundImage")));
            this.bbtnAlarmListCancel.BssClass = "ConditionButton";
            this.bbtnAlarmListCancel.Dock = System.Windows.Forms.DockStyle.Right;
            this.bbtnAlarmListCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnAlarmListCancel.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bbtnAlarmListCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnAlarmListCancel.IsMultiLanguage = true;
            this.bbtnAlarmListCancel.Key = "FDC_POPUP_BUTTON_CANCEL";
            this.bbtnAlarmListCancel.Location = new System.Drawing.Point(452, 0);
            this.bbtnAlarmListCancel.Name = "bbtnAlarmListCancel";
            this.bbtnAlarmListCancel.Size = new System.Drawing.Size(72, 20);
            this.bbtnAlarmListCancel.TabIndex = 0;
            this.bbtnAlarmListCancel.Text = "Cancel";
            this.bbtnAlarmListCancel.ToolTipText = "";
            this.bbtnAlarmListCancel.UseVisualStyleBackColor = true;
            this.bbtnAlarmListCancel.Click += new System.EventHandler(this.bbtnAlarmListCancel_Click);
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(524, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(10, 20);
            this.panel2.TabIndex = 3;
            // 
            // splitter1
            // 
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.splitter1.Enabled = false;
            this.splitter1.Location = new System.Drawing.Point(3, 517);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(534, 3);
            this.splitter1.TabIndex = 2;
            this.splitter1.TabStop = false;
            // 
            // panel4
            // 
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(534, 514);
            this.panel4.TabIndex = 3;
            this.panel4.Visible = false;
            // 
            // alarmFaultListUC
            // 
            this.alarmFaultListUC.ApplicationName = "";
            this.alarmFaultListUC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.alarmFaultListUC.BackColorHtml = "#DCDCDC";
            this.alarmFaultListUC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alarmFaultListUC.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.alarmFaultListUC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.alarmFaultListUC.ForeColorHtml = "#000000";
            this.alarmFaultListUC.FunctionName = "";
            this.alarmFaultListUC.Location = new System.Drawing.Point(3, 3);
            this.alarmFaultListUC.Name = "alarmFaultListUC";
            this.alarmFaultListUC.sessionData = null;
            this.alarmFaultListUC.Size = new System.Drawing.Size(534, 514);
            this.alarmFaultListUC.TabIndex = 0;
            this.alarmFaultListUC.URL = "";
            // 
            // AlarmFaultWarningListPopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(552, 576);
            this.Name = "AlarmFaultWarningListPopup";
            this.Resizable = true;
            this.Text = "AlarmFaultWarningListPopup";
            this.pnlContentsArea.ResumeLayout(false);
            this.bArrangePanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public AlramFaultListUC alarmFaultListUC;
        private BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel bArrangePanel1;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnAlarmListCancel;
        private System.Windows.Forms.Panel panel1;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnAlarmListOK;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.Panel panel4;
    }
}