Imports System.Text

''' <summary>
''' Interactive Database Viewer: browse any table, filter by
''' All / Fruit-Bearing / Non-Fruit-Bearing, search, inspect a record,
''' export to CSV or print.
''' </summary>
Public Class frmViewer

    Private Const ViewSpecies As String = "Tree Species"
    Private Const ViewInventory As String = "Tree Inventory"
    Private Const ViewYield As String = "Yield and Sales"
    Private Const ViewOverview As String = "Combined Overview"

    Private _table As DataTable
    Private _category As String = ""   ' "" = all

    Private Sub frmViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.StyleGrid(dgvData)
        Theme.SetPlaceholder(txtSearch, "Search...")
        cboTable.Items.AddRange({ViewOverview, ViewSpecies, ViewInventory, ViewYield})
        Theme.SetActiveChip(btnAll, btnAll, btnFruit, btnNonFruit)
        cboTable.SelectedIndex = 0   ' triggers LoadView
    End Sub

    Private Sub LoadView()
        Try
            Cursor = Cursors.WaitCursor
            Select Case cboTable.Text
                Case ViewSpecies
                    _table = TreeRepository.GetTable()
                Case ViewInventory
                    _table = InventoryRepository.GetTable()
                Case ViewYield
                    _table = YieldRepository.GetTable()
                Case Else
                    _table = ReportRepository.SpeciesOverview()
            End Select
            dgvData.DataSource = _table.DefaultView
            ConfigureColumns()
            ApplyFilter()
        Catch ex As Exception
            Theme.ShowError("Could not load " & cboTable.Text & ".", ex)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub ConfigureColumns()
        Select Case cboTable.Text
            Case ViewSpecies
                GridHelper.SetColumns(dgvData, "tree_id=ID", "common_name=Species", "category=Category",
                                      "lifespan_years=Lifespan (yrs)", "max_height_meters=Height (m)", "harvest_season=Season",
                                      "min_yield=Min|#,##0.#", "typical_yield=Typical|#,##0.#", "max_yield=Max|#,##0.#",
                                      "yield_unit=Unit", "unit_price=Price|N2")
            Case ViewInventory
                GridHelper.SetColumns(dgvData, "record_id=ID", "common_name=Species", "category=Category",
                                      "location_block=Location", "date_planted=Planted", "age_years=Age",
                                      "tree_count=Trees", "status=Status")
                dgvData.Columns("date_planted").DefaultCellStyle.Format = "MMM dd, yyyy"
            Case ViewYield
                GridHelper.SetColumns(dgvData, "log_id=ID", "harvest_year=Year", "common_name=Species",
                                      "location_block=Location", "yield_quantity=Yield|#,##0.##", "yield_unit=Unit",
                                      "unit_price=Price|N2", "total_revenue=Revenue|N2")
            Case Else
                GridHelper.SetColumns(dgvData, "common_name=Species", "category=Category", "harvest_season=Season",
                                      "records=Records", "trees_active=Active Trees", "total_yield=Total Yield|#,##0.##",
                                      "yield_unit=Unit", "total_revenue=Total Revenue|N2")
        End Select
        If dgvData.Columns.Contains("tree_id") AndAlso dgvData.Columns("tree_id").Visible Then dgvData.Columns("tree_id").FillWeight = 40
        If dgvData.Columns.Contains("record_id") AndAlso dgvData.Columns("record_id").Visible Then dgvData.Columns("record_id").FillWeight = 40
        If dgvData.Columns.Contains("log_id") AndAlso dgvData.Columns("log_id").Visible Then dgvData.Columns("log_id").FillWeight = 40
    End Sub

    Private Sub ApplyFilter()
        If _table Is Nothing Then Return
        Dim cat As String = If(_category = "", "", "category = '" & _category & "'")
        Dim searchCols As String() = _table.Columns.Cast(Of DataColumn)().
            Where(Function(c) c.DataType Is GetType(String)).Select(Function(c) c.ColumnName).ToArray()
        _table.DefaultView.RowFilter = GridHelper.CombineFilters(cat, GridHelper.SearchFilter(txtSearch.Text, searchCols))
        lblRecordCount.Text = "Showing " & _table.DefaultView.Count & " of " & _table.Rows.Count & " records in " & cboTable.Text
        txtDetail.Text = ""
        If dgvData.Rows.Count > 0 Then
            dgvData.Rows(0).Selected = True
            ShowDetail(0)
        End If
    End Sub

    Private Sub ShowDetail(rowIndex As Integer)
        If rowIndex < 0 OrElse rowIndex >= dgvData.Rows.Count Then Return
        Dim sb As New StringBuilder()
        For Each col As DataGridViewColumn In dgvData.Columns
            If Not col.Visible AndAlso Not col.Name.EndsWith("_id") Then Continue For
            Dim value As String = Convert.ToString(dgvData.Rows(rowIndex).Cells(col.Index).FormattedValue)
            If value = "" Then value = "-"
            Dim header As String = If(col.Visible, col.HeaderText, col.Name)
            sb.AppendLine(header.ToUpperInvariant())
            sb.AppendLine("   " & value)
        Next
        txtDetail.Text = sb.ToString()
    End Sub

    ' ------------------------------------------------------------ events
    Private Sub cboTable_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTable.SelectedIndexChanged
        LoadView()
    End Sub

    Private Sub Chip_Click(sender As Object, e As EventArgs) Handles btnAll.Click, btnFruit.Click, btnNonFruit.Click
        Dim b As Button = DirectCast(sender, Button)
        If b Is btnFruit Then
            _category = Categories.Fruit
        ElseIf b Is btnNonFruit Then
            _category = Categories.NonFruit
        Else
            _category = ""
        End If
        Theme.SetActiveChip(b, btnAll, btnFruit, btnNonFruit)
        ApplyFilter()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplyFilter()
    End Sub

    Private Sub dgvData_SelectionChanged(sender As Object, e As EventArgs) Handles dgvData.SelectionChanged
        If dgvData.CurrentRow IsNot Nothing Then ShowDetail(dgvData.CurrentRow.Index)
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        GridHelper.ExportCsv(dgvData, cboTable.Text.Replace(" ", "_"))
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Dim title As String = cboTable.Text & If(_category = "", "", " - " & _category)
        GridPrinter.Preview(dgvData, title)
    End Sub

End Class
