Public Class frmRol

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Private dtRol As New DataTable
    Private mProceso As String
    Private mBtnCancelar As Boolean
    Private Sub frmRol_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sCargarRol()
        sMostrarRol()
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
        txtRol.Text = dgvLista.SelectedCells.Item(1).Value
        If g_Nivel < dgvLista.SelectedCells.Item(2).Value Then
            nudNivel.Minimum = g_Nivel
        Else
            nudNivel.Minimum = dgvLista.SelectedCells.Item(2).Value
        End If
        nudNivel.Value = dgvLista.SelectedCells.Item(2).Value

        txtRol.Focus()
    End Sub

    Private Sub sMostrarRol()
        If dtRol Is Nothing Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If
        If dtRol.Rows.Count <= 0 Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If

        dgvLista.DataSource = dtRol
    End Sub

    Public Sub sCabecera(iListado As DataGridView)
        Try
            If dgvLista.DataSource Is Nothing Then
                Exit Sub
            End If
            With iListado
                .Columns("IdRol").HeaderText = "Codigo"
                .Columns("IdRol").Width = 70
                .Columns("Rol").HeaderText = "Rol"
                .Columns("Rol").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                .Columns("Nivel").HeaderText = "Nivel"
                .Columns("Nivel").Width = 70
            End With
        Catch ex As Exception

        End Try
    End Sub

    Private Function fPermisosNuevo()
        Dim frmdatos As New frmPermiso

        frmdatos.mProceso = gc_Nuevo
        frmdatos.mRol = txtRol.Text.Trim
        AddHandler frmdatos.EventCerrar, AddressOf btnEventCerrarDatos_Click
        frmdatos.ShowDialog()
        Return frmdatos.ListPerm
    End Function

    Private Function fPermisosModificar()
        Dim frmdatos As New frmPermiso

        frmdatos.mProceso = gc_Editar
        frmdatos.mIdRol = txtCodigo.Text.Trim
        frmdatos.mRol = txtRol.Text.Trim
        AddHandler frmdatos.EventCerrar, AddressOf btnEventCerrarDatos_Click
        frmdatos.ShowDialog()
        Return frmdatos.ListPerm
    End Function

    Private Sub sPermisosModificar()
        Try
            Dim frmdatos As New frmPermiso

            frmdatos.mProceso = gc_EditarDirecto
            frmdatos.mIdRol = dgvLista.SelectedCells.Item(0).Value
            frmdatos.mRol = dgvLista.SelectedCells.Item(1).Value
            AddHandler frmdatos.EventCerrar, AddressOf btnEventCerrarDatos_Click
            frmdatos.ShowDialog()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btnEventCerrarDatos_Click(sender As Object, e As EventArgs)
        dgvLista.Focus()
        mBtnCancelar = True
    End Sub

    '------------------------------------------------------------------------------------------
    Private Sub sNuevo()
        mProceso = gc_Nuevo
        txtCodigo.Clear()
        txtRol.Clear()
        nudNivel.Minimum = g_Nivel
        nudNivel.Value = g_Nivel
        txtRol.Focus()
    End Sub

    Private Sub sGuardar()
        Dim NegRol As New nRol
        Dim dts As New eRol
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdRol = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            dts.Rol = txtRol.Text.Trim
            dts.Nivel = nudNivel.Value

            Dim vFlag As Boolean
            Dim ListPerm As New List(Of ePermiso)
            mBtnCancelar = False
            If mProceso = gc_Nuevo Then
                ListPerm = fPermisosNuevo()
                If mBtnCancelar = True Then
                    Exit Sub
                End If
                vFlag = NegRol.RolInsertar(dts, ListPerm)
            ElseIf mProceso = gc_Editar Then
                ListPerm = fPermisosModificar()
                If mBtnCancelar = True Then
                    Exit Sub
                End If
                vFlag = NegRol.RolActualizar(dts, ListPerm)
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
            dtRol = NegRol.RolMostrar(dts)
            sMostrarRol()
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sEliminar()
        Dim NegRol As New nRol
        Dim dts As New eRol
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdRol = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            If NegRol.RolEliminar(dts) Then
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
            dtRol = NegRol.RolMostrar(dts)
            sMostrarRol()
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sCargarRol()
        Dim NegRol As New nRol
        Dim dts As New eRol
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dts.Nivel = g_Nivel
            dtRol = NegRol.RolMostrar(dts)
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
        sCargarRol()
        sMostrarRol()
        sCabecera(dgvLista)
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        sNuevo()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If txtRol.Text.Trim = String.Empty Then
            MessageBox.Show("!Campo Rol Obligatorio!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtRol.Focus()
            Exit Sub
        End If
        sGuardar()
    End Sub

    Private Sub btnPermisos_Click(sender As Object, e As EventArgs) Handles btnPermisos.Click
        If dgvLista.RowCount > 0 Then
            sPermisosModificar()
        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If txtCodigo.Text.Trim = String.Empty Then
            MessageBox.Show("!Debe indicar un Rol para poder eliminar!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim result As DialogResult = MessageBox.Show("¿Esta seguro que desea eliminar " & txtRol.Text.Trim & " ?", "¡ Aviso !", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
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