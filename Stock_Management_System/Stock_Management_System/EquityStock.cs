using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System
{
    internal class EquityStock : Stock
    {
        public string Exchange { get; set; }

        public EquityStock(int stockId, string name, int quantity, decimal price, string exchange) : base(stockId, name, quantity, price)
        {
            Exchange = exchange;
        }

        public override void DisplayDetails()
        {
           base.DisplayDetails();
           Console.WriteLine($", Exchange: {Exchange}");
        }
    }
}
