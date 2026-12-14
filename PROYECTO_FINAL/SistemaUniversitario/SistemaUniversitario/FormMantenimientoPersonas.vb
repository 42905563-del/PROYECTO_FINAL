Imports System.ComponentModel
Imports System.Data.OleDb
Imports Guna.UI2.WinForms

Public Class FormMantenimientoPersonas
    Private idUsuarioSeleccionado As Integer = 0
    Private idEstudianteSeleccionado As Integer = 0
    Private idDocenteSeleccionado As Integer = 0
    Private idPersonalSeleccionado As Integer = 0

    ' Campos adicionales de Estudiantes (FechaNacimiento, Sexo, Direccion, Distrito)
    Private dtpFechaNacimientoEst As DateTimePicker
    Private cmbSexoEst As Guna2ComboBox
    Private txtDireccionEst As Guna2TextBox
    Private txtDistritoEst As Guna2TextBox

    ' Controles de la pestaña 4: Personal de apoyo
    Private tabPersonalApoyo As TabPage
    Private txtDniPersonal As Guna2TextBox
    Private txtApellidosPersonal As Guna2TextBox
    Private txtNombresPersonal As Guna2TextBox
    Private txtCargoPersonal As Guna2TextBox
    Private txtAreaPersonal As Guna2TextBox
    Private txtTelefonoPersonal As Guna2TextBox
    Private cmbEstadoPersonal As Guna2ComboBox
    Private txtBuscarPersonalCrud As Guna2TextBox
    Private btnNuevoPersonal As Guna2Button
    Private btnGuardarPersonal As Guna2Button
    Private btnModificarPersonal As Guna2Button
    Private btnDesactivarPersonal As Guna2Button
    Private btnLimpiarPersonal As Guna2Button
    Private btnBuscarPersonalCrud As Guna2Button
    Private dgvPersonalCrud As Guna2DataGridView
    Private lblTotalPersonalCrud As Label

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property TabInicial As Integer = 0

    Private Sub FormMantenimientoPersonas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not PermisosService.ValidarAccesoFormulario(ModuloSistema.Personas, "Mantenimiento de Personas") Then
            Me.Close()
            Return
        End If

        ConfigurarLayoutAdaptable()
        AgregarCamposAdicionalesEstudiante()
        CrearPestanaPersonalApoyo()
        AplicarEstilos()

        ' 1. Usuarios
        Try
            ConfigurarUsuarios()
            CargarRoles()
            CargarEstadosUsuario()
            PrepararNuevoUsuario()
            CargarUsuarios()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.Usuarios", "No se pudo cargar la sección de usuarios.", ex)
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

        ' 4. Personal de apoyo
        ConfigurarPersonalApoyo()
        CargarPersonalApoyo()
        PrepararNuevoPersonal()

        If TabInicial >= 0 AndAlso TabInicial < TabControl1.TabCount Then
            TabControl1.SelectedIndex = TabInicial
        End If
    End Sub

    Private Sub ConfigurarLayoutAdaptable()
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.MinimumSize = New Size(1060, 760)
        Me.ClientSize = New Size(1060, 865)

        pnlEncabezado.Width = Me.ClientSize.Width - 6
        pnlEncabezado.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Label3.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label4.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label3.Location = New Point(pnlEncabezado.Width - 130, 7)
        Label4.Location = New Point(pnlEncabezado.Width - 148, -4)

        TabControl1.Width = Me.ClientSize.Width - 6
        TabControl1.Height = Me.ClientSize.Height - 155
        TabControl1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        TabPage1.Text = "Usuarios"
        TabPage2.Text = "Estudiantes"
        TabPage3.Text = "Docentes"

        dgvUsuarios.Width = TabControl1.Width - 30
        dgvUsuarios.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvEstudiantes.Width = TabControl1.Width - 30
        dgvEstudiantes.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvDocentes.Width = TabControl1.Width - 30
        dgvDocentes.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        btnCerrarPersonas.Location = New Point(Me.ClientSize.Width - 128, Me.ClientSize.Height - 54)
        btnCerrarPersonas.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
    End Sub

    Private Sub AgregarCamposAdicionalesEstudiante()
        If dtpFechaNacimientoEst IsNot Nothing Then Return

        Dim xLbl As Integer = 762
        Dim xCtrl As Integer = 858
        Dim anchoCtrl As Integer = 175

        Dim lblNac As New Label With {.AutoSize = True, .Location = New Point(xLbl, 48), .Text = "Fecha nac.:"}
        dtpFechaNacimientoEst = New DateTimePicker With {
            .Location = New Point(xCtrl, 44),
            .Size = New Size(anchoCtrl, 30),
            .Format = DateTimePickerFormat.Short,
            .Font = New Font("Segoe UI", 9.5F),
            .Value = New DateTime(2004, 1, 1)
        }

        Dim lblSexo As New Label With {.AutoSize = True, .Location = New Point(xLbl, 111), .Text = "Sexo:"}
        cmbSexoEst = New Guna2ComboBox With {
            .Location = New Point(xCtrl, 103),
            .Size = New Size(anchoCtrl, 36),
            .BorderRadius = 5,
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.5F)
        }
        cmbSexoEst.Items.AddRange(New Object() {"M", "F"})

        Dim lblDir As New Label With {.AutoSize = True, .Location = New Point(xLbl, 178), .Text = "Dirección:"}
        txtDireccionEst = New Guna2TextBox With {
            .Location = New Point(xCtrl, 170),
            .Size = New Size(anchoCtrl, 36),
            .BorderRadius = 5,
            .Font = New Font("Segoe UI", 9.0F),
            .PlaceholderText = "Domicilio actual"
        }

        Dim lblDist As New Label With {.AutoSize = True, .Location = New Point(xLbl, 238), .Text = "Distrito:"}
        txtDistritoEst = New Guna2TextBox With {
            .Location = New Point(xCtrl, 230),
            .Size = New Size(anchoCtrl, 36),
            .BorderRadius = 5,
            .Font = New Font("Segoe UI", 9.0F),
            .PlaceholderText = "Distrito"
        }

        TabPage2.Controls.AddRange(New Control() {
            lblNac, dtpFechaNacimientoEst, lblSexo, cmbSexoEst,
            lblDir, txtDireccionEst, lblDist, txtDistritoEst
        })
    End Sub

    Private Sub CrearPestanaPersonalApoyo()
        If tabPersonalApoyo IsNot Nothing Then Return

        tabPersonalApoyo = New TabPage("Personal de apoyo") With {
            .BackColor = Color.White,
            .Padding = New Padding(6)
        }

        Dim lblCabDatos As New Label With {
            .AutoSize = False,
            .Location = New Point(6, 6),
            .Size = New Size(1020, 26),
            .BackColor = Color.FromArgb(232, 241, 252),
            .Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold),
            .ForeColor = Color.Navy,
            .Text = "  Datos del personal de apoyo",
            .TextAlign = ContentAlignment.MiddleLeft
        }

        txtDniPersonal = New Guna2TextBox With {.Location = New Point(110, 46), .Size = New Size(220, 34), .BorderRadius = 5, .PlaceholderText = "8 dígitos"}
        txtApellidosPersonal = New Guna2TextBox With {.Location = New Point(110, 94), .Size = New Size(220, 34), .BorderRadius = 5}
        txtNombresPersonal = New Guna2TextBox With {.Location = New Point(110, 142), .Size = New Size(220, 34), .BorderRadius = 5}
        txtTelefonoPersonal = New Guna2TextBox With {.Location = New Point(110, 190), .Size = New Size(220, 34), .BorderRadius = 5}

        txtCargoPersonal = New Guna2TextBox With {.Location = New Point(470, 46), .Size = New Size(240, 34), .BorderRadius = 5}
        txtAreaPersonal = New Guna2TextBox With {.Location = New Point(470, 94), .Size = New Size(240, 34), .BorderRadius = 5}
        cmbEstadoPersonal = New Guna2ComboBox With {.Location = New Point(470, 142), .Size = New Size(240, 34), .BorderRadius = 5, .DropDownStyle = ComboBoxStyle.DropDownList}

        tabPersonalApoyo.Controls.AddRange(New Control() {
            lblCabDatos,
            New Label With {.AutoSize = True, .Location = New Point(18, 54), .Text = "DNI:"},
            New Label With {.AutoSize = True, .Location = New Point(18, 102), .Text = "Apellidos:"},
            New Label With {.AutoSize = True, .Location = New Point(18, 150), .Text = "Nombres:"},
            New Label With {.AutoSize = True, .Location = New Point(18, 198), .Text = "Teléfono:"},
            New Label With {.AutoSize = True, .Location = New Point(380, 54), .Text = "Cargo:"},
            New Label With {.AutoSize = True, .Location = New Point(380, 102), .Text = "Área:"},
            New Label With {.AutoSize = True, .Location = New Point(380, 150), .Text = "Estado:"},
            txtDniPersonal, txtApellidosPersonal, txtNombresPersonal, txtTelefonoPersonal,
            txtCargoPersonal, txtAreaPersonal, cmbEstadoPersonal
        })

        btnNuevoPersonal = New Guna2Button With {.Location = New Point(20, 246), .Size = New Size(118, 38), .Text = "Nuevo"}
        btnGuardarPersonal = New Guna2Button With {.Location = New Point(150, 246), .Size = New Size(118, 38), .Text = "Guardar"}
        btnModificarPersonal = New Guna2Button With {.Location = New Point(280, 246), .Size = New Size(118, 38), .Text = "Modificar"}
        btnDesactivarPersonal = New Guna2Button With {.Location = New Point(410, 246), .Size = New Size(118, 38), .Text = "Desactivar"}
        btnLimpiarPersonal = New Guna2Button With {.Location = New Point(540, 246), .Size = New Size(118, 38), .Text = "Limpiar"}

        AddHandler btnNuevoPersonal.Click, AddressOf btnNuevoPersonal_Click
        AddHandler btnGuardarPersonal.Click, AddressOf btnGuardarPersonal_Click
        AddHandler btnModificarPersonal.Click, AddressOf btnModificarPersonal_Click
        AddHandler btnDesactivarPersonal.Click, AddressOf btnDesactivarPersonal_Click
        AddHandler btnLimpiarPersonal.Click, AddressOf btnLimpiarPersonal_Click

        Dim lblLista As New Label With {
            .AutoSize = False,
            .Location = New Point(6, 300),
            .Size = New Size(1020, 26),
            .BackColor = Color.FromArgb(232, 241, 252),
            .Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold),
            .ForeColor = Color.Navy,
            .Text = "  Listado de personal de apoyo",
            .TextAlign = ContentAlignment.MiddleLeft
        }

        txtBuscarPersonalCrud = New Guna2TextBox With {
            .Location = New Point(18, 336),
            .Size = New Size(420, 32),
            .BorderRadius = 5,
            .PlaceholderText = "Buscar por DNI, apellidos, nombres, cargo o área..."
        }
        AddHandler txtBuscarPersonalCrud.TextChanged, AddressOf txtBuscarPersonalCrud_TextChanged

        btnBuscarPersonalCrud = New Guna2Button With {.Location = New Point(448, 336), .Size = New Size(110, 32), .Text = "Buscar"}
        AddHandler btnBuscarPersonalCrud.Click, AddressOf btnBuscarPersonalCrud_Click

        lblTotalPersonalCrud = New Label With {
            .AutoSize = True,
            .Location = New Point(580, 344),
            .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            .ForeColor = ModuleEstilos.ColorAzulOscuro,
            .Text = "Total de personal: 0"
        }

        dgvPersonalCrud = New Guna2DataGridView With {
            .Location = New Point(16, 380),
            .Size = New Size(TabControl1.Width - 36, 290),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        }
        AddHandler dgvPersonalCrud.CellClick, AddressOf dgvPersonalCrud_CellClick

        tabPersonalApoyo.Controls.AddRange(New Control() {
            btnNuevoPersonal, btnGuardarPersonal, btnModificarPersonal, btnDesactivarPersonal, btnLimpiarPersonal,
            lblLista, txtBuscarPersonalCrud, btnBuscarPersonalCrud, lblTotalPersonalCrud, dgvPersonalCrud
        })
        TabControl1.TabPages.Add(tabPersonalApoyo)
    End Sub

    Private Sub AplicarEstilos()
        ' Usuarios
        ModuleEstilos.EstilizarBoton(btnNuevoUsuario, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnGuardarUsuario, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnModificarUsuario, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarBoton(btnEliminarUsuario, TipoBotonSistema.EliminarRojo)
        ModuleEstilos.EstilizarBoton(btnLimpiarUsuario, TipoBotonSistema.NeutroGris)
        btnNuevoUsuario.Text = "Nuevo"
        btnGuardarUsuario.Text = "Guardar"
        btnModificarUsuario.Text = "Modificar"
        btnEliminarUsuario.Text = "Desactivar"
        btnLimpiarUsuario.Text = "Limpiar"
        ModuleEstilos.EstilizarDataGrid(dgvUsuarios)

        ' Estudiantes
        ModuleEstilos.EstilizarBoton(btnNuevoEstudiante, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnGuardarEstudiante, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnModificarEstudiante, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarBoton(btnEliminarEstudiante, TipoBotonSistema.EliminarRojo)
        ModuleEstilos.EstilizarBoton(btnLimpiarEstu, TipoBotonSistema.NeutroGris)
        btnNuevoEstudiante.Text = "Nuevo"
        btnGuardarEstudiante.Text = "Guardar"
        btnModificarEstudiante.Text = "Modificar"
        btnEliminarEstudiante.Text = "Desactivar"
        btnLimpiarEstu.Text = "Limpiar"
        ModuleEstilos.EstilizarDataGrid(dgvEstudiantes)

        ' Docentes
        ModuleEstilos.EstilizarBoton(btnNuevoDocent, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnGuardarDocent, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnModificarDocent, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarBoton(btnEliminarDocent, TipoBotonSistema.EliminarRojo)
        ModuleEstilos.EstilizarBoton(btnLimpiarDocent, TipoBotonSistema.NeutroGris)
        btnNuevoDocent.Text = "Nuevo"
        btnGuardarDocent.Text = "Guardar"
        btnModificarDocent.Text = "Modificar"
        btnEliminarDocent.Text = "Desactivar"
        btnLimpiarDocent.Text = "Limpiar"
        ModuleEstilos.EstilizarDataGrid(dgvDocentes)

        ' Personal de apoyo
        ModuleEstilos.EstilizarBoton(btnNuevoPersonal, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnGuardarPersonal, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarBoton(btnModificarPersonal, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarBoton(btnDesactivarPersonal, TipoBotonSistema.EliminarRojo)
        ModuleEstilos.EstilizarBoton(btnLimpiarPersonal, TipoBotonSistema.NeutroGris)
        ModuleEstilos.EstilizarBoton(btnBuscarPersonalCrud, TipoBotonSistema.PrimarioAzul)
        ModuleEstilos.EstilizarDataGrid(dgvPersonalCrud)

        ' Botón cerrar externo
        ModuleEstilos.EstilizarBoton(btnCerrarPersonas, TipoBotonSistema.NeutroGris)
        btnCerrarPersonas.Text = "Cerrar"
    End Sub

#Region "1. Usuarios"

    Private Sub ConfigurarUsuarios()
        txtContraseña.UseSystemPasswordChar = True
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoUsuario.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Private Sub CargarRoles()
        cmbRol.Items.Clear()
        cmbRol.Items.AddRange(New Object() {"Administrador", "Secretaría", "Docente", "Estudiante"})
        cmbRol.SelectedIndex = -1
    End Sub

    Private Sub CargarEstadosUsuario()
        cmbEstadoUsuario.Items.Clear()
        cmbEstadoUsuario.Items.AddRange(New Object() {"Activo", "Inactivo"})
        cmbEstadoUsuario.SelectedIndex = 0
    End Sub

    Private Sub CargarUsuarios()
        Try
            If Not ConexionBD.ExisteBaseDatos() Then
                MessageBox.Show("No se encontró la base de datos en:" & Environment.NewLine & ConexionBD.RutaBaseDatos, "Base de datos no encontrada", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim consulta As String =
                "SELECT IdUsuario, NombreUsuario, Rol, Estado, FechaRegistro " &
                "FROM Usuarios ORDER BY IdUsuario DESC"

            Dim tabla As DataTable = RepositorioGenerico.ConsultarTabla(consulta)
            dgvUsuarios.DataSource = tabla
            FormatearTablaUsuarios()
            lblTotalUsuarios.Text = "Total de usuarios: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.CargarUsuarios", "No se pudieron cargar los usuarios.", ex)
        End Try
    End Sub

    Private Sub FormatearTablaUsuarios()
        If dgvUsuarios.Columns.Contains("IdUsuario") Then dgvUsuarios.Columns("IdUsuario").Visible = False
        If dgvUsuarios.Columns.Contains("NombreUsuario") Then dgvUsuarios.Columns("NombreUsuario").HeaderText = "Nombre de usuario"
        If dgvUsuarios.Columns.Contains("Rol") Then dgvUsuarios.Columns("Rol").HeaderText = "Rol"
        If dgvUsuarios.Columns.Contains("Estado") Then dgvUsuarios.Columns("Estado").HeaderText = "Activo"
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

            If MessageBox.Show("¿Desea guardar el nuevo usuario?", "Confirmar guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return
            End If

            Dim estado As Boolean = (cmbEstadoUsuario.Text = "Activo")
            Dim claveHash As String = SeguridadService.GenerarHash(txtContraseña.Text)
            Dim consulta As String =
                "INSERT INTO Usuarios (NombreUsuario, [Contraseña], Rol, Estado, FechaRegistro) " &
                "VALUES (?, ?, ?, ?, ?)"

            RepositorioGenerico.EjecutarComando(
                consulta,
                New OleDbParameter("@NombreUsuario", OleDbType.VarWChar) With {.Value = txtNombreusuario.Text.Trim()},
                New OleDbParameter("@Contraseña", OleDbType.VarWChar) With {.Value = claveHash},
                New OleDbParameter("@Rol", OleDbType.VarWChar) With {.Value = cmbRol.Text},
                New OleDbParameter("@Estado", OleDbType.Boolean) With {.Value = estado},
                New OleDbParameter("@FechaRegistro", OleDbType.Date) With {.Value = dtpFechaRegistro.Value.Date}
            )

            MessageBox.Show("Usuario registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarUsuarios()
            PrepararNuevoUsuario()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.GuardarUsuario", "No se pudo guardar el usuario.", ex)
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

            txtContraseña.Clear()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.SeleccionarUsuario", "No se pudo seleccionar el usuario.", ex)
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
            If String.IsNullOrWhiteSpace(txtContraseña.Text) Then
                RepositorioGenerico.EjecutarComando(
                    "UPDATE Usuarios SET NombreUsuario = ?, Rol = ?, Estado = ?, FechaRegistro = ? WHERE IdUsuario = ?",
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = txtNombreusuario.Text.Trim()},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = cmbRol.Text},
                    New OleDbParameter("@p3", OleDbType.Boolean) With {.Value = estado},
                    New OleDbParameter("@p4", OleDbType.Date) With {.Value = dtpFechaRegistro.Value.Date},
                    New OleDbParameter("@p5", OleDbType.Integer) With {.Value = idUsuarioSeleccionado}
                )
            Else
                Dim claveHash As String = SeguridadService.GenerarHash(txtContraseña.Text)
                RepositorioGenerico.EjecutarComando(
                    "UPDATE Usuarios SET NombreUsuario = ?, [Contraseña] = ?, Rol = ?, Estado = ?, FechaRegistro = ? WHERE IdUsuario = ?",
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = txtNombreusuario.Text.Trim()},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = claveHash},
                    New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = cmbRol.Text},
                    New OleDbParameter("@p4", OleDbType.Boolean) With {.Value = estado},
                    New OleDbParameter("@p5", OleDbType.Date) With {.Value = dtpFechaRegistro.Value.Date},
                    New OleDbParameter("@p6", OleDbType.Integer) With {.Value = idUsuarioSeleccionado}
                )
            End If

            MessageBox.Show("Usuario modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarUsuarios()
            PrepararNuevoUsuario()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.ModificarUsuario", "No se pudo modificar el usuario.", ex)
        End Try
    End Sub

    Private Sub btnEliminarUsuario_Click(sender As Object, e As EventArgs) Handles btnEliminarUsuario.Click
        If idUsuarioSeleccionado = 0 Then
            MessageBox.Show("Seleccione un usuario de la lista.", "Desactivar usuario", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If idUsuarioSeleccionado = SesionService.IdUsuarioActual Then
            MessageBox.Show("No puede desactivar el usuario con el que está conectado.", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Desea desactivar lógicamente el usuario seleccionado (Estado = Inactivo)?", "Confirmar desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            RepositorioGenerico.CambiarEstadoLogicoBooleano("Usuarios", "IdUsuario", idUsuarioSeleccionado, False)
            MessageBox.Show("Usuario desactivado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarUsuarios()
            PrepararNuevoUsuario()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.DesactivarUsuario", "No se pudo desactivar el usuario.", ex)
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
                "FROM Usuarios WHERE NombreUsuario LIKE ? OR Rol LIKE ? ORDER BY IdUsuario DESC"

            Dim tabla As DataTable = RepositorioGenerico.ConsultarTabla(
                consulta,
                New OleDbParameter("@NombreUsuario", OleDbType.VarWChar) With {.Value = criterio},
                New OleDbParameter("@Rol", OleDbType.VarWChar) With {.Value = criterio}
            )

            dgvUsuarios.DataSource = tabla
            FormatearTablaUsuarios()
            lblTotalUsuarios.Text = "Total de usuarios: " & tabla.Rows.Count.ToString()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.BuscarUsuarios", "No se pudo realizar la búsqueda de usuarios.", ex)
        End Try
    End Sub

    Private Function ExisteNombreUsuario(nombreUsuario As String, idExcluir As Integer) As Boolean
        Return RepositorioGenerico.ExisteDuplicadoTexto("Usuarios", "NombreUsuario", nombreUsuario, "IdUsuario", idExcluir)
    End Function

#End Region

#Region "2. Estudiantes"

    Private Sub ConfigurarEstudiantes()
        cmbCarreraEstudiante.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoEstudiante.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoEstudiante.Items.Clear()
        cmbEstadoEstudiante.Items.AddRange(New Object() {"Activo", "Inactivo"})
    End Sub

    Private Sub CargarCarreras()
        Try
            Dim tabla As DataTable = RepositorioGenerico.ConsultarTabla("SELECT IdCarrera, NombreCarrera FROM Carreras ORDER BY NombreCarrera")
            cmbCarreraEstudiante.DataSource = tabla
            cmbCarreraEstudiante.DisplayMember = "NombreCarrera"
            cmbCarreraEstudiante.ValueMember = "IdCarrera"
            cmbCarreraEstudiante.SelectedIndex = -1
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.CargarCarreras", "No se pudieron cargar las carreras.", ex)
        End Try
    End Sub

    Private Sub CargarEstudiantes(Optional filtro As String = "")
        Try
            Dim tabla As DataTable
            Dim consultaBase As String =
                "SELECT E.IdEstudiante, E.CodigoEstudiante, E.DNI, " &
                "(E.ApellidoPaterno & ' ' & E.ApellidoMaterno) AS Apellidos, " &
                "E.Nombres, C.NombreCarrera, E.Telefono, E.Correo, E.FechaNacimiento, E.Sexo, E.Direccion, E.Distrito, E.Estado " &
                "FROM Estudiantes AS E " &
                "LEFT JOIN Carreras AS C ON E.IdCarrera = C.IdCarrera "

            If String.IsNullOrWhiteSpace(filtro) Then
                tabla = RepositorioGenerico.ConsultarTabla(consultaBase & "ORDER BY E.IdEstudiante DESC")
            Else
                Dim crit As String = "%" & filtro.Trim() & "%"
                Dim consultaFiltro As String = consultaBase &
                    "WHERE E.CodigoEstudiante LIKE ? OR E.DNI LIKE ? OR " &
                    "E.ApellidoPaterno LIKE ? OR E.ApellidoMaterno LIKE ? OR " &
                    "E.Nombres LIKE ? OR C.NombreCarrera LIKE ? " &
                    "ORDER BY E.IdEstudiante DESC"
                tabla = RepositorioGenerico.ConsultarTabla(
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
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.CargarEstudiantes", "No se pudieron cargar los estudiantes.", ex)
        End Try
    End Sub

    Private Sub FormatearTablaEstudiantes()
        If dgvEstudiantes.Columns.Contains("IdEstudiante") Then dgvEstudiantes.Columns("IdEstudiante").Visible = False
        If dgvEstudiantes.Columns.Contains("CodigoEstudiante") Then dgvEstudiantes.Columns("CodigoEstudiante").HeaderText = "Código"
        If dgvEstudiantes.Columns.Contains("NombreCarrera") Then dgvEstudiantes.Columns("NombreCarrera").HeaderText = "Carrera"
        If dgvEstudiantes.Columns.Contains("Telefono") Then dgvEstudiantes.Columns("Telefono").HeaderText = "Teléfono"
        If dgvEstudiantes.Columns.Contains("FechaNacimiento") Then
            dgvEstudiantes.Columns("FechaNacimiento").HeaderText = "F. Nac."
            dgvEstudiantes.Columns("FechaNacimiento").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
        If dgvEstudiantes.Columns.Contains("Direccion") Then dgvEstudiantes.Columns("Direccion").HeaderText = "Dirección"
    End Sub

    Private Sub PrepararNuevoEstudiante()
        idEstudianteSeleccionado = 0
        txtCodigoEstudiante.Clear()
        txtDniEstudiante.Clear()
        txtApellidosEstudiante.Clear()
        txtNombresEstudiante.Clear()
        txtTelefonoEstudiante.Clear()
        txtCorreoEstudiante.Clear()
        If txtDireccionEst IsNot Nothing Then txtDireccionEst.Clear()
        If txtDistritoEst IsNot Nothing Then txtDistritoEst.Clear()
        If dtpFechaNacimientoEst IsNot Nothing Then dtpFechaNacimientoEst.Value = New DateTime(2004, 1, 1)
        If cmbSexoEst IsNot Nothing AndAlso cmbSexoEst.Items.Count > 0 Then cmbSexoEst.SelectedIndex = 0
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
        If String.IsNullOrWhiteSpace(txtDniEstudiante.Text) OrElse txtDniEstudiante.Text.Trim().Length < 8 Then
            MessageBox.Show("Ingrese un DNI válido (mínimo 8 caracteres).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
        If dtpFechaNacimientoEst IsNot Nothing AndAlso dtpFechaNacimientoEst.Value.Date > DateTime.Today Then
            MessageBox.Show("La fecha de nacimiento no puede ser futura.", "Validación de fecha", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpFechaNacimientoEst.Focus()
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
        Return RepositorioGenerico.ExisteDuplicadoTexto("Estudiantes", "CodigoEstudiante", codigo, "IdEstudiante", idExcluir)
    End Function

    Private Function ExisteDniEstudiante(dni As String, idExcluir As Integer) As Boolean
        Return RepositorioGenerico.ExisteDuplicadoTexto("Estudiantes", "DNI", dni, "IdEstudiante", idExcluir)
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

            If MessageBox.Show("¿Desea guardar el registro del estudiante?", "Confirmar guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return
            End If

            Dim partes() As String = txtApellidosEstudiante.Text.Trim().Split(New Char() {" "c}, 2, StringSplitOptions.RemoveEmptyEntries)
            Dim apellidoPat As String = partes(0)
            Dim apellidoMat As String = If(partes.Length > 1, partes(1), "")

            Dim consulta As String =
                "INSERT INTO Estudiantes " &
                "(CodigoEstudiante, DNI, ApellidoPaterno, ApellidoMaterno, Nombres, FechaNacimiento, Sexo, Telefono, Correo, Direccion, Distrito, IdCarrera, FechaIngreso, Estado) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"

            RepositorioGenerico.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = dni},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = apellidoPat},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = apellidoMat},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = txtNombresEstudiante.Text.Trim()},
                New OleDbParameter("@p6", OleDbType.Date) With {.Value = dtpFechaNacimientoEst.Value.Date},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = If(cmbSexoEst.SelectedIndex >= 0, cmbSexoEst.Text, "M")},
                New OleDbParameter("@p8", OleDbType.VarWChar) With {.Value = txtTelefonoEstudiante.Text.Trim()},
                New OleDbParameter("@p9", OleDbType.VarWChar) With {.Value = txtCorreoEstudiante.Text.Trim()},
                New OleDbParameter("@p10", OleDbType.VarWChar) With {.Value = txtDireccionEst.Text.Trim()},
                New OleDbParameter("@p11", OleDbType.VarWChar) With {.Value = txtDistritoEst.Text.Trim()},
                New OleDbParameter("@p12", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbCarreraEstudiante.SelectedValue)},
                New OleDbParameter("@p13", OleDbType.Date) With {.Value = DateTime.Now.Date},
                New OleDbParameter("@p14", OleDbType.VarWChar) With {.Value = cmbEstadoEstudiante.Text}
            )

            MessageBox.Show("Estudiante registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarEstudiantes()
            PrepararNuevoEstudiante()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.GuardarEstudiante", "No se pudo guardar el estudiante.", ex)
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

            If dgvEstudiantes.Columns.Contains("FechaNacimiento") AndAlso Not IsDBNull(fila.Cells("FechaNacimiento").Value) Then
                dtpFechaNacimientoEst.Value = Convert.ToDateTime(fila.Cells("FechaNacimiento").Value)
            End If
            If dgvEstudiantes.Columns.Contains("Sexo") AndAlso Not IsDBNull(fila.Cells("Sexo").Value) Then
                cmbSexoEst.Text = fila.Cells("Sexo").Value.ToString()
            End If
            If dgvEstudiantes.Columns.Contains("Direccion") Then
                txtDireccionEst.Text = If(IsDBNull(fila.Cells("Direccion").Value), "", fila.Cells("Direccion").Value.ToString())
            End If
            If dgvEstudiantes.Columns.Contains("Distrito") Then
                txtDistritoEst.Text = If(IsDBNull(fila.Cells("Distrito").Value), "", fila.Cells("Distrito").Value.ToString())
            End If
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.SeleccionarEstudiante", "No se pudo seleccionar el estudiante.", ex)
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
                "Nombres = ?, FechaNacimiento = ?, Sexo = ?, IdCarrera = ?, Telefono = ?, Correo = ?, Direccion = ?, Distrito = ?, Estado = ? " &
                "WHERE IdEstudiante = ?"

            RepositorioGenerico.EjecutarComando(
                consulta,
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = codigo},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = dni},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = apellidoPat},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = apellidoMat},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = txtNombresEstudiante.Text.Trim()},
                New OleDbParameter("@p6", OleDbType.Date) With {.Value = dtpFechaNacimientoEst.Value.Date},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = If(cmbSexoEst.SelectedIndex >= 0, cmbSexoEst.Text, "M")},
                New OleDbParameter("@p8", OleDbType.Integer) With {.Value = Convert.ToInt32(cmbCarreraEstudiante.SelectedValue)},
                New OleDbParameter("@p9", OleDbType.VarWChar) With {.Value = txtTelefonoEstudiante.Text.Trim()},
                New OleDbParameter("@p10", OleDbType.VarWChar) With {.Value = txtCorreoEstudiante.Text.Trim()},
                New OleDbParameter("@p11", OleDbType.VarWChar) With {.Value = txtDireccionEst.Text.Trim()},
                New OleDbParameter("@p12", OleDbType.VarWChar) With {.Value = txtDistritoEst.Text.Trim()},
                New OleDbParameter("@p13", OleDbType.VarWChar) With {.Value = cmbEstadoEstudiante.Text},
                New OleDbParameter("@p14", OleDbType.Integer) With {.Value = idEstudianteSeleccionado}
            )

            MessageBox.Show("Estudiante modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarEstudiantes()
            PrepararNuevoEstudiante()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.ModificarEstudiante", "No se pudo modificar el estudiante.", ex)
        End Try
    End Sub

    Private Sub btnEliminarEstudiante_Click(sender As Object, e As EventArgs) Handles btnEliminarEstudiante.Click
        If idEstudianteSeleccionado = 0 Then
            MessageBox.Show("Seleccione un estudiante de la lista.", "Desactivar estudiante", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Desea desactivar lógicamente el estudiante seleccionado (Estado = Inactivo)?", "Confirmar desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            RepositorioGenerico.CambiarEstadoLogicoTexto("Estudiantes", "IdEstudiante", idEstudianteSeleccionado, "Inactivo")
            MessageBox.Show("Estudiante desactivado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarEstudiantes()
            PrepararNuevoEstudiante()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.DesactivarEstudiante", "No se pudo desactivar el estudiante.", ex)
        End Try
    End Sub

    Private Sub btnBuscarEstudiantes_Click(sender As Object, e As EventArgs) Handles btnBuscarEstudiantes.Click
        CargarEstudiantes(txtBuscarEstudiantes.Text)
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Dim criterio As String = txtCodigoEstudiante.Text.Trim()
        If String.IsNullOrWhiteSpace(criterio) Then criterio = txtDniEstudiante.Text.Trim()
        CargarEstudiantes(criterio)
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
        cmbEspecialidad.Items.AddRange(New Object() {
            "Ingeniería de Sistemas", "Programación y bases de datos", "Matemática", "Matemática aplicada",
            "Comunicación", "Contabilidad", "Contabilidad financiera", "Administración", "Diseño digital"
        })

        cmbGradoAcademico.Items.Clear()
        cmbGradoAcademico.Items.AddRange(New Object() {"Bachiller", "Licenciado", "Magíster", "Doctor", "MBA"})

        cmbEstadoDocente.Items.Clear()
        cmbEstadoDocente.Items.AddRange(New Object() {"Activo", "Inactivo"})
    End Sub

    Private Sub CargarDocentes(Optional filtro As String = "")
        Try
            Dim tabla As DataTable
            Dim consultaBase As String =
                "SELECT IdDocente, DNI, Apellidos, Nombres, Especialidad, GradoAcademico, Telefono, Correo, Estado " &
                "FROM Docentes "

            If String.IsNullOrWhiteSpace(filtro) Then
                tabla = RepositorioGenerico.ConsultarTabla(consultaBase & "ORDER BY IdDocente DESC")
            Else
                Dim crit As String = "%" & filtro.Trim() & "%"
                tabla = RepositorioGenerico.ConsultarTabla(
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
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.CargarDocentes", "No se pudieron cargar los docentes.", ex)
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
        Return RepositorioGenerico.ExisteDuplicadoTexto("Docentes", "DNI", dni, "IdDocente", idExcluir)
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

            If MessageBox.Show("¿Desea guardar el registro del docente?", "Confirmar guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return
            End If

            Dim consulta As String =
                "INSERT INTO Docentes (DNI, Apellidos, Nombres, Especialidad, GradoAcademico, Telefono, Correo, Estado) " &
                "VALUES (?, ?, ?, ?, ?, ?, ?, ?)"

            RepositorioGenerico.EjecutarComando(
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
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.GuardarDocente", "No se pudo guardar el docente.", ex)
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
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.SeleccionarDocente", "No se pudo seleccionar el docente.", ex)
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

            RepositorioGenerico.EjecutarComando(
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
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.ModificarDocente", "No se pudo modificar el docente.", ex)
        End Try
    End Sub

    Private Sub btnEliminarDocent_Click(sender As Object, e As EventArgs) Handles btnEliminarDocent.Click
        If idDocenteSeleccionado = 0 Then
            MessageBox.Show("Seleccione un docente de la lista.", "Desactivar docente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Desea desactivar lógicamente el docente seleccionado (Estado = Inactivo)?", "Confirmar desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            RepositorioGenerico.CambiarEstadoLogicoTexto("Docentes", "IdDocente", idDocenteSeleccionado, "Inactivo")
            MessageBox.Show("Docente desactivado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarDocentes()
            PrepararNuevoDocente()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.DesactivarDocente", "No se pudo desactivar el docente.", ex)
        End Try
    End Sub

    Private Sub Guna2CircleButton4_Click(sender As Object, e As EventArgs) Handles Guna2CircleButton4.Click
        CargarDocentes(txtBuscarDocente.Text)
    End Sub

    Private Sub Guna2CircleButton3_Click(sender As Object, e As EventArgs) Handles Guna2CircleButton3.Click
        CargarDocentes(txtDniDocente.Text)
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

#Region "4. Personal de apoyo"

    Private Sub ConfigurarPersonalApoyo()
        cmbEstadoPersonal.Items.Clear()
        cmbEstadoPersonal.Items.AddRange(New Object() {"Activo", "Inactivo"})
        cmbEstadoPersonal.SelectedIndex = 0
    End Sub

    Private Sub CargarPersonalApoyo(Optional filtro As String = "")
        Try
            Dim sqlBase As String =
                "SELECT IdPersonal, DNI, Apellidos, Nombres, Cargo, Area, Telefono, Estado FROM PersonalApoyo "
            Dim dt As DataTable
            If String.IsNullOrWhiteSpace(filtro) Then
                dt = RepositorioGenerico.ConsultarTabla(sqlBase & "ORDER BY IdPersonal DESC")
            Else
                Dim crit As String = "%" & filtro.Trim() & "%"
                dt = RepositorioGenerico.ConsultarTabla(
                    sqlBase & "WHERE DNI LIKE ? OR Apellidos LIKE ? OR Nombres LIKE ? OR Cargo LIKE ? OR Area LIKE ? ORDER BY IdPersonal DESC",
                    New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = crit},
                    New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = crit}
                )
            End If

            dgvPersonalCrud.DataSource = dt
            If dgvPersonalCrud.Columns.Contains("IdPersonal") Then dgvPersonalCrud.Columns("IdPersonal").Visible = False
            If dgvPersonalCrud.Columns.Contains("Area") Then dgvPersonalCrud.Columns("Area").HeaderText = "Área"
            If dgvPersonalCrud.Columns.Contains("Telefono") Then dgvPersonalCrud.Columns("Telefono").HeaderText = "Teléfono"
            lblTotalPersonalCrud.Text = "Total de personal: " & dt.Rows.Count.ToString()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.CargarPersonalApoyo", "No se pudo cargar el personal de apoyo.", ex)
        End Try
    End Sub

    Private Sub PrepararNuevoPersonal()
        idPersonalSeleccionado = 0
        txtDniPersonal.Clear()
        txtApellidosPersonal.Clear()
        txtNombresPersonal.Clear()
        txtCargoPersonal.Clear()
        txtAreaPersonal.Clear()
        txtTelefonoPersonal.Clear()
        cmbEstadoPersonal.SelectedIndex = 0
        dgvPersonalCrud.ClearSelection()
        txtDniPersonal.Focus()
    End Sub

    Private Function ValidarPersonalApoyo() As Boolean
        If String.IsNullOrWhiteSpace(txtDniPersonal.Text) Then
            MessageBox.Show("Ingrese el DNI del personal.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDniPersonal.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtApellidosPersonal.Text) OrElse String.IsNullOrWhiteSpace(txtNombresPersonal.Text) Then
            MessageBox.Show("Ingrese apellidos y nombres del personal.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtCargoPersonal.Text) OrElse String.IsNullOrWhiteSpace(txtAreaPersonal.Text) Then
            MessageBox.Show("Ingrese cargo y área del personal.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub btnNuevoPersonal_Click(sender As Object, e As EventArgs)
        PrepararNuevoPersonal()
    End Sub

    Private Sub btnLimpiarPersonal_Click(sender As Object, e As EventArgs)
        txtBuscarPersonalCrud.Clear()
        PrepararNuevoPersonal()
        CargarPersonalApoyo()
    End Sub

    Private Sub btnBuscarPersonalCrud_Click(sender As Object, e As EventArgs)
        CargarPersonalApoyo(txtBuscarPersonalCrud.Text)
    End Sub

    Private Sub txtBuscarPersonalCrud_TextChanged(sender As Object, e As EventArgs)
        CargarPersonalApoyo(txtBuscarPersonalCrud.Text)
    End Sub

    Private Sub btnGuardarPersonal_Click(sender As Object, e As EventArgs)
        If Not ValidarPersonalApoyo() Then Return
        Dim dni As String = txtDniPersonal.Text.Trim()
        Try
            If RepositorioGenerico.ExisteDuplicadoTexto("PersonalApoyo", "DNI", dni, "IdPersonal", 0) Then
                MessageBox.Show("Ya existe un personal de apoyo con ese DNI.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDniPersonal.Focus()
                Return
            End If

            If MessageBox.Show("¿Desea guardar el registro de personal de apoyo?", "Confirmar guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return
            End If

            RepositorioGenerico.EjecutarComando(
                "INSERT INTO PersonalApoyo (DNI, Nombres, Apellidos, Cargo, Area, Telefono, Estado) VALUES (?, ?, ?, ?, ?, ?, ?)",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = dni},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtNombresPersonal.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = txtApellidosPersonal.Text.Trim()},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = txtCargoPersonal.Text.Trim()},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = txtAreaPersonal.Text.Trim()},
                New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = txtTelefonoPersonal.Text.Trim()},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = cmbEstadoPersonal.Text}
            )
            MessageBox.Show("Personal de apoyo registrado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarPersonalApoyo()
            PrepararNuevoPersonal()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.GuardarPersonal", "No se pudo guardar el personal de apoyo.", ex)
        End Try
    End Sub

    Private Sub btnModificarPersonal_Click(sender As Object, e As EventArgs)
        If idPersonalSeleccionado = 0 Then
            MessageBox.Show("Seleccione un registro de la lista.", "Modificar personal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidarPersonalApoyo() Then Return
        Dim dni As String = txtDniPersonal.Text.Trim()
        Try
            If RepositorioGenerico.ExisteDuplicadoTexto("PersonalApoyo", "DNI", dni, "IdPersonal", idPersonalSeleccionado) Then
                MessageBox.Show("Ya existe otro personal de apoyo con ese DNI.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtDniPersonal.Focus()
                Return
            End If

            RepositorioGenerico.EjecutarComando(
                "UPDATE PersonalApoyo SET DNI = ?, Nombres = ?, Apellidos = ?, Cargo = ?, Area = ?, Telefono = ?, Estado = ? WHERE IdPersonal = ?",
                New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = dni},
                New OleDbParameter("@p2", OleDbType.VarWChar) With {.Value = txtNombresPersonal.Text.Trim()},
                New OleDbParameter("@p3", OleDbType.VarWChar) With {.Value = txtApellidosPersonal.Text.Trim()},
                New OleDbParameter("@p4", OleDbType.VarWChar) With {.Value = txtCargoPersonal.Text.Trim()},
                New OleDbParameter("@p5", OleDbType.VarWChar) With {.Value = txtAreaPersonal.Text.Trim()},
                New OleDbParameter("@p6", OleDbType.VarWChar) With {.Value = txtTelefonoPersonal.Text.Trim()},
                New OleDbParameter("@p7", OleDbType.VarWChar) With {.Value = cmbEstadoPersonal.Text},
                New OleDbParameter("@p8", OleDbType.Integer) With {.Value = idPersonalSeleccionado}
            )
            MessageBox.Show("Personal de apoyo modificado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarPersonalApoyo()
            PrepararNuevoPersonal()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.ModificarPersonal", "No se pudo modificar el personal de apoyo.", ex)
        End Try
    End Sub

    Private Sub btnDesactivarPersonal_Click(sender As Object, e As EventArgs)
        If idPersonalSeleccionado = 0 Then
            MessageBox.Show("Seleccione un registro de la lista.", "Desactivar personal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("¿Desea desactivar lógicamente este integrante del personal de apoyo (Estado = Inactivo)?", "Confirmar desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If
        Try
            RepositorioGenerico.CambiarEstadoLogicoTexto("PersonalApoyo", "IdPersonal", idPersonalSeleccionado, "Inactivo")
            MessageBox.Show("Personal de apoyo desactivado correctamente.", "Proceso completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarPersonalApoyo()
            PrepararNuevoPersonal()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.DesactivarPersonal", "No se pudo desactivar el personal de apoyo.", ex)
        End Try
    End Sub

    Private Sub dgvPersonalCrud_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Try
            Dim fila As DataGridViewRow = dgvPersonalCrud.Rows(e.RowIndex)
            idPersonalSeleccionado = Convert.ToInt32(fila.Cells("IdPersonal").Value)
            txtDniPersonal.Text = fila.Cells("DNI").Value.ToString()
            txtApellidosPersonal.Text = fila.Cells("Apellidos").Value.ToString()
            txtNombresPersonal.Text = fila.Cells("Nombres").Value.ToString()
            txtCargoPersonal.Text = fila.Cells("Cargo").Value.ToString()
            txtAreaPersonal.Text = fila.Cells("Area").Value.ToString()
            txtTelefonoPersonal.Text = If(IsDBNull(fila.Cells("Telefono").Value), "", fila.Cells("Telefono").Value.ToString())
            cmbEstadoPersonal.Text = fila.Cells("Estado").Value.ToString()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormMantenimientoPersonas.SeleccionarPersonal", "No se pudo seleccionar el registro.", ex)
        End Try
    End Sub

#End Region

#Region "Cerrar formulario"

    Private Sub btnCerrarPersonas_Click(sender As Object, e As EventArgs) Handles btnCerrarPersonas.Click
        Me.Close()
    End Sub

#End Region

End Class
