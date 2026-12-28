Public Class nConexion
    Private MasterConnec As New dConexionMaestra
    Public Function ConexionAbrir() As Boolean
        Return MasterConnec.abrir()
    End Function

    Public Function ConexionCerrar() As Boolean
        Return MasterConnec.cerrar()
    End Function

    'Public Function ConexionObtenerCadena() As String
    '    Return MasterConnec.ObtenerCadenaConexion(False)
    'End Function

    'Public Function ConexionGuardarCadena(ByVal iCadena As String) As Boolean
    '    Return MasterConnec.GuardarCadenaConexion(iCadena)
    'End Function

    'Public Function SerialObtener() As String
    '    Return MasterConnec.ObtenerSerial(False)
    'End Function

    'Public Function SerialGuardar(ByVal iCadena As String) As Boolean
    '    Return MasterConnec.GuardarSerial(iCadena)
    'End Function

    Public Function FechaLimitetObtener() As String
        Return MasterConnec.ObtenerFechaLimite()
    End Function

    'Public Function FechaInstGuardar(ByVal iCadena As String) As Boolean
    '    Return MasterConnec.GuardarFechaInstalacion(iCadena)
    'End Function




    Public Function ConexionObtenerCadenaJson() As String
        Return MasterConnec.ObtenerCadenaConexionJson(False)
    End Function

    Public Function ConexionGuardarCadenaJson(ByVal iCadena As String) As Boolean
        Return MasterConnec.GuardarCadenaConexionJson(iCadena)
    End Function

    Public Function SerialObtenerJson() As String
        Return MasterConnec.ObtenerSerialJson()
    End Function

    Public Function SerialGuardarlJson(ByVal iCadena As String) As Boolean
        Return MasterConnec.GuardarSerialJson(iCadena)
    End Function

    Public Function SerieDiscoDuroObtenerJson() As String
        Return MasterConnec.ObtenerSerieDiscoDuroJson()
    End Function

    Public Function SerieDiscoDuroGuardarJson(ByVal iCadena As String) As Boolean
        Return MasterConnec.GuardarSerieDiscoDuroJson(iCadena)
    End Function

    Public Function FechaInstObtenerJson() As String
        Return MasterConnec.ObtenerFechaInstalacionJson()
    End Function

    Public Function FechaInstGuardarJson(ByVal iCadena As String) As Boolean
        Return MasterConnec.GuardarFechaInstalacionJson(iCadena)
    End Function

    Public Function UltimaFechaUsoObtenerJson() As String
        Return MasterConnec.ObtenerUltimaFechaUsoJson()
    End Function

    Public Function UltimaFechaUsoGuardarJson(ByVal iCadena As String) As Boolean
        Return MasterConnec.GuardarUltimaFechaUsoJson(iCadena)
    End Function

    Public Function ClaveResetObtenerJson() As String
        Return MasterConnec.ObtenerClaveResetJson()
    End Function

    Public Function ClaveResetGuardarJson(ByVal iCadena As String) As Boolean
        Return MasterConnec.GuardarClaveResetJson(iCadena)
    End Function

    Public Function ConexionComprobar() As Boolean
        Return MasterConnec.ComprobarConexion()
    End Function
End Class
