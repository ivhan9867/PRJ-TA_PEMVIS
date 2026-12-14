''' <summary>
''' Identitas yang tampil di kop, tanda tangan laporan, dan kartu anggota.
''' Dapat diubah langsung lewat menu Pengaturan.
''' </summary>
Public Module LaporanInfo
    Public Property Unit As String = "Direktorat Perpustakaan"
    Public Property Universitas As String = "Universitas Negeri Surabaya"
    Public Property Alamat As String = "Surabaya, Jawa Timur"

    Public ReadOnly Property Instansi As String
        Get
            Return (Unit & " " & Universitas).Trim()
        End Get
    End Property

    Public Property Kota As String = "Surabaya"
    Public Property Penandatangan As String = "Ivhan Afika Prila"
    ''' <summary>Tulisan di atas nama penanda tangan, contoh: "Kepala Perpustakaan".</summary>
    Public Property Jabatan As String = "Direktorat Perpustakaan"
End Module
