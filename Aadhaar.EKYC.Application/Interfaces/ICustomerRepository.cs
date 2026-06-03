using Aadhaar.EKYC.Domain.Entities;

public interface ICustomerRepository
{
    Task<long> InsertCustomerAsync(AdmCustomerManagement customer);

    Task InsertCustomerDocumentAsync(AdmCustomerUploadDocuments doc);
}