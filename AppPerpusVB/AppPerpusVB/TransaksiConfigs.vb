''' <summary>Definisi halaman Peminjaman dan Pengembalian.</summary>
Public Module TransaksiConfigs

    Public Function Peminjaman() As TransaksiConfig
        Dim perp As String = If(DbSchema.PerpanjanganTersedia, "pm.Jumlah_Perpanjangan", "0")
        Return New TransaksiConfig With {
            .Title = "Peminjaman",
            .PkColumn = "ID_Peminjaman",
            .ListSelect = "SELECT pm.ID_Peminjaman, pm.Tanggal_Peminjaman, pm.Tanggal_Pengembalian, pm.Total_Pinjam, " &
                          "agt.Nama_Anggota, usr.Nama_User, " & perp & " AS Perpanjangan " &
                          "FROM peminjaman pm " &
                          "INNER JOIN anggota agt ON agt.ID_Anggota = pm.ID_Anggota " &
                          "INNER JOIN `user` usr ON usr.ID_User = pm.ID_User",
            .OrderBy = "ID_Peminjaman DESC",
            .SearchColumns = New String() {"pm.ID_Peminjaman", "agt.Nama_Anggota"},
            .Columns = New List(Of GridCol) From {
                New GridCol("ID Peminjaman", "ID_Peminjaman"),
                New GridCol("Tanggal Pinjam", "Tanggal_Peminjaman"),
                New GridCol("Tanggal Kembali", "Tanggal_Pengembalian"),
                New GridCol("Total Pinjam", "Total_Pinjam"),
                New GridCol("Anggota", "Nama_Anggota"),
                New GridCol("Petugas", "Nama_User"),
                New GridCol("Diperpanjang", "Perpanjangan")
            },
            .DetailTitle = "Detail Peminjaman",
            .DetailSql = "SELECT bk.ID_Buku, bk.Judul_Buku, pmd.Jumlah_Pinjam, " & SqlFrag.Sisa("pmd") & " AS Sisa, " &
                         "CASE WHEN pmd.Status_Peminjaman = 'Sedang dipinjam' AND " & SqlFrag.Sisa("pmd") & " < pmd.Jumlah_Pinjam " &
                         "THEN 'Sebagian dikembalikan' ELSE pmd.Status_Peminjaman END AS Status_Peminjaman " &
                         "FROM detail_peminjaman pmd INNER JOIN buku bk ON bk.ID_Buku = pmd.ID_Buku " &
                         "WHERE pmd.ID_Peminjaman = @id ORDER BY bk.Judul_Buku",
            .DetailColumns = New List(Of GridCol) From {
                New GridCol("ID Buku", "ID_Buku"),
                New GridCol("Judul", "Judul_Buku"),
                New GridCol("Dipinjam", "Jumlah_Pinjam"),
                New GridCol("Belum Kembali", "Sisa"),
                New GridCol("Status", "Status_Peminjaman")
            },
            .FormFactory = Function(done As Action) New FormPeminjamanBaru(done),
            .RowActions = New List(Of RowActionDef) From {
                New RowActionDef With {.Text = "CETAK BUKTI", .Handler = AddressOf BuktiTransaksi.CetakPeminjaman, .Back = Theme.Amber},
                New RowActionDef With {.Text = "PERPANJANG", .Handler = AddressOf Perpanjangan.Jalankan, .Back = Theme.TealDark, .RefreshAfter = True},
                New RowActionDef With {.Text = "BATALKAN", .Handler = AddressOf Pembatalan.BatalkanPeminjaman, .Back = Theme.Danger, .AdminOnly = True, .RefreshAfter = True}
            }
        }
    End Function

    Public Function Pengembalian() As TransaksiConfig
        Return New TransaksiConfig With {
            .Title = "Pengembalian",
            .PkColumn = "ID_Pengembalian",
            .ListSelect = "SELECT png.ID_Pengembalian, png.Tanggal_Dikembalikan, png.ID_Peminjaman, usr.Nama_User " &
                          "FROM pengembalian png " &
                          "INNER JOIN `user` usr ON usr.ID_User = png.ID_User",
            .OrderBy = "ID_Pengembalian DESC",
            .SearchColumns = New String() {"png.ID_Pengembalian", "png.ID_Peminjaman"},
            .Columns = New List(Of GridCol) From {
                New GridCol("ID Pengembalian", "ID_Pengembalian"),
                New GridCol("Tanggal Dikembalikan", "Tanggal_Dikembalikan"),
                New GridCol("ID Peminjaman", "ID_Peminjaman"),
                New GridCol("Petugas", "Nama_User")
            },
            .DetailTitle = "Detail Pengembalian",
            .DetailSql = "SELECT bk.ID_Buku, bk.Judul_Buku, dp.Jumlah_Kembali, dp.Jumlah_Denda " &
                         "FROM detail_pengembalian dp INNER JOIN buku bk ON bk.ID_Buku = dp.ID_Buku " &
                         "WHERE dp.ID_Pengembalian = @id ORDER BY bk.Judul_Buku",
            .DetailColumns = New List(Of GridCol) From {
                New GridCol("ID Buku", "ID_Buku"),
                New GridCol("Judul", "Judul_Buku"),
                New GridCol("Jumlah Kembali", "Jumlah_Kembali"),
                New GridCol("Denda (Rp)", "Jumlah_Denda")
            },
            .FormFactory = Function(done As Action) New FormPengembalianBaru(done),
            .RowActions = New List(Of RowActionDef) From {
                New RowActionDef With {.Text = "BATALKAN", .Handler = AddressOf Pembatalan.BatalkanPengembalian, .Back = Theme.Danger, .AdminOnly = True, .RefreshAfter = True}
            }
        }
    End Function

End Module
