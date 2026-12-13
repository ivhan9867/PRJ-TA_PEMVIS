''' <summary>Mencatat tindakan penting petugas ke tabel log_aktivitas (gagal mencatat tidak mengganggu proses).</summary>
Public Module AuditLog

    Public Sub Catat(aksi As String, keterangan As String)
        Try
            Dim ket As String = If(keterangan.Length > 250, keterangan.Substring(0, 250), keterangan)
            Db.Execute(
                "INSERT INTO log_aktivitas (Waktu, ID_User, Aksi, Keterangan) VALUES (@w, @u, @a, @k)",
                Db.P("@w", Date.Now), Db.P("@u", Session.UserId), Db.P("@a", aksi), Db.P("@k", ket))
        Catch
        End Try
    End Sub

End Module
