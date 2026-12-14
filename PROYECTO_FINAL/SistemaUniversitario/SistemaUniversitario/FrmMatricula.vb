Imports System.Configuration
Imports System.Data.OleDb

Public Class FrmMatricula
    Private idEstudianteActual As Integer = 0
    Private codigoEstudianteActual As String = String.Empty
    Private idCarreraEstudiante As Integer = 0
    Private dtDetalle As DataTable
    Private ultimoIdPeriodoMatriculado As Integer = 0
    Private ultimoCodigoMatriculado As String = String.Empty

    Private ReadOnly Property CostoPorCredito As Decimal
        Get
            Dim val As Decimal = 120D
            Decimal.TryParse(ConfigurationManager.AppSettings("CostoPorCredito"), val)
            Return If(val > 0D, val, 120D)
        End Get
    End Property

    Private Sub FrmMatricula_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not PermisosService.ValidarAccesoFormulario(ModuloSistema.Matricula, "Matrícula Académica") Then
            Me.Close()
            Return
        End If

        txtBuscarEstudianteMatricula.PlaceholderText = "Código, DNI o nombre (Ej. E001)"
        CargarPeriodos()
        InicializarTablaDetalle()
        LimpiarFormulario()
    End Sub

    Private Sub CargarPeriodos()
        Try
            Dim dt As DataTable = RepositorioGenerico.ConsultarTabla(
                "SELECT IdPeriodo, NombrePeriodo & ' (' & Estado & ')' AS NombreMostrar, NombrePeriodo, Estado, FechaLimiteMatricula " &
                "FROM Periodos ORDER BY IdPeriodo DESC"
            )
            cmbPeriodoMatricula.DataSource = dt
            cmbPeriodoMatricula.DisplayMember = "NombreMostrar"
            cmbPeriodoMatricula.ValueMember = "IdPeriodo"
            If dt.Rows.Count > 0 Then
                Dim idxEnCurso As Integer = 0
                For i As Integer = 0 To dt.Rows.Count - 1
                    If String.Equals(dt.Rows(i)("Estado").ToString().Trim(), "En curso", StringComparison.OrdinalIgnoreCase) Then
                        idxEnCurso = i
                        Exit For
                    End If
                Next
                cmbPeriodoMatricula.SelectedIndex = idxEnCurso
            End If
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmMatricula.CargarPeriodos", "No se pudieron cargar los periodos académicos.", ex)
        End Try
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
        If dgvDetalleMatricula.Columns.Contains("Creditos") Then dgvDetalleMatricula.Columns("Creditos").HeaderText = "Créditos"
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
            MessageBox.Show("Ingrese el código, DNI o nombre del estudiante.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtBuscarEstudianteMatricula.Focus()
            Return
        End If

        Try
            Dim likeCrit As String = "%" & criterio & "%"
            Dim dt As DataTable = RepositorioGenerico.ConsultarTabla(
                "SELECT E.IdEstudiante, E.CodigoEstudiante, E.DNI, " &
                "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS NombreCompleto, " &
                "E.IdCarrera, C.NombreCarrera, E.Estado " &
                "FROM Estudiantes AS E INNER JOIN Carreras AS C ON E.IdCarrera = C.IdCarrera " &
                "WHERE E.CodigoEstudiante = ? OR E.DNI = ? OR E.ApellidoPaterno LIKE ? OR E.ApellidoMaterno LIKE ? OR E.Nombres LIKE ? " &
                "ORDER BY E.ApellidoPaterno, E.Nombres",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = criterio},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = criterio},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = likeCrit},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = likeCrit},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = likeCrit}
            )

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No se encontró ningún estudiante con ese código, DNI o nombre.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim fila As DataRow = dt.Rows(0)
            If dt.Rows.Count > 1 Then
                fila = SeleccionarEstudianteDeLista(dt)
                If fila Is Nothing Then Return
            End If

            If Not String.Equals(fila("Estado").ToString().Trim(), "Activo", StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("El estudiante se encuentra inactivo y no puede matricularse.", "Estudiante inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            idEstudianteActual = Convert.ToInt32(fila("IdEstudiante"))
            codigoEstudianteActual = fila("CodigoEstudiante").ToString()
            idCarreraEstudiante = Convert.ToInt32(fila("IdCarrera"))
            lblNombreEstudiante.Text = $"Estudiante: {fila("NombreCompleto")} ({codigoEstudianteActual} | DNI {fila("DNI")})"
            lblCarreraEstudiante.Text = "Carrera: " & fila("NombreCarrera").ToString()

            CargarCursosDisponibles()
            dtDetalle.Rows.Clear()
            ActualizarTotales()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmMatricula.BuscarEstudiante", "No se pudo buscar el estudiante.", ex)
        End Try
    End Sub

    Private Function SeleccionarEstudianteDeLista(dt As DataTable) As DataRow
        Using dlg As New Form()
            dlg.Text = "Seleccione un estudiante"
            dlg.Size = New Size(640, 360)
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.MaximizeBox = False
            dlg.MinimizeBox = False

            Dim dgv As New DataGridView With {
                .Dock = DockStyle.Fill,
                .DataSource = dt,
                .ReadOnly = True,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                .MultiSelect = False,
                .AllowUserToAddRows = False,
                .RowHeadersVisible = False,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            }
            ModuleEstilos.EstilizarDataGridClasico(dgv)

            Dim pnl As New Panel With {.Dock = DockStyle.Bottom, .Height = 46}
            Dim btnOk As New Button With {.Text = "Seleccionar", .DialogResult = DialogResult.OK, .Location = New Point(420, 8), .Size = New Size(96, 30)}
            Dim btnCancel As New Button With {.Text = "Cancelar", .DialogResult = DialogResult.Cancel, .Location = New Point(524, 8), .Size = New Size(90, 30)}
            pnl.Controls.AddRange(New Control() {btnOk, btnCancel})
            dlg.Controls.Add(dgv)
            dlg.Controls.Add(pnl)
            dlg.AcceptButton = btnOk

            AddHandler dgv.CellDoubleClick, Sub(s, ev)
                                                If ev.RowIndex >= 0 Then dlg.DialogResult = DialogResult.OK
                                            End Sub

            If dlg.ShowDialog(Me) = DialogResult.OK AndAlso dgv.SelectedRows.Count > 0 Then
                Return dt.Rows(dgv.SelectedRows(0).Index)
            End If
        End Using
        Return Nothing
    End Function

    Private Sub CargarCursosDisponibles()
        Dim dt As DataTable = RepositorioGenerico.ConsultarTabla(
            "SELECT IdCurso, CodigoCurso, NombreCurso, Ciclo, Creditos " &
            "FROM Cursos WHERE IdCarrera = ? AND Estado = 'Activo' ORDER BY Ciclo, NombreCurso",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idCarreraEstudiante}
        )
        dgvCursosDisponibles.DataSource = dt
        If dgvCursosDisponibles.Columns.Contains("IdCurso") Then dgvCursosDisponibles.Columns("IdCurso").Visible = False
        If dgvCursosDisponibles.Columns.Contains("CodigoCurso") Then dgvCursosDisponibles.Columns("CodigoCurso").HeaderText = "Código"
        If dgvCursosDisponibles.Columns.Contains("NombreCurso") Then dgvCursosDisponibles.Columns("NombreCurso").HeaderText = "Curso"
        If dgvCursosDisponibles.Columns.Contains("Creditos") Then dgvCursosDisponibles.Columns("Creditos").HeaderText = "Créditos"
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

        ' Bloquear matrícula en periodos cerrados o finalizados
        Dim filaPeriodo As DataRowView = TryCast(cmbPeriodoMatricula.SelectedItem, DataRowView)
        If filaPeriodo IsNot Nothing Then
            Dim estadoPeriodo As String = filaPeriodo("Estado").ToString().Trim()
            If String.Equals(estadoPeriodo, "Cerrado", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(estadoPeriodo, "Finalizado", StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show($"No se pueden registrar matrículas en un periodo con estado '{estadoPeriodo}'.", "Periodo cerrado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        If dtDetalle.Rows.Count = 0 Then
            MessageBox.Show("Agregue al menos un curso a la matrícula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoMatricula.SelectedValue)
        Dim existe As Object = RepositorioGenerico.EjecutarEscalar(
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
            Dim idMatriculaNueva As Integer = 0
            Using conexion As OleDbConnection = ConexionBD.CrearConexion()
                conexion.Open()
                Using transaccion As OleDbTransaction = conexion.BeginTransaction()
                    Try
                        Dim idUsuarioReg As Integer = If(SesionService.IdUsuarioActual > 0, SesionService.IdUsuarioActual, 1)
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
                    Catch
                        transaccion.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            ultimoCodigoMatriculado = codigoEstudianteActual
            ultimoIdPeriodoMatriculado = idPeriodo

            Dim abrirConstancia As DialogResult = MessageBox.Show(
                $"Matrícula N° {idMatriculaNueva} registrada correctamente.{Environment.NewLine}" &
                $"Total a pagar: S/ {totalPagar:N2}{Environment.NewLine}{Environment.NewLine}" &
                "¿Desea generar y visualizar la Constancia de Matrícula ahora?",
                "Matrícula confirmada",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            )

            If abrirConstancia = DialogResult.Yes Then
                Using frm As New FrmConstanciaMatricula()
                    frm.CriterioInicial = ultimoCodigoMatriculado
                    frm.IdPeriodoInicial = ultimoIdPeriodoMatriculado
                    frm.ShowDialog(Me)
                End Using
            End If

            LimpiarFormulario()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmMatricula.GuardarMatricula", "No se pudo guardar la matrícula. La operación fue revertida.", ex)
        End Try
    End Sub

    Private Sub LimpiarFormulario()
        idEstudianteActual = 0
        codigoEstudianteActual = String.Empty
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
