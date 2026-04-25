using System;
using System.Collections.Generic;
using System.Text;
using SyncTeamProjectHub.Enums;
namespace SyncTeamProjectHub.Models
{
    public class Progreso
    {
        private string idProgreso;
        private double porcentajeGeneral;
        private int totalTareas;
        private int tareasPendientes;
        private int tareasEnProgreso;
        private int tareasCompletadas;
        private int tareasRetrasadas;
        private Proyecto proyecto;
        public Progreso()
        {
            idProgreso = string.Empty;
            porcentajeGeneral = 0.0;
            totalTareas = 0;
            tareasPendientes = 0;
            tareasEnProgreso = 0;
            tareasCompletadas = 0;
            tareasRetrasadas = 0;
            proyecto = new Proyecto();
        }
        public Progreso(string idProgreso, double porcentajeGeneral, int totalTareas,
                        int tareasPendientes, int tareasEnProgreso,
                        int tareasCompletadas, int tareasRetrasadas, Proyecto proyecto)
        {
            this.idProgreso = idProgreso;
            this.porcentajeGeneral = porcentajeGeneral;
            this.totalTareas = totalTareas;
            this.tareasPendientes = tareasPendientes;
            this.tareasEnProgreso = tareasEnProgreso;
            this.tareasCompletadas = tareasCompletadas;
            this.tareasRetrasadas = tareasRetrasadas;
            this.proyecto = proyecto;
        }
        public string GetIdProgreso() => idProgreso;
        public void SetIdProgreso(string idProgreso) => this.idProgreso = idProgreso;
        public double GetPorcentajeGeneral() => porcentajeGeneral;
        public void SetPorcentajeGeneral(double porcentajeGeneral) => this.porcentajeGeneral = porcentajeGeneral;
        public int GetTotalTareas() => totalTareas;
        public void SetTotalTareas(int totalTareas) => this.totalTareas = totalTareas;
        public int GetTareasPendientes() => tareasPendientes;
        public void SetTareasPendientes(int tareasPendientes) => this.tareasPendientes = tareasPendientes;
        public int GetTareasEnProgreso() => tareasEnProgreso;
        public void SetTareasEnProgreso(int tareasEnProgreso) => this.tareasEnProgreso = tareasEnProgreso;
        public int GetTareasCompletadas() => tareasCompletadas;
        public void SetTareasCompletadas(int tareasCompletadas) => this.tareasCompletadas = tareasCompletadas;
        public int GetTareasRetrasadas() => tareasRetrasadas;
        public void SetTareasRetrasadas(int tareasRetrasadas) => this.tareasRetrasadas = tareasRetrasadas;
        public Proyecto GetProyecto() => proyecto;
        public void SetProyecto(Proyecto proyecto) => this.proyecto = proyecto;
        public void ActualizarMetricas(List<Tarea> tareas)
        {
            totalTareas = tareas.Count;
            tareasPendientes = 0;
            tareasEnProgreso = 0;
            tareasCompletadas = 0;
            tareasRetrasadas = 0;
            foreach (var t in tareas)
            {
                switch (t.GetEstadoTarea())
                {
                    case EstadoTarea.Pendiente: tareasPendientes++; break;
                    case EstadoTarea.EnProgreso: tareasEnProgreso++; break;
                    case EstadoTarea.Completada: tareasCompletadas++; break;
                    case EstadoTarea.Retrasada: tareasRetrasadas++; break;
                }
            }
            porcentajeGeneral = totalTareas == 0
                ? 0.0
                : Math.Round((double)tareasCompletadas / totalTareas * 100, 2);
        }
        public string VisualizarResumen()
        {
            var sb = new StringBuilder();
            sb.AppendLine("════════════════════════════════════════");
            sb.AppendLine($"  DASHBOARD DE PROGRESO — {proyecto.GetNombre()}");
            sb.AppendLine("════════════════════════════════════════");
            sb.AppendLine($"  Progreso general : {porcentajeGeneral:F1}%");
            sb.AppendLine($"  Total de tareas  : {totalTareas}");
            sb.AppendLine($"  Completadas      : {tareasCompletadas}");
            sb.AppendLine($"  En Progreso      : {tareasEnProgreso}");
            sb.AppendLine($"  Pendientes       : {tareasPendientes}");
            sb.AppendLine($"  Retrasadas       : {tareasRetrasadas}");
            sb.AppendLine("════════════════════════════════════════");
            return sb.ToString();
        }
        public override string ToString() =>
            $"Progreso [{proyecto.GetNombre()}] — {porcentajeGeneral:F1}% | " +
            $"Total: {totalTareas} | Completadas: {tareasCompletadas} | Retrasadas: {tareasRetrasadas}";
    }
}
