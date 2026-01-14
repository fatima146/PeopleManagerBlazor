using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PeopleManager.Sdk.Extensions;
using PeopleManager.Ui.Blazor.DelegatingHandlers;
using PeopleManager.Ui.Blazor.Settings;
using PeopleManager.Ui.Blazor.Stores;
using Vives.Security;

namespace PeopleManager.Ui.Blazor.Installers
{
    public static class ApiInstaller
    {
        public static WebAssemblyHostBuilder InstallApi(this WebAssemblyHostBuilder builder)
        {
            var apiSettings = builder.Configuration.GetSection(nameof(ApiSettings)).Get<ApiSettings>();
            if (apiSettings is null)
            {
                throw new InvalidOperationException("Api Settings missing from configuration.");
            }

            builder.Services.AddScoped<UnauthorizedHandler>();

            builder.Services.InstallApi(apiSettings.BaseUrl, httpClientBuilder =>
            {
                httpClientBuilder.AddHttpMessageHandler<UnauthorizedHandler>();
            });

            builder.Services.AddScoped<ITokenStore, TokenStore>();

            return builder;
        }
    }
}
