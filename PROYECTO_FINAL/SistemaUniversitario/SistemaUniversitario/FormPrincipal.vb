Imports System.ComponentModel
Imports System.Data.OleDb
Imports System.Globalization

Public Class FormPrincipal

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CerrandoPorLogout As Boolean = False

    Private cargandoPrincipal As Boolean = False
    Private cmbPeriodoPrincipal As Guna.UI2.WinForms.Guna2ComboBox
    Private lblFiltroPeriodoPrincipal As Label
    Private pnlLineaDecorativa As Panel
    Private pnlBrilloDecorativo As Panel

    Private WithEvents timerEntrada As Timer
    Private WithEvents timerBrillo As Timer
    Private pasoEntrada As Integer = 0
    Private posBrillo As Integer = 0
    Private destinoLogoX As Integer = 11
    Private destinoTituloX As Integer = 108

    Private Sub FormPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ConfigurarInterfazInicial()
            InicializarSelectorPeriodo()
            InicializarAnimacionesSutiles()
            RecargarSesionYPanel()
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormPrincipal.Load", "No se pudo inicializar el panel principal.", ex)
        End Try
    End Sub

    Public Sub RecargarSesionYPanel()
        CerrandoPorLogout = False
        CargarDatosUsuario()
        CargarFechaActual()
        CargarPeriodosPrincipal()
        CargarIndicadores()
        ConfigurarPermisos()
    End Sub

    Private Sub ConfigurarInterfazInicial()
        ' Adaptabilidad al tamaño de ventana
        pnlEncabezado.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlContenido.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Label3.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label4.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblUsuarioActual.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        ' Ocultar el elemento de diseñador "Separador" y usar un separador real en Personas
        If SeparadorToolStripMenuItem IsNot Nothing Then
            SeparadorToolStripMenuItem.Visible = False
        End If
        If Not PersonasToolStripMenuItem.DropDownItems.ContainsKey("tsSepPersonas") Then
            Dim sep As New ToolStripSeparator With {.Name = "tsSepPersonas"}
            PersonasToolStripMenuItem.DropDownItems.Insert(2, sep)
        End If

        ' Agregar opción de Reporte de Asistencia de Personal de Apoyo si aún no existe
        If Not ReportesToolStripMenuItem.DropDownItems.ContainsKey("AsistenciaPersonalReportesMenuItem") Then
            Dim itemPersonal As New ToolStripMenuItem("Asistencia de personal de apoyo") With {
                .Name = "AsistenciaPersonalReportesMenuItem"
            }
            AddHandler itemPersonal.Click, Sub(s, ev) AbrirReporte("Asistencia de personal de apoyo")
            ReportesToolStripMenuItem.DropDownItems.Add(itemPersonal)
        End If

        ' Resaltado suave en botones de acceso rápido
        Dim tiles() As Guna.UI2.WinForms.Guna2TileButton = {
            btnMantenimientoper, btnMantenimientoAca, btnHorarios, btnMatricula,
            btnPagos, btnAsistencia, btnCalificaciones, btnAsistenciaPersonal
        }
        For Each tile As Guna.UI2.WinForms.Guna2TileButton In tiles
            ModuleEstilos.ConfigurarHoverSuave(tile)
        Next
    End Sub

    Private Sub InicializarSelectorPeriodo()
        If cmbPeriodoPrincipal IsNot Nothing Then Return

        lblFiltroPeriodoPrincipal = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            .ForeColor = ModuleEstilos.ColorAzulOscuro,
            .Location = New Point(420, 62),
            .Text = "Periodo KPI:"
        }

        cmbPeriodoPrincipal = New Guna.UI2.WinForms.Guna2ComboBox With {
            .Location = New Point(512, 56),
            .Size = New Size(220, 32),
            .BorderRadius = 6,
            .BorderColor = ModuleEstilos.ColorAzulPrincipal,
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F),
            .ForeColor = ModuleEstilos.ColorTextoPrincipal
        }
        AddHandler cmbPeriodoPrincipal.SelectedIndexChanged, AddressOf cmbPeriodoPrincipal_SelectedIndexChanged

        pnlContenido.Controls.Add(lblFiltroPeriodoPrincipal)
        pnlContenido.Controls.Add(cmbPeriodoPrincipal)
        lblFiltroPeriodoPrincipal.BringToFront()
        cmbPeriodoPrincipal.BringToFront()
    End Sub

    Private Sub InicializarAnimacionesSutiles()
        If pnlLineaDecorativa Is Nothing Then
            pnlLineaDecorativa = New Panel With {
                .Location = New Point(0, pnlEncabezado.Height - 3),
                .Size = New Size(pnlEncabezado.Width, 3),
                .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
                .BackColor = Color.FromArgb(30, 95, 168)
            }
            pnlBrilloDecorativo = New Panel With {
                .Location = New Point(0, 0),
                .Size = New Size(140, 3),
                .BackColor = Color.FromArgb(145, 205, 255)
            }
            pnlLineaDecorativa.Controls.Add(pnlBrilloDecorativo)
            pnlEncabezado.Controls.Add(pnlLineaDecorativa)
            pnlLineaDecorativa.BringToFront()
        End If

        destinoLogoX = 11
        destinoTituloX = 108
        PictureBox1.Left = -10
        Label1.Left = 92
        Label2.Left = 95
        Me.Opacity = 0.85
        pasoEntrada = 0

        timerEntrada = New Timer With {.Interval = 25}
        timerEntrada.Start()

        timerBrillo = New Timer With {.Interval = 50}
        timerBrillo.Start()
    End Sub

    Private Sub timerEntrada_Tick(sender As Object, e As EventArgs) Handles timerEntrada.Tick
        pasoEntrada += 1
        If Me.Opacity < 1.0 Then
            Me.Opacity = Math.Min(1.0, Me.Opacity + 0.03)
        End If
        If PictureBox1.Left < destinoLogoX Then
            PictureBox1.Left = Math.Min(destinoLogoX, PictureBox1.Left + 3)
        End If
        If Label1.Left < destinoTituloX Then
            Label1.Left = Math.Min(destinoTituloX, Label1.Left + 2)
            Label2.Left = Label1.Left + 3
        End If

        If Me.Opacity >= 1.0 AndAlso PictureBox1.Left >= destinoLogoX AndAlso Label1.Left >= destinoTituloX Then
            timerEntrada.Stop()
        End If
    End Sub

    Private Sub timerBrillo_Tick(sender As Object, e As EventArgs) Handles timerBrillo.Tick
        If pnlLineaDecorativa Is Nothing OrElse pnlBrilloDecorativo Is Nothing Then Return
        posBrillo += 6
        If posBrillo > pnlLineaDecorativa.Width Then
            posBrillo = -pnlBrilloDecorativo.Width
        End If
        pnlBrilloDecorativo.Left = posBrillo
    End Sub

    Private Sub DetenerTimers()
        If timerEntrada IsNot Nothing Then timerEntrada.Stop()
        If timerBrillo IsNot Nothing Then timerBrillo.Stop()
    End Sub

    Private Sub CargarPeriodosPrincipal()
        If cmbPeriodoPrincipal Is Nothing Then Return
        cargandoPrincipal = True
        Try
            Dim dt As New DataTable()
            dt.Columns.Add("IdPeriodo", GetType(Integer))
            dt.Columns.Add("NombrePeriodo", GetType(String))
            dt.Columns.Add("Estado", GetType(String))
            dt.Rows.Add(0, "Todos los periodos", "")

            Dim datos As DataTable = RepositorioGenerico.ConsultarTabla(
                "SELECT IdPeriodo, NombrePeriodo, Estado FROM Periodos ORDER BY IdPeriodo DESC"
            )
            Dim idxEnCurso As Integer = 0
            For Each r As DataRow In datos.Rows
                dt.Rows.Add(Convert.ToInt32(r("IdPeriodo")), r("NombrePeriodo").ToString(), r("Estado").ToString())
            Next

            cmbPeriodoPrincipal.DataSource = Nothing
            cmbPeriodoPrincipal.DisplayMember = "NombrePeriodo"
            cmbPeriodoPrincipal.ValueMember = "IdPeriodo"
            cmbPeriodoPrincipal.DataSource = dt

            For i As Integer = 0 To dt.Rows.Count - 1
                If String.Equals(dt.Rows(i)("Estado").ToString().Trim(), "En curso", StringComparison.OrdinalIgnoreCase) Then
                    idxEnCurso = i
                    Exit For
                End If
            Next
            cmbPeriodoPrincipal.SelectedIndex = idxEnCurso
        Catch ex As Exception
            LogService.RegistrarError("FormPrincipal.CargarPeriodosPrincipal", ex)
        Finally
            cargandoPrincipal = False
        End Try
    End Sub

    Private Sub cmbPeriodoPrincipal_SelectedIndexChanged(sender As Object, e As EventArgs)
        If cargandoPrincipal Then Return
        CargarIndicadores()
    End Sub

    Private Function ObtenerIdPeriodoSeleccionado() As Integer
        If cmbPeriodoPrincipal Is Nothing OrElse cmbPeriodoPrincipal.SelectedValue Is Nothing OrElse
           TypeOf cmbPeriodoPrincipal.SelectedValue Is DataRowView Then
            Return 0
        End If
        Return Convert.ToInt32(cmbPeriodoPrincipal.SelectedValue)
    End Function

    Private Sub ConfigurarPermisos()
        PersonasToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Personas)
        MantenimientoDePersonasToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Personas)
        AsistenciaPersonalDeApoyoToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.PersonalApoyo)

        AcadémicoToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Academico)

        Dim tieneHorarios As Boolean = PermisosService.TieneAccesoModulo(ModuloSistema.Horarios)
        Dim tieneMatricula As Boolean = PermisosService.TieneAccesoModulo(ModuloSistema.Matricula)
        Dim tienePagos As Boolean = PermisosService.TieneAccesoModulo(ModuloSistema.Pagos)
        Dim tieneConstancia As Boolean = PermisosService.TieneAccesoModulo(ModuloSistema.ConstanciaMatricula)

        ProcesosToolStripMenuItem.Enabled = tieneHorarios OrElse tieneMatricula OrElse tienePagos OrElse tieneConstancia
        GestiónDeHorariosToolStripMenuItem.Enabled = tieneHorarios
        RegistroDeMatrículaToolStripMenuItem.Enabled = tieneMatricula
        RegistroDePagosToolStripMenuItem.Enabled = tienePagos
        ConstanciaDeMatrículaToolStripMenuItem.Enabled = tieneConstancia

        EvaluacionToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.AsistenciaEstudiantil) OrElse
                                             PermisosService.TieneAccesoModulo(ModuloSistema.Calificaciones)
        RegistroDeAsistenciaToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.AsistenciaEstudiantil)
        RegistroDeCalificacionesToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Calificaciones)
        PromediosFinalesToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Calificaciones) OrElse
                                                    PermisosService.TieneAccesoModulo(ModuloSistema.Reportes)

        ConsultasToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.ConsultasGenerales)
        ReportesToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Reportes)
        AyudaToolStripMenuItem.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Ayuda)

        btnMantenimientoper.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Personas)
        btnMantenimientoAca.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Academico)
        btnHorarios.Enabled = tieneHorarios
        btnMatricula.Enabled = tieneMatricula
        btnPagos.Enabled = tienePagos
        btnAsistencia.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.AsistenciaEstudiantil)
        btnCalificaciones.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.Calificaciones)
        btnAsistenciaPersonal.Enabled = PermisosService.TieneAccesoModulo(ModuloSistema.PersonalApoyo)
    End Sub

    Private Sub CargarDatosUsuario()
        If Not SesionService.HaySesionActiva Then
            lblUsuarioActual.Text = "Usuario: Invitado"
        Else
            lblUsuarioActual.Text = $"Usuario: {SesionService.UsuarioActual}  |  Rol: {SesionService.RolActual}"
        End If
        lblUsuarioActual.Left = Math.Max(700, pnlContenido.ClientSize.Width - lblUsuarioActual.Width - 20)
    End Sub

    Private Sub CargarFechaActual()
        Dim cultura As New CultureInfo("es-PE")
        LblFechaActual.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy", cultura)
    End Sub

    Private Sub CargarIndicadores()
        Try
            Dim idPeriodo As Integer = ObtenerIdPeriodoSeleccionado()

            lblValorEstudiantes.Text = ObtenerCantidad(
                "SELECT COUNT(*) FROM Estudiantes WHERE Estado = 'Activo'"
            ).ToString("N0")

            If idPeriodo > 0 Then
                lblValorMatriculas.Text = ObtenerCantidad(
                    "SELECT COUNT(*) FROM Matriculas WHERE Estado = 'Confirmada' AND IdPeriodo = ?",
                    New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPeriodo}
                ).ToString("N0")

                lblValorPagos.Text = ObtenerCantidad(
                    "SELECT COUNT(*) FROM Matriculas AS M " &
                    "LEFT JOIN (SELECT IdMatricula, SUM(Monto) AS TotalPagado FROM Pagos GROUP BY IdMatricula) AS P " &
                    "ON M.IdMatricula = P.IdMatricula " &
                    "WHERE M.Estado = 'Confirmada' AND M.IdPeriodo = ? " &
                    "AND (P.TotalPagado Is Null OR P.TotalPagado < M.TotalPagar)",
                    New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPeriodo}
                ).ToString("N0")
            Else
                lblValorMatriculas.Text = ObtenerCantidad(
                    "SELECT COUNT(*) FROM Matriculas WHERE Estado = 'Confirmada'"
                ).ToString("N0")

                lblValorPagos.Text = ObtenerCantidad(
                    "SELECT COUNT(*) FROM Matriculas AS M " &
                    "LEFT JOIN (SELECT IdMatricula, SUM(Monto) AS TotalPagado FROM Pagos GROUP BY IdMatricula) AS P " &
                    "ON M.IdMatricula = P.IdMatricula " &
                    "WHERE M.Estado = 'Confirmada' AND (P.TotalPagado Is Null OR P.TotalPagado < M.TotalPagar)"
                ).ToString("N0")
            End If

            lblValorCursos.Text = ObtenerCantidad(
                "SELECT COUNT(*) FROM Cursos WHERE Estado = 'Activo'"
            ).ToString("N0")

            lblValorAsistencia.Text = ObtenerPromedioAsistencia(idPeriodo).ToString("0") & "%"
            lblValorPromedio.Text = ObtenerPromedioAcademico(idPeriodo).ToString("0.0")
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormPrincipal.CargarIndicadores", "No se pudieron actualizar los indicadores del panel principal.", ex)
        End Try
    End Sub

    Private Function ObtenerCantidad(consulta As String, ParamArray parametros() As OleDbParameter) As Integer
        Dim res As Object = RepositorioGenerico.EjecutarEscalar(consulta, parametros)
        If res Is Nothing OrElse res Is DBNull.Value Then Return 0
        Return Convert.ToInt32(res)
    End Function

    Private Function ObtenerPromedioAcademico(idPeriodo As Integer) As Double
        Dim sql As String
        Dim resultado As Object
        If idPeriodo > 0 Then
            sql = "SELECT AVG(n.Nota) FROM ((Notas n INNER JOIN DetalleMatricula dm ON n.IdDetalleMatricula = dm.IdDetalle) " &
                  "INNER JOIN Matriculas m ON dm.IdMatricula = m.IdMatricula) WHERE m.IdPeriodo = ?"
            resultado = RepositorioGenerico.EjecutarEscalar(sql, New OleDbParameter("@p1", OleDbType.Integer) With {.Value = idPeriodo})
        Else
            sql = "SELECT AVG(Nota) FROM Notas"
            resultado = RepositorioGenerico.EjecutarEscalar(sql)
        End If

        If resultado Is DBNull.Value OrElse resultado Is Nothing Then Return 0
        Return Convert.ToDouble(resultado)
    End Function

    Private Function ObtenerPromedioAsistencia(idPeriodo As Integer) As Double
        Dim total As Integer = 0
        Dim presentes As Integer = 0

        Using conexion As OleDbConnection = ConexionBD.CrearConexion()
            conexion.Open()
            Dim sql As String = "SELECT EstadoAsistencia FROM AsistenciaEstudiantil"
            If idPeriodo > 0 Then sql &= " WHERE IdPeriodo = ?"

            Using comando As New OleDbCommand(sql, conexion)
                If idPeriodo > 0 Then
                    comando.Parameters.Add("@p1", OleDbType.Integer).Value = idPeriodo
                End If
                Using lector As OleDbDataReader = comando.ExecuteReader()
                    While lector.Read()
                        total += 1
                        If String.Equals(lector("EstadoAsistencia").ToString(), "Presente", StringComparison.OrdinalIgnoreCase) Then
                            presentes += 1
                        End If
                    End While
                End Using
            End Using

            If total = 0 AndAlso idPeriodo = 0 Then
                Using comandoLegacy As New OleDbCommand("SELECT EstadoAsistencia FROM Asistencias", conexion)
                    Using lectorLegacy As OleDbDataReader = comandoLegacy.ExecuteReader()
                        While lectorLegacy.Read()
                            total += 1
                            If String.Equals(lectorLegacy("EstadoAsistencia").ToString(), "Presente", StringComparison.OrdinalIgnoreCase) Then
                                presentes += 1
                            End If
                        End While
                    End Using
                End Using
            End If
        End Using

        If total = 0 Then Return 0
        Return (presentes * 100.0) / total
    End Function

