using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_project2.station
{
    internal class stationService
    {
        private stationRepo _repo = new stationRepo();
        public stationService()
        {

        }
        public List<stationModel> GetAllData()
        {
            return _repo.Getstationfromfile();
        }
        public void SaveStation(stationModel station)
        {
            _repo.SaveInFile(station);
        }
        public stationModel SearchByName(string Name)
        {
            foreach (stationModel station in _repo.Getstationfromfile())
            {
                if (station.GetName() == Name)
                {
                    return station;
                }
            }
            return null;
        }
        public bool DeleteStation(string Name)
        {
            List<stationModel> stations = _repo.Getstationfromfile();
            foreach (stationModel station in stations)
            {
                if (station.GetName() == Name)
                {
                    stations.Remove(station);
                    _repo.SavealldataintoFile(stations);
                    return true;
                }
            }
            return false;
        }

        public bool UpdateStation(string targetName, stationModel updatedStation)
        {
            List<stationModel> stations = _repo.Getstationfromfile();
            foreach (stationModel s in stations)
            {
                if (s.GetName() == targetName)
                {
                    s.SetName(updatedStation.GetName());
                    s.SetStationType(updatedStation.GetStationType());
                    s.SetGameName(updatedStation.GetGameName());
                    s.SetRateperHour(updatedStation.GetRateperHour());
                    s.SetIsAvailable(updatedStation.GetIsAvailable());
                    _repo.SavealldataintoFile(stations);
                    return true;
                }
            }
            return false;
        }
    }
}
