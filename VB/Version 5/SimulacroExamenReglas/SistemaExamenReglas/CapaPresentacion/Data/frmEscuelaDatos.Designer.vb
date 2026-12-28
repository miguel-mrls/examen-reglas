<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEscuelaDatos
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
        btnLogoRemove = New Button()
        BtnLogoAdd = New Button()
        pbxLogo = New PictureBox()
        txtDireccion = New TextBox()
        Label3 = New Label()
        txtEscuela = New TextBox()
        Label2 = New Label()
        PanelTop = New Panel()
        BtnCancel = New Button()
        BtnDelete = New Button()
        BtnSave = New Button()
        BtnEdit = New Button()
        BtnRefresh = New Button()
        BtnBack = New Button()
        ofdLogo = New OpenFileDialog()
        Panel1.SuspendLayout()
        CType(pbxLogo, ComponentModel.ISupportInitialize).BeginInit()
        PanelTop.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(btnLogoRemove)
        Panel1.Controls.Add(BtnLogoAdd)
        Panel1.Controls.Add(pbxLogo)
        Panel1.Controls.Add(txtDireccion)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(txtEscuela)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(PanelTop)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(3, 2, 3, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(714, 481)
        Panel1.TabIndex = 0
        ' 
        ' btnLogoRemove
        ' 
        btnLogoRemove.Anchor = AnchorStyles.Top
        btnLogoRemove.BackColor = Color.DodgerBlue
        btnLogoRemove.BackgroundImage = My.Resources.Resources.ImageRemove
        btnLogoRemove.BackgroundImageLayout = ImageLayout.Zoom
        btnLogoRemove.Cursor = Cursors.Hand
        btnLogoRemove.FlatAppearance.BorderSize = 0
        btnLogoRemove.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        btnLogoRemove.FlatStyle = FlatStyle.Flat
        btnLogoRemove.Font = New Font("Cambria", 10F, FontStyle.Bold)
        btnLogoRemove.ForeColor = Color.White
        btnLogoRemove.Location = New Point(519, 214)
        btnLogoRemove.Margin = New Padding(3, 2, 3, 2)
        btnLogoRemove.Name = "btnLogoRemove"
        btnLogoRemove.Size = New Size(31, 22)
        btnLogoRemove.TabIndex = 11
        btnLogoRemove.UseVisualStyleBackColor = False
        ' 
        ' BtnLogoAdd
        ' 
        BtnLogoAdd.Anchor = AnchorStyles.Top
        BtnLogoAdd.BackColor = Color.DodgerBlue
        BtnLogoAdd.BackgroundImage = My.Resources.Resources.ImageOpen
        BtnLogoAdd.BackgroundImageLayout = ImageLayout.Zoom
        BtnLogoAdd.Cursor = Cursors.Hand
        BtnLogoAdd.FlatAppearance.BorderSize = 0
        BtnLogoAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnLogoAdd.FlatStyle = FlatStyle.Flat
        BtnLogoAdd.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnLogoAdd.ForeColor = Color.White
        BtnLogoAdd.Location = New Point(480, 214)
        BtnLogoAdd.Margin = New Padding(3, 2, 3, 2)
        BtnLogoAdd.Name = "BtnLogoAdd"
        BtnLogoAdd.Size = New Size(31, 22)
        BtnLogoAdd.TabIndex = 8
        BtnLogoAdd.UseVisualStyleBackColor = False
        ' 
        ' pbxLogo
        ' 
        pbxLogo.Anchor = AnchorStyles.Top
        pbxLogo.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(251))
        pbxLogo.BorderStyle = BorderStyle.FixedSingle
        pbxLogo.Location = New Point(357, 83)
        pbxLogo.Margin = New Padding(3, 2, 3, 2)
        pbxLogo.Name = "pbxLogo"
        pbxLogo.Size = New Size(315, 129)
        pbxLogo.SizeMode = PictureBoxSizeMode.StretchImage
        pbxLogo.TabIndex = 7
        pbxLogo.TabStop = False
        ' 
        ' txtDireccion
        ' 
        txtDireccion.Anchor = AnchorStyles.Top
        txtDireccion.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(251))
        txtDireccion.Font = New Font("Cambria", 10F)
        txtDireccion.Location = New Point(42, 151)
        txtDireccion.Margin = New Padding(3, 2, 3, 2)
        txtDireccion.MaxLength = 300
        txtDireccion.Multiline = True
        txtDireccion.Name = "txtDireccion"
        txtDireccion.Size = New Size(280, 62)
        txtDireccion.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Top
        Label3.AutoSize = True
        Label3.Font = New Font("Cambria", 11F)
        Label3.ForeColor = SystemColors.ControlText
        Label3.Location = New Point(42, 132)
        Label3.Name = "Label3"
        Label3.Size = New Size(69, 17)
        Label3.TabIndex = 5
        Label3.Text = "Dirección"
        ' 
        ' txtEscuela
        ' 
        txtEscuela.Anchor = AnchorStyles.Top
        txtEscuela.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(251))
        txtEscuela.Font = New Font("Cambria", 10F)
        txtEscuela.Location = New Point(42, 102)
        txtEscuela.Margin = New Padding(3, 2, 3, 2)
        txtEscuela.MaxLength = 100
        txtEscuela.Name = "txtEscuela"
        txtEscuela.Size = New Size(280, 23)
        txtEscuela.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Top
        Label2.AutoSize = True
        Label2.Font = New Font("Cambria", 11F)
        Label2.ForeColor = SystemColors.ControlText
        Label2.Location = New Point(42, 83)
        Label2.Name = "Label2"
        Label2.Size = New Size(142, 17)
        Label2.TabIndex = 3
        Label2.Text = "Nombre de la Escuela"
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
        PanelTop.Padding = New Padding(4, 4, 4, 4)
        PanelTop.Size = New Size(714, 30)
        PanelTop.TabIndex = 2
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
        ' ofdLogo
        ' 
        ofdLogo.FileName = "OpenFileDialog1"
        ofdLogo.Filter = "Image Files|*.jpg;*.jpeg;*.png"
        ' 
        ' frmEscuelaDatos
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(233), CByte(237), CByte(245))
        ClientSize = New Size(714, 481)
        ControlBox = False
        Controls.Add(Panel1)
        Margin = New Padding(3, 2, 3, 2)
        Name = "frmEscuelaDatos"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Escuela Datos"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(pbxLogo, ComponentModel.ISupportInitialize).EndInit()
        PanelTop.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PanelTop As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents txtEscuela As TextBox
    Friend WithEvents pbxLogo As PictureBox
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnBack As Button
    Friend WithEvents btnLogoRemove As Button
    Friend WithEvents BtnLogoAdd As Button
    Friend WithEvents BtnRefresh As Button
    Friend WithEvents BtnEdit As Button
    Friend WithEvents BtnDelete As Button
    Friend WithEvents BtnSave As Button
    Friend WithEvents BtnCancel As Button
    Friend WithEvents ofdLogo As OpenFileDialog
End Class
