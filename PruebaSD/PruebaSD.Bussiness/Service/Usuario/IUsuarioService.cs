using PruebaSD.Common.DTOs;

namespace PruebaSD.Bussiness.Service.Usuario;

public interface IUsuarioService
{
    Task<(IEnumerable<UsuarioDTO> Usuarios, int TotalRegistros)> ListUsersAsync(int pageNumber, int pageSize);
}