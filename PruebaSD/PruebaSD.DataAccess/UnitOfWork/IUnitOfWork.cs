
using PruebaSD.DataAccess.Repositories.Usuario;

namespace PruebaSD.DataAccess.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IUsuarioRepository UsuarioRepository { get; }
    Task<int> SaveChangesAsync();

    Task BeginTransactionAsync();

    Task CommitAsync();

    Task RollbackAsync();
}