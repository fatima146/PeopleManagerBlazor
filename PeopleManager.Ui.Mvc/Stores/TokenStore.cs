using Vives.Security;

namespace PeopleManager.Ui.Mvc.Stores
{
    public class TokenStore(IHttpContextAccessor httpContextAccessor) : ITokenStore
    {
        public ValueTask<string?> GetToken()
        {
            string? token = null;
            if (httpContextAccessor.HttpContext is null)
            {
                return ValueTask.FromResult(token);
            }

            httpContextAccessor.HttpContext.Request.Cookies.TryGetValue("JwtToken", out string? cookieToken);
            
            return ValueTask.FromResult(cookieToken);
        }

        public ValueTask SetToken(string token)
        {
            if (httpContextAccessor.HttpContext is null)
            {
                return ValueTask.CompletedTask;
            }

            if (httpContextAccessor.HttpContext.Request.Cookies.ContainsKey("JwtToken"))
            {
                httpContextAccessor.HttpContext.Response.Cookies.Delete("JwtToken");
            }

            httpContextAccessor.HttpContext.Response.Cookies.Append("JwtToken", token,
                new CookieOptions { HttpOnly = true });

            return ValueTask.CompletedTask;
        }

        public ValueTask Clear()
        {
            if (httpContextAccessor.HttpContext is not null
                && httpContextAccessor.HttpContext.Request.Cookies.ContainsKey("JwtToken"))
            {
                httpContextAccessor.HttpContext.Response.Cookies.Delete("JwtToken");
            }

            return ValueTask.CompletedTask;
        }
    }
}
