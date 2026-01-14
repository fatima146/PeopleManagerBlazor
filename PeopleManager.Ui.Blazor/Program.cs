using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PeopleManager.Ui.Blazor;
using PeopleManager.Ui.Blazor.Installers;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder
    .InstallApi()
    .InstallAuthorization()
    .InstallBlazored()
    .InstallMudBlazor();



await builder.Build().RunAsync();
