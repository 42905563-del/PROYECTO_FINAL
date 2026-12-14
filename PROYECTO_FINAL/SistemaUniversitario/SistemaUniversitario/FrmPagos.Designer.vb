<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPagos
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
        Me.txtCodigoMatriculaPago = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnBuscarMatriculaPago = New Guna.UI2.WinForms.Guna2Button()
        Me.txtEstudiantePago = New Guna.UI2.WinForms.Guna2TextBox()
        Me.cmbConceptoPago = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtMontoPago = New Guna.UI2.WinForms.Guna2TextBox()
        Me.dtpFechaPago = New System.Windows.Forms.DateTimePicker()
        Me.cmbMetodoPago = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.txtNumeroOperacion = New Guna.UI2.WinForms.Guna2TextBox()
        Me.cmbEstadoPago = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.lblSaldoPendiente = New System.Windows.Forms.Label()
        Me.btnNuevoPago = New Guna.UI2.WinForms.Guna2Button()
        Me.btnRegistrarPago = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLimpiarPago = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvHistorialPagos = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.btnCerrarPagos = New Guna.UI2.WinForms.Guna2Button()

        CType(Me.dgvHistorialPagos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.ClientSize = New System.Drawing.Size(960, 720)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.5F)
        Me.Name = "FrmPagos"
        Me.Text = "Pagos y Conceptos Académicos - Sistema Académico"

        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("PAGOS Y CONCEPTOS ACADÉMICOS", "Registro de pagos, métodos de cancelación y control de saldos", 960)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(Me.btnCerrarPagos, 960)

        Dim pnlCuerpo As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White
        }

        AgregarEtiqueta(pnlCuerpo, "Datos del pago", 20, 14, True)

        ' Columna izquierda
        AgregarEtiqueta(pnlCuerpo, "Cód. Matrícula:", 20, 50)
        Me.txtCodigoMatriculaPago.Location = New Point(140, 44)
        Me.txtCodigoMatriculaPago.Size = New Size(175, 34)
        Me.txtCodigoMatriculaPago.BorderRadius = 6
        Me.txtCodigoMatriculaPago.PlaceholderText = "Ej. 1"

        Me.btnBuscarMatriculaPago.Location = New Point(325, 44)
        Me.btnBuscarMatriculaPago.Size = New Size(110, 34)
        Me.btnBuscarMatriculaPago.Text = "Buscar"
        ModuleEstilos.EstilizarBoton(Me.btnBuscarMatriculaPago, TipoBotonSistema.PrimarioAzul)

        AgregarEtiqueta(pnlCuerpo, "Estudiante:", 20, 90)
        Me.txtEstudiantePago.Location = New Point(140, 84)
        Me.txtEstudiantePago.Size = New Size(295, 34)
        Me.txtEstudiantePago.BorderRadius = 6
        Me.txtEstudiantePago.ReadOnly = True
        Me.txtEstudiantePago.FillColor = ModuleEstilos.ColorFondoMuyClaro

        AgregarEtiqueta(pnlCuerpo, "Concepto:", 20, 130)
        ConfigurarCombo(Me.cmbConceptoPago, 140, 124, 295)

        AgregarEtiqueta(pnlCuerpo, "Monto (S/):", 20, 170)
        Me.txtMontoPago.Location = New Point(140, 164)
        Me.txtMontoPago.Size = New Size(295, 34)
        Me.txtMontoPago.BorderRadius = 6
        Me.txtMontoPago.PlaceholderText = "Ej. 240.00"

        ' Columna derecha
        AgregarEtiqueta(pnlCuerpo, "Fecha de pago:", 485, 50)
        Me.dtpFechaPago.Location = New Point(620, 46)
        Me.dtpFechaPago.Size = New Size(310, 30)
        Me.dtpFechaPago.Format = DateTimePickerFormat.Short

        AgregarEtiqueta(pnlCuerpo, "Método de pago:", 485, 90)
        ConfigurarCombo(Me.cmbMetodoPago, 620, 84, 310)

        AgregarEtiqueta(pnlCuerpo, "N° Operación:", 485, 130)
        Me.txtNumeroOperacion.Location = New Point(620, 124)
        Me.txtNumeroOperacion.Size = New Size(310, 34)
        Me.txtNumeroOperacion.BorderRadius = 6
        Me.txtNumeroOperacion.PlaceholderText = "Ej. OP-2026-0011"

        AgregarEtiqueta(pnlCuerpo, "Estado:", 485, 170)
        ConfigurarCombo(Me.cmbEstadoPago, 620, 164, 310)

        Me.lblSaldoPendiente.AutoSize = True
        Me.lblSaldoPendiente.Location = New Point(20, 214)
        Me.lblSaldoPendiente.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Me.lblSaldoPendiente.ForeColor = ModuleEstilos.ColorAzulOscuro
        Me.lblSaldoPendiente.Text = "Saldo pendiente de matrícula: S/ 0.00"

        ' Botones
        Me.btnNuevoPago.Location = New Point(520, 208)
        Me.btnNuevoPago.Size = New Size(125, 38)
        Me.btnNuevoPago.Text = "Nuevo"
        ModuleEstilos.EstilizarBoton(Me.btnNuevoPago, TipoBotonSistema.PrimarioAzul)

        Me.btnRegistrarPago.Location = New Point(655, 208)
        Me.btnRegistrarPago.Size = New Size(145, 38)
        Me.btnRegistrarPago.Text = "Registrar pago"
        ModuleEstilos.EstilizarBoton(Me.btnRegistrarPago, TipoBotonSistema.ConfirmarVerde)

        Me.btnLimpiarPago.Location = New Point(810, 208)
        Me.btnLimpiarPago.Size = New Size(120, 38)
        Me.btnLimpiarPago.Text = "Limpiar"
        ModuleEstilos.EstilizarBoton(Me.btnLimpiarPago, TipoBotonSistema.NeutroGris)

        ' Historial
        AgregarEtiqueta(pnlCuerpo, "Historial de pagos registrados", 20, 260, True)
        Me.dgvHistorialPagos.Location = New Point(20, 290)
        Me.dgvHistorialPagos.Size = New Size(915, 275)
        ModuleEstilos.EstilizarDataGrid(Me.dgvHistorialPagos)

        pnlCuerpo.Controls.AddRange(New Control() {
            txtCodigoMatriculaPago, btnBuscarMatriculaPago, txtEstudiantePago, cmbConceptoPago,
            txtMontoPago, dtpFechaPago, cmbMetodoPago, txtNumeroOperacion, cmbEstadoPago,
            lblSaldoPendiente, btnNuevoPago, btnRegistrarPago, btnLimpiarPago, dgvHistorialPagos
        })

        Me.Controls.Add(pnlCuerpo)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)

        CType(Me.dgvHistorialPagos, System.ComponentModel.ISupportInitialize).EndInit()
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

    Friend WithEvents txtCodigoMatriculaPago As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnBuscarMatriculaPago As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtEstudiantePago As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cmbConceptoPago As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents txtMontoPago As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents dtpFechaPago As DateTimePicker
    Friend WithEvents cmbMetodoPago As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents txtNumeroOperacion As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents cmbEstadoPago As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblSaldoPendiente As Label
    Friend WithEvents btnNuevoPago As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnRegistrarPago As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLimpiarPago As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvHistorialPagos As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnCerrarPagos As Guna.UI2.WinForms.Guna2Button
End Class
