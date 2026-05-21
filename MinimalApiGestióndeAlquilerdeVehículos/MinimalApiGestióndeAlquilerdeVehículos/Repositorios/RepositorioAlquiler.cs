using Microsoft.EntityFrameworkCore;
using MinimalApiGestióndeAlquilerdeVehículos.Entidades;

namespace MinimalApiGestióndeAlquilerdeVehículos.Repositorios
{
    public class RepositorioAlquiler : IRepositorioAlquiler
    {
        private readonly ApplicationDbContext context;
        

        public RepositorioAlquiler(ApplicationDbContext context)
        {
            this.context = context;
            
        }

        public async Task<List<Alquiler>> ObtenerTodos()
        {
            return await context.Alquileres.OrderBy(a => a.Id).ToListAsync();
        }

        public async Task<Alquiler?> ObtenerPorId(int id)
        {
            return await context.Alquileres.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<int> Crear(Alquiler alquiler)
        {
            context.Add(alquiler);
            await context.SaveChangesAsync();
            return alquiler.Id;
        }

        public async Task<bool> Existe(int id)
        {
            return await context.Alquileres.AnyAsync(a => a.Id == id);
        }

        public async Task Actualizar(Alquiler alquiler)
        {
            context.Update(alquiler);
            await context.SaveChangesAsync();
        }

        public async Task Borrar(int id)
        {
            await context.Alquileres.Where(a => a.Id == id).ExecuteDeleteAsync();
        }

    }
}
