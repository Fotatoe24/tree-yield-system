Imports System.Data.OleDb

' =====================================================================
'  All SQL for the system lives in this file (data-access layer).
'  Forms never build SQL themselves - they call these repositories.
' =====================================================================

''' <summary>Users table: sign-in.</summary>
Public Module UserRepository

    ''' <summary>Returns the user row when the username/password pair is valid, otherwise Nothing.</summary>
    Public Function Authenticate(username As String, password As String) As DataRow
        Dim dt As DataTable = Db.GetTable(
            "SELECT user_id, username, full_name, role FROM Users WHERE username = ? AND password_hash = ?",
            username.Trim(), PasswordHasher.HashPassword(password))
        If dt.Rows.Count = 0 Then Return Nothing
        Return dt.Rows(0)
    End Function

End Module

''' <summary>Trees table (master species directory).</summary>
Public Module TreeRepository

    Private Const SelectAll As String =
        "SELECT tree_id, common_name, scientific_name, category, lifespan_years, max_height_meters, " &
        "harvest_season, primary_use, yield_unit, min_yield, typical_yield, max_yield, unit_price FROM Trees"

    Public Function GetTable() As DataTable
        Return Db.GetTable(SelectAll & " ORDER BY category, common_name")
    End Function

    Public Function GetAll() As List(Of SpeciesInfo)
        Return GetTable().Rows.Cast(Of DataRow)().Select(Function(r) SpeciesInfo.FromRow(r)).ToList()
    End Function

    Public Function NameExists(name As String, excludeId As Integer) As Boolean
        Return Db.ToInt(Db.Scalar("SELECT COUNT(*) FROM Trees WHERE common_name = ? AND tree_id <> ?",
                                  name.Trim(), excludeId)) > 0
    End Function

    Public Function Insert(s As SpeciesInfo) As Integer
        Return Db.InsertAndGetId(
            "INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, " &
            "primary_use, yield_unit, min_yield, typical_yield, max_yield, unit_price) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)",
            Params(s))
    End Function

    Public Sub Update(s As SpeciesInfo)
        Dim values As New List(Of Object)(Params(s))
        values.Add(s.TreeId)
        Db.Execute(
            "UPDATE Trees SET common_name = ?, scientific_name = ?, category = ?, lifespan_years = ?, max_height_meters = ?, " &
            "harvest_season = ?, primary_use = ?, yield_unit = ?, min_yield = ?, typical_yield = ?, max_yield = ?, unit_price = ? " &
            "WHERE tree_id = ?", values.ToArray())
    End Sub

    Private Function Params(s As SpeciesInfo) As Object()
        Return New Object() {
            s.CommonName.Trim(), Db.NullIfBlank(s.ScientificName), s.Category, s.LifespanYears, s.MaxHeightMeters,
            Db.NullIfBlank(s.HarvestSeason), Db.NullIfBlank(s.PrimaryUse), Db.NullIfBlank(s.YieldUnit),
            s.MinYield, s.TypicalYield, s.MaxYield, s.UnitPrice}
    End Function

    ''' <summary>How many inventory records and harvest logs depend on this species.</summary>
    Public Sub CountDependents(treeId As Integer, ByRef records As Integer, ByRef logs As Integer)
        records = Db.ToInt(Db.Scalar("SELECT COUNT(*) FROM Tree_Inventory WHERE tree_id = ?", treeId))
        logs = Db.ToInt(Db.Scalar(
            "SELECT COUNT(*) FROM Yield_And_Sales AS y INNER JOIN Tree_Inventory AS i ON y.record_id = i.record_id " &
            "WHERE i.tree_id = ?", treeId))
    End Sub

    ''' <summary>Deletes a species and (in the same transaction) everything that references it.</summary>
    Public Sub DeleteCascade(treeId As Integer)
        Db.RunInTransaction(
            Sub(con As OleDbConnection, tx As OleDbTransaction)
                Db.ExecuteIn(con, tx, "DELETE FROM Yield_And_Sales WHERE record_id IN " &
                                      "(SELECT record_id FROM Tree_Inventory WHERE tree_id = ?)", treeId)
                Db.ExecuteIn(con, tx, "DELETE FROM Tree_Inventory WHERE tree_id = ?", treeId)
                Db.ExecuteIn(con, tx, "DELETE FROM Trees WHERE tree_id = ?", treeId)
            End Sub)
    End Sub

End Module

''' <summary>Tree_Inventory table (individual tree / batch records).</summary>
Public Module InventoryRepository

    Public Function GetTable() As DataTable
        Dim dt As DataTable = Db.GetTable(
            "SELECT i.record_id, i.tree_id, t.common_name, t.category, i.location_block, i.date_planted, " &
            "i.tree_count, i.status, i.remarks " &
            "FROM Tree_Inventory AS i INNER JOIN Trees AS t ON i.tree_id = t.tree_id " &
            "ORDER BY i.record_id DESC")
        ' Age is calculated, not stored (it changes every year).
        dt.Columns.Add("age_years", GetType(Integer))
        For Each r As DataRow In dt.Rows
            r("age_years") = AgeInYears(CDate(r("date_planted")))
        Next
        Return dt
    End Function

    Public Function AgeInYears(planted As Date) As Integer
        Dim today As Date = Date.Today
        Dim age As Integer = today.Year - planted.Year
        If planted.Date > today.AddYears(-age) Then age -= 1
        Return Math.Max(age, 0)
    End Function

    ''' <summary>Fruit-bearing inventory records, used by the Yield &amp; Sales form.</summary>
    Public Function GetFruitRecords() As DataTable
        Dim dt As DataTable = Db.GetTable(
            "SELECT i.record_id, i.tree_id, t.common_name, i.location_block, i.tree_count, i.status, i.date_planted, " &
            "t.yield_unit, t.typical_yield, t.unit_price " &
            "FROM Tree_Inventory AS i INNER JOIN Trees AS t ON i.tree_id = t.tree_id " &
            "WHERE t.category = ? ORDER BY t.common_name, i.location_block", Categories.Fruit)
        dt.Columns.Add("display", GetType(String))
        For Each r As DataRow In dt.Rows
            r("display") = String.Format("#{0}  {1}  -  {2}  ({3} trees, {4})",
                                         r("record_id"), r("common_name"), r("location_block"), r("tree_count"), r("status"))
        Next
        Return dt
    End Function

    Public Function GetLocations() As List(Of String)
        Return Db.GetTable("SELECT DISTINCT location_block FROM Tree_Inventory ORDER BY location_block").
            Rows.Cast(Of DataRow)().Select(Function(r) Db.ToStr(r(0))).ToList()
    End Function

    ''' <summary>Trees of a species that are still standing (not Removed).</summary>
    Public Function ActiveTreeCount(treeId As Integer) As Integer
        Return Db.ToInt(Db.Scalar("SELECT SUM(tree_count) FROM Tree_Inventory WHERE tree_id = ? AND status <> ?",
                                  treeId, TreeStatus.Removed))
    End Function

    Public Function Insert(r As InventoryRecord) As Integer
        Return Db.InsertAndGetId(
            "INSERT INTO Tree_Inventory (tree_id, location_block, date_planted, tree_count, status, remarks) VALUES (?, ?, ?, ?, ?, ?)",
            r.TreeId, r.LocationBlock.Trim(), r.DatePlanted, r.TreeCount, r.Status, Db.NullIfBlank(r.Remarks))
    End Function

    Public Sub Update(r As InventoryRecord)
        Db.Execute(
            "UPDATE Tree_Inventory SET tree_id = ?, location_block = ?, date_planted = ?, tree_count = ?, status = ?, remarks = ? " &
            "WHERE record_id = ?",
            r.TreeId, r.LocationBlock.Trim(), r.DatePlanted, r.TreeCount, r.Status, Db.NullIfBlank(r.Remarks), r.RecordId)
    End Sub

    Public Function CountLogs(recordId As Integer) As Integer
        Return Db.ToInt(Db.Scalar("SELECT COUNT(*) FROM Yield_And_Sales WHERE record_id = ?", recordId))
    End Function

    Public Sub DeleteCascade(recordId As Integer)
        Db.RunInTransaction(
            Sub(con As OleDbConnection, tx As OleDbTransaction)
                Db.ExecuteIn(con, tx, "DELETE FROM Yield_And_Sales WHERE record_id = ?", recordId)
                Db.ExecuteIn(con, tx, "DELETE FROM Tree_Inventory WHERE record_id = ?", recordId)
            End Sub)
    End Sub

