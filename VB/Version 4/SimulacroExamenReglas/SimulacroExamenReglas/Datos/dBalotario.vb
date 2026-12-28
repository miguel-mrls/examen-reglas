Imports System.Data.OleDb
Public Class dBalotario

    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Public Function InsertarBalotario(ByVal dts As eBalotario, ByVal ListAlter As List(Of eAlternativa), ByVal ListClase As List(Of eClase)) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "INSERT INTO TAB_BALOTARIO (IdTema, Materia, Pregunta, Respuesta, Fundamento, Imagen, Alt_Aleatorio, Estado) " &
                    "VALUES(@IdTema, @Materia, @Pregunta, @Respuesta, @Fundamento, @Imagen, @Alt_Aleatorio, @Estado)"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@IdTema", dts.IdTema))
                .Add(New OleDbParameter("@Materia", dts.Materia))
                .Add(New OleDbParameter("@Pregunta", dts.Pregunta))
                .Add(New OleDbParameter("@Respuesta", dts.Respuesta))
                .Add(New OleDbParameter("@Fundamento", dts.Fundamento))
                .Add(New OleDbParameter("@Imagen", dts.Imagen))
                .Add(New OleDbParameter("@Alt_Aleatorio", dts.Alt_Aleatorio))
                .Add(New OleDbParameter("@Estado", gc_True))
            End With
            If (cmd.ExecuteNonQuery) Then

                ' Recupera el último código generado por Access
                query = "SELECT @@IDENTITY"
                cmd.CommandText = query
                Dim oIdBalotario As Object = cmd.ExecuteScalar()

                If oIdBalotario IsNot Nothing AndAlso Not IsDBNull(oIdBalotario) Then
                    dts.IdBalotario = Convert.ToInt32(oIdBalotario.ToString)
                Else
                    dts.MsgError = "Se guardó la pregunta, pero no se pudo recuperar el codigo generado."
                    Exit Try
                End If

                'Agregar Alternativas
                query = "INSERT INTO TAB_ALTERNATIVA (IdBalotario, Letra, Alternativa, Imagen_Alt) " &
                        "VALUES(@IdBalotario, @Letra, @Alternativa, @Imagen_Alt)"
                cmd = New OleDbCommand(query, gOleDbConnec)

                For Each Alter In ListAlter
                    With cmd.Parameters
                        .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                        .Add(New OleDbParameter("@Letra", Alter.Letra))
                        .Add(New OleDbParameter("@Alternativa", Alter.Alternativa))
                        .Add(New OleDbParameter("@Imagen_Alt", Alter.Imagen_Alt))
                    End With
                    If (cmd.ExecuteNonQuery) = False Then
                        dts.MsgError = "Se guardó la pregunta, pero hubo un error al guardar la alternativa: " & Alter.Letra & ", intente nuevamente."
                        Exit Try
                    End If
                    cmd.Parameters.Clear()
                Next

                'Agregar Clase
                Dim query_ExistAlt As String = "SELECT COUNT(*) FROM TAB_CLASE " &
                                               "WHERE IdCategoria = @IdCategoria AND Activo = @Activo"
                Dim cmd_ExistAlt As New OleDbCommand(query_ExistAlt, gOleDbConnec)

                For Each Clase In ListClase
                    ' Verificar si la Alternativa ya existe en la tabla
                    With cmd_ExistAlt.Parameters
                        .Add(New OleDbParameter("@IdCategoria", Clase.IdCategoria))
                        .Add(New OleDbParameter("@Activo", gc_True))
                    End With
                    Dim count As Integer = Convert.ToInt32(cmd_ExistAlt.ExecuteScalar())
                    cmd_ExistAlt.Parameters.Clear()

                    If Clase.Activo = True Then
                        count += 1
                    Else
                        count = 0
                    End If

                    'Agregar Clase
                    query = "INSERT INTO TAB_CLASE (IdCategoria, IdBalotario, Orden, Activo) " &
                            "VALUES(@IdCategoria, @IdBalotario, @Orden, @Activo)"
                    cmd = New OleDbCommand(query, gOleDbConnec)

                    With cmd.Parameters
                        .Add(New OleDbParameter("@IdCategoria", Clase.IdCategoria))
                        .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                        .Add(New OleDbParameter("@Orden", count))
                        .Add(New OleDbParameter("@Activo", Clase.Activo))
                    End With
                    If (cmd.ExecuteNonQuery) = False Then
                        dts.MsgError = "Se actualizó la pregunta, pero hubo un error al guardar la Categoria: " & Clase.IdCategoria & ", intente nuevamente."
                        Exit Try
                    End If
                Next

                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al guardar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function ActualizarBalotario(ByVal dts As eBalotario, ByVal ListAlter As List(Of eAlternativa), ByVal ListClase As List(Of eClase)) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_BALOTARIO SET " &
                    "IdTema = @IdTema, " &
                    "Materia = @Materia, " &
                    "Pregunta = @Pregunta, " &
                    "Respuesta = @Respuesta, " &
                    "Fundamento = @Fundamento, " &
                    "Imagen = @Imagen, " &
                    "Alt_Aleatorio = @Alt_Aleatorio " &
                    "WHERE IdBalotario = @IdBalotario"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@IdTema", dts.IdTema))
                .Add(New OleDbParameter("@Materia", dts.Materia))
                .Add(New OleDbParameter("@Pregunta", dts.Pregunta))
                .Add(New OleDbParameter("@Respuesta", dts.Respuesta))
                .Add(New OleDbParameter("@Fundamento", dts.Fundamento))
                .Add(New OleDbParameter("@Imagen", dts.Imagen))
                .Add(New OleDbParameter("@Alt_Aleatorio", dts.Alt_Aleatorio))
                .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
            End With
            If (cmd.ExecuteNonQuery) Then

                Dim query_ExistAlt As String = "SELECT COUNT(*) FROM TAB_ALTERNATIVA " &
                                               "WHERE IdBalotario = @IdBalotario AND Letra = @Letra"
                Dim cmd_ExistAlt As New OleDbCommand(query_ExistAlt, gOleDbConnec)

                For Each Alter In ListAlter
                    ' Verificar si la Alternativa ya existe en la tabla
                    With cmd_ExistAlt.Parameters
                        .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                        .Add(New OleDbParameter("@Letra", Alter.Letra))
                    End With
                    Dim count As Integer = Convert.ToInt32(cmd_ExistAlt.ExecuteScalar())
                    cmd_ExistAlt.Parameters.Clear()

                    If count = 0 Then
                        'Agregar Alternativas
                        query = "INSERT INTO TAB_ALTERNATIVA (IdBalotario, Letra, Alternativa, Imagen_Alt) " &
                                "VALUES(@IdBalotario, @Letra, @Alternativa, @Imagen_Alt)"
                        cmd = New OleDbCommand(query, gOleDbConnec)

                        With cmd.Parameters
                            .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                            .Add(New OleDbParameter("@Letra", Alter.Letra))
                            .Add(New OleDbParameter("@Alternativa", Alter.Alternativa))
                            .Add(New OleDbParameter("@Imagen_Alt", Alter.Imagen_Alt))
                        End With
                        If (cmd.ExecuteNonQuery) = False Then
                            dts.MsgError = "Se actualizó la pregunta, pero hubo un error al guardar la alternativa: " & Alter.Letra & ", intente nuevamente."
                            Exit Try
                        End If
                    Else
                        'Actualizar Alternativas
                        query = "UPDATE TAB_ALTERNATIVA SET " &
                                "Alternativa = @Alternativa, " &
                                "Imagen_Alt = @Imagen_Alt " &
                                "WHERE IdBalotario = @IdBalotario " &
                                "AND Letra = @Letra"
                        cmd = New OleDbCommand(query, gOleDbConnec)

                        With cmd.Parameters
                            .Add(New OleDbParameter("@Alternativa", Alter.Alternativa))
                            .Add(New OleDbParameter("@Imagen_Alt", Alter.Imagen_Alt))
                            .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                            .Add(New OleDbParameter("@Letra", Alter.Letra))
                        End With
                        If (cmd.ExecuteNonQuery) = False Then
                            dts.MsgError = "Se actualizó la pregunta, pero hubo un error al actualizar la alternativa: " & Alter.Letra & ", intente nuevamente."
                            Exit Try
                        End If
                    End If
                    cmd.Parameters.Clear()
                Next

                'Agregar Clase
                query_ExistAlt = "SELECT COUNT(*) FROM TAB_CLASE " &
                                 "WHERE IdCategoria = @IdCategoria AND IdBalotario = @IdBalotario"
                cmd_ExistAlt = New OleDbCommand(query_ExistAlt, gOleDbConnec)

                Dim query_ExistAlt_C As String = "SELECT COUNT(*) FROM TAB_CLASE " &
                                                 "WHERE IdCategoria = @IdCategoria AND Activo = @Activo"
                Dim cmd_ExistAlt_C As New OleDbCommand(query_ExistAlt_C, gOleDbConnec)

                For Each Clase In ListClase
                    ' Verificar si la Clase ya existe en la tabla
                    With cmd_ExistAlt.Parameters
                        .Add(New OleDbParameter("@IdCategoria", Clase.IdCategoria))
                        .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                    End With
                    Dim count As Integer = Convert.ToInt32(cmd_ExistAlt.ExecuteScalar())
                    cmd_ExistAlt.Parameters.Clear()

                    ' Verificar si la Clase ya existe en la tabla
                    With cmd_ExistAlt_C.Parameters
                        .Add(New OleDbParameter("@IdCategoria", Clase.IdCategoria))
                        .Add(New OleDbParameter("@Activo", gc_True))
                    End With
                    Dim count_C As Integer = Convert.ToInt32(cmd_ExistAlt_C.ExecuteScalar())
                    cmd_ExistAlt_C.Parameters.Clear()

                    If Clase.Activo = True Then
                        count_C += 1
                    Else
                        count_C = 0
                    End If

                    If count = 0 Then
                        'Agregar Clase
                        query = "INSERT INTO TAB_CLASE (IdCategoria, IdBalotario, Orden, Activo) " &
                            "VALUES(@IdCategoria, @IdBalotario, @Orden, @Activo)"
                        cmd = New OleDbCommand(query, gOleDbConnec)

                        With cmd.Parameters
                            .Add(New OleDbParameter("@IdCategoria", Clase.IdCategoria))
                            .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                            .Add(New OleDbParameter("@Orden", count_C))
                            .Add(New OleDbParameter("@Activo", Clase.Activo))
                        End With
                        If (cmd.ExecuteNonQuery) = False Then
                            dts.MsgError = "Se actualizó la pregunta, pero hubo un error al guardar la Categoria: " & Clase.IdCategoria & ", intente nuevamente."
                            Exit Try
                        End If
                    Else
                        'Actualizar Clase
                        query = "UPDATE TAB_CLASE SET " &
                                "Orden = IIF(Activo <> @Activo, @Orden, Orden), " &
                                "Activo = @Activo " &
                                "WHERE IdCategoria = @IdCategoria " &
                                "AND IdBalotario = @IdBalotario"
                        cmd = New OleDbCommand(query, gOleDbConnec)

                        With cmd.Parameters
                            .Add(New OleDbParameter("@Activo", Clase.Activo))
                            .Add(New OleDbParameter("@Orden", count_C))
                            .Add(New OleDbParameter("@IdCategoria", Clase.IdCategoria))
                            .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                        End With
                        If (cmd.ExecuteNonQuery) = False Then
                            dts.MsgError = "Se actualizó la pregunta, pero hubo un error al actualizar la Categoria: " & Clase.IdCategoria & ", intente nuevamente."
                            Exit Try
                        End If
                    End If

                Next

                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al guardar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function EliminarBalotario(ByVal dts As eBalotario) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_BALOTARIO SET " &
                    "Estado = @Estado " &
                    "WHERE IdBalotario = @IdBalotario"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Estado", gc_False))
                .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
            End With
            If (cmd.ExecuteNonQuery) Then

                query = "UPDATE TAB_CLASE SET " &
                        "Orden = @Orden, " &
                        "Activo = @Activo " &
                        "WHERE IdBalotario = @IdBalotario"
                cmd = New OleDbCommand(query, gOleDbConnec)
                With cmd.Parameters
                    .Add(New OleDbParameter("@Orden", 0))
                    .Add(New OleDbParameter("@Activo", gc_False))
                    .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                End With
                If (cmd.ExecuteNonQuery) = False Then
                    dts.MsgError = "Se Elimino la pregunta, pero hubo un error al quitar las categorias"
                    Exit Try
                End If
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al eliminar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function MostrarBalotario(ByVal dts As eBalotario) As DataTable
        Dim query As String = ""
        'Dim dt As DataTable = Nothing
        Dim dt As New DataTable
        Try
            Select Case dts.Filtro
                Case 0 'Todos
                    query = '"TRANSFORM First(ALT.Alternativa) AS Alternativa " &
                            "SELECT BAL.IdBalotario, TEM.Tema, BAL.Materia, CLA.IdCategoria, BAL.Pregunta, ALT.Letra, ALT.Alternativa, BAL.Respuesta " &
                            "FROM (((TAB_BALOTARIO AS BAL " &
                            "LEFT JOIN TAB_ALTERNATIVA AS ALT ON BAL.IdBalotario = ALT.IdBalotario) " &
                            "LEFT JOIN TAB_TEMA AS TEM ON BAL.IdTema = TEM.IdTema) " &
                            "LEFT JOIN (SELECT CL.IdBalotario, CL.IdCategoria, CA.Categoria FROM TAB_CLASE AS CL " &
                                        "INNER JOIN TAB_CATEGORIA AS CA ON CL.IdCategoria = CA.IdCategoria " &
                                        "WHERE CL.Activo = ?) AS CLA ON BAL.IdBalotario = CLA.IdBalotario) " &
                            "WHERE BAL.Estado = ? " '&
                '"GROUP BY BAL.IdBalotario, TEM.Tema, BAL.Materia, BAL.Pregunta, BAL.Respuesta " &
                '"PIVOT ALT.Letra;"
                Case 1 'Por Categoria
                    query = '"TRANSFORM First(ALT.Alternativa) AS Alternativa " &
                            "SELECT BAL.IdBalotario, TEM.Tema, BAL.Materia, CLA.IdCategoria, BAL.Pregunta, ALT.Letra, ALT.Alternativa, BAL.Respuesta " &
                            "FROM (((TAB_BALOTARIO AS BAL " &
                            "LEFT JOIN TAB_ALTERNATIVA AS ALT ON BAL.IdBalotario = ALT.IdBalotario) " &
                            "LEFT JOIN TAB_TEMA AS TEM ON BAL.IdTema = TEM.IdTema) " &
                            "LEFT JOIN (SELECT IdCategoria, IdBalotario FROM TAB_CLASE " &
                                        "WHERE Activo = ?) AS CLA ON BAL.IdBalotario = CLA.IdBalotario) " &
                            "WHERE BAL.Estado = ? " &
                            "AND CLA.IdBalotario IS NOT NULL " '&
                '"GROUP BY BAL.IdBalotario, TEM.Tema, CLA.IdCategoria, BAL.Materia, BAL.Pregunta, BAL.Respuesta " &
                '"PIVOT ALT.Letra"
                Case 2 'Sin Categoria
                    query = '"TRANSFORM First(ALT.Alternativa) AS Alternativa " &
                            "SELECT BAL.IdBalotario, TEM.Tema, BAL.Materia, CLA.IdCategoria, BAL.Pregunta, ALT.Letra, ALT.Alternativa, BAL.Respuesta " &
                            "FROM (((TAB_BALOTARIO AS BAL " &
                            "LEFT JOIN TAB_ALTERNATIVA AS ALT ON BAL.IdBalotario = ALT.IdBalotario) " &
                            "LEFT JOIN TAB_TEMA AS TEM ON BAL.IdTema = TEM.IdTema) " &
                            "LEFT JOIN (SELECT IdCategoria, IdBalotario FROM TAB_CLASE " &
                                        "WHERE Activo = ?) AS CLA ON BAL.IdBalotario = CLA.IdBalotario) " &
                            "WHERE BAL.Estado = ? " &
                            "AND CLA.IdBalotario IS NULL " '&
                    '"GROUP BY BAL.IdBalotario, TEM.Tema, BAL.Materia, BAL.Pregunta, BAL.Respuesta " &
                    '"PIVOT ALT.Letra"
            End Select
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@estado", gc_True))
                .Add(New OleDbParameter("@estado2", gc_True))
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

                dt_.DefaultView.Sort = "IdBalotario ASC"

                dt_.Columns.Add(New DataColumn("AlternativaA", Type.GetType("System.String")))
                dt_.Columns.Add(New DataColumn("AlternativaB", Type.GetType("System.String")))
                dt_.Columns.Add(New DataColumn("AlternativaC", Type.GetType("System.String")))
                dt_.Columns.Add(New DataColumn("AlternativaD", Type.GetType("System.String")))

                For Each columna As DataColumn In dt_.Columns
                    If columna.ColumnName <> "Alternativa" And columna.ColumnName <> "Letra" Then
                        dt.Columns.Add(New DataColumn(columna.ColumnName, columna.DataType))
                    End If
                Next

                Dim IdBalotarioActual As Integer
                Dim IdCategoriaActual As Integer
                Dim IdCategoria As Integer
                Dim filaActual As DataRow = Nothing

                For Each rdr As DataRow In dt_.Rows

                    Dim IdBalotario As Integer = Convert.ToInt32(rdr("IdBalotario").ToString)
                    Dim Alternativa As String = rdr("Alternativa").ToString
                    Dim Letra As String = rdr("Letra").ToString
                    If dts.Filtro = 1 Then
                        IdCategoria = Convert.ToInt32(rdr("IdCategoria").ToString)
                    End If

                    If IdBalotarioActual <> IdBalotario Or
                        (dts.Filtro = 1 AndAlso IdCategoriaActual <> IdCategoria) Then
                        If filaActual IsNot Nothing Then
                            dt.ImportRow(filaActual)
                        End If

                        filaActual = rdr
                        IdBalotarioActual = IdBalotario
                        IdCategoriaActual = IdCategoria
                    End If

                    filaActual("Alternativa" & Letra) = Alternativa
                Next

                ' Agregar la última fila al resultado
                If filaActual IsNot Nothing Then
                    dt.ImportRow(filaActual)
                End If

                ' Define la nueva posición (última posición en este caso)
                Dim nuevaPosicion As Integer = dt.Columns.Count - 1
                ' Mueve la columna a la nueva posición
                dt.Columns("Respuesta").SetOrdinal(nuevaPosicion)
            End If
        Catch ex As Exception
            dts.MsgError = "Error al mostrar los datos:  " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

    Public Function MostrarBalotarioDatos(ByVal dts As eBalotario) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT BAL.IdBalotario, BAL.IdTema, BAL.Materia, BAL.Pregunta, BAL.Respuesta, BAL.Fundamento, " &
                    "BAL.Alt_Aleatorio, BAL.Imagen, ALT.Letra, ALT.Alternativa, ALT.Imagen_Alt " &
                    "FROM TAB_BALOTARIO AS BAL " &
                    "LEFT JOIN TAB_ALTERNATIVA AS ALT ON BAL.IdBalotario = ALT.IdBalotario " &
                    "WHERE BAL.IdBalotario = ? "
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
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
            dts.MsgError = "Error al mostrar los datos:  " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

End Class
