# Museum Inventory CRUD Web Application

This is a C# ASP.NET Core MVC web application for managing inventory items from the Museum POS system.

## Features

- **Create** new inventory items
- **Read/View** inventory items (list and details)
- **Update** existing inventory items
- **Delete** inventory items

## Database Schema

The application connects to the existing MuseumPOS.mdf database and manages the `InventoryItems` table with the following fields:

- **Id** (int) - Item ID
- **InvUPC** (string, 30 chars) - Universal Product Code (Primary Key)
- **InvName** (string, 20 chars) - Item name
- **InvType** (string, 10 chars) - Item type
- **Vendor** (string, 10 chars) - Vendor name
- **Department** (string, 10 chars) - Department
- **InvPrice** (decimal) - Selling price
- **InvCost** (decimal) - Cost price
- **OnHandQuantity** (int) - Quantity in stock
- **InvNotes** (string, 50 chars) - Additional notes

## Technology Stack

- ASP.NET Core 10.0 MVC
- Entity Framework Core 9.0
- SQL Server (LocalDB)
- Bootstrap 5 for UI

## Getting Started

### Prerequisites

- .NET 10.0 SDK
- Visual Studio 2022 or VS Code
- SQL Server LocalDB

### Running the Application

1. Navigate to the project directory:

   ```
   cd C:\Users\armis\Desktop\MuseumInventoryCRUD
   ```

2. Build the project:

   ```
   dotnet build
   ```

3. Run the application:

   ```
   dotnet run
   ```

4. Open your browser and navigate to the URL shown in the console (typically `https://localhost:5001` or `http://localhost:5000`)

5. Click on "Inventory" in the navigation menu to access the inventory management system

## Project Structure

```
MuseumInventoryCRUD/
├── Controllers/
│   └── InventoryItemsController.cs   # Handles CRUD operations
├── Data/
│   └── ApplicationDbContext.cs       # Entity Framework DbContext
├── Models/
│   └── InventoryItem.cs             # Data model for inventory items
├── Views/
│   ├── InventoryItems/
│   │   ├── Index.cshtml             # List all items
│   │   ├── Create.cshtml            # Create new item form
│   │   ├── Edit.cshtml              # Edit item form
│   │   ├── Details.cshtml           # View item details
│   │   └── Delete.cshtml            # Delete confirmation
│   └── Shared/
│       └── _Layout.cshtml           # Main layout with navigation
├── appsettings.json                 # Configuration including connection string
└── Program.cs                       # Application entry point
```

## Connection String

The application connects to the existing Museum POS database:

```
Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\armis\\source\\repos\\Museum-POS\\MuseumPOS\\MuseumPOS.mdf;Integrated Security=True;Connect Timeout=30
```

## Notes

- The InvUPC field serves as the primary key in the database
- The application uses existing database without creating migrations
- All fields except Id and InvUPC are optional (nullable)
- Prices are displayed in currency format
