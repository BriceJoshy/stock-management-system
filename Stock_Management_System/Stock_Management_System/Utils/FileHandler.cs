using Stock_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Utils
{
    internal class FileHandler
    {
        private static string stockFile = @"..\..\..\Stocks.txt";
        private static string tradeFile = @"..\..\..\Trades.txt";

        public static void SaveStockToFile(List<Stock> stocks)
        {
            using (StreamWriter sw = new StreamWriter(stockFile))
            {
                foreach (var st in stocks)
                    sw.WriteLine(st.DisplayDetails());
            }
        }

        public static void SaveTradeToFile(List<string> trades)
        {
            using (StreamWriter sw = new StreamWriter(tradeFile))
            {
                foreach (var trade in trades)
                    sw.WriteLine(trade);
            }
        }

        public static void LoadStocksFromFile(List<Stock> stocks)
        {
            if (!File.Exists(stockFile)) return;

            string[] lines = File.ReadAllLines(stockFile);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    string[] parts = line.Split(',');
                    int stockId = 0;
                    string name = "", type = "", exchange = "";
                    int quantity = 0;
                    decimal price = 0;
                    double interest = 0;

                    foreach (string part in parts)
                    {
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
                        stocks.Add(new BondStock(stockId, name, quantity, price, type, interest));
                    else if (type == "Equity")
                        stocks.Add(new EquityStock(stockId, name, quantity, price, type, exchange));
                }
                catch
                {
                    continue;
                }
            }
        }

        public static void LoadTradesFromFile(List<string> trades)
        {
            if (!File.Exists(tradeFile)) return;

            string[] lines = File.ReadAllLines(tradeFile);
            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    trades.Add(line.Trim());
            }
        }
        public static void ReadStockFromFile()
        {
            string[] lines = File.ReadAllLines(@"..\..\..\Stocks.txt");
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }
    }
}
