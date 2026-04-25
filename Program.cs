using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SistemaGestionTareasEquipo.Enums;
using SistemaGestionTareasEquipo.Class;

namespace SistemaGestionTareasEquipo
{
    class Program
    {
        public class PrivateFieldContractResolver : DefaultContractResolver
        {
            protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
            {
                var props = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                                .Select(f => {
                                    var prop = base.CreateProperty(f, memberSerialization);
                                    prop.Writable = true;
                                    prop.Readable = true;
                                    return prop;
                                })
                                .ToList();
                return props;
            }
        }

        public class AppData
        {
            public List<Usuario> Usuarios = new List<Usuario>();
            public List<Equipo> Equipos = new List<Equipo>();
            public List<EquipoXUsuario> Integrantes = new List<EquipoXUsuario>();
            public List<Proyecto> Proyectos = new List<Proyecto>();
            public List<Tarea> Tareas = new List<Tarea>();
            public List<Comentario> Comentarios = new List<Comentario>();
            public List<Archivo> Archivos = new List<Archivo>();
            public List<Notificacion> Notificaciones = new List<Notificacion>();
            public List<HistorialActividad> Historial = new List<HistorialActividad>();
            public List<Sesion> Sesiones = new List<Sesion>();
        }

        static AppData db = new AppData();
        static string dataFilePath = "datos.json";
        static Usuario usuarioActual = null;
        static Sesion sesionActual = null;
        static Proyecto proyectoActual = null;
        static RolUsuario? rolActual = null;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CargarDatos();

            bool salir = false;
            while (!salir)
            {
                VerificarTareasRetrasadas();
                RecalcularProgresos();

                Console.Clear();
                Console.WriteLine("       SyncTeam Project Hub");
                
                
                if (usuarioActual == null)
                {
                    Console.WriteLine("1. Registro de usuario");
                    Console.WriteLine("2. Inicio de sesión");
                    Console.WriteLine("3. Salir del sistema");
                    Console.Write("Seleccione una opción: ");
                    string op = Console.ReadLine();
                    switch (op)
                    {
                        case "1": RegistrarUsuario(); break;
                        case "2": IniciarSesion(); break;
                        case "3": salir = true; break;
                        default: Pause("Opción no válida."); break;
                    }
                }
                else if (proyectoActual == null)
                {
                    MenuPrincipalLogueado();
                }
                else
                {
                    if (rolActual == RolUsuario.Coordinador)
                        MenuCoordinador();
                    else
                        MenuParticipante();
                }
            }

            GuardarDatos();
        }

