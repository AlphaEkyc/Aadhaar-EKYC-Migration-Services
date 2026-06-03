using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IEkycContext
    {
        string KUACode { get; }
        string SUBKUACode { get; }
    }

}
