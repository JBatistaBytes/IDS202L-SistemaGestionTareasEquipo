using System.Collections.Generic;
namespace SyncTeamProjectHub.Models
{
    public class Equipo
    {
        private string idEquipo;
        private string nombre;
        private int cantidadMinimaIntegrantes;
        public Equipo()
        {
            idEquipo = string.Empty;
            nombre = string.Empty;
            cantidadMinimaIntegrantes = 5;
        }
        public Equipo(string idEquipo, string nombre, int cantidadMinimaIntegrantes)
        {
            this.idEquipo = idEquipo;
            this.nombre = nombre;
            this.cantidadMinimaIntegrantes = cantidadMinimaIntegrantes;
        }
        public string GetIdEquipo() => idEquipo;
        public void SetIdEquipo(string idEquipo) => this.idEquipo = idEquipo;
        public string GetNombre() => nombre;
        public void SetNombre(string nombre) => this.nombre = nombre;
        public int GetCantidadMinimaIntegrantes() => cantidadMinimaIntegrantes;
        public void SetCantidadMinimaIntegrantes(int cantidadMinimaIntegrantes) => this.cantidadMinimaIntegrantes = cantidadMinimaIntegrantes;
        public void AgregarIntegrante(EquipoXUsuario equipoXUsuario)
        {
            equipoXUsuario.SetActivo(true);
        }
        public void RemoverIntegrante(EquipoXUsuario equipoXUsuario)
        {
            equipoXUsuario.DesasociarUsuarioDeEquipo();
        }
        public bool ValidarMinimoIntegrantes(List<EquipoXUsuario> integrantes)
        {
            int activos = 0;
            foreach (var item in integrantes)
                if (item.GetActivo()) activos++;
            return activos >= cantidadMinimaIntegrantes;
        }
        public List<EquipoXUsuario> ObtenerIntegrantes(List<EquipoXUsuario> integrantes)
        {
            var activos = new List<EquipoXUsuario>();
            foreach (var item in integrantes)
                if (item.GetActivo()) activos.Add(item);
            return activos;
        }
        public override string ToString() =>
            $"Equipo [{idEquipo}] '{nombre}' | Mínimo integrantes: {cantidadMinimaIntegrantes}";
    }
}
