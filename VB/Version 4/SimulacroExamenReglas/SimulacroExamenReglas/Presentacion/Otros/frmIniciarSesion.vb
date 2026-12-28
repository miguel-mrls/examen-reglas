Public Class frmIniciarSesion

    Private NegConex As New nConexion

    Private mConfig As Boolean = False

    Private Sub frmIniciarSesion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sInitial()
        sAjustarPosicion()
    End Sub

    Private Sub frmIniciarSesion_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If mConfig = False Then
            frmBienvenido.Show()
        End If
    End Sub

    Private Sub panelCuerpo_Resize(sender As Object, e As EventArgs) Handles panelCuerpo.Resize
        sAjustarPosicion()
    End Sub

    Private Sub sInitial()
        g_IdUsuario = 0
        g_Usuario = ""
        g_IdRol = 0
        g_Nivel = 0
        txtUsuario.Text = gc_Usuario
        txtPassword.Text = gc_Contraseña
        sLeaveUsuario()
        sLeavePassword()
        btnSalir.Focus()
    End Sub

    Private Sub sLeaveUsuario()
        txtUsuario.Text = gc_Usuario
        txtUsuario.ForeColor = Color.DimGray
    End Sub

    Private Sub sLeavePassword()
        txtPassword.Text = gc_Contraseña
        txtPassword.ForeColor = Color.DimGray
        txtPassword.UseSystemPasswordChar = False
    End Sub

    Private Sub sEnterUsuario()
        txtUsuario.Clear()
        txtUsuario.ForeColor = Color.Black
    End Sub

    Private Sub sEnterPassword()
        txtPassword.Clear()
        txtPassword.ForeColor = Color.Black
        txtPassword.UseSystemPasswordChar = True
    End Sub

    Private Sub sAjustarPosicion()
        Dim vPos As Integer = (panelCuerpo.Width / 2) - (txtUsuario.Width / 2)
        txtUsuario.Location = New Size(vPos, txtUsuario.Location.Y)

        Dim vPos2 As Integer = (panelCuerpo.Width / 2) - (txtPassword.Width / 2)
        txtPassword.Location = New Size(vPos2, txtPassword.Location.Y)


        Dim vPos3 As Integer = (panelCuerpo.Width / 2) - (lblTitulo.Width / 2)
        lblTitulo.Location = New Size(vPos3, lblTitulo.Location.Y)

        Dim vPos4 As Integer = (panelCuerpo.Width / 2) - (btnLogin.Width / 2)
        btnLogin.Location = New Size(vPos4, btnLogin.Location.Y)

        Dim vPos5 As Integer = (panelCuerpo.Width / 2) - (btnSalir.Width / 2)
        btnSalir.Location = New Size(vPos5, btnSalir.Location.Y)
    End Sub

    Private Sub sLogin()
        If txtUsuario.Text.Trim = String.Empty Or txtUsuario.Text = gc_Usuario Then
            MessageBox.Show("Falta ingresar datos", "Login", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtUsuario.Clear()
            txtUsuario.Focus()
            Exit Sub
        End If
        If txtPassword.Text.Trim = String.Empty Or txtPassword.Text = gc_Contraseña Then
            MessageBox.Show("Falta ingresar datos", "Login", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtPassword.Clear()
            txtPassword.Focus()
            Exit Sub
        End If
        g_IdUsuario = 0
        g_Usuario = ""
        g_IdRol = 0
        g_Nivel = 0
        sValidarUsuario()
    End Sub

    Private Sub sValidarUsuario()
        Dim NegUsuario As New nUsuario
        Dim dts As New eUsuario
        Try
            If NegConex.ConexionAbrir = False Then
                MessageBox.Show("Error al establecer conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            dts.Usuario = txtUsuario.Text.Trim
            dts.Contraseña = txtPassword.Text.Trim
            dts = NegUsuario.UsuarioValidar(dts)
            If dts.IdUsuario = 0 Then
                MessageBox.Show("Datos incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If dts.MsgError <> "" Then
                MessageBox.Show(dts.MsgError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            g_IdUsuario = dts.IdUsuario
            g_Usuario = dts.Usuario
            g_IdRol = dts.IdRol
            g_Nivel = dts.Nivel
            g_SalirBtnOcultar = True

            mConfig = True
            Dim Menu As New frmMenuPrincipal
            Menu.StartPosition = FormStartPosition.CenterScreen
            Menu.Show()
            Me.Close()

        Catch ex As Exception
        Finally
            If NegConex.ConexionCerrar = False Then
                MessageBox.Show("Error al cerrar conexion con la Base de Datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, KeyData As Keys) As Boolean
        Dim vActiveFor As Control = Me.ActiveControl
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is Me)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelLogo)) Then
            sEventoTeclado(KeyData)
        End If
        If ((Not vActiveFor Is Nothing) AndAlso (vActiveFor.Parent Is panelCuerpo)) Then
            sEventoTeclado(KeyData)
        End If
        Return MyBase.ProcessCmdKey(msg, KeyData)
    End Function

    Private Sub sEventoTeclado(ByVal iKeyData As Keys)
        If iKeyData = Keys.Enter Then
            sLogin()
        End If
    End Sub

    Private Sub txtUsuario_Enter(sender As Object, e As EventArgs) Handles txtUsuario.Enter
        If txtUsuario.Text = gc_Usuario Then
            sEnterUsuario()
        End If
    End Sub

    Private Sub txtUsuario_Leave(sender As Object, e As EventArgs) Handles txtUsuario.Leave
        If txtUsuario.Text = String.Empty Then
            sLeaveUsuario()
        End If
    End Sub

    Private Sub txtPassword_Enter(sender As Object, e As EventArgs) Handles txtPassword.Enter
        If txtPassword.Text = gc_Contraseña Then
            sEnterPassword()
        End If
    End Sub

    Private Sub txtPassword_Leave(sender As Object, e As EventArgs) Handles txtPassword.Leave
        If txtPassword.Text = String.Empty Then
            sLeavePassword()
        End If
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        sLogin()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        mConfig = False
        frmBienvenido.Show()
        Me.Close()
    End Sub

End Class