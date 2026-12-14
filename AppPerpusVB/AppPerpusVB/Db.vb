Imports System.IO
Imports System.Text.Json
Imports MySqlConnector

''' <summary>
''' Koneksi dan helper query MySQL. Mendukung konfigurasi eksternal lewat dbconfig.json
''' agar mudah dipindah antar komputer tanpa compile ulang.
''' </summary>
Public Module Db

    Private Class DbConfigData
        Public Property Host As String = "localhost"
        Public Property Port As String = "3306"
        Public Property DatabaseName As String = "db_perpustakaan"
        Public Property DbUser As String = "root"
        Public Property DbPassword As String = ""
    End Class

    Public Property Host As String = "localhost"
    Public Property Port As String = "3306"
    Public Property DatabaseName As String = "db_perpustakaan"
    Public Property DbUser As String = "root"
    Public Property DbPassword As String = ""

    Private ReadOnly ConfigPath As String = Path.Combine(AppContext.BaseDirectory, "dbconfig.json")

    Sub New()
        MuatConfig()
    End Sub

    Public Sub MuatConfig()
        Try
            If File.Exists(ConfigPath) Then
                Dim json As String = File.ReadAllText(ConfigPath)
                Dim cfg As DbConfigData = JsonSerializer.Deserialize(Of DbConfigData)(json)
                If cfg IsNot Nothing Then
                    Host = If(cfg.Host, "localhost")
                    Port = If(cfg.Port, "3306")
                    DatabaseName = If(cfg.DatabaseName, "db_perpustakaan")
                    DbUser = If(cfg.DbUser, "root")
                    DbPassword = If(cfg.DbPassword, "")
                End If
            End If
        Catch
        End Try
    End Sub

    Public Sub SimpanConfig(h As String, p As String, dbName As String, u As String, pwd As String)
        Host = h.Trim()
        Port = p.Trim()
        DatabaseName = dbName.Trim()
        DbUser = u.Trim()
        DbPassword = pwd
        Dim cfg As New DbConfigData With {
            .Host = Host, .Port = Port, .DatabaseName = DatabaseName,
            .DbUser = DbUser, .DbPassword = DbPassword
        }
        Dim opt As New JsonSerializerOptions With {.WriteIndented = True}
        File.WriteAllText(ConfigPath, JsonSerializer.Serialize(cfg, opt))
    End Sub

    Private Function ConnStr() As String
        Return $"Server={Host};Port={Port};Database={DatabaseName};User ID={DbUser};Password={DbPassword};CharacterSet=utf8mb4;Pooling=true;MinimumPoolSize=2;MaximumPoolSize=30"
    End Function

    Public Function Open() As MySqlConnection
        Dim c As New MySqlConnection(ConnStr())
        c.Open()
        Return c
    End Function

    Public Function TestConnection(h As String, p As String, dbName As String, u As String, pwd As String, ByRef errMsg As String) As Boolean
        Try
            Dim cs As String = $"Server={h.Trim()};Port={p.Trim()};Database={dbName.Trim()};User ID={u.Trim()};Password={pwd};CharacterSet=utf8mb4;ConnectionTimeout=4"
            Using c As New MySqlConnection(cs)
                c.Open()
            End Using
            errMsg = ""
            Return True
        Catch ex As Exception
            errMsg = ex.Message
            Return False
        End Try
    End Function

    Public Function P(name As String, value As Object) As MySqlParameter
        If value Is Nothing Then value = DBNull.Value
        Return New MySqlParameter(name, value)
    End Function

    Public Function GetTable(sql As String, ParamArray ps() As MySqlParameter) As DataTable
        Using c As MySqlConnection = Open()
            Using cmd As New MySqlCommand(sql, c)
                If ps IsNot Nothing Then cmd.Parameters.AddRange(ps)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    Dim dt As New DataTable()
                    dt.Load(rd)
                    Return dt
                End Using
            End Using
        End Using
    End Function

    Public Function Scalar(sql As String, ParamArray ps() As MySqlParameter) As Object
        Using c As MySqlConnection = Open()
            Using cmd As New MySqlCommand(sql, c)
                If ps IsNot Nothing Then cmd.Parameters.AddRange(ps)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    Public Function ScalarInt(sql As String, ParamArray ps() As MySqlParameter) As Integer
        Dim v As Object = Scalar(sql, ps)
        If v Is Nothing OrElse IsDBNull(v) Then Return 0
        Return Convert.ToInt32(v)
    End Function

    Public Function Execute(sql As String, ParamArray ps() As MySqlParameter) As Integer
        Using c As MySqlConnection = Open()
            Using cmd As New MySqlCommand(sql, c)
                If ps IsNot Nothing Then cmd.Parameters.AddRange(ps)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

End Module
