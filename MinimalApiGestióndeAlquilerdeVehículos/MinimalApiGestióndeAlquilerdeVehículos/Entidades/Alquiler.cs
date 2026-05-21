namespace MinimalApiGestióndeAlquilerdeVehículos.Entidades
{
    public class Alquiler
    {
        public int Id { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = null!;

        public int VehiculoId { get; set; }
        public int ClienteId { get; set; }
        //public Vehiculo Vehiculo { get; set; } = null!;
    }
}
