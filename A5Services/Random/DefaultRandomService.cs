namespace Iryna501.A5Services.Random
{
    public class DefaultRandomService : IRandomService
    {
        private readonly System.Random _random = new();
        public string Otp(int length)
        {
            return string.Join("",
                new byte[length]
                .Select(_ => "0123456789"[_random.Next(10)])
            );
        }
    }

}
