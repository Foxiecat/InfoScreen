using Microsoft.AspNetCore.Components;
using RG15.Client.Authentication;
using RG15.Client.HttpClients;

namespace RG15.Client.Components.Pages;

public partial class AdminLogin : ComponentBase
{
    [Inject] public AuthHttpClient AuthClient { get; set; } = null!;
    [Inject] public NavigationManager Navigation { get; set; } = null!;
    [Inject] public CustomAuthenticationStateProvider AuthProvider { get; set; } = null!;

    private string username = "";
    private string password = "";
    private string? errorMessage;
    private bool isLoading = false;

    private async Task HandleLogin()
    {
        isLoading = true;
        errorMessage = null;

        try
        {
            var token = await AuthClient.LoginAsync(username, password);

            if (token != null)
            {
                await AuthProvider.AuthenticateUser(token);
                Navigation.NavigateTo("/firmaliste");
            }
            else
            {
                errorMessage = "Feil brukernavn eller passord.";
            }
        }
        catch (Exception ex)
        {
            errorMessage = $"Noe gikk galt: {ex.Message}";
        }
        finally
        {
            isLoading = false;
        }
    }
}
