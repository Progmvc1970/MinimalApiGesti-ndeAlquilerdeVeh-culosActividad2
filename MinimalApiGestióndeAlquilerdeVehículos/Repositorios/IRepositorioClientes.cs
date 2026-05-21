using MinimalApiGestióndeAlquilerdeVehículos.Entidades;

namespace MinimalApiGestióndeAlquilerdeVehículos.Repositorios
{
    public interface IRepositorioClientes
    {
        Task<List<Cliente>> ObtenerTodos();
        Task<Cliente?> ObtenerPorId(int id);
        Task<int> Crear(Cliente cliente);
        Task<bool> Existe(int id);
        Task Actualizar(Cliente cliente);
        Task Borrar(int id);
    }
}
