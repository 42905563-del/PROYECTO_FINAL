Imports System.IO
Imports System.Text

''' <summary>
''' Servicio centralizado de registro técnico de errores y eventos del sistema.
''' Evita exponer detalles internos o trazas de excepción al usuario final.
''' </summary>
Public NotInheritable Class LogService

    Private Sub New()
    End Sub

    Private Shared ReadOnly BloqueoArchivo As New Object()

    Public Shared ReadOnly Property RutaArchivoLog As String
        Get
            Dim carpeta As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs")
            Return Path.Combine(carpeta, "sistema.log")
        End Get
    End Property

    Public Shared Sub RegistrarError(modulo As String, ex As Exception, Optional contexto As String = "")
        Try
            Dim carpeta As String = Path.GetDirectoryName(RutaArchivoLog)
            If Not String.IsNullOrWhiteSpace(carpeta) AndAlso Not Directory.Exists(carpeta) Then
                Directory.CreateDirectory(carpeta)
            End If

            Dim sb As New StringBuilder()
            sb.AppendLine("--------------------------------------------------------------------------------")
            sb.AppendLine($"Fecha/Hora : {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
            sb.AppendLine($"Módulo     : {modulo}")
            If Not String.IsNullOrWhiteSpace(contexto) Then
                sb.AppendLine($"Contexto   : {contexto}")
            End If
            If ex IsNot Nothing Then
                sb.AppendLine($"Excepción  : {ex.GetType().FullName}")
                sb.AppendLine($"Mensaje    : {ex.Message}")
                sb.AppendLine($"StackTrace : {ex.StackTrace}")
            End If

            SyncLock BloqueoArchivo
                File.AppendAllText(RutaArchivoLog, sb.ToString(), Encoding.UTF8)
            End SyncLock
        Catch
            ' No propagar errores secundarios del registrador de eventos
        End Try
    End Sub

    Public Shared Sub RegistrarEvento(modulo As String, mensaje As String)
        Try
            Dim carpeta As String = Path.GetDirectoryName(RutaArchivoLog)
            If Not String.IsNullOrWhiteSpace(carpeta) AndAlso Not Directory.Exists(carpeta) Then
                Directory.CreateDirectory(carpeta)
            End If

            Dim linea As String = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{modulo}] {mensaje}{Environment.NewLine}"
            SyncLock BloqueoArchivo
                File.AppendAllText(RutaArchivoLog, linea, Encoding.UTF8)
            End SyncLock
        Catch
        End Try
    End Sub

End Class
