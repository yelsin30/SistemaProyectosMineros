namespace SistemaProyectosMineros
{
    public class ProyectoMinero
    {
        public string Nombre { get; set; }
        public double InversionMillones { get; set; }
        public string Estado { get; set; }

        public ProyectoMinero(string nombre, double inversion, string estado)
        {
            Nombre = nombre;
            InversionMillones = inversion;
            Estado = estado;
        }

        public bool EsGranProyecto()
        {
            return InversionMillones >= 500;
        }
    }
}