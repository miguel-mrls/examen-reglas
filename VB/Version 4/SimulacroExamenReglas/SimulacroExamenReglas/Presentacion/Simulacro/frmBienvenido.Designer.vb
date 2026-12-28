<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmBienvenido
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBienvenido))
        Me.panelTOP = New System.Windows.Forms.Panel()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.panelTOP_Right = New System.Windows.Forms.Panel()
        Me.panelTOP_Left = New System.Windows.Forms.Panel()
        Me.panelFondo = New System.Windows.Forms.Panel()
        Me.chbxRespuestas = New System.Windows.Forms.CheckBox()
        Me.lblEscuela = New System.Windows.Forms.Label()
        Me.PanelNombre = New System.Windows.Forms.Panel()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.pbxLogo = New System.Windows.Forms.PictureBox()
        Me.rbtnPractica = New SimulacroExamenReglas.MyRadioButton()
        Me.rbtnExamen = New SimulacroExamenReglas.MyRadioButton()
        Me.rbtnBalotario = New SimulacroExamenReglas.MyRadioButton()
        Me.panelCategorias_Fondo = New System.Windows.Forms.Panel()
        Me.panelCategorias = New System.Windows.Forms.FlowLayoutPanel()
        Me.Button16 = New System.Windows.Forms.Button()
        Me.panelCategorias_Right = New System.Windows.Forms.Panel()
        Me.panelCategorias_Left = New System.Windows.Forms.Panel()
        Me.panelPie = New System.Windows.Forms.Panel()
        Me.lblGrupo = New System.Windows.Forms.Label()
        Me.lblCopyright = New System.Windows.Forms.Label()
        Me.btnGrupo_L = New System.Windows.Forms.Button()
        Me.btnConfiguracion = New System.Windows.Forms.Button()
        Me.btnGrupo_R = New System.Windows.Forms.Button()
        Me.btnAcercaDe = New System.Windows.Forms.Button()
        Me.btnSerial = New System.Windows.Forms.Button()
        Me.panelTOP.SuspendLayout()
        Me.panelFondo.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbxLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelCategorias_Fondo.SuspendLayout()
        Me.panelCategorias.SuspendLayout()
        Me.panelPie.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelTOP
        '
        Me.panelTOP.BackColor = System.Drawing.Color.White
        Me.panelTOP.Controls.Add(Me.lblTitulo)
        Me.panelTOP.Controls.Add(Me.panelTOP_Right)
        Me.panelTOP.Controls.Add(Me.panelTOP_Left)
        Me.panelTOP.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTOP.Location = New System.Drawing.Point(8, 9)
        Me.panelTOP.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panelTOP.Name = "panelTOP"
        Me.panelTOP.Padding = New System.Windows.Forms.Padding(0, 8, 0, 8)
        Me.panelTOP.Size = New System.Drawing.Size(572, 75)
        Me.panelTOP.TabIndex = 0
        '
        'lblTitulo
        '
        Me.lblTitulo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitulo.ForeColor = System.Drawing.Color.Black
        Me.lblTitulo.Location = New System.Drawing.Point(67, 8)
        Me.lblTitulo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTitulo.MinimumSize = New System.Drawing.Size(436, 0)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(436, 57)
        Me.lblTitulo.TabIndex = 2
        Me.lblTitulo.Text = "SIMULACRO DE PREGUNTAS PARA LA EVALUACIÓN DE" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "CONOCIMIENTOS EN LA CONDUCCIÓN PARA" &
    " " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "POSTULANTES A LICENCIAS DE CONDUCIR"
        Me.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'panelTOP_Right
        '
        Me.panelTOP_Right.BackColor = System.Drawing.Color.White
        Me.panelTOP_Right.Dock = System.Windows.Forms.DockStyle.Right
        Me.panelTOP_Right.Location = New System.Drawing.Point(505, 8)
        Me.panelTOP_Right.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panelTOP_Right.Name = "panelTOP_Right"
        Me.panelTOP_Right.Size = New System.Drawing.Size(67, 59)
        Me.panelTOP_Right.TabIndex = 1
        '
        'panelTOP_Left
        '
        Me.panelTOP_Left.BackColor = System.Drawing.Color.White
        Me.panelTOP_Left.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelTOP_Left.Location = New System.Drawing.Point(0, 8)
        Me.panelTOP_Left.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panelTOP_Left.Name = "panelTOP_Left"
        Me.panelTOP_Left.Size = New System.Drawing.Size(67, 59)
        Me.panelTOP_Left.TabIndex = 0
        '
        'panelFondo
        '
        Me.panelFondo.BackColor = System.Drawing.Color.White
        Me.panelFondo.Controls.Add(Me.chbxRespuestas)
        Me.panelFondo.Controls.Add(Me.lblEscuela)
        Me.panelFondo.Controls.Add(Me.PanelNombre)
        Me.panelFondo.Controls.Add(Me.txtNombre)
        Me.panelFondo.Controls.Add(Me.Label1)
        Me.panelFondo.Controls.Add(Me.PictureBox2)
        Me.panelFondo.Controls.Add(Me.PictureBox1)
        Me.panelFondo.Controls.Add(Me.pbxLogo)
        Me.panelFondo.Controls.Add(Me.rbtnPractica)
        Me.panelFondo.Controls.Add(Me.rbtnExamen)
        Me.panelFondo.Controls.Add(Me.rbtnBalotario)
        Me.panelFondo.Controls.Add(Me.panelCategorias_Fondo)
        Me.panelFondo.Controls.Add(Me.panelPie)
        Me.panelFondo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelFondo.Location = New System.Drawing.Point(8, 9)
        Me.panelFondo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panelFondo.Name = "panelFondo"
        Me.panelFondo.Size = New System.Drawing.Size(572, 459)
        Me.panelFondo.TabIndex = 1
        '
        'chbxRespuestas
        '
        Me.chbxRespuestas.AutoSize = True
        Me.chbxRespuestas.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.chbxRespuestas.Location = New System.Drawing.Point(454, 168)
        Me.chbxRespuestas.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.chbxRespuestas.Name = "chbxRespuestas"
        Me.chbxRespuestas.Size = New System.Drawing.Size(95, 20)
        Me.chbxRespuestas.TabIndex = 62
        Me.chbxRespuestas.Text = "Respuestas"
        Me.chbxRespuestas.UseVisualStyleBackColor = True
        '
        'lblEscuela
        '
        Me.lblEscuela.AutoSize = True
        Me.lblEscuela.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEscuela.Location = New System.Drawing.Point(31, 84)
        Me.lblEscuela.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblEscuela.MaximumSize = New System.Drawing.Size(372, 0)
        Me.lblEscuela.Name = "lblEscuela"
        Me.lblEscuela.Size = New System.Drawing.Size(74, 19)
        Me.lblEscuela.TabIndex = 61
        Me.lblEscuela.Text = "ESCUELA"
        '
        'PanelNombre
        '
        Me.PanelNombre.BackColor = System.Drawing.Color.Black
        Me.PanelNombre.Font = New System.Drawing.Font("Constantia", 11.0!)
        Me.PanelNombre.Location = New System.Drawing.Point(172, 249)
        Me.PanelNombre.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.PanelNombre.Name = "PanelNombre"
        Me.PanelNombre.Size = New System.Drawing.Size(233, 2)
        Me.PanelNombre.TabIndex = 60
        '
        'txtNombre
        '
        Me.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtNombre.Font = New System.Drawing.Font("Cambria", 13.0!)
        Me.txtNombre.ForeColor = System.Drawing.Color.Black
        Me.txtNombre.Location = New System.Drawing.Point(172, 230)
        Me.txtNombre.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtNombre.MaxLength = 20
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(233, 21)
        Me.txtNombre.TabIndex = 59
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(86, 233)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 17)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Postulante:"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.SimulacroExamenReglas.My.Resources.Resources.licencia_de_conducir
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(34, 226)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(48, 30)
        Me.PictureBox2.TabIndex = 22
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.SimulacroExamenReglas.My.Resources.Resources.prueba
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(424, 84)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(94, 56)
        Me.PictureBox1.TabIndex = 21
        Me.PictureBox1.TabStop = False
        '
        'pbxLogo
        '
        Me.pbxLogo.Location = New System.Drawing.Point(34, 106)
        Me.pbxLogo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.pbxLogo.Name = "pbxLogo"
        Me.pbxLogo.Size = New System.Drawing.Size(372, 115)
        Me.pbxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbxLogo.TabIndex = 20
        Me.pbxLogo.TabStop = False
        '
        'rbtnPractica
        '
        Me.rbtnPractica.AutoSize = True
        Me.rbtnPractica.CheckColor = System.Drawing.Color.Red
        Me.rbtnPractica.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnPractica.ForeColor = System.Drawing.Color.Black
        Me.rbtnPractica.Location = New System.Drawing.Point(424, 188)
        Me.rbtnPractica.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rbtnPractica.Name = "rbtnPractica"
        Me.rbtnPractica.Size = New System.Drawing.Size(89, 23)
        Me.rbtnPractica.TabIndex = 2
        Me.rbtnPractica.Tag = "P"
        Me.rbtnPractica.Text = "Practica"
        Me.rbtnPractica.UnCheckColor = System.Drawing.Color.Gray
        Me.rbtnPractica.UseVisualStyleBackColor = True
        '
        'rbtnExamen
        '
        Me.rbtnExamen.AutoSize = True
        Me.rbtnExamen.CheckColor = System.Drawing.Color.Red
        Me.rbtnExamen.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnExamen.ForeColor = System.Drawing.Color.Black
        Me.rbtnExamen.Location = New System.Drawing.Point(424, 215)
        Me.rbtnExamen.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rbtnExamen.Name = "rbtnExamen"
        Me.rbtnExamen.Size = New System.Drawing.Size(85, 23)
        Me.rbtnExamen.TabIndex = 2
        Me.rbtnExamen.Tag = "E"
        Me.rbtnExamen.Text = "Exámen"
        Me.rbtnExamen.UnCheckColor = System.Drawing.Color.Gray
        Me.rbtnExamen.UseVisualStyleBackColor = True
        '
        'rbtnBalotario
        '
        Me.rbtnBalotario.AutoSize = True
        Me.rbtnBalotario.CheckColor = System.Drawing.Color.Red
        Me.rbtnBalotario.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnBalotario.ForeColor = System.Drawing.Color.Black
        Me.rbtnBalotario.Location = New System.Drawing.Point(424, 145)
        Me.rbtnBalotario.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rbtnBalotario.Name = "rbtnBalotario"
        Me.rbtnBalotario.Size = New System.Drawing.Size(103, 23)
        Me.rbtnBalotario.TabIndex = 2
        Me.rbtnBalotario.Tag = "B"
        Me.rbtnBalotario.Text = "Balotarios"
        Me.rbtnBalotario.UnCheckColor = System.Drawing.Color.Gray
        Me.rbtnBalotario.UseVisualStyleBackColor = True
        '
        'panelCategorias_Fondo
        '
        Me.panelCategorias_Fondo.Controls.Add(Me.panelCategorias)
        Me.panelCategorias_Fondo.Controls.Add(Me.panelCategorias_Right)
        Me.panelCategorias_Fondo.Controls.Add(Me.panelCategorias_Left)
        Me.panelCategorias_Fondo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.panelCategorias_Fondo.Location = New System.Drawing.Point(0, 272)
        Me.panelCategorias_Fondo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panelCategorias_Fondo.Name = "panelCategorias_Fondo"
        Me.panelCategorias_Fondo.Size = New System.Drawing.Size(572, 130)
        Me.panelCategorias_Fondo.TabIndex = 1
        '
        'panelCategorias
        '
        Me.panelCategorias.AutoScroll = True
        Me.panelCategorias.Controls.Add(Me.Button16)
        Me.panelCategorias.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelCategorias.Location = New System.Drawing.Point(34, 0)
        Me.panelCategorias.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panelCategorias.Name = "panelCategorias"
        Me.panelCategorias.Padding = New System.Windows.Forms.Padding(8, 4, 4, 4)
        Me.panelCategorias.Size = New System.Drawing.Size(504, 130)
        Me.panelCategorias.TabIndex = 2
        '
        'Button16
        '
        Me.Button16.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button16.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.Button16.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button16.FlatAppearance.BorderSize = 0
        Me.Button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button16.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button16.ForeColor = System.Drawing.Color.White
        Me.Button16.Location = New System.Drawing.Point(12, 8)
        Me.Button16.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Button16.Name = "Button16"
        Me.Button16.Size = New System.Drawing.Size(150, 32)
        Me.Button16.TabIndex = 27
        Me.Button16.Text = "Categoría AIII-C"
        Me.Button16.UseVisualStyleBackColor = False
        '
        'panelCategorias_Right
        '
        Me.panelCategorias_Right.Dock = System.Windows.Forms.DockStyle.Right
        Me.panelCategorias_Right.Location = New System.Drawing.Point(538, 0)
        Me.panelCategorias_Right.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panelCategorias_Right.Name = "panelCategorias_Right"
        Me.panelCategorias_Right.Size = New System.Drawing.Size(34, 130)
        Me.panelCategorias_Right.TabIndex = 1
        '
        'panelCategorias_Left
        '
        Me.panelCategorias_Left.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelCategorias_Left.Location = New System.Drawing.Point(0, 0)
        Me.panelCategorias_Left.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panelCategorias_Left.Name = "panelCategorias_Left"
        Me.panelCategorias_Left.Size = New System.Drawing.Size(34, 130)
        Me.panelCategorias_Left.TabIndex = 0
        '
        'panelPie
        '
        Me.panelPie.Controls.Add(Me.lblGrupo)
        Me.panelPie.Controls.Add(Me.lblCopyright)
        Me.panelPie.Controls.Add(Me.btnGrupo_L)
        Me.panelPie.Controls.Add(Me.btnConfiguracion)
        Me.panelPie.Controls.Add(Me.btnGrupo_R)
        Me.panelPie.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.panelPie.Location = New System.Drawing.Point(0, 402)
        Me.panelPie.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panelPie.Name = "panelPie"
        Me.panelPie.Size = New System.Drawing.Size(572, 57)
        Me.panelPie.TabIndex = 0
        '
        'lblGrupo
        '
        Me.lblGrupo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblGrupo.AutoSize = True
        Me.lblGrupo.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrupo.ForeColor = System.Drawing.Color.Black
        Me.lblGrupo.Location = New System.Drawing.Point(468, 12)
        Me.lblGrupo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblGrupo.Name = "lblGrupo"
        Me.lblGrupo.Size = New System.Drawing.Size(53, 16)
        Me.lblGrupo.TabIndex = 23
        Me.lblGrupo.Text = "GRUPO"
        '
        'lblCopyright
        '
        Me.lblCopyright.AutoSize = True
        Me.lblCopyright.Font = New System.Drawing.Font("Cambria", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCopyright.ForeColor = System.Drawing.Color.Black
        Me.lblCopyright.Location = New System.Drawing.Point(19, 41)
        Me.lblCopyright.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCopyright.Name = "lblCopyright"
        Me.lblCopyright.Size = New System.Drawing.Size(145, 12)
        Me.lblCopyright.TabIndex = 1
        Me.lblCopyright.Text = "Todos los derechos reservados ©"
        '
        'btnGrupo_L
        '
        Me.btnGrupo_L.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnGrupo_L.BackgroundImage = Global.SimulacroExamenReglas.My.Resources.Resources.flecha_atras
        Me.btnGrupo_L.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnGrupo_L.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGrupo_L.FlatAppearance.BorderSize = 0
        Me.btnGrupo_L.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.btnGrupo_L.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGrupo_L.Location = New System.Drawing.Point(434, 3)
        Me.btnGrupo_L.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnGrupo_L.Name = "btnGrupo_L"
        Me.btnGrupo_L.Size = New System.Drawing.Size(30, 32)
        Me.btnGrupo_L.TabIndex = 22
        Me.btnGrupo_L.UseVisualStyleBackColor = False
        '
        'btnConfiguracion
        '
        Me.btnConfiguracion.BackgroundImage = Global.SimulacroExamenReglas.My.Resources.Resources.configuracion
        Me.btnConfiguracion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnConfiguracion.FlatAppearance.BorderSize = 0
        Me.btnConfiguracion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.btnConfiguracion.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnConfiguracion.Location = New System.Drawing.Point(2, 39)
        Me.btnConfiguracion.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnConfiguracion.Name = "btnConfiguracion"
        Me.btnConfiguracion.Size = New System.Drawing.Size(15, 16)
        Me.btnConfiguracion.TabIndex = 0
        Me.btnConfiguracion.UseVisualStyleBackColor = True
        '
        'btnGrupo_R
        '
        Me.btnGrupo_R.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnGrupo_R.BackgroundImage = CType(resources.GetObject("btnGrupo_R.BackgroundImage"), System.Drawing.Image)
        Me.btnGrupo_R.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnGrupo_R.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGrupo_R.FlatAppearance.BorderSize = 0
        Me.btnGrupo_R.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
        Me.btnGrupo_R.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGrupo_R.Location = New System.Drawing.Point(535, 3)
        Me.btnGrupo_R.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnGrupo_R.Name = "btnGrupo_R"
        Me.btnGrupo_R.Size = New System.Drawing.Size(30, 32)
        Me.btnGrupo_R.TabIndex = 22
        Me.btnGrupo_R.UseVisualStyleBackColor = False
        '
        'btnAcercaDe
        '
        Me.btnAcercaDe.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAcercaDe.BackgroundImage = Global.SimulacroExamenReglas.My.Resources.Resources.informacion
        Me.btnAcercaDe.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnAcercaDe.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAcercaDe.FlatAppearance.BorderSize = 0
        Me.btnAcercaDe.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAcercaDe.Location = New System.Drawing.Point(558, 9)
        Me.btnAcercaDe.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnAcercaDe.Name = "btnAcercaDe"
        Me.btnAcercaDe.Size = New System.Drawing.Size(22, 24)
        Me.btnAcercaDe.TabIndex = 0
        Me.btnAcercaDe.UseVisualStyleBackColor = True
        '
        'btnSerial
        '
        Me.btnSerial.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSerial.BackgroundImage = Global.SimulacroExamenReglas.My.Resources.Resources.informacion
        Me.btnSerial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnSerial.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSerial.FlatAppearance.BorderSize = 0
        Me.btnSerial.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSerial.Location = New System.Drawing.Point(8, 9)
        Me.btnSerial.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnSerial.Name = "btnSerial"
        Me.btnSerial.Size = New System.Drawing.Size(22, 24)
        Me.btnSerial.TabIndex = 3
        Me.btnSerial.UseVisualStyleBackColor = True
        '
        'frmBienvenido
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DodgerBlue
        Me.ClientSize = New System.Drawing.Size(588, 477)
        Me.Controls.Add(Me.btnSerial)
        Me.Controls.Add(Me.btnAcercaDe)
        Me.Controls.Add(Me.panelTOP)
        Me.Controls.Add(Me.panelFondo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(604, 495)
        Me.Name = "frmBienvenido"
        Me.Padding = New System.Windows.Forms.Padding(8, 9, 8, 9)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema"
        Me.panelTOP.ResumeLayout(False)
        Me.panelTOP.PerformLayout()
        Me.panelFondo.ResumeLayout(False)
        Me.panelFondo.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbxLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelCategorias_Fondo.ResumeLayout(False)
        Me.panelCategorias.ResumeLayout(False)
        Me.panelPie.ResumeLayout(False)
        Me.panelPie.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelTOP As Panel
    Friend WithEvents panelTOP_Left As Panel
    Friend WithEvents panelTOP_Right As Panel
    Friend WithEvents lblTitulo As Label
    Friend WithEvents panelFondo As Panel
    Friend WithEvents panelPie As Panel
    Friend WithEvents lblCopyright As Label
    Friend WithEvents btnConfiguracion As Button
    Friend WithEvents panelCategorias_Fondo As Panel
    Friend WithEvents panelCategorias_Left As Panel
    Friend WithEvents panelCategorias_Right As Panel
    Friend WithEvents panelCategorias As FlowLayoutPanel
    Friend WithEvents Button16 As Button
    Friend WithEvents rbtnBalotario As MyRadioButton
    Friend WithEvents rbtnPractica As MyRadioButton
    Friend WithEvents rbtnExamen As MyRadioButton
    Friend WithEvents pbxLogo As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblGrupo As Label
    Friend WithEvents btnGrupo_R As Button
    Friend WithEvents btnGrupo_L As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PanelNombre As Panel
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents lblEscuela As Label
    Friend WithEvents btnAcercaDe As Button
    Friend WithEvents chbxRespuestas As CheckBox
    Friend WithEvents btnSerial As Button
End Class
