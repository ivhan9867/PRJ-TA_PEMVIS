''' <summary>Potongan SQL yang dipakai bersama oleh banyak query.</summary>
Public Module SqlFrag

    ''' <summary>
    ''' Jumlah eksemplar pada satu baris detail_peminjaman yang BELUM dikembalikan
    ''' (jumlah dipinjam dikurangi total yang sudah dikembalikan, termasuk pengembalian sebagian).
    ''' </summary>
    Public Function Sisa(tbl As String) As String
        Return "(" & tbl & ".Jumlah_Pinjam - COALESCE((SELECT SUM(dpk.Jumlah_Kembali) FROM pengembalian pgk " &
               "INNER JOIN detail_pengembalian dpk ON dpk.ID_Pengembalian = pgk.ID_Pengembalian " &
               "WHERE pgk.ID_Peminjaman = " & tbl & ".ID_Peminjaman AND dpk.ID_Buku = " & tbl & ".ID_Buku), 0))"
    End Function

End Module
