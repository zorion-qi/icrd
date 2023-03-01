namespace Encryption
{
    partial class Form1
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
            this.encryptionUC1 = new Encryption.EncryptionUC();
            this.SuspendLayout();
            // 
            // encryptionUC1
            // 
            this.encryptionUC1.BackColor = System.Drawing.Color.White;
            this.encryptionUC1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.encryptionUC1.Location = new System.Drawing.Point(0, 0);
            this.encryptionUC1.Name = "encryptionUC1";
            this.encryptionUC1.Size = new System.Drawing.Size(760, 353);
            this.encryptionUC1.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 353);
            this.Controls.Add(this.encryptionUC1);
            this.Name = "Form1";
            this.Text = "Encryption/Decryption Tool";
            this.ResumeLayout(false);

        }

        #endregion

        private EncryptionUC encryptionUC1;
    }
}

