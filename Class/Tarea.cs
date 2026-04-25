using System;
using SyncTeamProjectHub.Enums;
namespace SyncTeamProjectHub.Models
{
    public class Tarea
    {
        private string idTarea;
        private string titulo;
        private string descripcion;
        private DateTime fechaCreacion;
        private DateTime fechaEntrega;
        private EstadoTarea estadoTarea;
        private bool retrasada;
        private Proyecto proyecto;
        private Usuario responsable;
        public Tarea()
        {
            idTarea = string.Empty;
            titulo = string.Empty;
            descripcion = string.Empty;
            fechaCreacion = DateTime.Now;
            fechaEntrega = DateTime.Now.AddDays(7);
            estadoTarea = EstadoTarea.Pendiente;
            retrasada = false;
            proyecto = new Proyecto();
            responsable = new Usuario();
        }
        public Tarea(string idTarea, string titulo, string descripcion,
                     DateTime fechaCreacion, DateTime fechaEntrega,
                     EstadoTarea estadoTarea, bool retrasada,
                     Proyecto proyecto, Usuario responsable)
        {
            this.idTarea = idTarea;
            this.titulo = titulo;
            this.descripcion = descripcion;
            this.fechaCreacion = fechaCreacion;
            this.fechaEntrega = fechaEntrega;
            this.estadoTarea = estadoTarea;
            this.retrasada = retrasada;
            this.proyecto = proyecto;
            this.responsable = responsable;
        }
        public string GetIdTarea() => idTarea;
        public void SetIdTarea(string idTarea) => this.idTarea = idTarea;
        public string GetTitulo() => titulo;
        public void SetTitulo(string titulo) => this.titulo = titulo;
        public string GetDescripcion() => descripcion;
        public void SetDescripcion(string descripcion) => this.descripcion = descripcion;
        public DateTime GetFechaCreacion() => fechaCreacion;
        public void SetFechaCreacion(DateTime fechaCreacion) => this.fechaCreacion = fechaCreacion;
        public DateTime GetFechaEntrega() => fechaEntrega;
        public void SetFechaEntrega(DateTime fechaEntrega) => this.fechaEntrega = fechaEntrega;
        public EstadoTarea GetEstadoTarea() => estadoTarea;
        public void SetEstadoTarea(EstadoTarea estadoTarea) => this.estadoTarea = estadoTarea;
        public bool GetRetrasada() => retrasada;
        public void SetRetrasada(bool retrasada) => this.retrasada = retrasada;
        public Proyecto GetProyecto() => proyecto;
        public void SetProyecto(Proyecto proyecto) => this.proyecto = proyecto;
        public Usuario GetResponsable() => responsable;
        public void SetResponsable(Usuario responsable) => this.responsable = responsable;
        public void CrearTarea(string titulo, string descripcion, DateTime fechaEntrega, Proyecto proyecto)
        {
            this.idTarea = Guid.NewGuid().ToString();
            this.titulo = titulo;
            this.descripcion = descripcion;
            this.fechaEntrega = fechaEntrega;
            this.proyecto = proyecto;
            this.fechaCreacion = DateTime.Now;
            this.estadoTarea = EstadoTarea.Pendiente;
        }
        public void AsignarResponsable(Usuario responsable)
        {
            this.responsable = responsable;
        }
        public void ActualizarEstado(EstadoTarea estadoTarea)
        {
            this.estadoTarea = estadoTarea;
        }
        public void MarcarComoRetrasada()
        {
            retrasada = true;
            estadoTarea = EstadoTarea.Retrasada;
        }
        public bool EstaVencida(DateTime fechaActual)
        {
            return fechaActual > fechaEntrega && estadoTarea != EstadoTarea.Completada;
        }
        public bool EstaProximaAVencer(DateTime fechaActual)
        {
            TimeSpan diferencia = fechaEntrega - fechaActual;
            return diferencia.TotalDays <= 2 && diferencia.TotalDays >= 0
                   && estadoTarea != EstadoTarea.Completada;
        }
        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }
        public override string ToString() =>
            $"[{idTarea}] {titulo} | Estado: {estadoTarea} | Entrega: {fechaEntrega:dd/MM/yyyy} | Responsable: {responsable.GetNombre()}";
    }
}
