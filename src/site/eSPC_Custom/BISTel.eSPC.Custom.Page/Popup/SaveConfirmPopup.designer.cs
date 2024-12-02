namespace BISTel.eSPC.Custom.Page.Popup
{
    partial class SaveConfirmPopup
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
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SaveConfirmPopup));
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btxtMsg = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.pnlForceRefresh = new System.Windows.Forms.Panel();
            this.bchbForceRefresh = new BISTel.PeakPerformance.Client.BISTelControl.BCheckBox();
            this.btxtComment = new BISTel.PeakPerformance.Client.BISTelControl.BTextBox();
            this.bapnlButton = new BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel();
            this.bbtnOK = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.bbtnCANCEL = new BISTel.PeakPerformance.Client.BISTelControl.BButton();
            this.pnlContentsArea.SuspendLayout();
            this.pnl_Base.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlForceRefresh.SuspendLayout();
            this.bapnlButton.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContentsArea
            // 
            this.pnlContentsArea.Controls.Add(this.pnl_Base);
            this.pnlContentsArea.Padding = new System.Windows.Forms.Padding(5);
            this.pnlContentsArea.Size = new System.Drawing.Size(460, 140);
            // 
            // pnl_Base
            // 
            this.pnl_Base.Controls.Add(this.pnlMain);
            this.pnl_Base.Controls.Add(this.bapnlButton);
            this.pnl_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Base.Location = new System.Drawing.Point(5, 5);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(450, 130);
            this.pnl_Base.TabIndex = 0;
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.btxtMsg);
            this.pnlMain.Controls.Add(this.pnlForceRefresh);
            this.pnlMain.Controls.Add(this.btxtComment);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(5, 15, 5, 0);
            this.pnlMain.Size = new System.Drawing.Size(450, 98);
            this.pnlMain.TabIndex = 1;
            // 
            // btxtMsg
            // 
            this.btxtMsg.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btxtMsg.BssClass = "";
            this.btxtMsg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btxtMsg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtMsg.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtMsg.IsMultiLanguage = true;
            this.btxtMsg.Key = "";
            this.btxtMsg.Location = new System.Drawing.Point(5, 15);
            this.btxtMsg.Multiline = true;
            this.btxtMsg.Name = "btxtMsg";
            this.btxtMsg.Size = new System.Drawing.Size(440, 27);
            this.btxtMsg.TabIndex = 3;
            this.btxtMsg.TabStop = false;
            this.btxtMsg.Text = "Msg";
            // 
            // pnlForceRefresh
            // 
            this.pnlForceRefresh.Controls.Add(this.bchbForceRefresh);
            this.pnlForceRefresh.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlForceRefresh.Location = new System.Drawing.Point(5, 42);
            this.pnlForceRefresh.Name = "pnlForceRefresh";
            this.pnlForceRefresh.Size = new System.Drawing.Size(440, 25);
            this.pnlForceRefresh.TabIndex = 7;
            // 
            // bchbForceRefresh
            // 
            this.bchbForceRefresh.BssClass = "";
            this.bchbForceRefresh.Dock = System.Windows.Forms.DockStyle.Left;
            this.bchbForceRefresh.IsMultiLanguage = true;
            this.bchbForceRefresh.Key = "";
            this.bchbForceRefresh.Location = new System.Drawing.Point(0, 0);
            this.bchbForceRefresh.Name = "bchbForceRefresh";
            this.bchbForceRefresh.Size = new System.Drawing.Size(200, 25);
            this.bchbForceRefresh.TabIndex = 4;
            this.bchbForceRefresh.TabStop = false;
            this.bchbForceRefresh.Text = "Force Refresh";
            this.bchbForceRefresh.UseVisualStyleBackColor = true;
            // 
            // btxtComment
            // 
            this.btxtComment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btxtComment.BssClass = "";
            this.btxtComment.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btxtComment.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btxtComment.InputDataType = BISTel.PeakPerformance.Client.BISTelControl.BTextBox.InputType.String;
            this.btxtComment.IsMultiLanguage = true;
            this.btxtComment.Key = "";
            this.btxtComment.Location = new System.Drawing.Point(5, 67);
            this.btxtComment.Multiline = true;
            this.btxtComment.Name = "btxtComment";
            this.btxtComment.Size = new System.Drawing.Size(440, 31);
            this.btxtComment.TabIndex = 6;
            this.btxtComment.TabStop = false;
            this.btxtComment.Text = "Force Refresh Comment";
            // 
            // bapnlButton
            // 
            this.bapnlButton.BLabelAutoPadding = true;
            this.bapnlButton.BssClass = "";
            this.bapnlButton.Controls.Add(this.bbtnOK);
            this.bapnlButton.Controls.Add(this.bbtnCANCEL);
            this.bapnlButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bapnlButton.IsCondition = false;
            this.bapnlButton.Key = "";
            this.bapnlButton.Location = new System.Drawing.Point(0, 98);
            this.bapnlButton.Name = "bapnlButton";
            this.bapnlButton.Padding_Bottom = 5;
            this.bapnlButton.Padding_Left = 5;
            this.bapnlButton.Padding_Right = 5;
            this.bapnlButton.Padding_Top = 5;
            this.bapnlButton.Size = new System.Drawing.Size(450, 32);
            this.bapnlButton.Space = 5;
            this.bapnlButton.TabIndex = 5;
            this.bapnlButton.Title = "";
            // 
            // bbtnOK
            // 
            this.bbtnOK.AutoButtonSize = false;
            this.bbtnOK.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnOK.BackgroundImage")));
            this.bbtnOK.BssClass = "ConditionButton";
            this.bbtnOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnOK.IsMultiLanguage = true;
            this.bbtnOK.Key = "";
            this.bbtnOK.Location = new System.Drawing.Point(313, 6);
            this.bbtnOK.Name = "bbtnOK";
            this.bbtnOK.Size = new System.Drawing.Size(62, 21);
            this.bbtnOK.TabIndex = 1;
            this.bbtnOK.Text = "OK";
            this.bbtnOK.ToolTipText = "";
            this.bbtnOK.UseVisualStyleBackColor = true;
            this.bbtnOK.Click += new System.EventHandler(this.bbtnOK_Click);
            // 
            // bbtnCANCEL
            // 
            this.bbtnCANCEL.AutoButtonSize = false;
            this.bbtnCANCEL.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bbtnCANCEL.BackgroundImage")));
            this.bbtnCANCEL.BssClass = "ConditionButton";
            this.bbtnCANCEL.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bbtnCANCEL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bbtnCANCEL.IsMultiLanguage = true;
            this.bbtnCANCEL.Key = "";
            this.bbtnCANCEL.Location = new System.Drawing.Point(380, 6);
            this.bbtnCANCEL.Name = "bbtnCANCEL";
            this.bbtnCANCEL.Size = new System.Drawing.Size(62, 21);
            this.bbtnCANCEL.TabIndex = 2;
            this.bbtnCANCEL.Text = "CANCEL";
            this.bbtnCANCEL.ToolTipText = "";
            this.bbtnCANCEL.UseVisualStyleBackColor = true;
            this.bbtnCANCEL.Click += new System.EventHandler(this.bbtnCANCEL_Click);
            // 
            // SaveConfirmPopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(472, 173);
            this.ContentsAreaMinHeight = 130;
            this.ContentsAreaMinWidth = 450;
            this.Name = "SaveConfirmPopup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Title = "Save Confirm";
            this.pnlContentsArea.ResumeLayout(false);
            this.pnl_Base.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlForceRefresh.ResumeLayout(false);
            this.bapnlButton.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Panel pnlMain;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnOK;
        private BISTel.PeakPerformance.Client.BISTelControl.BButton bbtnCANCEL;
        private BISTel.PeakPerformance.Client.BISTelControl.BTextBox btxtMsg;
        private BISTel.PeakPerformance.Client.BISTelControl.BTextBox btxtComment;
        private BISTel.PeakPerformance.Client.BISTelControl.BArrangePanel bapnlButton;
        private BISTel.PeakPerformance.Client.BISTelControl.BCheckBox bchbForceRefresh;
        private System.Windows.Forms.Panel pnlForceRefresh;
    }
}