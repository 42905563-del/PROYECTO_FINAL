Imports System.Data.OleDb

Public Class PersonalApoyo

    Public Property IdPersonal As Integer
    Public Property DNI As String
    Public Property Nombres As String
    Public Property Apellidos As String
    Public Property Cargo As String
    Public Property Area As String
    Public Property Telefono As String
    Public Property Estado As String

    Public ReadOnly Property NombreCompleto As String
        Get
            Return (Apellidos & ", " & Nombres).Trim(" "c, ","c)
        End Get
    End Property

    Public Shared Function ObtenerActivos() As List(Of PersonalApoyo)
        Dim lista As New List(Of PersonalApoyo)()
        Dim consulta As String =
            "SELECT IdPersonal, DNI, Nombres, Apellidos, Cargo, Area, Telefono, Estado " &
            "FROM PersonalApoyo WHERE Estado = ? ORDER BY Apellidos, Nombres"

        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Using comando As New OleDbCommand(consulta, conexion)
                comando.Parameters.Add("@p1", OleDbType.VarWChar).Value = "Activo"
                conexion.Open()
                Using lector As OleDbDataReader = comando.ExecuteReader()
                    While lector.Read()
                        lista.Add(New PersonalApoyo() With {
                            .IdPersonal = Convert.ToInt32(lector("IdPersonal")),
                            .DNI = lector("DNI").ToString(),
                            .Nombres = lector("Nombres").ToString(),
                            .Apellidos = lector("Apellidos").ToString(),
                            .Cargo = lector("Cargo").ToString(),
                            .Area = lector("Area").ToString(),
                            .Telefono = lector("Telefono").ToString(),
                            .Estado = lector("Estado").ToString()
                        })
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

    Public Shared Function ObtenerAreas() As List(Of String)
        Dim areas As New List(Of String)()
        Dim consulta As String =
            "SELECT DISTINCT Area FROM PersonalApoyo WHERE Area IS NOT NULL ORDER BY Area"

        Using conexion As New OleDbConnection(ModuleConexion.CadenaConexion)
            Using comando As New OleDbCommand(consulta, conexion)
                conexion.Open()
                Using lector As OleDbDataReader = comando.ExecuteReader()
                    While lector.Read()
                        Dim valor As String = lector("Area").ToString().Trim()
                        If Not String.IsNullOrEmpty(valor) Then
                            areas.Add(valor)
                        End If
                    End While
                End Using
            End Using
        End Using

        Return areas
    End Function

End Class
