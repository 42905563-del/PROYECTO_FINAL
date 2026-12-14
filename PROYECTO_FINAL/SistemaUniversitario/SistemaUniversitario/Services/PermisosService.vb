Imports System.Data.OleDb
Imports System.Text.RegularExpressions

''' <summary>
''' Módulos funcionales del sistema para evaluación centralizada de permisos por rol.
''' </summary>
Public Enum ModuloSistema
    Personas
    PersonalApoyo
    Academico
    Horarios
    Matricula
    Pagos
    ConstanciaMatricula
    AsistenciaEstudiantil
    Calificaciones
    ConsultasGenerales
    Reportes
    Ayuda
End Enum

''' <summary>
''' Centraliza el control de permisos por rol en menús, botones y dentro de cada formulario.
''' </summary>
Public NotInheritable Class PermisosService

    Private Sub New()
    End Sub

    Public Shared Function EsAdministrador() As Boolean
        Return String.Equals(SesionService.RolActual, "Administrador", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Shared Function EsSecretaria() As Boolean
        Return String.Equals(SesionService.RolActual, "Secretaría", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(SesionService.RolActual, "Secretaria", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Shared Function EsDocente() As Boolean
        Return String.Equals(SesionService.RolActual, "Docente", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Shared Function EsEstudiante() As Boolean
        Return String.Equals(SesionService.RolActual, "Estudiante", StringComparison.OrdinalIgnoreCase)
    End Function

    Public Shared Function TieneAccesoModulo(modulo As ModuloSistema) As Boolean
        If Not SesionService.HaySesionActiva Then Return False
        If EsAdministrador() Then Return True

        Select Case modulo
            Case ModuloSistema.Personas, ModuloSistema.PersonalApoyo, ModuloSistema.Academico
                Return EsSecretaria()
            Case ModuloSistema.Matricula, ModuloSistema.Pagos
                Return EsSecretaria()
            Case ModuloSistema.ConstanciaMatricula
                Return EsSecretaria() OrElse EsEstudiante()
            Case ModuloSistema.Horarios
                Return EsSecretaria() OrElse EsDocente()
            Case ModuloSistema.AsistenciaEstudiantil, ModuloSistema.Calificaciones
                Return EsDocente()
            Case ModuloSistema.ConsultasGenerales
                Return EsSecretaria() OrElse EsDocente() OrElse EsEstudiante()
            Case ModuloSistema.Reportes
                Return EsSecretaria() OrElse EsDocente()
            Case ModuloSistema.Ayuda
                Return True
            Case Else
                Return False
        End Select
    End Function

    Public Shared Function ValidarAccesoFormulario(modulo As ModuloSistema, nombreModulo As String, Optional mostrarMensaje As Boolean = True) As Boolean
        If TieneAccesoModulo(modulo) Then Return True
        If mostrarMensaje Then
            MessageBox.Show(
                $"Su rol actual ({If(String.IsNullOrWhiteSpace(SesionService.RolActual), "Sin sesión", SesionService.RolActual)}) no tiene permisos para acceder a {nombreModulo}.",
                "Acceso restringido",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
        End If
        Return False
    End Function

    ''' <summary>
    ''' Vincula un usuario de rol Docente con su registro en Docentes usando coincidencia por correo, DNI o sufijo numérico (ej. docente1 -> IdDocente 1).
    ''' </summary>
    Public Shared Function ResolverIdDocenteParaUsuario(nombreUsuario As String, rol As String) As Integer
        If Not String.Equals(rol, "Docente", StringComparison.OrdinalIgnoreCase) Then Return 0
        If String.IsNullOrWhiteSpace(nombreUsuario) Then Return 0

        Try
            Dim user As String = nombreUsuario.Trim()
            Dim dt As DataTable = RepositorioGenerico.ConsultarTabla(
                "SELECT IdDocente, DNI, Correo FROM Docentes WHERE Estado = 'Activo' ORDER BY IdDocente ASC"
            )
            For Each r As DataRow In dt.Rows
                Dim dni As String = r("DNI").ToString().Trim()
                Dim correo As String = r("Correo").ToString().Trim()
                Dim prefijoCorreo As String = If(correo.Contains("@"), correo.Split("@"c)(0), correo)
                If String.Equals(user, dni, StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(user, prefijoCorreo, StringComparison.OrdinalIgnoreCase) Then
                    Return Convert.ToInt32(r("IdDocente"))
                End If
            Next

            Dim m As Match = Regex.Match(user, "(\d+)$")
            If m.Success Then
                Dim idCandidato As Integer = Convert.ToInt32(m.Groups(1).Value)
                For Each r As DataRow In dt.Rows
                    If Convert.ToInt32(r("IdDocente")) = idCandidato Then
                        Return idCandidato
                    End If
                Next
            End If
        Catch ex As Exception
            LogService.RegistrarError("PermisosService.ResolverIdDocenteParaUsuario", ex)
        End Try

        Return 0
    End Function

    ''' <summary>
    ''' Vincula un usuario de rol Estudiante con su ficha en Estudiantes usando código, DNI, correo o sufijo numérico (ej. estudiante1 -> IdEstudiante 1).
    ''' </summary>
    Public Shared Function ResolverIdEstudianteParaUsuario(nombreUsuario As String, rol As String) As Integer
        If Not String.Equals(rol, "Estudiante", StringComparison.OrdinalIgnoreCase) Then Return 0
        If String.IsNullOrWhiteSpace(nombreUsuario) Then Return 0

        Try
            Dim user As String = nombreUsuario.Trim()
            Dim dt As DataTable = RepositorioGenerico.ConsultarTabla(
                "SELECT IdEstudiante, CodigoEstudiante, DNI, Correo FROM Estudiantes ORDER BY IdEstudiante ASC"
            )
            For Each r As DataRow In dt.Rows
                Dim cod As String = r("CodigoEstudiante").ToString().Trim()
                Dim dni As String = r("DNI").ToString().Trim()
                Dim correo As String = r("Correo").ToString().Trim()
                Dim prefijoCorreo As String = If(correo.Contains("@"), correo.Split("@"c)(0), correo)
                If String.Equals(user, cod, StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(user, dni, StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(user, prefijoCorreo, StringComparison.OrdinalIgnoreCase) Then
                    Return Convert.ToInt32(r("IdEstudiante"))
                End If
            Next

            Dim m As Match = Regex.Match(user, "(\d+)$")
            If m.Success Then
                Dim idCandidato As Integer = Convert.ToInt32(m.Groups(1).Value)
                For Each r As DataRow In dt.Rows
                    If Convert.ToInt32(r("IdEstudiante")) = idCandidato Then
                        Return idCandidato
                    End If
                Next
            End If
        Catch ex As Exception
            LogService.RegistrarError("PermisosService.ResolverIdEstudianteParaUsuario", ex)
        End Try

        Return 0
    End Function

End Class
