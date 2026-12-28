Public Class nUsuario

    Private Usuario As New dUsuario

    Public Function UsuarioInsertar(ByVal dts As eUsuario) As Boolean
        Return Usuario.InsertarUsuario(dts)
    End Function
    Public Function UsuarioActualizar(ByVal dts As eUsuario) As Boolean
        Return Usuario.ActualizarUsuario(dts)
    End Function

    Public Function UsuarioEliminar(ByVal dts As eUsuario) As Boolean
        Return Usuario.EliminarUsuario(dts)
    End Function

    Public Function UsuarioMostrar(ByVal dts As eUsuario) As DataTable
        Return Usuario.MostrarUsuario(dts)
    End Function

    Public Function UsuarioValidar(ByVal dts As eUsuario) As eUsuario
        Return Usuario.ValidarUsuario(dts)
    End Function

End Class
