Imports System.Data.OleDb

Public Class FrmPagos
    Private idMatriculaActual As Integer = 0
    Private saldoPendienteActual As Decimal = 0D

    Private Sub FrmPagos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
                "P.Concepto, P.Monto, P.FechaPago, P.MetodoPago, P.NumeroOperacion " &
                "FROM (Pagos AS P " &
                "INNER JOIN Matriculas AS M ON P.IdMatricula = M.IdMatricula) " &
                "INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante "

            Dim dt As DataTable
            If idMatriculaFiltro > 0 Then
                dt = ModuleEstilos.ConsultarTabla(
                    sqlBase & "WHERE P.IdMatricula = ? ORDER BY P.IdPago DESC",
                    New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idMatriculaFiltro}
                )
            Else
                dt = ModuleEstilos.ConsultarTabla(sqlBase & "ORDER BY P.IdPago DESC")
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
            MessageBox.Show("Error al cargar historial de pagos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
        Dim idMat As Integer
        If Not Integer.TryParse(txtCodigoMatriculaPago.Text.Trim(), idMat) OrElse idMat <= 0 Then
            MessageBox.Show("Ingrese un código de matrícula numérico válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoMatriculaPago.Focus()
            Return
        End If

        Try
            Dim dt As DataTable = ModuleEstilos.ConsultarTabla(
                "SELECT M.IdMatricula, M.TotalPagar, " &
                "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno & ', ' & E.Nombres) AS Estudiante, " &
                "(SELECT SUM(P.Monto) FROM Pagos AS P WHERE P.IdMatricula = M.IdMatricula) AS TotalPagado " &
                "FROM Matriculas AS M INNER JOIN Estudiantes AS E ON M.IdEstudiante = E.IdEstudiante " &
                "WHERE M.IdMatricula = ?",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idMat}
            )

            If dt.Rows.Count = 0 Then
                MessageBox.Show("No existe una matrícula con el código ingresado.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim fila As DataRow = dt.Rows(0)
            idMatriculaActual = idMat
            txtEstudiantePago.Text = fila("Estudiante").ToString()

            Dim totalPagar As Decimal = If(IsDBNull(fila("TotalPagar")), 0D, Convert.ToDecimal(fila("TotalPagar")))
            Dim totalPagado As Decimal = If(IsDBNull(fila("TotalPagado")), 0D, Convert.ToDecimal(fila("TotalPagado")))
            saldoPendienteActual = Math.Max(0D, totalPagar - totalPagado)

            lblSaldoPendiente.Text = "Saldo pendiente de matrícula: S/ " & saldoPendienteActual.ToString("N2")
            lblSaldoPendiente.ForeColor = If(saldoPendienteActual > 0D, ModuleEstilos.ColorRojoEliminar, ModuleEstilos.ColorVerdeConfirmar)
            cmbEstadoPago.Text = If(saldoPendienteActual = 0D, "Pagado", "Parcial")

            CargarHistorialPagos(idMatriculaActual)
        Catch ex As Exception
            MessageBox.Show("Error al buscar matrícula: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRegistrarPago_Click(sender As Object, e As EventArgs) Handles btnRegistrarPago.Click
        If idMatriculaActual = 0 Then
            MessageBox.Show("Busque una matrícula existente antes de registrar el pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoMatriculaPago.Focus()
            Return
        End If

        Dim monto As Decimal
        If Not Decimal.TryParse(txtMontoPago.Text.Trim(), monto) OrElse monto <= 0D Then
            MessageBox.Show("Ingrese un monto válido mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

        If MessageBox.Show("¿Desea registrar el pago por S/ " & monto.ToString("N2") & "?", "Confirmar pago", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim idUsuarioReg As Integer = If(ModuleSesion.IdUsuarioActual > 0, ModuleSesion.IdUsuarioActual, 1)
            ModuleEstilos.EjecutarComando(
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
            MessageBox.Show("Error al registrar el pago: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LimpiarCampos()
        idMatriculaActual = 0
        saldoPendienteActual = 0D
        txtCodigoMatriculaPago.Clear()
        txtEstudiantePago.Clear()
        txtMontoPago.Clear()
        txtNumeroOperacion.Clear()
        dtpFechaPago.Value = DateTime.Now
        cmbConceptoPago.SelectedIndex = 0
        cmbMetodoPago.SelectedIndex = 0
        cmbEstadoPago.SelectedIndex = 0
        lblSaldoPendiente.Text = "Saldo pendiente de matrícula: S/ 0.00"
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
