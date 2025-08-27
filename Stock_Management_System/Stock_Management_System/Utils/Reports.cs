using Stock_Management_System.Models;
using Stock_Management_System.Service;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Utils
{
    internal class Reports
    {

        public static SQLOperations sqlOperations = new SQLOperations();

        List<Stock> stocks = sqlOperations.getAllStocks();
        public decimal TotalInventoryValue(List<Stock> stocks)
        {
            decimal totalInventoryValue = stocks.Sum(stock => stock.Quantity * stock.Price);
            Console.WriteLine($"Total Inventory Value: {totalInventoryValue}");
            return totalInventoryValue;
        }

        public Stock MostExpensiveStock(List<Stock> stocks)
        {
            Stock stock = stocks.OrderByDescending(stock => stock.Price).FirstOrDefault();
            Console.WriteLine($"Most Expensive Stock: {stock.ToString()}");
            return stock;
        }


        public Stock LowestQuantityStock(List<Stock> stocks)
        {
            Stock stock = stocks.OrderBy(stock => stock.Quantity).FirstOrDefault();
            Console.WriteLine($"Lowest Quantity Stock: {stock.ToString()}");
            return stock;
        }

        public decimal AverageStockPrice(List<Stock> stocks)
        {
            decimal avgPrice = stocks.Average(stock => stock.Price);
            Console.WriteLine($"Average Stock Price: {avgPrice}");
            return avgPrice;
        }

        public void StockListReport(List<Stock> stocks)
        {
            Console.WriteLine("Stock List:\n");
            foreach (var item in stocks)
            {
                Console.WriteLine(item.ToString());
            }
        }

        
    }
}
