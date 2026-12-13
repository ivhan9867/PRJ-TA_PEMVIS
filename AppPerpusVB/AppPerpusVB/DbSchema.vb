''' <summary>
''' Menambahkan tabel/kolom yang dibutuhkan fitur baru ke database lama secara otomatis
''' (sekali saja, saat login). Tidak mengubah data yang sudah ada.
''' </summary>
Public Module DbSchema

    Public Property PerpanjanganTersedia As Boolean = False
    Public Property LogTersedia As Boolean = False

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
    End Sub

End Module
