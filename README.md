# PharmaCube - Medical Store Management System

A comprehensive web-based pharmacy management system built with ASP.NET Core MVC.

## Features

### ✅ Inventory Management
- Add, edit, and delete medicines
- Track batch numbers and expiry dates
- Low stock alerts (< 10 units)
- Near expiry warnings (within 30 days)
- Search and pagination

### ✅ Point of Sale (POS)
- Interactive cart system
- Real-time medicine search with autocomplete
- Stock validation
- Automatic inventory decrement
- Receipt generation and printing

### ✅ Supplier Management
- Full CRUD operations for suppliers
- Contact information tracking
- View medicines by supplier

### ✅ Sales Reporting (Admin Only)
- Filter sales by date range
- Revenue analytics
- Transaction history
- Export-ready reports

### ✅ User Management & Security
- Role-based access control (Admin, Staff)
- Secure authentication with ASP.NET Identity
- Password hashing
- Session management

## Technology Stack

- **Framework**: ASP.NET Core 6.0 MVC
- **Language**: C#
- **Database**: SQL Server Express
- **ORM**: Entity Framework Core
- **UI**: Bootstrap 5, jQuery
- **Authentication**: ASP.NET Core Identity

## Setup Instructions

### Prerequisites
- .NET 6.0 SDK
- SQL Server Express or SQL Server
- Visual Studio 2022 (recommended) or VS Code

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd PharmaCube-main/PharmaCube.Web
   ```

2. **Update Connection String**
   
   Edit `appsettings.json` and update the connection string if needed:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\SQLEXPRESS;Database=PharmaCubeDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```

3. **Apply Database Migrations**
   
   Open Package Manager Console or terminal and run:
   ```bash
   dotnet ef database update
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

5. **Access the Application**
   
   Navigate to: `https://localhost:5001` or `http://localhost:5000`

## Default Admin Credentials

The system automatically seeds an admin account on first run:

- **Email**: `admin@pharmacube.com`
- **Password**: `Admin@123`

## User Roles

### Admin
- Full access to all features
- Manage inventory (add, edit, delete medicines)
- Manage suppliers
- View sales reports
- Process sales

### Staff
- View inventory
- Process sales (POS)
- View low stock and expiry alerts
- Cannot modify inventory or view reports

## Project Structure

```
PharmaCube.Web/
├── Controllers/
│   ├── AccountController.cs      # Authentication
│   ├── HomeController.cs         # Dashboard
│   ├── MedicinesController.cs    # Inventory
│   ├── SalesController.cs        # POS & Reports
│   └── SuppliersController.cs    # Supplier management
├── Data/
│   ├── ApplicationDbContext.cs   # EF Core context
│   └── DbSeeder.cs              # Role & user seeding
├── Models/
│   ├── Domain/                   # Entity models
│   │   ├── Medicine.cs
│   │   ├── Sale.cs
│   │   ├── SaleItem.cs
│   │   └── Supplier.cs
│   ├── ViewModels/              # View models
│   │   ├── AccountViewModels.cs
│   │   └── POSViewModels.cs
│   └── ApplicationUser.cs
├── Views/
│   ├── Account/                  # Login/Register
│   ├── Home/                     # Dashboard
│   ├── Medicines/               # Inventory views
│   ├── Sales/                   # POS & Reports
│   ├── Suppliers/              # Supplier views
│   └── Shared/                 # Layout & partials
└── wwwroot/                    # Static files
```

## Database Schema

### Tables
- **AspNetUsers** - User accounts
- **AspNetRoles** - User roles (Admin, Staff)
- **Medicines** - Medicine inventory
- **Suppliers** - Supplier information
- **Sales** - Sales transactions
- **SaleItems** - Individual items in each sale

## Key Features Implementation

### POS System
- **Medicine Search**: Type-ahead autocomplete search
- **Cart Management**: Add/remove items with real-time total calculation
- **Transaction**: Atomic database operation (sale creation + stock decrement)
- **Receipt**: Printable receipt with transaction details

### Inventory Alerts
- **Low Stock**: Configurable threshold (default: < 10 units)
- **Near Expiry**: Configurable days (default: 30 days)
- **Dashboard**: Visual alerts on home page

### Security
- **Authentication**: Required for all operations except login/register
- **Authorization**: Role-based access to Admin features
- **Data Protection**: Anti-forgery tokens, password hashing

## Development

### Adding New Features

1. Create model in `Models/Domain/`
2. Add DbSet to `ApplicationDbContext`
3. Create migration: `dotnet ef migrations add YourMigrationName`
4. Apply migration: `dotnet ef database update`
5. Create controller and views

### Running Migrations

```bash
# Add migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Remove last migration (if not applied)
dotnet ef migrations remove
```

## License

This project is developed for educational purposes as part of .NET coursework.

## Support

For issues or questions, please contact your instructor or refer to the project documentation.

---

**PharmaCube** - Simplifying Pharmacy Management
