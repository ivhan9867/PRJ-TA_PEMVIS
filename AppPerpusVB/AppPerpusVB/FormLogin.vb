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
        Dim lnkDb As New LinkLabel With {
            .Text = "Pengaturan Koneksi Database", .AutoSize = True,
            .LinkColor = Theme.TextMuted, .ActiveLinkColor = Theme.Teal,
            .Font = New Font("Segoe UI", 8.5F), .Location = New Point(50, 360)}
        AddHandler lnkDb.LinkClicked, Sub(s, e) BukaPengaturanDb()
        left.Controls.AddRange(New Control() {lblHello, lblSub, lblInst, lblUser, txtUsername, lblPass, txtPassword, chkShow, btnLogin, lnkDb})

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
                       "dan pengaturan koneksi sudah benar (klik 'Pengaturan Koneksi Database')." & vbCrLf & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub BukaPengaturanDb()
        Using dlg As New Form With {
            .Text = "Pengaturan Koneksi MySQL",
            .ClientSize = New Size(420, 290),
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .StartPosition = FormStartPosition.CenterParent,
            .MaximizeBox = False, .MinimizeBox = False,
            .BackColor = Color.White, .Font = Theme.BaseFont}
            Dim t As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .Padding = New Padding(20)}
            t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 115.0F))
            t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

            Dim txtHost As New TextBox With {.Text = Db.Host, .Dock = DockStyle.Fill}
            Dim txtPort As New TextBox With {.Text = Db.Port, .Dock = DockStyle.Fill}
            Dim txtDb As New TextBox With {.Text = Db.DatabaseName, .Dock = DockStyle.Fill}
            Dim txtUser As New TextBox With {.Text = Db.DbUser, .Dock = DockStyle.Fill}
            Dim txtPass As New TextBox With {.Text = Db.DbPassword, .Dock = DockStyle.Fill, .UseSystemPasswordChar = True}

            Dim rows As (String, Control)() = {
                ("Host", txtHost), ("Port", txtPort), ("Database", txtDb),
                ("User", txtUser), ("Password", txtPass)
            }
            For i As Integer = 0 To rows.Length - 1
                t.Controls.Add(New Label With {.Text = rows(i).Item1, .AutoSize = True, .ForeColor = Theme.TextMuted, .Margin = New Padding(0, 6, 8, 6)}, 0, i)
                rows(i).Item2.Margin = New Padding(0, 3, 0, 6)
                t.Controls.Add(rows(i).Item2, 1, i)
            Next

            Dim pnlBtn As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(0, 10, 0, 0)}
            Dim btnSimpan As Button = Theme.MakeButton("SIMPAN", Theme.Teal, 100)
            Dim btnTes As Button = Theme.MakeButton("TES KONEKSI", Theme.Gray, 130)
            pnlBtn.Controls.Add(btnSimpan)
            pnlBtn.Controls.Add(btnTes)
            t.Controls.Add(pnlBtn, 0, rows.Length)
            t.SetColumnSpan(pnlBtn, 2)
            dlg.Controls.Add(t)

            AddHandler btnTes.Click,
                Sub(s2, e2)
                    Dim err As String = ""
                    If Db.TestConnection(txtHost.Text, txtPort.Text, txtDb.Text, txtUser.Text, txtPass.Text, err) Then
                        Theme.Info("Koneksi ke database '" & txtDb.Text.Trim() & "' berhasil!")
                    Else
                        Theme.Fail("Koneksi gagal:" & vbCrLf & err)
                    End If
                End Sub
            AddHandler btnSimpan.Click,
                Sub(s2, e2)
                    Db.SimpanConfig(txtHost.Text, txtPort.Text, txtDb.Text, txtUser.Text, txtPass.Text)
                    Theme.Toast("Konfigurasi database disimpan")
                    dlg.DialogResult = DialogResult.OK
                End Sub
            dlg.ShowDialog(Me)
        End Using
    End Sub

End Class
