Imports System.Data.OleDb
Imports System.Globalization

Public Class FiltroReporte
    Public Property TipoReporte As String = "Estudiantes"
    Public Property ModoDetalleEstudiante As Boolean = False
    Public Property IdPeriodo As Integer = 0
    Public Property IdCurso As Integer = 0
    Public Property IdDocente As Integer = 0
    Public Property IdEstudiante As Integer = 0
    Public Property IdCarrera As Integer = 0
    Public Property IdAula As Integer = 0
    Public Property IdPersonal As Integer = 0
    Public Property Estado As String = "Todos"
    Public Property MetodoPago As String = "Todos"
    Public Property DiaSemana As String = "Todos"
    Public Property AreaPersonal As String = "Todas"
    Public Property UsarRangoFechas As Boolean = False
    Public Property FechaInicio As Date = DateTime.Today.AddMonths(-6)
    Public Property FechaFin As Date = DateTime.Today
    Public Property DescripcionFiltros As String = "Sin filtros adicionales"
End Class

Public Class FichaEstudianteCompleta
    Public Property IdEstudiante As Integer
    Public Property CodigoEstudiante As String = String.Empty
    Public Property DNI As String = String.Empty
    Public Property NombreCompleto As String = String.Empty
    Public Property FechaNacimiento As String = String.Empty
    Public Property Sexo As String = String.Empty
    Public Property Telefono As String = String.Empty
    Public Property Correo As String = String.Empty
    Public Property Direccion As String = String.Empty
    Public Property Distrito As String = String.Empty
    Public Property Carrera As String = String.Empty
    Public Property FechaIngreso As String = String.Empty
    Public Property Estado As String = String.Empty

    Public Property Matriculas As New DataTable()
    Public Property CursosNotas As New DataTable()
    Public Property Asistencias As New DataTable()
    Public Property Pagos As New DataTable()

    Public Property Presentes As Integer
    Public Property Tardanzas As Integer
    Public Property Faltas As Integer
    Public Property Justificados As Integer
    Public Property TotalPagarAcumulado As Decimal
    Public Property TotalPagadoAcumulado As Decimal
    Public Property SaldoPendienteAcumulado As Decimal
End Class

Public Class ResultadoReporte
    Public Property TipoReporte As String = String.Empty
    Public Property TituloReporte As String = String.Empty
    Public Property SubtituloReporte As String = String.Empty
    Public Property EsDetalleEstudiante As Boolean = False
    Public Property TablaPrincipal As New DataTable()
    Public Property ResumenTexto As String = String.Empty
    Public Property TotalRegistros As Integer = 0
    Public Property Subtotales As New List(Of KeyValuePair(Of String, String))()
    Public Property FichasEstudiantes As New List(Of FichaEstudianteCompleta)()
End Class

