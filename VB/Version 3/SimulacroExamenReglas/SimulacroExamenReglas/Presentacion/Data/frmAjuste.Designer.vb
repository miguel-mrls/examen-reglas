<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAjuste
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAjuste))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSalir = New System.Windows.Forms.Button()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnDefault = New System.Windows.Forms.Button()
        Me.panelTop = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.MenuToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConfiguracionesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SerializacionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SalirToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AcercaDeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SoftwareToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DesarrolladorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.nudAlterPreg_E = New System.Windows.Forms.NumericUpDown()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.chbxAlternativa_E = New System.Windows.Forms.CheckBox()
        Me.chbxPreguntas_E = New System.Windows.Forms.CheckBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.nudCorrectas_E = New System.Windows.Forms.NumericUpDown()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.nudTiempo_E = New System.Windows.Forms.NumericUpDown()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.chbxAlternativa_P = New System.Windows.Forms.CheckBox()
        Me.chbxPreguntas_P = New System.Windows.Forms.CheckBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.nudCorrectas_P = New System.Windows.Forms.NumericUpDown()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.nudTiempo_P = New System.Windows.Forms.NumericUpDown()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.chbxAlternativa_B = New System.Windows.Forms.CheckBox()
        Me.chbxPreguntas_B = New System.Windows.Forms.CheckBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.nudCorrectas_B = New System.Windows.Forms.NumericUpDown()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.nudTiempo_B = New System.Windows.Forms.NumericUpDown()
        Me.HelpProvider1 = New System.Windows.Forms.HelpProvider()
        Me.Panel1.SuspendLayout()
        Me.panelTop.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.nudAlterPreg_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudCorrectas_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudTiempo_E, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.nudCorrectas_P, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudTiempo_P, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.nudCorrectas_B, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudTiempo_B, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnSalir)
        Me.Panel1.Controls.Add(Me.btnGuardar)
        Me.Panel1.Controls.Add(Me.btnDefault)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 63)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1179, 60)
        Me.Panel1.TabIndex = 5
        '
        'btnSalir
        '
        Me.btnSalir.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnSalir.FlatAppearance.BorderSize = 0
        Me.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSalir.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalir.ForeColor = System.Drawing.Color.White
        Me.btnSalir.Location = New System.Drawing.Point(260, 10)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(118, 40)
        Me.btnSalir.TabIndex = 0
        Me.btnSalir.Text = "Atras"
        Me.btnSalir.UseVisualStyleBackColor = False
        '
        'btnGuardar
        '
        Me.btnGuardar.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnGuardar.FlatAppearance.BorderSize = 0
        Me.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardar.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGuardar.ForeColor = System.Drawing.Color.White
        Me.btnGuardar.Location = New System.Drawing.Point(136, 10)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(118, 40)
        Me.btnGuardar.TabIndex = 0
        Me.btnGuardar.Text = "Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = False
        '
        'btnDefault
        '
        Me.btnDefault.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnDefault.FlatAppearance.BorderSize = 0
        Me.btnDefault.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDefault.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDefault.ForeColor = System.Drawing.Color.White
        Me.btnDefault.Location = New System.Drawing.Point(12, 10)
        Me.btnDefault.Name = "btnDefault"
        Me.btnDefault.Size = New System.Drawing.Size(118, 40)
        Me.btnDefault.TabIndex = 0
        Me.btnDefault.Text = "Default"
        Me.btnDefault.UseVisualStyleBackColor = False
        '
        'panelTop
        '
        Me.panelTop.Controls.Add(Me.Label1)
        Me.panelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTop.Location = New System.Drawing.Point(0, 28)
        Me.panelTop.Name = "panelTop"
        Me.panelTop.Size = New System.Drawing.Size(1179, 35)
        Me.panelTop.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Cambria", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 30)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "AJUSTE"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.MenuStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MenuToolStripMenuItem, Me.AcercaDeToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1179, 28)
        Me.MenuStrip1.TabIndex = 31
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'MenuToolStripMenuItem
        '
        Me.MenuToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ConfiguracionesToolStripMenuItem, Me.SerializacionToolStripMenuItem, Me.SalirToolStripMenuItem})
        Me.MenuToolStripMenuItem.Name = "MenuToolStripMenuItem"
        Me.MenuToolStripMenuItem.Size = New System.Drawing.Size(61, 24)
        Me.MenuToolStripMenuItem.Text = "Menu"
        '
        'ConfiguracionesToolStripMenuItem
        '
        Me.ConfiguracionesToolStripMenuItem.Name = "ConfiguracionesToolStripMenuItem"
        Me.ConfiguracionesToolStripMenuItem.Size = New System.Drawing.Size(200, 26)
        Me.ConfiguracionesToolStripMenuItem.Text = "Configuraciones"
        '
        'SerializacionToolStripMenuItem
        '
        Me.SerializacionToolStripMenuItem.Name = "SerializacionToolStripMenuItem"
        Me.SerializacionToolStripMenuItem.Size = New System.Drawing.Size(200, 26)
        Me.SerializacionToolStripMenuItem.Text = "Serializacion"
        '
        'SalirToolStripMenuItem
        '
        Me.SalirToolStripMenuItem.Name = "SalirToolStripMenuItem"
        Me.SalirToolStripMenuItem.Size = New System.Drawing.Size(200, 26)
        Me.SalirToolStripMenuItem.Text = "Salir"
        '
        'AcercaDeToolStripMenuItem
        '
        Me.AcercaDeToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SoftwareToolStripMenuItem, Me.DesarrolladorToolStripMenuItem})
        Me.AcercaDeToolStripMenuItem.Name = "AcercaDeToolStripMenuItem"
        Me.AcercaDeToolStripMenuItem.Size = New System.Drawing.Size(92, 24)
        Me.AcercaDeToolStripMenuItem.Text = "Acerca de"
        '
        'SoftwareToolStripMenuItem
        '
        Me.SoftwareToolStripMenuItem.Name = "SoftwareToolStripMenuItem"
        Me.SoftwareToolStripMenuItem.Size = New System.Drawing.Size(184, 26)
        Me.SoftwareToolStripMenuItem.Text = "Software"
        '
        'DesarrolladorToolStripMenuItem
        '
        Me.DesarrolladorToolStripMenuItem.Name = "DesarrolladorToolStripMenuItem"
        Me.DesarrolladorToolStripMenuItem.Size = New System.Drawing.Size(184, 26)
        Me.DesarrolladorToolStripMenuItem.Text = "Desarrollador"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.GroupBox3)
        Me.Panel2.Controls.Add(Me.GroupBox2)
        Me.Panel2.Controls.Add(Me.GroupBox1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 123)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1179, 504)
        Me.Panel2.TabIndex = 32
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.nudAlterPreg_E)
        Me.GroupBox3.Controls.Add(Me.Label8)
        Me.GroupBox3.Controls.Add(Me.chbxAlternativa_E)
        Me.GroupBox3.Controls.Add(Me.chbxPreguntas_E)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.nudCorrectas_E)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.nudTiempo_E)
        Me.GroupBox3.Location = New System.Drawing.Point(724, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(431, 444)
        Me.GroupBox3.TabIndex = 33
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "EXAMEN"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(215, 31)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(146, 20)
        Me.Label11.TabIndex = 30
        Me.Label11.Text = "Alternar Preguntas"
        '
        'nudAlterPreg_E
        '
        Me.nudAlterPreg_E.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudAlterPreg_E.ForeColor = System.Drawing.Color.Black
        Me.nudAlterPreg_E.Location = New System.Drawing.Point(219, 54)
        Me.nudAlterPreg_E.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
        Me.nudAlterPreg_E.Name = "nudAlterPreg_E"
        Me.nudAlterPreg_E.Size = New System.Drawing.Size(179, 29)
        Me.nudAlterPreg_E.TabIndex = 31
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(20, 236)
        Me.Label8.MaximumSize = New System.Drawing.Size(400, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(395, 180)
        Me.Label8.TabIndex = 29
        Me.Label8.Text = resources.GetString("Label8.Text")
        '
        'chbxAlternativa_E
        '
        Me.chbxAlternativa_E.AutoSize = True
        Me.chbxAlternativa_E.Font = New System.Drawing.Font("Cambria", 10.2!)
        Me.chbxAlternativa_E.ForeColor = System.Drawing.Color.Black
        Me.chbxAlternativa_E.Location = New System.Drawing.Point(24, 189)
        Me.chbxAlternativa_E.Name = "chbxAlternativa_E"
        Me.chbxAlternativa_E.Size = New System.Drawing.Size(198, 24)
        Me.chbxAlternativa_E.TabIndex = 26
        Me.chbxAlternativa_E.Text = "Alternativas Aleatorias"
        Me.chbxAlternativa_E.UseVisualStyleBackColor = True
        '
        'chbxPreguntas_E
        '
        Me.chbxPreguntas_E.AutoSize = True
        Me.chbxPreguntas_E.Font = New System.Drawing.Font("Cambria", 10.2!)
        Me.chbxPreguntas_E.ForeColor = System.Drawing.Color.Black
        Me.chbxPreguntas_E.Location = New System.Drawing.Point(24, 154)
        Me.chbxPreguntas_E.Name = "chbxPreguntas_E"
        Me.chbxPreguntas_E.Size = New System.Drawing.Size(181, 24)
        Me.chbxPreguntas_E.TabIndex = 25
        Me.chbxPreguntas_E.Text = "Preguntas Aleatorias"
        Me.chbxPreguntas_E.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(20, 91)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(123, 20)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "Cant. Correctas:"
        '
        'nudCorrectas_E
        '
        Me.nudCorrectas_E.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudCorrectas_E.ForeColor = System.Drawing.Color.Black
        Me.nudCorrectas_E.Location = New System.Drawing.Point(24, 114)
        Me.nudCorrectas_E.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
        Me.nudCorrectas_E.Name = "nudCorrectas_E"
        Me.nudCorrectas_E.Size = New System.Drawing.Size(179, 29)
        Me.nudCorrectas_E.TabIndex = 9
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(20, 31)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(112, 20)
        Me.Label10.TabIndex = 6
        Me.Label10.Text = "Tiempo (min):"
        '
        'nudTiempo_E
        '
        Me.nudTiempo_E.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudTiempo_E.ForeColor = System.Drawing.Color.Black
        Me.nudTiempo_E.Location = New System.Drawing.Point(24, 54)
        Me.nudTiempo_E.Maximum = New Decimal(New Integer() {300, 0, 0, 0})
        Me.nudTiempo_E.Name = "nudTiempo_E"
        Me.nudTiempo_E.Size = New System.Drawing.Size(179, 29)
        Me.nudTiempo_E.TabIndex = 7
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.chbxAlternativa_P)
        Me.GroupBox2.Controls.Add(Me.chbxPreguntas_P)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.nudCorrectas_P)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.nudTiempo_P)
        Me.GroupBox2.Location = New System.Drawing.Point(368, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(350, 444)
        Me.GroupBox2.TabIndex = 32
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "PRACTICA"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(20, 236)
        Me.Label4.MaximumSize = New System.Drawing.Size(315, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(313, 120)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = "NOTA: " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-Se mostrará las preguntas de la categoría seleccionada (la cantidad depe" &
    "nde de la configuración)." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-Mostrará la respuesta correcta una vez que se marque" &
    " alguna alternativa."
        '
        'chbxAlternativa_P
        '
        Me.chbxAlternativa_P.AutoSize = True
        Me.chbxAlternativa_P.Font = New System.Drawing.Font("Cambria", 10.2!)
        Me.chbxAlternativa_P.ForeColor = System.Drawing.Color.Black
        Me.chbxAlternativa_P.Location = New System.Drawing.Point(24, 189)
        Me.chbxAlternativa_P.Name = "chbxAlternativa_P"
        Me.chbxAlternativa_P.Size = New System.Drawing.Size(198, 24)
        Me.chbxAlternativa_P.TabIndex = 26
        Me.chbxAlternativa_P.Text = "Alternativas Aleatorias"
        Me.chbxAlternativa_P.UseVisualStyleBackColor = True
        '
        'chbxPreguntas_P
        '
        Me.chbxPreguntas_P.AutoSize = True
        Me.chbxPreguntas_P.Font = New System.Drawing.Font("Cambria", 10.2!)
        Me.chbxPreguntas_P.ForeColor = System.Drawing.Color.Black
        Me.chbxPreguntas_P.Location = New System.Drawing.Point(24, 154)
        Me.chbxPreguntas_P.Name = "chbxPreguntas_P"
        Me.chbxPreguntas_P.Size = New System.Drawing.Size(181, 24)
        Me.chbxPreguntas_P.TabIndex = 25
        Me.chbxPreguntas_P.Text = "Preguntas Aleatorias"
        Me.chbxPreguntas_P.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(20, 91)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(123, 20)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Cant. Correctas:"
        '
        'nudCorrectas_P
        '
        Me.nudCorrectas_P.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudCorrectas_P.ForeColor = System.Drawing.Color.Black
        Me.nudCorrectas_P.Location = New System.Drawing.Point(24, 114)
        Me.nudCorrectas_P.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
        Me.nudCorrectas_P.Name = "nudCorrectas_P"
        Me.nudCorrectas_P.Size = New System.Drawing.Size(179, 29)
        Me.nudCorrectas_P.TabIndex = 9
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(20, 31)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(112, 20)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Tiempo (min):"
        '
        'nudTiempo_P
        '
        Me.nudTiempo_P.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudTiempo_P.ForeColor = System.Drawing.Color.Black
        Me.nudTiempo_P.Location = New System.Drawing.Point(24, 54)
        Me.nudTiempo_P.Maximum = New Decimal(New Integer() {300, 0, 0, 0})
        Me.nudTiempo_P.Name = "nudTiempo_P"
        Me.nudTiempo_P.Size = New System.Drawing.Size(179, 29)
        Me.nudTiempo_P.TabIndex = 7
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.chbxAlternativa_B)
        Me.GroupBox1.Controls.Add(Me.chbxPreguntas_B)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.nudCorrectas_B)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.nudTiempo_B)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(350, 444)
        Me.GroupBox1.TabIndex = 31
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "BALOTARIO"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(20, 236)
        Me.Label3.MaximumSize = New System.Drawing.Size(315, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(314, 140)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = resources.GetString("Label3.Text")
        '
        'chbxAlternativa_B
        '
        Me.chbxAlternativa_B.AutoSize = True
        Me.chbxAlternativa_B.Font = New System.Drawing.Font("Cambria", 10.2!)
        Me.chbxAlternativa_B.ForeColor = System.Drawing.Color.Black
        Me.chbxAlternativa_B.Location = New System.Drawing.Point(24, 189)
        Me.chbxAlternativa_B.Name = "chbxAlternativa_B"
        Me.chbxAlternativa_B.Size = New System.Drawing.Size(198, 24)
        Me.chbxAlternativa_B.TabIndex = 26
        Me.chbxAlternativa_B.Text = "Alternativas Aleatorias"
        Me.chbxAlternativa_B.UseVisualStyleBackColor = True
        '
        'chbxPreguntas_B
        '
        Me.chbxPreguntas_B.AutoSize = True
        Me.chbxPreguntas_B.Font = New System.Drawing.Font("Cambria", 10.2!)
        Me.chbxPreguntas_B.ForeColor = System.Drawing.Color.Black
        Me.chbxPreguntas_B.Location = New System.Drawing.Point(24, 154)
        Me.chbxPreguntas_B.Name = "chbxPreguntas_B"
        Me.chbxPreguntas_B.Size = New System.Drawing.Size(181, 24)
        Me.chbxPreguntas_B.TabIndex = 25
        Me.chbxPreguntas_B.Text = "Preguntas Aleatorias"
        Me.chbxPreguntas_B.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(20, 91)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(123, 20)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Cant. Correctas:"
        '
        'nudCorrectas_B
        '
        Me.nudCorrectas_B.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudCorrectas_B.ForeColor = System.Drawing.Color.Black
        Me.nudCorrectas_B.Location = New System.Drawing.Point(24, 114)
        Me.nudCorrectas_B.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
        Me.nudCorrectas_B.Name = "nudCorrectas_B"
        Me.nudCorrectas_B.Size = New System.Drawing.Size(179, 29)
        Me.nudCorrectas_B.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(20, 31)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(112, 20)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Tiempo (min):"
        '
        'nudTiempo_B
        '
        Me.nudTiempo_B.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudTiempo_B.ForeColor = System.Drawing.Color.Black
        Me.nudTiempo_B.Location = New System.Drawing.Point(24, 54)
        Me.nudTiempo_B.Maximum = New Decimal(New Integer() {300, 0, 0, 0})
        Me.nudTiempo_B.Name = "nudTiempo_B"
        Me.nudTiempo_B.Size = New System.Drawing.Size(179, 29)
        Me.nudTiempo_B.TabIndex = 7
        '
        'frmAjuste
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1179, 627)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.panelTop)
        Me.Controls.Add(Me.MenuStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAjuste"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ajuste"
        Me.Panel1.ResumeLayout(False)
        Me.panelTop.ResumeLayout(False)
        Me.panelTop.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.nudAlterPreg_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudCorrectas_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudTiempo_E, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.nudCorrectas_P, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudTiempo_P, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.nudCorrectas_B, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudTiempo_B, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSalir As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnDefault As Button
    Friend WithEvents panelTop As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents Panel2 As Panel
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label8 As Label
    Friend WithEvents chbxAlternativa_E As CheckBox
    Friend WithEvents chbxPreguntas_E As CheckBox
    Friend WithEvents Label9 As Label
    Friend WithEvents nudCorrectas_E As NumericUpDown
    Friend WithEvents Label10 As Label
    Friend WithEvents nudTiempo_E As NumericUpDown
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents chbxAlternativa_P As CheckBox
    Friend WithEvents chbxPreguntas_P As CheckBox
    Friend WithEvents Label5 As Label
    Friend WithEvents nudCorrectas_P As NumericUpDown
    Friend WithEvents Label7 As Label
    Friend WithEvents nudTiempo_P As NumericUpDown
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents chbxAlternativa_B As CheckBox
    Friend WithEvents chbxPreguntas_B As CheckBox
    Friend WithEvents Label2 As Label
    Friend WithEvents nudCorrectas_B As NumericUpDown
    Friend WithEvents Label6 As Label
    Friend WithEvents nudTiempo_B As NumericUpDown
    Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AcercaDeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConfiguracionesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalirToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SoftwareToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DesarrolladorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SerializacionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label11 As Label
    Friend WithEvents nudAlterPreg_E As NumericUpDown
    Friend WithEvents HelpProvider1 As HelpProvider
End Class
