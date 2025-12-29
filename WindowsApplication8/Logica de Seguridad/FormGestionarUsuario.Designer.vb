<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormGestionarUsuario
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim NombreLabel As System.Windows.Forms.Label
        Dim ApellidoLabel As System.Windows.Forms.Label
        Dim UsuarioLabel As System.Windows.Forms.Label
        Dim ContraseniaLabel As System.Windows.Forms.Label
        Dim EsAdminLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormGestionarUsuario))
        Me.NombreTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.UsuariosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetSeguridad = New Clinica.DataSetSeguridad()
        Me.ApellidoTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.UsuarioTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.ContraseniaTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.ButtonOK = New System.Windows.Forms.Button()
        Me.UsuariosTableAdapter = New Clinica.DataSetSeguridadTableAdapters.UsuariosTableAdapter()
        Me.TableAdapterManager = New Clinica.DataSetSeguridadTableAdapters.TableAdapterManager()
        Me.CheckEditAdmin = New DevExpress.XtraEditors.CheckEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.ToolTipController1 = New DevExpress.Utils.ToolTipController(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        NombreLabel = New System.Windows.Forms.Label()
        ApellidoLabel = New System.Windows.Forms.Label()
        UsuarioLabel = New System.Windows.Forms.Label()
        ContraseniaLabel = New System.Windows.Forms.Label()
        EsAdminLabel = New System.Windows.Forms.Label()
        CType(Me.NombreTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsuariosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetSeguridad, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ApellidoTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsuarioTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ContraseniaTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CheckEditAdmin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'NombreLabel
        '
        NombreLabel.AutoSize = True
        NombreLabel.Location = New System.Drawing.Point(20, 22)
        NombreLabel.Name = "NombreLabel"
        NombreLabel.Size = New System.Drawing.Size(48, 13)
        NombreLabel.TabIndex = 3
        NombreLabel.Text = "Nombre:"
        '
        'ApellidoLabel
        '
        ApellidoLabel.AutoSize = True
        ApellidoLabel.Location = New System.Drawing.Point(20, 48)
        ApellidoLabel.Name = "ApellidoLabel"
        ApellidoLabel.Size = New System.Drawing.Size(48, 13)
        ApellidoLabel.TabIndex = 5
        ApellidoLabel.Text = "Apellido:"
        '
        'UsuarioLabel
        '
        UsuarioLabel.AutoSize = True
        UsuarioLabel.Location = New System.Drawing.Point(20, 74)
        UsuarioLabel.Name = "UsuarioLabel"
        UsuarioLabel.Size = New System.Drawing.Size(47, 13)
        UsuarioLabel.TabIndex = 7
        UsuarioLabel.Text = "Usuario:"
        '
        'ContraseniaLabel
        '
        ContraseniaLabel.AutoSize = True
        ContraseniaLabel.Location = New System.Drawing.Point(20, 100)
        ContraseniaLabel.Name = "ContraseniaLabel"
        ContraseniaLabel.Size = New System.Drawing.Size(69, 13)
        ContraseniaLabel.TabIndex = 9
        ContraseniaLabel.Text = "Contrasenia:"
        '
        'EsAdminLabel
        '
        EsAdminLabel.AutoSize = True
        EsAdminLabel.Location = New System.Drawing.Point(20, 131)
        EsAdminLabel.Name = "EsAdminLabel"
        EsAdminLabel.Size = New System.Drawing.Size(54, 13)
        EsAdminLabel.TabIndex = 11
        EsAdminLabel.Text = "Es Admin:"
        '
        'NombreTextEdit
        '
        Me.NombreTextEdit.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", Me.UsuariosBindingSource, "Nombre", True))
        Me.NombreTextEdit.Location = New System.Drawing.Point(92, 19)
        Me.NombreTextEdit.Name = "NombreTextEdit"
        Me.NombreTextEdit.Size = New System.Drawing.Size(104, 20)
        Me.NombreTextEdit.TabIndex = 4
        '
        'UsuariosBindingSource
        '
        Me.UsuariosBindingSource.DataMember = "Usuarios"
        Me.UsuariosBindingSource.DataSource = Me.DataSetSeguridad
        '
        'DataSetSeguridad
        '
        Me.DataSetSeguridad.DataSetName = "DataSetSeguridad"
        Me.DataSetSeguridad.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ApellidoTextEdit
        '
        Me.ApellidoTextEdit.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", Me.UsuariosBindingSource, "Apellido", True))
        Me.ApellidoTextEdit.Location = New System.Drawing.Point(92, 45)
        Me.ApellidoTextEdit.Name = "ApellidoTextEdit"
        Me.ApellidoTextEdit.Size = New System.Drawing.Size(104, 20)
        Me.ApellidoTextEdit.TabIndex = 6
        '
        'UsuarioTextEdit
        '
        Me.UsuarioTextEdit.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", Me.UsuariosBindingSource, "Usuario", True))
        Me.UsuarioTextEdit.Location = New System.Drawing.Point(92, 71)
        Me.UsuarioTextEdit.Name = "UsuarioTextEdit"
        Me.UsuarioTextEdit.Size = New System.Drawing.Size(104, 20)
        Me.UsuarioTextEdit.TabIndex = 8
        '
        'ContraseniaTextEdit
        '
        Me.ContraseniaTextEdit.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", Me.UsuariosBindingSource, "Contrasenia", True))
        Me.ContraseniaTextEdit.Enabled = False
        Me.ContraseniaTextEdit.Location = New System.Drawing.Point(92, 97)
        Me.ContraseniaTextEdit.Name = "ContraseniaTextEdit"
        Me.ContraseniaTextEdit.Size = New System.Drawing.Size(104, 20)
        Me.ContraseniaTextEdit.TabIndex = 10
        '
        'ButtonOK
        '
        Me.ButtonOK.Location = New System.Drawing.Point(222, 170)
        Me.ButtonOK.Name = "ButtonOK"
        Me.ButtonOK.Size = New System.Drawing.Size(93, 35)
        Me.ButtonOK.TabIndex = 13
        Me.ButtonOK.Text = "Button1"
        Me.ButtonOK.UseVisualStyleBackColor = True
        '
        'UsuariosTableAdapter
        '
        Me.UsuariosTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.ModulosAsignadosTableAdapter = Nothing
        Me.TableAdapterManager.ModulosDisponiblesTableAdapter = Nothing
        Me.TableAdapterManager.ModulosTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = Clinica.DataSetSeguridadTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UsuarioModulosTableAdapter = Nothing
        Me.TableAdapterManager.UsuariosTableAdapter = Me.UsuariosTableAdapter
        '
        'CheckEditAdmin
        '
        Me.CheckEditAdmin.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", Me.UsuariosBindingSource, "EsAdmin", True))
        Me.CheckEditAdmin.Location = New System.Drawing.Point(90, 128)
        Me.CheckEditAdmin.Name = "CheckEditAdmin"
        Me.CheckEditAdmin.Properties.Caption = ""
        Me.CheckEditAdmin.Size = New System.Drawing.Size(75, 19)
        Me.CheckEditAdmin.TabIndex = 14
        '
        'DxErrorProvider1
        '
        Me.DxErrorProvider1.ContainerControl = Me
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox1.Controls.Add(Me.NombreTextEdit)
        Me.GroupBox1.Controls.Add(Me.CheckEditAdmin)
        Me.GroupBox1.Controls.Add(EsAdminLabel)
        Me.GroupBox1.Controls.Add(Me.ButtonOK)
        Me.GroupBox1.Controls.Add(Me.ContraseniaTextEdit)
        Me.GroupBox1.Controls.Add(NombreLabel)
        Me.GroupBox1.Controls.Add(ContraseniaLabel)
        Me.GroupBox1.Controls.Add(Me.UsuarioTextEdit)
        Me.GroupBox1.Controls.Add(ApellidoLabel)
        Me.GroupBox1.Controls.Add(UsuarioLabel)
        Me.GroupBox1.Controls.Add(Me.ApellidoTextEdit)
        Me.GroupBox1.Location = New System.Drawing.Point(9, 18)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(351, 230)
        Me.GroupBox1.TabIndex = 15
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos"
        '
        'FormGestionarUsuario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(381, 265)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormGestionarUsuario"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormGestionarUsuario"
        CType(Me.NombreTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsuariosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetSeguridad, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ApellidoTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsuarioTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ContraseniaTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CheckEditAdmin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DataSetSeguridad As Clinica.DataSetSeguridad
    Friend WithEvents UsuariosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UsuariosTableAdapter As Clinica.DataSetSeguridadTableAdapters.UsuariosTableAdapter
    Friend WithEvents TableAdapterManager As Clinica.DataSetSeguridadTableAdapters.TableAdapterManager
    Friend WithEvents NombreTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ApellidoTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents UsuarioTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ContraseniaTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ButtonOK As System.Windows.Forms.Button
    Friend WithEvents CheckEditAdmin As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents ToolTipController1 As DevExpress.Utils.ToolTipController
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
End Class
