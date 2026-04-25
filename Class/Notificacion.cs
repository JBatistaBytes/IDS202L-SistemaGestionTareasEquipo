using System;
using SyncTeamProjectHub.Enums;
namespace SyncTeamProjectHub.Models
{
    public class Notificacion
    {
        private string idNotificacion;
        private string mensaje;
        private DateTime fechaGeneracion;
        private bool leida;
        private TipoNotificacion tipoNotificacion;
        private Usuario usuario;
        private Tarea tarea;
        public Notificacion()
        {
            idNotificacion = string.Empty;
            mensaje = string.Empty;
            fechaGeneracion = DateTime.Now;
            leida = false;
            tipoNotificacion = TipoNotificacion.TareaAsignada;
            usuario = new Usuario();
            tarea = new Tarea();
        }
        public Notificacion(string idNotificacion, string mensaje, DateTime fechaGeneracion,
                            bool leida, TipoNotificacion tipoNotificacion,
                            Usuario usuario, Tarea tarea)
        {
            this.idNotificacion = idNotificacion;
            this.mensaje = mensaje;
            this.fechaGeneracion = fechaGeneracion;
            this.leida = leida;
            this.tipoNotificacion = tipoNotificacion;
            this.usuario = usuario;
            this.tarea = tarea;
        }
        public string GetIdNotificacion() => idNotificacion;
        public void SetIdNotificacion(string idNotificacion) => this.idNotificacion = idNotificacion;
        public string GetMensaje() => mensaje;
        public void SetMensaje(string mensaje) => this.mensaje = mensaje;
        public DateTime GetFechaGeneracion() => fechaGeneracion;
        public void SetFechaGeneracion(DateTime fechaGeneracion) => this.fechaGeneracion = fechaGeneracion;
        public bool GetLeida() => leida;
        public void SetLeida(bool leida) => this.leida = leida;
        public TipoNotificacion GetTipoNotificacion() => tipoNotificacion;
        public void SetTipoNotificacion(TipoNotificacion tipoNotificacion) => this.tipoNotificacion = tipoNotificacion;
        public Usuario GetUsuario() => usuario;
        public void SetUsuario(Usuario usuario) => this.usuario = usuario;
        public Tarea GetTarea() => tarea;
        public void SetTarea(Tarea tarea) => this.tarea = tarea;
        public void GenerarNotificacion(TipoNotificacion tipoNotificacion, Usuario usuario, Tarea tarea)
        {
            this.idNotificacion = Guid.NewGuid().ToString();
            this.tipoNotificacion = tipoNotificacion;
            this.usuario = usuario;
            this.tarea = tarea;
            this.fechaGeneracion = DateTime.Now;
            this.leida = false;
        }
        public void EnviarNotificacion()
        {
            Console.WriteLine($">>> Notificación enviada a '{usuario.GetNombre()} {usuario.GetApellido()}': {mensaje}");
        }
        public void MarcarComoLeida()
        {
            leida = true;
        }
        public override string ToString() =>
            $"[{tipoNotificacion}] {fechaGeneracion:dd/MM/yyyy HH:mm} → {usuario.GetNombre()}: {mensaje} | Leída: {leida}";
    }
}
