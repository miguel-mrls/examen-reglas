Imports System.Drawing.Printing
Imports System.IO

Public Class frmTemas
    Private _Negocio As New TemasNegocio()
    Private _TemasBS As New BindingSource()

    Private _registrosPorPagina As Integer = 100
    Private _paginaActual As Integer = 1
    Private _totalPaginas As Integer = 1

    Private Sub frmTemas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Iniciar()
        CbxItemsEstado()
        CbxItemsMostrar()
        ObtenerListaTemas()
    End Sub

    Private Sub Iniciar()
        TxtBuscar.Clear()
    End Sub

    Private Sub CbxItemsEstado()
        IniciarEstado(CbxEstado)

        CbxEstado.SelectedIndex = 0
    End Sub

    Private Sub CbxItemsMostrar()
        IniciarMostrar(CbxMostrar)

        CbxMostrar.SelectedIndex = 0
    End Sub


    Private Sub CalcularPaginas()
        Dim totalRegistros = _TemasBS.Count
        _totalPaginas = Math.Ceiling(totalRegistros / _registrosPorPagina)
        If _totalPaginas < 1 Then _totalPaginas = 1
        If _paginaActual > _totalPaginas Then _paginaActual = _totalPaginas

        LblTotalRegistros.Text = PaginasTotal(totalRegistros)
        LblPaginaNdeN.Text = PaginasNxN(_paginaActual, _totalPaginas)
    End Sub

    Private Sub ActualizarPagina()
        If _TemasBS.DataSource Is Nothing Then Exit Sub
        CalcularPaginas()

        Dim dv As DataView = CType(_TemasBS.List, DataView)
        Dim dtFiltrado As DataTable = dv.ToTable()
        Dim dtPagina As New DataTable

        If dtFiltrado.Rows.Count > 0 Then
            dtPagina = dtFiltrado.AsEnumerable() _
        .Skip((_paginaActual - 1) * _registrosPorPagina) _
        .Take(_registrosPorPagina) _
        .CopyToDataTable()

            DgvListado.DataSource = dtPagina
        Else
            DgvListado.DataSource = _TemasBS
        End If

        Dim cantidadPages As Integer = DgvListado.RowCount
        LblRegistroxPagina.Text = PaginasRegistros(cantidadPages)
    End Sub

    Private Sub ActualizarListado()
        Dim posSelectRow = -1
        If DgvListado.CurrentRow IsNot Nothing Then
            posSelectRow = DgvListado.CurrentRow.Index
        End If

        ObtenerListaTemas()
        _registrosPorPagina = RegistrosxPagina(CbxMostrar, _TemasBS)
        FiltrarDgv(TxtBuscar)

        If posSelectRow >= 0 AndAlso posSelectRow < DgvListado.Rows.Count Then
            DgvListado.Rows(posSelectRow).Selected = True
        End If
    End Sub

    Private Sub ObtenerListaTemas()
        Try
            Dim temasDT As DataTable = _Negocio.ListarTemas()
            _TemasBS.DataSource = temasDT

            ActualizarPagina()
            DgvListado.Columns.Clear()

            If _TemasBS.DataSource IsNot Nothing Then
                DgvListado.DataSource = Nothing
                DgvListado.Rows.Clear()
                DgvListado.DataSource = _TemasBS
                EstiloDataGridV(DgvListado)
                PersonalizarDGV(DgvListado)
            End If
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Private Sub FiltrarDgv(textBox As TextBox)
        If _TemasBS.DataSource Is Nothing Then Exit Sub

        Dim texto As String = textBox.Text.Trim().Replace("'", "''")

        Dim filterColumns As String = $"CONVERT(IdTema, 'System.String') LIKE '%{ texto }%' OR Tema LIKE '%{ texto }%'"

        Select Case CbxEstado.SelectedItem.Key
            Case "TODOS"
                If texto = String.Empty Then
                    _TemasBS.RemoveFilter()
                Else
                    _TemasBS.Filter = filterColumns
                End If
            Case "ACTIVO"
                _TemasBS.Filter = $"Estado = {EstadoActivo} AND ( { filterColumns } )"
            Case "INACTIVO"
                _TemasBS.Filter = $"Estado = {EstadoInactivo} AND ( { filterColumns } )"
        End Select

        _paginaActual = 1
        ActualizarPagina()
    End Sub

    Private Sub PersonalizarDGV(dgv As DataGridView)
        With dgv
            If .Columns.Contains("IdTema") Then
                .Columns("IdTema").HeaderText = "ID"
                .Columns("IdTema").Width = 50
            End If

            If .Columns.Contains("Tema") Then
                .Columns("Tema").HeaderText = "Tema"
                .Columns("Tema").AutoSizeMode = DataGridViewAutoSizeColumnsMode.Fill
            End If

            If .Columns.Contains("Estado") Then
                .Columns("Estado").Visible = False
            End If

            If .Columns.Contains("Estado") AndAlso Not .Columns.Contains("EstadoTexto") Then
                Dim colEstTexto As New DataGridViewTextBoxColumn()
                colEstTexto.Name = "EstadoTexto"
                colEstTexto.HeaderText = "Estado"
                colEstTexto.Width = 80
                colEstTexto.ReadOnly = True
                colEstTexto.Resizable = DataGridViewTriState.False
                .Columns.Insert(4, colEstTexto)
            End If
        End With
    End Sub

    Private Sub CbxEstado_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles CbxEstado.SelectionChangeCommitted
        FiltrarDgv(TxtBuscar)
    End Sub

    Private Sub TxtBuscar_TextChanged(sender As Object, e As EventArgs) Handles TxtBuscar.TextChanged
        If TxtBuscar.Modified Then
            FiltrarDgv(TxtBuscar)
        End If
    End Sub

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        TxtBuscar.Clear()
        FiltrarDgv(TxtBuscar)
        TxtBuscar.Focus()
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs) Handles BtnRefresh.Click
        Dim posSelectRow = -1
        If DgvListado.CurrentRow IsNot Nothing Then
            posSelectRow = DgvListado.CurrentRow.Index
        End If

        CbxMostrar.SelectedIndex = 0
        CbxEstado.SelectedIndex = 0

        TxtBuscar.Clear()
        FiltrarDgv(TxtBuscar)

        _registrosPorPagina = RegistrosxPagina(CbxMostrar, _TemasBS)
        ObtenerListaTemas()

        If posSelectRow >= 0 AndAlso posSelectRow < DgvListado.Rows.Count Then
            DgvListado.Rows(posSelectRow).Selected = True
        End If
    End Sub

    Private Sub BtnNew_Click(sender As Object, e As EventArgs) Handles BtnNew.Click
        Dim temaDB As New Temas With {
                .IdTema = 0
            }

        Dim frm As New frmTemasDatos(temaDB, "N")
        AddHandler frm.RegistroActualizado, AddressOf ActualizarListado
        frm.ShowDialog()
    End Sub

    Private Sub BtnCopy_Click(sender As Object, e As EventArgs) Handles BtnCopy.Click
        Dim temaDB As New Temas With {
                .IdTema = 0,
                .Tema = DgvListado.CurrentRow.Cells("Tema").Value.ToString()
            }
        Dim frm As New frmTemasDatos(temaDB, "N")
        AddHandler frm.RegistroActualizado, AddressOf ActualizarListado
        frm.ShowDialog()
    End Sub

    Private Sub BtnExcel_Click(sender As Object, e As EventArgs) Handles BtnExcel.Click

    End Sub



    Private Sub DgvListado_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvListado.CellClick
        Dim accion As String = ""
        DGV_ManejarAccionesClick(e, DgvListado, accion)
        If accion = "" Then Exit Sub

        'Dim ID = CInt(DgvListado.Rows(e.RowIndex).Cells("IdTema").Value)
        Dim temaDB As New Temas With {
                .IdTema = CInt(DgvListado.Rows(e.RowIndex).Cells("IdTema").Value),
                .Tema = DgvListado.Rows(e.RowIndex).Cells("Tema").Value,
                .Estado = CInt(DgvListado.Rows(e.RowIndex).Cells("Estado").Value)
            }

        Select Case accion

            Case "Ver"
                Dim frm As New frmTemasDatos(temaDB, "V")
                AddHandler frm.RegistroActualizado, AddressOf ActualizarListado
                frm.ShowDialog()

            Case "Editar"
                Dim frm As New frmTemasDatos(temaDB, "E")
                AddHandler frm.RegistroActualizado, AddressOf ActualizarListado
                frm.ShowDialog()

            Case "Eliminar"
                Dim respuesta As DialogResult = MessageBox.Show("¿Estas seguro que desea cambiar el Estado?",
                                                            "Confirmar acción",
                                                            MessageBoxButtons.YesNoCancel,
                                                            MessageBoxIcon.Warning)

                Select Case respuesta
                    Case DialogResult.Yes
                        Dim frm As New frmTemasDatos(temaDB, "E")
                        AddHandler frm.RegistroActualizado, AddressOf ActualizarListado
                        frm.ActualizarEstadoTema(temaDB)
                End Select
        End Select
    End Sub

    Private Sub DgvListado_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvListado.CellFormatting
        DGV_CellFormatting(sender, e)
    End Sub

    Private Sub DgvListado_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DgvListado.CellMouseEnter
        DGV_CellMouseEnter(sender, e, DgvListado)
    End Sub

    Private Sub DgvListado_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles DgvListado.CellMouseLeave
        DGV_CellMouseLeave(sender, e, DgvListado)
    End Sub

    Private Sub DgvListado_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DgvListado.CellMouseMove
        DGV_CellMouseMove(sender, e)
    End Sub

    Private Sub DgvListado_MouseLeave(sender As Object, e As EventArgs) Handles DgvListado.MouseLeave
        DGV_MouseLeave(sender, e, DgvListado)
    End Sub

    Private Sub DgvListado_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DgvListado.RowPostPaint
        DGV_RowPostPaint(sender, e, _paginaActual)
    End Sub



    Private Sub CbxMostrar_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles CbxMostrar.SelectionChangeCommitted
        _registrosPorPagina = RegistrosxPagina(CbxMostrar, _TemasBS)
        FiltrarDgv(TxtBuscar)
    End Sub


    Private Sub BtnFirst_Click(sender As Object, e As EventArgs) Handles BtnFirst.Click
        If _paginaActual > 1 Then
            _paginaActual = 1
            ActualizarPagina()
        End If
    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        If _paginaActual > 1 Then
            _paginaActual -= 1
            ActualizarPagina()
        End If
    End Sub

    Private Sub BtnNext_Click(sender As Object, e As EventArgs) Handles BtnNext.Click
        If _paginaActual < _totalPaginas Then
            _paginaActual += 1
            ActualizarPagina()
        End If
    End Sub

    Private Sub BtnLast_Click(sender As Object, e As EventArgs) Handles BtnLast.Click
        If _paginaActual < _totalPaginas Then
            _paginaActual = _totalPaginas
            ActualizarPagina()
        End If
    End Sub
End Class