''' <summary>
''' Main window: sidebar navigation + header + content area.
''' Each module is a borderless Form shown inside pnlContent.
''' Keyboard shortcuts: Ctrl+1 ... Ctrl+7 switch modules.
''' </summary>
Public Class frmMain

    Private _child As Form
    Private _navButtons As Button()

    ''' <summary>True when the user clicked Log Out (Program then shows Login again).</summary>
    Public Property LogoutRequested As Boolean

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _navButtons = {btnNavDashboard, btnNavTrees, btnNavInventory, btnNavYield,
                       btnNavViewer, btnNavCalculator, btnNavReports}
        For i As Integer = 0 To _navButtons.Length - 1
            tipMain.SetToolTip(_navButtons(i), "Ctrl+" & (i + 1).ToString())
        Next
        lblUserName.Text = If(Session.FullName = "", Session.Username, Session.FullName)
        lblUserRole.Text = Session.Role & " account"
        UpdateClock()
        tmrClock.Start()
        OpenModule(0)
    End Sub

    Private Sub OpenModule(index As Integer)
        Select Case index
            Case 0 : ShowChild(New frmDashboard(), btnNavDashboard, "Dashboard", "Overview of trees, inventory and harvest sales")
            Case 1 : ShowChild(New frmTrees(), btnNavTrees, "Tree Species", "Master species directory - fruit-bearing and non-fruit-bearing trees")
            Case 2 : ShowChild(New frmInventory(), btnNavInventory, "Tree Inventory", "Individual tree and batch records per location block")
            Case 3 : ShowChild(New frmYield(), btnNavYield, "Yield and Sales", "Seasonal production and sales tracking")
            Case 4 : ShowChild(New frmViewer(), btnNavViewer, "Database Viewer", "Inspect records, filter by type and search")
            Case 5 : ShowChild(New frmCalculator(), btnNavCalculator, "Yield Calculator", "Project harvest yields and estimated gross sales")
            Case 6 : ShowChild(New frmReports(), btnNavReports, "Reports", "Summaries, charts, CSV export and printing")
        End Select
    End Sub

    Private Sub ShowChild(child As Form, nav As Button, title As String, subtitle As String)
        For Each b As Button In _navButtons
            b.BackColor = Theme.Sidebar
            b.ForeColor = Color.FromArgb(225, 236, 228)
            b.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular)
        Next
        nav.BackColor = Theme.SidebarActive
        nav.ForeColor = Color.White
        nav.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        lblPageTitle.Text = title
        lblPageSub.Text = subtitle

        pnlContent.SuspendLayout()
        If _child IsNot Nothing Then
            _child.Close()
            _child.Dispose()
        End If
        _child = child
        child.TopLevel = False
        child.FormBorderStyle = FormBorderStyle.None
        child.Dock = DockStyle.Fill
        pnlContent.Controls.Add(child)
        child.Show()
        pnlContent.ResumeLayout()
    End Sub

    Private Sub Nav_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click, btnNavTrees.Click,
            btnNavInventory.Click, btnNavYield.Click, btnNavViewer.Click, btnNavCalculator.Click, btnNavReports.Click
        OpenModule(Array.IndexOf(_navButtons, DirectCast(sender, Button)))
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If (keyData And Keys.Control) = Keys.Control Then
            Dim key As Keys = keyData And Keys.KeyCode
            If key >= Keys.D1 AndAlso key <= Keys.D7 Then
                OpenModule(key - Keys.D1)
                Return True
            End If
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        UpdateClock()
    End Sub

    Private Sub UpdateClock()
        lblClock.Text = Date.Now.ToString("dddd, MMMM dd, yyyy   hh:mm tt")
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If Theme.Confirm("Log out of the system?") Then
            LogoutRequested = True
            Close()
        End If
    End Sub

    Private Sub frmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        tmrClock.Stop()
    End Sub

End Class
