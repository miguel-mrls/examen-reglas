<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMenuPrincipal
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
        Me.panelTop = New System.Windows.Forms.Panel()
        Me.lblUsuario = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblCopyright = New System.Windows.Forms.Label()
        Me.panelLateralIzquierdo = New System.Windows.Forms.Panel()
        Me.PanelBotones = New System.Windows.Forms.Panel()
        Me.Splitter10 = New System.Windows.Forms.Splitter()
        Me.btnUsuarios = New System.Windows.Forms.Button()
        Me.Splitter11 = New System.Windows.Forms.Splitter()
        Me.btnRoles = New System.Windows.Forms.Button()
        Me.Splitter12 = New System.Windows.Forms.Splitter()
        Me.btnSerial = New System.Windows.Forms.Button()
        Me.btnCerrarSesion = New System.Windows.Forms.Button()
        Me.Splitter8 = New System.Windows.Forms.Splitter()
        Me.btnSalir = New System.Windows.Forms.Button()
        Me.Splitter9 = New System.Windows.Forms.Splitter()
        Me.Splitter7 = New System.Windows.Forms.Splitter()
        Me.btnDataBase = New System.Windows.Forms.Button()
        Me.Splitter6 = New System.Windows.Forms.Splitter()
        Me.btnConexion = New System.Windows.Forms.Button()
        Me.Splitter5 = New System.Windows.Forms.Splitter()
        Me.btnOrden = New System.Windows.Forms.Button()
        Me.Splitter4 = New System.Windows.Forms.Splitter()
        Me.btnBalotario = New System.Windows.Forms.Button()
        Me.Splitter3 = New System.Windows.Forms.Splitter()
        Me.btnCategorias = New System.Windows.Forms.Button()
        Me.Splitter2 = New System.Windows.Forms.Splitter()
        Me.btnTemas = New System.Windows.Forms.Button()
        Me.Splitter1 = New System.Windows.Forms.Splitter()
        Me.btnEscuela = New System.Windows.Forms.Button()
        Me.panelLogo = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.panelContenedor = New System.Windows.Forms.Panel()
        Me.panelTop.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.panelLateralIzquierdo.SuspendLayout()
        Me.PanelBotones.SuspendLayout()
        Me.panelLogo.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'panelTop
        '
        Me.panelTop.Controls.Add(Me.lblUsuario)
        Me.panelTop.Controls.Add(Me.Label1)
        Me.panelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTop.Location = New System.Drawing.Point(0, 0)
        Me.panelTop.Margin = New System.Windows.Forms.Padding(2)
        Me.panelTop.Name = "panelTop"
        Me.panelTop.Size = New System.Drawing.Size(1018, 28)
        Me.panelTop.TabIndex = 1
        '
        'lblUsuario
        '
        Me.lblUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUsuario.AutoSize = True
        Me.lblUsuario.Font = New System.Drawing.Font("Cambria", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsuario.Location = New System.Drawing.Point(921, 4)
        Me.lblUsuario.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblUsuario.Name = "lblUsuario"
        Me.lblUsuario.Size = New System.Drawing.Size(94, 23)
        Me.lblUsuario.TabIndex = 1
        Me.lblUsuario.Text = "USUARIO"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Cambria", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(9, 4)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(166, 23)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "CONFIGURACION"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblCopyright)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 585)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.Panel1.Size = New System.Drawing.Size(1018, 24)
        Me.Panel1.TabIndex = 2
        '
        'lblCopyright
        '
        Me.lblCopyright.AutoSize = True
        Me.lblCopyright.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblCopyright.Font = New System.Drawing.Font("Cambria", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCopyright.Location = New System.Drawing.Point(15, 0)
        Me.lblCopyright.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCopyright.Name = "lblCopyright"
        Me.lblCopyright.Padding = New System.Windows.Forms.Padding(0, 4, 0, 4)
        Me.lblCopyright.Size = New System.Drawing.Size(177, 22)
        Me.lblCopyright.TabIndex = 1
        Me.lblCopyright.Text = "Todos los derechos reservados ©"
        Me.lblCopyright.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'panelLateralIzquierdo
        '
        Me.panelLateralIzquierdo.Controls.Add(Me.PanelBotones)
        Me.panelLateralIzquierdo.Controls.Add(Me.panelLogo)
        Me.panelLateralIzquierdo.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelLateralIzquierdo.Location = New System.Drawing.Point(0, 28)
        Me.panelLateralIzquierdo.Margin = New System.Windows.Forms.Padding(2)
        Me.panelLateralIzquierdo.Name = "panelLateralIzquierdo"
        Me.panelLateralIzquierdo.Size = New System.Drawing.Size(164, 557)
        Me.panelLateralIzquierdo.TabIndex = 3
        '
        'PanelBotones
        '
        Me.PanelBotones.AutoScroll = True
        Me.PanelBotones.Controls.Add(Me.Splitter10)
        Me.PanelBotones.Controls.Add(Me.btnUsuarios)
        Me.PanelBotones.Controls.Add(Me.Splitter11)
        Me.PanelBotones.Controls.Add(Me.btnRoles)
        Me.PanelBotones.Controls.Add(Me.Splitter12)
        Me.PanelBotones.Controls.Add(Me.btnSerial)
        Me.PanelBotones.Controls.Add(Me.btnCerrarSesion)
        Me.PanelBotones.Controls.Add(Me.Splitter8)
        Me.PanelBotones.Controls.Add(Me.btnSalir)
        Me.PanelBotones.Controls.Add(Me.Splitter9)
        Me.PanelBotones.Controls.Add(Me.Splitter7)
        Me.PanelBotones.Controls.Add(Me.btnDataBase)
        Me.PanelBotones.Controls.Add(Me.Splitter6)
        Me.PanelBotones.Controls.Add(Me.btnConexion)
        Me.PanelBotones.Controls.Add(Me.Splitter5)
        Me.PanelBotones.Controls.Add(Me.btnOrden)
        Me.PanelBotones.Controls.Add(Me.Splitter4)
        Me.PanelBotones.Controls.Add(Me.btnBalotario)
        Me.PanelBotones.Controls.Add(Me.Splitter3)
        Me.PanelBotones.Controls.Add(Me.btnCategorias)
        Me.PanelBotones.Controls.Add(Me.Splitter2)
        Me.PanelBotones.Controls.Add(Me.btnTemas)
        Me.PanelBotones.Controls.Add(Me.Splitter1)
        Me.PanelBotones.Controls.Add(Me.btnEscuela)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelBotones.Location = New System.Drawing.Point(0, 146)
        Me.PanelBotones.Margin = New System.Windows.Forms.Padding(2)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Padding = New System.Windows.Forms.Padding(4)
        Me.PanelBotones.Size = New System.Drawing.Size(164, 411)
        Me.PanelBotones.TabIndex = 1
        '
        'Splitter10
        '
        Me.Splitter10.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter10.Enabled = False
        Me.Splitter10.Location = New System.Drawing.Point(4, 396)
        Me.Splitter10.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter10.Name = "Splitter10"
        Me.Splitter10.Size = New System.Drawing.Size(139, 8)
        Me.Splitter10.TabIndex = 29
        Me.Splitter10.TabStop = False
        '
        'btnUsuarios
        '
        Me.btnUsuarios.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnUsuarios.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnUsuarios.FlatAppearance.BorderSize = 0
        Me.btnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUsuarios.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUsuarios.ForeColor = System.Drawing.Color.White
        Me.btnUsuarios.Location = New System.Drawing.Point(4, 364)
        Me.btnUsuarios.Margin = New System.Windows.Forms.Padding(2)
        Me.btnUsuarios.Name = "btnUsuarios"
        Me.btnUsuarios.Size = New System.Drawing.Size(139, 32)
        Me.btnUsuarios.TabIndex = 28
        Me.btnUsuarios.Tag = "44"
        Me.btnUsuarios.Text = "Usuarios"
        Me.btnUsuarios.UseVisualStyleBackColor = False
        '
        'Splitter11
        '
        Me.Splitter11.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter11.Enabled = False
        Me.Splitter11.Location = New System.Drawing.Point(4, 356)
        Me.Splitter11.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter11.Name = "Splitter11"
        Me.Splitter11.Size = New System.Drawing.Size(139, 8)
        Me.Splitter11.TabIndex = 27
        Me.Splitter11.TabStop = False
        '
        'btnRoles
        '
        Me.btnRoles.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnRoles.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnRoles.FlatAppearance.BorderSize = 0
        Me.btnRoles.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRoles.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRoles.ForeColor = System.Drawing.Color.White
        Me.btnRoles.Location = New System.Drawing.Point(4, 324)
        Me.btnRoles.Margin = New System.Windows.Forms.Padding(2)
        Me.btnRoles.Name = "btnRoles"
        Me.btnRoles.Size = New System.Drawing.Size(139, 32)
        Me.btnRoles.TabIndex = 26
        Me.btnRoles.Tag = "54"
        Me.btnRoles.Text = "Roles"
        Me.btnRoles.UseVisualStyleBackColor = False
        '
        'Splitter12
        '
        Me.Splitter12.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter12.Enabled = False
        Me.Splitter12.Location = New System.Drawing.Point(4, 316)
        Me.Splitter12.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter12.Name = "Splitter12"
        Me.Splitter12.Size = New System.Drawing.Size(139, 8)
        Me.Splitter12.TabIndex = 23
        Me.Splitter12.TabStop = False
        '
        'btnSerial
        '
        Me.btnSerial.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnSerial.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnSerial.FlatAppearance.BorderSize = 0
        Me.btnSerial.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSerial.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSerial.ForeColor = System.Drawing.Color.White
        Me.btnSerial.Location = New System.Drawing.Point(4, 284)
        Me.btnSerial.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSerial.Name = "btnSerial"
        Me.btnSerial.Size = New System.Drawing.Size(139, 32)
        Me.btnSerial.TabIndex = 22
        Me.btnSerial.Tag = "51"
        Me.btnSerial.Text = "Serial"
        Me.btnSerial.UseVisualStyleBackColor = False
        '
        'btnCerrarSesion
        '
        Me.btnCerrarSesion.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnCerrarSesion.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnCerrarSesion.FlatAppearance.BorderSize = 0
        Me.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCerrarSesion.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCerrarSesion.ForeColor = System.Drawing.Color.White
        Me.btnCerrarSesion.Location = New System.Drawing.Point(4, 400)
        Me.btnCerrarSesion.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCerrarSesion.Name = "btnCerrarSesion"
        Me.btnCerrarSesion.Size = New System.Drawing.Size(139, 32)
        Me.btnCerrarSesion.TabIndex = 14
        Me.btnCerrarSesion.Text = "Cerrar Sesion"
        Me.btnCerrarSesion.UseVisualStyleBackColor = False
        '
        'Splitter8
        '
        Me.Splitter8.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter8.Enabled = False
        Me.Splitter8.Location = New System.Drawing.Point(4, 432)
        Me.Splitter8.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter8.Name = "Splitter8"
        Me.Splitter8.Size = New System.Drawing.Size(139, 8)
        Me.Splitter8.TabIndex = 15
        Me.Splitter8.TabStop = False
        '
        'btnSalir
        '
        Me.btnSalir.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnSalir.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnSalir.FlatAppearance.BorderSize = 0
        Me.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSalir.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalir.ForeColor = System.Drawing.Color.White
        Me.btnSalir.Location = New System.Drawing.Point(4, 440)
        Me.btnSalir.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(139, 32)
        Me.btnSalir.TabIndex = 16
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.UseVisualStyleBackColor = False
        '
        'Splitter9
        '
        Me.Splitter9.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Splitter9.Enabled = False
        Me.Splitter9.Location = New System.Drawing.Point(4, 472)
        Me.Splitter9.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter9.Name = "Splitter9"
        Me.Splitter9.Size = New System.Drawing.Size(139, 8)
        Me.Splitter9.TabIndex = 17
        Me.Splitter9.TabStop = False
        '
        'Splitter7
        '
        Me.Splitter7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter7.Enabled = False
        Me.Splitter7.Location = New System.Drawing.Point(4, 276)
        Me.Splitter7.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter7.Name = "Splitter7"
        Me.Splitter7.Size = New System.Drawing.Size(139, 8)
        Me.Splitter7.TabIndex = 13
        Me.Splitter7.TabStop = False
        '
        'btnDataBase
        '
        Me.btnDataBase.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnDataBase.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnDataBase.FlatAppearance.BorderSize = 0
        Me.btnDataBase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDataBase.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDataBase.ForeColor = System.Drawing.Color.White
        Me.btnDataBase.Location = New System.Drawing.Point(4, 244)
        Me.btnDataBase.Margin = New System.Windows.Forms.Padding(2)
        Me.btnDataBase.Name = "btnDataBase"
        Me.btnDataBase.Size = New System.Drawing.Size(139, 32)
        Me.btnDataBase.TabIndex = 12
        Me.btnDataBase.Tag = "38"
        Me.btnDataBase.Text = "Base de Datos"
        Me.btnDataBase.UseVisualStyleBackColor = False
        '
        'Splitter6
        '
        Me.Splitter6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter6.Enabled = False
        Me.Splitter6.Location = New System.Drawing.Point(4, 236)
        Me.Splitter6.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter6.Name = "Splitter6"
        Me.Splitter6.Size = New System.Drawing.Size(139, 8)
        Me.Splitter6.TabIndex = 11
        Me.Splitter6.TabStop = False
        '
        'btnConexion
        '
        Me.btnConexion.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnConexion.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnConexion.FlatAppearance.BorderSize = 0
        Me.btnConexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnConexion.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnConexion.ForeColor = System.Drawing.Color.White
        Me.btnConexion.Location = New System.Drawing.Point(4, 204)
        Me.btnConexion.Margin = New System.Windows.Forms.Padding(2)
        Me.btnConexion.Name = "btnConexion"
        Me.btnConexion.Size = New System.Drawing.Size(139, 32)
        Me.btnConexion.TabIndex = 10
        Me.btnConexion.Tag = "31"
        Me.btnConexion.Text = "Conexion"
        Me.btnConexion.UseVisualStyleBackColor = False
        '
        'Splitter5
        '
        Me.Splitter5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter5.Enabled = False
        Me.Splitter5.Location = New System.Drawing.Point(4, 196)
        Me.Splitter5.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter5.Name = "Splitter5"
        Me.Splitter5.Size = New System.Drawing.Size(139, 8)
        Me.Splitter5.TabIndex = 9
        Me.Splitter5.TabStop = False
        '
        'btnOrden
        '
        Me.btnOrden.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnOrden.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnOrden.FlatAppearance.BorderSize = 0
        Me.btnOrden.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOrden.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOrden.ForeColor = System.Drawing.Color.White
        Me.btnOrden.Location = New System.Drawing.Point(4, 164)
        Me.btnOrden.Margin = New System.Windows.Forms.Padding(2)
        Me.btnOrden.Name = "btnOrden"
        Me.btnOrden.Size = New System.Drawing.Size(139, 32)
        Me.btnOrden.TabIndex = 8
        Me.btnOrden.Tag = "25"
        Me.btnOrden.Text = "Orden"
        Me.btnOrden.UseVisualStyleBackColor = False
        '
        'Splitter4
        '
        Me.Splitter4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter4.Enabled = False
        Me.Splitter4.Location = New System.Drawing.Point(4, 156)
        Me.Splitter4.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter4.Name = "Splitter4"
        Me.Splitter4.Size = New System.Drawing.Size(139, 8)
        Me.Splitter4.TabIndex = 7
        Me.Splitter4.TabStop = False
        '
        'btnBalotario
        '
        Me.btnBalotario.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnBalotario.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnBalotario.FlatAppearance.BorderSize = 0
        Me.btnBalotario.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBalotario.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBalotario.ForeColor = System.Drawing.Color.White
        Me.btnBalotario.Location = New System.Drawing.Point(4, 124)
        Me.btnBalotario.Margin = New System.Windows.Forms.Padding(2)
        Me.btnBalotario.Name = "btnBalotario"
        Me.btnBalotario.Size = New System.Drawing.Size(139, 32)
        Me.btnBalotario.TabIndex = 6
        Me.btnBalotario.Tag = "17"
        Me.btnBalotario.Text = "Balotario"
        Me.btnBalotario.UseVisualStyleBackColor = False
        '
        'Splitter3
        '
        Me.Splitter3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter3.Enabled = False
        Me.Splitter3.Location = New System.Drawing.Point(4, 116)
        Me.Splitter3.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter3.Name = "Splitter3"
        Me.Splitter3.Size = New System.Drawing.Size(139, 8)
        Me.Splitter3.TabIndex = 5
        Me.Splitter3.TabStop = False
        '
        'btnCategorias
        '
        Me.btnCategorias.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnCategorias.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnCategorias.FlatAppearance.BorderSize = 0
        Me.btnCategorias.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCategorias.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCategorias.ForeColor = System.Drawing.Color.White
        Me.btnCategorias.Location = New System.Drawing.Point(4, 84)
        Me.btnCategorias.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCategorias.Name = "btnCategorias"
        Me.btnCategorias.Size = New System.Drawing.Size(139, 32)
        Me.btnCategorias.TabIndex = 4
        Me.btnCategorias.Tag = "11"
        Me.btnCategorias.Text = "Categorias"
        Me.btnCategorias.UseVisualStyleBackColor = False
        '
        'Splitter2
        '
        Me.Splitter2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter2.Enabled = False
        Me.Splitter2.Location = New System.Drawing.Point(4, 76)
        Me.Splitter2.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter2.Name = "Splitter2"
        Me.Splitter2.Size = New System.Drawing.Size(139, 8)
        Me.Splitter2.TabIndex = 3
        Me.Splitter2.TabStop = False
        '
        'btnTemas
        '
        Me.btnTemas.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnTemas.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnTemas.FlatAppearance.BorderSize = 0
        Me.btnTemas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTemas.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTemas.ForeColor = System.Drawing.Color.White
        Me.btnTemas.Location = New System.Drawing.Point(4, 44)
        Me.btnTemas.Margin = New System.Windows.Forms.Padding(2)
        Me.btnTemas.Name = "btnTemas"
        Me.btnTemas.Size = New System.Drawing.Size(139, 32)
        Me.btnTemas.TabIndex = 2
        Me.btnTemas.Tag = "5"
        Me.btnTemas.Text = "Temas"
        Me.btnTemas.UseVisualStyleBackColor = False
        '
        'Splitter1
        '
        Me.Splitter1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Splitter1.Enabled = False
        Me.Splitter1.Location = New System.Drawing.Point(4, 36)
        Me.Splitter1.Margin = New System.Windows.Forms.Padding(2)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(139, 8)
        Me.Splitter1.TabIndex = 1
        Me.Splitter1.TabStop = False
        '
        'btnEscuela
        '
        Me.btnEscuela.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnEscuela.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnEscuela.FlatAppearance.BorderSize = 0
        Me.btnEscuela.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEscuela.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEscuela.ForeColor = System.Drawing.Color.White
        Me.btnEscuela.Location = New System.Drawing.Point(4, 4)
        Me.btnEscuela.Margin = New System.Windows.Forms.Padding(2)
        Me.btnEscuela.Name = "btnEscuela"
        Me.btnEscuela.Size = New System.Drawing.Size(139, 32)
        Me.btnEscuela.TabIndex = 0
        Me.btnEscuela.Tag = "1"
        Me.btnEscuela.Text = "Escuela"
        Me.btnEscuela.UseVisualStyleBackColor = False
        '
        'panelLogo
        '
        Me.panelLogo.Controls.Add(Me.PictureBox1)
        Me.panelLogo.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelLogo.Location = New System.Drawing.Point(0, 0)
        Me.panelLogo.Margin = New System.Windows.Forms.Padding(2)
        Me.panelLogo.Name = "panelLogo"
        Me.panelLogo.Padding = New System.Windows.Forms.Padding(8)
        Me.panelLogo.Size = New System.Drawing.Size(164, 146)
        Me.panelLogo.TabIndex = 0
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.Image = Global.SimulacroExamenReglas.My.Resources.Resources.icono
        Me.PictureBox1.Location = New System.Drawing.Point(8, 8)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(148, 130)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'panelContenedor
        '
        Me.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelContenedor.Location = New System.Drawing.Point(164, 28)
        Me.panelContenedor.Margin = New System.Windows.Forms.Padding(2)
        Me.panelContenedor.Name = "panelContenedor"
        Me.panelContenedor.Size = New System.Drawing.Size(854, 557)
        Me.panelContenedor.TabIndex = 4
        '
        'frmMenuPrincipal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1018, 609)
        Me.Controls.Add(Me.panelContenedor)
        Me.Controls.Add(Me.panelLateralIzquierdo)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.panelTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MinimizeBox = False
        Me.Name = "frmMenuPrincipal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configuracion"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.panelTop.ResumeLayout(False)
        Me.panelTop.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.panelLateralIzquierdo.ResumeLayout(False)
        Me.PanelBotones.ResumeLayout(False)
        Me.panelLogo.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelTop As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents panelLateralIzquierdo As Panel
    Friend WithEvents panelLogo As Panel
    Friend WithEvents PanelBotones As Panel
    Friend WithEvents btnEscuela As Button
    Friend WithEvents Splitter1 As Splitter
    Friend WithEvents Splitter9 As Splitter
    Friend WithEvents btnSalir As Button
    Friend WithEvents Splitter8 As Splitter
    Friend WithEvents btnCerrarSesion As Button
    Friend WithEvents Splitter7 As Splitter
    Friend WithEvents btnDataBase As Button
    Friend WithEvents Splitter6 As Splitter
    Friend WithEvents btnConexion As Button
    Friend WithEvents Splitter5 As Splitter
    Friend WithEvents btnOrden As Button
    Friend WithEvents Splitter4 As Splitter
    Friend WithEvents btnBalotario As Button
    Friend WithEvents Splitter3 As Splitter
    Friend WithEvents btnCategorias As Button
    Friend WithEvents Splitter2 As Splitter
    Friend WithEvents btnTemas As Button
    Friend WithEvents panelContenedor As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblCopyright As Label
    Friend WithEvents Splitter12 As Splitter
    Friend WithEvents btnSerial As Button
    Friend WithEvents Splitter10 As Splitter
    Friend WithEvents btnUsuarios As Button
    Friend WithEvents Splitter11 As Splitter
    Friend WithEvents btnRoles As Button
    Friend WithEvents lblUsuario As Label
End Class
