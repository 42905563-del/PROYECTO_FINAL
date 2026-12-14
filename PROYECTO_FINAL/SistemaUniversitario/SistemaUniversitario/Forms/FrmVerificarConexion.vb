Imports Guna.UI2.WinForms

Public Class FrmVerificarConexion
    Inherits Form

    Private txtRuta As Guna2TextBox
    Private lblExiste As Label
    Private lblProveedor As Label
    Private lblResultado As Label
    Private lblTablas As Label
    Private lblFecha As Label
    Private txtDetalle As TextBox
    Private btnProbar As Guna2Button
    Private btnCambiarArchivo As Guna2Button
    Private btnCerrar As Guna2Button

    Public Sub New()
        InicializarComponentes()
        EjecutarDiagnostico()
    End Sub

    Private Sub InicializarComponentes()
        Me.ClientSize = New Size(760, 540)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = ModuleEstilos.ColorFondoMuyClaro
        Me.Text = "Verificar Conexión - Sistema Académico"

        btnCerrar = New Guna2Button()
        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("VERIFICAR CONEXIÓN", "Diagnóstico real de BDUniversidad.accdb y proveedor ACE OLEDB", 760)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(btnCerrar, 760)
        AddHandler btnCerrar.Click, Sub(s, e) Me.Close()

        Dim card As New Guna2Panel With {
            .Location = New Point(20, 96),
            .Size = New Size(720, 368),
            .BorderRadius = 10,
            .BorderThickness = 1,
            .BorderColor = ModuleEstilos.ColorGrisBorde,
            .FillColor = Color.White
        }

        txtRuta = New Guna2TextBox With {.Location = New Point(170, 16), .Size = New Size(525, 34), .ReadOnly = True, .BorderRadius = 6}
        lblExiste = New Label With {.AutoSize = True, .Location = New Point(170, 62), .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)}
        lblProveedor = New Label With {.AutoSize = True, .Location = New Point(170, 92), .Font = New Font("Segoe UI", 9.5F)}
        lblResultado = New Label With {.AutoSize = True, .Location = New Point(170, 122), .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)}
        lblTablas = New Label With {.AutoSize = True, .Location = New Point(170, 152), .Font = New Font("Segoe UI", 9.5F)}
        lblFecha = New Label With {.AutoSize = True, .Location = New Point(170, 182), .Font = New Font("Segoe UI", 9.5F)}

        txtDetalle = New TextBox With {
            .Location = New Point(20, 214),
            .Size = New Size(675, 92),
            .Multiline = True,
            .ReadOnly = True,
            .ScrollBars = ScrollBars.Vertical,
            .BackColor = ModuleEstilos.ColorFondoMuyClaro,
            .Font = New Font("Segoe UI", 9.0F)
        }

        btnProbar = New Guna2Button With {.Location = New Point(20, 316), .Size = New Size(175, 38), .Text = "Probar nuevamente"}
        ModuleEstilos.EstilizarBoton(btnProbar, TipoBotonSistema.PrimarioAzul)
        AddHandler btnProbar.Click, Sub(s, e) EjecutarDiagnostico()

        btnCambiarArchivo = New Guna2Button With {.Location = New Point(208, 316), .Size = New Size(210, 38), .Text = "Cambiar archivo .accdb"}
        ModuleEstilos.EstilizarBoton(btnCambiarArchivo, TipoBotonSistema.ConfirmarVerde)
        AddHandler btnCambiarArchivo.Click, Sub(s, e)
                                                If ConexionBD.SeleccionarBaseDatosManual(Me) Then
                                                    EjecutarDiagnostico()
                                                End If
                                            End Sub

        card.Controls.AddRange(New Control() {
            New Label With {.AutoSize = True, .Location = New Point(20, 24), .Text = "Ruta actual:", .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)},
            New Label With {.AutoSize = True, .Location = New Point(20, 62), .Text = "Archivo existe:", .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)},
            New Label With {.AutoSize = True, .Location = New Point(20, 92), .Text = "Proveedor:", .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)},
            New Label With {.AutoSize = True, .Location = New Point(20, 122), .Text = "Resultado:", .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)},
            New Label With {.AutoSize = True, .Location = New Point(20, 152), .Text = "Tablas accesibles:", .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)},
            New Label With {.AutoSize = True, .Location = New Point(20, 182), .Text = "Última prueba:", .Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)},
            txtRuta, lblExiste, lblProveedor, lblResultado, lblTablas, lblFecha, txtDetalle, btnProbar, btnCambiarArchivo
        })

        Me.Controls.Add(card)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)
    End Sub

    Private Sub EjecutarDiagnostico()
        Dim res As ResultadoConexion = ConexionBD.VerificarConexion()
        txtRuta.Text = res.RutaActual
        lblExiste.Text = If(res.ArchivoExiste, "Sí (archivo encontrado)", "No (archivo inexistente)")
        lblExiste.ForeColor = If(res.ArchivoExiste, ModuleEstilos.ColorVerdeConfirmar, ModuleEstilos.ColorRojoEliminar)
        lblProveedor.Text = res.ProveedorUtilizado
        lblResultado.Text = If(res.Exitoso, "Conexión exitosa", "Error de conexión")
        lblResultado.ForeColor = If(res.Exitoso, ModuleEstilos.ColorVerdeConfirmar, ModuleEstilos.ColorRojoEliminar)
        lblTablas.Text = res.TablasAccesibles.ToString()
        lblFecha.Text = res.FechaHoraPrueba.ToString("dd/MM/yyyy HH:mm:ss")

        If res.Exitoso Then
            txtDetalle.Text = res.MensajeAmigable & Environment.NewLine &
                              "Tablas: " & String.Join(", ", res.ListaTablas)
        Else
            txtDetalle.Text = res.MensajeAmigable & Environment.NewLine & Environment.NewLine &
                              "Recomendación: " & res.Recomendacion
        End If
    End Sub

End Class
