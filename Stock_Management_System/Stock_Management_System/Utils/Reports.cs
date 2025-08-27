using Stock_Management_System.Models;
using Stock_Management_System.Service;
using System;
using System.Collections;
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

        private List<Stock> stocks = sqlOperations.GetAllStocksFromDB();
        public void TotalInventoryValue()
        {
            Console.WriteLine("----------------------------------------");
            decimal totalInventoryValue = stocks.Sum(stock => stock.Quantity * stock.Price);
            Console.WriteLine($"Total Inventory Value: {totalInventoryValue:0.00}");
            //return totalInventoryValue;
        }

        public void MostExpensiveStock()
        {
            Stock stock = stocks.OrderByDescending(stock => stock.Price).FirstOrDefault();
            Console.WriteLine($"Most Expensive Stock: {stock.DisplayDetailsInFormat()}");
            //return stock;
        }


        public void LowestQuantityStock()
        {
            Stock stock = stocks.OrderBy(stock => stock.Quantity).FirstOrDefault();
            Console.WriteLine($"Lowest Quantity Stock: {stock.DisplayDetailsInFormat()}");
            //return stock;
        }

        public void AverageStockPrice()
        {
            decimal avgPrice = stocks.Average(stock => stock.Price);
            Console.WriteLine($"Average Stock Price: {avgPrice:0.00}");
            //return avgPrice;
        }

        public void StockListReport()
        {
            Console.WriteLine("\nStock List:");
            Console.WriteLine("----------------------------------------------------");
            foreach (var item in stocks)
            {
                Console.WriteLine(item.DisplayDetailsInFormat());
            }
        }

        public void GenerateReport()
        {
            Console.WriteLine("\nGenerated Report:");
            TotalInventoryValue();
            MostExpensiveStock();
            LowestQuantityStock();
            AverageStockPrice();
            StockListReport();
        }

        
    }
}
