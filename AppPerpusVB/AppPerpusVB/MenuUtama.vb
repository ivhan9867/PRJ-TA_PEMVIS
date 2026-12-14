Imports System.Diagnostics
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Globalization

Public Class MenuUtama
    Inherits Form

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property LogoutRequested As Boolean = False

    Private ReadOnly content As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.PageBack}
    Private ReadOnly tip As New ToolTip()
    Private ReadOnly lblWelcome As New Label With {.AutoSize = True, .ForeColor = Theme.TextDark, .Font = Theme.UiFont(11.25F, FontStyle.Bold)}
    Private ReadOnly lblDate As New Label With {.AutoSize = False, .Height = 18, .ForeColor = Theme.TextMuted, .Font = Theme.UiFont(8.0F), .AutoEllipsis = True}
    Private ReadOnly btnToggle As New Button With {
        .Text = ChrW(&HE700), .Font = Theme.IconFont,
        .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(244, 246, 251), .ForeColor = Theme.SidebarBack,
        .Size = New Size(38, 38), .Cursor = Cursors.Hand}
    Private ReadOnly btnBell As New HeaderPillButton(ChrW(&HEA8F), "Semua Aman", False)
    Private ReadOnly btnProfile As New HeaderPillButton("", "", True)
    Private ReadOnly profileMenu As New ContextMenuStrip()
    Private ReadOnly clock As New System.Windows.Forms.Timer With {.Interval = 1000}

    ' Animasi collapse sidebar berbasis waktu (cubic ease-out, super halus!)
    Private ReadOnly sideAnim As New System.Windows.Forms.Timer With {.Interval = 15}
    Private ReadOnly sideWatch As New Stopwatch()
    Private Const SidebarExpanded As Integer = 242
    Private Const SidebarCollapsed As Integer = 72
    Private Const SideAnimDurationMs As Double = 210.0
    Private sidebarCompact As Boolean = False
    Private animStartW As Integer = SidebarExpanded
    Private animTargetW As Integer = SidebarExpanded
    Private currentKey As String = "dashboard"

    Private sidebar As Panel
    Private sideMenu As AnimatedSidebarMenu
    Private headerCard As DoubleBufferedCard
    Private lblBrand As Label
    Private lblBrandSub As Label
    Private quickCard As QuickActionCard

    Public Sub New()
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Text = "App Perpustakaan - " & LaporanInfo.Instansi
        ClientSize = New Size(1320, 760)
        MinimumSize = New Size(1140, 680)
        StartPosition = FormStartPosition.CenterScreen
        Font = Theme.BaseFont
        BackColor = Theme.PageBack
        KeyPreview = True

        Dim logo As Image = Theme.LoadImage("LogoAppPerpus.png")
        If logo IsNot Nothing Then Icon = Icon.FromHandle(DirectCast(logo, Bitmap).GetHicon())

        BuildSidebar(logo)
        BuildLayout()
        BuildMenuItems()

        AddHandler sideAnim.Tick, AddressOf OnSidebarAnimTick

        Navigate("dashboard")
        UpdateBell()

        UpdateClock()
        AddHandler clock.Tick, Sub(s, e) UpdateClock()
        clock.Start()
        Theme.FadeInForm(Me)
    End Sub

    Private Sub BuildSidebar(logo As Image)
        sidebar = New Panel With {.Dock = DockStyle.Left, .Width = SidebarExpanded, .BackColor = Theme.SidebarBack}

        ' Header branding sidebar dengan aksen ornamen lembut
        Dim top As New Panel With {.Dock = DockStyle.Top, .Height = 76, .BackColor = Theme.SidebarBack}
        AddHandler top.Paint,
            Sub(s, e)
                Dim g As Graphics = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                Using br As New LinearGradientBrush(top.ClientRectangle, Color.FromArgb(18, 56, 134), Theme.SidebarBack, 90.0F)
                    g.FillRectangle(br, top.ClientRectangle)
                End Using
                Using orb As New SolidBrush(Color.FromArgb(18, 255, 255, 255))
                    g.FillEllipse(orb, top.Width - 54, -26, 86, 86)
                End Using
                Using pen As New Pen(Color.FromArgb(30, 255, 255, 255), 1.0F)
                    g.DrawLine(pen, 18, top.Height - 1, top.Width - 18, top.Height - 1)
                End Using
            End Sub

        Dim pic As New PictureBox With {.Image = logo, .SizeMode = PictureBoxSizeMode.Zoom, .Size = New Size(36, 36), .Location = New Point(18, 20), .BackColor = Color.Transparent}
        lblBrand = New Label With {
            .Text = "APP PERPUS", .ForeColor = Color.White,
            .Font = Theme.UiFont(12.0F, FontStyle.Bold),
            .AutoSize = False, .TextAlign = ContentAlignment.BottomLeft, .Location = New Point(62, 14), .Size = New Size(170, 24),
            .BackColor = Color.Transparent}
        lblBrandSub = New Label With {
            .Text = "Smart Library System", .ForeColor = Color.FromArgb(165, 195, 245),
            .Font = Theme.UiFont(7.25F),
            .AutoSize = False, .TextAlign = ContentAlignment.TopLeft, .Location = New Point(63, 39), .Size = New Size(170, 18),
            .BackColor = Color.Transparent}
        top.Controls.AddRange(New Control() {pic, lblBrand, lblBrandSub})

        ' Kartu aksi cepat putih membulat di kiri bawah
        Dim footWrap As New Panel With {.Dock = DockStyle.Bottom, .Height = 104, .BackColor = Theme.SidebarBack, .Padding = New Padding(14, 6, 14, 14)}
        AddHandler footWrap.Paint,
            Sub(s, e)
                Dim g As Graphics = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                Using br As New LinearGradientBrush(footWrap.ClientRectangle, Theme.SidebarBack, Color.FromArgb(7, 29, 78), 90.0F)
                    g.FillRectangle(br, footWrap.ClientRectangle)
                End Using
                Using orb As New SolidBrush(Color.FromArgb(18, Theme.Coral))
                    g.FillEllipse(orb, -28, 36, 90, 90)
                End Using
            End Sub
        quickCard = New QuickActionCard("Peminjaman Baru", "Transaksi cepat")
        AddHandler quickCard.Click, Sub(s, e) Navigate("peminjaman_baru")
        tip.SetToolTip(quickCard, "Buka form Peminjaman Baru")
        footWrap.Controls.Add(quickCard)

        ' Menu sidebar 100% custom-drawn: tanpa scrollbar, ornamen halus, sliding active cutout 60fps!
        sideMenu = New AnimatedSidebarMenu() With {.Dock = DockStyle.Fill}
        AddHandler sideMenu.ItemSelected, Sub(key As String) Navigate(key)
        AddHandler sideMenu.HoverTextChanged,
            Sub(txt As String)
                If sidebarCompact AndAlso txt <> "" Then
                    tip.SetToolTip(sideMenu, txt)
                Else
                    tip.SetToolTip(sideMenu, "")
                End If
            End Sub

        sidebar.Controls.Add(sideMenu)
        sidebar.Controls.Add(top)
        sidebar.Controls.Add(footWrap)
    End Sub

    Private Sub BuildLayout()
        Dim headerWrap As New Panel With {.Dock = DockStyle.Top, .Height = 78, .BackColor = Theme.PageBack, .Padding = New Padding(22, 12, 22, 4)}
        headerCard = New DoubleBufferedCard() With {.Dock = DockStyle.Fill}

        btnToggle.FlatAppearance.BorderSize = 0
        btnToggle.Location = New Point(16, 12)
        Theme.ApplyRounded(btnToggle, 10)
        tip.SetToolTip(btnToggle, "Lipat / buka sidebar (Ctrl+B)")
        AddHandler btnToggle.Click, Sub(s, e) ToggleSidebar()
        headerCard.Controls.Add(btnToggle)

        lblWelcome.Text = "Selamat datang, " & Session.NamaUser
        lblWelcome.Location = New Point(66, 9)
        lblWelcome.BackColor = Color.White
        headerCard.Controls.Add(lblWelcome)

        lblDate.Location = New Point(67, 34)
        lblDate.BackColor = Color.White
        headerCard.Controls.Add(lblDate)

        btnBell.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        tip.SetToolTip(btnBell, "Notifikasi buku jatuh tempo & terlambat")
        AddHandler btnBell.Click,
            Sub(s, e)
                Using dlg As New NotifikasiTerlambatDialog()
                    dlg.ShowDialog(Me)
                End Using
                UpdateBell()
            End Sub
        headerCard.Controls.Add(btnBell)

        Dim inisial As String = If(String.IsNullOrWhiteSpace(Session.NamaUser), "U", Session.NamaUser.Trim().Substring(0, 1).ToUpper())
        btnProfile.ConfigureAvatar(inisial, Session.NamaUser & " (" & Session.Level & ")", Theme.SidebarBack, Color.White, Color.FromArgb(25, 65, 145), True)
        btnProfile.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        headerCard.Controls.Add(btnProfile)

        AddHandler headerCard.Resize, Sub(s, e) PositionHeaderRight()
        PositionHeaderRight()

        profileMenu.Font = Theme.BaseFont
        profileMenu.Items.Add("Ganti Password", Nothing, Sub(s, e) Navigate("password"))
        If Session.IsAdmin Then
            profileMenu.Items.Add("Pengaturan Aplikasi", Nothing, Sub(s, e) Navigate("pengaturan"))
        End If
        profileMenu.Items.Add(New ToolStripSeparator())
        profileMenu.Items.Add("Keluar", Nothing, Sub(s, e) DoLogout())
        AddHandler btnProfile.Click, Sub(s, e) profileMenu.Show(btnProfile, New Point(0, btnProfile.Height + 4))

        headerWrap.Controls.Add(headerCard)

        Dim right As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.PageBack}
        right.Controls.Add(content)
        right.Controls.Add(headerWrap)

        Controls.Add(right)
        Controls.Add(sidebar)
    End Sub

    Private Sub PositionHeaderRight()
        Dim cy As Integer = Math.Max(8, (headerCard.Height - 38) \ 2)
        btnProfile.Location = New Point(headerCard.Width - btnProfile.Width - 16, cy)
        btnBell.Location = New Point(btnProfile.Left - btnBell.Width - 10, cy)
        lblDate.Width = Math.Max(160, btnBell.Left - lblDate.Left - 16)
    End Sub

    Private Sub UpdateBell()
        Dim n As Integer = NotifikasiTerlambatDialog.HitungPerluPerhatian()
        If n > 0 Then
            btnBell.ConfigureGlyph(ChrW(&HEA8F), n & " Jatuh Tempo", Color.FromArgb(255, 241, 241), Theme.Coral, Color.FromArgb(252, 205, 205), True)
        Else
            btnBell.ConfigureGlyph(ChrW(&HEA8F), "Semua Aman", Color.FromArgb(242, 246, 255), Theme.SidebarBack, Color.FromArgb(218, 228, 248), False)
        End If
        PositionHeaderRight()
    End Sub

    Private Sub ToggleSidebar()
        sidebarCompact = Not sidebarCompact
        animStartW = sidebar.Width
        animTargetW = If(sidebarCompact, SidebarCollapsed, SidebarExpanded)
        lblBrand.Visible = Not sidebarCompact
        lblBrandSub.Visible = Not sidebarCompact
        quickCard.SetCompact(sidebarCompact)
        sideMenu.SetCompact(sidebarCompact)
        content.SuspendLayout()
        sideWatch.Restart()
        sideAnim.Start()
    End Sub

    Private Sub OnSidebarAnimTick(sender As Object, e As EventArgs)
        Dim t As Single = CSng(Math.Min(1.0, sideWatch.Elapsed.TotalMilliseconds / SideAnimDurationMs))
        Dim eased As Single = DrawUtil.EaseOut(t)
        Dim newW As Integer = CInt(Math.Round(animStartW + (animTargetW - animStartW) * eased))
        If sidebar.Width <> newW Then
            sidebar.Width = newW
            sideMenu.Invalidate()
        End If
        If t >= 1.0F Then
            sidebar.Width = animTargetW
            sideAnim.Stop()
            sideWatch.Stop()
            content.ResumeLayout(True)
            content.Invalidate(True)
            headerCard.Invalidate()
        End If
    End Sub

    Private Sub BuildMenuItems()
        sideMenu.AddItem("dashboard", ChrW(&HE80F), "Dashboard")
        If Session.IsAdmin Then
            sideMenu.AddTitle("Master")
            sideMenu.AddItem("anggota", ChrW(&HE716), "Anggota")
            sideMenu.AddItem("kategori", ChrW(&HE8EC), "Kategori")
            sideMenu.AddItem("penerbit", ChrW(&HE731), "Penerbit")
            sideMenu.AddItem("buku", ChrW(&HE82D), "Buku")
            sideMenu.AddItem("petugas", ChrW(&HE77B), "Petugas")
        End If
        sideMenu.AddTitle("Transaksi")
        sideMenu.AddItem("peminjaman", ChrW(&HE736), "Peminjaman")
        sideMenu.AddItem("pengembalian", ChrW(&HE7A7), "Pengembalian")
        sideMenu.AddTitle("Laporan")
        sideMenu.AddItem("lap_peminjaman", ChrW(&HE9F9), "Peminjaman")
        sideMenu.AddItem("lap_anggota", ChrW(&HE716), "Anggota")
        sideMenu.AddItem("lap_buku", ChrW(&HE82D), "Buku")
        sideMenu.AddItem("lap_terlambat", ChrW(&HE823), "Keterlambatan")
        sideMenu.AddItem("lap_denda", ChrW(&HE8C7), "Denda Anggota")
        If Session.IsAdmin Then
            sideMenu.AddItem("lap_log", ChrW(&HE81C), "Log Aktivitas")
            sideMenu.AddTitle("Sistem")
            sideMenu.AddItem("pengaturan", ChrW(&HE713), "Pengaturan")
        End If
    End Sub

    Private Sub Navigate(key As String)
        Dim baseKey As String = key.Replace("_baru", "")
        currentKey = baseKey
        sideMenu.SetSelected(baseKey)

        Dim ctl As Control
        Select Case baseKey
            Case "dashboard" : ctl = New PanelDashboard(AddressOf Navigate)
            Case "anggota" : ctl = New MasterPanel(MasterConfigs.Anggota())
            Case "kategori" : ctl = New MasterPanel(MasterConfigs.Kategori())
            Case "penerbit" : ctl = New MasterPanel(MasterConfigs.Penerbit())
            Case "buku" : ctl = New MasterPanel(MasterConfigs.Buku())
            Case "petugas" : ctl = New MasterPanel(MasterConfigs.Petugas())
            Case "password" : ctl = New PanelGantiPassword()
            Case "pengaturan" : ctl = New PanelPengaturan(AddressOf RefreshBranding)
            Case "peminjaman" : ctl = New TransaksiPanel(TransaksiConfigs.Peminjaman())
            Case "pengembalian" : ctl = New TransaksiPanel(TransaksiConfigs.Pengembalian())
            Case "lap_peminjaman" : ctl = New LaporanPanel(LaporanConfigs.Peminjaman())
            Case "lap_anggota" : ctl = New LaporanPanel(LaporanConfigs.Anggota())
            Case "lap_buku" : ctl = New LaporanPanel(LaporanConfigs.Buku())
            Case "lap_terlambat" : ctl = New LaporanPanel(LaporanConfigs.Keterlambatan())
            Case "lap_denda" : ctl = New LaporanPanel(LaporanConfigs.DendaAnggota())
            Case "lap_log" : ctl = New LaporanPanel(LaporanConfigs.LogAktivitas())
            Case Else : ctl = New PanelDashboard(AddressOf Navigate)
        End Select

        content.SuspendLayout()
        For Each old As Control In content.Controls.Cast(Of Control).ToList()
            content.Controls.Remove(old)
            old.Dispose()
        Next
        ctl.Dock = DockStyle.Fill
        content.Controls.Add(ctl)
        content.ResumeLayout()

        If key.EndsWith("_baru") Then
            Dim tp As TransaksiPanel = TryCast(ctl, TransaksiPanel)
            If tp IsNot Nothing Then tp.BukaFormTambah()
            Dim mp As MasterPanel = TryCast(ctl, MasterPanel)
            If mp IsNot Nothing Then mp.BukaFormTambah()
        End If
        UpdateBell()
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = (Keys.Control Or Keys.B) Then
            ToggleSidebar()
            Return True
        End If
        If keyData = Keys.F5 Then
            Navigate(currentKey)
            Return True
        End If
        If keyData = (Keys.Control Or Keys.F) Then
            Dim tb As TextBox = FindSearchBox(content)
            If tb IsNot Nothing Then
                tb.Focus()
                tb.SelectAll()
                Return True
            End If
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Shared Function FindSearchBox(parent As Control) As TextBox
        For Each c As Control In parent.Controls
            If Not c.Visible Then Continue For
            Dim tb As TextBox = TryCast(c, TextBox)
            If tb IsNot Nothing AndAlso Not tb.ReadOnly AndAlso tb.Enabled Then
                If tb.PlaceholderText.IndexOf("cari", StringComparison.OrdinalIgnoreCase) >= 0 Then
                    Return tb
                End If
            End If
            Dim found As TextBox = FindSearchBox(c)
            If found IsNot Nothing Then Return found
        Next
        Return Nothing
    End Function

    Private Sub RefreshBranding()
        Text = "App Perpustakaan - " & LaporanInfo.Instansi
    End Sub

    Private Sub UpdateClock()
        lblDate.Text = Date.Now.ToString("dddd, dd MMMM yyyy  •  HH':'mm':'ss", New CultureInfo("id-ID")) & "  •  " & LaporanInfo.Instansi
    End Sub

    Private Sub DoLogout()
        If Theme.Ask("Apakah anda yakin ingin keluar?", "Konfirmasi Keluar") Then
            LogoutRequested = True
            Close()
        End If
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        clock.Stop()
        clock.Dispose()
        sideAnim.Stop()
        sideAnim.Dispose()
        MyBase.OnFormClosed(e)
    End Sub

