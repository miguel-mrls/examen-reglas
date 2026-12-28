Imports System.IO
Imports Newtonsoft.Json.Linq

Module Configuracion

    Private ReadOnly _ConfigPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), My.Application.Info.CompanyName)
    Private ReadOnly _SystemFile As String = Path.Combine(_ConfigPath, SystemConfigStr)
    Private ReadOnly _SystemDB As String = Path.Combine(_ConfigPath, DataBaseName)
    Private ReadOnly _SystemDBOrigin As String = Path.Combine(Application.StartupPath, "CapaDatos", DataBaseName)


    Public Sub FirstExecution()

        If My.Settings.FirstExecution <> True Then
            Exit Sub
        End If

        If File.Exists(_SystemFile) OrElse File.Exists(_SystemDB) Then
            Exit Sub
        End If

        If Not Directory.Exists(_ConfigPath) Then
            Directory.CreateDirectory(_ConfigPath)
        End If

        CrearSystemFile()
        CrearSystemDB()





        My.Settings.FirstExecution = False
        My.Settings.Save()
    End Sub

    Private Sub CrearSystemFile()

        If File.Exists(_SystemFile) Then
            Exit Sub
        End If

        Dim cadenaConex As String = Crypt.CryptAES_Encrypt($"Data Source={_SystemDB};Version=3;")

        GuardarArchivoJson({JsonDBSetting, JsonConnStr}, cadenaConex)
        GuardarArchivoJson({JsonDBSetting, JsonVersionDB}, VersionDB)




    End Sub
    Private Sub CrearSystemDB()

        If File.Exists(_SystemDB) Then
            Exit Sub
        End If

        If Not File.Exists(_SystemDBOrigin) Then
            Throw New FileNotFoundException(MsgError2 & _SystemDBOrigin)
        End If

        File.Copy(_SystemDBOrigin, _SystemDB, True)
    End Sub

    Public Function ObtenerCadenaConexionJson() As String
        Dim conexString As String = ObtenerArchivoJson({JsonDBSetting, JsonConnStr})

        Return Crypt.CryptAES_Decrypt(conexString)
    End Function


    Private Function ObtenerArchivoJson(rutaClave As String())

        If Not File.Exists(_SystemFile) Then
            Throw New FileNotFoundException(MsgError1)
        End If

        Dim jsonTexto As String = File.ReadAllText(_SystemFile)
        Dim jsonObj As JObject = JObject.Parse(jsonTexto)
        Dim jsonTokActual As JToken = jsonObj

        For Each clave In rutaClave
            If jsonTokActual(clave) Is Nothing Then Return String.Empty
            jsonTokActual = jsonTokActual(clave)
        Next

        Return jsonTokActual.ToString()
    End Function

    Private Function GuardarArchivoJson(rutaClave As String(), valor As String)

        If My.Settings.FirstExecution <> True AndAlso Not File.Exists(_SystemFile) Then
            Throw New FileNotFoundException(MsgError1)
        End If

        Dim jsonObj As New JObject

        If Not File.Exists(_SystemFile) Then
            jsonObj = New JObject()
        Else
            Dim jsonTexto As String = File.ReadAllText(_SystemFile)
            jsonObj = If(String.IsNullOrWhiteSpace(jsonTexto), New JObject(), JObject.Parse(jsonTexto))
        End If

        Dim jsonObjActual As JObject = jsonObj
        For i As Integer = 0 To rutaClave.Length - 2
            Dim clave As String = rutaClave(i)
            If jsonObjActual(clave) Is Nothing Then
                jsonObjActual(clave) = New JObject()
            End If
            jsonObjActual = jsonObjActual(clave)
        Next

        Dim ultimaClave As String = rutaClave.Last()
        jsonObjActual(ultimaClave) = valor

        File.WriteAllText(_SystemFile, jsonObj.ToString(Newtonsoft.Json.Formatting.Indented))
        'File.SetAttributes(_SystemFile, File.GetAttributes(_SystemFile) Or FileAttributes.Hidden)
        Return True
    End Function


End Module
