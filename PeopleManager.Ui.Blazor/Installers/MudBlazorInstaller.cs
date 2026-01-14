using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

namespace PeopleManager.Ui.Blazor.Installers
{
    public static class MudBlazorInstaller
    {
        public static WebAssemblyHostBuilder InstallMudBlazor(this WebAssemblyHostBuilder builder)
        {
            builder.Services.AddMudServices();
            return builder;
        }
    }
}
