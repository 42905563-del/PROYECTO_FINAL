Imports Guna.UI2.WinForms

Public Class FrmManualUsuario
    Inherits Form

    Private lstSecciones As ListBox
    Private rtbContenido As RichTextBox
    Private btnCerrar As Guna2Button
    Private ReadOnly secciones As New Dictionary(Of String, String)()

    Public Sub New()
        InicializarComponentes()
        CargarContenidoManual()
    End Sub

    Private Sub InicializarComponentes()
        Me.ClientSize = New Size(980, 680)
        Me.MinimumSize = New Size(860, 580)
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = ModuleEstilos.ColorFondoMuyClaro
        Me.Text = "Manual de Usuario - Sistema Académico"

        btnCerrar = New Guna2Button()
        Dim pnlEncabezado As Panel = ModuleEstilos.CrearPanelEncabezado("MANUAL DE USUARIO", "Guía rápida de operación, validaciones y solución de problemas", 980)
        Dim pnlInferior As Panel = ModuleEstilos.CrearPanelInferior(btnCerrar, 980)
        AddHandler btnCerrar.Click, Sub(s, e) Me.Close()

        Dim pnlCuerpo As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(16), .BackColor = ModuleEstilos.ColorFondoMuyClaro}

        lstSecciones = New ListBox With {
            .Dock = DockStyle.Left,
            .Width = 265,
            .Font = New Font("Segoe UI", 10.0F),
            .BackColor = Color.White,
            .ForeColor = ModuleEstilos.ColorTextoPrincipal,
            .BorderStyle = BorderStyle.FixedSingle,
            .ItemHeight = 28
        }
        AddHandler lstSecciones.SelectedIndexChanged, AddressOf lstSecciones_SelectedIndexChanged

        Dim pnlDetalle As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(12, 0, 0, 0)}
        rtbContenido = New RichTextBox With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .BackColor = Color.White,
            .ForeColor = ModuleEstilos.ColorTextoPrincipal,
            .Font = New Font("Segoe UI", 10.0F),
            .BorderStyle = BorderStyle.FixedSingle
        }
        pnlDetalle.Controls.Add(rtbContenido)

        pnlCuerpo.Controls.Add(pnlDetalle)
        pnlCuerpo.Controls.Add(lstSecciones)

        Me.Controls.Add(pnlCuerpo)
        Me.Controls.Add(pnlInferior)
        Me.Controls.Add(pnlEncabezado)
    End Sub

    Private Sub CargarContenidoManual()
        secciones("1. Inicio de sesión") =
            "INICIO DE SESIÓN (FormLogin)" & vbCrLf & vbCrLf &
            "• Ingrese su nombre de usuario y contraseña (ejemplo de prueba: admin / 12345)." & vbCrLf &
            "• Use el icono de ojo en el campo contraseña para mostrar u ocultar los caracteres." & vbCrLf &
            "• Botones: 'Ingresar' (o tecla Enter) y 'Salir'." & vbCrLf &
            "• Validaciones: no permite campos vacíos; verifica que el usuario exista y esté Activo." & vbCrLf &
            "• Seguridad: tras 5 intentos fallidos consecutivos, el acceso se bloquea temporalmente por 30 segundos." & vbCrLf &
            "• Las contraseñas heredadas se migran automáticamente a hash SHA-256 con salt."

        secciones("2. Roles y permisos") =
            "ROLES Y PERMISOS" & vbCrLf & vbCrLf &
            "• Administrador: acceso total a todos los módulos, mantenimientos, procesos, consultas, reportes y ayuda." & vbCrLf &
            "• Secretaría: acceso a Personas, Académico, Horarios, Matrícula, Pagos, Constancias, Asistencia de Personal, Consultas y Reportes (sin registro de notas ni asistencia docente)." & vbCrLf &
            "• Docente: acceso a Horarios propios, Asistencia Estudiantil, Registro de Calificaciones, Consultas y Reportes de sus cursos." & vbCrLf &
            "• Estudiante: acceso a Constancia de Matrícula personal y Consultas personales (sus datos, matrículas, pagos, notas, horarios y asistencia)."

        secciones("3. Registro de estudiantes") =
            "REGISTRO Y BÚSQUEDA DE ESTUDIANTES" & vbCrLf & vbCrLf &
            "• Acceda desde Personas -> Mantenimiento de personas -> pestaña 'Estudiantes'." & vbCrLf &
            "• Campos obligatorios: Código, DNI, Apellidos, Nombres, Carrera, Fecha de nacimiento (no futura) y Estado." & vbCrLf &
            "• Botones: Nuevo, Guardar, Modificar, Desactivar (eliminación lógica), Limpiar y Buscar." & vbCrLf &
            "• Validaciones: impide DNI duplicado, Código duplicado y correos con formato inválido."

        secciones("4. Mantenimientos académicos") =
            "MANTENIMIENTOS ACADÉMICOS Y PERSONAL DE APOYO" & vbCrLf & vbCrLf &
            "• Académico -> Carreras, Cursos, Periodos académicos y Aulas." & vbCrLf &
            "• Personas -> Usuarios, Estudiantes, Docentes y Personal de apoyo." & vbCrLf &
            "• Validaciones: duración, ciclos, créditos, horas y capacidad deben ser positivos; fechas de periodo coherentes." & vbCrLf &
            "• La desactivación cambia el campo Estado a 'Inactivo' (o 'Cerrado' en Periodos) conservando la integridad histórica."

        secciones("5. Matrícula") =
            "MATRÍCULA ACADÉMICA (FrmMatricula)" & vbCrLf & vbCrLf &
            "• Busque al estudiante por código, DNI o nombre (solo estudiantes Activos)." & vbCrLf &
            "• Seleccione el periodo académico (se bloquean periodos Cerrados o Finalizados)." & vbCrLf &
            "• Agregue o quite cursos disponibles de su carrera (impide cursos repetidos y matrícula duplicada en el mismo periodo)." & vbCrLf &
            "• Al presionar 'Guardar matrícula', cabecera y detalle se guardan dentro de una transacción con rollback automático ante errores."

        secciones("6. Pagos y saldos") =
            "PAGOS Y SALDOS (FrmPagos)" & vbCrLf & vbCrLf &
            "• Busque la matrícula por N° de matrícula, código, DNI o nombre del estudiante." & vbCrLf &
            "• El sistema muestra Total de matrícula, Total pagado y Saldo pendiente." & vbCrLf &
            "• Valida que el monto sea mayor que cero y no supere el saldo pendiente (evita saldos negativos)."

        secciones("7. Horarios") =
            "GESTIÓN DE HORARIOS (FrmHorarios)" & vbCrLf & vbCrLf &
            "• Seleccione Periodo, Carrera, Curso, Docente, Aula, Día, Hora inicio y Hora fin." & vbCrLf &
            "• Valida que la hora final sea posterior a la inicial y detecta cruces de docente, aula o curso." & vbCrLf &
            "• La grilla muestra los horarios ordenados por día de la semana y hora de inicio."

        secciones("8. Asistencia estudiantil") =
            "ASISTENCIA ESTUDIANTIL (FrmAsistencia)" & vbCrLf & vbCrLf &
            "• Tabla oficial: AsistenciaEstudiantil." & vbCrLf &
            "• Seleccione Periodo, Curso, Docente, Estudiante, Fecha y Estado (Presente, Tardanza, Falta, Justificado)." & vbCrLf &
            "• Evita duplicar registros para el mismo estudiante, curso, periodo y fecha."

        secciones("9. Calificaciones") =
            "REGISTRO DE CALIFICACIONES (FrmNotas)" & vbCrLf & vbCrLf &
            "• Nota permitida entre 0 y 20. No permite duplicar el mismo tipo de evaluación por estudiante y curso." & vbCrLf &
            "• Valida que la suma de porcentajes no supere el 100% y advierte mientras falte porcentaje." & vbCrLf &
            "• Calcula el promedio ponderado y actualiza NotaFinal y EstadoCurso (Aprobado, Desaprobado, Pendiente o Retirado)."

        secciones("10. Consultas y filtros") =
            "CONSULTAS GENERALES Y FILTROS (FrmConsultas)" & vbCrLf & vbCrLf &
            "• Seleccione el tipo de consulta y escriba un criterio de búsqueda." & vbCrLf &
            "• Los usuarios con rol Estudiante o Docente visualizan únicamente la información autorizada."

        secciones("11. Reportes y Exportación PDF") =
            "MÓDULO MULTIREPORTE Y EXPORTACIÓN PDF (FrmReportes)" & vbCrLf & vbCrLf &
            "• Tipos disponibles: Estudiantes (Resumen y Detalle completo), Matrículas, Pagos, Asistencia, Calificaciones, Horarios y Asistencia de personal de apoyo." & vbCrLf &
            "• Los filtros se adaptan dinámicamente según el tipo seleccionado." & vbCrLf &
            "• El botón 'Exportar a PDF' genera un documento institucional con QuestPDF usando exactamente los filtros aplicados."

        secciones("12. Impresión de constancias") =
            "IMPRESIÓN DIRECTA DE CONSTANCIAS (FrmConstanciaMatricula)" & vbCrLf & vbCrLf &
            "• Busque por código o DNI y seleccione el periodo." & vbCrLf &
            "• Puede elegir el tipo de constancia, usar 'Vista previa', 'Imprimir' directamente o 'Exportar PDF'."

        secciones("13. Personal de apoyo") =
            "ASISTENCIA DE PERSONAL DE APOYO (FrmAsistenciaPersonal)" & vbCrLf & vbCrLf &
            "• Módulo independiente para registrar entradas, salidas, estado y observaciones." & vbCrLf &
            "• Conserva intactos todos los registros históricos de fechas y horas."

        secciones("14. Solución de problemas de conexión") =
            "SOLUCIÓN DE PROBLEMAS DE CONEXIÓN" & vbCrLf & vbCrLf &
            "• Use Ayuda -> Verificar conexión para diagnosticar la ruta de BDUniversidad.accdb y el proveedor ACE OLEDB." & vbCrLf &
            "• Si el archivo no se encuentra, use 'Cambiar archivo .accdb' para ubicarlo manualmente." & vbCrLf &
            "• Si aparece 'Base bloqueada', cierre Microsoft Access (.laccdb) y vuelva a intentar." & vbCrLf &
            "• Si falta el proveedor ACE, instale Microsoft Access Database Engine (x86)."

        lstSecciones.Items.Clear()
        For Each k As String In secciones.Keys
            lstSecciones.Items.Add(k)
        Next
        If lstSecciones.Items.Count > 0 Then lstSecciones.SelectedIndex = 0
    End Sub

    Private Sub lstSecciones_SelectedIndexChanged(sender As Object, e As EventArgs)
        If lstSecciones.SelectedItem Is Nothing Then Return
        Dim clave As String = lstSecciones.SelectedItem.ToString()
        If secciones.ContainsKey(clave) Then
            rtbContenido.Text = secciones(clave)
        End If
    End Sub

End Class
