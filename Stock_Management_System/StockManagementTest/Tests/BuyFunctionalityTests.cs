using Stock_Management_System.Models;
using Stock_Management_System.Service;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace StockManagementTest.Tests
{
    public class BuyFunctionalityTests : IDisposable
    {
        public BuyFunctionalityTests()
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
        public void BuyStock_WithValidIdAndQuantity_UpdatesQuantity()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(101, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("101\n5\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.BuyStock();

            // Assert
            Assert.Equal(15, StockService.stocks[0].Quantity);
            Assert.Contains("Stock purchase successful", output.ToString());
        }

        [Fact]
        public void BuyStock_WithInvalidIdFormat_ShowsError()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("abc\n"); // invalid input
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.BuyStock();

            // Assert
            Assert.Contains("Invalid stock ID format", output.ToString());
        }

        [Fact]
        public void BuyStock_WithInvalidQuantityFormat_ShowsError()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("1\nfive\n"); // valid ID, invalid quantity
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.BuyStock();

            // Assert
            Assert.Contains("Invalid quantity format", output.ToString());
        }

        [Fact]
        public void BuyStock_WithNonExistentId_ThrowsInvalidStockId()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("99\n"); // ID does not exist
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.BuyStock();

            // Assert
            Assert.Contains("Error: Stock with the given ID does not exist", output.ToString());
        }

        [Fact]
        public void BuyStock_WithNegativeQuantity_ThrowsException()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("1\n-5\n"); // valid ID, invalid quantity
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.BuyStock();

            // Assert
            Assert.Contains("Error: Quantity must be greater than zero", output.ToString());
        }

        [Fact]
        public void BuyStock_WithEmptyStockList_CallsAddStock()
        {
            // Arrange
            StockService.stocks = new List<Stock>();

            var input = new StringReader(""); // no need for input
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.BuyStock();

            // Assert
            Assert.Contains("your stocks are empty!", output.ToString());
        }
    }
}
