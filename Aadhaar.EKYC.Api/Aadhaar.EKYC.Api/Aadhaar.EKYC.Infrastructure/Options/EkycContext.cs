using System;
using System.Collections.Generic;
using System.Text;
using Aadhaar.EKYC.Application.Interfaces;
using Microsoft.Extensions.Options;
namespace Aadhaar.EKYC.Infrastructure.Options
{
    public class EkycContext : IEkycContext
    {
        
            private readonly UidaiOptions _options;

            public EkycContext(IOptions<UidaiOptions> options)
            {
                _options = options.Value;
            }

            public string KUACode => _options.KUACode;
            public string SUBKUACode => _options.SUBKUACode;
        }

    }

