Imports System.Drawing.Drawing2D
Public Class RadioButton_
    Inherits RadioButton

    Private checkedColor As Color = Color.Red
    Private unCheckedColor As Color = Color.Gray

    Public Property CheckColor As Color
        Get
            Return checkedColor
        End Get
        Set(ByVal value As Color)
            checkedColor = value
            Me.Invalidate()
        End Set
    End Property

    Public Property UnCheckColor As Color
        Get
            Return unCheckedColor
        End Get
        Set(ByVal value As Color)
            unCheckedColor = value
            Me.Invalidate()
        End Set
    End Property

    Public Sub New()
        Me.MinimumSize = New Size(0, 0)
        Me.Padding = New Padding(0, 0, 0, 0)
    End Sub

    Protected Overrides Sub OnPaint(ByVal pevent As PaintEventArgs)
        MyBase.OnPaint(pevent)
        Dim graphics As Graphics = pevent.Graphics
        graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim rbBorderSize As Single = 18.0F
        Dim rbCheckSize As Single = 12.0F

        Dim rectRbBorder As RectangleF = New RectangleF(0.5F, (Me.Height - rbBorderSize) / 2, rbBorderSize, rbBorderSize)
        Dim rectRbCheck As RectangleF = New RectangleF(rectRbBorder.X + ((rectRbBorder.Width - rbCheckSize) / 2),
                                                       (Me.Height - rbCheckSize) / 2,
                                                       rbCheckSize, rbCheckSize)

        Using penBorder As New Pen(checkedColor, 1.6F),
              brushRbCheck As New SolidBrush(checkedColor),
              brushText As New SolidBrush(Me.ForeColor)

            graphics.Clear(Me.BackColor)

            If Me.Checked Then
                graphics.DrawEllipse(penBorder, rectRbBorder)
                graphics.FillEllipse(brushRbCheck, rectRbCheck)
            Else
                penBorder.Color = unCheckedColor
                graphics.DrawEllipse(penBorder, rectRbBorder)
            End If

            graphics.DrawString(Me.Text, Me.Font, brushText,
                                CSng(rbBorderSize + 8),
                                CSng((Me.Height - TextRenderer.MeasureText(Me.Text, Me.Font).Height) / 2))
        End Using
    End Sub

End Class
