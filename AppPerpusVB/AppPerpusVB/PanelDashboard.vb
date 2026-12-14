Imports System.Globalization

''' <summary>
''' Dashboard Modern (Dribbble Royal Navy &amp; Coral Red):
''' 4 KPI Card beranimasi, Status Hari Ini, Grafik 7 Hari, Donut Status, dan Top 3 Buku Terpopuler.
''' </summary>
Public Class PanelDashboard
    Inherits UserControl

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")
    Private ReadOnly navigate As Action(Of String)

    Private ReadOnly cardAnggota As New StatCard("Total Anggota", ChrW(&HE716))
    Private ReadOnly cardBuku As New StatCard("Judul Buku", ChrW(&HE82D))
    Private ReadOnly cardPinjam As New StatCard("Sedang Dipinjam", ChrW(&HE736))
    Private ReadOnly cardTerlambat As New StatCard("Terlambat", ChrW(&HE7BA))

    Private ReadOnly todayStatus As New TodayStatusControl()
    Private ReadOnly chart As New BarChart("Dipinjam", "Dikembalikan")
    Private ReadOnly donut As New DonutChart()
    Private ReadOnly topBooks As New TopBooksControl()
    Private ReadOnly refreshTimer As New System.Windows.Forms.Timer With {.Interval = 60000}

    Public Sub New(navigateTo As Action(Of String))
        navigate = navigateTo
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        BackColor = Theme.PageBack
        Font = Theme.BaseFont
        AutoScroll = True
        AutoScrollMinSize = New Size(0, 620)
        Theme.HideScrollBars(Me)

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3,
            .Padding = New Padding(22, 10, 22, 18), .BackColor = Theme.PageBack
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 114.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

        ' ---- Baris 1: 4 KPI Cards ----
        Dim kpi As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 1, .Margin = New Padding(0, 0, 0, 14), .BackColor = Theme.PageBack}
        For i As Integer = 1 To 4
            kpi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next
        cardAnggota.Margin = New Padding(0, 0, 14, 0)
        cardBuku.Margin = New Padding(0, 0, 14, 0)
        cardPinjam.Margin = New Padding(0, 0, 14, 0)
        cardTerlambat.Margin = New Padding(0)
        kpi.Controls.Add(cardAnggota, 0, 0)
        kpi.Controls.Add(cardBuku, 1, 0)
        kpi.Controls.Add(cardPinjam, 2, 0)
        kpi.Controls.Add(cardTerlambat, 3, 0)
        root.Controls.Add(kpi, 0, 0)

        ' ---- Baris 2: Status Hari Ini (kiri) + Grafik 7 Hari (kanan) ----
        Dim rowMid As TableLayoutPanel = TwoColumns(46.0F, 54.0F)
        Dim cStatus As New CardPanel("Status Hari Ini", Date.Now.ToString("dd MMM yyyy", Idn)) With {.Margin = New Padding(0, 0, 14, 14)}
        cStatus.Controls.Add(todayStatus)
        Dim cChart As New CardPanel("Aktivitas 7 Hari Terakhir", "Buku dipinjam vs dikembalikan") With {.Margin = New Padding(0, 0, 0, 14)}
        cChart.Controls.Add(chart)
        rowMid.Controls.Add(cStatus, 0, 0)
        rowMid.Controls.Add(cChart, 1, 0)
        root.Controls.Add(rowMid, 0, 1)

        ' ---- Baris 3: Donut Status (kiri) + Top 3 Buku Terpopuler (kanan) ----
        Dim rowBot As TableLayoutPanel = TwoColumns(46.0F, 54.0F)
        Dim cDonut As New CardPanel("Distribusi Peminjaman", "Seluruh transaksi") With {.Margin = New Padding(0, 0, 14, 0)}
        cDonut.Controls.Add(donut)
        Dim cTop As New CardPanel("Top 3 Buku Terpopuler", Date.Now.ToString("MMMM yyyy", Idn)) With {.Margin = New Padding(0)}
        cTop.Controls.Add(topBooks)
        rowBot.Controls.Add(cDonut, 0, 0)
        rowBot.Controls.Add(cTop, 1, 0)
        root.Controls.Add(rowBot, 0, 2)

        Controls.Add(root)

        ' Navigasi klik kartu KPI & banner status
        AddHandler cardAnggota.Click, Sub(s, e) navigate.Invoke(If(Session.IsAdmin, "anggota", "lap_anggota"))
        AddHandler cardBuku.Click, Sub(s, e) navigate.Invoke(If(Session.IsAdmin, "buku", "lap_buku"))
        AddHandler cardPinjam.Click, Sub(s, e) navigate.Invoke("peminjaman")
        AddHandler cardTerlambat.Click, Sub(s, e) navigate.Invoke("lap_terlambat")
        AddHandler todayStatus.TileClicked,
            Sub(idx As Integer)
                Select Case idx
                    Case 0 : navigate.Invoke("peminjaman")
                    Case 1 : navigate.Invoke("lap_peminjaman")
                    Case 2 : navigate.Invoke("lap_buku")
                End Select
            End Sub
        AddHandler todayStatus.BannerClicked,
            Sub(s, e)
                Using dlg As New NotifikasiTerlambatDialog()
                    dlg.ShowDialog(FindForm())
                End Using
                LoadData(True)
            End Sub

        AddHandler refreshTimer.Tick, Sub(s, e) LoadData(True)
        refreshTimer.Start()

        LoadData(False)
    End Sub

    Private Shared Function TwoColumns(left As Single, right As Single) As TableLayoutPanel
        Dim t As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Margin = New Padding(0), .BackColor = Theme.PageBack}
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, left))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, right))
        Return t
    End Function

    Private Shared Function Num(v As Object) As Integer
        If v Is Nothing OrElse IsDBNull(v) Then Return 0
        Return Convert.ToInt32(v)
    End Function

    Private Sub LoadData(silent As Boolean)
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

            cardAnggota.SetData(jmlAnggota, If(anggotaBaru > 0, "+" & anggotaBaru & " baru bulan ini", "Anggota terdaftar"), If(anggotaBaru > 0, Tone.Sukses, Tone.Netral))
            cardBuku.SetData(jmlJudul, If(habis > 0, habis & " stok habis", "Semua tersedia"), If(habis > 0, Tone.Peringatan, Tone.Sukses))
            cardPinjam.SetData(bukuAktif, tempoMinggu & " jatuh tempo 7H", Tone.Netral)
            cardTerlambat.SetData(terlambat, If(terlambat > 0, "Denda Rp " & denda.ToString("N0", Idn), "Semua tepat waktu"), If(terlambat > 0, Tone.Bahaya, Tone.Sukses), terlambat > 0)

            ' Status Hari Ini + Banner Aksen Coral Red (ringkas & anti-terpotong)
            todayStatus.SetData(
                bukuAktif, tempoMinggu, habis,
                "Perlu Perhatian",
                If(terlambat > 0, terlambat & " Peminjaman Terlambat", "Semua Terkendali"),
                If(terlambat > 0, "Denda berjalan Rp " & denda.ToString("N0", Idn), "Tidak ada keterlambatan hari ini"),
                terlambat > 0)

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

            ' ---- Top 3 Buku Terpopuler ----
            Dim topList As New List(Of TopBookItem)()
            For Each r As DataRow In Db.GetTable(
                    "SELECT bk.Judul_Buku, bk.Pengarang_Buku, SUM(d.Jumlah_Pinjam) AS Jml FROM detail_peminjaman d " &
                    "INNER JOIN peminjaman pm ON pm.ID_Peminjaman = d.ID_Peminjaman " &
                    "INNER JOIN buku bk ON bk.ID_Buku = d.ID_Buku " &
                    "WHERE pm.Tanggal_Peminjaman >= @m GROUP BY bk.ID_Buku, bk.Judul_Buku, bk.Pengarang_Buku " &
                    "ORDER BY Jml DESC, bk.Judul_Buku LIMIT 3",
                    Db.P("@m", awalBulan)).Rows
                topList.Add(New TopBookItem With {
                    .Judul = r("Judul_Buku").ToString(),
                    .Pengarang = r("Pengarang_Buku").ToString(),
                    .Jumlah = Num(r("Jml"))
                })
            Next
            topBooks.SetData(topList)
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
