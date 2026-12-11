using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_project2.station
{
    internal class stationModel : BaseEntity
    {
        private string stationName;

        private string StationType;
        private string GameName;
        private double RateperHour;
        private bool IsAvailable;

        public stationModel()
        {


        }

        public stationModel(string stationName, string StationType, string GameName, double RateperHour, bool IsAvailable)
        {
            this.stationName = stationName;
            this.StationType = StationType;
            this.GameName = GameName;
            this.RateperHour = RateperHour;
            this.IsAvailable = IsAvailable;
        }

        public void SetName(string stationName)
        {
            this.stationName = stationName;
        }
        public string GetName()
        {
            return stationName;
        }
        public void SetStationType(string StationType)
        {
            this.StationType = StationType;
        }
        public string GetStationType()
        {
            return StationType;
        }
        public void SetGameName(string GameName)
        {
            this.GameName = GameName;
        }
        public string GetGameName()
        {
            return GameName;
        }
        public void SetRateperHour(double RateperHour)
        {
            this.RateperHour = RateperHour;
        }
        public double GetRateperHour()
        {
            return RateperHour;
        }
        public void SetIsAvailable(bool IsAvailable)
        {
            this.IsAvailable = IsAvailable;
        }
        public bool GetIsAvailable()
        {
            return IsAvailable;
        }
        public override string GetSummary()
        {
            return "Station: " + stationName + " (" + StationType + "), " + GameName + ", " + RateperHour + " per hour";
        }

        public override string Display()
        {
            string status = IsAvailable ? "Available" : "Busy";
            return base.Display() + " | " + status;
        }

        public override string GetEntityType()
        {
            return "Station";
        }

        public override string ToString()
        {

            return $"{stationName},{StationType},{GameName},{RateperHour},{IsAvailable}";
        }
    }
}
