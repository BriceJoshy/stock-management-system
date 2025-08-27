using Stock_Management_System.Models;
using Stock_Management_System.Service;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace StockManagementTest.Tests
{
    public class SellFunctionalityTests:IDisposable
    {

        public SellFunctionalityTests()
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
        public void SellStock_WithValidIdAndQuantity_UpdatesQuantity()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("1\n5\n"); // Stock ID: 1, Quantity to sell: 5
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.SellStock();

            // Assert
            Assert.Equal(5, StockService.stocks[0].Quantity); // 10 - 5 = 5
            Assert.Contains("Stock sold successfully", output.ToString());
        }

        [Fact]
        public void SellStock_WithInvalidIdFormat_ShowsError()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("abc\n"); // invalid stock ID
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.SellStock();

            // Assert
            Assert.Contains("Invalid stock ID format", output.ToString());
        }

        [Fact]
        public void SellStock_WithInvalidQuantityFormat_ShowsError()
        {
            // Arrange
            StockService.stocks = new List<Stock>
    {
        new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
    };

            var input = new StringReader("1\nten\n"); // valid ID, invalid quantity
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.SellStock();

            // Assert
            Assert.Contains("Invalid quantity format", output.ToString());
        }

        [Fact]
        public void SellStock_WithNonExistentId_ThrowsInvalidStockId()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("99\n"); // Stock ID doesn't exist
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.SellStock();

            // Assert
            Assert.Contains("Error: Stock with the given ID does not exist", output.ToString());
        }

        [Fact]
        public void SellStock_WithNegativeQuantity_ThrowsException()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE")
            };

            var input = new StringReader("1\n-3\n"); // negative quantity
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.SellStock();

            // Assert
            Assert.Contains("Error: Quantity must be greater than zero", output.ToString());
        }

        [Fact]
        public void SellStock_WithQuantityMoreThanAvailable_ThrowsException()
        {
            // Arrange
            StockService.stocks = new List<Stock>
            {
                new EquityStock(1, "TCS", 5, 1000, "Equity", "NSE")
            };

            var input = new StringReader("1\n10\n"); // sell more than available
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.SellStock();

            // Assert
            Assert.Contains("Error: Cannot sell more than available quantity", output.ToString());
        }
    }
}
