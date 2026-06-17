using System.Collections.Generic;
using System.Linq;

namespace SistemaProyectosMineros
{
    public class CarteraService
    {
        private List<ProyectoMinero> proyectos = new List<ProyectoMinero>();

        public void AgregarProyecto(ProyectoMinero p) => proyectos.Add(p);

        public double TotalInversion() => proyectos.Sum(p => p.InversionMillones);

        public int TotalProyectos() => proyectos.Count;

        public List<ProyectoMinero> ObtenerGrandesProyectos()
            => proyectos.Where(p => p.EsGranProyecto()).ToList();
    }
}