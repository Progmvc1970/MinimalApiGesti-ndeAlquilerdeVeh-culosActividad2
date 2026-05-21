using MinimalApiGestióndeAlquilerdeVehículos.Entidades;

namespace MinimalApiGestióndeAlquilerdeVehículos.Repositorios
{
    public interface IRepositorioAlquiler
    {
        Task Actualizar(Alquiler alquiler);
        Task Borrar(int id);
        Task<int> Crear(Alquiler alquiler);
        Task<bool> Existe(int id);
        Task<Alquiler?> ObtenerPorId(int id);
        Task<List<Alquiler>> ObtenerTodos();
    }
}