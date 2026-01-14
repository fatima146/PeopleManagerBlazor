using System.Net;
using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;
using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using Vives.Services.Model;
using Vives.Services.Model.Extensions;

namespace PeopleManager.Sdk
{
    public class PersonSdkService(IHttpClientFactory httpClientFactory)
    {
        //Find
        public async Task<PagedServiceResult<PersonResult>> Find(Paging paging, string? sorting = null)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = "/api/people";

            route = QueryHelpers.AddQueryString(route, "offset", paging.Offset.ToString());
            route = QueryHelpers.AddQueryString(route, "limit", paging.Limit.ToString());

            if (!string.IsNullOrWhiteSpace(sorting))
            {
                route = QueryHelpers.AddQueryString(route, "sorting", sorting);
            }

            var response = await httpClient.GetAsync(route);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<PagedServiceResult<PersonResult>>();

            return result ?? new PagedServiceResult<PersonResult>().NoContent();
        }

        //Get
        public async Task<PersonResult?> Get(int id)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/people/{id}";

            var response = await httpClient.GetAsync(route);
            
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return null;
            }

            response.EnsureSuccessStatusCode(); ;

            var result = await response.Content.ReadFromJsonAsync<PersonResult>();

            return result;
        }

        //Create
        public async Task<ServiceResult<PersonResult>> Create(PersonRequest request)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = "/api/people";

            var response = await httpClient.PostAsJsonAsync(route, request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ServiceResult<PersonResult>>();

            return result ?? new ServiceResult<PersonResult>().NoContent();
        }

        //Update
        public async Task<ServiceResult<PersonResult>> Update(int id, PersonRequest request)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/people/{id}";

            var response = await httpClient.PutAsJsonAsync(route, request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ServiceResult<PersonResult>>();

            return result ?? new ServiceResult<PersonResult>().NoContent();
        }

        //Delete
        public async Task<ServiceResult> Delete(int id)
        {
            var httpClient = httpClientFactory.CreateClient("PeopleManagerApi");
            var route = $"/api/people/{id}";

            var response = await httpClient.DeleteAsync(route);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ServiceResult>();

            return result ?? new ServiceResult().NoContent();
        }
    }
}
