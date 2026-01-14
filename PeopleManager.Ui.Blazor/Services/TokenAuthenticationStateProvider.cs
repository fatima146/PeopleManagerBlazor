using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Vives.Security;

namespace PeopleManager.Ui.Blazor.Services
{
    public class TokenAuthenticationStateProvider(ITokenStore tokenStore): AuthenticationStateProvider
    {
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await tokenStore.GetToken();
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity());

            if (!string.IsNullOrWhiteSpace(token))
            {
                claimsPrincipal = GetClaimsPrincipal(token);
            }

            var state = new AuthenticationState(claimsPrincipal);
            NotifyAuthenticationStateChanged(Task.FromResult(state));

            return state;
        }

        private ClaimsPrincipal GetClaimsPrincipal(string token)
        {
            var jwtHandler = new JwtSecurityTokenHandler();

            var jwtToken = jwtHandler.ReadJwtToken(token);
            var claimsList = jwtToken.Claims.ToList();

            var email = jwtToken.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")
                ?.Value;

            if (!string.IsNullOrWhiteSpace(email))
            {
                claimsList.Add(new Claim(ClaimTypes.Name, email));
            }

            var identity = new ClaimsIdentity(claimsList, "Bearer");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            return claimsPrincipal;
        }
    }
}
