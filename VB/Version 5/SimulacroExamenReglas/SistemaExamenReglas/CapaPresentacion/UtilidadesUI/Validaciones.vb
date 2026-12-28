Module Validaciones

    Public Function EstadoTexto(estado As Integer) As String
        Return If(estado = EstadoActivo, "Activo", "Inactivo")
    End Function

End Module
