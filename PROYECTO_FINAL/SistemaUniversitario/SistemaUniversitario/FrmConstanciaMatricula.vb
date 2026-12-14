Imports System.Data.OleDb
Imports System.Drawing.Printing

Public Class FrmConstanciaMatricula
    Private dtCursos As DataTable
    Private nombreEst As String = ""
    Private codigoEst As String = ""
    Private dniEst As String = ""
    Private carreraEst As String = ""
    Private periodoEst As String = ""
    Private estadoMat As String = ""
    Private totalCreditos As Integer = 0
    Private WithEvents docImpresion As New PrintDocument()

    Private Sub FrmConstanciaMatricula_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarPeriodos()
    End Sub

    Private Sub CargarPeriodos()
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla("SELECT IdPeriodo, NombrePeriodo FROM Periodos ORDER BY IdPeriodo DESC")
        cmbPeriodoConstancia.DataSource = dt
        cmbPeriodoConstancia.DisplayMember = "NombrePeriodo"
        cmbPeriodoConstancia.ValueMember = "IdPeriodo"
        If dt.Rows.Count > 0 Then cmbPeriodoConstancia.SelectedIndex = 0
    End Sub

    Private Sub btnBuscarConstancia_Click(sender As Object, e As EventArgs) Handles btnBuscarConstancia.Click
        BuscarConstancia()
    End Sub

    Private Sub txtBuscarConstancia_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscarConstancia.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            BuscarConstancia()
        End If
    End Sub

    Private Sub BuscarConstancia()
        Dim criterio As String = txtBuscarConstancia.Text.Trim()
        If String.IsNullOrWhiteSpace(criterio) OrElse cmbPeriodoConstancia.SelectedIndex = -1 Then
            MessageBox.Show("Ingrese el código o DNI del estudiante y seleccione un periodo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoConstancia.SelectedValue)
        Try
            Dim dtCab As DataTable = ModuleEstilos.ConsultarTabla(
                "SELECT M.IdMatricula, E.CodigoEstudiante, E.DNI, " &
                "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                "CA.NombreCarrera, P.NombrePeriodo, M.Estado " &
                "FROM ((Matriculas AS M " &
                "INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                "INNER JOIN Carreras AS CA ON E.IdCarrera = CA.IdCarrera) " &
                "INNER JOIN Periodos AS P ON M.IdPeriodo = P.IdPeriodo " &
                "WHERE (E.CodigoEstudiante = ? OR E.DNI = ?) AND M.IdPeriodo = ?",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = criterio},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = criterio},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idPeriodo}
            )

            If dtCab.Rows.Count = 0 Then
                MessageBox.Show("No se encontró matrícula para el estudiante en el periodo seleccionado.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim fila As DataRow = dtCab.Rows(0)
            Dim idMatricula As Integer = Convert.ToInt32(fila("IdMatricula"))
            codigoEst = fila("CodigoEstudiante").ToString()
            dniEst = fila("DNI").ToString()
            nombreEst = fila("Estudiante").ToString()
            carreraEst = fila("NombreCarrera").ToString()
            periodoEst = fila("NombrePeriodo").ToString()
            estadoMat = fila("Estado").ToString()

            lblEstudianteConstancia.Text = "Estudiante: " & nombreEst & " (Cód. " & codigoEst & " | DNI " & dniEst & ")"
            lblCarreraConstancia.Text = "Carrera: " & carreraEst
            lblPeriodoConstancia.Text = "Periodo: " & periodoEst
            lblEstadoConstancia.Text = "Estado de matrícula: " & estadoMat

            dtCursos = ModuleEstilos.ConsultarTabla(
                "SELECT C.CodigoCurso, C.NombreCurso, C.Ciclo, C.Creditos, D.EstadoCurso " &
                "FROM DetalleMatricula AS D INNER JOIN Cursos AS C ON D.IdCurso = C.IdCurso " &
                "WHERE D.IdMatricula = ? ORDER BY C.Ciclo, C.NombreCurso",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idMatricula}
            )
            dgvCursosConstancia.DataSource = dtCursos
            If dgvCursosConstancia.Columns.Contains("CodigoCurso") Then dgvCursosConstancia.Columns("CodigoCurso").HeaderText = "Código"
            If dgvCursosConstancia.Columns.Contains("NombreCurso") Then dgvCursosConstancia.Columns("NombreCurso").HeaderText = "Curso"
            If dgvCursosConstancia.Columns.Contains("EstadoCurso") Then dgvCursosConstancia.Columns("EstadoCurso").HeaderText = "Estado"

            totalCreditos = 0
            For Each r As DataRow In dtCursos.Rows
                totalCreditos += Convert.ToInt32(r("Creditos"))
            Next
            lblTotalCreditosConstancia.Text = "Total de créditos: " & totalCreditos.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al buscar constancia: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub docImpresion_PrintPage(sender As Object, e As PrintPageEventArgs) Handles docImpresion.PrintPage
        Dim g As Graphics = e.Graphics
        Dim y As Integer = 50
        Dim xIzq As Integer = 60
        Dim anchoUtil As Integer = e.PageBounds.Width - 120

        ' Logo y encabezado institucional
        Try
            Dim logo As Image = My.Resources.Resources.Emblema_de_escudo_con_libro_y_laureles
            g.DrawImage(logo, xIzq, y, 70, 70)
        Catch
        End Try

        g.DrawString("INSTITUCIÓN EDUCATIVA SUPERIOR TECNOLÓGICA", New Font("Segoe UI", 13, FontStyle.Bold), New SolidBrush(ModuleEstilos.ColorAzulOscuro), xIzq + 85, y + 8)
        g.DrawString("SISTEMA DE GESTIÓN ACADÉMICA", New Font("Segoe UI", 10, FontStyle.Regular), Brushes.DimGray, xIzq + 85, y + 34)
        y += 95

        g.DrawLine(New Pen(ModuleEstilos.ColorAzulPrincipal, 2), xIzq, y, xIzq + anchoUtil, y)
        y += 20

        Dim sfCentro As New StringFormat With {.Alignment = StringAlignment.Center}
        g.DrawString("CONSTANCIA DE MATRÍCULA", New Font("Segoe UI", 16, FontStyle.Bold), New SolidBrush(ModuleEstilos.ColorAzulOscuro), New RectangleF(xIzq, y, anchoUtil, 32), sfCentro)
        y += 50

        Dim fTexto As New Font("Segoe UI", 10.5F)
        Dim fBold As New Font("Segoe UI", 10.5F, FontStyle.Bold)

        g.DrawString("Se deja constancia de que el(la) estudiante:", fTexto, Brushes.Black, xIzq, y)
        y += 28
        g.DrawString("Estudiante: " & nombreEst, fBold, Brushes.Black, xIzq, y) : y += 24
        g.DrawString("Código: " & codigoEst & "     |     DNI: " & dniEst, fTexto, Brushes.Black, xIzq, y) : y += 24
        g.DrawString("Carrera: " & carreraEst, fTexto, Brushes.Black, xIzq, y) : y += 24
        g.DrawString("Periodo académico: " & periodoEst & "     |     Estado: " & estadoMat, fTexto, Brushes.Black, xIzq, y) : y += 36

        ' Tabla de cursos
        g.FillRectangle(New SolidBrush(ModuleEstilos.ColorAzulPrincipal), xIzq, y, anchoUtil, 28)
        g.DrawString("Código", fBold, Brushes.White, xIzq + 8, y + 5)
        g.DrawString("Curso", fBold, Brushes.White, xIzq + 110, y + 5)
        g.DrawString("Ciclo", fBold, Brushes.White, xIzq + 480, y + 5)
        g.DrawString("Créditos", fBold, Brushes.White, xIzq + 560, y + 5)
        y += 30

        If dtCursos IsNot Nothing Then
            For Each r As DataRow In dtCursos.Rows
                g.DrawString(r("CodigoCurso").ToString(), fTexto, Brushes.Black, xIzq + 8, y + 4)
                g.DrawString(r("NombreCurso").ToString(), fTexto, Brushes.Black, xIzq + 110, y + 4)
                g.DrawString(r("Ciclo").ToString(), fTexto, Brushes.Black, xIzq + 490, y + 4)
                g.DrawString(r("Creditos").ToString(), fTexto, Brushes.Black, xIzq + 580, y + 4)
                g.DrawLine(Pens.LightGray, xIzq, y + 26, xIzq + anchoUtil, y + 26)
                y += 28
            Next
        End If

        y += 18
        g.DrawString("Total de créditos matriculados: " & totalCreditos.ToString(), fBold, New SolidBrush(ModuleEstilos.ColorAzulOscuro), xIzq, y)
        y += 60

        g.DrawString("Lima, " & DateTime.Now.ToString("dd 'de' MMMM 'de' yyyy"), fTexto, Brushes.Black, xIzq, y)
        y += 80

        g.DrawLine(Pens.Black, xIzq + 220, y, xIzq + 480, y)
        g.DrawString("Secretaría Académica", fBold, Brushes.Black, New RectangleF(xIzq + 220, y + 6, 260, 24), sfCentro)
    End Sub

    Private Function ValidarConstanciaCargada() As Boolean
        If dtCursos Is Nothing OrElse String.IsNullOrWhiteSpace(nombreEst) Then
            MessageBox.Show("Primero busque una matrícula válida.", "Constancia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub btnVistaPrevia_Click(sender As Object, e As EventArgs) Handles btnVistaPrevia.Click
        If Not ValidarConstanciaCargada() Then Return
        Using dlg As New PrintPreviewDialog()
            dlg.Document = docImpresion
            dlg.WindowState = FormWindowState.Maximized
            dlg.ShowDialog()
        End Using
    End Sub

    Private Sub btnImprimir_Click(sender As Object, e As EventArgs) Handles btnImprimir.Click
        If Not ValidarConstanciaCargada() Then Return
        Using dlg As New PrintDialog()
            dlg.Document = docImpresion
            If dlg.ShowDialog() = DialogResult.OK Then
                docImpresion.Print()
            End If
        End Using
    End Sub

    Private Sub btnExportarPDF_Click(sender As Object, e As EventArgs) Handles btnExportarPDF.Click
        If Not ValidarConstanciaCargada() Then Return
        Using sfd As New SaveFileDialog()
            sfd.Filter = "Archivo PDF (*.pdf)|*.pdf"
            sfd.FileName = "Constancia_" & codigoEst & "_" & periodoEst & ".pdf"
            If sfd.ShowDialog() = DialogResult.OK Then
                docImpresion.PrinterSettings.PrinterName = "Microsoft Print to PDF"
                docImpresion.PrinterSettings.PrintToFile = True
                docImpresion.PrinterSettings.PrintFileName = sfd.FileName
                docImpresion.Print()
                MessageBox.Show("Constancia exportada a PDF correctamente.", "Exportar PDF", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    Private Sub btnCerrarConstancia_Click(sender As Object, e As EventArgs) Handles btnCerrarConstancia.Click
        Me.Close()
    End Sub

End Class
