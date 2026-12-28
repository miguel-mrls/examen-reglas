Public Class frmUsuario

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Private dtUsuario As New DataTable
    Private mProceso As String

    Private Sub frmUsuario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sListarRol()
        If cbxRol.DataSource Is Nothing Then
            Me.Close()
            Exit Sub
        End If
        sMostrarUsuario()
        sReporteUsuario()
        sCabecera(dgvLista)
    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        sNuevo()
        dgvLista.DataSource = Nothing
        cbxRol.DataSource = Nothing

        cFunc.fCheckPermisos(PanelBotones, False)

        If g_SalirBtnOcultar Then
            btnSalir.Visible = False
        End If
    End Sub

    Private Sub sListarRol()
        Dim NegRol As New nRol
        Dim dts As New eRol
        Dim dtRol As New DataTable
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dts.Nivel = g_Nivel
            dtRol = NegRol.RolMostrarxNivel(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If dtRol Is Nothing Then
                cbxRol.DataSource = Nothing
                MessageBox.Show("No se encontro Roles, favor de agregar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dtRol.Rows.Count <= 0 Then
                cbxRol.DataSource = Nothing
                MessageBox.Show("No se encontro Roles, favor de agregar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            With cbxRol
                .DataSource = dtRol
                .DisplayMember = "Rol"
                .ValueMember = "IdRol"
                .SelectedIndex = 0
            End With
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sPermisosModificar()
        Try
            Dim frmdatos As New frmPermiso

            frmdatos.mProceso = gc_EditarDirecto
            frmdatos.mVentDirect = True
            frmdatos.mIdRol = cbxRol.SelectedValue
            frmdatos.mRol = cbxRol.Text
            AddHandler frmdatos.EventCerrar, AddressOf btnEventCerrarDatos_Click
            frmdatos.ShowDialog()
        Catch ex As Exception
        End Try
    End Sub
    Private Sub btnEventCerrarDatos_Click(sender As Object, e As EventArgs)
        dgvLista.Focus()
        'mBtnCancelar = True
    End Sub


    Private Sub sDoubleClick()
        sNuevo()
        mProceso = gc_Editar
        Try
            txtCodigo.Text = dgvLista.SelectedCells.Item(0).Value
            txtUsuario.Text = dgvLista.SelectedCells.Item(1).Value
            cbxRol.SelectedValue = dgvLista.SelectedCells.Item(2).Value
            txtUsuario.ReadOnly = True
            chbxActualizar.Checked = False
            chbxActualizar.Enabled = True
            btnPermisos.Visible = True
        Catch ex As Exception
        End Try
        txtUsuario.Focus()
    End Sub

    Private Sub sReporteUsuario()
        If dtUsuario Is Nothing Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If
        If dtUsuario.Rows.Count <= 0 Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If
        dgvLista.DataSource = dtUsuario
    End Sub

    Public Sub sCabecera(iListado As DataGridView)
        Try
            If dgvLista.DataSource Is Nothing Then
                Exit Sub
            End If
            With iListado
                .Columns("IdUsuario").HeaderText = "Codigo"
                .Columns("IdUsuario").Width = 70
                .Columns("Usuario").HeaderText = "Usuario"
                .Columns("Usuario").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                .Columns("IdRol").HeaderText = "IdRol"
                .Columns("IdRol").Visible = False
                .Columns("Rol").HeaderText = "Rol"
                .Columns("Rol").Width = 180
            End With
        Catch ex As Exception

        End Try
    End Sub

    '------------------------------------------------------------------------------------------
    Private Sub sNuevo()
        mProceso = gc_Nuevo
        txtCodigo.Clear()
        txtUsuario.Clear()
        txtUsuario.ReadOnly = False
        chbxActualizar.Checked = True
        chbxActualizar.Enabled = False
        txtPassword.Clear()
        txtConfirmar.Clear()
        If cbxRol.DataSource IsNot Nothing AndAlso cbxRol.SelectedIndex >= 0 Then
            cbxRol.SelectedIndex = 0
        End If
        btnPermisos.Visible = False
    End Sub

    Private Sub sGuardar()
        Dim NegUsuario As New nUsuario
        Dim dts As New eUsuario

        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdUsuario = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            dts.Usuario = txtUsuario.Text.Trim
            If chbxActualizar.Checked Then
                dts.Contraseña = txtPassword.Text.Trim
            End If
            If cbxRol.SelectedValue >= 0 Then
                dts.IdRol = cbxRol.SelectedValue
            End If

            Dim vFlag As Boolean
            If mProceso = gc_Nuevo Then
                vFlag = NegUsuario.UsuarioInsertar(dts)
            ElseIf mProceso = gc_Editar Then
                vFlag = NegUsuario.UsuarioActualizar(dts)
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
            dts.Nivel = g_Nivel
            dtUsuario = NegUsuario.UsuarioMostrar(dts)
            sReporteUsuario()
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sEliminar()
        Dim NegUsuario As New nUsuario
        Dim dts As New eUsuario
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdUsuario = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            If NegUsuario.UsuarioEliminar(dts) Then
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
            dts.Nivel = g_Nivel
            dtUsuario = NegUsuario.UsuarioMostrar(dts)
            sReporteUsuario()
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sMostrarUsuario()
        Dim NegUsuario As New nUsuario
        Dim dts As New eUsuario
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            dts.Nivel = g_Nivel
            dtUsuario = NegUsuario.UsuarioMostrar(dts)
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
        sMostrarUsuario()
        sReporteUsuario()
        sCabecera(dgvLista)
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        sNuevo()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If txtUsuario.Text.Trim = String.Empty Then
            MessageBox.Show("!Campo Categoria Obligatorio!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtUsuario.Focus()
            Exit Sub
        End If
        If chbxActualizar.Checked Then
            If txtPassword.Text.Trim = String.Empty Or txtConfirmar.Text.Trim = String.Empty Then
                MessageBox.Show("!Debe escribir y confirmar una contraseña!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPassword.Clear()
                txtConfirmar.Clear()
                txtPassword.Focus()
                Exit Sub
            End If
            If txtPassword.Text.Trim <> txtConfirmar.Text.Trim Then
                MessageBox.Show("!Contraseña no coincide!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPassword.Clear()
                txtConfirmar.Clear()
                txtPassword.Focus()
                Exit Sub
            End If
        End If

        sGuardar()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If txtCodigo.Text.Trim = String.Empty Then
            MessageBox.Show("!Debe indicar una Usuario para poder eliminar!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim result As DialogResult = MessageBox.Show("¿Esta seguro que desea eliminar " & txtUsuario.Text.Trim & " ?", "¡ Aviso !", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            Exit Sub
        End If
        sEliminar()
    End Sub

    Private Sub btnPermisos_Click(sender As Object, e As EventArgs) Handles btnPermisos.Click
        sPermisosModificar()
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