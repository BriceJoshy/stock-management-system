# Capstone Project: "Stocks Management System"

## Domain

**Finance** – managing stocks, inventory, trading operations, and basic reporting.

## Project Overview

A console-based application to manage stocks of a trading company.  
The system should allow:

- Adding new stocks
- Viewing and updating stock details
- Buying and selling stock quantities
- Deleting stocks
- Generating reports on inventory and valuation

---

## Features

### 1. Stock Creation & Storage

- Use classes and inheritance:
  - **Stock (base)**
  - **EquityStock** and **BondStock** (derived)
- Store stocks in a Collection (`List<Stock>` or `Dictionary<int, Stock>`).

### 2. Stock Trading Operations

- **Buy Stock**: Increase quantity.
- **Sell Stock**: Decrease quantity (check availability).
- **Update Stock**: Change quantity/price.
- **Delete Stock**: Remove stock from records.

### 3. Exception Handling

- Throw and catch exceptions for:
  - Invalid stock ID
  - Selling more than available quantity
  - Negative price or quantity

### 4. File Handling

- Save stock details and trade history to a file (`StreamWriter` / `StreamReader` or JSON).
- Optionally, load existing stock data on startup.

### 5. SQL & RDBMS Integration

- Store stocks in a **Stocks** table.
- Store trade history in a **Trades** table.
- Use **ADO.NET** for CRUD operations (insert, update, delete, read).

### 6. Reporting with LINQ

- Most expensive stock
- Lowest quantity stock
- Total value of all stocks (**Quantity × Price**)
- Trade history reports

### 7. Code Quality

- Follow naming conventions, single responsibility principle, and comments.
- Make reusable methods for Buy, Sell, and Report generation.

### 8. Unit Testing

- Write unit tests for:
  - Buying/Selling stocks
  - Adding stock
  - Updating stock quantity and price
  - Report calculations

---

## Suggested Modules for Development Flow

1. **OOP Design** – Create stock class hierarchy.
2. **Collections** – Manage stock records in memory.
3. **Exception Handling** – Wrap risky operations.
4. **File Handling** – Save/load stock and trade data.
5. **SQL Integration** – Store/retrieve stock & trade data.
6. **Reporting with LINQ** – Inventory and valuation reports.
7. **Unit Tests** – Test core stock operations.

https://gitlab.stackroute.in/Brice.Joshy/stock_management_dotnet.git