        static void Pause(string msg)
        {
            Console.WriteLine("\n" + msg);
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        static string GenerarId(string prefijo) => prefijo + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

        
        static void CargarDatos()
        {
            if (File.Exists(dataFilePath))
            {
                try
                {
                    string json = File.ReadAllText(dataFilePath);
                    var settings = new JsonSerializerSettings
                    {
                        ContractResolver = new PrivateFieldContractResolver(),
                        PreserveReferencesHandling = PreserveReferencesHandling.Objects,
                        TypeNameHandling = TypeNameHandling.Auto
                    };
                    db = JsonConvert.DeserializeObject<AppData>(json, settings) ?? new AppData();
                }
                catch { db = new AppData(); }
            }
        }

        static void GuardarDatos()
        {
            try
            {
                var settings = new JsonSerializerSettings
                {
                    ContractResolver = new PrivateFieldContractResolver(),
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects,
                    Formatting = Formatting.Indented,
                    TypeNameHandling = TypeNameHandling.Auto
                };
                string json = JsonConvert.SerializeObject(db, settings);
                File.WriteAllText(dataFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al guardar datos: " + ex.Message);
            }
        }
        
        static void VerificarTareasRetrasadas()
        {
            foreach (var tarea in db.Tareas)
            {
                if (tarea.GetEstadoTarea() != EstadoTarea.Completada && 
                    tarea.GetEstadoTarea() != EstadoTarea.Retrasada && 
                    tarea.EstaVencida(DateTime.Now))
                {
                    tarea.MarcarComoRetrasada();
                    RegistrarActividad("Tarea marcada como retrasada automáticamente.", "La fecha de entrega ha expirado.", "Sistema", TipoActividad.EstadoTareaActualizado, null, tarea.GetProyecto());
                    GenerarNotificacion(tarea.GetResponsable(), tarea.GetProyecto(), $"Su tarea '{tarea.GetTitulo()}' se ha marcado como retrasada.", TipoNotificacion.TareaVencida, tarea);
                    GenerarNotificacionAlCoordinador(tarea.GetProyecto(), $"La tarea '{tarea.GetTitulo()}' de {tarea.GetResponsable().GetNombre()} se ha retrasado.", TipoNotificacion.TareaVencida, tarea);
                }
                else if (tarea.GetEstadoTarea() == EstadoTarea.Pendiente || tarea.GetEstadoTarea() == EstadoTarea.EnProgreso)
                {
                    if (tarea.EstaProximaAVencer(DateTime.Now))
                    {
                        GenerarNotificacion(tarea.GetResponsable(), tarea.GetProyecto(), $"Su tarea '{tarea.GetTitulo()}' está próxima a vencer.", TipoNotificacion.TareaProximaAVencer, tarea);
                    }
                }
            }
        }

        static void RecalcularProgresos()
        {
            foreach (var proyecto in db.Proyectos)
            {
                var tareasDelProyecto = db.Tareas.Where(t => t.GetProyecto() == proyecto).ToList();
                double progresoAnterior = proyecto.GetPorcentajeProgreso();
                proyecto.ActualizarPorcentajeProgreso(tareasDelProyecto);
                
                if (Math.Abs(progresoAnterior - proyecto.GetPorcentajeProgreso()) > 0.1)
                {
                    RegistrarActividad("Progreso recalculado", $"Nuevo progreso: {proyecto.GetPorcentajeProgreso():F1}%", "Sistema", TipoActividad.ProgresoCalculado, null, proyecto);
                }
            }
        }

        static void RegistrarActividad(string titulo, string descripcion, string modulo, TipoActividad tipo, Usuario usuario, Proyecto proyecto)
        {
            var hist = new HistorialActividad();
            hist.RegistrarActividad(titulo, descripcion, modulo, tipo, usuario ?? new Usuario(), proyecto);
            db.Historial.Add(hist);
        }

        static void GenerarNotificacion(Usuario destinatario, Proyecto proyecto, string mensaje, TipoNotificacion tipo, Tarea tareaRelacionada)
        {
            if (destinatario == null || destinatario.GetIdUsuario() == string.Empty) return;
            var notif = new Notificacion(GenerarId("NOT"), mensaje, DateTime.Now, false, tipo, destinatario, tareaRelacionada ?? new Tarea());
            db.Notificaciones.Add(notif);
        }

        static void GenerarNotificacionAlCoordinador(Proyecto proyecto, string mensaje, TipoNotificacion tipo, Tarea tareaRelacionada)
        {
            var coordIntegrante = db.Integrantes.FirstOrDefault(i => i.GetEquipo() == proyecto.GetEquipo() && i.GetRolUsuario() == RolUsuario.Coordinador);
            if (coordIntegrante != null)
            {
                GenerarNotificacion(coordIntegrante.GetUsuario(), proyecto, mensaje, tipo, tareaRelacionada);
            }
        }
        
        static void RegistrarUsuario()
        {
            Console.Clear();
            Console.WriteLine("--- Registro de Usuario ---");
            Console.Write("Nombre: "); string nombre = Console.ReadLine();
            Console.Write("Apellido: "); string apellido = Console.ReadLine();
            Console.Write("Correo: "); string correo = Console.ReadLine();
            Console.Write("Contraseña: "); string clave = Console.ReadLine();

            if (db.Usuarios.Any(u => u.GetCorreo().Equals(correo, StringComparison.OrdinalIgnoreCase)))
            {
                Pause("El correo ya está registrado.");
                return;
            }

            var u = new Usuario();
            u.SetIdUsuario(GenerarId("U"));
            u.RegistrarUsuario(nombre, apellido, correo, clave);
            db.Usuarios.Add(u);
            Pause("Usuario registrado exitosamente.");
            GuardarDatos();
        }

        static void IniciarSesion()
        {
            Console.Clear();
            Console.WriteLine("Inicio de Sesión");
            Console.Write("Correo: "); string correo = Console.ReadLine();
            Console.Write("Contraseña: "); string clave = Console.ReadLine();

            var u = db.Usuarios.FirstOrDefault(x => x.ValidarCredenciales(correo, clave));
            if (u != null)
            {
                if (!u.GetActivo())
                {
                    Pause("El usuario está inactivo.");
                    return;
                }
                sesionActual = u.IniciarSesion(correo, clave);
                db.Sesiones.Add(sesionActual);
                usuarioActual = u;
                Pause($"Bienvenido, {u.GetNombre()} {u.GetApellido()}.");
            }
            else
            {
                Pause("Credenciales incorrectas.");
            }
        }

        static void CerrarSesion()
        {
            if (usuarioActual != null && sesionActual != null)
            {
                usuarioActual.CerrarSesion(sesionActual);
                usuarioActual = null;
                sesionActual = null;
                proyectoActual = null;
                rolActual = null;
                Pause("Sesión cerrada exitosamente.");
            }
        }
        

        
        static void MenuPrincipalLogueado()
        {
            Console.Clear();
            Console.WriteLine($"=== Menú Principal - {usuarioActual.GetNombre()} ===");
            Console.WriteLine("1. Crear nuevo Proyecto");
            Console.WriteLine("2. Mis Proyectos (Entrar)");
            Console.WriteLine("3. Mis Notificaciones");
            Console.WriteLine("4. Cerrar Sesión");
            Console.Write("Seleccione: ");
            string op = Console.ReadLine();

            switch (op)
            {
                case "1": CrearProyecto(); break;
                case "2": EntrarProyecto(); break;
                case "3": VerNotificacionesGenerales(); break;
                case "4": CerrarSesion(); break;
            }
        }

        static void CrearProyecto()
        {
            Console.Clear();
            Console.WriteLine("Crear Proyecto");
            Console.Write("Nombre del Proyecto: "); string nProy = Console.ReadLine();
            Console.Write("Descripción: "); string dProy = Console.ReadLine();
            
            Console.Write("Nombre del Equipo: "); string nEquipo = Console.ReadLine();

            // Mínimo 5 integrantes
            var usuariosDisponibles = db.Usuarios.Where(u => u != usuarioActual && u.GetActivo()).ToList();
            if (usuariosDisponibles.Count < 4)
            {
                Pause("No hay suficientes usuarios registrados en el sistema para cumplir el mínimo de 5 integrantes (usted + 4).");
                return;
            }

            List<Usuario> seleccionados = new List<Usuario>();
            Console.WriteLine("\nDebe seleccionar al menos 4 usuarios adicionales para cumplir el mínimo de 5 integrantes.");
            while (seleccionados.Count < 4)
            {
                Console.WriteLine("\nUsuarios disponibles:");
                for (int i = 0; i < usuariosDisponibles.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {usuariosDisponibles[i].GetNombre()} {usuariosDisponibles[i].GetApellido()} ({usuariosDisponibles[i].GetCorreo()})");
                }
                Console.Write($"Seleccione usuario para agregar ({seleccionados.Count}/4 mínimo) [número]: ");
                if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= usuariosDisponibles.Count)
                {
                    var selec = usuariosDisponibles[idx - 1];
                    seleccionados.Add(selec);
                    usuariosDisponibles.RemoveAt(idx - 1);
                    Console.WriteLine($"Agregado: {selec.GetNombre()}");
                }
            }

            var equipo = new Equipo(GenerarId("EQ"), nEquipo, 1 + seleccionados.Count);
            db.Equipos.Add(equipo);

            var proy = new Proyecto();
            proy.RegistrarProyecto(nProy, dProy, equipo);
            db.Proyectos.Add(proy);

            // Agregar a la base de datos de Integrantes
            var intCoord = new EquipoXUsuario(GenerarId("EXU"), DateTime.Now, RolUsuario.Coordinador, true, equipo, usuarioActual);
            db.Integrantes.Add(intCoord);

            foreach (var us in seleccionados)
            {
                db.Integrantes.Add(new EquipoXUsuario(GenerarId("EXU"), DateTime.Now, RolUsuario.Participante, true, equipo, us));
            }

            RegistrarActividad("Proyecto creado", $"Se creó el proyecto {nProy} y el equipo {nEquipo} con {seleccionados.Count + 1} miembros.", "Proyecto", TipoActividad.ProyectoCreado, usuarioActual, proy);
            
            // Generar notificaciones
            GenerarNotificacionAlCoordinador(proy, $"El proyecto '{proy.GetNombre()}' se ha creado exitosamente.", TipoNotificacion.CambioEstado, null);
            foreach (var us in seleccionados)
            {
                GenerarNotificacion(us, proy, $"Has sido agregado al proyecto '{proy.GetNombre()}' como Participante.", TipoNotificacion.CambioEstado, null);
            }

            GuardarDatos();
            Pause("Proyecto y Equipo creados exitosamente.");
        }

        static void EntrarProyecto()
        {
            Console.Clear();
            Console.WriteLine("--- Mis Proyectos");
            var misIntegraciones = db.Integrantes.Where(i => i.GetUsuario() == usuarioActual && i.GetActivo()).ToList();
            if (!misIntegraciones.Any())
            {
                Pause("No perteneces a ningún proyecto.");
                return;
            }

            for (int i = 0; i < misIntegraciones.Count; i++)
            {
                var integracion = misIntegraciones[i];
                var proy = db.Proyectos.FirstOrDefault(p => p.GetEquipo() == integracion.GetEquipo());
                if (proy != null)
                {
                    Console.WriteLine($"{i + 1}. {proy.GetNombre()} - Rol: {integracion.GetRolUsuario()}");
                }
            }

            Console.Write("Seleccione el proyecto para entrar (0 para cancelar): ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= misIntegraciones.Count)
            {
                var integracion = misIntegraciones[idx - 1];
                proyectoActual = db.Proyectos.FirstOrDefault(p => p.GetEquipo() == integracion.GetEquipo());
                rolActual = integracion.GetRolUsuario();
                Pause($"Ha entrado al proyecto '{proyectoActual?.GetNombre()}' como {rolActual}.");
            }
        }

        static void VerNotificacionesGenerales()
        {
            Console.Clear();
            Console.WriteLine("--- Mis Notificaciones ---");
            var misNotif = db.Notificaciones.Where(n => n.GetUsuario() == usuarioActual).OrderByDescending(n => n.GetFechaGeneracion()).ToList();
            if (!misNotif.Any())
            {
                Console.WriteLine("No hay notificaciones.");
            }
            else
            {
                foreach (var n in misNotif)
                {
                    string estado = n.GetLeida() ? "[Leída]" : "[Nueva]";
                    Console.WriteLine($"{estado} {n.GetFechaGeneracion():dd/MM/yyyy HH:mm} - {n.GetMensaje()}");
                    n.MarcarComoLeida();
                }
            }
            GuardarDatos();
            Pause("");
        }
        
        static void MenuCoordinador()
        {
            Console.Clear();
            Console.WriteLine($"=== Menú Coordinador | Proyecto: {proyectoActual.GetNombre()} ===");
            Console.WriteLine("1. Gestionar Equipo (Agregar/Quitar integrantes)");
            Console.WriteLine("2. Crear Tarea");
            Console.WriteLine("3. Asignar Tarea");
            Console.WriteLine("4. Ver Detalle del Proyecto");
            Console.WriteLine("5. Ver Progreso General");
            Console.WriteLine("6. Ver Historial de Actividades");
            Console.WriteLine("7. Ver Notificaciones");
            Console.WriteLine("8. Cargar Archivo al Proyecto");
            Console.WriteLine("9. Eliminar Archivo");
            Console.WriteLine("10. Actualizar Estado de Tarea");
            Console.WriteLine("11. Salir del Proyecto");
            Console.Write("Seleccione: ");
            string op = Console.ReadLine();

            switch (op)
            {
                case "1": GestionarEquipo(); break;
                case "2": CrearTarea(); break;
                case "3": AsignarTarea(); break;
                case "4": VerDetalleProyecto(); break;
                case "5": VerProgresoProyecto(); break;
                case "6": VerHistorialProyecto(); break;
                case "7": VerNotificacionesGenerales(); break;
                case "8": CargarArchivo(null); break; // null = al proyecto
                case "9": EliminarArchivo(); break;
                case "10": ActualizarEstadoTareaCoord(); break;
                case "11": proyectoActual = null; rolActual = null; break;
            }
        }

        static void GestionarEquipo()
        {
            Console.Clear();
            Console.WriteLine("--- Gestionar Equipo");
            var miembrosActuales = db.Integrantes.Where(i => i.GetEquipo() == proyectoActual.GetEquipo() && i.GetActivo()).ToList();
            Console.WriteLine($"Integrantes actuales ({miembrosActuales.Count}):");
            foreach (var m in miembrosActuales)
            {
                Console.WriteLine($"- {m.GetUsuario().GetNombre()} {m.GetUsuario().GetApellido()} | Rol: {m.GetRolUsuario()}");
            }

            Console.WriteLine("\nOpciones:");
            Console.WriteLine("1. Agregar Integrante");
            Console.WriteLine("2. Remover Integrante");
            Console.WriteLine("3. Volver");
            Console.Write("Seleccione: ");
            string op = Console.ReadLine();

            if (op == "1")
            {
                var usuariosFuera = db.Usuarios.Where(u => u.GetActivo() && !miembrosActuales.Any(m => m.GetUsuario() == u)).ToList();
                if (!usuariosFuera.Any()) { Pause("No hay más usuarios disponibles para agregar."); return; }
                
                for (int i = 0; i < usuariosFuera.Count; i++)
                    Console.WriteLine($"{i + 1}. {usuariosFuera[i].GetNombre()} {usuariosFuera[i].GetApellido()}");
                
                Console.Write("Seleccione usuario para agregar: ");
                if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= usuariosFuera.Count)
                {
                    var u = usuariosFuera[idx - 1];
                    Console.Write("¿Asignar como Coordinador? (s/n): ");
                    RolUsuario rol = Console.ReadLine().ToLower() == "s" ? RolUsuario.Coordinador : RolUsuario.Participante;
                    db.Integrantes.Add(new EquipoXUsuario(GenerarId("EXU"), DateTime.Now, rol, true, proyectoActual.GetEquipo(), u));
                    RegistrarActividad("Integrante agregado", $"Se agregó a {u.GetNombre()} como {rol}.", "Equipo", TipoActividad.IntegranteAgregado, usuarioActual, proyectoActual);
                    GenerarNotificacion(u, proyectoActual, $"Has sido agregado al proyecto '{proyectoActual.GetNombre()}' como {rol}.", TipoNotificacion.CambioEstado, null);
                    GuardarDatos();
                    Pause("Integrante agregado exitosamente.");
                }
            }
            else if (op == "2")
            {
                if (miembrosActuales.Count <= 5)
                {
                    Pause("Error: No se puede dejar el equipo con menos de 5 integrantes obligatorios.");
                    return;
                }
                Console.WriteLine("Seleccione el integrante a remover (excepto usted mismo):");
                var removibles = miembrosActuales.Where(m => m.GetUsuario() != usuarioActual).ToList();
                for (int i = 0; i < removibles.Count; i++)
                    Console.WriteLine($"{i + 1}. {removibles[i].GetUsuario().GetNombre()} - {removibles[i].GetRolUsuario()}");

                Console.Write("Seleccione integrante a remover: ");
                if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= removibles.Count)
                {
                    var rem = removibles[idx - 1];
                    rem.SetActivo(false); // Eliminación lógica
                    RegistrarActividad("Integrante removido", $"Se removió a {rem.GetUsuario().GetNombre()}.", "Equipo", TipoActividad.IntegranteAgregado, usuarioActual, proyectoActual);
                    GuardarDatos();
                    Pause("Integrante removido.");
                }
            }
        }

