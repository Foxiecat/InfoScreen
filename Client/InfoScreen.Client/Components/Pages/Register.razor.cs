using Microsoft.AspNetCore.Components;
using InfoScreen.Client.HttpClients;

namespace InfoScreen.Client.Components.Pages;

public partial class Register : ComponentBase
{
    [Inject]
    public AuthHttpClient AuthClient { get; set; } = null!;

    [Inject]
    public NavigationManager Navigation { get; set; } = null!;

    [Inject]
    public IConfiguration Configuration { get; set; } = null!;

    private string username = "";
    private string password = "";
    private string confirmPassword = "";
    private string? errorMessage;
    private string? successMessage;
    private bool isLoading = false;

    protected override void OnInitialized()
    {
        if (Configuration.GetValue<bool>("UiSettings:KioskMode"))
        {
            Navigation.NavigateTo("/", forceLoad: true);
        }
    }

    private async Task HandleRegister()
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            errorMessage = "Vennligst fyll ut alle felt!";
            return;
        }

        if (password != confirmPassword)
        {
            errorMessage = "Passordene er ikke like!";
            return;
        }

        isLoading = true;
        errorMessage = null;
        successMessage = null;

        try
        {
            bool success = await AuthClient.RegisterAsync(username, password);

            if (success)
            {
                successMessage = "Registrering vellykket! Du kan nå logge inn.";
                username = "";
                password = "";
                confirmPassword = "";

                await Task.Delay(2000);
                Navigation.NavigateTo("/firmaliste");
            }
            else
            {
                errorMessage = "Registrering feilet. Brukernavnet kan være opptatt, eller du må logge inn som administrator.";
            }
        }
        // TODO: Add more specific catch exceptions here if they are found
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
