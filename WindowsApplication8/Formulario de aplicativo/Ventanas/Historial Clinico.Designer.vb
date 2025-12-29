<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Historial_Clinico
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Historial_Clinico))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.IDCLIENTEN = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.imagens = New System.Windows.Forms.PictureBox()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.dataGridViewX1 = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.idClient = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Pagos = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.conteo = New System.Windows.Forms.Label()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.CargarDoc = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.F_REG = New System.Windows.Forms.DateTimePicker()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.NombreDocumento = New System.Windows.Forms.TextBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.TextCodigoCliente = New System.Windows.Forms.TextBox()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.GroupBox6.SuspendLayout()
        CType(Me.TXBBUSCAR.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.imagens, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dataGridViewX1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox6
        '
        Me.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox6.Controls.Add(Me.BntBUSCAR)
        Me.GroupBox6.Controls.Add(Me.TXBBUSCAR)
        Me.GroupBox6.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(289, 54)
        Me.GroupBox6.TabIndex = 62
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Buscador"
        '
        'BntBUSCAR
        '
        Me.BntBUSCAR.ImageOptions.Image = CType(resources.GetObject("BntBUSCAR.ImageOptions.Image"), System.Drawing.Image)
        Me.BntBUSCAR.Location = New System.Drawing.Point(190, 10)
        Me.BntBUSCAR.Name = "BntBUSCAR"
        Me.BntBUSCAR.Size = New System.Drawing.Size(93, 38)
        Me.BntBUSCAR.TabIndex = 37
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
        Me.TXBBUSCAR.TabIndex = 38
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
        Me.GroupBox1.Location = New System.Drawing.Point(12, 72)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(696, 95)
        Me.GroupBox1.TabIndex = 60
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos"
        '
        'TextFechNac2
        '
        Me.TextFechNac2.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.TextFechNac2.Location = New System.Drawing.Point(120, 37)
        Me.TextFechNac2.Name = "TextFechNac2"
        Me.TextFechNac2.Size = New System.Drawing.Size(96, 20)
        Me.TextFechNac2.TabIndex = 52
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(222, 66)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(70, 13)
        Me.Label7.TabIndex = 28
        Me.Label7.Text = "Domicilio Tel."
        '
        'TextDomicilioTel
        '
        Me.TextDomicilioTel.Location = New System.Drawing.Point(296, 63)
        Me.TextDomicilioTel.Name = "TextDomicilioTel"
        Me.TextDomicilioTel.Size = New System.Drawing.Size(117, 20)
        Me.TextDomicilioTel.TabIndex = 27
        '
        'TextTrabajo
        '
        Me.TextTrabajo.Location = New System.Drawing.Point(484, 37)
        Me.TextTrabajo.Name = "TextTrabajo"
        Me.TextTrabajo.Size = New System.Drawing.Size(145, 20)
        Me.TextTrabajo.TabIndex = 25
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(435, 40)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(43, 13)
        Me.Label8.TabIndex = 26
        Me.Label8.Text = "Trabajo"
        '
        'TextDomicilio
        '
        Me.TextDomicilio.Location = New System.Drawing.Point(272, 37)
        Me.TextDomicilio.Name = "TextDomicilio"
        Me.TextDomicilio.Size = New System.Drawing.Size(141, 20)
        Me.TextDomicilio.TabIndex = 23
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(217, 42)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(49, 13)
        Me.Label9.TabIndex = 24
        Me.Label9.Text = "Domicilio"
        '
        'TextTrabajoTel
        '
        Me.TextTrabajoTel.Location = New System.Drawing.Point(484, 63)
        Me.TextTrabajoTel.Name = "TextTrabajoTel"
        Me.TextTrabajoTel.Size = New System.Drawing.Size(145, 20)
        Me.TextTrabajoTel.TabIndex = 21
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(414, 66)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(64, 13)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "Trabajo Tel."
        '
        'TextApellido
        '
        Me.TextApellido.Location = New System.Drawing.Point(272, 11)
        Me.TextApellido.Name = "TextApellido"
        Me.TextApellido.Size = New System.Drawing.Size(141, 20)
        Me.TextApellido.TabIndex = 11
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(222, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 13)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Apellido"
        '
        'TextEdad
        '
        Me.TextEdad.Location = New System.Drawing.Point(54, 63)
        Me.TextEdad.Name = "TextEdad"
        Me.TextEdad.Size = New System.Drawing.Size(162, 20)
        Me.TextEdad.TabIndex = 19
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(16, 66)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(32, 13)
        Me.Label5.TabIndex = 20
        Me.Label5.Text = "Edad"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(7, 42)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(108, 13)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "Fecha de Nacimiento"
        '
        'TextCedula
        '
        Me.TextCedula.Location = New System.Drawing.Point(484, 11)
        Me.TextCedula.Name = "TextCedula"
        Me.TextCedula.Size = New System.Drawing.Size(145, 20)
        Me.TextCedula.TabIndex = 15
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(438, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 13)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Cédula"
        '
        'TextNombre
        '
        Me.TextNombre.Location = New System.Drawing.Point(54, 11)
        Me.TextNombre.Name = "TextNombre"
        Me.TextNombre.Size = New System.Drawing.Size(162, 20)
        Me.TextNombre.TabIndex = 13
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
        'GroupBox4
        '
        Me.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox4.Controls.Add(Me.Label21)
        Me.GroupBox4.Controls.Add(Me.IDCLIENTEN)
        Me.GroupBox4.Location = New System.Drawing.Point(466, 22)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(241, 43)
        Me.GroupBox4.TabIndex = 61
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
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Panel1.Controls.Add(Me.imagens)
        Me.Panel1.Location = New System.Drawing.Point(10, 18)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(422, 305)
        Me.Panel1.TabIndex = 136
        '
        'imagens
        '
        Me.imagens.BackColor = System.Drawing.Color.Black
        Me.imagens.Dock = System.Windows.Forms.DockStyle.Fill
        Me.imagens.Location = New System.Drawing.Point(0, 0)
        Me.imagens.Name = "imagens"
        Me.imagens.Size = New System.Drawing.Size(422, 305)
        Me.imagens.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.imagens.TabIndex = 0
        Me.imagens.TabStop = False
        '
        'ListView1
        '
        Me.ListView1.Activation = System.Windows.Forms.ItemActivation.OneClick
        Me.ListView1.Alignment = System.Windows.Forms.ListViewAlignment.Left
        Me.ListView1.BackColor = System.Drawing.Color.Black
        Me.ListView1.BackgroundImageTiled = True
        Me.ListView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.ListView1.ForeColor = System.Drawing.Color.White
        Me.ListView1.HoverSelection = True
        Me.ListView1.LargeImageList = Me.ImageList1
        Me.ListView1.Location = New System.Drawing.Point(6, 16)
        Me.ListView1.Margin = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(505, 116)
        Me.ListView1.TabIndex = 137
        Me.ListView1.TileSize = New System.Drawing.Size(238, 74)
        Me.ListView1.UseCompatibleStateImageBehavior = False
        '
        'ImageList1
        '
        Me.ImageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit
        Me.ImageList1.ImageSize = New System.Drawing.Size(96, 80)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox2.Controls.Add(Me.dataGridViewX1)
        Me.GroupBox2.Controls.Add(Me.idClient)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.Pagos)
        Me.GroupBox2.Controls.Add(Me.Label18)
        Me.GroupBox2.Location = New System.Drawing.Point(11, 174)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox2.Size = New System.Drawing.Size(696, 144)
        Me.GroupBox2.TabIndex = 139
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Seguimiento de Citas"
        '
        'dataGridViewX1
        '
        Me.dataGridViewX1.AllowUserToAddRows = False
        Me.dataGridViewX1.AllowUserToDeleteRows = False
        Me.dataGridViewX1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dataGridViewX1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dataGridViewX1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dataGridViewX1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dataGridViewX1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dataGridViewX1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(59, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(59, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dataGridViewX1.DefaultCellStyle = DataGridViewCellStyle2
        Me.dataGridViewX1.EnableHeadersVisualStyles = False
        Me.dataGridViewX1.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.dataGridViewX1.Location = New System.Drawing.Point(5, 18)
        Me.dataGridViewX1.Name = "dataGridViewX1"
        Me.dataGridViewX1.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        Me.dataGridViewX1.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dataGridViewX1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        Me.dataGridViewX1.RowTemplate.Height = 35
        Me.dataGridViewX1.Size = New System.Drawing.Size(627, 102)
        Me.dataGridViewX1.TabIndex = 132
        '
        'idClient
        '
        Me.idClient.AutoSize = True
        Me.idClient.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.idClient.Location = New System.Drawing.Point(668, 18)
        Me.idClient.Name = "idClient"
        Me.idClient.Size = New System.Drawing.Size(24, 20)
        Me.idClient.TabIndex = 135
        Me.idClient.Text = "..."
        Me.idClient.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(638, 18)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(33, 20)
        Me.Label10.TabIndex = 134
        Me.Label10.Text = "ID:"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Pagos
        '
        Me.Pagos.AutoSize = True
        Me.Pagos.Font = New System.Drawing.Font("Microsoft Sans Serif", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Pagos.Location = New System.Drawing.Point(644, 81)
        Me.Pagos.Name = "Pagos"
        Me.Pagos.Size = New System.Drawing.Size(37, 39)
        Me.Pagos.TabIndex = 124
        Me.Pagos.Text = "0"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(573, 123)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(118, 13)
        Me.Label18.TabIndex = 123
        Me.Label18.Text = "Total De Citas Asistidas"
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox3.Controls.Add(Me.ListView1)
        Me.GroupBox3.Location = New System.Drawing.Point(714, 12)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(526, 146)
        Me.GroupBox3.TabIndex = 140
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Control de Imagen"
        '
        'conteo
        '
        Me.conteo.AutoSize = True
        Me.conteo.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.conteo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.conteo.ForeColor = System.Drawing.Color.Black
        Me.conteo.Location = New System.Drawing.Point(11, 134)
        Me.conteo.Name = "conteo"
        Me.conteo.Size = New System.Drawing.Size(0, 13)
        Me.conteo.TabIndex = 147
        '
        'ProgressBar1
        '
        Me.ProgressBar1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ProgressBar1.ForeColor = System.Drawing.Color.Black
        Me.ProgressBar1.Location = New System.Drawing.Point(6, 156)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(195, 23)
        Me.ProgressBar1.TabIndex = 146
        '
        'CargarDoc
        '
        Me.CargarDoc.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.CargarDoc.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.CargarDoc.Enabled = False
        Me.CargarDoc.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.CargarDoc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.ForestGreen
        Me.CargarDoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CargarDoc.ForeColor = System.Drawing.Color.Black
        Me.CargarDoc.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CargarDoc.Location = New System.Drawing.Point(6, 93)
        Me.CargarDoc.Name = "CargarDoc"
        Me.CargarDoc.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.CargarDoc.Size = New System.Drawing.Size(195, 27)
        Me.CargarDoc.TabIndex = 141
        Me.CargarDoc.Text = "Cargar Documento"
        Me.CargarDoc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CargarDoc.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.PictureBox1.ForeColor = System.Drawing.Color.Black
        Me.PictureBox1.Location = New System.Drawing.Point(207, 19)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(167, 160)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 143
        Me.PictureBox1.TabStop = False
        '
        'GroupBox5
        '
        Me.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox5.Controls.Add(Me.F_REG)
        Me.GroupBox5.Controls.Add(Me.Label11)
        Me.GroupBox5.Controls.Add(Me.NombreDocumento)
        Me.GroupBox5.Controls.Add(Me.CargarDoc)
        Me.GroupBox5.Controls.Add(Me.conteo)
        Me.GroupBox5.Controls.Add(Me.PictureBox1)
        Me.GroupBox5.Controls.Add(Me.ProgressBar1)
        Me.GroupBox5.Location = New System.Drawing.Point(165, 323)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(380, 185)
        Me.GroupBox5.TabIndex = 148
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Alacenar Imagenes"
        '
        'F_REG
        '
        Me.F_REG.CustomFormat = "dd/MM/yyyy hh:mm:ss tt"
        Me.F_REG.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.F_REG.Location = New System.Drawing.Point(6, 65)
        Me.F_REG.Name = "F_REG"
        Me.F_REG.Size = New System.Drawing.Size(195, 20)
        Me.F_REG.TabIndex = 151
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(6, 20)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(117, 13)
        Me.Label11.TabIndex = 149
        Me.Label11.Text = "Nombre de Documento"
        '
        'NombreDocumento
        '
        Me.NombreDocumento.Location = New System.Drawing.Point(6, 39)
        Me.NombreDocumento.Name = "NombreDocumento"
        Me.NombreDocumento.Size = New System.Drawing.Size(195, 20)
        Me.NombreDocumento.TabIndex = 148
        '
        'TextCodigoCliente
        '
        Me.TextCodigoCliente.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.TextCodigoCliente.BackColor = System.Drawing.SystemColors.ControlLight
        Me.TextCodigoCliente.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextCodigoCliente.Location = New System.Drawing.Point(372, 31)
        Me.TextCodigoCliente.Multiline = True
        Me.TextCodigoCliente.Name = "TextCodigoCliente"
        Me.TextCodigoCliente.Size = New System.Drawing.Size(53, 20)
        Me.TextCodigoCliente.TabIndex = 149
        Me.TextCodigoCliente.Visible = False
        '
        'GroupBox7
        '
        Me.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox7.Controls.Add(Me.Panel1)
        Me.GroupBox7.Location = New System.Drawing.Point(764, 174)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(444, 343)
        Me.GroupBox7.TabIndex = 150
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Visor de Imagen"
        '
        'Historial_Clinico
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ClientSize = New System.Drawing.Size(1259, 544)
        Me.Controls.Add(Me.GroupBox7)
        Me.Controls.Add(Me.TextCodigoCliente)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox6)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox4)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Historial_Clinico"
        Me.Text = "Historial Clinico"
        Me.GroupBox6.ResumeLayout(False)
        CType(Me.TXBBUSCAR.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        CType(Me.imagens, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.dataGridViewX1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox7.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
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
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents IDCLIENTEN As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents imagens As System.Windows.Forms.PictureBox
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Private WithEvents dataGridViewX1 As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents idClient As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Pagos As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents conteo As System.Windows.Forms.Label
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Public WithEvents CargarDoc As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents TextCodigoCliente As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents NombreDocumento As System.Windows.Forms.TextBox
    Friend WithEvents F_REG As System.Windows.Forms.DateTimePicker
End Class
