Imports System.Data.OleDb
Public Class dRol

    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Private _Crypt As New dCryptography

    Public Function InsertarRol(ByVal dts As eRol, ByVal ListPermiso As List(Of ePermiso)) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "INSERT INTO TAB_ROL (Rol, Nivel, Estado) " &
                    "VALUES(@Rol, @Nivel, @Estado)"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Rol", _Crypt.CryptAES_Encrypt(dts.Rol)))
                .Add(New OleDbParameter("@Nivel", dts.Nivel))
                .Add(New OleDbParameter("@Estado", gc_True))
            End With
            If (cmd.ExecuteNonQuery) Then

                ' Recupera el último código generado por Access
                query = "SELECT @@IDENTITY"
                cmd.CommandText = query
                Dim oIdRol As Object = cmd.ExecuteScalar()

                If oIdRol IsNot Nothing AndAlso Not IsDBNull(oIdRol) Then
                    dts.IdRol = Convert.ToInt32(oIdRol.ToString)
                Else
                    dts.MsgError = "Se guardó el Rol, pero no se pudo recuperar el codigo generado."
                    Exit Try
                End If

                'Agregar Permisos
                query = "INSERT INTO TAB_PERMISO (IdRol, IdOpcion, Permiso) " &
                        "VALUES(@IdRol, @IdOpcion, @Permiso)"
                cmd = New OleDbCommand(query, gOleDbConnec)

                For Each Permi In ListPermiso
                    With cmd.Parameters
                        .Add(New OleDbParameter("@IdRol", dts.IdRol))
                        .Add(New OleDbParameter("@IdOpcion", Permi.IdOpcion))
                        .Add(New OleDbParameter("@Permiso", Permi.Permiso))
                    End With
                    If (cmd.ExecuteNonQuery) = False Then
                        dts.MsgError = "Se guardó el Rol, pero hubo un error al guardar el Permiso: " & Permi.IdOpcion & ", intente nuevamente."
                        Exit Try
                    End If
                    cmd.Parameters.Clear()
                Next

                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al guardar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function ActualizarRol(ByVal dts As eRol, ByVal ListPermiso As List(Of ePermiso)) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_ROL SET " &
                    "Rol = @Rol, " &
                    "Nivel = @Nivel " &
                    "WHERE IdRol = @IdRol"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Rol", _Crypt.CryptAES_Encrypt(dts.Rol)))
                .Add(New OleDbParameter("@Nivel", dts.Nivel))
                .Add(New OleDbParameter("@IdRol", dts.IdRol))
            End With
            If (cmd.ExecuteNonQuery) Then

                Dim query_ExistAlt As String = "SELECT COUNT(*) FROM TAB_PERMISO " &
                                               "WHERE IdRol = @IdRol AND IdOpcion = @IdOpcion"
                Dim cmd_ExistAlt As New OleDbCommand(query_ExistAlt, gOleDbConnec)

                For Each Permi In ListPermiso
                    ' Verificar si el Permiso ya existe en la tabla
                    With cmd_ExistAlt.Parameters
                        .Add(New OleDbParameter("@IdRol", dts.IdRol))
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
                            .Add(New OleDbParameter("@IdRol", dts.IdRol))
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
                            .Add(New OleDbParameter("@IdRol", dts.IdRol))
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
            End If
        Catch ex As Exception
            dts.MsgError = "Error al actualizar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function EliminarRol(ByVal dts As eRol) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_ROL SET " &
                    "Estado = @Estado " &
                    "WHERE IdTema = @IdTema"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Estado", gc_False))
                .Add(New OleDbParameter("@IdRol", dts.IdRol))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al eliminar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function MostrarRol(ByVal dts As eRol) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT IdRol, Rol, Nivel " &
                    "FROM TAB_ROL " &
                    "WHERE Nivel >= @Nivel " &
                    "AND Estado = @Estado"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Nivel", dts.Nivel))
                .Add(New OleDbParameter("@Estado", gc_True))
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

                For Each row As DataRow In dt_.Rows
                    row("Rol") = _Crypt.CryptAES_Decrypt(row("Rol").ToString())
                Next

                dt = dt_
            End If
        Catch ex As Exception
            dts.MsgError = "Error al mostrar los datos: " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

    Public Function MostrarRolxNivel(ByVal dts As eRol) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT IdRol, Rol " &
                    "FROM TAB_ROL " &
                    "WHERE Nivel >= @Nivel " &
                    "AND Estado = @Estado"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Nivel", dts.Nivel))
                .Add(New OleDbParameter("@Estado", gc_True))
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

                For Each row As DataRow In dt_.Rows
                    row("Rol") = _Crypt.CryptAES_Decrypt(row("Rol").ToString())
                Next

                dt = dt_
            End If
        Catch ex As Exception
            dts.MsgError = "Error al mostrar los datos:  " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

End Class
