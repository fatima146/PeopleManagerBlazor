using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PeopleManager.Ui.Blazor.Services;

namespace PeopleManager.Ui.Blazor.Installers
{
    public static class AuthorizationInstaller
    {
        public static WebAssemblyHostBuilder InstallAuthorization(this WebAssemblyHostBuilder builder)
        {
            // Add authorization services here
            builder.Services.AddAuthorizationCore();
            builder.Services.AddCascadingAuthenticationState();

            builder.Services.AddScoped<AuthenticationStateProvider, TokenAuthenticationStateProvider>();

            return builder;
        }
    }
}
