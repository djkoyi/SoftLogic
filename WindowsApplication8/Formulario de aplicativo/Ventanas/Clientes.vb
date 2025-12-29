Public Class Clientes
    Public Property BloqueoBusqueda As Integer
    Public Property BloqueoActualizar As Integer
    Public Property BloqueoGuardar As Integer
    Dim ObjConsulta As New claseNegocio() ' Hacemos referencia al proyecto Business 
    Dim Tbl As DataTable
    Dim VALORGENERICO As New TextBox
    'Dim pagos As Label
    Private Sub Clientes_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Generador_IDCliente()
        Generador()
        Generadors()
        GroupBox6.Enabled = BloqueoBusqueda
        btnGuadar.Enabled = BloqueoGuardar
        btnactualizar.Enabled = BloqueoActualizar
    End Sub
    Private Sub Generador()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_autoGenera_Consulta_Medica").Tables(0)
            Label11.Text = Tbl.Rows(0).Item("Conteo").ToString
        Catch ex As Exception
        End Try
    End Sub
    Private Sub Generador_IDCliente()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_autoGenera_ID_PACIENTE").Tables(0)
            IDCLIENTEN.Text = Tbl.Rows(0).Item("Conteo").ToString
        Catch ex As Exception
        End Try
    End Sub
    Private Sub Generador_IDCliente_Valores()
        'Try

        Tbl = ObjConsulta.MostraDatos("sp_autoGenera_ID_PACIENTE", Me.TextCedula.Text.Trim).Tables(0)
        VALORGENERICO.Text = Tbl.Rows(0).Item("ID").ToString
        ObjConsulta.AgregarDatos("Generador_Datos_Clientes", Me.VALORGENERICO.Text)
        'Catch ex As Exception
        'End Try
    End Sub
    Private Sub Generadors()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_autoGenera_cliente").Tables(0)
            Label23.Text = Tbl.Rows(0).Item("Conteo").ToString

        Catch ex As Exception

        End Try
    End Sub
    Private Sub SimpleButton3_Click(sender As System.Object, e As System.EventArgs) Handles btnSalir.Click
        Close()
    End Sub
    Private Sub MostrarDatos()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_Consulta_Clientes", Me.TXBBUSCAR.Text.Trim).Tables(0)
            TextCodigoCliente.Text = Convert.ToString(Tbl.Rows(0).Item("ID_CLIENTE").ToString())
            TextApellido.Text = Convert.ToString(Tbl.Rows(0).Item("APELLIDO").ToString())
            TextNombre.Text = Convert.ToString(Tbl.Rows(0).Item("NOMBRE").ToString())
            TextCedula.Text = Convert.ToString(Tbl.Rows(0).Item("CEDULA").ToString())
            TextFechNac2.Text = Convert.ToString(Tbl.Rows(0).Item("F_NACIMIENTO").ToString())
            TextEdad.Text = Convert.ToString(Tbl.Rows(0).Item("EDAD").ToString())
            TextDomicilio.Text = Convert.ToString(Tbl.Rows(0).Item("DOMICILIO").ToString())
            TextTrabajo.Text = Convert.ToString(Tbl.Rows(0).Item("TRABAJO").ToString())
            TextDomicilioTel.Text = Convert.ToString(Tbl.Rows(0).Item("TEL_DOMICILIO").ToString())
            TextTrabajoTel.Text = Convert.ToString(Tbl.Rows(0).Item("TEL_TRABAJO").ToString())
            ClienteGLOBAL = TextCodigoCliente.Text
            IDCLIENTEN.Text = TextCodigoCliente.Text
        Catch ex As Exception
            LimpiarDatos()
            MessageBox.Show("No hay Datos en el sistema.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub
    Private Sub LimpiarDatos()
        Try
            TextCodigoCliente.Text = String.Empty
            TextApellido.Text = String.Empty
            TextNombre.Text = String.Empty
            TextCedula.Text = String.Empty
            TextFechNac2.Text = String.Empty
            TextEdad.Text = String.Empty
            TextDomicilio.Text = String.Empty
            TextTrabajo.Text = String.Empty
            TextDomicilioTel.Text = String.Empty
            TextTrabajoTel.Text = String.Empty
            ClienteGLOBAL = TextCodigoCliente.Text

        Catch ex As Exception
            MessageBox.Show("No hay Datos en el sistema.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub
    Private Sub BntBUSCAR_Click(sender As System.Object, e As System.EventArgs) Handles BntBUSCAR.Click
        MostrarDatos()
    End Sub
    Private Sub SimpleButton4_Click(sender As System.Object, e As System.EventArgs) Handles btnactualizar.Click
        actualizar()
        LimpiarDatos()
        Generador()
        Generadors()
    End Sub
    Private Sub actualizar()
        ObjConsulta.AgregarDatos("SP_UPDATE_CLIENTE", Me.TextNombre.Text, Me.TextApellido.Text,
                                Me.TextCedula.Text, Me.F_REG.Value, Me.TextFechNac2.Value, Me.TextEdad.Text, Me.TextDomicilio.Text, Me.TextTrabajo.Text,
                                Me.TextDomicilioTel.Text, Me.TextTrabajoTel.Text)
        MessageBox.Show("Correcto", "Satisfactoriamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Private Sub btnGuadar_Click(sender As System.Object, e As System.EventArgs) Handles btnGuadar.Click
        ObjConsulta.AgregarDatos("SP_GUARDAR_Cliente", Me.TextNombre.Text, Me.TextApellido.Text,
                           Me.TextCedula.Text, Me.F_REG.Value, Me.TextFechNac2.Value, Me.TextEdad.Text, Me.TextDomicilio.Text, Me.TextTrabajo.Text,
                           Me.TextDomicilioTel.Text, Me.TextTrabajoTel.Text)
        MessageBox.Show("Correcto", "Satisfactoriamente", MessageBoxButtons.OK, MessageBoxIcon.Information)


        Generador_IDCliente_Valores()
        LimpiarDatos()
    End Sub

End Class