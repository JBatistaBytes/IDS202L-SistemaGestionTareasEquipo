using System;
using SyncTeamProjectHub.Enums;
namespace SyncTeamProjectHub.Models
{
    public class EquipoXUsuario
    {
        private string idEquipoXUsuario;
        private DateTime fechaIngreso;
        private RolUsuario rolUsuario;
        private bool activo;
        private Equipo equipo;
        private Usuario usuario;
        public EquipoXUsuario()
        {
            idEquipoXUsuario = string.Empty;
            fechaIngreso = DateTime.Now;
            rolUsuario = RolUsuario.Participante;
            activo = false;
            equipo = new Equipo();
            usuario = new Usuario();
        }
        public EquipoXUsuario(string idEquipoXUsuario, DateTime fechaIngreso,
                              RolUsuario rolUsuario, bool activo, Equipo equipo, Usuario usuario)
        {
            this.idEquipoXUsuario = idEquipoXUsuario;
            this.fechaIngreso = fechaIngreso;
            this.rolUsuario = rolUsuario;
            this.activo = activo;
            this.equipo = equipo;
            this.usuario = usuario;
        }
        public string GetIdEquipoXUsuario() => idEquipoXUsuario;
        public void SetIdEquipoXUsuario(string idEquipoXUsuario) => this.idEquipoXUsuario = idEquipoXUsuario;
        public DateTime GetFechaIngreso() => fechaIngreso;
        public void SetFechaIngreso(DateTime fechaIngreso) => this.fechaIngreso = fechaIngreso;
        public RolUsuario GetRolUsuario() => rolUsuario;
        public void SetRolUsuario(RolUsuario rolUsuario) => this.rolUsuario = rolUsuario;
        public bool GetActivo() => activo;
        public void SetActivo(bool activo) => this.activo = activo;
        public Equipo GetEquipo() => equipo;
        public void SetEquipo(Equipo equipo) => this.equipo = equipo;
        public Usuario GetUsuario() => usuario;
        public void SetUsuario(Usuario usuario) => this.usuario = usuario;
        public void AsociarUsuarioAEquipo(Equipo equipo, Usuario usuario, RolUsuario rolUsuario)
        {
            this.equipo = equipo;
            this.usuario = usuario;
            this.rolUsuario = rolUsuario;
            this.fechaIngreso = DateTime.Now;
            this.activo = true;
            this.idEquipoXUsuario = Guid.NewGuid().ToString();
        }
        public void CambiarRol(RolUsuario rolUsuario)
        {
            this.rolUsuario = rolUsuario;
        }
        public void DesasociarUsuarioDeEquipo()
        {
            activo = false;
        }
        public override string ToString() =>
            $"[{idEquipoXUsuario}] {usuario.GetNombre()} {usuario.GetApellido()} | Rol: {rolUsuario} | Activo: {activo}";
    }
}
