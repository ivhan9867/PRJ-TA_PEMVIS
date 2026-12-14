''' <summary>Aturan peminjaman dinamis (dapat diubah dari menu Pengaturan dan disimpan di database).</summary>
Public Module Aturan
    ''' <summary>Lama peminjaman (hari) sampai batas kembali.</summary>
    Public Property LamaPinjamHari As Integer = 7
    ''' <summary>Denda keterlambatan per hari (Rupiah).</summary>
    Public Property DendaPerHari As Integer = 500
    ''' <summary>Berapa kali satu peminjaman boleh diperpanjang.</summary>
    Public Property MaksPerpanjangan As Integer = 2
    ''' <summary>Jumlah maksimal buku yang boleh dipinjam satu anggota sekaligus.</summary>
    Public Property MaksBukuPerAnggota As Integer = 5
    ''' <summary>True = anggota yang masih punya buku terlambat tidak boleh meminjam lagi.</summary>
    Public Property BlokirJikaTerlambat As Boolean = True
End Module
