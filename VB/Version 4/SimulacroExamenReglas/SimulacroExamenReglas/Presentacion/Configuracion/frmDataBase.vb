Imports System.IO
Imports System.Text.RegularExpressions
Public Class frmDataBase

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Private mProvider_ As String = "Provider="
    Private mDataSource_ As String = "Data Source="

    Private mCadenaConexionNueva As String
    Private mProviderOriginal As String
    Private mRutaOriginal As String
    Private mDB_Original As String
    Private Sub frmActualizarDB_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cFunc.fCheckPermisos(pnlActualizar, False)
        cFunc.fCheckPermisos(pnlDescargar, False)
        sDesconcatenarCadena()
        If mRutaOriginal = String.Empty Or mDB_Original = String.Empty Then
            Me.Close()
            Exit Sub
        End If
        txtDataBase.Clear()
    End Sub

    Private Sub sDesconcatenarCadena()
        'Dim vCadenaCnxn_Original As String = NegConex.ConexionObtenerCadena
        Dim vCadenaCnxn_Original As String = NegConex.ConexionObtenerCadenaJson
        If vCadenaCnxn_Original <> String.Empty AndAlso vCadenaCnxn_Original <> gc_SinConexion Then

            ' Patrones de expresiones regulares para extraer la información deseada
            Dim providerPattern As String = mProvider_ & "(.*?);"
            Dim dataSourcePattern As String = mDataSource_ & """(.*?)"""

            ' Extraer el nombre del proveedor
            Dim providerMatch As Match = Regex.Match(vCadenaCnxn_Original, providerPattern)
            mProviderOriginal = providerMatch.Groups(1).Value

            ' Extraer la ruta del archivo y el nombre del archivo con su extensión
            Dim dataSourceMatch As Match = Regex.Match(vCadenaCnxn_Original, dataSourcePattern)
            Dim dataSource As String = dataSourceMatch.Groups(1).Value

            mRutaOriginal = Path.GetDirectoryName(dataSource)
            mDB_Original = Path.GetFileName(dataSource) 'archivo Con Extension
        Else
            MessageBox.Show("Error para obtener la cadena de Conexion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub sAjustarPosiciones()
        Dim vBntActualizar As Integer = (pnlActualizar.Width / 2) - (btnActualizar.Width / 2)
        btnActualizar.Location = New Size(vBntActualizar, btnActualizar.Location.Y)

        Dim vPosTxtActualizar As Integer = ((pnlActualizar.Width / 2) - (txtRutaFuente.Width / 2))
        txtRutaFuente.Location = New Size(vPosTxtActualizar, txtRutaFuente.Location.Y)
        txtDataBase.Location = New Size(vPosTxtActualizar, txtDataBase.Location.Y)

        Dim vbtnArchivo As Integer = vPosTxtActualizar + txtRutaFuente.Width + 15
        btnArchivo.Location = New Size(vbtnArchivo, btnArchivo.Location.Y)

        Dim vPoslblActualizar As Integer = vPosTxtActualizar - 40
        lblRutaOrigen.Location = New Size(vPoslblActualizar - lblRutaOrigen.Width, lblRutaOrigen.Location.Y)
        lblDB.Location = New Size(vPoslblActualizar - lblDB.Width, lblDB.Location.Y)


        Dim vBntDescargar As Integer = (pnlDescargar.Width / 2) - (btnDescargar.Width / 2)
        btnDescargar.Location = New Size(vBntDescargar, btnDescargar.Location.Y)

        Dim vPosTxtDescargar As Integer = ((pnlDescargar.Width / 2) - (txtRutaDestino.Width / 2))
        txtRutaDestino.Location = New Size(vPosTxtDescargar, txtRutaDestino.Location.Y)

        Dim vbtnCarpeta As Integer = vPosTxtDescargar + txtRutaDestino.Width + 15
        btnCarpeta.Location = New Size(vbtnCarpeta, btnCarpeta.Location.Y)

        Dim vPoslblDescargar As Integer = vPosTxtDescargar - 40
        lblRutaDestino.Location = New Size(vPoslblDescargar - lblRutaDestino.Width, lblRutaDestino.Location.Y)
    End Sub

    Private Sub panelFondo_Resize(sender As Object, e As EventArgs) Handles panelFondo.Resize
        sAjustarPosiciones()
    End Sub

    Private Sub btnArchivo_Click(sender As Object, e As EventArgs) Handles btnArchivo.Click
        ofdUpload.Title = "Selecciona Base de Datos"
        ofdUpload.Filter = "Base de datos de Microsoft Access (*.mdb;*.accdb)|*.accdb"
        ofdUpload.FileName = "DATABASE"

        ofdUpload.RestoreDirectory = True

        If ofdUpload.ShowDialog = DialogResult.OK Then
            Dim vRuta As String = ofdUpload.FileName
            txtRutaFuente.Text = Path.GetDirectoryName(vRuta)
            txtDataBase.Text = Path.GetFileName(vRuta)
        End If
    End Sub

    Private Sub btnCarpeta_Click(sender As Object, e As EventArgs) Handles btnCarpeta.Click
        fbdDowload.Description = "Selecciona una carpeta"
        fbdDowload.RootFolder = Environment.SpecialFolder.MyComputer

        If fbdDowload.ShowDialog() = DialogResult.OK Then
            txtRutaDestino.Text = fbdDowload.SelectedPath
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        Dim vConf As DialogResult = MessageBox.Show("El archivo debe contener la misma estructura definida para la DB, si no podría generar errores. ¿Deseas continuar?", "Confirmar Actualización", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If vConf = DialogResult.No Then
            Exit Sub
        End If

        If txtDataBase.Text = String.Empty Then
            MessageBox.Show("Debe indicar un archivo para actualizar la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtRutaFuente.Focus()
            Exit Sub
        End If

        Dim vOrigen As String = Path.Combine(txtRutaFuente.Text.Trim, txtDataBase.Text.Trim)
        Dim vDataBase As String = Path.Combine(mRutaOriginal, txtDataBase.Text.Trim)

        Dim vActCadena As Boolean = False
        Dim vVerificarCopia As Boolean = False

        Try
            If File.Exists(vOrigen) = False Then
                MessageBox.Show("No se encontró el archivo en la ruta origen indicada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If File.Exists(Path.Combine(mRutaOriginal, mDB_Original)) = False Then
                MessageBox.Show("No se encontró la Base de Datos, actualice Cadena de Conexión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If File.Exists(vDataBase) = False Then
                File.Copy(vOrigen, vDataBase)
                vActCadena = True
            Else
                ' Pregunta al usuario si desea reemplazar el archivo existente
                Dim resultado As DialogResult = MessageBox.Show("El nombre del archivo ya existe en la cadena de conexion. ¿Deseas reemplazarlo?", "Confirmar reemplazo", MessageBoxButtons.YesNoCancel)

                If resultado = DialogResult.Yes Then
                    ' Reemplaza el archivo existente
                    File.Copy(vOrigen, vDataBase, True)

                ElseIf resultado = DialogResult.No Then

                    Dim nombreArchivo = Path.GetFileNameWithoutExtension(vOrigen)
                    Dim extension = Path.GetExtension(vOrigen)
                    Dim directorioDestino = Path.GetDirectoryName(vDataBase)

                    Dim contador As Integer = 1
                    Dim nombreUnico As String

                    ' Encuentra un nombre de archivo único con el formato "Nombre (n).ext"
                    Do
                        nombreUnico = $"{nombreArchivo} ({contador}){extension}"
                        vDataBase = Path.Combine(directorioDestino, nombreUnico)
                        contador += 1
                    Loop While File.Exists(vDataBase)

                    File.Copy(vOrigen, vDataBase)
                    vActCadena = True
                Else
                    Exit Sub
                End If
            End If

            ' Verifica si la copia se realizó con éxito
            If File.Exists(vDataBase) Then
                vVerificarCopia = True
            Else
                vVerificarCopia = False
            End If
        Catch ex As Exception
            MessageBox.Show("Error al descargar el archivo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        If vVerificarCopia = False Then
            MessageBox.Show("Error al copiar la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If vActCadena = True Then
            mCadenaConexionNueva = mProvider_ & mProviderOriginal & ";" & mDataSource_ & Chr(34) & vDataBase & Chr(34)

            'If NegConex.ConexionGuardarCadena(mCadenaConexionNueva) = False Then
            If NegConex.ConexionGuardarCadenaJson(mCadenaConexionNueva) = False Then
                MessageBox.Show("Hubo un error al actualizar la Cadena de Conexion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        End If

        MessageBox.Show("Se actualizó correctamente la Base de Datos, se debe reiniciar el programa.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Application.Exit()
    End Sub

    Private Sub btnDescargar_Click(sender As Object, e As EventArgs) Handles btnDescargar.Click
        If txtRutaDestino.Text = String.Empty Then
            MessageBox.Show("Debe indicar una ruta para descargar la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtRutaDestino.Focus()
            Exit Sub
        End If
        Try
            Dim vDataBase As String = Path.Combine(mRutaOriginal, mDB_Original)
            Dim vDestino As String = Path.Combine(txtRutaDestino.Text.Trim, mDB_Original)

            If Directory.Exists(txtRutaDestino.Text.Trim) = False Then
                MessageBox.Show("La ruta destino indicada no existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If File.Exists(vDataBase) = False Then
                MessageBox.Show("No se encontró la Base de Datos, actualice Cadena de Conexión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If File.Exists(vDestino) = False Then
                File.Copy(vDataBase, vDestino)
            Else
                ' Pregunta al usuario si desea reemplazar el archivo existente
                Dim resultado As DialogResult = MessageBox.Show("El nombre del archivo ya existe en la ruta destino. ¿Deseas reemplazarlo?", "Confirmar reemplazo", MessageBoxButtons.YesNoCancel)

                If resultado = DialogResult.Yes Then
                    ' Reemplaza el archivo existente
                    File.Copy(vDataBase, vDestino, True)

                ElseIf resultado = DialogResult.No Then

                    Dim nombreArchivo = Path.GetFileNameWithoutExtension(vDataBase)
                    Dim extension = Path.GetExtension(vDataBase)
                    Dim directorioDestino = Path.GetDirectoryName(vDestino)

                    Dim contador As Integer = 1
                    Dim nombreUnico As String

                    ' Encuentra un nombre de archivo único con el formato "Nombre (n).ext"
                    Do
                        nombreUnico = $"{nombreArchivo} ({contador}){extension}"
                        vDestino = Path.Combine(directorioDestino, nombreUnico)
                        contador += 1
                    Loop While File.Exists(vDestino)

                    File.Copy(vDataBase, vDestino)
                Else
                    Exit Sub
                End If
            End If

            If Directory.Exists(txtRutaDestino.Text.Trim) Then
                Process.Start("explorer.exe", $"/select,""{vDestino}""")
            Else
                MessageBox.Show("La carpeta no existe.", "Carpeta no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al descargar el archivo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        txtRutaDestino.Clear()
    End Sub
End Class