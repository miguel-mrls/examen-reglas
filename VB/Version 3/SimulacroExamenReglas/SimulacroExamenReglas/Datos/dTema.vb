Imports System.Data.OleDb
Public Class dTema

    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Public Function InsertarTema(ByVal dts As eTema) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "INSERT INTO TAB_TEMA (Tema, Estado) " &
                    "VALUES(@Tema, @Estado)"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Tema", dts.Tema))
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

    Public Function ActualizarTema(ByVal dts As eTema) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_TEMA SET " &
                    "Tema = @Tema " &
                    "WHERE IdTema = @IdTema"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Tema", dts.Tema))
                .Add(New OleDbParameter("@IdTema", dts.IdTema))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al actualizar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function EliminarTema(ByVal dts As eTema) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_TEMA SET " &
                    "Estado = @Estado " &
                    "WHERE IdTema = @IdTema"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Estado", gc_False))
                .Add(New OleDbParameter("@IdTema", dts.IdTema))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al eliminar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function MostrarTema(ByVal dts As eTema) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT IdTema, Tema " &
                    "FROM TAB_TEMA " &
                    "WHERE Estado = @Estado"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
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
                dt = dt_
            End If
        Catch ex As Exception
            dts.MsgError = "Error al mostrar los datos: " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

End Class
