using Microsoft.EntityFrameworkCore;
using MinimalApiGestióndeAlquilerdeVehículos.Entidades;

namespace MinimalApiGestióndeAlquilerdeVehículos.Repositorios
{
    public class RepositorioClientes : IRepositorioClientes
    {
        private readonly ApplicationDbContext context;

        public RepositorioClientes(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task Actualizar(Cliente cliente)
        {
            context.Update(cliente);
            await context.SaveChangesAsync();   
        }

        public async Task Borrar(int id)
        {
            await context.Clientes.Where(x => x.Id== id).ExecuteDeleteAsync();
        }

        public async Task<int> Crear(Cliente cliente)
        {
            context.Add(cliente);
            await context.SaveChangesAsync();
            return cliente.Id;
        }

        public async Task<bool> Existe(int id)
        {
            return await context.Clientes.AnyAsync(e => e.Id == id);
        }

        public async Task<Cliente?> ObtenerPorId(int id)
        {
            return await context.Clientes.FirstOrDefaultAsync(x=>x.Id == id);
        }

        public async Task<List<Cliente>> ObtenerTodos()
        {
            return await context.Clientes.OrderBy(x=>x.Id).ToListAsync();
        }
    }
}
