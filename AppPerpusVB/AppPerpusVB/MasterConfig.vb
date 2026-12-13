''' <summary>Jenis input pada form tambah/ubah.</summary>
Public Enum FieldKind
    Teks
    Angka
    Sandi
    Pilihan       ' daftar tetap (Items)
    PilihanSql    ' daftar dari query (kolom 1 = id, kolom 2 = nama)
    Radio
    Tanggal
    Gambar
End Enum

Public Class FieldDef
    Public Property Column As String = ""
    Public Property Label As String = ""
    Public Property Kind As FieldKind = FieldKind.Teks
    Public Property Items As String() = New String() {}
    Public Property ComboSql As String = ""
    Public Property Placeholder As String = ""
    Public Property MaxLength As Integer = 0
    ''' <summary>False = disembunyikan saat mode ubah (contoh: password).</summary>
    Public Property EditableOnUpdate As Boolean = True
    ''' <summary>True = isian harus berformat email yang valid.</summary>
    Public Property IsEmail As Boolean = False
End Class

Public Class GridCol
    Public ReadOnly Header As String
    Public ReadOnly Source As String
    Public ReadOnly IsImage As Boolean

    Public Sub New(header As String, source As String, Optional isImage As Boolean = False)
        Me.Header = header
        Me.Source = source
        Me.IsImage = isImage
    End Sub
End Class

Public Class MasterConfig
    Public Property Title As String = ""
    Public Property Table As String = ""
    Public Property PkColumn As String = ""
    Public Property IdPrefix As String = ""
    Public Property IdDigits As Integer = 3
    Public Property IdLabel As String = "ID"
    ''' <summary>SELECT ... FROM ... (JOIN) tanpa WHERE/ORDER/LIMIT. Wajib memuat kolom PkColumn.</summary>
    Public Property ListSelect As String = ""
    Public Property OrderBy As String = ""
    Public Property SearchColumns As String() = New String() {}
    Public Property UniqueColumn As String = ""
    Public Property UniqueLabel As String = ""
    ''' <summary>Peringatan tambahan pada dialog konfirmasi hapus.</summary>
    Public Property DeleteWarning As String = ""
    ''' <summary>Tombol tambahan untuk baris terpilih (contoh: RESET PASSWORD). Parameter: pemilik dialog, id baris.</summary>
    Public Property ExtraButtonText As String = ""
    Public Property ExtraButtonAction As Action(Of IWin32Window, String) = Nothing
    Public Property Columns As List(Of GridCol) = New List(Of GridCol)()
    Public Property Fields As List(Of FieldDef) = New List(Of FieldDef)()
End Class
