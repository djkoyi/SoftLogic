Public Class FormGestionarPermisos

    Dim IdUsuario As Integer

    Private Sub FormGestionarPermisos_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        ModulosTableAdapter.Fill(DataSetSeguridad.Modulos)
        CargarModulosAsigandosDisponibles()
    End Sub

    Public Property IdUsuario1() As Integer
        Get
            Return IdUsuario
        End Get
        Set(value As Integer)
            IdUsuario = value
        End Set
    End Property

    Sub CargarModulosAsigandosDisponibles()
        ModulosDisponiblesTableAdapter.Fill(DataSetSeguridad.ModulosDisponibles, IdUsuario)
        ModulosAsignadosTableAdapter.Fill(DataSetSeguridad.ModulosAsignados, IdUsuario)
    End Sub

    Private Sub ButtonAsignar_Click(sender As System.Object, e As System.EventArgs) Handles ButtonAsignar.Click
        Try


            Using TaUsuarioModulos As New DataSetSeguridadTableAdapters.UsuarioModulosTableAdapter
                TaUsuarioModulos.Insert(IdUsuario, DameIdModuloDisponible)
                CargarModulosAsigandosDisponibles()

                'GridView1.Focus()
                'GridView2.Focus()
            End Using
        Catch ex As Exception
            MessageBox.Show("Seleccione un modulo para asignar.", "advertencia", MessageBoxButtons.OK)

        End Try
    End Sub

    Private Function DameIdModuloDisponible() As Integer
        Try
            Return GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "IdModulo")
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Private Function DameIdModuloAsignado() As Integer
        Try
            Return GridView2.GetRowCellValue(GridView2.FocusedRowHandle, "IdModulo")
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Using TaUsuarioModulo As New DataSetSeguridadTableAdapters.UsuarioModulosTableAdapter
            TaUsuarioModulo.Delete(IdUsuario, DameIdModuloAsignado)
            CargarModulosAsigandosDisponibles()
        End Using
    End Sub
End Class