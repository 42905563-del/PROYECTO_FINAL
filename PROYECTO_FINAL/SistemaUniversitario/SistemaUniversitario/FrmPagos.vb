Imports System.Data.OleDb
Imports System.Globalization

Public Class FrmPagos
    Private idMatriculaActual As Integer = 0
    Private totalMatriculaActual As Decimal = 0D
    Private totalPagadoActual As Decimal = 0D
    Private saldoPendienteActual As Decimal = 0D

    Private Sub FrmPagos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not PermisosService.ValidarAccesoFormulario(ModuloSistema.Pagos, "Pagos y Conceptos Académicos") Then
            Me.Close()
            Return
        End If

        txtCodigoMatriculaPago.PlaceholderText = "N° matrícula, código o DNI"
        CargarCombos()
        CargarHistorialPagos()
        LimpiarCampos()
    End Sub

    Private Sub CargarCombos()
        cmbConceptoPago.Items.Clear()
        cmbConceptoPago.Items.AddRange(New Object() {"Matrícula", "Pensión 1", "Pensión 2", "Pensión 3", "Pensión 4", "Constancia", "Otros"})

        cmbMetodoPago.Items.Clear()
        cmbMetodoPago.Items.AddRange(New Object() {"Efectivo", "Tarjeta", "Transferencia", "Yape", "Plin"})

        cmbEstadoPago.Items.Clear()
        cmbEstadoPago.Items.AddRange(New Object() {"Pagado", "Parcial", "Pendiente"})
    End Sub

    Private Sub CargarHistorialPagos(Optional idMatriculaFiltro As Integer = 0)
        Try
            Dim sqlBase As String =
                "SELECT P.IdPago, P.IdMatricula, " &
                "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                "P.Concepto, P.Monto, P.FechaPago, P.MetodoPago, P.NumeroOperacion, U.NombreUsuario AS Responsable " &
                "FROM ((Pagos AS P " &
                "INNER JOIN Matriculas AS M ON P.IdMatricula = M.IdMatricula) " &
                "INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                "LEFT JOIN Usuarios AS U ON P.IdUsuario = U.IdUsuario "

            Dim dt As DataTable
            If idMatriculaFiltro > 0 Then
                dt = RepositorioGenerico.ConsultarTabla(
                    sqlBase & "WHERE P.IdMatricula = ? ORDER BY P.IdPago DESC",
                    New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idMatriculaFiltro}
                )
            Else
                dt = RepositorioGenerico.ConsultarTabla(sqlBase & "ORDER BY P.IdPago DESC")
            End If

            dgvHistorialPagos.DataSource = dt
            If dgvHistorialPagos.Columns.Contains("IdPago") Then dgvHistorialPagos.Columns("IdPago").Visible = False
            If dgvHistorialPagos.Columns.Contains("IdMatricula") Then dgvHistorialPagos.Columns("IdMatricula").HeaderText = "Matrícula"
            If dgvHistorialPagos.Columns.Contains("Monto") Then dgvHistorialPagos.Columns("Monto").DefaultCellStyle.Format = "N2"
            If dgvHistorialPagos.Columns.Contains("FechaPago") Then
                dgvHistorialPagos.Columns("FechaPago").HeaderText = "Fecha"
                dgvHistorialPagos.Columns("FechaPago").DefaultCellStyle.Format = "dd/MM/yyyy"
            End If
            If dgvHistorialPagos.Columns.Contains("MetodoPago") Then dgvHistorialPagos.Columns("MetodoPago").HeaderText = "Método"
            If dgvHistorialPagos.Columns.Contains("NumeroOperacion") Then dgvHistorialPagos.Columns("NumeroOperacion").HeaderText = "Operación"
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmPagos.CargarHistorial", "No se pudo cargar el historial de pagos.", ex)
        End Try
    End Sub

    Private Sub btnBuscarMatriculaPago_Click(sender As Object, e As EventArgs) Handles btnBuscarMatriculaPago.Click
        BuscarMatricula()
    End Sub

    Private Sub txtCodigoMatriculaPago_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCodigoMatriculaPago.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            BuscarMatricula()
        End If
    End Sub

    Private Sub BuscarMatricula()
        Dim criterio As String = txtCodigoMatriculaPago.Text.Trim()
        If String.IsNullOrWhiteSpace(criterio) Then
            MessageBox.Show("Ingrese el número de matrícula, código o DNI del estudiante.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoMatriculaPago.Focus()
            Return
        End If

        Try
            Dim idMat As Integer
            Dim dt As DataTable
            If Integer.TryParse(criterio, idMat) AndAlso idMat > 0 Then
                dt = RepositorioGenerico.ConsultarTabla(
                    "SELECT M.IdMatricula, M.TotalPagar, M.Estado, P.NombrePeriodo, " &
                    "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                    "(SELECT SUM(Pg.Monto) FROM Pagos AS Pg WHERE Pg.IdMatricula = M.IdMatricula) AS TotalPagado " &
                    "FROM (Matriculas AS M INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                    "INNER JOIN Periodos AS P ON M.IdPeriodo = P.IdPeriodo " &
                    "WHERE M.IdMatricula = ?",
                    New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idMat}
                )
            Else
                Dim likeCrit As String = "%" & criterio & "%"
                dt = RepositorioGenerico.ConsultarTabla(
                    "SELECT M.IdMatricula, M.TotalPagar, M.Estado, P.NombrePeriodo, " &
                    "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                    "(SELECT SUM(Pg.Monto) FROM Pagos AS Pg WHERE Pg.IdMatricula = M.IdMatricula) AS TotalPagado " &
                    "FROM (Matriculas AS M INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante) " &
                    "INNER JOIN Periodos AS P ON M.IdPeriodo = P.IdPeriodo " &
                    "WHERE (E.CodigoEstudiante = ? OR E.DNI = ? OR E.ApellidoPaterno LIKE ? OR E.Nombres LIKE ?) AND M.Estado <> 'Anulada' " &
                    "ORDER BY M.IdMatricula DESC",
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = criterio},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = criterio},
                    New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = likeCrit},
                    New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = likeCrit}
                )
            End If

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No existe una matrícula para el criterio ingresado.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim fila As DataRow = dt.Rows(0)
            idMatriculaActual = Convert.ToInt32(fila("IdMatricula"))
            txtCodigoMatriculaPago.Text = idMatriculaActual.ToString()
            txtEstudiantePago.Text = $"{fila("Estudiante")} ({fila("NombrePeriodo")})"

            totalMatriculaActual = If(IsDBNull(fila("TotalPagar")), 0D, Convert.ToDecimal(fila("TotalPagar")))
            totalPagadoActual = If(IsDBNull(fila("TotalPagado")), 0D, Convert.ToDecimal(fila("TotalPagado")))
            saldoPendienteActual = Math.Max(0D, totalMatriculaActual - totalPagadoActual)

            lblSaldoPendiente.Text =
                $"Total matrícula: S/ {totalMatriculaActual:N2}   |   Pagado: S/ {totalPagadoActual:N2}   |   Saldo pendiente: S/ {saldoPendienteActual:N2}"
            lblSaldoPendiente.ForeColor = If(saldoPendienteActual > 0D, ModuleEstilos.ColorRojoEliminar, ModuleEstilos.ColorVerdeConfirmar)
            cmbEstadoPago.Text = If(saldoPendienteActual = 0D, "Pagado", If(totalPagadoActual > 0D, "Parcial", "Pendiente"))

            CargarHistorialPagos(idMatriculaActual)
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmPagos.BuscarMatricula", "No se pudo consultar la matrícula.", ex)
        End Try
    End Sub

    Private Sub btnRegistrarPago_Click(sender As Object, e As EventArgs) Handles btnRegistrarPago.Click
        If idMatriculaActual = 0 Then
            MessageBox.Show("Busque una matrícula existente antes de registrar el pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoMatriculaPago.Focus()
            Return
        End If

        Dim montoTxt As String = txtMontoPago.Text.Trim().Replace(",", ".")
        Dim monto As Decimal
        If Not Decimal.TryParse(montoTxt, NumberStyles.Any, CultureInfo.InvariantCulture, monto) OrElse monto <= 0D Then
            MessageBox.Show("Ingrese un monto válido mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtMontoPago.Focus()
            Return
        End If

        If saldoPendienteActual <= 0D Then
            MessageBox.Show("La matrícula seleccionada no tiene saldo pendiente.", "Matrícula cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If monto > saldoPendienteActual Then
            MessageBox.Show(
                $"El monto ingresado (S/ {monto:N2}) supera el saldo pendiente (S/ {saldoPendienteActual:N2}). No se permiten saldos negativos.",
                "Monto excede saldo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
            txtMontoPago.Focus()
            Return
        End If

        If cmbConceptoPago.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el concepto del pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbConceptoPago.Focus()
            Return
        End If

        If cmbMetodoPago.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el método de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbMetodoPago.Focus()
            Return
        End If

        If MessageBox.Show($"¿Desea registrar el pago por S/ {monto:N2}?", "Confirmar pago", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim idUsuarioReg As Integer = If(SesionService.IdUsuarioActual > 0, SesionService.IdUsuarioActual, 1)
            RepositorioGenerico.EjecutarComando(
                "INSERT INTO Pagos (IdMatricula, Concepto, Monto, FechaPago, MetodoPago, NumeroOperacion, IdUsuario) VALUES (?, ?, ?, ?, ?, ?, ?)",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idMatriculaActual},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = cmbConceptoPago.Text},
                New OleDbParameter("@p3", OleDbType.Currency) With {.Value = monto},
                New OleDbParameter("@p4", OleDbType.Date) With {.Value = dtpFechaPago.Value.Date},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbMetodoPago.Text},
                New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = txtNumeroOperacion.Text.Trim()},
                New OleDbParameter("@p7", OleDbType.Integer) With {.Value = idUsuarioReg}
            )

            MessageBox.Show("Pago registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            BuscarMatricula()
            txtMontoPago.Clear()
            txtNumeroOperacion.Clear()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmPagos.RegistrarPago", "No se pudo registrar el pago.", ex)
        End Try
    End Sub

    Private Sub LimpiarCampos()
        idMatriculaActual = 0
        totalMatriculaActual = 0D
        totalPagadoActual = 0D
        saldoPendienteActual = 0D
        txtCodigoMatriculaPago.Clear()
        txtEstudiantePago.Clear()
        txtMontoPago.Clear()
        txtNumeroOperacion.Clear()
        dtpFechaPago.Value = DateTime.Now
        cmbConceptoPago.SelectedIndex = 0
        cmbMetodoPago.SelectedIndex = 0
        cmbEstadoPago.SelectedIndex = 0
        lblSaldoPendiente.Text = "Total matrícula: S/ 0.00   |   Pagado: S/ 0.00   |   Saldo pendiente: S/ 0.00"
        lblSaldoPendiente.ForeColor = ModuleEstilos.ColorAzulOscuro
        txtCodigoMatriculaPago.Focus()
    End Sub

    Private Sub btnNuevoPago_Click(sender As Object, e As EventArgs) Handles btnNuevoPago.Click
        LimpiarCampos()
        CargarHistorialPagos()
    End Sub

    Private Sub btnLimpiarPago_Click(sender As Object, e As EventArgs) Handles btnLimpiarPago.Click
        LimpiarCampos()
        CargarHistorialPagos()
    End Sub

    Private Sub btnCerrarPagos_Click(sender As Object, e As EventArgs) Handles btnCerrarPagos.Click
        Me.Close()
    End Sub

End Class
