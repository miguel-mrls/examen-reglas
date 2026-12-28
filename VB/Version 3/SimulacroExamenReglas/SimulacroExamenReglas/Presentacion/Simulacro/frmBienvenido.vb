Imports System.IO
Public Class frmBienvenido

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales
    Private _Crypt As New dCryptography

    Private dtCategoria As New DataTable
    Private dtGrupos As New DataTable

    Private mGrupoActual As Integer
    Private mRowIndex As Integer = 0

    Private mFecInstalacion As New Date

    Private mFlag As Boolean = False
    Private Sub frmBienvenido_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sFechaInstalacion()
        If My.Settings.ConexionDB = False Then
            Me.Hide()
            Dim Conex As New frmConexionDB
            Conex.mVentDirect = True
            Conex.ShowDialog()
            Me.Show()
        End If
        sValidarConexion()
        If My.Settings.ConexionDB = True Then
            sMostrarEscuela()
            'Dim vSerialB As Boolean = sEjecucionSerial()
            Dim vSerialB As Boolean = True
            If My.Settings.NumSerial = True Or vSerialB = True Then
                If g_Escuela IsNot Nothing AndAlso g_Escuela <> String.Empty Then
                    sCargarCategoria()
                    sGrupos()
                    sGrupoActual()
                    rbtnPractica.Checked = True
                End If
            Else
                rbtnPractica.Checked = True
            End If
        End If
    End Sub

    Private Sub frmBienvenido_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Dim vSerialB As Boolean = False
        If mFlag = True Then
            sInitial()
            sMostrarEscuela()
            If My.Settings.NumSerial <> True Then
                vSerialB = sEjecucionSerial()
            End If
            If My.Settings.NumSerial = True Or vSerialB = True Then
                If g_Escuela IsNot Nothing AndAlso g_Escuela <> String.Empty Then
                    sCargarCategoria()
                    sGrupos()
                    sGrupoActual()
                    sModalidad()
                    mFlag = False
                End If
            Else
                rbtnPractica.Checked = True
            End If
        End If
    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)
        lblCopyright.Text = gc_Copyright & My.Application.Info.CompanyName & " " & gc_Desarrollado & My.Application.Info.Copyright
        lblEscuela.Visible = False
        pbxLogo.Visible = False
        panelCategorias.Controls.Clear()
        lblGrupo.Visible = False
        btnGrupo_L.Visible = False
        btnGrupo_R.Visible = False
        btnGrupo_L.Enabled = False
        btnGrupo_R.Enabled = False
    End Sub

    Private Sub sValidarConexion()
        If NegConex.ConexionComprobar = False Then
            'My.Settings.ConexionDB = False
            My.Settings.Reset()
            My.Settings.Save()
            MessageBox.Show("Error al establecer conexión con la Base de Datos, verifique cadena de conexión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
        Else
            My.Settings.ConexionDB = True
            My.Settings.Save()
        End If
    End Sub

    Private Function sEjecucionSerial() As Boolean
        Try
            If My.Settings.PrimeraEjecucion = True Then
                Try
                    Dim vFecString As String = NegConex.ConexionObtenerFechaInst
                    If vFecString = String.Empty Then
                        If NegConex.ConexionGuardarFechaInst(DateTime.Now.Date.ToShortDateString) Then
                            mFecInstalacion = DateTime.Now.Date.ToShortDateString
                        End If
                    End If
                Catch ex As Exception
                End Try
                My.Settings.PrimeraEjecucion = False
                My.Settings.Save()
                Return True
            Else
                Dim fechaLimiteDemo As DateTime = mFecInstalacion.AddDays(My.Settings.DiasDemo)

                If DateTime.Now.Date < fechaLimiteDemo Then
                    Dim diasRestantes As Integer = (fechaLimiteDemo - DateTime.Now.Date).Days
                    If diasRestantes <= 7 Then
                        MessageBox.Show("Quedan " & diasRestantes & " días para activar el sistema, comuniquese con el soporte del software.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                    Return True
                Else
                    Dim vSerial As String = NegConex.ConexionObtenerSerial
                    Dim vSerialPC As String = cFunc.GetSerial(_Crypt.GetUniqueId(cFunc.GetCPUSerialNumber() & cFunc.GetHardDriveSerialNumber()) & cFunc.GetMACAddress())
                    If vSerial = vSerialPC Then
                        My.Settings.NumSerial = True
                        My.Settings.Save()
                        Return True
                    Else
                        My.Settings.NumSerial = False
                        My.Settings.Save()
                        MessageBox.Show("Se venció los días de prueba, ingresar Serial", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return False
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error al leer Serial: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            My.Settings.NumSerial = False
            My.Settings.Save()
            Return False
        End Try
    End Function

    Private Sub sFechaInstalacion()
        Try
            Dim vFecString As String = NegConex.ConexionObtenerFechaInst
            If vFecString = String.Empty Then
                Try
                    If NegConex.ConexionGuardarFechaInst(DateTime.Now.Date.ToShortDateString) Then
                        mFecInstalacion = DateTime.Now.Date.ToShortDateString
                    End If
                Catch ex As Exception
                End Try
            Else
                mFecInstalacion = Date.Parse(vFecString)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al leer Fecha de Instalacion: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub sMostrarEscuela()
        Dim NegEscuela As New nEscuela
        Dim dts As New eEscuela
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
                Exit Sub
            End If

            dts = NegEscuela.EscuelaMostrar()
            If dts Is Nothing Then
                Application.Exit()
                Exit Sub
            End If
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
                Exit Sub
            End If

            g_IdEscuela = dts.IdEscuela
            g_Escuela = dts.Escuela
            g_Logo = dts.Logo

            lblEscuela.Text = g_Escuela
            If lblEscuela.Text.Trim <> String.Empty Then
                lblEscuela.Visible = True
            End If
            If Not g_Logo Is Nothing Then
                Dim ms As New MemoryStream(g_Logo)
                If ms.Length <> 0 Then
                    pbxLogo.Image = Image.FromStream(ms)
                    pbxLogo.Visible = True
                    lblEscuela.Visible = False
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Error al cargar Datos de la Escuela: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sCargarCategoria()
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

    Private Sub sGrupos()
        Dim NegCategoria As New nCategoria
        Dim dts As New eCategoria
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dtGrupos = NegCategoria.GrupoListar(dts)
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

    Private Sub sCargarAjuste(ByVal iModalidad As String)
        Dim NegAjuste As New nAjuste
        Dim dts As New eAjuste
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dts.Tipo = iModalidad
            dts = NegAjuste.AjusteTipoCargar(dts)
            If dts Is Nothing Then
                Exit Sub
            End If
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            g_TiempoMin = dts.Tiempo_Min
            g_Correctas = dts.Correctas
            g_AleatorioPreguntas = dts.Aleatorio_Preguntas
            g_AleatorioAlternativas = dts.Aleatorio_Alternativas
            g_AlterPregEx = dts.Alternar_Preguntas
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sModalidad()
        For Each pnlModalidad As Control In panelFondo.Controls
            If TypeOf pnlModalidad Is RadioButton Then
                Dim rtbnModalidad As RadioButton = pnlModalidad
                If rtbnModalidad.Checked Then
                    Select Case rtbnModalidad.Tag
                        Case gc_Balotario
                            sCargarAjuste(gc_Balotario)
                        Case gc_Practica
                            sCargarAjuste(gc_Practica)
                        Case gc_Examen
                            sCargarAjuste(gc_Examen)
                    End Select
                    Exit For
                End If
            End If
        Next
    End Sub

    Private Sub sGrupoActual()
        If dtGrupos Is Nothing Then
            mRowIndex = 0
            Exit Sub
        End If
        If dtGrupos.Rows.Count <= 0 Then
            mRowIndex = 0
            Exit Sub
        End If

        If mRowIndex >= 0 AndAlso mRowIndex < dtGrupos.Rows.Count Then
            Dim selectedRow As DataRow = dtGrupos.Rows(mRowIndex)
            mGrupoActual = CInt(selectedRow("Grupo"))
            sMostrarCategoria()

            lblGrupo.Text = "GRUPO " & mGrupoActual
        End If

        If mRowIndex = 0 Then
            btnGrupo_L.Enabled = False
        ElseIf mRowIndex > 0 Then
            btnGrupo_L.Enabled = True
        End If
        If mRowIndex = dtGrupos.Rows.Count - 1 Then
            btnGrupo_R.Enabled = False
        ElseIf dtGrupos.Rows.Count > 1 Then
            btnGrupo_R.Enabled = True
        End If
        If dtGrupos.Rows.Count > 1 Then
            lblGrupo.Visible = True
            btnGrupo_L.Visible = True
            btnGrupo_R.Visible = True
        End If
    End Sub

    Private Sub sMostrarCategoria()
        panelCategorias.Controls.Clear()

        If dtCategoria Is Nothing Then
            Exit Sub
        End If
        If dtCategoria.Rows.Count <= 0 Then
            Exit Sub
        End If

        Dim vCondicion As String = "Grupo = " & mGrupoActual
        Dim dr_CatxGrupo As DataRow() = dtCategoria.Select(vCondicion)
        For Each rdr As DataRow In dr_CatxGrupo
            Dim btn As Button = New Button

            btn.Name = rdr("IdCategoria").ToString
            btn.Text = rdr("Categoria").ToString
            btn.Tag = rdr("Descripcion").ToString
            btn.BackColor = Color.DeepSkyBlue
            btn.Cursor = Cursors.Hand
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Font = New Font("Cambria", 10, FontStyle.Bold)
            btn.ForeColor = Color.White 'MidnightBlue
            btn.Margin = New Padding(5, 5, 5, 5)
            btn.Size = New Size(145, 30)

            panelCategorias.Controls.Add(btn)

            AddHandler btn.Click, AddressOf btnCategoria_click
        Next
    End Sub

    Private Sub btnCategoria_click(sender As Object, e As EventArgs)
        Dim NegCategoria As New nCategoria
        g_Respuestas = False

        g_IdCategoria = Nothing
        g_IdCategoria = Convert.ToInt32((CType(sender, Button)).Name)
        If g_IdCategoria > 0 AndAlso NegCategoria.CategoriaCargarVarGlobales() = True Then

            If rbtnBalotario.Checked = True Then
                g_Modalidad = gc_Balotario
                g_Respuestas = chbxRespuestas.Checked
            ElseIf rbtnPractica.Checked = True
                g_Modalidad = gc_Practica
            ElseIf rbtnExamen.Checked = True
                g_Modalidad = gc_Examen
            End If

            Dim preguntas As New frmpreguntas
            If txtNombre.Text.Trim <> String.Empty Then
                preguntas.lblPostulante.Text = txtNombre.Text.Trim
            End If
            preguntas.StartPosition = FormStartPosition.CenterScreen
            preguntas.Show()
            If preguntas.lblPregunta.Text <> "" Then
                Me.Hide()
                mFlag = True
            End If
        End If
    End Sub

    Private Sub btnGrupo_L_Click(sender As Object, e As EventArgs) Handles btnGrupo_L.Click
        mRowIndex -= 1

        sGrupoActual()
    End Sub

    Private Sub btnGrupo_R_Click(sender As Object, e As EventArgs) Handles btnGrupo_R.Click
        mRowIndex += 1

        sGrupoActual()
    End Sub

    Private Sub rbtnBalotario_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnBalotario.CheckedChanged
        If rbtnBalotario.Checked = True Then
            sCargarAjuste(gc_Balotario)
            chbxRespuestas.Enabled = True
        Else
            chbxRespuestas.Checked = False
            chbxRespuestas.Enabled = False
        End If
    End Sub

    Private Sub rbtnPractica_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnPractica.CheckedChanged
        If rbtnPractica.Checked = True Then
            sCargarAjuste(gc_Practica)
            chbxRespuestas.Checked = False
            chbxRespuestas.Enabled = False
        End If
    End Sub

    Private Sub rbtnExamen_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnExamen.CheckedChanged
        If rbtnExamen.Checked = True Then
            sCargarAjuste(gc_Examen)
            chbxRespuestas.Checked = False
            chbxRespuestas.Enabled = False
        End If
    End Sub

    Private Sub btnConfiguracion_Click(sender As Object, e As EventArgs) Handles btnConfiguracion.Click
        Dim Ajuste As New frmAjuste
        Ajuste.Show()
        Me.Hide()
        mFlag = True
    End Sub

    Private Sub btnAcercaDe_Click(sender As Object, e As EventArgs) Handles btnAcercaDe.Click
        Dim Acerca As New frmAcercaDe
        Acerca.StartPosition = FormStartPosition.CenterScreen
        Acerca.ShowDialog()
    End Sub

    Private Sub btnSerial_Click(sender As Object, e As EventArgs) Handles btnSerial.Click
        Dim Serial As New frmRegistrarSerial
        Serial.StartPosition = FormStartPosition.CenterScreen
        Serial.ShowDialog()
        Dim vSerialB As Boolean = sEjecucionSerial()
        If My.Settings.NumSerial = True Or vSerialB = True Then
            If g_Escuela IsNot Nothing AndAlso g_Escuela <> String.Empty Then
                sCargarCategoria()
                sGrupos()
                sGrupoActual()
                rbtnPractica.Checked = True
            End If
        Else
            sInitial()
            sMostrarEscuela()
            rbtnPractica.Checked = True
        End If
    End Sub
End Class
