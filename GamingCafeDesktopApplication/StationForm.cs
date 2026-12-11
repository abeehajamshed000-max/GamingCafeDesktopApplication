using System;
using System.Collections.Generic;
using System.Windows.Forms;
using oops_project2.station;

namespace GamingCafeDesktopApplication
{
    public partial class StationForm : Form
    {
        private stationService service = new stationService();

       
        private string oldName = "";

        public StationForm()
        {
            InitializeComponent();

            // Back button
            Button btnBack = new Button();
            btnBack.Text = "Back";
   
            btnBack.Location = new System.Drawing.Point(20, 340);
            btnBack.Size = new System.Drawing.Size(235, 30);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);
        }

        private void StationForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

       
        private void LoadData()
        {
            try
            {
                dgvStations.Rows.Clear();
                List<stationModel> list = service.GetAllData();

                foreach (stationModel s in list)
                {
                    string status = "Busy";
                    if (s.GetIsAvailable() == true)
                    {
                        status = "Available";
                    }
                    dgvStations.Rows.Add(s.GetName(), s.GetStationType(), s.GetGameName(), s.GetRateperHour(), status);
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
            cmbType.SelectedIndex = 0;
            txtGame.Clear();
            txtRate.Clear();
            chkAvailable.Checked = true;
            oldName = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtGame.Text == "" || txtRate.Text == "")
            {
                MessageBox.Show("Please fill all the boxes");
                return;
            }

            double rate;
            if (!double.TryParse(txtRate.Text, out rate) || rate <= 0)
            {
                MessageBox.Show("Rate must be a number greater than 0");
                return;
            }

            try
            {
                if (service.SearchByName(txtName.Text) != null)
                {
                    MessageBox.Show("This station already exists");
                    return;
                }

                stationModel s = new stationModel(txtName.Text, cmbType.Text, txtGame.Text, rate, chkAvailable.Checked);
                service.SaveStation(s);
                MessageBox.Show("Station added");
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
                MessageBox.Show("First click a station in the table");
                return;
            }

            double rate;
            if (txtName.Text == "" || txtGame.Text == "" || !double.TryParse(txtRate.Text, out rate) || rate <= 0)
            {
                MessageBox.Show("Please enter correct name, game and rate");
                return;
            }

            try
            {
               
                if (txtName.Text != oldName && service.SearchByName(txtName.Text) != null)
                {
                    MessageBox.Show("Another station already has this name");
                    return;
                }

                stationModel s = new stationModel(txtName.Text, cmbType.Text, txtGame.Text, rate, chkAvailable.Checked);
                service.UpdateStation(oldName, s);
                MessageBox.Show("Station updated");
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
                MessageBox.Show("First click a station in the table");
                return;
            }

            DialogResult result = MessageBox.Show("Delete " + oldName + " ?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    service.DeleteStation(oldName);
                    MessageBox.Show("Station deleted");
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

        // when a row is clicked, show it in the boxes
        private void dgvStations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStations.Rows[e.RowIndex];
                oldName = Convert.ToString(row.Cells[0].Value);
                txtName.Text = oldName;

                string type = Convert.ToString(row.Cells[1].Value);
                if (!cmbType.Items.Contains(type))
                {
                    cmbType.Items.Add(type);
                }
                cmbType.SelectedItem = type;

                txtGame.Text = Convert.ToString(row.Cells[2].Value);
                txtRate.Text = Convert.ToString(row.Cells[3].Value);
                chkAvailable.Checked = Convert.ToString(row.Cells[4].Value) == "Available";
            }
        }
    }
}
