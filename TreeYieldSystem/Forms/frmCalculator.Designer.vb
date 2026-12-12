<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCalculator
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
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.lblCalcTitle = New System.Windows.Forms.Label()
        Me.lblCalcSub = New System.Windows.Forms.Label()
        Me.btnAll = New System.Windows.Forms.Button()
        Me.btnFruit = New System.Windows.Forms.Button()
        Me.btnNonFruit = New System.Windows.Forms.Button()
        Me.pnlInputs = New System.Windows.Forms.Panel()
        Me.lblSpecies = New System.Windows.Forms.Label()
        Me.cboSpecies = New System.Windows.Forms.ComboBox()
        Me.lblTreeCount = New System.Windows.Forms.Label()
        Me.trkCount = New System.Windows.Forms.TrackBar()
        Me.nudCount = New System.Windows.Forms.NumericUpDown()
        Me.lblScenario = New System.Windows.Forms.Label()
        Me.rdoLow = New System.Windows.Forms.RadioButton()
        Me.rdoTypical = New System.Windows.Forms.RadioButton()
        Me.rdoHigh = New System.Windows.Forms.RadioButton()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.nudPrice = New System.Windows.Forms.NumericUpDown()
        Me.lblYears = New System.Windows.Forms.Label()
        Me.nudYears = New System.Windows.Forms.NumericUpDown()
        Me.btnUseInventory = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.pnlRes1 = New System.Windows.Forms.Panel()
        Me.lblRes1Title = New System.Windows.Forms.Label()
        Me.lblRes1Value = New System.Windows.Forms.Label()
        Me.pnlRes2 = New System.Windows.Forms.Panel()
        Me.lblRes2Title = New System.Windows.Forms.Label()
        Me.lblRes2Value = New System.Windows.Forms.Label()
        Me.pnlRes3 = New System.Windows.Forms.Panel()
        Me.lblRes3Title = New System.Windows.Forms.Label()
        Me.lblRes3Value = New System.Windows.Forms.Label()
        Me.pnlRes4 = New System.Windows.Forms.Panel()
        Me.lblRes4Title = New System.Windows.Forms.Label()
        Me.lblRes4Value = New System.Windows.Forms.Label()
        Me.chtProjection = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlInfo = New System.Windows.Forms.Panel()
        Me.lblInfoTitle = New System.Windows.Forms.Label()
        Me.lblInfoBody = New System.Windows.Forms.Label()
        CType(Me.trkCount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudCount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudYears, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chtProjection, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlInputs.SuspendLayout()
        Me.pnlRes1.SuspendLayout()
        Me.pnlRes2.SuspendLayout()
        Me.pnlRes3.SuspendLayout()
        Me.pnlRes4.SuspendLayout()
        Me.pnlInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblCalcTitle
        '
        Me.lblCalcTitle.AutoSize = True
        Me.lblCalcTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblCalcTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCalcTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblCalcTitle.Location = New System.Drawing.Point(22, 14)
        Me.lblCalcTitle.UseMnemonic = False
        Me.lblCalcTitle.Text = "Tree Yield & Revenue Calculator"
        Me.lblCalcTitle.Name = "lblCalcTitle"
        Me.lblCalcTitle.TabIndex = 0
        '
        'lblCalcSub
        '
        Me.lblCalcSub.AutoSize = True
        Me.lblCalcSub.BackColor = System.Drawing.Color.Transparent
        Me.lblCalcSub.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCalcSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCalcSub.Location = New System.Drawing.Point(25, 46)
        Me.lblCalcSub.Text = "Explore tree species data, filter categories, and project annual yields and estimated PHP gross sales."
        Me.lblCalcSub.Name = "lblCalcSub"
        Me.lblCalcSub.TabIndex = 1
        '
        'btnAll
        '
        Me.btnAll.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnAll.FlatAppearance.BorderSize = 1
        Me.btnAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAll.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAll.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnAll.Location = New System.Drawing.Point(24, 78)
        Me.btnAll.Size = New System.Drawing.Size(120, 32)
        Me.btnAll.Text = "All Species"
        Me.btnAll.UseVisualStyleBackColor = False
        Me.btnAll.Name = "btnAll"
        Me.btnAll.TabIndex = 2
        '
        'btnFruit
        '
        Me.btnFruit.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnFruit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFruit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnFruit.FlatAppearance.BorderSize = 1
        Me.btnFruit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFruit.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFruit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnFruit.Location = New System.Drawing.Point(150, 78)
        Me.btnFruit.Size = New System.Drawing.Size(130, 32)
        Me.btnFruit.Text = "Fruit-Bearing"
        Me.btnFruit.UseVisualStyleBackColor = False
        Me.btnFruit.Name = "btnFruit"
        Me.btnFruit.TabIndex = 3
        '
        'btnNonFruit
        '
        Me.btnNonFruit.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNonFruit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNonFruit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnNonFruit.FlatAppearance.BorderSize = 1
        Me.btnNonFruit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNonFruit.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNonFruit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnNonFruit.Location = New System.Drawing.Point(286, 78)
        Me.btnNonFruit.Size = New System.Drawing.Size(160, 32)
        Me.btnNonFruit.Text = "Non-Fruit-Bearing"
        Me.btnNonFruit.UseVisualStyleBackColor = False
        Me.btnNonFruit.Name = "btnNonFruit"
        Me.btnNonFruit.TabIndex = 4
        '
        'pnlInputs
        '
        Me.pnlInputs.Controls.Add(Me.lblSpecies)
        Me.pnlInputs.Controls.Add(Me.cboSpecies)
        Me.pnlInputs.Controls.Add(Me.lblTreeCount)
        Me.pnlInputs.Controls.Add(Me.trkCount)
        Me.pnlInputs.Controls.Add(Me.nudCount)
        Me.pnlInputs.Controls.Add(Me.lblScenario)
        Me.pnlInputs.Controls.Add(Me.rdoLow)
        Me.pnlInputs.Controls.Add(Me.rdoTypical)
        Me.pnlInputs.Controls.Add(Me.rdoHigh)
        Me.pnlInputs.Controls.Add(Me.lblPrice)
        Me.pnlInputs.Controls.Add(Me.nudPrice)
        Me.pnlInputs.Controls.Add(Me.lblYears)
        Me.pnlInputs.Controls.Add(Me.nudYears)
        Me.pnlInputs.Controls.Add(Me.btnUseInventory)
        Me.pnlInputs.Controls.Add(Me.btnReset)
        Me.pnlInputs.Controls.Add(Me.pnlRes1)
        Me.pnlInputs.Controls.Add(Me.pnlRes2)
        Me.pnlInputs.Controls.Add(Me.pnlRes3)
        Me.pnlInputs.Controls.Add(Me.pnlRes4)
        Me.pnlInputs.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.pnlInputs.Location = New System.Drawing.Point(24, 122)
        Me.pnlInputs.Size = New System.Drawing.Size(1002, 222)
        Me.pnlInputs.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.pnlInputs.Name = "pnlInputs"
        Me.pnlInputs.TabIndex = 5
        '
        'lblSpecies
        '
        Me.lblSpecies.AutoSize = True
        Me.lblSpecies.BackColor = System.Drawing.Color.Transparent
        Me.lblSpecies.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSpecies.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblSpecies.Location = New System.Drawing.Point(18, 12)
        Me.lblSpecies.Text = "Target Crop / Tree Species"
        Me.lblSpecies.Name = "lblSpecies"
        Me.lblSpecies.TabIndex = 6
        '
        'cboSpecies
        '
        Me.cboSpecies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboSpecies.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSpecies.FormattingEnabled = True
        Me.cboSpecies.Location = New System.Drawing.Point(20, 36)
        Me.cboSpecies.Size = New System.Drawing.Size(440, 27)
        Me.cboSpecies.Name = "cboSpecies"
        Me.cboSpecies.TabIndex = 7
        '
        'lblTreeCount
        '
        Me.lblTreeCount.AutoSize = True
        Me.lblTreeCount.BackColor = System.Drawing.Color.Transparent
        Me.lblTreeCount.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTreeCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblTreeCount.Location = New System.Drawing.Point(498, 12)
        Me.lblTreeCount.Text = "Tree Count"
        Me.lblTreeCount.Name = "lblTreeCount"
        Me.lblTreeCount.TabIndex = 8
        '
        'trkCount
        '
        Me.trkCount.AutoSize = False
        Me.trkCount.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.trkCount.LargeChange = 10
        Me.trkCount.Location = New System.Drawing.Point(494, 36)
        Me.trkCount.Maximum = 500
        Me.trkCount.Minimum = 1
        Me.trkCount.Size = New System.Drawing.Size(380, 34)
        Me.trkCount.TickFrequency = 25
        Me.trkCount.TickStyle = System.Windows.Forms.TickStyle.None
        Me.trkCount.Value = 25
        Me.trkCount.Name = "trkCount"
        Me.trkCount.TabIndex = 9
        '
        'nudCount
        '
        Me.nudCount.DecimalPlaces = 0
        Me.nudCount.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudCount.Location = New System.Drawing.Point(884, 37)
        Me.nudCount.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        Me.nudCount.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudCount.Size = New System.Drawing.Size(96, 27)
        Me.nudCount.ThousandsSeparator = True
        Me.nudCount.Value = New Decimal(New Integer() {25, 0, 0, 0})
        Me.nudCount.Name = "nudCount"
        Me.nudCount.TabIndex = 10
        '
        'lblScenario
        '
        Me.lblScenario.AutoSize = True
        Me.lblScenario.BackColor = System.Drawing.Color.Transparent
        Me.lblScenario.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblScenario.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblScenario.Location = New System.Drawing.Point(18, 78)
        Me.lblScenario.Text = "Yield Scenario"
        Me.lblScenario.Name = "lblScenario"
        Me.lblScenario.TabIndex = 11
        '
        'rdoLow
        '
        Me.rdoLow.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rdoLow.Location = New System.Drawing.Point(20, 102)
        Me.rdoLow.Size = New System.Drawing.Size(62, 26)
        Me.rdoLow.Text = "Low"
        Me.rdoLow.Name = "rdoLow"
        Me.rdoLow.TabIndex = 12
        '
        'rdoTypical
        '
        Me.rdoTypical.Checked = True
        Me.rdoTypical.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rdoTypical.Location = New System.Drawing.Point(88, 102)
        Me.rdoTypical.Size = New System.Drawing.Size(86, 26)
        Me.rdoTypical.TabStop = True
        Me.rdoTypical.Text = "Typical"
        Me.rdoTypical.Name = "rdoTypical"
        Me.rdoTypical.TabIndex = 13
        '
        'rdoHigh
        '
        Me.rdoHigh.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rdoHigh.Location = New System.Drawing.Point(180, 102)
        Me.rdoHigh.Size = New System.Drawing.Size(70, 26)
        Me.rdoHigh.Text = "High"
        Me.rdoHigh.Name = "rdoHigh"
        Me.rdoHigh.TabIndex = 14
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.BackColor = System.Drawing.Color.Transparent
        Me.lblPrice.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblPrice.Location = New System.Drawing.Point(300, 78)
        Me.lblPrice.Text = "Unit Price (PHP)"
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.TabIndex = 15
        '
        'nudPrice
        '
        Me.nudPrice.DecimalPlaces = 2
        Me.nudPrice.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudPrice.Location = New System.Drawing.Point(302, 102)
        Me.nudPrice.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.nudPrice.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudPrice.Size = New System.Drawing.Size(158, 27)
        Me.nudPrice.ThousandsSeparator = True
        Me.nudPrice.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudPrice.Name = "nudPrice"
        Me.nudPrice.TabIndex = 16
        '
        'lblYears
        '
        Me.lblYears.AutoSize = True
        Me.lblYears.BackColor = System.Drawing.Color.Transparent
        Me.lblYears.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblYears.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblYears.Location = New System.Drawing.Point(498, 78)
        Me.lblYears.Text = "Projection (years)"
        Me.lblYears.Name = "lblYears"
        Me.lblYears.TabIndex = 17
        '
        'nudYears
        '
        Me.nudYears.DecimalPlaces = 0
        Me.nudYears.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudYears.Location = New System.Drawing.Point(500, 102)
        Me.nudYears.Maximum = New Decimal(New Integer() {50, 0, 0, 0})
        Me.nudYears.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudYears.Size = New System.Drawing.Size(120, 27)
        Me.nudYears.ThousandsSeparator = True
        Me.nudYears.Value = New Decimal(New Integer() {5, 0, 0, 0})
        Me.nudYears.Name = "nudYears"
        Me.nudYears.TabIndex = 18
        '
        'btnUseInventory
        '
        Me.btnUseInventory.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUseInventory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUseInventory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnUseInventory.FlatAppearance.BorderSize = 1
        Me.btnUseInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUseInventory.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUseInventory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnUseInventory.Location = New System.Drawing.Point(640, 100)
        Me.btnUseInventory.Size = New System.Drawing.Size(170, 31)
        Me.btnUseInventory.Text = "Use planted count"
        Me.btnUseInventory.UseVisualStyleBackColor = False
        Me.btnUseInventory.Name = "btnUseInventory"
        Me.btnUseInventory.TabIndex = 19
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnReset.FlatAppearance.BorderSize = 1
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnReset.Location = New System.Drawing.Point(820, 100)
        Me.btnReset.Size = New System.Drawing.Size(90, 31)
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        Me.btnReset.Name = "btnReset"
        Me.btnReset.TabIndex = 20
        '
        'pnlRes1
        '
        Me.pnlRes1.Controls.Add(Me.lblRes1Title)
        Me.pnlRes1.Controls.Add(Me.lblRes1Value)
        Me.pnlRes1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRes1.Location = New System.Drawing.Point(20, 148)
        Me.pnlRes1.Size = New System.Drawing.Size(230, 60)
        Me.pnlRes1.Name = "pnlRes1"
        Me.pnlRes1.TabIndex = 21
        '
        'lblRes1Title
        '
        Me.lblRes1Title.AutoSize = True
        Me.lblRes1Title.BackColor = System.Drawing.Color.Transparent
        Me.lblRes1Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRes1Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblRes1Title.Location = New System.Drawing.Point(12, 6)
        Me.lblRes1Title.Text = "Active Species"
        Me.lblRes1Title.Name = "lblRes1Title"
        Me.lblRes1Title.TabIndex = 22
        '
        'lblRes1Value
        '
        Me.lblRes1Value.AutoSize = False
        Me.lblRes1Value.Size = New System.Drawing.Size(212, 28)
        Me.lblRes1Value.BackColor = System.Drawing.Color.Transparent
        Me.lblRes1Value.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRes1Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblRes1Value.Location = New System.Drawing.Point(11, 24)
        Me.lblRes1Value.Text = "-"
        Me.lblRes1Value.Name = "lblRes1Value"
        Me.lblRes1Value.TabIndex = 23
        '
        'pnlRes2
        '
        Me.pnlRes2.Controls.Add(Me.lblRes2Title)
        Me.pnlRes2.Controls.Add(Me.lblRes2Value)
        Me.pnlRes2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRes2.Location = New System.Drawing.Point(262, 148)
        Me.pnlRes2.Size = New System.Drawing.Size(230, 60)
        Me.pnlRes2.Name = "pnlRes2"
        Me.pnlRes2.TabIndex = 24
        '
        'lblRes2Title
        '
        Me.lblRes2Title.AutoSize = True
        Me.lblRes2Title.BackColor = System.Drawing.Color.Transparent
        Me.lblRes2Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRes2Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblRes2Title.Location = New System.Drawing.Point(12, 6)
        Me.lblRes2Title.Text = "Annual Yield"
        Me.lblRes2Title.Name = "lblRes2Title"
        Me.lblRes2Title.TabIndex = 25
        '
        'lblRes2Value
        '
        Me.lblRes2Value.AutoSize = False
        Me.lblRes2Value.Size = New System.Drawing.Size(212, 28)
        Me.lblRes2Value.BackColor = System.Drawing.Color.Transparent
        Me.lblRes2Value.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRes2Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblRes2Value.Location = New System.Drawing.Point(11, 24)
        Me.lblRes2Value.Text = "-"
        Me.lblRes2Value.Name = "lblRes2Value"
        Me.lblRes2Value.TabIndex = 26
        '
        'pnlRes3
        '
        Me.pnlRes3.Controls.Add(Me.lblRes3Title)
        Me.pnlRes3.Controls.Add(Me.lblRes3Value)
        Me.pnlRes3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRes3.Location = New System.Drawing.Point(504, 148)
        Me.pnlRes3.Size = New System.Drawing.Size(230, 60)
        Me.pnlRes3.Name = "pnlRes3"
        Me.pnlRes3.TabIndex = 27
        '
        'lblRes3Title
        '
        Me.lblRes3Title.AutoSize = True
        Me.lblRes3Title.BackColor = System.Drawing.Color.Transparent
        Me.lblRes3Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRes3Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblRes3Title.Location = New System.Drawing.Point(12, 6)
        Me.lblRes3Title.Text = "Estimated Gross Sales"
        Me.lblRes3Title.Name = "lblRes3Title"
        Me.lblRes3Title.TabIndex = 28
        '
        'lblRes3Value
        '
        Me.lblRes3Value.AutoSize = False
        Me.lblRes3Value.Size = New System.Drawing.Size(212, 28)
        Me.lblRes3Value.BackColor = System.Drawing.Color.Transparent
        Me.lblRes3Value.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRes3Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.lblRes3Value.Location = New System.Drawing.Point(11, 24)
        Me.lblRes3Value.Text = "-"
        Me.lblRes3Value.Name = "lblRes3Value"
        Me.lblRes3Value.TabIndex = 29
        '
        'pnlRes4
        '
        Me.pnlRes4.Controls.Add(Me.lblRes4Title)
        Me.pnlRes4.Controls.Add(Me.lblRes4Value)
        Me.pnlRes4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlRes4.Location = New System.Drawing.Point(746, 148)
        Me.pnlRes4.Size = New System.Drawing.Size(230, 60)
        Me.pnlRes4.Name = "pnlRes4"
        Me.pnlRes4.TabIndex = 30
        '
        'lblRes4Title
        '
        Me.lblRes4Title.AutoSize = True
        Me.lblRes4Title.BackColor = System.Drawing.Color.Transparent
        Me.lblRes4Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRes4Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblRes4Title.Location = New System.Drawing.Point(12, 6)
        Me.lblRes4Title.Text = "Projected Sales"
        Me.lblRes4Title.Name = "lblRes4Title"
        Me.lblRes4Title.TabIndex = 31
        '
        'lblRes4Value
        '
        Me.lblRes4Value.AutoSize = False
        Me.lblRes4Value.Size = New System.Drawing.Size(212, 28)
        Me.lblRes4Value.BackColor = System.Drawing.Color.Transparent
        Me.lblRes4Value.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRes4Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.lblRes4Value.Location = New System.Drawing.Point(11, 24)
        Me.lblRes4Value.Text = "-"
        Me.lblRes4Value.Name = "lblRes4Value"
        Me.lblRes4Value.TabIndex = 32
        '
        'chtProjection
        '
        ChartArea1.Name = "ChartArea1"
        Me.chtProjection.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.chtProjection.Legends.Add(Legend1)
        Me.chtProjection.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.chtProjection.BackColor = System.Drawing.Color.White
        Me.chtProjection.Location = New System.Drawing.Point(24, 358)
        Me.chtProjection.Size = New System.Drawing.Size(640, 310)
        Me.chtProjection.Name = "chtProjection"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Typical"
        Me.chtProjection.Series.Add(Series1)
        Me.chtProjection.TabIndex = 33
        '
        'pnlInfo
        '
        Me.pnlInfo.Controls.Add(Me.lblInfoTitle)
        Me.pnlInfo.Controls.Add(Me.lblInfoBody)
        Me.pnlInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlInfo.Location = New System.Drawing.Point(676, 358)
        Me.pnlInfo.Size = New System.Drawing.Size(350, 310)
        Me.pnlInfo.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.pnlInfo.Name = "pnlInfo"
        Me.pnlInfo.TabIndex = 34
        '
        'lblInfoTitle
        '
        Me.lblInfoTitle.AutoSize = True
        Me.lblInfoTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblInfoTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblInfoTitle.Location = New System.Drawing.Point(16, 14)
        Me.lblInfoTitle.Text = "Species Profile"
        Me.lblInfoTitle.Name = "lblInfoTitle"
        Me.lblInfoTitle.TabIndex = 35
        '
        'lblInfoBody
        '
        Me.lblInfoBody.AutoSize = False
        Me.lblInfoBody.Size = New System.Drawing.Size(320, 250)
        Me.lblInfoBody.BackColor = System.Drawing.Color.Transparent
        Me.lblInfoBody.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInfoBody.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblInfoBody.Location = New System.Drawing.Point(16, 46)
        Me.lblInfoBody.Text = ""
        Me.lblInfoBody.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.lblInfoBody.Name = "lblInfoBody"
        Me.lblInfoBody.TabIndex = 36
        '
        'frmCalculator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1050, 690)
        Me.Controls.Add(Me.lblCalcTitle)
        Me.Controls.Add(Me.lblCalcSub)
        Me.Controls.Add(Me.btnAll)
        Me.Controls.Add(Me.btnFruit)
        Me.Controls.Add(Me.btnNonFruit)
        Me.Controls.Add(Me.pnlInputs)
        Me.Controls.Add(Me.chtProjection)
        Me.Controls.Add(Me.pnlInfo)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmCalculator"
        Me.Text = "Yield Calculator"
        CType(Me.trkCount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudCount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudPrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudYears, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chtProjection, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlInfo.ResumeLayout(False)
        Me.pnlInfo.PerformLayout()
        Me.pnlRes4.ResumeLayout(False)
        Me.pnlRes4.PerformLayout()
        Me.pnlRes3.ResumeLayout(False)
        Me.pnlRes3.PerformLayout()
        Me.pnlRes2.ResumeLayout(False)
        Me.pnlRes2.PerformLayout()
        Me.pnlRes1.ResumeLayout(False)
        Me.pnlRes1.PerformLayout()
        Me.pnlInputs.ResumeLayout(False)
        Me.pnlInputs.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblCalcTitle As System.Windows.Forms.Label
    Friend WithEvents lblCalcSub As System.Windows.Forms.Label
    Friend WithEvents btnAll As System.Windows.Forms.Button
    Friend WithEvents btnFruit As System.Windows.Forms.Button
    Friend WithEvents btnNonFruit As System.Windows.Forms.Button
    Friend WithEvents pnlInputs As System.Windows.Forms.Panel
    Friend WithEvents lblSpecies As System.Windows.Forms.Label
    Friend WithEvents cboSpecies As System.Windows.Forms.ComboBox
    Friend WithEvents lblTreeCount As System.Windows.Forms.Label
    Friend WithEvents trkCount As System.Windows.Forms.TrackBar
    Friend WithEvents nudCount As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblScenario As System.Windows.Forms.Label
    Friend WithEvents rdoLow As System.Windows.Forms.RadioButton
    Friend WithEvents rdoTypical As System.Windows.Forms.RadioButton
    Friend WithEvents rdoHigh As System.Windows.Forms.RadioButton
    Friend WithEvents lblPrice As System.Windows.Forms.Label
    Friend WithEvents nudPrice As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblYears As System.Windows.Forms.Label
    Friend WithEvents nudYears As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnUseInventory As System.Windows.Forms.Button
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents pnlRes1 As System.Windows.Forms.Panel
    Friend WithEvents lblRes1Title As System.Windows.Forms.Label
    Friend WithEvents lblRes1Value As System.Windows.Forms.Label
    Friend WithEvents pnlRes2 As System.Windows.Forms.Panel
    Friend WithEvents lblRes2Title As System.Windows.Forms.Label
    Friend WithEvents lblRes2Value As System.Windows.Forms.Label
    Friend WithEvents pnlRes3 As System.Windows.Forms.Panel
    Friend WithEvents lblRes3Title As System.Windows.Forms.Label
    Friend WithEvents lblRes3Value As System.Windows.Forms.Label
    Friend WithEvents pnlRes4 As System.Windows.Forms.Panel
    Friend WithEvents lblRes4Title As System.Windows.Forms.Label
    Friend WithEvents lblRes4Value As System.Windows.Forms.Label
    Friend WithEvents chtProjection As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents pnlInfo As System.Windows.Forms.Panel
    Friend WithEvents lblInfoTitle As System.Windows.Forms.Label
    Friend WithEvents lblInfoBody As System.Windows.Forms.Label
End Class
