Imports System.Configuration
Imports System.Data.OleDb
Imports System.Globalization
Imports Guna.UI2.WinForms

Public Class FrmNotas

    Private cargandoCombos As Boolean = False
    Private idNotaSeleccionada As Integer = 0
    Private lblPesoAcumulado As Label
    Private btnMarcarRetirado As Guna2Button

    Private ReadOnly Property NotaMinimaAprobatoria As Double
        Get
            Dim val As Double = 10.5
            Double.TryParse(ConfigurationManager.AppSettings("NotaMinimaAprobatoria"), NumberStyles.Any, CultureInfo.InvariantCulture, val)
            Return If(val > 0, val, 10.5)
        End Get
    End Property

    Private Sub FrmNotas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not PermisosService.ValidarAccesoFormulario(ModuloSistema.Calificaciones, "Registro de Calificaciones") Then
            Me.Close()
            Return
        End If

        Try
            ConfigurarControles()
            AgregarControlesEstadoPeso()
            CargarTiposEvaluacion()
            CargarPeriodos()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmNotas.Load", "No se pudo cargar el módulo de calificaciones.", ex)
        End Try
    End Sub

    Private Sub AgregarControlesEstadoPeso()
        If lblPesoAcumulado Is Nothing Then
            lblPesoAcumulado = New Label With {
                .AutoSize = False,
                .Location = New Point(225, 16),
                .Size = New Size(350, 22),
                .Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold),
                .ForeColor = ModuleEstilos.ColorAmarilloAdvertencia,
                .Text = "Peso acumulado: 0% / 100%  |  Estado: Pendiente"
            }
            pnlInferior.Controls.Add(lblPesoAcumulado)
        End If

        If btnMarcarRetirado Is Nothing Then
            btnMarcarRetirado = New Guna2Button With {
                .Location = New Point(585, 8),
                .Size = New Size(150, 38),
                .Text = "Marcar retirado"
            }
            ModuleEstilos.EstilizarBoton(btnMarcarRetirado, TipoBotonSistema.AdvertenciaAmarillo)
            AddHandler btnMarcarRetirado.Click, AddressOf btnMarcarRetirado_Click
            pnlInferior.Controls.Add(btnMarcarRetirado)
        End If
    End Sub

    Private Sub ConfigurarControles()
        dgvNotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvNotas.MultiSelect = False
        dgvNotas.ReadOnly = True
        dgvNotas.AllowUserToAddRows = False
        dgvNotas.AllowUserToDeleteRows = False
        dgvNotas.AutoGenerateColumns = True
        dgvNotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvNotas.ColumnHeadersHeight = 34
    End Sub

    Private Sub CargarTiposEvaluacion()
        cmbTipoEvaluacion.Items.Clear()
        cmbTipoEvaluacion.Items.AddRange(New Object() {
            "Práctica calificada 1",
            "Práctica calificada 2",
            "Examen parcial",
            "Examen final",
            "Trabajo académico"
        })
        cmbTipoEvaluacion.SelectedIndex = 3
    End Sub

    Private Function EjecutarConsultaTabla(consulta As String, ParamArray parametros As Object()) As DataTable
        Dim tabla As New DataTable()
        Using conexion As OleDbConnection = ConexionBD.CrearConexion()
            Using comando As New OleDbCommand(consulta, conexion)
                For i As Integer = 0 To parametros.Length - 1
                    comando.Parameters.AddWithValue("@p" & (i + 1).ToString(), parametros(i))
                Next
                Using adaptador As New OleDbDataAdapter(comando)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using
        Return tabla
    End Function

    Private Sub CargarPeriodos()
        cargandoCombos = True
        Try
            Dim tabla As DataTable = EjecutarConsultaTabla(
                "SELECT IdPeriodo, NombrePeriodo, Estado FROM Periodos ORDER BY IdPeriodo ASC"
            )

            cmbPeriodoNota.DataSource = Nothing
            cmbPeriodoNota.DisplayMember = "NombrePeriodo"
            cmbPeriodoNota.ValueMember = "IdPeriodo"
            cmbPeriodoNota.DataSource = tabla

            If tabla.Rows.Count > 0 Then
                Dim indiceEnCurso As Integer = 0
                For i As Integer = 0 To tabla.Rows.Count - 1
                    If String.Equals(tabla.Rows(i)("Estado").ToString().Trim(), "En curso", StringComparison.OrdinalIgnoreCase) Then
                        indiceEnCurso = i
                        Exit For
                    End If
                Next
                cmbPeriodoNota.SelectedIndex = indiceEnCurso
            Else
                cmbPeriodoNota.SelectedIndex = -1
            End If
        Finally
            cargandoCombos = False
        End Try

        CargarCursosPorPeriodo()
    End Sub

    Private Sub CargarCursosPorPeriodo()
        cargandoCombos = True
        Try
            cmbCursoNota.DataSource = Nothing
            cmbDocenteNota.DataSource = Nothing
            cmbEstudianteNota.DataSource = Nothing

            If cmbPeriodoNota.SelectedValue Is Nothing OrElse TypeOf cmbPeriodoNota.SelectedValue Is DataRowView Then
                dgvNotas.DataSource = Nothing
                ActualizarResumen(Nothing)
                Return
            End If

            Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoNota.SelectedValue)
            Dim tabla As DataTable
            If PermisosService.EsDocente() AndAlso SesionService.IdDocenteVinculado > 0 Then
                Dim consultaDoc As String =
                    "SELECT DISTINCT c.IdCurso, c.CodigoCurso & ' - ' & c.NombreCurso AS NombreMostrar " &
                    "FROM Cursos c INNER JOIN Horarios h ON c.IdCurso = h.IdCurso " &
                    "WHERE c.Estado = 'Activo' AND h.IdPeriodo = ? AND h.IdDocente = ? " &
                    "ORDER BY c.CodigoCurso & ' - ' & c.NombreCurso"
                tabla = EjecutarConsultaTabla(consultaDoc, idPeriodo, SesionService.IdDocenteVinculado)
            Else
                Dim consulta As String =
                    "SELECT DISTINCT c.IdCurso, c.CodigoCurso & ' - ' & c.NombreCurso AS NombreMostrar " &
                    "FROM Cursos c " &
                    "WHERE c.Estado = 'Activo' AND (" &
                    "    c.IdCurso IN (SELECT IdCurso FROM Horarios WHERE IdPeriodo = ?) " &
                    "    OR c.IdCurso IN (" &
                    "        SELECT dm.IdCurso FROM DetalleMatricula dm " &
                    "        INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula " &
                    "        WHERE m.IdPeriodo = ?" &
                    "    )" &
                    ") ORDER BY c.CodigoCurso & ' - ' & c.NombreCurso"
                tabla = EjecutarConsultaTabla(consulta, idPeriodo, idPeriodo)
            End If

            cmbCursoNota.DisplayMember = "NombreMostrar"
            cmbCursoNota.ValueMember = "IdCurso"
            cmbCursoNota.DataSource = tabla

            If tabla.Rows.Count > 0 Then
                cmbCursoNota.SelectedIndex = 0
            Else
                cmbCursoNota.SelectedIndex = -1
            End If
        Finally
            cargandoCombos = False
        End Try

        CargarDatosCursoYNotas()
    End Sub

    Private Sub CargarDatosCursoYNotas()
        idNotaSeleccionada = 0

        If cmbPeriodoNota.SelectedValue Is Nothing OrElse TypeOf cmbPeriodoNota.SelectedValue Is DataRowView OrElse
           cmbCursoNota.SelectedValue Is Nothing OrElse TypeOf cmbCursoNota.SelectedValue Is DataRowView Then
            cmbDocenteNota.DataSource = Nothing
            cmbEstudianteNota.DataSource = Nothing
            dgvNotas.DataSource = Nothing
            ActualizarResumen(Nothing)
            ActualizarIndicadorPesoEstudiante()
            Return
        End If

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoNota.SelectedValue)
        Dim idCurso As Integer = Convert.ToInt32(cmbCursoNota.SelectedValue)

        CargarDocentesRelacionados(idPeriodo, idCurso)
        CargarEstudiantesMatriculados(idPeriodo, idCurso)
        CargarNotasGrid(idPeriodo, idCurso)
        ActualizarIndicadorPesoEstudiante()
    End Sub

    Private Sub CargarDocentesRelacionados(idPeriodo As Integer, idCurso As Integer)
        Dim tabla As DataTable
        If PermisosService.EsDocente() AndAlso SesionService.IdDocenteVinculado > 0 Then
            tabla = EjecutarConsultaTabla(
                "SELECT IdDocente, Apellidos & ', ' & Nombres AS NombreDocente FROM Docentes WHERE IdDocente = ?",
                SesionService.IdDocenteVinculado
            )
            cmbDocenteNota.Enabled = False
        Else
            Dim consulta As String =
                "SELECT DISTINCT d.IdDocente, d.Apellidos & ', ' & d.Nombres AS NombreDocente " &
                "FROM Docentes d INNER JOIN Horarios h ON d.IdDocente = h.IdDocente " &
                "WHERE h.IdPeriodo = ? AND h.IdCurso = ? AND d.Estado = 'Activo' " &
                "ORDER BY d.Apellidos & ', ' & d.Nombres"
            tabla = EjecutarConsultaTabla(consulta, idPeriodo, idCurso)
            If tabla.Rows.Count = 0 Then
                tabla = EjecutarConsultaTabla(
                    "SELECT IdDocente, Apellidos & ', ' & Nombres AS NombreDocente " &
                    "FROM Docentes WHERE Estado = 'Activo' ORDER BY Apellidos, Nombres"
                )
            End If
            cmbDocenteNota.Enabled = True
        End If

        cmbDocenteNota.DataSource = Nothing
        cmbDocenteNota.DisplayMember = "NombreDocente"
        cmbDocenteNota.ValueMember = "IdDocente"
        cmbDocenteNota.DataSource = tabla

        If tabla.Rows.Count > 0 Then
            cmbDocenteNota.SelectedIndex = 0
        Else
            cmbDocenteNota.SelectedIndex = -1
        End If
    End Sub

    Private Sub CargarEstudiantesMatriculados(idPeriodo As Integer, idCurso As Integer)
        Dim consulta As String =
            "SELECT DISTINCT dm.IdDetalle, e.IdEstudiante, " &
            "e.CodigoEstudiante & ' - ' & e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS NombreEstudiante " &
            "FROM ((Estudiantes e " &
            "INNER JOIN Matriculas m ON e.IdEstudiante = m.IdEstudiante) " &
            "INNER JOIN DetalleMatricula dm ON m.IdMatricula = dm.IdMatricula) " &
            "WHERE m.IdPeriodo = ? AND dm.IdCurso = ? AND m.Estado <> 'Anulada' " &
            "ORDER BY e.CodigoEstudiante & ' - ' & e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres"

        cargandoCombos = True
        Try
            Dim tabla As DataTable = EjecutarConsultaTabla(consulta, idPeriodo, idCurso)
            cmbEstudianteNota.DataSource = Nothing
            cmbEstudianteNota.DisplayMember = "NombreEstudiante"
            cmbEstudianteNota.ValueMember = "IdDetalle"
            cmbEstudianteNota.DataSource = tabla

            If tabla.Rows.Count > 0 Then
                cmbEstudianteNota.SelectedIndex = 0
            Else
                cmbEstudianteNota.SelectedIndex = -1
            End If
        Finally
            cargandoCombos = False
        End Try
    End Sub

    Private Sub CargarNotasGrid(idPeriodo As Integer, idCurso As Integer)
        Try
            Dim consulta As String =
                "SELECT n.IdNota, n.IdDetalleMatricula, n.IdDocente, " &
                "e.CodigoEstudiante, " &
                "e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS Estudiante, " &
                "n.TipoEvaluacion, n.Nota, n.Porcentaje, dm.NotaFinal, dm.EstadoCurso, " &
                "n.Observacion, d.Apellidos & ', ' & d.Nombres AS Docente, n.FechaRegistro " &
                "FROM ((((Notas n " &
                "INNER JOIN DetalleMatricula dm ON n.IdDetalleMatricula = dm.IdDetalle) " &
                "INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula) " &
                "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
                "LEFT JOIN Docentes d ON n.IdDocente = d.IdDocente) " &
                "WHERE m.IdPeriodo = ? AND dm.IdCurso = ? " &
                "ORDER BY e.ApellidoPaterno, n.FechaRegistro DESC, n.IdNota DESC"

            Dim tabla As DataTable = EjecutarConsultaTabla(consulta, idPeriodo, idCurso)
            dgvNotas.DataSource = tabla
            FormatearGridNotas()
            ActualizarResumen(tabla)
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmNotas.CargarGrid", "No se pudieron cargar las calificaciones.", ex)
        End Try
    End Sub

    Private Sub FormatearGridNotas()
        If dgvNotas.Columns.Contains("IdNota") Then dgvNotas.Columns("IdNota").Visible = False
        If dgvNotas.Columns.Contains("IdDetalleMatricula") Then dgvNotas.Columns("IdDetalleMatricula").Visible = False
        If dgvNotas.Columns.Contains("IdDocente") Then dgvNotas.Columns("IdDocente").Visible = False
        If dgvNotas.Columns.Contains("CodigoEstudiante") Then dgvNotas.Columns("CodigoEstudiante").HeaderText = "Código"
        If dgvNotas.Columns.Contains("Estudiante") Then dgvNotas.Columns("Estudiante").HeaderText = "Estudiante"
        If dgvNotas.Columns.Contains("TipoEvaluacion") Then dgvNotas.Columns("TipoEvaluacion").HeaderText = "Evaluación"
        If dgvNotas.Columns.Contains("Nota") Then
            dgvNotas.Columns("Nota").HeaderText = "Nota"
            dgvNotas.Columns("Nota").DefaultCellStyle.Format = "0.00"
        End If
        If dgvNotas.Columns.Contains("Porcentaje") Then dgvNotas.Columns("Porcentaje").HeaderText = "Peso %"
        If dgvNotas.Columns.Contains("NotaFinal") Then
            dgvNotas.Columns("NotaFinal").HeaderText = "Prom. Final"
            dgvNotas.Columns("NotaFinal").DefaultCellStyle.Format = "0.00"
        End If
        If dgvNotas.Columns.Contains("EstadoCurso") Then dgvNotas.Columns("EstadoCurso").HeaderText = "Estado"
        If dgvNotas.Columns.Contains("Observacion") Then dgvNotas.Columns("Observacion").HeaderText = "Observación"
        If dgvNotas.Columns.Contains("Docente") Then dgvNotas.Columns("Docente").HeaderText = "Docente"
        If dgvNotas.Columns.Contains("FechaRegistro") Then
            dgvNotas.Columns("FechaRegistro").HeaderText = "Fecha"
            dgvNotas.Columns("FechaRegistro").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
    End Sub

    Private Sub ActualizarResumen(tabla As DataTable)
        If tabla Is Nothing OrElse tabla.Rows.Count = 0 Then
            lblTotalNotas.Text = "Total de calificaciones: 0"
            lblPromedioAcademico.Text = "Promedio académico: 0.00  "
            Return
        End If

        Dim suma As Double = 0
        Dim contador As Integer = 0
        For Each row As DataRow In tabla.Rows
            Dim val As Double = 0
            If Double.TryParse(row("Nota").ToString(), val) Then
                suma += val
                contador += 1
            End If
        Next

        Dim promedio As Double = If(contador > 0, suma / contador, 0)
        lblTotalNotas.Text = "Total de calificaciones: " & tabla.Rows.Count.ToString()
        lblPromedioAcademico.Text = "Promedio académico: " & promedio.ToString("0.00", CultureInfo.InvariantCulture) & "  "
    End Sub

    Private Sub ActualizarIndicadorPesoEstudiante()
        If lblPesoAcumulado Is Nothing Then Return
        If cmbEstudianteNota.SelectedValue Is Nothing OrElse TypeOf cmbEstudianteNota.SelectedValue Is DataRowView Then
            lblPesoAcumulado.ForeColor = ModuleEstilos.ColorGrisNeutro
            lblPesoAcumulado.Text = "Peso acumulado: 0% / 100%"
            Return
        End If

        Try
            Dim idDetalle As Integer = Convert.ToInt32(cmbEstudianteNota.SelectedValue)
            Dim dtInfo As DataTable = RepositorioGenerico.ConsultarTabla(
                "SELECT NotaFinal, EstadoCurso FROM DetalleMatricula WHERE IdDetalle = ?",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle}
            )
            Dim estadoCurso As String = If(dtInfo.Rows.Count > 0, dtInfo.Rows(0)("EstadoCurso").ToString(), "Pendiente")
            Dim notaFinal As Double = If(dtInfo.Rows.Count > 0 AndAlso Not IsDBNull(dtInfo.Rows(0)("NotaFinal")), Convert.ToDouble(dtInfo.Rows(0)("NotaFinal")), 0)
            Dim sumaPorc As Double = ObtenerSumaPorcentajes(idDetalle, 0)

            If String.Equals(estadoCurso, "Retirado", StringComparison.OrdinalIgnoreCase) Then
                lblPesoAcumulado.ForeColor = ModuleEstilos.ColorRojoEliminar
                lblPesoAcumulado.Text = $"Estado: Retirado  |  Peso acumulado: {sumaPorc:0}%"
            ElseIf sumaPorc < 100 Then
                lblPesoAcumulado.ForeColor = Color.FromArgb(180, 110, 0)
                lblPesoAcumulado.Text = $"Advertencia: Peso {sumaPorc:0}%/100%  |  Prom: {notaFinal:0.00} ({estadoCurso})"
            Else
                lblPesoAcumulado.ForeColor = If(estadoCurso = "Aprobado", ModuleEstilos.ColorVerdeConfirmar, ModuleEstilos.ColorRojoEliminar)
                lblPesoAcumulado.Text = $"Peso completo: 100%  |  Prom: {notaFinal:0.00} ({estadoCurso})"
            End If
        Catch ex As Exception
            LogService.RegistrarError("FrmNotas.ActualizarIndicadorPeso", ex)
        End Try
    End Sub

    Private Sub cmbPeriodoNota_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriodoNota.SelectedIndexChanged
        If cargandoCombos Then Return
        CargarCursosPorPeriodo()
    End Sub

    Private Sub cmbCursoNota_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCursoNota.SelectedIndexChanged
        If cargandoCombos Then Return
        CargarDatosCursoYNotas()
    End Sub

    Private Sub cmbEstudianteNota_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbEstudianteNota.SelectedIndexChanged
        If cargandoCombos Then Return
        ActualizarIndicadorPesoEstudiante()
    End Sub

    Private Function ObtenerSumaPorcentajes(idDetalle As Integer, idExcluir As Integer) As Double
        Dim res As Object = RepositorioGenerico.EjecutarEscalar(
            "SELECT SUM(Porcentaje) FROM Notas WHERE IdDetalleMatricula = ? AND IdNota <> ?",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idExcluir}
        )
        If res Is Nothing OrElse res Is DBNull.Value Then Return 0
        Return Convert.ToDouble(res)
    End Function

    Private Function EsDocenteAsignadoAlCurso(idPeriodo As Integer, idCurso As Integer, idDocente As Integer) As Boolean
        Dim totalHorarios As Integer = Convert.ToInt32(RepositorioGenerico.EjecutarEscalar(
            "SELECT COUNT(*) FROM Horarios WHERE IdPeriodo = ? AND IdCurso = ?",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPeriodo},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idCurso}
        ))
        If totalHorarios = 0 Then
            ' Si el curso aún no tiene horario asignado, permite solo si no está restringido por rol docente sin coincidencia
            Return Not PermisosService.EsDocente()
        End If

        Dim asignado As Integer = Convert.ToInt32(RepositorioGenerico.EjecutarEscalar(
            "SELECT COUNT(*) FROM Horarios WHERE IdPeriodo = ? AND IdCurso = ? AND IdDocente = ?",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPeriodo},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idCurso},
            New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idDocente}
        ))
        Return asignado > 0
    End Function

    Private Function ValidarNota(ByRef valorNota As Double, idExcluirPorcentaje As Integer) As Boolean
        If cmbPeriodoNota.SelectedIndex = -1 OrElse cmbPeriodoNota.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un periodo académico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbCursoNota.SelectedIndex = -1 OrElse cmbCursoNota.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un curso.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbDocenteNota.SelectedIndex = -1 OrElse cmbDocenteNota.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un docente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbEstudianteNota.SelectedIndex = -1 OrElse cmbEstudianteNota.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un estudiante matriculado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbTipoEvaluacion.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el tipo de evaluación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoNota.SelectedValue)
        Dim idCurso As Integer = Convert.ToInt32(cmbCursoNota.SelectedValue)
        Dim idDocente As Integer = Convert.ToInt32(cmbDocenteNota.SelectedValue)

        If PermisosService.EsDocente() Then
            If SesionService.IdDocenteVinculado > 0 AndAlso idDocente <> SesionService.IdDocenteVinculado Then
                MessageBox.Show("Solo el docente asignado al curso puede registrar o modificar calificaciones.", "Acceso docente restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        End If

        If Not EsDocenteAsignadoAlCurso(idPeriodo, idCurso, idDocente) Then
            MessageBox.Show("El docente seleccionado no figura asignado al curso en la programación de horarios del periodo.", "Docente no asignado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim textoNota As String = txtNota.Text.Trim().Replace(",", ".")
        If String.IsNullOrWhiteSpace(textoNota) Then
            MessageBox.Show("Ingrese una calificación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNota.Focus()
            Return False
        End If

        If Not Double.TryParse(textoNota, NumberStyles.Any, CultureInfo.InvariantCulture, valorNota) Then
            MessageBox.Show("La calificación debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNota.Focus()
            Return False
        End If

        If valorNota < 0 OrElse valorNota > 20 Then
            MessageBox.Show("La calificación debe estar en el rango de 0 a 20.", "Nota fuera de rango", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNota.Focus()
            Return False
        End If

        Dim porcNuevo As Double = Convert.ToDouble(nudPorcentaje.Value)
        If porcNuevo <= 0 OrElse porcNuevo > 100 Then
            MessageBox.Show("El porcentaje de evaluación debe estar entre 1% y 100%.", "Validación de porcentaje", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nudPorcentaje.Focus()
            Return False
        End If

        Dim idDetalle As Integer = Convert.ToInt32(cmbEstudianteNota.SelectedValue)
        Dim porcExistente As Double = ObtenerSumaPorcentajes(idDetalle, idExcluirPorcentaje)
        If (porcExistente + porcNuevo) > 100.0001 Then
            MessageBox.Show(
                $"La suma de porcentajes superaría el 100% (acumulado actual: {porcExistente:0}%, nuevo peso: {porcNuevo:0}%).",
                "Porcentaje superior al 100%",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
            nudPorcentaje.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function ExisteNotaDuplicada(idDetalle As Integer, tipoEval As String, idExcluir As Integer) As Boolean
        Dim consulta As String =
            "SELECT COUNT(*) FROM Notas " &
            "WHERE IdDetalleMatricula = ? AND UCase(Trim(TipoEvaluacion)) = UCase(?) AND IdNota <> ?"

        Dim res As Object = RepositorioGenerico.EjecutarEscalar(
            consulta,
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle},
            New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = tipoEval.Trim()},
            New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Public Shared Function CalcularEstadoCurso(promedioPonderado As Double, sumaPorcentajes As Double, estadoActual As String, notaMinima As Double) As String
        If String.Equals(estadoActual, "Retirado", StringComparison.OrdinalIgnoreCase) Then
            Return "Retirado"
        End If
        If sumaPorcentajes < 100.0 Then
            Return "Pendiente"
        End If
        Return If(promedioPonderado >= notaMinima, "Aprobado", "Desaprobado")
    End Function

    Private Function ActualizarNotaFinalDetalle(idDetalle As Integer) As Double
        Dim promedioPonderado As Double = 0
        Dim sumaPorcentajes As Double = 0

        Using conexion As OleDbConnection = ConexionBD.CrearConexion()
            conexion.Open()

            Dim estadoActual As String = String.Empty
            Using cmdEst As New OleDbCommand("SELECT EstadoCurso FROM DetalleMatricula WHERE IdDetalle = ?", conexion)
                cmdEst.Parameters.Add("@p1", OleDbType.Integer).Value = idDetalle
                Dim estObj As Object = cmdEst.ExecuteScalar()
                If estObj IsNot Nothing AndAlso estObj IsNot DBNull.Value Then
                    estadoActual = estObj.ToString()
                End If
            End Using

            Using cmdNotas As New OleDbCommand("SELECT Nota, Porcentaje FROM Notas WHERE IdDetalleMatricula = ?", conexion)
                cmdNotas.Parameters.Add("@p1", OleDbType.Integer).Value = idDetalle
                Using lector As OleDbDataReader = cmdNotas.ExecuteReader()
                    While lector.Read()
                        Dim n As Double = Convert.ToDouble(lector("Nota"))
                        Dim p As Double = Convert.ToDouble(lector("Porcentaje"))
                        promedioPonderado += (n * p) / 100.0
                        sumaPorcentajes += p
                    End While
                End Using
            End Using

            promedioPonderado = Math.Round(promedioPonderado, 2)
            Dim estadoCurso As String = CalcularEstadoCurso(promedioPonderado, sumaPorcentajes, estadoActual, NotaMinimaAprobatoria)

            Using cmdUpd As New OleDbCommand("UPDATE DetalleMatricula SET NotaFinal = ?, EstadoCurso = ? WHERE IdDetalle = ?", conexion)
                cmdUpd.Parameters.Add("@p1", OleDbType.Double).Value = promedioPonderado
                cmdUpd.Parameters.Add("@p2", OleDbType.VarWChar).Value = estadoCurso
                cmdUpd.Parameters.Add("@p3", OleDbType.Integer).Value = idDetalle
                cmdUpd.ExecuteNonQuery()
            End Using
        End Using

        Return sumaPorcentajes
    End Function

    Private Sub btnGuardarNota_Click(sender As Object, e As EventArgs) Handles btnGuardarNota.Click
        Dim valorNota As Double = 0
        If Not ValidarNota(valorNota, 0) Then Return

        Try
            Dim idDetalle As Integer = Convert.ToInt32(cmbEstudianteNota.SelectedValue)
            Dim idDocente As Integer = Convert.ToInt32(cmbDocenteNota.SelectedValue)
            Dim tipoEval As String = cmbTipoEvaluacion.Text

            If ExisteNotaDuplicada(idDetalle, tipoEval, 0) Then
                MessageBox.Show("Ya existe una calificación registrada para este estudiante, curso y evaluación.", "Nota duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim consulta As String =
                "INSERT INTO Notas (IdDetalleMatricula, TipoEvaluacion, Nota, Porcentaje, FechaRegistro, IdDocente, Observacion) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?)"

            RepositorioGenerico.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = tipoEval},
                New OleDbParameter("@p3", OleDbType.Double) With {.Value = valorNota},
                New OleDbParameter("@p4", OleDbType.Double) With {.Value = Convert.ToDouble(nudPorcentaje.Value)},
                New OleDbParameter("@p5", OleDbType.Date) With {.Value = DateTime.Now},
                New OleDbParameter("@p6", OleDbType.Integer) With {.Value = idDocente},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = txtObservacionNota.Text.Trim()}
            )

            Dim sumaPorc As Double = ActualizarNotaFinalDetalle(idDetalle)
            Dim msg As String = "Calificación registrada correctamente."
            If sumaPorc < 100 Then
                msg &= Environment.NewLine & $"Advertencia: el porcentaje acumulado del estudiante es {sumaPorc:0}% (aún no llega al 100%; estado: Pendiente)."
            End If
            MessageBox.Show(msg, "Proceso completado", MessageBoxButtons.OK, If(sumaPorc < 100, MessageBoxIcon.Warning, MessageBoxIcon.Information))

            CargarNotasGrid(Convert.ToInt32(cmbPeriodoNota.SelectedValue), Convert.ToInt32(cmbCursoNota.SelectedValue))
            ActualizarIndicadorPesoEstudiante()
            LimpiarCampos()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmNotas.Guardar", "No se pudo guardar la calificación.", ex)
        End Try
    End Sub

    Private Sub btnModificarNota_Click(sender As Object, e As EventArgs) Handles btnModificarNota.Click
        If idNotaSeleccionada = 0 Then
            MessageBox.Show("Seleccione una calificación de la tabla para modificar.", "Modificar nota", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim valorNota As Double = 0
        If Not ValidarNota(valorNota, idNotaSeleccionada) Then Return

        Try
            Dim idDetalle As Integer = Convert.ToInt32(cmbEstudianteNota.SelectedValue)
            Dim idDocente As Integer = Convert.ToInt32(cmbDocenteNota.SelectedValue)
            Dim tipoEval As String = cmbTipoEvaluacion.Text

            If ExisteNotaDuplicada(idDetalle, tipoEval, idNotaSeleccionada) Then
                MessageBox.Show("Ya existe otra calificación para este estudiante, curso y evaluación.", "Nota duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim consulta As String =
                "UPDATE Notas SET IdDetalleMatricula = ?, TipoEvaluacion = ?, Nota = ?, Porcentaje = ?, " &
                "FechaRegistro = ?, IdDocente = ?, Observacion = ? WHERE IdNota = ?"

            RepositorioGenerico.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = tipoEval},
                New OleDbParameter("@p3", OleDbType.Double) With {.Value = valorNota},
                New OleDbParameter("@p4", OleDbType.Double) With {.Value = Convert.ToDouble(nudPorcentaje.Value)},
                New OleDbParameter("@p5", OleDbType.Date) With {.Value = DateTime.Now},
                New OleDbParameter("@p6", OleDbType.Integer) With {.Value = idDocente},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = txtObservacionNota.Text.Trim()},
                New OleDbParameter("@p8", OleDbType.Integer) With {.Value = idNotaSeleccionada}
            )

            Dim sumaPorc As Double = ActualizarNotaFinalDetalle(idDetalle)
            Dim msg As String = "Calificación modificada correctamente."
            If sumaPorc < 100 Then
                msg &= Environment.NewLine & $"Advertencia: el porcentaje acumulado es {sumaPorc:0}% (aún no alcanza el 100%)."
            End If
            MessageBox.Show(msg, "Proceso completado", MessageBoxButtons.OK, If(sumaPorc < 100, MessageBoxIcon.Warning, MessageBoxIcon.Information))

            CargarNotasGrid(Convert.ToInt32(cmbPeriodoNota.SelectedValue), Convert.ToInt32(cmbCursoNota.SelectedValue))
            ActualizarIndicadorPesoEstudiante()
            LimpiarCampos()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmNotas.Modificar", "No se pudo modificar la calificación.", ex)
        End Try
    End Sub

    Private Sub btnEliminarNota_Click(sender As Object, e As EventArgs) Handles btnEliminarNota.Click
        If idNotaSeleccionada = 0 Then
            MessageBox.Show("Seleccione una calificación de la tabla para eliminar.", "Eliminar nota", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Está seguro de que desea eliminar la calificación seleccionada?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim idDetalle As Integer = 0
            If cmbEstudianteNota.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbEstudianteNota.SelectedValue Is DataRowView Then
                idDetalle = Convert.ToInt32(cmbEstudianteNota.SelectedValue)
            End If

            RepositorioGenerico.EjecutarComando(
                "DELETE FROM Notas WHERE IdNota = ?",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idNotaSeleccionada}
            )

            If idDetalle > 0 Then ActualizarNotaFinalDetalle(idDetalle)
            MessageBox.Show("Calificación eliminada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)

            CargarNotasGrid(Convert.ToInt32(cmbPeriodoNota.SelectedValue), Convert.ToInt32(cmbCursoNota.SelectedValue))
            ActualizarIndicadorPesoEstudiante()
            LimpiarCampos()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmNotas.Eliminar", "No se pudo eliminar la calificación.", ex)
        End Try
    End Sub

    Private Sub btnMarcarRetirado_Click(sender As Object, e As EventArgs)
        If cmbEstudianteNota.SelectedValue Is Nothing OrElse TypeOf cmbEstudianteNota.SelectedValue Is DataRowView Then
            MessageBox.Show("Seleccione un estudiante matriculado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idDetalle As Integer = Convert.ToInt32(cmbEstudianteNota.SelectedValue)
        If MessageBox.Show("¿Desea marcar al estudiante seleccionado como 'Retirado' en este curso?", "Confirmar estado Retirado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            RepositorioGenerico.EjecutarComando(
                "UPDATE DetalleMatricula SET EstadoCurso = 'Retirado' WHERE IdDetalle = ?",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle}
            )
            MessageBox.Show("El estado del estudiante en el curso se actualizó a 'Retirado'.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarNotasGrid(Convert.ToInt32(cmbPeriodoNota.SelectedValue), Convert.ToInt32(cmbCursoNota.SelectedValue))
            ActualizarIndicadorPesoEstudiante()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmNotas.MarcarRetirado", "No se pudo actualizar el estado del curso.", ex)
        End Try
    End Sub

    Private Sub dgvNotas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvNotas.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvNotas.Rows(e.RowIndex)
            idNotaSeleccionada = Convert.ToInt32(fila.Cells("IdNota").Value)

            If fila.Cells("IdDetalleMatricula").Value IsNot Nothing AndAlso Not IsDBNull(fila.Cells("IdDetalleMatricula").Value) Then
                cmbEstudianteNota.SelectedValue = Convert.ToInt32(fila.Cells("IdDetalleMatricula").Value)
            End If

            If fila.Cells("IdDocente").Value IsNot Nothing AndAlso Not IsDBNull(fila.Cells("IdDocente").Value) AndAlso cmbDocenteNota.Enabled Then
                cmbDocenteNota.SelectedValue = Convert.ToInt32(fila.Cells("IdDocente").Value)
            End If

            Dim tipo As String = fila.Cells("TipoEvaluacion").Value.ToString()
            If cmbTipoEvaluacion.Items.Contains(tipo) Then
                cmbTipoEvaluacion.Text = tipo
            End If

            txtNota.Text = fila.Cells("Nota").Value.ToString()

            Dim porc As Decimal = 25
            If Decimal.TryParse(fila.Cells("Porcentaje").Value.ToString(), porc) Then
                nudPorcentaje.Value = Math.Max(nudPorcentaje.Minimum, Math.Min(nudPorcentaje.Maximum, porc))
            End If

            txtObservacionNota.Text = If(IsDBNull(fila.Cells("Observacion").Value), "", fila.Cells("Observacion").Value.ToString())
            ActualizarIndicadorPesoEstudiante()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmNotas.Seleccionar", "No se pudo seleccionar la calificación.", ex)
        End Try
    End Sub

    Private Sub LimpiarCampos()
        idNotaSeleccionada = 0
        txtNota.Clear()
        txtObservacionNota.Clear()
        nudPorcentaje.Value = 25
        If cmbTipoEvaluacion.Items.Count > 3 Then
            cmbTipoEvaluacion.SelectedIndex = 3
        End If
        txtNota.Focus()
    End Sub

    Private Sub btnLimpiarNota_Click(sender As Object, e As EventArgs) Handles btnLimpiarNota.Click
        LimpiarCampos()
    End Sub

    Private Sub btnCerrarNotas_Click(sender As Object, e As EventArgs) Handles btnCerrarNotas.Click
        Me.Close()
    End Sub

End Class
