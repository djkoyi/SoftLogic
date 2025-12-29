Imports System.Data
Imports System.Data.SqlClient
Imports Clinica.PiezaDental
Imports System.Net
Public Class FrmPlantilla
    Public Property ClienteDi As Integer
    Public Property cedula As String
    Private Plantilla As New List(Of PiezaDental)
    Private mdtDientes As New DataTable
    Dim ObjConsulta As New claseNegocio() ' Hacemos referencia al proyecto Business 
    Dim Tbl As DataTable
    Dim WithEvents CLIENTE As New WebClient
    Dim temp As Long
    Private Sub FrmInicial_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        NumeroPaciente.Text = ClienteDi
        Tbl = ObjConsulta.MostraDatos("sp_Consulta_Nombre_Clientes", Me.NumeroPaciente.Text.Trim).Tables(0)
        NomPaciente.Text = Convert.ToString(Tbl.Rows(0).Item("Usuario").ToString())
        DIBUJO()
        BarEditItem3.EditValue = LocalAlmacen
    End Sub

    Public Sub DIBUJO()
        Try
            Dim lsQuery As String = "SELECT * FROM plantilla_dental ORDER BY NUMEROdi"
            ' Coargamos la plantilla dental.
            Using loConexion As New SqlConnection(nett)
                loConexion.Open()
                Using loComando As New SqlCommand(lsQuery, loConexion)
                    Dim PiezaDental As PiezaDental = Nothing
                    Using loDataReader As SqlDataReader = loComando.ExecuteReader()
                        Do While loDataReader.Read()
                            PiezaDental = New PiezaDental(CInt(loDataReader.Item("X")), CInt(loDataReader.Item("Y")), CInt(loDataReader.Item("CX")), CInt(loDataReader.Item("CY")), CInt(loDataReader.Item("NUMEROdi")))
                            Plantilla.Add(PiezaDental)
                        Loop
                    End Using
                End Using
            End Using
            'Cargamos los colores de la plantilla
            ColoreaPlantilla()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub
    Public Sub ColoreaPlantilla()
        mdtDientes.Clear()
        Try
            Dim lsQuery As String = "Select b.total ,a.ZONA,a.ROJO,a.VERDE,a.AZUL From DIENTE As a Left Join plantilla_dental as b On a.DIENTE = b.total WHERE cliente=@Cliente ORDER BY diente ASC"

            Using loConexion As New SqlConnection(nett)
                Using loComando As New SqlCommand(lsQuery, loConexion)
                    loComando.Parameters.Add(New SqlParameter("@Cliente", NumeroPaciente.Text))
                    Using loDataAdapter As New SqlDataAdapter(loComando)
                        loDataAdapter.Fill(mdtDientes)
                    End Using
                End Using
            End Using
            For Each Diente As DataRow In mdtDientes.Rows
                ColoreaZona(CInt(Diente("total")) - 1, CInt(Diente("zona")), CInt(Diente("rojo")), CInt(Diente("verde")), CInt(Diente("azul")))
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, "", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
        Me.DoubleBuffered = True
    End Sub
    Public Sub ColoreaZona(ByVal viDiente As Integer, ByVal viZona As Integer, ByVal viRojo As Integer, ByVal viVerde As Integer, ByVal viAzul As Integer)
        Dim lDiente As PiezaDental = Plantilla(viDiente)
        Dim lColor As Color = Color.FromArgb(viRojo, viVerde, viAzul)
        Dim lBrush As Brush = New SolidBrush(lColor)
        lDiente.ColoreaParte(lBrush, viZona)
    End Sub
    Private Sub FrmPlantilla_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs) Handles MyBase.Paint
        'For Each PiezaDental As PiezaDental In Plantilla
        '    PiezaDental.Dibuja(e.Graphics)
        'Next
    End Sub
    ' Detecta la pieza dental donde ocurre el mouse down.
    Private Sub FrmPlantilla_MouseDown(sender As System.Object, e As System.Windows.Forms.MouseEventArgs) Handles Panel1.MouseDown

        If e.Button = Windows.Forms.MouseButtons.Right Then
            Me.Close()
        Else
            Dim liNumPiezaDental As Integer = 0
            For Each PiezaDental As PiezaDental In Plantilla
                Dim ppd As PartesPiezaDental = PiezaDental.DetectaPartePiezaDental(e.Location)
                If ppd = PartesPiezaDental.Desconocida Then
                    Continue For
                Else
                    liNumPiezaDental = PiezaDental.numero
                End If
                Exit For
            Next
            If liNumPiezaDental = 0 Then
                MessageBox.Show("Hay que hacer clic sobre algún diente")
                Return
            End If
            Dim Resultado As DialogResult
            Using loForm As New FrmDiente
                loForm.Cliente = Me.ClienteDi
                loForm.Dientes = liNumPiezaDental
                loForm.NumNumeroPaciente = NumeroPaciente.Text
                loForm.ShowDialog()
                ColoreaPlantilla()
                Panel1.Refresh()
                Resultado = loForm.DialogResult
            End Using
            If Resultado = Windows.Forms.DialogResult.OK Then
                Me.Close()
            End If
        End If
    End Sub
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        For Each PiezaDental As PiezaDental In Plantilla
            PiezaDental.Dibuja(e.Graphics)
        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.ItemClick
        'SF1.ShowDialog()
        Dim bm As Bitmap = GetFormImage()
        bm.Save(LocalAlmacen & "CAPTURA.JPG")
        PictureBox1.Load(LocalAlmacen + "\" + "CAPTURA.JPG")

        COPIAFOTO()
        COPIAFOTO()
        COPIAFOTO()
        grabarFto()

        MsgBox("Se ha Guardado Correctamente!")
        Button2.Enabled = False
    End Sub
    Private Sub grabarFto()
        ObjConsulta.AgregarDatos("SP_GUARDAR_foto", ClienteDi, Me.F_REG.Value, Label55.Text)
    End Sub

    Private Declare Auto Function BitBlt Lib "gdi32.dll" (ByVal _
        hdcDest As IntPtr, ByVal nXDest As Integer, ByVal _
        nYDest As Integer, ByVal nWidth As Integer, ByVal _
        nHeight As Integer, ByVal hdcSrc As IntPtr, ByVal nXSrc _
        As Integer, ByVal nYSrc As Integer, ByVal dwRop As  _
        System.Int32) As Boolean
    Private Const SRCCOPY As Integer = &HCC0020
    Private Function GetFormImage() As Bitmap
        ' Get this form's Graphics object.
        Dim CALCO_gr As Graphics = Panel1.CreateGraphics

        ' Make a Bitmap to hold the image.
        Dim bm As New Bitmap(Panel1.ClientSize.Width,
            Panel1.ClientSize.Height, CALCO_gr)
        Dim bm_gr As Graphics = Graphics.FromImage(bm)
        Dim bm_hdc As IntPtr = bm_gr.GetHdc

        ' Get the form's hDC. We must do this after 
        ' creating the new Bitmap, which uses CALCO_gr.
        Dim CALCO_hdc As IntPtr = CALCO_gr.GetHdc

        ' BitBlt the form's image onto the Bitmap.
        BitBlt(bm_hdc, 0, 0, Panel1.ClientSize.Width,
            Panel1.ClientSize.Height,
            CALCO_hdc, 0, 0, SRCCOPY)
        CALCO_gr.ReleaseHdc(CALCO_hdc)
        bm_gr.ReleaseHdc(bm_hdc)

        ' Return the result.
        Return bm
    End Function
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
    Private Sub COPIAFOTO()
        Dim nombreCarpeta As String
        '  nombreCarpeta = Environment.UserName
        destinoPersonalizadoRuta = cedula
        rutacargaPersonalizada()
        nombreCarpeta = cedula

        Try
            Dim exists As Boolean

            If exists = System.IO.Directory.Exists(destinoPER & nombreCarpeta) Then
                Try
                    System.IO.Directory.CreateDirectory(destinoPER)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
                Dim nombreOriginal As String = System.IO.Path.GetFileName(PictureBox1.ImageLocation)
                Dim fecha As String = Date.Today()
                fecha = fecha.Replace("/", "_")
                Dim aleatorio = (GenerarCadena(50)).Trim

                '  Dim aleatorio As Integer = CInt(Int((999999 * Rnd()) + 1))
                ' Dim aleatorios As Integer = CInt(Int((999999 * Rnd(3)) + 2))

                Dim nombreFinal As String = aleatorio & ".jpg" 'nombreOriginal
                Dim rutafinal As String = destinoPER + nombreFinal
                CLIENTE.DownloadFileAsync(New Uri(PictureBox1.ImageLocation), rutafinal) ' ASINCRONICO. SE COMPORTA COMO UN THREAD. NO SE BLOQUEA.
                '   System.IO.File.Copy(DOCUMENTO, rutafinal)
                Label55.Text = rutafinal

            Else
                Try
                    System.IO.Directory.CreateDirectory(destinoPER)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try

                Dim nombreOriginal As String = System.IO.Path.GetFileName(PictureBox1.ImageLocation)
                Dim fecha As String = Date.Today()
                fecha = fecha.Replace("/", "_")
                Dim aleatorio As Integer = CInt(Int((999999 * Rnd()) + 1))
                Dim nombreFinal As String = aleatorio & "_" & fecha & ".jpg" 'nombreOriginal
                Dim rutafinal As String = destinoPER + nombreFinal
                CLIENTE.DownloadFileAsync(New Uri(PictureBox1.ImageLocation), rutafinal) ' ASINCRONICO. SE COMPORTA COMO UN THREAD. NO SE BLOQUEA.
                '   System.IO.File.Copy(DOCUMENTO, rutafinal)
                Label55.Text = rutafinal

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
        'Try
        '    ProgressBar1.Maximum = TheSize
        '    ProgressBar1.Value = TheSizee
        '    conteo.Text = "Tamaño: " & CalculatedSizee.ToString & "  " & SizeTypee & "  " & CalculatedSize.ToString & "  " & SizeType
        '    If CalculatedSizee.ToString & "  " & SizeTypee = CalculatedSize.ToString & "  " & SizeType Then
        '        Button3.Enabled = True
        '        ' MessageBox.Show("Carga completada.")

        '    End If
        'Catch ex As Exception
        'End Try
    End Sub

    Private Sub Regresar_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles Regresar.ItemClick
        Me.Close()

    End Sub

    Private Sub RibbonControl1_Click(sender As Object, e As EventArgs) Handles RibbonControl1.Click

    End Sub
End Class
