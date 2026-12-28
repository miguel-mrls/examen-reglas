Imports System.IO
Public Class frmPreguntas

    Private NegConex As New nConexion

    Private dtPreguntas As New DataTable
    Private dtAlternativas As New DataTable
    Private drPreguntaActual As DataRow

    Private mTotalPreguntas As Integer
    Private mPosicionActual As Integer

    Private mSegundosRestantes As Integer
    Private mSegundosUtilizados As Integer

    Private mResptCorrectas As Integer
    Private mResptIncorrectas As Integer
    Private mExamenTerminado As Boolean

    Private mNivelTotalIndex As Integer
    Private mNivelActual As Integer
    Private mNivelActivar As Boolean = False

    Private mNumerosFont As Single
    Private mNumerosSize As Single

    Private mTecladoAccion As Boolean = False

    Private Sub frmPreguntas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sMostrarEscuela()
        sCargarPreguntasInicial()

        If (dtPreguntas Is Nothing OrElse dtPreguntas.Rows.Count <= 0) OrElse
           (dtAlternativas Is Nothing OrElse dtAlternativas.Rows.Count <= 0) Then
            Me.Close()
            Exit Sub
        End If

        If g_Modalidad <> gc_Examen Then
            panelCabecera.Visible = True
        End If
        If ((g_Correctas > 0 OrElse g_TiempoMin > 0) Or (g_Modalidad = gc_Examen)) And g_Respuestas = False Then
            btnFinalizarExamen.Visible = True
        End If

        sListarNiveles()
        sListarPreguntas()
        sMostrarNumerosPie()
        sLeerPregunta()
        sNumeroPieActual()
        panelCuerpo.Visible = True
        If g_Respuestas = True Then
            sMarcarRespuesta(drPreguntaActual("RespuestaMarcada").ToString)
            lblCategoria.Focus()
        End If
        sTimer()

        If (g_Modalidad = gc_Examen AndAlso mExamenTerminado = True) Or
            (g_Modalidad <> gc_Examen) Then
            panelPie.Visible = True
        End If
        lblCategoria.Focus()
    End Sub

    Private Sub frmPreguntas_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        frmBienvenido.Show()
    End Sub

    Private Sub sInitial()
        lblCopyright.Text = gc_Copyright & My.Application.Info.CompanyName & " " & gc_Desarrollado & My.Application.Info.Copyright

        dtPreguntas = Nothing
        dtAlternativas = Nothing

        panelCuerpo.Visible = False
        pbxLogo.Visible = False
        lblEscuela.Visible = False
        btnNotaFinal.Visible = False
        pbxLogo.Image = Nothing
        lblEscuela.Text = ""

        lblTiempo.Visible = False
        lblCategoria.Visible = False
        lblTiempo.Text = ""

        lblDescripCat.Visible = False
        cbxNivel.Visible = False
        panelCabecera.Visible = False

        panelPie.Visible = False
        panelNumeroPreguntas.Controls.Clear()

        panelListaPreguntas.Controls.Clear()
        If g_Modalidad <> gc_Examen Then
            PanelListaPie.Visible = False
            btnAnterior.Enabled = False
            btnSiguiente.Enabled = False
        End If

        lblTema.Visible = False
        lblTema.Text = ""
        lblPregunta.Visible = False
        lblPregunta.Text = ""
        pbxPregunta.Visible = False
        pbxPregunta.Image = Nothing
        Panel_BottomImagen.Visible = False

        panelAlternativa_A.Visible = False
        rbtnAlternativa_A.Checked = False
        panelAlternativaImagen_A.Visible = False
        rbtnAlternativaImagen_A.Checked = False
        pbxAlternativa_A.BackgroundImage = Nothing

        panelAlternativa_B.Visible = False
        rbtnAlternativa_B.Checked = False
        panelAlternativaImagen_B.Visible = False
        rbtnAlternativaImagen_B.Checked = False
        pbxAlternativa_B.BackgroundImage = Nothing

        panelAlternativa_C.Visible = False
        rbtnAlternativa_C.Checked = False
        panelAlternativaImagen_C.Visible = False
        rbtnAlternativaImagen_C.Checked = False
        pbxAlternativa_C.BackgroundImage = Nothing

        panelAlternativa_D.Visible = False
        rbtnAlternativa_D.Checked = False
        panelAlternativaImagen_D.Visible = False
        rbtnAlternativaImagen_D.Checked = False
        pbxAlternativa_D.BackgroundImage = Nothing

        lblFundamento.Text = ""
        lblFundamento.Visible = False

        btnFinalizarExamen.Visible = False
        'If g_Respuestas = True Then
        '    btnTecladoAccion.Visible = False
        '    lblTecladoAccion.Visible = False
        'Else
        '    btnTecladoAccion.Visible = True
        '    lblTecladoAccion.Visible = True
        'End If

    End Sub

    Private Sub sMostrarEscuela()
        If g_IdEscuela <> 0 Then
            If Not g_Logo Is Nothing Then
                Dim ms As New MemoryStream(g_Logo)
                If ms.Length <> 0 Then
                    pbxLogo.Image = Image.FromStream(ms)
                    pbxLogo.Visible = True
                End If
            End If

            lblEscuela.Text = g_Escuela
            lblCategoria.Text = g_Categoria
            lblDescripCat.Text = g_CatDescripcion
            If g_Respuestas = True Then
                lblCategoria.Text = lblCategoria.Text & " (respuestas)"
            End If
        Else
            lblEscuela.Text = "Simulacro de Examen de Reglas"
            lblCategoria.Text = "Categoria"
            lblDescripCat.Text = "Categoria:"
        End If

        sAjustarPanelTOP()
    End Sub

    Private Sub sCargarPreguntasInicial()
        Dim NegPregunta As New nPregunta
        Dim dts As New eCategoria
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dtPreguntas = NegPregunta.PreguntasCargaInicial(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dtPreguntas Is Nothing OrElse dtPreguntas.Rows.Count <= 0 Then
                MsgBox("No se encontro Preguntas para la Categoria: " & g_Categoria, MsgBoxStyle.Critical)
                Exit Sub
            Else
                dtAlternativas = NegPregunta.AlternativasCargaInicial(dts)
                If dts.MsgError <> "" Then
                    MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                If dtAlternativas Is Nothing OrElse dtAlternativas.Rows.Count <= 0 Then
                    MsgBox("No se pudo cargar las Alternativas para la categoria: " & g_Categoria, MsgBoxStyle.Critical)
                    Exit Sub
                Else
                    mTotalPreguntas = dtPreguntas.Rows.Count
                End If
            End If
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sListarNiveles()
        mNivelTotalIndex = -1
        If g_Modalidad = gc_Balotario And mTotalPreguntas > 0 Then
            Dim lBloque As Double = mTotalPreguntas / gc_NumPreguntasxBloque
            Dim lNiveles As Integer = CInt(lBloque)

            If lBloque > lNiveles Then
                lNiveles += 1
            End If
            For x = 1 To lNiveles
                cbxNivel.Items.Add("Nivel: " & x)
                mNivelTotalIndex += 1
            Next
            mNivelActual = 0
            cbxNivel.SelectedIndex = mNivelActual
            cbxNivel.Visible = True
            mNivelActivar = True
        End If
    End Sub

    Private Sub sListarPreguntas()
        Dim vDesde, vHasta As Integer

        'Mostrar preguntas Panel Lateral Izquierdo
        panelListaPreguntas.Visible = False
        panelListaPreguntas.Controls.Clear()

        fDesdeHasta(vDesde, vHasta)
        mPosicionActual = vDesde

        For x = vDesde To vHasta
            Dim rdr As DataRow = dtPreguntas.Rows(x - 1)
            Dim txt As String = ""
            Dim pnl As Panel = New Panel
            Dim lbl As Label = New Label
            Dim btn As Button = New Button

            pnl.Name = x
            pnl.BackColor = Color.White
            pnl.Dock = DockStyle.Top
            pnl.Padding = New Padding(5, 0, 5, 0)
            pnl.Size = New Size(300, 28)
            pnl.Tag = x

            btn.Name = x
            btn.Text = rdr("RespuestaMarcada").ToString
            btn.BackColor = Color.White
            btn.BackgroundImage = My.Resources.circulo_transparente
            btn.BackgroundImageLayout = ImageLayout.Zoom
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Cursor = Cursors.Hand
            btn.Font = New Font("Cambria", 11, FontStyle.Bold)
            btn.ForeColor = Color.Black
            btn.Dock = DockStyle.Right
            btn.Size = New Size(30, 28)
            AddHandler btn.Click, AddressOf btnLista_click

            lbl.Name = x
            txt = rdr("Pregunta").ToString
            lbl.BackColor = Color.White
            lbl.Cursor = Cursors.Default
            lbl.Font = New Font("Cambria", 10)
            lbl.ForeColor = Color.Black
            lbl.TextAlign = ContentAlignment.MiddleLeft
            If txt.Length >= 25 Then
                lbl.Text = x & ".- " & txt.Substring(0, 25) & "..."
            Else
                lbl.Text = x & ".- " & txt.Substring(0, txt.Length)
            End If
            lbl.Dock = DockStyle.Fill

            pnl.Controls.Add(btn)
            pnl.Controls.Add(lbl)

            panelListaPreguntas.Controls.Add(pnl)
            pnl.BringToFront()

        Next

        panelListaPreguntas.Visible = True
    End Sub

    Private Sub btnLista_click(sender As Object, e As EventArgs)
        Dim vPosActual As Integer = Convert.ToInt32((CType(sender, Button)).Name)
        If mPosicionActual <> vPosActual Then
            mPosicionActual = vPosActual
            sPreguntaClick()
        End If
    End Sub

    Private Sub sMostrarNumerosPie()
        Dim vDesde, vHasta As Integer

        'Mostrar Numero de preguntas Panel Inferior
        panelNumeroPreguntas.Visible = False
        panelNumeroPreguntas.Controls.Clear()

        fDesdeHasta(vDesde, vHasta)
        mPosicionActual = vDesde

        For X = vDesde To vHasta
            Dim lbl As Label = New Label
            lbl.Name = X
            lbl.Text = X
            lbl.BorderStyle = BorderStyle.FixedSingle
            lbl.Cursor = Cursors.Hand
            If X >= 100 Then
                Dim vFont100 As Single = mNumerosFont - 0.5
                lbl.Font = New Font("Cambria", vFont100, FontStyle.Bold)
                lbl.TextAlign = ContentAlignment.MiddleRight
            Else
                lbl.Font = New Font("Cambria", mNumerosFont, FontStyle.Bold)
                lbl.TextAlign = ContentAlignment.MiddleCenter
            End If
            lbl.Margin = New Padding(1, 1, 1, 1)
            lbl.Size = New Size(mNumerosSize, mNumerosSize)
            AddHandler lbl.Click, AddressOf btnNumero_click
            panelNumeroPreguntas.Controls.Add(lbl)
        Next
        panelNumeroPreguntas.Visible = True

    End Sub


    Private Sub btnNumero_click(sender As Object, e As EventArgs)
        Dim vPosActual As Integer = Convert.ToInt32((CType(sender, Label)).Name)
        If mPosicionActual <> vPosActual Then
            mPosicionActual = vPosActual
            sPreguntaClick()
        End If
    End Sub

    Private Sub sLeerPregunta()
        Dim vImagen As Byte()
        Dim vRespuestaCorrecta As String
        Dim vResp As String = ""

        sLimpiarPregunta()

        drPreguntaActual = dtPreguntas.Rows(mPosicionActual - 1)

        If drPreguntaActual("Tema").ToString <> String.Empty Then
            lblTema.Text = "Tema: " & drPreguntaActual("Tema").ToString
            lblTema.Visible = True
        End If
        lblPregunta.Text = mPosicionActual & ".- " & drPreguntaActual("Pregunta").ToString
        vRespuestaCorrecta = drPreguntaActual("Respuesta").ToString
        lblFundamento.Text = drPreguntaActual("Fundamento").ToString
        If Not IsDBNull(drPreguntaActual("Imagen")) Then
            vImagen = drPreguntaActual("Imagen")
            If vImagen.Length <> 0 Then
                Dim ms As New MemoryStream(vImagen)
                pbxPregunta.Image = Image.FromStream(ms)
                pbxPregunta.Visible = True
                Panel_BottomImagen.Visible = True
            End If
        End If

        Dim vWhereAlter As String = "IdBalotario = " & drPreguntaActual("IdBalotario").ToString
        Dim vAlternativas As DataRow() = dtAlternativas.Select(vWhereAlter)

        Dim num As Integer = 0
        For Each drAlter As DataRow In vAlternativas 'ALTERNATIVAS
            Dim vImagenAlt As Byte()
            Dim vAltOcupada As Boolean = False

            num = num + 1

            Select Case num
                Case 1 'Alternativa A
                    If drAlter("Letra").ToString = vRespuestaCorrecta Then
                        vResp = "A"
                    End If
                    If Not IsDBNull(drAlter("Imagen_Alt")) Then
                        vImagenAlt = drAlter("Imagen_Alt")
                        If vImagenAlt.Length <> 0 Then
                            Dim ms As New MemoryStream(vImagenAlt)
                            pbxAlternativa_A.BackgroundImage = Image.FromStream(ms)
                            panelAlternativaImagen_A.Visible = True
                            vAltOcupada = True
                        End If
                    End If
                    If panelAlternativaImagen_A.Visible = False Then
                        If drAlter("Alternativa").ToString <> Nothing Then
                            lblAlternativa_A.Text = "A) " & drAlter("Alternativa").ToString
                            panelAlternativa_A.Visible = True
                            vAltOcupada = True
                        End If
                    End If

                Case 2 'Alternativa B
                    If drAlter("Letra").ToString = vRespuestaCorrecta Then
                        vResp = "B"
                    End If
                    If Not IsDBNull(drAlter("Imagen_Alt")) Then
                        vImagenAlt = drAlter("Imagen_Alt")
                        If vImagenAlt.Length <> 0 Then
                            Dim ms As New MemoryStream(vImagenAlt)
                            pbxAlternativa_B.BackgroundImage = Image.FromStream(ms)
                            panelAlternativaImagen_B.Visible = True
                            vAltOcupada = True
                        End If
                    End If
                    If panelAlternativaImagen_B.Visible = False Then
                        If drAlter("Alternativa").ToString <> Nothing Then
                            lblAlternativa_B.Text = "B) " & drAlter("Alternativa").ToString
                            panelAlternativa_B.Visible = True
                            vAltOcupada = True
                        End If
                    End If

                Case 3 'Alternativa C
                    If drAlter("Letra").ToString = vRespuestaCorrecta Then
                        vResp = "C"
                    End If
                    If Not IsDBNull(drAlter("Imagen_Alt")) Then
                        vImagenAlt = drAlter("Imagen_Alt")
                        If vImagenAlt.Length <> 0 Then
                            Dim ms As New MemoryStream(vImagenAlt)
                            pbxAlternativa_C.BackgroundImage = Image.FromStream(ms)
                            panelAlternativaImagen_C.Visible = True
                            vAltOcupada = True
                        End If
                    End If
                    If panelAlternativaImagen_C.Visible = False Then
                        If drAlter("Alternativa").ToString <> Nothing Then
                            lblAlternativa_C.Text = "C) " & drAlter("Alternativa").ToString
                            panelAlternativa_C.Visible = True
                            vAltOcupada = True
                        End If
                    End If

                Case 4 'Alternativa D
                    If drAlter("Letra").ToString = vRespuestaCorrecta Then
                        vResp = "D"
                    End If
                    If Not IsDBNull(drAlter("Imagen_Alt")) Then
                        vImagenAlt = drAlter("Imagen_Alt")
                        If vImagenAlt.Length <> 0 Then
                            Dim ms As New MemoryStream(vImagenAlt)
                            pbxAlternativa_D.BackgroundImage = Image.FromStream(ms)
                            panelAlternativaImagen_D.Visible = True
                            vAltOcupada = True
                        End If
                    End If
                    If panelAlternativaImagen_D.Visible = False Then
                        If drAlter("Alternativa").ToString <> Nothing Then
                            lblAlternativa_D.Text = "D) " & drAlter("Alternativa").ToString
                            panelAlternativa_D.Visible = True
                            vAltOcupada = True
                        End If
                    End If

            End Select

            If vAltOcupada = False Then
                num -= 1
            End If
        Next

        sAjutarAlturaPreguntas()

        drPreguntaActual("RespuestaFinal") = vResp

        If g_Respuestas = True Then
            sMarcarRespuesta(vResp)
            lblCategoria.Focus()
        End If

        Dim vDesde, vHasta As Integer
        fDesdeHasta(vDesde, vHasta)
        sBotonesDireccionales(vDesde, vHasta)
        lblPreguntaActual.Text = mPosicionActual & "/" & vHasta

        panelBotones.Visible = True
    End Sub

    Private Sub sNumeroPieActual()
        For Each pnlNumeros As Control In panelNumeroPreguntas.Controls
            If TypeOf pnlNumeros Is Label Then
                Dim lblNum As Label = pnlNumeros
                Dim rdr As DataRow = dtPreguntas.Rows(lblNum.Name - 1)
                If rdr("RespuestaMarcada").ToString = String.Empty Then
                    If lblNum.Name = mPosicionActual Then
                        lblNum.BackColor = Color.Yellow
                    Else
                        lblNum.BackColor = Color.FromArgb(235, 239, 242)
                    End If
                Else
                    If rdr("RespuestaMarcada").ToString = rdr("RespuestaFinal").ToString Then
                        lblNum.BackColor = Color.Lime
                    Else
                        lblNum.BackColor = Color.Red
                    End If
                End If
            End If
        Next
        sBloquearBotonesAlternativas()
        lblTiempo.Focus()
    End Sub

    Private Sub sLimpiarPregunta()
        lblTema.Visible = False
        lblPregunta.Visible = False
        pbxPregunta.Visible = False
        pbxPregunta.Image = Nothing
        Panel_BottomImagen.Visible = False
        lblFundamento.Visible = False
        panelBotones.Visible = False

        lblTema.Text = ""
        lblPregunta.Text = "1.- Pregunta"
        lblFundamento.Text = ""

        For Each pnlCuerpo As Control In panelCuerpo.Controls
            If TypeOf pnlCuerpo Is Panel AndAlso pnlCuerpo.Tag <> String.Empty Then
                For Each pnlAlternativas As Control In pnlCuerpo.Controls
                    If TypeOf pnlAlternativas Is RadioButton Then
                        Dim rtbnAlter As RadioButton = pnlAlternativas
                        If pnlCuerpo.Tag = "ImagenA" Or pnlCuerpo.Tag = "ImagenB" Or
                           pnlCuerpo.Tag = "ImagenC" Or pnlCuerpo.Tag = "ImagenD" Then
                            rtbnAlter.Text = pnlCuerpo.Tag.Substring(pnlCuerpo.Tag.Length - 1, 1) & ")"
                        Else
                            rtbnAlter.Text = ""
                        End If
                        rtbnAlter.BackColor = Color.White
                        rtbnAlter.Checked = False
                        rtbnAlter.AutoCheck = True
                    End If
                    If TypeOf pnlAlternativas Is Label Then
                        Dim lblAlter As Label = pnlAlternativas
                        lblAlter.Text = ""
                        lblAlter.BackColor = Color.White
                    End If
                    If TypeOf pnlAlternativas Is PictureBox Then
                        Dim pbxAlter As PictureBox = pnlAlternativas
                        pbxAlter.BackColor = Color.White
                        pbxAlter.BackgroundImage = Nothing
                    End If
                Next
                pnlCuerpo.Visible = False
            End If
        Next

        lblPregunta.Visible = True
    End Sub



    Private Sub sPreguntaClick()
        sLeerPregunta()
        Dim vMarcar As String = drPreguntaActual("RespuestaMarcada").ToString
        If vMarcar <> String.Empty Then
            sMarcarRespuesta(vMarcar)
        Else
            sNumeroPieActual()
        End If
        'lblCategoria.Focus()
        lblEscuela.Focus()
    End Sub

    Private Sub sTimer()
        If g_TiempoMin > 0 And g_Respuestas = False Then
            mSegundosRestantes = g_TiempoMin * 60
            mSegundosUtilizados = 0

            Dim seg = New DateTime().Add(TimeSpan.FromSeconds(mSegundosRestantes))
            lblTiempo.Text = "Tiempo Restante : " & seg.ToString("HH:mm:ss")
            lblTiempo.Visible = True
            TimerRegresivo.Start()
        End If
    End Sub

    Private Sub sMarcarRespuesta(ByVal iTecla As String)
        If iTecla = String.Empty Then
            Exit Sub
        End If

        Dim vPanelOcultoA As String = ""
        Dim vPanelOcultoB As String = ""
        Dim vPanelOcultoC As String = ""
        Dim vPanelOcultoD As String = ""

        For Each pnlCuerpo As Control In panelCuerpo.Controls
            If TypeOf pnlCuerpo Is Panel AndAlso pnlCuerpo.Tag <> String.Empty Then
                If pnlCuerpo.Visible = False Then
                    'VALIDAR SI SE TECLEO UNA ALTERNATIVA (PANELES OCULTOS)
                    If pnlCuerpo.Tag = iTecla Then
                        Dim vTag As String = pnlCuerpo.Tag.Substring(pnlCuerpo.Tag.Length - 1, 1)
                        Select Case vTag
                            Case "A"
                                vPanelOcultoA &= "X"
                            Case "B"
                                vPanelOcultoB &= "X"
                            Case "C"
                                vPanelOcultoC &= "X"
                            Case "D"
                                vPanelOcultoD &= "X"
                        End Select
                    End If
                ElseIf pnlCuerpo.Visible = True And pnlCuerpo.Tag <> String.Empty
                    For Each pnlAlternativas As Control In pnlCuerpo.Controls

                        If TypeOf pnlAlternativas Is RadioButton Then
                            Dim rtbnAlter As RadioButton = pnlAlternativas
                            If rtbnAlter.Tag = iTecla Then
                                rtbnAlter.Checked = True
                            Else
                                rtbnAlter.Checked = False
                            End If
                            If (g_Modalidad = gc_Examen AndAlso mExamenTerminado = True) Or
                                (g_Modalidad <> gc_Examen) Then
                                rtbnAlter.AutoCheck = False
                                If rtbnAlter.Tag = drPreguntaActual("RespuestaFinal").ToString Then
                                    rtbnAlter.BackColor = Color.Lime
                                ElseIf rtbnAlter.Tag = iTecla Then
                                    rtbnAlter.BackColor = Color.Red
                                End If
                            End If
                        End If

                        If TypeOf pnlAlternativas Is Label Then
                            Dim lblAlter As Label = pnlAlternativas
                            If (g_Modalidad = gc_Examen AndAlso mExamenTerminado = True) Or
                                (g_Modalidad <> gc_Examen) Then
                                If lblAlter.Tag = drPreguntaActual("RespuestaFinal").ToString Then
                                    lblAlter.BackColor = Color.Lime
                                ElseIf lblAlter.Tag = iTecla Then
                                    lblAlter.BackColor = Color.Red
                                End If
                            End If
                        End If

                        If TypeOf pnlAlternativas Is PictureBox Then
                            Dim pbxAlterImagen As PictureBox = pnlAlternativas
                            If (g_Modalidad = gc_Examen AndAlso mExamenTerminado = True) Or
                                (g_Modalidad <> gc_Examen) Then
                                If pbxAlterImagen.Tag = drPreguntaActual("RespuestaFinal").ToString Then
                                    pbxAlterImagen.BackColor = Color.Lime
                                ElseIf pbxAlterImagen.Tag = iTecla Then
                                    pbxAlterImagen.BackColor = Color.Red
                                End If
                            End If
                        End If

                    Next
                End If
            End If
            If vPanelOcultoA = "XX" Or vPanelOcultoB = "XX" Or vPanelOcultoC = "XX" Or vPanelOcultoD = "XX" Then
                sLimpiarRBTN()
                Exit Sub
            End If
        Next

        drPreguntaActual("RespuestaMarcada") = iTecla
        sMostrarRespuestaEnLista()
        sNumeroPieActual()

        If (g_Modalidad = gc_Examen AndAlso mExamenTerminado = True) Or
            (g_Modalidad <> gc_Examen) Then
            If lblFundamento.Text <> String.Empty Then
                lblFundamento.Visible = True
            End If
        End If

        sCalcularNota()
        sBloquearBotonesAlternativas()
    End Sub

    Private Sub sEventoTeclado(ByVal iKeyData As Keys)
        If mTecladoAccion = False Then
            Exit Sub
        End If

        If (iKeyData = Keys.A And (panelAlternativa_A.Visible = True Or panelAlternativaImagen_A.Visible = True)) Or
           (iKeyData = Keys.B And (panelAlternativa_B.Visible = True Or panelAlternativaImagen_B.Visible = True)) Or
           (iKeyData = Keys.C And (panelAlternativa_C.Visible = True Or panelAlternativaImagen_C.Visible = True)) Or
           (iKeyData = Keys.D And (panelAlternativa_D.Visible = True Or panelAlternativaImagen_D.Visible = True)) Then

            Dim vMarcar As String = drPreguntaActual("RespuestaMarcada").ToString
            If g_Modalidad = gc_Examen Then
                If mExamenTerminado = False Then
                    sMarcarRespuesta(iKeyData.ToString)
                End If
            Else
                If vMarcar = String.Empty Then
                    If mExamenTerminado = False Then
                        sMarcarRespuesta(iKeyData.ToString)
                    End If
                End If
            End If
        End If
        If iKeyData = Keys.Right Then
            btnSiguiente.PerformClick()
        ElseIf iKeyData = Keys.Left
            btnAnterior.PerformClick()
        End If
        If iKeyData = Keys.Escape Then
            If btnNotaFinal.Visible = False And (g_Correctas > 0 And g_Respuestas = False) Then
                Dim vResult As DialogResult = MessageBox.Show("¿Está seguro que desea salir del Simulacro?, se perderá el progreso.", "¡ Aviso !", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If vResult <> DialogResult.Yes Then
                    Exit Sub
                End If
            End If
            Me.Close()
        End If

    End Sub

    Private Sub sLimpiarRBTN()
        For Each pnlCuerpo As Control In panelCuerpo.Controls
            If TypeOf pnlCuerpo Is Panel AndAlso pnlCuerpo.Tag <> String.Empty Then
                For Each pnlAlternativas As Control In pnlCuerpo.Controls
                    If TypeOf pnlAlternativas Is RadioButton Then
                        Dim rtbnAlter As RadioButton = pnlAlternativas
                        rtbnAlter.BackColor = Color.White
                        rtbnAlter.AutoCheck = True
                        rtbnAlter.Checked = False
                    End If
                    If TypeOf pnlAlternativas Is Label Then
                        Dim lblAlter As Label = pnlAlternativas
                        lblAlter.BackColor = Color.White
                    End If
                    If TypeOf pnlAlternativas Is PictureBox Then
                        Dim pbxAlter As PictureBox = pnlAlternativas
                        pbxAlter.BackColor = Color.White
                    End If
                Next
            End If
        Next
    End Sub

    Private Sub sMostrarRespuestaEnLista()
        For Each pnlLista As Control In panelListaPreguntas.Controls
            If TypeOf pnlLista Is Panel Then
                Dim pan As Panel = pnlLista
                For Each pnlButton As Control In pnlLista.Controls
                    If TypeOf pnlButton Is Button Then
                        Dim btn As Button = pnlButton
                        Dim lr_Pregunta As DataRow = dtPreguntas.Rows(btn.Name - 1)
                        btn.Text = lr_Pregunta("RespuestaMarcada").ToString
                        If (g_Modalidad = gc_Examen AndAlso mExamenTerminado = True) Or
                            (g_Modalidad <> gc_Examen) Then
                            If btn.Text <> String.Empty Then
                                If btn.Text = lr_Pregunta("RespuestaFinal").ToString Then
                                    btn.BackgroundImage = My.Resources.circulo_verde_lista
                                Else
                                    btn.BackgroundImage = My.Resources.circulo_rojo_lista
                                End If
                            End If
                        End If
                    End If
                Next
            End If
        Next
    End Sub

    Private Sub sCalcularNota()
        Dim vCorrectas, vIncorrectas As Integer
        Dim vRestantes As Integer

        If (g_Correctas > 0 OrElse g_TiempoMin > 0) AndAlso mExamenTerminado = False And g_Respuestas = False Then
            For Each rdr As DataRow In dtPreguntas.Rows
                Dim vRespMarcada As String = rdr("RespuestaMarcada").ToString
                Dim vRespFinal As String = rdr("RespuestaFinal").ToString

                If vRespMarcada <> String.Empty Then
                    If vRespMarcada = vRespFinal Then
                        vCorrectas += 1
                    Else
                        vIncorrectas += 1
                    End If
                End If
            Next

            mResptCorrectas = vCorrectas
            mResptIncorrectas = vIncorrectas

            vRestantes = mTotalPreguntas - (mResptCorrectas + mResptIncorrectas)

            If vRestantes = 0 And g_Modalidad <> gc_Examen Then
                sExamenTerminado()
            End If
        End If
    End Sub

    Private Sub sExamenTerminado()
        If mExamenTerminado = False Then
            mExamenTerminado = True
            TimerRegresivo.Stop()
            sMostrarNota()
        End If
    End Sub

    Private Sub sMostrarNota()
        If g_Modalidad = gc_Examen Then
            Dim vMarcar As String = drPreguntaActual("RespuestaMarcada").ToString
            sMarcarRespuesta(vMarcar)

            panelNumeroPreguntas.Visible = True
            panelPie.Visible = True
        End If

        PanelListaPie.Visible = False
        btnFinalizarExamen.Visible = False
        btnNotaFinal.Visible = True

        Dim PtjFinal As New frmPuntajeFinal
        PtjFinal.mSegundos = mSegundosUtilizados
        PtjFinal.mCorrectas = mResptCorrectas
        PtjFinal.mIncorrectas = mResptIncorrectas
        PtjFinal.ShowDialog()
    End Sub

    Private Sub sBloquearBotonesAlternativas()
        If mExamenTerminado = True Then
            For Each pnlCuerpo As Control In panelCuerpo.Controls
                If TypeOf pnlCuerpo Is Panel AndAlso pnlCuerpo.Visible = True Then
                    If pnlCuerpo.Tag <> String.Empty Then
                        For Each pnlAlter As Control In pnlCuerpo.Controls
                            If TypeOf pnlAlter Is RadioButton Then
                                Dim rtbnAlter As RadioButton = pnlAlter
                                rtbnAlter.AutoCheck = False
                            End If
                        Next
                    End If
                End If
            Next
        End If
    End Sub

    Private Sub sBotonesDireccionales(ByRef iDsd As Integer, ByRef iHst As Integer)
        If g_Modalidad <> gc_Examen Then
            If mPosicionActual = iDsd Then
                btnAnterior.Enabled = False
            ElseIf mPosicionActual > iDsd Then
                btnAnterior.Enabled = True
            End If
            If mPosicionActual = iHst Then
                btnSiguiente.Enabled = False
            ElseIf iHst > iDsd Then
                btnSiguiente.Enabled = True
            End If
        End If
    End Sub

    Private Function fDesdeHasta(ByRef iD As Integer, ByRef iH As Integer)
        Select Case g_Modalidad
            Case gc_Balotario
                iD = (gc_NumPreguntasxBloque * cbxNivel.SelectedIndex) + 1
                If cbxNivel.SelectedIndex = mNivelTotalIndex Then
                    iH = mTotalPreguntas
                Else
                    iH = (gc_NumPreguntasxBloque * cbxNivel.SelectedIndex) + gc_NumPreguntasxBloque
                End If
            Case Else
                iD = 1
                iH = mTotalPreguntas
        End Select

        Return iD
        Return iH
    End Function

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, KeyData As Keys) As Boolean
        Dim vActiveFor As Control = Me.ActiveControl
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is Me)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelTOP)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelBarra)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelCabecera)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelIzquierdo)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelSeparador1)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelListaPreguntas)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelSeparador2)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is PanelListaPie)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelCuerpo)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelCuerpoLateralDerecho)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelAlternativa_A)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelAlternativaImagen_A)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelAlternativa_B)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelAlternativaImagen_B)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelAlternativa_C)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelAlternativaImagen_C)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelAlternativa_D)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelAlternativaImagen_D)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelBotonesPie)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelBotones)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelPie)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelNumeroPreguntas)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelPieBarra)) Then
            sEventoTeclado(KeyData)
        End If
        Return MyBase.ProcessCmdKey(msg, KeyData)
    End Function



    Private Sub lklblInicio_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lklblInicio.LinkClicked
        If mExamenTerminado = False And g_Respuestas = False Then
            Dim vResult As DialogResult = MessageBox.Show("¿Está seguro que desea salir del Simulacro?, se perderá el progreso.", "¡ Aviso !", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If vResult <> DialogResult.Yes Then
                Exit Sub
            End If
        End If
        Me.Close()
    End Sub

    Private Sub cbxNivel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxNivel.SelectedIndexChanged
        If cbxNivel.SelectedIndex >= 0 And mNivelActivar Then
            If cbxNivel.SelectedIndex <> mNivelActual Then
                sListarPreguntas()
                sMostrarNumerosPie()
                sLeerPregunta()
                Dim vMarcar As String = drPreguntaActual("RespuestaMarcada").ToString
                If vMarcar <> String.Empty Then
                    sMarcarRespuesta(vMarcar)
                Else
                    sNumeroPieActual()
                End If
                sMostrarRespuestaEnLista()
                mNivelActual = cbxNivel.SelectedIndex
            End If
        End If
    End Sub

    Private Sub TimerRegresivo_Tick(sender As Object, e As EventArgs) Handles TimerRegresivo.Tick
        mSegundosRestantes -= 1
        mSegundosUtilizados += 1
        Dim seg = New DateTime().Add(TimeSpan.FromSeconds(mSegundosRestantes))
        lblTiempo.Text = "Tiempo Restante : " & seg.ToString("HH:mm:ss")
        If mSegundosRestantes = 0 Then
            sExamenTerminado()
            sBloquearBotonesAlternativas()
        End If
    End Sub

    Private Sub btnAnterior_Click(sender As Object, e As EventArgs) Handles btnAnterior.Click
        Dim vDesde, vHasta As Integer

        fDesdeHasta(vDesde, vHasta)
        If mPosicionActual = vDesde Then
            mPosicionActual = vHasta
        Else
            mPosicionActual -= 1
        End If

        sPreguntaClick()
    End Sub

    Private Sub btnSiguiente_Click(sender As Object, e As EventArgs) Handles btnSiguiente.Click
        Dim vDesde, vHasta As Integer

        fDesdeHasta(vDesde, vHasta)
        If mPosicionActual = vHasta Then
            mPosicionActual = vDesde
        Else
            mPosicionActual += 1
        End If

        sPreguntaClick()
    End Sub

    Private Sub btnNotaFinal_Click(sender As Object, e As EventArgs) Handles btnNotaFinal.Click
        sMostrarNota()
    End Sub

    Private Sub btnFinalizarExamen_Click(sender As Object, e As EventArgs) Handles btnFinalizarExamen.Click
        Dim vResult As DialogResult = MessageBox.Show("¿Está seguro que desea terminar el exámen?: ", "¡ Aviso !", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If vResult = DialogResult.Yes Then
            sExamenTerminado()
            sBloquearBotonesAlternativas()
            btnFinalizarExamen.Visible = False
        End If
        lblCategoria.Focus()
    End Sub

    Private Sub btnTecladoAccion_Click(sender As Object, e As EventArgs) Handles btnTecladoAccion.Click
        If mTecladoAccion = False Then
            mTecladoAccion = True
            lblTecladoAccion.Text = "Teclado: Activado"
        Else
            mTecladoAccion = False
            lblTecladoAccion.Text = "Teclado: Desactivado"
        End If
        sAjustarBotonesPreguntas()
        lblCategoria.Focus()
    End Sub

    Private Sub rbtnAlternativa_A_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAlternativa_A.CheckedChanged
        If rbtnAlternativa_A.Checked = True Then
            sMarcarRespuesta("A")
        End If
    End Sub

    Private Sub lblAlternativa_A_Click(sender As Object, e As EventArgs) Handles lblAlternativa_A.Click
        Dim vMarcado As String = drPreguntaActual("RespuestaMarcada").ToString
        If g_Modalidad = gc_Examen Then
            If mExamenTerminado = False Then
                sMarcarRespuesta("A")
            End If
        Else
            If vMarcado = String.Empty Then
                If mExamenTerminado = False Then
                    sMarcarRespuesta("A")
                End If
            End If
        End If
    End Sub

    Private Sub rbtnAlternativaImagen_A_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAlternativaImagen_A.CheckedChanged
        If rbtnAlternativaImagen_A.Checked = True Then
            sMarcarRespuesta("A")
        End If
    End Sub

    Private Sub pbxAlternativa_A_Click(sender As Object, e As EventArgs) Handles pbxAlternativa_A.Click
        Dim vMarcado As String = drPreguntaActual("RespuestaMarcada").ToString
        If g_Modalidad = gc_Examen Then
            If mExamenTerminado = False Then
                sMarcarRespuesta("A")
            End If
        Else
            If vMarcado = String.Empty Then
                If mExamenTerminado = False Then
                    sMarcarRespuesta("A")
                End If
            End If
        End If
    End Sub

    Private Sub rbtnAlternativa_B_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAlternativa_B.CheckedChanged
        If rbtnAlternativa_B.Checked = True Then
            sMarcarRespuesta("B")
        End If
    End Sub

    Private Sub lblAlternativa_B_Click(sender As Object, e As EventArgs) Handles lblAlternativa_B.Click
        Dim vMarcado As String = drPreguntaActual("RespuestaMarcada").ToString
        If g_Modalidad = gc_Examen Then
            If mExamenTerminado = False Then
                sMarcarRespuesta("B")
            End If
        Else
            If vMarcado = String.Empty Then
                If mExamenTerminado = False Then
                    sMarcarRespuesta("B")
                End If
            End If
        End If
    End Sub

    Private Sub rbtnAlternativaImagen_B_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAlternativaImagen_B.CheckedChanged
        If rbtnAlternativaImagen_B.Checked = True Then
            sMarcarRespuesta("B")
        End If
    End Sub

    Private Sub pbxAlternativa_B_Click(sender As Object, e As EventArgs) Handles pbxAlternativa_B.Click
        Dim vMarcado As String = drPreguntaActual("RespuestaMarcada").ToString
        If g_Modalidad = gc_Examen Then
            If mExamenTerminado = False Then
                sMarcarRespuesta("B")
            End If
        Else
            If vMarcado = String.Empty Then
                If mExamenTerminado = False Then
                    sMarcarRespuesta("B")
                End If
            End If
        End If
    End Sub

    Private Sub rbtnAlternativa_C_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAlternativa_C.CheckedChanged
        If rbtnAlternativa_C.Checked = True Then
            sMarcarRespuesta("C")
        End If
    End Sub

    Private Sub lblAlternativa_C_Click(sender As Object, e As EventArgs) Handles lblAlternativa_C.Click
        Dim vMarcado As String = drPreguntaActual("RespuestaMarcada").ToString
        If g_Modalidad = gc_Examen Then
            If mExamenTerminado = False Then
                sMarcarRespuesta("C")
            End If
        Else
            If vMarcado = String.Empty Then
                If mExamenTerminado = False Then
                    sMarcarRespuesta("C")
                End If
            End If
        End If
    End Sub

    Private Sub rbtnAlternativaImagen_C_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAlternativaImagen_C.CheckedChanged
        If rbtnAlternativaImagen_C.Checked = True Then
            sMarcarRespuesta("C")
        End If
    End Sub

    Private Sub pbxAlternativa_C_Click(sender As Object, e As EventArgs) Handles pbxAlternativa_C.Click
        Dim vMarcado As String = drPreguntaActual("RespuestaMarcada").ToString
        If g_Modalidad = gc_Examen Then
            If mExamenTerminado = False Then
                sMarcarRespuesta("C")
            End If
        Else
            If vMarcado = String.Empty Then
                If mExamenTerminado = False Then
                    sMarcarRespuesta("C")
                End If
            End If
        End If
    End Sub

    Private Sub rbtnAlternativa_D_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAlternativa_D.CheckedChanged
        If rbtnAlternativa_D.Checked = True Then
            sMarcarRespuesta("D")
        End If
    End Sub

    Private Sub lblAlternativa_D_Click(sender As Object, e As EventArgs) Handles lblAlternativa_D.Click
        Dim vMarcado As String = drPreguntaActual("RespuestaMarcada").ToString
        If g_Modalidad = gc_Examen Then
            If mExamenTerminado = False Then
                sMarcarRespuesta("D")
            End If
        Else
            If vMarcado = String.Empty Then
                If mExamenTerminado = False Then
                    sMarcarRespuesta("D")
                End If
            End If
        End If
    End Sub

    Private Sub rbtnAlternativaImagen_D_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnAlternativaImagen_D.CheckedChanged
        If rbtnAlternativaImagen_D.Checked = True Then
            sMarcarRespuesta("D")
        End If
    End Sub

    Private Sub pbxAlternativa_D_Click(sender As Object, e As EventArgs) Handles pbxAlternativa_D.Click
        Dim vMarcado As String = drPreguntaActual("RespuestaMarcada").ToString
        If g_Modalidad = gc_Examen Then
            If mExamenTerminado = False Then
                sMarcarRespuesta("D")
            End If
        Else
            If vMarcado = String.Empty Then
                If mExamenTerminado = False Then
                    sMarcarRespuesta("D")
                End If
            End If
        End If
    End Sub

    Private Sub panelCuerpo_Resize(sender As Object, e As EventArgs) Handles panelCuerpo.Resize
        sAjustarPanelTOP()
        sAjutarAlturaPreguntas()
        sAjustarBotonesPreguntas()
        sAjustarPanelNumeros()
    End Sub

    Private Sub sAjustarPanelTOP()
        Dim vWidth As Integer = panelTOP.Width - (pbxLogo.Width + btnNotaFinal.Width + 12)
        lblEscuela.MaximumSize = New Size(vWidth, panelTOP.Height)
        lblEscuela.MinimumSize = New Size(vWidth, panelTOP.Height)
        lblEscuela.Visible = True

        Dim vPos As Integer = panelTOP.Width - (lblCategoria.Width + 15)
        lblCategoria.Location = New Size(vPos, lblCategoria.Location.Y)
        lblCategoria.Visible = True

        Dim vWidth2 As Integer = panelCabecera.Width - 400
        lblDescripCat.MaximumSize = New Size(vWidth2, panelCabecera.Height)
        lblDescripCat.MinimumSize = New Size(vWidth2, panelCabecera.Height)
        Dim vPos2 As Integer = (panelCabecera.Width / 2) - (lblDescripCat.Width / 2)
        lblDescripCat.Location = New Size(vPos2, lblDescripCat.Location.Y)
        lblDescripCat.Visible = True
    End Sub


    Private Sub sAjutarAlturaPreguntas()
        Dim vWidth As Integer
        If panelCuerpo.VerticalScroll.Visible Then
            vWidth = panelCuerpo.Width - (panelCuerpoLateralDerecho.Width * 2) - 2
        Else
            vWidth = panelCuerpo.Width - panelCuerpoLateralDerecho.Width
        End If

        lblTema.MaximumSize = New Size(vWidth, 0)
        lblTema.MinimumSize = New Size(vWidth, 0)

        lblPregunta.MaximumSize = New Size(vWidth, 0)
        lblPregunta.MinimumSize = New Size(vWidth, 0)

        Dim vWidth2 As Integer = panelCuerpo.Width - (panelCuerpoLateralDerecho.Width * 2) - lblAlternativa_A.Location.X
        lblAlternativa_A.MaximumSize = New Size(vWidth2, 0)
        lblAlternativa_A.MinimumSize = New Size(vWidth2, 0)
        lblAlternativa_B.MaximumSize = New Size(vWidth2, 0)
        lblAlternativa_B.MinimumSize = New Size(vWidth2, 0)
        lblAlternativa_C.MaximumSize = New Size(vWidth2, 0)
        lblAlternativa_C.MinimumSize = New Size(vWidth2, 0)
        lblAlternativa_D.MaximumSize = New Size(vWidth2, 0)
        lblAlternativa_D.MinimumSize = New Size(vWidth2, 0)

        lblFundamento.MaximumSize = New Size(vWidth, 0)
        lblFundamento.MinimumSize = New Size(vWidth, 0)
    End Sub

    Private Sub sAjustarBotonesPreguntas()
        Dim vPos As Integer = (panelBotonesPie.Width / 2) - (btnFinalizarExamen.Width / 2)
        btnFinalizarExamen.Location = New Size(vPos, btnFinalizarExamen.Location.Y)

        Dim vPos2 As Integer = (panelBotonesPie.Width) - (btnFinalizarExamen.Location.X + btnFinalizarExamen.Width)
        Dim vMitad As Integer = (btnFinalizarExamen.Location.X + btnFinalizarExamen.Width) + ((vPos2 / 2) - (btnTecladoAccion.Width / 2))
        btnTecladoAccion.Location = New Size(vMitad, btnTecladoAccion.Location.Y)

        Dim vMitad2 As Integer = (btnFinalizarExamen.Location.X + btnFinalizarExamen.Width) + ((vPos2 / 2) - (lblTecladoAccion.Width / 2)) + panelBotonesPie.Padding.Left
        lblTecladoAccion.Location = New Size(vMitad2, lblTecladoAccion.Location.Y)
    End Sub

    Private Sub sAjustarPanelNumeros()
        Dim vWidth As Integer
        Dim vPosCentro As Integer

        If panelCuerpo.VerticalScroll.Visible Then
            vWidth = panelCuerpo.Width - (panelCuerpoLateralDerecho.Width * 2) - 2
        Else
            vWidth = panelCuerpo.Width - panelCuerpoLateralDerecho.Width
        End If
        If vWidth > 858 Then
            panelNumeroPreguntas.Size = New Size(858, 87)
            mNumerosFont = 12
            mNumerosSize = 40
        Else
            panelNumeroPreguntas.Size = New Size(758, 87)
            mNumerosFont = 11
            mNumerosSize = 35
        End If

        For Each pnlNum In panelNumeroPreguntas.Controls
            If TypeOf pnlNum Is Label Then
                Dim lbl As Label = pnlNum
                If lbl.Name >= 100 Then
                    Dim vFont100 As Single = mNumerosFont - 0.5
                    lbl.Font = New Font("Cambria", vFont100, FontStyle.Bold)
                    lbl.TextAlign = ContentAlignment.MiddleRight
                Else
                    lbl.Font = New Font("Cambria", mNumerosFont, FontStyle.Bold)
                    lbl.TextAlign = ContentAlignment.MiddleCenter
                End If
                lbl.Size = New Size(mNumerosSize, mNumerosSize)
            End If
        Next

        If vWidth > panelNumeroPreguntas.Width Then
            vPosCentro = ((vWidth / 2) - (panelNumeroPreguntas.Width / 2)) + panelIzquierdo.Width
        Else
            vPosCentro = (panelPie.Width / 2) - (panelNumeroPreguntas.Width / 2)
        End If
        panelNumeroPreguntas.Location = New Size(vPosCentro, 0)

    End Sub


End Class