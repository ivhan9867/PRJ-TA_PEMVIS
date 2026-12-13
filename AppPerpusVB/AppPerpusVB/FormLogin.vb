Imports MySqlConnector

Public Class FormLogin
    Inherits Form

    Private ReadOnly txtUsername As New TextBox With {.Width = 300, .Font = Theme.BaseFont, .PlaceholderText = "Masukkan username"}
    Private ReadOnly txtPassword As New TextBox With {.Width = 300, .Font = Theme.BaseFont, .PlaceholderText = "Masukkan password", .UseSystemPasswordChar = True}
    Private ReadOnly chkShow As New CheckBox With {.Text = "Tampilkan password", .AutoSize = True, .ForeColor = Theme.TextMuted}
    Private ReadOnly btnLogin As Button = Theme.MakeButton("LOGIN", Theme.Teal, 300)

    Public Sub New()
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Text = "Login - App Perpustakaan"
        ClientSize = New Size(780, 420)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        StartPosition = FormStartPosition.CenterScreen
        BackColor = Color.White
        Font = Theme.BaseFont

        Dim logo As Image = Theme.LoadImage("LogoAppPerpus.png")
        If logo IsNot Nothing Then Icon = Icon.FromHandle(DirectCast(logo, Bitmap).GetHicon())

        ' sisi kiri: form
        Dim left As New Panel With {.Dock = DockStyle.Left, .Width = 400, .BackColor = Color.White}
        Dim lblHello As New Label With {.Text = "Selamat Datang", .Font = Theme.TitleFont, .ForeColor = Theme.Teal, .AutoSize = True, .Location = New Point(50, 50)}
        Dim lblSub As New Label With {.Text = "Silakan login untuk masuk ke App Perpustakaan", .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(52, 90)}
        Dim lblInst As New Label With {.Text = LaporanInfo.Instansi, .ForeColor = Theme.Teal, .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .AutoSize = True, .Location = New Point(52, 110)}
        Dim lblUser As New Label With {.Text = "Username", .ForeColor = Theme.TextDark, .AutoSize = True, .Location = New Point(52, 140)}
        txtUsername.Location = New Point(50, 164)
        Dim lblPass As New Label With {.Text = "Password", .ForeColor = Theme.TextDark, .AutoSize = True, .Location = New Point(52, 205)}
        txtPassword.Location = New Point(50, 229)
        chkShow.Location = New Point(52, 264)
        btnLogin.Location = New Point(50, 305)
        left.Controls.AddRange(New Control() {lblHello, lblSub, lblInst, lblUser, txtUsername, lblPass, txtPassword, chkShow, btnLogin})

        ' sisi kanan: gambar
        Dim right As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.FromArgb(232, 246, 246)}
        Dim pic As New PictureBox With {.Dock = DockStyle.Fill, .SizeMode = PictureBoxSizeMode.Zoom, .Image = Theme.LoadImage("BackgroundImage.png")}
        right.Controls.Add(pic)

        Controls.Add(right)
        Controls.Add(left)

        AcceptButton = btnLogin
        AddHandler chkShow.CheckedChanged, Sub(s, e) txtPassword.UseSystemPasswordChar = Not chkShow.Checked
        AddHandler btnLogin.Click, Sub(s, e) ProsesLogin()
    End Sub

    Private Sub ProsesLogin()
        If txtUsername.Text.Trim() = "" Then
            Theme.Warn("Username tidak boleh kosong")
            txtUsername.Focus()
            Return
        End If
        If txtPassword.Text.Trim() = "" Then
            Theme.Warn("Password tidak boleh kosong")
            txtPassword.Focus()
            Return
        End If

        Try
            Dim dt As DataTable = Db.GetTable(
                "SELECT ID_User, Nama_User, Username, Level, Password FROM `user` WHERE Username = @u",
                Db.P("@u", txtUsername.Text))

            Dim r As DataRow = Nothing
            For Each cand As DataRow In dt.Rows
                If PasswordHasher.Verify(txtPassword.Text, cand("Password").ToString()) Then
                    r = cand
                    Exit For
                End If
            Next
            If r Is Nothing Then
                Theme.Warn("Username atau password salah")
                Return
            End If

            ' akun lama (MD5) otomatis di-upgrade ke hash yang lebih kuat
            If PasswordHasher.IsLegacy(r("Password").ToString()) Then
                Try
                    Db.Execute("UPDATE `user` SET Password = @p WHERE ID_User = @id",
                               Db.P("@p", PasswordHasher.Hash(txtPassword.Text)), Db.P("@id", r("ID_User").ToString()))
                Catch
                End Try
            End If

            Session.UserId = r("ID_User").ToString()
            Session.NamaUser = r("Nama_User").ToString()
            Session.Username = r("Username").ToString()
            Session.Level = r("Level").ToString()
            DbSchema.Pastikan()
            DialogResult = DialogResult.OK
        Catch ex As MySqlException
            Theme.Fail("Tidak dapat terhubung ke database." & vbCrLf & vbCrLf &
                       "Pastikan MySQL berjalan, database '" & Db.DatabaseName & "' sudah di-import, " &
                       "dan pengaturan koneksi di Db.vb sudah benar." & vbCrLf & vbCrLf & ex.Message)
        End Try
    End Sub

End Class
