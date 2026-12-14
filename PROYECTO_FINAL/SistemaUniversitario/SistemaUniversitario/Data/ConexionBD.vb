Imports System.Configuration
Imports System.Data.OleDb
Imports System.IO

''' <summary>
''' Clasificación de errores posibles al conectar con Microsoft Access.
''' </summary>
Public Enum TipoErrorConexion
    Ninguno = 0
    ArchivoInexistente = 1
    RutaInvalida = 2
    BaseBloqueada = 3
    ProveedorNoInstalado = 4
    ErrorPermisos = 5
    ErrorConexion = 6
End Enum

''' <summary>
''' Resultado estructurado de diagnóstico de conexión con BDUniversidad.accdb.
''' </summary>
Public Class ResultadoConexion
    Public Property Exitoso As Boolean
    Public Property RutaActual As String = String.Empty
    Public Property ArchivoExiste As Boolean
    Public Property ProveedorUtilizado As String = String.Empty
    Public Property TablasAccesibles As Integer
    Public Property ListaTablas As New List(Of String)()
    Public Property FechaHoraPrueba As DateTime = DateTime.Now
    Public Property TipoError As TipoErrorConexion = TipoErrorConexion.Ninguno
    Public Property MensajeAmigable As String = String.Empty
    Public Property Recomendacion As String = String.Empty
    Public Property DetalleTecnico As String = String.Empty
End Class

