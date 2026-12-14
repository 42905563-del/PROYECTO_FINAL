''' <summary>
''' Representa un docente de la institución.
''' </summary>
Public Class Docente
    Public Property IdDocente As Integer
    Public Property DNI As String
    Public Property Apellidos As String
    Public Property Nombres As String
    Public Property Especialidad As String
    Public Property GradoAcademico As String
    Public Property Telefono As String
    Public Property Correo As String
    Public Property Estado As String

    Public ReadOnly Property NombreCompleto As String
        Get
            Return String.Format("{0}, {1}", Apellidos, Nombres).Trim()
        End Get
    End Property
End Class

