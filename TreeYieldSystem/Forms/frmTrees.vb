''' <summary>Tree Species module - CRUD for the Trees (master species directory) table.</summary>
Public Class frmTrees

    Private _table As DataTable
    Private _selectedId As Integer = 0   ' 0 = no record selected (new record)
    Private _loading As Boolean

    Private Sub frmTrees_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.StyleGrid(dgvTrees)
        Theme.SetPlaceholder(txtSearch, "Search species...")
        cboCategory.Items.AddRange(Categories.All)
        cboUse.Items.AddRange({"Fruit", "Timber", "Pulp/Wood", "Ornamental", "Shade", "Medicinal"})
        cboSeason.Items.AddRange({"Summer", "Rainy Season", "Dry Season", "Year-round", "N/A"})
        cboUnit.Items.AddRange({"kg", "nuts", "pcs", "bunch"})
        cboFilter.Items.AddRange({"All Categories", Categories.Fruit, Categories.NonFruit})
        cboFilter.SelectedIndex = 0
        btnDelete.Enabled = False
        If Not Session.IsAdmin Then
            btnDelete.Text = "Delete (Admin only)"
        End If
        ClearForm()
        LoadGrid()
    End Sub

    ' ------------------------------------------------------------ grid
    Private Sub LoadGrid()
        Try
            _table = TreeRepository.GetTable()
            dgvTrees.DataSource = _table.DefaultView
            GridHelper.SetColumns(dgvTrees, "tree_id=ID", "common_name=Species", "category=Category",
                                  "lifespan_years=Lifespan (yrs)", "max_height_meters=Max Height (m)",
                                  "harvest_season=Season", "typical_yield=Typical Yield|#,##0.#",
                                  "yield_unit=Unit", "unit_price=Price|N2")
            dgvTrees.Columns("tree_id").FillWeight = 40
            ApplyFilter()
        Catch ex As Exception
            Theme.ShowError("Could not load the species list.", ex)
        End Try
    End Sub

    Private Sub ApplyFilter()
        If _table Is Nothing Then Return
        Dim cat As String = ""
        If cboFilter.SelectedIndex > 0 Then cat = "category = '" & cboFilter.Text & "'"
        _table.DefaultView.RowFilter = GridHelper.CombineFilters(
            cat, GridHelper.SearchFilter(txtSearch.Text, "common_name", "scientific_name", "harvest_season", "primary_use"))
        lblCount.Text = _table.DefaultView.Count & " of " & _table.Rows.Count & " species"
        dgvTrees.ClearSelection()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplyFilter()
    End Sub

    Private Sub cboFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilter.SelectedIndexChanged
        ApplyFilter()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        cboFilter.SelectedIndex = 0
        ClearForm()
        LoadGrid()
    End Sub

    Private Sub dgvTrees_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTrees.CellClick
        If e.RowIndex < 0 Then Return
        Dim view As DataRowView = TryCast(dgvTrees.Rows(e.RowIndex).DataBoundItem, DataRowView)
        If view Is Nothing Then Return
        ShowSpecies(SpeciesInfo.FromRow(view.Row))
    End Sub

    ' ------------------------------------------------------------ form <-> object
    Private Sub ShowSpecies(s As SpeciesInfo)
        _loading = True
        errForm.Clear()
        _selectedId = s.TreeId
        txtName.Text = s.CommonName
        txtScientific.Text = s.ScientificName
        cboCategory.SelectedItem = s.Category
        cboUse.Text = s.PrimaryUse
        nudLifespan.Value = Clamp(nudLifespan, s.LifespanYears)
        nudHeight.Value = Clamp(nudHeight, s.MaxHeightMeters)
        cboSeason.Text = s.HarvestSeason
        cboUnit.Text = s.YieldUnit
        nudMinYield.Value = Clamp(nudMinYield, s.MinYield)
        nudTypYield.Value = Clamp(nudTypYield, s.TypicalYield)
        nudMaxYield.Value = Clamp(nudMaxYield, s.MaxYield)
        nudPrice.Value = Clamp(nudPrice, s.UnitPrice)
        _loading = False
        UpdateCategoryState()
        lblSelected.Text = "Editing ID " & s.TreeId
        btnUpdate.Enabled = True
        btnDelete.Enabled = Session.IsAdmin
    End Sub

    Private Function ReadForm() As SpeciesInfo
        Dim fruit As Boolean = cboCategory.Text = Categories.Fruit
        Return New SpeciesInfo With {
            .TreeId = _selectedId,
            .CommonName = txtName.Text.Trim(),
            .ScientificName = txtScientific.Text.Trim(),
            .Category = cboCategory.Text,
            .LifespanYears = CInt(nudLifespan.Value),
            .MaxHeightMeters = CDbl(nudHeight.Value),
            .HarvestSeason = If(fruit, cboSeason.Text.Trim(), "N/A"),
            .PrimaryUse = cboUse.Text.Trim(),
            .YieldUnit = If(fruit, cboUnit.Text.Trim(), ""),
            .MinYield = If(fruit, CDbl(nudMinYield.Value), 0),
            .TypicalYield = If(fruit, CDbl(nudTypYield.Value), 0),
            .MaxYield = If(fruit, CDbl(nudMaxYield.Value), 0),
            .UnitPrice = If(fruit, nudPrice.Value, 0D)}
    End Function

    Private Sub ClearForm()
        _loading = True
        errForm.Clear()
        _selectedId = 0
        txtName.Clear()
        txtScientific.Clear()
        cboCategory.SelectedIndex = 0
        cboUse.Text = "Fruit"
        nudLifespan.Value = 50
        nudHeight.Value = 10
        cboSeason.Text = "Summer"
        cboUnit.Text = "kg"
        nudMinYield.Value = 0
        nudTypYield.Value = 0
        nudMaxYield.Value = 0
        nudPrice.Value = 0
        _loading = False
        UpdateCategoryState()
        lblSelected.Text = "New record"
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
        dgvTrees.ClearSelection()
        txtName.Focus()
    End Sub

    ''' <summary>Non-fruit-bearing trees have no yield / price, so those inputs are disabled.</summary>
    Private Sub UpdateCategoryState()
        Dim fruit As Boolean = cboCategory.Text = Categories.Fruit
        For Each c As Control In New Control() {cboSeason, cboUnit, nudMinYield, nudTypYield, nudMaxYield, nudPrice}
            c.Enabled = fruit
        Next
        If Not fruit AndAlso Not _loading Then
            cboSeason.Text = "N/A"
            cboUnit.Text = ""
            If cboUse.Text = "Fruit" Then cboUse.Text = "Timber"
        ElseIf fruit AndAlso Not _loading AndAlso cboSeason.Text = "N/A" Then
            cboSeason.Text = "Summer"
            cboUnit.Text = "kg"
            cboUse.Text = "Fruit"
        End If
    End Sub

    Private Sub cboCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCategory.SelectedIndexChanged
        UpdateCategoryState()
    End Sub

    ' ------------------------------------------------------------ validation
    Private Function ValidateForm() As Boolean
        errForm.Clear()
        Dim ok As Boolean = True
        If txtName.Text.Trim() = "" Then
            errForm.SetError(txtName, "Common name is required.") : ok = False
        ElseIf TreeRepository.NameExists(txtName.Text, _selectedId) Then
            errForm.SetError(txtName, "This species already exists.") : ok = False
        End If
        If cboCategory.SelectedIndex < 0 Then
            errForm.SetError(cboCategory, "Choose a category.") : ok = False
        End If
        If cboCategory.Text = Categories.Fruit Then
            If cboUnit.Text.Trim() = "" Then errForm.SetError(cboUnit, "Yield unit is required for fruit-bearing trees.") : ok = False
            If nudTypYield.Value <= 0 Then errForm.SetError(nudTypYield, "Typical yield must be greater than 0.") : ok = False
            If nudMinYield.Value > nudTypYield.Value Then errForm.SetError(nudMinYield, "Min yield cannot exceed typical yield.") : ok = False
            If nudMaxYield.Value < nudTypYield.Value Then errForm.SetError(nudMaxYield, "Max yield cannot be below typical yield.") : ok = False
            If nudPrice.Value <= 0 Then errForm.SetError(nudPrice, "Unit price must be greater than 0.") : ok = False
        End If
        If Not ok Then Theme.ShowWarning("Please correct the highlighted fields.")
        Return ok
    End Function

    ' ------------------------------------------------------------ buttons
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        _selectedId = 0
        If Not ValidateForm() Then Return
        Try
            Dim newId As Integer = TreeRepository.Insert(ReadForm())
            Theme.ShowInfo("Species saved (ID " & newId & ").")
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Theme.ShowError("The species could not be saved.", ex)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If _selectedId = 0 Then Theme.ShowWarning("Select a species from the list first.") : Return
        If Not ValidateForm() Then Return
        Try
            TreeRepository.Update(ReadForm())
            Theme.ShowInfo("Species updated.")
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Theme.ShowError("The species could not be updated.", ex)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If _selectedId = 0 Then Return
        If Not Session.IsAdmin Then Theme.ShowWarning("Only an Admin account can delete records.") : Return
        Try
            Dim records, logs As Integer
            TreeRepository.CountDependents(_selectedId, records, logs)
            Dim msg As String = "Delete """ & txtName.Text & """?"
            If records > 0 Then
                msg &= Environment.NewLine & Environment.NewLine & "This will also delete " & records &
                       " inventory record(s) and " & logs & " harvest log(s) linked to it."
            End If
            If Not Theme.Confirm(msg) Then Return
            TreeRepository.DeleteCascade(_selectedId)
            ClearForm()
            LoadGrid()
        Catch ex As Exception
            Theme.ShowError("The species could not be deleted.", ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Shared Function Clamp(box As NumericUpDown, value As Double) As Decimal
        Return Math.Min(box.Maximum, Math.Max(box.Minimum, CDec(value)))
    End Function

    Private Shared Function Clamp(box As NumericUpDown, value As Decimal) As Decimal
        Return Math.Min(box.Maximum, Math.Max(box.Minimum, value))
    End Function

End Class
