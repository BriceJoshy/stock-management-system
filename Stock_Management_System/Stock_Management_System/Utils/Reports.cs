using Stock_Management_System.Models;
using Stock_Management_System.Service;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Stock_Management_System.Utils
{
    internal class Reports
    {
        public static SQLOperations sqlOperations = new SQLOperations();

        private List<Stock> stocks = sqlOperations.GetAllStocksFromDB();

        public void TotalInventoryValue()
        {
            decimal totalInventoryValue = stocks.Sum(stock => stock.Quantity * stock.Price);
            Console.WriteLine("\nTotal Inventory Value");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Total Value: ₹{totalInventoryValue:N2}");
        }

        public void MostExpensiveStock()
        {
            Stock stock = stocks.OrderByDescending(s => s.Price).FirstOrDefault();
            Console.WriteLine("\nMost Expensive Stock");
            Console.WriteLine("----------------------------------------");
            if (stock != null)
                Console.WriteLine(stock.DisplayDetailsInFormat());
            else
                Console.WriteLine("No stock data available.");
        }

        public void LowestQuantityStock()
        {
            Stock stock = stocks.OrderBy(s => s.Quantity).FirstOrDefault();
            Console.WriteLine("\nLowest Quantity Stock");
            Console.WriteLine("----------------------------------------");
            if (stock != null)
                Console.WriteLine(stock.DisplayDetailsInFormat());
            else
                Console.WriteLine("No stock data available.");
        }

        public void AverageStockPrice()
        {
            Console.WriteLine("\nAverage Stock Price");
            Console.WriteLine("----------------------------------------");
            if (stocks.Count > 0)
            {
                decimal avgPrice = stocks.Average(stock => stock.Price);
                Console.WriteLine($"Average Price: ₹{avgPrice:N2}");
            }
            else
            {
                Console.WriteLine("No stock data available.");
            }
        }

        public void StockListReport()
        {
            Console.WriteLine("\nStock List");
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine($"{"ID",+5} {"Name",+17} {"Type",-1} {"Qty",-5} {"Price",-10} {"Exchange",-10} {"Interest",-8}");
            Console.WriteLine("--------------------------------------------------------------------------------");

            foreach (var item in stocks)
            {
                // Assuming DisplayDetailsInFormat() returns a formatted string
                // You can alternatively directly format fields here
                Console.WriteLine(item.DisplayDetailsInFormat());
            }
        }

        public void GenerateReport()
        {
            Console.WriteLine("\n===================== INVENTORY REPORT =====================");
            TotalInventoryValue();
            MostExpensiveStock();
            LowestQuantityStock();
            AverageStockPrice();
            StockListReport();
            Console.WriteLine("===============================================================\n");
        }
    }
}
