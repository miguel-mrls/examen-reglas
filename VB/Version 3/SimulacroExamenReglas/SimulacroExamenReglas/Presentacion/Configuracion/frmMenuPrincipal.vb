Public Class frmMenuPrincipal

    Private cFunc As New cFuncionesGlobales

    Private mVentanActual As New Form

    Private mExit As Boolean = True

    Private Sub frmMenuPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblCopyright.Text = gc_Copyright & My.Application.Info.CompanyName & " " & gc_Desarrollado & My.Application.Info.Copyright

        cFunc.fCheckPermisos(PanelBotones, True)
        lblUsuario.Text = g_Usuario
        sAjustarPanelTOP()
    End Sub

    Private Sub frmMenuPrincipal_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If mExit = True Then
            Application.Exit()
        End If
    End Sub

    Private Sub sMostrarFormulario(ByVal iForms As Form)
        Try
            If mVentanActual IsNot Nothing AndAlso mVentanActual.Name = iForms.Name Then
                mVentanActual.Focus()
            Else
                mVentanActual.Close()
                iForms.TopLevel = False
                iForms.FormBorderStyle = FormBorderStyle.None
                iForms.Dock = DockStyle.Fill
                panelContenedor.Controls.Add(iForms)
                iForms.Show()

                mVentanActual = iForms
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub sAjustarPanelTOP()
        Dim vPos As Integer = panelTop.Width - (lblUsuario.Width + 15)
        lblUsuario.Location = New Size(vPos, lblUsuario.Location.Y)
        lblUsuario.Visible = True
    End Sub

    Private Sub panelContenedor_Resize(sender As Object, e As EventArgs) Handles panelContenedor.Resize
        sAjustarPanelTOP()
    End Sub

    Private Sub btnEscuela_Click(sender As Object, e As EventArgs) Handles btnEscuela.Click
        sMostrarFormulario(frmEscuela)
    End Sub

    Private Sub btnTemas_Click(sender As Object, e As EventArgs) Handles btnTemas.Click
        sMostrarFormulario(frmTema)
    End Sub

    Private Sub btnCategorias_Click(sender As Object, e As EventArgs) Handles btnCategorias.Click
        sMostrarFormulario(frmCategoria)
    End Sub

    Private Sub btnBalotario_Click(sender As Object, e As EventArgs) Handles btnBalotario.Click
        sMostrarFormulario(frmBalotario)
    End Sub

    Private Sub btnOrden_Click(sender As Object, e As EventArgs) Handles btnOrden.Click
        sMostrarFormulario(frmOrden)
    End Sub

    Private Sub btnConexion_Click(sender As Object, e As EventArgs) Handles btnConexion.Click
        sMostrarFormulario(frmConexionDB)
    End Sub

    Private Sub btnDataBase_Click(sender As Object, e As EventArgs) Handles btnDataBase.Click
        sMostrarFormulario(frmDataBase)
    End Sub

    Private Sub btnSerial_Click(sender As Object, e As EventArgs) Handles btnSerial.Click
        sMostrarFormulario(frmRegistrarSerial)
    End Sub

    Private Sub btnRoles_Click(sender As Object, e As EventArgs) Handles btnRoles.Click
        sMostrarFormulario(frmRol)
    End Sub

    Private Sub btnUsuarios_Click(sender As Object, e As EventArgs) Handles btnUsuarios.Click
        sMostrarFormulario(frmUsuario)
    End Sub




    Private Sub btnCerrarSesion_Click(sender As Object, e As EventArgs) Handles btnCerrarSesion.Click
        g_IdUsuario = 0
        g_Usuario = ""
        g_IdRol = 0
        g_Nivel = 0
        g_SalirBtnOcultar = False
        mExit = False
        frmBienvenido.Show()
        Me.Close()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        mExit = True
        Me.Close()
    End Sub


End Class