Imports System.Data.SQLite

Public Class TemasNegocio
    Private ReadOnly _DAO As New TemasDAO()

    Public Function ListarTemas() As DataTable
        Try
            Dim temasList As List(Of Temas) = _DAO.ListarTemasAll()
            If temasList Is Nothing Then Return Nothing

            Dim dt As New DataTable()
            Dim props = GetType(Temas).GetProperties()

            For Each p In props
                dt.Columns.Add(p.Name, p.PropertyType)
            Next

            For Each item In temasList
                Dim row = dt.NewRow()
                For Each p In props
                    row(p.Name) = p.GetValue(item, Nothing)
                Next
                dt.Rows.Add(row)
            Next

            Return dt
        Catch ex As Exception When (ex.InnerException IsNot Nothing AndAlso TypeOf ex.InnerException Is SQLiteException)
            Throw New Exception(ex.Message, ex)
        Catch ex As Exception
            Throw New Exception("Capa Negocio: " & ex.Message, ex)
        End Try
    End Function

    Public Function ObtenerTemaDatos(idTema As Integer) As Temas
        Try
            If idTema = Nothing OrElse idTema = 0 Then Return Nothing

            Dim tema As Temas = _DAO.ObtenerDatos(idTema)
            If tema Is Nothing Then Return Nothing

            Return tema
        Catch ex As Exception When (ex.InnerException IsNot Nothing AndAlso TypeOf ex.InnerException Is SQLiteException)
            Throw New Exception(ex.Message, ex)
        Catch ex As Exception
            Throw New Exception("Capa Negocio: " & ex.Message, ex)
        End Try
    End Function

    Public Sub IngresarTemas(temas As Temas)
        Try
            'Validaciones de negocio
            If String.IsNullOrWhiteSpace(temas.Tema) Then
                Throw New Exception("El campo Tema es obligatorio.")
            End If

            temas.Estado = EstadoActivo

            Dim exito = _DAO.Insertar(temas)
            If Not exito Then
                Throw New Exception("No se pudo registrar Tema. Intente nuevamente.")
            End If
        Catch ex As Exception When (ex.InnerException IsNot Nothing AndAlso TypeOf ex.InnerException Is SQLiteException)
            Throw New Exception(ex.Message, ex)
        Catch ex As Exception
            Throw New Exception("Capa Negocio: " & ex.Message, ex)
        End Try
    End Sub

    Public Sub ActualizarTemas(temas As Temas)
        Try
            'Validaciones de negocio
            If String.IsNullOrWhiteSpace(temas.Tema) Then
                Throw New Exception("El campo Tema es obligatorio.")
            End If

            Dim exito = _DAO.Actualizar(temas)
            If Not exito Then
                Throw New Exception("No se pudo actualizar Tema. Intente nuevamente.")
            End If
        Catch ex As Exception When (ex.InnerException IsNot Nothing AndAlso TypeOf ex.InnerException Is SQLiteException)
            Throw New Exception(ex.Message, ex)
        Catch ex As Exception
            Throw New Exception("Capa Negocio: " & ex.Message, ex)
        End Try
    End Sub

    Public Sub EstadoTemas(temas As Temas)
        Try
            If temas.IdTema <= 0 Then
                Throw New Exception("Seleccione Tema para actualizar")
            End If

            temas.Estado = If(temas.Estado = EstadoActivo, EstadoInactivo, EstadoActivo)

            Dim exito = _DAO.Estado(temas)
            If Not exito Then
                Throw New Exception("No se pudo actualizar Estado. Intente nuevamente.")
            End If
        Catch ex As Exception When (ex.InnerException IsNot Nothing AndAlso TypeOf ex.InnerException Is SQLiteException)
            Throw New Exception(ex.Message, ex)
        Catch ex As Exception
            Throw New Exception("Capa Negocio: " & ex.Message, ex)
        End Try
    End Sub

End Class
