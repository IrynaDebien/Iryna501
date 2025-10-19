using System.Security.Cryptography;
using System.Text;

namespace Iryna501.A5Services.Kdf
{
    public class PbKdf2Service : IKdfService
    {
        const int Iterations = 100_000;
        const int DkLen = 20;

        public string Dk(string password, string salt)
        {
            var saltBytes = Encoding.UTF8.GetBytes(salt);
            var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
            var dkBytes = pbkdf2.GetBytes(DkLen);
            return Convert.ToHexString(dkBytes);
        }
    }

}
