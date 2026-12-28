Public Class frmTemasDatos
    Private _Negocio As New TemasNegocio()
    Private _TemasDB As New Temas
    Private _Modo As String

    Public Sub New(temaDGV As Temas, modo As String)
        InitializeComponent()

        _TemasDB = temaDGV
        _Modo = modo
    End Sub

    Public Event RegistroActualizado()

    Private Sub FrmTemasDatos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Iniciar()

        Select Case _Modo
            Case "N"
                BtnEdit.PerformClick()
                txtIdTema.Text = _TemasDB.IdTema
                txtTema.Text = _TemasDB.Tema
                _TemasDB.Estado = EstadoActivo
                LblEstado.Text = EstadoTexto(_TemasDB.Estado)
            Case "E"
                BtnEdit.PerformClick()
            Case "V"
                BtnCancel.PerformClick()
        End Select

        ObtenerDatosTema()
    End Sub

    Private Sub Iniciar()
        txtIdTema.Clear()
        txtTema.Clear()
        LblEstado.Text = String.Empty
        txtTema.Focus()
    End Sub

    Private Sub DatosEnabled(flag As Boolean)
        If flag = True Then
            txtIdTema.Enabled = True
            txtTema.Enabled = True
            txtTema.Focus()
        Else
            txtIdTema.Enabled = False
            txtTema.Enabled = False
        End If
    End Sub

    Private Sub ButtonEnable(flag As Boolean)
        If flag = True Then
            BtnEdit.Enabled = False
            BtnSave.Enabled = True
            BtnCancel.Enabled = True
        Else
            BtnEdit.Enabled = True
            BtnSave.Enabled = False
            BtnCancel.Enabled = False
        End If
    End Sub

    Private Sub ObtenerDatosTema()
        Try
            Dim tema = _Negocio.ObtenerTemaDatos(_TemasDB.IdTema)

            If tema IsNot Nothing Then
                _TemasDB = tema

                txtIdTema.Text = _TemasDB.IdTema
                txtTema.Text = _TemasDB.Tema
                LblEstado.Text = EstadoTexto(_TemasDB.Estado)
            End If
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub


    Private Sub CargarDatosTema()
        Try
            If _TemasDB IsNot Nothing AndAlso _TemasDB.IdTema > 0 Then
                txtIdTema.Text = _TemasDB.IdTema
                txtTema.Text = _TemasDB.Tema
                LblEstado.Text = EstadoTexto(_TemasDB.Estado)
            End If
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Private Sub GuardarDatosTema()
        Try
            Dim dtsTema As New Temas With {
                .IdTema = _TemasDB.IdTema,
                .Tema = txtTema.Text.Trim()
            }

            If dtsTema.IdTema > 0 Then
                _Negocio.ActualizarTemas(dtsTema)
            Else
                _Negocio.IngresarTemas(dtsTema)
            End If

            _TemasDB.IdTema = dtsTema.IdTema
            _TemasDB.Tema = dtsTema.Tema
            MostrarInfo("Guardado Correctamente")
            RaiseEvent RegistroActualizado()

        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Public Sub ActualizarEstadoTema(temaDB As Temas)
        Try
            Dim dtsTema As New Temas With {
                .IdTema = temaDB.IdTema,
                .Estado = temaDB.Estado
            }

            _Negocio.EstadoTemas(dtsTema)

            _TemasDB.Estado = dtsTema.Estado
            MostrarInfo("Actualizado Correctamente")
            RaiseEvent RegistroActualizado()

        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub


    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        Me.Close()
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs) Handles BtnRefresh.Click
        Iniciar()
        ObtenerDatosTema()
    End Sub

    Private Sub BtnEdit_Click(sender As Object, e As EventArgs) Handles BtnEdit.Click
        DatosEnabled(True)
        ButtonEnable(True)
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        Try
            If txtTema.Text.Trim = String.Empty Then
                MostrarError("!Campo Tema Obligatorio!")
                txtTema.Focus()
                Exit Sub
            End If
            GuardarDatosTema()
            CargarDatosTema()
        Catch ex As Exception
            MostrarError("Error Boton Guardar: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        Try
            If _TemasDB.IdTema <= 0 Then
                MostrarError("!No se puede cambiar de estatus a un Tema Nuevo!")
                Exit Sub
            End If
            Dim respuesta As DialogResult = MessageBox.Show("¿Estas seguro que desea cambiar el Estado?",
                                                            "Confirmar acción",
                                                            MessageBoxButtons.YesNoCancel,
                                                            MessageBoxIcon.Warning)

            Select Case respuesta
                Case DialogResult.Yes
                    ActualizarEstadoTema(_TemasDB)
                    CargarDatosTema()
            End Select
        Catch ex As Exception
            MostrarError("Error Boton Guardar: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        Iniciar()
        CargarDatosTema()
        DatosEnabled(False)
        ButtonEnable(False)
    End Sub
End Class