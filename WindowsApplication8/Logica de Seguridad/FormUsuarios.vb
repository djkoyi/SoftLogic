Public Class FormUsuarios

    Private Sub FormUsuarios_Activated(sender As Object, e As System.EventArgs) Handles Me.Activated
        cargarGrid()
    End Sub

    Private Sub FormUsuarios_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        cargarGrid()
    End Sub

    Sub cargarGrid()
        UsuariosTableAdapter.Fill(DataSetSeguridad.Usuarios)
    End Sub

    Private Function dameID() As Integer
        Try
            Return GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "IdUsuario")
        Catch ex As Exception
            Return 0
        End Try
    End Function


    Private Sub ButtonAgregarUsuario_Click(sender As System.Object, e As System.EventArgs) Handles ButtonAgregarUsuario.Click
        With FormGestionarUsuario
            .EsNuevo1 = True
            .ShowDialog()
        End With
    End Sub

    Private Sub EditarUsuarioToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EditarUsuarioToolStripMenuItem.Click
        Dim IdUsuario As Integer = dameID()
        With FormGestionarUsuario
            .EsNuevo1 = False
            .IdUsuario1 = IdUsuario
            .ShowDialog()
        End With
    End Sub

    Private Sub EliminarUsuarioToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EliminarUsuarioToolStripMenuItem.Click
        If MsgBox("Confirme eliminacion", MsgBoxStyle.Question + vbYesNo, "Confirme") = vbYes Then
            Dim ID As Integer = dameID()
            UsuariosTableAdapter.DeleteUsuario(ID)
            cargarGrid()
        End If
    End Sub

    Private Sub EditarPermisosToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EditarPermisosToolStripMenuItem.Click
        Dim ID As Integer = dameID()
        With FormGestionarPermisos
            .IdUsuario1 = ID
            .ShowDialog()
        End With
    End Sub
End Class