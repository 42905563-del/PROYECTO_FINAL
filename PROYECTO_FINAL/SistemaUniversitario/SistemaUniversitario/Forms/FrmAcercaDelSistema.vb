Imports Guna.UI2.WinForms

Public Class FrmAcercaDelSistema
    Inherits Form

    Private btnCerrar As Guna2Button

    Public Sub New()
        InicializarComponentes()
    End Sub

    Private Sub InicializarComponentes()
        Me.ClientSize = New Size(680, 480)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = ModuleEstilos.ColorFondoMuyClaro
        Me.Text = "Acerca del Sistema - Sistema Académico"

        btnCerrar = New Guna2Button()
        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("ACERCA DEL SISTEMA", "Información institucional y ficha técnica", 680)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(btnCerrar, 680)
        AddHandler btnCerrar.Click, Sub(s, e) Me.Close()

        Dim card As New Guna2Panel With {
            .Location = New Point(24, 98),
            .Size = New Size(632, 306),
            .BorderRadius = 10,
            .BorderThickness = 1,
            .BorderColor = ModuleEstilos.ColorGrisBorde,
            .FillColor = Color.White
        }

        Dim lblInfo As New Label With {
            .Location = New Point(22, 18),
            .Size = New Size(588, 270),
            .Font = New Font("Segoe UI", 10.0F),
            .ForeColor = ModuleEstilos.ColorTextoPrincipal,
            .Text =
                "Nombre del sistema: Sistema de Gestión Académica (SistemaUniversitario)" & vbCrLf &
                "Versión: v1.0.0   |   Fecha de versión: 14/12/2026" & vbCrLf &
                "Institución: Institución Educativa Superior Tecnológica" & vbCrLf &
                "Lema: Gestión, conocimiento, mejores futuros" & vbCrLf & vbCrLf &
                "Tecnologías utilizadas:" & vbCrLf &
                "  • Visual Basic .NET Windows Forms (.NET 10 / net10.0-windows, x86)" & vbCrLf &
                "  • Microsoft Access (BDUniversidad.accdb) vía System.Data.OleDb (ACE)" & vbCrLf &
                "  • Guna.UI2.WinForms 2.0.5.1 y ReaLTaiizor 3.8.2.1" & vbCrLf &
                "  • QuestPDF 2026.9.2 para generación de reportes PDF" & vbCrLf & vbCrLf &
                "Descripción: Plataforma integral para la administración de personas, carreras, cursos, periodos, aulas, horarios, matrículas transaccionales, pagos, asistencias, calificaciones, constancias y reportes PDF."
        }
        card.Controls.Add(lblInfo)

        Me.Controls.Add(card)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)
    End Sub

End Class
