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
    public partial class Admin_Login : Telerik.WinControls.UI.RadForm
    {
        public Admin_Login()
        {
            InitializeComponent();
        }

        private void gunaCircleButton1_Click(object sender, EventArgs e)
        {
            NEW_ACCOUNTS we = new NEW_ACCOUNTS();
            we.ShowDialog();
            this.Dispose();
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            ADMIN_DASHBOARD we = new ADMIN_DASHBOARD();
            we.ShowDialog();
            this.Dispose();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
