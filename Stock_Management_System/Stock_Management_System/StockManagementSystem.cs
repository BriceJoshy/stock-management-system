namespace Stock_Management_System
{
    class FileHandler
    {
        public static void SaveStockToFile(List<Stock> stocks)
        {
            using (StreamWriter sw = new StreamWriter(@"..\..\..\Stocks.txt",true))
            {
                foreach (Stock st in stocks)
                {
                    sw.WriteLine(st.DisplayDetails());
                }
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

        internal class StockManagementSystem
        {
            public static List<Stock> stocks = new List<Stock>();
            static void AddStock()
            {
                try
                {
                    Console.Write("Enter type of stock (Equity/Bond): ");
                    string type = Console.ReadLine();

                    Console.Write("Enter Stock Id : ");
                    int stockId = int.Parse(Console.ReadLine());
                    if (stockId < 0) throw new ArgumentException("Stock Id cannot be negative.");

                    Console.Write("Enter Stock Name :");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");

                    Console.Write("Enter quantity : ");
                    int qty = int.Parse(Console.ReadLine());
                    if (qty < 0) throw new ArgumentException("Quantity cannot be less than 0.");

                    Console.Write("Enter Price : ");
                    decimal price = decimal.Parse(Console.ReadLine());
                    if (price <= 0) throw new ArgumentException("Price must be greater than 0.");

                    if (type.Equals("Equity", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.Write("Enter Exchange value : ");
                        string exchange = Console.ReadLine();
                        Stock stock = new EquityStock(stockId, name, qty, price, type, exchange);
                        stocks.Add(stock);
                    }
                    else if (type.Equals("Bond", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.Write("Enter Interest Rate : ");
                        double interest = double.Parse(Console.ReadLine());
                        Stock stock = new BondStock(stockId, name, qty, price, type, interest);
                        stocks.Add(stock);
                    }
                    else
                    {
                        throw new ArgumentException("Invalid stock type. Please enter 'Equity' or 'Bond'.");
                    }

                    FileHandler.SaveStockToFile(stocks);
                    Console.WriteLine("Stock added successfully!\n");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input format. Please enter numbers where required.\n");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}\n");
                }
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
                        FileHandler.ReadStockFromFile();
                    }
                }
            }
        }
    }
}
