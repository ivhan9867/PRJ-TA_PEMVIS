Imports System.Globalization
Imports MySqlConnector

''' <summary>Definisi tiga laporan: Peminjaman, Anggota, Buku.</summary>
Public Module LaporanConfigs

    Private ReadOnly Idn As New CultureInfo("id-ID")

    Public Function Peminjaman() As LaporanConfig
        Dim cfg As New LaporanConfig With {
            .Title = "Laporan Peminjaman",
            .FileName = "Laporan_Peminjaman",
            .Landscape = True,
            .SelectSql =
                "SELECT dpm.ID_Peminjaman, CONCAT(agt.ID_Anggota, ' - ', agt.Nama_Anggota) AS Anggota, " &
                "bk.Judul_Buku, dpm.Jumlah_Pinjam, dpm.Jumlah_Pinjam - COALESCE(ret.Kembali, 0) AS Sisa, pmj.Tanggal_Peminjaman, pmj.Tanggal_Pengembalian AS Batas_Kembali, " &
                "ret.Tanggal_Dikembalikan, CASE WHEN dpm.Status_Peminjaman = 'Sudah dikembalikan' THEN 'Sudah dikembalikan' " &
                "WHEN pmj.Tanggal_Pengembalian < @today THEN 'Terlambat' " &
                "WHEN COALESCE(ret.Kembali, 0) > 0 THEN 'Sebagian dikembalikan' ELSE 'Sedang dipinjam' END AS Status_Peminjaman, " &
                "COALESCE(ret.Denda, 0) AS Denda " &
                "FROM detail_peminjaman dpm " &
                "INNER JOIN peminjaman pmj ON pmj.ID_Peminjaman = dpm.ID_Peminjaman " &
                "INNER JOIN anggota agt ON agt.ID_Anggota = pmj.ID_Anggota " &
                "INNER JOIN buku bk ON bk.ID_Buku = dpm.ID_Buku " &
                "LEFT JOIN (SELECT png.ID_Peminjaman, dpn.ID_Buku, MAX(png.Tanggal_Dikembalikan) AS Tanggal_Dikembalikan, " &
                "SUM(dpn.Jumlah_Kembali) AS Kembali, SUM(dpn.Jumlah_Denda) AS Denda FROM pengembalian png " &
                "INNER JOIN detail_pengembalian dpn ON dpn.ID_Pengembalian = png.ID_Pengembalian " &
                "GROUP BY png.ID_Peminjaman, dpn.ID_Buku) ret " &
                "ON ret.ID_Peminjaman = dpm.ID_Peminjaman AND ret.ID_Buku = dpm.ID_Buku",
            .OrderBy = "dpm.ID_Peminjaman DESC, bk.Judul_Buku",
            .SearchColumns = New String() {"dpm.ID_Peminjaman", "agt.Nama_Anggota", "bk.Judul_Buku"},
            .DateColumn = "pmj.Tanggal_Peminjaman",
            .DateLabel = "Tanggal Pinjam",
            .DateDefaultOn = True,
            .StaticParams = AddressOf ParamHariIni,
            .Summary = AddressOf RingkasPeminjaman
        }
        cfg.Combos.Add(New ComboFilter With {
            .Label = "Status", .AllText = "Semua Status",
            .Items = New String() {"Sedang dipinjam", "Sebagian dikembalikan", "Terlambat", "Sudah dikembalikan"},
            .Conditions = New String() {"",
                "dpm.Status_Peminjaman = 'Sedang dipinjam' AND COALESCE(ret.Kembali, 0) = 0 AND pmj.Tanggal_Pengembalian >= @today",
                "dpm.Status_Peminjaman = 'Sedang dipinjam' AND COALESCE(ret.Kembali, 0) > 0 AND pmj.Tanggal_Pengembalian >= @today",
                "dpm.Status_Peminjaman = 'Sedang dipinjam' AND pmj.Tanggal_Pengembalian < @today",
                "dpm.Status_Peminjaman = 'Sudah dikembalikan'"}})
        cfg.Columns.Add(New ReportColumn("ID Pinjam", "ID_Peminjaman", 1.2F))
        cfg.Columns.Add(New ReportColumn("Anggota", "Anggota", 2.2F))
        cfg.Columns.Add(New ReportColumn("Judul Buku", "Judul_Buku", 2.4F))
        cfg.Columns.Add(New ReportColumn("Jml", "Jumlah_Pinjam", 0.6F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Sisa", "Sisa", 0.6F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Tgl Pinjam", "Tanggal_Peminjaman", 1.2F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Belum Kembali", "Sisa", 0.9F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Batas Kembali", "Batas_Kembali", 1.2F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Dikembalikan", "Tanggal_Dikembalikan", 1.3F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Status", "Status_Peminjaman", 1.5F))
        cfg.Columns.Add(New ReportColumn("Denda (Rp)", "Denda", 1.1F, ColAlign.Kanan) With {.NumFormat = "N0"})
        Return cfg
    End Function

    Private Function RingkasPeminjaman(dt As DataTable) As List(Of String)
        Dim buku As Long = 0
        Dim sisa As Long = 0
        Dim kembali As Integer = 0
        Dim sebagian As Integer = 0
        Dim telat As Integer = 0
        Dim pinjam As Integer = 0
        Dim denda As Double = 0
        For Each r As DataRow In dt.Rows
            buku += Convert.ToInt64(r("Jumlah_Pinjam"))
            sisa += Convert.ToInt64(r("Sisa"))
            denda += Convert.ToDouble(r("Denda"))
            Select Case r("Status_Peminjaman").ToString().ToLowerInvariant()
                Case "sudah dikembalikan"
                    kembali += 1
                Case "terlambat"
                    telat += 1
                Case "sebagian dikembalikan"
                    sebagian += 1
                Case Else
                    pinjam += 1
            End Select
        Next
        Return New List(Of String) From {
            "Total data: " & dt.Rows.Count & " baris (" & buku & " buku dipinjam, " & sisa & " belum kembali)",
            "Sedang dipinjam: " & pinjam & "   |   Sebagian: " & sebagian & "   |   Terlambat: " & telat & "   |   Sudah dikembalikan: " & kembali,
            "Total denda tercatat: Rp " & denda.ToString("N0", Idn)
        }
    End Function

    Public Function Anggota() As LaporanConfig
        Dim cfg As New LaporanConfig With {
            .Title = "Laporan Anggota Perpustakaan",
            .FileName = "Laporan_Anggota",
            .Landscape = False,
            .SelectSql = "SELECT ID_Anggota, Nama_Anggota, Email, Telepon, Jenis_Kelamin, Tanggal_Bergabung FROM anggota",
            .OrderBy = "ID_Anggota",
            .PkColumn = "ID_Anggota",
            .SearchColumns = New String() {"Nama_Anggota", "Email", "Telepon"},
            .DateColumn = "Tanggal_Bergabung",
            .DateLabel = "Tanggal Bergabung",
            .DateDefaultOn = False,
            .AllowCard = True,
            .Summary = AddressOf RingkasAnggota
        }
        cfg.Combos.Add(New ComboFilter With {
            .Label = "Jenis Kelamin", .AllText = "Semua",
            .Items = New String() {"Laki - laki", "Perempuan"},
            .Condition = "Jenis_Kelamin = @v"})
        cfg.Columns.Add(New ReportColumn("ID", "ID_Anggota", 1.2F))
        cfg.Columns.Add(New ReportColumn("Nama", "Nama_Anggota", 2.2F))
        cfg.Columns.Add(New ReportColumn("Email", "Email", 2.4F))
        cfg.Columns.Add(New ReportColumn("Telepon", "Telepon", 1.5F))
        cfg.Columns.Add(New ReportColumn("Jenis Kelamin", "Jenis_Kelamin", 1.3F))
        cfg.Columns.Add(New ReportColumn("Bergabung", "Tanggal_Bergabung", 1.3F, ColAlign.Tengah))
        Return cfg
    End Function

    Private Function RingkasAnggota(dt As DataTable) As List(Of String)
        Dim lk As Integer = 0
        Dim pr As Integer = 0
        For Each r As DataRow In dt.Rows
            If r("Jenis_Kelamin").ToString().StartsWith("Laki", StringComparison.OrdinalIgnoreCase) Then
                lk += 1
            Else
                pr += 1
            End If
        Next
        Return New List(Of String) From {
            "Total anggota: " & dt.Rows.Count,
            "Laki-laki: " & lk & "   |   Perempuan: " & pr
        }
    End Function

    Public Function Buku() As LaporanConfig
        Dim cfg As New LaporanConfig With {
            .Title = "Laporan Buku Perpustakaan",
            .FileName = "Laporan_Buku",
            .Landscape = True,
            .ImageRowHeight = 56,
            .MaxRows = 1000,
            .ImageSql = "SELECT Gambar FROM buku WHERE ID_Buku = @id",
            .ImageKeyColumn = "ID_Buku",
            .SelectSql =
                "SELECT bk.ID_Buku, bk.Judul_Buku, bk.Pengarang_Buku, bk.Tahun_Terbit, " &
                "ktg.Nama_Kategori, pnb.Nama_Penerbit, bk.Stok " &
                "FROM buku bk " &
                "INNER JOIN kategori ktg ON ktg.ID_Kategori = bk.ID_Kategori " &
                "INNER JOIN penerbit pnb ON pnb.ID_Penerbit = bk.ID_Penerbit",
            .OrderBy = "bk.ID_Buku",
            .SearchColumns = New String() {"bk.Judul_Buku", "bk.Pengarang_Buku"},
            .Summary = AddressOf RingkasBuku
        }
        cfg.Combos.Add(New ComboFilter With {
            .Label = "Kategori", .AllText = "Semua Kategori",
            .SqlItems = "SELECT ID_Kategori, Nama_Kategori FROM kategori ORDER BY Nama_Kategori",
            .Condition = "bk.ID_Kategori = @v"})
        cfg.Combos.Add(New ComboFilter With {
            .Label = "Penerbit", .AllText = "Semua Penerbit",
            .SqlItems = "SELECT ID_Penerbit, Nama_Penerbit FROM penerbit ORDER BY Nama_Penerbit",
            .Condition = "bk.ID_Penerbit = @v"})
        cfg.Combos.Add(New ComboFilter With {
            .Label = "Stok", .AllText = "Semua Stok",
            .Items = New String() {"Tersedia", "Habis"},
            .Conditions = New String() {"", "bk.Stok > 0", "bk.Stok = 0"}})
        cfg.Columns.Add(New ReportColumn("ID Buku", "ID_Buku", 1.2F))
        cfg.Columns.Add(New ReportColumn("Gambar", "Gambar", 0.9F, ColAlign.Tengah) With {.IsImage = True})
        cfg.Columns.Add(New ReportColumn("Judul", "Judul_Buku", 2.6F))
        cfg.Columns.Add(New ReportColumn("Pengarang", "Pengarang_Buku", 1.8F))
        cfg.Columns.Add(New ReportColumn("Tahun", "Tahun_Terbit", 0.8F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Kategori", "Nama_Kategori", 1.4F))
        cfg.Columns.Add(New ReportColumn("Penerbit", "Nama_Penerbit", 1.6F))
        cfg.Columns.Add(New ReportColumn("Stok", "Stok", 0.7F, ColAlign.Tengah))
        Return cfg
    End Function

    Private Function RingkasBuku(dt As DataTable) As List(Of String)
        Dim stok As Long = 0
        Dim habis As Integer = 0
        For Each r As DataRow In dt.Rows
            Dim s As Integer = Convert.ToInt32(r("Stok"))
            stok += s
            If s = 0 Then habis += 1
        Next
        Return New List(Of String) From {
            "Total judul: " & dt.Rows.Count & "   |   Total stok: " & stok,
            "Judul dengan stok habis: " & habis
        }
    End Function

    Private Function ParamHariIni() As MySqlParameter()
        Return New MySqlParameter() {Db.P("@today", Date.Today)}
    End Function

    Public Function Keterlambatan() As LaporanConfig
        Dim hari As String = "DATEDIFF(@today, pmj.Tanggal_Pengembalian)"
        Dim cfg As New LaporanConfig With {
            .Title = "Laporan Keterlambatan Pengembalian",
            .FileName = "Laporan_Keterlambatan",
            .Landscape = True,
            .SelectSql =
                "SELECT dpm.ID_Peminjaman, CONCAT(agt.ID_Anggota, ' - ', agt.Nama_Anggota) AS Anggota, agt.Telepon, " &
                "bk.Judul_Buku, dpm.Jumlah_Pinjam, " & SqlFrag.Sisa("dpm") & " AS Sisa, pmj.Tanggal_Pengembalian AS Batas_Kembali, " &
                hari & " AS Hari_Terlambat, " & hari & " * " & Aturan.DendaPerHari & " * " & SqlFrag.Sisa("dpm") & " AS Denda_Berjalan " &
                "FROM detail_peminjaman dpm " &
                "INNER JOIN peminjaman pmj ON pmj.ID_Peminjaman = dpm.ID_Peminjaman " &
                "INNER JOIN anggota agt ON agt.ID_Anggota = pmj.ID_Anggota " &
                "INNER JOIN buku bk ON bk.ID_Buku = dpm.ID_Buku",
            .BaseWhere = "dpm.Status_Peminjaman = 'Sedang dipinjam' AND pmj.Tanggal_Pengembalian < @today",
            .StaticParams = AddressOf ParamHariIni,
            .OrderBy = "Hari_Terlambat DESC, dpm.ID_Peminjaman",
            .SearchColumns = New String() {"agt.Nama_Anggota", "bk.Judul_Buku", "dpm.ID_Peminjaman"},
            .Summary = AddressOf RingkasTerlambat
        }
        cfg.Columns.Add(New ReportColumn("ID Pinjam", "ID_Peminjaman", 1.2F))
        cfg.Columns.Add(New ReportColumn("Anggota", "Anggota", 2.3F))
        cfg.Columns.Add(New ReportColumn("Telepon", "Telepon", 1.3F))
        cfg.Columns.Add(New ReportColumn("Judul Buku", "Judul_Buku", 2.4F))
        cfg.Columns.Add(New ReportColumn("Jml", "Jumlah_Pinjam", 0.6F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Batas Kembali", "Batas_Kembali", 1.2F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Terlambat (hari)", "Hari_Terlambat", 1.1F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Denda Berjalan (Rp)", "Denda_Berjalan", 1.4F, ColAlign.Kanan) With {.NumFormat = "N0"})
        Return cfg
    End Function

    Private Function RingkasTerlambat(dt As DataTable) As List(Of String)
        Dim buku As Long = 0
        Dim denda As Double = 0
        Dim anggota As New HashSet(Of String)()
        For Each r As DataRow In dt.Rows
            buku += Convert.ToInt64(r("Sisa"))
            denda += Convert.ToDouble(r("Denda_Berjalan"))
            anggota.Add(r("Anggota").ToString())
        Next
        Return New List(Of String) From {
            "Terlambat: " & dt.Rows.Count & " transaksi (" & buku & " buku) dari " & anggota.Count & " anggota",
            "Total denda berjalan sampai hari ini: Rp " & denda.ToString("N0", Idn),
            "Denda dihitung Rp " & Aturan.DendaPerHari.ToString("N0", Idn) & " per hari per buku sampai buku dikembalikan."
        }
    End Function

    Public Function DendaAnggota() As LaporanConfig
        Dim cfg As New LaporanConfig With {
            .Title = "Laporan Denda per Anggota",
            .FileName = "Laporan_Denda_Anggota",
            .Landscape = True,
            .SelectSql =
                "SELECT agt.ID_Anggota, agt.Nama_Anggota, agt.Telepon, " &
                "COALESCE(t.Jml_Terlambat, 0) AS Buku_Terlambat, " &
                "COALESCE(t.Denda_Berjalan, 0) AS Denda_Berjalan, " &
                "COALESCE(r.Denda_Tercatat, 0) AS Denda_Tercatat, " &
                "COALESCE(t.Denda_Berjalan, 0) + COALESCE(r.Denda_Tercatat, 0) AS Total_Denda " &
                "FROM anggota agt " &
                "LEFT JOIN (SELECT pm.ID_Anggota, SUM(" & SqlFrag.Sisa("d") & ") AS Jml_Terlambat, " &
                "SUM(DATEDIFF(@today, pm.Tanggal_Pengembalian) * " & Aturan.DendaPerHari & " * " & SqlFrag.Sisa("d") & ") AS Denda_Berjalan " &
                "FROM detail_peminjaman d INNER JOIN peminjaman pm ON pm.ID_Peminjaman = d.ID_Peminjaman " &
                "WHERE d.Status_Peminjaman = 'Sedang dipinjam' AND pm.Tanggal_Pengembalian < @today " &
                "GROUP BY pm.ID_Anggota) t ON t.ID_Anggota = agt.ID_Anggota " &
                "LEFT JOIN (SELECT pm2.ID_Anggota, SUM(dp.Jumlah_Denda) AS Denda_Tercatat " &
                "FROM pengembalian png " &
                "INNER JOIN detail_pengembalian dp ON dp.ID_Pengembalian = png.ID_Pengembalian " &
                "INNER JOIN peminjaman pm2 ON pm2.ID_Peminjaman = png.ID_Peminjaman " &
                "GROUP BY pm2.ID_Anggota) r ON r.ID_Anggota = agt.ID_Anggota",
            .BaseWhere = "t.Jml_Terlambat > 0 OR r.Denda_Tercatat > 0",
            .StaticParams = AddressOf ParamHariIni,
            .OrderBy = "Total_Denda DESC, agt.Nama_Anggota",
            .SearchColumns = New String() {"agt.Nama_Anggota", "agt.ID_Anggota"},
            .Summary = AddressOf RingkasDenda
        }
        cfg.Columns.Add(New ReportColumn("ID Anggota", "ID_Anggota", 1.2F))
        cfg.Columns.Add(New ReportColumn("Nama Anggota", "Nama_Anggota", 2.4F))
        cfg.Columns.Add(New ReportColumn("Telepon", "Telepon", 1.4F))
        cfg.Columns.Add(New ReportColumn("Buku Terlambat", "Buku_Terlambat", 1.1F, ColAlign.Tengah))
        cfg.Columns.Add(New ReportColumn("Denda Berjalan (Rp)", "Denda_Berjalan", 1.5F, ColAlign.Kanan) With {.NumFormat = "N0"})
        cfg.Columns.Add(New ReportColumn("Denda Tercatat (Rp)", "Denda_Tercatat", 1.5F, ColAlign.Kanan) With {.NumFormat = "N0"})
        cfg.Columns.Add(New ReportColumn("Total Denda (Rp)", "Total_Denda", 1.5F, ColAlign.Kanan) With {.NumFormat = "N0"})
        Return cfg
    End Function

    Private Function RingkasDenda(dt As DataTable) As List(Of String)
        Dim berjalan As Double = 0
        Dim tercatat As Double = 0
        For Each r As DataRow In dt.Rows
            berjalan += Convert.ToDouble(r("Denda_Berjalan"))
            tercatat += Convert.ToDouble(r("Denda_Tercatat"))
        Next
        Return New List(Of String) From {
            "Anggota berdenda: " & dt.Rows.Count,
            "Denda berjalan (belum dikembalikan): Rp " & berjalan.ToString("N0", Idn) & "   |   Denda tercatat (sudah dikembalikan): Rp " & tercatat.ToString("N0", Idn),
            "Total keseluruhan: Rp " & (berjalan + tercatat).ToString("N0", Idn)
        }
    End Function

    Public Function LogAktivitas() As LaporanConfig
        If Not DbSchema.LogTersedia Then DbSchema.Pastikan()
        Dim cfg As New LaporanConfig With {
            .Title = "Log Aktivitas Petugas",
            .FileName = "Log_Aktivitas",
            .Landscape = True,
            .SelectSql =
                "SELECT DATE_FORMAT(l.Waktu, '%d-%m-%Y %H:%i') AS Waktu, COALESCE(u.Nama_User, l.ID_User) AS Petugas, " &
                "l.Aksi, l.Keterangan " &
                "FROM log_aktivitas l LEFT JOIN `user` u ON u.ID_User = l.ID_User",
            .OrderBy = "l.Waktu DESC, l.ID DESC",
            .SearchColumns = New String() {"l.Aksi", "l.Keterangan", "u.Nama_User"},
            .DateColumn = "DATE(l.Waktu)",
            .DateLabel = "Tanggal",
            .DateDefaultOn = False,
            .Summary = AddressOf RingkasLog
        }
        cfg.Columns.Add(New ReportColumn("Waktu", "Waktu", 1.3F))
        cfg.Columns.Add(New ReportColumn("Petugas", "Petugas", 1.6F))
        cfg.Columns.Add(New ReportColumn("Aksi", "Aksi", 1.8F))
        cfg.Columns.Add(New ReportColumn("Keterangan", "Keterangan", 4.5F))
        Return cfg
    End Function

    Private Function RingkasLog(dt As DataTable) As List(Of String)
        Return New List(Of String) From {"Total catatan: " & dt.Rows.Count}
    End Function

End Module
