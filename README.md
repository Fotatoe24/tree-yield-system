# Tree Yield Database & Calculator System

A Windows desktop app for tracking fruit-bearing and non-fruit-bearing trees: species, planted inventory, and harvests and sales. It includes an interactive database viewer and a yield and revenue calculator.

Built with VB.NET (Visual Studio 2015, .NET Framework 4.5) and a Microsoft Access (`.mdb`) database.

## Features

| Shortcut | Module | What it does |
|---|---|---|
| Ctrl+1 | Dashboard | Totals, revenue charts and recent harvests |
| Ctrl+2 | Tree Species | Add, update and delete species |
| Ctrl+3 | Tree Inventory | Planted trees or batches per location block |
| Ctrl+4 | Yield and Sales | Harvest logs; revenue is calculated automatically |
| Ctrl+5 | Database Viewer | Filter by fruit-bearing or not, search, view details, export to CSV, print |
| Ctrl+6 | Yield Calculator | Estimate yield and revenue by species, tree count, scenario, price and years |
| Ctrl+7 | Reports | 5 summary reports with charts, CSV export and print preview |

The app also has role-based login (Admin can delete, Staff cannot), SHA-256 password hashing, parameterized queries and input validation.

## Requirements

- Windows 7 or later
- Visual Studio 2015 or later, with Visual Basic
- Nothing else: the Jet 4.0 database engine is built into Windows, and Microsoft Access is not needed

## Running it

1. Open `TreeYieldSystem.sln` in Visual Studio.
2. Make sure the toolbar shows **Debug** and **x86**.
3. Press **F5**. The first run creates `bin\Debug\TreeDB.mdb` with sample data: 9 species, 14 inventory records and 32 harvest logs.
4. Sign in with one of the sample accounts:

   | Username | Password | Role |
   |---|---|---|
   | `admin` | `admin123` | Admin (full access) |
   | `staff` | `staff123` | Staff (add and edit, no delete) |

To start over with fresh sample data, close the app, delete `bin\Debug\TreeDB.mdb` and run it again.

## Database design

```
Trees (1) ──< (many) Tree_Inventory (1) ──< (many) Yield_And_Sales
```

| Table | Fields |
|---|---|
| `Trees` | tree_id (PK), common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, yield_unit, min_yield, typical_yield, max_yield, unit_price |
| `Tree_Inventory` | record_id (PK), tree_id (FK), location_block, date_planted, tree_count, status, remarks |
| `Yield_And_Sales` | log_id (PK), record_id (FK), harvest_year, yield_quantity, unit_price, total_revenue, date_logged |
| `Users` | user_id (PK), username, password_hash (SHA-256), full_name, role |

The full SQL script is in `TreeYieldSystem/Database/TreeDB_schema.sql`.

## Formulas

```
total_revenue         = yield_quantity × unit_price
Annual Yield          = yield per tree (Low / Typical / High) × tree count
Estimated Gross Sales = Annual Yield × unit price
Projected Sales       = Estimated Gross Sales × number of years
```

Example: 25 Carabao Mango trees × 300 kg per tree = 7,500 kg, and 7,500 kg × PHP 80 = PHP 600,000.

## Troubleshooting

- **"The 'Microsoft.Jet.OLEDB.4.0' provider is not registered":** Jet is 32-bit only. Set Project → Properties → Compile → Advanced Compile Options → Target CPU to **x86**, and make sure the toolbar shows x86, not Any CPU.
- **"Could not create the database" on the first run:** run the project from a normal folder such as Documents, not from inside a `.zip` or a read-only folder.
- **"Target framework 4.5 is not installed":** accept Visual Studio's offer to retarget, or change it in Project → Properties → Application.

More detail is in `README - HOW TO RUN.txt`.
