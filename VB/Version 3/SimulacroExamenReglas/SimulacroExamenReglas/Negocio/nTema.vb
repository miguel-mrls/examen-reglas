Public Class nTema

    Private Tema As New dTema

    Public Function TemaInsertar(ByVal dts As eTema) As Boolean
        Return Tema.InsertarTema(dts)
    End Function
    Public Function TemaActualizar(ByVal dts As eTema) As Boolean
        Return Tema.ActualizarTema(dts)
    End Function

    Public Function TemaEliminar(ByVal dts As eTema) As Boolean
        Return Tema.EliminarTema(dts)
    End Function

    Public Function TemaMostrar(ByVal dts As eTema) As DataTable
        Return Tema.MostrarTema(dts)
    End Function
End Class
