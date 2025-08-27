using Stock_Management_System.Models;
using Stock_Management_System.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockManagementTest
{
    public class DeletionTest
    {
        [Fact]
        public void DeleteStock_WithInvalidIdFormat_ShowsError()
        {
            //StockService.stocks=new List<Stock>();
            // Arrange
            var input = new StringReader("abc\n"); // non-numeric input
            Console.SetIn(input);
            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.DeleteStock();

            // Assert
            Assert.Contains("Invalid stock ID format.", output.ToString());
        }

        [Fact]
        public void DeleteStock_WithNonExistingId_ShowsError()
        {
            // Arrange
            StockService.stocks = new List<Stock>(); // empty list
            var input = new StringReader("99\n"); // stockId not found
            Console.SetIn(input);
            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.DeleteStock();

            // Assert
            Assert.Contains("Stock with the given ID does not exist.", output.ToString());
        }

        [Fact]
        public void DeleteStock_WithExistingIdAndConfirmYes_DeletesStock()
        {
            //StockService.stocks = new List<Stock>();
            // Arrange
            var stock = new EquityStock(1, "TCS", 10, 1000, "Equity", "NSE");
            StockService.stocks = new List<Stock> { stock };
            StockService.trades = new List<string>();

            var input = new StringReader("1\ny\n"); // enter stockId = 1, confirm yes
            Console.SetIn(input);
            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.DeleteStock();

            // Assert
            Assert.Empty(StockService.stocks);           // stock should be removed
            Assert.Single(StockService.trades);          // trade should be logged
            Assert.Contains("Stock deleted successfully", output.ToString());
        }

        [Fact]
        public void DeleteStock_WithExistingIdAndConfirmNo_DoesNotDelete()
        {
            // Arrange
            var stock = new EquityStock(1, "Infosys", 15, 800, "Equity", "BSE");
            StockService.stocks = new List<Stock> { stock };
            StockService.trades = new List<string>();

            var input = new StringReader("1\nn\n"); // enter stockId = 1, confirm no
            Console.SetIn(input);
            var output = new StringWriter();
            Console.SetOut(output);

            // Act
            StockService.DeleteStock();

            // Assert
            Assert.Single(StockService.stocks); // stock should remain
            Assert.Empty(StockService.trades);  // no trade log
            Assert.Contains("Delete operation cancelled.", output.ToString());
        }
    }
}
