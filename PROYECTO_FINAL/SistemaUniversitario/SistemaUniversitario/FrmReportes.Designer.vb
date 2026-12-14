<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmReportes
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

        pnlFiltros = New Guna.UI2.WinForms.Guna2Panel()
        lblTipoReporte = New Label()
        cmbTipoReporte = New ComboBox()
        lblPeriodoReporte = New Label()
        cmbPeriodoReporte = New Guna.UI2.WinForms.Guna2ComboBox()
        lblCursoReporte = New Label()
        cmbCursoReporte = New Guna.UI2.WinForms.Guna2ComboBox()
        lblDocenteReporte = New Label()
        cmbDocenteReporte = New Guna.UI2.WinForms.Guna2ComboBox()
        lblEstudianteReporte = New Label()
        cmbEstudianteReporte = New Guna.UI2.WinForms.Guna2ComboBox()
        lblEstadoAsistenciaReporte = New Label()
        cmbEstadoAsistenciaReporte = New Guna.UI2.WinForms.Guna2ComboBox()
        btnGenerarReporte = New Guna.UI2.WinForms.Guna2Button()
        btnLimpiarReporte = New Guna.UI2.WinForms.Guna2Button()

        lblListado = New Label()
        lblResumenReporte = New Label()
        dgvReportes = New Guna.UI2.WinForms.Guna2DataGridView()

        pnlInferior = New Panel()
        lblTotalReportes = New Label()
        btnCerrarReportes = New Guna.UI2.WinForms.Guna2Button()

        pnlEncabezado.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlFiltros.SuspendLayout()
        CType(dgvReportes, ComponentModel.ISupportInitialize).BeginInit()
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
        pnlEncabezado.Size = New Size(984, 76)
        pnlEncabezado.TabIndex = 0

        picLogo.Image = My.Resources.Resources.Icono_circular_de_birrete_azul4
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
        lblTitulo.Text = "REPORTES ACADÉMICOS"

        lblSubtitulo.AutoSize = True
        lblSubtitulo.Font = New Font("Segoe UI", 9.5F)
        lblSubtitulo.ForeColor = Color.FromArgb(22, 50, 79)
        lblSubtitulo.Location = New Point(88, 42)
        lblSubtitulo.Name = "lblSubtitulo"
        lblSubtitulo.Text = "Consultas y reportes detallados por periodo, curso, docente, estudiante y asistencia"

        lblSeparador.AutoSize = True
        lblSeparador.ForeColor = Color.FromArgb(18, 95, 168)
        lblSeparador.Location = New Point(840, 4)
        lblSeparador.Name = "lblSeparador"
        lblSeparador.Text = "|" & vbCrLf & "|" & vbCrLf & "|" & vbCrLf & "|"

        lblLema.AutoSize = True
        lblLema.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        lblLema.ForeColor = Color.FromArgb(11, 60, 120)
        lblLema.Location = New Point(856, 8)
        lblLema.Name = "lblLema"
        lblLema.Text = "EDUCACIÓN" & vbCrLf & "DISCIPLINA" & vbCrLf & "PROGRESO"

        '
        ' pnlFiltros
        '
        pnlFiltros.BorderColor = Color.FromArgb(210, 228, 245)
        pnlFiltros.BorderRadius = 8
        pnlFiltros.BorderThickness = 1
        pnlFiltros.Controls.Add(lblTipoReporte)
        pnlFiltros.Controls.Add(cmbTipoReporte)
        pnlFiltros.Controls.Add(lblPeriodoReporte)
        pnlFiltros.Controls.Add(cmbPeriodoReporte)
        pnlFiltros.Controls.Add(lblCursoReporte)
        pnlFiltros.Controls.Add(cmbCursoReporte)
        pnlFiltros.Controls.Add(lblDocenteReporte)
        pnlFiltros.Controls.Add(cmbDocenteReporte)
        pnlFiltros.Controls.Add(lblEstudianteReporte)
        pnlFiltros.Controls.Add(cmbEstudianteReporte)
        pnlFiltros.Controls.Add(lblEstadoAsistenciaReporte)
        pnlFiltros.Controls.Add(cmbEstadoAsistenciaReporte)
        pnlFiltros.Controls.Add(btnGenerarReporte)
        pnlFiltros.Controls.Add(btnLimpiarReporte)
        pnlFiltros.FillColor = Color.White
        pnlFiltros.Location = New Point(16, 88)
        pnlFiltros.Name = "pnlFiltros"
        pnlFiltros.Size = New Size(952, 162)
        pnlFiltros.TabIndex = 1

        lblTipoReporte.AutoSize = True
        lblTipoReporte.BackColor = Color.Transparent
        lblTipoReporte.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTipoReporte.ForeColor = Color.FromArgb(22, 50, 79)
        lblTipoReporte.Location = New Point(16, 18)
        lblTipoReporte.Name = "lblTipoReporte"
        lblTipoReporte.Text = "Tipo reporte:"

        cmbTipoReporte.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTipoReporte.Font = New Font("Segoe UI", 9.5F)
        cmbTipoReporte.FormattingEnabled = True
        cmbTipoReporte.Location = New Point(116, 14)
        cmbTipoReporte.Name = "cmbTipoReporte"
        cmbTipoReporte.Size = New Size(195, 29)
        cmbTipoReporte.TabIndex = 0

        lblPeriodoReporte.AutoSize = True
        lblPeriodoReporte.BackColor = Color.Transparent
        lblPeriodoReporte.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblPeriodoReporte.ForeColor = Color.FromArgb(22, 50, 79)
        lblPeriodoReporte.Location = New Point(332, 18)
        lblPeriodoReporte.Name = "lblPeriodoReporte"
        lblPeriodoReporte.Text = "Periodo:"

        cmbPeriodoReporte.BackColor = Color.Transparent
        cmbPeriodoReporte.BorderColor = Color.FromArgb(18, 95, 168)
        cmbPeriodoReporte.BorderRadius = 5
        cmbPeriodoReporte.DrawMode = DrawMode.OwnerDrawFixed
        cmbPeriodoReporte.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriodoReporte.Font = New Font("Segoe UI", 9.5F)
        cmbPeriodoReporte.ForeColor = Color.FromArgb(22, 50, 79)
        cmbPeriodoReporte.ItemHeight = 28
        cmbPeriodoReporte.Location = New Point(410, 12)
        cmbPeriodoReporte.Name = "cmbPeriodoReporte"
        cmbPeriodoReporte.Size = New Size(220, 34)
        cmbPeriodoReporte.TabIndex = 1

        lblCursoReporte.AutoSize = True
        lblCursoReporte.BackColor = Color.Transparent
        lblCursoReporte.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblCursoReporte.ForeColor = Color.FromArgb(22, 50, 79)
        lblCursoReporte.Location = New Point(650, 18)
        lblCursoReporte.Name = "lblCursoReporte"
        lblCursoReporte.Text = "Curso:"

        cmbCursoReporte.BackColor = Color.Transparent
        cmbCursoReporte.BorderColor = Color.FromArgb(18, 95, 168)
        cmbCursoReporte.BorderRadius = 5
        cmbCursoReporte.DrawMode = DrawMode.OwnerDrawFixed
        cmbCursoReporte.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCursoReporte.Font = New Font("Segoe UI", 9.5F)
        cmbCursoReporte.ForeColor = Color.FromArgb(22, 50, 79)
        cmbCursoReporte.ItemHeight = 28
        cmbCursoReporte.Location = New Point(714, 12)
        cmbCursoReporte.Name = "cmbCursoReporte"
        cmbCursoReporte.Size = New Size(222, 34)
        cmbCursoReporte.TabIndex = 2

        lblDocenteReporte.AutoSize = True
        lblDocenteReporte.BackColor = Color.Transparent
        lblDocenteReporte.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblDocenteReporte.ForeColor = Color.FromArgb(22, 50, 79)
        lblDocenteReporte.Location = New Point(16, 66)
        lblDocenteReporte.Name = "lblDocenteReporte"
        lblDocenteReporte.Text = "Docente:"

        cmbDocenteReporte.BackColor = Color.Transparent
        cmbDocenteReporte.BorderColor = Color.FromArgb(18, 95, 168)
        cmbDocenteReporte.BorderRadius = 5
        cmbDocenteReporte.DrawMode = DrawMode.OwnerDrawFixed
        cmbDocenteReporte.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDocenteReporte.Font = New Font("Segoe UI", 9.5F)
        cmbDocenteReporte.ForeColor = Color.FromArgb(22, 50, 79)
        cmbDocenteReporte.ItemHeight = 28
        cmbDocenteReporte.Location = New Point(116, 60)
        cmbDocenteReporte.Name = "cmbDocenteReporte"
        cmbDocenteReporte.Size = New Size(195, 34)
        cmbDocenteReporte.TabIndex = 3

        lblEstudianteReporte.AutoSize = True
        lblEstudianteReporte.BackColor = Color.Transparent
        lblEstudianteReporte.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblEstudianteReporte.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstudianteReporte.Location = New Point(332, 66)
        lblEstudianteReporte.Name = "lblEstudianteReporte"
        lblEstudianteReporte.Text = "Estudiante:"

        cmbEstudianteReporte.BackColor = Color.Transparent
        cmbEstudianteReporte.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstudianteReporte.BorderRadius = 5
        cmbEstudianteReporte.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstudianteReporte.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstudianteReporte.Font = New Font("Segoe UI", 9.5F)
        cmbEstudianteReporte.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstudianteReporte.ItemHeight = 28
        cmbEstudianteReporte.Location = New Point(410, 60)
        cmbEstudianteReporte.Name = "cmbEstudianteReporte"
        cmbEstudianteReporte.Size = New Size(220, 34)
        cmbEstudianteReporte.TabIndex = 4

        lblEstadoAsistenciaReporte.AutoSize = True
        lblEstadoAsistenciaReporte.BackColor = Color.Transparent
        lblEstadoAsistenciaReporte.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblEstadoAsistenciaReporte.ForeColor = Color.FromArgb(22, 50, 79)
        lblEstadoAsistenciaReporte.Location = New Point(650, 66)
        lblEstadoAsistenciaReporte.Name = "lblEstadoAsistenciaReporte"
        lblEstadoAsistenciaReporte.Text = "Estado:"

        cmbEstadoAsistenciaReporte.BackColor = Color.Transparent
        cmbEstadoAsistenciaReporte.BorderColor = Color.FromArgb(18, 95, 168)
        cmbEstadoAsistenciaReporte.BorderRadius = 5
        cmbEstadoAsistenciaReporte.DrawMode = DrawMode.OwnerDrawFixed
        cmbEstadoAsistenciaReporte.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstadoAsistenciaReporte.Font = New Font("Segoe UI", 9.5F)
        cmbEstadoAsistenciaReporte.ForeColor = Color.FromArgb(22, 50, 79)
        cmbEstadoAsistenciaReporte.ItemHeight = 28
        cmbEstadoAsistenciaReporte.Location = New Point(714, 60)
        cmbEstadoAsistenciaReporte.Name = "cmbEstadoAsistenciaReporte"
        cmbEstadoAsistenciaReporte.Size = New Size(222, 34)
        cmbEstadoAsistenciaReporte.TabIndex = 5

        btnGenerarReporte.BorderRadius = 6
        btnGenerarReporte.Cursor = Cursors.Hand
        btnGenerarReporte.FillColor = Color.FromArgb(22, 119, 200)
        btnGenerarReporte.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnGenerarReporte.ForeColor = Color.White
        btnGenerarReporte.Location = New Point(596, 108)
        btnGenerarReporte.Name = "btnGenerarReporte"
        btnGenerarReporte.Size = New Size(164, 40)
        btnGenerarReporte.TabIndex = 6
        btnGenerarReporte.Text = "Consultar reporte"

        btnLimpiarReporte.BorderRadius = 6
        btnLimpiarReporte.Cursor = Cursors.Hand
        btnLimpiarReporte.FillColor = Color.FromArgb(102, 120, 138)
        btnLimpiarReporte.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnLimpiarReporte.ForeColor = Color.White
        btnLimpiarReporte.Location = New Point(772, 108)
        btnLimpiarReporte.Name = "btnLimpiarReporte"
        btnLimpiarReporte.Size = New Size(164, 40)
        btnLimpiarReporte.TabIndex = 7
        btnLimpiarReporte.Text = "Limpiar filtros"

        '
        ' lblListado & lblResumenReporte
        '
        lblListado.BackColor = Color.FromArgb(234, 244, 252)
        lblListado.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        lblListado.ForeColor = Color.FromArgb(11, 60, 120)
        lblListado.Location = New Point(16, 260)
        lblListado.Name = "lblListado"
        lblListado.Size = New Size(420, 28)
        lblListado.TabIndex = 2
        lblListado.Text = "  Resultados del reporte"
        lblListado.TextAlign = ContentAlignment.MiddleLeft

        lblResumenReporte.BackColor = Color.FromArgb(234, 244, 252)
        lblResumenReporte.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        lblResumenReporte.ForeColor = Color.FromArgb(11, 60, 120)
        lblResumenReporte.Location = New Point(436, 260)
        lblResumenReporte.Name = "lblResumenReporte"
        lblResumenReporte.Size = New Size(532, 28)
        lblResumenReporte.TabIndex = 3
        lblResumenReporte.Text = ""
        lblResumenReporte.TextAlign = ContentAlignment.MiddleRight

        '
        ' dgvReportes
        '
        DataGridViewCellStyle1.BackColor = Color.FromArgb(245, 250, 254)
        dgvReportes.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvReportes.BorderStyle = BorderStyle.FixedSingle
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(11, 60, 120)
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 95, 168)
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        dgvReportes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvReportes.ColumnHeadersHeight = 34
        dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9.5F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(22, 50, 79)
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(234, 244, 252)
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(11, 60, 120)
        dgvReportes.DefaultCellStyle = DataGridViewCellStyle3
        dgvReportes.EnableHeadersVisualStyles = False
        dgvReportes.GridColor = Color.FromArgb(210, 228, 245)
        dgvReportes.Location = New Point(16, 294)
        dgvReportes.Name = "dgvReportes"
        dgvReportes.RowHeadersVisible = False
        dgvReportes.RowTemplate.Height = 28
        dgvReportes.Size = New Size(952, 360)
        dgvReportes.TabIndex = 4
        dgvReportes.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(245, 250, 254)
        dgvReportes.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(11, 60, 120)
        dgvReportes.ThemeStyle.HeaderStyle.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        dgvReportes.ThemeStyle.HeaderStyle.ForeColor = Color.White
        dgvReportes.ThemeStyle.HeaderStyle.Height = 34
        dgvReportes.ThemeStyle.RowsStyle.Font = New Font("Segoe UI", 9.5F)
        dgvReportes.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(22, 50, 79)
        dgvReportes.ThemeStyle.RowsStyle.Height = 28

        '
        ' pnlInferior
        '
        pnlInferior.BackColor = Color.FromArgb(234, 244, 252)
        pnlInferior.Controls.Add(lblTotalReportes)
        pnlInferior.Controls.Add(btnCerrarReportes)
        pnlInferior.Dock = DockStyle.Bottom
        pnlInferior.Location = New Point(0, 666)
        pnlInferior.Name = "pnlInferior"
        pnlInferior.Size = New Size(984, 54)
        pnlInferior.TabIndex = 5

        lblTotalReportes.AutoSize = True
        lblTotalReportes.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblTotalReportes.ForeColor = Color.FromArgb(11, 60, 120)
        lblTotalReportes.Location = New Point(16, 17)
        lblTotalReportes.Name = "lblTotalReportes"
        lblTotalReportes.TabIndex = 0
        lblTotalReportes.Text = "Total de registros: 0"

        btnCerrarReportes.BorderRadius = 6
        btnCerrarReportes.Cursor = Cursors.Hand
        btnCerrarReportes.FillColor = Color.FromArgb(102, 120, 138)
        btnCerrarReportes.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnCerrarReportes.ForeColor = Color.White
        btnCerrarReportes.Location = New Point(848, 7)
        btnCerrarReportes.Name = "btnCerrarReportes"
        btnCerrarReportes.Size = New Size(120, 40)
        btnCerrarReportes.TabIndex = 1
        btnCerrarReportes.Text = "Cerrar"

        '
        ' FrmReportes
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(245, 250, 254)
        ClientSize = New Size(984, 720)
        Controls.Add(dgvReportes)
        Controls.Add(lblResumenReporte)
        Controls.Add(lblListado)
        Controls.Add(pnlFiltros)
        Controls.Add(pnlInferior)
        Controls.Add(pnlEncabezado)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "FrmReportes"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Reportes Académicos"

        pnlEncabezado.ResumeLayout(False)
        pnlEncabezado.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlFiltros.ResumeLayout(False)
        pnlFiltros.PerformLayout()
        CType(dgvReportes, ComponentModel.ISupportInitialize).EndInit()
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

    Friend WithEvents pnlFiltros As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTipoReporte As Label
    Friend WithEvents cmbTipoReporte As ComboBox
    Friend WithEvents lblPeriodoReporte As Label
    Friend WithEvents cmbPeriodoReporte As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblCursoReporte As Label
    Friend WithEvents cmbCursoReporte As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblDocenteReporte As Label
    Friend WithEvents cmbDocenteReporte As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblEstudianteReporte As Label
    Friend WithEvents cmbEstudianteReporte As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblEstadoAsistenciaReporte As Label
    Friend WithEvents cmbEstadoAsistenciaReporte As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnGenerarReporte As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarReporte As Guna.UI2.WinForms.Guna2Button

    Friend WithEvents lblListado As Label
    Friend WithEvents lblResumenReporte As Label
    Friend WithEvents dgvReportes As Guna.UI2.WinForms.Guna2DataGridView

    Friend WithEvents pnlInferior As Panel
    Friend WithEvents lblTotalReportes As Label
    Friend WithEvents btnCerrarReportes As Guna.UI2.WinForms.Guna2Button
End Class
