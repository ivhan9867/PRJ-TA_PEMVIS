Imports MySqlConnector

''' <summary>Helper query di dalam transaksi database (dipakai peminjaman & pengembalian).</summary>
Public Module DbTx

    Public Function ExecuteTx(c As MySqlConnection, tx As MySqlTransaction, sql As String, ParamArray ps() As MySqlParameter) As Integer
        Using cmd As New MySqlCommand(sql, c, tx)
            If ps IsNot Nothing Then cmd.Parameters.AddRange(ps)
            Return cmd.ExecuteNonQuery()
        End Using
    End Function

    Public Function ScalarTx(c As MySqlConnection, tx As MySqlTransaction, sql As String, ParamArray ps() As MySqlParameter) As Object
        Using cmd As New MySqlCommand(sql, c, tx)
            If ps IsNot Nothing Then cmd.Parameters.AddRange(ps)
            Return cmd.ExecuteScalar()
        End Using
    End Function

End Module
