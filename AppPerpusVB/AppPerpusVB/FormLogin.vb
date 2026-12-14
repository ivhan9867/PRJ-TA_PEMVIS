Imports System.Drawing.Drawing2D
Imports MySqlConnector

Public Class FormLogin
    Inherits Form

    Private ReadOnly txtUsername As New TextBox With {.Width = 310, .Font = New Font("Segoe UI", 10.5F), .PlaceholderText = "Masukkan username"}
    Private ReadOnly txtPassword As New TextBox With {.Width = 310, .Font = New Font("Segoe UI", 10.5F), .PlaceholderText = "Masukkan password", .UseSystemPasswordChar = True}
    Private ReadOnly chkShow As New CheckBox With {.Text = "Tampilkan password", .AutoSize = True, .ForeColor = Theme.TextMuted}
    Private ReadOnly btnLogin As Button = Theme.MakeButton("MASUK KE SISTEM", Theme.Teal, 310)

    Public Sub New()
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Text = "Login - App Perpustakaan"
        ClientSize = New Size(840, 470)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        StartPosition = FormStartPosition.CenterScreen
        BackColor = Color.White
        Font = Theme.BaseFont

        Dim logo As Image = Theme.LoadImage("LogoAppPerpus.png")
        If logo IsNot Nothing Then Icon = Icon.FromHandle(DirectCast(logo, Bitmap).GetHicon())

        ' ---- sisi kiri: panel gradient branding + ilustrasi vektor ----
        Dim left As New Panel With {.Dock = DockStyle.Left, .Width = 390}
        AddHandler left.Paint,
            Sub(s, e)
                Dim g As Graphics = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                Using br As New LinearGradientBrush(left.ClientRectangle, Color.FromArgb(24, 68, 156), Theme.SidebarBack, 135.0F)
                    g.FillRectangle(br, left.ClientRectangle)
                End Using
                ' Ornamen lingkaran lembut + aksen Coral Red + glow belakang ilustrasi vektor
                Using cBr As New SolidBrush(Color.FromArgb(20, 255, 255, 255)),
                      coralOrb As New SolidBrush(Color.FromArgb(55, Theme.Coral)),
                      glowBr As New SolidBrush(Color.FromArgb(28, 255, 255, 255))
                    g.FillEllipse(cBr, -60, -60, 210, 210)
                    g.FillEllipse(coralOrb, 260, 340, 170, 170)
                    g.FillEllipse(glowBr, 45, 118, 300, 235)
                End Using
            End Sub

        Dim lblApp As New Label With {
            .Text = "App Perpustakaan", .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 18.0F, FontStyle.Bold),
            .AutoSize = False, .Size = New Size(350, 34), .Location = New Point(20, 28),
            .TextAlign = ContentAlignment.MiddleCenter, .BackColor = Color.Transparent}
        Dim lblInst As New Label With {
            .Text = LaporanInfo.Unit & " - " & LaporanInfo.Universitas,
            .ForeColor = Color.FromArgb(215, 245, 245),
            .Font = New Font("Segoe UI", 9.0F),
            .AutoSize = False, .Size = New Size(350, 24), .Location = New Point(20, 64),
            .TextAlign = ContentAlignment.MiddleCenter, .BackColor = Color.Transparent}
        Dim picVector As New PictureBox With {
            .Image = Theme.LoadImage("BackgroundImage.png"),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .Size = New Size(330, 255), .Location = New Point(30, 102),
            .BackColor = Color.Transparent}
        Dim lblDesc As New Label With {
            .Text = "Kelola koleksi buku, anggota, transaksi" & vbCrLf & "peminjaman & laporan secara terpadu.",
            .ForeColor = Color.FromArgb(190, 230, 230),
            .Font = New Font("Segoe UI", 9.0F),
            .AutoSize = False, .Size = New Size(350, 44), .Location = New Point(20, 386),
            .TextAlign = ContentAlignment.MiddleCenter, .BackColor = Color.Transparent}
        left.Controls.AddRange(New Control() {lblApp, lblInst, picVector, lblDesc})

        ' ---- sisi kanan: form login ----
        Dim right As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}
        Dim lblHello As New Label With {.Text = "Selamat Datang", .Font = New Font("Segoe UI", 19.0F, FontStyle.Bold), .ForeColor = Theme.TextDark, .AutoSize = True, .Location = New Point(72, 62)}
        Dim lblSub As New Label With {.Text = "Silakan masuk menggunakan akun petugas Anda", .ForeColor = Theme.TextMuted, .AutoSize = True, .Location = New Point(74, 102)}
        Dim lblUser As New Label With {.Text = "Username", .ForeColor = Theme.TextDark, .Font = Theme.BoldFont, .AutoSize = True, .Location = New Point(74, 152)}
        txtUsername.Location = New Point(74, 178)
        Dim lblPass As New Label With {.Text = "Password", .ForeColor = Theme.TextDark, .Font = Theme.BoldFont, .AutoSize = True, .Location = New Point(74, 224)}
        txtPassword.Location = New Point(74, 250)
        chkShow.Location = New Point(74, 288)
        btnLogin.Height = 42
        btnLogin.Location = New Point(74, 328)
        Dim lnkDb As New LinkLabel With {
            .Text = "Pengaturan Koneksi Database", .AutoSize = True,
            .LinkColor = Theme.TextMuted, .ActiveLinkColor = Theme.Teal,
            .Font = New Font("Segoe UI", 8.5F), .Location = New Point(74, 392)}
        AddHandler lnkDb.LinkClicked, Sub(s, e) BukaPengaturanDb()
        right.Controls.AddRange(New Control() {lblHello, lblSub, lblUser, txtUsername, lblPass, txtPassword, chkShow, btnLogin, lnkDb})

        Controls.Add(right)
        Controls.Add(left)

        AcceptButton = btnLogin
        AddHandler chkShow.CheckedChanged, Sub(s, e) txtPassword.UseSystemPasswordChar = Not chkShow.Checked
        AddHandler btnLogin.Click, Sub(s, e) ProsesLogin()
        Theme.FadeInForm(Me)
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
