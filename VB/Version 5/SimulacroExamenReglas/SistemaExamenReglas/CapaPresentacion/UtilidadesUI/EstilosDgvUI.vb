Imports System.Security.Policy

Module EstilosDgvUI

    Public Sub EstiloDataGridV(dgv As DataGridView)

        With dgv
            'Agregar Columnas
            If Not .Columns.Contains("Nro") Then
                Dim colNro As New DataGridViewTextBoxColumn()
                colNro.Name = "Nro"
                colNro.HeaderText = "N°"
                colNro.Width = 50
                colNro.Resizable = DataGridViewTriState.False
                colNro.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                colNro.ReadOnly = True
                dgv.Columns.Insert(0, colNro)
            End If

            If Not .Columns.Contains("Ver") Then
                Dim colVer As New DataGridViewImageColumn()
                colVer.Name = "Ver"
                colVer.HeaderText = ""
                colVer.Width = 40
                colVer.Resizable = DataGridViewTriState.False
                colVer.Image = My.Resources.FileNew
                colVer.ImageLayout = DataGridViewImageCellLayout.Zoom
                colVer.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns.Add(colVer)
            End If

            If Not .Columns.Contains("Editar") Then
                Dim colEdit As New DataGridViewImageColumn()
                colEdit.Name = "Editar"
                colEdit.HeaderText = ""
                colEdit.Width = 40
                colEdit.Resizable = DataGridViewTriState.False
                'colEdit.Image = My.Resources.editar
                colEdit.ImageLayout = DataGridViewImageCellLayout.Zoom
                colEdit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns.Add(colEdit)
            End If

            If Not .Columns.Contains("Eliminar") Then
                Dim colDel As New DataGridViewImageColumn()
                colDel.Name = "Eliminar"
                colDel.HeaderText = ""
                colDel.Width = 40
                colDel.Resizable = DataGridViewTriState.False
                'colDel.Image = My.Resources.eliminar
                colDel.ImageLayout = DataGridViewImageCellLayout.Zoom
                colDel.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgv.Columns.Add(colDel)
            End If




            .EnableHeadersVisualStyles = False
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .RowHeadersVisible = False
            .AllowUserToResizeRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .ReadOnly = True

            '--- Alturas
            '.RowTemplate.Height = 40
            .ColumnHeadersHeight = 45
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            '--- Colores estilo web como tu referencia
            '.BackgroundColor = Color.White
            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(144, 204, 255)
            .DefaultCellStyle.SelectionForeColor = Color.Black

            '--- Encabezados
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 175, 255)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = dgv.ColumnHeadersDefaultCellStyle.BackColor
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = dgv.ColumnHeadersDefaultCellStyle.ForeColor

            '--- Filas
            .DefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Regular)

            'Quitar indicador azul de columna
            .RowHeadersVisible = False

            .CurrentCell = Nothing


            .Columns("Nro").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns("Ver").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns("Editar").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .Columns("Eliminar").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        End With

        If dgv Is Nothing Then Exit Sub
        If dgv.Rows.Count = 0 Then Exit Sub
        dgv.ClearSelection()
        dgv.CurrentCell = dgv.Rows(0).Cells(0)
    End Sub

    Public Function PaginasTotal(total As Integer) As String
        Return $"Total Registro: { total }"
    End Function

    Public Function PaginasRegistros(registPagina As Integer) As String
        Return $"{ registPagina } Registros por pagina"
    End Function

    Public Function PaginasNxN(actualPage As Integer, totalPage As Integer) As String
        Return $"Página { actualPage } de { totalPage } Paginas"
    End Function

    Public Function RegistrosxPagina(cbxMostrar As ComboBox, bs As BindingSource) As Integer
        Dim regPorPage As Integer
        If cbxMostrar.SelectedItem.key = "AUTO" Then
            regPorPage = If(bs.Count > 0, bs.Count, 100)
        Else
            regPorPage = CInt(cbxMostrar.SelectedItem.key)
        End If

        Return regPorPage
    End Function




    Public Sub DGV_ManejarAccionesClick(e As DataGridViewCellEventArgs, dgvList As DataGridView,
                                        ByRef accion As String)

        accion = ""

        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim colName = dgvList.Columns(e.ColumnIndex).Name

        If Not (colName = "Ver" OrElse colName = "Editar" OrElse colName = "Eliminar") Then
            Exit Sub
        End If

        accion = colName
    End Sub

    Public Sub DGV_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        Dim dgv = DirectCast(sender, DataGridView)

        If dgv.Columns(e.ColumnIndex).Name = "Ver" OrElse
           dgv.Columns(e.ColumnIndex).Name = "Editar" OrElse
           dgv.Columns(e.ColumnIndex).Name = "Eliminar" Then

            e.CellStyle.BackColor = Color.FromArgb(153, 204, 255)   'el azul de tu referencia
            e.CellStyle.SelectionBackColor = Color.FromArgb(153, 204, 255)
            e.CellStyle.SelectionForeColor = Color.White
        End If

        If dgv.Columns(e.ColumnIndex).Name = "Nro" Then
            e.CellStyle.BackColor = Color.FromArgb(153, 204, 255)
            e.CellStyle.SelectionBackColor = Color.FromArgb(153, 204, 255)
            e.CellStyle.SelectionForeColor = Color.White
            e.CellStyle.Font = New Font(e.CellStyle.Font, FontStyle.Bold)
        End If

        If dgv.Columns(e.ColumnIndex).Name = "EstadoTexto" Then
            For Each row As DataGridViewRow In dgv.Rows
                row.Cells("EstadoTexto").Value = EstadoTexto(CInt(row.Cells("Estado").Value))
            Next
        End If
    End Sub

    Public Sub DGV_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs, dgvList As DataGridView)
        If e.RowIndex >= 0 Then
            dgvList.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)
        End If
    End Sub

    Public Sub DGV_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs, dgvList As DataGridView)
        If e.RowIndex >= 0 Then
            dgvList.Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.White
        End If
    End Sub

    Public Sub DGV_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs)
        Dim dgv = CType(sender, DataGridView)

        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim colName = dgv.Columns(e.ColumnIndex).Name
            If colName = "Ver" OrElse colName = "Editar" OrElse colName = "Eliminar" Then
                dgv.Cursor = Cursors.Hand
            Else
                dgv.Cursor = Cursors.Default
            End If
        End If
    End Sub

    Public Sub DGV_MouseLeave(sender As Object, e As EventArgs, dgvList As DataGridView)
        dgvList.Cursor = Cursors.Default
    End Sub

    Public Sub DGV_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs, pagina As Integer)
        If e.RowIndex >= 0 Then
            Dim dgv = DirectCast(sender, DataGridView)
            dgv.Rows(e.RowIndex).Cells("Nro").Value = (e.RowIndex + 1).ToString()
        End If
    End Sub


End Module
