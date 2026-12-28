Public Class nConexion
    Private MasterConnec As New dConexionMaestra
    Public Function ConexionAbrir() As Boolean
        Return MasterConnec.abrir()
    End Function

    Public Function ConexionCerrar() As Boolean
        Return MasterConnec.cerrar()
    End Function

    Public Function ConexionObtenerCadena() As String
        Return MasterConnec.ObtenerCadenaConexion(False)
    End Function

    Public Function ConexionGuardarCadena(ByVal iCadena As String) As Boolean
        Return MasterConnec.GuardarCadenaConexion(iCadena)
    End Function

    Public Function ConexionObtenerSerial() As String
        Return MasterConnec.ObtenerSerial(False)
    End Function

    Public Function ConexionGuardarSerial(ByVal iCadena As String) As Boolean
        Return MasterConnec.GuardarSerial(iCadena)
    End Function

    Public Function ConexionObtenerFechaInst() As String
        Return MasterConnec.ObtenerFechaInstalacion()
    End Function

    Public Function ConexionGuardarFechaInst(ByVal iCadena As String) As Boolean
        Return MasterConnec.GuardarFechaInstalacion(iCadena)
    End Function

    Public Function ConexionComprobar() As Boolean
        Return MasterConnec.ComprobarConexion()
    End Function
End Class
