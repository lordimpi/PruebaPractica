
using PruebaSD.DataAccess.Data;
using Microsoft.EntityFrameworkCore.Storage;
using PruebaSD.DataAccess.UnitOfWork;
using PruebaSD.DataAccess.Repositories.Usuario;

namespace PruebaSD.DataAccess.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _currentTransaction;

        public IUsuarioRepository UsuarioRepository { get; }

        public UnitOfWork(AppDbContext context, IUsuarioRepository usuarioRepository)
        {
            _context = context;
            UsuarioRepository = usuarioRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _currentTransaction ??= await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.CommitAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public async Task RollbackAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.RollbackAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public void Dispose()
        {
            _currentTransaction?.Dispose();
            _context?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}