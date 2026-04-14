using InfoScreen.Containers;
using InfoScreen.HttpClients;
using InfoScreen.Ui;
using Microsoft.AspNetCore.Components;

namespace InfoScreen.Components.Pages;

public partial class CompanyList
{
    [Inject] public CompanyHttpClient Http { get; set; } = null!;
    [Inject] public CompanyStateContainer CompanyState { get; set; } = null!;
    [Inject] public NavigationManager Navigation { get; set; } = null!;
    [Inject] public IConfiguration Configuration { get; set; } = null!;

    public List<Models.Company> filteredFirmaer = [];
    public bool IsKioskMode => Configuration.GetValue<bool>("UiSettings:KioskMode");
    public bool IsAnonymized => Configuration.GetValue<bool>("UiSettings:AnonymizeData");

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
    private void VisFirmainfo(Models.Company company)
    {
        CompanyState.SetValue(company);
        Navigation.NavigateTo($"/{company.Id}");
        StateHasChanged();
    }

    private void SearchFirma(string query)
    {
        filteredFirmaer = [..
            CompanyState.Values
                .Where(f => CompanyPresentation.GetSearchText(f, IsAnonymized).Contains(query, StringComparison.OrdinalIgnoreCase))
        ];
    }
}
