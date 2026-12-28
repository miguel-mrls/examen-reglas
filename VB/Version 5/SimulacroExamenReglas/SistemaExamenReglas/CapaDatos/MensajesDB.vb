Imports System.Data.SQLite

Module MensajesDB

    Public Function MensajeSQLExcep(ex As SQLiteException) As String
        Select Case ex.ResultCode
            Case SQLiteErrorCode.Constraint
                Return "El registro que intenta guardar ya existe o viola una restricción de datos."

            Case SQLiteErrorCode.Locked
                Return "La base de datos está bloqueada. Cierre otras instancias del sistema e intente nuevamente."

            Case SQLiteErrorCode.ReadOnly
                Return "La base de datos está en modo solo lectura. No se pueden realizar cambios."

            Case SQLiteErrorCode.Corrupt
                Return "La base de datos está dañada. Contacte al administrador del sistema."

            Case SQLiteErrorCode.NotFound
                Return "El registro solicitado no se encontró en la base de datos."

            Case Else
                Return "Error inesperado al ejecutar la operación en la base de datos: " & ex.Message
        End Select
    End Function
End Module
