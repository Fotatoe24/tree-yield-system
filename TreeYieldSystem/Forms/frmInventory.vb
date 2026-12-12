''' <summary>Tree Inventory module - CRUD for Tree_Inventory (individual tree / batch records).</summary>
Public Class frmInventory

    Private _table As DataTable
    Private _species As List(Of SpeciesInfo)
    Private _selectedId As Integer = 0

    Private Sub frmInventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.StyleGrid(dgvInventory)
        Theme.SetPlaceholder(txtSearch, "Search species, location...")
        cboStatus.Items.AddRange(TreeStatus.All)
        cboFilterStatus.Items.Add("All Statuses")
        cboFilterStatus.Items.AddRange(TreeStatus.All)
        cboFilterStatus.SelectedIndex = 0
        dtpPlanted.MaxDate = Date.Today
        If Not Session.IsAdmin Then btnDelete.Text = "Delete (Admin only)"
        LoadLookups()
        ClearForm()
        LoadGrid()
    End Sub

    Private Sub LoadLookups()
        Try
            _species = TreeRepository.GetAll()
            cboSpecies.DataSource = Nothing
            cboSpecies.DisplayMember = "DisplayName"
            cboSpecies.ValueMember = "TreeId"
            cboSpecies.DataSource = _species
            Dim locations As List(Of String) = InventoryRepository.GetLocations()
            For Each defaultBlock As String In {"North Field", "South Field", "Zone A", "Zone B", "Zone C"}
                If Not locations.Contains(defaultBlock) Then locations.Add(defaultBlock)
            Next
            locations.Sort()
            cboLocation.Items.Clear()
            cboLocation.Items.AddRange(locations.ToArray())
        Catch ex As Exception
            Theme.ShowError("Could not load the species list.", ex)
        End Try
    End Sub

    ' ------------------------------------------------------------ grid
    Private Sub LoadGrid()
        Try
            _table = InventoryRepository.GetTable()
            dgvInventory.DataSource = _table.DefaultView
            GridHelper.SetColumns(dgvInventory, "record_id=ID", "common_name=Species", "location_block=Location",
                                  "date_planted=Planted", "age_years=Age (yrs)", "tree_count=Trees", "status=Status")
            dgvInventory.Columns("record_id").FillWeight = 40
            dgvInventory.Columns("date_planted").DefaultCellStyle.Format = "MMM dd, yyyy"
            ApplyFilter()
        Catch ex As Exception
            Theme.ShowError("Could not load the inventory.", ex)
        End Try
    End Sub

    Private Sub ApplyFilter()
        If _table Is Nothing Then Return
        Dim status As String = ""
        If cboFilterStatus.SelectedIndex > 0 Then status = "status = '" & cboFilterStatus.Text & "'"
        _table.DefaultView.RowFilter = GridHelper.CombineFilters(
            status, GridHelper.SearchFilter(txtSearch.Text, "common_name", "location_block", "category", "remarks"))
        Dim trees As Integer = _table.DefaultView.Cast(Of DataRowView)().Sum(Function(v) Db.ToInt(v("tree_count")))
        lblCount.Text = _table.DefaultView.Count & " of " & _table.Rows.Count & " records  |  " & trees.ToString("#,##0") & " trees"
        dgvInventory.ClearSelection()
    End Sub

    ''' <summary>Color-codes the Status column so problems stand out.</summary>
    Private Sub dgvInventory_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvInventory.CellFormatting
        If e.RowIndex < 0 OrElse dgvInventory.Columns(e.ColumnIndex).Name <> "status" Then Return
        Select Case Convert.ToString(e.Value)
            Case TreeStatus.Healthy : e.CellStyle.ForeColor = Theme.Primary
            Case TreeStatus.NeedsAttention : e.CellStyle.ForeColor = Theme.Warning
            Case TreeStatus.Harvested : e.CellStyle.ForeColor = Theme.Info
            Case TreeStatus.Removed : e.CellStyle.ForeColor = Theme.Muted
        End Select
        e.CellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplyFilter()
    End Sub

    Private Sub cboFilterStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterStatus.SelectedIndexChanged
        ApplyFilter()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        cboFilterStatus.SelectedIndex = 0
        LoadLookups()
        ClearForm()
        LoadGrid()
    End Sub

    Private Sub dgvInventory_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvInventory.CellClick
        If e.RowIndex < 0 Then Return
        Dim view As DataRowView = TryCast(dgvInventory.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If view Is Nothing Then Return
        Dim r As DataRow = view.Row
        errForm.Clear()
        _selectedId = Db.ToInt(r("record_id"))
        cboSpecies.SelectedValue = Db.ToInt(r("tree_id"))
        cboLocation.Text = Db.ToStr(r("location_block"))
        Dim planted As Date = CDate(r("date_planted"))
        dtpPlanted.Value = If(planted > dtpPlanted.MaxDate, dtpPlanted.MaxDate, planted)
        nudCount.Value = Math.Max(1, Db.ToInt(r("tree_count")))
        cboStatus.SelectedItem = Db.ToStr(r("status"))
        txtRemarks.Text = Db.ToStr(r("remarks"))
        lblSelected.Text = "Editing ID " & _selectedId
        btnUpdate.Enabled = True
        btnDelete.Enabled = Session.IsAdmin
    End Sub

    ' ------------------------------------------------------------ form helpers
    Private Sub ClearForm()
        errForm.Clear()
        _selectedId = 0
        If cboSpecies.Items.Count > 0 Then cboSpecies.SelectedIndex = 0
        cboLocation.Text = ""
        dtpPlanted.Value = Date.Today
        nudCount.Value = 1
        cboStatus.SelectedIndex = 0
        txtRemarks.Clear()
        lblSelected.Text = "New record"
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
        dgvInventory.ClearSelection()
        UpdateAge()
        UpdateSpeciesInfo()
    End Sub

    Private Sub UpdateAge()
        Dim age As Integer = InventoryRepository.AgeInYears(dtpPlanted.Value)
        lblAgeValue.Text = age & If(age = 1, " year", " years")
    End Sub

    Private Sub UpdateSpeciesInfo()
        Dim s As SpeciesInfo = TryCast(cboSpecies.SelectedItem, SpeciesInfo)
        If s Is Nothing Then
            lblSpeciesInfo.Text = "Select a species to see its details."
            Return
        End If
        Dim text As String = s.Category & "  |  Harvest: " & If(s.HarvestSeason = "", "N/A", s.HarvestSeason) &
                             "  |  Lifespan ~" & s.LifespanYears & " yrs, up to " & Theme.Number(s.MaxHeightMeters) & " m"
        If s.IsFruitBearing Then
            text &= Environment.NewLine & "Typical yield " & Theme.Quantity(s.TypicalYield, s.YieldUnit) & " per tree at " &
                    Theme.Money(s.UnitPrice) & " / " & s.YieldUnit
        Else
            text &= Environment.NewLine & "Non-fruit-bearing (" & If(s.PrimaryUse = "", "N/A", s.PrimaryUse) & ") - no yield tracking."
        End If
        lblSpeciesInfo.Text = text
    End Sub

    Private Sub dtpPlanted_ValueChanged(sender As Object, e As EventArgs) Handles dtpPlanted.ValueChanged
        UpdateAge()
    End Sub

    Private Sub cboSpecies_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSpecies.SelectedIndexChanged
        UpdateSpeciesInfo()
    End Sub

    Private Function ReadForm() As InventoryRecord
        Return New InventoryRecord With {
            .RecordId = _selectedId,
            .TreeId = CInt(cboSpecies.SelectedValue),
            .LocationBlock = cboLocation.Text.Trim(),
            .DatePlanted = dtpPlanted.Value.Date,
            .TreeCount = CInt(nudCount.Value),
            .Status = cboStatus.Text,
            .Remarks = txtRemarks.Text.Trim()}
    End Function

    Private Function ValidateForm() As Boolean
        errForm.Clear()
        Dim ok As Boolean = True
        If cboSpecies.SelectedValue Is Nothing Then errForm.SetError(cboSpecies, "Choose a species.") : ok = False
        If cboLocation.Text.Trim() = "" Then errForm.SetError(cboLocation, "Location block is required.") : ok = False
        If dtpPlanted.Value.Date > Date.Today Then errForm.SetError(dtpPlanted, "Date planted cannot be in the future.") : ok = False
        If nudCount.Value < 1 Then errForm.SetError(nudCount, "At least 1 tree.") : ok = False
        If cboStatus.SelectedIndex < 0 Then errForm.SetError(cboStatus, "Choose a status.") : ok = False
        If Not ok Then Theme.ShowWarning("Please correct the highlighted fields.")
        Return ok
    End Function

    ' ------------------------------------------------------------ buttons
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        _selectedId = 0
        If Not ValidateForm() Then Return
        Try
            Dim newId As Integer = InventoryRepository.Insert(ReadForm())
            Theme.ShowInfo("Inventory record saved (ID " & newId & ").")
            LoadLookups()
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Theme.ShowError("The record could not be saved.", ex)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If _selectedId = 0 Then Theme.ShowWarning("Select a record from the list first.") : Return
        If Not ValidateForm() Then Return
        Try
            InventoryRepository.Update(ReadForm())
            Theme.ShowInfo("Inventory record updated.")
            LoadLookups()
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Theme.ShowError("The record could not be updated.", ex)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _selectedId = 0 Then Return
        If Not Session.IsAdmin Then Theme.ShowWarning("Only an Admin account can delete records.") : Return
        Try
            Dim logs As Integer = InventoryRepository.CountLogs(_selectedId)
            Dim msg As String = "Delete inventory record #" & _selectedId & "?"
            If logs > 0 Then msg &= Environment.NewLine & Environment.NewLine & "Its " & logs & " harvest log(s) will also be deleted."
            msg &= Environment.NewLine & "Tip: to keep history, set the status to ""Removed"" instead."
            If Not Theme.Confirm(msg) Then Return
            InventoryRepository.DeleteCascade(_selectedId)
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Theme.ShowError("The record could not be deleted.", ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

End Class
