using System;
using System.Collections.Generic;
using System.Windows.Forms;
using oops_project2.customer;
using oops_project2.sessions;
using oops_project2.station;

namespace GamingCafeDesktopApplication
{
    public partial class SessionForm : Form
    {
        // service classes from my console project
        private sessionServices sessionSvc = new sessionServices();
        private customerServices customerSvc = new customerServices();
        private stationService stationSvc = new stationService();

        // these lists keep the same order as the combo boxes
        private List<customerModel> customerList = new List<customerModel>();
        private List<stationModel> stationList = new List<stationModel>();

        public SessionForm()
        {
            InitializeComponent();

            // Back button
            Button btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Location = new System.Drawing.Point(20, 290);
            btnBack.Size = new System.Drawing.Size(245, 30);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        private void SessionForm_Load(object sender, EventArgs e)
        {
            LoadCombos();
            LoadSessions();
        }

        // put customers and stations in the combo boxes
        private void LoadCombos()
        {
            try
            {
                cmbCustomer.Items.Clear();
                cmbStation.Items.Clear();

                customerList = customerSvc.GetAllData();
                foreach (customerModel c in customerList)
                {
                    cmbCustomer.Items.Add(c.GetName());
                }

                stationList = stationSvc.GetAllData();
                foreach (stationModel s in stationList)
                {
                    cmbStation.Items.Add(s.GetName() + " - " + s.GetRateperHour() + " per hour");
                }

                if (cmbCustomer.Items.Count > 0)
                {
                    cmbCustomer.SelectedIndex = 0;
                }
                if (cmbStation.Items.Count > 0)
                {
                    cmbStation.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // fill the table with all old sessions
        private void LoadSessions()
        {
            try
            {
                dgvSessions.Rows.Clear();
                List<sessionModel> list = sessionSvc.GetAllData();

                foreach (sessionModel s in list)
                {
                    dgvSessions.Rows.Add(s.GetCustomerName(), s.GetDate(), s.GetTotalAmount(), s.GetItemsText());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // works out the bill, returns -1 if something is wrong
        private double CalculateTotal()
        {
            if (cmbCustomer.SelectedIndex < 0 || cmbStation.SelectedIndex < 0)
            {
                MessageBox.Show("Please add a customer and a station first");
                return -1;
            }

            double hours;
            if (!double.TryParse(txtHours.Text, out hours) || hours <= 0)
            {
                MessageBox.Show("Enter hours like 1 or 1.5");
                return -1;
            }

            customerModel c = customerList[cmbCustomer.SelectedIndex];
            stationModel s = stationList[cmbStation.SelectedIndex];

            // a VIP customer gets 10% discount (polymorphism)
            if (c.GetTotalSpent() >= 5000)
            {
                c = new VipCustomer(c.GetName(), c.GetAge(), c.GetPhone(), c.GetTotalSpent());
            }

            double price = s.GetRateperHour() * hours;
            double total = Math.Round(c.ApplyDiscount(price), 2);

            lblTotal.Text = "Total: " + total + "  (discount " + (c.GetDiscount() * 100) + "%)";
            return total;
        }

        // Calculate button
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // Save button
        private void btnSave_Click(object sender, EventArgs e)
        {
            double total = CalculateTotal();
            if (total < 0)
            {
                return;
            }

            try
            {
                string customerName = customerList[cmbCustomer.SelectedIndex].GetName();
                string stationName = stationList[cmbStation.SelectedIndex].GetName();
                string date = DateTime.Now.ToString("yyyy-MM-dd");

                string details = stationName + " | " + txtHours.Text + " hr";
                if (txtItems.Text != "")
                {
                    details = details + " | " + txtItems.Text;
                }

                sessionModel session = new sessionModel(customerName, date, total, details);

                // SaveSession also adds the amount to the customer's total spent
                if (sessionSvc.SaveSession(session))
                {
                    MessageBox.Show("Session saved");
                    txtHours.Clear();
                    txtItems.Clear();
                    lblTotal.Text = "Total: 0";
                    LoadCombos();
                    LoadSessions();
                }
                else
                {
                    MessageBox.Show("Customer not found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
