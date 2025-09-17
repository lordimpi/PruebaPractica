using PruebaSD.Common.Entities;

namespace PruebaSD.DataAccess.Repositories.Usuario;

public interface IUsuarioRepository
{
    Task<(IEnumerable<UsuarioEntity>, int TotalRegistros)> ListUsers(int pageNumber, int pageSize);
}