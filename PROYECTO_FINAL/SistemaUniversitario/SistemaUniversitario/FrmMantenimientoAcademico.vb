Imports System.ComponentModel
Imports System.Data.OleDb

Public Class FrmMantenimientoAcademico

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property PestanaInicial As Integer = 0

    Private idCarreraSeleccionada As Integer = 0
    Private idCursoSeleccionado As Integer = 0
    Private idPeriodoSeleccionado As Integer = 0
    Private idAulaSeleccionada As Integer = 0

    Private Sub FrmMantenimientoAcademico_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            AsegurarControlesVisibles()

            ConfigurarCarreras()
            CargarCarreras()
            PrepararNuevaCarrera()

            ConfigurarCursos()
            CargarCarrerasEnComboCurso()
            CargarCursos()
            PrepararNuevoCurso()

            ConfigurarPeriodos()
            CargarPeriodos()
            PrepararNuevoPeriodo()

            ConfigurarAulas()
            CargarAulas()
            PrepararNuevaAula()

            If PestanaInicial >= 0 AndAlso PestanaInicial < TabControl1.TabPages.Count Then
                TabControl1.SelectedIndex = PestanaInicial
            End If
        Catch ex As Exception
            MessageBox.Show(
                "Error al inicializar el mantenimiento académico:" & Environment.NewLine & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub

    Private Sub AsegurarControlesVisibles()
        TabControl1.Visible = True
        TabControl1.Enabled = True
        btnCerrarAcademico.Visible = True
        btnCerrarAcademico.Enabled = True

        For Each page As TabPage In TabControl1.TabPages
            page.Visible = True
            page.Enabled = True
            For Each ctrl As Control In page.Controls
                ctrl.Visible = True
                ctrl.Enabled = True
                If TypeOf ctrl Is Guna.UI2.WinForms.Guna2TextBox OrElse
                   TypeOf ctrl Is Guna.UI2.WinForms.Guna2ComboBox OrElse
                   TypeOf ctrl Is Guna.UI2.WinForms.Guna2NumericUpDown OrElse
                   TypeOf ctrl Is DateTimePicker Then
                    ctrl.BringToFront()
                End If
            Next
        Next
    End Sub

    Private Sub ConfigurarGrid(dgv As DataGridView)
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.ReadOnly = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AutoGenerateColumns = True
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.ColumnHeadersHeight = 34
        dgv.ColumnHeadersVisible = True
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

    Private Function ExisteDuplicado(tabla As String, columna As String, valor As String, columnaId As String, idExcluir As Integer) As Boolean
        Dim consulta As String =
            $"SELECT COUNT(*) FROM [{tabla}] WHERE UCase(Trim([{columna}])) = UCase(?) AND [{columnaId}] <> ?"
        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Using comando As New OleDbCommand(consulta, conexion)
                comando.Parameters.AddWithValue("@p1", valor.Trim())
                comando.Parameters.AddWithValue("@p2", idExcluir)
                conexion.Open()
                Return Convert.ToInt32(comando.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

#Region "1. Carreras"

    Private Sub ConfigurarCarreras()
        ConfigurarGrid(dgvCarreras)

        cmbModalidad.Items.Clear()
        cmbModalidad.Items.AddRange(New Object() {"Presencial", "Semipresencial", "Virtual"})

        cmbTurno.Items.Clear()
        cmbTurno.Items.AddRange(New Object() {"Mañana", "Tarde", "Noche"})

        cmbEstadoCarrera.Items.Clear()
        cmbEstadoCarrera.Items.AddRange(New Object() {"Activo", "Inactivo"})
    End Sub

    Private Sub CargarCarreras(Optional filtro As String = "")
        Try
            Dim tabla As DataTable
            If String.IsNullOrWhiteSpace(filtro) Then
                Dim consulta As String =
                    "SELECT IdCarrera, CodigoCarrera, NombreCarrera, DuracionCiclos, Modalidad, Turno, Estado " &
                    "FROM Carreras ORDER BY IdCarrera DESC"
                tabla = EjecutarConsultaTabla(consulta)
            Else
                Dim consulta As String =
                    "SELECT IdCarrera, CodigoCarrera, NombreCarrera, DuracionCiclos, Modalidad, Turno, Estado " &
                    "FROM Carreras " &
                    "WHERE CodigoCarrera LIKE ? OR NombreCarrera LIKE ? OR Modalidad LIKE ? OR Turno LIKE ? " &
                    "ORDER BY IdCarrera DESC"
                Dim criterio As String = "%" & filtro.Trim() & "%"
                tabla = EjecutarConsultaTabla(consulta, criterio, criterio, criterio, criterio)
            End If

            dgvCarreras.DataSource = tabla
            FormatearGridCarreras()
            lblTotalCarreras.Text = "Total de carreras: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al cargar carreras:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatearGridCarreras()
        If dgvCarreras.Columns.Contains("IdCarrera") Then dgvCarreras.Columns("IdCarrera").Visible = False
        If dgvCarreras.Columns.Contains("CodigoCarrera") Then dgvCarreras.Columns("CodigoCarrera").HeaderText = "Código"
        If dgvCarreras.Columns.Contains("NombreCarrera") Then dgvCarreras.Columns("NombreCarrera").HeaderText = "Carrera"
        If dgvCarreras.Columns.Contains("DuracionCiclos") Then dgvCarreras.Columns("DuracionCiclos").HeaderText = "Duración (ciclos)"
        If dgvCarreras.Columns.Contains("Modalidad") Then dgvCarreras.Columns("Modalidad").HeaderText = "Modalidad"
        If dgvCarreras.Columns.Contains("Turno") Then dgvCarreras.Columns("Turno").HeaderText = "Turno"
        If dgvCarreras.Columns.Contains("Estado") Then dgvCarreras.Columns("Estado").HeaderText = "Estado"
    End Sub

    Private Sub PrepararNuevaCarrera()
        idCarreraSeleccionada = 0
        txtCodigoCarrera.Clear()
        txtNombreCarrera.Clear()
        nudDuracionCarrera.Value = 6
        cmbModalidad.SelectedIndex = 0
        cmbTurno.SelectedIndex = 0
        cmbEstadoCarrera.SelectedIndex = 0
        txtCodigoCarrera.Focus()
    End Sub

    Private Function ValidarCarrera(idExcluir As Integer) As Boolean
        If String.IsNullOrWhiteSpace(txtCodigoCarrera.Text) Then
            MessageBox.Show("Ingrese el código de la carrera.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoCarrera.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtNombreCarrera.Text) Then
            MessageBox.Show("Ingrese el nombre de la carrera.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombreCarrera.Focus()
            Return False
        End If

        If nudDuracionCarrera.Value <= 0 Then
            MessageBox.Show("La duración de la carrera debe ser mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nudDuracionCarrera.Focus()
            Return False
        End If

        If cmbModalidad.SelectedIndex = -1 OrElse cmbTurno.SelectedIndex = -1 OrElse cmbEstadoCarrera.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione modalidad, turno y estado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If ExisteDuplicado("Carreras", "CodigoCarrera", txtCodigoCarrera.Text, "IdCarrera", idExcluir) Then
            MessageBox.Show("Ya existe una carrera registrada con ese código.", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoCarrera.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnNuevaCarrera_Click(sender As Object, e As EventArgs) Handles btnNuevaCarrera.Click
        PrepararNuevaCarrera()
    End Sub

    Private Sub btnLimpiarCarrera_Click(sender As Object, e As EventArgs) Handles btnLimpiarCarrera.Click
        txtBuscarCarrera.Clear()
        PrepararNuevaCarrera()
        CargarCarreras()
    End Sub

    Private Sub btnGuardarCarrera_Click(sender As Object, e As EventArgs) Handles btnGuardarCarrera.Click
        Try
            If Not ValidarCarrera(0) Then Return

            Dim consulta As String =
                "INSERT INTO Carreras (CodigoCarrera, NombreCarrera, DuracionCiclos, Modalidad, Turno, Estado) " &
                "VALUES (?, ?, ?, ?, ?, ?)"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", txtCodigoCarrera.Text.Trim())
                    comando.Parameters.AddWithValue("@p2", txtNombreCarrera.Text.Trim())
                    comando.Parameters.AddWithValue("@p3", Convert.ToInt32(nudDuracionCarrera.Value))
                    comando.Parameters.AddWithValue("@p4", cmbModalidad.Text)
                    comando.Parameters.AddWithValue("@p5", cmbTurno.Text)
                    comando.Parameters.AddWithValue("@p6", cmbEstadoCarrera.Text)

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Carrera registrada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCarreras()
            CargarCarrerasEnComboCurso()
            PrepararNuevaCarrera()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar la carrera:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarCarrera_Click(sender As Object, e As EventArgs) Handles btnModificarCarrera.Click
        If idCarreraSeleccionada = 0 Then
            MessageBox.Show("Seleccione una carrera de la lista para modificar.", "Modificar carrera", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If Not ValidarCarrera(idCarreraSeleccionada) Then Return

            Dim consulta As String =
                "UPDATE Carreras SET CodigoCarrera = ?, NombreCarrera = ?, DuracionCiclos = ?, Modalidad = ?, Turno = ?, Estado = ? " &
                "WHERE IdCarrera = ?"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", txtCodigoCarrera.Text.Trim())
                    comando.Parameters.AddWithValue("@p2", txtNombreCarrera.Text.Trim())
                    comando.Parameters.AddWithValue("@p3", Convert.ToInt32(nudDuracionCarrera.Value))
                    comando.Parameters.AddWithValue("@p4", cmbModalidad.Text)
                    comando.Parameters.AddWithValue("@p5", cmbTurno.Text)
                    comando.Parameters.AddWithValue("@p6", cmbEstadoCarrera.Text)
                    comando.Parameters.AddWithValue("@p7", idCarreraSeleccionada)

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Carrera modificada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCarreras()
            CargarCarrerasEnComboCurso()
            CargarCursos()
            PrepararNuevaCarrera()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar la carrera:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarCarrera_Click(sender As Object, e As EventArgs) Handles btnEliminarCarrera.Click
        If idCarreraSeleccionada = 0 Then
            MessageBox.Show("Seleccione una carrera de la lista para eliminar.", "Eliminar carrera", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Está seguro de que desea eliminar la carrera seleccionada?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim consulta As String = "DELETE FROM Carreras WHERE IdCarrera = ?"
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", idCarreraSeleccionada)
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Carrera eliminada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCarreras()
            CargarCarrerasEnComboCurso()
            PrepararNuevaCarrera()
        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar la carrera porque tiene cursos o estudiantes asociados.", "Restricción de integridad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar la carrera:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarCarrera_Click(sender As Object, e As EventArgs) Handles btnBuscarCarrera.Click
        CargarCarreras(txtBuscarCarrera.Text)
    End Sub

    Private Sub txtBuscarCarrera_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarCarrera.TextChanged
        CargarCarreras(txtBuscarCarrera.Text)
    End Sub

    Private Sub dgvCarreras_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCarreras.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvCarreras.Rows(e.RowIndex)
            idCarreraSeleccionada = Convert.ToInt32(fila.Cells("IdCarrera").Value)
            txtCodigoCarrera.Text = fila.Cells("CodigoCarrera").Value.ToString()
            txtNombreCarrera.Text = fila.Cells("NombreCarrera").Value.ToString()

            Dim duracion As Decimal = 1
            If Decimal.TryParse(fila.Cells("DuracionCiclos").Value.ToString(), duracion) Then
                nudDuracionCarrera.Value = Math.Max(nudDuracionCarrera.Minimum, Math.Min(nudDuracionCarrera.Maximum, duracion))
            End If

            cmbModalidad.Text = fila.Cells("Modalidad").Value.ToString()
            cmbTurno.Text = fila.Cells("Turno").Value.ToString()
            cmbEstadoCarrera.Text = fila.Cells("Estado").Value.ToString()
        Catch ex As Exception
            MessageBox.Show("No se pudo cargar la carrera seleccionada:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "2. Cursos"

    Private Sub ConfigurarCursos()
        ConfigurarGrid(dgvCursos)

        cmbTipoCurso.Items.Clear()
        cmbTipoCurso.Items.AddRange(New Object() {"Obligatorio", "Electivo"})

        cmbEstadoCurso.Items.Clear()
        cmbEstadoCurso.Items.AddRange(New Object() {"Activo", "Inactivo"})
    End Sub

    Private Sub CargarCarrerasEnComboCurso()
        Try
            Dim tabla As DataTable = EjecutarConsultaTabla("SELECT IdCarrera, NombreCarrera FROM Carreras ORDER BY NombreCarrera")
            cmbCarreraCurso.DataSource = Nothing
            cmbCarreraCurso.DisplayMember = "NombreCarrera"
            cmbCarreraCurso.ValueMember = "IdCarrera"
            cmbCarreraCurso.DataSource = tabla
            If tabla.Rows.Count > 0 Then
                cmbCarreraCurso.SelectedIndex = 0
            Else
                cmbCarreraCurso.SelectedIndex = -1
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar carreras para cursos:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarCursos(Optional filtro As String = "")
        Try
            Dim tabla As DataTable
            If String.IsNullOrWhiteSpace(filtro) Then
                Dim consulta As String =
                    "SELECT c.IdCurso, c.CodigoCurso, c.NombreCurso, c.IdCarrera, ca.NombreCarrera AS Carrera, " &
                    "c.Ciclo, c.Creditos, c.HorasSemanales, c.TipoCurso, c.Estado " &
                    "FROM Cursos c INNER JOIN Carreras ca ON c.IdCarrera = ca.IdCarrera " &
                    "ORDER BY c.IdCurso DESC"
                tabla = EjecutarConsultaTabla(consulta)
            Else
                Dim consulta As String =
                    "SELECT c.IdCurso, c.CodigoCurso, c.NombreCurso, c.IdCarrera, ca.NombreCarrera AS Carrera, " &
                    "c.Ciclo, c.Creditos, c.HorasSemanales, c.TipoCurso, c.Estado " &
                    "FROM Cursos c INNER JOIN Carreras ca ON c.IdCarrera = ca.IdCarrera " &
                    "WHERE c.CodigoCurso LIKE ? OR c.NombreCurso LIKE ? OR ca.NombreCarrera LIKE ? " &
                    "ORDER BY c.IdCurso DESC"
                Dim criterio As String = "%" & filtro.Trim() & "%"
                tabla = EjecutarConsultaTabla(consulta, criterio, criterio, criterio)
            End If

            dgvCursos.DataSource = tabla
            FormatearGridCursos()
            lblTotalCursos.Text = "Total de cursos: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al cargar cursos:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatearGridCursos()
        If dgvCursos.Columns.Contains("IdCurso") Then dgvCursos.Columns("IdCurso").Visible = False
        If dgvCursos.Columns.Contains("IdCarrera") Then dgvCursos.Columns("IdCarrera").Visible = False
        If dgvCursos.Columns.Contains("CodigoCurso") Then dgvCursos.Columns("CodigoCurso").HeaderText = "Código"
        If dgvCursos.Columns.Contains("NombreCurso") Then dgvCursos.Columns("NombreCurso").HeaderText = "Curso"
        If dgvCursos.Columns.Contains("Carrera") Then dgvCursos.Columns("Carrera").HeaderText = "Carrera"
        If dgvCursos.Columns.Contains("Ciclo") Then dgvCursos.Columns("Ciclo").HeaderText = "Ciclo"
        If dgvCursos.Columns.Contains("Creditos") Then dgvCursos.Columns("Creditos").HeaderText = "Créditos"
        If dgvCursos.Columns.Contains("HorasSemanales") Then dgvCursos.Columns("HorasSemanales").HeaderText = "Horas/Sem"
        If dgvCursos.Columns.Contains("TipoCurso") Then dgvCursos.Columns("TipoCurso").HeaderText = "Tipo"
        If dgvCursos.Columns.Contains("Estado") Then dgvCursos.Columns("Estado").HeaderText = "Estado"
    End Sub

    Private Sub PrepararNuevoCurso()
        idCursoSeleccionado = 0
        txtCodigoCurso.Clear()
        txtNombreCurso.Clear()
        If cmbCarreraCurso.Items.Count > 0 Then
            cmbCarreraCurso.SelectedIndex = 0
        Else
            cmbCarreraCurso.SelectedIndex = -1
        End If
        nudCicloCurso.Value = 1
        nudCreditosCurso.Value = 4
        nudHorasSemanales.Value = 4
        cmbTipoCurso.SelectedIndex = 0
        cmbEstadoCurso.SelectedIndex = 0
        txtCodigoCurso.Focus()
    End Sub

    Private Function ValidarCurso(idExcluir As Integer) As Boolean
        If String.IsNullOrWhiteSpace(txtCodigoCurso.Text) Then
            MessageBox.Show("Ingrese el código del curso.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoCurso.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtNombreCurso.Text) Then
            MessageBox.Show("Ingrese el nombre del curso.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombreCurso.Focus()
            Return False
        End If

        If cmbCarreraCurso.SelectedIndex = -1 OrElse cmbCarreraCurso.SelectedValue Is Nothing Then
            MessageBox.Show("Seleccione la carrera a la que pertenece el curso.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbCarreraCurso.Focus()
            Return False
        End If

        If nudCicloCurso.Value <= 0 OrElse nudCreditosCurso.Value <= 0 OrElse nudHorasSemanales.Value <= 0 Then
            MessageBox.Show("Ciclo, créditos y horas semanales deben ser mayores que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If cmbTipoCurso.SelectedIndex = -1 OrElse cmbEstadoCurso.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el tipo de curso y estado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If ExisteDuplicado("Cursos", "CodigoCurso", txtCodigoCurso.Text, "IdCurso", idExcluir) Then
            MessageBox.Show("Ya existe un curso registrado con ese código.", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoCurso.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnNuevoCurso_Click(sender As Object, e As EventArgs) Handles btnNuevoCurso.Click
        PrepararNuevoCurso()
    End Sub

    Private Sub btnLimpiarCurso_Click(sender As Object, e As EventArgs) Handles btnLimpiarCurso.Click
        txtBuscarCurso.Clear()
        PrepararNuevoCurso()
        CargarCursos()
    End Sub

    Private Sub btnGuardarCurso_Click(sender As Object, e As EventArgs) Handles btnGuardarCurso.Click
        Try
            If Not ValidarCurso(0) Then Return

            Dim consulta As String =
                "INSERT INTO Cursos (CodigoCurso, NombreCurso, IdCarrera, Ciclo, Creditos, HorasSemanales, TipoCurso, Estado) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?, ?)"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", txtCodigoCurso.Text.Trim())
                    comando.Parameters.AddWithValue("@p2", txtNombreCurso.Text.Trim())
                    comando.Parameters.AddWithValue("@p3", Convert.ToInt32(cmbCarreraCurso.SelectedValue))
                    comando.Parameters.AddWithValue("@p4", Convert.ToInt32(nudCicloCurso.Value))
                    comando.Parameters.AddWithValue("@p5", Convert.ToInt32(nudCreditosCurso.Value))
                    comando.Parameters.AddWithValue("@p6", Convert.ToInt32(nudHorasSemanales.Value))
                    comando.Parameters.AddWithValue("@p7", cmbTipoCurso.Text)
                    comando.Parameters.AddWithValue("@p8", cmbEstadoCurso.Text)

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Curso registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCursos()
            PrepararNuevoCurso()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el curso:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarCurso_Click(sender As Object, e As EventArgs) Handles btnModificarCurso.Click
        If idCursoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un curso de la lista para modificar.", "Modificar curso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If Not ValidarCurso(idCursoSeleccionado) Then Return

            Dim consulta As String =
                "UPDATE Cursos SET CodigoCurso = ?, NombreCurso = ?, IdCarrera = ?, Ciclo = ?, " &
                "Creditos = ?, HorasSemanales = ?, TipoCurso = ?, Estado = ? WHERE IdCurso = ?"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", txtCodigoCurso.Text.Trim())
                    comando.Parameters.AddWithValue("@p2", txtNombreCurso.Text.Trim())
                    comando.Parameters.AddWithValue("@p3", Convert.ToInt32(cmbCarreraCurso.SelectedValue))
                    comando.Parameters.AddWithValue("@p4", Convert.ToInt32(nudCicloCurso.Value))
                    comando.Parameters.AddWithValue("@p5", Convert.ToInt32(nudCreditosCurso.Value))
                    comando.Parameters.AddWithValue("@p6", Convert.ToInt32(nudHorasSemanales.Value))
                    comando.Parameters.AddWithValue("@p7", cmbTipoCurso.Text)
                    comando.Parameters.AddWithValue("@p8", cmbEstadoCurso.Text)
                    comando.Parameters.AddWithValue("@p9", idCursoSeleccionado)

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Curso modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCursos()
            PrepararNuevoCurso()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el curso:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarCurso_Click(sender As Object, e As EventArgs) Handles btnEliminarCurso.Click
        If idCursoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un curso de la lista para eliminar.", "Eliminar curso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Está seguro de que desea eliminar el curso seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim consulta As String = "DELETE FROM Cursos WHERE IdCurso = ?"
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", idCursoSeleccionado)
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Curso eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarCursos()
            PrepararNuevoCurso()
        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar el curso porque tiene horarios, matrículas o asistencias asociadas.", "Restricción de integridad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar el curso:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarCurso_Click(sender As Object, e As EventArgs) Handles btnBuscarCurso.Click
        CargarCursos(txtBuscarCurso.Text)
    End Sub

    Private Sub txtBuscarCurso_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarCurso.TextChanged
        CargarCursos(txtBuscarCurso.Text)
    End Sub

    Private Sub dgvCursos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCursos.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvCursos.Rows(e.RowIndex)
            idCursoSeleccionado = Convert.ToInt32(fila.Cells("IdCurso").Value)
            txtCodigoCurso.Text = fila.Cells("CodigoCurso").Value.ToString()
            txtNombreCurso.Text = fila.Cells("NombreCurso").Value.ToString()
            cmbCarreraCurso.SelectedValue = Convert.ToInt32(fila.Cells("IdCarrera").Value)

            Dim v As Decimal
            If Decimal.TryParse(fila.Cells("Ciclo").Value.ToString(), v) Then nudCicloCurso.Value = v
            If Decimal.TryParse(fila.Cells("Creditos").Value.ToString(), v) Then nudCreditosCurso.Value = v
            If Decimal.TryParse(fila.Cells("HorasSemanales").Value.ToString(), v) Then nudHorasSemanales.Value = v

            cmbTipoCurso.Text = fila.Cells("TipoCurso").Value.ToString()
            cmbEstadoCurso.Text = fila.Cells("Estado").Value.ToString()
        Catch ex As Exception
            MessageBox.Show("No se pudo cargar el curso seleccionado:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "3. Periodos"

    Private Sub ConfigurarPeriodos()
        ConfigurarGrid(dgvPeriodos)

        cmbEstadoPeriodo.Items.Clear()
        cmbEstadoPeriodo.Items.AddRange(New Object() {"Planificado", "En curso", "Finalizado", "Cerrado"})
    End Sub

    Private Sub CargarPeriodos(Optional filtro As String = "")
        Try
            Dim tabla As DataTable
            If String.IsNullOrWhiteSpace(filtro) Then
                Dim consulta As String =
                    "SELECT IdPeriodo, NombrePeriodo, FechaInicio, FechaFin, FechaLimiteMatricula, Estado " &
                    "FROM Periodos ORDER BY IdPeriodo DESC"
                tabla = EjecutarConsultaTabla(consulta)
            Else
                Dim consulta As String =
                    "SELECT IdPeriodo, NombrePeriodo, FechaInicio, FechaFin, FechaLimiteMatricula, Estado " &
                    "FROM Periodos WHERE NombrePeriodo LIKE ? OR Estado LIKE ? ORDER BY IdPeriodo DESC"
                Dim criterio As String = "%" & filtro.Trim() & "%"
                tabla = EjecutarConsultaTabla(consulta, criterio, criterio)
            End If

            dgvPeriodos.DataSource = tabla
            FormatearGridPeriodos()
            lblTotalPeriodos.Text = "Total de periodos: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al cargar periodos:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatearGridPeriodos()
        If dgvPeriodos.Columns.Contains("IdPeriodo") Then dgvPeriodos.Columns("IdPeriodo").Visible = False
        If dgvPeriodos.Columns.Contains("NombrePeriodo") Then dgvPeriodos.Columns("NombrePeriodo").HeaderText = "Periodo"
        If dgvPeriodos.Columns.Contains("FechaInicio") Then
            dgvPeriodos.Columns("FechaInicio").HeaderText = "Fecha inicio"
            dgvPeriodos.Columns("FechaInicio").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
        If dgvPeriodos.Columns.Contains("FechaFin") Then
            dgvPeriodos.Columns("FechaFin").HeaderText = "Fecha fin"
            dgvPeriodos.Columns("FechaFin").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
        If dgvPeriodos.Columns.Contains("FechaLimiteMatricula") Then
            dgvPeriodos.Columns("FechaLimiteMatricula").HeaderText = "Límite matrícula"
            dgvPeriodos.Columns("FechaLimiteMatricula").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
        If dgvPeriodos.Columns.Contains("Estado") Then dgvPeriodos.Columns("Estado").HeaderText = "Estado"
    End Sub

    Private Sub PrepararNuevoPeriodo()
        idPeriodoSeleccionado = 0
        txtNombrePeriodo.Clear()
        dtpFechaInicioPeriodo.Value = DateTime.Today
        dtpFechaFinPeriodo.Value = DateTime.Today.AddMonths(4)
        dtpFechaLimiteMatricula.Value = DateTime.Today.AddDays(15)
        cmbEstadoPeriodo.SelectedIndex = 0
        txtNombrePeriodo.Focus()
    End Sub

    Private Function ValidarPeriodo(idExcluir As Integer) As Boolean
        If String.IsNullOrWhiteSpace(txtNombrePeriodo.Text) Then
            MessageBox.Show("Ingrese el nombre del periodo académico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombrePeriodo.Focus()
            Return False
        End If

        If dtpFechaInicioPeriodo.Value.Date >= dtpFechaFinPeriodo.Value.Date Then
            MessageBox.Show("La fecha de inicio debe ser menor que la fecha de fin.", "Validación de fechas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpFechaInicioPeriodo.Focus()
            Return False
        End If

        If dtpFechaLimiteMatricula.Value.Date < dtpFechaInicioPeriodo.Value.Date OrElse
           dtpFechaLimiteMatricula.Value.Date > dtpFechaFinPeriodo.Value.Date Then
            MessageBox.Show("La fecha límite de matrícula debe encontrarse dentro del rango del periodo.", "Validación de fechas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpFechaLimiteMatricula.Focus()
            Return False
        End If

        If cmbEstadoPeriodo.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el estado del periodo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If ExisteDuplicado("Periodos", "NombrePeriodo", txtNombrePeriodo.Text, "IdPeriodo", idExcluir) Then
            MessageBox.Show("Ya existe un periodo registrado con ese nombre.", "Nombre duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombrePeriodo.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnNuevoPeriodo_Click(sender As Object, e As EventArgs) Handles btnNuevoPeriodo.Click
        PrepararNuevoPeriodo()
    End Sub

    Private Sub btnLimpiarPeriodo_Click(sender As Object, e As EventArgs) Handles btnLimpiarPeriodo.Click
        txtBuscarPeriodo.Clear()
        PrepararNuevoPeriodo()
        CargarPeriodos()
    End Sub

    Private Sub btnGuardarPeriodo_Click(sender As Object, e As EventArgs) Handles btnGuardarPeriodo.Click
        Try
            If Not ValidarPeriodo(0) Then Return

            Dim consulta As String =
                "INSERT INTO Periodos (NombrePeriodo, FechaInicio, FechaFin, FechaLimiteMatricula, Estado) " &
                "VALUES (?, ?, ?, ?, ?)"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.VarWChar).Value = txtNombrePeriodo.Text.Trim()
                    comando.Parameters.Add("@p2", OleDbType.Date).Value = dtpFechaInicioPeriodo.Value.Date
                    comando.Parameters.Add("@p3", OleDbType.Date).Value = dtpFechaFinPeriodo.Value.Date
                    comando.Parameters.Add("@p4", OleDbType.Date).Value = dtpFechaLimiteMatricula.Value.Date
                    comando.Parameters.Add("@p5", OleDbType.VarWChar).Value = cmbEstadoPeriodo.Text

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Periodo registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarPeriodos()
            PrepararNuevoPeriodo()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el periodo:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarPeriodo_Click(sender As Object, e As EventArgs) Handles btnModificarPeriodo.Click
        If idPeriodoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un periodo de la lista para modificar.", "Modificar periodo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If Not ValidarPeriodo(idPeriodoSeleccionado) Then Return

            Dim consulta As String =
                "UPDATE Periodos SET NombrePeriodo = ?, FechaInicio = ?, FechaFin = ?, FechaLimiteMatricula = ?, Estado = ? " &
                "WHERE IdPeriodo = ?"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@p1", OleDbType.VarWChar).Value = txtNombrePeriodo.Text.Trim()
                    comando.Parameters.Add("@p2", OleDbType.Date).Value = dtpFechaInicioPeriodo.Value.Date
                    comando.Parameters.Add("@p3", OleDbType.Date).Value = dtpFechaFinPeriodo.Value.Date
                    comando.Parameters.Add("@p4", OleDbType.Date).Value = dtpFechaLimiteMatricula.Value.Date
                    comando.Parameters.Add("@p5", OleDbType.VarWChar).Value = cmbEstadoPeriodo.Text
                    comando.Parameters.Add("@p6", OleDbType.Integer).Value = idPeriodoSeleccionado

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Periodo modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarPeriodos()
            PrepararNuevoPeriodo()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el periodo:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarPeriodo_Click(sender As Object, e As EventArgs) Handles btnEliminarPeriodo.Click
        If idPeriodoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un periodo de la lista para eliminar.", "Eliminar periodo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Está seguro de que desea eliminar el periodo seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim consulta As String = "DELETE FROM Periodos WHERE IdPeriodo = ?"
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", idPeriodoSeleccionado)
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Periodo eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarPeriodos()
            PrepararNuevoPeriodo()
        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar el periodo porque tiene matrículas, horarios o asistencias asociadas.", "Restricción de integridad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar el periodo:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarPeriodo_Click(sender As Object, e As EventArgs) Handles btnBuscarPeriodo.Click
        CargarPeriodos(txtBuscarPeriodo.Text)
    End Sub

    Private Sub txtBuscarPeriodo_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarPeriodo.TextChanged
        CargarPeriodos(txtBuscarPeriodo.Text)
    End Sub

    Private Sub dgvPeriodos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPeriodos.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvPeriodos.Rows(e.RowIndex)
            idPeriodoSeleccionado = Convert.ToInt32(fila.Cells("IdPeriodo").Value)
            txtNombrePeriodo.Text = fila.Cells("NombrePeriodo").Value.ToString()
            dtpFechaInicioPeriodo.Value = Convert.ToDateTime(fila.Cells("FechaInicio").Value)
            dtpFechaFinPeriodo.Value = Convert.ToDateTime(fila.Cells("FechaFin").Value)
            dtpFechaLimiteMatricula.Value = Convert.ToDateTime(fila.Cells("FechaLimiteMatricula").Value)
            cmbEstadoPeriodo.Text = fila.Cells("Estado").Value.ToString()
        Catch ex As Exception
            MessageBox.Show("No se pudo cargar el periodo seleccionado:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "4. Aulas"

    Private Sub ConfigurarAulas()
        ConfigurarGrid(dgvAulas)

        cmbTipoAula.Items.Clear()
        cmbTipoAula.Items.AddRange(New Object() {"Aula convencional", "Laboratorio", "Taller", "Auditorio"})

        cmbEstadoAula.Items.Clear()
        cmbEstadoAula.Items.AddRange(New Object() {"Activo", "Inactivo"})
    End Sub

    Private Sub CargarAulas(Optional filtro As String = "")
        Try
            Dim tabla As DataTable
            If String.IsNullOrWhiteSpace(filtro) Then
                Dim consulta As String =
                    "SELECT IdAula, CodigoAula, Descripcion, Capacidad, TipoAula, Estado " &
                    "FROM Aulas ORDER BY IdAula DESC"
                tabla = EjecutarConsultaTabla(consulta)
            Else
                Dim consulta As String =
                    "SELECT IdAula, CodigoAula, Descripcion, Capacidad, TipoAula, Estado " &
                    "FROM Aulas WHERE CodigoAula LIKE ? OR Descripcion LIKE ? ORDER BY IdAula DESC"
                Dim criterio As String = "%" & filtro.Trim() & "%"
                tabla = EjecutarConsultaTabla(consulta, criterio, criterio)
            End If

            dgvAulas.DataSource = tabla
            FormatearGridAulas()
            lblTotalAulas.Text = "Total de aulas: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            MessageBox.Show("Error al cargar aulas:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatearGridAulas()
        If dgvAulas.Columns.Contains("IdAula") Then dgvAulas.Columns("IdAula").Visible = False
        If dgvAulas.Columns.Contains("CodigoAula") Then dgvAulas.Columns("CodigoAula").HeaderText = "Código"
        If dgvAulas.Columns.Contains("Descripcion") Then dgvAulas.Columns("Descripcion").HeaderText = "Descripción"
        If dgvAulas.Columns.Contains("Capacidad") Then dgvAulas.Columns("Capacidad").HeaderText = "Capacidad"
        If dgvAulas.Columns.Contains("TipoAula") Then dgvAulas.Columns("TipoAula").HeaderText = "Tipo de aula"
        If dgvAulas.Columns.Contains("Estado") Then dgvAulas.Columns("Estado").HeaderText = "Estado"
    End Sub

    Private Sub PrepararNuevaAula()
        idAulaSeleccionada = 0
        txtCodigoAula.Clear()
        txtDescripcionAula.Clear()
        nudCapacidadAula.Value = 30
        cmbTipoAula.SelectedIndex = 0
        cmbEstadoAula.SelectedIndex = 0
        txtCodigoAula.Focus()
    End Sub

    Private Function ValidarAula(idExcluir As Integer) As Boolean
        If String.IsNullOrWhiteSpace(txtCodigoAula.Text) Then
            MessageBox.Show("Ingrese el código del aula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoAula.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtDescripcionAula.Text) Then
            MessageBox.Show("Ingrese la descripción del aula.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDescripcionAula.Focus()
            Return False
        End If

        If nudCapacidadAula.Value <= 0 Then
            MessageBox.Show("La capacidad del aula debe ser mayor que cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nudCapacidadAula.Focus()
            Return False
        End If

        If cmbTipoAula.SelectedIndex = -1 OrElse cmbEstadoAula.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el tipo de aula y el estado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If ExisteDuplicado("Aulas", "CodigoAula", txtCodigoAula.Text, "IdAula", idExcluir) Then
            MessageBox.Show("Ya existe un aula registrada con ese código.", "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoAula.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnNuevaAula_Click(sender As Object, e As EventArgs) Handles btnNuevaAula.Click
        PrepararNuevaAula()
    End Sub

    Private Sub btnLimpiarAula_Click(sender As Object, e As EventArgs) Handles btnLimpiarAula.Click
        txtBuscarAula.Clear()
        PrepararNuevaAula()
        CargarAulas()
    End Sub

    Private Sub btnGuardarAula_Click(sender As Object, e As EventArgs) Handles btnGuardarAula.Click
        Try
            If Not ValidarAula(0) Then Return

            Dim consulta As String =
                "INSERT INTO Aulas (CodigoAula, Descripcion, Capacidad, TipoAula, Estado) " &
                "VALUES (?, ?, ?, ?, ?)"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", txtCodigoAula.Text.Trim())
                    comando.Parameters.AddWithValue("@p2", txtDescripcionAula.Text.Trim())
                    comando.Parameters.AddWithValue("@p3", Convert.ToInt32(nudCapacidadAula.Value))
                    comando.Parameters.AddWithValue("@p4", cmbTipoAula.Text)
                    comando.Parameters.AddWithValue("@p5", cmbEstadoAula.Text)

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Aula registrada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAulas()
            PrepararNuevaAula()
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el aula:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarAula_Click(sender As Object, e As EventArgs) Handles btnModificarAula.Click
        If idAulaSeleccionada = 0 Then
            MessageBox.Show("Seleccione un aula de la lista para modificar.", "Modificar aula", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If Not ValidarAula(idAulaSeleccionada) Then Return

            Dim consulta As String =
                "UPDATE Aulas SET CodigoAula = ?, Descripcion = ?, Capacidad = ?, TipoAula = ?, Estado = ? " &
                "WHERE IdAula = ?"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", txtCodigoAula.Text.Trim())
                    comando.Parameters.AddWithValue("@p2", txtDescripcionAula.Text.Trim())
                    comando.Parameters.AddWithValue("@p3", Convert.ToInt32(nudCapacidadAula.Value))
                    comando.Parameters.AddWithValue("@p4", cmbTipoAula.Text)
                    comando.Parameters.AddWithValue("@p5", cmbEstadoAula.Text)
                    comando.Parameters.AddWithValue("@p6", idAulaSeleccionada)

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Aula modificada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAulas()
            PrepararNuevaAula()
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el aula:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarAula_Click(sender As Object, e As EventArgs) Handles btnEliminarAula.Click
        If idAulaSeleccionada = 0 Then
            MessageBox.Show("Seleccione un aula de la lista para eliminar.", "Eliminar aula", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Está seguro de que desea eliminar el aula seleccionada?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim consulta As String = "DELETE FROM Aulas WHERE IdAula = ?"
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.AddWithValue("@p1", idAulaSeleccionada)
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Aula eliminada correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarAulas()
            PrepararNuevaAula()
        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar el aula porque tiene horarios asignados.", "Restricción de integridad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar el aula:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarAula_Click(sender As Object, e As EventArgs) Handles btnBuscarAula.Click
        CargarAulas(txtBuscarAula.Text)
    End Sub

    Private Sub txtBuscarAula_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarAula.TextChanged
        CargarAulas(txtBuscarAula.Text)
    End Sub

    Private Sub dgvAulas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAulas.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvAulas.Rows(e.RowIndex)
            idAulaSeleccionada = Convert.ToInt32(fila.Cells("IdAula").Value)
            txtCodigoAula.Text = fila.Cells("CodigoAula").Value.ToString()
            txtDescripcionAula.Text = fila.Cells("Descripcion").Value.ToString()

            Dim cap As Decimal = 1
            If Decimal.TryParse(fila.Cells("Capacidad").Value.ToString(), cap) Then
                nudCapacidadAula.Value = Math.Max(nudCapacidadAula.Minimum, Math.Min(nudCapacidadAula.Maximum, cap))
            End If

            cmbTipoAula.Text = fila.Cells("TipoAula").Value.ToString()
            cmbEstadoAula.Text = fila.Cells("Estado").Value.ToString()
        Catch ex As Exception
            MessageBox.Show("No se pudo cargar el aula seleccionada:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "Cerrar"

    Private Sub btnCerrarAcademico_Click(sender As Object, e As EventArgs) Handles btnCerrarAcademico.Click
        Me.Close()
    End Sub

#End Region

End Class
