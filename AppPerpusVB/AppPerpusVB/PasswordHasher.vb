Imports System.Security.Cryptography

''' <summary>
''' Hash password PBKDF2-SHA256 dengan salt acak. Akun lama (MD5) tetap bisa login dan
''' otomatis di-upgrade ke format baru saat login berhasil.
''' Format: pbkdf2$iterasi$salt(base64)$hash(base64) - muat di kolom CHAR(100).
''' </summary>
Public Module PasswordHasher

    Private Const Prefix As String = "pbkdf2$"
    Private Const Iterations As Integer = 100000

    Public Function Hash(password As String) As String
        Dim salt As Byte() = RandomNumberGenerator.GetBytes(16)
        Dim h As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32)
        Return Prefix & Iterations.ToString() & "$" & Convert.ToBase64String(salt) & "$" & Convert.ToBase64String(h)
    End Function

    ''' <summary>True jika hash tersimpan masih format lama (MD5) dan perlu di-upgrade.</summary>
    Public Function IsLegacy(stored As String) As Boolean
        Return Not stored.Trim().StartsWith(Prefix, StringComparison.Ordinal)
    End Function

    Public Function Verify(password As String, stored As String) As Boolean
        If String.IsNullOrEmpty(stored) Then Return False
        Dim s As String = stored.Trim()
        If IsLegacy(s) Then
            Return String.Equals(HashMd5(password), s, StringComparison.OrdinalIgnoreCase)
        End If
        Try
            Dim parts As String() = s.Split("$"c)
            If parts.Length <> 4 Then Return False
            Dim iter As Integer = Integer.Parse(parts(1))
            Dim salt As Byte() = Convert.FromBase64String(parts(2))
            Dim expected As Byte() = Convert.FromBase64String(parts(3))
            Dim actual As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, salt, iter, HashAlgorithmName.SHA256, expected.Length)
            Return CryptographicOperations.FixedTimeEquals(actual, expected)
        Catch
            Return False
        End Try
    End Function

End Module
