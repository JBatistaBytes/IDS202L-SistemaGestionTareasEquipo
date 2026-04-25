using System;
namespace SyncTeamProjectHub.Models
{
    public class Comentario
    {
        private string idComentario;
        private string contenido;
        private DateTime fechaComentario;
        private Usuario autor;
        private Tarea tarea;
        public Comentario()
        {
            idComentario = string.Empty;
            contenido = string.Empty;
            fechaComentario = DateTime.Now;
            autor = new Usuario();
            tarea = new Tarea();
        }
        public Comentario(string idComentario, string contenido,
                          DateTime fechaComentario, Usuario autor, Tarea tarea)
        {
            this.idComentario = idComentario;
            this.contenido = contenido;
            this.fechaComentario = fechaComentario;
            this.autor = autor;
            this.tarea = tarea;
        }
        public string GetIdComentario() => idComentario;
        public void SetIdComentario(string idComentario) => this.idComentario = idComentario;
        public string GetContenido() => contenido;
        public void SetContenido(string contenido) => this.contenido = contenido;
        public DateTime GetFechaComentario() => fechaComentario;
        public void SetFechaComentario(DateTime fechaComentario) => this.fechaComentario = fechaComentario;
        public Usuario GetAutor() => autor;
        public void SetAutor(Usuario autor) => this.autor = autor;
        public Tarea GetTarea() => tarea;
        public void SetTarea(Tarea tarea) => this.tarea = tarea;
        public void RegistrarComentario(string contenido, Usuario autor, Tarea tarea)
        {
            this.idComentario = Guid.NewGuid().ToString();
            this.contenido = contenido;
            this.autor = autor;
            this.tarea = tarea;
            this.fechaComentario = DateTime.Now;
        }
        public void EditarComentario(string nuevoContenido)
        {
            contenido = nuevoContenido;
        }
        public void EliminarComentario()
        {
            contenido = "[Comentario eliminado]";
        }
        public override string ToString() =>
            $"[{fechaComentario:dd/MM/yyyy HH:mm}] {autor.GetNombre()}: {contenido}";
    }
}
