Public Class nClase

    Private Clase As New dClase

    Public Function BalotarioxCategoriaMostrar(ByVal dts As eBalotario) As DataTable
        Return Clase.MostrarBalotarioxCategoria(dts)
    End Function

    Public Function BalotarioxOrdenMostrar(ByVal dts As eBalotario) As DataTable
        Return Clase.MostrarBalotarioxOrden(dts)
    End Function

    Public Function BalotarioActualizarOrdenxCategoria(ByVal dts As eBalotario, ByVal dv As DataView) As Boolean
        Return Clase.ActualizarOrdenxCategoria(dts, dv)
    End Function

End Class
