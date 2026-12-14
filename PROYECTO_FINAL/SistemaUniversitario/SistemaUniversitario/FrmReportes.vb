Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Diagnostics
Imports System.IO
Imports Guna.UI2.WinForms

Public Class FrmReportes

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property TipoReporte As String = "Asistencia"

    Private cargando As Boolean = False
    Private resultadoActual As ResultadoReporte = Nothing
    Private filtroActual As FiltroReporte = Nothing

    ' Controles adicionales para filtros específicos y exportación PDF
    Private lblModoEstudiante As Label
    Private cmbModoEstudiante As Guna2ComboBox
    Private lblCarreraReporte As Label
    Private cmbCarreraReporte As Guna2ComboBox
    Private lblMetodoPagoReporte As Label
    Private cmbMetodoPagoReporte As Guna2ComboBox
    Private lblAulaReporte As Label
    Private cmbAulaReporte As Guna2ComboBox
    Private lblDiaReporte As Label
    Private cmbDiaReporte As Guna2ComboBox
    Private lblPersonalReporte As Label
    Private cmbPersonalReporte As Guna2ComboBox
    Private lblAreaPersonalReporte As Label
    Private cmbAreaPersonalReporte As Guna2ComboBox
    Private chkRangoFechas As CheckBox
    Private dtpFechaInicioReporte As DateTimePicker
    Private dtpFechaFinReporte As DateTimePicker
    Private btnExportarPdf As Guna2Button

    Private Sub FrmReportes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not PermisosService.ValidarAccesoFormulario(ModuloSistema.Reportes, "Reportes Académicos") Then
            Me.Close()
            Return
        End If

        Try
            cargando = True
            ConfigurarLayoutYControlesAdicionales()
            ConfigurarGrid()
            CargarTiposReporte()
            CargarCombosFiltros()

            If Not String.IsNullOrWhiteSpace(TipoReporte) AndAlso cmbTipoReporte.Items.Contains(TipoReporte) Then
                cmbTipoReporte.SelectedItem = TipoReporte
            Else
                cmbTipoReporte.SelectedIndex = 0
            End If
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmReportes.Load", "No se pudo cargar el módulo de reportes.", ex)
        Finally
            cargando = False
        End Try

        ActualizarFiltrosVisibles()
        ActualizarTituloYGenerar()
    End Sub

    Private Sub ConfigurarLayoutYControlesAdicionales()
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.MinimumSize = New Size(1020, 760)
        Me.ClientSize = New Size(1040, 760)

        pnlEncabezado.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblSeparador.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblLema.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblSeparador.Location = New Point(Me.ClientSize.Width - 160, 4)
        lblLema.Location = New Point(Me.ClientSize.Width - 144, 8)

        pnlFiltros.Location = New Point(16, 86)
        pnlFiltros.Size = New Size(Me.ClientSize.Width - 32, 248)
        pnlFiltros.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right

        lblListado.Location = New Point(16, 344)
        lblResumenReporte.Location = New Point(420, 344)
        lblResumenReporte.Size = New Size(Me.ClientSize.Width - 436, 28)
        lblResumenReporte.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right

        dgvReportes.Location = New Point(16, 378)
        dgvReportes.Size = New Size(Me.ClientSize.Width - 32, Me.ClientSize.Height - 446)
        dgvReportes.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        btnCerrarReportes.Location = New Point(Me.ClientSize.Width - 136, 7)
        btnCerrarReportes.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        ' Botón Exportar a PDF visible en el panel inferior
        btnExportarPdf = New Guna2Button With {
            .Name = "btnExportarPdf",
            .Location = New Point(Me.ClientSize.Width - 310, 7),
            .Size = New Size(162, 40),
            .Text = "Exportar a PDF",
            .Enabled = False,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right
        }
        ModuleEstilos.EstilizarBoton(btnExportarPdf, TipoBotonSistema.ConfirmarVerde)
        AddHandler btnExportarPdf.Click, AddressOf btnExportarPdf_Click
        pnlInferior.Controls.Add(btnExportarPdf)

        ' Fila 3 de filtros (y = 108..146)
        lblCarreraReporte = CrearLabelFiltro("Carrera:", 16, 114)
        cmbCarreraReporte = CrearComboFiltro(116, 108, 195)

        lblModoEstudiante = CrearLabelFiltro("Modo:", 332, 114)
        cmbModoEstudiante = CrearComboFiltro(410, 108, 220)
        cmbModoEstudiante.Items.AddRange(New Object() {"Resumen", "Detalle completo"})
        cmbModoEstudiante.SelectedIndex = 0

        lblMetodoPagoReporte = CrearLabelFiltro("Método:", 650, 114)
        cmbMetodoPagoReporte = CrearComboFiltro(714, 108, 222)
        cmbMetodoPagoReporte.Items.AddRange(New Object() {"Todos", "Efectivo", "Tarjeta", "Transferencia", "Yape", "Plin"})
        cmbMetodoPagoReporte.SelectedIndex = 0

        lblAulaReporte = CrearLabelFiltro("Aula:", 16, 158)
        cmbAulaReporte = CrearComboFiltro(116, 152, 195)

        lblDiaReporte = CrearLabelFiltro("Día:", 332, 158)
        cmbDiaReporte = CrearComboFiltro(410, 152, 220)
        cmbDiaReporte.Items.AddRange(New Object() {"Todos", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"})
        cmbDiaReporte.SelectedIndex = 0

        lblPersonalReporte = CrearLabelFiltro("Personal:", 650, 158)
        cmbPersonalReporte = CrearComboFiltro(714, 152, 222)

        lblAreaPersonalReporte = CrearLabelFiltro("Área:", 16, 204)
        cmbAreaPersonalReporte = CrearComboFiltro(116, 198, 195)

        ' Fila 5: Rango de fechas y botones Consultar / Limpiar
        chkRangoFechas = New CheckBox With {
            .AutoSize = True,
            .Location = New Point(332, 206),
            .Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold),
            .ForeColor = ModuleEstilos.ColorTextoPrincipal,
            .Text = "Fechas:"
        }
        dtpFechaInicioReporte = New DateTimePicker With {
            .Location = New Point(410, 202),
            .Size = New Size(105, 28),
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Today.AddMonths(-6)
        }
        dtpFechaFinReporte = New DateTimePicker With {
            .Location = New Point(525, 202),
            .Size = New Size(105, 28),
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Today
        }

        btnGenerarReporte.Location = New Point(pnlFiltros.Width - 354, 196)
        btnGenerarReporte.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnLimpiarReporte.Location = New Point(pnlFiltros.Width - 178, 196)
        btnLimpiarReporte.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        pnlFiltros.Controls.AddRange(New Control() {
            lblCarreraReporte, cmbCarreraReporte, lblModoEstudiante, cmbModoEstudiante,
            lblMetodoPagoReporte, cmbMetodoPagoReporte, lblAulaReporte, cmbAulaReporte,
            lblDiaReporte, cmbDiaReporte, lblPersonalReporte, cmbPersonalReporte,
            lblAreaPersonalReporte, cmbAreaPersonalReporte,
            chkRangoFechas, dtpFechaInicioReporte, dtpFechaFinReporte
        })
    End Sub

    Private Function CrearLabelFiltro(texto As String, x As Integer, y As Integer) As Label
        Return New Label With {
            .AutoSize = True,
            .BackColor = Color.Transparent,
            .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(22, 50, 79),
            .Location = New Point(x, y),
            .Text = texto
        }
    End Function

    Private Function CrearComboFiltro(x As Integer, y As Integer, w As Integer) As Guna2ComboBox
        Return New Guna2ComboBox With {
            .BackColor = Color.Transparent,
            .BorderColor = Color.FromArgb(18, 95, 168),
            .BorderRadius = 5,
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.5F),
            .ForeColor = Color.FromArgb(22, 50, 79),
            .ItemHeight = 28,
            .Location = New Point(x, y),
            .Size = New Size(w, 34)
        }
    End Function

    Private Sub ConfigurarGrid()
        dgvReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReportes.MultiSelect = False
        dgvReportes.ReadOnly = True
        dgvReportes.AllowUserToAddRows = False
        dgvReportes.AllowUserToDeleteRows = False
        dgvReportes.AutoGenerateColumns = True
        dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReportes.ColumnHeadersHeight = 34
    End Sub

    Private Sub CargarTiposReporte()
        cmbTipoReporte.Items.Clear()
        cmbTipoReporte.Items.AddRange(New Object() {
            "Estudiantes",
            "Matrículas",
            "Pagos",
            "Asistencia",
            "Calificaciones",
            "Horarios",
            "Asistencia de personal de apoyo"
        })
    End Sub

    Private Sub CargarComboConTodos(cmb As Guna2ComboBox, sql As String, idCol As String, displayCol As String)
        Dim dt As New DataTable()
        dt.Columns.Add(idCol, GetType(Integer))
        dt.Columns.Add(displayCol, GetType(String))
        dt.Rows.Add(0, "Todos")

        Dim datos As DataTable = RepositorioGenerico.ConsultarTabla(sql)
        For Each r As DataRow In datos.Rows
            dt.Rows.Add(Convert.ToInt32(r(idCol)), r(displayCol).ToString())
        Next

        cmb.DataSource = Nothing
        cmb.DisplayMember = displayCol
        cmb.ValueMember = idCol
        cmb.DataSource = dt
        cmb.SelectedIndex = 0
    End Sub

    Private Sub CargarCombosFiltros()
        CargarComboConTodos(cmbPeriodoReporte, "SELECT IdPeriodo, NombrePeriodo FROM Periodos ORDER BY IdPeriodo ASC", "IdPeriodo", "NombrePeriodo")
        CargarComboConTodos(cmbCursoReporte, "SELECT IdCurso, CodigoCurso & ' - ' & NombreCurso AS NombreMostrar FROM Cursos ORDER BY CodigoCurso", "IdCurso", "NombreMostrar")
        CargarComboConTodos(cmbDocenteReporte, "SELECT IdDocente, Apellidos & ', ' & Nombres AS NombreDocente FROM Docentes ORDER BY Apellidos, Nombres", "IdDocente", "NombreDocente")
        CargarComboConTodos(cmbEstudianteReporte, "SELECT IdEstudiante, CodigoEstudiante & ' - ' & ApellidoPaterno & ' ' & ApellidoMaterno & ', ' & Nombres AS NombreEstudiante FROM Estudiantes ORDER BY ApellidoPaterno, ApellidoMaterno, Nombres", "IdEstudiante", "NombreEstudiante")
        CargarComboConTodos(cmbCarreraReporte, "SELECT IdCarrera, NombreCarrera FROM Carreras ORDER BY NombreCarrera", "IdCarrera", "NombreCarrera")
        CargarComboConTodos(cmbAulaReporte, "SELECT IdAula, CodigoAula & ' - ' & Descripcion AS AulaMostrar FROM Aulas ORDER BY CodigoAula", "IdAula", "AulaMostrar")
        CargarComboConTodos(cmbPersonalReporte, "SELECT IdPersonal, Apellidos & ', ' & Nombres AS NombrePersonal FROM PersonalApoyo ORDER BY Apellidos, Nombres", "IdPersonal", "NombrePersonal")

        cmbAreaPersonalReporte.Items.Clear()
        cmbAreaPersonalReporte.Items.Add("Todas")
        For Each area As String In PersonalApoyo.ObtenerAreas()
            cmbAreaPersonalReporte.Items.Add(area)
        Next
        cmbAreaPersonalReporte.SelectedIndex = 0

        If PermisosService.EsDocente() AndAlso SesionService.IdDocenteVinculado > 0 Then
            cmbDocenteReporte.SelectedValue = SesionService.IdDocenteVinculado
            cmbDocenteReporte.Enabled = False
        End If
    End Sub

    Private Sub ActualizarEstadosDisponiblesSegunTipo(tipo As String)
        cmbEstadoAsistenciaReporte.Items.Clear()
        Select Case tipo
            Case "Estudiantes"
                cmbEstadoAsistenciaReporte.Items.AddRange(New Object() {"Todos", "Activo", "Inactivo"})
            Case "Matrículas"
                cmbEstadoAsistenciaReporte.Items.AddRange(New Object() {"Todos", "Confirmada", "Pendiente", "Anulada"})
            Case "Asistencia"
                cmbEstadoAsistenciaReporte.Items.AddRange(New Object() {"Todos", "Presente", "Tardanza", "Falta", "Justificado"})
            Case "Calificaciones"
                cmbEstadoAsistenciaReporte.Items.AddRange(New Object() {"Todos", "Aprobado", "Desaprobado", "Pendiente", "Retirado"})
            Case "Asistencia de personal de apoyo"
                cmbEstadoAsistenciaReporte.Items.AddRange(New Object() {"Todos", "Presente", "Tardanza", "Falta", "Permiso"})
            Case Else
                cmbEstadoAsistenciaReporte.Items.Add("Todos")
        End Select
        cmbEstadoAsistenciaReporte.SelectedIndex = 0
    End Sub

    Private Sub ActualizarFiltrosVisibles()
        Dim tipo As String = cmbTipoReporte.Text
        ActualizarEstadosDisponiblesSegunTipo(tipo)

        ' Todos los filtros permanecen visibles y habilitados para todos los tipos de reporte
        lblPeriodoReporte.Enabled = True : cmbPeriodoReporte.Enabled = True
        lblCursoReporte.Enabled = True : cmbCursoReporte.Enabled = True
        lblDocenteReporte.Enabled = True
        If Not (PermisosService.EsDocente() AndAlso SesionService.IdDocenteVinculado > 0) Then
            cmbDocenteReporte.Enabled = True
        End If
        lblEstudianteReporte.Enabled = True : cmbEstudianteReporte.Enabled = True
        lblEstadoAsistenciaReporte.Enabled = True : cmbEstadoAsistenciaReporte.Enabled = True

        lblCarreraReporte.Visible = True : cmbCarreraReporte.Visible = True : cmbCarreraReporte.Enabled = True
        lblModoEstudiante.Visible = True : cmbModoEstudiante.Visible = True : cmbModoEstudiante.Enabled = True
        lblMetodoPagoReporte.Visible = True : cmbMetodoPagoReporte.Visible = True : cmbMetodoPagoReporte.Enabled = True
        lblAulaReporte.Visible = True : cmbAulaReporte.Visible = True : cmbAulaReporte.Enabled = True
        lblDiaReporte.Visible = True : cmbDiaReporte.Visible = True : cmbDiaReporte.Enabled = True
        lblPersonalReporte.Visible = True : cmbPersonalReporte.Visible = True : cmbPersonalReporte.Enabled = True
        lblAreaPersonalReporte.Visible = True : cmbAreaPersonalReporte.Visible = True : cmbAreaPersonalReporte.Enabled = True

        chkRangoFechas.Visible = True : chkRangoFechas.Enabled = True
        dtpFechaInicioReporte.Visible = True : dtpFechaInicioReporte.Enabled = True
        dtpFechaFinReporte.Visible = True : dtpFechaFinReporte.Enabled = True
    End Sub

    Private Sub ActualizarTituloYGenerar()
        Dim tipo As String = cmbTipoReporte.Text
        Select Case tipo
            Case "Estudiantes"
                Me.Text = "Reporte General de Estudiantes"
                lblTitulo.Text = "REPORTE GENERAL DE ESTUDIANTES"
            Case "Matrículas"
                Me.Text = "Reporte de Matrículas"
                lblTitulo.Text = "REPORTE DE MATRÍCULAS"
            Case "Pagos"
                Me.Text = "Reporte de Pagos"
                lblTitulo.Text = "REPORTE DE PAGOS Y SALDOS"
            Case "Asistencia"
                Me.Text = "Reporte de Asistencia Estudiantil"
                lblTitulo.Text = "REPORTE DE ASISTENCIA ESTUDIANTIL"
            Case "Calificaciones"
                Me.Text = "Reporte de Calificaciones"
                lblTitulo.Text = "REPORTE DE CALIFICACIONES"
            Case "Horarios"
                Me.Text = "Reporte de Horarios"
                lblTitulo.Text = "REPORTE DE HORARIOS"
            Case "Asistencia de personal de apoyo"
                Me.Text = "Reporte de Asistencia de Personal de Apoyo"
                lblTitulo.Text = "REPORTE DE PERSONAL DE APOYO"
        End Select

        GenerarReporte()
    End Sub

    Private Function ConstruirFiltroActual() As FiltroReporte
        Dim f As New FiltroReporte() With {
            .TipoReporte = cmbTipoReporte.Text,
            .ModoDetalleEstudiante = (cmbModoEstudiante.Visible AndAlso cmbModoEstudiante.Text = "Detalle completo"),
            .IdPeriodo = If(cmbPeriodoReporte.Enabled, ObtenerIdCombo(cmbPeriodoReporte), 0),
            .IdCurso = If(cmbCursoReporte.Enabled, ObtenerIdCombo(cmbCursoReporte), 0),
            .IdDocente = If(cmbDocenteReporte.Enabled OrElse PermisosService.EsDocente(), ObtenerIdCombo(cmbDocenteReporte), 0),
            .IdEstudiante = If(cmbEstudianteReporte.Enabled, ObtenerIdCombo(cmbEstudianteReporte), 0),
            .IdCarrera = If(cmbCarreraReporte.Visible, ObtenerIdCombo(cmbCarreraReporte), 0),
            .IdAula = If(cmbAulaReporte.Visible, ObtenerIdCombo(cmbAulaReporte), 0),
            .IdPersonal = If(cmbPersonalReporte.Visible, ObtenerIdCombo(cmbPersonalReporte), 0),
            .Estado = If(cmbEstadoAsistenciaReporte.Enabled, cmbEstadoAsistenciaReporte.Text, "Todos"),
            .MetodoPago = If(cmbMetodoPagoReporte.Visible, cmbMetodoPagoReporte.Text, "Todos"),
            .DiaSemana = If(cmbDiaReporte.Visible, cmbDiaReporte.Text, "Todos"),
            .AreaPersonal = If(cmbAreaPersonalReporte.Visible, cmbAreaPersonalReporte.Text, "Todas"),
            .UsarRangoFechas = (chkRangoFechas.Visible AndAlso chkRangoFechas.Checked),
            .FechaInicio = dtpFechaInicioReporte.Value.Date,
            .FechaFin = dtpFechaFinReporte.Value.Date
        }

        Dim partes As New List(Of String)()
        If f.IdPeriodo > 0 Then partes.Add("Periodo: " & cmbPeriodoReporte.Text)
        If f.IdCarrera > 0 Then partes.Add("Carrera: " & cmbCarreraReporte.Text)
        If f.IdCurso > 0 Then partes.Add("Curso: " & cmbCursoReporte.Text)
        If f.IdDocente > 0 Then partes.Add("Docente: " & cmbDocenteReporte.Text)
        If f.IdEstudiante > 0 Then partes.Add("Estudiante: " & cmbEstudianteReporte.Text)
        If f.IdAula > 0 Then partes.Add("Aula: " & cmbAulaReporte.Text)
        If f.DiaSemana <> "Todos" Then partes.Add("Día: " & f.DiaSemana)
        If f.MetodoPago <> "Todos" Then partes.Add("Método: " & f.MetodoPago)
        If f.IdPersonal > 0 Then partes.Add("Personal: " & cmbPersonalReporte.Text)
        If f.AreaPersonal <> "Todas" Then partes.Add("Área: " & f.AreaPersonal)
        If f.Estado <> "Todos" Then partes.Add("Estado: " & f.Estado)
        If f.UsarRangoFechas Then partes.Add($"Fechas: {f.FechaInicio:dd/MM/yyyy} al {f.FechaFin:dd/MM/yyyy}")
        If f.TipoReporte = "Estudiantes" Then partes.Add("Modo: " & cmbModoEstudiante.Text)

        f.DescripcionFiltros = If(partes.Count > 0, String.Join(" | ", partes), "Todos los registros (sin filtros)")
        Return f
    End Function

    Private Sub GenerarReporte()
        Try
            dgvReportes.DataSource = Nothing
            dgvReportes.Columns.Clear()
            resultadoActual = Nothing
            filtroActual = Nothing

            filtroActual = ConstruirFiltroActual()
            resultadoActual = ReporteService.Generar(filtroActual)

            dgvReportes.DataSource = resultadoActual.TablaPrincipal
            FormatearGridSegunTipo(resultadoActual.TipoReporte)

            lblResumenReporte.Text = resultadoActual.ResumenTexto & "  "
            lblTotalReportes.Text = "Total de registros: " & resultadoActual.TotalRegistros.ToString()
            btnExportarPdf.Enabled = (resultadoActual.TotalRegistros > 0)
        Catch ex As Exception
            btnExportarPdf.Enabled = False
            ModuleEstilos.MostrarErrorAmigable("FrmReportes.GenerarReporte", "No se pudo generar el reporte solicitado.", ex)
        End Try
    End Sub

    Private Sub FormatearGridSegunTipo(tipo As String)
        If dgvReportes.Columns.Contains("IdEstudiante") Then dgvReportes.Columns("IdEstudiante").Visible = False
        For Each colName As String In {"Fecha", "FechaMatricula", "FechaPago", "FechaRegistro", "FechaNacimiento", "FechaIngreso"}
            If dgvReportes.Columns.Contains(colName) Then
                dgvReportes.Columns(colName).DefaultCellStyle.Format = "dd/MM/yyyy"
            End If
        Next
        For Each colTime As String In {"HoraInicio", "HoraFin", "HoraEntrada", "HoraSalida"}
            If dgvReportes.Columns.Contains(colTime) Then
                dgvReportes.Columns(colTime).DefaultCellStyle.Format = "HH:mm"
            End If
        Next
        For Each colMoney As String In {"TotalPagar", "Monto", "TotalPagado", "SaldoPendiente"}
            If dgvReportes.Columns.Contains(colMoney) Then
                dgvReportes.Columns(colMoney).DefaultCellStyle.Format = "N2"
            End If
        Next
    End Sub

    Private Function ObtenerIdCombo(cmb As Guna2ComboBox) As Integer
        If cmb.SelectedValue Is Nothing OrElse TypeOf cmb.SelectedValue Is DataRowView Then
            Return 0
        End If
        Return Convert.ToInt32(cmb.SelectedValue)
    End Function

    Private Sub cmbTipoReporte_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipoReporte.SelectedIndexChanged
        If cargando Then Return
        ActualizarFiltrosVisibles()
        ActualizarTituloYGenerar()
    End Sub

    Private Sub btnGenerarReporte_Click(sender As Object, e As EventArgs) Handles btnGenerarReporte.Click
        GenerarReporte()
    End Sub

    Private Sub btnLimpiarReporte_Click(sender As Object, e As EventArgs) Handles btnLimpiarReporte.Click
        cargando = True
        Try
            If cmbPeriodoReporte.Items.Count > 0 Then cmbPeriodoReporte.SelectedIndex = 0
            If cmbCursoReporte.Items.Count > 0 Then cmbCursoReporte.SelectedIndex = 0
            If cmbDocenteReporte.Enabled AndAlso cmbDocenteReporte.Items.Count > 0 Then cmbDocenteReporte.SelectedIndex = 0
            If cmbEstudianteReporte.Items.Count > 0 Then cmbEstudianteReporte.SelectedIndex = 0
            If cmbEstadoAsistenciaReporte.Items.Count > 0 Then cmbEstadoAsistenciaReporte.SelectedIndex = 0
            If cmbCarreraReporte.Items.Count > 0 Then cmbCarreraReporte.SelectedIndex = 0
            If cmbModoEstudiante.Items.Count > 0 Then cmbModoEstudiante.SelectedIndex = 0
            If cmbMetodoPagoReporte.Items.Count > 0 Then cmbMetodoPagoReporte.SelectedIndex = 0
            If cmbAulaReporte.Items.Count > 0 Then cmbAulaReporte.SelectedIndex = 0
            If cmbDiaReporte.Items.Count > 0 Then cmbDiaReporte.SelectedIndex = 0
            If cmbPersonalReporte.Items.Count > 0 Then cmbPersonalReporte.SelectedIndex = 0
            If cmbAreaPersonalReporte.Items.Count > 0 Then cmbAreaPersonalReporte.SelectedIndex = 0
            chkRangoFechas.Checked = False
            dtpFechaInicioReporte.Value = DateTime.Today.AddMonths(-6)
            dtpFechaFinReporte.Value = DateTime.Today
            dgvReportes.DataSource = Nothing
            dgvReportes.Columns.Clear()
            resultadoActual = Nothing
            filtroActual = Nothing
        Finally
            cargando = False
        End Try
        GenerarReporte()
    End Sub

    Private Sub btnExportarPdf_Click(sender As Object, e As EventArgs)
        If resultadoActual Is Nothing OrElse resultadoActual.TotalRegistros = 0 Then
            MessageBox.Show("No hay resultados cargados para exportar.", "Exportar a PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Si es Estudiantes y se seleccionó un estudiante concreto, exportar su ficha completa automáticamente
        If filtroActual.TipoReporte = "Estudiantes" AndAlso filtroActual.IdEstudiante > 0 AndAlso Not filtroActual.ModoDetalleEstudiante Then
            filtroActual.ModoDetalleEstudiante = True
            resultadoActual = ReporteService.Generar(filtroActual)
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Archivo PDF (*.pdf)|*.pdf"
            sfd.FileName = PdfExportService.SugerirNombreArchivo(filtroActual.TipoReporte)
            If sfd.ShowDialog(Me) = DialogResult.OK Then
                Try
                    Me.Cursor = Cursors.WaitCursor
                    PdfExportService.ExportarReporte(sfd.FileName, resultadoActual, filtroActual)
                    Me.Cursor = Cursors.Default

                    Dim abrir As DialogResult = MessageBox.Show(
                        $"El reporte PDF se generó correctamente en:{Environment.NewLine}{sfd.FileName}{Environment.NewLine}{Environment.NewLine}¿Desea abrir el documento ahora?",
                        "Exportación PDF exitosa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information
                    )
                    If abrir = DialogResult.Yes Then
                        Process.Start(New ProcessStartInfo(sfd.FileName) With {.UseShellExecute = True})
                    End If
                Catch ex As Exception
                    Me.Cursor = Cursors.Default
                    ModuleEstilos.MostrarErrorAmigable("FrmReportes.ExportarPdf", "No se pudo generar el archivo PDF.", ex)
                End Try
            End If
        End Using
    End Sub

    Private Sub btnCerrarReportes_Click(sender As Object, e As EventArgs) Handles btnCerrarReportes.Click
        Me.Close()
    End Sub

End Class
