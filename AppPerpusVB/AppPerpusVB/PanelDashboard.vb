Imports System.Globalization
Imports MySqlConnector

''' <summary>
''' Dashboard: kartu ringkasan, grafik aktivitas 7 hari, donat status, daftar perlu perhatian,
''' buku terpopuler, dan aksi cepat. Data diperbarui otomatis tiap 1 menit.
''' </summary>
Public Class PanelDashboard
    Inherits UserControl

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")

    Private ReadOnly navigate As Action(Of String)

    Private ReadOnly lblGreeting As New Label With {.AutoSize = True, .Font = Theme.TitleFont, .ForeColor = Theme.TextDark, .Margin = New Padding(0)}
    Private ReadOnly lblDate As New Label With {.AutoSize = True, .ForeColor = Theme.TextMuted, .Margin = New Padding(2, 2, 0, 0)}
    Private ReadOnly btnRefresh As Button = Theme.MakeButton("SEGARKAN", Theme.Gray, 120)

    Private ReadOnly cardAnggota As New StatCard("Anggota", ChrW(&HE716))
    Private ReadOnly cardBuku As New StatCard("Judul buku", ChrW(&HE82D))
    Private ReadOnly cardPinjam As New StatCard("Sedang dipinjam", ChrW(&HE896))
    Private ReadOnly cardTerlambat As New StatCard("Terlambat", ChrW(&HE7BA))

    Private ReadOnly chart As New BarChart("Dipinjam", "Dikembalikan")
    Private ReadOnly donut As New DonutChart()
    Private ReadOnly attention As New AttentionList()
    Private ReadOnly populer As New HBarList("Belum ada peminjaman bulan ini")
    Private ReadOnly refreshTimer As New System.Windows.Forms.Timer With {.Interval = 60000}

    Public Sub New(navigateTo As Action(Of String))
        navigate = navigateTo
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        BackColor = Theme.PageBack
        Font = Theme.BaseFont
        AutoScroll = True
        AutoScrollMinSize = New Size(0, 660)

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 5, .Padding = New Padding(24, 16, 24, 14)}
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 64.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 104.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 54.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 46.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48.0F))

        ' ---- header ----
        Dim head As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
        head.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        head.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        head.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        Dim pnlText As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown, .WrapContents = False}
        pnlText.Controls.Add(lblGreeting)
        pnlText.Controls.Add(lblDate)
        btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRefresh.Margin = New Padding(0, 4, 0, 0)
        head.Controls.Add(pnlText, 0, 0)
        head.Controls.Add(btnRefresh, 1, 0)
        root.Controls.Add(head, 0, 0)

        ' ---- kartu ringkasan ----
        Dim kpi As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 1, .Margin = New Padding(0, 0, 0, 12)}
        For i As Integer = 1 To 4
            kpi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next
        cardAnggota.Margin = New Padding(0, 0, 12, 0)
        cardBuku.Margin = New Padding(0, 0, 12, 0)
        cardPinjam.Margin = New Padding(0, 0, 12, 0)
        cardTerlambat.Margin = New Padding(0)
        kpi.Controls.Add(cardAnggota, 0, 0)
        kpi.Controls.Add(cardBuku, 1, 0)
        kpi.Controls.Add(cardPinjam, 2, 0)
        kpi.Controls.Add(cardTerlambat, 3, 0)
        root.Controls.Add(kpi, 0, 1)

        ' ---- grafik ----
        Dim rowCharts As TableLayoutPanel = TwoColumns(60.0F, 40.0F)
        Dim cChart As New CardPanel("Aktivitas 7 hari terakhir") With {.Margin = New Padding(0, 0, 12, 12)}
        cChart.Controls.Add(chart)
        Dim cDonut As New CardPanel("Status peminjaman") With {.Margin = New Padding(0, 0, 0, 12)}
        cDonut.Controls.Add(donut)
        rowCharts.Controls.Add(cChart, 0, 0)
        rowCharts.Controls.Add(cDonut, 1, 0)
        root.Controls.Add(rowCharts, 0, 2)

        ' ---- bawah ----
        Dim rowBottom As TableLayoutPanel = TwoColumns(50.0F, 50.0F)
        Dim cAttn As New CardPanel("Perlu perhatian") With {.Margin = New Padding(0, 0, 12, 12)}
        cAttn.Controls.Add(attention)
        Dim cPop As New CardPanel("Buku terpopuler bulan ini") With {.Margin = New Padding(0, 0, 0, 12)}
        cPop.Controls.Add(populer)
        rowBottom.Controls.Add(cAttn, 0, 0)
        rowBottom.Controls.Add(cPop, 1, 0)
        root.Controls.Add(rowBottom, 0, 3)

        ' ---- aksi cepat ----
        Dim actions As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False}
        AddAction(actions, "PEMINJAMAN BARU", Theme.Teal, 190, "peminjaman_baru")
        AddAction(actions, "PENGEMBALIAN", Theme.TealDark, 160, "pengembalian_baru")
        If Session.IsAdmin Then AddAction(actions, "TAMBAH ANGGOTA", Theme.Gray, 170, "anggota_baru")
        AddAction(actions, "LAPORAN KETERLAMBATAN", Theme.Amber, 230, "lap_terlambat")
        root.Controls.Add(actions, 0, 4)

        Controls.Add(root)

        AddHandler cardAnggota.Click, Sub(s, e) navigate.Invoke(If(Session.IsAdmin, "anggota", "lap_anggota"))
        AddHandler cardBuku.Click, Sub(s, e) navigate.Invoke(If(Session.IsAdmin, "buku", "lap_buku"))
        AddHandler cardPinjam.Click, Sub(s, e) navigate.Invoke("peminjaman")
        AddHandler cardTerlambat.Click, Sub(s, e) navigate.Invoke("lap_terlambat")
        AddHandler btnRefresh.Click, Sub(s, e) LoadData(False)
        AddHandler refreshTimer.Tick, Sub(s, e) LoadData(True)
        refreshTimer.Start()

        LoadData(False)
    End Sub

    Private Shared Function TwoColumns(left As Single, right As Single) As TableLayoutPanel
        Dim t As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Margin = New Padding(0)}
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, left))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, right))
        Return t
    End Function

    Private Sub AddAction(host As FlowLayoutPanel, text As String, color As Color, width As Integer, key As String)
        Dim b As Button = Theme.MakeButton(text, color, width)
        AddHandler b.Click, Sub(s, e) navigate.Invoke(key)
        host.Controls.Add(b)
    End Sub

    Private Shared Function Sapaan() As String
        Dim h As Integer = Date.Now.Hour
        If h < 11 Then Return "Selamat pagi"
        If h < 15 Then Return "Selamat siang"
        If h < 18 Then Return "Selamat sore"
        Return "Selamat malam"
    End Function

    Private Shared Function Num(v As Object) As Integer
        If v Is Nothing OrElse IsDBNull(v) Then Return 0
        Return Convert.ToInt32(v)
    End Function

    Private Sub LoadData(silent As Boolean)
        lblGreeting.Text = Sapaan() & ", " & Session.NamaUser
        lblDate.Text = Date.Now.ToString("dddd, d MMMM yyyy", Idn) & "  -  " & LaporanInfo.Instansi

        Try
            Dim today As Date = Date.Today
            Dim awalBulan As New Date(today.Year, today.Month, 1)

            ' ---- ringkasan master ----
            Dim m As DataRow = Db.GetTable(
                "SELECT (SELECT COUNT(*) FROM anggota) AS Anggota, " &
                "(SELECT COUNT(*) FROM anggota WHERE Tanggal_Bergabung >= @m) AS AnggotaBaru, " &
                "(SELECT COUNT(*) FROM buku) AS Judul, " &
                "(SELECT COUNT(*) FROM buku WHERE Stok = 0) AS Habis", Db.P("@m", awalBulan)).Rows(0)
            Dim jmlAnggota As Integer = Num(m("Anggota"))
            Dim anggotaBaru As Integer = Num(m("AnggotaBaru"))
            Dim jmlJudul As Integer = Num(m("Judul"))
            Dim habis As Integer = Num(m("Habis"))

            ' ---- status peminjaman ----
            Dim s As DataRow = Db.GetTable(
                "SELECT COALESCE(SUM(CASE WHEN d.Status_Peminjaman = 'Sudah dikembalikan' THEN 1 ELSE 0 END), 0) AS Kembali, " &
                "COALESCE(SUM(CASE WHEN d.Status_Peminjaman = 'Sedang dipinjam' AND pm.Tanggal_Pengembalian >= @t THEN 1 ELSE 0 END), 0) AS Dipinjam, " &
                "COALESCE(SUM(CASE WHEN d.Status_Peminjaman = 'Sedang dipinjam' AND pm.Tanggal_Pengembalian < @t THEN 1 ELSE 0 END), 0) AS Terlambat, " &
                "COALESCE(SUM(CASE WHEN d.Status_Peminjaman = 'Sedang dipinjam' THEN " & SqlFrag.Sisa("d") & " ELSE 0 END), 0) AS BukuAktif, " &
                "COALESCE(SUM(CASE WHEN d.Status_Peminjaman = 'Sedang dipinjam' AND pm.Tanggal_Pengembalian BETWEEN @t AND @t7 THEN 1 ELSE 0 END), 0) AS TempoMinggu, " &
                "COALESCE(SUM(CASE WHEN d.Status_Peminjaman = 'Sedang dipinjam' AND pm.Tanggal_Pengembalian < @t " &
                "THEN DATEDIFF(@t, pm.Tanggal_Pengembalian) * " & Aturan.DendaPerHari & " * " & SqlFrag.Sisa("d") & " ELSE 0 END), 0) AS Denda " &
                "FROM detail_peminjaman d INNER JOIN peminjaman pm ON pm.ID_Peminjaman = d.ID_Peminjaman",
                Db.P("@t", today), Db.P("@t7", today.AddDays(7))).Rows(0)
            Dim kembali As Integer = Num(s("Kembali"))
            Dim dipinjam As Integer = Num(s("Dipinjam"))
            Dim terlambat As Integer = Num(s("Terlambat"))
            Dim bukuAktif As Integer = Num(s("BukuAktif"))
            Dim tempoMinggu As Integer = Num(s("TempoMinggu"))
            Dim denda As Double = Convert.ToDouble(s("Denda"))

            cardAnggota.SetData(jmlAnggota.ToString("N0", Idn),
                                If(anggotaBaru > 0, "+" & anggotaBaru & " bergabung bulan ini", "Belum ada anggota baru bulan ini"),
                                If(anggotaBaru > 0, Tone.Sukses, Tone.Netral))
            cardBuku.SetData(jmlJudul.ToString("N0", Idn),
                             If(habis > 0, habis & " judul stok habis", "Semua stok tersedia"),
                             If(habis > 0, Tone.Peringatan, Tone.Sukses))
            cardPinjam.SetData(bukuAktif.ToString("N0", Idn),
                               tempoMinggu & " jatuh tempo 7 hari ke depan", Tone.Netral)
            cardTerlambat.SetData(terlambat.ToString("N0", Idn),
                                  If(terlambat > 0, "Denda berjalan Rp " & denda.ToString("N0", Idn), "Tidak ada keterlambatan"),
                                  If(terlambat > 0, Tone.Bahaya, Tone.Sukses), terlambat > 0)
            donut.SetData(kembali, dipinjam, terlambat)

            ' ---- grafik 7 hari ----
            Dim start As Date = today.AddDays(-6)
            Dim labels(6) As String
            Dim serA(6) As Double
            Dim serB(6) As Double
            For i As Integer = 0 To 6
                labels(i) = start.AddDays(i).ToString("ddd", Idn)
            Next
            For Each r As DataRow In Db.GetTable(
                    "SELECT Tanggal_Peminjaman AS Tgl, SUM(Total_Pinjam) AS Jml FROM peminjaman " &
                    "WHERE Tanggal_Peminjaman BETWEEN @d1 AND @d2 GROUP BY Tanggal_Peminjaman",
                    Db.P("@d1", start), Db.P("@d2", today)).Rows
                Dim idx As Integer = (CDate(r("Tgl")).Date - start).Days
                If idx >= 0 AndAlso idx <= 6 Then serA(idx) = Convert.ToDouble(r("Jml"))
            Next
            For Each r As DataRow In Db.GetTable(
                    "SELECT png.Tanggal_Dikembalikan AS Tgl, SUM(dp.Jumlah_Kembali) AS Jml FROM pengembalian png " &
                    "INNER JOIN detail_pengembalian dp ON dp.ID_Pengembalian = png.ID_Pengembalian " &
                    "WHERE png.Tanggal_Dikembalikan BETWEEN @d1 AND @d2 GROUP BY png.Tanggal_Dikembalikan",
                    Db.P("@d1", start), Db.P("@d2", today)).Rows
                Dim idx As Integer = (CDate(r("Tgl")).Date - start).Days
                If idx >= 0 AndAlso idx <= 6 Then serB(idx) = Convert.ToDouble(r("Jml"))
            Next
            chart.SetData(labels, serA, serB)

            ' ---- perlu perhatian ----
            Dim perhatian As New List(Of AttnItem)()
            Dim joinSql As String =
                "FROM detail_peminjaman d INNER JOIN peminjaman pm ON pm.ID_Peminjaman = d.ID_Peminjaman " &
                "INNER JOIN anggota agt ON agt.ID_Anggota = pm.ID_Anggota INNER JOIN buku bk ON bk.ID_Buku = d.ID_Buku "

            For Each r As DataRow In Db.GetTable(
                    "SELECT agt.Nama_Anggota, bk.Judul_Buku, DATEDIFF(@t, pm.Tanggal_Pengembalian) AS Hari " & joinSql &
                    "WHERE d.Status_Peminjaman = 'Sedang dipinjam' AND pm.Tanggal_Pengembalian < @t ORDER BY Hari DESC LIMIT 4",
                    Db.P("@t", today)).Rows
                perhatian.Add(New AttnItem With {
                    .Kind = Tone.Bahaya,
                    .Badge = "Terlambat " & Num(r("Hari")) & " hari",
                    .Text = r("Nama_Anggota").ToString() & "  -  " & r("Judul_Buku").ToString()})
            Next
            For Each r As DataRow In Db.GetTable(
                    "SELECT agt.Nama_Anggota, bk.Judul_Buku, pm.Tanggal_Pengembalian AS Batas " & joinSql &
                    "WHERE d.Status_Peminjaman = 'Sedang dipinjam' AND pm.Tanggal_Pengembalian BETWEEN @t AND @t1 " &
                    "ORDER BY pm.Tanggal_Pengembalian LIMIT 3",
                    Db.P("@t", today), Db.P("@t1", today.AddDays(1))).Rows
                perhatian.Add(New AttnItem With {
                    .Kind = Tone.Peringatan,
                    .Badge = If(CDate(r("Batas")).Date = today, "Jatuh tempo hari ini", "Jatuh tempo besok"),
                    .Text = r("Nama_Anggota").ToString() & "  -  " & r("Judul_Buku").ToString()})
            Next
            For Each r As DataRow In Db.GetTable(
                    "SELECT Judul_Buku, Stok FROM buku WHERE Stok <= 1 ORDER BY Stok, Judul_Buku LIMIT 3").Rows
                perhatian.Add(New AttnItem With {
                    .Kind = Tone.Netral,
                    .Badge = If(Num(r("Stok")) = 0, "Stok habis", "Stok tinggal 1"),
                    .Text = r("Judul_Buku").ToString()})
            Next
            attention.SetData(perhatian)

            ' ---- buku terpopuler ----
            Dim pop As New List(Of KeyValuePair(Of String, Integer))()
            For Each r As DataRow In Db.GetTable(
                    "SELECT bk.Judul_Buku, SUM(d.Jumlah_Pinjam) AS Jml FROM detail_peminjaman d " &
                    "INNER JOIN peminjaman pm ON pm.ID_Peminjaman = d.ID_Peminjaman " &
                    "INNER JOIN buku bk ON bk.ID_Buku = d.ID_Buku " &
                    "WHERE pm.Tanggal_Peminjaman >= @m GROUP BY bk.ID_Buku, bk.Judul_Buku ORDER BY Jml DESC, bk.Judul_Buku LIMIT 5",
                    Db.P("@m", awalBulan)).Rows
                pop.Add(New KeyValuePair(Of String, Integer)(r("Judul_Buku").ToString(), Num(r("Jml"))))
            Next
            populer.SetData(pop)
        Catch ex As Exception
            If Not silent Then Theme.Fail("Gagal memuat dashboard." & vbCrLf & vbCrLf & ex.GetType().Name & ": " & ex.Message)
        End Try
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            refreshTimer.Stop()
            refreshTimer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
