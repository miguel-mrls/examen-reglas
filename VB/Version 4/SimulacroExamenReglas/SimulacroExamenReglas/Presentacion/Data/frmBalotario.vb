Public Class frmBalotario

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Private dtBalotario As New DataTable
    Private Sub frmBalotario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sListarCategorias()
        cbxFiltro.SelectedIndex = 0
    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        cbxItems.Visible = False
        cbxItems.DataSource = Nothing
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

            With cbxItems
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
            Dim dt_aux As New DataTable
            dt_aux = dtBalotario.Copy
            Dim dv As DataView = dt_aux.DefaultView

            dv.RowFilter = "IdCategoria = " & cbxItems.SelectedValue
            dgvLista.DataSource = dv
            sCabecera(dgvLista)
            lblTotal.Text = "TOTAL : " & dgvLista.RowCount
        Catch ex As Exception
        End Try
    End Sub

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
            Dim dt_aux As New DataTable
            dt_aux = dtBalotario.Copy
            Dim dv As DataView = dt_aux.DefaultView

            Select Case cbxFiltro.SelectedIndex
                Case 1
                    dv.RowFilter = "IdCategoria = " & cbxItems.SelectedValue & " AND Pregunta LIKE '%" & txtPregunta.Text.Trim & "%'"
                Case Else
                    dv.RowFilter = "Pregunta LIKE '%" & txtPregunta.Text.Trim & "%'"
            End Select
            dgvLista.DataSource = dv
            sCabecera(dgvLista)
            lblTotal.Text = "TOTAL : " & dgvLista.RowCount
        Catch ex As Exception
        End Try
    End Sub

    Private Sub sMostrarBalotario()
        Dim NegBalotario As New nBalotario
        Dim dts As New eBalotario
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Select Case cbxFiltro.SelectedIndex
                Case 0
                    dts.Filtro = 0
                Case 1
                    dts.Filtro = 1
                Case Else
                    dts.Filtro = 2
            End Select

            lblTotal.Text = "TOTAL : 0"

            dtBalotario = NegBalotario.BalotarioMostrar(dts)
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
        Dim vTema As Integer
        Dim vPreg As Integer
        Dim vAlter As Integer

        Try
            If dgvLista.DataSource Is Nothing Then
                Exit Sub
            End If
            If (dgvLista.Width + 22) >= (60 + 80 + 100 + 300 + (150 * 4) + 50) Then
                If iListado.DisplayedRowCount(False) < iListado.RowCount Then
                    vMitad = ((dgvLista.Width - 22) - 60 - 80 - 50) / 2
                Else
                    vMitad = (dgvLista.Width - 60 - 80 - 50) / 2
                End If
                vTema = vMitad / 3
                vPreg = vMitad - vTema
                vAlter = vMitad / 4
            Else
                vTema = 100
                vPreg = 300
                vAlter = 150
            End If

            With iListado
                .Columns("IdBalotario").HeaderText = "Codigo"
                .Columns("IdBalotario").Width = 60
                .Columns("Materia").HeaderText = "Materia"
                .Columns("Materia").Width = 80
                If .Columns.Contains("IdCategoria") Then
                    .Columns("IdCategoria").HeaderText = "Id_Categoria"
                    .Columns("IdCategoria").Visible = False
                End If
                .Columns("Tema").HeaderText = "Tema"
                .Columns("Tema").Width = vTema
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

    Private Sub sNuevo()
        Dim frmdatos As New frmBalotarioDatos

        frmdatos.mProceso = gc_Nuevo
        AddHandler frmdatos.EventCerrar, AddressOf btnEventCerrarDatos_Click
        frmdatos.ShowDialog()
    End Sub

    Private Sub sModificar()
        Try
            Dim frmdatos As New frmBalotarioDatos

            frmdatos.mProceso = gc_Editar
            frmdatos.txtCodigo.Text = dgvLista.SelectedCells.Item(0).Value
            AddHandler frmdatos.EventCerrar, AddressOf btnEventCerrarDatos_Click
            frmdatos.ShowDialog()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btnEventCerrarDatos_Click(sender As Object, e As EventArgs)
        dgvLista.Focus()
    End Sub

    '------------------------------------------------------------------------------------------

    Private Sub btnRefrescar_Click(sender As Object, e As EventArgs) Handles btnRefrescar.Click
        If cbxFiltro.SelectedIndex = 0 Then
            sMostrarBalotario()
            txtPregunta.Clear()
        Else
            cbxFiltro.SelectedIndex = 0
        End If
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        sNuevo()
    End Sub

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If dgvLista.RowCount > 0 Then
            sModificar()
        End If
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    Private Sub cbxFiltro_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxFiltro.SelectedIndexChanged
        If cbxFiltro.SelectedIndex >= 0 Then
            sMostrarBalotario()
            txtPregunta.Clear()
        End If
        If cbxFiltro.SelectedIndex = 1 Then
            If cbxItems.SelectedIndex = 0 Then
                sFiltrarCategoria()
            Else
                cbxItems.SelectedIndex = 0
            End If
            cbxItems.Visible = True
        Else
            cbxItems.Visible = False
        End If
    End Sub

    Private Sub cbxItems_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxItems.SelectedIndexChanged
        If cbxFiltro.SelectedIndex >= 0 Then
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