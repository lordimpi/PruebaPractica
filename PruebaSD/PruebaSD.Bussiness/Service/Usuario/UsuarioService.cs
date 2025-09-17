using Mapster;
using PruebaSD.Common.DTOs;
using PruebaSD.DataAccess.UnitOfWork;

namespace PruebaSD.Bussiness.Service.Usuario;

public class UsuarioService : IUsuarioService
{
    private readonly IUnitOfWork _unitOfWork;

    public UsuarioService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<(IEnumerable<UsuarioDTO> Usuarios, int TotalRegistros)> ListUsersAsync(int pageNumber, int pageSize)
    {
        var (items, totalRegistros) = await _unitOfWork.UsuarioRepository.ListUsers(pageNumber, pageSize);
        var dtos = items.Adapt<IEnumerable<UsuarioDTO>>();
        return (dtos, totalRegistros);
    }
}