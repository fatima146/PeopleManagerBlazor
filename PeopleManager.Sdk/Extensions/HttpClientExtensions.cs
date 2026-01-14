using System.Net.Http.Headers;

namespace PeopleManager.Sdk.Extensions
{
    public static class HttpClientExtensions
    {
        
        public static HttpClient AddAuthorization(this HttpClient httpClient, string? token)
        {
            httpClient.DefaultRequestHeaders.AddAuthorization(token);

            return httpClient;
        }

        public static void AddAuthorization(this HttpRequestHeaders headers, string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return;
            }

            if (headers.Contains("Authorization"))
            {
                headers.Remove("Authorization");
            }
            headers.Add("Authorization", $"Bearer {token}");
        }
    }
}
