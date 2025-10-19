namespace Iryna501.A5Services.Kdf
{
    public interface IKdfService
    {
        string Dk(string password, string salt); // Derived Key

    }
}
