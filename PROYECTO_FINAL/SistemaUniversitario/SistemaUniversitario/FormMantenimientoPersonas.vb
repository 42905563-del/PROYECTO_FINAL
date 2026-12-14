Imports System.ComponentModel
Imports System.Data.OleDb

Public Class FormMantenimientoPersonas
    Private idUsuarioSeleccionado As Integer = 0
    Private idEstudianteSeleccionado As Integer = 0
    Private idDocenteSeleccionado As Integer = 0

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property TabInicial As Integer = 0

    Private Sub FormMantenimientoPersonas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AplicarEstilos()

        If TabInicial >= 0 AndAlso TabInicial < TabControl1.TabCount Then
            TabControl1.SelectedIndex = TabInicial
        End If

        ' 1. Usuarios
        Try
            ConfigurarUsuarios()
            CargarRoles()
            CargarEstadosUsuario()
            PrepararNuevoUsuario()
            CargarUsuarios()
        Catch ex As Exception
            MessageBox.Show(
                "No se pudo cargar la sección de usuarios." & Environment.NewLine & Environment.NewLine & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try

        ' 2. Estudiantes
        CargarCarreras()
        ConfigurarEstudiantes()
        CargarEstudiantes()
        PrepararNuevoEstudiante()

        ' 3. Docentes
        ConfigurarDocentes()
        CargarDocentes()
        PrepararNuevoDocente()
    End Sub

    Private Sub AplicarEstilos()
        ' Usuarios
        ModuleEstilos.EstilizarBoton(btnNuevoUsuario, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnGuardarUsuario, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnModificarUsuario, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarBoton(btnEliminarUsuario, TipoBotonSistema.EliminarRojo)
        ModuleEstilos.EstilizarBoton(btnLimpiarUsuario, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarDataGrid(dgvUsuarios)

        ' Estudiantes
        ModuleEstilos.EstilizarBoton(btnNuevoEstudiante, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnGuardarEstudiante, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnModificarEstudiante, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarBoton(btnEliminarEstudiante, TipoBotonSistema.EliminarRojo)
        ModuleEstilos.EstilizarBoton(btnLimpiarEstu, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarDataGrid(dgvEstudiantes)

        ' Docentes
        ModuleEstilos.EstilizarBoton(btnNuevoDocent, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnGuardarDocent, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnModificarDocent, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarBoton(btnEliminarDocent, TipoBotonSistema.EliminarRojo)
        ModuleEstilos.EstilizarBoton(btnLimpiarDocent, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarDataGrid(dgvDocentes)

        ' Botón cerrar externo
        ModuleEstilos.EstilizarBoton(btnCerrarPersonas, TipoBotonSistema.NeutroGris)
    End Sub

#Region "1. Usuarios"

    Private Sub ConfigurarUsuarios()
        txtContraseña.UseSystemPasswordChar = True
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoUsuario.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Private Sub CargarRoles()
        cmbRol.Items.Clear()
        cmbRol.Items.Add("Administrador")
        cmbRol.Items.Add("Secretaría")
        cmbRol.Items.Add("Docente")
        cmbRol.Items.Add("Estudiante")
        cmbRol.SelectedIndex = -1
    End Sub

    Private Sub CargarEstadosUsuario()
        cmbEstadoUsuario.Items.Clear()
        cmbEstadoUsuario.Items.Add("Activo")
        cmbEstadoUsuario.Items.Add("Inactivo")
        cmbEstadoUsuario.SelectedIndex = 0
    End Sub

    Private Sub CargarUsuarios()
        Try
            If Not ModuleConexion.ExisteBaseDatos() Then
                MessageBox.Show(
                    "No se encontró la base de datos en:" & Environment.NewLine & Environment.NewLine & ModuleConexion.RutaBaseDatos,
                    "Base de datos no encontrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                )
                Return
            End If

            Dim consulta As String =
                "SELECT IdUsuario, NombreUsuario, Rol, Estado, FechaRegistro " &
                "FROM Usuarios ORDER BY IdUsuario DESC"

            Dim tabla As DataTable = ModuleEstilos.ConsultarTabla(consulta)
            dgvUsuarios.DataSource = tabla
            FormatearTablaUsuarios()
            lblTotalUsuarios.Text = "Total de usuarios: " & tabla.Rows.Count.ToString()

        Catch ex As OleDbException
            MessageBox.Show("Error al cargar los usuarios desde Access:" & Environment.NewLine & Environment.NewLine & ex.Message, "Error de Access", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error al cargar los usuarios:" & Environment.NewLine & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatearTablaUsuarios()
        If dgvUsuarios.Columns.Contains("IdUsuario") Then dgvUsuarios.Columns("IdUsuario").Visible = False
        If dgvUsuarios.Columns.Contains("NombreUsuario") Then dgvUsuarios.Columns("NombreUsuario").HeaderText = "Nombre de usuario"
        If dgvUsuarios.Columns.Contains("Rol") Then dgvUsuarios.Columns("Rol").HeaderText = "Rol"
        If dgvUsuarios.Columns.Contains("Estado") Then dgvUsuarios.Columns("Estado").HeaderText = "Estado"
        If dgvUsuarios.Columns.Contains("FechaRegistro") Then
            dgvUsuarios.Columns("FechaRegistro").HeaderText = "Fecha de registro"
            dgvUsuarios.Columns("FechaRegistro").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
    End Sub

    Private Sub PrepararNuevoUsuario()
        idUsuarioSeleccionado = 0
        txtNombreusuario.Clear()
        txtContraseña.Clear()
        cmbRol.SelectedIndex = -1
        cmbEstadoUsuario.SelectedIndex = 0
        dtpFechaRegistro.Value = DateTime.Now
        dgvUsuarios.ClearSelection()
        txtNombreusuario.Focus()
    End Sub

    Private Sub btnNuevoUsuario_Click(sender As Object, e As EventArgs) Handles btnNuevoUsuario.Click
        PrepararNuevoUsuario()
    End Sub

    Private Sub btnLimpiarUsuario_Click(sender As Object, e As EventArgs) Handles btnLimpiarUsuario.Click
        txtBuscarUsuario.Clear()
        PrepararNuevoUsuario()
        CargarUsuarios()
    End Sub

    Private Function ValidarUsuario(esModificacion As Boolean) As Boolean
        If String.IsNullOrWhiteSpace(txtNombreusuario.Text) Then
            MessageBox.Show("Ingrese el nombre de usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombreusuario.Focus()
            Return False
        End If

        If Not esModificacion AndAlso String.IsNullOrWhiteSpace(txtContraseña.Text) Then
            MessageBox.Show("Ingrese la contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtContraseña.Focus()
            Return False
        End If

        If cmbRol.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el rol del usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbRol.Focus()
            Return False
        End If

        If cmbEstadoUsuario.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el estado del usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbEstadoUsuario.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnGuardarUsuario_Click(sender As Object, e As EventArgs) Handles btnGuardarUsuario.Click
        If Not ValidarUsuario(False) Then Return

        Try
            If ExisteNombreUsuario(txtNombreusuario.Text.Trim(), 0) Then
                MessageBox.Show("El nombre de usuario ya existe.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNombreusuario.Focus()
                Return
            End If

            Dim estado As Boolean = (cmbEstadoUsuario.Text = "Activo")
            Dim consulta As String =
                "INSERT INTO Usuarios (NombreUsuario, [Contraseña], Rol, Estado, FechaRegistro) " &
                "VALUES (?, ?, ?, ?, ?)"

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@NombreUsuario", OleDbType.VarWChar).Value = txtNombreusuario.Text.Trim()
                    comando.Parameters.Add("@Contraseña", OleDbType.VarWChar).Value = txtContraseña.Text
                    comando.Parameters.Add("@Rol", OleDbType.VarWChar).Value = cmbRol.Text
                    comando.Parameters.Add("@Estado", OleDbType.Boolean).Value = estado
                    comando.Parameters.Add("@FechaRegistro", OleDbType.Date).Value = dtpFechaRegistro.Value.Date

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Usuario registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarUsuarios()
            PrepararNuevoUsuario()

        Catch ex As OleDbException
            MessageBox.Show("No se pudo guardar el usuario:" & Environment.NewLine & Environment.NewLine & ex.Message, "Error de Access", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error al guardar el usuario:" & Environment.NewLine & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvUsuarios_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsuarios.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvUsuarios.Rows(e.RowIndex)
            idUsuarioSeleccionado = Convert.ToInt32(fila.Cells("IdUsuario").Value)
            txtNombreusuario.Text = fila.Cells("NombreUsuario").Value.ToString()
            cmbRol.Text = fila.Cells("Rol").Value.ToString()

            Dim estado As Boolean = Convert.ToBoolean(fila.Cells("Estado").Value)
            cmbEstadoUsuario.Text = If(estado, "Activo", "Inactivo")

            If Not IsDBNull(fila.Cells("FechaRegistro").Value) Then
                dtpFechaRegistro.Value = Convert.ToDateTime(fila.Cells("FechaRegistro").Value)
            End If

            ' La contraseña no se muestra ni se carga por seguridad.
            txtContraseña.Clear()
        Catch ex As Exception
            MessageBox.Show("No se pudo seleccionar el usuario:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarUsuario_Click(sender As Object, e As EventArgs) Handles btnModificarUsuario.Click
        If idUsuarioSeleccionado = 0 Then
            MessageBox.Show("Seleccione un usuario de la lista.", "Modificar usuario", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidarUsuario(True) Then Return

        Try
            If ExisteNombreUsuario(txtNombreusuario.Text.Trim(), idUsuarioSeleccionado) Then
                MessageBox.Show("El nombre de usuario ya está siendo utilizado.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNombreusuario.Focus()
                Return
            End If

            Dim estado As Boolean = (cmbEstadoUsuario.Text = "Activo")
            Dim consulta As String

            If String.IsNullOrWhiteSpace(txtContraseña.Text) Then
                consulta = "UPDATE Usuarios SET NombreUsuario = ?, Rol = ?, Estado = ?, FechaRegistro = ? WHERE IdUsuario = ?"
            Else
                consulta = "UPDATE Usuarios SET NombreUsuario = ?, [Contraseña] = ?, Rol = ?, Estado = ?, FechaRegistro = ? WHERE IdUsuario = ?"
            End If

            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@NombreUsuario", OleDbType.VarWChar).Value = txtNombreusuario.Text.Trim()
                    If Not String.IsNullOrWhiteSpace(txtContraseña.Text) Then
                        comando.Parameters.Add("@Contraseña", OleDbType.VarWChar).Value = txtContraseña.Text
                    End If
                    comando.Parameters.Add("@Rol", OleDbType.VarWChar).Value = cmbRol.Text
                    comando.Parameters.Add("@Estado", OleDbType.Boolean).Value = estado
                    comando.Parameters.Add("@FechaRegistro", OleDbType.Date).Value = dtpFechaRegistro.Value.Date
                    comando.Parameters.Add("@IdUsuario", OleDbType.Integer).Value = idUsuarioSeleccionado

                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Usuario modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarUsuarios()
            PrepararNuevoUsuario()

        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el usuario:" & Environment.NewLine & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarUsuario_Click(sender As Object, e As EventArgs) Handles btnEliminarUsuario.Click
        If idUsuarioSeleccionado = 0 Then
            MessageBox.Show("Seleccione un usuario de la lista.", "Eliminar usuario", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If idUsuarioSeleccionado = ModuleSesion.IdUsuarioActual Then
            MessageBox.Show("No puedes eliminar el usuario con el que estás conectado.", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Desea eliminar el usuario seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Dim consulta As String = "DELETE FROM Usuarios WHERE IdUsuario = ?"
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                Using comando As New OleDbCommand(consulta, conexion)
                    comando.Parameters.Add("@IdUsuario", OleDbType.Integer).Value = idUsuarioSeleccionado
                    conexion.Open()
                    comando.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Usuario eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarUsuarios()
            PrepararNuevoUsuario()

        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar el usuario." & Environment.NewLine & "Es posible que tenga información relacionada.", "Error de eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar el usuario:" & Environment.NewLine & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarUsuario_Click(sender As Object, e As EventArgs) Handles btnBuscarUsuario.Click
        BuscarUsuarios()
    End Sub

    Private Sub txtBuscarUsuario_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscarUsuario.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            BuscarUsuarios()
        End If
    End Sub

    Private Sub txtBuscarUsuario_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarUsuario.TextChanged
        If String.IsNullOrWhiteSpace(txtBuscarUsuario.Text) Then
            CargarUsuarios()
        End If
    End Sub

    Private Sub BuscarUsuarios()
        Try
            Dim texto As String = txtBuscarUsuario.Text.Trim()
            Dim criterio As String = "%" & texto & "%"
            Dim consulta As String =
                "SELECT IdUsuario, NombreUsuario, Rol, Estado, FechaRegistro " &
                "FROM Usuarios " &
                "WHERE NombreUsuario LIKE ? OR Rol LIKE ? " &
                "ORDER BY IdUsuario DESC"

            Dim tabla As DataTable = ModuleEstilos.ConsultarTabla(
                consulta,
                New OleDbParameter("@NombreUsuario", OleDbType.VarWChar) With {.Value = criterio},
                New OleDbParameter("@Rol", OleDbType.VarWChar) With {.Value = criterio}
            )

            dgvUsuarios.DataSource = tabla
            FormatearTablaUsuarios()
            lblTotalUsuarios.Text = "Total de usuarios: " & tabla.Rows.Count.ToString()

        Catch ex As Exception
            MessageBox.Show("No se pudo realizar la búsqueda:" & Environment.NewLine & Environment.NewLine & ex.Message, "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ExisteNombreUsuario(nombreUsuario As String, idExcluir As Integer) As Boolean
        Dim consulta As String = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = ? AND IdUsuario <> ?"
        Dim resultado As Object = ModuleEstilos.EjecutarEscalar(
            consulta,
            New OleDbParameter("@NombreUsuario", OleDbType.VarWChar) With {.Value = nombreUsuario},
            New OleDbParameter("@IdUsuario", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(resultado) > 0
    End Function

#End Region

#Region "2. Estudiantes"

    Private Sub ConfigurarEstudiantes()
        cmbCarreraEstudiante.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoEstudiante.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoEstudiante.Items.Clear()
        cmbEstadoEstudiante.Items.Add("Activo")
        cmbEstadoEstudiante.Items.Add("Inactivo")
    End Sub

    Private Sub CargarCarreras()
        Try
            Dim consulta As String = "SELECT IdCarrera, NombreCarrera FROM Carreras ORDER BY NombreCarrera"
            Dim tabla As DataTable = ModuleEstilos.ConsultarTabla(consulta)

            cmbCarreraEstudiante.DataSource = tabla
            cmbCarreraEstudiante.DisplayMember = "NombreCarrera"
            cmbCarreraEstudiante.ValueMember = "IdCarrera"
            cmbCarreraEstudiante.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("No se pudieron cargar las carreras:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarEstudiantes(Optional filtro As String = "")
        Try
            Dim tabla As DataTable
            Dim consultaBase As String =
                "SELECT E.IdEstudiante, E.CodigoEstudiante, E.DNI, " &
                "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno) AS Apellidos, " &
                "E.Nombres, C.NombreCarrera, E.Telefono, E.Correo, E.Estado " &
                "FROM Estudiantes AS E " &
                "LEFT JOIN Carreras AS C ON E.IdCarrera = C.IdCarrera "

            If String.IsNullOrWhiteSpace(filtro) Then
                tabla = ModuleEstilos.ConsultarTabla(consultaBase & "ORDER BY E.IdEstudiante DESC")
            Else
                Dim crit As String = "%" & filtro.Trim() & "%"
                Dim consultaFiltro As String = consultaBase &
                    "WHERE E.CodigoEstudiante LIKE ? OR E.DNI LIKE ? OR " &
                    "E.ApellidoPaterno LIKE ? OR E.ApellidoMaterno LIKE ? OR " &
                    "E.Nombres LIKE ? OR C.NombreCarrera LIKE ? " &
                    "ORDER BY E.IdEstudiante DESC"
                tabla = ModuleEstilos.ConsultarTabla(
                    consultaFiltro,
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = crit}
                )
            End If

            dgvEstudiantes.DataSource = tabla
            FormatearTablaEstudiantes()
            lblEstudiantes.Text = "Total de estudiantes: " & tabla.Rows.Count.ToString()

        Catch ex As Exception
            lblEstudiantes.Text = "Total de estudiantes: 0"
            MessageBox.Show("No se pudieron cargar los estudiantes:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatearTablaEstudiantes()
        If dgvEstudiantes.Columns.Contains("IdEstudiante") Then dgvEstudiantes.Columns("IdEstudiante").Visible = False
        If dgvEstudiantes.Columns.Contains("CodigoEstudiante") Then dgvEstudiantes.Columns("CodigoEstudiante").HeaderText = "Código"
        If dgvEstudiantes.Columns.Contains("NombreCarrera") Then dgvEstudiantes.Columns("NombreCarrera").HeaderText = "Carrera"
        If dgvEstudiantes.Columns.Contains("Telefono") Then dgvEstudiantes.Columns("Telefono").HeaderText = "Teléfono"
    End Sub

    Private Sub PrepararNuevoEstudiante()
        idEstudianteSeleccionado = 0
        txtCodigoEstudiante.Clear()
        txtDniEstudiante.Clear()
        txtApellidosEstudiante.Clear()
        txtNombresEstudiante.Clear()
        txtTelefonoEstudiante.Clear()
        txtCorreoEstudiante.Clear()
        cmbCarreraEstudiante.SelectedIndex = -1
        cmbEstadoEstudiante.SelectedIndex = 0
        dgvEstudiantes.ClearSelection()
        txtCodigoEstudiante.Focus()
    End Sub

    Private Function ValidarEstudiante() As Boolean
        If String.IsNullOrWhiteSpace(txtCodigoEstudiante.Text) Then
            MessageBox.Show("Ingrese el código del estudiante.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigoEstudiante.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtDniEstudiante.Text) Then
            MessageBox.Show("Ingrese el DNI del estudiante.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDniEstudiante.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtApellidosEstudiante.Text) Then
            MessageBox.Show("Ingrese los apellidos del estudiante.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtApellidosEstudiante.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtNombresEstudiante.Text) Then
            MessageBox.Show("Ingrese los nombres del estudiante.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombresEstudiante.Focus()
            Return False
        End If
        If cmbCarreraEstudiante.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione una carrera.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbCarreraEstudiante.Focus()
            Return False
        End If
        If Not ModuleEstilos.EsCorreoValido(txtCorreoEstudiante.Text) Then
            MessageBox.Show("El formato del correo electrónico no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCorreoEstudiante.Focus()
            Return False
        End If
        Return True
    End Function

    Private Function ExisteCodigoEstudiante(codigo As String, idExcluir As Integer) As Boolean
        Dim consulta As String = "SELECT COUNT(*) FROM Estudiantes WHERE CodigoEstudiante = ? AND IdEstudiante <> ?"
        Dim res As Object = ModuleEstilos.EjecutarEscalar(
            consulta,
            New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Private Function ExisteDniEstudiante(dni As String, idExcluir As Integer) As Boolean
        Dim consulta As String = "SELECT COUNT(*) FROM Estudiantes WHERE DNI = ? AND IdEstudiante <> ?"
        Dim res As Object = ModuleEstilos.EjecutarEscalar(
            consulta,
            New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = dni},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Private Sub btnNuevoEstudiante_Click(sender As Object, e As EventArgs) Handles btnNuevoEstudiante.Click
        PrepararNuevoEstudiante()
    End Sub

    Private Sub btnLimpiarEstu_Click(sender As Object, e As EventArgs) Handles btnLimpiarEstu.Click
        txtBuscarEstudiantes.Clear()
        PrepararNuevoEstudiante()
        CargarEstudiantes()
    End Sub

    Private Sub btnGuardarEstudiante_Click(sender As Object, e As EventArgs) Handles btnGuardarEstudiante.Click
        If Not ValidarEstudiante() Then Return

        Dim codigo As String = txtCodigoEstudiante.Text.Trim()
        Dim dni As String = txtDniEstudiante.Text.Trim()

        Try
            If ExisteCodigoEstudiante(codigo, 0) Then
                MessageBox.Show("Ya existe un estudiante con el código ingresado.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtCodigoEstudiante.Focus()
                Return
            End If

            If ExisteDniEstudiante(dni, 0) Then
                MessageBox.Show("Ya existe un estudiante con el DNI ingresado.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDniEstudiante.Focus()
                Return
            End If

            Dim partes() As String = txtApellidosEstudiante.Text.Trim().Split(New Char() {" "c}, 2, StringSplitOptions.RemoveEmptyEntries)
            Dim apellidoPat As String = partes(0)
            Dim apellidoMat As String = If(partes.Length > 1, partes(1), "")

            Dim consulta As String =
                "INSERT INTO Estudiantes " &
                "(CodigoEstudiante, DNI, ApellidoPaterno, ApellidoMaterno, Nombres, IdCarrera, Telefono, Correo, FechaIngreso, Estado) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"

            ModuleEstilos.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = dni},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = apellidoPat},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = apellidoMat},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = txtNombresEstudiante.Text.Trim()},
                New OleDbParameter("@p6", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbCarreraEstudiante.SelectedValue)},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = txtTelefonoEstudiante.Text.Trim()},
                New OleDbParameter("@p8", OleDbType.VarWChar) With {.Value = txtCorreoEstudiante.Text.Trim()},
                New OleDbParameter("@p9", OleDbType.Date) With {.Value = DateTime.Now.Date},
                New OleDbParameter("@p10", OleDbType.VarWChar) With {.Value = cmbEstadoEstudiante.Text}
            )

            MessageBox.Show("Estudiante registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarEstudiantes()
            PrepararNuevoEstudiante()

        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el estudiante:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvEstudiantes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEstudiantes.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvEstudiantes.Rows(e.RowIndex)
            idEstudianteSeleccionado = Convert.ToInt32(fila.Cells("IdEstudiante").Value)
            txtCodigoEstudiante.Text = fila.Cells("CodigoEstudiante").Value.ToString()
            txtDniEstudiante.Text = fila.Cells("DNI").Value.ToString()
            txtApellidosEstudiante.Text = fila.Cells("Apellidos").Value.ToString()
            txtNombresEstudiante.Text = fila.Cells("Nombres").Value.ToString()
            cmbCarreraEstudiante.Text = fila.Cells("NombreCarrera").Value.ToString()
            txtTelefonoEstudiante.Text = fila.Cells("Telefono").Value.ToString()
            txtCorreoEstudiante.Text = fila.Cells("Correo").Value.ToString()
            cmbEstadoEstudiante.Text = fila.Cells("Estado").Value.ToString()
        Catch ex As Exception
            MessageBox.Show("No se pudo seleccionar el estudiante:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarEstudiante_Click(sender As Object, e As EventArgs) Handles btnModificarEstudiante.Click
        If idEstudianteSeleccionado = 0 Then
            MessageBox.Show("Seleccione un estudiante de la lista.", "Modificar estudiante", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidarEstudiante() Then Return

        Dim codigo As String = txtCodigoEstudiante.Text.Trim()
        Dim dni As String = txtDniEstudiante.Text.Trim()

        Try
            If ExisteCodigoEstudiante(codigo, idEstudianteSeleccionado) Then
                MessageBox.Show("Ya existe otro estudiante con el código ingresado.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtCodigoEstudiante.Focus()
                Return
            End If

            If ExisteDniEstudiante(dni, idEstudianteSeleccionado) Then
                MessageBox.Show("Ya existe otro estudiante con el DNI ingresado.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDniEstudiante.Focus()
                Return
            End If

            Dim partes() As String = txtApellidosEstudiante.Text.Trim().Split(New Char() {" "c}, 2, StringSplitOptions.RemoveEmptyEntries)
            Dim apellidoPat As String = partes(0)
            Dim apellidoMat As String = If(partes.Length > 1, partes(1), "")

            Dim consulta As String =
                "UPDATE Estudiantes SET " &
                "CodigoEstudiante = ?, DNI = ?, ApellidoPaterno = ?, ApellidoMaterno = ?, " &
                "Nombres = ?, IdCarrera = ?, Telefono = ?, Correo = ?, Estado = ? " &
                "WHERE IdEstudiante = ?"

            ModuleEstilos.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = dni},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = apellidoPat},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = apellidoMat},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = txtNombresEstudiante.Text.Trim()},
                New OleDbParameter("@p6", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbCarreraEstudiante.SelectedValue)},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = txtTelefonoEstudiante.Text.Trim()},
                New OleDbParameter("@p8", OleDbType.VarWChar) With {.Value = txtCorreoEstudiante.Text.Trim()},
                New OleDbParameter("@p9", OleDbType.VarWChar) With {.Value = cmbEstadoEstudiante.Text},
                New OleDbParameter("@p10", OleDbType.Integer) With {.Value = idEstudianteSeleccionado}
            )

            MessageBox.Show("Estudiante modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarEstudiantes()
            PrepararNuevoEstudiante()

        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el estudiante:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarEstudiante_Click(sender As Object, e As EventArgs) Handles btnEliminarEstudiante.Click
        If idEstudianteSeleccionado = 0 Then
            MessageBox.Show("Seleccione un estudiante de la lista.", "Eliminar estudiante", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Desea eliminar el estudiante seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            ModuleEstilos.EjecutarComando(
                "DELETE FROM Estudiantes WHERE IdEstudiante = ?",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idEstudianteSeleccionado}
            )

            MessageBox.Show("Estudiante eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarEstudiantes()
            PrepararNuevoEstudiante()

        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar el estudiante." & Environment.NewLine & "Es posible que tenga matrículas o notas registradas.", "Error de eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar el estudiante:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuscarEstudiantes_Click(sender As Object, e As EventArgs) Handles btnBuscarEstudiantes.Click
        CargarEstudiantes(txtBuscarEstudiantes.Text)
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Dim criterio As String = txtCodigoEstudiante.Text.Trim()
        If String.IsNullOrWhiteSpace(criterio) Then criterio = txtDniEstudiante.Text.Trim()
        If String.IsNullOrWhiteSpace(criterio) Then
            CargarEstudiantes()
        Else
            CargarEstudiantes(criterio)
        End If
    End Sub

    Private Sub txtBuscarEstudiantes_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscarEstudiantes.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            CargarEstudiantes(txtBuscarEstudiantes.Text)
        End If
    End Sub

    Private Sub txtBuscarEstudiantes_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarEstudiantes.TextChanged
        If String.IsNullOrWhiteSpace(txtBuscarEstudiantes.Text) Then
            CargarEstudiantes()
        End If
    End Sub

#End Region

#Region "3. Docentes"

    Private Sub ConfigurarDocentes()
        cmbEspecialidad.DropDownStyle = ComboBoxStyle.DropDownList
        cmbGradoAcademico.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoDocente.DropDownStyle = ComboBoxStyle.DropDownList

        cmbEspecialidad.Items.Clear()
        cmbEspecialidad.Items.Add("Ingeniería de Sistemas")
        cmbEspecialidad.Items.Add("Matemática")
        cmbEspecialidad.Items.Add("Comunicación")
        cmbEspecialidad.Items.Add("Contabilidad")
        cmbEspecialidad.Items.Add("Administración")

        cmbGradoAcademico.Items.Clear()
        cmbGradoAcademico.Items.Add("Bachiller")
        cmbGradoAcademico.Items.Add("Licenciado")
        cmbGradoAcademico.Items.Add("Magíster")
        cmbGradoAcademico.Items.Add("Doctor")

        cmbEstadoDocente.Items.Clear()
        cmbEstadoDocente.Items.Add("Activo")
        cmbEstadoDocente.Items.Add("Inactivo")
    End Sub

    Private Sub CargarDocentes(Optional filtro As String = "")
        Try
            Dim tabla As DataTable
            Dim consultaBase As String =
                "SELECT IdDocente, DNI, Apellidos, Nombres, Especialidad, GradoAcademico, Telefono, Correo, Estado " &
                "FROM Docentes "

            If String.IsNullOrWhiteSpace(filtro) Then
                tabla = ModuleEstilos.ConsultarTabla(consultaBase & "ORDER BY IdDocente DESC")
            Else
                Dim crit As String = "%" & filtro.Trim() & "%"
                tabla = ModuleEstilos.ConsultarTabla(
                    consultaBase & "WHERE DNI LIKE ? OR Apellidos LIKE ? OR Nombres LIKE ? OR Especialidad LIKE ? ORDER BY IdDocente DESC",
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = crit}
                )
            End If

            dgvDocentes.DataSource = tabla

            If dgvDocentes.Columns.Contains("IdDocente") Then dgvDocentes.Columns("IdDocente").Visible = False
            If dgvDocentes.Columns.Contains("GradoAcademico") Then dgvDocentes.Columns("GradoAcademico").HeaderText = "Grado académico"
            If dgvDocentes.Columns.Contains("Telefono") Then dgvDocentes.Columns("Telefono").HeaderText = "Teléfono"
            lblDocentes.Text = "Total de docentes: " & tabla.Rows.Count.ToString()

        Catch ex As Exception
            lblDocentes.Text = "Total de docentes: 0"
            MessageBox.Show("No se pudieron cargar los docentes:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrepararNuevoDocente()
        idDocenteSeleccionado = 0
        txtDniDocente.Clear()
        txtApellidosDocente.Clear()
        txtNombresDocente.Clear()
        txtTelefonoDocente.Clear()
        txtCorreoDocente.Clear()
        cmbEspecialidad.SelectedIndex = -1
        cmbGradoAcademico.SelectedIndex = -1
        cmbEstadoDocente.SelectedIndex = 0
        dgvDocentes.ClearSelection()
        txtDniDocente.Focus()
    End Sub

    Private Function ValidarDocente() As Boolean
        If String.IsNullOrWhiteSpace(txtDniDocente.Text) Then
            MessageBox.Show("Ingrese el DNI del docente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDniDocente.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtApellidosDocente.Text) Then
            MessageBox.Show("Ingrese los apellidos del docente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtApellidosDocente.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtNombresDocente.Text) Then
            MessageBox.Show("Ingrese los nombres del docente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombresDocente.Focus()
            Return False
        End If
        If cmbEspecialidad.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione la especialidad.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbEspecialidad.Focus()
            Return False
        End If
        If cmbGradoAcademico.SelectedIndex = -1 Then
            MessageBox.Show("Seleccione el grado académico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbGradoAcademico.Focus()
            Return False
        End If
        If Not ModuleEstilos.EsCorreoValido(txtCorreoDocente.Text) Then
            MessageBox.Show("El formato del correo electrónico no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCorreoDocente.Focus()
            Return False
        End If
        Return True
    End Function

    Private Function ExisteDniDocente(dni As String, idExcluir As Integer) As Boolean
        Dim res As Object = ModuleEstilos.EjecutarEscalar(
            "SELECT COUNT(*) FROM Docentes WHERE DNI = ? AND IdDocente <> ?",
            New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = dni},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Private Sub btnNuevoDocent_Click(sender As Object, e As EventArgs) Handles btnNuevoDocent.Click
        PrepararNuevoDocente()
    End Sub

    Private Sub btnLimpiarDocent_Click(sender As Object, e As EventArgs) Handles btnLimpiarDocent.Click
        txtBuscarDocente.Clear()
        PrepararNuevoDocente()
        CargarDocentes()
    End Sub

    Private Sub btnGuardarDocent_Click(sender As Object, e As EventArgs) Handles btnGuardarDocent.Click
        If Not ValidarDocente() Then Return

        Dim dni As String = txtDniDocente.Text.Trim()
        Try
            If ExisteDniDocente(dni, 0) Then
                MessageBox.Show("Ya existe un docente registrado con el DNI ingresado.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDniDocente.Focus()
                Return
            End If

            Dim consulta As String =
                "INSERT INTO Docentes (DNI, Apellidos, Nombres, Especialidad, GradoAcademico, Telefono, Correo, Estado) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?, ?)"

            ModuleEstilos.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = dni},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtApellidosDocente.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = txtNombresDocente.Text.Trim()},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = cmbEspecialidad.Text},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbGradoAcademico.Text},
                New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = txtTelefonoDocente.Text.Trim()},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = txtCorreoDocente.Text.Trim()},
                New OleDbParameter("@p8", OleDbType.VarWChar) With {.Value = cmbEstadoDocente.Text}
            )

            MessageBox.Show("Docente registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarDocentes()
            PrepararNuevoDocente()

        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el docente:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvDocentes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDocentes.CellClick
        If e.RowIndex < 0 Then Return

        Try
            Dim fila As DataGridViewRow = dgvDocentes.Rows(e.RowIndex)
            idDocenteSeleccionado = Convert.ToInt32(fila.Cells("IdDocente").Value)
            txtDniDocente.Text = fila.Cells("DNI").Value.ToString()
            txtApellidosDocente.Text = fila.Cells("Apellidos").Value.ToString()
            txtNombresDocente.Text = fila.Cells("Nombres").Value.ToString()

            Dim esp As String = fila.Cells("Especialidad").Value.ToString()
            If Not String.IsNullOrWhiteSpace(esp) AndAlso Not cmbEspecialidad.Items.Contains(esp) Then
                cmbEspecialidad.Items.Add(esp)
            End If
            cmbEspecialidad.Text = esp

            Dim grado As String = fila.Cells("GradoAcademico").Value.ToString()
            If Not String.IsNullOrWhiteSpace(grado) AndAlso Not cmbGradoAcademico.Items.Contains(grado) Then
                cmbGradoAcademico.Items.Add(grado)
            End If
            cmbGradoAcademico.Text = grado

            txtTelefonoDocente.Text = fila.Cells("Telefono").Value.ToString()
            txtCorreoDocente.Text = fila.Cells("Correo").Value.ToString()
            cmbEstadoDocente.Text = fila.Cells("Estado").Value.ToString()
        Catch ex As Exception
            MessageBox.Show("No se pudo seleccionar el docente:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnModificarDocent_Click(sender As Object, e As EventArgs) Handles btnModificarDocent.Click
        If idDocenteSeleccionado = 0 Then
            MessageBox.Show("Seleccione un docente de la lista.", "Modificar docente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidarDocente() Then Return

        Dim dni As String = txtDniDocente.Text.Trim()
        Try
            If ExisteDniDocente(dni, idDocenteSeleccionado) Then
                MessageBox.Show("Ya existe otro docente registrado con el DNI ingresado.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDniDocente.Focus()
                Return
            End If

            Dim consulta As String =
                "UPDATE Docentes SET DNI = ?, Apellidos = ?, Nombres = ?, Especialidad = ?, GradoAcademico = ?, " &
                "Telefono = ?, Correo = ?, Estado = ? WHERE IdDocente = ?"

            ModuleEstilos.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = dni},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtApellidosDocente.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = txtNombresDocente.Text.Trim()},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = cmbEspecialidad.Text},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = cmbGradoAcademico.Text},
                New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = txtTelefonoDocente.Text.Trim()},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = txtCorreoDocente.Text.Trim()},
                New OleDbParameter("@p8", OleDbType.VarWChar) With {.Value = cmbEstadoDocente.Text},
                New OleDbParameter("@p9", OleDbType.Integer) With {.Value = idDocenteSeleccionado}
            )

            MessageBox.Show("Docente modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarDocentes()
            PrepararNuevoDocente()

        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el docente:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminarDocent_Click(sender As Object, e As EventArgs) Handles btnEliminarDocent.Click
        If idDocenteSeleccionado = 0 Then
            MessageBox.Show("Seleccione un docente de la lista.", "Eliminar docente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Desea eliminar el docente seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            ModuleEstilos.EjecutarComando(
                "DELETE FROM Docentes WHERE IdDocente = ?",
                New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idDocenteSeleccionado}
            )

            MessageBox.Show("Docente eliminado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarDocentes()
            PrepararNuevoDocente()

        Catch ex As OleDbException
            MessageBox.Show("No se puede eliminar el docente." & Environment.NewLine & "Es posible que tenga cursos u horarios asignados.", "Error de eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar el docente:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Guna2CircleButton4_Click(sender As Object, e As EventArgs) Handles Guna2CircleButton4.Click
        CargarDocentes(txtBuscarDocente.Text)
    End Sub

    Private Sub Guna2CircleButton3_Click(sender As Object, e As EventArgs) Handles Guna2CircleButton3.Click
        If String.IsNullOrWhiteSpace(txtDniDocente.Text) Then
            CargarDocentes()
        Else
            CargarDocentes(txtDniDocente.Text)
        End If
    End Sub

    Private Sub txtBuscarDocente_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscarDocente.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            CargarDocentes(txtBuscarDocente.Text)
        End If
    End Sub

    Private Sub txtBuscarDocente_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarDocente.TextChanged
        If String.IsNullOrWhiteSpace(txtBuscarDocente.Text) Then
            CargarDocentes()
        End If
    End Sub

#End Region

#Region "Cerrar formulario"

    Private Sub btnCerrarPersonas_Click(sender As Object, e As EventArgs) Handles btnCerrarPersonas.Click
        Me.Close()
    End Sub

#End Region

End Class
