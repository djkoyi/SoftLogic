Imports Microsoft.Win32
Module NombreUserLoginWin
    Public usuarioWinLOGON As String

    Public Sub InicializacionLoginWin()
        Dim strComputer As String = Environment.MachineName

        Dim localKey = RegistryKey.OpenRemoteBaseKey(RegistryHive.LocalMachine, strComputer, RegistryView.Registry64)
        localKey = localKey.OpenSubKey("SOFTWARE\Microsoft\Windows\CurrentVersion\Authentication\LogonUI")
        Dim value64 = localKey.GetValue("LastLoggedOnDisplayName") 'LastLoggedOnUser


        Dim localKey32 = RegistryKey.OpenRemoteBaseKey(RegistryHive.LocalMachine, strComputer, RegistryView.Registry32)
        localKey32 = localKey32.OpenSubKey("SOFTWARE\Microsoft\Windows\CurrentVersion\Authentication\LogonUI")
        Dim value32 = localKey32.GetValue("LastLoggedOnDisplayName") 'LastLoggedOnUser

        If value64 = Nothing Then
            usuarioWinLOGON = value32
        Else
            usuarioWinLOGON = value64
        End If
    End Sub
End Module
