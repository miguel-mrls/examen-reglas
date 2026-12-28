Public Class frmNumOrden

    Public mMaximo As Integer

    Public Function ObtenerNumeroDeOrden() As Integer
        Return nudNuevo.Value
    End Function
    Private Sub frmNumOrden_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        nudNuevo.Minimum = 1
        nudNuevo.Maximum = mMaximo
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub

    Private Sub btnAceptar_Click(sender As Object, e As EventArgs) Handles btnAceptar.Click
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub
End Class