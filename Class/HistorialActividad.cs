using System;
using SyncTeamProjectHub.Enums;
namespace SyncTeamProjectHub.Models
{
    public class HistorialActividad
    {
        private string idHistorialActividad;
        private string accion;
        private DateTime fechaRegistro;
        private string descripcion;
        private string entidadEmisora;
        private TipoActividad tipoActividad;
        private Usuario usuario;
        private Proyecto proyecto;
        public HistorialActividad()
        {
            idHistorialActividad = string.Empty;
            accion = string.Empty;
            fechaRegistro = DateTime.Now;
            descripcion = string.Empty;
            entidadEmisora = string.Empty;
            tipoActividad = TipoActividad.RegistroUsuario;
            usuario = new Usuario();
            proyecto = new Proyecto();
        }
        public HistorialActividad(string idHistorialActividad, string accion,
                                  DateTime fechaRegistro, string descripcion,
                                  string entidadEmisora, TipoActividad tipoActividad,
                                  Usuario usuario, Proyecto proyecto)
        {
            this.idHistorialActividad = idHistorialActividad;
            this.accion = accion;
            this.fechaRegistro = fechaRegistro;
            this.descripcion = descripcion;
            this.entidadEmisora = entidadEmisora;
            this.tipoActividad = tipoActividad;
            this.usuario = usuario;
            this.proyecto = proyecto;
        }
        public string GetIdHistorialActividad() => idHistorialActividad;
        public void SetIdHistorialActividad(string idHistorialActividad) => this.idHistorialActividad = idHistorialActividad;
        public string GetAccion() => accion;
        public void SetAccion(string accion) => this.accion = accion;
        public DateTime GetFechaRegistro() => fechaRegistro;
        public void SetFechaRegistro(DateTime fechaRegistro) => this.fechaRegistro = fechaRegistro;
        public string GetDescripcion() => descripcion;
        public void SetDescripcion(string descripcion) => this.descripcion = descripcion;
        public string GetEntidadEmisora() => entidadEmisora;
        public void SetEntidadEmisora(string entidadEmisora) => this.entidadEmisora = entidadEmisora;
        public TipoActividad GetTipoActividad() => tipoActividad;
        public void SetTipoActividad(TipoActividad tipoActividad) => this.tipoActividad = tipoActividad;
        public Usuario GetUsuario() => usuario;
        public void SetUsuario(Usuario usuario) => this.usuario = usuario;
        public Proyecto GetProyecto() => proyecto;
        public void SetProyecto(Proyecto proyecto) => this.proyecto = proyecto;
        public void RegistrarActividad(string accion, string descripcion, string entidadEmisora,
                                       TipoActividad tipoActividad, Usuario usuario, Proyecto proyecto)
        {
            this.idHistorialActividad = Guid.NewGuid().ToString();
            this.accion = accion;
            this.descripcion = descripcion;
            this.entidadEmisora = entidadEmisora;
            this.tipoActividad = tipoActividad;
            this.usuario = usuario;
            this.proyecto = proyecto;
            this.fechaRegistro = DateTime.Now;
        }
        public string ConsultarDetalle()
        {
            return $"ID: {idHistorialActividad}\n" +
                   $"Acción: {accion}\n" +
                   $"Tipo: {tipoActividad}\n" +
                   $"Entidad emisora: {entidadEmisora}\n" +
                   $"Descripción: {descripcion}\n" +
                   $"Usuario: {usuario.GetNombre()} {usuario.GetApellido()}\n" +
                   $"Proyecto: {proyecto.GetNombre()}\n" +
                   $"Fecha: {fechaRegistro:dd/MM/yyyy HH:mm:ss}";
        }
        public override string ToString() =>
            $"[{fechaRegistro:dd/MM/yyyy HH:mm}] {tipoActividad} | {usuario.GetNombre()}: {accion}";
    }
}
