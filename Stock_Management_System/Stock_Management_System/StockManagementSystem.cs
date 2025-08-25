namespace Stock_Management_System
{
    class FileHandler
    {
<<<<<<< HEAD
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

=======
       
>>>>>>> 8b54fa693df46ffb97ea2269a8021c1dd146b9df
        internal class StockManagementSystem
        {

            public static List<Stock> stocks = new List<Stock>();
            public static List<string> trades = new List<string>();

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

            public static void SaveTradeToFile(List<string> trades)
            {
                using (StreamWriter sw = new StreamWriter(@"..\..\..\Trades.txt"))
                {
                    foreach (string trade in trades)
                    {
                        sw.WriteLine(trade);
                    }
                }
            }


            public static void LoadStocksFromFile()
            {
                string filePath = @"..\..\..\Stocks.txt";
                if (!File.Exists(filePath)) return;

                string[] lines = File.ReadAllLines(filePath);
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
            public static void LoadTradesFromFile()
            {
                string filePath = @"..\..\..\Trades.txt";
                if (!File.Exists(filePath)) return;

                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    trades.Add(line.Trim());
                }
            }
              

            static void Main(string[] args)
            {
                FileStream fs = new FileStream(@"..\..\..\Stocks.txt", FileMode.OpenOrCreate);
                fs.Close();
                FileStream fs1 = new FileStream(@"..\..\..\Trades.txt", FileMode.OpenOrCreate);
                fs1.Close();
                LoadStocksFromFile();
                LoadTradesFromFile();
                bool noError = true;
                while (noError)
                {
                    Console.WriteLine("Stock Management System\n" +
                        "1.Add Stock\n" +
                        "2.View Stocks\n" +
                        "3.Buy Stock\n" +
                        "4.Sell Stock\n" +
                        "5.Update Stock\n" +
                        "6.Delete Stock\n" +
                        "7.Trade history\n" +
                        "8.Exit"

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
                    

                    if (input == 1)
                    {
                        AddStock(); 
                    }
                    else if (input == 2) 
                    {
                        DisplayStockDetails(); 
                    }
                    else if (input == 3)
                    {
                        BuyStock();
                    }
                    else if (input == 4)
                    {
                        SellStock();
                    }
                    else if (input == 5)
                    {
                        UpdateStock();
                    }
                    else if (input == 6)
                    {
                        //DeleteStock();
                    }
                    else if (input == 7)
                    {
                        DisplayTradeDetails();
                    }
                    else if(input == 8) 
                    {
                        noError = false;
                        Console.WriteLine("Application closed successfully");
                    }
                }
            }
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
<<<<<<< HEAD
            }


            static void Main(string[] args)
=======
                SaveStockToFile(stocks);
            }

            public static void DisplayStockDetails()
>>>>>>> 8b54fa693df46ffb97ea2269a8021c1dd146b9df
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

            public static void BuyStock()
            {
                try
                {
                    Console.Write("Enter Stock ID to buy: ");
                    if (!int.TryParse(Console.ReadLine(), out int stockId))
                    {
                        Console.WriteLine("Invalid stock ID format.");
                        return;
                    }

                    Stock stockToBuy = stocks.FirstOrDefault(s => s.StockId == stockId);
                    if (stockToBuy == null)
                    {
<<<<<<< HEAD
                        FileHandler.ReadStockFromFile();
=======
                        throw new InvalidStockID("Stock with the given ID does not exist.");
                    }

                    Console.Write("Enter quantity to buy: ");
                    if (!int.TryParse(Console.ReadLine(), out int quantityToBuy))
                    {
                        Console.WriteLine("Invalid quantity format.");
                        return;
                    }

                    if (quantityToBuy <= 0)
                    {
                        throw new NegativePriceOrQuantity("Quantity must be greater than zero.");
                    }

                    // Update quantity
                    stockToBuy.Quantity += quantityToBuy;

                    // Save to Stocks.txt
                    SaveStockToFile(stocks);

                    // Log the trade
                    trades.Add($"[BUY] StockId: {stockToBuy.StockId}, Name: {stockToBuy.Name}, Quantity Bought: {quantityToBuy}, Date: {DateTime.Now}");
                    SaveTradeToFile(trades);
                    Console.WriteLine("Stock purchase successful and logged.");
                }
                catch (InvalidStockID ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (NegativePriceOrQuantity ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unexpected Error: " + ex.Message);
                }
            }


            public static void SellStock()
            {
                try
                {
                    Console.Write("Enter Stock ID to sell: ");
                    if (!int.TryParse(Console.ReadLine(), out int stockId))
                    {
                        Console.WriteLine("Invalid stock ID format.");
                        return;
                    }

                    Stock stockToSell = stocks.FirstOrDefault(s => s.StockId == stockId);
                    if (stockToSell == null)
                    {
                        throw new InvalidStockID("Stock with the given ID does not exist.");
                    }

                    Console.Write("Enter quantity to sell: ");
                    if (!int.TryParse(Console.ReadLine(), out int quantityToSell))
                    {
                        Console.WriteLine("Invalid quantity format.");
                        return;
                    }

                    if (quantityToSell <= 0)
                    {
                        throw new NegativePriceOrQuantity("Quantity must be greater than zero.");
                    }

                    if (quantityToSell > stockToSell.Quantity)
                    {
                        throw new SellingMoreThanAvailableQuantity("Cannot sell more than available quantity.");
                    }

                    // Reduce quantity
                    stockToSell.Quantity -= quantityToSell;

                    // Save updated stock list
                    SaveStockToFile(stocks);

                    // Log the trade
                    trades.Add($"[SELL] StockId: {stockToSell.StockId}, Name: {stockToSell.Name}, Quantity Sold: {quantityToSell}, Date: {DateTime.Now}");
                    SaveTradeToFile(trades);
                    Console.WriteLine("Stock sold successfully and trade logged.");
                }
                catch (InvalidStockID ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (NegativePriceOrQuantity ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (SellingMoreThanAvailableQuantity ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unexpected Error: " + ex.Message);
                }
            }

            public static void UpdateStock()
            {
                try
                {
                    Console.WriteLine("Enter ID of stock that has to be updates.");
                    if (!int.TryParse(Console.ReadLine(), out int stockID))
                    {
                        Console.WriteLine("Invalid ID format.");
                        return;
                    }

                    Stock stockToUpdate = stocks.FirstOrDefault(s => s.StockId == stockID);
                    if (stockToUpdate == null)
                    {
                        throw new InvalidStockID("Stock with the given ID does not exist.");
                    }

                    Console.WriteLine("Updating stock: " + stockToUpdate.DisplayDetails());
                    Console.WriteLine("Leave blank to keep current value.");

                    Console.Write("Enter new Name (" + stockToUpdate.Name + "): ");
                    string newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        stockToUpdate.Name = newName;
                    }

                    Console.Write("Enter new Quantity (" + stockToUpdate.Quantity + "): ");
                    string qtyInput = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(qtyInput))
                    {
                        if (!int.TryParse(qtyInput, out int newQty) || newQty < 0)
                            throw new NegativePriceOrQuantity("Quantity must be a positive number.");
                        stockToUpdate.Quantity = newQty;
                    }

                    Console.Write("Enter new Price (" + stockToUpdate.Price + "): ");
                    string priceInput = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(priceInput))
                    {
                        if (!decimal.TryParse(priceInput, out decimal newPrice) || newPrice < 0)
                            throw new NegativePriceOrQuantity("Price must be a positive number.");
                        stockToUpdate.Price = newPrice;
                    }

                    //Updates on type(Equity or Bond)
                    if (stockToUpdate is EquityStock equityStock)
                    {
                        Console.Write("Enter new Exchange (" + equityStock.Exchange + "): ");
                        string newExchange = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newExchange))
                        {
                            equityStock.Exchange = newExchange;
                        }
>>>>>>> 8b54fa693df46ffb97ea2269a8021c1dd146b9df
                    }
                    else if (stockToUpdate is BondStock bondStock)
                    {
                        Console.Write("Enter new Interest (" + bondStock.InterestRate + "): ");
                        string newInterestInput = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newInterestInput))
                        {
                            if (!double.TryParse(newInterestInput, out double newInterest) || newInterest < 0)
                                throw new NegativePriceOrQuantity("Interest must be a positive number.");
                            bondStock.InterestRate = newInterest;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Unexpected Error: " + ex.Message);
                }
            }
        }
    }
}
