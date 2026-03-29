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
    public partial class ADMIN_DASHBOARD : Telerik.WinControls.UI.RadForm
    {
        public ADMIN_DASHBOARD()
        {
            InitializeComponent();
        }

        private void gunaTileButton1_Click(object sender, EventArgs e)
        {
            CREATENEW we = new CREATENEW();
            we.ShowDialog();
            this.Dispose();
            return;
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            Admin_Login we = new Admin_Login();
            we.ShowDialog();
            this.Dispose();
        }
    }
}
