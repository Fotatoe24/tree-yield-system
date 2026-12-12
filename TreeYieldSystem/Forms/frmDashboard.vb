Imports System.Windows.Forms.DataVisualization.Charting

Public Class frmDashboard

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.StyleGrid(dgvRecent)
        Theme.StyleChart(chtYear, "Revenue by Harvest Year (PHP)")
        Theme.StyleChart(chtSpecies, "Revenue by Species (PHP)")
        LayoutContent()
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim s As ReportRepository.DashboardStats = ReportRepository.GetDashboardStats()
            lblCard1Value.Text = s.SpeciesTotal.ToString()
            lblCard1Note.Text = s.FruitSpecies & " fruit-bearing  |  " & (s.SpeciesTotal - s.FruitSpecies) & " non-fruit"
            lblCard2Value.Text = s.TreesActive.ToString("#,##0")
            lblCard2Note.Text = "active trees in " & s.InventoryRecords & " inventory records"
            Dim rate As Double = If(s.TreesActive = 0, 0, s.TreesHealthy / CDbl(s.TreesActive) * 100)
            lblCard3Value.Text = rate.ToString("0.0") & "%"
            lblCard3Note.Text = s.TreesNeedAttention.ToString("#,##0") & " trees need attention"
            lblCard4Value.Text = Theme.Money(s.TotalRevenue)
            lblCard4Note.Text = "from " & s.HarvestLogs & " harvest logs (all years)"

            LoadYearChart()
            LoadSpeciesChart()

            dgvRecent.DataSource = YieldRepository.GetRecent(10)
            GridHelper.SetColumns(dgvRecent, "log_id=Log #", "harvest_year=Year", "common_name=Species",
                                  "location_block=Location", "yield_quantity=Yield|#,##0.##", "yield_unit=Unit",
                                  "unit_price=Unit Price|N2", "total_revenue=Total Revenue|N2")
        Catch ex As Exception
            Theme.ShowError("Could not load the dashboard.", ex)
        End Try
    End Sub

    Private Sub LoadYearChart()
        Dim dt As DataTable = ReportRepository.RevenueByYear()
        Dim series As Series = chtYear.Series(0)
        series.Points.Clear()
        series.ChartType = SeriesChartType.Column
        series.Color = Theme.Primary
        series.IsVisibleInLegend = False
        series.IsValueShownAsLabel = True
        series.LabelFormat = "#,##0"
        series.Font = New Font("Segoe UI", 8)
        For Each r As DataRow In dt.Rows
            series.Points.AddXY(r("Harvest Year").ToString(), Db.ToDec(r("Total Revenue")))
        Next
        chtYear.ChartAreas(0).AxisY.LabelStyle.Format = "#,##0"
    End Sub

    Private Sub LoadSpeciesChart()
        Dim dt As DataTable = ReportRepository.RevenueBySpecies(0)
        Dim series As Series = chtSpecies.Series(0)
        series.Points.Clear()
        series.ChartType = SeriesChartType.Bar
        series.IsVisibleInLegend = False
        series.IsValueShownAsLabel = True
        series.LabelFormat = "#,##0"
        series.Font = New Font("Segoe UI", 8)
        Dim i As Integer = 0
        ' Reverse so the biggest earner is at the top of the bar chart.
        For Each r As DataRow In dt.Rows.Cast(Of DataRow)().Reverse()
            Dim idx As Integer = series.Points.AddXY(r("Species").ToString(), Db.ToDec(r("Total Revenue")))
            series.Points(idx).Color = Theme.ChartPalette(i Mod Theme.ChartPalette.Length)
            i += 1
        Next
        chtSpecies.ChartAreas(0).AxisY.LabelStyle.Format = "#,##0"
    End Sub

    Private _scale As Single = 0

    ''' <summary>Windows display scaling (1.0 = 100%, 1.25 = 125%, 1.5 = 150%).</summary>
    Private Function Px(value As Integer) As Integer
        If _scale = 0 Then
            Using g As Graphics = CreateGraphics()
                _scale = g.DpiX / 96.0F
            End Using
        End If
        Return CInt(Math.Round(value * _scale))
    End Function

    ''' <summary>Re-flows the cards and charts so the dashboard fits any window size and display scaling.</summary>
    Private Sub LayoutContent()
        Dim margin As Integer = Px(24), gap As Integer = Px(12)
        Dim avail As Integer = Math.Max(Px(600), ClientSize.Width - margin * 2)
        Dim cards As Panel() = {pnlCard1, pnlCard2, pnlCard3, pnlCard4}
        Dim w As Integer = (avail - gap * 3) \ 4
        ' Card height follows its content so the small note line is never cut off.
        Dim cardH As Integer = Math.Max(Px(112), lblCard1Note.Bottom + Px(14))
        For i As Integer = 0 To cards.Length - 1
            cards(i).SetBounds(margin + i * (w + gap), Px(20), w, cardH)
        Next
        Dim chartTop As Integer = Px(20) + cardH + Px(16)
        Dim chartH As Integer = Px(270)
        Dim cw As Integer = (avail - gap) \ 2
        chtYear.SetBounds(margin, chartTop, cw, chartH)
        chtSpecies.SetBounds(margin + cw + gap, chartTop, avail - cw - gap, chartH)
        lblRecent.Location = New Point(margin, chartTop + chartH + Px(14))
        Dim gridTop As Integer = lblRecent.Bottom + Px(8)
        dgvRecent.SetBounds(margin, gridTop, avail, Math.Max(Px(120), ClientSize.Height - gridTop - Px(20)))
    End Sub

    Private Sub frmDashboard_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If _scale <> 0 Then LayoutContent()   ' only after the form has loaded
    End Sub

End Class