using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Encryption
{
    public partial class EncryptionUC : UserControl
    {
        private readonly string _hidden = "pa$$ward";
        // pa$$ward : 7061242477617264
        private readonly string _bistel = "7061242477617264";

        #region : Constructor

        public EncryptionUC()
        {
            InitializeComponent();

            Initialize();
        }
      
        #endregion

        #region : Initialize

        private void Initialize()
        {
            
        }

        #endregion

        #region : Key Generator Event
        private void bntGenerate_Click(object sender, EventArgs e)
        {
            string genKey = AES256Cipher.GenerateKey();
            this.txtKey.Text = genKey;
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.RestoreDirectory = true;
            System.IO.StreamReader stream = null;
            try
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    stream = new System.IO.StreamReader(dialog.FileName, Encoding.UTF8);

                    string fileContents = "";
                    fileContents = stream.ReadToEnd();
                    this.txtKey.Text = fileContents;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("File Open Error : " + ex.Message);
            }
            finally
            {
                if (stream != null) stream.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.RestoreDirectory = true;
            try
            {
                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    string fileContents = this.txtKey.Text;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(saveFile.FileName))
                    {
                        file.Write(fileContents);
                        MessageBox.Show("Save Completed");
                        file.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("File Save Error : " + ex.Message);
            }
        }

        #endregion

        #region Decrypted Text Event

        private void btnDecOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.RestoreDirectory = true;
            System.IO.StreamReader stream = null;
            try
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    stream = new System.IO.StreamReader(dialog.FileName, Encoding.UTF8);

                    string fileContents = "";
                    fileContents = stream.ReadToEnd();
                    this.rtxtDecrypt.Text = fileContents;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("File Open Error : " + ex.Message);
            }
            finally
            {
                if (stream != null) stream.Close();
            }
        }

        private void btnDecSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.RestoreDirectory = true;
            try
            {
                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    string fileContents = this.rtxtDecrypt.Text;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(saveFile.FileName))
                    {
                        file.Write(fileContents);
                        MessageBox.Show("Save Completed");
                        file.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("File Save Error : " + ex.Message);
            }
        }

        private void btnDec2Enc_Click(object sender, EventArgs e)
        {
            if (this.txtKey.Text.Trim().Length < 64)
            {
                MessageBox.Show("Invalid Key Length.");
                return;
            }
            if (this.rtxtDecrypt.Text.Trim().Length == 0)
            {
                MessageBox.Show("There is no plain text to be encrypted.");
                return;
            }

            string l_txtHexkey = this.txtKey.Text;
            string l_key = l_txtHexkey.Substring(0, 64 - _bistel.Length) + _bistel;

            string l_decText = this.rtxtDecrypt.Text;
            string l_encrypted = AES256Cipher.Encrypt(l_decText, l_key, null);
            this.rtxtEncrypt.Text = l_encrypted;
        }

        #endregion

        #region Encrypted Text Event

        private void btnEncOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.RestoreDirectory = true;
            System.IO.StreamReader stream = null;
            try
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    stream = new System.IO.StreamReader(dialog.FileName, Encoding.UTF8);

                    string fileContents = "";
                    fileContents = stream.ReadToEnd();
                    this.rtxtEncrypt.Text = fileContents;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("File Open Error : " + ex.Message);
            }
            finally
            {
                if (stream != null) stream.Close();
            }
        }

        private void btnEncSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.RestoreDirectory = true;
            try
            {
                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    string fileContents = this.rtxtEncrypt.Text;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(saveFile.FileName))
                    {
                        file.Write(fileContents);
                        MessageBox.Show("Save Completed");
                        file.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("File Save Error : " + ex.Message);
            }
        }

        private void btnEnc2Dec_Click(object sender, EventArgs e)
        {
            if (this.txtKey.Text.Trim().Length < 64)
            {
                MessageBox.Show("Invalid Key Length.");
                return;
            }
            if (this.rtxtEncrypt.Text.Trim().Length == 0)
            {
                MessageBox.Show("There is no encrypted data to be decrypted.");
                return;
            }

            string l_txtHexkey = this.txtKey.Text;
            string l_key = l_txtHexkey.Substring(0, 64 - _bistel.Length) + _bistel;

            string l_encText = this.rtxtEncrypt.Text;
            string l_decrypted = AES256Cipher.Decrypt(l_encText, l_key, null);
            this.rtxtDecrypt.Text = l_decrypted;
        }

        #endregion
    }
}
