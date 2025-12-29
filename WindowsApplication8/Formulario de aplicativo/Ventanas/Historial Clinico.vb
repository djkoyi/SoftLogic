Imports Vb = Microsoft.VisualBasic
Imports System.Net
Imports System.IO
Imports System.Drawing.Image

Public Class Historial_Clinico
    Dim IMAGEN As String
    Dim ObjConsulta As New claseNegocio() ' Hacemos referencia al proyecto Business 
    Dim Tbl As DataTable
    Dim TblProd As DataTable
    Dim objQuery As New claseNegocio()
    Dim TblCli As DataTable
    Dim TblFact As DataTable
    Dim TblDet As DataTable
    Dim DOCUMENTO As String
    Dim limpiarFoto = Application.StartupPath & "\limpiar.jpg"
    Dim WithEvents CLIENTE As New WebClient
    Dim Rutafots As New TextBox
    'Dim a As Integer
    Dim A As Long, H As Long

    Dim lis As New ListBox
    Dim Archivo As String
    ' Array extensiones para los archivos de imágenes
    Dim Extension() As String = {"*.jpg", "*.bmp", "*.png", _
                                          "*.ico", "*.gif", "*.wmf", _
                                         "*.jpeg", "*.tif", "*.psd"}
    Private Sub COPIAFOTO()
        Dim nombreCarpeta As String
        '  nombreCarpeta = Environment.UserName
        destinoPersonalizadoRuta = TextCedula.Text
        rutacargaPersonalizada()
        nombreCarpeta = TextCedula.Text

        Try
            Dim exists As Boolean

            If exists = System.IO.Directory.Exists(destinoCOPIAS & nombreCarpeta) Then
                Try
                    System.IO.Directory.CreateDirectory(destinoCOPIAS)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
                Dim nombreOriginal As String = System.IO.Path.GetFileName(PictureBox1.ImageLocation)
                Dim fecha As String = Date.Today()
                fecha = fecha.Replace("/", "_")
                Dim aleatorio = (GenerarCadena(50)).Trim

                '  Dim aleatorio As Integer = CInt(Int((999999 * Rnd()) + 1))
                ' Dim aleatorios As Integer = CInt(Int((999999 * Rnd(3)) + 2))

               
                If NombreDocumento.Text <> String.Empty Then
                    Dim nombreFinal As String = NombreDocumento.Text & ".jpg" 'nombreOriginal
                    Dim rutafinal As String = destinoCOPIAS + nombreFinal
                    CLIENTE.DownloadFileAsync(New Uri(PictureBox1.ImageLocation), rutafinal) ' ASINCRONICO. SE COMPORTA COMO UN THREAD. NO SE BLOQUEA.
                    '   System.IO.File.Copy(DOCUMENTO, rutafinal)
                    Rutafots.Text = rutafinal
                   
                Else
                    Dim nombreFinal As String = aleatorio & ".jpg" 'nombreOriginal
                    Dim rutafinal As String = destinoCOPIAS + nombreFinal
                    CLIENTE.DownloadFileAsync(New Uri(PictureBox1.ImageLocation), rutafinal) ' ASINCRONICO. SE COMPORTA COMO UN THREAD. NO SE BLOQUEA.
                    '   System.IO.File.Copy(DOCUMENTO, rutafinal)
                    Rutafots.Text = rutafinal
                End If
            Else
                Try
                    System.IO.Directory.CreateDirectory(destinoCOPIAS)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try

                Dim nombreOriginal As String = System.IO.Path.GetFileName(PictureBox1.ImageLocation)
                Dim fecha As String = Date.Today()
                fecha = fecha.Replace("/", "_")
                Dim aleatorio As Integer = CInt(Int((999999 * Rnd()) + 1))
                'Dim nombreFinal As String = aleatorio & "_" & fecha & ".jpg" 'nombreOriginal
                'Dim rutafinal As String = destinoCOPIAS + nombreFinal
                'CLIENTE.DownloadFileAsync(New Uri(PictureBox1.ImageLocation), rutafinal) ' ASINCRONICO. SE COMPORTA COMO UN THREAD. NO SE BLOQUEA.
                ''   System.IO.File.Copy(DOCUMENTO, rutafinal)
                'Rutafots.Text = rutafinal
                If NombreDocumento.Text <> String.Empty Then
                    Dim nombreFinal As String = NombreDocumento.Text & ".jpg" 'nombreOriginal
                    Dim rutafinal As String = destinoCOPIAS + nombreFinal
                    CLIENTE.DownloadFileAsync(New Uri(PictureBox1.ImageLocation), rutafinal) ' ASINCRONICO. SE COMPORTA COMO UN THREAD. NO SE BLOQUEA.
                    '   System.IO.File.Copy(DOCUMENTO, rutafinal)
                    Rutafots.Text = rutafinal

                Else
                    Dim nombreFinal As String = aleatorio & ".jpg" 'nombreOriginal
                    Dim rutafinal As String = destinoCOPIAS + nombreFinal
                    CLIENTE.DownloadFileAsync(New Uri(PictureBox1.ImageLocation), rutafinal) ' ASINCRONICO. SE COMPORTA COMO UN THREAD. NO SE BLOQUEA.
                    '   System.IO.File.Copy(DOCUMENTO, rutafinal)
                    Rutafots.Text = rutafinal
                End If

            End If
        Catch ex As Exception

            ' MessageBox.Show("Error en el Proceso, Presione Repetir y Luego Seleccionar.")
            ' MessageBox.Show(String.Format("Error: {0}", ex.Message))
        End Try
    End Sub
    Private Sub CLIENTE_DownloadProgressChanged(ByVal sender As Object, ByVal e As DownloadProgressChangedEventArgs) Handles CLIENTE.DownloadProgressChanged
        Dim CalculatedSize As Decimal
        Dim TheSize As Long = e.TotalBytesToReceive
        Dim SizeType As String = "B"
        If TheSize < 1024 Then
            CalculatedSize = TheSize
        ElseIf TheSize > 1024 AndAlso TheSize < (1024 ^ 2) Then 'KB
            CalculatedSize = Math.Round((TheSize / 1024), 2)
            SizeType = "KB"
        ElseIf TheSize > (1024 ^ 2) AndAlso TheSize < (1024 ^ 3) Then 'MB
            CalculatedSize = Math.Round((TheSize / (1024 ^ 2)), 2)
            SizeType = "MB"
        ElseIf TheSize > (1024 ^ 3) AndAlso TheSize < (1024 ^ 4) Then 'GB
            CalculatedSize = Math.Round((TheSize / (1024 ^ 3)), 2)
            SizeType = "GB"
        ElseIf TheSize > (1024 ^ 4) Then 'TB
            CalculatedSize = Math.Round((TheSize / (1024 ^ 4)), 2)
            SizeType = "TB"
        End If

        Dim CalculatedSizee As Decimal
        Dim TheSizee As Long = e.BytesReceived
        Dim SizeTypee As String = "B"
        If TheSizee < 1024 Then
            CalculatedSizee = TheSizee
        ElseIf TheSizee > 1024 AndAlso TheSizee < (1024 ^ 2) Then 'KB
            CalculatedSizee = Math.Round((TheSizee / 1024), 2)
            SizeTypee = "KB"
        ElseIf TheSizee > (1024 ^ 2) AndAlso TheSizee < (1024 ^ 3) Then 'MB
            CalculatedSizee = Math.Round((TheSizee / (1024 ^ 2)), 2)
            SizeTypee = "MB"
        ElseIf TheSizee > (1024 ^ 3) AndAlso TheSizee < (1024 ^ 4) Then 'GB
            CalculatedSizee = Math.Round((TheSizee / (1024 ^ 3)), 2)
            SizeTypee = "GB"
        ElseIf TheSizee > (1024 ^ 4) Then 'TB
            CalculatedSizee = Math.Round((TheSizee / (1024 ^ 4)), 2)
            SizeTypee = "TB"
        End If
        Try
            ProgressBar1.Maximum = TheSize
            ProgressBar1.Value = TheSizee
            conteo.Text = "Tamaño: " & CalculatedSizee.ToString & "  " & SizeTypee & "  " & CalculatedSize.ToString & "  " & SizeType
            If CalculatedSizee.ToString & "  " & SizeTypee = CalculatedSize.ToString & "  " & SizeType Then

                ' MessageBox.Show("Carga completada.")

            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub CargarDoc_Click(sender As Object, e As EventArgs) Handles CargarDoc.Click
        Try
            A = 1
            ProgressBar1.Value = 0.0
            conteo.Text = ""
            Me.OpenFileDialog1.ShowDialog()
            If Me.OpenFileDialog1.FileName <> "" Then
                IMAGEN = OpenFileDialog1.FileName
                Dim largo As Integer = IMAGEN.Length
                Dim imagen2 As String
                imagen2 = CStr(Microsoft.VisualBasic.Mid(RTrim(IMAGEN), largo - 2, largo))
                If imagen2 <> "gif" And imagen2 <> "BMP" And imagen2 <> "jpg" And imagen2 <> "jpeg" And imagen2 <> "JPG" And imagen2 <> "JPEG" Then
                    imagen2 = CStr(Microsoft.VisualBasic.Mid(RTrim(IMAGEN), largo - 3, largo))
                    If imagen2 <> "jpg" And imagen2 <> "jpeg" And imagen2 <> "log1" And imagen2 <> "jpeg" And imagen2 <> "JPG" And imagen2 <> "JPEG" Then MsgBox("Formato de imagen no Valido. Seleccione otra imagen") : Exit Sub
                    If imagen2 <> "log1" Then Exit Sub
                End If
                PictureBox1.Load(IMAGEN)
            End If
            COPIAFOTO()
            COPIAFOTO()
            CATALOGO()
            NombreDocumento.Text = String.Empty
        
        Catch ex As Exception
            '          PictureBox1.Image = Veraguas.My.Resources.Resources.icon_lodgin
        End Try
    End Sub
    Private Function GenerarCadena(ByVal numeroCaracteres As Integer) As String
        ' Dimensionamos un array para almacenar tanto las
        ' letras mayúsculas como minúsculas (52 letras).
        '
        Dim letras(51) As String
        ' Rellenamos el array.
        '
        Dim n As Integer
        For item As Int32 = 65 To 90
            letras(n) = Chr(item)
            letras(n + 1) = letras(n).ToLower
            n += 2
        Next
        Dim cadenaAleatoria As String = String.Empty
        ' Iniciamos el generador de números aleatorios
        '
        Dim rnd As New Random(DateTime.Now.Millisecond)
        For n = 0 To numeroCaracteres
            Dim numero As Integer = rnd.Next(0, 51)
            cadenaAleatoria &= letras(numero)
        Next
        Return cadenaAleatoria
    End Function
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
        If TextCedula.Text <> String.Empty Then
            CargarDoc.Enabled = True
        Else
            CargarDoc.Enabled = False
        End If
        CATALOGO()
        Seguimiento_Citas_Load()
        NombreDocumento.Text = String.Empty
        ProgressBar1.Refresh()
        conteo.Text = String.Empty
    End Sub
    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        lis.Dispose() 'liberamos
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load  
        Panel1.Visible = False
        'A = Me.Width
        'H = Me.Height
    End Sub
    'Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles Me.Resize
    '    ListView1.Size = New Size(Me.ClientSize.Width - (ListView1.Left + 2), ListView1.Height)
    '    Panel1.Top = ListView1.Top + ListView1.Height + 2
    '    Panel1.Size = New Size(Me.ClientSize.Width, Me.ClientSize.Height - (ListView1.Top + ListView1.Height))
    'End Sub
    Private Sub CATALOGO()
        Try
            rutacargaPersonalizada()
            Dim nombreCarpeta As String
        '  nombreCarpeta = Environment.UserName
        destinoPersonalizadoRuta = TextCedula.Text
        rutacargaPersonalizada()
        nombreCarpeta = TextCedula.Text
        Dim rutafunal As String = destinoCOPIAS
        '.Multiselect = True
        'Limpiamos
        ImageList1.Images.Clear()
        lis.Items.Clear()
        ListView1.Items.Clear()
        imagens.Image = Nothing
        Archivo = ""
        Panel1.Visible = True
        'lo seleccionado
        'leemos las otras imágenes en un solo nivel
        For Each Me.Archivo In My.Computer.FileSystem.GetFiles(rutafunal, FileIO.SearchOption.SearchTopLevelOnly, Extension)
            lis.Items.Add(Archivo)
            'Agregamos al ImageList
            ImageList1.Images.Add(Image.FromFile(Archivo))
            Dim lvitem As ListViewItem
            '  ListView1.Sort()
            '  Agregamos las imagenes al listView con el nombre respectivo
            lvitem = ListView1.Items.Add(Path.GetFileName(Archivo), ImageList1.Images.Count - 1)
            'Me.Text = "Leyendo archivos:" & Archivo
        Next
        'liberamos
        Catch ex As Exception
        ex.Message.ToUpper()
        End Try
    End Sub
    Private Sub ListView1_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
        Try
            lis.SelectedIndex = ListView1.FocusedItem.Index
            ' si el path existe ...
            If File.Exists(lis.Text) Then
                Dim Extensión As IO.FileInfo
                Extensión = My.Computer.FileSystem.GetFileInfo(Path.GetFileName(lis.Text))
                'si se trata de un ícono
                If Extensión.Extension = ".ico" Then
                    'imagens.SizeMode = PictureBoxSizeMode.CenterImage
                    imagens.Image = Image.FromFile(lis.Text)
                Else
                    'imagens.SizeMode = PictureBoxSizeMode.Zoom
                    imagens.Load(lis.Text)
                End If
            End If
        Catch ex As Exception
            ex.Message.ToUpper()
        End Try
    End Sub


    'CODIGO DE SEGUIMIENTO DE CITA

    'Public Property fechaRegistro As Integer
    Private Sub Seguimiento_Citas_Load()
        'idClient.Text = IDCLIENTE
        MOSTRAR_Datagrip()
        Conteo_Registros()
        idClient.Text = TextCodigoCliente.Text
        'DateRegistro.Text = IDCLIENTE
    End Sub
    Private Sub MOSTRAR_Datagrip()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_consulta_datos_Historial_Medico", TextCodigoCliente.Text).Tables(0)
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
            Tbl = ObjConsulta.MostraDatos("sp_consulta_datos_repetidos_Historial_Medico", TextCodigoCliente.Text).Tables(0)
            Pagos.Text = Tbl.Rows(0).Item("registros").ToString

        Catch ex As Exception

        End Try
    End Sub
    Private Sub Generador()
        Try
            Tbl = ObjConsulta.MostraDatos("sp_autoGenera_Historial_Medico").Tables(0)
            Pagos.Text = Tbl.Rows(0).Item("Conteo").ToString

        Catch ex As Exception

        End Try
    End Sub

End Class