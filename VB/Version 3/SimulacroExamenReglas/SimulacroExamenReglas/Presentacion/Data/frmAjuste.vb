Public Class frmAjuste

    Private NegConex As New nConexion
    Private Sub frmAjuste_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sMostrarAjuste()
    End Sub

    Private Sub sInitial()
        Me.Text = My.Application.Info.Title & " - " & String.Format("Versión {0}", My.Application.Info.Version.ToString)

        nudTiempo_B.Value = nudTiempo_B.Minimum
        nudCorrectas_B.Value = nudCorrectas_B.Minimum
        chbxPreguntas_B.Checked = False
        chbxAlternativa_B.Checked = False

        nudTiempo_P.Value = nudTiempo_P.Minimum
        nudCorrectas_P.Value = nudCorrectas_P.Minimum
        chbxPreguntas_P.Checked = False
        chbxAlternativa_P.Checked = False

        nudTiempo_E.Value = nudTiempo_E.Minimum
        nudCorrectas_E.Value = nudCorrectas_E.Minimum
        chbxPreguntas_E.Checked = False
        chbxAlternativa_E.Checked = False
    End Sub

    Private Sub sDefault()
        nudTiempo_B.Value = 0
        nudCorrectas_B.Value = 0
        chbxPreguntas_B.Checked = False
        chbxAlternativa_B.Checked = False

        nudTiempo_P.Value = 40
        nudCorrectas_P.Value = 35
        chbxPreguntas_P.Checked = True
        chbxAlternativa_P.Checked = True

        nudTiempo_E.Value = 40
        nudCorrectas_E.Value = 35
        chbxPreguntas_E.Checked = True
        chbxAlternativa_E.Checked = True
        nudAlterPreg_E.Value = 5
    End Sub

    Private Sub sGuardar()
        Dim NegAjuste As New nAjuste
        Dim dts As New eAjuste
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim ListAjuste As New List(Of eAjuste)

            dts.Tipo = gc_Balotario
            dts.Tiempo_Min = nudTiempo_B.Value
            dts.Correctas = nudCorrectas_B.Value
            dts.Aleatorio_Preguntas = chbxPreguntas_B.Checked
            dts.Aleatorio_Alternativas = chbxAlternativa_B.Checked
            dts.Alternar_Preguntas = 0
            ListAjuste.Add(dts)

            Dim dtsP As New eAjuste
            dtsP.Tipo = gc_Practica
            dtsP.Tiempo_Min = nudTiempo_P.Value
            dtsP.Correctas = nudCorrectas_P.Value
            dtsP.Aleatorio_Preguntas = chbxPreguntas_P.Checked
            dtsP.Aleatorio_Alternativas = chbxAlternativa_P.Checked
            dtsP.Alternar_Preguntas = 0
            ListAjuste.Add(dtsP)

            Dim dtsE As New eAjuste
            dtsE.Tipo = gc_Examen
            dtsE.Tiempo_Min = nudTiempo_E.Value
            dtsE.Correctas = nudCorrectas_E.Value
            dtsE.Aleatorio_Preguntas = chbxPreguntas_E.Checked
            dtsE.Aleatorio_Alternativas = chbxAlternativa_E.Checked
            dtsE.Alternar_Preguntas = nudAlterPreg_E.Value
            ListAjuste.Add(dtsE)

            If NegAjuste.AjusteInsertar(dts, ListAjuste) Then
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
        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Private Sub sMostrarAjuste()
        Dim NegAjuste As New nAjuste
        Dim dts As New eAjuste
        Dim dt As New DataTable
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dt = NegAjuste.AjusteMostrar(dts)
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dt Is Nothing Then
                Exit Sub
            End If
            If dt.Rows.Count <= 0 Then
                Exit Sub
            End If

            For Each rdr As DataRow In dt.Rows
                Select Case rdr("Tipo").ToString
                    Case "B"
                        nudTiempo_B.Value = Convert.ToInt32(rdr("Tiempo_Min").ToString)
                        nudCorrectas_B.Value = Convert.ToInt32(rdr("Correctas").ToString)
                        chbxPreguntas_B.Checked = rdr("Aleatorio_Preguntas").ToString
                        chbxAlternativa_B.Checked = rdr("Aleatorio_Alternativas").ToString
                    Case "P"
                        nudTiempo_P.Value = Convert.ToInt32(rdr("Tiempo_Min").ToString)
                        nudCorrectas_P.Value = Convert.ToInt32(rdr("Correctas").ToString)
                        chbxPreguntas_P.Checked = rdr("Aleatorio_Preguntas").ToString
                        chbxAlternativa_P.Checked = rdr("Aleatorio_Alternativas").ToString
                    Case "E"
                        nudTiempo_E.Value = Convert.ToInt32(rdr("Tiempo_Min").ToString)
                        nudCorrectas_E.Value = Convert.ToInt32(rdr("Correctas").ToString)
                        chbxPreguntas_E.Checked = rdr("Aleatorio_Preguntas").ToString
                        chbxAlternativa_E.Checked = rdr("Aleatorio_Alternativas").ToString
                        nudAlterPreg_E.Value = rdr("Alternar_Preguntas").ToString
                End Select
            Next

        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    '----------------------------B O T O N E S----------------------------

    Private Sub btnDefault_Click(sender As Object, e As EventArgs) Handles btnDefault.Click
        Dim result As DialogResult = MessageBox.Show("¿Desea restablecer los ajustes por defecto?", "¡ Aviso !", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then
            Exit Sub
        End If
        sDefault()
        sGuardar()
        btnSalir.PerformClick()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        sGuardar()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        frmBienvenido.Show()
        Me.Close()
    End Sub

    Private Sub ConfiguracionesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConfiguracionesToolStripMenuItem.Click
        Dim Login As New frmIniciarSesion
        Login.StartPosition = FormStartPosition.CenterScreen
        Login.Show()
        Me.Close()
    End Sub

    Private Sub SerializacionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SerializacionToolStripMenuItem.Click
        Dim Serial As New frmRegistrarSerial
        Serial.StartPosition = FormStartPosition.CenterScreen
        Serial.ShowDialog()
    End Sub

    Private Sub SalirToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalirToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub SoftwareToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SoftwareToolStripMenuItem.Click
        Dim Acerca As New frmAcercaDeSerial
        Acerca.StartPosition = FormStartPosition.CenterScreen
        Acerca.ShowDialog()
    End Sub

    Private Sub DesarrolladorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DesarrolladorToolStripMenuItem.Click
        Dim Acerca As New frmAcercaDe
        Acerca.StartPosition = FormStartPosition.CenterScreen
        Acerca.ShowDialog()
    End Sub

End Class