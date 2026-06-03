using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.Common
{
    public static class TransactionIdGenerator
    {
        public static string Generate()
        {
            return
             DateTime.Now.ToString("yyyyMMddTHHmmssfff") +
             Guid.NewGuid().ToString().Substring(1, 4);
        }

    }

    //public static class UidaiConstants
    //{
    //    public const string SubKuaCode = "STGCGCL001"; // your actual SUBKUA
    //}
}
