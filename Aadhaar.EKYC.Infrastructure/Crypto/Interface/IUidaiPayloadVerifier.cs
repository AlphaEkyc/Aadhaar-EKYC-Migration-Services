using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Crypto.Interface
{
    public interface IUidaiPayloadVerifier
    {
        byte[] Process(byte[] encrypteddata);

        byte[] VerifyAndExtractPayLoad(byte[] decryptedData);
    }
}
