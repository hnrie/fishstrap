using System.Security.Cryptography;

namespace Bloxstrap.Utility
{
    public static class MD5Hash
    {
        public static string FromBytes(byte[] data)
        {
            return Stringify(MD5.HashData(data));
        }

        public static string FromFile(string filename)
        {
            using MD5 md5 = MD5.Create();
            using FileStream stream = File.OpenRead(filename);
            return Stringify(md5.ComputeHash(stream));
        }

        public static string FromString(string str)
        {
            return FromBytes(Encoding.UTF8.GetBytes(str));
        }

        public static string Stringify(byte[] hash)
        {
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
