Public Class nRol

    Private Rol As New dRol

    Public Function RolInsertar(ByVal dts As eRol, ByVal ListPermiso As List(Of ePermiso)) As Boolean
        Return Rol.InsertarRol(dts, ListPermiso)
    End Function
    Public Function RolActualizar(ByVal dts As eRol, ByVal ListPermiso As List(Of ePermiso)) As Boolean
        Return Rol.ActualizarRol(dts, ListPermiso)
    End Function

    Public Function RolEliminar(ByVal dts As eRol) As Boolean
        Return Rol.EliminarRol(dts)
    End Function

    Public Function RolMostrar(ByVal dts As eRol) As DataTable
        Return Rol.MostrarRol(dts)
    End Function

    Public Function RolMostrarxNivel(ByVal dts As eRol) As DataTable
        Return Rol.MostrarRolxNivel(dts)
    End Function

End Class
