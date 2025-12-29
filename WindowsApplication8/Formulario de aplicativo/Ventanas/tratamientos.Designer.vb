<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class tratamientos
    Inherits DevExpress.XtraBars.Ribbon.RibbonForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim StoredProcQuery1 As DevExpress.DataAccess.Sql.StoredProcQuery = New DevExpress.DataAccess.Sql.StoredProcQuery()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(tratamientos))
        Dim SpellCheckerOpenOfficeDictionary1 As DevExpress.XtraSpellChecker.SpellCheckerOpenOfficeDictionary = New DevExpress.XtraSpellChecker.SpellCheckerOpenOfficeDictionary()
        Dim OptionsSpelling1 As DevExpress.XtraSpellChecker.OptionsSpelling = New DevExpress.XtraSpellChecker.OptionsSpelling()
        Dim OptionsSpelling2 As DevExpress.XtraSpellChecker.OptionsSpelling = New DevExpress.XtraSpellChecker.OptionsSpelling()
        Dim OptionsSpelling3 As DevExpress.XtraSpellChecker.OptionsSpelling = New DevExpress.XtraSpellChecker.OptionsSpelling()
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim GridLevelNode2 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Me.RibbonPage2 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.SqlDataSource1 = New DevExpress.DataAccess.Sql.SqlDataSource(Me.components)
        Me.SpellChecker1 = New DevExpress.XtraSpellChecker.SpellChecker(Me.components)
        Me.tbxCodigo = New DevExpress.XtraEditors.TextEdit()
        Me.txbDescripcion = New DevExpress.XtraEditors.TextEdit()
        Me.txtprecio = New DevExpress.XtraEditors.TextEdit()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.SimpleButton4 = New DevExpress.XtraEditors.SimpleButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CBcategoria = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnModificar = New DevExpress.XtraEditors.SimpleButton()
        Me.btnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.btnGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl()
        Me.BandedGridView1 = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridView()
        Me.GridBand1 = New DevExpress.XtraGrid.Views.BandedGrid.GridBand()
        Me.colcodigo = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn()
        Me.colcategoria = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn()
        Me.coldescripcion = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn()
        Me.colprecio = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.SimpleButton5 = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.tbxCodigo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txbDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtprecio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.CBcategoria.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BandedGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'RibbonPage2
        '
        Me.RibbonPage2.Name = "RibbonPage2"
        Me.RibbonPage2.Text = "RibbonPage2"
        '
        'SqlDataSource1
        '
        Me.SqlDataSource1.ConnectionName = "Clinica.My.MySettings.NorthwindConnectionString"
        Me.SqlDataSource1.Name = "SqlDataSource1"
        StoredProcQuery1.Name = "sp_Consulta_tratamiento"
        StoredProcQuery1.StoredProcName = "sp_Consulta_tratamiento"
        Me.SqlDataSource1.Queries.AddRange(New DevExpress.DataAccess.Sql.SqlQuery() {StoredProcQuery1})
        Me.SqlDataSource1.ResultSchemaSerializable = resources.GetString("SqlDataSource1.ResultSchemaSerializable")
        '
        'SpellChecker1
        '
        Me.SpellChecker1.CheckAsYouTypeOptions.CheckControlsInParentContainer = True
        Me.SpellChecker1.CheckAsYouTypeOptions.UnderlineStyle = DevExpress.XtraSpellChecker.UnderlineStyle.Line
        Me.SpellChecker1.Culture = New System.Globalization.CultureInfo("es")
        SpellCheckerOpenOfficeDictionary1.AlphabetPath = ""
        SpellCheckerOpenOfficeDictionary1.CacheKey = Nothing
        SpellCheckerOpenOfficeDictionary1.Culture = New System.Globalization.CultureInfo("es")
        SpellCheckerOpenOfficeDictionary1.DictionaryPath = "C:\Program Files (x86)\Microsoft Visual Studio 14.0\Common7\IDE\Diccionario\es_AN" &
    "Y.dic"
        SpellCheckerOpenOfficeDictionary1.Encoding = CType(System.Text.Encoding.GetEncoding(65001), System.Text.UTF8Encoding)
        SpellCheckerOpenOfficeDictionary1.GrammarPath = "C:\Program Files (x86)\Microsoft Visual Studio 14.0\Common7\IDE\Diccionario\es_AN" &
    "Y.aff"
        Me.SpellChecker1.Dictionaries.Add(SpellCheckerOpenOfficeDictionary1)
        Me.SpellChecker1.LookAndFeel.SkinName = "Visual Studio 2013 Blue"
        Me.SpellChecker1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.SpellChecker1.ParentContainer = Nothing
        Me.SpellChecker1.SpellCheckMode = DevExpress.XtraSpellChecker.SpellCheckMode.AsYouType
        Me.SpellChecker1.SpellingFormType = DevExpress.XtraSpellChecker.SpellingFormType.Word
        '
        'tbxCodigo
        '
        Me.tbxCodigo.Location = New System.Drawing.Point(153, 30)
        Me.tbxCodigo.Name = "tbxCodigo"
        Me.SpellChecker1.SetShowSpellCheckMenu(Me.tbxCodigo, True)
        Me.tbxCodigo.Size = New System.Drawing.Size(205, 20)
        Me.SpellChecker1.SetSpellCheckerOptions(Me.tbxCodigo, OptionsSpelling1)
        Me.tbxCodigo.TabIndex = 38
        '
        'txbDescripcion
        '
        Me.txbDescripcion.Location = New System.Drawing.Point(153, 82)
        Me.txbDescripcion.Name = "txbDescripcion"
        Me.SpellChecker1.SetShowSpellCheckMenu(Me.txbDescripcion, True)
        Me.txbDescripcion.Size = New System.Drawing.Size(205, 20)
        Me.SpellChecker1.SetSpellCheckerOptions(Me.txbDescripcion, OptionsSpelling2)
        Me.txbDescripcion.TabIndex = 36
        '
        'txtprecio
        '
        Me.txtprecio.Location = New System.Drawing.Point(153, 108)
        Me.txtprecio.Name = "txtprecio"
        Me.txtprecio.Properties.Mask.EditMask = "c"
        Me.txtprecio.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.SpellChecker1.SetShowSpellCheckMenu(Me.txtprecio, True)
        Me.txtprecio.Size = New System.Drawing.Size(205, 20)
        Me.SpellChecker1.SetSpellCheckerOptions(Me.txtprecio, OptionsSpelling3)
        Me.txtprecio.TabIndex = 167
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.txtprecio)
        Me.GroupBox3.Controls.Add(Me.SimpleButton4)
        Me.GroupBox3.Controls.Add(Me.txbDescripcion)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Controls.Add(Me.CBcategoria)
        Me.GroupBox3.Controls.Add(Me.tbxCodigo)
        Me.GroupBox3.Location = New System.Drawing.Point(5, 68)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(450, 153)
        Me.GroupBox3.TabIndex = 35
        Me.GroupBox3.TabStop = False
        '
        'SimpleButton4
        '
        Me.SimpleButton4.ImageOptions.Image = CType(resources.GetObject("SimpleButton4.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton4.ImageOptions.SvgImage = CType(resources.GetObject("SimpleButton4.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.SimpleButton4.ImageOptions.SvgImageSize = New System.Drawing.Size(20, 20)
        Me.SimpleButton4.Location = New System.Drawing.Point(363, 30)
        Me.SimpleButton4.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat
        Me.SimpleButton4.Name = "SimpleButton4"
        Me.SimpleButton4.Size = New System.Drawing.Size(31, 20)
        Me.SimpleButton4.TabIndex = 37
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(86, 86)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(61, 13)
        Me.Label3.TabIndex = 36
        Me.Label3.Text = "Descripcion"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(111, 112)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(36, 13)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Precio"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(107, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 13)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "Codigo"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(93, 60)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(54, 13)
        Me.Label2.TabIndex = 21
        Me.Label2.Text = "Categoria"
        '
        'CBcategoria
        '
        Me.CBcategoria.Location = New System.Drawing.Point(153, 56)
        Me.CBcategoria.Name = "CBcategoria"
        Me.CBcategoria.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CBcategoria.Properties.Items.AddRange(New Object() {"", "Tratamiento", "Procedimiento"})
        Me.CBcategoria.Size = New System.Drawing.Size(205, 20)
        Me.CBcategoria.TabIndex = 39
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnModificar)
        Me.GroupBox2.Controls.Add(Me.btnCancelar)
        Me.GroupBox2.Controls.Add(Me.btnGuardar)
        Me.GroupBox2.Controls.Add(Me.SimpleButton1)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(5, 227)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(450, 76)
        Me.GroupBox2.TabIndex = 34
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Mantenimiento"
        '
        'btnModificar
        '
        Me.btnModificar.Enabled = False
        Me.btnModificar.Location = New System.Drawing.Point(227, 19)
        Me.btnModificar.Name = "btnModificar"
        Me.btnModificar.Size = New System.Drawing.Size(96, 43)
        Me.btnModificar.TabIndex = 137
        Me.btnModificar.Text = "Modificar Registro"
        '
        'btnCancelar
        '
        Me.btnCancelar.Location = New System.Drawing.Point(329, 19)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(96, 43)
        Me.btnCancelar.TabIndex = 136
        Me.btnCancelar.Text = "Cancelar Registro"
        '
        'btnGuardar
        '
        Me.btnGuardar.Enabled = False
        Me.btnGuardar.Location = New System.Drawing.Point(125, 19)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(96, 43)
        Me.btnGuardar.TabIndex = 135
        Me.btnGuardar.Text = "Guardar Registro"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Location = New System.Drawing.Point(23, 19)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(96, 43)
        Me.SimpleButton1.TabIndex = 134
        Me.SimpleButton1.Text = "Nuevo Registro"
        '
        'GridControl1
        '
        Me.GridControl1.DataMember = "sp_Consulta_tratamiento"
        Me.GridControl1.DataSource = Me.SqlDataSource1
        GridLevelNode1.RelationName = "Level1"
        GridLevelNode2.RelationName = "Level2"
        Me.GridControl1.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1, GridLevelNode2})
        Me.GridControl1.Location = New System.Drawing.Point(461, 19)
        Me.GridControl1.MainView = Me.BandedGridView1
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.ShowOnlyPredefinedDetails = True
        Me.GridControl1.Size = New System.Drawing.Size(537, 284)
        Me.GridControl1.TabIndex = 36
        Me.GridControl1.UseEmbeddedNavigator = True
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.BandedGridView1, Me.GridView1})
        '
        'BandedGridView1
        '
        Me.BandedGridView1.Bands.AddRange(New DevExpress.XtraGrid.Views.BandedGrid.GridBand() {Me.GridBand1})
        Me.BandedGridView1.Columns.AddRange(New DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn() {Me.colcodigo, Me.colcategoria, Me.coldescripcion, Me.colprecio})
        Me.BandedGridView1.GridControl = Me.GridControl1
        Me.BandedGridView1.Name = "BandedGridView1"
        Me.BandedGridView1.OptionsBehavior.AllowIncrementalSearch = True
        Me.BandedGridView1.OptionsCustomization.CustomizationFormSearchBoxVisible = True
        Me.BandedGridView1.OptionsFilter.ShowAllTableValuesInFilterPopup = True
        Me.BandedGridView1.OptionsFind.SearchInPreview = True
        Me.BandedGridView1.OptionsPrint.ExpandAllDetails = True
        Me.BandedGridView1.OptionsPrint.PrintDetails = True
        Me.BandedGridView1.OptionsPrint.PrintFilterInfo = True
        Me.BandedGridView1.OptionsPrint.PrintPreview = True
        Me.BandedGridView1.OptionsView.ShowAutoFilterRow = True
        Me.BandedGridView1.VertScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Never
        '
        'GridBand1
        '
        Me.GridBand1.Caption = "REGISTRO DE PROCEDIMIENTOS"
        Me.GridBand1.Columns.Add(Me.colcodigo)
        Me.GridBand1.Columns.Add(Me.colcategoria)
        Me.GridBand1.Columns.Add(Me.coldescripcion)
        Me.GridBand1.Columns.Add(Me.colprecio)
        Me.GridBand1.Name = "GridBand1"
        Me.GridBand1.VisibleIndex = 0
        Me.GridBand1.Width = 300
        '
        'colcodigo
        '
        Me.colcodigo.FieldName = "codigo"
        Me.colcodigo.Name = "colcodigo"
        Me.colcodigo.Visible = True
        '
        'colcategoria
        '
        Me.colcategoria.FieldName = "categoria"
        Me.colcategoria.Name = "colcategoria"
        Me.colcategoria.Visible = True
        '
        'coldescripcion
        '
        Me.coldescripcion.FieldName = "descripcion"
        Me.coldescripcion.Name = "coldescripcion"
        Me.coldescripcion.Visible = True
        '
        'colprecio
        '
        Me.colprecio.FieldName = "precio"
        Me.colprecio.Name = "colprecio"
        Me.colprecio.Visible = True
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.GridControl1
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsBehavior.AllowIncrementalSearch = True
        Me.GridView1.OptionsCustomization.CustomizationFormSearchBoxVisible = True
        Me.GridView1.OptionsFind.AlwaysVisible = True
        Me.GridView1.OptionsFind.SearchInPreview = True
        Me.GridView1.OptionsView.EnableAppearanceOddRow = True
        Me.GridView1.PaintStyleName = "Skin"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox1.Controls.Add(Me.SimpleButton5)
        Me.GroupBox1.Controls.Add(Me.GridControl1)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 11)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Size = New System.Drawing.Size(1007, 332)
        Me.GroupBox1.TabIndex = 133
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = " "
        '
        'SimpleButton5
        '
        Me.SimpleButton5.Location = New System.Drawing.Point(343, 19)
        Me.SimpleButton5.Name = "SimpleButton5"
        Me.SimpleButton5.Size = New System.Drawing.Size(112, 43)
        Me.SimpleButton5.TabIndex = 137
        Me.SimpleButton5.Text = "Refrescar Datos"
        '
        'tratamientos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1024, 359)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "tratamientos"
        Me.Text = "tratamientos"
        CType(Me.tbxCodigo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txbDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtprecio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.CBcategoria.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BandedGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents RibbonPage2 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents SpellChecker1 As DevExpress.XtraSpellChecker.SpellChecker
    Friend WithEvents SqlDataSource1 As DevExpress.DataAccess.Sql.SqlDataSource
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents SimpleButton4 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txbDescripcion As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label3 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents CBcategoria As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents tbxCodigo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents BandedGridView1 As DevExpress.XtraGrid.Views.BandedGrid.BandedGridView
    Friend WithEvents GridBand1 As DevExpress.XtraGrid.Views.BandedGrid.GridBand
    Friend WithEvents colcodigo As DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn
    Friend WithEvents colcategoria As DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn
    Friend WithEvents coldescripcion As DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn
    Friend WithEvents colprecio As DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents SimpleButton5 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnModificar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txtprecio As DevExpress.XtraEditors.TextEdit
End Class
