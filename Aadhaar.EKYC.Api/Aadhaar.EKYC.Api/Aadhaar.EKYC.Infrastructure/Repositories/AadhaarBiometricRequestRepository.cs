using System;
using System.Collections.Generic;
using System.Text;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Domain.Entities;
using Aadhaar.EKYC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Aadhaar.EKYC.Infrastructure.Repositories
{
    public class AadhaarBiometricRequestRepository : IBiometricEkycRepository
    {
        private readonly EkycDbContext _context;
        public AadhaarBiometricRequestRepository(EkycDbContext DbContext)
        {
            _context = DbContext;

        }

        public async Task AddAsync(AadhaarBiometricRequest request)
        {
            await _context.AadhaarBiometricRequests.AddAsync(request);
            //await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
