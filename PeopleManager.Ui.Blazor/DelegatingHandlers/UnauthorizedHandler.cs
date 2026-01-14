using System.Net;
using Microsoft.AspNetCore.Components;

namespace PeopleManager.Ui.Blazor.DelegatingHandlers
{
    public class UnauthorizedHandler(NavigationManager navigationManager): DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            
            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                navigationManager.NavigateTo(AppRoutes.Account.SignIn);
            }

            return response;
        }
    }
}
