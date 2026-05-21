
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OutputCaching;
using MinimalApiGestióndeAlquilerdeVehículos.DTOs;
using MinimalApiGestióndeAlquilerdeVehículos.Entidades;
using MinimalApiGestióndeAlquilerdeVehículos.Repositorios;

namespace MinimalApiGestióndeAlquilerdeVehículos.Endpoints
{
    public static class ClientesEndPoints
    {
        public static RouteGroupBuilder MapClientes(this RouteGroupBuilder group)
        {
            //inicio endpoint
            group.MapGet("/", ObtenerClientes).CacheOutput(c => c.Expire(TimeSpan.FromSeconds(60)).Tag("clientes-get"));
            group.MapGet("/{id:int}", ObtenerClientePorId).CacheOutput(c => c.Expire(TimeSpan.FromSeconds(15)));
            group.MapPost("/", CreateCliente);
            group.MapPut("/{id:int}", ActualizarCliente);
            group.MapDelete("/{id:int}", BorrarCliente);
//fin endpoint
            return group;
        }

        //metodos

        static async Task<Ok<List<Cliente>>> ObtenerClientes(IRepositorioClientes repositorio)
        {
            var clientes = await repositorio.ObtenerTodos();
           // var clienteDTO = mapper.Map<List<ClienteDTO>>(clientes);  
            return TypedResults.Ok(clientes);
        }

        static async Task<Results<Ok<Cliente>, NotFound>> ObtenerClientePorId(IRepositorioClientes repositorio,
            int id)
        {
            var cliente = await repositorio.ObtenerPorId(id);

            if (cliente is null)
            {
                return TypedResults.NotFound();
            }

            //var clienteDTO = mapper.Map<ClienteDTO>(cliente);

            return TypedResults.Ok(cliente);
        }

        static async Task<Created<Cliente>> CreateCliente(Cliente cliente, IRepositorioClientes repositorio,
            IOutputCacheStore outputCacheStore)
        {
            //var cliente = mapper.Map<Cliente>(crearClienteDTO);

            var id = await repositorio.Crear(cliente);
            await outputCacheStore.EvictByTagAsync("clientes-get", default);

            //var clienteDTO = mapper.Map<ClienteDTO>(cliente);

            return TypedResults.Created($"/clientes", cliente);
        }



        static async Task<Results<NoContent, NotFound>> ActualizarCliente(int id, Cliente cliente ,
            IRepositorioClientes repositorio,IOutputCacheStore outputCacheStore)
        {
            var existe = await repositorio.Existe(id);

            if (!existe)
            {
                return TypedResults.NotFound();
            }

            //var cliente = mapper.Map<Cliente>(crearClienteDTO);
            //cliente.id= id;

            await repositorio.Actualizar(cliente);
            await outputCacheStore.EvictByTagAsync("clientes-get", default);
            return TypedResults.NotFound();
        }

        static async Task<Results<NoContent, NotFound>> BorrarCliente(int id, IRepositorioClientes repositorio,
            IOutputCacheStore outputCacheStore)
        {
            var existe = await repositorio.Existe(id);

            if (!existe)
            {
                return TypedResults.NotFound();
            }

            await repositorio.Borrar(id);
            await outputCacheStore.EvictByTagAsync("clientes-get", default);
            return TypedResults.NotFound();
        }


        //fin metodos
    }
}
