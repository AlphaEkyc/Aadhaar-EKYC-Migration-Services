using Aadhaar.EKYC.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IEkycTransactionLogRepository
    {
        Task AddAsync(EkycTransactionLog log, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);



    }
}
