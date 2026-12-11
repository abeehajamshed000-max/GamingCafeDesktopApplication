using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_project2.customer
{
    internal class customerServices
    {
        private customerRepo _repo = new customerRepo();

        public customerServices()
        {

        }

        public List<customerModel> GetAllData()
        {
            return _repo.Getcustomerfromfile();
        }

        public void SaveCustomer(customerModel customer)
        {
            _repo.SaveInFile(customer);
        }

        public customerModel SearchByName(string Name)
        {
            foreach (customerModel customer in _repo.Getcustomerfromfile())
            {
                if (customer.GetName() == Name)
                {
                    return customer;
                }
            }
            return null;
        }

        public bool DeleteCustomer(string Name)
        {
            List<customerModel> customers = _repo.Getcustomerfromfile();
            foreach (customerModel customer in customers)
            {
                if (customer.GetName() == Name)
                {
                    customers.Remove(customer);
                    _repo.SaveallDataintoFile(customers);
                    return true;
                }
            }
            return false;
        }

        public bool UpdateCustomer(string targetName, customerModel updatedCustomer)
        {
            List<customerModel> customers = _repo.Getcustomerfromfile();
            foreach (customerModel c in customers)
            {
                if (c.GetName() == targetName)
                {
                    c.SetName(updatedCustomer.GetName());
                    c.SetAge(updatedCustomer.GetAge());
                    c.SetPhone(updatedCustomer.GetPhone());
                    _repo.SaveallDataintoFile(customers);
                    return true;
                }
            }
            return false;
        }

        public bool AddSpent(string Name, double amount)
        {
            List<customerModel> customers = _repo.Getcustomerfromfile();
            foreach (customerModel customer in customers)
            {
                if (customer.GetName() == Name)
                {
                    double total = customer.GetTotalSpent() + amount;
                    if (total < 0)
                    {
                        total = 0;
                    }
                    customer.SetTotalSpent(total);
                    _repo.SaveallDataintoFile(customers);
                    return true;
                }
            }
            return false;
        }

       
        public List<customerModel> GetTopSpenders()
        {
            List<customerModel> customers = _repo.Getcustomerfromfile();
            for (int i = 0; i < customers.Count; i++)
            {
                for (int j = i + 1; j < customers.Count; j++)
                {
                    if (customers[i].GetTotalSpent() < customers[j].GetTotalSpent())
                    {
                        customerModel temp = customers[i];
                        customers[i] = customers[j];
                        customers[j] = temp;
                    }
                }
            }
            return customers;
        }
    }
}
