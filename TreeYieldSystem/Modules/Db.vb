Imports System.Data.OleDb
Imports System.IO

''' <summary>
''' Central data-access helper for the MS Access (.mdb) database.
''' Every query in the system goes through here and always uses
''' parameterized commands (?) to prevent SQL injection.
''' </summary>
Public Module Db

    Public Const DatabaseFileName As String = "TreeDB.mdb"

    ' Jet 4.0 is built into 32-bit Windows; ACE is used as fallback (MS Office installed).
    Private ReadOnly CandidateProviders As String() = {
        "Microsoft.Jet.OLEDB.4.0",
        "Microsoft.ACE.OLEDB.12.0",
        "Microsoft.ACE.OLEDB.16.0"}

    Private _provider As String = CandidateProviders(0)

    ''' <summary>Full path of TreeDB.mdb (same folder as the .exe).</summary>
    Public ReadOnly Property DatabasePath As String
        Get
            Return Path.Combine(Application.StartupPath, DatabaseFileName)
        End Get
    End Property

    Public ReadOnly Property ProviderName As String
        Get
            Return _provider
        End Get
    End Property

    Public ReadOnly Property ConnectionString As String
        Get
            Return "Provider=" & _provider & ";Data Source=" & DatabasePath & ";Persist Security Info=False;"
        End Get
    End Property

    ''' <summary>Finds an installed OLE DB provider that can open .mdb files.</summary>
    Public Sub DetectProvider()
        For Each p As String In CandidateProviders
            If Type.GetTypeFromProgID(p) IsNot Nothing Then
                _provider = p
                Return
            End If
        Next
        Throw New InvalidOperationException(
            "No MS Access database provider was found on this computer." & Environment.NewLine &
            "Make sure the project Platform Target is x86 (Jet 4.0 is 32-bit only), or install the " &
            "Microsoft Access Database Engine.")
    End Sub

    Public Function GetConnection() As OleDbConnection
        Return New OleDbConnection(ConnectionString)
    End Function

    ''' <summary>Runs a SELECT and returns the rows as a DataTable.</summary>
    Public Function GetTable(sql As String, ParamArray params() As Object) As DataTable
        Using con As OleDbConnection = GetConnection()
            Using cmd As New OleDbCommand(sql, con)
                AddParameters(cmd, params)
                Using da As New OleDbDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    Return dt
                End Using
            End Using
        End Using
    End Function

    ''' <summary>Runs INSERT / UPDATE / DELETE and returns the affected row count.</summary>
    Public Function Execute(sql As String, ParamArray params() As Object) As Integer
        Using con As OleDbConnection = GetConnection()
            con.Open()
            Using cmd As New OleDbCommand(sql, con)
                AddParameters(cmd, params)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ''' <summary>Runs a query that returns a single value.</summary>
    Public Function Scalar(sql As String, ParamArray params() As Object) As Object
        Using con As OleDbConnection = GetConnection()
            con.Open()
            Using cmd As New OleDbCommand(sql, con)
                AddParameters(cmd, params)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    ''' <summary>Runs an INSERT and returns the new AutoNumber (@@IDENTITY).</summary>
    Public Function InsertAndGetId(sql As String, ParamArray params() As Object) As Integer
        Using con As OleDbConnection = GetConnection()
            con.Open()
            Using cmd As New OleDbCommand(sql, con)
                AddParameters(cmd, params)
                cmd.ExecuteNonQuery()
            End Using
            Using idCmd As New OleDbCommand("SELECT @@IDENTITY", con)
                Return Convert.ToInt32(idCmd.ExecuteScalar())
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Runs several commands as one unit of work. If any command fails,
    ''' everything is rolled back so the database is never left half-updated.
    ''' </summary>
    Public Sub RunInTransaction(work As Action(Of OleDbConnection, OleDbTransaction))
        Using con As OleDbConnection = GetConnection()
            con.Open()
            Using tx As OleDbTransaction = con.BeginTransaction()
                Try
                    work(con, tx)
                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    ''' <summary>Executes one command inside an open transaction.</summary>
    Public Function ExecuteIn(con As OleDbConnection, tx As OleDbTransaction, sql As String,
                              ParamArray params() As Object) As Integer
        Using cmd As New OleDbCommand(sql, con, tx)
            AddParameters(cmd, params)
            Return cmd.ExecuteNonQuery()
        End Using
    End Function

    Private Sub AddParameters(cmd As OleDbCommand, params() As Object)
        If params Is Nothing Then Return
        For i As Integer = 0 To params.Length - 1
            Dim value As Object = params(i)
            Dim p As New OleDbParameter("@p" & i.ToString(), If(value, DBNull.Value))
            ' Explicit types avoid the classic "Data type mismatch in criteria expression" error.
            If TypeOf value Is Date Then
                p.OleDbType = OleDbType.Date
                p.Value = CDate(value).Date
            ElseIf TypeOf value Is Decimal Then
                p.OleDbType = OleDbType.Currency
            ElseIf TypeOf value Is Double Then
                p.OleDbType = OleDbType.Double
            ElseIf TypeOf value Is Integer Then
                p.OleDbType = OleDbType.Integer
            ElseIf TypeOf value Is String Then
                p.OleDbType = OleDbType.VarWChar
            End If
            cmd.Parameters.Add(p)
        Next
    End Sub

    ' ---------- safe conversion helpers (DBNull aware) ----------

    Public Function ToInt(value As Object) As Integer
        If value Is Nothing OrElse Convert.IsDBNull(value) Then Return 0
        Return Convert.ToInt32(value)
    End Function

    Public Function ToDbl(value As Object) As Double
        If value Is Nothing OrElse Convert.IsDBNull(value) Then Return 0
        Return Convert.ToDouble(value)
    End Function

    Public Function ToDec(value As Object) As Decimal
        If value Is Nothing OrElse Convert.IsDBNull(value) Then Return 0D
        Return Convert.ToDecimal(value)
    End Function

    Public Function ToStr(value As Object) As String
        If value Is Nothing OrElse Convert.IsDBNull(value) Then Return ""
        Return Convert.ToString(value)
    End Function

    ''' <summary>Returns Nothing (saved as NULL) for blank text.</summary>
    Public Function NullIfBlank(text As String) As Object
        If String.IsNullOrWhiteSpace(text) Then Return Nothing
        Return text.Trim()
    End Function

End Module
