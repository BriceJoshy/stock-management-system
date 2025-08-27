using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

using Stock_Management_System.Models;
using Stock_Management_System.Service;

namespace StockManagementTest.Tests
{
    public class AddFunctionalityTests : IDisposable
    {
        public AddFunctionalityTests()
        {
            StockService.stocks = new List<Stock>();
            StockService.trades = new List<string>();

            // Clear or reset files if your code uses them directly
            if (File.Exists("Stocks.txt"))
                File.WriteAllText("Stocks.txt", string.Empty);
            if (File.Exists("Trades.txt"))
                File.WriteAllText("Trades.txt", string.Empty);
        }

        public void Dispose()
        {
            // Reset console
            Console.SetIn(new StreamReader(Console.OpenStandardInput()));
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
        }

        [Fact]
        public void AddStock_WithValidEquity_AddsStock()
        {
            StockService.stocks = new List<Stock>();
            // Arrange: Prepare fake console input
            var input = new StringReader("e\n1\nTCS\n10\n1000\nNSE\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            var stock = StockService.AddStock();

            // Assert
            Assert.NotNull(stock);
            Assert.IsType<EquityStock>(stock);
            Assert.Contains("Stock added to File successfully!", output.ToString());
        }


        [Fact]
        public void AddStock_WithNegativeId_ShowsError()
        {
            var input = new StringReader("e\n-1\nTCS\n10\n1000\nNSE\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            var stock = StockService.AddStock();

            Assert.Null(stock);
            Assert.Contains("Stock Id cannot be negative.", output.ToString());
        }

        [Fact]
        public void AddStock_WithNullName_ShowsError()
        {
            // Arrange: Inputs until Name -> leave name blank
            var input = new StringReader("e\n10\n\n5\n100\nNSE\n");
            // type = e, id = 10, name = (empty), quantity = 5, price = 100, exchange = NSE
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            var stock = StockService.AddStock();

            // Assert
            Assert.Null(stock);
            Assert.Contains("Name cannot be empty.", output.ToString());
        }


        [Fact]
        public void AddStock_WithValidBond_AddsStock()
        {
            StockService.stocks = new List<Stock>();
            var input = new StringReader("b\n2\nGovBond\n20\n500\n5.5\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            var stock = StockService.AddStock();

            Assert.NotNull(stock);
            Assert.IsType<BondStock>(stock);
            Assert.Contains("Stock added to File successfully!", output.ToString());
        }

        [Fact]
        public void AddStock_WithInvalidType_ShowsError()
        {
            var input = new StringReader("x\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            var stock = StockService.AddStock();

            Assert.Null(stock); // because exception is caught
            Assert.Contains("Type must be e for Equity or b for Bond.", output.ToString());
        }
        [Fact]
        public void AddStock_WithExistingId_ShowsError()
        {
            // Arrange: First, add a stock with ID = 1
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "Infosys", 5, 500, "Equity", "BSE")
            };

            // Now simulate input with the same ID = 1
            var input = new StringReader("e\n1\nTCS\n10\n1000\nNSE\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            var stock = StockService.AddStock();

            // Assert: No new stock should be added, and error message should be printed
            Assert.Null(stock);
            Assert.Contains("Stock with ID 1 already exists.", output.ToString());
            Assert.Single(StockService.stocks); // still only 1 stock
        }

    }
}
