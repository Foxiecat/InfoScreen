using Microsoft.AspNetCore.Components;
using InfoScreen.Client.Authentication;
using InfoScreen.Client.HttpClients;

namespace InfoScreen.Client.Components.Pages;

public partial class AdminLogin : ComponentBase
{
    [Inject] public AuthHttpClient AuthClient { get; set; } = null!;
    [Inject] public NavigationManager Navigation { get; set; } = null!;
    [Inject] public CustomAuthenticationStateProvider AuthProvider { get; set; } = null!;
    [Inject] public IConfiguration Configuration { get; set; } = null!;

    private string username = "";
    private string password = "";
    private string? errorMessage;
    private bool isLoading = false;
    
    protected override void OnInitialized()
    {
        if (Configuration.GetValue<bool>("UiSettings:KioskMode"))
        {
            Navigation.NavigateTo("/", forceLoad: true);
        }
    }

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
