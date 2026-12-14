Imports System.Data.OleDb
Imports System.Globalization

Public Class FrmNotas

    Private cargandoCombos As Boolean = False
    Private idNotaSeleccionada As Integer = 0

    Private Sub FrmNotas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ConfigurarControles()
            CargarTiposEvaluacion()
            CargarPeriodos()
        Catch ex As Exception
            MessageBox.Show("Error al cargar el módulo de calificaciones:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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
        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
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

            Dim tabla As DataTable = EjecutarConsultaTabla(consulta, idPeriodo, idPeriodo)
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
            Return
        End If

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoNota.SelectedValue)
        Dim idCurso As Integer = Convert.ToInt32(cmbCursoNota.SelectedValue)

        CargarDocentesRelacionados(idPeriodo, idCurso)
        CargarEstudiantesMatriculados(idPeriodo, idCurso)
        CargarNotasGrid(idPeriodo, idCurso)
    End Sub

    Private Sub CargarDocentesRelacionados(idPeriodo As Integer, idCurso As Integer)
        Dim consulta As String =
            "SELECT DISTINCT d.IdDocente, d.Apellidos & ', ' & d.Nombres AS NombreDocente " &
            "FROM Docentes d INNER JOIN Horarios h ON d.IdDocente = h.IdDocente " &
            "WHERE h.IdPeriodo = ? AND h.IdCurso = ? AND d.Estado = 'Activo' " &
            "ORDER BY d.Apellidos & ', ' & d.Nombres"

        Dim tabla As DataTable = EjecutarConsultaTabla(consulta, idPeriodo, idCurso)
        If tabla.Rows.Count = 0 Then
            tabla = EjecutarConsultaTabla(
                "SELECT IdDocente, Apellidos & ', ' & Nombres AS NombreDocente " &
                "FROM Docentes WHERE Estado = 'Activo' ORDER BY Apellidos, Nombres"
            )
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
    End Sub

    Private Sub CargarNotasGrid(idPeriodo As Integer, idCurso As Integer)
        Try
            Dim consulta As String =
                "SELECT n.IdNota, n.IdDetalleMatricula, n.IdDocente, " &
                "e.CodigoEstudiante, " &
                "e.ApellidoPaterno & ' ' & e.ApellidoMaterno & ', ' & e.Nombres AS Estudiante, " &
                "n.TipoEvaluacion, n.Nota, n.Porcentaje, n.Observacion, " &
                "d.Apellidos & ', ' & d.Nombres AS Docente, n.FechaRegistro " &
                "FROM ((((Notas n " &
                "INNER JOIN DetalleMatricula dm ON n.IdDetalleMatricula = dm.IdDetalle) " &
                "INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula) " &
                "INNER JOIN Estudiantes e ON m.IdEstudiante = e.IdEstudiante) " &
                "LEFT JOIN Docentes d ON n.IdDocente = d.IdDocente) " &
                "WHERE m.IdPeriodo = ? AND dm.IdCurso = ? " &
                "ORDER BY n.FechaRegistro DESC, n.IdNota DESC"

            Dim tabla As DataTable = EjecutarConsultaTabla(consulta, idPeriodo, idCurso)
            dgvNotas.DataSource = tabla
            FormatearGridNotas()
            ActualizarResumen(tabla)
        Catch ex As Exception
            MessageBox.Show("Error al cargar calificaciones:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    Private Sub cmbPeriodoNota_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriodoNota.SelectedIndexChanged
        If cargandoCombos Then Return
        CargarCursosPorPeriodo()
    End Sub

    Private Sub cmbCursoNota_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCursoNota.SelectedIndexChanged
        If cargandoCombos Then Return
        CargarDatosCursoYNotas()
    End Sub

    Private Function ValidarNota(ByRef valorNota As Double) As Boolean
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
            MessageBox.Show("La calificación debe estar en el rango de 0 a 20.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNota.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function ExisteNotaDuplicada(idDetalle As Integer, tipoEval As String, idExcluir As Integer) As Boolean
        Dim consulta As String =
            "SELECT COUNT(*) FROM Notas " &
            "WHERE IdDetalleMatricula = ? AND UCase(Trim(TipoEvaluacion)) = UCase(?) AND IdNota <> ?"

        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Using comando As New OleDbCommand(consulta, conexion)
                comando.Parameters.Add("@p1", OleDbType.Integer).Value = idDetalle
                comando.Parameters.Add("@p2", OleDbType.VarWChar).Value = tipoEval.Trim()
                comando.Parameters.Add("@p3", OleDbType.Integer).Value = idExcluir
                conexion.Open()
                Return Convert.ToInt32(comando.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    Private Sub ActualizarNotaFinalDetalle(idDetalle As Integer)
        Dim consultaProm As String = "SELECT AVG(Nota) FROM Notas WHERE IdDetalleMatricula = ?"
        Dim promedio As Double = 0
        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            conexion.Open()
            Using cmdProm As New OleDbCommand(consultaProm, conexion)
                cmdProm.Parameters.Add("@p1", OleDbType.Integer).Value = idDetalle
                Dim res As Object = cmdProm.ExecuteScalar()
                If res IsNot Nothing AndAlso res IsNot DBNull.Value Then
                    promedio = Math.Round(Convert.ToDouble(res), 2)
                End If
            End Using

            Dim estadoCurso As String = If(promedio >= 10.5, "Aprobado", "En curso")
            Dim consultaUpd As String = "UPDATE DetalleMatricula SET NotaFinal = ?, EstadoCurso = ? WHERE IdDetalle = ?"
            Using cmdUpd As New OleDbCommand(consultaUpd, conexion)
                cmdUpd.Parameters.Add("@p1", OleDbType.Double).Value = promedio
                cmdUpd.Parameters.Add("@p2", OleDbType.VarWChar).Value = estadoCurso
                cmdUpd.Parameters.Add("@p3", OleDbType.Integer).Value = idDetalle
                cmdUpd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub btnGuardarNota_Click(sender As Object, e As EventArgs) Handles btnGuardarNota.Click
        Dim valorNota As Double = 0
        If Not ValidarNota(valorNota) Then Return

        Try
            Dim idDetalle As Integer = Convert.ToInt32(cmbEstudianteNota.SelectedValue)
            Dim idDocente As Integer = Convert.ToInt32(cmbDocenteNota.SelectedValue)
            Dim tipoEval As String = cmbTipoEvaluacion.Text

            If ExisteNotaDuplicada(idDetalle, tipoEval, 0) Then
                MessageBox.Show("Ya existe una calificación registrada para este estudiante, curso, periodo y evaluación.", "Nota duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim consulta As String =
                "INSERT INTO Notas (IdDetalleMatricula, TipoEvaluacion, Nota, Porcentaje, FechaRegistro, IdDocente, Observacion) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?)"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.Integer).Value = idDetalle
                    comando.Parameters.Add("@p2", OleDbType.VarWChar).Value = tipoEval
                    comando.Parameters.Add("@p3", OleDbType.Double).Value = valorNota
                    comando.Parameters.Add("@p4", OleDbType.Double).Value = Convert.ToDouble(nudPorcentaje.Value)
                    comando.Parameters.Add("@p5", OleDbType.Date).Value = DateTime.Now
                    comando.Parameters.Add("@p6", OleDbType.Integer).Value = idDocente
                    comando.Parameters.Add("@p7", OleDbType.VarWChar).Value = txtObservacionNota.Text.Trim()

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            ActualizarNotaFinalDetalle(idDetalle)
            MessageBox.Show("Calificación registrada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)

            CargarNotasGrid(Convert.ToInt32(cmbPeriodoNota.SelectedValue), Convert.ToInt32(cmbCursoNota.SelectedValue))
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar la calificación:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarNota_Click(sender As Object, e As EventArgs) Handles btnModificarNota.Click
        If idNotaSeleccionada = 0 Then
            MessageBox.Show("Seleccione una calificación de la tabla para modificar.", "Modificar nota", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim valorNota As Double = 0
        If Not ValidarNota(valorNota) Then Return

        Try
            Dim idDetalle As Integer = Convert.ToInt32(cmbEstudianteNota.SelectedValue)
            Dim idDocente As Integer = Convert.ToInt32(cmbDocenteNota.SelectedValue)
            Dim tipoEval As String = cmbTipoEvaluacion.Text

            If ExisteNotaDuplicada(idDetalle, tipoEval, idNotaSeleccionada) Then
                MessageBox.Show("Ya existe otra calificación para este estudiante, curso, periodo y evaluación.", "Nota duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim consulta As String =
                "UPDATE Notas SET IdDetalleMatricula = ?, TipoEvaluacion = ?, Nota = ?, Porcentaje = ?, " &
                "FechaRegistro = ?, IdDocente = ?, Observacion = ? WHERE IdNota = ?"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.Integer).Value = idDetalle
                    comando.Parameters.Add("@p2", OleDbType.VarWChar).Value = tipoEval
                    comando.Parameters.Add("@p3", OleDbType.Double).Value = valorNota
                    comando.Parameters.Add("@p4", OleDbType.Double).Value = Convert.ToDouble(nudPorcentaje.Value)
                    comando.Parameters.Add("@p5", OleDbType.Date).Value = DateTime.Now
                    comando.Parameters.Add("@p6", OleDbType.Integer).Value = idDocente
                    comando.Parameters.Add("@p7", OleDbType.VarWChar).Value = txtObservacionNota.Text.Trim()
                    comando.Parameters.Add("@p8", OleDbType.Integer).Value = idNotaSeleccionada

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            ActualizarNotaFinalDetalle(idDetalle)
            MessageBox.Show("Calificación modificada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)

            CargarNotasGrid(Convert.ToInt32(cmbPeriodoNota.SelectedValue), Convert.ToInt32(cmbCursoNota.SelectedValue))
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar la calificación:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

            Dim consulta As String = "DELETE FROM Notas WHERE IdNota = ?"
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.Integer).Value = idNotaSeleccionada
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            If idDetalle > 0 Then ActualizarNotaFinalDetalle(idDetalle)
            MessageBox.Show("Calificación eliminada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)

            CargarNotasGrid(Convert.ToInt32(cmbPeriodoNota.SelectedValue), Convert.ToInt32(cmbCursoNota.SelectedValue))
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar la calificación:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

            If fila.Cells("IdDocente").Value IsNot Nothing AndAlso Not IsDBNull(fila.Cells("IdDocente").Value) Then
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
        Catch ex As Exception
            MessageBox.Show("No se pudo seleccionar la calificación:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
