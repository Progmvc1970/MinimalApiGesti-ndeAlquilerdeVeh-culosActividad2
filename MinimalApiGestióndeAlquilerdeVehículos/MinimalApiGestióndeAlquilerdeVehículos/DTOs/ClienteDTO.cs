namespace MinimalApiGestióndeAlquilerdeVehículos.DTOs
{
    public class ClienteDTO
    {
        public int id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Documento { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
