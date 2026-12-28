Imports System.IO
Imports System.Text.RegularExpressions
Public Class frmConexionDB

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Public mVentDirect As Boolean

    Private mProvider_ As String = "Provider="
    Private mDataSource_ As String = "Data Source="

    Private Sub frmConexionDB_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If g_IdUsuario > 0 Then
            cFunc.fCheckPermisos(panelFondo, mVentDirect)
        End If

        btnReset.PerformClick()
        'txtCadenaConexion.Text = NegConex.ConexionObtenerCadena
        txtCadenaConexion.Text = NegConex.ConexionObtenerCadenaJson
        sDesconcatenarCadena()
        sAjustarPosiciones()
    End Sub

    Private Sub sDesconcatenarCadena()
        If txtCadenaConexion.Text.Trim <> String.Empty AndAlso txtCadenaConexion.Text.Trim <> gc_SinConexion Then
            Dim cadena As String = txtCadenaConexion.Text.Trim

            ' Patrones de expresiones regulares para extraer la información deseada
            Dim providerPattern As String = mProvider_ & "(.*?);"
            Dim dataSourcePattern As String = mDataSource_ & """(.*?)"""

            ' Extraer el nombre del proveedor
            Dim providerMatch As Match = Regex.Match(cadena, providerPattern)
            Dim provider As String = providerMatch.Groups(1).Value

            ' Extraer la ruta del archivo y el nombre del archivo con su extensión
            Dim dataSourceMatch As Match = Regex.Match(cadena, dataSourcePattern)
            Dim dataSource As String = dataSourceMatch.Groups(1).Value

            txtProvider.Text = provider
            txtDataSource.Text = Path.GetDirectoryName(dataSource)
            txtDataBase.Text = Path.GetFileName(dataSource) 'archivo Con Extension
        End If
    End Sub

    Private Sub sAjustarPosiciones()
        Dim vPosCadenas As Integer = (panelFondo.Width / 2) - (txtCadenaConexion.Width / 2)
        txtCadenaConexion.Location = New Size(vPosCadenas, txtCadenaConexion.Location.Y)

        Dim vBntGenerar As Integer = (panelFondo.Width / 2) - 20 - btnGenerar.Width
        btnGenerar.Location = New Size(vBntGenerar, btnGenerar.Location.Y)

        Dim vBntEstab As Integer = (panelFondo.Width / 2) + 20
        btnEstablecer.Location = New Size(vBntEstab, btnEstablecer.Location.Y)

        Dim vPosProv As Integer = ((panelFondo.Width / 2) - (txtProvider.Width / 2))
        txtProvider.Location = New Size(vPosProv, txtProvider.Location.Y)
        txtDataSource.Location = New Size(vPosProv, txtDataSource.Location.Y)
        txtDataBase.Location = New Size(vPosProv, txtDataBase.Location.Y)

        Dim vPosReset As Integer = vPosProv + txtProvider.Width + 30
        btnReset.Location = New Size(vPosReset, btnReset.Location.Y)
        btnArchivo.Location = New Size(vPosReset, btnArchivo.Location.Y)
        lklblIr.Location = New Size(vPosReset - 25, lklblIr.Location.Y)

        lblProvider.Location = New Size(vPosCadenas, lblProvider.Location.Y)
        lblDataSource.Location = New Size(vPosCadenas, lblDataSource.Location.Y)
        lblDB.Location = New Size(vPosCadenas, lblDB.Location.Y)
    End Sub

    Private Sub panelFondo_Resize(sender As Object, e As EventArgs) Handles panelFondo.Resize
        sAjustarPosiciones()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtProvider.Text = gc_Provider
        txtCadenaConexion.Clear()
        txtCadenaConexion.Text = gc_SinConexion
        txtDataSource.Clear()
        txtDataBase.Clear()
    End Sub

    Private Sub btnArchivo_Click(sender As Object, e As EventArgs) Handles btnArchivo.Click

        ofdCarpeta.Title = "Selecciona Base de Datos"
        ofdCarpeta.Filter = "Base de datos de Microsoft Access (*.mdb;*.accdb)|*.accdb"
        ofdCarpeta.FileName = "DATABASE"
        ofdCarpeta.RestoreDirectory = True

        If ofdCarpeta.ShowDialog = DialogResult.OK Then
            Dim vRuta As String = ofdCarpeta.FileName
            txtDataSource.Text = Path.GetDirectoryName(vRuta)
            txtDataBase.Text = Path.GetFileName(vRuta)
        End If
    End Sub

    Private Sub btnGenerar_Click(sender As Object, e As EventArgs) Handles btnGenerar.Click
        Dim vDataBase As String = Path.Combine(txtDataSource.Text.Trim, txtDataBase.Text.Trim)

        If txtDataBase.Text = String.Empty Then
            MessageBox.Show("Debe indicar la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If File.Exists(vDataBase) = False Then
            MessageBox.Show("No se encontró el archivo en la ruta origen indicada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        txtCadenaConexion.Text = mProvider_ & txtProvider.Text.Trim & ";" & mDataSource_ & Chr(34) & vDataBase & Chr(34)
    End Sub

    Private Sub btnEstablecer_Click(sender As Object, e As EventArgs) Handles btnEstablecer.Click
        If txtDataBase.Text = String.Empty Or txtCadenaConexion.Text = gc_SinConexion Then
            MessageBox.Show("Formato de Cadena de Conexion Incorrecta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If NegConex.ConexionGuardarCadenaJson(txtCadenaConexion.Text.Trim) Then
            If g_Usuario <> String.Empty Then
                MessageBox.Show("Se actualizó correctamente la Base de Datos, se debe reiniciar el programa.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Application.Exit()
            Else
                MessageBox.Show("Cadena de Conexion guardada", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            Me.Close()
        Else
            MessageBox.Show("Hubo un error al guardar la Cadena de Conexion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub lklblIr_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lklblIr.LinkClicked
        Dim vRutaCarpeta As String = txtDataSource.Text.Trim
        Dim vRutaArchivo As String = Path.Combine(vRutaCarpeta, txtDataBase.Text.Trim)

        Try
            If Directory.Exists(vRutaCarpeta) Then
                Process.Start("explorer.exe", $"/select,""{vRutaArchivo}""")
            Else
                MessageBox.Show("La carpeta no existe.", "Carpeta no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al redireccionar a la carpeta indicada: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class