Public Class ComboBoxItems

    Public Property Key As String
    Public Property Nombre As String

    Public Overrides Function ToString() As String
        Return Nombre
    End Function

End Class
