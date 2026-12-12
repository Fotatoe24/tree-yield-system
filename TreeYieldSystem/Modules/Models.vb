''' <summary>Fixed lookup values used across the system.</summary>
Public NotInheritable Class Categories
    Public Const Fruit As String = "Fruit-Bearing"
    Public Const NonFruit As String = "Non-Fruit-Bearing"

    Public Shared ReadOnly All As String() = {Fruit, NonFruit}

    Private Sub New()
    End Sub
End Class

Public NotInheritable Class TreeStatus
    Public Const Healthy As String = "Healthy"
    Public Const NeedsAttention As String = "Needs Attention"
    Public Const Harvested As String = "Harvested"
    Public Const Removed As String = "Removed"

    Public Shared ReadOnly All As String() = {Healthy, NeedsAttention, Harvested, Removed}

    Private Sub New()
    End Sub
End Class

Public NotInheritable Class UserRoles
    Public Const Admin As String = "Admin"
    Public Const Staff As String = "Staff"

    Private Sub New()
    End Sub
End Class

''' <summary>One row of the Trees (master species directory) table.</summary>
Public Class SpeciesInfo
    Public Property TreeId As Integer
    Public Property CommonName As String = ""
    Public Property ScientificName As String = ""
    Public Property Category As String = Categories.Fruit
    Public Property LifespanYears As Integer
    Public Property MaxHeightMeters As Double
    Public Property HarvestSeason As String = ""
    Public Property PrimaryUse As String = ""
    Public Property YieldUnit As String = ""
    Public Property MinYield As Double
    Public Property TypicalYield As Double
    Public Property MaxYield As Double
    Public Property UnitPrice As Decimal

    Public ReadOnly Property IsFruitBearing As Boolean
        Get
            Return String.Equals(Category, Categories.Fruit, StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    ''' <summary>Text shown in combo boxes.</summary>
    Public ReadOnly Property DisplayName As String
        Get
            Return CommonName & "  (" & If(IsFruitBearing, "Fruit", "Non-Fruit") & ")"
        End Get
    End Property

    Public Shared Function FromRow(r As DataRow) As SpeciesInfo
        Return New SpeciesInfo With {
            .TreeId = Db.ToInt(r("tree_id")),
            .CommonName = Db.ToStr(r("common_name")),
            .ScientificName = Db.ToStr(r("scientific_name")),
            .Category = Db.ToStr(r("category")),
            .LifespanYears = Db.ToInt(r("lifespan_years")),
            .MaxHeightMeters = Db.ToDbl(r("max_height_meters")),
            .HarvestSeason = Db.ToStr(r("harvest_season")),
            .PrimaryUse = Db.ToStr(r("primary_use")),
            .YieldUnit = Db.ToStr(r("yield_unit")),
            .MinYield = Db.ToDbl(r("min_yield")),
            .TypicalYield = Db.ToDbl(r("typical_yield")),
            .MaxYield = Db.ToDbl(r("max_yield")),
            .UnitPrice = Db.ToDec(r("unit_price"))}
    End Function

    Public Overrides Function ToString() As String
        Return CommonName
    End Function
End Class

''' <summary>One row of the Tree_Inventory table.</summary>
Public Class InventoryRecord
    Public Property RecordId As Integer
    Public Property TreeId As Integer
    Public Property LocationBlock As String = ""
    Public Property DatePlanted As Date = Date.Today
    Public Property TreeCount As Integer = 1
    Public Property Status As String = TreeStatus.Healthy
    Public Property Remarks As String = ""
End Class

''' <summary>One row of the Yield_And_Sales table.</summary>
Public Class YieldLog
    Public Property LogId As Integer
    Public Property RecordId As Integer
    Public Property HarvestYear As Integer
    Public Property YieldQuantity As Double
    Public Property UnitPrice As Decimal

    ''' <summary>total_revenue = yield_quantity x unit_price</summary>
    Public ReadOnly Property TotalRevenue As Decimal
        Get
            Return YieldCalculator.Revenue(YieldQuantity, UnitPrice)
        End Get
    End Property
End Class
