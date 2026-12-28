Imports System.Data.OleDb
Imports System.Xml
Public Class dConexionMaestra
    Private _Crypt As New dCryptography
    'Public mstrCadena As String = ObtenerCadenaConexion(False)
    Public Function abrir() As Boolean
        Try
            If gOleDbConnec.State = ConnectionState.Closed Then
                gOleDbConnec.Open()
                Return True
            End If
            Return False
        Catch ex As Exception
            'MsgBox(ex.Message.ToString)
            Return False
        End Try
    End Function

    Public Function cerrar() As Boolean
        Try
            If gOleDbConnec.State = ConnectionState.Open Then
                gOleDbConnec.Close()
                Return True
            End If
            Return False
        Catch ex As Exception
            'MsgBox(ex.Message.ToString)
            Return False
        End Try
    End Function

    Public Function ObtenerCadenaConexion(ByVal iFlag As Boolean) As String
        Dim vCadena As String = gc_SinConexion
        If My.Settings.ConexionDB = True Or iFlag = True Then
            Try
                vCadena = ObtenerArchivoXML(0)
            Catch ex As Exception
                'MsgBox("Error Cadena Conexion: " & ex.Message, MsgBoxStyle.Critical)
                My.Settings.ConexionDB = False
                My.Settings.Save()
            End Try
        End If
        Return vCadena
    End Function

    Public Function GuardarCadenaConexion(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoXML(0, iCadena)
        Catch ex As Exception
            MsgBox("Error Cadena Conexion: " & ex.Message, MsgBoxStyle.Critical)
            My.Settings.ConexionDB = False
            My.Settings.Save()
            Return False
        End Try
    End Function

    Public Function ObtenerSerial(ByVal iFlag As Boolean) As String
        Dim vCadena As String = ""
        If My.Settings.ConexionDB = True Or iFlag = True Then
            Try
                vCadena = ObtenerArchivoXML(1)
            Catch ex As Exception
                MsgBox("Error Serial: " & ex.Message, MsgBoxStyle.Critical)
                My.Settings.NumSerial = False
                My.Settings.Save()
            End Try
        End If
        Return vCadena
    End Function

    Public Function GuardarSerial(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoXML(1, iCadena)
        Catch ex As Exception
            MsgBox("Error Serial: " & ex.Message, MsgBoxStyle.Critical)
            My.Settings.NumSerial = False
            My.Settings.Save()
            Return False
        End Try
    End Function

    Public Function ObtenerFechaInstalacion() As String
        Dim vCadena As String = ""
        Try
            vCadena = ObtenerArchivoXML(2)
        Catch ex As Exception
            MsgBox("Error Fecha Instalacion: " & ex.Message, MsgBoxStyle.Critical)
            My.Settings.NumSerial = False
            My.Settings.Save()
        End Try
        Return vCadena
    End Function

    Public Function GuardarFechaInstalacion(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoXML(2, iCadena)
        Catch ex As Exception
            MsgBox("Error Fecha Instalacion: " & ex.Message, MsgBoxStyle.Critical)
            My.Settings.NumSerial = False
            My.Settings.Save()
            Return False
        End Try
    End Function

    Private Function ObtenerArchivoXML(item As Integer)
        Dim docxml As XmlDocument = New XmlDocument()
        docxml.Load(gc_ConecnStr)
        Dim root As XmlElement = docxml.DocumentElement
        Dim vDbCn As String = root.Attributes.Item(item).Value
        Return _Crypt.CryptAES_Decrypt(vDbCn)
    End Function

    Private Function GuardarArchivoXML(item As Integer, iCadena As String)
        Dim docxml As XmlDocument = New XmlDocument
        docxml.Load(gc_ConecnStr)
        Dim root As XmlElement = docxml.DocumentElement
        root.Attributes.Item(item).Value = _Crypt.CryptAES_Encrypt(iCadena)
        Dim writer As XmlTextWriter = New XmlTextWriter(gc_ConecnStr, Nothing)
        writer.Formatting = Formatting.Indented
        docxml.Save(writer)
        writer.Close()
        Return True
    End Function

    Public Function ComprobarConexion() As Boolean
        Dim query As String
        Dim vConex As Boolean = False
        Dim cmd As New OleDbCommand

        Try
            Dim vOleDbConnec As New OleDbConnection(ObtenerCadenaConexion(True))
            If vOleDbConnec.State = ConnectionState.Closed Then
                vOleDbConnec.Open()
            Else
                Exit Try
            End If

            query = "SELECT TOP 1 IdConexion, Mensaje " &
                    "FROM TAB_CONEXION"
            cmd = New OleDbCommand(query, vOleDbConnec)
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

                Dim vMensaje As String = dr("Mensaje").ToString

                If vMensaje <> String.Empty Then
                    vConex = True
                    'gOleDbConnec Is Nothing
                    gOleDbConnec = New OleDbConnection(ObtenerCadenaConexion(True))
                End If
            End If
            If vOleDbConnec.State = ConnectionState.Open Then
                vOleDbConnec.Close()
            End If
        Catch ex As Exception
            vConex = False
        End Try
        Return vConex
    End Function

End Class
