Public Class Costo
    Dim ObjConsulta As New claseNegocio() ' Hacemos referencia al proyecto Business 
    Dim Tbl As DataTable
    Public Property IDCLIENTE As String
    Private Sub Costo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        idClient.Text = IDCLIENTE
        Mostrarprocedimiento()
        MOSTRAR_Datagrip()
    End Sub
    Private Sub MOSTRAR_Datagrip()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_consulta_datos_cobros", IDCLIENTE).Tables(0)
            'DataGridView1.DataSource = Tbl
            dataGridViewX1.DataSource = Tbl
            'dataGridViewX1.Columns(0).Visible = False
            dataGridViewX1.Columns(1).Visible = False
            dataGridViewX1.Columns(2).HeaderText = "Fecha de Visita"
            dataGridViewX1.Columns(3).HeaderText = "Diagnostico"
            dataGridViewX1.Columns(4).HeaderText = "Costo"
            dataGridViewX1.Columns(5).HeaderText = "Abono"

            'dataGridViewX1.Columns(0).FillWeight = 15
            'dataGridViewX1.Columns(2).FillWeight = 121
            'dataGridViewX1.Columns(3).FillWeight = 40
        Catch ex As Exception

        End Try
    End Sub
    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs)
        Try
            imprimir_Informe.Show()
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("No hay Datos en el sistema sobre el Paciente, Verificar!.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub
    Public Sub Mostrarprocedimiento()
        Me.CBcategoria.Properties.DataSource = ObjConsulta.MostraDatos("sp_Consulta_tratamiento_procedimiento").Tables(0)
        Me.CBcategoria.Properties.DisplayMember = "categoria"
        Me.CBcategoria.Properties.ValueMember = "categoria"

    End Sub
    Public Sub MostrarCosto()
        Me.ComboDiagnostico.Properties.DataSource = ObjConsulta.MostraDatos("sp_Consulta_tratamiento_Descripcion", CBcategoria.Text).Tables(0)
        Me.ComboDiagnostico.Properties.DisplayMember = "descripcion"
        Me.ComboDiagnostico.Properties.ValueMember = "descripcion"

    End Sub
    Public Sub MostrarCosto_precio()
        Tbl = ObjConsulta.MostraDatos("sp_Consulta_tratamiento_Descripcion_precio", ComboDiagnostico.EditValue).Tables(0)
        txcosto.Text = Convert.ToString(Tbl.Rows(0).Item("precio").ToString())
    End Sub
    Private Sub CBcategoria_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBcategoria.EditValueChanged
        MostrarCosto()
    End Sub

    Private Sub ComboDiagnostico_EditValueChanged(sender As Object, e As EventArgs) Handles ComboDiagnostico.EditValueChanged
        MostrarCosto_precio()
    End Sub

    Private Sub SimpleButton1_Click_1(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Try
            imprimir_Informe.Show()
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("No hay Datos en el sistema sobre el Paciente, Verificar!.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub
    Private Sub dataGridViewX1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dataGridViewX1.CellClick
        'If dataGridViewX1.CurrentCell.ColumnIndex = 0 Then
        '    Dim XCodCli As String
        '    Dim TblC As DataTable



        '    XCodCli = dataGridViewX1.CurrentCell.Value 'corregido los datos de nuevo  del datagridview


        '    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        '    '''''''AKI BUSCA EL CLIENTE    Y A LA VES MUESTRA EN LA CAJA DE TEXTO  HACIENDO CLICK AL DATAGRIDVIEW

        '    '''''''cambiando  la posicion del  de columna para ke aparesca en la caja de texto

        '    TblC = ObjConsulta.MostraDatos("sp_consulta_datos_cobros", XCodCli).Tables(0)
        '    Me.CBcategoria.Text = TblC.Rows(0)(0)
        '    Me.ComboDiagnostico.Text = TblC.Rows(0)(1)
        '    Me.txcosto.Text = TblC.Rows(0)(2)
        '    Me.txabono.Text = TblC.Rows(0)(3)


        '    ''''''''''''AKI  BORRA LA CAJA DE TEXTO DE CANTIDAD


        '    TblC.Dispose()
        '    '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        'End If

    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        ObjConsulta.AgregarDatos("SP_GUARDAR_cobros", Me.idClient.Text, Me.F_REG.Value,
                           Me.ComboDiagnostico.Text, Me.txcosto.EditValue, Me.txabono.EditValue)
        MessageBox.Show("Correcto", "Satisfactoriamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
        MOSTRAR_Datagrip()
        dataGridViewX1.Refresh()
    End Sub
End Class