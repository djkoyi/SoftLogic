Imports System.Data.SqlClient
Imports System.Net
Public Class imprimir_Informe
    Private Sub imprimir_Informe_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try

            Cn.Open()
            Dim rpt As Informe = New Informe

            Dim buscar_expendiente As String = "exec SP_IMPRIMIR_DATOS_PACIENTE'" & ClienteGLOBAL & "'"
            Dim adapter As New SqlDataAdapter(buscar_expendiente, Cn)

            Dim buscar_expendiente_2 As String = "exec sp_consulta_datos_Medicamento'" & ClienteGLOBAL & "'"
            Dim adapter_2 As New SqlDataAdapter(buscar_expendiente_2, Cn)

            Dim buscar_expendiente_3 As String = "exec sp_consulta_datos_cobros'" & ClienteGLOBAL & "'"
            Dim adapter_3 As New SqlDataAdapter(buscar_expendiente_3, Cn)


            Dim Ds As INFORMES = New INFORMES

            adapter.Fill(Ds, "SP_IMPRIMIR_DATOS_PACIENTE")
            adapter_2.Fill(Ds, "sp_consulta_datos_Medicamento")
            adapter_3.Fill(Ds, "sp_consulta_datos_cobros")

            Ds.Tables(0).Columns.Add("fotojpg", GetType(System.Byte()))
        For Each row As DataRow In Ds.Tables(0).Rows
            Dim webClient = New WebClient
            Dim imageBytes() As Byte = webClient.DownloadData(row("RutaFOTO").ToString)
            row("fotojpg") = imageBytes
        Next


        rpt.SetDataSource(Ds)
        Dim miReporte As New Informe
        miReporte.SetDataSource(Ds)
        'enviar a imprimir
        'miReporte.PrintOptions.PrinterName = "\\NetworkName\PrinterName"
        'miReporte.PrintToPrinter(False, 0, 1, 1)
        CrystalReportViewer1.ReportSource = miReporte
            Cn.Close()

        Catch ex As Exception
            MessageBox.Show("No hay Datos en el sistema.", "advertencia", MessageBoxButtons.OK)
        End Try
    End Sub
End Class