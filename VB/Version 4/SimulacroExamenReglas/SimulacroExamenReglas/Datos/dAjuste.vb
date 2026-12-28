Imports System.Data.OleDb
Public Class dAjuste

    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Public Function InsertarAjuste(ByVal dts As eAjuste, ByVal ListAjuste As List(Of eAjuste)) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            Dim query_ExistAlt As String = "SELECT COUNT(*) FROM TAB_AJUSTE " &
                                           "WHERE Tipo = @Tipo"
            Dim cmd_ExistAlt As New OleDbCommand(query_ExistAlt, gOleDbConnec)

            For Each Ajuste In ListAjuste
                ' Verificar si la Alternativa ya existe en la tabla
                With cmd_ExistAlt.Parameters
                    .Add(New OleDbParameter("@Tipo", Ajuste.Tipo))
                End With
                Dim count As Integer = Convert.ToInt32(cmd_ExistAlt.ExecuteScalar())
                cmd_ExistAlt.Parameters.Clear()

                If count = 0 Then
                    'Agregar Ajuste
                    query = "INSERT INTO TAB_AJUSTE (Tipo, Tiempo_Min, Correctas, Aleatorio_Preguntas, Aleatorio_Alternativas, Alternar_Preguntas) " &
                            "VALUES(@Tipo, @Tiempo_Min, @Correctas, @Aleatorio_Preguntas, @Aleatorio_Alternativas, @Alternar_Preguntas)"
                    cmd = New OleDbCommand(query, gOleDbConnec)

                    With cmd.Parameters
                        .Add(New OleDbParameter("@Tipo", Ajuste.Tipo))
                        .Add(New OleDbParameter("@Tiempo_Min", Ajuste.Tiempo_Min))
                        .Add(New OleDbParameter("@Correctas", Ajuste.Correctas))
                        .Add(New OleDbParameter("@Aleatorio_Preguntas", Ajuste.Aleatorio_Preguntas))
                        .Add(New OleDbParameter("@Aleatorio_Alternativas", Ajuste.Aleatorio_Alternativas))
                        .Add(New OleDbParameter("@Alternar_Preguntas", Ajuste.Alternar_Preguntas))
                    End With
                    If (cmd.ExecuteNonQuery) = False Then
                        dts.MsgError = "Hubo un error al guardar los ajustes de: " & Ajuste.TipoDesc & ", intente nuevamente."
                        Exit Try
                    End If
                Else
                    'Actualizar Ajuste
                    query = "UPDATE TAB_AJUSTE SET " &
                            "Tiempo_Min = @Tiempo_Min, " &
                            "Correctas = @Correctas, " &
                            "Aleatorio_Preguntas = @Aleatorio_Preguntas, " &
                            "Aleatorio_Alternativas = @Aleatorio_Alternativas, " &
                            "Alternar_Preguntas = @Alternar_Preguntas " &
                            "WHERE Tipo = @Tipo"
                    cmd = New OleDbCommand(query, gOleDbConnec)

                    With cmd.Parameters
                        .Add(New OleDbParameter("@Tiempo_Min", Ajuste.Tiempo_Min))
                        .Add(New OleDbParameter("@Correctas", Ajuste.Correctas))
                        .Add(New OleDbParameter("@Aleatorio_Preguntas", Ajuste.Aleatorio_Preguntas))
                        .Add(New OleDbParameter("@Aleatorio_Alternativas", Ajuste.Aleatorio_Alternativas))
                        .Add(New OleDbParameter("@Alternar_Preguntas", Ajuste.Alternar_Preguntas))
                        .Add(New OleDbParameter("@Tipo", Ajuste.Tipo))
                    End With
                    If (cmd.ExecuteNonQuery) = False Then
                        dts.MsgError = "Hubo un error al actualizar los ajustes de: " & Ajuste.TipoDesc & ", intente nuevamente."
                        Exit Try
                    End If
                End If
                cmd.Parameters.Clear()
            Next

            respuesta = True
        Catch ex As Exception
            dts.MsgError = "Error al guardar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function MostrarAjuste(ByVal dts As eAjuste) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT IdAjuste, Tipo, Tiempo_Min, Correctas, Aleatorio_Preguntas, Aleatorio_Alternativas, Alternar_Preguntas " &
                    "FROM TAB_AJUSTE "
            cmd = New OleDbCommand(query, gOleDbConnec)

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

    Public Function CargarAjusteTipo(ByVal dts As eAjuste) As eAjuste
        Dim query As String
        Try
            query = "SELECT TOP 1 Tiempo_Min, Correctas, Aleatorio_Preguntas, Aleatorio_Alternativas, Alternar_Preguntas " &
                    "FROM TAB_AJUSTE " &
                    "WHERE Tipo = @Tipo"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Tipo", dts.Tipo))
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

                dts.Tiempo_Min = dr("Tiempo_Min")
                dts.Correctas = dr("Correctas")
                dts.Aleatorio_Preguntas = dr("Aleatorio_Preguntas")
                dts.Aleatorio_Alternativas = dr("Aleatorio_Alternativas")
                dts.Alternar_Preguntas = dr("Alternar_Preguntas")
            End If
        Catch ex As Exception
            dts.MsgError = "Error al cargar los datos: " & ex.Message
            Return Nothing
        End Try
        Return dts
    End Function

End Class
