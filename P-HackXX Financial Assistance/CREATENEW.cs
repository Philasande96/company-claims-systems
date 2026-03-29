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
    public partial class CREATENEW : Telerik.WinControls.UI.RadForm
    {
        public CREATENEW()
        {
            InitializeComponent();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            ADMIN_DASHBOARD we = new ADMIN_DASHBOARD();
            we.ShowDialog();
            this.Hide();
        }

        private void gunaTileButton5_Click(object sender, EventArgs e)
        {
            INVOICE_STATEMENT we = new INVOICE_STATEMENT();
            we.ShowDialog();
            this.Hide();
        }
    }
}
