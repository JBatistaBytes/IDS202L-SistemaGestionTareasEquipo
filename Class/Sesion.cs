using System;
namespace SyncTeamProjectHub.Models
{
    public class Sesion
    {
        private string idSesion;
        private DateTime fechaInicio;
        private DateTime fechaFin;
        private bool activa;
        private string token;
        private Usuario usuario;
        public Sesion()
        {
            idSesion = string.Empty;
            fechaInicio = DateTime.MinValue;
            fechaFin = DateTime.MinValue;
            activa = false;
            token = string.Empty;
            usuario = new Usuario();
        }
        public Sesion(string idSesion, DateTime fechaInicio, DateTime fechaFin,
                      bool activa, string token, Usuario usuario)
        {
            this.idSesion = idSesion;
            this.fechaInicio = fechaInicio;
            this.fechaFin = fechaFin;
            this.activa = activa;
            this.token = token;
            this.usuario = usuario;
        }
        public string GetIdSesion() => idSesion;
        public void SetIdSesion(string idSesion) => this.idSesion = idSesion;
        public DateTime GetFechaInicio() => fechaInicio;
        public void SetFechaInicio(DateTime fechaInicio) => this.fechaInicio = fechaInicio;
        public DateTime GetFechaFin() => fechaFin;
        public void SetFechaFin(DateTime fechaFin) => this.fechaFin = fechaFin;
        public bool GetActiva() => activa;
        public void SetActiva(bool activa) => this.activa = activa;
        public string GetToken() => token;
        public void SetToken(string token) => this.token = token;
        public Usuario GetUsuario() => usuario;
        public void SetUsuario(Usuario usuario) => this.usuario = usuario;
        public void AbrirSesion(Usuario usuario)
        {
            this.usuario = usuario;
            this.idSesion = Guid.NewGuid().ToString();
            this.fechaInicio = DateTime.Now;
            this.fechaFin = DateTime.MinValue;
            this.activa = true;
            this.token = GenerarToken();
        }
        public void CerrarSesion()
        {
            activa = false;
            fechaFin = DateTime.Now;
        }
        public bool EsValida() => activa && fechaFin == DateTime.MinValue;
        public string GenerarToken() => Guid.NewGuid().ToString("N").ToUpper();
        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }
        public override string ToString() =>
            $"Sesion [{idSesion}] | Usuario: {usuario.GetNombre()} | Activa: {activa} | Inicio: {fechaInicio:dd/MM/yyyy HH:mm}";
    }
}
