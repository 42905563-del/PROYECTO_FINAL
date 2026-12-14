Imports System.ComponentModel
Imports System.Data.OleDb

Public Class FrmReportes

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property TipoReporte As String = "Asistencia"

    Private cargando As Boolean = False

    Private Sub FrmReportes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            cargando = True
            ConfigurarGrid()
            CargarTiposReporte()
            CargarCombosFiltros()

            If Not String.IsNullOrWhiteSpace(TipoReporte) AndAlso cmbTipoReporte.Items.Contains(TipoReporte) Then
                cmbTipoReporte.SelectedItem = TipoReporte
            Else
                cmbTipoReporte.SelectedIndex = 0
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar el módulo de reportes:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            cargando = False
        End Try

        ActualizarTituloYGenerar()
    End Sub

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
            "Horarios"
        })
    End Sub

    Private Sub CargarComboConTodos(cmb As Guna.UI2.WinForms.Guna2ComboBox, sql As String, idCol As String, displayCol As String)
        Dim dt As New DataTable()
        dt.Columns.Add(idCol, GetType(Integer))
        dt.Columns.Add(displayCol, GetType(String))
        dt.Rows.Add(0, "Todos")

        Dim datos As New DataTable()
        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Using adaptador As New OleDbDataAdapter(sql, conexion)
                adaptador.Fill(datos)
            End Using
        End Using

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
        CargarComboConTodos(
            cmbPeriodoReporte,
            "SELECT IdPeriodo, NombrePeriodo FROM Periodos ORDER BY IdPeriodo ASC",
            "IdPeriodo",
            "NombrePeriodo"
        )

        CargarComboConTodos(
            cmbCursoReporte,
            "SELECT IdCurso, CodigoCurso & ' - ' & NombreCurso AS NombreMostrar FROM Cursos ORDER BY CodigoCurso",
            "IdCurso",
            "NombreMostrar"
        )

        CargarComboConTodos(
            cmbDocenteReporte,
            "SELECT IdDocente, Apellidos & ', ' & Nombres AS NombreDocente FROM Docentes ORDER BY Apellidos, Nombres",
            "IdDocente",
            "NombreDocente"
        )

        CargarComboConTodos(
            cmbEstudianteReporte,
            "SELECT IdEstudiante, CodigoEstudiante & ' - ' & ApellidoPaterno & ' ' & ApellidoMaterno & ', ' & Nombres AS NombreEstudiante FROM Estudiantes ORDER BY ApellidoPaterno, ApellidoMaterno, Nombres",
            "IdEstudiante",
            "NombreEstudiante"
        )

        cmbEstadoAsistenciaReporte.Items.Clear()
        cmbEstadoAsistenciaReporte.Items.AddRange(New Object() {"Todos", "Presente", "Tardanza", "Falta", "Justificado"})
        cmbEstadoAsistenciaReporte.SelectedIndex = 0
    End Sub

    Private Sub ActualizarTituloYGenerar()
        Dim tipo As String = cmbTipoReporte.Text
        Select Case tipo
            Case "Estudiantes"
                Me.Text = "Reporte General de Estudiantes"
            Case "Matrículas"
                Me.Text = "Reporte de Matrículas"
            Case "Pagos"
                Me.Text = "Reporte de Pagos"
            Case "Asistencia"
                Me.Text = "Reporte de Asistencia Estudiantil"
            Case "Calificaciones"
                Me.Text = "Reporte de Calificaciones"
            Case "Horarios"
                Me.Text = "Reporte de Horarios"
        End Select

        GenerarReporte()
    End Sub

    Private Sub GenerarReporte()
        Try
            Dim tipo As String = cmbTipoReporte.Text
            Dim idPeriodo As Integer = ObtenerIdCombo(cmbPeriodoReporte)
            Dim idCurso As Integer = ObtenerIdCombo(cmbCursoReporte)
            Dim idDocente As Integer = ObtenerIdCombo(cmbDocenteReporte)
            Dim idEstudiante As Integer = ObtenerIdCombo(cmbEstudianteReporte)
            Dim estadoAsistencia As String = cmbEstadoAsistenciaReporte.Text

            lblResumenReporte.Text = ""

            Select Case tipo
                Case "Asistencia"
                    CargarReporteAsistencia(idPeriodo, idCurso, idDocente, idEstudiante, estadoAsistencia)
                Case "Estudiantes"
                    CargarReporteEstudiantes(idEstudiante)
                Case "Matrículas"
                    CargarReporteMatriculas(idPeriodo, idEstudiante)
                Case "Pagos"
                    CargarReportePagos(idPeriodo, idEstudiante)
                Case "Calificaciones"
                    CargarReporteCalificaciones(idPeriodo, idCurso, idDocente, idEstudiante)
                Case "Horarios"
                    CargarReporteHorarios(idPeriodo, idCurso, idDocente)
            End Select
        Catch ex As Exception
            MessageBox.Show("Error al generar el reporte:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ObtenerIdCombo(cmb As Guna.UI2.WinForms.Guna2ComboBox) As Integer
        If cmb.SelectedValue Is Nothing OrElse TypeOf cmb.SelectedValue Is DataRowView Then
            Return 0
        End If
        Return Convert.ToInt32(cmb.SelectedValue)
    End Function

    Private Function EjecutarTabla(sql As String, parametros As List(Of OleDbParameter)) As DataTable
        Dim tabla As New DataTable()
        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Using comando As New OleDbCommand(sql, conexion)
                For Each p As OleDbParameter In parametros
                    comando.Parameters.Add(p)
                Next
                Using adaptador As New OleDbDataAdapter(comando)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using
        Return tabla
    End Function

    Private Sub CargarReporteAsistencia(idPeriodo As Integer, idCurso As Integer, idDocente As Integer, idEstudiante As Integer, estado As String)
        Dim sql As String =
            "SELECT " &
            "e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS Estudiante, " &
            "c.NombreCurso AS Curso, " &
            "d.Apellidos & ', ' & d.Nombres AS Docente, " &
            "p.NombrePeriodo AS Periodo, " &
            "a.Fecha, " &
            "a.EstadoAsistencia, " &
            "a.Observacion " &
            "FROM ((((AsistenciaEstudiantil a " &
            "INNER JOIN Estudiantes e ON a.IdEstudiante = e.IdEstudiante) " &
            "INNER JOIN Cursos c ON a.IdCurso = c.IdCurso) " &
            "INNER JOIN Periodos p ON a.IdPeriodo = p.IdPeriodo) " &
            "LEFT JOIN Docentes d ON a.IdDocente = d.IdDocente) " &
            "WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If idPeriodo > 0 Then
            sql &= "AND a.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = idPeriodo})
        End If
        If idCurso > 0 Then
            sql &= "AND a.IdCurso = ? "
            params.Add(New OleDbParameter("@cur", OleDbType.Integer) With {.Value = idCurso})
        End If
        If idDocente > 0 Then
            sql &= "AND a.IdDocente = ? "
            params.Add(New OleDbParameter("@doc", OleDbType.Integer) With {.Value = idDocente})
        End If
        If idEstudiante > 0 Then
            sql &= "AND a.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = idEstudiante})
        End If
        If Not String.IsNullOrWhiteSpace(estado) AndAlso estado <> "Todos" Then
            sql &= "AND a.EstadoAsistencia = ? "
            params.Add(New OleDbParameter("@estado", OleDbType.VarWChar) With {.Value = estado})
        End If

        sql &= "ORDER BY a.Fecha DESC, e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres"

        Dim tabla As DataTable = EjecutarTabla(sql, params)
        dgvReportes.DataSource = tabla

        If dgvReportes.Columns.Contains("Estudiante") Then dgvReportes.Columns("Estudiante").HeaderText = "Estudiante"
        If dgvReportes.Columns.Contains("Curso") Then dgvReportes.Columns("Curso").HeaderText = "Curso"
        If dgvReportes.Columns.Contains("Docente") Then dgvReportes.Columns("Docente").HeaderText = "Docente"
        If dgvReportes.Columns.Contains("Periodo") Then dgvReportes.Columns("Periodo").HeaderText = "Periodo"
        If dgvReportes.Columns.Contains("Fecha") Then
            dgvReportes.Columns("Fecha").HeaderText = "Fecha"
            dgvReportes.Columns("Fecha").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
        If dgvReportes.Columns.Contains("EstadoAsistencia") Then dgvReportes.Columns("EstadoAsistencia").HeaderText = "Estado de asistencia"
        If dgvReportes.Columns.Contains("Observacion") Then dgvReportes.Columns("Observacion").HeaderText = "Observación"

        Dim presentes As Integer = 0
        Dim tardanzas As Integer = 0
        Dim faltas As Integer = 0
        Dim justificados As Integer = 0
        For Each r As DataRow In tabla.Rows
            Select Case r("EstadoAsistencia").ToString()
                Case "Presente" : presentes += 1
                Case "Tardanza" : tardanzas += 1
                Case "Falta" : faltas += 1
                Case "Justificado" : justificados += 1
            End Select
        Next

        lblResumenReporte.Text =
            $"Presentes: {presentes}  |  Tardanzas: {tardanzas}  |  Faltas: {faltas}  |  Justificados: {justificados}  "
        lblTotalReportes.Text = "Total de registros: " & tabla.Rows.Count.ToString()
    End Sub

    Private Sub CargarReporteEstudiantes(idEstudiante As Integer)
        Dim sql As String =
            "SELECT e.CodigoEstudiante AS Codigo, e.DNI, " &
            "e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS Estudiante, " &
            "ca.NombreCarrera AS Carrera, e.Telefono, e.Correo, e.Estado " &
            "FROM Estudiantes e INNER JOIN Carreras ca ON e.IdCarrera = ca.IdCarrera WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If idEstudiante > 0 Then
            sql &= "AND e.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = idEstudiante})
        End If
        sql &= "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno"

        Dim tabla As DataTable = EjecutarTabla(sql, params)
        dgvReportes.DataSource = tabla
        lblTotalReportes.Text = "Total de registros: " & tabla.Rows.Count.ToString()
    End Sub

    Private Sub CargarReporteMatriculas(idPeriodo As Integer, idEstudiante As Integer)
        Dim sql As String =
            "SELECT m.IdMatricula AS NroMatricula, p.NombrePeriodo AS Periodo, " &
            "e.CodigoEstudiante AS Codigo, " &
            "e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS Estudiante, " &
            "m.FechaMatricula, m.Estado, m.TotalPagar " &
            "FROM ((Matriculas m " &
            "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo) WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If idPeriodo > 0 Then
            sql &= "AND m.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = idPeriodo})
        End If
        If idEstudiante > 0 Then
            sql &= "AND m.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = idEstudiante})
        End If
        sql &= "ORDER BY m.FechaMatricula DESC"

        Dim tabla As DataTable = EjecutarTabla(sql, params)
        dgvReportes.DataSource = tabla
        If dgvReportes.Columns.Contains("FechaMatricula") Then dgvReportes.Columns("FechaMatricula").DefaultCellStyle.Format = "dd/MM/yyyy"
        lblTotalReportes.Text = "Total de registros: " & tabla.Rows.Count.ToString()
    End Sub

    Private Sub CargarReportePagos(idPeriodo As Integer, idEstudiante As Integer)
        Dim sql As String =
            "SELECT pg.IdPago AS NroPago, " &
            "e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS Estudiante, " &
            "p.NombrePeriodo AS Periodo, pg.Concepto, pg.Monto, pg.FechaPago, pg.MetodoPago " &
            "FROM (((Pagos pg " &
            "INNER JOIN Matriculas m ON pg.IdMatricula = m.IdMatricula) " &
            "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo) WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If idPeriodo > 0 Then
            sql &= "AND m.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = idPeriodo})
        End If
        If idEstudiante > 0 Then
            sql &= "AND m.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = idEstudiante})
        End If
        sql &= "ORDER BY pg.FechaPago DESC"

        Dim tabla As DataTable = EjecutarTabla(sql, params)
        dgvReportes.DataSource = tabla
        If dgvReportes.Columns.Contains("FechaPago") Then dgvReportes.Columns("FechaPago").DefaultCellStyle.Format = "dd/MM/yyyy"
        lblTotalReportes.Text = "Total de registros: " & tabla.Rows.Count.ToString()
    End Sub

    Private Sub CargarReporteCalificaciones(idPeriodo As Integer, idCurso As Integer, idDocente As Integer, idEstudiante As Integer)
        Dim sql As String =
            "SELECT e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS Estudiante, " &
            "c.NombreCurso AS Curso, p.NombrePeriodo AS Periodo, " &
            "d.Apellidos & ', ' & d.Nombres AS Docente, " &
            "n.TipoEvaluacion AS Evaluacion, n.Nota, n.Porcentaje, n.FechaRegistro " &
            "FROM ((((Notas n " &
            "INNER JOIN DetalleMatricula dm ON n.IdDetalleMatricula = dm.IdDetalle) " &
            "INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula) " &
            "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
            "INNER JOIN Cursos c ON dm.IdCurso = c.IdCurso) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo " &
            "LEFT JOIN Docentes d ON n.IdDocente = d.IdDocente " &
            "WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If idPeriodo > 0 Then
            sql &= "AND m.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = idPeriodo})
        End If
        If idCurso > 0 Then
            sql &= "AND dm.IdCurso = ? "
            params.Add(New OleDbParameter("@cur", OleDbType.Integer) With {.Value = idCurso})
        End If
        If idDocente > 0 Then
            sql &= "AND n.IdDocente = ? "
            params.Add(New OleDbParameter("@doc", OleDbType.Integer) With {.Value = idDocente})
        End If
        If idEstudiante > 0 Then
            sql &= "AND m.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = idEstudiante})
        End If
        sql &= "ORDER BY n.FechaRegistro DESC"

        ' Access SQL requires nested parentheses around all joins:
        sql = sql.Replace(
            "FROM ((((Notas n " &
            "INNER JOIN DetalleMatricula dm ON n.IdDetalleMatricula = dm.IdDetalle) " &
            "INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula) " &
            "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
            "INNER JOIN Cursos c ON dm.IdCurso = c.IdCurso) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo " &
            "LEFT JOIN Docentes d ON n.IdDocente = d.IdDocente ",
            "FROM ((((((Notas n " &
            "INNER JOIN DetalleMatricula dm ON n.IdDetalleMatricula = dm.IdDetalle) " &
            "INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula) " &
            "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
            "INNER JOIN Cursos c ON dm.IdCurso = c.IdCurso) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo) " &
            "LEFT JOIN Docentes d ON n.IdDocente = d.IdDocente) "
        )

        Dim tabla As DataTable = EjecutarTabla(sql, params)
        dgvReportes.DataSource = tabla
        If dgvReportes.Columns.Contains("FechaRegistro") Then dgvReportes.Columns("FechaRegistro").DefaultCellStyle.Format = "dd/MM/yyyy"
        lblTotalReportes.Text = "Total de registros: " & tabla.Rows.Count.ToString()
    End Sub

    Private Sub CargarReporteHorarios(idPeriodo As Integer, idCurso As Integer, idDocente As Integer)
        Dim sql As String =
            "SELECT p.NombrePeriodo AS Periodo, c.NombreCurso AS Curso, " &
            "d.Apellidos & ', ' & d.Nombres AS Docente, a.CodigoAula AS Aula, " &
            "h.DiaSemana, h.HoraInicio, h.HoraFin " &
            "FROM ((((Horarios h " &
            "INNER JOIN Periodos p ON h.IdPeriodo = p.IdPeriodo) " &
            "INNER JOIN Cursos c ON h.IdCurso = c.IdCurso) " &
            "INNER JOIN Docentes d ON h.IdDocente = d.IdDocente) " &
            "INNER JOIN Aulas a ON h.IdAula = a.IdAula) WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If idPeriodo > 0 Then
            sql &= "AND h.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = idPeriodo})
        End If
        If idCurso > 0 Then
            sql &= "AND h.IdCurso = ? "
            params.Add(New OleDbParameter("@cur", OleDbType.Integer) With {.Value = idCurso})
        End If
        If idDocente > 0 Then
            sql &= "AND h.IdDocente = ? "
            params.Add(New OleDbParameter("@doc", OleDbType.Integer) With {.Value = idDocente})
        End If
        sql &= "ORDER BY h.DiaSemana, h.HoraInicio"

        Dim tabla As DataTable = EjecutarTabla(sql, params)
        dgvReportes.DataSource = tabla
        If dgvReportes.Columns.Contains("HoraInicio") Then dgvReportes.Columns("HoraInicio").DefaultCellStyle.Format = "HH:mm"
        If dgvReportes.Columns.Contains("HoraFin") Then dgvReportes.Columns("HoraFin").DefaultCellStyle.Format = "HH:mm"
        lblTotalReportes.Text = "Total de registros: " & tabla.Rows.Count.ToString()
    End Sub

    Private Sub cmbTipoReporte_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipoReporte.SelectedIndexChanged
        If cargando Then Return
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
            If cmbDocenteReporte.Items.Count > 0 Then cmbDocenteReporte.SelectedIndex = 0
            If cmbEstudianteReporte.Items.Count > 0 Then cmbEstudianteReporte.SelectedIndex = 0
            If cmbEstadoAsistenciaReporte.Items.Count > 0 Then cmbEstadoAsistenciaReporte.SelectedIndex = 0
        Finally
            cargando = False
        End Try
        GenerarReporte()
    End Sub

    Private Sub btnCerrarReportes_Click(sender As Object, e As EventArgs) Handles btnCerrarReportes.Click
        Me.Close()
    End Sub

End Class
