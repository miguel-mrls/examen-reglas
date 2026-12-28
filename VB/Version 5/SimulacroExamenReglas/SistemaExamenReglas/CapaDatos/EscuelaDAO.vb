Imports System.Data.SQLite
Public Class EscuelaDAO

    Private _TablaDB As String = "tbEscuela"

    Public Function Insertar(escuela As Escuela) As Boolean
        Try
            Dim filas As Integer = 0
            Using conex = Conexion.ObtenerConexion()
                conex.Open()
                Dim sql = "INSERT INTO " & _TablaDB & " (NombreEscuela, DireccionEscuela, Logo) " &
                          "VALUES(@NombreEscuela, @DireccionEscuela, @Logo);"
                Using command As New SQLiteCommand(sql, conex)
                    With command.Parameters
                        .AddWithValue("@NombreEscuela", escuela.NombreEscuela)
                        .AddWithValue("@DireccionEscuela", escuela.DireccionEscuela)
                        .AddWithValue("@Logo", escuela.Logo)
                    End With
                    filas = command.ExecuteNonQuery()
                End Using

                If filas > 0 Then
                    Using commandId As New SQLiteCommand("SELECT last_insert_rowid();", conex)
                        escuela.IdEscuela = Convert.ToInt32(commandId.ExecuteScalar())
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

    Public Function Actualizar(escuela As Escuela) As Boolean
        Try
            Using conex = Conexion.ObtenerConexion()
                conex.Open()
                Dim sql = "UPDATE " & _TablaDB & " SET " &
                          "NombreEscuela = @NombreEscuela, DireccionEscuela = @DireccionEscuela, Logo = @Logo " &
                          "WHERE IdEscuela = @IdEscuela;"
                Using command As New SQLiteCommand(sql, conex)
                    With command.Parameters
                        .AddWithValue("@NombreEscuela", escuela.NombreEscuela)
                        .AddWithValue("@DireccionEscuela", escuela.DireccionEscuela)
                        .AddWithValue("@Logo", escuela.Logo)
                        .AddWithValue("@IdEscuela", escuela.IdEscuela)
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

    Public Function ObtenerDatos() As Escuela
        Try
            Dim escuela As Escuela = Nothing
            Using conex = Conexion.ObtenerConexion()
                conex.Open()
                Dim sql = "SELECT IdEscuela, NombreEscuela, DireccionEscuela, Logo " &
                          "FROM " & _TablaDB & " " &
                          "LIMIT 1;"
                Using command As New SQLiteCommand(sql, conex)
                    Using datareader = command.ExecuteReader()
                        If datareader.Read() Then
                            escuela = New Escuela With {
                                .IdEscuela = datareader.GetInt32(0),
                                .NombreEscuela = datareader.GetString(1),
                                .DireccionEscuela = datareader.GetString(2),
                                .Logo = If(datareader.IsDBNull(3), Nothing, DirectCast(datareader("Logo"), Byte()))
                             }
                        End If
                    End Using
                End Using
            End Using
            Return escuela
        Catch ex As SQLiteException
            Throw New Exception(MensajeSQLExcep(ex), ex)
        Catch ex As Exception
            Throw New Exception("Capa Datos (ObtenerDatos): " & ex.Message, ex)
        End Try
    End Function

End Class
