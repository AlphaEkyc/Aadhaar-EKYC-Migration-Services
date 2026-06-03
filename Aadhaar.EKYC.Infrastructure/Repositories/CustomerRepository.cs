using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Domain.Entities;
using Aadhaar.EKYC.Infrastructure.Persistence;

public class CustomerRepository : ICustomerRepository
{
    private readonly EkycDbContext _context;

    public CustomerRepository(EkycDbContext context)
    {
        _context = context;
    }

    public async Task<long> InsertCustomerAsync(AdmCustomerManagement customer)
    {
        _context.AdmCustomerManagement.Add(customer);

        await _context.SaveChangesAsync();

        return customer.CustomerDetailId;
    }

    public async Task InsertCustomerDocumentAsync(AdmCustomerUploadDocuments doc)
    {
        _context.AdmCustomerUploadDocuments.Add(doc);

        await _context.SaveChangesAsync();
    }
}