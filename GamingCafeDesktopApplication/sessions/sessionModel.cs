using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_project2.sessions
{
    internal class sessionModel : BaseEntity
    {
        private string customerName;
        private string date;
        private double totalAmount;
        private string itemsText;


        public sessionModel()
        {

        }


        public sessionModel(string customerName, string date, double totalAmount, string itemsText)
        {
            this.customerName = customerName;
            this.date = date;
            this.totalAmount = totalAmount;
            this.itemsText = itemsText;
        }


        public void SetCustomerName(string customerName)
        {
            this.customerName = customerName;
        }

        public string GetCustomerName()
        {
            return customerName;
        }

        public void SetDate(string date)
        {
            this.date = date;
        }

        public string GetDate()
        {
            return date;
        }

        public void SetTotalAmount(double totalAmount)
        {
            this.totalAmount = totalAmount;
        }

        public double GetTotalAmount()
        {
            return totalAmount;
        }

        public void SetItemsText(string itemsText)
        {
            this.itemsText = itemsText;
        }

        public string GetItemsText()
        {
            return itemsText;
        }


        public override string GetSummary()
        {
            return "Session: " + customerName + " on " + date + ", total " + totalAmount;
        }

        public override string GetEntityType()
        {
            return "Session";
        }

        public override string ToString()
        {
            return $"{customerName},{date},{totalAmount},{itemsText}";
        }

    }
}

