Imports System.Globalization

Public Class MenuUtama
    Inherits Form

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property LogoutRequested As Boolean = False

    Private ReadOnly content As New Panel With {.Dock = DockStyle.Fill, .BackColor = Theme.PageBack}
    Private ReadOnly menuFlow As New FlowLayoutPanel With {
        .Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown,
        .WrapContents = False, .AutoScroll = True, .BackColor = Theme.SidebarBack}
    Private ReadOnly items As New List(Of SideItem)()
    Private ReadOnly titles As New List(Of Label)()
    Private ReadOnly tip As New ToolTip()
    Private ReadOnly lblDate As New Label With {.AutoSize = True, .ForeColor = Theme.TextMuted, .Font = Theme.BaseFont}
    Private ReadOnly btnToggle As New Button With {
        .Text = ChrW(&HE700), .Font = Theme.IconFont,
        .FlatStyle = FlatStyle.Flat, .BackColor = Color.White, .ForeColor = Theme.TextDark,
        .Size = New Size(40, 36), .Cursor = Cursors.Hand}
    Private ReadOnly btnBell As New Button With {
        .FlatStyle = FlatStyle.Flat, .BackColor = Color.White, .ForeColor = Theme.TextDark,
        .Font = Theme.BoldFont, .AutoSize = True, .Cursor = Cursors.Hand}
    Private ReadOnly btnProfile As New Button With {
        .FlatStyle = FlatStyle.Flat, .BackColor = Color.White, .ForeColor = Theme.TextDark,
        .Font = Theme.BoldFont, .AutoSize = True, .Cursor = Cursors.Hand}
    Private ReadOnly profileMenu As New ContextMenuStrip()
    Private ReadOnly clock As New System.Windows.Forms.Timer With {.Interval = 1000}

    Private Const SidebarExpanded As Integer = 240
    Private Const SidebarCollapsed As Integer = 64
    Private sidebarCompact As Boolean = False
    Private currentKey As String = "dashboard"

    Private sidebar As Panel
    Private header As Panel
    Private lblBrand As Label
    Private foot As Panel
    Private lblFoot As Label

    Public Sub New()
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Text = "App Perpustakaan - " & LaporanInfo.Instansi
        ClientSize = New Size(1280, 720)
        MinimumSize = New Size(1100, 650)
        StartPosition = FormStartPosition.CenterScreen
        Font = Theme.BaseFont
        BackColor = Theme.PageBack
        KeyPreview = True

        Dim logo As Image = Theme.LoadImage("LogoAppPerpus.png")
        If logo IsNot Nothing Then Icon = Icon.FromHandle(DirectCast(logo, Bitmap).GetHicon())

        BuildSidebar(logo)
        BuildLayout()
        BuildMenuItems()

        Navigate("dashboard")
        UpdateBell()

        UpdateClock()
        AddHandler clock.Tick, Sub(s, e) UpdateClock()
        clock.Start()
    End Sub

    Private Sub BuildSidebar(logo As Image)
        sidebar = New Panel With {.Dock = DockStyle.Left, .Width = SidebarExpanded, .BackColor = Theme.SidebarBack}

        Dim top As New Panel With {.Dock = DockStyle.Top, .Height = 70, .BackColor = Theme.SidebarBack}
        Dim pic As New PictureBox With {.Image = logo, .SizeMode = PictureBoxSizeMode.Zoom, .Size = New Size(38, 38), .Location = New Point(13, 16)}
        lblBrand = New Label With {
            .Text = "App Perpustakaan", .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .AutoSize = False, .TextAlign = ContentAlignment.MiddleLeft, .Location = New Point(60, 10), .Size = New Size(174, 50)}
        top.Controls.Add(pic)
        top.Controls.Add(lblBrand)

        foot = New Panel With {.Dock = DockStyle.Bottom, .Height = 52, .BackColor = Color.FromArgb(20, 28, 37)}
        lblFoot = New Label With {
            .Text = LaporanInfo.Unit & vbCrLf & LaporanInfo.Universitas,
            .ForeColor = Color.FromArgb(140, 155, 170), .Font = New Font("Segoe UI", 8.0F),
            .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter}
        foot.Controls.Add(lblFoot)

        menuFlow.AutoScroll = False
        menuFlow.HorizontalScroll.Enabled = False
        menuFlow.HorizontalScroll.Visible = False
        menuFlow.HorizontalScroll.Maximum = 0
        menuFlow.AutoScroll = True
        sidebar.Controls.Add(menuFlow)
        sidebar.Controls.Add(top)
        sidebar.Controls.Add(foot)
    End Sub

    Private Sub BuildLayout()
        header = New Panel With {.Dock = DockStyle.Top, .Height = 60, .BackColor = Color.White}
        AddHandler header.Paint,
            Sub(s, e)
                Using pen As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1)
                End Using
            End Sub

        btnToggle.FlatAppearance.BorderSize = 0
        btnToggle.Location = New Point(14, 12)
        tip.SetToolTip(btnToggle, "Lipat / buka sidebar (Ctrl+B)")
        AddHandler btnToggle.Click, Sub(s, e) ToggleSidebar()
        header.Controls.Add(btnToggle)

        lblDate.Location = New Point(64, 19)
        header.Controls.Add(lblDate)

        btnBell.FlatAppearance.BorderColor = Color.FromArgb(220, 224, 228)
        btnBell.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        tip.SetToolTip(btnBell, "Notifikasi buku jatuh tempo & terlambat")
        AddHandler btnBell.Click,
            Sub(s, e)
                Using dlg As New NotifikasiTerlambatDialog()
                    dlg.ShowDialog(Me)
                End Using
                UpdateBell()
            End Sub
        header.Controls.Add(btnBell)

        btnProfile.FlatAppearance.BorderColor = Color.FromArgb(220, 224, 228)
        btnProfile.Text = "  " & Session.NamaUser & "  (" & Session.Level & ")  "
        btnProfile.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        header.Controls.Add(btnProfile)

        AddHandler header.Resize, Sub(s, e) PositionHeaderRight()
        PositionHeaderRight()

        profileMenu.Items.Add("Ganti Password", Nothing, Sub(s, e) Navigate("password"))
        If Session.IsAdmin Then
            profileMenu.Items.Add("Pengaturan Aplikasi", Nothing, Sub(s, e) Navigate("pengaturan"))
        End If
        profileMenu.Items.Add(New ToolStripSeparator())
        profileMenu.Items.Add("Keluar", Nothing, Sub(s, e) DoLogout())
        AddHandler btnProfile.Click, Sub(s, e) profileMenu.Show(btnProfile, New Point(0, btnProfile.Height))

        Dim right As New Panel With {.Dock = DockStyle.Fill}
        right.Controls.Add(content)
        right.Controls.Add(header)

        Controls.Add(right)
        Controls.Add(sidebar)
    End Sub

    Private Sub PositionHeaderRight()
        btnProfile.Location = New Point(header.Width - btnProfile.Width - 20, 12)
        btnBell.Location = New Point(btnProfile.Left - btnBell.Width - 10, 12)
    End Sub

    Private Sub UpdateBell()
        Dim n As Integer = NotifikasiTerlambatDialog.HitungPerluPerhatian()
        If n > 0 Then
            btnBell.Text = "  " & ChrW(&HEA8F) & " " & n & " Terlambat  "
            btnBell.BackColor = Color.FromArgb(254, 242, 242)
            btnBell.ForeColor = Theme.Danger
            btnBell.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165)
        Else
            btnBell.Text = "  " & ChrW(&HEA8F) & " Aman  "
            btnBell.BackColor = Color.White
            btnBell.ForeColor = Theme.TealDark
            btnBell.FlatAppearance.BorderColor = Color.FromArgb(220, 224, 228)
        End If
        PositionHeaderRight()
    End Sub

    Private Sub ToggleSidebar()
        sidebarCompact = Not sidebarCompact
        Dim w As Integer = If(sidebarCompact, SidebarCollapsed, SidebarExpanded)
        sidebar.SuspendLayout()
        sidebar.Width = w
        lblBrand.Visible = Not sidebarCompact
        foot.Visible = Not sidebarCompact
        For Each lbl As Label In titles
            lbl.Visible = Not sidebarCompact
        Next
        For Each it As SideItem In items
            it.SetCompact(sidebarCompact, w)
        Next
        sidebar.ResumeLayout()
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
            .Text = text.ToUpper(), .ForeColor = Color.FromArgb(140, 155, 170),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .AutoSize = False, .Size = New Size(SidebarExpanded, 30),
            .TextAlign = ContentAlignment.BottomLeft, .Padding = New Padding(18, 0, 0, 4),
            .Margin = New Padding(0)}
        titles.Add(lbl)
        menuFlow.Controls.Add(lbl)
    End Sub

    Private Sub AddItem(key As String, glyph As String, text As String)
        Dim it As New SideItem(key, glyph, text, SidebarExpanded)
        tip.SetToolTip(it, text)
        For Each c As Control In it.Controls
            tip.SetToolTip(c, text)
        Next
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
        If lblFoot IsNot Nothing Then lblFoot.Text = LaporanInfo.Unit & vbCrLf & LaporanInfo.Universitas
    End Sub

    Private Sub UpdateClock()
        lblDate.Text = Date.Now.ToString("dddd, dd-MM-yyyy HH':'mm':'ss", New CultureInfo("id-ID"))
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
        MyBase.OnFormClosed(e)
    End Sub

