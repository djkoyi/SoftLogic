<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormUsuarios
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormUsuarios))
        Me.DataSetSeguridad = New Clinica.DataSetSeguridad()
        Me.UsuariosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UsuariosTableAdapter = New Clinica.DataSetSeguridadTableAdapters.UsuariosTableAdapter()
        Me.TableAdapterManager = New Clinica.DataSetSeguridadTableAdapters.TableAdapterManager()
        Me.UsuariosGridControl = New DevExpress.XtraGrid.GridControl()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.EditarUsuarioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EliminarUsuarioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditarPermisosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colIdUsuario = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNombre = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colApellido = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUsuario = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEsAdmin = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.ButtonAgregarUsuario = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        CType(Me.DataSetSeguridad, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsuariosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsuariosGridControl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'DataSetSeguridad
        '
        Me.DataSetSeguridad.DataSetName = "DataSetSeguridad"
        Me.DataSetSeguridad.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'UsuariosBindingSource
        '
        Me.UsuariosBindingSource.DataMember = "Usuarios"
        Me.UsuariosBindingSource.DataSource = Me.DataSetSeguridad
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
        'UsuariosGridControl
        '
        Me.UsuariosGridControl.ContextMenuStrip = Me.ContextMenuStrip1
        Me.UsuariosGridControl.DataSource = Me.UsuariosBindingSource
        Me.UsuariosGridControl.Location = New System.Drawing.Point(6, 62)
        Me.UsuariosGridControl.MainView = Me.GridView1
        Me.UsuariosGridControl.Name = "UsuariosGridControl"
        Me.UsuariosGridControl.Size = New System.Drawing.Size(534, 220)
        Me.UsuariosGridControl.TabIndex = 1
        Me.UsuariosGridControl.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EditarUsuarioToolStripMenuItem, Me.EliminarUsuarioToolStripMenuItem, Me.EditarPermisosToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(160, 70)
        '
        'EditarUsuarioToolStripMenuItem
        '
        Me.EditarUsuarioToolStripMenuItem.Name = "EditarUsuarioToolStripMenuItem"
        Me.EditarUsuarioToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.EditarUsuarioToolStripMenuItem.Text = "Editar usuario"
        '
        'EliminarUsuarioToolStripMenuItem
        '
        Me.EliminarUsuarioToolStripMenuItem.Name = "EliminarUsuarioToolStripMenuItem"
        Me.EliminarUsuarioToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.EliminarUsuarioToolStripMenuItem.Text = "Eliminar usuario"
        '
        'EditarPermisosToolStripMenuItem
        '
        Me.EditarPermisosToolStripMenuItem.Name = "EditarPermisosToolStripMenuItem"
        Me.EditarPermisosToolStripMenuItem.Size = New System.Drawing.Size(159, 22)
        Me.EditarPermisosToolStripMenuItem.Text = "Editar permisos"
        '
        'GridView1
        '
        Me.GridView1.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colIdUsuario, Me.colNombre, Me.colApellido, Me.colUsuario, Me.colEsAdmin})
        Me.GridView1.GridControl = Me.UsuariosGridControl
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsBehavior.Editable = False
        Me.GridView1.OptionsView.ShowGroupPanel = False
        '
        'colIdUsuario
        '
        Me.colIdUsuario.FieldName = "IdUsuario"
        Me.colIdUsuario.Name = "colIdUsuario"
        Me.colIdUsuario.OptionsColumn.ReadOnly = True
        Me.colIdUsuario.Visible = True
        Me.colIdUsuario.VisibleIndex = 0
        '
        'colNombre
        '
        Me.colNombre.FieldName = "Nombre"
        Me.colNombre.Name = "colNombre"
        Me.colNombre.Visible = True
        Me.colNombre.VisibleIndex = 1
        '
        'colApellido
        '
        Me.colApellido.FieldName = "Apellido"
        Me.colApellido.Name = "colApellido"
        Me.colApellido.Visible = True
        Me.colApellido.VisibleIndex = 2
        '
        'colUsuario
        '
        Me.colUsuario.FieldName = "Usuario"
        Me.colUsuario.Name = "colUsuario"
        Me.colUsuario.Visible = True
        Me.colUsuario.VisibleIndex = 3
        '
        'colEsAdmin
        '
        Me.colEsAdmin.FieldName = "EsAdmin"
        Me.colEsAdmin.Name = "colEsAdmin"
        Me.colEsAdmin.Visible = True
        Me.colEsAdmin.VisibleIndex = 4
        '
        'ButtonAgregarUsuario
        '
        Me.ButtonAgregarUsuario.Location = New System.Drawing.Point(6, 19)
        Me.ButtonAgregarUsuario.Name = "ButtonAgregarUsuario"
        Me.ButtonAgregarUsuario.Size = New System.Drawing.Size(120, 37)
        Me.ButtonAgregarUsuario.TabIndex = 3
        Me.ButtonAgregarUsuario.Text = "Agregar Usuario"
        Me.ButtonAgregarUsuario.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox1.Controls.Add(Me.ButtonAgregarUsuario)
        Me.GroupBox1.Controls.Add(Me.UsuariosGridControl)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(554, 293)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        '
        'FormUsuarios
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(575, 313)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormUsuarios"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormUsuarios"
        CType(Me.DataSetSeguridad, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsuariosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsuariosGridControl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DataSetSeguridad As Clinica.DataSetSeguridad
    Friend WithEvents UsuariosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UsuariosTableAdapter As Clinica.DataSetSeguridadTableAdapters.UsuariosTableAdapter
    Friend WithEvents TableAdapterManager As Clinica.DataSetSeguridadTableAdapters.TableAdapterManager
    Friend WithEvents UsuariosGridControl As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colIdUsuario As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNombre As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colApellido As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUsuario As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEsAdmin As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents EditarUsuarioToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EliminarUsuarioToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EditarPermisosToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ButtonAgregarUsuario As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
End Class
