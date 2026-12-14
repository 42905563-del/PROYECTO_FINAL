<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmHorarios
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.cmbPeriodoHorario = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbCarreraHorario = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbCursoHorario = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbDocenteHorario = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbAulaHorario = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.cmbDiaHorario = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.dtpHoraInicio = New System.Windows.Forms.DateTimePicker()
        Me.dtpHoraFin = New System.Windows.Forms.DateTimePicker()
        Me.btnNuevoHorario = New Guna.UI2.WinForms.Guna2Button()
        Me.btnGuardarHorario = New Guna.UI2.WinForms.Guna2Button()
        Me.btnModificarHorario = New Guna.UI2.WinForms.Guna2Button()
        Me.btnEliminarHorario = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarHorario = New Guna.UI2.WinForms.Guna2Button()
        Me.btnValidarHorario = New Guna.UI2.WinForms.Guna2Button()
        Me.txtBuscarHorario = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnBuscarHorario = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTotalHorarios = New System.Windows.Forms.Label()
        Me.dgvHorarios = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnCerrarHorarios = New Guna.UI2.WinForms.Guna2Button()

        CType(Me.dgvHorarios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.ClientSize = New System.Drawing.Size(960, 720)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.Name = "FrmHorarios"
        Me.Text = "Gestión de Horarios - Sistema Académico"

        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("GESTIÓN DE HORARIOS", "Organiza y controla la programación académica sin cruces de horario", 960)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(Me.btnCerrarHorarios, 960)

        Dim pnlCuerpo As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White
        }

        AgregarEtiqueta(pnlCuerpo, "Programación de horario", 20, 14, True)

        ' Columna izquierda
        AgregarEtiqueta(pnlCuerpo, "Periodo:", 20, 50)
        ConfigurarCombo(Me.cmbPeriodoHorario, 120, 44, 310)
        AgregarEtiqueta(pnlCuerpo, "Carrera:", 20, 90)
        ConfigurarCombo(Me.cmbCarreraHorario, 120, 84, 310)
        AgregarEtiqueta(pnlCuerpo, "Curso:", 20, 130)
        ConfigurarCombo(Me.cmbCursoHorario, 120, 124, 310)
        AgregarEtiqueta(pnlCuerpo, "Docente:", 20, 170)
        ConfigurarCombo(Me.cmbDocenteHorario, 120, 164, 310)

        ' Columna derecha
        AgregarEtiqueta(pnlCuerpo, "Aula:", 480, 50)
        ConfigurarCombo(Me.cmbAulaHorario, 580, 44, 340)
        AgregarEtiqueta(pnlCuerpo, "Día:", 480, 90)
        ConfigurarCombo(Me.cmbDiaHorario, 580, 84, 340)
        AgregarEtiqueta(pnlCuerpo, "Hora inicio:", 480, 130)
        ConfigurarTimePicker(Me.dtpHoraInicio, 580, 124, 140)
        AgregarEtiqueta(pnlCuerpo, "Hora fin:", 480, 170)
        ConfigurarTimePicker(Me.dtpHoraFin, 580, 164, 140)

        ' Botones
        Dim botones() As Guna.UI2.WinForms.Guna2Button = {btnNuevoHorario, btnGuardarHorario, btnModificarHorario, btnEliminarHorario, btnLimpiarHorario, btnValidarHorario}
        Dim textos() As String = {"Nuevo", "Guardar", "Modificar", "Eliminar", "Limpiar", "Validar cruces"}
        Dim tipos() As TipoBotonSistema = {
            TipoBotonSistema.PrimarioAzul,
            TipoBotonSistema.PrimarioAzul,
            TipoBotonSistema.NeutroGris,
            TipoBotonSistema.EliminarRojo,
            TipoBotonSistema.NeutroGris,
            TipoBotonSistema.AdvertenciaAmarillo
        }
        For i As Integer = 0 To botones.Length - 1
            botones(i).Location = New Point(20 + (i * 150), 214)
            botones(i).Size = New Size(138, 38)
            botones(i).Text = textos(i)
            ModuleEstilos.EstilizarBoton(botones(i), tipos(i))
            pnlCuerpo.Controls.Add(botones(i))
        Next

        ' Listado y búsqueda
        AgregarEtiqueta(pnlCuerpo, "Listado de horarios", 20, 268, True)
        Me.txtBuscarHorario.Location = New Point(20, 296)
        Me.txtBuscarHorario.Size = New Size(460, 34)
        Me.txtBuscarHorario.BorderRadius = 6
        Me.txtBuscarHorario.PlaceholderText = "Buscar por curso, docente, aula o día..."

        Me.btnBuscarHorario.Location = New Point(490, 296)
        Me.btnBuscarHorario.Size = New Size(110, 34)
        Me.btnBuscarHorario.Text = "Buscar"
        ModuleEstilos.EstilizarBoton(Me.btnBuscarHorario, TipoBotonSistema.PrimarioAzul)

        Me.lblTotalHorarios.AutoSize = True
        Me.lblTotalHorarios.Location = New Point(740, 304)
        Me.lblTotalHorarios.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        Me.lblTotalHorarios.ForeColor = ModuleEstilos.ColorAzulOscuro
        Me.lblTotalHorarios.Text = "Total de horarios: 0"

        Me.dgvHorarios.Location = New Point(20, 340)
        Me.dgvHorarios.Size = New Size(915, 228)
        ModuleEstilos.EstilizarDataGrid(Me.dgvHorarios)

        pnlCuerpo.Controls.AddRange(New Control() {
            cmbPeriodoHorario, cmbCarreraHorario, cmbCursoHorario, cmbDocenteHorario,
            cmbAulaHorario, cmbDiaHorario, dtpHoraInicio, dtpHoraFin,
            txtBuscarHorario, btnBuscarHorario, lblTotalHorarios, dgvHorarios
        })

        Me.Controls.Add(pnlCuerpo)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)

        CType(Me.dgvHorarios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Private Sub AgregarEtiqueta(contenedor As Control, texto As String, x As Integer, y As Integer, Optional esTitulo As Boolean = False)
        Dim lbl As New Label With {
            .AutoSize = True,
            .Location = New Point(x, y),
            .Text = texto,
            .Font = If(esTitulo, New Font("Segoe UI Semibold", 10.5F, FontStyle.Bold), New Font("Segoe UI", 9.5F)),
            .ForeColor = If(esTitulo, ModuleEstilos.ColorAzulOscuro, ModuleEstilos.ColorTextoPrincipal)
        }
        contenedor.Controls.Add(lbl)
    End Sub

    Private Sub ConfigurarCombo(cmb As Guna.UI2.WinForms.Guna2ComboBox, x As Integer, y As Integer, w As Integer)
        cmb.Location = New Point(x, y)
        cmb.Size = New Size(w, 34)
        cmb.BorderRadius = 6
        cmb.Font = New Font("Segoe UI", 9.5F)
        cmb.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Private Sub ConfigurarTimePicker(dtp As DateTimePicker, x As Integer, y As Integer, w As Integer)
        dtp.Location = New Point(x, y)
        dtp.Size = New Size(w, 30)
        dtp.Font = New Font("Segoe UI", 9.5F)
        dtp.Format = DateTimePickerFormat.Custom
        dtp.CustomFormat = "HH:mm"
        dtp.ShowUpDown = True
    End Sub

    Friend WithEvents cmbPeriodoHorario As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbCarreraHorario As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbCursoHorario As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbDocenteHorario As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbAulaHorario As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cmbDiaHorario As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents dtpHoraInicio As DateTimePicker
    Friend WithEvents dtpHoraFin As DateTimePicker
    Friend WithEvents btnNuevoHorario As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnGuardarHorario As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnModificarHorario As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnEliminarHorario As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarHorario As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnValidarHorario As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtBuscarHorario As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarHorario As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblTotalHorarios As Label
    Friend WithEvents dgvHorarios As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnCerrarHorarios As Guna.UI2.WinForms.Guna2Button
End Class
