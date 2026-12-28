Imports System.Data.OleDb
Imports System.Xml
Imports System.IO
Imports Newtonsoft.Json.Linq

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

    'Public Function ObtenerCadenaConexion(ByVal iFlag As Boolean) As String
    '    Dim vCadena As String = gc_SinConexion
    '    If My.Settings.ConexionDB = True Or iFlag = True Then
    '        Try
    '            vCadena = ObtenerArchivoXML(0)
    '        Catch ex As Exception
    '            'MsgBox("Error Cadena Conexion: " & ex.Message, MsgBoxStyle.Critical)
    '            My.Settings.ConexionDB = False
    '            My.Settings.Save()
    '        End Try
    '    End If
    '    Return vCadena
    'End Function

    'Public Function GuardarCadenaConexion(ByVal iCadena As String) As Boolean
    '    Try
    '        Return GuardarArchivoXML(0, iCadena)
    '    Catch ex As Exception
    '        MsgBox("Error Cadena Conexion: " & ex.Message, MsgBoxStyle.Critical)
    '        My.Settings.ConexionDB = False
    '        My.Settings.Save()
    '        Return False
    '    End Try
    'End Function

    'Public Function ObtenerSerial(ByVal iFlag As Boolean) As String
    '    Dim vCadena As String = ""
    '    If My.Settings.ConexionDB = True Or iFlag = True Then
    '        Try
    '            vCadena = ObtenerArchivoXML(1)
    '        Catch ex As Exception
    '            MsgBox("Error Serial: " & ex.Message, MsgBoxStyle.Critical)
    '            My.Settings.NumSerial = False
    '            My.Settings.Save()
    '        End Try
    '    End If
    '    Return vCadena
    'End Function

    'Public Function GuardarSerial(ByVal iCadena As String) As Boolean
    '    Try
    '        Return GuardarArchivoXML(1, iCadena)
    '    Catch ex As Exception
    '        MsgBox("Error Serial: " & ex.Message, MsgBoxStyle.Critical)
    '        My.Settings.NumSerial = False
    '        My.Settings.Save()
    '        Return False
    '    End Try
    'End Function

    Public Function ObtenerFechaLimite() As String
        Dim vCadena As String = ""
        Try
            vCadena = ObtenerArchivoXML(0)
        Catch ex As Exception
            MsgBox("Error Fecha Limite: " & ex.Message, MsgBoxStyle.Critical)
        End Try
        Return vCadena
    End Function

    Public Function GuardarFechaInstalacion(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoXML(2, iCadena)
        Catch ex As Exception
            MsgBox("Error Fecha Instalacion: " & ex.Message, MsgBoxStyle.Critical)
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



    Public Function ObtenerCadenaConexionJson(ByVal iFlag As Boolean) As String
        Dim vCadena As String = gc_SinConexion
        If My.Settings.ConexionDB = True Or iFlag = True Then
            Try
                vCadena = ObtenerArchivoJson(gc_DBcnString)
                If vCadena Is "" Then
                    vCadena = gc_SinConexion
                End If
            Catch ex As Exception
                'MsgBox("Error Cadena Conexion: " & ex.Message, MsgBoxStyle.Critical)
                My.Settings.ConexionDB = False
                My.Settings.Save()
            End Try
        End If
        Return vCadena
    End Function

    Public Function GuardarCadenaConexionJson(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoJson(gc_DBcnString, iCadena)
        Catch ex As Exception
            MsgBox("Error Cadena Conexion: " & ex.Message, MsgBoxStyle.Critical)
            My.Settings.ConexionDB = False
            My.Settings.Save()
            Return False
        End Try
    End Function

    Public Function ObtenerSerieDiscoDuroJson() As String
        Dim vCadena As String = ""
        Try
            vCadena = ObtenerArchivoJson(gc_SerieDiscoDuroStr)
        Catch ex As Exception
            MsgBox("Error Serie Disco Duro: " & ex.Message, MsgBoxStyle.Critical)
        End Try
        Return vCadena
    End Function

    Public Function GuardarSerieDiscoDuroJson(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoJson(gc_SerieDiscoDuroStr, iCadena)
        Catch ex As Exception
            MsgBox("Error Serie Disco Duro: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

    Public Function ObtenerSerialJson() As String
        Dim vCadena As String = ""
        Try
            vCadena = ObtenerArchivoJson(gc_SerialStringStr)
        Catch ex As Exception
            MsgBox("Error Serial: " & ex.Message, MsgBoxStyle.Critical)
            My.Settings.NumSerial = False
            My.Settings.Save()
        End Try
        Return vCadena
    End Function

    Public Function GuardarSerialJson(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoJson(gc_SerialStringStr, iCadena)
        Catch ex As Exception
            MsgBox("Error Serial: " & ex.Message, MsgBoxStyle.Critical)
            My.Settings.NumSerial = False
            My.Settings.Save()
            Return False
        End Try
    End Function

    Public Function ObtenerFechaInstalacionJson() As String
        Dim vCadena As String = ""
        Try
            vCadena = ObtenerArchivoJson(gc_FechaInstalacionStr)
        Catch ex As Exception
            MsgBox("Error Fecha Instalacion: " & ex.Message, MsgBoxStyle.Critical)
        End Try
        Return vCadena
    End Function

    Public Function GuardarFechaInstalacionJson(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoJson(gc_FechaInstalacionStr, iCadena)
        Catch ex As Exception
            MsgBox("Error Fecha Instalacion: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

    Public Function ObtenerUltimaFechaUsoJson() As String
        Dim vCadena As String = ""
        Try
            vCadena = ObtenerArchivoJson(gc_UltimaFechaUsoStr)
        Catch ex As Exception
            MsgBox("Error Ultima Fecha Uso: " & ex.Message, MsgBoxStyle.Critical)
        End Try
        Return vCadena
    End Function

    Public Function GuardarUltimaFechaUsoJson(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoJson(gc_UltimaFechaUsoStr, iCadena)
        Catch ex As Exception
            MsgBox("Error Ultima Fecha Uso: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

    Public Function ObtenerClaveResetJson() As String
        Dim vCadena As String = ""
        Try
            vCadena = ObtenerArchivoJson(gc_ClaveResetStr)
        Catch ex As Exception
            MsgBox("Error Clave Reset: " & ex.Message, MsgBoxStyle.Critical)
        End Try
        Return vCadena
    End Function

    Public Function GuardarClaveResetJson(ByVal iCadena As String) As Boolean
        Try
            Return GuardarArchivoJson(gc_ClaveResetStr, iCadena)
        Catch ex As Exception
            MsgBox("Error Clave Reset: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        End Try
    End Function

    Private Function ObtenerArchivoJson(iClave As String)
        Dim systemFile As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), My.Application.Info.CompanyName)
        Dim systemDrive As String = Path.Combine(systemFile, gc_SysConfStr)

        If Not File.Exists(systemDrive) Then
            gFileExists = False
            Return ""
        Else
            gFileExists = True
        End If

        Dim jsonTexto As String = File.ReadAllText(systemDrive)
        Dim jsonObj As JObject = JObject.Parse(jsonTexto)

        Dim vItem As String = jsonObj.Value(Of String)(iClave)
        If vItem Is Nothing Then Return ""
        Return _Crypt.CryptAES_Decrypt(vItem)
    End Function

    Private Function GuardarArchivoJson(iClave As String, iValor As String)
        Dim systemFile As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), My.Application.Info.CompanyName)
        Dim systemDrive As String = Path.Combine(systemFile, gc_SysConfStr)
        Dim jsonObj As New JObject

        ' Si la carpeta o el archivo no existe, crear uno nuevo con solo ese valor
        If Not Directory.Exists(systemFile) AndAlso My.Settings.PrimeraEjecucion = True Then
            Directory.CreateDirectory(systemFile)
        End If

        If Not File.Exists(systemDrive) Then
            If My.Settings.PrimeraEjecucion = True Then
                jsonObj = New JObject()
            Else
                Return False
            End If
        Else
            Dim jsonTexto As String = File.ReadAllText(systemDrive)
            jsonObj = JObject.Parse(jsonTexto)
        End If

        ' Actualizar o agregar el campo
        jsonObj(iClave) = _Crypt.CryptAES_Encrypt(iValor)

        ' Guardar el JSON actualizado
        Dim jsonFinal As String = jsonObj.ToString()
        File.WriteAllText(systemDrive, jsonFinal)
        'File.SetAttributes(systemDrive, File.GetAttributes(systemDrive) Or FileAttributes.Hidden)
        Return True
    End Function

    Public Function ComprobarConexion() As Boolean
        Dim query As String
        Dim vConex As Boolean = False
        Dim cmd As New OleDbCommand

        Try
            'Dim vOleDbConnec As New OleDbConnection(ObtenerCadenaConexion(True))
            Dim vOleDbConnec As New OleDbConnection(ObtenerCadenaConexionJson(True))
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
                    'gOleDbConnec = New OleDbConnection(ObtenerCadenaConexion(True))
                    gOleDbConnec = New OleDbConnection(ObtenerCadenaConexionJson(True))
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
