using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    public  interface IAesDecryptor
    {
        byte[] Decrypt(byte[] encryptedpayload, byte[] key, byte[] iv);
    }
}
