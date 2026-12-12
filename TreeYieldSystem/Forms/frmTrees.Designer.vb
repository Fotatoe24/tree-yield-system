<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrees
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
        Me.cboFilter = New System.Windows.Forms.ComboBox()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblScientific = New System.Windows.Forms.Label()
        Me.txtScientific = New System.Windows.Forms.TextBox()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.cboCategory = New System.Windows.Forms.ComboBox()
        Me.lblUse = New System.Windows.Forms.Label()
        Me.cboUse = New System.Windows.Forms.ComboBox()
        Me.lblLifespan = New System.Windows.Forms.Label()
        Me.nudLifespan = New System.Windows.Forms.NumericUpDown()
        Me.lblHeight = New System.Windows.Forms.Label()
        Me.nudHeight = New System.Windows.Forms.NumericUpDown()
        Me.lblSeason = New System.Windows.Forms.Label()
        Me.cboSeason = New System.Windows.Forms.ComboBox()
        Me.lblUnit = New System.Windows.Forms.Label()
        Me.cboUnit = New System.Windows.Forms.ComboBox()
        Me.lblMinYield = New System.Windows.Forms.Label()
        Me.nudMinYield = New System.Windows.Forms.NumericUpDown()
        Me.lblTypYield = New System.Windows.Forms.Label()
        Me.nudTypYield = New System.Windows.Forms.NumericUpDown()
        Me.lblMaxYield = New System.Windows.Forms.Label()
        Me.nudMaxYield = New System.Windows.Forms.NumericUpDown()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.nudPrice = New System.Windows.Forms.NumericUpDown()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblRequired = New System.Windows.Forms.Label()
        Me.dgvTrees = New System.Windows.Forms.DataGridView()
        Me.lblCount = New System.Windows.Forms.Label()
        Me.errForm = New System.Windows.Forms.ErrorProvider(Me.components)
        CType(Me.nudLifespan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudHeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudMinYield, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudTypYield, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudMaxYield, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvTrees, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.errForm, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlForm.SuspendLayout()
        Me.pnlList.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlForm
        '
        Me.pnlForm.Controls.Add(Me.lblFormTitle)
        Me.pnlForm.Controls.Add(Me.lblSelected)
        Me.pnlForm.Controls.Add(Me.lblName)
        Me.pnlForm.Controls.Add(Me.txtName)
        Me.pnlForm.Controls.Add(Me.lblScientific)
        Me.pnlForm.Controls.Add(Me.txtScientific)
        Me.pnlForm.Controls.Add(Me.lblCategory)
        Me.pnlForm.Controls.Add(Me.cboCategory)
        Me.pnlForm.Controls.Add(Me.lblUse)
        Me.pnlForm.Controls.Add(Me.cboUse)
        Me.pnlForm.Controls.Add(Me.lblLifespan)
        Me.pnlForm.Controls.Add(Me.nudLifespan)
        Me.pnlForm.Controls.Add(Me.lblHeight)
        Me.pnlForm.Controls.Add(Me.nudHeight)
        Me.pnlForm.Controls.Add(Me.lblSeason)
        Me.pnlForm.Controls.Add(Me.cboSeason)
        Me.pnlForm.Controls.Add(Me.lblUnit)
        Me.pnlForm.Controls.Add(Me.cboUnit)
        Me.pnlForm.Controls.Add(Me.lblMinYield)
        Me.pnlForm.Controls.Add(Me.nudMinYield)
        Me.pnlForm.Controls.Add(Me.lblTypYield)
        Me.pnlForm.Controls.Add(Me.nudTypYield)
        Me.pnlForm.Controls.Add(Me.lblMaxYield)
        Me.pnlForm.Controls.Add(Me.nudMaxYield)
        Me.pnlForm.Controls.Add(Me.lblPrice)
        Me.pnlForm.Controls.Add(Me.nudPrice)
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
        Me.lblFormTitle.Text = "Species Details"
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
        Me.pnlList.Controls.Add(Me.cboFilter)
        Me.pnlList.Controls.Add(Me.btnRefresh)
        Me.pnlList.Controls.Add(Me.dgvTrees)
        Me.pnlList.Controls.Add(Me.lblCount)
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
        Me.lblListTitle.Text = "Species Directory"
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
        'cboFilter
        '
        Me.cboFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFilter.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboFilter.FormattingEnabled = True
        Me.cboFilter.Location = New System.Drawing.Point(280, 52)
        Me.cboFilter.Size = New System.Drawing.Size(170, 27)
        Me.cboFilter.Name = "cboFilter"
        Me.cboFilter.TabIndex = 6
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
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.BackColor = System.Drawing.Color.Transparent
        Me.lblName.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblName.Location = New System.Drawing.Point(20, 56)
        Me.lblName.Text = "Common Name *"
        Me.lblName.Name = "lblName"
        Me.lblName.TabIndex = 8
        '
        'txtName
        '
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(20, 78)
        Me.txtName.Size = New System.Drawing.Size(390, 27)
        Me.txtName.Name = "txtName"
        Me.txtName.TabIndex = 9
        '
        'lblScientific
        '
        Me.lblScientific.AutoSize = True
        Me.lblScientific.BackColor = System.Drawing.Color.Transparent
        Me.lblScientific.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblScientific.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblScientific.Location = New System.Drawing.Point(20, 114)
        Me.lblScientific.Text = "Scientific Name"
        Me.lblScientific.Name = "lblScientific"
        Me.lblScientific.TabIndex = 10
        '
        'txtScientific
        '
        Me.txtScientific.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtScientific.Location = New System.Drawing.Point(20, 136)
        Me.txtScientific.Size = New System.Drawing.Size(390, 27)
        Me.txtScientific.Name = "txtScientific"
        Me.txtScientific.TabIndex = 11
        '
        'lblCategory
        '
        Me.lblCategory.AutoSize = True
        Me.lblCategory.BackColor = System.Drawing.Color.Transparent
        Me.lblCategory.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblCategory.Location = New System.Drawing.Point(20, 172)
        Me.lblCategory.Text = "Category *"
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.TabIndex = 12
        '
        'cboCategory
        '
        Me.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCategory.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCategory.FormattingEnabled = True
        Me.cboCategory.Location = New System.Drawing.Point(20, 194)
        Me.cboCategory.Size = New System.Drawing.Size(190, 27)
        Me.cboCategory.Name = "cboCategory"
        Me.cboCategory.TabIndex = 13
        '
        'lblUse
        '
        Me.lblUse.AutoSize = True
        Me.lblUse.BackColor = System.Drawing.Color.Transparent
        Me.lblUse.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUse.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblUse.Location = New System.Drawing.Point(220, 172)
        Me.lblUse.Text = "Primary Use"
        Me.lblUse.Name = "lblUse"
        Me.lblUse.TabIndex = 14
        '
        'cboUse
        '
        Me.cboUse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        Me.cboUse.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboUse.FormattingEnabled = True
        Me.cboUse.Location = New System.Drawing.Point(220, 194)
        Me.cboUse.Size = New System.Drawing.Size(190, 27)
        Me.cboUse.Name = "cboUse"
        Me.cboUse.TabIndex = 15
        '
        'lblLifespan
        '
        Me.lblLifespan.AutoSize = True
        Me.lblLifespan.BackColor = System.Drawing.Color.Transparent
        Me.lblLifespan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLifespan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblLifespan.Location = New System.Drawing.Point(20, 230)
        Me.lblLifespan.Text = "Avg. Lifespan (years) *"
        Me.lblLifespan.Name = "lblLifespan"
        Me.lblLifespan.TabIndex = 16
        '
        'nudLifespan
        '
        Me.nudLifespan.DecimalPlaces = 0
        Me.nudLifespan.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudLifespan.Location = New System.Drawing.Point(20, 252)
        Me.nudLifespan.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.nudLifespan.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudLifespan.Size = New System.Drawing.Size(190, 27)
        Me.nudLifespan.ThousandsSeparator = True
        Me.nudLifespan.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudLifespan.Name = "nudLifespan"
        Me.nudLifespan.TabIndex = 17
        '
        'lblHeight
        '
        Me.lblHeight.AutoSize = True
        Me.lblHeight.BackColor = System.Drawing.Color.Transparent
        Me.lblHeight.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeight.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblHeight.Location = New System.Drawing.Point(220, 230)
        Me.lblHeight.Text = "Max Height (m) *"
        Me.lblHeight.Name = "lblHeight"
        Me.lblHeight.TabIndex = 18
        '
        'nudHeight
        '
        Me.nudHeight.DecimalPlaces = 1
        Me.nudHeight.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudHeight.Increment = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.nudHeight.Location = New System.Drawing.Point(220, 252)
        Me.nudHeight.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
        Me.nudHeight.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudHeight.Size = New System.Drawing.Size(190, 27)
        Me.nudHeight.ThousandsSeparator = True
        Me.nudHeight.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudHeight.Name = "nudHeight"
        Me.nudHeight.TabIndex = 19
        '
        'lblSeason
        '
        Me.lblSeason.AutoSize = True
        Me.lblSeason.BackColor = System.Drawing.Color.Transparent
        Me.lblSeason.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSeason.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblSeason.Location = New System.Drawing.Point(20, 288)
        Me.lblSeason.Text = "Harvest Season"
        Me.lblSeason.Name = "lblSeason"
        Me.lblSeason.TabIndex = 20
        '
        'cboSeason
        '
        Me.cboSeason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        Me.cboSeason.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSeason.FormattingEnabled = True
        Me.cboSeason.Location = New System.Drawing.Point(20, 310)
        Me.cboSeason.Size = New System.Drawing.Size(190, 27)
        Me.cboSeason.Name = "cboSeason"
        Me.cboSeason.TabIndex = 21
        '
        'lblUnit
        '
        Me.lblUnit.AutoSize = True
        Me.lblUnit.BackColor = System.Drawing.Color.Transparent
        Me.lblUnit.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblUnit.Location = New System.Drawing.Point(220, 288)
        Me.lblUnit.Text = "Yield Unit"
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.TabIndex = 22
        '
        'cboUnit
        '
        Me.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown
        Me.cboUnit.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboUnit.FormattingEnabled = True
        Me.cboUnit.Location = New System.Drawing.Point(220, 310)
        Me.cboUnit.Size = New System.Drawing.Size(190, 27)
        Me.cboUnit.Name = "cboUnit"
        Me.cboUnit.TabIndex = 23
        '
        'lblMinYield
        '
        Me.lblMinYield.AutoSize = True
        Me.lblMinYield.BackColor = System.Drawing.Color.Transparent
        Me.lblMinYield.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMinYield.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblMinYield.Location = New System.Drawing.Point(20, 346)
        Me.lblMinYield.Text = "Min Yield / Tree"
        Me.lblMinYield.Name = "lblMinYield"
        Me.lblMinYield.TabIndex = 24
        '
        'nudMinYield
        '
        Me.nudMinYield.DecimalPlaces = 1
        Me.nudMinYield.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudMinYield.Location = New System.Drawing.Point(20, 368)
        Me.nudMinYield.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.nudMinYield.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudMinYield.Size = New System.Drawing.Size(190, 27)
        Me.nudMinYield.ThousandsSeparator = True
        Me.nudMinYield.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudMinYield.Name = "nudMinYield"
        Me.nudMinYield.TabIndex = 25
        '
        'lblTypYield
        '
        Me.lblTypYield.AutoSize = True
        Me.lblTypYield.BackColor = System.Drawing.Color.Transparent
        Me.lblTypYield.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTypYield.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblTypYield.Location = New System.Drawing.Point(220, 346)
        Me.lblTypYield.Text = "Typical Yield / Tree"
        Me.lblTypYield.Name = "lblTypYield"
        Me.lblTypYield.TabIndex = 26
        '
        'nudTypYield
        '
        Me.nudTypYield.DecimalPlaces = 1
        Me.nudTypYield.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudTypYield.Location = New System.Drawing.Point(220, 368)
        Me.nudTypYield.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.nudTypYield.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudTypYield.Size = New System.Drawing.Size(190, 27)
        Me.nudTypYield.ThousandsSeparator = True
        Me.nudTypYield.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudTypYield.Name = "nudTypYield"
        Me.nudTypYield.TabIndex = 27
        '
        'lblMaxYield
        '
        Me.lblMaxYield.AutoSize = True
        Me.lblMaxYield.BackColor = System.Drawing.Color.Transparent
        Me.lblMaxYield.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaxYield.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblMaxYield.Location = New System.Drawing.Point(20, 404)
        Me.lblMaxYield.Text = "Max Yield / Tree"
        Me.lblMaxYield.Name = "lblMaxYield"
        Me.lblMaxYield.TabIndex = 28
        '
        'nudMaxYield
        '
        Me.nudMaxYield.DecimalPlaces = 1
        Me.nudMaxYield.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudMaxYield.Location = New System.Drawing.Point(20, 426)
        Me.nudMaxYield.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.nudMaxYield.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudMaxYield.Size = New System.Drawing.Size(190, 27)
        Me.nudMaxYield.ThousandsSeparator = True
        Me.nudMaxYield.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudMaxYield.Name = "nudMaxYield"
        Me.nudMaxYield.TabIndex = 29
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.BackColor = System.Drawing.Color.Transparent
        Me.lblPrice.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblPrice.Location = New System.Drawing.Point(220, 404)
        Me.lblPrice.Text = "Unit Price (PHP)"
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.TabIndex = 30
        '
        'nudPrice
        '
        Me.nudPrice.DecimalPlaces = 2
        Me.nudPrice.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudPrice.Location = New System.Drawing.Point(220, 426)
        Me.nudPrice.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.nudPrice.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudPrice.Size = New System.Drawing.Size(190, 27)
        Me.nudPrice.ThousandsSeparator = True
        Me.nudPrice.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudPrice.Name = "nudPrice"
        Me.nudPrice.TabIndex = 31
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
        Me.btnAdd.TabIndex = 32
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
        Me.btnUpdate.TabIndex = 33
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
        Me.btnDelete.TabIndex = 34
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
        Me.btnClear.TabIndex = 35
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
        Me.lblRequired.TabIndex = 36
        '
        'dgvTrees
        '
        Me.dgvTrees.AllowUserToAddRows = False
        Me.dgvTrees.AllowUserToDeleteRows = False
        Me.dgvTrees.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.dgvTrees.BackgroundColor = System.Drawing.Color.White
        Me.dgvTrees.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvTrees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvTrees.Location = New System.Drawing.Point(20, 92)
        Me.dgvTrees.MultiSelect = False
        Me.dgvTrees.ReadOnly = True
        Me.dgvTrees.RowHeadersVisible = False
        Me.dgvTrees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTrees.Size = New System.Drawing.Size(516, 520)
        Me.dgvTrees.Name = "dgvTrees"
        Me.dgvTrees.TabIndex = 37
        '
        'lblCount
        '
        Me.lblCount.AutoSize = True
        Me.lblCount.BackColor = System.Drawing.Color.Transparent
        Me.lblCount.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCount.Location = New System.Drawing.Point(20, 620)
        Me.lblCount.Text = "0 records"
        Me.lblCount.Anchor = CType(System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left, System.Windows.Forms.AnchorStyles)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.TabIndex = 38
        '
        'errForm
        '
        Me.errForm.ContainerControl = Me
        '
        'frmTrees
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1050, 690)
        Me.Controls.Add(Me.pnlForm)
        Me.Controls.Add(Me.pnlList)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmTrees"
        Me.Text = "Tree Species"
        CType(Me.nudLifespan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudHeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudMinYield, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudTypYield, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudMaxYield, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudPrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvTrees, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents cboFilter As System.Windows.Forms.ComboBox
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents lblScientific As System.Windows.Forms.Label
    Friend WithEvents txtScientific As System.Windows.Forms.TextBox
    Friend WithEvents lblCategory As System.Windows.Forms.Label
    Friend WithEvents cboCategory As System.Windows.Forms.ComboBox
    Friend WithEvents lblUse As System.Windows.Forms.Label
    Friend WithEvents cboUse As System.Windows.Forms.ComboBox
    Friend WithEvents lblLifespan As System.Windows.Forms.Label
    Friend WithEvents nudLifespan As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblHeight As System.Windows.Forms.Label
    Friend WithEvents nudHeight As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblSeason As System.Windows.Forms.Label
    Friend WithEvents cboSeason As System.Windows.Forms.ComboBox
    Friend WithEvents lblUnit As System.Windows.Forms.Label
    Friend WithEvents cboUnit As System.Windows.Forms.ComboBox
    Friend WithEvents lblMinYield As System.Windows.Forms.Label
    Friend WithEvents nudMinYield As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblTypYield As System.Windows.Forms.Label
    Friend WithEvents nudTypYield As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblMaxYield As System.Windows.Forms.Label
    Friend WithEvents nudMaxYield As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblPrice As System.Windows.Forms.Label
    Friend WithEvents nudPrice As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnAdd As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents lblRequired As System.Windows.Forms.Label
    Friend WithEvents dgvTrees As System.Windows.Forms.DataGridView
    Friend WithEvents lblCount As System.Windows.Forms.Label
    Friend WithEvents errForm As System.Windows.Forms.ErrorProvider
End Class
