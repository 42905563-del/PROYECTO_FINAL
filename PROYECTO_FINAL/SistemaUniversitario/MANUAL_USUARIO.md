# Manual de Usuario — Sistema de Gestión Académica

## 1. Inicio de Sesión y Pantalla Principal
1. Al iniciar la aplicación se muestra la pantalla de carga (**Form1 / Splash**) durante ~2.5 segundos.
2. En **Iniciar sesión (`FormLogin`)**, ingrese su usuario y contraseña (puede usar el icono de ojo para mostrar/ocultar la clave).
3. Al ingresar, **FormPrincipal** muestra:
   - Barra de menú superior con acceso a todos los módulos según su rol.
   - 6 tarjetas de indicadores en tiempo real (Estudiantes activos, Matrículas del periodo, Pagos pendientes, Cursos activos, Asistencia promedio y Promedio académico).
   - Accesos rápidos (`Guna2TileButton`) y barra de estado inferior con usuario, rol y fecha.

## 2. Permisos por Rol
- **Administrador:** Acceso total a todos los módulos.
- **Secretaría:** Personas, Académico, Horarios, Matrícula, Pagos, Constancias, Consultas y Reportes.
- **Docente:** Horarios, Asistencia, Calificaciones, Consultas y Reportes.
- **Estudiante:** Consultas autorizadas (sus datos, matrículas, pagos, horarios, asistencia y calificaciones).

## 3. Módulos del Sistema
- **Mantenimiento de Personas (`FormMantenimientoPersonas`):** Pestañas *Usuarios*, *Estudiantes* y *Docentes* con operaciones Nuevo, Guardar, Modificar, Eliminar, Limpiar y Buscar.
- **Mantenimiento Académico (`FrmMantenimientoAcademico`):** Pestañas *Carreras*, *Cursos*, *Periodos* y *Aulas* con validaciones de códigos duplicados y rangos de fechas.
- **Gestión de Horarios (`FrmHorarios`):** Programación por periodo, carrera, curso, docente, aula, día y horario, con detección automática de cruces de docente, aula y curso.
- **Matrícula Académica (`FrmMatricula`):** Búsqueda de estudiante por código o DNI, selección de cursos disponibles, cálculo automático de créditos y total a pagar, y guardado transaccional.
- **Pagos (`FrmPagos`):** Registro de pagos por código de matrícula, cálculo de saldo pendiente e historial de pagos.
- **Constancia de Matrícula (`FrmConstanciaMatricula`):** Búsqueda por código/DNI y periodo, vista previa, impresión y exportación a PDF.
- **Control de Asistencia (`FrmAsistencia`):** Registro diario por periodo, curso y fecha (Presente, Ausente, Tardanza, Justificado).
- **Registro de Calificaciones (`FrmNotas`):** Registro de evaluaciones (0 a 20), cálculo de promedio ponderado y actualización automática de `DetalleMatricula`.
- **Consultas (`FrmConsultas`) y Reportes (`FrmReportes`):** Búsqueda, filtrado, impresión y exportación a PDF.

## 4. Estructura de Base de Datos (`BDUniversidad.accdb`)
Tablas principales: `Usuarios`, `Estudiantes`, `Docentes`, `Carreras`, `Cursos`, `Periodos`, `Aulas`, `Horarios`, `Matriculas`, `DetalleMatricula`, `Pagos`, `Asistencias` y `Notas`.
