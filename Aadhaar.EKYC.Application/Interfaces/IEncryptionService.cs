using System;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IEncryptionService
    {
        string Encrypt(string data);
        string Decrypt(string encryptedData);
    }
}