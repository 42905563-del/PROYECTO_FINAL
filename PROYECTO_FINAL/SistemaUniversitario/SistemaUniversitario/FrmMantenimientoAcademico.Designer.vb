<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMantenimientoAcademico
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMantenimientoAcademico))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As DataGridViewCellStyle = New DataGridViewCellStyle()

        pnlEncabezado = New Panel()
        PictureBox1 = New PictureBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()

        pnlInferior = New Panel()
        btnCerrarAcademico = New Guna.UI2.WinForms.Guna2Button()

        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        TabPage2 = New TabPage()
        TabPage3 = New TabPage()
        TabPage4 = New TabPage()

        ' Carreras controls
        lblTituloDatosCarreras = New Label()
        lblCodigoCarrera = New Label()
        txtCodigoCarrera = New Guna.UI2.WinForms.Guna2TextBox()
        lblNombreCarrera = New Label()
        txtNombreCarrera = New Guna.UI2.WinForms.Guna2TextBox()
        lblDuracionCarrera = New Label()
        nudDuracionCarrera = New Guna.UI2.WinForms.Guna2NumericUpDown()
        lblModalidadCarrera = New Label()
        cmbModalidad = New Guna.UI2.WinForms.Guna2ComboBox()
        lblTurnoCarrera = New Label()
        cmbTurno = New Guna.UI2.WinForms.Guna2ComboBox()
        lblEstadoCarrera = New Label()
        cmbEstadoCarrera = New Guna.UI2.WinForms.Guna2ComboBox()
        btnNuevaCarrera = New Guna.UI2.WinForms.Guna2Button()
        btnGuardarCarrera = New Guna.UI2.WinForms.Guna2Button()
        btnModificarCarrera = New Guna.UI2.WinForms.Guna2Button()
        btnEliminarCarrera = New Guna.UI2.WinForms.Guna2Button()
        btnLimpiarCarrera = New Guna.UI2.WinForms.Guna2Button()
        lblListadoCarreras = New Label()
        txtBuscarCarrera = New Guna.UI2.WinForms.Guna2TextBox()
        btnBuscarCarrera = New Guna.UI2.WinForms.Guna2CircleButton()
        lblTotalCarreras = New Label()
        dgvCarreras = New Guna.UI2.WinForms.Guna2DataGridView()

        ' Cursos controls
        lblTituloDatosCursos = New Label()
        lblCodigoCurso = New Label()
        txtCodigoCurso = New Guna.UI2.WinForms.Guna2TextBox()
        lblNombreCurso = New Label()
        txtNombreCurso = New Guna.UI2.WinForms.Guna2TextBox()
        lblCarreraCurso = New Label()
        cmbCarreraCurso = New Guna.UI2.WinForms.Guna2ComboBox()
        lblCicloCurso = New Label()
        nudCicloCurso = New Guna.UI2.WinForms.Guna2NumericUpDown()
        lblCreditosCurso = New Label()
        nudCreditosCurso = New Guna.UI2.WinForms.Guna2NumericUpDown()
        lblHorasSemanales = New Label()
        nudHorasSemanales = New Guna.UI2.WinForms.Guna2NumericUpDown()
        lblTipoCurso = New Label()
        cmbTipoCurso = New Guna.UI2.WinForms.Guna2ComboBox()
        lblEstadoCurso = New Label()
        cmbEstadoCurso = New Guna.UI2.WinForms.Guna2ComboBox()
        btnNuevoCurso = New Guna.UI2.WinForms.Guna2Button()
        btnGuardarCurso = New Guna.UI2.WinForms.Guna2Button()
        btnModificarCurso = New Guna.UI2.WinForms.Guna2Button()
        btnEliminarCurso = New Guna.UI2.WinForms.Guna2Button()
        btnLimpiarCurso = New Guna.UI2.WinForms.Guna2Button()
        lblListadoCursos = New Label()
        txtBuscarCurso = New Guna.UI2.WinForms.Guna2TextBox()
        btnBuscarCurso = New Guna.UI2.WinForms.Guna2CircleButton()
        lblTotalCursos = New Label()
        dgvCursos = New Guna.UI2.WinForms.Guna2DataGridView()

        ' Periodos controls
        lblTituloDatosPeriodos = New Label()
        lblNombrePeriodo = New Label()
        txtNombrePeriodo = New Guna.UI2.WinForms.Guna2TextBox()
        lblFechaInicioPeriodo = New Label()
        dtpFechaInicioPeriodo = New DateTimePicker()
        lblFechaFinPeriodo = New Label()
        dtpFechaFinPeriodo = New DateTimePicker()
        lblFechaLimiteMatricula = New Label()
        dtpFechaLimiteMatricula = New DateTimePicker()
        lblEstadoPeriodo = New Label()
        cmbEstadoPeriodo = New Guna.UI2.WinForms.Guna2ComboBox()
        btnNuevoPeriodo = New Guna.UI2.WinForms.Guna2Button()
        btnGuardarPeriodo = New Guna.UI2.WinForms.Guna2Button()
        btnModificarPeriodo = New Guna.UI2.WinForms.Guna2Button()
        btnEliminarPeriodo = New Guna.UI2.WinForms.Guna2Button()
        btnLimpiarPeriodo = New Guna.UI2.WinForms.Guna2Button()
        lblListadoPeriodos = New Label()
        txtBuscarPeriodo = New Guna.UI2.WinForms.Guna2TextBox()
        btnBuscarPeriodo = New Guna.UI2.WinForms.Guna2CircleButton()
        lblTotalPeriodos = New Label()
        dgvPeriodos = New Guna.UI2.WinForms.Guna2DataGridView()

        ' Aulas controls
        lblTituloDatosAulas = New Label()
        lblCodigoAula = New Label()
        txtCodigoAula = New Guna.UI2.WinForms.Guna2TextBox()
        lblDescripcionAula = New Label()
        txtDescripcionAula = New Guna.UI2.WinForms.Guna2TextBox()
        lblCapacidadAula = New Label()
        nudCapacidadAula = New Guna.UI2.WinForms.Guna2NumericUpDown()
        lblTipoAula = New Label()
        cmbTipoAula = New Guna.UI2.WinForms.Guna2ComboBox()
        lblEstadoAula = New Label()
        cmbEstadoAula = New Guna.UI2.WinForms.Guna2ComboBox()
        btnNuevaAula = New Guna.UI2.WinForms.Guna2Button()
        btnGuardarAula = New Guna.UI2.WinForms.Guna2Button()
        btnModificarAula = New Guna.UI2.WinForms.Guna2Button()
        btnEliminarAula = New Guna.UI2.WinForms.Guna2Button()
        btnLimpiarAula = New Guna.UI2.WinForms.Guna2Button()
        lblListadoAulas = New Label()
        txtBuscarAula = New Guna.UI2.WinForms.Guna2TextBox()
        btnBuscarAula = New Guna.UI2.WinForms.Guna2CircleButton()
        lblTotalAulas = New Label()
        dgvAulas = New Guna.UI2.WinForms.Guna2DataGridView()

        pnlEncabezado.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        pnlInferior.SuspendLayout()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(nudDuracionCarrera, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvCarreras, ComponentModel.ISupportInitialize).BeginInit()
        TabPage2.SuspendLayout()
        CType(nudCicloCurso, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudCreditosCurso, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudHorasSemanales, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvCursos, ComponentModel.ISupportInitialize).BeginInit()
        TabPage3.SuspendLayout()
        CType(dgvPeriodos, ComponentModel.ISupportInitialize).BeginInit()
        TabPage4.SuspendLayout()
        CType(nudCapacidadAula, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvAulas, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()

        '
        ' pnlEncabezado
        '
        pnlEncabezado.BackColor = Color.FromArgb(234, 244, 252)
        pnlEncabezado.Controls.Add(PictureBox1)
        pnlEncabezado.Controls.Add(Label4)
        pnlEncabezado.Controls.Add(Label3)
        pnlEncabezado.Controls.Add(Label2)
        pnlEncabezado.Controls.Add(Label1)
        pnlEncabezado.Dock = DockStyle.Top
        pnlEncabezado.Location = New Point(0, 0)
        pnlEncabezado.Name = "pnlEncabezado"
        pnlEncabezado.Size = New Size(824, 76)
        pnlEncabezado.TabIndex = 0

        '
        ' PictureBox1
        '
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(12, 4)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(76, 68)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False

        '
        ' Label1
        '
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(11, 60, 120)
        Label1.Location = New Point(100, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(295, 25)
        Label1.TabIndex = 1
        Label1.Text = "MANTENIMIENTO ACADÉMICO"

        '
        ' Label2
        '
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.5F)
        Label2.ForeColor = Color.FromArgb(22, 50, 79)
        Label2.Location = New Point(102, 42)
        Label2.Name = "Label2"
        Label2.Size = New Size(330, 17)
        Label2.TabIndex = 2
        Label2.Text = "Gestiona carreras, cursos, periodos académicos y aulas"

        '
        ' Label4
        '
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.ForeColor = Color.FromArgb(18, 95, 168)
        Label4.Location = New Point(682, 2)
        Label4.Name = "Label4"
        Label4.Size = New Size(10, 72)
        Label4.TabIndex = 3
        Label4.Text = "|" & vbCrLf & "|" & vbCrLf & "|" & vbCrLf & "|"

        '
        ' Label3
        '
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 11.5F, FontStyle.Bold)
        Label3.ForeColor = Color.FromArgb(11, 60, 120)
        Label3.Location = New Point(698, 8)
        Label3.Name = "Label3"
        Label3.Size = New Size(105, 60)
        Label3.TabIndex = 4
        Label3.Text = "EDUCACIÓN" & vbCrLf & "DISCIPLINA" & vbCrLf & "PROGRESO"

        '
        ' pnlInferior
        '
        pnlInferior.BackColor = Color.FromArgb(234, 244, 252)
        pnlInferior.Controls.Add(btnCerrarAcademico)
        pnlInferior.Dock = DockStyle.Bottom
        pnlInferior.Location = New Point(0, 716)
        pnlInferior.Name = "pnlInferior"
        pnlInferior.Size = New Size(824, 54)
        pnlInferior.TabIndex = 2

        '
        ' btnCerrarAcademico
        '
        btnCerrarAcademico.BorderRadius = 6
        btnCerrarAcademico.Cursor = Cursors.Hand
        btnCerrarAcademico.FillColor = Color.FromArgb(102, 120, 138)
        btnCerrarAcademico.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnCerrarAcademico.ForeColor = Color.White
        btnCerrarAcademico.Location = New Point(696, 7)
        btnCerrarAcademico.Name = "btnCerrarAcademico"
        btnCerrarAcademico.Size = New Size(116, 40)
        btnCerrarAcademico.TabIndex = 0
        btnCerrarAcademico.Text = "Cerrar"

        '
        ' TabControl1
        '
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Controls.Add(TabPage3)
        TabControl1.Controls.Add(TabPage4)
        TabControl1.Font = New Font("Segoe UI", 10F)
        TabControl1.Location = New Point(12, 84)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(800, 624)
        TabControl1.TabIndex = 1

        ' ==========================================
        ' TAB 1: CARRERAS
        ' ==========================================
        TabPage1.BackColor = Color.White
        TabPage1.Controls.Add(lblTituloDatosCarreras)
        TabPage1.Controls.Add(lblCodigoCarrera)
        TabPage1.Controls.Add(txtCodigoCarrera)
        TabPage1.Controls.Add(lblNombreCarrera)
        TabPage1.Controls.Add(txtNombreCarrera)
        TabPage1.Controls.Add(lblDuracionCarrera)
        TabPage1.Controls.Add(nudDuracionCarrera)
        TabPage1.Controls.Add(lblModalidadCarrera)
        TabPage1.Controls.Add(cmbModalidad)
        TabPage1.Controls.Add(lblTurnoCarrera)
        TabPage1.Controls.Add(cmbTurno)
        TabPage1.Controls.Add(lblEstadoCarrera)
        TabPage1.Controls.Add(cmbEstadoCarrera)
        TabPage1.Controls.Add(btnNuevaCarrera)
        TabPage1.Controls.Add(btnGuardarCarrera)
        TabPage1.Controls.Add(btnModificarCarrera)
        TabPage1.Controls.Add(btnEliminarCarrera)
        TabPage1.Controls.Add(btnLimpiarCarrera)
        TabPage1.Controls.Add(lblListadoCarreras)
        TabPage1.Controls.Add(txtBuscarCarrera)
        TabPage1.Controls.Add(btnBuscarCarrera)
        TabPage1.Controls.Add(lblTotalCarreras)
        TabPage1.Controls.Add(dgvCarreras)
        TabPage1.ForeColor = Color.FromArgb(22, 50, 79)
        TabPage1.Location = New Point(4, 28)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(6)
        TabPage1.Size = New Size(792, 592)
        TabPage1.TabIndex = 0
        TabPage1.Text = "   Carreras   "

        lblTituloDatosCarreras.BackColor = Color.FromArgb(234, 244, 252)
        lblTituloDatosCarreras.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblTituloDatosCarreras.ForeColor = Color.FromArgb(11, 60, 120)
        lblTituloDatosCarreras.Location = New Point(10, 8)
        lblTituloDatosCarreras.Name = "lblTituloDatosCarreras"
        lblTituloDatosCarreras.Size = New Size(770, 26)
        lblTituloDatosCarreras.TabIndex = 0
        lblTituloDatosCarreras.Text = "  Datos de la carrera"
        lblTituloDatosCarreras.TextAlign = ContentAlignment.MiddleLeft

        lblCodigoCarrera.AutoSize = True
        lblCodigoCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        lblCodigoCarrera.Location = New Point(14, 48)
        lblCodigoCarrera.Name = "lblCodigoCarrera"
        lblCodigoCarrera.Text = "Código de carrera:"

        txtCodigoCarrera.BorderColor = Color.FromArgb(18, 95, 168)
        txtCodigoCarrera.BorderRadius = 5
        txtCodigoCarrera.Font = New Font("Segoe UI", 9.5F)
        txtCodigoCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        txtCodigoCarrera.Location = New Point(150, 42)
        txtCodigoCarrera.Name = "txtCodigoCarrera"
        txtCodigoCarrera.PlaceholderText = "Ej. C001"
        txtCodigoCarrera.Size = New Size(220, 34)
        txtCodigoCarrera.TabIndex = 1

        lblNombreCarrera.AutoSize = True
        lblNombreCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        lblNombreCarrera.Location = New Point(14, 92)
        lblNombreCarrera.Name = "lblNombreCarrera"
        lblNombreCarrera.Text = "Nombre de carrera:"

        txtNombreCarrera.BorderColor = Color.FromArgb(18, 95, 168)
        txtNombreCarrera.BorderRadius = 5
        txtNombreCarrera.Font = New Font("Segoe UI", 9.5F)
        txtNombreCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        txtNombreCarrera.Location = New Point(150, 86)
        txtNombreCarrera.Name = "txtNombreCarrera"
        txtNombreCarrera.PlaceholderText = "Nombre completo de la carrera"
        txtNombreCarrera.Size = New Size(220, 34)
        txtNombreCarrera.TabIndex = 2

        lblDuracionCarrera.AutoSize = True
        lblDuracionCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        lblDuracionCarrera.Location = New Point(14, 136)
        lblDuracionCarrera.Name = "lblDuracionCarrera"
        lblDuracionCarrera.Text = "Duración (ciclos):"

        nudDuracionCarrera.BackColor = Color.White
        nudDuracionCarrera.BorderColor = Color.FromArgb(18, 95, 168)
        nudDuracionCarrera.BorderRadius = 5
        nudDuracionCarrera.Font = New Font("Segoe UI", 9.5F)
        nudDuracionCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        nudDuracionCarrera.Location = New Point(150, 130)
        nudDuracionCarrera.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        nudDuracionCarrera.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        nudDuracionCarrera.Name = "nudDuracionCarrera"
        nudDuracionCarrera.Size = New Size(220, 34)
        nudDuracionCarrera.TabIndex = 3
        nudDuracionCarrera.Value = New Decimal(New Integer() {6, 0, 0, 0})

        lblModalidadCarrera.AutoSize = True
        lblModalidadCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        lblModalidadCarrera.Location = New Point(405, 48)
        lblModalidadCarrera.Name = "lblModalidadCarrera"
        lblModalidadCarrera.Text = "Modalidad:"

        cmbModalidad.BackColor = Color.Transparent
        cmbModalidad.BorderColor = Color.FromArgb(18, 95, 168)
        cmbModalidad.BorderRadius = 5
        cmbModalidad.DrawMode = DrawMode.OwnerDrawFixed
        cmbModalidad.DropDownStyle = ComboBoxStyle.DropDownList
        cmbModalidad.Font = New Font("Segoe UI", 9.5F)
        cmbModalidad.ForeColor = Color.FromArgb(22, 50, 79)
        cmbModalidad.ItemHeight = 28
        cmbModalidad.Location = New Point(525, 42)
        cmbModalidad.Name = "cmbModalidad"
        cmbModalidad.Size = New Size(245, 34)
        cmbModalidad.TabIndex = 4

        lblTurnoCarrera.AutoSize = True
        lblTurnoCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        lblTurnoCarrera.Location = New Point(405, 92)
        lblTurnoCarrera.Name = "lblTurnoCarrera"
        lblTurnoCarrera.Text = "Turno:"

        cmbTurno.BackColor = Color.Transparent
        cmbTurno.BorderColor = Color.FromArgb(18, 95, 168)
        cmbTurno.BorderRadius = 5
        cmbTurno.DrawMode = DrawMode.OwnerDrawFixed
        cmbTurno.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTurno.Font = New Font("Segoe UI", 9.5F)
        cmbTurno.ForeColor = Color.FromArgb(22, 50, 79)
        cmbTurno.ItemHeight = 28
        cmbTurno.Location = New Point(525, 86)
        cmbTurno.Name = "cmbTurno"
        cmbTurno.Size = New Size(245, 34)
        cmbTurno.TabIndex = 5

        lblEstadoCarrera.AutoSize = True
        lblEstadoCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstadoCarrera.Location = New Point(405, 136)
        lblEstadoCarrera.Name = "lblEstadoCarrera"
        lblEstadoCarrera.Text = "Estado:"

        cmbEstadoCarrera.BackColor = Color.Transparent
        cmbEstadoCarrera.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstadoCarrera.BorderRadius = 5
        cmbEstadoCarrera.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstadoCarrera.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoCarrera.Font = New Font("Segoe UI", 9.5F)
        cmbEstadoCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstadoCarrera.ItemHeight = 28
        cmbEstadoCarrera.Location = New Point(525, 130)
        cmbEstadoCarrera.Name = "cmbEstadoCarrera"
        cmbEstadoCarrera.Size = New Size(245, 34)
        cmbEstadoCarrera.TabIndex = 6

        btnNuevaCarrera.BorderRadius = 6
        btnNuevaCarrera.Cursor = Cursors.Hand
        btnNuevaCarrera.FillColor = Color.FromArgb(18, 95, 168)
        btnNuevaCarrera.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnNuevaCarrera.ForeColor = Color.White
        btnNuevaCarrera.Location = New Point(14, 186)
        btnNuevaCarrera.Name = "btnNuevaCarrera"
        btnNuevaCarrera.Size = New Size(136, 40)
        btnNuevaCarrera.TabIndex = 7
        btnNuevaCarrera.Text = "Nuevo"

        btnGuardarCarrera.BorderRadius = 6
        btnGuardarCarrera.Cursor = Cursors.Hand
        btnGuardarCarrera.FillColor = Color.FromArgb(46, 155, 98)
        btnGuardarCarrera.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnGuardarCarrera.ForeColor = Color.White
        btnGuardarCarrera.Location = New Point(168, 186)
        btnGuardarCarrera.Name = "btnGuardarCarrera"
        btnGuardarCarrera.Size = New Size(136, 40)
        btnGuardarCarrera.TabIndex = 8
        btnGuardarCarrera.Text = "Guardar"

        btnModificarCarrera.BorderRadius = 6
        btnModificarCarrera.Cursor = Cursors.Hand
        btnModificarCarrera.FillColor = Color.FromArgb(22, 119, 200)
        btnModificarCarrera.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnModificarCarrera.ForeColor = Color.White
        btnModificarCarrera.Location = New Point(322, 186)
        btnModificarCarrera.Name = "btnModificarCarrera"
        btnModificarCarrera.Size = New Size(136, 40)
        btnModificarCarrera.TabIndex = 9
        btnModificarCarrera.Text = "Modificar"

        btnEliminarCarrera.BorderRadius = 6
        btnEliminarCarrera.Cursor = Cursors.Hand
        btnEliminarCarrera.FillColor = Color.FromArgb(201, 54, 54)
        btnEliminarCarrera.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnEliminarCarrera.ForeColor = Color.White
        btnEliminarCarrera.Location = New Point(476, 186)
        btnEliminarCarrera.Name = "btnEliminarCarrera"
        btnEliminarCarrera.Size = New Size(136, 40)
        btnEliminarCarrera.TabIndex = 10
        btnEliminarCarrera.Text = "Eliminar"

        btnLimpiarCarrera.BorderRadius = 6
        btnLimpiarCarrera.Cursor = Cursors.Hand
        btnLimpiarCarrera.FillColor = Color.FromArgb(102, 120, 138)
        btnLimpiarCarrera.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnLimpiarCarrera.ForeColor = Color.White
        btnLimpiarCarrera.Location = New Point(630, 186)
        btnLimpiarCarrera.Name = "btnLimpiarCarrera"
        btnLimpiarCarrera.Size = New Size(136, 40)
        btnLimpiarCarrera.TabIndex = 11
        btnLimpiarCarrera.Text = "Limpiar"

        lblListadoCarreras.BackColor = Color.FromArgb(234, 244, 252)
        lblListadoCarreras.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblListadoCarreras.ForeColor = Color.FromArgb(11, 60, 120)
        lblListadoCarreras.Location = New Point(10, 242)
        lblListadoCarreras.Name = "lblListadoCarreras"
        lblListadoCarreras.Size = New Size(770, 26)
        lblListadoCarreras.TabIndex = 12
        lblListadoCarreras.Text = "  Listado de carreras"
        lblListadoCarreras.TextAlign = ContentAlignment.MiddleLeft

        txtBuscarCarrera.BorderColor = Color.FromArgb(18, 95, 168)
        txtBuscarCarrera.BorderRadius = 5
        txtBuscarCarrera.Font = New Font("Segoe UI", 9.5F)
        txtBuscarCarrera.ForeColor = Color.FromArgb(22, 50, 79)
        txtBuscarCarrera.Location = New Point(14, 276)
        txtBuscarCarrera.Name = "txtBuscarCarrera"
        txtBuscarCarrera.PlaceholderText = "Buscar por código, nombre, modalidad o turno..."
        txtBuscarCarrera.Size = New Size(430, 32)
        txtBuscarCarrera.TabIndex = 13

        btnBuscarCarrera.BackgroundImage = My.Resources.Resources.Botón_Buscar
        btnBuscarCarrera.BackgroundImageLayout = ImageLayout.Zoom
        btnBuscarCarrera.Cursor = Cursors.Hand
        btnBuscarCarrera.FillColor = Color.FromArgb(22, 119, 200)
        btnBuscarCarrera.ForeColor = Color.White
        btnBuscarCarrera.Location = New Point(454, 274)
        btnBuscarCarrera.Name = "btnBuscarCarrera"
        btnBuscarCarrera.Size = New Size(36, 36)
        btnBuscarCarrera.TabIndex = 14

        lblTotalCarreras.AutoSize = True
        lblTotalCarreras.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTotalCarreras.ForeColor = Color.FromArgb(11, 60, 120)
        lblTotalCarreras.Location = New Point(540, 282)
        lblTotalCarreras.Name = "lblTotalCarreras"
        lblTotalCarreras.TabIndex = 15
        lblTotalCarreras.Text = "Total de carreras: 0"

        DataGridViewCellStyle1.BackColor = Color.FromArgb(245, 250, 254)
        dgvCarreras.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvCarreras.BorderStyle = BorderStyle.FixedSingle
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(11, 60, 120)
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 95, 168)
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        dgvCarreras.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvCarreras.ColumnHeadersHeight = 34
        dgvCarreras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(22, 50, 79)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(234, 244, 252)
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(11, 60, 120)
        dgvCarreras.DefaultCellStyle = DataGridViewCellStyle3
        dgvCarreras.EnableHeadersVisualStyles = False
        dgvCarreras.GridColor = Color.FromArgb(210, 228, 245)
        dgvCarreras.Location = New Point(14, 318)
        dgvCarreras.Name = "dgvCarreras"
        dgvCarreras.RowHeadersVisible = False
        dgvCarreras.RowTemplate.Height = 28
        dgvCarreras.Size = New Size(762, 260)
        dgvCarreras.TabIndex = 16
        dgvCarreras.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 250, 254)
        dgvCarreras.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(11, 60, 120)
        dgvCarreras.ThemeStyle.HeaderStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        dgvCarreras.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgvCarreras.ThemeStyle.HeaderStyle.Height = 34
        dgvCarreras.ThemeStyle.RowsStyle.Font = New Font("Segoe UI", 9.5F)
        dgvCarreras.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(22, 50, 79)
        dgvCarreras.ThemeStyle.RowsStyle.Height = 28

        ' ==========================================
        ' TAB 2: CURSOS
        ' ==========================================
        TabPage2.BackColor = Color.White
        TabPage2.Controls.Add(lblTituloDatosCursos)
        TabPage2.Controls.Add(lblCodigoCurso)
        TabPage2.Controls.Add(txtCodigoCurso)
        TabPage2.Controls.Add(lblNombreCurso)
        TabPage2.Controls.Add(txtNombreCurso)
        TabPage2.Controls.Add(lblCarreraCurso)
        TabPage2.Controls.Add(cmbCarreraCurso)
        TabPage2.Controls.Add(lblCicloCurso)
        TabPage2.Controls.Add(nudCicloCurso)
        TabPage2.Controls.Add(lblCreditosCurso)
        TabPage2.Controls.Add(nudCreditosCurso)
        TabPage2.Controls.Add(lblHorasSemanales)
        TabPage2.Controls.Add(nudHorasSemanales)
        TabPage2.Controls.Add(lblTipoCurso)
        TabPage2.Controls.Add(cmbTipoCurso)
        TabPage2.Controls.Add(lblEstadoCurso)
        TabPage2.Controls.Add(cmbEstadoCurso)
        TabPage2.Controls.Add(btnNuevoCurso)
        TabPage2.Controls.Add(btnGuardarCurso)
        TabPage2.Controls.Add(btnModificarCurso)
        TabPage2.Controls.Add(btnEliminarCurso)
        TabPage2.Controls.Add(btnLimpiarCurso)
        TabPage2.Controls.Add(lblListadoCursos)
        TabPage2.Controls.Add(txtBuscarCurso)
        TabPage2.Controls.Add(btnBuscarCurso)
        TabPage2.Controls.Add(lblTotalCursos)
        TabPage2.Controls.Add(dgvCursos)
        TabPage2.ForeColor = Color.FromArgb(22, 50, 79)
        TabPage2.Location = New Point(4, 28)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(6)
        TabPage2.Size = New Size(792, 592)
        TabPage2.TabIndex = 1
        TabPage2.Text = "   Cursos   "

        lblTituloDatosCursos.BackColor = Color.FromArgb(234, 244, 252)
        lblTituloDatosCursos.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblTituloDatosCursos.ForeColor = Color.FromArgb(11, 60, 120)
        lblTituloDatosCursos.Location = New Point(10, 8)
        lblTituloDatosCursos.Name = "lblTituloDatosCursos"
        lblTituloDatosCursos.Size = New Size(770, 26)
        lblTituloDatosCursos.TabIndex = 0
        lblTituloDatosCursos.Text = "  Datos del curso"
        lblTituloDatosCursos.TextAlign = ContentAlignment.MiddleLeft

        lblCodigoCurso.AutoSize = True
        lblCodigoCurso.ForeColor = Color.FromArgb(22, 50, 79)
        lblCodigoCurso.Location = New Point(14, 46)
        lblCodigoCurso.Name = "lblCodigoCurso"
        lblCodigoCurso.Text = "Código del curso:"

        txtCodigoCurso.BorderColor = Color.FromArgb(18, 95, 168)
        txtCodigoCurso.BorderRadius = 5
        txtCodigoCurso.Font = New Font("Segoe UI", 9.5F)
        txtCodigoCurso.ForeColor = Color.FromArgb(22, 50, 79)
        txtCodigoCurso.Location = New Point(145, 40)
        txtCodigoCurso.Name = "txtCodigoCurso"
        txtCodigoCurso.PlaceholderText = "Ej. C001-01"
        txtCodigoCurso.Size = New Size(235, 34)
        txtCodigoCurso.TabIndex = 1

        lblNombreCurso.AutoSize = True
        lblNombreCurso.ForeColor = Color.FromArgb(22, 50, 79)
        lblNombreCurso.Location = New Point(14, 86)
        lblNombreCurso.Name = "lblNombreCurso"
        lblNombreCurso.Text = "Nombre del curso:"

        txtNombreCurso.BorderColor = Color.FromArgb(18, 95, 168)
        txtNombreCurso.BorderRadius = 5
        txtNombreCurso.Font = New Font("Segoe UI", 9.5F)
        txtNombreCurso.ForeColor = Color.FromArgb(22, 50, 79)
        txtNombreCurso.Location = New Point(145, 80)
        txtNombreCurso.Name = "txtNombreCurso"
        txtNombreCurso.PlaceholderText = "Nombre completo del curso"
        txtNombreCurso.Size = New Size(235, 34)
        txtNombreCurso.TabIndex = 2

        lblCarreraCurso.AutoSize = True
        lblCarreraCurso.ForeColor = Color.FromArgb(22, 50, 79)
        lblCarreraCurso.Location = New Point(14, 126)
        lblCarreraCurso.Name = "lblCarreraCurso"
        lblCarreraCurso.Text = "Carrera:"

        cmbCarreraCurso.BackColor = Color.Transparent
        cmbCarreraCurso.BorderColor = Color.FromArgb(18, 95, 168)
        cmbCarreraCurso.BorderRadius = 5
        cmbCarreraCurso.DrawMode = DrawMode.OwnerDrawFixed
        cmbCarreraCurso.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCarreraCurso.Font = New Font("Segoe UI", 9.5F)
        cmbCarreraCurso.ForeColor = Color.FromArgb(22, 50, 79)
        cmbCarreraCurso.ItemHeight = 28
        cmbCarreraCurso.Location = New Point(145, 120)
        cmbCarreraCurso.Name = "cmbCarreraCurso"
        cmbCarreraCurso.Size = New Size(235, 34)
        cmbCarreraCurso.TabIndex = 3

        lblCicloCurso.AutoSize = True
        lblCicloCurso.ForeColor = Color.FromArgb(22, 50, 79)
        lblCicloCurso.Location = New Point(14, 166)
        lblCicloCurso.Name = "lblCicloCurso"
        lblCicloCurso.Text = "Ciclo:"

        nudCicloCurso.BackColor = Color.White
        nudCicloCurso.BorderColor = Color.FromArgb(18, 95, 168)
        nudCicloCurso.BorderRadius = 5
        nudCicloCurso.Font = New Font("Segoe UI", 9.5F)
        nudCicloCurso.ForeColor = Color.FromArgb(22, 50, 79)
        nudCicloCurso.Location = New Point(145, 160)
        nudCicloCurso.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        nudCicloCurso.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        nudCicloCurso.Name = "nudCicloCurso"
        nudCicloCurso.Size = New Size(235, 34)
        nudCicloCurso.TabIndex = 4
        nudCicloCurso.Value = New Decimal(New Integer() {1, 0, 0, 0})

        lblCreditosCurso.AutoSize = True
        lblCreditosCurso.ForeColor = Color.FromArgb(22, 50, 79)
        lblCreditosCurso.Location = New Point(405, 46)
        lblCreditosCurso.Name = "lblCreditosCurso"
        lblCreditosCurso.Text = "Créditos:"

        nudCreditosCurso.BackColor = Color.White
        nudCreditosCurso.BorderColor = Color.FromArgb(18, 95, 168)
        nudCreditosCurso.BorderRadius = 5
        nudCreditosCurso.Font = New Font("Segoe UI", 9.5F)
        nudCreditosCurso.ForeColor = Color.FromArgb(22, 50, 79)
        nudCreditosCurso.Location = New Point(535, 40)
        nudCreditosCurso.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        nudCreditosCurso.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        nudCreditosCurso.Name = "nudCreditosCurso"
        nudCreditosCurso.Size = New Size(235, 34)
        nudCreditosCurso.TabIndex = 5
        nudCreditosCurso.Value = New Decimal(New Integer() {4, 0, 0, 0})

        lblHorasSemanales.AutoSize = True
        lblHorasSemanales.ForeColor = Color.FromArgb(22, 50, 79)
        lblHorasSemanales.Location = New Point(405, 86)
        lblHorasSemanales.Name = "lblHorasSemanales"
        lblHorasSemanales.Text = "Horas semanales:"

        nudHorasSemanales.BackColor = Color.White
        nudHorasSemanales.BorderColor = Color.FromArgb(18, 95, 168)
        nudHorasSemanales.BorderRadius = 5
        nudHorasSemanales.Font = New Font("Segoe UI", 9.5F)
        nudHorasSemanales.ForeColor = Color.FromArgb(22, 50, 79)
        nudHorasSemanales.Location = New Point(535, 80)
        nudHorasSemanales.Maximum = New Decimal(New Integer() {40, 0, 0, 0})
        nudHorasSemanales.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        nudHorasSemanales.Name = "nudHorasSemanales"
        nudHorasSemanales.Size = New Size(235, 34)
        nudHorasSemanales.TabIndex = 6
        nudHorasSemanales.Value = New Decimal(New Integer() {4, 0, 0, 0})

        lblTipoCurso.AutoSize = True
        lblTipoCurso.ForeColor = Color.FromArgb(22, 50, 79)
        lblTipoCurso.Location = New Point(405, 126)
        lblTipoCurso.Name = "lblTipoCurso"
        lblTipoCurso.Text = "Tipo de curso:"

        cmbTipoCurso.BackColor = Color.Transparent
        cmbTipoCurso.BorderColor = Color.FromArgb(18, 95, 168)
        cmbTipoCurso.BorderRadius = 5
        cmbTipoCurso.DrawMode = DrawMode.OwnerDrawFixed
        cmbTipoCurso.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTipoCurso.Font = New Font("Segoe UI", 9.5F)
        cmbTipoCurso.ForeColor = Color.FromArgb(22, 50, 79)
        cmbTipoCurso.ItemHeight = 28
        cmbTipoCurso.Location = New Point(535, 120)
        cmbTipoCurso.Name = "cmbTipoCurso"
        cmbTipoCurso.Size = New Size(235, 34)
        cmbTipoCurso.TabIndex = 7

        lblEstadoCurso.AutoSize = True
        lblEstadoCurso.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstadoCurso.Location = New Point(405, 166)
        lblEstadoCurso.Name = "lblEstadoCurso"
        lblEstadoCurso.Text = "Estado:"

        cmbEstadoCurso.BackColor = Color.Transparent
        cmbEstadoCurso.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstadoCurso.BorderRadius = 5
        cmbEstadoCurso.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstadoCurso.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoCurso.Font = New Font("Segoe UI", 9.5F)
        cmbEstadoCurso.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstadoCurso.ItemHeight = 28
        cmbEstadoCurso.Location = New Point(535, 160)
        cmbEstadoCurso.Name = "cmbEstadoCurso"
        cmbEstadoCurso.Size = New Size(235, 34)
        cmbEstadoCurso.TabIndex = 8

        btnNuevoCurso.BorderRadius = 6
        btnNuevoCurso.Cursor = Cursors.Hand
        btnNuevoCurso.FillColor = Color.FromArgb(18, 95, 168)
        btnNuevoCurso.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnNuevoCurso.ForeColor = Color.White
        btnNuevoCurso.Location = New Point(14, 206)
        btnNuevoCurso.Name = "btnNuevoCurso"
        btnNuevoCurso.Size = New Size(136, 40)
        btnNuevoCurso.TabIndex = 9
        btnNuevoCurso.Text = "Nuevo"

        btnGuardarCurso.BorderRadius = 6
        btnGuardarCurso.Cursor = Cursors.Hand
        btnGuardarCurso.FillColor = Color.FromArgb(46, 155, 98)
        btnGuardarCurso.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnGuardarCurso.ForeColor = Color.White
        btnGuardarCurso.Location = New Point(168, 206)
        btnGuardarCurso.Name = "btnGuardarCurso"
        btnGuardarCurso.Size = New Size(136, 40)
        btnGuardarCurso.TabIndex = 10
        btnGuardarCurso.Text = "Guardar"

        btnModificarCurso.BorderRadius = 6
        btnModificarCurso.Cursor = Cursors.Hand
        btnModificarCurso.FillColor = Color.FromArgb(22, 119, 200)
        btnModificarCurso.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnModificarCurso.ForeColor = Color.White
        btnModificarCurso.Location = New Point(322, 206)
        btnModificarCurso.Name = "btnModificarCurso"
        btnModificarCurso.Size = New Size(136, 40)
        btnModificarCurso.TabIndex = 11
        btnModificarCurso.Text = "Modificar"

        btnEliminarCurso.BorderRadius = 6
        btnEliminarCurso.Cursor = Cursors.Hand
        btnEliminarCurso.FillColor = Color.FromArgb(201, 54, 54)
        btnEliminarCurso.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnEliminarCurso.ForeColor = Color.White
        btnEliminarCurso.Location = New Point(476, 206)
        btnEliminarCurso.Name = "btnEliminarCurso"
        btnEliminarCurso.Size = New Size(136, 40)
        btnEliminarCurso.TabIndex = 12
        btnEliminarCurso.Text = "Eliminar"

        btnLimpiarCurso.BorderRadius = 6
        btnLimpiarCurso.Cursor = Cursors.Hand
        btnLimpiarCurso.FillColor = Color.FromArgb(102, 120, 138)
        btnLimpiarCurso.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnLimpiarCurso.ForeColor = Color.White
        btnLimpiarCurso.Location = New Point(630, 206)
        btnLimpiarCurso.Name = "btnLimpiarCurso"
        btnLimpiarCurso.Size = New Size(136, 40)
        btnLimpiarCurso.TabIndex = 13
        btnLimpiarCurso.Text = "Limpiar"

        lblListadoCursos.BackColor = Color.FromArgb(234, 244, 252)
        lblListadoCursos.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblListadoCursos.ForeColor = Color.FromArgb(11, 60, 120)
        lblListadoCursos.Location = New Point(10, 256)
        lblListadoCursos.Name = "lblListadoCursos"
        lblListadoCursos.Size = New Size(770, 26)
        lblListadoCursos.TabIndex = 14
        lblListadoCursos.Text = "  Listado de cursos"
        lblListadoCursos.TextAlign = ContentAlignment.MiddleLeft

        txtBuscarCurso.BorderColor = Color.FromArgb(18, 95, 168)
        txtBuscarCurso.BorderRadius = 5
        txtBuscarCurso.Font = New Font("Segoe UI", 9.5F)
        txtBuscarCurso.ForeColor = Color.FromArgb(22, 50, 79)
        txtBuscarCurso.Location = New Point(14, 290)
        txtBuscarCurso.Name = "txtBuscarCurso"
        txtBuscarCurso.PlaceholderText = "Buscar por código, nombre o carrera..."
        txtBuscarCurso.Size = New Size(430, 32)
        txtBuscarCurso.TabIndex = 15

        btnBuscarCurso.BackgroundImage = My.Resources.Resources.Botón_Buscar
        btnBuscarCurso.BackgroundImageLayout = ImageLayout.Zoom
        btnBuscarCurso.Cursor = Cursors.Hand
        btnBuscarCurso.FillColor = Color.FromArgb(22, 119, 200)
        btnBuscarCurso.ForeColor = Color.White
        btnBuscarCurso.Location = New Point(454, 288)
        btnBuscarCurso.Name = "btnBuscarCurso"
        btnBuscarCurso.Size = New Size(36, 36)
        btnBuscarCurso.TabIndex = 16

        lblTotalCursos.AutoSize = True
        lblTotalCursos.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTotalCursos.ForeColor = Color.FromArgb(11, 60, 120)
        lblTotalCursos.Location = New Point(540, 296)
        lblTotalCursos.Name = "lblTotalCursos"
        lblTotalCursos.TabIndex = 17
        lblTotalCursos.Text = "Total de cursos: 0"

        DataGridViewCellStyle4.BackColor = Color.FromArgb(245, 250, 254)
        dgvCursos.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        dgvCursos.BorderStyle = BorderStyle.FixedSingle
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = Color.FromArgb(11, 60, 120)
        DataGridViewCellStyle5.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle5.ForeColor = Color.White
        DataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(18, 95, 168)
        DataGridViewCellStyle5.SelectionForeColor = Color.White
        dgvCursos.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        dgvCursos.ColumnHeadersHeight = 34
        dgvCursos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = Color.White
        DataGridViewCellStyle6.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle6.ForeColor = Color.FromArgb(22, 50, 79)
        DataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(234, 244, 252)
        DataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(11, 60, 120)
        dgvCursos.DefaultCellStyle = DataGridViewCellStyle6
        dgvCursos.EnableHeadersVisualStyles = False
        dgvCursos.GridColor = Color.FromArgb(210, 228, 245)
        dgvCursos.Location = New Point(14, 330)
        dgvCursos.Name = "dgvCursos"
        dgvCursos.RowHeadersVisible = False
        dgvCursos.RowTemplate.Height = 28
        dgvCursos.Size = New Size(762, 248)
        dgvCursos.TabIndex = 18
        dgvCursos.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 250, 254)
        dgvCursos.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(11, 60, 120)
        dgvCursos.ThemeStyle.HeaderStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        dgvCursos.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgvCursos.ThemeStyle.HeaderStyle.Height = 34
        dgvCursos.ThemeStyle.RowsStyle.Font = New Font("Segoe UI", 9.5F)
        dgvCursos.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(22, 50, 79)
        dgvCursos.ThemeStyle.RowsStyle.Height = 28

        ' ==========================================
        ' TAB 3: PERIODOS
        ' ==========================================
        TabPage3.BackColor = Color.White
        TabPage3.Controls.Add(lblTituloDatosPeriodos)
        TabPage3.Controls.Add(lblNombrePeriodo)
        TabPage3.Controls.Add(txtNombrePeriodo)
        TabPage3.Controls.Add(lblFechaInicioPeriodo)
        TabPage3.Controls.Add(dtpFechaInicioPeriodo)
        TabPage3.Controls.Add(lblFechaFinPeriodo)
        TabPage3.Controls.Add(dtpFechaFinPeriodo)
        TabPage3.Controls.Add(lblFechaLimiteMatricula)
        TabPage3.Controls.Add(dtpFechaLimiteMatricula)
        TabPage3.Controls.Add(lblEstadoPeriodo)
        TabPage3.Controls.Add(cmbEstadoPeriodo)
        TabPage3.Controls.Add(btnNuevoPeriodo)
        TabPage3.Controls.Add(btnGuardarPeriodo)
        TabPage3.Controls.Add(btnModificarPeriodo)
        TabPage3.Controls.Add(btnEliminarPeriodo)
        TabPage3.Controls.Add(btnLimpiarPeriodo)
        TabPage3.Controls.Add(lblListadoPeriodos)
        TabPage3.Controls.Add(txtBuscarPeriodo)
        TabPage3.Controls.Add(btnBuscarPeriodo)
        TabPage3.Controls.Add(lblTotalPeriodos)
        TabPage3.Controls.Add(dgvPeriodos)
        TabPage3.ForeColor = Color.FromArgb(22, 50, 79)
        TabPage3.Location = New Point(4, 28)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(6)
        TabPage3.Size = New Size(792, 592)
        TabPage3.TabIndex = 2
        TabPage3.Text = "   Periodos   "

        lblTituloDatosPeriodos.BackColor = Color.FromArgb(234, 244, 252)
        lblTituloDatosPeriodos.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblTituloDatosPeriodos.ForeColor = Color.FromArgb(11, 60, 120)
        lblTituloDatosPeriodos.Location = New Point(10, 8)
        lblTituloDatosPeriodos.Name = "lblTituloDatosPeriodos"
        lblTituloDatosPeriodos.Size = New Size(770, 26)
        lblTituloDatosPeriodos.TabIndex = 0
        lblTituloDatosPeriodos.Text = "  Datos del periodo académico"
        lblTituloDatosPeriodos.TextAlign = ContentAlignment.MiddleLeft

        lblNombrePeriodo.AutoSize = True
        lblNombrePeriodo.ForeColor = Color.FromArgb(22, 50, 79)
        lblNombrePeriodo.Location = New Point(14, 48)
        lblNombrePeriodo.Name = "lblNombrePeriodo"
        lblNombrePeriodo.Text = "Nombre del periodo:"

        txtNombrePeriodo.BorderColor = Color.FromArgb(18, 95, 168)
        txtNombrePeriodo.BorderRadius = 5
        txtNombrePeriodo.Font = New Font("Segoe UI", 9.5F)
        txtNombrePeriodo.ForeColor = Color.FromArgb(22, 50, 79)
        txtNombrePeriodo.Location = New Point(160, 42)
        txtNombrePeriodo.Name = "txtNombrePeriodo"
        txtNombrePeriodo.PlaceholderText = "Ej. 2026-I"
        txtNombrePeriodo.Size = New Size(215, 34)
        txtNombrePeriodo.TabIndex = 1

        lblFechaInicioPeriodo.AutoSize = True
        lblFechaInicioPeriodo.ForeColor = Color.FromArgb(22, 50, 79)
        lblFechaInicioPeriodo.Location = New Point(14, 92)
        lblFechaInicioPeriodo.Name = "lblFechaInicioPeriodo"
        lblFechaInicioPeriodo.Text = "Fecha de inicio:"

        dtpFechaInicioPeriodo.Font = New Font("Segoe UI", 9.5F)
        dtpFechaInicioPeriodo.Format = DateTimePickerFormat.[Short]
        dtpFechaInicioPeriodo.Location = New Point(160, 88)
        dtpFechaInicioPeriodo.Name = "dtpFechaInicioPeriodo"
        dtpFechaInicioPeriodo.Size = New Size(215, 25)
        dtpFechaInicioPeriodo.TabIndex = 2

        lblFechaFinPeriodo.AutoSize = True
        lblFechaFinPeriodo.ForeColor = Color.FromArgb(22, 50, 79)
        lblFechaFinPeriodo.Location = New Point(14, 136)
        lblFechaFinPeriodo.Name = "lblFechaFinPeriodo"
        lblFechaFinPeriodo.Text = "Fecha de fin:"

        dtpFechaFinPeriodo.Font = New Font("Segoe UI", 9.5F)
        dtpFechaFinPeriodo.Format = DateTimePickerFormat.[Short]
        dtpFechaFinPeriodo.Location = New Point(160, 132)
        dtpFechaFinPeriodo.Name = "dtpFechaFinPeriodo"
        dtpFechaFinPeriodo.Size = New Size(215, 25)
        dtpFechaFinPeriodo.TabIndex = 3

        lblFechaLimiteMatricula.AutoSize = True
        lblFechaLimiteMatricula.ForeColor = Color.FromArgb(22, 50, 79)
        lblFechaLimiteMatricula.Location = New Point(400, 48)
        lblFechaLimiteMatricula.Name = "lblFechaLimiteMatricula"
        lblFechaLimiteMatricula.Text = "Límite matrícula:"

        dtpFechaLimiteMatricula.Font = New Font("Segoe UI", 9.5F)
        dtpFechaLimiteMatricula.Format = DateTimePickerFormat.[Short]
        dtpFechaLimiteMatricula.Location = New Point(535, 44)
        dtpFechaLimiteMatricula.Name = "dtpFechaLimiteMatricula"
        dtpFechaLimiteMatricula.Size = New Size(235, 25)
        dtpFechaLimiteMatricula.TabIndex = 4

        lblEstadoPeriodo.AutoSize = True
        lblEstadoPeriodo.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstadoPeriodo.Location = New Point(400, 92)
        lblEstadoPeriodo.Name = "lblEstadoPeriodo"
        lblEstadoPeriodo.Text = "Estado:"

        cmbEstadoPeriodo.BackColor = Color.Transparent
        cmbEstadoPeriodo.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstadoPeriodo.BorderRadius = 5
        cmbEstadoPeriodo.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstadoPeriodo.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoPeriodo.Font = New Font("Segoe UI", 9.5F)
        cmbEstadoPeriodo.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstadoPeriodo.ItemHeight = 28
        cmbEstadoPeriodo.Location = New Point(535, 86)
        cmbEstadoPeriodo.Name = "cmbEstadoPeriodo"
        cmbEstadoPeriodo.Size = New Size(235, 34)
        cmbEstadoPeriodo.TabIndex = 5

        btnNuevoPeriodo.BorderRadius = 6
        btnNuevoPeriodo.Cursor = Cursors.Hand
        btnNuevoPeriodo.FillColor = Color.FromArgb(18, 95, 168)
        btnNuevoPeriodo.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnNuevoPeriodo.ForeColor = Color.White
        btnNuevoPeriodo.Location = New Point(14, 186)
        btnNuevoPeriodo.Name = "btnNuevoPeriodo"
        btnNuevoPeriodo.Size = New Size(136, 40)
        btnNuevoPeriodo.TabIndex = 6
        btnNuevoPeriodo.Text = "Nuevo"

        btnGuardarPeriodo.BorderRadius = 6
        btnGuardarPeriodo.Cursor = Cursors.Hand
        btnGuardarPeriodo.FillColor = Color.FromArgb(46, 155, 98)
        btnGuardarPeriodo.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnGuardarPeriodo.ForeColor = Color.White
        btnGuardarPeriodo.Location = New Point(168, 186)
        btnGuardarPeriodo.Name = "btnGuardarPeriodo"
        btnGuardarPeriodo.Size = New Size(136, 40)
        btnGuardarPeriodo.TabIndex = 7
        btnGuardarPeriodo.Text = "Guardar"

        btnModificarPeriodo.BorderRadius = 6
        btnModificarPeriodo.Cursor = Cursors.Hand
        btnModificarPeriodo.FillColor = Color.FromArgb(22, 119, 200)
        btnModificarPeriodo.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnModificarPeriodo.ForeColor = Color.White
        btnModificarPeriodo.Location = New Point(322, 186)
        btnModificarPeriodo.Name = "btnModificarPeriodo"
        btnModificarPeriodo.Size = New Size(136, 40)
        btnModificarPeriodo.TabIndex = 8
        btnModificarPeriodo.Text = "Modificar"

        btnEliminarPeriodo.BorderRadius = 6
        btnEliminarPeriodo.Cursor = Cursors.Hand
        btnEliminarPeriodo.FillColor = Color.FromArgb(201, 54, 54)
        btnEliminarPeriodo.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnEliminarPeriodo.ForeColor = Color.White
        btnEliminarPeriodo.Location = New Point(476, 186)
        btnEliminarPeriodo.Name = "btnEliminarPeriodo"
        btnEliminarPeriodo.Size = New Size(136, 40)
        btnEliminarPeriodo.TabIndex = 9
        btnEliminarPeriodo.Text = "Eliminar"

        btnLimpiarPeriodo.BorderRadius = 6
        btnLimpiarPeriodo.Cursor = Cursors.Hand
        btnLimpiarPeriodo.FillColor = Color.FromArgb(102, 120, 138)
        btnLimpiarPeriodo.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnLimpiarPeriodo.ForeColor = Color.White
        btnLimpiarPeriodo.Location = New Point(630, 186)
        btnLimpiarPeriodo.Name = "btnLimpiarPeriodo"
        btnLimpiarPeriodo.Size = New Size(136, 40)
        btnLimpiarPeriodo.TabIndex = 10
        btnLimpiarPeriodo.Text = "Limpiar"

        lblListadoPeriodos.BackColor = Color.FromArgb(234, 244, 252)
        lblListadoPeriodos.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblListadoPeriodos.ForeColor = Color.FromArgb(11, 60, 120)
        lblListadoPeriodos.Location = New Point(10, 242)
        lblListadoPeriodos.Name = "lblListadoPeriodos"
        lblListadoPeriodos.Size = New Size(770, 26)
        lblListadoPeriodos.TabIndex = 11
        lblListadoPeriodos.Text = "  Listado de periodos académicos"
        lblListadoPeriodos.TextAlign = ContentAlignment.MiddleLeft

        txtBuscarPeriodo.BorderColor = Color.FromArgb(18, 95, 168)
        txtBuscarPeriodo.BorderRadius = 5
        txtBuscarPeriodo.Font = New Font("Segoe UI", 9.5F)
        txtBuscarPeriodo.ForeColor = Color.FromArgb(22, 50, 79)
        txtBuscarPeriodo.Location = New Point(14, 276)
        txtBuscarPeriodo.Name = "txtBuscarPeriodo"
        txtBuscarPeriodo.PlaceholderText = "Buscar por nombre o estado..."
        txtBuscarPeriodo.Size = New Size(430, 32)
        txtBuscarPeriodo.TabIndex = 12

        btnBuscarPeriodo.BackgroundImage = My.Resources.Resources.Botón_Buscar
        btnBuscarPeriodo.BackgroundImageLayout = ImageLayout.Zoom
        btnBuscarPeriodo.Cursor = Cursors.Hand
        btnBuscarPeriodo.FillColor = Color.FromArgb(22, 119, 200)
        btnBuscarPeriodo.ForeColor = Color.White
        btnBuscarPeriodo.Location = New Point(454, 274)
        btnBuscarPeriodo.Name = "btnBuscarPeriodo"
        btnBuscarPeriodo.Size = New Size(36, 36)
        btnBuscarPeriodo.TabIndex = 13

        lblTotalPeriodos.AutoSize = True
        lblTotalPeriodos.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTotalPeriodos.ForeColor = Color.FromArgb(11, 60, 120)
        lblTotalPeriodos.Location = New Point(540, 282)
        lblTotalPeriodos.Name = "lblTotalPeriodos"
        lblTotalPeriodos.TabIndex = 14
        lblTotalPeriodos.Text = "Total de periodos: 0"

        DataGridViewCellStyle7.BackColor = Color.FromArgb(245, 250, 254)
        dgvPeriodos.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle7
        dgvPeriodos.BorderStyle = BorderStyle.FixedSingle
        DataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = Color.FromArgb(11, 60, 120)
        DataGridViewCellStyle8.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle8.ForeColor = Color.White
        DataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(18, 95, 168)
        DataGridViewCellStyle8.SelectionForeColor = Color.White
        dgvPeriodos.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        dgvPeriodos.ColumnHeadersHeight = 34
        dgvPeriodos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = Color.White
        DataGridViewCellStyle9.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle9.ForeColor = Color.FromArgb(22, 50, 79)
        DataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(234, 244, 252)
        DataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(11, 60, 120)
        dgvPeriodos.DefaultCellStyle = DataGridViewCellStyle9
        dgvPeriodos.EnableHeadersVisualStyles = False
        dgvPeriodos.GridColor = Color.FromArgb(210, 228, 245)
        dgvPeriodos.Location = New Point(14, 318)
        dgvPeriodos.Name = "dgvPeriodos"
        dgvPeriodos.RowHeadersVisible = False
        dgvPeriodos.RowTemplate.Height = 28
        dgvPeriodos.Size = New Size(762, 260)
        dgvPeriodos.TabIndex = 15
        dgvPeriodos.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 250, 254)
        dgvPeriodos.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(11, 60, 120)
        dgvPeriodos.ThemeStyle.HeaderStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        dgvPeriodos.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgvPeriodos.ThemeStyle.HeaderStyle.Height = 34
        dgvPeriodos.ThemeStyle.RowsStyle.Font = New Font("Segoe UI", 9.5F)
        dgvPeriodos.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(22, 50, 79)
        dgvPeriodos.ThemeStyle.RowsStyle.Height = 28

        ' ==========================================
        ' TAB 4: AULAS
        ' ==========================================
        TabPage4.BackColor = Color.White
        TabPage4.Controls.Add(lblTituloDatosAulas)
        TabPage4.Controls.Add(lblCodigoAula)
        TabPage4.Controls.Add(txtCodigoAula)
        TabPage4.Controls.Add(lblDescripcionAula)
        TabPage4.Controls.Add(txtDescripcionAula)
        TabPage4.Controls.Add(lblCapacidadAula)
        TabPage4.Controls.Add(nudCapacidadAula)
        TabPage4.Controls.Add(lblTipoAula)
        TabPage4.Controls.Add(cmbTipoAula)
        TabPage4.Controls.Add(lblEstadoAula)
        TabPage4.Controls.Add(cmbEstadoAula)
        TabPage4.Controls.Add(btnNuevaAula)
        TabPage4.Controls.Add(btnGuardarAula)
        TabPage4.Controls.Add(btnModificarAula)
        TabPage4.Controls.Add(btnEliminarAula)
        TabPage4.Controls.Add(btnLimpiarAula)
        TabPage4.Controls.Add(lblListadoAulas)
        TabPage4.Controls.Add(txtBuscarAula)
        TabPage4.Controls.Add(btnBuscarAula)
        TabPage4.Controls.Add(lblTotalAulas)
        TabPage4.Controls.Add(dgvAulas)
        TabPage4.ForeColor = Color.FromArgb(22, 50, 79)
        TabPage4.Location = New Point(4, 28)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(6)
        TabPage4.Size = New Size(792, 592)
        TabPage4.TabIndex = 3
        TabPage4.Text = "   Aulas   "

        lblTituloDatosAulas.BackColor = Color.FromArgb(234, 244, 252)
        lblTituloDatosAulas.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblTituloDatosAulas.ForeColor = Color.FromArgb(11, 60, 120)
        lblTituloDatosAulas.Location = New Point(10, 8)
        lblTituloDatosAulas.Name = "lblTituloDatosAulas"
        lblTituloDatosAulas.Size = New Size(770, 26)
        lblTituloDatosAulas.TabIndex = 0
        lblTituloDatosAulas.Text = "  Datos del aula"
        lblTituloDatosAulas.TextAlign = ContentAlignment.MiddleLeft

        lblCodigoAula.AutoSize = True
        lblCodigoAula.ForeColor = Color.FromArgb(22, 50, 79)
        lblCodigoAula.Location = New Point(14, 48)
        lblCodigoAula.Name = "lblCodigoAula"
        lblCodigoAula.Text = "Código del aula:"

        txtCodigoAula.BorderColor = Color.FromArgb(18, 95, 168)
        txtCodigoAula.BorderRadius = 5
        txtCodigoAula.Font = New Font("Segoe UI", 9.5F)
        txtCodigoAula.ForeColor = Color.FromArgb(22, 50, 79)
        txtCodigoAula.Location = New Point(145, 42)
        txtCodigoAula.Name = "txtCodigoAula"
        txtCodigoAula.PlaceholderText = "Ej. A-101"
        txtCodigoAula.Size = New Size(235, 34)
        txtCodigoAula.TabIndex = 1

        lblDescripcionAula.AutoSize = True
        lblDescripcionAula.ForeColor = Color.FromArgb(22, 50, 79)
        lblDescripcionAula.Location = New Point(14, 92)
        lblDescripcionAula.Name = "lblDescripcionAula"
        lblDescripcionAula.Text = "Descripción:"

        txtDescripcionAula.BorderColor = Color.FromArgb(18, 95, 168)
        txtDescripcionAula.BorderRadius = 5
        txtDescripcionAula.Font = New Font("Segoe UI", 9.5F)
        txtDescripcionAula.ForeColor = Color.FromArgb(22, 50, 79)
        txtDescripcionAula.Location = New Point(145, 86)
        txtDescripcionAula.Name = "txtDescripcionAula"
        txtDescripcionAula.PlaceholderText = "Descripción del ambiente"
        txtDescripcionAula.Size = New Size(235, 34)
        txtDescripcionAula.TabIndex = 2

        lblCapacidadAula.AutoSize = True
        lblCapacidadAula.ForeColor = Color.FromArgb(22, 50, 79)
        lblCapacidadAula.Location = New Point(14, 136)
        lblCapacidadAula.Name = "lblCapacidadAula"
        lblCapacidadAula.Text = "Capacidad:"

        nudCapacidadAula.BackColor = Color.White
        nudCapacidadAula.BorderColor = Color.FromArgb(18, 95, 168)
        nudCapacidadAula.BorderRadius = 5
        nudCapacidadAula.Font = New Font("Segoe UI", 9.5F)
        nudCapacidadAula.ForeColor = Color.FromArgb(22, 50, 79)
        nudCapacidadAula.Location = New Point(145, 130)
        nudCapacidadAula.Maximum = New Decimal(New Integer() {500, 0, 0, 0})
        nudCapacidadAula.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        nudCapacidadAula.Name = "nudCapacidadAula"
        nudCapacidadAula.Size = New Size(235, 34)
        nudCapacidadAula.TabIndex = 3
        nudCapacidadAula.Value = New Decimal(New Integer() {30, 0, 0, 0})

        lblTipoAula.AutoSize = True
        lblTipoAula.ForeColor = Color.FromArgb(22, 50, 79)
        lblTipoAula.Location = New Point(405, 48)
        lblTipoAula.Name = "lblTipoAula"
        lblTipoAula.Text = "Tipo de aula:"

        cmbTipoAula.BackColor = Color.Transparent
        cmbTipoAula.BorderColor = Color.FromArgb(18, 95, 168)
        cmbTipoAula.BorderRadius = 5
        cmbTipoAula.DrawMode = DrawMode.OwnerDrawFixed
        cmbTipoAula.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTipoAula.Font = New Font("Segoe UI", 9.5F)
        cmbTipoAula.ForeColor = Color.FromArgb(22, 50, 79)
        cmbTipoAula.ItemHeight = 28
        cmbTipoAula.Location = New Point(525, 42)
        cmbTipoAula.Name = "cmbTipoAula"
        cmbTipoAula.Size = New Size(245, 34)
        cmbTipoAula.TabIndex = 4

        lblEstadoAula.AutoSize = True
        lblEstadoAula.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstadoAula.Location = New Point(405, 92)
        lblEstadoAula.Name = "lblEstadoAula"
        lblEstadoAula.Text = "Estado:"

        cmbEstadoAula.BackColor = Color.Transparent
        cmbEstadoAula.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstadoAula.BorderRadius = 5
        cmbEstadoAula.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstadoAula.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoAula.Font = New Font("Segoe UI", 9.5F)
        cmbEstadoAula.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstadoAula.ItemHeight = 28
        cmbEstadoAula.Location = New Point(525, 86)
        cmbEstadoAula.Name = "cmbEstadoAula"
        cmbEstadoAula.Size = New Size(245, 34)
        cmbEstadoAula.TabIndex = 5

        btnNuevaAula.BorderRadius = 6
        btnNuevaAula.Cursor = Cursors.Hand
        btnNuevaAula.FillColor = Color.FromArgb(18, 95, 168)
        btnNuevaAula.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnNuevaAula.ForeColor = Color.White
        btnNuevaAula.Location = New Point(14, 186)
        btnNuevaAula.Name = "btnNuevaAula"
        btnNuevaAula.Size = New Size(136, 40)
        btnNuevaAula.TabIndex = 6
        btnNuevaAula.Text = "Nuevo"

        btnGuardarAula.BorderRadius = 6
        btnGuardarAula.Cursor = Cursors.Hand
        btnGuardarAula.FillColor = Color.FromArgb(46, 155, 98)
        btnGuardarAula.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnGuardarAula.ForeColor = Color.White
        btnGuardarAula.Location = New Point(168, 186)
        btnGuardarAula.Name = "btnGuardarAula"
        btnGuardarAula.Size = New Size(136, 40)
        btnGuardarAula.TabIndex = 7
        btnGuardarAula.Text = "Guardar"

        btnModificarAula.BorderRadius = 6
        btnModificarAula.Cursor = Cursors.Hand
        btnModificarAula.FillColor = Color.FromArgb(22, 119, 200)
        btnModificarAula.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnModificarAula.ForeColor = Color.White
        btnModificarAula.Location = New Point(322, 186)
        btnModificarAula.Name = "btnModificarAula"
        btnModificarAula.Size = New Size(136, 40)
        btnModificarAula.TabIndex = 8
        btnModificarAula.Text = "Modificar"

        btnEliminarAula.BorderRadius = 6
        btnEliminarAula.Cursor = Cursors.Hand
        btnEliminarAula.FillColor = Color.FromArgb(201, 54, 54)
        btnEliminarAula.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnEliminarAula.ForeColor = Color.White
        btnEliminarAula.Location = New Point(476, 186)
        btnEliminarAula.Name = "btnEliminarAula"
        btnEliminarAula.Size = New Size(136, 40)
        btnEliminarAula.TabIndex = 9
        btnEliminarAula.Text = "Eliminar"

        btnLimpiarAula.BorderRadius = 6
        btnLimpiarAula.Cursor = Cursors.Hand
        btnLimpiarAula.FillColor = Color.FromArgb(102, 120, 138)
        btnLimpiarAula.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnLimpiarAula.ForeColor = Color.White
        btnLimpiarAula.Location = New Point(630, 186)
        btnLimpiarAula.Name = "btnLimpiarAula"
        btnLimpiarAula.Size = New Size(136, 40)
        btnLimpiarAula.TabIndex = 10
        btnLimpiarAula.Text = "Limpiar"

        lblListadoAulas.BackColor = Color.FromArgb(234, 244, 252)
        lblListadoAulas.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblListadoAulas.ForeColor = Color.FromArgb(11, 60, 120)
        lblListadoAulas.Location = New Point(10, 242)
        lblListadoAulas.Name = "lblListadoAulas"
        lblListadoAulas.Size = New Size(770, 26)
        lblListadoAulas.TabIndex = 11
        lblListadoAulas.Text = "  Listado de aulas"
        lblListadoAulas.TextAlign = ContentAlignment.MiddleLeft

        txtBuscarAula.BorderColor = Color.FromArgb(18, 95, 168)
        txtBuscarAula.BorderRadius = 5
        txtBuscarAula.Font = New Font("Segoe UI", 9.5F)
        txtBuscarAula.ForeColor = Color.FromArgb(22, 50, 79)
        txtBuscarAula.Location = New Point(14, 276)
        txtBuscarAula.Name = "txtBuscarAula"
        txtBuscarAula.PlaceholderText = "Buscar por código o descripción..."
        txtBuscarAula.Size = New Size(430, 32)
        txtBuscarAula.TabIndex = 12

        btnBuscarAula.BackgroundImage = My.Resources.Resources.Botón_Buscar
        btnBuscarAula.BackgroundImageLayout = ImageLayout.Zoom
        btnBuscarAula.Cursor = Cursors.Hand
        btnBuscarAula.FillColor = Color.FromArgb(22, 119, 200)
        btnBuscarAula.ForeColor = Color.White
        btnBuscarAula.Location = New Point(454, 274)
        btnBuscarAula.Name = "btnBuscarAula"
        btnBuscarAula.Size = New Size(36, 36)
        btnBuscarAula.TabIndex = 13

        lblTotalAulas.AutoSize = True
        lblTotalAulas.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTotalAulas.ForeColor = Color.FromArgb(11, 60, 120)
        lblTotalAulas.Location = New Point(540, 282)
        lblTotalAulas.Name = "lblTotalAulas"
        lblTotalAulas.TabIndex = 14
        lblTotalAulas.Text = "Total de aulas: 0"

        DataGridViewCellStyle10.BackColor = Color.FromArgb(245, 250, 254)
        dgvAulas.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle10
        dgvAulas.BorderStyle = BorderStyle.FixedSingle
        DataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = Color.FromArgb(11, 60, 120)
        DataGridViewCellStyle11.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle11.ForeColor = Color.White
        DataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(18, 95, 168)
        DataGridViewCellStyle11.SelectionForeColor = Color.White
        dgvAulas.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle11
        dgvAulas.ColumnHeadersHeight = 34
        dgvAulas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = Color.White
        DataGridViewCellStyle12.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle12.ForeColor = Color.FromArgb(22, 50, 79)
        DataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(234, 244, 252)
        DataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(11, 60, 120)
        dgvAulas.DefaultCellStyle = DataGridViewCellStyle12
        dgvAulas.EnableHeadersVisualStyles = False
        dgvAulas.GridColor = Color.FromArgb(210, 228, 245)
        dgvAulas.Location = New Point(14, 318)
        dgvAulas.Name = "dgvAulas"
        dgvAulas.RowHeadersVisible = False
        dgvAulas.RowTemplate.Height = 28
        dgvAulas.Size = New Size(762, 260)
        dgvAulas.TabIndex = 15
        dgvAulas.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 250, 254)
        dgvAulas.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(11, 60, 120)
        dgvAulas.ThemeStyle.HeaderStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        dgvAulas.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgvAulas.ThemeStyle.HeaderStyle.Height = 34
        dgvAulas.ThemeStyle.RowsStyle.Font = New Font("Segoe UI", 9.5F)
        dgvAulas.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(22, 50, 79)
        dgvAulas.ThemeStyle.RowsStyle.Height = 28

        '
        ' FrmMantenimientoAcademico
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(245, 250, 254)
        ClientSize = New Size(824, 770)
        Controls.Add(TabControl1)
        Controls.Add(pnlInferior)
        Controls.Add(pnlEncabezado)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "FrmMantenimientoAcademico"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Mantenimiento Académico"

        pnlEncabezado.ResumeLayout(False)
        pnlEncabezado.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        pnlInferior.ResumeLayout(False)
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(nudDuracionCarrera, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvCarreras, ComponentModel.ISupportInitialize).EndInit()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        CType(nudCicloCurso, ComponentModel.ISupportInitialize).EndInit()
        CType(nudCreditosCurso, ComponentModel.ISupportInitialize).EndInit()
        CType(nudHorasSemanales, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvCursos, ComponentModel.ISupportInitialize).EndInit()
        TabPage3.ResumeLayout(False)
        TabPage3.PerformLayout()
        CType(dgvPeriodos, ComponentModel.ISupportInitialize).EndInit()
        TabPage4.ResumeLayout(False)
        TabPage4.PerformLayout()
        CType(nudCapacidadAula, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvAulas, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlEncabezado As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label

    Friend WithEvents pnlInferior As Panel
    Friend WithEvents btnCerrarAcademico As Guna.UI2.WinForms.Guna2Button

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage4 As TabPage

    ' Carreras
    Friend WithEvents lblTituloDatosCarreras As Label
    Friend WithEvents lblCodigoCarrera As Label
    Friend WithEvents txtCodigoCarrera As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblNombreCarrera As Label
    Friend WithEvents txtNombreCarrera As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblDuracionCarrera As Label
    Friend WithEvents nudDuracionCarrera As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblModalidadCarrera As Label
    Friend WithEvents cmbModalidad As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblTurnoCarrera As Label
    Friend WithEvents cmbTurno As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblEstadoCarrera As Label
    Friend WithEvents cmbEstadoCarrera As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnNuevaCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarCarrera As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblListadoCarreras As Label
    Friend WithEvents txtBuscarCarrera As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarCarrera As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents lblTotalCarreras As Label
    Friend WithEvents dgvCarreras As Guna.UI2.WinForms.Guna2DataGridView

    ' Cursos
    Friend WithEvents lblTituloDatosCursos As Label
    Friend WithEvents lblCodigoCurso As Label
    Friend WithEvents txtCodigoCurso As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblNombreCurso As Label
    Friend WithEvents txtNombreCurso As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblCarreraCurso As Label
    Friend WithEvents cmbCarreraCurso As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblCicloCurso As Label
    Friend WithEvents nudCicloCurso As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblCreditosCurso As Label
    Friend WithEvents nudCreditosCurso As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblHorasSemanales As Label
    Friend WithEvents nudHorasSemanales As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblTipoCurso As Label
    Friend WithEvents cmbTipoCurso As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblEstadoCurso As Label
    Friend WithEvents cmbEstadoCurso As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnNuevoCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblListadoCursos As Label
    Friend WithEvents txtBuscarCurso As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarCurso As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents lblTotalCursos As Label
    Friend WithEvents dgvCursos As Guna.UI2.WinForms.Guna2DataGridView

    ' Periodos
    Friend WithEvents lblTituloDatosPeriodos As Label
    Friend WithEvents lblNombrePeriodo As Label
    Friend WithEvents txtNombrePeriodo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblFechaInicioPeriodo As Label
    Friend WithEvents dtpFechaInicioPeriodo As DateTimePicker
    Friend WithEvents lblFechaFinPeriodo As Label
    Friend WithEvents dtpFechaFinPeriodo As DateTimePicker
    Friend WithEvents lblFechaLimiteMatricula As Label
    Friend WithEvents dtpFechaLimiteMatricula As DateTimePicker
    Friend WithEvents lblEstadoPeriodo As Label
    Friend WithEvents cmbEstadoPeriodo As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnNuevoPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarPeriodo As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblListadoPeriodos As Label
    Friend WithEvents txtBuscarPeriodo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarPeriodo As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents lblTotalPeriodos As Label
    Friend WithEvents dgvPeriodos As Guna.UI2.WinForms.Guna2DataGridView

    ' Aulas
    Friend WithEvents lblTituloDatosAulas As Label
    Friend WithEvents lblCodigoAula As Label
    Friend WithEvents txtCodigoAula As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblDescripcionAula As Label
    Friend WithEvents txtDescripcionAula As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblCapacidadAula As Label
    Friend WithEvents nudCapacidadAula As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblTipoAula As Label
    Friend WithEvents cmbTipoAula As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblEstadoAula As Label
    Friend WithEvents cmbEstadoAula As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnNuevaAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarAula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblListadoAulas As Label
    Friend WithEvents txtBuscarAula As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarAula As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents lblTotalAulas As Label
    Friend WithEvents dgvAulas As Guna.UI2.WinForms.Guna2DataGridView
End Class
