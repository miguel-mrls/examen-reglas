<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTemas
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
        Panel2 = New Panel()
        BtnLast = New Button()
        BtnNext = New Button()
        BtnBack = New Button()
        BtnFirst = New Button()
        LblPaginaNdeN = New Label()
        LblRegistroxPagina = New Label()
        CbxMostrar = New ComboBox()
        Label4 = New Label()
        LblTotalRegistros = New Label()
        DgvListado = New DataGridView()
        BtnExcel = New Button()
        BtnCopy = New Button()
        BtnNew = New Button()
        BtnRefresh = New Button()
        BtnClear = New Button()
        Label3 = New Label()
        TxtBuscar = New TextBox()
        Label2 = New Label()
        CbxEstado = New ComboBox()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(DgvListado, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(Panel2)
        Panel1.Controls.Add(DgvListado)
        Panel1.Controls.Add(BtnExcel)
        Panel1.Controls.Add(BtnCopy)
        Panel1.Controls.Add(BtnNew)
        Panel1.Controls.Add(BtnRefresh)
        Panel1.Controls.Add(BtnClear)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(TxtBuscar)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(CbxEstado)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(3, 2, 3, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(738, 481)
        Panel1.TabIndex = 0
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(BtnLast)
        Panel2.Controls.Add(BtnNext)
        Panel2.Controls.Add(BtnBack)
        Panel2.Controls.Add(BtnFirst)
        Panel2.Controls.Add(LblPaginaNdeN)
        Panel2.Controls.Add(LblRegistroxPagina)
        Panel2.Controls.Add(CbxMostrar)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(LblTotalRegistros)
        Panel2.Dock = DockStyle.Bottom
        Panel2.Location = New Point(0, 431)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(738, 50)
        Panel2.TabIndex = 16
        ' 
        ' BtnLast
        ' 
        BtnLast.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnLast.BackColor = Color.DodgerBlue
        BtnLast.BackgroundImage = My.Resources.Resources.ListLast
        BtnLast.BackgroundImageLayout = ImageLayout.Zoom
        BtnLast.Cursor = Cursors.Hand
        BtnLast.FlatAppearance.BorderSize = 0
        BtnLast.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnLast.FlatStyle = FlatStyle.Flat
        BtnLast.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnLast.ForeColor = Color.White
        BtnLast.Location = New Point(701, 10)
        BtnLast.Margin = New Padding(3, 2, 3, 2)
        BtnLast.Name = "BtnLast"
        BtnLast.Size = New Size(25, 22)
        BtnLast.TabIndex = 23
        BtnLast.UseVisualStyleBackColor = False
        ' 
        ' BtnNext
        ' 
        BtnNext.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnNext.BackColor = Color.DodgerBlue
        BtnNext.BackgroundImage = My.Resources.Resources.ListForward
        BtnNext.BackgroundImageLayout = ImageLayout.Zoom
        BtnNext.Cursor = Cursors.Hand
        BtnNext.FlatAppearance.BorderSize = 0
        BtnNext.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnNext.FlatStyle = FlatStyle.Flat
        BtnNext.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnNext.ForeColor = Color.White
        BtnNext.Location = New Point(675, 10)
        BtnNext.Margin = New Padding(3, 2, 3, 2)
        BtnNext.Name = "BtnNext"
        BtnNext.Size = New Size(25, 22)
        BtnNext.TabIndex = 22
        BtnNext.UseVisualStyleBackColor = False
        ' 
        ' BtnBack
        ' 
        BtnBack.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnBack.BackColor = Color.DodgerBlue
        BtnBack.BackgroundImage = My.Resources.Resources.ListBack
        BtnBack.BackgroundImageLayout = ImageLayout.Zoom
        BtnBack.Cursor = Cursors.Hand
        BtnBack.FlatAppearance.BorderSize = 0
        BtnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnBack.FlatStyle = FlatStyle.Flat
        BtnBack.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnBack.ForeColor = Color.White
        BtnBack.Location = New Point(648, 10)
        BtnBack.Margin = New Padding(3, 2, 3, 2)
        BtnBack.Name = "BtnBack"
        BtnBack.Size = New Size(25, 22)
        BtnBack.TabIndex = 21
        BtnBack.UseVisualStyleBackColor = False
        ' 
        ' BtnFirst
        ' 
        BtnFirst.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnFirst.BackColor = Color.DodgerBlue
        BtnFirst.BackgroundImage = My.Resources.Resources.ListFirst
        BtnFirst.BackgroundImageLayout = ImageLayout.Zoom
        BtnFirst.Cursor = Cursors.Hand
        BtnFirst.FlatAppearance.BorderSize = 0
        BtnFirst.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnFirst.FlatStyle = FlatStyle.Flat
        BtnFirst.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnFirst.ForeColor = Color.White
        BtnFirst.Location = New Point(622, 10)
        BtnFirst.Margin = New Padding(3, 2, 3, 2)
        BtnFirst.Name = "BtnFirst"
        BtnFirst.Size = New Size(25, 22)
        BtnFirst.TabIndex = 20
        BtnFirst.UseVisualStyleBackColor = False
        ' 
        ' LblPaginaNdeN
        ' 
        LblPaginaNdeN.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        LblPaginaNdeN.AutoSize = True
        LblPaginaNdeN.Font = New Font("Cambria", 11F)
        LblPaginaNdeN.Location = New Point(467, 12)
        LblPaginaNdeN.Name = "LblPaginaNdeN"
        LblPaginaNdeN.RightToLeft = RightToLeft.Yes
        LblPaginaNdeN.Size = New Size(141, 17)
        LblPaginaNdeN.TabIndex = 19
        LblPaginaNdeN.Text = "Pagina 1 de 1 Paginas"
        LblPaginaNdeN.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' LblRegistroxPagina
        ' 
        LblRegistroxPagina.Anchor = AnchorStyles.Top
        LblRegistroxPagina.AutoSize = True
        LblRegistroxPagina.Font = New Font("Cambria", 11F)
        LblRegistroxPagina.Location = New Point(307, 12)
        LblRegistroxPagina.Name = "LblRegistroxPagina"
        LblRegistroxPagina.Size = New Size(146, 17)
        LblRegistroxPagina.TabIndex = 18
        LblRegistroxPagina.Text = "0 Registros por pagina"
        LblRegistroxPagina.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' CbxMostrar
        ' 
        CbxMostrar.Anchor = AnchorStyles.Top
        CbxMostrar.DropDownStyle = ComboBoxStyle.DropDownList
        CbxMostrar.FormattingEnabled = True
        CbxMostrar.Location = New Point(221, 9)
        CbxMostrar.Name = "CbxMostrar"
        CbxMostrar.Size = New Size(80, 23)
        CbxMostrar.TabIndex = 17
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Top
        Label4.AutoSize = True
        Label4.Font = New Font("Cambria", 11F)
        Label4.Location = New Point(153, 12)
        Label4.Name = "Label4"
        Label4.Size = New Size(62, 17)
        Label4.TabIndex = 17
        Label4.Text = "Mostrar:"
        ' 
        ' LblTotalRegistros
        ' 
        LblTotalRegistros.AutoSize = True
        LblTotalRegistros.Font = New Font("Cambria", 11F)
        LblTotalRegistros.Location = New Point(12, 12)
        LblTotalRegistros.Name = "LblTotalRegistros"
        LblTotalRegistros.Size = New Size(110, 17)
        LblTotalRegistros.TabIndex = 9
        LblTotalRegistros.Text = "Total Registro: 0"
        ' 
        ' DgvListado
        ' 
        DgvListado.AllowUserToAddRows = False
        DgvListado.AllowUserToDeleteRows = False
        DgvListado.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        DgvListado.BackgroundColor = Color.White
        DgvListado.BorderStyle = BorderStyle.None
        DgvListado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvListado.Location = New Point(12, 71)
        DgvListado.Name = "DgvListado"
        DgvListado.ReadOnly = True
        DgvListado.Size = New Size(714, 341)
        DgvListado.TabIndex = 15
        ' 
        ' BtnExcel
        ' 
        BtnExcel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnExcel.BackColor = Color.DodgerBlue
        BtnExcel.BackgroundImage = My.Resources.Resources.Excel
        BtnExcel.BackgroundImageLayout = ImageLayout.Zoom
        BtnExcel.Cursor = Cursors.Hand
        BtnExcel.FlatAppearance.BorderSize = 0
        BtnExcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnExcel.FlatStyle = FlatStyle.Flat
        BtnExcel.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnExcel.ForeColor = Color.White
        BtnExcel.Location = New Point(695, 32)
        BtnExcel.Margin = New Padding(3, 2, 3, 2)
        BtnExcel.Name = "BtnExcel"
        BtnExcel.Size = New Size(31, 22)
        BtnExcel.TabIndex = 14
        BtnExcel.UseVisualStyleBackColor = False
        ' 
        ' BtnCopy
        ' 
        BtnCopy.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnCopy.BackColor = Color.DodgerBlue
        BtnCopy.BackgroundImage = My.Resources.Resources.FileCopy
        BtnCopy.BackgroundImageLayout = ImageLayout.Zoom
        BtnCopy.Cursor = Cursors.Hand
        BtnCopy.FlatAppearance.BorderSize = 0
        BtnCopy.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnCopy.FlatStyle = FlatStyle.Flat
        BtnCopy.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnCopy.ForeColor = Color.White
        BtnCopy.Location = New Point(660, 32)
        BtnCopy.Margin = New Padding(3, 2, 3, 2)
        BtnCopy.Name = "BtnCopy"
        BtnCopy.Size = New Size(31, 22)
        BtnCopy.TabIndex = 13
        BtnCopy.UseVisualStyleBackColor = False
        ' 
        ' BtnNew
        ' 
        BtnNew.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnNew.BackColor = Color.DodgerBlue
        BtnNew.BackgroundImage = My.Resources.Resources.FileNew
        BtnNew.BackgroundImageLayout = ImageLayout.Zoom
        BtnNew.Cursor = Cursors.Hand
        BtnNew.FlatAppearance.BorderSize = 0
        BtnNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnNew.FlatStyle = FlatStyle.Flat
        BtnNew.Font = New Font("Cambria", 10.0F, FontStyle.Bold)
        BtnNew.ForeColor = Color.White
        BtnNew.Location = New Point(625, 32)
        BtnNew.Margin = New Padding(3, 2, 3, 2)
        BtnNew.Name = "BtnNew"
        BtnNew.Size = New Size(31, 22)
        BtnNew.TabIndex = 12
        BtnNew.UseVisualStyleBackColor = False
        ' 
        ' BtnRefresh
        ' 
        BtnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnRefresh.BackColor = Color.DodgerBlue
        BtnRefresh.BackgroundImage = My.Resources.Resources.Refresh
        BtnRefresh.BackgroundImageLayout = ImageLayout.Zoom
        BtnRefresh.Cursor = Cursors.Hand
        BtnRefresh.FlatAppearance.BorderSize = 0
        BtnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnRefresh.FlatStyle = FlatStyle.Flat
        BtnRefresh.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnRefresh.ForeColor = Color.White
        BtnRefresh.Location = New Point(592, 32)
        BtnRefresh.Margin = New Padding(3, 2, 3, 2)
        BtnRefresh.Name = "BtnRefresh"
        BtnRefresh.Size = New Size(31, 22)
        BtnRefresh.TabIndex = 11
        BtnRefresh.UseVisualStyleBackColor = False
        ' 
        ' BtnClear
        ' 
        BtnClear.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnClear.BackColor = Color.DodgerBlue
        BtnClear.BackgroundImage = My.Resources.Resources.Clear
        BtnClear.BackgroundImageLayout = ImageLayout.Zoom
        BtnClear.Cursor = Cursors.Hand
        BtnClear.FlatAppearance.BorderSize = 0
        BtnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(90), CByte(155), CByte(255))
        BtnClear.FlatStyle = FlatStyle.Flat
        BtnClear.Font = New Font("Cambria", 10F, FontStyle.Bold)
        BtnClear.ForeColor = Color.White
        BtnClear.Location = New Point(546, 32)
        BtnClear.Margin = New Padding(3, 2, 3, 2)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(31, 22)
        BtnClear.TabIndex = 10
        BtnClear.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label3.AutoSize = True
        Label3.Font = New Font("Cambria", 11F)
        Label3.Location = New Point(298, 10)
        Label3.Name = "Label3"
        Label3.RightToLeft = RightToLeft.Yes
        Label3.Size = New Size(140, 17)
        Label3.TabIndex = 9
        Label3.Text = "Buscar por Id o Tema"
        ' 
        ' TxtBuscar
        ' 
        TxtBuscar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        TxtBuscar.Location = New Point(298, 30)
        TxtBuscar.Name = "TxtBuscar"
        TxtBuscar.Size = New Size(242, 23)
        TxtBuscar.TabIndex = 8
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Top
        Label2.AutoSize = True
        Label2.Font = New Font("Cambria", 11F)
        Label2.Location = New Point(172, 11)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 17)
        Label2.TabIndex = 7
        Label2.Text = "Estado:"
        ' 
        ' CbxEstado
        ' 
        CbxEstado.Anchor = AnchorStyles.Top
        CbxEstado.DropDownStyle = ComboBoxStyle.DropDownList
        CbxEstado.FormattingEnabled = True
        CbxEstado.Location = New Point(172, 31)
        CbxEstado.Name = "CbxEstado"
        CbxEstado.Size = New Size(120, 23)
        CbxEstado.TabIndex = 6
        ' 
        ' frmTemas
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(233), CByte(237), CByte(245))
        ClientSize = New Size(738, 481)
        ControlBox = False
        Controls.Add(Panel1)
        Margin = New Padding(3, 2, 3, 2)
        Name = "frmTemas"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Temas"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(DgvListado, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnClear As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtBuscar As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents CbxEstado As ComboBox
    Friend WithEvents BtnRefresh As Button
    Friend WithEvents DgvListado As DataGridView
    Friend WithEvents BtnExcel As Button
    Friend WithEvents BtnCopy As Button
    Friend WithEvents BtnNew As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents LblTotalRegistros As Label
    Friend WithEvents CbxMostrar As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents LblPaginaNdeN As Label
    Friend WithEvents LblRegistroxPagina As Label
    Friend WithEvents BtnBack As Button
    Friend WithEvents BtnFirst As Button
    Friend WithEvents BtnLast As Button
    Friend WithEvents BtnNext As Button
End Class
