Imports System.Windows.Forms

Public Module Program

    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException)
        AddHandler Application.ThreadException,
            Sub(sender As Object, e As System.Threading.ThreadExceptionEventArgs)
                MessageBox.Show(e.Exception.Message, "Terjadi kesalahan",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Sub

        Do
            Dim login As New FormLogin()
            If login.ShowDialog() <> DialogResult.OK Then Exit Do
            login.Dispose()

            Dim menu As New MenuUtama()
            Application.Run(menu)
            Dim logout As Boolean = menu.LogoutRequested
            menu.Dispose()
            Session.Reset()
            If Not logout Then Exit Do
        Loop
    End Sub

End Module
