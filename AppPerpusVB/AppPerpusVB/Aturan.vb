''' <summary>Aturan peminjaman yang dipakai bersama oleh form dan laporan.</summary>
Public Module Aturan
    ''' <summary>Lama peminjaman (hari) sampai batas kembali.</summary>
    Public Const LamaPinjamHari As Integer = 7
    ''' <summary>Denda keterlambatan per hari (Rupiah).</summary>
    Public Const DendaPerHari As Integer = 500
    ''' <summary>Berapa kali satu peminjaman boleh diperpanjang.</summary>
    Public Const MaksPerpanjangan As Integer = 2
    ''' <summary>Jumlah maksimal buku yang boleh dipinjam satu anggota sekaligus.</summary>
    Public Const MaksBukuPerAnggota As Integer = 5
    ''' <summary>True = anggota yang masih punya buku terlambat tidak boleh meminjam lagi.</summary>
    Public Const BlokirJikaTerlambat As Boolean = True
End Module
