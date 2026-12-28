<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmIniciarSesion
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.panelLogo = New System.Windows.Forms.Panel()
        Me.panelCuerpo = New System.Windows.Forms.Panel()
        Me.btnSalir = New System.Windows.Forms.Button()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.txtUsuario = New System.Windows.Forms.TextBox()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.pbxLogin = New System.Windows.Forms.PictureBox()
        Me.panelLogo.SuspendLayout()
        Me.panelCuerpo.SuspendLayout()
        CType(Me.pbxLogin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'panelLogo
        '
        Me.panelLogo.Controls.Add(Me.pbxLogin)
        Me.panelLogo.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelLogo.Location = New System.Drawing.Point(0, 0)
        Me.panelLogo.Name = "panelLogo"
        Me.panelLogo.Padding = New System.Windows.Forms.Padding(15)
        Me.panelLogo.Size = New System.Drawing.Size(206, 248)
        Me.panelLogo.TabIndex = 1
        '
        'panelCuerpo
        '
        Me.panelCuerpo.Controls.Add(Me.btnSalir)
        Me.panelCuerpo.Controls.Add(Me.btnLogin)
        Me.panelCuerpo.Controls.Add(Me.txtPassword)
        Me.panelCuerpo.Controls.Add(Me.txtUsuario)
        Me.panelCuerpo.Controls.Add(Me.lblTitulo)
        Me.panelCuerpo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelCuerpo.Location = New System.Drawing.Point(206, 0)
        Me.panelCuerpo.Name = "panelCuerpo"
        Me.panelCuerpo.Size = New System.Drawing.Size(367, 248)
        Me.panelCuerpo.TabIndex = 0
        '
        'btnSalir
        '
        Me.btnSalir.BackColor = System.Drawing.Color.White
        Me.btnSalir.FlatAppearance.BorderSize = 0
        Me.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSalir.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalir.ForeColor = System.Drawing.Color.Black
        Me.btnSalir.Location = New System.Drawing.Point(103, 191)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(177, 40)
        Me.btnSalir.TabIndex = 2
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.UseVisualStyleBackColor = False
        '
        'btnLogin
        '
        Me.btnLogin.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnLogin.FlatAppearance.BorderSize = 0
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogin.ForeColor = System.Drawing.Color.White
        Me.btnLogin.Location = New System.Drawing.Point(103, 145)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(177, 40)
        Me.btnLogin.TabIndex = 5
        Me.btnLogin.Text = "Iniciar Sesion"
        Me.btnLogin.UseVisualStyleBackColor = False
        '
        'txtPassword
        '
        Me.txtPassword.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.ForeColor = System.Drawing.Color.Black
        Me.txtPassword.Location = New System.Drawing.Point(43, 100)
        Me.txtPassword.MaxLength = 20
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(277, 27)
        Me.txtPassword.TabIndex = 4
        '
        'txtUsuario
        '
        Me.txtUsuario.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsuario.ForeColor = System.Drawing.Color.Black
        Me.txtUsuario.Location = New System.Drawing.Point(43, 50)
        Me.txtUsuario.MaxLength = 20
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.Size = New System.Drawing.Size(277, 29)
        Me.txtUsuario.TabIndex = 3
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Cambria", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.Location = New System.Drawing.Point(138, 9)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(82, 28)
        Me.lblTitulo.TabIndex = 1
        Me.lblTitulo.Text = "LOGIN"
        '
        'pbxLogin
        '
        Me.pbxLogin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbxLogin.Image = Global.SimulacroExamenReglas.My.Resources.Resources.Iniciar_Sesion
        Me.pbxLogin.Location = New System.Drawing.Point(15, 15)
        Me.pbxLogin.Name = "pbxLogin"
        Me.pbxLogin.Size = New System.Drawing.Size(176, 218)
        Me.pbxLogin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbxLogin.TabIndex = 0
        Me.pbxLogin.TabStop = False
        '
        'frmIniciarSesion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(573, 248)
        Me.Controls.Add(Me.panelCuerpo)
        Me.Controls.Add(Me.panelLogo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmIniciarSesion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Iniciar Sesion"
        Me.panelLogo.ResumeLayout(False)
        Me.panelCuerpo.ResumeLayout(False)
        Me.panelCuerpo.PerformLayout()
        CType(Me.pbxLogin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pbxLogin As PictureBox
    Friend WithEvents panelLogo As Panel
    Friend WithEvents panelCuerpo As Panel
    Friend WithEvents btnLogin As Button
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents lblTitulo As Label
    Friend WithEvents btnSalir As Button
End Class
