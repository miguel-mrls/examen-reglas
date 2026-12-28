Public Class frmCategoria

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Private dtCategoria As New DataTable
    Private mProceso As String

    Private Sub frmCategoria_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sLitarGrupos()
        sMostrarCategoria()
        cbxGrupo.SelectedIndex = 0
        sCabecera(dgvLista)
    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        sNuevo()
        dgvLista.DataSource = Nothing
        cbxGrupo.Items.Clear()

        cFunc.fCheckPermisos(PanelBotones, False)

        If g_SalirBtnOcultar Then
            btnSalir.Visible = False
        End If
    End Sub

    Private Sub sLitarGrupos()
        Dim NegCategoria As New nCategoria
        Dim dts As New eCategoria

        cbxGrupo.Items.Clear()

        Dim item1 As New lListItems("0", "Todos")
        With cbxGrupo
            .Items.Add(item1)
            .DisplayMember = "Text"
            .ValueMember = "Value"
        End With

        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim dtGrupos As New DataTable
            dtGrupos = NegCategoria.GrupoListar(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dtGrupos Is Nothing Then
                Exit Sub
            End If
            If dtGrupos.Rows.Count <= 0 Then
                Exit Sub
            End If
            For Each rdr As DataRow In dtGrupos.Rows
                Dim vText As String = "Grupo: " & rdr("Grupo").ToString
                Dim item2 As New lListItems(rdr("Grupo").ToString, vText)
                cbxGrupo.Items.Add(item2)
            Next
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sDoubleClick()
        sNuevo()
        mProceso = gc_Editar
        Try
            txtCodigo.Text = dgvLista.SelectedCells.Item(0).Value
            nudGrupo.Value = dgvLista.SelectedCells.Item(1).Value
            txtCategoria.Text = dgvLista.SelectedCells.Item(2).Value
            txtDescripcion.Text = dgvLista.SelectedCells.Item(3).Value
            chbxGlobal.Checked = dgvLista.SelectedCells.Item(4).Value
            nudGlobal.Value = Convert.ToInt32(dgvLista.SelectedCells.Item(5).Value)
            nudEspecifico.Value = Convert.ToInt32(dgvLista.SelectedCells.Item(6).Value)
        Catch ex As Exception
        End Try

        txtCategoria.Focus()
    End Sub

    Private Sub sFiltrarCategoria()
        If dtCategoria Is Nothing Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If
        If dtCategoria.Rows.Count <= 0 Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If

        Try
            Dim dt_aux As New DataTable
            dt_aux = dtCategoria.Copy
            Dim dv As DataView = dt_aux.DefaultView

            Dim selectedItem As lListItems = DirectCast(cbxGrupo.SelectedItem, lListItems)
            Select Case cbxGrupo.SelectedIndex
                Case 0
                    dv.RowFilter = "Grupo <> 0"
                    dgvLista.DataSource = dv
                Case Else
                    dv.RowFilter = "Grupo = " & selectedItem.Value
                    dgvLista.DataSource = dv
            End Select
        Catch ex As Exception
        End Try
    End Sub

    Public Sub sCabecera(iListado As DataGridView)
        Try
            If dgvLista.DataSource Is Nothing Then
                Exit Sub
            End If
            With iListado
                .Columns("IdCategoria").HeaderText = "Codigo"
                .Columns("IdCategoria").Width = 60
                .Columns("Grupo").HeaderText = "Grupo"
                .Columns("Grupo").Width = 50
                .Columns("Categoria").HeaderText = "Categoria"
                .Columns("Categoria").Width = 120
                .Columns("Descripcion").HeaderText = "Descripcion"
                .Columns("Descripcion").Width = 200
                .Columns("CatGlobal").HeaderText = "Cat.Global"
                .Columns("CatGlobal").Width = 40
                .Columns("Global_").HeaderText = "Global"
                .Columns("Global_").Width = 70
                .Columns("Especifica").HeaderText = "Especifico"
                .Columns("Especifica").Width = 70
            End With
        Catch ex As Exception

        End Try
    End Sub

    '------------------------------------------------------------------------------------------
    Private Sub sNuevo()
        mProceso = gc_Nuevo
        txtCodigo.Clear()
        nudGrupo.Value = nudGrupo.Minimum
        txtCategoria.Clear()
        txtDescripcion.Clear()
        chbxGlobal.Checked = False
        nudGlobal.Value = nudGlobal.Minimum
        nudEspecifico.Value = nudEspecifico.Minimum
        nudGrupo.Focus()
    End Sub

    Private Sub sGuardar()
        Dim NegCategoria As New nCategoria
        Dim dts As New eCategoria
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdCategoria = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            dts.Grupo = nudGrupo.Value
            dts.Categoria = txtCategoria.Text.Trim
            dts.Descripcion = txtDescripcion.Text.Trim
            dts.CatGlobal = chbxGlobal.Checked
            dts.Global_ = nudGlobal.Value
            dts.Especifica = nudEspecifico.Value

            Dim vFlag As Boolean
            If mProceso = gc_Nuevo Then
                vFlag = NegCategoria.CategoriaInsertar(dts)
            ElseIf mProceso = gc_Editar Then
                vFlag = NegCategoria.CategoriaActualizar(dts)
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
            dtCategoria = NegCategoria.CategoriaMostrar(dts)
            sFiltrarCategoria()
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sEliminar()
        Dim NegCategoria As New nCategoria
        Dim dts As New eCategoria
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdCategoria = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            If NegCategoria.CategoriaEliminar(dts) Then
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
            dtCategoria = NegCategoria.CategoriaMostrar(dts)
            sFiltrarCategoria()
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sMostrarCategoria()
        Dim NegCategoria As New nCategoria
        Dim dts As New eCategoria
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dtCategoria = NegCategoria.CategoriaMostrar(dts)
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
    Private Sub cbxGrupo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxGrupo.SelectedIndexChanged
        If cbxGrupo.SelectedIndex >= 0 Then
            sFiltrarCategoria()
        End If
    End Sub

    Private Sub btnRefrescar_Click(sender As Object, e As EventArgs) Handles btnRefrescar.Click
        sInitial()
        sLitarGrupos()
        sMostrarCategoria()
        cbxGrupo.SelectedIndex = 0
        sCabecera(dgvLista)
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        sNuevo()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If txtCategoria.Text.Trim = String.Empty Then
            MessageBox.Show("!Campo Categoria Obligatorio!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtCategoria.Focus()
            Exit Sub
        End If
        If nudGlobal.Value = 0 And nudEspecifico.Value = 0 Then
            MessageBox.Show("!Debe indicar cantidad de preguntas para esta categoria!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        sGuardar()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If txtCodigo.Text.Trim = String.Empty Then
            MessageBox.Show("!Debe indicar una Categoria para poder eliminar!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim result As DialogResult = MessageBox.Show("¿Esta seguro que desea eliminar " & txtCategoria.Text.Trim & " ?", "¡ Aviso !", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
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

    Private Sub chbxGlobal_CheckedChanged(sender As Object, e As EventArgs) Handles chbxGlobal.CheckedChanged
        If chbxGlobal.Checked = True Then
            nudGlobal.Enabled = False
            nudGlobal.Value = nudGlobal.Minimum
        Else
            nudGlobal.Enabled = True
        End If
    End Sub
End Class