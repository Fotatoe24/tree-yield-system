Imports System.Drawing.Printing

''' <summary>Prints any DataGridView as a simple paged report (with Print Preview).</summary>
Public Class GridPrinter

    Private ReadOnly _grid As DataGridView
    Private ReadOnly _title As String
    Private _rowIndex As Integer
    Private _page As Integer

    Private Sub New(grid As DataGridView, title As String)
        _grid = grid
        _title = title
    End Sub

    Public Shared Sub Preview(grid As DataGridView, title As String)
        If grid.Rows.Count = 0 Then
            Theme.ShowWarning("There is nothing to print.")
            Return
        End If
        Dim printer As New GridPrinter(grid, title)
        Using doc As New PrintDocument()
            doc.DocumentName = title
            doc.DefaultPageSettings.Landscape = True
            doc.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)
            AddHandler doc.BeginPrint, AddressOf printer.OnBeginPrint
            AddHandler doc.PrintPage, AddressOf printer.OnPrintPage
            Using dlg As New PrintPreviewDialog()
                dlg.Document = doc
                dlg.Width = 1000
                dlg.Height = 700
                dlg.StartPosition = FormStartPosition.CenterScreen
                dlg.ShowDialog()
            End Using
        End Using
    End Sub

    Private Sub OnBeginPrint(sender As Object, e As PrintEventArgs)
        _rowIndex = 0
        _page = 0
    End Sub

    Private Sub OnPrintPage(sender As Object, e As PrintPageEventArgs)
        _page += 1
        Dim g As Graphics = e.Graphics
        Dim bounds As Rectangle = e.MarginBounds
        Dim y As Single = bounds.Top

        Using titleFont As New Font("Segoe UI", 14, FontStyle.Bold),
              subFont As New Font("Segoe UI", 8.5F),
              headFont As New Font("Segoe UI", 9, FontStyle.Bold),
              bodyFont As New Font("Segoe UI", 9),
              headBrush As New SolidBrush(Theme.PrimaryDark),
              linePen As New Pen(Color.FromArgb(210, 215, 210))

            g.DrawString(_title, titleFont, Brushes.Black, bounds.Left, y)
            y += titleFont.GetHeight(g) + 2
            g.DrawString("Tree Yield Database & Calculator System  |  Printed " & Date.Now.ToString("MMMM dd, yyyy hh:mm tt") &
                         "  |  Page " & _page, subFont, Brushes.DimGray, bounds.Left, y)
            y += subFont.GetHeight(g) + 10

            Dim cols As List(Of DataGridViewColumn) = GridHelper.VisibleColumns(_grid)
            Dim totalWidth As Integer = Math.Max(1, cols.Sum(Function(c) c.Width))
            Dim widths As Single() = cols.Select(Function(c) CSng(bounds.Width * c.Width / totalWidth)).ToArray()
            Dim rowHeight As Single = bodyFont.GetHeight(g) + 8

            ' header row
            g.FillRectangle(headBrush, bounds.Left, y, bounds.Width, rowHeight)
            Dim x As Single = bounds.Left
            For i As Integer = 0 To cols.Count - 1
                g.DrawString(cols(i).HeaderText, headFont, Brushes.White, New RectangleF(x + 4, y + 4, widths(i) - 6, rowHeight))
                x += widths(i)
            Next
            y += rowHeight

            ' data rows
            Using fmt As New StringFormat() With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
                While _rowIndex < _grid.Rows.Count
                    If y + rowHeight > bounds.Bottom Then
                        e.HasMorePages = True
                        Return
                    End If
                    Dim row As DataGridViewRow = _grid.Rows(_rowIndex)
                    x = bounds.Left
                    For i As Integer = 0 To cols.Count - 1
                        Dim text As String = Convert.ToString(row.Cells(cols(i).Index).FormattedValue)
                        g.DrawString(text, bodyFont, Brushes.Black, New RectangleF(x + 4, y + 4, widths(i) - 6, rowHeight), fmt)
                        x += widths(i)
                    Next
                    y += rowHeight
                    g.DrawLine(linePen, bounds.Left, y, bounds.Right, y)
                    _rowIndex += 1
                End While
            End Using
            g.DrawString("Total rows: " & _grid.Rows.Count, subFont, Brushes.DimGray, bounds.Left, y + 8)
        End Using
        e.HasMorePages = False
    End Sub

End Class
