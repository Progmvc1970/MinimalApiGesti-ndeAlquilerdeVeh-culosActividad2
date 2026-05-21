using AutoMapper;
using MinimalApiGestióndeAlquilerdeVehículos.DTOs;
using MinimalApiGestióndeAlquilerdeVehículos.Entidades;

namespace MinimalApiGestióndeAlquilerdeVehículos.Utilidades
{
    public class AutoMapperProfiles:Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<CrearClienteDTO, Cliente>();
            CreateMap<Cliente, ClienteDTO>();

            CreateMap<CrearVehiculoDTO, Vehiculo>();
            CreateMap<Vehiculo,VehiculoDTO>();
        }
    }
}
