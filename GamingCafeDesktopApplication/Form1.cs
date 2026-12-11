using System;
using System.Windows.Forms;

namespace GamingCafeDesktopApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblWelcome.BackColor = System.Drawing.Color.PeachPuff;
            lblWelcome.ForeColor = System.Drawing.Color.Navy;
            btnSession.BackColor = System.Drawing.Color.SkyBlue;
            btnCustomer.BackColor = System.Drawing.Color.SkyBlue;
            btnStation.BackColor = System.Drawing.Color.SkyBlue;

            btnExit.BackColor = System.Drawing.Color.SkyBlue;
        }

        // open the session form
        private void btnSession_Click(object sender, EventArgs e)
        {
            SessionForm f = new SessionForm();
            f.ShowDialog();
        }

        // open the customer form
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            CustomerForm f = new CustomerForm();
            f.ShowDialog();
        }

        // open the station form
        private void btnStation_Click(object sender, EventArgs e)
        {
            StationForm f = new StationForm();
            f.ShowDialog();
        }

        // close the program
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
