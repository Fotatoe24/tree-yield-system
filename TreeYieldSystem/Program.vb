''' <summary>
''' Application entry point.
''' 1. Creates TreeDB.mdb on the first run.
''' 2. Shows the Login form.
''' 3. Opens the Main window; "Log Out" returns to step 2.
''' </summary>
Public Module Program

    <STAThread()>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
        AddHandler Application.ThreadException, AddressOf OnUnhandledException

        Try
            DatabaseSetup.EnsureDatabase()
        Catch ex As Exception
            Theme.ShowError("The database could not be opened or created:" & Environment.NewLine & Db.DatabasePath, ex)
            Return
        End Try

        Do
            Using login As New frmLogin()
                If login.ShowDialog() <> DialogResult.OK Then Exit Do
            End Using

            Using main As New frmMain()
                Application.Run(main)
                If Not main.LogoutRequested Then Exit Do
            End Using
            Session.Clear()
        Loop
    End Sub

    ''' <summary>Last line of defense: shows a friendly message instead of crashing.</summary>
    Private Sub OnUnhandledException(sender As Object, e As System.Threading.ThreadExceptionEventArgs)
        Theme.ShowError("An unexpected error occurred. Your last action may not have been saved.", e.Exception)
    End Sub

End Module
