Imports System.Data.OleDb
Imports System.IO

''' <summary>
''' Centraliza la ruta y cadena de conexión con Microsoft Access (.accdb).
''' </summary>
Module ModuleConexion

    ''' <summary>
    ''' Ruta principal del archivo BDUniversidad.accdb.
    ''' Para red local o cambio de equipo, modifique la ruta principal o copie BDUniversidad.accdb junto al ejecutable.
    ''' </summary>
    Public ReadOnly RutaBaseDatos As String = ObtenerRutaBaseDatos()

    Public ReadOnly CadenaConexion As String =
        "Provider=Microsoft.ACE.OLEDB.12.0;" &
        "Data Source=" & RutaBaseDatos & ";" &
        "Persist Security Info=False;"

    Private Function ObtenerRutaBaseDatos() As String
        Dim rutaPrincipal As String = "C:\PROYECTO_FINAL\BDUniversidad.accdb"
        If File.Exists(rutaPrincipal) Then
            Return rutaPrincipal
        End If

        Dim rutaAlternativa As String = "C:\Users\Usuario\OneDrive\Desktop\PROYECTO_FINAL\BDUniversidad.accdb"
        If File.Exists(rutaAlternativa) Then
            Return rutaAlternativa
        End If

        Dim rutaLocal As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BDUniversidad.accdb")
        If File.Exists(rutaLocal) Then
            Return rutaLocal
        End If

        Return rutaPrincipal
    End Function

    ''' <summary>
    ''' Verifica si el archivo físico de base de datos existe en la ruta configurada.
    ''' </summary>
    Public Function ExisteBaseDatos() As Boolean
        Return File.Exists(RutaBaseDatos)
    End Function

    ''' <summary>
    ''' Intenta abrir y cerrar una conexión OleDb con Microsoft Access.
    ''' </summary>
    Public Function ProbarConexion() As Boolean
        If Not ExisteBaseDatos() Then
            Return False
        End If

        Try
            Using conexion As New OleDbConnection(CadenaConexion)
                conexion.Open()
                Return True
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Devuelve un mensaje de diagnóstico detallado cuando falla la conexión con Access.
    ''' </summary>
    Public Function ObtenerMensajeDiagnosticoConexion() As String
        If Not ExisteBaseDatos() Then
            Return "No se encontró el archivo de base de datos en:" & Environment.NewLine & RutaBaseDatos
        End If

        Try
            Using conexion As New OleDbConnection(CadenaConexion)
                conexion.Open()
                Return "Conexión exitosa con BDUniversidad.accdb en:" & Environment.NewLine & RutaBaseDatos
            End Using
        Catch ex As OleDbException
            Return "Error de proveedor/conexión OleDb:" & Environment.NewLine & ex.Message &
                   Environment.NewLine & Environment.NewLine &
                   "Verifique que Microsoft Access Database Engine (ACE 12.0 / 16.0) coincida con la arquitectura del proyecto."
        Catch ex As Exception
            Return "Error al probar la conexión:" & Environment.NewLine & ex.Message
        End Try
    End Function

End Module