        static void CrearTarea()
        {
            Console.Clear();
            Console.WriteLine("--- Crear Tarea");
            Console.Write("Título: "); string t = Console.ReadLine();
            Console.Write("Descripción: "); string d = Console.ReadLine();
            Console.Write("Días para entrega: ");
            if (int.TryParse(Console.ReadLine(), out int dias))
            {
                var tarea = new Tarea();
                tarea.CrearTarea(t, d, DateTime.Now.AddDays(dias), proyectoActual);
                db.Tareas.Add(tarea);
                RegistrarActividad("Tarea creada", $"Se creó la tarea '{t}'.", "Tarea", TipoActividad.TareaCreada, usuarioActual, proyectoActual);
                GenerarNotificacionAlCoordinador(proyectoActual, $"Has creado la tarea '{t}'.", TipoNotificacion.TareaAsignada, tarea);
                GuardarDatos();
                Pause("Tarea creada. Recuerde asignarla a un participante.");
            }
            else { Pause("Entrada inválida."); }
        }

        static void AsignarTarea()
        {
            Console.Clear();
            Console.WriteLine("--- Asignar Tarea");
            var tareasSinAsignar = db.Tareas.Where(t => t.GetProyecto() == proyectoActual && t.GetResponsable().GetIdUsuario() == string.Empty).ToList();
            var tareasAsignadas = db.Tareas.Where(t => t.GetProyecto() == proyectoActual && t.GetResponsable().GetIdUsuario() != string.Empty).ToList();
            
            var todas = tareasSinAsignar.Concat(tareasAsignadas).ToList();
            if (!todas.Any()) { Pause("No hay tareas en el proyecto."); return; }

            for (int i = 0; i < todas.Count; i++)
            {
                string resp = string.IsNullOrEmpty(todas[i].GetResponsable().GetIdUsuario()) ? "[SIN ASIGNAR]" : todas[i].GetResponsable().GetNombre();
                Console.WriteLine($"{i + 1}. {todas[i].GetTitulo()} | Resp: {resp}");
            }

            Console.Write("Seleccione la tarea a asignar/reasignar: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= todas.Count)
            {
                var tarea = todas[idx - 1];
                var miembros = db.Integrantes.Where(i => i.GetEquipo() == proyectoActual.GetEquipo() && i.GetActivo()).ToList();
                Console.WriteLine("Participantes disponibles:");
                for (int j = 0; j < miembros.Count; j++)
                    Console.WriteLine($"{j + 1}. {miembros[j].GetUsuario().GetNombre()} - {miembros[j].GetRolUsuario()}");
                
                Console.Write("Seleccione participante: ");
                if (int.TryParse(Console.ReadLine(), out int idxM) && idxM > 0 && idxM <= miembros.Count)
                {
                    var u = miembros[idxM - 1].GetUsuario();
                    tarea.AsignarResponsable(u);
                    RegistrarActividad("Tarea asignada", $"Tarea '{tarea.GetTitulo()}' asignada a {u.GetNombre()}.", "Tarea", TipoActividad.TareaAsignada, usuarioActual, proyectoActual);
                    GenerarNotificacion(u, proyectoActual, $"Se le ha asignado la tarea '{tarea.GetTitulo()}'.", TipoNotificacion.TareaAsignada, tarea);
                    GuardarDatos();
                    Pause("Tarea asignada exitosamente.");
                }
            }
        }

        static void VerDetalleProyecto()
        {
            Console.Clear();
            Console.WriteLine("--- Detalle del Proyecto ---");
            Console.WriteLine(proyectoActual.ConsultarDetalle());
            Console.WriteLine("\nTareas:");
            var tareas = db.Tareas.Where(t => t.GetProyecto() == proyectoActual).ToList();
            foreach (var t in tareas)
            {
                Console.WriteLine($"- {t.GetTitulo()} [{t.GetEstadoTarea()}] - Entregar: {t.GetFechaEntrega():dd/MM/yyyy}");
            }
            Pause("");
        }

        static void VerProgresoProyecto()
        {
            Console.Clear();
            Console.WriteLine("--- Progreso del Proyecto ---");
            var tareas = db.Tareas.Where(t => t.GetProyecto() == proyectoActual).ToList();
            var prog = new Progreso("PROG01", 0, 0, 0, 0, 0, 0, proyectoActual);
            prog.ActualizarMetricas(tareas);
            Console.WriteLine(prog.VisualizarResumen());
            Pause("");
        }

        static void VerHistorialProyecto()
        {
            Console.Clear();
            Console.WriteLine("--- Historial de Actividades ---");
            var hist = db.Historial.Where(h => h.GetProyecto() == proyectoActual).OrderByDescending(h => h.GetFechaRegistro()).ToList();
            foreach (var h in hist)
            {
                Console.WriteLine(h.ConsultarDetalle());
                Console.WriteLine("---------");
            }
            Pause("");
        }

        static void CargarArchivo(Tarea tareaObj)
        {
            Console.Clear();
            Console.WriteLine("--- Cargar Archivo");
            Console.Write("Nombre del Archivo (ej. doc.pdf): "); string nArchivo = Console.ReadLine();
            Console.Write("Extensión: "); string ext = Console.ReadLine();
            Console.Write("Tamaño en MB: ");
            if (double.TryParse(Console.ReadLine(), out double size))
            {
                if (size > 10.0)
                {
                    Pause("Error: El archivo supera los 10 MB permitidos.");
                    return;
                }
                var arch = new Archivo();
                arch.CargarArchivo(nArchivo, ext, size, "/uploads/" + nArchivo, usuarioActual, proyectoActual, tareaObj ?? new Tarea());
                db.Archivos.Add(arch);
                string ambito = tareaObj != null ? $"tarea '{tareaObj.GetTitulo()}'" : "proyecto";
                RegistrarActividad("Archivo cargado", $"Se subió el archivo {nArchivo}.", "Archivos", TipoActividad.ArchivoSubido, usuarioActual, proyectoActual);
                GenerarNotificacionAlCoordinador(proyectoActual, $"Usuario {usuarioActual.GetNombre()} subió archivo {nArchivo} en {ambito}.", TipoNotificacion.CambioEstado, tareaObj);
                GuardarDatos();
                Pause("Archivo cargado con éxito.");
            }
            else { Pause("Tamaño no válido."); }
        }

        static void EliminarArchivo()
        {
            Console.Clear();
            Console.WriteLine("--- Eliminar Archivo ---");
            var archs = db.Archivos.Where(a => a.GetProyecto() == proyectoActual).ToList();
            if (!archs.Any()) { Pause("No hay archivos en el proyecto."); return; }

            for (int i = 0; i < archs.Count; i++)
                Console.WriteLine($"{i + 1}. {archs[i].GetNombreArchivo()} ({archs[i].GetTamanoMB()} MB)");

            Console.Write("Seleccione archivo a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= archs.Count)
            {
                var a = archs[idx - 1];
                db.Archivos.Remove(a);
                RegistrarActividad("Archivo eliminado", $"Se eliminó el archivo {a.GetNombreArchivo()}.", "Archivos", TipoActividad.ArchivoEliminado, usuarioActual, proyectoActual);
                GuardarDatos();
                Pause("Archivo eliminado exitosamente.");
            }
        }

        static void ActualizarEstadoTareaCoord()
        {
            Console.Clear();
            Console.WriteLine("--- Actualizar Estado Tarea (Coordinador) ---");
            var tareas = db.Tareas.Where(t => t.GetProyecto() == proyectoActual).ToList();
            if (!tareas.Any()) { Pause("No hay tareas."); return; }

            for (int i = 0; i < tareas.Count; i++)
                Console.WriteLine($"{i + 1}. {tareas[i].GetTitulo()} - Actual: {tareas[i].GetEstadoTarea()}");

            Console.Write("Seleccione tarea: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= tareas.Count)
            {
                CambiarEstadoTareaUI(tareas[idx - 1]);
            }
        }

        static void CambiarEstadoTareaUI(Tarea tarea)
        {
            Console.WriteLine("Seleccione nuevo estado:");
            Console.WriteLine("1. Pendiente\n2. EnProgreso\n3. Completada\n4. Retrasada");
            Console.Write("Opción: ");
            if (int.TryParse(Console.ReadLine(), out int op) && op >= 1 && op <= 4)
            {
                EstadoTarea nuevoE = EstadoTarea.Pendiente;
                if (op == 2) nuevoE = EstadoTarea.EnProgreso;
                if (op == 3) nuevoE = EstadoTarea.Completada;
                if (op == 4) nuevoE = EstadoTarea.Retrasada;

                tarea.ActualizarEstado(nuevoE);
                RegistrarActividad("Estado tarea actualizado", $"Tarea '{tarea.GetTitulo()}' cambió a {nuevoE}.", "Tarea", TipoActividad.EstadoTareaActualizado, usuarioActual, proyectoActual);
                GenerarNotificacionAlCoordinador(proyectoActual, $"La tarea '{tarea.GetTitulo()}' cambió a {nuevoE}.", TipoNotificacion.CambioEstado, tarea);
                if (tarea.GetResponsable().GetIdUsuario() != string.Empty && tarea.GetResponsable() != usuarioActual)
                {
                    GenerarNotificacion(tarea.GetResponsable(), proyectoActual, $"Tu tarea '{tarea.GetTitulo()}' fue cambiada a {nuevoE}.", TipoNotificacion.CambioEstado, tarea);
                }
                GuardarDatos();
                Pause("Estado actualizado.");
            }
        }
       
        static void MenuParticipante()
        {
            Console.Clear();
            Console.WriteLine($"=== Menú Participante | Proyecto: {proyectoActual.GetNombre()} ===");
            Console.WriteLine("1. Mis Tareas Asignadas");
            Console.WriteLine("2. Actualizar Estado de Mi Tarea");
            Console.WriteLine("3. Comentar en Mi Tarea");
            Console.WriteLine("4. Cargar Archivo a Mi Tarea");
            Console.WriteLine("5. Ver Notificaciones");
            Console.WriteLine("6. Ver Historial de Actividades");
            Console.WriteLine("7. Ver Progreso General");
            Console.WriteLine("8. Salir del Proyecto");
            Console.Write("Seleccione: ");
            string op = Console.ReadLine();

            switch (op)
            {
                case "1": VerMisTareas(); break;
                case "2": ActualizarEstadoTareaPart(); break;
                case "3": ComentarTarea(); break;
                case "4": CargarArchivoPart(); break;
                case "5": VerNotificacionesGenerales(); break;
                case "6": VerHistorialProyecto(); break;
                case "7": VerProgresoProyecto(); break;
                case "8": proyectoActual = null; rolActual = null; break;
            }
        }

        static void VerMisTareas()
        {
            Console.Clear();
            Console.WriteLine("--- Mis Tareas ");
            var misTareas = db.Tareas.Where(t => t.GetProyecto() == proyectoActual && t.GetResponsable() == usuarioActual).ToList();
            if (!misTareas.Any()) { Pause("No tiene tareas asignadas."); return; }

            foreach (var t in misTareas)
            {
                Console.WriteLine($"- {t.GetTitulo()} | Estado: {t.GetEstadoTarea()} | Vence: {t.GetFechaEntrega():dd/MM/yyyy}");
            }
            Pause("");
        }

        static void ActualizarEstadoTareaPart()
        {
            Console.Clear();
            Console.WriteLine("--- Actualizar Estado de Mi Tarea");
            var misTareas = db.Tareas.Where(t => t.GetProyecto() == proyectoActual && t.GetResponsable() == usuarioActual).ToList();
            if (!misTareas.Any()) { Pause("No tiene tareas asignadas."); return; }

            for (int i = 0; i < misTareas.Count; i++)
                Console.WriteLine($"{i + 1}. {misTareas[i].GetTitulo()} - Actual: {misTareas[i].GetEstadoTarea()}");

            Console.Write("Seleccione tarea: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= misTareas.Count)
            {
                CambiarEstadoTareaUI(misTareas[idx - 1]);
            }
        }

        static void ComentarTarea()
        {
            Console.Clear();
            Console.WriteLine("--- Comentar Tarea");
            var misTareas = db.Tareas.Where(t => t.GetProyecto() == proyectoActual && t.GetResponsable() == usuarioActual).ToList();
            if (!misTareas.Any()) { Pause("No tiene tareas asignadas para comentar."); return; }

            for (int i = 0; i < misTareas.Count; i++)
                Console.WriteLine($"{i + 1}. {misTareas[i].GetTitulo()}");

            Console.Write("Seleccione tarea: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= misTareas.Count)
            {
                var tarea = misTareas[idx - 1];
                Console.Write("Escriba su comentario: ");
                string texto = Console.ReadLine();
                var coment = new Comentario();
                coment.RegistrarComentario(texto, usuarioActual, tarea);
                db.Comentarios.Add(coment);
                RegistrarActividad("Comentario agregado", $"Usuario {usuarioActual.GetNombre()} comentó en '{tarea.GetTitulo()}'.", "Comentarios", TipoActividad.ComentarioAgregado, usuarioActual, proyectoActual);
                GenerarNotificacionAlCoordinador(proyectoActual, $"Nuevo comentario en tarea '{tarea.GetTitulo()}' por {usuarioActual.GetNombre()}.", TipoNotificacion.CambioEstado, tarea);
                GuardarDatos();
                Pause("Comentario agregado.");
            }
        }

        static void CargarArchivoPart()
        {
            Console.Clear();
            Console.WriteLine("--- Cargar Archivo a Mi Tarea");
            var misTareas = db.Tareas.Where(t => t.GetProyecto() == proyectoActual && t.GetResponsable() == usuarioActual).ToList();
            if (!misTareas.Any()) { Pause("No tiene tareas asignadas."); return; }

            for (int i = 0; i < misTareas.Count; i++)
                Console.WriteLine($"{i + 1}. {misTareas[i].GetTitulo()}");

            Console.Write("Seleccione tarea: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= misTareas.Count)
            {
                CargarArchivo(misTareas[idx - 1]);
            }
        }


        
    }
}
