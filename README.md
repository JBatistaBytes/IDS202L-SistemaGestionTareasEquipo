# Sistema de Gestión de Proyectos en Equipo (SyncTeam Project Hub)

Una aplicación interactiva de consola desarrollada en C# diseñada para administrar proyectos académicos, gestionar equipos de trabajo, rastrear tareas y calcular el progreso de forma automatizada. 

# Características Principales

- Roles de Usuario: Diferenciación completa de permisos entre Coordinadores (gestión total del proyecto y tareas) y Participantes (actualización de estados y carga de evidencias).
- Gestión de Equipos: Validación estricta que exige un mínimo de 5 integrantes (1 coordinador y 4 participantes) para iniciar un proyecto.
- Seguimiento de Tareas: Creación, asignación y cambio de estados (Pendiente, En Progreso, Completada, Retrasada).
- Evidencias y Comentarios: Capacidad de adjuntar comentarios y "archivos" simulados a tareas específicas validando tamaños (límite de 10MB).
- Automatización en Segundo Plano:
  - Recálculo automático del porcentaje de progreso del proyecto al modificar tareas.
  - Verificación automática de fechas de entrega, marcando tareas como *Retrasadas* si expiran.
- Historial y Notificaciones: Registro automático de actividades (Logs) y buzón de notificaciones interactivas para cada usuario.
- Persistencia de Datos (JSON): Todos los datos se serializan y guardan localmente en `datos.json` utilizando `Newtonsoft.Json`, manteniendo la integridad referencial de los objetos en memoria sin alterar las propiedades privadas de los modelos originales.

# Tecnologías y Arquitectura

- Lenguaje: C# (.NET Core)
- Persistencia: `Newtonsoft.Json` con un `PrivateFieldContractResolver` para serialización de campos privados.
- Arquitectura: 
  - Dominio (Clases/Enums): Contiene las reglas de negocio puras (`Proyecto`, `Tarea`, `Usuario`, etc.).
  - Interfaz (Program.cs): Actúa como el controlador de consola, orquestando menús, validaciones y acceso a la "base de datos" central (`AppData`).

# Estructura del Proyecto

```text
SistemaGestionTareasEquipo/
│
├── Class/                  # Modelos del Dominio (Usuario, Tarea, Proyecto, etc.)
├── Enums/                  # Enumeraciones de estado y tipos (RolUsuario, EstadoTarea, etc.)
├── Program.cs              # Lógica principal, menús interactivos y motor de persistencia
├── datos.json              # Base de datos local autogenerada
├── README.md               # Documentación
└── SistemaGestionTareasEquipo.csproj
```

# Instalación y Uso

1. Requisitos: Tener instalado el SDK de .NET.
2. Abrir la terminal en la raíz del proyecto.
3. Compilar y ejecutar:
   ```bash
   dotnet run
   ```
4. El sistema leerá automáticamente `datos.json` al iniciar. Cualquier registro nuevo, modificación de tarea, estado o progreso se guardará de forma persistente.

# Datos de Prueba Incluidos

El archivo `datos.json` ya se encuentra poblado con un proyecto, 5 usuarios, historial y tareas base. Puedes iniciar sesión y explorar el sistema con el siguiente usuario (Coordinador del *Equipo Alpha*):

- Correo: `1101234@est.intec.edu.do`
- Clave: `1234`

(Para probar la vista de participantes, puedes iniciar sesión con `1102345@est.intec.edu.do` u otros consecutivos hasta el `1105678`, usando la misma clave `1234`).
