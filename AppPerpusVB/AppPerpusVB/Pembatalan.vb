Imports MySqlConnector

''' <summary>
''' Pembatalan transaksi (khusus Admin). Stok diperbaiki manual karena trigger database
''' hanya bekerja saat INSERT. Setiap pembatalan dicatat di log aktivitas.
''' </summary>
Public Module Pembatalan

    Public Sub BatalkanPeminjaman(owner As IWin32Window, idPeminjaman As String)
        If Not Session.IsAdmin Then
            Theme.Warn("Hanya Admin yang dapat membatalkan transaksi.")
            Return
        End If

        Try
            Dim jmlKembali As Integer = Db.ScalarInt(
                "SELECT COUNT(*) FROM pengembalian WHERE ID_Peminjaman = @id", Db.P("@id", idPeminjaman))
            If jmlKembali > 0 Then
                Theme.Warn("Peminjaman " & idPeminjaman & " sudah memiliki " & jmlKembali & " data pengembalian." & vbCrLf &
                           "Batalkan data pengembaliannya terlebih dahulu di menu Pengembalian.")
                Return
            End If

            Dim detail As DataTable = Db.GetTable(
                "SELECT ID_Buku, Jumlah_Pinjam FROM detail_peminjaman WHERE ID_Peminjaman = @id", Db.P("@id", idPeminjaman))
            Dim total As Integer = 0
            For Each r As DataRow In detail.Rows
                total += Convert.ToInt32(r("Jumlah_Pinjam"))
            Next

            If Not Theme.Ask("Batalkan peminjaman " & idPeminjaman & " ?" & vbCrLf & vbCrLf &
                             "Data peminjaman dihapus dan stok " & total & " buku dikembalikan ke rak." & vbCrLf &
                             "Tindakan ini tidak dapat diurungkan.", "Konfirmasi Pembatalan") Then Return

            Using conn As MySqlConnection = Db.Open()
                Using tx As MySqlTransaction = conn.BeginTransaction()
                    ScalarTx(conn, tx, "SELECT ID_Peminjaman FROM peminjaman WHERE ID_Peminjaman = @id FOR UPDATE", Db.P("@id", idPeminjaman))
                    Dim adaKembali As Object = ScalarTx(conn, tx,
                        "SELECT COUNT(*) FROM pengembalian WHERE ID_Peminjaman = @id", Db.P("@id", idPeminjaman))
                    If Convert.ToInt32(adaKembali) > 0 Then
                        Theme.Warn("Peminjaman ini baru saja memiliki data pengembalian. Pembatalan dihentikan.")
                        Return
                    End If

                    For Each r As DataRow In detail.Rows
                        ExecuteTx(conn, tx, "UPDATE buku SET Stok = Stok + @q WHERE ID_Buku = @b",
                                  Db.P("@q", Convert.ToInt32(r("Jumlah_Pinjam"))), Db.P("@b", r("ID_Buku").ToString()))
                    Next
                    ExecuteTx(conn, tx, "DELETE FROM detail_peminjaman WHERE ID_Peminjaman = @id", Db.P("@id", idPeminjaman))
                    ExecuteTx(conn, tx, "DELETE FROM peminjaman WHERE ID_Peminjaman = @id", Db.P("@id", idPeminjaman))
                    tx.Commit()
                End Using
            End Using

            AuditLog.Catat("Batalkan peminjaman", idPeminjaman & " (" & total & " buku, stok dikembalikan)")
            Theme.Toast("Peminjaman " & idPeminjaman & " dibatalkan")
        Catch ex As Exception
            Theme.Fail("Pembatalan gagal." & vbCrLf & ex.Message)
        End Try
    End Sub

    Public Sub BatalkanPengembalian(owner As IWin32Window, idPengembalian As String)
        If Not Session.IsAdmin Then
            Theme.Warn("Hanya Admin yang dapat membatalkan transaksi.")
            Return
        End If

        Try
            Dim head As DataTable = Db.GetTable(
                "SELECT ID_Peminjaman FROM pengembalian WHERE ID_Pengembalian = @id", Db.P("@id", idPengembalian))
            If head.Rows.Count = 0 Then
                Theme.Warn("Data pengembalian tidak ditemukan")
                Return
            End If
            Dim idPinjam As String = head.Rows(0)("ID_Peminjaman").ToString()

            Dim detail As DataTable = Db.GetTable(
                "SELECT dp.ID_Buku, dp.Jumlah_Kembali, dp.Jumlah_Denda, bk.Judul_Buku " &
                "FROM detail_pengembalian dp INNER JOIN buku bk ON bk.ID_Buku = dp.ID_Buku " &
                "WHERE dp.ID_Pengembalian = @id", Db.P("@id", idPengembalian))
            Dim total As Integer = 0
            Dim denda As Double = 0
            For Each r As DataRow In detail.Rows
                total += Convert.ToInt32(r("Jumlah_Kembali"))
                denda += Convert.ToDouble(r("Jumlah_Denda"))
            Next

            If Not Theme.Ask("Batalkan pengembalian " & idPengembalian & " ?" & vbCrLf & vbCrLf &
                             total & " buku kembali berstatus dipinjam (peminjaman " & idPinjam & ")." & vbCrLf &
                             "Stok berkurang " & total & " dan denda Rp " & denda.ToString("N0") & " dihapus." & vbCrLf &
                             "Tindakan ini tidak dapat diurungkan.", "Konfirmasi Pembatalan") Then Return

            Using conn As MySqlConnection = Db.Open()
                Using tx As MySqlTransaction = conn.BeginTransaction()
                    For Each r As DataRow In detail.Rows
                        Dim q As Integer = Convert.ToInt32(r("Jumlah_Kembali"))
                        Dim idBuku As String = r("ID_Buku").ToString()
                        Dim stok As Object = ScalarTx(conn, tx, "SELECT Stok FROM buku WHERE ID_Buku = @b FOR UPDATE", Db.P("@b", idBuku))
                        If stok Is Nothing OrElse IsDBNull(stok) OrElse Convert.ToInt32(stok) < q Then
                            Theme.Warn("Stok buku '" & r("Judul_Buku").ToString() & "' (" & Convert.ToString(stok) &
                                       ") kurang dari jumlah yang harus ditarik (" & q & ")." & vbCrLf &
                                       "Pembatalan tidak dapat dilakukan.")
                            Return
                        End If
                        ExecuteTx(conn, tx, "UPDATE buku SET Stok = Stok - @q WHERE ID_Buku = @b", Db.P("@q", q), Db.P("@b", idBuku))
                        ExecuteTx(conn, tx,
                            "UPDATE detail_peminjaman SET Status_Peminjaman = 'Sedang dipinjam' WHERE ID_Peminjaman = @p AND ID_Buku = @b",
                            Db.P("@p", idPinjam), Db.P("@b", idBuku))
                    Next
                    ExecuteTx(conn, tx, "DELETE FROM detail_pengembalian WHERE ID_Pengembalian = @id", Db.P("@id", idPengembalian))
                    ExecuteTx(conn, tx, "DELETE FROM pengembalian WHERE ID_Pengembalian = @id", Db.P("@id", idPengembalian))
                    tx.Commit()
                End Using
            End Using

            AuditLog.Catat("Batalkan pengembalian", idPengembalian & " (peminjaman " & idPinjam & ", " & total & " buku)")
            Theme.Toast("Pengembalian " & idPengembalian & " dibatalkan")
        Catch ex As Exception
            Theme.Fail("Pembatalan gagal." & vbCrLf & ex.Message)
        End Try
    End Sub

End Module
