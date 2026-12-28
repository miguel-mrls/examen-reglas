Public Class nBalotario

    Private Balotario As New dBalotario

    Public Function BalotarioInsertar(ByVal dts As eBalotario, ByVal ListAlter As List(Of eAlternativa), ByVal ListClase As List(Of eClase)) As Boolean
        Return Balotario.InsertarBalotario(dts, ListAlter, ListClase)
    End Function

    Public Function BalotarioActualizar(ByVal dts As eBalotario, ByVal ListAlter As List(Of eAlternativa), ByVal ListClase As List(Of eClase)) As Boolean
        Return Balotario.ActualizarBalotario(dts, ListAlter, ListClase)
    End Function

    Public Function BalotarioEliminar(ByVal dts As eBalotario) As Boolean
        Return Balotario.EliminarBalotario(dts)
    End Function

    Public Function BalotarioMostrar(ByVal dts As eBalotario) As DataTable
        Return Balotario.MostrarBalotario(dts)
    End Function

    Public Function BalotarioDatosMostrar(ByVal dts As eBalotario) As DataTable
        Return Balotario.MostrarBalotarioDatos(dts)
    End Function

End Class
