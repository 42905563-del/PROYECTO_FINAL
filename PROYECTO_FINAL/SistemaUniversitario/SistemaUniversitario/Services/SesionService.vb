''' <summary>
''' Fuente única de verdad para la sesión del usuario autenticado en el sistema.
''' </summary>
Public NotInheritable Class SesionService

    Private Sub New()
    End Sub

    Public Shared Property IdUsuarioActual As Integer = 0
    Public Shared Property UsuarioActual As String = String.Empty
    Public Shared Property RolActual As String = String.Empty
    Public Shared Property IdDocenteVinculado As Integer = 0
    Public Shared Property IdEstudianteVinculado As Integer = 0
    Public Shared Property FechaInicioSesion As DateTime? = Nothing

    Public Shared ReadOnly Property HaySesionActiva As Boolean
        Get
            Return IdUsuarioActual > 0 AndAlso Not String.IsNullOrWhiteSpace(UsuarioActual)
        End Get
    End Property

    Public Shared Sub IniciarSesion(idUsuario As Integer, nombreUsuario As String, rol As String)
        IdUsuarioActual = idUsuario
        UsuarioActual = If(nombreUsuario, String.Empty).Trim()
        RolActual = If(rol, String.Empty).Trim()
        FechaInicioSesion = DateTime.Now
        IdDocenteVinculado = PermisosService.ResolverIdDocenteParaUsuario(UsuarioActual, RolActual)
        IdEstudianteVinculado = PermisosService.ResolverIdEstudianteParaUsuario(UsuarioActual, RolActual)
        LogService.RegistrarEvento("SesionService", $"Inicio de sesión: Usuario='{UsuarioActual}', Rol='{RolActual}'.")
    End Sub

    Public Shared Sub LimpiarSesion()
        If Not String.IsNullOrWhiteSpace(UsuarioActual) Then
            LogService.RegistrarEvento("SesionService", $"Cierre de sesión: Usuario='{UsuarioActual}'.")
        End If
        IdUsuarioActual = 0
        UsuarioActual = String.Empty
        RolActual = String.Empty
        IdDocenteVinculado = 0
        IdEstudianteVinculado = 0
        FechaInicioSesion = Nothing
    End Sub

End Class
