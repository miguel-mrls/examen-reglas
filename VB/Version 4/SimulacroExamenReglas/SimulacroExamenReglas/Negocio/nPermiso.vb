Public Class nPermiso

    Private Permiso As New dPermiso

    Public Function PermisoActualizar(ByVal dts As ePermiso, ByVal ListPermiso As List(Of ePermiso)) As Boolean
        Return Permiso.ActualizarPermiso(dts, ListPermiso)
    End Function

    Public Function PermisoMostrarRol(ByVal dts As ePermiso) As DataTable
        Return Permiso.MostrarPermisoRol(dts)
    End Function

    Public Function PermisoCheck(ByVal dts As ePermiso) As Boolean
        Return Permiso.CheckPermiso(dts)
    End Function

End Class
