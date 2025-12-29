Public Class FormPermisos

    Private Sub UsuariosBindingNavigatorSaveItem_Click(sender As System.Object, e As System.EventArgs)
        Me.Validate()
        Me.UsuariosBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.DataSetSeguridad)

    End Sub

    Private Sub FormPermisos_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        UsuariosTableAdapter.Fill(DataSetSeguridad.Usuarios)
    End Sub

    Private Function DameID() As Integer
        Try
            Return GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "IdUsuario")
        Catch ex As Exception
            Return 0
        End Try
    End Function


    Private Sub PermisosToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles PermisosToolStripMenuItem.Click
        Dim IdU As Integer = DameID()
        With FormGestionarPermisos
            .IdUsuario1 = IdU
            .ShowDialog()
        End With
    End Sub
End Class