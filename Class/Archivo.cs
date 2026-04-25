using System;
namespace SyncTeamProjectHub.Models
{
    public class Archivo
    {
        private const double TAMANO_MAXIMO_MB = 10.0;
        private string idArchivo;
        private string nombreArchivo;
        private string tipoArchivo;
        private double tamanoMB;
        private string rutaArchivo;
        private DateTime fechaCarga;
        private Usuario cargadoPor;
        private Proyecto proyecto;
        private Tarea tarea;
        public Archivo()
        {
            idArchivo = string.Empty;
            nombreArchivo = string.Empty;
            tipoArchivo = string.Empty;
            tamanoMB = 0.0;
            rutaArchivo = string.Empty;
            fechaCarga = DateTime.Now;
            cargadoPor = new Usuario();
            proyecto = new Proyecto();
            tarea = new Tarea();
        }
        public Archivo(string idArchivo, string nombreArchivo, string tipoArchivo,
                       double tamanoMB, string rutaArchivo, DateTime fechaCarga,
                       Usuario cargadoPor, Proyecto proyecto, Tarea tarea)
        {
            this.idArchivo = idArchivo;
            this.nombreArchivo = nombreArchivo;
            this.tipoArchivo = tipoArchivo;
            this.tamanoMB = tamanoMB;
            this.rutaArchivo = rutaArchivo;
            this.fechaCarga = fechaCarga;
            this.cargadoPor = cargadoPor;
            this.proyecto = proyecto;
            this.tarea = tarea;
        }
        public string GetIdArchivo() => idArchivo;
        public void SetIdArchivo(string idArchivo) => this.idArchivo = idArchivo;
        public string GetNombreArchivo() => nombreArchivo;
        public void SetNombreArchivo(string nombreArchivo) => this.nombreArchivo = nombreArchivo;
        public string GetTipoArchivo() => tipoArchivo;
        public void SetTipoArchivo(string tipoArchivo) => this.tipoArchivo = tipoArchivo;
        public double GetTamanoMB() => tamanoMB;
        public void SetTamanoMB(double tamanoMB) => this.tamanoMB = tamanoMB;
        public string GetRutaArchivo() => rutaArchivo;
        public void SetRutaArchivo(string rutaArchivo) => this.rutaArchivo = rutaArchivo;
        public DateTime GetFechaCarga() => fechaCarga;
        public void SetFechaCarga(DateTime fechaCarga) => this.fechaCarga = fechaCarga;
        public Usuario GetCargadoPor() => cargadoPor;
        public void SetCargadoPor(Usuario cargadoPor) => this.cargadoPor = cargadoPor;
        public Proyecto GetProyecto() => proyecto;
        public void SetProyecto(Proyecto proyecto) => this.proyecto = proyecto;
        public Tarea GetTarea() => tarea;
        public void SetTarea(Tarea tarea) => this.tarea = tarea;
        public void CargarArchivo(string nombreArchivo, string tipoArchivo, double tamanoMB,
                                  string rutaArchivo, Usuario cargadoPor, Proyecto proyecto, Tarea tarea)
        {
            this.nombreArchivo = nombreArchivo;
            this.tipoArchivo = tipoArchivo;
            this.tamanoMB = tamanoMB;
            this.rutaArchivo = rutaArchivo;
            this.cargadoPor = cargadoPor;
            this.proyecto = proyecto;
            this.tarea = tarea;
            if (!ValidarTamano()) return;
            this.idArchivo = Guid.NewGuid().ToString();
            this.fechaCarga = DateTime.Now;
        }
        public void EliminarArchivo()
        {
            rutaArchivo = string.Empty;
            nombreArchivo = "[Eliminado]";
        }
        public bool ValidarTamano() => tamanoMB > 0 && tamanoMB <= TAMANO_MAXIMO_MB;
        public string ObtenerInformacion()
        {
            return $"Archivo: {nombreArchivo} | Tipo: {tipoArchivo} | " +
                   $"Tamaño: {tamanoMB:F2} MB | Cargado por: {cargadoPor.GetNombre()} | " +
                   $"Fecha: {fechaCarga:dd/MM/yyyy HH:mm}";
        }
        public void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }
        public override string ToString() => ObtenerInformacion();
    }
}
