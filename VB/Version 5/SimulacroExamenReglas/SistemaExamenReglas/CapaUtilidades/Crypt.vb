'Imports System.Data.SqlTypes
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Module Crypt

    Public Function CryptSHA256Hash(input As String) As String 'Encriptado SHA-256 Función unidireccional
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytesTexto = Encoding.UTF8.GetBytes(input)
            Dim hashBytes = sha256.ComputeHash(bytesTexto)
            Return BitConverter.ToString(hashBytes).Replace("-", "").ToLower()
        End Using
    End Function

    Public Function CryptAES_Encrypt(input As String) As String 'Encriptado AES
        If String.IsNullOrEmpty(input) Then Return String.Empty

        Dim keyString As String = AppPwdKey.PadRight(32).Substring(0, 32)
        Dim keyBytes As Byte() = Encoding.UTF8.GetBytes(keyString)
        Dim inputBytes As Byte() = Encoding.UTF8.GetBytes(input)

        Using aes As Aes = Aes.Create()
            aes.Key = keyBytes
            aes.Mode = CipherMode.ECB
            aes.Padding = PaddingMode.PKCS7

            Using encryptor As ICryptoTransform = aes.CreateEncryptor()
                Dim encryptedBytes As Byte() = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length)
                Return Convert.ToBase64String(encryptedBytes)
            End Using
        End Using
    End Function

    Public Function CryptAES_Decrypt(input As String) As String 'Desencriptado AES
        If String.IsNullOrEmpty(input) Then Return String.Empty

        ' Aseguramos longitud de 32 bytes (AES-256)
        Dim keyString As String = AppPwdKey.PadRight(32).Substring(0, 32)
        Dim keyBytes As Byte() = Encoding.UTF8.GetBytes(keyString)
        Dim encryptedBytes As Byte() = Convert.FromBase64String(input)

        'Using aes As New AesCryptoServiceProvider()
        Using aes As Aes = Aes.Create()
            aes.Key = keyBytes
            aes.Mode = CipherMode.ECB
            aes.Padding = PaddingMode.PKCS7

            Using decryptor As ICryptoTransform = aes.CreateDecryptor()
                Dim decryptedBytes As Byte() = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length)
                Return Encoding.UTF8.GetString(decryptedBytes)
            End Using
        End Using
    End Function

    Public Function GetUniqueId(input As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim combinedText As String = input
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(combinedText)

            ' Calcula el hash SHA256.
            Dim hashBytes As Byte() = sha256.ComputeHash(bytes)

            ' Convierte el hash en una cadena hexadecimal.
            Dim hexString As New StringBuilder()
            For Each b As Byte In hashBytes
                hexString.Append(b.ToString("x2"))
            Next

            ' Toma los primeros 10 dígitos del hash como código.
            Dim codigo As String = hexString.ToString().Substring(0, 10).Trim.ToUpper

            ' Devuelve el código de 10 dígitos generado.
            Return codigo
        End Using
    End Function

End Module
