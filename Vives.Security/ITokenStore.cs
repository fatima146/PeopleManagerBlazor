namespace Vives.Security
{
    public interface ITokenStore
    {
        public ValueTask<string?> GetToken();
        public ValueTask SetToken(string token);
        public ValueTask Clear();
    }
}
