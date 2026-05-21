using System.ComponentModel.DataAnnotations;

namespace MinimalApiGestióndeAlquilerdeVehículos.Entidades
{
    public class Cliente
    {
        public int Id{ get; set; }
        //[StringLength(50)]
        public string Nombre { get; set; } = null!;
        public string Documento {  get; set; }= null!;  
        public string Telefono { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
