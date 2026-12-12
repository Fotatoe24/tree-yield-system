<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.pnlCard1 = New System.Windows.Forms.Panel()
        Me.pnlCard1Strip = New System.Windows.Forms.Panel()
        Me.lblCard1Title = New System.Windows.Forms.Label()
        Me.lblCard1Value = New System.Windows.Forms.Label()
        Me.lblCard1Note = New System.Windows.Forms.Label()
        Me.pnlCard2 = New System.Windows.Forms.Panel()
        Me.pnlCard2Strip = New System.Windows.Forms.Panel()
        Me.lblCard2Title = New System.Windows.Forms.Label()
        Me.lblCard2Value = New System.Windows.Forms.Label()
        Me.lblCard2Note = New System.Windows.Forms.Label()
        Me.pnlCard3 = New System.Windows.Forms.Panel()
        Me.pnlCard3Strip = New System.Windows.Forms.Panel()
        Me.lblCard3Title = New System.Windows.Forms.Label()
        Me.lblCard3Value = New System.Windows.Forms.Label()
        Me.lblCard3Note = New System.Windows.Forms.Label()
        Me.pnlCard4 = New System.Windows.Forms.Panel()
        Me.pnlCard4Strip = New System.Windows.Forms.Panel()
        Me.lblCard4Title = New System.Windows.Forms.Label()
        Me.lblCard4Value = New System.Windows.Forms.Label()
        Me.lblCard4Note = New System.Windows.Forms.Label()
        Me.chtYear = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.chtSpecies = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.lblRecent = New System.Windows.Forms.Label()
        Me.dgvRecent = New System.Windows.Forms.DataGridView()
        CType(Me.chtYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chtSpecies, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvRecent, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCard1.SuspendLayout()
        Me.pnlCard2.SuspendLayout()
        Me.pnlCard3.SuspendLayout()
        Me.pnlCard4.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlCard1
        '
        Me.pnlCard1.Controls.Add(Me.pnlCard1Strip)
        Me.pnlCard1.Controls.Add(Me.lblCard1Title)
        Me.pnlCard1.Controls.Add(Me.lblCard1Value)
        Me.pnlCard1.Controls.Add(Me.lblCard1Note)
        Me.pnlCard1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlCard1.Location = New System.Drawing.Point(24, 20)
        Me.pnlCard1.Size = New System.Drawing.Size(241, 112)
        Me.pnlCard1.Name = "pnlCard1"
        Me.pnlCard1.TabIndex = 0
        '
        'pnlCard1Strip
        '
        Me.pnlCard1Strip.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.pnlCard1Strip.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlCard1Strip.Location = New System.Drawing.Point(0, 0)
        Me.pnlCard1Strip.Size = New System.Drawing.Size(5, 112)
        Me.pnlCard1Strip.Name = "pnlCard1Strip"
        Me.pnlCard1Strip.TabIndex = 1
        '
        'lblCard1Title
        '
        Me.lblCard1Title.AutoSize = True
        Me.lblCard1Title.BackColor = System.Drawing.Color.Transparent
        Me.lblCard1Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard1Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCard1Title.Location = New System.Drawing.Point(18, 14)
        Me.lblCard1Title.Text = "TREE SPECIES"
        Me.lblCard1Title.Name = "lblCard1Title"
        Me.lblCard1Title.TabIndex = 2
        '
        'lblCard1Value
        '
        Me.lblCard1Value.AutoSize = True
        Me.lblCard1Value.BackColor = System.Drawing.Color.Transparent
        Me.lblCard1Value.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard1Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblCard1Value.Location = New System.Drawing.Point(16, 36)
        Me.lblCard1Value.Text = "0"
        Me.lblCard1Value.Name = "lblCard1Value"
        Me.lblCard1Value.TabIndex = 3
        '
        'lblCard1Note
        '
        Me.lblCard1Note.AutoSize = True
        Me.lblCard1Note.BackColor = System.Drawing.Color.Transparent
        Me.lblCard1Note.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard1Note.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCard1Note.Location = New System.Drawing.Point(18, 82)
        Me.lblCard1Note.Text = ""
        Me.lblCard1Note.Name = "lblCard1Note"
        Me.lblCard1Note.TabIndex = 4
        '
        'pnlCard2
        '
        Me.pnlCard2.Controls.Add(Me.pnlCard2Strip)
        Me.pnlCard2.Controls.Add(Me.lblCard2Title)
        Me.pnlCard2.Controls.Add(Me.lblCard2Value)
        Me.pnlCard2.Controls.Add(Me.lblCard2Note)
        Me.pnlCard2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlCard2.Location = New System.Drawing.Point(277, 20)
        Me.pnlCard2.Size = New System.Drawing.Size(241, 112)
        Me.pnlCard2.Name = "pnlCard2"
        Me.pnlCard2.TabIndex = 5
        '
        'pnlCard2Strip
        '
        Me.pnlCard2Strip.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(37, Byte), Integer))
        Me.pnlCard2Strip.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlCard2Strip.Location = New System.Drawing.Point(0, 0)
        Me.pnlCard2Strip.Size = New System.Drawing.Size(5, 112)
        Me.pnlCard2Strip.Name = "pnlCard2Strip"
        Me.pnlCard2Strip.TabIndex = 6
        '
        'lblCard2Title
        '
        Me.lblCard2Title.AutoSize = True
        Me.lblCard2Title.BackColor = System.Drawing.Color.Transparent
        Me.lblCard2Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard2Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCard2Title.Location = New System.Drawing.Point(18, 14)
        Me.lblCard2Title.Text = "TREES PLANTED"
        Me.lblCard2Title.Name = "lblCard2Title"
        Me.lblCard2Title.TabIndex = 7
        '
        'lblCard2Value
        '
        Me.lblCard2Value.AutoSize = True
        Me.lblCard2Value.BackColor = System.Drawing.Color.Transparent
        Me.lblCard2Value.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard2Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblCard2Value.Location = New System.Drawing.Point(16, 36)
        Me.lblCard2Value.Text = "0"
        Me.lblCard2Value.Name = "lblCard2Value"
        Me.lblCard2Value.TabIndex = 8
        '
        'lblCard2Note
        '
        Me.lblCard2Note.AutoSize = True
        Me.lblCard2Note.BackColor = System.Drawing.Color.Transparent
        Me.lblCard2Note.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard2Note.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCard2Note.Location = New System.Drawing.Point(18, 82)
        Me.lblCard2Note.Text = ""
        Me.lblCard2Note.Name = "lblCard2Note"
        Me.lblCard2Note.TabIndex = 9
        '
        'pnlCard3
        '
        Me.pnlCard3.Controls.Add(Me.pnlCard3Strip)
        Me.pnlCard3.Controls.Add(Me.lblCard3Title)
        Me.pnlCard3.Controls.Add(Me.lblCard3Value)
        Me.pnlCard3.Controls.Add(Me.lblCard3Note)
        Me.pnlCard3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlCard3.Location = New System.Drawing.Point(530, 20)
        Me.pnlCard3.Size = New System.Drawing.Size(241, 112)
        Me.pnlCard3.Name = "pnlCard3"
        Me.pnlCard3.TabIndex = 10
        '
        'pnlCard3Strip
        '
        Me.pnlCard3Strip.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.pnlCard3Strip.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlCard3Strip.Location = New System.Drawing.Point(0, 0)
        Me.pnlCard3Strip.Size = New System.Drawing.Size(5, 112)
        Me.pnlCard3Strip.Name = "pnlCard3Strip"
        Me.pnlCard3Strip.TabIndex = 11
        '
        'lblCard3Title
        '
        Me.lblCard3Title.AutoSize = True
        Me.lblCard3Title.BackColor = System.Drawing.Color.Transparent
        Me.lblCard3Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard3Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCard3Title.Location = New System.Drawing.Point(18, 14)
        Me.lblCard3Title.Text = "HEALTH RATE"
        Me.lblCard3Title.Name = "lblCard3Title"
        Me.lblCard3Title.TabIndex = 12
        '
        'lblCard3Value
        '
        Me.lblCard3Value.AutoSize = True
        Me.lblCard3Value.BackColor = System.Drawing.Color.Transparent
        Me.lblCard3Value.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard3Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblCard3Value.Location = New System.Drawing.Point(16, 36)
        Me.lblCard3Value.Text = "0"
        Me.lblCard3Value.Name = "lblCard3Value"
        Me.lblCard3Value.TabIndex = 13
        '
        'lblCard3Note
        '
        Me.lblCard3Note.AutoSize = True
        Me.lblCard3Note.BackColor = System.Drawing.Color.Transparent
        Me.lblCard3Note.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard3Note.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCard3Note.Location = New System.Drawing.Point(18, 82)
        Me.lblCard3Note.Text = ""
        Me.lblCard3Note.Name = "lblCard3Note"
        Me.lblCard3Note.TabIndex = 14
        '
        'pnlCard4
        '
        Me.pnlCard4.Controls.Add(Me.pnlCard4Strip)
        Me.pnlCard4.Controls.Add(Me.lblCard4Title)
        Me.pnlCard4.Controls.Add(Me.lblCard4Value)
        Me.pnlCard4.Controls.Add(Me.lblCard4Note)
        Me.pnlCard4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlCard4.Location = New System.Drawing.Point(783, 20)
        Me.pnlCard4.Size = New System.Drawing.Size(241, 112)
        Me.pnlCard4.Name = "pnlCard4"
        Me.pnlCard4.TabIndex = 15
        '
        'pnlCard4Strip
        '
        Me.pnlCard4Strip.BackColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(53, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.pnlCard4Strip.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlCard4Strip.Location = New System.Drawing.Point(0, 0)
        Me.pnlCard4Strip.Size = New System.Drawing.Size(5, 112)
        Me.pnlCard4Strip.Name = "pnlCard4Strip"
        Me.pnlCard4Strip.TabIndex = 16
        '
        'lblCard4Title
        '
        Me.lblCard4Title.AutoSize = True
        Me.lblCard4Title.BackColor = System.Drawing.Color.Transparent
        Me.lblCard4Title.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard4Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCard4Title.Location = New System.Drawing.Point(18, 14)
        Me.lblCard4Title.Text = "TOTAL REVENUE"
        Me.lblCard4Title.Name = "lblCard4Title"
        Me.lblCard4Title.TabIndex = 17
        '
        'lblCard4Value
        '
        Me.lblCard4Value.AutoSize = True
        Me.lblCard4Value.BackColor = System.Drawing.Color.Transparent
        Me.lblCard4Value.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard4Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblCard4Value.Location = New System.Drawing.Point(16, 36)
        Me.lblCard4Value.Text = "0"
        Me.lblCard4Value.Name = "lblCard4Value"
        Me.lblCard4Value.TabIndex = 18
        '
        'lblCard4Note
        '
        Me.lblCard4Note.AutoSize = True
        Me.lblCard4Note.BackColor = System.Drawing.Color.Transparent
        Me.lblCard4Note.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCard4Note.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblCard4Note.Location = New System.Drawing.Point(18, 82)
        Me.lblCard4Note.Text = ""
        Me.lblCard4Note.Name = "lblCard4Note"
        Me.lblCard4Note.TabIndex = 19
        '
        'chtYear
        '
        ChartArea1.Name = "ChartArea1"
        Me.chtYear.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.chtYear.Legends.Add(Legend1)
        Me.chtYear.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left, System.Windows.Forms.AnchorStyles)
        Me.chtYear.BackColor = System.Drawing.Color.White
        Me.chtYear.Location = New System.Drawing.Point(24, 148)
        Me.chtYear.Size = New System.Drawing.Size(495, 270)
        Me.chtYear.Name = "chtYear"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Revenue"
        Me.chtYear.Series.Add(Series1)
        Me.chtYear.TabIndex = 20
        '
        'chtSpecies
        '
        ChartArea2.Name = "ChartArea1"
        Me.chtSpecies.ChartAreas.Add(ChartArea2)
        Legend2.Name = "Legend1"
        Me.chtSpecies.Legends.Add(Legend2)
        Me.chtSpecies.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left, System.Windows.Forms.AnchorStyles)
        Me.chtSpecies.BackColor = System.Drawing.Color.White
        Me.chtSpecies.Location = New System.Drawing.Point(531, 148)
        Me.chtSpecies.Size = New System.Drawing.Size(495, 270)
        Me.chtSpecies.Name = "chtSpecies"
        Series2.ChartArea = "ChartArea1"
        Series2.Legend = "Legend1"
        Series2.Name = "Revenue"
        Me.chtSpecies.Series.Add(Series2)
        Me.chtSpecies.TabIndex = 21
        '
        'lblRecent
        '
        Me.lblRecent.AutoSize = True
        Me.lblRecent.BackColor = System.Drawing.Color.Transparent
        Me.lblRecent.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecent.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblRecent.Location = New System.Drawing.Point(24, 432)
        Me.lblRecent.Text = "Recent Harvest Logs"
        Me.lblRecent.Name = "lblRecent"
        Me.lblRecent.TabIndex = 22
        '
        'dgvRecent
        '
        Me.dgvRecent.AllowUserToAddRows = False
        Me.dgvRecent.AllowUserToDeleteRows = False
        Me.dgvRecent.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.dgvRecent.BackgroundColor = System.Drawing.Color.White
        Me.dgvRecent.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRecent.Location = New System.Drawing.Point(24, 460)
        Me.dgvRecent.MultiSelect = False
        Me.dgvRecent.ReadOnly = True
        Me.dgvRecent.RowHeadersVisible = False
        Me.dgvRecent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRecent.Size = New System.Drawing.Size(1002, 206)
        Me.dgvRecent.Name = "dgvRecent"
        Me.dgvRecent.TabIndex = 23
        '
        'frmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1050, 690)
        Me.Controls.Add(Me.pnlCard1)
        Me.Controls.Add(Me.pnlCard2)
        Me.Controls.Add(Me.pnlCard3)
        Me.Controls.Add(Me.pnlCard4)
        Me.Controls.Add(Me.chtYear)
        Me.Controls.Add(Me.chtSpecies)
        Me.Controls.Add(Me.lblRecent)
        Me.Controls.Add(Me.dgvRecent)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmDashboard"
        Me.Text = "Dashboard"
        CType(Me.chtYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chtSpecies, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvRecent, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCard4.ResumeLayout(False)
        Me.pnlCard4.PerformLayout()
        Me.pnlCard3.ResumeLayout(False)
        Me.pnlCard3.PerformLayout()
        Me.pnlCard2.ResumeLayout(False)
        Me.pnlCard2.PerformLayout()
        Me.pnlCard1.ResumeLayout(False)
        Me.pnlCard1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlCard1 As System.Windows.Forms.Panel
    Friend WithEvents pnlCard1Strip As System.Windows.Forms.Panel
    Friend WithEvents lblCard1Title As System.Windows.Forms.Label
    Friend WithEvents lblCard1Value As System.Windows.Forms.Label
    Friend WithEvents lblCard1Note As System.Windows.Forms.Label
    Friend WithEvents pnlCard2 As System.Windows.Forms.Panel
    Friend WithEvents pnlCard2Strip As System.Windows.Forms.Panel
    Friend WithEvents lblCard2Title As System.Windows.Forms.Label
    Friend WithEvents lblCard2Value As System.Windows.Forms.Label
    Friend WithEvents lblCard2Note As System.Windows.Forms.Label
    Friend WithEvents pnlCard3 As System.Windows.Forms.Panel
    Friend WithEvents pnlCard3Strip As System.Windows.Forms.Panel
    Friend WithEvents lblCard3Title As System.Windows.Forms.Label
    Friend WithEvents lblCard3Value As System.Windows.Forms.Label
    Friend WithEvents lblCard3Note As System.Windows.Forms.Label
    Friend WithEvents pnlCard4 As System.Windows.Forms.Panel
    Friend WithEvents pnlCard4Strip As System.Windows.Forms.Panel
    Friend WithEvents lblCard4Title As System.Windows.Forms.Label
    Friend WithEvents lblCard4Value As System.Windows.Forms.Label
    Friend WithEvents lblCard4Note As System.Windows.Forms.Label
    Friend WithEvents chtYear As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents chtSpecies As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents lblRecent As System.Windows.Forms.Label
    Friend WithEvents dgvRecent As System.Windows.Forms.DataGridView
End Class
