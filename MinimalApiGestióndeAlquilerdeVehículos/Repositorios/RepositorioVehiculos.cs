using Microsoft.EntityFrameworkCore;
using MinimalApiGestióndeAlquilerdeVehículos.Entidades;
//using MinimalApiGestióndeAlquilerdeVehículos.Migrations;

namespace MinimalApiGestióndeAlquilerdeVehículos.Repositorios
{
    public class RepositorioVehiculos : IRepositorioVehiculos
    {
        private readonly ApplicationDbContext context;

        public RepositorioVehiculos(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Vehiculo>> ObtenerTodos()
        {
            return await context.Vehiculos.OrderBy(a => a.Marca).ToListAsync();
        }

        public async Task<Vehiculo?> ObtenerPorId(int id)
        {
            return await context.Vehiculos.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<int> Crear(Vehiculo vehiculo)
        {
            context.Add(vehiculo);
            await context.SaveChangesAsync();
            return vehiculo.Id;
        }

        public async Task<bool> Existe(int id)
        {
            return await context.Vehiculos.AnyAsync(a => a.Id == id);
        }

        public async Task Actualizar(Vehiculo vehiculo)
        {
            context.Update(vehiculo);
            await context.SaveChangesAsync();
        }

        public async Task Borrar(int id)
        {
            await context.Vehiculos.Where(a => a.Id == id).ExecuteDeleteAsync();
        }

        public async Task<List<Vehiculo>> ObtenerPorNombre(string marca)
        {
            return await context.Vehiculos.Where(a => a.Marca.Contains(marca)).OrderBy(a=>a.Marca).ToListAsync();
        }


    }
}
