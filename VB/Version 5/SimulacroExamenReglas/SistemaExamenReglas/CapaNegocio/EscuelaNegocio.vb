Imports System.Data.SQLite

Public Class EscuelaNegocio
    Private ReadOnly _DAO As New EscuelaDAO()

    Public Function ObtenerEscuelaDatos() As Escuela
        Try
            Dim escuela As Escuela = _DAO.ObtenerDatos()
            If escuela Is Nothing Then Return Nothing
            Dim nombre As String = Crypt.CryptAES_Decrypt(escuela.NombreEscuela)
            Dim direccion As String = Crypt.CryptAES_Decrypt(escuela.DireccionEscuela)

            If nombre = String.Empty Then
                Throw New Exception("Error al tratar de desencriptar los datos de la escuela, revisar tabla.")
            End If
            If direccion = String.Empty Then
                Throw New Exception("Error al tratar de desencriptar los datos de la escuela, revisar tabla.")
            End If

            escuela.NombreEscuela = nombre
            escuela.DireccionEscuela = direccion
            Return escuela
        Catch ex As Exception When (ex.InnerException IsNot Nothing AndAlso TypeOf ex.InnerException Is SQLiteException)
            Throw New Exception(ex.Message, ex)
        Catch ex As Exception
            Throw New Exception("Capa Negocio: " & ex.Message, ex)
        End Try
    End Function

    Public Sub IngresarEscuela(escuela As Escuela)
        Try
            'Validaciones de negocio
            If String.IsNullOrWhiteSpace(escuela.NombreEscuela) Then
                Throw New Exception("El Nombre es obligatorio.")
            End If
            If String.IsNullOrWhiteSpace(escuela.DireccionEscuela) Then
                Throw New Exception("La Direccion es obligatorio.")
            End If

            escuela.NombreEscuela = Crypt.CryptAES_Encrypt(escuela.NombreEscuela)
            escuela.DireccionEscuela = Crypt.CryptAES_Encrypt(escuela.DireccionEscuela)

            Dim exito = _DAO.Insertar(escuela)
            If Not exito Then
                Throw New Exception("No se pudo registrar Escuela. Intente nuevamente.")
            End If
        Catch ex As Exception When (ex.InnerException IsNot Nothing AndAlso TypeOf ex.InnerException Is SQLiteException)
            Throw New Exception(ex.Message, ex)
        Catch ex As Exception
            Throw New Exception("Capa Negocio: " & ex.Message, ex)
        End Try
    End Sub

    Public Sub ActualizarEscuela(escuela As Escuela)
        Try
            'Validaciones de negocio
            If String.IsNullOrWhiteSpace(escuela.NombreEscuela) Then
                Throw New Exception("El Nombre es obligatorio.")
            End If
            If String.IsNullOrWhiteSpace(escuela.DireccionEscuela) Then
                Throw New Exception("La Direccion es obligatorio.")
            End If

            escuela.NombreEscuela = Crypt.CryptAES_Encrypt(escuela.NombreEscuela)
            escuela.DireccionEscuela = Crypt.CryptAES_Encrypt(escuela.DireccionEscuela)

            Dim exito = _DAO.Actualizar(escuela)
            If Not exito Then
                Throw New Exception("No se pudo actualizar Escuela. Intente nuevamente.")
            End If
        Catch ex As Exception When (ex.InnerException IsNot Nothing AndAlso TypeOf ex.InnerException Is SQLiteException)
            Throw New Exception(ex.Message, ex)
        Catch ex As Exception
            Throw New Exception("Capa Negocio: " & ex.Message, ex)
        End Try
    End Sub

End Class
