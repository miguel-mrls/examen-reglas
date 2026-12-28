Imports System.IO
Public Class frmEscuelaDatos
    Private _Negocio As New EscuelaNegocio()
    Private _EscuelaDB As Escuela

    Private Sub frmEscuelaDatos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Iniciar()
        DatosEnabled(False)
        ButtonEnable(False)
        ObtenerDatosEscuela()
    End Sub

    Private Sub Iniciar()
        txtEscuela.Clear()
        txtDireccion.Clear()
        pbxLogo.Image = Nothing
        txtEscuela.Focus()
    End Sub

    Private Sub DatosEnabled(flag As Boolean)
        If flag = True Then
            txtEscuela.Enabled = True
            txtDireccion.Enabled = True
            BtnLogoAdd.Enabled = True
            btnLogoRemove.Enabled = True
        Else
            txtEscuela.Enabled = False
            txtDireccion.Enabled = False
            BtnLogoAdd.Enabled = False
            btnLogoRemove.Enabled = False
        End If
    End Sub

    Private Sub ButtonEnable(flag As Boolean)
        If flag = True Then
            'btnUpdate.Enabled = True
            BtnEdit.Enabled = False
            BtnSave.Enabled = True
            BtnCancel.Enabled = True
        Else
            'btnUpdate.Enabled = False
            BtnEdit.Enabled = True
            BtnSave.Enabled = False
            BtnCancel.Enabled = False
        End If
    End Sub

    Private Sub CargarLogo()
        ofdLogo.RestoreDirectory = True

        If ofdLogo.ShowDialog = DialogResult.OK Then
            pbxLogo.Image = Image.FromFile(ofdLogo.FileName)
        End If
    End Sub

    Private Sub ObtenerDatosEscuela()
        Try
            _EscuelaDB = _Negocio.ObtenerEscuelaDatos()

            If _EscuelaDB IsNot Nothing Then
                txtEscuela.Text = _EscuelaDB.NombreEscuela
                txtDireccion.Text = _EscuelaDB.DireccionEscuela

                If _EscuelaDB.Logo IsNot Nothing Then
                    Using memStream As New MemoryStream(_EscuelaDB.Logo)
                        pbxLogo.Image = Image.FromStream(memStream)
                    End Using
                End If
            End If
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Private Sub CargarDatosEscuela()
        Try
            If _EscuelaDB IsNot Nothing Then
                txtEscuela.Text = _EscuelaDB.NombreEscuela
                txtDireccion.Text = _EscuelaDB.DireccionEscuela

                If _EscuelaDB.Logo IsNot Nothing Then
                    Using memStream As New MemoryStream(_EscuelaDB.Logo)
                        pbxLogo.Image = Image.FromStream(memStream)
                    End Using
                End If
            End If
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Private Sub GuardarDatosEscuela()
        Try
            Dim dtsEscuela As New Escuela With {
                .IdEscuela = _EscuelaDB.IdEscuela,
                .NombreEscuela = txtEscuela.Text.Trim(),
                .DireccionEscuela = txtDireccion.Text.Trim()
            }

            If pbxLogo.Image IsNot Nothing Then
                Using memStream As New MemoryStream()
                    pbxLogo.Image.Save(memStream, pbxLogo.Image.RawFormat)
                    dtsEscuela.Logo = memStream.ToArray()
                End Using
            End If

            If dtsEscuela.IdEscuela > 0 Then
                _Negocio.ActualizarEscuela(dtsEscuela)
            Else
                _Negocio.IngresarEscuela(dtsEscuela)
            End If

            _EscuelaDB = dtsEscuela
            MostrarInfo("Guardado Correctamente")

        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub



    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        Me.Close()
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs) Handles BtnRefresh.Click
        Iniciar()
        ObtenerDatosEscuela()
    End Sub

    Private Sub BtnEdit_Click(sender As Object, e As EventArgs) Handles BtnEdit.Click
        DatosEnabled(True)
        ButtonEnable(True)
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        Try
            If txtEscuela.Text.Trim = String.Empty Then
                MostrarError("!Campo Nombre Obligatorio!")
                txtEscuela.Focus()
                Exit Sub
            End If
            If txtDireccion.Text.Trim = String.Empty Then
                MostrarError("!Campo Direccion Obligatorio!")
                txtDireccion.Focus()
                Exit Sub
            End If
            GuardarDatosEscuela()
        Catch ex As Exception
            MostrarError("Error Boton Guardar: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click

    End Sub
    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        Iniciar()
        CargarDatosEscuela()
        DatosEnabled(False)
        ButtonEnable(False)
    End Sub

    Private Sub BtnLogoAdd_Click(sender As Object, e As EventArgs) Handles BtnLogoAdd.Click
        CargarLogo()
    End Sub

    Private Sub BtnLogoRemove_Click(sender As Object, e As EventArgs) Handles btnLogoRemove.Click
        pbxLogo.Image = Nothing
    End Sub


End Class