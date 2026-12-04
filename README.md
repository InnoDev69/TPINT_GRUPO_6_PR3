# TPINT_GRUPO_6_PR3 - Clínica San Rafael

Trabajo Práctico Integrador - Programación III (UTN FRGP).
Sistema de gestión de una clínica médica en ASP.NET Web Forms (.NET Framework 4.7.2), en tres capas.

## Estructura

| Carpeta | Contenido |
|---|---|
| `Entidades/` | Clases del modelo (Paciente, Médico, Turno, Usuario...) |
| `Datos/` | Acceso a SQL Server |
| `Negocio/` | Reglas de negocio y validaciones |
| `Vistas/` | Proyecto web: páginas `.aspx`, `Site.Master`, `Estilos/estilos.css` |
| `BaseDatos/` | Script SQL de creación de la base y datos de prueba |
| `Documentacion/` | DER, Word de entrega, capturas, enunciado y lineamientos de estilo |

## Requisitos

- Visual Studio con la carga de trabajo "Desarrollo de ASP.NET y web"
- .NET Framework 4.7.2 (targeting pack)
- SQL Server Express / LocalDB o SQL Server 2019+

## Puesta en marcha

1. Abrir `BaseDatos/ClinicaDB.sql` en SSMS y ejecutarlo completo. El script borra y vuelve a crear
   la base `ClinicaDB`, con datos de prueba (más de 15 registros por tabla).
2. Revisar la cadena de conexión `ClinicaDB` en `Vistas/Web.config` (sección `<connectionStrings>`).
   Por defecto apunta a `localhost\sqlexpress` con autenticación de Windows. Si tu instancia es otra
   (por ejemplo `(localdb)\MSSQLLocalDB` o `.`), se cambia solo ahí, sin tocar el código.
3. Abrir `TPINT_GRUPO_6_PR3.slnx` con Visual Studio. Los paquetes NuGet se restauran solos.
4. Establecer `Vistas` como proyecto de inicio y `Login.aspx` como página de inicio.
5. F5.

### Solución de problemas

**"A project with an Output Type of Class Library cannot be started directly"**
No es un error de compilación: aparece al presionar F5 cuando el proyecto de inicio es una biblioteca
(`Datos`, `Entidades` o `Negocio`). En el Explorador de soluciones, clic derecho en `Vistas` →
*Establecer como proyecto de inicio*, y volver a presionar F5. Si el error persiste con `Vistas`
seleccionado, falta la carga de trabajo *Desarrollo de ASP.NET y web* de Visual Studio.

**Acentos rotos ("ClÃnica", "MÃ©dicos")**
Los archivos web están guardados como UTF-8 con BOM y `Web.config` fuerza
`fileEncoding`/`responseEncoding` en UTF-8. Si se agrega un archivo nuevo, guardarlo como
*UTF-8 con firma* desde Visual Studio.

## Estado

- [x] Estructura de 4 proyectos en tres capas (Entidades, Datos, Negocio, Vistas)
- [x] Login contra la base (clave guardada con hash SHA-256) y acceso por rol
- [x] ABML de pacientes contra la base (baja lógica, búsqueda, filtros y paginación)
- [x] ABML de médicos contra la base, con usuario, clave y horarios de atención
- [x] Asignación de turnos contra la base (un médico no repite día y horario)
- [x] Informes con datos procesados (presentes/ausentes, porcentajes y detalle)
- [x] Vista del médico: sus turnos con búsqueda y filtros, carga de presente/ausente y observación
- [x] Reactivación: si se da de alta un paciente o médico con el DNI de uno dado de baja, se reactiva
      con los datos nuevos en lugar de rechazarlo por DNI repetido (el médico conserva su legajo)

### Usuarios de prueba

Cargados por el script SQL (las claves se guardan con hash, no en texto plano):

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `admin123` | Administrador |
| `lfernandez` | `medico123` | Médico |
| `cmartinez`, `aperez`, `nrodriguez`, ... | `medico123` | Médicos (hay un usuario por médico, ver el script) |

### Reglas a tener en cuenta

- Las bajas son lógicas (`EstadoRegistro = 0`): nada se borra de las tablas principales.
- No puede haber dos personas con el mismo DNI, ni dos médicos con el mismo legajo o usuario.
- Cada turno dura una hora y un médico no puede tener dos turnos el mismo día y horario.
- Dar de baja a un médico también desactiva su usuario, para que no pueda iniciar sesión.

## Trabajo en equipo

- Una rama por funcionalidad: `git switch -c feature/abml-pacientes`.
- `Vistas.csproj` lista cada archivo: si hay conflicto al fusionar, conservar las líneas de ambas ramas.
- El Word (`Documentacion/TPI_progra3.docx`) lo edita una sola persona a la vez.
- No subir `bin/`, `obj/`, `packages/` ni zips (ya están en `.gitignore`).
