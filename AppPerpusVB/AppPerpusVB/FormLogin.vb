Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports MySqlConnector

Public Class FormLogin
    Inherits Form

    Private ReadOnly txtUsername As New TextBox With {.BorderStyle = BorderStyle.None, .BackColor = Color.White, .ForeColor = Theme.TextDark, .PlaceholderText = "Masukkan username"}
    Private ReadOnly txtPassword As New TextBox With {.BorderStyle = BorderStyle.None, .BackColor = Color.White, .ForeColor = Theme.TextDark, .PlaceholderText = "Masukkan password", .PasswordChar = "•"c}
    Private ReadOnly chkShow As New CheckBox With {.Text = "Tampilkan password", .AutoSize = True, .ForeColor = Theme.TextMuted, .BackColor = Color.White}
    Private ReadOnly btnLogin As Button = Theme.MakeButton("LOGIN", Theme.SidebarBack, 152)
    Private ReadOnly btnKeluar As New OutlineButton("KELUAR", 152, 42)

    Private ReadOnly vectorImg As Image
    Private ReadOnly logoImg As Image
    Private activeField As Integer = 0 ' 0 = username, 1 = password
    Private animT As Single = 0.0F
    Private ReadOnly introTimer As New System.Windows.Forms.Timer With {.Interval = 16}

    Public Sub New()
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Text = "Login - App Perpustakaan"
        ClientSize = New Size(960, 560)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        StartPosition = FormStartPosition.CenterScreen
        BackColor = Color.White
        Font = Theme.BaseFont

        logoImg = Theme.LoadImage("LogoAppPerpus.png")
        vectorImg = Theme.LoadImage("BackgroundImage.png")
        If logoImg IsNot Nothing Then Icon = Icon.FromHandle(DirectCast(logoImg, Bitmap).GetHicon())

        Dim fx As Integer = 64

        ' ---- Input stack (ditempatkan tepat di dalam kartu bertumpuk yang digambar di OnPaint) ----
        txtUsername.Font = Theme.MediumFont(9.5F)
        txtUsername.Location = New Point(fx + 20, 252)
        txtUsername.Width = 294

        txtPassword.Font = Theme.UiFont(9.5F)
        txtPassword.Location = New Point(fx + 20, 316)
        txtPassword.Width = 294

        AddHandler txtUsername.GotFocus, Sub(s, e) SetActiveField(0)
        AddHandler txtPassword.GotFocus, Sub(s, e) SetActiveField(1)

        ' ---- Baris opsi (Tampilkan password & Pengaturan DB) ----
        chkShow.Font = Theme.UiFont(8.25F)
        chkShow.Location = New Point(fx, 366)

        Dim lnkDb As New LinkLabel With {
            .Text = "Pengaturan DB", .AutoSize = True,
            .LinkColor = Theme.TextMuted, .ActiveLinkColor = Theme.Teal,
            .BackColor = Color.White, .LinkBehavior = LinkBehavior.HoverUnderline,
            .Font = Theme.UiFont(8.25F), .Location = New Point(fx + 236, 368)}
        AddHandler lnkDb.LinkClicked, Sub(s, e) BukaPengaturanDb()

        ' ---- Tombol LOGIN (solid Navy) + KELUAR (outline anti-aliased bersih) ----
        btnLogin.Height = 42
        btnLogin.Font = Theme.SemiBold(9.0F)
        btnLogin.Location = New Point(fx, 412)

        btnKeluar.Location = New Point(fx + 166, 412)
        AddHandler btnKeluar.Click, Sub(s, e) DialogResult = DialogResult.Cancel

        Controls.AddRange(New Control() {txtUsername, txtPassword, chkShow, lnkDb, btnLogin, btnKeluar})

        AcceptButton = btnLogin
        AddHandler chkShow.CheckedChanged,
            Sub(s, e)
                txtPassword.PasswordChar = If(chkShow.Checked, ControlChars.NullChar, "•"c)
            End Sub
        AddHandler btnLogin.Click, Sub(s, e) ProsesLogin()

        ' Animasi smooth masuk (fade + gelombang ilustrasi naik halus)
        AddHandler introTimer.Tick,
            Sub(s, e)
                animT += 0.055F
                If animT >= 1.0F Then
                    animT = 1.0F
                    introTimer.Stop()
                End If
                Invalidate()
            End Sub
        AddHandler Shown,
            Sub(s, e)
                introTimer.Start()
                txtUsername.Focus()
            End Sub
        Theme.FadeInForm(Me)
    End Sub

    Private Sub SetActiveField(idx As Integer)
        If activeField <> idx Then
            activeField = idx
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        ' Klik area kartu input langsung fokus ke field terkait
        Dim cardTop As Integer = 224
        If e.X >= 64 AndAlso e.X <= 394 Then
            If e.Y >= cardTop AndAlso e.Y < cardTop + 64 Then
                txtUsername.Focus()
            ElseIf e.Y >= cardTop + 64 AndAlso e.Y <= cardTop + 128 Then
                txtPassword.Focus()
            End If
        End If
        MyBase.OnMouseDown(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
        g.Clear(Color.White)

        Dim eased As Single = DrawUtil.EaseOut(animT)
        Dim waveShift As Single = (1.0F - eased) * 26.0F

        ' ---- 1. Gelombang Organik Berlapis di Sisi Kanan (persis referensi) ----
        ' Layer belakang: Soft Sky Blue
        Using backWave As New GraphicsPath()
            backWave.StartFigure()
            backWave.AddLine(370.0F, Height, 370.0F, Height)
            backWave.AddBezier(
                370.0F, Height,
                415.0F, 410.0F + waveShift,
                545.0F, 370.0F + waveShift,
                625.0F, 255.0F + waveShift)
            backWave.AddBezier(
                625.0F, 255.0F + waveShift,
                695.0F, 155.0F + waveShift,
                795.0F, 175.0F + waveShift,
                848.0F, 82.0F + waveShift)
            backWave.AddBezier(
                848.0F, 82.0F + waveShift,
                878.0F, 30.0F + waveShift,
                918.0F, 24.0F + waveShift,
                Width + 4.0F, 30.0F + waveShift)
            backWave.AddLine(Width + 4.0F, Height, 370.0F, Height)
            backWave.CloseFigure()
            Using brBack As New SolidBrush(Color.FromArgb(145, 147, 197, 253))
                g.FillPath(brBack, backWave)
            End Using
        End Using

        ' Layer depan: Gradient Royal Blue -> Deep Royal Navy
        Using frontWave As New GraphicsPath()
            frontWave.StartFigure()
            frontWave.AddLine(418.0F, Height, 418.0F, Height)
            frontWave.AddBezier(
                418.0F, Height,
                465.0F, 435.0F + waveShift,
                575.0F, 405.0F + waveShift,
                655.0F, 295.0F + waveShift)
            frontWave.AddBezier(
                655.0F, 295.0F + waveShift,
                728.0F, 195.0F + waveShift,
                820.0F, 222.0F + waveShift,
                878.0F, 125.0F + waveShift)
            frontWave.AddBezier(
                878.0F, 125.0F + waveShift,
                908.0F, 76.0F + waveShift,
                934.0F, 70.0F + waveShift,
                Width + 4.0F, 72.0F + waveShift)
            frontWave.AddLine(Width + 4.0F, Height, 418.0F, Height)
            frontWave.CloseFigure()
            Using brFront As New LinearGradientBrush(
                New RectangleF(418.0F, 60.0F, Width - 418.0F, Height - 60.0F),
                Color.FromArgb(56, 130, 236), Theme.SidebarBack, 115.0F)
                g.FillPath(brFront, frontWave)
            End Using
        End Using

        ' Garis lantai tipis di bawah ilustrasi (persis referensi)
        Using penBase As New Pen(Color.FromArgb(140, 219, 234, 254), 2.5F)
            g.DrawLine(penBase, 470.0F, 510.0F, Width - 34.0F, 510.0F)
        End Using

        ' ---- 2. Ilustrasi Vektor di Atas Gelombang Kanan ----
        If vectorImg IsNot Nothing Then
            Dim imgW As Single = 420.0F
            Dim imgH As Single = 325.0F
            Dim imgX As Single = Width - imgW - 36.0F
            Dim imgY As Single = 186.0F + (1.0F - eased) * 18.0F
            ' Soft translucent halo di belakang ilustrasi biar warna karakter tetap cerah & bersih
            Using halo As New SolidBrush(Color.FromArgb(42, 255, 255, 255))
                g.FillEllipse(halo, imgX + 35.0F, imgY + 25.0F, imgW - 70.0F, imgH - 45.0F)
            End Using
            g.DrawImage(vectorImg, imgX, imgY, imgW, imgH)
        End If

        ' ---- 3. Brand Lockup Editorial di Kiri Atas (persis referensi) ----
        Dim fx As Single = 64.0F
        Using brNavy As New SolidBrush(Theme.SidebarBack),
              brCoral As New SolidBrush(Theme.Coral),
              fBrand As Font = Theme.UiFont(12.5F, FontStyle.Bold),
              fUnit As Font = Theme.UiFont(7.5F),
              brMuted As New SolidBrush(Theme.TextMuted)
            g.FillRectangle(brNavy, fx, 46.0F, 10.0F, 44.0F)
            g.FillRectangle(brCoral, fx, 82.0F, 10.0F, 8.0F)
            g.DrawString("APP PERPUS", fBrand, brNavy, fx + 20.0F, 46.0F)
            g.DrawString(LaporanInfo.Unit.ToUpper(), fUnit, brMuted, fx + 21.0F, 71.0F)
        End Using

        ' ---- 4. Judul Login + Subjudul + Garis Aksen Pendek ----
        Using fTitle As Font = Theme.UiFont(22.0F, FontStyle.Bold),
              fSub As Font = Theme.UiFont(8.5F),
              brDark As New SolidBrush(Theme.TextDark),
              brMuted As New SolidBrush(Theme.TextMuted),
              brNavy As New SolidBrush(Theme.SidebarBack)
            g.DrawString("Login", fTitle, brDark, fx - 2.0F, 126.0F)
            g.DrawString("Selamat datang kembali, silakan masuk ke akun Anda.", fSub, brMuted, fx, 170.0F)
            g.FillRectangle(brNavy, fx, 198.0F, 30.0F, 3.0F)
        End Using

        ' ---- 5. Kartu Input Bertumpuk (Stacked Card persis referensi!) ----
        Dim cardRect As New RectangleF(fx, 224.0F, 330.0F, 126.0F)
        ' Soft elevation shadow
        Using shP As GraphicsPath = DrawUtil.RoundRect(New RectangleF(fx + 2.0F, 228.0F, 330.0F, 126.0F), 10.0F),
              shBr As New SolidBrush(Color.FromArgb(16, 11, 42, 107))
            g.FillPath(shBr, shP)
        End Using
        Using cp As GraphicsPath = DrawUtil.RoundRect(cardRect, 10.0F),
              brW As New SolidBrush(Color.White),
              penE As New Pen(Theme.CardEdge, 1.0F)
            g.FillPath(brW, cp)

            ' Clip divider & garis aksen vertikal aktif ke dalam sudut membulat kartu (tidak pernah bocor keluar!)
            Dim stCard As GraphicsState = g.Save()
            g.SetClip(cp)
            Using penDiv As New Pen(Color.FromArgb(236, 240, 249), 1.0F)
                g.DrawLine(penDiv, fx, 287.0F, fx + 330.0F, 287.0F)
            End Using
            Dim stripeY As Single = If(activeField = 0, 224.0F, 287.0F)
            Using brAct As New SolidBrush(Theme.SidebarBack)
                g.FillRectangle(brAct, fx, stripeY, 4.5F, 63.0F)
            End Using
            g.Restore(stCard)

            g.DrawPath(penE, cp)
        End Using

        ' Mini label USERNAME & PASSWORD di dalam kartu
        Using fMini As Font = Theme.SemiBold(7.25F),
              brLbl As New SolidBrush(Theme.TextMuted),
              brActLbl As New SolidBrush(Theme.SidebarBack)
            g.DrawString("USERNAME", fMini, If(activeField = 0, brActLbl, brLbl), fx + 20.0F, 232.0F)
            g.DrawString("PASSWORD", fMini, If(activeField = 1, brActLbl, brLbl), fx + 20.0F, 295.0F)
        End Using

        ' ---- 6. Footer Instansi di Kiri Bawah (pakai ClientSize.Height agar tidak terpotong!) ----
        Using fFoot As Font = Theme.UiFont(7.75F),
              brMuted As New SolidBrush(Theme.TextMuted)
            g.DrawString(LaporanInfo.Universitas & "  •  " & LaporanInfo.Kota, fFoot, brMuted, fx, ClientSize.Height - 36.0F)
        End Using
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
                       "dan pengaturan koneksi sudah benar (klik 'Pengaturan DB')." & vbCrLf & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub BukaPengaturanDb()
        Using dlg As New Form With {
            .Text = "Pengaturan Koneksi MySQL",
            .ClientSize = New Size(440, 310),
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .StartPosition = FormStartPosition.CenterParent,
            .MaximizeBox = False, .MinimizeBox = False,
            .BackColor = Color.White, .Font = Theme.BaseFont}
            Dim t As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .Padding = New Padding(22)}
            t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 115.0F))
            t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

            Dim txtHost As New TextBox With {.Text = Db.Host, .Dock = DockStyle.Fill, .Font = Theme.BaseFont}
            Dim txtPort As New TextBox With {.Text = Db.Port, .Dock = DockStyle.Fill, .Font = Theme.BaseFont}
            Dim txtDb As New TextBox With {.Text = Db.DatabaseName, .Dock = DockStyle.Fill, .Font = Theme.BaseFont}
            Dim txtUser As New TextBox With {.Text = Db.DbUser, .Dock = DockStyle.Fill, .Font = Theme.BaseFont}
            Dim txtPass As New TextBox With {.Text = Db.DbPassword, .Dock = DockStyle.Fill, .Font = Theme.BaseFont, .UseSystemPasswordChar = True}

            Dim rows As (String, Control)() = {
                ("Host", txtHost), ("Port", txtPort), ("Database", txtDb),
                ("User", txtUser), ("Password", txtPass)
            }
            For i As Integer = 0 To rows.Length - 1
                t.Controls.Add(New Label With {.Text = rows(i).Item1, .AutoSize = True, .ForeColor = Theme.TextMuted, .Font = Theme.SemiBold(8.75F), .Margin = New Padding(0, 7, 8, 6)}, 0, i)
                rows(i).Item2.Margin = New Padding(0, 4, 0, 6)
                t.Controls.Add(rows(i).Item2, 1, i)
            Next

            Dim pnlBtn As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(0, 12, 0, 0)}
            Dim btnSimpan As Button = Theme.MakeButton("SIMPAN", Theme.Teal, 108)
            Dim btnTes As Button = Theme.MakeButton("TES KONEKSI", Theme.Gray, 134)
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

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            introTimer.Stop()
            introTimer.Dispose()
            If vectorImg IsNot Nothing Then vectorImg.Dispose()
            If logoImg IsNot Nothing Then logoImg.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class

''' <summary>Tombol outline anti-aliased bersih (tanpa border terpotong Region).</summary>
Friend Class OutlineButton
    Inherits Control

    Private isHover As Boolean = False

    Public Sub New(text As String, w As Integer, h As Integer)
        Me.Text = text
        Size = New Size(w, h)
        Cursor = Cursors.Hand
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        isHover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        isHover = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
        g.Clear(Color.White)
        Dim r As New RectangleF(1.0F, 1.0F, Width - 3.0F, Height - 3.0F)
        Using p As GraphicsPath = DrawUtil.RoundRect(r, 10.0F),
              br As New SolidBrush(If(isHover, Color.FromArgb(244, 247, 254), Color.White)),
              pen As New Pen(If(isHover, Theme.SidebarBack, Color.FromArgb(203, 213, 225)), 1.3F),
              fTxt As Font = Theme.SemiBold(9.0F),
              brTxt As New SolidBrush(Theme.TextDark),
              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.FillPath(br, p)
            g.DrawPath(pen, p)
            g.DrawString(Text, fTxt, brTxt, r, sf)
        End Using
    End Sub

End Class
