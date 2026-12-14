<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAsistenciaPersonal
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()

        pnlEncabezado = New Panel()
        picLogo = New PictureBox()
        lblTitulo = New Label()
        lblSubtitulo = New Label()
        lblSeparador = New Label()
        lblLema = New Label()

        pnlDatos = New Guna.UI2.WinForms.Guna2Panel()
        lblPersonal = New Label()
        cmbPersonalApoyo = New Guna.UI2.WinForms.Guna2ComboBox()
        lblDni = New Label()
        txtDniPersonal = New Guna.UI2.WinForms.Guna2TextBox()
        lblArea = New Label()
        txtAreaPersonal = New Guna.UI2.WinForms.Guna2TextBox()
        lblCargo = New Label()
        txtCargoPersonal = New Guna.UI2.WinForms.Guna2TextBox()
        lblFecha = New Label()
        dtpFechaPersonal = New DateTimePicker()
        lblHoraEntrada = New Label()
        dtpHoraEntrada = New DateTimePicker()
        lblHoraSalida = New Label()
        dtpHoraSalida = New DateTimePicker()
        lblEstado = New Label()
        cmbEstadoAsistenciaPersonal = New Guna.UI2.WinForms.Guna2ComboBox()
        lblObservacion = New Label()
        txtObservacionPersonal = New Guna.UI2.WinForms.Guna2TextBox()

        pnlBotones = New Panel()
        btnRegistrarEntrada = New Guna.UI2.WinForms.Guna2Button()
        btnRegistrarSalida = New Guna.UI2.WinForms.Guna2Button()
        btnGuardarAsistenciaPersonal = New Guna.UI2.WinForms.Guna2Button()
        btnModificarAsistenciaPersonal = New Guna.UI2.WinForms.Guna2Button()
        btnEliminarAsistenciaPersonal = New Guna.UI2.WinForms.Guna2Button()
        btnLimpiarAsistenciaPersonal = New Guna.UI2.WinForms.Guna2Button()

        pnlFiltros = New Panel()
        lblListado = New Label()
        txtBuscarPersonal = New Guna.UI2.WinForms.Guna2TextBox()
        lblFiltroArea = New Label()
        cmbFiltroAreaPersonal = New Guna.UI2.WinForms.Guna2ComboBox()
        chkFiltrarFechaPersonal = New CheckBox()
        btnBuscarPersonal = New Guna.UI2.WinForms.Guna2Button()
        lblTotalAsistenciaPersonal = New Label()

        dgvAsistenciaPersonal = New Guna.UI2.WinForms.Guna2DataGridView()

        pnlInferior = New Panel()
        btnCerrarAsistenciaPersonal = New Guna.UI2.WinForms.Guna2Button()

        pnlEncabezado.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlDatos.SuspendLayout()
        pnlBotones.SuspendLayout()
        pnlFiltros.SuspendLayout()
        CType(dgvAsistenciaPersonal, ComponentModel.ISupportInitialize).BeginInit()
        pnlInferior.SuspendLayout()
        SuspendLayout()

        '
        ' pnlEncabezado
        '
        pnlEncabezado.BackColor = Color.FromArgb(234, 244, 252)
        pnlEncabezado.Controls.Add(picLogo)
        pnlEncabezado.Controls.Add(lblTitulo)
        pnlEncabezado.Controls.Add(lblSubtitulo)
        pnlEncabezado.Controls.Add(lblSeparador)
        pnlEncabezado.Controls.Add(lblLema)
        pnlEncabezado.Dock = DockStyle.Top
        pnlEncabezado.Location = New Point(0, 0)
        pnlEncabezado.Name = "pnlEncabezado"
        pnlEncabezado.Size = New Size(934, 76)
        pnlEncabezado.TabIndex = 0

        picLogo.Image = My.Resources.Resources.mantenimiento_personas
        picLogo.Location = New Point(16, 10)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(56, 56)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 0
        picLogo.TabStop = False

        lblTitulo.AutoSize = True
        lblTitulo.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        lblTitulo.ForeColor = Color.FromArgb(11, 60, 120)
        lblTitulo.Location = New Point(86, 12)
        lblTitulo.Name = "lblTitulo"
        lblTitulo.Text = "ASISTENCIA DE PERSONAL DE APOYO"

        lblSubtitulo.AutoSize = True
        lblSubtitulo.Font = New Font("Segoe UI", 9.5F)
        lblSubtitulo.ForeColor = Color.FromArgb(22, 50, 79)
        lblSubtitulo.Location = New Point(88, 42)
        lblSubtitulo.Name = "lblSubtitulo"
        lblSubtitulo.Text = "Control de ingreso, salida, área y observaciones del personal de apoyo"

        lblSeparador.AutoSize = True
        lblSeparador.ForeColor = Color.FromArgb(18, 95, 168)
        lblSeparador.Location = New Point(790, 4)
        lblSeparador.Name = "lblSeparador"
        lblSeparador.Text = "|" & vbCrLf & "|" & vbCrLf & "|" & vbCrLf & "|"

        lblLema.AutoSize = True
        lblLema.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        lblLema.ForeColor = Color.FromArgb(11, 60, 120)
        lblLema.Location = New Point(806, 8)
        lblLema.Name = "lblLema"
        lblLema.Text = "EDUCACIÓN" & vbCrLf & "DISCIPLINA" & vbCrLf & "PROGRESO"

        '
        ' pnlDatos
        '
        pnlDatos.BorderColor = Color.FromArgb(210, 228, 245)
        pnlDatos.BorderRadius = 8
        pnlDatos.BorderThickness = 1
        pnlDatos.Controls.Add(lblPersonal)
        pnlDatos.Controls.Add(cmbPersonalApoyo)
        pnlDatos.Controls.Add(lblDni)
        pnlDatos.Controls.Add(txtDniPersonal)
        pnlDatos.Controls.Add(lblArea)
        pnlDatos.Controls.Add(txtAreaPersonal)
        pnlDatos.Controls.Add(lblCargo)
        pnlDatos.Controls.Add(txtCargoPersonal)
        pnlDatos.Controls.Add(lblFecha)
        pnlDatos.Controls.Add(dtpFechaPersonal)
        pnlDatos.Controls.Add(lblHoraEntrada)
        pnlDatos.Controls.Add(dtpHoraEntrada)
        pnlDatos.Controls.Add(lblHoraSalida)
        pnlDatos.Controls.Add(dtpHoraSalida)
        pnlDatos.Controls.Add(lblEstado)
        pnlDatos.Controls.Add(cmbEstadoAsistenciaPersonal)
        pnlDatos.Controls.Add(lblObservacion)
        pnlDatos.Controls.Add(txtObservacionPersonal)
        pnlDatos.FillColor = Color.White
        pnlDatos.Location = New Point(16, 86)
        pnlDatos.Name = "pnlDatos"
        pnlDatos.Size = New Size(902, 196)
        pnlDatos.TabIndex = 1

        lblPersonal.AutoSize = True
        lblPersonal.BackColor = Color.Transparent
        lblPersonal.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblPersonal.ForeColor = Color.FromArgb(22, 50, 79)
        lblPersonal.Location = New Point(16, 18)
        lblPersonal.Name = "lblPersonal"
        lblPersonal.Text = "Personal:"

        cmbPersonalApoyo.BackColor = Color.Transparent
        cmbPersonalApoyo.BorderColor = Color.FromArgb(18, 95, 168)
        cmbPersonalApoyo.BorderRadius = 5
        cmbPersonalApoyo.DrawMode = DrawMode.OwnerDrawFixed
        cmbPersonalApoyo.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPersonalApoyo.Font = New Font("Segoe UI", 9.5F)
        cmbPersonalApoyo.ForeColor = Color.FromArgb(22, 50, 79)
        cmbPersonalApoyo.ItemHeight = 28
        cmbPersonalApoyo.Location = New Point(108, 12)
        cmbPersonalApoyo.Name = "cmbPersonalApoyo"
        cmbPersonalApoyo.Size = New Size(315, 34)
        cmbPersonalApoyo.TabIndex = 0

        lblDni.AutoSize = True
        lblDni.BackColor = Color.Transparent
        lblDni.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblDni.ForeColor = Color.FromArgb(22, 50, 79)
        lblDni.Location = New Point(445, 18)
        lblDni.Name = "lblDni"
        lblDni.Text = "DNI:"

        txtDniPersonal.BorderColor = Color.FromArgb(18, 95, 168)
        txtDniPersonal.BorderRadius = 5
        txtDniPersonal.Font = New Font("Segoe UI", 9.5F)
        txtDniPersonal.ForeColor = Color.FromArgb(22, 50, 79)
        txtDniPersonal.Location = New Point(515, 12)
        txtDniPersonal.Name = "txtDniPersonal"
        txtDniPersonal.ReadOnly = True
        txtDniPersonal.Size = New Size(130, 34)
        txtDniPersonal.TabIndex = 1

        lblFecha.AutoSize = True
        lblFecha.BackColor = Color.Transparent
        lblFecha.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblFecha.ForeColor = Color.FromArgb(22, 50, 79)
        lblFecha.Location = New Point(662, 18)
        lblFecha.Name = "lblFecha"
        lblFecha.Text = "Fecha:"

        dtpFechaPersonal.Font = New Font("Segoe UI", 9.5F)
        dtpFechaPersonal.Format = DateTimePickerFormat.[Short]
        dtpFechaPersonal.Location = New Point(722, 14)
        dtpFechaPersonal.Name = "dtpFechaPersonal"
        dtpFechaPersonal.Size = New Size(162, 25)
        dtpFechaPersonal.TabIndex = 2

        lblArea.AutoSize = True
        lblArea.BackColor = Color.Transparent
        lblArea.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblArea.ForeColor = Color.FromArgb(22, 50, 79)
        lblArea.Location = New Point(16, 62)
        lblArea.Name = "lblArea"
        lblArea.Text = "Área:"

        txtAreaPersonal.BorderColor = Color.FromArgb(18, 95, 168)
        txtAreaPersonal.BorderRadius = 5
        txtAreaPersonal.Font = New Font("Segoe UI", 9.5F)
        txtAreaPersonal.ForeColor = Color.FromArgb(22, 50, 79)
        txtAreaPersonal.Location = New Point(108, 56)
        txtAreaPersonal.Name = "txtAreaPersonal"
        txtAreaPersonal.ReadOnly = True
        txtAreaPersonal.Size = New Size(315, 34)
        txtAreaPersonal.TabIndex = 3

        lblCargo.AutoSize = True
        lblCargo.BackColor = Color.Transparent
        lblCargo.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblCargo.ForeColor = Color.FromArgb(22, 50, 79)
        lblCargo.Location = New Point(445, 62)
        lblCargo.Name = "lblCargo"
        lblCargo.Text = "Cargo:"

        txtCargoPersonal.BorderColor = Color.FromArgb(18, 95, 168)
        txtCargoPersonal.BorderRadius = 5
        txtCargoPersonal.Font = New Font("Segoe UI", 9.5F)
        txtCargoPersonal.ForeColor = Color.FromArgb(22, 50, 79)
        txtCargoPersonal.Location = New Point(515, 56)
        txtCargoPersonal.Name = "txtCargoPersonal"
        txtCargoPersonal.ReadOnly = True
        txtCargoPersonal.Size = New Size(369, 34)
        txtCargoPersonal.TabIndex = 4

        lblHoraEntrada.AutoSize = True
        lblHoraEntrada.BackColor = Color.Transparent
        lblHoraEntrada.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblHoraEntrada.ForeColor = Color.FromArgb(22, 50, 79)
        lblHoraEntrada.Location = New Point(16, 106)
        lblHoraEntrada.Name = "lblHoraEntrada"
        lblHoraEntrada.Text = "Entrada:"

        dtpHoraEntrada.CustomFormat = "HH:mm"
        dtpHoraEntrada.Font = New Font("Segoe UI", 9.5F)
        dtpHoraEntrada.Format = DateTimePickerFormat.Custom
        dtpHoraEntrada.Location = New Point(108, 102)
        dtpHoraEntrada.Name = "dtpHoraEntrada"
        dtpHoraEntrada.ShowUpDown = True
        dtpHoraEntrada.Size = New Size(115, 25)
        dtpHoraEntrada.TabIndex = 5

        lblHoraSalida.AutoSize = True
        lblHoraSalida.BackColor = Color.Transparent
        lblHoraSalida.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblHoraSalida.ForeColor = Color.FromArgb(22, 50, 79)
        lblHoraSalida.Location = New Point(242, 106)
        lblHoraSalida.Name = "lblHoraSalida"
        lblHoraSalida.Text = "Salida:"

        dtpHoraSalida.Checked = False
        dtpHoraSalida.CustomFormat = "HH:mm"
        dtpHoraSalida.Font = New Font("Segoe UI", 9.5F)
        dtpHoraSalida.Format = DateTimePickerFormat.Custom
        dtpHoraSalida.Location = New Point(304, 102)
        dtpHoraSalida.Name = "dtpHoraSalida"
        dtpHoraSalida.ShowCheckBox = True
        dtpHoraSalida.ShowUpDown = True
        dtpHoraSalida.Size = New Size(119, 25)
        dtpHoraSalida.TabIndex = 6

        lblEstado.AutoSize = True
        lblEstado.BackColor = Color.Transparent
        lblEstado.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblEstado.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstado.Location = New Point(445, 106)
        lblEstado.Name = "lblEstado"
        lblEstado.Text = "Estado:"

        cmbEstadoAsistenciaPersonal.BackColor = Color.Transparent
        cmbEstadoAsistenciaPersonal.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstadoAsistenciaPersonal.BorderRadius = 5
        cmbEstadoAsistenciaPersonal.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstadoAsistenciaPersonal.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoAsistenciaPersonal.Font = New Font("Segoe UI", 9.5F)
        cmbEstadoAsistenciaPersonal.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstadoAsistenciaPersonal.ItemHeight = 28
        cmbEstadoAsistenciaPersonal.Location = New Point(515, 100)
        cmbEstadoAsistenciaPersonal.Name = "cmbEstadoAsistenciaPersonal"
        cmbEstadoAsistenciaPersonal.Size = New Size(369, 34)
        cmbEstadoAsistenciaPersonal.TabIndex = 7

        lblObservacion.AutoSize = True
        lblObservacion.BackColor = Color.Transparent
        lblObservacion.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblObservacion.ForeColor = Color.FromArgb(22, 50, 79)
        lblObservacion.Location = New Point(16, 150)
        lblObservacion.Name = "lblObservacion"
        lblObservacion.Text = "Observación:"

        txtObservacionPersonal.BorderColor = Color.FromArgb(18, 95, 168)
        txtObservacionPersonal.BorderRadius = 5
        txtObservacionPersonal.Font = New Font("Segoe UI", 9.5F)
        txtObservacionPersonal.ForeColor = Color.FromArgb(22, 50, 79)
        txtObservacionPersonal.Location = New Point(108, 144)
        txtObservacionPersonal.Name = "txtObservacionPersonal"
        txtObservacionPersonal.PlaceholderText = "Observación o motivo de tardanza / permiso"
        txtObservacionPersonal.Size = New Size(776, 36)
        txtObservacionPersonal.TabIndex = 8

        '
        ' pnlBotones
        '
        pnlBotones.BackColor = Color.Transparent
        pnlBotones.Controls.Add(btnRegistrarEntrada)
        pnlBotones.Controls.Add(btnRegistrarSalida)
        pnlBotones.Controls.Add(btnGuardarAsistenciaPersonal)
        pnlBotones.Controls.Add(btnModificarAsistenciaPersonal)
        pnlBotones.Controls.Add(btnEliminarAsistenciaPersonal)
        pnlBotones.Controls.Add(btnLimpiarAsistenciaPersonal)
        pnlBotones.Location = New Point(16, 290)
        pnlBotones.Name = "pnlBotones"
        pnlBotones.Size = New Size(902, 46)
        pnlBotones.TabIndex = 2

        btnRegistrarEntrada.BorderRadius = 6
        btnRegistrarEntrada.Cursor = Cursors.Hand
        btnRegistrarEntrada.FillColor = Color.FromArgb(18, 95, 168)
        btnRegistrarEntrada.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnRegistrarEntrada.ForeColor = Color.White
        btnRegistrarEntrada.Location = New Point(0, 3)
        btnRegistrarEntrada.Name = "btnRegistrarEntrada"
        btnRegistrarEntrada.Size = New Size(140, 40)
        btnRegistrarEntrada.TabIndex = 0
        btnRegistrarEntrada.Text = "Registrar entrada"

        btnRegistrarSalida.BorderRadius = 6
        btnRegistrarSalida.Cursor = Cursors.Hand
        btnRegistrarSalida.FillColor = Color.FromArgb(229, 169, 40)
        btnRegistrarSalida.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnRegistrarSalida.ForeColor = Color.White
        btnRegistrarSalida.Location = New Point(152, 3)
        btnRegistrarSalida.Name = "btnRegistrarSalida"
        btnRegistrarSalida.Size = New Size(140, 40)
        btnRegistrarSalida.TabIndex = 1
        btnRegistrarSalida.Text = "Registrar salida"

        btnGuardarAsistenciaPersonal.BorderRadius = 6
        btnGuardarAsistenciaPersonal.Cursor = Cursors.Hand
        btnGuardarAsistenciaPersonal.FillColor = Color.FromArgb(46, 155, 98)
        btnGuardarAsistenciaPersonal.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnGuardarAsistenciaPersonal.ForeColor = Color.White
        btnGuardarAsistenciaPersonal.Location = New Point(304, 3)
        btnGuardarAsistenciaPersonal.Name = "btnGuardarAsistenciaPersonal"
        btnGuardarAsistenciaPersonal.Size = New Size(140, 40)
        btnGuardarAsistenciaPersonal.TabIndex = 2
        btnGuardarAsistenciaPersonal.Text = "Guardar"

        btnModificarAsistenciaPersonal.BorderRadius = 6
        btnModificarAsistenciaPersonal.Cursor = Cursors.Hand
        btnModificarAsistenciaPersonal.FillColor = Color.FromArgb(22, 119, 200)
        btnModificarAsistenciaPersonal.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnModificarAsistenciaPersonal.ForeColor = Color.White
        btnModificarAsistenciaPersonal.Location = New Point(456, 3)
        btnModificarAsistenciaPersonal.Name = "btnModificarAsistenciaPersonal"
        btnModificarAsistenciaPersonal.Size = New Size(140, 40)
        btnModificarAsistenciaPersonal.TabIndex = 3
        btnModificarAsistenciaPersonal.Text = "Modificar"

        btnEliminarAsistenciaPersonal.BorderRadius = 6
        btnEliminarAsistenciaPersonal.Cursor = Cursors.Hand
        btnEliminarAsistenciaPersonal.FillColor = Color.FromArgb(201, 54, 54)
        btnEliminarAsistenciaPersonal.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnEliminarAsistenciaPersonal.ForeColor = Color.White
        btnEliminarAsistenciaPersonal.Location = New Point(608, 3)
        btnEliminarAsistenciaPersonal.Name = "btnEliminarAsistenciaPersonal"
        btnEliminarAsistenciaPersonal.Size = New Size(140, 40)
        btnEliminarAsistenciaPersonal.TabIndex = 4
        btnEliminarAsistenciaPersonal.Text = "Eliminar"

        btnLimpiarAsistenciaPersonal.BorderRadius = 6
        btnLimpiarAsistenciaPersonal.Cursor = Cursors.Hand
        btnLimpiarAsistenciaPersonal.FillColor = Color.FromArgb(102, 120, 138)
        btnLimpiarAsistenciaPersonal.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnLimpiarAsistenciaPersonal.ForeColor = Color.White
        btnLimpiarAsistenciaPersonal.Location = New Point(760, 3)
        btnLimpiarAsistenciaPersonal.Name = "btnLimpiarAsistenciaPersonal"
        btnLimpiarAsistenciaPersonal.Size = New Size(142, 40)
        btnLimpiarAsistenciaPersonal.TabIndex = 5
        btnLimpiarAsistenciaPersonal.Text = "Limpiar"

        '
        ' pnlFiltros
        '
        pnlFiltros.BackColor = Color.FromArgb(234, 244, 252)
        pnlFiltros.Controls.Add(lblListado)
        pnlFiltros.Controls.Add(txtBuscarPersonal)
        pnlFiltros.Controls.Add(lblFiltroArea)
        pnlFiltros.Controls.Add(cmbFiltroAreaPersonal)
        pnlFiltros.Controls.Add(chkFiltrarFechaPersonal)
        pnlFiltros.Controls.Add(btnBuscarPersonal)
        pnlFiltros.Location = New Point(16, 344)
        pnlFiltros.Name = "pnlFiltros"
        pnlFiltros.Size = New Size(902, 74)
        pnlFiltros.TabIndex = 3

        lblListado.AutoSize = True
        lblListado.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblListado.ForeColor = Color.FromArgb(11, 60, 120)
        lblListado.Location = New Point(10, 8)
        lblListado.Name = "lblListado"
        lblListado.Text = "Historial y filtros de asistencia del personal de apoyo"

        txtBuscarPersonal.BorderColor = Color.FromArgb(18, 95, 168)
        txtBuscarPersonal.BorderRadius = 5
        txtBuscarPersonal.Font = New Font("Segoe UI", 9F)
        txtBuscarPersonal.ForeColor = Color.FromArgb(22, 50, 79)
        txtBuscarPersonal.Location = New Point(10, 34)
        txtBuscarPersonal.Name = "txtBuscarPersonal"
        txtBuscarPersonal.PlaceholderText = "Buscar por nombre, DNI o cargo..."
        txtBuscarPersonal.Size = New Size(280, 32)
        txtBuscarPersonal.TabIndex = 0

        lblFiltroArea.AutoSize = True
        lblFiltroArea.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        lblFiltroArea.ForeColor = Color.FromArgb(22, 50, 79)
        lblFiltroArea.Location = New Point(304, 41)
        lblFiltroArea.Name = "lblFiltroArea"
        lblFiltroArea.Text = "Área:"

        cmbFiltroAreaPersonal.BackColor = Color.Transparent
        cmbFiltroAreaPersonal.BorderColor = Color.FromArgb(18, 95, 168)
        cmbFiltroAreaPersonal.BorderRadius = 5
        cmbFiltroAreaPersonal.DrawMode = DrawMode.OwnerDrawFixed
        cmbFiltroAreaPersonal.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFiltroAreaPersonal.Font = New Font("Segoe UI", 9F)
        cmbFiltroAreaPersonal.ForeColor = Color.FromArgb(22, 50, 79)
        cmbFiltroAreaPersonal.ItemHeight = 26
        cmbFiltroAreaPersonal.Location = New Point(350, 34)
        cmbFiltroAreaPersonal.Name = "cmbFiltroAreaPersonal"
        cmbFiltroAreaPersonal.Size = New Size(240, 32)
        cmbFiltroAreaPersonal.TabIndex = 1

        chkFiltrarFechaPersonal.AutoSize = True
        chkFiltrarFechaPersonal.Font = New Font("Segoe UI", 9F)
        chkFiltrarFechaPersonal.ForeColor = Color.FromArgb(11, 60, 120)
        chkFiltrarFechaPersonal.Location = New Point(606, 40)
        chkFiltrarFechaPersonal.Name = "chkFiltrarFechaPersonal"
        chkFiltrarFechaPersonal.Text = "Filtrar por fecha"
        chkFiltrarFechaPersonal.TabIndex = 2

        btnBuscarPersonal.BorderRadius = 5
        btnBuscarPersonal.Cursor = Cursors.Hand
        btnBuscarPersonal.FillColor = Color.FromArgb(22, 119, 200)
        btnBuscarPersonal.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnBuscarPersonal.ForeColor = Color.White
        btnBuscarPersonal.Location = New Point(758, 34)
        btnBuscarPersonal.Name = "btnBuscarPersonal"
        btnBuscarPersonal.Size = New Size(132, 32)
        btnBuscarPersonal.TabIndex = 3
        btnBuscarPersonal.Text = "Buscar / Filtrar"

        '
        ' dgvAsistenciaPersonal
        '
        DataGridViewCellStyle1.BackColor = Color.FromArgb(245, 250, 254)
        dgvAsistenciaPersonal.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvAsistenciaPersonal.BorderStyle = BorderStyle.FixedSingle
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(11, 60, 120)
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 95, 168)
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        dgvAsistenciaPersonal.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvAsistenciaPersonal.ColumnHeadersHeight = 34
        dgvAsistenciaPersonal.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(22, 50, 79)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(234, 244, 252)
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(11, 60, 120)
        dgvAsistenciaPersonal.DefaultCellStyle = DataGridViewCellStyle3
        dgvAsistenciaPersonal.EnableHeadersVisualStyles = False
        dgvAsistenciaPersonal.GridColor = Color.FromArgb(210, 228, 245)
        dgvAsistenciaPersonal.Location = New Point(16, 424)
        dgvAsistenciaPersonal.Name = "dgvAsistenciaPersonal"
        dgvAsistenciaPersonal.RowHeadersVisible = False
        dgvAsistenciaPersonal.RowTemplate.Height = 28
        dgvAsistenciaPersonal.Size = New Size(902, 274)
        dgvAsistenciaPersonal.TabIndex = 4
        dgvAsistenciaPersonal.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 250, 254)
        dgvAsistenciaPersonal.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(11, 60, 120)
        dgvAsistenciaPersonal.ThemeStyle.HeaderStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        dgvAsistenciaPersonal.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgvAsistenciaPersonal.ThemeStyle.HeaderStyle.Height = 34
        dgvAsistenciaPersonal.ThemeStyle.RowsStyle.Font = New Font("Segoe UI", 9.5F)
        dgvAsistenciaPersonal.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(22, 50, 79)
        dgvAsistenciaPersonal.ThemeStyle.RowsStyle.Height = 28

        '
        ' pnlInferior
        '
        pnlInferior.BackColor = Color.FromArgb(234, 244, 252)
        pnlInferior.Controls.Add(lblTotalAsistenciaPersonal)
        pnlInferior.Controls.Add(btnCerrarAsistenciaPersonal)
        pnlInferior.Dock = DockStyle.Bottom
        pnlInferior.Location = New Point(0, 706)
        pnlInferior.Name = "pnlInferior"
        pnlInferior.Size = New Size(934, 54)
        pnlInferior.TabIndex = 5

        lblTotalAsistenciaPersonal.AutoSize = True
        lblTotalAsistenciaPersonal.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTotalAsistenciaPersonal.ForeColor = Color.FromArgb(11, 60, 120)
        lblTotalAsistenciaPersonal.Location = New Point(16, 17)
        lblTotalAsistenciaPersonal.Name = "lblTotalAsistenciaPersonal"
        lblTotalAsistenciaPersonal.TabIndex = 0
        lblTotalAsistenciaPersonal.Text = "Total de registros: 0"

        btnCerrarAsistenciaPersonal.BorderRadius = 6
        btnCerrarAsistenciaPersonal.Cursor = Cursors.Hand
        btnCerrarAsistenciaPersonal.FillColor = Color.FromArgb(102, 120, 138)
        btnCerrarAsistenciaPersonal.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnCerrarAsistenciaPersonal.ForeColor = Color.White
        btnCerrarAsistenciaPersonal.Location = New Point(798, 7)
        btnCerrarAsistenciaPersonal.Name = "btnCerrarAsistenciaPersonal"
        btnCerrarAsistenciaPersonal.Size = New Size(120, 40)
        btnCerrarAsistenciaPersonal.TabIndex = 1
        btnCerrarAsistenciaPersonal.Text = "Cerrar"

        '
        ' FrmAsistenciaPersonal
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(245, 250, 254)
        ClientSize = New Size(934, 760)
        Controls.Add(dgvAsistenciaPersonal)
        Controls.Add(pnlFiltros)
        Controls.Add(pnlBotones)
        Controls.Add(pnlDatos)
        Controls.Add(pnlInferior)
        Controls.Add(pnlEncabezado)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "FrmAsistenciaPersonal"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Asistencia de Personal de Apoyo"

        pnlEncabezado.ResumeLayout(False)
        pnlEncabezado.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlDatos.ResumeLayout(False)
        pnlDatos.PerformLayout()
        pnlBotones.ResumeLayout(False)
        pnlFiltros.ResumeLayout(False)
        pnlFiltros.PerformLayout()
        CType(dgvAsistenciaPersonal, ComponentModel.ISupportInitialize).EndInit()
        pnlInferior.ResumeLayout(False)
        pnlInferior.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlEncabezado As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblSubtitulo As Label
    Friend WithEvents lblSeparador As Label
    Friend WithEvents lblLema As Label

    Friend WithEvents pnlDatos As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblPersonal As Label
    Friend WithEvents cmbPersonalApoyo As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblDni As Label
    Friend WithEvents txtDniPersonal As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblArea As Label
    Friend WithEvents txtAreaPersonal As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblCargo As Label
    Friend WithEvents txtCargoPersonal As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblFecha As Label
    Friend WithEvents dtpFechaPersonal As DateTimePicker
    Friend WithEvents lblHoraEntrada As Label
    Friend WithEvents dtpHoraEntrada As DateTimePicker
    Friend WithEvents lblHoraSalida As Label
    Friend WithEvents dtpHoraSalida As DateTimePicker
    Friend WithEvents lblEstado As Label
    Friend WithEvents cmbEstadoAsistenciaPersonal As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblObservacion As Label
    Friend WithEvents txtObservacionPersonal As Guna.UI2.WinForms.Guna2TextBox

    Friend WithEvents pnlBotones As Panel
    Friend WithEvents btnRegistrarEntrada As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnRegistrarSalida As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarAsistenciaPersonal As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarAsistenciaPersonal As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarAsistenciaPersonal As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarAsistenciaPersonal As Guna.UI2.WinForms.Guna2Button

    Friend WithEvents pnlFiltros As Panel
    Friend WithEvents lblListado As Label
    Friend WithEvents txtBuscarPersonal As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblFiltroArea As Label
    Friend WithEvents cmbFiltroAreaPersonal As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents chkFiltrarFechaPersonal As CheckBox
    Friend WithEvents btnBuscarPersonal As Guna.UI2.WinForms.Guna2Button

    Friend WithEvents dgvAsistenciaPersonal As Guna.UI2.WinForms.Guna2DataGridView

    Friend WithEvents pnlInferior As Panel
    Friend WithEvents lblTotalAsistenciaPersonal As Label
    Friend WithEvents btnCerrarAsistenciaPersonal As Guna.UI2.WinForms.Guna2Button
End Class
