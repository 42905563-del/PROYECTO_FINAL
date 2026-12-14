<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmConsultas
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
        Me.cmbTipoConsulta = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtBuscarConsulta = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnBuscarConsulta = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarConsulta = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTotalRegistrosConsulta = New System.Windows.Forms.Label()
        Me.dgvConsultas = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnCerrarConsultas = New Guna.UI2.WinForms.Guna2Button()

        CType(Me.dgvConsultas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.ClientSize = New System.Drawing.Size(980, 700)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.Name = "FrmConsultas"
        Me.Text = "Consultas Generales - Sistema Académico"

        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("CONSULTAS GENERALES", "Búsqueda y filtrado de información académica e institucional", 980)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(Me.btnCerrarConsultas, 980)

        Dim pnlCuerpo As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White
        }

        Dim lblTipo As New Label With {
            .AutoSize = True,
            .Location = New Point(20, 22),
            .Text = "Tipo de consulta:",
            .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            .ForeColor = ModuleEstilos.ColorAzulOscuro
        }

        Me.cmbTipoConsulta.Location = New Point(155, 16)
        Me.cmbTipoConsulta.Size = New Size(230, 34)
        Me.cmbTipoConsulta.BorderRadius = 6
        Me.cmbTipoConsulta.DropDownStyle = ComboBoxStyle.DropDownList

        Me.txtBuscarConsulta.Location = New Point(400, 16)
        Me.txtBuscarConsulta.Size = New Size(305, 34)
        Me.txtBuscarConsulta.BorderRadius = 6
        Me.txtBuscarConsulta.PlaceholderText = "Escriba criterio de búsqueda..."

        Me.btnBuscarConsulta.Location = New Point(718, 16)
        Me.btnBuscarConsulta.Size = New Size(115, 34)
        Me.btnBuscarConsulta.Text = "Buscar"
        ModuleEstilos.EstilizarBoton(Me.btnBuscarConsulta, TipoBotonSistema.PrimarioAzul)

        Me.btnLimpiarConsulta.Location = New Point(843, 16)
        Me.btnLimpiarConsulta.Size = New Size(115, 34)
        Me.btnLimpiarConsulta.Text = "Limpiar"
        ModuleEstilos.EstilizarBoton(Me.btnLimpiarConsulta, TipoBotonSistema.NeutroGris)

        Me.lblTotalRegistrosConsulta.AutoSize = True
        Me.lblTotalRegistrosConsulta.Location = New Point(20, 64)
        Me.lblTotalRegistrosConsulta.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        Me.lblTotalRegistrosConsulta.ForeColor = ModuleEstilos.ColorAzulOscuro
        Me.lblTotalRegistrosConsulta.Text = "Total de registros: 0"

        Me.dgvConsultas.Location = New Point(20, 92)
        Me.dgvConsultas.Size = New Size(938, 456)
        ModuleEstilos.EstilizarDataGrid(Me.dgvConsultas)

        pnlCuerpo.Controls.AddRange(New Control() {
            lblTipo, cmbTipoConsulta, txtBuscarConsulta, btnBuscarConsulta,
            btnLimpiarConsulta, lblTotalRegistrosConsulta, dgvConsultas
        })

        Me.Controls.Add(pnlCuerpo)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)

        CType(Me.dgvConsultas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents cmbTipoConsulta As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents txtBuscarConsulta As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarConsulta As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarConsulta As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblTotalRegistrosConsulta As Label
    Friend WithEvents dgvConsultas As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnCerrarConsultas As Guna.UI2.WinForms.Guna2Button
End Class
