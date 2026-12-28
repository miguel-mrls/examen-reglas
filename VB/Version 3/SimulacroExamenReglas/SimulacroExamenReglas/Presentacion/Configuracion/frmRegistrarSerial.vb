Public Class frmRegistrarSerial

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Public mVentDirect As Boolean

    Private _Crypt As New dCryptography
    Private Sub frmRegistrarSerial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        Try
            Dim nombrePC As String = Environment.MachineName
            Dim cpuSerialNumber As String = cFunc.GetCPUSerialNumber()
            Dim hddSerialNumber As String = cFunc.GetHardDriveSerialNumber()
            Dim macAddress As String = cFunc.GetMACAddress()

            txtPropietario.Text = nombrePC
            txtIDPropietario.Text = _Crypt.GetUniqueId(cpuSerialNumber & hddSerialNumber)
            txtIDSistema.Text = macAddress

            lblMensaje.Text = "Para obtener el código de activación contactarse con Support del Software: " &
                              My.Application.Info.Copyright & " - " & My.Settings.SupportEmail & " - " & My.Application.Info.CompanyName
            txtSerial.Text = NegConex.ConexionObtenerSerial
            txtSerial.Focus()
            If txtSerial.Text = String.Empty Then
                Dim vFecString As String = NegConex.ConexionObtenerFechaInst
                If vFecString <> String.Empty Then
                    Dim vFecInst As Date = Date.Parse(vFecString)
                    If DateTime.Now.Date <= vFecInst.AddDays(My.Settings.DiasDemo) Then
                        Dim diasDiferencia As Integer = DateDiff(DateInterval.Day, DateTime.Now.Date, vFecInst.AddDays(My.Settings.DiasDemo))

                        If diasDiferencia > 0 Then
                            lblRestantes.Text = "Dias restantes: " & diasDiferencia
                        End If
                    End If
                End If
            Else

                If cFunc.GetSerial(txtIDPropietario.Text & txtIDSistema.Text) = txtSerial.Text.Trim Then
                    lblRestantes.Visible = False
                    'If g_IdUsuario = 0 Then
                    '    btnActivar.Enabled = False
                    'End If
                Else
                    MessageBox.Show("Serial incorrecto, comuníquese con el Support.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Dim vFecString As String = NegConex.ConexionObtenerFechaInst
                    If vFecString <> String.Empty Then
                        Dim vFecInst As Date = Date.Parse(vFecString)
                        If DateTime.Now.Date <= vFecInst.AddDays(My.Settings.DiasDemo) Then
                            Dim diasDiferencia As Integer = DateDiff(DateInterval.Day, DateTime.Now.Date, vFecInst.AddDays(My.Settings.DiasDemo))

                            If diasDiferencia > 0 Then
                                lblRestantes.Text = "Dias restantes: " & diasDiferencia
                            End If
                        End If
                    End If
                End If


            End If
        Catch ex As Exception
            MessageBox.Show("Error : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub sInitial()
        'Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        txtPropietario.Clear()
        txtIDPropietario.Clear()
        txtIDSistema.Clear()
        txtSerial.Clear()

        If g_IdUsuario > 0 Then
            cFunc.fCheckPermisos(PanelBotones, mVentDirect)
        End If

        If g_SalirBtnOcultar Then
            btnSalir.Visible = False
        End If
    End Sub

    Private Sub sCompararSerial()
        Try
            If cFunc.GetSerial(txtIDPropietario.Text & txtIDSistema.Text) = txtSerial.Text.Trim Then
                sGuardarSerial()
            Else
                My.Settings.NumSerial = False
                My.Settings.Save()
                'If g_IdUsuario <> 0 Then
                sGuardarSerial()
                'End If
                MessageBox.Show("Serial incorrecto, comuníquese con el Support.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtSerial.Clear()
            End If
        Catch ex As Exception
            My.Settings.NumSerial = False
            My.Settings.Save()
            MessageBox.Show("Error : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub sGuardarSerial()
        If NegConex.ConexionGuardarSerial(txtSerial.Text.Trim) Then
            My.Settings.NumSerial = True
            My.Settings.Save()
            lblRestantes.Visible = True
            MessageBox.Show("Serial registrado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            btnSalir.PerformClick()
        Else
            My.Settings.NumSerial = False
            My.Settings.Save()
            MessageBox.Show("Hubo un error al guardar el Serial, intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnActivar_Click(sender As Object, e As EventArgs) Handles btnActivar.Click
        If txtSerial.Text = String.Empty Then
            MessageBox.Show("Ingrese Serial", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If txtSerial.Text <> String.Empty Then
            If NegConex.ConexionObtenerSerial = txtSerial.Text.Trim Then
                MessageBox.Show("No hubo modificación", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        End If

        sCompararSerial()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub
End Class