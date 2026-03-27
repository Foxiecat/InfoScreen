using Microsoft.AspNetCore.Components;
using RG15.Client.Containers;
using RG15.Client.HttpClients;
using RG15.Client.Models;

namespace RG15.Client.Components.Pages;

public partial class Firmaliste : ComponentBase
{
    [Inject] public CompanyHttpClient Http { get; set; }
    [Inject] public CompanyStateContainer CompanyState { get; set; }
    [Inject] public NavigationManager Navigation { get; set; }

    public List<Company> filteredFirmaer = [];

    protected override async Task OnInitializedAsync()
    {
        CompanyState.Values = await Http.GetCompaniesAsync();
        filteredFirmaer = await Http.GetCompaniesAsync();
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