''' <summary>
''' Servicio centralizado de configuración, resolución de ruta y conexión OleDb a Microsoft Access.
''' </summary>
Public NotInheritable Class ConexionBD

    Private Sub New()
    End Sub

    Private Shared _rutaBaseDatos As String = String.Empty
    Private Shared _proveedorActual As String = "Microsoft.ACE.OLEDB.12.0"

    Private Shared ReadOnly Property RutaArchivoConfiguracionLocal As String
        Get
            Return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bd_ruta.cfg")
        End Get
    End Property

    Public Shared Property RutaBaseDatos As String
        Get
            If String.IsNullOrWhiteSpace(_rutaBaseDatos) Then
                _rutaBaseDatos = ResolverRutaInicial()
            End If
            Return _rutaBaseDatos
        End Get
        Set(value As String)
            _rutaBaseDatos = If(value, String.Empty).Trim()
        End Set
    End Property

    Public Shared Property ProveedorActual As String
        Get
            Return _proveedorActual
        End Get
        Set(value As String)
            If Not String.IsNullOrWhiteSpace(value) Then
                _proveedorActual = value.Trim()
            End If
        End Set
    End Property

    Public Shared ReadOnly Property CadenaConexion As String
        Get
            Return $"Provider={ProveedorActual};Data Source={RutaBaseDatos};Persist Security Info=False;"
        End Get
    End Property

    Private Shared Function ResolverRutaInicial() As String
        ' 1. Ruta guardada manualmente mediante selector de archivo
        Try
            If File.Exists(RutaArchivoConfiguracionLocal) Then
                Dim rutaGuardada As String = File.ReadAllText(RutaArchivoConfiguracionLocal).Trim()
                If Not String.IsNullOrWhiteSpace(rutaGuardada) AndAlso File.Exists(rutaGuardada) Then
                    Return rutaGuardada
                End If
            End If
        Catch ex As Exception
            LogService.RegistrarError("ConexionBD.ResolverRutaInicial", ex, "Leyendo bd_ruta.cfg")
        End Try

        ' 2. Ruta configurada en App.config (appSettings o connectionStrings)
        Try
            Dim proveedorCfg As String = ConfigurationManager.AppSettings("ProveedorAccess")
            If Not String.IsNullOrWhiteSpace(proveedorCfg) Then
                _proveedorActual = proveedorCfg.Trim()
            End If

            Dim rutaAppCfg As String = ConfigurationManager.AppSettings("RutaBaseDatos")
            If Not String.IsNullOrWhiteSpace(rutaAppCfg) Then
                Dim rutaExpandida As String = ResolverRutaRelativaOAbsoluta(rutaAppCfg.Trim())
                If File.Exists(rutaExpandida) Then
                    Return rutaExpandida
                End If
            End If

            Dim cs = ConfigurationManager.ConnectionStrings("BDUniversidad")
            If cs IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(cs.ConnectionString) Then
                Dim builder As New OleDbConnectionStringBuilder(cs.ConnectionString)
                If Not String.IsNullOrWhiteSpace(builder.Provider) Then
                    _proveedorActual = builder.Provider
                End If
                If Not String.IsNullOrWhiteSpace(builder.DataSource) Then
                    Dim rutaCs As String = ResolverRutaRelativaOAbsoluta(builder.DataSource)
                    If File.Exists(rutaCs) Then
                        Return rutaCs
                    End If
                End If
            End If
        Catch ex As Exception
            LogService.RegistrarError("ConexionBD.ResolverRutaInicial", ex, "Leyendo App.config")
        End Try

        ' 3. Ruta junto al ejecutable
        Dim rutaJuntoExe As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BDUniversidad.accdb")
        If File.Exists(rutaJuntoExe) Then
            Return rutaJuntoExe
        End If

        ' 4. Búsqueda ascendente desde el ejecutable (entorno de desarrollo bin\Debug\net10.0-windows)
        Try
            Dim dirActual As DirectoryInfo = New DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory)
            For nivel As Integer = 1 To 6
                If dirActual Is Nothing OrElse dirActual.Parent Is Nothing Then Exit For
                dirActual = dirActual.Parent
                Dim candidata As String = Path.Combine(dirActual.FullName, "BDUniversidad.accdb")
                If File.Exists(candidata) Then
                    Return candidata
                End If
            Next
        Catch
        End Try

        ' Si no se encuentra automáticamente, retorna la ruta esperada junto al ejecutable
        Return rutaJuntoExe
    End Function

    Private Shared Function ResolverRutaRelativaOAbsoluta(ruta As String) As String
        If Path.IsPathRooted(ruta) Then Return ruta
        Return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ruta))
    End Function

    Public Shared Sub GuardarRutaConfigurada(nuevaRuta As String)
        RutaBaseDatos = nuevaRuta
        Try
            File.WriteAllText(RutaArchivoConfiguracionLocal, RutaBaseDatos)
        Catch ex As Exception
            LogService.RegistrarError("ConexionBD.GuardarRutaConfigurada", ex)
        End Try
    End Sub

    Public Shared Sub RecargarConfiguracion()
        _rutaBaseDatos = ResolverRutaInicial()
    End Sub

    Public Shared Function SeleccionarBaseDatosManual(Optional owner As IWin32Window = Nothing) As Boolean
        Using ofd As New OpenFileDialog()
            ofd.Title = "Seleccionar archivo de base de datos Microsoft Access"
            ofd.Filter = "Base de datos Access (*.accdb)|*.accdb|Todos los archivos (*.*)|*.*"
            ofd.FileName = "BDUniversidad.accdb"
            If Not String.IsNullOrWhiteSpace(RutaBaseDatos) Then
                Dim dirIni As String = Path.GetDirectoryName(RutaBaseDatos)
                If Not String.IsNullOrWhiteSpace(dirIni) AndAlso Directory.Exists(dirIni) Then
                    ofd.InitialDirectory = dirIni
                End If
            End If

            If ofd.ShowDialog(owner) = DialogResult.OK Then
                GuardarRutaConfigurada(ofd.FileName)
                Return True
            End If
        End Using
        Return False
    End Function

    Public Shared Function EsRutaValida(ruta As String) As Boolean
        If String.IsNullOrWhiteSpace(ruta) Then Return False
        Try
            Dim caracteresInvalidos() As Char = Path.GetInvalidPathChars()
            If ruta.IndexOfAny(caracteresInvalidos) >= 0 Then Return False
            Dim fullPath As String = Path.GetFullPath(ruta)
            Dim ext As String = Path.GetExtension(fullPath)
            Return String.Equals(ext, ".accdb", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(ext, ".mdb", StringComparison.OrdinalIgnoreCase)
        Catch
            Return False
        End Try
    End Function

    Public Shared Function ExisteBaseDatos() As Boolean
        Return EsRutaValida(RutaBaseDatos) AndAlso File.Exists(RutaBaseDatos)
    End Function

    Public Shared Function CrearConexion() As OleDbConnection
        Return New OleDbConnection(CadenaConexion)
    End Function

    ''' <summary>
    ''' Función central de diagnóstico real de conexión, archivo, proveedor y tablas accesibles.
    ''' </summary>
    Public Shared Function VerificarConexion(Optional rutaPrueba As String = Nothing) As ResultadoConexion
        Dim ruta As String = If(rutaPrueba IsNot Nothing, rutaPrueba.Trim(), RutaBaseDatos)
        Dim res As New ResultadoConexion() With {
            .RutaActual = ruta,
            .ProveedorUtilizado = ProveedorActual,
            .FechaHoraPrueba = DateTime.Now
        }

        If Not EsRutaValida(ruta) Then
            res.Exitoso = False
            res.ArchivoExiste = False
            res.TipoError = TipoErrorConexion.RutaInvalida
            res.MensajeAmigable = "La ruta de la base de datos no es válida o no corresponde a un archivo .accdb."
            res.Recomendacion = "Seleccione un archivo BDUniversidad.accdb válido mediante el botón 'Cambiar archivo' o revise App.config."
            Return res
        End If

        res.ArchivoExiste = File.Exists(ruta)
        If Not res.ArchivoExiste Then
            res.Exitoso = False
            res.TipoError = TipoErrorConexion.ArchivoInexistente
            res.MensajeAmigable = "No se encontró el archivo de base de datos BDUniversidad.accdb en la ruta configurada."
            res.Recomendacion = "Verifique la ubicación del archivo o seleccione manualmente BDUniversidad.accdb."
            Return res
        End If

        ' Verificar permisos básicos de lectura
        Try
            Using fs As FileStream = File.Open(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
            End Using
        Catch ex As UnauthorizedAccessException
            LogService.RegistrarError("ConexionBD.VerificarConexion", ex, ruta)
            res.Exitoso = False
            res.TipoError = TipoErrorConexion.ErrorPermisos
            res.MensajeAmigable = "No cuenta con permisos suficientes para leer el archivo de base de datos."
            res.Recomendacion = "Mueva la base de datos a una carpeta con permisos de lectura/escritura o ejecute con los permisos adecuados."
            res.DetalleTecnico = ex.Message
            Return res
        Catch ex As IOException
            LogService.RegistrarError("ConexionBD.VerificarConexion", ex, ruta)
            res.Exitoso = False
            res.TipoError = TipoErrorConexion.BaseBloqueada
            res.MensajeAmigable = "La base de datos se encuentra bloqueada o en uso exclusivo por otro programa."
            res.Recomendacion = "Cierre Microsoft Access u otra instancia abierta que esté bloqueando el archivo (.laccdb) e intente nuevamente."
            res.DetalleTecnico = ex.Message
            Return res
        End Try

        ' Intentar abrir conexión real (probando ACE 12.0 y luego ACE 16.0 si el proveedor no está registrado)
        Dim proveedores() As String = If(ProveedorActual.Contains("16.0"),
                                         New String() {ProveedorActual, "Microsoft.ACE.OLEDB.12.0"},
                                         New String() {ProveedorActual, "Microsoft.ACE.OLEDB.16.0"})

        Dim ultimaExcepcion As Exception = Nothing
        For Each prov As String In proveedores
            Dim cs As String = $"Provider={prov};Data Source={ruta};Persist Security Info=False;"
            Try
                Using conexion As New OleDbConnection(cs)
                    conexion.Open()
                    Dim schemaTablas As DataTable = conexion.GetSchema("Tables")
                    For Each fila As DataRow In schemaTablas.Rows
                        If String.Equals(fila("TABLE_TYPE").ToString(), "TABLE", StringComparison.OrdinalIgnoreCase) Then
                            res.ListaTablas.Add(fila("TABLE_NAME").ToString())
                        End If
                    Next
                    res.TablasAccesibles = res.ListaTablas.Count
                    res.ProveedorUtilizado = prov
                    If rutaPrueba Is Nothing Then _proveedorActual = prov
                    res.Exitoso = True
                    res.TipoError = TipoErrorConexion.Ninguno
                    res.MensajeAmigable = $"Conexión exitosa. Se verificaron {res.TablasAccesibles} tablas accesibles en BDUniversidad.accdb."
                    res.Recomendacion = "El sistema está listo para operar con normalidad."
                    Return res
                End Using
            Catch ex As InvalidOperationException
                ultimaExcepcion = ex
                LogService.RegistrarError("ConexionBD.VerificarConexion", ex, $"Proveedor={prov}")
            Catch ex As OleDbException
                ultimaExcepcion = ex
                LogService.RegistrarError("ConexionBD.VerificarConexion", ex, $"Proveedor={prov}")
                Dim msgLower As String = ex.Message.ToLowerInvariant()
                If msgLower.Contains("no está registrado") OrElse msgLower.Contains("not registered") OrElse msgLower.Contains("provider cannot be found") Then
                    Continue For
                End If
                Exit For
            Catch ex As Exception
                ultimaExcepcion = ex
                LogService.RegistrarError("ConexionBD.VerificarConexion", ex, $"Proveedor={prov}")
                Exit For
            End Try
        Next

        res.Exitoso = False
        If ultimaExcepcion IsNot Nothing Then
            res.DetalleTecnico = ultimaExcepcion.Message
            ClasificarExcepcionConexion(ultimaExcepcion, res)
        Else
            res.TipoError = TipoErrorConexion.ErrorConexion
            res.MensajeAmigable = "No se pudo establecer conexión con la base de datos Access."
        End If
        Return res
    End Function

    Private Shared Sub ClasificarExcepcionConexion(ex As Exception, res As ResultadoConexion)
        Dim msg As String = If(ex.Message, String.Empty).ToLowerInvariant()

        If TypeOf ex Is UnauthorizedAccessException OrElse msg.Contains("permiso") OrElse msg.Contains("permission") OrElse msg.Contains("solo lectura") OrElse msg.Contains("read-only") Then
            res.TipoError = TipoErrorConexion.ErrorPermisos
            res.MensajeAmigable = "No tiene permisos suficientes para acceder o escribir en la base de datos."
            res.Recomendacion = "Verifique los permisos NTFS de la carpeta y asegúrese de que el archivo no sea de solo lectura."
        ElseIf TypeOf ex Is InvalidOperationException OrElse msg.Contains("no está registrado") OrElse msg.Contains("not registered") OrElse msg.Contains("provider cannot be found") Then
            res.TipoError = TipoErrorConexion.ProveedorNoInstalado
            res.MensajeAmigable = "El proveedor Microsoft Access Database Engine (ACE OLEDB) no está instalado o no coincide con la arquitectura x86 del sistema."
            res.Recomendacion = "Instale Microsoft Access Database Engine 2010/2016 Redistributable (32 bits / x86)."
        ElseIf msg.Contains("bloquead") OrElse msg.Contains("locked") OrElse msg.Contains("exclusivo") OrElse msg.Contains("already opened exclusively") OrElse msg.Contains("en uso") Then
            res.TipoError = TipoErrorConexion.BaseBloqueada
            res.MensajeAmigable = "La base de datos está bloqueada o abierta en modo exclusivo por otro usuario o aplicación."
            res.Recomendacion = "Cierre Microsoft Access (incluyendo vistas de diseño) y vuelva a intentar."
        ElseIf msg.Contains("no se pudo encontrar el archivo") OrElse msg.Contains("could not find file") Then
            res.TipoError = TipoErrorConexion.ArchivoInexistente
            res.MensajeAmigable = "No se encontró el archivo de base de datos especificado."
            res.Recomendacion = "Ubique manualmente el archivo BDUniversidad.accdb."
        ElseIf msg.Contains("ruta de acceso no válida") OrElse msg.Contains("not a valid path") Then
            res.TipoError = TipoErrorConexion.RutaInvalida
            res.MensajeAmigable = "La ruta configurada para la base de datos no es válida."
            res.Recomendacion = "Corrija la ruta en App.config o seleccione el archivo nuevamente."
        Else
            res.TipoError = TipoErrorConexion.ErrorConexion
            res.MensajeAmigable = "No se pudo conectar con la base de datos Access. Revise el registro técnico (logs/sistema.log) para más detalles."
            res.Recomendacion = "Ejecute 'Verificar conexión' desde el menú Ayuda para revisar el diagnóstico."
        End If
    End Sub

    Public Shared Function ProbarConexion() As Boolean
        Return VerificarConexion().Exitoso
    End Function

    Public Shared Function ObtenerMensajeAmigableError(ex As Exception, Optional mensajePorDefecto As String = "Ocurrió un error al operar con la base de datos.") As String
        If ex Is Nothing Then Return mensajePorDefecto
        Dim tmp As New ResultadoConexion()
        ClasificarExcepcionConexion(ex, tmp)
        If tmp.TipoError <> TipoErrorConexion.ErrorConexion Then
            Return tmp.MensajeAmigable
        End If
        Return mensajePorDefecto
    End Function

End Class
