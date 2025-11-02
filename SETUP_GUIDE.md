PharmaCube - Quick Start Guide


 Step 1: Database Setup

1. Ensure SQL Server Express is installed and running
2. Open the project in Visual Studio 2022 or use command line
3. Open Package Manager Console (Tools > NuGet Package Manager > Package Manager Console)
4. Run the following command to create the database:

```powershell
Update-Database
```

Or using .NET CLI:
```bash
dotnet ef database update
```

This will:
- Create the `PharmaCubeDb` database
- Create all necessary tables
- Seed Admin and Staff roles
- Create default admin account

Step 2: Run the Application

**Using Visual Studio:**
- Press F5 or click the green "Play" button

**Using Command Line:**
```bash
cd "PharmaCube.Web"
dotnet run
```

Step 3: First Login

1. Open your browser to `https://localhost:5001`
2. Click "Login" in the navigation bar
3. Use these credentials:
   - **Email**: admin@pharmacube.com
   - **Password**: Admin@123

## 📋 Initial Setup Tasks

After logging in as admin, follow these steps to set up your pharmacy:

### 1. Add Suppliers
- Navigate to **Suppliers** in the menu
- Click "Add Supplier"
- Add at least one supplier (e.g., "MediCorp Pharma")

### 2. Add Medicines
- Navigate to **Inventory > All Medicines**
- Click "Add Medicine"
- Fill in the details:
  - Name: e.g., "Paracetamol 500mg"
  - Batch Number: e.g., "BATCH001"
  - Supplier: Select from dropdown
  - Quantity: e.g., 100
  - Expiry Date: Future date
  - Unit Price: e.g., 5.00

### 3. Create a Test Sale
- Navigate to **Point of Sale**
- Search for a medicine by typing its name
- Click on the search result
- Enter quantity and click "Add to Cart"
- Optionally add customer name
- Click "Complete Sale"
- View the receipt

### 4. View Reports (Admin Only)
- Navigate to **Reports**
- Adjust date range to see sales
- View total revenue and transaction details

## 👥 Creating Additional Users

### Register as Staff
1. Logout from admin account
2. Click "Register"
3. Enter email and password
4. User will automatically be assigned "Staff" role
5. Staff can:
   - View inventory
   - Process sales
   - View alerts
   - **Cannot**: Add/edit medicines, view reports, manage suppliers

## 🔍 Testing Features

### Test Low Stock Alert
1. Add a medicine with quantity < 10
2. Go to Dashboard
3. See the "Low Stock Items" card showing the count
4. Click "View Details" to see the list

### Test Near Expiry Alert
1. Add a medicine with expiry date within 30 days
2. Go to Dashboard
3. See the "Near Expiry" card showing the count
4. Click "View Details" to see the list

### Test POS Transaction
1. Add several medicines to inventory
2. Go to Point of Sale
3. Search and add multiple medicines to cart
4. Verify cart total is calculated correctly
5. Complete the sale
6. Check that inventory quantities decreased
7. Print the receipt

### Test Sales Reporting
1. Create multiple test sales
2. Go to Reports (Admin only)
3. Filter by date range
4. Verify total revenue matches sales
5. Click "View Receipt" on any transaction

## 🛠️ Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Default: `Server=.\\SQLEXPRESS;Database=PharmaCubeDb;...`

### Login Issues
- Ensure database migrations were applied
- Reset admin password by re-seeding:
  - Delete the database
  - Run `Update-Database` again

### Permission Issues
- Only Admin can: add/edit inventory, view reports, manage suppliers
- Staff can: view inventory, process sales
- Logout and login with correct role

### Build Errors
- Restore NuGet packages: `dotnet restore`
- Clean and rebuild: `dotnet clean` then `dotnet build`

## 📊 Sample Data

For testing, add these sample medicines:

| Name | Batch | Qty | Price | Expiry |
|------|-------|-----|-------|--------|
| Paracetamol 500mg | BATCH001 | 100 | 5.00 | 2026-12-31 |
| Ibuprofen 400mg | BATCH002 | 50 | 8.50 | 2026-10-15 |
| Amoxicillin 250mg | BATCH003 | 8 | 12.00 | 2025-11-30 |
| Cough Syrup | BATCH004 | 25 | 15.00 | 2025-11-20 |

This will give you:
- Normal stock items (Paracetamol, Ibuprofen)
- Low stock item (Amoxicillin - qty 8 < 10)
- Near expiry items (Amoxicillin, Cough Syrup - within 30 days)

## 🎯 Project Demonstration Checklist

✅ **Authentication**
- [ ] Login as Admin
- [ ] Logout
- [ ] Register new Staff user
- [ ] Test access restrictions

✅ **Inventory Management**
- [ ] View all medicines
- [ ] Add new medicine
- [ ] Edit medicine details
- [ ] View low stock alert
- [ ] View near expiry alert
- [ ] Search medicines

✅ **Supplier Management** (Admin)
- [ ] View suppliers
- [ ] Add supplier
- [ ] Edit supplier
- [ ] View supplier details

✅ **Point of Sale**
- [ ] Search medicine
- [ ] Add to cart
- [ ] Remove from cart
- [ ] Complete sale
- [ ] Print receipt
- [ ] Verify stock decreased

✅ **Reporting** (Admin)
- [ ] View sales report
- [ ] Filter by date range
- [ ] View revenue totals
- [ ] View transaction details

✅ **Dashboard**
- [ ] View key metrics
- [ ] Check alert counts
- [ ] Navigate quick actions

## 📝 Notes

- All passwords must be at least 6 characters with uppercase, lowercase, and digit
- Medicine quantities automatically decrease when sales are completed
- Database transactions ensure data consistency
- All currency displayed in local format

---

**Ready to manage your pharmacy efficiently with PharmaCube!** 🏥💊
