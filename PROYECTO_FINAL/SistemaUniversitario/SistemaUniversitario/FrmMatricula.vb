Imports System.Data.OleDb

Public Class FrmMatricula
    Private Const CostoPorCredito As Decimal = 120D
    Private idEstudianteActual As Integer = 0
    Private idCarreraEstudiante As Integer = 0
    Private dtDetalle As DataTable

    Private Sub FrmMatricula_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarPeriodos()
        InicializarTablaDetalle()
        LimpiarFormulario()
    End Sub

    Private Sub CargarPeriodos()
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla(
            "SELECT IdPeriodo, NombrePeriodo FROM Periodos WHERE Estado IN ('En curso', 'Planificado') ORDER BY IdPeriodo DESC"
        )
        cmbPeriodoMatricula.DataSource = dt
        cmbPeriodoMatricula.DisplayMember = "NombrePeriodo"
        cmbPeriodoMatricula.ValueMember = "IdPeriodo"
        If dt.Rows.Count > 0 Then cmbPeriodoMatricula.SelectedIndex = 0
    End Sub

    Private Sub InicializarTablaDetalle()
        dtDetalle = New DataTable()
        dtDetalle.Columns.Add("IdCurso", GetType(Integer))
        dtDetalle.Columns.Add("CodigoCurso", GetType(String))
        dtDetalle.Columns.Add("NombreCurso", GetType(String))
        dtDetalle.Columns.Add("Ciclo", GetType(Integer))
        dtDetalle.Columns.Add("Creditos", GetType(Integer))

        dgvDetalleMatricula.DataSource = dtDetalle
        If dgvDetalleMatricula.Columns.Contains("IdCurso") Then dgvDetalleMatricula.Columns("IdCurso").Visible = False
        If dgvDetalleMatricula.Columns.Contains("CodigoCurso") Then dgvDetalleMatricula.Columns("CodigoCurso").HeaderText = "Código"
        If dgvDetalleMatricula.Columns.Contains("NombreCurso") Then dgvDetalleMatricula.Columns("NombreCurso").HeaderText = "Curso"
    End Sub

    Private Sub btnBuscarEstudiante_Click(sender As Object, e As EventArgs) Handles btnBuscarEstudiante.Click
        BuscarEstudiante()
    End Sub

    Private Sub txtBuscarEstudianteMatricula_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscarEstudianteMatricula.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            BuscarEstudiante()
        End If
    End Sub

    Private Sub BuscarEstudiante()
        Dim criterio As String = txtBuscarEstudianteMatricula.Text.Trim()
        If String.IsNullOrWhiteSpace(criterio) Then
            MessageBox.Show("Ingrese el código o DNI del estudiante.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtBuscarEstudianteMatricula.Focus()
            Return
        End If

        Try
            Dim dt As DataTable = ModuleEstilos.ConsultarTabla(
                "SELECT E.IdEstudiante, E.CodigoEstudiante, E.DNI, " &
                "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS NombreCompleto, " &
                "E.IdCarrera, C.NombreCarrera, E.Estado " &
                "FROM Estudiantes AS E INNER JOIN Carreras AS C ON E.IdCarrera = C.IdCarrera " &
                "WHERE E.CodigoEstudiante = ? OR E.DNI = ?",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = criterio},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = criterio}
            )

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No se encontró ningún estudiante con ese código o DNI.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim fila As DataRow = dt.Rows(0)
            If fila("Estado").ToString() <> "Activo" Then
                MessageBox.Show("El estudiante se encuentra inactivo y no puede matricularse.", "Estudiante inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            idEstudianteActual = Convert.ToInt32(fila("IdEstudiante"))
            idCarreraEstudiante = Convert.ToInt32(fila("IdCarrera"))
            lblNombreEstudiante.Text = "Estudiante: " & fila("NombreCompleto").ToString() & " (" & fila("CodigoEstudiante").ToString() & ")"
            lblCarreraEstudiante.Text = "Carrera: " & fila("NombreCarrera").ToString()

            CargarCursosDisponibles()
            dtDetalle.Rows.Clear()
            ActualizarTotales()
        Catch ex As Exception
            MessageBox.Show("Error al buscar estudiante: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarCursosDisponibles()
        Dim dt As DataTable = ModuleEstilos.ConsultarTabla(
            "SELECT IdCurso, CodigoCurso, NombreCurso, Ciclo, Creditos " &
            "FROM Cursos WHERE IdCarrera = ? AND Estado = 'Activo' ORDER BY Ciclo, NombreCurso",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idCarreraEstudiante}
        )
        dgvCursosDisponibles.DataSource = dt
        If dgvCursosDisponibles.Columns.Contains("IdCurso") Then dgvCursosDisponibles.Columns("IdCurso").Visible = False
        If dgvCursosDisponibles.Columns.Contains("CodigoCurso") Then dgvCursosDisponibles.Columns("CodigoCurso").HeaderText = "Código"
        If dgvCursosDisponibles.Columns.Contains("NombreCurso") Then dgvCursosDisponibles.Columns("NombreCurso").HeaderText = "Curso"
    End Sub

    Private Sub btnAgregarCurso_Click(sender As Object, e As EventArgs) Handles btnAgregarCurso.Click
        If dgvCursosDisponibles.SelectedRows.Count = 0 Then
            MessageBox.Show("Seleccione un curso disponible para agregar.", "Matrícula", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim fila As DataGridViewRow = dgvCursosDisponibles.SelectedRows(0)
        Dim idCurso As Integer = Convert.ToInt32(fila.Cells("IdCurso").Value)

        For Each row As DataRow In dtDetalle.Rows
            If Convert.ToInt32(row("IdCurso")) = idCurso Then
                MessageBox.Show("El curso ya fue agregado a la matrícula.", "Curso duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        Next

        dtDetalle.Rows.Add(
            idCurso,
            fila.Cells("CodigoCurso").Value.ToString(),
            fila.Cells("NombreCurso").Value.ToString(),
            Convert.ToInt32(fila.Cells("Ciclo").Value),
            Convert.ToInt32(fila.Cells("Creditos").Value)
        )
        ActualizarTotales()
    End Sub

    Private Sub btnQuitarCurso_Click(sender As Object, e As EventArgs) Handles btnQuitarCurso.Click
        If dgvDetalleMatricula.SelectedRows.Count = 0 Then
            MessageBox.Show("Seleccione un curso de la lista de seleccionados.", "Matrícula", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idx As Integer = dgvDetalleMatricula.SelectedRows(0).Index
        If idx >= 0 AndAlso idx < dtDetalle.Rows.Count Then
            dtDetalle.Rows.RemoveAt(idx)
            ActualizarTotales()
        End If
    End Sub

    Private Sub ActualizarTotales()
        Dim totalCreditos As Integer = 0
        For Each row As DataRow In dtDetalle.Rows
            totalCreditos += Convert.ToInt32(row("Creditos"))
        Next
        Dim totalPagar As Decimal = totalCreditos * CostoPorCredito
        lblTotalCreditos.Text = "Total de créditos: " & totalCreditos.ToString()
        lblTotalPagar.Text = "Total a pagar: S/ " & totalPagar.ToString("N2")
    End Sub

    Private Sub btnGuardarMatricula_Click(sender As Object, e As EventArgs) Handles btnGuardarMatricula.Click
        If idEstudianteActual = 0 Then
            MessageBox.Show("Busque y seleccione un estudiante activo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If cmbPeriodoMatricula.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione un periodo académico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If dtDetalle.Rows.Count = 0 Then
            MessageBox.Show("Agregue al menos un curso a la matrícula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoMatricula.SelectedValue)
        Dim existe As Object = ModuleEstilos.EjecutarEscalar(
            "SELECT COUNT(*) FROM Matriculas WHERE IdEstudiante = ? AND IdPeriodo = ? AND Estado <> 'Anulada'",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEstudianteActual},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idPeriodo}
        )
        If Convert.ToInt32(existe) > 0 Then
            MessageBox.Show("El estudiante ya cuenta con una matrícula registrada en este periodo.", "Matrícula duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim totalCreditos As Integer = 0
        For Each row As DataRow In dtDetalle.Rows
            totalCreditos += Convert.ToInt32(row("Creditos"))
        Next
        Dim totalPagar As Decimal = totalCreditos * CostoPorCredito

        Try
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                conexion.Open()
                Using transaccion As OleDbTransaction = conexion.BeginTransaction()
                    Try
                        Dim idUsuarioReg As Integer = If(ModuleSesion.IdUsuarioActual > 0, ModuleSesion.IdUsuarioActual, 1)
                        Dim sqlCab As String =
                            "INSERT INTO Matriculas (IdEstudiante, IdPeriodo, FechaMatricula, IdUsuario, Estado, TotalPagar) " &
                            "VALUES (?, ?, ?, ?, ?, ?)"
                        Using cmdCab As New OleDbCommand(sqlCab, conexion, transaccion)
                            cmdCab.Parameters.Add("@p1", OleDbType.Integer).Value = idEstudianteActual
                            cmdCab.Parameters.Add("@p2", OleDbType.Integer).Value = idPeriodo
                            cmdCab.Parameters.Add("@p3", OleDbType.Date).Value = DateTime.Now
                            cmdCab.Parameters.Add("@p4", OleDbType.Integer).Value = idUsuarioReg
                            cmdCab.Parameters.Add("@p5", OleDbType.VarWChar).Value = "Confirmada"
                            cmdCab.Parameters.Add("@p6", OleDbType.Currency).Value = totalPagar
                            cmdCab.ExecuteNonQuery()
                        End Using

                        Dim idMatriculaNueva As Integer
                        Using cmdId As New OleDbCommand("SELECT @@IDENTITY", conexion, transaccion)
                            idMatriculaNueva = Convert.ToInt32(cmdId.ExecuteScalar())
                        End Using

                        For Each row As DataRow In dtDetalle.Rows
                            Dim sqlDet As String =
                                "INSERT INTO DetalleMatricula (IdMatricula, IdCurso, NotaFinal, EstadoCurso) VALUES (?, ?, ?, ?)"
                            Using cmdDet As New OleDbCommand(sqlDet, conexion, transaccion)
                                cmdDet.Parameters.Add("@p1", OleDbType.Integer).Value = idMatriculaNueva
                                cmdDet.Parameters.Add("@p2", OleDbType.Integer).Value = Convert.ToInt32(row("IdCurso"))
                                cmdDet.Parameters.Add("@p3", OleDbType.Double).Value = 0
                                cmdDet.Parameters.Add("@p4", OleDbType.VarWChar).Value = "En curso"
                                cmdDet.ExecuteNonQuery()
                            End Using
                        Next

                        transaccion.Commit()
                        MessageBox.Show(
                            "Matrícula N° " & idMatriculaNueva.ToString() & " registrada correctamente." & Environment.NewLine &
                            "Total a pagar: S/ " & totalPagar.ToString("N2"),
                            "Matrícula confirmada",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        )
                        LimpiarFormulario()
                    Catch
                        transaccion.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al guardar la matrícula: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LimpiarFormulario()
        idEstudianteActual = 0
        idCarreraEstudiante = 0
        txtBuscarEstudianteMatricula.Clear()
        lblNombreEstudiante.Text = "Estudiante: --"
        lblCarreraEstudiante.Text = "Carrera: --"
        dgvCursosDisponibles.DataSource = Nothing
        If dtDetalle IsNot Nothing Then dtDetalle.Rows.Clear()
        ActualizarTotales()
        txtBuscarEstudianteMatricula.Focus()
    End Sub

    Private Sub btnLimpiarMatricula_Click(sender As Object, e As EventArgs) Handles btnLimpiarMatricula.Click
        LimpiarFormulario()
    End Sub

    Private Sub btnCerrarMatricula_Click(sender As Object, e As EventArgs) Handles btnCerrarMatricula.Click
        Me.Close()
    End Sub

End Class
