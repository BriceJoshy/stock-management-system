using Stock_Management_System;

namespace TestStockManagementProject

{
    public class UnitTest1 : IDisposable
    {

        private readonly StringWriter consoleOutput;

        public UnitTest1()
        {
            consoleOutput = new StringWriter();
            Console.SetOut(consoleOutput);

            // Reset stocks before each test
          FileHandler.StockManagementSystem.stocks = new List<Stock>();
        }

        public void Dispose()
        {
            consoleOutput.Dispose();
        }

        [Fact]
        public void AddStock_ShouldAddEquityStock_WhenValidInput()
        {
            // Arrange
            string input = "Equity\n101\nApple\n50\n150\nNASDAQ\n";
            Console.SetIn(new StringReader(input));

            // Act
            FileHandler.StockManagementSystem.AddStock();

            // Assert
            var stocks = FileHandler.StockManagementSystem.stocks;
            Assert.Single(stocks);
            Assert.IsType<EquityStock>(stocks[0]);
            Assert.Equal("Apple", stocks[0].Name);
            Assert.Contains("Stock added successfully!", consoleOutput.ToString());
        }

        [Fact]
        public void AddStock_ShouldAddBondStock_WhenValidInput()
        {
            string input = "Bond\n102\nGovBond\n100\n1000\n5.5\n";
            Console.SetIn(new StringReader(input));

            FileHandler.StockManagementSystem.AddStock();

            var stocks = FileHandler.StockManagementSystem.stocks;
            Assert.Single(stocks);
            Assert.IsType<BondStock>(stocks[0]);
            Assert.Equal("GovBond", stocks[0].Name);
        }

        [Fact]
        public void AddStock_ShouldShowError_WhenNegativeStockId()
        {
            string input = "Equity\n-10\nTest\n10\n200\nNSE\n";
            Console.SetIn(new StringReader(input));

            FileHandler.StockManagementSystem.AddStock();

            string output = consoleOutput.ToString();
            Assert.Contains("Stock Id cannot be negative.", output);
        }

        [Fact]
        public void AddStock_ShouldShowError_WhenInvalidType()
        {
            string input = "Crypto\n200\nBitcoin\n5\n50000\n";
            Console.SetIn(new StringReader(input));

            FileHandler.StockManagementSystem.AddStock();

            string output = consoleOutput.ToString();
            Assert.Contains("Invalid stock type", output);
        }
    }

}