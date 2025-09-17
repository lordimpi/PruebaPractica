using Microsoft.EntityFrameworkCore;
using PruebaSD.Common.Entities;
using PruebaSD.DataAccess.Data;

namespace PruebaSD.DataAccess.Repositories.Usuario;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _appDbContext;

    public UsuarioRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
    public async Task<(IEnumerable<UsuarioEntity>, int TotalRegistros)> ListUsers(int pageNumber, int pageSize)
    {
        var query = _appDbContext.Usuarios.AsQueryable();

        var totalRegistros = await query.CountAsync();

        var usuarios = await query
            .OrderBy(u => u.UsuId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (usuarios, totalRegistros);
    }
}