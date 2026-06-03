using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    internal static class ByteSplitter
    {
        public static byte[][] Split(byte[] source, int firstLength)
        {
            if (source == null || source.Length < firstLength)
                throw new ArgumentException("Invalid byte array length");

            byte[] first = new byte[firstLength];
            byte[] second = new byte[source.Length - firstLength];

            Buffer.BlockCopy(source, 0, first, 0, firstLength);
            Buffer.BlockCopy(source, firstLength, second, 0, second.Length);

            return new[] { first, second };
        }
    }

}
