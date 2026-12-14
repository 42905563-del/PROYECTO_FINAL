Imports System.ComponentModel
Imports System.Data.OleDb

Public Class FrmConsultas
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property TipoConsultaInicial As String = "Estudiantes"

    Private cargando As Boolean = False

    Private Sub FrmConsultas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargando = True
        cmbTipoConsulta.Items.Clear()
        If ModuleSesion.RolUsuarioActual = "Estudiante" Then
            cmbTipoConsulta.Items.AddRange(New Object() {"Estudiantes", "Matrículas", "Pagos", "Horarios", "Asistencia", "Calificaciones"})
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

        Try
            Select Case tipo
                Case "Estudiantes"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT E.CodigoEstudiante AS [Código], E.DNI, (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "CA.NombreCarrera AS Carrera, E.Telefono AS [Teléfono], E.Correo, E.Estado " &
                        "FROM Estudiantes AS E LEFT JOIN Carreras AS CA ON E.IdCarrera = CA.IdCarrera ORDER BY E.ApellidoPaterno"
                    )
                Case "Docentes"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT DNI, (Apellidos & ', ' & Nombres) AS Docente, Especialidad, GradoAcademico AS [Grado], Telefono AS [Teléfono], Correo, Estado " &
                        "FROM Docentes ORDER BY Apellidos"
                    )
                Case "Carreras"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT CodigoCarrera AS [Código], NombreCarrera AS Carrera, DuracionCiclos AS Ciclos, Modalidad, Turno, Estado FROM Carreras ORDER BY NombreCarrera"
                    )
                Case "Cursos"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT C.CodigoCurso AS [Código], C.NombreCurso AS Curso, CA.NombreCarrera AS Carrera, C.Ciclo, C.Creditos AS [Créditos], C.HorasSemanales AS Horas, C.TipoCurso AS Tipo, C.Estado " &
                        "FROM Cursos AS C LEFT JOIN Carreras AS CA ON C.IdCarrera = CA.IdCarrera ORDER BY CA.NombreCarrera, C.Ciclo"
                    )
                Case "Matrículas"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT M.IdMatricula AS [N° Matrícula], E.CodigoEstudiante AS [Código], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "P.NombrePeriodo AS Periodo, M.FechaMatricula AS Fecha, M.TotalPagar AS Total, M.Estado " &
                        "FROM (Matriculas AS M INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) INNER JOIN Periodos AS P ON M.IdPeriodo = P.IdPeriodo ORDER BY M.IdMatricula DESC"
                    )
                Case "Pagos"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT P.IdPago AS [N° Pago], P.IdMatricula AS [Matrícula], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "P.Concepto, P.Monto, P.FechaPago AS Fecha, P.MetodoPago AS [Método], P.NumeroOperacion AS [Operación] " &
                        "FROM (Pagos AS P INNER JOIN Matriculas AS M ON P.IdMatricula = M.IdMatricula) INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante ORDER BY P.IdPago DESC"
                    )
                Case "Horarios"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT P.NombrePeriodo AS Periodo, C.NombreCurso AS Curso, (D.Apellidos & ', ' & D.Nombres) AS Docente, A.CodigoAula AS Aula, " &
                        "H.DiaSemana AS [Día], Format(H.HoraInicio, 'hh:nn') AS Inicio, Format(H.HoraFin, 'hh:nn') AS Fin " &
                        "FROM (((Horarios AS H INNER JOIN Periodos AS P ON H.IdPeriodo = P.IdPeriodo) INNER JOIN Cursos AS C ON H.IdCurso = C.IdCurso) " &
                        "INNER JOIN Docentes AS D ON H.IdDocente = D.IdDocente) INNER JOIN Aulas AS A ON H.IdAula = A.IdAula ORDER BY H.IdHorario DESC"
                    )
                Case "Asistencia"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT A.Fecha, E.CodigoEstudiante AS [Código], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "C.NombreCurso AS Curso, A.EstadoAsistencia AS Estado, A.Observacion AS [Observación] " &
                        "FROM (((Asistencias AS A INNER JOIN DetalleMatricula AS D ON A.IdDetalleMatricula = D.IdDetalle) " &
                        "INNER JOIN Matriculas AS M ON D.IdMatricula = M.IdMatricula) INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                        "INNER JOIN Cursos AS C ON D.IdCurso = C.IdCurso ORDER BY A.Fecha DESC"
                    )
                Case "Calificaciones"
                    dt = ModuleEstilos.ConsultarTabla(
                        "SELECT E.CodigoEstudiante AS [Código], (E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                        "C.NombreCurso AS Curso, N.TipoEvaluacion AS [Evaluación], N.Nota, N.Porcentaje, N.FechaRegistro AS Fecha " &
                        "FROM (((Notas AS N INNER JOIN DetalleMatricula AS D ON N.IdDetalleMatricula = D.IdDetalle) " &
                        "INNER JOIN Matriculas AS M ON D.IdMatricula = M.IdMatricula) INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                        "INNER JOIN Cursos AS C ON D.IdCurso = C.IdCurso ORDER BY N.IdNota DESC"
                    )
            End Select

            If dt IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(filtro) Then
                Dim dv As DataView = dt.DefaultView
                Dim condiciones As New List(Of String)()
                Dim esc As String = filtro.Replace("'", "''")
                For Each col As DataColumn In dt.Columns
                    condiciones.Add("CONVERT([" & col.ColumnName & "], 'System.String') LIKE '%" & esc & "%'")
                Next
                dv.RowFilter = String.Join(" OR ", condiciones)
                dt = dv.ToTable()
            End If

            dgvConsultas.DataSource = dt
            lblTotalRegistrosConsulta.Text = "Total de registros: " & If(dt IsNot Nothing, dt.Rows.Count.ToString(), "0")
        Catch ex As Exception
            MessageBox.Show("Error al ejecutar la consulta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCerrarConsultas_Click(sender As Object, e As EventArgs) Handles btnCerrarConsultas.Click
        Me.Close()
    End Sub

End Class
