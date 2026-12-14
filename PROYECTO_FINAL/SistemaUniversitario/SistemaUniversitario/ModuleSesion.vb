''' <summary>
''' Fachada de compatibilidad unificada con SesionService (fuente única de verdad).
''' </summary>
Module ModuleSesion

    Public Property IdUsuarioActual As Integer
        Get
            Return SesionService.IdUsuarioActual
        End Get
        Set(value As Integer)
            SesionService.IdUsuarioActual = value
        End Set
    End Property

    Public Property NombreUsuarioActual As String
        Get
            Return SesionService.UsuarioActual
        End Get
        Set(value As String)
            SesionService.UsuarioActual = value
        End Set
    End Property

    Public Property UsuarioActual As String
        Get
            Return SesionService.UsuarioActual
        End Get
        Set(value As String)
            SesionService.UsuarioActual = value
        End Set
    End Property

    Public Property RolUsuarioActual As String
        Get
            Return SesionService.RolActual
        End Get
        Set(value As String)
            SesionService.RolActual = value
        End Set
    End Property

    Public Property RolActual As String
        Get
            Return SesionService.RolActual
        End Get
        Set(value As String)
            SesionService.RolActual = value
        End Set
    End Property

    Public Sub LimpiarSesion()
        SesionService.LimpiarSesion()
    End Sub

End Module
