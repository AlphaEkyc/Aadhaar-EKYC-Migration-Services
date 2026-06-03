namespace Aadhaar.EKYC.Infrastructure.Crypto.Helper
{
    public static class PublicKeyExtractor
    {
        public static byte[] GetPublicKeyInfo(byte[] publicKeyBlock)
        {
            if (publicKeyBlock == null || publicKeyBlock.Length == 0)
                throw new ArgumentException("Public key block is empty");

            using var mem = new MemoryStream(publicKeyBlock);
            using var reader = new BinaryReader(mem);

            reader.ReadByte(); // SEQUENCE
            ReadLength(reader);

            reader.ReadByte(); // SEQUENCE
            ReadLength(reader);

            reader.ReadByte(); // OID
            ReadLength(reader);
            reader.ReadBytes(9);

            reader.ReadByte(); // NULL

            reader.ReadByte(); // BIT STRING
            ReadLength(reader);
            reader.ReadByte(); // unused bits

            reader.ReadByte(); // SEQUENCE
            ReadLength(reader);

            reader.ReadByte(); // INTEGER (modulus)
            int modulusLength = ReadLength(reader);

            return reader.ReadBytes(modulusLength);
        }

        private static int ReadLength(BinaryReader reader)
        {
            int length = reader.ReadByte();
            if ((length & 0x80) == 0)
                return length;

            int byteCount = length & 0x7F;
            byte[] bytes = reader.ReadBytes(byteCount);

            int result = 0;
            foreach (byte b in bytes)
                result = (result << 8) | b;

            return result;
        }
    }
}
