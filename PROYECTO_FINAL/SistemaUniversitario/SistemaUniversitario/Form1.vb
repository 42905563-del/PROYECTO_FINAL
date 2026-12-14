Public Class Form1
    Private contadorPuntos As Integer = 0
    Private transicionIniciada As Boolean = False

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If Guna2ProgressBar1.Value < 100 Then
            Guna2ProgressBar1.Value += 2
        ElseIf Not transicionIniciada Then
            transicionIniciada = True
            DetenerTimers()

            Dim siguienteForm As New FormLogin()
            siguienteForm.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Opacity = 1.0
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        contadorPuntos += 1
        Select Case contadorPuntos Mod 4
            Case 0
                Guna2HtmlLabel1.Text = "Cargando módulos"
            Case 1
                Guna2HtmlLabel1.Text = "Cargando módulos."
            Case 2
                Guna2HtmlLabel1.Text = "Cargando módulos.."
            Case 3
                Guna2HtmlLabel1.Text = "Cargando módulos..."
        End Select
    End Sub

    Private Sub DetenerTimers()
        If Timer1 IsNot Nothing Then Timer1.Stop()
        If Timer2 IsNot Nothing Then Timer2.Stop()
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        DetenerTimers()
    End Sub
End Class
