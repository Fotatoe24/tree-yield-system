Imports System.Windows.Forms.DataVisualization.Charting

''' <summary>Reports module: summary tables + chart, CSV export and print preview.</summary>
Public Class frmReports

    Private Const RptSpecies As String = "Revenue by Species"
    Private Const RptYear As String = "Revenue by Harvest Year"
    Private Const RptLocation As String = "Revenue by Location Block"
    Private Const RptStatus As String = "Inventory by Status"
    Private Const RptTrees As String = "Trees Planted by Species"

    ''' <summary>Table gets 55% of the width, the chart gets the rest.</summary>
    Private Sub LayoutContent()
        Dim gap As Integer = chtReport.Left - dgvReport.Right
        If gap <= 0 Then gap = 12
        Dim total As Integer = pnlTop.Width
        dgvReport.SetBounds(pnlTop.Left, dgvReport.Top, CInt((total - gap) * 0.55), dgvReport.Height)
        chtReport.SetBounds(dgvReport.Right + gap, chtReport.Top, pnlTop.Right - dgvReport.Right - gap, chtReport.Height)
    End Sub

    Private Sub frmReports_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If _loaded Then LayoutContent()
    End Sub

    Private _loaded As Boolean

    Private Sub frmReports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _loaded = True
        LayoutContent()
        Theme.StyleGrid(dgvReport)
        Theme.StyleChart(chtReport, "")
        cboReport.Items.AddRange({RptSpecies, RptYear, RptLocation, RptStatus, RptTrees})
        cboYear.Items.Add("All Years")
        Try
            For Each y As Integer In YieldRepository.GetYears()
                cboYear.Items.Add(y.ToString())
            Next
        Catch ex As Exception
            Theme.ShowError("Could not load harvest years.", ex)
        End Try
        cboYear.SelectedIndex = 0
        cboReport.SelectedIndex = 0
        Generate()
    End Sub

    Private ReadOnly Property SelectedYear As Integer
        Get
            If cboYear.SelectedIndex <= 0 Then Return 0
            Return CInt(cboYear.Text)
        End Get
    End Property

    Private Sub cboReport_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboReport.SelectedIndexChanged
        ' The year filter only applies to revenue reports grouped by species / location.
        cboYear.Enabled = cboReport.Text = RptSpecies OrElse cboReport.Text = RptLocation
    End Sub

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        Generate()
    End Sub

    Private Sub Generate()
        Try
            Cursor = Cursors.WaitCursor
            Dim dt As DataTable
            Dim labelCol As String, valueCol As String
            Dim chartType As SeriesChartType = SeriesChartType.Column
            Select Case cboReport.Text
                Case RptYear
                    dt = ReportRepository.RevenueByYear() : labelCol = "Harvest Year" : valueCol = "Total Revenue"
                Case RptLocation
                    dt = ReportRepository.RevenueByLocation(SelectedYear) : labelCol = "Location Block" : valueCol = "Total Revenue"
                    chartType = SeriesChartType.Bar
                Case RptStatus
                    dt = ReportRepository.InventoryByStatus() : labelCol = "Status" : valueCol = "Trees"
                    chartType = SeriesChartType.Doughnut
                Case RptTrees
                    dt = ReportRepository.TreesBySpecies() : labelCol = "Species" : valueCol = "Trees Planted"
                    chartType = SeriesChartType.Bar
                Case Else
                    dt = ReportRepository.RevenueBySpecies(SelectedYear) : labelCol = "Species" : valueCol = "Total Revenue"
                    chartType = SeriesChartType.Bar
            End Select

            dgvReport.DataSource = dt
            For Each col As DataGridViewColumn In dgvReport.Columns
                col.SortMode = DataGridViewColumnSortMode.Automatic
                If col.ValueType Is GetType(Decimal) Then
                    col.DefaultCellStyle.Format = "N2"
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                ElseIf col.ValueType Is GetType(Double) Then
                    col.DefaultCellStyle.Format = "#,##0.##"
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End If
            Next
            GridHelper.FitColumns(dgvReport)
            DrawChart(dt, labelCol, valueCol, chartType)
            ShowTotals(dt, valueCol)
        Catch ex As Exception
            Theme.ShowError("The report could not be generated.", ex)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub DrawChart(dt As DataTable, labelCol As String, valueCol As String, chartType As SeriesChartType)
        Dim title As String = cboReport.Text & If(cboYear.Enabled AndAlso SelectedYear > 0, " (" & SelectedYear & ")", "")
        Theme.StyleChart(chtReport, title)
        chtReport.Series.Clear()
        Dim s As New Series("Data") With {
            .ChartType = chartType,
            .IsValueShownAsLabel = True,
            .LabelFormat = "#,##0",
            .Font = New Font("Segoe UI", 8.5F)}
        Dim rows As IEnumerable(Of DataRow) = dt.Rows.Cast(Of DataRow)()
        If chartType = SeriesChartType.Bar Then rows = rows.Reverse()   ' largest on top
        Dim i As Integer = 0
        For Each r As DataRow In rows
            Dim label As String = If(Convert.IsDBNull(r(labelCol)), "(none)", r(labelCol).ToString())
            Dim idx As Integer = s.Points.AddXY(label, Db.ToDec(r(valueCol)))
            s.Points(idx).Color = Theme.ChartPalette(i Mod Theme.ChartPalette.Length)
            i += 1
        Next
        If chartType = SeriesChartType.Doughnut Then
            s.IsVisibleInLegend = True
            s.Label = "#VALX: #VAL{#,##0}"
            chtReport.Legends(0).Enabled = True
        Else
            s.IsVisibleInLegend = False
            chtReport.Legends(0).Enabled = False
        End If
        chtReport.Series.Add(s)
        chtReport.ChartAreas(0).AxisY.LabelStyle.Format = "#,##0"
    End Sub

    Private Sub ShowTotals(dt As DataTable, valueCol As String)
        Dim total As Decimal = dt.Rows.Cast(Of DataRow)().Sum(Function(r) Db.ToDec(r(valueCol)))
        Dim formatted As String = If(valueCol = "Total Revenue", Theme.Money(total), total.ToString("#,##0"))
        lblTotals.Text = dt.Rows.Count & " rows   |   " & valueCol & ": " & formatted
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        GridHelper.ExportCsv(dgvReport, cboReport.Text.Replace(" ", "_"))
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Dim title As String = cboReport.Text & If(cboYear.Enabled AndAlso SelectedYear > 0, " - " & SelectedYear, "")
        GridPrinter.Preview(dgvReport, title)
    End Sub

End Class