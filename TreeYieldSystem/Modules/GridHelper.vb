Imports System.IO
Imports System.Text

''' <summary>DataGridView helpers: column setup, search filtering and CSV export.</summary>
Public Module GridHelper

    ''' <summary>
    ''' Shows only the listed columns, in the given order, with friendly headers.
    ''' Each spec is "column_name=Header Text" (optionally "=Header|N2" for a number format).
    ''' </summary>
    Public Sub SetColumns(dgv As DataGridView, ParamArray specs() As String)
        For Each col As DataGridViewColumn In dgv.Columns
            col.Visible = False
        Next
        Dim order As Integer = 0
        For Each spec As String In specs
            Dim parts As String() = spec.Split("="c)
            Dim name As String = parts(0)
            If Not dgv.Columns.Contains(name) Then Continue For
            Dim col As DataGridViewColumn = dgv.Columns(name)
            Dim header As String = If(parts.Length > 1, parts(1), name)
            Dim fmt As String = ""
            If header.Contains("|") Then
                fmt = header.Substring(header.IndexOf("|"c) + 1)
                header = header.Substring(0, header.IndexOf("|"c))
            End If
            col.HeaderText = header
            col.Visible = True
            col.DisplayIndex = order
            col.SortMode = DataGridViewColumnSortMode.Automatic
            If fmt <> "" Then
                col.DefaultCellStyle.Format = fmt
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            order += 1
        Next
        ' Re-apply Fill so the visible columns stretch across the grid width.
        FitColumns(dgv)
    End Sub

    ''' <summary>
    ''' Fills the grid width, but never makes a column narrower than its header or
    ''' its longest value (a horizontal scroll bar appears instead of "..." cut-offs).
    ''' </summary>
    Public Sub FitColumns(dgv As DataGridView)
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        For Each col As DataGridViewColumn In dgv.Columns
            If Not col.Visible Then Continue For
            col.MinimumWidth = Math.Max(30, col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, True) + 6)
        Next
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    ''' <summary>Escapes user text for use inside a DataView.RowFilter LIKE expression.</summary>
    Public Function EscapeLike(text As String) As String
        Dim sb As New StringBuilder()
        For Each c As Char In If(text, "")
            Select Case c
                Case "["c, "]"c, "*"c, "%"c
                    sb.Append("[").Append(c).Append("]")
                Case "'"c
                    sb.Append("''")
                Case Else
                    sb.Append(c)
            End Select
        Next
        Return sb.ToString()
    End Function

    ''' <summary>Builds "(col1 LIKE '%x%' OR col2 LIKE '%x%')" for a quick search box.</summary>
    Public Function SearchFilter(text As String, ParamArray columns() As String) As String
        If String.IsNullOrWhiteSpace(text) Then Return ""
        Dim t As String = EscapeLike(text.Trim())
        Dim parts As New List(Of String)
        For Each c As String In columns
            parts.Add("Convert([" & c & "], 'System.String') LIKE '%" & t & "%'")
        Next
        Return "(" & String.Join(" OR ", parts) & ")"
    End Function

    Public Function CombineFilters(ParamArray filters() As String) As String
        Return String.Join(" AND ", filters.Where(Function(f) Not String.IsNullOrWhiteSpace(f)))
    End Function

    ''' <summary>Exports the visible columns/rows of a grid to a CSV file (opens in Excel).</summary>
    Public Sub ExportCsv(dgv As DataGridView, suggestedName As String)
        If dgv.Rows.Count = 0 Then
            Theme.ShowWarning("There are no rows to export.")
            Return
        End If
        Using dlg As New SaveFileDialog()
            dlg.Filter = "CSV file (*.csv)|*.csv"
            dlg.FileName = suggestedName & "_" & Date.Now.ToString("yyyyMMdd") & ".csv"
            If dlg.ShowDialog() <> DialogResult.OK Then Return
            Try
                Dim cols As List(Of DataGridViewColumn) = VisibleColumns(dgv)
                Dim sb As New StringBuilder()
                sb.AppendLine(String.Join(",", cols.Select(Function(c) Csv(c.HeaderText))))
                For Each row As DataGridViewRow In dgv.Rows
                    sb.AppendLine(String.Join(",", cols.Select(Function(c) Csv(Convert.ToString(row.Cells(c.Index).FormattedValue)))))
                Next
                ' UTF-8 with BOM so Excel shows the peso sign correctly.
                File.WriteAllText(dlg.FileName, sb.ToString(), New UTF8Encoding(True))
                Theme.ShowInfo("Exported " & dgv.Rows.Count & " rows to:" & Environment.NewLine & dlg.FileName)
            Catch ex As Exception
                Theme.ShowError("The file could not be saved. Is it open in Excel?", ex)
            End Try
        End Using
    End Sub

    Public Function VisibleColumns(dgv As DataGridView) As List(Of DataGridViewColumn)
        Return dgv.Columns.Cast(Of DataGridViewColumn)().
            Where(Function(c) c.Visible).
            OrderBy(Function(c) c.DisplayIndex).ToList()
    End Function

    Private Function Csv(value As String) As String
        Dim v As String = If(value, "")
        If v.Contains(",") OrElse v.Contains("""") OrElse v.Contains(vbLf) Then
            Return """" & v.Replace("""", """""") & """"
        End If
        Return v
    End Function

End Module