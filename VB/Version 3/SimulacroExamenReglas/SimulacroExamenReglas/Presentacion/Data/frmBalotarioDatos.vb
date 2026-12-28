Imports System.IO
Public Class frmBalotarioDatos

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales

    Public mProceso As String
    Private mCerrarbtn As Boolean = False

    Public Event EventCerrar(ByVal sender As Object, ByVal e As EventArgs)

    Public Sub New()
        InitializeComponent()
        RaiseEvent EventCerrar(Nothing, Nothing)
    End Sub

    Private Sub frmBalotarioDatos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sListarTema()
        If cbxTema.DataSource Is Nothing Then
            Me.Close()
            Exit Sub
        End If
        sListarCategoria()
        If mProceso = gc_Editar Then
            sMostrarBalotarioDatos()
        Else
            txtCodigo.Clear()
        End If
    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        panelCategoria.Controls.Clear()
        sNuevo()
        cbxTema.DataSource = Nothing

        cFunc.fCheckPermisos(PanelBotones, False)
    End Sub

    Private Sub sCargarLogo(iSender)
        ofdImagen.InitialDirectory = "C:\"
        ofdImagen.Filter = "Image Files|*.jpg;*.jpeg;*.png"
        ofdImagen.RestoreDirectory = True

        If ofdImagen.ShowDialog = DialogResult.OK Then
            iSender.Image = Image.FromFile(ofdImagen.FileName)
        End If
    End Sub

    Private Sub sListarTema()
        Dim NegTema As New nTema
        Dim dts As New eTema
        Dim dtTema As New DataTable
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

            If dtTema Is Nothing Then
                cbxTema.DataSource = Nothing
                MessageBox.Show("No se encontro Temas, favor de agregar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dtTema.Rows.Count <= 0 Then
                cbxTema.DataSource = Nothing
                MessageBox.Show("No se encontro Temas, favor de agregar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            With cbxTema
                .DataSource = dtTema
                .DisplayMember = "Tema"
                .ValueMember = "IdTema"
                .SelectedIndex = -1
            End With
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sListarCategoria()
        Dim NegCategoria As New nCategoria
        Dim dts As New eCategoria
        Dim dtCategoria As New DataTable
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
            If dtCategoria Is Nothing Then
                Exit Sub
            End If
            If dtCategoria.Rows.Count <= 0 Then
                Exit Sub
            End If

            Dim numGrupo As New Integer
            For Each rdr As DataRow In dtCategoria.Rows
                Dim chbx As CheckBox = New CheckBox
                Dim lbl As Label = New Label

                If numGrupo = 0 Or numGrupo <> Convert.ToInt32(rdr("Grupo").ToString) Then
                    lbl.Name = rdr("Grupo").ToString
                    lbl.Text = "Grupo: ( " & rdr("Grupo").ToString & " )"
                    lbl.Font = New Font("Cambria", 11, FontStyle.Bold)
                    panelCategoria.Controls.Add(lbl)

                    numGrupo = Convert.ToInt32(rdr("Grupo").ToString)
                End If

                chbx.Name = rdr("IdCategoria").ToString
                chbx.Text = rdr("Categoria").ToString
                chbx.Font = New Font("Cambria", 11)
                chbx.AutoSize = True

                panelCategoria.Controls.Add(chbx)
            Next
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sLimpliarCheckbox()
        For Each panelCateg As Control In panelCategoria.Controls
            If TypeOf panelCateg Is CheckBox Then
                Dim chbx As CheckBox = panelCateg
                If chbx.Checked = True Then
                    chbx.Checked = gc_False
                End If
            End If
        Next
    End Sub


    '------------------------------------------------------------------------------------------
    Private Sub sNuevo()
        'mProceso = gc_Nuevo

        'txtCodigo.Clear()
        cbxMateria.SelectedIndex = 0
        If cbxTema.DataSource IsNot Nothing AndAlso cbxTema.SelectedIndex >= 0 Then
            cbxTema.SelectedIndex = -1
        End If
        cbxRespuesta.SelectedIndex = 0
        txtPregunta.Clear()
        txtFundamento.Clear()

        chbxAleatoria.Checked = True
        txtAlter_A.Clear()
        txtAlter_B.Clear()
        txtAlter_C.Clear()
        txtAlter_D.Clear()

        pbxPregunta.Image = Nothing
        pbxAlter_A.Image = Nothing
        pbxAlter_B.Image = Nothing
        pbxAlter_C.Image = Nothing
        pbxAlter_D.Image = Nothing

        txtPregunta.Focus()
    End Sub

    Private Sub sGuardar()
        Dim NegBalotario As New nBalotario
        Dim dts As New eBalotario
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim msLogo As New MemoryStream
            If pbxPregunta.Image IsNot Nothing Then
                pbxPregunta.Image.Save(msLogo, pbxPregunta.Image.RawFormat)
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdBalotario = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            If cbxTema.SelectedValue >= 0 Then
                dts.IdTema = cbxTema.SelectedValue
            End If
            dts.Materia = cbxMateria.SelectedItem
            dts.Pregunta = txtPregunta.Text.Trim
            dts.Respuesta = cbxRespuesta.SelectedItem
            dts.Fundamento = txtFundamento.Text.Trim
            dts.Imagen = msLogo.GetBuffer
            dts.Alt_Aleatorio = chbxAleatoria.Checked

            Dim ListAlter As New List(Of eAlternativa)
            Dim ListClase As New List(Of eClase)
            For x = 0 To 3
                Dim dts_Alt As New eAlternativa
                Dim msLogo_Alt As New MemoryStream

                Select Case x
                    Case 0
                        dts_Alt.Letra = "A"
                        dts_Alt.Alternativa = txtAlter_A.Text.Trim
                        If pbxAlter_A.Image IsNot Nothing Then
                            pbxAlter_A.Image.Save(msLogo_Alt, pbxAlter_A.Image.RawFormat)
                        End If
                    Case 1
                        dts_Alt.Letra = "B"
                        dts_Alt.Alternativa = txtAlter_B.Text.Trim
                        If pbxAlter_B.Image IsNot Nothing Then
                            pbxAlter_B.Image.Save(msLogo_Alt, pbxAlter_B.Image.RawFormat)
                        End If
                    Case 2
                        dts_Alt.Letra = "C"
                        dts_Alt.Alternativa = txtAlter_C.Text.Trim
                        If pbxAlter_C.Image IsNot Nothing Then
                            pbxAlter_C.Image.Save(msLogo_Alt, pbxAlter_C.Image.RawFormat)
                        End If
                    Case 3
                        dts_Alt.Letra = "D"
                        dts_Alt.Alternativa = txtAlter_D.Text.Trim
                        If pbxAlter_D.Image IsNot Nothing Then
                            pbxAlter_D.Image.Save(msLogo_Alt, pbxAlter_D.Image.RawFormat)
                        End If
                End Select
                dts_Alt.Imagen_Alt = msLogo_Alt.GetBuffer

                ListAlter.Add(dts_Alt)
            Next

            For Each panelCateg As Control In panelCategoria.Controls
                If TypeOf panelCateg Is CheckBox Then
                    Dim chbx As CheckBox = panelCateg
                    Dim dts_Cla As New eClase

                    dts_Cla.IdCategoria = chbx.Name.ToString
                    dts_Cla.Activo = chbx.Checked
                    ListClase.Add(dts_Cla)
                End If
            Next

            Dim vFlag As Boolean
            If mProceso = gc_Nuevo Then
                vFlag = NegBalotario.BalotarioInsertar(dts, ListAlter, ListClase)
            ElseIf mProceso = gc_Editar Then
                vFlag = NegBalotario.BalotarioActualizar(dts, ListAlter, ListClase)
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
            If mProceso = gc_Nuevo Then
                sNuevo()
                sLimpliarCheckbox()
            End If

            mCerrarbtn = True
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sEliminar()
        Dim NegBalotario As New nBalotario
        Dim dts As New eBalotario
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If txtCodigo.Text.Trim <> String.Empty Then
                dts.IdBalotario = Convert.ToInt32(txtCodigo.Text.Trim)
            End If
            If NegBalotario.BalotarioEliminar(dts) Then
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

            mCerrarbtn = True
            btnCerrar.PerformClick()
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sMostrarBalotarioDatos()
        Dim NegBalotario As New nBalotario
        Dim dts As New eBalotario
        Dim dtBalotario As New DataTable

        Dim NegClase As New nClase
        Dim dtClase As New DataTable
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dts.IdBalotario = txtCodigo.Text.Trim

            dtBalotario = NegBalotario.BalotarioDatosMostrar(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dtBalotario Is Nothing Then
                Exit Sub
            End If
            If dtBalotario.Rows.Count <= 0 Then
                Exit Sub
            End If

            Dim vIsFirstRow As Boolean = True

            For Each rdr In dtBalotario.Rows
                Dim vImagen As Byte()

                If vIsFirstRow Then
                    cbxMateria.SelectedItem = rdr("Materia").ToString
                    If rdr("IdTema").ToString <> String.Empty Then
                        cbxTema.SelectedValue = rdr("IdTema").ToString
                    End If
                    txtPregunta.Text = rdr("Pregunta").ToString
                    cbxRespuesta.SelectedItem = rdr("Respuesta").ToString
                    txtFundamento.Text = rdr("Fundamento").ToString
                    If Not IsDBNull(rdr("Imagen")) Then
                        vImagen = rdr("Imagen")
                        If vImagen.Length <> 0 Then
                            Dim ms As New MemoryStream(vImagen)
                            pbxPregunta.Image = Image.FromStream(ms)
                        End If
                    End If
                    chbxAleatoria.Checked = rdr("Alt_Aleatorio").ToString

                    vIsFirstRow = False
                End If

                Select Case rdr("Letra").ToString
                    Case "A"
                        txtAlter_A.Text = rdr("Alternativa").ToString
                        If Not IsDBNull(rdr("Imagen_Alt")) Then
                            vImagen = rdr("Imagen_Alt")
                            If vImagen.Length <> 0 Then
                                Dim ms As New MemoryStream(vImagen)
                                pbxAlter_A.Image = Image.FromStream(ms)
                            End If
                        End If
                    Case "B"
                        txtAlter_B.Text = rdr("Alternativa").ToString
                        If Not IsDBNull(rdr("Imagen_Alt")) Then
                            vImagen = rdr("Imagen_Alt")
                            If vImagen.Length <> 0 Then
                                Dim ms As New MemoryStream(vImagen)
                                pbxAlter_B.Image = Image.FromStream(ms)
                            End If
                        End If
                    Case "C"
                        txtAlter_C.Text = rdr("Alternativa").ToString
                        If Not IsDBNull(rdr("Imagen_Alt")) Then
                            vImagen = rdr("Imagen_Alt")
                            If vImagen.Length <> 0 Then
                                Dim ms As New MemoryStream(vImagen)
                                pbxAlter_C.Image = Image.FromStream(ms)
                            End If
                        End If
                    Case "D"
                        txtAlter_D.Text = rdr("Alternativa").ToString
                        If Not IsDBNull(rdr("Imagen_Alt")) Then
                            vImagen = rdr("Imagen_Alt")
                            If vImagen.Length <> 0 Then
                                Dim ms As New MemoryStream(vImagen)
                                pbxAlter_D.Image = Image.FromStream(ms)
                            End If
                        End If
                End Select
            Next

            dtClase = NegClase.BalotarioxCategoriaMostrar(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dtClase Is Nothing Then
                Exit Sub
            End If
            If dtClase.Rows.Count <= 0 Then
                Exit Sub
            End If

            For Each rdr As DataRow In dtClase.Rows
                ' Obten el valor de IdCategoria de la fila actual
                Dim idCategoria_ As Integer = Convert.ToInt32(rdr("IdCategoria"))

                ' Construye el nombre del CheckBox basado en el valor de IdCategoria
                Dim checkBoxName As String = idCategoria_.ToString()

                ' Busca el CheckBox dentro del FlowLayoutPanel por su nombre
                Dim checkBox As CheckBox = panelCategoria.Controls.OfType(Of CheckBox)().FirstOrDefault(Function(cb) cb.Name = checkBoxName)

                If checkBox IsNot Nothing Then
                    checkBox.Checked = gc_True
                End If
            Next

        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    '----------------------------B O T O N E S----------------------------
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If txtPregunta.Text.Trim = String.Empty Then
            MessageBox.Show("!Campo Pregunta Obligatorio!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPregunta.Focus()
            Exit Sub
        End If
        sGuardar()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If txtCodigo.Text.Trim = String.Empty Then
            MessageBox.Show("!No se encontró pregunta para poder eliminar!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        Dim result As DialogResult = MessageBox.Show("¿Esta seguro que desea eliminar " & txtPregunta.Text.Trim & " ?", "¡ Aviso !", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            Exit Sub
        End If
        sEliminar()
    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        If mCerrarbtn = True Then
            RaiseEvent EventCerrar(sender, e)
        End If
        Me.Close()
    End Sub

    Private Sub pbxPregunta_DoubleClick(sender As Object, e As EventArgs) Handles pbxPregunta.DoubleClick
        sCargarLogo(sender)
    End Sub

    Private Sub pbxPregunta_MouseClick(sender As Object, e As MouseEventArgs) Handles pbxPregunta.MouseClick
        If e.Button = MouseButtons.Right Then
            pbxPregunta.Image = Nothing
        End If
    End Sub

    Private Sub pbxAlter_A_DoubleClick(sender As Object, e As EventArgs) Handles pbxAlter_A.DoubleClick
        sCargarLogo(sender)
    End Sub

    Private Sub pbxAlter_A_MouseClick(sender As Object, e As MouseEventArgs) Handles pbxAlter_A.MouseClick
        If e.Button = MouseButtons.Right Then
            pbxAlter_A.Image = Nothing
        End If
    End Sub

    Private Sub pbxAlter_B_DoubleClick(sender As Object, e As EventArgs) Handles pbxAlter_B.DoubleClick
        sCargarLogo(sender)
    End Sub

    Private Sub pbxAlter_B_MouseClick(sender As Object, e As MouseEventArgs) Handles pbxAlter_B.MouseClick
        If e.Button = MouseButtons.Right Then
            pbxAlter_B.Image = Nothing
        End If
    End Sub

    Private Sub pbxAlter_C_DoubleClick(sender As Object, e As EventArgs) Handles pbxAlter_C.DoubleClick
        sCargarLogo(sender)
    End Sub

    Private Sub pbxAlter_C_MouseClick(sender As Object, e As MouseEventArgs) Handles pbxAlter_C.MouseClick
        If e.Button = MouseButtons.Right Then
            pbxAlter_C.Image = Nothing
        End If
    End Sub

    Private Sub pbxAlter_D_DoubleClick(sender As Object, e As EventArgs) Handles pbxAlter_D.DoubleClick
        sCargarLogo(sender)
    End Sub

    Private Sub pbxAlter_D_MouseClick(sender As Object, e As MouseEventArgs) Handles pbxAlter_D.MouseClick
        If e.Button = MouseButtons.Right Then
            pbxAlter_D.Image = Nothing
        End If
    End Sub
End Class