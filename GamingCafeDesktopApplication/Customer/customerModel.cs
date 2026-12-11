using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_project2.customer
{
    internal class customerModel : BaseEntity
    {
        private string customerName;
        private int Age;
        private string Phone;
        private double TotalSpent;

        public customerModel()
        {

        }
        public customerModel(string customerName)
        {
            this.customerName = customerName;
        }

        public customerModel(string customerName, int Age, string Phone, double TotalSpent)
        {
            this.customerName = customerName;
            this.Age = Age;
            this.Phone = Phone;
            this.TotalSpent = TotalSpent;
        }

        public void SetName(string customerName)
        {
            this.customerName = customerName;
        }
        public string GetName()
        {
            return customerName;
        }

        public void SetAge(int Age)
        {
            this.Age = Age;
        }
        public int GetAge()
        {
            return Age;
        }

        public void SetPhone(string Phone)
        {
            this.Phone = Phone;
        }
        public string GetPhone()
        {
            return Phone;
        }

        public void SetTotalSpent(double TotalSpent)
        {
            this.TotalSpent = TotalSpent;
        }
        public double GetTotalSpent()
        {
            return TotalSpent;
        }

        public virtual double GetDiscount()
        {
            return 0;
        }

        // Method overloading (compile-time polymorphism)
        public double ApplyDiscount(double amount)
        {
            return amount - (amount * GetDiscount());
        }

        public double ApplyDiscount(double amount, double extraPercent)
        {
            double total = amount - (amount * GetDiscount());
            return total - (total * extraPercent / 100);
        }

        public override string GetSummary()
        {
            return "Customer: " + customerName + ", Age " + Age + ", Spent " + TotalSpent;
        }

        public override string GetEntityType()
        {
            return "Customer";
        }

        public override string ToString()
        {
            return $"{customerName},{Age},{Phone},{TotalSpent}";
        }
    }

    internal class VipCustomer : customerModel
    {
        public VipCustomer(string customerName, int Age, string Phone, double TotalSpent)
            : base(customerName, Age, Phone, TotalSpent)
        {
        }

        public override double GetDiscount()
        {
            return 0.10;
        }

        public override string GetEntityType()
        {
            return "VIP Customer";
        }

        public override string GetSummary()
        {
            return "VIP " + base.GetSummary();
        }

        public override string Display()
        {
            return "*** " + base.Display() + " (Discount " + (GetDiscount() * 100) + "%) ***";
        }
    }
}
