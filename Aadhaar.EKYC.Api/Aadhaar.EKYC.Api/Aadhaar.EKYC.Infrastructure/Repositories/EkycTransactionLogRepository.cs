using System;
using System.Collections.Generic;
using System.Text;
using Aadhaar.EKYC.Domain.Entities;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Infrastructure.Persistence;

namespace Aadhaar.EKYC.Infrastructure.Repositories
{
    public class EkycTransactionLogRepository : IEkycTransactionLogRepository
    {
        private readonly EkycDbContext _context;

        public EkycTransactionLogRepository(EkycDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(EkycTransactionLog log, CancellationToken ct = default)
        {
            await _context.EkycTransactionLogs.AddAsync(log, ct);
        }


        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await _context.SaveChangesAsync(ct);
        }
    }
}
