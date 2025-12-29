Module Module1
    Public Sub Main()

        If My.Forms.FormLogin.ShowDialog = DialogResult.OK Then
            Application.DoEvents()
            Application.Run(New RibbonFormPrincipal)
        End If
    End Sub

    Public Structure Usuario
        Public IdUsuario As Integer
        Public Nombre As String
        Public Apellido As String
        Public Usuario As String
        Public EsAdmin As Boolean
    End Structure

    Public UsuarioActivo As Usuario

    Public Function SHA1(ByVal strToHash As String) As String
        Using sha1Obj As New Security.Cryptography.SHA1CryptoServiceProvider()
            Dim bytesToHash() As Byte = System.Text.Encoding.ASCII.GetBytes(strToHash)
            bytesToHash = sha1Obj.ComputeHash(bytesToHash)
            Dim strResult As String = ""
            For Each b As Byte In bytesToHash
                strResult += b.ToString("x2")
            Next
            Return strResult
        End Using
    End Function
End Module
