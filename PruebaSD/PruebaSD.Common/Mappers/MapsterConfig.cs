
using PruebaSD.Common.DTOs;
using PruebaSD.Common.Entities;
using Mapster;

namespace PruebaSD.Common.Mappers;

public static class MapsterConfig
{
    public static void RegisterMappings()
    {
        MapeoUsuarios();
    }

    private static void MapeoUsuarios()
    {
        TypeAdapterConfig<UsuarioEntity, UsuarioDTO>.NewConfig().TwoWays();
    }
}