End Module

''' <summary>Yield_And_Sales table (production tracking).</summary>
Public Module YieldRepository

    Private Const SelectJoined As String =
        "SELECT y.log_id, y.record_id, t.tree_id, t.common_name, t.category, i.location_block, y.harvest_year, " &
        "y.yield_quantity, t.yield_unit, y.unit_price, y.total_revenue, y.date_logged " &
        "FROM (Yield_And_Sales AS y INNER JOIN Tree_Inventory AS i ON y.record_id = i.record_id) " &
        "INNER JOIN Trees AS t ON i.tree_id = t.tree_id "

    Public Function GetTable() As DataTable
        Return Db.GetTable(SelectJoined & "ORDER BY y.harvest_year DESC, y.log_id DESC")
    End Function

    Public Function GetRecent(count As Integer) As DataTable
        Return Db.GetTable(SelectJoined.Replace("SELECT ", "SELECT TOP " & Math.Max(1, count) & " ") &
                           "ORDER BY y.log_id DESC")
    End Function

    Public Function GetYears() As List(Of Integer)
        Return Db.GetTable("SELECT DISTINCT harvest_year FROM Yield_And_Sales ORDER BY harvest_year DESC").
            Rows.Cast(Of DataRow)().Select(Function(r) Db.ToInt(r(0))).ToList()
    End Function

    Public Function Exists(recordId As Integer, year As Integer, excludeLogId As Integer) As Boolean
        Return Db.ToInt(Db.Scalar(
            "SELECT COUNT(*) FROM Yield_And_Sales WHERE record_id = ? AND harvest_year = ? AND log_id <> ?",
            recordId, year, excludeLogId)) > 0
    End Function

    Public Function Insert(l As YieldLog) As Integer
        Return Db.InsertAndGetId(
            "INSERT INTO Yield_And_Sales (record_id, harvest_year, yield_quantity, unit_price, total_revenue, date_logged) " &
            "VALUES (?, ?, ?, ?, ?, ?)",
            l.RecordId, l.HarvestYear, l.YieldQuantity, l.UnitPrice, l.TotalRevenue, Date.Today)
    End Function

    Public Sub Update(l As YieldLog)
        Db.Execute(
            "UPDATE Yield_And_Sales SET record_id = ?, harvest_year = ?, yield_quantity = ?, unit_price = ?, total_revenue = ? " &
            "WHERE log_id = ?",
            l.RecordId, l.HarvestYear, l.YieldQuantity, l.UnitPrice, l.TotalRevenue, l.LogId)
    End Sub

    Public Sub Delete(logId As Integer)
        Db.Execute("DELETE FROM Yield_And_Sales WHERE log_id = ?", logId)
    End Sub

End Module

''' <summary>Read-only summary queries for the Dashboard, Viewer and Reports.</summary>
Public Module ReportRepository

    Public Class DashboardStats
        Public Property SpeciesTotal As Integer
        Public Property FruitSpecies As Integer
        Public Property TreesActive As Integer
        Public Property InventoryRecords As Integer
        Public Property TreesHealthy As Integer
        Public Property TreesNeedAttention As Integer
        Public Property TotalRevenue As Decimal
        Public Property HarvestLogs As Integer
    End Class

    Public Function GetDashboardStats() As DashboardStats
        Return New DashboardStats With {
            .SpeciesTotal = Db.ToInt(Db.Scalar("SELECT COUNT(*) FROM Trees")),
            .FruitSpecies = Db.ToInt(Db.Scalar("SELECT COUNT(*) FROM Trees WHERE category = ?", Categories.Fruit)),
            .TreesActive = Db.ToInt(Db.Scalar("SELECT SUM(tree_count) FROM Tree_Inventory WHERE status <> ?", TreeStatus.Removed)),
            .InventoryRecords = Db.ToInt(Db.Scalar("SELECT COUNT(*) FROM Tree_Inventory")),
            .TreesHealthy = Db.ToInt(Db.Scalar("SELECT SUM(tree_count) FROM Tree_Inventory WHERE status = ?", TreeStatus.Healthy)),
            .TreesNeedAttention = Db.ToInt(Db.Scalar("SELECT SUM(tree_count) FROM Tree_Inventory WHERE status = ?", TreeStatus.NeedsAttention)),
            .TotalRevenue = Db.ToDec(Db.Scalar("SELECT SUM(total_revenue) FROM Yield_And_Sales")),
            .HarvestLogs = Db.ToInt(Db.Scalar("SELECT COUNT(*) FROM Yield_And_Sales"))}
    End Function

    Private Const YieldJoin As String =
        "FROM (Yield_And_Sales AS y INNER JOIN Tree_Inventory AS i ON y.record_id = i.record_id) " &
        "INNER JOIN Trees AS t ON i.tree_id = t.tree_id "

    Public Function RevenueByYear() As DataTable
        Return Db.GetTable(
            "SELECT y.harvest_year AS [Harvest Year], COUNT(y.log_id) AS [Harvest Logs], SUM(y.total_revenue) AS [Total Revenue] " &
            "FROM Yield_And_Sales AS y GROUP BY y.harvest_year ORDER BY y.harvest_year")
    End Function

    ''' <summary>year = 0 means all years.</summary>
    Public Function RevenueBySpecies(year As Integer) As DataTable
        Dim where As String = If(year > 0, "WHERE y.harvest_year = ? ", "")
        Dim sql As String =
            "SELECT t.common_name AS [Species], t.yield_unit AS [Unit], COUNT(y.log_id) AS [Harvest Logs], " &
            "SUM(y.yield_quantity) AS [Total Yield], AVG(y.unit_price) AS [Avg Price], SUM(y.total_revenue) AS [Total Revenue] " &
            YieldJoin & where &
            "GROUP BY t.common_name, t.yield_unit ORDER BY SUM(y.total_revenue) DESC"
        Return If(year > 0, Db.GetTable(sql, year), Db.GetTable(sql))
    End Function

    Public Function RevenueByLocation(year As Integer) As DataTable
        Dim where As String = If(year > 0, "WHERE y.harvest_year = ? ", "")
        Dim sql As String =
            "SELECT i.location_block AS [Location Block], COUNT(y.log_id) AS [Harvest Logs], SUM(y.total_revenue) AS [Total Revenue] " &
            YieldJoin & where &
            "GROUP BY i.location_block ORDER BY SUM(y.total_revenue) DESC"
        Return If(year > 0, Db.GetTable(sql, year), Db.GetTable(sql))
    End Function

    Public Function InventoryByStatus() As DataTable
        Return Db.GetTable(
            "SELECT status AS [Status], COUNT(record_id) AS [Records], SUM(tree_count) AS [Trees] " &
            "FROM Tree_Inventory GROUP BY status ORDER BY SUM(tree_count) DESC")
    End Function

    Public Function TreesBySpecies() As DataTable
        Return Db.GetTable(
            "SELECT t.category AS [Category], t.common_name AS [Species], COUNT(i.record_id) AS [Records], " &
            "SUM(i.tree_count) AS [Trees Planted] " &
            "FROM Trees AS t LEFT JOIN Tree_Inventory AS i ON t.tree_id = i.tree_id " &
            "GROUP BY t.category, t.common_name ORDER BY t.category, t.common_name")
    End Function

    ''' <summary>
    ''' Combined overview: one row per species with inventory and sales totals.
    ''' Built in memory from the three tables (simple to explain and avoids
    ''' Access SQL limitations with nested sub-queries).
    ''' </summary>
    Public Function SpeciesOverview() As DataTable
        Dim trees As DataTable = TreeRepository.GetTable()
        Dim inv As DataTable = InventoryRepository.GetTable()
        Dim logs As DataTable = YieldRepository.GetTable()

        Dim dt As New DataTable("Overview")
        dt.Columns.Add("tree_id", GetType(Integer))
        dt.Columns.Add("common_name", GetType(String))
        dt.Columns.Add("category", GetType(String))
        dt.Columns.Add("harvest_season", GetType(String))
        dt.Columns.Add("records", GetType(Integer))
        dt.Columns.Add("trees_active", GetType(Integer))
        dt.Columns.Add("total_yield", GetType(Double))
        dt.Columns.Add("yield_unit", GetType(String))
        dt.Columns.Add("total_revenue", GetType(Decimal))

        For Each t As DataRow In trees.Rows
            Dim id As Integer = Db.ToInt(t("tree_id"))
            Dim myInv As IEnumerable(Of DataRow) = inv.Rows.Cast(Of DataRow)().Where(Function(r) Db.ToInt(r("tree_id")) = id)
            Dim myLogs As IEnumerable(Of DataRow) = logs.Rows.Cast(Of DataRow)().Where(Function(r) Db.ToInt(r("tree_id")) = id)
            dt.Rows.Add(id, t("common_name"), t("category"), t("harvest_season"),
                        myInv.Count(),
                        myInv.Where(Function(r) Db.ToStr(r("status")) <> TreeStatus.Removed).Sum(Function(r) Db.ToInt(r("tree_count"))),
                        myLogs.Sum(Function(r) Db.ToDbl(r("yield_quantity"))),
                        If(Db.ToStr(t("yield_unit")) = "", "N/A", Db.ToStr(t("yield_unit"))),
                        myLogs.Sum(Function(r) Db.ToDec(r("total_revenue"))))
        Next
        Return dt
    End Function

End Module
