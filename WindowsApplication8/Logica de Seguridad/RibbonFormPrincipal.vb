Imports DevExpress.XtraBars
Public Class RibbonFormPrincipal

    Private Sub RibbonForm1_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        DatosUsuario()
    End Sub

    Private Sub BarButtonItem17_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem17.ItemClick
        With FormPermisos
            .MdiParent = Me
            .Show()
            .Focus()
        End With
    End Sub

    Sub GestionarPanel()
        'If XtraTabbedMdiManager1.Pages.Count = 0 Then
        '    ClientPanel.Visible = True
        'Else
        '    ClientPanel.Visible = False
        'End If
    End Sub

    Private Sub XtraTabbedMdiManager1_PageAdded(sender As Object, e As DevExpress.XtraTabbedMdi.MdiTabPageEventArgs)
        'GestionarPanel()
    End Sub

    Private Sub XtraTabbedMdiManager1_PageRemoved(sender As Object, e As DevExpress.XtraTabbedMdi.MdiTabPageEventArgs)
        ' GestionarPanel()
    End Sub

    Private Sub BarButtonItem16_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem16.ItemClick
        With FormUsuarios
            .MdiParent = Me
            .Show()
            .Focus()
        End With
    End Sub

    Sub ValidarPermisosUsuario()
        Using TaPermisos As New DataSetSeguridadTableAdapters.UsuarioModulosTableAdapter
            Dim DtPermisos As New DataSetSeguridad.UsuarioModulosDataTable
            DtPermisos = TaPermisos.GetDataByIdUsuario(UsuarioActivo.IdUsuario)

            Try
                For Each Elemento As Object In RibbonControl.Items
                    Dim TipoElemento As Type = Elemento.GetType

                    If TipoElemento.FullName = "DevExpress.XtraBars.BarButtonItem" Then
                        Dim BarButton As BarButtonItem = DirectCast(Elemento, BarButtonItem)

                        For Each DRPermiso As DataSetSeguridad.UsuarioModulosRow In DtPermisos.Rows
                            If BarButton.Tag = DRPermiso.IdModulo Then
                                BarButton.Enabled = True
                                Exit For
                            End If
                        Next
                    End If
                Next
            Catch ex As Exception
            End Try
        End Using
    End Sub

    Private Sub HabilitarMenu(ByVal Habilitar As Boolean)
        For Each Elemento As Object In RibbonControl.Items
            Dim TipoElemento As Type = Elemento.GetType

            If TipoElemento.FullName = "DevExpress.XtraBars.BarButtonItem" Then
                Dim BarButton As BarButtonItem = DirectCast(Elemento, BarButtonItem)

                If Habilitar Then
                    BarButton.Enabled = True
                Else
                    BarButton.Enabled = False
                End If
            End If
        Next
    End Sub

    Private Sub DatosUsuario()
        Try
            If UsuarioActivo.EsAdmin Then
                HabilitarMenu(True)
            Else
                HabilitarMenu(False)
                ValidarPermisosUsuario()
            End If
            BarStaticItemUsuario.Caption = String.Format("{0} - {1} {2}", UsuarioActivo.Usuario, UsuarioActivo.Nombre, UsuarioActivo.Apellido)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BarButtonItem18_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem18.ItemClick
        If MsgBox("Esta seguro de cambiar de usuario?", MsgBoxStyle.Question + vbYesNo, "Confirme") = vbYes Then
            Try
                Dim Formularios() As Form
                Formularios = Me.MdiChildren

                For Each Formulario In Formularios
                    Formulario.Close()
                Next
            Catch ex As Exception
            End Try

            HabilitarMenu(False)
            BarButtonItem18.Enabled = True
            BarStaticItemUsuario.Caption = "no hay sesión activa"

            'Instanciar el formulario de inicio de sesion
            Using FormInicioSesion As New FormLogin
                FormInicioSesion.ShowDialog()
                If FormInicioSesion.DialogResult = Windows.Forms.DialogResult.OK Then
                    DatosUsuario()
                End If
            End Using
        End If
    End Sub

    Private Sub BarButtonItem8_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        'With FormListadoOrdenes
        '    .MdiParent = Me
        '    .Show()
        '    .Focus()
        'End With
    End Sub

    Private Sub Expedientemedico_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles Expedientemedico.ItemClick
        'Dim Resultado As DialogResult
        'Using loForm As New Formulario

        '    loForm.ShowDialog()
        '    ' loForm.Cliente =
        '    Resultado = loForm.DialogResult
        'End Using
        'If Resultado = Windows.Forms.DialogResult.OK Then
        '    Me.Close()
        'End If
        With Formulario
            .MdiParent = Me
            .Show()
            .Focus()
        End With
    End Sub

    Private Sub RegistarPaciente_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles RegistarPaciente.ItemClick
        Dim bloquearBusqueda As Integer
        Dim bloqueoActualizar As Integer
        Dim bloqueoGuardar As Integer
        bloquearBusqueda = 0
        bloqueoActualizar = 0
        bloqueoGuardar = 1
        With Clientes
            .BloqueoActualizar = bloqueoActualizar
            .BloqueoBusqueda = bloquearBusqueda
            .BloqueoGuardar = bloqueoGuardar
            .MdiParent = Me
            .Show()
            .Focus()
        End With
    End Sub

    Private Sub BuscarPaciente_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BuscarPaciente.ItemClick
        Dim bloquearBusqueda As Integer
        Dim bloqueoActualizar As Integer
        Dim bloqueoGuardar As Integer
        bloquearBusqueda = 1
        bloqueoActualizar = 1
        bloqueoGuardar = 0
        With Clientes
            .BloqueoActualizar = bloqueoActualizar
            .BloqueoBusqueda = bloquearBusqueda
            .BloqueoGuardar = bloqueoGuardar
            .MdiParent = Me
            .Show()
            .Focus()
        End With
    End Sub

    Private Sub HistorialClinico_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles HistorialClinico.ItemClick
        With Historial_Clinico
            .MdiParent = Me
            .Show()
            .Focus()
        End With
    End Sub

    Private Sub RibbonControl_Click(sender As System.Object, e As System.EventArgs) Handles RibbonControl.Click

    End Sub

    Private Sub BarButtonItem3_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem3.ItemClick
        With tratamientos
            .MdiParent = Me
            .Show()
            .Focus()
        End With
    End Sub

    Private Sub BarButtonItem4_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem4.ItemClick
        With Costo
            .MdiParent = Me
            .Show()
            .Focus()
        End With
    End Sub
End Class
