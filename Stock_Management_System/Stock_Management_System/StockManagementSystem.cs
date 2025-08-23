namespace Stock_Management_System
{
    class FileHandler
    {
        public static void SaveStockToFile(List<Stock> stocks)
        {
            using (StreamWriter sw = new StreamWriter(@"..\..\..\Stocks.txt"))
            {
                foreach (Stock st in stocks)
                {
                    sw.WriteLine(st.DisplayDetails());
                }
            }
        }
        internal class StockManagementSystem
        {
            public static List<Stock> stocks = new List<Stock>();
            static void AddStock()
            {
                Console.Write("Enter type of stock (Equity/Bond): ");
                string type = Console.ReadLine();
                Console.Write("Enter Stock Id : ");
                int stockId = int.Parse(Console.ReadLine());
                Console.Write("Enter Stock Name :");
                string name = Console.ReadLine();
                Console.Write("Enter quantity : ");
                int qty = int.Parse(Console.ReadLine());
                Console.Write("Enter Price : ");
                decimal price = decimal.Parse(Console.ReadLine());
                if (type == "Equity")
                {
                    Console.Write("Enter Exchange value : ");
                    string exchange = Console.ReadLine();
                    Stock stock = new EquityStock(stockId, name, qty, price, type, exchange);
                    stocks.Add(stock);
                }
                else
                {
                    Console.Write("Enter Interest Rate : ");
                    double interest = double.Parse(Console.ReadLine());
                    Stock stock = new BondStock(stockId, name, qty, price, type, interest);
                    stocks.Add(stock);
                }
                FileHandler.SaveStockToFile(stocks);
            }

            static void Main(string[] args)
            {
                FileStream fs = new FileStream(@"..\..\..\Stocks.txt", FileMode.OpenOrCreate);
                fs.Close();

                int option = 0;
                while (option < 6)
                {
                    Console.WriteLine("Stock Management System \n 1.Add Stock\n2.View Stock");
                    Console.Write("Enter option : ");
                    option = int.Parse(Console.ReadLine());
                    if (option == 1)
                    {
                        AddStock();
                    }
                    else if (option == 2)
                    {
                        foreach (Stock stk in stocks)
                        {
                            stk.DisplayDetails();
                        }
                    }
                }
            }
        }
    }
}
