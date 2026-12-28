Public Class frmTema

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Private dtTema As New DataTable
    Private mProceso As String
    Private Sub frmTema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sCargarTema()
        sMostrarTema()
        sCabecera(dgvLista)
    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        sNuevo()
        dgvLista.DataSource = Nothing

        cFunc.fCheckPermisos(PanelBotones, False)

        If g_SalirBtnOcultar Then
            btnSalir.Visible = False
        End If
    End Sub

    Private Sub sDoubleClick()
        mProceso = gc_Editar
        txtCodigo.Text = dgvLista.SelectedCells.Item(0).Value
        txtTema.Text = dgvLista.SelectedCells.Item(1).Value

        txtTema.Focus()
    End Sub

    Private Sub sMostrarTema()
        If dtTema Is Nothing Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If
        If dtTema.Rows.Count <= 0 Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If

        dgvLista.DataSource = dtTema
    End Sub

    Public Sub sCabecera(iListado As DataGridView)
        Try
            If dgvLista.DataSource Is Nothing Then
                Exit Sub
            End If
            With iListado
                .Columns("IdTema").HeaderText = "Codigo"
                .Columns("IdTema").Width = 70
                .Columns("Tema").HeaderText = "Tema"
                .Columns("Tema").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            End With
        Catch ex As Exception

        End Try
    End Sub

    '------------------------------------------------------------------------------------------
    Private Sub sNuevo()
        mProceso = gc_Nuevo
        txtCodigo.Clear()
        txtTema.Clear()
        txtTema.Focus()
    End Sub

    Private Sub sGuardar()
        Dim NegTema As New nTema
        Dim dts As New eTema
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdTema = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            dts.Tema = txtTema.Text.Trim

            Dim vFlag As Boolean
            If mProceso = gc_Nuevo Then
                vFlag = NegTema.TemaInsertar(dts)
            ElseIf mProceso = gc_Editar Then
                vFlag = NegTema.TemaActualizar(dts)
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
            sNuevo()
            dtTema = NegTema.TemaMostrar(dts)
            sMostrarTema()
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sEliminar()
        Dim NegTema As New nTema
        Dim dts As New eTema
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdTema = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            If NegTema.TemaEliminar(dts) Then
                MessageBox.Show("Eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                If dts.MsgError = "" Then
                    MessageBox.Show("Error al eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                Else
                    MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End If
            sNuevo()
            dtTema = NegTema.TemaMostrar(dts)
            sMostrarTema()
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sCargarTema()
        Dim NegTema As New nTema
        Dim dts As New eTema
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dtTema = NegTema.TemaMostrar(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    '----------------------------B O T O N E S----------------------------

    Private Sub btnRefrescar_Click(sender As Object, e As EventArgs) Handles btnRefrescar.Click
        sInitial()
        sCargarTema()
        sMostrarTema()
        sCabecera(dgvLista)
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        sNuevo()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If txtTema.Text.Trim = String.Empty Then
            MessageBox.Show("!Campo Tema Obligatorio!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtTema.Focus()
            Exit Sub
        End If
        sGuardar()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If txtCodigo.Text.Trim = String.Empty Then
            MessageBox.Show("!Debe indicar un Tema para poder eliminar!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim result As DialogResult = MessageBox.Show("¿Esta seguro que desea eliminar " & txtTema.Text.Trim & " ?", "¡ Aviso !", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            Exit Sub
        End If
        sEliminar()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    Private Sub dgvLista_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLista.CellDoubleClick
        If e.ColumnIndex >= 0 And e.RowIndex >= 0 Then
            sDoubleClick()
        End If
    End Sub

End Class