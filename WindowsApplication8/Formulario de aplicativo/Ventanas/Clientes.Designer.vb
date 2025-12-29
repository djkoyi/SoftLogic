<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Clientes
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Clientes))
        Me.TextCodigoCliente = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnGuadar = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.GroupBox9 = New System.Windows.Forms.GroupBox()
        Me.F_REG = New System.Windows.Forms.DateTimePicker()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.BntBUSCAR = New DevExpress.XtraEditors.SimpleButton()
        Me.TXBBUSCAR = New DevExpress.XtraEditors.TextEdit()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TextFechNac2 = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TextDomicilioTel = New System.Windows.Forms.TextBox()
        Me.TextTrabajo = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TextDomicilio = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TextTrabajoTel = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TextApellido = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextEdad = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TextCedula = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextNombre = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnSalir = New DevExpress.XtraEditors.SimpleButton()
        Me.btnactualizar = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.IDCLIENTEN = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox9.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        CType(Me.TXBBUSCAR.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'TextCodigoCliente
        '
        Me.TextCodigoCliente.BackColor = System.Drawing.SystemColors.ControlLight
        Me.TextCodigoCliente.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextCodigoCliente.Location = New System.Drawing.Point(953, 609)
        Me.TextCodigoCliente.Multiline = True
        Me.TextCodigoCliente.Name = "TextCodigoCliente"
        Me.TextCodigoCliente.Size = New System.Drawing.Size(53, 20)
        Me.TextCodigoCliente.TabIndex = 46
        Me.TextCodigoCliente.Visible = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnGuadar)
        Me.Panel1.Controls.Add(Me.GroupBox5)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.GroupBox9)
        Me.Panel1.Controls.Add(Me.GroupBox6)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.btnSalir)
        Me.Panel1.Controls.Add(Me.btnactualizar)
        Me.Panel1.Controls.Add(Me.GroupBox4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(817, 379)
        Me.Panel1.TabIndex = 0
        '
        'btnGuadar
        '
        Me.btnGuadar.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnGuadar.ImageOptions.Image = CType(resources.GetObject("btnGuadar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnGuadar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.btnGuadar.Location = New System.Drawing.Point(403, 253)
        Me.btnGuadar.Name = "btnGuadar"
        Me.btnGuadar.Size = New System.Drawing.Size(113, 65)
        Me.btnGuadar.TabIndex = 1
        Me.btnGuadar.Text = "Guardar Diagnostico"
        '
        'GroupBox5
        '
        Me.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox5.Controls.Add(Me.Label22)
        Me.GroupBox5.Controls.Add(Me.Label23)
        Me.GroupBox5.Location = New System.Drawing.Point(327, 97)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(180, 43)
        Me.GroupBox5.TabIndex = 62
        Me.GroupBox5.TabStop = False
        '
        'Label22
        '
        Me.Label22.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(6, 15)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(133, 20)
        Me.Label22.TabIndex = 41
        Me.Label22.Text = "Proximo Registro:"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(153, 15)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(21, 20)
        Me.Label23.TabIndex = 42
        Me.Label23.Text = "..."
        Me.Label23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Location = New System.Drawing.Point(58, 97)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(263, 43)
        Me.GroupBox2.TabIndex = 61
        Me.GroupBox2.TabStop = False
        '
        'Label10
        '
        Me.Label10.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(8, 15)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(226, 20)
        Me.Label10.TabIndex = 41
        Me.Label10.Text = "Total de pacientes registrados:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(239, 15)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(21, 20)
        Me.Label11.TabIndex = 42
        Me.Label11.Text = "..."
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GroupBox9
        '
        Me.GroupBox9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox9.Controls.Add(Me.F_REG)
        Me.GroupBox9.Controls.Add(Me.Label26)
        Me.GroupBox9.Enabled = False
        Me.GroupBox9.Location = New System.Drawing.Point(58, 271)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Size = New System.Drawing.Size(339, 47)
        Me.GroupBox9.TabIndex = 60
        Me.GroupBox9.TabStop = False
        '
        'F_REG
        '
        Me.F_REG.CustomFormat = "dd/MM/yyyy hh:mm:ss tt"
        Me.F_REG.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.F_REG.Location = New System.Drawing.Point(156, 16)
        Me.F_REG.Name = "F_REG"
        Me.F_REG.Size = New System.Drawing.Size(177, 20)
        Me.F_REG.TabIndex = 139
        '
        'Label26
        '
        Me.Label26.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(6, 16)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(144, 20)
        Me.Label26.TabIndex = 41
        Me.Label26.Text = "Fecha de Registro:"
        '
        'GroupBox6
        '
        Me.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox6.Controls.Add(Me.BntBUSCAR)
        Me.GroupBox6.Controls.Add(Me.TXBBUSCAR)
        Me.GroupBox6.Location = New System.Drawing.Point(58, 43)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(289, 54)
        Me.GroupBox6.TabIndex = 4
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Buscador"
        '
        'BntBUSCAR
        '
        Me.BntBUSCAR.ImageOptions.Image = CType(resources.GetObject("BntBUSCAR.ImageOptions.Image"), System.Drawing.Image)
        Me.BntBUSCAR.Location = New System.Drawing.Point(190, 10)
        Me.BntBUSCAR.Name = "BntBUSCAR"
        Me.BntBUSCAR.Size = New System.Drawing.Size(93, 38)
        Me.BntBUSCAR.TabIndex = 1
        Me.BntBUSCAR.Text = "Buscar"
        '
        'TXBBUSCAR
        '
        Me.TXBBUSCAR.EditValue = "9-741-968"
        Me.TXBBUSCAR.Location = New System.Drawing.Point(9, 16)
        Me.TXBBUSCAR.Name = "TXBBUSCAR"
        Me.TXBBUSCAR.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TXBBUSCAR.Properties.Appearance.Options.UseFont = True
        Me.TXBBUSCAR.Size = New System.Drawing.Size(152, 26)
        Me.TXBBUSCAR.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupBox1.Controls.Add(Me.TextFechNac2)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.TextDomicilioTel)
        Me.GroupBox1.Controls.Add(Me.TextTrabajo)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.TextDomicilio)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.TextTrabajoTel)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.TextApellido)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.TextEdad)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.TextCedula)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.TextNombre)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(58, 146)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(696, 101)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos"
        '
        'TextFechNac2
        '
        Me.TextFechNac2.CustomFormat = "dd/MM/yyyy"
        Me.TextFechNac2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.TextFechNac2.Location = New System.Drawing.Point(120, 39)
        Me.TextFechNac2.Name = "TextFechNac2"
        Me.TextFechNac2.Size = New System.Drawing.Size(114, 20)
        Me.TextFechNac2.TabIndex = 3
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(240, 74)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(70, 13)
        Me.Label7.TabIndex = 28
        Me.Label7.Text = "Domicilio Tel."
        '
        'TextDomicilioTel
        '
        Me.TextDomicilioTel.Location = New System.Drawing.Point(320, 68)
        Me.TextDomicilioTel.Name = "TextDomicilioTel"
        Me.TextDomicilioTel.Size = New System.Drawing.Size(141, 20)
        Me.TextDomicilioTel.TabIndex = 7
        '
        'TextTrabajo
        '
        Me.TextTrabajo.Location = New System.Drawing.Point(536, 42)
        Me.TextTrabajo.Name = "TextTrabajo"
        Me.TextTrabajo.Size = New System.Drawing.Size(145, 20)
        Me.TextTrabajo.TabIndex = 5
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(467, 42)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(43, 13)
        Me.Label8.TabIndex = 26
        Me.Label8.Text = "Trabajo"
        '
        'TextDomicilio
        '
        Me.TextDomicilio.Location = New System.Drawing.Point(320, 42)
        Me.TextDomicilio.Name = "TextDomicilio"
        Me.TextDomicilio.Size = New System.Drawing.Size(141, 20)
        Me.TextDomicilio.TabIndex = 4
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(240, 48)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(49, 13)
        Me.Label9.TabIndex = 24
        Me.Label9.Text = "Domicilio"
        '
        'TextTrabajoTel
        '
        Me.TextTrabajoTel.Location = New System.Drawing.Point(536, 68)
        Me.TextTrabajoTel.Name = "TextTrabajoTel"
        Me.TextTrabajoTel.Size = New System.Drawing.Size(145, 20)
        Me.TextTrabajoTel.TabIndex = 8
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(467, 72)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(64, 13)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "Trabajo Tel."
        '
        'TextApellido
        '
        Me.TextApellido.Location = New System.Drawing.Point(318, 11)
        Me.TextApellido.Name = "TextApellido"
        Me.TextApellido.Size = New System.Drawing.Size(143, 20)
        Me.TextApellido.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(240, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 13)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Apellido"
        '
        'TextEdad
        '
        Me.TextEdad.Location = New System.Drawing.Point(54, 69)
        Me.TextEdad.Name = "TextEdad"
        Me.TextEdad.Size = New System.Drawing.Size(180, 20)
        Me.TextEdad.TabIndex = 6
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(16, 76)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(32, 13)
        Me.Label5.TabIndex = 20
        Me.Label5.Text = "Edad"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 42)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(108, 13)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "Fecha de Nacimiento"
        '
        'TextCedula
        '
        Me.TextCedula.Location = New System.Drawing.Point(536, 16)
        Me.TextCedula.Name = "TextCedula"
        Me.TextCedula.Size = New System.Drawing.Size(145, 20)
        Me.TextCedula.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(467, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 13)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Cédula"
        '
        'TextNombre
        '
        Me.TextNombre.Location = New System.Drawing.Point(54, 11)
        Me.TextNombre.Name = "TextNombre"
        Me.TextNombre.Size = New System.Drawing.Size(180, 20)
        Me.TextNombre.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 18)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(41, 13)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Nombe"
        '
        'btnSalir
        '
        Me.btnSalir.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnSalir.ImageOptions.Image = CType(resources.GetObject("btnSalir.ImageOptions.Image"), System.Drawing.Image)
        Me.btnSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.btnSalir.Location = New System.Drawing.Point(641, 253)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(113, 65)
        Me.btnSalir.TabIndex = 3
        Me.btnSalir.Text = "Salir"
        '
        'btnactualizar
        '
        Me.btnactualizar.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnactualizar.ImageOptions.Image = CType(resources.GetObject("btnactualizar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnactualizar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.btnactualizar.Location = New System.Drawing.Point(522, 253)
        Me.btnactualizar.Name = "btnactualizar"
        Me.btnactualizar.Size = New System.Drawing.Size(113, 65)
        Me.btnactualizar.TabIndex = 2
        Me.btnactualizar.Text = "Actualizar Diagnostico"
        '
        'GroupBox4
        '
        Me.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox4.Controls.Add(Me.Label21)
        Me.GroupBox4.Controls.Add(Me.IDCLIENTEN)
        Me.GroupBox4.Location = New System.Drawing.Point(513, 97)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(241, 43)
        Me.GroupBox4.TabIndex = 57
        Me.GroupBox4.TabStop = False
        '
        'Label21
        '
        Me.Label21.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.Location = New System.Drawing.Point(6, 15)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(198, 20)
        Me.Label21.TabIndex = 41
        Me.Label21.Text = "Identificación del Paciente:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'IDCLIENTEN
        '
        Me.IDCLIENTEN.AutoSize = True
        Me.IDCLIENTEN.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.IDCLIENTEN.Location = New System.Drawing.Point(214, 15)
        Me.IDCLIENTEN.Name = "IDCLIENTEN"
        Me.IDCLIENTEN.Size = New System.Drawing.Size(21, 20)
        Me.IDCLIENTEN.TabIndex = 42
        Me.IDCLIENTEN.Text = "..."
        Me.IDCLIENTEN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Clientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(817, 379)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.TextCodigoCliente)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Clientes"
        Me.Text = "Clientes"
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox9.ResumeLayout(False)
        Me.GroupBox9.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        CType(Me.TXBBUSCAR.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TextCodigoCliente As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnGuadar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents F_REG As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents BntBUSCAR As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TXBBUSCAR As DevExpress.XtraEditors.TextEdit
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TextFechNac2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TextDomicilioTel As System.Windows.Forms.TextBox
    Friend WithEvents TextTrabajo As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents TextDomicilio As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents TextTrabajoTel As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TextApellido As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TextEdad As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents TextCedula As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TextNombre As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnactualizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents IDCLIENTEN As System.Windows.Forms.Label
End Class
