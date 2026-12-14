# Manual de Instalación — Sistema de Gestión Académica

## 1. Requisitos del Sistema
- **Sistema Operativo:** Windows 10 o Windows 11 (x64).
- **IDE / SDK:** Visual Studio 2022/2026 con carga de trabajo de escritorio .NET (Visual Basic .NET Windows Forms) o .NET 10 SDK (`net10.0-windows`).
- **Base de datos:** Microsoft Access (`.accdb`).
- **Proveedor OLE DB:** `Microsoft.ACE.OLEDB.12.0` (Microsoft Access Database Engine 2010/2016 Redistributable).

## 2. Instalación del Proveedor Microsoft Access Database Engine (ACE 12.0)
Si al probar la conexión aparece un error indicando que el proveedor `Microsoft.ACE.OLEDB.12.0` no está registrado:
1. Verifique la arquitectura del proyecto en Visual Studio (**x64** o **x86 / AnyCPU**).
2. Descargue **Microsoft Access Database Engine 2016 Redistributable** desde el sitio oficial de Microsoft:
   - `AccessDatabaseEngine_X64.exe` para proyectos de 64 bits (recomendado en `.NET 10`).
   - `AccessDatabaseEngine.exe` para proyectos de 32 bits (x86).
3. Ejecute el instalador (si ya tiene Office de otra arquitectura instalado, puede ejecutarlo desde consola con `/quiet`).

## 3. Configuración de la Ruta de la Base de Datos
La conexión está centralizada en [`ModuleConexion.vb`](file:///C:/PROYECTO_FINAL/PROYECTO_FINAL/SistemaUniversitario/SistemaUniversitario/ModuleConexion.vb).
El sistema busca automáticamente `BDUniversidad.accdb` en el siguiente orden:
1. `C:\PROYECTO_FINAL\BDUniversidad.accdb`
2. `C:\Users\Usuario\OneDrive\Desktop\PROYECTO_FINAL\BDUniversidad.accdb`
3. Junto al ejecutable (`bin\Debug\net10.0-windows\BDUniversidad.accdb`).

Para usar una carpeta compartida en red local, modifique `rutaPrincipal` en `ModuleConexion.vb`, por ejemplo:
```vb
Dim rutaPrincipal As String = "\\SERVIDOR\GestionAcademica\BDUniversidad.accdb"
```

## 4. Compilación y Ejecución
1. Abra `SistemaUniversitario.slnx` en Visual Studio (o ejecute `dotnet build` en la carpeta del proyecto).
2. Presione **F5** (Iniciar depuración).
3. En **Ayuda -> Verificar conexión** dentro del menú principal podrá comprobar el estado de `BDUniversidad.accdb`.

## 5. Credenciales de Prueba
| Usuario | Contraseña | Rol | Estado |
| :--- | :--- | :--- | :--- |
| `admin` | `12345` | Administrador | Activo |
| `secretaria` | `12345` | Secretaría | Activo |
| `docente1` | `12345` | Docente | Activo |
| `estudiante1` | `12345` | Estudiante | Activo |
