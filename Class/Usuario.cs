using System;
namespace SyncTeamProjectHub.Models
{
    public class Usuario
    {
        private string idUsuario;
        private string nombre;
        private string apellido;
        private string correo;
        private string clave;
        private bool activo;
        private DateTime fechaRegistro;
        public Usuario()
        {
            idUsuario = string.Empty;
            nombre = string.Empty;
            apellido = string.Empty;
            correo = string.Empty;
            clave = string.Empty;
            activo = false;
            fechaRegistro = DateTime.Now;
        }
        public Usuario(string idUsuario, string nombre, string apellido,
                       string correo, string clave, bool activo, DateTime fechaRegistro)
        {
            this.idUsuario = idUsuario;
            this.nombre = nombre;
            this.apellido = apellido;
            this.correo = correo;
            this.clave = clave;
            this.activo = activo;
            this.fechaRegistro = fechaRegistro;
        }
        public string GetIdUsuario() => idUsuario;
        public void SetIdUsuario(string idUsuario) => this.idUsuario = idUsuario;
        public string GetNombre() => nombre;
        public void SetNombre(string nombre) => this.nombre = nombre;
        public string GetApellido() => apellido;
        public void SetApellido(string apellido) => this.apellido = apellido;
        public string GetCorreo() => correo;
        public void SetCorreo(string correo) => this.correo = correo;
        public string GetClave() => clave;
        public void SetClave(string clave) => this.clave = clave;
        public bool GetActivo() => activo;
        public void SetActivo(bool activo) => this.activo = activo;
        public DateTime GetFechaRegistro() => fechaRegistro;
        public void SetFechaRegistro(DateTime fechaRegistro) => this.fechaRegistro = fechaRegistro;
        public void RegistrarUsuario(string nombre, string apellido, string correo, string clave)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.correo = correo;
            this.clave = clave;
            this.fechaRegistro = DateTime.Now;
            this.activo = true;
        }
        public bool ValidarCredenciales(string correo, string clave)
        {
            return this.correo.Equals(correo, StringComparison.OrdinalIgnoreCase)
                   && this.clave == clave;
        }
        public Sesion IniciarSesion(string correo, string clave)
        {
            var sesion = new Sesion();
            if (ValidarCredenciales(correo, clave))
                sesion.AbrirSesion(this);
            return sesion;
        }
        public void CerrarSesion(Sesion sesion)
        {
            sesion.CerrarSesion();
        }
        public void ActualizarDatos(string nombre, string apellido, string correo)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.correo = correo;
        }
        public override string ToString() =>
            $"[{idUsuario}] {nombre} {apellido} | {correo} | Activo: {activo}";
    }
}
