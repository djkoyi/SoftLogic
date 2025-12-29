Public Class FormGestionarUsuario
    Dim IdUsuario As Integer
    Dim EsNuevo As Boolean


    Private Sub FormGestionarUsuario_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        UsuariosBindingSource.CancelEdit()
    End Sub

    Private Sub FormGestionarUsuario_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        If EsNuevo Then
            ButtonOK.Text = "Agregar"
            UsuariosBindingSource.AddNew()
        Else
            ButtonOK.Text = "Actualizar"
            UsuariosTableAdapter.FillByIdUsuario(DataSetSeguridad.Usuarios, IdUsuario)

        End If

    End Sub
    Public Property EsNuevo1() As Boolean
        Get
            Return EsNuevo
        End Get
        Set(value As Boolean)
            EsNuevo = Value
        End Set
    End Property

    Public Property IdUsuario1() As Integer
        Get
            Return IdUsuario
        End Get
        Set(value As Integer)
            IdUsuario = Value
        End Set
    End Property

    Private Sub ButtonOK_Click(sender As System.Object, e As System.EventArgs) Handles ButtonOK.Click
        If Not ValidarFormulario() Then
            Exit Sub
        End If


        If EsNuevo Then
            UsuariosTableAdapter.Insert(NombreTextEdit.EditValue, ApellidoTextEdit.EditValue, UsuarioTextEdit.EditValue, SHA1(ContraseniaTextEdit.EditValue), CheckEditAdmin.EditValue)
            FormUsuarios.cargarGrid()
            MsgBox("Se agrego el nuevo Usuario")
        Else
            Me.Validate()
            Me.UsuariosBindingSource.EndEdit()
            Me.TableAdapterManager.UpdateAll(Me.DataSetSeguridad)
            MsgBox("Se actualizo el Usuario")
            FormUsuarios.cargarGrid()
        End If
    End Sub

    Protected Function ValidarFormulario() As Boolean
        DxErrorProvider1.ClearErrors()

        If NombreTextEdit.Text = "" Then
            DxErrorProvider1.SetError(NombreTextEdit, "Falta el nombre")
            With ToolTipController1
                ShowToolTipoBase(NombreTextEdit, "Debe introducir el nombre", "Datos insuficientes", DevExpress.Utils.ToolTipIconType.Error)
                NombreTextEdit.Focus()
            End With
            Return False
        End If

        If ApellidoTextEdit.Text = "" Then
            DxErrorProvider1.SetError(ApellidoTextEdit, "Falta el apellido")
            With ToolTipController1
                ShowToolTipoBase(ApellidoTextEdit, "Debe introducir el apellido", "Datos insuficientes", DevExpress.Utils.ToolTipIconType.Error)
                ApellidoTextEdit.Focus()
            End With
            Return False
        End If

        Return True
    End Function

    Protected Sub ShowToolTipoBase(ByVal sender As Object, ByVal Mensaje As String, _
    ByVal Titulo As String, ByVal lIcon As DevExpress.Utils.ToolTipIconType)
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


End Class