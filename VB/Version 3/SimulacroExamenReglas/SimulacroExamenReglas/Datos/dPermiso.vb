Imports System.Data.OleDb
Public Class dPermiso

    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Public Function ActualizarPermiso(ByVal dts As ePermiso, ByVal ListPermiso As List(Of ePermiso)) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try

            Dim query_ExistAlt As String = "SELECT COUNT(*) FROM TAB_PERMISO " &
                                           "WHERE IdRol = @IdRol AND IdOpcion = @IdOpcion"
            Dim cmd_ExistAlt As New OleDbCommand(query_ExistAlt, gOleDbConnec)

            For Each Permi In ListPermiso
                ' Verificar si el Permiso ya existe en la tabla
                With cmd_ExistAlt.Parameters
                    .Add(New OleDbParameter("@IdRol", Permi.IdRol))
                    .Add(New OleDbParameter("@IdOpcion", Permi.IdOpcion))
                End With
                Dim count As Integer = Convert.ToInt32(cmd_ExistAlt.ExecuteScalar())
                cmd_ExistAlt.Parameters.Clear()

                If count = 0 Then
                    'Agregar Permiso
                    query = "INSERT INTO TAB_PERMISO (IdRol, IdOpcion, Permiso) " &
                            "VALUES(@IdRol, @IdOpcion, @Permiso)"
                    cmd = New OleDbCommand(query, gOleDbConnec)

                    With cmd.Parameters
                        .Add(New OleDbParameter("@IdRol", Permi.IdRol))
                        .Add(New OleDbParameter("@IdOpcion", Permi.IdOpcion))
                        .Add(New OleDbParameter("@Permiso", Permi.Permiso))
                    End With
                    If (cmd.ExecuteNonQuery) = False Then
                        dts.MsgError = "Se actualizó el Rol, pero hubo un error al guardar el Permiso: " & Permi.IdOpcion & ", intente nuevamente."
                        Exit Try
                    End If
                Else
                    'Actualizar Permiso
                    query = "UPDATE TAB_PERMISO SET " &
                            "Permiso = @Permiso " &
                            "WHERE IdRol = @IdRol " &
                            "AND IdOpcion = @IdOpcion"
                    cmd = New OleDbCommand(query, gOleDbConnec)

                    With cmd.Parameters
                        .Add(New OleDbParameter("@Permiso", Permi.Permiso))
                        .Add(New OleDbParameter("@IdRol", Permi.IdRol))
                        .Add(New OleDbParameter("@IdOpcion", Permi.IdOpcion))
                    End With
                    If (cmd.ExecuteNonQuery) = False Then
                        dts.MsgError = "Se actualizó el Rol, pero hubo un error al actualizar el Permiso: " & Permi.IdOpcion & ", intente nuevamente."
                        Exit Try
                    End If
                End If
                cmd.Parameters.Clear()
            Next

            respuesta = True
        Catch ex As Exception
            dts.MsgError = "Error al actualizar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function MostrarPermisoRol(ByVal dts As ePermiso) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT IdPermiso, IdOpcion, Permiso " &
                    "FROM TAB_PERMISO " &
                    "WHERE IdRol = @IdRol"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@IdRol", dts.IdRol))
            End With

            Dim da As New OleDbDataAdapter(cmd)
            Dim dt_ As New DataTable
            If da.Fill(dt_) Then
                If dt_ Is Nothing Then
                    Return Nothing
                End If
                If dt_.Rows.Count <= 0 Then
                    Return Nothing
                End If
                dt = dt_
            End If
        Catch ex As Exception
            dts.MsgError = "Error al mostrar los datos: " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

    Public Function CheckPermiso(ByVal dts As ePermiso) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "SELECT TOP 1 IdPermiso, Permiso " &
                    "FROM TAB_PERMISO " &
                    "WHERE IdRol = @IdRol " &
                    "AND IdOpcion = @IdOpcion " &
                    "AND Permiso = @Permiso"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@IdRol", dts.IdRol))
                .Add(New OleDbParameter("@IdOpcion", dts.IdOpcion))
                .Add(New OleDbParameter("@Permiso", gc_True))
            End With

            Dim dt As New DataTable
            Dim da As New OleDbDataAdapter(cmd)
            If da.Fill(dt) Then
                If dt Is Nothing Then
                    Return Nothing
                End If
                If dt.Rows.Count <= 0 Then
                    Return Nothing
                End If

                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al validar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function
End Class