#Region "Navegación de Menús y Accesos Rápidos"

    Private Sub AbrirFormulario(modulo As ModuloSistema, nombreModulo As String, crearFormulario As Func(Of Form), Optional actualizarKpiAlCerrar As Boolean = False)
        If Not PermisosService.ValidarAccesoFormulario(modulo, nombreModulo) Then Return
        Try
            Using frm As Form = crearFormulario()
                frm.ShowDialog(Me)
            End Using
            If actualizarKpiAlCerrar Then
                CargarIndicadores()
            End If
        Catch ex As Exception
            ModuleEstilos.MostrarErrorAmigable("FormPrincipal.AbrirFormulario", $"No se pudo abrir el módulo '{nombreModulo}'.", ex)
        End Try
    End Sub

    Private Sub AbrirMantenimientoAcademico(pestana As Integer)
        AbrirFormulario(ModuloSistema.Academico, "Mantenimiento Académico", Function()
                                                                                 Dim f As New FrmMantenimientoAcademico()
                                                                                 f.PestanaInicial = pestana
                                                                                 Return f
                                                                             End Function, True)
    End Sub

    Private Sub AbrirConsultas(tipoInicial As String)
        AbrirFormulario(ModuloSistema.ConsultasGenerales, "Consultas Generales", Function()
                                                                                     Dim f As New FrmConsultas()
                                                                                     f.TipoConsultaInicial = tipoInicial
                                                                                     Return f
                                                                                 End Function)
    End Sub

    Private Sub AbrirReporte(tipoReporte As String)
        AbrirFormulario(ModuloSistema.Reportes, "Reportes", Function()
                                                                Dim f As New FrmReportes()
                                                                f.TipoReporte = tipoReporte
                                                                Return f
                                                            End Function)
    End Sub

    Private Sub InicioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InicioToolStripMenuItem.Click
        pnlContenido.Visible = True
        CargarIndicadores()
    End Sub

    Private Sub MantenimientoDePersonasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MantenimientoDePersonasToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.Personas, "Mantenimiento de Personas", Function() New FormMantenimientoPersonas(), True)
    End Sub

    Private Sub AsistenciaPersonalDeApoyoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AsistenciaPersonalDeApoyoToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.PersonalApoyo, "Asistencia de Personal de Apoyo", Function() New FrmAsistenciaPersonal())
    End Sub

    Private Sub CerrarMenúToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CerrarMenúToolStripMenuItem.Click
        PersonasToolStripMenuItem.HideDropDown()
    End Sub

    Private Sub MantenimientoAcadémicoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MantenimientoAcadémicoToolStripMenuItem.Click
        AbrirMantenimientoAcademico(0)
    End Sub

    Private Sub CarrerasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CarrerasToolStripMenuItem.Click
        AbrirMantenimientoAcademico(0)
    End Sub

    Private Sub CursosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CursosToolStripMenuItem.Click
        AbrirMantenimientoAcademico(1)
    End Sub

    Private Sub PeriodosAcadémicosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PeriodosAcadémicosToolStripMenuItem.Click
        AbrirMantenimientoAcademico(2)
    End Sub

    Private Sub AulasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AulasToolStripMenuItem.Click
        AbrirMantenimientoAcademico(3)
    End Sub

    Private Sub GestiónDeHorariosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GestiónDeHorariosToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.Horarios, "Gestión de Horarios", Function() New FrmHorarios())
    End Sub

    Private Sub RegistroDeMatrículaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDeMatrículaToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.Matricula, "Matrícula Académica", Function() New FrmMatricula(), True)
    End Sub

    Private Sub RegistroDePagosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDePagosToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.Pagos, "Registro de Pagos", Function() New FrmPagos(), True)
    End Sub

    Private Sub ConstanciaDeMatrículaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConstanciaDeMatrículaToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.ConstanciaMatricula, "Constancia de Matrícula", Function() New FrmConstanciaMatricula())
    End Sub

    Private Sub RegistroDeAsistenciaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDeAsistenciaToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.AsistenciaEstudiantil, "Control de Asistencia", Function() New FrmAsistencia(), True)
    End Sub

    Private Sub RegistroDeCalificacionesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RegistroDeCalificacionesToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.Calificaciones, "Registro de Calificaciones", Function() New FrmNotas(), True)
    End Sub

    Private Sub PromediosFinalesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PromediosFinalesToolStripMenuItem.Click
        If PermisosService.TieneAccesoModulo(ModuloSistema.Reportes) Then
            AbrirReporte("Calificaciones")
        Else
            AbrirFormulario(ModuloSistema.Calificaciones, "Promedios Finales", Function() New FrmNotas(), True)
        End If
    End Sub

    Private Sub ConsultasGeneralesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConsultasGeneralesToolStripMenuItem.Click
        AbrirConsultas("Estudiantes")
    End Sub

    Private Sub EstudiantesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EstudiantesToolStripMenuItem.Click
        AbrirConsultas("Estudiantes")
    End Sub

    Private Sub MatrículasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MatrículasToolStripMenuItem.Click
        AbrirConsultas("Matrículas")
    End Sub

    Private Sub PagosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PagosToolStripMenuItem.Click
        AbrirConsultas("Pagos")
    End Sub

    Private Sub AsistenciaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AsistenciaToolStripMenuItem.Click
        AbrirConsultas("Asistencia")
    End Sub

    Private Sub CalificacionesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CalificacionesToolStripMenuItem.Click
        AbrirConsultas("Calificaciones")
    End Sub

    Private Sub EstudiantesToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles EstudiantesToolStripMenuItem1.Click
        AbrirReporte("Estudiantes")
    End Sub

    Private Sub MatrículasToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles MatrículasToolStripMenuItem1.Click
        AbrirReporte("Matrículas")
    End Sub

    Private Sub PagosToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PagosToolStripMenuItem1.Click
        AbrirReporte("Pagos")
    End Sub

    Private Sub AsistenciaToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles AsistenciaToolStripMenuItem1.Click
        AbrirReporte("Asistencia")
    End Sub

    Private Sub CalificacionesToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles CalificacionesToolStripMenuItem1.Click
        AbrirReporte("Calificaciones")
    End Sub

    Private Sub HorariosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HorariosToolStripMenuItem.Click
        AbrirReporte("Horarios")
    End Sub

    Private Sub ManualDeUsuarioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ManualDeUsuarioToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.Ayuda, "Manual de Usuario", Function() New FrmManualUsuario())
    End Sub

    Private Sub AcercaDelSistemaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AcercaDelSistemaToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.Ayuda, "Acerca del Sistema", Function() New FrmAcercaDelSistema())
    End Sub

    Private Sub VerificarConexiónToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerificarConexiónToolStripMenuItem.Click
        AbrirFormulario(ModuloSistema.Ayuda, "Verificar Conexión", Function() New FrmVerificarConexion())
    End Sub

    Private Sub btnMantenimientoper_Click(sender As Object, e As EventArgs) Handles btnMantenimientoper.Click
        AbrirFormulario(ModuloSistema.Personas, "Mantenimiento de Personas", Function() New FormMantenimientoPersonas(), True)
    End Sub

    Private Sub btnMantenimientoAca_Click(sender As Object, e As EventArgs) Handles btnMantenimientoAca.Click
        AbrirMantenimientoAcademico(0)
    End Sub

    Private Sub btnHorarios_Click(sender As Object, e As EventArgs) Handles btnHorarios.Click
        AbrirFormulario(ModuloSistema.Horarios, "Gestión de Horarios", Function() New FrmHorarios())
    End Sub

    Private Sub btnMatricula_Click(sender As Object, e As EventArgs) Handles btnMatricula.Click
        AbrirFormulario(ModuloSistema.Matricula, "Matrícula Académica", Function() New FrmMatricula(), True)
    End Sub

    Private Sub btnPagos_Click(sender As Object, e As EventArgs) Handles btnPagos.Click
        AbrirFormulario(ModuloSistema.Pagos, "Registro de Pagos", Function() New FrmPagos(), True)
    End Sub

    Private Sub btnAsistencia_Click(sender As Object, e As EventArgs) Handles btnAsistencia.Click
        AbrirFormulario(ModuloSistema.AsistenciaEstudiantil, "Control de Asistencia", Function() New FrmAsistencia(), True)
    End Sub

    Private Sub btnCalificaciones_Click(sender As Object, e As EventArgs) Handles btnCalificaciones.Click
        AbrirFormulario(ModuloSistema.Calificaciones, "Registro de Calificaciones", Function() New FrmNotas(), True)
    End Sub

    Private Sub btnAsistenciaPersonal_Click(sender As Object, e As EventArgs) Handles btnAsistenciaPersonal.Click
        AbrirFormulario(ModuloSistema.PersonalApoyo, "Asistencia de Personal de Apoyo", Function() New FrmAsistenciaPersonal())
    End Sub

#End Region

    Private Sub CerrarSesiónToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CerrarSesiónToolStripMenuItem.Click
        Dim respuesta As DialogResult = MessageBox.Show(
            "¿Está seguro de que desea cerrar sesión?",
            "Cerrar sesión",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If respuesta = DialogResult.Yes Then
            DetenerTimers()
            SesionService.LimpiarSesion()
            CerrandoPorLogout = True
            Me.Close()
        End If
    End Sub

    Private Sub FormPrincipal_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        DetenerTimers()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles pnlContenido.Paint
    End Sub

End Class
