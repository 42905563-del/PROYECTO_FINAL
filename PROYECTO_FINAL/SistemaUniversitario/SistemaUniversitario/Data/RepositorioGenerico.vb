Imports System.Data.OleDb

''' <summary>
''' Repositorio genérico para operaciones parametrizadas OleDb con Microsoft Access.
''' Garantiza el uso correcto de bloques Using y parámetros posicionales.
''' </summary>
Public NotInheritable Class RepositorioGenerico

    Private Sub New()
    End Sub

    Public Shared Function ConsultarTabla(sql As String, ParamArray parametros() As OleDbParameter) As DataTable
        Dim tabla As New DataTable()
        Using conexion As OleDbConnection = ConexionBD.CrearConexion()
            Using comando As New OleDbCommand(sql, conexion)
                AgregarParametros(comando, parametros)
                Using adaptador As New OleDbDataAdapter(comando)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using
        Return tabla
    End Function

    Public Shared Function ConsultarTablaLista(sql As String, parametros As IEnumerable(Of OleDbParameter)) As DataTable
        Dim tabla As New DataTable()
        Using conexion As OleDbConnection = ConexionBD.CrearConexion()
            Using comando As New OleDbCommand(sql, conexion)
                If parametros IsNot Nothing Then
                    For Each p As OleDbParameter In parametros
                        comando.Parameters.Add(p)
                    Next
                End If
                Using adaptador As New OleDbDataAdapter(comando)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using
        Return tabla
    End Function

    Public Shared Function EjecutarEscalar(sql As String, ParamArray parametros() As OleDbParameter) As Object
        Using conexion As OleDbConnection = ConexionBD.CrearConexion()
            Using comando As New OleDbCommand(sql, conexion)
                AgregarParametros(comando, parametros)
                conexion.Open()
                Return comando.ExecuteScalar()
            End Using
        End Using
    End Function

    Public Shared Function EjecutarComando(sql As String, ParamArray parametros() As OleDbParameter) As Integer
        Using conexion As OleDbConnection = ConexionBD.CrearConexion()
            Using comando As New OleDbCommand(sql, conexion)
                AgregarParametros(comando, parametros)
                conexion.Open()
                Return comando.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Shared Function ExisteDuplicadoTexto(tabla As String, columna As String, valor As String, columnaId As String, idExcluir As Integer) As Boolean
        Dim sql As String = $"SELECT COUNT(*) FROM [{tabla}] WHERE UCase(Trim([{columna}])) = UCase(?) AND [{columnaId}] <> ?"
        Dim res As Object = EjecutarEscalar(
            sql,
            New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = If(valor, String.Empty).Trim()},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idExcluir}
        )
        Return Convert.ToInt32(res) > 0
    End Function

    Public Shared Function CambiarEstadoLogicoTexto(tabla As String, columnaId As String, idRegistro As Integer, nuevoEstado As String) As Integer
        Dim sql As String = $"UPDATE [{tabla}] SET Estado = ? WHERE [{columnaId}] = ?"
        Return EjecutarComando(
            sql,
            New OleDbParameter("@p1", OleDbType.VarWChar) With {.Value = nuevoEstado},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idRegistro}
        )
    End Function

    Public Shared Function CambiarEstadoLogicoBooleano(tabla As String, columnaId As String, idRegistro As Integer, activo As Boolean) As Integer
        Dim sql As String = $"UPDATE [{tabla}] SET Estado = ? WHERE [{columnaId}] = ?"
        Return EjecutarComando(
            sql,
            New OleDbParameter("@p1", OleDbType.Boolean) With {.Value = activo},
            New OleDbParameter("@p2", OleDbType.Integer) With {.Value = idRegistro}
        )
    End Function

    Private Shared Sub AgregarParametros(comando As OleDbCommand, parametros() As OleDbParameter)
        If parametros Is Nothing Then Return
        For Each p As OleDbParameter In parametros
            comando.Parameters.Add(p)
        Next
    End Sub

End Class
