using System.Security.Cryptography;
using System.Text;

namespace Iryna501.A5Services.Kdf
{
    public class PbKdf1Service : IKdfService
    {
        const int c = 3;        // количество итераций
        const int dkLen = 20;   // длина DK в символах
        public string Dk(string password, string salt)
        {
            string t = Hash(password + salt);
            for (int i = 0; i < c - 1; i++)
            {
                t = Hash(t);
            }
            return t[..dkLen]; // усечение до нужной длины
        }
        private static string Hash(string input) => Convert.ToHexString(
                    SHA1.HashData(Encoding.UTF8.GetBytes(input))
        );
    }

}
