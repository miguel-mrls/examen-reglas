<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTemasDatos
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
        PanelTop = New Panel()
        BtnCancel = New Button()
        BtnDelete = New Button()
        BtnSave = New Button()
        BtnEdit = New Button()
        BtnRefresh = New Button()
        BtnBack = New Button()
        txtTema = New TextBox()
        Label3 = New Label()
        txtIdTema = New TextBox()
        Label2 = New Label()
        Panel1 = New Panel()
        LblEstado = New Label()
        Label1 = New Label()
        PanelTop.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelTop
        ' 
        PanelTop.BackColor = Color.DodgerBlue
        PanelTop.Controls.Add(BtnCancel)
        PanelTop.Controls.Add(BtnDelete)
        PanelTop.Controls.Add(BtnSave)
        PanelTop.Controls.Add(BtnEdit)
        PanelTop.Controls.Add(BtnRefresh)
        PanelTop.Controls.Add(BtnBack)
        PanelTop.Dock = DockStyle.Top
        PanelTop.Location = New Point(0, 0)
        PanelTop.Margin = New Padding(3, 2, 3, 2)
        PanelTop.Name = "PanelTop"
        PanelTop.Padding = New Padding(4)
        PanelTop.Size = New Size(714, 30)
        PanelTop.TabIndex = 3
        ' 
        ' BtnCancel
        ' 
        BtnCancel.BackgroundImage = My.Resources.Resources.Denied
        BtnCancel.BackgroundImageLayout = ImageLayout.Zoom
        BtnCancel.Cursor = Cursors.Hand
        BtnCancel.Dock = DockStyle.Left
        BtnCancel.FlatAppearance.BorderSize = 0
        BtnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnCancel.FlatStyle = FlatStyle.Flat
        BtnCancel.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnCancel.ForeColor = Color.White
        BtnCancel.Location = New Point(159, 4)
        BtnCancel.Margin = New Padding(3, 2, 3, 2)
        BtnCancel.Name = "BtnCancel"
        BtnCancel.Size = New Size(31, 22)
        BtnCancel.TabIndex = 7
        BtnCancel.UseVisualStyleBackColor = False
        ' 
        ' BtnDelete
        ' 
        BtnDelete.BackgroundImage = My.Resources.Resources.Delete
        BtnDelete.BackgroundImageLayout = ImageLayout.Zoom
        BtnDelete.Cursor = Cursors.Hand
        BtnDelete.Dock = DockStyle.Left
        BtnDelete.FlatAppearance.BorderSize = 0
        BtnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnDelete.FlatStyle = FlatStyle.Flat
        BtnDelete.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnDelete.ForeColor = Color.White
        BtnDelete.Location = New Point(128, 4)
        BtnDelete.Margin = New Padding(3, 2, 3, 2)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(31, 22)
        BtnDelete.TabIndex = 6
        BtnDelete.UseVisualStyleBackColor = False
        ' 
        ' BtnSave
        ' 
        BtnSave.BackgroundImage = My.Resources.Resources.Save
        BtnSave.BackgroundImageLayout = ImageLayout.Zoom
        BtnSave.Cursor = Cursors.Hand
        BtnSave.Dock = DockStyle.Left
        BtnSave.FlatAppearance.BorderSize = 0
        BtnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnSave.FlatStyle = FlatStyle.Flat
        BtnSave.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnSave.ForeColor = Color.White
        BtnSave.Location = New Point(97, 4)
        BtnSave.Margin = New Padding(3, 2, 3, 2)
        BtnSave.Name = "BtnSave"
        BtnSave.Size = New Size(31, 22)
        BtnSave.TabIndex = 5
        BtnSave.UseVisualStyleBackColor = False
        ' 
        ' BtnEdit
        ' 
        BtnEdit.BackgroundImage = My.Resources.Resources.Edit
        BtnEdit.BackgroundImageLayout = ImageLayout.Zoom
        BtnEdit.Cursor = Cursors.Hand
        BtnEdit.Dock = DockStyle.Left
        BtnEdit.FlatAppearance.BorderSize = 0
        BtnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnEdit.FlatStyle = FlatStyle.Flat
        BtnEdit.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnEdit.ForeColor = Color.White
        BtnEdit.Location = New Point(66, 4)
        BtnEdit.Margin = New Padding(3, 2, 3, 2)
        BtnEdit.Name = "BtnEdit"
        BtnEdit.Size = New Size(31, 22)
        BtnEdit.TabIndex = 4
        BtnEdit.UseVisualStyleBackColor = False
        ' 
        ' BtnRefresh
        ' 
        BtnRefresh.BackgroundImage = My.Resources.Resources.Refresh
        BtnRefresh.BackgroundImageLayout = ImageLayout.Zoom
        BtnRefresh.Cursor = Cursors.Hand
        BtnRefresh.Dock = DockStyle.Left
        BtnRefresh.FlatAppearance.BorderSize = 0
        BtnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnRefresh.FlatStyle = FlatStyle.Flat
        BtnRefresh.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnRefresh.ForeColor = Color.White
        BtnRefresh.Location = New Point(35, 4)
        BtnRefresh.Margin = New Padding(3, 2, 3, 2)
        BtnRefresh.Name = "BtnRefresh"
        BtnRefresh.Size = New Size(31, 22)
        BtnRefresh.TabIndex = 3
        BtnRefresh.UseVisualStyleBackColor = False
        ' 
        ' BtnBack
        ' 
        BtnBack.BackgroundImage = My.Resources.Resources.Back
        BtnBack.BackgroundImageLayout = ImageLayout.Zoom
        BtnBack.Cursor = Cursors.Hand
        BtnBack.Dock = DockStyle.Left
        BtnBack.FlatAppearance.BorderSize = 0
        BtnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnBack.FlatStyle = FlatStyle.Flat
        BtnBack.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnBack.ForeColor = Color.White
        BtnBack.Location = New Point(4, 4)
        BtnBack.Margin = New Padding(3, 2, 3, 2)
        BtnBack.Name = "BtnBack"
        BtnBack.Size = New Size(31, 22)
        BtnBack.TabIndex = 2
        BtnBack.UseVisualStyleBackColor = False
        ' 
        ' txtTema
        ' 
        txtTema.Anchor = AnchorStyles.Top
        txtTema.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(251))
        txtTema.Font = New Font("Cambria", 10F)
        txtTema.Location = New Point(217, 146)
        txtTema.Margin = New Padding(3, 2, 3, 2)
        txtTema.MaxLength = 300
        txtTema.Multiline = True
        txtTema.Name = "txtTema"
        txtTema.Size = New Size(280, 62)
        txtTema.TabIndex = 10
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Top
        Label3.AutoSize = True
        Label3.Font = New Font("Cambria", 11F)
        Label3.ForeColor = SystemColors.ControlText
        Label3.Location = New Point(217, 127)
        Label3.Name = "Label3"
        Label3.Size = New Size(42, 17)
        Label3.TabIndex = 9
        Label3.Text = "Tema"
        ' 
        ' txtIdTema
        ' 
        txtIdTema.Anchor = AnchorStyles.Top
        txtIdTema.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(251))
        txtIdTema.Font = New Font("Cambria", 10F)
        txtIdTema.Location = New Point(217, 102)
        txtIdTema.Margin = New Padding(3, 2, 3, 2)
        txtIdTema.MaxLength = 100
        txtIdTema.Name = "txtIdTema"
        txtIdTema.ReadOnly = True
        txtIdTema.Size = New Size(280, 23)
        txtIdTema.TabIndex = 8
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Top
        Label2.AutoSize = True
        Label2.Font = New Font("Cambria", 11F)
        Label2.ForeColor = SystemColors.ControlText
        Label2.Location = New Point(217, 83)
        Label2.Name = "Label2"
        Label2.Size = New Size(23, 17)
        Label2.TabIndex = 7
        Label2.Text = "ID"
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(LblEstado)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(txtTema)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(txtIdTema)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(714, 481)
        Panel1.TabIndex = 11
        ' 
        ' LblEstado
        ' 
        LblEstado.Anchor = AnchorStyles.Top
        LblEstado.AutoSize = True
        LblEstado.Font = New Font("Cambria", 11F)
        LblEstado.ForeColor = SystemColors.ControlText
        LblEstado.Location = New Point(278, 249)
        LblEstado.Name = "LblEstado"
        LblEstado.Size = New Size(51, 17)
        LblEstado.TabIndex = 12
        LblEstado.Text = "Estado"
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Top
        Label1.AutoSize = True
        Label1.Font = New Font("Cambria", 11F)
        Label1.ForeColor = SystemColors.ControlText
        Label1.Location = New Point(217, 249)
        Label1.Name = "Label1"
        Label1.Size = New Size(55, 17)
        Label1.TabIndex = 11
        Label1.Text = "Estado:"
        ' 
        ' frmTemasDatos
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(233), CByte(237), CByte(245))
        ClientSize = New Size(714, 481)
        ControlBox = False
        Controls.Add(PanelTop)
        Controls.Add(Panel1)
        Name = "frmTemasDatos"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Temas Datos"
        PanelTop.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelTop As Panel
    Friend WithEvents BtnCancel As Button
    Friend WithEvents BtnDelete As Button
    Friend WithEvents BtnSave As Button
    Friend WithEvents BtnEdit As Button
    Friend WithEvents BtnRefresh As Button
    Friend WithEvents BtnBack As Button
    Friend WithEvents txtTema As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtIdTema As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents LblEstado As Label
    Friend WithEvents Label1 As Label
End Class
