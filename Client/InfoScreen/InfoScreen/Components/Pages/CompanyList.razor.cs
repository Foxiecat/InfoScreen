using InfoScreen.Containers;
using InfoScreen.HttpClients;
using InfoScreen.Services;
using InfoScreen.Ui;
using Microsoft.AspNetCore.Components;

namespace InfoScreen.Components.Pages;

public partial class CompanyList
{
    [CascadingParameter]
    public LayoutOrientation Orientation { get; set; }

    [Inject] public CompanyHttpClient Http { get; set; } = null!;
    [Inject] public CompanyStateContainer CompanyState { get; set; } = null!;
    [Inject] public NavigationManager Navigation { get; set; } = null!;
    [Inject] public IConfiguration Configuration { get; set; } = null!;
    [Inject] public ExampleCompanyDataService ExampleCompanyData { get; set; } = null!;

    private static string _screenClass = "screen active";
    private static string _gridClass = "grid";

    public List<Models.Company> filteredFirmaer = [];
    public bool IsKioskMode => Configuration.GetValue<bool>("UiSettings:KioskMode");
    private bool UseExampleCompanies => Configuration.GetValue<bool>("UiSettings:UseExampleCompanies");
    private string ExampleCompaniesFile => Configuration["UiSettings:ExampleCompaniesFile"] ?? "data/example-companies.json";

    protected override async Task OnInitializedAsync()
    {
        if (UseExampleCompanies)
        {
            List<Models.Company> examples = await ExampleCompanyData.LoadCompaniesAsync(ExampleCompaniesFile);
            if (examples.Count > 0)
            {
                CompanyState.LoadError = false;
                CompanyState.Values = examples;
                filteredFirmaer = examples;
                StateHasChanged();
                return;
            }
        }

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
                .Where(f => CompanyPresentation.GetSearchText(f).Contains(query, StringComparison.OrdinalIgnoreCase))
        ];
    }
}
