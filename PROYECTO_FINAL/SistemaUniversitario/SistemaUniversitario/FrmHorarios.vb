Imports System.Data.OleDb

Public Class FrmHorarios
    Private idHorarioSeleccionado As Integer = 0
    Private cargandoCombos As Boolean = False

    Private Sub FrmHorarios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not PermisosService.ValidarAccesoFormulario(ModuloSistema.Horarios, "Gestión de Horarios") Then
            Me.Close()
            Return
        End If

        cargandoCombos = True
        CargarPeriodos()
        CargarCarreras()
        CargarDocentes()
        CargarAulas()
        CargarDias()
        cargandoCombos = False

        CargarCursosPorCarrera()
        CargarHorarios()
        PrepararNuevoHorario()
        AplicarPermisosDocente()
    End Sub

    Private Sub AplicarPermisosDocente()
        If PermisosService.EsDocente() Then
            btnNuevoHorario.Enabled = False
            btnGuardarHorario.Enabled = False
            btnModificarHorario.Enabled = False
            btnEliminarHorario.Enabled = False
            btnValidarHorario.Enabled = False
            If SesionService.IdDocenteVinculado > 0 Then
                cmbDocenteHorario.SelectedValue = SesionService.IdDocenteVinculado
                cmbDocenteHorario.Enabled = False
            End If
        End If
    End Sub

    Private Sub CargarPeriodos()
        Dim dt As DataTable = RepositorioGenerico.ConsultarTabla("SELECT IdPeriodo, NombrePeriodo, Estado FROM Periodos ORDER BY IdPeriodo DESC")
        cmbPeriodoHorario.DataSource = dt
        cmbPeriodoHorario.DisplayMember = "NombrePeriodo"
        cmbPeriodoHorario.ValueMember = "IdPeriodo"
        If dt.Rows.Count > 0 Then cmbPeriodoHorario.SelectedIndex = 0
    End Sub

    Private Sub CargarCarreras()
        Dim dt As DataTable = RepositorioGenerico.ConsultarTabla("SELECT IdCarrera, NombreCarrera FROM Carreras WHERE Estado = 'Activo' ORDER BY NombreCarrera")
        cmbCarreraHorario.DataSource = dt
        cmbCarreraHorario.DisplayMember = "NombreCarrera"
        cmbCarreraHorario.ValueMember = "IdCarrera"
        cmbCarreraHorario.SelectedIndex = -1
    End Sub

    Private Sub CargarCursosPorCarrera()
        If cmbCarreraHorario.SelectedValue Is Nothing OrElse TypeOf cmbCarreraHorario.SelectedValue Is DataRowView Then
            cmbCursoHorario.DataSource = Nothing
            Return
        End If
        Dim idCarrera As Integer = Convert.ToInt32(cmbCarreraHorario.SelectedValue)
        Dim dt As DataTable = RepositorioGenerico.ConsultarTabla(
            "SELECT IdCurso, NombreCurso FROM Cursos WHERE IdCarrera = ? AND Estado = 'Activo' ORDER BY NombreCurso",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idCarrera}
        )
        cmbCursoHorario.DataSource = dt
        cmbCursoHorario.DisplayMember = "NombreCurso"
        cmbCursoHorario.ValueMember = "IdCurso"
        cmbCursoHorario.SelectedIndex = -1
    End Sub

    Private Sub CargarDocentes()
        Dim dt As DataTable = RepositorioGenerico.ConsultarTabla(
            "SELECT IdDocente, (Apellidos & ', ' & Nombres) AS NombreCompleto FROM Docentes WHERE Estado = 'Activo' ORDER BY Apellidos"
        )
        cmbDocenteHorario.DataSource = dt
        cmbDocenteHorario.DisplayMember = "NombreCompleto"
        cmbDocenteHorario.ValueMember = "IdDocente"
        cmbDocenteHorario.SelectedIndex = -1
    End Sub

    Private Sub CargarAulas()
        Dim dt As DataTable = RepositorioGenerico.ConsultarTabla(
            "SELECT IdAula, (CodigoAula & ' - ' & Descripcion) AS AulaDesc FROM Aulas WHERE Estado = 'Activo' ORDER BY CodigoAula"
        )
        cmbAulaHorario.DataSource = dt
        cmbAulaHorario.DisplayMember = "AulaDesc"
        cmbAulaHorario.ValueMember = "IdAula"
        cmbAulaHorario.SelectedIndex = -1
    End Sub

    Private Sub CargarDias()
        cmbDiaHorario.Items.Clear()
        cmbDiaHorario.Items.AddRange(New Object() {"Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"})
        cmbDiaHorario.SelectedIndex = -1
    End Sub

    Private Sub cmbCarreraHorario_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbCarreraHorario.SelectedIndexChanged
        If Not cargandoCombos Then
            CargarCursosPorCarrera()
        End If
    End Sub

    Private Sub CargarHorarios(Optional filtro As String = "")
        Try
            Dim sqlBase As String =
                "SELECT H.IdHorario, P.NombrePeriodo, CA.NombreCarrera, C.NombreCurso, " &
                "(D.Apellidos & ', ' & D.Nombres) AS Docente, A.CodigoAula, H.DiaSemana, " &
                "H.HoraInicio, H.HoraFin, H.IdPeriodo, CA.IdCarrera, H.IdCurso, H.IdDocente, H.IdAula " &
                "FROM ((((Horarios AS H " &
                "INNER JOIN Periodos AS P ON H.IdPeriodo = P.IdPeriodo) " &
                "INNER JOIN Cursos AS C ON H.IdCurso = C.IdCurso) " &
                "INNER JOIN Carreras AS CA ON C.IdCarrera = CA.IdCarrera) " &
                "INNER JOIN Docentes AS D ON H.IdDocente = D.IdDocente) " &
                "INNER JOIN Aulas AS A ON H.IdAula = A.IdAula " &
                "WHERE 1=1 "

            Dim params As New List(Of OleDbParameter)()
            If PermisosService.EsDocente() AndAlso SesionService.IdDocenteVinculado > 0 Then
                sqlBase &= "AND H.IdDocente = ? "
                params.Add(New OleDbParameter("@docVin", OleDbType.Integer) With {.Value = SesionService.IdDocenteVinculado})
            End If

            If Not String.IsNullOrWhiteSpace(filtro) Then
                Dim crit As String = "%" & filtro.Trim() & "%"
                sqlBase &= "AND (C.NombreCurso LIKE ? OR D.Apellidos LIKE ? OR A.CodigoAula LIKE ? OR H.DiaSemana LIKE ?) "
                params.Add(New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = crit})
                params.Add(New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = crit})
                params.Add(New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = crit})
                params.Add(New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = crit})
            End If

            sqlBase &= "ORDER BY Switch(H.DiaSemana='Lunes',1, H.DiaSemana='Martes',2, H.DiaSemana='Miércoles',3, H.DiaSemana='Jueves',4, H.DiaSemana='Viernes',5, H.DiaSemana='Sábado',6, True,7), H.HoraInicio ASC"

            Dim dt As DataTable = RepositorioGenerico.ConsultarTablaLista(sqlBase, params)

            dgvHorarios.DataSource = dt
            For Each colOculta As String In {"IdHorario", "IdPeriodo", "IdCarrera", "IdCurso", "IdDocente", "IdAula"}
                If dgvHorarios.Columns.Contains(colOculta) Then dgvHorarios.Columns(colOculta).Visible = False
            Next
            If dgvHorarios.Columns.Contains("NombrePeriodo") Then dgvHorarios.Columns("NombrePeriodo").HeaderText = "Periodo"
            If dgvHorarios.Columns.Contains("NombreCarrera") Then dgvHorarios.Columns("NombreCarrera").HeaderText = "Carrera"
            If dgvHorarios.Columns.Contains("NombreCurso") Then dgvHorarios.Columns("NombreCurso").HeaderText = "Curso"
            If dgvHorarios.Columns.Contains("CodigoAula") Then dgvHorarios.Columns("CodigoAula").HeaderText = "Aula"
            If dgvHorarios.Columns.Contains("DiaSemana") Then dgvHorarios.Columns("DiaSemana").HeaderText = "Día"
            If dgvHorarios.Columns.Contains("HoraInicio") Then
                dgvHorarios.Columns("HoraInicio").HeaderText = "Inicio"
                dgvHorarios.Columns("HoraInicio").DefaultCellStyle.Format = "HH:mm"
            End If
            If dgvHorarios.Columns.Contains("HoraFin") Then
                dgvHorarios.Columns("HoraFin").HeaderText = "Fin"
                dgvHorarios.Columns("HoraFin").DefaultCellStyle.Format = "HH:mm"
            End If

            lblTotalHorarios.Text = "Total de horarios: " & dt.Rows.Count.ToString()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmHorarios.CargarHorarios", "No se pudieron cargar los horarios.", ex)
        End Try
    End Sub

    Private Sub PrepararNuevoHorario()
        idHorarioSeleccionado = 0
        If cmbPeriodoHorario.Items.Count > 0 Then cmbPeriodoHorario.SelectedIndex = 0
        cmbCarreraHorario.SelectedIndex = -1
        cmbCursoHorario.DataSource = Nothing
        If Not PermisosService.EsDocente() Then cmbDocenteHorario.SelectedIndex = -1
        cmbAulaHorario.SelectedIndex = -1
        cmbDiaHorario.SelectedIndex = -1
        dtpHoraInicio.Value = New DateTime(2026, 1, 1, 8, 0, 0)
        dtpHoraFin.Value = New DateTime(2026, 1, 1, 10, 0, 0)
        dgvHorarios.ClearSelection()
    End Sub

    Private Function ValidarHorario(Optional mostrarOkSiValido As Boolean = False) As Boolean
        If cmbPeriodoHorario.SelectedIndex = -1 OrElse cmbCursoHorario.SelectedIndex = -1 OrElse
           cmbDocenteHorario.SelectedIndex = -1 OrElse cmbAulaHorario.SelectedIndex = -1 OrElse
           cmbDiaHorario.SelectedIndex = -1 Then
            MessageBox.Show("Complete todos los campos del horario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim filaPeriodo As DataRowView = TryCast(cmbPeriodoHorario.SelectedItem, DataRowView)
        If filaPeriodo IsNot Nothing Then
            Dim estadoPeriodo As String = filaPeriodo("Estado").ToString()
            If estadoPeriodo = "Finalizado" OrElse estadoPeriodo = "Cerrado" Then
                MessageBox.Show("El periodo seleccionado está " & estadoPeriodo & ". Seleccione un periodo activo.", "Periodo inactivo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        End If

        Dim hIni As TimeSpan = dtpHoraInicio.Value.TimeOfDay
        Dim hFin As TimeSpan = dtpHoraFin.Value.TimeOfDay
        If hIni >= hFin Then
            MessageBox.Show("La hora final debe ser posterior a la hora inicial.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim idPeriodo As Integer = Convert.ToInt32(cmbPeriodoHorario.SelectedValue)
        Dim idCurso As Integer = Convert.ToInt32(cmbCursoHorario.SelectedValue)
        Dim idDocente As Integer = Convert.ToInt32(cmbDocenteHorario.SelectedValue)
        Dim idAula As Integer = Convert.ToInt32(cmbAulaHorario.SelectedValue)
        Dim dia As String = cmbDiaHorario.Text

        Dim dtExistentes As DataTable = RepositorioGenerico.ConsultarTabla(
            "SELECT IdHorario, IdCurso, IdDocente, IdAula, HoraInicio, HoraFin FROM Horarios WHERE IdPeriodo = ? AND DiaSemana = ? AND IdHorario <> ?",
            New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPeriodo},
            New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = dia},
            New OleDbParameter("@p3", OleDbType.Integer) With {.Value = idHorarioSeleccionado}
        )

        For Each row As DataRow In dtExistentes.Rows
            Dim exIni As TimeSpan = Convert.ToDateTime(row("HoraInicio")).TimeOfDay
            Dim exFin As TimeSpan = Convert.ToDateTime(row("HoraFin")).TimeOfDay
            Dim seCruza As Boolean = (hIni < exFin AndAlso hFin > exIni)
            If seCruza Then
                If Convert.ToInt32(row("IdDocente")) = idDocente Then
                    MessageBox.Show("Cruce de horario: el docente ya tiene un curso asignado en ese rango horario.", "Cruce detectado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
                If Convert.ToInt32(row("IdAula")) = idAula Then
                    MessageBox.Show("Cruce de horario: el aula ya está ocupada en ese rango horario.", "Cruce detectado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
                If Convert.ToInt32(row("IdCurso")) = idCurso Then
                    MessageBox.Show("Cruce de horario: el curso ya tiene programación en ese rango horario.", "Cruce detectado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
            End If
        Next

        If mostrarOkSiValido Then
            MessageBox.Show("No se detectaron cruces de horario. La programación es válida.", "Validación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        Return True
    End Function

    Private Sub btnNuevoHorario_Click(sender As Object, e As EventArgs) Handles btnNuevoHorario.Click
        PrepararNuevoHorario()
    End Sub

    Private Sub btnLimpiarHorario_Click(sender As Object, e As EventArgs) Handles btnLimpiarHorario.Click
        txtBuscarHorario.Clear()
        PrepararNuevoHorario()
        CargarHorarios()
    End Sub

    Private Sub btnValidarHorario_Click(sender As Object, e As EventArgs) Handles btnValidarHorario.Click
        ValidarHorario(True)
    End Sub

    Private Sub btnGuardarHorario_Click(sender As Object, e As EventArgs) Handles btnGuardarHorario.Click
        If PermisosService.EsDocente() Then Return
        If Not ValidarHorario() Then Return
        Try
            Dim fIni As New DateTime(2026, 1, 1, dtpHoraInicio.Value.Hour, dtpHoraInicio.Value.Minute, 0)
            Dim fFin As New DateTime(2026, 1, 1, dtpHoraFin.Value.Hour, dtpHoraFin.Value.Minute, 0)

            RepositorioGenerico.EjecutarComando(
                "INSERT INTO Horarios (IdCurso, IdDocente, IdAula, IdPeriodo, DiaSemana, HoraInicio, HoraFin) VALUES (?, ?, ?, ?, ?, ?, ?)",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbCursoHorario.SelectedValue)},
                New OleDbParameter("@p2", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbDocenteHorario.SelectedValue)},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbAulaHorario.SelectedValue)},
                New OleDbParameter("@p4", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbPeriodoHorario.SelectedValue)},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbDiaHorario.Text},
                New OleDbParameter("@p6", OleDbType.Date) With {.Value = fIni},
                New OleDbParameter("@p7", OleDbType.Date) With {.Value = fFin}
            )
            MessageBox.Show("Horario registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarHorarios()
            PrepararNuevoHorario()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmHorarios.GuardarHorario", "No se pudo guardar el horario.", ex)
        End Try
    End Sub

    Private Sub dgvHorarios_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHorarios.CellClick
        If e.RowIndex < 0 Then Return
        Try
            Dim fila As DataGridViewRow = dgvHorarios.Rows(e.RowIndex)
            idHorarioSeleccionado = Convert.ToInt32(fila.Cells("IdHorario").Value)
            cmbPeriodoHorario.SelectedValue = Convert.ToInt32(fila.Cells("IdPeriodo").Value)
            cmbCarreraHorario.SelectedValue = Convert.ToInt32(fila.Cells("IdCarrera").Value)
            CargarCursosPorCarrera()
            cmbCursoHorario.SelectedValue = Convert.ToInt32(fila.Cells("IdCurso").Value)
            cmbDocenteHorario.SelectedValue = Convert.ToInt32(fila.Cells("IdDocente").Value)
            cmbAulaHorario.SelectedValue = Convert.ToInt32(fila.Cells("IdAula").Value)
            cmbDiaHorario.Text = fila.Cells("DiaSemana").Value.ToString()
            dtpHoraInicio.Value = Convert.ToDateTime(fila.Cells("HoraInicio").Value)
            dtpHoraFin.Value = Convert.ToDateTime(fila.Cells("HoraFin").Value)
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmHorarios.Seleccionar", "No se pudo cargar el horario seleccionado.", ex)
        End Try
    End Sub

    Private Sub btnModificarHorario_Click(sender As Object, e As EventArgs) Handles btnModificarHorario.Click
        If PermisosService.EsDocente() Then Return
        If idHorarioSeleccionado = 0 Then
            MessageBox.Show("Seleccione un horario de la lista.", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidarHorario() Then Return
        Try
            Dim fIni As New DateTime(2026, 1, 1, dtpHoraInicio.Value.Hour, dtpHoraInicio.Value.Minute, 0)
            Dim fFin As New DateTime(2026, 1, 1, dtpHoraFin.Value.Hour, dtpHoraFin.Value.Minute, 0)

            RepositorioGenerico.EjecutarComando(
                "UPDATE Horarios SET IdCurso = ?, IdDocente = ?, IdAula = ?, IdPeriodo = ?, DiaSemana = ?, HoraInicio = ?, HoraFin = ? WHERE IdHorario = ?",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbCursoHorario.SelectedValue)},
                New OleDbParameter("@p2", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbDocenteHorario.SelectedValue)},
                New OleDbParameter("@p3", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbAulaHorario.SelectedValue)},
                New OleDbParameter("@p4", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbPeriodoHorario.SelectedValue)},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbDiaHorario.Text},
                New OleDbParameter("@p6", OleDbType.Date) With {.Value = fIni},
                New OleDbParameter("@p7", OleDbType.Date) With {.Value = fFin},
                New OleDbParameter("@p8", OleDbType.Integer) With {.Value = idHorarioSeleccionado}
            )
            MessageBox.Show("Horario modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarHorarios()
            PrepararNuevoHorario()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmHorarios.ModificarHorario", "No se pudo modificar el horario.", ex)
        End Try
    End Sub

    Private Sub btnEliminarHorario_Click(sender As Object, e As EventArgs) Handles btnEliminarHorario.Click
        If PermisosService.EsDocente() Then Return
        If idHorarioSeleccionado = 0 Then
            MessageBox.Show("Seleccione un horario de la lista.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("¿Desea eliminar el horario seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            RepositorioGenerico.EjecutarComando("DELETE FROM Horarios WHERE IdHorario = ?", New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idHorarioSeleccionado})
            MessageBox.Show("Horario eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarHorarios()
            PrepararNuevoHorario()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FrmHorarios.EliminarHorario", "No se pudo eliminar el horario.", ex)
        End Try
    End Sub

    Private Sub btnBuscarHorario_Click(sender As Object, e As EventArgs) Handles btnBuscarHorario.Click
        CargarHorarios(txtBuscarHorario.Text)
    End Sub

    Private Sub txtBuscarHorario_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarHorario.TextChanged
        If String.IsNullOrWhiteSpace(txtBuscarHorario.Text) Then CargarHorarios()
    End Sub

    Private Sub btnCerrarHorarios_Click(sender As Object, e As EventArgs) Handles btnCerrarHorarios.Click
        Me.Close()
    End Sub

End Class
