using Blazored.LocalStorage;
using Vives.Security;

namespace PeopleManager.Ui.Blazor.Stores
{
    public class TokenStore(ILocalStorageService localStorageService): ITokenStore
    {

        private const string BearerStorageKey = "BearerToken";
        public ValueTask<string?> GetToken()
        {
            return localStorageService.GetItemAsStringAsync(BearerStorageKey);
        }

        public ValueTask SetToken(string token)
        {
            return localStorageService.SetItemAsStringAsync(BearerStorageKey, token);
        }

        public ValueTask Clear()
        {
            return localStorageService.RemoveItemAsync(BearerStorageKey);
        }
    }
}
