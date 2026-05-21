using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OutputCaching;
using MinimalApiGestióndeAlquilerdeVehículos.DTOs;
using MinimalApiGestióndeAlquilerdeVehículos.Entidades;
using MinimalApiGestióndeAlquilerdeVehículos.Repositorios;
using Microsoft.AspNetCore.Authorization;

namespace MinimalApiGestióndeAlquilerdeVehículos.Endpoints
{
    public static class VehiculosEndPoints
    {
        public static RouteGroupBuilder MapVehiculos(this RouteGroupBuilder group)
        {
            group.MapPost("/", Crear);
            group.MapGet("/", ObtenerTodosAutorizado)
                 .CacheOutput(c => c.Expire(TimeSpan.FromSeconds(60)).Tag("vehiculo-get"));
            group.MapGet("/{id:int}", ObtenerPorId);
            group.MapPut("/{id:int}", ActualizarVehiculo);
            group.MapDelete("/{id:int}", BorrarVehiculo);
            group.MapGet("/obtenerPorNombre/{nombre}", ObtenerPorNombre);

            return group;
        }

        // 🔹 Crear vehículo
        static async Task<Created<VehiculoDTO>> Crear(CrearVehiculoDTO crearVehiculoDTO,
            IRepositorioVehiculos repositorio, IOutputCacheStore outputCacheStore, IMapper mapper)
        {
            var vehiculo = mapper.Map<Vehiculo>(crearVehiculoDTO);
            var id = await repositorio.Crear(vehiculo);
            await outputCacheStore.EvictByTagAsync("vehiculo-get", default);
            var vehiculoDTO = mapper.Map<VehiculoDTO>(vehiculo);
            return TypedResults.Created($"vehiculos/{id}", vehiculoDTO);
        }

        // 🔹 Actualizar vehículo
        static async Task<Results<NoContent, NotFound>> ActualizarVehiculo(int id, CrearVehiculoDTO crearVehiculoDTO,
            IRepositorioVehiculos repositorio, IOutputCacheStore outputCacheStore, IMapper mapper)
        {
            var vehiculo = await repositorio.ObtenerPorId(id);
            if (vehiculo is null) return TypedResults.NotFound();

            var vehiculoActualizar = mapper.Map<Vehiculo>(crearVehiculoDTO);
            vehiculoActualizar.Id = id;
            await repositorio.Actualizar(vehiculoActualizar);
            await outputCacheStore.EvictByTagAsync("vehiculo-get", default);
            return TypedResults.NoContent();
        }

        // 🔹 Borrar vehículo
        static async Task<Results<NoContent, NotFound>> BorrarVehiculo(int id,
            IRepositorioVehiculos repositorio, IOutputCacheStore outputCacheStore)
        {
            var vehiculo = await repositorio.ObtenerPorId(id);
            if (vehiculo is null) return TypedResults.NotFound();

            await repositorio.Borrar(id);
            await outputCacheStore.EvictByTagAsync("vehiculo-get", default);
            return TypedResults.NoContent();
        }

        // 🔹 Obtener todos (protegido con JWT)
       // [Authorize]
        static async Task<Ok<List<VehiculoDTO>>> ObtenerTodosAutorizado(IRepositorioVehiculos repositorio, IMapper mapper)
        {
            var vehiculos = await repositorio.ObtenerTodos();
            var vehiculosDTO = mapper.Map<List<VehiculoDTO>>(vehiculos);
            return TypedResults.Ok(vehiculosDTO);
        }

        // 🔹 Obtener por Id
        static async Task<Results<Ok<VehiculoDTO>, NotFound>> ObtenerPorId(int id, IRepositorioVehiculos repositorio, IMapper mapper)
        {
            var vehiculo = await repositorio.ObtenerPorId(id);
            if (vehiculo is null) return TypedResults.NotFound();

            var vehiculoDTO = mapper.Map<VehiculoDTO>(vehiculo);
            return TypedResults.Ok(vehiculoDTO);
        }

        // 🔹 Obtener por nombre
        static async Task<Ok<List<VehiculoDTO>>> ObtenerPorNombre(string nombre, IRepositorioVehiculos repositorio, IMapper mapper)
        {
            var vehiculos = await repositorio.ObtenerPorNombre(nombre);
            var vehiculosDTO = mapper.Map<List<VehiculoDTO>>(vehiculos);
            return TypedResults.Ok(vehiculosDTO);
        }
    }
}
