Imports System.Data.OleDb

''' <summary>
''' Módulo de asistencia estudiantil.
''' Estrategia oficial: utiliza la tabla AsistenciaEstudiantil como fuente principal
''' (por estudiante, curso, periodo y fecha), evitando duplicar registros en Asistencias.
''' </summary>
Public Class FrmAsistencia

    Private cargandoCombos As Boolean = False
    Private idAsistenciaSeleccionada As Integer = 0

    Private Sub FrmAsistencia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not PermisosService.ValidarAccesoFormulario(ModuloSistema.AsistenciaEstudiantil, "Control de Asistencia") Then
            Me.Close()
            Return
        End If

        Try
            ConfigurarControles()
            CargarEstadosAsistencia()
            CargarPeriodos()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmAsistencia.Load", "No se pudo cargar el módulo de asistencia.", ex)
        End Try
    End Sub

    Private Sub ConfigurarControles()
        dgvEstudiantesAsistencia.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEstudiantesAsistencia.MultiSelect = False
        dgvEstudiantesAsistencia.ReadOnly = True
        dgvEstudiantesAsistencia.AllowUserToAddRows = False
        dgvEstudiantesAsistencia.AllowUserToDeleteRows = False
        dgvEstudiantesAsistencia.AutoGenerateColumns = True
        dgvEstudiantesAsistencia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvEstudiantesAsistencia.ColumnHeadersHeight = 34
        dtpFechaAsistencia.Value = DateTime.Today
    End Sub

    Private Sub CargarEstadosAsistencia()
        cmbEstadoAsistencia.Items.Clear()
        cmbEstadoAsistencia.Items.AddRange(New Object() {"Presente", "Tardanza", "Falta", "Justificado"})
        cmbEstadoAsistencia.SelectedIndex = 0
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

            cmbPeriodoAsistencia.DataSource = Nothing
            cmbPeriodoAsistencia.DisplayMember = "NombrePeriodo"
            cmbPeriodoAsistencia.ValueMember = "IdPeriodo"
            cmbPeriodoAsistencia.DataSource = tabla

            If tabla.Rows.Count > 0 Then
                Dim indiceEnCurso As Integer = 0
                For i As Integer = 0 To tabla.Rows.Count - 1
                    If String.Equals(tabla.Rows(i)("Estado").ToString().Trim(), "En curso", StringComparison.OrdinalIgnoreCase) Then
                        indiceEnCurso = i
                        Exit For
                    End If
                Next
                cmbPeriodoAsistencia.SelectedIndex = indiceEnCurso
            Else
                cmbPeriodoAsistencia.SelectedIndex = -1
            End If
        Finally
            cargandoCombos = False
        End Try

        CargarCursosPorPeriodo()
    End Sub

    Private Sub CargarCursosPorPeriodo()
        cargandoCombos = True
        Try
            cmbCursoAsistencia.DataSource = Nothing
            cmbDocenteAsistencia.DataSource = Nothing
            cmbEstudianteAsistencia.DataSource = Nothing

            If cmbPeriodoAsistencia.SelectedValue Is Nothing OrElse TypeOf cmbPeriodoAsistencia.SelectedValue Is DataRowView Then
                dgvEstudiantesAsistencia.DataSource = Nothing
                lblTotalAsistencias.Text = "Total de registros: 0  "
                Return
            End If

            Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoAsistencia.SelectedValue)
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

            cmbCursoAsistencia.DisplayMember = "NombreMostrar"
            cmbCursoAsistencia.ValueMember = "IdCurso"
            cmbCursoAsistencia.DataSource = tabla

            If tabla.Rows.Count > 0 Then
                cmbCursoAsistencia.SelectedIndex = 0
            Else
                cmbCursoAsistencia.SelectedIndex = -1
            End If
        Finally
            cargandoCombos = False
        End Try

        CargarDocentesYEstudiantes()
    End Sub

    Private Sub CargarDocentesYEstudiantes()
        idAsistenciaSeleccionada = 0

        If cmbPeriodoAsistencia.SelectedValue Is Nothing OrElse TypeOf cmbPeriodoAsistencia.SelectedValue Is DataRowView OrElse
           cmbCursoAsistencia.SelectedValue Is Nothing OrElse TypeOf cmbCursoAsistencia.SelectedValue Is DataRowView Then
            cmbDocenteAsistencia.DataSource = Nothing
            cmbEstudianteAsistencia.DataSource = Nothing
            dgvEstudiantesAsistencia.DataSource = Nothing
            lblTotalAsistencias.Text = "Total de registros: 0  "
            Return
        End If

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoAsistencia.SelectedValue)
        Dim idCurso As Integer = Convert.ToInt32(cmbCursoAsistencia.SelectedValue)

        CargarDocentesRelacionados(idPeriodo, idCurso)
        CargarEstudiantesMatriculados(idPeriodo, idCurso)
        CargarAsistenciasGrid(idPeriodo, idCurso)
    End Sub

    Private Sub CargarDocentesRelacionados(idPeriodo As Integer, idCurso As Integer)
        Dim tabla As DataTable
        If PermisosService.EsDocente() AndAlso SesionService.IdDocenteVinculado > 0 Then
            tabla = EjecutarConsultaTabla(
                "SELECT IdDocente, Apellidos & ', ' & Nombres AS NombreDocente FROM Docentes WHERE IdDocente = ?",
                SesionService.IdDocenteVinculado
            )
            cmbDocenteAsistencia.Enabled = False
        Else
            Dim consultaRelacionados As String =
                "SELECT DISTINCT d.IdDocente, d.Apellidos & ', ' & d.Nombres AS NombreDocente " &
                "FROM Docentes d INNER JOIN Horarios h ON d.IdDocente = h.IdDocente " &
                "WHERE h.IdPeriodo = ? AND h.IdCurso = ? AND d.Estado = 'Activo' " &
                "ORDER BY d.Apellidos & ', ' & d.Nombres"
            tabla = EjecutarConsultaTabla(consultaRelacionados, idPeriodo, idCurso)
            If tabla.Rows.Count = 0 Then
                tabla = EjecutarConsultaTabla(
                    "SELECT IdDocente, Apellidos & ', ' & Nombres AS NombreDocente " &
                    "FROM Docentes WHERE Estado = 'Activo' ORDER BY Apellidos, Nombres"
                )
            End If
            cmbDocenteAsistencia.Enabled = True
        End If

        cmbDocenteAsistencia.DataSource = Nothing
        cmbDocenteAsistencia.DisplayMember = "NombreDocente"
        cmbDocenteAsistencia.ValueMember = "IdDocente"
        cmbDocenteAsistencia.DataSource = tabla

        If tabla.Rows.Count > 0 Then
            cmbDocenteAsistencia.SelectedIndex = 0
        Else
            cmbDocenteAsistencia.SelectedIndex = -1
        End If
    End Sub

    Private Function ObtenerEstudiantesMatriculados(idPeriodo As Integer, idCurso As Integer) As DataTable
        Dim consulta As String =
            "SELECT DISTINCT e.IdEstudiante, e.CodigoEstudiante, " &
            "e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS NombreEstudiante " &
            "FROM ((Estudiantes e " &
            "INNER JOIN Matriculas m ON e.IdEstudiante = m.IdEstudiante) " &
            "INNER JOIN DetalleMatricula dm ON m.IdMatricula = dm.IdMatricula) " &
            "WHERE m.IdPeriodo = ? AND dm.IdCurso = ? AND m.Estado <> 'Anulada' " &
            "ORDER BY e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres"

        Return EjecutarConsultaTabla(consulta, idPeriodo, idCurso)
    End Function

    Private Sub CargarEstudiantesMatriculados(idPeriodo As Integer, idCurso As Integer)
        Dim tabla As DataTable = ObtenerEstudiantesMatriculados(idPeriodo, idCurso)
        cmbEstudianteAsistencia.DataSource = Nothing
        cmbEstudianteAsistencia.DisplayMember = "NombreEstudiante"
        cmbEstudianteAsistencia.ValueMember = "IdEstudiante"
        cmbEstudianteAsistencia.DataSource = tabla

        If tabla.Rows.Count > 0 Then
            cmbEstudianteAsistencia.SelectedIndex = 0
        Else
            cmbEstudianteAsistencia.SelectedIndex = -1
        End If
    End Sub

    Private Sub CargarAsistenciasGrid(idPeriodo As Integer, idCurso As Integer)
        Try
            If chkFiltrarFecha.Checked Then
                Dim fechaSeleccionada As Date = dtpFechaAsistencia.Value.Date
                Dim estudiantes As DataTable = ObtenerEstudiantesMatriculados(idPeriodo, idCurso)

                Dim consultaAsist As String =
                    "SELECT a.IdAsistenciaEst, a.IdEstudiante, a.IdDocente, " &
                    "d.Apellidos & ', ' & d.Nombres AS Docente, a.Fecha, a.EstadoAsistencia, a.Observacion " &
                    "FROM AsistenciaEstudiantil a " &
                    "LEFT JOIN Docentes d ON a.IdDocente = d.IdDocente " &
                    "WHERE a.IdPeriodo = ? AND a.IdCurso = ? AND a.Fecha >= ? AND a.Fecha < ?"

                Dim tablaAsist As DataTable = RepositorioGenerico.ConsultarTabla(
                    consultaAsist,
                    New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPeriodo},
                    New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idCurso},
                    New OleDbParameter("@p3", OleDbType.Date) With {.Value = fechaSeleccionada},
                    New OleDbParameter("@p4", OleDbType.Date) With {.Value = fechaSeleccionada.AddDays(1)}
                )

                Dim combinada As New DataTable()
                combinada.Columns.Add("IdAsistenciaEst", GetType(Integer))
                combinada.Columns.Add("IdEstudiante", GetType(Integer))
                combinada.Columns.Add("IdDocente", GetType(Integer))
                combinada.Columns.Add("CodigoEstudiante", GetType(String))
                combinada.Columns.Add("Estudiante", GetType(String))
                combinada.Columns.Add("Docente", GetType(String))
                combinada.Columns.Add("Fecha", GetType(DateTime))
                combinada.Columns.Add("EstadoAsistencia", GetType(String))
                combinada.Columns.Add("Observacion", GetType(String))

                For Each estRow As DataRow In estudiantes.Rows
                    Dim idEst As Integer = Convert.ToInt32(estRow("IdEstudiante"))
                    Dim matches() As DataRow = tablaAsist.Select("IdEstudiante = " & idEst.ToString())
                    If matches.Length > 0 Then
                        For Each m As DataRow In matches
                            Dim idDoc As Integer = If(IsDBNull(m("IdDocente")), 0, Convert.ToInt32(m("IdDocente")))
                            combinada.Rows.Add(
                                Convert.ToInt32(m("IdAsistenciaEst")),
                                idEst,
                                idDoc,
                                estRow("CodigoEstudiante").ToString(),
                                estRow("NombreEstudiante").ToString(),
                                m("Docente").ToString(),
                                Convert.ToDateTime(m("Fecha")),
                                m("EstadoAsistencia").ToString(),
                                m("Observacion").ToString()
                            )
                        Next
                    Else
                        combinada.Rows.Add(
                            0,
                            idEst,
                            0,
                            estRow("CodigoEstudiante").ToString(),
                            estRow("NombreEstudiante").ToString(),
                            "",
                            fechaSeleccionada,
                            "Sin registrar",
                            ""
                        )
                    End If
                Next

                dgvEstudiantesAsistencia.DataSource = combinada
                lblTotalAsistencias.Text = "Estudiantes en curso: " & estudiantes.Rows.Count.ToString() & "  "
            Else
                Dim consultaHistorial As String =
                    "SELECT a.IdAsistenciaEst, a.IdEstudiante, a.IdDocente, " &
                    "e.CodigoEstudiante, " &
                    "e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS Estudiante, " &
                    "d.Apellidos & ', ' & d.Nombres AS Docente, " &
                    "a.Fecha, a.EstadoAsistencia, a.Observacion " &
                    "FROM ((AsistenciaEstudiantil a " &
                    "INNER JOIN Estudiantes e ON a.IdEstudiante = e.IdEstudiante) " &
                    "LEFT JOIN Docentes d ON a.IdDocente = d.IdDocente) " &
                    "WHERE a.IdPeriodo = ? AND a.IdCurso = ? " &
                    "ORDER BY a.Fecha DESC, a.IdAsistenciaEst DESC"

                Dim historial As DataTable = EjecutarConsultaTabla(consultaHistorial, idPeriodo, idCurso)
                dgvEstudiantesAsistencia.DataSource = historial
                lblTotalAsistencias.Text = "Total de registros: " & historial.Rows.Count.ToString() & "  "
            End If

            FormatearGridAsistencia()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmAsistencia.CargarGrid", "No se pudieron cargar las asistencias.", ex)
        End Try
    End Sub

    Private Sub FormatearGridAsistencia()
        If dgvEstudiantesAsistencia.Columns.Contains("IdAsistenciaEst") Then dgvEstudiantesAsistencia.Columns("IdAsistenciaEst").Visible = False
        If dgvEstudiantesAsistencia.Columns.Contains("IdEstudiante") Then dgvEstudiantesAsistencia.Columns("IdEstudiante").Visible = False
        If dgvEstudiantesAsistencia.Columns.Contains("IdDocente") Then dgvEstudiantesAsistencia.Columns("IdDocente").Visible = False
        If dgvEstudiantesAsistencia.Columns.Contains("CodigoEstudiante") Then dgvEstudiantesAsistencia.Columns("CodigoEstudiante").HeaderText = "Código"
        If dgvEstudiantesAsistencia.Columns.Contains("Estudiante") Then dgvEstudiantesAsistencia.Columns("Estudiante").HeaderText = "Estudiante"
        If dgvEstudiantesAsistencia.Columns.Contains("Docente") Then dgvEstudiantesAsistencia.Columns("Docente").HeaderText = "Docente"
        If dgvEstudiantesAsistencia.Columns.Contains("Fecha") Then
            dgvEstudiantesAsistencia.Columns("Fecha").HeaderText = "Fecha"
            dgvEstudiantesAsistencia.Columns("Fecha").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
        If dgvEstudiantesAsistencia.Columns.Contains("EstadoAsistencia") Then dgvEstudiantesAsistencia.Columns("EstadoAsistencia").HeaderText = "Estado"
        If dgvEstudiantesAsistencia.Columns.Contains("Observacion") Then dgvEstudiantesAsistencia.Columns("Observacion").HeaderText = "Observación"
    End Sub

    Private Sub cmbPeriodoAsistencia_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriodoAsistencia.SelectedIndexChanged
        If cargandoCombos Then Return
        CargarCursosPorPeriodo()
    End Sub

    Private Sub cmbCursoAsistencia_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCursoAsistencia.SelectedIndexChanged
        If cargandoCombos Then Return
        CargarDocentesYEstudiantes()
    End Sub

    Private Sub dtpFechaAsistencia_ValueChanged(sender As Object, e As EventArgs) Handles dtpFechaAsistencia.ValueChanged
        If cargandoCombos Then Return
        If chkFiltrarFecha.Checked AndAlso
           cmbPeriodoAsistencia.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbPeriodoAsistencia.SelectedValue Is DataRowView AndAlso
           cmbCursoAsistencia.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbCursoAsistencia.SelectedValue Is DataRowView Then
            CargarAsistenciasGrid(Convert.ToInt32(cmbPeriodoAsistencia.SelectedValue), Convert.ToInt32(cmbCursoAsistencia.SelectedValue))
        End If
    End Sub

    Private Sub chkFiltrarFecha_CheckedChanged(sender As Object, e As EventArgs) Handles chkFiltrarFecha.CheckedChanged
        If cargandoCombos Then Return
        If cmbPeriodoAsistencia.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbPeriodoAsistencia.SelectedValue Is DataRowView AndAlso
           cmbCursoAsistencia.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbCursoAsistencia.SelectedValue Is DataRowView Then
            CargarAsistenciasGrid(Convert.ToInt32(cmbPeriodoAsistencia.SelectedValue), Convert.ToInt32(cmbCursoAsistencia.SelectedValue))
        End If
    End Sub

    Private Function ValidarAsistencia() As Boolean
        If cmbPeriodoAsistencia.SelectedIndex = -1 OrElse cmbPeriodoAsistencia.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un periodo académico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbCursoAsistencia.SelectedIndex = -1 OrElse cmbCursoAsistencia.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un curso.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbDocenteAsistencia.SelectedIndex = -1 OrElse cmbDocenteAsistencia.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un docente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbEstudianteAsistencia.SelectedIndex = -1 OrElse cmbEstudianteAsistencia.SelectedValue Is Nothing Then
            MessageBox.Show("No hay estudiantes matriculados seleccionados para este curso y periodo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbEstadoAsistencia.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el estado de asistencia.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If PermisosService.EsDocente() AndAlso SesionService.IdDocenteVinculado > 0 Then
            Dim idDocSel As Integer = Convert.ToInt32(cmbDocenteAsistencia.SelectedValue)
            If idDocSel <> SesionService.IdDocenteVinculado Then
                MessageBox.Show("Solo puede registrar asistencia en los cursos asignados a su usuario docente.", "Permiso docente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        End If

        Return True
    End Function

    Public Shared Function ExisteAsistenciaFecha(idEstudiante As Integer, idCurso As Integer, idPeriodo As Integer, fecha As Date, idExcluir As Integer) As Boolean
        Dim consulta As String =
            "SELECT COUNT(*) FROM AsistenciaEstudiantil " &
            "WHERE IdEstudiante = ? AND IdCurso = ? AND IdPeriodo = ? AND Fecha >= ? AND Fecha < ? AND IdAsistenciaEst <> ?"

        Dim res As Object = RepositorioGenerico.EjecutarEscalar(
            consulta,
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEstudiante},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idCurso},
            New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idPeriodo},
            New OleDbParameter("@p4", OleDbType.Date) With {.Value = fecha.Date},
            New OleDbParameter("@p5", OleDbType.Date) With {.Value = fecha.Date.AddDays(1)},
            New OleDbParameter("@p6", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Private Sub btnGuardarAsistencia_Click(sender As Object, e As EventArgs) Handles btnGuardarAsistencia.Click
        If Not ValidarAsistencia() Then Return

        Try
            Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoAsistencia.SelectedValue)
            Dim idCurso As Integer = Convert.ToInt32(cmbCursoAsistencia.SelectedValue)
            Dim idDocente As Integer = Convert.ToInt32(cmbDocenteAsistencia.SelectedValue)
            Dim idEstudiante As Integer = Convert.ToInt32(cmbEstudianteAsistencia.SelectedValue)
            Dim fecha As Date = dtpFechaAsistencia.Value.Date

            If ExisteAsistenciaFecha(idEstudiante, idCurso, idPeriodo, fecha, 0) Then
                MessageBox.Show("Ya existe un registro de asistencia para este estudiante, curso y fecha. Utilice 'Modificar'.", "Asistencia duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim consulta As String =
                "INSERT INTO AsistenciaEstudiantil " &
                "(IdEstudiante, IdCurso, IdPeriodo, IdDocente, Fecha, EstadoAsistencia, Observacion, IdUsuarioRegistro) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?, ?)"

            RepositorioGenerico.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEstudiante},
                New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idCurso},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idPeriodo},
                New OleDbParameter("@p4", OleDbType.Integer) With {.Value = idDocente},
                New OleDbParameter("@p5", OleDbType.Date) With {.Value = fecha},
                New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = cmbEstadoAsistencia.Text},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = txtObservacionAsistencia.Text.Trim()},
                New OleDbParameter("@p8", OleDbType.Integer) With {.Value = If(SesionService.IdUsuarioActual > 0, CObj(SesionService.IdUsuarioActual), DBNull.Value)}
            )

            MessageBox.Show("Asistencia registrada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAsistenciasGrid(idPeriodo, idCurso)
            LimpiarCamposDetalle()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmAsistencia.Guardar", "No se pudo guardar la asistencia.", ex)
        End Try
    End Sub

    Private Sub btnModificarAsistencia_Click(sender As Object, e As EventArgs) Handles btnModificarAsistencia.Click
        If idAsistenciaSeleccionada = 0 Then
            MessageBox.Show("Seleccione un registro de asistencia existente en la tabla para modificar.", "Modificar asistencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidarAsistencia() Then Return

        Try
            Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoAsistencia.SelectedValue)
            Dim idCurso As Integer = Convert.ToInt32(cmbCursoAsistencia.SelectedValue)
            Dim idDocente As Integer = Convert.ToInt32(cmbDocenteAsistencia.SelectedValue)
            Dim idEstudiante As Integer = Convert.ToInt32(cmbEstudianteAsistencia.SelectedValue)
            Dim fecha As Date = dtpFechaAsistencia.Value.Date

            If ExisteAsistenciaFecha(idEstudiante, idCurso, idPeriodo, fecha, idAsistenciaSeleccionada) Then
                MessageBox.Show("Ya existe otro registro de asistencia para ese estudiante en la fecha seleccionada.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim consulta As String =
                "UPDATE AsistenciaEstudiantil SET " &
                "IdEstudiante = ?, IdCurso = ?, IdPeriodo = ?, IdDocente = ?, Fecha = ?, " &
                "EstadoAsistencia = ?, Observacion = ?, IdUsuarioRegistro = ? " &
                "WHERE IdAsistenciaEst = ?"

            RepositorioGenerico.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEstudiante},
                New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idCurso},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idPeriodo},
                New OleDbParameter("@p4", OleDbType.Integer) With {.Value = idDocente},
                New OleDbParameter("@p5", OleDbType.Date) With {.Value = fecha},
                New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = cmbEstadoAsistencia.Text},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = txtObservacionAsistencia.Text.Trim()},
                New OleDbParameter("@p8", OleDbType.Integer) With {.Value = If(SesionService.IdUsuarioActual > 0, CObj(SesionService.IdUsuarioActual), DBNull.Value)},
                New OleDbParameter("@p9", OleDbType.Integer) With {.Value = idAsistenciaSeleccionada}
            )

            MessageBox.Show("Asistencia modificada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAsistenciasGrid(idPeriodo, idCurso)
            LimpiarCamposDetalle()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmAsistencia.Modificar", "No se pudo modificar la asistencia.", ex)
        End Try
    End Sub

    Private Sub btnEliminarAsistencia_Click(sender As Object, e As EventArgs) Handles btnEliminarAsistencia.Click
        If idAsistenciaSeleccionada = 0 Then
            MessageBox.Show("Seleccione un registro de asistencia guardado en la tabla para eliminar.", "Eliminar asistencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Está seguro de que desea eliminar el registro de asistencia seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            RepositorioGenerico.EjecutarComando(
                "DELETE FROM AsistenciaEstudiantil WHERE IdAsistenciaEst = ?",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idAsistenciaSeleccionada}
            )

            MessageBox.Show("Registro de asistencia eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoAsistencia.SelectedValue)
            Dim idCurso As Integer = Convert.ToInt32(cmbCursoAsistencia.SelectedValue)
            CargarAsistenciasGrid(idPeriodo, idCurso)
            LimpiarCamposDetalle()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmAsistencia.Eliminar", "No se pudo eliminar la asistencia.", ex)
        End Try
    End Sub

    Private Sub dgvEstudiantesAsistencia_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEstudiantesAsistencia.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvEstudiantesAsistencia.Rows(e.RowIndex)
            idAsistenciaSeleccionada = Convert.ToInt32(fila.Cells("IdAsistenciaEst").Value)

            Dim idEstudiante As Integer = Convert.ToInt32(fila.Cells("IdEstudiante").Value)
            cmbEstudianteAsistencia.SelectedValue = idEstudiante

            If fila.Cells("IdDocente").Value IsNot Nothing AndAlso Not IsDBNull(fila.Cells("IdDocente").Value) Then
                Dim idDocente As Integer = Convert.ToInt32(fila.Cells("IdDocente").Value)
                If idDocente > 0 AndAlso cmbDocenteAsistencia.Enabled Then
                    cmbDocenteAsistencia.SelectedValue = idDocente
                End If
            End If

            If fila.Cells("Fecha").Value IsNot Nothing AndAlso Not IsDBNull(fila.Cells("Fecha").Value) Then
                dtpFechaAsistencia.Value = Convert.ToDateTime(fila.Cells("Fecha").Value)
            End If

            Dim estado As String = fila.Cells("EstadoAsistencia").Value.ToString()
            If cmbEstadoAsistencia.Items.Contains(estado) Then
                cmbEstadoAsistencia.Text = estado
            Else
                cmbEstadoAsistencia.SelectedIndex = 0
            End If

            txtObservacionAsistencia.Text = fila.Cells("Observacion").Value.ToString()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmAsistencia.Seleccionar", "No se pudo seleccionar la fila.", ex)
        End Try
    End Sub

    Private Sub LimpiarCamposDetalle()
        idAsistenciaSeleccionada = 0
        If cmbEstadoAsistencia.Items.Count > 0 Then cmbEstadoAsistencia.SelectedIndex = 0
        txtObservacionAsistencia.Clear()
    End Sub

    Private Sub btnLimpiarAsistencia_Click(sender As Object, e As EventArgs) Handles btnLimpiarAsistencia.Click
        LimpiarCamposDetalle()
        dtpFechaAsistencia.Value = DateTime.Today
        If cmbPeriodoAsistencia.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbPeriodoAsistencia.SelectedValue Is DataRowView AndAlso
           cmbCursoAsistencia.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbCursoAsistencia.SelectedValue Is DataRowView Then
            CargarAsistenciasGrid(Convert.ToInt32(cmbPeriodoAsistencia.SelectedValue), Convert.ToInt32(cmbCursoAsistencia.SelectedValue))
        End If
    End Sub

    Private Sub btnCerrarAsistencia_Click(sender As Object, e As EventArgs) Handles btnCerrarAsistencia.Click
        Me.Close()
    End Sub

End Class
