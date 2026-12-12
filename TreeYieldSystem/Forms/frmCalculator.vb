Imports System.Windows.Forms.DataVisualization.Charting

''' <summary>
''' Tree Yield &amp; Revenue Calculator (matches the "Option B" sample output).
'''   Annual Yield          = yield per tree (Low / Typical / High) x Tree Count
'''   Estimated Gross Sales = Annual Yield x Unit Price
'''   Projected Sales       = Estimated Gross Sales x Years
''' Example: Carabao Mango, 25 trees, Typical (300 kg) at PHP 80/kg
'''          = 7,500 kg  ->  PHP 600,000 per year.
''' </summary>
Public Class frmCalculator

    Private _allSpecies As New List(Of SpeciesInfo)
    Private _category As String = ""
    Private _syncing As Boolean   ' prevents TrackBar <-> NumericUpDown loops
    Private _ready As Boolean

    Private Sub frmCalculator_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.StyleChart(chtProjection, "Cumulative Gross Sales Projection (PHP)")
        Try
            _allSpecies = TreeRepository.GetAll()
        Catch ex As Exception
            Theme.ShowError("Could not load the tree species.", ex)
        End Try
        _ready = True
        SetCategory("", btnAll)
    End Sub

    ' ------------------------------------------------------------ filtering
    Private Sub Chip_Click(sender As Object, e As EventArgs) Handles btnAll.Click, btnFruit.Click, btnNonFruit.Click
        Dim b As Button = DirectCast(sender, Button)
        If b Is btnFruit Then
            SetCategory(Categories.Fruit, b)
        ElseIf b Is btnNonFruit Then
            SetCategory(Categories.NonFruit, b)
        Else
            SetCategory("", b)
        End If
    End Sub

    Private Sub SetCategory(category As String, chip As Button, Optional keepSelection As Boolean = True)
        _category = category
        Theme.SetActiveChip(chip, btnAll, btnFruit, btnNonFruit)
        Dim previous As SpeciesInfo = If(keepSelection, TryCast(cboSpecies.SelectedItem, SpeciesInfo), Nothing)
        Dim list As List(Of SpeciesInfo) = _allSpecies.
            Where(Function(s) category = "" OrElse s.Category = category).
            OrderBy(Function(s) If(s.IsFruitBearing, 0, 1)).ThenBy(Function(s) s.CommonName).ToList()

        cboSpecies.DataSource = Nothing
        cboSpecies.DisplayMember = "DisplayName"
        cboSpecies.DataSource = list

        ' Keep the same species if it is still in the list, otherwise default to Carabao Mango / first item.
        Dim pick As SpeciesInfo = Nothing
        If previous IsNot Nothing Then pick = list.FirstOrDefault(Function(s) s.TreeId = previous.TreeId)
        If pick Is Nothing Then pick = list.FirstOrDefault(Function(s) s.CommonName = "Carabao Mango")
        If pick Is Nothing Then pick = list.FirstOrDefault()
        If pick IsNot Nothing Then cboSpecies.SelectedItem = pick
        OnSpeciesChanged()
    End Sub

    Private ReadOnly Property Current As SpeciesInfo
        Get
            Return TryCast(cboSpecies.SelectedItem, SpeciesInfo)
        End Get
    End Property

    Private ReadOnly Property Scenario As YieldScenario
        Get
            If rdoLow.Checked Then Return YieldScenario.Low
            If rdoHigh.Checked Then Return YieldScenario.High
            Return YieldScenario.Typical
        End Get
    End Property

    ' ------------------------------------------------------------ inputs
    Private Sub cboSpecies_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cboSpecies.SelectionChangeCommitted
        OnSpeciesChanged()
    End Sub

    Private Sub OnSpeciesChanged()
        Dim s As SpeciesInfo = Current
        Dim fruit As Boolean = s IsNot Nothing AndAlso s.IsFruitBearing
        nudPrice.Enabled = fruit
        rdoLow.Enabled = fruit
        rdoTypical.Enabled = fruit
        rdoHigh.Enabled = fruit
        nudYears.Enabled = fruit
        _syncing = True
        nudPrice.Value = If(fruit, Math.Min(nudPrice.Maximum, s.UnitPrice), 0D)
        _syncing = False
        lblPrice.Text = If(fruit, "Unit Price (PHP per " & s.YieldUnit & ")", "Unit Price (PHP)")
        Recalculate()
    End Sub

    Private Sub trkCount_ValueChanged(sender As Object, e As EventArgs) Handles trkCount.ValueChanged
        If _syncing Then Return
        _syncing = True
        nudCount.Value = trkCount.Value
        _syncing = False
        Recalculate()
    End Sub

    Private Sub nudCount_ValueChanged(sender As Object, e As EventArgs) Handles nudCount.ValueChanged
        If _syncing Then Return
        _syncing = True
        trkCount.Value = CInt(Math.Min(trkCount.Maximum, Math.Max(trkCount.Minimum, nudCount.Value)))
        _syncing = False
        Recalculate()
    End Sub

    Private Sub Inputs_Changed(sender As Object, e As EventArgs) Handles rdoLow.CheckedChanged, rdoTypical.CheckedChanged,
            rdoHigh.CheckedChanged, nudPrice.ValueChanged, nudYears.ValueChanged
        If _syncing Then Return
        Recalculate()
    End Sub

    Private Sub btnUseInventory_Click(sender As Object, e As EventArgs) Handles btnUseInventory.Click
        Dim s As SpeciesInfo = Current
        If s Is Nothing Then Return
        Try
            Dim planted As Integer = InventoryRepository.ActiveTreeCount(s.TreeId)
            If planted = 0 Then
                Theme.ShowInfo("There are no active " & s.CommonName & " trees in the inventory yet.")
                Return
            End If
            nudCount.Value = Math.Min(nudCount.Maximum, planted)
        Catch ex As Exception
            Theme.ShowError("Could not read the inventory.", ex)
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        _syncing = True
        trkCount.Value = 25
        nudCount.Value = 25
        nudYears.Value = 5
        rdoTypical.Checked = True
        _syncing = False
        SetCategory("", btnAll, keepSelection:=False)
    End Sub

    ' ------------------------------------------------------------ results
    Private Sub Recalculate()
        If Not _ready Then Return
        Dim s As SpeciesInfo = Current
        Dim count As Integer = CInt(nudCount.Value)
        Dim years As Integer = CInt(nudYears.Value)
        lblRes4Title.Text = "Projected Sales (" & years & If(years = 1, " year)", " years)")

        If s Is Nothing Then
            lblRes1Value.Text = "-" : lblRes2Value.Text = "-" : lblRes3Value.Text = "-" : lblRes4Value.Text = "-"
            lblInfoBody.Text = "No species available. Add species in the Tree Species module."
            chtProjection.Series.Clear()
            Return
        End If

        lblRes1Value.Text = s.CommonName
        If s.IsFruitBearing Then
            Dim yieldTotal As Double = YieldCalculator.AnnualYield(s, count, Scenario)
            Dim sales As Decimal = YieldCalculator.AnnualSales(s, count, Scenario, nudPrice.Value)
            lblRes2Value.Text = Theme.Quantity(yieldTotal, s.YieldUnit)
            lblRes3Value.Text = Theme.Money(sales)
            lblRes4Value.Text = Theme.Money(sales * years)
        Else
            lblRes2Value.Text = "N/A (" & If(s.PrimaryUse = "", "Non-fruit", s.PrimaryUse) & ")"
            lblRes3Value.Text = "N/A"
            lblRes4Value.Text = "N/A"
        End If
        UpdateInfo(s, count)
        UpdateChart(s, count, years)
    End Sub

    Private Sub UpdateInfo(s As SpeciesInfo, count As Integer)
        Dim nl As String = Environment.NewLine
        Dim t As String =
            s.CommonName & nl &
            If(s.ScientificName = "", "", s.ScientificName & nl) & nl &
            "Category:  " & s.Category & nl &
            "Average lifespan:  " & s.LifespanYears & " years" & nl &
            "Mature height:  up to " & Theme.Number(s.MaxHeightMeters) & " m (" & Theme.Number(Math.Round(s.MaxHeightMeters * 3.281)) & " ft)" & nl &
            "Harvest season:  " & If(s.HarvestSeason = "", "N/A", s.HarvestSeason) & nl &
            "Primary use:  " & If(s.PrimaryUse = "", "N/A", s.PrimaryUse) & nl & nl
        If s.IsFruitBearing Then
            Dim u As String = s.YieldUnit
            t &= "Yield per tree:  " & Theme.Number(s.MinYield) & " - " & Theme.Quantity(s.MaxYield, u) &
                 "  (typical " & Theme.Quantity(s.TypicalYield, u) & ")" & nl &
                 "Standard price:  " & Theme.Money(s.UnitPrice) & " / " & u & nl &
                 "Revenue per tree:  " & Theme.Money(YieldCalculator.Revenue(s.MinYield, s.UnitPrice)) & " - " &
                 Theme.Money(YieldCalculator.Revenue(s.MaxYield, s.UnitPrice)) & nl & nl &
                 "Formula:  " & Theme.Number(YieldCalculator.YieldPerTree(s, Scenario)) & " " & u & " x " & count &
                 " trees x " & Theme.Money(nudPrice.Value)
        Else
            t &= "This is a non-fruit-bearing tree, so it has no annual yield or sales." & nl &
                 "Its value comes from " & If(s.PrimaryUse = "", "its wood or use", s.PrimaryUse.ToLower()) &
                 " (e.g., lumber value or harvest cycle)."
        End If
        lblInfoBody.Text = t
    End Sub

    Private Sub UpdateChart(s As SpeciesInfo, count As Integer, years As Integer)
        chtProjection.Series.Clear()
        If Not s.IsFruitBearing Then
            chtProjection.Titles(0).Text = "No sales projection for non-fruit-bearing trees"
            Return
        End If
        chtProjection.Titles(0).Text = "Cumulative Gross Sales Projection (PHP) - " & count & " trees"
        Dim scenarios As YieldScenario() = {YieldScenario.Low, YieldScenario.Typical, YieldScenario.High}
        Dim colors As Color() = {Theme.Accent, Theme.Primary, Theme.Info}
        For i As Integer = 0 To scenarios.Length - 1
            Dim sc As YieldScenario = scenarios(i)
            Dim series As New Series(sc.ToString()) With {
                .ChartType = SeriesChartType.Line,
                .Color = colors(i),
                .BorderWidth = If(sc = Scenario, 4, 2),
                .MarkerStyle = MarkerStyle.Circle,
                .MarkerSize = If(sc = Scenario, 8, 5)}
            If sc = Scenario Then series.Name = sc.ToString() & " (selected)"
            Dim values As Decimal() = YieldCalculator.CumulativeSales(s, count, sc, nudPrice.Value, years)
            For y As Integer = 0 To values.Length - 1
                series.Points.AddXY("Yr " & (y + 1), values(y))
            Next
            chtProjection.Series.Add(series)
        Next
        chtProjection.ChartAreas(0).AxisY.LabelStyle.Format = "#,##0"
        chtProjection.ChartAreas(0).AxisX.Interval = Math.Max(1, years \ 10)
    End Sub

End Class
