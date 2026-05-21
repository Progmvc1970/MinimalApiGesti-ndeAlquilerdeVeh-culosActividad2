namespace MinimalApiGestióndeAlquilerdeVehículos.DTOs
{
    public class VehiculoDTO
    {
        public int Id { get; set; }
        public string Marca { get; set; } = null!;
        public string Modelo { get; set; } = null!;
        public int Ano { get; set; }
        public string Placa { get; set; } = null!;
        public string Estado { get; set; } = null!;
        public decimal PrecioPorDia { get; set; }
    }
}
