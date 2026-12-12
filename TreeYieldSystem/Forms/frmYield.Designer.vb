<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmYield
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlForm = New System.Windows.Forms.Panel()
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.lblSelected = New System.Windows.Forms.Label()
        Me.pnlList = New System.Windows.Forms.Panel()
        Me.lblListTitle = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.cboFilterYear = New System.Windows.Forms.ComboBox()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.lblRecord = New System.Windows.Forms.Label()
        Me.cboRecord = New System.Windows.Forms.ComboBox()
        Me.lblRecordInfo = New System.Windows.Forms.Label()
        Me.lblYear = New System.Windows.Forms.Label()
        Me.nudYear = New System.Windows.Forms.NumericUpDown()
        Me.lblUnitPrice = New System.Windows.Forms.Label()
        Me.nudPrice = New System.Windows.Forms.NumericUpDown()
        Me.lblQty = New System.Windows.Forms.Label()
        Me.nudQty = New System.Windows.Forms.NumericUpDown()
        Me.btnEstimate = New System.Windows.Forms.Button()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblTotalValue = New System.Windows.Forms.Label()
        Me.lblYieldNote = New System.Windows.Forms.Label()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblRequired = New System.Windows.Forms.Label()
        Me.dgvYield = New System.Windows.Forms.DataGridView()
        Me.lblSummary = New System.Windows.Forms.Label()
        Me.errForm = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.nudYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvYield, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errForm, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlForm.SuspendLayout()
        Me.pnlList.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlForm
        '
        Me.pnlForm.Controls.Add(Me.lblFormTitle)
        Me.pnlForm.Controls.Add(Me.lblSelected)
        Me.pnlForm.Controls.Add(Me.lblRecord)
        Me.pnlForm.Controls.Add(Me.cboRecord)
        Me.pnlForm.Controls.Add(Me.lblRecordInfo)
        Me.pnlForm.Controls.Add(Me.lblYear)
        Me.pnlForm.Controls.Add(Me.nudYear)
        Me.pnlForm.Controls.Add(Me.lblUnitPrice)
        Me.pnlForm.Controls.Add(Me.nudPrice)
        Me.pnlForm.Controls.Add(Me.lblQty)
        Me.pnlForm.Controls.Add(Me.nudQty)
        Me.pnlForm.Controls.Add(Me.btnEstimate)
        Me.pnlForm.Controls.Add(Me.lblTotal)
        Me.pnlForm.Controls.Add(Me.lblTotalValue)
        Me.pnlForm.Controls.Add(Me.lblYieldNote)
        Me.pnlForm.Controls.Add(Me.btnAdd)
        Me.pnlForm.Controls.Add(Me.btnUpdate)
        Me.pnlForm.Controls.Add(Me.btnDelete)
        Me.pnlForm.Controls.Add(Me.btnClear)
        Me.pnlForm.Controls.Add(Me.lblRequired)
        Me.pnlForm.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlForm.Location = New System.Drawing.Point(24, 20)
        Me.pnlForm.Size = New System.Drawing.Size(430, 650)
        Me.pnlForm.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left, System.Windows.Forms.AnchorStyles)
        Me.pnlForm.Name = "pnlForm"
        Me.pnlForm.TabIndex = 0
        '
        'lblFormTitle
        '
        Me.lblFormTitle.AutoSize = True
        Me.lblFormTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblFormTitle.Location = New System.Drawing.Point(18, 16)
        Me.lblFormTitle.Text = "Harvest / Sales Log"
        Me.lblFormTitle.Name = "lblFormTitle"
        Me.lblFormTitle.TabIndex = 1
        '
        'lblSelected
        '
        Me.lblSelected.AutoSize = False
        Me.lblSelected.Size = New System.Drawing.Size(160, 20)
        Me.lblSelected.BackColor = System.Drawing.Color.Transparent
        Me.lblSelected.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSelected.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblSelected.Location = New System.Drawing.Point(250, 20)
        Me.lblSelected.Text = "New record"
        Me.lblSelected.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblSelected.Name = "lblSelected"
        Me.lblSelected.TabIndex = 2
        '
        'pnlList
        '
        Me.pnlList.Controls.Add(Me.lblListTitle)
        Me.pnlList.Controls.Add(Me.txtSearch)
        Me.pnlList.Controls.Add(Me.cboFilterYear)
        Me.pnlList.Controls.Add(Me.btnRefresh)
        Me.pnlList.Controls.Add(Me.dgvYield)
        Me.pnlList.Controls.Add(Me.lblSummary)
        Me.pnlList.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlList.Location = New System.Drawing.Point(470, 20)
        Me.pnlList.Size = New System.Drawing.Size(556, 650)
        Me.pnlList.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.pnlList.Name = "pnlList"
        Me.pnlList.TabIndex = 3
        '
        'lblListTitle
        '
        Me.lblListTitle.AutoSize = True
        Me.lblListTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblListTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblListTitle.Location = New System.Drawing.Point(18, 16)
        Me.lblListTitle.Text = "Production Tracking"
        Me.lblListTitle.Name = "lblListTitle"
        Me.lblListTitle.TabIndex = 4
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(20, 52)
        Me.txtSearch.Size = New System.Drawing.Size(250, 27)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.TabIndex = 5
        '
        'cboFilterYear
        '
        Me.cboFilterYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilterYear.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboFilterYear.FormattingEnabled = True
        Me.cboFilterYear.Location = New System.Drawing.Point(280, 52)
        Me.cboFilterYear.Size = New System.Drawing.Size(170, 27)
        Me.cboFilterYear.Name = "cboFilterYear"
        Me.cboFilterYear.TabIndex = 6
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnRefresh.FlatAppearance.BorderSize = 1
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnRefresh.Location = New System.Drawing.Point(460, 51)
        Me.btnRefresh.Size = New System.Drawing.Size(76, 29)
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        Me.btnRefresh.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.TabIndex = 7
        '
        'lblRecord
        '
        Me.lblRecord.AutoSize = True
        Me.lblRecord.BackColor = System.Drawing.Color.Transparent
        Me.lblRecord.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecord.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblRecord.Location = New System.Drawing.Point(20, 56)
        Me.lblRecord.Text = "Inventory Record (fruit-bearing) *"
        Me.lblRecord.Name = "lblRecord"
        Me.lblRecord.TabIndex = 8
        '
        'cboRecord
        '
        Me.cboRecord.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboRecord.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboRecord.FormattingEnabled = True
        Me.cboRecord.Location = New System.Drawing.Point(20, 78)
        Me.cboRecord.Size = New System.Drawing.Size(390, 27)
        Me.cboRecord.Name = "cboRecord"
        Me.cboRecord.TabIndex = 9
        '
        'lblRecordInfo
        '
        Me.lblRecordInfo.AutoSize = False
        Me.lblRecordInfo.Size = New System.Drawing.Size(390, 48)
        Me.lblRecordInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.lblRecordInfo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecordInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lblRecordInfo.Location = New System.Drawing.Point(20, 114)
        Me.lblRecordInfo.Text = "Choose the tree / batch that was harvested."
        Me.lblRecordInfo.Padding = New System.Windows.Forms.Padding(8, 5, 8, 5)
        Me.lblRecordInfo.Name = "lblRecordInfo"
        Me.lblRecordInfo.TabIndex = 10
        '
        'lblYear
        '
        Me.lblYear.AutoSize = True
        Me.lblYear.BackColor = System.Drawing.Color.Transparent
        Me.lblYear.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblYear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblYear.Location = New System.Drawing.Point(20, 176)
        Me.lblYear.Text = "Harvest Year *"
        Me.lblYear.Name = "lblYear"
        Me.lblYear.TabIndex = 11
        '
        'nudYear
        '
        Me.nudYear.DecimalPlaces = 0
        Me.nudYear.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudYear.Location = New System.Drawing.Point(20, 198)
        Me.nudYear.Maximum = New Decimal(New Integer() {2100, 0, 0, 0})
        Me.nudYear.Minimum = New Decimal(New Integer() {1990, 0, 0, 0})
        Me.nudYear.Size = New System.Drawing.Size(190, 27)
        Me.nudYear.ThousandsSeparator = False
        Me.nudYear.Value = New Decimal(New Integer() {2026, 0, 0, 0})
        Me.nudYear.Name = "nudYear"
        Me.nudYear.TabIndex = 12
        '
        'lblUnitPrice
        '
        Me.lblUnitPrice.AutoSize = True
        Me.lblUnitPrice.BackColor = System.Drawing.Color.Transparent
        Me.lblUnitPrice.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUnitPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblUnitPrice.Location = New System.Drawing.Point(220, 176)
        Me.lblUnitPrice.Text = "Unit Price (PHP) *"
        Me.lblUnitPrice.Name = "lblUnitPrice"
        Me.lblUnitPrice.TabIndex = 13
        '
        'nudPrice
        '
        Me.nudPrice.DecimalPlaces = 2
        Me.nudPrice.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudPrice.Location = New System.Drawing.Point(220, 198)
        Me.nudPrice.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.nudPrice.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudPrice.Size = New System.Drawing.Size(190, 27)
        Me.nudPrice.ThousandsSeparator = True
        Me.nudPrice.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudPrice.Name = "nudPrice"
        Me.nudPrice.TabIndex = 14
        '
        'lblQty
        '
        Me.lblQty.AutoSize = True
        Me.lblQty.BackColor = System.Drawing.Color.Transparent
        Me.lblQty.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblQty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblQty.Location = New System.Drawing.Point(20, 234)
        Me.lblQty.Text = "Yield Quantity *"
        Me.lblQty.Name = "lblQty"
        Me.lblQty.TabIndex = 15
        '
        'nudQty
        '
        Me.nudQty.DecimalPlaces = 1
        Me.nudQty.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudQty.Location = New System.Drawing.Point(20, 256)
        Me.nudQty.Maximum = New Decimal(New Integer() {10000000, 0, 0, 0})
        Me.nudQty.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudQty.Size = New System.Drawing.Size(190, 27)
        Me.nudQty.ThousandsSeparator = True
        Me.nudQty.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudQty.Name = "nudQty"
        Me.nudQty.TabIndex = 16
        '
        'btnEstimate
        '
        Me.btnEstimate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnEstimate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEstimate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnEstimate.FlatAppearance.BorderSize = 1
        Me.btnEstimate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEstimate.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEstimate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnEstimate.Location = New System.Drawing.Point(220, 255)
        Me.btnEstimate.Size = New System.Drawing.Size(190, 29)
        Me.btnEstimate.Text = "Use typical estimate"
        Me.btnEstimate.UseVisualStyleBackColor = False
        Me.btnEstimate.Name = "btnEstimate"
        Me.btnEstimate.TabIndex = 17
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.BackColor = System.Drawing.Color.Transparent
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblTotal.Location = New System.Drawing.Point(20, 292)
        Me.lblTotal.Text = "Total Revenue  (Yield Quantity x Unit Price)"
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.TabIndex = 18
        '
        'lblTotalValue
        '
        Me.lblTotalValue.AutoSize = False
        Me.lblTotalValue.Size = New System.Drawing.Size(390, 50)
        Me.lblTotalValue.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.lblTotalValue.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.lblTotalValue.Location = New System.Drawing.Point(20, 316)
        Me.lblTotalValue.Text = "0.00"
        Me.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblTotalValue.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.lblTotalValue.Name = "lblTotalValue"
        Me.lblTotalValue.TabIndex = 19
        '
        'lblYieldNote
        '
        Me.lblYieldNote.AutoSize = False
        Me.lblYieldNote.Size = New System.Drawing.Size(390, 40)
        Me.lblYieldNote.BackColor = System.Drawing.Color.Transparent
        Me.lblYieldNote.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblYieldNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblYieldNote.Location = New System.Drawing.Point(20, 380)
        Me.lblYieldNote.Text = "Yield quantity is the total harvested from the selected" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "record for that year (all trees in the batch)."
        Me.lblYieldNote.Name = "lblYieldNote"
        Me.lblYieldNote.TabIndex = 20
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnAdd.FlatAppearance.BorderSize = 1
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnAdd.Location = New System.Drawing.Point(20, 474)
        Me.btnAdd.Size = New System.Drawing.Size(190, 38)
        Me.btnAdd.Text = "Add New"
        Me.btnAdd.UseVisualStyleBackColor = False
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.TabIndex = 21
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(37, Byte), Integer))
        Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(37, Byte), Integer))
        Me.btnUpdate.FlatAppearance.BorderSize = 1
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnUpdate.Location = New System.Drawing.Point(220, 474)
        Me.btnUpdate.Size = New System.Drawing.Size(190, 38)
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.TabIndex = 22
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(198, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(198, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnDelete.FlatAppearance.BorderSize = 1
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDelete.Location = New System.Drawing.Point(20, 520)
        Me.btnDelete.Size = New System.Drawing.Size(190, 38)
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.TabIndex = 23
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnClear.FlatAppearance.BorderSize = 1
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnClear.Location = New System.Drawing.Point(220, 520)
        Me.btnClear.Size = New System.Drawing.Size(190, 38)
        Me.btnClear.Text = "Clear Form"
        Me.btnClear.UseVisualStyleBackColor = False
        Me.btnClear.Name = "btnClear"
        Me.btnClear.TabIndex = 24
        '
        'lblRequired
        '
        Me.lblRequired.AutoSize = True
        Me.lblRequired.BackColor = System.Drawing.Color.Transparent
        Me.lblRequired.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRequired.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblRequired.Location = New System.Drawing.Point(20, 570)
        Me.lblRequired.Text = "* required field"
        Me.lblRequired.Name = "lblRequired"
        Me.lblRequired.TabIndex = 25
        '
        'dgvYield
        '
        Me.dgvYield.AllowUserToAddRows = False
        Me.dgvYield.AllowUserToDeleteRows = False
        Me.dgvYield.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.dgvYield.BackgroundColor = System.Drawing.Color.White
        Me.dgvYield.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvYield.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvYield.Location = New System.Drawing.Point(20, 92)
        Me.dgvYield.MultiSelect = False
        Me.dgvYield.ReadOnly = True
        Me.dgvYield.RowHeadersVisible = False
        Me.dgvYield.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvYield.Size = New System.Drawing.Size(516, 500)
        Me.dgvYield.Name = "dgvYield"
        Me.dgvYield.TabIndex = 26
        '
        'lblSummary
        '
        Me.lblSummary.AutoSize = False
        Me.lblSummary.Size = New System.Drawing.Size(516, 36)
        Me.lblSummary.BackColor = System.Drawing.Color.Transparent
        Me.lblSummary.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSummary.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lblSummary.Location = New System.Drawing.Point(20, 604)
        Me.lblSummary.Text = ""
        Me.lblSummary.Anchor = CType(System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.lblSummary.Name = "lblSummary"
        Me.lblSummary.TabIndex = 27
        '
        'errForm
        '
        Me.errForm.ContainerControl = Me
        '
        'frmYield
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1050, 690)
        Me.Controls.Add(Me.pnlForm)
        Me.Controls.Add(Me.pnlList)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmYield"
        Me.Text = "Yield and Sales"
        CType(Me.nudYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudPrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvYield, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.errForm, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlList.ResumeLayout(False)
        Me.pnlList.PerformLayout()
        Me.pnlForm.ResumeLayout(False)
        Me.pnlForm.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlForm As System.Windows.Forms.Panel
    Friend WithEvents lblFormTitle As System.Windows.Forms.Label
    Friend WithEvents lblSelected As System.Windows.Forms.Label
    Friend WithEvents pnlList As System.Windows.Forms.Panel
    Friend WithEvents lblListTitle As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents cboFilterYear As System.Windows.Forms.ComboBox
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents lblRecord As System.Windows.Forms.Label
    Friend WithEvents cboRecord As System.Windows.Forms.ComboBox
    Friend WithEvents lblRecordInfo As System.Windows.Forms.Label
    Friend WithEvents lblYear As System.Windows.Forms.Label
    Friend WithEvents nudYear As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblUnitPrice As System.Windows.Forms.Label
    Friend WithEvents nudPrice As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblQty As System.Windows.Forms.Label
    Friend WithEvents nudQty As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnEstimate As System.Windows.Forms.Button
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents lblTotalValue As System.Windows.Forms.Label
    Friend WithEvents lblYieldNote As System.Windows.Forms.Label
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents lblRequired As System.Windows.Forms.Label
    Friend WithEvents dgvYield As System.Windows.Forms.DataGridView
    Friend WithEvents lblSummary As System.Windows.Forms.Label
    Friend WithEvents errForm As System.Windows.Forms.ErrorProvider
End Class
