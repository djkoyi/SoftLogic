Imports System.Data.SqlClient
Imports System.Xml
Imports System.Configuration
Imports System.Threading

Public Class FormLogin
    Dim cmmd As New SqlCommand
    Dim cnn As New SqlConnection(strConn)

    Private Sub BackstageViewClientControl1_Load(sender As Object, e As EventArgs)

    End Sub
    Private Sub ButtonOK_Click(sender As System.Object, e As System.EventArgs) Handles ButtonOK.Click, SimpleButton2.Click
        If Not ValidarFormulario() Then
            Exit Sub
        End If
        strConn = "Data Source=" & ServerNombre & "; Initial Catalog=" & Catalogo & ";user id=" & UserID & ";password=" & Password & ";Integrated Security=false"
        updateConfigFile(strConn)
        Dim Db As SqlConnection = New SqlConnection
        ConfigurationManager.RefreshSection("connectionStrings")

        Db.ConnectionString = ConfigurationManager.ConnectionStrings("Clinica.My.MySettings.NorthwindConnectionString").ToString
        cnn.ConnectionString = strConn



        Using TaUsuarios As New DataSetSeguridadTableAdapters.UsuariosTableAdapter
            Dim DtUsuarios As New DataSetSeguridad.UsuariosDataTable
            DtUsuarios = TaUsuarios.GetDataByLogin(TextEditUser.EditValue, SHA1(TextEditPass.EditValue))
            If DtUsuarios.Rows.Count = 1 Then
                With UsuarioActivo
                    .IdUsuario = DtUsuarios(0)(0)
                    .Nombre = DtUsuarios(0)(1)
                    .Apellido = DtUsuarios(0)(2)
                    .Usuario = DtUsuarios(0)(3)
                    .EsAdmin = DtUsuarios(0)(5)
                End With
                DialogResult = Windows.Forms.DialogResult.OK
            Else
                TextEditPass.BackColor = Color.Red
                TextEditUser.BackColor = Color.Red
                TextEditPass.ForeColor = Color.White
                TextEditUser.ForeColor = Color.White
                TextEditPass.Text = ""
                TextEditUser.Text = ""
                TextEditUser.Focus()
            End If
        End Using
    End Sub
    Private Sub Form1_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Thread.Sleep(2000)
        System.Windows.Forms.Application.EnableVisualStyles()
    End Sub

    Protected Sub ShowToolTipoBase(ByVal sender As Object, ByVal Mensaje As String, ByVal Titulo As String, ByVal lIcon As DevExpress.Utils.ToolTipIconType)
        Dim args As DevExpress.Utils.ToolTipControllerShowEventArgs = ToolTipController1.CreateShowArgs()
        With args
            .Title = Titulo
            .ToolTip = Mensaje
            .IconType = lIcon
            .ToolTipLocation = DevExpress.Utils.ToolTipLocation.LeftBottom
        End With
        With ToolTipController1
            .InitialDelay = 1
            .ToolTipLocation = DevExpress.Utils.ToolTipLocation.RightCenter
            .ShowHint(args, sender)
        End With
    End Sub
    Protected Function ValidarFormulario() As Boolean
        DxErrorProvider1.ClearErrors()
        If TextEditUser.Text.Trim = "" Then
            DxErrorProvider1.SetError(TextEditUser.EditValue, "Requerido")
            With ToolTipController1
                ShowToolTipoBase(TextEditUser, "El nombre de usuario es requerido", "Requerido", DevExpress.Utils.ToolTipIconType.Error)
                TextEditUser.Focus()
            End With
            Return False
        End If
        If TextEditPass.Text.Trim = "" Then
            DxErrorProvider1.SetError(TextEditPass.EditValue, "Requerido")
            With ToolTipController1
                ShowToolTipoBase(TextEditPass, "La contraseña es requerida", "Requerido", DevExpress.Utils.ToolTipIconType.Error)
                TextEditPass.Focus()
            End With
            Return False
        End If
        Return True
    End Function

    Public Sub updateConfigFile(ByVal con As String)
        Dim XmlDoc As XmlDocument = New XmlDocument
        XmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile)
        For Each xElement As XmlElement In XmlDoc.DocumentElement
            If (xElement.Name = "connectionStrings") Then
                xElement.FirstChild.Attributes(1).Value = con
            End If
        Next
        XmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile)
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        End
    End Sub
End Class