End Class

''' <summary>
''' Menu sidebar 100% custom-rendered (tanpa scrollbar bawaan Windows!):
''' - Sliding curved white cutout pill 60fps saat pindah menu
''' - Smooth mouse-wheel scroll tanpa scrollbar terlihat
''' - Ornamen geometris &amp; cahaya ambient lembut di latar Royal Navy
''' - Smooth hover pill highlight
''' </summary>
Friend Class AnimatedSidebarMenu
    Inherits Control

    Private Class NavEntry
        Public IsTitle As Boolean
        Public Key As String = ""
        Public Glyph As String = ""
        Public Text As String = ""
        Public Y As Single = 0.0F
        Public H As Single = 0.0F
    End Class

    Public Event ItemSelected(key As String)
    Public Event HoverTextChanged(text As String)

    Private ReadOnly entries As New List(Of NavEntry)()
    Private selectedKey As String = ""
    Private hoverIdx As Integer = -1
    Private isCompact As Boolean = False

    ' Animasi 60fps: posisi pill aktif, posisi hover, scroll halus, dan fase ornamen ambient
    Private pillY As Single = 6.0F
    Private targetPillY As Single = 6.0F
    Private pillInitialized As Boolean = False
    Private scrollY As Single = 0.0F
    Private targetScrollY As Single = 0.0F
    Private totalContentH As Single = 0.0F
    Private ambientPhase As Single = 0.0F
    Private ReadOnly animTimer As New System.Windows.Forms.Timer With {.Interval = 16}

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        BackColor = Theme.SidebarBack
        Cursor = Cursors.Default
        AddHandler animTimer.Tick, AddressOf OnAnimTick
        animTimer.Start()
    End Sub

    Public Sub AddTitle(text As String)
        entries.Add(New NavEntry With {.IsTitle = True, .Text = text.ToUpper()})
        RecalcLayout()
    End Sub

    Public Sub AddItem(key As String, glyph As String, text As String)
        entries.Add(New NavEntry With {.IsTitle = False, .Key = key, .Glyph = glyph, .Text = text})
        RecalcLayout()
    End Sub

    Public Sub SetCompact(compact As Boolean)
        isCompact = compact
        RecalcLayout()
        SyncTargetPill(True)
        Invalidate()
    End Sub

    Public Sub SetSelected(key As String)
        selectedKey = key
        SyncTargetPill(False)
        Invalidate()
    End Sub

    Private Sub RecalcLayout()
        Dim y As Single = 8.0F
        For Each e As NavEntry In entries
            If e.IsTitle Then
                e.Y = y
                e.H = If(isCompact, 8.0F, 24.0F)
                y += e.H
            Else
                e.Y = y
                e.H = 38.0F
                y += e.H
            End If
        Next
        totalContentH = y + 10.0F
        ClampScroll()
    End Sub

    Private Sub ClampScroll()
        Dim maxScroll As Single = Math.Max(0.0F, totalContentH - Height)
        If targetScrollY < 0.0F Then targetScrollY = 0.0F
        If targetScrollY > maxScroll Then targetScrollY = maxScroll
    End Sub

    Private Sub SyncTargetPill(instant As Boolean)
        For Each e As NavEntry In entries
            If Not e.IsTitle AndAlso e.Key = selectedKey Then
                targetPillY = e.Y
                If instant OrElse Not pillInitialized Then
                    pillY = targetPillY
                    pillInitialized = True
                End If
                ' Auto-scroll halus agar item aktif selalu terlihat
                If e.Y - targetScrollY < 6.0F Then
                    targetScrollY = Math.Max(0.0F, e.Y - 12.0F)
                ElseIf e.Y + e.H - targetScrollY > Height - 6.0F Then
                    targetScrollY = e.Y + e.H - Height + 16.0F
                End If
                ClampScroll()
                Exit For
            End If
        Next
    End Sub

    Private Sub OnAnimTick(sender As Object, e As EventArgs)
        Dim dirty As Boolean = False
        ambientPhase += 0.022F
        If ambientPhase > Math.PI * 2.0 Then ambientPhase -= CSng(Math.PI * 2.0)

        ' Sliding curved active cutout pill (60fps smooth exponential ease)
        Dim dy As Single = targetPillY - pillY
        If Math.Abs(dy) > 0.35F Then
            pillY += dy * 0.24F
            dirty = True
        ElseIf pillY <> targetPillY Then
            pillY = targetPillY
            dirty = True
        End If

        ' Smooth wheel scroll tanpa scrollbar
        Dim ds As Single = targetScrollY - scrollY
        If Math.Abs(ds) > 0.35F Then
            scrollY += ds * 0.24F
            dirty = True
        ElseIf scrollY <> targetScrollY Then
            scrollY = targetScrollY
            dirty = True
        End If

        ' Ambient drift ornamen ringan (setiap 3 frame ~20fps cukup biar hemat CPU tapi tetap hidup)
        If dirty OrElse (CInt(ambientPhase * 100) Mod 3 = 0) Then
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        ClampScroll()
        MyBase.OnResize(e)
    End Sub

    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        targetScrollY -= CSng(e.Delta) * 0.45F
        ClampScroll()
        MyBase.OnMouseWheel(e)
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        Dim my As Single = e.Y + scrollY
        Dim found As Integer = -1
        For i As Integer = 0 To entries.Count - 1
            Dim item As NavEntry = entries(i)
            If Not item.IsTitle AndAlso my >= item.Y AndAlso my < item.Y + item.H Then
                found = i
                Exit For
            End If
        Next
        If found <> hoverIdx Then
            hoverIdx = found
            Cursor = If(found >= 0, Cursors.Hand, Cursors.Default)
            RaiseEvent HoverTextChanged(If(found >= 0, entries(found).Text, ""))
            Invalidate()
        End If
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        If hoverIdx <> -1 Then
            hoverIdx = -1
            Cursor = Cursors.Default
            RaiseEvent HoverTextChanged("")
            Invalidate()
        End If
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
        If e.Button = MouseButtons.Left AndAlso hoverIdx >= 0 AndAlso hoverIdx < entries.Count Then
            Dim item As NavEntry = entries(hoverIdx)
            If Not item.IsTitle Then
                RaiseEvent ItemSelected(item.Key)
            End If
        End If
        MyBase.OnMouseClick(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

        ' ---- 1. Latar Royal Navy dengan ornamen geometris halus + animasi ambient lembut ----
        Using bg As New LinearGradientBrush(ClientRectangle, Theme.SidebarBack, Color.FromArgb(8, 32, 86), 90.0F)
            g.FillRectangle(bg, ClientRectangle)
        End Using

        Dim driftY As Single = CSng(Math.Sin(ambientPhase)) * 8.0F
        Dim driftX As Single = CSng(Math.Cos(ambientPhase)) * 5.0F

        ' Ornamen lengkung konsentris lembut di sisi kiri tengah
        Using penArc1 As New Pen(Color.FromArgb(16, 255, 255, 255), 1.5F),
              penArc2 As New Pen(Color.FromArgb(11, 255, 255, 255), 1.0F)
            g.DrawEllipse(penArc1, -95.0F + driftX, Height * 0.28F + driftY, 190.0F, 190.0F)
            g.DrawEllipse(penArc2, -120.0F + driftX, Height * 0.24F + driftY, 240.0F, 240.0F)
        End Using

        ' Ornamen orb glow halus + aksen Coral tipis
        Using brOrb1 As New SolidBrush(Color.FromArgb(12, 96, 165, 250)),
              brOrb2 As New SolidBrush(Color.FromArgb(14, Theme.Coral))
            g.FillEllipse(brOrb1, Width - 78.0F - driftX, Height * 0.62F - driftY, 120.0F, 120.0F)
            g.FillEllipse(brOrb2, -32.0F + driftX, Height * 0.82F + driftY, 74.0F, 74.0F)
        End Using

        ' Pola titik dekoratif halus (dot grid) di pojok kanan atas area menu
        If Not isCompact Then
            Using brDot As New SolidBrush(Color.FromArgb(20, 255, 255, 255))
                For gx As Integer = 0 To 3
                    For gy As Integer = 0 To 2
                        g.FillEllipse(brDot, Width - 48.0F + gx * 10.0F, 14.0F + gy * 10.0F, 2.5F, 2.5F)
                    Next
                Next
            End Using
        End If

        ' ---- 2. Sliding Curved White Cutout Pill (60fps!) ----
        Dim padY As Single = 3.0F
        Dim itemH As Single = 38.0F
        Dim pillH As Single = itemH - padY * 2.0F
        Dim pillX As Single = If(isCompact, 10.0F, 14.0F)

        If pillInitialized Then
            Dim drawY As Single = pillY - scrollY
            Dim r As Single = pillH / 2.0F
            Using p As New GraphicsPath()
                p.AddArc(pillX, drawY + padY, r * 2.0F, pillH, 90.0F, 180.0F)
                p.AddLine(pillX + r, drawY + padY, Width, drawY + padY)
                p.AddLine(Width, drawY + padY, Width, drawY + padY + pillH)
                p.AddLine(Width, drawY + padY + pillH, pillX + r, drawY + padY + pillH)
                p.CloseFigure()
                Using br As New SolidBrush(Theme.PageBack)
                    g.FillPath(br, p)
                End Using
            End Using
            ' Kurva cekung atas & bawah di ujung kanan (anti-aliased halus!)
            Dim cr As Single = 6.0F
            Using brBg As New SolidBrush(Theme.PageBack), brNav As New SolidBrush(Theme.SidebarBack)
                g.FillRectangle(brBg, Width - cr, drawY, cr, padY)
                g.FillRectangle(brBg, Width - cr, drawY + itemH - padY, cr, padY)
                g.FillEllipse(brNav, Width - cr * 2.0F, drawY - padY, cr * 2.0F, padY * 2.0F)
                g.FillEllipse(brNav, Width - cr * 2.0F, drawY + itemH - padY, cr * 2.0F, padY * 2.0F)
            End Using
            ' Titik aksen Coral Red kecil di dalam pill aktif!
            If Not isCompact Then
                Using brDot As New SolidBrush(Theme.Coral)
                    g.FillEllipse(brDot, Width - 18.0F, drawY + itemH / 2.0F - 3.0F, 6.0F, 6.0F)
                End Using
            End If
        End If

        ' ---- 3. Render seluruh judul grup & item menu ----
        Using fSec As Font = Theme.SemiBold(7.25F),
              fNorm As Font = Theme.UiFont(9.0F),
              fBold As Font = Theme.SemiBold(9.0F),
              brSec As New SolidBrush(Color.FromArgb(140, 174, 232)),
              brW As New SolidBrush(Color.White),
              brNavTxt As New SolidBrush(Theme.SidebarBack),
              brHover As New SolidBrush(Color.FromArgb(24, 255, 255, 255)),
              penSep As New Pen(Color.FromArgb(24, 255, 255, 255), 1.0F),
              sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              sfL As New StringFormat With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}

            For i As Integer = 0 To entries.Count - 1
                Dim item As NavEntry = entries(i)
                Dim iy As Single = item.Y - scrollY
                If iy + item.H < -10.0F OrElse iy > Height + 10.0F Then Continue For

                If item.IsTitle Then
                    If isCompact Then
                        g.DrawLine(penSep, 18.0F, iy + item.H / 2.0F, Width - 18.0F, iy + item.H / 2.0F)
                    Else
                        g.DrawString(item.Text, fSec, brSec, 22.0F, iy + 8.0F)
                    End If
                Else
                    Dim isSel As Boolean = (item.Key = selectedKey)
                    Dim pillOverlap As Boolean = Math.Abs((item.Y) - pillY) < 12.0F
                    If Not isSel AndAlso i = hoverIdx Then
                        Using hp As GraphicsPath = DrawUtil.RoundRect(New RectangleF(pillX, iy + padY, Width - pillX - 12.0F, pillH), 11.0F)
                            g.FillPath(brHover, hp)
                        End Using
                    End If

                    Dim brFg As Brush = If(isSel AndAlso pillOverlap, brNavTxt, brW)
                    Dim fUse As Font = If(isSel, fBold, fNorm)
                    If isCompact Then
                        g.DrawString(item.Glyph, Theme.IconFont, brFg, New RectangleF(pillX, iy + padY, Width - pillX - 6.0F, pillH), sfC)
                    Else
                        g.DrawString(item.Glyph, Theme.IconFont, brFg, New RectangleF(pillX + 10.0F, iy + padY, 26.0F, pillH), sfC)
                        g.DrawString(item.Text, fUse, brFg, New RectangleF(pillX + 42.0F, iy + padY, Width - pillX - 64.0F, pillH), sfL)
                    End If
                End If
            Next
        End Using

        ' Indikator fade lembut di bawah jika konten masih bisa di-scroll (tanpa scrollbar!)
        If scrollY < totalContentH - Height - 4.0F Then
            Using fadeBr As New LinearGradientBrush(New Rectangle(0, Height - 26, Width, 26), Color.Transparent, Color.FromArgb(200, 8, 32, 86), 90.0F)
                g.FillRectangle(fadeBr, 0, Height - 26, Width, 26)
            End Using
        End If
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            animTimer.Stop()
            animTimer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class

''' <summary>Kartu aksi cepat putih membulat di bagian bawah sidebar Royal Navy (persis referensi).</summary>
Friend Class QuickActionCard
    Inherits Control

    Private ReadOnly title As String
    Private ReadOnly subTitle As String
    Private isHover As Boolean = False
    Private isCompact As Boolean = False

    Public Sub New(title As String, subTitle As String)
        Me.title = title
        Me.subTitle = subTitle
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        Cursor = Cursors.Hand
    End Sub

    Public Sub SetCompact(compact As Boolean)
        isCompact = compact
        Invalidate()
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
        g.Clear(Color.FromArgb(8, 32, 86))

        Dim lift As Single = If(isHover, -2.0F, 0.0F)
        Using p As GraphicsPath = DrawUtil.RoundRect(New RectangleF(0.0F, 2.0F + lift, Width - 1.0F, Height - 4.0F), 15.0F),
              br As New SolidBrush(If(isHover, Color.FromArgb(248, 250, 255), Color.White))
            g.FillPath(br, p)
        End Using

        Dim bSize As Single = If(isCompact, 28.0F, 30.0F)
        Dim bx As Single = (Width - bSize) / 2.0F
        Dim by As Single = If(isCompact, (Height - bSize) / 2.0F + lift, 11.0F + lift)
        Using brIcon As New SolidBrush(Theme.Coral),
              fPlus As New Font("Segoe MDL2 Assets", 12.0F, FontStyle.Bold),
              brW As New SolidBrush(Color.White),
              sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.FillEllipse(brIcon, bx, by, bSize, bSize)
            g.DrawString(ChrW(&HE710), fPlus, brW, New RectangleF(bx, by, bSize, bSize), sfC)
        End Using

        If Not isCompact Then
            Using fT As Font = Theme.SemiBold(8.5F),
                  fS As Font = Theme.UiFont(7.25F),
                  brD As New SolidBrush(Theme.TextDark),
                  brM As New SolidBrush(Theme.TextMuted),
                  sfC As New StringFormat With {.Alignment = StringAlignment.Center}
                g.DrawString(title, fT, brD, New RectangleF(6.0F, 45.0F + lift, Width - 12.0F, 17.0F), sfC)
                g.DrawString(subTitle, fS, brM, New RectangleF(6.0F, 62.0F + lift, Width - 12.0F, 15.0F), sfC)
            End Using
        End If
    End Sub

