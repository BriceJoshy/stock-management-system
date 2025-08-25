using Stock_Management_System.utils;
using Stock_Management_System.services;
namespace Stock_Management_System
{
    internal class StockManagementSystem
    {
        static void Main(string[] args)
        {
            FileHandling.SaveStockToFile();
            FileStream fs = new FileStream(@"..\..\..\Stocks.txt", FileMode.OpenOrCreate);
            fs.Close();
            FileStream fs1 = new FileStream(@"..\..\..\Trades.txt", FileMode.OpenOrCreate);
            fs1.Close();
            FileHandling.LoadStocksFromFile();
            FileHandling.LoadTradesFromFile();
            bool noError = true;
            while (noError)
            {
                Console.WriteLine("Stock Management System\n" +
                    "1.Buy Stock\n" +
                    "2.View Stocks\n" +
                    "3.Sell Stock\n" +
                    "4.Update Stock\n" +
                    "5.Delete Stock\n" +
                    "6.Trade history\n" +
                    "7.Exit"

                    );
                Console.Write("Enter option : ");
                int input = 2;
                try
                {
                    input = Convert.ToInt32(Console.ReadLine());
                }
                catch (Exception ex)
                {
                    Console.WriteLine("InValid input");
                }

                switch (input)
                {
                    case 1: 
                    {
                        StockService.BuyStock();
                        break; 
                    }
                    case 2: 
                    {
                            FileHandling.DisplayStockDetails();
                        break; 
                    }
                    case 3: 
                    { 
                        StockService.SellStock(); 
                        break; 
                    }
                    case 4: 
                    { 
                        StockService.UpdateStock(); 
                        break; 
                    }
                    case 5: 
                    {
                        //StockService.DeleteStock();
                        break; 
                    }
                    case 6: 
                    {
                            FileHandling.DisplayTradeDetails(); 
                        break; 
                    }
                    case 7: 
                    {
                        noError = false;
                        Console.WriteLine("Application closed successfully");
                        break;
                    }
                    default:
                    {
                        Console.WriteLine("Choose from above options");
                        break;
                    }
                }
            }
        }            
    }
}
