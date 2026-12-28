Imports System.IO
Public Class frmEscuela

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Private idEscuela As Integer
    Private Sub frmEscuela_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sMostrarEscuela()
    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        txtEscuela.Clear()
        txtDireccion.Clear()
        pbxLogo.Image = Nothing
        txtEscuela.Focus()

        cFunc.fCheckPermisos(PanelBotones, False)

        If g_SalirBtnOcultar Then
            btnSalir.Visible = False
        End If
    End Sub


    Private Sub sCargarLogo()
        ofdLogo.InitialDirectory = "C:\"
        ofdLogo.Filter = "Image Files|*.jpg;*.jpeg;*.png"
        ofdLogo.RestoreDirectory = True

        If ofdLogo.ShowDialog = DialogResult.OK Then
            pbxLogo.Image = Image.FromFile(ofdLogo.FileName)
        End If
    End Sub

    Private Sub sGuardar()
        Dim NegEscuela As New nEscuela
        Dim dts As New eEscuela
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim msLogo As New MemoryStream
            If pbxLogo.Image IsNot Nothing Then
                pbxLogo.Image.Save(msLogo, pbxLogo.Image.RawFormat)
            End If

            dts.IdEscuela = idEscuela
            dts.Escuela = txtEscuela.Text.Trim
            dts.Direccion = txtDireccion.Text.Trim
            dts.Logo = msLogo.GetBuffer

            Dim vFlag As Boolean
            If idEscuela = 0 Then
                vFlag = NegEscuela.EscuelaInsertar(dts)
            Else
                vFlag = NegEscuela.EscuelaActualizar(dts)
            End If

            If vFlag = True Then
                MessageBox.Show("Guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                If dts.MsgError = "" Then
                    MessageBox.Show("Error al guardar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                Else
                    MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End If
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sMostrarEscuela()
        Dim NegEscuela As New nEscuela
        Dim dts As New eEscuela
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dts = NegEscuela.EscuelaMostrar()
            If dts Is Nothing Then
                Exit Sub
            End If
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            idEscuela = dts.IdEscuela
            txtEscuela.Text = dts.Escuela
            txtDireccion.Text = dts.Direccion
            If Not dts.Logo Is Nothing Then
                Dim ms As New MemoryStream(dts.Logo)
                If ms.Length <> 0 Then
                    pbxLogo.Image = Image.FromStream(ms)
                End If
            End If

        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub btnRefrescar_Click(sender As Object, e As EventArgs) Handles btnRefrescar.Click
        sInitial()
        sMostrarEscuela()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If txtEscuela.Text.Trim = String.Empty Then
            MessageBox.Show("!Campo Escuela Obligatorio!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtEscuela.Focus()
            Exit Sub
        End If
        sGuardar()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    Private Sub pbxLogo_DoubleClick(sender As Object, e As EventArgs) Handles pbxLogo.DoubleClick
        sCargarLogo()
    End Sub

    Private Sub pbxLogo_MouseClick(sender As Object, e As MouseEventArgs) Handles pbxLogo.MouseClick
        If e.Button = MouseButtons.Right Then
            pbxLogo.Image = Nothing
        End If
    End Sub
End Class