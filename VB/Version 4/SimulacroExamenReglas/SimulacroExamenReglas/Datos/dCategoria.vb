Imports System.Data.OleDb
Public Class dCategoria
    Private connection As New dConexionMaestra
    Private cmd As New OleDbCommand

    Public Function InsertarCategoria(ByVal dts As eCategoria) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            If dts.CatGlobal = True Then
                query = "UPDATE TAB_CATEGORIA SET " &
                        "CatGlobal = @CatGlobal " &
                        "WHERE Grupo = @Grupo"
                cmd = New OleDbCommand(query, gOleDbConnec)
                With cmd.Parameters
                    .Add(New OleDbParameter("@CatGlobal", gc_False))
                    .Add(New OleDbParameter("@Grupo", dts.Grupo))
                End With
                cmd.ExecuteNonQuery()
            End If

            query = "INSERT INTO TAB_CATEGORIA (Grupo, Categoria, Descripcion, CatGlobal, Global_, Especifica, Estado) " &
                    "VALUES(@Grupo, @Categoria, @Descripcion, @CatGlobal, @Global_, @Especifica, @Estado)"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Grupo", dts.Grupo))
                .Add(New OleDbParameter("@Categoria", dts.Categoria))
                .Add(New OleDbParameter("@Descripcion", dts.Descripcion))
                .Add(New OleDbParameter("@CatGlobal", dts.CatGlobal))
                .Add(New OleDbParameter("@Global_", dts.Global_))
                .Add(New OleDbParameter("@Especifica", dts.Especifica))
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

    Public Function ActualizarCategoria(ByVal dts As eCategoria) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            If dts.CatGlobal = True Then
                query = "UPDATE TAB_CATEGORIA SET " &
                        "CatGlobal = @CatGlobal " &
                        "WHERE Grupo = @Grupo"
                cmd = New OleDbCommand(query, gOleDbConnec)
                With cmd.Parameters
                    .Add(New OleDbParameter("@CatGlobal", gc_False))
                    .Add(New OleDbParameter("@Grupo", dts.Grupo))
                End With
                cmd.ExecuteNonQuery()
            End If

            query = "UPDATE TAB_CATEGORIA SET " &
                    "Grupo = @Grupo, " &
                    "Categoria = @Categoria, " &
                    "Descripcion = @Descripcion, " &
                    "CatGlobal = @CatGlobal, " &
                    "Global_ = @Global_, " &
                    "Especifica = @Especifica " &
                    "WHERE IdCategoria = @IdCategoria"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Grupo", dts.Grupo))
                .Add(New OleDbParameter("@Categoria", dts.Categoria))
                .Add(New OleDbParameter("@Descripcion", dts.Descripcion))
                .Add(New OleDbParameter("@CatGlobal", dts.CatGlobal))
                .Add(New OleDbParameter("@Global_", dts.Global_))
                .Add(New OleDbParameter("@Especifica", dts.Especifica))
                .Add(New OleDbParameter("@IdCategoria", dts.IdCategoria))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al actualizar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function EliminarCategoria(ByVal dts As eCategoria) As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "UPDATE TAB_CATEGORIA SET " &
                    "Estado = @Estado " &
                    "WHERE IdCategoria = @IdCategoria"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@Estado", gc_False))
                .Add(New OleDbParameter("@IdCategoria", dts.IdCategoria))
            End With
            If (cmd.ExecuteNonQuery) Then
                respuesta = True
            End If
        Catch ex As Exception
            dts.MsgError = "Error al eliminar los datos: " & ex.Message
        End Try
        Return respuesta
    End Function

    Public Function MostrarCategoria(ByVal dts As eCategoria) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT IdCategoria, Grupo, Categoria, Descripcion, CatGlobal, Global_, Especifica " &
                    "FROM TAB_CATEGORIA " &
                    "WHERE Estado = @Estado " &
                    "ORDER BY Grupo ASC, Categoria ASC"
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

    Public Function ListarGrupos(ByVal dts As eCategoria) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT DISTINCT Grupo " &
                    "FROM TAB_CATEGORIA " &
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
            dts.MsgError = "Error al listar los grupos: " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

    Public Function ListarCategoria(ByVal dts As eCategoria) As DataTable
        Dim query As String
        Dim dt As DataTable = Nothing
        Try
            query = "SELECT IdCategoria, 'Grupo ( ' & Grupo & ' ) : ' & Categoria AS Categoria " &
                    "FROM TAB_CATEGORIA " &
                    "WHERE Estado = @Estado " &
                    "ORDER BY Grupo ASC, Categoria ASC"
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
            dts.MsgError = "Error al listar los grupos: " & ex.Message
            Return Nothing
        End Try
        Return dt
    End Function

    Public Function CargarVarGlobalesCategoria() As Boolean
        Dim query As String
        Dim respuesta As Boolean = False
        Try
            query = "SELECT TOP 1 Categoria, Descripcion, CatGlobal, Global_, Especifica " &
                    "FROM TAB_CATEGORIA " &
                    "WHERE IdCategoria = @IdCategoria"
            cmd = New OleDbCommand(query, gOleDbConnec)
            With cmd.Parameters
                .Add(New OleDbParameter("@IdCategoria", g_IdCategoria))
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

                g_Categoria = dr("Categoria").ToString
                g_CatDescripcion = dr("Descripcion").ToString
                g_CatGlobal = dr("CatGlobal")
                g_CatGlobal_ = dr("Global_")
                g_Especifica = dr("Especifica")

                respuesta = True
            End If
        Catch ex As Exception
        End Try
        Return respuesta
    End Function

End Class
