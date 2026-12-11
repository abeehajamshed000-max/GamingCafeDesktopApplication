using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_project2.customer
{
    internal class customerRepo
    {
        private readonly string connectionString = @"Server=.\SQLEXPRESS;Database=GamingCafeDB;Trusted_Connection=True;";

        public customerRepo()
        {
        }

        public void SaveInFile(customerModel customer)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string query = "INSERT INTO Customers (CustomerName, Age, Phone, TotalSpent) VALUES (@name, @age, @phone, @spent)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", customer.GetName());
            cmd.Parameters.AddWithValue("@age", customer.GetAge());
            cmd.Parameters.AddWithValue("@phone", customer.GetPhone());
            cmd.Parameters.AddWithValue("@spent", customer.GetTotalSpent());
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void SaveallDataintoFile(List<customerModel> customers)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand deleteCmd = new SqlCommand("DELETE FROM Customers", con);
            deleteCmd.ExecuteNonQuery();
            con.Close();

            foreach (var customer in customers)
            {
                SaveInFile(customer);
            }
        }

        public List<customerModel> Getcustomerfromfile()
        {
            List<customerModel> customerlists = new List<customerModel>();
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT CustomerName, Age, Phone, TotalSpent FROM Customers ORDER BY Id", con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string customerName = reader["CustomerName"].ToString();
                int Age = int.Parse(reader["Age"].ToString());
                string Phone = reader["Phone"].ToString();
                double TotalSpent = double.Parse(reader["TotalSpent"].ToString());

                customerModel customermodel = new customerModel(customerName, Age, Phone, TotalSpent);
                customerlists.Add(customermodel);
            }
            reader.Close();
            con.Close();
            return customerlists;
        }
    }
}
