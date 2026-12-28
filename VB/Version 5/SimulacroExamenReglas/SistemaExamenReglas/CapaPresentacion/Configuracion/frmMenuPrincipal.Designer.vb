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
        Panel1 = New Panel()
        Label1 = New Label()
        panelBarraIzquierda = New Panel()
        panelBotones = New FlowLayoutPanel()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        Button5 = New Button()
        Panel4 = New Panel()
        pbxLogo = New PictureBox()
        Panel3 = New Panel()
        Label4 = New Label()
        Label3 = New Label()
        PictureBox1 = New PictureBox()
        Label2 = New Label()
        Panel1.SuspendLayout()
        panelBarraIzquierda.SuspendLayout()
        panelBotones.SuspendLayout()
        Panel4.SuspendLayout()
        CType(pbxLogo, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Bottom
        Panel1.Location = New Point(0, 484)
        Panel1.Margin = New Padding(3, 2, 3, 2)
        Panel1.Name = "Panel1"
        Panel1.Padding = New Padding(18, 4, 0, 4)
        Panel1.Size = New Size(1166, 22)
        Panel1.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Fill
        Label1.Font = New Font("Cambria", 9F)
        Label1.Location = New Point(18, 4)
        Label1.Name = "Label1"
        Label1.Size = New Size(177, 14)
        Label1.TabIndex = 0
        Label1.Text = "Todos los derechos reservados ©"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' panelBarraIzquierda
        ' 
        panelBarraIzquierda.BackColor = Color.DodgerBlue
        panelBarraIzquierda.Controls.Add(panelBotones)
        panelBarraIzquierda.Controls.Add(Panel4)
        panelBarraIzquierda.Dock = DockStyle.Left
        panelBarraIzquierda.Location = New Point(0, 0)
        panelBarraIzquierda.Margin = New Padding(3, 2, 3, 2)
        panelBarraIzquierda.MaximumSize = New Size(262, 0)
        panelBarraIzquierda.Name = "panelBarraIzquierda"
        panelBarraIzquierda.Size = New Size(262, 484)
        panelBarraIzquierda.TabIndex = 1
        ' 
        ' panelBotones
        ' 
        panelBotones.AutoScroll = True
        panelBotones.Controls.Add(Button1)
        panelBotones.Controls.Add(Button2)
        panelBotones.Controls.Add(Button3)
        panelBotones.Controls.Add(Button4)
        panelBotones.Controls.Add(Button5)
        panelBotones.Dock = DockStyle.Fill
        panelBotones.Location = New Point(0, 64)
        panelBotones.Margin = New Padding(3, 2, 3, 2)
        panelBotones.Name = "panelBotones"
        panelBotones.Padding = New Padding(0, 8, 0, 0)
        panelBotones.Size = New Size(262, 420)
        panelBotones.TabIndex = 3
        ' 
        ' Button1
        ' 
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Cambria", 12F, FontStyle.Bold)
        Button1.ForeColor = Color.White
        Button1.Location = New Point(3, 10)
        Button1.Margin = New Padding(3, 2, 3, 2)
        Button1.Name = "Button1"
        Button1.Size = New Size(239, 38)
        Button1.TabIndex = 0
        Button1.Text = "INICIO"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Cambria", 12F, FontStyle.Bold)
        Button2.ForeColor = Color.White
        Button2.Location = New Point(3, 52)
        Button2.Margin = New Padding(3, 2, 3, 2)
        Button2.Name = "Button2"
        Button2.Size = New Size(239, 38)
        Button2.TabIndex = 1
        Button2.Text = "ESCUELA"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Cambria", 12F, FontStyle.Bold)
        Button3.ForeColor = Color.White
        Button3.Location = New Point(3, 94)
        Button3.Margin = New Padding(3, 2, 3, 2)
        Button3.Name = "Button3"
        Button3.Size = New Size(239, 38)
        Button3.TabIndex = 2
        Button3.Text = "INICIO"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.FlatAppearance.BorderSize = 0
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Cambria", 12F, FontStyle.Bold)
        Button4.ForeColor = Color.White
        Button4.Location = New Point(3, 136)
        Button4.Margin = New Padding(3, 2, 3, 2)
        Button4.Name = "Button4"
        Button4.Size = New Size(239, 38)
        Button4.TabIndex = 3
        Button4.Text = "INICIO"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.FlatAppearance.BorderSize = 0
        Button5.FlatStyle = FlatStyle.Flat
        Button5.Font = New Font("Cambria", 12F, FontStyle.Bold)
        Button5.ForeColor = Color.White
        Button5.Location = New Point(3, 178)
        Button5.Margin = New Padding(3, 2, 3, 2)
        Button5.Name = "Button5"
        Button5.Size = New Size(239, 38)
        Button5.TabIndex = 4
        Button5.Text = "INICIO"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Panel4
        ' 
        Panel4.Controls.Add(pbxLogo)
        Panel4.Dock = DockStyle.Top
        Panel4.Location = New Point(0, 0)
        Panel4.Margin = New Padding(3, 2, 3, 2)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(262, 64)
        Panel4.TabIndex = 2
        ' 
        ' pbxLogo
        ' 
        pbxLogo.Image = My.Resources.Resources.Config
        pbxLogo.Location = New Point(85, 2)
        pbxLogo.Margin = New Padding(3, 2, 3, 2)
        pbxLogo.Name = "pbxLogo"
        pbxLogo.Size = New Size(93, 62)
        pbxLogo.SizeMode = PictureBoxSizeMode.Zoom
        pbxLogo.TabIndex = 1
        pbxLogo.TabStop = False
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(PictureBox1)
        Panel3.Controls.Add(Label2)
        Panel3.Dock = DockStyle.Top
        Panel3.Location = New Point(262, 0)
        Panel3.Margin = New Padding(3, 2, 3, 2)
        Panel3.Name = "Panel3"
        Panel3.Padding = New Padding(22, 0, 0, 0)
        Panel3.Size = New Size(904, 64)
        Panel3.TabIndex = 2
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Font = New Font("Cambria", 10F)
        Label4.Location = New Point(691, 39)
        Label4.Name = "Label4"
        Label4.Size = New Size(170, 16)
        Label4.TabIndex = 3
        Label4.Text = "Administrador del Sistema"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Font = New Font("Cambria", 15F)
        Label3.Location = New Point(691, 8)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 23)
        Label3.TabIndex = 2
        Label3.Text = "Usuario"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
        PictureBox1.Image = My.Resources.Resources.UserBlack
        PictureBox1.Location = New Point(634, 8)
        PictureBox1.Margin = New Padding(3, 2, 3, 2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(66, 44)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.Dock = DockStyle.Left
        Label2.Font = New Font("Cambria", 20F, FontStyle.Bold)
        Label2.Location = New Point(22, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(413, 62)
        Label2.TabIndex = 0
        Label2.Text = "CONFIGURACION"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' frmMenuPrincipal
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(233), CByte(237), CByte(245))
        ClientSize = New Size(1166, 506)
        Controls.Add(Panel3)
        Controls.Add(panelBarraIzquierda)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 2, 3, 2)
        Name = "frmMenuPrincipal"
        Text = "frmMenuPrincipal"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        panelBarraIzquierda.ResumeLayout(False)
        panelBotones.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        CType(pbxLogo, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents panelBarraIzquierda As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents pbxLogo As PictureBox
    Friend WithEvents panelBotones As FlowLayoutPanel
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
End Class
