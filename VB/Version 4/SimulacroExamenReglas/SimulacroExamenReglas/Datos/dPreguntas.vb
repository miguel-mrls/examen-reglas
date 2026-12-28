Imports System.Data.OleDb
Public Class dPreguntas

    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Public Function CargaInicialPreguntas(ByVal dts As eCategoria) As DataTable
        Dim query As String = ""
        Dim query2 As String = ""
        Dim order As String = ""
        Dim dt As DataTable = Nothing
        Try
            If g_AleatorioPreguntas Then
                order = "ORDER BY Rnd(BAL.IdBalotario * Timer() * -1) "
            Else
                order = "ORDER BY CLA.Orden ASC, BAL.IdBalotario ASC "
            End If

            Select Case g_Modalidad
                Case gc_Balotario
                    query = "SELECT " &
                            "BAL.IdBalotario, BAL.IdTema, TEM.Tema, BAL.Materia, BAL.Pregunta, BAL.Respuesta, BAL.Fundamento, " &
                            "BAL.Imagen, BAL.Alt_Aleatorio " &
                            "FROM (TAB_CLASE AS CLA " &
                            "INNER JOIN TAB_BALOTARIO AS BAL ON CLA.IdBalotario = BAL.IdBalotario) " &
                            "LEFT JOIN TAB_TEMA AS TEM ON BAL.IdTema = TEM.IdTema " &
                            "WHERE CLA.IdCategoria = @IdCategoria " &
                            "AND CLA.Activo = @Activo " &
                            "AND BAL.Estado = @Estado "
                    query = query & order

                Case gc_Practica
                    If (g_CatGlobal_ + g_Especifica) > 0 Then
                        query = "SELECT TOP " & (g_CatGlobal_ + g_Especifica) & " " &
                                "BAL.IdBalotario, BAL.IdTema, TEM.Tema, BAL.Materia, BAL.Pregunta, BAL.Respuesta, BAL.Fundamento, " &
                                "BAL.Imagen, BAL.Alt_Aleatorio " &
                                "FROM (TAB_CLASE AS CLA " &
                                "INNER JOIN TAB_BALOTARIO AS BAL ON CLA.IdBalotario = BAL.IdBalotario) " &
                                "LEFT JOIN TAB_TEMA AS TEM ON BAL.IdTema = TEM.IdTema " &
                                "WHERE CLA.IdCategoria = @IdCategoria " &
                                "AND CLA.Activo = @Activo " &
                                "AND BAL.Estado = @Estado "
                        query = query & order
                    End If
                Case gc_Examen
                    If g_CatGlobal_ > 0 Then
                        query = "SELECT TOP " & g_CatGlobal_ & " " &
                                "BAL.IdBalotario, BAL.IdTema, TEM.Tema, BAL.Materia, BAL.Pregunta, BAL.Respuesta, BAL.Fundamento, " &
                                "BAL.Imagen, BAL.Alt_Aleatorio " &
                                "FROM (TAB_CLASE AS CLA " &
                                "INNER JOIN TAB_BALOTARIO AS BAL ON CLA.IdBalotario = BAL.IdBalotario) " &
                                "LEFT JOIN TAB_TEMA AS TEM ON BAL.IdTema = TEM.IdTema " &
                                "WHERE CLA.IdCategoria = ( SELECT CAT.IdCategoria FROM TAB_CATEGORIA AS CAT INNER JOIN TAB_CATEGORIA AS CAT2 " &
                                                          "ON CAT.Grupo = CAT2.Grupo WHERE CAT2.IdCategoria = @IdCategoria AND CAT.CatGlobal = TRUE ) " &
                                "AND CLA.Activo = @Activo " &
                                "AND BAL.Estado = @Estado "
                        query = query & order
                    End If

                    If g_Especifica > 0 Then
                        query2 = "SELECT TOP " & g_Especifica & " " &
                                  "BAL.IdBalotario, BAL.IdTema, TEM.Tema, BAL.Materia, BAL.Pregunta, BAL.Respuesta, BAL.Fundamento, " &
                                  "BAL.Imagen, BAL.Alt_Aleatorio " &
                                  "FROM (TAB_CLASE AS CLA " &
                                  "INNER JOIN TAB_BALOTARIO AS BAL ON CLA.IdBalotario = BAL.IdBalotario) " &
                                  "LEFT JOIN TAB_TEMA AS TEM ON BAL.IdTema = TEM.IdTema " &
                                  "WHERE CLA.IdCategoria = @IdCategoria " &
                                  "AND CLA.Activo = @Activo " &
                                  "AND BAL.Estado = @Estado "
                        query2 = query2 & order
                    End If
            End Select

            Dim dt1_ As New DataTable
            Dim dt2_ As New DataTable

            If query <> "" Then
                cmd = New OleDbCommand(query, gOleDbConnec)
                With cmd.Parameters
                    .Add(New OleDbParameter("@IdCategoria", g_IdCategoria))
                    .Add(New OleDbParameter("@Activo", gc_True))
                    .Add(New OleDbParameter("@Estado", gc_True))
                End With

                Dim da1 As New OleDbDataAdapter(cmd)
                Dim dt1 As New DataTable
                If da1.Fill(dt1) Then
                    If dt1 Is Nothing OrElse dt1.Rows.Count <= 0 Then
                    Else
                        dt = dt1.Copy
                        dt1_ = dt1.Copy
                    End If
                End If
            End If

            If query2 <> "" Then
                cmd = New OleDbCommand(query2, gOleDbConnec)
                With cmd.Parameters
                    .Add(New OleDbParameter("@IdCategoria", g_IdCategoria))
                    .Add(New OleDbParameter("@Activo", gc_True))
                    .Add(New OleDbParameter("@Estado", gc_True))
                End With

                Dim da2 As New OleDbDataAdapter(cmd)
                Dim dt2 As New DataTable
                If da2.Fill(dt2) Then
                    If dt2 Is Nothing OrElse dt2.Rows.Count <= 0 Then
                    Else
                        dt2_ = dt2.Copy
                        If dt Is Nothing OrElse dt.Rows.Count <= 0 Then
                            dt = dt2.Copy
                        Else
                            dt.Merge(dt2)
                        End If
                    End If
                End If
            End If

            If g_AlterPregEx > 0 And g_Modalidad = gc_Examen Then
                dt.Clear()
                If dt1_ Is Nothing OrElse dt1_.Rows.Count <= 0 Then
                    dt = dt2_.Copy
                Else
                    Dim v_cond1 As String = ""
                    Dim v_cond2 As String = ""
                    Dim v_count, v_count2 As Integer
                    Dim v_vuelta As Integer = 1
                    Dim v_vuelta2 As Integer = 1

                    Do While v_cond1 <> "X" And v_cond2 <> "X"

                        Try
                            While v_count < (g_AlterPregEx * v_vuelta) AndAlso v_cond1 <> "X"
                                Dim drfila As DataRow = dt.NewRow()
                                drfila.ItemArray = dt2_.Rows(v_count).ItemArray.Clone()
                                dt.Rows.Add(drfila)
                                v_count += 1
                            End While
                            v_vuelta += 1
                        Catch ex As Exception
                            v_cond1 = "X"
                        End Try

                        Try
                            While v_count2 < (g_AlterPregEx * v_vuelta2) AndAlso v_cond2 <> "X"
                                Dim drfila As DataRow = dt.NewRow()
                                drfila.ItemArray = dt1_.Rows(v_count2).ItemArray.Clone()
                                dt.Rows.Add(drfila)
                                v_count2 += 1
                            End While
                            v_vuelta2 += 1
                        Catch ex As Exception
                            v_cond2 = "X"
                        End Try
                    Loop
                End If
            End If

            'AGREGAR COLUMNAS
            If dt Is Nothing OrElse dt.Rows.Count <= 0 Then
                Return Nothing
            Else
                Dim dc As DataColumn
                dc = New DataColumn("RespuestaFinal", Type.GetType("System.String"))
                dt.Columns.Add(dc)
                dc = New DataColumn("RespuestaMarcada", Type.GetType("System.String"))
                dt.Columns.Add(dc)
            End If
        Catch ex As Exception
            dts.MsgError = "Error al mostrar los datos:  " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

    Public Function CargaInicialAlternativas(ByVal dts As eCategoria) As DataTable
        Dim query As String = ""
        Dim query2 As String = ""
        Dim query3 As String = ""
        Dim query4 As String = ""
        Dim order As String = ""
        Dim dt As DataTable = Nothing
        Try
            If g_AleatorioAlternativas Then
                order = "ORDER BY Rnd(ALT.IdAlternativa * Timer() * -1) "
            Else
                order = "ORDER BY ALT.IdBalotario ASC, ALT.Letra ASC "
            End If

            query = "SELECT ALT.IdAlternativa, ALT.IdBalotario, ALT.Letra, ALT.Alternativa, ALT.Imagen_Alt " &
                    "FROM (TAB_CLASE AS CLA " &
                    "INNER JOIN TAB_BALOTARIO AS BAL ON CLA.IdBalotario = BAL.IdBalotario) " &
                    "LEFT JOIN TAB_ALTERNATIVA AS ALT ON BAL.IdBalotario = ALT.IdBalotario " &
                    "WHERE CLA.IdCategoria = @IdCategoria " &
                    "AND CLA.Activo = @Activo " &
                    "AND BAL.Estado = @Estado " &
                    "AND BAL.Alt_Aleatorio = FALSE " &
                    "ORDER BY ALT.IdBalotario ASC, ALT.Letra ASC "

            query2 = "SELECT ALT.IdAlternativa, ALT.IdBalotario, ALT.Letra, ALT.Alternativa, ALT.Imagen_Alt " &
                     "FROM (TAB_CLASE AS CLA " &
                     "INNER JOIN TAB_BALOTARIO AS BAL ON CLA.IdBalotario = BAL.IdBalotario) " &
                     "LEFT JOIN TAB_ALTERNATIVA AS ALT ON BAL.IdBalotario = ALT.IdBalotario " &
                     "WHERE CLA.IdCategoria = @IdCategoria " &
                     "AND CLA.Activo = @Activo " &
                     "AND BAL.Estado = @Estado " &
                     "AND BAL.Alt_Aleatorio = TRUE "
            query2 = query2 & order

            If g_Modalidad = gc_Examen Then
                query3 = "SELECT ALT.IdAlternativa, ALT.IdBalotario, ALT.Letra, ALT.Alternativa, ALT.Imagen_Alt " &
                         "FROM (TAB_CLASE AS CLA " &
                         "INNER JOIN TAB_BALOTARIO AS BAL ON CLA.IdBalotario = BAL.IdBalotario) " &
                         "LEFT JOIN TAB_ALTERNATIVA AS ALT ON BAL.IdBalotario = ALT.IdBalotario " &
                         "WHERE CLA.IdCategoria = ( SELECT CAT.IdCategoria FROM TAB_CATEGORIA AS CAT INNER JOIN TAB_CATEGORIA AS CAT2 " &
                                                   "ON CAT.Grupo = CAT2.Grupo WHERE CAT2.IdCategoria = @IdCategoria AND CAT.CatGlobal = TRUE ) " &
                         "AND CLA.Activo = @Activo " &
                         "AND BAL.Estado = @Estado " &
                         "AND BAL.Alt_Aleatorio = FALSE " &
                         "ORDER BY ALT.IdBalotario ASC, ALT.Letra ASC "

                query4 = "SELECT ALT.IdAlternativa, ALT.IdBalotario, ALT.Letra, ALT.Alternativa, ALT.Imagen_Alt " &
                         "FROM (TAB_CLASE AS CLA " &
                         "INNER JOIN TAB_BALOTARIO AS BAL ON CLA.IdBalotario = BAL.IdBalotario) " &
                         "LEFT JOIN TAB_ALTERNATIVA AS ALT ON BAL.IdBalotario = ALT.IdBalotario " &
                         "WHERE CLA.IdCategoria = ( SELECT CAT.IdCategoria FROM TAB_CATEGORIA AS CAT INNER JOIN TAB_CATEGORIA AS CAT2 " &
                                                   "ON CAT.Grupo = CAT2.Grupo WHERE CAT2.IdCategoria = @IdCategoria AND CAT.CatGlobal = TRUE ) " &
                         "AND CLA.Activo = @Activo " &
                         "AND BAL.Estado = @Estado " &
                         "AND BAL.Alt_Aleatorio = TRUE "
                query4 = query4 & order
            End If

            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@IdCategoria", g_IdCategoria))
                .Add(New OleDbParameter("@Activo", gc_True))
                .Add(New OleDbParameter("@Estado", gc_True))
            End With

            Dim da1 As New OleDbDataAdapter(cmd)
            Dim dt1 As New DataTable
            If da1.Fill(dt1) Then
                If dt1 Is Nothing OrElse dt1.Rows.Count <= 0 Then
                Else
                    dt = dt1.Copy
                End If
            End If

            cmd = New OleDbCommand(query2, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@IdCategoria", g_IdCategoria))
                .Add(New OleDbParameter("@Activo", gc_True))
                .Add(New OleDbParameter("@Estado", gc_True))
            End With

            Dim da2 As New OleDbDataAdapter(cmd)
            Dim dt2 As New DataTable
            If da2.Fill(dt2) Then
                If dt2 Is Nothing OrElse dt2.Rows.Count <= 0 Then
                Else
                    If dt Is Nothing OrElse dt.Rows.Count <= 0 Then
                        dt = dt2.Copy
                    Else
                        dt.Merge(dt2)
                    End If
                End If
            End If

            If query3 <> "" Then
                cmd = New OleDbCommand(query3, gOleDbConnec)
                With cmd.Parameters
                    .Add(New OleDbParameter("@IdCategoria", g_IdCategoria))
                    .Add(New OleDbParameter("@Activo", gc_True))
                    .Add(New OleDbParameter("@Estado", gc_True))
                End With

                Dim da3 As New OleDbDataAdapter(cmd)
                Dim dt3 As New DataTable
                If da3.Fill(dt3) Then
                    If dt3 Is Nothing OrElse dt3.Rows.Count <= 0 Then
                    Else
                        If dt Is Nothing OrElse dt.Rows.Count <= 0 Then
                            dt = dt3.Copy
                        Else
                            dt.Merge(dt3)
                        End If
                    End If
                End If
            End If

            If query4 <> "" Then
                cmd = New OleDbCommand(query4, gOleDbConnec)
                With cmd.Parameters
                    .Add(New OleDbParameter("@IdCategoria", g_IdCategoria))
                    .Add(New OleDbParameter("@Activo", gc_True))
                    .Add(New OleDbParameter("@Estado", gc_True))
                End With

                Dim da4 As New OleDbDataAdapter(cmd)
                Dim dt4 As New DataTable
                If da4.Fill(dt4) Then
                    If dt4 Is Nothing OrElse dt4.Rows.Count <= 0 Then
                    Else
                        If dt Is Nothing OrElse dt.Rows.Count <= 0 Then
                            dt = dt4.Copy
                        Else
                            dt.Merge(dt4)
                        End If
                    End If
                End If
            End If
            If dt Is Nothing OrElse dt.Rows.Count <= 0 Then
                Return Nothing
            End If
        Catch ex As Exception
            dts.MsgError = "Error al mostrar los datos:  " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

End Class
