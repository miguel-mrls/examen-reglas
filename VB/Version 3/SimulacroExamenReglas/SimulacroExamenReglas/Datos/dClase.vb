Imports System.Data.OleDb
Public Class dClase

    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Public Function MostrarBalotarioxCategoria(ByVal dts As eBalotario) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT IdBalotario, IdCategoria, Orden " &
                    "FROM TAB_CLASE " &
                    "WHERE IdBalotario = @IdBalotario " &
                    "AND Activo = @estado"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@IdBalotario", dts.IdBalotario))
                .Add(New OleDbParameter("@estado", gc_True))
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

    Public Function MostrarBalotarioxOrden(ByVal dts As eBalotario) As DataTable
        Dim query As String = ""
        Dim dt As New DataTable
        Try
            query = "SELECT CLA.IdClase, CLA.Orden, BAL.IdBalotario, CLA.IdCategoria, BAL.Pregunta, ALT.Letra, ALT.Alternativa, BAL.Respuesta " &
                    "FROM ((TAB_BALOTARIO AS BAL " &
                    "LEFT JOIN TAB_ALTERNATIVA AS ALT ON BAL.IdBalotario = ALT.IdBalotario) " &
                    "LEFT JOIN (SELECT IdClase, IdCategoria, IdBalotario, Orden FROM TAB_CLASE " &
                               "WHERE Activo = ?) AS CLA ON BAL.IdBalotario = CLA.IdBalotario) " &
                    "WHERE BAL.Estado = ? " &
                    "AND CLA.IdBalotario IS NOT NULL " &
                    "ORDER BY CLA.IdCategoria ASC, CLA.Orden ASC"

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

    Public Function ActualizarOrdenxCategoria(ByVal dts As eBalotario, ByVal dv As DataView) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            For Each drvFila As DataRowView In dv
                Dim vIdCategoria As Integer = drvFila("IdCategoria").ToString()
                Dim vIdBalotario As Integer = drvFila("IdBalotario").ToString()
                Dim vOrden As Integer = drvFila("Orden").ToString()

                query = "UPDATE TAB_CLASE SET " &
                        "Orden = IIF(Orden <> @Orden, @Orden, Orden) " &
                        "WHERE IdCategoria = @IdCategoria " &
                        "AND IdBalotario = @IdBalotario"
                cmd = New OleDbCommand(query, gOleDbConnec)

                With cmd.Parameters
                    .Add(New OleDbParameter("@Orden", vOrden))
                    .Add(New OleDbParameter("@IdCategoria", vIdCategoria))
                    .Add(New OleDbParameter("@IdBalotario", vIdBalotario))
                End With
                If (cmd.ExecuteNonQuery) = False Then
                    dts.MsgError = "Error al actualizar el Num de Orden a partir (Id Categoria: " & vIdCategoria & ", Id Balotario: " & vIdBalotario & ", Orden: " & vOrden & "), intente nuevamente."
                    Exit Try
                End If
            Next
            respuesta = True
        Catch ex As Exception
            dts.MsgError = "Error al guardar los datos: " & ex.Message
            Return Nothing
        End Try
        Return respuesta
    End Function

End Class
