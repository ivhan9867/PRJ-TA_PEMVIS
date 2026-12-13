Imports MySqlConnector

''' <summary>
''' Koneksi dan helper query MySQL. Ubah konstanta di bawah sesuai server MySQL kamu.
''' </summary>
Public Module Db

    Public Const Host As String = "localhost"
    Public Const Port As String = "3306"
    Public Const DatabaseName As String = "db_perpustakaan"
    Public Const DbUser As String = "root"
    Public Const DbPassword As String = ""

    Private ReadOnly ConnStr As String =
        $"Server={Host};Port={Port};Database={DatabaseName};User ID={DbUser};Password={DbPassword};CharacterSet=utf8mb4"

    Public Function Open() As MySqlConnection
        Dim c As New MySqlConnection(ConnStr)
        c.Open()
        Return c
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
