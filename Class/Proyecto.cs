using System;
using System.Collections.Generic;
namespace SyncTeamProjectHub.Models
{
    public class Proyecto
    {
        private string idProyecto;
        private string nombre;
        private string descripcion;
        private DateTime fechaCreacion;
        private double porcentajeProgreso;
        private Equipo equipo;
        public Proyecto()
        {
            idProyecto = string.Empty;
            nombre = string.Empty;
            descripcion = string.Empty;
            fechaCreacion = DateTime.Now;
            porcentajeProgreso = 0.0;
            equipo = new Equipo();
        }
        public Proyecto(string idProyecto, string nombre, string descripcion,
                        DateTime fechaCreacion, double porcentajeProgreso, Equipo equipo)
        {
            this.idProyecto = idProyecto;
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.fechaCreacion = fechaCreacion;
            this.porcentajeProgreso = porcentajeProgreso;
            this.equipo = equipo;
        }
        public string GetIdProyecto() => idProyecto;
        public void SetIdProyecto(string idProyecto) => this.idProyecto = idProyecto;
        public string GetNombre() => nombre;
        public void SetNombre(string nombre) => this.nombre = nombre;
        public string GetDescripcion() => descripcion;
        public void SetDescripcion(string descripcion) => this.descripcion = descripcion;
        public DateTime GetFechaCreacion() => fechaCreacion;
        public void SetFechaCreacion(DateTime fechaCreacion) => this.fechaCreacion = fechaCreacion;
        public double GetPorcentajeProgreso() => porcentajeProgreso;
        public void SetPorcentajeProgreso(double porcentajeProgreso) => this.porcentajeProgreso = porcentajeProgreso;
        public Equipo GetEquipo() => equipo;
        public void SetEquipo(Equipo equipo) => this.equipo = equipo;
        public void RegistrarProyecto(string nombre, string descripcion, Equipo equipo)
        {
            this.idProyecto = Guid.NewGuid().ToString();
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.equipo = equipo;
            this.fechaCreacion = DateTime.Now;
        }
        public string ConsultarDetalle()
        {
            return $"Proyecto: {nombre}\n" +
                   $"Descripción: {descripcion}\n" +
                   $"Fecha de creación: {fechaCreacion:dd/MM/yyyy}\n" +
                   $"Progreso: {porcentajeProgreso:F1}%\n" +
                   $"Equipo: {equipo.GetNombre()}";
        }
        public double CalcularPorcentajeProgreso(List<Tarea> tareas)
        {
            if (tareas == null || tareas.Count == 0) return 0.0;
            int completadas = 0;
            foreach (var t in tareas)
                if (t.GetEstadoTarea() == Enums.EstadoTarea.Completada) completadas++;
            return Math.Round((double)completadas / tareas.Count * 100, 2);
        }
        public void ActualizarPorcentajeProgreso(List<Tarea> tareas)
        {
            porcentajeProgreso = CalcularPorcentajeProgreso(tareas);
        }
        public override string ToString() =>
            $"[{idProyecto}] {nombre} | Progreso: {porcentajeProgreso:F1}% | Creado: {fechaCreacion:dd/MM/yyyy}";
    }
}
