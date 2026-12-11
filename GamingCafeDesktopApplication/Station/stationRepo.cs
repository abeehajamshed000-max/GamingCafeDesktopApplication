using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_project2.station
{
    internal class stationRepo
    {
        private readonly string connectionString = @"Server=.\SQLEXPRESS;Database=GamingCafeDB;Trusted_Connection=True;";

        public stationRepo()
        { }

        public void SaveInFile(stationModel station)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            string query = "INSERT INTO Stations (StationName, StationType, GameName, RatePerHour, IsAvailable) VALUES (@name, @type, @game, @rate, @available)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", station.GetName());
            cmd.Parameters.AddWithValue("@type", station.GetStationType());
            cmd.Parameters.AddWithValue("@game", station.GetGameName());
            cmd.Parameters.AddWithValue("@rate", station.GetRateperHour());
            cmd.Parameters.AddWithValue("@available", station.GetIsAvailable());
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void SavealldataintoFile(List<stationModel> stations)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand deleteCmd = new SqlCommand("DELETE FROM Stations", con);
            deleteCmd.ExecuteNonQuery();
            con.Close();

            foreach (var station in stations)
            {
                SaveInFile(station);
            }
        }

        public List<stationModel> Getstationfromfile()
        {
            List<stationModel> stationlists = new List<stationModel>();
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT StationName, StationType, GameName, RatePerHour, IsAvailable FROM Stations ORDER BY Id", con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string stationName = reader["StationName"].ToString();
                string StationType = reader["StationType"].ToString();
                string GameName = reader["GameName"].ToString();
                double RateperHour = double.Parse(reader["RatePerHour"].ToString());
                bool IsAvailable = bool.Parse(reader["IsAvailable"].ToString());

                stationModel stationmodel = new stationModel(stationName, StationType, GameName, RateperHour, IsAvailable);
                stationlists.Add(stationmodel);
            }
            reader.Close();
            con.Close();
            return stationlists;
        }
    }
}
