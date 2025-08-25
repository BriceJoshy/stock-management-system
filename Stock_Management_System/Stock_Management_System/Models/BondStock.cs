using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Models
{
    internal class BondStock : Stock
    {
        public double InterestRate { get; set; }
        public BondStock(int stockId, string name, int quantity, decimal price,string type, double interestRate) : base(stockId, name, quantity, price,type)
        {
            InterestRate = interestRate;
        }
       public BondStock() : base() { }

        public override string DisplayDetails()
        {
            //base.DisplayDetails();
            //Console.WriteLine($", Interest: {InterestRate}");
            return base.DisplayDetails()+ $",Interest: {InterestRate}";
        }
    }
}
