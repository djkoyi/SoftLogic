Imports System.Data.SqlClient

Public Class FrmDiente

    Public Property Cliente As Integer
    Public Property NumNumeroPaciente As Integer
    Public Property Dientes As Integer
    Private mdtDiente As New DataTable

    Dim colorSeleccionado As Brush
    Private Plantilla As New List(Of PiezaDental)
    Private mdtDientes As New DataTable
    Private conversion As New TextBox

    Private total As New TextBox
    Private zona As New TextBox
    Private rojo As New TextBox
    Private verde As New TextBox
    Private azul As New TextBox

    Private total1 As New TextBox
    Private zona1 As New TextBox
    Private rojo1 As New TextBox
    Private verde1 As New TextBox
    Private azul1 As New TextBox

    Private total2 As New TextBox
    Private zona2 As New TextBox
    Private rojo2 As New TextBox
    Private verde2 As New TextBox
    Private azul2 As New TextBox

    Private total3 As New TextBox
    Private zona3 As New TextBox
    Private rojo3 As New TextBox
    Private verde3 As New TextBox
    Private azul3 As New TextBox

    Private total4 As New TextBox
    Private zona4 As New TextBox
    Private rojo4 As New TextBox
    Private verde4 As New TextBox
    Private azul4 As New TextBox
    ' Private conversion As New TextBox
    Enum PartesPiezaDental
        Superior
        Inferior
        Derecha
        Izquierda
        Centro
        Desconocida
        ColoreaParte
    End Enum

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        For Each p As PiezaDental In Plantilla
            p.Dibuja(e.Graphics)
        Next
    End Sub
    Private Sub FrmDiente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Plantilla = New List(Of PiezaDental) From {
               New PiezaDental(10, 10, 100, 100, Dientes)
           }
            Ndiente.Text = Dientes
            Dim cmd As New SqlCommand(" SELECT DIENTE FROM DIENTE as a left join plantilla_dental as b On a.DIENTE = b.total WHERE CLIENTE='" & ClienteGLOBAL & "'and  b.NUMEROdi like '" & Dientes & "'", cn)
            Dim da As New SqlDataAdapter
            da.SelectCommand = cmd
            Dim dt As New DataTable
            da.Fill(dt)
            conversion.Text = dt.Rows(0).Item("DIENTE")
            TextBox1.Text = conversion.Text

            'Dim cmd2 As New SqlCommand(" SELECT DIENTE FROM DIENTE as a left join plantilla_dental as b On a.DIENTE = b.total where b.NUMEROdi like '" & Dientes & "%'", cn)
            Dim cmd2 As New SqlCommand("SELECT b.NUMERODI,a.ZONA,a.ROJO,a.VERDE,a.AZUL FROM DIENTE as a left join plantilla_dental as b On a.DIENTE = b.total WHERE CLIENTE='" & ClienteGLOBAL & "'and total like '" & conversion.Text & "'", cn)
            Dim da2 As New SqlDataAdapter
            da2.SelectCommand = cmd2
            Dim dt2 As New DataTable
            da2.Fill(dt2)

            zona.Text = dt2.Rows(0).Item("ZONA")
            rojo.Text = dt2.Rows(0).Item("ROJO")
            verde.Text = dt2.Rows(0).Item("VERDE")
            azul.Text = dt2.Rows(0).Item("AZUL")

            zona1.Text = dt2.Rows(1).Item("ZONA")
            rojo1.Text = dt2.Rows(1).Item("ROJO")
            verde1.Text = dt2.Rows(1).Item("VERDE")
            azul1.Text = dt2.Rows(1).Item("AZUL")

            zona2.Text = dt2.Rows(2).Item("ZONA")
            rojo2.Text = dt2.Rows(2).Item("ROJO")
            verde2.Text = dt2.Rows(2).Item("VERDE")
            azul2.Text = dt2.Rows(2).Item("AZUL")

            zona3.Text = dt2.Rows(3).Item("ZONA")
            rojo3.Text = dt2.Rows(3).Item("ROJO")
            verde3.Text = dt2.Rows(3).Item("VERDE")
            azul3.Text = dt2.Rows(3).Item("AZUL")

            zona4.Text = dt2.Rows(4).Item("ZONA")
            rojo4.Text = dt2.Rows(4).Item("ROJO")
            verde4.Text = dt2.Rows(4).Item("VERDE")
            azul4.Text = dt2.Rows(4).Item("AZUL")

            Dim lDiente0 As PiezaDental = Plantilla(0)
            Dim lColor As Color = Color.FromArgb(rojo.Text, verde.Text, azul.Text)
            Dim lBrush As Brush = New SolidBrush(lColor)
            lDiente0.ColoreaParte(lBrush, zona.Text)

            Dim lDiente1 As PiezaDental = Plantilla(0)
            Dim lColor1 As Color = Color.FromArgb(rojo1.Text, verde1.Text, azul1.Text)
            Dim lBrush1 As Brush = New SolidBrush(lColor1)
            lDiente1.ColoreaParte(lBrush1, zona1.Text)

            Dim lDiente2 As PiezaDental = Plantilla(0)
            Dim lColor2 As Color = Color.FromArgb(rojo2.Text, verde2.Text, azul2.Text)
            Dim lBrush2 As Brush = New SolidBrush(lColor2)
            lDiente2.ColoreaParte(lBrush2, zona2.Text)

            Dim lDiente3 As PiezaDental = Plantilla(0)
            Dim lColor3 As Color = Color.FromArgb(rojo3.Text, verde3.Text, azul3.Text)
            Dim lBrush3 As Brush = New SolidBrush(lColor3)
            lDiente3.ColoreaParte(lBrush3, zona3.Text)

            Dim lDiente4 As PiezaDental = Plantilla(0)
            Dim lColor4 As Color = Color.FromArgb(rojo4.Text, verde4.Text, azul4.Text)
            Dim lBrush4 As Brush = New SolidBrush(lColor4)
            lDiente4.ColoreaParte(lBrush4, zona4.Text)

        Catch ex As Exception
        End Try
    End Sub

    Private Sub ActChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActChange.Click
        ColorSelector.Color = ColorDisplay.BackColor
        If (ColorSelector.ShowDialog() = Windows.Forms.DialogResult.OK) Then
            ColorDisplay.BackColor = ColorSelector.Color
            R.Text = ColorSelector.Color.R
            G.Text = ColorSelector.Color.G
            B.Text = ColorSelector.Color.B
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ColorSelector.Color = Color.White
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ColorSelector.Color = Color.Red
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ColorSelector.Color = Color.Yellow
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ColorSelector.Color = Color.Brown
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        ColorSelector.Color = Color.Green
    End Sub

    Private Sub Panel1_MouseDown(sender As Object, e As MouseEventArgs) Handles Panel1.MouseDown
        For Each p As PiezaDental In Plantilla
            Dim ppd As PartesPiezaDental = p.DetectaPartePiezaDental(e.Location)

            If ppd = PartesPiezaDental.Desconocida Then
                Continue For
            End If

            Dim br As Brush = If(e.Button = Windows.Forms.MouseButtons.Left, New System.Drawing.SolidBrush(ColorSelector.Color), New System.Drawing.SolidBrush(ColorSelector.Color))
            p.ColoreaParte(br, ppd)
            Panel1.Refresh()
            If ppd = PartesPiezaDental.Superior Then
                ColorDisplay.BackColor = ColorSelector.Color
                PAR.Text = ColorSelector.Color.R
                PAG.Text = ColorSelector.Color.G
                PAB.Text = ColorSelector.Color.B
                PictureBox1.BackColor = ColorSelector.Color
                Dim CMD As New SqlCommand(" UPDATE DIENTE SET  ROJO='" & PAR.Text & "',verde='" & PAG.Text & "',azul='" & PAB.Text & "' WHERE CLIENTE='" & ClienteGLOBAL & "'and  DIENTE='" & conversion.Text & "'and ZONA='" & 0 & "' ", cn)
                cn.Open()
                CMD.ExecuteNonQuery()
                cn.Close()
            End If
            If ppd = PartesPiezaDental.Inferior Then
                ColorDisplay.BackColor = ColorSelector.Color
                PIR.Text = ColorSelector.Color.R
                PIG.Text = ColorSelector.Color.G
                PIB.Text = ColorSelector.Color.B
                PictureBox4.BackColor = ColorSelector.Color
                Dim CMD As New SqlCommand(" UPDATE DIENTE SET  ROJO='" & PIR.Text & "',verde='" & PIG.Text & "',azul='" & PIB.Text & "' WHERE CLIENTE='" & ClienteGLOBAL & "'and  DIENTE='" & conversion.Text & "'and ZONA='" & 1 & "' ", cn)
                cn.Open()
                CMD.ExecuteNonQuery()
                cn.Close()
            End If
            If ppd = PartesPiezaDental.Izquierda Then
                ColorDisplay.BackColor = ColorSelector.Color
                PIZR.Text = ColorSelector.Color.R
                PIZG.Text = ColorSelector.Color.G
                PIZB.Text = ColorSelector.Color.B
                PictureBox2.BackColor = ColorSelector.Color
                Dim CMD As New SqlCommand(" UPDATE DIENTE SET  ROJO='" & PIZR.Text & "',verde='" & PIZG.Text & "',azul='" & PIZB.Text & "' WHERE CLIENTE='" & ClienteGLOBAL & "'and  DIENTE='" & conversion.Text & "'and ZONA='" & 3 & "' ", cn)
                cn.Open()
                CMD.ExecuteNonQuery()
                cn.Close()
            End If
            If ppd = PartesPiezaDental.Derecha Then
                ColorDisplay.BackColor = ColorSelector.Color
                PDR.Text = ColorSelector.Color.R
                PDG.Text = ColorSelector.Color.G
                PDB.Text = ColorSelector.Color.B
                PictureBox5.BackColor = ColorSelector.Color
                Dim CMD As New SqlCommand(" UPDATE DIENTE SET  ROJO='" & PDR.Text & "',verde='" & PDG.Text & "',azul='" & PDB.Text & "' WHERE CLIENTE='" & ClienteGLOBAL & "'and  DIENTE='" & conversion.Text & "'and ZONA='" & 2 & "' ", cn)
                cn.Open()
                CMD.ExecuteNonQuery()
                cn.Close()
            End If
            If ppd = PartesPiezaDental.Centro Then
                ColorDisplay.BackColor = ColorSelector.Color
                PCR.Text = ColorSelector.Color.R
                PCG.Text = ColorSelector.Color.G
                PCB.Text = ColorSelector.Color.B
                PictureBox3.BackColor = ColorSelector.Color
                Dim CMD As New SqlCommand(" UPDATE DIENTE SET  ROJO='" & PCR.Text & "',verde='" & PCG.Text & "',azul='" & PCB.Text & "' WHERE CLIENTE='" & ClienteGLOBAL & "'and  DIENTE='" & conversion.Text & "'and ZONA='" & 4 & "' ", cn)
                cn.Open()
                CMD.ExecuteNonQuery()
                cn.Close()
            End If

            Invalidate(p.RectPartePiezaDental(ppd))
            Exit For
        Next
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        ColorSelector.Color = Color.Black
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        ColorSelector.Color = Color.Blue
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        ColorSelector.Color = Color.White
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ColorSelector.Color = Color.Gray
    End Sub
End Class