''' <summary>
''' Representa un estudiante registrado en la institución.
''' </summary>
Public Class Estudiante
    Public Property IdEstudiante As Integer
    Public Property CodigoEstudiante As String
    Public Property DNI As String
    Public Property ApellidoPaterno As String
    Public Property ApellidoMaterno As String
    Public Property Nombres As String
    Public Property FechaNacimiento As DateTime?
    Public Property Sexo As String
    Public Property Telefono As String
    Public Property Correo As String
    Public Property Direccion As String
    Public Property Distrito As String
    Public Property IdCarrera As Integer
    Public Property FechaIngreso As DateTime?
    Public Property Estado As String

    Public ReadOnly Property NombreCompleto As String
        Get
            Return String.Format("{0} {1}, {2}", ApellidoPaterno, ApellidoMaterno, Nombres).Trim()
        End Get
    End Property
End Class

