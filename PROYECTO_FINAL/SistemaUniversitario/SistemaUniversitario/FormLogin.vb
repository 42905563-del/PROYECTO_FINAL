Imports System.Data.OleDb

Public Class FormLogin

    Private Sub FormLogin_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        Guna2TextBox1.Clear()
        Guna2TextBox2.Clear()

        Guna2TextBox2.UseSystemPasswordChar = True
        Me.AcceptButton = btnIngresar

        Guna2TextBox1.Focus()

    End Sub

    Private Sub btnIngresar_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnIngresar.Click

        IniciarSesion()

    End Sub

    Private Sub btnSalir_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSalir.Click

        If MessageBox.Show(
            "¿Desea salir del Sistema de Gestión Académica?",
            "Salir del sistema",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        ) = DialogResult.Yes Then

            Application.Exit()

        End If

    End Sub

    Private Sub Guna2HtmlLabel2_Click(
        sender As Object,
        e As EventArgs
    ) Handles Guna2HtmlLabel2.Click

        MessageBox.Show(
            "Para restablecer su contraseña, comuníquese con el Administrador del sistema o con Secretaría Académica.",
            "Recuperación de acceso",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

    End Sub

    Private Sub IniciarSesion()

        Dim nombreUsuario As String = Guna2TextBox1.Text.Trim()
        Dim contraseña As String = Guna2TextBox2.Text.Trim()

        If String.IsNullOrWhiteSpace(nombreUsuario) OrElse
           String.IsNullOrWhiteSpace(contraseña) Then

            MessageBox.Show(
                "Por favor, ingrese usuario y contraseña.",
                "Campos incompletos",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            If String.IsNullOrWhiteSpace(nombreUsuario) Then
                Guna2TextBox1.Focus()
            Else
                Guna2TextBox2.Focus()
            End If

            Return

        End If

        If Not ModuleConexion.ExisteBaseDatos() Then
            MessageBox.Show(
                "No se encontró la base de datos en:" & Environment.NewLine &
                ModuleConexion.RutaBaseDatos,
                "Base de datos no encontrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
            Return
        End If

        If Not ModuleConexion.ProbarConexion() Then
            MessageBox.Show(
                ModuleConexion.ObtenerMensajeDiagnosticoConexion(),
                "Error de conexión",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
            Return
        End If

        Try
            Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
                conexion.Open()

                ' Verificar primero si el usuario existe y su estado para brindar mensajes claros
                Dim consultaUsuario As String =
                    "SELECT IdUsuario, NombreUsuario, [Contraseña], Rol, Estado " &
                    "FROM Usuarios WHERE NombreUsuario = ?"

                Using cmdUsuario As New OleDbCommand(consultaUsuario, conexion)
                    cmdUsuario.Parameters.Add("@usuario", OleDbType.VarWChar).Value = nombreUsuario

                    Using lector As OleDbDataReader = cmdUsuario.ExecuteReader()
                        If Not lector.Read() Then
                            MessageBox.Show(
                                "El usuario ingresado no existe en el sistema.",
                                "Usuario no encontrado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            )
                            Guna2TextBox1.Focus()
                            Guna2TextBox1.SelectAll()
                            Return
                        End If

                        Dim activo As Boolean = Convert.ToBoolean(lector("Estado"))
                        If Not activo Then
                            MessageBox.Show(
                                "El usuario se encuentra inactivo. Comuníquese con el administrador.",
                                "Usuario inactivo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            )
                            Return
                        End If

                        Dim claveGuardada As String = lector("Contraseña").ToString()
                        If Not String.Equals(claveGuardada, contraseña, StringComparison.Ordinal) Then
                            MessageBox.Show(
                                "La contraseña ingresada es incorrecta.",
                                "Contraseña incorrecta",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            )
                            Guna2TextBox2.Clear()
                            Guna2TextBox2.Focus()
                            Return
                        End If

                        ' Guardar la sesión en ModuleSesion
                        ModuleSesion.IdUsuarioActual = Convert.ToInt32(lector("IdUsuario"))
                        ModuleSesion.NombreUsuarioActual = lector("NombreUsuario").ToString()
                        ModuleSesion.RolUsuarioActual = lector("Rol").ToString()
                    End Using
                End Using
            End Using

            Dim formularioPrincipal As New FormPrincipal()
            Me.Hide()
            formularioPrincipal.Show()

        Catch ex As OleDbException
            MessageBox.Show(
                "No se pudo acceder a la base de datos:" & Environment.NewLine & Environment.NewLine & ex.Message,
                "Error de Access",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        Catch ex As Exception
            MessageBox.Show(
                "Ocurrió un error inesperado:" & Environment.NewLine & Environment.NewLine & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try

    End Sub

    Private Sub Guna2TextBox2_IconRightClick(
        sender As Object,
        e As EventArgs
    ) Handles Guna2TextBox2.IconRightClick

        Guna2TextBox2.UseSystemPasswordChar = Not Guna2TextBox2.UseSystemPasswordChar

    End Sub

    Private Sub Guna2TextBox2_KeyDown(
        sender As Object,
        e As KeyEventArgs
    ) Handles Guna2TextBox2.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            IniciarSesion()
        End If

    End Sub

    Private Sub FormLogin_FormClosed(
        sender As Object,
        e As FormClosedEventArgs
    ) Handles Me.FormClosed

        Application.Exit()

    End Sub

End Class
