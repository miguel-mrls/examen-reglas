Public Class frmAcercaDeSerial

    Private NegConex As New nConexion
    Private cFunc As New cFuncionesGlobales
    Private _Crypt As New dCryptography

    Private Sub frmAcercaDeSerial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim nombrePC As String = Environment.MachineName
            Dim cpuSerialNumber As String = cFunc.GetCPUSerialNumber()
            Dim hddSerialNumber As String = cFunc.GetHardDriveSerialNumber()
            Dim macAddress As String = cFunc.GetMACAddress()

            txtPropietario.Text = nombrePC
            txtSerieCPU.Text = cpuSerialNumber
            txtDiscoDuro.Text = hddSerialNumber
            txtIDPropietario.Text = _Crypt.GetUniqueId(cpuSerialNumber & hddSerialNumber)
            txtIDSistema.Text = macAddress
            txtSerial.Text = NegConex.ConexionObtenerSerial
        Catch ex As Exception
            MessageBox.Show("Error : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class