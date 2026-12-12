<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmViewer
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
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.lblViewerTitle = New System.Windows.Forms.Label()
        Me.lblViewerSub = New System.Windows.Forms.Label()
        Me.btnAll = New System.Windows.Forms.Button()
        Me.btnFruit = New System.Windows.Forms.Button()
        Me.btnNonFruit = New System.Windows.Forms.Button()
        Me.cboTable = New System.Windows.Forms.ComboBox()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.dgvData = New System.Windows.Forms.DataGridView()
        Me.pnlDetail = New System.Windows.Forms.Panel()
        Me.lblDetailTitle = New System.Windows.Forms.Label()
        Me.lblDetailHint = New System.Windows.Forms.Label()
        Me.txtDetail = New System.Windows.Forms.TextBox()
        Me.lblRecordCount = New System.Windows.Forms.Label()
        CType(Me.dgvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTop.SuspendLayout()
        Me.pnlDetail.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.Controls.Add(Me.lblViewerTitle)
        Me.pnlTop.Controls.Add(Me.lblViewerSub)
        Me.pnlTop.Controls.Add(Me.btnAll)
        Me.pnlTop.Controls.Add(Me.btnFruit)
        Me.pnlTop.Controls.Add(Me.btnNonFruit)
        Me.pnlTop.Controls.Add(Me.cboTable)
        Me.pnlTop.Controls.Add(Me.txtSearch)
        Me.pnlTop.Controls.Add(Me.btnExport)
        Me.pnlTop.Controls.Add(Me.btnPrint)
        Me.pnlTop.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlTop.Location = New System.Drawing.Point(24, 20)
        Me.pnlTop.Size = New System.Drawing.Size(1002, 110)
        Me.pnlTop.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.TabIndex = 0
        '
        'lblViewerTitle
        '
        Me.lblViewerTitle.AutoSize = True
        Me.lblViewerTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblViewerTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblViewerTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblViewerTitle.Location = New System.Drawing.Point(18, 12)
        Me.lblViewerTitle.Text = "Interactive Tree Database Viewer"
        Me.lblViewerTitle.Name = "lblViewerTitle"
        Me.lblViewerTitle.TabIndex = 1
        '
        'lblViewerSub
        '
        Me.lblViewerSub.AutoSize = True
        Me.lblViewerSub.BackColor = System.Drawing.Color.Transparent
        Me.lblViewerSub.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblViewerSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblViewerSub.Location = New System.Drawing.Point(21, 38)
        Me.lblViewerSub.Text = "Inspect records, filter by type and search across tables."
        Me.lblViewerSub.Name = "lblViewerSub"
        Me.lblViewerSub.TabIndex = 2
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
        Me.btnAll.Location = New System.Drawing.Point(20, 66)
        Me.btnAll.Size = New System.Drawing.Size(120, 32)
        Me.btnAll.Text = "All Species"
        Me.btnAll.UseVisualStyleBackColor = False
        Me.btnAll.Name = "btnAll"
        Me.btnAll.TabIndex = 3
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
        Me.btnFruit.Location = New System.Drawing.Point(146, 66)
        Me.btnFruit.Size = New System.Drawing.Size(130, 32)
        Me.btnFruit.Text = "Fruit-Bearing"
        Me.btnFruit.UseVisualStyleBackColor = False
        Me.btnFruit.Name = "btnFruit"
        Me.btnFruit.TabIndex = 4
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
        Me.btnNonFruit.Location = New System.Drawing.Point(282, 66)
        Me.btnNonFruit.Size = New System.Drawing.Size(160, 32)
        Me.btnNonFruit.Text = "Non-Fruit-Bearing"
        Me.btnNonFruit.UseVisualStyleBackColor = False
        Me.btnNonFruit.Name = "btnNonFruit"
        Me.btnNonFruit.TabIndex = 5
        '
        'cboTable
        '
        Me.cboTable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTable.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboTable.FormattingEnabled = True
        Me.cboTable.Location = New System.Drawing.Point(462, 68)
        Me.cboTable.Size = New System.Drawing.Size(200, 27)
        Me.cboTable.Name = "cboTable"
        Me.cboTable.TabIndex = 6
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(672, 68)
        Me.txtSearch.Size = New System.Drawing.Size(160, 27)
        Me.txtSearch.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.TabIndex = 7
        '
        'btnExport
        '
        Me.btnExport.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnExport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnExport.FlatAppearance.BorderSize = 1
        Me.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExport.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnExport.Location = New System.Drawing.Point(842, 66)
        Me.btnExport.Size = New System.Drawing.Size(72, 32)
        Me.btnExport.Text = "Export"
        Me.btnExport.UseVisualStyleBackColor = False
        Me.btnExport.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.TabIndex = 8
        '
        'btnPrint
        '
        Me.btnPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnPrint.FlatAppearance.BorderSize = 1
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrint.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.btnPrint.Location = New System.Drawing.Point(920, 66)
        Me.btnPrint.Size = New System.Drawing.Size(66, 32)
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = False
        Me.btnPrint.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.TabIndex = 9
        '
        'dgvData
        '
        Me.dgvData.AllowUserToAddRows = False
        Me.dgvData.AllowUserToDeleteRows = False
        Me.dgvData.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.dgvData.BackgroundColor = System.Drawing.Color.White
        Me.dgvData.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvData.Location = New System.Drawing.Point(24, 146)
        Me.dgvData.MultiSelect = False
        Me.dgvData.ReadOnly = True
        Me.dgvData.RowHeadersVisible = False
        Me.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvData.Size = New System.Drawing.Size(690, 500)
        Me.dgvData.Name = "dgvData"
        Me.dgvData.TabIndex = 10
        '
        'pnlDetail
        '
        Me.pnlDetail.Controls.Add(Me.lblDetailTitle)
        Me.pnlDetail.Controls.Add(Me.lblDetailHint)
        Me.pnlDetail.Controls.Add(Me.txtDetail)
        Me.pnlDetail.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlDetail.Location = New System.Drawing.Point(726, 146)
        Me.pnlDetail.Size = New System.Drawing.Size(300, 500)
        Me.pnlDetail.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.pnlDetail.Name = "pnlDetail"
        Me.pnlDetail.TabIndex = 11
        '
        'lblDetailTitle
        '
        Me.lblDetailTitle.AutoSize = True
        Me.lblDetailTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblDetailTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblDetailTitle.Location = New System.Drawing.Point(16, 14)
        Me.lblDetailTitle.Text = "Record Details"
        Me.lblDetailTitle.Name = "lblDetailTitle"
        Me.lblDetailTitle.TabIndex = 12
        '
        'lblDetailHint
        '
        Me.lblDetailHint.AutoSize = True
        Me.lblDetailHint.BackColor = System.Drawing.Color.Transparent
        Me.lblDetailHint.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDetailHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblDetailHint.Location = New System.Drawing.Point(18, 40)
        Me.lblDetailHint.Text = "Select a row to see all of its fields."
        Me.lblDetailHint.Name = "lblDetailHint"
        Me.lblDetailHint.TabIndex = 13
        '
        'txtDetail
        '
        Me.txtDetail.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDetail.Location = New System.Drawing.Point(16, 68)
        Me.txtDetail.Size = New System.Drawing.Size(270, 418)
        Me.txtDetail.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.txtDetail.BackColor = System.Drawing.Color.White
        Me.txtDetail.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtDetail.Multiline = True
        Me.txtDetail.ReadOnly = True
        Me.txtDetail.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDetail.TabStop = False
        Me.txtDetail.Name = "txtDetail"
        Me.txtDetail.TabIndex = 14
        '
        'lblRecordCount
        '
        Me.lblRecordCount.AutoSize = True
        Me.lblRecordCount.BackColor = System.Drawing.Color.Transparent
        Me.lblRecordCount.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecordCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblRecordCount.Location = New System.Drawing.Point(24, 656)
        Me.lblRecordCount.Text = "0 records"
        Me.lblRecordCount.Anchor = CType(System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left, System.Windows.Forms.AnchorStyles)
        Me.lblRecordCount.Name = "lblRecordCount"
        Me.lblRecordCount.TabIndex = 15
        '
        'frmViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1050, 690)
        Me.Controls.Add(Me.pnlTop)
        Me.Controls.Add(Me.dgvData)
        Me.Controls.Add(Me.pnlDetail)
        Me.Controls.Add(Me.lblRecordCount)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmViewer"
        Me.Text = "Database Viewer"
        CType(Me.dgvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDetail.ResumeLayout(False)
        Me.pnlDetail.PerformLayout()
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents lblViewerTitle As System.Windows.Forms.Label
    Friend WithEvents lblViewerSub As System.Windows.Forms.Label
    Friend WithEvents btnAll As System.Windows.Forms.Button
    Friend WithEvents btnFruit As System.Windows.Forms.Button
    Friend WithEvents btnNonFruit As System.Windows.Forms.Button
    Friend WithEvents cboTable As System.Windows.Forms.ComboBox
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents dgvData As System.Windows.Forms.DataGridView
    Friend WithEvents pnlDetail As System.Windows.Forms.Panel
    Friend WithEvents lblDetailTitle As System.Windows.Forms.Label
    Friend WithEvents lblDetailHint As System.Windows.Forms.Label
    Friend WithEvents txtDetail As System.Windows.Forms.TextBox
    Friend WithEvents lblRecordCount As System.Windows.Forms.Label
End Class
