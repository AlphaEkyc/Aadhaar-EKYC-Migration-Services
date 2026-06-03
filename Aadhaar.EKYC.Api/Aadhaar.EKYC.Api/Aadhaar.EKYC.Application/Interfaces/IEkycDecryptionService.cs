using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IEkycDecryptionService
    {
        string DecryptEkycResponse(byte[] encryptedpayload);

    }
}
