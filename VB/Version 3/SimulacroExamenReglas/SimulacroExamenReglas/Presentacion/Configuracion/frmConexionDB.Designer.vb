<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConexionDB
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.panelFondo = New System.Windows.Forms.Panel()
        Me.lklblIr = New System.Windows.Forms.LinkLabel()
        Me.btnEstablecer = New System.Windows.Forms.Button()
        Me.btnGenerar = New System.Windows.Forms.Button()
        Me.btnArchivo = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.txtDataBase = New System.Windows.Forms.TextBox()
        Me.txtDataSource = New System.Windows.Forms.TextBox()
        Me.txtProvider = New System.Windows.Forms.TextBox()
        Me.lblDB = New System.Windows.Forms.Label()
        Me.lblDataSource = New System.Windows.Forms.Label()
        Me.lblProvider = New System.Windows.Forms.Label()
        Me.txtCadenaConexion = New System.Windows.Forms.TextBox()
        Me.ofdCarpeta = New System.Windows.Forms.OpenFileDialog()
        Me.panelTop.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.panelFondo.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelTop
        '
        Me.panelTop.Controls.Add(Me.Label1)
        Me.panelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTop.Location = New System.Drawing.Point(0, 0)
        Me.panelTop.Name = "panelTop"
        Me.panelTop.Size = New System.Drawing.Size(906, 50)
        Me.panelTop.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Cambria", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(906, 50)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "CADENA DE CONEXION LOCAL"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 50)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(906, 60)
        Me.Panel1.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label2.Font = New System.Drawing.Font("Cambria", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(0, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(906, 60)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "BASE DE DATOS"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'panelFondo
        '
        Me.panelFondo.Controls.Add(Me.lklblIr)
        Me.panelFondo.Controls.Add(Me.btnEstablecer)
        Me.panelFondo.Controls.Add(Me.btnGenerar)
        Me.panelFondo.Controls.Add(Me.btnArchivo)
        Me.panelFondo.Controls.Add(Me.btnReset)
        Me.panelFondo.Controls.Add(Me.txtDataBase)
        Me.panelFondo.Controls.Add(Me.txtDataSource)
        Me.panelFondo.Controls.Add(Me.txtProvider)
        Me.panelFondo.Controls.Add(Me.lblDB)
        Me.panelFondo.Controls.Add(Me.lblDataSource)
        Me.panelFondo.Controls.Add(Me.lblProvider)
        Me.panelFondo.Controls.Add(Me.txtCadenaConexion)
        Me.panelFondo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelFondo.Location = New System.Drawing.Point(0, 110)
        Me.panelFondo.Name = "panelFondo"
        Me.panelFondo.Size = New System.Drawing.Size(906, 447)
        Me.panelFondo.TabIndex = 3
        '
        'lklblIr
        '
        Me.lklblIr.AutoSize = True
        Me.lklblIr.Font = New System.Drawing.Font("Cambria", 10.0!)
        Me.lklblIr.Location = New System.Drawing.Point(742, 208)
        Me.lklblIr.Name = "lklblIr"
        Me.lklblIr.Size = New System.Drawing.Size(22, 20)
        Me.lklblIr.TabIndex = 20
        Me.lklblIr.TabStop = True
        Me.lklblIr.Tag = "33"
        Me.lklblIr.Text = "Ir"
        '
        'btnEstablecer
        '
        Me.btnEstablecer.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnEstablecer.FlatAppearance.BorderSize = 0
        Me.btnEstablecer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEstablecer.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEstablecer.ForeColor = System.Drawing.Color.White
        Me.btnEstablecer.Location = New System.Drawing.Point(488, 320)
        Me.btnEstablecer.Name = "btnEstablecer"
        Me.btnEstablecer.Size = New System.Drawing.Size(300, 42)
        Me.btnEstablecer.TabIndex = 19
        Me.btnEstablecer.Tag = "36"
        Me.btnEstablecer.Text = "Establecer Cadena de Conexion"
        Me.btnEstablecer.UseVisualStyleBackColor = False
        '
        'btnGenerar
        '
        Me.btnGenerar.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnGenerar.FlatAppearance.BorderSize = 0
        Me.btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGenerar.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGenerar.ForeColor = System.Drawing.Color.White
        Me.btnGenerar.Location = New System.Drawing.Point(112, 320)
        Me.btnGenerar.Name = "btnGenerar"
        Me.btnGenerar.Size = New System.Drawing.Size(300, 43)
        Me.btnGenerar.TabIndex = 18
        Me.btnGenerar.Tag = "35"
        Me.btnGenerar.Text = "Generar Cadena de Conexion"
        Me.btnGenerar.UseVisualStyleBackColor = False
        '
        'btnArchivo
        '
        Me.btnArchivo.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnArchivo.FlatAppearance.BorderSize = 0
        Me.btnArchivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnArchivo.Font = New System.Drawing.Font("Cambria", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnArchivo.ForeColor = System.Drawing.Color.White
        Me.btnArchivo.Location = New System.Drawing.Point(775, 202)
        Me.btnArchivo.Name = "btnArchivo"
        Me.btnArchivo.Size = New System.Drawing.Size(84, 28)
        Me.btnArchivo.TabIndex = 17
        Me.btnArchivo.Tag = "34"
        Me.btnArchivo.Text = "Archivo"
        Me.btnArchivo.UseVisualStyleBackColor = False
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnReset.FlatAppearance.BorderSize = 0
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.ForeColor = System.Drawing.Color.White
        Me.btnReset.Location = New System.Drawing.Point(775, 160)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(84, 28)
        Me.btnReset.TabIndex = 16
        Me.btnReset.Tag = "32"
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'txtDataBase
        '
        Me.txtDataBase.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDataBase.ForeColor = System.Drawing.Color.Black
        Me.txtDataBase.Location = New System.Drawing.Point(204, 248)
        Me.txtDataBase.Name = "txtDataBase"
        Me.txtDataBase.ReadOnly = True
        Me.txtDataBase.Size = New System.Drawing.Size(250, 29)
        Me.txtDataBase.TabIndex = 15
        '
        'txtDataSource
        '
        Me.txtDataSource.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDataSource.ForeColor = System.Drawing.Color.Black
        Me.txtDataSource.Location = New System.Drawing.Point(204, 204)
        Me.txtDataSource.Name = "txtDataSource"
        Me.txtDataSource.Size = New System.Drawing.Size(532, 29)
        Me.txtDataSource.TabIndex = 15
        '
        'txtProvider
        '
        Me.txtProvider.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProvider.ForeColor = System.Drawing.Color.Black
        Me.txtProvider.Location = New System.Drawing.Point(204, 159)
        Me.txtProvider.MaxLength = 50
        Me.txtProvider.Name = "txtProvider"
        Me.txtProvider.Size = New System.Drawing.Size(532, 29)
        Me.txtProvider.TabIndex = 15
        '
        'lblDB
        '
        Me.lblDB.AutoSize = True
        Me.lblDB.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDB.Location = New System.Drawing.Point(55, 249)
        Me.lblDB.Name = "lblDB"
        Me.lblDB.Size = New System.Drawing.Size(100, 23)
        Me.lblDB.TabIndex = 14
        Me.lblDB.Text = "Data Base:"
        '
        'lblDataSource
        '
        Me.lblDataSource.AutoSize = True
        Me.lblDataSource.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDataSource.Location = New System.Drawing.Point(55, 204)
        Me.lblDataSource.Name = "lblDataSource"
        Me.lblDataSource.Size = New System.Drawing.Size(118, 23)
        Me.lblDataSource.TabIndex = 14
        Me.lblDataSource.Text = "Data Source:"
        '
        'lblProvider
        '
        Me.lblProvider.AutoSize = True
        Me.lblProvider.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblProvider.Location = New System.Drawing.Point(55, 159)
        Me.lblProvider.Name = "lblProvider"
        Me.lblProvider.Size = New System.Drawing.Size(90, 23)
        Me.lblProvider.TabIndex = 14
        Me.lblProvider.Text = "Provider:"
        '
        'txtCadenaConexion
        '
        Me.txtCadenaConexion.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCadenaConexion.ForeColor = System.Drawing.Color.Black
        Me.txtCadenaConexion.Location = New System.Drawing.Point(59, 25)
        Me.txtCadenaConexion.Multiline = True
        Me.txtCadenaConexion.Name = "txtCadenaConexion"
        Me.txtCadenaConexion.ReadOnly = True
        Me.txtCadenaConexion.Size = New System.Drawing.Size(800, 102)
        Me.txtCadenaConexion.TabIndex = 13
        '
        'ofdCarpeta
        '
        Me.ofdCarpeta.FileName = "OpenFileDialog1"
        '
        'frmConexionDB
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(906, 557)
        Me.Controls.Add(Me.panelFondo)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.panelTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmConexionDB"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Conexion Manual"
        Me.panelTop.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.panelFondo.ResumeLayout(False)
        Me.panelFondo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelTop As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents panelFondo As Panel
    Friend WithEvents txtCadenaConexion As TextBox
    Friend WithEvents lblProvider As Label
    Friend WithEvents lblDataSource As Label
    Friend WithEvents txtProvider As TextBox
    Friend WithEvents txtDataSource As TextBox
    Friend WithEvents btnEstablecer As Button
    Friend WithEvents btnGenerar As Button
    Friend WithEvents btnArchivo As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents txtDataBase As TextBox
    Friend WithEvents lblDB As Label
    Friend WithEvents ofdCarpeta As OpenFileDialog
    Friend WithEvents lklblIr As LinkLabel
End Class
