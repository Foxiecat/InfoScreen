using Microsoft.AspNetCore.Components;
using InfoScreen.Client.Containers;
using InfoScreen.Client.HttpClients;
using InfoScreen.Client.Models;

namespace InfoScreen.Client.Components.Pages;

public partial class Firmaliste : ComponentBase
{
    [Inject] public CompanyHttpClient Http { get; set; } = null!;
    [Inject] public CompanyStateContainer CompanyState { get; set; } = null!;
    [Inject] public NavigationManager Navigation { get; set; } = null!;
    [Inject] public IConfiguration Configuration { get; set; } = null!;

    public List<Company> filteredFirmaer = [];
    public bool IsKioskMode => Configuration.GetValue<bool>("UiSettings:KioskMode");

    protected override async Task OnInitializedAsync()
    {
        try
        {
            CompanyState.Values = await Http.GetCompaniesAsync();
            CompanyState.LoadError = false;
            filteredFirmaer = CompanyState.Values;
        }
        catch (Exception)
        {
            CompanyState.LoadError = true;
            CompanyState.Values = [];
            filteredFirmaer = [];
        }

        StateHasChanged();
    }

    private void AddFirma() => Navigation.NavigateTo("/addfirma");
    private void VisFirmainfo(Company company)
    {
        CompanyState.SetValue(company);
        Navigation.NavigateTo($"/{company.Id}");
        StateHasChanged();
    }

    private void SearchFirma(string query)
    {
        filteredFirmaer = [..
            CompanyState.Values
                .Where(f => f.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
        ];
    }
}
