<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmNotas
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
        cmbPeriodoNota = New Guna.UI2.WinForms.Guna2ComboBox()
        lblCurso = New Label()
        cmbCursoNota = New Guna.UI2.WinForms.Guna2ComboBox()
        lblDocente = New Label()
        cmbDocenteNota = New Guna.UI2.WinForms.Guna2ComboBox()
        lblEstudiante = New Label()
        cmbEstudianteNota = New Guna.UI2.WinForms.Guna2ComboBox()
        lblTipoEvaluacion = New Label()
        cmbTipoEvaluacion = New Guna.UI2.WinForms.Guna2ComboBox()
        lblNota = New Label()
        txtNota = New Guna.UI2.WinForms.Guna2TextBox()
        lblPorcentaje = New Label()
        nudPorcentaje = New Guna.UI2.WinForms.Guna2NumericUpDown()
        lblObservacion = New Label()
        txtObservacionNota = New Guna.UI2.WinForms.Guna2TextBox()

        pnlBotones = New Panel()
        btnGuardarNota = New Guna.UI2.WinForms.Guna2Button()
        btnModificarNota = New Guna.UI2.WinForms.Guna2Button()
        btnEliminarNota = New Guna.UI2.WinForms.Guna2Button()
        btnLimpiarNota = New Guna.UI2.WinForms.Guna2Button()

        lblListado = New Label()
        lblPromedioAcademico = New Label()
        dgvNotas = New Guna.UI2.WinForms.Guna2DataGridView()

        pnlInferior = New Panel()
        lblTotalNotas = New Label()
        btnCerrarNotas = New Guna.UI2.WinForms.Guna2Button()

        pnlEncabezado.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlDatos.SuspendLayout()
        CType(nudPorcentaje, ComponentModel.ISupportInitialize).BeginInit()
        pnlBotones.SuspendLayout()
        CType(dgvNotas, ComponentModel.ISupportInitialize).BeginInit()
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

        picLogo.Image = My.Resources.Resources.calificaciones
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
        lblTitulo.Text = "REGISTRO DE CALIFICACIONES"

        lblSubtitulo.AutoSize = True
        lblSubtitulo.Font = New Font("Segoe UI", 9.5F)
        lblSubtitulo.ForeColor = Color.FromArgb(22, 50, 79)
        lblSubtitulo.Location = New Point(88, 42)
        lblSubtitulo.Name = "lblSubtitulo"
        lblSubtitulo.Text = "Gestión de notas y promedio académico por periodo y curso"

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
        pnlDatos.Controls.Add(cmbPeriodoNota)
        pnlDatos.Controls.Add(lblCurso)
        pnlDatos.Controls.Add(cmbCursoNota)
        pnlDatos.Controls.Add(lblDocente)
        pnlDatos.Controls.Add(cmbDocenteNota)
        pnlDatos.Controls.Add(lblEstudiante)
        pnlDatos.Controls.Add(cmbEstudianteNota)
        pnlDatos.Controls.Add(lblTipoEvaluacion)
        pnlDatos.Controls.Add(cmbTipoEvaluacion)
        pnlDatos.Controls.Add(lblNota)
        pnlDatos.Controls.Add(txtNota)
        pnlDatos.Controls.Add(lblPorcentaje)
        pnlDatos.Controls.Add(nudPorcentaje)
        pnlDatos.Controls.Add(lblObservacion)
        pnlDatos.Controls.Add(txtObservacionNota)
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

        cmbPeriodoNota.BackColor = Color.Transparent
        cmbPeriodoNota.BorderColor = Color.FromArgb(18, 95, 168)
        cmbPeriodoNota.BorderRadius = 5
        cmbPeriodoNota.DrawMode = DrawMode.OwnerDrawFixed
        cmbPeriodoNota.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriodoNota.Font = New Font("Segoe UI", 9.5F)
        cmbPeriodoNota.ForeColor = Color.FromArgb(22, 50, 79)
        cmbPeriodoNota.ItemHeight = 28
        cmbPeriodoNota.Location = New Point(118, 12)
        cmbPeriodoNota.Name = "cmbPeriodoNota"
        cmbPeriodoNota.Size = New Size(286, 34)
        cmbPeriodoNota.TabIndex = 0

        lblCurso.AutoSize = True
        lblCurso.BackColor = Color.Transparent
        lblCurso.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblCurso.ForeColor = Color.FromArgb(22, 50, 79)
        lblCurso.Location = New Point(426, 18)
        lblCurso.Name = "lblCurso"
        lblCurso.Text = "Curso:"

        cmbCursoNota.BackColor = Color.Transparent
        cmbCursoNota.BorderColor = Color.FromArgb(18, 95, 168)
        cmbCursoNota.BorderRadius = 5
        cmbCursoNota.DrawMode = DrawMode.OwnerDrawFixed
        cmbCursoNota.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCursoNota.Font = New Font("Segoe UI", 9.5F)
        cmbCursoNota.ForeColor = Color.FromArgb(22, 50, 79)
        cmbCursoNota.ItemHeight = 28
        cmbCursoNota.Location = New Point(528, 12)
        cmbCursoNota.Name = "cmbCursoNota"
        cmbCursoNota.Size = New Size(306, 34)
        cmbCursoNota.TabIndex = 1

        lblDocente.AutoSize = True
        lblDocente.BackColor = Color.Transparent
        lblDocente.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblDocente.ForeColor = Color.FromArgb(22, 50, 79)
        lblDocente.Location = New Point(16, 62)
        lblDocente.Name = "lblDocente"
        lblDocente.Text = "Docente:"

        cmbDocenteNota.BackColor = Color.Transparent
        cmbDocenteNota.BorderColor = Color.FromArgb(18, 95, 168)
        cmbDocenteNota.BorderRadius = 5
        cmbDocenteNota.DrawMode = DrawMode.OwnerDrawFixed
        cmbDocenteNota.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDocenteNota.Font = New Font("Segoe UI", 9.5F)
        cmbDocenteNota.ForeColor = Color.FromArgb(22, 50, 79)
        cmbDocenteNota.ItemHeight = 28
        cmbDocenteNota.Location = New Point(118, 56)
        cmbDocenteNota.Name = "cmbDocenteNota"
        cmbDocenteNota.Size = New Size(286, 34)
        cmbDocenteNota.TabIndex = 2

        lblEstudiante.AutoSize = True
        lblEstudiante.BackColor = Color.Transparent
        lblEstudiante.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblEstudiante.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstudiante.Location = New Point(426, 62)
        lblEstudiante.Name = "lblEstudiante"
        lblEstudiante.Text = "Estudiante:"

        cmbEstudianteNota.BackColor = Color.Transparent
        cmbEstudianteNota.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstudianteNota.BorderRadius = 5
        cmbEstudianteNota.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstudianteNota.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstudianteNota.Font = New Font("Segoe UI", 9.5F)
        cmbEstudianteNota.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstudianteNota.ItemHeight = 28
        cmbEstudianteNota.Location = New Point(528, 56)
        cmbEstudianteNota.Name = "cmbEstudianteNota"
        cmbEstudianteNota.Size = New Size(306, 34)
        cmbEstudianteNota.TabIndex = 3

        lblTipoEvaluacion.AutoSize = True
        lblTipoEvaluacion.BackColor = Color.Transparent
        lblTipoEvaluacion.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTipoEvaluacion.ForeColor = Color.FromArgb(22, 50, 79)
        lblTipoEvaluacion.Location = New Point(16, 106)
        lblTipoEvaluacion.Name = "lblTipoEvaluacion"
        lblTipoEvaluacion.Text = "Evaluación:"

        cmbTipoEvaluacion.BackColor = Color.Transparent
        cmbTipoEvaluacion.BorderColor = Color.FromArgb(18, 95, 168)
        cmbTipoEvaluacion.BorderRadius = 5
        cmbTipoEvaluacion.DrawMode = DrawMode.OwnerDrawFixed
        cmbTipoEvaluacion.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTipoEvaluacion.Font = New Font("Segoe UI", 9.5F)
        cmbTipoEvaluacion.ForeColor = Color.FromArgb(22, 50, 79)
        cmbTipoEvaluacion.ItemHeight = 28
        cmbTipoEvaluacion.Location = New Point(118, 100)
        cmbTipoEvaluacion.Name = "cmbTipoEvaluacion"
        cmbTipoEvaluacion.Size = New Size(286, 34)
        cmbTipoEvaluacion.TabIndex = 4

        lblNota.AutoSize = True
        lblNota.BackColor = Color.Transparent
        lblNota.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblNota.ForeColor = Color.FromArgb(22, 50, 79)
        lblNota.Location = New Point(426, 106)
        lblNota.Name = "lblNota"
        lblNota.Text = "Nota (0 - 20):"

        txtNota.BorderColor = Color.FromArgb(18, 95, 168)
        txtNota.BorderRadius = 5
        txtNota.Font = New Font("Segoe UI", 9.5F)
        txtNota.ForeColor = Color.FromArgb(22, 50, 79)
        txtNota.Location = New Point(528, 100)
        txtNota.Name = "txtNota"
        txtNota.PlaceholderText = "Ej. 16.5"
        txtNota.Size = New Size(115, 34)
        txtNota.TabIndex = 5

        lblPorcentaje.AutoSize = True
        lblPorcentaje.BackColor = Color.Transparent
        lblPorcentaje.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblPorcentaje.ForeColor = Color.FromArgb(22, 50, 79)
        lblPorcentaje.Location = New Point(658, 106)
        lblPorcentaje.Name = "lblPorcentaje"
        lblPorcentaje.Text = "Peso %:"

        nudPorcentaje.BackColor = Color.White
        nudPorcentaje.BorderColor = Color.FromArgb(18, 95, 168)
        nudPorcentaje.BorderRadius = 5
        nudPorcentaje.Font = New Font("Segoe UI", 9.5F)
        nudPorcentaje.ForeColor = Color.FromArgb(22, 50, 79)
        nudPorcentaje.Location = New Point(724, 100)
        nudPorcentaje.Maximum = New Decimal(New Integer() {100, 0, 0, 0})
        nudPorcentaje.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        nudPorcentaje.Name = "nudPorcentaje"
        nudPorcentaje.Size = New Size(110, 34)
        nudPorcentaje.TabIndex = 6
        nudPorcentaje.Value = New Decimal(New Integer() {25, 0, 0, 0})

        lblObservacion.AutoSize = True
        lblObservacion.BackColor = Color.Transparent
        lblObservacion.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblObservacion.ForeColor = Color.FromArgb(22, 50, 79)
        lblObservacion.Location = New Point(16, 154)
        lblObservacion.Name = "lblObservacion"
        lblObservacion.Text = "Observación:"

        txtObservacionNota.BorderColor = Color.FromArgb(18, 95, 168)
        txtObservacionNota.BorderRadius = 5
        txtObservacionNota.Font = New Font("Segoe UI", 9.5F)
        txtObservacionNota.ForeColor = Color.FromArgb(22, 50, 79)
        txtObservacionNota.Location = New Point(118, 148)
        txtObservacionNota.Name = "txtObservacionNota"
        txtObservacionNota.PlaceholderText = "Observación o comentario sobre la evaluación (opcional)"
        txtObservacionNota.Size = New Size(716, 38)
        txtObservacionNota.TabIndex = 7

        '
        ' pnlBotones
        '
        pnlBotones.BackColor = Color.Transparent
        pnlBotones.Controls.Add(btnGuardarNota)
        pnlBotones.Controls.Add(btnModificarNota)
        pnlBotones.Controls.Add(btnEliminarNota)
        pnlBotones.Controls.Add(btnLimpiarNota)
        pnlBotones.Location = New Point(16, 304)
        pnlBotones.Name = "pnlBotones"
        pnlBotones.Size = New Size(852, 48)
        pnlBotones.TabIndex = 2

        btnGuardarNota.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnGuardarNota.BorderRadius = 6
        btnGuardarNota.Cursor = Cursors.Hand
        btnGuardarNota.FillColor = Color.FromArgb(46, 155, 98)
        btnGuardarNota.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnGuardarNota.ForeColor = Color.White
        btnGuardarNota.Location = New Point(0, 4)
        btnGuardarNota.Name = "btnGuardarNota"
        btnGuardarNota.Size = New Size(195, 40)
        btnGuardarNota.TabIndex = 0
        btnGuardarNota.Text = "Guardar nota"

        btnModificarNota.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnModificarNota.BorderRadius = 6
        btnModificarNota.Cursor = Cursors.Hand
        btnModificarNota.FillColor = Color.FromArgb(22, 119, 200)
        btnModificarNota.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnModificarNota.ForeColor = Color.White
        btnModificarNota.Location = New Point(219, 4)
        btnModificarNota.Name = "btnModificarNota"
        btnModificarNota.Size = New Size(195, 40)
        btnModificarNota.TabIndex = 1
        btnModificarNota.Text = "Modificar nota"

        btnEliminarNota.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnEliminarNota.BorderRadius = 6
        btnEliminarNota.Cursor = Cursors.Hand
        btnEliminarNota.FillColor = Color.FromArgb(201, 54, 54)
        btnEliminarNota.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnEliminarNota.ForeColor = Color.White
        btnEliminarNota.Location = New Point(438, 4)
        btnEliminarNota.Name = "btnEliminarNota"
        btnEliminarNota.Size = New Size(195, 40)
        btnEliminarNota.TabIndex = 2
        btnEliminarNota.Text = "Eliminar nota"

        btnLimpiarNota.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnLimpiarNota.BorderRadius = 6
        btnLimpiarNota.Cursor = Cursors.Hand
        btnLimpiarNota.FillColor = Color.FromArgb(102, 120, 138)
        btnLimpiarNota.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnLimpiarNota.ForeColor = Color.White
        btnLimpiarNota.Location = New Point(657, 4)
        btnLimpiarNota.Name = "btnLimpiarNota"
        btnLimpiarNota.Size = New Size(195, 40)
        btnLimpiarNota.TabIndex = 3
        btnLimpiarNota.Text = "Limpiar"

        '
        ' lblListado & lblPromedioAcademico
        '
        lblListado.BackColor = Color.FromArgb(234, 244, 252)
        lblListado.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblListado.ForeColor = Color.FromArgb(11, 60, 120)
        lblListado.Location = New Point(16, 360)
        lblListado.Name = "lblListado"
        lblListado.Size = New Size(560, 26)
        lblListado.TabIndex = 3
        lblListado.Text = "  Calificaciones registradas"
        lblListado.TextAlign = ContentAlignment.MiddleLeft

        lblPromedioAcademico.BackColor = Color.FromArgb(234, 244, 252)
        lblPromedioAcademico.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblPromedioAcademico.ForeColor = Color.FromArgb(11, 60, 120)
        lblPromedioAcademico.Location = New Point(576, 360)
        lblPromedioAcademico.Name = "lblPromedioAcademico"
        lblPromedioAcademico.Size = New Size(292, 26)
        lblPromedioAcademico.TabIndex = 4
        lblPromedioAcademico.Text = "Promedio académico: 0.00  "
        lblPromedioAcademico.TextAlign = ContentAlignment.MiddleRight

        '
        ' dgvNotas
        '
        DataGridViewCellStyle1.BackColor = Color.FromArgb(245, 250, 254)
        dgvNotas.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvNotas.BorderStyle = BorderStyle.FixedSingle
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(11, 60, 120)
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 95, 168)
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        dgvNotas.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvNotas.ColumnHeadersHeight = 34
        dgvNotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(22, 50, 79)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(234, 244, 252)
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(11, 60, 120)
        dgvNotas.DefaultCellStyle = DataGridViewCellStyle3
        dgvNotas.EnableHeadersVisualStyles = False
        dgvNotas.GridColor = Color.FromArgb(210, 228, 245)
        dgvNotas.Location = New Point(16, 392)
        dgvNotas.Name = "dgvNotas"
        dgvNotas.RowHeadersVisible = False
        dgvNotas.RowTemplate.Height = 28
        dgvNotas.Size = New Size(852, 260)
        dgvNotas.TabIndex = 5
        dgvNotas.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 250, 254)
        dgvNotas.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(11, 60, 120)
        dgvNotas.ThemeStyle.HeaderStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        dgvNotas.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgvNotas.ThemeStyle.HeaderStyle.Height = 34
        dgvNotas.ThemeStyle.RowsStyle.Font = New Font("Segoe UI", 9.5F)
        dgvNotas.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(22, 50, 79)
        dgvNotas.ThemeStyle.RowsStyle.Height = 28

        '
        ' pnlInferior
        '
        pnlInferior.BackColor = Color.FromArgb(234, 244, 252)
        pnlInferior.Controls.Add(lblTotalNotas)
        pnlInferior.Controls.Add(btnCerrarNotas)
        pnlInferior.Dock = DockStyle.Bottom
        pnlInferior.Location = New Point(0, 666)
        pnlInferior.Name = "pnlInferior"
        pnlInferior.Size = New Size(884, 54)
        pnlInferior.TabIndex = 6

        lblTotalNotas.AutoSize = True
        lblTotalNotas.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTotalNotas.ForeColor = Color.FromArgb(11, 60, 120)
        lblTotalNotas.Location = New Point(16, 17)
        lblTotalNotas.Name = "lblTotalNotas"
        lblTotalNotas.TabIndex = 0
        lblTotalNotas.Text = "Total de calificaciones: 0"

        btnCerrarNotas.BorderRadius = 6
        btnCerrarNotas.Cursor = Cursors.Hand
        btnCerrarNotas.FillColor = Color.FromArgb(102, 120, 138)
        btnCerrarNotas.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnCerrarNotas.ForeColor = Color.White
        btnCerrarNotas.Location = New Point(748, 7)
        btnCerrarNotas.Name = "btnCerrarNotas"
        btnCerrarNotas.Size = New Size(120, 40)
        btnCerrarNotas.TabIndex = 1
        btnCerrarNotas.Text = "Cerrar"

        '
        ' FrmNotas
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(245, 250, 254)
        ClientSize = New Size(884, 720)
        Controls.Add(dgvNotas)
        Controls.Add(lblPromedioAcademico)
        Controls.Add(lblListado)
        Controls.Add(pnlBotones)
        Controls.Add(pnlDatos)
        Controls.Add(pnlInferior)
        Controls.Add(pnlEncabezado)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "FrmNotas"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Registro de Calificaciones"

        pnlEncabezado.ResumeLayout(False)
        pnlEncabezado.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlDatos.ResumeLayout(False)
        pnlDatos.PerformLayout()
        CType(nudPorcentaje, ComponentModel.ISupportInitialize).EndInit()
        pnlBotones.ResumeLayout(False)
        CType(dgvNotas, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents lblPeriodo As Label
    Friend WithEvents cmbPeriodoNota As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblCurso As Label
    Friend WithEvents cmbCursoNota As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblDocente As Label
    Friend WithEvents cmbDocenteNota As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblEstudiante As Label
    Friend WithEvents cmbEstudianteNota As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblTipoEvaluacion As Label
    Friend WithEvents cmbTipoEvaluacion As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblNota As Label
    Friend WithEvents txtNota As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblPorcentaje As Label
    Friend WithEvents nudPorcentaje As Guna.UI2.WinForms.Guna2NumericUpDown
    Friend WithEvents lblObservacion As Label
    Friend WithEvents txtObservacionNota As Guna.UI2.WinForms.Guna2TextBox

    Friend WithEvents pnlBotones As Panel
    Friend WithEvents btnGuardarNota As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarNota As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarNota As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarNota As Guna.UI2.WinForms.Guna2Button

    Friend WithEvents lblListado As Label
    Friend WithEvents lblPromedioAcademico As Label
    Friend WithEvents dgvNotas As Guna.UI2.WinForms.Guna2DataGridView

    Friend WithEvents pnlInferior As Panel
    Friend WithEvents lblTotalNotas As Label
    Friend WithEvents btnCerrarNotas As Guna.UI2.WinForms.Guna2Button
End Class
