Imports DevExpress.XtraSpellChecker

Public Class Formulario
    Dim ObjConsulta As New claseNegocio() ' Hacemos referencia al proyecto Business 
    Dim Tbl As DataTable
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            Dim Resultado As DialogResult
            Using loForm As New FrmPlantilla
                loForm.cedula = TXBBUSCAR.Text
                loForm.ClienteDi = TextCodigoCliente.Text
                loForm.ShowDialog()
                Resultado = loForm.DialogResult
            End Using
            If Resultado = Windows.Forms.DialogResult.OK Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("No hay Datos en el sistema sobre el Paciente, Verificar!.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim Resultado As DialogResult
            Using loForm As New Costo
                loForm.IDCLIENTE = TextCodigoCliente.Text
                loForm.ShowDialog()
                Resultado = loForm.DialogResult
            End Using
            If Resultado = Windows.Forms.DialogResult.OK Then
                Me.Close()
            End If
        Catch ex As Exception
        MessageBox.Show("No hay Datos en el sistema sobre el Paciente, Verificar!.", "advertencia", MessageBoxButtons.OK)
        End Try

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
        Catch ex As Exception
            LimpiarDatos()
            MessageBox.Show("No hay Datos en el sistema.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub
    Private Sub MostrarObservacion()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_consulta_Observaciones", ClienteGLOBAL).Tables(0)
            TextBox1.Text = Convert.ToString(Tbl.Rows(0).Item("OBSERVACIONES").ToString())
        Catch ex As Exception
        End Try
    End Sub
    Private Sub ActualizarObervacion()
        Try
            ObjConsulta.AgregarDatos("SP_UPDATE_UsuarioObservaciones", ClienteGLOBAL, TextBox1.Text)

        Catch ex As Exception
        End Try
    End Sub
    Private Sub ActualizarMedicamento()
        Try
            'medicamento 1
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label13.Text, CardiopatíasCheckBoxSI.CheckState, CardiopatíasCheckBoxNO.CheckState, CardiopatíasCheckBoxNOSABE.CheckState)
            'medicamento 2
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label14.Text, FiebreReumaticaSI.Checked, FiebreReumaticaNO.Checked, FiebreReumaticaNOSABE.Checked)
            'medicamento 3
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label15.Text, AlergiasSI.Checked, AlergiasNO.Checked, AlergiasNOSABE.Checked)
            'medicamento 4
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label18.Text, GravidezSI.Checked, GravidezNO.Checked, GravidezNOSABE.Checked)
            'medicamento 5
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label17.Text, DiabetesSI.Checked, DiabetesNO.Checked, DiabetesNOSABE.Checked)
            'medicamento 6
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label16.Text, HepatitisSI.Checked, HepatitisNO.Checked, HepatitisNOSABE.Checked)
            'medicamento 7
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label24.Text, HemorragiasSI.Checked, HemorragiasNO.Checked, HemorragiasNOSABE.Checked)
            'medicamento 8
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label23.Text, EnfVenereasSI.Checked, EnfVenereasNO.Checked, EnfVenereasNOSABE.Checked)
            'medicamento 9
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label22.Text, AnemiasSI.Checked, AnemiasNO.Checked, AnemiasNOSABE.Checked)
            'medicamento 10
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label21.Text, EpilepsiaSI.Checked, EpilepsiaNO.Checked, EpilepsiaNOSABE.Checked)
            'medicamento 11
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label20.Text, TratPsiquiatricoSI.Checked, TratPsiquiatricoNO.Checked, TratPsiquiatricoNOSABE.Checked)
            'medicamento 12
            ObjConsulta.AgregarDatos("SP_UPDATE_Medicamentos", ClienteGLOBAL, Label19.Text, AnestesiaSI.Checked, AnestesiaNO.Checked, AnestesiaNOSABE.Checked)

        Catch ex As Exception
        End Try
    End Sub
    Private Sub MostrarDatosMedicamento()
        'Try
        Tbl = ObjConsulta.MostraDatos("sp_consulta_datos_Medicamento", ClienteGLOBAL).Tables(0)
        'si
        CardiopatíasCheckBoxSI.Checked = Convert.ToString(Tbl.Rows(0).Item("SI").ToString())
        FiebreReumaticaSI.Checked = Convert.ToString(Tbl.Rows(1).Item("SI").ToString())
        AlergiasSI.Checked = Convert.ToString(Tbl.Rows(2).Item("SI").ToString())
        GravidezSI.Checked = Convert.ToString(Tbl.Rows(3).Item("SI").ToString())
        DiabetesSI.Checked = Convert.ToString(Tbl.Rows(4).Item("SI").ToString())
        HepatitisSI.Checked = Convert.ToString(Tbl.Rows(5).Item("SI").ToString())
        HemorragiasSI.Checked = Convert.ToString(Tbl.Rows(6).Item("SI").ToString())
        EnfVenereasSI.Checked = Convert.ToString(Tbl.Rows(7).Item("SI").ToString())
        AnemiasSI.Checked = Convert.ToString(Tbl.Rows(8).Item("SI").ToString())
        EpilepsiaSI.Checked = Convert.ToString(Tbl.Rows(9).Item("SI").ToString())
        TratPsiquiatricoSI.Checked = Convert.ToString(Tbl.Rows(10).Item("SI").ToString())
        AnestesiaSI.Checked = Convert.ToString(Tbl.Rows(11).Item("SI").ToString())
        'no
        CardiopatíasCheckBoxNO.Checked = Convert.ToString(Tbl.Rows(0).Item("NO").ToString())
        FiebreReumaticaNO.Checked = Convert.ToString(Tbl.Rows(1).Item("NO").ToString())
        AlergiasNO.Checked = Convert.ToString(Tbl.Rows(2).Item("NO").ToString())
        GravidezNO.Checked = Convert.ToString(Tbl.Rows(3).Item("NO").ToString())
        DiabetesNO.Checked = Convert.ToString(Tbl.Rows(4).Item("NO").ToString())
        HepatitisNO.Checked = Convert.ToString(Tbl.Rows(5).Item("NO").ToString())
        HemorragiasNO.Checked = Convert.ToString(Tbl.Rows(6).Item("NO").ToString())
        EnfVenereasNO.Checked = Convert.ToString(Tbl.Rows(7).Item("NO").ToString())
        AnemiasNO.Checked = Convert.ToString(Tbl.Rows(8).Item("NO").ToString())
        EpilepsiaNO.Checked = Convert.ToString(Tbl.Rows(9).Item("NO").ToString())
        TratPsiquiatricoNO.Checked = Convert.ToString(Tbl.Rows(10).Item("NO").ToString())
        AnestesiaNO.Checked = Convert.ToString(Tbl.Rows(11).Item("NO").ToString())
        'no se
        CardiopatíasCheckBoxNOSABE.Checked = Convert.ToString(Tbl.Rows(0).Item("NOSABE").ToString())
        FiebreReumaticaNOSABE.Checked = Convert.ToString(Tbl.Rows(1).Item("NOSABE").ToString())
        AlergiasNOSABE.Checked = Convert.ToString(Tbl.Rows(2).Item("NOSABE").ToString())
        GravidezNOSABE.Checked = Convert.ToString(Tbl.Rows(3).Item("NOSABE").ToString())
        DiabetesNOSABE.Checked = Convert.ToString(Tbl.Rows(4).Item("NOSABE").ToString())
        HepatitisNOSABE.Checked = Convert.ToString(Tbl.Rows(5).Item("NOSABE").ToString())
        HemorragiasNOSABE.Checked = Convert.ToString(Tbl.Rows(6).Item("NOSABE").ToString())
        EnfVenereasNOSABE.Checked = Convert.ToString(Tbl.Rows(7).Item("NOSABE").ToString())
        AnemiasNOSABE.Checked = Convert.ToString(Tbl.Rows(8).Item("NOSABE").ToString())
        EpilepsiaNOSABE.Checked = Convert.ToString(Tbl.Rows(9).Item("NOSABE").ToString())
        TratPsiquiatricoNOSABE.Checked = Convert.ToString(Tbl.Rows(10).Item("NOSABE").ToString())
        AnestesiaNOSABE.Checked = Convert.ToString(Tbl.Rows(11).Item("NOSABE").ToString())
        ' Catch ex As Exception
        ' End Try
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
            ''''''''''''''''''''''''''''''''CONSUTLA DE MEDICAMENTOS EN SI'''''''''''''''''''''''''
            CardiopatíasCheckBoxSI.Checked = False
            FiebreReumaticaSI.Checked = False
            AlergiasSI.Checked = False
            GravidezSI.Checked = False
            DiabetesSI.Checked = False
            HepatitisSI.Checked = False
            HemorragiasSI.Checked = False
            EnfVenereasSI.Checked = False
            AnemiasSI.Checked = False
            EpilepsiaSI.Checked = False
            TratPsiquiatricoSI.Checked = False
            AnestesiaSI.Checked = False
            ''''''''''''''''''''''''''''''''CONSUTLA DE MEDICAMENTOS EN NO'''''''''''''''''''''''''
            CardiopatíasCheckBoxNO.Checked = False
            FiebreReumaticaNO.Checked = False
            AlergiasNO.Checked = False
            GravidezNO.Checked = False
            DiabetesNO.Checked = False
            HepatitisNO.Checked = False
            HemorragiasNO.Checked = False
            EnfVenereasNO.Checked = False
            AnemiasNO.Checked = False
            EpilepsiaNO.Checked = False
            TratPsiquiatricoNO.Checked = False
            AnestesiaNO.Checked = False
            ''''''''''''''''''''''''''''''''CONSUTLA DE MEDICAMENTOS EN NOSABE'''''''''''''''''''''''''
            CardiopatíasCheckBoxNOSABE.Checked = False
            FiebreReumaticaNOSABE.Checked = False
            AlergiasNOSABE.Checked = False
            GravidezNOSABE.Checked = False
            DiabetesNOSABE.Checked = False
            HepatitisNOSABE.Checked = False
            HemorragiasNOSABE.Checked = False
            EnfVenereasNOSABE.Checked = False
            AnemiasNOSABE.Checked = False
            EpilepsiaNOSABE.Checked = False
            TratPsiquiatricoNOSABE.Checked = False
            AnestesiaNOSABE.Checked = False
            TextBox1.Text = String.Empty
        Catch ex As Exception
            MessageBox.Show("No hay Datos en el sistema.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles BntBUSCAR.Click
        Try
            MostrarDatos()
            MostrarObservacion()
            MostrarDatosMedicamento()
            CONTROLBLOQUEO()
        Catch ex As Exception
            MessageBox.Show("No hay Datos en el sistema.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub
    Private Sub CONTROLBLOQUEO()
        If TextNombre.Text <> "" Then
            BTNHistorialClinico.Enabled = True
            BTNMotivoConsulta.Enabled = True
        Else
            BTNHistorialClinico.Enabled = False
            BTNMotivoConsulta.Enabled = False
        End If
    End Sub


    Private Sub Formulario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CONTROLBLOQUEO()
        SpellChecker1.SpellCheckMode = SpellCheckMode.AsYouType
        SpellChecker1.ParentContainer = Me
        SpellChecker1.CheckAsYouTypeOptions.CheckControlsInParentContainer = True

    End Sub

    Private Sub Button2_Click_2(sender As Object, e As EventArgs) Handles Button2.Click
        ActualizarMedicamento()
        ActualizarObervacion()
        Button1.Enabled = True
        MsgBox("Se ha Guardado Correctamente!")
    End Sub

    Private Sub BTNHistorialClinico_Click(sender As System.Object, e As System.EventArgs) Handles BTNMotivoConsulta.Click
        Try
            Dim Resultado As DialogResult
            Using loForm As New Motivo_Principal_de_la_Consulta
                loForm.IDCLIENTE = TextCodigoCliente.Text
                loForm.cedula = TextCedula.Text
                loForm.apellido = TextApellido.Text
                loForm.nombre = TextNombre.Text
                ' loForm.fechaRegistro = TextCodigoCliente.Text
                loForm.ShowDialog()
                Resultado = loForm.DialogResult
            End Using
            If Resultado = Windows.Forms.DialogResult.OK Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("No hay Datos en el sistema sobre el Paciente, Verificar!.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub

    Private Sub BTNMotivoConsulta_Click(sender As System.Object, e As System.EventArgs) Handles BTNHistorialClinico.Click
        Try
            Dim Resultado As DialogResult
            Using loForm As New Seguimiento_Citas
                loForm.IDCLIENTE = TextCodigoCliente.Text
                loForm.cedula = TextCedula.Text
                loForm.apellido = TextApellido.Text
                loForm.nombre = TextNombre.Text
                ' loForm.fechaRegistro = TextCodigoCliente.Text
                loForm.ShowDialog()
                Resultado = loForm.DialogResult
            End Using
            If Resultado = Windows.Forms.DialogResult.OK Then
                Me.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("No hay Datos en el sistema sobre el Paciente, Verificar!.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub
    Private Sub SimpleButton1_Click(sender As System.Object, e As System.EventArgs) Handles SimpleButton1.Click
        Me.Close()
    End Sub

End Class