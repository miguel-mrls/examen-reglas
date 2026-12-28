Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D

<DesignerCategory("Code")>
Public Class IconButton_
    Inherits Button

    Private Const CatIconOptions As String = "Icon Options"

    ' ==== Campos privados ====
    Private _iconImage As Image
    Private _iconSize As Size = New Size(32, 32)
    Private _iconRotation As Single = 0.0F
    Private _iconFlip As FlipMode = FlipMode.None
    Private _iconImageAlign As ContentAlignment = ContentAlignment.MiddleLeft

    ' ==== Enum Flip ====
    Public Enum FlipMode
        None
        Horizontal
        Vertical
        Both
    End Enum

    ' ==== Propiedades públicas (diseñador) ====
    <Category(CatIconOptions), Description("Imagen que se mostrará en el botón. Si no se asigna, el botón se comporta normalmente.")>
    Public Property IconImage As Image
        Get
            Return _iconImage
        End Get
        Set(value As Image)
            _iconImage = value
            Invalidate()
        End Set
    End Property

    <Category(CatIconOptions), Description("Tamaño del icono (ancho, alto).")>
    Public Property IconSize As Size
        Get
            Return _iconSize
        End Get
        Set(value As Size)
            If value.Width > 0 AndAlso value.Height > 0 Then
                _iconSize = value
                Invalidate()
            End If
        End Set
    End Property

    <Category(CatIconOptions), Description("Rotación del icono en grados (solo visual).")>
    Public Property IconRotation As Single
        Get
            Return _iconRotation
        End Get
        Set(value As Single)
            _iconRotation = value Mod 360
            Invalidate()
        End Set
    End Property

    <Category(CatIconOptions), Description("Voltear el icono (None, Horizontal, Vertical, Both).")>
    Public Property IconFlip As FlipMode
        Get
            Return _iconFlip
        End Get
        Set(value As FlipMode)
            _iconFlip = value
            Invalidate()
        End Set
    End Property

    <Category(CatIconOptions), Description("Alineación del icono dentro del área de contenido del botón.")>
    Public Property IconImageAlign As ContentAlignment
        Get
            Return _iconImageAlign
        End Get
        Set(value As ContentAlignment)
            _iconImageAlign = value
            Invalidate()
        End Set
    End Property

    ' ==== Constructor ====
    Public Sub New()
        MyBase.New()
        ' Mantener apariencia nativa
        Me.FlatStyle = FlatStyle.Standard
    End Sub

    ' ==== OnPaint: dejamos que el botón dibuje fondo y texto, nosotros dibujamos solo la imagen ====
    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
        ' Primero, dejar que el botón dibuje su fondo y texto (preserva hover/click/foco, etc.)
        MyBase.OnPaint(pevent)

        If _iconImage Is Nothing Then
            Return
        End If

        Dim g As Graphics = pevent.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.CompositingMode = CompositingMode.SourceOver
        g.CompositingQuality = CompositingQuality.HighQuality

        ' Área de contenido que respeta Padding
        Dim contentRect As Rectangle = Rectangle.Inflate(Me.ClientRectangle, -Me.Padding.Left, -Me.Padding.Top)
        contentRect.Width -= Me.Padding.Right
        contentRect.Height -= Me.Padding.Bottom

        ' Calcular rectángulo donde se dibujará el icono, según IconImageAlign y IconSize
        Dim iconRect As Rectangle = GetAlignedRectangle(contentRect, _iconSize, _iconImageAlign)

        ' Guardar estado gráfico
        Dim state = g.Save()

        ' Centro del icono para transformaciones
        Dim cx As Single = iconRect.X + iconRect.Width / 2.0F
        Dim cy As Single = iconRect.Y + iconRect.Height / 2.0F

        ' Mover al centro
        g.TranslateTransform(cx, cy)

        ' Aplicar flip mediante escalado
        Select Case _iconFlip
            Case FlipMode.Horizontal
                g.ScaleTransform(-1.0F, 1.0F)
            Case FlipMode.Vertical
                g.ScaleTransform(1.0F, -1.0F)
            Case FlipMode.Both
                g.ScaleTransform(-1.0F, -1.0F)
        End Select

        ' Rotación (después del flip para comportamiento intuitivo)
        If _iconRotation <> 0.0F Then
            g.RotateTransform(_iconRotation)
        End If

        ' Volver la referencia al origen
        g.TranslateTransform(-cx, -cy)

        ' Dibujar la imagen escalada al rect calculado (esto preserva alfa y colores)
        g.DrawImage(_iconImage, iconRect)

        ' Restaurar estado gráfico
        g.Restore(state)
    End Sub

    ' ==== Helper: obtener rect alineado dentro de un contenedor ====
    Private Function GetAlignedRectangle(container As Rectangle, size As Size, align As ContentAlignment) As Rectangle
        Dim x As Integer = container.X
        Dim y As Integer = container.Y

        Select Case align
            Case ContentAlignment.TopLeft
                x = container.Left
                y = container.Top
            Case ContentAlignment.TopCenter
                x = container.Left + (container.Width - size.Width) \ 2
                y = container.Top
            Case ContentAlignment.TopRight
                x = container.Right - size.Width
                y = container.Top
            Case ContentAlignment.MiddleLeft
                x = container.Left
                y = container.Top + (container.Height - size.Height) \ 2
            Case ContentAlignment.MiddleCenter
                x = container.Left + (container.Width - size.Width) \ 2
                y = container.Top + (container.Height - size.Height) \ 2
            Case ContentAlignment.MiddleRight
                x = container.Right - size.Width
                y = container.Top + (container.Height - size.Height) \ 2
            Case ContentAlignment.BottomLeft
                x = container.Left
                y = container.Bottom - size.Height
            Case ContentAlignment.BottomCenter
                x = container.Left + (container.Width - size.Width) \ 2
                y = container.Bottom - size.Height
            Case ContentAlignment.BottomRight
                x = container.Right - size.Width
                y = container.Bottom - size.Height
            Case Else
                x = container.Left
                y = container.Top
        End Select

        Return New Rectangle(x, y, size.Width, size.Height)
    End Function

End Class
