<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAsistencia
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
        lblPeriodo = New Label()
        cmbPeriodoAsistencia = New Guna.UI2.WinForms.Guna2ComboBox()
        lblCurso = New Label()
        cmbCursoAsistencia = New Guna.UI2.WinForms.Guna2ComboBox()
        lblDocente = New Label()
        cmbDocenteAsistencia = New Guna.UI2.WinForms.Guna2ComboBox()
        lblFecha = New Label()
        dtpFechaAsistencia = New DateTimePicker()
        lblEstudiante = New Label()
        cmbEstudianteAsistencia = New Guna.UI2.WinForms.Guna2ComboBox()
        lblEstado = New Label()
        cmbEstadoAsistencia = New Guna.UI2.WinForms.Guna2ComboBox()
        lblObservacion = New Label()
        txtObservacionAsistencia = New Guna.UI2.WinForms.Guna2TextBox()
        chkFiltrarFecha = New CheckBox()

        pnlBotones = New Panel()
        btnGuardarAsistencia = New Guna.UI2.WinForms.Guna2Button()
        btnModificarAsistencia = New Guna.UI2.WinForms.Guna2Button()
        btnEliminarAsistencia = New Guna.UI2.WinForms.Guna2Button()
        btnLimpiarAsistencia = New Guna.UI2.WinForms.Guna2Button()

        lblListado = New Label()
        lblTotalAsistencias = New Label()
        dgvEstudiantesAsistencia = New Guna.UI2.WinForms.Guna2DataGridView()

        pnlInferior = New Panel()
        btnCerrarAsistencia = New Guna.UI2.WinForms.Guna2Button()

        pnlEncabezado.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlDatos.SuspendLayout()
        pnlBotones.SuspendLayout()
        CType(dgvEstudiantesAsistencia, ComponentModel.ISupportInitialize).BeginInit()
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
        pnlEncabezado.Size = New Size(884, 76)
        pnlEncabezado.TabIndex = 0

        picLogo.Image = My.Resources.Resources.asistencia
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
        lblTitulo.Text = "REGISTRO DE ASISTENCIA ESTUDIANTIL"

        lblSubtitulo.AutoSize = True
        lblSubtitulo.Font = New Font("Segoe UI", 9.5F)
        lblSubtitulo.ForeColor = Color.FromArgb(22, 50, 79)
        lblSubtitulo.Location = New Point(88, 42)
        lblSubtitulo.Name = "lblSubtitulo"
        lblSubtitulo.Text = "Control de asistencia de estudiantes matriculados por periodo y curso"

        lblSeparador.AutoSize = True
        lblSeparador.ForeColor = Color.FromArgb(18, 95, 168)
        lblSeparador.Location = New Point(740, 4)
        lblSeparador.Name = "lblSeparador"
        lblSeparador.Text = "|" & vbCrLf & "|" & vbCrLf & "|" & vbCrLf & "|"

        lblLema.AutoSize = True
        lblLema.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        lblLema.ForeColor = Color.FromArgb(11, 60, 120)
        lblLema.Location = New Point(756, 8)
        lblLema.Name = "lblLema"
        lblLema.Text = "EDUCACIÓN" & vbCrLf & "DISCIPLINA" & vbCrLf & "PROGRESO"

        '
        ' pnlDatos
        '
        pnlDatos.BorderColor = Color.FromArgb(210, 228, 245)
        pnlDatos.BorderRadius = 8
        pnlDatos.BorderThickness = 1
        pnlDatos.Controls.Add(lblPeriodo)
        pnlDatos.Controls.Add(cmbPeriodoAsistencia)
        pnlDatos.Controls.Add(lblCurso)
        pnlDatos.Controls.Add(cmbCursoAsistencia)
        pnlDatos.Controls.Add(lblDocente)
        pnlDatos.Controls.Add(cmbDocenteAsistencia)
        pnlDatos.Controls.Add(lblFecha)
        pnlDatos.Controls.Add(dtpFechaAsistencia)
        pnlDatos.Controls.Add(lblEstudiante)
        pnlDatos.Controls.Add(cmbEstudianteAsistencia)
        pnlDatos.Controls.Add(lblEstado)
        pnlDatos.Controls.Add(cmbEstadoAsistencia)
        pnlDatos.Controls.Add(lblObservacion)
        pnlDatos.Controls.Add(txtObservacionAsistencia)
        pnlDatos.Controls.Add(chkFiltrarFecha)
        pnlDatos.FillColor = Color.White
        pnlDatos.Location = New Point(16, 88)
        pnlDatos.Name = "pnlDatos"
        pnlDatos.Size = New Size(852, 206)
        pnlDatos.TabIndex = 1

        lblPeriodo.AutoSize = True
        lblPeriodo.BackColor = Color.Transparent
        lblPeriodo.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblPeriodo.ForeColor = Color.FromArgb(22, 50, 79)
        lblPeriodo.Location = New Point(16, 18)
        lblPeriodo.Name = "lblPeriodo"
        lblPeriodo.Text = "Periodo:"

        cmbPeriodoAsistencia.BackColor = Color.Transparent
        cmbPeriodoAsistencia.BorderColor = Color.FromArgb(18, 95, 168)
        cmbPeriodoAsistencia.BorderRadius = 5
        cmbPeriodoAsistencia.DrawMode = DrawMode.OwnerDrawFixed
        cmbPeriodoAsistencia.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriodoAsistencia.Font = New Font("Segoe UI", 9.5F)
        cmbPeriodoAsistencia.ForeColor = Color.FromArgb(22, 50, 79)
        cmbPeriodoAsistencia.ItemHeight = 28
        cmbPeriodoAsistencia.Location = New Point(112, 12)
        cmbPeriodoAsistencia.Name = "cmbPeriodoAsistencia"
        cmbPeriodoAsistencia.Size = New Size(290, 34)
        cmbPeriodoAsistencia.TabIndex = 0

        lblCurso.AutoSize = True
        lblCurso.BackColor = Color.Transparent
        lblCurso.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblCurso.ForeColor = Color.FromArgb(22, 50, 79)
        lblCurso.Location = New Point(430, 18)
        lblCurso.Name = "lblCurso"
        lblCurso.Text = "Curso:"

        cmbCursoAsistencia.BackColor = Color.Transparent
        cmbCursoAsistencia.BorderColor = Color.FromArgb(18, 95, 168)
        cmbCursoAsistencia.BorderRadius = 5
        cmbCursoAsistencia.DrawMode = DrawMode.OwnerDrawFixed
        cmbCursoAsistencia.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCursoAsistencia.Font = New Font("Segoe UI", 9.5F)
        cmbCursoAsistencia.ForeColor = Color.FromArgb(22, 50, 79)
        cmbCursoAsistencia.ItemHeight = 28
        cmbCursoAsistencia.Location = New Point(520, 12)
        cmbCursoAsistencia.Name = "cmbCursoAsistencia"
        cmbCursoAsistencia.Size = New Size(314, 34)
        cmbCursoAsistencia.TabIndex = 1

        lblDocente.AutoSize = True
        lblDocente.BackColor = Color.Transparent
        lblDocente.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblDocente.ForeColor = Color.FromArgb(22, 50, 79)
        lblDocente.Location = New Point(16, 62)
        lblDocente.Name = "lblDocente"
        lblDocente.Text = "Docente:"

        cmbDocenteAsistencia.BackColor = Color.Transparent
        cmbDocenteAsistencia.BorderColor = Color.FromArgb(18, 95, 168)
        cmbDocenteAsistencia.BorderRadius = 5
        cmbDocenteAsistencia.DrawMode = DrawMode.OwnerDrawFixed
        cmbDocenteAsistencia.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDocenteAsistencia.Font = New Font("Segoe UI", 9.5F)
        cmbDocenteAsistencia.ForeColor = Color.FromArgb(22, 50, 79)
        cmbDocenteAsistencia.ItemHeight = 28
        cmbDocenteAsistencia.Location = New Point(112, 56)
        cmbDocenteAsistencia.Name = "cmbDocenteAsistencia"
        cmbDocenteAsistencia.Size = New Size(290, 34)
        cmbDocenteAsistencia.TabIndex = 2

        lblFecha.AutoSize = True
        lblFecha.BackColor = Color.Transparent
        lblFecha.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblFecha.ForeColor = Color.FromArgb(22, 50, 79)
        lblFecha.Location = New Point(430, 62)
        lblFecha.Name = "lblFecha"
        lblFecha.Text = "Fecha:"

        dtpFechaAsistencia.Font = New Font("Segoe UI", 9.5F)
        dtpFechaAsistencia.Format = DateTimePickerFormat.[Short]
        dtpFechaAsistencia.Location = New Point(520, 58)
        dtpFechaAsistencia.Name = "dtpFechaAsistencia"
        dtpFechaAsistencia.Size = New Size(155, 25)
        dtpFechaAsistencia.TabIndex = 3

        chkFiltrarFecha.AutoSize = True
        chkFiltrarFecha.BackColor = Color.Transparent
        chkFiltrarFecha.Checked = True
        chkFiltrarFecha.CheckState = CheckState.Checked
        chkFiltrarFecha.Font = New Font("Segoe UI", 9F)
        chkFiltrarFecha.ForeColor = Color.FromArgb(11, 60, 120)
        chkFiltrarFecha.Location = New Point(688, 61)
        chkFiltrarFecha.Name = "chkFiltrarFecha"
        chkFiltrarFecha.Text = "Filtrar por fecha"
        chkFiltrarFecha.TabIndex = 4

        lblEstudiante.AutoSize = True
        lblEstudiante.BackColor = Color.Transparent
        lblEstudiante.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblEstudiante.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstudiante.Location = New Point(16, 106)
        lblEstudiante.Name = "lblEstudiante"
        lblEstudiante.Text = "Estudiante:"

        cmbEstudianteAsistencia.BackColor = Color.Transparent
        cmbEstudianteAsistencia.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstudianteAsistencia.BorderRadius = 5
        cmbEstudianteAsistencia.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstudianteAsistencia.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstudianteAsistencia.Font = New Font("Segoe UI", 9.5F)
        cmbEstudianteAsistencia.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstudianteAsistencia.ItemHeight = 28
        cmbEstudianteAsistencia.Location = New Point(112, 100)
        cmbEstudianteAsistencia.Name = "cmbEstudianteAsistencia"
        cmbEstudianteAsistencia.Size = New Size(290, 34)
        cmbEstudianteAsistencia.TabIndex = 5

        lblEstado.AutoSize = True
        lblEstado.BackColor = Color.Transparent
        lblEstado.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblEstado.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstado.Location = New Point(430, 106)
        lblEstado.Name = "lblEstado"
        lblEstado.Text = "Estado:"

        cmbEstadoAsistencia.BackColor = Color.Transparent
        cmbEstadoAsistencia.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstadoAsistencia.BorderRadius = 5
        cmbEstadoAsistencia.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstadoAsistencia.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoAsistencia.Font = New Font("Segoe UI", 9.5F)
        cmbEstadoAsistencia.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstadoAsistencia.ItemHeight = 28
        cmbEstadoAsistencia.Location = New Point(520, 100)
        cmbEstadoAsistencia.Name = "cmbEstadoAsistencia"
        cmbEstadoAsistencia.Size = New Size(314, 34)
        cmbEstadoAsistencia.TabIndex = 6

        lblObservacion.AutoSize = True
        lblObservacion.BackColor = Color.Transparent
        lblObservacion.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblObservacion.ForeColor = Color.FromArgb(22, 50, 79)
        lblObservacion.Location = New Point(16, 152)
        lblObservacion.Name = "lblObservacion"
        lblObservacion.Text = "Observación:"

        txtObservacionAsistencia.BorderColor = Color.FromArgb(18, 95, 168)
        txtObservacionAsistencia.BorderRadius = 5
        txtObservacionAsistencia.Font = New Font("Segoe UI", 9.5F)
        txtObservacionAsistencia.ForeColor = Color.FromArgb(22, 50, 79)
        txtObservacionAsistencia.Location = New Point(112, 146)
        txtObservacionAsistencia.Name = "txtObservacionAsistencia"
        txtObservacionAsistencia.PlaceholderText = "Detalle o justificación de asistencia (opcional)"
        txtObservacionAsistencia.Size = New Size(722, 42)
        txtObservacionAsistencia.TabIndex = 7

        '
        ' pnlBotones
        '
        pnlBotones.BackColor = Color.Transparent
        pnlBotones.Controls.Add(btnGuardarAsistencia)
        pnlBotones.Controls.Add(btnModificarAsistencia)
        pnlBotones.Controls.Add(btnEliminarAsistencia)
        pnlBotones.Controls.Add(btnLimpiarAsistencia)
        pnlBotones.Location = New Point(16, 304)
        pnlBotones.Name = "pnlBotones"
        pnlBotones.Size = New Size(852, 48)
        pnlBotones.TabIndex = 2

        btnGuardarAsistencia.BorderRadius = 6
        btnGuardarAsistencia.Cursor = Cursors.Hand
        btnGuardarAsistencia.FillColor = Color.FromArgb(46, 155, 98)
        btnGuardarAsistencia.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnGuardarAsistencia.ForeColor = Color.White
        btnGuardarAsistencia.Location = New Point(0, 4)
        btnGuardarAsistencia.Name = "btnGuardarAsistencia"
        btnGuardarAsistencia.Size = New Size(195, 40)
        btnGuardarAsistencia.TabIndex = 0
        btnGuardarAsistencia.Text = "Guardar asistencia"

        btnModificarAsistencia.BorderRadius = 6
        btnModificarAsistencia.Cursor = Cursors.Hand
        btnModificarAsistencia.FillColor = Color.FromArgb(22, 119, 200)
        btnModificarAsistencia.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnModificarAsistencia.ForeColor = Color.White
        btnModificarAsistencia.Location = New Point(219, 4)
        btnModificarAsistencia.Name = "btnModificarAsistencia"
        btnModificarAsistencia.Size = New Size(195, 40)
        btnModificarAsistencia.TabIndex = 1
        btnModificarAsistencia.Text = "Modificar asistencia"

        btnEliminarAsistencia.BorderRadius = 6
        btnEliminarAsistencia.Cursor = Cursors.Hand
        btnEliminarAsistencia.FillColor = Color.FromArgb(201, 54, 54)
        btnEliminarAsistencia.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnEliminarAsistencia.ForeColor = Color.White
        btnEliminarAsistencia.Location = New Point(438, 4)
        btnEliminarAsistencia.Name = "btnEliminarAsistencia"
        btnEliminarAsistencia.Size = New Size(195, 40)
        btnEliminarAsistencia.TabIndex = 2
        btnEliminarAsistencia.Text = "Eliminar asistencia"

        btnLimpiarAsistencia.BorderRadius = 6
        btnLimpiarAsistencia.Cursor = Cursors.Hand
        btnLimpiarAsistencia.FillColor = Color.FromArgb(102, 120, 138)
        btnLimpiarAsistencia.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnLimpiarAsistencia.ForeColor = Color.White
        btnLimpiarAsistencia.Location = New Point(657, 4)
        btnLimpiarAsistencia.Name = "btnLimpiarAsistencia"
        btnLimpiarAsistencia.Size = New Size(195, 40)
        btnLimpiarAsistencia.TabIndex = 3
        btnLimpiarAsistencia.Text = "Limpiar"

        '
        ' lblListado & lblTotalAsistencias
        '
        lblListado.BackColor = Color.FromArgb(234, 244, 252)
        lblListado.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblListado.ForeColor = Color.FromArgb(11, 60, 120)
        lblListado.Location = New Point(16, 360)
        lblListado.Name = "lblListado"
        lblListado.Size = New Size(610, 26)
        lblListado.TabIndex = 3
        lblListado.Text = "  Estudiantes matriculados y registro de asistencia"
        lblListado.TextAlign = ContentAlignment.MiddleLeft

        lblTotalAsistencias.BackColor = Color.FromArgb(234, 244, 252)
        lblTotalAsistencias.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTotalAsistencias.ForeColor = Color.FromArgb(11, 60, 120)
        lblTotalAsistencias.Location = New Point(626, 360)
        lblTotalAsistencias.Name = "lblTotalAsistencias"
        lblTotalAsistencias.Size = New Size(242, 26)
        lblTotalAsistencias.TabIndex = 4
        lblTotalAsistencias.Text = "Total de registros: 0  "
        lblTotalAsistencias.TextAlign = ContentAlignment.MiddleRight

        '
        ' dgvEstudiantesAsistencia
        '
        DataGridViewCellStyle1.BackColor = Color.FromArgb(245, 250, 254)
        dgvEstudiantesAsistencia.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvEstudiantesAsistencia.BorderStyle = BorderStyle.FixedSingle
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(11, 60, 120)
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 95, 168)
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        dgvEstudiantesAsistencia.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvEstudiantesAsistencia.ColumnHeadersHeight = 34
        dgvEstudiantesAsistencia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(22, 50, 79)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(234, 244, 252)
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(11, 60, 120)
        dgvEstudiantesAsistencia.DefaultCellStyle = DataGridViewCellStyle3
        dgvEstudiantesAsistencia.EnableHeadersVisualStyles = False
        dgvEstudiantesAsistencia.GridColor = Color.FromArgb(210, 228, 245)
        dgvEstudiantesAsistencia.Location = New Point(16, 392)
        dgvEstudiantesAsistencia.Name = "dgvEstudiantesAsistencia"
        dgvEstudiantesAsistencia.RowHeadersVisible = False
        dgvEstudiantesAsistencia.RowTemplate.Height = 28
        dgvEstudiantesAsistencia.Size = New Size(852, 260)
        dgvEstudiantesAsistencia.TabIndex = 5
        dgvEstudiantesAsistencia.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 250, 254)
        dgvEstudiantesAsistencia.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(11, 60, 120)
        dgvEstudiantesAsistencia.ThemeStyle.HeaderStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        dgvEstudiantesAsistencia.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgvEstudiantesAsistencia.ThemeStyle.HeaderStyle.Height = 34
        dgvEstudiantesAsistencia.ThemeStyle.RowsStyle.Font = New Font("Segoe UI", 9.5F)
        dgvEstudiantesAsistencia.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(22, 50, 79)
        dgvEstudiantesAsistencia.ThemeStyle.RowsStyle.Height = 28

        '
        ' pnlInferior
        '
        pnlInferior.BackColor = Color.FromArgb(234, 244, 252)
        pnlInferior.Controls.Add(btnCerrarAsistencia)
        pnlInferior.Dock = DockStyle.Bottom
        pnlInferior.Location = New Point(0, 666)
        pnlInferior.Name = "pnlInferior"
        pnlInferior.Size = New Size(884, 54)
        pnlInferior.TabIndex = 6

        btnCerrarAsistencia.BorderRadius = 6
        btnCerrarAsistencia.Cursor = Cursors.Hand
        btnCerrarAsistencia.FillColor = Color.FromArgb(102, 120, 138)
        btnCerrarAsistencia.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnCerrarAsistencia.ForeColor = Color.White
        btnCerrarAsistencia.Location = New Point(748, 7)
        btnCerrarAsistencia.Name = "btnCerrarAsistencia"
        btnCerrarAsistencia.Size = New Size(120, 40)
        btnCerrarAsistencia.TabIndex = 0
        btnCerrarAsistencia.Text = "Cerrar"

        '
        ' FrmAsistencia
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(245, 250, 254)
        ClientSize = New Size(884, 720)
        Controls.Add(dgvEstudiantesAsistencia)
        Controls.Add(lblTotalAsistencias)
        Controls.Add(lblListado)
        Controls.Add(pnlBotones)
        Controls.Add(pnlDatos)
        Controls.Add(pnlInferior)
        Controls.Add(pnlEncabezado)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "FrmAsistencia"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Registro de Asistencia Estudiantil"

        pnlEncabezado.ResumeLayout(False)
        pnlEncabezado.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlDatos.ResumeLayout(False)
        pnlDatos.PerformLayout()
        pnlBotones.ResumeLayout(False)
        CType(dgvEstudiantesAsistencia, ComponentModel.ISupportInitialize).EndInit()
        pnlInferior.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlEncabezado As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblSubtitulo As Label
    Friend WithEvents lblSeparador As Label
    Friend WithEvents lblLema As Label

    Friend WithEvents pnlDatos As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblPeriodo As Label
    Friend WithEvents cmbPeriodoAsistencia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblCurso As Label
    Friend WithEvents cmbCursoAsistencia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblDocente As Label
    Friend WithEvents cmbDocenteAsistencia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblFecha As Label
    Friend WithEvents dtpFechaAsistencia As DateTimePicker
    Friend WithEvents chkFiltrarFecha As CheckBox
    Friend WithEvents lblEstudiante As Label
    Friend WithEvents cmbEstudianteAsistencia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblEstado As Label
    Friend WithEvents cmbEstadoAsistencia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblObservacion As Label
    Friend WithEvents txtObservacionAsistencia As Guna.UI2.WinForms.Guna2TextBox

    Friend WithEvents pnlBotones As Panel
    Friend WithEvents btnGuardarAsistencia As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarAsistencia As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarAsistencia As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarAsistencia As Guna.UI2.WinForms.Guna2Button

    Friend WithEvents lblListado As Label
    Friend WithEvents lblTotalAsistencias As Label
    Friend WithEvents dgvEstudiantesAsistencia As Guna.UI2.WinForms.Guna2DataGridView

    Friend WithEvents pnlInferior As Panel
    Friend WithEvents btnCerrarAsistencia As Guna.UI2.WinForms.Guna2Button
End Class
