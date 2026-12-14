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
    Private ReadOnly lblDate As New Label With {.AutoSize = True, .ForeColor = Theme.TextMuted, .Font = Theme.BaseFont}
    Private ReadOnly btnProfile As New Button With {
        .FlatStyle = FlatStyle.Flat, .BackColor = Color.White, .ForeColor = Theme.TextDark,
        .Font = Theme.BoldFont, .AutoSize = True, .Cursor = Cursors.Hand}
    Private ReadOnly profileMenu As New ContextMenuStrip()
    Private ReadOnly clock As New System.Windows.Forms.Timer With {.Interval = 1000}

    Private Const SidebarWidth As Integer = 240

    Public Sub New()
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Text = "App Perpustakaan - " & LaporanInfo.Instansi
        ClientSize = New Size(1280, 720)
        MinimumSize = New Size(1100, 650)
        StartPosition = FormStartPosition.CenterScreen
        Font = Theme.BaseFont
        BackColor = Theme.PageBack

        Dim logo As Image = Theme.LoadImage("LogoAppPerpus.png")
        If logo IsNot Nothing Then Icon = Icon.FromHandle(DirectCast(logo, Bitmap).GetHicon())

        BuildSidebar(logo)
        BuildLayout()
        BuildMenuItems()

        Navigate("dashboard")

        UpdateClock()
        AddHandler clock.Tick, Sub(s, e) UpdateClock()
        clock.Start()
    End Sub

    Private sidebar As Panel
    Private header As Panel

    Private Sub BuildSidebar(logo As Image)
        sidebar = New Panel With {.Dock = DockStyle.Left, .Width = SidebarWidth, .BackColor = Theme.SidebarBack}

        Dim top As New Panel With {.Dock = DockStyle.Top, .Height = 70, .BackColor = Theme.SidebarBack}
        Dim pic As New PictureBox With {.Image = logo, .SizeMode = PictureBoxSizeMode.Zoom, .Size = New Size(40, 40), .Location = New Point(16, 15)}
        Dim lbl As New Label With {
            .Text = "App Perpustakaan", .ForeColor = Color.White, .Font = Theme.SubTitleFont,
            .AutoSize = False, .TextAlign = ContentAlignment.MiddleLeft, .Location = New Point(64, 10), .Size = New Size(170, 50)}
        lbl.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        top.Controls.Add(pic)
        top.Controls.Add(lbl)

        Dim foot As New Panel With {.Dock = DockStyle.Bottom, .Height = 52, .BackColor = Color.FromArgb(27, 36, 46)}
        foot.Controls.Add(New Label With {
            .Text = LaporanInfo.Unit & vbCrLf & LaporanInfo.Universitas,
            .ForeColor = Color.FromArgb(140, 155, 170), .Font = New Font("Segoe UI", 8.0F),
            .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter})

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
        lblDate.Location = New Point(24, 19)
        header.Controls.Add(lblDate)

        btnProfile.FlatAppearance.BorderColor = Color.FromArgb(220, 224, 228)
        btnProfile.Text = "  " & Session.NamaUser & "  (" & Session.Level & ")  "
        btnProfile.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnProfile.Location = New Point(header.Width - 330, 12)
        header.Controls.Add(btnProfile)
        AddHandler header.Resize,
            Sub(s, e)
                btnProfile.Left = header.Width - btnProfile.Width - 24
            End Sub

        profileMenu.Items.Add("Ganti Password", Nothing, Sub(s, e) Navigate("password"))
        profileMenu.Items.Add(New ToolStripSeparator())
        profileMenu.Items.Add("Keluar", Nothing, Sub(s, e) DoLogout())
        AddHandler btnProfile.Click, Sub(s, e) profileMenu.Show(btnProfile, New Point(0, btnProfile.Height))

        Dim right As New Panel With {.Dock = DockStyle.Fill}
        right.Controls.Add(content)
        right.Controls.Add(header)

        Controls.Add(right)
        Controls.Add(sidebar)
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
        If Session.IsAdmin Then AddItem("lap_log", ChrW(&HE81C), "Log Aktivitas")
    End Sub

    Private Sub AddTitle(text As String)
        Dim lbl As New Label With {
            .Text = text.ToUpper(), .ForeColor = Color.FromArgb(140, 155, 170),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .AutoSize = False, .Size = New Size(SidebarWidth, 30),
            .TextAlign = ContentAlignment.BottomLeft, .Padding = New Padding(18, 0, 0, 4),
            .Margin = New Padding(0)}
        menuFlow.Controls.Add(lbl)
    End Sub

    Private Sub AddItem(key As String, glyph As String, text As String)
        Dim it As New SideItem(key, glyph, text, SidebarWidth)
        AddHandler it.Click, Sub(s, e) Navigate(key)
        items.Add(it)
        menuFlow.Controls.Add(it)
    End Sub

    Private Sub Navigate(key As String)
        Dim baseKey As String = key.Replace("_baru", "")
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
            Case "peminjaman" : ctl = New TransaksiPanel(TransaksiConfigs.Peminjaman())
            Case "pengembalian" : ctl = New TransaksiPanel(TransaksiConfigs.Pengembalian())
            Case "lap_peminjaman" : ctl = New LaporanPanel(LaporanConfigs.Peminjaman())
            Case "lap_anggota" : ctl = New LaporanPanel(LaporanConfigs.Anggota())
            Case "lap_buku" : ctl = New LaporanPanel(LaporanConfigs.Buku())
            Case "lap_terlambat" : ctl = New LaporanPanel(LaporanConfigs.Keterlambatan())
            Case "lap_denda" : ctl = New LaporanPanel(LaporanConfigs.DendaAnggota())
            Case "lap_log" : ctl = New LaporanPanel(LaporanConfigs.LogAktivitas())
            Case Else : ctl = New PanelSegera(key, "")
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