End Class

''' <summary>Satu baris menu di sidebar: ikon + teks (mendukung mode ringkas/ikon saja).</summary>
Friend Class SideItem
    Inherits Panel

    Public ReadOnly Key As String
    Private ReadOnly icon As New Label
    Private ReadOnly txt As New Label
    Private ReadOnly accentBar As New Panel With {.Dock = DockStyle.Left, .Width = 4, .BackColor = Color.FromArgb(94, 234, 212), .Visible = False}
    Private isSelected As Boolean = False
    Private isHover As Boolean = False

    Public Sub New(key As String, glyph As String, text As String, width As Integer)
        Me.Key = key
        Me.Size = New Size(width, 40)
        Me.Margin = New Padding(0)
        Me.Cursor = Cursors.Hand
        Me.BackColor = Theme.SidebarBack

        icon.Text = glyph
        icon.Font = Theme.IconFont
        icon.ForeColor = Color.White
        icon.TextAlign = ContentAlignment.MiddleCenter
        icon.SetBounds(14, 0, 36, 40)
        icon.BackColor = Color.Transparent

        txt.Text = text
        txt.Font = New Font("Segoe UI", 10.5F)
        txt.ForeColor = Color.White
        txt.TextAlign = ContentAlignment.MiddleLeft
        txt.SetBounds(56, 0, width - 56, 40)
        txt.BackColor = Color.Transparent

        Controls.Add(icon)
        Controls.Add(txt)
        Controls.Add(accentBar)

        AddHandler icon.Click, Sub(s, e) OnClick(EventArgs.Empty)
        AddHandler txt.Click, Sub(s, e) OnClick(EventArgs.Empty)

        For Each c As Control In New Control() {Me, icon, txt}
            AddHandler c.MouseEnter, Sub(s, e) SetHover(True)
            AddHandler c.MouseLeave, Sub(s, e) SetHover(ClientRectangle.Contains(PointToClient(System.Windows.Forms.Cursor.Position)))
        Next
    End Sub

    Public Sub SetCompact(compact As Boolean, width As Integer)
        Me.Width = width
        txt.Visible = Not compact
        icon.Left = If(compact, (width - icon.Width) \ 2, 14)
    End Sub

    Private Sub SetHover(state As Boolean)
        isHover = state
        UpdateColor()
    End Sub

    Private Sub UpdateColor()
        accentBar.Visible = isSelected
        If isSelected Then
            BackColor = Color.FromArgb(0, 138, 138)
        ElseIf isHover Then
            BackColor = Color.FromArgb(40, 54, 70)
        Else
            BackColor = Theme.SidebarBack
        End If
    End Sub

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property Selected As Boolean
        Get
            Return isSelected
        End Get
        Set(value As Boolean)
            isSelected = value
            UpdateColor()
        End Set
    End Property

End Class
