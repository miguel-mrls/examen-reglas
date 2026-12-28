<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBalotarioDatos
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
        Me.PanelBotones = New System.Windows.Forms.Panel()
        Me.btnCerrar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.panelTop = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtFundamento = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtPregunta = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cbxRespuesta = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cbxTema = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cbxMateria = New System.Windows.Forms.ComboBox()
        Me.txtCodigo = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.panelCuerpo = New System.Windows.Forms.Panel()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.panelCategoria = New System.Windows.Forms.FlowLayoutPanel()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.pbxAlter_D = New System.Windows.Forms.PictureBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.pbxAlter_C = New System.Windows.Forms.PictureBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.pbxAlter_B = New System.Windows.Forms.PictureBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.pbxAlter_A = New System.Windows.Forms.PictureBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.pbxPregunta = New System.Windows.Forms.PictureBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chbxAleatoria = New System.Windows.Forms.CheckBox()
        Me.txtAlter_D = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtAlter_C = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtAlter_B = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtAlter_A = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.ofdImagen = New System.Windows.Forms.OpenFileDialog()
        Me.PanelBotones.SuspendLayout()
        Me.panelTop.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.panelCuerpo.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.pbxAlter_D, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbxAlter_C, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbxAlter_B, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbxAlter_A, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbxPregunta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelBotones
        '
        Me.PanelBotones.Controls.Add(Me.btnCerrar)
        Me.PanelBotones.Controls.Add(Me.btnEliminar)
        Me.PanelBotones.Controls.Add(Me.btnGuardar)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelBotones.Location = New System.Drawing.Point(0, 35)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Size = New System.Drawing.Size(1122, 60)
        Me.PanelBotones.TabIndex = 3
        '
        'btnCerrar
        '
        Me.btnCerrar.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnCerrar.FlatAppearance.BorderSize = 0
        Me.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCerrar.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCerrar.ForeColor = System.Drawing.Color.White
        Me.btnCerrar.Location = New System.Drawing.Point(260, 10)
        Me.btnCerrar.Name = "btnCerrar"
        Me.btnCerrar.Size = New System.Drawing.Size(118, 40)
        Me.btnCerrar.TabIndex = 0
        Me.btnCerrar.Tag = "23"
        Me.btnCerrar.Text = "Cerrar"
        Me.btnCerrar.UseVisualStyleBackColor = False
        '
        'btnEliminar
        '
        Me.btnEliminar.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnEliminar.FlatAppearance.BorderSize = 0
        Me.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEliminar.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEliminar.ForeColor = System.Drawing.Color.White
        Me.btnEliminar.Location = New System.Drawing.Point(136, 10)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(118, 40)
        Me.btnEliminar.TabIndex = 0
        Me.btnEliminar.Tag = "22"
        Me.btnEliminar.Text = "Eliminar"
        Me.btnEliminar.UseVisualStyleBackColor = False
        '
        'btnGuardar
        '
        Me.btnGuardar.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnGuardar.FlatAppearance.BorderSize = 0
        Me.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardar.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGuardar.ForeColor = System.Drawing.Color.White
        Me.btnGuardar.Location = New System.Drawing.Point(12, 10)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(118, 40)
        Me.btnGuardar.TabIndex = 0
        Me.btnGuardar.Tag = "21"
        Me.btnGuardar.Text = "Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = False
        '
        'panelTop
        '
        Me.panelTop.Controls.Add(Me.Label1)
        Me.panelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTop.Location = New System.Drawing.Point(0, 0)
        Me.panelTop.Name = "panelTop"
        Me.panelTop.Size = New System.Drawing.Size(1122, 35)
        Me.panelTop.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Cambria", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(138, 30)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "PREGUNTA"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtFundamento)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtPregunta)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.cbxRespuesta)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.cbxTema)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.cbxMateria)
        Me.GroupBox1.Controls.Add(Me.txtCodigo)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(622, 357)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos"
        '
        'txtFundamento
        '
        Me.txtFundamento.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFundamento.ForeColor = System.Drawing.Color.Black
        Me.txtFundamento.Location = New System.Drawing.Point(25, 266)
        Me.txtFundamento.Multiline = True
        Me.txtFundamento.Name = "txtFundamento"
        Me.txtFundamento.Size = New System.Drawing.Size(572, 68)
        Me.txtFundamento.TabIndex = 15
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(21, 243)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(103, 20)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Fundamento:"
        '
        'txtPregunta
        '
        Me.txtPregunta.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPregunta.ForeColor = System.Drawing.Color.Black
        Me.txtPregunta.Location = New System.Drawing.Point(25, 167)
        Me.txtPregunta.Multiline = True
        Me.txtPregunta.Name = "txtPregunta"
        Me.txtPregunta.Size = New System.Drawing.Size(572, 68)
        Me.txtPregunta.TabIndex = 11
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(21, 144)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(78, 20)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Pregunta:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(511, 85)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 20)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Respuesta:"
        '
        'cbxRespuesta
        '
        Me.cbxRespuesta.BackColor = System.Drawing.Color.WhiteSmoke
        Me.cbxRespuesta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxRespuesta.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbxRespuesta.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxRespuesta.ForeColor = System.Drawing.Color.Black
        Me.cbxRespuesta.Items.AddRange(New Object() {"A", "B", "C", "D"})
        Me.cbxRespuesta.Location = New System.Drawing.Point(515, 108)
        Me.cbxRespuesta.Name = "cbxRespuesta"
        Me.cbxRespuesta.Size = New System.Drawing.Size(82, 28)
        Me.cbxRespuesta.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(21, 85)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(48, 20)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Tema"
        '
        'cbxTema
        '
        Me.cbxTema.BackColor = System.Drawing.Color.WhiteSmoke
        Me.cbxTema.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxTema.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbxTema.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxTema.ForeColor = System.Drawing.Color.Black
        Me.cbxTema.Location = New System.Drawing.Point(25, 108)
        Me.cbxTema.Name = "cbxTema"
        Me.cbxTema.Size = New System.Drawing.Size(474, 28)
        Me.cbxTema.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(243, 25)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(69, 20)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Materia:"
        '
        'cbxMateria
        '
        Me.cbxMateria.BackColor = System.Drawing.Color.WhiteSmoke
        Me.cbxMateria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxMateria.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbxMateria.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbxMateria.ForeColor = System.Drawing.Color.Black
        Me.cbxMateria.Items.AddRange(New Object() {"Materias generales", "Materias específicas"})
        Me.cbxMateria.Location = New System.Drawing.Point(247, 48)
        Me.cbxMateria.Name = "cbxMateria"
        Me.cbxMateria.Size = New System.Drawing.Size(350, 28)
        Me.cbxMateria.TabIndex = 4
        '
        'txtCodigo
        '
        Me.txtCodigo.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodigo.ForeColor = System.Drawing.Color.Black
        Me.txtCodigo.Location = New System.Drawing.Point(25, 48)
        Me.txtCodigo.Name = "txtCodigo"
        Me.txtCodigo.ReadOnly = True
        Me.txtCodigo.Size = New System.Drawing.Size(122, 29)
        Me.txtCodigo.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(21, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(63, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Codigo:"
        '
        'panelCuerpo
        '
        Me.panelCuerpo.AutoScroll = True
        Me.panelCuerpo.Controls.Add(Me.GroupBox4)
        Me.panelCuerpo.Controls.Add(Me.GroupBox3)
        Me.panelCuerpo.Controls.Add(Me.GroupBox2)
        Me.panelCuerpo.Controls.Add(Me.Panel3)
        Me.panelCuerpo.Controls.Add(Me.GroupBox1)
        Me.panelCuerpo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelCuerpo.Location = New System.Drawing.Point(0, 95)
        Me.panelCuerpo.Name = "panelCuerpo"
        Me.panelCuerpo.Size = New System.Drawing.Size(1122, 528)
        Me.panelCuerpo.TabIndex = 5
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.panelCategoria)
        Me.GroupBox4.Location = New System.Drawing.Point(862, 6)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(5, 3, 5, 3)
        Me.GroupBox4.Size = New System.Drawing.Size(224, 886)
        Me.GroupBox4.TabIndex = 8
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Categorias"
        '
        'panelCategoria
        '
        Me.panelCategoria.AutoScroll = True
        Me.panelCategoria.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelCategoria.Location = New System.Drawing.Point(5, 18)
        Me.panelCategoria.Name = "panelCategoria"
        Me.panelCategoria.Size = New System.Drawing.Size(214, 865)
        Me.panelCategoria.TabIndex = 0
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label16)
        Me.GroupBox3.Controls.Add(Me.pbxAlter_D)
        Me.GroupBox3.Controls.Add(Me.Label15)
        Me.GroupBox3.Controls.Add(Me.pbxAlter_C)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Controls.Add(Me.pbxAlter_B)
        Me.GroupBox3.Controls.Add(Me.Label13)
        Me.GroupBox3.Controls.Add(Me.pbxAlter_A)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.pbxPregunta)
        Me.GroupBox3.Location = New System.Drawing.Point(640, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(216, 886)
        Me.GroupBox3.TabIndex = 7
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Imagenes"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(15, 709)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(110, 20)
        Me.Label16.TabIndex = 21
        Me.Label16.Text = "Alternativa D:"
        '
        'pbxAlter_D
        '
        Me.pbxAlter_D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxAlter_D.Location = New System.Drawing.Point(19, 732)
        Me.pbxAlter_D.Name = "pbxAlter_D"
        Me.pbxAlter_D.Size = New System.Drawing.Size(180, 140)
        Me.pbxAlter_D.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbxAlter_D.TabIndex = 20
        Me.pbxAlter_D.TabStop = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(15, 538)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(109, 20)
        Me.Label15.TabIndex = 19
        Me.Label15.Text = "Alternativa C:"
        '
        'pbxAlter_C
        '
        Me.pbxAlter_C.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxAlter_C.Location = New System.Drawing.Point(19, 561)
        Me.pbxAlter_C.Name = "pbxAlter_C"
        Me.pbxAlter_C.Size = New System.Drawing.Size(180, 140)
        Me.pbxAlter_C.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbxAlter_C.TabIndex = 18
        Me.pbxAlter_C.TabStop = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(15, 367)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(109, 20)
        Me.Label14.TabIndex = 17
        Me.Label14.Text = "Alternativa B:"
        '
        'pbxAlter_B
        '
        Me.pbxAlter_B.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxAlter_B.Location = New System.Drawing.Point(19, 390)
        Me.pbxAlter_B.Name = "pbxAlter_B"
        Me.pbxAlter_B.Size = New System.Drawing.Size(180, 140)
        Me.pbxAlter_B.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbxAlter_B.TabIndex = 16
        Me.pbxAlter_B.TabStop = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(15, 196)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(110, 20)
        Me.Label13.TabIndex = 15
        Me.Label13.Text = "Alternativa A:"
        '
        'pbxAlter_A
        '
        Me.pbxAlter_A.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxAlter_A.Location = New System.Drawing.Point(19, 219)
        Me.pbxAlter_A.Name = "pbxAlter_A"
        Me.pbxAlter_A.Size = New System.Drawing.Size(180, 140)
        Me.pbxAlter_A.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbxAlter_A.TabIndex = 14
        Me.pbxAlter_A.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(15, 25)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(78, 20)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "Pregunta:"
        '
        'pbxPregunta
        '
        Me.pbxPregunta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbxPregunta.Location = New System.Drawing.Point(19, 48)
        Me.pbxPregunta.Name = "pbxPregunta"
        Me.pbxPregunta.Size = New System.Drawing.Size(180, 140)
        Me.pbxPregunta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbxPregunta.TabIndex = 12
        Me.pbxPregunta.TabStop = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chbxAleatoria)
        Me.GroupBox2.Controls.Add(Me.txtAlter_D)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Controls.Add(Me.txtAlter_C)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Controls.Add(Me.txtAlter_B)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.txtAlter_A)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 369)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(622, 523)
        Me.GroupBox2.TabIndex = 6
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Alternativas"
        '
        'chbxAleatoria
        '
        Me.chbxAleatoria.AutoSize = True
        Me.chbxAleatoria.Checked = True
        Me.chbxAleatoria.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chbxAleatoria.Font = New System.Drawing.Font("Cambria", 10.2!)
        Me.chbxAleatoria.ForeColor = System.Drawing.Color.Black
        Me.chbxAleatoria.Location = New System.Drawing.Point(25, 32)
        Me.chbxAleatoria.Name = "chbxAleatoria"
        Me.chbxAleatoria.Size = New System.Drawing.Size(198, 24)
        Me.chbxAleatoria.TabIndex = 24
        Me.chbxAleatoria.Text = "Alternativas Aleatorias"
        Me.chbxAleatoria.UseVisualStyleBackColor = True
        '
        'txtAlter_D
        '
        Me.txtAlter_D.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAlter_D.ForeColor = System.Drawing.Color.Black
        Me.txtAlter_D.Location = New System.Drawing.Point(25, 389)
        Me.txtAlter_D.Multiline = True
        Me.txtAlter_D.Name = "txtAlter_D"
        Me.txtAlter_D.Size = New System.Drawing.Size(572, 68)
        Me.txtAlter_D.TabIndex = 23
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(21, 366)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(110, 20)
        Me.Label12.TabIndex = 22
        Me.Label12.Text = "Alternativa D:"
        '
        'txtAlter_C
        '
        Me.txtAlter_C.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAlter_C.ForeColor = System.Drawing.Color.Black
        Me.txtAlter_C.Location = New System.Drawing.Point(25, 290)
        Me.txtAlter_C.Multiline = True
        Me.txtAlter_C.Name = "txtAlter_C"
        Me.txtAlter_C.Size = New System.Drawing.Size(572, 68)
        Me.txtAlter_C.TabIndex = 21
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(21, 267)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(109, 20)
        Me.Label11.TabIndex = 20
        Me.Label11.Text = "Alternativa C:"
        '
        'txtAlter_B
        '
        Me.txtAlter_B.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAlter_B.ForeColor = System.Drawing.Color.Black
        Me.txtAlter_B.Location = New System.Drawing.Point(25, 191)
        Me.txtAlter_B.Multiline = True
        Me.txtAlter_B.Name = "txtAlter_B"
        Me.txtAlter_B.Size = New System.Drawing.Size(572, 68)
        Me.txtAlter_B.TabIndex = 19
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(21, 168)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(109, 20)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Alternativa B:"
        '
        'txtAlter_A
        '
        Me.txtAlter_A.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAlter_A.ForeColor = System.Drawing.Color.Black
        Me.txtAlter_A.Location = New System.Drawing.Point(25, 92)
        Me.txtAlter_A.Multiline = True
        Me.txtAlter_A.Name = "txtAlter_A"
        Me.txtAlter_A.Size = New System.Drawing.Size(572, 68)
        Me.txtAlter_A.TabIndex = 17
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(21, 69)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(110, 20)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "Alternativa A:"
        '
        'Panel3
        '
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Location = New System.Drawing.Point(0, 892)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1101, 15)
        Me.Panel3.TabIndex = 5
        '
        'ofdImagen
        '
        Me.ofdImagen.FileName = "OpenFileDialog1"
        '
        'frmBalotarioDatos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1122, 623)
        Me.ControlBox = False
        Me.Controls.Add(Me.panelCuerpo)
        Me.Controls.Add(Me.PanelBotones)
        Me.Controls.Add(Me.panelTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmBalotarioDatos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Balotario Datos"
        Me.PanelBotones.ResumeLayout(False)
        Me.panelTop.ResumeLayout(False)
        Me.panelTop.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.panelCuerpo.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.pbxAlter_D, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbxAlter_C, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbxAlter_B, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbxAlter_A, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbxPregunta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelBotones As Panel
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents panelTop As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtCodigo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents cbxMateria As ComboBox
    Friend WithEvents panelCuerpo As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents cbxTema As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cbxRespuesta As ComboBox
    Friend WithEvents txtPregunta As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents pbxPregunta As PictureBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtFundamento As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtAlter_A As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtAlter_B As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtAlter_C As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtAlter_D As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents pbxAlter_A As PictureBox
    Friend WithEvents Label15 As Label
    Friend WithEvents pbxAlter_C As PictureBox
    Friend WithEvents Label14 As Label
    Friend WithEvents pbxAlter_B As PictureBox
    Friend WithEvents Label16 As Label
    Friend WithEvents pbxAlter_D As PictureBox
    Friend WithEvents chbxAleatoria As CheckBox
    Friend WithEvents ofdImagen As OpenFileDialog
    Friend WithEvents btnCerrar As Button
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents panelCategoria As FlowLayoutPanel
End Class
