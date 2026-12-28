Imports System.Data.OleDb
Module Grobales
    Private MasterConnec As New dConexionMaestra

    Public Const gc_Copyright As String = "Todos los derechos reservados © 2024 "
    Public Const gc_Desarrollado As String = "Desarrollado por: "
    Public Const gc_Provider As String = "Microsoft.ACE.OLEDB.12.0"
    Public Const gc_AppPwdKey As String = "SystemWordS.REGLAMENT@TRANSIT@27"
    Public Const gc_ConecnStr As String = "ConnectionString.xml"
    Public Const gc_SysConfStr As String = "sysconf.json"
    Public Const gc_DBcnString As String = "DBcnString"
    Public Const gc_SerieDiscoDuroStr As String = "SerieDiscoDuro"
    Public Const gc_SerialStringStr As String = "SerialString"
    Public Const gc_FechaInstalacionStr As String = "FechaInstalacion"
    Public Const gc_UltimaFechaUsoStr As String = "UltimaFechaUso"
    Public Const gc_ClaveResetStr As String = "ClaveReset"
    Public Const gc_SinConexion As String = "Sin Conexion"
    Public Const gc_Usuario As String = "USUARIO"
    Public Const gc_Contraseña As String = "CONTRASEÑA"
    Public Const gc_Nuevo As String = "NUEVO"
    Public Const gc_Editar As String = "EDITAR"
    Public Const gc_EditarDirecto As String = "EDITARDIRECTO"
    Public Const gc_Aprobado As String = "APROBADO"
    Public Const gc_Desaprobado As String = "DESAPROBADO"
    Public Const gc_Balotario As String = "B"
    Public Const gc_Practica As String = "P"
    Public Const gc_Examen As String = "E"
    Public Const gc_True As Boolean = True
    Public Const gc_False As Boolean = False
    Public Const gc_NumPreguntasxBloque As Integer = 40

    Public gOleDbConnec As OleDbConnection

    Public gFileExists As Boolean

    Public g_Modalidad As String
    Public g_Respuestas As Boolean

    'ESCUELA
    Public g_IdEscuela As Integer
    Public g_Escuela As String
    Public g_Logo As Byte()

    'AJUSTE
    Public g_TiempoMin As Integer
    Public g_Correctas As Integer
    Public g_AleatorioPreguntas As Boolean
    Public g_AleatorioAlternativas As Boolean

    'CATEGORIA
    Public g_IdCategoria As Integer
    Public g_Categoria As String
    Public g_CatDescripcion As String
    Public g_CatGlobal As Boolean
    Public g_CatGlobal_ As Integer
    Public g_Especifica As Integer
    Public g_AlterPregEx As Integer

    Public g_IdUsuario As Integer
    Public g_Usuario As String
    Public g_IdRol As Integer
    Public g_Nivel As Integer
    Public g_SalirBtnOcultar As Boolean

End Module
