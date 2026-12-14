Imports System.Globalization

''' <summary>Bukti transaksi yang bisa dicetak (kertas A5).</summary>
Public Module BuktiTransaksi

    Private ReadOnly Idn As New CultureInfo("id-ID")

    Public Sub CetakPeminjaman(owner As IWin32Window, idPeminjaman As String)
        Dim h As DataTable
        Dim d As DataTable
        Try
            h = Db.GetTable(
                "SELECT pm.ID_Peminjaman, pm.Tanggal_Peminjaman, pm.Tanggal_Pengembalian, " &
                "agt.ID_Anggota, agt.Nama_Anggota, usr.Nama_User " &
                "FROM peminjaman pm " &
                "INNER JOIN anggota agt ON agt.ID_Anggota = pm.ID_Anggota " &
                "INNER JOIN `user` usr ON usr.ID_User = pm.ID_User " &
                "WHERE pm.ID_Peminjaman = @id", Db.P("@id", idPeminjaman))
            d = Db.GetTable(
                "SELECT bk.Judul_Buku, bk.Pengarang_Buku, pmd.Jumlah_Pinjam " &
                "FROM detail_peminjaman pmd INNER JOIN buku bk ON bk.ID_Buku = pmd.ID_Buku " &
                "WHERE pmd.ID_Peminjaman = @id ORDER BY bk.Judul_Buku", Db.P("@id", idPeminjaman))
        Catch ex As Exception
            Theme.Fail("Gagal memuat data peminjaman." & vbCrLf & ex.Message)
            Return
        End Try

        If h.Rows.Count = 0 Then
            Theme.Warn("Data peminjaman tidak ditemukan")
            Return
        End If

        Dim r As DataRow = h.Rows(0)
        Dim tglPinjam As Date = CDate(r("Tanggal_Peminjaman")).Date
        Dim batas As Date = CDate(r("Tanggal_Pengembalian")).Date

        Dim doc As New ReportDoc With {
            .Title = "Bukti Peminjaman Buku",
            .PaperName = "A5",
            .Landscape = False,
            .SignerRole = "Petugas Perpustakaan",
            .SignerName = r("Nama_User").ToString(),
            .LeftSignRole = "Peminjam",
            .LeftSignName = r("Nama_Anggota").ToString()
        }
        doc.Subtitle.Add("No. " & r("ID_Peminjaman").ToString())
        doc.Subtitle.Add("Peminjam: " & r("ID_Anggota").ToString() & " - " & r("Nama_Anggota").ToString())
        doc.Subtitle.Add("Tanggal Pinjam: " & tglPinjam.ToString("dd MMMM yyyy", Idn) &
                         "   |   Batas Kembali: " & batas.ToString("dd MMMM yyyy", Idn))

        doc.Columns.Add(New ReportColumn("No", "", 0.5F, ColAlign.Tengah))
        doc.Columns.Add(New ReportColumn("Judul Buku", "", 3.2F))
        doc.Columns.Add(New ReportColumn("Pengarang", "", 1.9F))
        doc.Columns.Add(New ReportColumn("Jml", "", 0.6F, ColAlign.Tengah))

        Dim total As Integer = 0
        For i As Integer = 0 To d.Rows.Count - 1
            Dim jml As Integer = Convert.ToInt32(d.Rows(i)("Jumlah_Pinjam"))
            total += jml
            doc.Rows.Add(New Object() {(i + 1).ToString(), d.Rows(i)("Judul_Buku").ToString(), d.Rows(i)("Pengarang_Buku").ToString(), jml.ToString()})
        Next

        doc.Summary.Add("Total buku dipinjam: " & total & " buah")
        doc.Summary.Add("Harap kembalikan paling lambat " & batas.ToString("dd-MM-yyyy") & ".")
        doc.Summary.Add("Denda keterlambatan Rp " & Aturan.DendaPerHari.ToString("N0", Idn) & " per hari per buku.")
        doc.ShowPreview(owner)
    End Sub

End Module
