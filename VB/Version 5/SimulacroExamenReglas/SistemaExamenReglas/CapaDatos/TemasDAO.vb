Imports System.Data.SQLite
Public Class TemasDAO

    Private _TablaDB As String = "tbTemas"

    Public Function Insertar(temas As Temas) As Boolean
        Try
            Dim filas As Integer = 0
            Using conex = Conexion.ObtenerConexion()
                conex.Open()
                Dim sql = "INSERT INTO " & _TablaDB & " (Tema, Estado) " &
                          "VALUES(@Tema, @Estado);"
                Using command As New SQLiteCommand(sql, conex)
                    With command.Parameters
                        .AddWithValue("@Tema", temas.Tema)
                        .AddWithValue("@Estado", temas.Estado)
                    End With
                    filas = command.ExecuteNonQuery()
                End Using

                If filas > 0 Then
                    Using commandId As New SQLiteCommand("SELECT last_insert_rowid();", conex)
                        temas.IdTema = Convert.ToInt32(commandId.ExecuteScalar())
                    End Using
                End If
                Return filas > 0
            End Using
        Catch ex As SQLiteException
            Throw New Exception(MensajeSQLExcep(ex), ex)
        Catch ex As Exception
            Throw New Exception("Capa Datos (Insertar): " & ex.Message, ex)
        End Try
    End Function

    Public Function Actualizar(temas As Temas) As Boolean
        Try
            Using conex = Conexion.ObtenerConexion()
                conex.Open()
                Dim sql = "UPDATE " & _TablaDB & " SET " &
                          "Tema = @Tema " &
                          "WHERE IdTema = @IdTema;"
                Using command As New SQLiteCommand(sql, conex)
                    With command.Parameters
                        .AddWithValue("@Tema", temas.Tema)
                        .AddWithValue("@IdTema", temas.IdTema)
                    End With
                    Dim filas As Integer = command.ExecuteNonQuery()
                    Return filas > 0
                End Using
            End Using
        Catch ex As SQLiteException
            Throw New Exception(MensajeSQLExcep(ex), ex)
        Catch ex As Exception
            Throw New Exception("Capa Datos (Actualizar): " & ex.Message, ex)
        End Try
    End Function

    Public Function Estado(temas As Temas) As Boolean
        Try
            Using conex = Conexion.ObtenerConexion()
                conex.Open()
                Dim sql = "UPDATE " & _TablaDB & " SET " &
                          "Estado = @Estado " &
                          "WHERE IdTema = @IdTema;"
                Using command As New SQLiteCommand(sql, conex)
                    With command.Parameters
                        .AddWithValue("@Estado", temas.Estado)
                        .AddWithValue("@IdTema", temas.IdTema)
                    End With
                    Dim filas As Integer = command.ExecuteNonQuery()
                    Return filas > 0
                End Using
            End Using
        Catch ex As SQLiteException
            Throw New Exception(MensajeSQLExcep(ex), ex)
        Catch ex As Exception
            Throw New Exception("Capa Datos (Estado): " & ex.Message, ex)
        End Try
    End Function

    Public Function ObtenerDatos(idTema As Integer) As Temas
        Try
            Dim temas As Temas = Nothing
            Using conex = Conexion.ObtenerConexion()
                conex.Open()
                Dim sql = "SELECT IdTema, Tema, Estado " &
                          "FROM " & _TablaDB & " " &
                          "WHERE IdTema = @IdTema;"
                Using command As New SQLiteCommand(sql, conex)
                    With command.Parameters
                        .AddWithValue("@IdTema", idTema)
                    End With
                    Using datareader = command.ExecuteReader()
                        If datareader.Read() Then
                            temas = New Temas With {
                                .IdTema = datareader.GetInt32(0),
                                .Tema = datareader.GetString(1),
                                .Estado = datareader.GetInt32(2)
                             }
                        End If
                    End Using
                End Using
            End Using
            Return temas
        Catch ex As SQLiteException
            Throw New Exception(MensajeSQLExcep(ex), ex)
        Catch ex As Exception
            Throw New Exception("Capa Datos (ObtenerDatos): " & ex.Message, ex)
        End Try
    End Function

    Public Function ListarTemasAll() As List(Of Temas)
        Try
            Dim listaTemas As New List(Of Temas)
            Using conex = Conexion.ObtenerConexion()
                conex.Open()
                Dim sql = "SELECT IdTema, Tema, Estado " &
                          "FROM " & _TablaDB & ";"
                '"WHERE Estado = @Estado;"
                Using command As New SQLiteCommand(sql, conex)
                    'With command.Parameters
                    '    .AddWithValue("@Estado", EstadoActivo)
                    'End With
                    Using datareader = command.ExecuteReader()
                        While datareader.Read()
                            Dim tema As New Temas With {
                            .IdTema = datareader.GetInt32(0),
                            .Tema = datareader.GetString(1),
                            .Estado = datareader.GetInt32(2)
                        }
                            listaTemas.Add(tema)
                        End While
                    End Using
                End Using
            End Using
            Return listaTemas
        Catch ex As SQLiteException
            Throw New Exception(MensajeSQLExcep(ex), ex)
        Catch ex As Exception
            Throw New Exception("Capa Datos (ListarTemas): " & ex.Message, ex)
        End Try
    End Function



End Class
