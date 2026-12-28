Public Class nAjuste

    Private Ajuste As New dAjuste

    Public Function AjusteInsertar(ByVal dts As eAjuste, ByVal ListAjuste As List(Of eAjuste)) As Boolean
        Return Ajuste.InsertarAjuste(dts, ListAjuste)
    End Function

    Public Function AjusteMostrar(ByVal dts As eAjuste) As DataTable
        Return Ajuste.MostrarAjuste(dts)
    End Function

    Public Function AjusteTipoCargar(ByVal dts As eAjuste) As eAjuste
        Return Ajuste.CargarAjusteTipo(dts)
    End Function

End Class
