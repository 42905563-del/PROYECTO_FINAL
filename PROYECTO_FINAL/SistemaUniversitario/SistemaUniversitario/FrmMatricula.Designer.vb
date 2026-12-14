<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMatricula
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
        Me.txtBuscarEstudianteMatricula = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnBuscarEstudiante = New Guna.UI2.WinForms.Guna2Button()
        Me.lblNombreEstudiante = New System.Windows.Forms.Label()
        Me.lblCarreraEstudiante = New System.Windows.Forms.Label()
        Me.cmbPeriodoMatricula = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.dgvCursosDisponibles = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.dgvDetalleMatricula = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnAgregarCurso = New Guna.UI2.WinForms.Guna2Button()
        Me.btnQuitarCurso = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTotalCreditos = New System.Windows.Forms.Label()
        Me.lblTotalPagar = New System.Windows.Forms.Label()
        Me.btnGuardarMatricula = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarMatricula = New Guna.UI2.WinForms.Guna2Button()
        Me.btnCerrarMatricula = New Guna.UI2.WinForms.Guna2Button()

        CType(Me.dgvCursosDisponibles, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvDetalleMatricula, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.ClientSize = New System.Drawing.Size(980, 720)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.Name = "FrmMatricula"
        Me.Text = "Matrícula Académica - Sistema Académico"

        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("MATRÍCULA ACADÉMICA", "Registro de matrícula y selección de cursos por periodo", 980)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(Me.btnCerrarMatricula, 980)

        Dim pnlCuerpo As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White
        }

        ' Datos del estudiante
        AgregarEtiqueta(pnlCuerpo, "1. Búsqueda de estudiante y periodo", 20, 12, True)
        AgregarEtiqueta(pnlCuerpo, "Código o DNI:", 20, 48)
        Me.txtBuscarEstudianteMatricula.Location = New Point(130, 42)
        Me.txtBuscarEstudianteMatricula.Size = New Size(220, 34)
        Me.txtBuscarEstudianteMatricula.BorderRadius = 6
        Me.txtBuscarEstudianteMatricula.PlaceholderText = "Ej. E001 o 73456789"

        Me.btnBuscarEstudiante.Location = New Point(360, 42)
        Me.btnBuscarEstudiante.Size = New Size(110, 34)
        Me.btnBuscarEstudiante.Text = "Buscar"
        ModuleEstilos.EstilizarBoton(Me.btnBuscarEstudiante, TipoBotonSistema.PrimarioAzul)

        AgregarEtiqueta(pnlCuerpo, "Periodo:", 510, 48)
        Me.cmbPeriodoMatricula.Location = New Point(585, 42)
        Me.cmbPeriodoMatricula.Size = New Size(370, 34)
        Me.cmbPeriodoMatricula.BorderRadius = 6
        Me.cmbPeriodoMatricula.DropDownStyle = ComboBoxStyle.DropDownList

        Dim pnlInfoEst As New Guna.UI2.WinForms.Guna2Panel With {
            .Location = New Point(20, 88),
            .Size = New Size(935, 58),
            .BorderRadius = 8,
            .BorderThickness = 1,
            .BorderColor = ModuleEstilos.ColorGrisBorde,
            .FillColor = ModuleEstilos.ColorFondoMuyClaro
        }

        Me.lblNombreEstudiante.AutoSize = True
        Me.lblNombreEstudiante.Location = New Point(16, 18)
        Me.lblNombreEstudiante.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        Me.lblNombreEstudiante.ForeColor = ModuleEstilos.ColorAzulOscuro
        Me.lblNombreEstudiante.Text = "Estudiante: --"

        Me.lblCarreraEstudiante.AutoSize = True
        Me.lblCarreraEstudiante.Location = New Point(500, 18)
        Me.lblCarreraEstudiante.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        Me.lblCarreraEstudiante.ForeColor = ModuleEstilos.ColorTextoPrincipal
        Me.lblCarreraEstudiante.Text = "Carrera: --"

        pnlInfoEst.Controls.Add(Me.lblNombreEstudiante)
        pnlInfoEst.Controls.Add(Me.lblCarreraEstudiante)

        ' Tablas de cursos
        AgregarEtiqueta(pnlCuerpo, "2. Cursos disponibles", 20, 160, True)
        Me.dgvCursosDisponibles.Location = New Point(20, 188)
        Me.dgvCursosDisponibles.Size = New Size(415, 290)
        ModuleEstilos.EstilizarDataGrid(Me.dgvCursosDisponibles)

        Me.btnAgregarCurso.Location = New Point(447, 275)
        Me.btnAgregarCurso.Size = New Size(86, 40)
        Me.btnAgregarCurso.Text = "Agregar >>"
        ModuleEstilos.EstilizarBoton(Me.btnAgregarCurso, TipoBotonSistema.PrimarioAzul)

        Me.btnQuitarCurso.Location = New Point(447, 330)
        Me.btnQuitarCurso.Size = New Size(86, 40)
        Me.btnQuitarCurso.Text = "<< Quitar"
        ModuleEstilos.EstilizarBoton(Me.btnQuitarCurso, TipoBotonSistema.EliminarRojo)

        AgregarEtiqueta(pnlCuerpo, "3. Cursos seleccionados", 545, 160, True)
        Me.dgvDetalleMatricula.Location = New Point(545, 188)
        Me.dgvDetalleMatricula.Size = New Size(410, 290)
        ModuleEstilos.EstilizarDataGrid(Me.dgvDetalleMatricula)

        ' Totales y acciones
        Me.lblTotalCreditos.AutoSize = True
        Me.lblTotalCreditos.Location = New Point(20, 496)
        Me.lblTotalCreditos.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        Me.lblTotalCreditos.ForeColor = ModuleEstilos.ColorAzulOscuro
        Me.lblTotalCreditos.Text = "Total de créditos: 0"

        Me.lblTotalPagar.AutoSize = True
        Me.lblTotalPagar.Location = New Point(240, 496)
        Me.lblTotalPagar.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        Me.lblTotalPagar.ForeColor = ModuleEstilos.ColorVerdeConfirmar
        Me.lblTotalPagar.Text = "Total a pagar: S/ 0.00"

        Me.btnGuardarMatricula.Location = New Point(645, 490)
        Me.btnGuardarMatricula.Size = New Size(175, 42)
        Me.btnGuardarMatricula.Text = "Guardar matrícula"
        ModuleEstilos.EstilizarBoton(Me.btnGuardarMatricula, TipoBotonSistema.ConfirmarVerde)

        Me.btnLimpiarMatricula.Location = New Point(835, 490)
        Me.btnLimpiarMatricula.Size = New Size(120, 42)
        Me.btnLimpiarMatricula.Text = "Limpiar"
        ModuleEstilos.EstilizarBoton(Me.btnLimpiarMatricula, TipoBotonSistema.NeutroGris)

        pnlCuerpo.Controls.AddRange(New Control() {
            txtBuscarEstudianteMatricula, btnBuscarEstudiante, cmbPeriodoMatricula,
            pnlInfoEst, dgvCursosDisponibles, btnAgregarCurso, btnQuitarCurso,
            dgvDetalleMatricula, lblTotalCreditos, lblTotalPagar, btnGuardarMatricula, btnLimpiarMatricula
        })

        Me.Controls.Add(pnlCuerpo)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)

        CType(Me.dgvCursosDisponibles, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvDetalleMatricula, System.ComponentModel.ISupportInitialize).EndInit()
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

    Friend WithEvents txtBuscarEstudianteMatricula As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarEstudiante As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblNombreEstudiante As Label
    Friend WithEvents lblCarreraEstudiante As Label
    Friend WithEvents cmbPeriodoMatricula As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents dgvCursosDisponibles As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents dgvDetalleMatricula As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnAgregarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnQuitarCurso As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblTotalCreditos As Label
    Friend WithEvents lblTotalPagar As Label
    Friend WithEvents btnGuardarMatricula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarMatricula As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnCerrarMatricula As Guna.UI2.WinForms.Guna2Button
End Class
