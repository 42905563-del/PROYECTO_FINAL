Imports System.Data.OleDb

Public Class FrmAsistenciaPersonal

    Private listaPersonal As List(Of PersonalApoyo) = New List(Of PersonalApoyo)()
    Private cargando As Boolean = False
    Private idAsistenciaSeleccionada As Integer = 0

    Private Sub FrmAsistenciaPersonal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ConfigurarControles()
            CargarEstados()
            CargarPersonal()
            CargarFiltroAreas()
            CargarHistorial()
        Catch ex As Exception
            MessageBox.Show("Error al cargar el módulo de personal de apoyo:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConfigurarControles()
        dgvAsistenciaPersonal.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAsistenciaPersonal.MultiSelect = False
        dgvAsistenciaPersonal.ReadOnly = True
        dgvAsistenciaPersonal.AllowUserToAddRows = False
        dgvAsistenciaPersonal.AllowUserToDeleteRows = False
        dgvAsistenciaPersonal.AutoGenerateColumns = True
        dgvAsistenciaPersonal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAsistenciaPersonal.ColumnHeadersHeight = 34

        dtpFechaPersonal.Value = DateTime.Today
        dtpHoraEntrada.Value = DateTime.Now
        dtpHoraSalida.Value = DateTime.Now
        dtpHoraSalida.Checked = False
    End Sub

    Private Sub CargarEstados()
        cmbEstadoAsistenciaPersonal.Items.Clear()
        cmbEstadoAsistenciaPersonal.Items.AddRange(New Object() {"Presente", "Tardanza", "Falta", "Permiso"})
        cmbEstadoAsistenciaPersonal.SelectedIndex = 0
    End Sub

    Private Sub CargarPersonal()
        cargando = True
        Try
            listaPersonal = PersonalApoyo.ObtenerActivos()
            cmbPersonalApoyo.DataSource = Nothing
            cmbPersonalApoyo.DisplayMember = "NombreCompleto"
            cmbPersonalApoyo.ValueMember = "IdPersonal"
            cmbPersonalApoyo.DataSource = listaPersonal

            If listaPersonal.Count > 0 Then
                cmbPersonalApoyo.SelectedIndex = 0
                MostrarDatosPersonalSeleccionado()
            Else
                cmbPersonalApoyo.SelectedIndex = -1
                txtDniPersonal.Clear()
                txtAreaPersonal.Clear()
                txtCargoPersonal.Clear()
            End If
        Finally
            cargando = False
        End Try
    End Sub

    Private Sub CargarFiltroAreas()
        cargando = True
        Try
            cmbFiltroAreaPersonal.Items.Clear()
            cmbFiltroAreaPersonal.Items.Add("Todas")
            For Each area As String In PersonalApoyo.ObtenerAreas()
                cmbFiltroAreaPersonal.Items.Add(area)
            Next
            cmbFiltroAreaPersonal.SelectedIndex = 0
        Finally
            cargando = False
        End Try
    End Sub

    Private Sub MostrarDatosPersonalSeleccionado()
        Dim persona As PersonalApoyo = TryCast(cmbPersonalApoyo.SelectedItem, PersonalApoyo)
        If persona Is Nothing Then
            txtDniPersonal.Clear()
            txtAreaPersonal.Clear()
            txtCargoPersonal.Clear()
            Return
        End If

        txtDniPersonal.Text = persona.DNI
        txtAreaPersonal.Text = persona.Area
        txtCargoPersonal.Text = persona.Cargo
    End Sub

    Private Sub cmbPersonalApoyo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPersonalApoyo.SelectedIndexChanged
        If cargando Then Return
        MostrarDatosPersonalSeleccionado()
    End Sub

    Private Sub CargarHistorial()
        Try
            Dim sql As String =
                "SELECT a.IdAsistenciaPersonal, a.IdPersonal, p.DNI, " &
                "p.Apellidos & ', ' & p.Nombres AS Personal, p.Cargo, p.Area, " &
                "a.Fecha, a.HoraEntrada, a.HoraSalida, a.EstadoAsistencia, a.Observacion " &
                "FROM AsistenciaPersonalApoyo a " &
                "INNER JOIN PersonalApoyo p ON a.IdPersonal = p.IdPersonal " &
                "WHERE 1=1 "

            Dim condiciones As New List(Of String)()
            Dim parametros As New List(Of OleDbParameter)()

            Dim texto As String = txtBuscarPersonal.Text.Trim()
            If Not String.IsNullOrWhiteSpace(texto) Then
                condiciones.Add("(p.DNI LIKE ? OR p.Nombres LIKE ? OR p.Apellidos LIKE ? OR p.Cargo LIKE ? OR p.Area LIKE ?)")
                Dim criterio As String = "%" & texto & "%"
                For i As Integer = 1 To 5
                    parametros.Add(New OleDbParameter("@b" & i.ToString(), OleDbType.VarWChar) With {.Value = criterio})
                Next
            End If

            If cmbFiltroAreaPersonal.SelectedIndex > 0 Then
                condiciones.Add("p.Area = ?")
                parametros.Add(New OleDbParameter("@area", OleDbType.VarWChar) With {.Value = cmbFiltroAreaPersonal.Text})
            End If

            If chkFiltrarFechaPersonal.Checked Then
                Dim fecha As Date = dtpFechaPersonal.Value.Date
                condiciones.Add("(a.Fecha >= ? AND a.Fecha < ?)")
                parametros.Add(New OleDbParameter("@f1", OleDbType.Date) With {.Value = fecha})
                parametros.Add(New OleDbParameter("@f2", OleDbType.Date) With {.Value = fecha.AddDays(1)})
            End If

            If condiciones.Count > 0 Then
                sql &= "AND " & String.Join(" AND ", condiciones) & " "
            End If

            sql &= "ORDER BY a.Fecha DESC, a.IdAsistenciaPersonal DESC"

            Dim tabla As New DataTable()
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(sql, conexion)
                    For Each p As OleDbParameter In parametros
                        comando.Parameters.Add(p)
                    Next
                    Using adaptador As New OleDbDataAdapter(comando)
                        adaptador.Fill(tabla)
                    End Using
                End Using
            End Using

            dgvAsistenciaPersonal.DataSource = tabla
            FormatearGrid()
            lblTotalAsistenciaPersonal.Text = "Total de registros: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al cargar el historial del personal:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatearGrid()
        If dgvAsistenciaPersonal.Columns.Contains("IdAsistenciaPersonal") Then dgvAsistenciaPersonal.Columns("IdAsistenciaPersonal").Visible = False
        If dgvAsistenciaPersonal.Columns.Contains("IdPersonal") Then dgvAsistenciaPersonal.Columns("IdPersonal").Visible = False
        If dgvAsistenciaPersonal.Columns.Contains("DNI") Then dgvAsistenciaPersonal.Columns("DNI").HeaderText = "DNI"
        If dgvAsistenciaPersonal.Columns.Contains("Personal") Then dgvAsistenciaPersonal.Columns("Personal").HeaderText = "Personal"
        If dgvAsistenciaPersonal.Columns.Contains("Cargo") Then dgvAsistenciaPersonal.Columns("Cargo").HeaderText = "Cargo"
        If dgvAsistenciaPersonal.Columns.Contains("Area") Then dgvAsistenciaPersonal.Columns("Area").HeaderText = "Área"
        If dgvAsistenciaPersonal.Columns.Contains("Fecha") Then
            dgvAsistenciaPersonal.Columns("Fecha").HeaderText = "Fecha"
            dgvAsistenciaPersonal.Columns("Fecha").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
        If dgvAsistenciaPersonal.Columns.Contains("HoraEntrada") Then
            dgvAsistenciaPersonal.Columns("HoraEntrada").HeaderText = "Entrada"
            dgvAsistenciaPersonal.Columns("HoraEntrada").DefaultCellStyle.Format = "HH:mm"
        End If
        If dgvAsistenciaPersonal.Columns.Contains("HoraSalida") Then
            dgvAsistenciaPersonal.Columns("HoraSalida").HeaderText = "Salida"
            dgvAsistenciaPersonal.Columns("HoraSalida").DefaultCellStyle.Format = "HH:mm"
        End If
        If dgvAsistenciaPersonal.Columns.Contains("EstadoAsistencia") Then dgvAsistenciaPersonal.Columns("EstadoAsistencia").HeaderText = "Estado"
        If dgvAsistenciaPersonal.Columns.Contains("Observacion") Then dgvAsistenciaPersonal.Columns("Observacion").HeaderText = "Observación"
    End Sub

    Private Function ValidarSeleccionPersonal() As Boolean
        If cmbPersonalApoyo.SelectedIndex = -1 OrElse cmbPersonalApoyo.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione un integrante del personal de apoyo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbEstadoAsistenciaPersonal.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el estado de asistencia.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    Private Function ObtenerIdAsistenciaPorFecha(idPersonal As Integer, fecha As Date) As Integer
        Dim consulta As String =
            "SELECT TOP 1 IdAsistenciaPersonal FROM AsistenciaPersonalApoyo " &
            "WHERE IdPersonal = ? AND Fecha >= ? AND Fecha < ?"

        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Using comando As New OleDbCommand(consulta, conexion)
                comando.Parameters.Add("@p1", OleDbType.Integer).Value = idPersonal
                comando.Parameters.Add("@p2", OleDbType.Date).Value = fecha.Date
                comando.Parameters.Add("@p3", OleDbType.Date).Value = fecha.Date.AddDays(1)
                conexion.Open()
                Dim res As Object = comando.ExecuteScalar()
                If res IsNot Nothing AndAlso res IsNot DBNull.Value Then
                    Return Convert.ToInt32(res)
                End If
            End Using
        End Using
        Return 0
    End Function

    Private Sub btnRegistrarEntrada_Click(sender As Object, e As EventArgs) Handles btnRegistrarEntrada.Click
        If Not ValidarSeleccionPersonal() Then Return

        Try
            Dim idPersonal As Integer = Convert.ToInt32(cmbPersonalApoyo.SelectedValue)
            Dim fecha As Date = dtpFechaPersonal.Value.Date
            Dim existente As Integer = ObtenerIdAsistenciaPorFecha(idPersonal, fecha)
            If existente > 0 Then
                MessageBox.Show("El personal seleccionado ya tiene una entrada registrada para esta fecha.", "Entrada ya registrada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim ahora As DateTime = DateTime.Now
            dtpHoraEntrada.Value = ahora
            dtpHoraSalida.Checked = False

            Dim consulta As String =
                "INSERT INTO AsistenciaPersonalApoyo " &
                "(IdPersonal, Fecha, HoraEntrada, HoraSalida, EstadoAsistencia, Observacion, IdUsuarioRegistro) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?)"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.Integer).Value = idPersonal
                    comando.Parameters.Add("@p2", OleDbType.Date).Value = fecha
                    comando.Parameters.Add("@p3", OleDbType.Date).Value = ahora
                    comando.Parameters.Add("@p4", OleDbType.Date).Value = DBNull.Value
                    comando.Parameters.Add("@p5", OleDbType.VarWChar).Value = cmbEstadoAsistenciaPersonal.Text
                    comando.Parameters.Add("@p6", OleDbType.VarWChar).Value = txtObservacionPersonal.Text.Trim()
                    If ModuleSesion.IdUsuarioActual > 0 Then
                        comando.Parameters.Add("@p7", OleDbType.Integer).Value = ModuleSesion.IdUsuarioActual
                    Else
                        comando.Parameters.Add("@p7", OleDbType.Integer).Value = DBNull.Value
                    End If

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Entrada registrada correctamente a las " & ahora.ToString("HH:mm") & ".", "Entrada registrada", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarHistorial()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("No se pudo registrar la entrada:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRegistrarSalida_Click(sender As Object, e As EventArgs) Handles btnRegistrarSalida.Click
        If Not ValidarSeleccionPersonal() Then Return

        Try
            Dim idObjetivo As Integer = idAsistenciaSeleccionada
            If idObjetivo = 0 Then
                idObjetivo = ObtenerIdAsistenciaPorFecha(Convert.ToInt32(cmbPersonalApoyo.SelectedValue), dtpFechaPersonal.Value.Date)
            End If

            If idObjetivo = 0 Then
                MessageBox.Show("No se encontró un registro de entrada para esta fecha. Registre la entrada primero.", "Sin registro de entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim ahora As DateTime = DateTime.Now
            dtpHoraSalida.Value = ahora
            dtpHoraSalida.Checked = True

            Dim consulta As String =
                "UPDATE AsistenciaPersonalApoyo SET HoraSalida = ?, Observacion = ? WHERE IdAsistenciaPersonal = ?"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.Date).Value = ahora
                    comando.Parameters.Add("@p2", OleDbType.VarWChar).Value = txtObservacionPersonal.Text.Trim()
                    comando.Parameters.Add("@p3", OleDbType.Integer).Value = idObjetivo
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Salida registrada correctamente a las " & ahora.ToString("HH:mm") & ".", "Salida registrada", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarHistorial()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("No se pudo registrar la salida:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuardarAsistenciaPersonal_Click(sender As Object, e As EventArgs) Handles btnGuardarAsistenciaPersonal.Click
        If Not ValidarSeleccionPersonal() Then Return

        Try
            Dim idPersonal As Integer = Convert.ToInt32(cmbPersonalApoyo.SelectedValue)
            Dim fecha As Date = dtpFechaPersonal.Value.Date

            If ObtenerIdAsistenciaPorFecha(idPersonal, fecha) > 0 Then
                MessageBox.Show("Ya existe un registro de asistencia para este personal en la fecha indicada. Utilice 'Modificar'.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim horaEntrada As DateTime = fecha.Add(dtpHoraEntrada.Value.TimeOfDay)
            Dim consulta As String =
                "INSERT INTO AsistenciaPersonalApoyo " &
                "(IdPersonal, Fecha, HoraEntrada, HoraSalida, EstadoAsistencia, Observacion, IdUsuarioRegistro) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?)"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.Integer).Value = idPersonal
                    comando.Parameters.Add("@p2", OleDbType.Date).Value = fecha
                    comando.Parameters.Add("@p3", OleDbType.Date).Value = horaEntrada
                    If dtpHoraSalida.Checked Then
                        comando.Parameters.Add("@p4", OleDbType.Date).Value = fecha.Add(dtpHoraSalida.Value.TimeOfDay)
                    Else
                        comando.Parameters.Add("@p4", OleDbType.Date).Value = DBNull.Value
                    End If
                    comando.Parameters.Add("@p5", OleDbType.VarWChar).Value = cmbEstadoAsistenciaPersonal.Text
                    comando.Parameters.Add("@p6", OleDbType.VarWChar).Value = txtObservacionPersonal.Text.Trim()
                    If ModuleSesion.IdUsuarioActual > 0 Then
                        comando.Parameters.Add("@p7", OleDbType.Integer).Value = ModuleSesion.IdUsuarioActual
                    Else
                        comando.Parameters.Add("@p7", OleDbType.Integer).Value = DBNull.Value
                    End If

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Asistencia de personal guardada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarHistorial()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el registro:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarAsistenciaPersonal_Click(sender As Object, e As EventArgs) Handles btnModificarAsistenciaPersonal.Click
        If idAsistenciaSeleccionada = 0 Then
            MessageBox.Show("Seleccione un registro de la tabla para modificar.", "Modificar asistencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidarSeleccionPersonal() Then Return

        Try
            Dim idPersonal As Integer = Convert.ToInt32(cmbPersonalApoyo.SelectedValue)
            Dim fecha As Date = dtpFechaPersonal.Value.Date
            Dim horaEntrada As DateTime = fecha.Add(dtpHoraEntrada.Value.TimeOfDay)

            Dim consulta As String =
                "UPDATE AsistenciaPersonalApoyo SET " &
                "IdPersonal = ?, Fecha = ?, HoraEntrada = ?, HoraSalida = ?, " &
                "EstadoAsistencia = ?, Observacion = ?, IdUsuarioRegistro = ? " &
                "WHERE IdAsistenciaPersonal = ?"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.Integer).Value = idPersonal
                    comando.Parameters.Add("@p2", OleDbType.Date).Value = fecha
                    comando.Parameters.Add("@p3", OleDbType.Date).Value = horaEntrada
                    If dtpHoraSalida.Checked Then
                        comando.Parameters.Add("@p4", OleDbType.Date).Value = fecha.Add(dtpHoraSalida.Value.TimeOfDay)
                    Else
                        comando.Parameters.Add("@p4", OleDbType.Date).Value = DBNull.Value
                    End If
                    comando.Parameters.Add("@p5", OleDbType.VarWChar).Value = cmbEstadoAsistenciaPersonal.Text
                    comando.Parameters.Add("@p6", OleDbType.VarWChar).Value = txtObservacionPersonal.Text.Trim()
                    If ModuleSesion.IdUsuarioActual > 0 Then
                        comando.Parameters.Add("@p7", OleDbType.Integer).Value = ModuleSesion.IdUsuarioActual
                    Else
                        comando.Parameters.Add("@p7", OleDbType.Integer).Value = DBNull.Value
                    End If
                    comando.Parameters.Add("@p8", OleDbType.Integer).Value = idAsistenciaSeleccionada

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Registro modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarHistorial()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el registro:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarAsistenciaPersonal_Click(sender As Object, e As EventArgs) Handles btnEliminarAsistenciaPersonal.Click
        If idAsistenciaSeleccionada = 0 Then
            MessageBox.Show("Seleccione un registro de la tabla para eliminar.", "Eliminar asistencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Está seguro de que desea eliminar el registro seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim consulta As String = "DELETE FROM AsistenciaPersonalApoyo WHERE IdAsistenciaPersonal = ?"
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.Integer).Value = idAsistenciaSeleccionada
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Registro eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarHistorial()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar el registro:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvAsistenciaPersonal_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAsistenciaPersonal.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvAsistenciaPersonal.Rows(e.RowIndex)
            idAsistenciaSeleccionada = Convert.ToInt32(fila.Cells("IdAsistenciaPersonal").Value)

            cmbPersonalApoyo.SelectedValue = Convert.ToInt32(fila.Cells("IdPersonal").Value)
            MostrarDatosPersonalSeleccionado()

            If Not IsDBNull(fila.Cells("Fecha").Value) Then
                dtpFechaPersonal.Value = Convert.ToDateTime(fila.Cells("Fecha").Value)
            End If

            If Not IsDBNull(fila.Cells("HoraEntrada").Value) Then
                dtpHoraEntrada.Value = Convert.ToDateTime(fila.Cells("HoraEntrada").Value)
            End If

            If Not IsDBNull(fila.Cells("HoraSalida").Value) Then
                dtpHoraSalida.Checked = True
                dtpHoraSalida.Value = Convert.ToDateTime(fila.Cells("HoraSalida").Value)
            Else
                dtpHoraSalida.Checked = False
            End If

            cmbEstadoAsistenciaPersonal.Text = fila.Cells("EstadoAsistencia").Value.ToString()
            txtObservacionPersonal.Text = If(IsDBNull(fila.Cells("Observacion").Value), "", fila.Cells("Observacion").Value.ToString())
        Catch ex As Exception
            MessageBox.Show("No se pudo seleccionar el registro:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarPersonal_Click(sender As Object, e As EventArgs) Handles btnBuscarPersonal.Click
        CargarHistorial()
    End Sub

    Private Sub txtBuscarPersonal_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarPersonal.TextChanged
        If cargando Then Return
        CargarHistorial()
    End Sub

    Private Sub cmbFiltroAreaPersonal_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFiltroAreaPersonal.SelectedIndexChanged
        If cargando Then Return
        CargarHistorial()
    End Sub

    Private Sub chkFiltrarFechaPersonal_CheckedChanged(sender As Object, e As EventArgs) Handles chkFiltrarFechaPersonal.CheckedChanged
        If cargando Then Return
        CargarHistorial()
    End Sub

    Private Sub dtpFechaPersonal_ValueChanged(sender As Object, e As EventArgs) Handles dtpFechaPersonal.ValueChanged
        If cargando OrElse Not chkFiltrarFechaPersonal.Checked Then Return
        CargarHistorial()
    End Sub

    Private Sub LimpiarCampos()
        idAsistenciaSeleccionada = 0
        dtpHoraEntrada.Value = DateTime.Now
        dtpHoraSalida.Value = DateTime.Now
        dtpHoraSalida.Checked = False
        If cmbEstadoAsistenciaPersonal.Items.Count > 0 Then cmbEstadoAsistenciaPersonal.SelectedIndex = 0
        txtObservacionPersonal.Clear()
    End Sub

    Private Sub btnLimpiarAsistenciaPersonal_Click(sender As Object, e As EventArgs) Handles btnLimpiarAsistenciaPersonal.Click
        cargando = True
        Try
            txtBuscarPersonal.Clear()
            If cmbFiltroAreaPersonal.Items.Count > 0 Then cmbFiltroAreaPersonal.SelectedIndex = 0
            chkFiltrarFechaPersonal.Checked = False
            dtpFechaPersonal.Value = DateTime.Today
        Finally
            cargando = False
        End Try
        LimpiarCampos()
        CargarHistorial()
    End Sub

    Private Sub btnCerrarAsistenciaPersonal_Click(sender As Object, e As EventArgs) Handles btnCerrarAsistenciaPersonal.Click
        Me.Close()
    End Sub

End Class
