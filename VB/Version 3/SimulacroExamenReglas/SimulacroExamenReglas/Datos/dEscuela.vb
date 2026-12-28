Imports System.Data.OleDb
Public Class dEscuela
    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Private _Crypt As New dCryptography

    Public Function InsertarEscuela(ByVal dts As eEscuela) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "INSERT INTO TAB_ESCUELA (Escuela, Direccion, Logo) " &
                    "VALUES(@Escuela, @Direccion, @Logo)"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Escuela", _Crypt.CryptAES_Encrypt(dts.Escuela)))
                .Add(New OleDbParameter("@Direccion", _Crypt.CryptAES_Encrypt(dts.Direccion)))
                .Add(New OleDbParameter("@Logo", dts.Logo))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al guardar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function ActualizarEscuela(ByVal dts As eEscuela) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_ESCUELA SET " &
                    "Escuela = @Escuela, Direccion = @Direccion, Logo = @Logo " &
                    "WHERE IdEscuela = @IdEscuela"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Escuela", _Crypt.CryptAES_Encrypt(dts.Escuela)))
                .Add(New OleDbParameter("@Direccion", _Crypt.CryptAES_Encrypt(dts.Direccion)))
                .Add(New OleDbParameter("@Logo", dts.Logo))
                .Add(New OleDbParameter("@IdEscuela", dts.IdEscuela))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al actualizar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function MostrarEscuela() As eEscuela
        Dim query As String
        Dim dts As New eEscuela
        Try
            query = "SELECT TOP 1 IdEscuela, Escuela, Direccion, Logo " &
                    "FROM TAB_ESCUELA"
            cmd = New OleDbCommand(query, gOleDbConnec)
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

                dts.IdEscuela = dr("IdEscuela")
                Try
                    dts.Escuela = _Crypt.CryptAES_Decrypt(dr("Escuela").ToString)
                    dts.Direccion = _Crypt.CryptAES_Decrypt(dr("Direccion").ToString)
                    If dts.Escuela = String.Empty Then
                        dts.MsgError = "Error al tratar de desencriptar los datos de la escuela, revisar tabla"
                    End If
                Catch ex As Exception
                    dts.MsgError = "Error al tratar de desencriptar los datos de la escuela, revisar tabla"
                End Try

                If Not IsDBNull(dr("Logo")) Then
                    dts.Logo = dr("Logo")
                End If
            End If
        Catch ex As Exception
            dts.MsgError = "Error al mostrar los datos: " & ex.Message
        End Try
        Return dts
    End Function

End Class
