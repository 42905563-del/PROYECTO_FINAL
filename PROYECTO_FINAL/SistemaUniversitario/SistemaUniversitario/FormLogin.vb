Imports System.Configuration
Imports System.Data.OleDb

Public Class FormLogin

    Private Const MaxIntentosPorDefecto As Integer = 5
    Private intentosFallidos As Integer = 0
    Private bloqueadoHasta As DateTime? = Nothing
    Private formularioPrincipalActivo As FormPrincipal = Nothing

    ' Controles y temporizador para retroalimentación visual y animación sutil
    Private lblEstadoLogin As Label
    Private pnlLineaDecorativaFondo As Panel
    Private pnlLineaBrillo As Panel
    Private WithEvents timerEntrada As Timer
    Private WithEvents timerBrillo As Timer
    Private posicionBrillo As Integer = 0
    Private destinoPanelY As Integer = 141

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InicializarElementosVisuales()
        RestablecerFormulario()
        IniciarAnimacionEntrada()
    End Sub

    Private Sub InicializarElementosVisuales()
        If pnlLineaDecorativaFondo Is Nothing Then
            pnlLineaDecorativaFondo = New Panel With {
                .Location = New Point(81, 86),
                .Size = New Size(358, 3),
                .BackColor = Color.FromArgb(214, 226, 238)
            }
            pnlLineaBrillo = New Panel With {
                .Location = New Point(0, 0),
                .Size = New Size(90, 3),
                .BackColor = ModuleEstilos.ColorAzulPrincipal
            }
            pnlLineaDecorativaFondo.Controls.Add(pnlLineaBrillo)
            Panel1.Controls.Add(pnlLineaDecorativaFondo)
            pnlLineaDecorativaFondo.BringToFront()
        End If

        If lblEstadoLogin Is Nothing Then
            lblEstadoLogin = New Label With {
                .AutoSize = False,
                .Location = New Point(81, 372),
                .Size = New Size(358, 28),
                .BackColor = Color.Transparent,
                .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
                .ForeColor = ModuleEstilos.ColorAzulOscuro,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Text = String.Empty
            }
            Panel1.Controls.Add(lblEstadoLogin)
        End If

        ' Resaltado sutil al enfocar o pasar el mouse sobre el botón Ingresar (sin mover campos)
        AddHandler btnIngresar.GotFocus, Sub(s, ev) btnIngresar.FillColor = ModuleEstilos.ColorAzulPrincipal
        AddHandler btnIngresar.LostFocus, Sub(s, ev) btnIngresar.FillColor = ModuleEstilos.ColorAzulBotones

        Me.AcceptButton = btnIngresar
        Guna2TextBox2.UseSystemPasswordChar = True
        destinoPanelY = Panel1.Top
    End Sub

    Private Sub IniciarAnimacionEntrada()
        DetenerTimers()
        Me.Opacity = 0.0
        Panel1.Top = destinoPanelY + 14

        timerEntrada = New Timer With {.Interval = 20}
        timerEntrada.Start()

        timerBrillo = New Timer With {.Interval = 45}
        timerBrillo.Start()
    End Sub

    Private Sub timerEntrada_Tick(sender As Object, e As EventArgs) Handles timerEntrada.Tick
        If Me.Opacity < 1.0 Then
            Me.Opacity = Math.Min(1.0, Me.Opacity + 0.08)
        End If
        If Panel1.Top > destinoPanelY Then
            Panel1.Top = Math.Max(destinoPanelY, Panel1.Top - 2)
        End If
        If Me.Opacity >= 1.0 AndAlso Panel1.Top <= destinoPanelY Then
            timerEntrada.Stop()
        End If
    End Sub

    Private Sub timerBrillo_Tick(sender As Object, e As EventArgs) Handles timerBrillo.Tick
        If pnlLineaDecorativaFondo Is Nothing OrElse pnlLineaBrillo Is Nothing Then Return
        posicionBrillo += 4
        If posicionBrillo > pnlLineaDecorativaFondo.Width Then
            posicionBrillo = -pnlLineaBrillo.Width
        End If
        pnlLineaBrillo.Left = posicionBrillo
    End Sub

    Private Sub DetenerTimers()
        If timerEntrada IsNot Nothing Then timerEntrada.Stop()
        If timerBrillo IsNot Nothing Then timerBrillo.Stop()
    End Sub

    Public Sub MostrarParaNuevoIngreso()
        RestablecerFormulario()
        Me.Show()
        Me.BringToFront()
        IniciarAnimacionEntrada()
        Guna2TextBox1.Focus()
    End Sub

    Private Sub RestablecerFormulario()
        Guna2TextBox1.Clear()
        Guna2TextBox2.Clear()
        Guna2TextBox2.UseSystemPasswordChar = True
        If lblEstadoLogin IsNot Nothing Then
            lblEstadoLogin.Text = String.Empty
            lblEstadoLogin.ForeColor = ModuleEstilos.ColorAzulOscuro
        End If
        btnIngresar.Enabled = True
        btnIngresar.Text = "Ingresar"
        btnSalir.Enabled = True
        Me.Cursor = Cursors.Default
        Guna2TextBox1.Focus()
    End Sub

    Private Function ObtenerMaxIntentos() As Integer
        Dim maxCfg As Integer = MaxIntentosPorDefecto
        Integer.TryParse(ConfigurationManager.AppSettings("MaxIntentosLogin"), maxCfg)
        Return If(maxCfg > 0, maxCfg, MaxIntentosPorDefecto)
    End Function

    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        IniciarSesion()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        If MessageBox.Show(
            "¿Desea salir del Sistema de Gestión Académica?",
            "Salir del sistema",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        ) = DialogResult.Yes Then
            DetenerTimers()
            Application.Exit()
        End If
    End Sub

    Private Sub Guna2HtmlLabel2_Click(sender As Object, e As EventArgs) Handles Guna2HtmlLabel2.Click
        MessageBox.Show(
            "Para restablecer su contraseña, comuníquese con el Administrador del sistema o con Secretaría Académica.",
            "Recuperación de acceso",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
    End Sub

    Private Sub EstablecerEstadoCarga(cargando As Boolean, Optional mensaje As String = "")
        btnIngresar.Enabled = Not cargando
        btnSalir.Enabled = Not cargando
        Guna2TextBox1.Enabled = Not cargando
        Guna2TextBox2.Enabled = Not cargando
        btnIngresar.Text = If(cargando, "Validando...", "Ingresar")
        If lblEstadoLogin IsNot Nothing Then
            lblEstadoLogin.ForeColor = ModuleEstilos.ColorAzulPrincipal
            lblEstadoLogin.Text = mensaje
        End If
        Me.Cursor = If(cargando, Cursors.WaitCursor, Cursors.Default)
        Application.DoEvents()
    End Sub

    Private Sub IniciarSesion()
        If bloqueadoHasta.HasValue Then
            If DateTime.Now < bloqueadoHasta.Value Then
                Dim segs As Integer = Math.Max(1, CInt(Math.Ceiling((bloqueadoHasta.Value - DateTime.Now).TotalSeconds)))
                MessageBox.Show(
                    $"Se superó el número máximo de intentos fallidos. Espere {segs} segundos antes de volver a intentar.",
                    "Acceso bloqueado temporalmente",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )
                Return
            Else
                bloqueadoHasta = Nothing
                intentosFallidos = 0
            End If
        End If

        Dim nombreUsuario As String = Guna2TextBox1.Text.Trim()
        Dim contrasena As String = Guna2TextBox2.Text.Trim()

        If String.IsNullOrWhiteSpace(nombreUsuario) OrElse String.IsNullOrWhiteSpace(contrasena) Then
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

        EstablecerEstadoCarga(True, "Verificando conexión con la base de datos...")

        Try
            If Not ConexionBD.ExisteBaseDatos() Then
                EstablecerEstadoCarga(False)
                Dim elegir As DialogResult = MessageBox.Show(
                    "No se encontró la base de datos BDUniversidad.accdb en la ruta configurada:" & Environment.NewLine &
                    ConexionBD.RutaBaseDatos & Environment.NewLine & Environment.NewLine &
                    "¿Desea seleccionar manualmente el archivo BDUniversidad.accdb?",
                    "Base de datos no encontrada",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                )
                If elegir = DialogResult.Yes AndAlso ConexionBD.SeleccionarBaseDatosManual(Me) Then
                    EstablecerEstadoCarga(True, "Verificando archivo seleccionado...")
                Else
                    Return
                End If
            End If

            Dim diag As ResultadoConexion = ConexionBD.VerificarConexion()
            If Not diag.Exitoso Then
                EstablecerEstadoCarga(False)
                MessageBox.Show(
                    diag.MensajeAmigable & Environment.NewLine & Environment.NewLine & diag.Recomendacion,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                )
                Return
            End If

            If lblEstadoLogin IsNot Nothing Then
                lblEstadoLogin.Text = "Validando credenciales de usuario..."
                Application.DoEvents()
            End If

            Dim idUsuario As Integer = 0
            Dim usuarioBd As String = String.Empty
            Dim rolBd As String = String.Empty
            Dim activo As Boolean = False
            Dim claveGuardada As String = String.Empty
            Dim encontrado As Boolean = False

            Using conexion As OleDbConnection = ConexionBD.CrearConexion()
                conexion.Open()

                Dim consultaUsuario As String =
                    "SELECT IdUsuario, NombreUsuario, [Contraseña], Rol, Estado " &
                    "FROM Usuarios WHERE UCase(Trim(NombreUsuario)) = UCase(?)"

                Using cmdUsuario As New OleDbCommand(consultaUsuario, conexion)
                    cmdUsuario.Parameters.Add("@usuario", OleDbType.VarWChar).Value = nombreUsuario

                    Using lector As OleDbDataReader = cmdUsuario.ExecuteReader()
                        If lector.Read() Then
                            encontrado = True
                            idUsuario = Convert.ToInt32(lector("IdUsuario"))
                            usuarioBd = lector("NombreUsuario").ToString().Trim()
                            rolBd = lector("Rol").ToString().Trim()
                            activo = Convert.ToBoolean(lector("Estado"))
                            claveGuardada = lector("Contraseña").ToString()
                        End If
                    End Using
                End Using

                If Not encontrado Then
                    RegistrarIntentoFallido("El usuario ingresado no existe en el sistema.")
                    Guna2TextBox1.Focus()
                    Guna2TextBox1.SelectAll()
                    Return
                End If

                If Not activo Then
                    MessageBox.Show(
                        "El usuario se encuentra inactivo. Comuníquese con el administrador.",
                        "Usuario inactivo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )
                    Return
                End If

                Dim requiereMigracion As Boolean = False
                If Not SeguridadService.VerificarContrasena(contrasena, claveGuardada, requiereMigracion) Then
                    RegistrarIntentoFallido("La contraseña ingresada es incorrecta.")
                    Guna2TextBox2.Clear()
                    Guna2TextBox2.Focus()
                    Return
                End If

                ' Migración gradual: actualiza contraseñas heredadas en texto plano a hash SHA-256 con salt
                If requiereMigracion Then
                    Try
                        Dim nuevoHash As String = SeguridadService.GenerarHash(contrasena)
                        Using cmdMig As New OleDbCommand("UPDATE Usuarios SET [Contraseña] = ? WHERE IdUsuario = ?", conexion)
                            cmdMig.Parameters.Add("@p1", OleDbType.VarWChar).Value = nuevoHash
                            cmdMig.Parameters.Add("@p2", OleDbType.Integer).Value = idUsuario
                            cmdMig.ExecuteNonQuery()
                        End Using
                        LogService.RegistrarEvento("SeguridadService", $"Contraseña migrada a SHA-256 para el usuario '{usuarioBd}'.")
                    Catch exMig As Exception
                        LogService.RegistrarError("FormLogin.MigracionHash", exMig, usuarioBd)
                    End Try
                End If
            End Using

            ' Acceso válido
            intentosFallidos = 0
            bloqueadoHasta = Nothing
            SesionService.IniciarSesion(idUsuario, usuarioBd, rolBd)

            DetenerTimers()
            AbrirFormularioPrincipalUnico()

        Catch ex As OleDbException
            ModuleEstilos.MostrarErrorAmigable("FormLogin.IniciarSesion", "No se pudo validar el acceso con la base de datos.", ex, "Error de conexión")
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormLogin.IniciarSesion", "Ocurrió un problema inesperado al iniciar sesión.", ex, "Error de inicio de sesión")
        Finally
            EstablecerEstadoCarga(False, String.Empty)
        End Try
    End Sub

    Private Sub RegistrarIntentoFallido(mensajeBase As String)
        intentosFallidos += 1
        Dim maxInt As Integer = ObtenerMaxIntentos()
        Dim restantes As Integer = maxInt - intentosFallidos

        If restantes <= 0 Then
            bloqueadoHasta = DateTime.Now.AddSeconds(30)
            LogService.RegistrarEvento("FormLogin", $"Bloqueo temporal activado tras {intentosFallidos} intentos fallidos.")
            MessageBox.Show(
                "Ha superado el límite de intentos fallidos consecutivos. Por seguridad, el acceso quedará bloqueado durante 30 segundos.",
                "Límite de intentos alcanzado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
        Else
            MessageBox.Show(
                $"{mensajeBase}{Environment.NewLine}Intentos restantes antes de bloqueo temporal: {restantes}.",
                "Credenciales inválidas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
        End If
    End Sub

    Private Sub AbrirFormularioPrincipalUnico()
        ' Garantiza que no existan múltiples instancias de FormPrincipal abiertas
        For Each frmAbierto As Form In Application.OpenForms
            If TypeOf frmAbierto Is FormPrincipal AndAlso Not frmAbierto.IsDisposed Then
                Dim principalExistente As FormPrincipal = DirectCast(frmAbierto, FormPrincipal)
                principalExistente.RecargarSesionYPanel()
                Me.Hide()
                principalExistente.Show()
                principalExistente.BringToFront()
                Return
            End If
        Next

        formularioPrincipalActivo = New FormPrincipal()
        AddHandler formularioPrincipalActivo.FormClosed, Sub(s, ev)
                                                           Dim cerrandoPorLogout As Boolean = formularioPrincipalActivo IsNot Nothing AndAlso formularioPrincipalActivo.CerrandoPorLogout
                                                           formularioPrincipalActivo = Nothing
                                                           If cerrandoPorLogout Then
                                                               MostrarParaNuevoIngreso()
                                                           Else
                                                               Application.Exit()
                                                           End If
                                                       End Sub
        Me.Hide()
        formularioPrincipalActivo.Show()
    End Sub

    Private Sub Guna2TextBox2_IconRightClick(sender As Object, e As EventArgs) Handles Guna2TextBox2.IconRightClick
        Guna2TextBox2.UseSystemPasswordChar = Not Guna2TextBox2.UseSystemPasswordChar
    End Sub

    Private Sub Guna2TextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles Guna2TextBox2.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            IniciarSesion()
        End If
    End Sub

    Private Sub FormLogin_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Not Me.Visible Then
            DetenerTimers()
        End If
    End Sub

    Private Sub FormLogin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        DetenerTimers()
    End Sub

    Private Sub FormLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        DetenerTimers()
        Application.Exit()
    End Sub

End Class
