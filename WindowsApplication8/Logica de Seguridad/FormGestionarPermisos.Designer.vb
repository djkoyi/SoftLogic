<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormGestionarPermisos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormGestionarPermisos))
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl()
        Me.ModulosDisponiblesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataSetSeguridad = New Clinica.DataSetSeguridad()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colIdModulo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.ModulosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.GridControl2 = New DevExpress.XtraGrid.GridControl()
        Me.ModulosAsignadosBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colIdModulo1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.RepositoryItemLookUpEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.ModulosDisponiblesTableAdapter = New Clinica.DataSetSeguridadTableAdapters.ModulosDisponiblesTableAdapter()
        Me.ModulosTableAdapter = New Clinica.DataSetSeguridadTableAdapters.ModulosTableAdapter()
        Me.ModulosAsignadosTableAdapter = New Clinica.DataSetSeguridadTableAdapters.ModulosAsignadosTableAdapter()
        Me.ButtonAsignar = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ModulosDisponiblesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetSeguridad, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ModulosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.GridControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ModulosAsignadosBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GridControl1
        '
        Me.GridControl1.DataSource = Me.ModulosDisponiblesBindingSource
        Me.GridControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridControl1.Location = New System.Drawing.Point(2, 21)
        Me.GridControl1.MainView = Me.GridView1
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemLookUpEdit1})
        Me.GridControl1.Size = New System.Drawing.Size(275, 302)
        Me.GridControl1.TabIndex = 0
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'ModulosDisponiblesBindingSource
        '
        Me.ModulosDisponiblesBindingSource.DataMember = "ModulosDisponibles"
        Me.ModulosDisponiblesBindingSource.DataSource = Me.DataSetSeguridad
        '
        'DataSetSeguridad
        '
        Me.DataSetSeguridad.DataSetName = "DataSetSeguridad"
        Me.DataSetSeguridad.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GridView1
        '
        Me.GridView1.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colIdModulo})
        Me.GridView1.GridControl = Me.GridControl1
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsBehavior.Editable = False
        Me.GridView1.OptionsView.ShowGroupPanel = False
        '
        'colIdModulo
        '
        Me.colIdModulo.Caption = "Nombre del Módulo"
        Me.colIdModulo.ColumnEdit = Me.RepositoryItemLookUpEdit1
        Me.colIdModulo.FieldName = "IdModulo"
        Me.colIdModulo.Name = "colIdModulo"
        Me.colIdModulo.OptionsColumn.ReadOnly = True
        Me.colIdModulo.Visible = True
        Me.colIdModulo.VisibleIndex = 0
        Me.colIdModulo.Width = 100
        '
        'RepositoryItemLookUpEdit1
        '
        Me.RepositoryItemLookUpEdit1.AutoHeight = False
        Me.RepositoryItemLookUpEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemLookUpEdit1.DataSource = Me.ModulosBindingSource
        Me.RepositoryItemLookUpEdit1.DisplayMember = "NombreModulo"
        Me.RepositoryItemLookUpEdit1.Name = "RepositoryItemLookUpEdit1"
        Me.RepositoryItemLookUpEdit1.ValueMember = "IdModulo"
        '
        'ModulosBindingSource
        '
        Me.ModulosBindingSource.DataMember = "Modulos"
        Me.ModulosBindingSource.DataSource = Me.DataSetSeguridad
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.GridControl1)
        Me.GroupControl1.Location = New System.Drawing.Point(6, 19)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(279, 325)
        Me.GroupControl1.TabIndex = 2
        Me.GroupControl1.Text = "Modulos Disponibles"
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.GridControl2)
        Me.GroupControl2.Location = New System.Drawing.Point(389, 17)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(279, 325)
        Me.GroupControl2.TabIndex = 3
        Me.GroupControl2.Text = "Modulos Asignados"
        '
        'GridControl2
        '
        Me.GridControl2.DataSource = Me.ModulosAsignadosBindingSource
        Me.GridControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridControl2.Location = New System.Drawing.Point(2, 21)
        Me.GridControl2.MainView = Me.GridView2
        Me.GridControl2.Name = "GridControl2"
        Me.GridControl2.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemLookUpEdit2})
        Me.GridControl2.Size = New System.Drawing.Size(275, 302)
        Me.GridControl2.TabIndex = 0
        Me.GridControl2.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView2})
        '
        'ModulosAsignadosBindingSource
        '
        Me.ModulosAsignadosBindingSource.DataMember = "ModulosAsignados"
        Me.ModulosAsignadosBindingSource.DataSource = Me.DataSetSeguridad
        '
        'GridView2
        '
        Me.GridView2.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colIdModulo1})
        Me.GridView2.GridControl = Me.GridControl2
        Me.GridView2.Name = "GridView2"
        Me.GridView2.OptionsBehavior.Editable = False
        Me.GridView2.OptionsView.ShowGroupPanel = False
        '
        'colIdModulo1
        '
        Me.colIdModulo1.Caption = "Nombre del Módulo"
        Me.colIdModulo1.ColumnEdit = Me.RepositoryItemLookUpEdit2
        Me.colIdModulo1.FieldName = "IdModulo"
        Me.colIdModulo1.Name = "colIdModulo1"
        Me.colIdModulo1.OptionsColumn.ReadOnly = True
        Me.colIdModulo1.Visible = True
        Me.colIdModulo1.VisibleIndex = 0
        Me.colIdModulo1.Width = 100
        '
        'RepositoryItemLookUpEdit2
        '
        Me.RepositoryItemLookUpEdit2.AutoHeight = False
        Me.RepositoryItemLookUpEdit2.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemLookUpEdit2.DataSource = Me.ModulosBindingSource
        Me.RepositoryItemLookUpEdit2.DisplayMember = "NombreModulo"
        Me.RepositoryItemLookUpEdit2.Name = "RepositoryItemLookUpEdit2"
        Me.RepositoryItemLookUpEdit2.ValueMember = "IdModulo"
        '
        'ModulosDisponiblesTableAdapter
        '
        Me.ModulosDisponiblesTableAdapter.ClearBeforeFill = True
        '
        'ModulosTableAdapter
        '
        Me.ModulosTableAdapter.ClearBeforeFill = True
        '
        'ModulosAsignadosTableAdapter
        '
        Me.ModulosAsignadosTableAdapter.ClearBeforeFill = True
        '
        'ButtonAsignar
        '
        Me.ButtonAsignar.Image = Global.Clinica.My.Resources.Resources.hand_point
        Me.ButtonAsignar.Location = New System.Drawing.Point(301, 53)
        Me.ButtonAsignar.Name = "ButtonAsignar"
        Me.ButtonAsignar.Size = New System.Drawing.Size(75, 59)
        Me.ButtonAsignar.TabIndex = 4
        Me.ButtonAsignar.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Image = Global.Clinica.My.Resources.Resources.hand_point_180
        Me.Button1.Location = New System.Drawing.Point(301, 130)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 59)
        Me.Button1.TabIndex = 5
        Me.Button1.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox1.Controls.Add(Me.GroupControl1)
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.GroupControl2)
        Me.GroupBox1.Controls.Add(Me.ButtonAsignar)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(678, 354)
        Me.GroupBox1.TabIndex = 6
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Permisos"
        '
        'FormGestionarPermisos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(698, 373)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormGestionarPermisos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormGestionarPermisos"
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ModulosDisponiblesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetSeguridad, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ModulosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.GridControl2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ModulosAsignadosBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GridControl2 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colIdModulo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ModulosDisponiblesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DataSetSeguridad As Clinica.DataSetSeguridad
    Friend WithEvents ModulosDisponiblesTableAdapter As Clinica.DataSetSeguridadTableAdapters.ModulosDisponiblesTableAdapter
    Friend WithEvents RepositoryItemLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents ModulosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ModulosTableAdapter As Clinica.DataSetSeguridadTableAdapters.ModulosTableAdapter
    Friend WithEvents ModulosAsignadosBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents colIdModulo1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents ModulosAsignadosTableAdapter As Clinica.DataSetSeguridadTableAdapters.ModulosAsignadosTableAdapter
    Friend WithEvents RepositoryItemLookUpEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents ButtonAsignar As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
End Class
