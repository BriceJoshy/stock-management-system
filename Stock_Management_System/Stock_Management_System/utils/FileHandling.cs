using Stock_Management_System.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.utils
{
    internal class FileHandling
    {
        public static List<Stock> stocks = new List<Stock>();
        public static List<string> trades = new List<string>();

        public static string StocksFile = @"..\..\..\Stocks.txt";
        public static string TradesFile = @"..\..\..\Trades.txt";

        public static void SaveStockToFile()
        {
            using (StreamWriter sw = new StreamWriter(StocksFile))
            {
                foreach (Stock st in stocks)
                {
                    sw.WriteLine(st.DisplayDetails());
                }
            }
        }
        public static void SaveTradeToFile()
        {
            using (StreamWriter sw = new StreamWriter(TradesFile))
            {
                foreach (string trade in trades)
                {
                    sw.WriteLine(trade);
                }
            }
        }
        public static void LoadStocksFromFile()
        {
            
            if (!File.Exists(StocksFile)) return;

            string[] lines = File.ReadAllLines(StocksFile);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    // Example line:
                    // StockId: 1, Name: tcs,Type:Bond Quantity: 1, Price: 23, Interest: 4
                    string[] parts = line.Split(',');

                    int stockId = 0;
                    string name = "";
                    string type = "";
                    int quantity = 0;
                    decimal price = 0;
                    string exchange = "";
                    double interest = 0;

                    foreach (string part in parts)
                    {
                        //Console.WriteLine(part);
                        string trimmed = part.Trim();
                        if (trimmed.StartsWith("StockId:"))
                            stockId = int.Parse(trimmed.Replace("StockId:", "").Trim());
                        else if (trimmed.StartsWith("Name:"))
                            name = trimmed.Replace("Name:", "").Trim();
                        else if (trimmed.StartsWith("Type:"))
                            type = trimmed.Replace("Type:", "").Trim();
                        else if (trimmed.StartsWith("Quantity:"))
                            quantity = int.Parse(trimmed.Replace("Quantity:", "").Trim());
                        else if (trimmed.StartsWith("Price:"))
                            price = decimal.Parse(trimmed.Replace("Price:", "").Trim());
                        else if (trimmed.StartsWith("Exchange:"))
                            exchange = trimmed.Replace("Exchange:", "").Trim();
                        else if (trimmed.StartsWith("Interest:"))
                            interest = double.Parse(trimmed.Replace("Interest:", "").Trim());
                    }

                    if (type == "Bond")

                    {
                        //Console.WriteLine("Adding Bond");
                        stocks.Add(new BondStock(stockId, name, quantity, price, type, interest));
                    }
                    else if (type == "Equity")
                    {
                        //Console.WriteLine("Adding Equity");
                        stocks.Add(new EquityStock(stockId, name, quantity, price, type, exchange));
                    }
                }
                catch
                {
                    continue;
                }
            }
        }
        public static void DisplayStockDetails()
        {
            foreach (Stock stk in stocks)
            {
                Console.WriteLine(stk.DisplayDetails());
            }
        }
        public static void DisplayTradeDetails()
        {
            foreach (string trade in trades)
            {
                Console.WriteLine(trade);
            }
        }
        public static void LoadTradesFromFile()
        {
            
            if (!File.Exists(TradesFile)) return;

            string[] lines = File.ReadAllLines(TradesFile);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                trades.Add(line.Trim());
            }
        }
    }
}