''' <summary>Satu baris menu di sidebar: ikon + teks.</summary>
Friend Class SideItem
    Inherits Panel

    Public ReadOnly Key As String
    Private ReadOnly icon As New Label
    Private ReadOnly txt As New Label
    Private isSelected As Boolean = False
    Private isHover As Boolean = False

    Public Sub New(key As String, glyph As String, text As String, width As Integer)
        Me.Key = key
        Me.Size = New Size(width, 38)
        Me.Margin = New Padding(0)
        Me.Cursor = Cursors.Hand
        Me.BackColor = Theme.SidebarBack

        icon.Text = glyph
        icon.Font = Theme.IconFont
        icon.ForeColor = Color.White
        icon.TextAlign = ContentAlignment.MiddleCenter
        icon.SetBounds(14, 0, 36, 38)
        icon.BackColor = Color.Transparent

        txt.Text = text
        txt.Font = New Font("Segoe UI", 10.5F)
        txt.ForeColor = Color.White
        txt.TextAlign = ContentAlignment.MiddleLeft
        txt.SetBounds(56, 0, width - 56, 38)
        txt.BackColor = Color.Transparent

        Controls.Add(icon)
        Controls.Add(txt)

        AddHandler icon.Click, Sub(s, e) OnClick(EventArgs.Empty)
        AddHandler txt.Click, Sub(s, e) OnClick(EventArgs.Empty)

        For Each c As Control In New Control() {Me, icon, txt}
            AddHandler c.MouseEnter, Sub(s, e) SetHover(True)
            AddHandler c.MouseLeave, Sub(s, e) SetHover(ClientRectangle.Contains(PointToClient(System.Windows.Forms.Cursor.Position)))
        Next
    End Sub

    Private Sub SetHover(state As Boolean)
        isHover = state
        UpdateColor()
    End Sub

    Private Sub UpdateColor()
        If isSelected Then
            BackColor = Theme.Teal
        ElseIf isHover Then
            BackColor = Color.FromArgb(46, 60, 76)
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
