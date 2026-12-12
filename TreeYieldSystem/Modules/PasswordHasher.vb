Imports System.Security.Cryptography
Imports System.Text

''' <summary>Password hashing (SHA-256). Plain-text passwords are never stored.</summary>
Public Module PasswordHasher

    Public Function HashPassword(plainText As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha.ComputeHash(Encoding.UTF8.GetBytes(If(plainText, "")))
            Dim sb As New StringBuilder(bytes.Length * 2)
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

End Module

''' <summary>Holds the account that is currently signed in.</summary>
Public Module Session
    Public Property UserId As Integer
    Public Property Username As String = ""
    Public Property FullName As String = ""
    Public Property Role As String = ""

    Public ReadOnly Property IsAdmin As Boolean
        Get
            Return String.Equals(Role, UserRoles.Admin, StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Sub SignIn(row As DataRow)
        UserId = Db.ToInt(row("user_id"))
        Username = Db.ToStr(row("username"))
        FullName = Db.ToStr(row("full_name"))
        Role = Db.ToStr(row("role"))
    End Sub

    Public Sub Clear()
        UserId = 0
        Username = ""
        FullName = ""
        Role = ""
    End Sub
End Module
