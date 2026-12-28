<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDataBase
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
        Me.ofdUpload = New System.Windows.Forms.OpenFileDialog()
        Me.panelFondo = New System.Windows.Forms.Panel()
        Me.pnlDescargar = New System.Windows.Forms.Panel()
        Me.txtRutaDestino = New System.Windows.Forms.TextBox()
        Me.btnDescargar = New System.Windows.Forms.Button()
        Me.lblRutaDestino = New System.Windows.Forms.Label()
        Me.btnCarpeta = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.pnlActualizar = New System.Windows.Forms.Panel()
        Me.txtRutaFuente = New System.Windows.Forms.TextBox()
        Me.btnActualizar = New System.Windows.Forms.Button()
        Me.lblRutaOrigen = New System.Windows.Forms.Label()
        Me.btnArchivo = New System.Windows.Forms.Button()
        Me.lblDB = New System.Windows.Forms.Label()
        Me.txtDataBase = New System.Windows.Forms.TextBox()
        Me.fbdDowload = New System.Windows.Forms.FolderBrowserDialog()
        Me.panelTop.SuspendLayout()
        Me.panelFondo.SuspendLayout()
        Me.pnlDescargar.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.pnlActualizar.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelTop
        '
        Me.panelTop.Controls.Add(Me.Label1)
        Me.panelTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelTop.Location = New System.Drawing.Point(0, 0)
        Me.panelTop.Name = "panelTop"
        Me.panelTop.Size = New System.Drawing.Size(906, 50)
        Me.panelTop.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Cambria", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(906, 50)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ACTUALIZAR BASE DE DATOS"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ofdUpload
        '
        Me.ofdUpload.FileName = "OpenFileDialog1"
        '
        'panelFondo
        '
        Me.panelFondo.Controls.Add(Me.pnlDescargar)
        Me.panelFondo.Controls.Add(Me.Panel3)
        Me.panelFondo.Controls.Add(Me.pnlActualizar)
        Me.panelFondo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelFondo.Location = New System.Drawing.Point(0, 50)
        Me.panelFondo.Name = "panelFondo"
        Me.panelFondo.Size = New System.Drawing.Size(906, 507)
        Me.panelFondo.TabIndex = 4
        '
        'pnlDescargar
        '
        Me.pnlDescargar.Controls.Add(Me.txtRutaDestino)
        Me.pnlDescargar.Controls.Add(Me.btnDescargar)
        Me.pnlDescargar.Controls.Add(Me.lblRutaDestino)
        Me.pnlDescargar.Controls.Add(Me.btnCarpeta)
        Me.pnlDescargar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlDescargar.Location = New System.Drawing.Point(0, 274)
        Me.pnlDescargar.Name = "pnlDescargar"
        Me.pnlDescargar.Size = New System.Drawing.Size(906, 203)
        Me.pnlDescargar.TabIndex = 21
        '
        'txtRutaDestino
        '
        Me.txtRutaDestino.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRutaDestino.ForeColor = System.Drawing.Color.Black
        Me.txtRutaDestino.Location = New System.Drawing.Point(209, 31)
        Me.txtRutaDestino.Name = "txtRutaDestino"
        Me.txtRutaDestino.Size = New System.Drawing.Size(532, 29)
        Me.txtRutaDestino.TabIndex = 15
        '
        'btnDescargar
        '
        Me.btnDescargar.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnDescargar.FlatAppearance.BorderSize = 0
        Me.btnDescargar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDescargar.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDescargar.ForeColor = System.Drawing.Color.White
        Me.btnDescargar.Location = New System.Drawing.Point(307, 110)
        Me.btnDescargar.Name = "btnDescargar"
        Me.btnDescargar.Size = New System.Drawing.Size(300, 43)
        Me.btnDescargar.TabIndex = 18
        Me.btnDescargar.Tag = "42"
        Me.btnDescargar.Text = "Descargar Base de Datos"
        Me.btnDescargar.UseVisualStyleBackColor = False
        '
        'lblRutaDestino
        '
        Me.lblRutaDestino.AutoSize = True
        Me.lblRutaDestino.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRutaDestino.Location = New System.Drawing.Point(60, 31)
        Me.lblRutaDestino.Name = "lblRutaDestino"
        Me.lblRutaDestino.Size = New System.Drawing.Size(126, 23)
        Me.lblRutaDestino.TabIndex = 14
        Me.lblRutaDestino.Text = "Ruta Destino:"
        '
        'btnCarpeta
        '
        Me.btnCarpeta.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnCarpeta.FlatAppearance.BorderSize = 0
        Me.btnCarpeta.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCarpeta.Font = New System.Drawing.Font("Cambria", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCarpeta.ForeColor = System.Drawing.Color.White
        Me.btnCarpeta.Location = New System.Drawing.Point(780, 29)
        Me.btnCarpeta.Name = "btnCarpeta"
        Me.btnCarpeta.Size = New System.Drawing.Size(84, 28)
        Me.btnCarpeta.TabIndex = 17
        Me.btnCarpeta.Tag = "41"
        Me.btnCarpeta.Text = "Carpeta"
        Me.btnCarpeta.UseVisualStyleBackColor = False
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Label4)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 224)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(906, 50)
        Me.Panel3.TabIndex = 20
        '
        'Label4
        '
        Me.Label4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label4.Font = New System.Drawing.Font("Cambria", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(0, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(906, 50)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "DESCARGAR BASE DE DATOS"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlActualizar
        '
        Me.pnlActualizar.Controls.Add(Me.txtRutaFuente)
        Me.pnlActualizar.Controls.Add(Me.btnActualizar)
        Me.pnlActualizar.Controls.Add(Me.lblRutaOrigen)
        Me.pnlActualizar.Controls.Add(Me.btnArchivo)
        Me.pnlActualizar.Controls.Add(Me.lblDB)
        Me.pnlActualizar.Controls.Add(Me.txtDataBase)
        Me.pnlActualizar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlActualizar.Location = New System.Drawing.Point(0, 0)
        Me.pnlActualizar.Name = "pnlActualizar"
        Me.pnlActualizar.Size = New System.Drawing.Size(906, 224)
        Me.pnlActualizar.TabIndex = 19
        '
        'txtRutaFuente
        '
        Me.txtRutaFuente.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRutaFuente.ForeColor = System.Drawing.Color.Black
        Me.txtRutaFuente.Location = New System.Drawing.Point(209, 28)
        Me.txtRutaFuente.Name = "txtRutaFuente"
        Me.txtRutaFuente.Size = New System.Drawing.Size(532, 29)
        Me.txtRutaFuente.TabIndex = 15
        '
        'btnActualizar
        '
        Me.btnActualizar.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnActualizar.FlatAppearance.BorderSize = 0
        Me.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnActualizar.Font = New System.Drawing.Font("Cambria", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnActualizar.ForeColor = System.Drawing.Color.White
        Me.btnActualizar.Location = New System.Drawing.Point(307, 136)
        Me.btnActualizar.Name = "btnActualizar"
        Me.btnActualizar.Size = New System.Drawing.Size(300, 43)
        Me.btnActualizar.TabIndex = 18
        Me.btnActualizar.Tag = "40"
        Me.btnActualizar.Text = "Actualizar Base de Datos"
        Me.btnActualizar.UseVisualStyleBackColor = False
        '
        'lblRutaOrigen
        '
        Me.lblRutaOrigen.AutoSize = True
        Me.lblRutaOrigen.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRutaOrigen.Location = New System.Drawing.Point(60, 28)
        Me.lblRutaOrigen.Name = "lblRutaOrigen"
        Me.lblRutaOrigen.Size = New System.Drawing.Size(117, 23)
        Me.lblRutaOrigen.TabIndex = 14
        Me.lblRutaOrigen.Text = "Ruta Origen:"
        '
        'btnArchivo
        '
        Me.btnArchivo.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnArchivo.FlatAppearance.BorderSize = 0
        Me.btnArchivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnArchivo.Font = New System.Drawing.Font("Cambria", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnArchivo.ForeColor = System.Drawing.Color.White
        Me.btnArchivo.Location = New System.Drawing.Point(780, 26)
        Me.btnArchivo.Name = "btnArchivo"
        Me.btnArchivo.Size = New System.Drawing.Size(84, 28)
        Me.btnArchivo.TabIndex = 17
        Me.btnArchivo.Tag = "39"
        Me.btnArchivo.Text = "Archivo"
        Me.btnArchivo.UseVisualStyleBackColor = False
        '
        'lblDB
        '
        Me.lblDB.AutoSize = True
        Me.lblDB.Font = New System.Drawing.Font("Cambria", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDB.Location = New System.Drawing.Point(60, 73)
        Me.lblDB.Name = "lblDB"
        Me.lblDB.Size = New System.Drawing.Size(110, 23)
        Me.lblDB.TabIndex = 14
        Me.lblDB.Text = "Base Datos:"
        '
        'txtDataBase
        '
        Me.txtDataBase.Font = New System.Drawing.Font("Cambria", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDataBase.ForeColor = System.Drawing.Color.Black
        Me.txtDataBase.Location = New System.Drawing.Point(209, 72)
        Me.txtDataBase.Name = "txtDataBase"
        Me.txtDataBase.ReadOnly = True
        Me.txtDataBase.Size = New System.Drawing.Size(250, 29)
        Me.txtDataBase.TabIndex = 15
        '
        'frmDataBase
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(906, 557)
        Me.Controls.Add(Me.panelFondo)
        Me.Controls.Add(Me.panelTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDataBase"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmActualizarDB"
        Me.panelTop.ResumeLayout(False)
        Me.panelFondo.ResumeLayout(False)
        Me.pnlDescargar.ResumeLayout(False)
        Me.pnlDescargar.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.pnlActualizar.ResumeLayout(False)
        Me.pnlActualizar.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelTop As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents ofdUpload As OpenFileDialog
    Friend WithEvents panelFondo As Panel
    Friend WithEvents btnActualizar As Button
    Friend WithEvents btnArchivo As Button
    Friend WithEvents txtDataBase As TextBox
    Friend WithEvents txtRutaFuente As TextBox
    Friend WithEvents lblDB As Label
    Friend WithEvents lblRutaOrigen As Label
    Friend WithEvents pnlDescargar As Panel
    Friend WithEvents txtRutaDestino As TextBox
    Friend WithEvents btnDescargar As Button
    Friend WithEvents lblRutaDestino As Label
    Friend WithEvents btnCarpeta As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents pnlActualizar As Panel
    Friend WithEvents fbdDowload As FolderBrowserDialog
End Class
