using oops_project2.customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_project2.sessions
{
    internal class sessionServices
    {
        private sessionRepo _repo = new sessionRepo();
        private customerServices _customerService = new customerServices();

        public sessionServices()
        {
        }

        public List<sessionModel> GetAllData()
        {
            return _repo.Getsessionfromfile();
        }

  
        public bool SaveSession(sessionModel session)
        {
            if (_customerService.SearchByName(session.GetCustomerName()) == null)
            {
                return false;
            }
            _repo.SaveInFile(session);
            _customerService.AddSpent(session.GetCustomerName(), session.GetTotalAmount());
            return true;
        }

        public sessionModel SearchByCustomerName(string customerName)
        {
            foreach (sessionModel session in _repo.Getsessionfromfile())
            {
                if (session.GetCustomerName() == customerName)
                {
                    return session;
                }
            }
            return null;
        }

        public bool DeleteSession(string customerName)
        {
            List<sessionModel> sessions = _repo.Getsessionfromfile();
            foreach (sessionModel session in sessions)
            {
                if (session.GetCustomerName() == customerName)
                {
                    sessions.Remove(session);
                    _repo.SavealldataintoFile(sessions);
                    _customerService.AddSpent(customerName, -session.GetTotalAmount());
                    return true;
                }
            }
            return false;
        }

        public bool UpdateSession(string targetCustomerName, sessionModel updatedSession)
        {
            if (_customerService.SearchByName(updatedSession.GetCustomerName()) == null)
            {
                return false;
            }
            List<sessionModel> sessions = _repo.Getsessionfromfile();
            foreach (sessionModel s in sessions)
            {
                if (s.GetCustomerName() == targetCustomerName)
                {
                    _customerService.AddSpent(s.GetCustomerName(), -s.GetTotalAmount());

                    s.SetCustomerName(updatedSession.GetCustomerName());
                    s.SetDate(updatedSession.GetDate());
                    s.SetTotalAmount(updatedSession.GetTotalAmount());
                    s.SetItemsText(updatedSession.GetItemsText());

                    _repo.SavealldataintoFile(sessions);
                    _customerService.AddSpent(s.GetCustomerName(), s.GetTotalAmount());
                    return true;
                }
            }
            return false;
        }
    }
}
