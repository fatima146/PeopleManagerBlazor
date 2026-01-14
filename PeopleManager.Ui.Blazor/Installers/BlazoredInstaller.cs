using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace PeopleManager.Ui.Blazor.Installers
{
    public static class BlazoredInstaller
    {
        public static WebAssemblyHostBuilder InstallBlazored(this WebAssemblyHostBuilder builder)
        {
            builder.Services.AddBlazoredLocalStorage();
            return builder;
        }
    }
}