End Class

''' <summary>Panel kartu putih membulat dengan ResizeRedraw penuh agar tidak terpotong saat maximize.</summary>
Friend Class DoubleBufferedCard
    Inherits Panel

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Theme.PageBack)
        Using sh As GraphicsPath = Theme.RoundPath(New Rectangle(2, 4, Width - 4, Height - 5), 16),
              shBr As New SolidBrush(Color.FromArgb(12, 11, 42, 107))
            g.FillPath(shBr, sh)
        End Using
        Using path As GraphicsPath = Theme.RoundPath(New Rectangle(0, 0, Width - 2, Height - 3), 16),
              br As New SolidBrush(Color.White),
              pen As New Pen(Theme.CardEdge, 1.0F)
            g.FillPath(br, path)
            g.DrawPath(pen, path)
        End Using
    End Sub

End Class

''' <summary>
''' Tombol pil header anti-aliased (menggambar ikon MDL2 / avatar inisial terpisah dari teks Poppins,
''' sehingga 100% bebas kotak kosong / tofu box dan sudut tetap halus).
''' </summary>
Friend Class HeaderPillButton
    Inherits Control

    Private iconGlyph As String = ""
    Private avatarChar As String = ""
    Private labelText As String = ""
    Private fillCol As Color = Color.FromArgb(242, 246, 255)
    Private fgCol As Color = Theme.SidebarBack
    Private edgeCol As Color = Color.FromArgb(220, 230, 248)
    Private showDot As Boolean = False
    Private showChevron As Boolean = False
    Private isHover As Boolean = False

    Public Sub New(glyph As String, text As String, hasChevron As Boolean)
        iconGlyph = glyph
        labelText = text
        showChevron = hasChevron
        Height = 38
        Cursor = Cursors.Hand
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        UpdateSize()
    End Sub

    Public Sub ConfigureGlyph(glyph As String, text As String, fill As Color, fg As Color, edge As Color, dot As Boolean)
        iconGlyph = glyph
        avatarChar = ""
        labelText = text
        fillCol = fill
        fgCol = fg
        edgeCol = edge
        showDot = dot
        showChevron = False
        UpdateSize()
        Invalidate()
    End Sub

    Public Sub ConfigureAvatar(initial As String, text As String, fill As Color, fg As Color, edge As Color, chevron As Boolean)
        avatarChar = initial
        iconGlyph = ""
        labelText = text
        fillCol = fill
        fgCol = fg
        edgeCol = edge
        showDot = False
        showChevron = chevron
        UpdateSize()
        Invalidate()
    End Sub

    Private Sub UpdateSize()
        Using bmp As New Bitmap(1, 1), g As Graphics = Graphics.FromImage(bmp), f As Font = Theme.SemiBold(8.5F)
            Dim tw As Integer = CInt(Math.Ceiling(g.MeasureString(labelText, f).Width))
            Dim extraLeft As Integer = If(avatarChar <> "", 38, 34)
            Dim extraRight As Integer = If(showChevron, 28, 16)
            Width = Math.Max(96, extraLeft + tw + extraRight)
            Height = 38
        End Using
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

        Dim r As New RectangleF(0.5F, 0.5F, Width - 2.0F, Height - 2.0F)
        Dim bgCol As Color = If(isHover, ControlPaint.Dark(fillCol, 0.04F), fillCol)
        Using p As GraphicsPath = DrawUtil.RoundRect(r, 12.0F),
              brBg As New SolidBrush(bgCol),
              penE As New Pen(edgeCol, 1.0F)
            g.FillPath(brBg, p)
            g.DrawPath(penE, p)
        End Using

        Using sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              sfL As New StringFormat With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .FormatFlags = StringFormatFlags.NoWrap},
              fTxt As Font = Theme.SemiBold(8.5F),
              brFg As New SolidBrush(fgCol)
            Dim tx As Single = 12.0F
            If avatarChar <> "" Then
                ' Avatar lingkaran inisial user
                Dim av As New RectangleF(8.0F, 7.0F, 24.0F, 24.0F)
                Using brAv As New SolidBrush(Color.FromArgb(46, 255, 255, 255)),
                      fAv As Font = Theme.UiFont(8.5F, FontStyle.Bold)
                    g.FillEllipse(brAv, av)
                    g.DrawString(avatarChar, fAv, brFg, av, sfC)
                End Using
                tx = 38.0F
            ElseIf iconGlyph <> "" Then
                ' Ikon MDL2 bersih (bukan font Poppins!)
                Dim ic As New RectangleF(10.0F, 0.0F, 22.0F, Height)
                Using fIc As New Font("Segoe MDL2 Assets", 11.0F)
                    g.DrawString(iconGlyph, fIc, brFg, ic, sfC)
                End Using
                If showDot Then
                    Using brDot As New SolidBrush(Theme.Coral), penW As New Pen(bgCol, 1.4F)
                        g.FillEllipse(brDot, 23.0F, 9.0F, 7.0F, 7.0F)
                        g.DrawEllipse(penW, 23.0F, 9.0F, 7.0F, 7.0F)
                    End Using
                End If
                tx = 35.0F
            End If

            Dim rightPad As Single = If(showChevron, 24.0F, 12.0F)
            g.DrawString(labelText, fTxt, brFg, New RectangleF(tx, 0.0F, Width - tx - rightPad, Height), sfL)

            If showChevron Then
                Using fCh As New Font("Segoe MDL2 Assets", 8.0F),
                      brCh As New SolidBrush(Color.FromArgb(190, fgCol))
                    g.DrawString(ChrW(&HE70D), fCh, brCh, New RectangleF(Width - 24.0F, 1.0F, 18.0F, Height), sfC)
                End Using
            End If
        End Using
    End Sub

End Class
