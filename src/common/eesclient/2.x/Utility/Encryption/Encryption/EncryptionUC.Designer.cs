namespace Encryption
{
    partial class EncryptionUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EncryptionUC));
            this.rtxtDecrypt = new System.Windows.Forms.RichTextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.pnlBase = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.gbDecrypt = new System.Windows.Forms.GroupBox();
            this.pnlDecButton = new System.Windows.Forms.Panel();
            this.btnDecOpen = new System.Windows.Forms.Button();
            this.btnDecSave = new System.Windows.Forms.Button();
            this.btnDec2Enc = new System.Windows.Forms.Button();
            this.gbEncrypt = new System.Windows.Forms.GroupBox();
            this.rtxtEncrypt = new System.Windows.Forms.RichTextBox();
            this.pnlEncButton = new System.Windows.Forms.Panel();
            this.btnEncOpen = new System.Windows.Forms.Button();
            this.btnEncSave = new System.Windows.Forms.Button();
            this.btnEnc2Dec = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gbKeyGen = new System.Windows.Forms.GroupBox();
            this.pnlKeyText = new System.Windows.Forms.Panel();
            this.txtKey = new System.Windows.Forms.TextBox();
            this.pnlKeyButton = new System.Windows.Forms.Panel();
            this.bntGenerate = new System.Windows.Forms.Button();
            this.pnlBase.SuspendLayout();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.gbDecrypt.SuspendLayout();
            this.pnlDecButton.SuspendLayout();
            this.gbEncrypt.SuspendLayout();
            this.pnlEncButton.SuspendLayout();
            this.gbKeyGen.SuspendLayout();
            this.pnlKeyText.SuspendLayout();
            this.pnlKeyButton.SuspendLayout();
            this.SuspendLayout();
            // 
            // rtxtDecrypt
            // 
            this.rtxtDecrypt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtxtDecrypt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtxtDecrypt.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtxtDecrypt.Location = new System.Drawing.Point(3, 46);
            this.rtxtDecrypt.Name = "rtxtDecrypt";
            this.rtxtDecrypt.Size = new System.Drawing.Size(381, 254);
            this.rtxtDecrypt.TabIndex = 80;
            this.rtxtDecrypt.Text = "";
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.btnSave.Location = new System.Drawing.Point(169, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(70, 25);
            this.btnSave.TabIndex = 40;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnOpen
            // 
            this.btnOpen.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnOpen.BackgroundImage")));
            this.btnOpen.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOpen.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.btnOpen.Location = new System.Drawing.Point(93, 0);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(70, 25);
            this.btnOpen.TabIndex = 30;
            this.btnOpen.Text = "Open";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // pnlBase
            // 
            this.pnlBase.Controls.Add(this.splitContainer1);
            this.pnlBase.Controls.Add(this.panel1);
            this.pnlBase.Controls.Add(this.gbKeyGen);
            this.pnlBase.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBase.Location = new System.Drawing.Point(0, 0);
            this.pnlBase.Name = "pnlBase";
            this.pnlBase.Padding = new System.Windows.Forms.Padding(5);
            this.pnlBase.Size = new System.Drawing.Size(758, 369);
            this.pnlBase.TabIndex = 4;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(5, 61);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.gbDecrypt);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gbEncrypt);
            this.splitContainer1.Size = new System.Drawing.Size(748, 303);
            this.splitContainer1.SplitterDistance = 387;
            this.splitContainer1.TabIndex = 300;
            // 
            // gbDecrypt
            // 
            this.gbDecrypt.Controls.Add(this.rtxtDecrypt);
            this.gbDecrypt.Controls.Add(this.pnlDecButton);
            this.gbDecrypt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbDecrypt.Location = new System.Drawing.Point(0, 0);
            this.gbDecrypt.Name = "gbDecrypt";
            this.gbDecrypt.Size = new System.Drawing.Size(387, 303);
            this.gbDecrypt.TabIndex = 1;
            this.gbDecrypt.TabStop = false;
            this.gbDecrypt.Text = "Decrypted Text";
            // 
            // pnlDecButton
            // 
            this.pnlDecButton.Controls.Add(this.btnDecOpen);
            this.pnlDecButton.Controls.Add(this.btnDecSave);
            this.pnlDecButton.Controls.Add(this.btnDec2Enc);
            this.pnlDecButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDecButton.Location = new System.Drawing.Point(3, 16);
            this.pnlDecButton.Name = "pnlDecButton";
            this.pnlDecButton.Size = new System.Drawing.Size(381, 30);
            this.pnlDecButton.TabIndex = 2;
            // 
            // btnDecOpen
            // 
            this.btnDecOpen.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDecOpen.BackgroundImage")));
            this.btnDecOpen.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDecOpen.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnDecOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.btnDecOpen.Location = new System.Drawing.Point(3, 3);
            this.btnDecOpen.Name = "btnDecOpen";
            this.btnDecOpen.Size = new System.Drawing.Size(70, 25);
            this.btnDecOpen.TabIndex = 50;
            this.btnDecOpen.Text = "Open";
            this.btnDecOpen.UseVisualStyleBackColor = true;
            this.btnDecOpen.Click += new System.EventHandler(this.btnDecOpen_Click);
            // 
            // btnDecSave
            // 
            this.btnDecSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDecSave.BackgroundImage")));
            this.btnDecSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDecSave.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnDecSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.btnDecSave.Location = new System.Drawing.Point(79, 3);
            this.btnDecSave.Name = "btnDecSave";
            this.btnDecSave.Size = new System.Drawing.Size(70, 25);
            this.btnDecSave.TabIndex = 60;
            this.btnDecSave.Text = "Save";
            this.btnDecSave.UseVisualStyleBackColor = true;
            this.btnDecSave.Click += new System.EventHandler(this.btnDecSave_Click);
            // 
            // btnDec2Enc
            // 
            this.btnDec2Enc.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDec2Enc.BackgroundImage")));
            this.btnDec2Enc.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDec2Enc.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnDec2Enc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.btnDec2Enc.Location = new System.Drawing.Point(155, 3);
            this.btnDec2Enc.Name = "btnDec2Enc";
            this.btnDec2Enc.Size = new System.Drawing.Size(70, 25);
            this.btnDec2Enc.TabIndex = 70;
            this.btnDec2Enc.Text = "Encrypt";
            this.btnDec2Enc.UseVisualStyleBackColor = true;
            this.btnDec2Enc.Click += new System.EventHandler(this.btnDec2Enc_Click);
            // 
            // gbEncrypt
            // 
            this.gbEncrypt.Controls.Add(this.rtxtEncrypt);
            this.gbEncrypt.Controls.Add(this.pnlEncButton);
            this.gbEncrypt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbEncrypt.Location = new System.Drawing.Point(0, 0);
            this.gbEncrypt.Name = "gbEncrypt";
            this.gbEncrypt.Size = new System.Drawing.Size(357, 303);
            this.gbEncrypt.TabIndex = 2;
            this.gbEncrypt.TabStop = false;
            this.gbEncrypt.Text = "Encrypted Text";
            // 
            // rtxtEncrypt
            // 
            this.rtxtEncrypt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtxtEncrypt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtxtEncrypt.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtxtEncrypt.Location = new System.Drawing.Point(3, 46);
            this.rtxtEncrypt.Name = "rtxtEncrypt";
            this.rtxtEncrypt.Size = new System.Drawing.Size(351, 254);
            this.rtxtEncrypt.TabIndex = 120;
            this.rtxtEncrypt.Text = "";
            // 
            // pnlEncButton
            // 
            this.pnlEncButton.Controls.Add(this.btnEncOpen);
            this.pnlEncButton.Controls.Add(this.btnEncSave);
            this.pnlEncButton.Controls.Add(this.btnEnc2Dec);
            this.pnlEncButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncButton.Location = new System.Drawing.Point(3, 16);
            this.pnlEncButton.Name = "pnlEncButton";
            this.pnlEncButton.Size = new System.Drawing.Size(351, 30);
            this.pnlEncButton.TabIndex = 3;
            // 
            // btnEncOpen
            // 
            this.btnEncOpen.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnEncOpen.BackgroundImage")));
            this.btnEncOpen.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEncOpen.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnEncOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.btnEncOpen.Location = new System.Drawing.Point(3, 3);
            this.btnEncOpen.Name = "btnEncOpen";
            this.btnEncOpen.Size = new System.Drawing.Size(70, 25);
            this.btnEncOpen.TabIndex = 90;
            this.btnEncOpen.Text = "Open";
            this.btnEncOpen.UseVisualStyleBackColor = true;
            this.btnEncOpen.Click += new System.EventHandler(this.btnEncOpen_Click);
            // 
            // btnEncSave
            // 
            this.btnEncSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnEncSave.BackgroundImage")));
            this.btnEncSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEncSave.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnEncSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.btnEncSave.Location = new System.Drawing.Point(79, 3);
            this.btnEncSave.Name = "btnEncSave";
            this.btnEncSave.Size = new System.Drawing.Size(70, 25);
            this.btnEncSave.TabIndex = 100;
            this.btnEncSave.Text = "Save";
            this.btnEncSave.UseVisualStyleBackColor = true;
            this.btnEncSave.Click += new System.EventHandler(this.btnEncSave_Click);
            // 
            // btnEnc2Dec
            // 
            this.btnEnc2Dec.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnEnc2Dec.BackgroundImage")));
            this.btnEnc2Dec.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEnc2Dec.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnEnc2Dec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.btnEnc2Dec.Location = new System.Drawing.Point(155, 2);
            this.btnEnc2Dec.Name = "btnEnc2Dec";
            this.btnEnc2Dec.Size = new System.Drawing.Size(70, 25);
            this.btnEnc2Dec.TabIndex = 110;
            this.btnEnc2Dec.Text = "Decrypt";
            this.btnEnc2Dec.UseVisualStyleBackColor = true;
            this.btnEnc2Dec.Click += new System.EventHandler(this.btnEnc2Dec_Click);
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(5, 56);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(748, 5);
            this.panel1.TabIndex = 3;
            // 
            // gbKeyGen
            // 
            this.gbKeyGen.Controls.Add(this.pnlKeyText);
            this.gbKeyGen.Controls.Add(this.pnlKeyButton);
            this.gbKeyGen.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbKeyGen.Location = new System.Drawing.Point(5, 5);
            this.gbKeyGen.Name = "gbKeyGen";
            this.gbKeyGen.Size = new System.Drawing.Size(748, 51);
            this.gbKeyGen.TabIndex = 0;
            this.gbKeyGen.TabStop = false;
            this.gbKeyGen.Text = "Key Selection/Generation";
            // 
            // pnlKeyText
            // 
            this.pnlKeyText.Controls.Add(this.txtKey);
            this.pnlKeyText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKeyText.Location = new System.Drawing.Point(3, 16);
            this.pnlKeyText.Name = "pnlKeyText";
            this.pnlKeyText.Size = new System.Drawing.Size(500, 32);
            this.pnlKeyText.TabIndex = 5;
            // 
            // txtKey
            // 
            this.txtKey.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtKey.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKey.Location = new System.Drawing.Point(0, 0);
            this.txtKey.Name = "txtKey";
            this.txtKey.Size = new System.Drawing.Size(500, 23);
            this.txtKey.TabIndex = 10;
            // 
            // pnlKeyButton
            // 
            this.pnlKeyButton.Controls.Add(this.bntGenerate);
            this.pnlKeyButton.Controls.Add(this.btnOpen);
            this.pnlKeyButton.Controls.Add(this.btnSave);
            this.pnlKeyButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlKeyButton.Location = new System.Drawing.Point(503, 16);
            this.pnlKeyButton.Name = "pnlKeyButton";
            this.pnlKeyButton.Size = new System.Drawing.Size(242, 32);
            this.pnlKeyButton.TabIndex = 6;
            // 
            // bntGenerate
            // 
            this.bntGenerate.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bntGenerate.BackgroundImage")));
            this.bntGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bntGenerate.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.bntGenerate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(97)))), ((int)(((byte)(133)))));
            this.bntGenerate.Location = new System.Drawing.Point(17, 0);
            this.bntGenerate.Name = "bntGenerate";
            this.bntGenerate.Size = new System.Drawing.Size(70, 25);
            this.bntGenerate.TabIndex = 20;
            this.bntGenerate.Text = "Generate";
            this.bntGenerate.UseVisualStyleBackColor = true;
            this.bntGenerate.Click += new System.EventHandler(this.bntGenerate_Click);
            // 
            // EncryptionUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlBase);
            this.Name = "EncryptionUC";
            this.Size = new System.Drawing.Size(758, 369);
            this.pnlBase.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.ResumeLayout(false);
            this.gbDecrypt.ResumeLayout(false);
            this.pnlDecButton.ResumeLayout(false);
            this.gbEncrypt.ResumeLayout(false);
            this.pnlEncButton.ResumeLayout(false);
            this.gbKeyGen.ResumeLayout(false);
            this.pnlKeyText.ResumeLayout(false);
            this.pnlKeyText.PerformLayout();
            this.pnlKeyButton.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtxtDecrypt;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Panel pnlBase;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox gbDecrypt;
        private System.Windows.Forms.GroupBox gbEncrypt;
        private System.Windows.Forms.GroupBox gbKeyGen;
        private System.Windows.Forms.Panel pnlDecButton;
        private System.Windows.Forms.Button btnDecOpen;
        private System.Windows.Forms.Button btnDecSave;
        private System.Windows.Forms.Button btnDec2Enc;
        private System.Windows.Forms.RichTextBox rtxtEncrypt;
        private System.Windows.Forms.Panel pnlEncButton;
        private System.Windows.Forms.Button btnEncOpen;
        private System.Windows.Forms.Button btnEncSave;
        private System.Windows.Forms.Button btnEnc2Dec;
        private System.Windows.Forms.Panel pnlKeyText;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Panel pnlKeyButton;
        private System.Windows.Forms.Button bntGenerate;
        private System.Windows.Forms.Panel panel1;
    }
}
