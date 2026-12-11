using System;
using System.Collections.Generic;
using System.Windows.Forms;
using oops_project2.customer;

namespace GamingCafeDesktopApplication
{
    public partial class CustomerForm : Form
    {
        // this is the service class from my console project
        private customerServices service = new customerServices();

        // name of the customer that is selected in the table
        private string oldName = "";

        public CustomerForm()
        {
            InitializeComponent();

            // Back button
            Button btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Location = new System.Drawing.Point(20, 230);
            btnBack.Size = new System.Drawing.Size(235, 30);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // fill the table with all customers from the database
        private void LoadData()
        {
            try
            {
                dgvCustomers.Rows.Clear();
                List<customerModel> list = service.GetAllData();

                foreach (customerModel c in list)
                {
                    customerModel obj = c;

                    // customers who spent 5000 or more become VIP (polymorphism)
                    if (c.GetTotalSpent() >= 5000)
                    {
                        obj = new VipCustomer(c.GetName(), c.GetAge(), c.GetPhone(), c.GetTotalSpent());
                    }

                    
                    dgvCustomers.Rows.Add(obj.GetName(), obj.GetAge(), obj.GetPhone(), obj.GetTotalSpent(), obj.GetEntityType());
                }
                ClearBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ClearBoxes()
        {
            txtName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            oldName = "";
        }

        // Add button
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtAge.Text == "" || txtPhone.Text == "")
            {
                MessageBox.Show("Please fill all the boxes");
                return;
            }

            int age;
            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Age must be a number");
                return;
            }

            try
            {
                if (service.SearchByName(txtName.Text) != null)
                {
                    MessageBox.Show("This customer already exists");
                    return;
                }

                customerModel c = new customerModel(txtName.Text, age, txtPhone.Text, 0);
                service.SaveCustomer(c);
                MessageBox.Show("Customer added");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Update button
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (oldName == "")
            {
                MessageBox.Show("First click a customer in the table");
                return;
            }

            int age;
            if (txtName.Text == "" || txtPhone.Text == "" || !int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Please enter correct name, age and phone");
                return;
            }

            try
            {
                // if the name was changed, check that the new name is not already used
                if (txtName.Text != oldName && service.SearchByName(txtName.Text) != null)
                {
                    MessageBox.Show("Another customer already has this name");
                    return;
                }

                customerModel c = new customerModel(txtName.Text, age, txtPhone.Text, 0);
                service.UpdateCustomer(oldName, c);
                MessageBox.Show("Customer updated");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Delete button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (oldName == "")
            {
                MessageBox.Show("First click a customer in the table");
                return;
            }

            DialogResult result = MessageBox.Show("Delete " + oldName + " ?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    service.DeleteCustomer(oldName);
                    MessageBox.Show("Customer deleted");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        // Clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearBoxes();
        }

        // when a row is clicked, show it in the text boxes
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                oldName = Convert.ToString(row.Cells[0].Value);
                txtName.Text = oldName;
                txtAge.Text = Convert.ToString(row.Cells[1].Value);
                txtPhone.Text = Convert.ToString(row.Cells[2].Value);
            }
        }
    }
}
