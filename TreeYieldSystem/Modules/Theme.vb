Imports System.Globalization

''' <summary>Shared colors, fonts, formatting and control styling (one place = consistent UI).</summary>
Public Module Theme

    Public ReadOnly Sidebar As Color = Color.FromArgb(21, 52, 38)
    Public ReadOnly SidebarActive As Color = Color.FromArgb(46, 125, 50)
    Public ReadOnly Primary As Color = Color.FromArgb(46, 125, 50)
    Public ReadOnly PrimaryDark As Color = Color.FromArgb(27, 94, 32)
    Public ReadOnly PrimaryLight As Color = Color.FromArgb(232, 240, 233)
    Public ReadOnly Accent As Color = Color.FromArgb(249, 168, 37)
    Public ReadOnly Background As Color = Color.FromArgb(244, 246, 243)
    Public ReadOnly TextDark As Color = Color.FromArgb(33, 37, 41)
    Public ReadOnly Muted As Color = Color.FromArgb(108, 117, 125)
    Public ReadOnly Danger As Color = Color.FromArgb(198, 40, 40)
    Public ReadOnly Warning As Color = Color.FromArgb(230, 126, 0)
    Public ReadOnly Info As Color = Color.FromArgb(21, 101, 192)
    Public ReadOnly Border As Color = Color.FromArgb(214, 220, 214)
    Public ReadOnly ChartPalette As Color() = {
        Color.FromArgb(46, 125, 50), Color.FromArgb(249, 168, 37), Color.FromArgb(0, 121, 107),
        Color.FromArgb(94, 53, 177), Color.FromArgb(21, 101, 192), Color.FromArgb(198, 40, 40),
        Color.FromArgb(109, 76, 65), Color.FromArgb(0, 151, 167), Color.FromArgb(124, 179, 66)}

    ''' <summary>Philippine peso sign (U+20B1).</summary>
    Public ReadOnly Peso As String = ChrW(&H20B1)

    Private ReadOnly Ph As CultureInfo = CultureInfo.InvariantCulture

    ' ---------------- formatting ----------------

    Public Function Money(value As Decimal) As String
        If value = Math.Truncate(value) Then Return Peso & value.ToString("#,##0", Ph)
        Return Peso & value.ToString("#,##0.00", Ph)
    End Function

    Public Function Number(value As Double) As String
        If value = Math.Truncate(value) Then Return value.ToString("#,##0", Ph)
        Return value.ToString("#,##0.0#", Ph)
    End Function

    Public Function Quantity(value As Double, unit As String) As String
        Return Number(value) & If(String.IsNullOrEmpty(unit), "", " " & unit)
    End Function

    ' ---------------- control styling ----------------

    Public Sub StyleGrid(dgv As DataGridView)
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AllowUserToResizeRows = False
        dgv.ReadOnly = True
        dgv.MultiSelect = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.RowHeadersVisible = False
        dgv.BackgroundColor = Color.White
        dgv.BorderStyle = BorderStyle.None
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.GridColor = Color.FromArgb(230, 234, 230)
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        ' Sizes follow Windows display scaling (100% / 125% / 150%).
        Dim scale As Single
        Using g As Graphics = dgv.CreateGraphics()
            scale = g.DpiX / 96.0F
        End Using
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv.RowTemplate.Height = CInt(30 * scale)
        With dgv.ColumnHeadersDefaultCellStyle
            .BackColor = PrimaryDark
            .ForeColor = Color.White
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            .Padding = New Padding(6, 4, 0, 4)
            .SelectionBackColor = PrimaryDark
            .WrapMode = DataGridViewTriState.False   ' headers stay on one line
        End With
        With dgv.DefaultCellStyle
            .Font = New Font("Segoe UI", 9.5F)
            .ForeColor = TextDark
            .SelectionBackColor = Color.FromArgb(200, 230, 201)
            .SelectionForeColor = TextDark
            .Padding = New Padding(6, 0, 0, 0)
        End With
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 247)
    End Sub

    ''' <summary>Highlights the active "chip" in a group of filter buttons.</summary>
    Public Sub SetActiveChip(active As Button, ParamArray group() As Button)
        For Each b As Button In group
            Dim isActive As Boolean = b Is active
            b.BackColor = If(isActive, PrimaryLight, Color.White)
            b.ForeColor = If(isActive, PrimaryDark, TextDark)
            b.FlatAppearance.BorderColor = If(isActive, Primary, Border)
            b.Font = New Font("Segoe UI", 10.0F, If(isActive, FontStyle.Bold, FontStyle.Regular))
        Next
    End Sub

    ' Win32 "cue banner" = grey placeholder text inside a TextBox (Windows Vista+).
    Private Declare Unicode Function SendMessage Lib "user32.dll" Alias "SendMessageW" (
        ByVal hWnd As IntPtr, ByVal msg As Integer, ByVal wParam As IntPtr, ByVal lParam As String) As IntPtr
    Private Const EM_SETCUEBANNER As Integer = &H1501

    Public Sub SetPlaceholder(box As TextBox, text As String)
        Try
            SendMessage(box.Handle, EM_SETCUEBANNER, New IntPtr(1), text)
        Catch
            ' Not supported on this platform - ignore (purely cosmetic).
        End Try
    End Sub

    ''' <summary>Applies the shared look to a chart control.</summary>
    Public Sub StyleChart(chart As DataVisualization.Charting.Chart, title As String)
        chart.BackColor = Color.White
        chart.Titles.Clear()
        Dim t As New DataVisualization.Charting.Title(title)
        t.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        t.ForeColor = TextDark
        t.Alignment = ContentAlignment.TopLeft
        chart.Titles.Add(t)
        If chart.ChartAreas.Count > 0 Then
            Dim area As DataVisualization.Charting.ChartArea = chart.ChartAreas(0)
            area.BackColor = Color.White
            area.AxisX.MajorGrid.Enabled = False
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(232, 236, 232)
            area.AxisX.LabelStyle.Font = New Font("Segoe UI", 8.5F)
            area.AxisY.LabelStyle.Font = New Font("Segoe UI", 8.5F)
            area.AxisX.LineColor = Border
            area.AxisY.LineColor = Border
            area.AxisX.MajorTickMark.LineColor = Border
            area.AxisY.MajorTickMark.LineColor = Border
            area.AxisX.Interval = 1
            area.AxisX.IsLabelAutoFit = True
        End If
        If chart.Legends.Count > 0 Then
            chart.Legends(0).Font = New Font("Segoe UI", 8.5F)
            chart.Legends(0).Docking = DataVisualization.Charting.Docking.Bottom
            chart.Legends(0).Alignment = StringAlignment.Center
        End If
    End Sub

    Public Sub ShowError(message As String, ex As Exception)
        MessageBox.Show(message & Environment.NewLine & Environment.NewLine & "Details: " & ex.Message,
                        "Tree Yield System", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Public Sub ShowInfo(message As String)
        MessageBox.Show(message, "Tree Yield System", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Sub ShowWarning(message As String)
        MessageBox.Show(message, "Tree Yield System", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Function Confirm(message As String) As Boolean
        Return MessageBox.Show(message, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                               MessageBoxDefaultButton.Button2) = DialogResult.Yes
    End Function

End Module