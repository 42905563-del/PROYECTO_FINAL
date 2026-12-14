Imports System.ComponentModel
Imports System.Data.OleDb

Public Class FrmConsultas
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property TipoConsultaInicial As String = "Estudiantes"

    Private cargando As Boolean = False

    Private Sub FrmConsultas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not PermisosService.ValidarAccesoFormulario(ModuloSistema.ConsultasGenerales, "Consultas Generales") Then
            Me.Close()
            Return
        End If

        cargando = True
        cmbTipoConsulta.Items.Clear()
        If PermisosService.EsEstudiante() Then
            cmbTipoConsulta.Items.AddRange(New Object() {"Estudiantes", "Matrículas", "Pagos", "Horarios", "Asistencia", "Calificaciones"})
        ElseIf PermisosService.EsDocente() Then
            cmbTipoConsulta.Items.AddRange(New Object() {"Estudiantes", "Cursos", "Horarios", "Asistencia", "Calificaciones"})
        Else
            cmbTipoConsulta.Items.AddRange(New Object() {"Estudiantes", "Docentes", "Carreras", "Cursos", "Matrículas", "Pagos", "Horarios", "Asistencia", "Calificaciones"})
        End If

        If cmbTipoConsulta.Items.Contains(TipoConsultaInicial) Then
            cmbTipoConsulta.SelectedItem = TipoConsultaInicial
        ElseIf cmbTipoConsulta.Items.Count > 0 Then
            cmbTipoConsulta.SelectedIndex = 0
        End If
        cargando = False

        EjecutarConsulta()
    End Sub

    Private Sub cmbTipoConsulta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTipoConsulta.SelectedIndexChanged
        If Not cargando Then EjecutarConsulta()
    End Sub

    Private Sub btnBuscarConsulta_Click(sender As Object, e As EventArgs) Handles btnBuscarConsulta.Click
        EjecutarConsulta()
    End Sub

    Private Sub txtBuscarConsulta_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscarConsulta.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            EjecutarConsulta()
        End If
    End Sub

    Private Sub btnLimpiarConsulta_Click(sender As Object, e As EventArgs) Handles btnLimpiarConsulta.Click
        txtBuscarConsulta.Clear()
        EjecutarConsulta()
    End Sub

    Private Sub EjecutarConsulta()
        If cmbTipoConsulta.SelectedItem Is Nothing Then Return
        Dim tipo As String = cmbTipoConsulta.SelectedItem.ToString()
        Dim filtro As String = txtBuscarConsulta.Text.Trim()
        Dim dt As DataTable = Nothing

        Dim esEst As Boolean = PermisosService.EsEstudiante()
        Dim idEst As Integer = SesionService.IdEstudianteVinculado
        Dim esDoc As Boolean = PermisosService.EsDocente()
        Dim idDoc As Integer = SesionService.IdDocenteVinculado

        Try
            Select Case tipo
                Case "Estudiantes"
                    If esEst Then
                        dt = RepositorioGenerico.ConsultarTabla(
                            "SELECT E.CodigoEstudiante AS [Código], E.DNI, (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                            "CA.NombreCarrera AS Carrera, E.Telefono AS [Teléfono], E.Correo, E.Estado " &
                            "FROM Estudiantes AS E LEFT JOIN Carreras AS CA ON E.IdCarrera = CA.IdCarrera WHERE E.IdEstudiante = ?",
                            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst}
                        )
                    Else
                        dt = RepositorioGenerico.ConsultarTabla(
                            "SELECT E.CodigoEstudiante AS [Código], E.DNI, (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                            "CA.NombreCarrera AS Carrera, E.Telefono AS [Teléfono], E.Correo, E.Estado " &
                            "FROM Estudiantes AS E LEFT JOIN Carreras AS CA ON E.IdCarrera = CA.IdCarrera ORDER BY E.ApellidoPaterno"
                        )
                    End If

                Case "Docentes"
                    dt = RepositorioGenerico.ConsultarTabla(
                        "SELECT DNI, (Apellidos & ', ' & Nombres) AS Docente, Especialidad, GradoAcademico AS [Grado], Telefono AS [Teléfono], Correo, Estado " &
                        "FROM Docentes ORDER BY Apellidos"
                    )

                Case "Carreras"
                    dt = RepositorioGenerico.ConsultarTabla(
                        "SELECT CodigoCarrera AS [Código], NombreCarrera AS Carrera, DuracionCiclos AS Ciclos, Modalidad, Turno, Estado FROM Carreras ORDER BY NombreCarrera"
                    )

                Case "Cursos"
                    dt = RepositorioGenerico.ConsultarTabla(
                        "SELECT C.CodigoCurso AS [Código], C.NombreCurso AS Curso, CA.NombreCarrera AS Carrera, C.Ciclo, C.Creditos AS [Créditos], C.HorasSemanales AS Horas, C.TipoCurso AS Tipo, C.Estado " &
                        "FROM Cursos AS C LEFT JOIN Carreras AS CA ON C.IdCarrera = CA.IdCarrera ORDER BY CA.NombreCarrera, C.Ciclo"
                    )

                Case "Matrículas"
                    If esEst Then
                        dt = RepositorioGenerico.ConsultarTabla(
                            "SELECT M.IdMatricula AS [N° Matrícula], E.CodigoEstudiante AS [Código], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                            "P.NombrePeriodo AS Periodo, M.FechaMatricula AS Fecha, M.TotalPagar AS Total, M.Estado " &
                            "FROM (Matriculas AS M INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) INNER JOIN Periodos AS P ON M.IdPeriodo = P.IdPeriodo " &
                            "WHERE M.IdEstudiante = ? ORDER BY M.IdMatricula DESC",
                            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst}
                        )
                    Else
                        dt = RepositorioGenerico.ConsultarTabla(
                            "SELECT M.IdMatricula AS [N° Matrícula], E.CodigoEstudiante AS [Código], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                            "P.NombrePeriodo AS Periodo, M.FechaMatricula AS Fecha, M.TotalPagar AS Total, M.Estado " &
                            "FROM (Matriculas AS M INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) INNER JOIN Periodos AS P ON M.IdPeriodo = P.IdPeriodo ORDER BY M.IdMatricula DESC"
                        )
                    End If

                Case "Pagos"
                    If esEst Then
                        dt = RepositorioGenerico.ConsultarTabla(
                            "SELECT P.IdPago AS [N° Pago], P.IdMatricula AS [Matrícula], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                            "P.Concepto, P.Monto, P.FechaPago AS Fecha, P.MetodoPago AS [Método], P.NumeroOperacion AS [Operación], " &
                            "(M.TotalPagar - Nz((SELECT SUM(Pg2.Monto) FROM Pagos Pg2 WHERE Pg2.IdMatricula = M.IdMatricula), 0)) AS [Saldo Pendiente] " &
                            "FROM (Pagos AS P INNER JOIN Matriculas AS M ON P.IdMatricula = M.IdMatricula) INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante " &
                            "WHERE M.IdEstudiante = ? ORDER BY P.IdPago DESC",
                            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst}
                        )
                    Else
                        dt = RepositorioGenerico.ConsultarTabla(
                            "SELECT P.IdPago AS [N° Pago], P.IdMatricula AS [Matrícula], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                            "P.Concepto, P.Monto, P.FechaPago AS Fecha, P.MetodoPago AS [Método], P.NumeroOperacion AS [Operación] " &
                            "FROM (Pagos AS P INNER JOIN Matriculas AS M ON P.IdMatricula = M.IdMatricula) INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante ORDER BY P.IdPago DESC"
                        )
                    End If

                Case "Horarios"
                    Dim sqlHor As String =
                        "SELECT P.NombrePeriodo AS Periodo, C.NombreCurso AS Curso, (D.Apellidos & ', ' & D.Nombres) AS Docente, A.CodigoAula AS Aula, " &
                        "H.DiaSemana AS [Día], Format(H.HoraInicio, 'hh:nn') AS Inicio, Format(H.HoraFin, 'hh:nn') AS Fin " &
                        "FROM (((Horarios AS H INNER JOIN Periodos AS P ON H.IdPeriodo = P.IdPeriodo) INNER JOIN Cursos AS C ON H.IdCurso = C.IdCurso) " &
                        "INNER JOIN Docentes AS D ON H.IdDocente = D.IdDocente) INNER JOIN Aulas AS A ON H.IdAula = A.IdAula "
                    If esDoc AndAlso idDoc > 0 Then
                        dt = RepositorioGenerico.ConsultarTabla(sqlHor & "WHERE H.IdDocente = ? ORDER BY H.IdHorario DESC", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDoc})
                    ElseIf esEst Then
                        dt = RepositorioGenerico.ConsultarTabla(
                            sqlHor & "WHERE H.IdCurso IN (SELECT dm.IdCurso FROM DetalleMatricula dm INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula WHERE m.IdEstudiante = ? AND m.Estado <> 'Anulada') ORDER BY H.IdHorario DESC",
                            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst}
                        )
                    Else
                        dt = RepositorioGenerico.ConsultarTabla(sqlHor & "ORDER BY H.IdHorario DESC")
                    End If

                Case "Asistencia"
                    Dim sqlAsis As String =
                        "SELECT A.Fecha, E.CodigoEstudiante AS [Código], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "C.NombreCurso AS Curso, A.EstadoAsistencia AS Estado, A.Observacion AS [Observación] " &
                        "FROM ((AsistenciaEstudiantil AS A INNER JOIN Estudiantes AS E ON A.IdEstudiante = E.IdEstudiante) " &
                        "INNER JOIN Cursos AS C ON A.IdCurso = C.IdCurso) "
                    If esEst Then
                        dt = RepositorioGenerico.ConsultarTabla(sqlAsis & "WHERE A.IdEstudiante = ? ORDER BY A.Fecha DESC", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst})
                    ElseIf esDoc AndAlso idDoc > 0 Then
                        dt = RepositorioGenerico.ConsultarTabla(sqlAsis & "WHERE A.IdDocente = ? ORDER BY A.Fecha DESC", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDoc})
                    Else
                        dt = RepositorioGenerico.ConsultarTabla(sqlAsis & "ORDER BY A.Fecha DESC")
                    End If

                Case "Calificaciones"
                    Dim sqlNotas As String =
                        "SELECT E.CodigoEstudiante AS [Código], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "C.NombreCurso AS Curso, N.TipoEvaluacion AS [Evaluación], N.Nota, N.Porcentaje, D.NotaFinal AS [Prom. Final], D.EstadoCurso AS [Estado], N.FechaRegistro AS Fecha " &
                        "FROM (((Notas AS N INNER JOIN DetalleMatricula AS D ON N.IdDetalleMatricula = D.IdDetalle) " &
                        "INNER JOIN Matriculas AS M ON D.IdMatricula = M.IdMatricula) INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                        "INNER JOIN Cursos AS C ON D.IdCurso = C.IdCurso "
                    If esEst Then
                        dt = RepositorioGenerico.ConsultarTabla(sqlNotas & "WHERE M.IdEstudiante = ? ORDER BY N.IdNota DESC", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst})
                    ElseIf esDoc AndAlso idDoc > 0 Then
                        dt = RepositorioGenerico.ConsultarTabla(sqlNotas & "WHERE N.IdDocente = ? ORDER BY N.IdNota DESC", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDoc})
                    Else
                        dt = RepositorioGenerico.ConsultarTabla(sqlNotas & "ORDER BY N.IdNota DESC")
                    End If
            End Select

            If dt IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(filtro) Then
                Dim dv As DataView = dt.DefaultView
                Dim condiciones As New List(Of String)()
                Dim esc As String = filtro.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
                For Each col As DataColumn In dt.Columns
                    condiciones.Add("CONVERT([" & col.ColumnName & "], 'System.String') LIKE '%" & esc & "%'")
                Next
                dv.RowFilter = String.Join(" OR ", condiciones)
                dt = dv.ToTable()
            End If

            dgvConsultas.DataSource = dt
            lblTotalRegistrosConsulta.Text = "Total de registros: " & If(dt IsNot Nothing, dt.Rows.Count.ToString(), "0")
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmConsultas.EjecutarConsulta", "No se pudo ejecutar la consulta solicitada.", ex)
        End Try
    End Sub

    Private Sub btnCerrarConsultas_Click(sender As Object, e As EventArgs) Handles btnCerrarConsultas.Click
        Me.Close()
    End Sub

End Class
