Imports System.Data.OleDb
Public Class dUsuario

    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Private Crypt As New dCryptography
    Private _Crypt As New dCryptography

    Public Function InsertarUsuario(ByVal dts As eUsuario) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "INSERT INTO TAB_USUARIO (Usuario, Contraseña, IdRol, Estado) " &
                    "VALUES(@Usuario, @Contraseña, @IdRol, @Estado)"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Usuario", _Crypt.CryptAES_Encrypt(dts.Usuario)))
                .Add(New OleDbParameter("@Contraseña", Crypt.CryptSHA256Hash(dts.Contraseña)))
                .Add(New OleDbParameter("@IdRol", dts.IdRol))
                .Add(New OleDbParameter("@Estado", gc_True))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al guardar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function ActualizarUsuario(ByVal dts As eUsuario) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_USUARIO SET " &
                    "Contraseña = IIF(@Contraseña <> '', @Contraseña, Contraseña), " &
                    "IdRol = @IdRol " &
                    "WHERE IdUsuario = @IdUsuario"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Contraseña", If(dts.Contraseña IsNot Nothing, Crypt.CryptSHA256Hash(dts.Contraseña), "")))
                .Add(New OleDbParameter("@IdRol", dts.IdRol))
                .Add(New OleDbParameter("@IdUsuario", dts.IdUsuario))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al actualizar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function EliminarUsuario(ByVal dts As eUsuario) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_USUARIO SET " &
                    "Estado = @Estado " &
                    "WHERE IdUsuario = @IdUsuario"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Estado", gc_False))
                .Add(New OleDbParameter("@IdUsuario", dts.IdUsuario))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al eliminar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function MostrarUsuario(ByVal dts As eUsuario) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT USU.IdUsuario, USU.Usuario, USU.IdRol, ROL.Rol " &
                    "FROM TAB_USUARIO AS USU " &
                    "LEFT JOIN TAB_ROL AS ROL " &
                    "ON USU.IdRol = ROL.IdRol " &
                    "WHERE USU.Estado = @Estado " &
                    "AND ROL.Nivel >= @Nivel"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Estado", gc_True))
                .Add(New OleDbParameter("@Nivel", dts.Nivel))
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
                    row("Usuario") = _Crypt.CryptAES_Decrypt(row("Usuario").ToString())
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

    Public Function ValidarUsuario(ByVal dts As eUsuario) As eUsuario
        Dim query As String
        Try
            query = "SELECT TOP 1 USU.IdUsuario, USU.Usuario, USU.IdRol, ROL.Nivel " &
                    "FROM TAB_USUARIO AS USU " &
                    "LEFT JOIN TAB_ROL AS ROL " &
                    "ON USU.IdRol = ROL.IdRol " &
                    "WHERE StrComp(USU.Usuario, @Usuario, 0) = 0 " &
                    "AND USU.Contraseña = @Contraseña " &
                    "AND USU.Estado = @Estado"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Usuario", _Crypt.CryptAES_Encrypt(dts.Usuario)))
                .Add(New OleDbParameter("@Contraseña", Crypt.CryptSHA256Hash(dts.Contraseña)))
                .Add(New OleDbParameter("@Estado", gc_True))
            End With
            Dim dt As New DataTable
            Dim da As New OleDbDataAdapter(cmd)
            Dim dr As DataRow
            If da.Fill(dt) Then
                If dt Is Nothing Then
                    Return Nothing
                End If
                If dt.Rows.Count <= 0 Then
                    Return Nothing
                End If
                dr = dt.Rows(0)

                dts.IdUsuario = dr("IdUsuario")
                dts.Usuario = _Crypt.CryptAES_Decrypt(dr("Usuario").ToString)
                dts.IdRol = dr("IdRol").ToString
                dts.Nivel = dr("Nivel").ToString
            End If
        Catch ex As Exception
            dts.MsgError = "Error al validar los datos: " & ex.Message
        End Try
        Return dts
    End Function

End Class
