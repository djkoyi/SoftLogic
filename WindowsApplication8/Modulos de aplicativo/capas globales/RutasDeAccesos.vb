Module RutasDeAccesos
    Public destinoPER As String
    Public destinoCOPIAS As String
    Dim IP_SERVER = "SQL5041.site4now.net"
    ' VARIABLES DE ASIGANCION GENERAL
    Dim SQL_SERVIDOR = IP_SERVER + ",1433"
    Dim SQL_LOCAL = ".\SQLEXPRESS"
    Dim BaseDeDatos = "DB_A4BF88_SOFTLOGIC"
    Public UserID = "DB_A4BF88_SOFTLOGIC_admin"
    Public Password = "Djkoyi05"
    Dim serverAlmacen = "\\" & IP_SERVER & "\Storage\PERFILES\"
    Public LocalAlmacen = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\SoftLogic\Storage\PERFILES\"
    Public LocalAlmacenCopias = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\SoftLogic\Storage\PERFILES\"
    'CONEXIONES DE TODO EL SOFTWARE
    Public destino = LocalAlmacen + Environment.UserName + "\"
    Public Sub rutacargaPersonalizada()
        destinoPER = LocalAlmacen + destinoPersonalizadoRuta + "\"
        destinoCOPIAS = LocalAlmacenCopias + destinoPersonalizadoRuta + "\"
    End Sub
    Public ServerNombre = SQL_SERVIDOR
    Public Catalogo = BaseDeDatos
    'PRUEBA DE CONEXION
    Public PruebaConexionGlobal As String
    Dim css = "http://10.9.7.176"
    Dim local = "http://www.google.com"
    Dim casa = "http://192.168.1.1"
    Public Sub rutacargaPrueba()
        PruebaConexionGlobal = local
    End Sub
End Module
