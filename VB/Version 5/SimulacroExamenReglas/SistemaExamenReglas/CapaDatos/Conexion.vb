Imports System.Data.SQLite
Imports System.IO
Public Class Conexion

    Private Shared _CadenaConexionString As String

    Public Shared ReadOnly Property CadenaString As String
        Get
            If String.IsNullOrEmpty(_CadenaConexionString) Then
                'Dim ubic As String = Path.Combine(Application.StartupPath, "CapaDatos", DataBaseName) 'provisional
                '_CadenaConexionString = $"Data Source={ubic};Version=3;"
                _CadenaConexionString = $"Data Source=""D:\MORALES\PROYECTO\VISUAL BASIC\REGLAMENTO_TRANSITO\Versiones\Version 5\SimulacroExamenReglas\SistemaExamenReglas\bin\Debug\net8.0-windows\CapaDatos\dbExamenReglas.db"";Version=3;"
                '_CadenaConexionString = Configuracion.ObtenerCadenaConexionJson()
            End If
            Return _CadenaConexionString
        End Get
    End Property

    Public Shared Function ObtenerConexion() As SQLiteConnection
        Return New SQLiteConnection(CadenaString)
    End Function

End Class
