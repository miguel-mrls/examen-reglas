<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPuntajeFinal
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
        Me.panelCuerpo = New System.Windows.Forms.Panel()
        Me.btnVerificar = New System.Windows.Forms.Button()
        Me.lblTiempo = New System.Windows.Forms.Label()
        Me.pbxColor = New System.Windows.Forms.PictureBox()
        Me.lblIncorrectos = New System.Windows.Forms.Label()
        Me.lblCorrectos = New System.Windows.Forms.Label()
        Me.lblRespondidas = New System.Windows.Forms.Label()
        Me.lblNota = New System.Windows.Forms.Label()
        Me.lblCategoria = New System.Windows.Forms.Label()
        Me.panelCuerpo.SuspendLayout()
        CType(Me.pbxColor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'panelCuerpo
        '
        Me.panelCuerpo.BackColor = System.Drawing.Color.White
        Me.panelCuerpo.Controls.Add(Me.btnVerificar)
        Me.panelCuerpo.Controls.Add(Me.lblTiempo)
        Me.panelCuerpo.Controls.Add(Me.pbxColor)
        Me.panelCuerpo.Controls.Add(Me.lblIncorrectos)
        Me.panelCuerpo.Controls.Add(Me.lblCorrectos)
        Me.panelCuerpo.Controls.Add(Me.lblRespondidas)
        Me.panelCuerpo.Controls.Add(Me.lblNota)
        Me.panelCuerpo.Controls.Add(Me.lblCategoria)
        Me.panelCuerpo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelCuerpo.Location = New System.Drawing.Point(10, 10)
        Me.panelCuerpo.Margin = New System.Windows.Forms.Padding(0)
        Me.panelCuerpo.Name = "panelCuerpo"
        Me.panelCuerpo.Size = New System.Drawing.Size(602, 283)
        Me.panelCuerpo.TabIndex = 6
        '
        'btnVerificar
        '
        Me.btnVerificar.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnVerificar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnVerificar.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.btnVerificar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVerificar.FlatAppearance.BorderSize = 0
        Me.btnVerificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVerificar.Font = New System.Drawing.Font("Cambria", 10.2!, System.Drawing.FontStyle.Bold)
        Me.btnVerificar.ForeColor = System.Drawing.Color.White
        Me.btnVerificar.Location = New System.Drawing.Point(191, 199)
        Me.btnVerificar.Name = "btnVerificar"
        Me.btnVerificar.Size = New System.Drawing.Size(220, 40)
        Me.btnVerificar.TabIndex = 12
        Me.btnVerificar.Text = "Verificar Respuestas"
        Me.btnVerificar.UseVisualStyleBackColor = False
        '
        'lblTiempo
        '
        Me.lblTiempo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTiempo.AutoSize = True
        Me.lblTiempo.Font = New System.Drawing.Font("Brush Script Std", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblTiempo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(212, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.lblTiempo.Location = New System.Drawing.Point(341, 1)
        Me.lblTiempo.Name = "lblTiempo"
        Me.lblTiempo.Size = New System.Drawing.Size(255, 34)
        Me.lblTiempo.TabIndex = 7
        Me.lblTiempo.Text = "Tiempo : 00:00:00"
        '
        'pbxColor
        '
        Me.pbxColor.Image = Global.SimulacroExamenReglas.My.Resources.Resources.circulo_transparente
        Me.pbxColor.Location = New System.Drawing.Point(444, 87)
        Me.pbxColor.Name = "pbxColor"
        Me.pbxColor.Size = New System.Drawing.Size(100, 100)
        Me.pbxColor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbxColor.TabIndex = 13
        Me.pbxColor.TabStop = False
        '
        'lblIncorrectos
        '
        Me.lblIncorrectos.AutoSize = True
        Me.lblIncorrectos.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblIncorrectos.ForeColor = System.Drawing.Color.Black
        Me.lblIncorrectos.Location = New System.Drawing.Point(44, 152)
        Me.lblIncorrectos.Name = "lblIncorrectos"
        Me.lblIncorrectos.Size = New System.Drawing.Size(233, 22)
        Me.lblIncorrectos.TabIndex = 9
        Me.lblIncorrectos.Text = "Total Preg. Incorrectos : 0"
        '
        'lblCorrectos
        '
        Me.lblCorrectos.AutoSize = True
        Me.lblCorrectos.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblCorrectos.ForeColor = System.Drawing.Color.Black
        Me.lblCorrectos.Location = New System.Drawing.Point(44, 125)
        Me.lblCorrectos.Name = "lblCorrectos"
        Me.lblCorrectos.Size = New System.Drawing.Size(217, 22)
        Me.lblCorrectos.TabIndex = 10
        Me.lblCorrectos.Text = "Total Preg. Correctos : 0"
        '
        'lblRespondidas
        '
        Me.lblRespondidas.AutoSize = True
        Me.lblRespondidas.Font = New System.Drawing.Font("Cambria", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblRespondidas.ForeColor = System.Drawing.Color.Black
        Me.lblRespondidas.Location = New System.Drawing.Point(44, 98)
        Me.lblRespondidas.Name = "lblRespondidas"
        Me.lblRespondidas.Size = New System.Drawing.Size(243, 22)
        Me.lblRespondidas.TabIndex = 11
        Me.lblRespondidas.Text = "Total Preg. Respondidas : 0"
        '
        'lblNota
        '
        Me.lblNota.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblNota.AutoSize = True
        Me.lblNota.Font = New System.Drawing.Font("Cambria", 19.0!, System.Drawing.FontStyle.Bold)
        Me.lblNota.ForeColor = System.Drawing.Color.Black
        Me.lblNota.Location = New System.Drawing.Point(217, 44)
        Me.lblNota.Name = "lblNota"
        Me.lblNota.Size = New System.Drawing.Size(153, 37)
        Me.lblNota.TabIndex = 8
        Me.lblNota.Text = "SIN NOTA"
        '
        'lblCategoria
        '
        Me.lblCategoria.AutoSize = True
        Me.lblCategoria.Font = New System.Drawing.Font("Cambria", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblCategoria.ForeColor = System.Drawing.Color.Black
        Me.lblCategoria.Location = New System.Drawing.Point(1, 1)
        Me.lblCategoria.Name = "lblCategoria"
        Me.lblCategoria.Size = New System.Drawing.Size(147, 36)
        Me.lblCategoria.TabIndex = 6
        Me.lblCategoria.Text = "Categoria"
        '
        'frmPuntajeFinal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.ClientSize = New System.Drawing.Size(622, 303)
        Me.ControlBox = False
        Me.Controls.Add(Me.panelCuerpo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "frmPuntajeFinal"
        Me.Padding = New System.Windows.Forms.Padding(10)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Puntaje Final"
        Me.panelCuerpo.ResumeLayout(False)
        Me.panelCuerpo.PerformLayout()
        CType(Me.pbxColor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelCuerpo As Panel
    Friend WithEvents pbxColor As PictureBox
    Friend WithEvents btnVerificar As Button
    Friend WithEvents lblIncorrectos As Label
    Friend WithEvents lblCorrectos As Label
    Friend WithEvents lblRespondidas As Label
    Friend WithEvents lblNota As Label
    Friend WithEvents lblTiempo As Label
    Friend WithEvents lblCategoria As Label
End Class
