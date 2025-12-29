Imports System.Globalization
Imports System.Threading
Module region
    Public Sub RegionEspañol()
        Thread.CurrentThread.CurrentCulture = New CultureInfo("es-ES")
    End Sub
End Module
