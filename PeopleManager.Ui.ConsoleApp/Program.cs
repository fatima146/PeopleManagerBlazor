using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PeopleManager.Dto.Requests;
using PeopleManager.Sdk;
using PeopleManager.Sdk.Extensions;
using PeopleManager.Ui.ConsoleApp.Settings;
using PeopleManager.Ui.ConsoleApp.Stores;
using Vives.Security;
using Vives.Services.Model;

// Build configuration

var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var configuration = builder.Build();

var apiSettings = configuration.GetSection(nameof(ApiSettings)).Get<ApiSettings>();
if (string.IsNullOrWhiteSpace(apiSettings?.BaseUrl))
{
    throw new InvalidOperationException("ApiSettings:BaseUrl configuration is missing.");
}

//Build service collection

var serviceCollection = new ServiceCollection();
serviceCollection.InstallApi(apiSettings.BaseUrl);
serviceCollection.AddScoped<ITokenStore, TokenStore>();

var serviceProvider = serviceCollection.BuildServiceProvider();

//Aanmelden in de IdentitySdk
var identitySdkService = serviceProvider.GetRequiredService<IdentitySdkService>();
var signInRequest = new SignInRequest
{
    Email = "bavo.ketels@vives.be",
    Password = "Test123$"
};
var authenticationResult = await identitySdkService.SignIn(signInRequest);
if (!authenticationResult.IsSuccess)
{
    Console.WriteLine("Sign in failed.");
    return;
}

//Bearer token opslaan in de TokenStore
var tokenStore = serviceProvider.GetRequiredService<ITokenStore>();
tokenStore.SetToken(authenticationResult.Token ?? string.Empty);

Console.WriteLine();
Console.WriteLine("=================================");
Console.WriteLine("PEOPLE");
Console.WriteLine("=================================");
Console.WriteLine();

//Ophalen van personen via anonieme gebruiker
var personSdkService = serviceProvider.GetRequiredService<PersonSdkService>();

var peopleResult = await personSdkService.Find(new Paging{Offset = 80, Limit = 60},"FunctionName, LastName desc, FirstName");
if (peopleResult.IsSuccess && peopleResult.Data is not null)
{
    foreach (var person in peopleResult.Data)
    {
        Console.WriteLine($"{person.Id}: {person.FirstName} {person.LastName} ({person.FunctionName})");
    }
    
    var countMessage =
        $"Retrieved {peopleResult.Data.Count()} records from {peopleResult.Paging.Limit} requested and a total of {peopleResult.TotalCount}, skipped {peopleResult.Paging.Offset}.";
    Console.WriteLine(countMessage);
    var sortMessage = $"Sorted by {peopleResult.Sorting}";
    Console.WriteLine(sortMessage);
}

Console.WriteLine();
Console.WriteLine("=================================");
Console.WriteLine("FUNCTIONS");
Console.WriteLine("=================================");
Console.WriteLine();
//Ophalen van personen via anonieme gebruiker
var functionSdkService = serviceProvider.GetRequiredService<FunctionSdkService>();

var functionResult = await functionSdkService.Find(new Paging(),"NumberOfPeople desc");
if (functionResult.IsSuccess && functionResult.Data is not null)
{
    foreach (var function in functionResult.Data)
    {
        Console.WriteLine($"{function.Id}: {function.Name} ({function.NumberOfPeople})");
    }
}

Console.WriteLine("=================================");


//Pause the execution
Console.ReadLine();