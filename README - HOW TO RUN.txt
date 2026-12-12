=====================================================================
 TREE YIELD DATABASE & CALCULATOR SYSTEM
 Fruit-bearing and non-fruit-bearing trees, with an interactive
 database viewer and yield calculator  (Final Project - Title 6, Option A)
 VB.NET  |  Visual Studio 2015  |  .NET Framework 4.5  |  MS Access (.mdb)
=====================================================================

1. REQUIREMENTS
---------------
 - Windows 7 / 8 / 10 / 11
 - Visual Studio 2015 (Community is fine) with "Visual Basic" installed
 - Nothing else. The MS Access engine (Jet 4.0) is already part of
   Windows. MS Access itself is NOT needed to run the program
   (only if you want to open TreeDB.mdb and look at the tables).


2. HOW TO OPEN AND RUN
----------------------
 1. Unzip the folder (do not run it from inside the .zip).
 2. Double-click  TreeYieldSystem.sln  (opens Visual Studio 2015).
 3. Make sure the toolbar shows  Debug  and  x86 .
 4. Press F5 (or click Start).
 5. The FIRST run automatically creates the database
        TreeYieldSystem\bin\Debug\TreeDB.mdb
    with all the sample data from the project brief
    (9 species, 14 inventory records, 32 harvest logs from 2023-2026).
 6. Sign in:
        admin / admin123   (Admin - full access, can delete)
        staff / staff123   (Staff - can add and edit, cannot delete)

 To start over with fresh sample data: close the program, delete
 bin\Debug\TreeDB.mdb, then run again.


3. MODULES (left menu - shortcut keys Ctrl+1 to Ctrl+7)
--------------------------------------------------------
 Ctrl+1  Dashboard        - totals, revenue charts, recent harvests
 Ctrl+2  Tree Species     - add / update / delete species (Trees table)
 Ctrl+3  Tree Inventory   - planted trees / batches per location block
 Ctrl+4  Yield and Sales  - harvest logs; revenue is computed automatically
 Ctrl+5  Database Viewer  - interactive viewer: All / Fruit-Bearing /
                            Non-Fruit-Bearing filter, search, record
                            details, Export to CSV, Print
 Ctrl+6  Yield Calculator - the "Tree Yield & Revenue Calculator"
                            (species, tree count slider, Low/Typical/High
                            scenario, price, multi-year projection chart)
 Ctrl+7  Reports          - 5 summary reports with chart, CSV, print preview


4. DATABASE DESIGN (TreeDB.mdb)
-------------------------------
  Trees (1) -----< (many) Tree_Inventory (1) -----< (many) Yield_And_Sales

  Trees            tree_id (PK), common_name, scientific_name, category,
                   lifespan_years, max_height_meters, harvest_season,
                   primary_use, yield_unit, min_yield, typical_yield,
                   max_yield, unit_price
  Tree_Inventory   record_id (PK), tree_id (FK), location_block,
                   date_planted, tree_count, status, remarks
  Yield_And_Sales  log_id (PK), record_id (FK), harvest_year,
                   yield_quantity, unit_price, total_revenue, date_logged
  Users            user_id (PK), username, password_hash (SHA-256),
                   full_name, role

 - The 3 primary tables and all fields required by the brief are included.
 - Extra fields (min/typical/max yield, unit price, tree_count) feed the
   calculator. Users table supports the login.
 - Full SQL script: TreeYieldSystem\Database\TreeDB_schema.sql


5. FORMULAS
-----------
 total_revenue          = yield_quantity x unit_price
 Annual Yield           = yield per tree (Low / Typical / High) x Tree Count
 Estimated Gross Sales  = Annual Yield x Unit Price
 Projected Sales        = Estimated Gross Sales x Number of Years

 Sample output check: Carabao Mango, 25 trees, Typical 300 kg/tree, PHP 80/kg
      300 x 25 = 7,500 kg      7,500 x 80 = PHP 600,000   (matches the brief)


6. PROJECT FILES
----------------
 Program.vb                 Start-up: create database -> Login -> Main window
 Forms\frmLogin             Sign-in screen
 Forms\frmMain              Sidebar menu + header; hosts the modules
 Forms\frmDashboard         Summary cards, charts, recent logs
 Forms\frmTrees             Trees CRUD
 Forms\frmInventory         Tree_Inventory CRUD
 Forms\frmYield             Yield_And_Sales CRUD
 Forms\frmViewer            Interactive database viewer
 Forms\frmCalculator        Yield & revenue calculator
 Forms\frmReports           Reports, CSV export, printing
 Data\Repositories.vb       ALL SQL queries (data-access layer)
 Modules\Db.vb              Connection + parameterized query helpers
 Modules\DatabaseSetup.vb   Creates TreeDB.mdb, tables, relationships, sample data
 Modules\YieldCalculator.vb Calculation formulas
 Modules\Models.vb          SpeciesInfo / InventoryRecord / YieldLog classes
 Modules\PasswordHasher.vb  SHA-256 password hashing + signed-in Session
 Modules\Theme.vb           Colors, fonts, formatting, message boxes
 Modules\GridHelper.vb      Grid columns, search filter, CSV export
 Modules\GridPrinter.vb     Print / print preview of any grid

 Every form can be opened in the Visual Studio designer.


7. TECHNICAL POINTS FOR THE DEFENSE
-----------------------------------
 - Layered design: Forms (UI) -> Repositories (SQL) -> Db helper (OleDb).
 - Every query is parameterized (?), so it is safe from SQL injection.
 - Passwords are stored as SHA-256 hashes, never as plain text.
 - Role-based access: only Admin can delete.
 - Cascade deletes run inside a transaction (all-or-nothing).
 - Validation with ErrorProvider icons: required fields, duplicate
   species, min <= typical <= max yield, price > 0, no harvest year
   before the planting year, one harvest log per record per year.
 - Foreign keys enforce the relationships between the 3 tables.
 - total_revenue is always calculated, never typed by the user.
 - A global error handler shows a friendly message instead of crashing.


8. TROUBLESHOOTING
------------------
 "The 'Microsoft.Jet.OLEDB.4.0' provider is not registered"
     -> The platform must be x86 (Jet is 32-bit only).
        Project > Properties > Compile > Advanced Compile Options >
        Target CPU = x86, and the
        toolbar must show x86 (not Any CPU).

 "Could not create the database" on the first run
     -> Run from a normal folder (e.g. Documents), not from inside
        the .zip and not from a read-only folder.

 "Target framework 4.5 is not installed"
     -> Accept Visual Studio's offer to retarget, or choose
        Project > Properties > Application > Target framework.

 Opening TreeDB.mdb in MS Access while the program is running is fine
 for viewing. Close Access before deleting the file.
