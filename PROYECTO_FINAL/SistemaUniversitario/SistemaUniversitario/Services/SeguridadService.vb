Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Gestiona el hash y verificación segura de contraseñas usando SHA-256 con salt aleatorio,
''' manteniendo compatibilidad con migración gradual de contraseñas heredadas en texto plano.
''' </summary>
Public NotInheritable Class SeguridadService

    Private Const PrefijoHash As String = "SHA256$"

    Private Sub New()
    End Sub

    Public Shared Function EsHashSeguro(valorAlmacenado As String) As Boolean
        If String.IsNullOrWhiteSpace(valorAlmacenado) Then Return False
        Return valorAlmacenado.StartsWith(PrefijoHash, StringComparison.Ordinal) AndAlso
               valorAlmacenado.Split("$"c).Length = 3
    End Function

    Public Shared Function GenerarHash(textoPlano As String) As String
        Dim bytesSalt(15) As Byte
        Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
            rng.GetBytes(bytesSalt)
        End Using
        Dim saltHex As String = Convert.ToHexString(bytesSalt)
        Dim hashHex As String = CalcularSha256Hex(saltHex & ":" & If(textoPlano, String.Empty))
        Return PrefijoHash & saltHex & "$" & hashHex
    End Function

    Public Shared Function VerificarContrasena(textoIngresado As String, valorAlmacenado As String, ByRef requiereMigracion As Boolean) As Boolean
        requiereMigracion = False
        If String.IsNullOrEmpty(valorAlmacenado) Then Return False

        If EsHashSeguro(valorAlmacenado) Then
            Dim partes() As String = valorAlmacenado.Split("$"c)
            If partes.Length <> 3 Then Return False
            Dim saltHex As String = partes(1)
            Dim hashEsperado As String = partes(2)
            Dim hashActual As String = CalcularSha256Hex(saltHex & ":" & If(textoIngresado, String.Empty))
            Return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(hashActual),
                Encoding.UTF8.GetBytes(hashEsperado)
            )
        End If

        ' Compatibilidad con datos de prueba heredados en texto plano: se verifica y se marca para migración gradual.
        If String.Equals(valorAlmacenado, textoIngresado, StringComparison.Ordinal) Then
            requiereMigracion = True
            Return True
        End If

        Return False
    End Function

    Private Shared Function CalcularSha256Hex(entrada As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(entrada)
            Dim digest As Byte() = sha.ComputeHash(bytes)
            Return Convert.ToHexString(digest)
        End Using
    End Function

End Class
