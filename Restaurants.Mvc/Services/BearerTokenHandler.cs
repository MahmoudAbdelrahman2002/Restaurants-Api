using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Restaurants.Mvc.Models;

namespace Restaurants.Mvc.Services;

public class BearerTokenHandler(ISessionAuthService auth, IHttpClientFactory httpClientFactory) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        AttachToken(request, auth.AccessToken);

        var response = await base.SendAsync(request, cancellationToken);
        if (response.StatusCode != HttpStatusCode.Unauthorized || string.IsNullOrEmpty(auth.RefreshToken))
        {
            return response;
        }

        response.Dispose();
        if (!await TryRefreshAsync(cancellationToken))
        {
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }

        var retry = await CloneAsync(request);
        AttachToken(retry, auth.AccessToken);
        return await base.SendAsync(retry, cancellationToken);
    }

    private async Task<bool> TryRefreshAsync(CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient("ApiRaw");
        var response = await client.PostAsJsonAsync(
            "api/identity/refresh",
            new { refreshToken = auth.RefreshToken },
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        var body = await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken: cancellationToken);
        if (body is null || string.IsNullOrEmpty(body.AccessToken))
        {
            return false;
        }

        auth.StoreTokens(body.AccessToken, body.RefreshToken);
        return true;
    }

    private static void AttachToken(HttpRequestMessage request, string? token)
    {
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    private static async Task<HttpRequestMessage> CloneAsync(HttpRequestMessage request)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri);
        if (request.Content != null)
        {
            var bytes = await request.Content.ReadAsByteArrayAsync();
            clone.Content = new ByteArrayContent(bytes);
            foreach (var header in request.Content.Headers)
            {
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        foreach (var header in request.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        return clone;
    }
}
