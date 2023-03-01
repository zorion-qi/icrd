using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EESMainContainer
{
    public partial class HelloFramework : Form
    {
        public HelloFramework(float confversion)
        {
            InitializeComponent();
            this.textBox1.Text = "Configuration Version: " + confversion;
            this.btnOK.Select();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
