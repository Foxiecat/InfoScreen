using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace InfoScreen.Client.Authentication;

public class AuthorizationMessageHandler(ProtectedLocalStorage localStorage) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await localStorage.GetAsync<string>("authToken");
            if (result.Success && !string.IsNullOrEmpty(result.Value))
            {
                request.Headers.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Value);
            }
        }
        catch
        {
            // localStorage unavailable during prerender, continue without token
        }

        return await base.SendAsync(request, cancellationToken);
    }
}