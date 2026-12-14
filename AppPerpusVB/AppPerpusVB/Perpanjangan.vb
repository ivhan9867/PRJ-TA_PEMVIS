Imports System.Globalization

''' <summary>Perpanjangan batas kembali satu transaksi peminjaman.</summary>
Public Module Perpanjangan

    Public Sub Jalankan(owner As IWin32Window, idPeminjaman As String)
        If Not DbSchema.PerpanjanganTersedia Then
            DbSchema.Pastikan()
            If Not DbSchema.PerpanjanganTersedia Then
                Theme.Warn("Fitur perpanjangan membutuhkan kolom tambahan di database, dan penambahannya gagal." & vbCrLf &
                           "Pastikan user MySQL memiliki izin ALTER TABLE.")
                Return
            End If
        End If

        Try
            Dim dt As DataTable = Db.GetTable(
                "SELECT pm.Tanggal_Pengembalian, pm.Jumlah_Perpanjangan, " &
                "(SELECT COUNT(*) FROM detail_peminjaman d WHERE d.ID_Peminjaman = pm.ID_Peminjaman " &
                "AND d.Status_Peminjaman = 'Sedang dipinjam') AS Aktif " &
                "FROM peminjaman pm WHERE pm.ID_Peminjaman = @id", Db.P("@id", idPeminjaman))
            If dt.Rows.Count = 0 Then
                Theme.Warn("Data peminjaman tidak ditemukan")
                Return
            End If

            Dim r As DataRow = dt.Rows(0)
            Dim batas As Date = CDate(r("Tanggal_Pengembalian")).Date
            Dim kali As Integer = Convert.ToInt32(r("Jumlah_Perpanjangan"))
            Dim aktif As Integer = Convert.ToInt32(r("Aktif"))

            If aktif = 0 Then
                Theme.Warn("Semua buku pada peminjaman ini sudah dikembalikan, tidak perlu diperpanjang.")
                Return
            End If
            If batas < Date.Today Then
                Dim telat As Integer = (Date.Today - batas).Days
                Theme.Warn("Peminjaman ini sudah terlambat " & telat & " hari." & vbCrLf &
                           "Buku yang terlambat tidak dapat diperpanjang. Silahkan proses pengembalian terlebih dahulu.")
                Return
            End If
            If kali >= Aturan.MaksPerpanjangan Then
                Theme.Warn("Batas perpanjangan sudah tercapai (maksimal " & Aturan.MaksPerpanjangan & " kali).")
                Return
            End If

            Dim baru As Date = batas.AddDays(Aturan.LamaPinjamHari)
            Dim pesan As String =
                "Perpanjang peminjaman " & idPeminjaman & " ?" & vbCrLf & vbCrLf &
                "Batas kembali: " & batas.ToString("dd-MM-yyyy") & " menjadi " & baru.ToString("dd-MM-yyyy") &
                " (+" & Aturan.LamaPinjamHari & " hari)" & vbCrLf &
                "Perpanjangan ke-" & (kali + 1) & " dari maksimal " & Aturan.MaksPerpanjangan
            If Not Theme.Ask(pesan, "Konfirmasi Perpanjangan") Then Return

            Dim n As Integer = Db.Execute(
                "UPDATE peminjaman SET Tanggal_Pengembalian = @t, Jumlah_Perpanjangan = Jumlah_Perpanjangan + 1 " &
                "WHERE ID_Peminjaman = @id AND Jumlah_Perpanjangan = @k",
                Db.P("@t", baru), Db.P("@id", idPeminjaman), Db.P("@k", kali))
            If n > 0 Then
                AuditLog.Catat("Perpanjang peminjaman", idPeminjaman & " sampai " & baru.ToString("dd-MM-yyyy"))
                Theme.Toast("Diperpanjang. Batas kembali baru: " & baru.ToString("dd MMMM yyyy", New CultureInfo("id-ID")))
            Else
                Theme.Warn("Data peminjaman baru saja berubah. Silahkan coba lagi.")
            End If
        Catch ex As Exception
            Theme.Fail("Perpanjangan gagal." & vbCrLf & ex.Message)
        End Try
    End Sub

End Module
