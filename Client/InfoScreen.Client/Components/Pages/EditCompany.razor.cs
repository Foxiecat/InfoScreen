using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using InfoScreen.Client.Containers;
using InfoScreen.Client.HttpClients;
using InfoScreen.Client.Models;
using InfoScreen.Client.Services;

namespace InfoScreen.Client.Components.Pages;

public partial class EditCompany
{
    [Inject] CompanyHttpClient Http { get; set; } = null!;
    [Inject] CompanyStateContainer CompanyState { get; set; } = null!;
    [Inject] NavigationManager Navigation { get; set; } = null!;
    [Inject] private ImageStorageService ImageStorage { get; set; } = null!;
    [Inject] private IConfiguration Configuration { get; set; } = null!;

    [Parameter] public Guid Id { get; set; }
    public CompanyRequest Request = new();
    private Confirm? _confirm;

    protected override async Task OnInitializedAsync()
    {
        if (Configuration.GetValue<bool>("UiSettings:KioskMode"))
        {
            Navigation.NavigateTo("/firmaliste", forceLoad: true);
            return;
        }

        CompanyState.Value ??= await Http.GetCompanyByIdAsync(Id);
        if (CompanyState.Value is null)
        {
            Navigation.NavigateTo("/firmaliste");
            return;
        }

        Request.Name = CompanyState.Value.Name;
        Request.Floor = CompanyState.Value.Floor;
        Request.Info = CompanyState.Value.Info;
        Request.Email = CompanyState.Value.Email;
        Request.Phone = CompanyState.Value.Phone;
        Request.Logo = CompanyState.Value.Logo;
        Request.Map = CompanyState.Value.Map;

        StateHasChanged();
    }

    private void ShowConfirm() => _confirm?.Show();

    private async Task OnValidSubmit()
    {

        Models.Company content = new()
        {
            Name = Request.Name,
            Floor = Request.Floor,
            Info = Request.Info,
            Email = Request.Email,
            Phone = Request.Phone,
            Logo = Request.Logo,
            Map = Request.Map
        };

        var success = await Http.UpdateCompanyAsync(Id, content);
        if (success.IsSuccessStatusCode)
        {
            CompanyState.Value = content;
            Tilbake();
        }
        else
        {
            string error = await success.Content.ReadAsStringAsync();
        }
    }

    private void Tilbake()
    {
        Navigation.NavigateTo($"/{Id}");
    }
}
