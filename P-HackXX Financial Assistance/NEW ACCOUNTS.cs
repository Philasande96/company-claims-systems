using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;

namespace P_HackXX_Financial_Assistance
{
    public partial class NEW_ACCOUNTS : Telerik.WinControls.UI.RadForm
    {
        public NEW_ACCOUNTS()
        {
            InitializeComponent();
        }

        private void uiButton6_Click(object sender, EventArgs e)
        {
            Admin_Login we = new Admin_Login();
            we.ShowDialog();
            this.Dispose();
        }
    }
}
