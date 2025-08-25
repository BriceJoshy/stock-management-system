using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.models
{
    internal class EquityStock : Stock
    {
        public string Exchange { get; set; }

        public EquityStock(int stockId, string name, int quantity, decimal price, string type,string exchange) : base(stockId, name, quantity, price,type)
        {
            Exchange = exchange;
        }

        public override string DisplayDetails()
        {
           //base.DisplayDetails();
           //Console.WriteLine($", Exchange: {Exchange}");
            return base.DisplayDetails()+$",Exchange: {Exchange}";
        }
        public EquityStock() : base() { }


    }
}
