//using System;
//using System.Collections.Generic;
//using System.Text;
//using Aadhaar.EKYC.Application.Interfaces;
//using Microsoft.EntityFrameworkCore.Storage;
//using Microsoft.EntityFrameworkCore.Storage;
//namespace Aadhaar.EKYC.Infrastructure.Persistence
//{
//    public class EfUnitOfWork : IUnitOfWork
//    {
//        private readonly EkycDbContext _context;
//        private IDbContextTransaction? _transaction;

//        public EfUnitOfWork(EkycDbContext context)
//        {
//            _context = context;
//        }

//        public async Task BeginAsync(CancellationToken ct = default)
//        {
//            if (_transaction != null)
//                return;

//            _transaction = await _context.Database.BeginTransactionAsync(ct);

//        }

//        public async Task CommitAsync(CancellationToken ct = default)
//        {
//            if (_transaction == null)
//                return;

//            await _transaction.CommitAsync(ct);
//            await _transaction.DisposeAsync();
//            _transaction = null;
//        }

//        public async Task RollbackAsync(CancellationToken ct = default)
//        {
//            if (_transaction == null)
//                return;

//            await _transaction.RollbackAsync(ct);
//            await _transaction.DisposeAsync();
//            _transaction = null;
//        }
//    }
//}
using System;
using System.Threading;
using System.Threading.Tasks;
using Aadhaar.EKYC.Application.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace Aadhaar.EKYC.Infrastructure.Persistence
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly EkycDbContext _context;
        private IDbContextTransaction? _transaction;

        public EfUnitOfWork(EkycDbContext context)
        {
            _context = context;
        }

        public async Task BeginAsync(CancellationToken ct = default)
        {
            if (_transaction != null)
                return;

            _transaction = await _context.Database.BeginTransactionAsync(ct);
        }
        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await _context.SaveChangesAsync(ct);
        }

        public async Task CommitAsync(CancellationToken ct = default)
        {
            if (_transaction == null)
                return;

            await _context.SaveChangesAsync(ct);

            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task RollbackAsync(CancellationToken ct = default)
        {
            if (_transaction == null)
                return;

            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}