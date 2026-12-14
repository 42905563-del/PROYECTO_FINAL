<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmConstanciaMatricula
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
        Me.txtBuscarConstancia = New Guna.UI2.WinForms.Guna2TextBox()
        Me.cmbPeriodoConstancia = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnBuscarConstancia = New Guna.UI2.WinForms.Guna2Button()
        Me.lblEstudianteConstancia = New System.Windows.Forms.Label()
        Me.lblCarreraConstancia = New System.Windows.Forms.Label()
        Me.lblPeriodoConstancia = New System.Windows.Forms.Label()
        Me.lblEstadoConstancia = New System.Windows.Forms.Label()
        Me.lblTotalCreditosConstancia = New System.Windows.Forms.Label()
        Me.dgvCursosConstancia = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnVistaPrevia = New Guna.UI2.WinForms.Guna2Button()
        Me.btnImprimir = New Guna.UI2.WinForms.Guna2Button()
        Me.btnExportarPDF = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCerrarConstancia = New Guna.UI2.WinForms.Guna2Button()

        CType(Me.dgvCursosConstancia, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.ClientSize = New System.Drawing.Size(960, 700)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.Name = "FrmConstanciaMatricula"
        Me.Text = "Constancia de Matrícula - Sistema Académico"

        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("CONSTANCIA DE MATRÍCULA", "Emisión, vista previa e impresión de constancia oficial", 960)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(Me.btnCerrarConstancia, 960)

        Dim pnlCuerpo As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White
        }

        AgregarEtiqueta(pnlCuerpo, "Búsqueda de matrícula", 20, 14, True)
        AgregarEtiqueta(pnlCuerpo, "Código o DNI:", 20, 50)
        Me.txtBuscarConstancia.Location = New Point(130, 44)
        Me.txtBuscarConstancia.Size = New Size(240, 34)
        Me.txtBuscarConstancia.BorderRadius = 6
        Me.txtBuscarConstancia.PlaceholderText = "Ej. E001 o 73456789"

        AgregarEtiqueta(pnlCuerpo, "Periodo:", 395, 50)
        Me.cmbPeriodoConstancia.Location = New Point(465, 44)
        Me.cmbPeriodoConstancia.Size = New Size(260, 34)
        Me.cmbPeriodoConstancia.BorderRadius = 6
        Me.cmbPeriodoConstancia.DropDownStyle = ComboBoxStyle.DropDownList

        Me.btnBuscarConstancia.Location = New Point(745, 44)
        Me.btnBuscarConstancia.Size = New Size(190, 34)
        Me.btnBuscarConstancia.Text = "Buscar constancia"
        ModuleEstilos.EstilizarBoton(Me.btnBuscarConstancia, TipoBotonSistema.PrimarioAzul)

        Dim pnlResumen As New Guna.UI2.WinForms.Guna2Panel With {
            .Location = New Point(20, 94),
            .Size = New Size(915, 92),
            .BorderRadius = 8,
            .BorderThickness = 1,
            .BorderColor = ModuleEstilos.ColorGrisBorde,
            .FillColor = ModuleEstilos.ColorFondoMuyClaro
        }

        Me.lblEstudianteConstancia.AutoSize = True
        Me.lblEstudianteConstancia.Location = New Point(16, 14)
        Me.lblEstudianteConstancia.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        Me.lblEstudianteConstancia.ForeColor = ModuleEstilos.ColorAzulOscuro
        Me.lblEstudianteConstancia.Text = "Estudiante: --"

        Me.lblCarreraConstancia.AutoSize = True
        Me.lblCarreraConstancia.Location = New Point(16, 48)
        Me.lblCarreraConstancia.Font = New Font("Segoe UI", 9.5F)
        Me.lblCarreraConstancia.Text = "Carrera: --"

        Me.lblPeriodoConstancia.AutoSize = True
        Me.lblPeriodoConstancia.Location = New Point(520, 14)
        Me.lblPeriodoConstancia.Font = New Font("Segoe UI", 9.5F)
        Me.lblPeriodoConstancia.Text = "Periodo: --"

        Me.lblEstadoConstancia.AutoSize = True
        Me.lblEstadoConstancia.Location = New Point(520, 48)
        Me.lblEstadoConstancia.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        Me.lblEstadoConstancia.ForeColor = ModuleEstilos.ColorVerdeConfirmar
        Me.lblEstadoConstancia.Text = "Estado de matrícula: --"

        pnlResumen.Controls.AddRange(New Control() {lblEstudianteConstancia, lblCarreraConstancia, lblPeriodoConstancia, lblEstadoConstancia})

        AgregarEtiqueta(pnlCuerpo, "Cursos matriculados", 20, 200, True)
        Me.dgvCursosConstancia.Location = New Point(20, 228)
        Me.dgvCursosConstancia.Size = New Size(915, 250)
        ModuleEstilos.EstilizarDataGrid(Me.dgvCursosConstancia)

        Me.lblTotalCreditosConstancia.AutoSize = True
        Me.lblTotalCreditosConstancia.Location = New Point(20, 496)
        Me.lblTotalCreditosConstancia.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        Me.lblTotalCreditosConstancia.ForeColor = ModuleEstilos.ColorAzulOscuro
        Me.lblTotalCreditosConstancia.Text = "Total de créditos: 0"

        Me.btnVistaPrevia.Location = New Point(470, 488)
        Me.btnVistaPrevia.Size = New Size(145, 40)
        Me.btnVistaPrevia.Text = "Vista previa"
        ModuleEstilos.EstilizarBoton(Me.btnVistaPrevia, TipoBotonSistema.PrimarioAzul)

        Me.btnImprimir.Location = New Point(628, 488)
        Me.btnImprimir.Size = New Size(145, 40)
        Me.btnImprimir.Text = "Imprimir"
        ModuleEstilos.EstilizarBoton(Me.btnImprimir, TipoBotonSistema.ConfirmarVerde)

        Me.btnExportarPDF.Location = New Point(786, 488)
        Me.btnExportarPDF.Size = New Size(149, 40)
        Me.btnExportarPDF.Text = "Exportar PDF"
        ModuleEstilos.EstilizarBoton(Me.btnExportarPDF, TipoBotonSistema.NeutroGris)

        pnlCuerpo.Controls.AddRange(New Control() {
            txtBuscarConstancia, cmbPeriodoConstancia, btnBuscarConstancia, pnlResumen,
            dgvCursosConstancia, lblTotalCreditosConstancia, btnVistaPrevia, btnImprimir, btnExportarPDF
        })

        Me.Controls.Add(pnlCuerpo)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)

        CType(Me.dgvCursosConstancia, System.ComponentModel.ISupportInitialize).EndInit()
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

    Friend WithEvents txtBuscarConstancia As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cmbPeriodoConstancia As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnBuscarConstancia As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblEstudianteConstancia As Label
    Friend WithEvents lblCarreraConstancia As Label
    Friend WithEvents lblPeriodoConstancia As Label
    Friend WithEvents lblEstadoConstancia As Label
    Friend WithEvents lblTotalCreditosConstancia As Label
    Friend WithEvents dgvCursosConstancia As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnVistaPrevia As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnImprimir As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnExportarPDF As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCerrarConstancia As Guna.UI2.WinForms.Guna2Button
End Class
