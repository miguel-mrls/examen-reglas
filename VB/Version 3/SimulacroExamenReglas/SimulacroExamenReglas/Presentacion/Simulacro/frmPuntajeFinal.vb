Public Class frmPuntajeFinal

    Public mSegundos As Integer
    Public mCorrectas As Integer
    Public mIncorrectas As Integer

    Private Sub frmPuntajeFinal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()

        lblCategoria.Text = g_Categoria

        If g_TiempoMin > 0 Then
            Dim seg = New DateTime().Add(TimeSpan.FromSeconds(mSegundos))
            lblTiempo.Text = "Tiempo: " & seg.ToString("HH:mm:ss")
            lblTiempo.Visible = True
        End If

        If g_Correctas > 0 Then
            lblRespondidas.Text = "Total Preg. Respondidas : " & (mCorrectas + mIncorrectas)
            lblCorrectos.Text = "Total Preg. Correctos : " & mCorrectas
            lblIncorrectos.Text = "Total Preg. Incorrectos : " & mIncorrectas
            If mCorrectas >= g_Correctas Then
                lblNota.Text = gc_Aprobado
                lblNota.ForeColor = Color.Lime
                pbxColor.Image = My.Resources.circulo_aprobado
            Else
                lblNota.Text = gc_Desaprobado
                lblNota.ForeColor = Color.Red
                pbxColor.Image = My.Resources.circulo_desaprobado
            End If
        End If
        sAjustarPosicion()
    End Sub

    Private Sub sInitial()
        lblCategoria.Text = ""
        lblTiempo.Text = "Tiempo: 00:00:00"
        lblTiempo.Visible = False
        lblNota.Text = "SIN NOTA"
        lblNota.ForeColor = Color.Black
        pbxColor.Image = My.Resources.circulo_transparente

        lblRespondidas.Text = ""
        lblCorrectos.Text = ""
        lblIncorrectos.Text = ""
    End Sub

    Private Sub sAjustarPosicion()
        Dim vPos As Integer = (panelCuerpo.Width / 2) - (lblNota.Width / 2)
        lblNota.Location = New Size(vPos, lblNota.Location.Y)

        Dim vPos2 As Integer = (panelCuerpo.Width / 2) - (btnVerificar.Width / 2)
        btnVerificar.Location = New Size(vPos2, btnVerificar.Location.Y)
    End Sub

    Private Sub btnVerificar_Click(sender As Object, e As EventArgs) Handles btnVerificar.Click
        Me.Close()
    End Sub

    Private Sub panelCuerpo_Resize(sender As Object, e As EventArgs) Handles panelCuerpo.Resize
        'sAjustarPosicion()
    End Sub
End Class