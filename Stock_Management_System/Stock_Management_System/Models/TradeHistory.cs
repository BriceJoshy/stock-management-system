using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Models
{
    public class TradeHistory
    {
        public int StockId { get; set; }
        public string TradeType { get; set; }
        public string StockName { get; set; }
        public int? Quantity { get; set; }
        public DateTime TradeDate { get; set; }

        public TradeHistory(int stockId, 
            string stockName, 
            string tradeType,
            int? quantity,
            DateTime tradeDate 
            )
        {
            StockId = stockId;
            TradeType = tradeType;
            StockName = stockName;
            Quantity = quantity;
            TradeDate = tradeDate;
        }

        //public void Display()
        //{
        //    Console.Write($"{}");
        //}
    }



}
