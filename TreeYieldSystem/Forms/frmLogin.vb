Public Class frmLogin

    Private _attempts As Integer

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.SetPlaceholder(txtUsername, "Enter username")
        Theme.SetPlaceholder(txtPassword, "Enter password")
        lblError.Text = ""
    End Sub

    Private Sub frmLogin_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        txtUsername.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblError.Text = ""
        If txtUsername.Text.Trim() = "" Then
            lblError.Text = "Please enter your username."
            txtUsername.Focus()
            Return
        End If
        If txtPassword.Text = "" Then
            lblError.Text = "Please enter your password."
            txtPassword.Focus()
            Return
        End If

        Try
            Cursor = Cursors.WaitCursor
            Dim user As DataRow = UserRepository.Authenticate(txtUsername.Text, txtPassword.Text)
            If user Is Nothing Then
                _attempts += 1
                lblError.Text = "Invalid username or password. (Attempt " & _attempts & " of 5)"
                txtPassword.SelectAll()
                txtPassword.Focus()
                If _attempts >= 5 Then
                    Theme.ShowWarning("Too many failed attempts. The program will now close.")
                    DialogResult = DialogResult.Cancel
                End If
                Return
            End If
            Session.SignIn(user)
            DialogResult = DialogResult.OK
        Catch ex As Exception
            Theme.ShowError("Could not sign in.", ex)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        DialogResult = DialogResult.Cancel
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub Inputs_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged, txtPassword.TextChanged
        lblError.Text = ""
    End Sub

End Class
