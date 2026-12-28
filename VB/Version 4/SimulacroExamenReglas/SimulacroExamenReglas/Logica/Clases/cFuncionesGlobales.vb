Imports System.Management
Public Class cFuncionesGlobales

    Private NegConex As New nConexion

    Public Function GetCPUSerialNumber() As String        ' Obtener el número de serie de la CPU

        Dim vSerialNumber As String = ""
        Try
            Dim searcher As New ManagementObjectSearcher("SELECT * FROM Win32_Processor")
            Dim queryCollection As ManagementObjectCollection = searcher.Get()

            For Each mObject As ManagementObject In queryCollection
                If mObject("ProcessorID") IsNot Nothing Then
                    vSerialNumber = mObject("ProcessorID").ToString().Trim.ToUpper
                    Exit For
                End If
            Next
        Catch ex As Exception
        End Try
        Return vSerialNumber
    End Function

    Public Function GetMACAddress() As String        ' Obtener la dirección MAC

        Dim vMACAddress As String = ""
        Try
            Dim searcher As New ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = 'True'")
            Dim queryCollection As ManagementObjectCollection = searcher.Get()

            For Each mObject As ManagementObject In queryCollection
                If mObject("MacAddress") IsNot Nothing Then
                    vMACAddress = mObject("MacAddress").ToString().Trim.ToUpper
                    Exit For
                End If
            Next
        Catch ex As Exception
        End Try
        Return vMACAddress
    End Function

    Public Function GetHardDriveSerialNumber() As String        ' Obtener el número de serie del disco duro

        Dim vSerialNumber As String = ""
        Try
            'Dim searcher As New ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive")
            Dim searcher As New ManagementObjectSearcher("SELECT SerialNumber FROM Win32_PhysicalMedia")
            Dim queryCollection As ManagementObjectCollection = searcher.Get()

            'For Each mObject As ManagementObject In queryCollection
            For Each mObject As ManagementObject In searcher.Get()
                If mObject("SerialNumber") IsNot Nothing Then
                    vSerialNumber = mObject("SerialNumber").ToString().Trim.ToUpper
                    Exit For
                End If
            Next
        Catch ex As Exception
        End Try
        Return vSerialNumber
    End Function

    Public Function GetSerial(iClave As String) As String        ' Generar Serial para activacion
        ' Obtenemos la longitud de la cadena de usuario
        Dim longitud As Byte
        longitud = Len(iClave)
        ' Declaramos valorEntrada para obtener el valor general
        ' correspondiente a la entrada de usuario
        Dim valorEntrada As Long
        valorEntrada = 0

        Dim I As Byte
        ' Recorremos la cadena entera para sumar el valor
        ' total de sus cASCII
        For I = 1 To longitud
            valorEntrada = valorEntrada + Asc(Mid(iClave, I, 1))
        Next
        ' Dividimos el valor final resultante de la suma de
        ' sus valores ASCII entre la longitud de la cadena
        valorEntrada = valorEntrada / longitud
        ' Obtenemos un valor base que corresponde con el
        ' cdel producto entre el valor de entrada
        ' anteriormente calcula por su longitud
        Dim valorBase As Integer
        valorBase = valorEntrada * longitud
        Dim Key As String = ""
        ' Empezamos obteniento valores
        ' Obtenemos el valor hexadecimal
        Dim Valor As String
        Valor = Hex(valorBase + (123 * 100))

        Key = Key & Mid(Valor, Len(Valor) - 2, 6)
        ' Obtenemos el valor hexadecimal
        Valor = Hex(valorBase + (98 * 125))
        ' Obtenemos el valor de clave
        Key = Key & "-" & Mid(Valor, 1, 7)
        ' Obtenemos el valor hexadecimal
        Valor = Hex(valorBase + (77 * 150))
        ' Obtenemos el valor de clave
        Key = Key & "-" & Mid(Valor, Len(Valor) - 2, 6)
        ' Obtenemos el valor hexadecimal
        Valor = Hex(valorBase + (121 * 175))
        ' Obtenemos el valor de clave
        Key = Key & "-" & Mid(Valor, 1, 6)
        ' Obtenemos el valor hexadecimal
        Valor = Hex(valorBase + (55 * 200))
        ' Obtenemos el valor de clave
        Key = Key & "-" & Mid(Valor, Len(Valor) - 2, 6)
        ' Obtenemos el valor hexadecimal
        Valor = Hex(valorBase + (134 * 225))

        Return Key.Trim
    End Function


    Public Function fCheckPermisos(ByVal panel_ As Panel, ByVal menu_ As Boolean)

        Dim NegPermiso As New nPermiso

        Try
            If menu_ = False AndAlso NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else

                For Each btn As Button In panel_.Controls.OfType(Of Button)()
                    If btn.Tag <> Nothing AndAlso btn.Tag.ToString <> String.Empty Then
                        Dim dts As New ePermiso
                        dts.IdOpcion = Convert.ToInt32(btn.Tag.ToString)
                        dts.IdRol = g_IdRol

                        btn.Enabled = NegPermiso.PermisoCheck(dts)
                    End If
                Next

                For Each LnkLbl As LinkLabel In panel_.Controls.OfType(Of LinkLabel)()
                    If LnkLbl.Tag.ToString <> String.Empty Then
                        Dim dts As New ePermiso
                        dts.IdOpcion = Convert.ToInt32(LnkLbl.Tag.ToString)
                        dts.IdRol = g_IdRol

                        LnkLbl.Enabled = NegPermiso.PermisoCheck(dts)
                    End If
                Next
            End If
        Catch ex As Exception
        Finally
            If menu_ = False AndAlso NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
        Return panel_
    End Function
End Class
