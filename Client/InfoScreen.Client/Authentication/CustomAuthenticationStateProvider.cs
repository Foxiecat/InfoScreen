using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace InfoScreen.Client.Authentication;

public class CustomAuthenticationStateProvider(ProtectedLocalStorage localStorage) : AuthenticationStateProvider
{
    private readonly ProtectedLocalStorage _localStorage = localStorage;
    private ClaimsPrincipal _current = new ClaimsPrincipal(new ClaimsIdentity());

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var result = await _localStorage.GetAsync<string>("authToken");
            if (result.Success && !string.IsNullOrEmpty(result.Value))
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(result.Value);
                var identity = new ClaimsIdentity(jwtToken.Claims, "jwt");
                _current = new ClaimsPrincipal(identity);
            }
        }
        catch
        {
            // localStorage not available yet (e.g. prerendering)
        }

        return new AuthenticationState(_current);
    }

    public async Task AuthenticateUser(string? token)
    {
        if (string.IsNullOrEmpty(token))
        {
            await _localStorage.DeleteAsync("authToken");
            _current = new ClaimsPrincipal(new ClaimsIdentity());
        }
        else
        {
            await _localStorage.SetAsync("authToken", token);
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var identity = new ClaimsIdentity(jwtToken.Claims, "jwt");
            _current = new ClaimsPrincipal(identity);
        }

        var state = new AuthenticationState(_current);
        NotifyAuthenticationStateChanged(Task.FromResult(state));
    }

    public async Task Logout()
    {
        await AuthenticateUser(null);
    }
}