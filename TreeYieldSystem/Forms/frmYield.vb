''' <summary>Yield and Sales module - CRUD for Yield_And_Sales (production tracking).</summary>
Public Class frmYield

    Private _table As DataTable
    Private _records As DataTable
    Private _selectedId As Integer = 0

    Private Sub frmYield_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.StyleGrid(dgvYield)
        Theme.SetPlaceholder(txtSearch, "Search species, location...")
        nudYear.Maximum = Date.Today.Year + 1
        If Not Session.IsAdmin Then btnDelete.Text = "Delete (Admin only)"
        LoadRecords()
        ClearForm()
        LoadGrid()
    End Sub

    Private Sub LoadRecords()
        Try
            _records = InventoryRepository.GetFruitRecords()
            cboRecord.DataSource = Nothing
            cboRecord.DisplayMember = "display"
            cboRecord.ValueMember = "record_id"
            cboRecord.DataSource = _records
        Catch ex As Exception
            Theme.ShowError("Could not load the inventory records.", ex)
        End Try
    End Sub

    Private Sub LoadYearFilter()
        Dim current As String = cboFilterYear.Text
        cboFilterYear.Items.Clear()
        cboFilterYear.Items.Add("All Years")
        For Each y As Integer In YieldRepository.GetYears()
            cboFilterYear.Items.Add(y.ToString())
        Next
        Dim idx As Integer = cboFilterYear.Items.IndexOf(current)
        cboFilterYear.SelectedIndex = If(idx >= 0, idx, 0)
    End Sub

    ' ------------------------------------------------------------ grid
    Private Sub LoadGrid()
        Try
            _table = YieldRepository.GetTable()
            dgvYield.DataSource = _table.DefaultView
            GridHelper.SetColumns(dgvYield, "log_id=ID", "harvest_year=Year", "common_name=Species",
                                  "location_block=Location", "yield_quantity=Yield|#,##0.##", "yield_unit=Unit",
                                  "unit_price=Price|N2", "total_revenue=Revenue|N2")
            dgvYield.Columns("log_id").FillWeight = 40
            dgvYield.Columns("harvest_year").FillWeight = 50
            dgvYield.Columns("yield_unit").FillWeight = 45
            LoadYearFilter()
            ApplyFilter()
        Catch ex As Exception
            Theme.ShowError("Could not load the harvest logs.", ex)
        End Try
    End Sub

    Private Sub ApplyFilter()
        If _table Is Nothing Then Return
        Dim year As String = ""
        If cboFilterYear.SelectedIndex > 0 Then year = "harvest_year = " & CInt(cboFilterYear.Text)
        _table.DefaultView.RowFilter = GridHelper.CombineFilters(
            year, GridHelper.SearchFilter(txtSearch.Text, "common_name", "location_block", "harvest_year"))
        Dim rows As List(Of DataRowView) = _table.DefaultView.Cast(Of DataRowView)().ToList()
        Dim revenue As Decimal = rows.Sum(Function(v) Db.ToDec(v("total_revenue")))
        lblSummary.Text = rows.Count & " of " & _table.Rows.Count & " logs   |   Total revenue: " & Theme.Money(revenue)
        dgvYield.ClearSelection()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplyFilter()
    End Sub

    Private Sub cboFilterYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterYear.SelectedIndexChanged
        ApplyFilter()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        cboFilterYear.SelectedIndex = If(cboFilterYear.Items.Count > 0, 0, -1)
        LoadRecords()
        ClearForm()
        LoadGrid()
    End Sub

    Private Sub dgvYield_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvYield.CellClick
        If e.RowIndex < 0 Then Return
        Dim view As DataRowView = TryCast(dgvYield.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If view Is Nothing Then Return
        Dim r As DataRow = view.Row
        errForm.Clear()
        _selectedId = Db.ToInt(r("log_id"))
        cboRecord.SelectedValue = Db.ToInt(r("record_id"))
        nudYear.Value = Math.Min(nudYear.Maximum, Math.Max(nudYear.Minimum, Db.ToInt(r("harvest_year"))))
        nudQty.Value = Math.Min(nudQty.Maximum, CDec(Db.ToDbl(r("yield_quantity"))))
        nudPrice.Value = Math.Min(nudPrice.Maximum, Db.ToDec(r("unit_price")))
        lblSelected.Text = "Editing ID " & _selectedId
        btnUpdate.Enabled = True
        btnDelete.Enabled = Session.IsAdmin
        UpdateTotal()
    End Sub

    ' ------------------------------------------------------------ form helpers
    Private Function SelectedRecord() As DataRowView
        Return TryCast(cboRecord.SelectedItem, DataRowView)
    End Function

    Private Sub cboRecord_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboRecord.SelectedIndexChanged
        Dim r As DataRowView = SelectedRecord()
        If r Is Nothing Then
            lblRecordInfo.Text = "Choose the tree / batch that was harvested."
            lblQty.Text = "Yield Quantity *"
            Return
        End If
        Dim unit As String = Db.ToStr(r("yield_unit"))
        lblQty.Text = "Yield Quantity (" & unit & ") *"
        lblRecordInfo.Text = Db.ToStr(r("common_name")) & " at " & Db.ToStr(r("location_block")) & "  |  " &
                             Db.ToInt(r("tree_count")) & " trees  |  Status: " & Db.ToStr(r("status")) & Environment.NewLine &
                             "Typical: " & Theme.Quantity(Db.ToDbl(r("typical_yield")), unit) & " per tree at " &
                             Theme.Money(Db.ToDec(r("unit_price"))) & " / " & unit
        ' When creating a new log, default the price to the species' standard price.
        If _selectedId = 0 Then nudPrice.Value = Math.Min(nudPrice.Maximum, Db.ToDec(r("unit_price")))
        UpdateTotal()
    End Sub

    Private Sub btnEstimate_Click(sender As Object, e As EventArgs) Handles btnEstimate.Click
        Dim r As DataRowView = SelectedRecord()
        If r Is Nothing Then Return
        Dim estimate As Double = Db.ToDbl(r("typical_yield")) * Db.ToInt(r("tree_count"))
        nudQty.Value = Math.Min(nudQty.Maximum, CDec(estimate))
    End Sub

    Private Sub Amounts_ValueChanged(sender As Object, e As EventArgs) Handles nudQty.ValueChanged, nudPrice.ValueChanged
        UpdateTotal()
    End Sub

    ''' <summary>total_revenue = yield_quantity x unit_price (always calculated, never typed).</summary>
    Private Sub UpdateTotal()
        lblTotalValue.Text = Theme.Money(YieldCalculator.Revenue(CDbl(nudQty.Value), nudPrice.Value))
    End Sub

    Private Sub ClearForm()
        errForm.Clear()
        _selectedId = 0
        If cboRecord.Items.Count > 0 Then cboRecord.SelectedIndex = 0
        nudYear.Value = Math.Min(nudYear.Maximum, Date.Today.Year)
        nudQty.Value = 0
        lblSelected.Text = "New record"
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
        dgvYield.ClearSelection()
        cboRecord_SelectedIndexChanged(cboRecord, EventArgs.Empty)
    End Sub

    Private Function ReadForm() As YieldLog
        Return New YieldLog With {
            .LogId = _selectedId,
            .RecordId = CInt(cboRecord.SelectedValue),
            .HarvestYear = CInt(nudYear.Value),
            .YieldQuantity = CDbl(nudQty.Value),
            .UnitPrice = nudPrice.Value}
    End Function

    Private Function ValidateForm() As Boolean
        errForm.Clear()
        Dim ok As Boolean = True
        Dim r As DataRowView = SelectedRecord()
        If r Is Nothing Then
            errForm.SetError(cboRecord, "Choose an inventory record.") : ok = False
        Else
            Dim plantedYear As Integer = CDate(r("date_planted")).Year
            If nudYear.Value < plantedYear Then
                errForm.SetError(nudYear, "Harvest year cannot be before the planting year (" & plantedYear & ").") : ok = False
            ElseIf YieldRepository.Exists(CInt(r("record_id")), CInt(nudYear.Value), _selectedId) Then
                errForm.SetError(nudYear, "A harvest log for this record and year already exists. Edit that one instead.") : ok = False
            End If
        End If
        If nudQty.Value <= 0 Then errForm.SetError(nudQty, "Yield quantity must be greater than 0.") : ok = False
        If nudPrice.Value <= 0 Then errForm.SetError(nudPrice, "Unit price must be greater than 0.") : ok = False
        If Not ok Then Theme.ShowWarning("Please correct the highlighted fields.")
        Return ok
    End Function

    ' ------------------------------------------------------------ buttons
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        _selectedId = 0
        If Not ValidateForm() Then Return
        Try
            Dim log As YieldLog = ReadForm()
            Dim newId As Integer = YieldRepository.Insert(log)
            Theme.ShowInfo("Harvest log saved (ID " & newId & ")." & Environment.NewLine &
                           "Total revenue: " & Theme.Money(log.TotalRevenue))
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Theme.ShowError("The harvest log could not be saved.", ex)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If _selectedId = 0 Then Theme.ShowWarning("Select a harvest log from the list first.") : Return
        If Not ValidateForm() Then Return
        Try
            YieldRepository.Update(ReadForm())
            Theme.ShowInfo("Harvest log updated.")
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Theme.ShowError("The harvest log could not be updated.", ex)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _selectedId = 0 Then Return
        If Not Session.IsAdmin Then Theme.ShowWarning("Only an Admin account can delete records.") : Return
        If Not Theme.Confirm("Delete harvest log #" & _selectedId & "?") Then Return
        Try
            YieldRepository.Delete(_selectedId)
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Theme.ShowError("The harvest log could not be deleted.", ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

End Class
