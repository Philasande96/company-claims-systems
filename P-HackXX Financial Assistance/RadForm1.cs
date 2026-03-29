using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace P_HackXX_Financial_Assistance
{
    public partial class RadForm1 : Telerik.WinControls.UI.RadForm
    {
        public RadForm1()
        {
            InitializeComponent();
        }

        private void RadForm1_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progree.Minimum = 0;
            progree.Maximum = 100;
            progree.Value += 2;
            if(progree.Value < progree.Maximum)
            {
                timer1.Enabled = true;

            }
            else
            {
                timer1.Enabled = false;
                timer1.Stop();
                Admin_Login we = new Admin_Login();
                we.ShowDialog();
                this.Dispose();
            }
        }
    }
}
