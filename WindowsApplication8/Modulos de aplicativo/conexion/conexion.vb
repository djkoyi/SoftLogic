Imports System.Data.SqlClient
'|DataDirectory|\Base de datos\CARNET.mdb
Imports System.Configuration
'Server=.\SQLEXPRESS;Initial Catalog=softLogic;Integrated Security=True
'Server=.\SQLEXPRESS;Initial Catalog=softLogic;Integrated Security=True
Module conexion
    'Public cn As New SqlConnection("Server=.\SQLEXPRESS;Initial Catalog=softLogic;Integrated Security=True")
    'Public nett = "Server=sql5046.site4now.net,1433;Initial Catalog=DB_A4C743_SOFTLOGIC;Persist Security Info=True;User ID=DB_A4C743_SOFTLOGIC_admin;Password=Djkoyi05;Encrypt=False"
    ' Public Cn As New SqlConnection("Server=sql5046.site4now.net,1433;Initial Catalog=DB_A4C743_SOFTLOGIC;Persist Security Info=True;User ID=DB_A4C743_SOFTLOGIC_admin;Password=Djkoyi05;Encrypt=False")
    Public Cn As New SqlConnection(strConn)
    Public nett = strConn
    'Public conexion As New SqlConnection
    ' Public comandos As New SqlCommand
    ' Public adaptador As SqlDataAdapter
End Module