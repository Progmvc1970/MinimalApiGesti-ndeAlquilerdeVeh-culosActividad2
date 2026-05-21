namespace MinimalApiGestióndeAlquilerdeVehículos.DTOs
{
    public class CrearClienteDTO
    {
        public string Nombre { get; set; } = null!;
        public string Documento { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
