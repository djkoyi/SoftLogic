<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Costo
    Inherits DevExpress.XtraBars.Ribbon.RibbonForm

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Costo))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.F_REG = New System.Windows.Forms.DateTimePicker()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.dataGridViewX1 = New DevComponents.DotNetBar.Controls.DataGridViewX()
        Me.CBcategoria = New DevExpress.XtraEditors.LookUpEdit()
        Me.ComboDiagnostico = New DevExpress.XtraEditors.LookUpEdit()
        Me.btnGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.BunifuFlatButton2 = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.GroupControl5 = New DevExpress.XtraEditors.GroupControl()
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl()
        Me.txabono = New DevExpress.XtraEditors.TextEdit()
        Me.RibbonControl1 = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.RibbonStatusBar1 = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.txcosto = New DevExpress.XtraEditors.TextEdit()
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.idClient = New DevExpress.XtraEditors.LabelControl()
        Me.RibbonPage2 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        CType(Me.dataGridViewX1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CBcategoria.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ComboDiagnostico.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl5.SuspendLayout()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.txabono.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RibbonControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txcosto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(5, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 20)
        Me.Label1.TabIndex = 157
        Me.Label1.Text = "ID:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'F_REG
        '
        Me.F_REG.CustomFormat = "dd/MM/yyyy hh:mm:ss tt"
        Me.F_REG.Enabled = False
        Me.F_REG.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.F_REG.Location = New System.Drawing.Point(144, 23)
        Me.F_REG.Name = "F_REG"
        Me.F_REG.Size = New System.Drawing.Size(221, 21)
        Me.F_REG.TabIndex = 146
        '
        'SimpleButton1
        '
        Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton1.Location = New System.Drawing.Point(5, 107)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(183, 32)
        Me.SimpleButton1.TabIndex = 143
        Me.SimpleButton1.Text = "Imprimir"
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
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dataGridViewX1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dataGridViewX1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(59, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(59, Byte), Integer), CType(CType(59, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dataGridViewX1.DefaultCellStyle = DataGridViewCellStyle2
        Me.dataGridViewX1.EnableHeadersVisualStyles = False
        Me.dataGridViewX1.GridColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.dataGridViewX1.Location = New System.Drawing.Point(12, 23)
        Me.dataGridViewX1.Name = "dataGridViewX1"
        Me.dataGridViewX1.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Tahoma", 8.25!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        Me.dataGridViewX1.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dataGridViewX1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        Me.dataGridViewX1.RowTemplate.Height = 35
        Me.dataGridViewX1.Size = New System.Drawing.Size(919, 369)
        Me.dataGridViewX1.TabIndex = 132
        '
        'CBcategoria
        '
        Me.CBcategoria.Location = New System.Drawing.Point(144, 47)
        Me.CBcategoria.Name = "CBcategoria"
        Me.CBcategoria.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CBcategoria.Properties.NullText = ""
        Me.CBcategoria.Properties.PopupSizeable = False
        Me.CBcategoria.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.CBcategoria.Size = New System.Drawing.Size(221, 20)
        Me.CBcategoria.TabIndex = 156
        '
        'ComboDiagnostico
        '
        Me.ComboDiagnostico.Location = New System.Drawing.Point(144, 71)
        Me.ComboDiagnostico.Name = "ComboDiagnostico"
        Me.ComboDiagnostico.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.ComboDiagnostico.Properties.NullText = ""
        Me.ComboDiagnostico.Properties.PopupSizeable = False
        Me.ComboDiagnostico.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard
        Me.ComboDiagnostico.Size = New System.Drawing.Size(221, 20)
        Me.ComboDiagnostico.TabIndex = 160
        '
        'btnGuardar
        '
        Me.btnGuardar.ImageOptions.Image = CType(resources.GetObject("btnGuardar.ImageOptions.Image"), System.Drawing.Image)
        Me.btnGuardar.Location = New System.Drawing.Point(5, 23)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(183, 36)
        Me.btnGuardar.TabIndex = 142
        Me.btnGuardar.Text = "Añadir"
        '
        'BunifuFlatButton2
        '
        Me.BunifuFlatButton2.ImageOptions.Image = CType(resources.GetObject("BunifuFlatButton2.ImageOptions.Image"), System.Drawing.Image)
        Me.BunifuFlatButton2.Location = New System.Drawing.Point(5, 63)
        Me.BunifuFlatButton2.Name = "BunifuFlatButton2"
        Me.BunifuFlatButton2.Size = New System.Drawing.Size(183, 36)
        Me.BunifuFlatButton2.TabIndex = 141
        Me.BunifuFlatButton2.Text = "Corregir"
        '
        'GroupControl1
        '
        Me.GroupControl1.CaptionLocation = DevExpress.Utils.Locations.Top
        Me.GroupControl1.Controls.Add(Me.GroupControl2)
        Me.GroupControl1.Location = New System.Drawing.Point(12, 55)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.ShowCaption = False
        Me.GroupControl1.Size = New System.Drawing.Size(964, 585)
        Me.GroupControl1.TabIndex = 134
        Me.GroupControl1.Text = "LayoutControlGroup1"
        '
        'GroupControl2
        '
        Me.GroupControl2.CaptionLocation = DevExpress.Utils.Locations.Top
        Me.GroupControl2.Controls.Add(Me.GroupControl5)
        Me.GroupControl2.Controls.Add(Me.GroupControl4)
        Me.GroupControl2.Controls.Add(Me.GroupControl3)
        Me.GroupControl2.Controls.Add(Me.dataGridViewX1)
        Me.GroupControl2.Location = New System.Drawing.Point(5, 5)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(946, 563)
        Me.GroupControl2.TabIndex = 0
        Me.GroupControl2.Text = "Registro de Cobros"
        '
        'GroupControl5
        '
        Me.GroupControl5.Controls.Add(Me.BunifuFlatButton2)
        Me.GroupControl5.Controls.Add(Me.btnGuardar)
        Me.GroupControl5.Controls.Add(Me.SimpleButton1)
        Me.GroupControl5.Location = New System.Drawing.Point(556, 398)
        Me.GroupControl5.Name = "GroupControl5"
        Me.GroupControl5.Size = New System.Drawing.Size(203, 155)
        Me.GroupControl5.TabIndex = 164
        Me.GroupControl5.Text = "Controles"
        '
        'GroupControl4
        '
        Me.GroupControl4.Controls.Add(Me.txabono)
        Me.GroupControl4.Controls.Add(Me.txcosto)
        Me.GroupControl4.Controls.Add(Me.F_REG)
        Me.GroupControl4.Controls.Add(Me.LabelControl6)
        Me.GroupControl4.Controls.Add(Me.ComboDiagnostico)
        Me.GroupControl4.Controls.Add(Me.LabelControl5)
        Me.GroupControl4.Controls.Add(Me.LabelControl2)
        Me.GroupControl4.Controls.Add(Me.CBcategoria)
        Me.GroupControl4.Controls.Add(Me.LabelControl4)
        Me.GroupControl4.Controls.Add(Me.LabelControl3)
        Me.GroupControl4.Location = New System.Drawing.Point(180, 398)
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(370, 155)
        Me.GroupControl4.TabIndex = 163
        Me.GroupControl4.Text = "Formulario"
        '
        'txabono
        '
        Me.txabono.Location = New System.Drawing.Point(144, 120)
        Me.txabono.MenuManager = Me.RibbonControl1
        Me.txabono.Name = "txabono"
        Me.txabono.Properties.Mask.EditMask = "c"
        Me.txabono.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txabono.Size = New System.Drawing.Size(221, 20)
        Me.txabono.TabIndex = 166
        '
        'RibbonControl1
        '
        Me.RibbonControl1.ExpandCollapseItem.Id = 0
        Me.RibbonControl1.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl1.MaxItemId = 1
        Me.RibbonControl1.Name = "RibbonControl1"
        Me.RibbonControl1.Size = New System.Drawing.Size(987, 54)
        Me.RibbonControl1.StatusBar = Me.RibbonStatusBar1
        '
        'RibbonStatusBar1
        '
        Me.RibbonStatusBar1.Location = New System.Drawing.Point(0, 656)
        Me.RibbonStatusBar1.Name = "RibbonStatusBar1"
        Me.RibbonStatusBar1.Ribbon = Me.RibbonControl1
        Me.RibbonStatusBar1.Size = New System.Drawing.Size(987, 23)
        '
        'txcosto
        '
        Me.txcosto.Location = New System.Drawing.Point(144, 94)
        Me.txcosto.MenuManager = Me.RibbonControl1
        Me.txcosto.Name = "txcosto"
        Me.txcosto.Properties.Mask.EditMask = "c"
        Me.txcosto.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.txcosto.Size = New System.Drawing.Size(221, 20)
        Me.txcosto.TabIndex = 165
        '
        'LabelControl6
        '
        Me.LabelControl6.Location = New System.Drawing.Point(109, 29)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(29, 13)
        Me.LabelControl6.TabIndex = 161
        Me.LabelControl6.Text = "Fecha"
        '
        'LabelControl5
        '
        Me.LabelControl5.Location = New System.Drawing.Point(83, 77)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(55, 13)
        Me.LabelControl5.TabIndex = 157
        Me.LabelControl5.Text = "Diagnostico"
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(110, 101)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(28, 13)
        Me.LabelControl2.TabIndex = 133
        Me.LabelControl2.Text = "Costo"
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(9, 53)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(129, 13)
        Me.LabelControl4.TabIndex = 156
        Me.LabelControl4.Text = "Tratamiento/Procedimiento"
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(107, 125)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(31, 13)
        Me.LabelControl3.TabIndex = 154
        Me.LabelControl3.Text = "Abono"
        '
        'GroupControl3
        '
        Me.GroupControl3.Controls.Add(Me.Label1)
        Me.GroupControl3.Controls.Add(Me.idClient)
        Me.GroupControl3.Location = New System.Drawing.Point(835, 507)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(96, 46)
        Me.GroupControl3.TabIndex = 162
        '
        'idClient
        '
        Me.idClient.Location = New System.Drawing.Point(50, 25)
        Me.idClient.Name = "idClient"
        Me.idClient.Size = New System.Drawing.Size(12, 13)
        Me.idClient.TabIndex = 0
        Me.idClient.Text = "..."
        '
        'RibbonPage2
        '
        Me.RibbonPage2.Name = "RibbonPage2"
        Me.RibbonPage2.Text = "RibbonPage2"
        '
        'Costo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(987, 679)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.RibbonStatusBar1)
        Me.Controls.Add(Me.RibbonControl1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Costo"
        Me.Ribbon = Me.RibbonControl1
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.StatusBar = Me.RibbonStatusBar1
        Me.Text = "Costo"
        CType(Me.dataGridViewX1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CBcategoria.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ComboDiagnostico.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl5.ResumeLayout(False)
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        Me.GroupControl4.PerformLayout()
        CType(Me.txabono.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RibbonControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txcosto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BunifuFlatButton2 As DevExpress.XtraEditors.SimpleButton
    Private WithEvents dataGridViewX1 As DevComponents.DotNetBar.Controls.DataGridViewX
    Friend WithEvents F_REG As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents CBcategoria As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents ComboDiagnostico As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl5 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents idClient As DevExpress.XtraEditors.LabelControl
    Friend WithEvents RibbonStatusBar1 As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents RibbonPage2 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonControl1 As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents txcosto As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txabono As DevExpress.XtraEditors.TextEdit
End Class
