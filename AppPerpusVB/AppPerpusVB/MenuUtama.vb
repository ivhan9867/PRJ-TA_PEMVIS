Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Globalization

Public Class MenuUtama
    Inherits Form

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property LogoutRequested As Boolean = False

    Private ReadOnly content As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.PageBack}
    Private ReadOnly menuFlow As New FlowLayoutPanel With {
        .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
        .WrapContents = False, .AutoScroll = True, .BackColor = Theme.SidebarBack,
        .Padding = New Padding(0, 2, 0, 6)}
    Private ReadOnly items As New List(Of SideItem)()
    Private ReadOnly titles As New List(Of Label)()
    Private ReadOnly tip As New ToolTip()
    Private ReadOnly lblWelcome As New Label With {.AutoSize = True, .ForeColor = Theme.TextDark, .Font = Theme.UiFont(11.25F, FontStyle.Bold)}
    Private ReadOnly lblDate As New Label With {.AutoSize = False, .Height = 18, .ForeColor = Theme.TextMuted, .Font = Theme.UiFont(8.0F), .AutoEllipsis = True}
    Private ReadOnly btnToggle As New Button With {
        .Text = ChrW(&HE700), .Font = Theme.IconFont,
        .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(244, 246, 251), .ForeColor = Theme.SidebarBack,
        .Size = New Size(38, 38), .Cursor = Cursors.Hand}
    Private ReadOnly btnBell As New Button With {
        .FlatStyle = FlatStyle.Flat, .BackColor = Color.FromArgb(244, 246, 251), .ForeColor = Theme.TextDark,
        .Font = Theme.SemiBold(8.5F), .AutoSize = True, .MinimumSize = New Size(0, 38), .Cursor = Cursors.Hand,
        .Padding = New Padding(8, 0, 8, 0)}
    Private ReadOnly btnProfile As New Button With {
        .FlatStyle = FlatStyle.Flat, .BackColor = Theme.SidebarBack, .ForeColor = Color.White,
        .Font = Theme.SemiBold(8.5F), .AutoSize = True, .MinimumSize = New Size(0, 38), .Cursor = Cursors.Hand,
        .Padding = New Padding(10, 0, 10, 0)}
    Private ReadOnly profileMenu As New ContextMenuStrip()
    Private ReadOnly clock As New System.Windows.Forms.Timer With {.Interval = 1000}
    Private ReadOnly sideAnim As New System.Windows.Forms.Timer With {.Interval = 15}

    Private Const SidebarExpanded As Integer = 236
    Private Const SidebarCollapsed As Integer = 68
    Private sidebarCompact As Boolean = False
    Private targetSidebarW As Integer = SidebarExpanded
    Private currentKey As String = "dashboard"

    Private sidebar As Panel
    Private headerCard As DoubleBufferedCard
    Private lblBrand As Label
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

        Dim top As New Panel With {.Dock = DockStyle.Top, .Height = 68, .BackColor = Theme.SidebarBack}
        Dim pic As New PictureBox With {.Image = logo, .SizeMode = PictureBoxSizeMode.Zoom, .Size = New Size(34, 34), .Location = New Point(17, 17), .BackColor = Color.Transparent}
        lblBrand = New Label With {
            .Text = "APP PERPUS", .ForeColor = Color.White,
            .Font = Theme.UiFont(12.0F, FontStyle.Bold),
            .AutoSize = False, .TextAlign = ContentAlignment.MiddleLeft, .Location = New Point(58, 12), .Size = New Size(170, 44)}
        top.Controls.Add(pic)
        top.Controls.Add(lblBrand)

        ' Kartu aksi cepat putih membulat di kiri bawah (persis referensi)
        Dim footWrap As New Panel With {.Dock = DockStyle.Bottom, .Height = 104, .BackColor = Theme.SidebarBack, .Padding = New Padding(14, 6, 14, 14)}
        quickCard = New QuickActionCard("Peminjaman Baru", "Transaksi cepat")
        AddHandler quickCard.Click, Sub(s, e) Navigate("peminjaman_baru")
        tip.SetToolTip(quickCard, "Buka form Peminjaman Baru")
        footWrap.Controls.Add(quickCard)

        menuFlow.AutoScroll = False
        menuFlow.HorizontalScroll.Enabled = False
        menuFlow.HorizontalScroll.Visible = False
        menuFlow.HorizontalScroll.Maximum = 0
        menuFlow.AutoScroll = True
        sidebar.Controls.Add(menuFlow)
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

        btnBell.FlatAppearance.BorderSize = 0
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

        btnProfile.FlatAppearance.BorderSize = 0
        btnProfile.Text = Session.NamaUser & " (" & Session.Level & ")"
        btnProfile.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Theme.ApplyRounded(btnProfile, 10)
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
            btnBell.Text = ChrW(&HEA8F) & "  " & n & " Jatuh Tempo"
            btnBell.BackColor = Color.FromArgb(254, 236, 236)
            btnBell.ForeColor = Theme.Coral
        Else
            btnBell.Text = ChrW(&HEA8F) & "  Aman"
            btnBell.BackColor = Color.FromArgb(240, 245, 255)
            btnBell.ForeColor = Theme.SidebarBack
        End If
        Theme.ApplyRounded(btnBell, 10)
        PositionHeaderRight()
    End Sub

    Private Sub ToggleSidebar()
        sidebarCompact = Not sidebarCompact
        targetSidebarW = If(sidebarCompact, SidebarCollapsed, SidebarExpanded)
        lblBrand.Visible = Not sidebarCompact
        quickCard.SetCompact(sidebarCompact)
        For Each lbl As Label In titles
            lbl.Visible = Not sidebarCompact
        Next
        sideAnim.Start()
    End Sub

    Private Sub OnSidebarAnimTick(sender As Object, e As EventArgs)
        Dim diff As Integer = targetSidebarW - sidebar.Width
        If Math.Abs(diff) <= 6 Then
            sidebar.Width = targetSidebarW
            sideAnim.Stop()
        Else
            sidebar.Width += CInt(Math.Sign(diff) * Math.Max(6, Math.Abs(diff) * 0.35))
        End If
        For Each it As SideItem In items
            it.SetCompact(sidebar.Width < 130, sidebar.Width)
        Next
    End Sub

    Private Sub BuildMenuItems()
        AddItem("dashboard", ChrW(&HE80F), "Dashboard")
        If Session.IsAdmin Then
            AddTitle("Master")
            AddItem("anggota", ChrW(&HE716), "Anggota")
            AddItem("kategori", ChrW(&HE8EC), "Kategori")
            AddItem("penerbit", ChrW(&HE8F1), "Penerbit")
            AddItem("buku", ChrW(&HE82D), "Buku")
            AddItem("petugas", ChrW(&HE77B), "Petugas")
        End If
        AddTitle("Transaksi")
        AddItem("peminjaman", ChrW(&HE896), "Peminjaman")
        AddItem("pengembalian", ChrW(&HE898), "Pengembalian")
        AddTitle("Laporan")
        AddItem("lap_peminjaman", ChrW(&HE9F9), "Peminjaman")
        AddItem("lap_anggota", ChrW(&HE9F9), "Anggota")
        AddItem("lap_buku", ChrW(&HE9F9), "Buku")
        AddItem("lap_terlambat", ChrW(&HE7BA), "Keterlambatan")
        AddItem("lap_denda", ChrW(&HE9F9), "Denda Anggota")
        If Session.IsAdmin Then
            AddItem("lap_log", ChrW(&HE81C), "Log Aktivitas")
            AddTitle("Sistem")
            AddItem("pengaturan", ChrW(&HE713), "Pengaturan")
        End If
    End Sub

    Private Sub AddTitle(text As String)
        Dim lbl As New Label With {
            .Text = text.ToUpper(), .ForeColor = Color.FromArgb(135, 165, 225),
            .Font = Theme.SemiBold(7.5F),
            .AutoSize = False, .Size = New Size(SidebarExpanded, 22),
            .TextAlign = ContentAlignment.BottomLeft, .Padding = New Padding(22, 0, 0, 2),
            .Margin = New Padding(0, 4, 0, 0)}
        titles.Add(lbl)
        menuFlow.Controls.Add(lbl)
    End Sub

    Private Sub AddItem(key As String, glyph As String, text As String)
        Dim it As New SideItem(key, glyph, text, SidebarExpanded)
        tip.SetToolTip(it, text)
        AddHandler it.Click, Sub(s, e) Navigate(key)
        items.Add(it)
        menuFlow.Controls.Add(it)
    End Sub

    Private Sub Navigate(key As String)
        Dim baseKey As String = key.Replace("_baru", "")
        currentKey = baseKey
        For Each it As SideItem In items
            it.Selected = (it.Key = baseKey)
        Next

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
''' Item menu sidebar dengan efek CURVED WHITE CUTOUT saat aktif (persis referensi Dribbble).
''' </summary>
Friend Class SideItem
    Inherits Control

    Public ReadOnly Key As String
    Private ReadOnly glyph As String
    Private ReadOnly labelText As String
    Private isSelected As Boolean = False
    Private isHover As Boolean = False
    Private isCompact As Boolean = False

    Public Sub New(key As String, glyph As String, text As String, width As Integer)
        Me.Key = key
        Me.glyph = glyph
        Me.labelText = text
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Me.Size = New Size(width, 38)
        Me.Margin = New Padding(0)
        Me.Cursor = Cursors.Hand
    End Sub

    Public Sub SetCompact(compact As Boolean, width As Integer)
        isCompact = compact
        Me.Width = width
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
        g.Clear(Theme.SidebarBack)

        Dim padY As Single = 3.0F
        Dim pillH As Single = Height - padY * 2.0F
        Dim pillX As Single = If(isCompact, 10.0F, 14.0F)

        If isSelected Then
            Dim r As Single = pillH / 2.0F
            Using p As New GraphicsPath()
                p.AddArc(pillX, padY, r * 2.0F, pillH, 90.0F, 180.0F)
                p.AddLine(pillX + r, padY, Width, padY)
                p.AddLine(Width, padY, Width, padY + pillH)
                p.AddLine(Width, padY + pillH, pillX + r, padY + pillH)
                p.CloseFigure()
                Using br As New SolidBrush(Theme.PageBack)
                    g.FillPath(br, p)
                End Using
            End Using
            ' Kurva cekung atas & bawah di ujung kanan
            Dim cr As Single = 6.0F
            Using brBg As New SolidBrush(Theme.PageBack), brNav As New SolidBrush(Theme.SidebarBack)
                g.FillRectangle(brBg, Width - cr, 0.0F, cr, padY)
                g.FillRectangle(brBg, Width - cr, Height - padY, cr, padY)
                g.FillEllipse(brNav, Width - cr * 2.0F, -padY, cr * 2.0F, padY * 2.0F)
                g.FillEllipse(brNav, Width - cr * 2.0F, Height - padY, cr * 2.0F, padY * 2.0F)
            End Using
        ElseIf isHover Then
            Using hp As GraphicsPath = Theme.RoundPath(New Rectangle(CInt(pillX), CInt(padY), Width - CInt(pillX) - 12, CInt(pillH)), 11),
                  brH As New SolidBrush(Color.FromArgb(26, 255, 255, 255))
                g.FillPath(brH, hp)
            End Using
        End If

        Dim fg As Color = If(isSelected, Theme.SidebarBack, Color.White)
        Using brFg As New SolidBrush(fg),
              fTxt As Font = If(isSelected, Theme.SemiBold(9.0F), Theme.UiFont(9.0F)),
              sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              sfL As New StringFormat With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
            If isCompact Then
                g.DrawString(glyph, Theme.IconFont, brFg, New RectangleF(pillX, padY, Width - pillX - 6.0F, pillH), sfC)
            Else
                g.DrawString(glyph, Theme.IconFont, brFg, New RectangleF(pillX + 10.0F, padY, 26.0F, pillH), sfC)
                g.DrawString(labelText, fTxt, brFg, New RectangleF(pillX + 42.0F, padY, Width - pillX - 48.0F, pillH), sfL)
            End If
        End Using
    End Sub

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Selected As Boolean
        Get
            Return isSelected
        End Get
        Set(value As Boolean)
            isSelected = value
            Invalidate()
        End Set
    End Property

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
        g.Clear(Theme.SidebarBack)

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
