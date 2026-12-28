Public Class frmOrden

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Private dtBalotario As New DataTable

    Private Sub frmOrden_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sListarCategorias()
        sMostrarBalotario()
        sFiltrarCategoria()

    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        cbxCategoria.DataSource = Nothing
        dgvLista.DataSource = Nothing
        txtPregunta.Clear()
        lblTotal.Text = ""

        cFunc.fCheckPermisos(PanelBotones, False)

        If g_SalirBtnOcultar Then
            btnSalir.Visible = False
        End If
    End Sub

    Private Sub sListarCategorias()
        Dim NegCategoria As New nCategoria
        Dim dts As New eCategoria
        Dim dtCategoria As New DataTable
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dtCategoria = NegCategoria.CategoriaListar(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dtCategoria Is Nothing Then
                Exit Sub
            End If
            If dtCategoria.Rows.Count <= 0 Then
                Exit Sub
            End If

            With cbxCategoria
                .DataSource = dtCategoria
                .DisplayMember = "Categoria"
                .ValueMember = "IdCategoria"
            End With
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sFiltrarCategoria()
        lblTotal.Text = "TOTAL : 0"
        If dtBalotario Is Nothing Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If
        If dtBalotario.Rows.Count <= 0 Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If

        Try
            Dim dv As DataView = fDataView()

            dv.RowFilter = "IdCategoria = " & cbxCategoria.SelectedValue
            dgvLista.DataSource = dv
            sCabecera(dgvLista)
            lblTotal.Text = "TOTAL : " & dgvLista.RowCount
        Catch ex As Exception
        End Try
    End Sub

    Private Function fDataView()
        Dim dt_aux As New DataTable
        dt_aux = dtBalotario.Copy
        dt_aux.DefaultView.Sort = "IdCategoria ASC, Orden ASC"
        Return dt_aux.DefaultView
    End Function

    Private Sub sBuscarPregunta()
        lblTotal.Text = "TOTAL : 0"
        If dtBalotario Is Nothing Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If
        If dtBalotario.Rows.Count <= 0 Then
            dgvLista.DataSource = Nothing
            Exit Sub
        End If

        Try
            Dim dv As DataView = fDataView()
            dv.RowFilter = "IdCategoria = " & cbxCategoria.SelectedValue & " AND Pregunta LIKE '%" & txtPregunta.Text.Trim & "%'"

            dgvLista.DataSource = dv
            sCabecera(dgvLista)
            lblTotal.Text = "TOTAL : " & dgvLista.RowCount
        Catch ex As Exception
        End Try
    End Sub

    Private Sub sReOrdenar()
        Try
            Dim dv As DataView = fDataView()
            dv.RowFilter = "IdCategoria = " & cbxCategoria.SelectedValue

            Dim i As Integer
            For Each drvFila As DataRowView In dv
                i += 1
                Dim vIdClase As Integer = Convert.ToInt32(drvFila("IdClase").ToString())
                Dim filaEncontrada As DataRow = dtBalotario.AsEnumerable().FirstOrDefault(Function(row) row("IdClase") = vIdClase)
                If filaEncontrada IsNot Nothing Then
                    filaEncontrada("Orden") = i
                End If
            Next

            sActualizarDGV()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub sActualizarDGV()
        For Each dgvfila As DataGridViewRow In dgvLista.Rows
            Dim vIdClase As Integer = Convert.ToInt32(dgvfila.Cells("IdClase").Value.ToString())
            Dim filaEncontrada As DataRow = dtBalotario.AsEnumerable().FirstOrDefault(Function(row) row("IdClase") = vIdClase)
            If filaEncontrada IsNot Nothing Then
                dgvfila.Cells("Orden").Value = filaEncontrada("Orden")
            End If
        Next
        dgvLista.Sort(dgvLista.Columns("IdCategoria"), System.ComponentModel.ListSortDirection.Ascending)
        dgvLista.Sort(dgvLista.Columns("Orden"), System.ComponentModel.ListSortDirection.Ascending)
    End Sub

    Private Sub sNuevoOrden()
        Try
            Dim vNumActual As Integer = dgvLista.SelectedCells.Item(1).Value
            Dim vNumNuevo As Integer

            Dim dv As DataView = fDataView()
            dv.RowFilter = "IdCategoria = " & cbxCategoria.SelectedValue

            Dim Orden As New frmNumOrden
            Orden.txtActual.Text = vNumActual
            Orden.mMaximo = dv.Count
            If Orden.ShowDialog = DialogResult.OK Then
                vNumNuevo = Orden.ObtenerNumeroDeOrden()

                For Each drvFila As DataRowView In dv
                    Dim vIdClase As Integer = Convert.ToInt32(drvFila("IdClase").ToString())
                    Dim filaEncontrada As DataRow = dtBalotario.AsEnumerable().FirstOrDefault(Function(row) row("IdClase") = vIdClase)
                    If filaEncontrada IsNot Nothing Then
                        If vNumNuevo > vNumActual Then
                            If filaEncontrada("Orden") <= vNumNuevo And filaEncontrada("Orden") > vNumActual Then
                                filaEncontrada("Orden") -= 1
                            ElseIf filaEncontrada("Orden") = vNumActual Then
                                filaEncontrada("Orden") = vNumNuevo
                            End If
                        ElseIf vNumNuevo < vNumActual Then
                            If filaEncontrada("Orden") >= vNumNuevo And filaEncontrada("Orden") < vNumActual Then
                                filaEncontrada("Orden") += 1
                            ElseIf filaEncontrada("Orden") = vNumActual Then
                                filaEncontrada("Orden") = vNumNuevo
                            End If
                        End If
                    End If
                Next

                sActualizarDGV()
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub sActualizarOrden()
        Dim NegClase As New nClase
        Dim dts As New eBalotario
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim dv As DataView = fDataView()
            dv.RowFilter = "IdCategoria = " & cbxCategoria.SelectedValue

            If NegClase.BalotarioActualizarOrdenxCategoria(dts, dv) Then
                MessageBox.Show("Actualizado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                If dts.MsgError = "" Then
                    MessageBox.Show("Error al actualizar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    Private Sub btnNuevoOrden_Click(sender As Object, e As EventArgs)
        dgvLista.Focus()
    End Sub

    Private Sub sMostrarBalotario()
        Dim NegClase As New nClase
        Dim dts As New eBalotario
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            lblTotal.Text = "TOTAL : 0"

            dtBalotario = NegClase.BalotarioxOrdenMostrar(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dtBalotario Is Nothing Then
                dgvLista.DataSource = Nothing
                Exit Sub
            End If
            If dtBalotario.Rows.Count <= 0 Then
                dgvLista.DataSource = Nothing
                Exit Sub
            End If

            dgvLista.DataSource = dtBalotario
            sCabecera(dgvLista)
            lblTotal.Text = "TOTAL : " & dgvLista.RowCount
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Public Sub sCabecera(iListado As DataGridView)
        Dim vMitad As Integer
        Dim vPreg As Integer
        Dim vAlter As Integer

        Try
            If dgvLista.DataSource Is Nothing Then
                Exit Sub
            End If
            If (dgvLista.Width + 22) >= (60 + 60 + 300 + (150 * 4) + 50) Then
                If iListado.DisplayedRowCount(False) < iListado.RowCount Then
                    vMitad = ((dgvLista.Width - 22) - 60 - 60 - 50) / 2
                Else
                    vMitad = (dgvLista.Width - 60 - 60 - 50) / 2
                End If
                vPreg = vMitad - (vMitad / 3)
                vAlter = (vMitad + (vMitad / 3)) / 4
            Else
                vPreg = 300
                vAlter = 150
            End If

            With iListado
                .Columns("IdClase").HeaderText = "IdClase"
                .Columns("IdClase").Visible = False
                .Columns("Orden").HeaderText = "Orden"
                .Columns("Orden").Width = 60
                .Columns("IdBalotario").HeaderText = "Codigo"
                .Columns("IdBalotario").Width = 60
                If .Columns.Contains("IdCategoria") Then
                    .Columns("IdCategoria").HeaderText = "IdCategoria"
                    .Columns("IdCategoria").Visible = False
                End If
                .Columns("Pregunta").HeaderText = "Pregunta"
                .Columns("Pregunta").Width = vPreg
                .Columns("AlternativaA").HeaderText = "Alternativa A"
                .Columns("AlternativaA").Width = vAlter
                .Columns("AlternativaB").HeaderText = "Alternativa B"
                .Columns("AlternativaB").Width = vAlter
                .Columns("AlternativaC").HeaderText = "Alternativa C"
                .Columns("AlternativaC").Width = vAlter
                .Columns("AlternativaD").HeaderText = "Alternativa D"
                .Columns("AlternativaD").Width = vAlter
                .Columns("Respuesta").HeaderText = "Resp."
                .Columns("Respuesta").Width = 50
            End With
        Catch ex As Exception

        End Try
    End Sub

    '------------------------------------------------------------------------------------------

    Private Sub btnRefrescar_Click(sender As Object, e As EventArgs) Handles btnRefrescar.Click
        sInitial()
        sListarCategorias()
        sMostrarBalotario()
        sFiltrarCategoria()
        txtPregunta.Clear()
    End Sub

    Private Sub btnReordenar_Click(sender As Object, e As EventArgs) Handles btnReordenar.Click
        If dgvLista.RowCount > 0 Then
            sReOrdenar()
        End If
    End Sub

    Private Sub btnNumOrden_Click(sender As Object, e As EventArgs) Handles btnNumOrden.Click
        If dgvLista.RowCount > 0 Then
            sNuevoOrden()
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        sActualizarOrden()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    Private Sub cbxCategoria_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxCategoria.SelectedIndexChanged
        If cbxCategoria.SelectedIndex >= 0 Then
            sFiltrarCategoria()
            txtPregunta.Clear()
        End If
    End Sub

    Private Sub txtPregunta_TextChanged(sender As Object, e As EventArgs) Handles txtPregunta.TextChanged
        sBuscarPregunta()
    End Sub

    Private Sub dgvLista_Resize(sender As Object, e As EventArgs) Handles dgvLista.Resize
        sCabecera(dgvLista)
    End Sub


End Class