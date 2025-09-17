using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using PruebaSD.Bussiness.Service.Usuario;
using PruebaSD.Common.DTOs;
using PruebaSD.WebApi.Models;

namespace PruebaSD.WebApi.Controllers;

[Route("api/usuarios")]
[ApiController]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;
    private readonly ILogger<UsuariosController> _logger;
    private readonly IOutputCacheStore _outputCacheStore;
    private const string cacheTagUsuarios = "usuarios";

    public UsuariosController(IUsuarioService usuarioService, ILogger<UsuariosController> logger, IOutputCacheStore outputCacheStore)
    {
        _usuarioService = usuarioService;
        _logger = logger;
        _outputCacheStore = outputCacheStore;
    }

    [HttpGet(Name = "ListarUsuarios")]
    [OutputCache(PolicyName = "largo", Tags = [cacheTagUsuarios])]
    public async Task<ActionResult<PagedResponse<IEnumerable<UsuarioDTO>>>> ListarUsuarios(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        _logger.LogInformation("Solicitud recibida en GET /api/usuarios con paginación: page={Page}, size={Size}", pageNumber, pageSize);

        var (usuarios, totalRegistros) = await _usuarioService.ListUsersAsync(pageNumber, pageSize);

        if (usuarios == null || !usuarios.Any())
        {
            _logger.LogWarning("No se encontraron usuarios en la página {Page}", pageNumber);
            return NotFound(new PagedResponse<IEnumerable<UsuarioDTO>>(null!, pageNumber, pageSize, totalRegistros,
                false, "No se encontraron usuarios", 404));
        }

        _logger.LogInformation("Se retornaron {Count} usuarios de un total de {Total}", usuarios.Count(), totalRegistros);
        return Ok(new PagedResponse<IEnumerable<UsuarioDTO>>(usuarios, pageNumber, pageSize, totalRegistros));
    }

}