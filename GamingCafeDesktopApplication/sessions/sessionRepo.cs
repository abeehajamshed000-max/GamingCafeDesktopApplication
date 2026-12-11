using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_project2.sessions
{
    internal class sessionRepo
    {
        private readonly string connectionString = @"Server=.\SQLEXPRESS;Database=GamingCafeDB;Trusted_Connection=True;";

        public sessionRepo()
        {
        }

        public void SaveInFile(sessionModel session)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string query = "INSERT INTO Sessions (CustomerName, SessionDate, TotalAmount, ItemsText) VALUES (@name, @date, @total, @items)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", session.GetCustomerName());
            cmd.Parameters.AddWithValue("@date", session.GetDate());
            cmd.Parameters.AddWithValue("@total", session.GetTotalAmount());
            cmd.Parameters.AddWithValue("@items", session.GetItemsText());
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void SavealldataintoFile(List<sessionModel> sessions)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand deleteCmd = new SqlCommand("DELETE FROM Sessions", con);
            deleteCmd.ExecuteNonQuery();
            con.Close();

            foreach (var session in sessions)
            {
                SaveInFile(session);
            }
        }

        public List<sessionModel> Getsessionfromfile()
        {
            List<sessionModel> sessionlists = new List<sessionModel>();
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT CustomerName, SessionDate, TotalAmount, ItemsText FROM Sessions ORDER BY Id", con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string customerName = reader["CustomerName"].ToString();
                string date = reader["SessionDate"].ToString();
                double totalAmount = double.Parse(reader["TotalAmount"].ToString());
                string itemsText = reader["ItemsText"].ToString();

                sessionModel sessionmodel = new sessionModel(customerName, date, totalAmount, itemsText);
                sessionlists.Add(sessionmodel);
            }
            reader.Close();
            con.Close();
            return sessionlists;
        }
    }
}