''' <summary>
''' Servicio independiente de consultas multireporte contra BDUniversidad.accdb.
''' Cada tipo de reporte posee su propia consulta SQL parametrizada, columnas, totales y resumen.
''' </summary>
Public NotInheritable Class ReporteService

    Private Sub New()
    End Sub

    Public Shared Function Generar(filtro As FiltroReporte) As ResultadoReporte
        Select Case filtro.TipoReporte
            Case "Estudiantes"
                Return GenerarReporteEstudiantes(filtro)
            Case "Matrículas"
                Return GenerarReporteMatriculas(filtro)
            Case "Pagos"
                Return GenerarReportePagos(filtro)
            Case "Asistencia"
                Return GenerarReporteAsistencia(filtro)
            Case "Calificaciones"
                Return GenerarReporteCalificaciones(filtro)
            Case "Horarios"
                Return GenerarReporteHorarios(filtro)
            Case "Asistencia de personal de apoyo"
                Return GenerarReporteAsistenciaPersonal(filtro)
            Case Else
                Return GenerarReporteEstudiantes(filtro)
        End Select
    End Function

    Private Shared Function GenerarReporteEstudiantes(filtro As FiltroReporte) As ResultadoReporte
        Dim sql As String =
            "SELECT e.IdEstudiante, e.CodigoEstudiante AS Codigo, e.DNI, " &
            "(e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres) AS Estudiante, " &
            "e.FechaNacimiento, e.Sexo, e.Telefono, e.Correo, e.Direccion, e.Distrito, " &
            "ca.NombreCarrera AS Carrera, e.FechaIngreso, e.Estado " &
            "FROM Estudiantes e LEFT JOIN Carreras ca ON e.IdCarrera = ca.IdCarrera " &
            "WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If filtro.IdEstudiante > 0 Then
            sql &= "AND e.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = filtro.IdEstudiante})
        End If
        If filtro.IdCarrera > 0 Then
            sql &= "AND e.IdCarrera = ? "
            params.Add(New OleDbParameter("@car", OleDbType.Integer) With {.Value = filtro.IdCarrera})
        End If
        If Not String.IsNullOrWhiteSpace(filtro.Estado) AndAlso filtro.Estado <> "Todos" Then
            sql &= "AND e.Estado = ? "
            params.Add(New OleDbParameter("@estado", OleDbType.VarWChar) With {.Value = filtro.Estado})
        End If
        If filtro.IdPeriodo > 0 Then
            sql &= "AND EXISTS (SELECT 1 FROM Matriculas m WHERE m.IdEstudiante = e.IdEstudiante AND m.IdPeriodo = ? AND m.Estado <> 'Anulada') "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = filtro.IdPeriodo})
        End If
        If filtro.IdCurso > 0 Then
            sql &= "AND EXISTS (SELECT 1 FROM DetalleMatricula dm INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula WHERE m.IdEstudiante = e.IdEstudiante AND dm.IdCurso = ? AND m.Estado <> 'Anulada') "
            params.Add(New OleDbParameter("@cur", OleDbType.Integer) With {.Value = filtro.IdCurso})
        End If
        If filtro.IdDocente > 0 Then
            sql &= "AND EXISTS (SELECT 1 FROM (DetalleMatricula dm INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula) INNER JOIN Horarios h ON (dm.IdCurso = h.IdCurso AND m.IdPeriodo = h.IdPeriodo) WHERE m.IdEstudiante = e.IdEstudiante AND h.IdDocente = ? AND m.Estado <> 'Anulada') "
            params.Add(New OleDbParameter("@doc", OleDbType.Integer) With {.Value = filtro.IdDocente})
        End If
        If filtro.UsarRangoFechas Then
            sql &= "AND e.FechaIngreso >= ? AND e.FechaIngreso < ? "
            params.Add(New OleDbParameter("@f1", OleDbType.Date) With {.Value = filtro.FechaInicio.Date})
            params.Add(New OleDbParameter("@f2", OleDbType.Date) With {.Value = filtro.FechaFin.Date.AddDays(1)})
        End If
        sql &= "ORDER BY e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres"

        Dim dt As DataTable = RepositorioGenerico.ConsultarTablaLista(sql, params)
        Dim activos As Integer = 0
        Dim inactivos As Integer = 0
        For Each r As DataRow In dt.Rows
            If String.Equals(r("Estado").ToString(), "Activo", StringComparison.OrdinalIgnoreCase) Then
                activos += 1
            Else
                inactivos += 1
            End If
        Next

        Dim res As New ResultadoReporte() With {
            .TipoReporte = "Estudiantes",
            .TituloReporte = If(filtro.ModoDetalleEstudiante, "REPORTE DETALLADO DE ESTUDIANTES (FICHA INTEGRAL)", "REPORTE GENERAL DE ESTUDIANTES"),
            .SubtituloReporte = If(filtro.ModoDetalleEstudiante, "Información personal, matrículas, cursos, calificaciones, asistencia, pagos y horarios", "Listado maestro de estudiantes registrados"),
            .EsDetalleEstudiante = filtro.ModoDetalleEstudiante,
            .TablaPrincipal = dt,
            .TotalRegistros = dt.Rows.Count,
            .ResumenTexto = $"Activos: {activos}  |  Inactivos: {inactivos}"
        }
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Total estudiantes", dt.Rows.Count.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Activos", activos.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Inactivos", inactivos.ToString()))

        If filtro.ModoDetalleEstudiante Then
            For Each r As DataRow In dt.Rows
                res.FichasEstudiantes.Add(ConstruirFichaEstudiante(r))
            Next
        End If

        Return res
    End Function

    Private Shared Function ConstruirFichaEstudiante(rEst As DataRow) As FichaEstudianteCompleta
        Dim idEst As Integer = Convert.ToInt32(rEst("IdEstudiante"))
        Dim ficha As New FichaEstudianteCompleta() With {
            .IdEstudiante = idEst,
            .CodigoEstudiante = rEst("Codigo").ToString(),
            .DNI = rEst("DNI").ToString(),
            .NombreCompleto = rEst("Estudiante").ToString(),
            .FechaNacimiento = If(IsDBNull(rEst("FechaNacimiento")), "--", Convert.ToDateTime(rEst("FechaNacimiento")).ToString("dd/MM/yyyy")),
            .Sexo = If(IsDBNull(rEst("Sexo")), "--", rEst("Sexo").ToString()),
            .Telefono = If(IsDBNull(rEst("Telefono")), "--", rEst("Telefono").ToString()),
            .Correo = If(IsDBNull(rEst("Correo")), "--", rEst("Correo").ToString()),
            .Direccion = If(IsDBNull(rEst("Direccion")), "--", rEst("Direccion").ToString()),
            .Distrito = If(IsDBNull(rEst("Distrito")), "--", rEst("Distrito").ToString()),
            .Carrera = If(IsDBNull(rEst("Carrera")), "--", rEst("Carrera").ToString()),
            .FechaIngreso = If(IsDBNull(rEst("FechaIngreso")), "--", Convert.ToDateTime(rEst("FechaIngreso")).ToString("dd/MM/yyyy")),
            .Estado = rEst("Estado").ToString()
        }

        ' 1. Matrículas y saldos
        Dim dtMat As DataTable = RepositorioGenerico.ConsultarTabla(
            "SELECT m.IdMatricula, p.NombrePeriodo AS Periodo, m.FechaMatricula, m.Estado, m.TotalPagar " &
            "FROM Matriculas m INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo " &
            "WHERE m.IdEstudiante = ? ORDER BY m.IdMatricula DESC",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst}
        )
        dtMat.Columns.Add("TotalPagado", GetType(Decimal))
        dtMat.Columns.Add("SaldoPendiente", GetType(Decimal))

        ' 2. Pagos del estudiante
        ficha.Pagos = RepositorioGenerico.ConsultarTabla(
            "SELECT pg.IdMatricula, p.NombrePeriodo AS Periodo, pg.Concepto, pg.Monto, pg.FechaPago, pg.MetodoPago, pg.NumeroOperacion " &
            "FROM (Pagos pg INNER JOIN Matriculas m ON pg.IdMatricula = m.IdMatricula) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo " &
            "WHERE m.IdEstudiante = ? ORDER BY pg.FechaPago DESC, pg.IdPago DESC",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst}
        )

        For Each mRow As DataRow In dtMat.Rows
            Dim idMat As Integer = Convert.ToInt32(mRow("IdMatricula"))
            Dim totMat As Decimal = If(IsDBNull(mRow("TotalPagar")), 0D, Convert.ToDecimal(mRow("TotalPagar")))
            Dim pagMat As Decimal = 0D
            For Each pRow As DataRow In ficha.Pagos.Rows
                If Convert.ToInt32(pRow("IdMatricula")) = idMat Then
                    pagMat += Convert.ToDecimal(pRow("Monto"))
                End If
            Next
            Dim saldoMat As Decimal = Math.Max(0D, totMat - pagMat)
            mRow("TotalPagado") = pagMat
            mRow("SaldoPendiente") = saldoMat
            If Not String.Equals(mRow("Estado").ToString(), "Anulada", StringComparison.OrdinalIgnoreCase) Then
                ficha.TotalPagarAcumulado += totMat
                ficha.TotalPagadoAcumulado += pagMat
            End If
        Next
        ficha.SaldoPendienteAcumulado = Math.Max(0D, ficha.TotalPagarAcumulado - ficha.TotalPagadoAcumulado)
        ficha.Matriculas = dtMat

        ' 3. Cursos matriculados, notas, docente y horario
        Dim dtCursos As DataTable = RepositorioGenerico.ConsultarTabla(
            "SELECT dm.IdDetalle, m.IdPeriodo, p.NombrePeriodo AS Periodo, c.IdCurso, c.CodigoCurso, c.NombreCurso, " &
            "c.Ciclo, c.Creditos, c.HorasSemanales, dm.NotaFinal, dm.EstadoCurso " &
            "FROM ((DetalleMatricula dm INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo) " &
            "INNER JOIN Cursos c ON dm.IdCurso = c.IdCurso " &
            "WHERE m.IdEstudiante = ? AND m.Estado <> 'Anulada' ORDER BY m.IdPeriodo DESC, c.Ciclo, c.NombreCurso",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst}
        )
        dtCursos.Columns.Add("Docente", GetType(String))
        dtCursos.Columns.Add("Horario", GetType(String))
        dtCursos.Columns.Add("Evaluaciones", GetType(String))

        For Each cRow As DataRow In dtCursos.Rows
            Dim idDetalle As Integer = Convert.ToInt32(cRow("IdDetalle"))
            Dim idPer As Integer = Convert.ToInt32(cRow("IdPeriodo"))
            Dim idCur As Integer = Convert.ToInt32(cRow("IdCurso"))

            ' Docente y horario
            Dim dtHor As DataTable = RepositorioGenerico.ConsultarTabla(
                "SELECT (d.Apellidos & ', ' & d.Nombres) AS Docente, a.CodigoAula, h.DiaSemana, h.HoraInicio, h.HoraFin " &
                "FROM (Horarios h INNER JOIN Docentes d ON h.IdDocente = d.IdDocente) INNER JOIN Aulas a ON h.IdAula = a.IdAula " &
                "WHERE h.IdPeriodo = ? AND h.IdCurso = ?",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPer},
                New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idCur}
            )
            If dtHor.Rows.Count > 0 Then
                cRow("Docente") = dtHor.Rows(0)("Docente").ToString()
                Dim listH As New List(Of String)()
                For Each hRow As DataRow In dtHor.Rows
                    Dim hIni As String = Convert.ToDateTime(hRow("HoraInicio")).ToString("HH:mm")
                    Dim hFin As String = Convert.ToDateTime(hRow("HoraFin")).ToString("HH:mm")
                    listH.Add($"{hRow("DiaSemana")} {hIni}-{hFin} ({hRow("CodigoAula")})")
                Next
                cRow("Horario") = String.Join("; ", listH)
            Else
                cRow("Docente") = "Por asignar"
                cRow("Horario") = "Sin horario"
            End If

            ' Evaluaciones del detalle
            Dim dtEval As DataTable = RepositorioGenerico.ConsultarTabla(
                "SELECT TipoEvaluacion, Nota, Porcentaje FROM Notas WHERE IdDetalleMatricula = ? ORDER BY IdNota ASC",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDetalle}
            )
            If dtEval.Rows.Count > 0 Then
                Dim evList As New List(Of String)()
                For Each nRow As DataRow In dtEval.Rows
                    evList.Add($"{nRow("TipoEvaluacion")}: {Convert.ToDouble(nRow("Nota")):0.00} ({Convert.ToDouble(nRow("Porcentaje")):0}%)")
                Next
                cRow("Evaluaciones") = String.Join(" | ", evList)
            Else
                cRow("Evaluaciones") = "Sin evaluaciones registradas"
            End If
        Next
        ficha.CursosNotas = dtCursos

        ' 4. Asistencias por curso y fecha
        ficha.Asistencias = RepositorioGenerico.ConsultarTabla(
            "SELECT p.NombrePeriodo AS Periodo, c.NombreCurso AS Curso, a.Fecha, a.EstadoAsistencia, a.Observacion " &
            "FROM (AsistenciaEstudiantil a INNER JOIN Cursos c ON a.IdCurso = c.IdCurso) " &
            "INNER JOIN Periodos p ON a.IdPeriodo = p.IdPeriodo " &
            "WHERE a.IdEstudiante = ? ORDER BY a.Fecha DESC",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEst}
        )
        For Each aRow As DataRow In ficha.Asistencias.Rows
            Select Case aRow("EstadoAsistencia").ToString()
                Case "Presente" : ficha.Presentes += 1
                Case "Tardanza" : ficha.Tardanzas += 1
                Case "Falta" : ficha.Faltas += 1
                Case "Justificado" : ficha.Justificados += 1
            End Select
        Next

        Return ficha
    End Function

    Private Shared Function GenerarReporteMatriculas(filtro As FiltroReporte) As ResultadoReporte
        Dim sql As String =
            "SELECT m.IdMatricula AS NroMatricula, " &
            "(e.CodigoEstudiante & ' - ' & e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres) AS Estudiante, " &
            "ca.NombreCarrera AS Carrera, p.NombrePeriodo AS Periodo, m.FechaMatricula, m.Estado, m.TotalPagar " &
            "FROM (((Matriculas m " &
            "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
            "LEFT JOIN Carreras ca ON e.IdCarrera = ca.IdCarrera) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo) WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If filtro.IdPeriodo > 0 Then
            sql &= "AND m.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = filtro.IdPeriodo})
        End If
        If filtro.IdEstudiante > 0 Then
            sql &= "AND m.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = filtro.IdEstudiante})
        End If
        If filtro.IdCarrera > 0 Then
            sql &= "AND e.IdCarrera = ? "
            params.Add(New OleDbParameter("@car", OleDbType.Integer) With {.Value = filtro.IdCarrera})
        End If
        If Not String.IsNullOrWhiteSpace(filtro.Estado) AndAlso filtro.Estado <> "Todos" Then
            sql &= "AND m.Estado = ? "
            params.Add(New OleDbParameter("@estado", OleDbType.VarWChar) With {.Value = filtro.Estado})
        End If
        If filtro.UsarRangoFechas Then
            sql &= "AND m.FechaMatricula >= ? AND m.FechaMatricula < ? "
            params.Add(New OleDbParameter("@f1", OleDbType.Date) With {.Value = filtro.FechaInicio.Date})
            params.Add(New OleDbParameter("@f2", OleDbType.Date) With {.Value = filtro.FechaFin.Date.AddDays(1)})
        End If
        If filtro.IdCurso > 0 Then
            sql &= "AND EXISTS (SELECT 1 FROM DetalleMatricula dm WHERE dm.IdMatricula = m.IdMatricula AND dm.IdCurso = ?) "
            params.Add(New OleDbParameter("@cur", OleDbType.Integer) With {.Value = filtro.IdCurso})
        End If
        If filtro.IdDocente > 0 Then
            sql &= "AND EXISTS (SELECT 1 FROM DetalleMatricula dm INNER JOIN Horarios h ON (dm.IdCurso = h.IdCurso AND m.IdPeriodo = h.IdPeriodo) WHERE dm.IdMatricula = m.IdMatricula AND h.IdDocente = ?) "
            params.Add(New OleDbParameter("@doc", OleDbType.Integer) With {.Value = filtro.IdDocente})
        End If
        sql &= "ORDER BY m.FechaMatricula DESC, m.IdMatricula DESC"

        Dim dt As DataTable = RepositorioGenerico.ConsultarTablaLista(sql, params)
        dt.Columns.Add("Cursos", GetType(String))

        Dim montoTotal As Decimal = 0D
        Dim confirmadas As Integer = 0
        For Each r As DataRow In dt.Rows
            Dim idMat As Integer = Convert.ToInt32(r("NroMatricula"))
            Dim dtCur As DataTable = RepositorioGenerico.ConsultarTabla(
                "SELECT c.CodigoCurso, c.NombreCurso FROM DetalleMatricula dm INNER JOIN Cursos c ON dm.IdCurso = c.IdCurso WHERE dm.IdMatricula = ? ORDER BY c.NombreCurso",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idMat}
            )
            Dim nombres As New List(Of String)()
            For Each cRow As DataRow In dtCur.Rows
                nombres.Add($"{cRow("CodigoCurso")} {cRow("NombreCurso")}")
            Next
            r("Cursos") = If(nombres.Count > 0, String.Join(", ", nombres), "Sin cursos")

            If Not String.Equals(r("Estado").ToString(), "Anulada", StringComparison.OrdinalIgnoreCase) Then
                montoTotal += If(IsDBNull(r("TotalPagar")), 0D, Convert.ToDecimal(r("TotalPagar")))
            End If
            If String.Equals(r("Estado").ToString(), "Confirmada", StringComparison.OrdinalIgnoreCase) Then
                confirmadas += 1
            End If
        Next
        dt.Columns("Cursos").SetOrdinal(5)

        Dim res As New ResultadoReporte() With {
            .TipoReporte = "Matrículas",
            .TituloReporte = "REPORTE DE MATRÍCULAS ACADÉMICAS",
            .SubtituloReporte = "Detalle de matrículas, cursos inscritos, estado y monto total",
            .TablaPrincipal = dt,
            .TotalRegistros = dt.Rows.Count,
            .ResumenTexto = $"Matrículas: {dt.Rows.Count}  |  Confirmadas: {confirmadas}  |  Monto total: S/ {montoTotal:N2}"
        }
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Total de matrículas", dt.Rows.Count.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Confirmadas", confirmadas.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Monto total a pagar", $"S/ {montoTotal:N2}"))
        Return res
    End Function

    Private Shared Function GenerarReportePagos(filtro As FiltroReporte) As ResultadoReporte
        Dim sql As String =
            "SELECT pg.IdPago AS NroPago, " &
            "(e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres) AS Estudiante, " &
            "pg.IdMatricula AS Matricula, p.NombrePeriodo AS Periodo, " &
            "pg.Concepto, pg.Monto, pg.FechaPago, pg.MetodoPago, pg.NumeroOperacion, m.TotalPagar " &
            "FROM (((Pagos pg " &
            "INNER JOIN Matriculas m ON pg.IdMatricula = m.IdMatricula) " &
            "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo) WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If filtro.IdPeriodo > 0 Then
            sql &= "AND m.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = filtro.IdPeriodo})
        End If
        If filtro.IdEstudiante > 0 Then
            sql &= "AND m.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = filtro.IdEstudiante})
        End If
        If Not String.IsNullOrWhiteSpace(filtro.MetodoPago) AndAlso filtro.MetodoPago <> "Todos" Then
            sql &= "AND pg.MetodoPago = ? "
            params.Add(New OleDbParameter("@met", OleDbType.VarWChar) With {.Value = filtro.MetodoPago})
        End If
        If filtro.UsarRangoFechas Then
            sql &= "AND pg.FechaPago >= ? AND pg.FechaPago < ? "
            params.Add(New OleDbParameter("@f1", OleDbType.Date) With {.Value = filtro.FechaInicio.Date})
            params.Add(New OleDbParameter("@f2", OleDbType.Date) With {.Value = filtro.FechaFin.Date.AddDays(1)})
        End If
        If filtro.IdCarrera > 0 Then
            sql &= "AND e.IdCarrera = ? "
            params.Add(New OleDbParameter("@car", OleDbType.Integer) With {.Value = filtro.IdCarrera})
        End If
        If filtro.IdCurso > 0 Then
            sql &= "AND EXISTS (SELECT 1 FROM DetalleMatricula dm WHERE dm.IdMatricula = m.IdMatricula AND dm.IdCurso = ?) "
            params.Add(New OleDbParameter("@cur", OleDbType.Integer) With {.Value = filtro.IdCurso})
        End If
        sql &= "ORDER BY pg.FechaPago DESC, pg.IdPago DESC"

        Dim dt As DataTable = RepositorioGenerico.ConsultarTablaLista(sql, params)
        dt.Columns.Add("TotalPagado", GetType(Decimal))
        dt.Columns.Add("SaldoPendiente", GetType(Decimal))

        Dim cachePagadoPorMat As New Dictionary(Of Integer, Decimal)()
        Dim cacheSaldoPorMat As New Dictionary(Of Integer, Decimal)()
        Dim sumaPagosConsultados As Decimal = 0D

        For Each r As DataRow In dt.Rows
            Dim idMat As Integer = Convert.ToInt32(r("Matricula"))
            Dim totMat As Decimal = If(IsDBNull(r("TotalPagar")), 0D, Convert.ToDecimal(r("TotalPagar")))
            If Not cachePagadoPorMat.ContainsKey(idMat) Then
                Dim objPag As Object = RepositorioGenerico.EjecutarEscalar(
                    "SELECT SUM(Monto) FROM Pagos WHERE IdMatricula = ?",
                    New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idMat}
                )
                Dim pagadoMat As Decimal = If(objPag Is Nothing OrElse IsDBNull(objPag), 0D, Convert.ToDecimal(objPag))
                cachePagadoPorMat(idMat) = pagadoMat
                cacheSaldoPorMat(idMat) = Math.Max(0D, totMat - pagadoMat)
            End If
            r("TotalPagado") = cachePagadoPorMat(idMat)
            r("SaldoPendiente") = cacheSaldoPorMat(idMat)
            sumaPagosConsultados += If(IsDBNull(r("Monto")), 0D, Convert.ToDecimal(r("Monto")))
        Next
        dt.Columns.Remove("TotalPagar")

        Dim sumaSaldoUnico As Decimal = 0D
        For Each kvp In cacheSaldoPorMat
            sumaSaldoUnico += kvp.Value
        Next

        Dim res As New ResultadoReporte() With {
            .TipoReporte = "Pagos",
            .TituloReporte = "REPORTE DE PAGOS Y SALDOS",
            .SubtituloReporte = "Control de pagos realizados, métodos, operaciones y saldos pendientes",
            .TablaPrincipal = dt,
            .TotalRegistros = dt.Rows.Count,
            .ResumenTexto = $"Total pagado (consulta): S/ {sumaPagosConsultados:N2}  |  Saldo pendiente acumulado: S/ {sumaSaldoUnico:N2}"
        }
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Registros de pago", dt.Rows.Count.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Total recaudado", $"S/ {sumaPagosConsultados:N2}"))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Saldo pendiente total", $"S/ {sumaSaldoUnico:N2}"))
        Return res
    End Function

    Private Shared Function GenerarReporteAsistencia(filtro As FiltroReporte) As ResultadoReporte
        Dim sql As String =
            "SELECT " &
            "(e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres) AS Estudiante, " &
            "c.NombreCurso AS Curso, " &
            "(d.Apellidos & ', ' & d.Nombres) AS Docente, " &
            "p.NombrePeriodo AS Periodo, " &
            "a.Fecha, a.EstadoAsistencia, a.Observacion " &
            "FROM ((((AsistenciaEstudiantil a " &
            "INNER JOIN Estudiantes e ON a.IdEstudiante = e.IdEstudiante) " &
            "INNER JOIN Cursos c ON a.IdCurso = c.IdCurso) " &
            "INNER JOIN Periodos p ON a.IdPeriodo = p.IdPeriodo) " &
            "LEFT JOIN Docentes d ON a.IdDocente = d.IdDocente) WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If filtro.IdPeriodo > 0 Then
            sql &= "AND a.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = filtro.IdPeriodo})
        End If
        If filtro.IdCurso > 0 Then
            sql &= "AND a.IdCurso = ? "
            params.Add(New OleDbParameter("@cur", OleDbType.Integer) With {.Value = filtro.IdCurso})
        End If
        If filtro.IdDocente > 0 Then
            sql &= "AND a.IdDocente = ? "
            params.Add(New OleDbParameter("@doc", OleDbType.Integer) With {.Value = filtro.IdDocente})
        End If
        If filtro.IdEstudiante > 0 Then
            sql &= "AND a.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = filtro.IdEstudiante})
        End If
        If Not String.IsNullOrWhiteSpace(filtro.Estado) AndAlso filtro.Estado <> "Todos" Then
            sql &= "AND a.EstadoAsistencia = ? "
            params.Add(New OleDbParameter("@estA", OleDbType.VarWChar) With {.Value = filtro.Estado})
        End If
        If filtro.UsarRangoFechas Then
            sql &= "AND a.Fecha >= ? AND a.Fecha < ? "
            params.Add(New OleDbParameter("@f1", OleDbType.Date) With {.Value = filtro.FechaInicio.Date})
            params.Add(New OleDbParameter("@f2", OleDbType.Date) With {.Value = filtro.FechaFin.Date.AddDays(1)})
        End If
        If filtro.IdCarrera > 0 Then
            sql &= "AND e.IdCarrera = ? "
            params.Add(New OleDbParameter("@car", OleDbType.Integer) With {.Value = filtro.IdCarrera})
        End If
        sql &= "ORDER BY a.Fecha DESC, e.ApellidoPaterno, e.ApellidoMaterno, e.Nombres"

        Dim dt As DataTable = RepositorioGenerico.ConsultarTablaLista(sql, params)
        Dim presentes As Integer = 0, tardanzas As Integer = 0, faltas As Integer = 0, justificados As Integer = 0
        For Each r As DataRow In dt.Rows
            Select Case r("EstadoAsistencia").ToString()
                Case "Presente" : presentes += 1
                Case "Tardanza" : tardanzas += 1
                Case "Falta" : faltas += 1
                Case "Justificado" : justificados += 1
            End Select
        Next

        Dim res As New ResultadoReporte() With {
            .TipoReporte = "Asistencia",
            .TituloReporte = "REPORTE DE ASISTENCIA ESTUDIANTIL",
            .SubtituloReporte = "Control de asistencia por periodo, curso, docente, estudiante y fecha",
            .TablaPrincipal = dt,
            .TotalRegistros = dt.Rows.Count,
            .ResumenTexto = $"Presentes: {presentes}  |  Tardanzas: {tardanzas}  |  Faltas: {faltas}  |  Justificados: {justificados}"
        }
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Presentes", presentes.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Tardanzas", tardanzas.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Faltas", faltas.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Justificados", justificados.ToString()))
        Return res
    End Function

    Private Shared Function GenerarReporteCalificaciones(filtro As FiltroReporte) As ResultadoReporte
        Dim sql As String =
            "SELECT (e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres) AS Estudiante, " &
            "c.NombreCurso AS Curso, " &
            "(d.Apellidos & ', ' & d.Nombres) AS Docente, " &
            "p.NombrePeriodo AS Periodo, " &
            "n.TipoEvaluacion AS Evaluacion, n.Nota, n.Porcentaje, dm.NotaFinal AS PromedioFinal, dm.EstadoCurso AS Estado, n.FechaRegistro " &
            "FROM ((((((Notas n " &
            "INNER JOIN DetalleMatricula dm ON n.IdDetalleMatricula = dm.IdDetalle) " &
            "INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula) " &
            "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
            "INNER JOIN Cursos c ON dm.IdCurso = c.IdCurso) " &
            "INNER JOIN Periodos p ON m.IdPeriodo = p.IdPeriodo) " &
            "LEFT JOIN Docentes d ON n.IdDocente = d.IdDocente) WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If filtro.IdPeriodo > 0 Then
            sql &= "AND m.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = filtro.IdPeriodo})
        End If
        If filtro.IdCurso > 0 Then
            sql &= "AND dm.IdCurso = ? "
            params.Add(New OleDbParameter("@cur", OleDbType.Integer) With {.Value = filtro.IdCurso})
        End If
        If filtro.IdDocente > 0 Then
            sql &= "AND n.IdDocente = ? "
            params.Add(New OleDbParameter("@doc", OleDbType.Integer) With {.Value = filtro.IdDocente})
        End If
        If filtro.IdEstudiante > 0 Then
            sql &= "AND m.IdEstudiante = ? "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = filtro.IdEstudiante})
        End If
        If Not String.IsNullOrWhiteSpace(filtro.Estado) AndAlso filtro.Estado <> "Todos" Then
            sql &= "AND dm.EstadoCurso = ? "
            params.Add(New OleDbParameter("@estC", OleDbType.VarWChar) With {.Value = filtro.Estado})
        End If
        If filtro.IdCarrera > 0 Then
            sql &= "AND e.IdCarrera = ? "
            params.Add(New OleDbParameter("@car", OleDbType.Integer) With {.Value = filtro.IdCarrera})
        End If
        sql &= "ORDER BY e.ApellidoPaterno, c.NombreCurso, n.FechaRegistro DESC"

        Dim dt As DataTable = RepositorioGenerico.ConsultarTablaLista(sql, params)
        Dim sumaNotas As Double = 0
        Dim aprobados As Integer = 0
        Dim desaprobados As Integer = 0
        Dim pendientes As Integer = 0

        For Each r As DataRow In dt.Rows
            Dim val As Double = 0
            If Double.TryParse(r("Nota").ToString(), val) Then sumaNotas += val
            Select Case r("Estado").ToString()
                Case "Aprobado" : aprobados += 1
                Case "Desaprobado" : desaprobados += 1
                Case Else : pendientes += 1
            End Select
        Next
        Dim promGeneral As Double = If(dt.Rows.Count > 0, sumaNotas / dt.Rows.Count, 0)

        Dim res As New ResultadoReporte() With {
            .TipoReporte = "Calificaciones",
            .TituloReporte = "REPORTE DE CALIFICACIONES",
            .SubtituloReporte = "Evaluaciones, pesos porcentuales, promedio final ponderado y estado del curso",
            .TablaPrincipal = dt,
            .TotalRegistros = dt.Rows.Count,
            .ResumenTexto = $"Promedio general: {promGeneral.ToString("0.00", CultureInfo.InvariantCulture)}  |  Aprobados: {aprobados}  |  Desaprobados: {desaprobados}  |  En curso/Pend.: {pendientes}"
        }
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Promedio general", promGeneral.ToString("0.00", CultureInfo.InvariantCulture)))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Registros aprobados", aprobados.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Registros desaprobados", desaprobados.ToString()))
        Return res
    End Function

    Private Shared Function GenerarReporteHorarios(filtro As FiltroReporte) As ResultadoReporte
        Dim sql As String =
            "SELECT p.NombrePeriodo AS Periodo, c.NombreCurso AS Curso, " &
            "(d.Apellidos & ', ' & d.Nombres) AS Docente, a.CodigoAula AS Aula, " &
            "h.DiaSemana, h.HoraInicio, h.HoraFin " &
            "FROM ((((Horarios h " &
            "INNER JOIN Periodos p ON h.IdPeriodo = p.IdPeriodo) " &
            "INNER JOIN Cursos c ON h.IdCurso = c.IdCurso) " &
            "INNER JOIN Docentes d ON h.IdDocente = d.IdDocente) " &
            "INNER JOIN Aulas a ON h.IdAula = a.IdAula) WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If filtro.IdPeriodo > 0 Then
            sql &= "AND h.IdPeriodo = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = filtro.IdPeriodo})
        End If
        If filtro.IdCurso > 0 Then
            sql &= "AND h.IdCurso = ? "
            params.Add(New OleDbParameter("@cur", OleDbType.Integer) With {.Value = filtro.IdCurso})
        End If
        If filtro.IdDocente > 0 Then
            sql &= "AND h.IdDocente = ? "
            params.Add(New OleDbParameter("@doc", OleDbType.Integer) With {.Value = filtro.IdDocente})
        End If
        If filtro.IdAula > 0 Then
            sql &= "AND h.IdAula = ? "
            params.Add(New OleDbParameter("@aula", OleDbType.Integer) With {.Value = filtro.IdAula})
        End If
        If Not String.IsNullOrWhiteSpace(filtro.DiaSemana) AndAlso filtro.DiaSemana <> "Todos" Then
            sql &= "AND h.DiaSemana = ? "
            params.Add(New OleDbParameter("@dia", OleDbType.VarWChar) With {.Value = filtro.DiaSemana})
        End If
        If filtro.IdEstudiante > 0 Then
            sql &= "AND EXISTS (SELECT 1 FROM DetalleMatricula dm INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula WHERE dm.IdCurso = h.IdCurso AND m.IdPeriodo = h.IdPeriodo AND m.IdEstudiante = ? AND m.Estado <> 'Anulada') "
            params.Add(New OleDbParameter("@est", OleDbType.Integer) With {.Value = filtro.IdEstudiante})
        End If
        If filtro.IdCarrera > 0 Then
            sql &= "AND c.IdCarrera = ? "
            params.Add(New OleDbParameter("@car", OleDbType.Integer) With {.Value = filtro.IdCarrera})
        End If
        sql &= "ORDER BY Switch(h.DiaSemana='Lunes',1, h.DiaSemana='Martes',2, h.DiaSemana='Miércoles',3, h.DiaSemana='Jueves',4, h.DiaSemana='Viernes',5, h.DiaSemana='Sábado',6, True,7), h.HoraInicio ASC"

        Dim dt As DataTable = RepositorioGenerico.ConsultarTablaLista(sql, params)
        Dim res As New ResultadoReporte() With {
            .TipoReporte = "Horarios",
            .TituloReporte = "REPORTE DE HORARIOS ACADÉMICOS",
            .SubtituloReporte = "Programación de cursos, docentes, aulas, días y bloques horarios",
            .TablaPrincipal = dt,
            .TotalRegistros = dt.Rows.Count,
            .ResumenTexto = $"Total de horarios programados: {dt.Rows.Count}"
        }
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Total de horarios", dt.Rows.Count.ToString()))
        Return res
    End Function

    Private Shared Function GenerarReporteAsistenciaPersonal(filtro As FiltroReporte) As ResultadoReporte
        Dim sql As String =
            "SELECT (p.Apellidos & ', ' & p.Nombres) AS Personal, p.Area, p.Cargo, " &
            "a.Fecha, a.HoraEntrada, a.HoraSalida, a.EstadoAsistencia, a.Observacion " &
            "FROM AsistenciaPersonalApoyo a INNER JOIN PersonalApoyo p ON a.IdPersonal = p.IdPersonal WHERE 1=1 "

        Dim params As New List(Of OleDbParameter)()
        If filtro.IdPersonal > 0 Then
            sql &= "AND a.IdPersonal = ? "
            params.Add(New OleDbParameter("@per", OleDbType.Integer) With {.Value = filtro.IdPersonal})
        End If
        If Not String.IsNullOrWhiteSpace(filtro.AreaPersonal) AndAlso filtro.AreaPersonal <> "Todas" Then
            sql &= "AND p.Area = ? "
            params.Add(New OleDbParameter("@area", OleDbType.VarWChar) With {.Value = filtro.AreaPersonal})
        End If
        If Not String.IsNullOrWhiteSpace(filtro.Estado) AndAlso filtro.Estado <> "Todos" Then
            sql &= "AND a.EstadoAsistencia = ? "
            params.Add(New OleDbParameter("@est", OleDbType.VarWChar) With {.Value = filtro.Estado})
        End If
        If filtro.UsarRangoFechas Then
            sql &= "AND a.Fecha >= ? AND a.Fecha < ? "
            params.Add(New OleDbParameter("@f1", OleDbType.Date) With {.Value = filtro.FechaInicio.Date})
            params.Add(New OleDbParameter("@f2", OleDbType.Date) With {.Value = filtro.FechaFin.Date.AddDays(1)})
        End If
        sql &= "ORDER BY a.Fecha DESC, a.IdAsistenciaPersonal DESC"

        Dim dt As DataTable = RepositorioGenerico.ConsultarTablaLista(sql, params)
        Dim presentes As Integer = 0
        Dim pendientesSalida As Integer = 0
        For Each r As DataRow In dt.Rows
            If String.Equals(r("EstadoAsistencia").ToString(), "Presente", StringComparison.OrdinalIgnoreCase) Then
                presentes += 1
            End If
            If IsDBNull(r("HoraSalida")) Then
                pendientesSalida += 1
            End If
        Next

        Dim res As New ResultadoReporte() With {
            .TipoReporte = "Asistencia de personal de apoyo",
            .TituloReporte = "REPORTE DE ASISTENCIA DE PERSONAL DE APOYO",
            .SubtituloReporte = "Registro de entradas, salidas, área, cargo y observaciones",
            .TablaPrincipal = dt,
            .TotalRegistros = dt.Rows.Count,
            .ResumenTexto = $"Presentes: {presentes}  |  Pendientes de salida: {pendientesSalida}"
        }
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Presentes", presentes.ToString()))
        res.Subtotales.Add(New KeyValuePair(Of String, String)("Pendientes de salida", pendientesSalida.ToString()))
        Return res
    End Function

End Class
