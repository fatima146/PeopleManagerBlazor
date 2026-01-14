using Vives.Security;

namespace PeopleManager.Ui.ConsoleApp.Stores
{
    public class TokenStore: ITokenStore
    {
        private static string? Token { get; set; }

        public ValueTask<string?> GetToken()
        {
            return ValueTask.FromResult(Token);
        }

        public ValueTask SetToken(string token)
        {
            Token = token;
            return ValueTask.CompletedTask;
        }

        public ValueTask Clear()
        {
            Token = null;
            return ValueTask.CompletedTask;
        }
    }
}
