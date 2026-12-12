<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblPageTitle = New System.Windows.Forms.Label()
        Me.lblPageSub = New System.Windows.Forms.Label()
        Me.lblClock = New System.Windows.Forms.Label()
        Me.pnlHeaderLine = New System.Windows.Forms.Panel()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.lblBrandSub = New System.Windows.Forms.Label()
        Me.lblMenu = New System.Windows.Forms.Label()
        Me.btnNavDashboard = New System.Windows.Forms.Button()
        Me.btnNavTrees = New System.Windows.Forms.Button()
        Me.btnNavInventory = New System.Windows.Forms.Button()
        Me.btnNavYield = New System.Windows.Forms.Button()
        Me.btnNavViewer = New System.Windows.Forms.Button()
        Me.btnNavCalculator = New System.Windows.Forms.Button()
        Me.btnNavReports = New System.Windows.Forms.Button()
        Me.lblUserName = New System.Windows.Forms.Label()
        Me.lblUserRole = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.tmrClock = New System.Windows.Forms.Timer(Me.components)
        Me.tipMain = New System.Windows.Forms.ToolTip(Me.components)
        Me.pnlHeader.SuspendLayout()
        Me.pnlSidebar.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlContent
        '
        Me.pnlContent.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(230, 70)
        Me.pnlContent.Size = New System.Drawing.Size(1050, 690)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.TabIndex = 0
        '
        'pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.lblPageTitle)
        Me.pnlHeader.Controls.Add(Me.lblPageSub)
        Me.pnlHeader.Controls.Add(Me.lblClock)
        Me.pnlHeader.Controls.Add(Me.pnlHeaderLine)
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlHeader.Location = New System.Drawing.Point(230, 0)
        Me.pnlHeader.Size = New System.Drawing.Size(1050, 70)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.TabIndex = 1
        '
        'lblPageTitle
        '
        Me.lblPageTitle.AutoSize = True
        Me.lblPageTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblPageTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        Me.lblPageTitle.Location = New System.Drawing.Point(26, 10)
        Me.lblPageTitle.Text = "Dashboard"
        Me.lblPageTitle.Name = "lblPageTitle"
        Me.lblPageTitle.TabIndex = 2
        '
        'lblPageSub
        '
        Me.lblPageSub.AutoSize = True
        Me.lblPageSub.BackColor = System.Drawing.Color.Transparent
        Me.lblPageSub.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPageSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblPageSub.Location = New System.Drawing.Point(29, 42)
        Me.lblPageSub.Text = "Overview of trees, inventory and harvest sales"
        Me.lblPageSub.Name = "lblPageSub"
        Me.lblPageSub.TabIndex = 3
        '
        'lblClock
        '
        Me.lblClock.AutoSize = False
        Me.lblClock.Size = New System.Drawing.Size(325, 20)
        Me.lblClock.BackColor = System.Drawing.Color.Transparent
        Me.lblClock.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClock.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(117, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.lblClock.Location = New System.Drawing.Point(700, 26)
        Me.lblClock.Text = ""
        Me.lblClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblClock.Anchor = CType(System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right, System.Windows.Forms.AnchorStyles)
        Me.lblClock.Name = "lblClock"
        Me.lblClock.TabIndex = 4
        '
        'pnlHeaderLine
        '
        Me.pnlHeaderLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.pnlHeaderLine.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlHeaderLine.Location = New System.Drawing.Point(0, 69)
        Me.pnlHeaderLine.Size = New System.Drawing.Size(1050, 1)
        Me.pnlHeaderLine.Name = "pnlHeaderLine"
        Me.pnlHeaderLine.TabIndex = 5
        '
        'pnlSidebar
        '
        Me.pnlSidebar.Controls.Add(Me.lblBrand)
        Me.pnlSidebar.Controls.Add(Me.lblBrandSub)
        Me.pnlSidebar.Controls.Add(Me.lblMenu)
        Me.pnlSidebar.Controls.Add(Me.btnNavDashboard)
        Me.pnlSidebar.Controls.Add(Me.btnNavTrees)
        Me.pnlSidebar.Controls.Add(Me.btnNavInventory)
        Me.pnlSidebar.Controls.Add(Me.btnNavYield)
        Me.pnlSidebar.Controls.Add(Me.btnNavViewer)
        Me.pnlSidebar.Controls.Add(Me.btnNavCalculator)
        Me.pnlSidebar.Controls.Add(Me.btnNavReports)
        Me.pnlSidebar.Controls.Add(Me.lblUserName)
        Me.pnlSidebar.Controls.Add(Me.lblUserRole)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Size = New System.Drawing.Size(230, 760)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.TabIndex = 6
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = True
        Me.lblBrand.BackColor = System.Drawing.Color.Transparent
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblBrand.Location = New System.Drawing.Point(22, 20)
        Me.lblBrand.Text = "TREE YIELD"
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.TabIndex = 7
        '
        'lblBrandSub
        '
        Me.lblBrandSub.AutoSize = True
        Me.lblBrandSub.BackColor = System.Drawing.Color.Transparent
        Me.lblBrandSub.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblBrandSub.Location = New System.Drawing.Point(25, 52)
        Me.lblBrandSub.UseMnemonic = False
        Me.lblBrandSub.Text = "Database & Calculator"
        Me.lblBrandSub.Name = "lblBrandSub"
        Me.lblBrandSub.TabIndex = 8
        '
        'lblMenu
        '
        Me.lblMenu.AutoSize = True
        Me.lblMenu.BackColor = System.Drawing.Color.Transparent
        Me.lblMenu.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMenu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.lblMenu.Location = New System.Drawing.Point(25, 98)
        Me.lblMenu.Text = "MENU"
        Me.lblMenu.Name = "lblMenu"
        Me.lblMenu.TabIndex = 9
        '
        'btnNavDashboard
        '
        Me.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavDashboard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavDashboard.FlatAppearance.BorderSize = 0
        Me.btnNavDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavDashboard.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnNavDashboard.Location = New System.Drawing.Point(0, 122)
        Me.btnNavDashboard.Size = New System.Drawing.Size(230, 44)
        Me.btnNavDashboard.Text = "Dashboard"
        Me.btnNavDashboard.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavDashboard.UseVisualStyleBackColor = False
        Me.btnNavDashboard.Name = "btnNavDashboard"
        Me.btnNavDashboard.TabIndex = 10
        '
        'btnNavTrees
        '
        Me.btnNavTrees.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavTrees.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavTrees.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavTrees.FlatAppearance.BorderSize = 0
        Me.btnNavTrees.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnNavTrees.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavTrees.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNavTrees.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnNavTrees.Location = New System.Drawing.Point(0, 168)
        Me.btnNavTrees.Size = New System.Drawing.Size(230, 44)
        Me.btnNavTrees.Text = "Tree Species"
        Me.btnNavTrees.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnNavTrees.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavTrees.UseVisualStyleBackColor = False
        Me.btnNavTrees.Name = "btnNavTrees"
        Me.btnNavTrees.TabIndex = 11
        '
        'btnNavInventory
        '
        Me.btnNavInventory.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavInventory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavInventory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavInventory.FlatAppearance.BorderSize = 0
        Me.btnNavInventory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnNavInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavInventory.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNavInventory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnNavInventory.Location = New System.Drawing.Point(0, 214)
        Me.btnNavInventory.Size = New System.Drawing.Size(230, 44)
        Me.btnNavInventory.Text = "Tree Inventory"
        Me.btnNavInventory.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnNavInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavInventory.UseVisualStyleBackColor = False
        Me.btnNavInventory.Name = "btnNavInventory"
        Me.btnNavInventory.TabIndex = 12
        '
        'btnNavYield
        '
        Me.btnNavYield.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavYield.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavYield.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavYield.FlatAppearance.BorderSize = 0
        Me.btnNavYield.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnNavYield.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavYield.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNavYield.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnNavYield.Location = New System.Drawing.Point(0, 260)
        Me.btnNavYield.Size = New System.Drawing.Size(230, 44)
        Me.btnNavYield.Text = "Yield and Sales"
        Me.btnNavYield.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnNavYield.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavYield.UseVisualStyleBackColor = False
        Me.btnNavYield.Name = "btnNavYield"
        Me.btnNavYield.TabIndex = 13
        '
        'btnNavViewer
        '
        Me.btnNavViewer.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavViewer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavViewer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavViewer.FlatAppearance.BorderSize = 0
        Me.btnNavViewer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnNavViewer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavViewer.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNavViewer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnNavViewer.Location = New System.Drawing.Point(0, 306)
        Me.btnNavViewer.Size = New System.Drawing.Size(230, 44)
        Me.btnNavViewer.Text = "Database Viewer"
        Me.btnNavViewer.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnNavViewer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavViewer.UseVisualStyleBackColor = False
        Me.btnNavViewer.Name = "btnNavViewer"
        Me.btnNavViewer.TabIndex = 14
        '
        'btnNavCalculator
        '
        Me.btnNavCalculator.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavCalculator.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavCalculator.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavCalculator.FlatAppearance.BorderSize = 0
        Me.btnNavCalculator.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnNavCalculator.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavCalculator.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNavCalculator.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnNavCalculator.Location = New System.Drawing.Point(0, 352)
        Me.btnNavCalculator.Size = New System.Drawing.Size(230, 44)
        Me.btnNavCalculator.Text = "Yield Calculator"
        Me.btnNavCalculator.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnNavCalculator.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavCalculator.UseVisualStyleBackColor = False
        Me.btnNavCalculator.Name = "btnNavCalculator"
        Me.btnNavCalculator.TabIndex = 15
        '
        'btnNavReports
        '
        Me.btnNavReports.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNavReports.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnNavReports.FlatAppearance.BorderSize = 0
        Me.btnNavReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(34, Byte), Integer), CType(CType(78, Byte), Integer), CType(CType(57, Byte), Integer))
        Me.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNavReports.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNavReports.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnNavReports.Location = New System.Drawing.Point(0, 398)
        Me.btnNavReports.Size = New System.Drawing.Size(230, 44)
        Me.btnNavReports.Text = "Reports"
        Me.btnNavReports.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnNavReports.UseVisualStyleBackColor = False
        Me.btnNavReports.Name = "btnNavReports"
        Me.btnNavReports.TabIndex = 16
        '
        'lblUserName
        '
        Me.lblUserName.AutoSize = True
        Me.lblUserName.BackColor = System.Drawing.Color.Transparent
        Me.lblUserName.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblUserName.Location = New System.Drawing.Point(25, 640)
        Me.lblUserName.Text = "User"
        Me.lblUserName.Anchor = CType(System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left, System.Windows.Forms.AnchorStyles)
        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.TabIndex = 17
        '
        'lblUserRole
        '
        Me.lblUserRole.AutoSize = True
        Me.lblUserRole.BackColor = System.Drawing.Color.Transparent
        Me.lblUserRole.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblUserRole.Location = New System.Drawing.Point(25, 662)
        Me.lblUserRole.Text = "Role"
        Me.lblUserRole.Anchor = CType(System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left, System.Windows.Forms.AnchorStyles)
        Me.lblUserRole.Name = "lblUserRole"
        Me.lblUserRole.TabIndex = 18
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(21, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.btnLogout.FlatAppearance.BorderSize = 1
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(228, Byte), Integer))
        Me.btnLogout.Location = New System.Drawing.Point(22, 698)
        Me.btnLogout.Size = New System.Drawing.Size(186, 38)
        Me.btnLogout.Text = "Log Out"
        Me.btnLogout.UseVisualStyleBackColor = False
        Me.btnLogout.Anchor = CType(System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left, System.Windows.Forms.AnchorStyles)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.TabIndex = 19
        '
        'tmrClock
        '
        Me.tmrClock.Interval = 1000
        '
        'tipMain
        '
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1280, 760)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(1180, 740)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Name = "frmMain"
        Me.Text = "Tree Yield Database & Calculator System"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlSidebar.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlContent As System.Windows.Forms.Panel
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblPageTitle As System.Windows.Forms.Label
    Friend WithEvents lblPageSub As System.Windows.Forms.Label
    Friend WithEvents lblClock As System.Windows.Forms.Label
    Friend WithEvents pnlHeaderLine As System.Windows.Forms.Panel
    Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents lblBrandSub As System.Windows.Forms.Label
    Friend WithEvents lblMenu As System.Windows.Forms.Label
    Friend WithEvents btnNavDashboard As System.Windows.Forms.Button
    Friend WithEvents btnNavTrees As System.Windows.Forms.Button
    Friend WithEvents btnNavInventory As System.Windows.Forms.Button
    Friend WithEvents btnNavYield As System.Windows.Forms.Button
    Friend WithEvents btnNavViewer As System.Windows.Forms.Button
    Friend WithEvents btnNavCalculator As System.Windows.Forms.Button
    Friend WithEvents btnNavReports As System.Windows.Forms.Button
    Friend WithEvents lblUserName As System.Windows.Forms.Label
    Friend WithEvents lblUserRole As System.Windows.Forms.Label
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents tmrClock As System.Windows.Forms.Timer
    Friend WithEvents tipMain As System.Windows.Forms.ToolTip
End Class
