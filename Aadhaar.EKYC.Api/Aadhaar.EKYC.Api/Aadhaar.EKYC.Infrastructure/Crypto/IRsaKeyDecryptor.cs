using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    public interface IRsaKeyDecryptor
    {
        byte[] DecryptSecretKey(byte[] encryptedSecretKey, byte[] padding, byte[] KeyIdentifier);

    }
}
