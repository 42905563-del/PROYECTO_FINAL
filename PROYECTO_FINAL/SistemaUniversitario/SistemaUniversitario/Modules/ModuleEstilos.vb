Imports System.Data.OleDb
Imports System.Drawing
Imports System.Text.RegularExpressions
Imports Guna.UI2.WinForms

''' <summary>
''' Centraliza la paleta institucional, estilos visuales uniformes y utilidades comunes para formularios y datos.
''' </summary>
Module ModuleEstilos

    ' Paleta institucional oficial
    Public ReadOnly ColorAzulOscuro As Color = Color.FromArgb(11, 60, 120)
    Public ReadOnly ColorAzulPrincipal As Color = Color.FromArgb(18, 95, 168)
    Public ReadOnly ColorAzulBotones As Color = Color.FromArgb(22, 119, 200)
    Public ReadOnly ColorAzulHover As Color = Color.FromArgb(16, 98, 168)
    Public ReadOnly ColorAzulClaroFondo As Color = Color.FromArgb(234, 244, 252)
    Public ReadOnly ColorFondoMuyClaro As Color = Color.FromArgb(245, 250, 254)
    Public ReadOnly ColorBlanco As Color = Color.FromArgb(255, 255, 255)
    Public ReadOnly ColorGrisNeutro As Color = Color.FromArgb(102, 120, 138)
    Public ReadOnly ColorGrisBorde As Color = Color.FromArgb(214, 226, 238)
    Public ReadOnly ColorVerdeConfirmar As Color = Color.FromArgb(46, 155, 98)
    Public ReadOnly ColorRojoEliminar As Color = Color.FromArgb(201, 54, 54)
    Public ReadOnly ColorAmarilloAdvertencia As Color = Color.FromArgb(229, 169, 40)
    Public ReadOnly ColorTextoPrincipal As Color = Color.FromArgb(22, 50, 79)

    Public Enum TipoBotonSistema
        PrimarioAzul
        NeutroGris
        ConfirmarVerde
        EliminarRojo
        AdvertenciaAmarillo
    End Enum

    ''' <summary>
    ''' Aplica la estética institucional estándar a un botón Guna2Button según su acción.
    ''' </summary>
    Public Sub EstilizarBoton(boton As Guna2Button, tipo As TipoBotonSistema)
        boton.BorderRadius = 8
        boton.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        boton.Cursor = Cursors.Hand

        Select Case tipo
            Case TipoBotonSistema.PrimarioAzul
                boton.FillColor = ColorAzulBotones
                boton.ForeColor = ColorBlanco
                boton.HoverState.FillColor = ColorAzulPrincipal
                boton.PressedColor = ColorAzulOscuro
            Case TipoBotonSistema.NeutroGris
                boton.FillColor = ColorGrisNeutro
                boton.ForeColor = ColorBlanco
                boton.HoverState.FillColor = Color.FromArgb(84, 100, 116)
                boton.PressedColor = Color.FromArgb(68, 82, 96)
            Case TipoBotonSistema.ConfirmarVerde
                boton.FillColor = ColorVerdeConfirmar
                boton.ForeColor = ColorBlanco
                boton.HoverState.FillColor = Color.FromArgb(37, 130, 81)
                boton.PressedColor = Color.FromArgb(29, 105, 65)
            Case TipoBotonSistema.EliminarRojo
                boton.FillColor = ColorRojoEliminar
                boton.ForeColor = ColorBlanco
                boton.HoverState.FillColor = Color.FromArgb(172, 42, 42)
                boton.PressedColor = Color.FromArgb(145, 34, 34)
            Case TipoBotonSistema.AdvertenciaAmarillo
                boton.FillColor = ColorAmarilloAdvertencia
                boton.ForeColor = ColorTextoPrincipal
                boton.HoverState.FillColor = Color.FromArgb(212, 152, 28)
                boton.PressedColor = Color.FromArgb(188, 132, 20)
        End Select
    End Sub

    ''' <summary>
    ''' Configura propiedades visuales estándar para Guna2DataGridView.
    ''' </summary>
    Public Sub EstilizarDataGrid(dgv As Guna2DataGridView)
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.ReadOnly = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.AllowUserToResizeRows = False
        dgv.RowHeadersVisible = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.BackgroundColor = ColorBlanco
        dgv.BorderStyle = BorderStyle.FixedSingle
        dgv.GridColor = ColorGrisBorde
        dgv.ColumnHeadersHeight = 36
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.RowTemplate.Height = 32
        dgv.EnableHeadersVisualStyles = False

        dgv.ThemeStyle.HeaderStyle.BackColor = ColorAzulPrincipal
        dgv.ThemeStyle.HeaderStyle.ForeColor = ColorBlanco
        dgv.ThemeStyle.HeaderStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)

        dgv.ThemeStyle.RowsStyle.BackColor = ColorBlanco
        dgv.ThemeStyle.RowsStyle.ForeColor = ColorTextoPrincipal
        dgv.ThemeStyle.RowsStyle.Font = New Font("Segoe UI", 9.0F)
        dgv.ThemeStyle.RowsStyle.SelectionBackColor = ColorAzulClaroFondo
        dgv.ThemeStyle.RowsStyle.SelectionForeColor = ColorAzulOscuro

        dgv.ThemeStyle.AlternatingRowsStyle.BackColor = ColorFondoMuyClaro
        dgv.ThemeStyle.AlternatingRowsStyle.ForeColor = ColorTextoPrincipal
        dgv.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = ColorAzulClaroFondo
        dgv.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = ColorAzulOscuro
    End Sub

    ''' <summary>
    ''' Configura propiedades visuales estándar para un DataGridView clásico si se usa.
    ''' </summary>
    Public Sub EstilizarDataGridClasico(dgv As DataGridView)
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.ReadOnly = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.RowHeadersVisible = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.BackgroundColor = ColorBlanco
        dgv.BorderStyle = BorderStyle.FixedSingle
        dgv.GridColor = ColorGrisBorde
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersHeight = 36
        dgv.RowTemplate.Height = 32

        dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorAzulPrincipal
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = ColorBlanco
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        dgv.DefaultCellStyle.BackColor = ColorBlanco
        dgv.DefaultCellStyle.ForeColor = ColorTextoPrincipal
        dgv.DefaultCellStyle.SelectionBackColor = ColorAzulClaroFondo
        dgv.DefaultCellStyle.SelectionForeColor = ColorAzulOscuro
        dgv.DefaultCellStyle.Font = New Font("Segoe UI", 9.0F)
        dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorFondoMuyClaro
    End Sub

    ''' <summary>
    ''' Construye un encabezado institucional uniforme para formularios secundarios.
    ''' </summary>
    Public Function CrearPanelEncabezado(tituloModulo As String, subtituloModulo As String, Optional ancho As Integer = 980) As Panel
        Dim pnl As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 82,
            .BackColor = ColorAzulOscuro,
            .Width = ancho
        }

        Dim picLogo As New PictureBox With {
            .Location = New Point(16, 9),
            .Size = New Size(64, 64),
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.Transparent
        }
        Try
            picLogo.Image = My.Resources.Resources.Emblema_de_escudo_con_libro_y_laureles
        Catch
            ' Si no está disponible el recurso, continúa sin imagen
        End Try

        Dim lblTituloSistema As New Label With {
            .AutoSize = True,
            .Location = New Point(92, 8),
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(190, 222, 250),
            .Text = "SISTEMA ACADÉMICO  |  Gestión, conocimiento, mejores futuros"
        }

        Dim lblTitulo As New Label With {
            .AutoSize = True,
            .Location = New Point(90, 30),
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold),
            .ForeColor = ColorBlanco,
            .Text = tituloModulo
        }

        Dim lblSubtitulo As New Label With {
            .AutoSize = True,
            .Location = New Point(92, 57),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = ColorAzulClaroFondo,
            .Text = subtituloModulo
        }

        Dim lblLema As New Label With {
            .AutoSize = False,
            .Size = New Size(150, 62),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .Location = New Point(pnl.Width - 166, 10),
            .Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
            .ForeColor = ColorBlanco,
            .TextAlign = ContentAlignment.MiddleRight,
            .Text = "EDUCACIÓN" & Environment.NewLine & "DISCIPLINA" & Environment.NewLine & "PROGRESO"
        }

        Dim pnlSeparador As New Panel With {
            .Size = New Size(2, 54),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .Location = New Point(pnl.Width - 174, 14),
            .BackColor = Color.FromArgb(120, 175, 230)
        }

        pnl.Controls.Add(picLogo)
        pnl.Controls.Add(lblTituloSistema)
        pnl.Controls.Add(lblTitulo)
        pnl.Controls.Add(lblSubtitulo)
        pnl.Controls.Add(pnlSeparador)
        pnl.Controls.Add(lblLema)

        Return pnl
    End Function

    ''' <summary>
    ''' Construye un panel inferior estándar con versión y botón Cerrar.
    ''' </summary>
    Public Function CrearPanelInferior(btnCerrar As Guna2Button, Optional ancho As Integer = 980) As Panel
        Dim pnlInferior As New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 56,
            .BackColor = ColorFondoMuyClaro,
            .Width = ancho
        }

        Dim lineaSuperior As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 1,
            .BackColor = ColorGrisBorde
        }

        Dim lblPie As New Label With {
            .AutoSize = True,
            .Location = New Point(18, 19),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = ColorGrisNeutro,
            .Text = "Sistema de Gestión Académica v1.0.0  |  Visual Basic .NET + Microsoft Access"
        }

        EstilizarBoton(btnCerrar, TipoBotonSistema.NeutroGris)
        btnCerrar.Size = New Size(120, 36)
        btnCerrar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnCerrar.Location = New Point(pnlInferior.Width - 138, 10)
        btnCerrar.Text = "Cerrar"

        pnlInferior.Controls.Add(lineaSuperior)
        pnlInferior.Controls.Add(lblPie)
        pnlInferior.Controls.Add(btnCerrar)

        Return pnlInferior
    End Function

    ''' <summary>
    ''' Valida formato básico de correo electrónico.
    ''' </summary>
    Public Function EsCorreoValido(correo As String) As Boolean
        If String.IsNullOrWhiteSpace(correo) Then Return True
        Return Regex.IsMatch(correo.Trim(), "^[^@\s]+@[^@\s]+\.[^@\s]+$")
    End Function

    ''' <summary>
    ''' Ejecuta una consulta SELECT y devuelve un DataTable usando parámetros opcionales por posición.
    ''' </summary>
    Public Function ConsultarTabla(consulta As String, ParamArray parametros() As OleDbParameter) As DataTable
        Return RepositorioGenerico.ConsultarTabla(consulta, parametros)
    End Function

    ''' <summary>
    ''' Ejecuta una consulta escalar y devuelve el resultado.
    ''' </summary>
    Public Function EjecutarEscalar(consulta As String, ParamArray parametros() As OleDbParameter) As Object
        Return RepositorioGenerico.EjecutarEscalar(consulta, parametros)
    End Function

    ''' <summary>
    ''' Ejecuta una sentencia INSERT, UPDATE o DELETE y devuelve filas afectadas.
    ''' </summary>
    Public Function EjecutarComando(consulta As String, ParamArray parametros() As OleDbParameter) As Integer
        Return RepositorioGenerico.EjecutarComando(consulta, parametros)
    End Function

    ''' <summary>
    ''' Registra el detalle técnico en el log del sistema y muestra un mensaje amigable al usuario.
    ''' </summary>
    Public Sub MostrarErrorAmigable(modulo As String, mensajeAmigable As String, ex As Exception, Optional titulo As String = "Aviso del sistema")
        LogService.RegistrarError(modulo, ex)
        Dim textoMostrar As String = mensajeAmigable
        If ex IsNot Nothing Then
            Dim clasificado As String = ConexionBD.ObtenerMensajeAmigableError(ex, "")
            If Not String.IsNullOrWhiteSpace(clasificado) AndAlso
               (TypeOf ex Is OleDbException OrElse TypeOf ex Is InvalidOperationException OrElse TypeOf ex Is UnauthorizedAccessException) Then
                If clasificado.Contains("bloqueada") OrElse clasificado.Contains("proveedor") OrElse clasificado.Contains("permisos") OrElse clasificado.Contains("archivo") Then
                    textoMostrar = clasificado
                End If
            End If
        End If
        MessageBox.Show(textoMostrar, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ''' <summary>
    ''' Resalta suavemente botones o tarjetas al pasar el mouse.
    ''' </summary>
    Public Sub ConfigurarHoverSuave(boton As Guna2TileButton)
        If boton Is Nothing Then Return
        AddHandler boton.MouseEnter, Sub(s, e)
                                         boton.FillColor = ColorFondoMuyClaro
                                         boton.BorderColor = ColorAzulPrincipal
                                     End Sub
        AddHandler boton.MouseLeave, Sub(s, e)
                                         boton.FillColor = ColorBlanco
                                         boton.BorderColor = Color.FromArgb(226, 232, 240)
                                     End Sub
    End Sub

End Module

