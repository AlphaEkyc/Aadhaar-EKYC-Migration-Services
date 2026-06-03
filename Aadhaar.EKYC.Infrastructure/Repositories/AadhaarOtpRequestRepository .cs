using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Domain.Entities;
using Aadhaar.EKYC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Aadhaar.EKYC.Infrastructure.Repositories
{
    public class AadhaarOtpRequestRepository : IAadhaarOtpRequestRepository
    {
        private readonly EkycDbContext _dbContext;


        public AadhaarOtpRequestRepository(EkycDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(AadhaarOtpRequest request)
        {
             await _dbContext.AadhaarOtpRequests.AddAsync(request);
            //await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(AadhaarOtpRequest request)
        {
            _dbContext.AadhaarOtpRequests.Update(request);
           // await _dbContext.SaveChangesAsync();
        }

        public async Task<AadhaarOtpRequest?> GetByTransactionIdAsync(string transactionId)
        {
            return await _dbContext.AadhaarOtpRequests.FirstOrDefaultAsync(x=>x.TransactionId==transactionId);
        }

    }
}
