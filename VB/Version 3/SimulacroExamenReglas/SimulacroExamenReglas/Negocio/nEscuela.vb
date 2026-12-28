Public Class nEscuela

    Private Escuela As New dEscuela

    Public Function EscuelaInsertar(ByVal dts As eEscuela) As Boolean
        Return Escuela.InsertarEscuela(dts)
    End Function
    Public Function EscuelaActualizar(ByVal dts As eEscuela) As Boolean
        Return Escuela.ActualizarEscuela(dts)
    End Function

    Public Function EscuelaMostrar() As eEscuela
        Return Escuela.MostrarEscuela()
    End Function

End Class
