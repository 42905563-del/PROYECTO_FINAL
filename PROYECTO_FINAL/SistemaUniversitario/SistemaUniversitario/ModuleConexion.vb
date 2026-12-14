''' <summary>
''' Fachada de compatibilidad unificada hacia ConexionBD.
''' Mantiene la compatibilidad con referencias existentes evitando rutas fijas o duplicadas.
''' </summary>
Module ModuleConexion

    Public ReadOnly Property RutaBaseDatos As String
        Get
            Return ConexionBD.RutaBaseDatos
        End Get
    End Property

    Public ReadOnly Property CadenaConexion As String
        Get
            Return ConexionBD.CadenaConexion
        End Get
    End Property

    Public Function ExisteBaseDatos() As Boolean
        Return ConexionBD.ExisteBaseDatos()
    End Function

    Public Function ProbarConexion() As Boolean
        Return ConexionBD.ProbarConexion()
    End Function

    Public Function VerificarConexion() As ResultadoConexion
        Return ConexionBD.VerificarConexion()
    End Function

    Public Function ObtenerMensajeDiagnosticoConexion() As String
        Dim res As ResultadoConexion = ConexionBD.VerificarConexion()
        If res.Exitoso Then
            Return res.MensajeAmigable & Environment.NewLine & res.RutaActual
        End If
        Return res.MensajeAmigable & Environment.NewLine & Environment.NewLine & res.Recomendacion
    End Function

End Module
