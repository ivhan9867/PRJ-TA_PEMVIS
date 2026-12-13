''' <summary>Data user yang sedang login.</summary>
Public Module Session

    Public Property UserId As String = ""
    Public Property Username As String = ""
    Public Property NamaUser As String = ""
    Public Property Level As String = ""

    Public ReadOnly Property IsAdmin As Boolean
        Get
            Return String.Equals(Level, "Admin", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Public Sub Reset()
        UserId = ""
        Username = ""
        NamaUser = ""
        Level = ""
    End Sub

End Module
