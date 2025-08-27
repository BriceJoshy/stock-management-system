using Microsoft.Data.SqlClient;
using Stock_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Stock_Management_System.Utils
{
    internal class SQLOperations
    {

        string connectionString = @"Data Source=E3690B5A375E503\SQLEXPRESS;
                                     Initial Catalog=StockManagement;
                                     Integrated Security=True;
                                     Trust Server Certificate=True";
        public List<Stock> getAllStocks()
        {
            List<Stock> stocks = new List<Stock>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    Console.WriteLine("Fetching data from server...");

                    SqlCommand command = connection.CreateCommand();
                    command.CommandText = "Select * from Stocks";


                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            //Console.WriteLine(reader[0] + " " + reader[1]);
                            if (reader[4].Equals("Equity"))
                            {
                            EquityStock stock = new Stock() {StockId = reader[0], Name = reader[1], };
                            }
                        }

                        //Console.WriteLine("All Data Shown");
                    }
                    else
                    {
                        Console.WriteLine("No data available for Query");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
        }
        public void CreateTable()
        {
            

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    Console.WriteLine("Connected to SQL Server");

                    string query = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects 
                                   WHERE name='Stocks' AND xtype='U')
                    CREATE TABLE Stocks(
                        StockId INT PRIMARY KEY,
                        StockName VARCHAR(50),
                        Quantity INT,
                        Price DECIMAL(18,2),
                        StockType VARCHAR(20),
                        Exchange VARCHAR(20),
                        Interest FLOAT
                    );";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                        Console.WriteLine("Table check complete. 'Stocks' table created if it did not already exist.");
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
        public void SQLAddition(Stock stock)
        {
           
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        string query;

                        if (stock.Type == "Equity")
                        {



                            query = @"INSERT INTO Stocks
                                 (StockId, StockName, Quantity, Price, StockType, Exchange)
                                 VALUES (@StockId, @StockName, @Quantity, @Price, @StockType, @Exchange);";

                        }
                        else
                        {
                            BondStock cStock = (BondStock)stock;
                            query = @"INSERT INTO Stocks
                                 (StockId, StockName, Quantity, Price, StockType,Interest)
                                 VALUES (@StockId, @StockName, @Quantity, @Price, @StockType,@Interest);";

                        }


                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Use parameters for safety
                            command.Parameters.AddWithValue("@StockId", stock.StockId);
                            command.Parameters.AddWithValue("@StockName", stock.Name);
                            command.Parameters.AddWithValue("@Quantity", stock.Quantity);
                            command.Parameters.AddWithValue("@Price", stock.Price);
                            command.Parameters.AddWithValue("@StockType", stock.Type);
                        if (stock.Type == "Equity")
                        {
                            EquityStock cStock = (EquityStock)stock;
                            command.Parameters.AddWithValue("@Exchange", cStock.Exchange );
                            //command.Parameters.AddWithValue("@Interest", )
                        }
                        else
                        {
                            BondStock cStock = (BondStock)stock;
                            command.Parameters.AddWithValue("@Interest", cStock.InterestRate);
                        }

                            int rows = command.ExecuteNonQuery();
                            Console.WriteLine(rows > 0 ? "Stock inserted successfully!" : "Insert failed.");
                        }
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine("SQL Error: " + ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                }
        }
    }
}
