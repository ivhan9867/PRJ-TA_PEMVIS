Imports System.Security.Cryptography

Friend Class ResetPasswordDialog
    Inherits Form

    Private ReadOnly txtPass As New TextBox With {.Width = 270, .Font = Theme.BoldFont}
    Private ReadOnly btnAcak As Button = Theme.MakeButton("ACAK", Theme.Gray, 90)
    Private ReadOnly btnSimpan As Button = Theme.MakeButton("SIMPAN", Theme.Teal, 120)
    Private ReadOnly btnBatal As Button = Theme.MakeButton("BATAL", Theme.Gray, 120)

    Public ReadOnly Property NewPassword As String
        Get
            Return txtPass.Text
        End Get
    End Property

    Public Sub New(nama As String, username As String)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Text = "Reset Password Petugas"
        ClientSize = New Size(440, 250)
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False
        BackColor = Color.White
        Font = Theme.BaseFont

        Dim lblJudul As New Label With {.Text = "Reset password petugas", .Font = Theme.SubTitleFont, .ForeColor = Theme.Teal, .AutoSize = True, .Location = New Point(24, 18)}
        Dim lblInfo As New Label With {.Text = nama & "  (" & username & ")", .Font = Theme.BoldFont, .ForeColor = Theme.TextDark, .AutoSize = True, .Location = New Point(26, 58)}
        Dim lblPw As New Label With {.Text = "Password baru", .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(26, 98)}
        txtPass.Location = New Point(24, 122)
        btnAcak.Location = New Point(304, 120)
        Dim lblHint As New Label With {
            .Text = "Minimal 6 karakter. Catat password ini lalu sampaikan ke petugas, dan sarankan menggantinya setelah login.",
            .ForeColor = Theme.TextMuted, .Font = New Font("Segoe UI", 8.5F), .Location = New Point(26, 158), .Size = New Size(390, 36)}
        btnSimpan.Location = New Point(24, 202)
        btnBatal.Location = New Point(154, 202)

        Controls.AddRange(New Control() {lblJudul, lblInfo, lblPw, txtPass, btnAcak, lblHint, btnSimpan, btnBatal})
        AcceptButton = btnSimpan
        CancelButton = btnBatal

        txtPass.Text = Acak()
        AddHandler btnAcak.Click, Sub(s, e) txtPass.Text = Acak()
        AddHandler btnSimpan.Click,
            Sub(s, e)
                If txtPass.Text.Length < 6 Then
                    Theme.Warn("Password minimal 6 karakter")
                    Return
                End If
                DialogResult = DialogResult.OK
            End Sub
        AddHandler btnBatal.Click, Sub(s, e) DialogResult = DialogResult.Cancel
    End Sub

    Private Shared Function Acak() As String
        Const chars As String = "ABCDEFGHJKMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789"
        Dim sb As New System.Text.StringBuilder()
        For i As Integer = 1 To 8
            sb.Append(chars(RandomNumberGenerator.GetInt32(chars.Length)))
        Next
        Return sb.ToString()
    End Function

End Class

''' <summary>Reset password petugas oleh Admin.</summary>
Public Module ResetPassword

    Public Sub Jalankan(owner As IWin32Window, idUser As String)
        If Not Session.IsAdmin Then
            Theme.Warn("Hanya Admin yang dapat mereset password.")
            Return
        End If
        Try
            Dim dt As DataTable = Db.GetTable("SELECT Nama_User, Username FROM `user` WHERE ID_User = @id", Db.P("@id", idUser))
            If dt.Rows.Count = 0 Then
                Theme.Warn("Data petugas tidak ditemukan")
                Return
            End If
            Dim nama As String = dt.Rows(0)("Nama_User").ToString()
            Dim uname As String = dt.Rows(0)("Username").ToString()

            Using dlg As New ResetPasswordDialog(nama, uname)
                If dlg.ShowDialog(owner) <> DialogResult.OK Then Return
                Dim pw As String = dlg.NewPassword
                Db.Execute("UPDATE `user` SET Password = @p WHERE ID_User = @id",
                           Db.P("@p", PasswordHasher.Hash(pw)), Db.P("@id", idUser))
                AuditLog.Catat("Reset password", "Petugas " & uname & " (" & idUser & ")")
                Theme.Info("Password petugas " & nama & " berhasil direset." & vbCrLf & vbCrLf &
                           "Password baru: " & pw & vbCrLf & vbCrLf &
                           "Sampaikan kepada petugas yang bersangkutan.")
            End Using
        Catch ex As Exception
            Theme.Fail("Reset password gagal." & vbCrLf & ex.Message)
        End Try
    End Sub

End Module
