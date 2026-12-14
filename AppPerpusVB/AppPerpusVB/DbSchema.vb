''' <summary>
''' Menambahkan tabel, kolom, dan index pendukung ke database secara otomatis saat login.
''' Juga memuat pengaturan dinamis (aturan peminjaman &amp; identitas instansi).
''' </summary>
Public Module DbSchema

    Public Property PerpanjanganTersedia As Boolean = False
    Public Property LogTersedia As Boolean = False
    Public Property PengaturanTersedia As Boolean = False

    Public Sub Pastikan()
        Try
            Dim n As Integer = Db.ScalarInt(
                "SELECT COUNT(*) FROM information_schema.COLUMNS " &
                "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'peminjaman' AND COLUMN_NAME = 'Jumlah_Perpanjangan'")
            If n = 0 Then
                Db.Execute("ALTER TABLE `peminjaman` ADD COLUMN `Jumlah_Perpanjangan` INT NOT NULL DEFAULT 0")
            End If
            PerpanjanganTersedia = True
        Catch
            PerpanjanganTersedia = False
        End Try

        Try
            Db.Execute(
                "CREATE TABLE IF NOT EXISTS `log_aktivitas` (" &
                "`ID` INT NOT NULL AUTO_INCREMENT, " &
                "`Waktu` DATETIME NOT NULL, " &
                "`ID_User` CHAR(10) NOT NULL, " &
                "`Aksi` VARCHAR(60) NOT NULL, " &
                "`Keterangan` VARCHAR(255) NOT NULL DEFAULT '', " &
                "PRIMARY KEY (`ID`))")
            LogTersedia = True
        Catch
            LogTersedia = False
        End Try

        Try
            Db.Execute(
                "CREATE TABLE IF NOT EXISTS `pengaturan` (" &
                "`Kunci` VARCHAR(60) NOT NULL, " &
                "`Nilai` VARCHAR(255) NOT NULL DEFAULT '', " &
                "PRIMARY KEY (`Kunci`))")
            PengaturanTersedia = True
            MuatPengaturan()
        Catch
            PengaturanTersedia = False
        End Try

        ' Index untuk mempercepat pencarian & filter laporan/dashboard
        PastikanIndex("detail_peminjaman", "idx_detail_status", "Status_Peminjaman")
        PastikanIndex("peminjaman", "idx_pinjam_tgl", "Tanggal_Peminjaman")
        PastikanIndex("peminjaman", "idx_pinjam_batas", "Tanggal_Pengembalian")
        PastikanIndex("buku", "idx_buku_judul", "Judul_Buku")
        PastikanIndex("anggota", "idx_anggota_nama", "Nama_Anggota")
    End Sub

    Private Sub PastikanIndex(tableName As String, indexName As String, colName As String)
        Try
            Dim ada As Integer = Db.ScalarInt(
                "SELECT COUNT(*) FROM information_schema.STATISTICS " &
                "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @t AND INDEX_NAME = @i",
                Db.P("@t", tableName), Db.P("@i", indexName))
            If ada = 0 Then
                Db.Execute($"CREATE INDEX `{indexName}` ON `{tableName}` (`{colName}`)")
            End If
        Catch
        End Try
    End Sub

    Public Sub MuatPengaturan()
        If Not PengaturanTersedia Then Return
        Try
            Dim dt As DataTable = Db.GetTable("SELECT Kunci, Nilai FROM `pengaturan`")
            For Each r As DataRow In dt.Rows
                Dim k As String = r("Kunci").ToString()
                Dim v As String = r("Nilai").ToString()
                Dim n As Integer
                Select Case k
                    Case "LamaPinjamHari" : If Integer.TryParse(v, n) AndAlso n > 0 Then Aturan.LamaPinjamHari = n
                    Case "DendaPerHari" : If Integer.TryParse(v, n) AndAlso n >= 0 Then Aturan.DendaPerHari = n
                    Case "MaksPerpanjangan" : If Integer.TryParse(v, n) AndAlso n >= 0 Then Aturan.MaksPerpanjangan = n
                    Case "MaksBukuPerAnggota" : If Integer.TryParse(v, n) AndAlso n > 0 Then Aturan.MaksBukuPerAnggota = n
                    Case "BlokirJikaTerlambat" : Aturan.BlokirJikaTerlambat = (v = "1" OrElse v.Equals("True", StringComparison.OrdinalIgnoreCase))
                    Case "Instansi_Unit" : If v <> "" Then LaporanInfo.Unit = v
                    Case "Instansi_Universitas" : If v <> "" Then LaporanInfo.Universitas = v
                    Case "Instansi_Alamat" : If v <> "" Then LaporanInfo.Alamat = v
                    Case "Instansi_Kota" : If v <> "" Then LaporanInfo.Kota = v
                    Case "Instansi_Penandatangan" : If v <> "" Then LaporanInfo.Penandatangan = v
                    Case "Instansi_Jabatan" : If v <> "" Then LaporanInfo.Jabatan = v
                End Select
            Next
        Catch
        End Try
    End Sub

    Public Sub SimpanPengaturan(kunci As String, nilai As String)
        If Not PengaturanTersedia Then Return
        Db.Execute(
            "INSERT INTO `pengaturan` (Kunci, Nilai) VALUES (@k, @v) " &
            "ON DUPLICATE KEY UPDATE Nilai = VALUES(Nilai)",
            Db.P("@k", kunci), Db.P("@v", nilai))
    End Sub

End Module
