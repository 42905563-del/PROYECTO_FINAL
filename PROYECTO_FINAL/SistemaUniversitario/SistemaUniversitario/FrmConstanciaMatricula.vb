Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Diagnostics
Imports System.Drawing.Printing
Imports System.IO

Public Class FrmConstanciaMatricula

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CriterioInicial As String = String.Empty

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property IdPeriodoInicial As Integer = 0

    Private dtCursos As DataTable
    Private idMatriculaActual As Integer = 0
    Private nombreEst As String = ""
    Private codigoEst As String = ""
    Private dniEst As String = ""
    Private carreraEst As String = ""
    Private periodoEst As String = ""
    Private estadoMat As String = ""
    Private fechaMat As DateTime = DateTime.Now
    Private totalPagar As Decimal = 0D
    Private totalCreditos As Integer = 0
    Private WithEvents docImpresion As New PrintDocument()
    Private cmbTipoConstancia As Guna.UI2.WinForms.Guna2ComboBox
    Private btnLimpiarConstancia As Guna.UI2.WinForms.Guna2Button
    Private numeroConstanciaActual As String = String.Empty

    Private Sub FrmConstanciaMatricula_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not PermisosService.ValidarAccesoFormulario(ModuloSistema.ConstanciaMatricula, "Constancia de Matrícula") Then
            Me.Close()
            Return
        End If

        CargarPeriodos()
        AgregarControlesTipoYLimpiar()

        If PermisosService.EsEstudiante() Then
            If SesionService.IdEstudianteVinculado > 0 Then
                Dim dtEst As DataTable = RepositorioGenerico.ConsultarTabla(
                    "SELECT CodigoEstudiante FROM Estudiantes WHERE IdEstudiante = ?",
                    New OleDbParameter("@p1", OleDbType.Integer) With {.Value = SesionService.IdEstudianteVinculado}
                )
                If dtEst.Rows.Count > 0 Then
                    txtBuscarConstancia.Text = dtEst.Rows(0)("CodigoEstudiante").ToString()
                    txtBuscarConstancia.ReadOnly = True
                    BuscarConstancia()
                End If
            Else
                txtBuscarConstancia.ReadOnly = True
                btnBuscarConstancia.Enabled = False
                MessageBox.Show("Su usuario no está vinculado a una ficha de estudiante.", "Constancia de matrícula", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        ElseIf Not String.IsNullOrWhiteSpace(CriterioInicial) Then
            txtBuscarConstancia.Text = CriterioInicial
            If IdPeriodoInicial > 0 Then
                cmbPeriodoConstancia.SelectedValue = IdPeriodoInicial
            End If
            BuscarConstancia()
        End If
    End Sub

    Private Sub CargarPeriodos()
        Try
            Dim dt As DataTable = RepositorioGenerico.ConsultarTabla("SELECT IdPeriodo, NombrePeriodo FROM Periodos ORDER BY IdPeriodo DESC")
            cmbPeriodoConstancia.DataSource = dt
            cmbPeriodoConstancia.DisplayMember = "NombrePeriodo"
            cmbPeriodoConstancia.ValueMember = "IdPeriodo"
            If dt.Rows.Count > 0 Then cmbPeriodoConstancia.SelectedIndex = 0
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmConstanciaMatricula.CargarPeriodos", "No se pudieron cargar los periodos.", ex)
        End Try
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
            Dim sql As String =
                "SELECT M.IdMatricula, M.IdEstudiante, M.FechaMatricula, M.TotalPagar, E.CodigoEstudiante, E.DNI, " &
                "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                "CA.NombreCarrera, P.NombrePeriodo, M.Estado " &
                "FROM ((Matriculas AS M " &
                "INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                "INNER JOIN Carreras AS CA ON E.IdCarrera = CA.IdCarrera) " &
                "INNER JOIN Periodos AS P ON M.IdPeriodo = P.IdPeriodo " &
                "WHERE (E.CodigoEstudiante = ? OR E.DNI = ?) AND M.IdPeriodo = ? AND M.Estado <> 'Anulada'"

            Dim dtCab As DataTable = RepositorioGenerico.ConsultarTabla(
                sql,
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = criterio},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = criterio},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idPeriodo}
            )

            If dtCab.Rows.Count = 0 Then
                MessageBox.Show("No se encontró matrícula para el estudiante en el periodo seleccionado.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim fila As DataRow = dtCab.Rows(0)
            If PermisosService.EsEstudiante() AndAlso SesionService.IdEstudianteVinculado > 0 AndAlso
               Convert.ToInt32(fila("IdEstudiante")) <> SesionService.IdEstudianteVinculado Then
                MessageBox.Show("Solo puede consultar su propia constancia de matrícula.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            idMatriculaActual = Convert.ToInt32(fila("IdMatricula"))
            codigoEst = fila("CodigoEstudiante").ToString()
            dniEst = fila("DNI").ToString()
            nombreEst = fila("Estudiante").ToString()
            carreraEst = fila("NombreCarrera").ToString()
            periodoEst = fila("NombrePeriodo").ToString()
            estadoMat = fila("Estado").ToString()
            fechaMat = If(IsDBNull(fila("FechaMatricula")), DateTime.Now, Convert.ToDateTime(fila("FechaMatricula")))
            totalPagar = If(IsDBNull(fila("TotalPagar")), 0D, Convert.ToDecimal(fila("TotalPagar")))

            lblEstudianteConstancia.Text = $"Estudiante: {nombreEst} (Cód. {codigoEst} | DNI {dniEst})"
            lblCarreraConstancia.Text = "Carrera: " & carreraEst
            lblPeriodoConstancia.Text = $"Periodo: {periodoEst}   |   Matrícula N° {idMatriculaActual}"
            lblEstadoConstancia.Text = $"Estado: {estadoMat}   |   Total a pagar: S/ {totalPagar:N2}"

            dtCursos = RepositorioGenerico.ConsultarTabla(
                "SELECT C.CodigoCurso, C.NombreCurso, C.Ciclo, C.Creditos, D.EstadoCurso " &
                "FROM DetalleMatricula AS D INNER JOIN Cursos AS C ON D.IdCurso = C.IdCurso " &
                "WHERE D.IdMatricula = ? ORDER BY C.Ciclo, C.NombreCurso",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idMatriculaActual}
            )
            dgvCursosConstancia.DataSource = dtCursos
            If dgvCursosConstancia.Columns.Contains("CodigoCurso") Then dgvCursosConstancia.Columns("CodigoCurso").HeaderText = "Código"
            If dgvCursosConstancia.Columns.Contains("NombreCurso") Then dgvCursosConstancia.Columns("NombreCurso").HeaderText = "Curso"
            If dgvCursosConstancia.Columns.Contains("Creditos") Then dgvCursosConstancia.Columns("Creditos").HeaderText = "Créditos"
            If dgvCursosConstancia.Columns.Contains("EstadoCurso") Then dgvCursosConstancia.Columns("EstadoCurso").HeaderText = "Estado"

            totalCreditos = 0
            For Each r As DataRow In dtCursos.Rows
                totalCreditos += Convert.ToInt32(r("Creditos"))
            Next
            lblTotalCreditosConstancia.Text = $"Total de créditos: {totalCreditos}   |   Total a pagar: S/ {totalPagar:N2}"
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmConstanciaMatricula.BuscarConstancia", "No se pudo consultar la constancia de matrícula.", ex)
        End Try
    End Sub

    Private Sub docImpresion_PrintPage(sender As Object, e As PrintPageEventArgs) Handles docImpresion.PrintPage
        Dim g As Graphics = e.Graphics
        Dim y As Integer = 50
        Dim xIzq As Integer = 60
        Dim anchoUtil As Integer = e.PageBounds.Width - 120

        Try
            Dim logo As Image = My.Resources.Resources.Emblema_de_escudo_con_libro_y_laureles
            g.DrawImage(logo, xIzq, y, 70, 70)
        Catch
        End Try

        g.DrawString("INSTITUCIÓN EDUCATIVA SUPERIOR TECNOLÓGICA", New Font("Segoe UI", 13, FontStyle.Bold), New SolidBrush(ModuleEstilos.ColorAzulOscuro), xIzq + 85, y + 8)
        g.DrawString("SISTEMA ACADÉMICO  |  Gestión, conocimiento, mejores futuros", New Font("Segoe UI", 10, FontStyle.Regular), Brushes.DimGray, xIzq + 85, y + 34)
        y += 95

        g.DrawLine(New Pen(ModuleEstilos.ColorAzulPrincipal, 2), xIzq, y, xIzq + anchoUtil, y)
        y += 20

        Dim sfCentro As New StringFormat With {.Alignment = StringAlignment.Center}
        g.DrawString("CONSTANCIA DE MATRÍCULA N° " & idMatriculaActual.ToString(), New Font("Segoe UI", 16, FontStyle.Bold), New SolidBrush(ModuleEstilos.ColorAzulOscuro), New RectangleF(xIzq, y, anchoUtil, 32), sfCentro)
        y += 50

        Dim fTexto As New Font("Segoe UI", 10.5F)
        Dim fBold As New Font("Segoe UI", 10.5F, FontStyle.Bold)

        g.DrawString("Se deja constancia de que el(la) estudiante:", fTexto, Brushes.Black, xIzq, y)
        y += 28
        g.DrawString("Estudiante: " & nombreEst, fBold, Brushes.Black, xIzq, y) : y += 24
        g.DrawString("Código: " & codigoEst & "     |     DNI: " & dniEst, fTexto, Brushes.Black, xIzq, y) : y += 24
        g.DrawString("Carrera: " & carreraEst, fTexto, Brushes.Black, xIzq, y) : y += 24
        g.DrawString($"Periodo académico: {periodoEst}     |     Estado: {estadoMat}     |     Fecha: {fechaMat:dd/MM/yyyy}", fTexto, Brushes.Black, xIzq, y) : y += 36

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
        g.DrawString($"Total de créditos matriculados: {totalCreditos}     |     Total a pagar: S/ {totalPagar:N2}", fBold, New SolidBrush(ModuleEstilos.ColorAzulOscuro), xIzq, y)
        y += 55

        g.DrawString("Lima, " & DateTime.Now.ToString("dd 'de' MMMM 'de' yyyy"), fTexto, Brushes.Black, xIzq, y)
        y += 75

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
        GenerarNumeroConstancia()
        Try
            Using dlg As New PrintPreviewDialog()
                dlg.Document = docImpresion
                dlg.WindowState = FormWindowState.Maximized
                dlg.ShowDialog(Me)
            End Using
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmConstanciaMatricula.VistaPrevia", "No se pudo abrir la vista previa de impresión. Verifique que exista una impresora configurada.", ex)
        End Try
    End Sub

    Private Sub btnImprimir_Click(sender As Object, e As EventArgs) Handles btnImprimir.Click
        If Not ValidarConstanciaCargada() Then Return
        GenerarNumeroConstancia()
        Try
            If PrinterSettings.InstalledPrinters.Count = 0 Then
                MessageBox.Show("No hay impresoras instaladas o disponibles en el equipo.", "Impresora no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Using dlg As New PrintDialog()
                dlg.Document = docImpresion
                dlg.AllowSomePages = False
                Dim r As DialogResult = dlg.ShowDialog(Me)
                If r = DialogResult.OK Then
                    docImpresion.Print()
                    RegistrarEmisionConstancia("Impresión directa")
                    MessageBox.Show($"Constancia {numeroConstanciaActual} enviada a la impresora correctamente.", "Impresión completada", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("La impresión fue cancelada por el usuario.", "Impresión cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using
        Catch ex As InvalidPrinterException
            ModuleEstilos.MostrarErrorAmigable("FrmConstanciaMatricula.Imprimir", "La impresora seleccionada no está disponible o no es válida.", ex)
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmConstanciaMatricula.Imprimir", "No se pudo completar la impresión de la constancia.", ex)
        End Try
    End Sub

    Private Sub AgregarControlesTipoYLimpiar()
        If cmbTipoConstancia Is Nothing Then
            cmbTipoConstancia = New Guna.UI2.WinForms.Guna2ComboBox With {
                .Location = New Point(20, 488),
                .Size = New Size(240, 38),
                .BorderRadius = 6,
                .DropDownStyle = ComboBoxStyle.DropDownList,
                .Font = New Font("Segoe UI", 9.0F)
            }
            cmbTipoConstancia.Items.AddRange(New Object() {
                "Constancia de matrícula",
                "Constancia de estudiante regular",
                "Constancia de estudios",
                "Constancia de notas",
                "Constancia de pagos",
                "Constancia de no adeudo",
                "Constancia de asistencia"
            })
            cmbTipoConstancia.SelectedIndex = 0
            lblTotalCreditosConstancia.Location = New Point(20, 462)
            Me.Controls(0).Controls.Add(cmbTipoConstancia)
        End If

        If btnLimpiarConstancia Is Nothing Then
            btnLimpiarConstancia = New Guna.UI2.WinForms.Guna2Button With {
                .Location = New Point(340, 488),
                .Size = New Size(118, 40),
                .Text = "Limpiar"
            }
            ModuleEstilos.EstilizarBoton(btnLimpiarConstancia, TipoBotonSistema.NeutroGris)
            AddHandler btnLimpiarConstancia.Click, Sub(s, ev)
                                                       txtBuscarConstancia.Clear()
                                                       dtCursos = Nothing
                                                       nombreEst = ""
                                                       dgvCursosConstancia.DataSource = Nothing
                                                       lblEstudianteConstancia.Text = "Estudiante: --"
                                                       lblCarreraConstancia.Text = "Carrera: --"
                                                       lblPeriodoConstancia.Text = "Periodo: --"
                                                       lblEstadoConstancia.Text = "Estado de matrícula: --"
                                                       lblTotalCreditosConstancia.Text = "Total de créditos: 0"
                                                   End Sub
            Me.Controls(0).Controls.Add(btnLimpiarConstancia)
        End If
    End Sub

    Private Sub GenerarNumeroConstancia()
        If Not String.IsNullOrWhiteSpace(numeroConstanciaActual) Then Return
        Try
            Dim rutaSeq As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "constancias_seq.txt")
            Dim dir As String = Path.GetDirectoryName(rutaSeq)
            If Not Directory.Exists(dir) Then Directory.CreateDirectory(dir)
            Dim seq As Integer = 1
            If File.Exists(rutaSeq) Then
                Integer.TryParse(File.ReadAllText(rutaSeq).Trim(), seq)
                seq += 1
            End If
            File.WriteAllText(rutaSeq, seq.ToString())
            numeroConstanciaActual = $"CONST-{DateTime.Now:yyyy}-{seq:D4}"
        Catch
            numeroConstanciaActual = $"CONST-{DateTime.Now:yyyyMMddHHmmss}"
        End Try
    End Sub

    Private Sub RegistrarEmisionConstancia(medio As String)
        Dim tipo As String = If(cmbTipoConstancia IsNot Nothing, cmbTipoConstancia.Text, "Constancia de matrícula")
        LogService.RegistrarEvento("Constancias", $"Nro={numeroConstanciaActual} | Tipo={tipo} | Medio={medio} | Matricula={idMatriculaActual} | Estudiante={codigoEst} | Usuario={SesionService.UsuarioActual}")
    End Sub

    Private Sub btnExportarPDF_Click(sender As Object, e As EventArgs) Handles btnExportarPDF.Click
        If Not ValidarConstanciaCargada() Then Return
        Using sfd As New SaveFileDialog()
            sfd.Filter = "Archivo PDF (*.pdf)|*.pdf"
            sfd.FileName = $"Constancia_{codigoEst}_{periodoEst}_{DateTime.Now:yyyy-MM-dd}.pdf"
            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    PdfExportService.ExportarConstanciaMatricula(
                        sfd.FileName,
                        idMatriculaActual,
                        nombreEst,
                        codigoEst,
                        dniEst,
                        carreraEst,
                        periodoEst,
                        estadoMat,
                        fechaMat,
                        totalCreditos,
                        totalPagar,
                        dtCursos
                    )
                    If MessageBox.Show("Constancia exportada a PDF correctamente." & Environment.NewLine & "¿Desea abrir el documento generado?", "Exportar PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Process.Start(New ProcessStartInfo(sfd.FileName) With {.UseShellExecute = True})
                    End If
                Catch ex As Exception
                    ModuleEstilos.MostrarErrorAmigable("FrmConstanciaMatricula.ExportarPDF", "No se pudo exportar la constancia a PDF.", ex)
                End Try
            End If
        End Using
    End Sub

    Private Sub btnCerrarConstancia_Click(sender As Object, e As EventArgs) Handles btnCerrarConstancia.Click
        Me.Close()
    End Sub

End Class
