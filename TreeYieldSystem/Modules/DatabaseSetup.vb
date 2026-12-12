Option Strict Off ' Needed only for late-bound ADOX (COM) used to create the .mdb file.

Imports System.Data.OleDb
Imports System.IO

''' <summary>
''' Creates TreeDB.mdb automatically the first time the program runs:
''' builds the tables + relationships and loads the sample data from the
''' project brief (Option A). Delete TreeDB.mdb to start over with fresh data.
''' </summary>
Public Module DatabaseSetup

    Private ReadOnly SchemaSql As String() = {
        "CREATE TABLE Trees (" &
        " tree_id COUNTER CONSTRAINT PK_Trees PRIMARY KEY," &
        " common_name TEXT(100) NOT NULL," &
        " scientific_name TEXT(120)," &
        " category TEXT(30) NOT NULL," &
        " lifespan_years INTEGER NOT NULL," &
        " max_height_meters DOUBLE NOT NULL," &
        " harvest_season TEXT(50)," &
        " primary_use TEXT(50)," &
        " yield_unit TEXT(20)," &
        " min_yield DOUBLE," &
        " typical_yield DOUBLE," &
        " max_yield DOUBLE," &
        " unit_price CURRENCY)",
        "CREATE UNIQUE INDEX UX_Trees_Name ON Trees (common_name)",
        "CREATE TABLE Tree_Inventory (" &
        " record_id COUNTER CONSTRAINT PK_Tree_Inventory PRIMARY KEY," &
        " tree_id INTEGER NOT NULL," &
        " location_block TEXT(60) NOT NULL," &
        " date_planted DATETIME NOT NULL," &
        " tree_count INTEGER NOT NULL," &
        " status TEXT(20) NOT NULL," &
        " remarks TEXT(255)," &
        " CONSTRAINT FK_Inventory_Trees FOREIGN KEY (tree_id) REFERENCES Trees (tree_id))",
        "CREATE TABLE Yield_And_Sales (" &
        " log_id COUNTER CONSTRAINT PK_Yield_And_Sales PRIMARY KEY," &
        " record_id INTEGER NOT NULL," &
        " harvest_year INTEGER NOT NULL," &
        " yield_quantity DOUBLE NOT NULL," &
        " unit_price CURRENCY NOT NULL," &
        " total_revenue CURRENCY NOT NULL," &
        " date_logged DATETIME," &
        " CONSTRAINT FK_Yield_Inventory FOREIGN KEY (record_id) REFERENCES Tree_Inventory (record_id))",
        "CREATE TABLE Users (" &
        " user_id COUNTER CONSTRAINT PK_Users PRIMARY KEY," &
        " username TEXT(50) NOT NULL," &
        " password_hash TEXT(64) NOT NULL," &
        " full_name TEXT(100)," &
        " role TEXT(20) NOT NULL)",
        "CREATE UNIQUE INDEX UX_Users_Username ON Users (username)"}

    Public Sub EnsureDatabase()
        Db.DetectProvider()
        If File.Exists(Db.DatabasePath) Then Return
        Dim stage As String = "creating the TreeDB.mdb file"
        Try
            CreateDatabaseFile()
            stage = "creating the tables"
            CreateSchema()
            stage = "loading the sample data"
            SeedData()
        Catch ex As Exception
            ' Never leave a half-built database behind.
            DeleteQuietly()
            Throw New InvalidOperationException(
                "Failed while " & stage & " (provider: " & Db.ProviderName & ")." & Environment.NewLine & ex.Message, ex)
        End Try
    End Sub

    ''' <summary>
    ''' Creates an empty Access 2000-2003 (.mdb) file. Several built-in Windows
    ''' methods are tried in order, because PCs differ in which ones work:
    '''   1. ADOX (Microsoft ADO Ext.) with the Jet 4.0 engine type
    '''   2. ADOX with a minimal connection string
    '''   3. DAO 3.6 (Jet) DBEngine.CreateDatabase
    '''   4. DAO 12.0 (MS Office / ACE) DBEngine.CreateDatabase
    ''' </summary>
    Private Sub CreateDatabaseFile()
        Dim problems As New List(Of String)
        Dim baseCs As String = "Provider=" & Db.ProviderName & ";Data Source=" & Db.DatabasePath & ";"

        For Each cs As String In {baseCs & "Jet OLEDB:Engine Type=5;", baseCs}
            If TryAdox(cs, problems) Then Return
        Next
        For Each progId As String In {"DAO.DBEngine.36", "DAO.DBEngine.120"}
            If TryDao(progId, problems) Then Return
        Next
        Throw New InvalidOperationException(
            "Windows could not create the .mdb file. Methods tried:" & Environment.NewLine &
            String.Join(Environment.NewLine, problems))
    End Sub

    Private Function TryAdox(connectionString As String, problems As List(Of String)) As Boolean
        Dim catalog As Object = Nothing
        Try
            catalog = CreateObject("ADOX.Catalog")
            catalog.Create(connectionString)
            Dim activeCon As Object = catalog.ActiveConnection
            If activeCon IsNot Nothing Then activeCon.Close()
        Catch ex As Exception
            problems.Add(" - ADOX: " & ex.Message)
            DeleteQuietly()
            Return False
        Finally
            If catalog IsNot Nothing Then Runtime.InteropServices.Marshal.FinalReleaseComObject(catalog)
        End Try
        Return CreatedOk(problems, "ADOX")
    End Function

    Private Function TryDao(progId As String, problems As List(Of String)) As Boolean
        Dim engine As Object = Nothing
        Try
            engine = CreateObject(progId)
            ' dbLangGeneral locale; option 64 = dbVersion40 (Jet 4.0 / Access 2000 format)
            Dim database As Object = engine.CreateDatabase(Db.DatabasePath, ";LANGID=0x0409;CP=1252;COUNTRY=0", 64)
            database.Close()
        Catch ex As Exception
            problems.Add(" - " & progId & ": " & ex.Message)
            DeleteQuietly()
            Return False
        Finally
            If engine IsNot Nothing Then Runtime.InteropServices.Marshal.FinalReleaseComObject(engine)
        End Try
        Return CreatedOk(problems, progId)
    End Function

    ''' <summary>Confirms the new file exists and can be opened through OleDb.</summary>
    Private Function CreatedOk(problems As List(Of String), method As String) As Boolean
        If Not File.Exists(Db.DatabasePath) Then
            problems.Add(" - " & method & ": no file was created")
            Return False
        End If
        Try
            Using con As OleDbConnection = Db.GetConnection()
                con.Open()
            End Using
            Return True
        Catch ex As Exception
            problems.Add(" - " & method & ": file created but could not be opened: " & ex.Message)
            DeleteQuietly()
            Return False
        End Try
    End Function

    Private Sub DeleteQuietly()
        Try
            If File.Exists(Db.DatabasePath) Then File.Delete(Db.DatabasePath)
        Catch
        End Try
    End Sub

    Private Sub CreateSchema()
        Using con As OleDbConnection = Db.GetConnection()
            con.Open()
            For Each sql As String In SchemaSql
                Try
                    Using cmd As New OleDbCommand(sql, con)
                        cmd.ExecuteNonQuery()
                    End Using
                Catch ex As Exception
                    Throw New InvalidOperationException(ex.Message & Environment.NewLine & "SQL: " & sql, ex)
                End Try
            Next
        End Using
    End Sub

    ' ------------------------------------------------------------------
    ' Sample data (from the "Sample Data Overview" table of the brief)
    ' ------------------------------------------------------------------
    Private Sub SeedData()
        ' name, scientific, category, lifespan, height, season, use, unit, min, typical, max, price
        Dim species As Object()() = {
            New Object() {"Carabao Mango", "Mangifera indica 'Carabao'", Categories.Fruit, 100, 30.0, "Summer", "Fruit", "kg", 200.0, 300.0, 500.0, 80D},
            New Object() {"Indian Mango", "Mangifera indica (Indian type)", Categories.Fruit, 65, 15.0, "Summer", "Fruit", "kg", 150.0, 225.0, 300.0, 40D},
            New Object() {"Coconut", "Cocos nucifera", Categories.Fruit, 70, 30.0, "Year-round", "Fruit", "nuts", 50.0, 65.0, 80.0, 15D},
            New Object() {"Santol", "Sandoricum koetjape", Categories.Fruit, 50, 20.0, "Summer", "Fruit", "kg", 100.0, 175.0, 250.0, 50D},
            New Object() {"Banana", "Musa spp. (herb)", Categories.Fruit, 4, 7.0, "Year-round", "Fruit", "kg", 20.0, 25.0, 30.0, 50D},
            New Object() {"Mahogany", "Swietenia macrophylla", Categories.NonFruit, 80, 40.0, "N/A", "Timber", Nothing, 0.0, 0.0, 0.0, 0D},
            New Object() {"Narra", "Pterocarpus indicus", Categories.NonFruit, 100, 33.0, "N/A", "Timber", Nothing, 0.0, 0.0, 0.0, 0D},
            New Object() {"Paper Tree (Gmelina)", "Gmelina arborea", Categories.NonFruit, 30, 25.0, "N/A", "Pulp/Wood", Nothing, 0.0, 0.0, 0.0, 0D},
            New Object() {"Umbrella Tree", "Maesopsis eminii", Categories.NonFruit, 40, 15.0, "N/A", "Ornamental", Nothing, 0.0, 0.0, 0.0, 0D}}

        ' species index, location, planted, count, status, remarks
        Dim inventory As Object()() = {
            New Object() {0, "North Field", #6/15/2012#, 25, TreeStatus.Healthy, Nothing},
            New Object() {0, "Zone A", #7/1/2015#, 18, TreeStatus.Healthy, Nothing},
            New Object() {1, "North Field", #6/20/2014#, 12, TreeStatus.NeedsAttention, "Leaf spot observed on lower branches"},
            New Object() {2, "Coastal Strip", #8/10/2008#, 40, TreeStatus.Healthy, Nothing},
            New Object() {2, "Zone B", #9/5/2016#, 30, TreeStatus.Healthy, Nothing},
            New Object() {3, "South Field", #5/18/2013#, 10, TreeStatus.Healthy, Nothing},
            New Object() {4, "Zone C", #3/12/2023#, 60, TreeStatus.Harvested, "Mother plants harvested; suckers replanted"},
            New Object() {4, "Riverside", #2/1/2024#, 45, TreeStatus.Healthy, Nothing},
            New Object() {5, "Hillside Block", #7/22/2005#, 50, TreeStatus.Healthy, Nothing},
            New Object() {6, "Campus Perimeter", #6/12/2010#, 35, TreeStatus.Healthy, Nothing},
            New Object() {7, "Hillside Block", #7/30/2018#, 80, TreeStatus.NeedsAttention, "Thinning scheduled"},
            New Object() {8, "Campus Perimeter", #8/15/2017#, 20, TreeStatus.Healthy, Nothing},
            New Object() {3, "Zone A", #6/1/2019#, 8, TreeStatus.Removed, "Typhoon damage (2025)"},
            New Object() {0, "South Field", #6/10/2020#, 15, TreeStatus.Healthy, "Young trees, first fruiting 2025"}}

        ' inventory index, first harvest year, last harvest year, yield factor
        Dim harvests As Object()() = {
            New Object() {0, 2023, 2026, 1.0},
            New Object() {1, 2023, 2026, 0.95},
            New Object() {2, 2023, 2026, 0.8},
            New Object() {3, 2023, 2026, 1.0},
            New Object() {4, 2023, 2026, 0.9},
            New Object() {5, 2023, 2026, 1.0},
            New Object() {6, 2024, 2025, 1.0},
            New Object() {7, 2025, 2026, 1.0},
            New Object() {12, 2023, 2024, 0.85},
            New Object() {13, 2025, 2026, 0.5}}

        Dim rng As New Random(2026) ' fixed seed = same sample data every time
        Dim speciesIds As New List(Of Integer)
        Dim recordIds As New List(Of Integer)

        Using con As OleDbConnection = Db.GetConnection()
            con.Open()

            For Each s As Object() In species
                Exec(con, "INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, " &
                          "harvest_season, primary_use, yield_unit, min_yield, typical_yield, max_yield, unit_price) " &
                          "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)", s)
                speciesIds.Add(LastId(con))
            Next

            For Each r As Object() In inventory
                Exec(con, "INSERT INTO Tree_Inventory (tree_id, location_block, date_planted, tree_count, status, remarks) " &
                          "VALUES (?, ?, ?, ?, ?, ?)",
                     speciesIds(CInt(r(0))), r(1), r(2), r(3), r(4), r(5))
                recordIds.Add(LastId(con))
            Next

            For Each h As Object() In harvests
                Dim invIndex As Integer = CInt(h(0))
                Dim sp As Object() = species(CInt(inventory(invIndex)(0)))
                Dim treeCount As Integer = CInt(inventory(invIndex)(3))
                Dim typical As Double = CDbl(sp(9))
                Dim basePrice As Decimal = CDec(sp(11))
                For year As Integer = CInt(h(1)) To CInt(h(2))
                    Dim factor As Double = CDbl(h(3)) * (0.85 + rng.NextDouble() * 0.3)
                    Dim qty As Double = Math.Round(typical * treeCount * factor, 0)
                    Dim price As Decimal = Math.Round(basePrice * CDec(0.92 + rng.NextDouble() * 0.16), 2)
                    Exec(con, "INSERT INTO Yield_And_Sales (record_id, harvest_year, yield_quantity, unit_price, total_revenue, date_logged) " &
                              "VALUES (?, ?, ?, ?, ?, ?)",
                         recordIds(invIndex), year, qty, price, YieldCalculator.Revenue(qty, price), New Date(year, 7, 1))
                Next
            Next

            Exec(con, "INSERT INTO Users (username, password_hash, full_name, role) VALUES (?, ?, ?, ?)",
                 "admin", PasswordHasher.HashPassword("admin123"), "System Administrator", UserRoles.Admin)
            Exec(con, "INSERT INTO Users (username, password_hash, full_name, role) VALUES (?, ?, ?, ?)",
                 "staff", PasswordHasher.HashPassword("staff123"), "Farm Staff", UserRoles.Staff)
        End Using
    End Sub

    Private Sub Exec(con As OleDbConnection, sql As String, ParamArray values() As Object)
        Using cmd As New OleDbCommand(sql, con)
            For i As Integer = 0 To values.Length - 1
                Dim v As Object = values(i)
                Dim p As New OleDbParameter("@p" & i, If(v, DBNull.Value))
                If TypeOf v Is Date Then p.OleDbType = OleDbType.Date
                If TypeOf v Is Decimal Then p.OleDbType = OleDbType.Currency
                If TypeOf v Is Double Then p.OleDbType = OleDbType.Double
                If TypeOf v Is Integer Then p.OleDbType = OleDbType.Integer
                If TypeOf v Is String Then p.OleDbType = OleDbType.VarWChar
                cmd.Parameters.Add(p)
            Next
            Try
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Throw New InvalidOperationException(ex.Message & Environment.NewLine & "SQL: " & sql, ex)
            End Try
        End Using
    End Sub

    Private Function LastId(con As OleDbConnection) As Integer
        Using cmd As New OleDbCommand("SELECT @@IDENTITY", con)
            Return Convert.ToInt32(cmd.ExecuteScalar())
        End Using
    End Function

End Module