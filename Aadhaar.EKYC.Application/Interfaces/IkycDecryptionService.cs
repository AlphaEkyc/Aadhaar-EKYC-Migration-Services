using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IkycDecryptionService
    {

        string DecryptKycResponse(byte[] encryptedblock);
        

        

    }
}
