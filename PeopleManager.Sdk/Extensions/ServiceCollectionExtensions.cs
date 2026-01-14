using Microsoft.Extensions.DependencyInjection;
using PeopleManager.Sdk.DelegatingHandlers;

namespace PeopleManager.Sdk.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Installs the PeopleManager API SDK services into the IServiceCollection with the specified base string Uri.
        /// </summary>
        /// <param name="services"></param>
        /// <param name="baseUrl"></param>
        /// <param name="addHandlers"></param>
        /// <returns></returns>
        public static IServiceCollection InstallApi(this IServiceCollection services, string baseUrl, Action<IHttpClientBuilder>? addHandlers = null)
        {
            return services.InstallApi(new Uri(baseUrl), addHandlers);
        }

        /// <summary>
        /// Installs the PeopleManager API SDK services into the IServiceCollection with the specified base Uri.
        /// </summary>
        /// <param name="services"></param>
        /// <param name="baseUri"></param>
        /// <param name="addHandlers"></param>
        /// <returns></returns>
        public static IServiceCollection InstallApi(this IServiceCollection services, Uri baseUri, Action<IHttpClientBuilder>? addHandlers = null)
        {
            services.AddScoped<AuthorizationHandler>();

            var httpClientBuilder = services.AddHttpClient("PeopleManagerApi", client =>
            {
                client.BaseAddress = baseUri;
            }).AddHttpMessageHandler<AuthorizationHandler>();

            
            addHandlers?.Invoke(httpClientBuilder);
            

            services.AddScoped<FunctionSdkService>();
            services.AddScoped<IdentitySdkService>();
            services.AddScoped<PersonSdkService>();

            return services;
        }
    }
}
