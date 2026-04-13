using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using InfoScreen.Client.HttpClients;
using InfoScreen.Client.Models;
using InfoScreen.Client.Services;

namespace InfoScreen.Client.Components.Pages;

public partial class AddCompany : ComponentBase
{
    [Inject] private CompanyHttpClient Http { get; set; } = null!;
    [Inject] private ImageStorageService ImageStorage { get; set; } = null!;
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    [Inject] private ILogger<AddCompany> Logger { get; set; } = null!;
    [Inject] private IConfiguration Configuration { get; set; } = null!;

    private CompanyRequest Request = new();

    protected override void OnInitialized()
    {
        if (Configuration.GetValue<bool>("UiSettings:KioskMode"))
        {
            Navigation.NavigateTo("/firmaliste", forceLoad: true);
        }
    }

    private async Task OnValidSubmit()
    {

        Company content = new()
        {
            Name = Request.Name,
            Floor = Request.Floor,
            Info = Request.Info,
            Email = Request.Email,
            Phone = Request.Phone,
            Logo = Request.Logo,
            Map = Request.Map
        };


        var success = await Http.CreateCompanyAsync(content);
        if (success.IsSuccessStatusCode)
        {
            Navigation.NavigateTo("/firmaliste");
        }
        else
        {
            var error = await success.Content.ReadAsStringAsync();

            Console.WriteLine($"Failed to add firma: {success.StatusCode}");
            Console.WriteLine($"Reason: {success.ReasonPhrase}");
            Console.WriteLine($"Details: {error}");
        }
    }
}
