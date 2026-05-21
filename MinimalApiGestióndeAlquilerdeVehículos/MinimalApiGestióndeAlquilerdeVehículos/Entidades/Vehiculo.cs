using Azure;

namespace MinimalApiGestióndeAlquilerdeVehículos.Entidades
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Marca { get; set; } = null!;
        public string Modelo { get; set; } = null!;
        public int Anio { get; set; }
        public string Placa { get; set; } = null!;
        public string Estado { get; set; } = null!;
        public decimal PrecioPorDia { get; set; }

       // public ICollection<Alquiler> Alquileres { get; set; } = null!;
    }
}
