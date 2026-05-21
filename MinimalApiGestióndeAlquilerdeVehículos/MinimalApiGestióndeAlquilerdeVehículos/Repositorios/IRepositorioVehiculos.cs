using MinimalApiGestióndeAlquilerdeVehículos.Entidades;

namespace MinimalApiGestióndeAlquilerdeVehículos.Repositorios
{
    public interface IRepositorioVehiculos
    {
        Task Actualizar(Vehiculo vehiculo);
        Task Borrar(int id);
        Task<int> Crear(Vehiculo vehiculo);
        Task<bool> Existe(int id);
        Task<Vehiculo?> ObtenerPorId(int id);
        Task<List<Vehiculo>> ObtenerPorNombre(string marca);
        Task<List<Vehiculo>> ObtenerTodos();
    }
}