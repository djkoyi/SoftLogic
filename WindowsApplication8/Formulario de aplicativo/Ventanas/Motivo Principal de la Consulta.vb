Imports DevExpress.XtraEditors
Imports DevExpress.XtraSpellChecker
Public Class Motivo_Principal_de_la_Consulta
    Public Property IDCLIENTE As String
    Public Property cedula As String
    Public Property apellido As String
    Public Property nombre As String
    Dim ObjConsulta As New claseNegocio() ' Hacemos referencia al proyecto Business 
    Dim Tbl As DataTable
    'Public Property fechaRegistro As Integer
    Private Sub Seguimiento_Citas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        idClient.Text = IDCLIENTE
        TxbCedula.Text = cedula
        tbxNombre.Text = nombre
        TxbApellido.Text = apellido
        MOSTRAR_Datagrip()
        Conteo_Registros()
        DateRegistro_ValueChanged()
        'DateRegistro.Text = IDCLIENTE
    End Sub
    Private Sub MOSTRAR_Datagrip()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_consulta_datos_Consulta_Medica", IDCLIENTE).Tables(0)
            'DataGridView1.DataSource = Tbl
            dataGridViewX1.DataSource = Tbl
            'dataGridViewX1.Columns(0).Visible = False
            dataGridViewX1.Columns(1).Visible = False
            dataGridViewX1.Columns(2).HeaderText = "Fecha de Diagnostico"
            dataGridViewX1.Columns(3).HeaderText = "Fecha de Registro"

            dataGridViewX1.Columns(0).FillWeight = 15
            dataGridViewX1.Columns(2).FillWeight = 121
            dataGridViewX1.Columns(3).FillWeight = 40
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Conteo_Registros()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_consulta_datos_repetidos_Consulta_Medica", IDCLIENTE).Tables(0)
            Pagos.Text = Tbl.Rows(0).Item("registros").ToString

        Catch ex As Exception

        End Try
    End Sub
    Private Sub Generador()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_autoGenera_Consulta_Medica").Tables(0)
            Pagos.Text = Tbl.Rows(0).Item("Conteo").ToString

        Catch ex As Exception

        End Try
    End Sub
    Private Sub BunifuFlatButton1_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        ObjConsulta.AgregarDatos("SP_GUARDAR_ConsultaMedica", Me.Pagos.Text, idClient.Text _
         , TxbObserv.Text, DateRegistro.Value)
        XtraMessageBox.Show("Se ha  Guardado Correctamente!", "Satisfactoriamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
        btnGuardar.Enabled = False
        TxbObserv.Enabled = False
        TxbObserv.Text = String.Empty
        MOSTRAR_Datagrip()
        dataGridViewX1.Refresh()
    End Sub

    Private Sub BunifuFlatButton2_Click(sender As Object, e As EventArgs) Handles BunifuFlatButton2.Click
        Generador()
        btnGuardar.Enabled = True
        TxbObserv.Enabled = True
    End Sub

    Private Sub DateRegistro_ValueChanged()
        'DateRegistro.Format = DateTimePickerFormat.Custom
        'DateRegistro.CustomFormat = "dd/MM/yyyy hh:MM:ss tt"
        'DateRegistro.MinDate = New DateTime(1 / 1 / 1753)
        DateRegistro.MaxDate = DateAndTime.Now


    End Sub

    Private Sub SimpleButton1_Click(sender As System.Object, e As System.EventArgs) Handles SimpleButton1.Click
        Me.Close()
    End Sub

End Class